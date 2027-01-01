/* U-301 L71 "Tailor Street" (R): phố thợ may hình chữ U kéo dài theo z, mở về z+: hai dãy bốn nhà hai bên phố, hai nhà khép cuối phố.
 * Nhà hẹp theo dọc phố (3.7 m, khe 2.5 m), phố rộng 9.4 m: nhà nào cũng kéo được nhà khác, đổ dọc dãy (z) hoặc đổ ngang phố (x). */
let bg = 710;
const X = 6.8, P = 6.2;
const H = (id, x, z, o) => Object.assign({ id, kind: 'g7uTailor71', x, z, bg: ++bg, gx: 2, gz: 2 }, /^B/.test(id) ? { hx: 1.85, hz: 2.1 } : { hx: 2.1, hz: 1.85 }, o);
const sol = ['R1', 'R2', 'R3', 'L1', 'L2', 'L3'].map(h => ['tnt', h + ':z+', 0, 1]).concat([['tnt', 'B1:x+', 0, 0]]);
module.exports = {
  name: 'Tailor Street', bp: 'U71', slot: 71, tier: 'R', f: 9, kind: 'scene', hero: 'R1,R2,R3,R4,L1,L2,L3,L4,B1,B2', heroId: 'U-U71', teaches: '',
  target: 0.85, yaw: 0, d: 1, base: { '*': { preset: 'weak-tip', shove: 1.5 } },
  kits: ['K71-tailor.js'], sf: [],
  pattern: 'ground, brick, rest: ten three-storey tailor shops in a long U round one street; each falls along its row or across the street into the next',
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
  charges: { tnt: 32 }, tntStart: 32, tip: '', dud: 'Make them fall into each other!', ftip: 'Start at the back corners.',
  sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['R1', 'L1'], other: true, occInfo: 'rest level: the right row hides part of the left row, turn the camera' },
};
