import { describe, expect, it } from 'vitest';
import { calculationInput, duplicateDraftLine, duplicateLine, writeDraft } from './productSources';
import { calculate } from './calculator';
import { emptyLine, newDraft } from './formState';
import type { ProductSourceSnapshot } from './productSources';

describe('persisted product sources', () => {
  const source = { format: 1, productId: 'product', name: { sourceVersion: 'AAAAAAAAAAE=', value: 'name' } } as ProductSourceSnapshot;
  function draft() { const value = newDraft({ seller: null!, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [] }, '2026-12-18'); value.lines = [{ ...emptyLine(), quantity: '0.125', unitPrice: '1.12345678', sourceProductId: 'product', productSourceSnapshot: structuredClone(source) }]; return value; }
  it('omits reconstructible metadata without mutating state', () => {
    const value = draft(), before = structuredClone(value), input = writeDraft(value);
    expect(input.lines[0]).not.toHaveProperty('sourceProductId'); expect(input.lines[0]).not.toHaveProperty('productSourceSnapshot'); expect(value).toEqual(before); expect(input.lines[0].unitPrice).toBe('1.12345678');
  });
  it('copies the saved line by stable provenance and preserves every value', () => {
    const line = draft().lines[0], copy = duplicateLine(line);
    expect(copy.id).not.toBe(line.id); expect(copy.copySourceLineId).toBe(line.id); expect(copy.quantity).toBe('0.125'); expect(copy.productSourceSnapshot).toEqual(source); expect(copy.productSourceSnapshot).not.toBe(line.productSourceSnapshot);
  });
  it('retains the original saved source on a second local copy', () => {
    const line = draft().lines[0], copy = duplicateLine(duplicateLine(line)); expect(copy.copySourceLineId).toBe(line.id);
  });
  it('keeps new instructions for save and excludes them from calculation', () => {
    const value = draft(); value.productSelectionContexts = [{ id: 'context' } as never]; value.lines[0].sourceSelection = [{ stepId: 'step', explicitTaxCode: null, creationIdentity: null } as never];
    expect(writeDraft(value).lines[0].sourceSelection).toHaveLength(1); expect(calculationInput(value).lines[0]).not.toHaveProperty('sourceSelection'); expect(calculationInput(value)).not.toHaveProperty('productSelectionContexts'); expect(value.lines[0].sourceSelection).toHaveLength(1);
    expect(writeDraft(value).lines[0].sourceSelection![0]).not.toHaveProperty('explicitTaxCode'); expect(writeDraft(value).lines[0].sourceSelection![0]).not.toHaveProperty('creationIdentity'); expect(value.lines[0].sourceSelection![0]).toHaveProperty('explicitTaxCode', null);
  });
  it('retains the verified recipe when an unsaved original is deleted after copying', () => {
    const value = draft(); value.lines[0].sourceSelection = [{ stepId: 'original-step' } as never];
    const copied = duplicateDraftLine(value, value.lines[0]); copied.lines.shift();
    const input = writeDraft(copied), recipe = input.productCopySources![0];
    expect(recipe.originLineId).toBe(value.lines[0].id); expect(recipe.lineId).not.toBe(value.lines[0].id);
    expect(recipe.steps).toHaveLength(1); expect(recipe.steps[0].stepId).not.toBe('original-step');
    expect(recipe.steps[0]).toEqual({ ...value.lines[0].sourceSelection![0], stepId: recipe.steps[0].stepId });
    expect(input.lines[0].copySourceLineId).toBe(recipe.lineId); expect(value.productCopySources).toBeUndefined();
  });
  it('retains malformed required values for server validation while compacting nullable fields', () => {
    const value = draft(); value.lines[0] = { ...value.lines[0], description: null, taxCode: null as never, priceBasis: null as never };
    value.lines[0].sourceSelection = [{ stepId: null } as never];
    const input = writeDraft(value); expect(input.lines[0]).not.toHaveProperty('description'); expect(input.lines[0].taxCode).toBeNull(); expect(input.lines[0].priceBasis).toBeNull();
    expect(input.lines[0].sourceSelection![0].stepId).toBeNull();
  });
  it.each(['PerLineNet','PerLineGross','ByNetTotals','ByGrossTotals'] as const)('keeps every financial result with %s and a positional discount', vatMethod => {
    const sourced = draft(); sourced.vatMethod = vatMethod; sourced.lines[0].discount = { kind: 'Percent', value: '12.34' };
    const plain = structuredClone(sourced); delete plain.lines[0].sourceProductId; delete plain.lines[0].productSourceSnapshot;
    expect(calculate(plain).isComplete).toBe(true); expect(calculate(plain).calculationVersion).toBe('sales-v4');
    expect(calculate(sourced)).toEqual(calculate(plain)); expect(calculate(calculationInput(sourced))).toEqual(calculate(plain));
  });
});
