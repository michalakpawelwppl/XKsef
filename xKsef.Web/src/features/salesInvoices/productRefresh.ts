import type { ApiClient } from '../../platform/api/ApiClient';
import { ApiError } from '../../platform/api/ApiError';
import { Exact } from './exact';
import { readSnapshot, pruneProductState, mergeRefreshSnapshot } from './productSelection';
import type { ResolvedItem } from './productSelection';
import type { ProductSourceSnapshot, SelectionContext } from './productSources';
import type { Draft, Line } from './types';

export const refreshGroups = [
  { key:'Name', label:'Nazwa', mask:['Name'], fields:['description'] },
  { key:'Identity', label:'Identyfikatory i klasyfikacje (8 pól)', mask:['Identity'], fields:['productCode','unit','gtin','pkwiu','cn','pkob','gtu','procedure'] },
  { key:'Vat', label:'VAT i podstawa zwolnienia', mask:['Vat','Exemption'], fields:['taxCode','taxTreatment','vatReference','taxSelectionOrigin','exemptionMode','exemptionBasis','exemptionReferenceId','exemptionReference'] },
  { key:'Annex15', label:'Załącznik 15', mask:['Annex15'], fields:['annex15'] },
  { key:'Price', label:'Cena i netto/brutto', mask:['Price'], fields:['unitPrice','priceBasis'] },
] as const;
export type RefreshGroup = typeof refreshGroups[number]['key'];
export interface ComparedSource { productId:string; status:'Active'|'Inactive'|'Unavailable'; productVersion:string|null; source:ProductSourceSnapshot|null; requiresTaxSelection:boolean }
export interface CompareRequest { invoiceId:string|null; invoiceVersion:string|null; currency:string; productIds:string[] }
export interface CompareResponse { context:SelectionContext; checkedAt:string; items:ComparedSource[] }
export interface Comparison { context:SelectionContext|null; checkedAt:string; items:Map<string,ComparedSource>; currency:string; noAccess?:boolean }
export const sourceConflictMessage = 'Źródło produktu lub jego konfiguracja zmieniły się. Zachowano bieżące dane faktury, instrukcje i kopie. Sprawdź dane ponownie. Zapis nie zawsze naprawi nieaktualne źródło. Pełny wybór produktu jest osobną świadomą akcją i nie naprawia zależnych zamrożonych kopii.';
const fail = ():never => { throw new ApiError(502,'Niekompletna lub nieprawidłowa odpowiedź porównania. Nie zmieniono faktury.'); };
const record = (v:unknown):v is Record<string,unknown> => !!v && typeof v === 'object' && !Array.isArray(v);
const guid = (v:unknown):v is string => typeof v === 'string' && /^[a-f0-9]{8}(?:-[a-f0-9]{4}){3}-[a-f0-9]{12}$/i.test(v) && !/^0{8}-0{4}-0{4}-0{4}-0{12}$/.test(v);
const version = (v:unknown) => { try { return typeof v === 'string' && atob(v).length === 8 && btoa(atob(v)) === v; } catch { return false; } };
export function commonSourceContext(c:SelectionContext) {
  return JSON.stringify([c.format,c.tenantId,c.actorId,c.invoiceId,c.invoiceVersion,c.currency,c.catalogSequence,c.catalogVersion,c.catalogIntegrity,c.companyVersion,c.userVersion]);
}
export function readCompareResponse(value:unknown, request:CompareRequest, tenant:string|null):CompareResponse {
  if (!record(value) || !record(value.context) || !Array.isArray(value.items) || value.items.length !== request.productIds.length || typeof value.checkedAt !== 'string' || !Number.isFinite(Date.parse(value.checkedAt))) return fail();
  const c = value.context as unknown as SelectionContext;
  if (!guid(c.id) || c.format !== 1 || c.tenantId !== tenant || !guid(c.tenantId) || typeof c.actorId !== 'string' || !c.actorId || c.invoiceId !== request.invoiceId || c.invoiceVersion !== request.invoiceVersion || c.currency !== request.currency
    || !Number.isSafeInteger(c.catalogSequence) || c.catalogSequence < 0 || typeof c.catalogVersion !== 'string' || typeof c.catalogIntegrity !== 'string' || ![c.companyVersion,c.userVersion].every(v => v === null || version(v))) return fail();
  const expected = new Set(request.productIds), seen = new Set<string>();
  for (const raw of value.items) {
    if (!record(raw) || typeof raw.productId !== 'string' || !expected.has(raw.productId) || seen.has(raw.productId) || typeof raw.requiresTaxSelection !== 'boolean') return fail();
    if (raw.status === 'Unavailable') { if (raw.productVersion !== null || raw.source !== null || raw.requiresTaxSelection) return fail(); }
    else {
      if (!['Active','Inactive'].includes(String(raw.status)) || !version(raw.productVersion)) return fail();
      const source = readSnapshot(raw.source,raw.productId);
      if (source.price.value.currency !== c.currency || Object.values(source).filter(record).some(g => 'sourceVersion' in g && g.sourceVersion !== raw.productVersion)) return fail();
      if (raw.requiresTaxSelection !== (source.vat.value.taxCode === null)) return fail();
    }
    seen.add(raw.productId);
  }
  return value as unknown as CompareResponse;
}
export class ProductComparisonClient {
  constructor(private readonly api:ApiClient) {}
  async compare(request:CompareRequest, signal:AbortSignal) {
    return readCompareResponse(await this.api.request('/api/sales-invoices/product-sources/compare',{scope:'tenant',method:'POST',body:request,signal}),request,this.api.context.tenantId);
  }
}
export async function compareAll(client:Pick<ProductComparisonClient,'compare'>, request:CompareRequest, signal:AbortSignal, check:()=>void, progress:(done:number,total:number)=>void):Promise<Comparison> {
  const ids = [...new Set(request.productIds)], items = new Map<string,ComparedSource>(); let context:SelectionContext|null = null, checkedAt = new Date().toISOString();
  for (let offset=0;offset<ids.length;offset+=200) {
    check(); const response = await client.compare({...request,productIds:ids.slice(offset,offset+200)},signal); check();
    if (context && commonSourceContext(context) !== commonSourceContext(response.context)) throw new ApiError(409,'Porcje porównania pochodzą z różnych publikacji lub preferencji. Wynik wymaga ponownego sprawdzenia; zachowano fakturę i wybory.');
    context = response.context; checkedAt = response.checkedAt;
    for (const item of response.items) items.set(item.productId,item);
    progress(Math.min(offset+200,ids.length),ids.length); await new Promise<void>(resolve => setTimeout(resolve,0));
  }
  check(); return { context,checkedAt,items,currency:request.currency };
}

