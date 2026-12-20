import type { Draft, Line } from './types';

export interface SourceGroup<T> { sourceVersion: string; value: T }
export interface ProductSourceSnapshot {
  format: 1; productId: string;
  name: SourceGroup<string>;
  identity: SourceGroup<{ code: string | null; unit: string | null; gtin: string | null; pkwiu: string | null; cn: string | null; pkob: string | null; gtu: string | null; procedure: string | null }>;
  vat: SourceGroup<{ productTaxCode: string | null; taxCode: string | null; taxTreatment: unknown; reference: unknown; origin: string; productReference?: unknown }>;
  exemption: SourceGroup<{ productMode: string; mode: string; basis: unknown; referenceId: string | null; reference: unknown; origin: string; productBasis?: unknown; productReferenceId?: string | null; productReference?: unknown }>;
  annex15: SourceGroup<number>;
  price: SourceGroup<{ currency: string; hasEntry: boolean; amount: string | null; priceBasis: 'Net' | 'Gross' | null; currencyReference: unknown }>;
}
export interface SourceSelection { stepId: string; contextId: string; kind: 'Select' | 'LinkCreated' | 'Refresh'; productId: string; productVersion: string; groups: string[]; resultDigest: string; explicitTaxCode?: string | null; creationIdentity?: string | null }
export interface SelectionContext { id: string; format: number; tenantId: string; actorId: string; invoiceId: string | null; invoiceVersion: string | null; currency: string; catalogSequence: number; catalogVersion: string; catalogIntegrity: string; companyVersion: string | null; userVersion: string | null }
export interface ProductCopySource { lineId: string; copySourceLineId?: string; steps: SourceSelection[]; originLineId?: string }

// Only prune an ordinary, structurally sound local graph. Unusual input is retained for authoritative validation.
function neededCopySources(draft: Draft): ProductCopySource[] | undefined {
  const sources = draft.productCopySources;
  if (!Array.isArray(sources) || sources.length === 0 || sources.length > 10000) return sources;
  const guid = (value: unknown): value is string => typeof value === 'string' && /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(value) && !/^0{8}-0{4}-0{4}-0{4}-0{12}$/.test(value);
  const version = (value: unknown, length: number) => { try { return typeof value === 'string' && atob(value).length === length && btoa(atob(value)) === value; } catch { return false; } };
  const groupNames = ['Name','Identity','Vat','Exemption','Annex15','Price'];
  const stepKeys = new Set(['stepId','contextId','kind','productId','productVersion','groups','resultDigest','explicitTaxCode','creationIdentity']);
  const contextIds = new Set((draft.productSelectionContexts ?? []).map(c => c?.id?.toLowerCase()));
  const stepIds = new Set<string>();
  const validStep = (step: SourceSelection) => {
    if (!step || typeof step !== 'object' || Object.keys(step).some(k => !stepKeys.has(k)) || !guid(step.stepId) || !guid(step.contextId) || !contextIds.has(step.contextId.toLowerCase()) || !guid(step.productId) || !version(step.productVersion, 8) || !version(step.resultDigest, 32)
      || !['Select','LinkCreated','Refresh'].includes(step.kind) || !Array.isArray(step.groups) || step.groups.some(g => !groupNames.includes(g)) || new Set(step.groups).size !== step.groups.length
      || (step.kind !== 'Refresh' && step.groups.length !== 0 && step.groups.length !== 6) || step.groups.includes('Vat') !== step.groups.includes('Exemption')
      || step.explicitTaxCode != null && typeof step.explicitTaxCode !== 'string' || step.creationIdentity != null && typeof step.creationIdentity !== 'string' || stepIds.has(step.stepId.toLowerCase())) return false;
    stepIds.add(step.stepId.toLowerCase()); return true;
  };
  const actual = new Set(draft.lines.map(l => l.id.toLowerCase())), nodes = new Map<string, ProductCopySource>();
  for (const line of draft.lines) if (line.sourceSelection && (!Array.isArray(line.sourceSelection) || !line.sourceSelection.every(validStep))) return sources;
  const keys = new Set(['lineId','copySourceLineId','steps','originLineId']);
  for (const source of sources) {
    if (!source || typeof source !== 'object' || Object.keys(source).some(k => !keys.has(k)) || !guid(source.lineId) || source.originLineId != null && !guid(source.originLineId) || source.copySourceLineId != null && !guid(source.copySourceLineId)
      || !Array.isArray(source.steps) || source.steps.length > 32 || !source.steps.every(validStep) || nodes.has(source.lineId.toLowerCase()) || actual.has(source.lineId.toLowerCase())) return sources;
    nodes.set(source.lineId.toLowerCase(), source);
  }
  // An external ID may be a saved line removed locally; let the backend validate it against its previous image.
  if (sources.some(s => s.copySourceLineId && !nodes.has(s.copySourceLineId.toLowerCase()) && !actual.has(s.copySourceLineId.toLowerCase()))) return sources;
  const finished = new Set<string>();
  for (const start of nodes.keys()) {
    const chain = new Set<string>(); let current: string | undefined = start;
    while (current && nodes.has(current) && !finished.has(current)) {
      if (chain.has(current)) return sources;
      chain.add(current); current = nodes.get(current)!.copySourceLineId?.toLowerCase();
    }
    for (const id of chain) finished.add(id);
  }
  const needed = new Set<string>();
  for (const line of draft.lines) {
    let current = line.copySourceLineId?.toLowerCase();
    while (current && nodes.has(current) && !needed.has(current)) { needed.add(current); current = nodes.get(current)!.copySourceLineId?.toLowerCase(); }
  }
  return sources.filter(s => needed.has(s.lineId.toLowerCase()));
}

