import {expect,type Page} from '@playwright/test';
import {test,open} from '../fixtures/productInvoiceApi';
import {draft,invoice} from '../../src/features/salesInvoices/productSelection.fixtures';
import {writeFileSync} from 'node:fs';

import {randomUUID} from 'node:crypto';
const labels={details:'Szczegóły',duplicate:'Duplikuj pozycję',remove:'Usuń pozycję'};
type Action=keyof typeof labels;
async function observe(page:Page){await page.evaluate(()=>{
 const w=window as any;w.auditEvents=[];const ids=new WeakMap<object,number>();let serial=0;
 const id=(o:object)=>{if(!ids.has(o))ids.set(o,++serial);return ids.get(o);};
 for(const name of ['pointerdown','mousedown','pointerup','mouseup','click','keydown','keyup','focusin','focusout'])document.addEventListener(name,e=>{
  const el=e.target as Element;if(!el.closest('.sales-line-grid'))return;const b=el.closest('button');
  w.auditEvents.push({kind:name,t:performance.now(),node:id(el),button:b?id(b):null,label:b?.getAttribute('aria-label'),row:el.closest('.ag-row')?.getAttribute('row-id'),key:(e as KeyboardEvent).key});
  if((name==='pointerdown'||name==='keydown')&&b){const m=new MutationObserver(()=>{if(!b.isConnected){w.auditEvents.push({kind:'detached',t:performance.now(),button:id(b)});m.disconnect();}});m.observe(document.querySelector('.sales-line-grid')!,{subtree:true,childList:true});}
 },true);
});}
async function snapshot(page:Page){return page.locator('.sales-line-grid').evaluate(el=>{
 let f=(el as any)[Object.keys(el).find(k=>k.startsWith('__reactFiber$'))!];while(f&&!f.memoizedProps?.state?.draft)f=f.return;
 if(!f)throw Error('Missing read-only state observation');return structuredClone(f.memoizedProps.state.draft.lines);
});}
for(const action of Object.keys(labels) as Action[])for(const cpu of [1,4])for(const overlap of [false,true])test(`REM-O01 pointer ${action} cpu=${cpu} overlap=${overlap}`,async({page,catalog},info)=>{
 test.setTimeout(240000);const cdp=await page.context().newCDPSession(page);await cdp.send('Emulation.setCPUThrottlingRate',{rate:cpu});
 const records:any[]=[];
 // Each iteration deliberately leaves its unsaved synthetic document. Accept
 // that navigation prompt so it cannot suspend the next fixture before a gesture.
 page.on('dialog',async dialog=>{expect(dialog.type()).toBe('beforeunload');await dialog.accept();});
 await open(page);
 for(let i=0;i<(action==='details'?10:5);i++){
  const d=draft(),base=d.lines[0];d.lines=[{...structuredClone(base),id:randomUUID(),description:'Before untouched'},{...structuredClone(base),id:randomUUID(),description:'Target'},{...structuredClone(base),id:randomUUID(),description:'After untouched'}];
  catalog.saved={...invoice(d),allowedActions:[{action:'updateDraft',allowed:true,reasons:[]}]};
  const text=`Audit ${action} ${cpu} ${overlap} ${i}`;
  let release!:()=>void,seen!:()=>void;const gate=new Promise<void>(r=>release=r),pending=new Promise<void>(r=>seen=r);
  const route=async(route:any)=>{if(route.request().postDataJSON()?.draft?.lines?.[1]?.description===text){seen();await gate;}await route.fallback();};
  await page.route('**/api/sales-invoices/preview',route);await page.goto('/app/sales-drafts/'+catalog.saved.id);
  const cell=page.locator('.ag-row[row-index="1"] [col-id="description"]');await expect(cell).toHaveText('Target');
  await cell.click();await cell.press('F2');const input=cell.locator('input').first();await input.fill(text);await input.press('Enter');await pending;
  const before=await snapshot(page);await observe(page);
  const button=page.locator(`.ag-row[row-id="${d.lines[1].id}"]`).getByRole('button',{name:labels[action],exact:true});
  const response=page.waitForResponse(r=>new URL(r.url()).pathname==='/api/sales-invoices/preview'&&r.request().postDataJSON()?.draft?.lines?.[1]?.description===text);
  if(!overlap){release();await response;await page.waitForTimeout(150);}
  const box=await button.boundingBox();expect(box).not.toBeNull();await page.mouse.move(box!.x+box!.width/2,box!.y+box!.height/2);await page.mouse.down();
  if(overlap){release();await response;await page.waitForTimeout(150);}
  await page.mouse.up();await page.waitForTimeout(30);
  const events=await page.evaluate(()=>(window as any).auditEvents),firstLines=await snapshot(page);
  const first=action==='details'?await page.getByRole('region',{name:'Szczegóły pozycji 2',exact:true}).isVisible():firstLines.length===(action==='remove'?2:4);
  if(!first){await page.screenshot({path:info.outputPath(`loss-${action}-${cpu}-${overlap}-${i}.png`)});await button.click();}
  if(action==='details')await expect(page.getByRole('region',{name:'Szczegóły pozycji 2',exact:true})).toBeVisible();
  const after=await snapshot(page);
  if(action==='details')expect(after).toEqual(before);
  if(action==='remove')expect(after).toEqual([before[0],before[2]]);
  if(action==='duplicate'){
   expect(after.slice(0,3)).toEqual(before);expect(after).toHaveLength(4);
   expect(after[3].id).not.toBe(before[1].id);expect(after[3].description).toBe(text);expect(after[3].quantity).toBe(before[1].quantity);
  }
  expect(catalog.writes).toHaveLength(0);
  const record={action,cpu,overlap,i,firstActivation:first,firstLines:firstLines.map((l:any)=>({id:l.id,description:l.description})),finalLines:after.map((l:any)=>({id:l.id,description:l.description})),finalEffectCorrect:true,unintendedWrites:catalog.writes.length,events};
  records.push(record);writeFileSync(info.outputPath(`pointer-${action}-${cpu}-${overlap}.json`),JSON.stringify(records,null,2));await page.unroute('**/api/sales-invoices/preview',route);
 }
 await info.attach('independent observations',{body:JSON.stringify(records),contentType:'application/json'});await cdp.detach();
 expect(records.filter(x=>!x.firstActivation),'The first complete gesture must execute the requested action').toEqual([]);
});

