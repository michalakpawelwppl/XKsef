import { useEffect, useRef, useState } from 'react';
import { calculate, financialSignature } from './calculator';
import type { FormState } from './formState';
import { calculationDraft } from './formState';
import type { Calculation, Options } from './types';
import type { SalesApiClient } from './SalesApiClient';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
export function useCalculation(state: FormState | null, options: Options | null, client: SalesApiClient, editable: boolean) {
  const [result, setResult] = useState<Calculation | null>(null), [warning, setWarning] = useState('');
  const [computedRevision, setComputedRevision] = useState(-1);
  const revision = useRef(state?.revision); revision.current = state?.revision;
  useEffect(() => {
    setResult(null); setWarning('');
    if (!state || !options || !editable) return;
    const draft = calculationDraft(state);
    const request = new AbortController(), current = state.revision;
    let local: Calculation | null = null, remote: Calculation | null = null, worker: Worker | null = null;
    const apply = () => { if (request.signal.aborted || revision.current !== current) return; if (local && remote && financialSignature(local) !== financialSignature(remote)) setWarning('Rozbieżność kalkulatorów. Pokazano wyniki backendu; dane wejściowe pozostały bez zmian. Zgłoś błąd przed dalszą pracą.'); setResult(remote ?? local); setComputedRevision(current); };
    if (state.draft.lines.length > 200) {
      worker = new Worker(new URL('./calculator.worker.ts', import.meta.url), { type: 'module' });
      worker.onmessage = ({ data }) => { if (data.revision === current) { local = data.result ?? null; if (data.error) setWarning(data.error); apply(); } };
      worker.postMessage({ revision: current, draft, currencies: options.currencies });
    } else { try { local = calculate(draft, options.currencies); apply(); } catch { setWarning('Nie można obliczyć danych wejściowych.'); } }
    const timer = setTimeout(() => { void client.preview(draft, request.signal).then(r => { remote = r; apply(); }).catch(e => { if (!request.signal.aborted && revision.current === current) { setWarning(errorMessage(e)); if (e instanceof ApiError && e.details.issues?.length) { setResult({ calculationVersion: 'sales-v4', isComplete: false, resultsBeforeGlobalDiscount: false, totals: { net: null, vat: null, gross: null, vatPln: null }, lines: [], taxSummaries: [], issues: [...e.details.issues] }); setComputedRevision(current); } } }); }, 400);
    return () => { request.abort(); worker?.terminate(); clearTimeout(timer); };
  }, [state, options, client, editable]);
  return { result: computedRevision === state?.revision ? result : null, warning };
}
