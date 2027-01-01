// L82 Terrace Ministry (U-301, NORMAL): a stepped limestone ministry. The tall middle tower stands on an open loggia above two planted
// terraces; a glass hall fills the corner between them. Lesson L4: break the top first, it falls on the lower step. Spec unity/levels-gd/U82.
'use strict';
const TNT = 28, T = { kind: 'g7uMinistry82', gh: 6, hs: 26, ns: 2, gx: 3, gz: 3, pw: 1.1 };
const w1 = [['tnt', 'C:x+', 20, 0], ['tnt', 'C:x+', 20, 0], ['tnt', 'C:x+', 20, 1], ['tnt', 'C:x+', 20, 1]];
const w2 = [['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 2], ['tnt', 'C:x+', 0, 0], ['tnt', 'C:x+', 0, 0], ['tnt', 'C:x+', 0, 0], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1]];
module.exports = {
  name: 'Terrace Ministry', bp: 'U82', slot: 82, tier: 'N', f: 9, kind: 'scene', hero: 'C', heroId: 'U-U82', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K82-terrace.js'],
  base: { C: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: 1.85 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } }, sf: [],
  pattern: 'ground, concrete and glass, normal: a stepped ministry, the tower on an open loggia above two planted terraces; the tower falls on a terrace and takes it down',
  parts: [
    { id: 'C', kind: 'g7uMinistry82', x: -5.7, z: -5.7, hx: 4.5, hz: 4.5, gh: 8, hs: 60, ns: 4, gx: 3, gz: 3, pw: 1.6, log: { k: 2, y: 28, h: 6.5, dk: 1.5, pw: 1.3, tnt: 2, uh: 4.1 }, crown: 1, bg0: 821 },
    Object.assign({ id: 'A', x: 7.3, z: -5.7, hx: 4.0, hz: 4.5, bg0: 822 }, T), Object.assign({ id: 'B', x: -5.7, z: 7.3, hx: 4.5, hz: 4.0, bg0: 823 }, T),
    { id: 'G', kind: 'g7uGlassHall82', x: 6.6, z: 6.6, hx: 3.4, hz: 3.4, h: 9, bg0: 824 }],
  charges: { tnt: TNT }, tntStart: TNT,
  tip: '', dud: 'Drop the tower on a terrace!', ftip: 'Top first, then the steps.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['C'], other: true, multi: { w1min: 20, w1max: 80 }, occInfo: 'L82: the lesson is the loggia above the terraces' }
};
