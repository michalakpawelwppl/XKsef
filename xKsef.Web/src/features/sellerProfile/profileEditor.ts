import { emptyProfile } from './SellerProfileClient';
import type { ProfileData, ProfileWrite, SellerProfile } from './SellerProfileClient';
export interface ProfileEditor { base: SellerProfile; data: ProfileData; revision: number; savedRevision: number; sent: { request: ProfileWrite; data: ProfileData; revision: number } | null; server: SellerProfile | null; unknown: boolean }
export function loadProfile(base: SellerProfile): ProfileEditor { return { base, data: structuredClone(base.data ?? emptyProfile()), revision: 0, savedRevision: 0, sent: null, server: null, unknown: false }; }
export function editProfile(s: ProfileEditor, data: ProfileData): ProfileEditor { return JSON.stringify(s.data) === JSON.stringify(data) ? s : { ...s, data, revision: s.revision + 1 }; }
export function sendProfile(s: ProfileEditor): ProfileEditor {
  const data = s.base.status === 'Missing' ? s.data : Object.fromEntries(Object.entries(s.data).filter(([key, value]) => JSON.stringify(value) !== JSON.stringify(s.base.data?.[key as keyof ProfileData])));
  return { ...s, sent: { request: structuredClone({ expectedVersion: s.base.version, data }), data: structuredClone(s.data), revision: s.revision }, server: null };
}
export function savedProfile(s: ProfileEditor, base: SellerProfile): ProfileEditor {
  if (!s.sent) return s;
  return { ...s, base, data: s.revision === s.sent.revision ? structuredClone(base.data!) : s.data, savedRevision: s.sent.revision, sent: null, server: null, unknown: false };
}
export function acceptServer(s: ProfileEditor, expectedRevision: number): ProfileEditor { return s.server && s.revision === expectedRevision ? loadProfile(s.server) : s; }
export const profileDirty = (s: ProfileEditor | null) => !!s && (s.unknown || s.sent !== null || JSON.stringify(s.data) !== JSON.stringify(s.base.data ?? emptyProfile()));
