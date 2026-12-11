#!/usr/bin/env node
/* City Blast! checks for FIX-1203e (Khai 03/12: TEST build with the new Gemini art; ?fx1203e=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1203e.js <game.html> [shots dir]
 * One headless Chrome, 393 x 852 touch (?sa=59,0,34,0), real taps on the game's own buttons. Prints PASS / FAIL, exits 1 on a FAIL
 * or a page error. The expected images are the files in src/gemart/assets-1203e (compared as data URIs).
 *   O1   the fx1203e code (head + main) makes no network call (no URL / fetch / XHR / import)
 *   A*   default build, every new slot shows its new image (computed style of the live element = the asset's data URI):
 *        A1 Home (Play, gear, coin pill + coin, avatar, tab bar, selected tab, tab icons, the 10 Home layers H01-H09 / L14, the baked
 *        hero layer hidden), A2 City map (back, locked / current node, Map tab icon), A3 Settings (panel, ribbon, toggles, Done),
 *        A4 Upgrades (close, coin pill), A5 Hard booster picker, the Hard slot nearest 34 (close, panel, booster icons), A6 L1 tutorial (hand, speech bubble),
 *        A7 L2 planning (level pill, gear disc), A8 lose card (panel, ribbon, meter track / fill, Try Again), A9 the 3D inputs
 *        (GEM_TEX textures T01-T07, lot T09, lawn T10, charge sprite I01; the timber / brick / concrete families carry the g7 keys)
 *   B1   ?fx1203e=0: no fx3e / gem class, no element on Home / Map / Settings / L2 shows any new image, the baked hero is back
 *   B2   tap targets unchanged: Play, gear, Map bubble, LEVEL sign, tabs, coin pill: same rect on and off (<= 0.5 px)
 *   M*   no magenta on screen: every screen above sampled (screenshot pixels with R > 200, B > 200, G < 90, |R - B| < 70) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1203e-shots'));
const SA = '&sa=59,0,34,0', VW = 393, VH = 852;
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const HTML = fs.readFileSync(FILE, 'utf8');
const AD = process.env.FX3E_ASSETS ? path.resolve(process.env.FX3E_ASSETS) : path.join(__dirname, '..', 'gemart', 'assets-p1');   // Art WS 04/12: the release set is P1
const NOGROUND = process.env.FX3E_GROUND !== 'on';   // release: level dirt / grass stay original (Khai 04/12: ground = Level scope)
const NOHOME = process.env.FX3E_HOME !== 'on';   // Art WS 04/12: the Home scene stays the game's own (build step env FX3E_HOME=off)
const META = JSON.parse(fs.readFileSync(path.join(AD, 'assets.json'), 'utf8'));
const URI = {}; Object.keys(META).forEach(n => { URI[n] = 'data:image/webp;base64,' + fs.readFileSync(path.join(AD, n + '.webp')).toString('base64'); });
const has = (v, n) => typeof v === 'string' && v.includes(URI[n]);
// QA r4: Home PLAY / coin pills are drawn as 3 cut pieces of the same art (main/ui1204-patch.js), no border-image
const PIECE = (n, k) => 'data:image/webp;base64,' + fs.readFileSync(path.join(AD, n + '-' + k + '.webp')).toString('base64');
const has3 = (v, n) => typeof v === 'string' && ['l', 'm', 'r'].every(k => v.includes(PIECE(n, k)));
const slot3 = (id, what, c, n) => item(id, what + ' = ' + n + ' (' + (META[n] || {}).id + ', 3 pieces)', !!c && (has(c.bi, n) || has3(c.bg, n)), c ? String(c.bg).slice(0, 120) : 'none');
const anyNew = (v) => typeof v === 'string' && Object.keys(URI).some(n => v.includes(URI[n]));
const K = 'blastRush.save.v2', R = [], errs = [];
const SIG = (() => { const m = HTML.match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = (but) => { const o = {}; ALL.filter(k => !(but || []).includes(k)).forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 2, net: 2, sky: 2 }, bst: {}, pre: { t: { wreck: 1, net: 1, sky: 1 } } }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, ok: !!ok }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(5) + name + (note != null && note !== '' ? '  [' + String(note).slice(0, 600) + ']' : '')); };
let browser;
async function open(q, save) {
  const ctx = await browser.newContext({ viewport: { width: VW, height: VH }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.route(u => !/^(file|data|blob|about):/.test(String(u)) && !/cdnjs\.cloudflare\.com|rapier\.mjs|fonts\.(googleapis|gstatic)\.com/.test(String(u)), r => r.abort());
  if (save) await p.addInitScript(save);
  await p.goto('file://' + FILE + '?' + SA.slice(1) + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  await p.waitForTimeout(900);
  return p;
}
const close = (p) => p.context().close();
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tap = async (p, sel, wait) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(wait == null ? 700 : wait); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const plan = (p) => p.waitForFunction(() => window.__blast.state().phase === 'plan' && window.__blast.state().screen === 'game', null, { timeout: 300000, polling: 200 });
const st = (p) => p.evaluate(() => { const s = window.__blast.state(); return { ph: s.phase, sc: s.screen, left: s.left, res: s.result ? { ok: s.result.ok } : null }; });
const members = (p) => p.evaluate(() => window.__blast.members().filter(m => m.pickable && !m.keep && !m.hitKeep && !m.prop && m.onScreen && m.standing && m.sx > 40 && m.sx < 353 && m.sy > 140 && m.sy < 690).map(m => ({ f: m.floor, sx: Math.round(m.sx), sy: Math.round(m.sy) })));
// computed style of one element (pseudo optional): background-image, border-image-source, content
const cs = (p, sel, pseudo) => p.evaluate(([s, ps]) => { const e = document.querySelector(s); if (!e) return null; const c = getComputedStyle(e, ps || null);
  return { bg: c.backgroundImage, bi: c.borderImageSource, ct: c.content, disp: c.display }; }, [sel, pseudo || null]);
// every element's (and ::before / ::after) images on the page, for the off check
const allImgs = (p) => p.evaluate(() => { const out = []; document.querySelectorAll('body *').forEach(e => { [null, '::before', '::after'].forEach(ps => { const c = getComputedStyle(e, ps);
  [c.backgroundImage, c.borderImageSource, c.content].forEach(v => { if (v && v.indexOf('data:image/webp') >= 0) out.push(v); }); }); }); return out; });
// magenta pixels in a screenshot (decoded in the page)
const MAG = [];
const magenta = async (p, name) => { const buf = await p.screenshot({ type: 'png' }); fs.writeFileSync(path.join(SHOTS, name + '.png'), buf);
  const n = await p.evaluate(async (b64) => { const im = new Image(); im.src = 'data:image/png;base64,' + b64; await im.decode(); const c = document.createElement('canvas'); c.width = im.width; c.height = im.height;
    const x = c.getContext('2d'); x.drawImage(im, 0, 0); const d = x.getImageData(0, 0, c.width, c.height).data; let k = 0;
    for (let i = 0; i < d.length; i += 4) { const r = d[i], g = d[i + 1], bl = d[i + 2]; if (r > 200 && bl > 200 && g < 90 && Math.abs(r - bl) < 70) k++; } return k; }, buf.toString('base64'));
  MAG.push({ name, n }); return n; };
const slot = (id, what, v, n) => item(id, what + ' = ' + n + ' (' + (META[n] || {}).id + ')', has(v, n), has(v, n) ? '' : String(v).slice(0, 120));
const RECTS = ['#play', '#gearBtn', '#uicMapB', '#ulSign', '#toHome', '#toShop', '#hCoins'];
const rects = (p) => p.evaluate((L) => { if(!document.getElementById('fxNoAnim')){ const st = document.createElement('style'); st.id = 'fxNoAnim'; st.textContent = '*,*::before,*::after{animation:none!important;transition:none!important}'; document.head.appendChild(st); } document.body.offsetWidth; return L.map(s => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(); return [s, +r.left.toFixed(1), +r.top.toFixed(1), +r.width.toFixed(1), +r.height.toFixed(1)]; }); }, RECTS);

(async () => {
  // ================= O1 offline
  const seg = [];
  { const a = HTML.indexOf('<!-- main/fx1203e.js -->'), b = HTML.indexOf('</style>', a); if (a >= 0 && b > a) seg.push(HTML.slice(a, b).replace(/data:image\/webp;base64,[A-Za-z0-9+/=]+/g, 'DATA')); }
  { const a = HTML.indexOf('// ---- main/fx1203e.js'), b = HTML.indexOf('// ---- end main/fx1203e.js'); if (a >= 0 && b > a) seg.push(HTML.slice(a, b)); }
  { const a = HTML.indexOf('// ---- fx1203e engine'); if (a >= 0) seg.push(HTML.slice(a, HTML.indexOf('\n// ', a + 20) + 1)); }
  const net = seg.join('\n').match(/https?:\/\/|fetch\s*\(|XMLHttpRequest|import\s*\(|sendBeacon|WebSocket/g);
  item('O1', 'the fx1203e code (head, engine, main; ' + seg.join('').length + ' chars) has no URL / fetch / XHR / import; images inlined', seg.length === 3 && !net, net ? net.join(',') : '');

  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  let onRects = null;
  // ================= A1-A4: Home, Map, Settings, Upgrades
  {
    const p = await open('', seed({ level: 20, coins: 300 }));
    const fx = await p.evaluate(() => window.__blast.fx1203e);
    item('A0', 'fx1203e on by default (on ' + fx.on + ', gem skin ' + fx.gem + ', ' + fx.layers + ' Home layers, err ' + fx.err + ')', fx.on && fx.gem && fx.layers === (NOHOME ? 0 : 10) && !fx.err);
    await magenta(p, 'home'); onRects = await rects(p);
    slot3('A1a', 'Home Play', await cs(p, '#play'), 'btn-green');
    const g = (await cs(p, '#gearBtn')).bg; item('A1b', 'Home gear = I07 glyph on U06 disc', has(g, 'ic-gear') && has(g, 'btn-round'));
    slot3('A1c', 'Home coin pill', await cs(p, '#hCoins'), 'pill-coin');
    slot('A1d', 'Home coin', (await cs(p, '#hCoins .coin')).bg, 'ic-coin');
    slot('A1e', 'Home avatar', (await cs(p, '#ulTop .ulAv')).bg, 'hm-avatar');
    slot('A1f', 'tab bar', (await cs(p, '#ulTabs')).bi, 'tabbar');
    slot('A1g', 'selected tab', (await cs(p, '#ulTabs .ulTab.on')).bi, 'tab-on');
    slot('A1h', 'Home tab icon', (await cs(p, '#toHome .u2ic')).bg, 'tab-home');
    slot('A1i', 'Upgrades tab icon', (await cs(p, '#toShop .u2ic')).bg, 'tab-upg');
    if (!NOHOME) for (const [c, n] of [['gr', 'hm-ground'], ['sk', 'hm-skyline'], ['cr', 'hm-crane'], ['bu', 'hm-building'], ['fe', 'hm-fence'], ['pi', 'hm-pile'], ['sh', 'hm-shop'], ['c1', 'hm-cloud'], ['tx', 'hm-taxi']])
      slot('A1-' + c, 'Home layer .' + c, (await cs(p, '#fx3eHome .' + c)).bg, n);
    const hero = await cs(p, '#u2Hero'); item('A1z', NOHOME ? 'the Home scene is the game\'s own (hero layer shown, no #fx3eHome)' : 'the baked hero layer (E2) hidden', NOHOME ? (hero && hero.disp !== 'none' && !(await p.evaluate(() => !!document.getElementById('fx3eHome')))) : (hero && hero.disp === 'none'));
    await tap(p, '#uicMapB', 2200); await magenta(p, 'map');
    const bk = (await cs(p, '#cmBack')).bg; item('A2a', 'Map back = I08 glyph on U06 disc', has(bk, 'ic-back') && has(bk, 'btn-round'));
    slot('A2b', 'Map locked node', (await cs(p, '.cmN.lock:not(.boss)')).bg, 'node-lock');
    slot('A2c', 'Map current node', (await cs(p, '.cmN.cur:not(.boss)')).bg, 'node-cur');
    slot('A2d', 'Map tab icon', (await cs(p, '#toMap .ic')).bg, 'tab-map');
    slot('A2e', 'Map Hard tag', (await cs(p, '.cmN .hd')).bg, 'tag-hard');
    await tap(p, '#cmBack', 1500);
    await tap(p, '#gearBtn', 1200); await magenta(p, 'settings');
    slot('A3a', 'Settings panel', (await cs(p, '#settings .card')).bi, 'panel');
    slot('A3b', 'Settings ribbon', (await cs(p, '#settings .chead')).bi, 'ribbon');
    const sw = (await cs(p, '.tog .sw')).bg; item('A3c', 'Settings toggle = U07 / U08', has(sw, 'tog-on') || has(sw, 'tog-off'));
    slot('A3d', 'Settings Done', (await cs(p, '#setClose')).bi, 'btn-green');
    await tap(p, '#setClose', 1000);
    await tap(p, '#toShop', 1500); await magenta(p, 'upgrades');
    item('A4a', 'Upgrades close = I09 glyph', has((await cs(p, '#shopBack')).bg, 'ic-close'));
    slot('A4b', 'Upgrades coin pill', (await cs(p, '#shopCoins')).bi, 'pill-coin');
    await close(p);
  }
  // ================= A5 Hard booster picker (was slot 34; the 58-level order 09/12 moved it: the Hard slot nearest 34 is read from the
  // level data, boss slots left out)
  {
    let HL = 33;
    { const q = await open('', seed({ level: 0, coins: 0 }));
      const t = await q.evaluate(() => window.__blast.tap2 && window.__blast.tap2.table ? window.__blast.tap2.table() : []).catch(() => []);
      const hs = t.filter(r => r.hard && !r.boss && r.L >= 13).map(r => r.L - 1).sort((a, b) => Math.abs(a - 33) - Math.abs(b - 33) || a - b);
      if (hs.length) HL = hs[0]; console.log('     A5 Hard level = ' + (HL + 1) + ' (of ' + t.length + ')'); await close(q); }
    const p = await open('', seed({ level: HL, coins: 300 }));
    await tap(p, '#play', 2200); await magenta(p, 'picker');
    item('A5a', 'picker close = I09 glyph', has((await cs(p, '#bpClose')).bg, 'ic-close'));
    { const v = (await cs(p, '#bPick .bcard')).bi;   // Art WS r4 08/12: a Hard level's picker wears the purple frame (gemart/fix_r4.py: P1 panel recoloured)
      item('A5b', 'picker panel = panel-hard (U11 recoloured, Hard level)', typeof v === 'string' && v.includes(PIECE('panel', 'hard')), String(v).slice(0, 120)); }
    const ic = await p.evaluate(() => [...document.querySelectorAll('.bpt')].map(e => { const i = e.querySelector('img,.bi'); return i ? getComputedStyle(i).content : ''; }));
    item('A5c', 'picker booster icons = I03 / I04 / I05 (' + ic.length + ' tiles)', ic.length >= 3 && ['ic-ball', 'ic-net', 'ic-sky'].every(n => ic.some(v => has(v, n))));
    const tex = await p.evaluate(() => window.__blast.fx1203e.tex());
    const img = (k, n) => tex.img[k] === URI[n].length + ':' + URI[n].slice(-24);
    const fams = ['glass', 'brick', 'concrete', 'steel', 'stone', 'timber'].map(f => f + ':' + (tex.fam[f] || {}).tex + '/' + (tex.fam[f] || {}).keys);
    item('A9', '3D inputs: ' + fams.join(' '), img('gem_glass', 'tx-glass') && img('gem_brick', 'tx-brick') && img('gem_concrete', 'tx-concrete') && img('gem_steel', 'tx-steel') && img('gem_stone', 'tx-stone') &&
      img('gem_pier', 'tx-pier') && img('gem_wood', 'tx-wood') && (NOGROUND ? !img('la_sand', 'tx-dirt') && !img('grass', 'tx-grass') : img('la_sand', 'tx-dirt') && img('grass', 'tx-grass')) && !img('tnt', 'ic-tnt') && !!tex.img.tnt &&   /* Khai 11/12: placed TNT = Figma A2 (I01 only with ?tntgem=1) */
      tex.fam.brick.tex === 'gem_brick' && tex.fam.timber.tex === 'gem_wood' && tex.fam.brick.keys >= 5 && tex.fam.timber.keys >= 5, JSON.stringify(tex.img).slice(0, 300));
    await close(p);
  }
  // ================= A6 L1 tutorial (hand, bubble)
  {
    const p = await open('', seed({ level: 0, coins: 0, intro: done(['dbltap', 't2l1', 't2l2']) }));
    await tap(p, '#play', 1500); if (await sheetUp(p)) await tap(p, '#bpPlay');
    await p.waitForFunction(() => { const h = document.getElementById('hand'), m = document.getElementById('inMom'); return h && !h.classList.contains('hidden') && m && !m.classList.contains('hidden'); }, null, { timeout: 60000, polling: 250 }).catch(() => {});
    await p.waitForTimeout(800); await magenta(p, 'l1');
    slot('A6a', 'L1 hand', (await cs(p, '#hand')).bg, 'ic-hand');
    slot('A6b', 'L1 speech bubble', (await cs(p, '#inMom')).bi, 'bubble');
    await close(p);
  }
  // ================= A7 L2 planning + A8 lose card (every TNT on the top floor)
  {
    const p = await open('', seed({ level: 1, coins: 100 }));
    await tap(p, '#play', 1500); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); await p.waitForTimeout(1500);
    const ms = await members(p); if (ms.length) { await p.touchscreen.tap(ms[0].sx, ms[0].sy); await p.waitForTimeout(800); }
    await magenta(p, 'l2');
    slot('A7a', 'level pill', (await cs(p, '#lvPill')).bi, 'pill-level');
    const pb = (await cs(p, '#top #pauseBtn', '::before')).bg; item('A7b', 'in-level gear = I07 on U06 (Khai 22/11 sflay S2)', has(pb, 'ic-gear') && has(pb, 'btn-round'));
    const resUp = () => p.evaluate(() => { const r = document.getElementById('result'); return !!(r && !r.classList.contains('hidden') && window.__blast.state().result); });
    const t0 = Date.now();
    while (!(await resUp()) && Date.now() - t0 < 280000) {
      const s = await st(p);
      if (s.ph === 'plan' && s.sc === 'game') {
        for (let k = 0; k < 3; k++) { const z = await st(p); if (!z.left || z.ph !== 'plan') break; const mm = await members(p); if (!mm.length) break;
          const m = mm.sort((a, b) => b.f - a.f)[0]; await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(600); }
        if ((await st(p)).ph === 'plan') await tap(p, '#blast', 300).catch(() => {});
      }
      await p.waitForTimeout(1000);
    }
    for (let k = 0; k < 20; k++) { await p.waitForTimeout(500); const up = await p.evaluate(() => { const e = document.querySelector('#result .card'); return !!(e && e.checkVisibility({ opacityProperty: true }) && getComputedStyle(e).opacity > 0.95); }); if (up && k > 3) break; }
    await magenta(p, 'lose');
    const s = await st(p); console.log('INFO lose setup: result ' + (s.res ? (s.res.ok ? 'win' : 'fail') : 'none'));
    slot('A8a', 'result panel', (await cs(p, '#result .card')).bi, 'panel');
    slot('A8b', 'result ribbon', (await cs(p, '#result #rTitle')).bi, 'ribbon');
    slot('A8c', 'result meter track', (await cs(p, '#rMeter')).bi, 'bar-track');
    slot('A8d', 'result meter fill', (await cs(p, '#result #rmFill')).bi, 'bar-fill');
    const big = await p.evaluate(() => { const e = [...document.querySelectorAll('#result .card .big')].find(x => x.getBoundingClientRect().width > 0); return e ? getComputedStyle(e).borderImageSource : null; });
    slot('A8e', 'result primary (Try Again)', big, 'btn-green');
    await close(p);
  }
  // ================= B: ?fx1203e=0
  {
    const p = await open('&fx1203e=0', seed({ level: 20, coins: 300 }));
    const cl = await p.evaluate(() => ({ c: document.documentElement.className, on: (window.__blast.fx1203e || {}).on, gem: !!window.GEM_ART, plate: !!document.getElementById('fx3eHome') }));
    const L = []; L.push(...(await allImgs(p))); const offRects = await rects(p);
    const hero = await cs(p, '#u2Hero'); await p.screenshot({ path: path.join(SHOTS, 'home-off.png') });
    await tap(p, '#uicMapB', 2200); L.push(...(await allImgs(p))); await tap(p, '#cmBack', 1500);
    await tap(p, '#gearBtn', 1200); L.push(...(await allImgs(p))); await tap(p, '#setClose', 1000);
    await close(p);
    const q = await open('&fx1203e=0', seed({ level: 1, coins: 100 }));
    await tap(q, '#play', 1500); if (await sheetUp(q)) await tap(q, '#bpPlay'); await plan(q); await q.waitForTimeout(1200); L.push(...(await allImgs(q)));
    await q.screenshot({ path: path.join(SHOTS, 'l2-off.png') }); await close(q);
    const leak = L.filter(anyNew).length;
    item('B1', '?fx1203e=0: classes "' + cl.c.replace(/\s+/g, ' ').trim().slice(0, 60) + '", fx on ' + cl.on + ', gem-art ' + cl.gem + ', Home layers ' + cl.plate + ', hero ' + (hero && hero.disp) + ', new images on 4 screens: ' + leak,
      !/\b(fx3e|gem)\b/.test(cl.c) && !cl.on && !cl.gem && !cl.plate && hero && hero.disp !== 'none' && !leak);
    const diff = onRects.map((r, i) => { const o = offRects[i]; return !r || !o ? r ? r[0] : '?' : Math.max(...[1, 2, 3, 4].map(k => Math.abs(r[k] - o[k]))) > 0.5 ? r[0] + ' ' + r.slice(1) + ' vs ' + o.slice(1) : null; }).filter(Boolean);
    item('B2', 'Home tap targets on = off (' + RECTS.join(' ') + ')', !diff.length, diff.join(' ;; '));
  }
  await browser.close();
  MAG.forEach((m, i) => item('M' + (i + 1), 'no magenta on ' + m.name + ' (' + m.n + ' px)', m.n === 0));
  errs.forEach(e => console.log('ERROR ' + e));
  const f = R.filter(r => !r.ok).length;
  console.log('\ncheck-fix1203e: ' + (R.length - f) + ' pass, ' + f + ' fail' + (errs.length ? ', ' + errs.length + ' page errors' : '') + '  (shots: ' + SHOTS + ')');
  process.exit(f || errs.length ? 1 : 0);
})().catch(e => { console.error(e); try { browser && browser.close(); } catch (x) {} process.exit(1); });
