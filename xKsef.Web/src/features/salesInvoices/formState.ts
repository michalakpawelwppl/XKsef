import { inputDecimal } from './exact';
import type { Draft, Invoice, Line, Options } from './types';
import { applySelection, consumeSavedProducts, incrementQuantity, pruneProductState } from './productSelection';
import type { AppliedSelection } from './productSelection';
import type { SelectionContext } from './productSources';
import { duplicateDraftLine } from './productSources';
import { applyRefresh, applyCurrency, refreshGroups } from './productRefresh';
import type { Comparison } from './productRefresh';
import type { ResolvedItem } from './productSelection';
export function emptyLine(): Line { return configuredLine(); }
function configuredLine(taxCode = '23', references = false, exemption: unknown = null): Line { return { id: crypto.randomUUID(), description: '', unit: 'szt.', quantity: null, unitPrice: null, priceBasis: 'Net', taxCode, discount: { kind: 'Percent', value: '0' }, ...(references ? { taxSelectionOrigin: 'Default', exemptionMode: 'Inherit', exemptionBasis: taxCode === 'zw' ? exemption : null } : {}) }; }
export function newDraft(options: Options, today: string): Draft { const due = new Date(today + 'T12:00:00'); due.setDate(due.getDate() + 14); return { kind: 'Vat', currency: 'PLN', vatMethod: 'PerLineNet', numberSeriesId: options.series.find(x => x.isDefault)?.id ?? null, plannedIssueDate: today, saleDate: today, saleDateMode: 'CommonDate', seller: options.seller, buyer: null, lines: [configuredLine(options.defaultTaxCode === undefined ? '23' : options.defaultTaxCode ?? '', !!options.referenceCatalog, options.defaultExemption)], exchangeRates: [], globalDiscount: null, globalDiscountBasis: 'Net', details: { paymentMethod: 6, paymentTerms: [{ dueDate: due.toLocaleDateString('sv-SE') }] } }; }
export interface FormState {
    documentKey: string;
    productOperation?: string;
    protectedEmpty?: string[];
    draft: Draft;
    revision: number;
    savedRevision: number;
    version: string | null;
    defaultTaxCode?: string | null;
    defaultExemption?: unknown;
    references?: boolean;
    raw: Record<string, string>;
    invalid: Record<string, string>;
    automaticEmpty?: string[];
    touchedFields?: Record<string, boolean>;
}
// Calculation-only projection: malformed text stays in raw; its previous parsed value is never shown as current money.
export function calculationDraft(state: FormState): Draft {
  if (!Object.keys(state.invalid).length) return state.draft;
  return { ...state.draft, exchangeRates: state.invalid.rate ? [] : state.draft.exchangeRates, lines: state.draft.lines.map(l => ({ ...l,
    quantity: state.invalid[`${l.id}.quantity`] ? null : l.quantity,
    unitPrice: state.invalid[`${l.id}.unitPrice`] ? null : l.unitPrice,
    discount: state.invalid[`${l.id}.discount`] ? { kind: l.discount?.kind ?? 'Percent', value: null } : l.discount,
  })) };
}
export type FormAction = { type: 'load'; draft: Draft; version?: string; options?: Options } | { type: 'add'; automatic?: boolean } | { type: 'touchLine'; id: string } | { type: 'pruneAutomatic'; id: string } | { type: 'draft'; draft: Draft; resetPrices?: boolean; clearRate?: boolean } | { type: 'pendingRate'; field: string; text: string } | { type: 'number'; id: string; field: 'quantity' | 'unitPrice' | 'discount'; text: string; scale: number } | { type: 'saved'; invoice: Invoice; revision: number; sentDraft?: Draft } | { type: 'touchField'; id: string; field: string }
  | { type: 'protectLine'; id: string; protect: boolean }
  | { type: 'productStart'; operationId: string }
  | { type: 'productEnd'; operationId: string }
  | { type: 'duplicateLine'; id: string } | { type: 'removeLine'; id: string }
  | { type: 'sourceApply'; expectedRevision:number; expectedVersion:string|null; documentKey:string; operationId:string; items:ResolvedItem[]; contexts:SelectionContext[]; currency?:string; comparison:Comparison }
  | { type: 'productSelection'; expectedRevision: number; expectedVersion: string|null; documentKey: string; operationId: string; items: AppliedSelection[]; contexts: SelectionContext[]; increments?: string[] };
