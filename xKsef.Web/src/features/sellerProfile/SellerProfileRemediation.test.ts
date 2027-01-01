import { describe, expect, it } from 'vitest';
import { ApiError } from '../../platform/api/ApiError';
import { emptyProfile, profileErrorMessage, profileValidationIssues } from './SellerProfileClient';
describe('seller profile remediation feedback', () => {
  for (const [code, expected] of [['SellerProfileLockUnavailable', 'chwilowo'], ['SellerProfileAlreadyExists', 'już utworzony'], ['SellerProfileVersionConflict', 'inną wersję']] as const)
    it(`distinguishes ${code} without retrying a request`, () => expect(profileErrorMessage(new ApiError(409, 'fallback', [], null, { code }))).toContain(expected));
  it('does not describe an unrecognized conflict as a version change', () => expect(profileErrorMessage(new ApiError(409, 'fallback', [], null, { code: 'FutureConflict' }))).not.toContain('inną wersję'));
  it('retains the normal error semantics outside confirmed profile conflicts', () => expect(profileErrorMessage(new ApiError(503, 'Known message'))).toBe('Known message'));
  it('provides precise field paths for every address and contact boundary', () => {
    const data = { ...emptyProfile(), name: 'N'.repeat(513), eori: 'E'.repeat(257), address: { countryCode: 'pl', line1: 'A'.repeat(513), line2: 'B'.repeat(513), gln: 'G'.repeat(14) }, correspondenceAddress: { countryCode: 'pl', line1: null, line2: null, gln: null }, contacts: [{ email: 'invalid', phone: '1'.repeat(17) }] };
    expect(profileValidationIssues(data).map(i => i.path)).toEqual(['data.name', 'data.eori', 'data.address.countryCode', 'data.address.line1', 'data.address.line2', 'data.address.gln', 'data.correspondenceAddress.countryCode', 'data.contacts[0].email', 'data.contacts[0].phone']);
    expect(data.contacts[0].email).toBe('invalid'); expect(data.address.line1).toHaveLength(513);
  });
  it('does not reinterpret unchanged historical contact text', () => {
    const base = { ...emptyProfile(), contacts: [{ email: 'old-invalid', phone: null }] };
    expect(profileValidationIssues({ ...base, name: 'Renamed' }, base)).toEqual([]);
    expect(profileValidationIssues({ ...base, contacts: [...base.contacts, { email: 'new-invalid', phone: null }] }, base).map(i => i.path)).toEqual(['data.contacts[0].email', 'data.contacts[1].email']);
  });
});
