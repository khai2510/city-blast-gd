#!/usr/bin/env node
/* City Blast! checks for FIX-1203d (D-blast-SUBMIT 03/12 "hide the Shop tab in 1.0"; ?fx1203d=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1203d.js <game.html> [shots dir]
 * One headless Chrome, 393 x 852 touch (?sa=59,0,34,0), real taps on the game's own buttons. Prints PASS / FAIL, exits 1 on a FAIL
 * or a page error.
 *   O1   the fx1203d code in the file makes no network call (no URL / fetch / XHR / import in it)
 *   O2   every request the default build makes at runtime is to a host the build already used (three / rapier CDN, fonts)
 *   S*   default build, every screen (Home, City map whole scroll, Settings, Upgrades, level start = Boss "Pick Your Boosters",
 *        planning HUD, "Get more" sheet, Pause, the win moment (no card on a plain win: "+N" then Home), a lose card): no visible element (text, aria-label, title, alt) holds
 *        "$", "coming soon", "soon", "No Ads", "Restore", or a Vietnamese letter
 *   N1   Home tab bar: no Shop, 2 tabs re-spaced over the full width (centres at 1/4 and 3/4); N2 the same on the map
 *   D1   the dev level picker is not visible by default (also with ?pick=1); D2 ?dev=1 shows it, its panel opens in English
 *   B1   ?fx1203d=0: the Shop tab is back and the picker shows (no ?dev); B2 ?shop=1: the Shop tab is back (3 tabs) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1203d-shots'));
const SA = '&sa=59,0,34,0', VW = 393, VH = 852;
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const HTML = fs.readFileSync(FILE, 'utf8');
const K = 'blastRush.save.v2', R = [], errs = [], reqs = [];
const SIG = (() => { const m = HTML.match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')&&window.name!=='fxSeed'){sessionStorage.setItem('fxSeed','1');window.name='fxSeed';${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 2, net: 2, sky: 2 }, bst: {}, pre: { t: { wreck: 1, net: 1, sky: 1 } } }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, ok: !!ok }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(5) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
const ALLOWED = /^(cdnjs\.cloudflare\.com|cdn\.jsdelivr\.net|fonts\.googleapis\.com|fonts\.gstatic\.com)$/;
let browser;
async function open(q, save, dev) {
  const ctx = await browser.newContext({ viewport: { width: VW, height: VH }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  p.on('request', r => { const u = r.url(); if (!/^(file|data|blob|about):/.test(u)) reqs.push(u); });
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.route(u => !/^(file|data|blob|about):/.test(String(u)) && !/cdnjs\.cloudflare\.com|rapier\.mjs|fonts\.(googleapis|gstatic)\.com/.test(String(u)), r => r.abort());
  if (save) await p.addInitScript(save);
  // the release default has no ?dev: the picker rule is tested as shipped; dev === undefined -> no dev param
  await p.goto('file://' + FILE + '?' + (dev == null ? '' : 'dev=' + dev) + SA + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  await p.waitForTimeout(800);
  return p;
}
const close = (p) => p.context().close();
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tap = async (p, sel, wait) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(wait == null ? 600 : wait); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const plan = (p) => p.waitForFunction(() => window.__blast.state().phase === 'plan' && window.__blast.state().screen === 'game', null, { timeout: 300000, polling: 200 });
const shot = (p, n) => p.screenshot({ path: path.join(SHOTS, n + '.jpg'), type: 'jpeg', quality: 72 });
const st = (p) => p.evaluate(() => { const s = window.__blast.state(); return { ph: s.phase, sc: s.screen, left: s.left, res: s.result ? { ok: s.result.ok } : null }; });
const members = (p) => p.evaluate(() => window.__blast.members().filter(m => m.pickable && !m.keep && !m.hitKeep && !m.prop && m.onScreen && m.standing && m.sx > 40 && m.sx < 353 && m.sy > 140 && m.sy < 690)
  .map(m => ({ f: m.floor, sx: Math.round(m.sx), sy: Math.round(m.sy) })));
// every visible element: its own text, aria-label, title, alt (checkVisibility: display / visibility / opacity of the whole chain)
const BAD = [['$', /\$/], ['coming soon', /coming soon/i], ['soon', /soon/i], ['No Ads', /no ads/i], ['Restore', /restore/i], ['Vietnamese', /[àáảãạâầấẩẫậăằắẳẵặèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵđĐ]/i]];
const texts = (p) => p.evaluate(() => { const out = [];
  document.querySelectorAll('body *').forEach(e => { if (/^(SCRIPT|STYLE|NOSCRIPT|TEMPLATE)$/.test(e.tagName)) return;
    const r = e.getBoundingClientRect(); if (r.width < 1 || r.height < 1) return;
    if (e.checkVisibility && !e.checkVisibility({ opacityProperty: true, visibilityProperty: true })) return;
    let t = ''; e.childNodes.forEach(n => { if (n.nodeType === 3) t += n.textContent; });
    const s = [t.trim(), e.getAttribute('aria-label'), e.getAttribute('title'), e.getAttribute('alt')].filter(Boolean).join(' | ');
    if (s) out.push((e.id ? '#' + e.id : e.tagName.toLowerCase() + (e.className && e.className.baseVal == null ? '.' + String(e.className).split(' ')[0] : '')) + ': ' + s.slice(0, 90)); });
  // the live toast as well (it is the "coming soon" answer of the old Shop tab)
  const t = document.getElementById('toast'); if (t && t.checkVisibility && t.checkVisibility({ opacityProperty: true }) && t.textContent.trim()) out.push('#toast: ' + t.textContent.trim());
  return out; });
const scan = async (p, name) => { const L = await texts(p), hit = [];
  L.forEach(l => { const v = l.slice(l.indexOf(': ') + 2); BAD.forEach(([k, re]) => { if (re.test(v)) hit.push(k + ' in ' + l); }); });
  return { name, n: L.length, hit }; };
const tabs = (p) => p.evaluate(() => { const n = document.getElementById('ulTabs'), nr = n.getBoundingClientRect();
  const v = [...n.querySelectorAll('.ulTab')].filter(e => e.checkVisibility({ opacityProperty: true, visibilityProperty: true }) && e.getBoundingClientRect().width > 0);
  return { nav: { x: nr.left, w: nr.width }, tabs: v.map(e => { const r = e.getBoundingClientRect(); return { id: e.id, t: e.textContent.trim(), cx: Math.round(r.left + r.width / 2 - nr.left), w: Math.round(r.width) }; }) }; });
const tabsOk = (z) => z.tabs.length === 2 && !z.tabs.some(t => t.id === 'toStore' || /shop/i.test(t.t)) && Math.abs(z.tabs[0].cx - z.nav.w / 4) <= 12 && Math.abs(z.tabs[1].cx - z.nav.w * 3 / 4) <= 12;
const pickerVis = (p) => p.evaluate(() => { const b = document.getElementById('lvBtn'), pn = document.getElementById('lvPanel');
  const v = (e) => !!(e && e.getBoundingClientRect().width > 0 && e.checkVisibility({ opacityProperty: true, visibilityProperty: true }));
  return { btn: v(b), panel: v(pn), h3: pn ? (pn.querySelector('h3') || {}).textContent : null, close: (document.getElementById('lvClose') || { getAttribute: () => null }).getAttribute('aria-label') }; });

(async () => {
  // ================= O1 the fx1203d code is offline
  const seg = [];
  { const a = HTML.indexOf('<!-- main/fx1203d.js -->'), b = HTML.indexOf('</script>', a); if (a >= 0 && b > a) seg.push(HTML.slice(a, b)); }
  { const a = HTML.indexOf('// ---- main/fx1203d.js'), b = HTML.indexOf('// ---- end main/fx1203d.js'); if (a >= 0 && b > a) seg.push(HTML.slice(a, b)); }
  const net = seg.join('\n').match(/https?:\/\/|fetch\s*\(|XMLHttpRequest|import\s*\(|sendBeacon|WebSocket|new Image|\.src\s*=/g);
  item('O1', 'the fx1203d code (head + main, ' + seg.join('').length + ' chars) has no URL / fetch / XHR / import', seg.length === 2 && !net, net ? net.join(',') : '');
  const hosts = [...new Set((HTML.match(/https?:\/\/[a-z0-9.-]+/gi) || []).map(u => u.replace(/^https?:\/\//i, '')))];

  browser = await chromium.launch();
  const res = [];
  // ================= Home, tabs, map, settings, upgrades (Level 21 save, 300 coins)
  {
    const p = await open('', seed({ level: 20, coins: 300 }));
    res.push(await scan(p, 'Home')); await shot(p, 'home');
    const z = await tabs(p); item('N1', 'Home tab bar: ' + z.tabs.map(t => t.t + '@' + t.cx).join(' · ') + ' of ' + Math.round(z.nav.w) + ' px, no Shop, re-spaced', tabsOk(z), JSON.stringify(z.tabs));
    const pk = await pickerVis(p); item('D1', 'dev level picker hidden by default (button ' + pk.btn + ', panel ' + pk.panel + ')', !pk.btn && !pk.panel);
    await tap(p, '#uicMapB', 2000);
    const zm = await tabs(p); item('N2', 'Map tab bar: ' + zm.tabs.map(t => t.t + '@' + t.cx).join(' · ') + ', no Shop, re-spaced', tabsOk(zm), JSON.stringify(zm.tabs));
    res.push(await scan(p, 'Map')); await shot(p, 'map');
    const fx = await p.evaluate(() => window.__blast.fx1203d);
    await p.evaluate(() => { document.getElementById('cmScroll').scrollTop = 0; }); await p.waitForTimeout(800);
    res.push(await scan(p, 'Map (top, last district)')); await shot(p, 'map-top');
    const brd = await p.evaluate(() => [...document.querySelectorAll('#cmWorld .cmBoard')].filter(b => b.checkVisibility()).map(b => b.textContent.trim()));
    item('M1', 'Map: the last board reads "CITY LIMITS" (no "MORE SOON"; ' + fx.soonMarked + ' relabelled, ' + brd.length + ' boards shown)', fx.on && fx.shopHidden && fx.soonMarked >= 1 && !fx.err && brd.includes('CITY LIMITS') && !brd.some(t => /soon/i.test(t)), JSON.stringify({ fx, brd }));
    await tap(p, '#cmBack', 1500);
    await tap(p, '#gearBtn', 1000); res.push(await scan(p, 'Settings')); await shot(p, 'settings'); await tap(p, '#setClose', 1000);
    await tap(p, '#toShop', 1500); res.push(await scan(p, 'Upgrades')); await shot(p, 'upgrades'); await tap(p, '#shopBack', 1500);
    await close(p);
  }
  // ================= level start (Boss card), planning HUD, Get more, pause
  {
    const p = await open('', seed({ level: 48, coins: 520 }));
    await tap(p, '#play', 2000);
    const up = await sheetUp(p); res.push(await scan(p, 'Level start (Boss "Pick Your Boosters")' + (up ? '' : ' [no card]'))); await shot(p, 'level-start');
    if (up) await tap(p, '#bpPlay', 1000);
    await plan(p); await p.waitForTimeout(1500);
    res.push(await scan(p, 'Planning HUD'));
    const plus = await p.evaluate(() => { const b = [...document.querySelectorAll('#bbar .bst, .bst')].find(e => e.getBoundingClientRect().width > 0 && e.querySelector('.plus')); return b ? (b.dataset.k || b.getAttribute('aria-label')) : null; });
    if (plus) { const b = await p.evaluate(() => { const e = [...document.querySelectorAll('#bbar .bst, .bst')].find(x => x.getBoundingClientRect().width > 0 && x.querySelector('.plus')); const r = e.getBoundingClientRect(); return { x: r.left + r.width / 2, y: r.top + r.height / 2 }; });
      await p.touchscreen.tap(b.x, b.y); await p.waitForTimeout(900); res.push(await scan(p, 'Get more sheet (' + plus + ')')); await shot(p, 'get-more');
      await p.evaluate(() => { const c = document.getElementById('bbClose'); if (c) c.click(); }); await p.waitForTimeout(800); }
    await tap(p, '#pauseBtn', 900); res.push(await scan(p, 'Pause')); await shot(p, 'pause'); await tap(p, '#pmResume', 900);
    await close(p);
  }
  // ================= a win and a lose on Level 2 (real taps; the lose spends every TNT on the top floor)
  for (const kind of ['win', 'lose']) {
    // a win has no card on these levels (uiclean: the "+N" coin flight over the scene, then Home after 2 s): ?uichome holds that moment for the read
    const p = await open(kind === 'win' ? '&uichome=8000' : '', seed({ level: 1, coins: 100 }));
    await tap(p, '#play', 1500); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); await p.waitForTimeout(1200);
    const resUp = () => p.evaluate(() => { const r = document.getElementById('result'); return !!(r && !r.classList.contains('hidden') && window.__blast.state().result); });
    if (kind === 'win') {
      for (let k = 0; k < 8; k++) { const s = await st(p); if (!s.left || s.ph !== 'plan') break; const ms = await members(p); if (!ms.length) break;
        const m = ms.sort((a, b) => a.f - b.f)[(k * 5) % ms.length]; await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(700); }
      if ((await st(p)).ph === 'plan') await tap(p, '#blast', 0);
    } else {
      // every wave: the TNT on the top floor only (one member at a time), BLAST; until the TNT runs out and the card shows
      const t0 = Date.now();
      while (!(await resUp()) && Date.now() - t0 < 280000) {
        const s = await st(p);
        if (s.ph === 'plan' && s.sc === 'game') {
          for (let k = 0; k < 3; k++) { const z = await st(p); if (!z.left || z.ph !== 'plan') break; const ms = await members(p); if (!ms.length) break;
            const m = ms.sort((a, b) => b.f - a.f)[0]; await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(600); }
          if ((await st(p)).ph === 'plan') await tap(p, '#blast', 300).catch(() => {});
        }
        await p.waitForTimeout(1000);
      }
    }
    await p.waitForFunction(() => { const r = document.getElementById('result'); return r && !r.classList.contains('hidden') && window.__blast.state().result; }, null, { timeout: 240000, polling: 250 });
    // the card comes in after the coin flight (and a win can head Home by itself later): poll ~12 s, keep every hit, the fullest read
    const s = await st(p), nm = (kind === 'win' ? 'Win moment' : 'Lose card') + ' (result ' + (s.res && s.res.ok ? 'win' : 'fail') + ')', cr = { name: nm, n: 0, hit: [] };
    let shotDone = false;
    for (let k = 0; k < 24; k++) { await p.waitForTimeout(500);
      const up = await p.evaluate((win) => { if (win) return window.__blast.state().screen === 'result'; const e = document.querySelector('#result .card'); return !!(e && e.checkVisibility({ opacityProperty: true, visibilityProperty: true }) && e.getBoundingClientRect().height > 0 && getComputedStyle(e).opacity > 0.9); }, kind === 'win');
      const z = await scan(p, nm); z.hit.forEach(h => { if (!cr.hit.includes(h)) cr.hit.push(h); });
      if (up) { cr.n = Math.max(cr.n, z.n); if (!shotDone && k >= 3) { await shot(p, kind + '-card'); shotDone = true; } } }
    if (!shotDone) await shot(p, kind + '-card');
    cr.min = kind === 'win' ? 1 : 4; res.push(cr);
    if (kind === 'win') item('W0', 'setup: Level 2 won with real taps', s.res && s.res.ok); else if (s.res && s.res.ok) console.log('INFO L0   the lose setup won (scan still counted)');
    await close(p);
  }
  res.forEach((r, i) => item('S' + (i + 1), r.name + ': ' + r.n + ' visible labels, none with $ / coming soon / soon / No Ads / Restore / Vietnamese', r.n >= (r.min || 4) && !r.hit.length, r.hit.slice(0, 4).join(' ;; ')));
  // ================= the picker: ?pick=1 still hidden; ?dev=1 shows it in English
  {
    const p = await open('&pick=1', seed({ level: 3 }), null); await p.waitForTimeout(800);
    const a = await pickerVis(p), sc = await scan(p, 'pick=1'); await close(p);
    item('D1b', '?pick=1 (default build): picker button ' + a.btn + ', panel ' + a.panel + '; no Vietnamese visible', !a.btn && !a.panel && !sc.hit.length, sc.hit.join(' ;; '));
    const q = await open('', seed({ level: 3 }), 1); const b = await pickerVis(q);
    if (b.btn) { await tap(q, '#lvBtn', 800); }
    const c = await pickerVis(q), sq = await scan(q, 'dev=1'); await shot(q, 'dev1-picker'); await close(q);
    const vi = sq.hit.filter(h => /^Vietnamese/.test(h));
    item('D2', '?dev=1: picker button shown (' + b.btn + '), panel opens (' + c.panel + ') reading "' + c.h3 + '" / close "' + c.close + '", no Vietnamese', b.btn && c.panel && c.h3 === 'Pick a level to test' && c.close === 'Close' && !vi.length, vi.join(' ;; '));
  }
  // ================= off switches
  {
    const p = await open('&fx1203d=0', seed({ level: 20, coins: 300 }), null);
    const z = await tabs(p), pk = await pickerVis(p); await shot(p, 'home-off'); await close(p);
    item('B1', '?fx1203d=0: Shop tab back (' + z.tabs.map(t => t.t).join(' · ') + '), picker shown (' + pk.btn + ')', z.tabs.some(t => t.id === 'toStore') && z.tabs.length === 3 && pk.btn);
    const q = await open('&shop=1', seed({ level: 20, coins: 300 }));
    const z2 = await tabs(q), fx = await q.evaluate(() => window.__blast.fx1203d); await close(q);
    item('B2', '?shop=1: Shop tab back (' + z2.tabs.map(t => t.t).join(' · ') + ')', z2.tabs.some(t => t.id === 'toStore') && z2.tabs.length === 3 && fx.on && !fx.shopHidden);
  }
  const bad = [...new Set(reqs.map(u => { try { return new URL(u).host; } catch (e) { return u; } }))].filter(h => !ALLOWED.test(h));
  item('O2', 'runtime requests only to known hosts (' + [...new Set(reqs.map(u => { try { return new URL(u).host; } catch (e) { return u; } }))].join(', ') + '); hosts in the file: ' + hosts.length, !bad.length, bad.join(', '));
  await browser.close();
  errs.forEach(e => console.log('ERROR ' + e));
  const f = R.filter(r => !r.ok).length;
  console.log('\ncheck-fix1203d: ' + (R.length - f) + ' pass, ' + f + ' fail' + (errs.length ? ', ' + errs.length + ' page errors' : '') + '  (shots: ' + SHOTS + ')');
  process.exit(f || errs.length ? 1 : 0);
})().catch(e => { console.error(e); try { browser && browser.close(); } catch (x) {} process.exit(1); });