export function reducer(state: FormState | null, action: FormAction): FormState {
  if (action.type === 'load') return { documentKey: crypto.randomUUID(), defaultTaxCode: action.options?.defaultTaxCode, defaultExemption: action.options?.defaultExemption, references: !!action.options?.referenceCatalog, draft: action.draft, revision: 0, savedRevision: 0, version: action.version ?? null, raw: {}, invalid: {} };
  if (!state) throw new Error('Najpierw wczytaj dokument.');
  if (action.type === 'protectLine') return { ...state, protectedEmpty: action.protect ? [...new Set([...(state.protectedEmpty ?? []),action.id])] : state.protectedEmpty?.filter(id => id !== action.id) };
  if (action.type === 'productStart') return { ...state, productOperation: action.operationId };
  if (action.type === 'productEnd') return state.productOperation === action.operationId ? { ...state, productOperation: undefined } : state;
  if (action.type === 'sourceApply') {
    if(state.revision!==action.expectedRevision||state.version!==action.expectedVersion||state.documentKey!==action.documentKey||state.productOperation!==action.operationId)return state;
    let draft:Draft;
    try { draft=action.currency?applyCurrency(state.draft,action.currency,action.comparison,action.items,action.contexts):applyRefresh(state.draft,action.items,action.contexts); } catch { return state; }
    const raw={...state.raw},invalid={...state.invalid},touchedFields={...state.touchedFields};
    const clear=(key:string)=>{delete raw[key];delete invalid[key];touchedFields[key]=true;};
    for(const item of action.items)for(const group of refreshGroups)if(group.mask.some(mask=>item.selection.groups.includes(mask)))for(const field of group.fields)clear(item.proposal.id+'.'+field);
    if(action.currency){
      for(const line of state.draft.lines){clear(line.id+'.unitPrice');if(line.discount&&line.discount.kind!=='Percent')clear(line.id+'.discount');}
      for(const key of Object.keys(raw))if(key.startsWith('rate.'))delete raw[key];delete invalid.rate;
    }
    return {...state,draft,raw,invalid,touchedFields,revision:state.revision+1,productOperation:undefined};
  }
  if (action.type === 'productSelection') {
    if (state.revision !== action.expectedRevision || state.version !== action.expectedVersion || state.documentKey !== action.documentKey || state.productOperation !== action.operationId) return state;
    const raw = { ...state.raw }, invalid = { ...state.invalid }, touchedFields = { ...state.touchedFields };
    const previousLines = new Map(state.draft.lines.map(l=>[l.id,l]));
    const increments = new Set(action.increments ?? []);
    if ([...increments].some(id => !!invalid[`${id}.quantity`] || !previousLines.has(id))) return state;
    let draft: Draft;
    try {
      const quantities = new Map([...increments].map(id => [id,incrementQuantity(previousLines.get(id)!.quantity)]));
      draft = applySelection(state.draft,action.items,action.contexts);
      draft = { ...draft, lines: draft.lines.map(l => quantities.has(l.id) ? { ...l, quantity: quantities.get(l.id)! } : l) };
    } catch { return state; }
    for (const item of action.items) if (item.kind === 'Select') {
      const id = item.proposal.id;
      delete raw[`${id}.unitPrice`]; delete invalid[`${id}.unitPrice`];
      if (previousLines.get(id)?.quantity === null && !invalid[`${id}.quantity`] && !raw[`${id}.quantity`]?.trim()) delete raw[`${id}.quantity`];
      for (const field of ['description','unitPrice','taxCode','discount']) touchedFields[`${id}.${field}`] = true;
    }
    for (const id of increments) { delete raw[`${id}.quantity`]; delete invalid[`${id}.quantity`]; }
    const affected = new Set(action.items.map(i => i.proposal.id));
    return { ...state, draft, raw, invalid, touchedFields, revision: state.revision + 1, productOperation: undefined, automaticEmpty: state.automaticEmpty?.filter(id => !affected.has(id)) };
  }
  if (action.type === 'duplicateLine' || action.type === 'removeLine') {
    const line = state.draft.lines.find(l => l.id === action.id);
    if (!line || action.type === 'duplicateLine' && state.draft.lines.length >= 10000) return state;
    const draft = action.type === 'duplicateLine' ? duplicateDraftLine(state.draft,line) : pruneProductState({ ...state.draft, lines: state.draft.lines.filter(l => l.id !== line.id), details: { ...state.draft.details, additionalDescriptions: state.draft.details.additionalDescriptions?.filter(d => d.lineId !== line.id) } });
    const raw = { ...state.raw }, invalid = { ...state.invalid }, touchedFields = { ...state.touchedFields };
    const copyId = draft.lines.at(-1)?.id;
    for (const record of [raw,invalid,touchedFields]) for (const key of Object.keys(record)) if (key.startsWith(line.id + '.')) {
      if (action.type === 'duplicateLine') Object.assign(record,{ [copyId + key.slice(line.id.length)]: record[key] }); else delete record[key];
    }
    return { ...state, draft, raw, invalid, touchedFields, revision: state.revision + 1, automaticEmpty: state.automaticEmpty?.filter(id => id !== line.id) };
  }
  if (action.type === 'touchField') {
    const key = `${action.id}.${action.field}`;

    if (state.touchedFields?.[key]) return state;

    return {
        ...state,
        touchedFields: {
            ...state.touchedFields,
            [key]: true
        }
    };
}
  if (action.type === 'touchLine') return state.automaticEmpty?.includes(action.id) ? { ...state, automaticEmpty: state.automaticEmpty.filter(id => id !== action.id) } : state;
  if (action.type === 'pruneAutomatic') {
    if (!state.automaticEmpty?.includes(action.id) || state.protectedEmpty?.includes(action.id)) return state;
    return { ...reducer(state, { type: 'draft', draft: { ...state.draft, lines: state.draft.lines.filter(line => line.id !== action.id) } }), automaticEmpty: state.automaticEmpty.filter(id => id !== action.id) };
  }
  if (action.type === 'add') {
    if (state.draft.lines.length >= 10000) return state;
    const line = configuredLine(state.defaultTaxCode === undefined ? '23' : state.defaultTaxCode ?? '', state.references, state.defaultExemption);
    return { ...state, revision: state.revision + 1, draft: { ...state.draft, lines: [...state.draft.lines, line] }, automaticEmpty: action.automatic ? [...state.automaticEmpty ?? [], line.id] : state.automaticEmpty };
  }
  if (action.type === 'saved') return { ...state, automaticEmpty: state.automaticEmpty?.filter(id => !action.invoice.draft.lines.some(line => line.id === id)), version: action.invoice.version, savedRevision: action.revision, ...(state.revision === action.revision ? { draft: action.invoice.draft, raw: {}, invalid: {} } : action.sentDraft ? { draft: consumeSavedProducts(state.draft,action.sentDraft,action.invoice.draft) } : {}) };
  if (action.type === 'draft') {
    const raw = { ...state.raw }, invalid = { ...state.invalid };
    if (action.clearRate) { for (const key of Object.keys(raw)) if (key.startsWith('rate.')) delete raw[key]; delete invalid.rate; }
    if (action.resetPrices) for (const key of Object.keys(raw)) if (key.endsWith('.unitPrice') || key.endsWith('.discount')) { delete raw[key]; delete invalid[key]; }
    const nextLines = new Map(action.draft.lines.map(l => [l.id, l]));
    for (const l of state.draft.lines) {
      const next = nextLines.get(l.id);
      for (const f of ['quantity','unitPrice','discount'] as const) if (!next || JSON.stringify(l[f]) !== JSON.stringify(next[f])) { delete raw[`${l.id}.${f}`]; delete invalid[`${l.id}.${f}`]; }
    }
    return { ...state, draft: action.draft, revision: state.revision + 1, raw, invalid };
  }
  if (action.type === 'pendingRate') return { ...state, revision: state.revision + 1, raw: { ...state.raw, ['rate.' + action.field]: action.text }, invalid: { ...state.invalid, rate: 'Zastosuj albo usuń edytowany kurs przed zapisem.' } };
  const key = `${action.id}.${action.field}`, raw = { ...state.raw, [key]: action.text }, invalid = { ...state.invalid }; delete invalid[key];
  try {
    const value = inputDecimal(action.text, action.scale);
    const lines = state.draft.lines.map(l => l.id !== action.id ? l : action.field === 'discount' ? { ...l, discount: { kind: l.discount?.kind ?? 'Percent', value } } : { ...l, [action.field]: value });
    return { ...state, draft: { ...state.draft, lines }, raw, invalid, revision: state.revision + 1 };
  } catch { invalid[key] = 'Nieprawidłowa liczba lub przekroczona precyzja.'; return { ...state, raw, invalid, revision: state.revision + 1 }; }
}
