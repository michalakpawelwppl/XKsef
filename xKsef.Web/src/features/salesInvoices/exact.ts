// Bounded decimal input, exact rational intermediates, explicit output rounding.
const MAX = (1n << 96n) - 1n;
const gcd = (a: bigint, b: bigint): bigint => { a = a < 0n ? -a : a; while (b) { const r = a % b; a = b; b = r; } return a; };
export class Exact {
  readonly n: bigint; readonly d: bigint;
  constructor(n: bigint, d = 1n) { if (d <= 0n) throw new Error('Invalid'); const g = gcd(n, d); this.n = n / g; this.d = d / g; }
  static parse(raw: string): Exact {
    if (raw.length > 64 || !/^[+-]?\d+(?:\.\d+)?$/.test(raw)) throw new Error('Invalid');
    const [whole, fraction = ''] = raw.split('.');
    if (fraction.length > 28) throw new Error('Invalid');
    const negative = whole.startsWith('-'); const digits = whole.replace(/^[+-]/, '') + fraction;
    const result = new Exact((negative ? -1n : 1n) * BigInt(digits), 10n ** BigInt(fraction.length));
    result.decimal(); return result;
  }
  add(b: Exact) { return new Exact(this.n * b.d + b.n * this.d, this.d * b.d); }
  sub(b: Exact) { return new Exact(this.n * b.d - b.n * this.d, this.d * b.d); }
  mul(b: Exact) { return new Exact(this.n * b.n, this.d * b.d); }
  div(b: Exact) { if (!b.n) throw new Error('Invalid'); return new Exact(this.n * b.d * (b.n < 0n ? -1n : 1n), this.d * (b.n < 0n ? -b.n : b.n)); }
  gt(b: Exact) { return this.n * b.d > b.n * this.d; }
  round(scale = 2): bigint {
    const n = (this.n < 0n ? -this.n : this.n) * 10n ** BigInt(scale);
    const value = n / this.d + (n % this.d * 2n >= this.d ? 1n : 0n);
    if (value > MAX) throw new Error('ArithmeticRange');
    return this.n < 0n ? -value : value;
  }
  decimal(): string {
    for (let scale = 0; scale <= 28; scale++) {
      const n = this.n * 10n ** BigInt(scale);
      if (n % this.d === 0n) {
        const c = n / this.d;
        if (c > MAX || c < -MAX) throw new Error('ArithmeticRange');
        return fixed(c, scale);
      }
    }
    throw new Error('ArithmeticRange');
  }
}
export function fixed(n: bigint, scale = 2): string {
  const s = (n < 0n ? -n : n).toString().padStart(scale + 1, '0');
  return `${n < 0n ? '-' : ''}${scale ? s.slice(0, -scale) + '.' + s.slice(-scale) : s}`;
}
export function inputDecimal(text: string, scale: number): string | null {
  if (!text.trim()) return null;
  const value = Exact.parse(text.trim().replace(',', '.'));
  if (value.n * 10n ** BigInt(scale) % value.d !== 0n) throw new Error(`Dozwolone maksymalnie ${scale} miejsc po przecinku.`);
  return value.decimal();
}
