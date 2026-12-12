import type { ContractorDto } from '../contractors/ContractorApiContracts';
import type { Party } from './types';

export const isOneOffBuyer = (buyer: Party | null) => !!buyer && !buyer.sourceContractorId;
export const detachBuyer = (buyer: Party | null): Party => ({ ...buyer, name: buyer?.name ?? '', identifierKind: buyer?.identifierKind ?? 'Nip', identifier: buyer?.identifier ?? null, sourceContractorId: null });
export function contractorCaption(c: ContractorDto) {
  const addresses = c.addresses.map(a => [
    [a.street, [a.buildingNumber, a.apartmentNumber].filter(Boolean).join('/')].filter(Boolean).join(' '),
    [a.postalCode, a.city].filter(Boolean).join(' '), a.countryCode,
  ].filter(Boolean).join(', ')).filter(Boolean).join('; ');
  return [c.fullName, c.nip, addresses].filter(Boolean).join(' | ');
}
