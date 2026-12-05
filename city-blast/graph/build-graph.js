#!/usr/bin/env node
/* City Blast game map (Mac, 04/12/2026, Khai: "build một graphify cho con game này để tìm thông tin nhanh hơn").
 * Builds city-blast/graph/graph.json + GAME-MAP.md from the repo: no game file is changed.
 *   node city-blast/graph/build-graph.js            (runs build-main with KEEP to a temp dir, ~1 min)
 *   KEEP=<dir> node city-blast/graph/build-graph.js  (reuse an existing KEEP dir of build-main)
 * Nodes: step (build-main), file (a step's sources), fn (top-level JS function in the built game), flag (?x= query switch),
 *        api (window.__blast.*), dom (#id), decision (D-blast-*, GD-n, UX-n, FIX-n, R-n), doc (markdown).
 * Edges: step-src->file, step-adds->fn|dom|flag|api, step-wraps->fn, file-reads->flag, doc-mentions->decision|step|fn.
 * Query: node city-blast/graph/q.js <term>   (see q.js) */
'use strict';
const fs = require('fs'), os = require('os'), path = require('path'), cp = require('child_process'), vm = require('vm');
const ROOT = path.resolve(__dirname, '..', '..'), SRC = path.join(ROOT, 'src'), OUTD = __dirname;
const rel = (p) => path.relative(ROOT, p).split(path.sep).join('/');
// ---- 1. build steps (eval the STEPS literal of build-main.js with its own helpers)
const bm = fs.readFileSync(path.join(SRC, 'tools', 'build-main.js'), 'utf8');
const a = bm.indexOf('const STEPS = ['), b = bm.indexOf('\n];', a);
const G = (...p) => path.join(SRC, ...p);
const STEPS = vm.runInNewContext(bm.slice(a + 'const STEPS = '.length, b + 2), { G, BASE: G('checkpoints', 'index-v9-v30.html'), DIR: SRC, __dirname: path.join(SRC, 'tools'), require: (m) => /^[.]/.test(m) ? require(path.resolve(SRC, 'tools', m)) : require(m), process, path, fs, os });
// ---- 2. intermediate files
let KEEP = process.env.KEEP;
if (!KEEP) { KEEP = fs.mkdtempSync(path.join(os.tmpdir(), 'cbgraph-')); const r = cp.spawnSync(process.execPath, [path.join(SRC, 'tools', 'build-main.js'), path.join(KEEP, 'final.html')], { env: Object.assign({}, process.env, { KEEP }), encoding: 'utf8', maxBuffer: 1 << 26 });
  if (r.status !== 0) { console.error('build-main failed:\n' + (r.stdout + r.stderr).slice(-2000)); process.exit(1); } }
