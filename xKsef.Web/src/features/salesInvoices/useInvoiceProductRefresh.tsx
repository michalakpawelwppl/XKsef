import { useEffect, useMemo, useRef, useState } from 'react';
import type { Dispatch, MutableRefObject } from 'react';
import { flushSync } from 'react-dom';
import { useSession } from '../../platform/session/SessionProvider';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
import { useProductDialog } from '../products/useProductDialog';
import { ProductTaxDialog } from './ProductTaxDialog';
import { SalesApiClient } from './SalesApiClient';
import { ProductSelectionClient, selectionRequest } from './productSelection';
import type { RefreshChoice, ResolvedItem } from './productSelection';
import type { SelectionContext, ProductSourceSnapshot } from './productSources';
import { ProductComparisonClient, compareAll, commonSourceContext, refreshGroups, groupDifferences, sourceStatus, currencyStatus, sameSourceValue, applyRefresh, applyCurrency, sourceConflictMessage } from './productRefresh';
import type { Comparison, RefreshGroup } from './productRefresh';
import type { FormState, FormAction } from './formState';
import type { Options } from './types';

interface Props { current:MutableRefObject<FormState|null>; state:FormState|null; dispatch:Dispatch<FormAction>; invoiceId:string; editable:boolean; options:Options|null; barrier:()=>Promise<boolean>; locked:()=>boolean; report:(text:string)=>void }
interface View { id:string; kind:'refresh'|'currency'; currency:string; target?:string }
interface Observation { state:FormState; comparison:Comparison }
export function useInvoiceProductRefresh({current,state,dispatch,invoiceId,editable,barrier,locked,report}:Props) {
  const {api}=useSession(),client=useMemo(()=>new ProductComparisonClient(api),[api]),resolver=useMemo(()=>new ProductSelectionClient(api),[api]);
  const [view,setView]=useState<View|null>(null),viewRef=useRef<View|null>(null),[observation,setObservation]=useState<Observation|null>(null);
  const [masks,setMasks]=useState<Record<string,RefreshGroup[]>>({}),[error,setError]=useState(''),[notice,setNotice]=useState('');
  const [progress,setProgress]=useState<{done:number;total:number}|null>(null),[working,setWorking]=useState(false);
  const [tax,setTax]=useState<{lines:{id:string;name:string}[];codes:string[];finish:(v:Record<string,string>|null)=>void}|null>(null);
  const explicitTax=useRef<Record<string,string>>({}),[taxPreview,setTaxPreview]=useState<Map<string,ProductSourceSnapshot>>(new Map());
  const compareController=useRef<AbortController|null>(null),applyController=useRef<AbortController|null>(null),flight=useRef<Promise<void>|null>(null),lastCheck=useRef(0);
  const key=state?.documentKey;
  const valid=(o:Observation|null)=>!!o&&o.state.documentKey===current.current?.documentKey&&o.state.revision===current.current?.revision&&o.state.version===current.current?.version;
  function clearCatalogChoices(){setMasks({});explicitTax.current={};setTaxPreview(new Map());}
  async function read(s:FormState,currency:string) {
    compareController.current?.abort();const controller=new AbortController();compareController.current=controller;
    const snapshot=api.context.capture('tenant'),signal=AbortSignal.any([controller.signal,snapshot.signal]);
    const check=()=>{api.context.assertCurrent(snapshot);if(signal.aborted)throw new DOMException('Anulowano sprawdzanie.','AbortError');const now=current.current;if(!now||now.documentKey!==s.documentKey||now.revision!==s.revision||now.version!==s.version)throw new ApiError(409,'Formularz zmienił się. Sprawdź dane ponownie; zachowano bieżącą edycję i wybory.');};
    setError('');setProgress({done:0,total:0});
    try {
      let comparison:Comparison;
      try { comparison=await compareAll(client,{invoiceId:s.version?invoiceId:null,invoiceVersion:s.version,currency,productIds:s.draft.lines.flatMap(l=>l.sourceProductId?[l.sourceProductId]:[])},signal,check,(done,total)=>setProgress({done,total})); }
      catch(e){check();if(e instanceof ApiError&&e.status===403&&e.details.permission==='Products.Read'){clearCatalogChoices();comparison={context:null,checkedAt:new Date().toISOString(),items:new Map(),currency,noAccess:true};}else throw e;}
      check();setObservation({state:s,comparison});lastCheck.current=Date.now();return comparison;
    } catch(e){if(!signal.aborted){setObservation(null);setError(e instanceof ApiError&&e.status===409?errorMessage(e)+' '+sourceConflictMessage:errorMessage(e));}throw e;}
    finally{if(compareController.current===controller){compareController.current=null;setProgress(null);}}
  }
  useEffect(()=>{
    setObservation(null);setView(null);viewRef.current=null;setMasks({});setError('');
    const s=current.current;if(s?.draft.lines.some(l=>l.sourceProductId))void read(s,s.draft.currency).catch(()=>{});
    return()=>{compareController.current?.abort();applyController.current?.abort();};
  },[key,api]);
  useEffect(()=>{
    const focus=()=>{const s=current.current;if(document.visibilityState==='visible'&&!viewRef.current&&!s?.productOperation&&!locked()&&s?.draft.lines.some(l=>l.sourceProductId)&&Date.now()-lastCheck.current>=30000)void read(s,s.draft.currency).catch(()=>{});};
    window.addEventListener('focus',focus);document.addEventListener('visibilitychange',focus);return()=>{window.removeEventListener('focus',focus);document.removeEventListener('visibilitychange',focus);};
  },[key,api]);
  async function recheck() {
    try{if(working||locked())return;if(!await barrier())return;const s=current.current;if(!s)return;setNotice('');explicitTax.current={};setTaxPreview(new Map());await read(s,viewRef.current?.currency??s.draft.currency);}catch(e){if(!(e instanceof DOMException&&e.name==='AbortError'))report(errorMessage(e));}
  }
  async function open(kind:'refresh'|'currency',currency?:string,target?:string) {
    try{
      if(!editable||locked()||current.current?.productOperation)throw new ApiError(409,'Zakończ bieżącą operację przed porównaniem danych.');
      if(!await barrier())return;const s=current.current;if(!s||kind==='currency'&&currency===s.draft.currency)return;
      const next:View={id:crypto.randomUUID(),kind,currency:currency??s.draft.currency,target};viewRef.current=next;setView(next);setMasks({});setNotice('');setError('');setObservation(null);explicitTax.current={};setTaxPreview(new Map());
      await read(s,next.currency);
    }catch(e){if(!(e instanceof DOMException&&e.name==='AbortError'))setError(errorMessage(e));}
  }
  function cancel(){compareController.current?.abort();applyController.current?.abort();}
  function close(){cancel();viewRef.current=null;setView(null);setNotice('');}
  async function perform() {
    const v=viewRef.current,o=observation;if(!v||!o||working||locked()||current.current?.productOperation)return;
    if(!await barrier())return;
    if(!valid(o)){setError('Formularz zmienił się. Sprawdź dane ponownie; zachowano wybory.');return;}
    const s=current.current!,comparison=o.comparison;
    const choices:RefreshChoice[]=[];
    for(const line of s.draft.lines){
      const item=comparison.items.get(line.sourceProductId??'');
      const selected=v.kind==='currency'?(item?.status==='Active'&&item.source?.price.value.hasEntry?['Price' as const]:[]):masks[line.id]??[];
      if(!selected.length)continue;
      if(comparison.noAccess||item?.status!=='Active'||!item.productVersion)throw new ApiError(409,'Wybrany produkt jest nieaktywny lub niedostępny. Zachowano wybory.');
      if((line.sourceSelection?.length??0)>=32)throw new ApiError(409,'Limit 32 kroków źródła. Zachowano fakturę i wybory.');
      choices.push({line,product:{id:item.productId,version:item.productVersion},kind:'Refresh',groups:refreshGroups.filter(g=>selected.includes(g.key as never)).flatMap(g=>[...g.mask]),...(explicitTax.current[line.id]?{explicitTaxCode:explicitTax.current[line.id]}:{})});
    }
    if(v.kind==='refresh'&&!choices.length)return;
    const snapshot=api.context.capture('tenant'),controller=new AbortController(),signal=AbortSignal.any([snapshot.signal,controller.signal]),operationId=crypto.randomUUID();applyController.current=controller;
    const check=()=>{api.context.assertCurrent(snapshot);if(signal.aborted)throw new DOMException('Anulowano. Zachowano fakturę i wybory.','AbortError');if(viewRef.current?.id!==v.id||!valid(o)||current.current?.productOperation!==operationId||locked())throw new ApiError(409,'Plan utracił aktualność. Zachowano fakturę i wybory. Sprawdź ponownie.');};
    flushSync(()=>dispatch({type:'productStart',operationId}));setWorking(true);setError('');setProgress({done:0,total:choices.length});
    try{
      const items:ResolvedItem[]=[],contexts:SelectionContext[]=[];let taxChanged=false;
      for(let offset=0;offset<choices.length;){
        check();let part=choices.slice(offset,offset+200),request=selectionRequest({...s.draft,currency:v.currency},part,s.version?invoiceId:null,s.version);
        while(part.length>1&&new TextEncoder().encode(JSON.stringify(request)).length>4_000_000){part=part.slice(0,Math.ceil(part.length/2));request=selectionRequest({...s.draft,currency:v.currency},part,s.version?invoiceId:null,s.version);}
        let response=await resolver.resolve(request,signal);check();
        if(response.items.some(i=>i.requiresTaxSelection)){
          const currentOptions=await new SalesApiClient(api).options(signal);check();
          const values=await new Promise<Record<string,string>|null>(finish=>{const cancel=()=>{setTax(null);finish(null);};signal.addEventListener('abort',cancel,{once:true});setTax({lines:response.items.filter(i=>i.requiresTaxSelection).map(i=>({id:i.proposal.id,name:i.proposal.description??'Produkt'})),codes:currentOptions.taxCodes,finish:values=>{signal.removeEventListener('abort',cancel);setTax(null);finish(values);}});});
          if(!values)throw new DOMException('Anulowano wybór VAT. Zachowano fakturę.','AbortError');check();explicitTax.current={...explicitTax.current,...values};taxChanged=true;
          part=part.map(c=>({...c,explicitTaxCode:explicitTax.current[c.line.id]}));request=selectionRequest({...s.draft,currency:v.currency},part,s.version?invoiceId:null,s.version);response=await resolver.resolve(request,signal);check();
        }
        if(!comparison.context||commonSourceContext(response.context)!==commonSourceContext(comparison.context))throw new ApiError(409,'Zmieniły się wspólne źródła porównania. Sprawdź dane ponownie; zachowano wybory.');
        for(const result of response.items){
          const source=comparison.items.get(result.selection.productId)!.source!,preview=taxPreview.get(result.proposal.id);
          for(const group of refreshGroups.filter(g=>g.mask.some(m=>result.selection.groups.includes(m)))){
            if(group.key==='Vat'&&explicitTax.current[result.proposal.id]&&taxChanged)continue;
            const expected=group.key==='Vat'&&preview?preview:source;
            for(const mask of group.mask){const key=mask.toLowerCase() as 'name'|'identity'|'vat'|'exemption'|'annex15'|'price';if(!sameSourceValue(expected[key],result.proposal.productSourceSnapshot?.[key]))throw new ApiError(409,'Propozycja różni się od pokazanego źródła. Sprawdź ponownie; zachowano wybory.');}
          }
        }
        items.push(...response.items);contexts.push(response.context);offset+=part.length;setProgress({done:offset,total:choices.length});await new Promise<void>(resolve=>setTimeout(resolve,0));
      }
      check();
      if(taxChanged){setTaxPreview(new Map(items.filter(i=>explicitTax.current[i.proposal.id]).map(i=>[i.proposal.id,i.proposal.productSourceSnapshot!])));setNotice('Wybrano VAT. Sprawdź pełny efekt grupy VAT i podstawy, następnie zastosuj odświeżanie. Faktura jeszcze nie została zmieniona.');return;}
      if(v.kind==='currency')applyCurrency(s.draft,v.currency,comparison,items,contexts);else applyRefresh(s.draft,items,contexts);
      check();flushSync(()=>dispatch({type:'sourceApply',expectedRevision:s.revision,expectedVersion:s.version,documentKey:s.documentKey,operationId,items,contexts,comparison,...(v.kind==='currency'?{currency:v.currency}:{})}));
      if(current.current?.revision!==s.revision+1)throw new ApiError(409,'Nie zastosowano planu. Zachowano fakturę i wybory.');
      setObservation(null);viewRef.current=null;setView(null);
    }catch(e){const text=e instanceof DOMException&&e.name==='AbortError'?'Anulowano operację. Zachowano fakturę i wybrane grupy.':e instanceof ApiError&&e.status===409?sourceConflictMessage+' '+errorMessage(e):errorMessage(e);setError(text);if(e instanceof ApiError&&e.status===403&&e.details.permission==='Products.Read'){setObservation(null);clearCatalogChoices();}}
    finally{dispatch({type:'productEnd',operationId});if(applyController.current===controller)applyController.current=null;setWorking(false);setProgress(null);}
  }
  function apply(){if(flight.current)return;const task=perform().catch(e=>setError(errorMessage(e))).finally(()=>{if(flight.current===task)flight.current=null;});flight.current=task;}
  const stale=!!observation&&!valid(observation);
  return {open:(target?:string)=>void open('refresh',undefined,target),currency:(value:string)=>void open('currency',value),recheck,wait:async()=>{while(flight.current)await flight.current;},busy:working,
    status:(line:import('./types').Line)=>stale?'Wynik wymaga ponownego sprawdzenia':sourceStatus(line,observation?.comparison??null,state?.raw,state?.invalid),
    summary:<div className="product-source-summary" aria-live="polite">{progress&&!view&&<span>Sprawdzanie źródeł: {progress.done}/{progress.total}</span>}{observation&&!view&&<span>{stale?'Wynik wymaga ponownego sprawdzenia.':`Ostatnie sprawdzenie: ${new Date(observation.comparison.checkedAt).toLocaleTimeString('pl-PL')}.`}</span>}{error&&!view&&<span role="status">{error}</span>}</div>,
    dialogs:<>{view&&state&&<SourceDialog view={view} state={state} comparison={observation?.comparison??null} masks={masks} change={setMasks} preview={taxPreview} stale={stale} error={error} notice={notice} progress={progress} busy={working} close={close} cancel={cancel} recheck={()=>void recheck()} apply={apply}/ >}{tax&&<ProductTaxDialog lines={tax.lines} codes={tax.codes} finish={tax.finish}/>}</>};
}

