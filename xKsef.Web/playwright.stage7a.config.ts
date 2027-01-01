import { defineConfig } from '@playwright/test';
import base from './playwright.vat.config';
export default defineConfig(base, { testDir: './tests/stage7a', testMatch: '**/*.spec.ts', outputDir: '../artifacts/stage7a-implementation-20261230/real-results', use: { trace: 'retain-on-failure', screenshot: 'only-on-failure' } });
