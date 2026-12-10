import test from 'node:test';
import assert from 'node:assert/strict';
import { buildQuery, request, ApiError } from '../src/api/http.js';
import { formatDate } from '../src/utils/format.js';

test('query preserves false and zero and omits blanks', () => {
  assert.equal(buildQuery({ isActive: false, page: 0, name: '', absent: null }), '?isActive=false&page=0');
});
test('date format is independent of timezone', () => {
  assert.equal(formatDate('2026-12-10'), '10.12.2026');
});
test('HTTP JSON, empty response, and errors', async (t) => {
  const mock = t.mock.method(globalThis, 'fetch', async () => new Response('[{"id":1}]'));
  assert.deepEqual(await request('/api/programs'), [{ id: 1 }]);
  mock.mock.mockImplementation(async () => new Response(null, { status: 204 }));
  assert.equal(await request('/api/programs/1'), null);
  mock.mock.mockImplementation(async () => new Response('{"detail":"Ошибка"}', { status: 400 }));
  await assert.rejects(request('/api/programs'), { name: 'ApiError', message: 'Ошибка', status: 400 });
  mock.mock.mockImplementation(async () => new Response('<html>not API</html>'));
  await assert.rejects(request('/api/programs'), ApiError);
  mock.mock.mockImplementation(async () => { throw new Error('offline'); });
  await assert.rejects(request('/api/programs'), { name: 'ApiError', status: 0 });
  mock.mock.mockImplementation(async () => new Response('', { status: 502 }));
  await assert.rejects(request('/api/programs'), { name: 'ApiError', status: 502 });
});
