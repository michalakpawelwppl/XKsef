import { expect, it, vi } from 'vitest';
import { readFileSync } from 'node:fs';
import { ApiClient, type Fetch } from '../../platform/api/ApiClient';
import { RequestContext, StaleContextError } from '../../platform/session/RequestContext';
import { ReferenceCatalogClient } from './ReferenceCatalogClient';
const kinds=['Unknown','Known','Open','NotUniversal'];
const treatments=['DomesticTaxable','DomesticZero','IntraCommunitySupplyZero','ExportZero','Exempt','OutsidePolandOther','OutsidePolandArticle100Services','DomesticReverseCharge'];
function bundle(){const p=JSON.parse(readFileSync(new URL('../../../../xKsef.Infrastructure/ReferenceData/Data/2026-12-12.json',import.meta.url),'utf8'));return {sequence:p.sequence,version:p.version,verifiedThrough:p.verifiedThrough,sources:p.sources,vatRates:p.vatRates.map((v:any)=>({...v,value:String(v.value),treatment:treatments[v.treatment],numericRateValue:v.treatment<4?String(v.value):null})),exemptions:p.exemptions.map((e:any)=>({...e,kind:['PolishLaw','EuDirective','OtherLegalBasis'][e.kind]})),currencies:p.currencies.map((c:any)=>({...c,period:{...c.period,fromKind:kinds[c.period.fromKind],untilKind:kinds[c.period.untilKind]},fa3Allowed:true,salesV4Supported:c.minorUnits===2}))};}
const response=(body:unknown,status=200)=>new Response(JSON.stringify(body),{status,headers:{'Content-Type':'application/json'}});
function setup(fetch:Fetch){const context=new RequestContext();context.selectTenant('A');const api=new ApiClient(context,fetch);return {context,api,client:new ReferenceCatalogClient(api)};}
it('preserves precision, versions and separate capabilities in tenant scope',async()=>{const fetch=vi.fn<Fetch>(async()=>response(bundle()));const {client}=setup(fetch);const p=await client.read();expect(p.vatRates).toHaveLength(14);expect(p.currencies.find(c=>c.code==='JPY')).toMatchObject({minorUnits:0,fa3Allowed:true,salesV4Supported:false});expect(new Headers(fetch.mock.calls[0][1]?.headers).get('X-Tenant-Id')).toBe('A');});
it.each(Array.from({length:18},(_,i)=>i))('rejects malformed technical catalog %i',async mutation=>{const p=bundle();switch(mutation){
case 0:p.sequence=0;break;case 1:p.vatRates[0].value=23;break;case 2:p.currencies[0].minorUnits=5;break;case 3:p.sources=null;break;
case 4:p.vatRates.pop();break;case 5:p.vatRates[0].code='24';break;case 6:p.vatRates[0].treatment='Exempt';break;case 7:p.vatRates[0].numericRateValue=null;break;
case 8:p.exemptions=[null];break;case 9:p.exemptions[0].text='x'.repeat(257);break;case 10:p.currencies.push(p.currencies[0]);break;case 11:p.currencies[0].period.from='2026-99-99';break;
case 12:p.sources[0].sha256='bad';break;case 13:p.verifiedThrough='garbage';break;case 14:(p as any).legalMatrix={};break;
case 15:p.vatRates[0].code='constructor';delete p.vatRates[0].value;delete p.vatRates[0].treatment;delete p.vatRates[0].numericRateValue;break;
case 16:p.currencies[0].code=['USD'];break;case 17:p.verifiedThrough='0000-01-01';break;}
await expect(setup(async()=>response(p)).client.read()).rejects.toMatchObject({status:502});});
it('reports unpublished data without substituting a local catalog',async()=>{await expect(setup(async()=>response({},503)).client.read()).rejects.toMatchObject({status:503});});
it('keeps the active tenant after SalesInvoices.Read denial',async()=>{const {context,api,client}=setup(async()=>response({status:403,code:'PermissionDenied',permission:'SalesInvoices.Read'},403));const lost=vi.fn(()=>context.selectTenant(null));api.onTenantForbidden=lost;await expect(client.read()).rejects.toMatchObject({status:403});expect(lost).not.toHaveBeenCalled();expect(context.capture('tenant').tenantId).toBe('A');});
it('rejects late reference responses across tenant generations',async()=>{let release!:(r:Response)=>void;const {client,context}=setup(async()=>await new Promise<Response>(r=>release=r));const pending=client.read(),assertion=expect(pending).rejects.toBeInstanceOf(StaleContextError);context.selectTenant('B');context.selectTenant('A');release(response(bundle()));await assertion;});
