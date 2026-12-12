import { ApiError } from '../../platform/api/ApiError';
import type { ApiClient } from '../../platform/api/ApiClient';
import { SalesApiClient } from '../../features/salesInvoices/SalesApiClient';
import type { Invoice } from '../../features/salesInvoices/types';
import type { ApiInvoiceRow } from './InvoiceApiClient';
import type { InvoiceQuery } from './InvoiceApiContracts';

export function draftRow(invoice: Invoice, tenant: string, query: InvoiceQuery): ApiInvoiceRow | null {
  const d = invoice.draft, date = d.plannedIssueDate;
  if (invoice.documentStatus !== 'Draft' || query.dateKind !== 'IssueDate' || (date && (date < query.from || date > query.to))) return null;
  const canRead = invoice.allowedActions.some(a => a.action === 'read' && a.allowed);
  if (!canRead) return null;
  return { id: JSON.stringify([tenant, 'Draft', invoice.id]), draftId: invoice.id, draftCanRead: canRead, direction: 'sales', invoiceNumber: 'Projekt', ksefNumber: '',
    sellerName: d.seller?.name ?? '', sellerNip: d.seller?.identifier ?? '', buyerName: d.buyer?.name ?? null, buyerNip: d.buyer?.identifierKind === 'Nip' ? d.buyer.identifier : null,
    issueDate: date ?? '', invoicingDate: null, currency: d.currency,
    netAmount: null, vatAmount: null, grossAmount: null, vatAmountPln: null,
    netAmountExact: invoice.totals.net, vatAmountExact: invoice.totals.vat, grossAmountExact: invoice.totals.gross, vatAmountPlnExact: invoice.totals.vatPln,
    calculationLabel: [!invoice.calculationComplete && 'Niekompletne obliczenia', invoice.resultsBeforeGlobalDiscount && 'Wyniki przed rabatem globalnym'].filter(Boolean).join(' · ') };
}

export async function loadDraftRows(api: ApiClient, query: InvoiceQuery, signal: AbortSignal): Promise<ApiInvoiceRow[]> {
  if (query.direction !== 'Sales' || query.dateKind !== 'IssueDate') return [];
  const context = api.context.capture('tenant'), client = new SalesApiClient(api);
  const ids = new Set<string>(); let total: number | undefined;
  try {
    // Drain every page before the common grid sorts/filters. Never present a partially merged list.
    for (let page = 1; ; page++) {
      signal.throwIfAborted();
      const batch = await client.list(page, signal);
      if (!Number.isSafeInteger(batch.totalCount) || batch.totalCount < 0 || !Array.isArray(batch.items) || (total !== undefined && total !== batch.totalCount)) throw new Error('Lista projektów zmieniła się. Odśwież listę.');
      total = batch.totalCount;
      for (const item of batch.items) { if (ids.has(item.id)) throw new Error('Lista projektów zmieniła się. Odśwież listę.'); ids.add(item.id); }
      if (ids.size === total) break;
      if (!batch.items.length || ids.size > total) throw new Error('Niekompletna lista projektów. Odśwież listę.');
    }
    const pending = [...ids], rows: ApiInvoiceRow[] = [];
    // Existing details endpoint supplies the snapshot, partial amounts and fresh AllowedActions.
    await Promise.all(Array.from({ length: Math.min(4, pending.length) }, async () => {
      while (pending.length) {
        signal.throwIfAborted();
        const invoice = await client.get(pending.shift()!, signal);
        const row = draftRow(invoice, context.tenantId!, query); if (row) rows.push(row);
      }
    }));
    signal.throwIfAborted(); api.context.assertCurrent(context); return rows;
  } catch (e) {
    signal.throwIfAborted(); api.context.assertCurrent(context);
    if (e instanceof ApiError && e.status === 403 && e.details.permission === 'SalesInvoices.Read') return [];
    throw e;
  }
}
