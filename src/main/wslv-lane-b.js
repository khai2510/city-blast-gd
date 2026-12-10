  // ---- main/wslv-lane-b.js (Level lane B, slots 13-24; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only lane B edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      // 13 · Canal Warehouses (CH12-20 B, LV/canal-warehouses): a Gothic brick warehouse tower at the head of a canal, two rows of
      // stepped-gable warehouses facing over the water. Lesson L2: drop the tall tower down the canal onto the rows.
      "Pier Pavilion":{"tnt":22,"L":{"name":"Canal Warehouses","tier":"N","hard":false,"hard7":null,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Drop the tall tower onto the low ones.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5,"pierTnt":3},"*":{"preset":"stiff","pierTnt":3}},"pad":{"dx":0,"dz":-5,"r":32},"sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1]]},"set":[{"id":"A","kind":"wsbGothTower","x":0,"z":-20,"hx":6,"ns":13,"canal":1},{"id":"B","kind":"wsbWharf","x":-9,"z":-5,"hx":3.5,"hz":5.5,"ns":6,"side":1,"seed":1},{"id":"C","kind":"wsbWharf","x":9,"z":-5,"hx":3.5,"hz":5.5,"ns":6,"side":-1,"seed":2,"dark":1},{"id":"D","kind":"wsbWharf","x":-16.5,"z":9,"hx":3.5,"hz":4.5,"ns":5,"side":1,"seed":3},{"id":"E","kind":"wsbWharf","x":16.5,"z":9,"hx":3.5,"hz":4.5,"ns":5,"side":-1,"seed":4,"dark":1},{"id":"F","kind":"wsbWharf","x":-26,"z":-14,"hx":3,"hz":4,"ns":5,"side":1,"seed":5,"office":1,"dark":1},{"id":"G","kind":"wsbWharf","x":26,"z":-14,"hx":3,"hz":4,"ns":5,"side":-1,"seed":6,"office":1}]},
      // 14 · Crescent Row (CH12-20 B, LV/crescent-row; bigger-pad W2, Lead 10/12): a Georgian crescent of buff-brick terrace houses round an oval lawn,
      // the centre house a portico clock tower. Lesson L1 + chain: tip the tower sideways and the touching houses go down the row.
      // 15 · Bell Tower Hall (CH12-20 A, LV/bell-tower-hall): a red-brick town hall, its bell tower rising from the back range, two
      // stepped-gable wings round a paved court; the blue school (blue unlock) sits in the court. Relief, lesson L7: tip it sideways.
      "Fire Station":{"tnt":22,"L":{"name":"Bell Tower Hall","tier":"R","hard":false,"hard7":null,"tanks":[],"yaw":0,"tip":"","ftip":"Tip it sideways. Keep the blue safe.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5,"pierTnt":3},"*":{"preset":"stiff","pierTnt":3}},"pad":{"dx":0,"dz":-3,"r":29},"keeps":[{"kind":"keep6","x":0,"z":6,"floors":1,"cx":5,"cz":3,"name":"the school","role":"school","fixType":"school"}],"keep":{"name":"the school","sides":[],"type":"school","role":"school","full":1},"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1]],"hint":"","lesson":null,"bot":null},"set":[{"id":"A","kind":"wsbGothTower","x":0,"z":-14,"hx":3.5,"ns":13,"sr":6,"clock":1},{"id":"B","kind":"wsbWharf","x":-9.4,"z":-14,"hx":4.2,"hz":3,"ns":5,"office":1,"seed":1},{"id":"C","kind":"wsbWharf","x":9.4,"z":-14,"hx":4.2,"hz":3,"ns":5,"office":1,"seed":2},{"id":"D","kind":"wsbWharf","x":-16.5,"z":-12,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"dark":1,"seed":3},{"id":"E","kind":"wsbWharf","x":16.5,"z":-12,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"dark":1,"seed":4},{"id":"F","kind":"wsbWharf","x":-16.5,"z":-2,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"seed":5},{"id":"G","kind":"wsbWharf","x":16.5,"z":-2,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"seed":6},{"id":"H","kind":"wsbWharf","x":-22,"z":9,"hx":2.5,"hz":2.5,"ns":4,"office":1,"dark":1,"seed":7},{"id":"I","kind":"wsbWharf","x":22,"z":9,"hx":2.5,"hz":2.5,"ns":4,"office":1,"dark":1,"seed":8}]},
      // 16 · Station Hotel (CH12-20 A, LV/station-hotel): polychrome brick station, clock tower between two hotel blocks, a glass-vault
      // train shed behind-right, a goods hall behind the tower. Camera turn unlocks here. Lesson L1: turn round, tip the tower over the back.
      "Doorstop Corner":{"tnt":22,"L":{"name":"Station Hotel","tier":"N","hard":false,"hard7":null,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Turn the view. Tip it over the back.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5,"pierTnt":3},"*":{"preset":"stiff","pierTnt":3}},"pad":{"dx":2,"dz":-2,"r":31},"sol":[["tnt","A:z-",0,0],["tnt","A:z-",0,1],["tnt","A:z-",0,0],["tnt","A:z-",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","D:x+",0,0],["tnt","D:x+",0,1]]},"set":[{"id":"A","kind":"wsbStation","type":1,"x":-6,"z":4,"hx":3.5,"hz":3.5,"ns":12,"sh":3.7,"kind2":"tower"},{"id":"B","kind":"wsbStation","x":-16.5,"z":4,"hx":5.5,"hz":4.5,"gnz":3,"ns":6,"seed":1},{"id":"C","kind":"wsbStation","x":4.5,"z":4,"hx":5.5,"hz":4.5,"gnz":3,"ns":6,"seed":2},{"id":"D","kind":"wsbStation","x":19,"z":-4,"hx":6,"hz":8,"ns":3,"seed":3,"kind2":"shed"},{"id":"E","kind":"wsbStation","x":-6,"z":-13,"hx":5,"hz":4.5,"gnz":3,"ns":4,"seed":4},{"id":"F","kind":"wsbStation","x":24,"z":10,"hx":4,"hz":4,"gnx":3,"gnz":3,"ns":4,"seed":5}]},
      // 17 · Guild Square (CH12-20 B, LV/guild-square): a square ringed by narrow guild houses in muted colours, a cream town-hall tower at
      // the head, a blue house at the front-right corner. Peak of the 13-17 run before the Hard 18. Lesson L7: tip the right row away from it.
      "Bathhouse":{"tnt":22,"L":{"name":"Guild Square","tier":"N","hard":false,"hard7":null,"tanks":[],"yaw":0,"tip":"","ftip":"Tip each house away from the blue.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5,"pierTnt":3},"*":{"preset":"stiff","pierTnt":3}},"pad":{"dx":0,"dz":-2,"r":26},"keeps":[{"kind":"keep6","x":9,"z":13,"floors":1,"cx":3,"cz":3,"name":"the hospital","role":"hospital","fixType":"hospital"}],"keep":{"name":"the hospital","sides":[],"type":"hospital","role":"hospital","full":1},"sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","G:x+",0,0],["tnt","G:x+",0,1],["tnt","E:x+",0,0],["tnt","E:x+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1]],"hint":"","lesson":null,"bot":null},"set":[{"id":"A","kind":"wsbGothTower","x":0,"z":-14,"hx":4,"ns":13,"sr":8,"clock":1,"tint":14933195,"tintL":13616819},{"id":"B","kind":"wsbWharf","x":-8.2,"z":-13,"hx":3.5,"hz":3,"ns":5,"nohoist":1,"seed":1,"tint":12076334},{"id":"C","kind":"wsbWharf","x":8.2,"z":-13,"hx":3.5,"hz":3,"ns":5,"nohoist":1,"seed":2,"tint":13214826},{"id":"D","kind":"wsbWharf","x":-15,"z":-4,"hx":3,"hz":3.5,"ns":5,"nohoist":1,"seed":3,"tint":9411194},{"id":"E","kind":"wsbWharf","x":15,"z":-4,"hx":3,"hz":3.5,"ns":5,"nohoist":1,"seed":4,"tint":10507835},{"id":"F","kind":"wsbWharf","x":-19,"z":6,"hx":3,"hz":3.5,"ns":4,"nohoist":1,"seed":5,"tint":13208158},{"id":"G","kind":"wsbWharf","x":19,"z":6,"hx":3,"hz":3.5,"ns":4,"nohoist":1,"seed":6,"tint":12076334}]},
      // 18 · Watch Keep (Mac H2, Hard, keep untouched): no per-level yaw (CAM-ONE); TNT 34 (Lead 10/12: near-misses, wins on the 2nd try).
      "Watch Keep":{"tnt":34,"L":{"yaw":0,"layer7":{"keys":["hrc"],"n":2},"ftip":"Two legs side by side. Drop it on stone."},"parts":{"G":{"hx":4}}},
      "Old Tock Row":{"tnt":22,"L":{"name":"Crescent Row","tier":"N","hard":false,"hard7":null,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Tip the tower sideways into the row.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5,"pierTnt":3},"*":{"preset":"stiff","pierTnt":3}},"pad":{"dx":0,"dz":-5,"r":32},"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","G:z+",0,0],["tnt","G:z+",0,1]]},"set":[{"id":"A","kind":"wsbCrescentTower","x":0,"z":-14,"hx":4.5,"ns":12,"lawn":19},{"id":"B","kind":"wsbTerrace","x":-9.5,"z":-11.5,"hx":3,"hz":3.5,"ns":5,"seed":1},{"id":"C","kind":"wsbTerrace","x":9.5,"z":-11.5,"hx":3,"hz":3.5,"ns":5,"seed":2},{"id":"D","kind":"wsbTerrace","x":-18.25,"z":-6.5,"hx":3.75,"hz":3.5,"ns":5,"seed":3,"dark":1},{"id":"E","kind":"wsbTerrace","x":18.25,"z":-6.5,"hx":3.75,"hz":3.5,"ns":5,"seed":4,"dark":1},{"id":"F","kind":"wsbTerrace","x":-25.6,"z":0.5,"hx":1.6,"hz":3.5,"ns":4,"seed":5,"dark":1,"end":-1},{"id":"G","kind":"wsbTerrace","x":25.6,"z":0.5,"hx":1.6,"hz":3.5,"ns":4,"seed":6,"dark":1,"end":1},{"id":"H","kind":"wsbTerrace","x":-20,"z":12,"hx":3,"hz":3.5,"ns":4,"seed":7},{"id":"I","kind":"wsbTerrace","x":20,"z":12,"hx":3,"hz":3.5,"ns":4,"seed":8}]},
    };
    // 52 Twin Hoppers (moved from Level, Lead 10/12; hero kept): the bin lands about one tower length from the legs, so the houses stand
    // that far out in front, where they no longer hide the front legs; the front legs (the ones a player sees) drop each bin on its house.
    // Live (Lead 10/12). Lane D's entries must go in the same merge (lane D loads after lane B).
    L["Twin Hoppers"] = {"tnt":14,"parts":{"A":{"x":-8,"z":-12},"B":{"x":8,"z":-12},"C":{"ns":1,"x":-8,"z":8,"hx":4.6,"hz":4.2},"D":{"ns":1,"x":8,"z":8,"hx":4.6,"hz":4.2}},"L":{"pad":{"dx":0,"dz":1,"r":22},"drop7":{"keys":["hard7e"],"fall":1.5,"armor":0.9},"base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"B":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"*":"weak"},"ftip":"Drop each bin onto the house in front.","sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1]]}};
    // 15 revisit (Lead 10/12, Level Art: the school's clock cupola hid the tower's middle foot; perf: 508 bodies): the hospital-type blue
    // building (flat roof, small stair hut) in the same place, gate lodges H/I dropped. Perf fallback, only with ?wip=1 (Lead 10/12: merged L15 stays live).
    if(/[?&]wip=1/.test(location.search)) L["Fire Station"] = {"tnt":22,"L":{"name":"Bell Tower Hall","tier":"R","hard":false,"hard7":null,"tanks":[],"yaw":0,"tip":"","ftip":"Tip it sideways. Keep the blue safe.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5,"pierTnt":3},"*":{"preset":"stiff","pierTnt":3}},"pad":{"dx":0,"dz":-3,"r":29},"keeps":[{"kind":"keep6","x":0,"z":6,"floors":1,"cx":5,"cz":3,"name":"the hospital","role":"hospital","fixType":"hospital"}],"keep":{"name":"the hospital","sides":[],"type":"hospital","role":"hospital","full":1},"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1]],"hint":"","lesson":null,"bot":null},"set":[{"id":"A","kind":"wsbGothTower","x":0,"z":-14,"hx":3.5,"ns":13,"sr":6,"clock":1},{"id":"B","kind":"wsbWharf","x":-9.4,"z":-14,"hx":4.2,"hz":3,"ns":5,"office":1,"seed":1},{"id":"C","kind":"wsbWharf","x":9.4,"z":-14,"hx":4.2,"hz":3,"ns":5,"office":1,"seed":2},{"id":"D","kind":"wsbWharf","x":-16.5,"z":-12,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"dark":1,"seed":3},{"id":"E","kind":"wsbWharf","x":16.5,"z":-12,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"dark":1,"seed":4},{"id":"F","kind":"wsbWharf","x":-16.5,"z":-2,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"seed":5},{"id":"G","kind":"wsbWharf","x":16.5,"z":-2,"hx":3,"hz":3.75,"ns":5,"nohoist":1,"seed":6}]};
    // work in progress: off unless ?wip=1, so a merge of ws-lv-b never ships them (as lanes C/D, Lead 09/12)
    var WIP = [];
    if(!/[?&]wip=1/.test(location.search)) WIP.forEach(function(k){ delete L[k]; });
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
    // L10 Fire Lookout r2 (Lead 10/12: default; ?l10live=1 shows lane A's previous layout): lane A's entry, TNT stays 11; bin D moved out from behind the
    // tower into its fall line (3,-7) (r1); front house C moved so the tower's legs show at the opening view (r2). Tower untouched,
    // yaw stays 0 (CAM-ONE). r1 (TNT 12) measured too easy: LV/fire-lookout/LANE-B-MEASURE.md.
    if(!/[?&]l10live=1/.test(location.search) && W["Monorail Station"]){ var e10 = JSON.parse(JSON.stringify(W["Monorail Station"]));
      (e10.set||[]).forEach(function(p){ if(p.id === "D"){ p.x = 3; p.z = -7; } if(p.id === "C"){ p.x = -1; p.z = 16; } }); W["Monorail Station"] = e10; }
    // L5 Red Barn option a (Lead 10/12, waits on Khai, ?wip=1 only): lane A's entry with the 4 silos rearranged 2 front / 2 back so they
    // stop hiding each other and the barn's legs show. Silo sizes, barn, TNT and rules unchanged; yaw 0 (CAM-ONE).
    if(/[?&]wip=1/.test(location.search) && W["Shot Tower"]){ var e5 = JSON.parse(JSON.stringify(W["Shot Tower"]));
      var P5 = {"B":[-3,-12],"C":[13,-12],"E":[5,6],"F":[20,4]}; (e5.set||[]).forEach(function(p){ if(P5[p.id]){ p.x = P5[p.id][0]; p.z = P5[p.id][1]; } }); W["Shot Tower"] = e5; }
    // L8 Coaling Tower r3 (Lead 10/12, ?wip=1 only): tier H measured too easy (first try 2/3). L8's live entry is lane D's merge:1 entry
    // (TNT 8, B moved), and lane D loads after lane B, so under ?wip=1 only this key gets a getter that returns lane D's entry with
    // lane B's change on top (wslv.js reads the lane entries after all lanes load). Hero unchanged, no yaw. Off ?wip=1 nothing is touched.
    if(/[?&]wip=1/.test(location.search)){ var l8 = W["Airfield Tower"];
      Object.defineProperty(W, "Airfield Tower", { enumerable:true, configurable:true, set:function(v){ l8 = v; },
        get:function(){ if(!l8) return l8; var e = JSON.parse(JSON.stringify(l8)); e.tnt = 7; return e; } }); }
    // L10 Fire Lookout (Lead 10/12): loss line names only what the opening view shows; text only, lane A's layout untouched.
    if(W["Monorail Station"] && W["Monorail Station"].L) W["Monorail Station"].L.ftip = "Blow one side's legs to tip the tower.";
  })();
  // Lane B builders (CH12-20, brick stage). Helper header copied from wslv-hero.js; structure = real members of the slot's ladder
  // material (no new member key: D-blast-NONEW), everything seen on them is decor riding on a member.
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
    // a slate roof with the ridge along z over a hx x hz box: one light roof member, two slopes, eaves; returns the member
    function gableZ(cx, cz, y, hx, hz, r, fl, col, colD){
      var at = mem("g7roofL", cx, y + 0.3, cz, 2*hx, 0.6, 2*hz, fl, null, null, col); at.tint = col; var yt = y + 0.6, sl = Math.atan2(r, hx);
      [-1, 1].forEach(function(s){ kq(at, "box", s > 0 ? col : colD, cx + s*hx/2, yt + r/2, cz, Math.hypot(hx, r) + 0.45, 0.24, 2*hz + 0.5, 0, 0, -s*sl);
        for(var q = 1; q < 4; q++) kq(at, "ibox", colD, cx + s*hx*(1 - q/4), yt + r*q/4 + 0.13, cz, 0.12, 0.06, 2*hz + 0.52, 0, 0, -s*sl); });
      kd(at, "box", colD, cx, yt + r + 0.04, cz, 0.4, 0.3, 2*hz + 0.6);
      return at; }
    // a stepped (crow-stepped) brick gable on the z face s of a roof: n steps up to the ridge, a cream coping on each step, a copper finial
    function stepGable(at, cx, cz, yt, hx, r, s, col, n){ n = n || 5; var z = cz + s*0.1;
      for(var q = 0; q < n; q++){ var w = 2*hx*(1 - q/(n + 0.6)) + 0.3, h = r/n + 0.35, y = yt + q*r/n + h/2;
        kd(at, "box", col, cx, y, z, w, h, 0.5); kd(at, "box", K.cream, cx, y + h/2 + 0.04, z, w + 0.16, 0.12, 0.62); }
      kd(at, "box", K.cream, cx, yt + r*0.45, z + s*0.28, 0.9, 1.2, 0.06); kd(at, "box", K.glassD, cx, yt + r*0.45, z + s*0.3, 0.6, 0.9, 0.06);
      kd(at, "cone", K.copper, cx, yt + r + 1.3, z, 0.7, 1.6, 0.7); }

    // ============================================================== 13 "Canal Warehouses" · T: the Gothic warehouse tower (brief CH12-20 B)
    // A late-19th-century north-European brick warehouse tower (inspired, not a copy): a tall ground storey on 8 brick piers round a
    // 10 m square (5 m apart: one TNT one pier; two side by side gone -> it tips that way), P.ns storeys of 4 corner piers + brick walls
    // + a deck, cream stone bands every 4 storeys (three shaft sections), twin pointed windows, a rose window near the top on the canal
    // face, dark corner buttresses, a big pointed gate on the canal axis, a parapet, an eight-sided copper spire and 4 corner pinnacles.
    // P.canal: the canal (decor on the tower's base slab, nothing physical): quays and water from the tower foot to the pad edge.
    V5_PARTS.wsbGothTower = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 5.0, SH = P.sh || 3.6, NS = P.ns || 13, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hx + 3, "base", {anchor:true}); kd(base, "box", K.quay, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hx + 2.6);
      if(P.canal){ var z0 = hx + 1.6, z1 = 43, wd0 = 5.2, wd1 = 8; kd(base, "box", K.quayD, 0, 0.02, (z0 + z1)/2, wd1 + 4.4, 0.05, z1 - z0);
        for(var c = 0; c < 6; c++){ var za = z0 + (z1 - z0)*c/6, zb = z0 + (z1 - z0)*(c + 1)/6, wc = wd0 + (wd1 - wd0)*(c + 0.5)/6;
          kd(base, "box", K.water, 0, 0.05, (za + zb)/2, wc, 0.04, zb - za + 0.02); kd(base, "box", K.waterL, 0, 0.075, (za + zb)/2, wc*0.35, 0.01, zb - za - 0.4);
          [-1, 1].forEach(function(e){ kd(base, "box", K.quay, e*(wc/2 + 0.35), 0.16, (za + zb)/2, 0.7, 0.3, zb - za + 0.02); if(c % 2 === 0) kd(base, "icyl", K.iron, e*(wc/2 + 0.55), 0.45, (za + zb)/2, 0.14, 0.5, 0.14); }); } }
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.8 : SH, top = s2 === NS - 1;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hx, nx:gr ? 3 : 2, nz:gr ? 3 : 2, pw:gr ? 1.2 : 1.2, mw:gr ? 1.1 : 1.0, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:K.brickK, td:K.brickD, tw:K.brick });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+";
          onF(wl, "box", P.tint || ((s2 + j) % 2 ? K.brick : K.brickL), 0, 0, l, h - 0.1, 0.03);
          if(gr){ if(fr && Math.abs(wl.spawn.x) < 1.5){ parch(wl, 0, -0.35, 1.9, h - 2.1, true); return; } parch(wl, 0, -0.2, 0.9, h - 2.4, false); return; }
          if(top - 1 === s2 - 1 && false) return;
          if(s2 === NS - 2 && P.clock){ onF(wl, "icyl", K.cream, 0, 0, 2.8, 2.8, 0.08); onF(wl, "icyl", K.white, 0, 0, 2.3, 2.3, 0.12); onF(wl, "ibox", K.iron, 0.35, 0.1, 0.8, 0.12, 0.16); onF(wl, "ibox", K.iron, 0, 0.45, 0.12, 1.0, 0.16); return; }
          if(s2 === NS - 2 && fr){ onF(wl, "icyl", K.cream, 0, 0, 2.6, 2.6, 0.08); onF(wl, "icyl", K.glassD, 0, 0, 2.0, 2.0, 0.12); onF(wl, "ibox", K.cream, 0, 0, 0.12, 2.0, 0.16); onF(wl, "ibox", K.cream, 0, 0, 2.0, 0.12, 0.16); return; }
          var n2 = Math.max(2, Math.round(l/2.4)); for(var q = 0; q < n2; q++){ var u = -l/2 + (q + 0.5)*l/n2; parch(wl, u - 0.38, -0.25, 0.55, 1.7, (q*5 + j*3 + s2*7) % 6 === 0); parch(wl, u + 0.38, -0.25, 0.55, 1.7, (q*3 + j*5 + s2*7) % 7 === 0); }
          if(s2 % 4 === 0) onF(wl, "box", K.cream, 0, h/2 - 0.15, l + 0.3, 0.32, 0.12); });
        // P.bridge (x gap to the twin tower) and P.bridgeAt (storey): a two-storey brick gallery to the twin, decor riding on this tower's piers
        if(P.bridge && s2 === P.bridgeAt){ var bp = st.piers.filter(function(p){ return p.a1x*P.bridge > 0; })[0], bl = Math.abs(P.bridge) - 2*hx, bx = Math.sign(P.bridge)*(hx + bl/2);
          if(bp){ kd(bp, "box", K.brickD, bx, y + h, 0, bl + 0.4, 2*h, 4.2); kd(bp, "box", K.slate, bx, y + 2*h + 0.5, 0, bl + 0.8, 1.0, 4.8); for(var gq = 0; gq < 3; gq++){ var gx = bx - bl/2 + (gq + 0.5)*bl/3; [1, -1].forEach(function(e){ kd(bp, "box", K.cream, gx, y + h, e*2.15, 0.9, 2.2, 0.08); kd(bp, "box", K.glassD, gx, y + h, e*2.2, 0.6, 1.8, 0.06); }); } } }
        st.piers.forEach(function(p){ kd(p, "ibox", K.brickK, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.14, h, 2*p.half[2] + 0.14);
          if(gr) kd(p, "box", K.stoneD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4);
          else if(Math.abs(p.a1x) > hx - 1 && Math.abs(p.a1z) > hx - 1) kd(p, "ibox", K.brickK, p.spawn.x*1.04, y + h/2, p.spawn.z*1.04, 0.8, h, 0.8); });
        y += h; }
      // parapet, spire and pinnacles: decor on the roof member
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hx, NS, null, null, K.brickK); rf.tint = K.brickK;
      kd(rf, "box", K.cream, 0, y + 0.2, 0, 2*hx + 1.0, 0.45, 2*hx + 1.0);
      [[0, hx], [0, -hx], [hx, 0], [-hx, 0]].forEach(function(c){ var X = c[0] !== 0; kd(rf, "box", K.brickD, c[0]*0.97, y + 1.1, c[1]*0.97, X ? 0.4 : 2*hx, 1.2, X ? 2*hx : 0.4);
        for(var q = -2; q <= 2; q++) kd(rf, "box", K.brickD, X ? c[0]*0.97 : q*hx/2.6, y + 1.95, X ? q*hx/2.6 : c[1]*0.97, X ? 0.4 : 0.8, 0.5, X ? 0.8 : 0.4); });
      var sr = hx*0.82, SR = P.sr || 10; kd(rf, "box", K.copperD, 0, y + 1.0, 0, 2*sr, 1.4, 2*sr); kd(rf, "box", K.copperD, 0, y + 1.0, 0, 2*sr, 1.4, 2*sr, 0, Math.PI/4, 0);
      kd(rf, "cone", P.spire || K.copper, 0, y + 1.7 + SR/2, 0, 2*sr, SR, 2*sr); for(var q2 = 1; q2 < 4; q2++){ var f2 = 1 - q2/4; kd(rf, "cone", K.copperD, 0, y + 1.7 + SR*q2/4, 0, 2*sr*f2 + 0.1, 0.18, 2*sr*f2 + 0.1); }
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(rf, "prism", K.copper, f[0]*(sr - 0.2), y + 3.0, f[1]*(sr - 0.2), X ? 0.2 : 1.6, 1.8, X ? 1.6 : 0.2, 0, X ? Math.PI/2 : 0, 0);
        kd(rf, "box", K.cream, f[0]*(sr - 0.05), y + 2.4, f[1]*(sr - 0.05), X ? 0.12 : 1.0, 1.1, X ? 1.0 : 0.12); });
      kd(rf, "icyl", K.cream, 0, y + SR + 2.2, 0, 0.08, 1.8, 0.08); kd(rf, "ibush", K.cream, 0, y + SR + 1.8, 0, 0.4, 0.4, 0.4);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(c){ kd(rf, "box", K.brickK, c[0]*(hx - 0.3), y + 2.2, c[1]*(hx - 0.3), 0.9, 1.4, 0.9); kd(rf, "cone", K.copper, c[0]*(hx - 0.3), y + 4.0, c[1]*(hx - 0.3), 1.0, 2.6, 1.0); });
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { gtower:{ members:blocks.length - n0, top:y + 0.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hx + 3 };
    };
    // ============================================================== 13 "Canal Warehouses" · W/E: the canal warehouses
    // A brick warehouse, P.ns storeys on 4 corner piers round P.hx x P.hz (long along the canal), brick walls, a deck per storey; a slate
    // roof with the ridge along z and a crow-stepped brick gable facing the camera (z+); pointed windows; cream bands every 3 storeys;
    // on the canal face (P.side: +1 = canal at x+) a column of oak loading doors with a hoist beam under the eaves; a copper pinnacle on
    // the outer gable corner. P.dark = the darker brick of the east row.
    V5_PARTS.wsbWharf = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 3.5, hz = P.hz || 5.5, SH = P.sh || 3.6, NS = P.ns || 5, y = 0, sd = P.side || 1;
      var br = P.tint || (P.dark ? K.brickD : K.brick), brL = P.tintL || (P.tint ? P.tint : (P.dark ? K.brick : K.brickL)), cf = sd > 0 ? "x+" : "x-";
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", K.quay, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.8 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:2, nz:gr ? 3 : 2, pw:1.1, mw:1.0, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:K.brickK, td:K.brickD, tw:br });
        st.walls.forEach(function(wl, j){ var l = L2(wl), cn = wl.a1face === cf, fr = wl.a1face === "z+";
          onF(wl, "box", (s2 + j) % 2 ? br : brL, 0, 0, l, h - 0.1, 0.03);
          if(gr && fr){ parch(wl, 0, -0.3, 2.2, h - 1.9, false, K.cream); onF(wl, "box", K.oakD, 0, -0.6, 1.9, h - 2.4, 0.11); onF(wl, "ibox", K.oak, 0, -0.6, 0.08, h - 2.4, 0.13); return; }
          if(cn && !gr && !P.office && !P.nohoist && Math.abs(wl.spawn.z) < hz*0.6){ onF(wl, "box", K.cream, 0, 0, 1.9, h - 0.5, 0.07); onF(wl, "box", K.oak, 0, -0.1, 1.5, h - 1.0, 0.11);
            onF(wl, "ibox", K.oakD, 0, -0.1, 1.5, 0.1, 0.13); onF(wl, "ibox", K.oakD, 0, -0.1, 0.08, h - 1.0, 0.13); return; }
          var n2 = Math.max(1, Math.round(l/2.0)); for(var q = 0; q < n2; q++){ var u = -l/2 + (q + 0.5)*l/n2; parch(wl, u, -0.2, 0.75, gr ? h - 2.6 : 1.7, (q*7 + j*3 + s2*5 + (P.seed || 0)) % 5 === 0); }
          if(s2 % 3 === 0 && !gr) onF(wl, "box", K.cream, 0, -h/2 + 0.12, l + 0.2, 0.22, 0.1); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.brickK, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.1, h, 2*p.half[2] + 0.1); if(gr) kd(p, "box", K.stoneD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3); });
        y += h; }
      var r = hx*1.25, at = gableZ(0, 0, y, hx, hz, r, NS, K.slate, K.slateD), yt = y + 0.6;
      if(P.office){ [-1, 1].forEach(function(e){ kd(at, "prism", br, 0, yt + r/2, e*(hz - 0.06), 2*hx, r, 0.14, 0, Math.PI/2, 0); kd(at, "box", K.brickK, e*hx*0.45, yt + r*0.7, e*hz*0.55, 0.8, r + 1.2, 0.8); kd(at, "box", K.cream, e*hx*0.45, yt + r*1.2 + 0.7, e*hz*0.55, 1.0, 0.2, 1.0); });
        kd(at, "icyl", K.cream, 0, yt + r*0.42, hz + 0.05, 1.3, 1.3, 0.1); kd(at, "icyl", K.white, 0, yt + r*0.42, hz + 0.1, 1.0, 1.0, 0.1); kd(at, "ibox", K.ink || K.iron, 0, yt + r*0.42 + 0.2, hz + 0.16, 0.06, 0.45, 0.04);
        window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { office:{ members:blocks.length - n0, top:y + 0.6 } }); plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 }; }
      stepGable(at, 0, hz, yt, hx, r, 1, br, 5); stepGable(at, 0, -hz, yt, hx, r, -1, br, 5);
      // the hoist beam and its wheel housing under the canal-side eave, the outer-corner copper pinnacle
      if(!P.nohoist) kd(at, "box", K.oakD, sd*(hx + 0.9), yt - 0.2, 0, 1.8, 0.35, 0.35); if(!P.nohoist){ kd(at, "box", K.oak, sd*(hx + 0.5), yt + 0.6, 0, 1.0, 1.4, 1.4); kd(at, "icyl", K.iron, sd*(hx + 1.7), yt - 1.6, 0, 0.04, 2.6, 0.04); }
      kd(at, "box", K.brickK, -sd*(hx - 0.2), yt + 0.4, hz - 0.2, 0.7, 1.4, 0.7); kd(at, "cone", K.copper, -sd*(hx - 0.2), yt + 2.1, hz - 0.2, 0.8, 2.0, 0.8);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { wharf:{ members:blocks.length - n0, top:y + 0.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };

    // ============================================================== 14 "Crescent Row" (brief CH12-20 B, LV/crescent-row)
    // Georgian crescent (late 18th / early 19th c., inspired, not a copy): buff-brick terrace houses stepping round an oval lawn, the
    // centre house a clock tower. Colours from the brief: buff brick, cream stucco ground floor, slate mansards, black doors and railings.
    var G = { buff:0xD2A86E, buffD:0xC99B60, buffK:0xA97E48, stucco:0xE9E1CF, stuccoD:0xCFC6B3, slate:0x4F5A68, slateD:0x3B4450, ink:0x2B2F36,
      glass:0x3B4A66, lit:0xFFD27A, chim:0xA0503A, dome:0x5B6470, lant:0xF3EEE4, lawn:0x7FA65A, lawnD:0x6C9449, path:0xE2D3B0 };
    // a sash window with a white frame and glazing bars on a wall panel
    function sash(w, u, v, ww, hh, lit){ onF(w, "box", G.stucco, u, v, ww + 0.22, hh + 0.22, 0.07); onF(w, "box", lit ? G.lit : G.glass, u, v, ww, hh, 0.09);
      onF(w, "ibox", K.white, u, v, 0.05, hh, 0.11); onF(w, "ibox", K.white, u, v + hh*0.17, ww, 0.05, 0.11); onF(w, "ibox", K.white, u, v - hh*0.17, ww, 0.05, 0.11); onF(w, "box", G.stuccoD, u, v - hh/2 - 0.1, ww + 0.36, 0.1, 0.16); }
    // a mansard on a roof member: four steep slate slopes to a flat top, dormers on the front and back, a red chimney stack per end
    function mansard(at, hx, hz, y, mh, nd, chim){ var ins = 1.0, sl = Math.atan2(mh, ins);
      [[0, 1], [0, -1]].forEach(function(f){ kq(at, "box", G.slate, 0, y + mh/2, f[1]*(hz - ins/2), 2*hx + 0.2, Math.hypot(mh, ins) + 0.1, 0.22, 0, f[1]*(Math.PI/2 - sl), 0); });
      [[1, 0], [-1, 0]].forEach(function(f){ kq(at, "box", G.slateD, f[0]*(hx - ins/2), y + mh/2, 0, 0.22, Math.hypot(mh, ins) + 0.1, 2*hz + 0.2, 0, 0, -f[0]*(Math.PI/2 - sl)); });
      kd(at, "box", G.slateD, 0, y + mh, 0, 2*(hx - ins) + 0.2, 0.2, 2*(hz - ins) + 0.2); kd(at, "box", G.stucco, 0, y + 0.05, 0, 2*hx + 0.5, 0.35, 2*hz + 0.5);
      [1, -1].forEach(function(s){ for(var q = 0; q < nd; q++){ var u = -hx + (q + 0.5)*2*hx/nd; kd(at, "box", G.slateD, u, y + mh*0.45, s*(hz - ins*0.45), 1.1, 1.4, 0.8); kd(at, "box", G.glass, u, y + mh*0.45, s*(hz - ins*0.45 + 0.41), 0.7, 0.9, 0.04); kd(at, "box", K.white, u, y + mh*0.45 + 0.75, s*(hz - ins*0.45), 1.25, 0.14, 0.95); } });
      if(chim) [-1, 1].forEach(function(e){ kd(at, "box", G.chim, e*(hx - 0.6), y + mh + 0.8, 0, 0.9, 1.8, 1.8); kd(at, "box", G.stuccoD, e*(hx - 0.6), y + mh + 1.75, 0, 1.0, 0.15, 1.9); [-0.5, 0, 0.5].forEach(function(o){ kd(at, "icyl", G.chim, e*(hx - 0.6), y + mh + 2.0, o, 0.2, 0.4, 0.2); }); }); }
    // T: the clock tower house. Ground storey on 4 corner piers round P.hx (9 m: a TNT takes one pier; two on one side gone -> it tips
    // that way), a stucco base storey with a 4-column portico and pediment (decor on the front piers / walls), buff-brick shaft storeys with
    // tall sashes and stucco bands, the clock storey (4 plain faces, no numbers), then a slate dome and a white lantern (decor on the roof).
    // P.lawn: the oval lawn and gravel path in front (ground decor on the base slab).
    V5_PARTS.wsbCrescentTower = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 4.5, SH = P.sh || 3.7, NS = P.ns || 12, y = 0, PH = 3;   // PH: portico storeys
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hx + 3, "base", {anchor:true}); kd(base, "box", G.path, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hx + 2.6);
      if(P.lawn){ var lz = P.lawn; for(var q = 0; q < 9; q++){ var a = -1 + (q + 0.5)*2/9, w = 2*11*Math.sqrt(1 - a*a); kd(base, "box", G.path, 0, 0.035, lz + a*8, w + 2.4, 0.05, 16/9 + 0.02); kd(base, "box", q % 2 ? G.lawn : G.lawnD, 0, 0.06, lz + a*7, Math.max(1, w*0.86), 0.05, 14/9 + 0.02); }
        kd(base, "box", G.path, 0, 0.04, (lz + hx + 1.5)/2 + 1, 2.2, 0.05, lz - hx - 1.5); }
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.8 : SH, por = s2 < PH, ck = s2 === NS - 1;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hx, nx:gr && P.gnx ? P.gnx : 2, nz:gr && P.gnx ? P.gnx : 2, pw:1.2, mw:1.0, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:por ? G.stuccoD : G.buffK, td:G.buffK, tw:por ? G.stucco : G.buff });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+";
          onF(wl, "box", por ? (s2 === 0 ? G.stucco : G.stuccoD) : ((s2 + j) % 2 ? G.buff : G.buffD), 0, 0, l, h - 0.1, 0.03);
          if(s2 === 0) for(var r = 0; r < 3; r++) onF(wl, "ibox", G.stuccoD, 0, -h/2 + 0.9 + r*1.1, l, 0.06, 0.05);   // rusticated stucco
          if(ck){ onF(wl, "icyl", G.stucco, 0, 0, 2.9, 2.9, 0.1); onF(wl, "icyl", K.white, 0, 0, 2.5, 2.5, 0.14); onF(wl, "ibox", G.ink, 0.35, 0.1, 0.9, 0.12, 0.18); onF(wl, "ibox", G.ink, 0, 0.5, 0.12, 1.1, 0.18); return; }
          if(gr && fr){ onF(wl, "box", G.stuccoD, 0, -0.4, 2.4, h - 1.6, 0.07); onF(wl, "box", G.ink, 0, -0.6, 1.8, h - 2.2, 0.1); onF(wl, "icyl", G.glass, 0, h/2 - 1.35, 1.8, 1.0, 0.1); return; }
          var n2 = Math.max(2, Math.round(l/2.4)); for(var q = 0; q < n2; q++) sash(wl, -l/2 + (q + 0.5)*l/n2, 0, 0.9, h - 1.5, (q*5 + j*3 + s2*7) % 6 === 0);
          if(s2 === PH || s2 % 4 === 3) onF(wl, "box", G.stucco, 0, -h/2 + 0.1, l + 0.3, 0.3, 0.12); });
        st.piers.forEach(function(p){ kd(p, "ibox", por ? G.stuccoD : G.buffK, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.1, h, 2*p.half[2] + 0.1);
          if(gr) kd(p, "box", G.stuccoD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4);
          if(p.a1z > 0){ // the portico: two giant columns per front pier, the entablature, and (on the first front pier) the pediment, all over PH storeys
            if(s2 === 0) [-1, 1].forEach(function(e){ var cx = p.spawn.x*0.5 + e*hx*0.2*Math.sign(p.spawn.x); kd(p, "cyl", K.white, cx, (PH*SH + 0.8)/2, hx + 1.3, 0.8, PH*SH + 0.8 - 1.2, 0.8); kd(p, "box", G.stucco, cx, 0.3, hx + 1.3, 1.1, 0.6, 1.1); kd(p, "box", G.stucco, cx, PH*SH + 0.8 - 0.75, hx + 1.3, 1.1, 0.4, 1.1); });
            if(s2 === PH - 1 && p.spawn.x < 0){ kd(p, "box", G.stucco, 0, y + h - 0.3, hx + 1.3, 2*hx - 0.6, 0.8, 1.6); kd(p, "prism", G.stucco, 0, y + h + 1.1, hx + 1.3, 2*hx - 0.4, 2.0, 1.6, 0, Math.PI/2, 0); kd(p, "icyl", G.stuccoD, 0, y + h + 0.9, hx + 2.12, 1.0, 1.0, 0.06); } } });
        y += h; }
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hx, NS, null, null, G.slate); rf.tint = G.slate;
      kd(rf, "box", G.stucco, 0, y + 0.35, 0, 2*hx + 0.8, 0.5, 2*hx + 0.8);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(c){ kd(rf, "ibush", G.stucco, c[0]*(hx - 0.2), y + 1.0, c[1]*(hx - 0.2), 0.6, 0.8, 0.6); });
      var dr = hx*0.8; kd(rf, "cyl", G.stucco, 0, y + 1.3, 0, 2*dr, 1.6, 2*dr); kd(rf, "bush", G.dome, 0, y + 2.1, 0, 2*dr, 2*dr*0.75, 2*dr);
      kd(rf, "cyl", G.lant, 0, y + 2.1 + dr*0.75 + 0.6, 0, 1.4, 1.6, 1.4); kd(rf, "cone", G.dome, 0, y + 2.1 + dr*0.75 + 1.8, 0, 1.6, 1.0, 1.6); kd(rf, "ibush", K.white, 0, y + 2.1 + dr*0.75 + 2.5, 0, 0.35, 0.35, 0.35);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { ctower:{ members:blocks.length - n0, top:y + 0.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hx + 3 };
    };
    // W/E: a Georgian terrace house of the crescent. P.ns storeys on 4 corner piers round P.hx x P.hz, buff brick (P.dark = a shade
    // deeper), a rusticated stucco ground storey with a black door under a fanlight, sash windows, an iron balcony on the first floor, a
    // slate mansard with dormers and red chimney stacks. P.end: the crescent's end house: a tall round-headed window on its outer side face.
    V5_PARTS.wsbTerrace = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 3, hz = P.hz || 3.5, SH = P.sh || 3.6, NS = P.ns || 6, y = 0, bf = P.dark ? G.buffD : G.buff, bfL = P.dark ? G.buff : 0xDDB47C;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", G.path, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.6 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:gr && P.gnx ? P.gnx : 2, nz:gr && P.gnz ? P.gnz : 2, pw:1.0, mw:0.9, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:gr ? G.stuccoD : G.buffK, td:G.buffK, tw:gr ? G.stucco : bf });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+", side = wl.a1face === (P.end > 0 ? "x+" : "x-");
          onF(wl, "box", gr ? G.stucco : ((s2 + j) % 2 ? bf : bfL), 0, 0, l, h - 0.1, 0.03);
          if(gr){ for(var r = 0; r < 3; r++) onF(wl, "ibox", G.stuccoD, 0, -h/2 + 0.9 + r*1.0, l, 0.06, 0.05);
            if(fr){ var nd = l > 5.5 ? 2 : 1; for(var d = 0; d < nd; d++){ var u = nd > 1 ? (d ? 1.4 : -1.4) : 0; onF(wl, "box", G.ink, u, -0.55, 1.1, h - 2.0, 0.09); onF(wl, "icyl", G.glass, u, h/2 - 1.2, 1.1, 0.7, 0.09); onF(wl, "box", G.stuccoD, u, -h/2 + 0.12, 1.6, 0.24, 0.5); }
              if(nd === 1) [-1, 1].forEach(function(e){ sash(wl, e*l*0.32, 0.1, 0.8, 1.7, false); }); return; } }
          if(P.end && side && s2 >= 1 && s2 <= 2){ if(s2 === 1){ onF(wl, "box", G.stucco, 0, SH/2, 1.8, 2*SH - 0.6, 0.07); onF(wl, "box", G.glass, 0, SH/2 - 0.2, 1.4, 2*SH - 1.4, 0.09); onF(wl, "icyl", G.glass, 0, SH*1.5 - 0.7, 1.4, 1.4, 0.09); } return; }
          var n2 = Math.max(1, Math.round(l/2.1)); for(var q = 0; q < n2; q++) sash(wl, -l/2 + (q + 0.5)*l/n2, 0.1, 0.8, s2 === 1 ? 2.2 : 1.8, (q*7 + j*3 + s2*5 + (P.seed || 0)) % 5 === 0);
          if(s2 === 1 && fr){ onF(wl, "box", G.ink, 0, -h/2 + 0.15, l - 0.4, 0.1, 0.7); for(var b = -l/2 + 0.4; b <= l/2 - 0.3; b += 0.35) onF(wl, "ibox", G.ink, b, -h/2 + 0.6, 0.04, 0.8, 0.72); onF(wl, "ibox", G.ink, 0, -h/2 + 1.0, l - 0.4, 0.06, 0.75); }
          if(s2 === 1) onF(wl, "box", G.stucco, 0, -h/2 + 0.06, l + 0.2, 0.16, 0.1); });
        st.piers.forEach(function(p){ kd(p, "ibox", gr ? G.stuccoD : G.buffK, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.08, h, 2*p.half[2] + 0.08); if(gr) kd(p, "box", G.stuccoD, p.spawn.x, 0.3, p.spawn.z, 2*p.half[0] + 0.3, 0.6, 2*p.half[2] + 0.3); });
        y += h; }
      var at = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, G.slate); at.tint = G.slate; mansard(at, hx, hz, y + 0.6, 2.6, hx > 3.4 ? 3 : 2, true);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { terrace:{ members:blocks.length - n0, top:y + 0.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };

    // ============================================================== 16 "Station Hotel" (brief CH12-20 A, LV/station-hotel)
    // A Victorian polychrome brick railway station (inspired, not a copy: clock tower BETWEEN the two hotel blocks, ONE glass vault,
    // a low four-sided cap, no spire, no text): red brick with a yellow stone band every storey, stone arcaded ground floors.
    var S6 = { red:0xB8452E, redD:0x9C3A26, band:0xE2C58E, stone:0xE9DCC0, stoneD:0xC9BC9F, slate:0x4A4F5C, slateD:0x3A3E48, rib:0x5E6B7D, glass:0x9FC3D6, door:0x2B2F36, lit:0xFFD27A, win:0x34404E };
    function rarch(w, u, v, ww, hh, lit){ onF(w, "box", S6.stone, u, v, ww + 0.3, hh + 0.15, 0.07); onF(w, "box", lit ? S6.lit : S6.win, u, v, ww, hh, 0.09);
      onF(w, "icyl", S6.stone, u, v + hh/2, ww + 0.3, ww + 0.3, 0.07); onF(w, "icyl", lit ? S6.lit : S6.win, u, v + hh/2, ww, ww, 0.09); }
    // P.kind: "tower" (clock tower, P.ns storeys on 4 corner piers, through-arch at its foot, clock storey with a stone balcony, low
    // slate cap + parapet) · "hotel" (P.ns storeys, 3 piers on the long faces, stone arcaded ground floor, pointed windows, steep slate
    // roof with a row of chimneys) · "shed" (the train shed: P.ns tall storeys of brick arcade walls, open ends, a glass barrel vault
    // on steel-grey ribs as decor on the roof member) · "lodge" (a small station building: hipped slate roof, one chimney).
    V5_PARTS.wsbStation = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 4, hz = P.hz || 4, SH = P.sh || 3.6, NS = P.ns || 5, y = 0, kind = P.kind2 || "hotel";
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", S6.stoneD, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      var gnx = P.gnx || (hx >= 5 ? 3 : 2), gnz = P.gnz || (hz >= 5 ? 3 : 2);
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = (gr ? SH + 0.8 : SH) + (kind === "shed" ? 1.6 : 0), ck = kind === "tower" && s2 === NS - 1;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:gr ? gnx : 2, nz:gr ? gnz : 2, pw:1.1, mw:1.0, fl:s2, MT:MT, deck:"mdB", skin:kind === "shed" ? { "x+":"wall", "x-":"wall", def:"open" } : "wall", mat:"brick", wall:"bkw", dk:0.35, tp:S6.redD, td:S6.redD, tw:S6.red });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+";
          onF(wl, "box", gr && kind !== "shed" ? S6.stone : S6.red, 0, 0, l, h - 0.1, 0.03);
          if(!gr || kind === "shed") onF(wl, "box", S6.band, 0, h/2 - 0.3, l + 0.1, 0.32, 0.06);
          if(ck){ onF(wl, "icyl", S6.stone, 0, 0.2, 2.6, 2.6, 0.1); onF(wl, "icyl", K.white, 0, 0.2, 2.2, 2.2, 0.14); onF(wl, "ibox", S6.door, 0.3, 0.3, 0.8, 0.12, 0.18); onF(wl, "ibox", S6.door, 0, 0.6, 0.12, 1.0, 0.18); onF(wl, "box", S6.stone, 0, -h/2 + 0.2, l + 0.6, 0.3, 0.6); return; }
          if(kind === "shed"){ var na = Math.max(2, Math.round(l/3.2)); for(var q = 0; q < na; q++) rarch(wl, -l/2 + (q + 0.5)*l/na, -0.6, 1.9, h - 2.6, false); return; }
          if(gr){ if(kind === "tower" && fr){ rarch(wl, 0, -0.9, 2.6, h - 2.8, true); return; } var ng = Math.max(1, Math.round(l/2.6)); for(var q2 = 0; q2 < ng; q2++) rarch(wl, -l/2 + (q2 + 0.5)*l/ng, -0.5, 1.5, h - 2.6, (q2 + j) % 3 === 0); return; }
          var n2 = Math.max(1, Math.round(l/2.0)); for(var q3 = 0; q3 < n2; q3++) parch(wl, -l/2 + (q3 + 0.5)*l/n2, -0.2, 0.7, 1.6, (q3*7 + j*3 + s2*5 + (P.seed || 0)) % 5 === 0, S6.band); });
        st.piers.forEach(function(p){ kd(p, "ibox", S6.redD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.1, h, 2*p.half[2] + 0.1); if(gr) kd(p, "box", S6.stoneD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.35, 0.8, 2*p.half[2] + 0.35); });
        y += h; }
      var at = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, S6.slate); at.tint = S6.slate; var yt = y + 0.6;
      if(kind === "tower"){ kd(at, "box", S6.stone, 0, yt + 0.4, 0, 2*hx + 0.6, 0.8, 2*hx + 0.6); [-1, 1].forEach(function(s){ for(var q = -2; q <= 2; q++){ kd(at, "box", S6.stone, q*hx/2.5, yt + 1.2, s*hx, 0.5, 0.7, 0.3); kd(at, "box", S6.stone, s*hx, yt + 1.2, q*hx/2.5, 0.3, 0.7, 0.5); } });
        kd(at, "cone", S6.slate, 0, yt + 2.6, 0, 2*hx*1.15, 4.0, 2*hx*1.15, 0, Math.PI/4, 0); kd(at, "icyl", S6.rib, 0, yt + 5.2, 0, 0.08, 1.6, 0.08); }
      else if(kind === "shed"){ var R = hx; for(var q = 0; q < 10; q++){ var a0 = (q + 0.5)/10*Math.PI, x = -Math.cos(a0)*R, yy = yt + Math.sin(a0)*R*0.75;
          kq(at, "box", S6.glass, x, yy, 0, R*Math.PI/10 + 0.08, 0.14, 2*hz + 0.6, 0, 0, Math.atan2(Math.cos(a0)*0.75, Math.sin(a0))); }
        for(var rq = -2; rq <= 2; rq++) for(var q2 = 0; q2 < 10; q2++){ var a1 = (q2 + 0.5)/10*Math.PI; kq(at, "ibox", S6.rib, -Math.cos(a1)*R, yt + Math.sin(a1)*R*0.75 + 0.1, rq*hz/2.4, R*Math.PI/10 + 0.1, 0.22, 0.25, 0, 0, Math.atan2(Math.cos(a1)*0.75, Math.sin(a1))); }
        [-1, 1].forEach(function(s){ kd(at, "box", S6.red, 0, yt + R*0.37, s*(hz + 0.1), 2*hx, R*0.75, 0.2); kd(at, "icyl", S6.glass, 0, yt + R*0.3, s*(hz + 0.25), R*1.2, R*1.2, 0.08); }); }
      else if(kind === "lodge"){ kd(at, "cone", S6.slate, 0, yt + 1.6, 0, 2*Math.hypot(hx, hz)*0.95, 3.2, 2*Math.hypot(hx, hz)*0.95, 0, Math.PI/4, 0); kd(at, "box", S6.redD, hx*0.4, yt + 2.4, 0, 0.8, 2.4, 0.8); }
      else { var r = Math.min(hx, hz)*0.9, along = hx >= hz, sl = Math.atan2(r, along ? hz : hx);
        [-1, 1].forEach(function(s){ if(along) kq(at, "box", s > 0 ? S6.slate : S6.slateD, 0, yt + r/2, s*hz/2, 2*hx + 0.5, 0.24, Math.hypot(hz, r) + 0.4, 0, s*sl, 0); else kq(at, "box", s > 0 ? S6.slate : S6.slateD, s*hx/2, yt + r/2, 0, Math.hypot(hx, r) + 0.4, 0.24, 2*hz + 0.5, 0, 0, -s*sl);
          kd(at, "prism", S6.red, along ? s*(hx - 0.06) : 0, yt + r/2, along ? 0 : s*(hz - 0.06), along ? 0.14 : 2*hx, r, along ? 2*hz : 0.14, 0, along ? 0 : Math.PI/2, 0); });
        var nc = Math.max(2, Math.round((along ? hx : hz)/2)); for(var c = 0; c < nc; c++){ var u = -1 + (c + 0.5)*2/nc; kd(at, "box", S6.redD, along ? u*hx*0.85 : 0, yt + r + 0.6, along ? 0 : u*hz*0.85, 0.7, 1.6, 0.9); kd(at, "box", S6.band, along ? u*hx*0.85 : 0, yt + r + 1.45, along ? 0 : u*hz*0.85, 0.85, 0.15, 1.05); } }
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { station:{ members:blocks.length - n0, top:y + 0.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };
  })();
  // ---- end main/wslv-lane-b.js
