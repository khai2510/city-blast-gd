#!/usr/bin/env node
/* Tra cứu nhanh cho Level Design (cùng họ với q.js).
 *   node city-blast/graph/lv.js rule <từ khoá>     tìm trong chuẩn GD (.claude/skills/blast-level-standard/SKILL.md), in cả mục chứa nó
 *   node city-blast/graph/lv.js <slot|tên>         một màn: tên, bậc, TNT, các toà (kiểu, vị trí), dòng bộ dựng, spec/Figma có chưa
 *   node city-blast/graph/lv.js list               mọi màn đang được Level sửa (TUNE trong src/main/wslv.js) theo slot
 *   node city-blast/graph/lv.js gate0 [slot]       cổng 0: màn đã có spec và ảnh Figma chưa (thiếu thì exit 1)
 *   node city-blast/graph/lv.js slots <game.html>  dựng lại bảng slot -> tên (city-blast/graph/slots.json) từ một bản build
 *   node city-blast/graph/lv.js check <game.html> <slot>  CỔNG KIẾN TRÚC (08/12, bắt buộc trước khi báo): chiều cao toà chính / toà phụ theo chặng,
 *        bố cục không trùng màn trước / sau, số khối, bãi vàng, spec + Figma; ghép ảnh màn trước · màn này · màn sau · màn 32 để soát bằng mắt. Trượt = exit 1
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
if (cmd === 'check') {
  // CỔNG KIẾN TRÚC (Khai 08/12: "lần thứ 2 rồi mà không đạt… luôn miss kiểm tra kiến trúc cấu trúc và độ cao toà nhà").
  // Đo trên bản build thật, không theo ý mình: đỉnh khối cao nhất từng toà (mét), so với mức tối thiểu của chặng; bố cục so với màn
  // trước và sau (trùng = cùng số toà, cùng chỗ trong 3 m, cùng cỡ); số khối; bãi; spec + Figma. In bảng ĐẠT/TRƯỢT, ghép ảnh so sánh.
  const F = args[1], SL = +args[2]; if (!F || !SL) { console.log('lv.js check <game.html> <slot>'); process.exit(1); }
  const LIB = process.env.BLAST_LIBS; if (!LIB) { console.log('cần BLAST_LIBS (xem TOOLS.md)'); process.exit(1); }
  // mức tối thiểu (chuẩn mục 4.4; toà chính lấy từ GIỮA dải trở lên, không lấy mép dưới)
  const STAGE = n => n <= 10 ? { st: 'gỗ', main: 30, side: 12 } : n <= 20 ? { st: 'gạch', main: 45, side: 15 } : { st: 'bê tông trở lên', main: 60, side: 15 };
  const { chromium } = require('playwright');
  (async () => { const b = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] }), p = await b.newPage({ viewport: { width: 393, height: 852 } });
    await p.route(/fonts\.(googleapis|gstatic)/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
    await p.route(/three\.min\.js/, r => r.fulfill({ body: fs.readFileSync(path.join(LIB, 'three.min.js')), contentType: 'application/javascript' }));
    await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIB, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
    await p.route('http://game.local/**', r => r.fulfill({ body: fs.readFileSync(F), contentType: 'text/html' }));
    await p.goto('http://game.local/?dev=1'); for (let i = 0; i < 80; i++) { await p.waitForTimeout(500); if (await p.evaluate('!!(window.__blast&&__blast.test&&__blast.lv7)')) break; }
    const names = await p.evaluate(() => __blast.lv7.L().map(L => L.name)), N = names.length, L32 = names.indexOf('Sky Saucer') + 1;
    const read = async (n) => { const r = await p.evaluate((i) => { const T = __blast.test, L = __blast.lv7.L()[i]; T.play(i, 1); T.run(4);
        const I = __blast.lv7.info().filter(b => b.bid && !b.an), bb = {}, keep = {};
        I.forEach(b => { if (b.kp) { keep[b.bid] = 1; } const r = bb[b.bid] || (bb[b.bid] = { x0: 1e9, x1: -1e9, z0: 1e9, z1: -1e9, top: 0, n: 0 });
          r.x0 = Math.min(r.x0, b.x - b.hx); r.x1 = Math.max(r.x1, b.x + b.hx); r.z0 = Math.min(r.z0, b.z - b.hz); r.z1 = Math.max(r.z1, b.z + b.hz); r.top = Math.max(r.top, b.y + (b.h || 0)); r.n++; });
        return { name: L.name, tier: L.tier || '', hard: !!L.hard, pad: L.pad || null, bb, keep, keeps: (L.keeps || []).length }; }, n - 1);
      await p.waitForTimeout(300); const shot = await p.screenshot(); return Object.assign(r, { n, shot }); };
    const me = await read(SL), prev = SL > 1 ? await read(SL - 1) : null, next = SL < N ? await read(SL + 1) : null, ref = L32 && L32 !== SL ? await read(L32) : null;
    await b.close();
    const S = STAGE(SL), out = []; let fail = 0; const row = (ok, what, val) => { if (!ok) fail++; out.push((ok ? 'ĐẠT   ' : 'TRƯỢT ') + what + ': ' + val); };
    const B = Object.entries(me.bb).filter(([k]) => !me.keep[k]).map(([k, v]) => Object.assign({ id: k, cx: (v.x0 + v.x1) / 2, cz: (v.z0 + v.z1) / 2, w: v.x1 - v.x0, d: v.z1 - v.z0 }, v));
    B.sort((a, c) => c.top - a.top); const main = B[0];
    row(main && main.top >= S.main, 'toà chính cao ≥ ' + S.main + ' m (chặng ' + S.st + ')', main ? main.id + ' ' + main.top.toFixed(1) + ' m' : 'không có toà');
    B.slice(1).forEach(q => row(q.top >= S.side, 'toà phụ ' + q.id + ' cao ≥ ' + S.side + ' m', q.top.toFixed(1) + ' m'));
    const nm = B.reduce((a, q) => a + q.n, 0); row(nm <= 450, 'cả màn ≤ 450 khối', nm); B.forEach(q => { if (q.n > 270) row(false, 'toà ' + q.id + ' ≤ 270 khối', q.n); });
    if (me.pad) { const out2 = B.filter(q => Math.hypot(Math.max(Math.abs(q.cx - me.pad.dx) , 0) + q.w / 2, Math.abs(q.cz - me.pad.dz) + q.d / 2) > me.pad.r + 0.5); row(!out2.length, 'mọi toà trong bãi (r ' + me.pad.r + ')', out2.length ? 'ra ngoài: ' + out2.map(q => q.id).join(',') : 'ok'); }
    // kiểu bố cục: vị trí các toà so với toà chính (toà chính = toà to nhất: đáy × cao) (gập đối xứng trái/phải), bỏ qua số toà và cỡ. Trùng kiểu = ≥ 60 % toà của màn ít toà hơn
    // có toà ở cùng chỗ (trong 4 m) bên màn kia. Bắt được "toà chính giữa + các khối đối xứng ở góc" lặp lại dù số toà khác nhau.
    const sig = (r) => { const q = Object.entries(r.bb).filter(([k]) => !r.keep[k]).map(([, v]) => ({ cx: (v.x0 + v.x1) / 2, cz: (v.z0 + v.z1) / 2, top: v.top, vol: (v.x1 - v.x0) * (v.z1 - v.z0) * v.top }));
      q.sort((a, c) => c.vol - a.vol); const h = q[0]; return q.slice(1).map(c => ({ x: Math.abs(c.cx - h.cx), z: c.cz - h.cz })); };
    const simil = (A, C) => { const [a, c] = A.length <= C.length ? [A, C] : [C, A]; if (!a.length) return 0; return a.filter(u => c.some(v => Math.hypot(u.x - v.x, u.z - v.z) < 4)).length / a.length; };
    const same = (A, C) => simil(A, C) >= 0.6;
    [prev, next].forEach(o => { if (o) row(!same(sig(me), sig(o)), 'bố cục khác màn ' + o.n + ' (' + o.name + ')', same(sig(me), sig(o)) ? 'TRÙNG KIỂU (' + Math.round(100 * simil(sig(me), sig(o))) + ' % toà cùng chỗ so với toà chính)' : 'khác (' + Math.round(100 * simil(sig(me), sig(o))) + ' %)'); });
    { const tf = path.join(LVDIR, slug(me.name), 'tester.md'); row(fs.existsSync(tf), 'có kết quả tester AI (LV/' + slug(me.name) + '/tester.md, ≥ 3 người, chạy bằng city-blast/graph/play.js)', fs.existsSync(tf) ? 'có' : 'THIẾU'); }
    const f = files(me.name); row(f.spec && f.fig, 'có spec + khung Figma chốt', (f.spec ? 'spec' : 'thiếu spec') + ' · ' + (f.fig ? 'figma' : 'thiếu figma'));
    // ảnh so sánh: màn trước · màn này · màn sau · màn 32 (soát bằng mắt: kiến trúc thật, chi tiết, khác nhau)
    const shots = [prev, me, next, ref].filter(Boolean), dir = path.join(LVDIR, slug(me.name)); fs.mkdirSync(dir, { recursive: true });
    const html = '<body style="margin:0;display:flex;background:#fff;font:14px sans-serif">' + shots.map(o => '<div style="width:393px"><div style="padding:4px">' + (o === me ? '<b>' : '') + o.n + ' ' + o.name + (o === me ? '</b>' : '') + '</div><img width=393 src="data:image/png;base64,' + o.shot.toString('base64') + '"></div>').join('') + '</body>';
    const b2 = await chromium.launch(), p2 = await b2.newPage({ viewport: { width: 393 * shots.length, height: 880 } }); await p2.setContent(html); await p2.waitForTimeout(300);
    const img = path.join(dir, 'check-compare.png'); await p2.screenshot({ path: img }); await b2.close();
    console.log('CỔNG KIẾN TRÚC · màn ' + SL + ' ' + me.name + ' · ' + B.length + ' toà (không tính toà xanh)\n' + out.join('\n') + '\nảnh so sánh: ' + path.relative(ROOT, img) + '\n' + (fail ? 'TRƯỢT ' + fail + ' mục: dựng lại, chưa được báo' : 'ĐẠT: còn phải soát ảnh so sánh bằng mắt (kiến trúc thật, không thua màn 32)'));
    process.exit(fail ? 1 : 0); })();
  return;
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
