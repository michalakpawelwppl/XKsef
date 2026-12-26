import { expect } from '@playwright/test';
import type { Page } from '@playwright/test';
import { test as base, loginUser, tenantA, tenantB } from '../fixtures/sharedBrowserSession';
import type { Draft, Invoice, Calculation } from '../../src/features/salesInvoices/types';
import { readdirSync, readFileSync, writeFileSync } from 'node:fs';

const options = { seller: { name: 'Sprzedawca testowy', identifierKind: 'Nip', identifier: '8567346215', address: { line1: 'Długa 12/3', line2: '60-001 Poznań', countryCode: 'PL' } }, series: [{ id: 'cccccccc-cccc-cccc-cccc-cccccccccccc', name: 'FV', isDefault: true }], currencies: ['PLN','EUR'], taxCodes: ['23','8','zw'], allowedActions: [{ action: 'create', allowed: true, reasons: [] }] };
// Literal financial fixture, only for the UI's 1 x 10 PLN scenario; financial coverage is in shared vector tests.
function preview(d: Draft): Calculation {
  const ready = d.lines.length > 0 && d.lines.every(l => l.quantity === '1' && (l.unitPrice === '10' && l.priceBasis === 'Net' || l.unitPrice === '12.3' && l.priceBasis === 'Gross') && l.discount?.value !== null);
  const nulls = { net: null, vat: null, gross: null, vatPln: null };
  const totals=d.lines.length===10000 ? {net:'100000.00',vat:'23000.00',gross:'123000.00',vatPln:'23000.00'} : { net:'10.00',vat:'2.30',gross:'12.30',vatPln:'2.30' };
  return { calculationVersion: 'sales-v4', isComplete: ready && !d.globalDiscount, resultsBeforeGlobalDiscount: !!d.globalDiscount, totals: ready && !d.globalDiscount ? totals : nulls,
    lines: ready ? d.lines.map(l => ({id:l.id,net:'10.00',vat:'2.30',gross:'12.30',vatPln:'2.30'})) : [], taxSummaries: ready ? [{taxCode:'23',...totals}] : [], issues: [] };
}
interface Scenario { saved: Invoice | null; creates: { invoiceId: string; operationId: string; data: Draft }[]; puts: { draft: Draft; version: string }[]; error: number; delay: number; abortCreate: boolean; previews: number; holdPreview: boolean; releasePreview: (() => void) | null }
const test = base.extend<{ sales: Scenario }>({
  sales: async ({page,sessionApi},use) => {
    sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'User'},{id:tenantB,name:'Firma B',role:'User'}]);
    const state: Scenario = { saved:null,creates:[],puts:[],error:0,delay:0,abortCreate:false,previews:0,holdPreview:false,releasePreview:null };
    const errors: string[] = []; page.on('pageerror', e => errors.push(e.message));
    page.on('console', message => { if (message.type() === 'error' && message.text().startsWith('AG Grid:')) errors.push(message.text()); });
    await page.route('**/api/sales-invoices**',async route => {
      const request = route.request(), path = new URL(request.url()).pathname, headers = await request.allHeaders();
      expect([tenantA,tenantB]).toContain(headers['x-tenant-id']);
      if (request.method() !== 'GET') expect(headers['x-csrf-token']).toBe('fixture-token');
      if (path.endsWith('/form-options')) return route.fulfill({ json:options });
      if (path.endsWith('/preview')) {
        state.previews++; const body = request.postDataJSON() as { draft: Draft };
        if (state.holdPreview) { state.holdPreview=false; await new Promise<void>(resolve => { state.releasePreview=resolve; }); }
        return route.fulfill({json:preview(body.draft)}).catch(()=>{});
      }
      if (path.endsWith('/convert-price')) return route.fulfill({json:{succeeded:false,code:'PriceConversionNotRepresentable',message:'Brak reprezentowalnej konwersji; pozostawiono dane.'}});
      if (request.method() === 'GET') {
        if (path === '/api/sales-invoices') return route.fulfill({json:{items:state.saved ? [{id:state.saved.id,currency:'PLN',gross:state.saved.totals.gross,updatedAt:'2026-12-05'}] : [],totalCount:state.saved ? 1:0,allowedActions:options.allowedActions}});
        return route.fulfill({status:state.saved ? 200:404,json:state.saved ?? {}});
      }
      const body = request.postDataJSON();
      if (request.method() === 'POST') state.creates.push(body); else state.puts.push(body);
      if (state.error) return route.fulfill({status:state.error,json:{code:'ConcurrencyConflict',issues:[{path:'buyer.name',code:'Invalid',message:'Sprawdź nazwę nabywcy.'}]}});
      if (state.delay) await new Promise(r=>setTimeout(r,state.delay));
      const draft = request.method() === 'POST' ? body.data : body.draft;
      const calculated = preview(draft);
      state.saved = {id:body.invoiceId ?? state.saved!.id,documentStatus:'Draft',revision:1,version:'AAAAAAAAAAE=',draft,calculationVersion:'sales-v4',calculationComplete:calculated.isComplete,totals:calculated.totals,lineResults:calculated.lines,taxSummaries:calculated.taxSummaries,calculationIssues:[],missingData:[],allowedActions:[{action:'read',allowed:true,reasons:[]},{action:'updateDraft',allowed:true,reasons:[]}],invoiceNumber:null};
      if (state.abortCreate) { state.abortCreate=false; return route.abort('failed'); }
      return route.fulfill({json:request.method()==='POST' ? {current:state.saved,inProgress:false,operationId:body.operationId}:state.saved});
    });
    await use(state); expect(errors).toEqual([]);
  },
});
async function open(page: Page) { await page.goto('/login'); await loginUser(page,'user-A'); await page.goto('/app/sales-drafts/new'); await expect(page.getByRole('heading',{name:'Nowa faktura sprzedaży'})).toBeVisible(); await expect(page.locator('.ag-row[row-index="0"]')).toBeVisible(); }
async function savedAndReopen(page: Page, sales: Scenario) { await expect(page).toHaveURL(/\/app\/invoices\/sales$/); await page.goto('/app/sales-drafts/' + sales.saved!.id); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toBeVisible(); }
async function edit(page: Page, field: string, value: string) { const cell=page.locator(`.ag-row[row-index="0"] [col-id="${field}"]`); await cell.click(); await cell.press('F2'); const input=cell.locator('input'); await input.fill(value); await input.press('Enter'); }
async function complete(page: Page) { await edit(page,'quantity','1'); await edit(page,'unitPrice','10'); await page.getByLabel('Nazwa nabywcy',{exact:true}).fill('Nabywca lokalny'); }

const detailFields = ['Indeks', 'GTIN', 'PKWiU', 'CN', 'PKOB', 'GTU', 'Procedura'];

async function expectDetailsReachable(page: Page, ordinal: number) {
  const panel = page.getByRole('region', { name: `Szczegóły pozycji ${ordinal}`, exact: true });
  for (const name of detailFields) {
    const field = panel.getByLabel(name, { exact: true });
    await expect(field).toBeVisible();
    await expect(field).toBeEditable();
    // Do not scroll here: opening the panel must expose its controls itself.
    await expect.poll(() => field.evaluate(el => {
      const r = el.getBoundingClientRect();
      return document.elementFromPoint(r.x + r.width / 2, r.y + r.height / 2) === el;
    })).toBe(true);
  }
  return panel;
}

test('opening details at the bottom of a long invoice exposes the correct fields without extra scrolling', async ({ page, sales }) => {
  await open(page);
  await complete(page);
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
  await expect.poll(() => sales.creates.length).toBe(1);
  const first = sales.saved!.draft.lines[0];
  sales.saved!.draft.lines = Array.from({ length: 18 }, () => ({ ...structuredClone(first), id: crypto.randomUUID() }));
  await savedAndReopen(page, sales);
  const toggle = page.locator('.ag-row[row-index="16"] .sales-line-actions').getByRole('button', { name: 'Szczegóły', exact: true });
  await page.locator('.sales-line-grid').evaluate(el => el.scrollIntoView({ block: 'start' }));
  await page.locator('.sales-line-grid .ag-grid-viewport').evaluate(el => { el.scrollTop = el.scrollHeight; });
  await expect(page.locator('.ag-row[row-index="17"] [col-id="ordinal"]')).toHaveText('18');
  await toggle.click();
  const panel = await expectDetailsReachable(page, 17);
  await panel.getByLabel('Indeks', { exact: true }).fill('LAST');
  await expect(page.locator('.sales-line-details')).toHaveCount(1);
  expect(sales.creates).toHaveLength(1);
});

test('double-click inside an already active editor opens details without losing the edit', async ({ page, sales }) => {
  await open(page);
  await page.locator('.sales-line-grid').evaluate(el => el.scrollIntoView({ block: 'start' }));
  const cell = page.locator('.ag-row[row-index="0"] [col-id="description"]');
  await cell.click(); await cell.press('F2');
  const input = cell.locator('input');
  await input.fill('Edytowana pozycja'); await input.dblclick();
  await expectDetailsReachable(page, 1);
  await expect(input).toBeFocused(); await expect(input).toHaveValue('Edytowana pozycja');
  await input.press('Enter'); await expect(cell).toHaveText('Edytowana pozycja');
  expect(sales.creates).toHaveLength(0);
});
test('line grid fits content, grows with details and keeps the scrollbar next to rows', async ({ page, sales }) => {
  await open(page);
  const grid = page.locator('.sales-line-grid');
  const height = () => grid.evaluate(el => el.getBoundingClientRect().height);
  await expect.poll(height).toBeLessThan(140);
  const small = await height();
  const add = page.getByRole('button', { name: 'Dodaj pozycję', exact: true });
  const heading = page.getByRole('heading', { name: 'Pozycje faktury', exact: true });
  await expect(add).toHaveCount(1);
  const a = (await add.boundingBox())!, h = (await heading.boundingBox())!;
  expect(a.x).toBeGreaterThan(h.x + h.width); expect(Math.abs(a.y - h.y)).toBeLessThan(12);
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await expect.poll(height).toBeGreaterThan(small + 80);
  await page.locator('.sales-line-actions').getByRole('button', { name: 'Zamknij szczegóły', exact: true }).click();
  await expect.poll(height).toBe(small);
  await add.click(); await add.click();
  await expect.poll(height).toBe(small + 64);
  await grid.scrollIntoViewIfNeeded();
  const scrollbar = grid.locator('.ag-body-horizontal-scroll');
  await expect(scrollbar).toBeVisible();
  const gap = () => grid.evaluate(el => {
    const rows = [...el.querySelectorAll('.ag-row')].map(r => r.getBoundingClientRect().bottom);
    return el.querySelector('.ag-body-horizontal-scroll')!.getBoundingClientRect().top - Math.max(...rows);
  });
  await expect.poll(async () => Math.abs(await gap())).toBeLessThan(4);
  expect(sales.creates).toHaveLength(0);
});

