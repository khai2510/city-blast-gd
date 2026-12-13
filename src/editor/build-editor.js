#!/usr/bin/env node
/* City Blast! LEVEL EDITOR build (dev tool; ported 12/12 from the 15/11 editor). Run from src/:
 *
 *   node editor/build-editor.js [outDir] [--no-measure]
 *
 * 1. game copy:  a main build (env BLAST_BASE=<file>, else tools/build-main.js is run now into a temp file)
 *                + window.__CB_EDITOR=1 at the top (no studio card) + main/editor-hook.js appended last inside main()
 *                ->  <outDir>/game.html   (the game build itself is never written: the hook is editor-only)
 * 2. defaults:   the game copy is opened headless; every live level def (play order: index = slot) and the measured footprint and
 *                member sizes of every part are read  ->  editor/defaults.json   (--no-measure reuses the file)
 * 3. page:       editor/editor.html with the defaults and the gzipped game inlined  ->  <outDir>/index.html (self-contained)
 *
 * outDir default: editor/out (git-ignored). env BLAST_LIBS = folder with three.min.js and rapier3d-compat-0.19.3/rapier.mjs (local
 * copies of the pinned CDN files); NODE_PATH = where playwright is. Run Chrome under a lock: flock /dev/shm/chrome.lock timeout 900 node ... */
'use strict';
const fs = require('fs'), os = require('os'), path = require('path'), zlib = require('zlib'), cp = require('child_process');
const DIR = __dirname, SRC = path.join(DIR, '..');
const args = process.argv.slice(2), OUTDIR = path.resolve(args.filter(a => !a.startsWith('--'))[0] || path.join(DIR, 'out'));
const LIBS = process.env.BLAST_LIBS || path.join(SRC, 'tools', 'libs');
const die = (m) => { console.error(m); process.exit(1); };
fs.mkdirSync(OUTDIR, { recursive: true });

// ---- 1. game copy
let BASE = process.env.BLAST_BASE, TMPB = null;
if (!BASE) {
  TMPB = fs.mkdtempSync(path.join(os.tmpdir(), 'blast-ed-')); BASE = path.join(TMPB, 'main.html');
  const r = cp.spawnSync(process.execPath, [path.join(SRC, 'tools', 'build-main.js'), BASE], { cwd: SRC, encoding: 'utf8', maxBuffer: 1 << 26 });
  if (r.status !== 0) die('build-main failed:\n' + (r.stdout || '') + (r.stderr || ''));
  console.log((r.stdout || '').trim().split('\n').pop());
}
let game = fs.readFileSync(BASE, 'utf8');
const stampM = game.match(/MAIN build \(tools\/build-main\.js, D-blast-ONELINK\) sources ([0-9a-f]+)/);
const END = '\n} // main\n';
if (game.includes('main/editor-hook.js: the LEVEL EDITOR hook')) die('base already carries the editor hook: ' + BASE);
const i = game.lastIndexOf(END); if (i < 0) die('anchor "} // main" missing in ' + BASE);
const hook = fs.readFileSync(path.join(SRC, 'main', 'editor-hook.js'), 'utf8').replace(/\s+$/, '');
game = game.slice(0, i) + '\n' + hook + END + game.slice(i + END.length);
// the editor flag first in <head>, and no studio card in the editor's frame (it starts the level itself)
const STUDIO = 'if(!/[?&]studio=0(&|$)/.test(location.search))';
if (game.includes(STUDIO)) game = game.split(STUDIO).join('if(!window.__CB_EDITOR&&!/[?&]studio=0(&|$)/.test(location.search))');
else console.warn('note: no studio-card guard in the base');
const t = game.indexOf('<!doctype'), t2 = t >= 0 ? game.indexOf('>', t) + 1 : 0;
game = game.slice(0, t2) + '\n<script>window.__CB_EDITOR=1;</script>' + game.slice(t2);
fs.writeFileSync(path.join(OUTDIR, 'game.html'), game);
if (TMPB) fs.rmSync(TMPB, { recursive: true, force: true });
console.log('game.html', (game.length / 1048576).toFixed(2), 'MB');

