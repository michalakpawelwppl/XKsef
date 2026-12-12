import { describe, expect, it } from 'vitest';
import { contractorCaption, detachBuyer, isOneOffBuyer } from './buyer';
import type { ContractorDto } from '../contractors/ContractorApiContracts';

describe('buyer identity and lookup display', () => {
  it('detaches only the source link and preserves the snapshot', () => {
    const buyer = { name: 'Firma', identifierKind: 'Nip', identifier: '8567346215', sourceContractorId: 'catalog-id', address: { countryCode: 'PL', line1: 'Długa 12', line2: 'Poznań' } };
    expect(isOneOffBuyer(buyer)).toBe(false);
    expect(detachBuyer(buyer)).toEqual({ ...buyer, sourceContractorId: null });
    expect(isOneOffBuyer(detachBuyer(buyer))).toBe(true);
    expect(buyer.sourceContractorId).toBe('catalog-id');
  });
  it('distinguishes no buyer from an unlinked buyer and never restores a link', () => {
    expect(isOneOffBuyer(null)).toBe(false);
    expect(isOneOffBuyer(detachBuyer(null))).toBe(true);
    expect(detachBuyer(detachBuyer(null)).sourceContractorId).toBeNull();
  });
  it('formats all available addresses without empty separators or null text', () => {
    const c = { fullName: 'Firma', nip: null, addresses: [{ street: 'Długa', buildingNumber: '12', apartmentNumber: '3', postalCode: '60-001', city: 'Poznań', countryCode: 'PL' }, { street: '', buildingNumber: '', apartmentNumber: null, postalCode: '', city: 'Gniezno', countryCode: 'PL' }] } as ContractorDto;
    expect(contractorCaption(c)).toBe('Firma | Długa 12/3, 60-001 Poznań, PL; Gniezno, PL');
    expect(contractorCaption({ ...c, addresses: [] })).toBe('Firma');
  });
});
