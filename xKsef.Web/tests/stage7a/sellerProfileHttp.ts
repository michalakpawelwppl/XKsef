import https from 'node:https';
import tls from 'node:tls';
import { spawn } from 'node:child_process';
import { existsSync, writeFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { expect, type Page, type TestInfo } from '@playwright/test';
import { request, sql } from '../stage6c/realFixture';

export const profileEndpoint = '/api/tenant/seller-profile';
export function profileRows(tenant: string) {
  if (!/^[a-f0-9-]{36}$/i.test(tenant)) throw new Error('Generated tenant required.');
  return sql<{ TenantId: string; Data: string; Version: string; CreatedBy: string; UpdatedBy: string; CreatedAt: string; UpdatedAt: string }>(`SELECT TenantId,Data,CONVERT(varchar(18),RowVersion,1) Version,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt FROM TenantSellerProfiles WHERE TenantId='${tenant}' FOR JSON PATH,INCLUDE_NULL_VALUES`);
}
export const maximumProfile = () => {
  const address = { countryCode: 'PL', line1: 'ą'.repeat(512), line2: 'ę'.repeat(512), gln: 'ż'.repeat(13) };
  return { name: 'Ż'.repeat(512), address, correspondenceAddress: address, eori: 'Ą'.repeat(256), contacts: Array.from({ length: 3 }, () => ({ email: 'a@' + 'ą'.repeat(253), phone: 'ę'.repeat(16) })) };
};
export const escapedJson = (value: unknown) => JSON.stringify(value).replace(/[^\x00-\x7f]/g, c => '\\u' + c.charCodeAt(0).toString(16).padStart(4, '0'));
export async function rawProfilePut(page: Page, tenant: string, body: Buffer, chunkSize: number | null, options?: { csrf?: boolean; contentType?: string }) {
  const csrf = options?.csrf === false ? null : (await request(page, '/api/browser-auth/csrf')).data.requestToken;
  const cookie = (await page.context().cookies()).map(c => `${c.name}=${c.value}`).join('; ');
  return new Promise<{ status: number; data: any; bytes: number; chunkSize: number | null }>((resolveResponse, reject) => {
    const req = https.request('https://localhost:7183' + profileEndpoint, { method: 'PUT', family: 4, agent: false, rejectUnauthorized: false,
      headers: { 'Content-Type': options?.contentType ?? 'application/json', 'X-Tenant-Id': tenant, ...(csrf ? { 'X-CSRF-TOKEN': csrf } : {}), Cookie: cookie, ...(chunkSize === null ? { 'Content-Length': body.length } : { 'Transfer-Encoding': 'chunked' }) } }, response => {
      let text = ''; response.on('data', c => text += c); response.on('error', reject);
      response.on('end', () => { try { resolveResponse({ status: response.statusCode!, data: JSON.parse(text), bytes: body.length, chunkSize }); } catch (error) { reject(error); } });
    });
    req.on('error', reject); req.setTimeout(30000, () => req.destroy(new Error('Real profile HTTP timeout.')));
    if (chunkSize === null) req.end(body); else { for (let i = 0; i < body.length; i += chunkSize) req.write(body.subarray(i, i + chunkSize)); req.end(); }
  });
}
export async function withProfileLock(tenant: string, kind: 'authorization' | 'seller-profile', info: TestInfo, work: () => Promise<void>) {
  const gate = info.outputPath('profile-' + kind), owner = process.env.XKSEF_STAGE6C_EVIDENCE;
  if (!owner) throw new Error('Live isolated fixture required.');
  const child = spawn('dotnet', [resolve('tests/stage6c/host/bootstrap/bin/Debug/net10.0/Bootstrap.dll'), owner, '--hold-seller-profile-lock', `xKsef:${kind}:${tenant.replaceAll('-', '')}`, gate], { windowsHide: true, stdio: 'pipe' });
  let log = ''; child.stdout.on('data', c => log += c); child.stderr.on('data', c => log += c);
  try { await expect.poll(() => existsSync(gate + '.ready'), { timeout: 10000 }).toBe(true); await work(); }
  finally { writeFileSync(gate + '.release', 'release'); await new Promise<void>(done => { if (child.exitCode !== null) done(); else child.once('exit', () => done()); }); await info.attach('SQL barrier', { body: log, contentType: 'text/plain' }); }
  expect(child.exitCode).toBe(0);
}
export function paddedChunkFrames(body: Buffer) {
  const parts: Buffer[] = [];
  for (let i = 0; i < body.length; i++) parts.push(Buffer.from('00000001\r\n'), body.subarray(i, i + 1), Buffer.from('\r\n'));
  parts.push(Buffer.from('00000000\r\n\r\n')); return Buffer.concat(parts);
}
export async function framedProfilePut(page: Page, tenant: string, frames: Buffer) {
  const csrf = (await request(page, '/api/browser-auth/csrf')).data.requestToken, cookie = (await page.context().cookies()).map(c => `${c.name}=${c.value}`).join('; ');
  const headers = `PUT ${profileEndpoint} HTTP/1.1\r\nHost: localhost:7183\r\nContent-Type: application/json\r\nX-Tenant-Id: ${tenant}\r\nX-CSRF-TOKEN: ${csrf}\r\nCookie: ${cookie}\r\nTransfer-Encoding: chunked\r\nConnection: close\r\n\r\n`;
  return new Promise<{ status: number; wireBodyBytes: number }>((done, reject) => {
    let response = '', settled = false;
    const finish = (error?: Error) => { if (settled) return; settled = true; const status = /^HTTP\/1\.[01] (\d{3})/.exec(response); socket.destroy(); if (status) done({ status: Number(status[1]), wireBodyBytes: frames.length }); else reject(error ?? new Error('Missing local HTTP response.')); };
    const socket = tls.connect({ host: '127.0.0.1', port: 7183, servername: 'localhost', rejectUnauthorized: false }, () => { socket.write(headers); socket.write(frames); });
    socket.on('data', data => { response += data.toString('utf8'); if (response.length > 65536) finish(new Error('Unexpectedly large test response.')); });
    socket.on('end', () => finish()); socket.on('close', () => finish()); socket.on('error', error => finish(error)); socket.setTimeout(30000, () => finish(new Error('Framed local HTTP timeout.')));
  });
}
