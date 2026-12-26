import { expect, it } from 'vitest';
import { draft, product, snapshot, context, result } from './productSelection.fixtures';
import { selectionRequest, readSelectionResponse } from './productSelection';
import { applyRefresh } from './productRefresh';
import { reducer } from './formState';

const keys = ['name', 'identity', 'vat', 'exemption', 'annex15', 'price'] as const;
const masks = ['Name', 'Identity', 'Vat', 'Exemption', 'Annex15', 'Price'];
function setup() {
  const d = draft(), p = product(), c = context();
  d.lines[0] = { ...d.lines[0], sourceProductId: p.id, productSourceSnapshot: snapshot(p), unitPrice: '77' };
  const r = result(d.lines[0], p, c, 'Refresh');
  r.selection.groups = ['Name']; r.proposal = { ...structuredClone(d.lines[0]), description: 'Nowa' };
  r.proposal.productSourceSnapshot!.name = { sourceVersion: 'AAAAAAAAAAI=', value: 'Nowa' };
  return { d, p, c, r };
}
it.each(keys)('R02 rejects unselected %s snapshot value or version on the wire and at apply', key => {
  const { d, p, c, r } = setup();
  r.selection.groups = key === 'name' ? ['Price'] : ['Name'];
  const request = selectionRequest(d, [{ line: d.lines[0], product: p, kind: 'Refresh', groups: r.selection.groups }], null, null);
  r.proposal.productSourceSnapshot = structuredClone(d.lines[0].productSourceSnapshot);
  r.proposal.productSourceSnapshot![key].sourceVersion = 'AAAAAAAAAAI=';
  const before = structuredClone(d);
  expect(() => readSelectionResponse({ context: c, items: [r] }, request)).toThrow();
  expect(() => applyRefresh(d, [r], [c])).toThrow(); expect(d).toEqual(before);
});
it('R02 rejects the audited Name-only response with altered Price amount 999', () => {
  const { d, p, c, r } = setup();
  const request = selectionRequest(d, [{ line: d.lines[0], product: p, kind: 'Refresh', groups: ['Name'] }], null, null);
  r.proposal.productSourceSnapshot!.price.value.amount = '999';
  expect(() => readSelectionResponse({ context: c, items: [r] }, request)).toThrow();
  expect(() => applyRefresh(d, [r], [c])).toThrow(); expect(d.lines[0].unitPrice).toBe('77');
});
it.each(Array.from({ length: 31 }, (_, i) => i + 1))('R02 preserves every unselected group for atomic mask %s', bits => {
  const { d, p, c, r } = setup();
  const atomic = [['Name'], ['Identity'], ['Vat', 'Exemption'], ['Annex15'], ['Price']];
  r.selection.groups = atomic.flatMap((mask, i) => bits & 1 << i ? mask : []);
  r.proposal.productSourceSnapshot = structuredClone(d.lines[0].productSourceSnapshot);
  for (const key of keys) if (r.selection.groups.includes(masks[keys.indexOf(key)])) r.proposal.productSourceSnapshot![key].sourceVersion = 'AAAAAAAAAAI=';
  const request = selectionRequest(d, [{ line: d.lines[0], product: p, kind: 'Refresh', groups: r.selection.groups }], null, null);
  const next = applyRefresh(d, readSelectionResponse({ context: c, items: [r] }, request).items, [c]);
  for (const key of keys) expect(next.lines[0].productSourceSnapshot![key]).toEqual(r.selection.groups.includes(masks[keys.indexOf(key)]) ? r.proposal.productSourceSnapshot![key] : d.lines[0].productSourceSnapshot![key]);
  expect(next.lines[0].productSourceSnapshot).not.toBe(r.proposal.productSourceSnapshot);
  expect(next.lines[0].quantity).toBe(d.lines[0].quantity); expect(next.lines[0].discount).toEqual(d.lines[0].discount);
});
it('R02 request correlation freezes its baseline without changing the HTTP body',()=>{
  const {d,p,c,r}=setup(),request=selectionRequest(d,[{line:d.lines[0],product:p,kind:'Refresh',groups:['Name']}],null,null);
  expect(JSON.stringify(request)).not.toContain('productSourceSnapshot');
  d.lines[0].productSourceSnapshot!.price.value.amount='999';
  expect(readSelectionResponse({context:c,items:[r]},request).items[0]).toBe(r);
  r.proposal.productSourceSnapshot!.price.value.amount='999';
  expect(()=>readSelectionResponse({context:c,items:[r]},request)).toThrow();
});
it('R02 overlapping requests retain independent baselines for the same line',()=>{
  const {d,p,c,r}=setup(),first=selectionRequest(d,[{line:d.lines[0],product:p,kind:'Refresh',groups:['Name']}],null,null);
  d.lines[0].productSourceSnapshot!.price.value.amount='999';
  const second=selectionRequest(d,[{line:d.lines[0],product:p,kind:'Refresh',groups:['Name']}],null,null);
  expect(readSelectionResponse({context:c,items:[r]},first).items[0]).toBe(r);
  expect(()=>readSelectionResponse({context:c,items:[r]},second)).toThrow();
});
it('R01 tracking a manual line does not create another render-producing form state',()=>{
  const state=reducer(null,{type:'load',draft:draft()});
  expect(reducer(state,{type:'touchLine',id:state.draft.lines[0].id})).toBe(state);
});
it('R01 first nonempty input protects an automatic row and subsequent tracking is idempotent',()=>{
  let state=reducer(null,{type:'load',draft:draft()});state=reducer(state,{type:'add',automatic:true});
  const id=state.draft.lines.at(-1)!.id,next=reducer(state,{type:'touchLine',id});
  expect(next.automaticEmpty).not.toContain(id);expect(next.draft).toBe(state.draft);
  expect(reducer(next,{type:'touchLine',id})).toBe(next);
  expect(reducer(next,{type:'pruneAutomatic',id}).draft.lines.some(line=>line.id===id)).toBe(true);
});
