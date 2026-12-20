import { defineConfig } from '@playwright/test';
import base from './playwright.vat.config';
export default defineConfig(base, { testDir: './tests/stage6b', outputDir: '../artifacts/stage6b-implementation/real-browser-results', use: { trace: 'retain-on-failure', screenshot: 'only-on-failure' } });
