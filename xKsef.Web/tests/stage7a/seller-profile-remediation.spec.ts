import { test, expect, type BrowserContext, type Page } from '@playwright/test';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { account, tenant, request, sql } from '../stage6c/realFixture';
import { escapedJson, framedProfilePut, maximumProfile, paddedChunkFrames, profileEndpoint, profileRows, rawProfilePut, withProfileLock } from './sellerProfileHttp';
let cookies: Awaited<ReturnType<BrowserContext['cookies']>>;
test.beforeAll(async ({ browser }) => {
  const file = join(process.env.XKSEF_STAGE6C_EVIDENCE!, 'remediation-owner-cookies.json');
  if (existsSync(file)) { cookies = JSON.parse(readFileSync(file, 'utf8')); return; }
  const context = await browser.newContext({ ignoreHTTPSErrors: true });
  try { cookies = await account(context); writeFileSync(file, JSON.stringify(cookies), { flag: 'wx' }); } finally { await context.close(); }
});
test.beforeEach(async ({ page }) => { await page.context().addCookies(cookies); });
async function open(page: Page, id: string) { await page.goto('/app/settings/seller-profile'); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(id); await expect(page.getByLabel('NIP', { exact: true })).toBeVisible(); }
async function save(page: Page) { const response = page.waitForResponse(r => r.url().endsWith(profileEndpoint) && r.request().method() === 'PUT', { timeout: 30000 }); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click(); return response; }
test('R01 remediation accepts the same maximum canonical profile with Content-Length and eight-byte chunked frames', async ({ page }, info) => {
  const data = maximumProfile(), body = Buffer.from(escapedJson({ expectedVersion: null, data })); expect(body.length).toBe(22176);
  const records = [];
  for (const chunk of [null, 8]) {
    const id = await tenant(page), result = await rawProfilePut(page, id, body, chunk); records.push(result);
    await info.attach('canonical-' + chunk, { body: JSON.stringify(result), contentType: 'application/json' });
    expect(result.status).toBe(200); expect(result.data.data).toEqual(data); expect(profileRows(id)).toHaveLength(1);
    const stored = JSON.parse(profileRows(id)[0].Data); expect(stored.Name).toBe(data.name); expect(stored.Address.Gln).toBe(data.address.gln); expect(stored.Contacts).toEqual(data.contacts.map(c => ({ Email: c.email, Phone: c.phone })));
  }
  expect(records[0].bytes).toBe(records[1].bytes);
});
test('R02 remediation maps a real authorization timeout to a controlled profile conflict with unchanged SQL', async ({ page }, info) => {
  const id = await tenant(page); expect((await request(page, profileEndpoint, 'PUT', { expectedVersion: null, data: { name: 'Before auth timeout' } }, id)).status).toBe(200); await open(page, id); const before = profileRows(id);
  await withProfileLock(id, 'authorization', info, async () => {
    await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Retained after auth timeout'); const response = await save(page), body = await response.json();
    await info.attach('auth response', { body: JSON.stringify({ status: response.status(), body }), contentType: 'application/json' });
    expect(response.status()).toBe(409); expect(body.code).toBe('SellerProfileLockUnavailable'); expect(profileRows(id)).toEqual(before);
    await expect(page.getByRole('alert')).toContainText('chwilowo'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Retained after auth timeout'); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeEnabled();
  });
});
test('R03 remediation distinguishes a real profile lock timeout from a version conflict and permits explicit retry', async ({ page }, info) => {
  const id = await tenant(page); expect((await request(page, profileEndpoint, 'PUT', { expectedVersion: null, data: { name: 'Before lock' } }, id)).status).toBe(200); await open(page, id); const before = profileRows(id);
  await withProfileLock(id, 'seller-profile', info, async () => {
    await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Retained under contention'); const response = await save(page); expect(response.status()).toBe(409); expect((await response.json()).code).toBe('SellerProfileLockUnavailable'); expect(profileRows(id)).toEqual(before);
    await expect(page.getByRole('alert')).toContainText('chwilowo'); await expect(page.getByRole('alert')).not.toContainText('inną wersję'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Retained under contention');
  });
  expect((await save(page)).status()).toBe(200); await expect(page.getByRole('status')).toContainText('Zapisano'); expect(JSON.parse(profileRows(id)[0].Data).Name).toBe('Retained under contention');
});
test('R04 remediation shows nonblocking MissingProfile on an existing historical seller without a write', async ({ page }, info) => {
  const id = await tenant(page), options = await request(page, '/api/sales-invoices/form-options', 'GET', undefined, id);
  const original = { name: 'Complete historical seller', identifierKind: 'Nip', identifier: options.data.seller.identifier, address: { countryCode: 'PL', line1: 'Historical address', gln: 'ABC' }, contacts: [{ email: 'old@source', phone: '+001' }], eori: 'HIST' };
  const created = await request(page, '/api/sales-invoices', 'POST', { invoiceId: crypto.randomUUID(), operationId: crypto.randomUUID(), data: { currency: 'PLN', seller: original, lines: [] } }, id); expect(created.status).toBe(201); const invoice = created.data.current;
  const before = sql(`SELECT Data FROM SalesInvoiceParties WHERE TenantId='${id}' AND SalesInvoiceId='${invoice.id}' FOR JSON PATH`);
  await page.goto('/app/sales-drafts/' + invoice.id); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(id);
  const region = page.getByRole('region', { name: 'Sprzedawca', exact: true }); await expect(region).toContainText('Complete historical seller'); await expect(region).toContainText('Brak profilu sprzedawcy'); await expect(region).toContainText('ABC');
  expect(sql(`SELECT Data FROM SalesInvoiceParties WHERE TenantId='${id}' AND SalesInvoiceId='${invoice.id}' FOR JSON PATH`)).toEqual(before); expect(profileRows(id)).toEqual([]);
  const reread = await request(page, '/api/sales-invoices/' + invoice.id, 'GET', undefined, id); expect(reread.data.version).toBe(invoice.version); expect(reread.data.draft.seller).toEqual(invoice.draft.seller); await info.attach('history', { body: JSON.stringify({ before, profile: 'Missing', version: reread.data.version }), contentType: 'application/json' });
});
test('R05 remediation associates invalid local email with its current control and preserves the draft', async ({ page }) => {
  const id = await tenant(page); await open(page, id); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Unsaved local work'); await page.getByRole('button', { name: 'Dodaj kontakt', exact: true }).click(); const email = page.getByLabel('E-mail kontaktu 1', { exact: true }); await email.fill('invalid'); await email.press('Tab');
  await expect(email).toHaveAttribute('aria-invalid', 'true'); const description = await email.getAttribute('aria-describedby'); expect(description).toBeTruthy(); await expect(page.locator('[id="' + description + '"]')).toContainText('e-mail');
  const link = page.getByLabel('Błędy profilu', { exact: true }).getByRole('link'); await link.focus(); await link.press('Enter'); await expect(email).toBeFocused(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Unsaved local work'); expect(profileRows(id)).toEqual([]);
});
for (const chunk of [null, 1, 8, 4096]) for (const bytes of [31999, 32000, 32001]) test(`logical UTF8 boundary ${bytes}, HTTP chunk=${chunk}`, async ({ page }, info) => {
  const id = await tenant(page), text = JSON.stringify({ expectedVersion: null, data: { name: 'Żółć' } }), body = Buffer.concat([Buffer.from(text), Buffer.alloc(bytes - Buffer.byteLength(text), ' ')]);
  expect(body.length).toBe(bytes); const result = await rawProfilePut(page, id, body, chunk);
  await info.attach('boundary', { body: JSON.stringify(result), contentType: 'application/json' });
  expect(result.status).toBe(bytes <= 32000 ? 200 : 413);
  if (bytes <= 32000) { expect(result.data.data.name).toBe('Żółć'); const before = profileRows(id); expect(before).toHaveLength(1); expect(JSON.parse(before[0].Data).Name).toBe('Żółć'); }
  else { expect(result.data.code).toBe('PayloadTooLarge'); expect(profileRows(id)).toEqual([]); }
});
test('one-byte chunks with maximal size prefixes preserve the logical cap and its first excess byte', async ({ page }, info) => {
  for (const bytes of [32000, 32001]) {
    const id = await tenant(page), text = JSON.stringify({ expectedVersion: null, data: { name: 'Framed logical boundary' } }), body = Buffer.concat([Buffer.from(text), Buffer.alloc(bytes - Buffer.byteLength(text), ' ')]), frames = paddedChunkFrames(body);
    expect(frames.length).toBe(13 * bytes + 12); const response = await framedProfilePut(page, id, frames); await info.attach('padded-' + bytes, { body: JSON.stringify(response), contentType: 'application/json' });
    expect(response.status).toBe(bytes === 32000 ? 200 : 413); expect(profileRows(id)).toHaveLength(bytes === 32000 ? 1 : 0);
  }
});
test('excessive chunk extension is rejected by a finite transport budget before profile DML', async ({ page }, info) => {
  const id = await tenant(page), body = Buffer.from(JSON.stringify({ expectedVersion: null, data: { name: 'Never stored' } }));
  const frames = Buffer.concat([Buffer.from(body.length.toString(16) + ';extension=' + 'x'.repeat(416026) + '\r\n'), body, Buffer.from('\r\n0\r\n\r\n')]);
  const response = await framedProfilePut(page, id, frames); await info.attach('wire-budget', { body: JSON.stringify(response), contentType: 'application/json' }); expect(response.status).toBe(413); expect(profileRows(id)).toEqual([]);
});

test('precedesCSRF: logical body protection runs before a global filter can consume oversized form data', async ({ page }, info) => {
  const id = await tenant(page), body = Buffer.from('unused='.padEnd(32001, 'x'));
  const response = await rawProfilePut(page, id, body, 8, { csrf: false, contentType: 'application/x-www-form-urlencoded' });
  await info.attach('body-before-CSRF', { body: JSON.stringify(response), contentType: 'application/json' });
  expect(response.status).toBe(413); expect(response.data.code).toBe('PayloadTooLarge'); expect(profileRows(id)).toEqual([]);
});
