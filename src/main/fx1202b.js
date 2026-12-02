  // ---- main/fx1202b.js (FIX-1202b, tester round 02/12, feedback/2026-12-02 uxui.md, group A screen fixes; D-blast-NONEW: nothing new)
  // UX-143 the blue-building (collateral) fail card: its tick sits on the card's limit (polish r18: "max 5%"), so its label reads that
  //   limit ("5%"), not the level's 85 % goal (uiclean's card dress re-wrote data-t after r18 had set it; a MutationObserver puts it back
  //   before paint).
  // UX-145 (bug) Settings > Reduce motion survives a reload: the base save loader now reads save.rm (patch line next to save.music, so
  //   jApplyReduced() sees it at start-up); bconf / mute / music / Vibration were already read back (checked by check-fix1202b R1).
  // UX-147 (card part) Try Again on a fail card: the card leaves at once (#result.fx2Go, opacity 0) and the level start (bstPlay) runs
  //   after that frame is painted, so the card is never held on screen while the level builds.
  // UX-146 City Map plate: the painted "CITY MAP" ribbon (top band) is covered with a soft patch of the sea it sits on, and the painted
  //   "PLAY LV 8" button + tab bar (bottom band) with the plate's own terrain mirrored at the band's top edge (no new art: the same
  //   plate image), so a drag shows terrain where two pages meet. At rest the live header / Play / tab bar sit on those bands as before.
  // UX-149 Map pressed state (cleared / locked / cleared boss): 10 plate px down (4.3 px at 375) and brightness .82, held >= 150 ms.
  // UX-150 (group A part) "Get more" short of coins: the button reads coin + price only (no "· Need N"); a tap on it plays the existing
  //   cant shake (cantShake 240 ms; none with Reduce Motion). The gap wording stays Khai's call.
  // UX-151 "Get more" open: the booster sheet under it is hidden (opacity 0, 140 ms fade); the card closes with a 140 ms fade (a
  //   look-only copy fades out; the real card is hidden at once, so no logic waits on it).
  // UX-153 Settings: when the Restart confirm opens, the card's top edge stays where it was (the dimmed, untappable Done leaves while the
  //   confirm is up, the card keeps at least its height and grows downward only); "Booster confirmation" -> "Confirm boosters" (one line).
  // UX-154 City Map: a cleared / locked boss node that the Play button covers is lifted clear of Play (measured on screen) and, if the
  //   lift puts it under the current node, slid up to 40 plate px sideways away from it.
  // UX-138 Settings toggle rows: role="switch" + aria-checked (from the row's on / off state), named by their label, as the Paused rows.
  // Reduce Motion: no new motion (the shake is off; the fades are opacity only).  ?fx1202b=0 = today's behaviour exactly.
  (function(){
    var QX = new URLSearchParams(location.search);
    var FX = window.__blast.fx1202b = { on:QX.get("fx1202b") !== "0", rm:null, tick:0, go:0, goT:null, goPaint:null, cant:0, ghost:0, ask:null, map:[], press:0, sw:0, err:null };
    if(!FX.on) return;
    var er = function(e){ FX.err = String(e && e.stack || e).slice(0, 300); };
    try{
      var Hd = document.documentElement; Hd.classList.add("fx1202b");
      FX.rm = { saved:(function(){ try{ var s = JSON.parse(localStorage.getItem(SAVE_KEY) || "null"); return s ? s.rm : undefined; }catch(e){ return null; } })(), save:save.rm, reduced:!!REDUCED, cls:Hd.classList.contains("rm") };
      var css = [
        // UX-147 the fail card leaves on the Try Again tap
        "html.fx1202b body #result.fx2Go{opacity:0!important;pointer-events:none!important;transition:none!important}",
        // UX-146 cover the painted ribbon (sea patch) and the painted Play button + tab bar (the plate's terrain, mirrored at y 1222)
        "html.fx1202b body #cityMap .cmBg::before{content:\"\";position:absolute;left:196px;top:-24px;width:488px;height:140px;border-radius:0 0 70px 70px;background:#2A97EA;filter:blur(9px);pointer-events:none}",
        "html.fx1202b body #cityMap .cmBg::after{content:\"\";position:absolute;left:0;top:1222px;width:864px;height:314px;background:var(--ul-mp) 0 -908px/864px 1536px no-repeat;transform:scaleY(-1);pointer-events:none;" +
          "-webkit-mask-image:linear-gradient(to right,transparent 172px,#000 204px,#000 660px,transparent 692px),linear-gradient(to bottom,#000 138px,transparent 168px);" +
          "mask-image:linear-gradient(to right,transparent 172px,#000 204px,#000 660px,transparent 692px),linear-gradient(to bottom,#000 138px,transparent 168px)}",
        // UX-149 a stronger pressed state (fx1201b's fxPr, plus fx2Pr that holds it >= 150 ms)
        "html.fx1202b.fx1201b body #cityMap .cmN.fxPr:not(.cur):not(.fx2no),html.fx1202b body #cityMap .cmN.fx2Pr:not(.cur):not(.fx2no){transform:translateY(10px);filter:brightness(.82)}",
        // UX-150 the short-of-coins buy button: the existing cant shake
        "html.fx1202b body #bBuy #bbBuy.fx2Shake{animation:cantShake 240ms linear!important}",
        "html.fx1202b.rm body #bBuy #bbBuy.fx2Shake{animation:none!important}",
        "@media (prefers-reduced-motion:reduce){html.fx1202b body #bBuy #bbBuy.fx2Shake{animation:none!important}}",
        // UX-151 the sheet hides under "Get more"; the card's close fades
        "html.fx1202b body #bPick{transition:opacity 140ms ease}",
        "html.fx1202b body:has(#bBuy:not(.hidden):not(.fx2Ghost)) #bPick{opacity:0!important}",
        "html.fx1202b body .bov.fx2Ghost{animation:fx2Out 140ms ease-in forwards!important;pointer-events:none!important}",
        "html.fx1202b body .bov.fx2Ghost .bcard{animation:none!important}",
        "@keyframes fx2Out{from{opacity:1}to{opacity:0}}",
        // UX-153 Done leaves while the Restart confirm is up (it was dimmed and untappable there)
        "html.fx1202b body #settings .card.fx2Ask #setClose{display:none!important}"
      ].join("\n");
      var st = document.createElement("style"); st.id = "fx1202bCss"; st.textContent = css; document.head.appendChild(st);

      // ---- UX-143: the collateral card's tick label = its limit
      var rs = $("result"), mp = $("rmPass");
      function tickFix(){ try{ if(!rs || !mp || !rs.classList.contains("r18prot")) return;
        var lim = Math.round((((typeof L !== "undefined" && L && L.keepMax) || KEEP_MAX))*100) + "%"; if(mp.dataset.t !== lim){ mp.dataset.t = lim; FX.tick++; } }catch(e){ er(e); } }
      if(mp) new MutationObserver(tickFix).observe(mp, { attributes:true, attributeFilter:["data-t"] });
      // (classList.remove always writes the attribute, so guard it, or this observer feeds itself)
      if(rs) new MutationObserver(function(){ tickFix(); if(rs.classList.contains("hidden") && rs.classList.contains("fx2Go")) rs.classList.remove("fx2Go"); }).observe(rs, { attributes:true, attributeFilter:["class"] });
      var srY = showResult; showResult = function(){ if(rs && rs.classList.contains("fx2Go")) rs.classList.remove("fx2Go"); var o = srY.apply(this, arguments); tickFix(); return o; };

      // ---- UX-147: Try Again hides the card first, then starts the level once that frame is painted
      var gnY = goNext, goWait = false;
      goNext = function(){
        var r = lastResult, self = this, a = arguments;
        if(!r || r.ok || !rs || rs.classList.contains("hidden")) return gnY.apply(this, arguments);
        if(goWait) return;
        goWait = true; rs.classList.add("fx2Go"); FX.go++; FX.goT = performance.now(); FX.goPaint = null;
        var ran = false, run = function(){ if(ran) return; ran = true; goWait = false;
          try{ gnY.apply(self, a); }catch(e){ er(e); }
          // nothing took the result screen away (e.g. a refusal): show the card again
          setTimeout(function(){ if(!rs.classList.contains("hidden") && screen === "result" && rs.classList.contains("fx2Go")) rs.classList.remove("fx2Go"); }, 1500); };
        requestAnimationFrame(function(){ FX.goPaint = Math.round(performance.now() - FX.goT); setTimeout(run, 0); });
        setTimeout(run, 400);   // a tab with no frames
      };

      // ---- UX-149: hold the pressed state >= 150 ms after the press began
      var cw = $("cmWorld");
      if(cw){
        var dn = null;
        cw.addEventListener("pointerdown", function(e){ var b = e.target.closest && e.target.closest(".cmN"); if(!b || b.classList.contains("cur")) return; dn = { el:b, t:performance.now() }; FX.press++; }, { capture:true, passive:true });
        cw.addEventListener("pointerup", function(){ var d = dn; dn = null; if(!d) return; var w = 150 - (performance.now() - d.t); if(w <= 0) return;
          d.el.classList.add("fx2Pr"); setTimeout(function(){ d.el.classList.remove("fx2Pr"); }, w); }, { capture:true, passive:true });
        ["pointercancel"].forEach(function(t){ cw.addEventListener(t, function(){ dn = null; }, { capture:true, passive:true }); });
      }

      // ---- UX-150: no "· Need N" on the buy button; a tap on it when short shakes it
      var bbB = $("bbBuy"), bov = $("bBuy");
      var boY = bstBuyOpen; bstBuyOpen = function(k){
        var o = boY.apply(this, arguments);
        try{ var sm = bbB && bbB.querySelector("small"); if(sm && /Need/.test(sm.textContent)){ var pv = sm.previousSibling; sm.remove(); if(pv && pv.nodeType === 3) pv.textContent = pv.textContent.replace(/\s+$/, ""); } }catch(e){ er(e); }
        return o; };
      if(bov && bbB){
        var lastCant = 0;
        var cant = function(e){ try{ if(!bbB.disabled || bov.classList.contains("hidden")) return;
          var pt = e.changedTouches ? e.changedTouches[0] : e; if(!pt) return; var r = bbB.getBoundingClientRect();
          if(pt.clientX < r.left || pt.clientX > r.right || pt.clientY < r.top || pt.clientY > r.bottom) return;
          var now = performance.now(); if(now - lastCant < 300) return; lastCant = now;
          bbB.classList.remove("fx2Shake"); void bbB.offsetWidth; bbB.classList.add("fx2Shake"); FX.cant++;
          try{ snd("ui_tap", { gain:0.5 }); }catch(x){} }catch(x){ er(x); } };
        ["touchend", "pointerup", "click"].forEach(function(t){ bov.addEventListener(t, cant, { capture:true, passive:true }); });
        bbB.addEventListener("animationend", function(){ bbB.classList.remove("fx2Shake"); });
      }

      // ---- UX-151: the close fades (a look-only copy; the real card is already hidden)
      if(bov){
        var wasOpen = !bov.classList.contains("hidden");
        new MutationObserver(function(){ var open = !bov.classList.contains("hidden");
          if(wasOpen && !open){ try{ // the copy keeps the ids for the id-keyed styles for its 170 ms; it sits after the real card, so $() / querySelector find the real one
            var g = bov.cloneNode(true); g.classList.remove("hidden"); g.classList.add("fx2Ghost"); g.setAttribute("aria-hidden", "true"); g.inert = true;
            bov.parentNode.insertBefore(g, bov.nextSibling); FX.ghost++;
            setTimeout(function(){ g.remove(); }, 170); }catch(e){ er(e); } }
          wasOpen = open; }).observe(bov, { attributes:true, attributeFilter:["class"] });
      }

      // ---- UX-153: the Settings card keeps its top edge when the Restart confirm opens
      var sg = $("settings"), card = sg && sg.querySelector(".card"), ask = $("resetAsk"), conf = $("bconfTog");
      if(card && ask){
        var base = null;
        var meas = function(){ if(!sg.classList.contains("hidden") && ask.classList.contains("hidden") && card.offsetHeight){ var r = card.getBoundingClientRect(); base = { top:r.top, h:card.offsetHeight }; } };
        new MutationObserver(function(){ card.style.minHeight = ""; card.style.top = ""; card.classList.remove("fx2Ask"); setTimeout(meas, 0); requestAnimationFrame(meas); }).observe(sg, { attributes:true, attributeFilter:["class"] });
        addEventListener("resize", function(){ setTimeout(meas, 120); });
        // the tap that opens the confirm: measure the card as it is right before the change
        var sr = $("setReset"); if(sr) sr.addEventListener("click", meas, true);
        new MutationObserver(function(){ try{
          if(ask.classList.contains("hidden")){ card.classList.remove("fx2Ask"); card.style.minHeight = ""; card.style.top = ""; FX.ask = FX.ask ? Object.assign(FX.ask, { closed:true }) : null; setTimeout(meas, 0); return; }
          if(!base) return;
          card.classList.add("fx2Ask"); card.style.top = ""; card.style.minHeight = base.h + "px";
          var r = card.getBoundingClientRect(), dy = base.top - r.top;   // centred: it moved up by half its growth
          var room = innerHeight - r.bottom - 8; if(dy > room) dy = Math.max(0, room);
          if(dy > 0.5) card.style.top = dy.toFixed(1) + "px";
          FX.ask = { base:Math.round(base.top), top:Math.round(card.getBoundingClientRect().top), h0:base.h, h1:card.offsetHeight, dy:+dy.toFixed(1) };
        }catch(e){ er(e); } }).observe(ask, { attributes:true, attributeFilter:["class"] });
      }
      // "Booster confirmation" -> "Confirm boosters" (fits one line at 282 px)
      if(conf){
        var relabel = function(){ [].forEach.call(conf.childNodes, function(n){ if(n.nodeType === 3 && /Booster confirmation/.test(n.textContent)) n.textContent = n.textContent.replace("Booster confirmation", "Confirm boosters"); }); };
        new MutationObserver(relabel).observe(conf, { childList:true, characterData:true, subtree:true }); relabel();
      }

      // ---- UX-138: Settings toggles are switches (role + aria-checked), named by their label
      var NAME = { sfxTog:"Sound", musTog:"Music", vibTog:"Vibration", bconfTog:"Confirm boosters", rmTog:"Reduce motion" };
      Object.keys(NAME).forEach(function(id){ var b = $(id); if(!b) return;
        var sync = function(){ var on = !b.classList.contains("off"), v = on ? "true" : "false";
          if(b.getAttribute("role") !== "switch") b.setAttribute("role", "switch");
          if(b.getAttribute("aria-checked") !== v){ b.setAttribute("aria-checked", v); FX.sw++; }
          if(b.hasAttribute("aria-pressed")) b.removeAttribute("aria-pressed");
          if(b.getAttribute("aria-label") !== NAME[id]) b.setAttribute("aria-label", NAME[id]); };
        new MutationObserver(sync).observe(b, { attributes:true, attributeFilter:["class", "aria-pressed", "aria-label"], childList:true }); sync(); });

      // ---- UX-154: a boss node under the Play button is lifted clear of it (and slid away from the current node)
      var cm = $("cityMap"), scr = $("cmScroll"), pl = $("cmPlay");
      function bossFix(){ try{
        if(!cm || !cw || !scr || !pl || cm.classList.contains("hidden")) return;
        var U = window.__ul, s = U && U.lay ? U.lay().s : 0; if(!(s > 0)) return;
        var pr = pl.getBoundingClientRect(), sr2 = scr.getBoundingClientRect(); if(!pr.width) return;
        var out = [];
        [].forEach.call(cw.querySelectorAll(".cmSec"), function(sec){
          var sc = sec.getBoundingClientRect(), cur = sec.querySelector(".cmN.cur");
          [].forEach.call(sec.querySelectorAll(".cmN.boss:not(.cur)"), function(b){
            if(b.dataset.fx2x == null){ b.dataset.fx2x = parseFloat(b.style.left); b.dataset.fx2y = parseFloat(b.style.top); }
            var x0 = +b.dataset.fx2x, y0 = +b.dataset.fx2y; b.style.left = x0 + "px"; b.style.top = y0 + "px";
            var r = b.getBoundingClientRect(), bot = r.bottom - sc.top, ptop = pr.top - sr2.top;
            if(r.right < pr.left || r.left > pr.right || bot <= ptop) return;
            var dy = (bot - ptop + 4)/s, dx = 0; b.style.top = (y0 - dy).toFixed(1) + "px";
            if(cur){ var r2 = b.getBoundingClientRect(), c = cur.getBoundingClientRect();
              if(r2.left < c.right && c.left < r2.right && r2.top < c.bottom && c.top < r2.bottom){
                var sg2 = (r2.left + r2.right)/2 < (c.left + c.right)/2 ? -1 : 1, ov = sg2 < 0 ? r2.right - c.left : c.right - r2.left;
                dx = sg2*Math.min(40, ov/s); b.style.left = (x0 + dx).toFixed(1) + "px"; } }
            out.push({ i:+b.dataset.i + 1, dx:+dx.toFixed(1), dy:+(-dy).toFixed(1) });
          });
        });
        FX.map = out;
      }catch(e){ er(e); } }
      if(cm) new MutationObserver(function(){ requestAnimationFrame(bossFix); }).observe(cm, { attributes:true, attributeFilter:["class"] });
      if(cw) new MutationObserver(function(){ requestAnimationFrame(bossFix); }).observe(cw, { childList:true });
      addEventListener("resize", function(){ setTimeout(bossFix, 150); });
      FX.bossFix = bossFix;
    }catch(e){ er(e); }
  })();
  // ---- end main/fx1202b.js
