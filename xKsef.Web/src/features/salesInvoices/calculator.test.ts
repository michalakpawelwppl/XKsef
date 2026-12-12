import { describe, it, expect } from 'vitest';
import { readFileSync } from 'node:fs';
import { calculate } from './calculator';
import { Exact, inputDecimal } from './exact';
import { newDraft, reducer, calculationDraft } from './formState';
import type { Draft, Options, Invoice } from './types';
const options: Options = { seller: { name: 'Firma', identifierKind: 'Nip', identifier: '123' }, series: [], currencies: ['PLN','EUR'], taxCodes: ['23'], allowedActions: [] };
type Vector = { id: string; technicalError?: boolean; method: number; rate?: string; units?: string; net: string | null; vat: string | null; gross: string | null; vatPln?: string; lineMoney?: (string[] | null)[]; lines: { quantity: string; price: string; basis: number; tax: string; discount: { kind: number; value: string } | null }[] };
function fromVector(v: Vector, fx: boolean): Draft { return { ...newDraft(options, '2026-12-05'), currency: fx ? 'EUR' : 'PLN', vatMethod: (['PerLineNet','PerLineGross','ByNetTotals','ByGrossTotals'] as const)[v.method], lines: v.lines.map((l,i) => ({ id: `00000000-0000-0000-0000-${String(i).padStart(12,'0')}`, description: 'Pozycja', unit: 'szt.', quantity: l.quantity, unitPrice: l.price, priceBasis: l.basis ? 'Gross' : 'Net', taxCode: l.tax, discount: l.discount ? { kind: (['Percent','Amount','UnitAmount'] as const)[l.discount.kind], value: l.discount.value } : null })), exchangeRates: fx ? [{ id: 'fx', fromCurrency: 'EUR', toCurrency: 'PLN', source: 'Manual', rate: v.rate!, quotedUnits: v.units!, rateDate: '2026-12-04' }] : [] }; }
const normalized = (n: string | null | undefined) => n == null ? null : Exact.parse(n).decimal();
describe('shared accepted financial vectors', () => {
  for (const name of ['4ba','4bc']) {
    const vectors: Vector[] = JSON.parse(readFileSync(new URL(`../../../../docs/analysis/sales-invoice-${name}-vectors.json`, import.meta.url), 'utf8')).cases;
    it.each(vectors)(`${name} $id`, v => {
      if (v.technicalError) { expect(() => calculate(fromVector(v, false))).toThrow('Invalid'); return; }
      const actual = calculate(fromVector(v, name === '4bc'), options.currencies);
      for (const field of ['net','vat','gross'] as const) expect(normalized(actual.totals[field]), `${v.id} ${field}`).toBe(normalized(v[field]));
      if (name === '4bc') expect(normalized(actual.totals.vatPln)).toBe(normalized(v.vatPln));
      v.lineMoney?.forEach((m,i) => { const line = actual.lines.find(l => l.id.endsWith(String(i).padStart(12,'0'))); if (m === null) expect(line).toBeUndefined(); else expect([line!.net,line!.vat,line!.gross].map(normalized)).toEqual(m.map(normalized)); });
    });
  }
});
describe('independent literals and edit invariants', () => {
  it('malformed text invalidates only its line in a nonpersisted calculation projection', () => {
    const d=newDraft(options,'2026-12-05'); d.lines=[0,1].map(i=>({...d.lines[0],id:String(i),quantity:'1',unitPrice:'10'}));
    let s=reducer(null,{type:'load',draft:d}); s=reducer(s,{type:'number',id:'1',field:'unitPrice',text:'not a number',scale:8});
    const projected=calculationDraft(s), result=calculate(projected);
    expect(s.draft.lines[1].unitPrice).toBe('10'); expect(s.raw['1.unitPrice']).toBe('not a number'); expect(projected.lines[1].unitPrice).toBeNull();
    expect(result.lines).toHaveLength(1); expect(result.lines[0].gross).toBe('12.30'); expect(result.totals.gross).toBeNull();
  });
  for (const [index, method] of (['PerLineNet','PerLineGross','ByNetTotals','ByGrossTotals'] as const).entries()) {
    it(`${method}: independent half-cent bases`, () => {
      const d = newDraft(options,'2026-12-05'); d.vatMethod = method;
      d.lines = [0,1].map(i=>({...d.lines[0],id:String(i),quantity:'1',unitPrice:'0.005',discount:null}));
      expect(calculate(d).totals).toEqual({net:index<2?'0.02':'0.01',vat:'0.00',gross:index<2?'0.02':'0.01',vatPln:'0.00'});
    });
    it(`${method}: exact cancellation before range check`, () => {
      const d = newDraft(options,'2026-12-05'); d.vatMethod = method; d.lines[0]={...d.lines[0],quantity:'1000000',unitPrice:'99999999999999',discount:{kind:'UnitAmount',value:'99999999999999'}};
      expect(calculate(d).totals).toEqual({net:'0.00',vat:'0.00',gross:'0.00',vatPln:'0.00'});
    });
    it(`${method}: zero VAT with a huge intermediate PLN base`, () => {
      const d = newDraft(options,'2026-12-05'); d.vatMethod=method; d.currency='EUR'; d.lines[0]={...d.lines[0],taxCode:'zw',quantity:'1000000',unitPrice:'1000000',discount:null};
      d.exchangeRates=[{id:'fx',source:'Manual',fromCurrency:'EUR',toCurrency:'PLN',rate:'9999999999999999.999999999999',quotedUnits:'1',rateDate:'2026-12-04'}];
      expect(calculate(d).totals).toEqual({net:'1000000000000.00',vat:'0.00',gross:'1000000000000.00',vatPln:'0.00'});
    });
    it(`${method}: gross unit discount before multiplying a large quantity`, () => {
      const d = newDraft(options,'2026-12-05'); d.vatMethod=method; d.lines[0]={...d.lines[0],quantity:'100000000',unitPrice:'1.23000001',priceBasis:'Gross',discount:{kind:'UnitAmount',value:'0.00000001'}};
      expect(calculate(d).totals).toEqual({net:'100000000.00',vat:'23000000.00',gross:'123000000.00',vatPln:'23000000.00'});
    });
  }
  it('distinguishes B2 groups from rounded lines without FX', () => {
    const d = newDraft(options, '2026-12-05'); d.currency = 'EUR'; d.vatMethod = 'ByNetTotals'; d.lines = [0,1,2].map(i => ({ ...d.lines[0], id: String(i), quantity: '1', unitPrice: '0.024' }));
    const r = calculate(d, options.currencies); expect(r.totals).toEqual({ net: '0.07', vat: '0.02', gross: '0.09', vatPln: null }); expect(r.lines.map(l => l.gross)).toEqual(['0.02','0.02','0.02']); expect(r.isComplete).toBe(false); expect(r.taxSummaries[0].vatPln).toBeNull();
  });
  it('keeps good line results and preserves a missing selected discount', () => {
    const d = newDraft(options,'2026-12-05'); d.lines = [0,1].map(i => ({ ...d.lines[0], id: String(i), quantity: '1', unitPrice: '10', discount: { kind: 'UnitAmount', value: i ? null : '0' } }));
    const r = calculate(d); expect(r.lines).toHaveLength(1); expect(r.lines[0].gross).toBe('12.30'); expect(r.totals.gross).toBeNull(); expect(r.issues[0].path).toContain('discount.value');
  });
  it('uses Rate/QuotedUnits and rounds PLN net base before VAT', () => {
    const d = newDraft(options,'2026-12-05'); d.currency = 'EUR'; d.lines[0] = { ...d.lines[0], quantity: '1', unitPrice: '1' }; d.exchangeRates = [{ id: 'fx', fromCurrency: 'EUR', toCurrency: 'PLN', source: 'Manual', rate: '432', quotedUnits: '100', rateDate: '2026-12-04' }];
    expect(calculate(d).totals.vatPln).toBe('0.99');
  });
  it('preserves invalid editing text and zero separately', () => {
    let s = reducer(null,{ type: 'load', draft: newDraft(options,'2026-12-05') }); const id = s.draft.lines[0].id;
    s = reducer(s,{type:'number',id,field:'unitPrice',text:'0',scale:8}); expect(s.draft.lines[0].unitPrice).toBe('0');
    s = reducer(s,{type:'number',id,field:'unitPrice',text:'-',scale:8}); expect(s.raw[`${id}.unitPrice`]).toBe('-'); expect(s.invalid[`${id}.unitPrice`]).toBeTruthy();
    s = reducer(s,{type:'number',id,field:'unitPrice',text:'',scale:8}); expect(s.draft.lines[0].unitPrice).toBeNull(); expect(s.invalid).toEqual({});
  });
  it('late save acknowledges an old revision without replacing current input or extended data', () => {
    let s = reducer(null,{type:'load',draft:{...newDraft(options,'2026-12-05'),notes:'preserve',details:{partialPayments:[{amount:'1'}]}},version:'old'});
    s = reducer(s,{type:'draft',draft:{...s.draft,notes:'new'}});
    const saved = { version:'fresh',draft:{...s.draft,notes:'stale'} } as unknown as Invoice;
    s = reducer(s,{type:'saved',invoice:saved,revision:0}); expect(s.version).toBe('fresh'); expect(s.draft.notes).toBe('new'); expect(s.draft.details.partialPayments).toEqual([{amount:'1'}]); expect(s.savedRevision).toBe(0);
  });
  it.each(['1'.repeat(65),'1e9','NaN','0.12345678901234567890123456789'])('bounds parsing: %s', raw => expect(() => Exact.parse(raw)).toThrow());
  it('parses comma input without rounding', () => { expect(inputDecimal('1,23456789',8)).toBe('1.23456789'); expect(() => inputDecimal('1,234567891',8)).toThrow(); });
});
