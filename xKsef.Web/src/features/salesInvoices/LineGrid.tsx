import { useMemo, useRef, useEffect, useState } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { ClientSideRowModelModule, ClientSideRowModelApiModule, ScrollApiModule, EventApiModule, DateEditorModule, TextEditorModule, SelectEditorModule, CustomEditorModule, RenderApiModule, RowApiModule, LocaleModule, CellStyleModule, themeQuartz } from 'ag-grid-community';
import type { ColDef, ValueSetterParams, GridApi, CellPosition } from 'ag-grid-community';
import { AG_GRID_LOCALE_PL_PL } from '@ag-grid-community/locale';
import type { FormState, FormAction } from './formState';
import type { Basis, Line, LineResult, Issue } from './types';
import { inputDecimal } from './exact';
import { displayInput, displayMoney } from './format';
import { LineDetails } from './LineDetails';
import { useLineGridLayout } from './useLineGridLayout';
import { lineGridRows, lineDetailId } from './lineGridRows';
import type { LineGridRow } from './lineGridRows';
import { ProductLineEditor } from './ProductLineEditor';
import type { ProductEditorTools } from './ProductLineEditor';
const modules = [ClientSideRowModelModule, ClientSideRowModelApiModule, ScrollApiModule, EventApiModule, DateEditorModule, TextEditorModule, SelectEditorModule, CustomEditorModule, RenderApiModule, RowApiModule, LocaleModule, CellStyleModule];
const theme = themeQuartz.withParams({ accentColor: '#245ca0', backgroundColor: '#ffffff', foregroundColor: '#21334b', headerBackgroundColor: '#f4f7fb', borderColor: '#dce4ed', fontFamily: 'Segoe UI, system-ui, sans-serif', fontSize: 13, spacing: 5 });
interface Props { sourceTools?: {open:(id?:string)=>void;status:(line:Line)=>string;busy:boolean}; state: FormState; dispatch: (action: FormAction) => void; disabled: boolean; results: LineResult[]; issues: Issue[]; taxCodes: string[]; catalog?: import('../referenceData/ReferenceCatalogClient').ReferenceCatalog | null; defaultExemption?: import('../referenceData/VatSettingsClient').ExemptionBasis | null; convert: (id: string, basis: Basis) => void; duplicate: (line: Line) => void; remove: (line: Line) => void; add: () => void; grid: { current: GridApi<LineGridRow> | null }; productTools?: ProductEditorTools }
export function LineGrid({ sourceTools, state, dispatch, disabled, results, issues, taxCodes, catalog, defaultExemption, convert, duplicate, remove, grid, productTools }: Props) {
  const { container, overflow, onReady } = useLineGridLayout(grid);
  const [expanded, setExpanded] = useState<ReadonlySet<string>>(() => new Set());
  const reveal = useRef<string | null>(null);
  const rows = useMemo(() => lineGridRows(state.draft.lines, expanded), [state.draft.lines, expanded, disabled, issues]);
  const positions = useMemo(() => new Map(rows.flatMap((r, index) => r.kind === 'line' ? [[r.line.id, index] as const] : [])), [rows]);
  const context = useRef({ state, dispatch, disabled, issues, closeDetails, revealDetails, catalog, defaultExemption, productTools, sourceTools });
  context.current = { state, dispatch, disabled, issues, closeDetails, revealDetails, catalog, defaultExemption, productTools, sourceTools };
  function revealDetails(id: string) {
    const api = grid.current;
    if (reveal.current !== id || !api || api.isDestroyed()) return;
    const node = api.getRowNode(lineDetailId(id));
    if (node) { api.ensureNodeVisible(node, 'bottom'); reveal.current = null; }
  }
  function closeDetails(id: string) {
    setExpanded(previous => { const next = new Set(previous); next.delete(id); return next; });
  }
  useEffect(() => {
    // Bring a virtualized details row into view so its renderer can measure it.
    // LineDetails then reveals it again using the measured height.
    let frame = requestAnimationFrame(() => {
      frame = requestAnimationFrame(() => {
        const id = reveal.current, api = grid.current;
        if (!id || !api || api.isDestroyed()) return;
        const node = api.getRowNode(lineDetailId(id));
        if (node) api.ensureNodeVisible(node, 'bottom');
      });
    });
    return () => cancelAnimationFrame(frame);
  }, [rows, grid]);
  useEffect(() => {
    const ids = new Set(state.draft.lines.map(l => l.id));
    setExpanded(previous => [...previous].some(id => !ids.has(id)) ? new Set([...previous].filter(id => ids.has(id))) : previous);
  }, [state.draft.lines]);
  function details(line: Line, toggle = false) {
    if (!toggle && expanded.has(line.id)) return;
    reveal.current = !toggle || !expanded.has(line.id) ? line.id : null;
    setExpanded(previous => {
      if (!toggle && previous.has(line.id)) return previous;
      const next = new Set(previous);
      if (toggle && next.has(line.id)) next.delete(line.id); else next.add(line.id);
      return next;
    });
  }
  const focused = useRef<{ id: string; col: string } | null>(null);
  const restoreKeyboardFocus = useRef(false);
  function prune(id: string) { queueMicrotask(() => dispatch({ type: 'pruneAutomatic', id })); }
  const count = useRef(state.draft.lines.length);
  useEffect(() => {
    let timer: ReturnType<typeof setTimeout> | undefined;
    if (state.draft.lines.length < count.current && restoreKeyboardFocus.current && state.draft.lines.length) {
      const cell = grid.current?.getFocusedCell();
      const index = Math.min(cell?.rowIndex ?? 0, rows.length - 1);
      const row = rows[index];
      grid.current?.setFocusedCell(row.kind === 'details' ? index - 1 : index, cell?.column.getColId() ?? 'description');
    }
    restoreKeyboardFocus.current = false;
    if (state.draft.lines.length > count.current && grid.current) {
      const i = positions.get(state.draft.lines.at(-1)!.id)!;
      timer = setTimeout(() => { grid.current?.ensureIndexVisible(i); grid.current?.setFocusedCell(i, 'description'); grid.current?.startEditingCell({ rowIndex: i, colKey: 'description' }); }, 0);
    }
    count.current = state.draft.lines.length;
    return () => clearTimeout(timer);
  }, [state.draft.lines.length, grid]);
  const columns = useMemo<ColDef<LineGridRow>[]>(() => {
    const text = (field: string, headerName: string, width: number): ColDef<LineGridRow> => ({ colId: field, headerName, width, editable: p => !disabled && p.data?.kind === 'line', cellDataType: false, valueGetter: p => p.data?.line[field], cellClassRules: { 'sales-cell-error': p => issues.some(i => i.path.startsWith(`lines[${p.data?.line.id}].${field}`)) } });
    const number = (field: 'quantity' | 'unitPrice' | 'discount', title: string): ColDef<LineGridRow> => ({ ...text(field, title, 145), valueFormatter: p => displayInput(p.value, field === 'unitPrice' ? 2 : 0), valueGetter: p => {
      const line = p.data?.line;
      return line ? state.raw[`${line.id}.${field}`] ?? (field === 'discount' ? (line.discount === null ? '0' : line.discount.value) : line[field]) ?? '' : '';
    }, cellClassRules: { 'sales-cell-error': p => !!p.data && (!!state.invalid[`${p.data.line.id}.${field}`] || issues.some(i => i.path.startsWith(`lines[${p.data?.line.id}].${field}`))) } });
    return [
      { colId: 'ordinal', headerName: 'Lp.', width: 65, valueGetter: p => p.data?.kind === 'line' ? p.data.ordinal : '', pinned: 'left' },
      { ...text('description', 'Nazwa', 250), pinned: 'left', ...(productTools?.canRead ? { cellEditor:ProductLineEditor,suppressKeyboardEvent:p => {
        if(p.editing&&p.event.key==='F2')return true;
        const editor=p.event.target instanceof Element?p.event.target.closest<HTMLElement>('.product-line-editor'):null;
        return !!p.editing && !!editor && editor.dataset.productOpen==='true'&&(['ArrowDown','ArrowUp','Escape'].includes(p.event.key)||p.event.key==='Enter'&&editor.dataset.productActive==='true');
      } } : {}) }, text('unit', 'Jednostka', 100), number('quantity', 'Ilość'), number('unitPrice', 'Cena'),
      { ...text('priceBasis', 'Typ ceny', 115), cellEditor: 'agSelectCellEditor', cellEditorParams: { values: ['Net', 'Gross'] }, valueFormatter: p => p.value === 'Gross' ? 'Brutto' : 'Netto' },
      { ...text('taxCode', 'VAT', 110), cellEditor: 'agSelectCellEditor', cellEditorParams: (p: { data?: LineGridRow }) => ({ values: p.data && !taxCodes.includes(p.data.line.taxCode) ? [p.data.line.taxCode, ...taxCodes] : taxCodes }) },
      { ...text('discountKind', 'Rodzaj rabatu', 145), valueGetter: p => p.data?.line.discount?.kind ?? 'Percent', cellEditor: 'agSelectCellEditor', cellEditorParams: { values: ['Percent', 'Amount', 'UnitAmount'] }, valueFormatter: p => ({ Percent: '%', Amount: 'Kwota pozycji', UnitAmount: 'Kwota/jedn.' })[p.value as 'Percent'] },
      { ...number('discount', 'Rabat'), valueFormatter: p => displayInput(p.value) },
      ...(['net', 'vat', 'gross'] as const).map((field, i): ColDef<LineGridRow> => ({ colId: field, headerName: ['Netto', 'VAT kwota', 'Brutto'][i], width: 130, valueGetter: p => displayMoney(results.find(x => x.id === p.data?.line.id)?.[field]) })),
      ...(state.draft.saleDateMode === 'PerLine' ? [{ ...text('saleDate', 'Data sprzedaży', 150), cellEditor: 'agDateStringCellEditor' }] : []),
      {
        colId: 'details', headerName: 'Operacje', width: 120, pinned: 'right',
        suppressKeyboardEvent: p => p.event.target instanceof Element && !!p.event.target.closest('button') && ['Tab', 'Enter', ' '].includes(p.event.key),
        cellRenderer: (p: { data?: LineGridRow }) => {
          if (!p.data || p.data.kind !== 'line') return null;
          const line = p.data.line, open = expanded.has(line.id);
          return <div className="sales-line-actions" onKeyDown={e => { if (['Enter', ' ', 'Tab'].includes(e.key)) e.stopPropagation(); }}>
            <button type="button" className="sales-icon-button" title={open ? 'Zamknij szczegóły' : 'Szczegóły'} aria-label={open ? 'Zamknij szczegóły' : 'Szczegóły'} aria-expanded={open} aria-controls={open ? lineDetailId(line.id) : undefined} onClick={() => details(line, true)}><img src={'/icons/chevron-' + (open ? 'up' : 'down') + '.svg'} alt="" /></button>
            <button type="button" className="sales-icon-button" title="Duplikuj pozycję" aria-label="Duplikuj pozycję" disabled={disabled || productTools?.busy || state.draft.lines.length >= 10000} onClick={() => duplicate(line)}><img src="/icons/copy.svg" alt="" /></button>
            <button type="button" className="sales-icon-button sales-delete-button" title="Usuń pozycję" aria-label="Usuń pozycję" disabled={disabled} onClick={() => remove(line)}><img src="/icons/trash.svg" alt="" /></button>
          </div>;
        },
      },
    ];
  }, [disabled, state, taxCodes, results, issues, expanded, duplicate, remove, productTools]);
  // valueSetter commits synchronously into the form reducer. Returning false
  // keeps row ownership in React instead of letting the grid mutate our data.
  function edit(e: ValueSetterParams<LineGridRow>) {
    if (disabled || e.data.kind !== 'line') return;
    const line = e.data.line, field = e.column.getColId(), value = String(e.newValue ?? '');
    dispatch({ type: 'touchField', id: line.id, field });
    if (value !== '') dispatch({ type: 'touchLine', id: line.id });
    if (field === 'priceBasis') { convert(line.id, value as Basis); return; }
    if (field === 'taxCode' && value !== line.taxCode) {
      if (!taxCodes.includes(value)) return;
      dispatch({ type: 'draft', draft: { ...state.draft, lines: state.draft.lines.map(l => l.id === line.id ? { ...l, taxCode: value, taxSelectionOrigin: 'Explicit', vatReference: null, exemptionMode: 'Inherit', exemptionReferenceId: null, exemptionReference: null, exemptionBasis: value === 'zw' ? defaultExemption ?? null : null, taxTreatment: null } : l) } }); return;
    }
    if (field === 'quantity' || field === 'unitPrice' || field === 'discount') {
      dispatch({ type: 'number', id: line.id, field, text: value, scale: field === 'quantity' ? 6 : field === 'unitPrice' || line.discount?.kind === 'UnitAmount' ? 8 : line.discount?.kind === 'Amount' ? 2 : 4 }); return;
    }
    dispatch({ type: 'draft', draft: { ...state.draft, lines: state.draft.lines.map(l => l.id !== line.id ? l : field === 'discountKind' ? { ...l, discount: { kind: value as 'Percent', value: l.discount?.value ?? null } } : { ...l, [field]: value || null }) } });
  }
  function skipDetails(next: CellPosition | null, backwards: boolean): CellPosition | null {
    if (!next) return next;
    let index = next.rowIndex;
    while (rows[index]?.kind === 'details') index += backwards ? -1 : 1;
    return index >= 0 && index < rows.length ? { ...next, rowIndex: index } : null;
  }
  function editedLine(target: EventTarget): string | null {
    if (!(target instanceof HTMLInputElement) || target.value === '') return null;
    return target.closest('.sales-line-details')?.getAttribute('data-line-id') ?? focused.current?.id ?? null;
  }
  return <div className="sales-line-area"><div ref={container} className="sales-line-grid" aria-label="Pozycje faktury" onDoubleClickCapture={e => {
    const target = e.target;
    if (!(target instanceof Element) || !target.closest('.ag-cell') || target.closest('button, a, [role="button"], .sales-line-details, .ag-cell[col-id="details"]')) return;
    const line = state.draft.lines.find(l => l.id === target.closest('.ag-row')?.getAttribute('row-id'));
    if (line) details(line);
  }} onChange={e => {
    // Controlled editors must publish their value before tracking can rerender columns.
    const id = editedLine(e.target);
    if (id) dispatch({ type: 'touchLine', id });
  }} onInput={e => {
    // Native AG Grid inputs do not all participate in React's change event plugin.
    // Capture identity now, but finish the input event before updating form state.
    const id = editedLine(e.target);
    if (id) queueMicrotask(() => dispatch({ type: 'touchLine', id }));
  }} onBlurCapture={e => {
    const from = (e.target as HTMLElement).closest('.ag-cell'), to = e.relatedTarget instanceof HTMLElement ? e.relatedTarget.closest('.ag-cell') : null;
    const toPanel = e.relatedTarget instanceof HTMLElement ? e.relatedTarget.closest('.sales-line-details') : null;
    if (toPanel?.getAttribute('data-line-id') === focused.current?.id) return;
    if (from && from !== to && focused.current) prune(focused.current.id);
  }} onKeyDownCapture={e => {
    const target = e.target;
    if (!(target instanceof HTMLElement)) return;
    const panel = target.closest('.sales-line-details');
    if (panel && e.key === 'Tab') {
      const controls = [...panel.querySelectorAll<HTMLElement>('input, select, button')];
      if (e.shiftKey && target === controls[0] || !e.shiftKey && target === controls.at(-1)) {
        const index = positions.get(panel.getAttribute('data-line-id')!);
        if (index != null) {
          e.preventDefault(); e.stopPropagation();
          if (e.shiftKey) { grid.current?.setFocusedCell(index, 'details'); document.querySelector<HTMLElement>(`.sales-line-grid .ag-row[row-id="${rows[index].line.id}"] .sales-line-actions button:last-child`)?.focus(); }
          else if (index + 2 < rows.length) { grid.current?.ensureIndexVisible(index + 2); grid.current?.setFocusedCell(index + 2, 'description'); }
          else e.currentTarget.closest('section')?.querySelector<HTMLElement>('.sales-add-line')?.focus();
        }
      }
      return;
    }
    if (panel) return;
    if (e.key === 'Tab' && !e.shiftKey && !disabled && target.matches('.sales-line-actions button:last-child')) {
      const id = target.closest('.ag-row')?.getAttribute('row-id'), index = id ? positions.get(id) : undefined;
      if (id && index != null && expanded.has(id)) {
        e.preventDefault(); e.stopPropagation(); grid.current?.ensureIndexVisible(index + 1);
        const container = e.currentTarget;
        requestAnimationFrame(() => container.querySelector<HTMLInputElement>(`#${lineDetailId(id)} input`)?.focus());
        return;
      }
    }
    if (e.key === 'Tab' && !e.shiftKey && target.matches('.ag-cell[col-id="details"]')) {
      const button = target.querySelector<HTMLButtonElement>('button');
      if (button) { e.preventDefault(); e.stopPropagation(); button.focus(); return; }
    }
    const cell = grid.current?.getFocusedCell(), line = state.draft.lines.at(-1), last = state.draft.saleDateMode === 'PerLine' ? 'saleDate' : 'discount';
    const row = cell ? rows[cell.rowIndex] : null;
    if (e.key === 'Tab' && cell && row?.kind === 'line' && state.automaticEmpty?.includes(row.line.id)) restoreKeyboardFocus.current = true;
    if (e.key === 'Tab' && !e.shiftKey && !disabled && row?.kind === 'line' && row.line.id === line?.id && cell?.column.getColId() === last && line?.description && line.quantity && line.unitPrice !== null && (!line.discount || line.discount.value !== null) && state.draft.lines.length < 10000) {
      if (last === 'discount' && target instanceof HTMLInputElement) { try { if (inputDecimal(target.value, line.discount?.kind === 'Amount' ? 2 : line.discount?.kind === 'UnitAmount' ? 8 : 4) === null) return; } catch { return; } }
      e.preventDefault(); e.stopPropagation(); grid.current?.stopEditing(); dispatch({ type: 'add', automatic: true });
    }
  }}><AgGridReact<LineGridRow> modules={modules} theme={theme} localeText={AG_GRID_LOCALE_PL_PL} rowData={rows} columnDefs={columns}
    alwaysShowHorizontalScroll={overflow} scrollbarWidth={16} context={context} isFullWidthRow={p => p.rowNode.data?.kind === 'details'} fullWidthCellRenderer={LineDetails}
    getRowHeight={p => p.data?.kind === 'details' ? 180 : undefined}
    navigateToNextCell={p => skipDetails(p.nextCellPosition, p.key === 'ArrowUp')}
    tabToNextCell={p => skipDetails(p.nextCellPosition, p.backwards) ?? false}
    defaultColDef={{ sortable: false, filter: false, resizable: true, suppressMovable: true, valueSetter: p => { edit(p); return false; } }} stopEditingWhenCellsLoseFocus getRowId={p => p.data.id}
    onGridReady={e => { grid.current = e.api; onReady(); }}
    onCellFocused={e => {
      const row = e.rowIndex == null ? null : rows[e.rowIndex];
      const next = row?.kind !== 'line' || !e.column ? null : { id: row.line.id, col: typeof e.column === 'string' ? e.column : e.column.getColId() };
      if (focused.current && (focused.current.id !== next?.id || focused.current.col !== next?.col)) prune(focused.current.id);
      focused.current = next;
    }}
    />
  </div>
    {overflow && <p className="sales-line-scroll-hint"><span aria-hidden="true">↔</span> Przewiń poziomo, aby zobaczyć pozostałe kolumny</p>}
  </div>;
}
