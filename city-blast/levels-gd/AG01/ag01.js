  // ---- g7 AG01 "Bell Props" (Level D, 13/12, Khai: one hard level by HARD-LEVEL-TRAINING.md): KNOCK THE PROPS OUT FIRST.
  // A stone bell tower held by 4 flying buttresses. Existing rule load7 (L06) on a new relation: every tower member is tier 1, the
  // buttresses are tier 2 of the same group, so the tower shrugs off TNT while any buttress pier still stands (read at BLAST).
  // The 4 buttress piers are one ring: two neighbours gone = all props give way together. The tower's ground piers are the tier-1
  // tip rule: two neighbouring ground piers gone = the tower topples that way (onto a chapel or the lodge). Side chapels: the L32 tip rule.
  // No real site, no emblem; our proportions. Lives in levels-gd/AG01/ag01.js; appended to pipeline7/engine.js only to test.
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
    var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
    var K = { stone:0xCDBFA6, stoneL:0xE2D6BE, stoneD:0x9C8E76, slate:0x4F5A68, slateD:0x3B4450, bronze:0x9A6A32, lit:0xFFC46A,
      glass:0x5F7F96, red:0xA9452F, cream:0xF1E6CC, dark:0x3A3430, green:0x5E7F5A };
    var plain = function(n0, key){ for(var q = n0; q < blocks.length; q++){ var d = blocks[q]; if(/^(a1lite|a1mdC|mdeck)$/.test(d.key) && MEMBERS[key]){ d.key = key; d.def = MEMBERS[key]; d.hp = d.hp0 = MEMBERS[key].hp; } } };
    var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
    var ringOf = function(piers){ var cx = 0, cz = 0; piers.forEach(function(p){ cx += p.spawn.x; cz += p.spawn.z; }); cx /= piers.length; cz /= piers.length;
      var list = piers.slice().sort(function(a, b){ return Math.atan2(a.spawn.z - cz, a.spawn.x - cx) - Math.atan2(b.spawn.z - cz, b.spawn.x - cx); }), R = { list:list };
      list.forEach(function(p){ p.ld7p = 1; p.ld7ring = R; }); };
    var tag = function(n0, t, grp){ for(var q = n0; q < blocks.length; q++){ var b = blocks[q]; if(!b.anchor){ b.ld7 = t; b.ld7g = grp; } } };
    var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
    function onF(b, g, c, u, v, w, h, t){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + t/2;
      kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }

    // ---- g7belltower: P.hx half width (5.4), P.ns storeys (6) of P.sh (5.6 m), a belfry, a pyramid spire (roof member), 4 flying buttresses
    V5_PARTS.g7belltower = function(P){
      var n0 = blocks.length, hx = P.hx || 5.4, SH = P.sh || 5.6, NS = P.ns || 6, y = 0, s, grp = P.grp || "AG01", sts = [];
      addBlock(0, -0.25, 0, 2*hx + 22, 0.5, 2*hx + 22, "base", {anchor:true});
      for(s = 0; s < NS; s++){ var w = hx - (s >= 4 ? 0.5 : 0), ns0 = blocks.length;
        var st = H.boxSt({ y0:y, h:SH, hx:w, hz:w, nx:3, nz:3, pw:1.25, mw:1.1, fl:s, MT:{ pier:"rc", deck:"mdC" }, deck:"mdC", skin:(s === 0 && P.arcade) ? "open" : "wall", wall:"cpan", dk:0.4,
          tp:K.stoneD, td:K.stoneD, tw:s % 2 ? K.stone : K.stoneL }); sts.push(st);
        st.walls.forEach(function(wl, j){ onF(wl, "box", K.stoneD, 0, SH/2 - 0.5, 2*Math.max(wl.half[0], wl.half[2]) + 0.2, 0.22, 0.12);   // string course
          if(s > 0) onF(wl, "box", K.dark, 0, 0.3, 0.7, 1.8, 0.08); });   // slit windows
        if(P.sbg) bgSet(ns0, P.sbg + s);   // each storey its own bond group (P.sbg): stacked, so a tipped base throws the shaft over in pieces
        y += SH; }
      // belfry: 4 corner piers, open arches with the bell (decor on the deck), a clock face on the front
      var bw = hx - 0.9, BH = 5.2, bf = H.boxSt({ y0:y, h:BH, hx:bw, hz:bw, nx:2, nz:2, pw:1.3, mw:1.3, fl:NS, MT:{ pier:"rc", deck:"mdC" }, deck:"mdC", skin:"open", dk:0.45, tp:K.stoneL, td:K.stoneD });
      var bd = bf.decks[0]; kd(bd, "cone", K.bronze, 0, y + BH*0.5, 0, 2.6, 2.6, 2.6, Math.PI, 0, 0); kd(bd, "box", K.dark, 0, y + BH - 0.9, 0, 0.3, 1.0, 0.3);
      [[0, 1], [1, 0], [0, -1], [-1, 0]].forEach(function(f){ kd(bd, "box", K.stoneL, f[0]*(bw - 0.1), y + BH - 0.8, f[1]*(bw - 0.1), f[0] ? 0.4 : 2*bw - 2.6, 1.2, f[0] ? 2*bw - 2.6 : 0.4); });
      var cf = sts[NS - 1].walls.filter(function(wl){ return wl.a1face === "z+"; })[0]; if(cf){ onF(cf, "cyl", K.cream, 0, 0.2, 2.4, 2.4, 0.1); onF(cf, "box", K.dark, 0, 0.5, 0.12, 0.9, 0.12); }
      y += BH;
      // the spire: a real roof member (wwall), decor cone on it, a finial
      var sp = mem("wwall", 0, y + 0.5, 0, 2*bw, 1.0, 2*bw, NS + 1); sp.tint = K.slate;
      kd(sp, "cone", K.slate, 0, y + 1.0 + 5.0, 0, 2*bw + 0.6, 10.0, 2*bw + 0.6, 0, Math.PI/4, 0); kd(sp, "cone", K.slateD, 0, y + 1.0 + 1.0, 0, 2*bw + 1.2, 2.0, 2*bw + 1.2, 0, Math.PI/4, 0);
      kd(sp, "ibush", K.bronze, 0, y + 11.5, 0, 0.5, 0.5, 0.5); kd(sp, "icyl", K.bronze, 0, y + 12.6, 0, 0.08, 1.8, 0.08);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { ag01:{ top:y + 13.5 } });
      // the ground storey: the L32 tip rule (two neighbouring piers gone = the tower falls that way); its piers are tier-1 supports for load7
      // but their ring never crushes in place (done = 1), so the tower topples instead of sinking
      var TR = api.tip({ piers:sts[0].piers, skin:sts[0].walls, decks:sts[0].decks, hinge:2.5, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } });
      // once it tips (existing onTip hook): the piers on the falling side give way storey by storey upward, so the shaft folds over that way
      TR.onTip = function(m, fm){ var an = m*Math.PI/4, dx = Math.cos(an), dz = Math.sin(an), cx0 = sts[0].piers.reduce(function(a, q){ return a + q.spawn.x; }, 0)/sts[0].piers.length, cz0 = sts[0].piers.reduce(function(a, q){ return a + q.spawn.z; }, 0)/sts[0].piers.length;
        sts.slice(1).forEach(function(st, k){ later(0.35 + 0.22*k, function(){ var n = 0; st.piers.forEach(function(q){ if(!q.dead && ((q.spawn.x - cx0)*dx + (q.spawn.z - cz0)*dz) > -0.5){ fm(q, "crush"); n++; } }); try{ window.__blast.lv7.log.push("ag01 fold s" + (k + 1) + " " + n); }catch(e){} }); });
        try{ (window.__blast.lv7.log || []).push("ag01 tower tips " + m); }catch(e){} };
      plain(n0, "mdC"); tag(n0, 1, grp); ringOf(sts[0].piers); sts[0].piers[0].ld7ring.done = 1;
      // 4 flying buttresses on the diagonals: a stepped pier (2 members), a flyer (beam member) bonded to the tower at storey 2
      var bp = [], R = hx + (P.br || 5.0), ny = 2*SH;
      // P.props: prop positions as [dx, dz] unit directions (default the 4 diagonals); r3 puts them where the opening camera sees them
      (P.props || [[1, 1], [-1, 1], [1, -1], [-1, -1]]).forEach(function(c){ var m0 = blocks.length, k = Math.abs(c[0]) && Math.abs(c[1]) ? 0.72 : 1.0, px = c[0]*R*k, pz = c[1]*R*k;
        var p1 = mem("rc", px, ny/2, pz, 1.8, ny, 1.8, 0); p1.tint = K.stoneD; p1.a1x = px; p1.a1z = pz;   // one member, so no stub is left standing
        kd(p1, "box", K.stoneL, px, 0.4, pz, 2.2, 0.8, 2.2); kd(p1, "box", K.stone, px, ny*0.72, pz, 2.0, 0.3, 2.0); kd(p1, "cone", K.slateD, px, ny + 0.6, pz, 1.6, 1.2, 1.6, 0, Math.PI/4, 0);
        var ex = c[0]*(hx + 0.1), ez = c[1]*(hx + 0.1), fx = (px + ex)/2, fz = (pz + ez)/2, L = Math.hypot(px - ex, pz - ez) - 1.2;
        var fl = mem("rc", fx, ny - 1.2, fz, Math.max(1.2, Math.abs(px - ex) - 0.9), 0.8, Math.max(1.2, Math.abs(pz - ez) - 0.9), 1); fl.tint = K.stoneL;   // the flyer, an axis-aligned slab between pier and tower corner
        tag(m0, 2, grp); bp.push(p1); });
      ringOf(bp);
      if(P.bg && !P.sbg) bgSet(n0, P.bg);
      return { w:2*(R*0.72) + 4, d:2*(R*0.72) + 4 };
    };

    // ---- g7chapel: a side chapel (the shield / easy part): 3 storeys of RC posts with stone panels, a steep roof member, a bell-cote; L32 tip rule
    V5_PARTS.g7chapel = function(P){
      var n0 = blocks.length, hx = P.hx || 3.2, hz = P.hz || 5.4, y = 0, s, sts = [];
      addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true});
      for(s = 0; s < (P.ns || 2); s++){ var hh = s ? 4.4 : 5.0;
        var st = H.boxSt({ y0:y, h:hh, hx:hx, hz:hz, nx:2, nz:3, pw:1.0, mw:0.9, fl:s, MT:{ pier:"rc", deck:"mdC" }, deck:"mdC", skin:"wall", wall:"cpan", dk:0.4, tp:K.stoneD, td:K.stoneD, tw:s % 2 ? K.stone : K.stoneL }); sts.push(st);
        st.walls.forEach(function(wl){ if(s > 0) onF(wl, "box", K.glass, 0, 0.2, 0.9, 2.2, 0.08); onF(wl, "box", K.stoneD, 0, hh/2 - 0.45, 2*Math.max(wl.half[0], wl.half[2]), 0.18, 0.1); });
        if(s === 0) api.tip({ piers:st.piers, skin:st.walls, decks:st.decks, hinge:1.5, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } });
        y += hh; }
      var rf = mem("wwall", 0, y + 0.5, 0, 2*hx, 1.0, 2*hz, P.ns || 2); rf.tint = K.slate;
      kd(rf, "box", K.slate, -hx/2, y + 2.4, 0, hx*1.25, 0.3, 2*hz + 0.6, 0, 0, 0.9); kd(rf, "box", K.slate, hx/2, y + 2.4, 0, hx*1.25, 0.3, 2*hz + 0.6, 0, 0, -0.9);
      kd(rf, "box", K.stoneL, 0, y + 4.6, hz - 0.6, 1.2, 2.4, 1.0); kd(rf, "cone", K.slateD, 0, y + 6.4, hz - 0.6, 1.4, 1.4, 1.4, 0, Math.PI/4, 0);   // bell-cote
      plain(n0, "mdC"); if(P.bg) bgSet(n0, P.bg);
      return { w:2*hx + 3, d:2*hz + 3 };
    };

    // ---- g7lodge: the verger's lodge on the axis behind the tower (the easy finish; the tower comes down on it): 2 storeys, red tile roof
    V5_PARTS.g7lodge = function(P){
      var n0 = blocks.length, hx = P.hx || 4.0, hz = P.hz || 3.0, y = 0, s;
      addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true});
      for(s = 0; s < 2; s++){ var st = H.boxSt({ y0:y, h:4.2, hx:hx, hz:hz, nx:3, nz:2, pw:0.9, mw:0.8, fl:s, MT:{ pier:"rc", deck:"mdC" }, deck:"mdC", skin:"wall", wall:"cpan", dk:0.4, tp:K.stoneD, td:K.stoneD, tw:K.cream });
        st.walls.forEach(function(wl){ onF(wl, "box", K.green, 0, 0.1, 0.9, 1.4, 0.08); });
        if(s === 0) api.tip({ piers:st.piers, skin:st.walls, decks:st.decks, hinge:1.5, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } });
        y += 4.2; }
      var rf = mem("wwall", 0, y + 0.45, 0, 2*hx, 0.9, 2*hz, 2); rf.tint = K.red;
      kd(rf, "box", K.red, 0, y + 1.7, -hz/2, 2*hx + 0.6, 0.3, hz*1.25, 0.8, 0, 0); kd(rf, "box", K.red, 0, y + 1.7, hz/2, 2*hx + 0.6, 0.3, hz*1.25, -0.8, 0, 0);
      plain(n0, "mdC"); if(P.bg) bgSet(n0, P.bg);
      return { w:2*hx + 3, d:2*hz + 3 };
    };
  })();