test('horizontal hint tracks container overflow and the per-line date column', async ({ page, sales }) => {
  await page.setViewportSize({ width: 2600, height: 1000 }); await open(page);
  const grid = page.locator('.sales-line-grid'), hint = page.locator('.sales-line-scroll-hint');
  await grid.evaluate(el => { el.style.width = '2400px'; });
  await expect(hint).toHaveCount(0);
  const total = await grid.locator('.ag-header-cell').evaluateAll(cells => cells.reduce((sum, cell) => sum + cell.getBoundingClientRect().width, 0));
  await grid.evaluate((el, width) => { el.style.width = `${width + 50}px`; }, total);
  await expect(hint).toHaveCount(0);
  await page.getByRole('combobox', { name: 'Data sprzedaży — sposób', exact: true }).selectOption('PerLine');
  await expect(hint).toBeVisible();
  await expect(hint).toContainText('Przewiń poziomo, aby zobaczyć pozostałe kolumny');
  await page.getByRole('combobox', { name: 'Data sprzedaży — sposób', exact: true }).selectOption('CommonDate');
  await expect(hint).toHaveCount(0);
  await grid.evaluate(el => { el.style.width = '600px'; });
  await expect(hint).toBeVisible();
  expect(sales.creates).toHaveLength(0);
});

test('per-line date uses the native date picker and supports commit cancel clear and save', async ({ page, sales }) => {
  await page.setViewportSize({ width: 900, height: 1000 }); await open(page); await complete(page);
  await page.getByRole('combobox', { name: 'Data sprzedaży — sposób', exact: true }).selectOption('PerLine');
  await page.locator('.sales-line-grid').scrollIntoViewIfNeeded();
  const scrollbar = page.locator('.sales-line-grid .ag-body-horizontal-scroll-viewport');
  await scrollbar.evaluate(el => { el.scrollLeft = el.scrollWidth; });
  const cell = page.locator('.ag-row[row-index="0"] [col-id="saleDate"]');
  await cell.scrollIntoViewIfNeeded(); await cell.dblclick();
  const input = cell.locator('input[type="date"]');
  await expect(input).toBeVisible(); await expect(input).toBeFocused();
  await expect(page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true })).toBeVisible();
  await input.fill('2026-12-01'); await input.press('Enter');
  await expect(cell).toHaveText('2026-12-01');
  await cell.dblclick(); await input.fill('2026-12-02'); await input.press('Escape');
  await expect(cell).toHaveText('2026-12-01');
  await cell.dblclick(); await input.fill(''); await input.press('Enter'); await expect(cell).toHaveText('');
  await cell.dblclick(); await input.fill('2026-12-03'); await input.press('Enter');
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
  await expect.poll(() => sales.creates.length).toBe(1);
  expect(sales.creates[0].data.lines[0].saleDate).toBe('2026-12-03');
});

async function expectAccessibleDetails(page: Page, ordinal = 1) {
  // Position the table with normal test/user scrolling; opening never moves the workspace.
  await page.locator('.sales-line-grid').evaluate(el => el.scrollIntoView({ block: 'center' }));
  const panel = page.getByRole('region', { name: `Szczegóły pozycji ${ordinal}`, exact: true });
  await expect(panel.getByRole('heading')).toHaveCount(0);
  await expect(panel.getByRole('button', { name: 'Zamknij szczegóły', exact: true })).toBeVisible();
  for (const name of detailFields) {
    const field = name === 'Procedura' ? panel.getByRole('combobox', { name, exact: true }) : panel.getByLabel(name, { exact: true });
    await expect(field).toBeVisible();
    await expect(field).toBeEnabled();
    // Natural table scrolling must make every field reachable, even in a tall panel.
    await field.scrollIntoViewIfNeeded();
    const offset = await field.evaluate(el => {
      const field = el.getBoundingClientRect(), grid = el.closest('.sales-line-grid')!.getBoundingClientRect();
      const clipped = field.y < grid.y + 40 || field.bottom > grid.bottom - 20;
      return { x: grid.x + grid.width / 2, y: grid.y + grid.height / 2, delta: clipped ? field.y + field.height / 2 - (grid.y + grid.height / 2) : 0 };
    });
    await page.mouse.move(offset.x, offset.y);
    if (offset.delta) await page.mouse.wheel(0, offset.delta);
    await expect(field).toBeInViewport({ ratio: 1 });
    await expect.poll(() => field.evaluate(el => {
      const rect = el.getBoundingClientRect();
      const hit = document.elementFromPoint(rect.x + rect.width / 2, rect.y + rect.height / 2);
      return hit === el || el.contains(hit);
    })).toBe(true);
  }
  return panel;
}

for (const height of [768, 1000]) test(`line details icon reveals all seven usable fields at height ${height}`, async ({ page, sales }) => {
  await page.setViewportSize({ width: 1366, height });
  await open(page);
  await page.locator('.sales-line-grid').evaluate(el => el.scrollIntoView({ block: 'start' }));
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  const panel = await expectDetailsReachable(page, 1);
  for (const name of detailFields.slice(0, -1)) {
    await panel.getByLabel(name, { exact: true }).fill(name);
    await expect(panel.getByLabel(name, { exact: true })).toHaveValue(name);
  }
  await panel.getByRole('combobox', { name: 'Procedura', exact: true }).selectOption('IED');
  await page.locator('.sales-line-actions').getByRole('button', { name: 'Zamknij szczegóły', exact: true }).click();
  await expect(panel).toHaveCount(0);
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await expectDetailsReachable(page, 1);
  await expect(panel.getByRole('combobox', { name: 'Procedura', exact: true })).toHaveValue('IED');
  await panel.getByRole('button', { name: 'Zamknij szczegóły', exact: true }).click();
  await expect(panel).toHaveCount(0);
  expect(sales.creates).toHaveLength(0);
});

test('line details double-click opens from an editable cell', async ({ page, sales }) => {
  await page.setViewportSize({ width: 1366, height: 768 });
  await open(page);
  await page.locator('.ag-row[row-index="0"] [col-id="description"]').dblclick();
  await expectAccessibleDetails(page);
  expect(sales.creates).toHaveLength(0);
});

test('inline details leave workspace scroll unchanged and preserve typing focus across updates', async ({ page, sales }) => {
  await open(page);
  const toggle = page.getByRole('button', { name: 'Szczegóły', exact: true });
  await toggle.scrollIntoViewIfNeeded();
  await expect.poll(() => sales.previews).toBeGreaterThan(0);
  const scroll = await page.locator('.workspace').evaluate(el => el.scrollTop);
  const previewCount = sales.previews;
  await toggle.click();
  const panel = page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  await expect(panel).toBeVisible();
  await page.evaluate(() => new Promise<void>(resolve => requestAnimationFrame(() => requestAnimationFrame(() => resolve()))));
  expect(await page.locator('.workspace').evaluate(el => el.scrollTop)).toBe(scroll);
  expect(sales.previews).toBe(previewCount);
  await expect(page.getByText('Bez niezapisanych zmian', { exact: true })).toBeVisible();
  const field = panel.getByLabel('Indeks', { exact: true });
  await field.click(); await field.pressSequentially('SKU-123', { delay: 50 });
  await expect(field).toBeFocused(); await expect(field).toHaveValue('SKU-123');
  await expect.poll(() => sales.previews).toBeGreaterThan(previewCount);
  await expect(field).toBeFocused();
  await field.press('Tab'); await expect(panel.getByLabel('GTIN', { exact: true })).toBeFocused();
  await panel.getByLabel('GTIN', { exact: true }).press('Shift+Tab'); await expect(field).toBeFocused();
  await field.press('Shift+Tab'); await expect(page.getByRole('button', { name: 'Usuń pozycję', exact: true })).toBeFocused();
  await page.keyboard.press('Tab'); await expect(field).toBeFocused();
  await panel.getByRole('combobox', { name: 'Procedura', exact: true }).focus();
  await page.keyboard.press('Tab'); await expect(panel.getByRole('button', { name: 'Zamknij szczegóły', exact: true })).toBeFocused();
  await page.keyboard.press('Tab'); await expect(page.getByRole('button', { name: 'Dodaj pozycję', exact: true })).toBeFocused();
  expect(sales.creates).toHaveLength(0);
});

test('duplicating and deleting expanded lines preserve other panels and keep the duplicate collapsed', async ({ page, sales }) => {
  await open(page); await complete(page);
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  const first = page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  await first.getByLabel('Indeks', { exact: true }).fill('ORIGINAL');
  const firstId = await first.getAttribute('data-line-id');
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).click();
  await expect(page.locator('.sales-line-details')).toHaveCount(1);
  await expect(first.getByLabel('Indeks', { exact: true })).toHaveValue('ORIGINAL');
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  const second = page.getByRole('region', { name: 'Szczegóły pozycji 2', exact: true });
  await expect(second.getByLabel('Indeks', { exact: true })).toHaveValue('ORIGINAL');
  await second.getByLabel('Indeks', { exact: true }).fill('COPY');
  const secondId = await second.getAttribute('data-line-id');
  await page.locator(`.ag-row[row-id="${firstId}"] .sales-line-actions`).getByRole('button', { name: 'Usuń pozycję', exact: true }).click();
  await expect(page.locator(`.sales-line-details[data-line-id="${firstId}"]`)).toHaveCount(0);
  const remaining = page.locator(`.sales-line-details[data-line-id="${secondId}"]`);
  await expect(remaining).toHaveAttribute('aria-label', 'Szczegóły pozycji 1');
  await expect(remaining.getByLabel('Indeks', { exact: true })).toHaveValue('COPY');
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
  await expect.poll(() => sales.creates.length).toBe(1);
  expect(sales.creates[0].data.lines).toHaveLength(1);
  expect(sales.creates[0].data.lines[0]).toMatchObject({ id: secondId, productCode: 'COPY' });
});

