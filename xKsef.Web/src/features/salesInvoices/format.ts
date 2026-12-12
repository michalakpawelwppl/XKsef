import { Exact, fixed } from './exact';
import { formatMoney } from '../../shared/formatting/money';
export function displayMoney(value: string | null | undefined): string { return value == null ? '—' : formatMoney(Exact.parse(value).round()); }
export function displayInput(value: string | null | undefined, minScale = 0): string {
  if (!value) return '';
  try { const canonical = Exact.parse(value).decimal(), [whole, fraction=''] = canonical.split('.'); return (minScale || fraction ? whole + ',' + fraction.padEnd(minScale,'0') : whole); }
  catch { return value; }
}
export const roundedMoney = (value: string) => fixed(Exact.parse(value).round());
