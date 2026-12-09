  // ---- main/wslv-lane-d.js (Level lane D, slots 37-58; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only Level edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Twin Hoppers": {"tnt":13,"parts":{"C":{"ns":2},"D":{"ns":2}}},   // P1 09/12: brick houses 3 -> 2 storeys so the hopper legs show; casual 3/10 -> 9/10
      "Sky Saucer": {"tnt":14},   // P1 09/12 (Lead card: TNT only, structure untouched): 9 -> 14; casual 0/10 -> 5/10, losses near-miss 75-77 %
      "Glass Spine": {"tnt":25,"L":{"ftip":"Hit the core low, at the ground floor. It takes several blasts."}},  // P3 09/12 (Lead card): AI testers 2/3 at 26, 0/3 at 24 -> 25 final (Lead), parked; one fail tip instead of two conflicting ones
      "Long Legs": {"tnt":23,"parts":{"A":{"secs":4,"hx":4.2}}},   // N 09/12 round 1 (Lead batch, BLDG-TNT20): slab 3 -> 4 sections on their own legs, wider; 18 -> 23 TNT. TUNE-env bots casual 10/10, used 78-91 %
  "Five Eaves": {"tnt":35}    // P3 09/12 round 2: AI testers 2/3 at 36 (too easy for SH); bots at 35: casual 0/10, every loss 84-85 %
    };
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
  })();
  // ---- end main/wslv-lane-d.js
