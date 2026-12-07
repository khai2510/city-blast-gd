#!/usr/bin/env node
/* City Blast! MAIN build step "art1204" (Art WS, Khai 04/12: "chốt" the type after comparing on the Art WS link):
 *   headlines Bebas Neue (the game's display family "ULClean" re-declared), body Barlow 500 / 800 ("Nunito" re-declared),
 *   headline treatment "genre": CAPS, thin outline in the button's own dark tone + hard drop shadow (store-shot study of 4 casual games).
 *   Visual only: no rule, level, tap target, layout box or flow changes. ?art1204=0 = off (today's type).
 * Inserted before </body> so the @font-face rules come after the game's own and win. Anchors found exactly once, else exit 1.
 *   node main/art1204-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/art1204-patch.js <in.html> <out.html>'); process.exit(2); }
let src = fs.readFileSync(IN, 'utf8');
const MARK = '<!-- main/art1204.js -->';
if (src.includes(MARK)) { console.error('already patched (art1204): ' + IN); process.exit(1); }
const n = src.split('</body>').length - 1; if (n !== 1) { console.error((n ? 'DUPLICATE' : 'MISSING') + ' anchor </body>'); process.exit(1); }
for (const need of ['font-family:"ULClean"', 'font-family:"Nunito"', 'id="play"', 'id="ulSignT"', 'id="ulTabs"'])
  if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const FD = path.join(__dirname, '..', 'gemart', 'fonts');
const U = (f) => 'data:font/woff2;base64,' + fs.readFileSync(path.join(FD, f + '.woff2')).toString('base64');
// metrics overrides = the replaced font's own line metrics (Lilita One 92.3 / 22, Nunito 101.1 / 35.3), so every baseline stays where
// it was and no fixed-height box clips the new glyphs (Khai 04/12: "TNT" cut on the TNT card)
const ff = (fam, w, f, asc, desc) => '@font-face{font-family:"' + fam + '";font-weight:' + w + ';font-style:normal;font-display:block;ascent-override:' + asc + '%;descent-override:' + desc + '%;line-gap-override:0%;src:url("' + U(f) + '") format("woff2")}';
const CSS = ff('ULClean', '100 900', 'bebas-neue', 92.3, 22) + ff('Nunito', '100 650', 'barlow-500', 101.1, 35.3) + ff('Nunito', '651 900', 'barlow-800', 101.1, 35.3) + ff('Nunito', '900', 'barlow-800', 101.1, 35.3) + 'html.art4t body #play,html.art4t body #ulSignT,html.art4t body .chead,html.art4t body #rTitle,html.art4t body .bhead,html.art4t body .big,html.art4t body #uicMapB b,html.art4t body #ulTabs span{text-transform:uppercase!important;letter-spacing:.02em!important}html.art4t body #play{-webkit-text-stroke:4px rgb(20,70,15)!important;paint-order:stroke fill;text-shadow:0 .07em 0 rgb(20,70,15),0 .12em .14em rgba(0,0,0,.28)!important}html.art4t body #ulSignT,html.art4t body .big,html.art4t body #setClose{-webkit-text-stroke:2px rgb(20,70,15)!important;paint-order:stroke fill;text-shadow:0 .07em 0 rgb(20,70,15),0 .12em .12em rgba(0,0,0,.25)!important}html.art4t body .chead,html.art4t body #rTitle,html.art4t body .bhead{-webkit-text-stroke:0!important;text-shadow:0 .08em 0 rgb(122,58,12),0 .14em .14em rgba(0,0,0,.25)!important}html.art4t body #ulTabs span{-webkit-text-stroke:0!important;text-shadow:0 2px 0 rgb(14,36,102),0 3px 4px rgba(0,0,0,.3)!important}html.art4t body #uicMapB b{-webkit-text-stroke:0!important;text-shadow:0 2px 0 rgb(14,36,102)!important}';
const tail = MARK + '\n<script>/* art1204: type (Bebas Neue + Barlow, genre headlines); ?art1204=0 = off */(function(){try{' +
  'if(new URLSearchParams(location.search).get("art1204")==="0")return;document.documentElement.classList.add("art4t");' +
  'var s=document.createElement("style");s.id="art1204Css";s.textContent=' + JSON.stringify(CSS) + ';document.body.appendChild(s);' +
  'window.__blast&&(window.__blast.art1204={on:true});}catch(e){}})();</script>\n';
src = src.replace('</body>', tail + '</body>');
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
fs.writeFileSync(OUT, src);
console.log('ok   type: Bebas Neue headlines + Barlow body, genre headline treatment; ?art1204=0 = off  -> ' + path.basename(OUT));
