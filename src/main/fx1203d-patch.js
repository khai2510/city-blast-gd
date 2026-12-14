#!/usr/bin/env node
/* City Blast! MAIN build step "fx1203d" (FIX-1203d, D-blast-SUBMIT 03/12 "hide the Shop tab in 1.0", LAST): store build without
 * real-money / "coming soon" entry points and without the dev level picker.
 *   <head> (before <title>): CSS + a tiny script that sets html.fx3shop (unless ?shop=1) and html.fx3nodev (unless ?dev=1) before
 *   the first paint; inside main(): main/fx1203d.js (map "MORE SOON" board, Shop tab out of the tab order, __blast.fx1203d).
 * ?fx1203d=0 = off (today's build exactly: no class is set). Text anchors found exactly once, else exit 1 and nothing written.
 *   node main/fx1203d-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1203d-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1203d.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1203d): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/shop.js -->', 'id="toStore"', 'id="ulTabs"', 'id="hPlus"', 'id="ulDaily"', 'id="ulNoAds"', 'id="lvBtn"', 'id="lvPanel"', '"<b>MORE SOON</b>"', 'id="cmWorld"', 'shopEl.id = "sh2Shop"', 'id="sh2Rest"', 'b.id = "sh2SetRest"', '.id = "sh2Fo"'])
  if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
const S = 'html.fx3shop body ';
const css = [
  ['#toStore', '#hPlus', '#ulDaily', '#ulNoAds', '#sh2Shop', '#sh2Rest', '#sh2SetRest', '#sh2Fo'].map(s => S + s).join(',') + '{display:none!important}',
  // the map's last board: "MORE SOON" -> "CITY LIMITS" (main/fx1203d.js), the locked grey plate without the padlock, centred
  'html.fx3shop body .cmBoard.fx3end::before{display:none!important}html.fx3shop body .cmBoard.fx3end{padding-left:14px!important;justify-content:center;text-align:center}',
  // the tab bar: 2 tabs (Home / Map + Upgrades) share the width; same divider, same active pill
  'html.fx3shop body #ulTabs{grid-template-columns:repeat(2,minmax(0,1fr))!important}',
  'html.fx3nodev body #lvBtn,html.fx3nodev body #lvPanel{display:none!important}',
].join('\n');
// FIX-1204 (Khai 04/12 "để lại nút level"): a TEST build (TestFlight) keeps the level picker on: build with env DEV_PICKER=1
// (tools/build-main.js passes the environment on) and the picker shows unless ?dev=0. Unset (App Store build) = byte-identical to before.
const DEVPICK = process.env.DEV_PICKER === '1';
const head = MARK + '<style id="fx1203dCss">\n' + css + '\n</style>\n<script>/* fx1203d: store build (main/fx1203d-patch.js) */(function(){try{var q=new URLSearchParams(location.search),h=document.documentElement;' +
  'if(q.get("fx1203d")==="0")return;if(q.get("shop")!=="1"&&!(window.CB_MON&&window.CB_MON.shop))h.classList.add("fx3shop");' + (DEVPICK ? 'if(q.get("dev")==="0")h.classList.add("fx3nodev");' : 'if(q.get("dev")!=="1")h.classList.add("fx3nodev");') +
  // the picker's two Vietnamese labels in English (only seen with ?dev=1)
  'document.addEventListener("DOMContentLoaded",function(){var c=document.getElementById("lvClose"),p=document.querySelector("#lvPanel h3");if(c)c.setAttribute("aria-label","Close");if(p)p.textContent="Pick a level to test";});}catch(e){}})();</script>\n';
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1203d.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + head + out.slice(t);
fs.writeFileSync(OUT, out);
console.log((DEVPICK ? 'DEV_PICKER=1 (level picker ON) ' : '') + 'ok   store build: Shop tab / coin + / Daily / No Ads / Restore / Fail Offer hidden, MORE SOON -> CITY LIMITS, dev picker only with ?dev=1  -> ' + path.basename(OUT));
