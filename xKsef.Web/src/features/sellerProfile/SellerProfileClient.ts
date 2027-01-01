import type { ApiClient } from '../../platform/api/ApiClient';
import { ApiError, errorMessage } from '../../platform/api/ApiError';

export interface ProfileAddress { countryCode: string; line1: string | null; line2: string | null; gln: string | null }
export interface ProfileContact { email: string | null; phone: string | null }
export interface ProfileData { name: string | null; address: ProfileAddress | null; correspondenceAddress: ProfileAddress | null; contacts: ProfileContact[]; eori: string | null }
export interface SellerSource { status: 'Missing' | 'Present'; data: ProfileData | null; sourceVersion: string | null; nip: string; dataFormatVersion: 1 }
export interface SellerProfile { status: 'Missing' | 'Present'; data: ProfileData | null; version: string | null; nip: string; canManage: boolean; dataFormatVersion: 1; suggestedName?: string | null }
export interface ProfileWrite { expectedVersion: string | null; data: Partial<ProfileData> }
const object = (v: unknown): v is Record<string, unknown> => !!v && typeof v === 'object' && !Array.isArray(v);
const nullableText = (v: unknown) => v === null || typeof v === 'string';
export function validProfileVersion(v: unknown): v is string {
  if (typeof v !== 'string' || !/^[A-Za-z0-9+/]{11}=$/.test(v)) return false;
  try { return atob(v).length === 8 && btoa(atob(v)) === v; } catch { return false; }
}
function address(v: unknown) { return v === null || object(v) && typeof v.countryCode === 'string' && nullableText(v.line1) && nullableText(v.line2) && nullableText(v.gln); }
function data(v: unknown): v is ProfileData {
  return object(v) && nullableText(v.name) && nullableText(v.eori) && address(v.address) && address(v.correspondenceAddress)
    && Array.isArray(v.contacts) && v.contacts.length <= 3 && v.contacts.every(c => object(c) && nullableText(c.email) && nullableText(c.phone));
}
export function readSellerProfile(v: unknown): SellerProfile {
  if (object(v) && v.dataFormatVersion === 1 && typeof v.nip === 'string' && /^\d{10}$/.test(v.nip) && typeof v.canManage === 'boolean'
    && (v.suggestedName === undefined || nullableText(v.suggestedName))
    && (v.status === 'Missing' && v.data === null && v.version === null || v.status === 'Present' && data(v.data) && validProfileVersion(v.version))) return v as unknown as SellerProfile;
  throw new ApiError(502, 'Nieprawidłowa odpowiedź profilu sprzedawcy.');
}
export function readSellerSource(v: unknown): SellerSource {
  if (!object(v)) throw new ApiError(502, 'Nieprawidłowe źródło danych sprzedawcy.');
  readSellerProfile({ ...v, version: v.sourceVersion, canManage: false });
  return v as unknown as SellerSource;
}
export class SellerProfileClient {
  constructor(private readonly api: ApiClient) {}
  async read(signal?: AbortSignal) { return readSellerProfile(await this.api.request('/api/tenant/seller-profile', { scope: 'tenant', signal })); }
  async write(body: ProfileWrite, signal?: AbortSignal) {
    const result = await this.api.request('/api/tenant/seller-profile', { scope: 'tenant', method: 'PUT', body, signal });
    try { const profile = readSellerProfile(result); if (profile.status !== 'Present') throw new Error(); return profile; }
    catch { throw new ApiError(502, 'Nie udało się potwierdzić odpowiedzi zapisu profilu.', [], null, {}, true); }
  }
}
export const emptyProfile = (): ProfileData => ({ name: null, address: null, correspondenceAddress: null, contacts: [], eori: null });
export function emailFormatV1(value: string | null) {
  if (value === null) return true;
  if (value.length > 255 || /[\u0000-\u0008\u000b\u000c\u000e-\u001f\ufffe\uffff]/u.test(value)) return false;
  for (let i = 0; i < value.length; i++) { const c = value.charCodeAt(i); if (c >= 0xd800 && c <= 0xdbff) { const next = value.charCodeAt(++i); if (!(next >= 0xdc00 && next <= 0xdfff)) return false; } else if (c >= 0xdc00 && c <= 0xdfff) return false; }
  const copy = value.replace(/[\x20\t\r\n]+/g, ' ').replace(/^ | $/g, '');
  return copy.length >= 3 && copy.length <= 255 && copy.slice(1, -1).includes('@');
}
export interface ProfileValidationIssue { path: string; message: string }
export function profileValidationIssues(value: ProfileData, baseline?: ProfileData | null): ProfileValidationIssue[] {
  const issues: ProfileValidationIssue[] = [];
  if ((value.name?.length ?? 0) > 512) issues.push({ path: 'data.name', message: 'Nazwa: maksymalnie 512 znaków.' });
  if ((value.eori?.length ?? 0) > 256) issues.push({ path: 'data.eori', message: 'EORI: maksymalnie 256 znaków.' });
  for (const [key, label] of [['address', 'Adres'], ['correspondenceAddress', 'Adres korespondencyjny']] as const) {
    const a = value[key]; if (!a) continue;
    if (!/^[A-Z]{2}$/.test(a.countryCode)) issues.push({ path: `data.${key}.countryCode`, message: `${label}: kod kraju wymaga dwóch wielkich liter ASCII.` });
    for (const [field, limit] of [['line1', 512], ['line2', 512], ['gln', 13]] as const)
      if ((a[field]?.length ?? 0) > limit) issues.push({ path: `data.${key}.${field}`, message: `${label} — ${field === 'gln' ? 'GLN' : field === 'line1' ? 'Linia 1' : 'Linia 2'}: maksymalnie ${limit} znaków.` });
  }
  if (value.contacts.length > 3) issues.push({ path: 'data.contacts', message: 'Dopuszczalne są trzy kontakty.' });
  const contactsChanged = !baseline || JSON.stringify(baseline.contacts) !== JSON.stringify(value.contacts);
  value.contacts.forEach((c, i) => { if (contactsChanged && !emailFormatV1(c.email)) issues.push({ path: `data.contacts[${i}].email`, message: `Kontakt ${i + 1}: nieprawidłowy format e-mail.` }); if ((c.phone?.length ?? 0) > 16) issues.push({ path: `data.contacts[${i}].phone`, message: `Kontakt ${i + 1}: telefon może mieć 16 znaków.` }); });
  return issues;
}
export const profileIssues = (value: ProfileData, baseline?: ProfileData | null): string[] => profileValidationIssues(value, baseline).map(issue => issue.message);
export function profileErrorMessage(error: unknown): string {
  if (error instanceof ApiError && error.status === 409) {
    switch (error.details.code) {
      case 'SellerProfileLockUnavailable': return 'Profil sprzedawcy jest chwilowo niedostępny. Zachowano lokalne dane. Spróbuj ponownie.';
      case 'SellerProfileAlreadyExists': return 'Profil sprzedawcy został już utworzony. Zachowano lokalne dane. Pobierz aktualny profil do porównania.';
      case 'SellerProfileVersionConflict': return 'Profil ma inną wersję. Zachowano lokalne dane. Pobierz aktualny profil do porównania.';
      default: return 'Nie udało się wykonać operacji profilu. Zachowano lokalne dane. Pobierz aktualny profil do porównania.';
    }
  }
  return errorMessage(error);
}
