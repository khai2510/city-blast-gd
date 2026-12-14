// E18 "Department Store" (easy pack 4, Normal, Mac 14/12). Lesson: take the ground floor, the rest follows.
// Kit g7store + g7shop (pipeline7/engine.js, g7 EASY 4). One axis (x): the three-storey store in the middle on a glass shop floor,
// a narrow brick shop house each side, the same gap, fronts in line. Bombs on the upper floors only chip the walls; two neighbouring
// ground-floor piers lean the whole store that way and it comes down whole; the shops take one easy blast each.
// Elements: brick, concrete, glass, steps.
import { writeFileSync } from 'node:fs';
const E = (k, d) => process.env[k] != null ? +process.env[k] : d;
const T = (sel, f, i) => ['tnt', sel, f || 0, i || 0];
const SX = E('SX', 6.2), HX = 2.2, G = E('G', 1.4), sx = +(SX + G + HX).toFixed(2);
const lvl = {
  name: 'Department Store', bp: 'E18', tier: 'N', f: 7, kind: 'scene', hero: 'A', heroId: 'G7-E18', teaches: 'ground-floor',
  target: E('TGT', 0.9), yaw: E('YAW', 0.12), d: 1, fillMax: 0.73,
  sf: [], pattern: 'legs: a three-storey store on a glass shop floor; two neighbouring ground piers lean it over whole; a shop house each side',
  parts: [
    { id: 'A', kind: 'g7store', x: 0, z: 0, hx: SX, hz: 4.4, n: E('NS', 3), h0: 4.6, h1: 3.6, hold: E('HOLD', 1.5), bg: 95 },
    { id: 'B', kind: 'g7shop', x: -sx, z: 0, hx: HX, hz: 3.4, bg: 96, col: 0xC9714E, awA: 0x3F8F5A },
    { id: 'C', kind: 'g7shop', x: sx, z: 0, hx: HX, hz: 3.4, bg: 97, col: 0xD9A35C, awA: 0xD8442E }
  ],
  tanks: [],
  charges: { tnt: 40 },
  tip: '',
  ftip: 'Take the ground floor. The rest follows.',
  sol: [T('A:z+', 0, 0), T('A:z+', 0, 1), T('B:z+', 0, 0), T('C:z+', 0, 0)]
};
lvl.tntStart = E('TNT', 12);
writeFileSync(new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok E18 shops at ±' + sx);
