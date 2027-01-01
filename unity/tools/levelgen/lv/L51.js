// U-301 L51 Lantern Street (NORMAL since 01/01 noon, before that REST after the boss). Ten old town houses in two facing rows
// of five: a pair, a tall single on the axis, a pair.
// Brick shop storeys carry timber-framed storeys; a pair shares its party wall and falls as one, the two tall singles face each other.
const h = (id, x, z, st, o) => Object.assign({ id: id, kind: 'g7uLantern51', x: x, z: z, hz: 2.3, st: st, rh: 4.2, gh: 4.6, fh: 3.9, pw: 1.45 }, o);
const pair = (id, x, z, st, cols, roof, bg) => h(id, x, z, st, { n: 2, hx: 4.2, up: 2, cols: cols, roof: roof, bg: bg });
const tall = (id, x, z, st, col, roof, bg) => h(id, x, z, st, { n: 1, hx: 2.3, up: 3, fh: 4.2, rh: 4.8, cols: [col], roof: [roof], bg: bg, lan: [[14.6, 4.9, 2], [10.4, 4.9, 1]], street: [27.4, 4.9] });
const on = (s, i, k) => Array.from({ length: k }, () => ['tnt', s, 0, i]);
const W1 = [].concat(on('A2:z+', 0, 3), on('B2:z-', 0, 3), on('A1:z+', 1, 3), on('B3:z+', 1, 3)), W2 = [].concat(on('A3:z+', 1, 3), on('B1:z+', 1, 3));
const T = 0x8E4636, S = 0x55606E;
module.exports = {
  name: 'Lantern Street', bp: 'U51', slot: 51, tier: 'N', f: 9, kind: 'scene', hero: 'A1,A2,A3,B1,B2,B3', heroId: 'U-U51', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  // Build 01/01 10:0x (Unity): with weak-tip's hold 2.5 the far (back) pier line of a PAIR holds the 8.4 m two-house body up as a
  // cantilever after the street piers go: the solution (1 TNT per building) scored 37.5 % 3/3, A2 / B2 down, all four pairs standing
  // on their back piers. hold 0 on the pairs (the far line crushes at 0.7 s, the 'weak' preset's value) -> 99.1-100 % 3/3, every pair tips.
  // Normal version (01/01 afternoon, web): with thicker piers the tall singles stood on their back piers too, so hold 0 is for every building.
  // One rule for the whole street: three bombs on one pier (1.45 m) bring the building down.
  base: { '*': { preset: 'weak-tip', shove: 1.5, hold: 0, pierTnt: 2.8 } }, sf: [],
  pattern: 'ground, brick and timber, normal: ten town houses in two facing rows, pairs with a party wall and a tall single in the middle of each row',
  parts: [
    pair('A1', -9.5, -7.2, 1, [0xF2E3C6, 0xD98C5F], [T, S], 511), tall('A2', 0, -7.2, 1, 0xF0D48A, T, 512), pair('A3', 9.5, -7.2, 1, [0xC9D2B4, 0xF2E3C6], [S, T], 513),
    pair('B1', -9.5, 7.2, -1, [0xE9C9A0, 0xC9D2B4], [S, T], 514), tall('B2', 0, 7.2, -1, 0xE6B596, S, 515), pair('B3', 9.5, 7.2, -1, [0xD98C5F, 0xF0D48A], [T, S], 516)
  ],
  kits: ['K51-lantern.js'],
  charges: { tnt: 36 }, tntStart: 36,
  tip: '', dud: 'One bomb only cracks a pier!', ftip: 'Stack bombs on one pier.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A1', 'A2', 'A3', 'B1', 'B2', 'B3'], other: true, occInfo: 'L51: the two rows hide each other\'s street side at some angles (turn the view)', multi: { w1min: 30, w1max: 84 } }
};
