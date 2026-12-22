import { test, expect, type BrowserContext } from '@playwright/test';
import { account, tenant, request, createProduct, openNew, reopen, edit, select, cell, save, sqlLines } from './realFixture';

let cookies: Awaited<ReturnType<BrowserContext['cookies']>>;
test.beforeAll(async ({ browser }) => { const context = await browser.newContext({ ignoreHTTPSErrors: true }); cookies = await account(context); await context.close(); });
test.beforeEach(async ({ page }) => { await page.context().addCookies(cookies); });

test('S6C-R01 real increment reaches decimal(22,6) maximum without resolving or refreshing the saved source', async ({ page }, info) => {
  const company = await tenant(page), p = await createProduct(page, company, 'R01 exact maximum', '0');
  await openNew(page); await select(page, 0, p.data.name); await edit(page, 0, 'quantity', '9999999999999998.999999');
  await edit(page, 0, 'discount', '7.25'); const initial = await save(page), beforeSql = sqlLines(company, initial.id);
  await reopen(page, initial.id); const resolves: unknown[] = [];
  page.on('request', r => { if (new URL(r.url()).pathname.endsWith('/product-selections/resolve')) resolves.push(r.postDataJSON()); });
  await expect(page.getByRole('button', { name: 'Wybierz produkty', exact: true })).toBeEnabled();
  await page.getByRole('button', { name: 'Wybierz produkty', exact: true }).click(); const picker = page.getByRole('dialog', { name: 'Wybierz produkty', exact: true });
  await picker.getByLabel('Wybierz ' + p.data.name, { exact: true }).check(); await picker.getByRole('button', { name: 'Dodaj wybrane', exact: true }).click();
  await picker.getByLabel('Sposób dodania ' + p.data.name).selectOption('increment'); await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click();
  await expect(picker).toHaveCount(0); expect(resolves).toHaveLength(0); const final = await save(page);
  expect(final.draft.lines).toEqual([{ ...initial.draft.lines[0], quantity: '9999999999999999.999999' }]);
  const reread = await request(page, '/api/sales-invoices/' + final.id, 'GET', undefined, company); expect(reread.status).toBe(200); expect(reread.data.draft).toEqual(final.draft);
  const rows = sqlLines(company, final.id); expect(rows).toEqual([{ ...beforeSql[0], Quantity: '9999999999999999.999999' }]);
  await reopen(page, final.id); await expect(cell(page, 0, 'description')).toHaveText(p.data.name);
  await info.attach('R01 exact maximum SQL', { body: JSON.stringify({ beforeSql, rows, resolved: resolves.length, draft: final.draft }), contentType: 'application/json' });
});

test('S6C-R01 real mixed overflow preserves local and SQL state, then correction saves all chosen products', async ({ page }, info) => {
  const company = await tenant(page), p = await createProduct(page, company, 'R01 original at maximum', '0'), q = await createProduct(page, company, 'R01 additional product', '0');
  await openNew(page); await select(page, 0, p.data.name); await edit(page, 0, 'quantity', '9999999999999999.999999');
  const initial = await save(page), beforeSql = sqlLines(company, initial.id); await reopen(page, initial.id);
  const priorText = await cell(page, 0, 'quantity').innerText(), resolves: unknown[] = [], writes: unknown[] = [];
  page.on('request', r => { const path = new URL(r.url()).pathname; if (path.endsWith('/product-selections/resolve')) resolves.push(r.postDataJSON()); if (path === '/api/sales-invoices/' + initial.id && r.method() === 'PUT') writes.push(r.postDataJSON()); });
  await expect(page.getByRole('button', { name: 'Wybierz produkty', exact: true })).toBeEnabled();
  await page.getByRole('button', { name: 'Wybierz produkty', exact: true }).click(); const picker = page.getByRole('dialog', { name: 'Wybierz produkty', exact: true });
  await picker.getByLabel('Wybierz ' + p.data.name, { exact: true }).check(); await picker.getByLabel('Wybierz ' + q.data.name, { exact: true }).check();
  await picker.getByRole('button', { name: 'Dodaj wybrane', exact: true }).click(); await picker.getByLabel('Sposób dodania ' + p.data.name).selectOption('increment');
  await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click(); await expect(picker.getByRole('alert')).toContainText('zakres');
  await expect(picker.getByLabel('Sposób dodania ' + p.data.name)).toHaveValue('increment'); await expect(cell(page, 0, 'quantity')).toHaveText(priorText);
  await expect(cell(page, 1, 'description')).toHaveCount(0); expect(resolves).toHaveLength(0); expect(writes).toHaveLength(0);
  const unchanged = await request(page, '/api/sales-invoices/' + initial.id, 'GET', undefined, company); expect(unchanged.status).toBe(200); expect(unchanged.data.version).toBe(initial.version); expect(unchanged.data.draft).toEqual(initial.draft); expect(sqlLines(company, initial.id)).toEqual(beforeSql);
  await picker.getByLabel('Sposób dodania ' + p.data.name).selectOption('new'); await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click(); await expect(picker).toHaveCount(0);
  expect(resolves).toHaveLength(1); expect(writes).toHaveLength(0); const final = await save(page); expect(writes).toHaveLength(1);
  expect(final.draft.lines).toHaveLength(3); expect(final.draft.lines[0]).toEqual(initial.draft.lines[0]); expect(final.draft.lines.slice(1).map(l => ({ source: l.sourceProductId, quantity: l.quantity }))).toEqual([{ source: p.id, quantity: '1' }, { source: q.id, quantity: '1' }]);
  const rows = sqlLines(company, final.id); expect(rows).toHaveLength(3); expect(rows.find(l => l.Id.toLowerCase() === initial.draft.lines[0].id)).toEqual(beforeSql[0]);
  expect(rows.filter(l => l.Id.toLowerCase() !== initial.draft.lines[0].id).map(l => ({ source: l.SourceProductId?.toLowerCase(), quantity: l.Quantity })).sort((a, b) => a.source!.localeCompare(b.source!))).toEqual([{ source: p.id, quantity: '1.000000' }, { source: q.id, quantity: '1.000000' }].sort((a, b) => a.source.localeCompare(b.source)));
  await reopen(page, final.id); await expect(cell(page, 0, 'description')).toHaveText(p.data.name);
  await info.attach('R01 atomic rejection and corrected SQL', { body: JSON.stringify({ beforeSql, unchangedVersion: unchanged.data.version, finalVersion: final.version, rows, resolves: resolves.length, writes: writes.length }), contentType: 'application/json' });
});