for (const button of ['Zapisz projekt', 'Zapisz i zamknij']) test(`${button} returns to mixed sales list without numbering or draft sales totals`, async ({ page, sales }) => {
  await open(page); await complete(page);
  await page.getByRole('button', { name: button, exact: true }).click();
  await expect(page).toHaveURL(/\/app\/invoices\/sales$/);
  const draft = page.getByRole('row').filter({ has: page.getByRole('gridcell', { name: 'Projekt', exact: true }) });
  await expect(draft).toContainText('Nabywca lokalny');
  await expect(page.getByTestId('visible-count')).toHaveText('4');
  await expect(page.getByTestId('summary-count')).toHaveText('3');
  expect(sales.saved!.invoiceNumber).toBeNull();
  await page.getByLabel('Szukaj w fakturach').fill('Nabywca lokalny');
  await expect(page.getByTestId('visible-count')).toHaveText('1'); await expect(page.getByTestId('summary-count')).toHaveText('0');
  await page.locator('.ag-header-cell[col-id="grossAmount"] .ag-header-cell-text').click();
  await draft.getByRole('gridcell', { name: 'Projekt', exact: true }).dblclick();
  await expect(page).toHaveURL(new RegExp(`/app/sales-drafts/${sales.saved!.id}$`));
  await page.getByLabel('Nazwa nabywcy', { exact: true }).fill('Po edycji');
  await page.getByRole('button', { name: button, exact: true }).click(); await expect(page).toHaveURL(/\/app\/invoices\/sales$/);
  await expect(page.getByLabel('Szukaj w fakturach')).toHaveValue('Nabywca lokalny');
  await expect(page.getByTestId('visible-count')).toHaveText('0');
  await expect(page.locator('.ag-header-cell[role="columnheader"][col-id="grossAmount"]')).toHaveAttribute('aria-sort', 'ascending');
  await page.getByLabel('Szukaj w fakturach').fill('');
  await expect(page.getByRole('gridcell', { name: 'Po edycji', exact: true })).toBeVisible(); expect(sales.puts).toHaveLength(1);
});

test('denied Draft read access leaves imported sales and tenant context available', async ({ page, sales }) => {
  await page.route('**/api/sales-invoices**', route => route.fulfill({ status: 403, json: { permission: 'SalesInvoices.Read' } }));
  await page.goto('/login'); await loginUser(page, 'user-A');
  await expect(page.getByTestId('visible-count')).toHaveText('3'); await expect(page.getByLabel('Aktywny tenant')).toHaveValue(tenantA);
  await expect(page.getByRole('gridcell', { name: 'Projekt', exact: true })).toHaveCount(0); expect(sales.creates).toHaveLength(0);
});

async function tabRow(page: Page) {
  await open(page); await complete(page); await edit(page, 'description', 'Usługa');
  const discount = page.locator('.ag-row[row-index="0"] [col-id="discount"]'); await discount.click(); await discount.press('F2'); await discount.locator('input').press('Tab');
  await expect(page.locator('.ag-row[row-index="1"] [col-id="description"] input')).toBeFocused();
}
for (const exit of ['Tab', 'Shift+Tab', 'other-cell', 'outside']) test(`automatic empty row disappears on cell exit ${exit}`, async ({ page, sales }) => {
  await tabRow(page);
  const firstId = await page.locator('.ag-row[row-index="0"]').first().getAttribute('row-id');
  if (exit === 'other-cell') await page.locator('.ag-row[row-index="0"] [col-id="description"]').click();
  else if (exit === 'outside') await page.getByLabel('Nazwa nabywcy', { exact: true }).click();
  else await page.locator('.ag-row[row-index="1"] [col-id="description"] input').press(exit);
  await expect(page.locator('.ag-row[row-index="1"]')).toHaveCount(0);
  if (exit === 'Tab' || exit === 'Shift+Tab') await expect.poll(() => page.evaluate(() => document.activeElement?.closest('.ag-row')?.getAttribute('row-index'))).toBe('0');
  await expect(page.locator('.ag-row[row-index="0"]').first()).toHaveAttribute('row-id', firstId!);
  await expect(page.locator('.ag-row[row-index="0"] [col-id="ordinal"]')).toHaveText('1');
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect(page).toHaveURL(/\/app\/invoices\/sales$/);
  expect(sales.saved!.draft.lines).toHaveLength(1);
});
test('a touched automatic row with zero survives, while persisted empty lines are protected', async ({ page, sales }) => {
  await tabRow(page); await page.locator('.ag-row[row-index="1"] [col-id="description"] input').fill('0');
  await page.locator('.ag-row[row-index="1"] [col-id="description"] input').press('Tab');
  await expect(page.locator('.ag-row[row-index="1"] [col-id="description"]')).toHaveText('0');
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect(page).toHaveURL(/\/app\/invoices\/sales$/); expect(sales.saved!.draft.lines).toHaveLength(2);
  sales.saved!.draft.lines[1].description = '';
  await page.goto('/app/sales-drafts/' + sales.saved!.id);
  await page.locator('.ag-row[row-index="1"] [col-id="description"]').dblclick();
  await page.locator('.ag-row[row-index="1"] [col-id="description"] input').press('Tab');
  await expect(page.locator('.ag-row[row-index="1"] [col-id="description"]')).toBeVisible();
});

const lookupContractor = { id: 'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', fullName: 'Firma katalogowa', shortName: 'Firma', nip: '8567346215', isActive: true, createdAt: '2026-12-05', regon: null, krsNumber: null, euVatNumber: null, otherTaxNumber: null, isEuVatRegistered: false, addresses: [{ addressType: 1, street: 'Polan', buildingNumber: '21', apartmentNumber: null, postalCode: '62-200', city: 'Gniezno', countryCode: 'PL' }] };

for (const change of ['tenant', 'session']) test(`late catalog cannot restore lookup after ${change} change`, async ({ page, sales, sessionApi }) => {
  let release!: () => void;
  const gate = new Promise<void>(resolve => { release = resolve; });
  await page.route('**/api/contractors', async route => { await gate; await route.fulfill({ json: [lookupContractor] }).catch(() => {}); });
  await open(page); await page.getByRole('combobox', { name: 'Wyszukaj kontrahenta' }).fill('F');
  if (change === 'tenant') { await page.getByLabel('Aktywny tenant').selectOption(tenantB); await expect(page.getByRole('combobox', { name: 'Wyszukaj kontrahenta' })).toHaveValue(''); }
  else { sessionApi.revokeAll(); await page.evaluate(() => document.dispatchEvent(new Event('visibilitychange'))); await expect(page.getByRole('heading', { name: 'Zaloguj się' })).toBeVisible(); }
  release(); await expect(page.getByRole('listbox', { name: 'Kontrahenci' })).toHaveCount(0); expect(sales.creates).toHaveLength(0);
});

test('a failed Add and insert save preserves the invoice buyer', async ({ page, sales }) => {
  await page.route('**/api/contractors', route => route.fulfill({ status: route.request().method() === 'POST' ? 503 : 200, json: route.request().method() === 'POST' ? {} : [] }));
  await open(page); await page.getByLabel('Nazwa nabywcy', { exact: true }).fill('Zachowany');
  await page.getByRole('button', { name: 'Dodaj i wstaw', exact: true }).click();
  const dialog = page.getByRole('dialog');
  await dialog.getByLabel('Nazwa pełna *', { exact: true }).fill('Nowy'); await dialog.getByLabel('Nazwa skrócona *', { exact: true }).fill('N'); await dialog.getByLabel('Miejscowość', { exact: true }).fill('Poznań');
  await dialog.getByRole('button', { name: 'Zapisz', exact: true }).click(); await expect(dialog.getByRole('alert')).toBeVisible();
  await dialog.getByRole('button', { name: 'Anuluj', exact: true }).click();
  await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toHaveValue('Zachowany'); expect(sales.creates).toHaveLength(0);
});

for (const keyboard of [false, true]) test(`buyer combobox selects by ${keyboard ? 'keyboard' : 'mouse'} and detaches without losing data`, async ({ page, sales }) => {
  await page.route('**/api/contractors', route => route.fulfill({ json: [lookupContractor, { ...lookupContractor, id: 'dddddddd-dddd-dddd-dddd-dddddddddddd', fullName: 'Firma druga' }] }));
  await open(page);
  await expect(page.getByRole('button', { name: 'Pełna lista kontrahentów' })).toHaveCount(0);
  const search = page.getByRole('combobox', { name: 'Wyszukaj kontrahenta' });
  await search.fill('F');
  const list = page.getByRole('listbox', { name: 'Kontrahenci' });
  await expect(list.getByRole('option')).toHaveCount(2);
  await expect(list.getByRole('option').first()).toHaveText('Firma katalogowa | 8567346215 | Polan 21, 62-200 Gniezno, PL');
  const position = await page.getByLabel('Nazwa nabywcy', { exact: true }).boundingBox();
  await search.press('Escape'); await expect(list).toHaveCount(0);
  expect(await page.getByLabel('Nazwa nabywcy', { exact: true }).boundingBox()).toEqual(position);
  await expect(search).toHaveValue('F');
  await page.getByLabel('Nazwa nabywcy', { exact: true }).focus();
  await search.focus(); await expect(list).toBeVisible();
  await search.press('Tab'); await expect(list).toHaveCount(0); await expect(search).toHaveValue('F');
  await search.focus();
  if (keyboard) { await search.press('ArrowDown'); await search.press('ArrowUp'); await search.press('Enter'); }
  else await list.getByRole('option').first().click();
  await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toHaveValue('Firma katalogowa');
  const checkbox = page.getByRole('checkbox', { name: 'Nabywca jednorazowy' });
  await expect(checkbox).not.toBeChecked(); await checkbox.check();
  await expect(page.getByLabel('Adres nabywcy', { exact: true })).toHaveValue('Polan 21');
  await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toHaveValue('Firma katalogowa');
  // Turning off cannot manufacture an association: it requests an explicit catalog choice.
  await checkbox.click(); await expect(checkbox).toBeChecked(); await expect(search).toBeFocused();
  await search.press('Escape');
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
  await expect.poll(() => sales.creates.length).toBe(1);
  expect(sales.creates[0].data.buyer!.sourceContractorId).toBeNull();
  await page.goto(`/app/sales-drafts/${sales.saved!.id}`);
  await expect(checkbox).toBeChecked(); await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toHaveValue('Firma katalogowa');
});

