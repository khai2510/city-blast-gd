// L70s Archway Tower (U-301, BOSS, a spare for the play positions 60 / 70 / 80; build it with V70=s bash lv.sh 70 ...; L70.js keeps Crown Court).
// Lesson L6 "stack on the hard spot", on two sides: a steel tower that holds well over half of the weight stands astride an archway. One banded steel pier stands at the
// front of each side of the arch, stone behind them: both front piers have to go, then the tower lies down over the empty square. A stepped terrace of three houses runs
// along the back of the square, behind the tower and clear of every way it can fall; the house on slim pale piers goes with two bombs, the others want a stack.
'use strict';
const E = (k, d) => +(process.env[k + '70'] || d), N = E('N', 30), KT = E('KT', 3), KP = E('KP', 3.7), KS = E('KS', 1.8), RK = E('RK', 8), TX = E('TX', 5.5), TZ = E('TZ', -7.5), SX = E('SX', -7.3), SV = E('SV', 1.5);
const t = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const pal = { col: 0xEDE2CB, colD: 0xB9A888, band: 0x9C3F5E, bandD: 0x7A2F49, glass: 0x4A2F4C, glassL: 0x6B4768, pan: 0xE3D7C0, panD: 0xB8AA90, iron: 0x4A3040, top: 0x9C3F5E };
const low = (id, z, seed, o) => Object.assign({ id, kind: 'g7uKeep', dress: 'clay', x: SX, z, hx: 2.45, foot: 2.75, fs: 1, ns: 3, nn: 2, gh: 5.2, pw: 1.7, seed, pal, bg: 7042 + seed }, o);
const Z = [-6.6, 2.3, 11.2], w1 = t('T:x+', 0, 4).concat(t('T:x+', 1, 4)), w2 = [].concat(t('P:x+', 0, 4), t('Q:x+', 0, 4), t('R:x+', 0, 2));
const thick = { preset: 'weak', pierTnt: KP, shove: 2.5, force: true };
module.exports = {
  name: 'Archway Tower', bp: 'U70', slot: 70, tier: 'B', hard: true, boss: true, f: 9, kind: 'scene', hero: 'T', heroId: 'U-U70', teaches: 'L6',
  target: 0.85, yaw: 0, d: 1, kits: ['KT-keep.js', 'K70-arch.js'],
  base: { T: { preset: 'stiff-tip', reach: E('RC', 2.6), shove: SV, pierTnt: KT, hold: 2.5, force: true }, P: thick, Q: thick, R: { preset: 'weak', pierTnt: KS, shove: 2.5, force: true } }, sf: [],
  pattern: 'ground, ivory steel and plum glass, boss: one framed tower astride an archway, a stepped terrace of three houses along one side behind it; one front pier on each side of the arch, then a stack per house',
  parts: [{ id: 'T', kind: 'g7uArch70', x: TX, z: TZ, hx: 4.5, hz: 5.7, pt: KT, rk: RK, wall: [[SX - TX, (Z[0] + Z[1])/2 - TZ, 0.5, 4.2], [SX - TX, (Z[1] + Z[2])/2 - TZ, 0.5, 4.2]], bg: 7041 },
    low('P', Z[0], 1, { ns: 4 }), low('Q', Z[1], 2), low('R', Z[2], 3, { slim: 1, pw: 0.95, hs: 4.6 })],
  charges: { tnt: N }, tntStart: N, tip: '', dud: 'Both sides of the arch!', ftip: 'Stack on both arch piers.',
  sol: w1.concat(w2), solW: [w1, w2], pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T', 'P', 'Q', 'R'], other: true, wrong: ['T', 'P', 'Q', 'R'], multi: { w1min: 50, w1max: 84, extra: [] } }
};
