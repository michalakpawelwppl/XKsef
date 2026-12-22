import { useEffect, useLayoutEffect, useRef, useState } from 'react';
import { createPortal } from 'react-dom';
import type { CustomCellEditorProps } from 'ag-grid-react';
import type { Product, ProductClient } from '../products/ProductClient';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
import type { LineGridRow } from './lineGridRows';
import type { LineGridContext } from './LineDetails';

export interface ProductEditorTools { client: ProductClient; canRead: boolean; canWrite: boolean; busy: boolean; currency: string; choose: (id: string, product: Product) => void; open?: (id?: string) => void; fromLine?: (id: string) => void; denied?:()=>void; protect: (id: string, protect: boolean) => void }
export function productLabel(p: Product, currency: string) {
  const price = p.prices.find(x => x.currency === currency);
  return `${p.data.name} · ${p.data.code ?? 'bez indeksu'}${p.data.gtin ? ' · ' + p.data.gtin : ''} · ${p.data.unit ?? 'bez jednostki'} · ${p.data.kind === 'Service' ? 'Usługa' : 'Produkt'} · ${price ? price.amount + ' ' + currency + (price.priceBasis === 'Net' ? ' netto' : ' brutto') : 'brak ceny'} · VAT ${p.data.defaultTaxCode ?? 'dziedzicz'}`;
}
export function ProductLineEditor(props: CustomCellEditorProps<LineGridRow, string, LineGridContext>) {
  // The ref is stable across column definition updates and an already active native editor.
  const tools = props.context.current.productTools!, id = props.data.line.id;
  const input = useRef<HTMLInputElement>(null), listId = useRef('product-hints-' + crypto.randomUUID());
  const [items,setItems] = useState<Product[]>([]), [active,setActive] = useState(-1), [open,setOpen] = useState(true), [loading,setLoading] = useState(false), [error,setError] = useState('');
  const [position,setPosition] = useState({ top: 0, left: 0, width: 400 });
  useLayoutEffect(() => {
    // AG Grid passes the key which opened a custom editor separately from its old value.
    if(props.eventKey==='Backspace'||props.eventKey==='Delete')props.onValueChange('');
    else if(props.eventKey?.length===1)props.onValueChange(props.eventKey);
    input.current?.focus(); input.current?.select();
    const place = () => { const r = input.current?.getBoundingClientRect(); if (r) setPosition({ top: Math.min(r.bottom,window.innerHeight - 160), left: Math.max(0,Math.min(r.left,window.innerWidth - 420)), width: Math.min(640,window.innerWidth - 24) }); };
    place(); window.addEventListener('resize',place); window.addEventListener('scroll',place,true);
    return () => { window.removeEventListener('resize',place); window.removeEventListener('scroll',place,true); };
  },[]);
  useEffect(() => {
    const c = new AbortController(); setActive(-1); setItems([]); setError(''); setLoading(open);
    const timer = setTimeout(() => { if (open) void tools.client.list(new URLSearchParams({ q: String(props.value ?? '').slice(0,200), active: 'active', page: '1', pageSize: '20' }),c.signal).then(p => { if (!c.signal.aborted) { setItems(p.items); setLoading(false); } }).catch(e => { if (!c.signal.aborted) { setLoading(false); setError(errorMessage(e)); if(e instanceof ApiError&&e.status===403&&e.details.permission==='Products.Read')tools.denied?.(); } }); },200);
    return () => { clearTimeout(timer); c.abort(); };
  },[tools.client,props.value,open]);
  const choose = (product: Product) => { if (tools.busy) return; tools.protect(id,true); props.stopEditing(); tools.choose(id,product); };
  return <div className="product-line-editor" data-product-open={open} data-product-active={active >= 0}><input ref={input} aria-label="Nazwa pozycji / wyszukaj produkt" role="combobox" aria-autocomplete="list" aria-expanded={open} aria-controls={listId.current} aria-activedescendant={active >= 0 ? `${listId.current}-${active}` : undefined} value={props.value ?? ''} maxLength={512} onChange={e => { props.onValueChange(e.target.value); setOpen(true); }} onKeyDown={e => {
    if (open && ['ArrowDown','ArrowUp'].includes(e.key)) { e.preventDefault(); e.stopPropagation(); setActive(i => Math.max(0,Math.min(items.length - 1,i + (e.key === 'ArrowDown' ? 1 : -1)))); }
    else if (open && e.key === 'Enter' && active >= 0 && items[active]) { e.preventDefault(); e.stopPropagation(); choose(items[active]); }
    else if (open && e.key === 'Escape') { e.preventDefault(); e.stopPropagation(); setOpen(false); }
  }}/>{tools.open && <button type="button" aria-label="Otwórz kartotekę produktów dla pozycji" disabled={tools.busy} onPointerDown={e => { e.preventDefault(); tools.protect(id,true); }} onClick={() => { tools.protect(id,true); props.stopEditing(); tools.open?.(id); }}>…</button>}
  {open && createPortal(<div className="product-hints ag-custom-component-popup" style={{ position:'fixed',...position,zIndex:1100 }} onPointerDown={e => e.preventDefault()}>
    {loading && <p role="status">Wyszukiwanie…</p>}{error && <p role="alert">{error}</p>}{!loading && !error && !items.length && <p role="status">Brak produktów. Możesz wpisać pozycję ręcznie.</p>}
    <div role="listbox" id={listId.current} aria-label="Podpowiedzi produktów">{items.map((p,i) => <div key={p.id} id={`${listId.current}-${i}`} role="option" aria-selected={active === i} className={active === i ? 'product-hint-active' : ''} onMouseMove={() => setActive(i)} onClick={() => choose(p)}>{productLabel(p,tools.currency)}</div>)}</div>
  </div>,document.body)}</div>;
}
