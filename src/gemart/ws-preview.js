#!/usr/bin/env node
/* City Blast! ART workspace PREVIEW wrapper (ws-art branch only; NOT a build-main step, never in a release build).
 * Takes a finished main build and adds, at the very start of <head>:
 *   - the dev level picker on by default (#lvBtn; same as ?dev=1)
 *   - a small "ART: MỚI / CŨ" switch (top right) that reloads the page with the new Gemini art on / off
 *     (same as ?fx1203e=0).
 *     The choice is kept in localStorage + window.name, because query params may not reach the page inside the artifact viewer.
 *   - a "Font: …" switch (bottom right): cycles headline + body font pairs (today: Lilita One + Nunito) through upright /
 *     condensed headlines with a plain body font (fonts-test/, from @fontsource), by re-declaring the game's own families
 *     "ULClean" (headline) and "Nunito" (body: <= 650 regular file, > 650 bold file) last in the document.
 * It works by answering URLSearchParams.get("dev") / get("fx1203e") before any build script reads them; a real
 * query param in the URL still wins.
 *   node gemart/ws-preview.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node gemart/ws-preview.js <in.html> <out.html>'); process.exit(2); }
let src = fs.readFileSync(IN, 'utf8');
const MARK = '<!-- gemart/ws-preview.js -->';
if (src.includes(MARK)) { console.error('already wrapped'); process.exit(1); }
const FD = path.join(__dirname, 'fonts-test');
const U = (f) => f ? 'data:font/woff2;base64,' + fs.readFileSync(path.join(FD, f + '.woff2')).toString('base64') : null;
const FONTS = [['Lilita One + Nunito (gốc)'], ['Anton + Roboto', 'anton', 'roboto'], ['Anton + Inter', 'anton', 'inter'], ['Bebas Neue + Barlow', 'bebas-neue', 'barlow'],
  ['Oswald + Inter', 'oswald-700', 'inter'], ['Barlow Condensed + Barlow', 'barlow-condensed-800', 'barlow']]
  .map(([n, h, b]) => [n, U(h), b ? U(b + '-500') : null, b ? U(b + '-800') : null]);
const TXCSS = 'html.txs body #play,html.txs body #ulSignT,html.txs body .chead,html.txs body #rTitle,html.txs body .bhead,html.txs body .big,html.txs body #uicMapB b,html.txs body #ulTabs span{text-transform:uppercase!important;letter-spacing:.02em!important}html.txs body #play{-webkit-text-stroke:4px rgb(20,70,15)!important;paint-order:stroke fill;text-shadow:0 .07em 0 rgb(20,70,15),0 .12em .14em rgba(0,0,0,.28)!important}html.txs body #ulSignT,html.txs body .big,html.txs body #setClose{-webkit-text-stroke:2px rgb(20,70,15)!important;paint-order:stroke fill;text-shadow:0 .07em 0 rgb(20,70,15),0 .12em .12em rgba(0,0,0,.25)!important}html.txs body .chead,html.txs body #rTitle,html.txs body .bhead{-webkit-text-stroke:0!important;text-shadow:0 .08em 0 rgb(122,58,12),0 .14em .14em rgba(0,0,0,.25)!important}html.txs body #ulTabs span{-webkit-text-stroke:0!important;text-shadow:0 2px 0 rgb(14,36,102),0 3px 4px rgba(0,0,0,.3)!important}html.txs body #uicMapB b{-webkit-text-stroke:0!important;text-shadow:0 2px 0 rgb(14,36,102)!important}';
const m = src.match(/<head[^>]*>/i); if (!m) { console.error('MISSING <head>'); process.exit(1); }
const JS = `(function(){var K="cbArtWs",v=null;try{v=localStorage.getItem(K)}catch(e){}
if(!v){var mm=/(?:^|;)cbArtWs=(new|old)/.exec(window.name||"");if(mm)v=mm[1]}if(v!=="old")v="new";window.__artWs=v;
var real=URLSearchParams.prototype.get,u=new URLSearchParams(location.search);
URLSearchParams.prototype.get=function(k){var r=real.call(this,k);if(r!==null)return r;
if(k==="dev"&&!real.call(u,"dev"))return "1";if(k==="fx1203e"&&v==="old")return "0";return r};
function save(n){try{localStorage.setItem(K,n)}catch(e){}try{window.name=(window.name||"").replace(/(?:^|;)cbArtWs=\\w+/,"")+";cbArtWs="+n}catch(e){}}
function ui(){if(document.getElementById("artWsBtn"))return;var b=document.createElement("button");b.id="artWsBtn";
b.textContent=v==="new"?"ART: MỚI":"ART: CŨ";b.title="Đổi art mới / cũ (chỉ bản xem thử)";
b.style.cssText="position:fixed;z-index:2147483647;right:calc(6px + env(safe-area-inset-right));top:calc(98px + env(safe-area-inset-top));"+
"font:700 11px/1 system-ui,sans-serif;padding:0 8px;height:36px;border-radius:10px;border:2px solid #1d2a4a;color:#fff;opacity:.85;cursor:pointer;background:"+(v==="new"?"#2f9e44":"#6b7280");
b.addEventListener("click",function(e){e.stopPropagation();save(v==="new"?"old":"new");location.reload()});
document.body.appendChild(b);
var F=${JSON.stringify(FONTS)},fi=0;try{fi=+localStorage.getItem("cbFontWs")||0}catch(e){}if(!(fi>=0&&fi<F.length))fi=0;
var ff=function(fam,w,u){return '@font-face{font-family:"'+fam+'";font-weight:'+w+';font-style:normal;font-display:block;src:url("'+u+'") format("woff2")}'};
if(F[fi][1]){var st=document.createElement("style");st.textContent=ff("ULClean","100 900",F[fi][1])+ff("Nunito","100 650",F[fi][2])+ff("Nunito","651 900",F[fi][3]);document.body.appendChild(st)}
var c=document.createElement("button");c.id="fontWsBtn";c.textContent="Font: "+F[fi][0];c.title="Đổi cặp font tiêu đề + chữ thường (chỉ bản xem thử)";
c.style.cssText="position:fixed;z-index:2147483647;right:calc(6px + env(safe-area-inset-right));bottom:calc(112px + env(safe-area-inset-bottom));font:700 11px/1 system-ui,sans-serif;padding:0 8px;height:36px;border-radius:10px;border:2px solid #1d2a4a;color:#fff;opacity:.85;cursor:pointer;background:#1d2a4a";
c.addEventListener("click",function(e){e.stopPropagation();try{localStorage.setItem("cbFontWs",String((fi+1)%F.length))}catch(x){}location.reload()});
document.body.appendChild(c);
var tx=0;try{tx=+localStorage.getItem("cbTextWs")||0}catch(e){}if(tx===1){document.documentElement.classList.add("txs");var ts=document.createElement("style");ts.textContent=${JSON.stringify(TXCSS)};document.body.appendChild(ts)}
var d=document.createElement("button");d.id="textWsBtn";d.textContent=tx===1?"Chữ: kiểu thể loại":"Chữ: gốc";d.title="Kiểu chữ tiêu đề: gốc / HOA + bóng đổ (chỉ bản xem thử)";
d.style.cssText="position:fixed;z-index:2147483647;right:calc(6px + env(safe-area-inset-right));bottom:calc(154px + env(safe-area-inset-bottom));font:700 11px/1 system-ui,sans-serif;padding:0 8px;height:36px;border-radius:10px;border:2px solid #1d2a4a;color:#fff;opacity:.85;cursor:pointer;background:"+(tx===1?"#b45309":"#6b7280");
d.addEventListener("click",function(e){e.stopPropagation();try{localStorage.setItem("cbTextWs",tx===1?"0":"1")}catch(x){}location.reload()});
document.body.appendChild(d)}
if(document.body)ui();else document.addEventListener("DOMContentLoaded",ui)})();`;
src = src.replace(m[0], m[0] + '\n' + MARK + '\n<script>' + JS + '</script>\n');
fs.writeFileSync(OUT, src);
console.log('ok   art WS preview: level picker on, ART new/old switch, font pairs (' + FONTS.length + ')  -> ' + OUT);
