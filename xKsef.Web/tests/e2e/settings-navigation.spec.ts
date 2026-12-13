import { catalogFixture } from '../fixtures/referenceCatalog';
import { expect } from '@playwright/test';
import { test, loginUser, tenantA } from '../fixtures/sharedBrowserSession';

const codes = ['23', '22', '8', '7', '5', '4', '3', '0 KR', '0 WDT', '0 EX', 'zw', 'np I', 'np II', 'oo'];
test.beforeEach(async ({ page, sessionApi }) => {
  sessionApi.setTenants('user-A', [{ id: tenantA, name: 'Firma testowa', role: 'User' }]);
  await page.route('**/api/vat-settings', async route => {
    expect(route.request().headers()['x-tenant-id']).toBe(tenantA);
    await route.fulfill({ json: { catalog: catalogFixture(), company: null, user: null, companyVersion: null, userVersion: null, effectiveCodes: codes, defaultCode: '23', defaultOrigin: 'System', defaultExemption: null, exemptionOrigin: 'System', canManageCompany: false } });
  });
  await page.goto('/login'); await loginUser(page, 'user-A');
});

for (const width of [1600, 800]) {
  test(`settings gear opens VAT category with mouse at width ${width}`, async ({ page }) => {
    await page.setViewportSize({ width, height: 1000 });
    const navigation = page.getByRole('navigation', { name: 'Moduły ERP', exact: true });
    const toggle = navigation.getByRole('button', { name: 'Ustawienia', exact: true });
    await expect(navigation.getByRole('link', { name: 'Ustawienia VAT', exact: true })).toHaveCount(0);
    await expect(navigation.getByRole('link', { name: 'VAT', exact: true })).toHaveCount(0);
    await expect(toggle).toHaveAttribute('title', 'Ustawienia'); await expect(toggle.locator('svg')).toBeVisible();
    await expect(toggle).toHaveAttribute('aria-expanded', 'false'); await expect(toggle).toHaveAttribute('aria-controls', 'settings-submenu');
    await toggle.click(); await expect(toggle).toHaveAttribute('aria-expanded', 'true');
    const category = page.locator('#settings-submenu').getByRole('link', { name: 'VAT', exact: true });
    await expect(page.locator('#settings-submenu').getByRole('link')).toHaveCount(1); await expect(category).toBeVisible(); await expect(category).toHaveAttribute('href', '/app/settings/vat');
    await category.click(); await expect(page).toHaveURL(/\/app\/settings\/vat$/);
    await expect(page.getByRole('heading', { name: 'Ustawienia VAT', exact: true })).toBeVisible();
    await expect(page.getByLabel('Ustawienia VAT firmy', { exact: true }).locator('tbody tr')).toHaveCount(14);
    await expect(page.getByRole('combobox', { name: 'Aktywny tenant', exact: true })).toHaveValue(tenantA);
    await expect(toggle).toHaveAttribute('aria-expanded', 'false');
    await toggle.click(); await expect(category).toBeVisible();
    await page.getByRole('button', { name: 'Zwiń menu', exact: true }).click(); await expect(category).toHaveCount(0);
    await toggle.click(); await expect(category).toBeVisible();
    await toggle.click(); await expect(category).toHaveCount(0);
  });

  test(`settings disclosure supports Enter Space Tab and Escape at width ${width}`, async ({ page }) => {
    await page.setViewportSize({ width, height: 1000 });
    const toggle = page.getByRole('button', { name: 'Ustawienia', exact: true });
    const category = page.locator('#settings-submenu').getByRole('link', { name: 'VAT', exact: true });
    await toggle.focus(); await toggle.press('Enter'); await expect(toggle).toHaveAttribute('aria-expanded', 'true');
    await toggle.press('Tab'); await expect(category).toBeFocused();
    await category.press('Escape'); await expect(toggle).toBeFocused(); await expect(toggle).toHaveAttribute('aria-expanded', 'false'); await expect(category).toHaveCount(0);
    await toggle.press('Space'); await toggle.press('Tab'); await expect(category).toBeFocused();
    await category.press('Shift+Tab'); await expect(toggle).toBeFocused(); await toggle.press('Tab'); await category.press('Enter');
    await expect(page).toHaveURL(/\/app\/settings\/vat$/); await expect(page.getByRole('heading', { name: 'Ustawienia VAT', exact: true })).toBeVisible();
  });
}

test('denied VAT settings read preserves the selected tenant', async ({ page }) => {
  await page.route('**/api/vat-settings', route => route.fulfill({ status: 403, json: { code: 'PermissionDenied', permission: 'SalesInvoices.Read' } }));
  await page.getByRole('button', { name: 'Ustawienia', exact: true }).click(); await page.getByRole('link', { name: 'VAT', exact: true }).click();
  await expect(page.getByRole('alert')).toBeVisible(); await expect(page.getByRole('combobox', { name: 'Aktywny tenant', exact: true })).toHaveValue(tenantA);
});
