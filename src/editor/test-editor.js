#!/usr/bin/env node
/* City Blast! level editor test (Playwright, headless, 390x844 touch). Run from src/ after the build:
 *   flock /dev/shm/chrome.lock timeout 1500 node editor/test-editor.js [path/to/index.html]     (default editor/out/index.html)
 * env BLAST_LIBS = local copies of the pinned CDN files, NODE_PATH = where playwright is. Screenshots -> editor/shots/ (env SHOTS).
 * Ported 12/12 from the 15/11 suite to the current game (play order, 58 levels; focus 1-10):
 *   A loads with no db, Vietnamese by default, levels 1-10 listed first, all levels under "All", no horizontal scroll
 *   B L7 layout: untouched export == the game default; drag a building, undo
 *   C Play test in the real current game: L7 reaches planning with its 19 TNT, one tap places one TNT; export round trip L1-L10
 *   D TNT range 4-19 (L7 has 19)
 *   E Structure panel: member sizes (length / width / thickness), Double thickness -> part.thk, level thick test -> def.thick;
 *     the game builds them (members resized, interior walls, nothing cracks at rest) in the 3D preview and in Play test
 *   F shared db (mock): seed writes every level to the new collection levels2, one edit = one write, reload keeps it
 *   G language: VI default labels, EN switch */
'use strict';
const fs = require('fs'), path = require('path'), os = require('os');
const { chromium } = require('playwright');
const DIR = __dirname, LIBS = process.env.BLAST_LIBS || path.join(DIR, '..', 'tools', 'libs');
const PAGE = path.resolve(process.argv[2] || path.join(DIR, 'out', 'index.html'));
const SHOTS = process.env.SHOTS || path.join(DIR, 'shots'); fs.mkdirSync(SHOTS, { recursive: true });
const TMP = fs.mkdtempSync(path.join(os.tmpdir(), 'cb-editor-')), PREVIEW = path.join(TMP, 'preview.html');
// the artifact skeleton (doctype, viewport, reset) around the page, as the host adds it
fs.writeFileSync(PREVIEW, '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">' +
  '<style>:root{color-scheme:light}body{margin:0;font:14px system-ui}img{max-width:100%}[hidden]{display:none!important}</style></head><body>' + fs.readFileSync(PAGE, 'utf8') + '</body></html>');
const DEFAULTS = JSON.parse(fs.readFileSync(path.join(DIR, 'defaults.json'), 'utf8')), N = DEFAULTS.defs.length;
let pass = 0, fail = 0; const ok = (c, m, x) => { if (c) { pass++; console.log('  ok   ' + m); } else { fail++; console.log('  FAIL ' + m + (x != null ? '  -> ' + JSON.stringify(x).slice(0, 400) : '')); } };

// an in-memory stand-in for claude.use("db") (the surface the page uses: collection().onSnapshot / doc().set)
const MOCK = `(() => { const store = { levels2:{}, polish2:{}, feedback2:{} }, subs = {}; window.__mock = { store, writes:[] };
  try { const k = sessionStorage.getItem('mockStore'); if (k) Object.assign(store, JSON.parse(k)); } catch (e) {}
  const snap = (c) => ({ docs:Object.keys(store[c] || {}).sort().map((id) => ({ id, exists:true, data:() => JSON.parse(JSON.stringify(store[c][id])), metadata:{ fromCache:false, hasPendingWrites:false } })), metadata:{ fromCache:false, hasPendingWrites:false } });
  const fire = (c) => (subs[c] || []).forEach((f) => setTimeout(() => f(snap(c)), 0));
  const db = { collection:(c) => ({ onSnapshot:(f) => { (subs[c] = subs[c] || []).push(f); setTimeout(() => f(snap(c)), 30); return () => {}; },
    doc:(id) => ({ set:(d) => new Promise((r) => setTimeout(() => { store[c] = store[c] || {}; store[c][id] = JSON.parse(JSON.stringify(d)); window.__mock.writes.push(c + '/' + id);
      try { sessionStorage.setItem('mockStore', JSON.stringify(store)); } catch (e) {} fire(c); r(); }, 5)) }) }) };
  window.claude = { use:(n) => Promise.resolve(n === 'db' ? db : null) }; })();`;

