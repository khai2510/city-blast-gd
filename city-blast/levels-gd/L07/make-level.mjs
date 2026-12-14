// L07 "Split Ring" (H7, 14/12, from Khai's arena drawing AG02/fig-hero.jpg). See 1-GD-SPEC.md. Kit: g7hoop + rule hoop7, g7gate (engine.js, L07 block).
// Lesson: cut a ring on opposite sides. One gap, or two arches side by side, is bridged; two cuts a third of the way round or more
// split the ring and both halves crush. A ring shrugs off TNT until the ring below has split (read at BLAST): bottom-up, a ring a blast.
import { writeFileSync } from 'node:fs';
const E = process.env, T = +(E.TNT || 20);
const lvl = {
  name: 'Split Ring', bp: 'L07', tier: 'SH', tntStart: T, f: 7, kind: 'scene', hero: 'A', heroId: 'G7-07', teaches: 'cut both sides', target: 0.85, yaw: +(E.YAW || 0.0), d: 1, fillMax: 0.73,
  hoop7: { armor: +(E.HA || 0.97) },
  sf: [], pattern: 'cut a ring on opposite sides: one gap or a pair of arches is bridged; two cuts far apart split the ring; rings go bottom-up, one a blast',
  parts: [
    { id: 'A', kind: 'g7hoop', x: 0, z: 0, bg: 71, one: true },
    { id: 'L', kind: 'g7gate', x: -+(E.GX || 21), z: -+(E.GZ || 9), bg: 72, hx: +(E.GH || 3.4), st: +(E.GS || 3), h0: +(E.H0 || 4.0), h1: +(E.H1 || 3.2) },
    { id: 'R', kind: 'g7gate', x: +(E.GX || 21), z: -+(E.GZ || 9), bg: 73, hx: +(E.GH || 3.4), st: +(E.GS || 3), h0: +(E.H0 || 4.0), h1: +(E.H1 || 3.2) }
  ],
  hoopTest: true,
  tanks: [],
  charges: { tnt: 40 },
  tip: '',
  ftip: 'Cut the ring on both sides.',
  sol: []
};
writeFileSync(new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok', T);
