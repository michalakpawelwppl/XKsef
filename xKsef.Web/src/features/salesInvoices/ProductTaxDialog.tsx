import { useState } from 'react';
import { useProductDialog } from '../products/useProductDialog';
export function ProductTaxDialog({ lines, codes, finish }: { lines: { id: string; name: string }[]; codes: string[]; finish: (values: Record<string,string>|null) => void }) {
  const { dialog } = useProductDialog(), [values,setValues] = useState<Record<string,string>>({});
  return <dialog ref={dialog} className="contractor-dialog" aria-label="Wybierz VAT dla produktów" onCancel={e => { e.preventDefault(); finish(null); }}><h2>Wybierz VAT</h2><p>Domyślny VAT produktu nie jest dostępny w konfiguracji firmy. Wskaż kod dla każdej pozycji.</p><form onSubmit={e => { e.preventDefault(); finish(values); }}>{lines.map(l => <label key={l.id}>{l.name}<select required aria-label={'VAT dla ' + l.name} value={values[l.id] ?? ''} onChange={e => setValues(v => ({ ...v, [l.id]: e.target.value }))}><option value="">Wybierz kod</option>{codes.map(code => <option key={code}>{code}</option>)}</select></label>)}<button type="button" onClick={() => finish(null)}>Anuluj wybór</button><button type="submit" disabled={lines.some(l => !values[l.id])}>Zastosuj wybrany VAT</button></form></dialog>;
}
