// U-301 L58 Paper District (NORMAL since 01/01 noon, before that REST; played at position 55). Eleven slim brick printing houses in three
// even terraces of 3, 5 and 3 that run as diagonals across the opening view; the terraces step down toward the player and the middle house is
// a storey taller. Two lost feet side by side tip the whole terrace toward that side, house after house, like books off a shelf, and it lands
// on the next one. Where two houses meet, two feet stand 1.6 m apart: two bombs on each bring the terrace down. The middle terrace carries the
// most, so its feet are the thickest (1.6 m, the others 1.45 m): there one stack on a single foot is not enough.
// Wave 2 of the solution uses three bombs a foot: with two, the front terrace once stayed up after the middle one had come down (57 %).
const STK = 35, D = 5.0, X = 10.8;
const A = 0xB65C44, B = 0xC9835A, E = 0x9C4B3C, G = 0xD3A06B;
const h = (col, sign, roof, o) => Object.assign({ col: col, sign: sign, roof: roof }, o);
const row = (id, x, list, o) => Object.assign({ id: id, kind: 'g7uPaper58', x: x, z: 0, h: 2.42, gh: 4.5, fh: 5.2, up: 3, pw: 1.45, front: 'x+', list: list.map((q, k) => Object.assign({ dx: k % 2 ? 0.2 : -0.2, dz: (k - (list.length - 1)/2)*D }, q)) }, o);
const seam = (s, i, k) => [].concat(...Array.from({ length: k }, () => [['tnt', s, 0, i], ['tnt', s, 0, i + 1]]));   // k bombs on each of the two feet where two houses meet
const W1 = [].concat(seam('B:x+', 1, 2), seam('M:x+', 3, 2)), W2 = seam('F:x+', 1, 3);
module.exports = {
  name: 'Paper District', bp: 'U58', slot: 58, tier: 'N', f: 9, kind: 'scene', hero: 'B,M,F', heroId: 'U-U58', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'stiff-tip', reach: 2.6, shove: 2.5, hold: 0, pierTnt: 2.9 }, M: { preset: 'stiff-tip', reach: 2.6, shove: 2.5, hold: 0, pierTnt: 3.4 } }, sf: [],
  pattern: 'ground, brick, normal: eleven slim printing houses in three even terraces, the middle one a storey taller; a terrace tips over its rear feet onto the next one',
  parts: [
    row('B', -X, [h(E, 0, 1), h(B, 1, 0), h(E, 2, 1)], { fh: 5.7, bg: 581 }),
    row('M', 0, [h(B, 2, 2), h(A, 3, 0), h(G, 0, 2, { up: 4 }), h(A, 1, 0), h(B, 3, 2)], { pw: 1.9, h: 3.0, bg: 583 }),
    row('F', X, [h(E, 1, 0, { bales: 1 }), h(G, 2, 1, { bales: 1 }), h(E, 3, 0, { bales: 1 })], { gh: 5.0, fh: 6.5, up: 2, bg: 585 })
  ],
  kits: ['K58-paper.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Take two feet side by side!', ftip: 'Hit where two houses meet.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['B', 'M', 'F'], other: true, occInfo: 'L58: the front terrace hides feet behind it at the opening (turn the view)', multi: { w1min: 30, w1max: 84 } }
};
