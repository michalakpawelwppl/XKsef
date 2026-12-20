import { describe, expect, it } from 'vitest';
import { calculationInput, duplicateDraftLine, writeDraft } from './productSources';
import { calculate } from './calculator';
import type { ProductSourceSnapshot, SourceSelection } from './productSources';
import { emptyLine, newDraft } from './formState';

describe('independent product source copies', () => {
  const productA = crypto.randomUUID(), productB = crypto.randomUUID();
  const step = (productId = productA): SourceSelection => ({ stepId: crypto.randomUUID(), contextId: crypto.randomUUID(), productId, productVersion: 'AAAAAAAAAAE=', kind: 'Select', groups: [], resultDigest: 'A'.repeat(43) + '=' });
  function selected() {
    const draft = newDraft({ seller: null!, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [] }, '2026-12-19');
    const selection = step(); draft.productSelectionContexts = [{ id: selection.contextId } as never];
    draft.lines = [{ ...emptyLine(), description: 'Captured A', quantity: '0.125', unitPrice: '12.12345678', sourceProductId: productA, productSourceSnapshot: { format: 1, productId: productA, name: { sourceVersion: 'AAAAAAAAAAE=', value: 'A' } } as ProductSourceSnapshot, sourceSelection: [selection] }];
    return draft;
  }
  it('retains the captured A recipe after the original selects B', () => {
    const draft = selected(), copied = duplicateDraftLine(draft, draft.lines[0]);
    copied.lines[0] = { ...copied.lines[0], sourceProductId: productB, description: 'B', sourceSelection: [step(productB)] };
    const input = writeDraft(copied), copy = input.lines[1];
    const recipe = input.productCopySources?.find(s => s.lineId === copy.copySourceLineId);
    expect(recipe?.steps.map(s => s.productId)).toEqual([productA]);
    expect(copy.description).toBe('Captured A'); expect(copy.quantity).toBe('0.125'); expect(copy.unitPrice).toBe('12.12345678');
  });
  it('keeps the recipe independent of repeated copies and later local edits', () => {
    const draft = selected(), first = duplicateDraftLine(draft, draft.lines[0]), second = duplicateDraftLine(first, first.lines[1]);
    second.lines[0] = { ...second.lines[0], sourceProductId: productB, sourceSelection: [step(productB)] };
    second.lines[1].description = 'Edited first copy';
    const input = writeDraft(second), last = input.lines[2], recipe = input.productCopySources?.find(s => s.lineId === last.copySourceLineId);
    expect(recipe?.steps[0].productId).toBe(productA); expect(last.description).toBe('Captured A'); expect(last.quantity).toBe('0.125');
  });
  it('drops a valid recipe after the original and every dependent copy are removed', () => {
    const draft = selected(), copied = duplicateDraftLine(draft, draft.lines[0]); copied.lines = [emptyLine()];
    expect(writeDraft(copied).productCopySources ?? []).toHaveLength(0);
  });
  it('keeps a recipe until the last dependent copy is removed', () => {
    const draft = selected(), first = duplicateDraftLine(draft, draft.lines[0]), second = duplicateDraftLine(first, first.lines[1]);
    second.lines = [second.lines[2]]; const input = writeDraft(second);
    expect(input.productCopySources?.find(s => s.lineId === input.lines[0].copySourceLineId)?.steps[0].productId).toBe(productA);
    second.lines = [emptyLine()]; expect(writeDraft(second).productCopySources ?? []).toHaveLength(0);
  });
  it('retains malformed unused recipes for authoritative validation', () => {
    const draft = selected(); draft.lines = [emptyLine()]; draft.productCopySources = [{ lineId: crypto.randomUUID(), steps: [null as never] }];
    expect(writeDraft(draft).productCopySources?.[0].steps).toEqual([null]);
  });
  it('discards obsolete copy history when the user repeatedly replaces temporary copies', () => {
    let draft = selected();
    for (let i = 0; i < 50; i++) {
      draft.lines = [draft.lines[0]]; draft = duplicateDraftLine(draft, draft.lines[0]);
      expect(draft.productCopySources).toHaveLength(1);
      expect(writeDraft(draft).productCopySources?.[0].steps[0].productId).toBe(productA);
    }
  });
  it('shares an immutable recipe only while the captured source state stays identical', () => {
    const draft = selected(), first = duplicateDraftLine(draft, draft.lines[0]); first.lines[0].description = 'Later manual description';
    const second = duplicateDraftLine(first, first.lines[0]); expect(second.productCopySources).toHaveLength(1);
    expect(second.lines[1].copySourceLineId).toBe(second.lines[2].copySourceLineId); expect(second.lines[1].description).toBe('Captured A'); expect(second.lines[2].description).toBe('Later manual description');
    second.lines[0].sourceSelection = [step(productB)];
    const third = duplicateDraftLine(second, second.lines[0]); expect(third.productCopySources).toHaveLength(2); expect(third.lines[3].copySourceLineId).not.toBe(third.lines[1].copySourceLineId);
  });
  it('omits only exact server defaults for copy transport and retains audit and malformed values', () => {
    const draft = selected(); draft.lines[0].priceBasis = 'Net'; draft.lines[0].annex15 = { value: 'Unknown', confirm: false };
    const copied = duplicateDraftLine(draft, draft.lines[0]), before = structuredClone(copied), plain = writeDraft(copied);
    expect(plain.lines[0]).not.toHaveProperty('priceBasis'); expect(plain.lines[0]).not.toHaveProperty('annex15'); expect(copied).toEqual(before);
    expect(calculationInput(copied).lines[0].priceBasis).toBe('Net'); expect(calculationInput(copied).lines[0].annex15).toEqual(copied.lines[0].annex15);
    expect(calculate(calculationInput(copied))).toEqual(calculate(copied));
    copied.lines[0].priceBasis = null as never; copied.lines[0].annex15 = { value: 'Unknown', confirm: true, reason: 'User audit evidence' };
    copied.lines[1].priceBasis = 'Gross'; copied.lines[1].annex15 = { value: null as never, confirm: false };
    const kept = writeDraft(copied); expect(kept.lines[0].priceBasis).toBeNull(); expect(kept.lines[0].annex15).toEqual(copied.lines[0].annex15);
    expect(kept.lines[1].priceBasis).toBe('Gross'); expect(kept.lines[1].annex15).toEqual(copied.lines[1].annex15);
  });
  it('preserves the source draft and all earlier recipe values when a copied line is refreshed', () => {
    const draft = selected(), before = structuredClone(draft), first = duplicateDraftLine(draft, draft.lines[0]);
    const earlier = structuredClone(first.productCopySources);
    first.lines[1].sourceSelection = [{ ...step(), kind: 'Refresh', groups: ['Name'] }];
    const second = duplicateDraftLine(first, first.lines[1]); first.lines[1].sourceSelection![0].productVersion = 'AAAAAAAAAAI=';
    expect(draft).toEqual(before); expect(second.productCopySources?.slice(0, earlier?.length)).toEqual(earlier);
    const last = second.lines.at(-1)!; const recipe = second.productCopySources?.find(s => s.lineId === last.copySourceLineId);
    expect(recipe?.steps[0].productVersion).toBe('AAAAAAAAAAE='); expect(last.quantity).toBe('0.125');
  });
});
