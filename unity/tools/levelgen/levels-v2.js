// U-112 (Khai 20/12 15:2x): trial variants of a level. build.js takes them with VARIANT=<name>: the slot keeps its number in the web game,
// so check.js / spread.js / export-levels.js run on it as usual (export with EXPORT_OUT, not over Lxx.json).
// U-207 (23/12): slot 14 = U14v4 below (V one storey taller, two mirrored streets). Way back to v3: VARIANT=L14v3. U-127b (22/12): U14v3 (four houses, thin piers at the back). U14v2 (U-127a, 21/12): VARIANT=L14v2.
// Way back to the old dome: VARIANT=L14v1 (U14 in levels.js), or L14.json from git before U-127a.
'use strict';

// L14-v2 Dome Opera, "strength you can see" (QUEUE U-112). The v1 dome stood on 8 brick piers with a hidden hp of 798 (pierTnt 4: four TNT
// on one plain-looking pier) over hidden cores with hp x8 and decks x4. v2: no hidden hp anywhere (pierTnt, chp, deck multiplier all off):
//  - V stands on 4 corner pier CLUSTERS of 3 x 3 plain brick columns 1.3 m (a 3.9 m pier: thick, and you can count its bricks); one TNT on a
//    cluster face kills the two near rows (within ~2.5 m, the TNT falloff on hp 70), the back row stands -> 2 TNT per cluster (stacked in one
//    wave, or one more after you see what is left). Base rule "none": physics decides when the dome goes (two clusters of one face gone).
//  - 4 brick rows N / E / S / W round V in a pinwheel (each 18.1 x 5 m, 10 m high, 0.3 m off V's face, running 5.3 m past one corner):
//    the camera always looks along a diagonal and sees TWO faces of every corner cluster, so a house per corner can not hide one; a house
//    per face, longer than the face, hides both clusters of that face (and the arch between them) from both cameras that see that face.
//    Clear one row -> the two clusters behind it show -> 2 + 2 TNT -> the dome tips that way (web: over the two rows at its sides). The
//    two far clusters stay as 8 m stubs (physics, no clean-up rule) with the last row: blast again (2 + 2 + the row).
// Lesson (not told): look where the pier is thick, clear what hides it first, blast again.
const W1 = [['tnt', 'E:x+', 0, 1], ['tnt', 'E:x+', 0, 3]];
const W2 = [['tnt', 'V:x+', 0, 1], ['tnt', 'V:x+', 0, 1], ['tnt', 'V:x+', 0, 4], ['tnt', 'V:x+', 0, 4]];
const W3 = [['tnt', 'V:x-', 0, 1], ['tnt', 'V:x-', 0, 1], ['tnt', 'V:x-', 0, 4], ['tnt', 'V:x-', 0, 4], ['tnt', 'W:x-', 0, 1], ['tnt', 'W:x-', 0, 3]];
const RC = { tw: 0xDEC89E, rc: 0x4A586A, rcD: 0x3A4656 };
// V centre (0, 0), hx = hz = 6.5; a row: depth 5 (hx or hz 2.5), 0.3 m off the face, from -6.3 to +11.8 along its face (pinwheel)
const U14v2 = {
  name: 'Dome Opera', bp: 'U14', slot: 14, tier: 'H', f: 9, kind: 'scene', hero: 'V,N,E,S,W', heroId: 'U-U14', teaches: 'stack',
  target: 0.85, yaw: 0, d: 1,
  base: { V: { preset: 'none' }, '*': { preset: 'weak-tip', shove: 1.5 } },
  sf: [],
  pattern: 'ground, brick, many bombs, hard: an opera house, a copper dome on four thick corner piers of plain brick, a row of brick houses hiding each face; clear a row, then stack TNT on the two thick piers behind it',
  parts: [
    { id: 'V', kind: 'g7uDomeOpera', x: 0, z: 0, hx: 6.5, hz: 6.5, cl: 3, cs: 1.3, chp: 1, dkK: 1, bg0: 191 },
    Object.assign({ id: 'N', kind: 'g7uBrickHouse', x: 2.75, z: 9.3, hx: 9.05, hz: 2.5, nx: 5, nz: 2, fh: 5.0, ns: 2, flat: 1, bg: 193 }, RC),
    Object.assign({ id: 'E', kind: 'g7uBrickHouse', x: 9.3, z: -2.75, hx: 2.5, hz: 9.05, nx: 2, nz: 5, fh: 5.0, ns: 2, flat: 1, bg: 194 }, RC),
    Object.assign({ id: 'S', kind: 'g7uBrickHouse', x: -2.75, z: -9.3, hx: 9.05, hz: 2.5, nx: 5, nz: 2, fh: 5.0, ns: 2, flat: 1, bg: 195 }, RC),
    Object.assign({ id: 'W', kind: 'g7uBrickHouse', x: -9.3, z: 2.75, hx: 2.5, hz: 9.05, nx: 2, nz: 5, fh: 5.0, ns: 2, flat: 1, bg: 196 }, RC)
  ],
  charges: { tnt: 20 }, tntStart: 20,
  tip: '', dud: 'Not yet. Stack them under one side!',
  ftip: 'Stack TNT under one side of the dome.',
  // E:x+ floor 0 = row E's outer piers, z descending ([0] +z end ... [4] -z end); V:x+ floor 0 = the x+ bricks of the two x+ clusters,
  // z descending: [0..2] cluster (+x, +z), [3..5] cluster (+x, -z), [1] / [4] = the middle brick of each. sol = all waves (Unity P bench)
  sol: W1.concat(W2, W3), solW: [W1, W2, W3],
  pad: { dx: 0, dz: 0, r: 18 },
  // multi: wave 1 = clear a row (the dome stands); the whole visible stock on the two rows the opening camera shows in one blast stays < 85
  u42: { legs: ['V'], wrong: ['N', 'E', 'S', 'W'], other: true, multi: { w1min: 0, w1max: 30, extra: [['tnt', 'N:z+', 0, 0], ['tnt', 'N:z+', 0, 2], ['tnt', 'N:z+', 0, 4], ['tnt', 'E:x+', 0, 0], ['tnt', 'E:x+', 0, 2], ['tnt', 'E:x+', 0, 4]] }, occInfo: 'L14v2: every V cluster hidden behind the row on its face (by design)' }
};

