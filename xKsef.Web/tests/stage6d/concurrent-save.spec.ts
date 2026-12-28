import { test,expect } from '@playwright/test';
import { randomUUID } from 'node:crypto';
import { account,tenant,request,createProduct,sql } from '../stage6c/realFixture';
import { emptyLine,newDraft } from '../../src/features/salesInvoices/formState';
import { writeDraft } from '../../src/features/salesInvoices/productSources';

// The two large responses are inspected directly instead of duplicating them in an inspector trace.
test.use({trace:'off'});

test('E8 independent concurrent 10000-line saves preserve both aggregates and idempotent replays',async({browser,page},info)=>{
  test.setTimeout(300000);
  const login=await browser.newContext({ignoreHTTPSErrors:true});
  const cookies=await account(login);await login.close();await page.context().addCookies(cookies);
  const company=await tenant(page),seed=await createProduct(page,company,'E8 concurrent 00000');
  expect(sql(`DECLARE @tenant uniqueidentifier='${company}',@seed uniqueidentifier='${seed.id}';
    WITH digits(n) AS(SELECT n FROM(VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) d(n)),
    nums(n) AS(SELECT a.n+10*b.n+100*c.n+1000*d.n FROM digits a CROSS JOIN digits b CROSS JOIN digits c CROSS JOIN digits d)
    INSERT Products(Id,TenantId,Name,Kind,Code,Gtin,IsActive,Data,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt,CreationHashVersion,CreationPayloadHash,CreationSource)
    SELECT NEWID(),@tenant,'E8 concurrent '+RIGHT('00000'+CONVERT(varchar(5),n.n),5),p.Kind,NULL,NULL,1,
      JSON_MODIFY(JSON_MODIFY(p.Data,'$.Name','E8 concurrent '+RIGHT('00000'+CONVERT(varchar(5),n.n),5)),'$.Code',NULL),
      p.CreatedBy,p.UpdatedBy,p.CreatedAt,p.UpdatedAt,p.CreationHashVersion,p.CreationPayloadHash,NULL
    FROM nums n CROSS JOIN Products p WHERE p.Id=@seed AND p.TenantId=@tenant AND n.n BETWEEN 1 AND 9999;
    INSERT ProductPrices(TenantId,ProductId,Currency,Amount,PriceBasis,CurrencyReference)
    SELECT @tenant,p.Id,s.Currency,s.Amount,s.PriceBasis,s.CurrencyReference FROM Products p CROSS JOIN ProductPrices s
    WHERE p.TenantId=@tenant AND p.Id<>@seed AND s.TenantId=@tenant AND s.ProductId=@seed;
    SELECT COUNT(*) Products FROM Products WHERE TenantId=@tenant FOR JSON PATH;`)).toEqual([{Products:10000}]);
  const products=sql<{Id:string;Version:string}>(`SELECT Id,(SELECT RowVersion AS [text()] FOR XML PATH(''),BINARY BASE64) Version FROM Products WHERE TenantId='${company}' ORDER BY Name,Id FOR JSON PATH;`);
  const options=await request(page,'/api/sales-invoices/form-options','GET',undefined,company);expect(options.status).toBe(200);
  const bodies=[];
  for(let job=0;job<2;job++){
    const draft=newDraft(options.data,'2026-12-27');draft.lines=[];draft.productSelectionContexts=[];
    for(let offset=0;offset<products.length;offset+=200){
      const items=products.slice(offset,offset+200).map(p=>({lineId:randomUUID(),productId:p.Id,productVersion:p.Version,kind:'Select',groups:[],line:{...emptyLine(),quantity:'1'}}));
      for(const item of items)item.line.id=item.lineId;
      const resolved=await request(page,'/api/sales-invoices/product-selections/resolve','POST',{invoiceId:null,invoiceVersion:null,currency:'PLN',items},company);
      expect(resolved.status).toBe(200);draft.productSelectionContexts.push(resolved.data.context);
      draft.lines.push(...resolved.data.items.map((r:any)=>({...r.proposal,sourceSelection:[r.selection]})));
    }
    expect(draft.lines).toHaveLength(10000);
    const body={invoiceId:randomUUID(),operationId:randomUUID(),data:writeDraft(draft)};
    expect(Buffer.byteLength(JSON.stringify(body))).toBeLessThanOrEqual(8000000);bodies.push(body);
  }
  const results=await page.evaluate(async({company,bodies})=>{
    const csrf=await(await fetch('/api/browser-auth/csrf')).json();
    return Promise.all(bodies.map(async body=>{
      const started=performance.now();
      const response=await fetch('/api/sales-invoices',{method:'POST',headers:{'Content-Type':'application/json','X-Tenant-Id':company,'X-CSRF-TOKEN':csrf.requestToken},body:JSON.stringify(body)});
      const data=await response.json();
      return {id:body.invoiceId,status:response.status,elapsedMs:performance.now()-started,lines:data.current?.draft?.lines?.length,version:data.current?.version,error:response.ok?null:data};
    }));
  },{company,bodies});
  await info.attach('Initial concurrent saves',{body:JSON.stringify(results),contentType:'application/json'});
  expect(results.map(r=>r.status)).toEqual([201,201]);
  for(let i=0;i<results.length;i++){
    expect(results[i].lines).toBe(10000);
    const replay=await request(page,'/api/sales-invoices','POST',bodies[i],company);
    expect(replay.status).toBe(200);expect(replay.data.replayed).toBe(true);
    expect(replay.data.current.id).toBe(bodies[i].invoiceId);expect(replay.data.current.version).toBe(results[i].version);
    expect(replay.data.current.draft.lines).toHaveLength(10000);
    const rows=sql(`SELECT COUNT(*) Lines,COUNT(DISTINCT SourceProductId) Products,
      SUM(CASE WHEN UnitPrice=10 AND Quantity=1 AND JSON_VALUE(ProductSourceSnapshot,'$.Price.Value.Currency')='PLN' THEN 1 ELSE 0 END) Correct
      FROM SalesInvoiceLines WHERE TenantId='${company}' AND SalesInvoiceId='${bodies[i].invoiceId}' FOR JSON PATH;`);
    expect(rows).toEqual([{Lines:10000,Products:10000,Correct:10000}]);
  }
  expect(sql(`SELECT COUNT(*) Count FROM sys.dm_tran_locks WHERE resource_database_id=DB_ID() AND resource_type='APPLICATION' AND resource_description LIKE '%xKsef:product:%' FOR JSON PATH;`)).toEqual([{Count:0}]);
});