const files = fs.readdirSync(KEEP).filter(f => /^\d\d-.*\.html$/.test(f)).sort();
const byId = {}; files.forEach(f => { byId[f.replace(/^\d\d-/, '').replace(/\.html$/, '')] = path.join(KEEP, f); });
const BASE = path.join(SRC, 'checkpoints', 'index-v9-v30.html');
// ---- 3. scan each stage: functions, wraps, ids, flags, apis
const N = new Map(), E = [];
const node = (id, o) => { if (!N.has(id)) N.set(id, Object.assign({ id }, o)); return N.get(id); };
const edge = (from, rel_, to, o) => E.push(Object.assign({ from, rel: rel_, to }, o || {}));
const reFn = /(?:^|[\n;{}])\s*function\s+([A-Za-z_$][\w$]*)\s*\(/g, reVarFn = /\n\s*(?:var|let|const)\s+([A-Za-z_$][\w$]*)\s*=\s*function\b/g;
const reWrap = /(?:^|[\s;{(])([A-Za-z_$][\w$]*)\s*=\s*function\s*\(\)\s*\{\s*var\s+r\s*=\s*([A-Za-z_$][\w$]*)\.apply/g;
const reWrap2 = /\bvar\s+([A-Za-z_$][\w$]*)\s*=\s*([A-Za-z_$][\w$]*)\s*;\s*\2\s*=\s*function/g;
const reId = /\bid=["']([A-Za-z][\w-]*)["']|\.id\s*=\s*["']([A-Za-z][\w-]*)["']/g;
const reFlag = /\.get\(\s*["']([a-z0-9_]+)["']\s*\)/gi;
const reApi = /window\.__blast\.([A-Za-z_$][\w$]*)\s*=/g;
function scan(html) {
  const o = { fn: new Map(), id: new Set(), flag: new Set(), api: new Set(), wrap: new Set() }; let m;
  const lineAt = (() => { const idx = []; let p = -1; while ((p = html.indexOf('\n', p + 1)) >= 0) idx.push(p); return (i) => { let lo = 0, hi = idx.length; while (lo < hi) { const mid = (lo + hi) >> 1; if (idx[mid] < i) lo = mid + 1; else hi = mid; } return lo + 1; }; })();
  for (const re of [reFn, reVarFn]) { re.lastIndex = 0; while ((m = re.exec(html))) if (!o.fn.has(m[1])) o.fn.set(m[1], lineAt(m.index)); }
  for (const re of [reWrap2]) { re.lastIndex = 0; while ((m = re.exec(html))) o.wrap.add(m[2]); }
  reId.lastIndex = 0; while ((m = reId.exec(html))) o.id.add(m[1] || m[2]);
  reFlag.lastIndex = 0; while ((m = reFlag.exec(html))) o.flag.add(m[1]);
  reApi.lastIndex = 0; while ((m = reApi.exec(html))) o.api.add(m[1]);
  return o;
}
const count = (html, re) => (html.match(re) || []).length;
let prev = scan(fs.readFileSync(BASE, 'utf8')), prevHtml = fs.readFileSync(BASE, 'utf8');
node('step:root', { kind: 'step', n: 0, label: 'root', what: 'root base src/checkpoints/index-v9-v30.html (read only)' });
for (const [k, line] of prev.fn) { node('fn:' + k, { kind: 'fn', label: k, from: 'root', line }); edge('step:root', 'adds', 'fn:' + k); }
prev.id.forEach(k => { node('dom:#' + k, { kind: 'dom', label: '#' + k, from: 'root' }); edge('step:root', 'adds', 'dom:#' + k); });
prev.flag.forEach(k => { node('flag:' + k, { kind: 'flag', label: '?' + k + '=', from: 'root' }); edge('step:root', 'adds', 'flag:' + k); });
STEPS.forEach((s, i) => {
  const sid = 'step:' + s.id; node(sid, { kind: 'step', n: i + 1, label: s.id, what: s.what, marks: s.marks || [] });
  (s.src || []).forEach(f => { const fp = rel(G(f)); node('file:' + fp, { kind: 'file', label: fp }); edge(sid, 'src', 'file:' + fp);
    const full = G(f); if (/\.(js|css|html)$/.test(f) && fs.existsSync(full)) { const t = fs.readFileSync(full, 'utf8'); let m; reFlag.lastIndex = 0; while ((m = reFlag.exec(t))) { node('flag:' + m[1], { kind: 'flag', label: '?' + m[1] + '=' }); edge('file:' + fp, 'reads', 'flag:' + m[1]); } } });
  const f = byId[s.id]; if (!f) return;
  const html = fs.readFileSync(f, 'utf8'), cur = scan(html);
  for (const [k, line] of cur.fn) if (!prev.fn.has(k)) { node('fn:' + k, { kind: 'fn', label: k, from: s.id, line }); edge(sid, 'adds', 'fn:' + k); }
  // wraps: a function name assigned again (name = function ...) more often than in the previous stage
  for (const k of prev.fn.keys()) { const re = new RegExp('[\\s;{(]' + k.replace(/\$/g, '\\$') + '\\s*=\\s*function', 'g'); const d = count(html, re) - count(prevHtml, re); if (d > 0) edge(sid, 'wraps', 'fn:' + k, { times: d }); }
  cur.id.forEach(k => { if (!prev.id.has(k)) { node('dom:#' + k, { kind: 'dom', label: '#' + k, from: s.id }); edge(sid, 'adds', 'dom:#' + k); } });
  cur.flag.forEach(k => { if (!prev.flag.has(k)) { node('flag:' + k, { kind: 'flag', label: '?' + k + '=', from: s.id }); edge(sid, 'adds', 'flag:' + k); } });
  cur.api.forEach(k => { if (!prev.api.has(k)) { node('api:' + k, { kind: 'api', label: 'window.__blast.' + k, from: s.id }); edge(sid, 'adds', 'api:' + k); } });
  prev = cur; prevHtml = html;
});
// source locations: where each function is defined in the files a step reads (so q.js can point at src/... :line, not the stage file)
{ const loc = (t) => { const o = new Map(); let m; const idx = []; let q = -1; while ((q = t.indexOf('\n', q + 1)) >= 0) idx.push(q);
    const ln = (i) => { let lo = 0, hi = idx.length; while (lo < hi) { const mid = (lo + hi) >> 1; if (idx[mid] < i) lo = mid + 1; else hi = mid; } return lo + 1; };
    for (const re of [reFn, reVarFn]) { re.lastIndex = 0; while ((m = re.exec(t))) if (!o.has(m[1])) o.set(m[1], ln(m.index)); } return o; };
  const put = (fp, t) => { for (const [k, l] of loc(t)) { const n = N.get('fn:' + k); if (n && !n.src) { n.src = fp; n.srcLine = l; } } };
  STEPS.forEach(s => (s.src || []).forEach(f => { const full = G(f); if (/\.(js|html)$/.test(f) && fs.existsSync(full)) put(rel(full), fs.readFileSync(full, 'utf8')); }));
  put(rel(BASE), fs.readFileSync(BASE, 'utf8')); }
// __blast object keys of the base (state, members, start, test, ...)
{ const h = fs.readFileSync(byId[STEPS[STEPS.length - 1].id] || BASE, 'utf8'), i0 = h.indexOf('\nwindow.__blast = {'); if (i0 >= 0) { const body = h.slice(i0, i0 + 60000); const re = /\n {2}([A-Za-z_$][\w$]*)\s*:\s*(?:function|\{)/g; let m; while ((m = re.exec(body))) { node('api:' + m[1], { kind: 'api', label: 'window.__blast.' + m[1], from: 'base' }); } } }
// ---- 4. docs: decisions and mentions
const DOCDIRS = ['docs', 'city-blast', 'city-blast/rs-look', 'city-blast/levels-gd', 'city-blast/release', 'src'];
const reDec = /\b(D-blast-[A-Z0-9][A-Z0-9-]*[A-Z0-9]|GD-\d+|UX-\d+|FIX-\d+[a-z]?|R-\d+)\b/g;
const stepIds = new Set(STEPS.map(s => s.id)), fnNames = new Set([...N.values()].filter(n => n.kind === 'fn' && n.label.length > 5).map(n => n.label));
const walk = (d, depth) => { const out = []; if (!fs.existsSync(d)) return out; for (const e of fs.readdirSync(d, { withFileTypes: true })) { if (e.name.startsWith('.') || e.name === 'node_modules' || e.name === 'out') continue; const p = path.join(d, e.name); if (e.isDirectory() && depth > 0) out.push(...walk(p, depth - 1)); else if (e.isFile() && e.name.endsWith('.md')) out.push(p); } return out; };
const docs = [...new Set(DOCDIRS.flatMap(d => walk(path.join(ROOT, d), d === 'docs' ? 3 : 2)).concat(['README.md', 'BRIEF.md'].map(f => path.join(ROOT, f)).filter(fs.existsSync)))];
for (const p of docs) {
  const t = fs.readFileSync(p, 'utf8'), did = 'doc:' + rel(p), title = (t.match(/^#\s+(.+)$/m) || [, path.basename(p)])[1];
  node(did, { kind: 'doc', label: rel(p), title });
  const lines = t.split('\n'), seen = new Set();
  lines.forEach((ln, i) => { let m; reDec.lastIndex = 0;
    while ((m = reDec.exec(ln))) { const k = 'decision:' + m[1]; node(k, { kind: 'decision', label: m[1] }); const key = k + '@' + did; if (!seen.has(key)) { seen.add(key); edge(did, 'mentions', k, { line: i + 1, text: ln.trim().slice(0, 180) }); } }
    for (const w of ln.match(/`([A-Za-z_$][\w$.-]*)`/g) || []) { const x = w.slice(1, -1); const k = stepIds.has(x) ? 'step:' + x : fnNames.has(x) ? 'fn:' + x : null; if (k && !seen.has(k + '@' + did)) { seen.add(k + '@' + did); edge(did, 'mentions', k, { line: i + 1, text: ln.trim().slice(0, 180) }); } } });
}
// ---- 5. write
const nodes = [...N.values()], kinds = {}; nodes.forEach(n => { kinds[n.kind] = (kinds[n.kind] || 0) + 1; });
const head = (() => { try { return cp.execSync('git -C ' + JSON.stringify(ROOT) + ' rev-parse --short HEAD', { encoding: 'utf8' }).trim(); } catch (e) { return ''; } })();
fs.writeFileSync(path.join(OUTD, 'graph.json'), JSON.stringify({ commit: head, steps: STEPS.length, kinds, nodes, edges: E }));
const md = ['# City Blast game map', '', 'Generated by `node city-blast/graph/build-graph.js` at commit `' + head + '`. Search it with `node city-blast/graph/q.js <term>`. Do not edit by hand.', '',
  '| kind | count |', '|---|---|', ...Object.keys(kinds).sort().map(k => '| ' + k + ' | ' + kinds[k] + ' |'), '', '## Build steps (src/tools/build-main.js order)', '',
  '| # | step | what | adds fn / dom / flag | wraps |', '|---|---|---|---|---|',
  ...STEPS.map((s, i) => { const sid = 'step:' + s.id, ad = E.filter(e => e.from === sid && e.rel === 'adds'), wr = E.filter(e => e.from === sid && e.rel === 'wraps').map(e => e.to.slice(3));
    return '| ' + (i + 1) + ' | `' + s.id + '` | ' + String(s.what).replace(/\|/g, '/').slice(0, 160) + ' | ' + ['fn', 'dom', 'flag'].map(k => ad.filter(e => e.to.startsWith(k + ':')).length).join(' / ') + ' | ' + wr.slice(0, 8).join(', ') + (wr.length > 8 ? ' +' + (wr.length - 8) : '') + ' |'; }),
  '', '## Query switches (?x=)', '', ...[...N.values()].filter(n => n.kind === 'flag').sort((x, y) => x.label.localeCompare(y.label)).map(n => '- `' + n.label + '` ' + E.filter(e => e.to === n.id && e.rel === 'reads').map(e => e.from.slice(5)).join(', ')),
  '', '## Test API (window.__blast.*)', '', [...N.values()].filter(n => n.kind === 'api').map(n => '`' + n.label.replace('window.__blast.', '') + '`' + (n.from && n.from !== 'root' ? ' (' + n.from + ')' : '')).join(' · '), ''];
fs.writeFileSync(path.join(OUTD, 'GAME-MAP.md'), md.join('\n'));
console.log('ok   graph: ' + nodes.length + ' nodes, ' + E.length + ' edges ' + JSON.stringify(kinds) + ' -> city-blast/graph/graph.json, GAME-MAP.md');
