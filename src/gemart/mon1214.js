/* City Blast! Art WS 14/12: RSMON + Shop skin from the Figma polish (file RY2TMmfTP0MzVPE7A6OLbo) and the
 * shop redo brief (docs/art-shop-brief-1214.md). Skin only: it restyles and decorates the DOM that main/rsmon.js and
 * main/shop.js build, adds art (<img>) and value stickers, never changes what a button does, prices or rewards.
 * Art comes from window.__M14 (data URIs, injected before this file by the test build). ?m14=0 = off. */
(function(){
  var Q = new URLSearchParams(location.search); if(Q.get("m14") === "0") return;
  var A = window.__M14 || {}; if(!A.panel) return;
  var u = function(k){ return 'url("' + A[k] + '")'; };
  var INK = "#3A2E54";
  var GREEN = "border:solid transparent!important;border-width:0 28px!important;border-image:" + u("K-BTNGREEN") + " 0 81 fill/0 28px stretch!important;background:none!important;box-shadow:none!important;";
  var BTXT = "font:400 30px/1 'Bebas Neue',ULClean,system-ui!important;letter-spacing:.5px;color:#fff!important;-webkit-text-stroke:2.5px #14460F;paint-order:stroke fill;";
  var BLUE = "border:solid transparent!important;border-width:0 30px!important;border-image:" + u("btn-blue") + " 0 76 fill/0 30px stretch!important;background:none!important;box-shadow:none!important;";
  var RAYS = "repeating-conic-gradient(from 0deg,rgba(255,241,184,.22) 0 9deg,rgba(255,241,184,0) 9deg 22.5deg)";
  var css = [
  /* --- RSMON pop-ups: game panel, title ribbon, game buttons */
  "#rsmPop{background:radial-gradient(ellipse at 50% 45%,rgba(14,24,70,.74),rgba(5,9,28,.9))!important}",
  "#rsmPop .card{border:solid transparent!important;border-width:44px!important;border-image:" + u("panel") + " 77 fill/44px/10px stretch!important;background:none!important;padding:34px 0 4px!important;margin-top:40px;font:700 17px/1.35 Barlow,system-ui!important;color:" + INK + "!important;width:min(345px,100%)!important;box-sizing:border-box}",
  "#rsmPop h3{position:absolute;left:50%;top:-82px;transform:translateX(-50%);width:300px;height:96px;margin:0!important;background:" + u("ribbon") + " center/contain no-repeat;display:flex;align-items:center;justify-content:center;padding-bottom:12px;box-sizing:border-box;font:400 34px/1 'Bebas Neue',ULClean,system-ui!important;color:#fff!important;-webkit-text-stroke:3px #7A2E0A;paint-order:stroke fill;text-transform:uppercase}",
  "#rsmPop .x{top:-62px!important;right:-52px!important;width:48px!important;height:48px!important;font-size:0!important;background:" + u("ic-close") + " center/22px no-repeat," + u("btn-round") + " center/contain no-repeat!important}",
  "#rsmPop .big2,#rsmCont .rsmGo{" + GREEN + BTXT + "min-height:64px!important;border-radius:0!important;margin-top:12px;display:flex;align-items:center;justify-content:center;gap:8px}",
  "#rsmPop .big2[data-a=rv]{" + BLUE + "-webkit-text-stroke-color:#12306E}",
  "#rsmPop .big2[disabled],#rsmCont .rsmGo[disabled]{filter:grayscale(1) brightness(.85);opacity:.8}",
  "#rsmPop .lnk{color:#2E3F8F!important;text-decoration:underline;font:700 17px/1 Barlow,system-ui!important}",
  "#rsmPop .bar{height:26px!important;border-radius:13px!important;background:linear-gradient(#26328A,#1A2466)!important;border:3px solid #5B6FC9!important;padding:2px;box-sizing:border-box}",
  "#rsmPop .bar i{border-radius:9px;background:linear-gradient(#FF9B4A,#E4571B)!important}",
  ".m14well{background:linear-gradient(#fff,#FFF6E2);border:2px solid #E8D5A8;border-radius:22px;padding:14px 12px;margin:0 0 6px;box-shadow:inset 0 3px 4px rgba(201,174,120,.35)}",
  ".m14hero{display:block;margin:0 auto 4px;max-width:100%;filter:drop-shadow(0 6px 6px rgba(58,46,84,.25))}",
  ".m14num{position:relative;display:inline-block}.m14num b{position:absolute;left:0;right:0;top:30%;font:400 52px/1 'Bebas Neue',ULClean;color:#fff;-webkit-text-stroke:3px #A82A1F;paint-order:stroke fill}",
  ".m14ic{width:30px;height:30px;object-fit:contain;flex:none}",
  "#rsmPop .grid{gap:12px!important}",
  "#rsmPop .grid button{min-height:96px!important;border:0!important;border-radius:14px!important;background:" + u("M-CARD") + " center/contain no-repeat!important;color:transparent!important}",
  "#rsmPop .grid button.open{background:" + u("M-CARDFRONT") + " center/contain no-repeat!important;color:" + INK + "!important;font:400 20px/1.1 'Bebas Neue',ULClean!important;opacity:.6}",
  "#rsmPop .grid button.mine{opacity:1;outline:0!important;filter:drop-shadow(0 0 10px #FFC633)}",
  "#rsmPop .steps span{font-size:0!important;width:26px;height:26px;border-radius:50%;background:#E6D6B0;display:inline-block}#rsmPop .steps span.on{background:linear-gradient(#FFA24A,#E8661C)}",
  "#rsmPop .steps span.m14c{width:34px;height:34px;margin-top:-4px;border-radius:0;background:" + u("M-CHEST") + " center/contain no-repeat}",
  "#rsmPop .pigAmt{font:400 46px/1 'Bebas Neue',ULClean!important;color:" + INK + "}",
  /* --- lose card: +5 TNT medallion, pack art */
  "#rsmCont .m14med{display:block;width:84px;height:84px;margin:4px auto 0;object-fit:contain}",
  "#rsmCont .need{color:" + INK + "!important}",
  "#rsmCar{gap:10px!important}#rsmCar .pk{flex:1 1 0!important;min-width:0!important}#rNext.sh2Sec2{color:#4A3F5C!important}#rsmBbRv{margin-top:12px!important}",
  "#rsmCar .pk{flex:1 1 0!important;min-width:0!important;flex-direction:column;align-items:center!important;text-align:center!important;border:2px solid #E2CFA4!important;background:linear-gradient(#FFFDF6,#FBF1DA)!important;border-radius:20px!important;box-shadow:0 4px 0 #D9C393;padding:10px!important;position:relative}",
  "#rsmCar .pk div{font:600 16px/1.2 Barlow,system-ui!important;color:" + INK + "!important}#rsmCar .pk b{font:400 22px/1 'Bebas Neue',ULClean!important;margin-bottom:4px}",
  "#rsmCar .pk .m14pk{width:96px;height:86px;object-fit:contain}",
  "#rsmCar .pk button{" + GREEN + BTXT + "min-width:120px!important;min-height:52px!important;font-size:26px!important}",
  /* --- Home column: round game plates with 3D icons */
  "#rsmHome button,#rsmLives{width:64px!important;height:64px!important;min-height:64px!important;border:0!important;border-radius:50%!important;padding:0!important;font-size:0!important;color:transparent!important;box-shadow:0 4px 6px rgba(10,18,60,.35)!important;background:" + u("btn-round") + " center/contain no-repeat!important}",
  "#rsmHome button i{font-size:0!important;width:44px;height:44px;background:center/contain no-repeat}",
  "#rsmRally i{background-image:" + u("M-RALLY") + "!important}#rsmPig i{background-image:" + u("M-PIGGY") + "!important}#rsmGift i{background-image:" + u("M-GIFT") + "!important}",
  "#rsmHome .dot{font:400 16px/22px 'Bebas Neue',ULClean!important;color:#fff!important;background:#D9480F!important;border:2.5px solid #FFF8E1;box-sizing:border-box}",
  "#rsmLives{position:relative;font:400 22px/1 'Bebas Neue',ULClean!important;color:#fff!important;-webkit-text-stroke:2px #A82A1F;paint-order:stroke fill;background:" + u("M-HEART") + " center 8px/40px no-repeat," + u("btn-round") + " center/contain no-repeat!important;align-items:center;justify-content:center}",
  "#rsmLives small{position:absolute;bottom:-22px;left:50%;transform:translateX(-50%);white-space:nowrap;font:400 16px/1 'Bebas Neue',ULClean!important;-webkit-text-stroke:0;color:#fff;background:linear-gradient(#2A3C99,#1A2466);border:2px solid #6F84D8;border-radius:12px;padding:2px 7px;opacity:1!important}",
  /* --- "+1 booster free" (rewarded) on the Get more card */
  "#rsmBbRv{" + BLUE + BTXT + "-webkit-text-stroke-color:#12306E;min-height:64px;display:flex;align-items:center;justify-content:center;gap:8px;font-size:24px!important;white-space:nowrap}",
  "#rsmBbRv::before{content:'';width:34px;height:34px;background:" + u("M-ADPLAY") + " center/contain no-repeat}",
  /* --- Shop redo (brief 14/12) */
  "#sh2List{flex-direction:row!important;flex-wrap:wrap!important;justify-content:center;align-content:flex-start;gap:26px 10px!important;padding-top:14px!important}",
  "#sh2List > *{width:min(345px,100%)}",
  "#sh2List .pb{" + GREEN + BTXT + "min-width:120px!important;height:56px!important;border-radius:0!important;font-size:28px!important}",
  "#sh2List .pb.own{filter:grayscale(.6)}",
  ".sh2Sec{background:" + u("ribbon") + " center/contain no-repeat!important;height:70px!important;display:flex!important;align-items:center;justify-content:center;padding-bottom:10px;box-sizing:border-box;font:400 30px/1 'Bebas Neue',ULClean!important;color:#fff!important;-webkit-text-stroke:3px #7A2E0A;paint-order:stroke fill;border:0!important;box-shadow:none!important;margin:6px 0 -4px}",
  ".sh2Sta{position:relative;overflow:hidden;min-height:250px;border-radius:26px!important;border:4px solid #F6C33A!important;background:" + RAYS + ",radial-gradient(circle at 30% 55%,#3E5BD0,#1F3A8A 70%)!important;padding:14px!important;box-sizing:border-box;box-shadow:0 8px 0 #12245E,0 0 24px rgba(255,198,51,.45)!important}",
  ".sh2Sta h3{font:400 34px/1 'Bebas Neue',ULClean!important;color:#FFD84D!important;-webkit-text-stroke:3px #12245E;paint-order:stroke fill;text-align:right;margin:4px 6px 0!important}",
  ".sh2Sta .m14star{position:absolute;left:-6px;bottom:6px;width:190px;height:auto;filter:drop-shadow(0 8px 8px rgba(0,0,0,.35))}",
  ".sh2Sta .sh2Bdg.one{top:8px!important;right:14px!important;left:auto!important;transform:none!important}",
  ".sh2Sta .in .sh2Tile{width:44px!important;height:44px!important}.sh2Sta .in .sh2Pk img{width:70px!important;height:auto!important}",
  ".sh2Sta .in{height:auto!important;display:flex!important;gap:4px!important;margin-left:160px!important;max-width:170px;background:rgba(255,248,230,.95)!important;border-radius:18px!important;padding:6px!important;flex-wrap:wrap;justify-content:center}",
  ".sh2Sta .m14val{position:absolute;left:14px;bottom:54px;transform:rotate(-4deg);background:#2E9A3A;color:#fff;font:400 24px/1 'Bebas Neue',ULClean;padding:5px 10px;border-radius:12px;border:3px solid #FFF8E1;box-shadow:0 3px 0 #14460F;z-index:2;white-space:nowrap}",
  ".sh2Sta .pb{margin-left:auto!important;display:flex!important}",
  ".sh2NoA .ico{background:" + u("S-NOADS") + " center/contain no-repeat!important;width:84px!important;height:84px!important}",
  ".sh2Row{width:min(167px,calc(50% - 6px))!important;flex-direction:column!important;align-items:center!important;text-align:center;min-height:224px;padding:12px 8px 10px!important;gap:4px!important;border-radius:22px!important;position:relative;box-sizing:border-box}",
  ".sh2Row .sh2Pile{width:132px!important;height:104px!important;object-fit:contain;filter:drop-shadow(0 6px 6px rgba(58,46,84,.25))}",
  ".sh2Row .sh2Amt{align-items:center!important}.sh2Row .sh2Amt b{font:400 34px/1 'Bebas Neue',ULClean!important;color:" + INK + "}",
  ".sh2Row .sh2Amt span{font:700 16px/1.2 Barlow,system-ui!important;color:#2E9A3A!important}",
  ".sh2Row.best{border:4px solid #F6C33A!important;background:" + RAYS + ",linear-gradient(#FFF6D0,#FFE7A0)!important}",
  ".sh2Bun{position:relative}.sh2Bun .top .sh2Pk img{width:120px!important;height:96px!important;object-fit:contain}",
  ".sh2Bun .sh2Pk{position:relative}.sh2Bun .sh2Pk .m14pile2{position:absolute;left:50%;bottom:4px;width:104px!important;height:auto!important;transform:translateX(-50%);pointer-events:none}",
  ".sh2Bun .m14x2{position:absolute;left:10px;top:-10px;background:#2E9A3A;color:#fff;font:400 18px/1 'Bebas Neue',ULClean;padding:4px 8px;border-radius:9px;border:2.5px solid #FFF8E1;z-index:2}",
  ".sh2Bdg{font-family:'Bebas Neue',ULClean!important;font-size:16px!important;letter-spacing:.5px}",
  ".sh2Bdg:not(.pop):not(.one):not(.tmr){background:#C8400B!important}",
  "#rsmCont .rsmGo,#rsmPop .big2{white-space:nowrap;font-size:26px!important}",
  "@media (max-height:720px){#rsmCont .m14med{display:none}#rsmCar .pk .m14pk{width:64px;height:54px}#rsmCont .rsmGo{min-height:54px!important;font-size:24px!important}#rsmCar .pk div{line-height:1.15!important}#rsmCar .pk b{font-size:19px!important}#rsmCar .pk button{min-height:48px!important;font-size:22px!important}}",
  "@keyframes m14in{0%{transform:scale(.6);opacity:0}70%{transform:scale(1.05);opacity:1}100%{transform:scale(1)}}",
  "@keyframes m14flip{0%{transform:rotateY(90deg) scale(.9)}100%{transform:rotateY(0) scale(1)}}",
  "@keyframes m14pulse{0%,100%{transform:scale(1)}50%{transform:scale(1.045)}}",
  "@keyframes m14spin{to{transform:rotate(360deg)}}",
  "@keyframes m14bob{0%,100%{transform:translateY(0)}50%{transform:translateY(-5px)}}",
  "#rsmPop:not(.hidden) .card,#rsmCont:not(.hidden){animation:m14in .34s cubic-bezier(.2,.9,.3,1.2) both}",
  "#rsmCont .rsmGo:not([data-id]):not([disabled]),#rsmPop .big2[data-a=keep]:not([disabled]){animation:m14pulse 1.6s ease-in-out .6s 3}",
  "html.rm #blast,html.rm .m14bump,html.rm #rsmCont .rsmGo,html.rm #rsmPop .big2,html.rm #rsmPop .card,html.rm #rsmCont,html.rm .m14hero,html.rm .m14num,html.rm .m14med,html.rm #rsmPop .grid button,html.rm #rsmPop[aria-label=gift]::before{animation:none!important}",
  ".m14hero,.m14num,#rsmCont .m14med{animation:m14bob 2.4s ease-in-out infinite}",
  "#rsmPop .grid button.open{animation:m14flip .32s ease-out both}",
  "#rsmPop[aria-label=gift]{background:radial-gradient(circle at 50% 42%,#5FB6FF 0,#2F7BE0 45%,#1A3F9E 100%)!important}",
  "#rsmPop[aria-label=gift]::before{content:'';position:absolute;left:50%;top:42%;width:170vmax;height:170vmax;margin:-85vmax 0 0 -85vmax;background:repeating-conic-gradient(rgba(255,255,255,.13) 0 10deg,transparent 10deg 20deg);animation:m14spin 40s linear infinite;pointer-events:none}",
  "#rsmPop[aria-label=gift] .card{border-image:none!important;border:0!important;background:none!important;box-shadow:none!important;position:relative}",
  "#rsmPop[aria-label=gift] .card h3{background:none!important;font:400 56px/1 'Bebas Neue',ULClean!important;color:#FFD84A!important;-webkit-text-stroke:4px #7A3B00;paint-order:stroke fill;text-shadow:0 5px 0 #7A3B00;padding:0!important;margin:0 0 6px!important;height:auto!important;width:auto!important}",
  "#rsmPop[aria-label=gift] .card p{color:#fff!important;font:700 18px/1.3 Barlow,system-ui!important;text-shadow:0 2px 0 #12306E}",
  "#rsmPop[aria-label=gift] .grid{gap:14px!important}",
  "#rsmPop[aria-label=gift] .card h3{white-space:nowrap!important;max-width:none!important}#rsmPop[aria-label=gift] .card .x{position:fixed!important;top:max(56px,env(safe-area-inset-top));right:16px!important;left:auto!important}",
  "#rsmPop[aria-label=gift] .grid button:not(.open){filter:drop-shadow(0 0 0 #FFD84A) drop-shadow(0 0 8px rgba(255,216,74,.75)) drop-shadow(0 6px 0 rgba(10,30,90,.45))!important}",
  "#rsmPop[aria-label=gift] .grid button.open{font-size:18px!important;line-height:1.05!important;padding:0 8px!important;white-space:normal!important;overflow-wrap:anywhere;display:flex!important;align-items:center;justify-content:center;text-align:center;overflow:hidden}",
  "#rsmPop[aria-label=gift] .grid button{min-height:118px!important;filter:drop-shadow(0 6px 0 rgba(10,30,90,.45))}",
  ".m14tmr{display:inline-flex;align-items:center;gap:6px;margin-top:6px;padding:3px 12px 3px 4px;border-radius:14px;background:#2B2140;color:#fff;font:400 20px/1 'Bebas Neue',ULClean}.m14tmr img{width:22px;height:22px}",
  "#rsmCont .m14well{padding:8px 12px 10px;margin:6px 0 0}#rsmCont .m14well .m14med{width:104px;height:104px;margin:0 auto}",
  "@media (prefers-reduced-motion:reduce){#rsmPop .card,#rsmCont,#rsmCont .rsmGo,#rsmPop .big2,.sh2Sta .pb,.m14hero,.m14num,#rsmCont .m14med,#rsmPop .grid button,#rsmPop[aria-label=gift]::before{animation:none!important}}",
  "@media (max-height:720px){#rsmCont .m14well{display:none}#rsmPop[aria-label=gift] .card h3{font-size:44px!important}#rsmPop[aria-label=gift] .grid button{min-height:96px!important}}",
  "html.m14play canvas{filter:saturate(1.3) contrast(1.04) brightness(1.05)}",
  "#bottom .bst{border-radius:50%!important;border:3px solid #fff!important;box-shadow:0 5px 0 var(--m14d),0 8px 14px rgba(20,30,80,.35)!important;background:radial-gradient(circle at 35% 28%,#fff8 0 18%,transparent 19%),radial-gradient(circle at 50% 40%,var(--m14a),var(--m14b))!important}",
  "#bottom .bst[data-k=wreck],#bPick .bpt[data-k=wreck]{--m14a:#FFB061;--m14b:#F06A1E;--m14d:#A8410C}#bottom .bst[data-k=net],#bPick .bpt[data-k=net]{--m14a:#8BEA6A;--m14b:#2FA83A;--m14d:#1B6E24}#bottom .bst[data-k=sky],#bPick .bpt[data-k=sky]{--m14a:#C59BFF;--m14b:#7A45E0;--m14d:#4B2399}",
  "#bottom .bst:disabled{filter:grayscale(.5) brightness(.95)}#bottom .bst:active{transform:scale(.9)!important;transition:transform .08s}",
  "#blast:not(:disabled){filter:saturate(1.7) brightness(1.12) hue-rotate(-8deg);animation:m14pulse 1.4s ease-in-out infinite}",
  "#meter{filter:saturate(1.25)}",
  "@keyframes m14pop{0%{transform:scale(1)}40%{transform:scale(1.18)}100%{transform:scale(1)}}.m14bump{animation:m14pop .3s ease-out}",
  "@media (prefers-reduced-motion:reduce){#blast{animation:none!important}.m14bump{animation:none!important}}",
  "#rsmHome{gap:18px!important}#rsmHome button,#rsmLives{width:68px!important;height:68px!important;min-height:68px!important}#ulPlate .ulBub{width:130px!important;height:130px!important;min-width:0!important;min-height:0!important}",
  "html body #bottom .bst.bst.bst{width:70px!important;height:70px!important;min-width:70px!important}",
  "#rsmPop .big2{min-height:70px!important;margin-top:22px!important}#rsmPop .m14well + .big2{margin-top:16px!important}",
  "#rsmPop[aria-label=lives] .m14hero{width:88px!important}#rsmPop[aria-label=lives] .m14num b{font-size:42px}#rsmPop .m14well{padding:10px 12px!important}#rsmPop[aria-label=lives] .m14well p{display:none}",
  "#rsmPop[aria-label=gift] .grid{grid-template-columns:repeat(3,100px)!important;justify-content:center}#rsmPop[aria-label=gift] .grid button{min-height:150px!important}#rsmPop[aria-label=gift] .card{margin-top:-12px!important}#rsmPop[aria-label=gift] .card h3{margin-bottom:0!important}#rsmPop[aria-label=gift] .card p{margin:2px 0 10px!important}",
  "#rsmCont .rsmGo{min-height:74px!important;max-width:290px;box-sizing:border-box;margin-left:auto!important;margin-right:auto!important;width:100%}",
  "html body #bPick .bpt.bpt{border-radius:50%!important;border:3px solid #fff!important;box-shadow:0 5px 0 var(--m14d),0 8px 14px rgba(20,30,80,.3)!important;background:radial-gradient(circle at 35% 28%,#fff8 0 18%,transparent 19%),radial-gradient(circle at 50% 40%,var(--m14a),var(--m14b))!important}"
  ].join("\n");
  var st = document.createElement("style"); st.id = "m14Css"; st.textContent = css; document.head.appendChild(st);

  var img = function(k, cls, w){ var i = document.createElement("img"); i.alt = ""; i.src = A[k]; i.className = cls; if(w) i.style.width = w + "px"; return i; };

  // in-level: colour grade only while a level is on screen; bump the TNT chip when its count changes
  var lastT = null;
  setInterval(function(){
    var b = document.getElementById("blast"), on = !!(b && b.getBoundingClientRect().width);
    document.documentElement.classList.toggle("m14play", on);
    var c = document.querySelector('#chips .chip[data-k=tnt]'); if(!c) return; var t = c.getAttribute("aria-label");
    if(lastT !== null && t !== lastT){ c.classList.remove("m14bump"); void c.offsetWidth; c.classList.add("m14bump"); } lastT = t;
  }, 150);
  // --- RSMON pop-ups: hero art per kind, inside a light well
  function decoPop(){
    var pop = document.getElementById("rsmPop"); if(!pop || pop.classList.contains("hidden")) return;
    var card = pop.querySelector(".card"); if(!card || card.dataset.m14) return; card.dataset.m14 = "1";
    var kind = pop.getAttribute("aria-label"), h3 = card.querySelector("h3"), p = card.querySelector("p");
    var well = document.createElement("div"); well.className = "m14well";
    if(kind === "lives"){ var n = (p && /(\d+) of 5/.exec(p.textContent) || [0, 0])[1]; var w = document.createElement("span"); w.className = "m14num"; var tm = p && /next in ([0-9:]+)/.exec(p.textContent); w.appendChild(img(+n < 5 ? "M-HEARTPLUS" : "M-HEART", "m14hero", 112)); var b = document.createElement("b"); b.textContent = n; w.appendChild(b); well.appendChild(w); if(tm){ var t = document.createElement("div"); t.className = "m14tmr"; t.appendChild(img("M-CLOCK", "")); t.appendChild(document.createTextNode("Next heart " + tm[1])); var tw = document.createElement("div"); tw.appendChild(t); well.appendChild(tw); p.textContent = p.textContent.replace(/\s*·\s*next in [0-9:]+/, ""); } }
    else if(kind === "piggy"){ var box = document.createElement("div"); box.style.cssText = "position:relative;height:150px"; var pig = img("M-PIGGY", "", 120); pig.style.cssText = "position:absolute;left:50%;top:0;transform:translateX(-50%);width:120px"; var pile = img("M-COINPILE", "", 220); pile.style.cssText = "position:absolute;left:50%;bottom:0;transform:translateX(-50%);width:220px"; box.appendChild(pile); box.appendChild(pig); well.appendChild(box); }
    else if(kind === "rally" || kind === "warn"){ well.appendChild(img("M-RALLY", "m14hero", 88)); }
    else if(kind === "gift"){ well = null; }
    else well = null;
    if(well){ if(p && kind !== "piggy") well.appendChild(p); if(h3 && h3.nextSibling) card.insertBefore(well, h3.nextSibling); else card.appendChild(well); }
    // Crew Rally: chests at 3 / 5 / 7 in the step row
    var sp = card.querySelectorAll(".steps span"); [3, 5, 7].forEach(function(k){ if(sp[k - 1]) sp[k - 1].classList.add("m14c"); });
    // + / refill / ad buttons get their icon
    card.querySelectorAll(".big2").forEach(function(bt){ var a = bt.dataset.a; if(a === "rv"){ bt.textContent = bt.textContent.replace("▶", "").trim(); bt.insertBefore(img("M-ADPLAY", "m14ic"), bt.firstChild); } else if(a === "refill"){ bt.insertBefore(img("ic-coin", "m14ic"), bt.firstChild); } });
  }
  // --- lose card: medallion + pack art
  function decoCont(){
    var c = document.getElementById("rsmCont"); if(!c || c.classList.contains("hidden")) return;
    var go = c.querySelector(".rsmGo"); if(go && !c.querySelector(".m14med")){ var wl = document.createElement("div"); wl.className = "m14well"; wl.appendChild(img("M-TNT5", "m14med")); c.insertBefore(wl, go); }
    if(go && !go.querySelector(".m14ic")) go.insertBefore(img("ic-coin", "m14ic"), go.firstChild);
    c.querySelectorAll("#rsmCar .pk").forEach(function(pk){ if(pk.querySelector(".m14pk")) return; var id = (pk.querySelector("button") || {}).dataset; id = id ? id.id : ""; pk.insertBefore(img(/crate/.test(id) ? "M-CRATE" : "M-RESCUE", "m14pk"), pk.firstChild); });
  }
  // --- shop: tier art, bundle art, starter hero, stickers
  var TIER = ["S-COIN1", "S-COIN2", "S-COIN3", "S-COIN4", "S-COIN5"];
  // Bundles: Small = chest, Builder = big coin pile, Mega = container (no art repeats in the Shop or the lose card). Value tag = the real coin value vs the $1.99 pack
  // (a booster counted at 350 coins): +13 / +29 / +57 %. No tag on a bundle we can't back with a number.
  var BUN = { "cb.bundle.small": ["M-CHEST", 0, "+13% VALUE"], "cb.bundle.builder": ["M-COINPILE", 0, "+29% VALUE"], "cb.bundle.mega": ["S-BUNDLE-L", 0, "+57% VALUE"] };
  function decoShop(){
    var L = document.getElementById("sh2List"); if(!L || L.dataset.m14 === L.innerHTML.length + "") return;
    L.querySelectorAll(".sh2Row .sh2Pile").forEach(function(im, i){ im.src = A[TIER[Math.min(i, 4)]]; });
    L.querySelectorAll(".sh2Bun").forEach(function(b){ var d = BUN[b.dataset.card]; if(!d) return; var im = b.querySelector(".sh2Pk img"); if(im) im.src = A[d[0]];
      if(d[1] && im && !b.querySelector(".m14pile2")) im.parentNode.insertBefore(img("M-COINPILE", "m14pile2"), im.nextSibling);
      if(d[2] && !b.querySelector(".m14x2")){ var t = document.createElement("span"); t.className = "m14x2"; t.textContent = d[2]; b.appendChild(t); } });
    var s = L.querySelector(".sh2Sta"); if(s && !s.querySelector(".m14star")){ s.insertBefore(img("S-STARTER", "m14star"), s.firstChild); if(!s.classList.contains("own")){ var o = document.createElement("span"); o.className = "m14val"; o.textContent = "2\u00D7 VALUE"; s.appendChild(o); } }
    L.dataset.m14 = L.innerHTML.length + "";
  }
  // Home hearts: number only (the heart is the art); rewarded booster button: TV icon instead of the play glyph
  function decoText(){
    var l = document.getElementById("rsmLives"); if(l && l.firstChild && l.firstChild.nodeType === 3 && /\u2665/.test(l.firstChild.nodeValue)) l.firstChild.nodeValue = l.firstChild.nodeValue.replace(/\u2665\s*/, "");
    var b = document.getElementById("rsmBbRv"); if(b && /\u25B6/.test(b.textContent)) b.textContent = b.textContent.replace(/\u25B6\s*/, "");
  }
  function all(){ try{ decoText(); decoPop(); decoCont(); decoShop(); }catch(e){} }
  new MutationObserver(all).observe(document.body, { childList:true, subtree:true });
  all();
})();