test('a late catalog response after blur cannot reopen the lookup', async ({ page, sales }) => {
  let release!: () => void;
  const gate = new Promise<void>(resolve => { release = resolve; });
  await page.route('**/api/contractors', async route => { await gate; await route.fulfill({ json: [lookupContractor] }); });
  await open(page);
  const search = page.getByRole('combobox', { name: 'Wyszukaj kontrahenta' });
  await search.fill('F'); await page.getByLabel('Nazwa nabywcy', { exact: true }).focus();
  const response = page.waitForResponse('**/api/contractors'); release(); await response;
  await expect(search).toHaveValue('F'); await expect(page.getByRole('listbox')).toHaveCount(0);
  await search.focus(); await expect(page.getByRole('option', { name: /Firma katalogowa/ })).toBeVisible();
  expect(sales.creates).toHaveLength(0);
});

test('cancelled contractor creation and GUS failures preserve the buyer snapshot', async ({ page, sales }) => {
  await open(page); await page.getByLabel('Nazwa nabywcy', { exact: true }).fill('Zachowany nabywca');
  await page.getByRole('button', { name: 'Dodaj i wstaw', exact: true }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Anuluj', exact: true }).click();
  await page.route('**/api/contractors/gus?*', route => route.fulfill({ status: 503, json: { title: 'GUS niedostępny' } }));
  await page.getByRole('button', { name: 'Wyszukaj w GUS', exact: true }).click();
  await page.getByRole('dialog').getByLabel('NIP', { exact: true }).fill('8567346215');
  await page.getByRole('dialog').getByRole('button', { name: /Pobierz|Szukaj/ }).click();
  await expect(page.getByRole('dialog').getByRole('alert')).toBeVisible();
  await page.getByRole('dialog').getByRole('button', { name: 'Anuluj', exact: true }).click();
  await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toHaveValue('Zachowany nabywca');
  expect(sales.creates).toHaveLength(0);
});

test('sales toolbar opens the form and the drafts route remains available without a menu entry', async ({ page, sales }) => {
  await page.goto('/login'); await loginUser(page, 'user-A');
  await page.getByTitle('Handel', { exact: true }).click();
  await expect(page.getByRole('link', { name: 'Projekty sprzedaży', exact: true })).toHaveCount(0);
  await page.getByRole('link', { name: 'Sprzedaż', exact: true }).click();
  const toolbar = page.locator('.invoice-filters .table-toolbar');
  await expect(toolbar.getByRole('button', { name: 'Filtruj', exact: true })).toBeVisible();
  await expect(toolbar.getByRole('button', { name: 'Przywróć domyślne', exact: true })).toBeVisible();
  await expect(toolbar.getByRole('link', { name: 'Nowa faktura', exact: true })).toHaveAttribute('href', '/app/sales-drafts/new');
  await page.locator('.workspace').evaluate(el => { el.scrollTop = el.scrollHeight; });
  await toolbar.getByRole('link', { name: 'Nowa faktura', exact: true }).evaluate(el => (el as HTMLElement).click());
  await expect(page.getByRole('heading', { name: 'Nowa faktura sprzedaży' })).toBeInViewport();
  await expect(page.locator('.ag-row[row-index="0"]')).toBeAttached();
  await expect.poll(() => page.locator('.workspace').evaluate(el => el.scrollTop)).toBe(0);
  await page.goto('/app/sales-drafts');
  await expect(page).toHaveURL(/\/app\/invoices\/sales$/);
  await expect(page.getByRole('heading', { name: 'Faktury sprzedaży' })).toBeVisible();
  expect(sales.creates).toHaveLength(0);
});

test('creation entry respects denied permissions and is absent from purchase invoices', async ({ page, sales }) => {
  await page.route('**/api/sales-invoices/form-options', route => route.fulfill({ json: { ...options, allowedActions: [{ action: 'create', allowed: false, reasons: ['PermissionDenied'] }] } }));
  await page.goto('/login'); await loginUser(page, 'user-A');
  await expect(page.getByRole('heading', { name: 'Faktury sprzedaży' })).toBeVisible();
  await expect(page.getByRole('link', { name: 'Nowa faktura', exact: true })).toHaveCount(0);
  await page.goto('/app/invoices/purchase');
  await expect(page.getByRole('heading', { name: 'Faktury zakupu' })).toBeVisible();
  await expect(page.getByRole('link', { name: 'Nowa faktura', exact: true })).toHaveCount(0);
  expect(sales.creates).toHaveLength(0);
});

for (const width of [1600, 1000, 600]) test(`sale date modes stay in their own row without moving other header fields at ${width}px`, async ({ page, sales }) => {
  await page.setViewportSize({ width, height: 1000 }); await open(page);
  const header = page.locator('.sales-header-fields'), dates = header.locator('.sales-sale-date-fields');
  const mode = dates.getByRole('combobox', { name: 'Data sprzedaży — sposób', exact: true });
  const geometry = () => header.locator(':scope > label').evaluateAll(labels => labels.map(label => {
    const control = label.querySelector('input, select')!, box = control.getBoundingClientRect(), parent = label.parentElement!.getBoundingClientRect();
    return { name: label.textContent, x: box.x - parent.x, y: box.y - parent.y, width: box.width, height: box.height };
  }));
  const initial = await geometry();
  expect(initial).toHaveLength(5);
  await dates.getByLabel('Data sprzedaży', { exact: true }).fill('2026-12-01');
  for (const value of ['Period', 'PerLine', 'NotDetermined', 'Unknown', 'CommonDate', 'SameAsIssueDate']) {
    await mode.selectOption(value);
    await expect.poll(geometry).toEqual(initial);
    await expect(mode).toHaveValue(value);
    await expect(dates.locator(':scope > label')).toHaveCount(value === 'Period' ? 3 : value === 'CommonDate' ? 2 : 1);
    const boxes = await dates.locator(':scope > label').evaluateAll(labels => labels.map(label => {
      const box = label.getBoundingClientRect(), header = label.closest('.sales-header-fields')!.getBoundingClientRect();
      return { x: box.x - header.x, y: box.y - header.y };
    }));
    expect(boxes[0].y).toBeGreaterThanOrEqual(Math.max(...initial.map(x => x.y + x.height)));
    expect(boxes[0].x).toBe(initial[0].x);
    if (boxes[1]) { expect(boxes[1].y).toBe(boxes[0].y); expect(boxes[1].x).toBeGreaterThan(boxes[0].x); }
    if (value === 'CommonDate') await expect(dates.getByLabel('Data sprzedaży', { exact: true })).toHaveValue('2026-12-01');
    if (value === 'Period') {
      await dates.getByLabel('Sprzedaż od', { exact: true }).fill('2026-11-01');
      await dates.getByLabel('Sprzedaż do', { exact: true }).fill('2026-11-30');
    }
  }
  await mode.selectOption('Period');
  await expect(dates.getByLabel('Sprzedaż od', { exact: true })).toHaveValue('2026-11-01');
  await expect(dates.getByLabel('Sprzedaż do', { exact: true })).toHaveValue('2026-11-30');
  await expect.poll(geometry).toEqual(initial);
  expect(await dates.evaluate(el => el.scrollWidth > el.clientWidth)).toBe(false);
  expect(sales.creates).toHaveLength(0);
});

for (const width of [1600, 600]) test(`seller and full-width buyer layout at ${width}px, with stable editing scroll`, async ({ page, sales }, testInfo) => {
  await page.setViewportSize({ width, height: 1000 }); await open(page);
  const seller = page.getByRole('region', { name: 'Sprzedawca', exact: true });
  await expect(seller).toContainText('Sprzedawca testowy');
  await expect(seller).toContainText('NIP: 8567346215');
  await expect(seller).toContainText('Długa 12/3, 60-001 Poznań, PL');
  await expect(page.getByRole('link', { name: 'Projekty sprzedaży', exact: true })).toHaveCount(0);
  await expect(page.getByText('Numer zostanie nadany', { exact: false })).toHaveCount(0);
  await expect.poll(() => page.locator('.workspace').evaluate(el => el.scrollTop)).toBe(0);
  const layout = await page.locator('.sales-buyer').evaluate(el => {
    const form = el.closest('main')!, styles = getComputedStyle(form), bounds = form.getBoundingClientRect();
    const fields = [...el.querySelectorAll('.sales-buyer-fields > label')].map(e => e.getBoundingClientRect());
    return { width: el.getBoundingClientRect().width, available: bounds.width - parseFloat(styles.paddingLeft) - parseFloat(styles.paddingRight), horizontal: fields[0].top === fields[1].top, overflow: el.scrollWidth > el.clientWidth };
  });
  expect(Math.abs(layout.width - layout.available)).toBeLessThan(2);
  expect(layout.horizontal).toBe(true); expect(layout.overflow).toBe(false);
  if (width === 1600) {
    const tops = await seller.locator(':scope > *').evaluateAll(nodes => nodes.map(n => n.getBoundingClientRect().top));
    expect(Math.max(...tops) - Math.min(...tops)).toBeLessThan(4);
  }
  await page.screenshot({ path: testInfo.outputPath(`form-${width}.png`), fullPage: true });
  await page.locator('.sales-buyer').scrollIntoViewIfNeeded();
  await page.screenshot({ path: testInfo.outputPath(`buyer-${width}.png`), fullPage: true });
  const previewResponse = page.waitForResponse(response => response.url().endsWith('/api/sales-invoices/preview') && response.request().postDataJSON().draft.details.bankAccounts?.[0]?.number === 'PL61109010140000071219812874');
  await page.getByLabel('Rachunek', { exact: true }).fill('PL61109010140000071219812874');
  const position = await page.locator('.workspace').evaluate(el => el.scrollTop);
  expect(position).toBeGreaterThan(0);
  await expect(page.locator('.sales-form-footer')).toContainText('Niezapisane zmiany');
  await previewResponse;
  await expect.poll(() => page.locator('.workspace').evaluate(el => el.scrollTop)).toBe(position);
  await expect(page.getByLabel('Rachunek', { exact: true })).toBeFocused();
  expect(sales.creates).toHaveLength(0);
});

test('creates a Draft, saves incomplete selected discount and reopens it',async({page,sales})=>{
  await open(page); await complete(page); await edit(page,'discount','');
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  expect(sales.creates[0].data.lines[0].discount).toEqual({kind:'Percent',value:null});
  const id=sales.saved!.id; await page.goto(`/app/sales-drafts/${id}`); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Nabywca lokalny');
  await expect(page.locator('.ag-row[row-index="0"] [col-id="discount"]')).toHaveText('');
  expect(sales.saved!.draft.lines[0].discount!.value).toBeNull();
});
test('retries an uncertain create with the original operation and preserves later edits',async({page,sales})=>{
  await open(page); await complete(page); sales.abortCreate=true;
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect(page.getByRole('alert')).toContainText('Nie udało się połączyć');
  await page.getByLabel('Nazwa nabywcy',{exact:true}).fill('Zmiana po wysłaniu');
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect(page.getByText('Zapisano projekt.',{exact:true})).toBeVisible();
  expect(sales.creates).toHaveLength(2); expect(sales.creates[1]).toEqual(sales.creates[0]);
  await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Zmiana po wysłaniu'); await expect(page.getByText('Niezapisane zmiany',{exact:true})).toBeVisible();
});
test('save-and-close opens the draft list without an unsaved-changes prompt',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('button',{name:'Zapisz i zamknij',exact:true}).click();
  await expect(page).toHaveURL(/\/app\/invoices\/sales$/); expect(sales.saved).not.toBeNull();
});
test('conflict preserves input and displays structured field issues',async({page,sales})=>{
  await open(page); await complete(page); sales.error=409; await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click();
  await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Nabywca lokalny'); await expect(page.getByText(/Sprawdź nazwę nabywcy/)).toBeVisible();
});
test('tenant and route navigation can be cancelled without losing data',async({page,sales})=>{
  await open(page); await complete(page); page.on('dialog',d=>void d.dismiss());
  await page.getByLabel('Aktywny tenant').selectOption(tenantB); await expect(page.getByLabel('Aktywny tenant')).toHaveValue(tenantA);
  await page.getByTitle('Handel',{exact:true}).click(); await page.getByRole('link',{name:'Sprzedaż',exact:true}).click(); await expect(page).toHaveURL(/\/new$/); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Nabywca lokalny'); expect(sales.creates).toHaveLength(0);
});
test('session revocation removes form data despite unsaved changes',async({page,sessionApi,sales})=>{
  await open(page); await complete(page); sessionApi.revokeAll(); await page.evaluate(()=>document.dispatchEvent(new Event('visibilitychange')));
  await expect(page.getByRole('heading',{name:'Zaloguj się'})).toBeVisible(); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveCount(0); expect(sales.creates).toHaveLength(0);
});
test('10,000 rows calculate in a real worker while the browser remains responsive',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  const workerFile = readdirSync('dist/assets').find(n=>/^calculator\.worker-.*\.js$/.test(n))!; expect(workerFile).toBeTruthy();
  const draft=structuredClone(sales.saved!.draft); draft.lines=Array.from({length:10000},(_,i)=>({...draft.lines[0],id:`00000000-0000-0000-0000-${String(i).padStart(12,'0')}`}));
  const metrics = await page.evaluate(async({draft,path})=>{
    const start=performance.now(); let ticks=0; const interval=setInterval(()=>ticks++,10); const worker=new Worker(path,{type:'module'});
    const result=await new Promise<{net:string;gross:string}>(resolve=>{worker.onmessage=e=>resolve(e.data.result.totals); worker.postMessage({revision:1,draft,currencies:['PLN','EUR']});});
    clearInterval(interval); worker.terminate(); return {elapsed:performance.now()-start,ticks,result};
  },{draft,path:`/assets/${workerFile}`});
  expect(metrics.result).toMatchObject({net:'100000.00',gross:'123000.00'}); expect(metrics.ticks).toBeGreaterThan(0);
  await test.info().attach('worker-responsiveness.json',{body:JSON.stringify(metrics),contentType:'application/json'});
  writeFileSync('../artifacts/4c-worker-browser.json',JSON.stringify(metrics,null,2));
});

