import { createElement } from 'react';
import { renderToStaticMarkup } from 'react-dom/server';
import { describe, expect, it } from 'vitest';
import { SellerSummary } from './SellerSummary';

describe('seller summary', () => {
  it('displays the supplied snapshot including both address lines and country', () => {
    const markup = renderToStaticMarkup(createElement(SellerSummary, { seller: { name: 'Firma & Syn', identifierKind: 'Nip', identifier: '8567346215', address: { line1: 'Długa 12/3', line2: '60-001 Poznań', countryCode: 'PL' } } }));
    expect(markup).toContain('Firma &amp; Syn');
    expect(markup).toContain('NIP: 8567346215');
    expect(markup).toContain('Długa 12/3, 60-001 Poznań, PL');
  });
  it('handles a missing address without inventing snapshot values', () => {
    const markup = renderToStaticMarkup(createElement(SellerSummary, { seller: { name: 'Firma', identifierKind: 'Nip', identifier: '8567346215' } }));
    expect(markup).not.toContain('undefined');
    expect(markup).not.toContain(', PL');
  });
});
