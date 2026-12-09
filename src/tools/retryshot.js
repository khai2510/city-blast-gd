#!/usr/bin/env node
/* ws-feel: the camera on the FIRST play vs the SECOND play (fail -> Try Again) per level (tester 05/12 U-1).
 *   NODE_PATH=$(npm root -g) BLAST_LIBS=<dir> node src/tools/retryshot.js <game.html> <out dir> [lvs csv] [query]
 * Per level: Play, opening settled -> shot + measure, 1 TNT on a low member, BLAST, result, Try Again, settled -> shot + measure.
 * measure = frame.measure(true) (the lot box on screen, fill, inPlay) + the camera distance / look-at + frame.state (refit / hero / ch). */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const [FILEa, OUTa, LVa, Q] = process.argv.slice(2);
const FILE = path.resolve(FILEa), OUT = path.resolve(OUTa); fs.mkdirSync(OUT, { recursive: true });
const LVS = (LVa || '2,3,4,5,6,7').split(',').map(Number);
const LIB = process.env.BLAST_LIBS;
const THREE = fs.existsSync(path.join(LIB, 'three.min.js')) ? path.join(LIB, 'three.min.js') : path.join(LIB, 'three-r128.min.js');
const RAPIER = fs.existsSync(path.join(LIB, 'rapier3d-compat-0.19.3/rapier.mjs')) ? path.join(LIB, 'rapier3d-compat-0.19.3/rapier.mjs') : path.join(LIB, 'rapier3d-compat-0.19.3.mjs');
const K = 'blastRush.save.v2';
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const tut = {}; ALL.forEach(k => { tut[k] = { c: 1, f: 1 }; });
const seed = (lv) => `(()=>{try{if(!sessionStorage.getItem('rsSeed')){sessionStorage.setItem('rsSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify({ cv: 6, level: lv, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: tut, zh: 1, bseen: { wreck: 2, net: 2, sky: 2 }, bst: {} }))});}}catch(e){}})()`;
const rect = (p, s) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left + r.width / 2, y: r.top + r.height / 2 } : null; }, s);
const tapEl = async (p, s) => { const b = await rect(p, s); if (!b) return false; await p.touchscreen.tap(b.x, b.y); return true; };
const toPlan = async (p) => { for (let k = 0; k < 120; k++) { const s = await p.evaluate(() => window.__blast.state()); if (s.screen === 'game' && s.phase === 'plan') break; if (await rect(p, '#bpPlay')) await tapEl(p, '#bpPlay'); await p.waitForTimeout(250); }
  await p.waitForFunction(() => { const s = window.__blast.frame.state(); return !s || s.settled; }, null, { timeout: 20000, polling: 200 }).catch(() => {}); await p.waitForTimeout(3500); };
const meas = (p) => p.evaluate(() => { const B = window.__blast, F = B.frame, lot = F.measure(true), m = F.measure(false), S = F.state(), c = B.m14 && B.m14.cam ? B.m14.cam() : null;
  return { lot: { box: lot.box, fillW: lot.fillW, fillH: lot.fillH, inPlay: lot.inPlay }, hero: { box: m.box, fillW: m.fillW, fillH: m.fillH }, yaw: m.yawDeg, D: m.D, dist: c && +c.dist.toFixed(1), zoomK: c && +c.zoomK.toFixed(3),
    S: S && { refit: S.refit, hero: S.hero, ch: S.ch, piv: S.piv, D: S.D, zOpen: S.zOpen, turn: S.turn, settled: S.settled }, open: B.fx1202a && B.fx1202a.last ? B.fx1202a.last().open : null, pct: B.state().pct }; });
const lowPick = (p) => p.evaluate(() => { const B = window.__blast; const c = B.members().filter(m => !m.keep && !m.prop && m.onScreen && m.pickable && m.sx > 16 && m.sx < 377 && m.sy > 130 && m.sy < 740);
  if (!c.length) return null; const y0 = Math.min(...c.map(m => m.y)); const g = c.filter(m => m.y < y0 + 2.5).sort((a, b) => Math.abs(a.sx - 196) - Math.abs(b.sx - 196))[0]; return { x: Math.round(g.sx), y: Math.round(g.sy) }; });