// U-127b (Lead 22/12): v3 = the same opera house V, but FOUR separate houses round it (own shape and colour) instead of the pinwheel rows.
// The opening camera looks at the (+x, +z) corner. K (near corner), N (left) and E (right) are the thick, tall ones (two storeys, a grid of
// 4 x 4 piers, preset none = they stand until really cut) and hide V's piers from there. Turn the camera a quarter or a half: nothing covers
// the x- side of V, where the rear cluster is only 2 x 2 bricks and the left one 3 x 3 (the near one is 4 x 4): thin = weak, and you see it.
// W behind is one low storey. Spreading TNT on the front costs nearly the whole stock; 8-9 TNT on the bare side drop the dome in 1-3 waves.
// No hidden hp. gh 7 / fh 5.5: V's bricks and the houses' piers read as one ground row. Measured: reports/research-20261222-u127b.md.
const HZ = (id, x, z, hx, hz, nx, nz, ns, pw, bg, o) => Object.assign({ id, kind: 'g7uBrickHouse', x, z, hx, hz, nx, nz, fh: 5.5, ns, pw, bg }, o);
// V:x- floor 0, z descending: [0..2] = the left cluster (-x, +z), [3..4] = the thin rear cluster (-x, -z)
const X1 = [['tnt', 'V:x-', 0, 0], ['tnt', 'V:x-', 0, 1], ['tnt', 'V:x-', 0, 2], ['tnt', 'V:x-', 0, 3], ['tnt', 'V:x-', 0, 4], ['tnt', 'V:z-', 0, 0], ['tnt', 'V:z-', 0, 2], ['tnt', 'W:x+', 0, 1]];
const X2 = [['tnt', 'N:z+', 0, 0], ['tnt', 'N:z+', 0, 2], ['tnt', 'N:z-', 0, 1], ['tnt', 'N:z-', 0, 3], ['tnt', 'E:x+', 0, 0], ['tnt', 'E:x+', 0, 2], ['tnt', 'E:x-', 0, 1], ['tnt', 'E:x-', 0, 3], ['tnt', 'K:x+', 0, 0], ['tnt', 'K:x+', 0, 2], ['tnt', 'K:x-', 0, 1], ['tnt', 'K:x-', 0, 3]];
const U14v3 = Object.assign({}, U14v2, {
  hero: 'V,K,N,E,W',
  base: { V: { preset: 'none' }, K: { preset: 'none' }, N: { preset: 'none' }, E: { preset: 'none' }, '*': { preset: 'weak-tip', shove: 1.5 } },
  pattern: 'ground, brick, many bombs, hard: an opera house, a copper dome on four corner piers of plain brick, two thin ones at the back; three thick houses hide the piers from the front, one long low house stands behind: turn, find the bare thin piers, stack TNT there',
  parts: [
    { id: 'V', kind: 'g7uDomeOpera', x: 0, z: 0, hx: 6.5, hz: 6.5, gh: 7, cl: 3, cs: 1.3, clo: [[-1, -1], [-1, 1], [1, -1], [1, 1]], clc: [2, 3, 3, 4], chp: 1, dkK: 1, bg0: 191 },
    HZ('K', 9.8, 9.8, 2.9, 2.9, 4, 4, 2, 1.0, 193, { flat: 1, tw: 0x3F7396, tp: 0x2F5876 }),
    HZ('N', -2.0, 10.8, 4.3, 2.7, 4, 4, 2, 1.0, 194, { tw: 0xB84E38, tp: 0x9A3F2D, rc: 0x4A586A, rcD: 0x3A4656, rh: 1.2 }),
    HZ('E', 10.8, -2.0, 2.7, 4.3, 4, 4, 2, 1.0, 195, { tw: 0x5E8F6A, tp: 0x4A7355, rc: 0x7A4A32, rcD: 0x653C28, rh: 1.2, awn: 0xC63E30 }),
    HZ('W', -3.4, -12.2, 6.0, 4.2, 6, 4, 1, 1.3, 196, { flat: 1, tw: 0xF0DDB0, tp: 0xD8BE88 })
  ],
  charges: { tnt: 20 }, tntStart: 20,
  pad: { dx: 0, dz: 0, r: 19 },
  ftip: 'Turn the camera. Some piers are thinner.',
  sol: X2.concat(X1), solW: [X2, X1],   // clear the three front houses (12), then the bare side of V and the right cluster (8)
  u42: { legs: ['V'], wrong: ['K', 'N', 'E', 'W'], other: true, multi: { w1min: 5, w1max: 50, extra: [] }, occInfo: 'L14v3: V clusters hidden from the opening view, bare from the x- side (by design)' }
});

// U-207 (Khai 22/12 22h, TestFlight 103): v4 = v3's opera house one body storey taller (nb 3: the drum and dome ride 5.5 m higher, to
// ~52 m) and the four houses in an ordered layout instead of three in front + one odd one behind. Two streets along V's two front faces
// (z+ and x+), two houses each, mirrored across the opening camera's diagonal: the inner pair N / E (pitched roofs) flank the front
// corner, the outer pair W / K (flat roofs) run on toward V's side corners. The front corner is an open plaza: the thick near cluster
// (4 x 4) shows between N and E; the side clusters sit half behind the streets; the back of V stays bare (the thin 2 x 2 cluster, as v3).
// Every house shows from the opening corner. Lesson unchanged (not told): the piers you see first are the thick ones; turn, find the thin.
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

// VARIANTS: name -> { slot: level }; levels.js adds L14v1 (build.js loads levels.js first)
module.exports = { U14v2, U14v3, U14v4, VARIANTS: { L14v2: { 14: U14v2 }, L14v3: { 14: U14v3 }, L14v4: { 14: U14v4 } } };
