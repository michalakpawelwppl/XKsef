import { expect } from '@playwright/test';
import type { Page } from '@playwright/test';
import { test as base, loginUser, tenantA } from './sharedBrowserSession';
import { product, context, result, snapshot, invoice } from '../../src/features/salesInvoices/productSelection.fixtures';
import type { Product, ProductWrite } from '../../src/features/products/ProductClient';
import type { Draft, Invoice, Line } from '../../src/features/salesInvoices/types';
import type { ResolveRequest } from '../../src/features/salesInvoices/productSelection';
import type { ProductSourceSnapshot, SelectionContext } from '../../src/features/salesInvoices/productSources';
import type { CompareRequest } from '../../src/features/salesInvoices/productRefresh';
import { calculate } from '../../src/features/salesInvoices/calculator';
import { catalogFixture } from './referenceCatalog';
export interface CatalogScenario { products: Product[]; resolves: ResolveRequest[]; creates: ProductWrite[]; writes: Draft[]; saved: Invoice|null; resolveDelay: number; saveDelay: number; canWrite: boolean; denyRead: boolean; failLink: boolean; failBatch:number; resolveHook?: () => Promise<void>; compares?:CompareRequest[]; compareHook?:(scope:SelectionContext,index:number)=>void; compareFailure?:number }
export function sourceFixture(p:Product,currency:string):ProductSourceSnapshot {
  const s=snapshot(p),price=p.prices.find(x=>x.currency===currency);s.price.value={currency,hasEntry:!!price,amount:price?.amount??null,priceBasis:price?.priceBasis??null,currencyReference:null};
  s.identity.value={code:p.data.code,unit:p.data.unit,gtin:p.data.gtin,pkwiu:p.data.pkwiu,cn:p.data.cn,pkob:p.data.pkob,gtu:p.data.gtu,procedure:p.data.procedure===null?null:['WSTO_EE','IED','TT_D','I_42','I_63','B_SPV','B_SPV_DOSTAWA','B_MPV_PROWIZJA'][p.data.procedure]};return s;
}
const options = { seller:{name:'Firma syntetyczna',identifierKind:'Nip',identifier:'8567346215'},series:[],currencies:['PLN','EUR'],taxCodes:['23','8','zw'],allowedActions:[{action:'create',allowed:true,reasons:[]}] };
export const test = base.extend<{ catalog: CatalogScenario }>({ catalog: async ({page,sessionApi},use) => {
  sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'User'}]);
  const c:CatalogScenario = {products:Array.from({length:105},(_,i) => {const p=product();p.data.name='Produkt '+String(i+1).padStart(3,'0');p.data.code='KOD-'+(i+1);return p;}),resolves:[],creates:[],writes:[],saved:null,resolveDelay:0,saveDelay:0,canWrite:true,denyRead:false,failLink:false,failBatch:0};
  const sources=new Map<string,ProductSourceSnapshot>();
  const errors:string[]=[];page.on('pageerror',e=>errors.push(e.message));page.on('console',m=>{if(m.type()==='error'&&m.text().startsWith('AG Grid:'))errors.push(m.text());});
  await page.route('**/api/products**',async route => {
    const req=route.request(),url=new URL(req.url());
    if(c.denyRead)return route.fulfill({status:403,json:{permission:'Products.Read'}});
    if(req.method()==='POST'){const body=req.postDataJSON() as ProductWrite;c.creates.push(body);let p=c.products.find(p=>p.id===body.productId);const replayed=!!p;if(!p){p={id:body.productId,data:body.data,prices:body.prices,isActive:true,version:'AAAAAAAAAAE='};c.products.push(p);}return route.fulfill({json:{current:p,replayed,creationIdentity:'created-identity'}});}
    if(url.pathname.endsWith('/form-options'))return route.fulfill({json:catalogFixture()});
    const q=(url.searchParams.get('q')??'').toLowerCase(),pageNo=Number(url.searchParams.get('page')??1),size=Number(url.searchParams.get('pageSize')??50),kind=url.searchParams.get('kind');const all=c.products.filter(p=>p.isActive&&(!kind||p.data.kind===kind)&&[p.data.name,p.data.code,p.data.gtin].some(x=>x?.toLowerCase().includes(q)));
    return route.fulfill({json:{items:all.slice((pageNo-1)*size,pageNo*size),total:all.length,page:pageNo,pageSize:size,canWrite:c.canWrite,canChangeActiveStatus:false}});
  });
  await page.route('**/api/sales-invoices**',async route => {
    const req=route.request(),path=new URL(req.url()).pathname;
    if(path.endsWith('/form-options'))return route.fulfill({json:options});
    if(path.endsWith('/preview')){const draft=req.postDataJSON().draft as Draft;return route.fulfill({json:calculate({...draft,lines:draft.lines.map(l=>({...l,quantity:l.quantity??null,unitPrice:l.unitPrice??null}))})});}
    if(path.endsWith('/product-sources/compare')){
      const body=req.postDataJSON() as CompareRequest;c.compares??=[];c.compares.push(body);
      if(c.denyRead)return route.fulfill({status:403,json:{permission:'Products.Read'}});
      if(c.compareFailure)return route.fulfill({status:c.compareFailure,json:{code:c.compareFailure===409?'ProductSourceConflict':'Unavailable'}});
      const scope={...context(),tenantId:tenantA,invoiceId:body.invoiceId,invoiceVersion:body.invoiceVersion,currency:body.currency};c.compareHook?.(scope,c.compares.length);
      return route.fulfill({json:{context:scope,checkedAt:new Date().toISOString(),items:body.productIds.map(id=>{const p=c.products.find(p=>p.id===id);return p?{productId:id,status:p.isActive?'Active':'Inactive',productVersion:p.version,source:sourceFixture(p,body.currency),requiresTaxSelection:false}:{productId:id,status:'Unavailable',productVersion:null,source:null,requiresTaxSelection:false};})}});
    }
    if(path.endsWith('/product-selections/resolve')) {
      const body=req.postDataJSON() as ResolveRequest;c.resolves.push(body);if(c.resolveDelay)await new Promise(r=>setTimeout(r,c.resolveDelay));if(c.resolveHook)await c.resolveHook();if(c.failBatch===c.resolves.length||c.failLink&&body.items.some(i=>i.kind==='LinkCreated'))return route.fulfill({status:409,json:{code:'ProductSourceConflict'}});
      const scope={...context(),tenantId:tenantA,invoiceId:body.invoiceId,invoiceVersion:body.invoiceVersion,currency:body.currency};
      const items=body.items.map(i=>{const p=c.products.find(p=>p.id===i.productId)!;const r=result(i.line,p,scope,i.kind);r.selection.explicitTaxCode=i.explicitTaxCode??null;r.selection.creationIdentity=i.creationIdentity??null;const price=p.prices.find(x=>x.currency===body.currency);r.proposal={...r.proposal,unitPrice:price?.amount??null,priceBasis:price?.priceBasis??i.line.priceBasis??'Net',taxCode:i.explicitTaxCode??'23'};if(i.kind==='LinkCreated')r.proposal={...i.line,sourceProductId:p.id,productSourceSnapshot:snapshot(p)};
        if(i.kind==='Refresh'){
          const current=sourceFixture(p,body.currency),old=sources.get(i.lineId)??c.saved?.draft.lines.find(l=>l.id===i.lineId)?.productSourceSnapshot??current,merged=structuredClone(old),proposal={...i.line,unit:i.line.unit??null,quantity:i.line.quantity??null};
          for(const group of i.groups){const key=group.toLowerCase() as keyof Omit<ProductSourceSnapshot,'format'|'productId'>;(merged as unknown as Record<string,unknown>)[key]=current[key];}
          if(i.groups.includes('Name'))proposal.description=p.data.name;
          if(i.groups.includes('Identity'))Object.assign(proposal,{productCode:p.data.code,unit:p.data.unit,gtin:p.data.gtin,pkwiu:p.data.pkwiu,cn:p.data.cn,pkob:p.data.pkob,gtu:p.data.gtu,procedure:current.identity.value.procedure});
          if(i.groups.includes('Price'))Object.assign(proposal,{unitPrice:price?.amount??null,priceBasis:price?.priceBasis??i.line.priceBasis});
          r.proposal={...proposal,sourceProductId:p.id,productSourceSnapshot:merged};r.selection.groups=i.groups;
        }
        sources.set(i.lineId,r.proposal.productSourceSnapshot!);return r;});
      return route.fulfill({json:{context:scope,items}}).catch(()=>{});
    }
    if(path.endsWith('/convert-price'))return route.fulfill({json:{succeeded:false,message:'Brak reprezentowalnej konwersji.',line:null}});
    if(req.method()==='GET')return path==='/api/sales-invoices'?route.fulfill({json:{items:[],totalCount:0,allowedActions:[]}}):route.fulfill({json:c.saved});
    const body=req.postDataJSON(),d:Draft=body.data??body.draft;c.writes.push(structuredClone(d));if(c.saveDelay)await new Promise(r=>setTimeout(r,c.saveDelay));
    const old=new Map(c.saved?.draft.lines.map(l=>[l.id,l])??[]);
    d.lines=d.lines.map((l:Line)=>{const s=l.sourceSelection?.at(-1),p=s&&c.products.find(p=>p.id===s.productId),{sourceSelection:_,copySourceLineId:__,...values}=l;return {...values,sourceProductId:p?.id??old.get(l.id)?.sourceProductId,productSourceSnapshot:sources.get(l.id)??(p?snapshot(p):old.get(l.id)?.productSourceSnapshot)};});delete d.productSelectionContexts;delete d.productCopySources;
    c.saved={...invoice(d),id:body.invoiceId??c.saved!.id,allowedActions:[{action:'updateDraft',allowed:true,reasons:[]}]};
    return route.fulfill({json:req.method()==='POST'?{current:c.saved,inProgress:false}:c.saved});
  });
  await use(c);expect(errors).toEqual([]);
} });
export async function open(page:Page){await page.goto('/login');await loginUser(page,'user-A');await page.goto('/app/sales-drafts/new');await expect(page.getByRole('heading',{name:'Nowa faktura sprzedaży'})).toBeVisible();}
export async function editor(page:Page,field='description'){const cell=page.locator('.ag-row[row-index="0"] [col-id="'+field+'"]');await cell.click();await cell.press('F2');return cell.locator('input').first();}
export async function selectFirst(page:Page,name='Produkt 001'){const input=await editor(page);await expect(input).toHaveAttribute('role','combobox');await input.fill(name);await page.getByRole('option').filter({hasText:name}).first().click();await expect(page.locator('.ag-row[row-index="0"] [col-id="description"]')).toHaveText(name);}
