import { describe, expect, it } from 'vitest';
import { ApiClient } from '../../platform/api/ApiClient';
import { ApiError } from '../../platform/api/ApiError';
import { RequestContext } from '../../platform/session/RequestContext';
import { SellerProfileClient, emptyProfile, emailFormatV1, profileIssues, readSellerProfile, readSellerSource } from './SellerProfileClient';
import { acceptServer, editProfile, loadProfile, profileDirty, savedProfile, sendProfile } from './profileEditor';
const profile = () => ({ status: 'Present' as const, data: { ...emptyProfile(), name: 'Firma' }, version: 'AAAAAAAAAAE=', nip: '5261040828', canManage: true, dataFormatVersion: 1 as const });
describe('seller profile contracts', () => {
  for (const [label, value] of Object.entries({ null: null, empty: {}, status: { ...profile(), status: 'Unknown' }, data: { ...profile(), data: null }, missing: { ...profile(), status: 'Missing' }, token: { ...profile(), version: 'bad' }, noncanonical: { ...profile(), version: 'AAAAAAAAAAF=' }, format: { ...profile(), dataFormatVersion: 2 }, contact: { ...profile(), data: { ...profile().data, contacts: [null] } }, country: { ...profile(), data: { ...profile().data, address: {} } } })) {
    it(`rejects invalid read ${label}`, () => expect(() => readSellerProfile(value)).toThrow(ApiError));
    it(`marks invalid write response unknown ${label}`, async () => {
      const client = new SellerProfileClient({ request: async () => value } as unknown as ApiClient);
      await expect(client.write({ expectedVersion: null, data: emptyProfile() })).rejects.toMatchObject({ mutationOutcomeUnknown: true });
    });
  }
  it('distinguishes missing from present empty and validates source token', () => {
    expect(readSellerProfile({ ...profile(), status: 'Missing', data: null, version: null }).status).toBe('Missing');
    expect(readSellerProfile({ ...profile(), data: emptyProfile() }).status).toBe('Present');
    expect(readSellerSource({ ...profile(), sourceVersion: profile().version }).sourceVersion).toBe(profile().version);
    expect(() => readSellerSource({ ...profile(), sourceVersion: null })).toThrow();
  });
  for (const [value, valid] of [[null,true],['a@b',true],['a@@b',true],[' a@b\t',true],['a b@c d',true],['a@',false],['@b',false],['',false],['a@\u0000b',false],['a@\ud800',false],['a@😀',true],['a@'+'b'.repeat(253),true],['a@'+'b'.repeat(254),false]] as const) it(`EmailFormat-v1 ${JSON.stringify(value)}`, () => expect(emailFormatV1(value)).toBe(valid));
  it('reports exact limits without trimming or forcing invoice completeness', () => {
    expect(profileIssues(emptyProfile())).toEqual([]);
    expect(profileIssues({ ...emptyProfile(), name: 'x'.repeat(513), eori: 'x'.repeat(257), address: { countryCode: 'pl', line1: null, line2: null, gln: null }, contacts: [{ email: '', phone: '1'.repeat(17) }] })).toHaveLength(5);
  });
  it('retains three buffers, newer input and requires deliberate acceptance', () => {
    let s = editProfile(loadProfile(profile()), { ...profile().data, name: 'sent' }); s = sendProfile(s);
    s = editProfile(s, { ...s.data, name: 'newer' }); s = { ...s, unknown: true, server: { ...profile(), version: 'AAAAAAAAAAI=' } };
    expect(s.sent!.request.data.name).toBe('sent'); expect(s.base.data?.name).toBe('Firma'); expect(s.data.name).toBe('newer');
    expect(acceptServer(s, s.revision - 1)).toBe(s); expect(profileDirty(s)).toBe(true);
    const accepted = acceptServer(s, s.revision); expect(accepted.data.name).toBe('Firma'); expect(profileDirty(accepted)).toBe(false);
    const saved = savedProfile(s, { ...profile(), data: s.sent!.data }); expect(saved.data.name).toBe('newer'); expect(profileDirty(saved)).toBe(true);
  });
  it('does not perform an automatic replay after a transport loss', async () => {
    const context = new RequestContext(); context.selectTenant('tenant'); let writes = 0;
    const api = new ApiClient(context, async path => path === '/api/browser-auth/csrf' ? Response.json({ requestToken: 't', headerName: 'X-CSRF-TOKEN' }) : (++writes, Promise.reject(new Error('lost'))));
    await expect(new SellerProfileClient(api).write({ expectedVersion: null, data: emptyProfile() })).rejects.toMatchObject({ mutationOutcomeUnknown: true }); expect(writes).toBe(1);
  });
  it('omits unchanged historical contacts and validates a deliberately new list', () => {
    const base = { ...profile(), data: { ...profile().data, contacts: [{ email: 'legacy-invalid', phone: null }] } };
    const edited = editProfile(loadProfile(base), { ...base.data, name: 'New name' });
    expect(profileIssues(edited.data, base.data)).toEqual([]); expect(sendProfile(edited).sent!.request.data).toEqual({ name: 'New name' });
    expect(profileIssues({ ...edited.data, contacts: [...edited.data.contacts, { email: 'bad', phone: null }] }, base.data)).toHaveLength(2);
  });
  it('module Manage denial preserves tenant and session', async () => {
    const context = new RequestContext(); context.selectTenant('tenant'); let removed = false;
    const api = new ApiClient(context, async () => Response.json({ permission: 'SellerProfile.Manage' }, { status: 403 })); api.onTenantForbidden = () => { removed = true; };
    await expect(new SellerProfileClient(api).read()).rejects.toMatchObject({ status: 403 }); expect(removed).toBe(false); expect(context.tenantId).toBe('tenant');
  });
});
