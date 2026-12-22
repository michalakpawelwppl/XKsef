import { useCallback, useEffect, useLayoutEffect, useMemo, useRef, useState } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { ClientSideRowModelModule, LocaleModule, themeQuartz } from 'ag-grid-community';
import type { ColDef } from 'ag-grid-community';
import { AG_GRID_LOCALE_PL_PL } from '@ag-grid-community/locale';
import type { Product, ProductClient, Page } from '../products/ProductClient';
import { useProductDialog } from '../products/useProductDialog';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
import type { FormState } from './formState';
import { productOperationMessage } from './productSelection';
export interface DuplicateDecision { kind: 'new'|'increment'; lineId?: string }
interface Props { client:ProductClient; currency:string; single:boolean; current:()=>FormState|null; progress:{done:number;total:number}|null; cancel:()=>void; apply:(products:Product[],decisions:Record<string,DuplicateDecision>)=>Promise<void>; close:()=>void; denied:()=>void }
type PickerRow = Product & { chosen:boolean };
function ProductCheck({data,value,single,busy,choose}:{data?:PickerRow;value?:boolean;single:boolean;busy:boolean;choose:(p:Product,checked:boolean)=>void}){
  const control=useRef<HTMLInputElement>(null);
  useLayoutEffect(()=>{if(control.current)control.current.checked=!!value;},[value,data?.id]);
  return data?<input ref={control} type={single?'radio':'checkbox'} name="product-choice" aria-label={'Wybierz '+data.data.name} defaultChecked={!!value} disabled={busy} onChange={e=>choose(data,e.currentTarget.checked)} onKeyDown={e=>{if([' ','Enter','Tab'].includes(e.key))e.stopPropagation();}}/>:null;
}
export function ProductPickerDialog({client,currency,single,current,progress,cancel,apply,close,denied}:Props) {
  const {dialog} = useProductDialog();
  const [page,setPage] = useState<Page|null>(null), [q,setQ] = useState(''), [kind,setKind] = useState(''), [number,setNumber] = useState(1), [review,setReview] = useState(false);
  const [selected,setSelected] = useState<ReadonlyMap<string,Product>>(() => new Map()), [error,setError] = useState(''), [submitting,setSubmitting] = useState(false);
  const [duplicates,setDuplicates] = useState<{product:Product; lines:{id:string;name:string;ordinal:number;quantity:string|null}[]}[]|null>(null), [decisions,setDecisions] = useState<Record<string,DuplicateDecision>>({});
  useEffect(() => {
    const c = new AbortController(); setPage(null); setError('');
    if(review) return () => c.abort();
    const timer=setTimeout(()=>{void client.list(new URLSearchParams({q,kind,active:'active',page:String(number),pageSize:'50'}),c.signal).then(p=>{if(!c.signal.aborted)setPage(p)}).catch(e=>{if(!c.signal.aborted){setError(errorMessage(e));if(e instanceof ApiError&&e.status===403&&e.details.permission==='Products.Read'){setSelected(new Map());denied();}}})},200);
    return()=>{clearTimeout(timer);c.abort();};
  },[client,q,kind,number,review]);
  const selectedProducts = useMemo(() => [...selected.values()],[selected]);
  const filtered = review ? selectedProducts.filter(p=>(!kind||p.data.kind===kind)&&[p.data.name,p.data.code,p.data.gtin].some(x=>x?.toLocaleLowerCase().includes(q.toLocaleLowerCase()))) : [];
  const rows = review ? filtered.slice((number-1)*50,number*50) : page?.items ?? [];
  const total = review ? filtered.length : page?.total ?? 0;
  const busy = submitting || !!progress;
  const toggle=useCallback((p:Product,checked:boolean)=>{setSelected(previous=>{const next=new Map(single?[]:previous);if(checked)next.set(p.id,p);else next.delete(p.id);return next;});},[single]);
  const columns = useMemo<ColDef<PickerRow>[]>(() => [
    {colId:'choose',headerName:'Wybór',width:80,valueGetter:p=>p.data?.chosen,cellRenderer:ProductCheck,cellRendererParams:{single,busy,choose:toggle}},
    {headerName:'Nazwa',valueGetter:p=>p.data?.data.name,flex:2,minWidth:190},
    {headerName:'Indeks / GTIN',valueGetter:p=>p.data?.data.code??p.data?.data.gtin??'bez indeksu',flex:1,minWidth:130},
    {headerName:'Typ / jednostka',valueGetter:p=>(p.data?.data.kind==='Service'?'Usługa':'Produkt')+' / '+(p.data?.data.unit??'—'),flex:1,minWidth:140},
    {headerName:'Cena '+currency,valueGetter:p=>{const price=p.data?.prices.find(x=>x.currency===currency);return price?price.amount+' '+(price.priceBasis==='Net'?'netto':'brutto'):'brak ceny';},flex:1,minWidth:130},
    {headerName:'VAT',valueGetter:p=>p.data?.data.defaultTaxCode??'dziedzicz',width:100},
  ],[busy,single,currency,toggle]);
  async function submit(confirmed=false) {
    if(busy||!selected.size)return;
    setError('');
    if(!single&&!confirmed){
      const state=current();if(!state)return;
      const byProduct=new Map<string,{id:string;name:string;ordinal:number;quantity:string|null}[]>();
      state.draft.lines.forEach((l,i)=>{if(l.sourceProductId){const list=byProduct.get(l.sourceProductId)??[];list.push({id:l.id,name:l.description??'Bez nazwy',ordinal:i+1,quantity:l.quantity});byProduct.set(l.sourceProductId,list);}});
      const repeated=selectedProducts.flatMap(p=>byProduct.has(p.id)?[{product:p,lines:byProduct.get(p.id)!}]:[]);
      if(repeated.length){setDecisions({});setDuplicates(repeated);return;}
    }
    setSubmitting(true);
    try { await apply(selectedProducts,decisions);close(); }
    catch(e){setError(productOperationMessage(e));}
    finally{setSubmitting(false);}
  }
  return <dialog ref={dialog} className="contractor-dialog product-picker-dialog" aria-label={single?'Wybierz produkt do pozycji':'Wybierz produkty'} onCancel={e=>{e.preventDefault();if(busy)cancel();else close();}}>
    <h2>{duplicates?'Powtórzenia produktów':single?'Wybierz produkt do pozycji':'Wybierz produkty'}</h2>
    {duplicates?<><p>Rozstrzygnij wszystkie powtórzenia w tym dialogu. Zwiększenie ilości zachowuje dotychczasowe dane pozycji.</p><div className="product-duplicates">{duplicates.map(({product,lines})=><fieldset key={product.id} disabled={busy}><legend>{product.data.name} · {product.data.code??'bez indeksu'}</legend><label>Sposób dodania<select aria-label={'Sposób dodania '+product.data.name} value={decisions[product.id]?.kind??''} onChange={e=>{if(e.target.value==='cancel'){setDuplicates(null);setError('Anulowano dodawanie. Faktura pozostała bez zmian.');return;}setDecisions(v=>({...v,[product.id]:{kind:e.target.value as 'new'|'increment',lineId:lines.length===1?lines[0].id:undefined}}));}}><option value="">Wybierz sposób</option><option value="increment">Zwiększ ilość wskazanej pozycji o 1</option><option value="new">Dodaj nową pozycję</option><option value="cancel">Anuluj dodawanie</option></select></label>{decisions[product.id]?.kind==='increment'&&<label>Pozycja do zwiększenia<select aria-label={'Pozycja do zwiększenia '+product.data.name} value={decisions[product.id].lineId??''} onChange={e=>setDecisions(v=>({...v,[product.id]:{kind:'increment',lineId:e.target.value}}))}><option value="">Wybierz pozycję</option>{lines.map(l=><option key={l.id} value={l.id}>{l.ordinal}. {l.name} · ilość {l.quantity??'brak'}</option>)}</select></label>}</fieldset>)}</div></>:<>
      <div className="table-toolbar"><button type="button" disabled={busy} aria-pressed={!review} onClick={()=>{setReview(false);setNumber(1);setQ('');}}>Wyniki kartoteki</button>{!single&&<button type="button" disabled={busy} aria-pressed={review} onClick={()=>{setReview(true);setNumber(1);setQ('');}}>Przejrzyj zaznaczone ({selected.size})</button>}<label>Szukaj produktów<input type="search" value={q} maxLength={200} disabled={busy} onChange={e=>{setQ(e.target.value);setNumber(1);}}/></label><label>Typ produktu<select value={kind} disabled={busy} onChange={e=>{setKind(e.target.value);setNumber(1);}}><option value="">Wszystkie</option><option value="Product">Produkty</option><option value="Service">Usługi</option></select></label></div>
      {!single&&<div><button type="button" disabled={busy||!rows.length} onClick={()=>setSelected(previous=>new Map([...previous,...rows.map(p=>[p.id,p] as const)]))}>Zaznacz stronę</button><button type="button" disabled={busy||!selected.size} onClick={()=>setSelected(new Map())}>Wyczyść zaznaczenie</button></div>}
      {!review&&!page&&!error&&<p role="status">Wczytywanie produktów…</p>}
      <div className="product-picker-grid"><AgGridReact<PickerRow> modules={[ClientSideRowModelModule,LocaleModule]} theme={themeQuartz} localeText={AG_GRID_LOCALE_PL_PL} rowData={rows.map(p=>({...p,chosen:selected.has(p.id)}))} columnDefs={columns} defaultColDef={{sortable:false,filter:false,resizable:true}} getRowId={p=>p.data.id}/></div>
      <p role="status">{review?'Zaznaczone':'Wyniki'}: {total} · Strona {number} · Wybrano {selected.size}</p><button type="button" disabled={busy||number===1} onClick={()=>setNumber(n=>n-1)}>Poprzednia strona</button><button type="button" disabled={busy||number*50>=total} onClick={()=>setNumber(n=>n+1)}>Następna strona</button>
    </>}
    {progress&&<div role="status">Rozstrzyganie produktów: {progress.done}/{progress.total}<progress aria-label="Postęp wyboru produktów" value={progress.done} max={Math.max(1,progress.total)}/></div>}
    {error&&<p role="alert">{error}</p>}
    {busy?<button type="button" onClick={cancel}>Anuluj wybór produktów</button>:<><button type="button" onClick={()=>{if(duplicates){setDuplicates(null);setError('Anulowano dodawanie. Faktura pozostała bez zmian.');}else close();}}>{duplicates?'Anuluj dodawanie':'Zamknij wybór'}</button><button type="button" disabled={!selected.size||!!duplicates&&duplicates.some(d=>!decisions[d.product.id]||decisions[d.product.id].kind==='increment'&&!decisions[d.product.id].lineId)} onClick={()=>void submit(!!duplicates)}>{duplicates?'Zastosuj rozstrzygnięcia':single?'Użyj produktu':'Dodaj wybrane'}</button></>}
  </dialog>;
}
