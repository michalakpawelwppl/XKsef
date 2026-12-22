import { expect } from '@playwright/test';
import { test, open, editor, selectFirst } from '../fixtures/productInvoiceApi';
import { calculate } from '../../src/features/salesInvoices/calculator';
const cell = (page: import('@playwright/test').Page, field: string, index = 0) => page.locator(`.ag-row[row-index="${index}"] [col-id="${field}"]`);

test.beforeEach(async ({ page, catalog }) => {
  for (const p of catalog.products) p.prices = [{ currency: 'PLN', amount: '0', priceBasis: 'Net' }];
  // Match server DTO null defaults after the existing compact writeDraft projection.
  await page.route('**/api/sales-invoices/preview', async route => {
    const d = route.request().postDataJSON().draft;
    d.lines = d.lines.map((l: object) => ({ quantity: null, unitPrice: null, discount: null, priceBasis: 'Net', ...l }));
    try { await route.fulfill({ json: calculate(d) }); }
    catch { await route.fulfill({ status: 400, json: { issues: [{ path: 'lines', code: 'Invalid', message: 'Technical input range' }] } }); }
  });
});
async function quantity(page: import('@playwright/test').Page, value: string) { const input = await editor(page, 'quantity'); await input.fill(value); await input.press('Enter'); }
async function repeated(page: import('@playwright/test').Page, mixed: boolean) {
  await page.getByRole('button', { name: 'Wybierz produkty', exact: true }).click();
  const picker = page.getByRole('dialog', { name: 'Wybierz produkty', exact: true });
  await picker.getByLabel('Wybierz Produkt 001', { exact: true }).check();
  if (mixed) await picker.getByLabel('Wybierz Produkt 002', { exact: true }).check();
  await picker.getByRole('button', { name: 'Dodaj wybrane', exact: true }).click();
  await picker.getByLabel('Sposób dodania Produkt 001', { exact: true }).selectOption('increment');
  return picker;
}
test('S6C-R01 mixed overflow retains all decisions and selection until the user corrects the choice', async ({ page, catalog }) => {
  await open(page); const response = page.waitForResponse(r => r.url().endsWith('/product-selections/resolve'));
  await selectFirst(page); const selection = (await (await response).json()).items[0].selection;
  const sentSelection = Object.fromEntries(Object.entries(selection).filter(([key, value]) => value !== null || !['explicitTaxCode', 'creationIdentity'].includes(key)));
  await quantity(page, '9999999999999999.999999');
  const picker = await repeated(page, true), before = structuredClone(catalog.resolves[0]);
  await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click();
  await expect(picker.getByRole('alert')).toContainText('zakres');
  await expect(picker.getByLabel('Sposób dodania Produkt 001')).toHaveValue('increment');
  expect(catalog.resolves).toHaveLength(1); expect(catalog.resolves[0]).toEqual(before); expect(catalog.writes).toHaveLength(0);
  expect(await page.locator('.ag-row[row-index="1"] [col-id="description"]').count()).toBe(0);
  await picker.getByLabel('Sposób dodania Produkt 001').selectOption('new');
  await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click(); await expect(picker).toHaveCount(0);
  expect(catalog.resolves).toHaveLength(2); expect(catalog.resolves[1].items.map(i => i.productId)).toEqual(catalog.products.slice(0, 2).map(p => p.id));
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect.poll(() => catalog.writes.length).toBe(1);
  expect(catalog.writes[0].lines.map(l => l.quantity)).toEqual(['9999999999999999.999999', '1', '1']);
  expect(catalog.writes[0].lines[0].sourceSelection).toEqual([sentSelection]);
});
test('S6C-R01 a refused increment can be cancelled without changing any invoice line', async ({ page, catalog }) => {
  await open(page); await selectFirst(page); await quantity(page, '9999999999999999.999999'); const picker = await repeated(page, false);
  await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click(); await expect(picker.getByRole('alert')).toContainText('zakres');
  await picker.getByRole('button', { name: 'Anuluj dodawanie', exact: true }).click();
  await expect(picker.getByRole('button', { name: 'Przejrzyj zaznaczone (1)', exact: true })).toBeVisible();
  await expect(picker.getByLabel('Wybierz Produkt 001', { exact: true })).toBeChecked();
  await picker.getByRole('button', { name: 'Zamknij wybór' }).click();
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect.poll(() => catalog.writes.length).toBe(1);
  expect(catalog.writes[0].lines).toHaveLength(1); expect(catalog.writes[0].lines[0].quantity).toBe('9999999999999999.999999'); expect(catalog.resolves).toHaveLength(1);
});
test('S6C-R01 increasing to the exact maximum uses no new resolver and preserves price VAT and discount', async ({ page, catalog }) => {
  await open(page); await selectFirst(page); await quantity(page, '9999999999999998.999999');
  const input = await editor(page, 'discount'); await input.fill('7.25'); await input.press('Enter'); const picker = await repeated(page, false);
  await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click(); await expect(picker).toHaveCount(0); expect(catalog.resolves).toHaveLength(1);
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect.poll(() => catalog.writes.length).toBe(1);
  expect(catalog.writes[0].lines).toHaveLength(1);
  expect(catalog.writes[0].lines[0]).toMatchObject({ quantity: '9999999999999999.999999', unitPrice: '0', priceBasis: 'Net', taxCode: '23', discount: { kind: 'Percent', value: '7.25' } });
});
test('S6C-R01 invalid raw quantity prevents resolving and partially applying a mixed choice', async ({ page, catalog }) => {
  await open(page); await selectFirst(page); await quantity(page, 'not-a-number'); const picker = await repeated(page, true);
  await picker.getByRole('button', { name: 'Zastosuj rozstrzygnięcia' }).click(); await expect(picker.getByRole('alert')).toContainText('Popraw ilość');
  await expect(picker.getByLabel('Sposób dodania Produkt 001')).toHaveValue('increment'); expect(catalog.resolves).toHaveLength(1); expect(catalog.writes).toHaveLength(0);
  await picker.getByRole('button', { name: 'Anuluj dodawanie' }).click(); await expect(picker.getByRole('button', { name: 'Przejrzyj zaznaczone (2)', exact: true })).toBeVisible();
  await picker.getByRole('button', { name: 'Zamknij wybór' }).click(); await expect(cell(page, 'quantity')).toHaveText('not-a-number');
  await expect(page.getByRole('button', { name: 'Zapisz projekt', exact: true })).toBeDisabled(); expect(await cell(page, 'description', 1).count()).toBe(0);
});