test('late save response acknowledges the sent revision and keeps newer buyer edits',async({page,sales})=>{
  await open(page); await complete(page); sales.delay=500;
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.creates.length).toBe(1);
  await page.getByLabel('Nazwa nabywcy',{exact:true}).fill('Nowsza rewizja'); await expect(page.getByText('Zapisano projekt.',{exact:true})).toBeVisible();
  await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Nowsza rewizja'); await expect(page.getByText('Niezapisane zmiany',{exact:true})).toBeVisible();
});
test('a late preview cannot restore financial results after input becomes incomplete',async({page,sales})=>{
  await open(page); await complete(page); sales.holdPreview=true;
  await expect.poll(()=>sales.releasePreview!==null).toBe(true); await edit(page,'unitPrice','');
  await expect(page.locator('.sales-form-footer')).toContainText('Brutto: —'); sales.releasePreview!();
  await expect(page.locator('.sales-form-footer')).toContainText('Brutto: —');
});
test('currency change is atomic and never converts prices silently',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('combobox',{name:'Waluta',exact:true}).selectOption('EUR');
  await page.getByRole('dialog').getByRole('button',{name:'Anuluj',exact:true}).click(); await expect(page.getByRole('combobox',{name:'Waluta',exact:true})).toHaveValue('PLN');
  await page.getByRole('combobox',{name:'Waluta',exact:true}).selectOption('EUR'); await page.getByRole('button',{name:'Zmień walutę i zastosuj pokazane ceny'}).click();
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  expect(sales.saved!.draft.currency).toBe('EUR'); expect(sales.saved!.draft.lines[0].unitPrice).toBeNull(); expect(sales.saved!.draft.exchangeRates).toEqual([]);
});
test('an unfinished rate is dirty, blocks save and can be explicitly removed',async({page,sales})=>{
  await open(page); await page.getByRole('combobox',{name:'Waluta',exact:true}).selectOption('EUR'); await page.getByRole('button',{name:'Zmień walutę i zastosuj pokazane ceny'}).click();
  await page.getByLabel('Kurs',{exact:true}).fill('4,'); await expect(page.getByRole('button',{name:'Zapisz projekt',exact:true})).toBeDisabled();
  await page.getByRole('button',{name:'Usuń kurs',exact:true}).click(); await expect(page.getByRole('button',{name:'Zapisz projekt',exact:true})).toBeEnabled(); expect(sales.creates).toHaveLength(0);
});
test('duplicate creates a new line ID and leaves the original unchanged',async({page,sales})=>{
  await open(page); await complete(page);
  await page.getByRole('button',{name:'Duplikuj pozycję',exact:true}).click(); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click();
  await savedAndReopen(page,sales); const lines=sales.saved!.draft.lines;
  expect(lines).toHaveLength(2); expect(lines[0].id).not.toBe(lines[1].id); expect(lines[0].unitPrice).toBe(lines[1].unitPrice);
});

test('line details open on double-click, stay open and toggle with keyboard', async ({ page, sales }) => {
  await open(page); await complete(page);
  const panel = page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  const ordinal = page.locator('.ag-row[row-index="0"] [col-id="ordinal"]');
  await ordinal.dblclick(); await expectAccessibleDetails(page);
  await panel.getByLabel('Indeks', { exact: true }).fill('SKU-1');
  await ordinal.dblclick(); await expectAccessibleDetails(page); await expect(panel.getByLabel('Indeks', { exact: true })).toHaveValue('SKU-1');
  const toggle = page.locator('.sales-line-actions').getByRole('button', { name: 'Zamknij szczegóły', exact: true });
  await expect(toggle).toHaveAttribute('aria-expanded', 'true');
  await expect(toggle.locator('img')).toHaveAttribute('src', '/icons/chevron-up.svg');
  await toggle.click(); await expect(panel).toHaveCount(0);
  const openButton = page.getByRole('button', { name: 'Szczegóły', exact: true });
  await page.locator('.ag-row[row-index="0"] [col-id="details"]').focus(); await page.keyboard.press('Tab');
  await expect(openButton).toBeFocused();
  await openButton.press('Tab'); await expect(page.getByRole('button', { name: 'Duplikuj pozycję', exact: true })).toBeFocused();
  await openButton.focus(); await openButton.press('Enter'); await expectAccessibleDetails(page);
  await page.locator('.sales-line-actions').getByRole('button', { name: 'Zamknij szczegóły', exact: true }).click(); await expect(panel).toHaveCount(0);
  expect(sales.creates).toHaveLength(0);
});

test('line double-click leaves editors, selects and action buttons working normally', async ({ page, sales }) => {
  await open(page); await complete(page);
  const panel = page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  const description = page.locator('.ag-row[row-index="0"] [col-id="description"]');
  await description.dblclick(); await description.locator('input').fill('Usługa');
  await description.locator('input').dblclick(); await expect(panel).toBeVisible();
  await expect(description.locator('input')).toHaveValue('Usługa');
  await description.locator('input').press('Enter');
  await page.locator('.ag-row[row-index="0"] [col-id="taxCode"]').dblclick();
  await expect(page.locator('.ag-cell-inline-editing [role="combobox"]')).toBeVisible();
  await expect(panel).toBeVisible(); await page.keyboard.press('Escape');
  await page.locator('.sales-line-actions').getByRole('button', { name: 'Zamknij szczegóły', exact: true }).click();
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).dblclick(); await expect(panel).toHaveCount(0);
  expect(sales.creates).toHaveLength(0);
});

test('inline line details expand independently between their own rows and preserve separate data', async ({ page, sales }) => {
  const previews: Draft[] = [];
  page.on('request', request => { if (new URL(request.url()).pathname === '/api/sales-invoices/preview') previews.push(request.postDataJSON().draft); });
  await open(page); await complete(page);
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).click();
  const ids = await page.locator('.ag-row [col-id="ordinal"]').evaluateAll(cells => cells.map(c => c.closest('.ag-row')!.getAttribute('row-id')!));
  const actions = (i: number) => page.locator('.ag-row[row-id="' + ids[i] + '"] .sales-line-actions');
  const panel = (i: number) => page.locator('.sales-line-details[data-line-id="' + ids[i] + '"]');
  await actions(0).getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await (await expectAccessibleDetails(page, 1)).getByLabel('Indeks', { exact: true }).fill('SKU-1');
  await actions(1).getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await (await expectAccessibleDetails(page, 2)).getByLabel('Indeks', { exact: true }).fill('SKU-2');
  await expect(page.locator('.sales-line-details')).toHaveCount(2);
  const firstRow = page.locator('.ag-row[row-id="' + ids[0] + '"] [col-id="ordinal"]');
  await firstRow.dblclick(); await expect(page.locator('.sales-line-details')).toHaveCount(2);
  await expect(panel(0).getByLabel('Indeks', { exact: true })).toHaveValue('SKU-1');
  const boxes = await Promise.all([firstRow.boundingBox(), panel(0).boundingBox(), page.locator('.ag-row[row-id="' + ids[1] + '"] [col-id="ordinal"]').boundingBox(), panel(1).boundingBox()]);
  expect(boxes[1]!.y).toBeGreaterThanOrEqual(boxes[0]!.y + boxes[0]!.height);
  expect(boxes[2]!.y).toBeGreaterThanOrEqual(boxes[1]!.y + boxes[1]!.height - 1);
  expect(boxes[3]!.y).toBeGreaterThanOrEqual(boxes[2]!.y + boxes[2]!.height);
  const gridBox = await page.locator('.sales-line-grid').boundingBox();
  expect(boxes[1]!.width).toBeGreaterThan(gridBox!.width - 25);
  await actions(0).getByRole('button', { name: 'Zamknij szczegóły', exact: true }).click();
  await expect(panel(0)).toHaveCount(0); await expect(panel(1)).toHaveCount(1);
  await actions(0).getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await expect(panel(0).getByLabel('Indeks', { exact: true })).toHaveValue('SKU-1');
  await expect(panel(1).getByLabel('Indeks', { exact: true })).toHaveValue('SKU-2');
  await expect.poll(() => previews.at(-1)?.lines.map(l => l.id)).toEqual(ids);
  await panel(0).getByRole('combobox', { name: 'Procedura', exact: true }).focus();
  await page.keyboard.press('Tab');
  await expect(panel(0).getByRole('button', { name: 'Zamknij szczegóły', exact: true })).toBeFocused();
  await page.keyboard.press('Tab');
  await expect(page.locator('.ag-row[row-id="' + ids[1] + '"] [col-id="description"]')).toBeFocused();
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
  await expect.poll(() => sales.creates.length).toBe(1);
  const saved = sales.creates[0].data.lines;
  expect(saved.map(l => l.id)).toEqual(ids); expect(saved.map(l => l.productCode)).toEqual(['SKU-1', 'SKU-2']);
  expect(saved.every(l => !('kind' in l) && !('line' in l) && !('expanded' in l))).toBe(true);
  expect(sales.saved!.lineResults.map(l => l.id)).toEqual(ids);
});

