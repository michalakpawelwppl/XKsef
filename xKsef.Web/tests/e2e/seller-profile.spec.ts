import { expect } from '@playwright/test';
import { test, loginUser, tenantA, tenantB } from '../fixtures/sharedBrowserSession';
const empty = () => ({ name: null as string | null, address: null, correspondenceAddress: null, contacts: [] as { email: string | null; phone: string | null }[], eori: null });
const missing = () => ({ status: 'Missing', data: null, version: null, nip: '5261040828', canManage: true, dataFormatVersion: 1, suggestedName: 'Proponowana firma' });
test.beforeEach(async ({ page, sessionApi }) => {
  sessionApi.setTenants('user-A', [{ id: tenantA, name: 'Firma A', role: 'Admin' }, { id: tenantB, name: 'Firma B', role: 'User' }]);
  await page.route('**/api/tenant/seller-profile', route => route.fulfill({ json: missing() }));
  await page.goto('/login'); await loginUser(page, 'user-A');
});
async function open(page: import('@playwright/test').Page) {
  await page.getByRole('button', { name: 'Ustawienia', exact: true }).click();
  const link = page.getByRole('link', { name: 'Profil sprzedawcy', exact: true }); await link.focus(); await link.press('Enter');
  await expect(page.getByRole('heading', { name: 'Profil sprzedawcy', exact: true })).toBeVisible();
  await expect(page.getByLabel('NIP', { exact: true })).toHaveValue('5261040828');
}
for (const width of [1600, 800]) test(`profile keyboard navigation and explicit creation at ${width}`, async ({ page }) => {
  await page.setViewportSize({ width, height: 1000 }); let writes = 0;
  await page.route('**/api/tenant/seller-profile', async route => {
    if (route.request().method() === 'GET') return route.fulfill({ json: missing() });
    writes++; const body = route.request().postDataJSON(); expect(Object.keys(body).sort()).toEqual(['data', 'expectedVersion']); expect(body.expectedVersion).toBeNull();
    expect(body.data.name).toBe('Moja firma'); expect(body.data.contacts).toEqual([{ email: ' a@@b ', phone: null }]);
    return route.fulfill({ json: { ...missing(), status: 'Present', data: body.data, version: 'AAAAAAAAAAE=' } });
  });
  await open(page); expect(writes).toBe(0); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('');
  await expect(page.getByLabel('NIP', { exact: true })).toHaveAttribute('readonly', '');
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Moja firma');
  await page.getByRole('button', { name: 'Dodaj kontakt', exact: true }).click(); await page.getByLabel('E-mail kontaktu 1', { exact: true }).fill(' a@@b ');
  await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click(); await expect(page.getByRole('status')).toContainText('Zapisano profil'); expect(writes).toBe(1);
});
test('read-only profile has no editable fields and does not fabricate optional groups', async ({ page }) => {
  await page.route('**/api/tenant/seller-profile', route => route.fulfill({ json: { ...missing(), canManage: false } }));
  await open(page); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toBeDisabled(); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeDisabled();
  await expect(page.getByLabel('Adres — Kod kraju', { exact: true })).toHaveCount(0); await expect(page.getByLabel('E-mail kontaktu 1', { exact: true })).toHaveCount(0);
});
for (const status of [400, 409, 500, 200, 0]) test(`retains input and explicit comparison after save outcome ${status}`, async ({ page }) => {
  let writes = 0, reads = 0;
  await page.route('**/api/tenant/seller-profile', async route => {
    if (route.request().method() === 'GET') { reads++; return route.fulfill({ json: reads === 1 ? missing() : { ...missing(), status: 'Present', data: { ...empty(), name: 'Lokalna firma' }, version: 'AAAAAAAAAAI=' } }); }
    writes++; if (status === 0) return route.abort('failed'); return route.fulfill({ status, json: status === 409 ? { code: 'VersionConflict' } : {} });
  });
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Lokalna firma'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click();
  await expect(page.getByRole('alert')).toBeVisible(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Lokalna firma'); expect(writes).toBe(1);
  if ([0, 500, 200].includes(status)) await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeDisabled();
  await page.getByRole('button', { name: 'Pobierz aktualny profil do porównania', exact: true }).click(); await expect(page.getByRole('region', { name: 'Porównanie profilu', exact: true })).toBeVisible();
  await expect(page.getByText('Zgodność danych nie potwierdza wykonania Twojego zapisu.', { exact: false })).toBeVisible(); expect(writes).toBe(1);
  await page.getByRole('button', { name: 'Zamknij porównanie', exact: true }).click(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Lokalna firma');
  await page.getByRole('button', { name: 'Pobierz aktualny profil do porównania', exact: true }).click(); page.once('dialog', d => d.accept());
  await page.getByRole('button', { name: 'Przyjmij odczytany profil', exact: true }).click(); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeEnabled(); expect(writes).toBe(1);
});
test('dirty tenant switch cancellation preserves edits then acceptance clears them', async ({ page }) => {
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Tylko A');
  page.once('dialog', d => d.dismiss()); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(tenantB);
  await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Tylko A'); await expect(page.getByRole('combobox', { name: 'Aktywny tenant', exact: true })).toHaveValue(tenantA);
  page.once('dialog', d => d.accept()); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(tenantB); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('');
});
test('Admin can delegate when profile read is denied and products are unavailable', async ({ page }) => {
  await page.route('**/api/tenant/seller-profile', route => route.fulfill({ status: 403, json: { permission: 'SellerProfile.Manage' } }));
  await page.route(`**/api/tenants/${tenantA}/users`, route => route.fulfill({ json: [{ userId: 'target', login: 'Cel' }] }));
  let value = 'Inherit', version: string | null = null;
  await page.route(`**/api/tenants/${tenantA}/users/target/permissions**`, async route => {
    if (route.request().method() === 'PUT') { const body = route.request().postDataJSON(); expect(body.version).toBe(version); value = body.value; version = 'AAAAAAAAAAE='; return route.fulfill({ json: {} }); }
    return route.fulfill({ json: [{ permission: 'SellerProfile.Manage', override: value, effective: value === 'Allow', version }] });
  });
  await page.getByRole('button', { name: 'Ustawienia', exact: true }).click(); await page.getByRole('link', { name: 'Profil sprzedawcy', exact: true }).click();
  await expect(page.getByRole('alert')).toBeVisible(); await page.getByRole('button', { name: 'Uprawnienia profilu sprzedawcy', exact: true }).click();
  const dialog = page.getByRole('dialog', { name: 'Uprawnienia profilu sprzedawcy', exact: true }); await dialog.getByRole('combobox').first().selectOption('target');
  const select = dialog.getByRole('combobox').nth(1);
  for (const right of ['Allow', 'Deny', 'Inherit']) { await select.selectOption(right); await expect(select).toHaveValue(right); await expect(select).toBeEnabled(); }
  await dialog.getByRole('button', { name: 'Zamknij uprawnienia' }).click(); await expect(page.getByRole('combobox', { name: 'Aktywny tenant', exact: true })).toHaveValue(tenantA);
});
test('success of an older save keeps newer local input', async ({ page }) => {
  let release!: () => void; const gate = new Promise<void>(r => { release = r; }); let arrived!: () => void; const sent = new Promise<void>(r => { arrived = r; });
  await page.route('**/api/tenant/seller-profile', async route => {
    if (route.request().method() === 'GET') return route.fulfill({ json: missing() });
    const body = route.request().postDataJSON(); arrived(); await gate; return route.fulfill({ json: { ...missing(), status: 'Present', data: body.data, version: 'AAAAAAAAAAE=' } });
  });
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Wysłane'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click(); await sent;
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Nowsze'); release(); await expect(page.getByRole('status')).toContainText('Zapisano'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Nowsze');
});
test('late read from A cannot replace data after A to B to A, even when fetch ignores Abort', async ({ page }) => {
  await page.addInitScript(() => { const original = window.fetch.bind(window); window.fetch = (input, init) => typeof input === 'string' && input.includes('/seller-profile') ? original(input, { ...init, signal: undefined }) : original(input, init); });
  let first = true, release!: () => void, arrived!: () => void; const gate = new Promise<void>(r => { release = r; }), held = new Promise<void>(r => { arrived = r; });
  await page.route('**/api/tenant/seller-profile', async route => {
    const id = route.request().headers()['x-tenant-id']; const stale = first; first = false;
    if (stale) { arrived(); await gate; }
    return route.fulfill({ json: { ...missing(), status: 'Present', data: { ...empty(), name: stale ? 'Stare A' : id === tenantA ? 'Aktualne A' : 'Aktualne B' }, version: 'AAAAAAAAAAE=' } });
  });
  await page.goto('/app/settings/seller-profile'); await held;
  const selector = page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }); await selector.selectOption(tenantB); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Aktualne B');
  await selector.selectOption(tenantA); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Aktualne A'); release();
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Lokalne A'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Lokalne A');
});
test('confirmed session expiration clears dirty profile without a leave prompt', async ({ page, sessionApi }) => {
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Prywatne dane A'); sessionApi.revokeAll();
  await page.evaluate(() => document.dispatchEvent(new Event('visibilitychange')));
  await expect(page.getByRole('heading', { name: 'Zaloguj się', exact: true })).toBeVisible(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveCount(0);
});
for (const status of [200, 401, 403, 500]) test(`a late initial read ${status} cannot replace a newer read in the same tenant generation`, async ({ page }) => {
  await page.addInitScript(() => { const original = window.fetch.bind(window); window.fetch = (input, init) => typeof input === 'string' && input.includes('/seller-profile') ? original(input, { ...init, signal: undefined }) : original(input, init); });
  await page.reload();
  let first = true, release!: () => void, entered!: () => void; const gate = new Promise<void>(r => { release = r; }), held = new Promise<void>(r => { entered = r; });
  await page.route('**/api/tenant/seller-profile', async route => {
    const stale = first; first = false; if (stale) { entered(); await gate; }
    return route.fulfill({ status: stale ? status : 200, json: { ...missing(), status: 'Present', data: { ...empty(), name: stale ? 'Old response' : 'New response' }, version: 'AAAAAAAAAAE=' } });
  });
  await page.getByRole('button', { name: 'Ustawienia', exact: true }).click(); await page.getByRole('link', { name: 'Profil sprzedawcy', exact: true }).click(); await held;
  await page.getByRole('button', { name: 'Pobierz profil', exact: true }).click(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('New response');
  const received = page.waitForResponse(r => r.url().endsWith('/seller-profile')); release(); await received;
  await page.getByLabel('Nazwa sprzedawcy', { exact: true }).focus(); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('New response');
});
