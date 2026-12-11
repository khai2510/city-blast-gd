#!/usr/bin/env node
/* City Blast! MAIN build step "fx1203e" (FIX-1203e, Khai 03/12: a TEST build with the new Gemini art, "see how it looks in the game
 * before we make more art"; view only, LAST). Reuses the gem-art mechanism (src/gemart: html.gem skin, --gm-* slots, GEM_TEX ->
 * FD_MAT member textures) with the new art in src/gemart/assets-1203e (made by src/gemart/prep1203e.py; IDs from the TASKS sheet):
 *   <head> (before <title>): window.FX3E_ON + html.fx3e (unless ?fx1203e=0), the CSS: the --gm-* slots re-pointed at the new UI kit,
 *     slices fitted to the new images, new slots (round-button glyphs, coin / level pills, tab bar, selected tab, tab icons, speech
 *     bubble, hand, avatar, Home layers, map nodes)
 *   gem-art's flag: on by default while FX3E_ON (?art=0 still turns the skin off)
 *   GEM_TEX: the new textures T01-T07 (+ T09 lot dirt, T10 lawn) while FX3E_ON; no C01 sky band (the game's own sky stays)
 *   after gem-art engine part 1: T07 on the timber family, T09 / T10 on the lot / lawn tiles
 *   inside main(): main/fx1203e.js (Home layers H01-H09 / L14, --gh sizing for the new 9-slice slots, __blast.fx1203e)
 * ?fx1203e=0 = off (today's build exactly: no class, GEM_ART false, old GEM_TEX). Anchors found exactly once, else exit 1.
 *   node main/fx1203e-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1203e-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
let src = fs.readFileSync(IN, 'utf8');
const MARK = '<!-- main/fx1203e.js -->';
if (src.includes(MARK)) { console.error('already patched (fx1203e): ' + IN); process.exit(1); }
const once = (a, what) => { const n = src.split(a).length - 1; if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor ' + (what || JSON.stringify(a.slice(0, 80)))); process.exit(1); } };
const A_MAIN = '\n} // main\n', A_FLAG = 'var on = q === "1" || (q !== "0" && false);', A_SKY = 'var LA_SKY = { r:200, rep:6, y0:-1.2 }; if(window.GEM_ART) LA_SKY.rep = 20;',
  A_TEX = '\nvar GEM_TEX = {', A_E1 = '\n// ---- end gemart engine part 1\n';
[A_MAIN, A_FLAG, A_SKY, A_TEX, A_E1, '<title>'].forEach(a => once(a));
for (const need of ['<!-- gemart -->', '<!-- main/fx1203d.js -->', 'id="ulPlate"', 'u2Hero', 'class="ulAv"', 'id="ulTabs"', '#inMom{', 'id="hand"', 'id="lvPill"', 'id="coinPill"', 'timber: { tex:"timber"'])
  if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
// ---- assets
const AD = process.env.FX3E_ASSETS ? path.resolve(process.env.FX3E_ASSETS) : path.join(__dirname, '..', 'gemart', 'assets-1203e'), meta = JSON.parse(fs.readFileSync(path.join(AD, 'assets.json'), 'utf8'));
const uri = (n) => { if (!meta[n]) { console.error('missing asset ' + n + ' (run src/gemart/prep1203e.py)'); process.exit(1); } return 'data:image/webp;base64,' + fs.readFileSync(path.join(AD, n + '.webp')).toString('base64'); };
const H2 = (n) => Math.round(meta[n].h / 2);
// ---- CSS (all under html.fx3e; .gem as well where it re-points a gem-art slot, so it wins over gemart.css by specificity)
const G = 'html.fx3e.gem body ', E = 'html.fx3e body ';
const slots = ['btn-green', 'btn-green-press', 'btn-green-off', 'btn-blue', 'btn-cream', 'btn-round', 'tog-on', 'tog-off', 'bar-track', 'bar-fill', 'panel', 'ribbon',
  'ic-ball', 'ic-net', 'ic-sky', 'ic-lock', 'ic-tnt', 'ic-coin'];
const gm = { 'btn-green': 'green', 'btn-green-press': 'green-press', 'btn-green-off': 'green-off', 'btn-blue': 'blue', 'btn-cream': 'cream', 'btn-round': 'round', 'tog-on': 'tog-on', 'tog-off': 'tog-off',
  'bar-track': 'track', 'bar-fill': 'fill', 'panel': 'panel', 'ribbon': 'ribbon', 'ic-ball': 'ball', 'ic-net': 'net', 'ic-sky': 'sky', 'ic-lock': 'lock', 'ic-tnt': 'tnt', 'ic-coin': 'coin' };
const fx = ['ic-gear', 'ic-back', 'ic-close', 'pill-coin', 'pill-level', 'tabbar', 'tab-on', 'bubble', 'ic-hand', 'ic-star', 'tab-home', 'tab-map', 'tab-upg', 'hm-ground', 'hm-skyline', 'hm-crane',
  'hm-building', 'hm-fence', 'hm-pile', 'hm-shop', 'hm-cloud', 'hm-taxi', 'hm-avatar', 'node-open', 'node-cur', 'node-lock', 'node-boss', 'tag-hard'];
const vars = 'html.fx3e.gem,html.fx3e{' + slots.map(n => '--gm-' + gm[n] + ':url("' + uri(n) + '")!important;').join('') +
  '--ul-ic-tnt:var(--gm-tnt)!important;--ul-ic-ball:var(--gm-ball)!important;' + fx.map(n => '--fx3e-' + n + ':url("' + uri(n) + '");').join('') + '--ul-hp:var(--fx3e-hm-ground)!important}';
const pill = (sel, n, w) => sel.split(',').map(s => G + s).join(',') + '{background:none!important;box-shadow:none!important;border-color:transparent!important;border-style:solid!important;' +
  'border-image:var(--fx3e-' + n + ') 0 ' + H2(n) + ' fill/0 ' + (w || 'calc(var(--gh,48px)*.5)') + '/0 stretch!important}';   // 3-slice (ends + middle), no horizontal seam (Khai 04/12)
const HOME = process.env.FX3E_HOME !== 'off';   // FX3E_HOME=off (Khai 04/12): the Home scene stays the game's own; only the UI on top is re-skinned
const css = [HOME ? vars : vars.replace('--ul-hp:var(--fx3e-hm-ground)!important', ''),
  // ---- 1. UI kit: gem-art slots, slices fitted to the new images (caps = half the image height)
  G + '.big.mint,' + G + '.big.go,' + G + '#inCard .inB,' + G + '#result .card .big:not(.sec):not(.gold):not(.red):not(.hard){border-image-slice:0 ' + H2('btn-green') + ' fill!important;border-image-width:0 calc(var(--gh,60px)*.5)!important}',
  G + '.big.mint:active,' + G + '.big.go:active,' + G + '#inCard .inB:active{border-image-slice:0 ' + H2('btn-green-press') + ' fill!important;border-image-width:0 calc(var(--gh,60px)*.5)!important}',
  G + '.big.mint:disabled,' + G + '.big.mint.cant,' + G + '.big.go:disabled,' + G + '.big.cant{border-image-slice:0 ' + H2('btn-green-off') + ' fill!important;border-image-width:0 calc(var(--gh,60px)*.5)!important}',
  // Settings DONE: a later rule (fx1202b UX-138) wins over gemart.css's; the same green pill here
  G + '#settings #setClose.big{background:none!important;box-shadow:none!important;border-color:transparent!important;border-style:solid!important;border-image:var(--gm-green) 0 ' + H2('btn-green') + ' fill/0 calc(var(--gh,60px)*.5)/0 0 calc(var(--gh,60px)*.06) 0 stretch!important}',
  G + '#settings #setClose.big::before,' + G + '#settings #setClose.big::after{background:none!important;box-shadow:none!important;border:0!important}',
  G + '.big.sec{border-image-slice:0 ' + H2('btn-blue') + ' fill!important;border-image-width:0 calc(var(--gh,60px)*.5)!important}',
  G + '.pillbtn:not(.warn),' + G + '.pmRow{border-image-slice:0 ' + H2('btn-cream') + ' fill!important;border-image-width:0 calc(var(--gh,60px)*.5)!important}',
  G + '#meter,' + G + '#rMeter{border-image-slice:' + H2('bar-track') + ' fill!important}',
  G + '#mFill,' + G + '#result #rmFill{border-image-slice:' + H2('bar-fill') + ' fill!important}',
  G + '#settings .card,' + G + '#result .card,' + G + '.bcard,' + G + '#inCard{border-image-slice:' + Math.round(meta.panel.w * 0.2) + ' fill!important;border-image-width:44px!important;border-image-outset:10px!important}',
  G + '#result #rTitle,' + G + '#result #rTitle.no,' + G + '.bhead,' + G + '#settings .chead{border-image-slice:0 ' + Math.round(meta.ribbon.w * 0.24) + ' fill!important}',
  G + '.tog .sw,' + G + '.pmRow .sw{width:52px!important;height:32px!important}',
  // round buttons: the new disc + the new white glyph (gear / back / close), the old svg glyph hidden
  [['#gearBtn', 'ic-gear'], ['#cmBack', 'ic-back'], ['#shopBack,#bbClose,#bpClose,.round.bx', 'ic-close']].map(([s, n]) =>
    s.split(',').map(x => G + x).join(',') + '{background:var(--fx3e-' + n + ') 50% 47%/56% no-repeat,var(--gm-round) center/100% 100% no-repeat!important;border-color:transparent!important;box-shadow:none!important}' +
    s.split(',').map(x => G + x + ' .i,' + G + x + ' svg').join(',') + '{opacity:0!important}').join('\n'),
  // in-level gear: the disc is #pauseBtn::before (polish / rs-look), the glyph goes on that disc
  // in-level gear: the disc is #pauseBtn::before (polish / rs-look), the glyph goes on that disc (Khai 22/11 sflay S2: Pause / Settings = gear;
  // UX-163 'pause glyph' is waiting for Khai's choice, Planner art-meter-1206)
  G + '#top #pauseBtn{background:none!important}' + G + '#top #pauseBtn .i,' + G + '#top #pauseBtn svg{opacity:0!important}',
  G + '#top #pauseBtn::before{background:var(--fx3e-ic-gear) 50% 47%/56% no-repeat,var(--gm-round) center/100% 100% no-repeat!important;border:0!important;box-shadow:none!important}',
  // coin pills (Home, Map, level HUD, Upgrades) and the level pill
  pill('#ulTop #hCoins,#cmCoins,#coinPill,#shopCoins', 'pill-coin'),
  pill('#lvPill', 'pill-level'),
  G + '#lvPill,' + G + '#lvPill *{color:#fff!important}',
  // tab bar and the selected tab
  G + '#ulTabs{background:none!important;box-shadow:none!important;border-color:transparent!important;border-image:var(--fx3e-tabbar) ' + H2('tabbar') + ' fill/34px/0 stretch!important}',
  G + '#ulTabs .ulTab.on{background:none!important;box-shadow:none!important;border-color:transparent!important;border-style:solid!important;border-image:var(--fx3e-tab-on) ' + Math.round(meta['tab-on'].h * 0.42) + ' fill/22px/0 stretch!important}',
  // ---- 2. icons: tab icons, hand, the round avatar
  G + '#toHome .u2ic{background-image:var(--fx3e-tab-home)!important}' + G + '#toShop .u2ic{background-image:var(--fx3e-tab-upg)!important}' + G + '#toMap .ic{background-image:var(--fx3e-tab-map)!important;background-size:contain!important}',
  G + '#ulTabs .u2ic{filter:drop-shadow(0 3px 2px rgba(9,24,72,.5))!important}',
  G + '#uicMapB i{background-image:var(--fx3e-tab-map)!important;background-size:contain!important;background-repeat:no-repeat!important;background-position:center!important}',
  G + '#hand{background:var(--fx3e-ic-hand) center/contain no-repeat!important}' + G + '#hand svg{opacity:0!important}',
  G + '.ulAv{background:#5FB4F5 var(--fx3e-hm-avatar) 50% 30%/112% no-repeat!important}',
  // speech bubble (L1 "Double-tap!" / L6 "Swipe to turn" label): the bubble 9-slice, the tail bottom-left
  G + '#inMom:not(.look){background:none!important;box-shadow:none!important;border-color:transparent!important;border-style:solid!important;' +
    'border-image:var(--fx3e-bubble) ' + Math.round(meta.bubble.h * 0.3) + ' ' + Math.round(meta.bubble.w * 0.2) + ' ' + Math.round(meta.bubble.h * 0.45) + ' fill/16px 22px 26px 22px/0 stretch!important;padding:8px 18px 18px!important}',
  // the TNT chip corner sticker of gem-art is not used: the new TNT icon is the chip's own dot (--ul-ic-tnt)
  G + '#chips .chip[data-k="tnt"]::after{display:none!important}',
  ...(HOME ? [
  // ---- 4. Home rebuilt from pieces (layers made by main/fx1203e.js inside #ulPlate, plate px 864 x 1536)
  E + '#ulPlate{background:none!important}',
  E + '#ulPlate #u2Hero{display:none!important}' + E + '.fq9t{display:none!important}',
  E + '#fx3eHome{position:absolute;left:0;top:0;width:864px;height:1536px;pointer-events:none}',
  E + '#fx3eHome i{position:absolute;display:block;background:center/100% 100% no-repeat}',
  E + '#fx3eHome .sk{left:-84px;top:232px;width:1032px;height:256px;background-image:var(--fx3e-hm-skyline);opacity:.95}',
  E + '#fx3eHome .gr{left:0;top:390px;width:864px;height:1548px;background-image:var(--fx3e-hm-ground);-webkit-mask-image:linear-gradient(transparent,#000 70px);mask-image:linear-gradient(transparent,#000 70px)}',
  E + '#fx3eHome .c1{left:-30px;top:178px;width:240px;height:169px;background-image:var(--fx3e-hm-cloud)}',
  E + '#fx3eHome .c2{left:640px;top:120px;width:190px;height:134px;background-image:var(--fx3e-hm-cloud);opacity:.92}',
  E + '#fx3eHome .sh{left:-40px;top:470px;width:230px;height:278px;background-image:var(--fx3e-hm-shop)}',
  E + '#fx3eHome .fe{left:96px;top:640px;width:300px;height:71px;background-image:var(--fx3e-hm-fence);transform:rotate(-27deg)}',
  E + '#fx3eHome .pi{left:636px;top:800px;width:170px;height:156px;background-image:var(--fx3e-hm-pile)}',
  E + '#fx3eHome .cr{left:372px;top:236px;width:390px;height:521px;background-image:var(--fx3e-hm-crane)}',
  E + '#fx3eHome .bu{left:262px;top:500px;width:350px;height:434px;background-image:var(--fx3e-hm-building)}',
  E + '#fx3eHome .bu::before{content:"";position:absolute;left:4%;width:92%;top:86%;height:16%;z-index:-1;border-radius:50%;background:radial-gradient(closest-side,rgba(62,40,10,.4),rgba(62,40,10,0))}',
  E + '#fx3eHome .tx{left:30px;top:1180px;width:200px;height:173px;background-image:var(--fx3e-hm-taxi)}'
  ] : []),
  // ---- 5. map: nodes (open / current / locked / boss) and the Hard tag
  G + '.cmN:not(.boss){background:var(--fx3e-node-open) center/100% 100% no-repeat!important;border-color:transparent!important;box-shadow:none!important}',
  G + '.cmN.cur:not(.boss){background-image:var(--fx3e-node-cur)!important;filter:drop-shadow(0 0 14px rgba(255,220,90,.85))}',
  G + '.cmN.lock:not(.boss){background-image:var(--fx3e-node-lock)!important}' + G + '.cmN.lock::after{background-image:var(--gm-lock)!important;filter:none!important}',
  G + '.cmN.hard:not(.boss):not(.lock):not(.cur){filter:hue-rotate(40deg) saturate(1.1)}',
  G + '.cmN .hd{background:var(--fx3e-tag-hard) center/100% 100% no-repeat!important;-webkit-text-stroke:5px #7A3A0C!important;padding:6px 0 5px!important}',
  G + '.cmN.boss:not(.lock){background-image:var(--fx3e-node-boss)!important}',
].join('\n');
const TEX = {};
for (const [k, n] of [['glass', 'tx-glass'], ['brick', 'tx-brick'], ['concrete', 'tx-concrete'], ['steel', 'tx-steel'], ['stone', 'tx-stone'], ['pier', 'tx-pier'], ['wood', 'tx-wood']].concat(process.env.FX3E_GROUND === 'off' ? [] : [['dirt', 'tx-dirt'], ['grass', 'tx-grass']]).concat([['tnt', 'ic-tnt']]))   // FX3E_GROUND=off (Khai 04/12): the level ground (lot / lawn) is gameplay scope, it stays the game's own
  TEX[k] = { w: meta[n].w, h: meta[n].h, src: uri(n) };
const ID = {}; Object.keys(meta).forEach(n => { ID[n] = meta[n].id; });
const head = MARK + '\n<script>/* fx1203e: Gemini art test (main/fx1203e-patch.js); ?fx1203e=0 = off */(function(){try{var q=new URLSearchParams(location.search);' +
  'window.FX3E_ON=q.get("fx1203e")!=="0";if(window.FX3E_ON)document.documentElement.classList.add("fx3e");window.FX3E_NOHOME=' + (HOME ? 'false' : 'true') + ';window.FX3E_IDS=' + JSON.stringify(ID) + ';}catch(e){}})();</script>\n' +
  '<style id="fx1203eCss">\n' + css + '\n</style>\n';
const eng = '\n// ---- fx1203e engine (main/fx1203e-patch.js): T07 wood on the timber family, T09 dirt on the lot, T10 grass on the lawn (FX3E_ON only)\n' +
  'if(window.FX3E_ON && GEM_ON){ if(FD.mats && FD_MAT.timber && GEM_TEX.wood){ FD_MAT.timber.tex = "gem_wood"; FD_MAT.timber.tile = [1.6, 1.6]; }\n' +
  // the levels6 / g7 member keys of the same families (render only: the hook swaps the member colour for texel x colour)
  '  if(FD.mats) [["brick", ["bk", "bkw"]], ["timber", ["wpost", "wwall", "wfloor", "post"]], ["concrete", ["cpan", "rc", "rcs"]]].forEach(function(e){ var F = FD_MAT[e[0]]; if(!F) return;\n' +
  '    e[1].forEach(function(k){ if(MEMBERS[k] && F.keys.indexOf(k) < 0 && !Object.keys(FD_MAT).some(function(n){ return FD_MAT[n].keys.indexOf(k) >= 0; })) F.keys.push(k); }); });\n' +
  // Khai 11/12 (sheet of the 15 TNT looks, pick #2): placed charges keep the Figma A2 render (FD_IMG.tnt from figmadirect). The gemart
  // I01 sprite on placed charges is opt-in only: ?tntgem=1. The UI icon (ic-tnt on the HUD tile / cards) is not this switch.
  '  if(GEM_TEX.tnt && FD_IMG.tnt && /[?&]tntgem=1(&|$)/.test(location.search)) FD_IMG.tnt = GEM_TEX.tnt;   // I01 on the placed charges only with ?tntgem=1\n' +
  '  if(GEM_TEX.dirt) FD_IMG.la_sand = GEM_TEX.dirt; if(GEM_TEX.grass && LA.ground && FD.ground) FD_IMG.grass = GEM_TEX.grass; }\n';
src = src.replace(A_FLAG, () => 'var on = q === "1" || (q !== "0" && !!window.FX3E_ON);   /* fx1203e: on with the art test */');
src = src.replace(A_SKY, () => 'var LA_SKY = { r:200, rep:6, y0:-1.2 }; if(window.GEM_ART && !window.FX3E_ON) LA_SKY.rep = 20;');
src = src.replace(A_TEX, () => '\nvar GEM_TEX = window.FX3E_ON ? ' + JSON.stringify(TEX) + ' : {');
src = src.replace(A_E1, () => A_E1 + eng);
src = src.replace(A_MAIN, () => '\n' + fs.readFileSync(path.join(__dirname, 'fx1203e.js'), 'utf8').replace(/\s+$/, '') + A_MAIN);
const t = src.indexOf('<title>'); src = src.slice(0, t) + head + src.slice(t);
fs.writeFileSync(OUT, src);
const kb = Object.values(meta).reduce((s, m) => s + m.bytes, 0) / 1024;
console.log('ok   Gemini art test (' + Object.keys(meta).length + ' assets ' + kb.toFixed(0) + ' KB; UI kit, icons, textures, Home layers, map nodes) on by default, ?fx1203e=0 = off  -> ' + path.basename(OUT));
