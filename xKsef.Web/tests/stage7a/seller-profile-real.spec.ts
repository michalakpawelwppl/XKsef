import { test, expect, type BrowserContext, type Page } from '@playwright/test';
import { account, tenant, request, sql } from '../stage6c/realFixture';
import { randomUUID } from 'node:crypto';
const root = '/api/tenant/seller-profile';
let cookies: Awaited<ReturnType<BrowserContext['cookies']>>;
test.beforeAll(async ({ browser }) => { const c = await browser.newContext({ ignoreHTTPSErrors: true }); cookies = await account(c); await c.close(); });
test.beforeEach(async ({ page }) => { await page.context().addCookies(cookies); page.on('dialog', d => void d.accept()); });
function profileSql(id: string) {
  if (!/^[a-f0-9-]{36}$/i.test(id)) throw Error('Generated tenant required');
  return sql<{ TenantId: string; Data: string; Version: string; CreatedBy: string; UpdatedBy: string }>(`SELECT TenantId,Data,CONVERT(varchar(18),RowVersion,1) Version,CreatedBy,UpdatedBy FROM TenantSellerProfiles WHERE TenantId='${id}' FOR JSON PATH,INCLUDE_NULL_VALUES`);
}
async function open(page: Page, id: string) { await page.goto('/app/settings/seller-profile'); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(id); await expect(page.getByLabel('NIP', { exact: true })).toBeVisible(); }
async function save(page: Page) { const result = page.waitForResponse(r => r.url().endsWith(root) && r.request().method() === 'PUT'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click(); const response = await result; expect(response.status()).toBe(200); await expect(page.getByRole('status')).toContainText('Zapisano profil'); return response.json(); }
test('real settings save, reload, no-op and full profile SQL use server identity and one aggregate version', async ({ page }) => {
  const id = await tenant(page); await open(page, id); expect(profileSql(id)).toEqual([]);
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Firma 7A'); await page.getByRole('button', { name: 'Dodaj adres', exact: true }).click();
  await page.getByLabel('Adres — Kod kraju', { exact: true }).fill('PL'); await page.getByLabel('Adres — Linia 1', { exact: true }).fill('Ulica 1'); await page.getByLabel('Adres — GLN', { exact: true }).fill('ABC');
  await page.getByRole('button', { name: 'Dodaj adres korespondencyjny', exact: true }).click(); await page.getByLabel('Adres korespondencyjny — Kod kraju', { exact: true }).fill('ZZ');
  await page.getByLabel('EORI', { exact: true }).fill('E-7A'); await page.getByRole('button', { name: 'Dodaj kontakt', exact: true }).click(); await page.getByLabel('E-mail kontaktu 1', { exact: true }).fill(' a@@b '); await page.getByLabel('Telefon kontaktu 1', { exact: true }).fill('+001');
  const p = await save(page), row = profileSql(id)[0], stored = JSON.parse(row.Data);
  expect(stored.Name).toBe('Firma 7A'); expect(stored.Address.Gln).toBe('ABC'); expect(stored.CorrespondenceAddress.CountryCode).toBe('ZZ'); expect(stored.Contacts).toEqual([{ Email: ' a@@b ', Phone: '+001' }]); expect(stored.Eori).toBe('E-7A'); expect(row.CreatedBy).toBe(row.UpdatedBy);
  expect((await save(page)).version).toBe(p.version); expect(profileSql(id)[0]).toEqual(row); await page.reload(); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(id); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Firma 7A');
  const options = await request(page, '/api/sales-invoices/form-options', 'GET', undefined, id); expect(options.status).toBe(200); expect(options.data.sellerSource.sourceVersion).toBe(p.version); expect(options.data.seller.contacts).toEqual(p.data.contacts);
});
test('two real tenants sharing TaxEntity have independent profiles, tokens and unchanged NIP', async ({ page }) => {
  const a = await tenant(page), before = await request(page, root, 'GET', undefined, a);
  const created = await request(page, '/api/tenants', 'POST', { name: 'Second same TaxEntity', nip: before.data.nip, taxEntityName: 'Ignored shared name' }); expect(created.status).toBe(201); const b = created.data.tenantId;
  const first = await request(page, root, 'PUT', { expectedVersion: null, data: { name: 'Only A' } }, a); expect(first.status).toBe(200);
  const second = await request(page, root, 'PUT', { expectedVersion: null, data: { name: 'Only B' } }, b); expect(second.status).toBe(200);
  await open(page, a); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Changed A'); await save(page);
  expect((await request(page, root, 'GET', undefined, b)).data).toEqual(second.data); expect(JSON.parse(profileSql(a)[0].Data).Name).toBe('Changed A'); expect(JSON.parse(profileSql(b)[0].Data).Name).toBe('Only B');
  const identities = sql<{ Id: string; TaxEntityId: string }>(`SELECT Id,TaxEntityId FROM Tenants WHERE Id IN('${a}','${b}') FOR JSON PATH`); expect(new Set(identities.map(x => x.TaxEntityId)).size).toBe(1); await expect(page.getByLabel('NIP', { exact: true })).toHaveValue(before.data.nip);
});
test('real concurrent update becomes a visible conflict without losing local edits or overwriting SQL', async ({ page }) => {
  const id = await tenant(page); const old = await request(page, root, 'PUT', { expectedVersion: null, data: { name: 'Initial' } }, id); await open(page, id);
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Local edits'); const other = await request(page, root, 'PUT', { expectedVersion: old.data.version, data: { name: 'Other writer' } }, id); expect(other.status).toBe(200);
  const response = page.waitForResponse(r => r.url().endsWith(root) && r.request().method() === 'PUT'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click(); expect((await response).status()).toBe(409);
  await expect(page.getByRole('alert')).toContainText('inną wersję'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Local edits'); expect(JSON.parse(profileSql(id)[0].Data).Name).toBe('Other writer');
  await page.getByRole('button', { name: 'Pobierz aktualny profil do porównania', exact: true }).click(); await expect(page.getByRole('region', { name: 'Dane odczytane', exact: true })).toContainText('Other writer'); await page.getByRole('button', { name: 'Zamknij porównanie', exact: true }).click(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Local edits');
});
for (const committed of [false, true]) test(`lost real PUT response with independently checked SQL committed=${committed}`, async ({ page }) => {
  const id = await tenant(page); await open(page, id); let writes = 0;
  await page.route('**/api/tenant/seller-profile', async route => {
    if (route.request().method() !== 'PUT') return route.continue(); writes++;
    if (committed) { const response = await route.fetch(); expect(response.status()).toBe(200); }
    return route.abort('failed');
  });
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Preserved unknown'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click();
  await expect(page.getByRole('alert')).toContainText('nieznany'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Preserved unknown'); expect(writes).toBe(1);
  const rows = profileSql(id); expect(rows).toHaveLength(committed ? 1 : 0); if (committed) expect(JSON.parse(rows[0].Data).Name).toBe('Preserved unknown');
  await page.getByRole('button', { name: 'Pobierz aktualny profil do porównania', exact: true }).click(); await expect(page.getByRole('region', { name: 'Porównanie profilu', exact: true })).toBeVisible(); expect(writes).toBe(1); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeDisabled(); expect(profileSql(id)).toEqual(rows);
});
test('real delegation grants Manage independently of invoice Read and revocation prevents the next write', async ({ page, browser }) => {
  const id = await tenant(page), other = await browser.newContext({ ignoreHTTPSErrors: true, baseURL: 'https://localhost:7183' });
  try {
    await account(other); const target = await other.newPage(); await target.goto('/app/invoices/sales'); const me = await request(target, '/api/browser-auth/me');
    expect((await request(page, `/api/tenants/${id}/users`, 'POST', { identifier: me.data.login, role: 'User' })).status).toBe(201);
    expect((await request(page, `/api/tenants/${id}/users/${me.data.userId}/permissions/SalesInvoices.Read`, 'PUT', { value: 'Deny' }, id)).status).toBe(200);
    await open(page, id); await page.getByRole('button', { name: 'Uprawnienia profilu sprzedawcy', exact: true }).click(); const panel = page.getByRole('dialog', { name: 'Uprawnienia profilu sprzedawcy', exact: true }); await panel.getByRole('combobox').first().selectOption(me.data.userId); const grant = panel.getByRole('combobox').nth(1); await grant.selectOption('Allow'); await expect(grant).toBeEnabled(); await expect(grant).toHaveValue('Allow'); await panel.getByRole('button', { name: 'Zamknij uprawnienia' }).click();
    await target.reload(); await open(target, id); await target.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Delegated'); await save(target); expect((await request(target, '/api/sales-invoices/form-options', 'GET', undefined, id)).status).toBe(403);
    const rights = await request(page, `/api/tenants/${id}/users/${me.data.userId}/permissions`, 'GET', undefined, id); const p = rights.data.find((x: { permission: string }) => x.permission === 'SellerProfile.Manage');
    expect((await request(page, `/api/tenants/${id}/users/${me.data.userId}/permissions/SellerProfile.Manage`, 'PUT', { value: 'Deny', version: p.version }, id)).status).toBe(200);
    const before = profileSql(id); await target.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Denied next'); const result = target.waitForResponse(r => r.url().endsWith(root) && r.request().method() === 'PUT'); await target.getByRole('button', { name: 'Zapisz profil', exact: true }).click(); expect((await result).status()).toBe(403); await expect(target.getByRole('alert')).toBeVisible(); expect(profileSql(id)).toEqual(before);
  } finally { await other.close(); }
});
test('real new-view initialization freezes its copy while profile changes leave historical seller SQL intact', async ({ page }) => {
  const id = await tenant(page), initial = await request(page, '/api/sales-invoices/form-options', 'GET', undefined, id);
  expect(initial.data.sellerSource.status).toBe('Missing'); expect(initial.data.seller.name).toBeNull();
  const old = await request(page, '/api/sales-invoices', 'POST', { invoiceId: randomUUID(), operationId: randomUUID(), data: { currency: 'PLN', seller: { name: 'Historical seller', identifierKind: 'Nip', identifier: initial.data.seller.identifier }, lines: [] } }, id); expect(old.status).toBe(201);
  const oldId = old.data.current.id;
  const rows = () => sql(`SELECT Data FROM SalesInvoiceParties WHERE TenantId='${id}' AND SalesInvoiceId='${oldId}' FOR JSON PATH,INCLUDE_NULL_VALUES`); const before = rows();
  await page.goto('/app/sales-drafts/new'); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(id); await expect(page.getByRole('region', { name: 'Sprzedawca', exact: true })).toContainText('Brak profilu');
  const created = await request(page, root, 'PUT', { expectedVersion: null, data: { name: 'New profile' } }, id); expect(created.status).toBe(200);
  await expect(page.getByRole('region', { name: 'Sprzedawca', exact: true })).not.toContainText('New profile');
  const get = await request(page, `/api/sales-invoices/${oldId}`, 'GET', undefined, id); expect(get.data.draft.seller.name).toBe('Historical seller'); expect(rows()).toEqual(before);
  const saved = await request(page, `/api/sales-invoices/${oldId}`, 'PUT', { version: get.data.version, draft: get.data.draft }, id); expect(saved.status).toBe(200); expect(saved.data.draft.seller.name).toBe('Historical seller'); expect(rows()).toEqual(before);
  await page.reload(); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(id); await expect(page.getByRole('region', { name: 'Sprzedawca', exact: true })).toContainText('New profile');
  const empty = await request(page, root, 'PUT', { expectedVersion: created.data.version, data: { name: null } }, id); expect(empty.status).toBe(200);
  const source = await request(page, '/api/sales-invoices/form-options', 'GET', undefined, id); expect(source.data.sellerSource.status).toBe('Present'); expect(source.data.sellerSource.data.name).toBeNull(); expect(rows()).toEqual(before);
});
test('real maximum profile envelope and form-options remain bounded with 1, 100 and 10000 persisted lines', async ({ page }, info) => {
  const id = await tenant(page), address = { countryCode: 'PL', line1: 'ą'.repeat(512), line2: 'ę'.repeat(512), gln: '0'.repeat(13) };
  const body = { expectedVersion: null, data: { name: 'Ż'.repeat(512), address, correspondenceAddress: address, eori: 'E'.repeat(256), contacts: Array.from({ length: 3 }, () => ({ email: 'a@' + 'b'.repeat(253), phone: '+123456789012345' })) } };
  const bytes = Buffer.byteLength(JSON.stringify(body)); expect(bytes).toBeLessThan(32000); expect((await request(page, root, 'PUT', body, id)).status).toBe(200);
  const results: unknown[] = []; let size: number | null = null;
  for (const count of [1, 100, 10000]) {
    const invoiceId = randomUUID(); const created = await request(page, '/api/sales-invoices', 'POST', { invoiceId, operationId: randomUUID(), data: { currency: 'PLN', lines: Array.from({ length: count }, () => ({ id: randomUUID(), description: 'Synthetic measurement', quantity: '1', unitPrice: '1', taxCode: '23', priceBasis: 'Net' })) } }, id); expect(created.status).toBe(201);
    const start = performance.now(), options = await request(page, '/api/sales-invoices/form-options', 'GET', undefined, id), elapsedMs = performance.now() - start;
    expect(options.status).toBe(200); const responseBytes = Buffer.byteLength(JSON.stringify(options.data)); if (size === null) size = responseBytes; expect(responseBytes).toBe(size);
    const rows = sql<{ Count: number }>(`SELECT COUNT(*) Count FROM SalesInvoiceLines WHERE TenantId='${id}' AND SalesInvoiceId='${invoiceId}' FOR JSON PATH`); expect(rows[0].Count).toBe(count);
    results.push({ count, responseBytes, elapsedMs, httpReads: 1 });
  }
  expect(JSON.parse(profileSql(id)[0].Data).Contacts).toHaveLength(3);
  await info.attach('profile-cost-measurements', { body: JSON.stringify({ requestBytes: bytes, cache: 'Local warm host; one observation per size; no SLA or SQL packet measurement', results }, null, 2), contentType: 'application/json' });
});
