// E17 "Ferry Terminal" (easy pack 4, Normal, Mac 14/12). Lesson: red drums blast for free.
// Kit g7ferry + g7booth (pipeline7/engine.js, g7 EASY 4). One axis (x): three timber-and-glass terminal bays on the quay, a ticket
// booth at each end, the same size, the same gap, fronts in line. Red drums stand along the quay edge in front of the two outer bays
// only: one TNT by a drum sets its group off, the group takes the front posts and that bay folds towards the water. The middle bay
// and the booths take their own TNT. Elements: wood, glass, red drums, steps.
import { writeFileSync } from 'node:fs';
const E = (k, d) => process.env[k] != null ? +process.env[k] : d;
const T = (sel, f, i) => ['tnt', sel, f || 0, i || 0];
const N = E('NS', 3), hx = E('HX', 3.4), hz = E('HZ', 4.6), W = N*2*hx + (N - 1)*0.1, BX = 1.8, BG = E('BG', 1.8), bx = +(W/2 + BG + BX).toFixed(2);
const DS = E('DS', 2.0), dz = +(hz + E('DZ', 0.7)).toFixed(2), inner = hx + 0.1 + 0.6;
const tanks = []; for (let x = inner; x <= W/2 - 0.4; x += DS) { tanks.push([+(-x).toFixed(2), dz], [+x.toFixed(2), dz]); }
const lvl = {
  name: 'Ferry Terminal', bp: 'E17', tier: 'N', f: 7, kind: 'scene', hero: 'A', heroId: 'G7-E17', teaches: 'drums',
  target: 0.85, yaw: E('YAW', 0.12), d: 1, fillMax: 0.73,
  hit7: { keys: [], drums: true },
  sf: [], pattern: 'drums: red drums along the quay in front of the two outer terminal bays; one TNT by a drum sets its group off and the bay folds',
  parts: [
    { id: 'A', kind: 'g7ferry', x: 0, z: 0, n: N, hx, hz, ph: E('PH', 6.0), hold: 1.2, bg0: 81 },
    { id: 'B', kind: 'g7booth', x: -bx, z: 0.6, hx: BX, hz: 1.6, h: 3.2, bg: 86, col: 0xF3E7CF, band: 0x2E4A6B, awA: 0x2E4A6B, roof: 0xD8442E },
    { id: 'C', kind: 'g7booth', x: bx, z: 0.6, hx: BX, hz: 1.6, h: 3.2, bg: 87, col: 0xF3E7CF, band: 0x2E4A6B, awA: 0x2E4A6B, roof: 0xD8442E }
  ],
  tanks,
  charges: { tnt: 40 },
  tip: '',
  ftip: 'Red drums blast for free.',
  sol: [T('A:z+', 0, 0), T('A:z+', 0, 8), T('A:z+', 0, 4), T('B:z+', 0, 0), T('C:z+', 0, 0)]
};
lvl.tntStart = E('TNT', 11);
writeFileSync(new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok E17 W', W.toFixed(1), 'booths ±' + bx, tanks.length + ' drums', JSON.stringify(tanks));
