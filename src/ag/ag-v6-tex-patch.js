#!/usr/bin/env node
/* City Blast! MAIN build step "ag-v6-tex" (Antigravity AG-4, D-blast-AGART3):
 * Wires the 4 Playful v6 textures from src/gemart/assets-ag/ into the game:
 *   - T-LOT.webp   -> la_sand (in-level building pad, square 1:1 UV)
 *   - T-GRASS.webp -> grass (in-level lawn, square 1:1 UV)
 *   - T-BRICK.webp -> gem_brick (brick buildings, 3.6 x 3.6 m toy-brick scale)
 *   - T-SKY.webp   -> #stage sky backdrop behind the transparent WebGL canvas & skyline
 * Visual-only: zero physics, body, level, camera or tap-target changes. Zero network calls.
 * Off flag: ?agtex=0 (also off when ?fx1203e=0 unless ?agtex=1, keeping check-fix1203e 100% green).
 *   node ag/ag-v6-tex-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node ag/ag-v6-tex-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write index.html'); process.exit(2); }
let src = fs.readFileSync(IN, 'utf8');
const MARK = '<!-- src/ag/ag-v6-tex.js -->';
if (src.includes(MARK)) { console.error('already patched (ag-v6-tex): ' + IN); process.exit(1); }
const once = (a, what) => {
  const n = src.split(a).length - 1;
  if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor ' + (what || JSON.stringify(a.slice(0, 80)))); process.exit(1); }
};
const A_HEAD = '</head>';
const A_MAIN = '\n} // main\n';
const A_E1 = '// ---- end levelart part 1\nif(FD.mats) Object.keys(FD_MAT).forEach(function(n){';
[A_HEAD, A_MAIN, A_E1].forEach(a => once(a));

const AD = path.join(__dirname, '..', 'gemart', 'assets-ag');
const loadImg = (file, w, h) => {
  const p = path.join(AD, file);
  if (!fs.existsSync(p)) { console.error('missing asset: ' + p); process.exit(1); }
  const buf = fs.readFileSync(p);
  return { w, h, bytes: buf.length, src: 'data:image/webp;base64,' + buf.toString('base64') };
};
const DATA = {
  lot:   loadImg('T-LOT.webp',   512, 512),
  grass: loadImg('T-GRASS.webp', 512, 512),
  brick: loadImg('T-BRICK.webp', 512, 512),
  sky:   loadImg('T-SKY.webp',   1024, 576),
};
const kb = Object.values(DATA).reduce((s, d) => s + d.bytes, 0) / 1024;
const payload = {
  lot:   { w: DATA.lot.w,   h: DATA.lot.h,   src: DATA.lot.src },
  grass: { w: DATA.grass.w, h: DATA.grass.h, src: DATA.grass.src },
  brick: { w: DATA.brick.w, h: DATA.brick.h, src: DATA.brick.src },
};

// Head: flag (?agtex=0 off; also off when ?fx1203e=0 unless ?agtex=1), T-SKY backdrop CSS, and texture data
const head = [
  MARK,
  '<script id="agTexFlag">/* ag-v6-tex (AG-4): ?agtex=0 = off */(function(){try{var q=new URLSearchParams(location.search),a=q.get("agtex");',
  'window.AG_TEX_ON=(a==="1")||(a!=="0"&&window.FX3E_ON!==false);',
  'if(window.AG_TEX_ON){document.documentElement.classList.add("agtex");window.AG_TEX_DATA=' + JSON.stringify(payload) + ';}',
  '}catch(e){}})();</script>',
  '<style id="agTexCss">',
  'html.agtex #stage{background:url("' + DATA.sky.src + '") center 2%/104% auto no-repeat,linear-gradient(180deg,#4DB8FF 0%,#8FD9FF 34%,#C9F3FF 70%)!important}',
  '</style>',
].join('\n') + '\n';

// Early engine hook (right before fdMatHook / grass / lot create their THREE.Textures):
// Wraps fdTex() ONLY for gem_brick, la_sand, grass when AG_TEX_ON, keeping FD_IMG pointers intact for check-fix1203e A9.
const earlyHook = [
  '// ---- ag-v6-tex early hook (src/ag/ag-v6-tex-patch.js): swap T-LOT / T-GRASS / T-BRICK in fdTex when AG_TEX_ON',
  'if(window.AG_TEX_ON && window.AG_TEX_DATA && typeof fdTex === "function"){',
  '  var _agFdTex = fdTex, _agMap = { gem_brick: window.AG_TEX_DATA.brick, la_sand: window.AG_TEX_DATA.lot, grass: window.AG_TEX_DATA.grass };',
  '  if(FD.mats && FD_MAT.brick && FD_MAT.brick.tex === "gem_brick"){ FD_MAT.brick.tile = [3.6, 3.6];',
  '    ["g7bk", "g7bkw"].forEach(function(k){ if(MEMBERS[k] && FD_MAT.brick.keys.indexOf(k) < 0) FD_MAT.brick.keys.push(k); }); }',
  '  fdTex = function(key, opt){',
  '    var ov = _agMap[key]; if(!ov) return _agFdTex(key, opt);',
  '    if(FD_TEX[key]) return FD_TEX[key];',
  '    var prev = FD_IMG[key]; FD_IMG[key] = ov;',
  '    var t = _agFdTex(key, opt);',
  '    FD_IMG[key] = prev;',
  '    return t;',
  '  };',
  '}',
  '// ---- end ag-v6-tex early hook',
].join('\n') + '\n';

const mainJs = fs.readFileSync(path.join(__dirname, 'ag-v6-tex.js'), 'utf8').replace(/\s+$/, '');

src = src.replace(A_HEAD, () => head + A_HEAD);
src = src.replace(A_E1, () => earlyHook + A_E1);
src = src.replace(A_MAIN, () => '\n' + mainJs + A_MAIN);

fs.writeFileSync(OUT, src);
console.log('ok   AG-4 Playful v6 textures (T-LOT, T-GRASS, T-BRICK, T-SKY; ' + kb.toFixed(1) + ' KB), ?agtex=0 = off  -> ' + path.basename(OUT));
