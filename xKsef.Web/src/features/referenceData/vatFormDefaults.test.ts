import { expect, it } from 'vitest';
import { newDraft, reducer } from '../salesInvoices/formState';
import type { Options } from '../salesInvoices/types';
const options: Options = { seller: { name: 'S', identifierKind: 'Nip', identifier: '8567346215' }, series: [], currencies: ['PLN'], taxCodes: ['8', '5'], defaultTaxCode: '5', allowedActions: [] };
it('uses the server default on the initial line and on manual and automatic additions', () => {
  const draft = newDraft(options, '2026-12-13'); expect(draft.lines[0].taxCode).toBe('5');
  const loaded = reducer(null, { type: 'load', draft, options });
  expect(reducer(loaded, { type: 'add' }).draft.lines[1].taxCode).toBe('5');
  expect(reducer(loaded, { type: 'add', automatic: true }).draft.lines[1].taxCode).toBe('5');
});
it('requires a choice when the server has no available default', () => {
  const o = { ...options, defaultTaxCode: null };
  const draft = newDraft(o, '2026-12-13'); expect(draft.lines[0].taxCode).toBe('');
  expect(reducer(reducer(null, { type: 'load', draft, options: o }), { type: 'add' }).draft.lines[1].taxCode).toBe('');
});
it('preserves an existing disabled code when loading with different settings', () => {
  const draft = newDraft({ ...options, defaultTaxCode: '23' }, '2026-12-13');
  const state = reducer(null, { type: 'load', draft, options });
  expect(state.draft.lines[0].taxCode).toBe('23'); expect(reducer(state, { type: 'add' }).draft.lines[1].taxCode).toBe('5');
});
it.each(['2017-01-01', '2026-12-13', '2049-12-31'])('does not vary VAT choices or defaults with date %s', date => {
  expect(newDraft(options, date).lines[0].taxCode).toBe('5'); expect(options.taxCodes).toEqual(['8', '5']);
});
