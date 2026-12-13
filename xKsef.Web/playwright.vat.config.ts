import { defineConfig, devices } from '@playwright/test';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
const database = process.env.XKSEF_STAGE5_DATABASE ?? '';
if (!/^xKsef_Tests_[a-f0-9]{32}$/.test(database)) throw new Error('VAT browser tests require an explicitly provisioned isolated LocalDB database.');
// Verify the actual listening API process and its SQL sessions before any test can mutate data.
const processInfo = JSON.parse(execFileSync('powershell.exe', ['-NoProfile', '-Command', "$ids=@(Get-NetTCPConnection -LocalPort 7183 -State Listen | Select-Object -ExpandProperty OwningProcess -Unique); if($ids.Count -ne 1){throw 'Expected one isolated API listener'}; $p=Get-Process -Id $ids[0]; [pscustomobject]@{Pid=$p.Id;Path=$p.Path}|ConvertTo-Json -Compress"], { encoding: 'utf8' })) as { Pid: number; Path: string };
const expectedApi = fileURLToPath(new URL('../xKsef.Api/bin/Debug/net10.0/xKsef.Api.exe', import.meta.url));
if (!Number.isSafeInteger(processInfo.Pid) || processInfo.Pid <= 0 || processInfo.Path.toLowerCase() !== expectedApi.toLowerCase()) throw new Error('Unexpected API process.');
const actualDatabase = execFileSync('sqlcmd', ['-S', '(LocalDb)\\MSSQLLocalDB', '-d', 'master', '-E', '-b', '-h', '-1', '-W', '-Q', `SET NOCOUNT ON; SELECT DISTINCT DB_NAME(database_id) FROM sys.dm_exec_sessions WHERE is_user_process=1 AND host_process_id=${processInfo.Pid};`], { encoding: 'utf8' }).trim();
if (actualDatabase !== database) throw new Error('Listening API is not connected exclusively to the declared isolated test database.');
export default defineConfig({ testDir: './tests/stage5', workers: 1, retries: 0, forbidOnly: true, timeout: 90_000, reporter: 'list', outputDir: 'test-results-stage5',
  use: { ...devices['Desktop Chrome'], baseURL: 'https://localhost:7183', ignoreHTTPSErrors: true, actionTimeout: 10_000, navigationTimeout: 15_000, viewport: { width: 1600, height: 1000 }, locale: 'pl-PL', timezoneId: 'Europe/Warsaw', trace: 'off', screenshot: 'only-on-failure' } });