for(const key of ['Enter','Space'])for(const action of Object.keys(labels) as Action[])for(const cpu of [1,4])test(`REM-O01 keyboard ${key} ${action} cpu=${cpu} preview during gesture`,async({page,catalog},info)=>{
 test.setTimeout(90000);const cdp=await page.context().newCDPSession(page);await cdp.send('Emulation.setCPUThrottlingRate',{rate:cpu});await open(page);
 const d=draft();d.lines[0].description='Keyboard target';d.lines.push({...structuredClone(d.lines[0]),id:randomUUID(),description:'Sibling'});catalog.saved={...invoice(d),allowedActions:[{action:'updateDraft',allowed:true,reasons:[]}]};
 const text=`Keyboard ${key} ${action} ${cpu}`;let release!:()=>void,seen!:()=>void;const gate=new Promise<void>(r=>release=r),pending=new Promise<void>(r=>seen=r);
 await page.route('**/api/sales-invoices/preview',async route=>{if(route.request().postDataJSON()?.draft?.lines?.[0]?.description===text){seen();await gate;}await route.fallback();});
 await page.goto('/app/sales-drafts/'+catalog.saved.id);const cell=page.locator('.ag-row[row-index="0"] [col-id="description"]');await cell.click();await cell.press('F2');const input=cell.locator('input').first();await input.fill(text);await input.press('Enter');await pending;
 const button=page.getByRole('button',{name:labels[action],exact:true}).first();await button.focus();await expect(button).toBeFocused();await observe(page);
 const matches=(r:any)=>new URL(r.url()).pathname==='/api/sales-invoices/preview'&&r.postDataJSON()?.draft?.lines?.[0]?.description===text;
 const delivery=Promise.race([page.waitForResponse(r=>matches(r.request())).then(()=> 'response'),page.waitForEvent('requestfailed',{predicate:matches}).then(()=> 'aborted after action')]);
 await page.keyboard.down(key==='Space'?' ':key);release();const previewDelivery=await delivery;await page.waitForTimeout(150);await page.keyboard.up(key==='Space'?' ':key);await page.waitForTimeout(30);
 const events=await page.evaluate(()=>(window as any).auditEvents),lines=await snapshot(page),activeElementAfter=await page.evaluate(()=>({tag:document.activeElement?.tagName,label:document.activeElement?.getAttribute('aria-label'),row:document.activeElement?.closest('.ag-row')?.getAttribute('row-id')}));
 const first=action==='details'?await page.getByRole('region',{name:'Szczegóły pozycji 1',exact:true}).isVisible():lines.length===(action==='remove'?1:3);
 if(key==='Space')expect(events.find((e:any)=>e.kind==='keyup')?.button,'Space must finish on the same native button').toBe(events.find((e:any)=>e.kind==='keydown')?.button);
 if(action==='details')await expect(page.locator(`.ag-row[row-id="${d.lines[0].id}"] .sales-line-actions button`).first()).toBeFocused();
 const record={key,action,cpu,previewDelivery,firstActivation:first,activeElementAfter,lines:lines.map((l:any)=>({id:l.id,description:l.description})),writes:catalog.writes.length,events};
 writeFileSync(info.outputPath(`keyboard-${key}-${action}-${cpu}.json`),JSON.stringify(record,null,2));await info.attach('keyboard observation',{body:JSON.stringify(record),contentType:'application/json'});expect(catalog.writes).toHaveLength(0);await cdp.detach();
 expect(first,'Focused native action must accept the key gesture across preview delivery').toBe(true);
});