test('inline validation messages resize the panel and keep the following line below it', async ({ page, sales }) => {
  await page.route('**/api/sales-invoices/preview', route => {
    const draft = route.request().postDataJSON().draft as Draft;
    const result = preview(draft);
    if (draft.lines[0].productCode === 'BAD') result.issues.push({ path: `lines[${draft.lines[0].id}].productCode`, code: 'Invalid', message: 'Sprawdź poprawność indeksu produktu. '.repeat(8) });
    return route.fulfill({ json: result });
  });
  await open(page); await complete(page);
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).click();
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).first().click();
  const panel = await expectAccessibleDetails(page);
  const height = (await panel.boundingBox())!.height;
  const index = panel.getByLabel('Indeks', { exact: true });
  await index.fill('BAD'); await expect(index).toHaveAttribute('aria-invalid', 'true');
  await expect.poll(async () => (await panel.boundingBox())!.height).toBeGreaterThan(height);
  await expect.poll(async () => {
    const p = (await panel.boundingBox())!, next = await page.locator('.ag-row[row-index="2"] [col-id="ordinal"]').boundingBox();
    return !!next && next.y >= p.y + p.height - 1;
  }).toBe(true);
  const message = (await panel.locator('small').boundingBox())!, box = (await panel.boundingBox())!;
  expect(message.y + message.height).toBeLessThanOrEqual(box.y + box.height);
  await index.fill('GOOD'); await expect(panel.locator('small')).toHaveCount(0);
  await expect.poll(async () => (await panel.boundingBox())!.height).toBe(height);
  expect(sales.creates).toHaveLength(0);
});

test('line operations preserve detail edits and remove the selected row and its descriptions', async ({ page, sales }) => {
  await open(page); await complete(page); await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  const panel = page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  await expect(panel.locator('label')).toHaveCount(7); await expect(panel.getByRole('button', { name: 'Zamknij szczegóły', exact: true })).toBeVisible();
  await panel.getByLabel('Indeks', { exact: true }).fill('SKU-1');
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).click();
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await savedAndReopen(page, sales);
  const lines = sales.saved!.draft.lines; expect(lines.map(l => l.productCode)).toEqual(['SKU-1', 'SKU-1']);
  sales.saved!.draft.details.additionalDescriptions = lines.map(l => ({ lineId: l.id, key: 'Opis', value: 'Treść' }));
  await page.goto('/app/sales-drafts/' + sales.saved!.id);
  await page.locator('.ag-row[row-index="0"] .sales-line-actions').getByRole('button', { name: 'Usuń pozycję', exact: true }).click();
  await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect.poll(() => sales.puts.length).toBe(1);
  expect(sales.puts[0].draft.lines.map(l => l.id)).toEqual([lines[1].id]);
  expect(sales.puts[0].draft.details.additionalDescriptions!.map(d => d.lineId)).toEqual([lines[1].id]);
});

test('inline details keep two columns without overlapping the next line', async ({ page, sales }) => {
  await open(page); await complete(page);
  await page.getByRole('button', { name: 'Duplikuj pozycję', exact: true }).click();
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).first().click();
  const panel = page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true });
  const fields = panel.locator('fieldset');
  const columns = () => fields.locator('label').evaluateAll(labels => {
    const top = labels[0].getBoundingClientRect().top;
    return labels.filter(label => Math.abs(label.getBoundingClientRect().top - top) < 1).length;
  });
  const wideColumns = await columns();
  expect(wideColumns).toBe(2);
  const checkNoOverlap = async () => {
    await expect.poll(async () => {
      const p = await panel.boundingBox(), next = await page.locator('.ag-row[row-index="2"] [col-id="description"]').boundingBox();
      return !!p && !!next && next.y >= p.y + p.height - 1;
    }).toBe(true);
  };
  await checkNoOverlap();
  await page.locator('.sales-line-grid').evaluate(el => { el.style.width = '560px'; });
  await expect.poll(columns).toBe(2); await checkNoOverlap();
  await page.locator('.sales-line-grid').evaluate(el => { el.style.width = '300px'; });
  await expect.poll(columns).toBe(2);
  await checkNoOverlap(); await expectAccessibleDetails(page);
  await page.locator('.sales-line-grid').evaluate(el => { el.style.width = ''; });
  await expect.poll(columns).toBe(wideColumns); await checkNoOverlap();
  expect(sales.creates).toHaveLength(0);
});

test('Tab after the last complete editable cell skips presentation rows and focuses the new line',async({page,sales})=>{
  await open(page); await complete(page); await edit(page,'description','Usługa');
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  const cell=page.locator('.ag-row[row-index="0"] [col-id="discount"]'); await cell.click(); await cell.press('F2'); await cell.locator('input').press('Tab');
  await expect(page.locator('.ag-row[row-index="2"] [col-id="description"]')).toBeVisible();
  await expect(page.locator('.ag-row[row-index="2"] [col-id="description"] input')).toBeFocused();
  await expect(page.locator('.ag-row[row-index="2"] [col-id="ordinal"]')).toHaveText('2');
  await expect(page.locator('.sales-line-details')).toHaveCount(1); expect(sales.creates).toHaveLength(0);
});
test('editing a loaded Draft preserves unedited sections and actual payments',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  sales.saved!.draft.notes='Zachowana notatka'; sales.saved!.draft.details.partialPayments=[{amount:'1.00',paymentDate:'2026-12-01'}];
  await page.goto(`/app/sales-drafts/${sales.saved!.id}`); await page.getByLabel('Nazwa nabywcy',{exact:true}).fill('Zmiana lokalna');
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.puts.length).toBe(1);
  expect(sales.puts[0].draft.notes).toBe('Zachowana notatka'); expect(sales.puts[0].draft.details.partialPayments).toEqual([{amount:'1.00',paymentDate:'2026-12-01'}]);
});
test('historical approved read shows stored results and performs no preview or save',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  sales.saved!.documentStatus='Approved'; sales.saved!.calculationVersion='sales-v3'; sales.saved!.allowedActions=[]; const previews=sales.previews;
  await page.goto(`/app/sales-drafts/${sales.saved!.id}`); await expect(page.getByText(/Dokument tylko do odczytu/)).toContainText('sales-v3');
  await expect(page.getByRole('button',{name:'Zapisz projekt',exact:true})).toBeDisabled(); expect(sales.previews).toBe(previews);
  await expect(page.getByRole('button', { name: 'Duplikuj pozycję', exact: true })).toBeDisabled();
  await expect(page.getByRole('button', { name: 'Usuń pozycję', exact: true })).toBeDisabled();
  await page.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await expect(page.getByRole('region', { name: 'Szczegóły pozycji 1', exact: true }).getByLabel('Indeks', { exact: true })).toBeDisabled();
});
test('an existing positive global discount is preserved and has no editor or removal action',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  sales.saved!.draft.globalDiscount={kind:'Amount',value:'1.00'}; await page.goto(`/app/sales-drafts/${sales.saved!.id}`);
  await expect(page.getByRole('alert')).toContainText('rabatu globalnego'); await page.getByLabel('Nazwa nabywcy',{exact:true}).fill('Inny nabywca');
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.puts.length).toBe(1);
  expect(sales.puts[0].draft.globalDiscount).toEqual({kind:'Amount',value:'1.00'}); await expect(page.getByRole('button',{name:/Usuń rabat/})).toHaveCount(0);
});

test('create permission denial shows a safe read-only entry, without a form crash',async({page,sales})=>{
  await page.route('**/api/sales-invoices/form-options',route=>route.fulfill({json:{...options,allowedActions:[{action:'create',allowed:false,reasons:['PermissionDenied']}]}}));
  await page.goto('/login'); await loginUser(page,'user-A'); await page.goto('/app/sales-drafts/new');
  await expect(page.getByRole('alert')).toHaveText('Brak uprawnień do tworzenia projektu.'); await expect(page.getByRole('button',{name:'Zapisz projekt',exact:true})).toHaveCount(0); expect(sales.creates).toHaveLength(0);
});

