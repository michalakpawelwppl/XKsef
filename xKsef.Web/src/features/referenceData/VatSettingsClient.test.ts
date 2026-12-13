import { it, expect } from 'vitest';
import type { ApiClient } from '../../platform/api/ApiClient';
import { VatSettingsClient } from './VatSettingsClient';
import { catalogFixture } from '../../../tests/fixtures/referenceCatalog';
const good=()=>({catalog:catalogFixture(),company:null,user:null,companyVersion:null,userVersion:null,effectiveCodes:['23'],defaultCode:'23',defaultOrigin:'System',defaultExemption:null,exemptionOrigin:'System',canManageCompany:true});
for(const method of ['GET','PUT'])for(const [name,value] of Object.entries({null:null,empty:{},catalogNull:{...good(),catalog:null},nested:{...good(),user:{order:['unknown']}},list:{...good(),effectiveCodes:['23','23']},version:{...good(),userVersion:'bad'},basis:{...good(),defaultExemption:{kind:'Invalid',text:'x'}},rate:{...good(),catalog:{...catalogFixture(),vatRates:[null]}}}))it(`${method} rejects malformed VAT settings: ${name}`,async()=>{
const client=new VatSettingsClient({request:async()=>value} as unknown as ApiClient);await expect(method==='GET'?client.read():client.write(false,null,null)).rejects.toThrow();
});
for(const method of ['GET','PUT'])it(`${method} validates a complete response`,async()=>{const value=good();const client=new VatSettingsClient({request:async()=>value} as unknown as ApiClient);expect(await(method==='GET'?client.read():client.write(false,null,null))).toEqual(value);});
import { SalesApiClient } from '../salesInvoices/SalesApiClient';
for(const catalog of [null,{}, { ...catalogFixture(),vatRates:[null]}])it(`form-options rejects malformed catalog ${JSON.stringify(catalog).slice(0,20)}`,async()=>{const value={seller:{name:'S'},series:[],currencies:['PLN'],taxCodes:['23'],allowedActions:[],defaultTaxCode:'23',defaultExemption:null,referenceCatalog:catalog};const client=new SalesApiClient({request:async()=>value} as unknown as ApiClient);await expect(client.options()).rejects.toThrow();});
it('form-options accepts validated catalog fields',async()=>{const value={seller:{name:'S'},series:[],currencies:['PLN'],taxCodes:['23'],allowedActions:[],defaultTaxCode:'23',defaultExemption:null,referenceCatalog:catalogFixture()};const client=new SalesApiClient({request:async()=>value} as unknown as ApiClient);expect(await client.options()).toEqual(value);});
