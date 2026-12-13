// L06 "Sun Steps" (H6, 13/12, Khai picked the step pyramid). See 1-GD-SPEC.md. Kit: g7pyr + rule load7 (engine.js, L06 block).
// Lesson: take it apart from the top. A tier shrugs off TNT while a higher tier still stands (read when BLAST is pressed);
// two neighbouring piers round a tier = that tier crushes straight down. The shrine roof (drop7) must fall first.
import { writeFileSync } from 'node:fs';
const E = process.env, T = +(E.TNT || 28);
const lvl = {
  name: 'Sun Steps', bp: 'L06', tier: 'SH', tntStart: T, f: 7, kind: 'scene', hero: 'A', heroId: 'G7-06', teaches: 'top down', target: 0.85, yaw: +(E.YAW || 0.3), d: 1, fillMax: 0.73,
  hard7: true, drop7: { keys: ['hard7v'], fall: 1.5, armor: 0.97 }, load7: { armor: +(E.LA || 0.97) },
  hit7: { keys: [], armor: 0.97, self: true, f: 6, fuel: 4, reach: 1.5, drums: true },
  sf: [], pattern: 'take it apart from the top: each tier is TNT-proof while a higher one stands; two neighbouring piers crush a tier; drums in the base go off',
  parts: [
    { id: 'A', kind: 'g7pyr', x: 0, z: 0, bg: 61 },
    { id: 'L', kind: 'g7court', x: -+(E.CX || 15), z: -+(E.CZ || 13), bg: 62, side: -1 },
    { id: 'R', kind: 'g7court', x: +(E.CX || 15), z: -+(E.CZ || 13), bg: 63, side: 1 }
  ],
  pyrTest: true,
  tanks: [],
  charges: { tnt: 40 },
  tip: '',
  ftip: 'Take it apart from the top.',
  sol: []
};
writeFileSync(new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok', T);
