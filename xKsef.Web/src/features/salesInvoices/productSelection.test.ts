import { describe, it, expect } from 'vitest';
import { selectionRequest, applySelection, incrementQuantity, productFromLine, readSelectionResponse } from './productSelection';
import { draft, product, context, result, invoice, version } from './productSelection.fixtures';
import { duplicateDraftLine, writeDraft } from './productSources';
import { reducer, calculationDraft } from './formState';

describe('6C selection behavior contracts', () => {
  it.each([null, '0', '-2', '0.125'])('retains explicit quantity %s and uses the resolver proposal', quantity => {
    const d = draft(); d.lines[0].quantity = quantity; const p = product(), c = context(), r = result(d.lines[0], p, c);
    const next = applySelection(d, [{ ...r, kind: 'Select' }], [c]);
    expect(next.lines[0].quantity).toBe(quantity ?? '1'); expect(next.lines[0].description).toBe('Produkt'); expect(next.lines[0].unitPrice).toBe('12.5'); expect(next.lines[0].priceBasis).toBe('Gross'); expect(next.lines[0].discount).toEqual({ kind: 'Percent', value: '0' }); expect(d.lines[0].description).toBe('Ręczna');
  });
  it('clears catalog nulls and never inserts catalog description', () => {
    const d = draft(); d.lines[0].productCode = 'stary'; const p = product(); p.data.description = 'Wyłącznie katalog'; const c = context(), r = result(d.lines[0], p, c); r.proposal.productCode = null; r.proposal.unitPrice = null; r.proposal.priceBasis = 'Net';
    const next = applySelection(d, [{ ...r, kind: 'Select' }], [c]); expect(next.lines[0].productCode).toBeNull(); expect(next.lines[0].unitPrice).toBeNull(); expect(next.lines[0].description).toBe('Produkt');
  });
  it('LinkCreated preserves every invoice value and qualification', () => {
    const d = draft(); d.lines[0].quantity = null; d.lines[0].annex15 = { value: 'Yes', confirm: true, reason: 'Własna' }; const c = context(), r = result(d.lines[0], product(), c, 'LinkCreated');
    const next = applySelection(d, [{ ...r, kind: 'LinkCreated' }], [c]); const { sourceProductId, productSourceSnapshot, sourceSelection, ...values } = next.lines[0]; expect(values).toEqual(d.lines[0]); expect(sourceProductId).toBe(r.selection.productId); expect(productSourceSnapshot).toBeDefined(); expect(sourceSelection).toHaveLength(1);
  });
  it('select replaces old instructions without mutating frozen copy recipes', () => {
    let d = draft(); const c = context(), p = product(); d = applySelection(d, [{ ...result(d.lines[0], p, c), kind: 'Select' }], [c]); d = duplicateDraftLine(d, d.lines[0]); const before = structuredClone(d.productCopySources);
    const b = product(), c2 = context(); d = applySelection(d, [{ ...result(d.lines[0], b, c2), kind: 'Select' }], [c2]); expect(d.productCopySources).toEqual(before); expect(d.lines[0].sourceSelection).toHaveLength(1); expect(d.lines[1].sourceProductId).toBe(p.id); expect(writeDraft(d).productCopySources).toHaveLength(1);
  });
  it('a fresh full Select needs no old source or unrelated graph in resolve', () => {
    let d = draft(); const p = product(), c = context(); d = applySelection(d, [{ ...result(d.lines[0], p, c), kind: 'Select' }], [c]); d = duplicateDraftLine(d, d.lines[0]);
    const next = selectionRequest(d, [{ line: d.lines[1], product: product(), kind: 'Select' }], null, null);
    expect(next.items[0].line.sourceSelection).toBeUndefined(); expect(next.items[0].line.copySourceLineId).toBeUndefined(); expect(next.priorContexts).toHaveLength(0); expect(next.priorCopySources).toHaveLength(0);
  });
  it.each([[null, '1'], ['0', '1'], ['-2', '-1'], ['0.000001', '1.000001']])('increments %s by exactly one', (q, expected) => expect(incrementQuantity(q)).toBe(expected));
  it('rejects an increment outside the decimal range', () => expect(() => incrementQuantity('79228162514264337593543950335')).toThrow());
  it('creates an independent editable prefill in document currency', () => {
    const d = draft(); d.lines[0].quantity = null; d.lines[0].exemptionBasis = { kind: 'PolishLaw', text: 'Własna' }; d.currency = 'EUR'; const form = productFromLine(d.lines[0], d.currency, null, null);
    expect(form.data.name).toBe('Ręczna'); expect(form.data.description).toBeNull(); expect(form.data.code).toBeNull(); expect(form.prices).toEqual([{ currency: 'EUR', amount: '8', priceBasis: 'Net' }]); expect(form.createSource).toEqual({ kind: 'LocalLine', lineId: d.lines[0].id }); expect(form.data.exemptionMode).toBe('Explicit'); form.data.name = 'Inna'; expect(d.lines[0].description).toBe('Ręczna');
  });
  it('uses SavedInvoiceLine only for a line present in the last server image', () => {
    const d = draft(), id = crypto.randomUUID(); const form = productFromLine(d.lines[0], 'PLN', { id, version, lineIds: new Set([d.lines[0].id]) }, null); expect(form.createSource).toEqual({ kind: 'SavedInvoiceLine', invoiceId: id, invoiceVersion: version, lineId: d.lines[0].id });
    expect(productFromLine(d.lines[0], 'PLN', { id, version, lineIds: new Set() }, null).createSource?.kind).toBe('LocalLine');
  });
  it('retains malformed raw price in prefill instead of the previous parsed money', () => { const d = draft(); expect(productFromLine(d.lines[0], 'PLN', null, 'bad').prices[0].amount).toBe('bad'); });
  it('rejects missing and duplicate results before applying anything', () => {
    const d = draft(), p = product(), c = context(), r = result(d.lines[0], p, c), req = selectionRequest(d, [{ line: d.lines[0], product: p, kind: 'Select' }], null, null);
    expect(() => readSelectionResponse({ context: c, items: [] }, req)).toThrow(); expect(() => readSelectionResponse({ context: c, items: [r, r] }, req)).toThrow(); expect(readSelectionResponse({ context: c, items: [r] }, req).items).toHaveLength(1);
  });
  it('checks the response against its actual product and context', () => { const d = draft(), p = product(), c = context(), r = result(d.lines[0], p, c), req = selectionRequest(d, [{ line: d.lines[0], product: p, kind: 'Select' }], null, null); expect(() => readSelectionResponse({ context: c, items: [{ ...r, selection: { ...r.selection, productId: crypto.randomUUID() } }] }, req)).toThrow(); });
  it('Select clears even unchanged parsed price raw and retains unrelated invalid text', () => {
    const d = draft(); d.lines[0].unitPrice = '12.5'; let s = reducer(null, { type: 'load', draft: d }); s = reducer(s, { type: 'number', id: d.lines[0].id, field: 'unitPrice', text: 'bad', scale: 8 }); s = reducer(s, { type: 'number', id: d.lines[0].id, field: 'quantity', text: 'bad', scale: 6 }); const c = context(), r = result(d.lines[0], product(), c);
    s = reducer(s, { type: 'productStart', operationId: 'selection' }); const next = reducer(s, { type: 'productSelection', expectedRevision: s.revision, expectedVersion: s.version, documentKey: s.documentKey, operationId: 'selection', items: [{ ...r, kind: 'Select' }], contexts: [c] }); expect(next.raw[d.lines[0].id + '.unitPrice']).toBeUndefined(); expect(next.invalid[d.lines[0].id + '.unitPrice']).toBeUndefined(); expect(next.raw[d.lines[0].id + '.quantity']).toBe('bad'); expect(calculationDraft(next).lines[0].quantity).toBeNull(); expect(next.revision).toBe(s.revision + 1);
  });
  it('rejects a stale reducer operation without a partial mutation', () => {
    const d = draft(), s = reducer(null, { type: 'load', draft: d }), c = context(); expect(reducer(s, { type: 'productSelection', expectedRevision: s.revision + 1, expectedVersion: s.version, documentKey: s.documentKey, operationId: 'selection', items: [{ ...result(d.lines[0], product(), c), kind: 'Select' }], contexts: [c] })).toBe(s);
  });
  it('consumes commands after late save and preserves a newer manual value', () => {
    const d = draft(), c = context(); const selected = applySelection(d, [{ ...result(d.lines[0], product(), c), kind: 'Select' }], [c]); let s = reducer(null, { type: 'load', draft: selected }); const sent = structuredClone(selected); s = reducer(s, { type: 'draft', draft: { ...s.draft, lines: s.draft.lines.map(l => ({ ...l, description: 'Nowsza' })) } }); const canonical = structuredClone(sent); delete canonical.lines[0].sourceSelection; delete canonical.productSelectionContexts;
    const next = reducer(s, { type: 'saved', invoice: invoice(canonical), revision: 0, sentDraft: sent }); expect(next.draft.lines[0].description).toBe('Nowsza'); expect(next.draft.lines[0].sourceSelection).toBeUndefined(); expect(next.draft.productSelectionContexts ?? []).toHaveLength(0); expect(next.revision).toBe(1); expect(next.savedRevision).toBe(0); expect(next.version).toBe('AAAAAAAAAAI=');
  });
});
