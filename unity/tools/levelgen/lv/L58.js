// U-301 L58 Paper District (NORMAL since 01/01 noon, before that REST; played at position 55). Twelve slim brick printing houses in four short
// terraces of three: two in one block, two in the next, the blocks side by side and half a street out of line. Two lost feet side by side tip a
// terrace toward that side, house after house, like books off a shelf, and stops short of the other one of its block; the block next door falls the
// same way but out of reach, so it has to be paid for too. Where two houses meet, two thick feet stand 1.6 m apart: three bombs on each of them (with thinner feet Unity felled a terrace with 3, and three of the four with 11).
// Two blocks since 02/01: as one chain of three terraces Unity won with 11 bombs in one blast.
const STK = 35, D = 5.0;
const A = 0xB65C44, B = 0xC9835A, E = 0x9C4B3C, G = 0xD3A06B;
const h = (col, sign, roof, o) => Object.assign({ col: col, sign: sign, roof: roof }, o);
const row = (id, x, z, list, o) => Object.assign({ id: id, kind: 'g7uPaper58', x: x, z: z, h: 2.5, gh: 4.5, fh: 5.2, up: 3, pw: 1.7, front: 'x+', list: list.map((q, k) => Object.assign({ dx: k % 2 ? 0.2 : -0.2, dz: (k - (list.length - 1)/2)*D }, q)) }, o);
const seam = (s, i, k) => [].concat(...Array.from({ length: k }, () => [['tnt', s, 0, i], ['tnt', s, 0, i + 1]]));   // k bombs on each of the two feet where two houses meet
const W1 = [].concat(seam('C:x+', 1, 3), seam('F:x+', 1, 3)), W2 = [].concat(seam('B:x-', 1, 3), seam('E:x-', 1, 3));
module.exports = {
  name: 'Paper District', bp: 'U58', slot: 58, tier: 'N', f: 9, kind: 'scene', hero: 'B,C,E,F', heroId: 'U-U58', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'stiff-tip', reach: 2.6, shove: 2.5, shoveAll: 1, hold: 0, pierTnt: 4.4 } }, sf: [],
  pattern: 'ground, brick, normal: twelve slim printing houses in four short terraces, two to a block, the two blocks side by side; a terrace tips over its feet onto the other one of its block, the other block needs its own',
  parts: [
    row('B', -3.2, -8.6, [h(E, 0, 1), h(B, 1, 0), h(E, 2, 1)], { bg: 581 }),
    row('C', -13.2, -8.6, [h(G, 2, 2), h(A, 3, 0), h(B, 0, 2)], { fh: 5.5, bg: 584 }),
    row('E', 13.2, 8.6, [h(B, 1, 0, { bales: 1 }), h(G, 2, 1, { bales: 1 }), h(E, 3, 0, { bales: 1 })], { fh: 5.5, bg: 587 }),
    row('F', 3.2, 8.6, [h(A, 0, 2), h(E, 1, 0), h(G, 3, 2)], { bg: 590 })
  ],
  kits: ['K58-paper.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Take two feet side by side!', ftip: 'Hit where two houses meet.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 23 },
  u42: { legs: ['B', 'C', 'E', 'F'], other: true, occInfo: 'L58: the front terrace hides feet behind it at the opening (turn the view)', multi: { w1min: 30, w1max: 84 } }
};
