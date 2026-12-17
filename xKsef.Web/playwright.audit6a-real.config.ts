import {defineConfig} from '@playwright/test';
import base from './playwright.vat.config';
export default defineConfig(base,{testDir:'./tests/audit6a-real',outputDir:'../artifacts/audit6a/real-results',use:{trace:'retain-on-failure',screenshot:'only-on-failure'}});
