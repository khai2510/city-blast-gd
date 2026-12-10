#!/usr/bin/env node
/* Bộ điều khiển cho TESTER AI (Level 08/12, Khai: "vì sao không bật tester AI khi làm xong level?").
 * Giữ một ván game mở như điện thoại (393×852, chạm thật), nhận lệnh qua HTTP để một agent đóng vai người chơi mới:
 * agent chỉ được nhìn ảnh màn hình và chạm như người, không đọc dữ liệu màn.
 *   BLAST_LIBS=… NODE_PATH=… node city-blast/graph/play.js <game.html> <port> <outdir>
 *   curl localhost:<port>/start?slot=12     vào màn (đã qua hết thẻ dạy trước đó), chờ tới lúc đặt bom
 *   curl localhost:<port>/shot              chụp màn hình -> <outdir>/shot-<n>.png, trả trạng thái
 *   curl "localhost:<port>/tap?x=196&y=600" chạm một điểm (đặt / gỡ bom, bấm nút)
 *   curl "localhost:<port>/swipe?dx=160"    vuốt ngang để xoay camera
 *   curl localhost:<port>/blast             bấm BLAST, chờ nổ xong, trả trạng thái (màn tiếp theo / kết quả)
 *   curl localhost:<port>/retry             chơi lại màn (sau khi thua)
 *   curl localhost:<port>/quit              tắt
 * Trạng thái trả về: màn hình, pha, đợt, số bom đã đặt, số bom còn, % đã phá, thắng/thua. */
