import type { Party } from './types';

export function SellerSummary({ seller }: { seller: Party | null }) {
  return <section className="sales-seller" aria-label="Sprzedawca">
    <strong>{seller?.name}</strong>
    <span>NIP: {seller?.identifier}</span>
    <span>{[seller?.address?.line1, seller?.address?.line2, seller?.address?.countryCode].filter(Boolean).join(', ')}</span>
  </section>;
}
