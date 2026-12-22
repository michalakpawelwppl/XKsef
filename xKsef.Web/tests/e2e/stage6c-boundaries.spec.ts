import { expect } from '@playwright/test';
import { test, open } from '../fixtures/productInvoiceApi';
import { draft, invoice } from '../../src/features/salesInvoices/productSelection.fixtures';
import { emptyLine } from '../../src/features/salesInvoices/formState';

for (const mode of ['last-new', 'at-limit-new', 'at-limit-increment'] as const) test(`6C actual picker respects the line boundary: ${mode}`, async ({page,catalog},info) => {
  test.setTimeout(90_000);
  // Observe the existing real browser worker, including message copying and scheduling.
  // No worker replacement, synthetic calculation or production instrumentation.
  await page.addInitScript(() => {
    const observed = window as unknown as {stage6cWorkers:{count:number;elapsedMs:number;error:unknown}[]};
    observed.stage6cWorkers=[];
    const original=Worker.prototype.postMessage, hooked=new WeakSet<Worker>(), starts=new WeakMap<Worker,Map<number,{start:number;count:number}>>();
    Worker.prototype.postMessage=function(data:unknown,...args:unknown[]) {
      const message=data as {revision?:number;draft?:{lines?:unknown[]}};
      if(typeof message?.revision==='number'&&message.draft?.lines){
        if(!hooked.has(this)){
          hooked.add(this);
          this.addEventListener('message',event=>{const sent=starts.get(this)?.get(event.data.revision);if(sent)observed.stage6cWorkers.push({count:sent.count,elapsedMs:performance.now()-sent.start,error:event.data.error??null});});
        }
        const pending=starts.get(this)??new Map();pending.set(message.revision,{start:performance.now(),count:message.draft.lines.length});starts.set(this,pending);
      }
      return Reflect.apply(original,this,[data,...args]);
    };
  });
  const count=mode==='last-new'?9999:10000, d=draft();
  d.lines=Array.from({length:count},(_,i)=>({...emptyLine(),description:'Granica '+i,quantity:'1',unitPrice:'10'}));
  if(mode==='at-limit-increment')d.lines[0].sourceProductId=catalog.products[0].id;
  catalog.saved={...invoice(d),allowedActions:[{action:'updateDraft',allowed:true,reasons:[]}]};
  await open(page);await page.goto('/app/sales-drafts/'+catalog.saved.id);
  await expect(page.getByRole('button',{name:'Wybierz produkty',exact:true})).toBeEnabled();
  await expect.poll(()=>page.evaluate(()=>((window as unknown as {stage6cWorkers:{count:number}[]}).stage6cWorkers).some(x=>x.count>=9999))).toBe(true);
  const viewport=page.locator('.sales-line-grid .ag-grid-viewport'),scrollStart=performance.now();
  await viewport.evaluate(el=>{el.scrollTop=el.scrollHeight;});
  await expect(page.locator(`.sales-line-grid .ag-row[row-index="${count-1}"] [col-id="description"]`)).toHaveText('Granica '+(count-1));
  const scrollMs=performance.now()-scrollStart,renderedRows=await page.locator('.sales-line-grid [role=row]').count();expect(renderedRows).toBeLessThan(500);
  await page.getByRole('button',{name:'Wybierz produkty',exact:true}).click();
  const picker=page.getByRole('dialog',{name:'Wybierz produkty',exact:true});await picker.getByLabel('Wybierz Produkt 001',{exact:true}).check();await picker.getByRole('button',{name:'Dodaj wybrane',exact:true}).click();
  if(mode==='at-limit-new'){
    await expect(picker.getByRole('alert')).toContainText('10 000');expect(catalog.resolves).toHaveLength(0);await picker.getByRole('button',{name:'Zamknij wybór'}).click();
  }else if(mode==='at-limit-increment'){
    await picker.getByLabel('Sposób dodania Produkt 001',{exact:true}).selectOption('increment');await picker.getByRole('button',{name:'Zastosuj rozstrzygnięcia'}).click();await expect(picker).not.toBeVisible();expect(catalog.resolves).toHaveLength(0);
  }else {await expect(picker).not.toBeVisible();expect(catalog.resolves).toHaveLength(1);}
  await page.getByRole('button',{name:'Zapisz projekt',exact:true}).click();await expect.poll(()=>catalog.writes.length).toBe(1);
  const saved=catalog.writes[0];expect(saved.lines).toHaveLength(10000);expect(saved.lines[0].quantity).toBe(mode==='at-limit-increment'?'2':'1');
  expect(saved.lines.at(-1)!.description).toBe(mode==='last-new'?'Produkt 001':'Granica 9999');
  const workers=await page.evaluate(()=>(window as unknown as {stage6cWorkers:{count:number;elapsedMs:number;error:unknown}[]}).stage6cWorkers);
  expect(workers.filter(w=>w.count>=9999).length).toBeGreaterThan(0);expect(workers.every(w=>w.error===null)).toBe(true);
  await info.attach('6C boundary browser measurements',{body:JSON.stringify({mode,count,scrollMs,renderedRows,workers,limitations:'Controlled API; actual production React, AG Grid and Worker. Times include scheduling and message copies, not isolated worker CPU or SLA.'},null,2),contentType:'application/json'});
});
