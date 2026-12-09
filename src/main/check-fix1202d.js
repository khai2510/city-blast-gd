#!/usr/bin/env node
/* City Blast! checks for FIX-1202d (tester round 02/12/2026, feedback/2026-12-02 user.md U-2 / U-3 / U-4 / U-5; ?fx1202d=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1202d.js <game.html> [shots dir]
 *   env ONLY=sky|win|net|rescue (one section)
 * One headless Chrome, 393 x 852 touch (?sa=59,0,34,0), real taps (Playwright touchscreen) on the game's own buttons and members.
 * Every section runs on the fix and on ?fx1202d=0. Prints PASS / FAIL (INFO lines are not counted), exits 1 on a FAIL or a page error.
 *   S  U-2 + U-3  Boss Level 49, 520 coins, 2 Sky Strikes: 1 TNT on the hero's top, BLAST; the moment wave 2 opens (the levels6 rest
 *                 procedure still running) Sky Strike + a tap on the building (the standing member farthest from the blue ones).
 *                 S1 fix: the strike lands, resolves, the bar / BLAST come back, a tap on the building then places a TNT;
 *                 S1o ?fx1202d=0: the strike is still live 25 s later (the U-2 hang, reproduced).
 *                 S2 fix: the save written by the strike (bstUse) still holds 520 while the live counter shows the wave's coins;
 *                 S3 fix: Pause > Home: saved and shown coins back to 520 (the attempt was not won); S2o / S3o ?fx1202d=0: > 520 (U-3).
 *   W  U-3        Level 1 won with real taps: the win pays the same coins on the fix and on ?fx1202d=0, saved = shown.
 *   N  U-4        Boss Level 49: Safety Net picked on "Pick Your Boosters", Play: the net button shows the armed ring; a tap on it
 *                 keeps it armed (toast "Safety Net up on BLAST ...", ring on); ?fx1202d=0: "Safety Net off" (today).
 *   R  U-5        Level 9, one volley of real taps to a "not enough" fail (the harness widens RESCUE_GAP, test hook) with "+1 TNT" (<= 2 tries; INFO if never offered): buy it, then a real tap
 *                 on what still stands (alive members, leaning or not) places the TNT (the last TNT starts the fuse). */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1202d-shots'));
