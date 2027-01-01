// U-301 L48 Steel Exchange (HARD, lesson L6 "stack on the hard spot", two clusters). A 62 m smoked-glass tower on two steel legs and two fat cast piers; next to it the
// old exchange, a low stone hall under a glass vault. Every leg on this site takes a pile of four. The hall's street front is one solid stone wall: it stands on three
// yellow-striped dock piers at the BACK. With the tower down the player stands at about 72 %: the hall decides, and only from behind.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 34;
const W1 = [].concat(sel('A:x-', 0, 0, 4), sel('A:x-', 0, 1, 4)), W2 = [].concat(sel('B:z-', 0, 0, 4), sel('B:z-', 0, 1, 4));
module.exports = {
  name: 'Steel Exchange', bp: 'U48', slot: 48, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U48', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', reach: 1.5, shove: 1.5, pierTnt: 4.1, force: 1 }, B: { preset: 'stiff', reach: 1.1, shove: 1.5, pierTnt: 4.1 } }, sf: [],
  pattern: 'ground, concrete + steel, hard, two clusters: a tall glass tower on two steel legs and two fat piers; a low stone exchange hall under a glass vault, solid to the street, on three fat dock piers at the back; stack, then go round the back',
  parts: [
    { id: 'A', kind: 'g7uTower48', x: 4, z: -10, hx: 5, hz: 5, gh: 8, hs: 62, ns: 8, sw: 1.5, pw: 2.6, pz: 2.9, bg0: 521,
      pal: { steel: 0x475569, steelL: 0x64748B, steelD: 0x334155, glass: 0x324A5C, glassL: 0x3E5A6E, lobby: 0x1E2933, beam: 0xE2A832, conc: 0xA7A39A, concT: 0xBDB8AE, concD: 0x8C877E, body: 0xB9C0C8, lite: 0xDDE2E8 } },
    { id: 'B', kind: 'g7uExchange48', x: -8.5, z: 3.5, hx: 7.0, hz: 4.1, gh: 6.8, hs: 15.4, ns: 2, n: 3, pw: 2.6, ft: 1.3, wallTnt: 30, rest: 0.1, bg0: 531,
      pal: { stone: 0xD8CAB0, stoneL: 0xE8DCC8, stoneD: 0xA8977C, pier: 0xB5AEA0, dock: 0xF0B429, dark: 0x2B3138, bronze: 0x7A5A36, gold: 0xE2A832, glass: 0x3A4650, warm: 0xFFC97A, steel: 0x56626E },
      vault: { steel: 0x56626E, steelD: 0x333F4C, glass: 0x6F8C99, glassL: 0x8FAAB4, gold: 0xE2A832 } }
  ],
  kits: ['K48-exchange.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Not yet. Pile them up!', ftip: 'Turn around. Hit the back piers.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B'], other: true, occInfo: 'L48: the hall\'s dock piers show only from behind (by design: the lesson is to turn the view)', multi: { w1min: 20, w1max: 84 } }
};