test('GUS fills a one-off buyer and does not modify the catalog',async({page,sales})=>{
  const writes: string[] = []; page.on('request', r => { if (new URL(r.url()).pathname.startsWith('/api/contractors') && r.method() !== 'GET') writes.push(r.url()); });
  await page.route('**/api/contractors', route => route.fulfill({ json: [lookupContractor] }));
  await page.route('**/api/contractors/gus?*',route=>route.fulfill({json:[{nip:'8567346215',regon:'123456785',krs:null,fullName:'Nabywca z GUS',shortName:'GUS',address:{voivodeship:null,county:null,municipality:null,city:'Poznań',postalCode:'60-001',street:'Kwiatowa',buildingNumber:'12',apartmentNumber:null,postOfficeCity:null}}]}));
  await open(page); await page.getByRole('combobox', { name: 'Wyszukaj kontrahenta' }).fill('F'); await page.getByRole('option', { name: /Firma katalogowa/ }).click();
  await expect(page.getByRole('checkbox', { name: 'Nabywca jednorazowy' })).not.toBeChecked();
  await page.getByRole('button',{name:'Wyszukaj w GUS',exact:true}).click();
  await page.getByRole('dialog').getByLabel('NIP',{exact:true}).fill('8567346215'); await page.getByRole('dialog').getByRole('button',{name:/Pobierz|Szukaj/}).click();
  await expect(page.getByRole('dialog').getByRole('cell', { name: 'Kwiatowa 12 60-001 Poznań', exact: true })).toBeVisible();
  await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toHaveValue('Firma katalogowa');
  await page.getByRole('dialog').getByText('Nabywca z GUS',{exact:true}).dblclick(); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Nabywca z GUS'); await expect(page.getByRole('checkbox',{name:'Nabywca jednorazowy'})).toBeChecked();
  expect(writes).toEqual([]);
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.creates.length).toBe(1); expect(sales.creates[0].data.buyer!.sourceContractorId).toBeUndefined();
});

test('creating a contractor selects the ID returned by the API automatically',async({page,sales})=>{
  const contractor={id:'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee',fullName:'Nowy kontrahent',shortName:'NOWY',isActive:true,createdAt:'2026-12-05',nip:'8567346215',regon:null,krsNumber:null,euVatNumber:null,otherTaxNumber:null,isEuVatRegistered:false,addresses:[]};
  await page.route(`**/api/contractors/${contractor.id}`,route=>route.fulfill({json:contractor}));
  await page.route('**/api/contractors',route=>route.fulfill({status:route.request().method()==='POST'?201:200,json:route.request().method()==='POST'?{id:contractor.id}:[]}));
  await open(page); await page.getByRole('button',{name:'Dodaj i wstaw',exact:true}).click();
  await page.getByRole('dialog').getByLabel('Nazwa pełna *',{exact:true}).fill('Nowy kontrahent'); await page.getByRole('dialog').getByLabel('Nazwa skrócona *',{exact:true}).fill('NOWY'); await page.getByRole('dialog').getByLabel('Miejscowość',{exact:true}).fill('Poznań');
  await page.getByRole('dialog').getByRole('button',{name:'Zapisz',exact:true}).click(); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Nowy kontrahent'); await expect(page.getByRole('checkbox',{name:'Nabywca jednorazowy'})).not.toBeChecked();
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.creates.length).toBe(1); expect(sales.creates[0].data.buyer!.sourceContractorId).toBe(contractor.id);
});

test('the real form opens and edits 10,000 rows with row virtualization and worker results',async({page,sales})=>{
  await open(page); await complete(page); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await savedAndReopen(page,sales);
  const saved=sales.saved!; saved.draft.lines=Array.from({length:10000},(_,i)=>({...saved.draft.lines[0],id:`00000000-0000-0000-0000-${String(i).padStart(12,'0')}`}));
  const computed=preview(saved.draft); saved.lineResults=computed.lines; saved.taxSummaries=computed.taxSummaries; saved.totals=computed.totals;
  const start=Date.now(); await page.goto(`/app/sales-drafts/${saved.id}`); await expect(page.locator('.sales-form-footer')).toContainText('123');
  const renderTime=Date.now()-start; const rows=await page.locator('.sales-line-grid .ag-row').count(); expect(rows).toBeLessThan(100); expect(rows).toBeGreaterThan(0);
  await expect.poll(() => page.locator('.sales-line-grid').evaluate(el => el.getBoundingClientRect().height)).toBe(520);
  await page.locator('.sales-line-grid').evaluate(el => el.scrollIntoView({ block: 'center' }));
  await expect(page.locator('.sales-line-grid .ag-body-horizontal-scroll')).toBeVisible();
  expect(await page.locator('.sales-line-grid .ag-grid-viewport').evaluate(el => el.scrollHeight > el.clientHeight)).toBe(true);
  await page.getByLabel('Nazwa nabywcy',{exact:true}).fill('Zmiana przy 10000 pozycjach'); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Zmiana przy 10000 pozycjach');
  await expect(page.locator('.sales-form-footer')).toContainText('123');
  const metrics={renderTimeMs:renderTime,renderedRows:rows,lines:10000}; writeFileSync('../artifacts/4c-form-browser.json',JSON.stringify(metrics,null,2));
  await page.screenshot({path:'../artifacts/4c-form-10000.png'});
});

test('successful price-basis conversion applies the returned price and discount atomically',async({page,sales})=>{
  await page.route('**/api/sales-invoices/convert-price',route=>{
    const body=route.request().postDataJSON() as {draft:Draft;lineId:string}; const line=body.draft.lines.find(l=>l.id===body.lineId)!;
    return route.fulfill({json:{succeeded:true,code:null,message:null,line:{...line,priceBasis:'Gross',unitPrice:'12.3'}}});
  });
  await open(page); await complete(page); const cell=page.locator('.ag-row[row-index="0"] [col-id="priceBasis"]'); await cell.dblclick();
  await cell.getByRole('combobox').click(); await page.getByRole('option',{name:'Brutto',exact:true}).click();
  await expect(cell).toContainText('Brutto'); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.creates.length).toBe(1);
  expect(sales.creates[0].data.lines[0]).toMatchObject({priceBasis:'Gross',unitPrice:'12.3',discount:{kind:'Percent',value:'0'}});
});
test('a session without an active tenant shows a selection prompt without loading form data',async({page,sales,sessionApi})=>{
  sessionApi.setTenants('user-A',[]); await page.goto('/login'); await loginUser(page,'user-A'); await page.goto('/app/sales-drafts/new');
  await expect(page.getByText('Wybierz aktywnego tenanta, aby otworzyć formularz.',{exact:true})).toBeVisible(); expect(sales.creates).toHaveLength(0); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveCount(0);
});
test('clearing an optional bank account removes its snapshot and preserves other payment data',async({page,sales})=>{
  await open(page); await complete(page); await page.getByLabel('Rachunek',{exact:true}).fill('PL61109010140000071219812874');
  await page.getByLabel('Rachunek',{exact:true}).fill(''); await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.creates.length).toBe(1);
  expect(sales.creates[0].data.details.bankAccounts).toEqual([]); expect(sales.creates[0].data.details.paymentMethod).toBe(6); expect(sales.creates[0].data.details.paymentTerms).toHaveLength(1);
});
test('the contractor search offers active entries and preserves their source link',async({page,sales})=>{
  const c={id:'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee',fullName:'Kontrahent aktywny',shortName:'K',nip:'8567346215',isActive:true,createdAt:'2026-12-05',regon:null,krsNumber:null,euVatNumber:null,otherTaxNumber:null,isEuVatRegistered:false,addresses:[]};
  await page.route('**/api/contractors',route=>route.fulfill({json:[c,{...c,id:'dddddddd-dddd-dddd-dddd-dddddddddddd',fullName:'Nieaktywny',isActive:false}]}));
  await open(page); await page.getByRole('combobox',{name:'Wyszukaj kontrahenta',exact:true}).fill('K'); await expect(page.getByRole('option',{name:/Nieaktywny/})).toHaveCount(0);
  await page.getByRole('option',{name:'Kontrahent aktywny | 8567346215',exact:true}).click(); await expect(page.getByLabel('Nazwa nabywcy',{exact:true})).toHaveValue('Kontrahent aktywny');
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click(); await expect.poll(()=>sales.creates.length).toBe(1); expect(sales.creates[0].data.buyer!.sourceContractorId).toBe(c.id);
});


