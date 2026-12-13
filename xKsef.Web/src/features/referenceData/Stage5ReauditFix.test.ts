import { expect, it } from 'vitest';
import type { ApiClient } from '../../platform/api/ApiClient';
import { VatSettingsClient } from './VatSettingsClient';
import { ReferenceCatalogClient } from './ReferenceCatalogClient';
import { SalesApiClient } from '../salesInvoices/SalesApiClient';
import { catalogFixture } from '../../../tests/fixtures/referenceCatalog';

const good = () => ({ catalog: catalogFixture(), company: null, user: null, companyVersion: null, userVersion: null, effectiveCodes: ['23'], defaultCode: '23', defaultOrigin: 'System', defaultExemption: null, exemptionOrigin: 'System', canManageCompany: true });
const api = (value: unknown) => ({ request: async () => value }) as unknown as ApiClient;
for (const method of ['GET', 'PUT']) {
  for (const field of ['defaultOrigin', 'exemptionOrigin', 'kind', 'exemptionMode']) {
    for (const shape of ['array', 'object', 'number', 'null']) it(`${method} rejects ${shape} instead of ${field}`, async () => {
      const scalar = field === 'kind' ? 'PolishLaw' : field === 'exemptionMode' ? 'None' : 'System';
      const invalid = shape === 'array' ? [scalar] : shape === 'object' ? { value: scalar } : shape === 'number' ? 0 : null;
      const value = { ...good(), ...(field === 'kind' ? { defaultExemption: { kind: invalid, text: 'Stored text' } } : field === 'exemptionMode' ? { company: { exemptionMode: invalid } } : { [field]: invalid }) };
      const client = new VatSettingsClient(api(value));
      await expect(method === 'GET' ? client.read() : client.write(true, null, null)).rejects.toMatchObject({ status: 502 });
    });
  }
  for (const panel of ['company', 'user']) for (const version of [undefined, 1]) it(`${method} accepts historical ${panel} basis with version ${version}`, async () => {
    const catalog = catalogFixture(), chosen = catalog.exemptions[0];
    catalog.exemptions = catalog.exemptions.filter((e: { id: string }) => e.id !== chosen.id);
    const basis = { kind: chosen.kind, text: chosen.text, ...(version === undefined ? {} : { version }) };
    const value = { ...good(), catalog, [panel]: { exemptionMode: 'Explicit', exemptionId: chosen.id, exemption: basis }, defaultExemption: basis, exemptionOrigin: panel === 'company' ? 'Company' : 'User' };
    const client = new VatSettingsClient(api(value));
    expect(await (method === 'GET' ? client.read() : client.write(panel === 'company', null, null))).toEqual(value);
  });
  it(`${method} accepts every supported scalar enum`, async () => {
    for (const defaultOrigin of ['System', 'Company', 'User', 'None']) for (const exemptionOrigin of ['System', 'Company', 'User']) for (const kind of ['PolishLaw', 'EuDirective', 'OtherLegalBasis']) for (const exemptionMode of ['Inherit', 'None', 'Explicit']) {
      const value = { ...good(), defaultOrigin, exemptionOrigin, defaultExemption: { kind, text: 'Text' }, company: { exemptionMode } };
      const client = new VatSettingsClient(api(value)); expect(await (method === 'GET' ? client.read() : client.write(true, null, null))).toEqual(value);
    }
  });
  for (const fault of ['array', 'object', 'empty', 'tooLong', 'missingBasis', 'wrongMode']) it(`${method} rejects malformed historical reference ${fault}`, async () => {
    const preference = { exemptionMode: 'Explicit', exemptionId: 'old-id' as unknown, exemption: { kind: 'PolishLaw', text: 'Frozen text' } as unknown };
    if (fault === 'missingBasis') preference.exemption = null;
    else if (fault === 'wrongMode') preference.exemptionMode = 'None';
    else preference.exemptionId = fault === 'array' ? ['old-id'] : fault === 'object' ? { id: 'old-id' } : fault === 'empty' ? '' : 'x'.repeat(81);
    const client = new VatSettingsClient(api({ ...good(), company: preference }));
    await expect(method === 'GET' ? client.read() : client.write(true, null, null)).rejects.toMatchObject({ status: 502 });
  });
}
const options = () => ({ seller: { name: 'S' }, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [], defaultTaxCode: '23', defaultTaxOrigin: 'System', defaultExemption: null, referenceCatalog: catalogFixture() });
for (const origin of [['System'], { unexpected: true }, 0, true, null, 'Unknown']) it(`form-options rejects invalid origin ${JSON.stringify(origin)}`, async () => {
  await expect(new SalesApiClient(api({ ...options(), defaultTaxOrigin: origin })).options()).rejects.toMatchObject({ status: 502 });
});
for (const origin of ['System', 'Company', 'User', 'None', undefined]) it(`form-options accepts current or legacy origin ${origin}`, async () => {
  const value = { ...options(), defaultTaxOrigin: origin }; expect(await new SalesApiClient(api(value)).options()).toEqual(value);
});
it('form-options retains the older response without reference fields', async () => {
  const value = { seller: { name: 'S' }, series: [], currencies: ['PLN'], taxCodes: ['23'], allowedActions: [] }; expect(await new SalesApiClient(api(value)).options()).toEqual(value);
});
for (const field of ['sha256', 'url']) for (const shape of ['array', 'object']) it(`catalog rejects ${shape} instead of source ${field}`, async () => {
  const catalog = catalogFixture(); const scalar = catalog.sources[0][field]; catalog.sources[0][field] = shape === 'array' ? [scalar] : { value: scalar };
  await expect(new ReferenceCatalogClient(api(catalog)).read()).rejects.toMatchObject({ status: 502 });
});
for (const field of ['kind', 'fromKind', 'untilKind']) it(`catalog rejects array instead of ${field}`, async () => {
  const catalog = catalogFixture();
  if (field === 'kind') catalog.exemptions[0].kind = [catalog.exemptions[0].kind]; else catalog.currencies[0].period[field] = [catalog.currencies[0].period[field]];
  await expect(new ReferenceCatalogClient(api(catalog)).read()).rejects.toMatchObject({ status: 502 });
});
