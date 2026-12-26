import type { ApiClient } from '../../platform/api/ApiClient';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
import { emptyProduct } from '../products/ProductClient';
import type { Product, ProductWrite } from '../products/ProductClient';
import { validExemption } from '../referenceData/VatSettingsClient';
import type { ExemptionBasis } from '../referenceData/VatSettingsClient';
import { Exact, inputDecimal } from './exact';
import { MAX_LINE_QUANTITY } from './lineQuantity';
import { writeDraft } from './productSources';
import type { SelectionContext, SourceSelection, ProductCopySource, ProductSourceSnapshot } from './productSources';
import type { Draft, Line } from './types';

export interface SelectionChoice { line: Line; product: Product; kind: 'Select'|'LinkCreated'; explicitTaxCode?: string; creationIdentity?: string }
export interface RefreshChoice { line: Line; product: Pick<Product,'id'|'version'>; kind: 'Refresh'; groups: string[]; explicitTaxCode?: string }
export interface ResolveItem { lineId: string; productId: string; productVersion: string; kind: SourceSelection['kind']; groups: string[]; line: Line; explicitTaxCode?: string; creationIdentity?: string }
export interface ResolveRequest { invoiceId: string|null; invoiceVersion: string|null; currency: string; items: ResolveItem[]; priorContexts: SelectionContext[]; priorCopySources: ProductCopySource[] }
export interface ResolvedItem { proposal: Line; selection: SourceSelection; requiresTaxSelection: boolean }
export interface ResolveResponse { context: SelectionContext; items: ResolvedItem[] }
export interface AppliedSelection extends ResolvedItem { kind: 'Select'|'LinkCreated' }
export const productOperationMessage = (error:unknown) => error instanceof DOMException && error.name === 'AbortError' ? 'Anulowano wybór produktów. Nie zmieniono faktury.' : errorMessage(error);
const groups = ['Name','Identity','Vat','Exemption','Annex15','Price'];
const procedures = ['WSTO_EE','IED','TT_D','I_42','I_63','B_SPV','B_SPV_DOSTAWA','B_MPV_PROWIZJA'];
const object = (v: unknown): v is Record<string, unknown> => !!v && typeof v === 'object' && !Array.isArray(v);
const guid = (v: unknown): v is string => typeof v === 'string' && /^[a-f0-9]{8}(?:-[a-f0-9]{4}){3}-[a-f0-9]{12}$/i.test(v) && !/^0{8}-0{4}-0{4}-0{4}-0{12}$/.test(v);
const nullableString = (v: unknown) => v === null || typeof v === 'string';
const base64 = (v: unknown, length: number) => { try { return typeof v === 'string' && atob(v).length === length && btoa(atob(v)) === v; } catch { return false; } };
const decimal = (v: unknown, scale: number) => { try { return v === null || typeof v === 'string' && inputDecimal(v, scale) !== null; } catch { return false; } };
const fail = (): never => { throw new ApiError(502, 'Nieprawidłowa odpowiedź wyboru produktu. Nie zmieniono faktury.'); };
// Request-local correlation only: snapshots remain excluded from the HTTP body.
const refreshBaselines = new WeakMap<ResolveRequest, Map<string, ProductSourceSnapshot>>();
const snapshotGroups = { Name:'name', Identity:'identity', Vat:'vat', Exemption:'exemption', Annex15:'annex15', Price:'price' } as const;
const normalizedSource = (value:unknown):unknown => Array.isArray(value) ? value.map(normalizedSource) : object(value) ? Object.fromEntries(Object.keys(value).sort().filter(k=>value[k]!=null).map(k=>[k,normalizedSource(value[k])])) : value ?? null;
export function mergeRefreshSnapshot(current:ProductSourceSnapshot|null|undefined, proposed:ProductSourceSnapshot|null|undefined, mask:string[], productId:string):ProductSourceSnapshot {
  const before=readSnapshot(current,productId), after=readSnapshot(proposed,productId), merged=structuredClone(before);
  for(const [group,key] of Object.entries(snapshotGroups)) {
    if(mask.includes(group)) Object.assign(merged,{[key]:structuredClone(after[key])});
    else if(JSON.stringify(normalizedSource(before[key]))!==JSON.stringify(normalizedSource(after[key]))) return fail();
  }
  return merged;
}
export function readSnapshot(value: unknown, productId: string): ProductSourceSnapshot {
  if (!object(value) || value.format !== 1 || value.productId !== productId) return fail();
  for (const key of ['name','identity','vat','exemption','annex15','price']) if (!object(value[key]) || !base64(value[key].sourceVersion, 8)) return fail();
  const s = value as unknown as ProductSourceSnapshot, id = s.identity.value, vat = s.vat.value, ex = s.exemption.value, price = s.price.value;
  if (typeof s.name.value !== 'string' || !s.name.value.trim() || !object(id) || !object(vat) || !object(ex) || !object(price)) return fail();
  for (const key of ['code','unit','gtin','pkwiu','cn','pkob','gtu'] as const) if (!nullableString(id[key])) return fail();
  if (id.procedure !== null && !procedures.includes(id.procedure) || !nullableString(vat.productTaxCode) || !nullableString(vat.taxCode) || !['Product','User','Company','System','Explicit','None'].includes(vat.origin)
    || !['Inherit','None','Explicit'].includes(ex.mode) || !['Inherit','None','Explicit'].includes(ex.productMode) || !validExemption(ex.basis) || !nullableString(ex.referenceId)
    || !Number.isInteger(s.annex15.value) || s.annex15.value < 0 || s.annex15.value > 2 || !/^[A-Z]{3}$/.test(price.currency) || typeof price.hasEntry !== 'boolean'
    || price.hasEntry && (!decimal(price.amount,8) || price.amount === null || !['Net','Gross'].includes(price.priceBasis!)) || !price.hasEntry && (price.amount !== null || price.priceBasis !== null)) return fail();
  return s;
}
export function readSelectionResponse(value: unknown, request: ResolveRequest): ResolveResponse {
  if (!object(value) || !object(value.context) || !Array.isArray(value.items) || value.items.length !== request.items.length) return fail();
  const c = value.context as unknown as SelectionContext;
  if (!guid(c.id) || c.format !== 1 || !guid(c.tenantId) || typeof c.actorId !== 'string' || !c.actorId || c.invoiceId !== request.invoiceId || c.invoiceVersion !== request.invoiceVersion || c.currency !== request.currency
    || !Number.isSafeInteger(c.catalogSequence) || c.catalogSequence < 0 || typeof c.catalogVersion !== 'string' || typeof c.catalogIntegrity !== 'string' || ![c.companyVersion,c.userVersion].every(v => v === null || base64(v,8))) return fail();
  const expected = new Map(request.items.map(i => [i.lineId, i])), seen = new Set<string>(), steps = new Set<string>();
  for (const item of value.items) {
    if (!object(item) || !object(item.proposal) || !object(item.selection) || typeof item.requiresTaxSelection !== 'boolean') return fail();
    const r = item as unknown as ResolvedItem, line = r.proposal, s = r.selection, input = expected.get(line.id);
    if (!input || seen.has(line.id) || !guid(s.stepId) || steps.has(s.stepId) || s.contextId !== c.id || s.productId !== input.productId || s.productVersion !== input.productVersion || !base64(s.productVersion,8) || !base64(s.resultDigest,32)
      || s.kind !== input.kind || !Array.isArray(s.groups) || (input.kind === 'Refresh' ? s.groups.length !== input.groups.length || s.groups.some(g => !input.groups.includes(g)) || s.groups.includes('Vat') !== s.groups.includes('Exemption') : ![0,6].includes(s.groups.length)) || new Set(s.groups).size !== s.groups.length || s.groups.some(g => !groups.includes(g)) || (s.explicitTaxCode ?? null) !== (input.explicitTaxCode ?? null) || (s.creationIdentity ?? null) !== (input.creationIdentity ?? null)
      || line.sourceProductId !== input.productId || !nullableString(line.description) || !nullableString(line.unit) || !decimal(line.quantity,6) || !decimal(line.unitPrice,8) || !['Net','Gross'].includes(line.priceBasis) || typeof line.taxCode !== 'string') return fail();
    readSnapshot(line.productSourceSnapshot, input.productId); if ((input.kind !== 'Refresh' || input.groups.includes('Price')) && line.productSourceSnapshot!.price.value.currency !== c.currency) return fail();
    if(input.kind==='Refresh') mergeRefreshSnapshot(refreshBaselines.get(request)?.get(line.id),line.productSourceSnapshot,input.groups,input.productId);
    seen.add(line.id); steps.add(s.stepId);
  }
  return value as unknown as ResolveResponse;
}
export class ProductSelectionClient {
  constructor(private readonly api: ApiClient) {}
  async resolve(request: ResolveRequest, signal: AbortSignal) {
    if (new TextEncoder().encode(JSON.stringify(request)).length > 4_000_000) throw new ApiError(409,'Dane wyboru przekraczają limit 4 000 000 B. Zapisz bieżący dokument albo zmniejsz wybór.');
    const result = readSelectionResponse(await this.api.request('/api/sales-invoices/product-selections/resolve', { scope: 'tenant', method: 'POST', body: request, signal }), request);
    if (result.context.tenantId !== this.api.context.tenantId) return fail();
    return result;
  }
}
export function selectionRequest(draft: Draft, choices: (SelectionChoice|RefreshChoice)[], invoiceId: string|null, invoiceVersion: string|null): ResolveRequest {
  const items = choices.map((choice): ResolveItem => {
    const { line, product, kind, explicitTaxCode } = choice, creationIdentity = 'creationIdentity' in choice ? choice.creationIdentity : undefined;
    const { sourceSelection, copySourceLineId, ...values } = line;
    const clean = kind === 'Select' ? values : { ...values, sourceSelection, copySourceLineId };
    const input = writeDraft({ ...draft, productCopySources: undefined, lines: [clean] }).lines[0];
    return { lineId: line.id, productId: product.id, productVersion: product.version, kind, groups: kind === 'Refresh' ? choice.groups : [], line: input, ...(explicitTaxCode ? { explicitTaxCode } : {}), ...(creationIdentity ? { creationIdentity } : {}) };
  });
  const recipes = new Map((draft.productCopySources ?? []).map(r => [r.lineId,r])), needed = new Set<string>();
  for (const item of items) {
    let id = item.line.copySourceLineId;
    const chain = new Set<string>();
    while (id && recipes.has(id)) { if (chain.has(id)) throw new ApiError(409,'Nieprawidłowy cykl kopii pozycji.'); chain.add(id); needed.add(id); id = recipes.get(id)!.copySourceLineId; }
  }
  const priorCopySources = (draft.productCopySources ?? []).filter(r => needed.has(r.lineId));
  const used = new Set([...items.flatMap(i => i.line.sourceSelection ?? []), ...priorCopySources.flatMap(r => r.steps)].map(s => s.contextId));
  const priorContexts = (draft.productSelectionContexts ?? []).filter(c => used.has(c.id));
  if (priorContexts.length !== used.size) throw new ApiError(409,'Brakuje kontekstu źródła produktu. Nie zmieniono faktury.');
  const request = { invoiceId, invoiceVersion, currency: draft.currency, items, priorContexts, priorCopySources };
  refreshBaselines.set(request,new Map(choices.filter((choice):choice is RefreshChoice=>choice.kind==='Refresh').map(choice=>[choice.line.id,structuredClone(readSnapshot(choice.line.productSourceSnapshot,choice.product.id))])));
  return request;
}
export function pruneProductState(draft: Draft): Draft {
  const needed = new Set((draft.productCopySources?.length ? writeDraft(draft).productCopySources ?? [] : []).map(s => s.lineId));
  const sources = draft.productCopySources?.filter(s => needed.has(s.lineId));
  const used = new Set([...draft.lines.flatMap(l => l.sourceSelection ?? []), ...(sources ?? []).flatMap(s => s.steps)].map(s => s.contextId));
  return { ...draft, productCopySources: sources, productSelectionContexts: (draft.productSelectionContexts ?? []).filter(c => used.has(c.id)) };
}
const selectedFields = ['description','unit','productCode','gtin','pkwiu','cn','pkob','gtu','procedure','taxCode','taxTreatment','vatReference','taxSelectionOrigin','exemptionMode','exemptionBasis','exemptionReferenceId','exemptionReference','annex15','unitPrice','priceBasis','quantity'] as const;
export function applySelection(draft: Draft, items: AppliedSelection[], contexts: SelectionContext[]): Draft {
  if (items.some(r => r.requiresTaxSelection) || new Set(items.map(r => r.proposal.id)).size !== items.length) throw new ApiError(409,'Rozstrzygnij wymagany wybór VAT przed zastosowaniem produktów.');
  const changes = new Map(items.map(item => [item.proposal.id,item])), existing = new Set(draft.lines.map(l => l.id));
  const apply = (line: Line, item: AppliedSelection): Line => {
    const base = item.kind === 'LinkCreated' ? line : { ...line, ...Object.fromEntries(selectedFields.map(k => [k,item.proposal[k] ?? null])) } as Line;
    const { copySourceLineId, ...values } = base;
    return { ...values, ...(item.kind === 'LinkCreated' && copySourceLineId ? { copySourceLineId } : {}), sourceProductId: item.proposal.sourceProductId, productSourceSnapshot: structuredClone(item.proposal.productSourceSnapshot), sourceSelection: item.kind === 'Select' ? [structuredClone(item.selection)] : [...line.sourceSelection ?? [], structuredClone(item.selection)] };
  };
  const lines = draft.lines.map(l => changes.has(l.id) ? apply(l,changes.get(l.id)!) : l);
  for (const item of items) if (!existing.has(item.proposal.id)) lines.push(apply(item.proposal,item));
  if (lines.length > 10000) throw new ApiError(409,'Maksymalnie 10 000 pozycji faktury. Zmniejsz wybór.');
  if (lines.some(l => (l.sourceSelection?.length ?? 0) > 32)) throw new ApiError(409,'Osiągnięto limit 32 kroków źródła pozycji. Zapisz dokument przed kolejną operacją.');
  const merged = new Map([...(draft.productSelectionContexts ?? []), ...contexts].map(c => [c.id,c]));
  const next = pruneProductState({ ...draft, lines, productSelectionContexts: [...merged.values()] });
  if ((next.productSelectionContexts?.length ?? 0) > 2000 || (next.productCopySources?.length ?? 0) > 10000) throw new ApiError(409,'Osiągnięto limit kontekstów lub receptur produktu. Zapisz dokument przed kolejną operacją.');
  return next;
}
export function incrementQuantity(quantity: string|null): string {
  const next = Exact.parse(quantity ?? '0').add(Exact.parse('1')), magnitude = new Exact(next.n < 0n ? -next.n : next.n, next.d);
  if (magnitude.gt(Exact.parse(MAX_LINE_QUANTITY))) throw new ApiError(409, `Ilość po zwiększeniu wykracza poza zakres pozycji faktury od -${MAX_LINE_QUANTITY.replace('.', ',')} do ${MAX_LINE_QUANTITY.replace('.', ',')}. Wybierz dodanie nowej pozycji albo anuluj dodawanie.`);
  return inputDecimal(next.decimal(),6)!;
}
export interface SavedProductOrigin { id: string; version: string; lineIds: ReadonlySet<string> }
export function productFromLine(line: Line, currency: string, saved: SavedProductOrigin|null, rawPrice: string|null): ProductWrite {
  const form = emptyProduct(), text = (value: unknown) => typeof value === 'string' ? value : null;
  const basis = line.exemptionBasis as ExemptionBasis|null|undefined;
  form.data = { ...form.data, name: line.description ?? '', code: text(line.productCode), unit: line.unit, gtin: text(line.gtin), pkwiu: text(line.pkwiu), cn: text(line.cn), pkob: text(line.pkob), gtu: text(line.gtu), procedure: line.procedure == null ? null : procedures.indexOf(String(line.procedure)), defaultTaxCode: line.taxCode || null,
    exemptionMode: basis?.text ? 'Explicit' : line.exemptionMode === 'None' ? 'None' : 'Inherit', exemption: basis?.text ? structuredClone(basis) : null, exemptionId: basis?.text ? text(line.exemptionReferenceId) : null,
    annex15: ({ Unknown: 0, No: 1, Yes: 2 } as Record<string,number>)[String((line.annex15 as {value?: string}|undefined)?.value ?? 'Unknown')] ?? 0 };
  let price = rawPrice !== null ? rawPrice : line.unitPrice;
  if(rawPrice !== null){try{price=inputDecimal(rawPrice,8);}catch{/* Keep the actual invalid text editable in the product form. */}}
  form.prices = price !== null && price.trim() !== '' ? [{ currency, amount: price, priceBasis: line.priceBasis }] : [];
  form.createSource = saved?.lineIds.has(line.id) ? { kind: 'SavedInvoiceLine', invoiceId: saved.id, invoiceVersion: saved.version, lineId: line.id } : { kind: 'LocalLine', lineId: line.id };
  return form;
}
const same = (a: unknown,b: unknown) => JSON.stringify(a) === JSON.stringify(b);
export function consumeSavedProducts(current: Draft, sent: Draft, canonical: Draft): Draft {
  const old = new Map(sent.lines.map(l => [l.id,l])), saved = new Map(canonical.lines.map(l => [l.id,l]));
  const lines = current.lines.map(line => {
    const before = old.get(line.id), after = saved.get(line.id);
    if (!before || !after || !same(line.sourceSelection,before.sourceSelection) || line.copySourceLineId !== before.copySourceLineId) return line;
    const { sourceSelection: _steps, copySourceLineId: _copy, ...values } = line;
    const next: Line = { ...values, sourceProductId: after.sourceProductId, productSourceSnapshot: after.productSourceSnapshot };
    if (['taxCode','taxTreatment','taxSelectionOrigin','exemptionMode','exemptionReferenceId','exemptionBasis'].every(k => same(line[k],before[k]))) for (const k of ['vatReference','exemptionReference','taxSelectionOrigin'] as const) next[k] = after[k];
    return next;
  });
  return pruneProductState({ ...current, lines, ...(current.currency === sent.currency ? { currencyReference: canonical.currencyReference } : {}) });
}