'use strict';
const http = require('http'), fs = require('fs'), path = require('path');
const { chromium } = require('playwright');
const [FILEa, PORTa, OUTa] = process.argv.slice(2);
if (!FILEa || !PORTa) { console.log('play.js <game.html> <port> <outdir>'); process.exit(1); }
const FILE = path.resolve(FILEa), PORT = +PORTa, OUT = path.resolve(OUTa || '.'); fs.mkdirSync(OUT, { recursive: true });
const LIBS = process.env.BLAST_LIBS; if (!LIBS) { console.log('cần BLAST_LIBS'); process.exit(1); }
const THREE = path.join(LIBS, 'three.min.js'), RAPIER = path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs');
const K = 'blastRush.save.v2';
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
// mọi thẻ dạy coi như đã xem, trừ thẻ của chính màn đang thử (tester phải gặp thẻ đó như người thật)
const ALL = ['t2ref', 'tnt', 'timber', 'dbltap', 't2l1', 't2l2', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
// Feel 10/12 (lane A L9, 5/5 testers never saw the Wrecking Ball card, booster locked): the seed marked EVERY card claimed, the comment's
// "except the current level's" was not implemented. Now a card whose level (this build's INTRO schedule, read once from the game) is the
// tested slot or later stays unseen, as for a fresh player who just reached it (the card fires, its free uses are granted).
// Feel 10/12 (UX-216): boosters whose card came before the slot are also marked introduced (save.bseen), as for a player who claimed them.
let SCHED = null;
const seed = (lv, skip) => `(()=>{try{if(!sessionStorage.getItem('tSeed')){sessionStorage.setItem('tSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}const d={};${JSON.stringify(ALL.filter(k => !(skip || []).includes(k)))}.forEach(k=>{d[k]={c:1,f:1}});localStorage.setItem('${K}',JSON.stringify({cv:6,level:${lv},coins:0,upg:{},intro:d,tutv:2,bseen:${JSON.stringify(Object.fromEntries(['wreck', 'net', 'sky'].filter(k => !(skip || []).includes(k)).map(k => [k, 2])))}}));}}catch(e){}})()`;
let ctx = null, p = null, n = 0;
const rect = (sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tapSel = async (sel) => { const b = await rect(sel); if (!b) return false; await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(500); return true; };
const state = () => p.evaluate(() => { const s = window.__blast.state ? window.__blast.state() : {};
  const tnt = s.stock && s.stock.tnt != null ? s.stock.tnt : (s.left != null ? s.left : null);
  return { screen: s.screen, phase: s.phase, wave: s.wave, placed: s.placed, level: s.level, name: (function(){ try { const l = window.__blast.levels()[(s.level || 1) - 1]; return (l && l.name) || s.name; } catch (e) { return s.name; } })(),   // Feel 10/12: the displayed name (s.name is the data name until the level is built: L11 'Dome Hall' vs 'Hop Kiln')
    gameS: s.gameT != null ? +s.gameT.toFixed(1) : undefined,   // Feel 10/12: game time (s); on this software-GL box it runs several x slower than wall time: judge waits in game-s
    tntLeft: tnt, wallet: s.screen === 'game' ? undefined : s.coins,   // Feel 10/12: the saved coin total, ONLY off the level (mid-level save.coins still holds the debris coins the T2 rule takes back at the result: testers read ~400 vs "+10"); judge coins by what is on screen
    pct: s.pct != null ? Math.floor((s.pct <= 1 ? s.pct * 100 : s.pct) + 1e-6) : null, pctExact: s.pct != null ? Math.floor((s.pct <= 1 ? s.pct * 1000 : s.pct * 10) + 1e-6) / 10 : null,   // Feel 10/12: floored like the game's own bar (v5Pct); was Math.round, so 84.7 read "85" and then lost need: s.target != null ? Math.round(s.target * 100) : 85, result: s.result || null,
    endWhy: (function(){ try { const f = window.__blast.fx1216; return f ? JSON.stringify({ ends: f.ends, lockVeto: f.lockVeto }).slice(0, 300) : undefined; } catch (e) { return undefined; } })(),   // Feel 08/12: why the level ended (soft-lock C1)
    card: s.screen === 'result' ? ['rTitle', 'rPct', 'rWhy', 'rTip'].map(i => { const e = document.getElementById(i); return e && e.getClientRects().length && getComputedStyle(e).visibility !== 'hidden' && !e.classList.contains('hidden') ? e.textContent : ''; }).filter(Boolean).join(' · ') : undefined   /* Feel 10/12: visible lines only (a win hides #rTip, which still held the last loss's tip) */ }; });
async function start(slot) {
  if (ctx) { await ctx.close(); ctx = null; }
  const prof = '/tmp/claude-play-' + PORT; fs.rmSync(prof, { recursive: true, force: true });
  ctx = await chromium.launchPersistentContext(prof, { args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'], viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  p = ctx.pages()[0] || await ctx.newPage();
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  if (!SCHED) { try { const q = await ctx.newPage();   // the schedule of THIS build (card id -> level), read once from a clean page
      await q.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
      await q.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
      await q.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
      await q.addInitScript(SIG ? `localStorage.setItem('${K}.lv7o','${SIG}')` : '');
      await q.goto('file://' + FILE + '?x=1' + (process.env.QS || '')); await q.waitForFunction(() => window.__blast && window.__blast.intro && window.__blast.intro.sched, null, { timeout: 120000 });
      SCHED = await q.evaluate(() => window.__blast.intro.sched().map(e => ({ id: e.id, lv: e.lv }))); await q.evaluate(() => localStorage.clear()); await q.close(); } catch (e) { SCHED = []; } }
  const skip = SCHED.filter(e => e.lv >= slot).map(e => e.id);   // cards of this slot and later: not seen yet
  await p.addInitScript(seed(slot - 1, skip));
  await p.goto('file://' + FILE + '?x=1' + (process.env.QS || process.env.PQ || ''));   // QS / PQ (Feel): extra query (feature flags) for A/B tester runs
  await p.waitForFunction(() => window.__blast && window.__blast.state, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  pending = true; return enter();
}
// a teaching card (GOT IT / CLAIM ...) is up: the tester must meet it like a player, so the harness stops there and says so; the next
// /tap that closes it lets the harness press Play and enter the level (Feel 10/12: /start?slot=2 and =9 sat on Home after the card)
let pending = false;
const cardUp = () => p.evaluate(() => [...document.querySelectorAll('button')].some(b => /^(GOT IT|CLAIM|OK|CONTINUE)/i.test(b.textContent.trim()) && b.getBoundingClientRect().height > 0 && getComputedStyle(b).visibility !== 'hidden'));
async function enter() {
  if (await cardUp()) return Object.assign({ note: 'a teaching card is up: look at it (/shot) and tap its button; the level starts after it' }, await state());
  await tapSel('#play'); await p.waitForTimeout(1500);
  for (let k = 0; k < 10; k++) { if (await cardUp()) return Object.assign({ note: 'a teaching card is up: look at it (/shot) and tap its button; the level starts after it' }, await state());
    const st = await p.evaluate(() => window.__blast.state()); if (st.screen === 'game' && st.phase === 'plan') break;
    if (await tapSel('#bpPlay')) continue; await p.waitForTimeout(1000); }
  if (process.env.EARLY) {   // Feel 10/12 (FIX-1284 A/B): hand control back while the level still drops in, as a player's thumb is already there
    await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen === 'game' && (s.phase === 'build' || s.phase === 'plan'); }, null, { timeout: 120000, polling: 100 }).catch(() => {});
    pending = false; return state(); }
  await p.waitForFunction(() => window.__blast.state().phase === 'plan', null, { timeout: 120000, polling: 250 }).catch(() => {});
  await p.waitForTimeout(2500); pending = false;
  return state();
}
async function shot() { n++; const f = path.join(OUT, 'shot-' + String(n).padStart(3, '0') + '.png'); await p.screenshot({ path: f }); return Object.assign({ shot: f }, await state()); }
async function blast() {
  if (!(await tapSel('#blast'))) return Object.assign({ note: 'không thấy nút BLAST' }, await state());
  // giữa lúc đổ: chụp 1 ảnh sau ~2 s (cảnh toà đổ), rồi theo dõi tới khi xong đợt / ra kết quả; ghi % cao nhất và kết quả NGAY khi có
  const t0 = Date.now(); let mid = null, best = 0, last = null; const g0 = await p.evaluate(() => { const s = window.__blast.state(); return s.gameT || 0; });
  await p.waitForTimeout(2000); n++; mid = path.join(OUT, 'shot-' + String(n).padStart(3, '0') + '-dang-do.png'); await p.screenshot({ path: mid });
  while (Date.now() - t0 < 150000) { last = await state(); if (last.pct != null) best = Math.max(best, last.pct);
    if (last.screen === 'result' || last.result || (last.phase === 'plan' && last.wave > 1) || last.phase === 'done' || last.screen === 'title' || last.screen === 'home') break;
    await p.waitForTimeout(300); }
  await p.waitForTimeout(600); const after = await shot();
  const g1 = await p.evaluate(() => { const s = window.__blast.state(); return s.gameT || 0; });
  return Object.assign(after, { waitGameS: +(g1 - g0).toFixed(1), waitWallS: Math.round((Date.now() - t0) / 1000), midShot: mid, pctMax: best,   // Feel 10/12: report BOTH; judge waits on game-s (this box runs game time several x slower)
    ended: last && (last.result || (last.screen === 'result' ? 'result screen' : (last.screen !== 'game' ? 'left the level by itself (usually a win: 3 s win moment, then Home)' : 'next wave'))) });
}
http.createServer(async (req, res) => {
  const u = new URL(req.url, 'http://x'), q = u.searchParams; let out;
  try {
    if (u.pathname === '/start') out = await start(+q.get('slot'));
    else if (u.pathname === '/shot') out = await shot();
    else if (u.pathname === '/tap') { await p.touchscreen.tap(+q.get('x'), +q.get('y')); await p.waitForTimeout(700); out = await state();
      if (pending && out.screen === 'game') pending = false;   // Feel 10/12: a card that starts the level itself (CLAIM) left pending on, and a later /tap on Home ran enter(): its tap on #play landed on the city map the tap had just opened (L1 node) = "MAP opens Level 1"
      if (pending && out.screen !== 'game' && !(await cardUp())) out = await enter(); }
    else if (u.pathname === '/swipe') { const dx = +q.get('dx') || 160, cdp = await p.context().newCDPSession(p), y = 470, x0 = 196 - dx / 2;
      await cdp.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x: x0, y, id: 1 }] });
      for (let i = 1; i <= 10; i++) { await cdp.send('Input.dispatchTouchEvent', { type: 'touchMove', touchPoints: [{ x: x0 + dx * i / 10, y, id: 1 }] }); await p.waitForTimeout(16); }
      await cdp.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] }); await p.waitForTimeout(1800); out = await shot(); }
    else if (u.pathname === '/blast') out = await blast();
    else if (u.pathname === '/retry') { const ok = (await tapSel('#rNext')) || (await tapSel('#rAgain')); /* TRY AGAIN = the big result button (rNext on a loss), not the grey +1 TNT offer */ await p.waitForTimeout(2500);
      // Feel 10/12 (L44 testers: "retry stuck in build"): the rebuild + physics pre-settle takes ~30 s on this software-GL box (0.4-0.8 s on a phone); wait for planning like /start does
      if (ok) await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase !== 'build'; }, null, { timeout: 180000, polling: 250 }).catch(() => {});
      out = Object.assign({ retried: ok }, await state()); }
    else if (u.pathname === '/quit') { res.end('bye\n'); if (ctx) await ctx.close(); process.exit(0); }
    else out = { err: 'lệnh: /start?slot= /shot /tap?x=&y= /swipe?dx= /blast /retry /quit' };
  } catch (e) { out = { err: String(e.message || e).slice(0, 300) }; }
  res.setHeader('content-type', 'application/json'); res.end(JSON.stringify(out) + '\n');
}).listen(PORT, () => console.log('play.js sẵn sàng ở cổng ' + PORT));
