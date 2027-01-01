import { expect, type Page } from '@playwright/test';
import { test, loginUser, tenantA } from '../fixtures/sharedBrowserSession';
import { newDraft } from '../../src/features/salesInvoices/formState';
const endpoint = '**/api/tenant/seller-profile';
const missing = () => ({ status: 'Missing', data: null, version: null, nip: '5261040828', canManage: true, dataFormatVersion: 1 });
test.beforeEach(async ({ page, sessionApi }) => {
  sessionApi.setTenants('user-A', [{ id: tenantA, name: 'Firma A', role: 'Admin' }]);
  await page.route(endpoint, route => route.fulfill({ json: missing() })); await page.goto('/login'); await loginUser(page, 'user-A');
});
async function open(page: Page) { await page.goto('/app/settings/seller-profile'); await expect(page.getByLabel('NIP', { exact: true })).toBeVisible(); }
for (const [code, expected] of [['SellerProfileLockUnavailable', 'chwilowo'], ['SellerProfileAlreadyExists', 'już utworzony'], ['SellerProfileVersionConflict', 'inną wersję']] as const) test(`profile conflict ${code} keeps exact input and offers explicit recovery`, async ({ page }) => {
  let writes = 0;
  await page.route(endpoint, route => { if (route.request().method() === 'GET') return route.fulfill({ json: missing() }); writes++; return route.fulfill({ status: 409, json: { code } }); });
  await open(page); const name = page.getByLabel('Nazwa sprzedawcy', { exact: true }); await name.fill('  exact raw local  '); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click();
  await expect(page.getByRole('alert')).toContainText(expected); await expect(name).toHaveValue('  exact raw local  '); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeEnabled(); expect(writes).toBe(1);
});
test('server issues focus the feedback list and provide a keyboard link to the current field', async ({ page }) => {
  let writes = 0;
  await page.route(endpoint, route => { if (route.request().method() === 'GET') return route.fulfill({ json: missing() }); writes++; return route.fulfill({ status: 400, json: { code: 'InvalidSellerProfile', issues: [{ path: 'data.contacts[0].email', code: 'InvalidEmailFormat', message: 'Sprawdź ten adres e-mail.' }] } }); });
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Retained name'); await page.getByRole('button', { name: 'Dodaj kontakt', exact: true }).click(); const email = page.getByLabel('E-mail kontaktu 1', { exact: true }); await email.fill('a@b'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click();
  const summary = page.getByLabel('Błędy profilu', { exact: true }); await expect(summary).toBeFocused(); await expect(email).toHaveAttribute('aria-invalid', 'true'); const id = await email.getAttribute('aria-describedby'); expect(id).toBeTruthy(); await expect(page.locator('[id="' + id + '"]')).toContainText('Sprawdź ten adres e-mail.');
  const link = summary.getByRole('link'); await link.focus(); await link.press('Enter'); await expect(email).toBeFocused(); await email.fill('new@value'); await expect(email).not.toHaveAttribute('aria-invalid', 'true'); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Retained name'); expect(writes).toBe(1);
});
test('local validation links each invalid control without moving focus while typing', async ({ page }) => {
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('N'.repeat(513)); await page.getByLabel('EORI', { exact: true }).fill('E'.repeat(257)); await page.getByRole('button', { name: 'Dodaj adres', exact: true }).click();
  for (const [label, value] of [['Adres — Kod kraju', 'pl'], ['Adres — Linia 1', 'A'.repeat(513)], ['Adres — Linia 2', 'B'.repeat(513)], ['Adres — GLN', 'G'.repeat(14)]]) await page.getByLabel(label, { exact: true }).fill(value);
  await page.getByRole('button', { name: 'Dodaj kontakt', exact: true }).click(); await page.getByLabel('E-mail kontaktu 1', { exact: true }).fill('invalid'); const phone = page.getByLabel('Telefon kontaktu 1', { exact: true }); await phone.fill('1'.repeat(17)); await expect(phone).toBeFocused();
  for (const label of ['Nazwa sprzedawcy', 'EORI', 'Adres — Kod kraju', 'Adres — Linia 1', 'Adres — Linia 2', 'Adres — GLN', 'E-mail kontaktu 1', 'Telefon kontaktu 1']) { const control = page.getByLabel(label, { exact: true }); await expect(control).toHaveAttribute('aria-invalid', 'true'); expect(await control.getAttribute('aria-describedby')).toBeTruthy(); }
  expect(await page.getByLabel('Błędy profilu', { exact: true }).getByRole('link').count()).toBe(8); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeDisabled();
});
test('uncertain response with issue-like content remains unknown and does not become a validation rejection', async ({ page }) => {
  let writes = 0;
  await page.route(endpoint, route => { if (route.request().method() === 'GET') return route.fulfill({ json: missing() }); writes++; return route.fulfill({ status: 503, json: { issues: [{ path: 'data.name', code: 'Unknown', message: 'Not a confirmed rejection' }] } }); });
  await open(page); await page.getByLabel('Nazwa sprzedawcy', { exact: true }).fill('Preserved unknown input'); await page.getByRole('button', { name: 'Zapisz profil', exact: true }).click();
  await expect(page.getByRole('alert')).toContainText('Wynik zapisu jest nieznany'); await expect(page.getByRole('button', { name: 'Zapisz profil', exact: true })).toBeDisabled(); await expect(page.getByLabel('Błędy profilu', { exact: true })).toHaveCount(0); await expect(page.getByLabel('Nazwa sprzedawcy', { exact: true })).toHaveValue('Preserved unknown input'); expect(writes).toBe(1);
});
for (const status of ['Draft', 'Approved']) test(`MissingProfile is informational for historical ${status} and preserves the snapshot`, async ({ page }) => {
  const id = '1c2a197b-75e2-47dc-9d65-a99102f38f49', historical = { name: 'Historical seller', identifierKind: 'Nip', identifier: '5261040828', address: { countryCode: 'PL', line1: 'Historical address', gln: 'ABC' }, eori: 'HIST', contacts: [{ email: 'old@source', phone: '+001' }] };
  const options = { seller: { name: null, identifierKind: 'Nip', identifier: historical.identifier }, sellerSource: { status: 'Missing' as const, data: null, sourceVersion: null, nip: historical.identifier, dataFormatVersion: 1 as const }, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [{ action: 'create', allowed: true, reasons: [] }] };
  const draft = { ...newDraft(options, '2026-12-31'), seller: historical, lines: [] }, before = JSON.stringify(draft);
  const money = { net: null, vat: null, gross: null, vatPln: null }; let writes = 0;
  await page.route('**/api/sales-invoices**', route => {
    const path = new URL(route.request().url()).pathname;
    if (path.endsWith('/form-options')) return route.fulfill({ json: options });
    if (path.endsWith('/preview')) return route.fulfill({ json: { calculationVersion: 'sales-v4', isComplete: false, resultsBeforeGlobalDiscount: false, totals: money, lines: [], taxSummaries: [], issues: [] } });
    if (route.request().method() !== 'GET') writes++;
    return route.fulfill({ json: { id, documentStatus: status, revision: 1, version: 'AAAAAAAAAAE=', draft, calculationVersion: 'sales-v4', calculationComplete: false, totals: money, lineResults: [], taxSummaries: [], calculationIssues: [], missingData: [], allowedActions: [{ action: 'read', allowed: true, reasons: [] }, { action: 'updateDraft', allowed: status === 'Draft', reasons: [] }], invoiceNumber: null } });
  });
  await page.goto('/app/sales-drafts/' + id); const region = page.getByRole('region', { name: 'Sprzedawca', exact: true }); await expect(region).toContainText('Historical seller'); await expect(region).toContainText('Brak profilu sprzedawcy'); await expect(region).toContainText('ABC'); expect(JSON.stringify(draft)).toBe(before); expect(writes).toBe(0);
});
