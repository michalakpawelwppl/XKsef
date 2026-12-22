import { useCallback, useEffect, useMemo, useReducer, useRef, useState } from 'react';
import { flushSync } from 'react-dom';
import { useBlocker, useLocation, useNavigate, useParams } from 'react-router';
import type { GridApi } from 'ag-grid-community';
import { useSession } from '../../platform/session/SessionProvider';
import { ApiError, errorMessage } from '../../platform/api/ApiError';
import { ContractorApiClient } from '../contractors/ContractorApiClient';
import type { ContractorDto, GusContractorDto, GusIdentifierType } from '../contractors/ContractorApiContracts';
import { ContractorDialog } from '../contractors/ContractorDialog';
import { GusSearchDialog } from '../contractors/GusSearchDialog';
import { GusResultsDialog } from '../contractors/GusResultsDialog';
import { SalesApiClient } from './SalesApiClient';
import { useInvoiceProducts } from './useInvoiceProducts';
import { newDraft, reducer } from './formState';
import type { FormState, FormAction } from './formState';
import { LineGrid } from './LineGrid';
import type { LineGridRow } from './lineGridRows';
import { useCalculation } from './useCalculation';
import { inputDecimal } from './exact';
import type { Basis, Draft, Invoice, Issue, Options, Party } from './types';
import { displayMoney } from './format';
import { BuyerLookup } from './BuyerLookup';
import { detachBuyer, isOneOffBuyer } from './buyer';
import { SellerSummary } from './SellerSummary';

const leave = () => window.confirm('Masz niezapisane zmiany. Opuścić formularz bez zapisu?');
const today = () => new Date().toLocaleDateString('sv-SE');
const partyFromContractor = (c: ContractorDto): Party => ({ name: c.fullName, identifierKind: c.nip ? 'Nip' : c.euVatNumber ? 'EuVat' : c.otherTaxNumber ? 'Other' : 'None', identifier: c.nip ?? c.euVatNumber?.slice(2) ?? c.otherTaxNumber, identifierCountryCode: c.euVatNumber?.slice(0, 2), sourceContractorId: c.id,
  address: c.addresses[0] ? { countryCode: c.addresses[0].countryCode, line1: [c.addresses[0].street, c.addresses[0].buildingNumber, c.addresses[0].apartmentNumber ? '/' + c.addresses[0].apartmentNumber : ''].filter(Boolean).join(' '), line2: `${c.addresses[0].postalCode} ${c.addresses[0].city}` } : null });
