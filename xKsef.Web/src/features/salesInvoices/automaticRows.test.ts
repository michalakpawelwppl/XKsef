import { it, expect } from 'vitest';
import { reducer, newDraft } from './formState';
import type { Options } from './types';
const options: Options = { seller: { name: 'S', identifierKind: 'Nip', identifier: '8567346215' }, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [] };
it('prunes only automatic rows, preserving IDs, numbering order and loaded empty rows', () => {
  const loaded = reducer(null, { type: 'load', draft: newDraft(options, '2026-12-05') });
  const added = reducer(loaded, { type: 'add', automatic: true });
  const row = added.draft.lines[1];
  expect(reducer(added, { type: 'pruneAutomatic', id: loaded.draft.lines[0].id })).toBe(added);
  const removed = reducer(added, { type: 'pruneAutomatic', id: row.id });
  expect(removed.draft.lines).toEqual(loaded.draft.lines);
  expect(reducer(removed, { type: 'pruneAutomatic', id: row.id })).toBe(removed);
});
it.each(['0', 'abc', '1'])('protects an automatic row after actual input %s, including invalid data', value => {
  let state = reducer(null, { type: 'load', draft: newDraft(options, '2026-12-05') });
  state = reducer(state, { type: 'add', automatic: true }); const id = state.draft.lines[1].id;
  state = reducer(state, { type: 'touchLine', id });
  state = reducer(state, { type: 'number', id, field: 'quantity', text: value, scale: 6 });
  expect(reducer(state, { type: 'pruneAutomatic', id })).toBe(state);
});
it('never treats a manually added row as an automatic row', () => {
  const initial = reducer(null, { type: 'load', draft: newDraft(options, '2026-12-05') });
  const state = reducer(initial, { type: 'add' });
  expect(reducer(state, { type: 'pruneAutomatic', id: state.draft.lines[1].id })).toBe(state);
});
