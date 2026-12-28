import { expect } from '@playwright/test';
import { test, open } from '../fixtures/productInvoiceApi';
import { draft, invoice } from '../../src/features/salesInvoices/productSelection.fixtures';
import { randomUUID } from 'node:crypto';

for (const cpu of [1, 4]) test(`REM-O01 focus and repeated details after virtualizing 10000 lines CPU${cpu}`, async ({ page, catalog }) => {
  test.setTimeout(180000);
  const cdp = await page.context().newCDPSession(page); await cdp.send('Emulation.setCPUThrottlingRate', { rate: cpu });
  const d = draft(), base = d.lines[0];
  d.lines = Array.from({ length: 10000 }, (_, i) => ({ ...structuredClone(base), id: randomUUID(), description: `Large row ${i + 1}` }));
  catalog.saved = { ...invoice(d), allowedActions: [{ action: 'updateDraft', allowed: true, reasons: [] }] };
  await open(page); await page.goto('/app/sales-drafts/' + catalog.saved.id);
  await page.locator('.sales-line-grid').evaluate(el => el.scrollIntoView({ block: 'center' }));
  const row = (id: string) => page.locator(`.ag-row[row-id="${id}"]`);
  await expect(row(d.lines[0].id).getByRole('button', { name: 'Szczegóły', exact: true })).toBeVisible();
  const rendered = await page.locator('.sales-line-grid .ag-row[row-id]').count();
  expect(rendered).toBeGreaterThan(0); expect(rendered).toBeLessThan(60);
  for (const index of [0, 9999, 0, 9999]) {
    await page.locator('.sales-line-grid .ag-grid-viewport').evaluate((el, last) => { el.scrollTop = last ? el.scrollHeight : 0; }, index > 0);
    const button = row(d.lines[index].id).locator('.sales-line-actions button').first();
    await expect(button).toBeVisible();
    await button.scrollIntoViewIfNeeded();
    const unobstructed = await button.evaluate(el => { const r = el.getBoundingClientRect(), hit = document.elementFromPoint(r.x + r.width / 2, r.y + r.height / 2); return hit === el || el.contains(hit); });
    expect(unobstructed, 'The last row action must remain reachable above the horizontal scrollbar').toBe(true);
    await button.focus(); await expect(button).toBeFocused();
    for (let i = 0; i < 3; i++) {
      if (i === 0) await button.click(); else await button.press(i % 2 ? 'Enter' : 'Space');
      const region = page.getByRole('region', { name: `Szczegóły pozycji ${index + 1}`, exact: true });
      await expect(region).toBeVisible(); await expect(button).toHaveAttribute('aria-expanded', 'true'); await expect(button).toBeFocused();
      if (i === 0) await button.click(); else await button.press('Space');
      await expect(region).toHaveCount(0); await expect(button).toHaveAttribute('aria-expanded', 'false'); await expect(button).toBeFocused();
    }
    await expect(row(d.lines[index].id).locator('[col-id="description"]')).toHaveText(`Large row ${index + 1}`);
    await expect(row(d.lines[index].id).getByRole('button', { name: 'Duplikuj pozycję' })).toBeDisabled();
    await button.press('Tab'); await expect(row(d.lines[index].id).getByRole('button', { name: 'Usuń pozycję' })).toBeFocused();
    await page.keyboard.press('Shift+Tab'); await expect(button).toBeFocused();
  }
  expect(catalog.writes).toHaveLength(0); await cdp.detach();
});
