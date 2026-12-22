import { it, expect, vi } from 'vitest';
import { ApiClient } from '../../platform/api/ApiClient';
import { RequestContext } from '../../platform/session/RequestContext';
import { ProductClient, emptyProduct } from './ProductClient';

it.each(['LocalLine', 'SavedInvoiceLine'] as const)('6C retains the complete %s create result and request', async kind => {
  const request = emptyProduct(); request.data.name = 'Z pozycji'; request.createSource = { kind, lineId: crypto.randomUUID(), ...(kind === 'SavedInvoiceLine' ? { invoiceId: crypto.randomUUID(), invoiceVersion: 'AAAAAAAAAAE=' } : {}) };
  const context = new RequestContext(); context.selectTenant('tenant'); const bodies: unknown[] = [];
  const api = new ApiClient(context, vi.fn(async (path, options) => {
    if (path === '/api/browser-auth/csrf') return Response.json({ requestToken: 'test', headerName: 'X-CSRF-TOKEN' });
    bodies.push(JSON.parse(options!.body as string)); return Response.json({ current: { id: request.productId, data: request.data, prices: [], isActive: true, version: 'AAAAAAAAAAE=' }, replayed: true, creationIdentity: 'creation-identity' });
  }));
  const result = await new ProductClient(api).saveResult(request, true); expect(result.creationIdentity).toBe('creation-identity'); expect(result.replayed).toBe(true); expect(bodies).toEqual([request]);
});
it.each([undefined, null, '', 1, {}])('6C treats invalid creation identity %j as unknown mutation outcome', async creationIdentity => {
  const request = emptyProduct(); request.createSource = { kind: 'LocalLine', lineId: crypto.randomUUID() }; const context = new RequestContext(); context.selectTenant('tenant');
  const api = new ApiClient(context, async path => path === '/api/browser-auth/csrf' ? Response.json({ requestToken: 'test', headerName: 'X-CSRF-TOKEN' }) : Response.json({ current: { id: request.productId, data: request.data, prices: [], isActive: true, version: 'AAAAAAAAAAE=' }, replayed: false, creationIdentity }));
  await expect(new ProductClient(api).saveResult(request, true)).rejects.toMatchObject({ status: 502, mutationOutcomeUnknown: true });
});