test.describe('4C audit regression', () => {
  const verbs = ['POST', 'PUT'] as const;
  const buttons = ['Zapisz projekt', 'Zapisz i zamknij'] as const;
  const sent = (sales: Scenario, verb: typeof verbs[number]) => verb === 'POST' ? sales.creates.map(r => r.data) : sales.puts.map(r => r.draft);
  async function prepare(page: Page, sales: Scenario, verb: typeof verbs[number]) {
    await open(page); await complete(page);
    if (verb === 'PUT') { await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await savedAndReopen(page, sales); }
  }
  for (const verb of verbs) for (const button of buttons) for (const entry of ['F2', 'double-click']) for (const value of ['7', '-']) {
    test(`active quantity ${verb} ${button} ${entry} ${value}`, async ({ page, sales }) => {
      await prepare(page, sales, verb); const before = sent(sales, verb).length;
      const cell = page.locator('.ag-row[row-index="0"] [col-id="quantity"]');
      if (entry === 'F2') { await cell.click(); await cell.press('F2'); } else await cell.dblclick();
      await cell.locator('input').fill(value);
      // Direct click, with no Enter, blur helper, sleep or delayed mouse release.
      await page.getByRole('button', { name: button, exact: true }).click();
      if (value === '-') {
        await expect(page.getByRole('button', { name: button, exact: true })).toBeDisabled();
        await expect(cell).toHaveText('-'); expect(sent(sales, verb)).toHaveLength(before);
      } else {
        await expect.poll(() => sent(sales, verb).length).toBe(before + 1);
        expect(sent(sales, verb)[before].lines[0].quantity).toBe('7');
        await expect(page).toHaveURL(/\/app\/invoices\/sales$/);
      }
    });
  }
  for (const [field, value, expected] of [
    ['description', 'Nowa nazwa', { description: 'Nowa nazwa' }],
    ['unit', 'opak.', { unit: 'opak.' }],
    ['unitPrice', '12,34567890', { unitPrice: '12.3456789' }],
    ['discount', '1,25', { discount: { kind: 'Percent', value: '1.25' } }],
  ] as const) test(`active ${field} is included in the request`, async ({ page, sales }) => {
    await prepare(page, sales, 'POST'); const cell = page.locator(`.ag-row[row-index="0"] [col-id="${field}"]`);
    await cell.scrollIntoViewIfNeeded(); await cell.click(); await cell.press('F2'); await cell.locator('input').fill(value);
    await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
    await expect.poll(() => sales.creates.length).toBe(1); expect(sales.creates[0].data.lines[0]).toMatchObject(expected);
  });
  for (const cancel of [false, true]) for (const field of ['quantity', 'saleDate']) test(`${field} commit or cancel=${cancel} before direct save`, async ({ page, sales }) => {
    await prepare(page, sales, 'POST');
    if (field === 'saleDate') {
      await page.getByRole('combobox', { name: 'Data sprzedaży — sposób', exact: true }).selectOption('PerLine');
      await page.locator('.sales-line-grid .ag-body-horizontal-scroll-viewport').evaluate(el => { el.scrollLeft = el.scrollWidth; });
    }
    const cell = page.locator(`.ag-row[row-index="0"] [col-id="${field}"]`);
    await cell.scrollIntoViewIfNeeded(); await cell.dblclick(); await cell.locator('input').fill(field === 'quantity' ? '7' : '2026-12-10');
    if (cancel) await cell.locator('input').press('Escape');
    await page.getByRole('button', { name: 'Zapisz i zamknij', exact: true }).click();
    await expect.poll(() => sales.creates.length).toBe(1);
    expect(sales.creates[0].data.lines[0][field] ?? null).toBe(cancel ? field === 'quantity' ? '1' : null : field === 'quantity' ? '7' : '2026-12-10');
  });
  for (const verb of verbs) for (const button of buttons) test(`no active editor ${verb} ${button}`, async ({ page, sales }) => {
    await prepare(page, sales, verb); const before = sent(sales, verb).length;
    await page.getByRole('button', { name: button, exact: true }).click();
    await expect.poll(() => sent(sales, verb).length).toBe(before + 1);
    expect(sent(sales, verb)[before].lines[0]).toMatchObject({ quantity: '1', unitPrice: '10' });
  });
  for (const verb of verbs) test(`multiple save activation sends one ${verb}`, async ({ page, sales }) => {
    await prepare(page, sales, verb); const before = sent(sales, verb).length;
    const cell = page.locator('.ag-row[row-index="0"] [col-id="quantity"]'); await cell.click(); await cell.press('F2'); await cell.locator('input').fill('7');
    let release!: () => void, arrive!: () => void, requests = 0;
    const gate = new Promise<void>(r => { release = r; }), arrived = new Promise<void>(r => { arrive = r; });
    await page.route('**/api/sales-invoices**', async route => {
      if (route.request().method() === verb && !route.request().url().endsWith('/preview')) { requests++; arrive(); await gate; }
      await route.fallback();
    });
    try {
      await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).evaluate(button => { (button as HTMLButtonElement).click(); (button as HTMLButtonElement).click(); });
      await arrived; await expect(page.getByRole('button', { name: 'Zapisz projekt', exact: true })).toBeDisabled(); expect(requests).toBe(1);
    } finally { release(); }
    await expect.poll(() => sent(sales, verb).length).toBe(before + 1);
    expect(sent(sales, verb)[before].lines[0].quantity).toBe('7');
    await expect(page).toHaveURL(/\/app\/invoices\/sales$/); expect(requests).toBe(1);
  });
  test('save waits for the active price basis conversion before capturing the payload', async ({ page, sales }) => {
    await prepare(page, sales, 'POST'); let release!: () => void, arrive!: () => void;
    const gate = new Promise<void>(r => { release = r; }), arrived = new Promise<void>(r => { arrive = r; });
    await page.route('**/api/sales-invoices/convert-price', async route => {
      const body = route.request().postDataJSON(); const line = body.draft.lines.find((l: Draft['lines'][number]) => l.id === body.lineId); arrive(); await gate;
      await route.fulfill({ json: { succeeded: true, code: null, message: null, line: { ...line, priceBasis: 'Gross', unitPrice: '12.3' } } });
    });
    const cell = page.locator('.ag-row[row-index="0"] [col-id="priceBasis"]'); await cell.dblclick();
    await cell.getByRole('combobox').click(); await page.getByRole('option', { name: 'Brutto', exact: true }).click(); await arrived;
    try {
      await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click();
      await expect(page.getByRole('button', { name: 'Zapisz projekt', exact: true })).toBeDisabled(); expect(sales.creates).toHaveLength(0);
    } finally { release(); }
    await expect.poll(() => sales.creates.length).toBe(1);
    expect(sales.creates[0].data.lines[0]).toMatchObject({ priceBasis: 'Gross', unitPrice: '12.3' });
  });

  const vectors = JSON.parse(readFileSync('../docs/analysis/sales-invoice-4c-vectors.json', 'utf8')) as { defaults: Draft; cases: { id: string; input: Partial<Draft>; expected: Calculation }[] };
  function seed(draft: Draft, calculated: Calculation): Invoice {
    return { id: '12345678-1234-1234-1234-123456789012', version: 'AAAAAAAAAAE=', documentStatus: 'Draft', revision: 1, draft,
      calculationVersion: 'sales-v4', calculationComplete: calculated.isComplete, resultsBeforeGlobalDiscount: calculated.resultsBeforeGlobalDiscount,
      totals: calculated.totals, lineResults: calculated.lines, taxSummaries: calculated.taxSummaries, missingData: [], calculationIssues: calculated.issues,
      allowedActions: [{ action: 'read', allowed: true, reasons: [] }, { action: 'updateDraft', allowed: true, reasons: [] }], invoiceNumber: null };
  }
  async function openSeed(page: Page, sales: Scenario) {
    await page.goto('/login'); await loginUser(page, 'user-A'); await page.goto('/app/sales-drafts/' + sales.saved!.id);
    await expect(page.getByLabel('Nazwa nabywcy', { exact: true })).toBeVisible();
  }
  for (const status of [200, 503]) test(`conflicting qualification stays incomplete with preview ${status}`, async ({ page, sales }) => {
    const vector = vectors.cases.find(v => v.id === 'domestic-code/Exempt/23')!;
    const draft = structuredClone({ ...vectors.defaults, ...vector.input, seller: options.seller }); sales.saved = seed(draft, vector.expected);
    let calls = 0;
    await page.route('**/api/sales-invoices/preview', route => { calls++; return route.fulfill({ status, json: status === 200 ? vector.expected : {} }); });
    await openSeed(page, sales);
    if (status === 503) await expect(page.getByText('Usługa jest chwilowo niedostępna. Spróbuj ponownie później.', { exact: true })).toBeVisible();
    await expect.poll(() => calls).toBeGreaterThan(0);
    await expect(page.getByText('Obliczenia niekompletne. Dostępne kwoty handlowe nie oznaczają kompletnego wyniku podatkowego.', { exact: true })).toBeVisible();
    await expect(page.locator('.sales-form-footer')).toContainText('Netto: — · VAT: — · Brutto: —');
    await expect(page.locator('.ag-row[row-index="0"] [col-id="gross"]')).toHaveText('—');
    await expect(page.locator('.ag-row[row-index="1"] [col-id="gross"]')).toHaveText('2,54');
    await expect(page.getByText(/^Rozbieżność kalkulatorów/)).toHaveCount(0);
    await expect(page.locator('.sales-summary tbody tr')).toHaveCount(0);
    expect(sales.creates).toHaveLength(0); expect(sales.puts).toHaveLength(0);
  });
  for (const kind of ['Percent', 'Amount']) for (const value of [null, '0', '5']) test(`preserves the existing global discount ${kind}/${value}`, async ({ page, sales }) => {
    const vector = vectors.cases.find(v => v.id === `global/PerLineNet/${kind}/${value}`)!;
    const draft = structuredClone({ ...vectors.defaults, ...vector.input, seller: options.seller }); sales.saved = seed(draft, vector.expected);
    await page.route('**/api/sales-invoices/preview', route => route.fulfill({ json: vector.expected })); await openSeed(page, sales);
    await expect(page.locator('.sales-summary tbody tr')).toHaveCount(value === null ? 0 : 2);
    await expect(page.getByText('Wyniki przed rabatem globalnym', { exact: true })).toHaveCount(value === '5' ? 1 : 0);
    if (value === null) await expect(page.getByRole('button', { name: /globalDiscount.value:.*RequiredForCalculation/ })).toBeVisible();
    await page.getByLabel('Nazwa nabywcy', { exact: true }).fill('Zmiana bez modyfikacji rabatu');
    await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await expect.poll(() => sales.puts.length).toBe(1);
    expect(sales.puts[0].draft.globalDiscount).toEqual({ kind, value });
  });
  for (const scenario of ['collapsed', 'one-panel', 'several-panels', 'deleted-before', 'duplicated-before', 'virtual-target']) test(`validation navigation resolves the stable ID ${scenario}`, async ({ page, sales }) => {
    const count = scenario === 'virtual-target' ? 80 : 5;
    const lines = Array.from({ length: count }, (_, i) => ({ id: `30000000-0000-0000-0000-${String(i + 1).padStart(12, '0')}`, description: `Pozycja ${i + 1}`, unit: 'szt.', quantity: null, unitPrice: null, priceBasis: 'Net' as const, taxCode: '23', discount: { kind: 'Percent' as const, value: '0' } }));
    const target = lines.at(-1)!.id, draft = { ...vectors.defaults, seller: options.seller, lines };
    sales.saved = seed(draft, preview(draft)); await openSeed(page, sales);
    const row = (id: string) => page.locator(`.ag-row[row-id="${id}"]`);
    if (scenario !== 'collapsed') await row(lines[0].id).getByRole('button', { name: 'Szczegóły', exact: true }).click();
    if (scenario === 'several-panels' || scenario === 'deleted-before') await row(lines[1].id).getByRole('button', { name: 'Szczegóły', exact: true }).click();
    if (scenario === 'deleted-before') await row(lines[0].id).getByRole('button', { name: 'Usuń pozycję', exact: true }).click();
    if (scenario === 'duplicated-before') await row(lines[1].id).getByRole('button', { name: 'Duplikuj pozycję', exact: true }).click();
    if (scenario === 'virtual-target') { await expect(row(target)).toHaveCount(0); expect(await page.locator('.ag-row [col-id="ordinal"]').count()).toBeLessThan(count); }
    await page.route(`**/api/sales-invoices/${sales.saved.id}`, route => route.fulfill({ status: 422, json: { code: 'ValidationFailed', issues: [{ path: `lines[${target}].description`, code: 'Invalid', message: 'AUDIT focus target' }] } }));
    await page.getByRole('button', { name: 'Zapisz projekt', exact: true }).click(); await page.getByRole('button', { name: /AUDIT focus target/ }).click();
    const focused = page.locator('.ag-cell-focus[col-id="description"]'); await expect(focused).toHaveText(`Pozycja ${count}`);
    await expect(focused).toBeFocused(); await expect(focused).toBeInViewport();
    expect(await focused.evaluate(el => el.closest('.ag-row')?.getAttribute('row-id'))).toBe(target);
    expect(await page.locator('.sales-line-grid').evaluate(el => el.getBoundingClientRect().height)).toBeLessThanOrEqual(520);
  });
});
