/* U-301 L75 "Student Yards" (N từ 01/01 trưa, trước đó R): chín ký túc xá gạch kính, ba cụm ba nhà, mỗi cụm một sân chữ L; nhà cuối cụm này đủ cao để với tới cụm kia.
 * Bản Thường: trụ tầng trệt dày 1.25 m ốp đá (trước 0.9 m gạch trơn), một quả chỉ làm nứt, hai quả mới vỡ. */
let bg = 750;
const D = (id, x, z, o) => Object.assign({ id, kind: 'g7uDorm75', x, z, bg: ++bg, hx: 1.95, hz: 1.95, gw: 1.25 }, o);
const OR = 0xE2803A, TE = 0x2F8F83, YE = 0xE5B53B, PK = 0xC9566B;
const two = (s, i) => [['tnt', s, 0, i], ['tnt', s, 0, i]];   // two charges on one pier
const sol = [[...two('A1:x+', 0), ...two('A2:z+', 1), ...two('A3:z+', 0), ...two('C1:z+', 1), ...two('C2:x+', 0)], [...two('B1:x+', 0), ...two('B2:z+', 1), ...two('B3:z+', 0), ...two('C3:x+', 0)]];
module.exports = {
  name: 'Student Yards', bp: 'U75', slot: 75, tier: 'N', f: 9, kind: 'scene', hero: 'A1,A2,A3,B1,B2,B3,C1,C2,C3', heroId: 'U-U75', teaches: '',
  target: 0.85, yaw: 0, d: 1, base: { '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 2 } },
  kits: ['K75-dorms.js'], sf: [],
  pattern: 'ground, brick + glass, normal: nine student halls in three L-shaped yards; every hall can be dropped on the next one, yard after yard',
  parts: [
    D('A1', -11.4, -5.0, { ns: 5, fh: 4.7, col: TE, wash: 0xF1DFB6, roof: 'solar', door: 'x+', glass: ['x+', 'z+'] }), D('A2', -5.0, -11.4, { ns: 5, fh: 4.7, col: OR, roof: 'garden', door: 'z+', glass: ['x+', 'z+'] }), D('A3', -5.0, -5.0, { ns: 5, fh: 4.8, col: YE, wash: 0xE9C3AB, roof: 'court', door: 'z+', glass: ['x+', 'z+'] }),
    D('B1', 5.4, -6.4, { ns: 4, fh: 5.0, col: PK, roof: 'garden', door: 'z+', glass: ['x-', 'z+'] }), D('B2', 11.8, -6.4, { ns: 4, fh: 5.0, col: TE, wash: 0xF1DFB6, roof: 'solar', door: 'z+', glass: ['x+', 'z+'] }), D('B3', 11.8, 0.0, { ns: 4, fh: 4.7, col: OR, wash: 0xE9C3AB, roof: 'garden', door: 'x+', glass: ['x+', 'z+'] }),
    D('C1', -6.4, 5.4, { ns: 4, fh: 5.0, col: YE, wash: 0xE9C3AB, roof: 'solar', door: 'x+', glass: ['x+', 'z-'] }), D('C2', -6.4, 11.8, { ns: 4, fh: 5.0, col: OR, roof: 'court', door: 'x+', glass: ['x+', 'z+'] }), D('C3', 0.0, 11.8, { ns: 4, fh: 4.7, col: TE, wash: 0xF1DFB6, roof: 'garden', door: 'z+', glass: ['x+', 'z+'] }),
  ],
  charges: { tnt: 32 }, tntStart: 32, tip: '', dud: 'One bomb only cracks a pier!', ftip: 'Two bombs on one pier.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A1', 'A2'], other: true, multi: { w1min: 20, w1max: 84 }, occInfo: 'the front yards hide part of the back yard, turn the camera' },
};
