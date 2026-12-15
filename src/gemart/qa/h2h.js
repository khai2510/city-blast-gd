// Head-to-head size / position tester (Art 15/12). Measures the test build on iPhone 15 (393 x 852 pt) against a
// numeric bar taken by eye from reference screens of the genre leader (screens viewed privately, nothing of them
// is stored here: only target numbers in pt). Usage: QA_BUILD=t9art node src/gemart/qa/h2h.js
const L = require('./lib.js');
const rs = (p, f, a) => p.evaluate(f, a);
const box = (p, s) => rs(p, (s) => [...document.querySelectorAll(s)].filter(e => e.checkVisibility && e.checkVisibility()).map(e => { const r = e.getBoundingClientRect(); return { x: r.x, y: r.y, w: r.width, h: r.height }; }), s);
const seed = (o) => L.seed(Object.assign({ level: 24, coins: 1240 }, o || {}));
const inR = (v, lo, hi) => v >= lo && v <= hi;
// [screen, label, selector, check(boxes) -> null | 'problem text']
const T = [
  ['level', 'booster button 66-76 pt', '#bottom .bst', (b) => b.every(x => inR(x.w, 66, 76)) ? null : 'sizes ' + b.map(x => Math.round(x.w)).join('/')],
  ['level', 'boosters hug the screen edges (x <= 20 or right gap <= 20)', '#bottom .bst', (b) => b.every(x => x.x <= 20 || 393 - x.x - x.w <= 20) ? null : 'x ' + b.map(x => Math.round(x.x)).join('/')],
  ['level', 'move counter card 76-96 pt, top-left', '#chips .chip[data-k=tnt]', (b) => b.length && inR(b[0].w, 76, 96) && b[0].x <= 24 ? null : JSON.stringify(b[0])],
  ['level', 'settings / pause 44-56 pt top-right', '#pauseBtn', (b) => b.length && inR(b[0].w, 44, 56) && 393 - b[0].x - b[0].w <= 24 ? null : JSON.stringify(b[0])],
  ['home', 'side buttons 64-72 pt', '#rsmHome > *, #ulPlate .ulBub', (b) => b.every(x => inR(x.w, 64, 72)) ? null : 'sizes ' + b.map(x => Math.round(x.w)).join('/')],
  ['home', 'side buttons pitch 80-92 pt (room for a label pill)', '#rsmHome > *', (b) => { if (b.length < 2) return 'only ' + b.length; for (let i = 1; i < b.length; i++) { const d = b[i].y - b[i - 1].y; if (!inR(d, 80, 92)) return 'pitch ' + Math.round(d); } return null; }],
  ['home', 'PLAY 72-86 pt tall, 180-270 wide', '#play', (b) => b.length && inR(b[0].h, 72, 86) && inR(b[0].w, 180, 270) ? null : JSON.stringify(b[0])],
  ['lives', 'pop-up card 320-350 wide', '#rsmPop .card', (b) => b.length && inR(b[0].w, 320, 350) ? null : JSON.stringify(b[0])],
  ['lives', 'pop-up buttons 68-80 tall, 220-275 wide', '#rsmPop .big2', (b) => b.length && b.every(x => inR(x.h, 68, 80) && inR(x.w, 220, 275)) ? null : b.map(x => Math.round(x.w) + 'x' + Math.round(x.h)).join(' ')],
  ['lives', 'pop-up buttons 18-30 pt apart', '#rsmPop .big2', (b) => b.length < 2 || inR(b[1].y - b[0].y - b[0].h, 18, 30) ? null : 'gap ' + Math.round(b[1].y - b[0].y - b[0].h)],
  ['lives', 'hero well 140-190 tall', '#rsmPop .m14well', (b) => b.length && inR(b[0].h, 140, 190) ? null : JSON.stringify(b[0])],
  ['lives', 'card 420-500 tall', '#rsmPop .card', (b) => b.length && inR(b[0].h, 420, 500) ? null : JSON.stringify(b[0])],
  ['gift', 'gift cards 92-108 wide, 135-160 tall (portrait)', '#rsmPop .grid button', (b) => b.length === 9 && b.every(x => inR(x.w, 92, 108) && inR(x.h, 135, 160)) ? null : b.slice(0, 2).map(x => Math.round(x.w) + 'x' + Math.round(x.h)).join(' ')],
  ['gift', 'grid fills 200-700', '#rsmPop .grid button', (b) => b.length === 9 && b[0].y <= 240 && b[8].y + b[8].h >= 640 && b[8].y + b[8].h <= 720 ? null : 'top ' + Math.round(b[0] && b[0].y) + ' bottom ' + Math.round(b[8] && b[8].y + b[8].h)],
  ['lose', 'continue button 70-88 tall, 240-305 wide (pulse can add 4%)', '#rsmCont .rsmGo', (b) => b.length && inR(b[0].h, 70, 88) && inR(b[0].w, 240, 305) ? null : JSON.stringify(b[0])],
  ['lose', 'result card 320-350 wide', '#result .card', (b) => b.length && inR(b[0].w, 320, 350) ? null : JSON.stringify(b[0])],
  ['pick', 'PLAY 190-260 wide, 68-82 tall', '#bpPlay', (b) => b.length && inR(b[0].w, 190, 260) && inR(b[0].h, 68, 82) ? null : JSON.stringify(b[0])],
  ['pick', 'picker card 320-345 wide', '#bPick .bcard', (b) => b.length && inR(b[0].w, 320, 345) ? null : JSON.stringify(b[0])],
];
const GO = {
  home: async () => { const p = await L.open('i15', seed()); await rs(p, () => window.__blast.rsmon.set('streak', 3)); await p.waitForTimeout(800); return p; },
  level: async () => { const p = await L.open('i15', seed()); await L.tap(p, '#play', 2500); await L.tap(p, '#bpPlay', 1800).catch(() => {}); await L.plan(p); await p.waitForTimeout(1200); return p; },
  pick: async () => { const p = await L.open('i15', seed({ level: 10, coins: 300 })); await L.tap(p, '#play', 2500); return p; },
  lives: async () => { const p = await L.open('i15', seed()); await rs(p, () => { window.__blast.rsmon.set('lives', 2); window.__blast.rsmon.moreLives(); }); await p.waitForTimeout(1200); return p; },
  gift: async () => { const p = await L.open('i15', seed()); await rs(p, () => window.__blast.rsmon.gift()); await p.waitForTimeout(1200); return p; },
  lose: async () => { const p = await L.open('i15', seed({ level: 30 })); await L.tap(p, '#play', 2500); for (const s of ['#inBtn', '#bpPlay']) await L.tap(p, s, 1500).catch(() => {}); await L.plan(p); await p.waitForTimeout(800); await rs(p, () => window.__blast.rsmon._finish()); await p.waitForTimeout(3500); return p; },
};
(async () => {
  await L.launch(); let bad = 0; const O = process.env.H2H_SHOTS;
  for (const sc of Object.keys(GO)) {
    const p = await GO[sc]();
    if (O) await p.screenshot({ path: O + '/h2h-' + sc + '.png' });
    for (const [s, label, sel, chk] of T.filter(t => t[0] === sc)) { const r = chk(await box(p, sel)); if (r) bad++; console.log((r ? 'FAIL ' : 'ok   ') + sc.padEnd(6) + label + (r ? '  -> ' + r : '')); }
    await p.close();
  }
  console.log('h2h: ' + bad + ' gap(s) over ' + T.length + ' checks'); process.exit(0);
})();
