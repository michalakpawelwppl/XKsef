import { defineConfig } from '@playwright/test';
import base from './playwright.vat.config';
export default defineConfig(base,{testDir:'./tests/stage6d',testMatch:'**/*.spec.ts',outputDir:'../artifacts/stage6d-implementation/real-browser-results',use:{trace:'retain-on-failure',screenshot:'only-on-failure'}});
