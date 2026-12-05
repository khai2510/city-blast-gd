#!/usr/bin/env node
/* Tra cứu nhanh cho Level Design (cùng họ với q.js).
 *   node city-blast/graph/lv.js rule <từ khoá>     tìm trong chuẩn GD (.claude/skills/blast-level-standard/SKILL.md), in cả mục chứa nó
 *   node city-blast/graph/lv.js <slot|tên>         một màn: tên, bậc, TNT, các toà (kiểu, vị trí), dòng bộ dựng, spec/Figma có chưa
 *   node city-blast/graph/lv.js list               mọi màn đang được Level sửa (TUNE trong src/main/wslv.js) theo slot
 *   node city-blast/graph/lv.js gate0 [slot]       cổng 0: màn đã có spec và ảnh Figma chưa (thiếu thì exit 1)
 *   node city-blast/graph/lv.js slots <game.html>  dựng lại bảng slot -> tên (city-blast/graph/slots.json) từ một bản build
 * Spec và Figma của một màn: city-blast/levels-gd/LV/<slug>/1-GD-SPEC.md và <slug>-fig.png (slug = tên màn, chữ thường, nối bằng -). */
'use strict';
const fs = require('fs'), path = require('path');
const ROOT = path.join(__dirname, '..', '..');
const SKILL = path.join(ROOT, '.claude/skills/blast-level-standard/SKILL.md');
const WSLV = path.join(ROOT, 'src/main/wslv.js'), HERO = path.join(ROOT, 'src/main/wslv-hero.js');
const SLOTS = path.join(__dirname, 'slots.json'), LVDIR = path.join(ROOT, 'city-blast/levels-gd/LV');
const slug = s => String(s).toLowerCase().normalize('NFD').replace(/[̀-ͯ]/g, '').replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
const args = process.argv.slice(2), cmd = args[0];
if (!cmd) { console.log(fs.readFileSync(__filename, 'utf8').split('\n').slice(1, 8).join('\n')); process.exit(0); }

function tune() { const s = fs.readFileSync(WSLV, 'utf8'), m = s.match(/var TUNE = (\{.*?\});\n/); return m ? JSON.parse(m[1]) : {}; }
function slots() { try { return JSON.parse(fs.readFileSync(SLOTS, 'utf8')); } catch (e) { return null; } }
function builders() { const out = {}; fs.readFileSync(HERO, 'utf8').split('\n').forEach((l, i) => { const m = l.match(/V5_PARTS\.(ws\w+)\s*=\s*function/); if (m) out[m[1]] = i + 1; }); return out; }
// one entry per level Level overrides: key (original name in TUNE), shown name, slot
function levels() {
  const T = tune(), S = slots(), out = [];
  for (const k in T) { const t = T[k], name = (t.L && t.L.name) || k; let slot = null;
    if (S) { const i = S.names.indexOf(name); slot = i >= 0 ? i + 1 : null; }
    out.push({ key: k, name, slot, t }); }
  return out.sort((a, b) => (a.slot || 999) - (b.slot || 999));
}
function files(name) { const d = path.join(LVDIR, slug(name)); return { dir: d, spec: fs.existsSync(path.join(d, '1-GD-SPEC.md')), fig: fs.existsSync(path.join(d, slug(name) + '-fig.png')) }; }
function find(q) { const L = levels(); const n = +q;
  return L.find(l => n && l.slot === n) || L.find(l => slug(l.name) === slug(q)) || L.find(l => slug(l.key) === slug(q)) || L.find(l => slug(l.name).includes(slug(q))); }

