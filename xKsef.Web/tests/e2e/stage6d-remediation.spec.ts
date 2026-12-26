import { expect, type Page } from '@playwright/test';
import { test, open, editor } from '../fixtures/productInvoiceApi';
import { draft, invoice } from '../../src/features/salesInvoices/productSelection.fixtures';

// Force column definitions to commit at the form's tracking callback. Fresh
// valueGetter functions model LineGrid's real column regeneration. Values are
// never replaced by the harness. React's flush is exposed only in the browser test.
async function exposeFlush(page: Page) {
  await page.route('**/assets/index-*.js', async route => {
    const response = await route.fetch(), body = await response.text();
    const matches = [...body.matchAll(/(\w+)\.flushSync=function\((\w+)\)\{/g)];
    expect(matches).toHaveLength(1);
    await route.fulfill({ response, body: body.replace(matches[0][0], `globalThis.__editorTestFlush=${matches[0][0]}`) });
  });
}
async function forceTrackingCommit(page: Page) {
  await page.evaluate(() => {
    const w=window as unknown as {__editorTestFlush:(fn:()=>void)=>void;__trackingCommits:number};w.__trackingCommits=0;
    document.addEventListener('input',event=>{
      const element=(event.target as Element).closest('.sales-line-grid');if(!element)return;
      let fiber=(element as unknown as Record<string,any>)[Object.keys(element).find(k=>k.startsWith('__reactFiber$'))!];while(fiber&&!fiber.memoizedProps?.grid)fiber=fiber.return;
      if(!fiber)throw Error('Missing LineGrid API');const api=fiber.memoizedProps.grid.current;
      const props=(element as unknown as Record<string,Record<string,unknown>>)[Object.keys(element).find(k=>k.startsWith('__reactProps$'))!];
      if(!w.__editorTestFlush)throw Error('Missing React flush instrumentation');
      for(const key of ['onInputCapture','onChange']) {
        const handler=props[key] as ((event:unknown)=>void)|undefined;
        if(handler){let committed=false;props[key]=(event:unknown)=>{if(committed)return handler(event);committed=true;w.__trackingCommits++;handler(event);api.setGridOption('columnDefs',api.getGridOption('columnDefs').map((c:any)=>({...c,...(typeof c.valueGetter==='function'?{valueGetter:(p:unknown)=>c.valueGetter(p)}:{})})));w.__editorTestFlush(()=>{});w.__editorTestFlush(()=>{});};}
      }
    },{capture:true,once:true});
  });
}
for (const existing of [false, true]) test(`6D R01 keeps typed name across capture commit (${existing ? 'existing' : 'new'} line)`, async ({ page, catalog }) => {
  const d = draft(); d.lines[0].description = 'Pierwsza';
  catalog.saved = { ...invoice(d), allowedActions: [{ action: 'updateDraft', allowed: true, reasons: [] }] };
  await exposeFlush(page); await open(page); await page.goto('/app/sales-drafts/' + catalog.saved.id);
  await expect(page.getByRole('button', { name: 'Wybierz produkty', exact: true })).toBeEnabled();
  if (!existing) await page.getByRole('button', { name: 'Dodaj pozycję', exact: true }).click();
  const row = page.locator(`.ag-row[row-index="${existing ? 0 : 1}"]`), cell = row.locator('[col-id="description"]');
  if (existing) { await cell.focus(); await page.keyboard.press('F2'); }
  const input = cell.getByRole('combobox'); await expect(input).toBeVisible();
  await forceTrackingCommit(page);
  await input.fill('Nowa lokalna pozycja');
  await expect(input).toHaveValue('Nowa lokalna pozycja');
  expect(await page.evaluate(()=>(window as unknown as {__trackingCommits:number}).__trackingCommits)).toBeGreaterThan(0);
  await input.press('Enter'); await expect(cell).toHaveText('Nowa lokalna pozycja');
  await row.getByRole('button', { name: 'Szczegóły', exact: true }).click();
  await page.getByRole('button', { name: 'Zapisz jako produkt', exact: true }).click();
  await expect(page.getByRole('dialog').locator('input[name="name"]')).toHaveValue('Nowa lokalna pozycja');
});
for(const [field,value,expected] of [['unit','opak.','opak.'],['quantity','2,123456','2.123456'],['unitPrice','7,12345678','7.12345678'],['discount','3,125','3.125']])test(`R01 native ${field} keeps manual input through tracking and save`,async({page,catalog})=>{
  const d=draft();catalog.saved={...invoice(d),allowedActions:[{action:'updateDraft',allowed:true,reasons:[]}]};
  await open(page);await page.goto('/app/sales-drafts/'+catalog.saved.id);
  const input=await editor(page,field);await input.fill(value);await input.press('Enter');
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click();await expect.poll(()=>catalog.writes.length).toBe(1);
  const line=catalog.writes[0].lines[0];expect(field==='discount'?line.discount?.value:line[field]).toBe(expected);
  expect(line.description).toBe(d.lines[0].description);
});
for(const cancel of [false,true])test(`R01 ${cancel?'Escape cancels':'intentional empty name remains empty'} without substituting a name`,async({page,catalog})=>{
  const d=draft();catalog.saved={...invoice(d),allowedActions:[{action:'updateDraft',allowed:true,reasons:[]}]};
  await open(page);await page.goto('/app/sales-drafts/'+catalog.saved.id);await expect(page.getByRole('button',{name:'Wybierz produkty',exact:true})).toBeEnabled();
  const input=await editor(page);await input.fill(cancel?'Anulowana':'');
  if(cancel){await input.press('Escape');await input.press('Escape');}else await input.press('Enter');
  await expect(page.locator('.ag-row[row-index="0"] [col-id="description"]')).toHaveText(cancel?d.lines[0].description!:'');
});
