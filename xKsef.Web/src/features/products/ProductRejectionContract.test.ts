import {describe,it,expect,vi} from 'vitest';
import {ApiClient} from '../../platform/api/ApiClient';
import {RequestContext} from '../../platform/session/RequestContext';
import {ProductClient,emptyProduct} from './ProductClient';
const json=(body:unknown,status=200)=>new Response(JSON.stringify(body),{status,headers:{'Content-Type':'application/problem+json'}});
async function failure(status:number,body:unknown){const context=new RequestContext();context.selectTenant('A');const fetcher=vi.fn(async(path:RequestInfo|URL)=>path==='/api/browser-auth/csrf'?json({requestToken:'test',headerName:'X-CSRF-TOKEN'}):json(body,status));const result=new ProductClient(new ApiClient(context,fetcher)).save(emptyProduct(),true);await expect(result).rejects.toBeDefined();expect(fetcher).toHaveBeenCalledTimes(2);return result.catch(e=>e);}
describe('product rejection contract and execution phase',()=>{
 it.each([500,502,503])('keeps generic ProblemDetails HTTP %s unknown',async status=>{expect(await failure(status,{status,title:'An error occurred while processing your request.',traceId:'synthetic'})).toMatchObject({status,mutationOutcomeUnknown:true})});
 it.each([[400,'InvalidProduct'],[400,'InvalidPrice'],[409,'CodeAlreadyExists'],[409,'ProductVersionConflict'],[409,'OperationPayloadConflict']] as const)('recognizes domain rejection %s/%s',async(status,code)=>{expect(await failure(status,{status,title:'Nie można zapisać danych katalogu.',code})).toMatchObject({mutationOutcomeUnknown:false})});
 it('recognizes the specific reference catalog failure before product DML',async()=>{expect(await failure(503,{status:503,title:'Niedostępne dane referencyjne.',code:'ReferenceCatalogNotPublished'})).toMatchObject({mutationOutcomeUnknown:false})});
 it.each([{status:500,title:'Niedostępne dane referencyjne.',code:'ReferenceCatalogNotPublished'},{status:503,title:'Generic failure',code:'ReferenceCatalogNotPublished'},{status:503,title:'Niedostępne dane referencyjne.',code:'Unknown'}])('does not infer rollback from an incomplete or mismatched 503 contract: %j',async body=>{expect(await failure(503,body)).toMatchObject({mutationOutcomeUnknown:true})});
 it('keeps a Products.Write permission denial unknown because authorization also runs after COMMIT',async()=>{expect(await failure(403,{status:403,title:'Brak uprawnienia do katalogu.',permission:'Products.Write'})).toMatchObject({mutationOutcomeUnknown:true})});
 it('recognizes ApiController validation before the action',async()=>{expect(await failure(400,{status:400,title:'One or more validation errors occurred.',errors:{prices:['Invalid decimal.']}})).toMatchObject({mutationOutcomeUnknown:false})});
 it.each([400,409])('keeps an unrecognized HTTP %s body unknown',async status=>{expect(await failure(status,{code:'Rejected'})).toMatchObject({mutationOutcomeUnknown:true})});
 it('retains the existing confirmed CSRF rejection and never retries it',async()=>{expect(await failure(400,{status:400,title:'CSRF validation failed'})).toMatchObject({mutationOutcomeUnknown:false})});
});
