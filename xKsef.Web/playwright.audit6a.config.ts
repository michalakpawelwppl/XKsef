import {defineConfig,devices} from '@playwright/test';
export default defineConfig({testDir:'./tests/audit6a',workers:1,retries:0,forbidOnly:true,outputDir:'../artifacts/audit6a/browser-results',use:{...devices['Desktop Chrome'],baseURL:'http://127.0.0.1:4173',locale:'pl-PL',timezoneId:'Europe/Warsaw',trace:'retain-on-failure',screenshot:'only-on-failure'}});
