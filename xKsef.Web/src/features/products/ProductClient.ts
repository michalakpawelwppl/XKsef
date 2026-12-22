import type { ApiClient } from '../../platform/api/ApiClient';
import { ApiError } from '../../platform/api/ApiError';
import { validReferenceCatalog } from '../referenceData/ReferenceCatalogClient';
import { validExemption } from '../referenceData/VatSettingsClient';
import type { ExemptionBasis } from '../referenceData/VatSettingsClient';
import type { ReferenceCatalog } from '../referenceData/ReferenceCatalogClient';
export interface ProductData { name:string; kind:'Product'|'Service'; code:string|null; unit:string|null; description:string|null; gtin:string|null; pkwiu:string|null; cn:string|null; pkob:string|null; gtu:string|null; procedure:number|null; annex15:number; defaultTaxCode:string|null; exemptionMode:'Inherit'|'None'|'Explicit'; exemptionId:string|null; exemption:ExemptionBasis|null }
export interface Price { currency:string; amount:string; priceBasis:'Net'|'Gross' }
export interface Product { id:string; data:ProductData; prices:Price[]; isActive:boolean; version:string }
export interface ProductCreateSource { kind:'LocalLine'|'SavedInvoiceLine'; lineId:string; invoiceId?:string; invoiceVersion?:string }
export interface ProductWrite { productId:string; data:ProductData; prices:Price[]; version?:string; copySourceId?:string; copySourceVersion?:string; createSource?:ProductCreateSource }
export interface ProductResult { current:Product; replayed:boolean; creationIdentity:string|null }
export interface Page { items:Product[]; total:number; page:number; pageSize:number; canWrite:boolean; canChangeActiveStatus:boolean }
const guid=/^[a-f0-9]{8}(?:-[a-f0-9]{4}){3}-[a-f0-9]{12}$/i;
// ProductsController maps these domain errors before a successful repository COMMIT.
// A permission failure is deliberately absent: ProductService also authorizes after COMMIT.
const invalidProductCodes = new Set(['InvalidProduct','InvalidPrice','DuplicateCurrency','InvalidVatCode','InvalidExemptionReference','UnsupportedCurrencySelection','InvalidVersion','TextTooLong','InvalidEnum','InvalidExemption']);
const productConflictCodes = new Set(['OperationPayloadConflict','ProductVersionConflict','CodeAlreadyExists','ProductIdentifierConflict']);
function confirmsProductRejection(status:number,body:unknown):boolean {
 if(!body||typeof body!=='object')return false;
 const p=body as Record<string,unknown>;
 if(p.status!==status)return false;
 if(p.title==='Nie można zapisać danych katalogu.'&&typeof p.code==='string')return status===400&&invalidProductCodes.has(p.code)||status===409&&productConflictCodes.has(p.code);
 // The catalog is read before product DML; this specific 503 is a confirmed pre-write failure.
 if(status===503&&p.title==='Niedostępne dane referencyjne.'&&p.code==='ReferenceCatalogNotPublished')return true;
 // ApiController validation runs before invoking the action.
 return status===400&&p.title==='One or more validation errors occurred.'&&!!p.errors&&typeof p.errors==='object'&&!Array.isArray(p.errors)&&Object.values(p.errors).every(x=>Array.isArray(x)&&x.every(v=>typeof v==='string'));
}
export const emptyProduct=():ProductWrite=>({productId:crypto.randomUUID(),data:{name:'',kind:'Product',code:null,unit:null,description:null,gtin:null,pkwiu:null,cn:null,pkob:null,gtu:null,procedure:null,annex15:0,defaultTaxCode:null,exemptionMode:'Inherit',exemptionId:null,exemption:null},prices:[]});
export function productForm(p:Product,copy=false):ProductWrite { return {productId:copy?crypto.randomUUID():p.id,data:{...structuredClone(p.data),...(copy?{code:null}:{})},prices:structuredClone(p.prices),...(copy?{copySourceId:p.id,copySourceVersion:p.version}:{version:p.version})}; }
export function readProduct(x:unknown):Product {
 const p=x as Product; const d=p?.data;
 if(!p||!guid.test(p.id)||typeof p.isActive!=='boolean'||typeof p.version!=='string'||!d||typeof d.name!=='string'||!['Product','Service'].includes(d.kind)||!['Inherit','None','Explicit'].includes(d.exemptionMode)||!Number.isInteger(d.annex15)||d.annex15<0||d.annex15>2||!Array.isArray(p.prices)||p.prices.length>1000)throw new ApiError(502,'Nieprawidłowy produkt.');
 for(const field of ['code','unit','description','gtin','pkwiu','cn','pkob','gtu','defaultTaxCode','exemptionId'] as const)if(d[field]!==null&&typeof d[field]!=='string')throw new ApiError(502,'Nieprawidłowe pole produktu.');
 if(d.procedure!==null&&(!Number.isInteger(d.procedure)||d.procedure<0||d.procedure>7))throw new ApiError(502,'Nieprawidłowa procedura.');
 if(!validExemption(d.exemption))throw new ApiError(502,'Nieprawidłowa podstawa.');
 if(p.prices.some(v=>!v||typeof v.currency!=='string'||!(/^[A-Z]{3}$/).test(v.currency)||typeof v.amount!=='string'||!(/^[0-9]{1,14}(?:\.[0-9]{1,8})?$/).test(v.amount)||!['Net','Gross'].includes(v.priceBasis))||new Set(p.prices.map(v=>v.currency)).size!==p.prices.length)throw new ApiError(502,'Nieprawidłowe ceny.');
 return p;
}
export class ProductClient {
 constructor(private readonly api:ApiClient){}
 private mutationResponse<T>(read:()=>T):T { try{return read()}catch(error){if(error instanceof ApiError)throw new ApiError(error.status,error.message,error.validation,error.retryAfterSeconds,error.details,true);throw error} }
 async list(query:URLSearchParams,signal?:AbortSignal):Promise<Page>{const p=await this.api.request<Page>('/api/products?'+query,{scope:'tenant',signal});if(!p||!Array.isArray(p.items)||!Number.isSafeInteger(p.total)||p.total<0||!Number.isSafeInteger(p.page)||p.page<1||!Number.isInteger(p.pageSize)||p.pageSize<1||p.pageSize>100||p.items.length>p.pageSize||typeof p.canWrite!=='boolean'||typeof p.canChangeActiveStatus!=='boolean')throw new ApiError(502,'Nieprawidłowa lista produktów.');return {...p,items:p.items.map(readProduct)};}
 async options(signal?:AbortSignal):Promise<ReferenceCatalog>{const p=await this.api.request<ReferenceCatalog>('/api/products/form-options',{scope:'tenant',signal});if(!validReferenceCatalog(p))throw new ApiError(502,'Nieprawidłowy katalog.');return p;}
 async get(id:string,signal?:AbortSignal){return readProduct(await this.api.request('/api/products/'+encodeURIComponent(id),{scope:'tenant',signal}));}
 async saveResult(r:ProductWrite,create:boolean,signal?:AbortSignal):Promise<ProductResult>{const p=await this.api.request<{current:unknown;replayed:boolean;creationIdentity?:unknown}>('/api/products'+(create?'':'/'+encodeURIComponent(r.productId)),{scope:'tenant',method:create?'POST':'PUT',body:r,signal,confirmsMutationRejection:confirmsProductRejection});return this.mutationResponse(()=>{if(typeof p?.replayed!=='boolean'||p.creationIdentity!=null&&typeof p.creationIdentity!=='string'||r.createSource&&(!p.creationIdentity||typeof p.creationIdentity!=='string'))throw new ApiError(502,'Nieprawidłowy zapis produktu lub brak tożsamości tworzenia.');const current=readProduct(p.current);if(current.id!==r.productId)throw new ApiError(502,'Nieprawidłowa tożsamość zapisanego produktu.');return {current,replayed:p.replayed,creationIdentity:p.creationIdentity as string|null??null}});}
 async save(r:ProductWrite,create:boolean,signal?:AbortSignal){return (await this.saveResult(r,create,signal)).current;}
 async active(p:Product,signal?:AbortSignal){const result=await this.api.request('/api/products/'+encodeURIComponent(p.id)+'/active-status',{scope:'tenant',method:'PUT',body:{isActive:!p.isActive,version:p.version},signal});return this.mutationResponse(()=>readProduct(result));}
}
