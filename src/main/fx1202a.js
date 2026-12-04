  // ---- main/fx1202a.js (FIX-1202a, tester round 02/12, feedback/2026-12-02 GD-141 / UX-144 / UX-152 / UX-147 (camera part), group A:
  // camera and tap timing only; D-blast-NONEW: no new button, text or rule; no member, level, physics or score change)
  // Rule: the view is still whenever a tap can place TNT.
  // UX-144 opening: the front -> 45-degree turn ran AFTER the 1 s zoom-in and the engine's yaw lagged it by ~1 s more (damped), so
  //   planning (taps place TNT) opened while the view was still turning (L11: yaw 0.004 -> 0.795, a member point 86 px). Now the turn runs
  //   WITH the zoom-in from the level start (frame.js API.fx2.open "par"), the yaw and the view offset sit on the scripted pose while it
  //   runs (API.fx2.lock: no lag), and the drop-in's last frame is held (phase "build", taps place nothing, a touch still speeds the
  //   opening up as F11) until the opening is over and the view is still; then planning opens. Cap: HOLD_MAX ms after the drop-in.
  // UX-144 reframe: after a blast (or the "+1 TNT" rescue) planning resumed while the camera eased back for > 3 s (yaw drift, focus height,
  //   distance, the R22 refit, the collapse framing: all damped on game time). From the first plan frame the camera runs WARP x game
  //   time until the view is still (about 0.4-0.6 s; the feel's 0.6 s yaw return runs on the wall clock and ends inside it), and taps
  //   are not used until then (frame.eatTap, as F11's eaten tap). Cap: WARP_MAX ms.
  // UX-152 Reduce Motion (REDUCED = OS prefers-reduced-motion or the in-game setting): the opening starts in its final pose (no zoom, no
  //   turn: before, frame.js set the 45-degree yaw and then ran the turn again from the front) and the reframe is a cut (the camera is
  //   run to rest inside one frame).
  // UX-147 (camera part): Try Again / Restart of the same level opens in the final planning view (no zoom-in, no turn).
  // GD-141: the idle sway is held at the level's first planning phase: the phase today's first plan had (the drop-in's end, swPhase), held
  //   from the level start (so the first plan opens on today's angle on every device and run) and put back whenever planning resumes,
  //   so every wave plans on the same camera angle (FIX-1201a held it only inside one plan phase: each wave froze a different angle, up to
  //   0.10 rad).
  // FIX-1203a (03/12, owner: "the view jolts once right at the level start"): a touch during the "par" opening sped the locked turn up
  //   5x (F11) and whipped the view; now the touch ends the zoom-in only and the turn keeps its pace (open() below). ?fx1203a=0 = off.
  // ?fx1202a=0 = today's behaviour exactly (frame.js API.fx2 stays null, nothing below is installed). Test API: window.__blast.fx1202a.
  (function(){
    var QG = new URLSearchParams(location.search), OFFG = QG.get("fx1202a") === "0", OFF3 = QG.get("fx1203a") === "0", FA = window.__blast.frame;
    var FX = window.__blast.fx1202a = { on:!OFFG && !!(FA && FA.fx2S), opens:[], waves:[], eaten:0, holdN:0, warps:0, cuts:0, restores:0, sw:null, mv:0, stillN:0, log:[] };
    if(!FX.on) return;
    FX.fx1203a = !OFF3;   // FIX-1203a below (open "par": a touch keeps the turn's pace); ?fx1203a=0 = FIX-1202a as merged
    var HOLD_MAX = 2500, WARP = 8, WARP_MAX = 1500, FF_N = 80, STILL_PX = 0.3, STILL_RATE = 3, STILL_YAW = 0.002;
    var lg2 = function(s){ FX.log.push(Math.round(performance.now()) + " " + s); if(FX.log.length > 40) FX.log.shift(); };
    var live = function(){ return screen === "game" && !manual && !!L && blocks.length > 0; };
    var fr = function(){ try{ return FA.fx2S(); }catch(e){ return { S:null, W:0 }; } };
    // the opening still runs (zoom-in or turn)
    var openMoving = function(S){ return !!(S && S.live && !S.refit && (S.t < S.dur || (S.turn && !S.turnDone))); };
    var cur = null;   // this level's opening record
    // ---- frame.js hooks
    FA.fx2 = {
      // FIX-1203a ("par" only): S.ffK = 1 up front, so frame.js F11's touch no longer plays the rest of the turn in 0.2 s (it sets
      //   ffK only when it is unset). F11 cut a turn that started AFTER the zoom-in short; in "par" the turn runs from the level start
      //   and the yaw is locked to it (no damping lag left to soften a 5x speed-up), so one touch in the first ~1 s whipped the view
      //   (L11: 2.3 -> 10 px a frame, 1.9 -> 6.7 px in one frame). A touch still ends the zoom-in (F11) and the turn keeps its pace.
      //   Only while the drop-in is held (phase "build": no tap places anything); once planning is open the preset is cleared, so a
      //   touch there does exactly what it did before (F11: eaten, rest of the turn in 0.2 s; reached only if the hold hit HOLD_MAX).
      open:function(S){ var m = REDUCED ? "cut" : FX.retryNow ? "cut" : S.turn ? "par" : null; if(m === "cut") FX.cuts++; if(m === "par" && !OFF3){ S.ffK = 1; S.ff3 = true; } if(cur) cur.mode = m || "zoom"; lg2("open:" + (m || "zoom") + (FX.retryNow ? ":retry" : "") + (REDUCED ? ":rm" : "")); return m; },
      // 2 (offset + yaw) through the opening (+ 2 frames), and through a Reduce Motion reframe (a cut: a HUD change re-centres at once)
      lock:function(S){ if(S && S.ff3 && phase !== "build"){ S.ff3 = false; if(S.ffK === 1) S.ffK = 0; }   // FIX-1203a: planning open = F11 as before
        var on = !!(S && S.live && !S.refit && live() && (phase === "build" || openMoving(S)));
        if(on){ FX.lockTail = 2; return 2; } if(FX.lockTail > 0){ FX.lockTail--; return 2; } return FX.w && FX.w.rm && phase === "plan" ? 2 : 0; } };
    // ---- the stillness meter: fixed world points (the lot's box at level start) projected each frame after the whole camera chain
    var _p = new THREE.Vector3(), PTS = null, prevS = null, prevT = 0;
    var lotPts = function(){ var x0 = 1e9, x1 = -1e9, y1 = 0, z0 = 1e9, z1 = -1e9;
      blocks.forEach(function(b){ if(b.anchor || b.prop || b.bonus || !b.spawn || !b.half) return; var p = b.spawn; x0 = Math.min(x0, p.x - b.half[0]); x1 = Math.max(x1, p.x + b.half[0]); z0 = Math.min(z0, p.z - b.half[2]); z1 = Math.max(z1, p.z + b.half[2]); y1 = Math.max(y1, p.y + b.half[1]); });
      if(x1 < x0) return null; var P = []; [x0, x1].forEach(function(x){ [0, y1].forEach(function(y){ [z0, z1].forEach(function(z){ P.push([x, y, z]); }); }); }); P.push([(x0 + x1)/2, y1/2, (z0 + z1)/2]); return P; };
    var expYaw = function(){ var o = fr(), S = o.S, idle = 0; try{ idle = ballAim ? 0 : 0.06*Math.sin(swayT*0.35); }catch(e){}
      return baseYaw + (S && o.W > 0 ? S.yawD*o.W : 0) + idle; };
    var meter = function(){ if(!PTS || !live()){ prevS = null; FX.stillN = 0; return; }
      camera.updateMatrixWorld(); var now = performance.now(), sc = [];
      for(var i=0;i<PTS.length;i++){ _p.set(PTS[i][0], PTS[i][1], PTS[i][2]).project(camera); sc.push((_p.x + 1)/2*VW, (1 - _p.y)/2*VH); }
      var mv = prevS ? 0 : 1e9; if(prevS) for(var j=0;j<sc.length;j++) mv = Math.max(mv, Math.abs(sc[j] - prevS[j]));
      var dt = Math.max(1e-3, (now - prevT)/1000), dy = Math.abs(yaw - expYaw());
      FX.mv = +Math.min(mv, 9999).toFixed(3); FX.dYaw = +dy.toFixed(5);
      FX.stillN = mv < STILL_PX && mv/dt < STILL_RATE && dy < STILL_YAW ? FX.stillN + 1 : 0; prevS = sc; prevT = now; };
    var still = function(){ return !PTS || FX.stillN >= 2; };
    // the sway phase the first plan had until now (swayT restarts at 0 at the level start and ran through the drop-in, which ends at
    // buildT = min(last block delay + 0.26, buildDur + 0.3) on a prebuilt level): held from the start on, the first plan keeps today's
    // angle (the wave-1 taps the testers measured hit the same points), now the same on every device, run and wave
    var swPhase = function(){ var md = 0; try{ for(var i=0;i<blocks.length;i++) md = Math.max(md, blocks[i].delay || 0); return Math.min(md + 0.26, buildDur + 0.3); }catch(e){ return 0; } };
    // ---- level start: retry? (same level, from the game / its result card); points; sway phase back to 0
    var sl2 = startLevel;
    startLevel = function(i){
      var li = Math.max(0, i|0), rt = false; try{ rt = !manual && li === levelIdx && blocks.length > 0 && (screen === "game" || screen === "result") && FX.played === li; }catch(e){}
      FX.retryNow = rt; var t0 = performance.now(); cur = { lv:li + 1, retry:rt, rm:!!REDUCED, mode:null, t0:t0, plan:null, hold:0, still:null };
      try{ return sl2.apply(this, arguments); }
      finally { FX.retryNow = false; FX.sw = swPhase(); FX.h1 = null; FX.wave = null; FX.w = null; FX.holdT0 = null; FX.lockTail = 0; FX.stillN = 0; prevS = null;
        try{ PTS = manual ? null : lotPts(); }catch(e){ PTS = null; }
        if(!manual){ FX.played = levelIdx; FX.opens.push(cur); if(FX.opens.length > 12) FX.opens.shift(); } } };
    // ---- the drop-in's last frame is held while the opening still moves (phase stays "build": nothing is placed)
    var wouldEnd = function(rdt){ if(presettleLeft > 0) return false; var t = buildT + rdt; if(t > buildDur + 0.3) return true;
      for(var i=0;i<blocks.length;i++) if(t - blocks[i].delay < 0.26) return false; return true; };
    var sb2 = stepBuild;
    stepBuild = function(rdt){
      if(live() && phase === "build"){ var o = fr();
        if((openMoving(o.S) || (o.S && o.S.live && !still())) && wouldEnd(rdt)){
          var now = performance.now(); if(FX.holdT0 == null){ FX.holdT0 = now; FX.holdN++; for(var j=0;j<blocks.length;j++) writeMatrix(blocks[j], 0); lg2("hold"); }
          if(now - FX.holdT0 < HOLD_MAX){ if(cur) cur.hold = Math.round(now - FX.holdT0); return; }
          lg2("hold:cap"); } }
      return sb2.apply(this, arguments); };
    // ---- taps: not used while the opening moves or the post-blast reframe runs
    var gate = function(){ if(!live() || phase !== "plan") return false; return !!FX.w || openMoving(fr().S); };
    var et2 = FA.eatTap;
    FA.eatTap = function(){ var a = et2 ? et2.apply(this, arguments) : false; if(a) return true; if(gate()){ FX.eaten++; lg2("eat"); return true; } return false; };
    // ---- the camera: sway phase, warp after a blast, cut with Reduce Motion
    var ph2 = null, F1 = window.__blast.fx1201a;
    var uc2 = updateCamera;
    updateCamera = function(rdt){
      var g = live(), ph = phase, enter = g && ph === "plan" && ph2 !== "plan", from = ph2; ph2 = ph;
      if(!g || ph === "title") return uc2.apply(this, arguments);
      // GD-141: the sway phase is the level's planning phase from the start (drop-in) on, and put back on every later plan
      //   (FIX-1201a on: it holds the plan's phase from what it finds on the plan's first frame; off: held here during the warp only)
      var f1 = !!(F1 && F1.on);
      if(ph === "build") swayT = (FX.sw || 0) - (rdt || 0);
      else if(ph === "plan" && FX.h1 != null && f1 && F1.hold == null){ swayT = FX.h1; if(enter){ FX.restores++; lg2("sway:" + FX.h1); } }
      else if(ph === "plan" && FX.h1 != null && !f1 && enter){ FX.restores++; lg2("sway:" + FX.h1); }
      if(enter && (from === "boom" || from === "settle" || from === "done")){
        FX.w = { t0:performance.now(), from:from, rm:!!REDUCED, n:0 }; FX.warps++; FX.wave = { wave:wave, from:from, t0:FX.w.t0, still:null, eaten0:FX.eaten, sway:FX.h1 };
        FX.waves.push(FX.wave); if(FX.waves.length > 12) FX.waves.shift(); lg2("warp:" + from); }
      var W2 = FX.w, r;
      if(W2 && ph === "plan" && W2.rm && !W2.n){   // UX-152: the reframe is a cut: run the camera to rest inside this frame
        var lp = new THREE.Vector3(), lq = new THREE.Quaternion(), k, q0 = 0;
        for(k=0;k<FF_N;k++){ var dk = k ? 0.1 : (rdt || 0); if(!f1 && FX.h1 != null) swayT = FX.h1 - dk; r = uc2.call(this, dk);
          if(k && camera.position.distanceToSquared(lp) < 1e-8 && Math.abs(camera.quaternion.dot(lq)) > 1 - 1e-10){ if(++q0 >= 2) break; } else q0 = 0;
          lp.copy(camera.position); lq.copy(camera.quaternion); }
        W2.ff = k; }
      else if(W2 && ph === "plan" && !W2.rm){ var wk = FX.warpK ? FX.warpK(W2, rdt || 0) : WARP; if(!f1 && FX.h1 != null) swayT = FX.h1 - (rdt || 0)*wk; r = uc2.call(this, (rdt || 0)*wk); }   // FIX-1204: FX.warpK (main/fx1204.js) = the warp's speed this frame; unset = WARP as before
      else r = uc2.apply(this, arguments);
      if(W2) W2.n++;
      // the first plan of the level: its sway phase is the level's (GD-141)
      if(ph === "plan" && FX.h1 == null){ FX.h1 = F1 && F1.on && F1.hold != null ? F1.hold : swayT; FX.sw = FX.h1; if(cur && cur.plan == null) cur.plan = Math.round(performance.now() - cur.t0); }
      meter();
      if(cur && cur.still == null && ph === "plan" && still()) cur.still = Math.round(performance.now() - cur.t0);
      if(W2){ var el = performance.now() - W2.t0;
        var wmx = FX.warpMax || WARP_MAX;   // FIX-1204: FX.warpMax / FX.warpReady (main/fx1204.js); unset = as before
        if(ph !== "plan" || (FX.stillN >= 3 && W2.n >= 3 && (!FX.warpReady || FX.warpReady(W2))) || el > wmx){ if(FX.wave){ FX.wave.still = Math.round(el); FX.wave.cap = el > wmx; FX.wave.eaten = FX.eaten - FX.wave.eaten0; FX.wave.ff = W2.ff; } FX.w = null; lg2("warp:end:" + Math.round(el) + (el > wmx ? ":cap" : "")); } }
      return r; };
    // test API
    FX.state = function(){ var o = fr(), S = o.S; return { on:FX.on, phase:phase, opening:openMoving(S), warp:!!FX.w, gate:gate(), still:still(), stillN:FX.stillN, mv:FX.mv, dYaw:FX.dYaw, h1:FX.h1, swayT:+swayT.toFixed(4), yaw:+yaw.toFixed(5), expYaw:+expYaw().toFixed(5),
      mode:cur && cur.mode, par:!!(S && S.par), cut:!!(S && S.cut), hold:FX.holdT0 != null, eaten:FX.eaten, restores:FX.restores, warps:FX.warps, cuts:FX.cuts, rm:!!REDUCED }; };
    FX.last = function(){ return { open:cur, wave:FX.wave }; };
  })();
  // ---- end main/fx1202a.js