export function SalesInvoiceForm() {
  const form = useRef<HTMLElement>(null);
  useEffect(() => { form.current?.closest('.workspace')?.scrollTo({ top: 0 }); }, []);
  const { id } = useParams(), navigate = useNavigate(), location = useLocation(), { api, store } = useSession();
  const client = useMemo(() => new SalesApiClient(api), [api]), contractorsApi = useMemo(() => new ContractorApiClient(api), [api]);
  const [state, dispatch] = useReducer((s: FormState | null, a: FormAction): FormState | null => reducer(s, a), null);
  // Reducer is called only after the load action creates the document.
  const [options, setOptions] = useState<Options | null>(null), [invoice, setInvoice] = useState<Invoice | null>(null);
  const [error, setError] = useState(''), [notice, setNotice] = useState(''), [serverIssues, setIssues] = useState<Issue[]>([]), [saving, setSaving] = useState(false);
  const [contractors, setContractors] = useState<readonly ContractorDto[]>([]), [addingContractor, setAddingContractor] = useState(false);
  const buyerSearch = useRef<HTMLInputElement>(null);
  const [gus, setGus] = useState(false), [gusLoading, setGusLoading] = useState(false), [gusError, setGusError] = useState<string | null>(null), [gusResults, setGusResults] = useState<readonly GusContractorDto[] | null>(null);
  const [currency, setCurrency] = useState('');
  const opening = useMemo(() => api.context.capture('tenant'), [api]);
  const documentId = useRef(id ?? crypto.randomUUID()), current = useRef(state); current.current = state;
  const pending = useRef<{ operation: string; draft: Draft; revision: number } | null>(null), controllers = useRef(new Set<AbortController>());
  const savingRequest = useRef(false), conversions = useRef(new Set<Promise<boolean>>());
  const sourceConflict = useRef(false);
  const grid = useRef<GridApi<LineGridRow> | null>(null), currencyDialog = useRef<HTMLDialogElement>(null), gusController = useRef<AbortController | null>(null);
  const dirty = !!state && state.revision !== state.savedRevision;
  const editable = !!options && (invoice ? invoice.documentStatus === 'Draft' && invoice.allowedActions.some(a => a.action === 'updateDraft' && a.allowed) : options.allowedActions.some(a => a.action === 'create' && a.allowed));
  async function editorBarrier() {
    flushSync(() => grid.current?.stopEditing());
    while (conversions.current.size) if ((await Promise.all([...conversions.current])).some(succeeded => !succeeded)) return false;
    return true;
  }
  const products = useInvoiceProducts({current,dispatch,state,options,editable,invoiceId:documentId.current,invoice,barrier:editorBarrier,locked:() => savingRequest.current || !!pending.current || sourceConflict.current,report:setError});
  const blocker = useBlocker(() => !!current.current && (current.current.revision !== current.current.savedRevision || (grid.current?.getEditingCells().length ?? 0) > 0));
  useEffect(() => { if (blocker.state === 'blocked') { if (leave()) blocker.proceed(); else blocker.reset(); } }, [blocker]);
  useEffect(() => { const guard = () => !current.current || (current.current.revision === current.current.savedRevision && !(grid.current?.getEditingCells().length ?? 0)) || leave(); return store.registerLeaveGuard(guard); }, [store]);
  useEffect(() => { const unload = (e: BeforeUnloadEvent) => { if (current.current && (current.current.revision !== current.current.savedRevision || (grid.current?.getEditingCells().length ?? 0) > 0)) e.preventDefault(); }; window.addEventListener('beforeunload', unload); return () => window.removeEventListener('beforeunload', unload); }, []);
  useEffect(() => {
    const c = new AbortController(); documentId.current = id ?? documentId.current;
    void Promise.all([client.options(c.signal), id ? client.get(id, c.signal) : Promise.resolve(null)]).then(([o, loaded]) => {
      if (c.signal.aborted) return; setOptions(o); setInvoice(loaded); dispatch({ type: 'load', draft: loaded?.draft ?? newDraft(o, today()), version: loaded?.version, options: o });
    }).catch(e => { if (!c.signal.aborted) setError(errorMessage(e)); });
    void contractorsApi.getContractors(c.signal).then(setContractors).catch(() => { /* Manual buyer remains available. */ });
    return () => { c.abort(); controllers.current.forEach(x => x.abort()); };
  }, [id, client, contractorsApi]);
  useEffect(() => { if (currency) currencyDialog.current?.showModal(); }, [currency]);
  const { result, warning } = useCalculation(state, options, client, editable);
  const patch = useCallback((values: Partial<Draft>) => { const s = current.current; if (s) dispatch({ type: 'draft', draft: { ...s.draft, ...values } }); }, []);
  const add = useCallback(() => dispatch({ type: 'add' }), []);
  const selectContractor = (c: ContractorDto) => { patch({ buyer: partyFromContractor(c) });  };
  async function convert(lineId: string, basis: Basis): Promise<boolean> {
    const s = current.current; if (!s || !editable || Object.keys(s.invalid).length) return false;
    const c = new AbortController(); controllers.current.add(c); setError('');
    try { const r = await client.convert(s.draft, lineId, basis, c.signal); if (c.signal.aborted) return false; if (current.current?.revision !== s.revision) { setNotice('Pominięto konwersję nieaktualnej rewizji.'); return false; } if (!r.succeeded) { setError(r.message); return false; } flushSync(() => patch({ lines: s.draft.lines.map(l => l.id === lineId ? r.convertedLine : l) })); return true; }
    catch (e) { if (!c.signal.aborted) setError(errorMessage(e)); return false; } finally { controllers.current.delete(c); }
  }
  async function save() {
    if (savingRequest.current || !editable) return;
    try { await products.wait(); } catch(e) { setError(errorMessage(e)); return; }
    if (savingRequest.current) return;
    savingRequest.current = true;
    const c = new AbortController(); controllers.current.add(c); setSaving(true); setError(''); setIssues([]);
    let version: string | null = null;
    try {
      // Commit the native editor through the reducer and render its validation
      // before capturing any payload. No timer or asynchronous grid event barrier.
      flushSync(() => grid.current?.stopEditing());
      while (conversions.current.size) if ((await Promise.all([...conversions.current])).some(succeeded => !succeeded)) return;
      const s = current.current; if (c.signal.aborted || !s || Object.keys(s.invalid).length) return;
      version = s.version;
      if (!version && !pending.current) pending.current = { operation: crypto.randomUUID(), draft: structuredClone(s.draft), revision: s.revision };
      const attempt = pending.current;
      const saved = version ? await client.update(documentId.current, version, s.draft, c.signal) : await client.create(documentId.current, attempt!.operation, attempt!.draft, c.signal);
      const revision = version ? s.revision : attempt!.revision;
      if (c.signal.aborted) return; pending.current = null; sourceConflict.current = false; setInvoice(saved); dispatch({ type: 'saved', invoice: saved, revision, sentDraft: version ? s.draft : attempt!.draft }); setNotice('Zapisano projekt.');
      if (current.current?.revision === revision) { current.current = { ...s, savedRevision: revision }; void navigate('/app/invoices/sales', { state: { salesInvoiceQuery: location.state?.salesInvoiceQuery } }); }
    } catch (e) { if (!c.signal.aborted) { setError(errorMessage(e)); if (e instanceof ApiError) { setIssues([...(e.details.issues ?? [])]); if (!version && [400, 422].includes(e.status)) pending.current = null; if (version && (e.status === 409 || e.mutationOutcomeUnknown)) sourceConflict.current = true; if (e.status === 409) setNotice('Konflikt wersji lub operacji. Zachowano lokalne dane. Otwórz aktualny projekt w osobnej karcie przed dalszym zapisem.'); } } }
    finally { savingRequest.current = false; controllers.current.delete(c); if (!c.signal.aborted) setSaving(false); }
  }
  async function fetchGus(kind: GusIdentifierType, identifier: string) {
    const s = current.current; const c = new AbortController(); controllers.current.add(c); setGusLoading(true); setGusError(null);
    gusController.current?.abort(); gusController.current = c;
    try { const r = await contractorsApi.getFromGus(kind, identifier, c.signal); if (current.current?.revision === s?.revision) { setGusResults(r); setGus(false); } else setGusError('Dane formularza zmieniły się. Ponów pobranie.'); }
    catch (e) { if (!c.signal.aborted) setGusError(errorMessage(e)); } finally { controllers.current.delete(c); if (!c.signal.aborted) setGusLoading(false); }
  }
  async function createdContractor(savedId?: string) {
    setAddingContractor(false); if (!savedId) return;
    const revision = current.current?.revision, c = new AbortController(); controllers.current.add(c);
    try { const contractor = await contractorsApi.getContractor(savedId, c.signal); setContractors(xs => [...xs.filter(x => x.id !== contractor.id), contractor]); if (current.current?.revision === revision) selectContractor(contractor); else setNotice('Dodano kontrahenta. Formularz zmienił się w czasie pobierania danych; wybierz go z listy.'); }
    catch (e) { if (!c.signal.aborted) setError(errorMessage(e)); } finally { controllers.current.delete(c); }
  }
  if (!state || !options) return <main ref={form} className="sales-form"><h1>Faktura sprzedaży</h1>{error ? <p role="alert">{error}</p> : <p>Wczytywanie…</p>}</main>;
  if (!invoice && !editable) return <main ref={form} className="sales-form"><h1>Faktura sprzedaży</h1><p role="alert">Brak uprawnień do tworzenia projektu.</p></main>;
  const d = state.draft, buyer = d.buyer, invalid = Object.keys(state.invalid).length > 0;
  const calculation = editable ? result : { totals: invoice!.totals, lines: invoice!.lineResults, taxSummaries: invoice!.taxSummaries, isComplete: invoice!.calculationComplete, issues: [...invoice!.missingData, ...invoice!.calculationIssues], resultsBeforeGlobalDiscount: false };
  const calculationIssues = calculation?.issues ?? [];

const visibleCalculationIssues = calculationIssues.filter(issue => {
    if (!editable) return true;

    const match = /^lines\[([^\]]+)\]\.([^.\[]+)/.exec(issue.path);

    if (!match) return true;

    const [, lineId, field] = match;

    return !!state.touchedFields?.[`${lineId}.${field}`];
});

const issues = [
    ...serverIssues,
    ...visibleCalculationIssues
];
  const fieldIssues = (path: string) => issues.filter(i => i.path === path).map(i => i.message).join(' ');
  const sellerChanged = d.seller && (d.seller.name !== options.seller.name || d.seller.identifier !== options.seller.identifier);
  const linked = contractors.find(c => c.id === buyer?.sourceContractorId);
  const buyerChanged = linked && JSON.stringify(partyFromContractor(linked).address) !== JSON.stringify(buyer?.address) || linked && (linked.fullName !== buyer?.name || partyFromContractor(linked).identifier !== buyer?.identifier);
  return <main ref={form} className="sales-form">
    <header className="sales-form-heading"><h1>{invoice ? 'Faktura sprzedaży' : 'Nowa faktura sprzedaży'}</h1></header>
    <SellerSummary seller={d.seller} />
    {sellerChanged && <p>Snapshot różni się od bieżących danych firmy. <button disabled={!editable} onClick={() => patch({ seller: options.seller })}>Odśwież dane sprzedawcy</button></p>}
    {error && <p className="error-message" role="alert">{error}</p>}{notice && <p role="status">{notice}</p>}{warning && <p className="error-message" role="alert">{warning}</p>}
    {!editable && <p>Dokument tylko do odczytu. Wyniki pochodzą z zapisanego dokumentu ({invoice?.calculationVersion}).</p>}
    {editable && invoice && invoice.calculationVersion !== 'sales-v4' && <p>Podgląd bieżących obliczeń sales-v4. Zapisane wyniki starszej wersji pozostają niezmienione do zapisu projektu.</p>}
    {!!d.globalDiscount && <p className="error-message" role="alert">Dokument zawiera zachowane żądanie rabatu globalnego. Obsługa jest odłożona; dodatni rabat blokuje zatwierdzenie. Nie można go edytować w tym formularzu.</p>}
    <fieldset disabled={!editable} className="sales-header-fields"><legend>Dane dokumentu</legend>
      <label>Typ<input value="Faktura VAT" readOnly /></label><label>Seria<select value={d.numberSeriesId ?? ''} onChange={e => patch({ numberSeriesId: e.target.value || null })}><option value="">Bez serii</option>{!options.series.some(s => s.id === d.numberSeriesId) && d.numberSeriesId && <option value={d.numberSeriesId}>Zachowana nieaktywna seria</option>}{options.series.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}</select></label>
      <label className={d.plannedIssueDate && d.plannedIssueDate > today() ? 'sales-future-date' : ''}>Data wystawienia<input type="date" value={d.plannedIssueDate ?? ''} onChange={e => patch({ plannedIssueDate: e.target.value || null, ...(d.saleDateMode === 'SameAsIssueDate' ? { saleDate: e.target.value || null } : {}) })} /></label>
      <label>Waluta<select value={d.currency} onChange={e => setCurrency(e.target.value)}>{!options.currencies.includes(d.currency) && <option value={d.currency}>{d.currency} — obliczenia nieobsługiwane</option>}{options.currencies.map(c => <option key={c}>{c}</option>)}</select></label>
      <label>Metoda VAT<select value={d.vatMethod} onChange={e => patch({ vatMethod: e.target.value as Draft['vatMethod'] })}>{[['PerLineNet','Od netto pozycji'],['PerLineGross','Od brutto pozycji'],['ByNetTotals','Od sum netto według stawek'],['ByGrossTotals','Od sum brutto według stawek']].map(([v,n]) => <option key={v} value={v}>{n}</option>)}</select></label>
      <div className="sales-sale-date-fields">
      <label>Data sprzedaży — sposób<select value={d.saleDateMode ?? 'Unknown'} onChange={e => patch({ saleDateMode: e.target.value, ...(e.target.value === 'SameAsIssueDate' ? { saleDate: d.plannedIssueDate } : {}) })}>{[['SameAsIssueDate','Jak wystawienia'],['CommonDate','Wspólna data'],['Period','Okres'],['PerLine','Według pozycji'],['NotDetermined','Nieustalona'],['Unknown','Brak danych']].map(([v,n]) => <option key={v} value={v}>{n}</option>)}</select></label>
      {d.saleDateMode === 'CommonDate' && <label>Data sprzedaży<input type="date" value={d.saleDate ?? ''} onChange={e => patch({ saleDate: e.target.value || null })} /></label>}
      {d.saleDateMode === 'Period' && <><label>Sprzedaż od<input type="date" value={d.salePeriod?.from ?? ''} onChange={e => patch({ salePeriod: { from: e.target.value || null, to: d.salePeriod?.to ?? null } })} /></label><label>Sprzedaż do<input type="date" value={d.salePeriod?.to ?? ''} onChange={e => patch({ salePeriod: { from: d.salePeriod?.from ?? null, to: e.target.value || null } })} /></label></>}
      </div>
    </fieldset>
    <fieldset disabled={!editable} className="sales-buyer"><legend>Nabywca</legend><div className="sales-buyer-tools"><BuyerLookup contractors={contractors} onSelect={selectContractor} inputRef={buyerSearch} /></div>
      <div className="sales-buyer-actions">
      <button className="sales-small-button" onClick={() => setAddingContractor(true)}>Dodaj i wstaw</button>
      <button className="sales-small-button" onClick={() => {setGusError(null);setGus(true);}}>Wyszukaj w GUS</button>
      <label className="sales-one-off"><input type="checkbox" checked={isOneOffBuyer(buyer)} onChange={e => { if (e.target.checked) patch({ buyer: detachBuyer(buyer) }); else { buyerSearch.current?.focus(); setNotice('Wybierz kontrahenta z kartoteki, aby powi?za? nabywc?. Dane nabywcy zachowano.'); } }} />Nabywca jednorazowy</label>
      </div><div className="sales-buyer-fields">
      <label>Nazwa nabywcy<input value={buyer?.name ?? ''} onChange={e => patch({ buyer: { ...buyer, name: e.target.value, identifierKind: buyer?.identifierKind ?? 'Nip', identifier: buyer?.identifier ?? null } })} /></label>
      <label>Identyfikator<select value={buyer?.identifierKind ?? 'Nip'} onChange={e => patch({ buyer: { ...buyer, name: buyer?.name ?? '', identifier: buyer?.identifier ?? null, identifierKind: e.target.value } })}>{[['Nip','NIP'],['EuVat','VAT UE'],['Other','Inny'],['None','Brak']].map(([v,n]) => <option key={v} value={v}>{n}</option>)}</select></label>
      <label>Numer identyfikatora<input value={buyer?.identifier ?? ''} onChange={e => patch({ buyer: { ...buyer, name: buyer?.name ?? '', identifierKind: buyer?.identifierKind ?? 'Nip', identifier: e.target.value || null } })} /><small>{fieldIssues('buyer.identifier')}</small></label>
      {buyer?.identifierKind === 'EuVat' && <label>Kraj VAT UE<input value={buyer.identifierCountryCode ?? ''} maxLength={2} onChange={e => patch({ buyer: { ...buyer, identifierCountryCode: e.target.value.toUpperCase() } })} /></label>}
      <label>Adres nabywcy<input value={buyer?.address?.line1 ?? ''} onChange={e => patch({ buyer: { ...buyer, name: buyer?.name ?? '', identifierKind: buyer?.identifierKind ?? 'Nip', identifier: buyer?.identifier ?? null, address: { ...buyer?.address, countryCode: buyer?.address?.countryCode ?? 'PL', line1: e.target.value } } })} /></label>
      <label>Kod i miejscowość<input value={buyer?.address?.line2 ?? ''} onChange={e => patch({ buyer: { ...buyer!, address: { ...buyer?.address, countryCode: buyer?.address?.countryCode ?? 'PL', line1: buyer?.address?.line1 ?? '', line2: e.target.value } } })} /></label>
      {buyer?.address && <label>Kraj adresu<input value={buyer.address.countryCode} maxLength={2} onChange={e => patch({ buyer: { ...buyer, address: { ...buyer.address!, countryCode: e.target.value.toUpperCase() } } })} /></label>}
      </div>{buyerChanged && <p>Dane dokumentu różnią się od kartoteki. <button onClick={() => linked && selectContractor(linked)}>Odśwież z kartoteki</button></p>}
    </fieldset>
    <section><div className="sales-lines-heading"><h2>Pozycje faktury</h2><button className="sales-add-line" disabled={!editable || d.lines.length >= 10000} onClick={add}>Dodaj pozycję</button>{products.rights.canRead && <button type="button" disabled={!editable || saving || products.busy || !!pending.current || sourceConflict.current} onClick={() => products.openPicker()}>Wybierz produkty</button>}{!products.rights.canRead && editable && <button type="button" disabled={saving || products.busy} onClick={() => void products.recheck()}>Sprawdź dostęp do kartoteki</button>}</div><LineGrid state={state} dispatch={dispatch} disabled={!editable} results={calculation?.lines ?? []} issues={issues} taxCodes={options.taxCodes} catalog={options.referenceCatalog} defaultExemption={options.defaultExemption} convert={(line, basis) => { const task = convert(line, basis); conversions.current.add(task); void task.finally(() => conversions.current.delete(task)); }} duplicate={line => { if (!editable || savingRequest.current || products.busy || pending.current || sourceConflict.current) return; void editorBarrier().then(ok => { if (ok) dispatch({type:'duplicateLine',id:line.id}); }); }} remove={line => { if (!editable) return; void editorBarrier().then(ok => { if (ok) dispatch({type:'removeLine',id:line.id}); }); }} add={add} grid={grid} productTools={{client:products.client,...products.rights,busy:saving || products.busy || !!pending.current || sourceConflict.current,currency:d.currency,choose:products.choose,protect:products.protect,open:products.openPicker,fromLine:products.fromLine,denied:products.readDenied}} />
    </section>
    {d.currency !== 'PLN' && <fieldset disabled={!editable}><legend>Kurs ręczny {d.currency}/PLN</legend><p>Kurs nie jest pobierany automatycznie. Brak kursu nie usuwa wyników handlowych.</p><RateEditor state={state} dispatch={dispatch} /></fieldset>}
    <div className="sales-two-columns"><fieldset disabled={!editable}><legend>Płatność</legend>
      <label>Metoda płatności<select value={d.details.otherPaymentDescription != null ? 'other' : d.details.paymentMethod ?? ''} onChange={e => patch({ details: { ...d.details, paymentMethod: e.target.value && e.target.value !== 'other' ? Number(e.target.value) : null, otherPaymentDescription: e.target.value === 'other' ? '' : null } })}><option value="">Nieustalona</option>{['Gotówka','Karta','Bon','Czek','Kredyt','Przelew','Mobilna'].map((n,i) => <option key={n} value={i + 1}>{n}</option>)}<option value="other">Inna</option></select></label>{d.details.otherPaymentDescription != null && <label>Opis płatności<input value={d.details.otherPaymentDescription} onChange={e => patch({ details: { ...d.details, otherPaymentDescription: e.target.value } })} /></label>}
      <label>Termin płatności<input type="date" value={d.details.paymentTerms?.[0]?.dueDate ?? ''} onChange={e => patch({ details: { ...d.details, paymentTerms: [{ ...d.details.paymentTerms?.[0], dueDate: e.target.value || null }, ...(d.details.paymentTerms?.slice(1) ?? [])] } })} /></label>
      <label>Rachunek<input value={d.details.bankAccounts?.[0]?.number ?? ''} onChange={e => patch({ details: { ...d.details, bankAccounts: e.target.value ? [{ ...d.details.bankAccounts?.[0], number: e.target.value }, ...(d.details.bankAccounts?.slice(1) ?? [])] : (d.details.bankAccounts?.slice(1) ?? []) } })} /></label>
    </fieldset><section><h2>Podsumowanie — {d.currency}</h2>{calculation?.resultsBeforeGlobalDiscount && <p>Wyniki przed rabatem globalnym</p>}
      <table className="sales-summary"><thead><tr><th>Stawka</th><th>Netto</th><th>VAT</th><th>Brutto</th><th>VAT PLN</th></tr></thead><tbody>{calculation?.taxSummaries.map(g => <tr key={g.taxCode}><th>{g.taxCode}</th><td>{displayMoney(g.net)}</td><td>{displayMoney(g.vat)}</td><td>{displayMoney(g.gross)}</td><td>{displayMoney(g.vatPln)}</td></tr>)}</tbody></table>
      {!calculation?.isComplete && <p>Obliczenia niekompletne. Dostępne kwoty handlowe nie oznaczają kompletnego wyniku podatkowego.</p>}
    </section></div>
    {(issues.length > 0 || invalid) && <section className="sales-issues" aria-label="Błędy i braki"><h2>Błędy i braki</h2><ul>{issues.map((i,n) => <li key={n}><button onClick={() => { const line = /lines\[([^\]]+)\]/.exec(i.path)?.[1]; const api = grid.current, node = line ? api?.getRowNode(line) : undefined; if (node?.data?.kind === 'line' && node.rowIndex != null) { api?.ensureNodeVisible(node, 'middle'); api?.setFocusedCell(node.rowIndex, 'description'); } }}>{i.path}: {i.message} ({i.code})</button></li>)}{Object.entries(state.invalid).map(([k,v]) => <li key={k}>{k}: {v}</li>)}</ul></section>}
    <footer className="sales-form-footer"><span aria-live="polite">Netto: {invalid ? '—' : displayMoney(calculation?.totals.net)} · VAT: {invalid ? '—' : displayMoney(calculation?.totals.vat)} · Brutto: {invalid ? '—' : displayMoney(calculation?.totals.gross)} {d.currency} · VAT PLN: {invalid ? '—' : displayMoney(calculation?.totals.vatPln)}</span><span>{dirty ? 'Niezapisane zmiany' : 'Bez niezapisanych zmian'}</span>
      <button className="primary-button" disabled={!editable || saving || invalid} onClick={() => void save()}>Zapisz projekt</button><button className="secondary-button" disabled={!editable || saving || invalid} onClick={() => void save()}>Zapisz i zamknij</button></footer>

    {products.dialogs}
    {currency && <dialog ref={currencyDialog} className="contractor-dialog" onCancel={() => setCurrency('')}><h2>Zmiana waluty na {currency}</h2><p>Ceny nie zostaną przeliczone. Po potwierdzeniu ceny oraz kwotowe rabaty pozycji zostaną oznaczone jako brakujące do uzupełnienia w nowej walucie. Kurs dokumentu zostanie usunięty.</p><button onClick={() => setCurrency('')}>Anuluj</button><button onClick={() => { dispatch({ type: 'draft', clearRate: true, resetPrices: true, draft: { ...d, currency, exchangeRates: [], lines: d.lines.map(l => ({ ...l, unitPrice: null, discount: l.discount && l.discount.kind !== 'Percent' ? { ...l.discount, value: null } : l.discount })) } }); setCurrency(''); }}>Potwierdź i uzupełnij ceny</button></dialog>}
    {addingContractor && <ContractorDialog openingContext={opening} onClose={() => setAddingContractor(false)} onSaved={savedId => void createdContractor(savedId)} />}
    {gus && <GusSearchDialog loading={gusLoading} error={gusError} onSearch={(k,n) => void fetchGus(k,n)} onClose={() => { gusController.current?.abort(); setGusLoading(false); setGus(false); }} />}
    {gusResults && <GusResultsDialog results={gusResults} onClose={() => setGusResults(null)} onSelect={g => { patch({ buyer: { name: g.fullName, identifierKind: g.nip ? 'Nip' : 'None', identifier: g.nip, address: { countryCode: 'PL', line1: [g.address.street,g.address.buildingNumber,g.address.apartmentNumber].filter(Boolean).join(' '), line2: [g.address.postalCode,g.address.city].filter(Boolean).join(' ') } } }); setGusResults(null); }} />}
  </main>;
}
function RateEditor({ state, dispatch }: { state: FormState; dispatch: (a: FormAction) => void }) {
  const draft = state.draft, r = draft.exchangeRates[0], [error, setError] = useState('');
  const raw = { rate: state.raw['rate.rate'] ?? r?.rate ?? '', units: state.raw['rate.units'] ?? r?.quotedUnits ?? '1', date: state.raw['rate.date'] ?? r?.rateDate ?? today() };
  const edit = (field: string, text: string) => dispatch({ type: 'pendingRate', field, text });
  return <><label>Kurs<input inputMode="decimal" value={raw.rate} onChange={e => edit('rate', e.target.value)} /></label><label>Za jednostek<input inputMode="decimal" value={raw.units} onChange={e => edit('units', e.target.value)} /></label><label>Data kursu<input type="date" value={raw.date} onChange={e => edit('date', e.target.value)} /></label><button onClick={() => { try { const rate = inputDecimal(raw.rate,12), units = inputDecimal(raw.units,6); if (!rate || !units || !raw.date || rate.startsWith('-') || units.startsWith('-') || rate === '0' || units === '0') throw new Error(); dispatch({ type: 'draft', clearRate: true, draft: { ...draft, exchangeRates: [{ ...r, id: r?.id ?? crypto.randomUUID(), fromCurrency: draft.currency, toCurrency: 'PLN', rate, quotedUnits: units, source: 'Manual', rateDate: raw.date }] } }); setError(''); } catch { setError('Podaj poprawny dodatni kurs, jednostki i datę.'); } }}>Zastosuj kurs</button><button onClick={() => dispatch({ type: 'draft', clearRate: true, draft: { ...draft, exchangeRates: [] } })}>Usuń kurs</button>{error && <p role="alert">{error}</p>}</>;
}
