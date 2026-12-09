  // ---- main/wslv-lane-d.js (Level lane D, slots 37-58; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only Level edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Twin Hoppers": {"tnt":13,"parts":{"C":{"ns":2},"D":{"ns":2}}},   // P1 09/12: brick houses 3 -> 2 storeys so the hopper legs show; casual 3/10 -> 9/10
      "Sky Saucer": {"tnt":14},   // P1 09/12 (Lead card: TNT only, structure untouched): 9 -> 14; casual 0/10 -> 5/10, losses near-miss 75-77 %
      "Glass Spine": {"tnt":25,"L":{"rcKeep":["core7"],"ftip":"Hit the core low, at the ground floor. It takes several blasts."}},  // P3 09/12 (Lead card): AI testers 2/3 at 26, 0/3 at 24 -> 25 final (Lead), parked; one fail tip instead of two conflicting ones
      "Long Legs": {"tnt":23,"parts":{"A":{"secs":4,"hx":4.2}}},   // N 09/12 round 1 (Lead batch, BLDG-TNT20): slab 3 -> 4 sections on their own legs, wider; 18 -> 23 TNT. TUNE-env bots casual 10/10, used 78-91 %
  "Five Eaves": {"tnt":35}    // P3 09/12 round 2: AI testers 2/3 at 36 (too easy for SH); bots at 35: casual 0/10, every loss 84-85 %
    };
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
