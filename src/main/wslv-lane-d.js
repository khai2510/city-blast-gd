  // ---- main/wslv-lane-d.js (Level lane D, slots 37-58; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only Level edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Twin Hoppers": {"tnt":13,"parts":{"C":{"ns":2},"D":{"ns":2}}},   // P1 09/12: brick houses 3 -> 2 storeys so the hopper legs show; casual 3/10 -> 9/10
      "Sky Saucer": {"tnt":14},   // P1 09/12 (Lead card: TNT only, structure untouched): 9 -> 14; casual 0/10 -> 5/10, losses near-miss 75-77 %
      "Glass Spine": {"tnt":26,"L":{"rcKeep":["core7","hrc"],"ftip":"Hit the core low, at the ground floor. It takes several blasts."}},  // P3 09/12 (Lead card): AI testers 2/3 at 26, 0/3 at 24 -> 25 final (Lead), parked; one fail tip instead of two conflicting ones
      "Long Legs": {"tnt":24,"parts":{"A":{"x":-10,"secs":2},"B":{"x":-22},"C":{"x":22}},"add":[{"id":"D","kind":"g7slab","x":10,"z":0,"hx":3.5,"hz":4.5,"secs":2,"legH":6,"floors":5,"bg0":86,"softDeck":1,"legKey":"concrete"}]},   // N 09/12 round 2 (Lead batch), PARKED, NOT FOR MERGE: two raised blocks on their own legs 20 m apart, 24 TNT. TUNE-env: casual 9/10 (loss 84 %), expert needs 12-15 (was 9), best-3 65 % (gate 3 FAIL: a block tips from one front-leg pair; RULES gate 3 "lever lessons" question open). Rounds: r1 4 sections best-3 70, stiff legs no effect, r2 two blocks 61-65.
      "Ice Rink": {"tnt":22,"add":[{"id":"C","kind":"g7oCott","x":-10.8,"z":-11.5,"hx":3.2,"hz":2.8,"side":-1},{"id":"D","kind":"g7oCott","x":-3.6,"z":-11.5,"hx":3.2,"hz":2.8,"side":-1},{"id":"E","kind":"g7oCott","x":3.6,"z":-11.5,"hx":3.2,"hz":2.8,"side":1},{"id":"F","kind":"g7oCott","x":10.8,"z":-11.5,"hx":3.2,"hz":2.8,"side":1},{"id":"G","kind":"g7oCott","x":-7.2,"z":-18,"hx":3.2,"hz":2.8,"side":-1},{"id":"H","kind":"g7oCott","x":7.2,"z":-18,"hx":3.2,"hz":2.8,"side":1}]},   // N round 2 (Lead batch; Level Art review: nothing in front, keep inside the hall width): two rows of brick cottages behind the hall (4 + 2), nothing in front or at the ends, 9 -> 22 TNT. TUNE-env at 23: casual 10/10 (TNT used ~80 %), expert ~20 TNT, best-3 95 -> 39 % (gate 3 PASS), best-half 71 %
  "Five Eaves": {"tnt":35,"L":{"ftip":"Clear the fallen pieces. They still count."}}    // P3 09/12 round 2: AI testers 2/3 at 36 (too easy for SH); bots at 35: casual 0/10, every loss 84-85 %
    };
    // parked / work in progress (not gated): off unless ?wip=1, so a merge of ws-level never ships them (as lane C, Lead 09/12)
    var WIP = ["Long Legs","Ice Rink"];
    if(!/[?&]wip=1/.test(location.search)) WIP.forEach(function(k){ delete L[k]; });
    // P0-2 gate A (10/12, look only, physics checked with physprof): CAM-ONE (every level on the one 3/4 camera: no per-level yaw)
    // for this lane's slots, and the yellow pad grown to hold every building (D-blast-PAD) where lv.js check found one outside.
    var LOOK = { yaw0:["Radio Mast","Parachute Tower","Sky Steps","Ice Rink","Glass Spine","Palm House","Telephone Exchange","Five Eaves","Long Legs","Big Bow","High Cistern","Canal Row","Sky Saucer","Deco Needle","Grain Elevator","Sister Spires"],
      pad:{ "The Pencil":{"dx":0,"dz":4.4,"r":18.3}, "The Splinter":{"dx":0,"dz":6.4,"r":18.4}, "Water Tower Hill":{"dx":0,"dz":-1,"r":21.4} } };
    LOOK.yaw0.forEach(function(k){ var e = L[k] = L[k] || { merge:1 }; e.L = e.L || {}; e.L.yaw = 0; });
    for(var pk in LOOK.pad){ var e2 = L[pk] = L[pk] || { merge:1 }; e2.L = e2.L || {}; e2.L.pad = LOOK.pad[pk]; }
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
  })();
  // ---- lane D: per-level RC damage stages (Lead 09/12, option a, ONLY where a level sets L.rcKeep, today L44 Glass Spine).
  //   Each member of the L.rcKeep keys gets the existing RC damage stages of v14 (M14.api.rcDecor: chips + cracks at stage 1, cover
  //   gone + rebar at stage 2, shown by v14's rcStage on damage), read against the member's whole layer7 hp (see below).
  //   No new element (D-blast-NONEW): the same stages the L32 monument piers use. Other levels: no flag, no change (physics hash kept).
  (function(){
    if(typeof detonateAll !== "function" || typeof buildScene !== "function" || typeof M14 === "undefined" || !M14.api || !M14.api.rcDecor) return;
    // RC_K: the stage marks this lane adds are drawn RC_K times bigger (Lead 09/12, L44 testers: "too small at phone size"); only the
    // marks added here (core faces + Level Art strip of a level with L.rcKeep), v14's own rcDecor calls elsewhere are untouched
    var RC_K = 1.8;
    var rcBig = function(b, n0){ for(var q = n0; q < b.kd.length; q++){ var e = b.kd[q]; if(e && e.m14){ e.m14.s.multiplyScalar(RC_K); e.m14.v *= RC_K; } } };
    var keys = function(){ try{ return (typeof L !== "undefined" && L && L.rcKeep) || null; }catch(e){ return null; } };
    window.__laneD = { rc:function(){ var ks = keys() || []; return blocks.map(function(b, i){ return ks.indexOf(b.key) >= 0 ? { i:i, hp:Math.round(b.hp), hp0:b.hp0, l7:b.l7max, dead:!!b.dead, st:b.m14s } : null; }).filter(Boolean); } };   // test read-out (Level probes)
    // layer7 (g7 hard levels) already keeps the damage between blasts: it sets hp0 = hp after each hit, so the v10 restore at BLAST
    // restores the damaged hp. But v14's rcStage reads 1 - hp/hp0, i.e. only THIS blast's share (<= 1/n): stage 1 at most, never
    // stage 2, and the player sees no wear (L44 AI testers 09/12). For the flagged keys the stage reads the whole damage (l7max).
    var dmD = damage;
    damage = function(b, amount, pierce, cause){ var ks = keys();
      if(ks && b && !b.dead && b.l7max != null && ks.indexOf(b.key) >= 0){ b.hp0 = b.l7max; }
      return dmD.apply(this, arguments); };
    var bs = buildScene;
    buildScene = function(P){ var r = bs.apply(this, arguments);
      try{ var ks = P && P.rcKeep; if(ks) blocks.forEach(function(b){ if(ks.indexOf(b.key) < 0 || b.m14s != null) return;
        var w = 2*Math.min(b.half[0], b.half[2]);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(n){ var k0 = b.kd ? b.kd.length : 0; M14.api.rcDecor(b, n[0], n[1], b.spawn.x + n[0]*(b.half[0] + 0.012), b.spawn.z + n[1]*(b.half[2] + 0.012), w); rcBig(b, k0); }); });
        window.__blast && (window.__blast.rcKeepN = ks ? blocks.filter(function(b){ return ks.indexOf(b.key) >= 0; }).length : 0); }catch(e){ window.__laneDerr = String(e && e.stack || e).slice(0, 300); }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs) LANDMARK_BUILD.scene = buildScene;
    // the stages must show where the player looks: Level Art draws the core on the street face as a dark strip hosted on the core
    // member (lvart "Glass Spine", a buildScene wrapper made AFTER this file). So at the first level start this wraps buildScene once
    // more (outermost, after the Level Art recipe, still inside the build) and puts the same stages on that strip's face.
    var strip = function(P){ var n = 0, ks = P && P.rcKeep; if(!ks) return 0;
      blocks.forEach(function(b){ if(ks.indexOf(b.key) < 0 || !b.kd) return;
        b.kd.slice().forEach(function(e){ if(e.m14 || e.c !== 0x5A6068 || !e.o || !e.s || e.s.z > 0.5) return;
          var k0 = b.kd.length; M14.api.rcDecor(b, 0, 1, b.spawn.x + e.o.x, b.spawn.z + e.o.z + e.s.z/2 + 0.02, Math.min(e.s.x, 4.6)*0.8); rcBig(b, k0); n++; }); });
      return n; };
    var outer = false;
    if(typeof startLevel === "function"){ var sl = startLevel;
      startLevel = function(){
        if(!outer){ outer = true; var bs2 = buildScene;
          buildScene = function(P){ var r = bs2.apply(this, arguments);
            try{ var n = strip(P); if(window.__blast) window.__blast.rcStripN = n; }catch(e){ window.__laneDerr = String(e && e.stack || e).slice(0, 300); }
            return r; };
          if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs2) LANDMARK_BUILD.scene = buildScene; }
        return sl.apply(this, arguments); }; }
  })();
  // ---- end main/wslv-lane-d.js
