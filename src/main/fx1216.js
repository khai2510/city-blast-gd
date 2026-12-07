  // ---- main/fx1216.js (ws-feel FIX-1216 + FIX-1217, tester UX 07/12 via Lead; D-blast-NONEW: no new element or text, existing toast /
  // shake only; no economy change).
  // FIX-1216 (UX-177 P1 "mua x3 bóng phá, chip ghi 3, vừa arm đã xuống 2 dù chưa vung"): ballBtn() spent the booster when the ball was
  //   ARMED (bstUse + ballLeft = BALL.throws) and the chip then showed the swings left (x2). Now arming spends nothing: the booster is
  //   taken at the FIRST swing of that ball (ballThrow starts it); putting the ball away / leaving the level before a swing costs nothing
  //   (R22's own refund then has nothing to give back). While armed and not swung the chip keeps the booster count. After the first swing
  //   the chip shows the swings left as before (how that number reads is Khai's call). ?fx1216=0 = before.
  // FIX-1217 (UX-179 P2 "chạm giá không đủ tiền hoặc Lv.12 trong Upgrades không có phản hồi"): those buttons are DISABLED, so a tap fires
  //   no click and the base's ".cant" shake (a document click listener) never ran; MAX and the locked "Lv.N" had nothing at all. Now a tap
  //   on a disabled Upgrades button shakes it (the base .cant shake) and shows the existing toast: "Need N more" / "Max level" /
  //   "Unlocks with your first booster". ?fx1217=0 = before.
  (function(){
    var Q16 = new URLSearchParams(location.search);
    var FX = window.__blast.fx1216 = { ball:Q16.get("fx1216") !== "0", upg:Q16.get("fx1217") !== "0", owed:false, deferred:0, charged:0, freed:0, taps:0 };
    if(FX.ball){
      var free16 = function(){ if(FX.owed){ FX.owed = false; FX.freed++; bstSave().wreck = Math.max(0, (bstSave().wreck | 0) - 1); } };   // the ball leaves unswung: back to the base state (booster spent at arm), the base / R22 refund then runs as before
      var bb16 = ballBtn; ballBtn = function(){
        if(FX.owed && ballAim && !ballLive) free16();   // putting an armed, unswung ball away: nothing was spent, nothing to refund (R22 sees no ball)
        var s0 = (bstSave().wreck | 0), l0 = ballLeft, r = bb16.apply(this, arguments);
        try{ if(l0 <= 0 && ballLeft === BALL.throws && (bstSave().wreck | 0) === s0 - 1 && !manual){ bstSave().wreck = s0; FX.owed = true; FX.deferred++; writeSave(); bstSync(); } }catch(e){}
        return r; };
      var bt16 = ballThrow; ballThrow = function(){
        var r = bt16.apply(this, arguments);
        try{ if(FX.owed && ballLive){ FX.owed = false; FX.charged++; bstSave().wreck = Math.max(0, (bstSave().wreck | 0) - 1); writeSave(); bstSync(); } }catch(e){}
        return r; };
      var bo16 = ballAimOff; ballAimOff = function(){ if(FX.owed && !ballLive) free16(); var r = bo16.apply(this, arguments); return r; };
      var bg16 = ballBadge; ballBadge = function(){ return FX.owed ? null : bg16.apply(this, arguments); };
      var sl16 = startLevel; startLevel = function(){ free16(); return sl16.apply(this, arguments); };
      var gh16 = goHome; goHome = function(){ free16(); return gh16.apply(this, arguments); };
      var sr16 = showResult; showResult = function(){ free16(); return sr16.apply(this, arguments); };
    }
    if(FX.upg){
      var ups = $("ups");
      if(ups) ups.addEventListener("pointerup", function(e){
        var b = e.target && e.target.closest ? e.target.closest("button.pb2") : null; if(!b || !b.disabled) return;
        var d = b.closest(".up2"), u = d ? UPG.filter(function(x){ return x.id === d.dataset.id; })[0] : null; if(!u) return;
        var l = save.upg[u.id] | 0, msg = b.classList.contains("maxd") ? "Max level" : b.classList.contains("lock") ? "Unlocks with your first booster" : "Need " + Math.max(0, u.price(l) - (save.coins | 0)) + " more";
        FX.taps++; b.classList.add("cant"); b.classList.remove("shake"); void b.offsetWidth; b.classList.add("shake"); setTimeout(function(){ b.classList.remove("shake"); if(b.classList.contains("maxd") || b.classList.contains("lock")) b.classList.remove("cant"); }, 300);
        try{ audioInit(); snd("ui_tap", { gain:0.5 }); }catch(x){} toast(msg);
        var te = $("toast"); if(te){ te.style.setProperty("z-index", "130", "important"); clearTimeout(FX.zt); FX.zt = setTimeout(function(){ te.style.removeProperty("z-index"); }, 2100); } }, true);   // the toast (z 26) sat under the Upgrades cards
    }
    // FIX-1218 (UX-178 via Art / Lead: "toast sau khi mua booster đang opacity 0 suốt, không bao giờ hiện"): bstBuy (the buy card, mid-level
    //   or from the Pick sheet) never called toast(), and toast() is muted in a level anyway (uiclean NUDGE): #toast stayed at opacity 0. Now
    //   a buy that adds the pack shows the base toast (its look, 1.7 s) in the Booster Pocket wording ("+3 Wrecking Ball"), lifted above the
    //   Pick sheet: the one exception to the muted in-level words (Khai may veto). ?fx1218=0 = before.
    FX.buyToast = Q16.get("fx1218") !== "0"; FX.bought = 0;
    if(FX.buyToast){ var by18 = bstBuy; bstBuy = function(){ var k = bstBuyK, n0 = k ? (bstSave()[k] | 0) : 0, r = by18.apply(this, arguments);
      try{ var d = k ? (bstSave()[k] | 0) - n0 : 0, te = $("toast"); if(d > 0 && BOOST[k] && te){ FX.bought++;
        // toast() is muted in a level (uiclean NUDGE: only the 3 tap nudges pass), which is why it never showed: the confirmation is drawn
        // on #toast directly, the base toast's own look and 1.7 s, as the one exception to the muted words
        te.textContent = "+" + d + " " + BOOST[k].name; te.classList.add("on"); te.style.setProperty("z-index", "130", "important");
        clearTimeout(FX.zt); FX.zt = setTimeout(function(){ te.classList.remove("on"); setTimeout(function(){ te.style.removeProperty("z-index"); }, 250); }, 1700); } }catch(e){}
      return r; }; }
    // FIX-1219 (GD-14 via Lead, tester designer 07/12: "L11 at 84.3 % still sells +1 TNT for 150 coins (200 -> 57) though only rubble is
    //   left, nothing standing to place on"): every lose-card offer (the rescue "+1 TNT", the rewarded "+1 TNT Free", the Fail Offer) asks
    //   canRescue(r). Now canRescue is false when no member a tap could place a TNT on is left from any of the four views (the soft-lock
    //   test polish fx27 C1 already uses, hostCount, read once per result). ?fx1219=0 = before.
    //   + GD-13 / UX-168 ("lost at 49 % with 8 / 11 TNT left"): not reproduced by script; every level end now records why (verdict code,
    //   stock left, wave, %, and whether the fx27 soft-lock ended it) in window.__blast.fx1216.ends, for the next round.
    FX.noOffer = Q16.get("fx1219") !== "0"; FX.offerCut = 0; FX.ends = [];
    if(FX.noOffer){ var cr19 = canRescue; canRescue = function(r){ var ok = cr19.apply(this, arguments); if(!ok || !r || r.ok) return ok;
      if(r._fx19 == null){ var h = null; try{ h = window.__blast.polish.fx27hosts(); }catch(e){} r._fx19 = h && h.ok === 0 ? 0 : 1; if(!r._fx19){ FX.offerCut++; } }
      return r._fx19 ? ok : false; }; }
    var fi19 = finish; finish = function(){ try{ var v = verdict(), P = window.__blast.polish, f = P && P.fx27 ? P.fx27() : null;
      FX.ends.push({ lv:levelIdx + 1, code:v && v.code, ok:!!(v && v.ok), pct:+(score()*100).toFixed(1), left:stockLeft(), wave:wave, lock:f ? f.lock : null }); if(FX.ends.length > 20) FX.ends.shift(); }catch(e){}
      return fi19.apply(this, arguments); };
    // FIX-1220 (Khai 07/12: "khi đặt bom chỗ tnt box bị giựt hai lần, chỉnh lại giựt một lần"). Measured (L12, one real tap, every
    //   animation on #chips .chip listed): TWO pops per placed TNT: uiclean K1 uicBomb() (Web Animation, scale 1 -> 1.18 -> 1, 220 ms, at
    //   the count change) and rs-look R3 (polls the number every 80 ms, CSS rsBump 1 -> 1.16 -> 1, 220 ms) starting 0-80 ms later, so the
    //   box pops, settles and pops again. Fix: while the single TNT counter is shown (body.uicOneBomb, where K1 pops at once) rsBump is
    //   off; with several chips K1 does not pop and rsBump stays the one pop. ?fx1220=0 = before.
    FX.onePop = Q16.get("fx1220") !== "0";
    if(FX.onePop){ var st20 = document.createElement("style"); st20.id = "fx1220Css";
      st20.textContent = "html body.uicOneBomb #chips .chip.rsBump{animation:none!important}"; document.head.appendChild(st20); }
  })();
  // ---- end main/fx1216.js
