// AG02 "Ring Arena" (Level D, 14/12, Khai picked B). See 1-GD-SPEC.md. Kit: g7arena + g7gatetower + g7kiosk (ag02.js), rule: ring (M14.api.ring).
// Lesson: pair the arches. Two neighbouring arches round a ring = that ring drops in place; scattered single hits do little.
import { writeFileSync } from 'node:fs';
const E = process.env, T = +(E.TNT || 23);
const lvl = {
  name: 'Ring Arena', bp: 'AG02', tier: 'H', tntStart: T, f: 7, kind: 'scene', hero: 'A', heroId: 'AG-02', teaches: 'pair the arches', target: 0.85, yaw: +(E.YAW || 0), d: 1, fillMax: +(E.FILL || 0.9),
  sf: [], pattern: 'pair the arches: two neighbouring arches drop a ring in place; scattered single hits do nothing much; the ring above lands standing and needs its own pair',
  parts: [
    { id: 'A', kind: 'g7arena', x: 0, z: 0, bg: 81, hrcT: +(E.HRC ?? 1), hrcUp: +(E.UP ?? 0) },
    { id: 'L', kind: 'g7gatetower', x: -+(E.GX || 15), z: -+(E.GZ || 17), bg: 82, gw: +(E.GW ?? 0) },
    { id: 'R', kind: 'g7gatetower', x: +(E.GX || 15), z: -+(E.GZ || 17), bg: 83, gw: +(E.GW ?? 0) },
    { id: 'S', kind: 'g7kiosk', x: 0, z: -+(E.SZ || 20), bg: 84 }
  ],
  ringTest: true,
  ...(+(E.L7 ?? 2) ? { layer7: { keys: ['hrc'], n: +(E.L7 ?? 2) } } : {}),
  tanks: [],
  charges: { tnt: 40 },
  tip: '',
  ftip: 'Break two neighbouring arches together.',
  sol: []
};
writeFileSync(E.OUTJ || new URL('./level.json', import.meta.url), JSON.stringify([lvl], null, 1));
console.log('ok', T);
