#!/usr/bin/env node
/* City Blast! MAIN build step "ui1204" (Art WS, Khai 04/12: UI QA pass on iPhone 15 + SE, fixes for the P1 skin): layout / size / position
 * of UI pieces only (tab bar, tab icons, popup titles, close buttons, round glyphs, booster icons, tutorial hand). CSS in src/gemart/ui1204.css,
 * active only with the art skin on (html.fx3e.gem); ?ui1204=0 = off. Inserted before </body>, after art1204. Never touches a level, camera or ground.
 *   node main/ui1204-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/ui1204-patch.js <in.html> <out.html>'); process.exit(2); }
let src = fs.readFileSync(IN, 'utf8');
const MARK = '<!-- main/ui1204.js -->';
if (src.includes(MARK)) { console.error('already patched (ui1204): ' + IN); process.exit(1); }
const n = src.split('</body>').length - 1; if (n !== 1) { console.error((n ? 'DUPLICATE' : 'MISSING') + ' anchor </body>'); process.exit(1); }
for (const need of ['<!-- main/fx1203e.js -->', 'id="ulTabs"', 'id="bpClose"', 'id="hand"', 'id="cmBack"']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
// UX-172 (Lead 06/12): the "New: Blue Building" card art is redrawn to match the protected building in the levels (cream walls, yellow band,
// blue roof; was an all-sky-blue house). gemart/assets-p1/card-keep.webp = the card's own render, recoloured (gemart/fix_p1.py notes).
{ const K = /keep:"data:image\/webp;base64,[^"]+"/g, n = (src.match(K) || []).length;
  if (n !== 1) { console.error((n ? 'DUPLICATE' : 'MISSING') + ' intro card art keep:"data:image/webp…"'); process.exit(1); }
  src = src.replace(K, 'keep:"data:image/webp;base64,' + fs.readFileSync(path.join(__dirname, '..', 'gemart', 'assets-p1', 'card-keep.webp')).toString('base64') + '"'); }
// QA 07/12 #4: the booster cards (Unlocked!) show the same P1 booster art as the HUD chip, picker and buy sheet (net was a black-and-white net).
// Only inside the intro's IN_ART table (other tables also key art by booster name).
{ const i0 = src.indexOf('var IN_ART = {'), i1 = i0 < 0 ? -1 : src.indexOf('};', i0);
  if (i0 < 0 || i1 < 0 || src.indexOf('var IN_ART = {', i0 + 1) >= 0) { console.error('MISSING / DUPLICATE intro table var IN_ART'); process.exit(1); }
  let t = src.slice(i0, i1);
  // Art pick 07/12 (Khai, art picker page): brick / concrete / steel cards = the v4 matte renders (gemart/prep_v4.py)
  for (const [k, n] of [['wreck', 'ic-ball'], ['net', 'ic-net'], ['sky', 'ic-sky'], ['brick', 'card-brick'], ['concrete', 'card-concrete'], ['steel', 'card-steel']]) {
    const K = new RegExp('([{,]\\s*)' + k + ':"data:image\\/webp;base64,[^"]+"', 'g'), m = t.match(K) || [];
    if (m.length !== 1) { console.error((m.length ? 'DUPLICATE' : 'MISSING') + ' intro card art ' + k); process.exit(1); }
    t = t.replace(K, (s0, pre) => pre + k + ':"data:image/webp;base64,' + fs.readFileSync(path.join(__dirname, '..', 'gemart', 'assets-p1', n + '.webp')).toString('base64') + '"'); }
  src = src.slice(0, i0) + t + src.slice(i1); }
const CSS = fs.readFileSync(path.join(__dirname, '..', 'gemart', 'ui1204.css'), 'utf8')
  .replace(/__P1:([a-z-]+)__/g, (m, n) => 'data:image/webp;base64,' + fs.readFileSync(path.join(__dirname, '..', 'gemart', 'assets-p1', n + '.webp')).toString('base64'))   // cut P1 pieces (gemart/fix_p1.py)
  .split('__RIBBON_HARD__').join('data:image/webp;base64,' + fs.readFileSync(path.join(__dirname, '..', 'gemart', 'assets-p1', 'ribbon-hard.webp')).toString('base64'));   // Hard picker ribbon: P1 ribbon recoloured purple (gemart/fix_p1.py)
src = src.replace('</body>', '<script>/* ux1208 (gemart/ux1208.js) */' + fs.readFileSync(path.join(__dirname, '..', 'gemart', 'ux1208.js'), 'utf8').replace(/<\/script/gi, '<\\/script') + '</script>\n</body>');
src = src.replace('</body>', MARK + '\n<script>/* ui1204: UI QA fixes; ?ui1204=0 = off */(function(){try{if(new URLSearchParams(location.search).get("ui1204")==="0")return;' +
  'var s=document.createElement("style");s.id="ui1204Css";s.textContent=' + JSON.stringify(CSS) + ';document.body.appendChild(s);var bb=document.getElementById("bbIcon");if(bb&&window.MutationObserver)new MutationObserver(function(){var t=((document.getElementById("bbName")||{}).textContent||"").toLowerCase(),k=/net/.test(t)?"net":/sky/.test(t)?"sky":/wreck|ball/.test(t)?"wreck":null;var o=document.getElementById("bBuy");if(o){if(k)o.dataset.k=k;else delete o.dataset.k}}).observe(bb,{childList:true});(function(){var host=document.getElementById("bottom")||document.body,seen=new WeakMap();if(!window.MutationObserver)return;new MutationObserver(function(ms){ms.forEach(function(m){var t=m.target.nodeType===3?m.target.parentElement:m.target;var bn=t&&t.closest?t.closest(".bn"):null;if(!bn)return;var b=bn.closest(".bst");if(!b)return;var n=parseInt(bn.textContent,10)||0,last=seen.has(bn)?seen.get(bn):n;seen.set(bn,n);if(n>last){b.classList.remove("ui1204got");void b.offsetWidth;b.classList.add("ui1204got")}})}).observe(host,{childList:true,characterData:true,subtree:true})})();[["coinTxt","coinPill"]].forEach(function(q){var t=document.getElementById(q[0]),w=document.getElementById(q[1]);if(!t||!w||!window.MutationObserver)return;var last=parseInt(t.textContent,10)||0;new MutationObserver(function(){var n=parseInt(t.textContent,10)||0;if(n>last){w.classList.remove("ui1204bump");void w.offsetWidth;w.classList.add("ui1204bump")}last=n}).observe(t,{childList:true,characterData:true,subtree:true})});}catch(e){}})();</script>\n</body>');
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
fs.writeFileSync(OUT, src);
console.log('ok   UI QA fixes (tab bar, tab icons, popup titles, close buttons, glyphs, booster icons, hand); ?ui1204=0 = off  -> ' + path.basename(OUT));
