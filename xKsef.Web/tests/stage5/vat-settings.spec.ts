import { test, expect, type Page, type BrowserContext } from '@playwright/test';
import { randomUUID } from 'node:crypto';

test.describe.configure({ mode: 'serial' });
const prefix = 'stage5-' + randomUUID().replaceAll('-', '');
const adminLogin = prefix + '-admin', userLogin = prefix + '-user', password = 'Synthetic-Vat-Test-123!';
let admin: Page, user: Page, adminContext: BrowserContext, userContext: BrowserContext, tenantA: string, tenantB: string, invoiceId: string;
async function request(page: Page, path: string, method = 'GET', body?: unknown, tenant?: string) {
  return page.evaluate(async ({ path, method, body, tenant }) => {
    const csrf = method === 'GET' ? null : await (await fetch('/api/browser-auth/csrf')).json();
    const response = await fetch(path, { method, headers: { ...(body !== undefined ? { 'Content-Type': 'application/json' } : {}), ...(csrf ? { 'X-CSRF-TOKEN': csrf.requestToken } : {}), ...(tenant ? { 'X-Tenant-Id': tenant } : {}) }, body: body === undefined ? undefined : JSON.stringify(body) });
    return { status: response.status, data: response.status === 204 ? null : await response.json() };
  }, { path, method, body, tenant });
}
async function login(page: Page, name: string) {
  await page.goto('/login'); await page.getByLabel('Login', { exact: true }).fill(name); await page.getByLabel('Hasło', { exact: true }).fill(password);
  const response = page.waitForResponse(r => r.url().endsWith('/api/browser-auth/login'));
  await page.getByRole('button', { name: 'Zaloguj', exact: true }).click(); expect((await response).status()).toBe(200); await expect(page.locator('.session-user')).toHaveText(name);
}
async function logout(page: Page) {
  const response = page.waitForResponse(r => r.url().endsWith('/api/browser-auth/logout'));
  await page.getByRole('button', { name: 'Wyloguj', exact: true }).click(); expect((await response).status()).toBe(204);
  await expect(page.getByLabel('Login', { exact: true })).toBeVisible();
}
async function settings(page: Page, tenant = tenantA) {
  await page.goto('/app/settings/vat');
  await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(tenant);
  await expect(page.getByRole('heading', { name: 'Ustawienia VAT', exact: true })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Zapisz moje preferencje', exact: true })).toBeVisible();
}
async function salesList(page: Page) {
  await page.getByTitle('Handel', { exact: true }).click(); await page.getByRole('link', { name: 'Sprzedaż', exact: true }).click();
  await expect(page.getByRole('combobox', { name: 'Aktywny tenant', exact: true })).toHaveValue(tenantA);
}
async function newInvoice(page: Page) { await salesList(page); await page.getByRole('link', { name: 'Nowa faktura', exact: true }).click(); }
const company = () => admin.getByLabel('Ustawienia VAT firmy', { exact: true });
const own = () => user.getByLabel('Moje preferencje VAT', { exact: true });
async function save(page: Page, label: string) {
  const response = page.waitForResponse(r => r.url().includes('/api/vat-settings/') && r.request().method() === 'PUT');
  await page.getByRole('button', { name: label, exact: true }).click(); expect((await response).status()).toBe(200);
  await expect(page.getByRole('status')).toContainText(/Zapisano|Przywrócono/);
}
async function edit(page: Page, row: number, field: string, value: string) {
  const cell = page.locator(`.ag-row[row-index="${row}"] [col-id="${field}"]`); await cell.click(); await cell.press('F2'); await cell.locator('input').fill(value); await cell.locator('input').press('Enter');
}
test.beforeAll(async ({ browser }) => {
  adminContext = await browser.newContext({ baseURL: 'https://localhost:7183', ignoreHTTPSErrors: true, viewport: { width: 1600, height: 1000 } });
  userContext = await browser.newContext({ baseURL: 'https://localhost:7183', ignoreHTTPSErrors: true, viewport: { width: 1600, height: 1000 } });
  for (const context of [adminContext, userContext]) await context.route('**/*', route => new URL(route.request().url()).origin === 'https://localhost:7183' ? route.continue() : route.abort());
  admin = await adminContext.newPage(); user = await userContext.newPage();
  for (const [page, name] of [[admin, adminLogin], [user, userLogin]] as const) {
    await page.goto('/login'); const response = await request(page, '/api/browser-auth/register', 'POST', { login: name, email: name + '@example.invalid', password }); expect(response.status).toBe(201);
  }
  await login(admin, adminLogin);
  const a = await request(admin, '/api/tenants', 'POST', { name: 'VAT firma A', nip: '8567346215', taxEntityName: 'VAT A' }); expect(a.status).toBe(201); tenantA = a.data.tenantId;
  const b = await request(admin, '/api/tenants', 'POST', { name: 'VAT firma B', nip: '5260250995', taxEntityName: 'VAT B' }); expect(b.status).toBe(201); tenantB = b.data.tenantId;
  expect((await request(admin, `/api/tenants/${tenantA}/users`, 'POST', { identifier: userLogin, role: 'User' })).status).toBe(201);
  await login(user, userLogin);
});
test.afterAll(async () => { await adminContext?.close(); await userContext?.close(); });

test('administrator configures availability order and default, persisted after login', async () => {
  await settings(admin);
  await expect(company().locator('tbody tr')).toHaveCount(14);
  await company().getByRole('checkbox', { name: 'Dostępność VAT 23', exact: true }).uncheck();
  await company().getByRole('combobox', { name: 'Domyślny VAT firmy', exact: true }).selectOption('8');
  const up = company().getByRole('button', { name: 'Przesuń VAT 8 w górę', exact: true });
  while (await up.isEnabled()) await up.click();
  await save(admin, 'Zapisz ustawienia firmy');
  await expect(company().locator('tbody tr').first().locator('th')).toHaveText('8');
  await logout(admin); await login(admin, adminLogin); await settings(admin);
  await expect(company().getByRole('checkbox', { name: 'Dostępność VAT 23', exact: true })).not.toBeChecked();
  await expect(company().getByRole('combobox', { name: 'Domyślny VAT firmy', exact: true })).toHaveValue('8');
});
test('user preferences stay private, cannot enable a disabled rate and reset to company settings', async () => {
  await settings(user);
  await expect(own().getByRole('combobox', { name: 'Domyślny VAT użytkownika', exact: true }).locator('option[value="23"]')).toHaveCount(0);
  await own().getByRole('combobox', { name: 'Domyślny VAT użytkownika', exact: true }).selectOption('5');
  await own().getByRole('button', { name: 'Przesuń VAT 5 w górę', exact: true }).click();
  await save(user, 'Zapisz moje preferencje');
  await expect(user.getByText('Domyślny VAT dla nowych pozycji:')).toContainText('5');
  const response = await request(user, '/api/vat-settings/company', 'PUT', { settings: { defaultCode: '5' }, version: null }, tenantA); expect(response.status).toBe(403);
  await expect(user.getByRole('combobox', { name: 'Aktywny tenant', exact: true })).toHaveValue(tenantA);
  await settings(admin); await expect(admin.getByText('Domyślny VAT dla nowych pozycji:')).toContainText('8');
  await logout(user); await login(user, userLogin); await settings(user);
  await expect(own().getByRole('combobox', { name: 'Domyślny VAT użytkownika', exact: true })).toHaveValue('5');
  await save(user, 'Resetuj moje preferencje'); await expect(user.getByText('Domyślny VAT dla nowych pozycji:')).toContainText('8');
  await settings(admin, tenantB); await expect(company().getByRole('checkbox', { name: 'Dostępność VAT 23', exact: true })).toBeChecked();
  await expect(company().getByRole('combobox', { name: 'Domyślny VAT firmy', exact: true })).toHaveValue('');
});
test('invoice uses configured defaults and preserves stored rates after settings change', async () => {
  await settings(admin); await admin.getByRole('button', { name: 'Ustawienia', exact: true }).click(); await admin.getByRole('link', { name: 'VAT', exact: true }).click();
  await newInvoice(admin); await expect(admin.getByRole('heading', { name: 'Nowa faktura sprzedaży', exact: true })).toBeVisible();
  await expect(admin.locator('.ag-row[row-index="0"] [col-id="taxCode"]')).toHaveText('8');
  await edit(admin, 0, 'description', 'Pozycja zachowana'); await edit(admin, 0, 'quantity', '1'); await edit(admin, 0, 'unitPrice', '10');
  await admin.getByRole('button', { name: 'Dodaj pozycję', exact: true }).click();
  await expect(admin.locator('.ag-row[row-index="1"] [col-id="taxCode"]')).toHaveText('8');
  await edit(admin, 1, 'description', 'Druga pozycja'); await edit(admin, 1, 'quantity', '1'); await edit(admin, 1, 'unitPrice', '10');
  await admin.getByLabel('Nazwa nabywcy', { exact: true }).fill('Nabywca testowy');
  const created = admin.waitForResponse(r => new URL(r.url()).pathname === '/api/sales-invoices' && r.request().method() === 'POST');
  await admin.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); const response = await created; expect(response.status()).toBe(201); invoiceId = (await response.json()).current.id;
  await expect(admin).toHaveURL(/\/app\/invoices\/sales$/);
  await settings(admin); await company().getByRole('checkbox', { name: 'Dostępność VAT 8', exact: true }).uncheck(); await company().getByRole('combobox', { name: 'Domyślny VAT firmy', exact: true }).selectOption('5'); await save(admin, 'Zapisz ustawienia firmy');
  await salesList(admin); await admin.locator(`.ag-row[row-id*="${invoiceId}"] [col-id="invoiceNumber"]`).dblclick(); await expect(admin.locator('.ag-row[row-index="0"] [col-id="taxCode"]')).toHaveText('8');
  const preserved = admin.locator('.ag-row[row-index="0"] [col-id="taxCode"]'); await preserved.click(); await preserved.press('F2'); await admin.keyboard.press('Enter'); await expect(preserved).toHaveText('8');
  await expect(admin.locator('.ag-row[row-index="1"] [col-id="taxCode"]')).toHaveText('8');
  await admin.getByRole('button', { name: 'Dodaj pozycję', exact: true }).click(); await expect(admin.locator('.ag-row[row-index="2"] [col-id="taxCode"]')).toHaveText('5');
  await admin.getByRole('button', { name: 'Usuń pozycję', exact: true }).last().click();
  const saved = admin.waitForResponse(r => r.url().endsWith('/api/sales-invoices/' + invoiceId) && r.request().method() === 'PUT'); await admin.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); expect((await saved).status()).toBe(200);
});
test('exemption catalog, custom text and explicit omission work in the invoice', async () => {
  await expect(admin).toHaveURL(/\/app\/invoices\/sales$/); await settings(admin);
  await company().getByRole('combobox', { name: 'Domyślny VAT firmy', exact: true }).selectOption('zw');
  await company().getByRole('combobox', { name: 'Domyślna podstawa zwolnienia firmy', exact: true }).selectOption('custom');
  await company().getByLabel('Własna treść podstawy', { exact: true }).fill('Treść wybrana przez użytkownika'); await save(admin, 'Zapisz ustawienia firmy');
  await newInvoice(admin); await expect(admin.locator('.ag-row[row-index="0"] [col-id="taxCode"]')).toHaveText('zw');
  await admin.getByRole('button', { name: 'Szczegóły', exact: true }).click(); const panel = admin.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  await expect(panel.getByLabel('Treść podstawy', { exact: true })).toHaveValue('Treść wybrana przez użytkownika');
  await panel.getByLabel('Podstawa zwolnienia', { exact: true }).selectOption('none'); await expect(panel.getByLabel('Treść podstawy', { exact: true })).toHaveCount(0);
  await panel.getByLabel('Podstawa zwolnienia', { exact: true }).selectOption('custom'); await panel.getByLabel('Rodzaj podstawy', { exact: true }).selectOption('EuDirective'); await panel.getByLabel('Treść podstawy', { exact: true }).fill('Własna podstawa B');
  await edit(admin, 0, 'description', 'Zwolniona pozycja'); await edit(admin, 0, 'quantity', '1'); await edit(admin, 0, 'unitPrice', '10'); await admin.getByLabel('Nazwa nabywcy', { exact: true }).fill('Nabywca testowy');
  const saved = admin.waitForResponse(r => new URL(r.url()).pathname === '/api/sales-invoices' && r.request().method() === 'POST'); await admin.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
  const response = await saved; expect(response.status()).toBe(201); const data = (await response.json()).current; expect(data.draft.lines[0].exemptionBasis).toMatchObject({ kind: 'EuDirective', text: 'Własna podstawa B' });
});