(async () => {
  const b = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const mk = async (o) => { o = o || {}; const ctx = await b.newContext({ viewport: { width: 390, height: 844 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
    if (o.en) await ctx.addInitScript(() => { try { localStorage.setItem('cbEditorLang', 'en'); } catch (e) {} });
    if (o.db) await ctx.addInitScript(MOCK);
    const p = await ctx.newPage(), errs = [];
    p.on('console', (m) => { if (m.type() === 'error' && !/Failed to load resource|WebGL|GPU stall/.test(m.text())) errs.push(m.text()); }); p.on('pageerror', (e) => errs.push('pageerror: ' + e.message));
    await p.route(/fonts\.(googleapis|gstatic)\.com/, (r) => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
    await p.route(/cdnjs\.cloudflare\.com/, (r) => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
    await p.route(/rapier\.mjs/, (r) => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
    return { p, errs, ctx }; };
  const shot = (p, name) => p.screenshot({ path: path.join(SHOTS, name), timeout: 120000 }).then(() => console.log('  shot ' + path.join(SHOTS, name))).catch((e) => console.log('  note screenshot ' + name + ' not taken: ' + String(e.message).split('\n')[0]));
  const E = (p, f, a) => p.evaluate(f, a);
  const exp = async (p) => JSON.parse(await E(p, () => __editor.exportJson()));
  const tapPart = async (p, id) => { await E(p, () => document.getElementById('zFit').click()); await p.locator('#cv').scrollIntoViewIfNeeded(); await p.waitForTimeout(150);
    const q = await E(p, (id) => { const d = __editor.defOf(), o = d.parts.find((x) => (x.id || 'A') === id), s = __editor.W2S(o.x || 0, o.z || 0), r = document.getElementById('cv').getBoundingClientRect(); return [r.left + s[0], r.top + s[1]]; }, id);
    await p.mouse.click(q[0], q[1]); };
  const playFrame = async (p) => { await p.locator('#playBtn').scrollIntoViewIfNeeded(); await p.locator('#playBtn').click(); await p.waitForSelector('#playOver iframe', { timeout: 30000 });
    const f = await (await p.locator('#playOver iframe').elementHandle()).contentFrame();
    await f.waitForFunction(() => window.__blast && window.__blast.editor, null, { timeout: 120000 });
    await f.waitForFunction(() => { const s = window.__blast.state(); return s.screen === 'game' && s.phase === 'plan'; }, null, { timeout: 400000 }); return f; };
  const t0 = Date.now();

  // ---------------------------------------------------------------- A
  console.log('A. loads with no db, Vietnamese, levels 1-10 first');
  let { p, errs } = await mk();
  await p.goto('file://' + PREVIEW + '#levels'); await p.waitForFunction(() => window.__editor);
  ok(await p.title() === 'City Blast Level Editor', 'title');
  ok(N >= 50 && await p.locator('.lv').count() === 10, 'levels 1-10 listed by default (' + N + ' levels in the build)');
  ok(/Màn 1–10/.test(await p.locator('#filters').textContent()), 'filter chip reads "Màn 1–10" (VI default)');
  ok(await p.locator('.lv[data-n="7"] .nm').textContent() === DEFAULTS.defs[6].name && DEFAULTS.defs[6].name === 'Grain Elevators', 'slot 7 = Grain Elevators (current play order)');
  ok(await E(p, () => document.documentElement.scrollWidth <= window.innerWidth), 'no horizontal page scroll at 390 px');
  await shot(p, '01-levels-1-10-vi.png');
  await p.locator('[data-f="all"]').click(); ok(await p.locator('.lv').count() === N, 'All lists every level (' + N + ')');
  await p.context().close();

  // ---------------------------------------------------------------- B
  console.log('B. L7 layout: export, drag, undo');
  ({ p, errs } = await mk({ en: true })); await p.goto('file://' + PREVIEW + '#levels'); await p.waitForFunction(() => window.__editor);
  await p.locator('.lv[data-n="7"]').click(); await p.waitForFunction(() => !document.getElementById('vLayout').hidden); await p.waitForTimeout(300);
  ok((await p.locator('#lvTitle').textContent()).startsWith('L7'), 'L7 open: ' + await p.locator('#lvTitle').textContent());
  const exp0 = await E(p, () => __editor.exportJson());
  ok(exp0 === JSON.stringify(DEFAULTS.defs[6]), 'untouched export == the game default, byte for byte');
  const side = DEFAULTS.defs[6].parts.map((q) => q.id || 'A').filter((id) => id !== 'A')[0];
  await tapPart(p, side); ok(new RegExp('Building ' + side).test(await p.locator('#selPanel h2').textContent()), 'building ' + side + ' selected by a tap on the plan');
  const pos = () => E(p, (id) => { const d = __editor.defOf(), q = d.parts.find((x) => x.id === id), s = __editor.W2S(q.x || 0, q.z || 0), r = document.getElementById('cv').getBoundingClientRect(); return { x: q.x || 0, z: q.z || 0, sx: r.left + s[0], sy: r.top + s[1] }; }, side);
  const a0 = await pos(); await p.mouse.move(a0.sx, a0.sy); await p.mouse.down(); await p.mouse.move(a0.sx + 15, a0.sy + 10, { steps: 4 }); await p.mouse.move(a0.sx + 30, a0.sy + 20, { steps: 4 }); await p.mouse.up();
  const a1 = await pos(); ok(Math.hypot(a1.x - a0.x, a1.z - a0.z) > 1, 'drag moves ' + side, [a0.x, a0.z, a1.x, a1.z]);
  await p.locator('#undoBtn').click(); const a2 = await pos(); ok(a2.x === a0.x && a2.z === a0.z, 'Undo puts it back');
  // D-blast-PAD: the game's pad; L7 E and I stand partly off it (measured by the game), L2 has none
  const po7 = await E(p, () => __editor.padOut(__editor.defOf(7), 7).map((q) => q.id + ' ' + q.over));
  ok(po7.length === 2 && /^E 3\.0\d$/.test(po7[0]) && /^I 2\.2\d$/.test(po7[1]), 'L7 off the pad: ' + po7.join(', ') + ' (game padOut: E 3.08, I 2.22)', po7);
  ok(/Building E off by 3\.0\d m/.test(await p.locator('#padOut').first().textContent()), 'level panel lists them: ' + (await p.locator('#padOut').first().textContent()).slice(0, 120));
  ok((await E(p, () => __editor.padOut(__editor.defOf(2), 2))).length === 0, 'L2: every building on the pad');
  const a3 = await pos(); await p.mouse.move(a3.sx, a3.sy); await p.mouse.down(); await p.mouse.move(a3.sx - 60, a3.sy - 40, { steps: 6 }); await p.mouse.move(a3.sx - 140, a3.sy - 90, { steps: 6 });
  const live = await E(p, (id) => __editor.padOut(__editor.defOf(7), 7).filter((q) => q.id === id).map((q) => q.over)[0], side);
  await p.mouse.up(); ok(live > 0, 'dragging ' + side + ' off the pad marks it live (off by ' + live + ' m)');
  await p.locator('#cv').scrollIntoViewIfNeeded(); await shot(p, '02c-layout-L7-' + side + '-dragged-off-pad.png'); await p.locator('#undoBtn').click(); await p.waitForTimeout(200);
  const po7b = await E(p, () => __editor.padOut(__editor.defOf(7), 7).map((q) => q.id).join(','));
  ok(po7b === 'E,I', 'after Undo the list is the game\'s again: ' + po7b); await shot(p, '02b-layout-L7-off-pad.png');
  await shot(p, '02-layout-L7.png');

  // ---------------------------------------------------------------- C
  console.log('C. Play test in the real current game');
  let f = await playFrame(p);
  const st = await f.evaluate(() => window.__blast.state());
  ok(st.level === 7 && st.name === 'Grain Elevators' && st.phase === 'plan', 'Play: L7 "' + st.name + '" reached planning', st);
  ok(st.total === 19, 'TNT in the game == the def (' + st.total + ')');
  // one real tap on a ground post of the hero places exactly one TNT
  const tgt = await f.evaluate(() => { const m = window.__blast.editor.members('A').filter((x) => !x.dead && x.floor === 0 && x.group === 'col');
    for (const q of m) { const s = window.__blast.editor.screen(q.i); if (s && s.on && s.y > 200 && s.y < 640 && s.x > 40 && s.x < 350) return { i: q.i, s }; } return null; });
  if (tgt) { const r = await (await p.locator('#playOver iframe').elementHandle()).boundingBox(); await p.mouse.click(r.x + tgt.s.x, r.y + tgt.s.y);
    await f.waitForFunction(() => window.__blast.state().placed >= 1, null, { timeout: 30000 }).catch(() => {});
    const s2 = await f.evaluate(() => window.__blast.state()); ok(s2.placed === 1 && s2.phase === 'plan', 'one tap places one TNT (' + s2.placed + ' placed, still planning)', s2); }
  else ok(false, 'a ground post of the hero is on screen');
  await p.waitForTimeout(800); await shot(p, '03-playtest-L7-current-game.png');
  for (let n = 1; n <= 10; n++) { const s = await f.evaluate(([n, d]) => { window.__blast.editor.load(n - 1, d); return window.__blast.editor.sig(); }, [n, DEFAULTS.defs[n - 1]]);
    ok(s === DEFAULTS.foot[n - 1].sig, 'L' + n + ' export round trip builds the same level (' + s + ')'); }
  await p.locator('#playClose').click(); ok(await p.locator('#playOver').isHidden(), 'Close ends the play test');

  // ---------------------------------------------------------------- D
  console.log('D. TNT 4-19');
  await p.locator('#fTnt').scrollIntoViewIfNeeded();
  ok(/4–19/.test(await p.locator('label[for="fTnt"]').textContent()), 'TNT field reads 4–19');
  await p.locator('[data-step="fTnt"][data-d="1"]').click(); ok((await exp(p)).charges.tnt === 19, '+ stays at 19 (the top)');
  for (let k = 0; k < 17; k++) await p.locator('[data-step="fTnt"][data-d="-1"]').click();
  ok((await exp(p)).charges.tnt === 4, '- stops at 4');
  await p.locator('#fTnt').fill('12'); await p.locator('#fTnt').dispatchEvent('change'); ok((await exp(p)).charges.tnt === 12, 'typed 12 -> def.charges.tnt = 12');
  await p.locator('#fTnt').fill('19'); await p.locator('#fTnt').dispatchEvent('change');

  // ---------------------------------------------------------------- E
  console.log('E. Structure: member sizes, thickness, interior walls, thick test');
  await tapPart(p, 'A'); ok(/Hero building/.test(await p.locator('#selPanel h2').textContent()), 'hero A selected');
  await p.locator('#structTbl').scrollIntoViewIfNeeded();
  const rows = await p.locator('#structTbl tbody tr').allTextContents();
  ok(rows.some((r) => /wpost/.test(r) && /0\.6/.test(r)) && rows.some((r) => /wwall/.test(r) && /0\.26/.test(r)) && rows.some((r) => /mdW/.test(r)), 'table: wood post 0.6 m, wall 0.26 m, slab rows', rows);
  await shot(p, '04-structure-panel.png');
  await p.locator('#actThk2').click(); let d = await exp(p), A = d.parts.find((q) => (q.id || 'A') === 'A');
  ok(A.thk && A.thk.post === 2 && A.thk.wall === 2 && A.thk.slab === 2 && A.thk.roof === 2, 'Double thickness -> part A thk {post, wall, slab, roof: 2}', A.thk);
  ok(/→/.test(await p.locator('#structTbl').textContent()), 'the table shows the new thickness');
  await p.selectOption('#fTkIn', '1'); d = await exp(p); A = d.parts.find((q) => (q.id || 'A') === 'A'); ok(A.thk.inner === 1, 'Interior walls: 1 per storey -> thk.inner = 1');
  await p.locator('[data-step="fTk_post"][data-d="-0.25"]').click(); d = await exp(p); ok(d.parts.find((q) => (q.id || 'A') === 'A').thk.post === 1.75, 'post thickness stepper -> 1.75');
  // 3D preview builds it
  await E(p, () => { __editor.p3Toggle(true); });
  const pf = await (async () => { await p.waitForSelector('#p3Box iframe', { timeout: 60000 }); return (await p.locator('#p3Box iframe').elementHandle()).contentFrame(); })();
  await pf.waitForFunction(() => window.__blast && window.__blast.editor && window.__blast.state().phase === 'plan', null, { timeout: 400000 });
  await p.waitForTimeout(1500);
  const pm = await pf.evaluate(() => window.__blast.editor.measure());
  ok(pm.thk && pm.thk.resized > 0 && pm.thk.walls > 0 && !pm.thk.err, '3D preview: members resized + interior walls built', pm.thk);
  ok(pm.parts.A.dims.wpost && pm.parts.A.dims.wpost.T > 0.9, '3D preview: wood post now ' + (pm.parts.A.dims.wpost || {}).T + ' m thick');
  await p.locator('#p3Box').scrollIntoViewIfNeeded(); await shot(p, '05-3d-preview-thick-A.png');
  await E(p, () => { __editor.p3Toggle(false); });
  // level-wide thick test, played in the real game
  await p.locator('#fThick').scrollIntoViewIfNeeded(); await p.selectOption('#fThick', '1'); d = await exp(p); ok(d.thick === 1, 'Thick test -> def.thick = 1');
  f = await playFrame(p);
  const tm = await f.evaluate(() => ({ m: window.__blast.editor.measure(), s: window.__blast.state() }));
  ok(tm.m.thk.resized > 200 && tm.m.thk.walls > 10 && tm.s.total === 19, 'Play: thick L7 built (' + tm.m.thk.resized + ' resized, ' + tm.m.thk.walls + ' interior walls), 19 TNT', tm.m.thk);
  await p.waitForTimeout(800); await shot(p, '06-playtest-L7-thick.png');
  const rest = await f.evaluate((d) => { window.__blast.editor.load(6, d); window.__blast.test.step(120); const s = window.__blast.state(), alive = s.joints; return { alive, links: window.__blast.editor.sig().split(':')[2] }; }, d);
  ok(+rest.alive === +rest.links, 'thick L7 at rest: no bond cracks (' + rest.alive + '/' + rest.links + ')', rest);
  await p.locator('#playClose').click();
  ok(errs.length === 0, 'no console errors (B-E)', errs.slice(0, 4));
  await p.context().close();

  // ---------------------------------------------------------------- F
  console.log('F. shared db (mock): levels2');
  ({ p, errs } = await mk({ en: true, db: true })); await p.goto('file://' + PREVIEW + '#levels'); await p.waitForFunction(() => window.__editor);
  await p.waitForSelector('#seedBtn', { state: 'visible', timeout: 15000 }); await p.locator('#seedBtn').click();
  await p.waitForFunction((n) => window.__mock.writes.length >= n, N, { timeout: 120000 });
  const w0 = await E(p, () => window.__mock.writes.slice());
  ok(w0.length === N && w0.every((w) => /^levels2\/L\d\d$/.test(w)), 'seed: ' + N + ' writes, all to levels2/Lnn', w0.slice(0, 3));
  const s7 = await E(p, () => window.__mock.store.levels2.L07); ok(JSON.parse(s7.def).name === 'Grain Elevators' && s7.tnt === 19, 'levels2/L07 = Grain Elevators, 19 TNT');
  await E(p, () => __editor.open(7)); await p.evaluate(() => { location.hash = '#layout'; }); await p.waitForTimeout(300);
  await p.locator('#fTnt').scrollIntoViewIfNeeded(); await p.locator('[data-step="fTnt"][data-d="-1"]').click();
  await p.waitForTimeout(2000); const w1 = await E(p, () => window.__mock.writes.slice(-2));
  ok(w1[1] === 'levels2/L07' && w1[0] !== 'levels2/L07', 'one edit = one write (levels2/L07)', w1);
  await p.reload(); await p.waitForFunction(() => window.__editor); await p.waitForTimeout(800);
  ok(await E(p, () => __editor.defOf(7).charges.tnt) === 18, 'after a reload the saved level comes back (18 TNT)');
  ok(errs.length === 0, 'no console errors (db)', errs.slice(0, 4));
  await p.context().close();

  // ---------------------------------------------------------------- G
  console.log('G. language');
  ({ p, errs } = await mk()); await p.goto('file://' + PREVIEW + '#layout'); await p.waitForFunction(() => window.__editor);
  await E(p, () => __editor.open(7)); await p.waitForTimeout(300); await tapPart(p, 'A');
  ok(/Kết cấu/.test(await p.locator('#selPanel').textContent()) && /Dày gấp đôi/.test(await p.locator('#selPanel').textContent()), 'VI: "Kết cấu" panel, "Dày gấp đôi" button');
  ok(/Cột gỗ/.test(await p.locator('#structTbl').textContent()), 'VI: member names (Cột gỗ)');
  await p.locator('#structTbl').scrollIntoViewIfNeeded(); await shot(p, '07-structure-vi.png');
  await p.locator('#langBtn').click(); ok(/Structure/.test(await p.locator('#selPanel').textContent()), 'EN switch');
  ok(errs.length === 0, 'no console errors (language)', errs.slice(0, 4));
  await b.close();
  console.log('\n' + pass + ' passed, ' + fail + ' failed (' + Math.round((Date.now() - t0) / 1000) + ' s)');
  process.exit(fail ? 1 : 0);
})().catch((e) => { console.error(e); process.exit(1); });
