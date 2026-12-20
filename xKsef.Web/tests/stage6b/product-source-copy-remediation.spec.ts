import { test, expect, type Page } from '@playwright/test';
import { randomUUID } from 'node:crypto';
import { duplicateDraftLine, writeDraft } from '../../src/features/salesInvoices/productSources';
import type { Draft, Line } from '../../src/features/salesInvoices/types';

async function request(page: Page, path: string, method = 'GET', body?: unknown, tenant?: string) {
  return page.evaluate(async ({ path, method, body, tenant }) => {
    const csrf = method === 'GET' ? null : await (await fetch('/api/browser-auth/csrf')).json();
    const response = await fetch(path, { method, headers: { ...(tenant ? { 'X-Tenant-Id': tenant } : {}), ...(body === undefined ? {} : { 'Content-Type': 'application/json' }), ...(csrf ? { 'X-CSRF-TOKEN': csrf.requestToken } : {}) }, body: body === undefined ? undefined : JSON.stringify(body) });
    return { status: response.status, data: response.status === 204 ? null : await response.json() };
  }, { path, method, body, tenant });
}
function nip() { for (;;) { const p = '9' + String(Math.floor(Math.random() * 1e8)).padStart(8, '0'), digit = [6,5,7,2,3,4,5,6,7].reduce((n,w,i) => n + w * Number(p[i]), 0) % 11; if (digit < 10) return p + digit; } }
async function setup(page: Page) {
  const login = 'copy-' + randomUUID().replaceAll('-', ''), password = 'Synthetic-Copy-123!';
  await page.goto('/login'); expect((await request(page, '/api/browser-auth/register', 'POST', { login, email: login + '@example.invalid', password })).status).toBe(201);
  expect((await request(page, '/api/browser-auth/login', 'POST', { login, password })).status).toBe(200);
  const t = await request(page, '/api/tenants', 'POST', { name: 'Synthetic copy lifecycle', nip: nip(), taxEntityName: 'Synthetic copy lifecycle' }); expect(t.status).toBe(201); return t.data.tenantId as string;
}
async function product(page: Page, tenant: string, name: string) {
  const result = await request(page, '/api/products', 'POST', { productId: randomUUID(), data: { name, defaultTaxCode: '23' }, prices: [{ currency: 'PLN', amount: '12.12345678', priceBasis: 'Gross' }] }, tenant); expect(result.status).toBe(201); return result.data;
}
async function resolve(page: Page, tenant: string, p: any, line: Line, priorContexts: unknown[] = []) {
  const r = await request(page, '/api/sales-invoices/product-selections/resolve', 'POST', { invoiceId: null, invoiceVersion: null, currency: 'PLN', priorContexts, items: [{ lineId: line.id, productId: p.current.id, productVersion: p.current.version, kind: 'Select', groups: [], line }] }, tenant); expect(r.status).toBe(200); return r.data;
}
test('unsaved copies retain their captured product after original reselect and repeated copying', async ({ page }) => {
  const tenant = await setup(page), a = await product(page, tenant, 'Captured A'), b = await product(page, tenant, 'Later B');
  const first = await resolve(page, tenant, a, { id: randomUUID(), quantity: '0.125', taxCode: '23', priceBasis: 'Net' } as Line);
  const draft = { currency: 'PLN', plannedIssueDate: '2026-12-19', lines: [{ ...first.items[0].proposal, sourceSelection: [first.items[0].selection] }], productSelectionContexts: [first.context] } as Draft;
  const copied = duplicateDraftLine(draft, draft.lines[0]);
  const second = await resolve(page, tenant, b, copied.lines[0], [first.context]);
  copied.lines[0] = { ...second.items[0].proposal, sourceSelection: [first.items[0].selection, second.items[0].selection] }; copied.productSelectionContexts!.push(second.context);
  const twice = duplicateDraftLine(copied, copied.lines[1]); twice.lines[1].description = 'Manual first copy';
  const saved = await request(page, '/api/sales-invoices', 'POST', { invoiceId: randomUUID(), operationId: randomUUID(), data: writeDraft(twice) }, tenant); expect(saved.status).toBe(201);
  expect(saved.data.current.draft.lines[0].sourceProductId).toBe(b.current.id);
  for (const line of saved.data.current.draft.lines.slice(1)) { expect(line.sourceProductId).toBe(a.current.id); expect(line.productSourceSnapshot.name.value).toBe('Captured A'); expect(Number(line.quantity)).toBe(0.125); expect(line.unitPrice).toBe('12.12345678'); }
  expect(saved.data.current.draft.lines[1].description).toBe('Manual first copy'); expect(saved.data.current.draft.lines[2].description).toBe('Captured A');
});
test('deleting an unsaved source and all copies leaves a valid independent manual invoice', async ({ page }) => {
  const tenant = await setup(page), p = await product(page, tenant, 'Removed source'), first = await resolve(page, tenant, p, { id: randomUUID(), taxCode: '23', priceBasis: 'Net' } as Line);
  const draft = { currency: 'PLN', lines: [{ ...first.items[0].proposal, sourceSelection: [first.items[0].selection] }], productSelectionContexts: [first.context] } as Draft;
  const copied = duplicateDraftLine(draft, draft.lines[0]); copied.lines = [{ id: randomUUID(), description: 'Manual remaining line', quantity: '1', unitPrice: '5', taxCode: '23', priceBasis: 'Net' } as Line];
  expect((await request(page, '/api/products/' + p.current.id, 'PUT', { productId: p.current.id, version: p.current.version, data: { ...p.current.data, name: 'Unrelated later edit' }, prices: p.current.prices }, tenant)).status).toBe(200);
  const saved = await request(page, '/api/sales-invoices', 'POST', { invoiceId: randomUUID(), operationId: randomUUID(), data: writeDraft(copied) }, tenant); expect(saved.status).toBe(201);
  const line = saved.data.current.draft.lines[0]; expect(line.description).toBe('Manual remaining line'); expect(line.sourceProductId).toBeUndefined(); expect(line.productSourceSnapshot).toBeUndefined(); expect(saved.data.current.draft.productCopySources).toBeUndefined();
});
test('copied LinkCreated preserves manual finance and qualification after default transport omission', async ({ page }) => {
  const tenant = await setup(page), original = { id: randomUUID(), description: 'Manual link value', unit: null, discount: null, quantity: null, unitPrice: '77', taxCode: '8', priceBasis: 'Net', annex15: { value: 'Unknown', confirm: false } } as Line;
  const created = await request(page, '/api/products', 'POST', { productId: randomUUID(), data: { name: 'Catalog prefill edited', defaultTaxCode: '23' }, prices: [], createSource: { kind: 'LocalLine', lineId: original.id } }, tenant); expect(created.status).toBe(201);
  const linked = await request(page, '/api/sales-invoices/product-selections/resolve', 'POST', { currency: 'PLN', items: [{ lineId: original.id, productId: created.data.current.id, productVersion: created.data.current.version, kind: 'LinkCreated', groups: [], line: original, creationIdentity: created.data.creationIdentity }] }, tenant); expect(linked.status).toBe(200);
  const draft = { currency: 'PLN', lines: [{ ...linked.data.items[0].proposal, sourceSelection: [linked.data.items[0].selection] }], productSelectionContexts: [linked.data.context] } as Draft;
  const copied = duplicateDraftLine(draft, draft.lines[0]), payload = writeDraft(copied);
  expect(payload.lines[1]).not.toHaveProperty('priceBasis'); expect(payload.lines[1]).not.toHaveProperty('annex15');
  const saved = await request(page, '/api/sales-invoices', 'POST', { invoiceId: randomUUID(), operationId: randomUUID(), data: payload }, tenant); expect(saved.status).toBe(201);
  for (const line of saved.data.current.draft.lines) {
    expect(line.sourceProductId).toBe(created.data.current.id); expect(line.description).toBe(original.description); expect(line.quantity).toBeNull();
    expect(Number(line.unitPrice)).toBe(77); expect(line.priceBasis).toBe('Net'); expect(line.taxCode).toBe('8'); expect(line.annex15.value).toBe('Unknown');
  }
});