function display(value:unknown):string {if(value===null||value===undefined)return 'Brak';if(typeof value==='object')return JSON.stringify(value);return String(value);}
interface DialogProps {view:View;state:FormState;comparison:Comparison|null;masks:Record<string,RefreshGroup[]>;change:(masks:Record<string,RefreshGroup[]>)=>void;preview:Map<string,ProductSourceSnapshot>;stale:boolean;error:string;notice:string;progress:{done:number;total:number}|null;busy:boolean;close:()=>void;cancel:()=>void;recheck:()=>void;apply:()=>void}
function SourceDialog({view,state,comparison,masks,change,preview,stale,error,notice,progress,busy,close,cancel,recheck,apply}:DialogProps){
  const {dialog}=useProductDialog(),[page,setPage]=useState(0),[review,setReview]=useState(false);
  const currency=view.kind==='currency',all=state.draft.lines.filter(line=>currency||line.sourceProductId&&(!view.target||view.target===line.id));
  const lines=review&&!currency?all.filter(l=>masks[l.id]?.length):all,visible=lines.slice(page*30,page*30+30),selected=Object.values(masks).reduce((n,g)=>n+(g.length?1:0),0);
  const blocked=busy||!!progress||stale||!comparison;
  function toggle(id:string,group:RefreshGroup,on:boolean){const groups=new Set(masks[id]??[]);if(on)groups.add(group);else groups.delete(group);change({...masks,[id]:[...groups]});}
  return <dialog ref={dialog} className="contractor-dialog product-source-dialog" aria-label={currency?'Zmiana waluty':'Porównaj i odśwież dane produktów'} onCancel={e=>{e.preventDefault();if(busy||progress)cancel();else close();}}>
    <h2>{currency?`Zmiana waluty na ${view.currency}`:'Porównaj i odśwież dane produktów'}</h2>
    <p>{currency?'Po potwierdzeniu zastosujesz pokazane ceny katalogowe, także zamiast ręcznych. Pozostałe ceny będą puste. Kurs i wartości rabatów kwotowych zostaną usunięte; rabaty procentowe pozostaną. Ceny nie są przeliczane kursem.':'Wybierz całe grupy do odświeżenia. Domyślnie żadna nie jest wybrana. Tabela pokazuje wszystkie zastępowane wartości, także ręczne zmiany pól bez zmiany w katalogu.'}</p>
    {comparison?.noAccess&&<p role="status">Brak Products.Read. Dane faktury zachowano.{currency?' Po potwierdzeniu wszystkie ceny będą puste do ręcznego uzupełnienia.':' Odświeżanie katalogowe jest niedostępne.'}</p>}
    {comparison&&<p>Sprawdzono: {new Date(comparison.checkedAt).toLocaleString('pl-PL')}. {stale&&'Wynik wymaga ponownego sprawdzenia.'}</p>}
    {error&&<p role="alert">{error}</p>}{notice&&<p role="status">{notice}</p>}
    {progress&&<div role="status">Przygotowanie: {progress.done}/{progress.total}<progress value={progress.done} max={Math.max(1,progress.total)}/></div>}
    <div className="source-toolbar"><button type="button" disabled={busy||!!progress} onClick={recheck}>Sprawdź dane ponownie</button>{!currency&&<><button type="button" disabled={busy} onClick={()=>{setReview(!review);setPage(0);}}>{review?'Pokaż wszystkie pozycje':`Przejrzyj wybór (${selected})`}</button><button type="button" disabled={busy} onClick={()=>change({})}>Wyczyść wybór grup</button></>}</div>
    {!currency&&!view.target&&<div className="source-toolbar">{refreshGroups.map(g=><button type="button" key={g.key} disabled={blocked||comparison?.noAccess} onClick={()=>{const next={...masks};for(const l of all)if(comparison?.items.get(l.sourceProductId!)?.status==='Active')next[l.id]=[...new Set([...next[l.id]??[],g.key])];change(next);}}>Wybierz {g.label} dla wszystkich aktywnych pozycji</button>)}</div>}
    <div className="source-review-list">{visible.map(line=>{
      const item=comparison?.items.get(line.sourceProductId??'');const ordinal=state.draft.lines.indexOf(line)+1;
      return <section className="source-review-row" key={line.id} data-source-line={line.id}><h3>Pozycja {ordinal}: {line.description||'Bez nazwy'}</h3>
        <p>{comparison?(currency?currencyStatus(line,comparison):sourceStatus(line,comparison,state.raw,state.invalid)):'Dane nie zostały jeszcze sprawdzone.'}</p>
        {currency?<p>Bieżąca cena: {state.invalid[line.id+'.unitPrice']?state.raw[line.id+'.unitPrice']+' (nieprawidłowa)':line.unitPrice??'Brak'} {state.draft.currency} {line.priceBasis==='Net'?'netto':'brutto'}</p>:item?.source&&refreshGroups.map(g=>{
          const chosen=masks[line.id]?.includes(g.key)??false,source=g.key==='Vat'?preview.get(line.id)??item.source!:item.source!;
          const fields=groupDifferences(line,source,g.key,state.draft.currency,state.raw,state.invalid);
          return <div key={g.key} className="source-group"><label><input type="checkbox" aria-label={`${g.label} — pozycja ${ordinal}`} checked={chosen} disabled={blocked||item.status!=='Active'} onChange={e=>toggle(line.id,g.key,e.target.checked)}/>{g.label}</label>{g.key==='Annex15'&&chosen&&<><p>Odświeżenie zastąpi również stan kwalifikacji propozycją użytkownika. Dotychczasowe potwierdzenie nie zostanie przeniesione.</p><details open><summary>Cały zastępowany stan kwalifikacji</summary><pre>{JSON.stringify(line.annex15??null,null,2)}</pre></details></>}
            <details open={chosen}><summary>{chosen?'Wszystkie wartości wybranej grupy':`${fields.filter(f=>f.catalogChanged||f.localChanged).length} pól z różnicami — pokaż pełny efekt`}</summary><table><thead><tr><th>Pole</th><th>Źródło na fakturze</th><th>Teraz na fakturze</th><th>Po odświeżeniu z katalogu</th></tr></thead><tbody>{fields.map(f=><tr key={f.label} className={f.overwritten?'source-overwrite':undefined}><th>{f.label}</th><td>{display(f.baseline)}{g.key==='Price'&&line.productSourceSnapshot&&` ${line.productSourceSnapshot.price.value.currency}`}</td><td>{display(f.local)}{g.key==='Price'&&` ${state.draft.currency}`}</td><td>{display(f.catalog)}{g.key==='Price'&&` ${view.currency}`}{f.overwritten&&<strong> — zastąpi wartość pozycji</strong>}</td></tr>)}</tbody></table></details></div>;
        })}
        {item?.source&&!currency&&<details><summary>Pochodzenie i wersje źródeł</summary><pre>{JSON.stringify({naFakturze:line.productSourceSnapshot,terazWKatalogu:item.source},null,2)}</pre></details>}
      </section>;
    })}</div>
    {lines.length>30&&<nav aria-label="Strony porównania"><button type="button" disabled={page===0||busy} onClick={()=>setPage(page-1)}>Poprzednie pozycje</button><span> {page+1}/{Math.ceil(lines.length/30)} </span><button type="button" disabled={(page+1)*30>=lines.length||busy} onClick={()=>setPage(page+1)}>Następne pozycje</button></nav>}
    <div className="dialog-actions"><button type="button" onClick={busy||progress?cancel:close}>{busy||progress?'Anuluj operację':'Anuluj'}</button><button type="button" disabled={blocked||(!currency&&(!selected||comparison?.noAccess))} onClick={apply}>{currency?'Zmień walutę i zastosuj pokazane ceny':'Zastosuj wybrane grupy'}</button></div>
  </dialog>;
}