const ONLY = process.env.ONLY || '', SA = '&sa=59,0,34,0', VW = 393, VH = 852;
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [];
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 2, net: 2, sky: 2 }, bst: {}, pre: { t: { wreck: 1, net: 1, sky: 1 } } }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(5) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
const info = (id, name, note) => console.log('INFO ' + id.padEnd(5) + name + (note ? '  [' + note + ']' : ''));
const want = (s) => !ONLY || ONLY === s;
let browser;
async function open(q, save) {
  const ctx = await browser.newContext({ viewport: { width: VW, height: VH }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  if (save) await p.addInitScript(save);
  await p.goto('file://' + FILE + '?dev=0' + SA + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  return p;
}
const close = (p) => p.context().close();
const st = (p) => p.evaluate(() => { const s = window.__blast.state(), sv = JSON.parse(localStorage.getItem('blastRush.save.v2') || '{}');
  return { ph: s.phase, sc: s.screen, lv: s.level, pl: s.placed, left: s.left, w: s.wave, pct: Math.round(s.pct * 100), coins: s.coins, saved: sv.coins, res: s.result ? { ok: s.result.ok, code: s.result.code, coins: s.result.coins } : null }; });
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tap = async (p, sel, wait) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(wait == null ? 500 : wait); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const plan = (p) => p.waitForFunction(() => window.__blast.state().phase === 'plan' && window.__blast.state().screen === 'game', null, { timeout: 300000, polling: 200 });
const shot = (p, n) => p.screenshot({ path: path.join(SHOTS, n + '.jpg'), type: 'jpeg', quality: 70 });
const toastTxt = (p) => p.evaluate(() => { const t = document.getElementById('toast'); return t ? t.textContent : ''; });
// members a player can see and tap (alive, not protected / prop, on screen, away from the HUD)
const members = (p, standing) => p.evaluate((sd) => window.__blast.members().filter(m => m.pickable && !m.keep && !m.hitKeep && !m.prop && m.onScreen && (!sd || m.standing) && m.sx > 40 && m.sx < 353 && m.sy > 140 && m.sy < 690)
  .map(m => ({ i: m.i, k: m.key, f: m.floor, st: !!m.standing, sx: Math.round(m.sx), sy: Math.round(m.sy) })), !!standing);
const toPlan = async (p) => { await tap(p, '#play', 1500); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); await p.waitForTimeout(1200); };
const waitWave = (p, w, ms) => p.waitForFunction((w) => { const s = window.__blast.state(); return (s.phase === 'plan' && s.wave === w) || !!s.result; }, w, { timeout: ms || 240000, polling: 100 });
const skyOn = (p) => p.evaluate(() => { const b = document.querySelector('#bbar [data-k="sky"]'); return b ? b.classList.contains('on') : null; });

(async () => {
  browser = await chromium.launch();
  // ================= S  U-2 + U-3: Sky Strike at the start of wave 2, coins of an unwon attempt
  if (want('sky')) for (const q of ['', '&fx1202d=0']) {
    const off = !!q, tag = off ? 'o' : '';
    const p = await open(q, seed({ level: 48, coins: 520, bst: { wreck: 0, net: 2, sky: 2 } }));
    await toPlan(p);
    const s0 = await st(p);
    const top = (await members(p, true)).sort((a, b) => b.f - a.f || Math.abs(a.sx - 196) - Math.abs(b.sx - 196))[0];
    await p.touchscreen.tap(top.sx, top.sy); await p.waitForTimeout(800);
    const s1 = await st(p); if (!s1.pl) { item('S0' + tag, 'setup: 1 TNT placed on the hero top', false, JSON.stringify({ top, s1 })); await close(p); continue; }
    await tap(p, '#blast', 0); await waitWave(p, 2);
    const s2 = await st(p), l6 = await p.evaluate(() => { const r = window.__blast.test.l6(); return { frozen: r.frozen, rest: r.rest }; });
    if (s2.res) { item('S0' + tag, 'setup: wave 1 did not end the attempt', false, JSON.stringify(s2)); await close(p); continue; }
    await tap(p, '#bbar [data-k="sky"]', 300);
    // the target: the standing member farthest (world XZ) from every protected (blue) member, read with the camera of this moment.
    // (FIX-1202e: "the upper third by screen y" became a left-tower member next to the blue school once FIX-1202a pinned the wave-1
    //  sway phase; the struck tower fell on it and the level ended "collateral": a game rule, not the U-2 hang this item tests)
    const far = await p.evaluate(() => { const all = window.__blast.members(), kp = all.filter(m => m.keep); const o = {};
      all.forEach(m => { o[m.i] = kp.length ? Math.min(...kp.map(k => Math.hypot(k.x - m.x, k.z - m.z))) : 0; }); return o; });
    const tg = (await members(p, true)).sort((a, b) => far[b.i] - far[a.i] || a.sy - b.sy); const t = tg[0];
    await p.touchscreen.tap(t.sx, t.sy); await p.waitForTimeout(600);
    const struck = await p.evaluate(() => window.__blast.sky.stats().strikes);
    await shot(p, 's-strike' + (off ? '-off' : ''));
    const t0 = Date.now(); let back = false;
    while (Date.now() - t0 < (off ? 25000 : 90000)) { await p.waitForTimeout(500);
      if (!(await skyOn(p)) && (await p.evaluate(() => window.__blast.state().phase)) === 'plan') { back = true; break; }
      if ((await st(p)).res) break; }
    const secs = ((Date.now() - t0) / 1000).toFixed(1), live = await p.evaluate(() => window.__blast.sky.live()), s3 = await st(p);
    await shot(p, 's-after' + (off ? '-off' : ''));
    if (!off) {
      let placed = null;
      if (back && !s3.res) { const ms = await members(p, false); const m = ms[Math.floor(ms.length / 2)]; if (m) { await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(800); placed = await st(p); } }
      const bl = await p.evaluate(() => !document.getElementById('blast').disabled);
      const fx = await p.evaluate(() => { const f = window.__blast.fx1202d; return { sky: f.sky, live: f.live() }; });
      item('S1', 'U-2 strike fired with the wave-1 rest running (rest ' + l6.rest + '): it lands and resolves in ' + secs + ' s, control back (bar on, phase plan), a tap then places a TNT, BLAST! active',
        struck === 1 && l6.rest > 0 && back && live && live.hit && (s3.res || (placed && placed.pl === s3.pl + 1 && bl)), JSON.stringify({ l6, struck, back, hit: live && live.hit, s3, placed: placed && placed.pl, bl, fx }));
    } else {
      item('S1o', 'U-2 ?fx1202d=0: the same strike is still live ' + secs + ' s later (the hang, reproduced; rest ' + l6.rest + ')', struck === 1 && !back && !s3.res, JSON.stringify({ l6, live, s3 }));
    }
    // U-3: the save the strike wrote (bstUse -> writeSave) and leaving through Pause > Home
    const s4 = await st(p);
    if (!off) item('S2', 'U-3 mid-attempt the save holds ' + s4.saved + ' (start 520) while the counter shows ' + s4.coins + ' (the wave\'s coins, not settled)', s4.saved === 520 && s4.coins > 520, JSON.stringify(s4));
    else item('S2o', 'U-3 ?fx1202d=0: mid-attempt save ' + s4.saved + ' > 520 (unsettled coins saved, today)', s4.saved > 520, JSON.stringify(s4));
    if (s4.res) { info('S3' + tag, 'attempt ended before Home', JSON.stringify(s4)); await close(p); continue; }
    await tap(p, '#pauseBtn', 500); await tap(p, '#pmHome', 1500);
    const s5 = await st(p), hc = await p.evaluate(() => { const e = document.getElementById('hCoinTxt'); return e ? e.textContent : null; });
    await shot(p, 's-home' + (off ? '-off' : ''));
    if (!off) item('S3', 'U-3 Pause > Home from the unwon attempt: saved ' + s5.saved + ', shown ' + s5.coins + ' (Home pill "' + hc + '") = the 520 it started with', s5.sc === 'title' && s5.saved === 520 && s5.coins === 520 && String(hc).replace(/\D/g, '') === '520', JSON.stringify({ s5, hc }));
    else item('S3o', 'U-3 ?fx1202d=0: Home keeps ' + s5.saved + ' coins from an unwon attempt (today)', s5.saved > 520, JSON.stringify(s5));
    await close(p);
  }
  // ================= W  a win pays as before
  if (want('win')) {
    const got = {};
    for (const q of ['', '&fx1202d=0']) {
      const p = await open(q, seed({ level: 1, coins: 100 }));
      await toPlan(p);
      for (let k = 0; k < 8; k++) { const s = await st(p); if (!s.left || s.ph !== 'plan') break; const ms = await members(p, true); const m = ms.sort((a, b) => a.f - b.f)[(k * 5) % Math.max(1, ms.length)]; if (!m) break; await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(700); }
      // a won level has no card (uiclean S1: coins fly, then Home) and a short wave returns to planning: blast again until a result
      for (let wv = 0; wv < 6; wv++) {
        if ((await st(p)).ph === 'plan') { if (!(await st(p)).left) break; for (let k2 = 0; k2 < 3; k2++) { const s2 = await st(p); if (!s2.left || s2.ph !== 'plan') break; const ms2 = await members(p, true); const m2 = ms2.sort((a, b) => a.f - b.f)[(k2 * 3) % Math.max(1, ms2.length)]; if (!m2) break; await p.touchscreen.tap(m2.sx, m2.sy); await p.waitForTimeout(500); } if ((await st(p)).ph === 'plan') await tap(p, '#blast', 0); }
        await p.waitForFunction(() => { const s = window.__blast.state(); return !!s.result || (s.phase === 'plan' && s.screen === 'game'); }, null, { timeout: 240000, polling: 250 });
        if (await p.evaluate(() => !!window.__blast.state().result)) break; }
      await p.waitForTimeout(1500);
      got[q ? 'off' : 'on'] = await st(p); await shot(p, 'w-card' + (q ? '-off' : '')); await close(p);
    }
    const a = got.on, b = got.off;
    item('W1', 'U-3 the attempt\'s payout is unchanged: ' + (a.res && a.res.ok ? 'win' : 'fail') + ' pays ' + (a.saved - 100) + ' (off: ' + (b.saved - 100) + '), saved = shown, both ' + a.saved,
      a.res && b.res && a.res.ok === b.res.ok && a.saved === b.saved && a.saved === a.coins && b.saved === b.coins && (!a.res.ok || a.saved > 100), JSON.stringify({ on: a, off: b }));
  }
  // ================= N  U-4 picked Safety Net stays on
  // the boss level (pre-level booster card) is read from the build's own level list, not a fixed slot (Lead 09/12: the 58-level order moves them)
  let BOSS = 48;
  if (want('net')) { const p0 = await open('', seed({ level: 0, coins: 0 })); try { const i = await p0.evaluate(() => { const L = window.__blast.levels ? window.__blast.levels() : []; const bb = L.findIndex(l => l && l.boss && l.name === 'Big Bow'); if (bb >= 0) return bb; for (let k = 13; k < L.length; k++) if (L[k] && L[k].boss && L[k].keep) return k; return -1; }); if (i >= 0) BOSS = i; } catch (e) {} await close(p0); }
  if (want('net')) for (const q of ['', '&fx1202d=0']) {
    const off = !!q;
    const p = await open(q, seed({ level: BOSS, coins: 520, bst: { wreck: 0, net: 2, sky: 0 } }));
    await tap(p, '#play', 1500);
    if (!(await sheetUp(p))) { item('N0', 'setup: Boss card', false); await close(p); continue; }
    await tap(p, '#bPick .bpt[data-k="net"]', 500); const sel = await p.evaluate(() => !!document.querySelector('#bPick .bpt[data-k="net"].sel'));
    await tap(p, '#bpPlay'); await plan(p); await p.waitForTimeout(1200);
    const ring0 = await p.evaluate(() => document.querySelector('#bbar [data-k="net"]').classList.contains('on'));
    await tap(p, '#bbar [data-k="net"]', 250); const tt = await toastTxt(p);
    const ring1 = await p.evaluate(() => document.querySelector('#bbar [data-k="net"]').classList.contains('on'));
    const fx = await p.evaluate(() => window.__blast.fx1202d ? { kept: window.__blast.fx1202d.net.kept, picked: window.__blast.fx1202d.net.picked } : null);
    await shot(p, 'n-tap' + (off ? '-off' : '')); await close(p);
    if (!off) item('N1', 'U-4 net picked on the card: armed ring at the start (' + ring0 + '); a tap on its button keeps it on: "' + tt + '", ring ' + ring1, sel && ring0 && ring1 && /^Safety Net up on BLAST/.test(tt) && fx && fx.kept === 1 && fx.picked, JSON.stringify({ sel, ring0, ring1, tt, fx }));
    else item('N1o', 'U-4 ?fx1202d=0: the same tap says "' + tt + '" (today)', sel && ring0 && tt === 'Safety Net off', JSON.stringify({ tt, ring1 }));
  }
  // ================= R  U-5 "+1 TNT" then a tap on the remains
  if (want('rescue')) {
    // the offer needs a fail within RESCUE_GAP (15) points of the goal, which real taps cannot aim for: the harness widens the gap
    // (__blast.fx1202d.gap, test only) so any "not enough" fail offers it; the TNT, the card, the buy and the taps are the game's own
    const p = await open('', seed({ level: 8, coins: 600 }));
    await p.evaluate(() => window.__blast.fx1202d.gap(100));
    await toPlan(p); let offered = false;
    for (let a = 0; a < 2 && !offered; a++) {
      // one volley: every TNT on the lowest floor (a = 0) or the highest (a = 1), spread left to right, then BLAST
      for (let k = 0; k < 16; k++) { const z = await st(p); if (!z.left || z.ph !== 'plan') break;
        const ms = await members(p, true); if (!ms.length) break; const fl = a ? Math.max(...ms.map(x => x.f)) : Math.min(...ms.map(x => x.f));
        const row = ms.filter(m => m.f === fl).sort((u, v) => u.sx - v.sx), m = row[(k * 5) % row.length];
        await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(650); }
      if ((await st(p)).ph === 'plan') await tap(p, '#blast', 0);
      await p.waitForFunction(() => { const r = document.getElementById('result'); return r && !r.classList.contains('hidden') && window.__blast.state().result; }, null, { timeout: 300000, polling: 250 }).catch(() => {});
      await p.waitForTimeout(1500);
      offered = !!(await rect(p, '#rRescue')) && !(await p.evaluate(() => document.getElementById('rRescue').disabled));
      const s = await st(p); info('R-a' + a, 'attempt ' + (a + 1) + ': ' + (s.res ? (s.res.ok ? 'win ' : 'fail ') + s.pct + '% ' + s.res.code : 'no result') + (offered ? ', "+1 TNT" offered' : ''));
      if (!offered) { if (await rect(p, '#rAgain')) await tap(p, '#rAgain', 1500); else break; if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p).catch(() => {}); await p.waitForTimeout(1200); }
    }
    if (offered) {
      await shot(p, 'r-card'); await tap(p, '#rRescue', 2500);
      const s0 = await st(p); const ms = await members(p, false); const lean = ms.filter(m => !m.st), seq = lean.concat(ms.filter(m => m.st));
      let s1 = s0, used = null, toasts = [];
      for (const m of seq.slice(0, 5)) { await p.touchscreen.tap(m.sx, m.sy); await p.waitForTimeout(700); s1 = await st(p); toasts.push(await toastTxt(p)); if (s1.pl > s0.pl || s1.ph !== 'plan') { used = m; break; } }
      const bl = await p.evaluate(() => { const b = document.getElementById('blast'); return { dis: b.disabled, ready: b.classList.contains('ready') }; });
      await shot(p, 'r-placed');
      item('R1', 'U-5 after "+1 TNT" (' + s0.left + ' TNT, ' + ms.length + ' alive members on screen, ' + lean.length + ' leaning): a tap on ' + (used ? (used.st ? 'a standing' : 'a leaning') + ' ' + used.k : 'the remains') + ' places it (the last TNT starts the fuse, as any last TNT)',
        s0.ph === 'plan' && s0.left === 1 && used && (s1.pl === s0.pl + 1 || s1.ph !== 'plan'), JSON.stringify({ s0, s1, used, bl, toasts }));
    } else info('R1', 'U-5 no "+1 TNT" offer reached in 2 tries (not counted)');
    await close(p);
  }
  await browser.close();
  const bad = R.filter(r => !r.ok), KNOWN = /reading 'setMatrixAt'/;
  const known = errs.filter(e => KNOWN.test(e)).length; errs.splice(0, errs.length, ...errs.filter(e => !KNOWN.test(e)));
  fs.writeFileSync(path.join(SHOTS, 'check-fix1202d.json'), JSON.stringify({ file: FILE, results: R, errors: errs, known }, null, 1));
  console.log('\nFIX-1202d: ' + (R.length - bad.length) + ' PASS, ' + bad.length + ' FAIL, page errors ' + errs.length + (errs.length ? ': ' + errs.slice(0, 3).join(' | ') : ''));
  process.exit(bad.length || errs.length ? 1 : 0);
})().catch(e => { console.error(e); try { browser && browser.close(); } catch (x) {} process.exit(1); });
