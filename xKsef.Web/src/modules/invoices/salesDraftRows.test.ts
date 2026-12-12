import { expect, it, vi } from 'vitest';
import { draftRow, loadDraftRows } from './salesDraftRows';
import { newDraft } from '../../features/salesInvoices/formState';
import { ApiClient } from '../../platform/api/ApiClient';
import { RequestContext } from '../../platform/session/RequestContext';
import type { Invoice, Options } from '../../features/salesInvoices/types';
const query = { direction: 'Sales', dateKind: 'IssueDate', from: '2026-12-01', to: '2026-12-05' } as const;
const options: Options = { seller: { name: 'S', identifierKind: 'Nip', identifier: '8567346215' }, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [] };
const invoice = (id: string): Invoice => ({ id, version: 'v', revision: 1, documentStatus: 'Draft', invoiceNumber: null, calculationVersion: 'sales-v4', calculationComplete: false, resultsBeforeGlobalDiscount: true, draft: newDraft(options, '2026-12-05'), totals: { net: null, vat: null, gross: null, vatPln: null }, lineResults: [], taxSummaries: [], missingData: [], calculationIssues: [], allowedActions: [{ action: 'read', allowed: true, reasons: [] }] });
it('maps presentation-only Projekt, null financials and explicit calculation labels', () => {
  const data = invoice('1'), row = draftRow(data, 'A', query)!;
  expect(row.invoiceNumber).toBe('Projekt'); expect(data.invoiceNumber).toBeNull();
  expect(row.grossAmountExact).toBeNull(); expect(row.calculationLabel).toContain('Niekompletne'); expect(row.calculationLabel).toContain('przed rabatem');
  expect(row.id).not.toBe(draftRow(data, 'B', query)!.id);
});
it('filters planned dates, KSeF reception dates, state and AllowedActions', () => {
  expect(draftRow(invoice('1'), 'A', { ...query, to: '2026-12-04' })).toBeNull();
  expect(draftRow(invoice('1'), 'A', { ...query, dateKind: 'InvoicingDate' })).toBeNull();
  expect(draftRow({ ...invoice('1'), allowedActions: [] }, 'A', query)).toBeNull();
  expect(draftRow({ ...invoice('1'), documentStatus: 'Approved' }, 'A', query)).toBeNull();
});
it('drains multiple pages before returning the combined result and scopes every request', async () => {
  const context = new RequestContext(); context.selectTenant('A');
  const fetcher = vi.fn(async (path: RequestInfo | URL, init?: RequestInit) => {
    expect(new Headers(init?.headers).get('X-Tenant-Id')).toBe('A');
    const url = new URL(String(path), 'http://local');
    return new Response(JSON.stringify(url.pathname === '/api/sales-invoices' ? { items: [{ id: url.searchParams.get('page') }], totalCount: 2 } : invoice(url.pathname.split('/').at(-1)!)), { headers: { 'Content-Type': 'application/json' } });
  });
  const rows = await loadDraftRows(new ApiClient(context, fetcher), query, new AbortController().signal);
  expect(rows).toHaveLength(2); expect(fetcher).toHaveBeenCalledTimes(4);
});
it('rejects repeated or shifting pages instead of displaying incomplete data', async () => {
  const context = new RequestContext(); context.selectTenant('A');
  const api = new ApiClient(context, async () => new Response(JSON.stringify({ items: [{ id: '1' }], totalCount: 2 }), { headers: { 'Content-Type': 'application/json' } }));
  await expect(loadDraftRows(api, query, new AbortController().signal)).rejects.toThrow();
});
