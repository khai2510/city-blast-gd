#!/usr/bin/env node
/* City Blast! ART workspace PREVIEW wrapper (ws-art branch only; NOT a build-main step, never in a release build).
 * Takes a finished main build and adds, at the very start of <head>:
 *   - the dev level picker on by default (#lvBtn; same as ?dev=1)
 *   - a small "ART: MỚI / CŨ" switch (top right) that reloads the page with the new Gemini art on / off
 *     (same as ?fx1203e=0).
 *   - a "Font: …" switch under it: cycles the display font (ULClean = Lilita One today) through Luckiest Guy, Titan One,
 *     Baloo 2 ExtraBold, Fredoka Bold, Bowlby One (fonts-test/, SIL OFL, from @fontsource), by re-declaring ULClean last. The choice is kept in localStorage + window.name, because query params may not
 *     reach the page inside the artifact viewer.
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
const FONTS = [['Lilita One (gốc)', null], ['Luckiest Guy', 'luckiest-guy'], ['Titan One', 'titan-one'], ['Baloo 2', 'baloo-2-800'], ['Fredoka', 'fredoka-700'], ['Bowlby One', 'bowlby-one']]
  .map(([n, f]) => [n, f ? 'data:font/woff2;base64,' + fs.readFileSync(path.join(FD, f + '.woff2')).toString('base64') : null]);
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
if(F[fi][1]){var st=document.createElement("style");st.textContent='@font-face{font-family:"ULClean";font-weight:100 900;font-style:normal;font-display:block;src:url("'+F[fi][1]+'") format("woff2")}';document.body.appendChild(st)}
var c=document.createElement("button");c.id="fontWsBtn";c.textContent="Font: "+F[fi][0];c.title="Đổi font chữ to (chỉ bản xem thử)";
c.style.cssText="position:fixed;z-index:2147483647;right:calc(6px + env(safe-area-inset-right));bottom:calc(112px + env(safe-area-inset-bottom));font:700 11px/1 system-ui,sans-serif;padding:0 8px;height:36px;border-radius:10px;border:2px solid #1d2a4a;color:#fff;opacity:.85;cursor:pointer;background:#1d2a4a";
c.addEventListener("click",function(e){e.stopPropagation();try{localStorage.setItem("cbFontWs",String((fi+1)%F.length))}catch(x){}location.reload()});
document.body.appendChild(c)}
if(document.body)ui();else document.addEventListener("DOMContentLoaded",ui)})();`;
src = src.replace(m[0], m[0] + '\n' + MARK + '\n<script>' + JS + '</script>\n');
fs.writeFileSync(OUT, src);
console.log('ok   art WS preview: level picker on, ART new/old switch  -> ' + OUT);