// Persisted sources are retained in state. The server preserves or reconstructs them under document locks.
export function writeDraft(draft: Draft): Draft {
  const optimized = draft.lines.some(l => l.sourceProductId || l.productSourceSnapshot || l.sourceSelection?.length || l.copySourceLineId);
  const nullableLine = new Set(['description','unit','quantity','unitPrice','discount','productCode','gtin','pkwiu','cn','gtu','saleDate','taxTreatment','exemptionBasis','procedure','pkob','exciseAmount','taxSelectionOrigin','exemptionMode','exemptionReferenceId']);
  const nullableAudit = new Set(['suggestedValue','reason','ruleCode','ruleVersion','inputFingerprint','proposedBy','proposedAt','confirmedBy','confirmedAt']);
  const compactSteps = (steps: SourceSelection[]) => steps.map(step => step && typeof step === 'object' && !Array.isArray(step) ? Object.fromEntries(Object.entries(step).filter(([key,value]) => value !== null || key !== 'explicitTaxCode' && key !== 'creationIdentity')) as unknown as SourceSelection : step);
  const sources = neededCopySources(draft);
  const hasCopies = Array.isArray(sources) && sources.length > 0;
  return { ...draft, ...(sources ? { productCopySources: Array.isArray(sources) ? sources.map(c => c && typeof c === 'object' && !Array.isArray(c) ? ({ ...c, steps: Array.isArray(c.steps) ? compactSteps(c.steps) : c.steps }) : c) : sources } : {}), lines: draft.lines.map(line => {
    const { sourceProductId: _id, productSourceSnapshot: _snapshot, ...input } = line;
    if (!optimized) return input;
    const compact = Object.fromEntries(Object.entries(input).filter(([key, value]) => key !== 'vatReference' && key !== 'exemptionReference' && !(value === null && nullableLine.has(key)))) as unknown as Line;
    if (Array.isArray(compact.sourceSelection)) compact.sourceSelection = compactSteps(compact.sourceSelection);
    if (compact.annex15 && typeof compact.annex15 === 'object' && !Array.isArray(compact.annex15)) compact.annex15 = Object.fromEntries(Object.entries(compact.annex15).filter(([key,value]) => value !== null || !nullableAudit.has(key)));
    // These are the existing DTO defaults. Preserve every nondefault or malformed value and all audit evidence.
    if (hasCopies) {
      if (compact.priceBasis === 'Net') delete (compact as Partial<Line>).priceBasis;
      if (compact.annex15 && typeof compact.annex15 === 'object' && !Array.isArray(compact.annex15)
        && Object.entries(compact.annex15).every(([key,value]) => key === 'value' && value === 'Unknown' || key === 'confirm' && value === false)) delete (compact as Partial<Line>).annex15;
    }
    return compact;
  }) };
}
export function duplicateLine(line: Line): Line {
  const copy = structuredClone(line);
  return { ...copy, id: crypto.randomUUID(), ...(line.sourceProductId || line.sourceSelection?.length || line.copySourceLineId ? { copySourceLineId: line.copySourceLineId ?? line.id, sourceSelection: undefined } : { exemptionMode: line.exemptionBasis ? 'Explicit' : 'None' }) };
}
export function calculationInput(draft: Draft): Draft {
  const { productSelectionContexts: _contexts, productCopySources: _copies, ...data } = draft;
  const input = writeDraft(data);
  return { ...input, lines: input.lines.map(line => { const { sourceSelection: _steps, copySourceLineId: _copy, ...value } = line; return value; }) };
}
export function duplicateDraftLine(draft: Draft, line: Line): Draft {
  const copy = duplicateLine(line), sources = neededCopySources(draft) ?? [];
  // A recipe has its own identity. Its origin binds the copied steps to their original resolver scope.
  // Step IDs are local correlation IDs, outside the result digest; each copied occurrence stays globally unique.
  const content = (steps: SourceSelection[]) => JSON.stringify(steps.map(({ stepId: _id, ...step }) => step));
  const existing = line.sourceSelection?.length ? sources.find(s => s.originLineId === line.id && s.copySourceLineId === line.copySourceLineId && content(s.steps) === content(line.sourceSelection!)) : undefined;
  const definition = existing ?? (line.sourceSelection?.length ? { lineId: crypto.randomUUID(), originLineId: line.id, copySourceLineId: line.copySourceLineId, steps: structuredClone(line.sourceSelection).map(s => ({ ...s, stepId: crypto.randomUUID() })) } : null);
  if (definition) copy.copySourceLineId = definition.lineId;
  return { ...draft, lines: [...draft.lines, copy], ...(definition ? { productCopySources: existing ? sources : [...sources, definition] } : {}) };
}
