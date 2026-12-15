#!/usr/bin/env node
/* City Blast! check for step "rsmon" (D-blast-RSMON, Khai 14/12/2026): Royal-Smash-style monetisation prototype, ?rsmon=1 only.
 *   NODE_PATH=$(npm root -g) BLAST_LIBS=<dir with three.min.js + rapier3d-compat-0.19.3/rapier.mjs> node src/main/check-rsmon.js <game.html> [shots dir]
 *   OFF  no ?rsmon=1: no rsmon API, no Home column, no pop-up, no page error (the store build is unchanged)
 *   H1   Home column (hearts L21+, Rally, Piggy, Gift) on screen, targets >= 48 px, inside the viewport
 *   G1   Daily Gift: pick 1 of 9 -> reward paid once, all 9 flip, the badge goes, a 2nd pick the same day does nothing
 *   P1   Piggy: 4 wins = 150 coins; break it (simulated $1.99) -> +150 coins, piggy back to 0
 *   C1   lose on a first-time level -> "+5 TNT · 300 coins" (+ 2 packs only on Hard/Boss: T1); pay -> plan, +5 TNT, -300 coins
 *   C2   2nd loss -> 700 coins + the 2 packs (T1: from the 2nd loss); a pack ($4.99) -> +5 TNT, +2 Ball, +2 Net, no coins taken
 *   C3   3rd loss -> no continue left
 *   W1   leaving with Crew Rally 3/7 -> "Give up?" once; Give up -> streak 0 + 30 min cooldown, 1 heart lost (L21+)
 *   L1   0 hearts: Play is blocked by More Lives; "▶ +1 heart" (stub ad) -> 1 heart
 *   K1   Hard (not Boss) pays 30 base, Normal 10, Boss 30
 *   T1b  D-blast-RSMON-T1: a loss on L2 (fresh save) shows no "+5 TNT" and no real-money pack; L5 shows "+5 TNT" but no pack
 *   T1a  shop: no "-NN%", no crossed-out price; bundle tags are +13% / +29% / +57% VALUE (fake ones injected are stripped / corrected)
 *   T1c  Piggy auto pop-up: off in the first session, off before L5, off when another pop-up is up; on otherwise
 *   T1d  short of coins with the packs on offer: the packs come first, the grey "+5 TNT" under them
 *   E    no page error in any run */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2]), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'rsmon-check'));
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS].filter(Boolean);
const lib = (...n) => { for (const d of LIBS) for (const x of n) { const f = path.join(d, x); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + n.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
const K = 'blastRush.save.v2', SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
fs.mkdirSync(SHOTS, { recursive: true });
const R = [], errs = [];
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(4) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
let browser;
async function open(q, seed) {
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); p.on('pageerror', e => errs.push((q || '') + ' ' + e.message.slice(0, 200) + (process.env.STK ? ' @ ' + (e.stack||'').split('\n').slice(1,3).join(' ') : '')));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  if (seed) await p.addInitScript(([K, SIG, s]) => { if (sessionStorage.getItem('rsmSeed')) return; sessionStorage.setItem('rsmSeed', '1'); if (SIG) localStorage.setItem(K + '.lv7o', SIG);
    localStorage.setItem(K, JSON.stringify(s.save)); if (s.rsm) localStorage.setItem(K + '.rsm', JSON.stringify(Object.assign({ lt: Date.now() }, s.rsm))); }, [K, SIG, seed]);
  await p.goto('file://' + FILE + '?x=1' + (q || ''));
  await p.waitForFunction(() => window.__blast && window.__blast.state, null, { timeout: 120000 }); await p.waitForTimeout(2500);
  return p;
}
const shot = (p, n) => p.screenshot({ path: path.join(SHOTS, n + '.jpg'), type: 'jpeg', quality: 70 });
const st = (p) => p.evaluate(() => { const s = __blast.state(), m = __blast.rsmon; return { phase: s.phase, screen: s.screen, coins: s.coins, left: s.left, rs: m.state(), cont: m.cont(), pop: m.pop(), bst: __blast.save().bst || {} }; });
const lose = async (p) => { await p.evaluate(() => __blast.rsmon._finish()); await p.waitForFunction(() => __blast.state().screen === 'result', null, { timeout: 60000 }).catch(() => {}); await p.waitForTimeout(1500); };
(async () => {
  browser = await chromium.launch();
  try {
    { const p = await open(''); const o = await p.evaluate(() => ({ api: !!window.__blast.rsmon, home: !!document.getElementById('rsmHome'), pop: !!document.getElementById('rsmPop') }));
      item('OFF', 'no ?rsmon=1: no API, no Home column, no pop-up', !o.api && !o.home && !o.pop, JSON.stringify(o)); await p.context().close(); }
    const Q = '&rsmon=1&adsdev=1&iapdev=1';
    { const p = await open(Q, { save: { cv: 6, level: 24, coins: 1200, upg: {} }, rsm: { lives: 3, st: { n: 3, cool: 0, ch: {} }, pg: { w: 4, row: 1, auto: '' }, dg: {} } });
      await shot(p, '01-home');
      const h = await p.evaluate(() => ['rsmLives', 'rsmRally', 'rsmPig', 'rsmGift'].map(id => { const e = document.getElementById(id), r = e && e.getBoundingClientRect(); return r ? { id, w: r.width, h: r.height, x: r.left, y: r.top, r: r.right, b: r.bottom, vis: r.width > 0 } : { id, vis: false }; }));
      item('H1', 'Home column on screen, >= 48 px, inside the viewport', h.every(b => b.vis && b.h >= 48 && b.w >= 48 && b.x >= 0 && b.r <= 393 && b.b <= 852), JSON.stringify(h.map(b => b.id + ':' + Math.round(b.w) + 'x' + Math.round(b.h))));
      const c0 = (await st(p)).coins; await p.evaluate(() => __blast.rsmon.gift()); await p.click('#rsmPop .grid button[data-i="2"]'); await p.waitForTimeout(400);
      const g = await p.evaluate(() => ({ open: document.querySelectorAll('#rsmPop .grid button.open').length, mine: document.querySelectorAll('#rsmPop .grid button.mine').length, dot: document.querySelector('#rsmGift .dot').classList.contains('hidden') }));
      await shot(p, '02-gift'); const c1 = (await st(p)).coins; await p.evaluate(() => __blast.rsmon.gift()); await p.evaluate(() => { const b = document.querySelector('#rsmPop .grid button[data-i="5"]'); if (b) b.click(); }); const c2 = (await st(p)).coins;
      await p.evaluate(() => __blast.rsmon.popClose());
      item('G1', 'Daily Gift: 1 pick, 9 flip, badge off, no 2nd pick', g.open === 9 && g.mine === 1 && g.dot && c2 === c1, JSON.stringify({ g, c0, c1, c2 }));
      const pv = (await st(p)).rs.piggy, pc0 = (await st(p)).coins; await p.evaluate(() => __blast.rsmon.piggy('check')); await shot(p, '03-piggy'); await p.click('#rsmPop .big2'); await p.waitForTimeout(1000);
      const ps = await st(p); await p.evaluate(() => __blast.rsmon.popClose());
      item('P1', 'Piggy: 4 wins = 150, break -> +150 coins, back to 0', pv === 150 && ps.coins === pc0 + 150 && ps.rs.piggy === 0, JSON.stringify({ pv, pc0, after: ps.coins, piggy: ps.rs.piggy }));
      await p.evaluate(() => __blast.start(24)); await p.waitForFunction(() => __blast.state().phase === 'plan', null, { timeout: 120000 }); await p.waitForTimeout(800);
      const a0 = await st(p); await lose(p); const a1 = await st(p); await shot(p, '04-lose-300');
      await p.click('#rsmCont .rsmGo'); await p.waitForTimeout(800); const a2 = await st(p);
      const hb = await p.evaluate(() => __blast.rsmon.hardOrBoss(24));
      item('C1', 'loss -> +5 TNT · 300, packs only if Hard/Boss (' + hb + '); pay -> plan, +5 TNT, -300', a1.cont.shown && a1.cont.price === 300 && a1.cont.car === hb && a2.phase === 'plan' && a2.left === a0.left + 5 && a2.coins === a1.coins - 300, JSON.stringify({ before: a0.left, after: a2.left, coins: [a1.coins, a2.coins] }));
      await lose(p); const b1 = await st(p); await shot(p, '05-lose-700'); await p.click('#rsmCar button[data-id="cb.buildercrate"]'); await p.waitForTimeout(1300); const b2 = await st(p);
      item('C2', '2nd loss -> 700; $4.99 pack -> +5 TNT, +2 Ball, +2 Net, coins kept', b1.cont.price === 700 && b1.cont.car && b1.cont.goFirst && b2.phase === 'plan' && b2.left === b1.left + 5 && b2.coins === b1.coins && (b2.bst.wreck | 0) === (b1.bst.wreck | 0) + 2 && (b2.bst.net | 0) === (b1.bst.net | 0) + 2, JSON.stringify({ left: [b1.left, b2.left], wreck: [b1.bst.wreck, b2.bst.wreck], net: [b1.bst.net, b2.bst.net] }));
      await lose(p); const c3 = await st(p); item('C3', '3rd loss -> no continue left', !c3.cont.shown, JSON.stringify(c3.cont));
      await p.click('#rNext'); await p.waitForTimeout(600); const w1 = await st(p); await shot(p, '06-warn');
      await p.click('#rsmPop .lnk'); await p.waitForTimeout(1500); const w2 = await st(p);
      item('W1', 'leave with Rally 3/7 -> Give up? once; give up -> streak 0, cooldown, -1 heart', w1.pop.kind === 'warn' && w2.rs.streak === 0 && w2.rs.cool > Date.now() && w2.rs.lives === 2, JSON.stringify({ pop: w1.pop.kind, streak: w2.rs.streak, lives: w2.rs.lives }));
      await p.evaluate(() => { const b = document.getElementById('inCard'); if (b) b.remove(); __blast.rsmon.set('lives', 0); __blast.rsmon.popClose(); });
      await p.evaluate(() => __blast.start(24)); await p.waitForTimeout(600); const l1 = await st(p); await shot(p, '07-more-lives');
      await p.click('#rsmPop .big2[data-a="rv"]'); await p.waitForTimeout(500); const l2 = await st(p);
      item('L1', '0 hearts: Play blocked by More Lives; ▶ +1 heart -> 1', l1.pop.kind === 'lives' && l2.rs.lives === 1, JSON.stringify({ pop: l1.pop.kind, lives: l2.rs.lives }));
      const k = await p.evaluate(() => { const T = __blast.tap2; return { hard: T.payout(20, { tier: 'H' }), normal: T.payout(10, { tier: 'N' }), boss: T.payout(30, { boss: true, tier: 'SH' }) }; });
      item('K1', 'Hard pays 30 base, Normal 10, Boss 30', k.hard === 30 && k.normal === 10 && k.boss === 30, JSON.stringify(k));
      await p.context().close(); }
    // T1b: tutorial levels: no continue / no packs on L2; continue but no packs on L5 (first loss, not Hard)
    { const p = await open(Q, { save: { cv: 6, level: 1, coins: 0, upg: {} } });
      await p.evaluate(() => __blast.start(1)); await p.waitForFunction(() => __blast.state().phase === 'plan', null, { timeout: 120000 }); await p.waitForTimeout(800);
      await lose(p); const t2 = await st(p); await shot(p, '08-lose-L2');
      await p.evaluate(() => __blast.start(4)); await p.waitForFunction(() => __blast.state().phase === 'plan', null, { timeout: 120000 }); await p.waitForTimeout(800);
      await lose(p); const t5 = await st(p); const hb5 = await p.evaluate(() => __blast.rsmon.hardOrBoss(4)); await shot(p, '09-lose-L5');
      item('T1b', 'L2 loss: no +5 TNT, no pack; L5 loss: +5 TNT, no pack', !t2.cont.shown && !t2.cont.car && t5.cont.shown && !t5.cont.car && !hb5, JSON.stringify({ L2: t2.cont, L5: t5.cont, hb5 }));
      await p.context().close(); }
    // T1d: 100 coins, 2nd loss of L25 -> packs first, grey +5 TNT under them
    { const p = await open(Q, { save: { cv: 6, level: 24, coins: 100, upg: {}, shop: { sess: 2 } }, rsm: { lives: 5, st: { n: 0, cool: 0, ch: {} }, pg: { w: 0, row: 0, auto: '' }, dg: {}, fl: { i: 24, n: 1 } } });
      await p.evaluate(() => __blast.start(24)); await p.waitForFunction(() => __blast.state().phase === 'plan', null, { timeout: 120000 }); await p.waitForTimeout(800);
      await lose(p); const d = await st(p); const dis = await p.evaluate(() => { const g = document.querySelector('#rsmCont .rsmGo'); return !!g && g.disabled; }); await shot(p, '11-short-packs-first');
      item('T1d', 'short of coins + packs: packs first, grey +5 TNT under them', d.cont.shown && d.cont.car && !d.cont.goFirst && dis, JSON.stringify({ cont: d.cont, dis }));
      await p.context().close(); }
    // T1a + T1c: a returning player (3rd session) at L25
    { const p = await open(Q, { save: { cv: 6, level: 24, coins: 1200, upg: {}, shop: { sess: 2 } }, rsm: { lives: 5, st: { n: 0, cool: 0, ch: {} }, pg: { w: 4, row: 2, auto: '' }, dg: {} } });
      await p.evaluate(() => __blast.shop.open()); await p.waitForTimeout(800);
      const tag = await p.evaluate(async () => { const L = document.getElementById('sh2List');
        const bun = L.querySelector('[data-card="cb.bundle.small"]'), sta = L.querySelector('[data-card="cb.starter"]');
        const a = document.createElement('span'); a.textContent = 'x2 VALUE'; bun && bun.appendChild(a);
        const o = document.createElement('span'); o.textContent = '-65%'; const w = document.createElement('span'); w.textContent = '$8.99'; w.style.textDecoration = 'line-through';
        if (sta) { sta.appendChild(o); sta.appendChild(w); } await new Promise(r => setTimeout(r, 100));
        const txt = [].map.call(L.querySelectorAll('*'), e => e.childElementCount ? '' : (e.textContent || '').trim()).filter(Boolean);
        const lt = [].filter.call(L.querySelectorAll('*'), e => getComputedStyle(e).textDecorationLine.indexOf('line-through') >= 0 && !e.childElementCount && /\d/.test(e.textContent)).length;
        return { pct: txt.filter(t => /^-\s*\d+\s*%$/.test(t)), lt, xv: txt.filter(t => /^x[\d.]+ VALUE$/i.test(t)), real: txt.filter(t => /^\+\d+% VALUE$/.test(t)), sta: !!sta, bun: !!bun }; });
      await shot(p, '10-shop'); await p.evaluate(() => __blast.shop.close());
      item('T1a', 'shop: no -NN%, no crossed-out price, no xN VALUE; small bundle tag -> +13% VALUE', tag.sta && tag.bun && !tag.pct.length && !tag.lt && !tag.xv.length && tag.real.indexOf('+13% VALUE') >= 0, JSON.stringify(tag));
      const c = await p.evaluate(() => { const m = __blast.rsmon, r = {}; r.ret = m.pigAutoOk(); const d = document.getElementById('sh2Pop'); d.classList.remove('hidden'); r.other = m.otherPop(); d.classList.add('hidden');
        return r; });
      item('T1c', 'Piggy auto: on for a returning L25 player, blocked when another pop-up is up', c.ret && c.other, JSON.stringify(c));
      await p.context().close(); }
    { const p = await open(Q, { save: { cv: 6, level: 24, coins: 1200, upg: {} }, rsm: { lives: 5, st: { n: 0, cool: 0, ch: {} }, pg: { w: 4, row: 2, auto: '' }, dg: {} } });
      const f = await p.evaluate(() => ({ first: __blast.shop.flags().firstSession, ok: __blast.rsmon.pigAutoOk() }));
      item('T1c1', 'Piggy auto: off in the first session', f.first && !f.ok, JSON.stringify(f)); await p.context().close(); }
    { const p = await open(Q, { save: { cv: 6, level: 3, coins: 1200, upg: {}, shop: { sess: 2 } }, rsm: { lives: 5, st: { n: 0, cool: 0, ch: {} }, pg: { w: 4, row: 2, auto: '' }, dg: {} } });
      const f = await p.evaluate(() => ({ first: __blast.shop.flags().firstSession, lv: __blast.state().level, ok: __blast.rsmon.pigAutoOk() }));
      item('T1c2', 'Piggy auto: off before L5 (save.level 3)', !f.first && !f.ok, JSON.stringify(f)); await p.context().close(); }
  } catch (e) { item('RUN', 'check ran to the end', false, e.message.slice(0, 200)); }
  item('E', 'no page error', !errs.length, errs.slice(0, 3).join(' | '));
  await browser.close();
  const f = R.filter(r => !r.ok).length; fs.writeFileSync(path.join(SHOTS, 'check-rsmon.json'), JSON.stringify(R, null, 1));
  console.log('\n' + (R.length - f) + ' PASS / ' + f + ' FAIL'); process.exit(f ? 1 : 0);
})();
