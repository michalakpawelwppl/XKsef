// Standalone M03 utility measurement, outside runner counts. No database or HTTP mutations.
import assert from 'node:assert/strict';
import { registerHooks } from 'node:module';
import { existsSync,readFileSync,writeFileSync,mkdirSync } from 'node:fs';
import { fileURLToPath,pathToFileURL } from 'node:url';
import { resolve,dirname,join } from 'node:path';
import ts from 'typescript';

const root=resolve(dirname(fileURLToPath(import.meta.url)),'../..');
registerHooks({
  resolve(specifier,context,next){
    if(specifier.startsWith('.')&&context.parentURL){const candidate=new URL(specifier+'.ts',context.parentURL);if(existsSync(candidate))return next(candidate.href,context);}
    return next(specifier,context);
  },
  load(url,context,next){
    if(url.endsWith('.ts'))return {format:'module',source:ts.transpileModule(readFileSync(fileURLToPath(url),'utf8'),{compilerOptions:{target:ts.ScriptTarget.ES2022,module:ts.ModuleKind.ESNext}}).outputText,shortCircuit:true};
    return next(url,context);
  },
});
const {draft,product,snapshot,context:sourceContext}=await import(pathToFileURL(join(root,'src/features/salesInvoices/productSelection.fixtures.ts')).href);
const {writeDraft}=await import(pathToFileURL(join(root,'src/features/salesInvoices/productSources.ts')).href);
const {selectionRequest,ProductSelectionClient}=await import(pathToFileURL(join(root,'src/features/salesInvoices/productSelection.ts')).href);
const profiles=[];
for(const nodes of [2,32,256,1000,10000])for(let repeat=1;repeat<=3;repeat++){
  const d=draft(),p=product(),c={...sourceContext(),actorId:crypto.randomUUID()},eur={...c,id:crypto.randomUUID(),currency:'EUR'};
  d.productSelectionContexts=[c,eur];d.productCopySources=[];
  let prior;
  for(let n=0;n<nodes;n++){
    const id=crypto.randomUUID();d.productCopySources.push({lineId:id,originLineId:d.lines[0].id,...(prior?{copySourceLineId:prior}:{}),steps:Array.from({length:4},(_,i)=>({stepId:crypto.randomUUID(),contextId:i%2?eur.id:c.id,kind:'Refresh',productId:p.id,productVersion:p.version,groups:i%2?['Price']:['Name'],resultDigest:Buffer.alloc(32).toString('base64')}))});prior=id;
  }
  d.lines[0]={...d.lines[0],sourceProductId:p.id,productSourceSnapshot:snapshot(p),copySourceLineId:prior};
  const before=JSON.stringify(d),start=performance.now(),wire=writeDraft(d),writeDraftMs=performance.now()-start;
  const serialize=performance.now(),serialized=JSON.stringify(wire),serializeMs=performance.now()-serialize;
  assert.equal(wire.productCopySources.length,nodes);
  const requestStart=performance.now(),request=selectionRequest(d,[{line:d.lines[0],product:p,kind:'Refresh',groups:['Name']}],null,null),requestMs=performance.now()-requestStart;
  assert.equal(request.priorCopySources.length,nodes);assert.equal(request.priorContexts.length,2);
  const resolveBytes=Buffer.byteLength(JSON.stringify(request)),writeBytes=Buffer.byteLength(serialized);
  let calls=0,outcome='Within byte limit; synthetic digest not submitted to server';
  if(resolveBytes>4_000_000){
    const client=new ProductSelectionClient({context:{tenantId:c.tenantId},request:async()=>{calls++;throw Error('Unexpected HTTP');}});
    await assert.rejects(client.resolve(request,new AbortController().signal),/4 000 000 B/);assert.equal(calls,0);outcome='Explicit client refusal before HTTP; entire reachable graph retained';
  }
  assert.equal(JSON.stringify(d),before);
  profiles.push({nodes,repeat,contexts:2,steps:nodes*4,currencies:['PLN','EUR'],inputBytes:Buffer.byteLength(before),writeBytes,resolveBytes,writeDraftMs,serializeMs,requestMs,outcome,networkCalls:calls});
}
const directory=resolve(root,'../artifacts/stage6d-implementation');mkdirSync(directory,{recursive:true});
writeFileSync(join(directory,'M03-source-graphs.json'),JSON.stringify({scope:'Actual writeDraft/selectionRequest/client byte guard with synthetic canonical-shaped tokens, no server digest verification; supplements actual UI/SQL cases. Not added to runner counts.',node:process.version,profiles},null,2));
process.stdout.write(`M03: ${profiles.length} measured graph profiles; all reachability, preservation and oversize-refusal assertions passed.\n`);
