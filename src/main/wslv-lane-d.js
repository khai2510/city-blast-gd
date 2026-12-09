  // ---- main/wslv-lane-d.js (Level lane D, slots 37-58; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only Level edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Twin Hoppers": {"tnt":13,"parts":{"C":{"ns":2},"D":{"ns":2}}},   // P1 09/12: brick houses 3 -> 2 storeys so the hopper legs show; casual 3/10 -> 9/10
      "Sky Saucer": {"tnt":14},   // P1 09/12 (Lead card: TNT only, structure untouched): 9 -> 14; casual 0/10 -> 5/10, losses near-miss 75-77 %
      "Glass Spine": {"tnt":25,"L":{"rcKeep":["core7"],"ftip":"Hit the core low, at the ground floor. It takes several blasts."}},  // P3 09/12 (Lead card): AI testers 2/3 at 26, 0/3 at 24 -> 25 final (Lead), parked; one fail tip instead of two conflicting ones
      "Long Legs": {"tnt":24,"parts":{"A":{"x":-10,"secs":2},"B":{"x":-22},"C":{"x":22}},"add":[{"id":"D","kind":"g7slab","x":10,"z":0,"hx":3.5,"hz":4.5,"secs":2,"legH":6,"floors":5,"bg0":86,"softDeck":1,"legKey":"concrete"}]},   // N 09/12 round 2 (Lead batch), PARKED, NOT FOR MERGE: two raised blocks on their own legs 20 m apart, 24 TNT. TUNE-env: casual 9/10 (loss 84 %), expert needs 12-15 (was 9), best-3 65 % (gate 3 FAIL: a block tips from one front-leg pair; RULES gate 3 "lever lessons" question open). Rounds: r1 4 sections best-3 70, stiff legs no effect, r2 two blocks 61-65.
  "Five Eaves": {"tnt":35}    // P3 09/12 round 2: AI testers 2/3 at 36 (too easy for SH); bots at 35: casual 0/10, every loss 84-85 %
    };
    // parked / work in progress (not gated): off unless ?wip=1, so a merge of ws-level never ships them (as lane C, Lead 09/12)
    var WIP = ["Long Legs"];
    if(!/[?&]wip=1/.test(location.search)) WIP.forEach(function(k){ delete L[k]; });
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
  })();
  // ---- lane D: per-level RC damage (Lead 09/12, option a, ONLY where a level sets L.rcKeep, today L44 Glass Spine).
  //   v10 restores every member's hp at BLAST except the RC keys of v14 (RC_KEEP hrc / mdeck, global, untouched). A level with
  //   L.rcKeep = [member keys] also keeps the damage of those keys between blasts, and each such member gets the existing RC damage
  //   stages of v14 (M14.api.rcDecor: chips + cracks at stage 1, cover gone + rebar at stage 2, shown by v14's rcStage on damage).
  //   No new element (D-blast-NONEW): the same stages the L32 monument piers use. Other levels: no flag, no change (physics hash kept).
  (function(){
    if(typeof detonateAll !== "function" || typeof buildScene !== "function" || typeof M14 === "undefined" || !M14.api || !M14.api.rcDecor) return;
    var keys = function(){ try{ return (typeof L !== "undefined" && L && L.rcKeep) || null; }catch(e){ return null; } };
    var da = detonateAll;
    detonateAll = function(){ var ks = keys(); if(!ks) return da.apply(this, arguments);
      var keep = []; blocks.forEach(function(b){ if(ks.indexOf(b.key) >= 0 && !b.dead && b.hp < b.hp0) keep.push([b, b.hp]); });
      var r = da.apply(this, arguments); keep.forEach(function(q){ if(!q[0].dead && q[0].hp > q[1]) q[0].hp = q[1]; }); return r; };
    var bs = buildScene;
    buildScene = function(P){ var r = bs.apply(this, arguments);
      try{ var ks = P && P.rcKeep; if(ks) blocks.forEach(function(b){ if(ks.indexOf(b.key) < 0 || b.m14s != null) return;
        var w = 2*Math.min(b.half[0], b.half[2]);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(n){ M14.api.rcDecor(b, n[0], n[1], b.spawn.x + n[0]*(b.half[0] + 0.012), b.spawn.z + n[1]*(b.half[2] + 0.012), w); }); });
        window.__blast && (window.__blast.rcKeepN = ks ? blocks.filter(function(b){ return ks.indexOf(b.key) >= 0; }).length : 0); }catch(e){ window.__laneDerr = String(e && e.stack || e).slice(0, 300); }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs) LANDMARK_BUILD.scene = buildScene;
  })();
  // ---- end main/wslv-lane-d.js
