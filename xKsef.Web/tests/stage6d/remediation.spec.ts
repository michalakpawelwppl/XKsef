import { test, expect, type BrowserContext, type Page } from '@playwright/test';
import { account, tenant, request, createProduct, openNew, reopen, edit, select, save, sqlLines } from '../stage6c/realFixture';
import type { Line } from '../../src/features/salesInvoices/types';
let cookies: Awaited<ReturnType<BrowserContext['cookies']>>;
test.beforeAll(async ({ browser }) => { const c = await browser.newContext({ ignoreHTTPSErrors: true }); cookies = await account(c); await c.close(); });
test.beforeEach(async ({ page }) => { await page.context().addCookies(cookies); });
async function formLine(page:Page):Promise<Line> {
  return page.locator('.sales-line-grid').evaluate(element=>{
    let fiber=(element as unknown as Record<string,any>)[Object.keys(element).find(k=>k.startsWith('__reactFiber$'))!];
    while(fiber&&!fiber.memoizedProps?.state?.draft)fiber=fiber.return;
    if(!fiber)throw Error('Missing LineGrid state');return structuredClone(fiber.memoizedProps.state.draft.lines[0]);
  });
}
const cases = [
  ['Name','Nazwa',['name']], ['Identity','Identyfikatory i klasyfikacje (8 pól)',['identity']],
  ['Vat','VAT i podstawa zwolnienia',['vat','exemption']], ['Annex15','Załącznik 15',['annex15']], ['Price','Cena i netto/brutto',['price']],
] as const;
for(const [mask,label,selected] of cases) test(`R02 real ${mask} preserves unselected snapshots in form, save, GET and SQL`,async({page})=>{
  const company=await tenant(page),p=await createProduct(page,company,'R02 '+mask);
  await openNew(page);await select(page,0,p.data.name);await edit(page,0,'unitPrice','77');await edit(page,0,'unit','Ręczna');
  const first=await save(page),before=first.draft.lines[0].productSourceSnapshot!,sqlOriginal=JSON.parse(sqlLines(company,first.id)[0].ProductSourceSnapshot!);
  const update=await request(page,'/api/products/'+p.id,'PUT',{productId:p.id,version:p.version,data:{...p.data,name:'Nowa '+mask,unit:'opak.',code:'NOWY',annex15:2},prices:[{currency:'PLN',amount:'999',priceBasis:'Gross'}]},company);
  expect(update.status).toBe(200);await reopen(page,first.id);
  await page.getByRole('button',{name:'Porównaj i odśwież produkty',exact:true}).click();
  const dialog=page.getByRole('dialog',{name:'Porównaj i odśwież dane produktów',exact:true});
  await dialog.getByRole('checkbox',{name:label+' — pozycja 1',exact:true}).check();
  await dialog.getByRole('button',{name:'Zastosuj wybrane grupy',exact:true}).click();await expect(dialog).toHaveCount(0);
  const local=await formLine(page),after=await save(page),get=await request(page,'/api/sales-invoices/'+after.id,'GET',undefined,company);
  expect(get.status).toBe(200);
  const rows=sqlLines(company,after.id);
  const persisted=JSON.parse(rows[0].ProductSourceSnapshot!);
  // Compare all group objects, including sourceVersion and nested provenance.
  for(const key of ['name','identity','vat','exemption','annex15','price'] as const){
    const expected=selected.includes(key as never)?local.productSourceSnapshot![key]:before[key];
    expect(local.productSourceSnapshot![key]).toEqual(expected);
    expect(after.draft.lines[0].productSourceSnapshot![key]).toEqual(expected);
    expect(get.data.draft.lines[0].productSourceSnapshot[key]).toEqual(expected);
    const storedKey=key[0].toUpperCase()+key.slice(1);
    // SQL stores the domain's PascalCase representation; compare its complete
    // objects to the same representation before Refresh for unselected groups.
    expect(persisted[storedKey].SourceVersion).toBe(expected.sourceVersion);
    if(!selected.includes(key as never))expect(persisted[storedKey]).toEqual(sqlOriginal[storedKey]);
  }
  if(mask!=='Price')expect(local.unitPrice).toBe('77.00000000');
  if(mask!=='Identity')expect(local.unit).toBe('Ręczna');
  await reopen(page,after.id);expect((await formLine(page)).productSourceSnapshot).toEqual(after.draft.lines[0].productSourceSnapshot);
});
test('R02 inconsistent real resolver response is refused without changing form or SQL',async({page})=>{
  const company=await tenant(page),p=await createProduct(page,company,'R02 wire');await openNew(page);await select(page,0,p.data.name);const first=await save(page);await reopen(page,first.id);
  const before=await formLine(page),sqlBefore=sqlLines(company,first.id);
  await page.route('**/api/sales-invoices/product-selections/resolve',async route=>{
    const response=await route.fetch(),body=await response.json();body.items[0].proposal.productSourceSnapshot.price.value.amount='999';await route.fulfill({response,json:body});
  });
  await page.getByRole('button',{name:'Porównaj i odśwież produkty',exact:true}).click();const dialog=page.getByRole('dialog',{name:'Porównaj i odśwież dane produktów',exact:true});
  await dialog.getByRole('checkbox',{name:'Nazwa — pozycja 1',exact:true}).check();await dialog.getByRole('button',{name:'Zastosuj wybrane grupy',exact:true}).click();
  await expect(dialog.getByRole('alert')).toBeVisible();await expect(dialog.getByRole('checkbox',{name:'Nazwa — pozycja 1',exact:true})).toBeChecked();
  expect(await formLine(page)).toEqual(before);expect(sqlLines(company,first.id)).toEqual(sqlBefore);
});
