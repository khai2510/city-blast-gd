  // ---- main/wslv-lane-c.js (Level lane C, slots 25-36; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only lane C edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Lift Bridge":{"L":{"yaw":0,"keeps":[{"kind":"keep6","x":-9,"z":14,"floors":1,"cx":2,"cz":2,"name":"the school","role":"school","p2":{"site":[["pave",0,0.8,6,6.4],["path",0,4,0,8.4,1.8],["plant",-2.4,3.2],["lamp",2.4,3.2]]},"fixType":"hospital"},{"kind":"keep6","x":9,"z":14,"floors":1,"cx":2,"cz":2,"name":"the school","role":"school","p2":{"site":[["pave",0,0.8,6,6.4],["path",0,4,0,8.4,1.8],["plant",2.4,3.2],["lamp",-2.4,3.2]]},"fixType":"hospital"},{"kind":"keep6","x":-19.5,"z":0,"floors":2,"cx":2,"cz":2,"name":"the school","role":"school","p2":{"site":[["pave",0.6,0.6,5.6,6.4,14275262],["fence",-2.4,-2.6,-2.4,3.6],["tree",-0.6,4.2,0.8],["flag",2.6,3.4]]},"fixType":"school"},{"kind":"keep6","x":19.5,"z":0,"floors":2,"cx":2,"cz":2,"name":"the school","role":"school","p2":{"site":[["pave",-0.6,0.6,5.6,6.4],["bay",-0.6,4,4.4,2.2,1],["hedge",2.5,-2.6,2.5,3.6],["lamp",-3,3.4]]},"fixType":"hospital"}],"sol":[["tnt","A:x+",0,0],["tnt","A:x+",0,1],["tnt","B:x-",0,0],["tnt","B:x-",0,1],["tnt","F:z+",0,0],["tnt","C:z+",0,0]],"bot":{"hints":[["A","A:x+",1],["A","A:x+",1],["A","B:x-",1],["A","B:x-",1],["A","F:z+",1],["A","C:z+",1]]}},"parts":{"F":{"x":17,"z":-19,"tiers":[{"f":5,"cx":2,"cz":2,"mat":"conc","skin":"alt"}]},"C":{"x":-17,"z":-19,"tiers":[{"f":3,"cx":2,"cz":2,"mat":"brick","skin":"alt"}]}}},   // 30 SH (lane C, PARKED 09/12, Lead option c): look only: yaw 0 (CAM-ONE), the two front blues forward to z 14 (they hid the tower legs), F/C out from behind the towers to x +-17; TNT unchanged (6, Khai: TNT > 20 on kept-hero H/SH)
      "Tram Depot":{"tnt":21,"L":{"yaw":0,"hard7":null,"keeps":[],"tanks":[[-3.3,4.7],[-1.1,4.7],[1.1,4.7],[3.3,4.7]],"base":{"T":{"preset":"stiff-tip","reach":1.6},"*":"weak"},"pad":{"dx":0,"dz":1,"r":33},"sol":[["tnt","T:z+",0,0],["tnt","W:z+",0,0],["tnt","W:z+",0,1],["tnt","W:z+",0,2],["tnt","W:z+",0,3],["tnt","W:z+",0,4],["tnt","W:z+",0,5],["tnt","W:z+",0,6],["tnt","W:z+",0,7],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","E:z+",0,2],["tnt","E:z+",0,3],["tnt","E:z+",0,4],["tnt","E:z+",0,5],["tnt","E:z+",0,6],["tnt","E:z+",0,7]],"bot":{"hints":[["A","T:z+",1],["A","W:z+",1],["A","W:z+",1],["A","W:z+",1],["A","W:z+",1],["A","W:z+",1],["A","W:z+",1],["A","W:z+",1],["A","W:z+",1],["A","E:z+",1],["A","E:z+",1],["A","E:z+",1],["A","E:z+",1],["A","E:z+",1],["A","E:z+",1],["A","E:z+",1],["A","E:z+",1]]},"ftip":"One TNT by the red drums: a free blast."},"set":[{"id":"T","kind":"wsGateTower","x":0,"z":1,"hx":5.5,"hz":4.5,"gh":9,"ns":15},{"id":"W","kind":"wsSawShed","x":-18.6,"z":1,"hx":12.5,"hz":8,"ns":4,"nx":8,"sh":4.4},{"id":"E","kind":"wsSawShed","x":18.6,"z":1,"hx":12.5,"hz":8,"ns":4,"nx":8,"sh":4.4}]},   // 25 N teach drums (lane C r3 09/12, Level Art pick C): 63 m depot gate-tower over the tram lane, a row of 4 drums across the gate front (one TNT: it falls forward down the lane), two 25 m sawtooth brick sheds; TNT 11 -> 21
      "Dome Works":{"tnt":21,"L":{"yaw":0,"base":{"D":{"preset":"stiff","pierTnt":3},"E":{"preset":"stiff","pierTnt":3},"F":{"preset":"stiff","pierTnt":3},"G":{"preset":"stiff","pierTnt":3},"B":"stiff"},"sol":[["tnt","A:z+",0,0],["tnt","A:z+",0,1],["tnt","A:z+",0,2],["tnt","A:z+",0,3],["tnt","A:z+",0,4],["tnt","A:z+",0,5],["tnt","B:x+",0,0],["tnt","B:x+",0,1],["tnt","C:x-",0,0],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1],["tnt","G:z+",0,0],["tnt","G:z+",0,1]],"bot":{"hints":[["A","A:z+",1],["A","A:z+",1],["A","A:z+",1],["A","A:z+",1],["A","A:z+",1],["A","A:z+",1],["A","B:x+",1],["A","B:x+",1],["A","C:x-",1],["A","D:z+",1],["A","D:z+",1],["A","E:z+",1],["A","E:z+",1],["A","F:z+",1],["A","F:z+",1],["A","G:z+",1],["A","G:z+",1]]},"keeps":[{"kind":"keep6","x":0,"z":18,"floors":2,"cx":2,"cz":2,"fixType":"school","name":"the school","role":"school","p2":{"site":[["pave",0,1.2,7.4,8,14275262],["path",0,5.2,0,7.5,2.2],["fence",-3.7,-2.6,-3.7,5.2],["fence",3.7,-2.6,3.7,5.2],["flag",2.6,4.4],["bench",-2.4,4.4,1],["tree",-7.4,3.6,0.9],["tree",7.4,3.6,0.9]]}}],"tanks":[[14.8,0],[14.8,2],[-14.8,1],[5.6,16.4],[5.6,19.6],[-5.6,16.4],[-5.6,19.6]],"ftip":"Barrels by the blue building are a trap.","hint":"A:z+"},"add":[{"id":"D","kind":"mass","x":19,"z":-13,"tiers":[{"f":6,"cx":2,"cz":2,"mat":"conc","skin":"alt","g":"open"}],"roof":{"cap":1,"ac":2},"p2":{"style":"office","canopy":1,"hut":1},"bay":3.6,"colk":1.4,"st":0.35,"fh":4.0},{"id":"E","kind":"mass","x":-19,"z":-13,"tiers":[{"f":6,"cx":2,"cz":2,"mat":"conc","skin":"alt","g":"open"}],"roof":{"cap":1,"ac":2},"p2":{"style":"office","canopy":1,"hut":1,"sign":1},"bay":3.6,"colk":1.4,"st":0.35,"fh":4.0},{"id":"F","kind":"mass","x":26,"z":4,"tiers":[{"f":5,"cx":2,"cz":2,"mat":"conc","skin":"alt","g":"open"}],"roof":{"cap":1},"p2":{"style":"office","canopy":1,"hut":1,"mast":1},"bay":3.6,"colk":1.4,"st":0.35,"fh":4.0},{"id":"G","kind":"mass","x":-26,"z":4,"tiers":[{"f":5,"cx":2,"cz":2,"mat":"conc","skin":"alt","g":"open"}],"roof":{"cap":1},"p2":{"style":"office","canopy":1,"hut":1,"ac":2},"bay":3.6,"colk":1.4,"st":0.35,"fh":4.0}]},   // 28 H (lane C r4, PARKED 09/12): civic square: hall A (kept), offices B/C (outer barrels 2/1, B stiff), towers D/E x +-19, offices F/G x +-26; school forward (z 18), trap = barrels beside it; yaw 0; TNT 8 -> 21
    };
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
  })();
  // ---- lane C builders (copied helper header of wslv-hero.js; structure = ladder members, everything seen = decor on them; no new member key, D-blast-NONEW)
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined" || typeof V5_PARTS === "undefined") return;
    var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
    var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
    var PLAIN = { a1mdC:"mdC", a1mdB:"mdB", a1slab:"mdC" };
    var plain = function(n0){ for(var q = n0; q < blocks.length; q++){ var b = blocks[q], pk = PLAIN[b.key]; if(pk && MEMBERS[pk]){ b.key = pk; b.def = MEMBERS[pk]; b.hp = b.hp0 = MEMBERS[pk].hp; } } };
    function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
      kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
    var L2 = function(w){ return 2*Math.max(w.half[0], w.half[2]); };
    var C = { conc:0xCFCAC0, concD:0x9C978D, concL:0xE2DED4, frame:0x6E6A63, glass:0x6E97AD, lit:0xFFD98A, brick:0xB8452E, brickD:0x8C3524, brickL:0xC9603F,
      slate:0x4A4F5C, slateD:0x3A3E49, skylt:0x7FA3B5, stone:0xB9B2A6, stoneD:0x8E877C, white:0xF1ECE2, iron:0x3B4048 };
    // ============================================================== 25 "Tram Depot" (Level Art pick C, PICK-25.md): the depot office tower
    // bridging the tram lane: two concrete legs (each a front + back pier, P.lw wide) P.gh high under a transfer deck with an arch soffit,
    // then P.ns concrete office storeys (4 corner piers, concrete panels, a deck), dark corner frames, light floor ledges, ribbon windows,
    // a plant room on the flat roof. Lesson (barrels, slot 25): the red drums sit between the legs; one TNT by a drum fires it, it takes
    // the legs on its side and the tower tips that way.
    V5_PARTS.wsGateTower = function(P){
      var n0 = blocks.length, MT = api.mat("concrete"), hx = P.hx || 5.5, hz = P.hz || 4.5, GH = P.gh || 9, SH = P.sh || 3.6, NS = P.ns || 15, lw = P.lw || 1.6, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      kd(base, "box", 0x5E5A57, 0, 0.07, 0, 2*hx - 2*lw - 0.4, 0.04, 2*hz + 2.6); [-1, 1].forEach(function(s){ kd(base, "box", C.iron, s*0.72, 0.1, 0, 0.12, 0.06, 2*hz + 2.6); });   // the tram track through the gate
      var g = H.boxSt({ y0:0, h:GH, hx:hx, hz:hz, nx:2, nz:2, pw:lw, mw:lw, fl:0, MT:MT, deck:"mdC", skin:"open", mat:"concrete", tp:C.concD, td:C.conc, dk:0.9 });
      g.piers.forEach(function(p){ kd(p, "ibox", C.concD, p.spawn.x, GH/2, p.spawn.z, 2*p.half[0] + 0.1, GH - 0.9, 2*p.half[2] + 0.1); kd(p, "box", C.stoneD, p.spawn.x, 0.45, p.spawn.z, 2*p.half[0] + 0.4, 0.9, 2*p.half[2] + 0.4);
        kd(p, "box", C.concL, p.spawn.x, GH - 1.4, p.spawn.z, 2*p.half[0] + 0.3, 0.3, 2*p.half[2] + 0.3); });
      g.decks.forEach(function(d){ var w = hx - lw; for(var k = 0; k <= 6; k++){ var a = -1 + k/3, yy = GH - 0.9 - 1.6*(1 - a*a); kd(d, "box", C.conc, a*w*0.86, yy + 0.25, 0, 2*w/7 + 0.12, 0.5, 2*hz - 0.2); }
        kd(d, "box", C.concL, 0, GH - 0.45, hz + 0.05, 2*hx + 0.3, 0.9, 0.12); kd(d, "box", C.frame, 0, GH - 0.45, hz + 0.12, 2*hx - 2*lw - 1.2, 0.35, 0.06); });
      y = GH;
      for(var s = 1; s <= NS; s++){ var top = s === NS;
        var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hz, nx:2, nz:2, pw:1.1, mw:1.0, fl:s, MT:MT, deck:"mdC", skin:"wall", mat:"concrete", wall:"cpan", dk:0.35, tp:C.frame, td:C.concD, tw:C.conc });
        st.walls.forEach(function(wl, j){ var l = L2(wl); onF(wl, "box", (s + j) % 2 ? C.conc : C.concL, 0, 0, l, SH - 0.1, 0.03); onF(wl, "box", C.concL, 0, SH/2 - 0.2, l + 0.24, 0.26, 0.1);
          onF(wl, "box", C.frame, 0, 0.25, l - 0.5, 1.55, 0.06); var n = Math.max(2, Math.round(l/1.5)); for(var q = 0; q < n; q++){ var u = -l/2 + 0.25 + (q + 0.5)*(l - 0.5)/n; onF(wl, "box", (q*5 + s*3 + j) % 6 === 0 ? C.lit : C.glass, u, 0.25, (l - 0.5)/n - 0.18, 1.35, 0.08); }
          if(s % 5 === 0) onF(wl, "box", C.white, 0, -SH/2 + 0.5, l + 0.3, 0.3, 0.14); });
        st.piers.forEach(function(p){ kd(p, "ibox", C.frame, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.12, SH, 2*p.half[2] + 0.12); });
        y += SH; }
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS + 1, null, null, C.concD); rf.tint = C.concD;
      kd(rf, "box", C.concL, 0, y + 0.3, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8); [[0, hz], [0, -hz], [hx, 0], [-hx, 0]].forEach(function(c){ var X = c[0] !== 0; kd(rf, "box", C.conc, c[0]*0.97, y + 1.0, c[1]*0.97, X ? 0.3 : 2*hx, 0.8, X ? 2*hz : 0.3); });
      kd(rf, "box", C.concD, -hx*0.3, y + 2.0, -hz*0.25, 3.6, 2.8, 3.0); kd(rf, "box", C.frame, -hx*0.3, y + 3.5, -hz*0.25, 3.9, 0.25, 3.3); kd(rf, "box", C.iron, hx*0.45, y + 1.2, hz*0.3, 1.6, 1.0, 1.4);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { gate:{ members:blocks.length - n0, top:y + 3.6 } });
      plain(n0); if(P.bg) blocks.slice(n0).forEach(function(b){ if(!b.anchor) b.bg = P.bg; }); return { w:2*hx + 3, d:2*hz + 3 };
    };
    // ============================================================== 25 "Tram Depot" wings: a brick tram shed, P.ns storeys round P.hx x P.hz
    // (P.nx x 2 brick piers, brick walls, decks), tall arched bay doors on the front, a sawtooth roof (the roof member carries the slate
    // slopes and the glazed north lights as decor).
    V5_PARTS.wsSawShed = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 10, hz = P.hz || 7, SH = P.sh || 4.8, NS = P.ns || 3, nx = P.nx || 5, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      for(var s = 0; s < NS; s++){ var gr = s === 0, h = gr ? SH + 0.6 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:nx, nz:2, pw:1.1, mw:0.95, fl:s, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:C.brickD, td:C.brickD, tw:C.brick });
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+"; onF(wl, "box", (s + j) % 2 ? C.brick : C.brickL, 0, 0, l, h - 0.1, 0.03); onF(wl, "box", C.white, 0, h/2 - 0.2, l + 0.12, 0.22, 0.08);
          if(gr && fr){ onF(wl, "box", C.brickD, 0, -0.3, l - 0.6, h - 1.4, 0.05); onF(wl, "box", 0x4A3A30, 0, -0.5, l - 1.1, h - 1.9, 0.07); onF(wl, "box", C.white, 0, h/2 - 1.0, l - 0.5, 0.3, 0.09); return; }
          var n = Math.max(1, Math.round(l/1.8)); for(var q = 0; q < n; q++){ var u = -l/2 + (q + 0.5)*l/n; onF(wl, "box", C.white, u, 0.1, 0.95, 2.0, 0.06); onF(wl, "box", (q + s + j) % 5 === 0 ? C.lit : C.glass, u, 0.05, 0.7, 1.7, 0.08); } });
        st.piers.forEach(function(p){ kd(p, "ibox", C.brickD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.08, h, 2*p.half[2] + 0.08); if(gr) kd(p, "box", C.stoneD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3); });
        y += h; }
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, C.slate); rf.tint = C.slate; var nt = Math.max(3, Math.round(hz/1.6)), tw = 2*hz/nt, rh = P.rh || 2.0;
      for(var k = 0; k < nt; k++){ var z0 = -hz + k*tw, sl = Math.atan2(rh, tw);
        kd(rf, "box", C.slate, 0, y + 0.6 + rh/2, z0 + tw/2, 2*hx + 0.3, 0.18, Math.hypot(tw, rh), -sl, 0, 0);
        kd(rf, "box", C.skylt, 0, y + 0.6 + rh/2, z0 + 0.06, 2*hx + 0.2, rh, 0.1); kd(rf, "box", C.slateD, 0, y + 0.62 + rh, z0 + 0.12, 2*hx + 0.35, 0.16, 0.3); }
      [-1, 1].forEach(function(e){ kd(rf, "box", C.brickD, e*(hx - 0.1), y + 0.6 + rh/2, 0, 0.25, rh, 2*hz); });
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { saw:{ members:blocks.length - n0, top:y + 0.6 + rh } });
      plain(n0); if(P.bg) blocks.slice(n0).forEach(function(b){ if(!b.anchor) b.bg = P.bg; }); return { w:2*hx + 3, d:2*hz + 3 };
    };
  })();
  // ---- end main/wslv-lane-c.js
