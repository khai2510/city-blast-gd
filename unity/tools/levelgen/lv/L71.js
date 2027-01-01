/* U-301 L71 "Tailor Street" (N từ 01/01 trưa, trước đó R): phố thợ may hình chữ U kéo dài theo z, mở về z+: hai dãy bốn nhà hai bên phố, hai nhà khép cuối phố.
 * Nhà hẹp theo dọc phố (3.7 m, khe 2.5 m), phố rộng 9.4 m: nhà nào cũng kéo được nhà khác, đổ dọc dãy (z) hoặc đổ ngang phố (x).
 * Bản Thường: trụ tầng trệt dày 1.2 m ốp đá (trước 0.9 m gạch trơn), một quả chỉ làm nứt, hai quả mới vỡ. */
let bg = 710;
const X = 6.8, P = 6.2;
const H = (id, x, z, o) => Object.assign({ id, kind: 'g7uTailor71', x, z, bg: ++bg, gx: 2, gz: 2, gw: 1.2 }, /^B/.test(id) ? { hx: 1.85, hz: 2.1 } : { hx: 2.1, hz: 1.85 }, o);
const two = (s, i) => [['tnt', s, 0, i], ['tnt', s, 0, i]];   // two charges on one pier
const row = r => [].concat(...[1, 2, 3, 4].map(k => two(r + k + ':z+', 1)));
const sol = [row('L').concat(two('B1:x+', 0)), row('R')];   // the left row and the end house, then the right row
module.exports = {
  name: 'Tailor Street', bp: 'U71', slot: 71, tier: 'N', f: 9, kind: 'scene', hero: 'R1,R2,R3,R4,L1,L2,L3,L4,B1,B2', heroId: 'U-U71', teaches: '',
  target: 0.85, yaw: 0, d: 1, base: { '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1.5 } },
  kits: ['K71-tailor.js'], sf: [],
  pattern: 'ground, brick, normal: ten three-storey tailor shops in a long U round one street; each falls along its row or across the street into the next',
  parts: [
    H('L1', -X, -P, { fh: [5.6, 5.2, 5.0], rh: 5.0, roof: 'hip', front: 'x+', paint: 0x2F5D57, awn: 0xE0A030, rc: 0x3E7B73, rcD: 0x2F5F58, sign: 'button' }),
    H('L2', -X, 0, { fh: [5.4, 4.9, 4.7], rh: 4.2, roof: 'mans', front: 'x+', wash: 0xF0D9A8, paint: 0x7A2F3E, awn: 0xF08A3C, rc: 0x5E5A58, sign: 'scissors' }),
    H('L3', -X, P, { fh: [5.3, 4.8, 4.6], rh: 4.4, roof: 'gable', along: 'x', front: 'x+', paint: 0x4A5D3A, awn: 0x3FA37A, sign: 'spool' }),
    H('L4', -X, 2*P, { fh: [5.2, 4.6, 4.4], rh: 4.0, roof: 'mans', front: 'z+', wash: 0xE7B7A0, paint: 0x5A3A6B, awn: 0xC9507A, rc: 0x6B4A3E, rcD: 0x53392F, sign: 'button' }),
    H('R1', X, -P, { fh: [5.6, 5.2, 5.0], rh: 5.0, roof: 'hip', front: 'x-', wash: 0xBFD3B4, paint: 0x5A3A6B, awn: 0xC9507A, rc: 0x3E7B73, rcD: 0x2F5F58, sign: 'scissors' }),
    H('R2', X, 0, { fh: [5.4, 4.9, 4.7], rh: 4.4, roof: 'gable', along: 'x', front: 'x-', paint: 0x2F5D57, awn: 0xF08A3C, sign: 'button' }),
    H('R3', X, P, { fh: [5.3, 4.8, 4.6], rh: 4.2, roof: 'mans', front: 'x-', wash: 0xF0D9A8, paint: 0x4A5D3A, awn: 0xE0A030, rc: 0x6B4A3E, rcD: 0x53392F, sign: 'spool' }),
    H('R4', X, 2*P, { fh: [5.2, 4.6, 4.4], rh: 4.0, roof: 'gable', along: 'x', front: 'z+', paint: 0x7A2F3E, awn: 0xE0A030, sign: 'scissors' }),
    H('B1', -3.3, -2*P, { fh: [5.4, 4.9, 4.7], rh: 4.4, roof: 'gable', along: 'z', front: 'z+', wash: 0xE7B7A0, paint: 0x2F5D57, awn: 0x3FA37A, sign: 'spool' }),
    H('B2', 3.3, -2*P, { fh: [5.4, 4.9, 4.7], rh: 4.4, roof: 'gable', along: 'z', front: 'z+', paint: 0x4A5D3A, awn: 0xE0A030, sign: 'button' }),
  ],
  charges: { tnt: 32 }, tntStart: 32, tip: '', dud: 'One bomb only cracks a pier!', ftip: 'Two bombs on one pier.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['R1', 'L1'], other: true, multi: { w1min: 20, w1max: 84 }, occInfo: 'the right row hides part of the left row, turn the camera' },
};
