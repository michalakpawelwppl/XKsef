import { useMemo, useRef, useState } from 'react';
import type { GridState } from 'ag-grid-community';
import { DataTable } from '../../shared/table/DataTable';
import { formatCount } from '../../shared/formatting/polish';
import { invoiceColumns } from './invoiceColumns';
import type { Invoice, InvoiceDirection } from './Invoice';

const rowId = (invoice: Invoice) => invoice.id;

export interface InvoiceTableView { search: string; grid?: GridState }
interface Props<T extends Invoice> {
  readonly initialView?: InvoiceTableView;
  readonly onViewChange?: (view: InvoiceTableView) => void;
  readonly invoices: readonly T[];
  readonly direction: InvoiceDirection;
  readonly onReset: () => void;
  readonly onFilteredRowsChange?: (rows: readonly T[]) => void;
  readonly onPreviewInvoice?: (invoice: T) => void;
}

export function InvoiceTable<T extends Invoice>({ invoices, direction, onReset, onFilteredRowsChange, onPreviewInvoice, initialView, onViewChange }: Props<T>) {
  const columns = useMemo(() => invoiceColumns(direction), [direction]);
  const [search, setSearch] = useState(initialView?.search ?? '');
  const savedGrid = useRef(initialView?.grid);
  const [visibleCount, setVisibleCount] = useState(invoices.length);
  const [selected, setSelected] = useState<readonly T[]>([]);
  return (
    <section className="invoice-panel" aria-label="Lista faktur">
      <div className="table-toolbar">
        <label className="search-label">Szukaj w fakturach
          <input type="search" value={search} onChange={event => { setSearch(event.target.value); onViewChange?.({ search: event.target.value, grid: savedGrid.current }); }} placeholder="Numer, kontrahent, NIP…" />
        </label>
        <button className="secondary-button" onClick={onReset}>Resetuj widok</button>
        <div className="table-counts" role="status" aria-live="polite">
          <span>Widoczne: <strong data-testid="visible-count">{formatCount(visibleCount)}</strong> / {formatCount(invoices.length)}</span>
          <span>Zaznaczone: <strong data-testid="selected-count">{formatCount(selected.length)}</strong></span>
        </div>
      </div>
      {invoices.length > 0 && visibleCount === 0 && <p role="status">Brak faktur spełniających ustawione filtry. Zmień filtry lub zresetuj widok.</p>}
      <DataTable<T> initialState={initialView?.grid} onStateChange={state => { savedGrid.current = state; onViewChange?.({ search, grid: state }); }} rows={invoices} columns={columns} getRowId={rowId} label={direction === 'sales' ? 'Faktury sprzedaży' : 'Faktury zakupu'}
        searchText={search} onSelectionChange={setSelected} onVisibleCountChange={setVisibleCount} onFilteredRowsChange={onFilteredRowsChange} onResetFilters={onReset} onRowDoubleClick={onPreviewInvoice} rowDoubleClickTitle={row => row.draftId ? ['Projekt: dwuklik otwiera formularz.', row.calculationLabel].filter(Boolean).join(' ') : 'Dwuklik otwiera PDF faktury.'}  />
      <div className="table-footer">
        {invoices.some(row => row.draftId) && <span>Projekty nie są wystawionymi fakturami i nie zwiększają podsumowania sprzedaży. Data projektu oznacza planowaną datę wystawienia. Niekompletne obliczenia lub wyniki przed rabatem: {invoices.filter(row => row.draftId && row.calculationLabel).length}. Szczegóły w podpowiedzi wiersza i formularzu.</span>}
        <span>Strzałki i Tab: nawigacja · Spacja: wybór wiersza · Nagłówek: sortowanie</span>
        <span>Kwoty w walucie faktury · Puste pole oznacza brak danych</span>
      </div>
    </section>
  );
}
