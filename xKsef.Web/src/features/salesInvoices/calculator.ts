import { Exact, fixed } from './exact';
import { MAX_LINE_QUANTITY } from './lineQuantity';
import type { Calculation, Draft, Group, Issue, Line, LineResult } from './types';
const zero = new Exact(0n), hundred = new Exact(100n), maxMoney = 999999999999999999n;
const rates: Readonly<Record<string, bigint>> = { '23': 23n, '22': 22n, '8': 8n, '7': 7n, '5': 5n, '4': 4n, '3': 3n, '0 KR': 0n, '0 WDT': 0n, '0 EX': 0n, zw: 0n, 'np I': 0n, 'np II': 0n, oo: 0n };
const sum = (values: Exact[]) => values.reduce((a, b) => a.add(b), zero);
const cents = (n: bigint) => new Exact(n, 100n);
const limit = (values: bigint[]) => { if (values.some(n => n < 0n || n > maxMoney)) throw new Error('ArithmeticRange'); };
interface Work { line: Line; basis: Exact; net: Exact; money: bigint[] }
function prepare(line: Line, methodNet: boolean): Work {
  const q = Exact.parse(line.quantity!), price = Exact.parse(line.unitPrice!), rate = new Exact(rates[line.taxCode]);
  const amount = q.mul(price), d = line.discount;
  const discount = !d ? zero : d.kind === 'Amount' ? Exact.parse(d.value!) : d.kind === 'UnitAmount' ? q.mul(Exact.parse(d.value!)) : amount.mul(Exact.parse(d.value!)).div(hundred);
  discount.decimal(); // Same required exact LineDiscount boundary as .NET.
  const value = amount.sub(discount), factor = hundred.add(rate);
  const basis = (line.priceBasis === 'Net') === methodNet ? value : value.mul(methodNet ? hundred : factor).div(methodNet ? factor : hundred);
  const net = line.priceBasis === 'Net' ? value : value.mul(hundred).div(factor);
  const base = basis.round(), vat = cents(base).mul(rate).div(methodNet ? hundred : factor).round();
  const money = [methodNet ? base : base - vat, vat, methodNet ? base + vat : base]; limit(money);
  return { line, basis, net, money };
}
export function calculate(draft: Draft, supported?: readonly string[]): Calculation {
  const check = (text: string | null, scale: number, max: string) => {
    if (text === null) return;
    const n = Exact.parse(text), magnitude = new Exact(n.n < 0n ? -n.n : n.n, n.d);
    if (n.n * 10n ** BigInt(scale) % n.d || magnitude.gt(Exact.parse(max))) throw new Error('Invalid');
  };
  for (const l of draft.lines) {
    check(l.quantity, 6, MAX_LINE_QUANTITY); check(l.unitPrice, 8, '99999999999999.99999999');
    if (!(l.taxCode in rates)) throw new Error('Invalid');
    if (l.discount) check(l.discount.value, l.discount.kind === 'Percent' ? 4 : l.discount.kind === 'Amount' ? 2 : 8, l.discount.kind === 'UnitAmount' ? '99999999999999.99999999' : '9999999999999999.99');
  }
  const result: Calculation = { calculationVersion: 'sales-v4', isComplete: false, resultsBeforeGlobalDiscount: false, totals: { net: null, vat: null, gross: null, vatPln: null }, lines: [], taxSummaries: [], issues: [] };
  const add = (path: string, code: string, message = code) => result.issues.push({ path, code, message });
  const fa3 = draft.fa3 as { qualifications?: { hasMarginSales?: { value?: string } } } | undefined;
  if (fa3?.qualifications?.hasMarginSales?.value === 'Yes') { add('fa3.qualifications.HasMarginSales', 'MarginCalculationNotImplemented'); return result; }
  if (draft.lines.length > 10000) { add('lines', 'Invalid'); return result; }
  if (supported && !supported.includes(draft.currency)) { add('currency', 'UnsupportedCurrencyPrecision'); return result; }
  const methodNet = draft.vatMethod === 'PerLineNet' || draft.vatMethod === 'ByNetTotals';
  const aggregate = draft.vatMethod === 'ByNetTotals' || draft.vatMethod === 'ByGrossTotals';
  if (!draft.lines.length) add('lines', 'RequiredForCalculation');
  const missingGlobalDiscount = draft.globalDiscount?.value === null;
  if (missingGlobalDiscount) add('globalDiscount.value', 'RequiredForCalculation', 'Podaj wartość rabatu.');
  else if (draft.globalDiscount && Exact.parse(draft.globalDiscount.value!).n !== 0n) { add('globalDiscount', 'GlobalDiscountPending4B'); result.resultsBeforeGlobalDiscount = true; }
  const works: Work[] = [];
  for (const line of [...draft.lines].sort((a, b) => a.id.replaceAll('-', '').localeCompare(b.id.replaceAll('-', '')))) {
    const path = `lines[${line.id}]`; const issues: Issue[] = [];
    const fail = (field: string, code: string) => issues.push({ path: `${path}.${field}`, code, message: code });
    try {
      const tax = line.taxTreatment as { kind?: string; domesticRateCode?: string; foreignVatRate?: string | null; taxCountryCode?: string | null } | null | undefined;
      if (tax) {
        const code = ({ DomesticZero: '0 KR', IntraCommunitySupplyZero: '0 WDT', ExportZero: '0 EX', Exempt: 'zw', OutsidePolandOther: 'np I', OutsidePolandArticle100Services: 'np II', DomesticReverseCharge: 'oo' } as Record<string,string>)[tax.kind ?? ''];
        const matches = tax.foreignVatRate == null && (tax.kind === 'DomesticTaxable'
          ? tax.domesticRateCode != null && tax.domesticRateCode === line.taxCode && tax.domesticRateCode in rates && (tax.taxCountryCode == null || tax.taxCountryCode === 'PL')
          : code === line.taxCode && tax.domesticRateCode == null);
        if (!matches) fail('taxTreatment', tax.kind === 'UnionOss' || tax.kind === 'Margin' ? 'TaxTreatmentCalculationNotImplemented' : 'TaxTreatmentUnresolvedOrConflicting');
      }
      const q = line.quantity === null ? null : Exact.parse(line.quantity), p = line.unitPrice === null ? null : Exact.parse(line.unitPrice);
      if (q === null) fail('quantity', 'RequiredForCalculation'); else if (q.n <= 0n) fail('quantity', 'PositiveQuantityRequired');
      if (p === null) fail('unitPrice', 'RequiredForCalculation'); else if (p.n < 0n) fail('unitPrice', 'NonNegativePriceRequired');
      if (!(line.taxCode in rates)) fail('taxCode', 'Invalid');
      if (line.discount) {
        const d = line.discount.value === null ? null : Exact.parse(line.discount.value);
        if (d === null) fail('discount.value', 'RequiredForCalculation');
        else if (d.n < 0n || line.discount.kind === 'Percent' && d.gt(hundred)) fail('discount', 'InvalidDiscount');
        else if (p && q && (line.discount.kind === 'Amount' && d.gt(p.mul(q)) || line.discount.kind === 'UnitAmount' && d.gt(p))) fail('discount', 'ExceedsBase');
      }
      if (issues.length) result.issues.push(...issues); else if (!missingGlobalDiscount) works.push(prepare(line, methodNet));
    } catch (e) { add(path, e instanceof Error ? e.message : 'ArithmeticRange'); }
  }
  if (missingGlobalDiscount) return result;
  result.lines = works.map(w => ({ id: w.line.id, net: fixed(w.money[0]), vat: fixed(w.money[1]), gross: fixed(w.money[2]), vatPln: draft.currency === 'PLN' ? fixed(w.money[1]) : null }));
  if (works.length !== draft.lines.length || !works.length) return result;
  try {
    const codes = [...new Set(works.map(w => w.line.taxCode))].sort();
    const groups: Group[] = [];
    for (const taxCode of codes) {
      const group = works.filter(w => w.line.taxCode === taxCode), rate = new Exact(rates[taxCode]);
      const base = aggregate ? sum(group.map(w => w.basis)).round() : group.reduce((a, w) => a + w.money[methodNet ? 0 : 2], 0n);
      const vat = aggregate ? cents(base).mul(rate).div(methodNet ? hundred : hundred.add(rate)).round() : group.reduce((a, w) => a + w.money[1], 0n);
      const net = methodNet ? base : base - vat, gross = methodNet ? base + vat : base; limit([net, vat, gross]);
      let vatPln: bigint | null = draft.currency === 'PLN' ? vat : null;
      const fx = draft.exchangeRates[0];
      if (draft.currency !== 'PLN' && fx) {
        try { vatPln = !rate.n ? 0n : cents(sum(group.map(w => w.net.mul(Exact.parse(fx.rate)).div(Exact.parse(fx.quotedUnits)))).round()).mul(rate).div(hundred).round(); limit([vatPln]); }
        catch { vatPln = null; }
      }
      groups.push({ taxCode, net: fixed(net), vat: fixed(vat), gross: fixed(gross), vatPln: vatPln === null ? null : fixed(vatPln) });
    }
    const total = (key: 'net' | 'vat' | 'gross' | 'vatPln') => groups.some(g => g[key] === null) ? null : sum(groups.map(g => Exact.parse(g[key]!))).round();
    const net = total('net')!, vat = total('vat')!, gross = total('gross')!; limit([net, vat, gross]);
    let pln = total('vatPln'); if (pln !== null && pln > maxMoney) pln = null;
    result.taxSummaries = groups;
    if (pln === null) add('exchangeRates', draft.exchangeRates.length ? 'ArithmeticRange' : 'RequiredForCalculation');
    if (!result.resultsBeforeGlobalDiscount) result.totals = { net: fixed(net), vat: fixed(vat), gross: fixed(gross), vatPln: pln === null ? null : fixed(pln) };
    result.isComplete = result.issues.length === 0;
  } catch { add('totals', 'ArithmeticRange'); }
  return result;
}
export function financialSignature(c: Calculation): string {
  const m = (x: { net: string | null; vat: string | null; gross: string | null; vatPln: string | null }) => [x.net, x.vat, x.gross, x.vatPln].map(n => n === null ? null : Exact.parse(n).decimal());
  return JSON.stringify([c.calculationVersion, c.isComplete, c.resultsBeforeGlobalDiscount, m(c.totals), [...c.lines].sort((a,b) => a.id.localeCompare(b.id)).map(x => [x.id, m(x)]), [...c.taxSummaries].sort((a,b) => a.taxCode.localeCompare(b.taxCode)).map(x => [x.taxCode, m(x)])]);
}
export type { LineResult };
