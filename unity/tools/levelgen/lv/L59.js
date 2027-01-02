// U-301 L59 Red Cellar (NORMAL; played at position 58 since 01/01 noon; lesson L5 "the order of the blasts"). A 62 m office slab across the
// back, a low store running forward from its foot with a row of red drums down its open ground storey and on into the slab's own, an annex
// beside it. The drums bring the store down one after another like a fuse, and the last one stands just inside the slab's open front; that is not
// enough for the slab, whose own piers are thick (six bombs each): two of them must go. Unity 02/01: with drums against slimmer piers the first cheap wave won the level. The store's posts stay thin
// (one bomb each): with thicker posts the drum row no longer brings the store down.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 35;
const DR = [5.6, 3.4, 1.1, -1.1, -3.4, -5.6].map(z => [-1.35, z]).concat([[-0.3, -7.7]]);   // along the back wall of the store, two drums to each post, out of its open end, and one just inside the office's open front
const W1 = [].concat(sel('C:z+', 0, 0, 1), sel('K:x+', 0, 0, 2), sel('K:x+', 0, 1, 2)), W2 = [].concat(sel('T:z+', 0, 1, 6), sel('T:z+', 0, 2, 6));
module.exports = {
  name: 'Red Cellar', bp: 'U59', slot: 59, tier: 'N', f: 9, kind: 'scene', hero: 'T,C,K', heroId: 'U-U59', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.6, shove: 5, shoveAll: 1, pierTnt: 5.6 }, C: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 1.3 }, K: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 1.8 } }, sf: [],
  pattern: 'ground, concrete and red drums, normal: a tall office slab, a low store with a row of red drums leading to its foot, an annex; the drums go off in a row like a fuse',
  parts: [
    { id: 'T', kind: 'g7uOffice59', x: 1.0, z: -9.2, hx: 6.2, hz: 4.2, gh: 6.6, sh: 8.7, ns: 6, nx: 3, pw: 2.7, open: ['z+'], bg: 591 },
    { id: 'C', kind: 'g7uCellar59', x: 3.65, z: 2.8, hx: 3.3, hz: 7.3, gh: 5.2, fh: 4.9, up: 2, nz: 4, pw: 1.1, open: ['x+', 'z+', 'z-'], drums: DR, dd: 1.45, dh: 1.9, lane: -1.35, bg: 594 },
    { id: 'K', kind: 'g7uAnnex59', x: -10.4, z: 5.2, hx: 3.5, hz: 4.9, gh: 5.4, fh: 4.9, up: 3, nx: 2, nz: 3, pw: 2.1, split: [1, 2], bg: 597 }
  ],
  kits: ['K59-cellar.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Red drums burn in a row!', ftip: 'Light the red row first.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['C', 'K'], other: true, wrong: ['T'], occInfo: 'L59: the slab\'s front foot hides behind the store by design (the drums lead to it)', multi: { w1min: 30, w1max: 84 } }
};
