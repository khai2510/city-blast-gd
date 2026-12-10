  // ---- main/wslv-lane-a.js (Level lane A, slots 1-12; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only lane A edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Needle Court":{"tnt":21,"L":{"name":"Power Station","tier":"R","hard":false,"hard7":null,"tanks":[],"keeps":[],"yaw":0,"tip":"","ftip":"Topple the tall tower onto the wing.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"*":"stiff"},"pad":{"dx":-3,"dz":-6,"r":32},"sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1],["tnt","G:z+",0,0],["tnt","G:z+",0,1],["tnt","H:z+",0,0],["tnt","H:z+",0,1]]},"set":[{"id":"A","kind":"laBlock","x":14,"z":-18,"style":"deco","ns":12,"hx":3,"hz":3,"tint":10242611,"tintD":8010280,"seed":65,"chim":7,"steps":3},{"id":"C","kind":"laBlock","x":-3,"z":-7,"style":"deco","ns":5,"hx":11,"hz":5,"tint":11031866,"tintD":8010280,"seed":66,"nx":5},{"id":"B","kind":"laBlock","x":-20.5,"z":-7,"style":"deco","ns":4,"hx":3.5,"hz":4,"tint":10242611,"tintD":8010280,"seed":67},{"id":"D","kind":"laBlock","x":13,"z":-5,"style":"deco","ns":4,"hx":3.5,"hz":4,"tint":10242611,"tintD":8010280,"seed":68},{"id":"E","kind":"laBlock","x":-8,"z":-17,"style":"deco","ns":3,"hx":3,"hz":2.5,"tint":11031866,"tintD":8010280,"seed":69},{"id":"F","kind":"laBlock","x":-20.5,"z":4,"style":"deco","ns":3,"hx":3,"hz":2.5,"tint":11031866,"tintD":8010280,"seed":70},{"id":"G","kind":"laBlock","x":-8,"z":5,"style":"deco","ns":2,"hx":3,"hz":2.5,"tint":11031866,"tintD":8010280,"seed":71},{"id":"H","kind":"laBlock","x":4,"z":5,"style":"deco","ns":2,"hx":3,"hz":2.5,"tint":11031866,"tintD":8010280,"seed":72}]},
      "Valley Station":{"tnt":21,"L":{"name":"College Towers","tier":"N","hard":false,"hard7":null,"tanks":[],"yaw":0,"tip":"","ftip":"It falls toward the legs you break. Turn around.","keeps":[{"kind":"keep6","x":0,"z":10,"floors":2,"cx":3,"cz":3,"name":"the hospital","role":"hospital","fixType":"hospital"}],"base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"B":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"*":"stiff"},"pad":{"dx":0,"dz":-4,"r":33},"sol":[["tnt","A:z-",0,0],["tnt","A:z-",0,1],["tnt","B:z-",0,0],["tnt","B:z-",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1],["tnt","G:z+",0,0],["tnt","G:z+",0,1],["tnt","H:z+",0,0],["tnt","H:z+",0,1]]},"set":[{"id":"A","kind":"laGothTower","x":-7,"z":-18,"hx":3.5,"ns":12,"sh":3.75,"sr":8,"spire":4869980,"spireD":3817032,"gnx":2},{"id":"B","kind":"laGothTower","x":7,"z":-8,"hx":3.5,"ns":11,"sh":3.75,"sr":8,"spire":4869980,"spireD":3817032,"gnx":2},{"id":"C","kind":"laBlock","x":-14,"z":-4,"style":"wh","ns":4,"hx":3.2,"hz":3.2,"tint":11026475,"tintD":7222564,"seed":67},{"id":"D","kind":"laBlock","x":-19.5,"z":1.5,"style":"club","ns":4,"hx":3.2,"hz":3.2,"tint":14264428,"tintD":11041349,"seed":68},{"id":"E","kind":"laBlock","x":-25,"z":7,"style":"corner","ns":4,"hx":3.2,"hz":3.2,"tint":12076334,"tintD":9190955,"seed":69},{"id":"F","kind":"laBlock","x":14,"z":0,"style":"wh","ns":4,"hx":3.2,"hz":3.2,"tint":11026475,"tintD":7222564,"seed":70},{"id":"G","kind":"laBlock","x":19.5,"z":5.5,"style":"club","ns":4,"hx":3.2,"hz":3.2,"tint":14264428,"tintD":11041349,"seed":71},{"id":"H","kind":"laBlock","x":25,"z":11,"style":"corner","ns":4,"hx":3.2,"hz":3.2,"tint":12076334,"tintD":9190955,"seed":72}]},
      "Dome Hall":{"tnt":15,"L":{"base":{"A":{"preset":"stiff-tip","reach":2.6,"shove":2.5},"B":"stiff","C":"stiff","*":"weak"},"pad":{"dx":0,"dz":-5,"r":26.5},"name":"Hop Kiln","tier":"R","hard":false,"keeps":[],"tanks":[],"yaw":0,"hard7":null,"tip":"","ftip":"Two piers on one side topple the kiln.","sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","F:z+",0,0]]},"set":[{"id":"A","kind":"wsOastTower","x":0,"z":-3,"nk":3,"ah":6,"rh":12},{"id":"B","kind":"wsOastRound","x":-12,"z":-4,"side":-1,"ns":4,"rh":5},{"id":"C","kind":"wsOastRound","x":12,"z":-15,"side":1,"ns":4,"rh":5},{"id":"E","kind":"g7oCott","x":-21,"z":2,"hx":2.8,"hz":2.4,"side":-1,"nb":1},{"id":"F","kind":"g7oCott","x":21,"z":-4,"hx":2.8,"hz":2.4,"side":1,"nb":1}]},
      "Boiler Stack":{"tnt":10,"L":{"name":"Water Tower","tier":"R","hard":false,"hard7":null,"keeps":[],"yaw":0,"tip":"","ftip":"Two legs on one side drop the tank.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"B":"stiff","C":"stiff","*":"weak","E":"stiff","F":"stiff"},"pad":{"dx":-4,"dz":-5,"r":26},"sol":[["tnt","A:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0]]},"set":[{"id":"A","kind":"wsWaterTower","x":10,"z":0,"gx":5.6},{"id":"B","kind":"wsOreBin","x":-16,"z":-15,"hx":3.8,"hz":3.2,"nb":3,"side":-1,"wc":4157269,"wcD":3036481},{"id":"C","kind":"wsOreBin","x":-7,"z":-16,"hx":3.8,"hz":3.2,"nb":3,"side":1,"wc":4157269,"wcD":3036481},{"id":"E","kind":"g7oCabin","x":-25,"z":1,"hx":2.6,"hz":2.3,"nb":1,"side":-1},{"id":"F","kind":"g7oCabin","x":-10,"z":6,"hx":2.6,"hz":2.3,"nb":1,"side":1}]},
      "Pit Head":{"tnt":13,"L":{"base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"*":"stiff"},"pad":{"dx":4,"dz":-6,"r":26},"sol":[["tnt","A:x+",0,0],["tnt","A:x+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1]],"ftip":"Break two tower legs on the same side."},"set":[{"id":"A","kind":"wsHeadframe","x":-12,"z":2},{"id":"B","kind":"wsOreBin","x":4,"z":-14,"hx":3.8,"hz":3.2,"side":1},{"id":"C","kind":"wsOreBin","x":14,"z":-10,"hx":3.8,"hz":3.2,"side":1},{"id":"E","kind":"wsOreBin","x":24,"z":-6,"hx":3.8,"hz":3.2,"side":1},{"id":"F","kind":"wsOreBin","x":-4,"z":-16,"hx":3.8,"hz":3.2,"side":-1}]},
      "Hop Kiln":{"tnt":13,"L":{"name":"Lighthouse","tier":"N","hard":false,"hard7":null,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Two nearby legs topple the lighthouse.","base":{"A":{"preset":"stiff-tip","reach":2.6,"shove":1},"B":"stiff","C":"stiff","*":"stiff-tip"},"pad":{"dx":-1,"dz":-5,"r":28},"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1]]},"set":[{"id":"A","kind":"wsWindmill","x":16,"z":-8,"light":1,"ns":6,"gh":4.8,"r":7.6,"ur":5.2,"taper":0.45,"sh":4.2},{"id":"B","kind":"wsOreBin","x":-21,"z":-16,"hx":3.8,"hz":3.2,"nb":2,"side":-1,"wc":4157269,"wcD":3036481},{"id":"C","kind":"wsOreBin","x":-7,"z":-16,"hx":3.8,"hz":3.2,"nb":2,"side":1,"wc":4157269,"wcD":3036481},{"id":"E","kind":"wsBathHouse","x":-14,"z":3,"ns":5,"tint":4033712,"hx":3},{"id":"F","kind":"wsBathHouse","x":2,"z":5,"ns":5,"tint":14174254,"hx":3}]},
      "Monorail Station":{"tnt":11,"L":{"name":"Fire Lookout","tier":"N","hard":false,"hard7":null,"keeps":[],"yaw":0,"tip":"","ftip":"Tip the lookout onto the market stalls.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"D":"stiff","G":"stiff","*":"stiff-tip"},"pad":{"dx":1,"dz":-4,"r":28},"sol":[["tnt","A:x+",0,0],["tnt","A:x+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","G:z+",0,0],["tnt","G:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1]]},"set":[{"id":"A","kind":"wsLookout","x":-14,"z":-6,"ns":5},{"id":"D","kind":"wsOreBin","x":3,"z":-17,"hx":3.8,"hz":3.2,"nb":4,"side":-1,"wc":4157269,"wcD":3036481},{"id":"G","kind":"wsOreBin","x":21,"z":6,"hx":3.8,"hz":3.2,"nb":4,"side":1,"wc":4157269,"wcD":3036481},{"id":"B","kind":"wsMarketRow","x":11,"z":2,"n":1,"hx":3.4,"hz":2.8,"nu":3,"side":1,"bg0":156},{"id":"C","kind":"wsMarketRow","x":-4,"z":8,"n":1,"hx":3.4,"hz":2.8,"nu":3,"side":1,"bg0":157}]},
      "Shot Tower":{"tnt":15,"L":{"name":"Red Barn","tier":"N","hard":false,"hard7":null,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Each silo needs two legs on one side.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":0.6},"*":{"preset":"stiff-tip","reach":1.6,"shove":2}},"pad":{"dx":1,"dz":-1.5,"r":30},"sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1]]},"set":[{"id":"A","kind":"wsBarn","x":-18,"z":-12,"ns":3},{"id":"B","kind":"wsSilo","x":17,"z":-15,"ns":6,"sh":4.5,"lh":4,"r":4.5},{"id":"C","kind":"wsSilo","x":7.8,"z":-5.8,"ns":5,"sh":4.5,"lh":4,"r":4.5},{"id":"E","kind":"wsSilo","x":-1.4,"z":3.4,"ns":4,"sh":4.5,"lh":4,"r":4.5},{"id":"F","kind":"wsSilo","x":-8.0,"z":12.6,"ns":3,"sh":4.5,"lh":4,"r":4.5}]},
      "Market Hall":{"tnt":14,"L":{"base":{"A":{"preset":"stiff-tip","reach":2.6,"shove":2.5},"*":"keep"},"pad":{"dx":0,"dz":-14,"r":27},"hard7":null,"sol":[["tnt","A:x+",0,0],["tnt","A:x+",0,1],["tnt","B:z+",0,0],["tnt","D:z+",0,0],["tnt","F:z+",0,0],["tnt","G:z+",0,0]],"ftip":"Blast the clock tower's legs, not its walls.","yaw":0},"set":[{"id":"A","kind":"wsClockTower","x":0,"z":-16,"hs":[5,5,5],"sr":12},{"id":"B","kind":"wsMarketRow","x":-10.5,"z":-12,"n":1,"hx":3.1,"hz":2.6,"nu":2,"side":-1,"bg0":91},{"id":"C","kind":"wsMarketRow","x":10.5,"z":-12,"n":1,"hx":3.1,"hz":2.6,"nu":2,"side":1,"bg0":92},{"id":"D","kind":"wsMarketRow","x":-16.8,"z":-14,"n":1,"hx":3.1,"hz":2.6,"nu":2,"side":-1,"bg0":93},{"id":"E","kind":"wsMarketRow","x":16.8,"z":-14,"n":1,"hx":3.1,"hz":2.6,"nu":2,"side":1,"bg0":94},{"id":"F","kind":"wsMarketRow","x":-23.1,"z":-16,"n":1,"hx":3.1,"hz":2.6,"nu":2,"side":-1,"bg0":95},{"id":"G","kind":"wsMarketRow","x":23.1,"z":-16,"n":1,"hx":3.1,"hz":2.6,"nu":2,"side":1,"bg0":96}]},
      "Gas Works":{"tnt":16,"L":{"name":"Seaside Pier","tier":"N","hard":false,"hard7":null,"keeps":[],"yaw":0,"tip":"","ftip":"Drop the tall pavilion onto the row.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":3},"B":"stiff-tip","C":"stiff-tip","D":"stiff-tip","E":"stiff-tip","*":"weak","F":"stiff-tip"},"pad":{"dx":0,"dz":0,"r":31},"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1]]},"set":[{"id":"A","kind":"wsPierPavilion","x":4,"z":0,"pn":2,"pw":1.4,"ns":7},{"id":"B","kind":"wsBathHouse","x":-27,"z":0,"ns":3,"tint":4033712,"hx":3,"pier":44},{"id":"C","kind":"wsBathHouse","x":-17,"z":0,"ns":3,"tint":14174254,"hx":3},{"id":"D","kind":"wsBathHouse","x":-9,"z":0,"ns":4,"tint":4033712,"hx":3},{"id":"E","kind":"wsBathHouse","x":18.5,"z":0,"ns":5,"tint":4033712,"hx":3},{"id":"F","kind":"wsBathHouse","x":27,"z":0,"ns":4,"tint":14174254,"hx":3}]},
      "Drive-in":{"tnt":22,"L":{"hard7":null,"base":{"A":{"rule":"tip","n":2,"reach":1.6,"hold":2.5,"sag":1,"shove":2.5},"*":"stiff"},"pad":{"dx":2.5,"dz":-0.5,"r":33},"name":"Lakeside Tower","tier":"N","hard":false,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Break a whole side of piers. It falls there.","sol":[["tnt","A:x+",0,0],["tnt","A:x+",0,1],["tnt","A:x+",0,2],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1],["tnt","G:z+",0,0],["tnt","G:z+",0,1]]},"set":[{"id":"A","kind":"laSkyscraper","x":-19,"z":-14,"hx":5,"hz":4.5,"ns":13,"gpw":2.2,"gnx":5,"gnz":5},{"id":"B","kind":"laBlock","x":-5.5,"z":-14,"style":"wh","ns":9,"hx":4.0,"hz":3.8,"tint":10507835,"tintD":7222564,"seed":3},{"id":"C","kind":"laBlock","x":4,"z":-5,"style":"club","ns":7,"hx":5.0,"hz":3.8,"tint":14264428,"tintD":11041349,"seed":5},{"id":"F","kind":"laBlock","x":14,"z":4,"style":"corner","ns":5,"hx":5.0,"hz":3.8,"tint":13129530,"tintD":9190955,"seed":7},{"id":"G","kind":"laBlock","x":24,"z":13,"style":"row","ns":4,"hx":5.0,"hz":3.8,"tint":15043150,"tintD":10902064,"seed":9}]},
      "Grand Arch":{"tnt":19,"L":{"name":"Grain Elevators","tier":"R","hard7":null,"keeps":[],"tip":"","ftip":"Break two legs on one side. It falls there.","base":{"*":"stiff-tip"},"pad":{"dx":0,"dz":0.5,"r":32.5},"yaw":0,"hard":false,"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","G:x-",0,0],["tnt","G:x-",0,1],["tnt","H:z+",0,0],["tnt","H:z+",0,1],["tnt","I:z+",0,0],["tnt","I:z+",0,1]]},"set":[{"id":"A","kind":"wsElevator","x":0,"z":-14.5,"ns":3,"sh":5.6,"hx":3.0,"c":12597547},{"id":"B","kind":"wsElevator","x":-6.36,"z":-6.64,"ns":3,"sh":5.6,"hx":3.0,"c":13734952},{"id":"C","kind":"wsElevator","x":-12.73,"z":-0.27,"ns":2,"sh":5.6,"hx":3.0,"c":8952696},{"id":"D","kind":"wsElevator","x":-19.09,"z":6.09,"ns":2,"sh":5.6,"hx":3.0,"c":9539985},{"id":"E","kind":"wsElevator","x":-25.46,"z":12.46,"ns":2,"sh":5.0,"hx":3.0,"c":12597547},{"id":"F","kind":"wsElevator","x":6.36,"z":-6.64,"ns":3,"sh":5.6,"hx":3.0,"c":8952696},{"id":"G","kind":"wsElevator","x":12.73,"z":-0.27,"ns":2,"sh":5.6,"hx":3.0,"c":9539985},{"id":"H","kind":"wsElevator","x":19.09,"z":6.09,"ns":2,"sh":5.6,"hx":3.0,"c":12597547},{"id":"I","kind":"wsElevator","x":25.46,"z":12.46,"ns":2,"sh":5.0,"hx":3.0,"c":13734952}]},
    };
    // work in progress: off unless ?wip=1, so a merge of ws-lv-a never ships them (Lead 10/12, as lanes B/C/D)
    var WIP = ["Valley Station", "Needle Court"];
    if(!/[?&]wip=1/.test(location.search)) WIP.forEach(function(k){ delete L[k]; });
    // L6 Seaside Pier r1 LIVE (Lead 10/12: 'L3 again' 3/3 -> 0/3, phê 2.3 -> 3.7; ?l6live=1 = the old row-tower-row layout; surroundings only, hero A untouched): players read row-tower-row as "L3 again".
    //   The right pair (E, F) leaves the tower's line for the back right, so the tower stands at the END of one row (an L), not in
    //   its middle; the row it should fall onto (B, C, D, x-) stays in its fall line. New ids J, K so lane C's B..F spacing does not move them.
    // L6 r2 (?wip=1, Lead 10/12 open point 'fall direction not readable'): the short leg (J, K) moves from behind the row (z -12) to in FRONT of it (z +12),
    //   so from the opening camera nothing pokes out behind the tower and every target house sits as one block on the tower's x- side.
    //   Tried and dropped: leg forward at the far-left end (x -28.5/-24/-21): gate 4 93-95 %, and at -28.5/-24 out of the r33 pad.
    if(!/[?&]l6live=1/.test(location.search) && L["Gas Works"]){ var g6 = JSON.parse(JSON.stringify(L["Gas Works"])), L6P = window.__laL6 || (/[?&]wip=1/.test(location.search) ? { J:[-14, 12, 5], K:[-24, 12, 4] } : { J:[-14, -12, 5], K:[-24, -12, 4] });
      g6.set = g6.set.filter(function(b){ return b.id !== "E" && b.id !== "F"; });
      [["J", 4033712], ["K", 14174254]].forEach(function(q){ var p = L6P[q[0]]; g6.set.push({ "id":q[0], "kind":"wsBathHouse", "x":p[0], "z":p[1], "ns":p[2], "tint":q[1], "hx":3 }); g6.L.base[q[0]] = "stiff-tip"; });
      delete g6.L.base.E; delete g6.L.base.F;
      g6.L.sol = g6.L.sol.filter(function(s){ return !/^[EF]:/.test(s[1]); }).concat([["tnt","J:z+",0,0],["tnt","J:z+",0,1],["tnt","K:z+",0,0],["tnt","K:z+",0,1]]);
      L["Gas Works"] = g6; }
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
  })();
  // ---- lane A builders (slot 12 Lakeside Tower, LVPROC3 option a). Helper header copied from wslv-hero.js.
  //   laSkyscraper = wsSkyscraper, same members; decor from LV/lakeside-tower/ART-REVIEW.md (granite base, arched door, bay windows,
  //   stone bands, arched top storey, deep cornice). laBlock = wsBlock, same members; P.style gives each side building its own facade
  //   (wh warehouse, club sandstone, corner shop with green awning, row rowhouses with dormers). Decor only rides on members.
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined" || typeof V5_PARTS === "undefined") return;
    var H = A1.h, kd = l6KdAdd, api = M14.api, kq = H.kq, bar = H.bar, mem = H.mem;
    var K = { wood:0xC58B55, woodD:0x8A5A33, woodL:0xE2B77E, woodW:0xB98A5E, log:0xA8703F, logD:0x7A4E2A, plank:0xD3A06A, plankD:0xA9784A,
      red:0xB8432F, redD:0x8E3324, cream:0xF1E6CC, white:0xF6F2EA, glassD:0x6E97AD, lit:0xFFD98A, shingle:0x7C5A3C, shingleD:0x5E4330,
      stone:0xB9B2A6, stoneD:0x8E877C, iron:0x3B4048, ironL:0x5C636D, gravel:0xB8AE9B, coal:0x5E5A57, coalD:0x45423F, ink:0x2B2F36,
      headPaint:0x9B3B2E, headPaintD:0x742C22, green:0x3F6F55, greenD:0x2E5541, leaf:0x4F8F46, leafD:0x3C7438, trunk:0x7A5236, gold:0xE8B23A,
      brick:0xB5543A, brickD:0x8C3E2B, brickL:0xC9714E, tile:0xB0503A, tileD:0x8E3E2D, slate:0x4F5A68, slateD:0x3B4450, copper:0x5FA08A, copperD:0x4A8270 };
    var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
    var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
    var PLAIN = { a1mdC:"mdC", a1mdB:"mdB", a1slab:"mdC" };
    var plain = function(n0){ for(var q = n0; q < blocks.length; q++){ var b = blocks[q], pk = PLAIN[b.key]; if(pk && MEMBERS[pk]){ b.key = pk; b.def = MEMBERS[pk]; b.hp = b.hp0 = MEMBERS[pk].hp; } } };
    function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
      kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
    var L2 = function(w){ return 2*Math.max(w.half[0], w.half[2]); };
    function win(w, u, v, ww, hh, lit, shut){ onF(w, "box", K.white, u, v, ww + 0.22, hh + 0.22, 0.07); onF(w, "box", lit ? K.lit : K.glassD, u, v, ww, hh, 0.09);
      onF(w, "ibox", K.white, u, v, 0.06, hh, 0.11); onF(w, "ibox", K.white, u, v, ww, 0.06, 0.11); onF(w, "box", K.woodD, u, v - hh/2 - 0.12, ww + 0.4, 0.1, 0.16);
      if(shut) [-1, 1].forEach(function(s){ onF(w, "box", shut, u + s*(ww/2 + 0.28), v, 0.42, hh + 0.1, 0.08); }); }
    function gable(cx, cz, y, hx, hz, r, fl, col, colD, tint){
      var at = mem("g7roofL", cx, y + 0.3, cz, 2*hx, 0.6, 2*hz, fl, null, null, tint || col); at.tint = tint || col; var yt = y + 0.6, sl = Math.atan2(r, hz);
      [-1, 1].forEach(function(s){ kq(at, "box", s > 0 ? col : colD, cx, yt + r/2, cz + s*hz/2, 2*hx + 0.7, 0.24, Math.hypot(hz, r) + 0.45, 0, s*sl, 0);
        for(var q = 1; q < 4; q++) kq(at, "ibox", colD, cx, yt + r*q/4 + 0.13, cz + s*hz*(1 - q/4), 2*hx + 0.72, 0.06, 0.12, 0, s*sl, 0);
        kd(at, "box", K.woodD, cx + s*(hx + 0.32), yt + r/2 - 0.1, cz, 0.1, 0.2, 2*hz + 0.6); });
      kd(at, "box", colD, cx, yt + r + 0.04, cz, 2*hx + 0.8, 0.3, 0.4);
      [-1, 1].forEach(function(s){ kd(at, "prism", tint || col, cx + s*(hx - 0.06), yt + r/2, cz, 0.14, r, 2*hz, 0, 0, 0); });
      return at; }
    var STONE = 0xEFE6D2;
    // ---- slot 12 tower (members as wsSkyscraper)
    V5_PARTS.laSkyscraper = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 5.0, hz = P.hz || 4.5, SH = P.sh || 3.6, NS = P.ns || 16, y = 0, sts = [];
      var br = P.tint || 0xC2643C, brD = 0x9C4A2B, brL = 0xD27A4E, gran = 0x9E958A, granD = 0x7A7268, stone = STONE;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      kd(base, "box", stone, 0, 0.12, hz + 1.1, 3.6, 0.2, 1.2); kd(base, "box", stone, 0, 0.3, hz + 0.8, 3.0, 0.2, 0.7);   // the entrance steps
      for(var s2 = 0; s2 < NS; s2++){ var gb = s2 < 2, h = s2 === 0 ? SH + 0.8 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:gb ? (s2 === 0 && P.gnx || 3) : (P.unx || 2), nz:gb ? (s2 === 0 && P.gnz || 3) : 2, pw:gb ? (s2 === 0 && P.gpw || 1.1) : (P.pw || 1.2), mw:gb ? (s2 === 0 && P.gpw ? P.gpw*0.95 : 1.0) : (P.pw || 1.2)*0.9, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:gb ? granD : brD, td:brD, tw:gb ? gran : br }); sts.push(st);
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+", sd = wl.a1face === "x+";
          onF(wl, "box", gb ? gran : ((s2 + j) % 2 ? br : brL), 0, 0, l, h - 0.1, 0.03);
          if(gb){ for(var r = 0; r < 3; r++) onF(wl, "ibox", granD, 0, -h/2 + (r + 1)*h/4, l, 0.08, 0.06);   // rusticated granite courses
            var door = s2 === 0 && fr && Math.abs(wl.spawn.x) < 1.2;
            if(door){ onF(wl, "box", K.ink, 0, -h/2 + 1.6, 2.4, 3.2, 0.08); onF(wl, "box", stone, -1.35, -h/2 + 1.7, 0.35, 3.4, 0.14); onF(wl, "box", stone, 1.35, -h/2 + 1.7, 0.35, 3.4, 0.14);
              onF(wl, "box", stone, 0, -h/2 + 3.45, 3.1, 0.45, 0.16); onF(wl, "box", stone, 0, -h/2 + 3.75, 0.5, 0.5, 0.2); onF(wl, "box", K.lit, 0, -h/2 + 3.0, 1.6, 0.4, 0.1); }
            else { var n = Math.max(1, Math.round(l/2.6)); for(var q = 0; q < n; q++){ var u = -l/2 + (q + 0.5)*l/n; onF(wl, "box", granD, u, -0.2, 1.9, h - 1.2, 0.06); onF(wl, "box", K.glassD, u, -0.3, 1.5, h - 1.6, 0.08); onF(wl, "box", K.lit, u, h/2 - 1.0, 1.2, 0.3, 0.1); } }
            if(s2 === 1) onF(wl, "box", stone, 0, h/2 - 0.25, l + 0.8, 0.5, 0.4);   // the cornice of the granite base
            if(s2 === 0 && fr && !door) onF(wl, "box", 0x2F5D62, 0, h/2 - 0.5, l, 0.5, 0.12); return; }
          var n2 = Math.max(2, Math.round(l/1.6)), top = s2 === NS - 1; for(var q = 0; q < n2; q++){ var u = -l/2 + (q + 0.5)*l/n2;
            if(top){ onF(wl, "box", stone, u, 0.2, 1.0, 1.9, 0.07); onF(wl, "box", (q + j) % 3 ? K.glassD : K.lit, u, 0.1, 0.7, 1.5, 0.09); onF(wl, "box", stone, u, 1.05, 0.85, 0.25, 0.12);
              onF(wl, "box", stone, u, 1.3, 0.55, 0.22, 0.14); onF(wl, "box", stone, u, 1.48, 0.25, 0.16, 0.15); }   // round-headed arches (stepped)
            else win(wl, u, 0.15, 0.7, 1.55, (q*5 + j*3 + s2*7) % 5 === 0); }
          if(s2 % 4 === 1) onF(wl, "box", stone, 0, h/2 - 0.22, l + 0.5, 0.45, 0.25);   // a stone band every 4 storeys, all round
          if((fr || sd) && !top) [-1, 1].forEach(function(e){ onF(wl, "box", brD, e*l*0.27, 0, 2.2, h, 0.9); onF(wl, "box", K.glassD, e*l*0.27, 0.25, 1.6, 1.5, 0.95); onF(wl, "box", stone, e*l*0.27, -h/2 + 0.45, 2.2, 0.75, 0.95); }); });
        st.piers.forEach(function(p){ kd(p, "ibox", gb ? granD : brD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.1, h, 2*p.half[2] + 0.1); if(s2 === 0) kd(p, "box", granD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4); });
        y += h; }
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, brD); rf.tint = brD;
      kd(rf, "box", stone, 0, y + 0.15, 0, 2*hx + 2.4, 0.9, 2*hz + 2.4); kd(rf, "box", brD, 0, y + 0.75, 0, 2*hx + 1.6, 0.35, 2*hz + 1.6);   // the deep cornice
      for(var e = -1; e <= 1; e += 2) for(var q = -hx + 0.3; q <= hx - 0.2; q += 0.6){ kd(rf, "ibox", stone, q, y - 0.45, e*(hz + 0.35), 0.3, 0.3, 0.3); }   // dentils front / back
      for(var q2 = -hz + 0.3; q2 <= hz - 0.2; q2 += 0.6) [-1, 1].forEach(function(e){ kd(rf, "ibox", stone, e*(hx + 0.35), y - 0.45, q2, 0.3, 0.3, 0.3); });
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(c){ kd(rf, "box", stone, c[0]*(hx + 0.5), y - 0.6, c[1]*(hz + 0.5), 0.6, 1.2, 0.6); });   // corner brackets
      [[0, hz], [0, -hz], [hx, 0], [-hx, 0]].forEach(function(c){ var X = c[0] !== 0; kd(rf, "box", brL, c[0]*0.98, y + 1.3, c[1]*0.98, X ? 0.3 : 2*hx, 0.9, X ? 2*hz : 0.3); });
      kd(rf, "box", brD, -hx*0.35, y + 1.9, -hz*0.3, 2.6, 2.6, 2.4); kd(rf, "box", stone, -hx*0.35, y + 3.25, -hz*0.3, 2.9, 0.2, 2.7); kd(rf, "icyl", K.iron, hx*0.5, y + 3.0, hz*0.4, 0.07, 4.6, 0.07); kd(rf, "box", 0x2F6FB0, hx*0.5 + 0.55, y + 4.8, hz*0.4, 1.0, 0.6, 0.04);
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };
    // ---- slot 12 side buildings (members as wsBlock, brick). P.style: wh | club | corner | row
    V5_PARTS.laBlock = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 5.0, hz = P.hz || 4.0, SH = P.sh || 3.6, NS = P.ns || 5, y = 0, sty = P.style || "wh";
      var nx = P.nx || (hx >= 6 ? 3 : 2), nz = P.nz || 2, tint = P.tint || K.brick, tD = P.tintD || K.brickD, trim = STONE;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      kd(base, "box", 0x8E877C, 0, 0.08, hz + 1.0, 2*hx + 2.4, 0.1, 1.0);   // the pavement in front
      var hx0 = hx, hz0 = hz, SKF = [1, 0.8, 0.64, 0.5];   // P.steps (slot 20): the top P.steps storeys step back, one setback per storey
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.6 : SH, sk = P.steps ? Math.max(0, s2 - (NS - 1 - P.steps)) : 0;
        if(P.steps){ hx = hx0*SKF[sk]; hz = hz0*SKF[sk]; }
        var top = s2 === NS - 1 || (P.steps && s2 >= NS - 1 - P.steps);
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:nx, nz:nz, pw:gr ? (P.gpw || 1.0) : 0.8, mw:gr ? (P.gpw ? P.gpw*0.95 : 0.9) : 0.7, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:tD, td:tD, tw:tint });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+" || wl.a1face === "x-", n, q, u;
          onF(wl, "box", tint, 0, 0, l, h - 0.1, 0.03);
          if(sty === "corner" && gr && fr){ onF(wl, "box", K.glassD, 0, -0.3, l - 0.4, h - 1.6, 0.06); onF(wl, "box", K.lit, 0, -0.4, l - 0.9, h - 2.2, 0.08);
            onF(wl, "box", K.green, 0, h/2 - 1.0, l + 0.3, 0.25, 1.3); onF(wl, "box", K.greenD, 0, h/2 - 1.25, l + 0.3, 0.3, 1.35); onF(wl, "box", trim, 0, h/2 - 0.3, l + 0.1, 0.3, 0.12); return; }
          if(sty === "row" && gr && fr){ n = 3; for(q = 0; q < n; q++){ u = -l/2 + (q + 0.5)*l/n; onF(wl, "box", K.ink, u - 0.6, -h/2 + 1.3, 1.0, 2.4, 0.07); onF(wl, "box", trim, u - 0.6, -h/2 + 2.65, 1.3, 0.25, 0.12);
              onF(wl, "box", trim, u - 0.6, -h/2 + 0.2, 1.6, 0.4, 0.6); win(wl, u + 0.8, 0.2, 0.8, 1.5, q === 1); } return; }
          if(sty === "club" && fr && s2 <= 1){ if(gr){ onF(wl, "box", K.ink, 0, 0.6, 2.2, h + 1.4, 0.07); onF(wl, "box", K.glassD, 0, 1.4, 1.8, 2.6, 0.09); }
            onF(wl, "box", trim, -1.4, 0, 0.4, h, 0.18); onF(wl, "box", trim, 1.4, 0, 0.4, h, 0.18);
            [-1, 1].forEach(function(e){ onF(wl, "box", trim, e*(l/2 - 0.3), 0, 0.5, h, 0.2); });
            if(!gr){ onF(wl, "box", trim, 0, h/2 - 0.2, 2.4, 0.3, 0.16); onF(wl, "box", trim, 0, h/2 + 0.05, 1.4, 0.3, 0.16); } return; }
          if(sty === "deco"){ var nb = Math.max(2, Math.round(l/2.0));   // Art Deco: dark vertical piers, strip windows, cream band at the top
            for(q = 0; q <= nb; q++) onF(wl, "ibox", tD, -l/2 + q*l/nb, 0, 0.38, h, 0.16);
            for(q = 0; q < nb; q++){ u = -l/2 + (q + 0.5)*l/nb; if(gr && fr && q === Math.floor(nb/2)){ onF(wl, "box", 0x2B2F36, u, -0.2, l/nb - 0.5, h - 0.6, 0.08); onF(wl, "box", 0x3B4A66, u, h/2 - 0.7, l/nb - 0.8, 0.8, 0.1); continue; }
              onF(wl, "box", 0x2B2F36, u, 0.1, l/nb - 0.55, h - 0.5, 0.06); onF(wl, "box", 0x3B4A66, u, 0.1, l/nb - 0.75, h - 0.75, 0.08); onF(wl, "ibox", 0x2B2F36, u, 0.1, l/nb - 0.75, 0.08, 0.1); }
            if(top) onF(wl, "box", trim, 0, h/2 - 0.2, l + 0.3, 0.4, 0.14); return; }
          if(gr){ onF(wl, "box", 0x8E877C, 0, -h/2 + 0.5, l, 1.0, 0.08); }
          n = Math.max(1, Math.round(l/(sty === "wh" ? 2.0 : 1.9)));
          for(q = 0; q < n; q++){ u = -l/2 + (q + 0.5)*l/n;
            if(sty === "wh" && top){ onF(wl, "box", trim, u, 0.2, 1.1, 1.9, 0.07); onF(wl, "box", K.glassD, u, 0.1, 0.8, 1.5, 0.09); onF(wl, "box", trim, u, 1.05, 0.6, 0.25, 0.12); onF(wl, "box", trim, u, 1.25, 0.3, 0.15, 0.13); }
            else win(wl, u, 0.15, sty === "wh" ? 1.1 : 0.85, 1.45, (q*7 + j*3 + s2*5 + (P.seed || 0)) % 4 === 0, sty === "row" ? K.greenD : 0); }
          if(sty === "club") [-1, 1].forEach(function(e){ onF(wl, "box", trim, e*(l/2 - 0.3), 0, 0.5, h, 0.2); });
          onF(wl, "box", trim, 0, h/2 - 0.15, l + 0.2, 0.25, 0.1); });
        st.piers.forEach(function(p){ kd(p, "ibox", sty === "wh" ? 0x6E3524 : tD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.12, h, 2*p.half[2] + 0.12); if(gr) kd(p, "box", K.stoneD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3); });
        y += h; }
      if(sty === "row"){ var at = gable(0, 0, y, hx, hz, P.rr || 2.6, NS, K.slate, K.slateD);
        [-1, 1].forEach(function(e){ kd(at, "box", tint, e*hx*0.45, y + 1.5, hz*0.55, 1.4, 1.4, 1.0); kd(at, "box", K.glassD, e*hx*0.45, y + 1.5, hz*0.55 + 0.52, 0.8, 0.9, 0.04); kd(at, "prism", K.slateD, e*hx*0.45, y + 2.5, hz*0.55, 1.6, 0.7, 1.2, 0, Math.PI/2, 0); });
        kd(at, "box", tD, hx*0.6, y + 3.2, 0, 0.8, 1.6, 0.8); }
      else { var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, K.slate); rf.tint = K.slate;
        var cH = sty === "wh" ? 1.1 : 0.7; kd(rf, "box", trim, 0, y + 0.2, 0, 2*hx + (sty === "wh" ? 1.4 : 0.8), 0.6, 2*hz + (sty === "wh" ? 1.4 : 0.8));
        [[0, hz], [0, -hz], [hx, 0], [-hx, 0]].forEach(function(c){ var X = c[0] !== 0; kd(rf, "box", tD, c[0]*0.98, y + 0.9, c[1]*0.98, X ? 0.3 : 2*hx, cH, X ? 2*hz : 0.3); });
        if(sty === "wh"){ [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(c){ kd(rf, "box", trim, c[0]*(hx + 0.4), y - 0.4, c[1]*(hz + 0.4), 0.5, 0.9, 0.5); }); kd(rf, "box", tD, -hx*0.4, y + 1.7, -hz*0.3, 2.2, 2.2, 2.0); }
        if(sty === "club"){ kd(rf, "prism", trim, 0, y + 1.6, hz - 0.1, 4.0, 1.2, 0.4, 0, 0, 0); }
        if(sty === "corner"){ kd(rf, "box", trim, 0, y + 1.3, hz - 0.1, 2*hx, 0.25, 0.3); kd(rf, "box", K.iron, hx*0.4, y + 1.0, -hz*0.2, 1.2, 0.8, 1.2); }
        if(sty === "deco"){ kd(rf, "box", tD, 0, y + 1.6, 0, 2*hx*0.7, 1.4, 2*hz*0.7); kd(rf, "box", trim, 0, y + 2.35, 0, 2*hx*0.7 + 0.2, 0.2, 2*hz*0.7 + 0.2);
          kd(rf, "box", tD, 0, y + 3.0, 0, 2*hx*0.4, 1.2, 2*hz*0.4); kd(rf, "box", trim, 0, y + 3.65, 0, 2*hx*0.4 + 0.2, 0.2, 2*hz*0.4 + 0.2);
          if(P.chim) [-1, 1].forEach(function(e){ kd(rf, "cyl", 0xE9E1CF, e*hx*0.5, y + 1.0 + P.chim/2, -hz*0.55, 1.6, P.chim, 1.6); kd(rf, "cyl", 0x4A4F5C, e*hx*0.5, y + 1.1 + P.chim, -hz*0.55, 1.8, 0.4, 1.8); }); } }
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };
  })();

  // ---- lane A builders for slots 19/20 (Lead 10/12: slots 19 and 20 moved from lane B to lane A). laGothTower = a copy of lane B's
  //   wsbGothTower (09/12) so lane B edits never change these slots; P.spire / P.spireD = slate roof per the 19 ART-BRIEF.
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined" || typeof V5_PARTS === "undefined") return;
    var H = A1.h, kd = l6KdAdd, api = M14.api, kq = H.kq, bar = H.bar, mem = H.mem;
    var K = { wood:0xC58B55, woodD:0x8A5A33, white:0xF6F2EA, glassD:0x2E3A4A, lit:0xFFD27A, stone:0xCDBFA6, stoneD:0x8E877C, iron:0x3B4048,
      brick:0xB8452E, brickD:0x9C3A26, brickK:0x7E2E1F, brickL:0xC8613F, cream:0xF3E6CC, slate:0x4A4F5C, slateD:0x3A3E48, copper:0x6E9C9A, copperD:0x4F7F7C,
      oak:0x8A5A3C, oakD:0x5A3A24, water:0x3F7F86, waterL:0x5E9EA3, quay:0xCDBFA6, quayD:0xA89A82 };
    var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
    var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
    var PLAIN = { a1mdC:"mdC", a1mdB:"mdB", a1slab:"mdC" };
    var plain = function(n0){ for(var q = n0; q < blocks.length; q++){ var b = blocks[q], pk = PLAIN[b.key]; if(pk && MEMBERS[pk]){ b.key = pk; b.def = MEMBERS[pk]; b.hp = b.hp0 = MEMBERS[pk].hp; } } };
    function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
      kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
    var L2 = function(w){ return 2*Math.max(w.half[0], w.half[2]); };
    // a pointed-arch opening on a wall panel: cream surround, dark (or lit) pane, the pointed head (a prism turned into the wall plane)
    function parch(w, u, v, ww, hh, lit, trim){ var n = FN[w.a1face]; if(!n) return; var X = !!n[0], d = (X ? w.half[0] : w.half[2]);
      onF(w, "box", trim || K.cream, u, v, ww + 0.24, hh + 0.12, 0.07); onF(w, "box", lit ? K.lit : K.glassD, u, v, ww, hh, 0.09);
      var hd = ww*0.55, y = w.spawn.y + v + hh/2 + hd/2;
      [[trim || K.cream, ww + 0.24, hd + 0.12, 0.07], [lit ? K.lit : K.glassD, ww, hd, 0.09]].forEach(function(a){ var dd = d + a[3]/2;
        kd(w, "prism", a[0], w.spawn.x + (X ? n[0]*dd : u), y, w.spawn.z + (X ? u : n[1]*dd), a[3], a[2], a[1], 0, X ? 0 : Math.PI/2, 0); });
      onF(w, "ibox", trim || K.cream, u, v, 0.06, hh, 0.11); }
    V5_PARTS.laGothTower = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 5.0, SH = P.sh || 3.6, NS = P.ns || 13, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hx + 3, "base", {anchor:true}); kd(base, "box", K.quay, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hx + 2.6);
      if(P.canal){ var z0 = hx + 1.6, z1 = 43, wd0 = 5.2, wd1 = 8; kd(base, "box", K.quayD, 0, 0.02, (z0 + z1)/2, wd1 + 4.4, 0.05, z1 - z0);
        for(var c = 0; c < 6; c++){ var za = z0 + (z1 - z0)*c/6, zb = z0 + (z1 - z0)*(c + 1)/6, wc = wd0 + (wd1 - wd0)*(c + 0.5)/6;
          kd(base, "box", K.water, 0, 0.05, (za + zb)/2, wc, 0.04, zb - za + 0.02); kd(base, "box", K.waterL, 0, 0.075, (za + zb)/2, wc*0.35, 0.01, zb - za - 0.4);
          [-1, 1].forEach(function(e){ kd(base, "box", K.quay, e*(wc/2 + 0.35), 0.16, (za + zb)/2, 0.7, 0.3, zb - za + 0.02); if(c % 2 === 0) kd(base, "icyl", K.iron, e*(wc/2 + 0.55), 0.45, (za + zb)/2, 0.14, 0.5, 0.14); }); } }
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.8 : SH, top = s2 === NS - 1;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hx, nx:gr ? (P.gnx || 3) : 2, nz:gr ? (P.gnx || 3) : 2, pw:gr ? 1.2 : 1.2, mw:gr ? 1.1 : 1.0, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:K.brickK, td:K.brickD, tw:K.brick });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+";
          onF(wl, "box", P.tint || ((s2 + j) % 2 ? K.brick : K.brickL), 0, 0, l, h - 0.1, 0.03);
          if(gr){ if(fr && Math.abs(wl.spawn.x) < 1.5){ parch(wl, 0, -0.35, 1.9, h - 2.1, true); return; } parch(wl, 0, -0.2, 0.9, h - 2.4, false); return; }
          if(top - 1 === s2 - 1 && false) return;
          if(s2 === NS - 2 && P.clock){ onF(wl, "icyl", K.cream, 0, 0, 2.8, 2.8, 0.08); onF(wl, "icyl", K.white, 0, 0, 2.3, 2.3, 0.12); onF(wl, "ibox", K.iron, 0.35, 0.1, 0.8, 0.12, 0.16); onF(wl, "ibox", K.iron, 0, 0.45, 0.12, 1.0, 0.16); return; }
          if(s2 === NS - 2 && fr){ onF(wl, "icyl", K.cream, 0, 0, 2.6, 2.6, 0.08); onF(wl, "icyl", K.glassD, 0, 0, 2.0, 2.0, 0.12); onF(wl, "ibox", K.cream, 0, 0, 0.12, 2.0, 0.16); onF(wl, "ibox", K.cream, 0, 0, 2.0, 0.12, 0.16); return; }
          var n2 = Math.max(2, Math.round(l/2.4)); for(var q = 0; q < n2; q++){ var u = -l/2 + (q + 0.5)*l/n2; parch(wl, u - 0.38, -0.25, 0.55, 1.7, (q*5 + j*3 + s2*7) % 6 === 0); parch(wl, u + 0.38, -0.25, 0.55, 1.7, (q*3 + j*5 + s2*7) % 7 === 0); }
          if(s2 % 4 === 0) onF(wl, "box", K.cream, 0, h/2 - 0.15, l + 0.3, 0.32, 0.12); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.brickK, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.14, h, 2*p.half[2] + 0.14);
          if(gr) kd(p, "box", K.stoneD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4);
          else if(Math.abs(p.a1x) > hx - 1 && Math.abs(p.a1z) > hx - 1) kd(p, "ibox", K.brickK, p.spawn.x*1.04, y + h/2, p.spawn.z*1.04, 0.8, h, 0.8); });
        y += h; }
      // parapet, spire and pinnacles: decor on the roof member
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hx, NS, null, null, K.brickK); rf.tint = K.brickK;
      kd(rf, "box", K.cream, 0, y + 0.2, 0, 2*hx + 1.0, 0.45, 2*hx + 1.0);
      [[0, hx], [0, -hx], [hx, 0], [-hx, 0]].forEach(function(c){ var X = c[0] !== 0; kd(rf, "box", K.brickD, c[0]*0.97, y + 1.1, c[1]*0.97, X ? 0.4 : 2*hx, 1.2, X ? 2*hx : 0.4);
        for(var q = -2; q <= 2; q++) kd(rf, "box", K.brickD, X ? c[0]*0.97 : q*hx/2.6, y + 1.95, X ? q*hx/2.6 : c[1]*0.97, X ? 0.4 : 0.8, 0.5, X ? 0.8 : 0.4); });
      var sr = hx*0.82, SR = P.sr || 10; kd(rf, "box", (P.spireD||K.copperD), 0, y + 1.0, 0, 2*sr, 1.4, 2*sr); kd(rf, "box", (P.spireD||K.copperD), 0, y + 1.0, 0, 2*sr, 1.4, 2*sr, 0, Math.PI/4, 0);
      kd(rf, "cone", (P.spire||K.copper), 0, y + 1.7 + SR/2, 0, 2*sr, SR, 2*sr); for(var q2 = 1; q2 < 4; q2++){ var f2 = 1 - q2/4; kd(rf, "cone", (P.spireD||K.copperD), 0, y + 1.7 + SR*q2/4, 0, 2*sr*f2 + 0.1, 0.18, 2*sr*f2 + 0.1); }
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(rf, "prism", (P.spire||K.copper), f[0]*(sr - 0.2), y + 3.0, f[1]*(sr - 0.2), X ? 0.2 : 1.6, 1.8, X ? 1.6 : 0.2, 0, X ? Math.PI/2 : 0, 0);
        kd(rf, "box", K.cream, f[0]*(sr - 0.05), y + 2.4, f[1]*(sr - 0.05), X ? 0.12 : 1.0, 1.1, X ? 1.0 : 0.12); });
      kd(rf, "icyl", K.cream, 0, y + SR + 2.2, 0, 0.08, 1.8, 0.08); kd(rf, "ibush", K.cream, 0, y + SR + 1.8, 0, 0.4, 0.4, 0.4);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(c){ kd(rf, "box", K.brickK, c[0]*(hx - 0.3), y + 2.2, c[1]*(hx - 0.3), 0.9, 1.4, 0.9); kd(rf, "cone", (P.spire||K.copper), c[0]*(hx - 0.3), y + 4.0, c[1]*(hx - 0.3), 1.0, 2.6, 1.0); });
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { gtower:{ members:blocks.length - n0, top:y + 0.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hx + 3 };
    };
    // ============================================================== 13 "Canal Warehouses" · W/E: the canal warehouses
    // A brick warehouse, P.ns storeys on 4 corner piers round P.hx x P.hz (long along the canal), brick walls, a deck per storey; a slate
    // roof with the ridge along z and a crow-stepped brick gable facing the camera (z+); pointed windows; cream bands every 3 storeys;
    // on the canal face (P.side: +1 = canal at x+) a column of oak loading doors with a hoist beam under the eaves; a copper pinnacle on
    // the outer gable corner. P.dark = the darker brick of the east row.
  })();
  // ---- end main/wslv-lane-a.js
