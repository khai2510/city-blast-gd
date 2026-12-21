// U-112 (Khai 20/12 15:2x): trial variants of a level. build.js takes them with VARIANT=<name>: the slot keeps its number in the web game,
// so check.js / spread.js / export-levels.js run on it as usual (export with EXPORT_OUT, not over Lxx.json).
// U-127a (Khai 21/12, "tạm ok" = into the game): U14v2 below IS slot 14 now (levels.js takes it from here, exported as L14.json).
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

// VARIANTS: name -> { slot: level }; levels.js adds L14v1 (build.js loads levels.js first)
module.exports = { U14v2, VARIANTS: {} };
