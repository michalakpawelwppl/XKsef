import { useLayoutEffect, useRef } from 'react';
import type { ICellRendererParams } from 'ag-grid-community';
import type { FormState, FormAction } from './formState';
import type { Issue } from './types';
import { lineDetailId } from './lineGridRows';
import type { LineGridRow } from './lineGridRows';

export interface LineGridContext { current: { sourceTools?: {open:(id?:string)=>void;status:(line:import('./types').Line)=>string;busy:boolean}; state: FormState; dispatch: (action: FormAction) => void; disabled: boolean; issues: Issue[]; closeDetails: (id: string) => void; revealDetails: (id: string) => void; catalog?: import('../referenceData/ReferenceCatalogClient').ReferenceCatalog | null; defaultExemption?: import('../referenceData/VatSettingsClient').ExemptionBasis | null; productTools?: import('./ProductLineEditor').ProductEditorTools } }

export function LineDetails({ data, node, api, context }: ICellRendererParams<LineGridRow, unknown, LineGridContext>) {
  const panel = useRef<HTMLDivElement>(null);
  useLayoutEffect(() => {
    const element = panel.current;
    if (!element) return;
    let frame = 0;
    const measure = () => {
      const height = Math.ceil(element.getBoundingClientRect().height);
      if (height > 0 && node.rowHeight !== height && !api.isDestroyed()) { node.setRowHeight(height); api.onRowHeightChanged(); }
      if (height > 0 && data) context.current.revealDetails(data.line.id);
    };
    // Reflow after the grid finishes its own layout; refreshing the row model
    // during that layout can leave the following rows at their previous offsets.
    const schedule = () => { cancelAnimationFrame(frame); frame = requestAnimationFrame(measure); };
    schedule();
    const observer = new ResizeObserver(schedule);
    observer.observe(element);
    return () => { observer.disconnect(); cancelAnimationFrame(frame); };
  }, [node, api]);
  if (!data || data.kind !== 'details') return null;
  const { line } = data, { disabled, issues } = context.current;
  const patch = (field: string, value: string) => {
    const { state, dispatch } = context.current;
    if (context.current.disabled) return;
    dispatch({ type: 'touchField', id: line.id, field });
    dispatch({ type: 'draft', draft: { ...state.draft, lines: state.draft.lines.map(l => l.id === line.id ? { ...l, [field]: value || null } : l) } });
  };
  const messages = (field: string) => issues.filter(i => i.path === `lines[${line.id}].${field}`).map(i => i.message).join(' ');
  const patchBasis = (field: string, value: string) => {
    const { state, dispatch } = context.current;
    if (context.current.disabled) return;
    dispatch({ type: 'draft', draft: { ...state.draft, lines: state.draft.lines.map(l => l.id === line.id ? { ...l, exemptionBasis: { ...(l.exemptionBasis as object), [field]: value }, exemptionReference: null } : l) } });
  };
  return <div ref={panel} id={lineDetailId(line.id)} className="sales-line-details" role="region" aria-label={`Szczegóły pozycji ${data.ordinal}`} data-line-id={line.id}
    onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()} onDoubleClick={e => e.stopPropagation()} onKeyDown={e => e.stopPropagation()}>
    <fieldset className="sales-line-detail-fields" disabled={disabled}>
      {['productCode','gtin','pkwiu','cn','pkob','gtu'].map(f => <label key={f}>{{productCode:'Indeks',gtin:'GTIN',pkwiu:'PKWiU',cn:'CN',pkob:'PKOB',gtu:'GTU'}[f]}<input aria-label={{productCode:'Indeks',gtin:'GTIN',pkwiu:'PKWiU',cn:'CN',pkob:'PKOB',gtu:'GTU'}[f]} value={String(line[f] ?? '')} onChange={e => patch(f, e.target.value)} aria-invalid={!!messages(f)} aria-describedby={messages(f) ? `${lineDetailId(line.id)}-${f}-error` : undefined} />{messages(f) && <small id={`${lineDetailId(line.id)}-${f}-error`}>{messages(f)}</small>}</label>)}
      <label>Procedura<select aria-label="Procedura" value={String(line.procedure ?? '')} onChange={e => patch('procedure', e.target.value)} aria-invalid={!!messages('procedure')} aria-describedby={messages('procedure') ? `${lineDetailId(line.id)}-procedure-error` : undefined}><option value="">Bez procedury</option>{['WSTO_EE','IED','TT_D','I_42','I_63','B_SPV','B_SPV_DOSTAWA','B_MPV_PROWIZJA'].map(p => <option key={p}>{p}</option>)}</select>{messages('procedure') && <small id={`${lineDetailId(line.id)}-procedure-error`}>{messages('procedure')}</small>}</label>
    </fieldset>
    {context.current.catalog && line.taxCode === 'zw' && <fieldset className="sales-line-detail-fields" disabled={disabled}>
      <label>Podstawa zwolnienia<select aria-label="Podstawa zwolnienia" value={line.exemptionMode === 'None' ? 'none' : line.exemptionMode === 'Explicit' ? String(line.exemptionReferenceId ?? 'custom') : ''} onChange={e => {
        const selected = e.target.value, basis = context.current.catalog?.exemptions.find(x => x.id === selected);
        const { state, dispatch } = context.current;
        const values = { exemptionMode: !selected ? 'Inherit' : selected === 'none' ? 'None' : 'Explicit', exemptionReferenceId: basis?.id ?? null, exemptionReference: null, exemptionBasis: basis ? { version: 1, kind: basis.kind, text: basis.text } : !selected ? context.current.defaultExemption ?? null : selected === 'custom' ? { version: 1, kind: 'PolishLaw', text: '' } : null };
        dispatch({ type: 'draft', draft: { ...state.draft, lines: state.draft.lines.map(l => l.id === line.id ? { ...l, ...values } : l) } });
      }}><option value="">Dziedzicz domyślną podstawę</option><option value="none">Świadomie bez podstawy</option><option value="custom">Własna treść</option>{context.current.catalog.exemptions.map(e => <option key={e.id} value={e.id}>{e.text}</option>)}</select></label>
      {line.exemptionBasis != null && <>
        <label>Rodzaj podstawy<select aria-label="Rodzaj podstawy" value={(line.exemptionBasis as { kind?: string }).kind ?? ''} disabled={line.exemptionMode !== 'Explicit' || !!line.exemptionReferenceId} onChange={e => patchBasis('kind', e.target.value)}><option value="PolishLaw">A — przepis ustawy</option><option value="EuDirective">B — dyrektywa</option><option value="OtherLegalBasis">C — inna podstawa</option></select></label>
        <label>Treść podstawy<input aria-label="Treść podstawy" value={(line.exemptionBasis as { text?: string }).text ?? ''} maxLength={256} readOnly={line.exemptionMode !== 'Explicit' || !!line.exemptionReferenceId} onChange={e => patchBasis('text', e.target.value)} /></label>
      </>}
    </fieldset>}
    {line.sourceProductId && context.current.sourceTools && <p><span role="status">{context.current.sourceTools.status(line)}</span> <button type="button" disabled={disabled || context.current.sourceTools.busy} onClick={() => context.current.sourceTools?.open(line.id)}>Porównaj i odśwież tę pozycję</button></p>}
    {context.current.productTools?.canRead&&<button type="button" disabled={disabled||!context.current.productTools.canWrite||context.current.productTools.busy} onClick={()=>context.current.productTools?.fromLine?.(line.id)}>Zapisz jako produkt</button>}
    <button type="button" onClick={() => context.current.closeDetails(line.id)}>Zamknij szczegóły</button>
  </div>;
}
