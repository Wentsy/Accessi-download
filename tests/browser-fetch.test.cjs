const {test} = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const source = fs.readFileSync(require('node:path').join(__dirname, '../DouyinWebViewService.cs'), 'utf8');
const method = source.slice(source.indexOf('private async Task<string> FetchDetailFromPageAsync'));
const expression = method.slice(method.indexOf('string script =') + 15, method.indexOf('\n                try'));
// Read the actual embedded browser script, substituting only its two C# variables.
const script = [...expression.matchAll(/"(?:\\.|[^"\\])*"|Uri\.EscapeDataString\(videoId\)|\bslot\b/g)]
  .map(([token]) => token.startsWith('"') ? JSON.parse(token) : token === 'slot' ? '__test' : '7694749967860190499').join('');
const tick = () => new Promise(resolve => setImmediate(resolve));
test('browser fetch retains credentials and asynchronously exposes the actual response', async () => {
 const context = {window:{}, AbortController, fetch:async(url, options) => {
  assert.match(url, /aweme_id=7694749967860190499$/);
  assert.equal(options.credentials, 'include');
  return {status:200, text:async()=>'{"aweme_detail":{"aweme_id":"7694749967860190499"}}'};
 }};
 vm.runInNewContext(script, context);
 assert.equal(context.window.__test.result, undefined);
 await tick();
 assert.equal(context.window.__test.result.status, 200);
 assert.match(context.window.__test.result.text, /aweme_detail/);
});
test('network failure produces a result instead of hanging', async () => {
 const context = {window:{}, AbortController, fetch:async()=>{throw new Error('offline');}};
 vm.runInNewContext(script, context);
 await tick();
 assert.equal(context.window.__test.result.status, 0);
 assert.match(context.window.__test.result.error, /offline/);
});
test('late response does not resurrect a cancelled slot', async () => {
 let complete;
 const context = {window:{}, AbortController, fetch:()=>new Promise(resolve=>complete=resolve)};
 vm.runInNewContext(script, context);
 delete context.window.__test;
 complete({status:200,text:async()=>'late'});
 await tick();
 assert.equal(context.window.__test, undefined);
});
