// Static server for the UI QA harness: serves $QA_ROOT/site on $QA_PORT (default /tmp/cbqa, 8098).
const fs = require('fs'), ROOT = process.env.QA_ROOT || '/tmp/cbqa', PORT = +(process.env.QA_PORT || 8098);
require('http').createServer((q, r) => { let p = decodeURIComponent(q.url.split('?')[0]); if (p.endsWith('/')) p += 'index.html'; const f = ROOT + '/site' + p;
  try { const d = fs.readFileSync(f); r.writeHead(200, { 'content-type': /\.m?js$/.test(f) ? 'application/javascript' : f.endsWith('.wasm') ? 'application/wasm' : 'text/html' }); r.end(d); }
  catch (e) { r.writeHead(404); r.end(); } }).listen(PORT);
