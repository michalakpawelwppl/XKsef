import { test, expect, type Page } from '@playwright/test';
import { randomUUID } from 'node:crypto';

async function request(page: Page, path: string, method = 'GET', body?: unknown, tenant?: string) {
  return page.evaluate(async ({ path, method, body, tenant }) => {
    const csrf = method === 'GET' ? null : await (await fetch('/api/browser-auth/csrf')).json();
    const response = await fetch(path, { method, headers: { ...(tenant ? { 'X-Tenant-Id': tenant } : {}), ...(body === undefined ? {} : { 'Content-Type': 'application/json' }), ...(csrf ? { 'X-CSRF-TOKEN': csrf.requestToken } : {}) }, body: body === undefined ? undefined : JSON.stringify(body) });
    return { status: response.status, data: response.status === 204 ? null : await response.json() };
  }, { path, method, body, tenant });
}
function nip() { for (;;) { const value = '9' + String(Math.floor(Math.random() * 1e8)).padStart(8, '0'); const digit = [6,5,7,2,3,4,5,6,7].reduce((sum,w,i) => sum + w * Number(value[i]), 0) % 11; if (digit < 10) return value + digit; } }

for (const denied of [false, true]) test(`existing React form preserves and copies persisted sources with Products.Read ${denied ? 'denied' : 'allowed'}`, async ({ page }) => {
  const login = 'source-' + randomUUID().replaceAll('-', ''), password = 'Synthetic-Source-123!';
  await page.goto('/login'); expect((await request(page, '/api/browser-auth/register', 'POST', { login, email: login + '@example.invalid', password })).status).toBe(201);
  await page.getByLabel('Login', { exact: true }).fill(login); await page.getByLabel('Hasło', { exact: true }).fill(password); await page.getByRole('button', { name: 'Zaloguj', exact: true }).click(); await expect(page.locator('.session-user')).toHaveText(login);
  const company = await request(page, '/api/tenants', 'POST', { name: 'Synthetic sources', nip: nip(), taxEntityName: 'Synthetic sources' }); expect(company.status).toBe(201); const tenant = company.data.tenantId;
  const product = await request(page, '/api/products', 'POST', { productId: randomUUID(), data: { name: 'Canonical source', unit: 'szt.', description: 'Catalog description only', defaultTaxCode: '23' }, prices: [{ currency: 'PLN', amount: '12.12345678', priceBasis: 'Gross' }] }, tenant); expect(product.status).toBe(201);
  const lineId = randomUUID(); const resolved = await request(page, '/api/sales-invoices/product-selections/resolve', 'POST', { invoiceId: null, invoiceVersion: null, currency: 'PLN', items: [{ lineId, productId: product.data.current.id, productVersion: product.data.current.version, kind: 'Select', groups: [], line: { id: lineId, quantity: null, taxCode: '23', priceBasis: 'Net' } }] }, tenant); expect(resolved.status).toBe(200);
  const created = await request(page, '/api/sales-invoices', 'POST', { invoiceId: randomUUID(), operationId: randomUUID(), data: { plannedIssueDate: '2026-12-18', currency: 'PLN', lines: [{ ...resolved.data.items[0].proposal, sourceSelection: [resolved.data.items[0].selection] }], productSelectionContexts: [resolved.data.context] } }, tenant); expect(created.status).toBe(201); const invoice = created.data.current;
  expect(invoice.draft.lines[0].sourceProductId).toBe(product.data.current.id); expect(JSON.stringify(invoice.draft.lines[0].productSourceSnapshot)).not.toContain('Catalog description only');
  expect((await request(page, `/api/products/${product.data.current.id}/active-status`, 'PUT', { isActive: false, version: product.data.current.version }, tenant)).status).toBe(200);
  if (denied) { const me = await request(page, '/api/browser-auth/me'); expect((await request(page, `/api/tenants/${tenant}/users/${me.data.userId}/permissions/Products.Read`, 'PUT', { value: 'Deny' }, tenant)).status).toBe(200); }
  await page.goto('/app/invoices/sales'); await page.getByRole('combobox', { name: 'Aktywny tenant', exact: true }).selectOption(tenant); await page.goto(`/app/sales-drafts/${invoice.id}`);
  const cell = page.locator('.ag-row[row-index="0"] [col-id="description"]'); await expect(cell).toHaveText('Canonical source'); await cell.click(); await cell.press('F2'); await cell.locator('input').fill('Later manual name'); await cell.locator('input').press('Enter');
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).first().click(); const copied = page.locator('.ag-row[row-index="1"] [col-id="description"]'); await expect(copied.locator('input')).toHaveValue('Later manual name'); await copied.locator('input').press('Tab'); await expect(copied).toHaveText('Later manual name');
  const saving = page.waitForResponse(r => r.url().endsWith(`/api/sales-invoices/${invoice.id}`) && r.request().method() === 'PUT'); await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); const response = await saving; expect(response.status()).toBe(200);
  const body = response.request().postDataJSON(); expect(body.draft.lines[0]).not.toHaveProperty('productSourceSnapshot'); expect(body.draft.lines[1].copySourceLineId).toBe(lineId);
  const saved = await response.json(); expect(saved.draft.lines).toHaveLength(2); for (const line of saved.draft.lines) { expect(line.sourceProductId).toBe(product.data.current.id); expect(line.description).toBe('Later manual name'); expect(line.unitPrice).toBe('12.12345678'); expect(line.productSourceSnapshot).toEqual(invoice.draft.lines[0].productSourceSnapshot); expect(line.sourceSelection).toBeUndefined(); }
  const reopened = await request(page, `/api/sales-invoices/${invoice.id}`, 'GET', undefined, tenant); expect(reopened.status).toBe(200); expect(reopened.data.draft.lines).toHaveLength(2);
});
