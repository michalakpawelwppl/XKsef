import { useEffect, useId, useMemo, useRef, useState } from 'react';
import { useBlocker } from 'react-router';
import { useSession } from '../../platform/session/SessionProvider';
import { ApiError } from '../../platform/api/ApiError';
import { ProductPermissions } from '../products/ProductPermissions';
import { SellerProfileClient, profileErrorMessage, profileIssues, profileValidationIssues } from './SellerProfileClient';
import type { ProfileAddress, ProfileData, ProfileValidationIssue } from './SellerProfileClient';
import { acceptServer, editProfile, loadProfile, profileDirty, savedProfile, sendProfile } from './profileEditor';
import type { ProfileEditor } from './profileEditor';
const profilePermission = ['SellerProfile.Manage'];

export function SellerProfilePage() {
  const { state } = useSession();
  return state.activeTenantId ? <ProfileForm key={`${state.sessionGeneration}:${state.tenantGeneration}:${state.activeTenantId}`} /> : <main><h1>Profil sprzedawcy</h1><p>Wybierz firmę.</p></main>;
}
function ProfileForm() {
  const { api, state, store } = useSession();
  const client = useMemo(() => new SellerProfileClient(api), [api]);
  const [editor, setEditor] = useState<ProfileEditor | null>(null), [error, setError] = useState(''), [notice, setNotice] = useState('');
  const [busy, setBusy] = useState(false), [permissions, setPermissions] = useState(false), [canManage, setCanManage] = useState(false);
  const [serverIssues, setServerIssues] = useState<ProfileValidationIssue[]>([]), [feedbackFocus, setFeedbackFocus] = useState(0);
  const feedback = useRef<HTMLUListElement>(null), formId = useId();
  useEffect(() => { if (feedbackFocus) feedback.current?.focus(); }, [feedbackFocus]);
  const current = useRef(editor); current.current = editor;
  const lifetime = useRef(new AbortController()), generation = useRef(0);
  const request = useRef<AbortController | null>(null);
  const contactKeys = useRef<string[]>([]), contactSequence = useRef(0);
  while (editor && contactKeys.current.length < editor.data.contacts.length) contactKeys.current.push(`contact-${++contactSequence.current}`);
  const opening = useRef(api.context.capture('tenant'));
  const active = (n: number) => !lifetime.current.signal.aborted && generation.current === n && api.context.isCurrent(opening.current);
  const leave = () => window.confirm('Opuścić profil i utracić niezapisane dane oraz informacje o wyniku zapisu?');
  const blocker = useBlocker(() => profileDirty(current.current));
  useEffect(() => { if (blocker.state === 'blocked') { if (leave()) blocker.proceed(); else blocker.reset(); } }, [blocker]);
  useEffect(() => store.registerLeaveGuard(() => !profileDirty(current.current) || leave()), [store]);
  useEffect(() => { const unload = (e: BeforeUnloadEvent) => { if (profileDirty(current.current)) e.preventDefault(); }; window.addEventListener('beforeunload', unload); return () => window.removeEventListener('beforeunload', unload); }, []);
  useEffect(() => {
    const life = new AbortController(), c = new AbortController(); lifetime.current = life; request.current = c; const n = ++generation.current;
    void client.read(c.signal).then(p => { if (!c.signal.aborted && active(n)) { setEditor(loadProfile(p)); setCanManage(p.canManage); } }).catch(e => { if (!c.signal.aborted && active(n)) setError(profileErrorMessage(e)); });
    return () => { life.abort(); c.abort(); request.current?.abort(); generation.current++; };
  }, [api, client]);
  const admin = state.tenants.find(t => t.id === state.activeTenantId)?.role === 'Admin';
  function change(patch: Partial<ProfileData>) { setEditor(s => s ? editProfile(s, { ...s.data, ...patch }) : s); if (serverIssues.length) { setServerIssues([]); setError(''); } }
  async function save() {
    if (!current.current || busy || !canManage || current.current.unknown) return;
    if (profileIssues(current.current.data, current.current.base.data).length) { setFeedbackFocus(n => n + 1); return; }
    const sent = sendProfile(current.current); current.current = sent; setEditor(sent); setBusy(true); setError(''); setNotice(''); setServerIssues([]);
    const n = ++generation.current, c = new AbortController(); request.current?.abort(); request.current = c;
    try { const p = await client.write(sent.sent!.request, c.signal); if (active(n)) { setEditor(s => s ? savedProfile(s, p) : s); setCanManage(p.canManage); setNotice('Zapisano profil sprzedawcy.'); } }
    catch (e) { if (active(n)) {
      const unknown = !(e instanceof ApiError) || e.mutationOutcomeUnknown;
      setEditor(s => s ? { ...s, unknown } : s);
      setError(unknown ? 'Wynik zapisu jest nieznany. Zachowano wysłane i lokalne dane. Pobierz aktualny profil do porównania przed kolejnym zapisem.' : profileErrorMessage(e));
      if (!unknown && e instanceof ApiError && e.status === 400 && e.details.issues?.length) { setServerIssues(e.details.issues.map(i => ({ path: i.path, message: `${profileFieldLabel(i.path)}: ${i.message}` }))); setError('Sprawdź wskazane pola profilu sprzedawcy.'); setFeedbackFocus(n => n + 1); }
      if (e instanceof ApiError && e.status === 403) {
        setCanManage(false);
        try { const p = await client.read(c.signal); if (active(n)) setCanManage(p.canManage); }
        catch (readError) { if (active(n) && readError instanceof ApiError && readError.status === 403) { setEditor(null); current.current = null; } }
      }
    } } finally { if (active(n)) setBusy(false); }
  }
  async function compare() {
    if (busy) return; setBusy(true); setNotice(''); const n = ++generation.current, c = new AbortController(); request.current?.abort(); request.current = c;
    try { const p = await client.read(c.signal); if (active(n)) { setCanManage(p.canManage); setEditor(s => s ? { ...s, server: p } : loadProfile(p)); } }
    catch (e) { if (active(n)) { setError(profileErrorMessage(e)); if (e instanceof ApiError && e.status === 403) { setEditor(null); current.current = null; setCanManage(false); } } }
    finally { if (active(n)) setBusy(false); }
  }
  function useServer() {
    const s = current.current; if (!s?.server) return; const revision = s.revision;
    if (profileDirty(s) && !window.confirm('Zastąpić lokalne dane odczytanym profilem? Niezapisane zmiany zostaną utracone.')) return;
    setEditor(value => value ? acceptServer(value, revision) : value); setError(''); setServerIssues([]); setNotice('Przyjęto odczytany profil jako podstawę edycji.');
  }
  const issues = editor ? profileValidationIssues(editor.data, editor.base.data) : [];
  const groupedIssues = new Map<string, string[]>();
  for (const issue of [...issues, ...serverIssues]) { const messages = groupedIssues.get(issue.path) ?? []; if (!messages.includes(issue.message)) messages.push(issue.message); groupedIssues.set(issue.path, messages); }
  const fieldId = (path: string) => `${formId}-${path.replace(/[^A-Za-z0-9-]/g, '-')}`;
  const errorId = (path: string) => `${fieldId(path)}-error`;
  const validationProps = (path: string) => ({ id: fieldId(path), 'aria-invalid': groupedIssues.has(path) || undefined, 'aria-describedby': groupedIssues.has(path) ? errorId(path) : undefined });
  const address = (key: 'address' | 'correspondenceAddress', title: string) => {
    const a = editor!.data[key];
    return <fieldset><legend>{title}</legend>{!a ? <button type="button" onClick={() => change({ [key]: { countryCode: '', line1: null, line2: null, gln: null } })}>Dodaj {title.toLowerCase()}</button> : <>
      {([['countryCode', 'Kod kraju'], ['line1', 'Linia 1'], ['line2', 'Linia 2'], ['gln', 'GLN']] as const).map(([field, label]) => <label key={field}>{title} — {label}<input {...validationProps(`data.${key}.${field}`)} value={a[field] ?? ''} onChange={e => change({ [key]: { ...a, [field]: e.target.value } })} /></label>)}
      <button type="button" onClick={() => { if (!Object.values(a).some(Boolean) || window.confirm(`Usunąć ${title.toLowerCase()}?`)) change({ [key]: null }); }}>Usuń {title.toLowerCase()}</button>
    </>}</fieldset>;
  };
  return <main className="vat-settings-page seller-profile-page"><h1>Profil sprzedawcy</h1>
    <p>Dane firmy do nowych faktur. Zmiana profilu nie zmienia zapisanych dokumentów.</p>
    {admin && <button type="button" onClick={() => setPermissions(true)}>Uprawnienia profilu sprzedawcy</button>}
    {permissions && <ProductPermissions permissions={profilePermission} title="Uprawnienia profilu sprzedawcy" close={() => setPermissions(false)} changed={() => { setNotice('Zmieniono uprawnienia. Pobierz aktualny profil, aby sprawdzić dostęp.'); }} />}
    {error && <p role="alert">{error}</p>}{notice && <p role="status">{notice}</p>}
    {!editor ? <><p>{error ? 'Profil jest niedostępny.' : 'Wczytywanie…'}</p><button disabled={busy} onClick={() => void compare()}>Pobierz profil</button></> : <>
      <label>NIP<input readOnly value={editor.base.nip} /></label>
      <p>{editor.base.status === 'Missing' ? 'Brak profilu sprzedawcy. Możesz zapisać również niekompletny profil.' : 'Profil sprzedawcy istnieje. Kompletność faktury jest sprawdzana osobno.'}</p>
      {!canManage && <p>Profil tylko do odczytu. Do zmiany danych wymagane jest SellerProfile.Manage.</p>}
      <form onSubmit={e => { e.preventDefault(); void save(); }} noValidate>
        <fieldset disabled={!canManage}>
          <label>Nazwa sprzedawcy<input {...validationProps('data.name')} value={editor.data.name ?? ''} onChange={e => change({ name: e.target.value })} /></label>
          {editor.base.status === 'Missing' && editor.base.suggestedName && <button type="button" onClick={() => change({ name: editor.base.suggestedName! })}>Użyj proponowanej nazwy</button>}
          {address('address', 'Adres')}{address('correspondenceAddress', 'Adres korespondencyjny')}
          <label>EORI<input {...validationProps('data.eori')} value={editor.data.eori ?? ''} onChange={e => change({ eori: e.target.value })} /></label>
          <fieldset {...validationProps('data.contacts')} tabIndex={-1}><legend>Kontakty</legend>{editor.data.contacts.map((contact, i) => <fieldset key={contactKeys.current[i]}><legend>Kontakt {i + 1}</legend>
            <label>E-mail kontaktu {i + 1}<input {...validationProps(`data.contacts[${i}].email`)} type="text" inputMode="email" value={contact.email ?? ''} onChange={e => change({ contacts: editor.data.contacts.map((c, j) => i === j ? { ...c, email: e.target.value } : c) })} /></label>
            <button type="button" onClick={() => change({ contacts: editor.data.contacts.map((c, j) => i === j ? { ...c, email: null } : c) })}>Usuń e-mail kontaktu {i + 1}</button>
            <label>Telefon kontaktu {i + 1}<input {...validationProps(`data.contacts[${i}].phone`)} value={contact.phone ?? ''} onChange={e => change({ contacts: editor.data.contacts.map((c, j) => i === j ? { ...c, phone: e.target.value } : c) })} /></label>
            <button type="button" disabled={i === 0} onClick={() => { const contacts = [...editor.data.contacts]; [contacts[i - 1], contacts[i]] = [contacts[i], contacts[i - 1]]; [contactKeys.current[i - 1], contactKeys.current[i]] = [contactKeys.current[i], contactKeys.current[i - 1]]; change({ contacts }); }}>Przesuń kontakt {i + 1} w górę</button>
            <button type="button" onClick={() => { if (!contact.email && !contact.phone || window.confirm(`Usunąć kontakt ${i + 1}?`)) { contactKeys.current.splice(i, 1); change({ contacts: editor.data.contacts.filter((_, j) => i !== j) }); } }}>Usuń kontakt {i + 1}</button>
          </fieldset>)}<button type="button" disabled={editor.data.contacts.length >= 3} onClick={() => change({ contacts: [...editor.data.contacts, { email: null, phone: null }] })}>Dodaj kontakt</button></fieldset>
        </fieldset>
        {groupedIssues.size > 0 && <ul ref={feedback} tabIndex={-1} aria-label="Błędy profilu">{[...groupedIssues].map(([path, messages]) => <li key={path} id={errorId(path)}><a href={'#' + fieldId(path)} onClick={e => { e.preventDefault(); (document.getElementById(fieldId(path)) ?? feedback.current)?.focus(); }}>{messages.join(' ')}</a></li>)}</ul>}
        <button type="submit" disabled={busy || !canManage || editor.unknown || issues.length > 0}>Zapisz profil</button>
      </form>
      <button disabled={busy} onClick={() => void compare()}>Pobierz aktualny profil do porównania</button>
      {editor.server && <section aria-label="Porównanie profilu"><h2>Porównanie profilu</h2><p>Zgodność danych nie potwierdza wykonania Twojego zapisu. Przyjęcie odczytu zastępuje lokalną edycję i pozwala rozpocząć nowy zapis.</p>
        <ProfileValues label="Dane przed zapisem" data={editor.base.data} />{editor.sent && <ProfileValues label="Stan w chwili zapisu" data={editor.sent.data} />}<ProfileValues label="Dane lokalne" data={editor.data} /><ProfileValues label="Dane odczytane" data={editor.server.data} />
        <button disabled={busy} onClick={useServer}>Przyjmij odczytany profil</button><button onClick={() => setEditor(s => s ? { ...s, server: null } : s)}>Zamknij porównanie</button>
      </section>}
    </>}
  </main>;
}
function profileFieldLabel(path: string) {
  if (path === 'data.name') return 'Nazwa sprzedawcy'; if (path === 'data.eori') return 'EORI'; if (path === 'data.contacts') return 'Kontakty';
  const contact = /^data\.contacts\[(\d+)\]\.(email|phone)$/.exec(path);
  if (contact) return `Kontakt ${Number(contact[1]) + 1} — ${contact[2] === 'email' ? 'E-mail' : 'Telefon'}`;
  const address = /^data\.(address|correspondenceAddress)\.(countryCode|line1|line2|gln)$/.exec(path);
  if (address) return `${address[1] === 'address' ? 'Adres' : 'Adres korespondencyjny'} — ${{ countryCode: 'Kod kraju', line1: 'Linia 1', line2: 'Linia 2', gln: 'GLN' }[address[2]]}`;
  return 'Dane profilu';
}
function ProfileValues({ label, data }: { label: string; data: ProfileData | null }) {
  const a = (x: ProfileAddress | null) => x ? [x.countryCode, x.line1, x.line2, x.gln].filter(v => v !== null).join(' · ') : 'Brak';
  return <section aria-label={label}><h3>{label}</h3>{!data ? <p>Brak profilu</p> : <dl><dt>Nazwa</dt><dd>{data.name ?? 'Brak'}</dd><dt>Adres</dt><dd>{a(data.address)}</dd><dt>Adres korespondencyjny</dt><dd>{a(data.correspondenceAddress)}</dd><dt>EORI</dt><dd>{data.eori ?? 'Brak'}</dd><dt>Kontakty</dt><dd>{data.contacts.map((c, i) => <p key={i}>{i + 1}. {c.email ?? 'Bez e-mail'} · {c.phone ?? 'Bez telefonu'}</p>)}</dd></dl>}</section>;
}
