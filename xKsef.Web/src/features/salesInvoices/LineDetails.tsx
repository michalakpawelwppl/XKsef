import { useLayoutEffect, useRef } from 'react';
import type { ICellRendererParams } from 'ag-grid-community';
import type { FormState, FormAction } from './formState';
import type { Issue } from './types';
import { lineDetailId } from './lineGridRows';
import type { LineGridRow } from './lineGridRows';

export interface LineGridContext { current: { state: FormState; dispatch: (action: FormAction) => void; disabled: boolean; issues: Issue[] } }

export function LineDetails({ data, node, api, context }: ICellRendererParams<LineGridRow, unknown, LineGridContext>) {
  const panel = useRef<HTMLDivElement>(null);
  useLayoutEffect(() => {
    const element = panel.current;
    if (!element) return;
    let frame = 0;
    const measure = () => {
      const height = Math.ceil(element.getBoundingClientRect().height);
      if (height > 0 && node.rowHeight !== height && !api.isDestroyed()) { node.setRowHeight(height); api.onRowHeightChanged(); }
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
  return <div ref={panel} id={lineDetailId(line.id)} className="sales-line-details" role="region" aria-label={`Szczegóły pozycji ${data.ordinal}`} data-line-id={line.id}
    onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()} onDoubleClick={e => e.stopPropagation()} onKeyDown={e => e.stopPropagation()}>
    <fieldset className="sales-line-detail-fields" disabled={disabled}>
      {['productCode','gtin','pkwiu','cn','pkob','gtu'].map(f => <label key={f}>{{productCode:'Indeks',gtin:'GTIN',pkwiu:'PKWiU',cn:'CN',pkob:'PKOB',gtu:'GTU'}[f]}<input aria-label={{productCode:'Indeks',gtin:'GTIN',pkwiu:'PKWiU',cn:'CN',pkob:'PKOB',gtu:'GTU'}[f]} value={String(line[f] ?? '')} onChange={e => patch(f, e.target.value)} aria-invalid={!!messages(f)} aria-describedby={messages(f) ? `${lineDetailId(line.id)}-${f}-error` : undefined} />{messages(f) && <small id={`${lineDetailId(line.id)}-${f}-error`}>{messages(f)}</small>}</label>)}
      <label>Procedura<select aria-label="Procedura" value={String(line.procedure ?? '')} onChange={e => patch('procedure', e.target.value)} aria-invalid={!!messages('procedure')} aria-describedby={messages('procedure') ? `${lineDetailId(line.id)}-procedure-error` : undefined}><option value="">Bez procedury</option>{['WSTO_EE','IED','TT_D','I_42','I_63','B_SPV','B_SPV_DOSTAWA','B_MPV_PROWIZJA'].map(p => <option key={p}>{p}</option>)}</select>{messages('procedure') && <small id={`${lineDetailId(line.id)}-procedure-error`}>{messages('procedure')}</small>}</label>
    </fieldset>
  </div>;
}
