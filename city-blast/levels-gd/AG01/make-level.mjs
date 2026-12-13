// AG01 "Bell Props" (Level D, 13/12). See 1-GD-SPEC.md. Kit: g7belltower + g7chapel + g7lodge (ag01.js) + the existing rule load7.
// Lesson: knock the props out first. The tower shrugs off TNT while a flying buttress stands (read at BLAST); two neighbouring
// buttresses gone = all four give way; then two neighbouring ground piers drop the tower in place onto the lodge.
import { writeFileSync } from 'node:fs';
const E = process.env, T = +(E.TNT || 14);
const lvl = {
  name: 'Bell Props', bp: 'AG01', tier: 'H', tntStart: T, f: 7, kind: 'scene', hero: 'A', heroId: 'AG-01', teaches: 'props first', target: 0.85, yaw: +(E.YAW || 0), d: 1, fillMax: 0.73,
  load7: { armor: +(E.LA || 0.97) },
  sf: [], pattern: 'knock the props out first: the bell tower is TNT-proof while a flying buttress stands; two neighbouring buttresses free it; two neighbouring ground piers drop it',
  parts: [
    { id: 'A', kind: 'g7belltower', x: 0, z: 0, bg: 71, sbg: +(E.SBG || 80), arcade: 1, props: [[1, 0], [1, 1], [-1, 1], [-1, 0]] },
    { id: 'L', kind: 'g7chapel', x: -+(E.CX || 17), z: +(E.CZ || 9), bg: 72 },
    { id: 'R', kind: 'g7chapel', x: +(E.CX || 17), z: +(E.CZ || 9), bg: 73 },
    { id: 'S', kind: 'g7lodge', x: 0, z: -+(E.SX || 16), bg: 74 }
  ],
  pyrTest: true,
  tanks: [],
  charges: { tnt: 40 },
  tip: '',
  ftip: 'Knock the props out first.',
  sol: []
};
writeFileSync(new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok', T);