(async () => {
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] }), res = {};
  for (const lv of LVS) {
    const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
    const p = await ctx.newPage(), errs = []; p.on('pageerror', e => errs.push(e.message.slice(0, 160)));
    await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
    await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
    await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
    await p.addInitScript(seed(lv - 1));
    try {
      await p.goto('file://' + FILE + '?x=1&sa=59,0,34,0' + (Q || ''));
      await p.waitForFunction(() => window.__blast && window.__blast.state, null, { timeout: 120000 }); await p.waitForTimeout(1500);
      await tapEl(p, '#play'); await toPlan(p);
      const a = await meas(p); await p.screenshot({ path: path.join(OUT, 'L' + lv + '-1st.jpg'), type: 'jpeg', quality: 70 });
      const WAVE = process.env.WAVE === '1' || !!process.env.WAVES;
      if (!WAVE) await p.evaluate(() => window.__blast.test.setStock({ tnt: 1 }));
      for (let k = 0; k < 6 && await p.evaluate(() => window.__blast.state().placed === 0); k++) { const m = await lowPick(p); if (m) await p.touchscreen.tap(m.x, m.y); await p.waitForTimeout(700); }
      let label = 'wave2';
      if (process.env.WAVES) { const NW = +process.env.WAVES, W = [];
        const stand = () => p.evaluate(() => { const B = window.__blast, M = B.members().filter(m => !m.keep && !m.prop && m.standing !== false), top = 111, bot = 660;
          const on = M.filter(m => m.sx >= 0 && m.sx <= 393 && m.sy >= top && m.sy <= bot); const out = M.filter(m => !(m.sx >= 0 && m.sx <= 393 && m.sy >= top && m.sy <= bot));
          return { n: M.length, out: out.length, outL: out.filter(m => m.sx < 0).length, outR: out.filter(m => m.sx > 393).length, outB: out.filter(m => m.sy > bot).length, D: B.frame.measure(false).D, ph: B.state().phase, tnt: (B.state().stock || {}).tnt }; });
        for (let w = 1; w <= NW; w++) {
          const hosts = () => p.evaluate(() => window.__blast.chargeHosts().length), h0 = await hosts();
          for (let k = 0; k < 6 && (await hosts()) === h0 && w > 1; k++) { const m = await lowPick(p); if (m) await p.touchscreen.tap(m.x, m.y); await p.waitForTimeout(700); }
          if (w > 1 && (await hosts()) === h0) { console.log('  L' + lv + ' no TNT placed', JSON.stringify(await lowPick(p)), JSON.stringify(await p.evaluate(() => { const s = window.__blast.state(); return { ph: s.phase, sc: s.screen, placed: s.placed, stock: s.stock }; }))); break; }
          await tapEl(p, '#blast'); await p.waitForFunction(() => window.__blast.state().phase !== 'plan', null, { timeout: 60000 });
          await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase === 'plan'; }, null, { timeout: 300000, polling: 200 });
          if (await p.evaluate(() => window.__blast.state().screen !== 'game' || window.__blast.state().phase === 'done')) { console.log('  L' + lv + ' level ended after placement ' + w, JSON.stringify(await p.evaluate(() => { const s = window.__blast.state(), P = window.__blast.polish; return { ph: s.phase, sc: s.screen, pct: +(s.pct * 100).toFixed(1), tnt: (s.stock || {}).tnt, wave: s.wave, fx27: P && P.fx27 ? P.fx27() : null, log: (window.__blast.log ? window.__blast.log().slice(-6) : null) }; }))); break; }
          await toPlan(p); const st = await stand(); W.push(st); await p.screenshot({ path: path.join(OUT, 'L' + lv + '-w' + (w + 1) + '.jpg'), type: 'jpeg', quality: 65 });
          console.log('  L' + lv + ' placement ' + (w + 1), JSON.stringify(st)); }
        res['L' + lv] = { first: a, waves: W }; await ctx.close(); continue; }
      if (WAVE) { await tapEl(p, '#blast'); await p.waitForFunction(() => window.__blast.state().phase === 'boom', null, { timeout: 60000, polling: 16 }); await p.waitForTimeout(350); await p.screenshot({ path: path.join(OUT, 'L' + lv + '-boom.jpg'), type: 'jpeg', quality: 70 }); await p.waitForTimeout(900); await p.screenshot({ path: path.join(OUT, 'L' + lv + '-boom2.jpg'), type: 'jpeg', quality: 70 });
        await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase === 'plan' || s.phase === 'done'; }, null, { timeout: 300000, polling: 200 });
        await toPlan(p); }
      else {
      await tapEl(p, '#blast'); await p.waitForFunction(() => window.__blast.state().screen === 'result', null, { timeout: 300000, polling: 300 }); await p.waitForTimeout(1500);
      label = await p.evaluate(() => (document.getElementById('rNext') || {}).textContent);
      await p.screenshot({ path: path.join(OUT, 'L' + lv + '-result.jpg'), type: 'jpeg', quality: 60 });
      await tapEl(p, '#rNext'); await toPlan(p); }
      const b = await meas(p); b.fx8 = await p.evaluate(() => window.__blast.fx1208 ? JSON.stringify(window.__blast.fx1208) : null); await p.screenshot({ path: path.join(OUT, 'L' + lv + '-2nd.jpg'), type: 'jpeg', quality: 70 });
      res['L' + lv] = { first: a, second: b, label, errs };
      console.log('L' + lv, label, '1st', JSON.stringify({ lot: a.lot, D: a.D, yaw: a.yaw, S: a.S }), '\n    2nd', JSON.stringify({ lot: b.lot, D: b.D, yaw: b.yaw, S: b.S, open: b.open, fx8: b.fx8 }));
    } catch (e) { console.log('L' + lv, 'ERR', e.message.slice(0, 200)); }
    await ctx.close();
  }
  await browser.close(); fs.writeFileSync(path.join(OUT, 'retry.json'), JSON.stringify(res, null, 1));
})();
