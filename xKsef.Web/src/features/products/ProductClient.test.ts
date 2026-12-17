import { describe,it,expect,vi } from 'vitest';
import { emptyProduct,productForm,readProduct,ProductClient } from './ProductClient';
import type { Product } from './ProductClient';
import { ApiClient } from '../../platform/api/ApiClient';
import { RequestContext } from '../../platform/session/RequestContext';
const sample=():Product=>({id:'11111111-1111-4111-8111-111111111111',data:{...emptyProduct().data,name:'Name',code:'INDEX'},prices:[{currency:'PLN',amount:'1.12345678',priceBasis:'Gross'}],isActive:false,version:'AAAAAAAAAAE='});
describe('product catalog transport and form',()=>{
 it('copies independently without index, identity or update version',()=>{const p=sample();const r=productForm(p,true);expect(r.productId).not.toBe(p.id);expect(r.data.code).toBeNull();expect(r.version).toBeUndefined();expect(r.copySourceId).toBe(p.id);r.prices[0].amount='2';r.data.name='Changed';expect(p.prices[0].amount).toBe('1.12345678');expect(p.data.name).toBe('Name')});
 it('edit retains identity, prices and concurrency version',()=>{const p=sample(),r=productForm(p);expect(r.productId).toBe(p.id);expect(r.version).toBe(p.version);expect(r.prices).toEqual(p.prices)});
 it('manual creation has no quantity, VAT method or source invoice',()=>{const r=emptyProduct();expect(r.prices).toEqual([]);expect(r).not.toHaveProperty('quantity');expect(r.data).not.toHaveProperty('vatMethod');expect(r).not.toHaveProperty('invoiceId')});
 it('reads exact price without Number conversion',()=>expect(readProduct(sample()).prices[0].amount).toBe('1.12345678'));
 it.each([null,{},[],{...sample(),isActive:'true'},{...sample(),id:'bad'},{...sample(),data:{...sample().data,kind:[]}}, {...sample(),data:{...sample().data,annex15:99}}, {...sample(),data:{...sample().data,exemptionMode:['None']}}, {...sample(),prices:[{currency:'PLN',amount:1,priceBasis:'Net'}]}, {...sample(),prices:[{currency:'PLN',amount:'1.123456789',priceBasis:'Net'}]}, {...sample(),prices:[...sample().prices,...sample().prices]}])('rejects invalid API payload %j',p=>expect(()=>readProduct(p)).toThrow());
 it.each(['Products.Read','Products.Write','Products.ChangeActiveStatus'])('permission %s does not remove tenant selection',async permission=>{const context=new RequestContext();context.selectTenant('tenant');const api=new ApiClient(context,vi.fn(async()=>new Response(JSON.stringify({permission}),{status:403,headers:{'Content-Type':'application/json'}})));const lost=vi.fn();api.onTenantForbidden=lost;await expect(new ProductClient(api).list(new URLSearchParams())).rejects.toMatchObject({status:403});expect(lost).not.toHaveBeenCalled();expect(context.tenantId).toBe('tenant')});
 it.each(['PolishLaw','EuDirective','OtherLegalBasis'])('preserves textual exemption kind %s',kind=>{const p={...sample(),data:{...sample().data,exemptionMode:'Explicit',exemption:{version:1,kind,text:'Basis'}}};expect(readProduct(p).data.exemption?.kind).toBe(kind)});
 it.each([0,[],{}])('rejects an invalid exemption kind %j',kind=>expect(()=>readProduct({...sample(),data:{...sample().data,exemptionMode:'Explicit',exemption:{version:1,kind,text:'Basis'}}})).toThrow());
});