(async () => {
  // ---- 2. defaults + footprints
  const DEF = path.join(DIR, 'defaults.json');
  let data;
  if (args.includes('--no-measure') && fs.existsSync(DEF)) data = JSON.parse(fs.readFileSync(DEF, 'utf8'));
  else {
    const { chromium } = require('playwright');
    const b = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
    const p = await (await b.newContext({ viewport: { width: 390, height: 844 } })).newPage();
    p.on('pageerror', (e) => console.warn('pageerror', e.message));
    await p.route(/fonts\.(googleapis|gstatic)\.com/, (r) => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
    await p.route(/cdnjs\.cloudflare\.com/, (r) => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
    await p.route(/rapier\.mjs/, (r) => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
    await p.goto('file://' + path.join(OUTDIR, 'game.html'));
    await p.waitForFunction(() => window.__blast && window.__blast.editor, null, { timeout: 120000 });
    await p.waitForFunction(() => { try { return window.__blast.state().screen != null; } catch (e) { return false; } }, null, { timeout: 120000 });
    const defs = await p.evaluate(() => window.__blast.editor.defs());
    const foot = [], plan = [];
    for (let k = 0; k < defs.length; k++) {
      // what the game builds (manual stepping, settled): member outlines, the pad, the street / back road, barrels, loose bodies
      const r = await p.evaluate((k) => { const E = window.__blast.editor, F = window.__blast.frame; E.load(k); const m = E.measure(); m.sig = E.sig();
        const T = E.truth(), po = F && F.padOut ? F.padOut() : null, out = {};
        (po ? po.out : []).forEach((q) => { const id = E.owner(q.i); out[id] = Math.max(out[id] || 0, q.over); });
        const P = T.pad || {};
        return { m, plan: { pad: { on: !!P.on, la: !!P.la, k: P.k || 1, R0: P.R0 || 16, c: P.centre || [0, 0], rMin: P.rMin, edge: P.edge }, lotK: T.lot.k,
          street: T.street, road: T.road, tanks: T.tanks, loose: T.loose, ground: T.anchors.filter((a) => a.bid == null), padOut: out,
          keepIds: Object.keys(T.keeps) } }; }, k);
      // the opening camera: the real start (frame.js picks the face and turns 45 degrees at once), read after 1.2 s
      await p.evaluate((k) => window.__blast.editor.play(k), k); await p.waitForTimeout(1200);
      r.plan.yaw = await p.evaluate(() => { const T = window.__blast.editor.truth(); return { base: T.yaw.base, cur: Math.round(T.yaw.cur * 1000) / 1000, focus: T.yaw.focus }; });
      foot.push(r.m); plan.push(r.plan);
      process.stdout.write(k % 10 === 9 ? String(k + 1) : '.');
    }
    console.log('');
    // live material tables + the measured TNT contact factor (one TNT on a ground pier far from barrels, first level that has one)
    for (let k = 0; k < defs.length; k++) { const c = await p.evaluate((k) => { window.__blast.editor.load(k); return window.__blast.editor.probeContact(); }, k); if (c) break; }
    const info = await p.evaluate(() => window.__blast.editor.info());
    data = { base: path.basename(BASE), sources: stampM ? stampM[1] : '', builtAt: new Date().toISOString(), defs, foot, plan, info };
    await b.close();
    fs.writeFileSync(DEF, JSON.stringify(data));
  }
  console.log('defaults.json', data.defs.length, 'levels,', (JSON.stringify(data).length / 1024).toFixed(0), 'KB');
  data.curve = data.curve || {};

  // ---- 3. page
  let page = fs.readFileSync(path.join(DIR, 'editor.html'), 'utf8');
  const sub = (mark, val) => { if (!page.includes(mark)) die('placeholder missing: ' + mark); page = page.split(mark).join(val); };
  sub('__DEFAULTS_JSON__', JSON.stringify(data).replace(/</g, '\\u003c').replace(/[\u2028\u2029]/g, ''));
  sub('__GAME_GZ_B64__', zlib.gzipSync(Buffer.from(game, 'utf8'), { level: 9 }).toString('base64'));
  sub('__BUILD_INFO__', 'main ' + (data.sources || stampM && stampM[1] || '?') + ' · ' + new Date().toISOString().slice(0, 16).replace('T', ' ') + ' UTC');
  fs.writeFileSync(path.join(OUTDIR, 'index.html'), page);
  console.log('index.html', (page.length / 1048576).toFixed(2), 'MB ->', path.join(OUTDIR, 'index.html'));
})().catch((e) => die(e.stack || String(e)));
