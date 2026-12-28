import type { ICellRendererParams } from 'ag-grid-community';
import type { FormState } from './formState';
import type { Line } from './types';
import { lineDetailId } from './lineGridRows';
import type { LineGridRow } from './lineGridRows';

interface ActionsContext { current: { state: FormState; disabled: boolean; expanded: ReadonlySet<string>; details: (line: Line, toggle: boolean) => void; duplicate: (line: Line) => void; remove: (line: Line) => void; productTools?: { busy: boolean } } }

// Keep the renderer type stable across preview, validation and form updates.
// Replacing a button between down/up loses both the native click and its focus.
export function LineActions({ data, context }: ICellRendererParams<LineGridRow, unknown, ActionsContext>) {
  if (!data || data.kind !== 'line') return null;
  const { line } = data, current = context.current, open = current.expanded.has(line.id);
  function act(action: 'details' | 'duplicate' | 'remove') {
    const latest = context.current, value = latest.state.draft.lines.find(l => l.id === line.id);
    if (!value) return;
    if (action === 'details') { latest.details(value, true); return; }
    if (latest.disabled || action === 'duplicate' && (latest.productTools?.busy || latest.state.draft.lines.length >= 10000)) return;
    latest[action](value);
  }
  return <div className="sales-line-actions" onKeyDown={e => { if (['Enter', ' ', 'Tab'].includes(e.key)) e.stopPropagation(); }}>
    <button type="button" className="sales-icon-button" title={open ? 'Zamknij szczegóły' : 'Szczegóły'} aria-label={open ? 'Zamknij szczegóły' : 'Szczegóły'} aria-expanded={open} aria-controls={open ? lineDetailId(line.id) : undefined} onClick={() => act('details')}><img src={'/icons/chevron-' + (open ? 'up' : 'down') + '.svg'} alt="" /></button>
    <button type="button" className="sales-icon-button" title="Duplikuj pozycję" aria-label="Duplikuj pozycję" disabled={current.disabled || current.productTools?.busy || current.state.draft.lines.length >= 10000} onClick={() => act('duplicate')}><img src="/icons/copy.svg" alt="" /></button>
    <button type="button" className="sales-icon-button sales-delete-button" title="Usuń pozycję" aria-label="Usuń pozycję" disabled={current.disabled} onClick={() => act('remove')}><img src="/icons/trash.svg" alt="" /></button>
  </div>;
}
