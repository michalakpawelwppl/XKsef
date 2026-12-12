import { calculate } from './calculator';
import type { Draft } from './types';
self.onmessage = ({ data }: MessageEvent<{ revision: number; draft: Draft; currencies: string[] }>) => {
  try { self.postMessage({ revision: data.revision, result: calculate(data.draft, data.currencies) }); }
  catch { self.postMessage({ revision: data.revision, error: 'Nie udało się obliczyć dokumentu.' }); }
};
