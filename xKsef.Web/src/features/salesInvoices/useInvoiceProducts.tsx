import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import type { Dispatch, MutableRefObject } from 'react';
import { flushSync } from 'react-dom';
import { useSession } from '../../platform/session/SessionProvider';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
import { ProductClient } from '../products/ProductClient';
import type { Product, ProductWrite, ProductResult } from '../products/ProductClient';
import { ProductDialog } from '../products/ProductDialog';
import { ProductSelectionClient, applySelection, incrementQuantity, selectionRequest, productFromLine, productOperationMessage } from './productSelection';
import type { SelectionChoice, AppliedSelection } from './productSelection';
import type { SelectionContext } from './productSources';
import type { FormState, FormAction } from './formState';
import type { Options, Invoice } from './types';
import { ProductTaxDialog } from './ProductTaxDialog';
import { ProductPickerDialog } from './ProductPickerDialog';
import type { DuplicateDecision } from './ProductPickerDialog';
import { emptyLine } from './formState';

interface Props { current: MutableRefObject<FormState|null>; dispatch: Dispatch<FormAction>; state: FormState|null; options: Options|null; editable: boolean; invoiceId: string; invoice:Invoice|null; barrier: () => Promise<boolean>; locked: () => boolean; report: (message: string) => void }
export function useInvoiceProducts({ current,dispatch,state,options,editable,invoiceId,invoice,barrier,locked,report }: Props) {
  const { api } = useSession(), client = useMemo(() => new ProductClient(api),[api]), resolver = useMemo(() => new ProductSelectionClient(api),[api]);
  const [rights,setRights] = useState({ canRead: false, canWrite: false }), [progress,setProgress] = useState<{ done: number; total: number }|null>(null);
  const active = useRef<{ id: string; controller: AbortController; task: Promise<void> }|null>(null);
  const flight = useRef<Promise<void>|null>(null);
  const [tax,setTax] = useState<{ lines: { id:string; name:string }[]; finish:(v:Record<string,string>|null)=>void }|null>(null);
  const [picker,setPicker] = useState<{ target?:string; documentKey:string }|null>(null);
  const [creating,setCreating] = useState<{form:ProductWrite;lineId:string;documentKey:string;revision:number;version:string|null;currency:string}|null>(null);
  const linkAttempts=useRef(0), productCreated=useRef(false);
  const key = state?.documentKey;
  useEffect(() => {
    const c = new AbortController(); setRights({ canRead:false,canWrite:false });
    if (key && editable) void client.list(new URLSearchParams({ active:'active',page:'1',pageSize:'1' }),c.signal).then(p => { if (!c.signal.aborted) setRights({ canRead:true,canWrite:p.canWrite }); }).catch(() => { /* Manual invoices and retained snapshots do not require product access. */ });
    return () => c.abort();
  },[client,key,editable]);
  useEffect(() => () => { active.current?.controller.abort(); },[key]);
  const protect = useCallback((id:string,protect:boolean) => { flushSync(() => dispatch({ type:'protectLine',id,protect })); },[dispatch]);
  function resolveAll(choices:SelectionChoice[]|((s:FormState)=>SelectionChoice[]),increments:string[] = []):Promise<void> {
    if(flight.current)return Promise.reject(new ApiError(409,'Trwa już wybór produktów.'));
    const task=performResolve(choices,increments).finally(()=>{if(flight.current===task)flight.current=null;});
    flight.current=task;return task;
  }
  async function performResolve(input:SelectionChoice[]|((s:FormState)=>SelectionChoice[]),increments:string[]) {
    if (active.current || current.current?.productOperation || !editable || !rights.canRead || locked()) throw new ApiError(409,'Zakończ bieżący zapis lub operację przed wyborem produktu.');
    if (!await barrier()) throw new ApiError(409,'Nie zakończono edycji aktywnej komórki.');
    const s = current.current; if (!s || locked()) throw new ApiError(409,'Dokument nie jest dostępny do wyboru produktu.');
    const choices=typeof input==='function'?input(s):input;
    const snapshot = api.context.capture('tenant'), id = crypto.randomUUID(), controller = new AbortController();
    const signal = AbortSignal.any([controller.signal,snapshot.signal]);
    const check = () => { api.context.assertCurrent(snapshot); const now = current.current; if (signal.aborted) throw new DOMException('Anulowano wybór produktów.','AbortError'); if (!now || now.documentKey !== s.documentKey || now.revision !== s.revision || now.version !== s.version || now.draft.currency !== s.draft.currency || now.productOperation !== id || locked()) throw new ApiError(409,'Formularz zmienił się. Ponów wybór; nie zmieniono pozycji.'); };
    for (const target of increments) { const line = s.draft.lines.find(l => l.id === target); if (!line || s.invalid[`${target}.quantity`]) throw new ApiError(409,'Popraw ilość wskazanej pozycji lub dodaj nową.'); incrementQuantity(line.quantity); }
    flushSync(() => dispatch({ type:'productStart',operationId:id })); setProgress({ done:0,total:choices.length });
    const task = (async () => {
      await Promise.resolve(); // Install the cancellation handle before even an increment-only operation can finish.
      const applied:AppliedSelection[] = [], contexts:SelectionContext[] = [];
      try {
        for (let offset = 0; offset < choices.length;) {
          check(); let part = choices.slice(offset,offset + 200);
          let request = selectionRequest(s.draft,part,s.version ? invoiceId : null,s.version);
          while(part.length>1&&new TextEncoder().encode(JSON.stringify(request)).length>4_000_000){part=part.slice(0,Math.ceil(part.length/2));request=selectionRequest(s.draft,part,s.version?invoiceId:null,s.version);}
          let r = await resolver.resolve(request,signal); check();
          if (r.items.some(i => i.requiresTaxSelection)) {
            const values = await new Promise<Record<string,string>|null>(finish => {
              const cancel = () => { setTax(null); finish(null); };
              signal.addEventListener('abort',cancel,{once:true});
              setTax({ lines:r.items.filter(i => i.requiresTaxSelection).map(i => ({id:i.proposal.id,name:i.proposal.description ?? 'Produkt'})),finish:v => { signal.removeEventListener('abort',cancel); setTax(null); finish(v); } });
            });
            if (!values) throw new DOMException('Anulowano wybór produktów.','AbortError'); check();
            part = part.map(c => values[c.line.id] ? { ...c,explicitTaxCode:values[c.line.id] } : c);
            request = selectionRequest(s.draft,part,s.version ? invoiceId : null,s.version); r = await resolver.resolve(request,signal); check();
          }
          if (r.items.some(i => i.requiresTaxSelection)) throw new ApiError(409,'Nie rozstrzygnięto VAT. Nie zmieniono faktury.');
          const byId = new Map(part.map(c => [c.line.id,c]));
          // Server ordering is not part of the contract; preserve the user's explicit order.
          const results = new Map(r.items.map(i => [i.proposal.id,i]));
          for (const choice of part) applied.push({ ...results.get(choice.line.id)!,kind:byId.get(choice.line.id)!.kind });
          contexts.push(r.context); offset+=part.length; setProgress({ done:offset,total:choices.length });
          await new Promise<void>(resolve => setTimeout(resolve,0));
        }
        check(); applySelection(s.draft,applied,contexts);
        flushSync(() => dispatch({ type:'productSelection',documentKey:s.documentKey,operationId:id,expectedRevision:s.revision,expectedVersion:s.version,items:applied,contexts,increments }));
        if (current.current?.revision !== s.revision + 1) throw new ApiError(409,'Nie zastosowano wyboru do zmienionego formularza.');
      } catch(e) { if(e instanceof ApiError&&e.status===403&&e.details.permission==='Products.Read'){setRights({canRead:false,canWrite:false});setPicker(null);report('Utracono prawo odczytu kartoteki. Dane faktury zachowano.');}throw e; }
      finally { dispatch({ type:'productEnd',operationId:id }); if (active.current?.id === id) { active.current = null; setProgress(null); } }
    })();
    active.current = { id,controller,task }; return task;
  }
  function choose(id:string,p:Product) {
    const documentKey=current.current?.documentKey;
    void resolveAll(s=>{const line=s.draft.lines.find(l=>l.id===id);if(!line)throw new ApiError(409,'Pozycja nie jest już dostępna.');return [{line,product:p,kind:'Select'}];}).catch(e=>{if(current.current?.documentKey===documentKey)report(productOperationMessage(e));}).finally(()=>{protect(id,false);dispatch({type:'pruneAutomatic',id});});
  }
  function closePicker() { if(picker?.target){protect(picker.target,false);dispatch({type:'pruneAutomatic',id:picker.target});}setPicker(null); }
  function readDenied(){void barrier().finally(()=>{closePicker();setRights({canRead:false,canWrite:false});report('Utracono prawo odczytu kartoteki. Dane faktury zachowano.');});}
  async function recheck(){const documentKey=current.current?.documentKey;try{const p=await client.list(new URLSearchParams({active:'active',page:'1',pageSize:'1'}));if(current.current?.documentKey===documentKey)setRights({canRead:true,canWrite:p.canWrite});}catch(e){if(current.current?.documentKey===documentKey)report(errorMessage(e));}}
  function openPicker(target?:string) {
    if(target)protect(target,true);
    void (async()=>{try{if(!editable||locked()||active.current||current.current?.productOperation||!rights.canRead)throw new ApiError(409,'Wybór produktów jest obecnie niedostępny.');if(!await barrier())return;const s=current.current;if(s&&(!target||s.draft.lines.some(l=>l.id===target)))setPicker({target,documentKey:s.documentKey});else throw new ApiError(409,'Pozycja nie jest już dostępna.');}catch(e){if(target)protect(target,false);report(errorMessage(e));}})();
  }
  async function applyPicked(products:Product[],decisions:Record<string,DuplicateDecision>) {
    if(!await barrier())return;
    const s=current.current;if(!s||s.documentKey!==picker?.documentKey)throw new ApiError(409,'Dokument zmienił się. Otwórz wybór ponownie.');
    const choices:SelectionChoice[]=[],increments:string[]=[];
    if(picker.target){const line=s.draft.lines.find(l=>l.id===picker.target);if(!line||products.length!==1)throw new ApiError(409,'Nieprawidłowy cel wyboru.');choices.push({line,product:products[0],kind:'Select'});}
    else {
      const byProduct=new Map<string,Set<string>>();
      for(const line of s.draft.lines)if(line.sourceProductId){const ids=byProduct.get(line.sourceProductId)??new Set<string>();ids.add(line.id);byProduct.set(line.sourceProductId,ids);}
      for(const product of products){
      const matches=byProduct.get(product.id),decision=decisions[product.id];
      if(matches?.size&&!decision)throw new ApiError(409,'Rozstrzygnij wszystkie powtórzenia produktów.');
      if(decision?.kind==='increment'){if(!decision.lineId||!matches?.has(decision.lineId))throw new ApiError(409,'Pozycja do zwiększenia nie jest już dostępna.');increments.push(decision.lineId);}
      else choices.push({line:emptyLine(),product,kind:'Select'});
      }
    }
    const existing=new Set(s.draft.lines.map(l=>l.id));
    if(s.draft.lines.length+choices.filter(c=>!existing.has(c.line.id)).length>10000)throw new ApiError(409,'Maksymalnie 10 000 pozycji faktury. Zmniejsz wybór.');
    await resolveAll(choices,increments);
  }
  function closeCreating(){if(creating){protect(creating.lineId,false);dispatch({type:'pruneAutomatic',id:creating.lineId});}if(productCreated.current)report('Produkt istnieje już w kartotece. Zamknięto formularz bez powiązania z pozycją.');setCreating(null);}
  function fromLine(lineId:string){
    protect(lineId,true);
    void(async()=>{try{if(!editable||locked()||active.current||!rights.canWrite)throw new ApiError(403,'Brak możliwości zapisania produktu z pozycji.');if(!await barrier())return;const s=current.current,line=s?.draft.lines.find(l=>l.id===lineId);if(!s||!line)throw new ApiError(409,'Pozycja nie jest już dostępna.');
      const saved=invoice&&s.version?{id:invoice.id,version:s.version,lineIds:new Set(invoice.draft.lines.map(l=>l.id))}:null;
      const form=productFromLine(line,s.draft.currency,saved,s.raw[`${lineId}.unitPrice`]??null);linkAttempts.current=0;productCreated.current=false;setCreating({form,lineId,documentKey:s.documentKey,revision:s.revision,version:s.version,currency:s.draft.currency});
    }catch(e){protect(lineId,false);report(errorMessage(e));}})();
  }
  async function linkCreated(result:ProductResult){
    productCreated.current=true;const attempt=linkAttempts.current++;
    try{
      const s=current.current;
      if(!creating||!s||s.documentKey!==creating.documentKey||s.draft.currency!==creating.currency||attempt===0&&(s.revision!==creating.revision||s.version!==creating.version))throw new ApiError(409,'Formularz zmienił się. Sprawdź bieżący dokument przed ponowieniem powiązania.');
      const line=s.draft.lines.find(l=>l.id===creating.lineId);if(!line||!result.creationIdentity)throw new ApiError(409,'Brak aktualnego celu powiązania lub tożsamości tworzenia.');
      await resolveAll([{line,product:result.current,kind:'LinkCreated',creationIdentity:result.creationIdentity}]);
      protect(creating.lineId,false);setCreating(null);
    }catch(e){throw new ApiError(409,'Produkt zapisano i istnieje już w kartotece; nie powiązano z pozycją. '+productOperationMessage(e));}
  }
  return { client,rights,choose,protect,openPicker,fromLine,readDenied,recheck,resolveAll,busy:!!progress,cancel:() => active.current?.controller.abort(),wait:async () => { while(flight.current)await flight.current; },
    dialogs:<>{progress && !picker && <div role="status" className="product-operation-progress">Rozstrzyganie produktów: {progress.done}/{progress.total}<progress value={progress.done} max={Math.max(1,progress.total)}/><button type="button" onClick={() => active.current?.controller.abort()}>Anuluj wybór produktów</button></div>}{picker&&<ProductPickerDialog client={client} currency={state?.draft.currency??'PLN'} single={!!picker.target} current={()=>current.current} progress={progress} cancel={()=>active.current?.controller.abort()} apply={applyPicked} close={closePicker} denied={readDenied}/ >}{creating&&<ProductDialog key={creating.form.productId} client={client} initial={creating.form} create writable={rights.canWrite} close={closeCreating} saved={linkCreated}/ >}{tax && <ProductTaxDialog lines={tax.lines} codes={options?.taxCodes ?? []} finish={tax.finish}/>}</> };
}