const normalize = (v:unknown):unknown => {
  if (Array.isArray(v)) return v.map(normalize);
  if (record(v)) return Object.fromEntries(Object.keys(v).sort().map(k=>[k,normalize(v[k])]));
  return v ?? null;
};
export const sameSourceValue = (a:unknown,b:unknown) => JSON.stringify(normalize(a)) === JSON.stringify(normalize(b));
function numericEqual(a:unknown,b:unknown) { try { return a === null || b === null ? a === b : typeof a === 'string' && typeof b === 'string' && Exact.parse(a).n * Exact.parse(b).d === Exact.parse(b).n * Exact.parse(a).d; } catch { return false; } }
export interface DifferenceField { label:string; baseline:unknown; local:unknown; catalog:unknown; localChanged:boolean; catalogChanged:boolean; overwritten:boolean }
const labels:Record<string,string> = {description:'Nazwa',productCode:'Indeks',unit:'Jednostka',gtin:'GTIN',pkwiu:'PKWiU',cn:'CN',pkob:'PKOB',gtu:'GTU',procedure:'Procedura',taxCode:'VAT',taxTreatment:'Kwalifikacja VAT',vatReference:'Pochodzenie VAT',taxSelectionOrigin:'Sposób wyboru VAT',exemptionMode:'Tryb podstawy',exemptionBasis:'Rodzaj i treść podstawy',exemptionReferenceId:'ID podstawy',exemptionReference:'Pochodzenie podstawy',annex15:'Załącznik 15',unitPrice:'Cena',priceBasis:'Netto / brutto'};
function sourceFields(source:ProductSourceSnapshot):Record<string,unknown> {
  const i=source.identity.value,v=source.vat.value,e=source.exemption.value,p=source.price.value;
  return {description:source.name.value,productCode:i.code,unit:i.unit,gtin:i.gtin,pkwiu:i.pkwiu,cn:i.cn,pkob:i.pkob,gtu:i.gtu,procedure:i.procedure,taxCode:v.taxCode,taxTreatment:v.taxTreatment,vatReference:v.reference,taxSelectionOrigin:'Explicit',exemptionMode:e.mode,exemptionBasis:e.basis,exemptionReferenceId:e.referenceId,exemptionReference:e.reference,annex15:['Unknown','No','Yes'][source.annex15.value],unitPrice:p.amount,priceBasis:p.priceBasis};
}
export function groupDifferences(line:Line, source:ProductSourceSnapshot, group:RefreshGroup, currency:string, raw:Record<string,string>={}, invalid:Record<string,string>={}):DifferenceField[] {
  const baseline=line.productSourceSnapshot ? sourceFields(line.productSourceSnapshot) : {}, catalog=sourceFields(source);
  return refreshGroups.find(g=>g.key===group)!.fields.filter(field=>field in labels).map(field=>{
    let b:unknown=baseline[field]??null,l:unknown=line[field]??null,k:unknown=catalog[field]??null;
    if (field==='annex15') l=record(l)?l.value:'Unknown';
    const key=line.id+'.'+field, malformed=!!invalid[key]; if (malformed) l=raw[key]??'Nieprawidłowa wartość';
    const equal=field==='unitPrice'?numericEqual:sameSourceValue;
    // A missing catalog entry does not propose a new price basis.
    if(field==='priceBasis'){if(!source.price.value.hasEntry)k=l;if(line.productSourceSnapshot&&!line.productSourceSnapshot.price.value.hasEntry)b=l;}
    const differentCurrency=group==='Price'&&line.productSourceSnapshot?.price.value.currency!==currency;
    return {label:labels[field],baseline:b,local:l,catalog:k,localChanged:malformed||!equal(b,l)||!!differentCurrency,catalogChanged:!equal(b,k)||!!differentCurrency,overwritten:malformed||!equal(l,k)};
  });
}
export function sourceStatus(line:Line, comparison:Comparison|null, raw:Record<string,string>={}, invalid:Record<string,string>={}):string {
  if(!comparison)return 'Nie sprawdzono';
  if(comparison.noAccess)return 'Brak Products.Read';
  const item=comparison.items.get(line.sourceProductId??'');
  if(!item||item.status==='Unavailable')return 'Produkt niedostępny';
  if(item.status==='Inactive')return 'Produkt nieaktywny';
  const fields=refreshGroups.flatMap(g=>groupDifferences(line,item.source!,g.key,comparison.currency,raw,invalid));
  const catalog=fields.some(f=>f.catalogChanged),local=fields.some(f=>f.localChanged);
  return catalog&&local?'Zmiany katalogu i pozycji':catalog?'Zmiany katalogu':local?'Pozycja różni się od źródła':'Brak zmian danych';
}
export function currencyStatus(line:Line, comparison:Comparison):string {
  if(!line.sourceProductId)return 'Pozycja ręczna — cena do uzupełnienia';
  if(comparison.noAccess)return 'Brak Products.Read — cena do uzupełnienia';
  const item=comparison.items.get(line.sourceProductId);
  if(!item)throw new ApiError(502,'Niekompletny wynik cen. Sprawdź ponownie; zachowano fakturę.');
  if(item.status==='Inactive')return 'Produkt nieaktywny — cena do uzupełnienia';
  if(item.status==='Unavailable')return 'Produkt niedostępny — cena do uzupełnienia';
  const price=item.source!.price.value;
  return price.hasEntry?`${Exact.parse(price.amount!).decimal().replace('.',',')} ${price.currency} ${price.priceBasis==='Net'?'netto':'brutto'}`:'Aktywny produkt bez ceny w nowej walucie';
}
export function applyRefresh(draft:Draft, items:ResolvedItem[], contexts:SelectionContext[]):Draft {
  const changes=new Map(items.map(item=>[item.proposal.id,item]));
  if(changes.size!==items.length||items.some(item=>item.requiresTaxSelection||item.selection.kind!=='Refresh'))throw new ApiError(409,'Nie rozstrzygnięto odświeżania. Zachowano fakturę.');
  const allowed=['Name','Identity','Vat','Exemption','Annex15','Price'];
  if(items.some(({selection:s})=>!s.groups.length||new Set(s.groups).size!==s.groups.length||s.groups.some(g=>!allowed.includes(g))||s.groups.includes('Vat')!==s.groups.includes('Exemption')))throw new ApiError(409,'Nieprawidłowa atomowa grupa odświeżania.');
  const lines=draft.lines.map(line=>{
    const item=changes.get(line.id);if(!item)return line;changes.delete(line.id);
    if(line.sourceProductId!==item.selection.productId||!item.proposal.productSourceSnapshot)throw new ApiError(409,'Zmieniło się powiązanie pozycji.');
    const fields=refreshGroups.filter(g=>g.mask.some(m=>item.selection.groups.includes(m))).flatMap(g=>[...g.fields]);
    const values=Object.fromEntries(fields.map(field=>[field,item.proposal[field]??null]));
    const snapshot=mergeRefreshSnapshot(line.productSourceSnapshot,item.proposal.productSourceSnapshot,item.selection.groups,item.selection.productId);
    return {...line,...values,productSourceSnapshot:snapshot,sourceSelection:[...line.sourceSelection??[],structuredClone(item.selection)]};
  });
  if(changes.size)throw new ApiError(409,'Pozycja nie jest już dostępna.');
  const merged=new Map([...(draft.productSelectionContexts??[]),...contexts].map(c=>[c.id,c]));
  const next=pruneProductState({...draft,lines,productSelectionContexts:[...merged.values()]});
  if(lines.length>10000||lines.some(l=>(l.sourceSelection?.length??0)>32)||(next.productSelectionContexts?.length??0)>2000||(next.productCopySources?.length??0)>10000)throw new ApiError(409,'Osiągnięto limit kroków (32), kontekstów (2000), receptur lub pozycji (10000). Zachowano fakturę i wybory.');
  return next;
}
export function applyCurrency(draft:Draft, currency:string, comparison:Comparison, items:ResolvedItem[], contexts:SelectionContext[]):Draft {
  if(currency===draft.currency||comparison.currency!==currency)throw new ApiError(409,'Nieaktualny plan zmiany waluty.');
  const expected=draft.lines.filter(line=>{currencyStatus(line,comparison);const item=comparison.items.get(line.sourceProductId??'');return !comparison.noAccess&&item?.status==='Active'&&item.source?.price.value.hasEntry;}).map(l=>l.id);
  if(items.length!==expected.length||items.some(item=>!expected.includes(item.proposal.id)||item.selection.groups.length!==1||item.selection.groups[0]!=='Price'))throw new ApiError(409,'Niekompletny plan zmiany cen. Nie zmieniono waluty.');
  const refreshed=applyRefresh(draft,items,contexts), accepted=new Set(expected);
  return {...refreshed,currency,exchangeRates:[],lines:refreshed.lines.map(line=>({...line,unitPrice:accepted.has(line.id)?line.unitPrice:null,discount:line.discount&&line.discount.kind!=='Percent'?{...line.discount,value:null}:line.discount}))};
}
