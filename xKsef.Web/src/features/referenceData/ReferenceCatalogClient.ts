import type { ApiClient } from '../../platform/api/ApiClient';
import { ApiError } from '../../platform/api/ApiError';
export type ReferenceBoundaryKind = 'Unknown' | 'Known' | 'Open' | 'NotUniversal';
interface Period { from: string | null; until: string | null; fromKind: ReferenceBoundaryKind; untilKind: ReferenceBoundaryKind }
interface Source { id: string; url: string; edition: string; verifiedOn: string; sha256: string }
interface Vat { id: string; code: string; value: string; numericRateValue: string | null; treatment: string; description: string; sourceId: string }
interface Exemption { id: string; kind: string; text: string; description: string; sourceId: string }
interface Currency { code: string; name: string; symbol: string | null; minorUnits: number | null; isActive: boolean; period: Period; withdrawalPeriod: string | null; sourceId: string; fa3Allowed: boolean; salesV4Supported: boolean }
export interface ReferenceCatalog { sequence: number; version: string; verifiedThrough: string; sources: Source[]; vatRates: Vat[]; exemptions: Exemption[]; currencies: Currency[] }
const codes: Record<string, [string,string]> = Object.fromEntries([...['23','22','8','7','5','4','3'].map(c=>[c,[c,'DomesticTaxable']]),...Object.entries({'0 KR':'DomesticZero','0 WDT':'IntraCommunitySupplyZero','0 EX':'ExportZero',zw:'Exempt','np I':'OutsidePolandOther','np II':'OutsidePolandArticle100Services',oo:'DomesticReverseCharge'}).map(([c,k])=>[c,['0',k]])]);
const text=(x:unknown,max:number):x is string=>typeof x==='string' && x.trim().length>0 && x.length<=max && !/[\x00-\x08\x0B\x0C\x0E-\x1F]/.test(x);
const date=(x:unknown):x is string=>typeof x==='string' && /^[0-9]{4}-[0-9]{2}-[0-9]{2}$/.test(x) && !x.startsWith('0000') && Number.isFinite(Date.parse(x)) && new Date(x).toISOString().slice(0,10)===x;
const unique=(xs:string[])=>new Set(xs).size===xs.length;
const list=(x:unknown):x is Record<string,unknown>[]=>Array.isArray(x)&&x.length>0&&x.length<=1000&&x.every(v=>v!==null&&typeof v==='object'&&!Array.isArray(v));
function period(p:Period):boolean {
  const kinds=['Known','Unknown','Open','NotUniversal'];
  return !!p && kinds.includes(p.fromKind)&&kinds.includes(p.untilKind)
    && (p.from===null?p.fromKind!=='Known':date(p.from)&&(p.fromKind==='Known'||p.fromKind==='Unknown'))
    && (p.until===null?p.untilKind!=='Known':date(p.until)&&(p.untilKind==='Known'||p.untilKind==='Unknown'))
    && (p.from===null||p.until===null||p.from<p.until);
}
export function validReferenceCatalog(p:ReferenceCatalog):boolean {
  if(!p||!Number.isSafeInteger(p.sequence)||p.sequence<1||!text(p.version,64)||!date(p.verifiedThrough)
    ||Object.keys(p).some(k=>!['sequence','version','verifiedThrough','sources','vatRates','exemptions','currencies'].includes(k))
    ||!list(p.sources)||!list(p.vatRates)||!list(p.exemptions)||!list(p.currencies)) return false;
  if(!p.sources.every(s=>text(s.id,80)&&text(s.edition,256)&&date(s.verifiedOn)&&s.verifiedOn<=p.verifiedThrough&&typeof s.sha256==='string'&&/^[A-Fa-f0-9]{64}$/.test(s.sha256)&&typeof s.url==='string'&&(()=>{try{return new URL(s.url).protocol==='https:';}catch{return false;}})())||!unique(p.sources.map(s=>s.id)))return false;
  const sources=new Set(p.sources.map(s=>s.id));
  if(p.vatRates.length!==14||!unique(p.vatRates.map(v=>v.id))||!unique(p.vatRates.map(v=>v.code))||!p.vatRates.every(v=>{
    if(typeof v.code!=='string'||!Object.hasOwn(codes,v.code))return false;
    const expected=codes[v.code];return text(v.id,80)&&text(v.description,512)&&sources.has(v.sourceId)&&v.value===expected[0]&&v.treatment===expected[1]
      &&v.numericRateValue===(['zw','np I','np II','oo'].includes(v.code)?null:expected[0]);
  })) return false;
  if(!unique(p.exemptions.map(e=>e.id))||!p.exemptions.every(e=>text(e.id,80)&&['PolishLaw','EuDirective','OtherLegalBasis'].includes(e.kind)&&text(e.text,256)&&text(e.description,512)&&sources.has(e.sourceId)))return false;
  return unique(p.currencies.map(c=>c.code))&&p.currencies.some(c=>c.code==='PLN'&&c.isActive&&c.minorUnits===2)&&p.currencies.every(c=>
    text(c.code,3)&&/^[A-Z]{3}$/.test(c.code)&&text(c.name,256)&&(c.symbol===null||text(c.symbol,16))&&typeof c.isActive==='boolean'&&typeof c.fa3Allowed==='boolean'&&typeof c.salesV4Supported==='boolean'
    &&(c.minorUnits===null||Number.isInteger(c.minorUnits)&&c.minorUnits>=0&&c.minorUnits<=4)&&period(c.period)&&(c.withdrawalPeriod===null||text(c.withdrawalPeriod,40))&&sources.has(c.sourceId));
}
// Technical transport only. No invoice-date filtering or tax decision evaluation.
export class ReferenceCatalogClient {
  constructor(private readonly api:ApiClient){}
  async read(signal?:AbortSignal):Promise<ReferenceCatalog>{
    const data=await this.api.request<ReferenceCatalog>('/api/reference-data',{scope:'tenant',signal});
    if(!validReferenceCatalog(data))throw new ApiError(502,'Nieprawidłowy katalog danych referencyjnych.');
    return data;
  }
}
