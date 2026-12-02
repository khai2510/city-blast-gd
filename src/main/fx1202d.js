  // ---- main/fx1202d.js (FIX-1202d, tester round 02/12, feedback/2026-12-02 user.md U-2 / U-3 / U-4 / U-5; D-blast-NONEW: no new UI)
  // U-3 coins from a level that was never won. The base pays every broken member's coins into save.coins during the attempt
  //   (addCoins); the attempt's real payout is settled only when its result card shows (main/tap2.js R3: a win pays the level
  //   reward, a fail pays 0; with ?coin=0 the base rule: a fail keeps 25 %). Any writeSave() during the attempt (a booster used,
  //   a lesson seen ...) stored the UNSETTLED coins, and leaving the level without a result (Home from the pause menu, a level
  //   start from the pause menu / Map, closing the app) kept them: L49 520 -> 1,821 after one boss wave. Now the coins counted
  //   since the last settlement are pending: they never reach the save, and leaving the attempt without a result takes them
  //   back. The win / fail / rescue payouts are unchanged (they settle at the card as before).
  // U-2 Sky Strike never landing. levels6 freezes the world at rest in the plan phase (l6Frozen: no fixed step, so no game
  //   time); a strike unfreezes it once (boosters2 sky.js), but a strike fired while the rubble of the previous wave is still
  //   running the rest procedure (l6Rest > 0, up to 150 steps: ~2.5 s at 60 fps, 15+ s at 10 fps) is frozen again when that
  //   rest ends (v10 l6RestStep); the Wrecking Ball is kept running per step (ballLive), the strike was not: game time stops,
  //   the bomb hangs, skyLive keeps every booster button, BLAST and every building tap locked. Now: a live strike keeps the world
  //   running (as a ball in flight) and the rest procedure in progress is dropped when a strike starts (the strike's own end
  //   starts a fresh one, as today). Safety end: a live strike whose game time has not moved for 3 s (not paused, page
  //   visible) or that is still live 150 s after the tap ends: before impact it is cancelled and the use refunded, after
  //   impact the strike is resolved (the rules run, control comes back).
  // U-4 a booster picked on the "Pick Your Boosters" card is paid at the level start and armed; a tap on its tray button
  //   toggled the paid Safety Net OFF ("Safety Net off") while the button kept the gold armed ring (main/prelevel.js shows a paid
  //   pick as on). Now a tap on a picked, armed, paid net keeps it on and repeats the existing "Safety Net up on BLAST" toast.
  //   (A Sky Strike picked on the card waiting for its building tap is the intended prelevel O3 behaviour: not changed.)
  // ?fx1202d=0 = today's behaviour exactly (nothing below runs).
  (function(){
    var QX = new URLSearchParams(location.search);
    var FX = window.__blast.fx1202d = { on:QX.get("fx1202d") !== "0",
      coins:{ pend:0, kept:0, reverted:0, revertN:0, writes:0, settled:0 },
      sky:{ unfroze:0, restDrop:0, cancel:0, refund:0, forceResolve:0, log:[] },
      net:{ picked:false, kept:0 }, err:null };
    if(!FX.on) return;
    var C = FX.coins;
    try{
      // ---------------------------------------------------------------- U-3
      var addX = addCoins; addCoins = function(v){ var r = addX.apply(this, arguments); if(!manual && screen === "game" && phase !== "title") C.pend += +v || 0; return r; };
      var wsX = writeSave; writeSave = function(){
        if(!(C.pend > 0) || manual) return wsX.apply(this, arguments);
        var c = save.coins; save.coins = Math.max(0, c - C.pend); C.writes++; C.kept = C.pend;
        try{ return wsX.apply(this, arguments); } finally { save.coins = c; } };
      // the card settles the attempt (tap2 R3 / the base fail cut write the save inside it): nothing is pending from here on
      var srX = showResult; showResult = function(){ if(C.pend){ C.pend = 0; C.settled++; } return srX.apply(this, arguments); };
      var leave = function(){
        if(!(C.pend > 0) || manual) { C.pend = 0; return; }
        var p = C.pend; C.pend = 0; save.coins = Math.max(0, save.coins - p); C.reverted += p; C.revertN++;
        wsX(); hudCoins = save.coins;
        try{ if(typeof syncCoins === "function") syncCoins(); else { $("coinTxt").textContent = save.coins; if($("hCoinTxt")) $("hCoinTxt").textContent = save.coins; } }catch(e){}
      };
      var ghX = goHome; goHome = function(){ leave(); return ghX.apply(this, arguments); };
      var slX = startLevel; startLevel = function(){ if(!manual) leave(); return slX.apply(this, arguments); };

      // ---------------------------------------------------------------- U-2
      var hasL6 = typeof l6Frozen !== "undefined";
      var fsX = fixedStep; fixedStep = function(){
        if(skyLive && hasL6 && l6Frozen && !pbBusy){ l6Frozen = false; FX.sky.unfroze++; }
        return fsX.apply(this, arguments); };
      var ssX = skyStrike; skyStrike = function(){
        var rest = hasL6 ? l6Rest : 0, r = ssX.apply(this, arguments);
        if(r === "ok"){ W.t = performance.now(); W.gt = gameT; W.gw = W.t;
          if(hasL6 && l6Rest > 0){ l6Rest = 0; FX.sky.restDrop++; }
          FX.sky.log.push("strike rest" + rest); }
        return r; };
      // watchdog clock (a use paid by a pre-level pick is refunded to the stock as well: the pick was paid at the start)
      var W = { t:0, gt:0, gw:0 };
      function skyEnd(why){
        var w = skyLive; if(!w) return;
        if(!w.hit){ skyReset(); var s = bstSave(); s.sky = (s.sky || 0) + 1; writeSave(); FX.sky.cancel++; FX.sky.refund++; FX.sky.log.push("cancel:" + why); bstSync(); syncHUD(); }
        else { FX.sky.forceResolve++; FX.sky.log.push("resolve:" + why); skyResolve(w); if(skyLive === w) skyLive = null; bstSync(); syncHUD(); }
      }
      FX.skyEnd = skyEnd; FX.gap = function(n){ RESCUE_GAP = +n || 15; return RESCUE_GAP; };   // test only (check-fix1202d R): widen the "+1 TNT" offer
      FX.live = function(){ return skyLive ? { hit:!!skyLive.hit } : null; };
      setInterval(function(){
        try{
          if(!skyLive){ W.t = 0; return; }
          var now = performance.now();
          if(!W.t){ W.t = now; W.gt = gameT; W.gw = now; }
          if(document.hidden || gamePaused || screen !== "game"){ W.gw = now; W.gt = gameT; return; }
          if(gameT !== W.gt){ W.gt = gameT; W.gw = now; }
          if(now - W.gw > 3000) skyEnd("stall");
          else if(now - W.t > 150000) skyEnd("cap");
        }catch(e){ FX.err = String(e).slice(0, 200); }
      }, 250);

      // ---------------------------------------------------------------- U-4
      var lsX = bstLevelStart; bstLevelStart = function(){ var pk = !!(bstPick && bstPick.net), r = lsX.apply(this, arguments); FX.net.picked = pk && !!netArmed; return r; };
      var tbX = bstTapBtn; bstTapBtn = function(k){
        if(!netArmed) FX.net.picked = false;
        if(k === "net" && FX.net.picked && netArmed && !netBodies.length && bstUnlocked("net") && (phase === "plan" || phase === "build")){
          // the tray's own arm path (its sound, its "Safety Net up on BLAST" line through every toast layer, fx26 R5 included):
          // seen as off for this one call, so the toggle lands on "on"
          netArmed = false; var r = tbX.apply(this, arguments); if(!netArmed){ netArmed = true; bstSync(); } FX.net.kept++; return r; }
        return tbX.apply(this, arguments); };
    }catch(e){ FX.err = String(e && e.stack || e).slice(0, 300); }
  })();
  // ---- end main/fx1202d.js
