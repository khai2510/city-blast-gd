// U-207 (23/12 PREP 160): L14 Dome Opera v4 / v5 in their own file. levels.js puts U14v5 in slot 14 (its last line); levels-v2.js keeps
// v2 / v3 unchanged (ws-unity reverted v4 there, eda47988: a separate file merges cleanly). Way back: VARIANT=L14v4 (v4), VARIANT=L14v3 (v3).
'use strict';
const V2 = require('./levels-v2.js'), U14v3 = V2.U14v3;
const HZ = (id, x, z, hx, hz, nx, nz, ns, pw, bg, o) => Object.assign({ id, kind: 'g7uBrickHouse', x, z, hx, hz, nx, nz, fh: 5.5, ns, pw, bg }, o);

// U-207 (Khai 22/12 22h, TestFlight 103): v4 = v3's opera house one body storey taller (nb 3: the drum and dome ride 5.5 m higher, to
// ~52 m) and the four houses in an ordered layout instead of three in front + one odd one behind. Two streets along V's two front faces
// (z+ and x+), two houses each, mirrored across the opening camera's diagonal: the inner pair N / E (pitched roofs) flank the front
// corner, the outer pair W / K (flat roofs) run on toward V's side corners. The front corner is an open plaza: the thick near cluster
// (4 x 4) shows between N and E; the side clusters sit half behind the streets; the back of V stays bare (the thin 2 x 2 cluster, as v3).
// Every house shows from the opening corner. Lesson unchanged (not told): the piers you see first are the thick ones; turn, find the thin.
// (Same as levels-v2.js U14v4 at 47c17bd8.)
const S1 = [['tnt', 'V:x-', 0, 0], ['tnt', 'V:x-', 0, 1], ['tnt', 'V:x-', 0, 2], ['tnt', 'V:x-', 0, 3], ['tnt', 'V:x-', 0, 4], ['tnt', 'V:z-', 0, 0], ['tnt', 'V:z-', 0, 1], ['tnt', 'V:z-', 0, 2]];
const S2 = [['tnt', 'N:z+', 0, 0], ['tnt', 'N:z+', 0, 2], ['tnt', 'N:z-', 0, 1], ['tnt', 'E:x+', 0, 0], ['tnt', 'E:x+', 0, 2], ['tnt', 'E:x-', 0, 1],
  ['tnt', 'W:z+', 0, 1], ['tnt', 'W:z+', 0, 3], ['tnt', 'W:z-', 0, 2], ['tnt', 'K:x+', 0, 1], ['tnt', 'K:x+', 0, 3], ['tnt', 'K:x-', 0, 2]];
const RP = { rc: 0x4A586A, rcD: 0x3A4656, rh: 1.2 };
const U14v4 = Object.assign({}, U14v3, {
  pattern: 'ground, brick, many bombs, hard: an opera house, a copper dome on four corner piers of plain brick, a thin one at the back; two streets of two houses each run along its two front faces, mirrored, an open plaza at the front corner: the piers you see first are the thick ones; turn, find the bare thin piers, stack TNT there',
  base: { V: { preset: 'none' }, K: { preset: 'none' }, N: { preset: 'none' }, E: { preset: 'none' }, W: { preset: 'none' }, '*': { preset: 'weak-tip', shove: 1.5 } },
  parts: [
    Object.assign({}, U14v3.parts[0], { nb: 3, bh: 23.5, dy: 35.5 }),   // v3: nb 2, bh 18, dy 30 (sections of (bh - gh)/nb = 5.5 m)
    HZ('N', 2.4, 11.0, 3.4, 2.7, 4, 3, 2, 1.0, 194, Object.assign({ tw: 0xB84E38, tp: 0x9A3F2D }, RP)),
    HZ('E', 11.0, 2.4, 2.7, 3.4, 3, 4, 2, 1.0, 195, Object.assign({ tw: 0x5E8F6A, tp: 0x4A7355, awn: 0xC63E30 }, RP, { rc: 0x7A4A32, rcD: 0x653C28 })),
    HZ('W', -6.4, 11.0, 3.4, 2.7, 4, 3, 2, 1.0, 196, { flat: 1, tw: 0xF0DDB0, tp: 0xD8BE88 }),
    HZ('K', 11.0, -6.4, 2.7, 3.4, 3, 4, 2, 1.0, 193, { flat: 1, tw: 0x3F7396, tp: 0x2F5876 })
  ],
  sol: S2.concat(S1), solW: [S2, S1],   // clear the four houses (12), then the bare back of V (8)
  u42: { legs: ['V'], wrong: ['K', 'N', 'E', 'W'], other: true, multi: { w1min: 5, w1max: 50, extra: [] }, occInfo: 'L14v4: V side clusters half behind the two streets, the rear cluster behind V from the opening view (by design)' }
});

// U-207 fix (FAIL test-20261223-0615: Unity blind 6/10, Hard wants 3-5/10): v4's taller V dropped from the back with 4-5 TNT on the thin
// rear cluster + one side cluster (Unity 77 % in wave 1; web 4 TNT on V:x- 61.5 %). v5 = v4 with the two SIDE clusters 4 x 4 (were 3 x 3;
// the near one stays 4 x 4, the rear one stays the thin 2 x 2): one TNT kills the two outer rows of a cluster (~2.5 m), stacking more in
// the same wave does not reach the inner two rows (web: 5-8 TNT on the back faces in one blast 6.6 %), so V only goes on a second and
// third blast at the bricks that are left. That costs ~16 TNT on V, so the four houses go back to weak-tip (one TNT each; v4 needed 12):
// the stock goes on the lesson (turn, find the thin back, blast it again), not on the houses. Web: 16 TNT on the two thick front faces
// 27.8 %. Visible strength only (no hidden hp); the arch heads follow the cluster sizes (g7u.js nOfC).
// V:x- floor 0: 6 bricks (the left cluster's outer row + the thin rear cluster's); after a blast the same selector takes what is left.
const H4 = [['tnt', 'N:z+', 0, 0], ['tnt', 'E:x+', 0, 0], ['tnt', 'W:z+', 0, 1], ['tnt', 'K:x+', 0, 1]];
const BX = n => Array.from({ length: n }, (_, i) => ['tnt', 'V:x-', 0, i]);
const U14v5 = Object.assign({}, U14v4, {
  base: { V: { preset: 'none' }, '*': { preset: 'weak-tip', shove: 1.5 } },
  parts: [Object.assign({}, U14v4.parts[0], { clc: [2, 4, 4, 4] })].concat(U14v4.parts.slice(1)),
  pattern: U14v4.pattern + '; the side piers are as thick as the near one: one blast strips the outer bricks, blast again',
  sol: H4.concat(BX(6), BX(4), BX(6)), solW: [H4, BX(6), BX(4), BX(6)],   // one TNT per house, then the back face three times (16)
  u42: { legs: ['V'], wrong: ['K', 'N', 'E', 'W'], other: true, multi: { w1min: 5, w1max: 50, extra: [] }, occInfo: 'L14v5: V side clusters half behind the two streets, the rear cluster behind V from the opening view (by design)' }
});

Object.assign(V2.VARIANTS, { L14v3: { 14: U14v3 }, L14v4: { 14: U14v4 }, L14v5: { 14: U14v5 } });
module.exports = { U14v4, U14v5 };
