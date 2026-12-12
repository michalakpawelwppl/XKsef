import { readFileSync } from 'node:fs';
import { expect, it } from 'vitest';
import { calculate, financialSignature } from './calculator';
import type { Calculation, Draft } from './types';

// Frozen sales-v4 outputs are shared with .NET. Tests never regenerate expected
// money or import the audit's temporary scripts; accepted 4B vectors remain intact.
const vectors = JSON.parse(readFileSync(new URL('../../../../docs/analysis/sales-invoice-4c-vectors.json', import.meta.url), 'utf8')) as {
  defaults: Draft;
  cases: { id: string; group: string; input: Partial<Draft>; expected: Calculation }[];
};
const issueKeys = (result: Calculation) => [...new Set(result.issues.map(i => `${i.path}|${i.code}`))].sort();

for (const group of new Set(vectors.cases.map(v => v.group))) {
  it(`sales-v4 shared compatibility: ${group}`, () => {
    for (const vector of vectors.cases.filter(v => v.group === group)) {
      const draft = structuredClone({ ...vectors.defaults, ...vector.input });
      const before = structuredClone(draft);
      const result = calculate(draft, ['PLN', 'EUR', 'USD']);
      expect(financialSignature(result), vector.id).toBe(financialSignature(vector.expected));
      expect(issueKeys(result), vector.id).toEqual(issueKeys(vector.expected));
      expect(draft, `${vector.id}: input must remain unchanged`).toEqual(before);
    }
  });
}
