/* U-301 L73 "Fuse Alley" (N, L5 thứ tự nổ): hai dãy ba nhà máy gạch đứng so le hai bên một ngõ chạy thẳng vào màn hình; thùng đỏ nối thành dây cháy trong ngõ. */
const g = 0.6, h = 3.0, C = [-7.6, -0.4, 6.8];
const A = c => ({ x: +(c - g - h).toFixed(2), z: +(c + g + h).toFixed(2) }), B = c => ({ x: +(c + g + h).toFixed(2), z: +(c - g - h).toFixed(2) });
// dây cháy: mỗi cặp nhà một cụm ba thùng sát góc trong, hai thùng nối giữa hai cụm, đuôi dây ló ra trước ngõ
const t = []; C.forEach((c, i) => { t.push(c - 0.98, c, c + 0.98); if(i < 2) t.push(c + 0.98 + 5.24/3, c + 0.98 + 10.48/3); }); t.push(9.55, 11.3);
const pts = t.map(v => [+v.toFixed(2), +v.toFixed(2)]);
const u = (sel, i, n) => Array.from({ length: n }, () => ['tnt', sel, 0, i]);
const row = (r, f) => [].concat(...[1, 2, 3].map(i => u(r + i + ':' + f, 0, 2)));
const sol = [u('A3:x+', 1, 1), row('A', 'x+'), row('B', 'z+')];   // light the line, then one row, then the other
module.exports = {
  name: 'Fuse Alley', bp: 'U73', slot: 73, tier: 'N', f: 7, kind: 'scene', hero: 'A1,A2,A3,B1,B2,B3', heroId: 'U-U73', teaches: '',
  target: 0.85, yaw: 0, d: 1, base: { '*': { preset: 'stiff-tip', reach: 1.2, pierTnt: 1.25, shove: 2 } },
  kits: ['K73-mills.js'], sf: [],
  pattern: 'ground, brick + drums: two rows of three mills either side of one alley, a line of drums runs down the alley and takes the inner corner of all six',
  parts: [
    Object.assign({ id: 'A1', kind: 'g7uMill73', hx: h, hz: h, ns: 7, bg: 731 }, A(C[0])), Object.assign({ id: 'B1', kind: 'g7uMill73', hx: h, hz: h, ns: 7, wash: 0xE8CFA0, bg: 732 }, B(C[0])),
    Object.assign({ id: 'A2', kind: 'g7uMill73', hx: h, hz: h, ns: 6, wash: 0xE8CFA0, bg: 733 }, A(C[1])), Object.assign({ id: 'B2', kind: 'g7uMill73', hx: h, hz: h, ns: 6, bg: 734 }, B(C[1])),
    Object.assign({ id: 'A3', kind: 'g7uMill73', hx: h, hz: h, ns: 5, bg: 735 }, A(C[2])), Object.assign({ id: 'B3', kind: 'g7uMill73', hx: h, hz: h, ns: 5, wash: 0xE8CFA0, bg: 736 }, B(C[2])),
    { id: 'F', kind: 'g7uFuse73', x: 0, z: 0, pts },
  ],
  charges: { tnt: 28 }, tntStart: 28, tip: '', dud: 'The drums have not burned yet.', ftip: 'Light the drums first.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A3', 'B3'], other: true, multi: { w1min: 0, w1max: 84 }, occInfo: 'the back mills hide behind the front pair; the drum line is how you reach them' },
};
