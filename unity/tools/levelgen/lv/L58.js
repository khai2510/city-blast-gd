// U-301 L58 Paper District (REST after the hard L57). Eleven slim brick printing houses in three even terraces of 3, 5 and 3 that run as diagonals across the
// opening view; the terraces step down toward the player and the middle house is a storey taller. One lost foot tips the whole terrace toward that side, house
// after house, like books off a shelf, and it lands on the next one.
const STK = 32, D = 5.0, X = 10.8;
const A = 0xB65C44, B = 0xC9835A, E = 0x9C4B3C, G = 0xD3A06B;
const h = (col, sign, roof, o) => Object.assign({ col: col, sign: sign, roof: roof }, o);
const row = (id, x, list, o) => Object.assign({ id: id, kind: 'g7uPaper58', x: x, z: 0, h: 2.42, gh: 4.5, fh: 5.2, up: 3, front: 'x+', list: list.map((q, k) => Object.assign({ dx: k % 2 ? 0.2 : -0.2, dz: (k - (list.length - 1)/2)*D }, q)) }, o);
const W1 = [['tnt', 'B:x+', 0, 0], ['tnt', 'M:x+', 0, 0], ['tnt', 'F:x+', 0, 0]];
module.exports = {
  name: 'Paper District', bp: 'U58', slot: 58, tier: 'R', f: 9, kind: 'scene', hero: 'B,M,F', heroId: 'U-U58', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'weak-tip', shove: 2.5, pierTnt: 1 } }, sf: [],
  pattern: 'ground, brick, rest: eleven slim printing houses in three even terraces, the middle one a storey taller; a terrace tips over its rear feet onto the next one',
  parts: [
    row('B', -X, [h(E, 0, 1), h(B, 1, 0), h(E, 2, 1)], { fh: 5.7, bg: 581 }),
    row('M', 0, [h(B, 2, 2), h(A, 3, 0), h(G, 0, 2, { up: 4 }), h(A, 1, 0), h(B, 3, 2)], { bg: 583 }),
    row('F', X, [h(E, 1, 0, { bales: 1 }), h(G, 2, 1, { bales: 1 }), h(E, 3, 0, { bales: 1 })], { gh: 5.0, fh: 6.5, up: 2, bg: 585 })
  ],
  kits: ['K58-paper.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Slim houses tip easily!', ftip: 'Tip one house onto the next.',
  sol: W1, solW: [W1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['B', 'M', 'F'], other: true, occInfo: 'L58 rest: the front terrace hides feet behind it at the opening (turn the view)' }
};
