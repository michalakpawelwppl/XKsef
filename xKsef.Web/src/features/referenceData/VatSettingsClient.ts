import type { ApiClient } from '../../platform/api/ApiClient';
import type { ReferenceCatalog } from './ReferenceCatalogClient';
export interface ExemptionBasis { version?: number; kind: 'PolishLaw' | 'EuDirective' | 'OtherLegalBasis'; text: string }
export interface VatPreferences { enabledCodes?: string[] | null; order?: string[] | null; defaultCode?: string | null; exemptionMode?: 'Inherit' | 'None' | 'Explicit'; exemption?: ExemptionBasis | null; exemptionId?: string | null }
export interface VatSettings { catalog: ReferenceCatalog; company: VatPreferences | null; companyVersion: string | null; user: VatPreferences | null; userVersion: string | null; effectiveCodes: string[]; defaultCode: string | null; defaultOrigin: string; defaultExemption: ExemptionBasis | null; exemptionOrigin: string; canManageCompany: boolean }
export class VatSettingsClient {
  constructor(private readonly api: ApiClient) {}
  async read(signal?: AbortSignal) { return readVatSettings(await this.api.request<unknown>('/api/vat-settings', { scope: 'tenant', signal })); }
  async write(company: boolean, settings: VatPreferences | null, version: string | null, signal?: AbortSignal) { return readVatSettings(await this.api.request<unknown>(`/api/vat-settings/${company ? 'company' : 'user'}`, { scope: 'tenant', method: 'PUT', body: { settings, version }, signal })); }
}
import { ApiError } from '../../platform/api/ApiError';
import { validReferenceCatalog } from './ReferenceCatalogClient';
const object=(x:unknown):x is Record<string,unknown>=>!!x&&typeof x==='object'&&!Array.isArray(x);
export function validVatOrigin(x:unknown):boolean { return typeof x==='string'&&['System','Company','User','None'].includes(x); }
export function validExemption(x:unknown):boolean { return x===null || object(x)&& (x.version===undefined||x.version===1)&&typeof x.kind==='string'&&['PolishLaw','EuDirective','OtherLegalBasis'].includes(x.kind)&&typeof x.text==='string'&&x.text.trim().length>0&&x.text.length<=256; }
export function readVatSettings(value:unknown):VatSettings {
  const fail=()=>{throw new ApiError(502,'Nieprawidłowa odpowiedź ustawień VAT.');};
  if(!object(value)||!object(value.catalog))return fail();
  try {if(!validReferenceCatalog(value.catalog as unknown as ReferenceCatalog))return fail();}catch{return fail();}
  const catalog=value.catalog as unknown as ReferenceCatalog, codes=catalog.vatRates.map(v=>v.code);
  const list=(x:unknown)=>Array.isArray(x)&&x.every(c=>typeof c==='string'&&codes.includes(c))&&new Set(x).size===x.length;
  const nullableCode=(x:unknown)=>x===null||typeof x==='string'&&codes.includes(x);
  const preference=(p:unknown,company:boolean)=>p===null||object(p)&&
    Object.keys(p).every(k=>['enabledCodes','order','defaultCode','exemptionMode','exemption','exemptionId'].includes(k))&&
    (p.enabledCodes==null||company&&list(p.enabledCodes))&&(p.order==null||list(p.order))&&
    (p.defaultCode==null||nullableCode(p.defaultCode))&&(p.exemptionMode===undefined||typeof p.exemptionMode==='string'&&['Inherit','None','Explicit'].includes(p.exemptionMode))&&
    (p.exemption==null||validExemption(p.exemption))&&(p.exemptionId==null||typeof p.exemptionId==='string'&&p.exemptionId.trim().length>0&&p.exemptionId.length<=80&&p.exemptionMode==='Explicit'&&p.exemption!=null&&validExemption(p.exemption));
  const version=(x:unknown)=>x===null||typeof x==='string'&&/^[A-Za-z0-9+/]{11}=$/.test(x);
  if(!preference(value.company,true)||!preference(value.user,false)||!version(value.companyVersion)||!version(value.userVersion)||!list(value.effectiveCodes)||!nullableCode(value.defaultCode)||!validExemption(value.defaultExemption)||!validVatOrigin(value.defaultOrigin)||!validVatOrigin(value.exemptionOrigin)||value.exemptionOrigin==='None'||typeof value.canManageCompany!=='boolean'||value.defaultCode!==null&&!(value.effectiveCodes as string[]).includes(value.defaultCode as string))return fail();
  return value as unknown as VatSettings;
}
