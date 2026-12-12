import { it, expect, vi } from 'vitest';
import { ApiClient } from '../../platform/api/ApiClient';
import type { Fetch } from '../../platform/api/ApiClient';
import { RequestContext, StaleContextError } from '../../platform/session/RequestContext';
import { SalesApiClient } from './SalesApiClient';
import { newDraft } from './formState';
import type { Options } from './types';
const options: Options = { seller:{name:'Firma',identifierKind:'Nip',identifier:'8567346215'},currencies:['PLN'],taxCodes:['23'],series:[],allowedActions:[] };
const json = (body: unknown, status=200) => new Response(JSON.stringify(body),{status,headers:{'Content-Type':'application/json'}});
function setup(handler: Fetch) { const context=new RequestContext(); context.selectTenant('A'); const fetch=vi.fn<Fetch>(async(path,init)=>String(path).endsWith('/csrf')?json({requestToken:'token',headerName:'X-CSRF-TOKEN'}):handler(path,init)); const api=new ApiClient(context,fetch); return { client:new SalesApiClient(api),context,fetch }; }
const signal=()=>new AbortController().signal;
it('retains only whitelisted structured error details and operation outcome',async()=>{
  const {client}=setup(async()=>json({code:'ConcurrencyConflict',operationId:'op',traceId:'trace',issues:[{path:'lines[id].discount.value',code:'RequiredForCalculation',message:'Uzupełnij rabat.'}],operation:{inProgress:false,original:{status:'Rejected',code:'ValidationFailed'},current:{secret:'not disclosed'}},sql:'not disclosed'},409));
  await expect(client.create('id','op',newDraft(options,'2026-12-05'),signal())).rejects.toMatchObject({status:409,details:{code:'ConcurrencyConflict',operationId:'op',issues:[{path:'lines[id].discount.value'}],operation:{inProgress:false,status:'Rejected',code:'ValidationFailed'}}});
  try { await client.create('id','op',newDraft(options,'2026-12-05'),signal()); } catch(e) { expect(JSON.stringify(e)).not.toContain('not disclosed'); }
});
it('preview uses tenant, CSRF, a full exact-string input and never a recalculate route',async()=>{
  const result={calculationVersion:'sales-v4',isComplete:false,resultsBeforeGlobalDiscount:false,totals:{net:null,vat:null,gross:null,vatPln:null},lines:[],taxSummaries:[],issues:[]};
  const {client,fetch}=setup(async()=>json(result)); const d=newDraft(options,'2026-12-05'); d.lines[0].discount={kind:'Amount',value:null};
  expect(await client.preview(d,signal())).toEqual(result); const [path,init]=fetch.mock.calls.at(-1)!;
  expect(path).toBe('/api/sales-invoices/preview'); expect(init!.method).toBe('POST'); expect(new Headers(init!.headers).get('X-CSRF-TOKEN')).toBe('token'); expect(new Headers(init!.headers).get('X-Tenant-Id')).toBe('A'); expect(JSON.parse(String(init!.body)).draft.lines[0].discount.value).toBeNull();
});
it.each(['tenant','session'] as const)('rejects a late preview after %s changes, including A-B-A',async change=>{
  let release!: (r:Response)=>void, arrive!:()=>void; const arrived=new Promise<void>(r=>arrive=r);
  const {client,context}=setup(async()=>{arrive(); return await new Promise<Response>(r=>release=r);});
  const pending=client.preview(newDraft(options,'2026-12-05'),signal()); const assertion=expect(pending).rejects.toBeInstanceOf(StaleContextError);
  await arrived; if(change==='tenant'){context.selectTenant('B');context.selectTenant('A');}else context.newSession(); release(json({})); await assertion;
});
it('rejects financial JSON numbers instead of silently treating them as ExactDecimal',async()=>{
  const {client}=setup(async()=>json({calculationVersion:'sales-v4',isComplete:true,totals:{net:10,vat:'2.30',gross:'12.30',vatPln:'2.30'},lines:[],taxSummaries:[],issues:[]}));
  await expect(client.preview(newDraft(options,'2026-12-05'),signal())).rejects.toMatchObject({status:502});
});
it('maps the backend Line conversion contract without losing line details',async()=>{
  const d=newDraft(options,'2026-12-05'); const line={...d.lines[0],unitPrice:'12.3',priceBasis:'Gross',productCode:'CODE',discount:{kind:'UnitAmount',value:'1.23'}};
  const {client}=setup(async()=>json({succeeded:true,code:null,message:null,line}));
  const converted=await client.convert(d,line.id,'Gross',signal()); expect(converted.succeeded).toBe(true); expect(converted.convertedLine).toEqual(line);
});
