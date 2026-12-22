import { it, expect } from 'vitest';
import { applySelection, incrementQuantity } from './productSelection';
import { reducer, emptyLine } from './formState';
import type { FormState } from './formState';
import { duplicateDraftLine } from './productSources';
import { draft, product, context, result } from './productSelection.fixtures';

it.each([
  [null, '1'], ['0', '1'], ['-2', '-1'], ['-1', '0'], ['-0.000001', '0.999999'],
  ['0.000001', '1.000001'], ['0.123456', '1.123456'],
  ['-9999999999999999.999999', '-9999999999999998.999999'],
  ['9999999999999998.999999', '9999999999999999.999999'],
] as const)('S6C-R01 increments %s exactly to %s', (input, expected) => expect(incrementQuantity(input)).toBe(expected));

it.each([
  '9999999999999999', '9999999999999999.999999', '-10000000000000001.000001', '0.0000001', 'not-a-number',
])('S6C-R01 rejects an unrepresentable increment of %s', input => expect(() => incrementQuantity(input)).toThrow());

function operation(quantity: string) {
  const d = draft(), p = product(), c = context(); d.lines[0].quantity = quantity;
  const selected = applySelection(d, [{ ...result(d.lines[0], p, c), kind: 'Select' }], [c]);
  const copied = duplicateDraftLine(selected, selected.lines[0]);
  let state = reducer(null, { type: 'load', draft: copied, version: 'AAAAAAAAAAE=' });
  state = reducer(state, { type: 'productStart', operationId: 'quantity-test' });
  const extraContext = context(), extra = { ...result(emptyLine(), product(), extraContext), kind: 'Select' as const };
  return { state, extra, extraContext };
}
function commit(state: FormState, extra: ReturnType<typeof operation>['extra'], extraContext: ReturnType<typeof context>, increments: string[]) {
  return reducer(state, { type: 'productSelection', documentKey: state.documentKey, operationId: 'quantity-test', expectedRevision: state.revision, expectedVersion: state.version, items: [extra], contexts: [extraContext], increments });
}
it('S6C-R01 reducer rejects the entire mixed operation and retains all source and UI state', () => {
  const { state, extra, extraContext } = operation('9999999999999999.999999'), before = structuredClone(state);
  expect(commit(state, extra, extraContext, [state.draft.lines[0].id])).toBe(state);
  expect(state).toEqual(before);
});
it('S6C-R01 a later overflowing increment cannot publish an earlier valid increment or a new product', () => {
  const { state, extra, extraContext } = operation('1');
  const changed = { ...state, draft: { ...state.draft, lines: state.draft.lines.map((l, i) => i === 1 ? { ...l, quantity: '9999999999999999.999999' } : l) } };
  const before = structuredClone(changed);
  expect(commit(changed, extra, extraContext, changed.draft.lines.map(l => l.id))).toBe(changed);
  expect(changed).toEqual(before);
});
it('S6C-R01 invalid quantity raw prevents the entire operation without using its prior parsed value', () => {
  const { state, extra, extraContext } = operation('1'), id = state.draft.lines[0].id;
  const invalid = reducer(state, { type: 'number', id, field: 'quantity', text: 'bad raw', scale: 6 }), before = structuredClone(invalid);
  expect(invalid.draft.lines[0].quantity).toBe('1');
  expect(commit(invalid, extra, extraContext, [id])).toBe(invalid);
  expect(invalid).toEqual(before);
  expect(invalid.raw[id + '.quantity']).toBe('bad raw');
});
it('S6C-R01 a valid mixed operation reaches the exact maximum and retains price VAT and frozen copies', () => {
  const { state, extra, extraContext } = operation('9999999999999998.999999'), before = structuredClone(state);
  const next = commit(state, extra, extraContext, [state.draft.lines[0].id]);
  expect(next.draft.lines).toHaveLength(3);
  expect(next.draft.lines[0]).toEqual({ ...before.draft.lines[0], quantity: '9999999999999999.999999' });
  expect(next.draft.lines[1]).toEqual(before.draft.lines[1]);
  expect(next.draft.productCopySources).toEqual(before.draft.productCopySources);
  expect(next.revision).toBe(state.revision + 1);
  expect(next.savedRevision).toBe(state.savedRevision);
  expect(state).toEqual(before);
});
