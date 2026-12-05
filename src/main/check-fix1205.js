#!/usr/bin/env node
/* City Blast! check for ws-feel FIX-1205 (Khai 04/12 "camera tu nhien rung"): the post-blast reframe is ONE glide.
 *   NODE_PATH=$(npm root -g) BLAST_LIBS=<dir> node src/main/check-fix1205.js <game.html> [out dir]     env LVS=3,9,19 (19 = a hard level)
 * Runs src/tools/camjit.js (phone-like clock: 60 Hz +- 2.5 ms, 33 ms frames, 50-80 ms hitches) and reads the drawn camera per frame.
 * speed = the largest screen move of 8 fixed world points / the frame's ms (px/ms); a "hunt" = the speed falls below 60 % of the
 * running peak and climbs back by >= 25 % of the peak (stop-and-go); jerk = the largest change of that speed between two frames
 * (px per 16.7 ms, per frame: a kick = what reads as a jolt).
 *   G1  each level: the reframe has no hunt, jerk <= 2, its first moving frame <= 2.5 px (eases in), <= 10 px a 16.7 ms frame, settles, and the view is still in idle3 (< 0.05 px)
 *   A   ?fx1205=0&fx1208=0&fx1209=0 (the reframe as on main ce4c2e2 minus the glide), L3: the old reframe hunts, jerks (> 2) or starts at speed (first frame > 2.5 px, the G1 limit), i.e. the check sees the bug on the old code
 *   R1  120 Hz (HZ=120): no hunt, jerk <= 2, <= 12 px a 16.7 ms
 *   M1  Reduce Motion: unchanged, the reframe is a cut (<= 2 of its first 12 frames move). Known, not fixed here: ~0.3 s later a top-HUD
 *       height change re-solves frame.js' offset and the view slides ~14 px over ~0.7 s (no glide hides it with Reduce Motion) */
'use strict';
const path = require('path'), fs = require('fs'), cp = require('child_process');
const FILE = path.resolve(process.argv[2]), OUT = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1205-check'));
const LVS = process.env.LVS || '3,9,19';
fs.mkdirSync(OUT, { recursive: true });
const R = [];
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(7) + name + '  [' + note + ']'); };
const cj = (lvs, env, tag) => { const o = path.join(OUT, 'cj-' + tag + '.json');
  cp.execFileSync('node', [path.join(__dirname, '..', 'tools', 'camjit.js'), FILE, o], { env: Object.assign({}, process.env, { LVS: lvs, RAW: '1' }, env), stdio: ['ignore', 'ignore', 'inherit'], timeout: 1500000 });
  return JSON.parse(fs.readFileSync(o, 'utf8')); };
const an = (F) => { const ix = F.map((f, i) => i).filter(i => i > 0 && F[i].tag === 'reframe' || (i > 0 && F[i].tag === 'idle3')), sp = [];
  ix.forEach(i => { let d = 0; F[i].p.forEach((v, k) => { d = Math.max(d, Math.hypot(v[0] - F[i - 1].p[k][0], v[1] - F[i - 1].p[k][1])); }); sp.push({ i, d, v: d / Math.max(1, F[i].t - F[i - 1].t), tag: F[i].tag }); });
  // hunts: a valley in the speed (px per 16.7 ms, from px/ms so the frame-time jitter does not count) after which it climbs again by
  // >= 25 % of the move's peak (and >= 0.5 px): stop-and-go. One ease-in / ease-out glide has none.
  const RF = sp.filter(s => s.tag === 'reframe'); let jerk = 0, rm12 = 0; RF.forEach((s, j) => { if (j) jerk = Math.max(jerk, Math.abs(s.v - RF[j - 1].v) * 16.667); if (j < 12 && s.d > 1) rm12++; });
  const s0 = RF.find(s => s.d > 0.3), kick = s0 ? +(s0.v * 16.667).toFixed(2) : 0;   // the first moving frame: a move that starts at full speed = a kick
  const V = sp.map(s => s.v * 16.667), gp = Math.max(0, ...V), thr = Math.max(0.25 * gp, 0.5); let hunts = 0, mx = 0, mxf = 0, mv = 0, pre = 0, val = Infinity;
  sp.forEach((s, j) => { mx = Math.max(mx, V[j]); mxf = Math.max(mxf, s.d); if (s.d > 0.3) mv++; if (s.d < 0.05) return;
    if (gp >= 2 && val < 0.7 * pre && V[j] - val >= thr) { hunts++; pre = V[j]; val = Infinity; }   // FIX-1208/1209: a reframe under 2 px a frame is no glide to judge
    else if (V[j] > pre && val === Infinity) pre = V[j];
    else if (V[j] > pre) { pre = V[j]; val = Infinity; }
    else val = Math.min(val, V[j]); });
  const last = sp.findIndex((s, j) => j > 0 && sp.slice(j).every(t => t.d < 0.05)); const id3 = sp.filter(s => s.tag === 'idle3');
  return { hunts, jerk: +jerk.toFixed(2), kick, rm12, max: +mx.toFixed(2), maxFrame: +mxf.toFixed(2), moving: mv, settled: last >= 0, idle3: +Math.max(0, ...id3.map(s => s.d)).toFixed(3) }; };
const a = cj(LVS, {}, 'new');
Object.keys(a).forEach(k => { const r = an(a[k].F); item('G1-' + k, 'one glide: no hunt, jerk <= 2, starts <= 2.5 px, <= 10 px a frame, settles, still after', r.hunts === 0 && r.jerk <= 2 && r.kick <= 2.5 && r.max <= 10 && r.settled && r.idle3 < 0.05 && !a[k].errs.length, JSON.stringify(r)); });
const o = cj('3', { Q: '&fx1205=0&fx1208=0&fx1209=0' }, 'old');
{ const r = an(o.L3.F); item('A-L3', '?fx1205=0: the old reframe hunts, jerks (> 2) or starts at speed (> 2.5 px, the G1 limit)', r.hunts >= 1 || r.jerk > 2 || r.kick > 2.5, JSON.stringify(r)); }
const h = cj('9', { HZ: '120' }, 'hz120');
{ const r = an(h.L9.F); item('R1-L9', '120 Hz: no hunt, jerk <= 2, <= 10 px a 16.7 ms', r.hunts === 0 && r.jerk <= 2 && r.max <= 10, JSON.stringify(r)); }
const m = cj('9', { RM: '1' }, 'rm');
{ const r = an(m.L9.F); item('M1-L9', 'Reduce Motion: the reframe is a cut (<= 2 of its first 12 frames move > 1 px)', r.rm12 <= 2, JSON.stringify(r)); }
const f = R.filter(r => !r.ok).length;
fs.writeFileSync(path.join(OUT, 'check-fix1205.json'), JSON.stringify(R, null, 1));
console.log(`\n${R.length - f} PASS / ${f} FAIL`); process.exit(f ? 1 : 0);
