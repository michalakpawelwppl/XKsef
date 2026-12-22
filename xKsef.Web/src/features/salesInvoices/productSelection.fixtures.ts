import { emptyLine, newDraft } from './formState';
import { emptyProduct } from '../products/ProductClient';
import type { Product } from '../products/ProductClient';
import type { SelectionContext, SourceSelection, ProductSourceSnapshot } from './productSources';
import type { Line, Invoice } from './types';
import type { ResolvedItem } from './productSelection';

export const version = 'AAAAAAAAAAE=';
export const context = (): SelectionContext => ({ id: crypto.randomUUID(), format: 1, tenantId: crypto.randomUUID(), actorId: 'actor', invoiceId: null, invoiceVersion: null, currency: 'PLN', catalogSequence: 1, catalogVersion: 'catalog', catalogIntegrity: 'integrity', companyVersion: null, userVersion: null });
export function product(): Product { const p = emptyProduct(); return { id: p.productId, data: { ...p.data, name: 'Produkt', code: 'KOD' }, prices: [{ currency: 'PLN', amount: '12.5', priceBasis: 'Gross' }], version, isActive: true }; }
export function draft() { const d = newDraft({ seller: null!, series: [], currencies: ['PLN'], taxCodes: ['23', '8', 'zw'], allowedActions: [] }, '2026-12-20'); d.lines = [{ ...emptyLine(), description: 'Ręczna', unitPrice: '8', quantity: '0.125' }]; return d; }
export function snapshot(p: Product): ProductSourceSnapshot {
  const group = <T>(value: T) => ({ sourceVersion: p.version, value });
  return { format: 1, productId: p.id, name: group(p.data.name), identity: group({ code: p.data.code, unit: p.data.unit, gtin: null, pkwiu: null, cn: null, pkob: null, gtu: null, procedure: null }), vat: group({ productTaxCode: '23', taxCode: '23', taxTreatment: null, reference: null, origin: 'Product' }), exemption: group({ productMode: 'Inherit', mode: 'None', basis: null, referenceId: null, reference: null, origin: 'Product' }), annex15: group(0), price: group({ currency: 'PLN', hasEntry: true, amount: '12.5', priceBasis: 'Gross', currencyReference: null }) };
}
export function result(line: Line, p = product(), c = context(), kind: SourceSelection['kind'] = 'Select'): ResolvedItem {
  const selection: SourceSelection = { stepId: crypto.randomUUID(), contextId: c.id, kind, productId: p.id, productVersion: p.version, groups: [], resultDigest: btoa('\0'.repeat(32)), explicitTaxCode: null, creationIdentity: kind === 'LinkCreated' ? 'identity' : null };
  return { proposal: { ...line, description: p.data.name, productCode: p.data.code, unit: null, unitPrice: '12.5', priceBasis: 'Gross' as const, taxCode: '23', quantity: line.quantity ?? '1', sourceProductId: p.id, productSourceSnapshot: snapshot(p) }, selection, requiresTaxSelection: false };
}
export function invoice(d = draft()): Invoice { return { id: crypto.randomUUID(), version: 'AAAAAAAAAAI=', draft: d, documentStatus: 'Draft', revision: 1, calculationVersion: 'sales-v4', calculationComplete: false, allowedActions: [], totals: { net: null, vat: null, gross: null, vatPln: null }, lineResults: [], taxSummaries: [], missingData: [], calculationIssues: [], invoiceNumber: null }; }
