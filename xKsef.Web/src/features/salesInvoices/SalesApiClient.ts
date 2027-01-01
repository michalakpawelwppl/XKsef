import { validReferenceCatalog } from '../referenceData/ReferenceCatalogClient';
import { validExemption, validVatOrigin } from '../referenceData/VatSettingsClient';
import type { ApiClient } from '../../platform/api/ApiClient';
import { ApiError } from '../../platform/api/ApiError';
import type { Calculation, Draft, Invoice, Options } from './types';
import { Exact } from './exact';
import { calculationInput, writeDraft } from './productSources';
import { readSellerSource } from '../sellerProfile/SellerProfileClient';
const root = '/api/sales-invoices';
function object(value: unknown): Record<string, unknown> {
  if (!value || typeof value !== 'object' || Array.isArray(value)) throw new ApiError(502, 'Nieprawidłowa odpowiedź API faktury.');
  return value as Record<string, unknown>;
}
function money(value: unknown) {
  const m = object(value);
  for (const key of ['net','vat','gross','vatPln']) if (m[key] !== null) {
    if (typeof m[key] !== 'string') throw new ApiError(502, 'Nieprawidłowy format dokładnej kwoty.');
    try { Exact.parse(m[key] as string); } catch { throw new ApiError(502, 'Nieprawidłowy zakres dokładnej kwoty.'); }
  }
}
function calculation(value: unknown): Calculation {
  const c = object(value);
  if (c.calculationVersion !== 'sales-v4' || typeof c.isComplete !== 'boolean' || !Array.isArray(c.lines) || !Array.isArray(c.taxSummaries) || !Array.isArray(c.issues)) throw new ApiError(502, 'Nieprawidłowa odpowiedź podglądu obliczeń.');
  money(c.totals); c.lines.forEach(money); c.taxSummaries.forEach(money);
  return c as unknown as Calculation;
}
export function readInvoice(value: unknown): Invoice {
  const v = object(value), d = object(v.draft);
  if (typeof v.id !== 'string' || typeof v.version !== 'string' || typeof v.documentStatus !== 'string' || !Array.isArray(v.allowedActions) || !Array.isArray(d.lines) || !Array.isArray(d.exchangeRates) || !d.details) throw new ApiError(502, 'Nieprawidłowy projekt faktury.');
  money(v.totals);
  return v as unknown as Invoice;
}
export class SalesApiClient {
  constructor(private readonly api: ApiClient) {}
  async options(signal?: AbortSignal): Promise<Options> {
    const r = object(await this.api.request<unknown>(`${root}/form-options`, { scope: 'tenant', signal }));
    if (!r.seller || !Array.isArray(r.series) || !Array.isArray(r.currencies) || !Array.isArray(r.taxCodes) || !Array.isArray(r.allowedActions)) throw new ApiError(502, 'Brak danych inicjalizujących formularz.');
    if (r.defaultTaxOrigin !== undefined && !validVatOrigin(r.defaultTaxOrigin)) throw new ApiError(502, 'Nieprawidłowe pochodzenie domyślnego VAT.');
    if (r.sellerSource !== undefined && r.sellerSource !== null) readSellerSource(r.sellerSource);
    if (r.referenceCatalog !== undefined) {
      try { if (!validReferenceCatalog(r.referenceCatalog as Options["referenceCatalog"] & {}) || !validExemption(r.defaultExemption) || !(r.defaultTaxCode === null || typeof r.defaultTaxCode === "string" && r.taxCodes.includes(r.defaultTaxCode))) throw new Error(); } catch { throw new ApiError(502, "Nieprawidłowy katalog formularza."); }
    }
    return r as unknown as Options;
  }
  async get(id: string, signal?: AbortSignal) { return readInvoice(await this.api.request(`${root}/${encodeURIComponent(id)}`, { scope: 'tenant', signal })); }
  async list(page: number, signal?: AbortSignal) { return await this.api.request<{ items: { id: string; updatedAt: string; gross: string | null; currency: string }[]; totalCount: number; allowedActions: { action: string; allowed: boolean }[] }>(`${root}?status=Draft&page=${page}&pageSize=50`, { scope: 'tenant', signal }); }
  async preview(draft: Draft, signal: AbortSignal) { return calculation(await this.api.request<unknown>(`${root}/preview`, { method: 'POST', body: { draft: calculationInput(draft) }, scope: 'tenant', signal })); }
  async convert(draft: Draft, lineId: string, targetBasis: string, signal: AbortSignal) {
    const r = await this.api.request<{ succeeded: boolean; message: string; line: Draft['lines'][number] | null }>(`${root}/convert-price`, { method: 'POST', body: { draft: calculationInput(draft), lineId, targetBasis }, scope: 'tenant', signal });
    if (!r || typeof r.succeeded !== 'boolean') throw new ApiError(502, 'Nieprawidłowa odpowiedź konwersji ceny.');
    if (r.succeeded && (!r.line || r.line.id !== lineId || r.line.priceBasis !== targetBasis || typeof r.line.unitPrice !== 'string')) throw new ApiError(502, 'Nieprawidłowy wynik konwersji ceny.');
    return { succeeded: r.succeeded, message: r.message, convertedLine: { ...draft.lines.find(l => l.id === lineId)!, ...r.line! } };
  }
  async create(id: string, operationId: string, data: Draft, signal: AbortSignal) {
    const r = await this.api.request<{ current: unknown; inProgress: boolean }>(root, { method: 'POST', scope: 'tenant', body: { invoiceId: id, operationId, data: writeDraft(data) }, signal });
    if (r.inProgress) throw new ApiError(202, 'Operacja trwa. Ponów sprawdzenie tym samym żądaniem.');
    return readInvoice(r.current);
  }
  async update(id: string, version: string, draft: Draft, signal: AbortSignal) { return readInvoice(await this.api.request(`${root}/${encodeURIComponent(id)}`, { method: 'PUT', body: { version, draft: writeDraft(draft) }, scope: 'tenant', signal })); }
}
