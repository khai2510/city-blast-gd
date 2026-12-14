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
    // FIX-1221 (Art UI QA 07/12 round 2 via Lead, item 3: "the 3 % fail bar is a round lump with a line through it; at 0 % the orange lump
    //   is still drawn"). Cause: the result bar #rmFill has min-width 22 px and radius 15 px (sflay / art skin), so any value under ~22 px
    //   (0-4 % of the bar) drew the same 22 px round lump, the PASS tick through it. Now 0 % draws no fill, and a fill narrower than the
    //   min width keeps its look but slides left under a clip that follows the bar's rounded inside edge (a thin sliver from the left
    //   end). ?fx1221=0 = before.
    FX.bar = Q16.get("fx1221") !== "0";
    var fillFix = function(fid, tid){ var mf = document.getElementById(fid), tr = document.getElementById(tid); if(!mf || !tr) return null;
      mf.style.visibility = ""; mf.style.clipPath = ""; mf.style.marginLeft = "";
      var m = /calc\(\s*(-?[\d.]+)%\s*-\s*(-?[\d.]+)px\s*\)/.exec(mf.style.width || ""); if(!m) return null;
      var f = +m[1]; if(!(f > 0.05)){ mf.style.visibility = "hidden"; return { f:f, hide:true }; }
      var cs = getComputedStyle(mf), minW = parseFloat(cs.minWidth) || 0, w = tr.clientWidth*f/100 - (+m[2]);
      if(minW > 0 && w < minW){ var d = minW - w; mf.style.marginLeft = (-d).toFixed(1) + "px"; mf.style.clipPath = "inset(0 0 0 " + d.toFixed(1) + "px round " + cs.borderTopLeftRadius + ")"; return { f:f, w:w, d:d }; }
      return { f:f, w:w }; };
    var fill21 = FX.fill21 = function(){ return fillFix("rmFill", "rMeter"); };
    FX.fillM = function(){ var r = fillFix("mFill", "meter"), t = document.getElementById("mPct"), e = document.getElementById("mFill");
      if(r && !r.hide && t && /^\s*0\s*%/.test(t.textContent) && e){ e.style.visibility = "hidden"; r.hide = true; } return r; };   // the label reads 0 %: no fill
    // + Art QA r2 #10 (i15, LEVEL 55, right after BLAST): the in-level meter #mFill has the same min width (46 units), so "0%" drew an
    //   orange lump: same rule on the meter, re-applied whenever setMeter changes the width.
    if(FX.bar){ var sm21 = setMeter, mw21 = null; setMeter = function(){ var o = sm21.apply(this, arguments); try{ var e = document.getElementById("mFill"); var k = e ? e.style.width + "|" + ((document.getElementById("mPct") || {}).textContent || "") : null; if(e && k !== mw21){ mw21 = k; FX.fillM(); } }catch(x){} return o; }; }
    // FIX-1222 (Art UI QA 07/12 round 2 item 4: "the Net line drops one word on iPhone SE"). Measured 375 x 667: the toast "Safety Net up
    //   on BLAST · catches rubble, not buildings" (max 343 px, 20 px caps) wraps with BUILDINGS alone on line 2. Every toast now balances
    //   its lines (text-wrap: balance; browsers without it wrap as before). ?fx1222=0 = before.
    if(Q16.get("fx1222") !== "0"){ var st22 = document.createElement("style"); st22.id = "fx1222Css";
      st22.textContent = "#toast{text-wrap:balance}"; document.head.appendChild(st22); }
    // FIX-1223 (Art UI QA 07/12 round 2 item 2: "the picked booster's badge / × differ per tile; Net has no ×"). Measured (393 x 852,
    //   L56, net / wreck / sky x3): an aimed Wrecking Ball or Strike gets the gold armed ring (polish R20 r20arm) and the red × (polish
    //   R22 #r22X); an armed Safety Net only the orange "on" ring of the base skin, no ×. Now an armed net (planning, no other booster
    //   aimed, not yet dropped) takes the same gold ring and the same × at its tile; the × turns it off through the net tile's own path
    //   (bstTapBtn("net"): its sound and its "Safety Net off" line). No new element. ?fx1223=0 = before.
    FX.netX = Q16.get("fx1223") !== "0"; FX.netXn = 0;
    if(FX.netX){ var H23 = document.documentElement, xOn23 = false;
      var st23 = document.createElement("style"); st23.id = "fx1223Css";
      st23.textContent = "html.sfl.fx23net body #r22X#r22X#r22X{bottom:calc(var(--sfB2) + var(--sfBs) - 30px)!important;left:max(16px, calc(var(--sfSide) - 14px))!important;right:auto!important}";
      document.head.appendChild(st23);
      var netX = function(){ var xb = document.getElementById("r22X"), ch = document.querySelector('#bbar .bst[data-k="net"]'), other = false, on = false;
        try{ other = (typeof ballAim !== "undefined" && !!ballAim && !ballLive) || (typeof skyArmed !== "undefined" && !!skyArmed && !skyLive);
          on = !!(xb && ch && netArmed && !(netBodies && netBodies.length) && screen === "game" && (phase === "plan" || phase === "build") && !manual && !other); }catch(e){}
        if(ch && ch.classList.contains("r20arm") !== on) ch.classList.toggle("r20arm", on);
        if(H23.classList.contains("fx23net") !== on) H23.classList.toggle("fx23net", on);
        if(on){ var r = ch.getBoundingClientRect(); xb.style.left = Math.round(Math.max(16, Math.min(innerWidth - 64, r.left - 18))) + "px"; xb.style.top = Math.round(Math.max(16, r.top - 18)) + "px"; xb.classList.remove("hidden"); }
        else if(xOn23 && xb && !other) xb.classList.add("hidden");
        xOn23 = on; return on; };
      FX.netXsync = netX;
      var bs23 = bstSync; bstSync = function(){ var o = bs23.apply(this, arguments); try{ netX(); }catch(e){} return o; };
      setInterval(function(){ try{ if(screen === "game" || xOn23) netX(); }catch(e){} }, 150);
      var xb23 = document.getElementById("r22X");
      if(xb23) xb23.addEventListener("click", function(e){ if(!xOn23) return; e.stopImmediatePropagation(); e.preventDefault(); FX.netXn++;
        try{ bstTapBtn("net"); }catch(x){} try{ netX(); }catch(x){} }, true); }
    // FIX-1225 (Lead 08/12 from Level, AI tester L6 Seaside Pier, 3 new players: "a tap while the scene is still coming back after TRY
    //   AGAIN is lost, nothing happens"). Measured (i15, L6, fail -> Try Again): the level is rebuilt in phase "build" (the drop-in,
    //   then held until the physics pre-settle ends: long on a slow phone, HUD hidden); onTap returns at once outside "plan", so every
    //   tap there was dropped with no sign. On a retry the camera does not move between "build" and "plan" (no opening on a retry:
    //   frame settled the frame planning starts), so the tap is kept: the LAST short tap made during "build" of a retried level is
    //   played as a tap the moment planning starts (only if the camera is settled then; else dropped, as frame F11 does for a view
    //   that moves). First plays and tutorials unchanged; no physics change (the pre-settle runs as before). ?fx1225=0 = before.
    FX.retryTap = Q16.get("fx1225") !== "0" && Q16.get("fx1288") !== "1"; FX.tapKept = 0;   // FIX-1288 (below, OFF): retries go through FIX-1284's member path instead FX.tapPlayed = 0; FX.tapDropped = 0; FX.tapDup = 0;
    if(FX.retryTap){ var last25 = -1, retry25 = false, keep25 = null, down25 = null;
      var q25 = function(){ try{ return +window.__blast.polish.r22().queued || 0; }catch(e){ return 0; } };
      var sl25 = startLevel; startLevel = function(i){ retry25 = (i === last25) && !manual; last25 = i; keep25 = null; return sl25.apply(this, arguments); };
      var watch25 = function(){ if(!keep25) return; if(screen !== "game" || performance.now() - keep25.t > 15000){ keep25 = null; return; }
        if(phase === "plan"){ var k = keep25, st = null; keep25 = null; try{ st = window.__blast.frame.state(); }catch(e){}
          if(st && st.live && !st.settled){ FX.tapDropped++; return; }
          if(q25() > k.q){ FX.tapDup++; return; }   // polish R22 G1 (hard / boss) queued this tap and replays it itself 150 ms into planning: once is enough (both = 2 TNT; Lead 09/12)
          FX.tapPlayed++; try{ onTap(k.x, k.y); }catch(e){} return; }
        if(phase !== "build"){ keep25 = null; return; }
        requestAnimationFrame(watch25); };
      try{ var cv25 = renderer.domElement;
        cv25.addEventListener("pointerdown", function(e){ down25 = (retry25 && !manual && screen === "game" && phase === "build" && e.isPrimary !== false) ? { x:e.clientX, y:e.clientY, t:performance.now() } : null; }, { capture:true, passive:true });
        cv25.addEventListener("pointerup", function(e){ var d = down25; down25 = null; if(!d || phase !== "build" || screen !== "game") return;
          if(Math.hypot(e.clientX - d.x, e.clientY - d.y) > 12 || performance.now() - d.t > 600) return;
          var had = !!keep25; keep25 = { x:e.clientX, y:e.clientY, t:performance.now(), q:q25() }; FX.tapKept++; if(!had) requestAnimationFrame(watch25); }, { capture:true, passive:true }); }catch(e){} }
    // FIX-1227 (Lead 08/12 from Level, HIGH: L7 Grain Elevators "NOT ENOUGH, only 45 % down" with 9 TNT left, right after the first camera
    //   swipe of wave 2; 2 testers, once on a clean build; not reproduced by Level nor here: ws-level c1a1153, 6 / 7 / 8 / 9 TNT on the
    //   front row, the tester's swipe 0 / 200 / 600 ms into wave 2). The only rule that ends a level in planning with TNT left on a
    //   "pct" verdict is polish fx27 C1 (soft-lock: 2 checks 1 s apart find no member a tap could place on). Its probe is thin: one
    //   pick() at each live member's CENTRE, at the far zoom only, run whatever the player is doing (mid-swipe the views are offset by
    //   the drag, a centre hidden by rubble counts as "no place"). Now a C1 end is only let through when (a) no touch / drag for 2.5 s,
    //   (b) the camera has not moved for 1 s, and (c) a wider probe also finds nothing: 9 points per member (centre + 8 inner corners),
    //   the current view and the four views at the current and the far zoom. Else the end is vetoed (logged: FX.lockVeto); a real
    //   soft-lock still ends, a few seconds later, through the same C1 path. ?fx1227=0 = before.
    FX.lockGuard = Q16.get("fx1227") !== "0"; FX.lockVeto = []; FX.lockPass = 0;
    if(FX.lockGuard){ var lastPtr27 = 0, lastMove27 = 0, ptrs27 = 0, cm27 = null;
      ["pointerdown", "pointermove", "pointerup", "pointercancel"].forEach(function(t){ document.addEventListener(t, function(e){ lastPtr27 = performance.now();
        if(t === "pointerdown") ptrs27++; else if(t !== "pointermove") ptrs27 = Math.max(0, ptrs27 - 1); }, { capture:true, passive:true }); });
      var mv27 = function(){ try{ var e = camera.matrixWorld.elements, d = 0; if(cm27){ for(var i = 0; i < 16; i++) d += Math.abs(e[i] - cm27[i]); } else cm27 = new Float32Array(16);
        if(d > 1e-3) lastMove27 = performance.now(); for(var j = 0; j < 16; j++) cm27[j] = e[j]; }catch(x){} requestAnimationFrame(mv27); }; requestAnimationFrame(mv27);
      var _p27 = new THREE.Vector3(), _q27 = new THREE.Vector3(), lc27 = null;
      var wide27 = function(){ var cam0 = camera, tc = lc27 || (lc27 = camera.clone()), hit = null, tried = 0;
        var live = blocks.filter(function(b){ return !b.dead && b.rb && !b.anchor && !b.keep && !b.prop && !b.bonus && !b.rack && !(b.def && b.def.decor); });
        if(!live.length) return { live:0, ok:0 };
        var dx = cam0.position.x - focus.x, dz = cam0.position.z - focus.z, cy = cam0.position.y, d0 = Math.hypot(dx, cy - camFocusY, dz), farK = 1;
        try{ if(d0 > 0.1 && isFinite(zMax*dist)) farK = Math.max(1, zMax*dist/d0); }catch(e){}
        var views = [{ k:0, f:1 }]; [1, farK].forEach(function(f){ for(var k = 0; k < 4; k++) views.push({ k:k, f:f }); });
        try{
          for(var v = 0; v < views.length && !hit; v++){ var a = views[v].k*Math.PI/2, ca = Math.cos(a), sa = Math.sin(a), f = views[v].f;
            if(v === 0) camera = cam0; else { tc.copy(cam0); tc.position.set(focus.x + (dx*ca + dz*sa)*f, camFocusY + (cy - camFocusY)*f, focus.z + (-dx*sa + dz*ca)*f); tc.lookAt(focus.x, camFocusY, focus.z); tc.updateMatrixWorld(); tc.updateProjectionMatrix(); camera = tc; }
            for(var i = 0; i < live.length && !hit; i++){ var b = live[i];
              for(var c = 0; c < 9 && !hit; c++){ var q = c - 1; if(c === 0) _p27.set(0, 0, 0); else _p27.set((q & 1 ? 0.8 : -0.8)*b.half[0], (q & 2 ? 0.8 : -0.8)*b.half[1], (q & 4 ? 0.8 : -0.8)*b.half[2]);
                _p27.applyQuaternion(b.Q).add(b.P); _q27.copy(_p27).project(camera); if(_q27.z > 1 || Math.abs(_q27.x) > 0.98 || Math.abs(_q27.y) > 0.98) continue;
                tried++; var h = pick(VX + (_q27.x + 1)/2*VW, VY + (1 - _q27.y)/2*VH);
                if(h && h.block && !h.block.keep && !h.block.anchor && !h.block.rack && !h.block.dead && !h.block.prop) hit = { key:h.block.key, view:v }; } } }
        } finally { camera = cam0; }
        return { live:live.length, ok:hit ? 1 : 0, hit:hit, tried:tried }; };
      FX.wide = wide27;
      var lk27 = 0; try{ var f0 = window.__blast.polish.fx27(); lk27 = f0 ? f0.lock : 0; }catch(e){}
      var forced27 = 0; try{ var PB = window.__blast.polish, ff27 = PB.fx27force; if(ff27){ PB.fx27force = function(){ forced27 = 1; return ff27.apply(this, arguments); }; FX.forceGuarded = function(){ forced27 = 0; return ff27.apply(this, arguments); }; } }catch(e){}   // a staged lock (test API) ends as before
      var fi27 = finish; finish = function(){ var f = null; try{ f = window.__blast.polish.fx27(); }catch(e){}
        if(f && f.lock > lk27 && screen === "game" && phase === "plan" && stockLeft() > 0){ lk27 = f.lock; var now = performance.now(), why = null, w = null;
          if(forced27){ forced27 = 0; } else if(ptrs27 > 0 || now - lastPtr27 < 2500) why = "touch"; else if(now - lastMove27 < 1000) why = "camera"; else { try{ w = wide27(); }catch(e){} if(w && w.ok) why = "probe"; }
          if(why){ FX.lockVeto.push({ why:why, lv:levelIdx + 1, wave:wave, left:stockLeft(), pct:+(score()*100).toFixed(1), hit:w && w.hit, t:Math.round(now) }); if(FX.lockVeto.length > 20) FX.lockVeto.shift(); return; }
          FX.lockPass++; }
        if(f) lk27 = f.lock; return fi27.apply(this, arguments); }; }
    // FIX-1229 (Lead 08/12 tester round U-4: "Retry keeps the camera angle I swiped to, so the taps I planned miss"). Measured (i15, L6):
    //   opening yaw 45.6 deg, one swipe -> 128.6, fail, Try Again -> the level opens at 135.6 (frame openCH takes the face NEAREST the
    //   current baseYaw, which the swipe moved). Now a retry of the same level puts baseYaw / defYaw back to what that level started
    //   with on its first play before it is rebuilt, so the opening framing is the same every time. ?fx1229=0 = before.
    if(Q16.get("fx1229") !== "0"){ FX.yawReset = 0; var lv29 = -1, by29 = null, dy29 = null;
      var sl29 = startLevel; startLevel = function(i){ var re = (i === lv29) && !manual && by29 != null;
        if(re){ try{ baseYaw = by29; defYaw = dy29; yaw = by29; FX.yawReset++; }catch(e){} }
        var o = sl29.apply(this, arguments);
        if(!re){ lv29 = i; try{ by29 = baseYaw; dy29 = defYaw; }catch(e){ by29 = null; } }
        return o; }; }
    // FIX-1230 (Lead 08/12 tester round U-2, L10: "the lose line repeats the same sentence 3 times"). failTip returns the level's own
    //   line (L.ftip) on every pct / height / core fail, so a player stuck on one level read the same words every attempt. Now the same
    //   line is not shown a 3rd time in a row on a level: from then on every other fail gets the base game's own state-based hint
    //   (failTip without L.ftip: "Aim LOW: the ground floor.", "Spread them out.", "Hit the columns that still stand." ...) and the
    //   level line comes back on the next. No new words. ?fx1230=0 = before.
    if(Q16.get("fx1230") !== "0"){ FX.tipAlt = 0; var tl30 = { lv:-1, t:null, n:0 };
      var ft30 = failTip; failTip = function(r){ if(!r || r !== lastResult) return ft30.apply(this, arguments);   // only the real fail card counts (not check / copy probes)
        if(tl30.r === r) return tl30.last; var t = ft30.apply(this, arguments);
        try{ if(levelIdx !== tl30.lv){ tl30 = { lv:levelIdx, t:null, n:0 }; }
          if(t && t === tl30.t && tl30.n >= 2 && L && L.ftip){ var f0 = L.ftip, t2 = null;
            // FIX-1240 (Lead 09/12, L44 AI testers: "more blasts, not more TNT" then "Aim LOW: the ground floor" read as conflicting): the
            //   alternate is the level's OWN tip when it has one (L.tip / tip2: "Hit the core low, at the ground floor..."), a level without one keeps its own line
            //   (repeating it beats contradicting it). ?fx1240=0 = the generic hint as FIX-1230 did.
            try{ if(Q16.get("fx1240") !== "0" && typeof levelTip === "function"){ var lt = levelTip(); if(lt){ lt = String(lt).replace(/\n/g, " "); if(lt !== t){ t2 = lt; FX.tipOwn = (FX.tipOwn || 0) + 1; } } } }catch(e40){}
            if(!t2 && Q16.get("fx1240") === "0"){ L.ftip = null; try{ t2 = ft30.apply(this, arguments); } finally { L.ftip = f0; } }   // FIX-1240: no own alternate = keep the level's line (one voice), never the generic hint
            if(t2 && t2 !== t){ FX.tipAlt++; tl30.n = 0; tl30.t = t2; tl30.r = r; tl30.last = t2; return t2; } }
          if(t === tl30.t) tl30.n++; else { tl30.t = t; tl30.n = 1; } tl30.r = r; tl30.last = t; }catch(e){}
        return t; }; }
    // FIX-1231 (Lead 09/12 BACKLOG Feel, tester round 09/12 "taps lost right after the Wrecking Ball, 8/8 on L12"; option b, default
    //   ONLY if Khai is silent by 10/12 20:00: until then ?fx1231=1 turns it on). The ball holds every tap ("Swinging…", then "Wait
    //   until it stops moving") from the swing through the short contact AND until the whole building has settled (stab 0.4 s or
    //   BALL.settleMax). Option b ends the hold once the contact is over (the ball is gone + 0.5 s): the swing is resolved then, so the
    //   next swing / a tap on the chip / TNT placing works at once. The win / fail check the resolve did after the settle is kept: a
    //   watcher runs the same verdict (ok / collateral / street -> finish) once the scene has settled, if no new swing started.
    //   Physics unchanged (the same bodies, the same steps; only when input is accepted). ?fx1231=0 = off, default on (Lead 09/12 go).
    FX.ballEarly = Q16.get("fx1231") !== "0"; /* Lead 09/12 "go": default ON, ?fx1231=0 = off */ FX.ballEarlyN = 0; FX.ballLate = 0;
    if(FX.ballEarly){ var watch31 = false;
      var bs31 = ballStep; ballStep = function(){ var o = bs31.apply(this, arguments);
        try{ var w = ballLive;
          if(w && w.gone >= 0 && !w.rb && gameT - w.gone > 0.5){ FX.ballEarlyN++; watch31 = true; ballResolve(w); }
          else if(watch31 && !ballLive && phase === "plan" && !manual && settled()){ watch31 = false; updateLiveHUD(); var v = verdict();
            if(v.ok || v.code === "collateral" || v.code === "street"){ FX.ballLate++; if(ballAim) ballAimOff(); finish(); } }
          else if(watch31 && (phase !== "plan" || screen !== "game")) watch31 = false; }catch(e){}
        return o; }; }
    // FIX-1232 (Lead 09/12 BACKLOG Feel GD-37: BLAST -> next plan median 17.7 s, target <= 10 s). Measured at a true 60 fps (Playwright
    //   fake clock: rAF, timers and performance.now all virtual) on L2 / L5 / L9: fuse + volley ~2 s, then the "settle" phase 4-12 s
    //   until waveDone (0.5 s at rest, or 2.5 s after the main collapse, cap 4 s / hard 10 s) - most of it a few pieces rolling after
    //   the collapse and its slow-mo. The game already runs the settle 3x (same fixed steps, more per frame: the outcome is unchanged)
    //   after a tap in the collapse and after a decided win (FEEL q6). Now the settle TAIL runs 3x by itself too: once the slow-mo is
    //   over, 1.6 s of game time after the blast, and fewer than 8 pieces still move fast. No button shown. ?fx1232=0 = before.
    FX.ffTail = Q16.get("fx1232") !== "0"; FX.ffTailN = 0;
    FX.wlog = []; var wl32 = null;
    // FIX-1272 (Lead 10/12, L1-L10 wave-1 table: L4 6.1 / L5 6.4 game-s): the 6x tail starts at <= 8 movers (was <= 5) after 2.5 s.
    //   The same fixed steps, only more of them per frame. ?fx1272=1 = on (OFF by default, see below).
    var MV72 = Q16.get("fx1272") === "1" ? 8 : 5;   // OFF by default (10/12: real-play runs vary too much to show a gain, and one L4 run ended at a different %)
    if(FX.ffTail){ var wd32 = waveDone; waveDone = function(){
        try{ var t = gameT - lastBlastT; if(!wl32 || t < wl32.t0) wl32 = { t0:t, ff:null, mvMax:0 };
          var mv = movingCount(); wl32.mvMax = Math.max(wl32.mvMax, mv);
          // the collapse's own slow-mo always plays at its speed: a tail fast-forward this fix started stops when a slow-mo begins
          if(wl32.own && ffwd && slowLeft > 0){ ffwd = false; window.__ffK = 3; wl32.own = false; wl32.paused = (wl32.paused || 0) + 1; }
          if(!ffwd && !manual && phase === "settle" && slowLeft <= 0 && ((t > 1.6 && mv < 8) || t > 4.0)){ ffwd = true; wl32.own = true; FX.ffTailN++; if(wl32.ff == null) wl32.ff = +t.toFixed(2); }
          // only a few pieces rocking (the ones that keep the wave open to the 10 s hard cap): 6x
          if(ffwd && !manual && phase === "settle" && slowLeft <= 0 && t > 2.5 && mv <= MV72){ if(window.__ffK !== 6){ window.__ffK = 6; wl32.ff6 = +t.toFixed(2); } } }catch(e){}
        var r = wd32.apply(this, arguments);
        if(r) window.__ffK = 3;
        try{ if(r && wl32){ FX.wlog.push({ end:+(gameT - lastBlastT).toFixed(2), ff:wl32.ff, ff6:wl32.ff6 || null, paused:wl32.paused || 0, mvMax:wl32.mvMax, mvEnd:movingCount(), stable:+stableT.toFixed(2), timber:typeof l6TimberT !== "undefined" ? l6TimberT : null, dud:dudWave }); if(FX.wlog.length > 40) FX.wlog.shift(); wl32 = null; } }catch(e){}
        return r; }; }
    // FIX-1233 (Lead 09/12 BACKLOG Feel: "win moment: coordinate with Art's win card, <= 2 celebrations"). Measured on next (L2 win, 60 fps
    //   strip): the meter passes 85 % mid-collapse and Feel Q7 stamps "CLEARED!" into the scene (+ confetti, sting, haptic); ~2 s later, on
    //   the result, Art's ux1208 stamp dims the screen and says "CLEARED! LEVEL n +N coins" (its own confetti). Two celebrations (the
    //   limit) but the same word twice, and the first one sits on the falling building. When Art's stamp is in the build, Feel's in-scene
    //   WORD is not drawn: the pass keeps its sting, haptic, meter glow and confetti, the collapse stays in clear view, and "CLEARED!" is
    //   said once, on the card with the reward. Without ux1208 (?ux1208=0) the stamp shows as before. ?fx1233=0 = before.
    FX.oneWord = Q16.get("fx1233") !== "0" && Q16.get("ux1208") !== "0" && [].some.call(document.scripts, function(sc){ return (sc.textContent || "").indexOf("ux8Stamp") >= 0; });
    if(FX.oneWord){ var st33 = document.createElement("style"); st33.id = "fx1233Css"; st33.textContent = "#feelStamp{visibility:hidden!important}"; document.head.appendChild(st33); }
    // FIX-1234 (Lead 09/12, group A, after FIX-1233: "a 30-TNT volley takes 6 s of sequential pops"). detonateAll schedules charge i at
    //   i*FUSE_STEP (0.2 s) of GAME time and the boom ends at n*0.2 + 0.3 s: 10 TNT 2.3 s, 20 TNT 4.3 s, 30 TNT 6.3 s of real time at 1x.
    //   The force timing must not move (physics hashes), so the schedule is kept and only the boom phase runs faster in REAL time with
    //   the game's own fast-forward (same fixed steps, more per frame): rate = boom length / 2.5 s, 1x-6x, so any volley plays in about
    //   2.5 s. A slow-mo that starts in the boom plays at its own speed (no boost while it runs). ?fx1234=0 = before.
    FX.volleyCap = Q16.get("fx1234") !== "0"; FX.volleyK = 1; FX.volleyN = 0;
    if(FX.volleyCap){ var CAP34 = 2.5, own34 = false, k34 = 1;
      var da34 = detonateAll; detonateAll = function(){ var n = 0; try{ n = charges.filter(function(c){ return !c.fired && c.def.kind !== "wreck"; }).length; }catch(e){}
        var o = da34.apply(this, arguments);
        try{ var T = n*FUSE_STEP + 0.3; k34 = Math.min(6, T/CAP34); own34 = false; FX.volleyN = n; FX.volleyK = +k34.toFixed(2); if(k34 > 1.05 && !manual) requestAnimationFrame(tick34); }catch(e){}
        return o; };
      var tick34 = function(){ try{
          if(phase !== "boom" || screen !== "game"){ if(own34){ own34 = false; ffwd = false; window.__ffK = 3; } return; }
          if(slowLeft > 0){ if(own34){ own34 = false; ffwd = false; window.__ffK = 3; } }
          else if(!own34 && !ffwd){ own34 = true; ffwd = true; window.__ffK = k34; }
        }catch(e){} requestAnimationFrame(tick34); }; }
    // FIX-1253 (Lead 10/12, tester L1: "tapping the TNT twice stacked one more, then blasted with 2/4 left"): FIX-1236 skipped L1
    //   entirely; now it is skipped only while the L1 lesson itself runs (tap2.tut().l1: the lesson's own double tap); after it (mill B, the
    //   "Tap twice fast" nudge) a tap on a placed TNT waits 600 ms for the 2nd tap as on every other level. ?fx1253=0 = L1 skipped as before.
    // FIX-1236 (Lead 09/12 from lane A, AI tester L7, 4 of 5 players): the hint "Double-tap the TNT!" made players tap a PLACED TNT twice;
    //   a beginner's two taps are often > 300 ms apart (tap2 T4 window), so each became a stacked TNT (STACKOK): 2 TNT lost, no BLAST.
    //   Now (outside the L1 lesson, no booster aimed): (a) a tap ON an unfired TNT waits 600 ms: a 2nd tap within 40 px in that time =
    //   BLAST and nothing placed; no 2nd tap = the stack is placed as before (late by 0.6 s, stacking stays allowed). (b) a 2nd tap within
    //   600 ms / 40 px of a tap that just placed a TNT = BLAST, nothing more placed (tap2 already does this under 300 ms).
    //   Same 600 ms / 40 px as the L1 lesson's beginner double tap (tap2 TUT_DBL). Input only, no physics change. ?fx1236=0 = before.
    FX.dblTnt = Q16.get("fx1236") !== "0"; FX.dbl36 = { held:0, blast:0, late:0, placedLate:0 };
    if(FX.dblTnt){ var pend36 = null, last36 = null, MS36 = 600, PX36 = 40;
      var t2c36 = function(){ try{ return window.__blast.tap2 && window.__blast.tap2.on() ? window.__blast.tap2.charges() : []; }catch(e){ return []; } };
      var ph36 = "", plan36 = 0; (function tk36(){ try{ if(phase !== ph36){ ph36 = phase; if(phase === "plan") plan36 = performance.now(); } }catch(e){} requestAnimationFrame(tk36); })();
      // the first 300 ms of planning: taps kept during "build" are replayed here (polish R22 / FIX-1225), not a player's double tap
      var skip36 = function(){ return manual || screen !== "game" || phase !== "plan" || (levelIdx === 0 && (Q16.get("fx1253") === "0" || (function(){ try{ return !!window.__blast.tap2.tut().l1; }catch(e){ return true; } })())) || performance.now() - plan36 < 300 || !!document.querySelector("#bbar .r20arm"); };
      var blast36 = function(){ if(placedCount() > 0){ FX.dbl36.blast++; audioInit(); startCountdown(); } };
      // FIX-1242 (Lead 09/12 P0, L44 AI testers: after Retry the level sat in "build" ignoring taps, then wave 1 fired by itself): polish
      //   R22 queues the taps made during "build" on hard / boss levels and replays them 150 + k*520 ms into planning; FIX-1236 read two
      //   replays on the same spot as a double tap = BLAST. Only a REAL release (a pointerup < 150 ms ago) goes through the double-tap
      //   rules now; a replayed tap is placed as before, and a replay on the spot of an earlier replay of the same burst (<= 40 px, < 3 s)
      //   is dropped (3 impatient taps on one spot = 1 TNT, not 3). ?fx1242=0 = before.
      var up36 = -1e9, rp36 = null, ON42 = Q16.get("fx1242") !== "0"; FX.replayDup = 0; FX.replayIn = 0;
      try{ window.addEventListener("pointerup", function(){ up36 = performance.now(); }, true); }catch(e){}
      var ot36 = onTap; onTap = function(x, y){
        if(ON42 && performance.now() - up36 > 150){ var tn = performance.now();
          if(rp36 && tn - rp36.t < 3000 && rp36.pts.some(function(q){ return Math.hypot(q[0] - x, q[1] - y) <= 40; })){ FX.replayDup++; return; }
          if(!rp36 || tn - rp36.t >= 3000) rp36 = { t:tn, pts:[] }; rp36.t = tn; rp36.pts.push([x, y]); FX.replayIn++;
          pend36 = null; last36 = null; return ot36.apply(this, arguments); }
        if(skip36()){ pend36 = null; last36 = null; return ot36.apply(this, arguments); }
        var now = performance.now();
        if(pend36){ var p = pend36; pend36 = null; clearTimeout(p.tm);
          if(now - p.t <= MS36 && Math.hypot(x - p.x, y - p.y) <= PX36){ last36 = null; blast36(); return; }
          ot36.call(this, p.x, p.y); FX.dbl36.placedLate++; }   // a different tap came first: the held stack is placed now, then this tap as usual
        if(last36 && now - last36.t <= MS36 && Math.hypot(x - last36.x, y - last36.y) <= PX36 && placedCount() > last36.n){ last36 = null; FX.dbl36.late++; blast36(); return; }
        // FIX-1273 (Lead 10/12, tap audit L1-10: L3/L6/L8 placements 600-900 ms late): the 600 ms double-tap hold took any tap within
        //   24 px of a placed TNT, and on compact levels the NEXT member is often that close (L8: 9 px apart). Now the hold needs the exact
        //   pick to be that TNT's own member (<= 24 px), or no member at all under the finger within 12 px of the TNT (its sprite); a tap
        //   whose exact pick is ANOTHER member places at once. Timing only (which member is picked is
        //   unchanged). ?fx1273=0 = 24 px as before.
        var ON73 = Q16.get("fx1273") !== "0", hx73 = null; if(ON73){ try{ var hp = window.__blast.tap2.pickExact(x, y); hx73 = hp ? hp.i : -1; }catch(e){ hx73 = null; } }
        var onT = t2c36().some(function(c){ if(!c.on) return false; var d = Math.hypot(c.x - x, c.y - y); if(!ON73 || hx73 === null) return d <= 24; return (d <= 24 && c.host === hx73) || (d <= 12 && hx73 === -1); });
        if(onT){ FX.dbl36.held++; var self = this; pend36 = { x:x, y:y, t:now, tm:setTimeout(function(){ var p = pend36; pend36 = null; if(p && !skip36()){ FX.dbl36.placedLate++; ot36.call(self, p.x, p.y); } }, MS36) }; last36 = null; return; }
        var n0 = placedCount(), r = ot36.apply(this, arguments);
        last36 = placedCount() > n0 && phase === "plan" ? { x:x, y:y, t:now, n:n0 } : null;
        return r; }; }
    // FIX-1238 (Lead 09/12 from lane A, AI tester L6: "the TNT marks on the building are too small"): the marker is a sprite sized in metres;
    //   chargeFace keeps its largest extent >= 34 px but only up to x2.2, so on today's far cameras it stayed 10-16 px tall (L7 base 5 px).
    //   Now the floor is MIN38 px with up to x CAP38 (fx1216-patch.js makes chargeFace read window.__tntMin / __tntCap). Look only: the
    //   charge, its attach point and the blast are unchanged. FX.tntPx() = the markers' on-screen heights. ?fx1238=0 = before.
    FX.tntMin = Q16.get("fx1238") === "0" ? 0 : (+Q16.get("tntmin") || 46);
    // FIX-1257 (Lead 10/12, UX/UI tester UX-213, L15: "a placed TNT is ~20 px, lost on red brick"): the x4 cap stopped the 46 px floor on
    //   far cameras (L15 marker 26 px tall, the red sticks inside it ~15 px). Cap x8, so the floor holds (sticks ~28 px). Size only, no
    //   outline (TNT outline waits for Khai, TF6). ?fx1257=0 = x4 as before.
    if(FX.tntMin){ window.__tntMin = FX.tntMin; window.__tntCap = +Q16.get("tntcap") || (Q16.get("fx1257") === "0" ? 4 : 8); }
    var _v38 = new THREE.Vector3();
    FX.tntPx = function(){ return charges.filter(function(c){ return !c.fired; }).map(function(c){ var g = c.mesh, sp = null; if(!g) return null; g.traverse(function(o){ if(!sp && o.isSprite) sp = o; }); if(!sp) return null;
      g.getWorldPosition(_v38); var d = Math.max(0.1, camera.position.distanceTo(_v38)), pxm = innerHeight/(2*Math.tan(camera.fov*Math.PI/360)*d);
      return { base:Math.round(sp.scale.y*pxm), shown:Math.round(sp.scale.y*g.scale.y*pxm), k:+g.scale.y.toFixed(2) }; }); };
    // FIX-1239 (Lead 09/12 from lane A, AI tester L6: "the last TNT went off by itself"): the base game starts the countdown when the last
    //   TNT is placed; its "tap a charge to stop the fuse" toast is hidden (levels6) and the stop is gone (tap2 T2), so it read as a bug.
    //   Now the player presses BLAST (or double taps) as after every other placement. L1 keeps it (no BLAST button there; tap2 T5).
    //   ?fx1239=0 = before. window.__noAutoN counts the skipped auto starts.
    FX.noAuto = Q16.get("fx1239") !== "0";
    if(FX.noAuto) window.__noAuto = function(i){ return i !== 0; };
    // FIX-1241 (Lead 09/12, L48 / L44 AI testers: "par 9" next to 34-35 TNT used read as "I played badly"): L.par is levels6's default 9
    //   on every level (Object.assign({..., par:9, ...}, levelDef)); no level sets its own and the player never sees it, but the result
    //   record (lastResult.par, what testers / tools read) carried it. It now tracks the level's TNT budget. Data only. ?fx1241=0 = before.
    if(Q16.get("fx1241") !== "0"){ var sl41 = startLevel; startLevel = function(){ var r = sl41.apply(this, arguments);
        try{ if(L && L.charges && L.charges.tnt > 0 && (L.par == null || L.par === 9)) L.par = L.charges.tnt; }catch(e){} return r; }; }
    // FIX-1243 (Lead 09/12 from L39 AI testers: "reached exactly 85 % and the win showed only after the next BLAST"): the win is decided
    //   at waveEnd; a wave may end while a few pieces still move (waveDone: < 3 movers / timber 2.5 s), and when that rubble then pushes
    //   the share over the target during planning nothing looked again until the next wave ended. Now, while planning (not a test / bot
    //   run, no booster in flight, nothing placed yet), the same verdict() is checked every 0.5 s; once it passes the level finishes
    //   at once (the normal win). The rule itself (>= target, v5Pass) is unchanged. FX.planWin counts these. ?fx1243=0 = before.
    FX.planWin = 0; if(Q16.get("debug") === "1") FX._target = function(t){ if(L){ L.target = t; L.maxH = 999; } return L && { target:L.target, maxH:L.maxH, core:!!L.core }; };   // test hook: a real win at a lower target
    if(Q16.get("fx1243") !== "0"){ var t43 = 0; (function tk43(){ try{
        if(screen === "game" && phase === "plan" && !manual && wave >= 2 && placedCount() === 0 && !(typeof bstHold === "function" && bstHold()) && performance.now() - t43 > 500){
          t43 = performance.now(); updateLiveHUD(); var v43 = (Q16.get("debug") === "1" && FX.v43) ? FX.v43() : verdict();   /* FX.v43: test hook, ?debug=1 only */ if(v43 && v43.ok && phase === "plan" && !FX.p59){ FX.planWin++;
            // FIX-1259 (Lead 10/12, L52 lane B: "84.2 % became CLEARED with no blast, why did I win?"): the win moment (Feel Q7 stamp
            //   "CLEARED!" + confetti + the star stinger) plays when the share holds over the target during the collapse; a crossing found
            //   here called finish(), which played the stamp UNDER the win card at the same instant. Now the same moment plays first and the level finishes 0.6 s later
            //   (existing elements only; the verdict and the result are unchanged; played even if the meter showed CLEARED in an earlier wave that
            //   did not win on another rule). ?fx1259=0 = finish at once as before.
            if(Q16.get("fx1259") !== "0"){ FX.p59 = true; FX.clr59 = (FX.clr59 || 0) + 1;
              { clearedShown = true; var st59 = false; try{ var FA = window.__blast.feelApi; if(FA && FA.stamp && window.__blast.feel && window.__blast.feel.q7) st59 = !!FA.stamp(); }catch(e){ FX.err59 = String(e && e.message || e).slice(0, 80); }
                if(!st59){ try{ snd("star", { index:2 }); }catch(e){} try{ screenFlash(0.12); }catch(e){} } FX.st59 = st59; }
              setTimeout(function(){ FX.p59 = false; try{ if(screen === "game" && phase === "plan") finish(); }catch(e){} }, 600); }
            else finish(); } } }catch(e){} requestAnimationFrame(tk43); })(); }
    // FIX-1244 (Lead 09/12 feedback pass L3/L5/L14/L39/L44): after the level is over (phase "done" / the result screen) the rubble keeps
    //   breaking members and comboEvent kept popping "COMBO x67 ... x75" + its sound over the win card (L14: 5 pops after the win). Now
    //   the combo is still counted there (stats unchanged) but shows / sounds nothing once the level is done. ?fx1244=0 = before.
    FX.comboQuiet = 0; if(Q16.get("debug") === "1") FX._ce = function(){ for(var i=0;i<4;i++) comboEvent(); };   // test hook: 4 breaks in a row now
    if(Q16.get("fx1244") !== "0" && typeof comboEvent === "function"){ var ce44 = comboEvent; comboEvent = function(label){
        if(phase === "done" || screen !== "game"){ FX.comboQuiet++; try{ if(typeof v5Stats !== "undefined") v5Stats.combo++; if(gameT - comboT < 1.0) combo++; else combo = 1; comboT = gameT; maxCombo = Math.max(maxCombo, combo); }catch(e){} return; }
        return ce44.apply(this, arguments); }; }
    // FIX-1245 (Lead 10/12, lane A L9 AI testers: "after a swing the camera zooms back out, my next TNT taps miss"): ballAimOff puts the
    //   camera back on the zoom saved when the ball was armed (ballCam0.zoom), dropping a zoom the player chose WHILE aiming. Now the zoom
    //   in use when the swing was tapped is kept when the ball is put away, if the player had changed it from the aim pose (> 3 %);
    //   no change while aiming = the pre-arm zoom as before. Camera only. ?fx1245=0 = before.
    FX.zoomKept = 0;
    if(Q16.get("fx1245") !== "0" && typeof ballThrow === "function" && typeof ballAimOff === "function"){ var z45 = null;
      var bt45 = ballThrow; ballThrow = function(){ try{ if(!manual && ballCam0 && ballAim && Math.abs(zoomT - BALL.zoom) > 0.03*BALL.zoom) z45 = zoomT; }catch(e){} return bt45.apply(this, arguments); };
      var ao45 = ballAimOff; ballAimOff = function(){ try{ if(ballAim && ballCam0 && z45 != null){ ballCam0.zoom = z45; FX.zoomKept++; } }catch(e){} z45 = null; return ao45.apply(this, arguments); };
      var an45 = ballAimOn; if(typeof ballAimOn === "function") ballAimOn = function(){ z45 = null; return an45.apply(this, arguments); }; }
    // FIX-1246 (Lead 10/12, lane A L9 AI testers: "the first ball tap sometimes does nothing"): arming the ball eases the camera to the aim
    //   pose (~0.3 s); a tap on the crosshair in that time was hit-tested against the moving view and refused (measured: a tap 100 ms after
    //   the chip = no swing, 300 ms+ = swing). Now a tap inside the crosshair ring (its on-screen box when tapped, >= 44 px) while the ball
    //   is aimed swings at the crosshair's own spot (the suggested swing, the same call as boost.throwSug). Taps elsewhere: as before.
    //   ?fx1246=0 = before.
    FX.retTap = 0;
    if(Q16.get("fx1246") !== "0"){ var dn46 = null, tr46 = [];
      // the ring slides with the camera for ~0.3 s after arming (~100 px between seeing it and the finger landing): a touch counts as on the
      // crosshair if it is inside the ring where the ring was at any moment of the last 400 ms
      (function tk46(){ try{ if(ballAim && !ballLive && ballSug){ var re = document.getElementById("bRet"), r = re && re.getBoundingClientRect(); if(r && r.width){ var now = performance.now(); tr46.push([r.left + r.width/2, r.top + r.height/2, Math.max(22, r.width/2), now]); while(tr46.length && now - tr46[0][3] > 400) tr46.shift(); } } else tr46.length = 0; }catch(e){} requestAnimationFrame(tk46); })();
      try{ window.addEventListener("pointerdown", function(e){ dn46 = null; try{ if(!(ballAim && !ballLive && ballSug)) return;
          if(tr46.some(function(q){ return Math.hypot(e.clientX - q[0], e.clientY - q[1]) <= q[2]; })) dn46 = { x:e.clientX, y:e.clientY, t:performance.now() }; }catch(x){} }, { capture:true, passive:true }); }catch(e){}
      var ot46 = onTap; onTap = function(x, y){
        try{ var d = dn46; dn46 = null;
          if(d && performance.now() - d.t < 700 && Math.hypot(x - d.x, y - d.y) < 30 && !manual && screen === "game" && phase === "plan" && ballAim && !ballLive && ballSug && ballLeft > 0){
            var res = window.__blast.boost.throwSug(); if(ballLive){ FX.retTap++; return; } } }catch(e){}
        return ot46.apply(this, arguments); }; }
    // FIX-1247 (Lead 10/12, lane A L9 AI testers: "a stuck 2nd ball can only be cancelled with the small red X"): with the ball aimed and
    //   unswung, a real tap on the ball chip (what the tip says: "Tap the chip to cancel") left it armed; only the X (#r22X) put it away
    //   (cause: polish R22's ballBtn wrapper sees its pend flag from the FIRST arm, tries the refund, which is refused once a swing was
    //   made, and returns without putting the ball away; the X does put it away). Now a tap on the ball chip while the ball
    //   is aimed and not swinging calls the chip's own path when the R22 refund applies (no swing yet), else the X's put-away, so the big chip (62 px) cancels as the tip says.
    //   Nothing new on screen. ?fx1247=0 = before.
    FX.chipCancel = 0;
    if(Q16.get("fx1247") !== "0"){ try{ document.addEventListener("click", function(e){ try{
        var b = e.target && e.target.closest && e.target.closest('#bbar [data-k="wreck"]'); if(!b || !e.isTrusted) return;
        if(!(ballAim && !ballLive) || manual) return;
        e.stopImmediatePropagation(); e.preventDefault(); FX.chipCancel++;
        var pd47 = null; try{ pd47 = window.__blast.polish.r22().pend; }catch(x){} if(pd47 && pd47.n === ballStats.throws){ bstTapBtn("wreck"); }   // an unswung fresh ball: the chip's own path (R22 gives the use back)
        else { ballAimOff(); toast(ballLeft ? "Ball put away · " + ballLeft + " left this level" : "Ball put away"); try{ bstSync(); }catch(x){} }   // the X's put-away (works where ballBtn did not)
        }catch(er){} }, true); }catch(e){} }   // the chip's own path (R22 refund on a 2nd tap included), called directly
    // FIX-1248 (Lead 10/12, L2-L11 AI testers "the camera turns after my first TNT", phê 3.2-3.8): a tap during the opening turn finishes
    //   the turn (frame F11) and was eaten (FIX-1125: "aimed at a view that is about to turn"). The turn is now 0.6 s (frame.js), and a tap
    //   that came down while the view was TURNING and lands on a member a TNT can go on (tap2.pickExact: a hit, not a protected building)
    //   is used: it places where the finger was. Taps that hit nothing, a protected building, or come during FIX-1202a's warp are still
    //   eaten. ?fx1248=0 = before (1.2 s, every such tap eaten).
    FX.openKept = 0;
    if(Q16.get("fx1248") !== "0"){ var dn48 = null;
      try{ window.addEventListener("pointerdown", function(e){ dn48 = null; try{ var st = window.__blast.frame.state(); if(screen === "game" && phase === "plan" && st && st.turn && st.live && st.yawD < st.turn - 0.005) dn48 = { x:e.clientX, y:e.clientY, t:performance.now() }; }catch(x){} }, { capture:true, passive:true }); }catch(e){}
      try{ var FA48 = window.__blast.frame, et48 = FA48.eatTap; FA48.eatTap = function(){ var r = et48.apply(this, arguments); var d = dn48; dn48 = null;
          if(r && d && performance.now() - d.t < 1500){ try{ var h = window.__blast.tap2.pickExact(d.x, d.y); if(h && !h.keep){ FX.openKept++; return false; } }catch(x){} }
          return r; }; }catch(e){} }
    // FIX-1249 (Lead 10/12, testers: the "Double-tap the TNT!" hint was unclear): the L1 label (#t2Lbl, polish X9) reads "Tap twice fast to
    //   BLAST" once a TNT is down; same place, same style, words only. ?fx1249=0 = before.
    if(Q16.get("fx1249") !== "0" && typeof stepHand === "function"){ var sh49 = stepHand; stepHand = function(){ var r = sh49.apply(this, arguments);
        try{ var l = document.getElementById("t2Lbl"); if(l && l.textContent === "Double-tap the TNT!") l.textContent = "Tap twice fast to BLAST"; }catch(e){} return r; }; }
    // FIX-1250 (Lead 10/12, AI testers L2 / L9: "a tap placed nothing and said nothing"): a tap with no TNT left returns "empty" and tap2
    //   calls toast("Tap BLAST!"), but uiclean mutes every in-level toast except its 3 tap nudges, so nothing showed (rubble taps that hit
    //   no member already get "Tap a building"; taps on fallen members place). Now that existing line shows, the way the nudges do (the
    //   same #toast, 1.7 s). ?fx1250=0 = before.
    FX.emptySaid = 0;
    if(Q16.get("fx1250") !== "0"){ var ot50 = onTap; onTap = function(x, y){ var n0 = 0; try{ n0 = window.__blast.tap2.stats().log.length; }catch(e){}
        var r = ot50.apply(this, arguments);
        try{ var lg = window.__blast.tap2.stats().log, last = lg[lg.length - 1] || ""; if(lg.length !== n0 && /^(tap|stack):empty/.test(last) && screen === "game" && phase === "plan" && !manual && !(typeof t2NoBlast === "function" && t2NoBlast())){
            var t = document.getElementById("toast"); if(t){ t.textContent = "Tap BLAST!"; t.classList.add("on"); clearTimeout(FX.t50); FX.t50 = setTimeout(function(){ t.classList.remove("on"); }, 1700); FX.emptySaid++; } } }catch(e){}
        return r; }; }
    // FIX-1251 (Lead 10/12, AI testers L9: "after the swing the crosshair and 'Tap to swing' stay, did it hit?"): from the swing on
    //   (ballLeft < BALL.throws; the swing, its settle and any re-arm, while the tip is up), the aim tip's first line reads "1 swing" (the game's own "N swing(s)" words from the
    //   arm toast) instead of "Tap to swing"; its second line, a refusal line or a fresh ball are untouched. ?fx1251=0 = before.
    if(Q16.get("fx1251") !== "0"){ (function tk51(){ try{ if(screen === "game" && ballAim && ballLeft > 0 && ballLeft < BALL.throws){
          var tip = document.getElementById("bAimTip"); if(tip && !tip.classList.contains("hidden") && tip.firstChild && tip.firstChild.nodeType === 3 && tip.firstChild.textContent === "Tap to swing")
            tip.firstChild.textContent = ballLeft + " swing" + (ballLeft === 1 ? "" : "s"); } }catch(e){} requestAnimationFrame(tk51); })(); }
    // FIX-1252 (Lead 10/12, AI testers: "I tapped the falling tank, nothing happened, no word"): a tap during the collapse (boom / settle)
    //   answers with the tap ring only (by design). The first such tap of an attempt now also shows the game's existing line "Wait until it
    //   stops moving" (the ball's wait line) on #toast, once per attempt. ?fx1252=0 = before.
    FX.waitSaid = 0;
    if(Q16.get("fx1252") !== "0"){ var said52 = false, sl52 = startLevel; startLevel = function(){ said52 = false; return sl52.apply(this, arguments); };
      var ot52 = onTap; onTap = function(x, y){ try{ if(!said52 && !manual && screen === "game" && (phase === "boom" || phase === "settle")){ var t = document.getElementById("toast");
            if(t){ said52 = true; FX.waitSaid++; t.textContent = "Wait until it stops moving"; t.classList.add("on"); clearTimeout(FX.t52); FX.t52 = setTimeout(function(){ t.classList.remove("on"); }, 1700); } } }catch(e){}
        return ot52.apply(this, arguments); }; }
    // FIX-1254 (Lead 10/12 A1+A2, tester L9: "a tap off the crosshair is ignored, no feedback; the text box covers the target"): a ball
    //   tap that hits no building already turned the ring red + shook it and set the tip to "Tap the building", but the next frame put the
    //   ring back on the suggested target (it follows ballSug every frame) and the tip already read "Tap the building", so nothing seemed
    //   to happen. Now (A1) the miss lets go of the suggestion for that moment: the red ring stays where the finger landed and the tip
    //   flashes; polish FX26's own 1.4 s restore puts the ring back on the target. (A2) the aim tip leaves the ring and sits at the top of
    //   the screen under the level pill (same words, same look), so it no longer covers the tower's legs. ?fx1254=0 = before.
    FX.miss54 = 0;
    if(Q16.get("fx1254") !== "0"){ document.documentElement.classList.add("fx1254");
      var st54 = document.createElement("style"); st54.id = "fx1254css";
      st54.textContent = "html.fx1254 body #bAimTip{position:fixed!important;left:50%!important;top:calc(env(safe-area-inset-top) + 96px)!important;transform:translateX(-50%)!important;z-index:30}" +
        "html.fx1254 body #bRet.hidden + #bAimTip{display:none!important}" +
        "html.fx1254 body #bAimTip.f54{animation:f54 .5s ease-out}" +
        "@keyframes f54{0%{scale:1;background:#FF5A3C}35%{scale:1.14;background:#FF5A3C}100%{scale:1}}" +
        "@media (prefers-reduced-motion:reduce){html.fx1254 body #bAimTip.f54{animation:none}}";
      document.head.appendChild(st54);
      try{ var re54 = document.getElementById("bRet"), tp54 = document.getElementById("bAimTip"); if(re54 && tp54 && tp54.parentNode === re54) re54.parentNode.insertBefore(tp54, re54.nextSibling); }catch(e){}
      if(typeof bstTap === "function"){ var bt54 = bstTap; bstTap = function(x, y){
          var aim = false, r0 = 0; try{ aim = !!ballAim && !ballLive; r0 = ballStats.refused; }catch(e){}
          var o = bt54.apply(this, arguments);
          try{ var ret = document.getElementById("bRet");
            if(aim && ballAim && !ballLive && ballStats.refused === r0 && ret && ret.classList.contains("bad")){
              FX.miss54++; ballSug = null; try{ BR.preview.visible = false; }catch(e){}
              ret.style.left = Math.round(x) + "px"; ret.style.top = Math.round(y) + "px";
              var tip = document.getElementById("bAimTip"); if(tip){ tip.classList.remove("f54"); void tip.offsetWidth; tip.classList.add("f54"); }
              clearTimeout(FX.t54); FX.t54 = setTimeout(function(){ try{ if(screen === "game" && phase === "plan" && ballAim && !ballLive && !ballSug){ ballRet(true); ballSuggest(); } }catch(e){} }, 1600); } }catch(e){}
          return o; }; } }
    // FIX-1255t (Lead 10/12, NOT on by default: a new interaction rule, waits for Khai): ?fx1255t=1 = a tap on the win moment, 0.8 s or
    //   more after it starts, goes Home at once (the same goHome the 3 s timer calls). Off = the win moment always plays its full hold.
    FX.winSkip = 0;
    if(Q16.get("fx1255t") === "1"){ var w55 = 0, sr55 = showResult; showResult = function(){ var r = lastResult, o = sr55.apply(this, arguments); try{ w55 = r && r.ok && !manual ? performance.now() : 0; }catch(e){} return o; };
      document.addEventListener("pointerdown", function(){ try{ if(w55 && screen === "result" && lastResult && lastResult.ok && performance.now() - w55 >= 800){ var nc = document.getElementById("bNew"); if(nc && !nc.classList.contains("hidden")) return; w55 = 0; FX.winSkip++; goHome(); } }catch(e){} }, { capture:true, passive:true }); }
    // FIX-1256 (Lead 10/12, UX/UI tester UX-216, L30: the ball chip said "Unlocks at Level 19"): bstUnlocked read only save.bseen (set
    //   when the booster's NEW! card is claimed), never the level, so a save without that mark kept a booster locked forever. Now a booster
    //   is also usable on any level AFTER its unlock level (intro.lockLv); on the unlock level itself its card still introduces it.
    //   ?fx1256=0 = before.
    FX.unl56 = 0;
    if(Q16.get("fx1256") !== "0" && typeof bstUnlocked === "function"){ var bu56 = bstUnlocked; bstUnlocked = function(k){ if(bu56.apply(this, arguments)) return true;
        try{ if(BOOST[k] && BOOST[k].hidden) return false; var n = window.__blast.intro && window.__blast.intro.lockLv(k); if(n && levelIdx + 1 > n){ FX.unl56++; return true; } }catch(e){}
        return false; }; }
    // FIX-1258 (Lead 10/12, UX/UI tester UX-215: "3 grey lock chips with no label on the HUD from L1"): a locked booster chip is shown
    //   only from 1 level before it opens (intro.lockLv - 1); earlier it is hidden (display none on the chip and its tap catcher; sflay places each chip absolutely, so nothing else moves). Removes, adds
    //   nothing. ?fx1258=0 = before. FIX-1258z (default ON, Lead 10/12 lane B L8 "lock next to BLAST never explained"; ?fx1258z=0 = 1 level lead): no lead level, the chip
    //   appears only when the booster opens (its own unlock card explains it), so no unexplained lock is ever on the HUD.
    if(Q16.get("fx1258") !== "0"){ (function tk58(){ try{ var bar = document.getElementById("bbar"); if(bar) bar.querySelectorAll("[data-k]").forEach(function(e){ var k = e.dataset.k, hide = false;
            try{ if(screen === "game" && !bstUnlocked(k)){ var n = window.__blast.intro && window.__blast.intro.lockLv(k); hide = !!n && levelIdx + 1 < n - (Q16.get("fx1258z") === "0" ? 1 : 0); } }catch(x){}
            if(hide !== (e.dataset.h58 === "1")){ e.dataset.h58 = hide ? "1" : ""; [e, document.querySelector('.sfLk[data-k="' + k + '"]')].forEach(function(o){ if(o){ if(hide) o.style.setProperty("display", "none", "important"); else o.style.removeProperty("display"); } }); } }); }catch(e){}
        setTimeout(tk58, 200); })(); }
    // FIX-1260 (Lead 10/12, L52 lane B: "waves stop at 82-84 %, I can't tell what counts"), OFF by default: ?wavegain=1 (new information
    //   shown to the player: Khai decides, with UX-212). A: when a wave ends and planning resumes, #toast says what that wave gained
    //   ("+23 %"). B: while the share is under the target by < 5 points, the in-level meter label shows one decimal ("84.2 %"), floored
    //   like v5Pct, so the slow creep reads as progress. No placement hint (NOHINT), look only, no physics change.
    FX.wg = { waves:0, dec:0 };
    if(Q16.get("wavegain") === "1"){ var p60 = 0, ph60 = "";
      var we60 = waveEnd; waveEnd = function(){ var r = we60.apply(this, arguments);
        try{ if(!manual && screen === "game" && phase === "plan"){ var pc = typeof livePct === "function" ? livePct() : (window.__blast.state().pct || 0), g = Math.floor(pc*100 + 1e-6) - Math.floor(p60*100 + 1e-6); p60 = pc;
            if(g > 0){ var t = document.getElementById("toast"); if(t){ t.textContent = "+" + g + " %"; t.classList.add("on"); clearTimeout(FX.t60); FX.t60 = setTimeout(function(){ t.classList.remove("on"); }, 1700); FX.wg.waves++; } } } }catch(e){}
        return r; };
      var sl60 = startLevel; startLevel = function(){ p60 = 0; return sl60.apply(this, arguments); };
      var sm60 = setMeter; setMeter = function(p){ var o = sm60.apply(this, arguments);
        try{ var e = document.getElementById("mPct"); if(e && L && p < L.target && L.target - p < 0.05){ var tx = (Math.floor(p*1000 + 1e-6)/10).toFixed(1) + "%"; if(e.textContent !== tx){ e.textContent = tx; FX.wg.dec++; } meterPct = -1; } }catch(x){}
        return o; }; }
    // FIX-1262 (Lead 10/12, lane A L9: "a fast player wastes the first swing"): a tap within 350 ms of arming the ball (a second tap of a
    //   double tap on the chip, or a tap already on its way) does not swing; it is dropped silently and the aim stays. Later taps swing as
    //   before (FIX-1246 ring trail included). ?fx1262=0 = before.
    FX.armEat = 0;
    if(Q16.get("fx1262") !== "0" && typeof ballAimOn === "function" && typeof bstTap === "function"){ var arm62 = -1e9, MS62 = +Q16.get("armms") || 350;   // ?armms=<ms>: test hook (a slow harness cannot tap twice within 350 ms)
      var bo62 = ballAimOn; ballAimOn = function(){ arm62 = performance.now(); return bo62.apply(this, arguments); };
      var bt62 = bstTap; bstTap = function(x, y){ try{ if(ballAim && !ballLive && performance.now() - arm62 < MS62){ FX.armEat++; return true; } }catch(e){} return bt62.apply(this, arguments); };
      try{ var BB = window.__blast.boost, ts62 = BB && BB.throwSug; if(ts62) BB.throwSug = function(){ try{ if(ballAim && !ballLive && performance.now() - arm62 < MS62){ FX.armEat++; return null; } }catch(e){} return ts62.apply(this, arguments); }; }catch(e){} }
    // FIX-1263 (Lead 10/12, lane B L41: "a stream of coins flies into the pill and it still says 0"): under the T2 coin rule the level
    //   pays a fixed reward at the win (10 / 20 / 30), debris coins never reach the wallet, yet the base fountain (#coins) and the Feel Q5
    //   stream (#feelLay) still flew them into the coin pill during the level. While a level is played with T2 on, those flying coins are
    //   hidden (the wallet, the result's +N flight and every number are unchanged; the pill's own count-up at the win stays).
    //   OFF by default until Khai picks (Lead 10/12, Can Khai row 41: the Q5 stream / fountain are decided visuals): ?fx1263=1 = on.
    FX.coinHide = 0;
    if(Q16.get("fx1263") === "1"){ var st63 = document.createElement("style"); st63.id = "fx1263css";
      st63.textContent = "html.fx1263g #coins .coin, html.fx1263g #feelLay .coin{visibility:hidden!important}"; document.head.appendChild(st63);
      (function tk63(){ try{ var on = screen === "game" && !manual && !!(window.__blast.tap2 && window.__blast.tap2.flags && window.__blast.tap2.flags().coin);
          if(on !== document.documentElement.classList.contains("fx1263g")){ document.documentElement.classList.toggle("fx1263g", on); if(on) FX.coinHide++; } }catch(e){} setTimeout(tk63, 120); })(); }
    // FIX-1264 (Lead 10/12, L31 lane C 5/9 runs: "after a Sky Strike no TNT for 3-20 s, no feedback; targeting can stay stuck"): the
    //   strike held every tap (skyTap returns true while skyLive) from the marker until the whole building settled (stab 0.4 s or
    //   SKY.settleMax). Same cure as the ball (FIX-1231): the hold ends 0.5 s after the impact; the win / fail check the resolve did is
    //   kept by a watcher that runs the same verdict once the scene settles (if no new strike / wave started). Also a tap on a member
    //   whose roof column skyTop() could not find returned "none" and stayed armed with no word: it now strikes the tapped member's own
    //   top. Input / timing only: the same bodies and steps. ?fx1264=0 = before.
    FX.skyEarly = 0; FX.skyLate = 0; FX.skyTopFb = 0;
    if(Q16.get("fx1264") !== "0" && typeof skyStep === "function"){ var watch64 = false;
      var ss64 = skyStep; skyStep = function(){ var w = skyLive;
        if(w && w.hit && !manual && gameT - w.hitT > 0.5){ FX.skyEarly++; watch64 = true; skyLive = null; try{ if(typeof l6Frozen !== "undefined") l6Frozen = false; bstSync(); syncHUD(); }catch(e){} return; }
        var o = ss64.apply(this, arguments);
        try{ if(watch64 && !skyLive && phase === "plan" && !manual && settled()){ watch64 = false; if(typeof l6RestStart === "function" && !noFinish) l6RestStart(); updateLiveHUD(); var v = verdict();
              if(v.ok || v.code === "collateral" || v.code === "street"){ FX.skyLate++; finish(); } else { bstSync(); syncHUD(); } }
            else if(watch64 && (phase !== "plan" || screen !== "game")) watch64 = false; }catch(e){}
        return o; };
      if(typeof skyTop === "function"){ var st64 = skyTop; skyTop = function(x, z){ var r = st64.apply(this, arguments); if(r || !FX.pick64) return r;
          var b = FX.pick64; FX.skyTopFb++; return { y:b.P.y + b.half[1], b:b }; };
        var sk64 = skyStrike; skyStrike = function(b){ FX.pick64 = b && !b.dead && b.rb && !b.anchor && !b.keep ? b : null; try{ return sk64.apply(this, arguments); } finally { FX.pick64 = null; } }; } }
    // FIX-1266 (Lead 10/12, L58 "the sky-bridge slab hangs in the air after one tower falls"): a per-level bond knob in the level data,
    //   for Level to set. L.weakParts = ["S", ...]: the members of those parts (b.bid) get the existing .weak flag before the bonds are
    //   made (bondCaps x0.6, as any weak member). L.bondScale = { S:0.3, ... }: after linkAll, every bond touching a member of that part
    //   has its caps (t / s / m / c) scaled by the factor (the smallest factor when both ends are listed); a key "S-V" scales only the
    //   bonds BETWEEN parts S and V (the joint between two bridge decks: carries nothing while both towers stand, so no sag at spawn;
    //   once one tower goes it is the only thing holding its deck up). Stiffness unchanged. Unset on a level = nothing changes (same bonds, same hash). ?fx1266=0 = knob ignored.
    FX.bond66 = { weak:0, scaled:0, lv:null };
    if(Q16.get("fx1266") !== "0" && typeof linkAll === "function"){ var la66 = linkAll; linkAll = function(){
        var wp = L && L.weakParts, bs = L && L.bondScale, n0 = links.length;
        if(Q16.get("debug") === "1"){ var qb = Q16.get("bondscale"), qw = Q16.get("weakparts");   // test hooks (?debug=1 only): ?bondscale=S:0.3,V:0.3  ?weakparts=S,V
          if(qb){ bs = {}; qb.split(",").forEach(function(x){ var kv = x.split(":"); bs[kv[0]] = +kv[1]; }); } if(qw) wp = qw.split(","); }
        if(wp && wp.length) blocks.forEach(function(b){ if(b.bid != null && wp.indexOf(b.bid) >= 0 && !b.weak){ b.weak = true; FX.bond66.weak++; } });
        var r = la66.apply(this, arguments);
        if(bs && typeof bs === "object") for(var i = n0; i < links.length; i++){ var lk = links[i], fa = bs[lk.a.bid], fb = bs[lk.b.bid], fp = bs[lk.a.bid + "-" + lk.b.bid] != null ? bs[lk.a.bid + "-" + lk.b.bid] : bs[lk.b.bid + "-" + lk.a.bid], k = fp != null && lk.a.bid !== lk.b.bid ? +fp : Math.min(fa != null ? +fa : 1, fb != null ? +fb : 1);
            if(k > 0 && k < 1){ lk.cap = { t:lk.cap.t*k, s:lk.cap.s*k, m:lk.cap.m*k, c:lk.cap.c*k }; FX.bond66.scaled++; } }
        FX.bond66.lv = L && L.name; return r; }; }
    // FIX-1267 (Lead 10/12, lane A L3 first-timers: "~30 s of nothing at 75 % before wave 2"), OFF by default: ?fx1267=1. After a wave
    //   that ended short of the target, planning resumes with TNT left and nothing says another BLAST is allowed (the "Blast again!"
    //   moment is scheduled from L11). With TNT placed and no touch for 4 s, the BLAST button plays the existing tap2 glow (t2Glow2),
    //   once per attempt; with nothing placed (lane A L3: the usual case) the TNT counter does the coin pill's 1.15x bump 3 times instead (the idle "tap a building" hand is L1 only). Existing animations only.
    FX.glow67 = 0;
    if(Q16.get("fx1267") === "1"){ var short67 = false, done67 = false, plan67 = 0, touch67 = 0;
      var anim67 = null; try{ window.addEventListener("pointerdown", function(){ touch67 = performance.now(); if(anim67){ try{ anim67.cancel(); }catch(x){} anim67 = null; } }, true); }catch(e){}
      var sl67 = startLevel; startLevel = function(){ short67 = false; done67 = false; if(anim67){ try{ anim67.cancel(); }catch(x){} anim67 = null; } return sl67.apply(this, arguments); };
      var ph67 = "";
      (function tk67(){ try{ if(anim67 && (screen !== "game" || phase !== "plan")){ try{ anim67.cancel(); }catch(x){} anim67 = null; } if(phase !== ph67){ (FX.ph67 = FX.ph67 || []).push(ph67 + ">" + phase); if(FX.ph67.length > 20) FX.ph67.shift(); if(phase === "plan" && (ph67 === "settle" || ph67 === "boom") && !manual && screen === "game"){ short67 = true; plan67 = performance.now(); } ph67 = phase; }
          if(short67 && !done67 && screen === "game" && phase === "plan" && !manual && performance.now() - Math.max(plan67, touch67) > 4000){
            // r3 (lane A: a 3-beat bump was missed / read as "level over"): the cue LOOPS (the 1.15x bump + a brightness glow, the t2Glow
            //   look) until the first touch, on BLAST when TNT is placed, else on the TNT counter.
            var el67 = placedCount() > 0 ? document.getElementById("blast") : (stockLeft() > 0 ? document.querySelector("#hud .chip, .chip") : null);
            if(el67 && el67.getBoundingClientRect().width && el67.animate){ done67 = true; if(placedCount() > 0) FX.glow67++; else FX.pulse67 = (FX.pulse67 || 0) + 1;
              anim67 = el67.animate([{ transform:"scale(1)", filter:"brightness(1)" }, { transform:"scale(1.15)", filter:"brightness(1.35) drop-shadow(0 0 8px #FFD34D)" }, { transform:"scale(1)", filter:"brightness(1)" }], { duration:700, iterations:Infinity, easing:"ease-in-out" }); } } }catch(e){}
        setTimeout(tk67, 250); })(); }
    // FIX-1279 (Lead 10/12, Level D L7 testers: "cleanup waves are dull, rubble taps place nothing"), default ON (Lead, after 6 A/B
    //   testers: lost L7 taps 2/77 on vs 8/120 off; the only clue for 2/2 who met it); ?fx1279=0 = before. (b) the pulse is DROPPED (0/6 noticed).
    //   Measured L7 (both layouts): after the main fall about half the rubble on screen picks nothing (14/26, 13/29), and a lost tap
    //   says "Tap a building" over the building's own remains. Existing feedback only: (a) a miss whose finger is on a rubble piece shows
    //   the existing "Tap the building" toast instead. No placement change, no physics.
    FX.rub79 = { miss:0, rubble:0 };
    if(Q16.get("fx1279") !== "0"){ var tp79 = null;
      try{ window.addEventListener("pointerdown", function(e){ tp79 = { x:e.clientX, y:e.clientY, t:performance.now() }; }, true); }catch(e){}
      var onRub79 = function(x, y){ for(var i = 0; i < blocks.length; i++){ var b = blocks[i]; if(!b.dead || !b.rubble) continue; var s = toScreen(b.P); if(!s || !s.on) continue;
          var e = toScreen({ x:b.P.x + Math.max(b.half[0], b.half[1], b.half[2]), y:b.P.y, z:b.P.z }), r = Math.max(14, e ? Math.hypot(e.x - s.x, e.y - s.y) : 0);
          if(Math.hypot(s.x - x, s.y - y) <= r) return true; } return false; };
      var t079 = toast; toast = function(msg){ try{ if(msg === "Tap a building" && screen === "game" && phase === "plan" && tp79 && performance.now() - tp79.t < 600){ FX.rub79.miss++;
            if(onRub79(tp79.x, tp79.y)){ FX.rub79.rubble++; msg = "Tap the building"; } } }catch(e){}
        return t079.apply(this, arguments.length > 1 ? [msg].concat([].slice.call(arguments, 1)) : [msg]); }; }
    // FIX-1280 (Lead 10/12, 3/6 L6/L7 testers: "Skip ahead did nothing"), default ON (Lead, after 6 A/B testers: "x3" read as fast-forward
    //   3/3 vs "can't tell if Skip ahead worked" 2/3; the tap bump noticed 0/3 -> dropped); ?fx1280=0 = before. Measured: the pill only appears
    //   once a tap on the world has ALREADY started the 3x fast-forward (fastForward() both speeds up and shows it), so a tap on the pill
    //   adds nothing (L6: 0.074 -> 0.119 game-s/s on the world tap, 0.131 after the pill tap). Feedback only, no speed change: the pill
    //   says what is happening ("x3" with its glyph, not "Skip ahead").
    FX.ff80 = { shown:0, taps:0 };
    if(Q16.get("fx1280") !== "0"){ var ff80 = document.getElementById("ff");
      if(ff80){ var lab80 = function(){ var l = ff80.querySelector(".r21l"); if(l && l.textContent !== "\u00d73"){ l.textContent = "\u00d73"; } ff80.setAttribute("aria-label", "Fast forward \u00d73"); };
        try{ new MutationObserver(function(){ if(!ff80.classList.contains("hidden")){ FX.ff80.shown++; lab80(); } }).observe(ff80, { attributes:true, attributeFilter:["class"], childList:true }); }catch(e){}
        lab80();
        ff80.addEventListener("click", function(){ FX.ff80.taps++; }, true); } }
    // FIX-1281 (Lead 10/12, 6 L6/L7 testers: 62/424 taps fell during the collapse, 4/6 of them meant "put TNT here"), OFF by default:
    //   ?fx1281=1. Like FIX-1225 for the rebuild: a short tap on a member during boom / settle is KEPT (the member, not the screen point:
    //   the post-blast refit moves the camera) and placed when planning opens and the view has settled, only if that member is still
    //   standing (standing(): not dropped / tilted), is not protected, has no TNT on it yet, and a tap on its centre on screen picks it
    //   (tap2.pickExact). Otherwise it is dropped silently. Up to 3 distinct members, played 0.8 s apart (never a double tap), in tap
    //   order, through the game's own onTap (same rules, sounds and stock). The tap still fast-forwards as before. No physics change.
    FX.st81 = { kept:0, placed:0, dropped:0 };
    if(Q16.get("fx1281") === "1"){ var keep81 = [], down81 = null, run81 = false;
      var sl81 = startLevel; startLevel = function(){ keep81 = []; return sl81.apply(this, arguments); };
      var plan81 = 0, ph81 = ""; (function tk81(){ try{ if(phase !== ph81){ ph81 = phase; if(phase === "plan") plan81 = performance.now(); } }catch(e){} requestAnimationFrame(tk81); })();
      // the game ignores taps in the first moments of planning (measured: a replay at once placed nothing, the same call 1 s later did),
      //   so a kept tap waits for >= 0.5 s of planning and a settled view, and is retried (up to 3 s) until the TNT count moves
      var play81 = function(){ if(!keep81.length){ run81 = false; return; } if(screen !== "game" || manual || (phase !== "plan" && phase !== "boom" && phase !== "settle" && phase !== "countdown")){ FX.st81.dropped += keep81.length; keep81 = []; run81 = false; return; }
          if(phase !== "plan" || performance.now() - plan81 < 500){ setTimeout(play81, 150); return; }
          var st = null; try{ st = window.__blast.frame.state(); }catch(e){} var k = keep81[0]; if(!k.pt) k.pt = performance.now();
          if(st && st.live && !st.settled && performance.now() - k.pt < 4000){ setTimeout(play81, 150); return; }
          var b = blocks[k.i], ok = false, valid = false;
          try{ if(b && !b.dead && !b.keep && !b.anchor && standing(b) && !charges.some(function(c){ return !c.fired && c.host === b; }) && stockLeft() > 0){
              var sc = toScreen(b.P), h = sc && sc.on ? window.__blast.tap2.pickExact(sc.x, sc.y) : null;
              if(h && h.i === k.i && !h.keep){ valid = true; var n0 = stockLeft(); onTap(sc.x, sc.y); ok = stockLeft() < n0; } } }catch(e){}
          if(valid && !ok && performance.now() - k.pt < 3000){ setTimeout(play81, 250); return; }   // not taken yet: try again shortly
          keep81.shift(); if(ok) FX.st81.placed++; else FX.st81.dropped++;
          if(keep81.length){ setTimeout(play81, ok ? 800 : 0); } else run81 = false; };
      try{ var cv81 = renderer.domElement;
        cv81.addEventListener("pointerdown", function(e){ down81 = (!manual && screen === "game" && (phase === "boom" || phase === "settle") && e.isPrimary !== false) ? { x:e.clientX, y:e.clientY, t:performance.now() } : null; }, { capture:true, passive:true });
        cv81.addEventListener("pointerup", function(e){ var d = down81; down81 = null; if(!d || screen !== "game" || (phase !== "boom" && phase !== "settle")) return;
          if(Math.hypot(e.clientX - d.x, e.clientY - d.y) > 12 || performance.now() - d.t > 600) return;
          var h = null; try{ h = window.__blast.tap2.pickExact(e.clientX, e.clientY); }catch(x){} if(!h || h.keep || h.i < 0) return;
          if(keep81.some(function(k){ return k.i === h.i; }) || keep81.length >= 3) return;
          keep81.push({ i:h.i, t:performance.now() }); FX.st81.kept++; if(!run81){ run81 = true; setTimeout(play81, 200); } }, { capture:true, passive:true }); }catch(e){} }
    // FIX-1282 (Lead 10/12, lane B L1-10 run: "on L9 the ball tutorial / aim swallow the first 6-7 TNT taps").
    //   Measured (next 0a3e471, fresh L9): (1) the forced chip step BLOCKS taps on the building (3/3), the only answer is the chip's nudge;
    //   (2) in aim a building tap is the swing (intended, unchanged); (3) during the swing taps are swallowed ("Swinging..."). Now:
    //   (a) a blocked tap ON A BUILDING during the Wrecking Ball's forced step also says "Try the Wrecking Ball first" (new copy: Khai
    //   sees it before it goes default); (b) a tap on a member during a live swing is kept (by member, as FIX-1281) and placed as a TNT
    //   once the ball has resolved and is put away (aim off, planning), only if that member still stands, has no TNT and its centre picks
    //   it; else dropped. Up to 3, 0.8 s apart, through onTap. No physics change, no tutorial timing change (Khai row 47).
    FX.b82 = { said:0, kept:0, placed:0, dropped:0 };
    //   Lead 10/12 after 6 A/B testers (0 unwanted TNT, taps not doing what was meant 8 vs 10): (b) default ON (?fx1282=0 = before);
    //   (a) is new copy (Khai's sheet): only with ?fx1282a=1.
    if(Q16.get("fx1282") !== "0"){ var tm82 = 0;
      var say82 = function(msg){ var t = document.getElementById("toast"); if(!t) return; t.textContent = msg; t.classList.add("on"); clearTimeout(tm82); tm82 = setTimeout(function(){ t.classList.remove("on"); }, 1700); };
      if(Q16.get("fx1282a") === "1") try{ var dim82 = document.getElementById("inDim"), bl82 = 0;
        if(dim82) dim82.addEventListener("click", function(e){ try{ var I = window.__blast.intro, st = I && I.state(); if(!st) return; var b = st.blocked || 0, nb = b > bl82; bl82 = b;
            if(!nb || st.forced !== "wreck" || screen !== "game" || phase !== "plan") return;
            var h = window.__blast.tap2.pickExact(e.clientX, e.clientY); if(!h || h.keep) return;
            FX.b82.said++; say82("Try the Wrecking Ball first"); }catch(x){} }, true); }catch(e){}
      var keep82 = [], down82 = null, run82 = false, free82 = 0;
      var sl82 = startLevel; startLevel = function(){ keep82 = []; return sl82.apply(this, arguments); };
      (function tk82(){ try{ if(typeof ballLive !== "undefined" && (ballLive || ballAim)) free82 = 0; else if(!free82) free82 = performance.now(); }catch(e){} requestAnimationFrame(tk82); })();
      var play82 = function(){ if(!keep82.length){ run82 = false; return; } if(screen !== "game" || manual){ FX.b82.dropped += keep82.length; keep82 = []; run82 = false; return; }
          var k = keep82[0]; if(!k.pt) k.pt = performance.now();
          if(phase !== "plan"){ FX.b82.dropped += keep82.length; keep82 = []; run82 = false; return; }   // BLAST / level end first: the taps are stale
          if(ballLive || ballAim || !free82 || performance.now() - free82 < 500){ setTimeout(play82, 200); return; }   // wait for the ball however long it takes
          var b = blocks[k.i], ok = false, valid = false;
          try{ if(b && !b.dead && !b.keep && !b.anchor && standing(b) && !charges.some(function(c){ return !c.fired && c.host === b; }) && stockLeft() > 0){
              var sc = toScreen(b.P), h = sc && sc.on ? window.__blast.tap2.pickExact(sc.x, sc.y) : null;
              if(h && h.i === k.i && !h.keep){ valid = true; var n0 = stockLeft(); onTap(sc.x, sc.y); ok = stockLeft() < n0; } } }catch(e){}
          if(valid && !ok && performance.now() - k.pt < 3000){ setTimeout(play82, 250); return; }
          keep82.shift(); if(ok) FX.b82.placed++; else FX.b82.dropped++;
          if(keep82.length){ keep82[0].pt = 0; setTimeout(play82, ok ? 800 : 0); } else run82 = false; };
      try{ var cv82 = renderer.domElement;
        cv82.addEventListener("pointerdown", function(e){ down82 = (!manual && screen === "game" && phase === "plan" && typeof ballLive !== "undefined" && ballLive && e.isPrimary !== false) ? { x:e.clientX, y:e.clientY, t:performance.now() } : null; }, { capture:true, passive:true });
        cv82.addEventListener("pointerup", function(e){ var d = down82; down82 = null; if(!d || screen !== "game") return;
          if(Math.hypot(e.clientX - d.x, e.clientY - d.y) > 12 || performance.now() - d.t > 600) return;
          var h = null; try{ h = window.__blast.tap2.pickExact(e.clientX, e.clientY); }catch(x){} if(!h || h.keep || h.i < 0) return;
          if(keep82.some(function(k){ return k.i === h.i; }) || keep82.length >= 3) return;
          keep82.push({ i:h.i, t:performance.now() }); FX.b82.kept++; if(!run82){ run82 = true; setTimeout(play82, 200); }
          // Lead 10/12 (FIX-1283 A/B on2: "WAIT UNTIL IT STOPS MOVING, then the TNT came anyway: confusing"): a kept tap is not refused,
          //   so the polish wait toast this same tap raises ("Swinging…" / "Wait until it stops moving") is taken down; the TNT is the answer
          [0, 60, 200].forEach(function(ms){ setTimeout(function(){ try{ var t = document.getElementById("toast"); if(t && /^(Swinging|Wait until it stops moving)/.test(t.textContent) && t.classList.contains("on")){ t.classList.remove("on"); FX.b82.quiet = (FX.b82.quiet || 0) + 1; } }catch(x){} }, ms); }); }, { capture:true, passive:true }); }catch(e){} }
    // FIX-1283 (Lead 10/12, L9 A/B: 4/6 runs lost their first 1-2 taps BEFORE the forced ball step's dim was up), OFF by default:
    //   ?fx1283=1. Measured (fresh L9): the tap lands in "build" (the level drop-in, first play: FIX-1225 only keeps retries), tap2
    //   answers with its grey ring only; the forced step opens ~1 s later. Now on a level whose intro still has a forced step to show
    //   (intro.busy()), a short tap on a member during "build" is held, and once the forced step's dim is up it is played on the dim as
    //   a click at the same point: the dim's own blocked-tap path (chip nudge; + "Try the Wrecking Ball first" with ?fx1282a=1). Up to 2.
    //   No TNT is ever placed from a held tap; if no forced step opens within 2 s of planning, they are dropped.
    FX.pd83 = { held:0, played:0, dropped:0 };
    if(Q16.get("fx1283") === "1"){ var held83 = [], down83 = null;
      var sl83 = startLevel; startLevel = function(){ held83 = []; return sl83.apply(this, arguments); };
      var busy83 = function(){ try{ return window.__blast.intro.busy(); }catch(e){ return false; } };
      try{ var cv83 = renderer.domElement;
        cv83.addEventListener("pointerdown", function(e){ down83 = (!manual && screen === "game" && phase === "build" && busy83()) ? { x:e.clientX, y:e.clientY, t:performance.now() } : null; }, { capture:true, passive:true });
        cv83.addEventListener("pointerup", function(e){ var d = down83; down83 = null; if(!d || phase !== "build" || held83.length >= 2) return;
          if(Math.hypot(e.clientX - d.x, e.clientY - d.y) > 12 || performance.now() - d.t > 600) return;
          var h = null; try{ h = window.__blast.tap2.pickExact(e.clientX, e.clientY); }catch(x){} if(!h || h.keep) return;
          held83.push({ x:e.clientX, y:e.clientY, t:performance.now() }); FX.pd83.held++; }, { capture:true, passive:true }); }catch(e){}
      var plan83 = 0;
      (function tk83(){ try{ if(held83.length){
            if(screen !== "game"){ FX.pd83.dropped += held83.length; held83 = []; }
            else if(phase === "plan"){ if(!plan83) plan83 = performance.now();
              var st = window.__blast.intro.state(), dim = document.getElementById("inDim");
              if(st && st.forced && dim && !dim.classList.contains("hidden")){ var k = held83.shift(); FX.pd83.played++;
                try{ dim.dispatchEvent(new MouseEvent("click", { clientX:k.x, clientY:k.y, bubbles:true, cancelable:true })); }catch(x){} }
              else if(performance.now() - plan83 > 2000){ FX.pd83.dropped += held83.length; held83 = []; } } }
          if(phase !== "plan") plan83 = 0; }catch(e){} setTimeout(tk83, held83.length ? 300 : 250); })(); }
    // FIX-1284 (Lead 10/12, lane A 3/3 L3-L6 + Feel L9 measure: "taps during the build animation are dropped"). On a FIRST play the level drops in ("build") and a tap there gets tap2's grey ring only (FIX-1225 keeps retries only:
    //   the opening camera moves, so a screen point can't be replayed). Now a short tap on a member during "build" of a first play is
    //   kept by MEMBER and placed through onTap once planning is >= 0.5 s old and the view settled (~1 s later, as FIX-1282b), only if
    //   the member still stands, has no TNT, TNT is left and its centre picks it; else dropped. Never on a level whose intro still has
    //   a card / forced step to show (intro.busy(): FIX-1283's case). Up to 3, 0.8 s apart. No physics change.
    FX.bt84 = { kept:0, placed:0, dropped:0 };
    //   Lead 10/12 after 6 L7->L10 A/B testers (first-play build taps: ON 2/4 placed, OFF 0/3; unwanted TNT 0): default ON, ?fx1284=0 = before.
    if(Q16.get("fx1284") !== "0"){ var keep84 = [], down84 = null, run84 = false, last84 = -1, first84 = false, plan84 = 0, ph84 = "";
      // FIX-1288 (Feel 10/12, lane C ff2e47b + FIX-1287 testers 3/6: "after Try Again my first ~5 taps did nothing while the scene dropped in"),
      //   OFF by default: ?fx1288=1. FIX-1225 keeps only the LAST build tap of a retry, by screen point, and drops it if the camera is not
      //   settled; with ?fx1288=1 a retry's build taps go through this member path too (up to 3, placed ~1 s into planning, same checks),
      //   and FIX-1225 stands aside. Needs FIX-1284 on (default).
      var sl84 = startLevel; startLevel = function(i){ first84 = !(i === last84 && !manual) || Q16.get("fx1288") === "1"; last84 = i; keep84 = []; return sl84.apply(this, arguments); };
      (function tk84(){ try{ if(phase !== ph84){ ph84 = phase; if(phase === "plan") plan84 = performance.now(); } }catch(e){} requestAnimationFrame(tk84); })();
      var busy84 = function(){ try{ return window.__blast.intro.busy(); }catch(e){ return false; } };
      var play84 = function(){ if(!keep84.length){ run84 = false; return; }
          if(screen !== "game" || manual || (phase !== "plan" && phase !== "build")){ FX.bt84.dropped += keep84.length; keep84 = []; run84 = false; return; }
          if(phase !== "plan" || performance.now() - plan84 < 500){ setTimeout(play84, 150); return; }
          if(busy84()){ FX.bt84.dropped += keep84.length; keep84 = []; run84 = false; return; }
          var st = null; try{ st = window.__blast.frame.state(); }catch(e){} var k = keep84[0]; if(!k.pt) k.pt = performance.now();
          if(st && st.live && !st.settled && performance.now() - k.pt < 4000){ setTimeout(play84, 150); return; }
          var b = blocks[k.i], ok = false, valid = false;
          try{ if(b && !b.dead && !b.keep && !b.anchor && standing(b) && !charges.some(function(c){ return !c.fired && c.host === b; }) && stockLeft() > 0){
              var sc = toScreen(b.P), h = sc && sc.on ? window.__blast.tap2.pickExact(sc.x, sc.y) : null;
              if(h && h.i === k.i && !h.keep){ valid = true; var n0 = stockLeft(); onTap(sc.x, sc.y); ok = stockLeft() < n0; } } }catch(e){}
          if(valid && !ok && performance.now() - k.pt < 3000){ setTimeout(play84, 250); return; }
          keep84.shift(); if(ok) FX.bt84.placed++; else FX.bt84.dropped++;
          if(keep84.length){ keep84[0].pt = 0; setTimeout(play84, ok ? 800 : 0); } else run84 = false; };
      try{ var cv84 = renderer.domElement;
        cv84.addEventListener("pointerdown", function(e){ down84 = (first84 && !manual && screen === "game" && phase === "build" && !busy84() && e.isPrimary !== false) ? { x:e.clientX, y:e.clientY, t:performance.now() } : null; }, { capture:true, passive:true });
        cv84.addEventListener("pointerup", function(e){ var d = down84; down84 = null; if(!d || screen !== "game" || phase !== "build") return;
          if(Math.hypot(e.clientX - d.x, e.clientY - d.y) > 12 || performance.now() - d.t > 600) return;
          var h = null; try{ h = window.__blast.tap2.pickExact(e.clientX, e.clientY); }catch(x){} if(!h || h.keep || h.i < 0) return;
          if(keep84.some(function(k){ return k.i === h.i; }) || keep84.length >= 3) return;
          keep84.push({ i:h.i, t:performance.now() }); FX.bt84.kept++; if(!run84){ run84 = true; setTimeout(play84, 200); } }, { capture:true, passive:true }); }catch(e){} }
    // FIX-1285 (Lead 10/12, lane C full run ff2e47b: "tapping the ball chip again re-arms instead of cancelling"), OFF by default:
    //   ?fx1285=1. Measured (L9, t107s): the cancel works (chip tap while aimed -> crosshair and tip gone, the swing given back; 2/2),
    //   a 3rd tap arms again (the chip is a toggle). What is missing is the answer: the game's own "Ball put away · N left this level"
    //   toast is muted in a level (uiclean lets only the 3 tap nudges through), so on a slow frame the player sees no change and taps
    //   again = re-arm. Now that existing line is drawn on #toast when the ball goes from aimed to put away. Existing text, no new UI.
    FX.pa85 = 0;
    if(Q16.get("fx1285") === "1"){ var aim85 = false, t85 = 0;
      (function tk85(){ try{ var a = !!(typeof ballAim !== "undefined" && ballAim); if(aim85 && !a && screen === "game" && phase === "plan" && !ballLive){
            var t = document.getElementById("toast"); if(t){ t.textContent = ballLeft ? "Ball put away \u00b7 " + ballLeft + " left this level" : "Ball put away"; t.classList.add("on"); FX.pa85++;
              clearTimeout(t85); t85 = setTimeout(function(){ t.classList.remove("on"); }, 1700); } }
          aim85 = a; }catch(e){} requestAnimationFrame(tk85); })(); }
    // FIX-1289 (Lead 10/12, Level D L9 testers 2/3: "first swing missed the tank, hit the stilt house / hidden shed"), OFF by default:
    //   ?fx1289=1. The Ball's default spot (ballSuggest) only looks at the lowest floors (BALL.fl + 2) so on L9 the crosshair sits mid-tower.
    //   On a level that names its ball target (L.ballTop = part id; L9 "Water Tower" = the hero A by default under this flag) the spot is
    //   moved to the HIGHEST standing member of that part, on its face toward the swing, only if the game's own ballCheck says a swing
    //   there is "ok"; else the old spot stays. Same crosshair, same tip, same swing; only where it starts.
    FX.bt89 = { on:0, moved:0, kept:0 };
    if(Q16.get("fx1289") === "1" && typeof ballSuggest === "function"){ FX.bt89.on = 1; var bs89 = ballSuggest;
      ballSuggest = function(){ var r = bs89.apply(this, arguments);
        try{ var part = L && (L.ballTop || (L.name === "Water Tower" ? "A" : null)); if(!part) return r;
          var d = new THREE.Vector3(Math.sin(ballYaw), 0, Math.cos(ballYaw)), ax = Math.abs(d.x) > Math.abs(d.z) ? 0 : 2, sg = Math.sign(ax ? d.z : d.x) || 1;
          var top = null; blocks.forEach(function(b){ if(b.bid !== part || b.dead || !b.rb || b.keep || b.anchor || b.prop || b.bonus || b2Steel(b)) return; if(!top || b.P.y > top.P.y) top = b; });
          if(!top) return r; var pt = top.P.clone(); if(ax) pt.z += sg*top.half[2]; else pt.x += sg*top.half[0]; pt.y -= 0.3*top.half[1];
          if(ballCheck(top, pt) === "ok"){ ballSug = pt; ballSugN = d.clone(); FX.bt89.moved++; var tip = document.getElementById("bAimTip"); if(tip){ tip.textContent = "Tap to swing"; tip.classList.remove("hidden"); } return ballSug; }
          FX.bt89.kept++; }catch(e){} return r; }; }
    // FIX-1290 (Khai 14/12: "giới hạn lại góc zoom xa, đôi khi xa quá, người chơi nhìn toà nhà rất kì"): a pinch-out / wheel could take the
    //   camera to zMax = 1.35-1.83 x the fit distance, 1.39-1.49 x the opening view on L1-10 (measured), where the buildings turn small and
    //   fogged. Now the PLAYER's zoom-out (setZoom: pinch / wheel) stops at 1.12 x the view the level opened on (its zoom when planning
    //   first starts). The game's own camera moves (opening, refits, the ball) are untouched; zooming in is unchanged. ?fx1290=0 = before;
    //   ?zoomcap=k sets the factor (1.0-1.6) for tuning.
    FX.zc90 = { on:0, cap:null, open:null, hits:0 };
    if(Q16.get("fx1290") !== "0" && typeof setZoom === "function"){ FX.zc90.on = 1;
      var kc90 = +Q16.get("zoomcap"); kc90 = (kc90 >= 1 && kc90 <= 1.6) ? kc90 : 1.12; var open90 = null, ph90 = "";
      var sl90 = startLevel; startLevel = function(){ open90 = null; FX.zc90.open = FX.zc90.cap = null; return sl90.apply(this, arguments); };
      (function tk90(){ try{ if(phase !== ph90){ ph90 = phase; if(phase === "plan" && open90 == null && screen === "game"){ setTimeout(function(){ try{ if(open90 == null){ open90 = Math.max(zoomT, zoomK); FX.zc90.open = +open90.toFixed(3); FX.zc90.cap = +(open90*kc90).toFixed(3); } }catch(x){} }, 1200); } } }catch(e){} requestAnimationFrame(tk90); })();
      var sz90 = setZoom; setZoom = function(z){ try{ if(open90 != null && screen === "game"){ var cap = open90*kc90; if(z > cap){ z = Math.max(cap, Math.min(z, zoomT)); FX.zc90.hits++; } } }catch(e){} return sz90.call(this, z); }; }
    // FIX-1269 (Lead 10/12, lane A L9: "the '1 swing' label is wrong after both swings"): FIX-1251 writes "N swing(s)" only while
    //   ballLeft > 0, so during the LAST swing (ballLeft 0, ball in flight) the tip kept "1 swing". Now a "N swing(s)" first line follows
    //   ballLeft down to "0 swings". Plain bug, default on; ?fx1269=0 = before.
    if(Q16.get("fx1269") !== "0"){ (function tk69(){ try{ if(screen === "game" && ballAim && ballLeft === 0){
          var tip = document.getElementById("bAimTip"); if(tip && tip.firstChild && tip.firstChild.nodeType === 3 && /^\d+ swings?$/.test(tip.firstChild.textContent) && tip.firstChild.textContent !== "0 swings") tip.firstChild.textContent = "0 swings"; } }catch(e){} requestAnimationFrame(tk69); })(); }
    // FIX-1268 (Lead 10/12, lane A L9: "after a swing the camera moves, and the 2nd swing needs the chip again"), OFF by default:
    //   ?fx1268=1 (overrides the decided polish R20 T4 "the ball is put away after each swing"). Between the 2 swings of ONE booster the
    //   aim and the view are kept: right after a swing that leaves ballLeft > 0 (no win / fail, no chip tapped during the swing), the
    //   put-away is skipped, so the 2nd swing is one tap on the crosshair with no zoom-out / zoom-in. Look / input only.
    FX.keep68 = 0;
    if(Q16.get("fx1268") === "1" && typeof ballResolve === "function"){ var br68 = ballResolve; ballResolve = function(){
        var skip = false; try{ var aw = typeof ballAwayQ !== "undefined" && ballAwayQ, v = (phase === "plan" && !manual) ? verdict() : null;
          skip = !manual && screen === "game" && phase === "plan" && !aw && !(v && (v.ok || v.code === "collateral" || v.code === "street")); }catch(e){ skip = false; }
        if(!skip) return br68.apply(this, arguments);
        var off68 = ballAimOff; ballAimOff = function(){ if(phase === "plan" && ballLeft > 0){ FX.keep68++; return; } return off68.apply(this, arguments); };
        try{ return br68.apply(this, arguments); } finally { ballAimOff = off68; } }; }
    // FIX-1271 (Lead 10/12, L6 lane C 3 testers: "taps at the foot of the stilt houses land on the pier deck"), OFF by default:
    //   ?fx1271=1 (TAPEXACT = the member under the finger; Khai row 37). At the 45-degree view a flat deck member (a slab: its height
    //   well under its width) lies in front of the foot of the posts that stand on it, so a tap aimed at a post foot hits the deck. With
    //   the flag, a tap whose exact hit is such a slab looks up to 20 px above the finger: if a standing, non-protected, non-flat member
    //   is hit there, the tap is placed on it (where the finger aimed); otherwise the deck as before. FX.deck71 counts the remaps.
    FX.deck71 = 0; FX.flat71 = function(b){ return !!b && b.half[1] < 0.45*Math.min(b.half[0], b.half[2]); };
    if(Q16.get("fx1271") === "1"){ var ot71 = onTap; onTap = function(x, y){
        try{ if(screen === "game" && phase === "plan" && !manual && !(typeof ballAim !== "undefined" && ballAim)){ var T = window.__blast.tap2, h = T && T.pickExact(x, y), b = h && blocks[h.i];
            if(b && !b.keep && FX.flat71(b)){ for(var d = 4; d <= 20; d += 4){ var h2 = T.pickExact(x, y - d), b2 = h2 && blocks[h2.i];
                if(b2 && b2 !== b && !b2.keep && !b2.dead && !FX.flat71(b2)){ FX.deck71++; return ot71.call(this, x, y - d); } } } } }catch(e){}
        return ot71.apply(this, arguments); }; }
    // FIX-1275 (Lead 10/12, lane A L7 3/3: "1 TNT on a leg, the tower stands, nothing seems to happen"), OFF by default: ?fx1275=1.
    //   Measured: the leg IS destroyed, but on the 45-degree view it is a 4-8 px strip; one small scorch, no dust / wobble on the tower.
    //   When a charge kills its host and the top of the structure above it (same part, within 8 m) is still up (dropped < 1.5 m) 0.9-3 game-s later: a dust
    //   puff at the leg's foot (the PX "smoke" particles dust() uses, but Math.random: the seeded rnd() stays untouched), the Feel Q4
    //   scorch decal at x1.8 there, and once per blast a small camera kick. Render-only: no body, bond, step or seeded random is touched.
    FX.leg75 = { puffs:0, kicks:0, fired:0 };
    // Lead 10/12 after lane A: default ON (dust + scorch); the kick only with ?fx1275k=1 (nobody saw it). ?fx1275=0 = before.
    if(Q16.get("fx1275") !== "0" && typeof fireCharge === "function"){ var pend75 = [], kick75 = -1;
      var fc75 = fireCharge; fireCharge = function(c){ try{ if(c && c.host && !c.fired && c.def && c.def.kind !== "wreck" && !manual){ var h = c.host, up = [];
            var top = null; blocks.forEach(function(o){ if(o === h || o.dead || o.anchor || o.keep || o.prop || o.bid == null || o.bid !== h.bid) return; if(Math.hypot(o.P.x - h.P.x, o.P.z - h.P.z) > 8) return; if(!top || o.P.y > top.P.y) top = o; });   // the top of the structure the leg carries (same part, within 8 m)
            if(top && top.P.y > h.P.y + 1) up.push({ b:top, y:top.P.y, x:top.P.x, z:top.P.z });
            FX.leg75.fired++; if(up.length) pend75.push({ h:h, up:up, t:gameT, x:h.P.x, y:Math.max(0.3, h.P.y - h.half[1]), z:h.P.z, w:wave }); } }catch(e){}
        return fc75.apply(this, arguments); };
      // r2 (?fx1275lean=1, OFF; Lead 10/12 r2b): the surviving structure SHUDDERS then LEANS on screen: its members (same part, within
      //   8 m) and their dress are drawn rotated about their base toward the lost leg: a shudder sized to ~9 px at the top (max 6 deg)
      //   decaying over 0.4 s, then a 4 deg lean easing in to 0.5 s and back over 1 s (game time, so slow-mo slows it too). Only the
      //   instance matrices written for the frame are changed: bodies, steps and the seeded random are never touched.
      var LEAN75 = Q16.get("fx1275lean") === "1", leans75 = [], _lm = new THREE.Matrix4(), _lr = new THREE.Matrix4(), _lt = new THREE.Matrix4(), _lq = new THREE.Quaternion(), _lp = new THREE.Vector3(), _lq2 = new THREE.Quaternion(), _la = new THREE.Vector3();
      var tilt75 = function(ln, ang){ _lr.makeRotationAxis(ln.ax, ang); _lt.makeTranslation(ln.px, 0, ln.pz); _lt.multiply(_lr); _lm.makeTranslation(-ln.px, 0, -ln.pz); _lt.multiply(_lm); return _lt; };   // T(p) R T(-p)
      var topPx75 = function(ln, ang){ if(!ln.hi || typeof camera === "undefined") return 0; tilt75(ln, ang); _lp.copy(ln.hi.P).project(camera); _la.copy(ln.hi.P).applyMatrix4(_lt).project(camera);
          return Math.hypot((_la.x - _lp.x)*innerWidth/2, (_la.y - _lp.y)*innerHeight/2); };
      var lean75 = function(e){ var top = e.up[0] && e.up[0].b; if(!top) return; var mem = blocks.filter(function(o){ return !o.dead && !o.anchor && o.bid === e.h.bid && Math.hypot(o.P.x - top.P.x, o.P.z - top.P.z) < 8; }); if(!mem.length) return;
          var cx = 0, cz = 0; mem.forEach(function(o){ cx += o.P.x; cz += o.P.z; }); cx /= mem.length; cz /= mem.length; var dx = e.x - cx, dz = e.z - cz, L = Math.hypot(dx, dz) || 1;
          var ln = { mem:mem, t0:gameT, px:cx, pz:cz, ax:new THREE.Vector3(dz/L, 0, -dx/L), hi:mem.reduce(function(a, o){ return (!a || o.P.y > a.P.y) ? o : a; }, null) };
          var d1 = topPx75(ln, Math.PI/180); ln.sh = Math.min(6, d1 > 0 ? 9/d1 : 4)*Math.PI/180;   // shudder amplitude: ~9 px at the top
          leans75.push(ln); FX.leg75.leans = (FX.leg75.leans || 0) + 1; FX.leg75.leanT0 = gameT; FX.leg75.shDeg = +(ln.sh*180/Math.PI).toFixed(2); };
      var ang75 = function(t, ln){ var sh = t < 0.4 ? ln.sh*Math.sin(2*Math.PI*11*t)*(1 - t/0.4) : 0, L4 = 4*Math.PI/180,
          k = t < 0.1 ? 0 : t < 0.5 ? (t - 0.1)/0.4 : Math.max(0, 1 - (t - 0.5)/1.0); return sh + L4*k*k*(3 - 2*k); };
      if(LEAN75) FX.leg75.gT = function(){ return gameT; };   // checks read the game clock
      if(LEAN75 && typeof renderer !== "undefined"){ var rr75 = renderer.render.bind(renderer); renderer.render = function(){
          try{ for(var i = leans75.length - 1; i >= 0; i--){ var ln = leans75[i], t = gameT - ln.t0, ang = ang75(t, ln);
              if(t > 1.55 || t < 0){ ln.mem.forEach(function(o){ if(!o.dead && o.im) writeMatrix(o, 0); if(o.kd && !o.dead && typeof l6KdWrite === "function") l6KdWrite(o, o.P, o.Q); }); leans75.splice(i, 1); continue; }
              FX.leg75.leanPx = Math.max(FX.leg75.leanPx || 0, +topPx75(ln, ang).toFixed(1)); tilt75(ln, ang);
              ln.mem.forEach(function(o){ if(o.dead || !o.im) return; writeMatrix(o, 0);
                o.im.getMatrixAt(o.ii, _lm); _lm.premultiply(_lt); o.im.setMatrixAt(o.ii, _lm); o.im.instanceMatrix.needsUpdate = true;
                if(o.kd && typeof l6KdWrite === "function"){ _lp.copy(o.P).applyMatrix4(_lt); _lq.setFromAxisAngle(ln.ax, ang); _lq2.copy(o.Q).premultiply(_lq); l6KdWrite(o, _lp, _lq2); } }); } }catch(e){}
          return rr75.apply(this, arguments); }; }
      var puff75 = function(x, y, z, size){ for(var i=0;i<10;i++){ var q = PX.add(); if(!q) break; q.x = x + (Math.random() - 0.5)*size*0.6; q.y = Math.max(0.3, y + Math.random()*size*0.3); q.z = z + (Math.random() - 0.5)*size*0.6;
          q.vy = (0.4 + Math.random()*0.8)*0.6; q.drag = 1.2; q.life = 0.6 + Math.random()*0.25; q.s0 = size*0.3; q.s1 = size*(0.45 + 0.3*Math.random()); q.ease = 1; q.a0 = 0.8; q.fout = 0.4; q.rot = Math.random()*6.28; q.spin = (Math.random() - 0.5)*1.2;
          PX.frame(q, "smoke"); PX.tint(q, 0xFFF4DC, typeof dustTint !== "undefined" ? dustTint : 0xD8C8A8); } };
      (function tk75(){ try{ if(screen !== "game"){ pend75.length = 0; } else for(var i = pend75.length - 1; i >= 0; i--){ var e = pend75[i]; if(gameT - e.t < 0.9) continue; if(!e.h.dead && gameT - e.t < 3) continue; pend75.splice(i, 1); FX.leg75.seen = (FX.leg75.seen || 0) + 1;
            if(!e.h.dead){ FX.leg75.alive = (FX.leg75.alive || 0) + 1; continue; } var still = e.up.filter(function(u){ return !u.b.dead && u.y - u.b.P.y < 1.5 && Math.hypot(u.b.P.x - u.x, u.b.P.z - u.z) < 1.5; }).length;   // still up: dropped < 1.5 m (a leg loss lets it sag a little)
            if(still < Math.ceil(e.up.length/2)){ FX.leg75.fell = (FX.leg75.fell || 0) + 1; continue; }   // the structure came down: the collapse already shows it
            FX.leg75.puffs++; puff75(e.x, e.y, e.z, 2.2); if(window.__scAdd) window.__scAdd({ x:e.x, y:0, z:e.z }, 1.8*Math.max(1.2, 2*Math.max(e.h.half[0], e.h.half[2])));
            if(kick75 !== e.w && Q16.get("fx1275k") === "1"){ kick75 = e.w; FX.leg75.kicks++; try{ feel.kick(5); }catch(x){} }
            if(LEAN75) lean75(e); } }catch(err){} requestAnimationFrame(tk75); })(); }
    // FIX-1276 (Lead 10/12, lane B L9/L10 P1: "after a ball swing the first BLAST did not fire the placed TNT"): BLAST is disabled while
    //   a swung ball (or a Sky Strike) is live (~2 s), and a disabled button gets no click, so a press then did nothing; a press right
    //   after could also meet the still-armed ball. Now a press on BLAST while a booster is live is kept, and fires as soon as the booster
    //   has resolved (planning, TNT placed, the ball put away first). One press = one blast. ?fx1276=0 = before.
    FX.blastQ = 0;
    if(Q16.get("fx1276") !== "0"){ var pend76 = false;
      try{ window.addEventListener("pointerdown", function(e){ try{ var b = document.getElementById("blast"); if(!b || !e.target || !(e.target === b || b.contains(e.target))) return;
          if(screen === "game" && phase === "plan" && !manual && placedCount() > 0 && ballBusyNow()){ pend76 = true; } }catch(x){} }, true); }catch(e){}
      (function tk76(){ try{ if(pend76){ if(screen !== "game" || phase !== "plan" || !placedCount()) pend76 = false;
            else if(!ballBusyNow()){ pend76 = false; FX.blastQ++; if(typeof ballAim !== "undefined" && ballAim) ballAimOff(); audioInit(); startCountdown(); } } }catch(e){}
        requestAnimationFrame(tk76); })(); }
    // FIX-1278 (Lead 10/12, lane B L7->L8 testers: "+1 TNT · 150 · NEED MORE" and "HOLD TO SEE" are not understood): copy swaps only,
    //   using the game's own longer strings: the rescue that cannot be paid says "not enough coins" (its aria text already did), the
    //   lose-card pill says "Hold to see the site" (its aria text). ?fx1278=1 = on (OFF: the copy belongs to Art/Monetization).
    //   Lead 10/12 split: the pill swap is default ON (?fx1278=0 = before); the rescue line is the Owner's call (Polish Q5/UX-40): ?fx1278c=1 only.
    if(Q16.get("fx1278") !== "0"){ var sw78 = function(){ try{
        var sm = document.querySelector("#rRescue small"); if(sm && Q16.get("fx1278c") === "1" && / · need more$/.test(sm.textContent)) sm.textContent = sm.textContent.replace(/need more$/, "not enough coins");
        var pl = document.querySelector("#ux8Peek span"); if(pl && pl.textContent === "Hold to see") pl.textContent = "Hold to see the site"; }catch(e){} };
      try{ var res78 = document.getElementById("result"), pl78 = null, mo78 = new MutationObserver(function(){ var p = document.getElementById("ux8Peek");
          if(p && p !== pl78){ pl78 = p; mo78.observe(p, { childList:true, subtree:true, characterData:true }); } sw78(); });   // the pill lives in body
        if(res78) mo78.observe(res78, { childList:true, subtree:true, characterData:true }); mo78.observe(document.body, { childList:true }); }catch(e){} }
    // FIX-1277 (Lead 10/12, lane A L9: "the default ball crosshair sits on the tower top, a low swing at the legs is the strong one"),
    //   OFF by default: ?fx1277=<floor> (0 / 1). ballSuggest prefers members on floor BALL.fl (2, fix2 tuning); the flag sets that floor
    //   for the suggestion only (the same ballCheck / ballThrow rules decide what can be swung at). Physics of the swing unchanged.
    FX.fl77 = null;
    if(Q16.get("fx1277") != null && typeof BALL !== "undefined" && isFinite(+Q16.get("fx1277"))){ FX.fl77 = Math.max(0, Math.min(4, +Q16.get("fx1277"))); BALL.fl = FX.fl77; }
    // PROBE-1235 (Lead 09/12, debug only: ?debug=1; changes nothing in the game): the win card -> Home hand-off, for tomorrow's tester runs.
    //   Per win: ms from the win result to Home, whether the player touched the screen in between (an early skip), and how Home came
    //   (auto = uiclean's timer, tap = within 400 ms of a touch). window.__blast.fx1216.winLog (last 30) + console "[win->home]".
    if(Q16.get("debug") === "1"){ FX.winLog = []; var w35 = null;
      var sr35 = showResult; showResult = function(){ var r = lastResult, o = sr35.apply(this, arguments); try{ if(r && r.ok && !manual) w35 = { lv:levelIdx + 1, t0:performance.now(), touches:0, lastTouch:0 }; }catch(e){} return o; };
      document.addEventListener("pointerdown", function(){ if(w35){ w35.touches++; w35.lastTouch = performance.now(); } }, { capture:true, passive:true });
      var gh35 = goHome; goHome = function(){ try{ if(w35){ var now = performance.now(), e = { lv:w35.lv, ms:Math.round(now - w35.t0), touches:w35.touches, how:w35.lastTouch && now - w35.lastTouch < 400 ? "tap" : "auto" };
            FX.winLog.push(e); if(FX.winLog.length > 30) FX.winLog.shift(); try{ console.log("[win->home]", JSON.stringify(e)); }catch(x){} w35 = null; } }catch(e){} return gh35.apply(this, arguments); };
      var sl35 = startLevel; startLevel = function(){ w35 = null; return sl35.apply(this, arguments); }; }
    if(FX.bar){ var sr21 = showResult; showResult = function(){ var o = sr21.apply(this, arguments); try{ fill21(); }catch(e){} return o; }; }
  })();
  // ---- end main/fx1216.js
