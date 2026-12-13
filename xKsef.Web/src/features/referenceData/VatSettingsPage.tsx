import { useEffect, useMemo, useState } from 'react';
import { useSession } from '../../platform/session/SessionProvider';
import { errorMessage } from '../../platform/api/ApiError';
import { VatSettingsClient } from './VatSettingsClient';
import type { VatPreferences, VatSettings } from './VatSettingsClient';

export function VatSettingsPage() {
  const { api, state } = useSession();
  const client = useMemo(() => new VatSettingsClient(api), [api]);
  const [data, setData] = useState<VatSettings | null>(null), [company, setCompany] = useState<VatPreferences>({}), [own, setOwn] = useState<VatPreferences>({});
  const [error, setError] = useState(''), [notice, setNotice] = useState(''), [busy, setBusy] = useState(false);
  useEffect(() => {
    const c = new AbortController();
    if (state.activeTenantId) void client.read(c.signal).then(d => { if (!c.signal.aborted) { setData(d); setCompany(d.company ?? {}); setOwn(d.user ?? {}); } }).catch(e => { if (!c.signal.aborted) setError(errorMessage(e)); });
    return () => c.abort();
  }, [client, state.activeTenantId]);
  async function save(isCompany: boolean, reset: boolean) {
    if (!data || busy) return;
    setBusy(true); setError(''); setNotice('');
    try { const d = await client.write(isCompany, reset ? null : isCompany ? company : own, isCompany ? data.companyVersion : data.userVersion); const companyDirty = JSON.stringify(company) !== JSON.stringify(data.company ?? {}), ownDirty = JSON.stringify(own) !== JSON.stringify(data.user ?? {}); setData({ ...d, companyVersion: !isCompany && companyDirty ? data.companyVersion : d.companyVersion, userVersion: isCompany && ownDirty ? data.userVersion : d.userVersion }); if (isCompany || !companyDirty) setCompany(d.company ?? {}); if (!isCompany || !ownDirty) setOwn(d.user ?? {}); setNotice(reset ? 'Przywrócono ustawienia odziedziczone.' : 'Zapisano ustawienia VAT.'); }
    catch (e) { setError(errorMessage(e)); } finally { setBusy(false); }
  }
  if (!state.activeTenantId) return <main className="status-page"><h1>Ustawienia VAT</h1><p>Wybierz firmę.</p></main>;
  if (!data) return <main className="status-page"><h1>Ustawienia VAT</h1><p role={error ? 'alert' : 'status'}>{error || 'Wczytywanie…'}</p></main>;
  const codes = data.catalog.vatRates.map(v => v.code);
  const editor = (isCompany: boolean) => {
    const p = isCompany ? company : own, set = isCompany ? setCompany : setOwn;
    const order = [...p.order ?? (isCompany ? codes : data.company?.order ?? codes), ...codes].filter((c, i, xs) => xs.indexOf(c) === i);
    const available = isCompany ? p.enabledCodes ?? codes : data.company?.enabledCodes ?? codes;
    const historicalBasis = p.exemptionMode === 'Explicit' && p.exemptionId && !data.catalog.exemptions.some(e => e.id === p.exemptionId);
    const patch = (value: Partial<VatPreferences>) => set({ ...p, ...value });
    const move = (index: number, direction: number) => { const next = [...order]; [next[index], next[index + direction]] = [next[index + direction], next[index]]; patch({ order: next }); };
    return <section aria-label={isCompany ? 'Ustawienia VAT firmy' : 'Moje preferencje VAT'}>
      <h2>{isCompany ? 'Ustawienia firmy' : 'Moje preferencje w tej firmie'}</h2>
      <fieldset disabled={busy || isCompany && !data.canManageCompany}>
        <label>Domyślny VAT {isCompany ? 'firmy' : 'użytkownika'}<select value={p.defaultCode ?? ''} onChange={e => patch({ defaultCode: e.target.value || null })}><option value="">Dziedzicz {isCompany ? 'systemowe (23)' : 'z firmy'}</option>{codes.filter(c => available.includes(c) || c === p.defaultCode).map(c => <option key={c} value={c}>{c}{available.includes(c) ? '' : ' — wyłączona w firmie'}</option>)}</select></label>
        {!isCompany && <button type="button" onClick={() => patch({ order: null })}>Dziedzicz kolejność firmy</button>}
        <table className="vat-settings-table"><thead><tr><th>VAT</th><th>Dostępność nowych wyborów</th><th>Kolejność</th></tr></thead><tbody>{order.map((c, i) => <tr key={c}><th scope="row">{c}</th><td>{isCompany ? <input type="checkbox" aria-label={`Dostępność VAT ${c}`} checked={available.includes(c)} onChange={e => patch({ enabledCodes: e.target.checked ? [...available, c] : available.filter(x => x !== c), ...(!e.target.checked && p.defaultCode === c ? { defaultCode: null } : {}) })} /> : available.includes(c) ? 'Dostępna' : 'Wyłączona przez firmę'}</td><td><button type="button" aria-label={`Przesuń VAT ${c} w górę`} disabled={i === 0} onClick={() => move(i, -1)}>↑</button><button type="button" aria-label={`Przesuń VAT ${c} w dół`} disabled={i === order.length - 1} onClick={() => move(i, 1)}>↓</button></td></tr>)}</tbody></table>
        <label>Domyślna podstawa zwolnienia {isCompany ? 'firmy' : 'użytkownika'}<select value={p.exemptionMode === 'None' ? 'none' : p.exemptionMode === 'Explicit' ? p.exemptionId ?? 'custom' : ''} onChange={e => {
          if (historicalBasis && e.target.value === p.exemptionId) return;
          const basis = data.catalog.exemptions.find(x => x.id === e.target.value);
          patch({ exemptionMode: !e.target.value ? 'Inherit' : e.target.value === 'none' ? 'None' : 'Explicit', exemptionId: basis?.id ?? null, exemption: basis ? { kind: basis.kind as 'PolishLaw', text: basis.text } : e.target.value === 'custom' ? { kind: 'PolishLaw', text: '' } : null });
        }}><option value="">Dziedzicz</option><option value="none">Świadomie bez podstawy</option><option value="custom">Własna treść</option>{historicalBasis && <option value={p.exemptionId!}>{p.exemption?.text} — zapisany wybór historyczny</option>}{data.catalog.exemptions.map(e => <option key={e.id} value={e.id}>{e.text}</option>)}</select></label>
        {p.exemptionMode === 'Explicit' && !p.exemptionId && <><label>Rodzaj własnej podstawy<select value={p.exemption?.kind ?? 'PolishLaw'} onChange={e => patch({ exemption: { kind: e.target.value as 'PolishLaw', text: p.exemption?.text ?? '' } })}><option value="PolishLaw">A — przepis ustawy</option><option value="EuDirective">B — dyrektywa</option><option value="OtherLegalBasis">C — inna podstawa</option></select></label><label>Własna treść podstawy<input value={p.exemption?.text ?? ''} maxLength={256} onChange={e => patch({ exemption: { kind: p.exemption?.kind ?? 'PolishLaw', text: e.target.value } })} /></label></>}
        <div><button type="button" onClick={() => { void save(isCompany, false); }}>Zapisz {isCompany ? 'ustawienia firmy' : 'moje preferencje'}</button><button type="button" onClick={() => { void save(isCompany, true); }}>{isCompany ? 'Przywróć ustawienia systemowe' : 'Resetuj moje preferencje'}</button></div>
      </fieldset>
      {isCompany && !data.canManageCompany && <p>Ustawienia firmy może zmieniać administrator firmy.</p>}
    </section>;
  };
  return <main className="vat-settings-page"><h1>Ustawienia VAT</h1><p>Dostępność stawek jest preferencją firmy. Zmiany dotyczą nowych wyborów i nie zmieniają zapisanych dokumentów.</p>{error && <p role="alert">{error}</p>}{notice && <p role="status">{notice}</p>}<p>Domyślny VAT dla nowych pozycji: <strong>{data.defaultCode ?? 'wymagany ręczny wybór'}</strong></p><div className="vat-settings-columns">{editor(true)}{editor(false)}</div></main>;
}
