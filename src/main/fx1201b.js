  // ---- main/fx1201b.js (FIX-1201b, tester round 01/12, UX-132 / 133 / 134 / 135 group A; D-blast-NONEW: nothing new, only what exists)
  // UX-132 fail card: the bar's tick carries its goal ("85%"; the blue-building card: its limit) as the HUD's own tick label does
  //   (#mPass::after, polish D2: 16 px Lilita, ink, 4 px cream outline), centred on the tick, just above it. Fail cards only.
  //   (The same label existed only on the docked card, polish Q4, which is off since 22/11.)
  // UX-134 City Map: every round node (cleared / locked; not the current one, not the boss art) gets an invisible round hit area of
  //   >= 49 CSS px (a ::before; the art keeps its size). The map is a plate scaled by LAY.s (0.434 at 375 x 667: 100 plate px = 43 px),
  //   so the hit diameter in plate px is max(100, 49 / s + 2), set as --fxHit on #cmWorld whenever the map is shown or laid out.
  // UX-135 (group A part) City Map: a press on a cleared or locked node shows the standard pressed state (down 6 plate px, shadow
  //   shortened, a touch darker; held >= 120 ms so a quick tap is seen); a tap on a locked node shakes it sideways (the existing
  //   uiclean "shake" class, now +-14 plate px = +-6 px at 375 over 260 ms; it was +-6 plate px = +-2.6 px, which read as nothing).
  //   Reduce Motion (html.rm or the OS setting): no shake, the pressed state only. No toast, no replay change, no new text (Khai's).
  // UX-133 "Get more" card: the pack size ("x3") leaves the buy button and sits on the booster art as a count badge (the pre-level
  //   tile's badge look: 30 px, orange, ink rim, 18 px); the button shows the coin and the price only ("Need N" when short, as today).
  // ?fx1201b=0 = today's look exactly (nothing below runs, no class, no style).
  (function(){
    var QX = new URLSearchParams(location.search);
    var FX = window.__blast.fx1201b = { on:QX.get("fx1201b") !== "0", hit:null, press:0, shake:0, card:0, buy:0, err:null };
    if(!FX.on) return;
    try{
      var Hd = document.documentElement; Hd.classList.add("fx1201b");
      var INK = "var(--ul-ink,#2B2140)";
      var css = [
        // UX-132 the goal at the fail card's tick (the HUD's #mPass::after style)
        "html.fx1201b body #result.fxFail #rmPass::after{content:attr(data-t)!important;display:block!important;position:absolute!important;left:50%!important;right:auto!important;top:auto!important;bottom:calc(100% + 2px)!important;" +
          "width:auto!important;height:auto!important;transform:translateX(-50%)!important;border:0!important;background:none!important;box-shadow:none!important;padding:0!important;margin:0!important;" +
          "font:400 16px/1 var(--ul-fr,'Lilita One'),system-ui,sans-serif!important;color:" + INK + "!important;-webkit-text-stroke:4px #FFF8E1!important;paint-order:stroke fill!important;white-space:nowrap!important;pointer-events:none;opacity:1!important;visibility:visible!important;clip-path:none!important}",
        // UX-134 the invisible hit area (round, centred on the art)
        "html.fx1201b body #cityMap .cmN:not(.cur):not(.boss)::before{content:\"\";position:absolute;left:50%;top:50%;width:var(--fxHit,100px);height:var(--fxHit,100px);margin:calc(var(--fxHit,100px) / -2) 0 0 calc(var(--fxHit,100px) / -2);border-radius:50%;background:none}",
        // UX-135 pressed state (cleared / locked) + the locked shake
        "html.fx1201b body #cityMap .cmN.fxPr:not(.cur):not(.boss){transform:translateY(6px);filter:brightness(.92);box-shadow:inset 0 6px 0 rgba(255,255,255,.35),inset 0 -8px 0 rgba(0,0,0,.18),0 3px 0 " + INK + ",0 6px 6px rgba(14,36,102,.3)}",
        "html.fx1201b body #cityMap .cmN.boss.fxPr:not(.cur){transform:translateY(6px);filter:brightness(.92)}",
        "@keyframes fx1201bShake{0%,100%{translate:0}15%{translate:-14px}35%{translate:14px}55%{translate:-10px}75%{translate:6px}90%{translate:-3px}}",
        "html.fx1201b body #cityMap .cmN.lock.shake{animation:fx1201bShake 260ms linear}",
        "html.fx1201b.rm body #cityMap .cmN.shake{animation:none!important}",
        "@media (prefers-reduced-motion:reduce){html.fx1201b body #cityMap .cmN.shake{animation:none!important}}",
        // UX-133 the pack size as a count badge on the art; the button = coin + price
        "html.fx1201b body #bBuy #bbIcon{position:relative;display:inline-block}",
        "html.fx1201b body #bBuy #bbIcon .fxQty{position:absolute;right:-8px;top:-8px;box-sizing:border-box;min-width:30px;height:30px;padding:0 6px;border-radius:15px;display:flex;align-items:center;justify-content:center;" +
          "font:400 18px/1 var(--ul-fr,\"ULClean\"),system-ui,sans-serif;color:#FFF8E1;background:#FF6A1A;border:3px solid #2B2140;-webkit-text-stroke:0;white-space:nowrap;pointer-events:none}"
      ].join("\n");
      var st = document.createElement("style"); st.id = "fx1201bCss"; st.textContent = css; document.head.appendChild(st);

      // ---- UX-132: mark fail cards (the label shows on #result.fxFail only)
      var srX = showResult; showResult = function(){
        var o = srX.apply(this, arguments);
        try{ var rs = $("result"), r = lastResult, f = !!(r && !r.ok); if(rs) rs.classList.toggle("fxFail", f); if(f) FX.card++; }catch(e){ FX.err = String(e).slice(0, 200); }
        return o; };

      // ---- UX-134: the hit diameter in plate px follows the map's scale
      function hitSet(){ try{ var w = $("cmWorld"), U = window.__ul, s = U && U.lay ? U.lay().s : 0; if(!w || !(s > 0)) return;
        var d = Math.max(100, Math.ceil(49/s) + 2); w.style.setProperty("--fxHit", d + "px"); FX.hit = { s:+s.toFixed(4), plate:d, css:+(d*s).toFixed(1) }; }catch(e){ FX.err = String(e).slice(0, 200); } }
      var cm = $("cityMap"), cw = $("cmWorld");
      if(cm) new MutationObserver(hitSet).observe(cm, { attributes:true, attributeFilter:["class"] });
      if(cw) new MutationObserver(hitSet).observe(cw, { childList:true });
      addEventListener("resize", function(){ setTimeout(hitSet, 80); });
      hitSet();

      // ---- UX-135: pressed state on cleared / locked nodes (the locked shake is the existing click handler's "shake" class)
      if(cw){
        var down = null, MIN = 120;
        var up = function(){ var d = down; down = null; if(!d) return; var w = Math.max(0, MIN - (performance.now() - d.t)); setTimeout(function(){ if(down && down.el === d.el) return; d.el.classList.remove("fxPr"); }, w); };
        cw.addEventListener("pointerdown", function(e){ var b = e.target.closest && e.target.closest(".cmN"); if(!b || b.classList.contains("cur")) return;
          if(down && down.el !== b) down.el.classList.remove("fxPr");
          down = { el:b, t:performance.now() }; b.classList.add("fxPr"); FX.press++; }, { capture:true, passive:true });
        ["pointerup", "pointercancel"].forEach(function(t){ cw.addEventListener(t, up, { capture:true, passive:true }); });
        cw.addEventListener("click", function(e){ var b = e.target.closest && e.target.closest(".cmN"); if(b && b.classList.contains("lock")) FX.shake++; }, { capture:true, passive:true });
        var sc = $("cmScroll"); if(sc) sc.addEventListener("scroll", function(){ if(down){ down.el.classList.remove("fxPr"); down = null; } }, { passive:true });
      }

      // ---- UX-133: "x3" from the button onto the art
      var boX = bstBuyOpen; bstBuyOpen = function(k){
        var o = boX.apply(this, arguments);
        try{ var bb = $("bbBuy"), ic = $("bbIcon"), B = BOOST[k], t = bb && bb.firstChild;
          if(bb && ic && B && t && t.nodeType === 3 && /^×\d+/.test(t.textContent)){
            var q = t.textContent.match(/^×\d+/)[0]; t.textContent = t.textContent.slice(q.length).replace(/^\s+/, "");
            if(!t.textContent) bb.removeChild(t);
            var old = ic.querySelector(".fxQty"); if(old) old.remove();
            var g = document.createElement("span"); g.className = "fxQty"; g.textContent = q; ic.appendChild(g); FX.buy++;
          }
        }catch(e){ FX.err = String(e).slice(0, 200); }
        return o; };
    }catch(e){ FX.err = String(e && e.stack || e).slice(0, 300); }
  })();
  // ---- end main/fx1201b.js
