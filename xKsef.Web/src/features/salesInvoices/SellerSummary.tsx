import type { Party } from './types';
import type { ProfileAddress, ProfileContact } from '../sellerProfile/SellerProfileClient';

export function SellerSummary({ seller, sourceMissing = false }: { seller: Party | null; sourceMissing?: boolean }) {
  const correspondence = seller?.correspondenceAddress as ProfileAddress | null | undefined;
  const contacts = seller?.contacts as ProfileContact[] | null | undefined;
  return <section className="sales-seller" aria-label="Sprzedawca">
    <strong>{seller?.name}</strong>
    <span>NIP: {seller?.identifier}</span>
    <span>{[seller?.address?.line1, seller?.address?.line2, seller?.address?.countryCode].filter(Boolean).join(', ')}</span>
    {seller?.address && 'gln' in seller.address && seller.address.gln ? <span>GLN: {String(seller.address.gln)}</span> : null}
    {correspondence && <span>Adres korespondencyjny: {[correspondence.line1, correspondence.line2, correspondence.countryCode, correspondence.gln].filter(Boolean).join(', ')}</span>}
    {typeof seller?.eori === 'string' && <span>EORI: {seller.eori}</span>}
    {contacts?.map((c, i) => <span key={i}>{c.email} {c.phone}</span>)}
    {sourceMissing && <p>Brak profilu sprzedawcy. Dane firmy możesz uzupełnić w ustawieniach profilu.</p>}
  </section>;
}
