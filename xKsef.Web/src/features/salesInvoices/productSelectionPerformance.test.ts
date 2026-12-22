import { it, expect } from 'vitest';
import { mkdirSync, writeFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { performance } from 'node:perf_hooks';
import { emptyLine } from './formState';
import { draft, context, product, result } from './productSelection.fixtures';
import { applySelection } from './productSelection';
import { writeDraft } from './productSources';
const run=Date.now()+'-'+process.pid;
for(const distinct of [false,true])for(const count of [1,100,1000,10000])it(`6C measures application and transport for ${count} source lines from ${distinct?'different products':'one product'}`,()=>{
  const d=draft();d.lines=[];const p=product(),c=context(),items=Array.from({length:count},()=>({...result(emptyLine(),distinct?product():p,c),kind:'Select' as const}));
  const memoryBefore=process.memoryUsage().heapUsed,start=performance.now(),next=applySelection(d,items,[c]),appliedMs=performance.now()-start;
  const projectStart=performance.now(),payload=JSON.stringify(writeDraft(next)),projectionMs=performance.now()-projectStart;
  expect(next.lines).toHaveLength(count);expect(next.lines.every((l,i)=>l.sourceProductId===items[i].selection.productId&&l.quantity==='1')).toBe(true);expect(new Set(next.lines.map(l=>l.sourceProductId)).size).toBe(distinct?count:1);expect(next.productSelectionContexts).toHaveLength(1);expect(Buffer.byteLength(payload)).toBeLessThan(8_000_000);
  expect(d.lines).toHaveLength(0);const output=resolve('../artifacts/stage6c-implementation/local-performance-'+run);mkdirSync(output,{recursive:true});writeFileSync(resolve(output,(distinct?'different-':'same-')+count+'.json'),JSON.stringify({count,distinct,appliedMs,projectionMs,requestBytes:Buffer.byteLength(payload),stateBytes:Buffer.byteLength(JSON.stringify(next)),heapDeltaSample:process.memoryUsage().heapUsed-memoryBefore,measurement:'Node heap samples include setup/GC effects; not an allocation total, peak or SLA.'},null,2));
});
