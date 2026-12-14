// E16 "Cinema Palace" (easy pack 4, Normal, Mac 14/12: Khai "3 level dễ, đẩy metrics lên để dễ hơn"). Lesson: it falls to the side you open.
// Kit g7fin + g7cine (pipeline7/engine.js, g7 EASY 4). One axis (x): the Art Deco sign tower in the middle, a picture hall each side,
// the same size, the same gap, fronts in line. Two legs side by side on either side lay the tower across that hall's roof; the hall
// takes a second, easy blast. Elements: concrete, glass, steps (no heavy piece, no blue: fits any slot from 25 on).
import { writeFileSync } from 'node:fs';
const E = (k, d) => process.env[k] != null ? +process.env[k] : d;
const T = (sel, f, i) => ['tnt', sel, f || 0, i || 0];
const FX = E('FX', 2.7), CX = E('CX', 5.0), G = E('G', 2.0), cx = +(FX + G + CX).toFixed(2);
const lvl = {
  name: 'Cinema Palace', bp: 'E16', tier: 'N', f: 7, kind: 'scene', hero: 'A', heroId: 'G7-E16', teaches: 'tip-aim',
  target: E('TGT', 0.85), yaw: E('YAW', 0.12), d: 1, fillMax: 0.73,
  sf: [], pattern: 'tip: an Art Deco sign tower between two picture halls; two legs side by side lay it across a hall roof; the hall takes a second blast',
  parts: [
    { id: 'A', kind: 'g7fin', x: 0, z: 0, hx: FX, n: E('NS', 5), h0: 4.4, h1: 3.4, hold: E('HOLD', 1.5), bg: 91 },
    { id: 'B', kind: 'g7cine', x: -cx, z: 0, hx: CX, hz: 4.2, h: E('CH', 7.0), side: -1, hold: 1.0, bg: 92 },
    { id: 'C', kind: 'g7cine', x: cx, z: 0, hx: CX, hz: 4.2, h: E('CH', 7.0), side: 1, hold: 1.0, bg: 93 }
  ],
  tanks: [],
  charges: { tnt: 40 },
  tip: '',
  ftip: 'It falls toward the side you open.',
  sol: [T('A:x-', 0, 0), T('A:x-', 0, 1)]
};
lvl.tntStart = E('TNT', 20);
writeFileSync(new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok E16 halls at ±' + cx);
