import { expect, type Page } from '@playwright/test';
import { test, loginUser, tenantA } from '../fixtures/sharedBrowserSession';
import { catalogFixture } from '../fixtures/referenceCatalog';

function historical(company: boolean) {
  const catalog = catalogFixture(), chosen = catalog.exemptions[0];
  catalog.exemptions = catalog.exemptions.filter((e: { id: string }) => e.id !== chosen.id);
  const preference = { defaultCode: null, exemptionMode: 'Explicit', exemptionId: chosen.id, exemption: { version: 1, kind: chosen.kind, text: chosen.text } };
  return { chosen, value: { catalog, company: company ? preference : null, user: company ? null : preference, companyVersion: company ? 'AQIDBAUGBwg=' : null, userVersion: company ? null : 'AQIDBAUGBwg=', effectiveCodes: catalog.vatRates.map((v: { code: string }) => v.code), defaultCode: '23', defaultOrigin: 'System', defaultExemption: preference.exemption, exemptionOrigin: company ? 'Company' : 'User', canManageCompany: true } };
}
async function open(page: Page) { await page.goto('/login'); await loginUser(page, 'user-A'); await page.getByRole('button', { name: 'Ustawienia', exact: true }).click(); await page.getByRole('link', { name: 'VAT', exact: true }).click(); }
for (const company of [true, false]) {
  const suffix = company ? 'firmy' : 'użytkownika', save = company ? 'Zapisz ustawienia firmy' : 'Zapisz moje preferencje';
  test(`historical ${suffix} preference opens and survives an unrelated save and reload`, async ({ page, sessionApi }) => {
    sessionApi.setTenants('user-A', [{ id: tenantA, name: 'Firma A', role: 'Admin' }]);
    const { chosen, value } = historical(company); let writes = 0;
    await page.route('**/api/vat-settings', r => r.fulfill({ json: value }));
    await page.route(`**/api/vat-settings/${company ? 'company' : 'user'}`, async r => {
      const body = r.request().postDataJSON(); expect(body.version).toBe('AQIDBAUGBwg=');
      expect(body.settings).toMatchObject({ defaultCode: '8', exemptionMode: 'Explicit', exemptionId: chosen.id, exemption: { kind: chosen.kind, text: chosen.text } });
      value[company ? 'company' : 'user'] = body.settings; value.defaultCode = '8'; value.defaultOrigin = company ? 'Company' : 'User'; writes++; await r.fulfill({ json: value });
    });
    await open(page); const select = page.getByRole('combobox', { name: `Domyślna podstawa zwolnienia ${suffix}`, exact: true });
    await expect(select).toBeVisible(); await expect(select).toHaveValue(chosen.id); await expect(select.locator('option:checked')).toContainText(chosen.text);
    await expect(select.locator('option:checked')).toContainText('zapisany wybór historyczny');
    await page.getByRole('combobox', { name: `Domyślny VAT ${suffix}`, exact: true }).selectOption('8'); await page.getByRole('button', { name: save, exact: true }).click();
    await expect(page.getByText('Zapisano ustawienia VAT.', { exact: true })).toBeVisible(); expect(writes).toBe(1); await expect(select).toHaveValue(chosen.id);
    await page.reload(); await expect(page.getByRole('combobox', { name: `Domyślny VAT ${suffix}`, exact: true })).toHaveValue('8'); await expect(select).toHaveValue(chosen.id); await expect(select.locator('option:checked')).toContainText(chosen.text);
  });
  for (const choice of ['catalog', 'custom', 'none']) test(`historical ${suffix} preference can change consciously to ${choice}`, async ({ page, sessionApi }) => {
    sessionApi.setTenants('user-A', [{ id: tenantA, name: 'Firma A', role: 'Admin' }]); const { chosen, value } = historical(company); const current = value.catalog.exemptions[0];
    await page.route('**/api/vat-settings', r => r.fulfill({ json: value }));
    await page.route(`**/api/vat-settings/${company ? 'company' : 'user'}`, async r => {
      const p = r.request().postDataJSON().settings; expect(p.exemptionId).not.toBe(chosen.id);
      if (choice === 'catalog') expect(p).toMatchObject({ exemptionMode: 'Explicit', exemptionId: current.id, exemption: { kind: current.kind, text: current.text } });
      else if (choice === 'custom') expect(p).toMatchObject({ exemptionMode: 'Explicit', exemptionId: null, exemption: { kind: 'EuDirective', text: 'Świadoma własna treść' } });
      else expect(p).toMatchObject({ exemptionMode: 'None', exemptionId: null, exemption: null });
      value[company ? 'company' : 'user'] = p; value.defaultExemption = p.exemption; await r.fulfill({ json: value });
    });
    await open(page); const select = page.getByRole('combobox', { name: `Domyślna podstawa zwolnienia ${suffix}`, exact: true }); await expect(select).toHaveValue(chosen.id);
    await select.selectOption(choice === 'catalog' ? current.id : choice);
    if (choice === 'custom') { const panel = page.getByRole('region', { name: company ? 'Ustawienia VAT firmy' : 'Moje preferencje VAT', exact: true }); await panel.getByLabel('Rodzaj własnej podstawy').selectOption('EuDirective'); await panel.getByLabel('Własna treść podstawy').fill('Świadoma własna treść'); }
    await page.getByRole('button', { name: save, exact: true }).click(); await expect(page.getByText('Zapisano ustawienia VAT.', { exact: true })).toBeVisible(); await expect(select).toHaveValue(choice === 'catalog' ? current.id : choice);
  });
}
for (const method of ['GET', 'PUT']) test(`invalid enum type in ${method} produces a controlled settings alert`, async ({ page, sessionApi }) => {
  sessionApi.setTenants('user-A', [{ id: tenantA, name: 'Firma A', role: 'Admin' }]); const { value } = historical(true);
  await page.route('**/api/vat-settings', r => r.fulfill({ json: method === 'GET' ? { ...value, defaultOrigin: ['System'] } : value }));
  await page.route('**/api/vat-settings/company', r => r.fulfill({ json: { ...value, exemptionOrigin: { value: 'Company' } } }));
  await open(page); if (method === 'PUT') await page.getByRole('button', { name: 'Zapisz ustawienia firmy', exact: true }).click();
  await expect(page.getByRole('alert')).toHaveText('Nieprawidłowa odpowiedź ustawień VAT.'); await expect(page.getByRole('heading', { name: 'Unexpected Application Error!' })).toHaveCount(0);
  if (method === 'PUT') await expect(page.getByRole('combobox', { name: 'Domyślna podstawa zwolnienia firmy', exact: true })).toHaveValue(value.company!.exemptionId);
});