if (cmd === 'rule') {
  const q = args.slice(1).join(' ').toLowerCase(); if (!fs.existsSync(SKILL)) { console.log('thiếu ' + SKILL); process.exit(1); }
  const lines = fs.readFileSync(SKILL, 'utf8').split('\n'), heads = [];
  lines.forEach((l, i) => { if (/^#{2,4} /.test(l)) heads.push(i); });
  const shown = new Set(); let n = 0;
  lines.forEach((l, i) => { if (!l.toLowerCase().includes(q)) return; const h = [...heads].reverse().find(x => x <= i); if (h == null || shown.has(h)) return; shown.add(h); n++;
    const end = heads.find(x => x > h) ?? lines.length; console.log('\n' + lines.slice(h, end).join('\n').trim()); });
  console.log('\n' + n + ' mục khớp "' + q + '"'); process.exit(0);
}
if (cmd === 'list') {
  const S = slots(); if (!S) console.log('(chưa có slots.json: chạy lv.js slots <game.html> để có số slot)');
  for (const l of levels()) { const f = files(l.name);
    console.log((l.slot ? String(l.slot).padStart(2) : ' ?') + '  ' + l.name.padEnd(18) + ' TNT ' + String(l.t.tnt || '-').padStart(2) + '  bậc ' + ((l.t.L && l.t.L.tier) || '-') + '  toà ' + ((l.t.set || []).length || '-') + '  spec ' + (f.spec ? 'có' : 'THIẾU') + '  figma ' + (f.fig ? 'có' : 'THIẾU') + (l.key !== l.name ? '   (dữ liệu gốc: ' + l.key + ')' : '')); }
  process.exit(0);
}
if (cmd === 'gate0') {
  const L = args[1] ? [find(args[1])].filter(Boolean) : levels(); let bad = 0;
  if (!L.length) { console.log('không tìm thấy màn ' + args[1]); process.exit(1); }
  for (const l of L) { const f = files(l.name); const ok = f.spec && f.fig; if (!ok) bad++;
    console.log((ok ? 'ĐẠT  ' : 'TRƯỢT') + ' ' + (l.slot || '?') + ' ' + l.name + (ok ? '' : '  thiếu ' + [!f.spec && 'LV/' + slug(l.name) + '/1-GD-SPEC.md', !f.fig && 'LV/' + slug(l.name) + '/' + slug(l.name) + '-fig.png'].filter(Boolean).join(', '))); }
  console.log(bad ? '\nCổng 0 trượt: chưa được dựng hay gửi các màn trên.' : '\nCổng 0 đạt.'); process.exit(bad ? 1 : 0);
}
if (cmd === 'slots') {
  const F = args[1]; if (!F) { console.log('cần đường dẫn bản build'); process.exit(1); }
  const LIB = process.env.BLAST_LIBS; if (!LIB) { console.log('cần BLAST_LIBS (xem TOOLS.md)'); process.exit(1); }
  const { chromium } = require('playwright');
  (async () => { const b = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] }), p = await b.newPage();
    await p.route(/three\.min\.js/, r => r.fulfill({ body: fs.readFileSync(path.join(LIB, 'three.min.js')), contentType: 'application/javascript' }));
    await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIB, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
    await p.route('http://game.local/**', r => r.fulfill({ body: fs.readFileSync(F), contentType: 'text/html' }));
    await p.goto('http://game.local/'); for (let i = 0; i < 80; i++) { await p.waitForTimeout(500); if (await p.evaluate('!!(window.__blast&&__blast.lv7&&__blast.lv7.L)')) break; }
    const names = await p.evaluate('__blast.lv7.L().map(l=>l.name)'); await b.close();
    fs.writeFileSync(SLOTS, JSON.stringify({ built: new Date().toISOString().slice(0, 10), names }, null, 1) + '\n'); console.log('slots.json: ' + names.length + ' màn'); })();
  return;
}
const l = find(args.join(' '));
if (!l) { console.log('không tìm thấy "' + args.join(' ') + '" trong TUNE (src/main/wslv.js). Màn chưa được Level sửa thì tra bằng q.js.'); process.exit(1); }
const B = builders(), f = files(l.name), L = l.t.L || {};
console.log('Màn ' + (l.slot || '?') + ' · ' + l.name + (l.key !== l.name ? '  (dữ liệu gốc: ' + l.key + ')' : ''));
console.log('  bậc ' + (L.tier || '-') + (L.hard ? ' (nhãn Hard)' : '') + ' · TNT ' + (l.t.tnt || '-') + (L.pad ? ' · bãi r ' + L.pad.r + ' lệch z ' + L.pad.dz : '') + (L.ftip ? ' · câu khi thua: "' + L.ftip + '"' : ''));
if (L.base) console.log('  luật đế: ' + JSON.stringify(L.base));
(l.t.set || []).forEach(q => { const extra = Object.keys(q).filter(k => !['id', 'kind', 'x', 'z'].includes(k)).map(k => k + '=' + q[k]).join(' ');
  console.log('  ' + q.id + '  ' + q.kind.padEnd(15) + ' (' + q.x + ', ' + q.z + ')' + (extra ? '  ' + extra : '') + (B[q.kind] ? '   → src/main/wslv-hero.js:' + B[q.kind] : '')); });
console.log('  spec: ' + (f.spec ? path.relative(ROOT, f.dir) + '/1-GD-SPEC.md' : 'THIẾU') + ' · figma: ' + (f.fig ? 'có' : 'THIẾU'));
