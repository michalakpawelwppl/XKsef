import { defineConfig } from '@playwright/test';
import base from './playwright.vat.config';
export default defineConfig(base, { testDir: './tests/stage6a', outputDir: 'test-results-stage6a', use: { trace: 'retain-on-failure', screenshot: 'only-on-failure' } });
