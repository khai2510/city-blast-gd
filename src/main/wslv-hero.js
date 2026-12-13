  // ---- main/wslv-hero.js (Level WS 04/12 evening, Khai: "invest in the look, premium, the levels must stand next to L32")
  //   New hero / side builders for slots 2-5, written the L32 way: every structural piece is a real member of the slot's own ladder
  //   material (no new member key: D-blast-NONEW), everything seen on it is decor riding on that member (it goes when the member goes).
  //   Mac's g7o builders are untouched; these are new kinds (ws*) that the slot's level data points at (wslv.js TUNE).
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
    // as engine.js: the blast-proof hero floors boxSt hands out go back to the plain ladder floors (E01 lesson)
    var PLAIN = { a1mdC:"mdC", a1mdB:"mdB", a1slab:"mdC" };
    var plain = function(n0){ for(var q = n0; q < blocks.length; q++){ var b = blocks[q], pk = PLAIN[b.key]; if(pk && MEMBERS[pk]){ b.key = pk; b.def = MEMBERS[pk]; b.hp = b.hp0 = MEMBERS[pk].hp; } } };
    function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
      kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
    var L2 = function(w){ return 2*Math.max(w.half[0], w.half[2]); };
    // a window on a wall panel: frame, pane (lit or dark), glazing bars, sill, optional shutters
    function win(w, u, v, ww, hh, lit, shut){ onF(w, "box", K.white, u, v, ww + 0.22, hh + 0.22, 0.07); onF(w, "box", lit ? K.lit : K.glassD, u, v, ww, hh, 0.09);
      onF(w, "ibox", K.white, u, v, 0.06, hh, 0.11); onF(w, "ibox", K.white, u, v, ww, 0.06, 0.11); onF(w, "box", K.woodD, u, v - hh/2 - 0.12, ww + 0.4, 0.1, 0.16);
      if(shut) [-1, 1].forEach(function(s){ onF(w, "box", shut, u + s*(ww/2 + 0.28), v, 0.42, hh + 0.1, 0.08); }); }
    // vertical boards on a wall panel (board-and-batten): alternate tints and thin battens
    function boards(w, c, cD){ var l = L2(w), hh = 2*w.half[1], n = Math.max(3, Math.round(l/0.55)); for(var q = 0; q < n; q++){ var u = -l/2 + (q + 0.5)*l/n; onF(w, "ibox", q % 2 ? c : cD, u, 0, l/n*0.9, hh, 0.04); if(q) onF(w, "ibox", K.woodD, u - l/n/2, 0, 0.07, hh, 0.06); } }
    // X-braces between two posts of a face (decor on each post: a brace goes with its post), plus a girt at mid height
    function xface(st, f, y, h, a, c, t){ var p1 = H.near(st.piers, f[0] ? f[0]*99 : -99, f[1] ? f[1]*99 : -99), p2 = H.near(st.piers, f[0] ? f[0]*99 : 99, f[1] ? f[1]*99 : 99);
      var X0 = f[0] ? f[0]*a : -a, Z0 = f[1] ? f[1]*a : -a, X1 = f[0] ? f[0]*a : a, Z1 = f[1] ? f[1]*a : a;
      bar(p1, c, X0, y + 0.5, Z0, X1, y + h - 0.7, Z1, t); bar(p2, c, X1, y + 0.5, Z1, X0, y + h - 0.7, Z0, t);
      kd(p1, "box", c, (X0 + X1)/2, y + h - 0.35, (Z0 + Z1)/2, f[0] ? t : 2*a, t*1.1, f[0] ? 2*a : t); }
    // a gabled roof body (member g7roofL, one TNT, breaks on landing) under shingle slopes, eave boards, gable ends, ridge; ridge along x
    function gable(cx, cz, y, hx, hz, r, fl, col, colD, tint){
      var at = mem("g7roofL", cx, y + 0.3, cz, 2*hx, 0.6, 2*hz, fl, null, null, tint || col); at.tint = tint || col; var yt = y + 0.6, sl = Math.atan2(r, hz);
      [-1, 1].forEach(function(s){ kq(at, "box", s > 0 ? col : colD, cx, yt + r/2, cz + s*hz/2, 2*hx + 0.7, 0.24, Math.hypot(hz, r) + 0.45, 0, s*sl, 0);
        for(var q = 1; q < 4; q++) kq(at, "ibox", colD, cx, yt + r*q/4 + 0.13, cz + s*hz*(1 - q/4), 2*hx + 0.72, 0.06, 0.12, 0, s*sl, 0);
        kd(at, "box", K.woodD, cx + s*(hx + 0.32), yt + r/2 - 0.1, cz, 0.1, 0.2, 2*hz + 0.6); });
      kd(at, "box", colD, cx, yt + r + 0.04, cz, 2*hx + 0.8, 0.3, 0.4);
      [-1, 1].forEach(function(s){ kd(at, "prism", tint || col, cx + s*(hx - 0.06), yt + r/2, cz, 0.14, r, 2*hz, 0, 0, 0); });
      return at; }

    // ============================================================== SLOT 2 "Pit Head": the timber headframe (wood only)
    // A 38 m four-legged timber headframe. Ground storey: 8 heavy posts round a 9 m square (the tip rule: two posts side by side gone ->
    // the frame tips that way), then four tapering trestle storeys of 4 posts, the enclosed head house (board walls), and the open sheave
    // deck with two 5 m winding wheels under a gabled hood. Decor: X-braces and girts on every face, iron straps, a zig-zag ladder with
    // landings, the shaft collar and a tub on rails, the ore chute, lamps, the two raking back-legs to the engine side, the beacon.
    V5_PARTS.wsHeadframe = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 5.6, GH = P.gh || 6.4, SH = P.sh || 5.4, NS = P.ns || 4, y = 0, s;
      var base = addBlock(0, -0.25, 0, 2*hx + 6, 0.5, 2*hx + 7, "base", {anchor:true});
      kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 5.6, 0.06, 2*hx + 6.6); kd(base, "box", K.stoneD, 0, 0.04, 0, 2*hx + 5.8, 0.04, 0.3); kd(base, "box", K.gravel, 0, 0.05, 0, 2*hx + 2.4, 0.04, 2*hx + 2.4);
      kd(base, "box", K.stone, 0, 0.18, 0, 3.4, 0.36, 3.4); kd(base, "box", K.ink, 0, 0.37, 0, 2.4, 0.04, 2.4);   // the shaft collar and mouth
      [-1, 1].forEach(function(e){ kd(base, "box", K.iron, e*0.55, 0.1, hx + 2.2, 0.12, 0.08, 4.4); });   // the rails out to the shed
      for(var q = 0; q < 7; q++) kd(base, "ibox", K.woodD, 0, 0.06, hx + 0.4 + q*0.6, 1.6, 0.06, 0.22);
      kd(base, "ibox", K.ironL, 0, 0.75, hx + 2.6, 1.3, 0.9, 1.9); kd(base, "ibox", K.coalD, 0, 1.25, hx + 2.6, 1.2, 0.2, 1.7);   // a tub of coal
      if(!P.nolegs){   // P.nolegs (Khai 13/12, L2): no heavy leg storey, the trestle stands on the base
        // ground storey: 8 heavy posts (3 x 3 lines), a plank deck; the lesson storey
        var g = H.boxSt({ y0:0, h:GH, hx:hx, hz:hx, nx:3, nz:3, pw:1.15, mw:1.05, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.42, tp:K.logD, td:K.plankD });
        g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.5, 0.7, 2*p.half[2] + 0.5); kd(p, "box", K.stoneD, p.spawn.x, 0.74, p.spawn.z, 2*p.half[0] + 0.3, 0.08, 2*p.half[2] + 0.3);
          for(var q = 0; q < 3; q++) kd(p, "ibox", K.iron, p.spawn.x, 1.6 + q*1.7, p.spawn.z, 2*p.half[0] + 0.06, 0.12, 2*p.half[2] + 0.06);   // iron straps
          kd(p, "ibox", K.wood, p.spawn.x, GH/2, p.spawn.z, 2*p.half[0] + 0.02, GH - 1.6, 0.1); });
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var a = hx - 0.5, ps = g.piers.filter(function(p){ return f[0] ? Math.sign(p.a1x) === f[0] && Math.abs(p.a1x) > hx - 1 : Math.sign(p.a1z) === f[1] && Math.abs(p.a1z) > hx - 1; });
          ps.sort(function(m, n){ return f[0] ? m.a1z - n.a1z : m.a1x - n.a1x; });
          for(var q = 0; q < ps.length - 1; q++){ var A = ps[q], B = ps[q + 1];   // a K-brace per bay, riding on its two posts
            bar(A, K.plank, A.a1x, 1.0, A.a1z, B.a1x, GH - 1.0, B.a1z, 0.28); bar(B, K.plank, B.a1x, 1.0, B.a1z, A.a1x, GH - 1.0, A.a1z, 0.28);
            kd(A, "box", K.woodD, (A.a1x + B.a1x)/2, GH*0.5, (A.a1z + B.a1z)/2, f[0] ? 0.26 : Math.abs(B.a1x - A.a1x), 0.3, f[0] ? Math.abs(B.a1z - A.a1z) : 0.26); } });
        api.tip({ piers:g.piers, skin:[], decks:g.decks, hinge:2.5, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } });
        var g0 = g.decks[0]; kd(g0, "box", K.plank, 0, GH - 0.1, 0, 2*hx + 0.5, 0.14, 2*hx + 0.5);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], c = hx + 0.2; kd(g0, "box", K.white, f[0]*c, GH + 1.0, f[1]*c, X ? 0.08 : 2*c, 0.1, X ? 2*c : 0.08); kd(g0, "box", K.white, f[0]*c, GH + 0.55, f[1]*c, X ? 0.06 : 2*c, 0.06, X ? 2*c : 0.06); });
        // the ore chute off the first landing, toward the front (decor on the deck)
        kq(g0, "box", K.plankD, 0, GH - 1.6, hx + 1.2, 1.4, 0.16, 3.0, 0, 0.55, 0); [-1, 1].forEach(function(e){ kq(g0, "box", K.woodD, e*0.72, GH - 1.4, hx + 1.2, 0.1, 0.5, 3.0, 0, 0.55, 0); });
        kd(g0, "lit", K.lit, hx - 0.6, GH - 0.9, hx + 0.2, 0.35, 0.35, 0.35);
      }
      y = P.nolegs ? 0 : GH;
      // the trestle: NS storeys of 4 posts, each a little narrower, X-braced on all four faces; the zig-zag ladder on the x+ face
      var sts = [], hs = hx - 0.5, tp = P.taper || 0.42;
      for(s = 0; s < NS; s++){ var w = hs - s*tp;
        var st = H.boxSt({ y0:y, h:SH, hx:w, hz:w, nx:2, nz:2, pw:0.95, mw:0.95, fl:s + 1, MT:MT, deck:"mdW", skin:"open", dk:0.34, tp:K.woodD, td:K.plankD }); sts.push(st);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(st, f, y, SH, w - 0.48, K.plank, 0.26); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.iron, p.spawn.x, y + 0.5, p.spawn.z, 2*p.half[0] + 0.06, 0.12, 2*p.half[2] + 0.06); kd(p, "ibox", K.woodL, p.spawn.x, y + SH/2, p.spawn.z, 0.08, SH - 0.8, 2*p.half[2] + 0.02); });
        var d = st.decks[0]; kd(d, "box", K.plank, 0, y + SH - 0.12, 0, 2*w + 0.5, 0.12, 2*w + 0.5);
        for(var q = 0; q < 6; q++){ var t = q/5, zz = (s % 2 ? 1 : -1)*(w*0.6 - t*w*1.2); kd(d, "ibox", K.woodL, w + 0.55, y + 0.4 + t*(SH - 0.9), zz, 0.9, 0.1, 0.7); }   // the stair flights
        kd(d, "box", K.woodD, w + 0.98, y + SH/2, 0, 0.08, SH - 0.4, 2*w);   // its rail
        if(s % 2 === 1) kd(d, "lit", K.lit, -w - 0.3, y + SH - 0.8, w - 0.3, 0.3, 0.3, 0.3);
        y += SH; }
      if(P.nolegs) api.tip({ piers:sts[0].piers, skin:[], decks:sts[0].decks, hinge:2.5, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } });   // the lesson storey is now the first trestle storey
      // the head house: board walls on 4 posts, a window per face, the hoist doors on the front
      var wH = hs - NS*tp + 0.2, HH = P.hh || 3.8, hh = H.boxSt({ y0:y, h:HH, hx:wH, hz:wH, nx:2, nz:2, pw:0.6, mw:0.6, fl:NS + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.headPaint });
      hh.walls.forEach(function(w, j){ boards(w, K.headPaint, K.headPaintD); onF(w, "box", K.white, 0, 0, L2(w) + 0.5, 0.12, 0.1, 0.0); onF(w, "box", K.woodD, 0, HH/2 - 0.45, L2(w) + 0.1, 0.16, 0.08); onF(w, "box", K.woodD, 0, -HH/2 + 0.35, L2(w) + 0.1, 0.16, 0.08);
        if(w.a1face === "z+"){ onF(w, "box", K.headPaintD, 0, -0.2, 1.5, 2.2, 0.1); onF(w, "ibox", K.headPaint, -0.38, -0.2, 0.66, 2.0, 0.12); onF(w, "ibox", K.headPaint, 0.38, -0.2, 0.66, 2.0, 0.12); }
        else win(w, 0, 0.3, 1.1, 1.0, j === 1, K.headPaintD); });
      kd(hh.decks[0], "lit", K.lit, 0, y + HH - 0.8, 0, 0.6, 0.3, 0.6);
      hh.piers.forEach(function(p){ kd(p, "box", K.white, p.spawn.x, y + HH/2, p.spawn.z, 2*p.half[0] + 0.1, HH, 2*p.half[2] + 0.1); });
      kd(hh.decks[0], "box", K.white, 0, y + HH - 0.12, 0, 2*wH + 0.9, 0.24, 2*wH + 0.9); kd(hh.decks[0], "box", K.woodD, 0, y - 0.15, 0, 2*wH + 1.5, 0.3, 2*wH + 1.5);
      y += HH;
      // the sheave deck: the two winding wheels side by side (decor), their bearings, the rail; a gabled hood over the wheels (roof member)
      var top = hh.decks[0], R = P.wr || 2.9;
      kd(top, "box", K.woodD, 0, y + 0.1, 0, 2*wH + 1.2, 0.2, 2*wH + 1.2);
      [-1, 1].forEach(function(e){ var wx = e*(R + 0.15), cy = y + R + 0.5;
        for(var q = 0; q < 24; q++){ var an = q*Math.PI/12, cr = R - 0.2; kq(top, "ibox", q % 2 ? K.headPaint : K.headPaintD, wx + Math.cos(an)*cr, cy + Math.sin(an)*cr, 0, 0.82, 0.42, 0.42, 0, 0, an + Math.PI/2);
          kq(top, "ibox", K.white, wx + Math.cos(an)*(cr - 0.34), cy + Math.sin(an)*(cr - 0.34), 0.06, 0.8, 0.1, 0.44, 0, 0, an + Math.PI/2); }
        kd(top, "cyl", K.iron, wx, cy, 0, 0.9, 0.9, 0.9, Math.PI/2, 0, 0); kd(top, "cyl", K.gold, wx, cy, 0.3, 0.45, 0.4, 0.45, Math.PI/2, 0, 0);
        for(var q = 0; q < 8; q++) kq(top, "ibox", K.headPaintD, wx, cy, 0.05, 0.16, 2*R - 0.6, 0.16, 0, 0, q*Math.PI/8);
        [-1, 1].forEach(function(z){ bar(top, K.woodD, wx + z*1.7, y + 0.2, -0.5, wx, cy, -0.3, 0.34); });   // the A-frame bearing posts
        });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], c = wH + 0.55; kd(top, "box", K.white, f[0]*c, y + 1.05, f[1]*c, X ? 0.08 : 2*c, 0.1, X ? 2*c : 0.08); kd(top, "box", K.white, f[0]*c, y + 0.6, f[1]*c, X ? 0.06 : 2*c, 0.06, X ? 2*c : 0.06); });
      bar(top, K.woodD, -2*R - 0.3, y + 2*R + 0.6, 0, 2*R + 0.3, y + 2*R + 0.6, 0, 0.3); kd(top, "icyl", K.iron, 0, y + 2*R + 1.2, 0, 0.06, 1.2, 0.06); kd(top, "lit", 0xFF5A4A, 0, y + 2*R + 1.9, 0, 0.3, 0.3, 0.3);
      // the two raking back-legs: from the head house down to the engine side (decor riding on the head house deck, as the rope)
      [-1, 1].forEach(function(e){ bar(top, K.wood, e*(wH - 0.2), y - 0.3, -wH + 0.2, e*(hx - 0.6), 1.5, -hx - 6.0, 0.55); bar(top, K.woodD, e*(wH - 0.2), y - 0.3, -wH + 0.2, e*(hx - 0.6), 1.5, -hx - 6.0, 0.3);
        for(var q = 1; q < 4; q++){ var t = q/4; kd(top, "ibox", K.woodD, e*((wH - 0.2) + t*(hx - 0.6 - wH + 0.2)), y - 0.3 + t*(1.8 - y), -wH + 0.2 + t*(-hx - 6.2 + wH), 0.7, 0.18, 0.7); } });
      kd(base, "box", K.stone, -(hx - 0.6), 0.5, -hx - 6.0, 1.4, 1.0, 1.4); kd(base, "box", K.stone, hx - 0.6, 0.5, -hx - 6.0, 1.4, 1.0, 1.4);   // their footings
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { head:{ members:blocks.length - n0, top:y + 2*R + 3 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 6, d:2*hx + 7 };
    };

    // SLOT 2 side pair: a timber ore bin (coal bunker) on a braced leg storey: six legs, then board-walled bin storeys with
    // vertical boards, a loading chute under the legs, a gallery on the side toward the headframe, a gabled roof with a vent.
    V5_PARTS.wsOreBin = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 4.6, hz = P.hz || 3.4, LH = P.lh || 5.2, SH = P.sh || 3.4, NB = P.nb || 4, side = P.side || 1, y = 0, s;
      var base = addBlock(0, -0.25, 0, 2*hx + 4, 0.5, 2*hz + 4, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 3.6, 0.06, 2*hz + 3.6);
      if(!P.nolegs){   // P.nolegs (Khai 13/12, L2): no leg storey, the bin box sits on its base on the ground
        var LB = P.legs === "brick", g = H.boxSt({ y0:0, h:LH, hx:hx, hz:hz, nx:P.lnx || 2, nz:P.lnz || 2, pw:LB ? 1.3 : 1.0, mw:LB ? 1.2 : 0.9, fl:0, MT:LB ? api.mat("brick") : MT, deck:LB ? "mdB" : "mdW", skin:"open", dk:0.36, tp:LB ? K.brick : K.woodD, td:K.plankD, split:[2, 1] });
        g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.3, p.spawn.z, 2*p.half[0] + 0.4, 0.6, 2*p.half[2] + 0.4); kd(p, "ibox", K.iron, p.spawn.x, LH*0.55, p.spawn.z, 2*p.half[0] + 0.06, 0.12, 2*p.half[2] + 0.06); });
        [[0, 1], [0, -1]].forEach(function(f){ var ps = g.piers.filter(function(p){ return Math.sign(p.a1z) === f[1]; }).sort(function(m, n){ return m.a1x - n.a1x; });
          for(var q = 0; q < ps.length - 1; q++){ var A = ps[q], B = ps[q + 1]; bar(A, K.woodD, A.a1x, 0.8, A.a1z, B.a1x, LH - 0.8, B.a1z, 0.2); bar(B, K.woodD, B.a1x, 0.8, B.a1z, A.a1x, LH - 0.8, A.a1z, 0.2); } });
        g.decks.forEach(function(d){ var dx = d.spawn.x; kd(d, "cone", K.plankD, dx, LH - 1.6, 0, 2.2, 2.0, 2.2, Math.PI, Math.PI/4, 0); kd(d, "ibox", K.iron, dx, LH - 2.75, 0, 0.6, 0.4, 0.6); });   // the hoppers
        kd(base, "ibox", K.ironL, 0, 0.7, 0, 1.2, 0.8, 1.8); kd(base, "ibox", K.coalD, 0, 1.15, 0, 1.1, 0.16, 1.6);
      }
      y = P.nolegs ? 0 : LH; var sts = [];
      for(s = 0; s < NB; s++){ var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hz, nx:3, nz:2, pw:0.55, mw:0.5, fl:s + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.red, split:[2, 1] }); sts.push(st);
        st.walls.forEach(function(w, j){ boards(w, P.wc || K.red, P.wcD || K.redD); onF(w, "box", K.white, 0, SH/2 - 0.38, L2(w) + 0.1, 0.2, 0.08);
          if(w.a1face === (side > 0 ? "x-" : "x+") || (s === NB - 1 && w.a1face === "z+")) win(w, 0, 0.2, Math.min(1.0, L2(w)*0.35), 0.9, (j + s) % 3 === 0, 0); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.white, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.06, SH, 2*p.half[2] + 0.06); });
        y += SH; }
      // the gallery on the headframe side (decor on the top storey's walls): a boarded box on brackets, its own small roof
      var ws = sts[NB - 1].walls.filter(function(w){ return w.a1face === (side > 0 ? "x-" : "x+"); })[0], gx = -side*(hx + 1.3);
      if(ws){ kd(ws, "box", K.plank, gx, y - SH/2 - 0.2, 0, 2.6, 2.2, 2.0); kd(ws, "box", K.woodD, gx, y - SH/2 + 1.0, 0, 2.9, 0.16, 2.3); kd(ws, "box", K.lit, gx - side*0.2, y - SH/2 - 0.1, 1.01, 0.8, 0.6, 0.02);
        [-0.8, 0.8].forEach(function(z){ bar(ws, K.woodD, -side*hx, y - SH - 1.2, z, gx, y - SH/2 - 1.3, z, 0.18); }); }
      var at = gable(0, 0, y, hx - 0.02, hz - 0.02, 2.2, NB + 1, K.shingle, K.shingleD, K.plankD);
      kd(at, "box", K.plankD, 0, y + 3.1, 0, 1.6, 0.9, 1.0); kd(at, "box", K.shingleD, 0, y + 3.65, 0, 2.0, 0.16, 1.4);   // the ridge vent
      kd(at, "icyl", K.iron, side*(hx - 0.8), y + 2.2, -hz + 0.8, 0.12, 2.8, 0.12);   // a stove pipe
      // the conveyor gallery: a boarded incline from the bin's top storey up toward the headframe (decor on the top storey's walls)
      var top = H.near(sts[NB - 1].decks, -side*hx, hz);
      if(P.tx != null){ var x0 = -side*(hx - 0.4), z0 = hz - 0.4, y0c = y - SH + 0.8, dx = P.tx - x0, dz = P.tz - z0, dl = Math.hypot(dx, dz), ux = dx/dl, uz = dz/dl, cl = dl - (P.stop || 5.5), rise = P.cr || 6.0;
        var x1 = x0 + ux*cl, z1 = z0 + uz*cl, yaw = Math.atan2(-uz, ux), L3 = Math.hypot(cl, rise), pitch = Math.atan2(rise, cl), cx = (x0 + x1)/2, cz = (z0 + z1)/2, cy = y0c + rise/2;
        var cq = function(c, dy, lw, th, dep){ kd(top, "box", c, cx, cy + dy, cz, lw, th, dep); var o = top.kd[top.kd.length - 1]; o.q.setFromEuler(new THREE.Euler(0, yaw, pitch, "YZX")); };
        cq(K.red, 0, L3, 1.6, 1.7); cq(K.shingle, 0.9, L3 + 0.3, 0.16, 2.1); cq(K.white, -0.82, L3 + 0.1, 0.14, 1.8); cq(K.lit, 0.15, L3*0.75, 0.4, 1.74);
        bar(top, K.woodD, cx, cy - 0.8, cz, cx, 0.3 - top.spawn.y + top.spawn.y, cz, 0.3); bar(top, K.woodD, cx - 0.6*ux, cy - 0.8, cz - 0.6*uz, cx + 0.6*ux, 0.3, cz + 0.6*uz, 0.14); }
      if(P.bg) bgSet(n0, P.bg); plain(n0); return { w:2*hx + 4, d:2*hz + 4 };
    };
    // ============================================================== SLOT 3 "Market Hall": a clock-tower market hall in a U (wood only)
    var tipOf = function(g, hold){ return api.tip({ piers:g.piers, skin:g.walls.concat(g.panes), decks:g.decks, hinge:hold, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } }); };
    var AWN = [0xD8442E, 0xF4EDE0], PROD = [0xD8442E, 0xF2C230, 0x5BA35A, 0xE8803A];
    // a market stall on a deck: counter, produce, a striped awning facing `fz` (+1/-1 along z) or `fx` along x
    function stall(d, sx, sz, j, fx, fz){ kd(d, "ibox", K.wood, sx, 0.5, sz, fx ? 1.3 : 2.3, 1.0, fx ? 2.3 : 1.3); kd(d, "ibox", PROD[j % 4], sx, 1.05, sz, fx ? 1.1 : 2.1, 0.18, fx ? 2.1 : 1.1);
      for(var q = 0; q < 4; q++){ var u = -0.9 + q*0.6; if(fx) kq(d, "box", AWN[q % 2], sx + fx*0.45, 2.3, sz + u, 1.7, 0.06, 0.6, 0, 0, -fx*0.35); else kq(d, "box", AWN[q % 2], sx + u, 2.3, sz + fz*0.45, 0.6, 0.06, 1.7, 0, fz*0.35, 0); } }
    // a clock face on a wall panel (no numerals: 12 ticks, two hands)
    function clock(w, v, r){ var n = FN[w.a1face], X = !!n[0], d = (X ? w.half[0] : w.half[2]) + 0.1;
      var cx = w.spawn.x + (X ? n[0]*d : 0), cz = w.spawn.z + (X ? 0 : n[1]*d), cy = w.spawn.y + v, rx = X ? 0 : Math.PI/2, rz = X ? Math.PI/2 : 0;
      kd(w, "cyl", K.gold, cx, cy, cz, 2*r + 0.3, 0.1, 2*r + 0.3, rx, 0, rz); kd(w, "cyl", K.white, cx + (X ? n[0]*0.04 : 0), cy, cz + (X ? 0 : n[1]*0.04), 2*r, 0.1, 2*r, rx, 0, rz);
      for(var q = 0; q < 12; q++){ var an = q*Math.PI/6, u = Math.cos(an)*(r - 0.18), vv = Math.sin(an)*(r - 0.18); kd(w, "ibox", K.ink, cx + (X ? n[0]*0.1 : u), cy + vv, cz + (X ? u : n[1]*0.1), X ? 0.04 : 0.12, 0.12, X ? 0.12 : 0.04); }
      kq(w, "box", K.ink, cx + (X ? n[0]*0.12 : 0.1), cy + 0.25, cz + (X ? 0.1 : n[1]*0.12), X ? 0.05 : 0.1, r*0.7, X ? 0.1 : 0.05, 0, X ? -0.5 : 0, X ? 0 : -0.5);
      kq(w, "box", K.ink, cx + (X ? n[0]*0.13 : -0.05), cy - 0.05, cz + (X ? -0.05 : n[1]*0.13), X ? 0.05 : 0.08, r*0.95, X ? 0.08 : 0.05, 0, X ? 1.9 : 0, X ? 0 : 1.9); }
    // half-timbered dress on a board wall: cream infill, dark frame, a window
    function halfTimber(w, h, lit){ var l = L2(w); onF(w, "box", K.cream, 0, 0, l, h - 0.1, 0.05); onF(w, "box", K.woodD, 0, h/2 - 0.2, l + 0.05, 0.22, 0.08); onF(w, "box", K.woodD, 0, -h/2 + 0.25, l + 0.05, 0.25, 0.08);
      [-1, 1].forEach(function(e){ onF(w, "box", K.woodD, e*(l/2 - 0.12), 0, 0.22, h, 0.08); }); if(l > 2.2){ win(w, 0, 0.15, Math.min(1.4, l*0.42), 1.5, lit, 0); onF(w, "ibox", K.woodD, -l*0.36, 0, 0.16, h - 0.4, 0.09); onF(w, "ibox", K.woodD, l*0.36, 0, 0.16, h - 0.4, 0.09); } }

    // The clock tower (hero): a market bay at its foot (8 posts round a 9.6 m square: two side by side and it tips), two half-timbered
    // hall storeys, the clock storey with four faces, the open belfry with its bell, a tall copper spire with a gold finial.
    V5_PARTS.wsClockTower = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 5.6, GH = P.gh || 5.8, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6); kd(base, "box", K.stoneD, 0, 0.06, 0, 2*hx + 1.0, 0.04, 2*hx + 1.0);
      var g = H.boxSt({ y0:0, h:GH, hx:hx, hz:hx, nx:3, nz:3, pw:1.0, mw:0.9, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.4, tp:K.woodD, td:K.plankD, split:[2, 2] });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.35, p.spawn.z, 1.5, 0.7, 1.5); kd(p, "ibox", K.iron, p.spawn.x, 2.2, p.spawn.z, 2*p.half[0] + 0.06, 0.1, 2*p.half[2] + 0.06);
        if(Math.abs(p.a1x) > hx - 1) [-1, 1].forEach(function(e){ bar(p, K.woodD, p.spawn.x, GH - 1.7, p.spawn.z, p.spawn.x, GH - 0.5, p.spawn.z + e*1.4, 0.2); });
        if(Math.abs(p.a1z) > hx - 1) [-1, 1].forEach(function(e){ bar(p, K.woodD, p.spawn.x, GH - 1.7, p.spawn.z, p.spawn.x + e*1.4, GH - 0.5, p.spawn.z, 0.2); }); });
      g.decks.forEach(function(d, j){ stall(d, d.spawn.x, d.spawn.z, j, 0, Math.sign(d.spawn.z) || 1); kd(d, "icyl", K.iron, d.spawn.x, GH - 1.0, d.spawn.z, 0.04, 1.4, 0.04); kd(d, "lit", K.lit, d.spawn.x, GH - 1.8, d.spawn.z, 0.45, 0.35, 0.45); });
      kd(g.decks[0], "box", K.woodD, 0, GH - 0.15, 0, 2*hx + 0.8, 0.3, 2*hx + 0.8);
      y = GH;
      var HS = P.hs || [5.0]; HS.forEach(function(h, s){ var st = H.boxSt({ y0:y, h:h, hx:hx - 0.2, hz:hx - 0.2, nx:3, nz:3, pw:0.7, mw:0.6, fl:s + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.cream });
        st.walls.forEach(function(w, j){ halfTimber(w, h - 0.3, (j + s) % 3 === 0); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.woodD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.06, h, 2*p.half[2] + 0.06); });
        kd(st.decks[0], "box", K.woodD, 0, y + h - 0.12, 0, 2*hx + 0.2, 0.26, 2*hx + 0.2);
        if(s === 0) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; for(var q = -3; q <= 3; q++) kd(st.decks[0], "ibox", K.woodD, X ? f[0]*(hx + 0.05) : q*hx/3.4, y - 0.25, X ? q*hx/3.4 : f[1]*(hx + 0.05), X ? 0.3 : 0.18, 0.5, X ? 0.18 : 0.3); });   // the jetty brackets
        y += h; });
      // the clock storey
      var cw = hx - 1.8, CH = 4.6, fc = HS.length + 1, cs = H.boxSt({ y0:y, h:CH, hx:cw, hz:cw, nx:2, nz:2, pw:0.6, mw:0.6, fl:fc, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.cream });
      cs.walls.forEach(function(w){ onF(w, "box", K.cream, 0, 0, L2(w), CH - 0.2, 0.05); clock(w, 0.1, Math.min(1.35, L2(w)*0.38)); onF(w, "box", K.woodD, 0, CH/2 - 0.25, L2(w) + 0.1, 0.24, 0.08); });
      cs.piers.forEach(function(p){ kd(p, "ibox", K.woodD, p.spawn.x, y + CH/2, p.spawn.z, 2*p.half[0] + 0.08, CH, 2*p.half[2] + 0.08); });
      kd(cs.decks[0], "box", K.shingleD, 0, y + CH - 0.05, 0, 2*cw + 1.2, 0.3, 2*cw + 1.2); kd(cs.decks[0], "box", K.white, 0, y + CH + 0.15, 0, 2*cw + 0.9, 0.12, 2*cw + 0.9);
      y += CH;
      // the belfry: four posts, arched openings (decor), the bell
      var bw = cw - 0.3, BH = 4.2, bs = H.boxSt({ y0:y, h:BH, hx:bw, hz:bw, nx:2, nz:2, pw:0.5, mw:0.5, fl:fc + 1, MT:MT, deck:"mdW", skin:"open", dk:0.28, tp:K.white, td:K.plankD });
      var bd = bs.decks[0]; [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], c = bw - 0.05; kd(bd, "box", K.white, f[0]*c, y + BH - 0.75, f[1]*c, X ? 0.16 : 2*bw, 0.9, X ? 2*bw : 0.16); kd(bd, "box", K.white, f[0]*c, y + 0.45, f[1]*c, X ? 0.16 : 2*bw, 0.25, X ? 2*bw : 0.16);
        for(var q = -2; q <= 2; q++) kd(bd, "ibox", K.white, X ? f[0]*c : q*bw/2.6, y + 0.9, X ? q*bw/2.6 : f[1]*c, 0.1, 0.7, 0.1); });
      kd(bd, "cone", K.gold, 0, y + 1.9, 0, 1.5, 1.3, 1.5); kd(bd, "ibush", K.gold, 0, y + 1.2, 0, 0.35, 0.35, 0.35); kd(bd, "box", K.woodD, 0, y + 2.7, 0, 2*bw, 0.2, 0.2);
      y += BH;
      // the spire: a light roof body under a tall copper cone, a lantern ring, the gold finial and a vane
      var at = mem("g7roofL", 0, y + 0.3, 0, 2*bw + 0.4, 0.6, 2*bw + 0.4, fc + 2, null, null, K.copper); at.tint = K.copper;
      kd(at, "box", K.copperD, 0, y + 0.65, 0, 2*bw + 1.0, 0.2, 2*bw + 1.0); var SR = P.sr || 9.5;
      var SD = 2*bw + 0.3; kd(at, "cone", K.copper, 0, y + 0.75 + SR/2, 0, SD, SR, SD); for(var q = 1; q < 4; q++){ var f2 = 1 - q/4; kd(at, "cone", K.copperD, 0, y + 0.75 + SR*q/4, 0, SD*f2 + 0.08, 0.16, SD*f2 + 0.08); }
      kd(at, "ibush", K.gold, 0, y + SR + 1.0, 0, 0.5, 0.5, 0.5); kd(at, "icyl", K.gold, 0, y + SR + 1.8, 0, 0.07, 1.6, 0.07); kd(at, "ibox", K.gold, 0.35, y + SR + 2.3, 0, 0.8, 0.2, 0.04);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(at, "prism", K.copper, f[0]*(bw - 0.1), y + 1.6, f[1]*(bw - 0.1), X ? 0.2 : 1.8, 1.8, X ? 1.8 : 0.2, 0, X ? Math.PI/2 : 0, 0); kd(at, "box", K.white, f[0]*(bw + 0.05), y + 1.2, f[1]*(bw + 0.05), X ? 0.1 : 0.9, 0.9, X ? 0.9 : 0.1); });   // dormers
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { clock:{ members:blocks.length - n0, top:y + SR + 2.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // A wing of the market: P.n bays in a row along z, each its own frame of thin timber posts (one TNT folds a whole bay: the lesson),
    // a board clerestory on the outer and inner faces, a red tiled gable roof per bay (ridge along x) with a ridge vent; stalls inside.
    V5_PARTS.wsMarketRow = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), nb = P.n || 2, hx = P.hx || 3.4, hz = P.hz || 2.8, gap = P.gap || 4.5, NU = P.nu || 2, PH = P.ph || 6.0, CH = P.ch || 3.4, RR = P.rr || 3.4, side = P.side || 1, k;
      var Lz = nb*2*hz + (nb - 1)*gap, z0 = -Lz/2 + hz, post = P.post || "wpost";
      var base = addBlock(0, -0.25, 0, 2*hx + 4, 0.5, Lz + 4, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 3.6, 0.06, Lz + 3.6); kd(base, "box", K.stoneD, 0, 0.06, 0, 2*hx - 0.4, 0.04, Lz - 0.4);
      for(k = 0; k < nb; k++){ var cz = z0 + k*(2*hz + gap), nS = blocks.length, y = 0;
        var g = H.boxSt({ y0:0, h:PH, hx:hx, hz:hz, cz:cz, nx:3, nz:3, pw:0.6, mw:0.55, fl:0, MT:MT, deck:"mdW", skin:"open", split:[2, 2], dk:0.35, tp:K.woodD, td:K.plankD });
        g.piers.forEach(function(p){ p.key = post; p.def = MEMBERS[post]; p.hp = p.hp0 = MEMBERS[post].hp; kd(p, "box", K.stone, p.spawn.x, 0.3, p.spawn.z, 0.8, 0.6, 0.8); });
        if(P.rule === "tip") tipOf(g, 1.0); else { var tag = api.ring(); g.piers.forEach(function(p){ var qx = Math.abs(p.a1x) < 0.3 ? 0 : Math.sign(p.a1x), qz = Math.abs(p.a1z) < 0.3 ? 0 : Math.sign(p.a1z); if(qx || qz) tag(p, 0, qx, qz); }); }   // pancake in place: no bay knocks over the next
        g.decks.forEach(function(d, j){ stall(d, d.spawn.x, d.spawn.z, j + k, Math.sign(d.spawn.x) || 1, 0); kd(d, "icyl", K.iron, d.spawn.x, PH - 1.0, d.spawn.z, 0.04, 1.4, 0.04); kd(d, "lit", K.lit, d.spawn.x, PH - 1.8, d.spawn.z, 0.4, 0.3, 0.4); });
        kd(g.decks[0], "box", K.woodD, 0, PH - 0.12, cz, 2*hx + 0.4, 0.28, 2*hz + 0.2);
        // knee braces on the outer posts
        g.piers.forEach(function(p){ if(Math.abs(p.a1x) > hx - 0.6) [-1, 1].forEach(function(e){ bar(p, K.woodD, p.spawn.x, PH - 1.5, p.spawn.z, p.spawn.x, PH - 0.5, p.spawn.z + e*1.0, 0.14); }); });
        y = PH;
        for(var u = 0; u < NU; u++){ var st = H.boxSt({ y0:y, h:CH, hx:hx, hz:hz, cz:cz, nx:2, nz:2, pw:0.5, mw:0.5, fl:u + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.cream });
          st.walls.forEach(function(w, j){ halfTimber(w, CH - 0.3, (j + k + u) % 3 === 0); });
          st.piers.forEach(function(p){ kd(p, "ibox", K.woodD, p.spawn.x, y + CH/2, p.spawn.z, 2*p.half[0] + 0.06, CH, 2*p.half[2] + 0.06); });
          kd(st.decks[0], "box", K.woodD, 0, y + CH - 0.1, cz, 2*hx + 0.3, 0.24, 2*hz + 0.3);
          if(u === 0) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; for(var q = -2; q <= 2; q++) kd(st.decks[0], "ibox", K.woodD, X ? f[0]*(hx + 0.05) : q*hx/2.4, y - 0.25, X ? cz + q*hz/2.4 : cz + f[1]*(hz + 0.05), X ? 0.3 : 0.18, 0.5, X ? 0.18 : 0.3); });
          y += CH; }
        var at = gable(0, cz, y, hx - 0.02, hz - 0.02, RR, 2, K.tile, K.tileD, K.woodD);
        kd(at, "box", K.woodL, 0, y + RR + 0.75, cz, 1.4, 0.7, 0.9); kd(at, "box", K.tileD, 0, y + RR + 1.15, cz, 1.8, 0.14, 1.2);   // the ridge vent
        [-1, 1].forEach(function(e){ kd(at, "box", K.white, e*(hx + 0.05), y + RR*0.45, cz, 0.08, 0.9, 0.9); kd(at, "box", K.lit, e*(hx + 0.08), y + RR*0.45, cz, 0.04, 0.6, 0.6); });   // a gable window each end
        if(k < nb - 1){ var wz = cz + hz + gap/2, d0 = H.near(g.decks, 0, cz + hz); kd(d0, "box", K.tile, 0, 3.6, wz, 2.6, 0.18, gap + 0.4); kd(d0, "box", K.white, 0, 3.4, wz, 2.7, 0.16, gap + 0.5);
          [-1, 1].forEach(function(e){ kd(d0, "icyl", K.woodD, e*1.1, 1.75, wz, 0.18, 3.5, 0.18); }); for(var q = 0; q < 4; q++) kd(d0, "ibox", K.stone, 0, 0.05, wz - gap/2 + (q + 0.5)*gap/4, 2.2, 0.06, gap/4 - 0.1); }
        if(P.bg0) bgSet(nS, P.bg0 + k); }
      plain(n0); return { w:2*hx + 4, d:Lz + 4 };
    };
    // a timber bandstand (the tower's landing, on the axis in the court): 8 posts on a stone plinth, a rail, an eight-sided roof body
    V5_PARTS.wsKiosk = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), r = P.r || 2.6, h = P.h || 3.0;
      var base = addBlock(0, -0.25, 0, 2*r + 3, 0.5, 2*r + 3, "base", {anchor:true}); H.oct(base, K.stone, 0, 0.6, r + 0.4); H.oct(base, K.stoneD, 0.6, 0.06, r + 0.5);
      var st = H.octSt({ y0:0.6, h:h, r:r, cw:0.34, fl:0, MT:MT, wall:null, dk:0.25, tp:K.white, td:K.plankD });
      st.posts.forEach(function(p){ kd(p, "box", K.white, p.spawn.x, 1.2, p.spawn.z, 0.4, 0.06, 0.4); });
      var d = st.decks[0]; H.oct(d, K.white, 0.6 + 0.85, 0.08, r - 0.1); H.oct(d, K.red, 0.6 + h - 0.4, 0.3, r + 0.1);
      var at = mem("g7roofL", 0, 0.6 + h + 0.2, 0, 2*r - 0.4, 0.4, 2*r - 0.4, 1, null, null, K.red); at.tint = K.red;
      kd(at, "cone", K.red, 0, 0.6 + h + 1.3, 0, 2*r + 1.2, 2.0, 2*r + 1.2, 0, Math.PI/8, 0); kd(at, "cone", K.white, 0, 0.6 + h + 0.45, 0, 2*r + 1.25, 0.25, 2*r + 1.25, 0, Math.PI/8, 0);
      kd(at, "ibush", K.gold, 0, 0.6 + h + 2.5, 0, 0.35, 0.35, 0.35);
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*r + 3, d:2*r + 3 };
    };
    // ============================================================== SLOT 4 "Hop Kiln": the brick oast (wood + brick)
    // brick courses and a cream band on a wall panel; an arched window with a white frame
    function brickDress(w, h, lit, door){ var l = L2(w); onF(w, "box", K.brickL, 0, 0, l, h - 0.1, 0.04); for(var q = 0; q < 8; q++) onF(w, "ibox", K.brickD, 0, -h/2 + 0.3 + q*(h - 0.6)/7, l, 0.05, 0.06);
      onF(w, "box", K.cream, 0, h/2 - 0.35, l + 0.08, 0.22, 0.09); onF(w, "box", K.stoneD, 0, -h/2 + 0.2, l + 0.08, 0.3, 0.09);
      if(door){ onF(w, "box", K.woodD, 0, -h/2 + 1.25, 1.5, 2.3, 0.1); onF(w, "box", K.wood, 0, -h/2 + 1.2, 1.3, 2.1, 0.13); onF(w, "box", K.cream, 0, -h/2 + 2.5, 1.8, 0.24, 0.12); return; }
      if(l > 1.4){ onF(w, "box", K.cream, 0, 0.1, 1.3, 1.9, 0.07); onF(w, "box", lit ? K.lit : K.glassD, 0, 0.05, 1.0, 1.6, 0.09); onF(w, "box", K.cream, 0, 0.95, 1.3, 0.28, 0.08);
        onF(w, "ibox", K.white, 0, 0.05, 0.06, 1.6, 0.11); onF(w, "ibox", K.white, 0, 0.35, 1.0, 0.06, 0.11); onF(w, "box", K.stone, 0, -0.85, 1.5, 0.12, 0.16); } }
    // the white timber cowl (hood, vane) on a roof body at height y
    function cowl(at, y, s){ s = s || 1; kd(at, "icyl", K.white, 0, y + 0.4*s, 0, 1.2*s, 0.8*s, 1.2*s); kd(at, "box", K.white, 0, y + 1.4*s, -0.2*s, 1.7*s, 1.6*s, 1.4*s); kd(at, "prism", K.white, 0, y + 2.5*s, -0.2*s, 1.7*s, 0.9*s, 1.5*s, 0, Math.PI/2, 0);
      kd(at, "box", K.white, 0, y + 1.7*s, 0.85*s, 1.4*s, 0.25*s, 1.2*s, 0.45, 0, 0); kd(at, "box", K.ink, 0, y + 1.3*s, 0.55*s, 1.1*s, 0.9*s, 0.05); kd(at, "icyl", K.iron, 0, y + 3.3*s, -0.2*s, 0.06, 1.4*s, 0.06); kd(at, "ibox", K.ink, 0.35*s, y + 3.7*s, -0.2*s, 0.8*s, 0.2*s, 0.04); }
    // The kiln tower (hero): an open brick arcade on 8 heavy piers (two side by side and it tips), two storeys of brick kiln with string
    // courses, arched windows and the loading door with its hoist, a tall tiled pyramid (weatherboard band) under the white cowl.
    V5_PARTS.wsOastTower = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 5.6, AH = P.ah || 6.4, KH = P.kh || 4.6, RH = P.rh || 10, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6);
      for(var q = -3; q <= 3; q++) kd(base, "ibox", K.stoneD, q*hx/3.2, 0.065, 0, 0.06, 0.02, 2*hx + 4.4);
      var g = H.boxSt({ y0:0, h:AH, hx:hx, hz:hx, nx:3, nz:3, pw:1.4, mw:1.25, fl:0, MT:MT, deck:"mdB", skin:"open", dk:0.45, tp:K.brick, td:K.brickD, split:[2, 2] });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.45, p.spawn.z, 2*p.half[0] + 0.3, 0.9, 2*p.half[2] + 0.3); kd(p, "box", K.cream, p.spawn.x, AH - 1.0, p.spawn.z, 2*p.half[0] + 0.2, 0.3, 2*p.half[2] + 0.2);
        for(var q = 0; q < 7; q++) kd(p, "ibox", K.brickD, p.spawn.x, 1.2 + q*0.62, p.spawn.z, 2*p.half[0] + 0.02, 0.05, 2*p.half[2] + 0.02); });
      // the arch heads over the eight openings: stepped brick under a cream keystone (decor on the deck nearest each)
      [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(f){ var X = !!f[0]; [-1, 1].forEach(function(e){ var u = e*hx/2, fx = X ? f[0]*(hx - 0.25) : u, fz = X ? u : f[1]*(hx - 0.25), d = H.near(g.decks, fx, fz), sp = hx/2 - 1.0;
        kd(d, "box", K.brick, fx, AH - 1.0, fz, X ? 0.5 : 2*sp + 0.4, 0.8, X ? 2*sp + 0.4 : 0.5);
        for(var q = 0; q < 3; q++){ var w2 = (1 - q*0.3)*sp; [-1, 1].forEach(function(t){ kd(d, "ibox", K.brick, X ? fx : u + t*(sp - w2/2), AH - 1.6 - q*0.45, X ? u + t*(sp - w2/2) : fz, X ? 0.5 : w2*0.5 + 0.1, 0.46, X ? w2*0.5 + 0.1 : 0.5); }); }
        kd(d, "box", K.cream, fx + (X ? f[0]*0.27 : 0), AH - 1.25, fz + (X ? 0 : f[1]*0.27), X ? 0.06 : 0.5, 0.8, X ? 0.5 : 0.06); }); });
      g.decks.forEach(function(d, j){ var sx = d.spawn.x, sz = d.spawn.z; for(var q = 0; q < 3; q++) kd(d, "ibox", 0xD9CBA0, sx - 0.6 + q*0.6, 0.6, sz, 0.55, 1.2, 0.8); kd(d, "ibox", 0x6E8F4A, sx + 0.9, 0.45, sz + 0.6, 0.7, 0.9, 0.7); kd(d, "lit", K.lit, sx, AH - 1.6, sz, 0.4, 0.3, 0.4); });   // hop pockets, a basket, lamps
      kd(g.decks[0], "box", K.cream, 0, AH - 0.1, 0, 2*hx + 0.4, 0.2, 2*hx + 0.4);
      y = AH;
      for(var s2 = 0; s2 < (P.nk || 2); s2++){ var k = H.boxSt({ y0:y, h:KH, hx:hx - 0.2, hz:hx - 0.2, nx:3, nz:3, pw:0.95, mw:0.85, fl:s2 + 1, MT:MT, deck:"mdB", skin:"wall", wall:"bkw", dk:0.4, tp:K.brickD, td:K.brickD, tw:K.brick });
        k.walls.forEach(function(w, j){ brickDress(w, KH - 0.4, (j + s2) % 3 === 0, s2 === 0 && w.a1face === "z+" && j % 2 === 0); });
        k.piers.forEach(function(p){ kd(p, "ibox", K.brickD, p.spawn.x, y + KH/2, p.spawn.z, 2*p.half[0] + 0.08, KH, 2*p.half[2] + 0.08); });
        kd(k.decks[0], "box", K.cream, 0, y + KH - 0.12, 0, 2*hx + 0.1, 0.24, 2*hx + 0.1);
        if(s2 === 0){ var kd0 = H.near(k.decks, 0, hx); kd(kd0, "box", K.woodD, -hx*0.25, y + KH + 0.2, hx + 0.9, 0.3, 0.3, 2.0); kd(kd0, "icyl", K.iron, -hx*0.25, y + KH - 0.8, hx + 1.7, 0.05, 1.9, 0.05);
          kd(kd0, "ibox", 0xD9CBA0, -hx*0.25, y + KH - 2.0, hx + 1.7, 0.7, 1.0, 0.6); }   // the hoist beam, rope and a pocket on the hook
        y += KH; }
      // the roof: a light body (one TNT), a white weatherboard band, the tall tiled pyramid with darker courses, the cowl
      var at = mem("g7roofL", 0, y + 0.4, 0, 2*hx - 0.5, 0.8, 2*hx - 0.5, (P.nk || 2) + 1, null, null, K.white); at.tint = K.white;
      kd(at, "box", K.white, 0, y + 0.5, 0, 2*hx + 0.2, 1.0, 2*hx + 0.2); kd(at, "box", K.woodD, 0, y + 1.05, 0, 2*hx + 0.8, 0.14, 2*hx + 0.8);
      var RB = 2*hx + 0.9; kd(at, "cone", K.tile, 0, y + 1.1 + RH/2, 0, RB, RH, RB);
      for(var q = 1; q < 6; q++){ var f2 = 1 - q/6; kd(at, "cone", q % 2 ? K.tileD : K.tile, 0, y + 1.1 + RH*q/6, 0, RB*f2 + 0.08, 0.14, RB*f2 + 0.08); }
      cowl(at, y + 1.1 + RH - 0.4, 1.25);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { oast:{ members:blocks.length - n0, top:y + RH + 5 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // A round oast (the side pair): an eight-sided brick drum on 8 brick posts in two storeys (the panels on the four axis faces, the
    // drum's curve as decor sectors), a cone roof body under the tiled cone and the white cowl, a lean-to stowage door on the front.
    V5_PARTS.wsOastRound = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), r = P.r || 3.9, SH = P.sh || 4.4, NS = P.ns || 2, RH = P.rh || 6.0, y = 0;
      var base = addBlock(0, -0.25, 0, 2*r + 4, 0.5, 2*r + 4, "base", {anchor:true}); H.oct(base, K.stone, 0, 0.12, r + 1.2);
      var sts = [];
      for(var s2 = 0; s2 < NS; s2++){ var st = H.boxSt({ y0:y, h:SH, hx:r, hz:r, nx:2, nz:2, pw:1.25, mw:1.25, fl:s2, MT:MT, deck:"mdB", skin:"wall", wall:"bkw", dk:0.4, tp:K.brickD, td:K.brickD, tw:K.brick }); sts.push(st);
        // the round drum: 16 brick sectors (decor), each riding the wall or post nearest it, with courses and a cream band
        var hosts = st.walls.concat(st.piers);
        for(var q = 0; q < 16; q++){ var an = (q + 0.5)*Math.PI/8, rr = r + 0.15, x = Math.cos(an)*rr, z = Math.sin(an)*rr, h0 = H.near(hosts, x, z), wd = 2*rr*Math.sin(Math.PI/16) + 0.08;
          kd(h0, "box", q % 2 ? K.brick : K.brickL, x, y + SH/2, z, 0.3, SH, wd, 0, -an, 0);
          for(var c = 0; c < 6; c++) kd(h0, "ibox", K.brickD, x*1.01, y + 0.4 + c*(SH - 0.6)/5, z*1.01, 0.32, 0.05, wd, 0, -an, 0);
          if(s2 === NS - 1 && q % 4 === 1){ kd(h0, "box", K.cream, x*1.03, y + SH*0.55, z*1.03, 0.1, 1.5, 0.9, 0, -an, 0); kd(h0, "box", (q === 5) ? K.lit : K.glassD, x*1.04, y + SH*0.55, z*1.04, 0.1, 1.2, 0.65, 0, -an, 0); } }
        H.oct(st.decks[0], K.cream, y + SH - 0.3, 0.26, r + 0.35);
        y += SH; }
      var at = mem("g7roofL", 0, y + 0.3, 0, 2*r - 0.6, 0.6, 2*r - 0.6, NS, null, null, K.white); at.tint = K.white;
      H.oct(at, K.white, y, 0.7, r + 0.3); kd(at, "cone", K.tile, 0, y + 0.7 + RH/2, 0, 2*r + 1.0, RH, 2*r + 1.0);
      for(var q = 1; q < 5; q++){ var f2 = 1 - q/5; kd(at, "cone", q % 2 ? K.tileD : K.tile, 0, y + 0.7 + RH*q/5, 0, (2*r + 1.0)*f2 + 0.06, 0.14, (2*r + 1.0)*f2 + 0.06); }
      cowl(at, y + 0.7 + RH - 0.3, 0.95);
      var fw = H.near(sts[0].walls, 0, r);
      if(fw){ kd(fw, "box", K.wood, 0, 1.4, r + 1.1, 2.6, 2.8, 1.4); kd(fw, "box", K.woodD, 0, 1.1, r + 1.82, 1.4, 2.0, 0.06); kq(fw, "box", K.tile, 0, 3.0, r + 1.1, 3.0, 0.14, 1.8, 0, 0.3, 0); }
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*r + 4, d:2*r + 4 };
    };
    // ============================================================== SLOT 5 "Shot Tower": the brick shot tower (wood + brick)
    // The tower (hero): 8 heavy brick legs (two side by side and it tips that way: the lean rule), a tapering brick shaft of P.ns storeys
    // with arched windows and cream string courses, a corbelled cornice, an iron gallery, the copper lantern dome with its finial.
    V5_PARTS.wsShotTower = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 3.8, LH = P.lh || 6.8, SH = P.sh || 4.2, NS = P.ns || 6, y = 0, LN = P.legs || 2;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6);
      kd(base, "cyl", K.stoneD, 0, 0.1, 0, 3.2, 0.12, 3.2); kd(base, "cyl", 0x4C8DB0, 0, 0.17, 0, 2.6, 0.06, 2.6);   // the water tank the shot falls into
      var g = H.boxSt({ y0:0, h:LH, hx:hx, hz:hx, nx:LN, nz:LN, pw:1.6, mw:1.4, fl:0, MT:MT, deck:"mdB", skin:"open", dk:0.45, tp:K.brick, td:K.brickD });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.45, p.spawn.z, 2*p.half[0] + 0.3, 0.9, 2*p.half[2] + 0.3); kd(p, "box", K.cream, p.spawn.x, LH - 1.0, p.spawn.z, 2*p.half[0] + 0.2, 0.3, 2*p.half[2] + 0.2);
        for(var q = 0; q < 7; q++) kd(p, "ibox", K.brickD, p.spawn.x, 1.2 + q*0.66, p.spawn.z, 2*p.half[0] + 0.02, 0.05, 2*p.half[2] + 0.02); });
      // a round-headed arch on each face between the two legs (stepped brick voussoirs, decor on the deck), the keystone in cream
      [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(f){ var X = !!f[0], fx = X ? f[0]*(hx - 0.3) : 0, fz = X ? 0 : f[1]*(hx - 0.3), d = g.decks[0], sp = hx - 1.6;
        for(var q = 0; q < 9; q++){ var an = Math.PI*(q + 0.5)/9, u = -Math.cos(an)*sp, v = LH - 2.6 + Math.sin(an)*sp*0.55; kd(d, "ibox", q % 2 ? K.brick : K.brickL, X ? fx : u, v, X ? u : fz, X ? 0.5 : 0.75, 0.55, X ? 0.75 : 0.5, 0, X ? 0 : 0, X ? 0 : 0); }
        kd(d, "box", K.brick, fx, LH - 1.0, fz, X ? 0.5 : 2*hx - 2.6, 1.2, X ? 2*hx - 2.6 : 0.5); kd(d, "box", K.cream, fx + (X ? f[0]*0.28 : 0), LH - 1.95, fz + (X ? 0 : f[1]*0.28), X ? 0.06 : 0.5, 0.75, X ? 0.5 : 0.06); });
      kd(g.decks[0], "box", K.cream, 0, LH - 0.1, 0, 2*hx + 0.4, 0.2, 2*hx + 0.4);
      y = LH; var w = hx - 0.3;
      for(var s2 = 0; s2 < NS; s2++){ var ww = w - s2*(P.taper || 0.16);
        var st = H.boxSt({ y0:y, h:SH, hx:ww, hz:ww, nx:2, nz:2, pw:0.9, mw:0.9, fl:s2 + 1, MT:MT, deck:"mdB", skin:"wall", wall:"bkw", dk:0.4, tp:K.brickD, td:K.brickD, tw:K.brick });
        st.walls.forEach(function(wl, j){ var l = L2(wl); onF(wl, "box", K.brickL, 0, 0, l, SH - 0.1, 0.04); for(var q = 0; q < 8; q++) onF(wl, "ibox", K.brickD, 0, -SH/2 + 0.3 + q*(SH - 0.6)/7, l, 0.05, 0.06);
          onF(wl, "box", K.cream, 0, SH/2 - 0.3, l + 0.1, 0.22, 0.09);
          [0].forEach(function(e){ var u = 0; onF(wl, "box", K.cream, u, 0.1, 0.95, 1.9, 0.07); onF(wl, "box", (j + s2 + e) % 4 === 0 ? K.lit : K.glassD, u, 0.05, 0.7, 1.6, 0.09); onF(wl, "box", K.cream, u, 0.95, 0.95, 0.28, 0.08); onF(wl, "box", K.stone, u, -0.85, 1.1, 0.12, 0.16); }); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.brickD, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.1, SH, 2*p.half[2] + 0.1); kd(p, "ibox", K.cream, p.spawn.x, y + 0.25, p.spawn.z, 2*p.half[0] + 0.16, 0.2, 2*p.half[2] + 0.16); });
        y += SH; }
      var wt = w - (NS - 1)*(P.taper || 0.16), top = H.near(st.decks, 0, 0);
      // the corbelled cornice, the iron gallery with its rail, the octagonal lantern (glass band), the copper dome and finial
      kd(top, "box", K.cream, 0, y + 0.15, 0, 2*wt + 0.9, 0.3, 2*wt + 0.9); for(var q = 0; q < 3; q++) kd(top, "box", q % 2 ? K.brickD : K.cream, 0, y - 0.25 - q*0.25, 0, 2*wt + 0.6 - q*0.25, 0.22, 2*wt + 0.6 - q*0.25);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], c = wt + 0.4; kd(top, "box", K.iron, f[0]*c, y + 1.1, f[1]*c, X ? 0.08 : 2*c, 0.08, X ? 2*c : 0.08);
        for(var q = -4; q <= 4; q++) kd(top, "ibox", K.iron, X ? f[0]*c : q*c/4.5, y + 0.7, X ? q*c/4.5 : f[1]*c, 0.06, 0.8, 0.06); });
      var at = mem("g7roofL", 0, y + 0.6, 0, 2*wt - 1.0, 1.0, 2*wt - 1.0, NS + 1, null, null, K.copper); at.tint = K.copper; var lr = wt - 0.7;
      H.oct(at, K.cream, y + 0.3, 0.5, lr + 0.2); H.oct(at, 0x8FB7D6, y + 0.8, 2.4, lr); for(var q = 0; q < 8; q++){ var an = q*Math.PI/4; kd(at, "ibox", K.cream, Math.cos(an)*lr, y + 2.0, Math.sin(an)*lr, 0.22, 2.4, 0.22); }
      H.oct(at, K.cream, y + 3.2, 0.4, lr + 0.3); kd(at, "ibush", K.copper, 0, y + 3.6, 0, 2*lr + 0.4, 2*lr*0.75, 2*lr + 0.4); kd(at, "ibush", K.copperD, 0, y + 3.65, 0, 2*lr + 0.45, 0.25, 2*lr + 0.45);
      kd(at, "icyl", K.gold, 0, y + 3.6 + lr*0.8 + 0.5, 0, 0.3, 1.0, 0.3); kd(at, "ibush", K.gold, 0, y + 3.6 + lr*0.8 + 1.2, 0, 0.5, 0.5, 0.5); kd(at, "icyl", K.gold, 0, y + 3.6 + lr*0.8 + 2.0, 0, 0.07, 1.4, 0.07);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { shot:{ members:blocks.length - n0, top:y + 3.6 + lr*0.8 + 2.7 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // The lead works (side pair): a brick block on 4 wide piers per storey (two of them gone and it goes), P.ns storeys of brick walls
    // with window bands and cream courses, a slate gable roof (ridge along z), a square brick chimney on the outer side.
    V5_PARTS.wsBrickWorks = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 4.4, hz = P.hz || 3.8, SH = P.sh || 3.9, NS = P.ns || 4, side = P.side || 1, y = 0, sts = [];
      var base = addBlock(0, -0.25, 0, 2*hx + 4, 0.5, 2*hz + 4, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 3.6, 0.06, 2*hz + 3.6);
      for(var s2 = 0; s2 < NS; s2++){ var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hz, nx:2, nz:2, pw:1.2, mw:1.2, fl:s2, MT:MT, deck:"mdB", skin:"wall", wall:"bkw", dk:0.38, tp:K.brickD, td:K.brickD, tw:K.brick }); sts.push(st);
        st.walls.forEach(function(wl, j){ var l = L2(wl); onF(wl, "box", s2 % 2 ? K.brick : K.brickL, 0, 0, l, SH - 0.1, 0.04); onF(wl, "box", K.cream, 0, SH/2 - 0.3, l + 0.1, 0.2, 0.09);
          if(s2 === 0 && wl.a1face === "z+"){ onF(wl, "box", K.green, 0, -SH/2 + 1.3, 2.2, 2.5, 0.1); onF(wl, "box", K.cream, 0, -SH/2 + 2.7, 2.6, 0.3, 0.12); return; }
          var n = Math.max(1, Math.round(l/2.0)); for(var q = 0; q < n; q++){ var u = -l/2 + (q + 0.5)*l/n; onF(wl, "box", K.cream, u, 0.1, 1.15, 1.75, 0.07); onF(wl, "box", (q + j + s2) % 3 === 0 ? K.lit : K.glassD, u, 0.1, 0.9, 1.5, 0.09); onF(wl, "ibox", K.white, u, 0.1, 0.06, 1.5, 0.11); onF(wl, "ibox", K.white, u, 0.3, 0.9, 0.06, 0.11); } });
        st.piers.forEach(function(p){ kd(p, "ibox", K.brickD, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.1, SH, 2*p.half[2] + 0.1); if(!s2) kd(p, "box", K.stone, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.3, 0.8, 2*p.half[2] + 0.3); });
        y += SH; }
      // the slate roof: ridge along z (gable ends face the street), as gable() but turned: build with x/z swapped by hand
      var RR = P.rr || 3.2, at = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, K.slate); at.tint = K.slate; var yt = y + 0.6, sl = Math.atan2(RR, hx);
      [-1, 1].forEach(function(e){ kq(at, "box", e > 0 ? K.slate : K.slateD, e*hx/2, yt + RR/2, 0, Math.hypot(hx, RR) + 0.45, 0.24, 2*hz + 0.7, 0, 0, -e*sl); });
      kd(at, "box", K.slateD, 0, yt + RR + 0.04, 0, 0.4, 0.3, 2*hz + 0.8); [-1, 1].forEach(function(e){ kd(at, "prism", K.brick, 0, yt + RR/2, e*(hz - 0.06), 0.14, RR, 2*hx, 0, Math.PI/2, 0); kd(at, "box", K.cream, 0, yt + RR*0.4, e*(hz + 0.05), 1.0, 1.0, 0.08); kd(at, "box", K.lit, 0, yt + RR*0.4, e*(hz + 0.09), 0.7, 0.7, 0.04); });
      var cs = H.near(sts[NS - 1].walls, side*hx, 0); kd(cs, "box", K.brickD, side*(hx + 0.7), y/2 + 2.0, -hz*0.4, 1.4, y + 4.0, 1.4); kd(cs, "box", K.cream, side*(hx + 0.7), y + 4.0, -hz*0.4, 1.7, 0.3, 1.7);
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 4, d:2*hz + 4 };
    };
    // SLOT 2 third building (on the axis behind the headframe): the timber winding-engine house. Four wide corner posts (two of them
    // gone and it goes), two board storeys with tall windows, the winding drum and the engine inside (decor), a gabled roof with a louvre.
    V5_PARTS.wsWindHouse = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 3.6, hz = P.hz || 3.0, SH = P.sh || 4.2, NS = P.ns || 2, y = 0, sts = [];
      var base = addBlock(0, -0.25, 0, 2*hx + 4, 0.5, 2*hz + 4, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 3.6, 0.06, 2*hz + 3.6);
      for(var s2 = 0; s2 < NS; s2++){ var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hz, nx:2, nz:2, pw:0.95, mw:0.95, fl:s2, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.red }); sts.push(st);
        st.walls.forEach(function(w, j){ boards(w, K.red, K.redD); onF(w, "box", K.white, 0, SH/2 - 0.3, L2(w) + 0.1, 0.2, 0.08);
          if(s2 === 0 && w.a1face === "z+"){ onF(w, "box", K.white, 0, -SH/2 + 1.4, 2.3, 2.8, 0.08); onF(w, "box", K.woodD, 0, -SH/2 + 1.3, 2.0, 2.6, 0.1); return; }
          var n = Math.max(1, Math.round(L2(w)/2.4)); for(var q = 0; q < n; q++) win(w, -L2(w)/2 + (q + 0.5)*L2(w)/n, 0.2, 0.9, 1.8, (q + j + s2) % 3 === 0, 0); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.white, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.08, SH, 2*p.half[2] + 0.08); if(!s2) kd(p, "box", K.stone, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.4, 0.7, 2*p.half[2] + 0.4); });
        if(s2 === 0){ var d = st.decks[0]; kd(d, "cyl", K.iron, 0, 1.8, 0, 2.4, 2.6, 2.4, 0, 0, Math.PI/2); kd(d, "cyl", K.headPaint, 0, 1.8, 0, 2.6, 0.2, 2.6, 0, 0, Math.PI/2); kd(d, "ibox", K.ironL, 1.8, 1.0, -0.8, 1.2, 1.8, 1.6); kd(d, "lit", K.lit, 0, SH - 0.7, 0, 0.6, 0.3, 0.6); }
        y += SH; }
      var at = gable(0, 0, y, hx - 0.02, hz - 0.02, 2.6, NS, K.shingle, K.shingleD, K.red);
      kd(at, "box", K.white, 0, y + 3.3, 0, 2.2, 0.9, 1.2); kd(at, "box", K.shingleD, 0, y + 3.85, 0, 2.6, 0.16, 1.6);   // the louvre
      kd(at, "box", K.brickD, hx - 1.0, y + 2.6, -hz + 0.9, 0.9, 4.0, 0.9); kd(at, "box", K.stoneD, hx - 1.0, y + 4.65, -hz + 0.9, 1.1, 0.2, 1.1);   // the boiler stack
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 4, d:2*hz + 4 };
    };
    // ============================================================== WOOD SET (Lịch mở khoá v2, chặng gỗ 1-10)
    // Slot 7 relief: an eight-sided smock windmill. Ground storey: 8 heavy posts round a 12 m octagon (two side by side gone and it tips),
    // a white weatherboarded smock of P.ns tapering storeys (board walls on the four axis faces; the diagonal faces are decor boards riding
    // on the corner posts), the reefing stage round the first floor, the dark boat cap with four lattice sails and the fantail (decor).
    V5_PARTS.wsWindmill = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), r = P.r || 6.2, GH = P.gh || 6.0, SH = P.sh || 4.2, NS = P.ns || 4, y = 0, sts = [];
      var base = addBlock(0, -0.25, 0, 2*r + 5, 0.5, 2*r + 5, "base", {anchor:true}); H.oct(base, K.stone, 0, 0.14, r + 1.6); H.oct(base, K.gravel, 0.14, 0.04, r + 0.6);
      var g = H.octSt({ y0:0, h:GH, r:r, cw:1.15, fl:0, MT:MT, wall:null, dk:0.4, tp:K.woodD, td:K.plankD }); sts.push(g);
      g.posts.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.4, p.spawn.z, 1.6, 0.8, 1.6); kd(p, "ibox", K.iron, p.spawn.x, 2.4, p.spawn.z, 1.2, 0.12, 1.2); });
      // braces between neighbouring ground posts (decor on the first of each pair), sacks and a cart inside
      for(var q = 0; q < 8; q++){ var a = H.near(g.posts, Math.cos(q*Math.PI/4 + Math.PI/8)*r, Math.sin(q*Math.PI/4 + Math.PI/8)*r), b2 = H.near(g.posts, Math.cos((q + 1)*Math.PI/4 + Math.PI/8)*r, Math.sin((q + 1)*Math.PI/4 + Math.PI/8)*r);
        if(a !== b2){ bar(a, K.woodD, a.spawn.x, 1.0, a.spawn.z, b2.spawn.x, GH - 1.0, b2.spawn.z, 0.22); } }
      g.decks.forEach(function(d){ for(var q = 0; q < 4; q++) kd(d, "ibox", 0xE8D9B0, d.spawn.x - 1.2 + q*0.8, 0.5, d.spawn.z, 0.7, 1.0, 0.6); });
      y = GH;
      var ur = P.ur || (r - 0.5); for(var s2 = 0; s2 < NS; s2++){ var rr = ur - s2*(P.taper || 0.55), cW = P.light && s2 % 2 ? K.red : K.white, cC = P.light && s2 % 2 ? K.redD : K.cream;
        var st = H.octSt({ y0:y, h:SH, r:rr, cw:0.6, fl:s2 + 1, MT:MT, wall:"wwall", dk:0.3, tp:cW, td:K.plankD, tw:cW }); sts.push(st);
        st.walls.forEach(function(w){ w.a1face = w.a1f[0] > 0 ? "x+" : w.a1f[0] < 0 ? "x-" : w.a1f[1] > 0 ? "z+" : "z-"; var l = L2(w), hh = SH - 0.4;
          for(var c = 0; c < 9; c++) onF(w, "ibox", c % 2 ? cW : cC, 0, -hh/2 + (c + 0.5)*hh/9, l, hh/9*0.9, 0.05);
          if(s2 % 2 === 0 || w.a1face === "z+") win(w, 0, 0.1, 0.8, 1.1, (s2 + (w.a1face === "z+" ? 1 : 0)) % 2 === 1, 0); });
        // the diagonal faces: weatherboards riding on the corner posts
        for(var q = 0; q < 4; q++){ var an = Math.PI/4 + q*Math.PI/2, fx = Math.cos(an)*(rr - 0.15), fz = Math.sin(an)*(rr - 0.15), host = H.near(st.posts, fx, fz), wd = 2*rr*0.4142 + 0.1;
          kd(host, "box", cW, fx, y + SH/2 - 0.15, fz, 0.16, SH - 0.3, wd, 0, -an, 0); for(var c = 0; c < 5; c++) kd(host, "ibox", cC, fx*1.01, y + 0.4 + c*(SH - 0.8)/4, fz*1.01, 0.17, 0.06, wd, 0, -an, 0); }
        H.oct(st.decks[0], K.woodD, y + SH - 0.15, 0.2, rr + 0.12);
        if(s2 === 0 && !P.light){ var d0 = st.decks[0]; H.oct(d0, K.plank, y - 0.1, 0.16, rr + 1.6); for(var q = 0; q < 16; q++){ var an = q*Math.PI/8; kd(d0, "ibox", K.white, Math.cos(an)*(rr + 1.5), y + 0.5, Math.sin(an)*(rr + 1.5), 0.08, 1.0, 0.08); } H.oct(d0, K.white, y + 1.0, 0.08, rr + 1.55); }   // the reefing stage
        y += SH; }
      // the boat-shaped cap (roof body, member) with the windshaft, four lattice sails facing the street, the fantail at the back
      var rc = ur - NS*(P.taper || 0.55) + 0.4, at = mem("g7roofL", 0, y + 0.35, 0, 2*rc - 0.4, 0.7, 2*rc - 0.4, NS + 1, null, null, K.shingleD); at.tint = K.shingleD;
      if(!P.light) kd(at, "ibush", K.shingleD, 0, y + 0.9, 0, 2*rc + 0.6, 2.6, 2*rc + 1.4); kd(at, "box", K.white, 0, y + 0.35, 0, 2*rc + 0.4, 0.3, 2*rc + 0.4);
      if(P.light){   // the lighthouse lantern: an iron gallery with rails, the glazed lantern room, the red dome and the vent ball
        H.oct(at, K.ink, y + 0.75, 0.16, rc + 1.3); for(var q = 0; q < 16; q++){ var an = q*Math.PI/8; kd(at, "ibox", K.ink, Math.cos(an)*(rc + 1.2), y + 1.35, Math.sin(an)*(rc + 1.2), 0.08, 1.1, 0.08); } H.oct(at, K.ink, y + 1.9, 0.08, rc + 1.25);
        kd(at, "cyl", K.ink, 0, y + 1.0, 0, 2*rc - 0.6, 0.5, 2*rc - 0.6); kd(at, "icyl", 0xCFEFF7, 0, y + 2.6, 0, 2*rc - 1.4, 2.6, 2*rc - 1.4); kd(at, "ibox", 0xFFE48A, 0, y + 2.6, 0, 1.2, 1.4, 1.2);
        for(var q = 0; q < 8; q++){ var an = q*Math.PI/4; kd(at, "ibox", K.ink, Math.cos(an)*(rc - 0.7), y + 2.6, Math.sin(an)*(rc - 0.7), 0.12, 2.6, 0.12); }
        kd(at, "cone", K.red, 0, y + 4.6, 0, 2*rc - 0.6, 1.6, 2*rc - 0.6); kd(at, "icyl", K.ink, 0, y + 5.6, 0, 0.5, 0.5, 0.5); kd(at, "cone", K.ink, 0, y + 6.1, 0, 0.6, 0.6, 0.6);
        window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { light:{ members:blocks.length - n0, top:y + 6.4 } });
        plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*r + 5, d:2*r + 5 }; }
      var hz = rc + 0.9, hy = y + 1.4, SL = P.sail || 10.5; kd(at, "cyl", K.iron, 0, hy, rc*0.5, 0.5, 2.0, 0.5, Math.PI/2, 0, 0); kd(at, "cyl", K.woodD, 0, hy, hz, 1.2, 0.5, 1.2, Math.PI/2, 0, 0);
      for(var q = 0; q < 4; q++){ var an = Math.PI/4 + q*Math.PI/2, ca = Math.cos(an), sa = Math.sin(an), mx = ca*SL/2, my = sa*SL/2;
        kq(at, "box", K.woodD, mx, hy + my, hz + 0.1, SL, 0.3, 0.25, 0, 0, an);   // the stock
        var ox = -sa*0.9, oy = ca*0.9; kq(at, "box", K.white, mx*1.05 + ox, hy + my*1.05 + oy, hz + 0.2, SL*0.78, 1.5, 0.06, 0, 0, an);   // the sail cloth
        for(var c = 0; c < 6; c++){ var t = 0.3 + c*0.12; kq(at, "ibox", K.woodD, ca*SL*t + ox, hy + sa*SL*t + oy, hz + 0.25, 0.08, 1.6, 0.08, 0, 0, an); } }
      kd(at, "box", K.woodD, 0, y + 2.4, -rc - 1.8, 0.2, 0.2, 3.0); kd(at, "cyl", K.white, 0, y + 2.6, -rc - 3.2, 2.2, 0.15, 2.2, 0, 0, Math.PI/2);   // the fantail
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { mill:{ members:blocks.length - n0, top:hy + SL } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*r + 5, d:2*r + 5 };
    };
    // ============================================================== WOOD SET slot 6 "Pier Pavilion" (chain: the pavilion falls along the pier)
    var SEA = { teal:0x5FA89A, tealD:0x3F8476, cream:0xF6EEDB, red:0xD8442E, blue:0x4C8DB0, sand:0xE3D3A8, water:0x4C8DB0, waterL:0x7FB3CF };
    // The pavilion (hero) on its pier head: 3 x 3 timber piles (two side by side gone and it tips), P.ns storeys of white boards with tall
    // arched windows and a verandah, a big teal dome on a drum with four corner turrets, flags; the sea under the pier (decor on the base).
    V5_PARTS.wsPierPavilion = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 5.6, PH = P.ph || 4.0, SH = P.sh || 4.2, NS = P.ns || 3, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 8, 0.5, 2*hx + 8, "base", {anchor:true}); kd(base, "box", SEA.water, 0, 0.03, 0, 2*hx + 7.6, 0.06, 2*hx + 7.6); kd(base, "box", SEA.waterL, 0, 0.065, 0, 2*hx + 5, 0.02, 2*hx + 5);
      var g = H.boxSt({ y0:0, h:PH, hx:hx, hz:hx, nx:P.pn || 3, nz:P.pn || 3, pw:P.pw || 1.0, mw:0.9, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.4, tp:K.woodD, td:K.plankD, split:[2, 2] });
      g.piers.forEach(function(p){ kd(p, "ibox", K.ink, p.spawn.x, 0.5, p.spawn.z, 2*p.half[0] + 0.1, 0.6, 2*p.half[2] + 0.1); kd(p, "ibox", K.white, p.spawn.x, 1.0, p.spawn.z, 2*p.half[0] + 0.06, 0.12, 2*p.half[2] + 0.06); });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, PH, hx - 0.5, K.woodD, 0.22); });
      var g0 = g.decks[0]; kd(g0, "box", K.plank, 0, PH - 0.1, 0, 2*hx + 2.6, 0.16, 2*hx + 2.6);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], c = hx + 1.25; kd(g0, "box", K.white, f[0]*c, PH + 1.0, f[1]*c, X ? 0.1 : 2*c, 0.1, X ? 2*c : 0.1); for(var q = -6; q <= 6; q++) kd(g0, "ibox", K.white, X ? f[0]*c : q*c/6.5, PH + 0.5, X ? q*c/6.5 : f[1]*c, 0.07, 1.0, 0.07); });
      y = PH;
      for(var s2 = 0; s2 < NS; s2++){ var w = hx - 0.6 - s2*0.5, h = s2 ? SH - 0.4 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:w, hz:w, nx:3, nz:3, pw:0.6, mw:0.5, fl:s2 + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.white, td:K.plankD, tw:SEA.cream });
        st.walls.forEach(function(wl, j){ var l = L2(wl); for(var c = 0; c < 7; c++) onF(wl, "ibox", c % 2 ? SEA.cream : K.white, 0, -h/2 + 0.2 + (c + 0.5)*(h - 0.4)/7, l, (h - 0.4)/7*0.9, 0.04);
          onF(wl, "box", SEA.teal, 0, h/2 - 0.35, l + 0.1, 0.25, 0.08); if(l > 1.6){ onF(wl, "box", K.white, 0, 0.05, 1.3, 2.3, 0.07); onF(wl, "box", (j + s2) % 3 === 0 ? K.lit : 0x8FB7D6, 0, 0.0, 1.0, 2.0, 0.09); onF(wl, "box", K.white, 0, 1.05, 1.3, 0.28, 0.08); onF(wl, "ibox", K.white, 0, 0.0, 0.06, 2.0, 0.11); } });
        st.piers.forEach(function(p){ kd(p, "ibox", K.white, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.08, h, 2*p.half[2] + 0.08); });
        kd(st.decks[0], "box", SEA.teal, 0, y + h - 0.1, 0, 2*w + 0.5, 0.22, 2*w + 0.5);
        y += h; }
      // the drum, the dome (roof body + decor), four corner turrets with striped cones, the flags
      var wt = hx - 0.6 - (NS - 1)*0.5, at = mem("g7roofL", 0, y + 0.3, 0, 2*wt - 0.4, 0.6, 2*wt - 0.4, NS + 1, null, null, SEA.teal); at.tint = SEA.teal; var DR = wt - 0.6;
      H.oct(at, K.white, y + 0.6, 1.6, DR); for(var q = 0; q < 8; q++){ var an = q*Math.PI/4 + Math.PI/8; kd(at, "ibox", 0x8FB7D6, Math.cos(an)*(DR + 0.02), y + 1.4, Math.sin(an)*(DR + 0.02), 0.06, 0.9, 0.8, 0, -an, 0); }
      kd(at, "ibush", SEA.teal, 0, y + 2.2, 0, 2*DR + 0.4, 2*DR*0.85, 2*DR + 0.4); kd(at, "ibush", SEA.tealD, 0, y + 2.25, 0, 2*DR + 0.5, 0.3, 2*DR + 0.5);
      kd(at, "icyl", K.white, 0, y + 2.2 + DR*0.85 + 0.6, 0, 0.6, 1.2, 0.6); kd(at, "ibush", K.gold, 0, y + 2.2 + DR*0.85 + 1.4, 0, 0.5, 0.5, 0.5); kd(at, "icyl", K.iron, 0, y + 2.2 + DR*0.85 + 2.4, 0, 0.06, 2.0, 0.06); kd(at, "ibox", SEA.red, 0.5, y + 2.2 + DR*0.85 + 3.0, 0, 1.0, 0.6, 0.04);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(c){ var tx = c[0]*(wt - 0.2), tz = c[1]*(wt - 0.2); kd(at, "icyl", K.white, tx, y + 1.0, tz, 1.2, 2.0, 1.2); for(var q = 0; q < 4; q++) kd(at, "cone", q % 2 ? K.white : SEA.red, tx, y + 2.4 + q*0.5, tz, 1.5 - q*0.32, 0.55, 1.5 - q*0.32); kd(at, "icyl", K.iron, tx, y + 4.6, tz, 0.04, 1.2, 0.04); kd(at, "ibox", SEA.red, tx + 0.3, y + 5.0, tz, 0.6, 0.35, 0.03); });
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { pav:{ members:blocks.length - n0, top:y + 2.2 + DR*0.85 + 3.4 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 8, d:2*hx + 8 };
    };
    // A seaside helter-skelter (side pair): 4 wide legs (two of them gone and it goes), a slender boarded tower of P.ns storeys, the
    // spiral slide wound round it (decor in pieces, each riding the storey it passes), a striped cone roof and a pennant.
    V5_PARTS.wsHelter = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 3.0, LH = P.lh || 4.0, SH = P.sh || 3.4, NS = P.ns || 3, y = 0, sts = [];
      var base = addBlock(0, -0.25, 0, 2*hx + 6, 0.5, 2*hx + 6, "base", {anchor:true}); kd(base, "box", SEA.sand, 0, 0.03, 0, 2*hx + 5.6, 0.06, 2*hx + 5.6);
      var g = H.boxSt({ y0:0, h:LH, hx:hx, hz:hx, nx:2, nz:2, pw:0.95, mw:0.95, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.35, tp:K.woodD, td:K.plankD }); sts.push(g);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, LH, hx - 0.5, K.woodD, 0.2); });
      kd(g.decks[0], "ibox", SEA.red, 0, 1.1, 0, 1.6, 2.2, 1.6); kd(g.decks[0], "ibox", K.white, 0, 2.3, 0, 1.8, 0.2, 1.8);   // the ticket booth inside the legs
      y = LH;
      for(var s2 = 0; s2 < NS; s2++){ var w = hx - 0.5 - s2*0.25;
        var st = H.boxSt({ y0:y, h:SH, hx:w, hz:w, nx:2, nz:2, pw:0.5, mw:0.5, fl:s2 + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.28, tp:K.white, td:K.plankD, tw:SEA.cream }); sts.push(st);
        st.walls.forEach(function(wl){ var l = L2(wl); for(var c = 0; c < 6; c++) onF(wl, "ibox", c % 2 ? SEA.cream : K.white, 0, -SH/2 + 0.15 + (c + 0.5)*(SH - 0.3)/6, l, (SH - 0.3)/6*0.9, 0.04); onF(wl, "box", 0x8FB7D6, 0, 0.2, 0.7, 1.0, 0.08); });
        // the slide: 8 sloped pieces per storey round the tower (red and yellow), each on the deck of this storey
        var d = st.decks[0], R = w + 1.1; for(var q = 0; q < 8; q++){ var an = (s2*8 + q)*Math.PI/4, x1 = Math.cos(an)*R, z1 = Math.sin(an)*R, yy = y + SH - (q + 0.5)*SH/8;
          kq(d, "box", q % 2 ? SEA.red : K.gold, x1, yy, z1, 2*R*0.42 + 0.1, 0.16, 1.0, -an - Math.PI/2, 0, 0.32); kd(d, "ibox", K.white, Math.cos(an)*(R + 0.45), yy + 0.35, Math.sin(an)*(R + 0.45), 0.08, 0.5, 0.08); }
        y += SH; }
      var wt = hx - 0.5 - (NS - 1)*0.25, at = mem("g7roofL", 0, y + 0.25, 0, 2*wt - 0.2, 0.5, 2*wt - 0.2, NS + 1, null, null, SEA.red); at.tint = SEA.red;
      kd(at, "box", K.white, 0, y + 0.6, 0, 2*wt + 0.8, 0.25, 2*wt + 0.8); for(var q = 0; q < 5; q++) kd(at, "cone", q % 2 ? K.white : SEA.red, 0, y + 1.3 + q*0.75, 0, (2*wt + 1.2)*(1 - q/5) + 0.2, 0.8, (2*wt + 1.2)*(1 - q/5) + 0.2);
      kd(at, "icyl", K.iron, 0, y + 5.4, 0, 0.05, 1.6, 0.05); kd(at, "ibox", K.gold, 0.4, y + 5.9, 0, 0.8, 0.4, 0.03);
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 6, d:2*hx + 6 };
    };
    // Slot 6 "Seaside Pier" (05/12 Figma option B): a Victorian bathing pavilion on the pier. 4 timber piles (two side by side gone and it
    // tips that way), P.ns storeys of white boards with blue trim, a striped awning and a balcony rail on the front, a steep gabled roof
    // (decor on a light roof body) with a finial. P.pier > 0 lays that many metres of pier deck over the water along +x (decor on the base).
    V5_PARTS.wsBathHouse = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 2.6, LH = P.lh || 4.0, SH = P.sh || 3.4, NS = P.ns || 3, y = 0, tint = P.tint || SEA.blue;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", SEA.water, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6);
      if(P.pier){ var PL = P.pier; kd(base, "box", SEA.water, PL/2, 0.02, 0, PL + 6, 0.04, 2*hx + 8); kd(base, "box", K.plank, PL/2, 0.35, 0, PL + 2*hx + 4, 0.2, 4.2);
        for(var q = 0; q * 3 < PL + 2*hx + 4; q++){ var xx = -hx - 2 + q*3; kd(base, "ibox", K.woodD, xx, 0.15, -1.9, 0.3, 0.5, 0.3); kd(base, "ibox", K.woodD, xx, 0.15, 1.9, 0.3, 0.5, 0.3); kd(base, "ibox", K.white, xx, 1.0, -2.05, 0.08, 1.1, 0.08); kd(base, "ibox", K.white, xx, 1.0, 2.05, 0.08, 1.1, 0.08); }
        kd(base, "box", K.white, PL/2, 1.5, -2.05, PL + 2*hx + 4, 0.1, 0.1); kd(base, "box", K.white, PL/2, 1.5, 2.05, PL + 2*hx + 4, 0.1, 0.1); }
      var g = H.boxSt({ y0:0, h:LH, hx:hx, hz:hx, nx:2, nz:2, pw:0.95, mw:0.95, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.35, tp:K.woodD, td:K.plankD, split:[2, 2] });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, LH, hx - 0.5, K.woodD, 0.2); });
      y = LH;
      for(var s2 = 0; s2 < NS; s2++){
        var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hx, nx:2, nz:2, pw:0.95, mw:0.6, fl:s2 + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.28, tp:K.white, td:K.plankD, tw:K.white });
        st.walls.forEach(function(wl){ var l = L2(wl); for(var c = 0; c < 7; c++) onF(wl, "ibox", c % 2 ? SEA.cream : K.white, 0, -SH/2 + 0.15 + (c + 0.5)*(SH - 0.3)/7, l, (SH - 0.3)/7*0.9, 0.04);
          onF(wl, "box", tint, 0, SH/2 - 0.2, l + 0.1, 0.22, 0.08); win(wl, 0, 0.2, 0.9, 1.3, s2 % 2 === 1, 0);
          if(wl.a1face === "z+"){ for(var q = 0; q < 6; q++) onF(wl, "box", q % 2 ? K.white : tint, -l/2 + (q + 0.5)*l/6, -0.2, l/6, 0.12, 0.9);   // the striped awning
            onF(wl, "ibox", K.white, 0, -SH/2 + 0.7, l + 0.2, 0.08, 0.7); } });
        st.piers.forEach(function(p){ kd(p, "ibox", tint, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.06, SH, 2*p.half[2] + 0.06); });
        y += SH; }
      var at = mem("g7roofL", 0, y + 0.25, 0, 2*hx - 0.2, 0.5, 2*hx - 0.2, NS + 1, null, null, SEA.blue); at.tint = tint;
      var RH = P.rh || 3.4; kd(at, "prism", tint, 0, y + 0.5 + RH/2, 0, 2*hx + 0.8, RH, 2*hx + 0.8, 0, 0, 0);
      [-1, 1].forEach(function(e){ kd(at, "ibox", K.white, 0, y + 0.55, e*(hx + 0.35), 2*hx + 0.9, 0.16, 0.12); });
      kd(at, "icyl", K.white, 0, y + 0.5 + RH + 0.5, 0, 0.12, 1.0, 0.12); kd(at, "ibox", SEA.red, 0.35, y + RH + 1.3, 0, 0.7, 0.4, 0.03);
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // Slot 7 "Grain Elevators" (05/12 Figma option A): a slender timber grain elevator. 4 legs with knee braces, P.ns tall boarded shaft
    // storeys in the given colour, a white sign band, a ladder and a spout (decor), a gabled headhouse with a cupola on a light roof body.
    // Kept lean (about 33 bodies at ns 3) so twelve fit the level budget.
    V5_PARTS.wsElevator = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 2.6, LH = P.lh || 4.0, SH = P.sh || 5.0, NS = P.ns || 3, y = 0, cw = P.c || K.red, cd = P.cd || K.woodD;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hx + 3, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hx + 2.6);
      var g = H.boxSt({ y0:0, h:LH, hx:hx, hz:hx, nx:2, nz:2, pw:0.9, mw:0.9, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.35, tp:K.woodD, td:K.plankD });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, LH, hx - 0.45, K.woodD, 0.2); });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.3, p.spawn.z, 1.3, 0.6, 1.3); });
      y = LH;
      for(var s2 = 0; s2 < NS; s2++){
        var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hx, nx:2, nz:2, pw:0.6, mw:0.5, fl:s2 + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.28, tp:cd, td:K.plankD, tw:cw });
        st.walls.forEach(function(wl){ var l = L2(wl); boards(wl, cw, cd);
          if(s2 === NS - 1){ onF(wl, "box", K.white, 0, SH/2 - 1.0, l*0.9, 0.9, 0.06); onF(wl, "box", cd, 0, SH/2 - 1.0, l*0.6, 0.18, 0.08); }
          if(wl.a1face === "z+") onF(wl, "ibox", K.ink, l*0.3, 0, 0.12, SH, 0.1); });
        y += SH; }
      var at = mem("g7roofL", 0, y + 0.25, 0, 2*hx - 0.2, 0.5, 2*hx - 0.2, NS + 1, null, null, K.slate); at.tint = K.slate;
      kd(at, "box", cw, 0, y + 1.4, 0, 2*hx*0.7, 2.2, 2*hx*0.8); kd(at, "prism", K.slate, 0, y + 3.1, 0, 2*hx*0.7 + 0.5, 1.4, 2*hx*0.8 + 0.4, 0, 0, 0);
      kd(at, "box", K.white, 0, y + 4.1, 0, 0.9, 0.8, 0.9); kd(at, "cone", K.slateD, 0, y + 4.8, 0, 1.2, 0.6, 1.2);
      kq(at, "box", K.iron, hx + 0.6, y - 2.5, 0, 0.3, 5.5, 0.3, 0, 0, 0.5);   // the spout
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hx + 3 };
    };
    // Slot 8 "Coaling Tower" (05/12 Figma option A): the elevated coal trestle running along +x from its first bent. P.n spans of P.len m,
    // each a 2 x 2 bent of tall timber piles with X braces, a plank deck with a rail line and a hand rail. All spans are one building.
    V5_PARTS.wsTrestle = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), n = P.n || 4, L = P.len || 6, hz = P.hz || 2.6, h = P.h || 10, Lx = n*L;
      var base = addBlock(Lx/2 - L/2, -0.25, 0, Lx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", K.gravel, Lx/2 - L/2, 0.03, 0, Lx + 2.6, 0.06, 2*hz + 2.6);
      for(var k = 0; k < n; k++){ var cx = k*L, nS = blocks.length;
        var st = H.boxSt({ y0:0, h:h, hx:L/2 - 0.05, hz:hz, cx:cx, nx:2, nz:2, pw:0.8, mw:0.8, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.4, tp:K.woodD, td:K.plank });
        [[0, 1], [0, -1]].forEach(function(f){ xface(st, f, 0, h, L/2 - 0.5, K.woodD, 0.2); });
        var d = st.decks[0]; kd(d, "ibox", K.iron, cx, h + 0.05, -0.75, L - 0.1, 0.12, 0.12); kd(d, "ibox", K.iron, cx, h + 0.05, 0.75, L - 0.1, 0.12, 0.12);
        for(var q = -2; q <= 2; q++) kd(d, "ibox", K.woodD, cx + q*L/5, h + 0.0, 0, 0.25, 0.08, 2.2);
        [-1, 1].forEach(function(e){ kd(d, "box", K.white, cx, h + 1.0, e*(hz - 0.05), L - 0.1, 0.08, 0.08); });
        if(P.bg0) bgSet(nS, P.bg0 + k); }
      plain(n0); return { w:Lx + 3, d:2*hz + 3 };
    };
    // The boardwalk (on the axis in front): P.n spans of a plank deck on timber bents (2 piles each), a rail, lamps, two kiosks (decor).
    V5_PARTS.wsBoardwalk = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), n = P.n || 2, L = P.len || 5.5, hx = P.hx || 2.6, h = P.h || 3.0, Lz = n*L;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, Lz + 3, "base", {anchor:true}); kd(base, "box", SEA.water, 0, 0.03, 0, 2*hx + 2.6, 0.06, Lz + 2.6);
      for(var k = 0; k < n; k++){ var cz = -Lz/2 + (k + 0.5)*L, nS = blocks.length;
        var st = H.boxSt({ y0:0, h:h, hx:hx, hz:L/2 - 0.05, cz:cz, nx:2, nz:2, pw:0.7, mw:0.7, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.35, tp:K.woodD, td:K.plank });
        var d = st.decks[0]; for(var q = -3; q <= 3; q++) kd(d, "ibox", K.plankD, q*hx/3.5, h - 0.02, cz, 0.08, 0.04, L - 0.2);
        [-1, 1].forEach(function(e){ kd(d, "box", K.white, e*(hx - 0.05), h + 0.9, cz, 0.08, 0.08, L - 0.1); for(var q = -2; q <= 2; q++) kd(d, "ibox", K.white, e*(hx - 0.05), h + 0.45, cz + q*L/5, 0.06, 0.9, 0.06); });
        kd(d, "icyl", K.ink, hx - 0.2, h + 1.6, cz, 0.08, 3.2, 0.08); kd(d, "lit", K.lit, hx - 0.2, h + 3.3, cz, 0.35, 0.35, 0.35);
        if(k === n - 1){ kd(d, "ibox", SEA.red, -hx*0.4, h + 1.0, cz, 1.4, 2.0, 1.4); kd(d, "cone", K.white, -hx*0.4, h + 2.5, cz, 2.0, 1.0, 2.0); }
        if(P.bg0) bgSet(nS, P.bg0 + k); }
      plain(n0); return { w:2*hx + 3, d:Lz + 3 };
    };
    // ============================================================== WOOD SET slot 9 "Water Tower" (the Wrecking Ball is taught here)
    // A tall timber railway water tower: 4 wide legs (two of them gone and it goes), P.ns braced trestle storeys, a deck with a rail, the
    // big stave tank (a roof-body member carries it: heavy, high, apart: the Ball's target) with iron hoops, a conical cap, the spout.
    V5_PARTS.wsWaterTower = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 4.2, LH = P.lh || 4.6, SH = P.sh || 4.6, NS = P.ns || 4, y = 0, sts = [];
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6);
      [-1, 1].forEach(function(e){ kd(base, "box", K.iron, e*0.72, 0.1, hx + 2.0, 0.12, 0.08, 2*hx + 4.0); }); for(var q = -5; q <= 5; q++) kd(base, "ibox", K.woodD, 0, 0.06, q*0.8, 2.0, 0.06, 0.24);   // the track under it
      for(var s2 = 0; s2 <= NS; s2++){ var w = hx - s2*0.28, h = s2 ? SH : LH;
        var gx = !s2 && P.gx ? P.gx : w, st = H.boxSt({ y0:y, h:h, hx:gx, hz:gx, nx:s2 || !P.gx ? 2 : 3, nz:s2 || !P.gx ? 2 : 3, pw:s2 ? 0.75 : 1.1, mw:s2 ? 0.75 : 1.0, fl:s2, MT:MT, deck:"mdW", skin:"open", dk:0.32, tp:K.woodD, td:K.plankD }); sts.push(st);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(st, f, y, h, gx - 0.45, K.plank, 0.24); });
        st.piers.forEach(function(p){ if(!s2) kd(p, "box", K.stone, p.spawn.x, 0.4, p.spawn.z, 1.7, 0.8, 1.7); kd(p, "ibox", K.iron, p.spawn.x, y + 0.6, p.spawn.z, 2*p.half[0] + 0.06, 0.12, 2*p.half[2] + 0.06); });
        kd(st.decks[0], "box", K.plank, 0, y + h - 0.1, 0, 2*gx + 0.3, 0.12, 2*gx + 0.3);
        y += h; }
      // the gallery deck round the tank, its rail and a ladder up the front
      var top = sts[NS].decks[0], wt = hx - NS*0.28; kd(top, "box", K.plankD, 0, y + 0.05, 0, 2*wt + 2.4, 0.2, 2*wt + 2.4);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], c = wt + 1.15; kd(top, "box", K.white, f[0]*c, y + 1.0, f[1]*c, X ? 0.08 : 2*c, 0.08, X ? 2*c : 0.08); for(var q = -4; q <= 4; q++) kd(top, "ibox", K.white, X ? f[0]*c : q*c/4.5, y + 0.55, X ? q*c/4.5 : f[1]*c, 0.06, 0.9, 0.06); });
      for(var q = 0; q < 14; q++) kd(top, "ibox", K.iron, 0.6, 1.0 + q*(y - 1.0)/14, hx + 0.35, 0.8, 0.06, 0.06); [-1, 1].forEach(function(e){ kd(top, "icyl", K.iron, 0.6 + e*0.4, y/2, hx + 0.35, 0.05, y, 0.05); });
      // the tank: a member (heavy timber body) with staves and hoops as decor, the cap and finial, the spout swung toward the track
      var TR = P.tr || 4.4, TH = P.th || 5.0, TMH = P.tmh || 1.0, tank = mem("g7roofL", 0, y + TMH/2, 0, 2*TR*0.86, TMH, 2*TR*0.86, NS + 1, null, null, K.wood);   // P.tmh (Level 10/12): the tank body's member height; 1.0 = the old light cap, up to TH fills the stave tank (Ball target) tank.tint = K.wood;
      kd(tank, "cyl", K.wood, 0, y + 0.2 + TH/2, 0, 2*TR, TH, 2*TR); for(var q = 0; q < 24; q++){ var an = q*Math.PI/12; kd(tank, "ibox", q % 2 ? K.woodD : K.plank, Math.cos(an)*TR, y + 0.2 + TH/2, Math.sin(an)*TR, 0.1, TH, 2*TR*0.26, 0, -an, 0); }
      for(var q = 0; q < 4; q++) kd(tank, "cyl", K.iron, 0, y + 0.7 + q*(TH - 1.0)/3, 0, 2*TR + 0.16, 0.14, 2*TR + 0.16);
      kd(tank, "cone", K.shingleD, 0, y + 0.2 + TH + 1.3, 0, 2*TR + 0.9, 2.6, 2*TR + 0.9); kd(tank, "cyl", K.shingle, 0, y + 0.2 + TH + 0.1, 0, 2*TR + 1.0, 0.25, 2*TR + 1.0);
      kd(tank, "ibush", K.gold, 0, y + TH + 3.0, 0, 0.45, 0.45, 0.45); kd(tank, "icyl", K.iron, 0, y + TH + 3.8, 0, 0.06, 1.4, 0.06);
      kq(tank, "box", K.iron, 0, y + 0.8, TR + 1.6, 0.6, 0.6, 3.4, 0, -0.5, 0); kd(tank, "icyl", K.iron, 0, y - 0.5, TR + 3.0, 0.08, 2.4, 0.08);   // the spout and its chain
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { tank:{ members:blocks.length - n0, top:y + TH + 4.5 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // ============================================================== CHAPTER 51-60 "Rơi trước" · 51 "Water Tower Hill" (Figma opt A)
    // A 1930s reinforced-concrete water tower: 8 grey concrete legs round a 10 m square (5 m apart: one TNT one leg; two side by side
    // gone -> it tips that way), P.ns open storeys tied by ring beams (concrete decks), a gallery deck, and the TANK: one heavy vault
    // member (hard7v) that shrugs off TNT while it stands (L.drop7) and cracks once it has fallen. Decor: drum staves, hoops, the
    // conical cap with its vent, the gallery rail, a zig-zag stair on the front face, pipe down the axis, leg plinths.
    // ============================================================== CITY BLOCK (Khai 07/12: "các toà nhà là được rồi", 20+ TNT from L12)
    // A plain city building of the slot's material: P.mat "brick" (brick piers, bkw walls, gable roof) / "concrete" (concrete posts, cpan
    // walls, flat roof with parapet, stair hut) / "wood" (wpost, wwall, gable). P.nx x P.nz ground piers (corners + mids: one TNT one
    // pier when they are >= 5 m apart), shop fronts on the ground storey (awning, sign, glazing as decor on the walls), P.ns storeys of
    // windows (lit / dark, sills, cornices every storey), balconies on concrete fronts. Every structural box is a member; the rest decor.
    var BLK = { brick:{ mat:"brick", deck:"mdB", wall:"bkw", tp:K.brickD, tw:K.brick, tw2:K.brickL, trim:K.cream, roof:K.slate, roofD:K.slateD },
      concrete:{ mat:"concrete", deck:"mdC", wall:"cpan", tp:0xA9ACB0, tw:0xD9D4C8, tw2:0xC9C3B5, trim:K.white, roof:0x8E9196, roofD:0x6F7378 },
      wood:{ mat:"wood", deck:"mdW", wall:"wwall", tp:K.woodD, tw:K.wood, tw2:K.woodL, trim:K.cream, roof:K.shingle, roofD:K.shingleD } };
    var SHOP = [0x2F6FB0, 0x3F6F55, 0xB8432F, 0xE8B23A, 0x6A4C93];
    V5_PARTS.wsBlock = function(P){
      var n0 = blocks.length, C = BLK[P.mat || "brick"], MT = api.mat(C.mat), hx = P.hx || 5.0, hz = P.hz || 4.0, SH = P.sh || 3.6, NS = P.ns || 5, y = 0;
      var nx = P.nx || (hx >= 6 ? 3 : 2), nz = P.nz || 2, tint = P.tint || C.tw, sid = (P.seed || 0) % SHOP.length;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      for(var s2 = 0; s2 < NS; s2++){ var gr = s2 === 0, h = gr ? SH + 0.6 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:nx, nz:nz, pw:gr ? (P.gpw || 1.0) : 0.8, mw:gr ? (P.gpw ? P.gpw*0.95 : 0.9) : 0.7, fl:s2, MT:MT, deck:C.deck, skin:"wall", mat:C.mat, wall:C.wall, dk:0.35, tp:C.tp, td:C.tp, tw:tint });
        st.walls.forEach(function(wl, j){ var l = L2(wl); onF(wl, "box", (s2 + j) % 2 ? tint : C.tw2, 0, 0, l, h - 0.1, 0.03); onF(wl, "box", C.trim, 0, h/2 - 0.2, l + 0.12, 0.22, 0.08);
          if(gr && (wl.a1face === "z+" || P.shop2)){ onF(wl, "box", K.glassD, 0, -0.2, l - 0.5, h - 1.6, 0.06); onF(wl, "box", K.lit, 0, -0.3, l - 0.9, h - 2.0, 0.08);
            onF(wl, "box", SHOP[(sid + j) % SHOP.length], 0, h/2 - 0.75, l, 0.7, 0.14); onF(wl, "box", K.white, 0, h/2 - 0.75, l*0.5, 0.36, 0.17); return; }
          var n = Math.max(1, Math.round(l/1.9)); for(var q = 0; q < n; q++){ var u = -l/2 + (q + 0.5)*l/n; win(wl, u, 0.15, 0.85, 1.45, (q*7 + j*3 + s2*5 + (P.seed || 0)) % 4 === 0);
            if(C.mat === "concrete" && !gr && wl.a1face === "z+" && q % 2 === 0) onF(wl, "box", C.trim, u, -h/2 + 0.55, 1.5, 0.12, 0.9); } });
        st.piers.forEach(function(p){ kd(p, "ibox", C.tp, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.08, h, 2*p.half[2] + 0.08); if(gr) kd(p, "box", K.stoneD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3); });
        y += h; }
      if(C.mat === "concrete" || P.flat){ var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, C.roof); rf.tint = C.roof;
        kd(rf, "box", C.trim, 0, y + 0.9, hz - 0.1, 2*hx, 0.7, 0.2); kd(rf, "box", C.trim, 0, y + 0.9, -hz + 0.1, 2*hx, 0.7, 0.2); kd(rf, "box", C.trim, hx - 0.1, y + 0.9, 0, 0.2, 0.7, 2*hz); kd(rf, "box", C.trim, -hx + 0.1, y + 0.9, 0, 0.2, 0.7, 2*hz);
        kd(rf, "box", C.roofD, -hx*0.4, y + 1.6, -hz*0.3, 2.2, 2.0, 2.0); kd(rf, "box", K.glassD, -hx*0.4, y + 1.4, -hz*0.3 + 1.02, 0.8, 1.2, 0.04); kd(rf, "box", K.iron, hx*0.45, y + 1.0, hz*0.2, 1.2, 0.8, 1.2); }
      else gable(0, 0, y, hx, hz, P.rr || 2.4, NS, C.roof, C.roofD);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { block:{ members:blocks.length - n0, top:y + 3 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };
    // ============================================================== CH12-20 · 12 "Lakeside Tower" (Figma CH12-20 opt-12 B)
    // An 1890s Chicago-school brick skyscraper (inspired, not a copy): a two-storey granite base on 8 piers round a P.hx x P.hz plan
    // (5 m apart: one TNT one pier; two side by side gone -> it tips that way), P.ns orange-brick storeys (4 corner piers, brick walls,
    // a deck), two projecting bay-window strips up the front, white stone bands every 4 storeys, an arcaded top storey, a deep cornice,
    // a flat roof with parapet and a brick stair hut. Structure = members, the rest decor on them.
    V5_PARTS.wsSkyscraper = function(P){
      var n0 = blocks.length, MT = api.mat("brick"), hx = P.hx || 5.0, hz = P.hz || 4.5, SH = P.sh || 3.6, NS = P.ns || 16, y = 0, sts = [];
      var br = P.tint || 0xC2643C, brD = 0x9C4A2B, brL = 0xD27A4E, gran = 0xB9B2A6, granD = 0x8E877C, stone = 0xEFE6D2;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      for(var s2 = 0; s2 < NS; s2++){ var gb = s2 < 2, h = s2 === 0 ? SH + 0.8 : SH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:gb ? (s2 === 0 && P.gnx || 3) : (P.unx || 2), nz:gb ? (s2 === 0 && P.gnz || 3) : 2, pw:gb ? (s2 === 0 && P.gpw || 1.1) : (P.pw || 1.2), mw:gb ? (s2 === 0 && P.gpw ? P.gpw*0.95 : 1.0) : (P.pw || 1.2)*0.9, fl:s2, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.35, tp:gb ? granD : brD, td:brD, tw:gb ? gran : br }); sts.push(st);
        st.walls.forEach(function(wl, j){ var l = L2(wl), fr = wl.a1face === "z+";
          onF(wl, "box", gb ? gran : ((s2 + j) % 2 ? br : brL), 0, 0, l, h - 0.1, 0.03);
          if(gb){ var n = Math.max(1, Math.round(l/2.6)); for(var q = 0; q < n; q++){ var u = -l/2 + (q + 0.5)*l/n; onF(wl, "box", granD, u, -0.2, 1.9, h - 1.2, 0.06); onF(wl, "box", s2 === 0 ? K.lit : K.glassD, u, -0.3, 1.5, h - 1.6, 0.08); } if(s2 === 0 && fr) onF(wl, "box", 0x2F5D62, 0, h/2 - 0.5, l, 0.5, 0.12); return; }
          var n2 = Math.max(2, Math.round(l/1.6)), top = s2 === NS - 1; for(var q = 0; q < n2; q++){ var u = -l/2 + (q + 0.5)*l/n2;
            if(top){ onF(wl, "box", stone, u, 0.2, 1.0, 1.9, 0.07); onF(wl, "box", (q + j) % 3 ? K.glassD : K.lit, u, 0.1, 0.7, 1.5, 0.09); onF(wl, "box", stone, u, 1.05, 0.85, 0.25, 0.12); }
            else win(wl, u, 0.15, 0.7, 1.55, (q*5 + j*3 + s2*7) % 5 === 0); }
          if(s2 % 4 === 1) onF(wl, "box", stone, 0, h/2 - 0.15, l + 0.2, 0.3, 0.1);
          if(fr && !top) [-1, 1].forEach(function(e){ onF(wl, "box", brD, e*l*0.27, 0, 2.2, h, 0.5); onF(wl, "box", K.glassD, e*l*0.27, 0.1, 1.6, 1.5, 0.55); onF(wl, "box", stone, e*l*0.27, -h/2 + 0.2, 2.3, 0.14, 0.6); }); });
        st.piers.forEach(function(p){ kd(p, "ibox", gb ? granD : brD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.1, h, 2*p.half[2] + 0.1); if(s2 === 0) kd(p, "box", granD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4); });
        y += h; }
      // the cornice, parapet, stair hut, flagpole (decor on the roof member)
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS, null, null, brD); rf.tint = brD;
      kd(rf, "box", stone, 0, y + 0.2, 0, 2*hx + 1.4, 0.5, 2*hz + 1.4); kd(rf, "box", brD, 0, y + 0.6, 0, 2*hx + 1.0, 0.35, 2*hz + 1.0);
      [[0, hz], [0, -hz], [hx, 0], [-hx, 0]].forEach(function(c){ var X = c[0] !== 0; kd(rf, "box", brL, c[0]*0.98, y + 1.2, c[1]*0.98, X ? 0.3 : 2*hx, 0.9, X ? 2*hz : 0.3); });
      kd(rf, "box", brD, -hx*0.35, y + 1.9, -hz*0.3, 2.6, 2.6, 2.4); kd(rf, "box", stone, -hx*0.35, y + 3.25, -hz*0.3, 2.9, 0.2, 2.7); kd(rf, "icyl", K.iron, hx*0.5, y + 3.0, hz*0.4, 0.07, 4.6, 0.07); kd(rf, "box", 0x2F6FB0, hx*0.5 + 0.55, y + 4.8, hz*0.4, 1.0, 0.6, 0.04);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { sky:{ members:blocks.length - n0, top:y + 5.3 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 3, d:2*hz + 3 };
    };
    // ============================================================== CHAPTER 51-60 · 52 "Twin Hoppers" (Figma opt B)
    // An ore hopper on a concrete trestle: 4 thick grey legs round a P.hx square (6.4 m apart: one TNT one leg; two on one side gone ->
    // it tips that way), P.ns braced storeys (X-braces and girts as decor on the legs), a walkway deck, the BIN: one heavy member (hard7e,
    // L.drop7) under the rust-red plated box with its pyramid hopper bottom, chute and the gabled hut on top (decor on the bin).
    V5_PARTS.wsHopper = function(P){
      var n0 = blocks.length, MT = api.mat("concrete"), hx = P.hx || 3.2, LH = P.lh || 5.0, SH = P.sh || 5.2, NS = P.ns || 4, y = 0, sts = [];
      var conc = 0xA9ACB0, concD = 0x83878D, rust = 0xB4472E, rustD = 0x8A3522, rustL = 0xC8613F, yel = 0xE3B53A;
      var base = addBlock(0, -0.25, 0, 2*hx + 4, 0.5, 2*hx + 4, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 3.6, 0.06, 2*hx + 3.6);
      for(var s2 = 0; s2 <= NS; s2++){ var h = s2 ? SH : LH, w = hx - s2*0.1;
        var st = H.boxSt({ y0:y, h:h, hx:w, hz:w, nx:2, nz:2, pw:s2 ? 0.85 : (P.lw || 1.2), mw:s2 ? 0.85 : (P.lw || 1.2), fl:s2, MT:MT, deck:"mdC", skin:"open", dk:0.4, tp:conc, td:concD }); sts.push(st);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(st, f, y, h, w - 0.4, K.ironL, 0.22); });
        st.piers.forEach(function(p){ if(!s2) kd(p, "box", concD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.6, 0.8, 2*p.half[2] + 0.6); kd(p, "ibox", concD, p.spawn.x, y + h - 0.25, p.spawn.z, 2*p.half[0] + 0.14, 0.3, 2*p.half[2] + 0.14); });
        y += h; }
      var top = sts[NS].decks[0], wt = hx - NS*0.1, gr = wt + 1.0; kd(top, "box", concD, 0, y + 0.1, 0, 2*gr, 0.25, 2*gr);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(top, "box", yel, f[0]*gr, y + 1.05, f[1]*gr, X ? 0.08 : 2*gr, 0.08, X ? 2*gr : 0.08);
        for(var q = -4; q <= 4; q++) kd(top, "ibox", yel, X ? f[0]*gr : q*gr/4.5, y + 0.6, X ? q*gr/4.5 : f[1]*gr, 0.06, 0.9, 0.06); });
      // the bin: one heavy member; plated box, pyramid bottom hanging into the trestle, chute, roof hut
      var BW = P.bw || (wt + 0.6), BH = P.bh || 6.0, by = y + 0.25, bin = mem("hard7e", 0, by + 2.0, 0, 2*BW*0.7, 4.0, 2*BW*0.7, NS + 1, null, null, rust); bin.tint = rust;
      kd(bin, "box", rust, 0, by + BH/2, 0, 2*BW, BH, 2*BW);
      for(var q = -2; q <= 2; q++){ kd(bin, "ibox", rustD, q*BW/2.5, by + BH/2, BW + 0.04, 0.12, BH, 0.1); kd(bin, "ibox", rustD, BW + 0.04, by + BH/2, q*BW/2.5, 0.1, BH, 0.12); kd(bin, "ibox", rustD, -BW - 0.04, by + BH/2, q*BW/2.5, 0.1, BH, 0.12); kd(bin, "ibox", rustD, q*BW/2.5, by + BH/2, -BW - 0.04, 0.12, BH, 0.1); }
      for(var q = 1; q < 3; q++) kd(bin, "box", rustL, 0, by + q*BH/3, 0, 2*BW + 0.12, 0.14, 2*BW + 0.12);
      kd(bin, "cone", rustD, 0, by - 1.5, 0, 2*BW*1.15, 3.0, 2*BW*1.15, Math.PI, Math.PI/4, 0); kd(bin, "box", K.iron, 0, by - 3.6, 0, 0.9, 1.2, 0.9);
      kq(bin, "box", K.iron, 0, by - 4.4, 1.2, 0.7, 0.5, 2.6, 0.5, 0, 0);   // the chute
      kd(bin, "box", 0x9AA1A8, 0, by + BH + 1.3, 0, 3.2, 2.6, 2.6); kd(bin, "prism", 0x6E767E, 0, by + BH + 3.1, 0, 3.6, 1.1, 3.0, 0, Math.PI/2, 0);
      kd(bin, "box", K.glassD, 0, by + BH + 1.5, 1.33, 1.0, 0.8, 0.06); kd(bin, "box", K.white, 0, by + BH + 1.5, 1.34, 1.2, 1.0, 0.04);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { hopper:{ members:blocks.length - n0, top:by + BH + 3.7 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 4, d:2*hx + 4 };
    };
    V5_PARTS.wsConcWater = function(P){
      var n0 = blocks.length, MT = api.mat("concrete"), hx = P.hx || 5.0, LH = P.lh || 5.0, SH = P.sh || 5.6, NS = P.ns || 4, y = 0, sts = [];
      var conc = 0xB4B6B8, concD = 0x8E9196, concL = 0xCFD1D3;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6);
      for(var s2 = 0; s2 <= NS; s2++){ var h = s2 ? SH : LH;
        var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hx, nx:3, nz:3, pw:s2 ? 0.8 : (P.lw || 1.0), mw:s2 ? 0.8 : (P.lw || 1.0)*0.95, fl:s2, MT:MT, deck:"mdC", skin:"open", dk:0.45, tp:conc, td:concD }); sts.push(st);
        st.piers.forEach(function(p){ if(!s2) kd(p, "box", concD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.5, 0.7, 2*p.half[2] + 0.5);
          kd(p, "ibox", concL, p.spawn.x, y + h - 0.3, p.spawn.z, 2*p.half[0] + 0.12, 0.25, 2*p.half[2] + 0.12); });
        st.decks.forEach(function(d){ kd(d, "box", concD, 0, y + h - 0.05, 0, 2*hx + 0.5, 0.5, 2*hx + 0.5); kd(d, "ibox", concL, 0, y + h + 0.22, 0, 2*hx + 0.6, 0.06, 2*hx + 0.6); });
        y += h; }
      // the zig-zag stair up the front face (decor on the ground-storey and upper decks) and the pipe down the axis
      var d0 = sts[0].decks[0], fz = hx + 0.9;
      for(var q = 0; q < NS + 1; q++){ var yy = q ? LH + (q - 1)*SH : 0, hh = q ? SH : LH, dd = sts[q].decks[0], e = q % 2 ? 1 : -1;
        kq(dd, "box", K.ironL, 0, yy + hh/2, fz, 0.9, 0.12, Math.hypot(hh, 2*hx - 1.4), Math.atan2(hh, 2*hx - 1.4)*e, 0, 0);
        kd(dd, "box", K.iron, 0, yy + hh - 0.05, fz, 2*hx - 1.0, 0.1, 1.1); kd(dd, "ibox", K.white, 0, yy + hh + 0.5, fz + 0.5, 2*hx - 1.0, 0.06, 0.06); }
      kd(d0, "icyl", concD, 0, y/2, 0, 0.5, y, 0.5);
      // the gallery round the tank foot, its rail
      var top = sts[NS].decks[0], gr = hx + 1.3; kd(top, "box", concD, 0, y + 0.15, 0, 2*gr, 0.3, 2*gr);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(top, "box", K.white, f[0]*gr, y + 1.1, f[1]*gr, X ? 0.08 : 2*gr, 0.08, X ? 2*gr : 0.08);
        for(var q = -5; q <= 5; q++) kd(top, "ibox", K.white, X ? f[0]*gr : q*gr/5.5, y + 0.65, X ? q*gr/5.5 : f[1]*gr, 0.06, 0.9, 0.06); });
      // the tank: ONE heavy vault member (drop7 key); the drum, staves, hoops, cap and vent ride on it
      var TR = P.tr || 5.6, TH = P.th || 7.0, ty = y + 0.3, tank = mem(P.tk || "hard7e", 0, ty + (P.tmh || 4.0)/2, 0, 2*TR*(P.tmw || 0.55), P.tmh || 4.0, 2*TR*(P.tmw || 0.55), NS + 1, null, null, conc); tank.tint = conc;
      kd(tank, "cyl", concL, 0, ty + TH/2, 0, 2*TR, TH, 2*TR);
      for(var q = 0; q < 24; q++){ var an = q*Math.PI/12; kd(tank, "ibox", q % 2 ? conc : concL, Math.cos(an)*TR, ty + TH/2, Math.sin(an)*TR, 0.12, TH - 0.2, 2*TR*0.24, 0, -an, 0); }
      for(var q = 0; q < 3; q++) kd(tank, "cyl", concD, 0, ty + 0.4 + q*(TH - 0.8)/2, 0, 2*TR + 0.2, 0.3, 2*TR + 0.2);
      kd(tank, "cone", concD, 0, ty + TH + 1.5, 0, 2*TR + 0.4, 3.0, 2*TR + 0.4); kd(tank, "cyl", conc, 0, ty + TH + 3.3, 0, 1.4, 0.8, 1.4); kd(tank, "cyl", concD, 0, ty + TH + 3.8, 0, 1.8, 0.2, 1.8);
      kd(tank, "box", K.white, 0, ty + TH*0.6, TR + 0.05, 3.6, 1.0, 0.08); kd(tank, "box", 0x2F6FB0, 0, ty + TH*0.6, TR + 0.1, 3.3, 0.75, 0.06);   // the water-board plate
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { cwater:{ members:blocks.length - n0, top:ty + TH + 3.9 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // ============================================================== WOOD SET slot 10 "Fire Lookout" (aim the fall: wrap of the wood stage)
    // A tall timber fire-lookout: 8 ground legs round an 11 m square (two side by side and it tips that way), P.ns tapering braced trestle
    // storeys with a zig-zag stair, the glazed cab (board walls with a window band), its catwalk, a pyramid shingle roof, the fire finder.
    V5_PARTS.wsLookout = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 5.6, GH = P.gh || 5.0, SH = P.sh || 5.2, NS = P.ns || 4, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hx + 5, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hx + 4.6);
      var g = H.boxSt({ y0:0, h:GH, hx:hx, hz:hx, nx:3, nz:3, pw:1.1, mw:1.0, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.4, tp:K.logD, td:K.plankD, split:[2, 2] });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.35, p.spawn.z, 1.7, 0.7, 1.7); kd(p, "ibox", K.iron, p.spawn.x, 1.8, p.spawn.z, 2*p.half[0] + 0.06, 0.12, 2*p.half[2] + 0.06); });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, GH, hx - 0.5, K.plank, 0.26); });
      kd(g.decks[0], "box", K.plank, 0, GH - 0.1, 0, 2*hx + 0.4, 0.14, 2*hx + 0.4);
      y = GH; var hs = hx - 0.6;
      for(var s2 = 0; s2 < NS; s2++){ var w = hs - s2*0.55;
        var st = H.boxSt({ y0:y, h:SH, hx:w, hz:w, nx:2, nz:2, pw:0.9, mw:0.9, fl:s2 + 1, MT:MT, deck:"mdW", skin:"open", dk:0.3, tp:K.woodD, td:K.plankD });
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(st, f, y, SH, w - 0.45, K.plank, 0.22); });
        var d = st.decks[0]; kd(d, "box", K.plank, 0, y + SH - 0.1, 0, 2*w + 0.4, 0.12, 2*w + 0.4);
        for(var q = 0; q < 6; q++){ var t = q/5, xx = (s2 % 2 ? 1 : -1)*(w*0.55 - t*w*1.1); kd(d, "ibox", K.woodL, xx, y + 0.4 + t*(SH - 0.9), w*0.3, 0.9, 0.1, 0.7); }   // the stair flights
        y += SH; }
      // the cab: board walls with a window band on four posts, the catwalk and its rail, the pyramid roof body and the fire finder
      var wc = hs - NS*0.55 + 0.3, CH = 3.2, cab = H.boxSt({ y0:y, h:CH, hx:wc, hz:wc, nx:2, nz:2, pw:0.45, mw:0.45, fl:NS + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.28, tp:K.woodD, td:K.plankD, tw:K.green });
      cab.walls.forEach(function(wl, j){ var l = L2(wl); onF(wl, "box", K.greenD, 0, -CH*0.32, l, 0.9, 0.06); onF(wl, "box", K.cream, 0, -CH*0.12, l, 0.1, 0.08); for(var q = -1; q <= 1; q++) win(wl, q*l/3.2, CH*0.15, l/3.6, 1.05, j === 0 && q === 0, 0); });
      var c0 = cab.decks[0], dk0 = H.near(st.decks, 0, 0), cw = wc + 1.0;
      kd(dk0, "box", K.woodL, 0, y - 0.08, 0, 2*cw, 0.16, 2*cw); [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(dk0, "box", K.white, f[0]*cw, y + 0.95, f[1]*cw, X ? 0.08 : 2*cw, 0.1, X ? 2*cw : 0.08); for(var q = -3; q <= 3; q++) kd(dk0, "ibox", K.white, X ? f[0]*cw : q*cw/3.3, y + 0.48, X ? q*cw/3.3 : f[1]*cw, 0.07, 0.96, 0.07); });
      kd(c0, "ibox", K.woodL, 0, y + 0.55, 0, 1.0, 0.9, 1.0); kd(c0, "icyl", K.cream, 0, y + 1.05, 0, 0.9, 0.06, 0.9); kd(c0, "lit", K.lit, 0, y + CH - 0.5, 0, 0.5, 0.35, 0.5);
      y += CH;
      var at = mem("g7roofL", 0, y + 0.35, 0, 2*wc - 0.1, 0.7, 2*wc - 0.1, NS + 2, null, null, K.shingle); at.tint = K.shingle;
      kd(at, "box", K.woodD, 0, y + 0.72, 0, 2*wc + 1.8, 0.14, 2*wc + 1.8); kd(at, "cone", K.shingle, 0, y + 1.9, 0, 2*wc + 1.6, 2.4, 2*wc + 1.6); kd(at, "cone", K.shingleD, 0, y + 2.9, 0, 1.1, 0.6, 1.1);
      kd(at, "icyl", K.iron, 0, y + 3.8, 0, 0.06, 1.6, 0.06); kd(at, "ibox", K.gold, 0.25, y + 4.2, 0, 0.6, 0.18, 0.04); kd(dk0, "icyl", K.white, cw, y + 0.8, cw, 0.08, 3.2, 0.08); kd(dk0, "ibox", 0xD8442E, cw + 0.45, y + 1.95, cw, 0.9, 0.55, 0.03);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { look:{ members:blocks.length - n0, top:y + 4.5 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hx + 5 };
    };
    // ============================================================== BRICK SET slot 13 "Market House" (timber on brick: break the brick first)
    // A half-timbered market house on an open brick arcade: 8 brick piers round a 12 x 11 m ground (two side by side gone and the timber
    // hall comes down that way), arch heads on the deck, two jettied timber storeys with cream infill and windows, a steep tiled roof
    // with dormers and a white bell cupola; market stalls under the arcade.
    V5_PARTS.wsMarketHouse = function(P){
      var n0 = blocks.length, hx = P.hx || 6.0, hz = P.hz || 5.6, AH = P.ah || 5.4, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hz + 5, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hz + 4.6);
      var g = H.boxSt({ y0:0, h:AH, hx:hx, hz:hz, nx:3, nz:3, pw:1.35, mw:1.25, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"open", dk:0.45, tp:K.brick, td:K.brickD, split:[2, 2] });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.3, 0.8, 2*p.half[2] + 0.3); kd(p, "box", K.cream, p.spawn.x, AH - 0.9, p.spawn.z, 2*p.half[0] + 0.2, 0.28, 2*p.half[2] + 0.2);
        for(var q = 0; q < 6; q++) kd(p, "ibox", K.brickD, p.spawn.x, 1.1 + q*0.58, p.spawn.z, 2*p.half[0] + 0.02, 0.05, 2*p.half[2] + 0.02); });
      [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(f){ var X = !!f[0], half = X ? hz : hx; [-1, 1].forEach(function(e){ var u = e*half/2, fx = X ? f[0]*(hx - 0.25) : u, fz = X ? u : f[1]*(hz - 0.25), d = H.near(g.decks, fx, fz), sp = half/2 - 1.0;
        for(var q = 0; q < 7; q++){ var an = Math.PI*(q + 0.5)/7, uu = u - Math.cos(an)*sp, v = AH - 2.2 + Math.sin(an)*sp*0.5; kd(d, "ibox", q % 2 ? K.brick : K.brickL, X ? fx : uu, v, X ? uu : fz, X ? 0.5 : 0.7, 0.5, X ? 0.7 : 0.5); }
        kd(d, "box", K.brick, fx, AH - 0.9, fz, X ? 0.5 : 2*sp + 0.6, 1.0, X ? 2*sp + 0.6 : 0.5); kd(d, "box", K.cream, fx + (X ? f[0]*0.28 : 0), AH - 1.6, fz + (X ? 0 : f[1]*0.28), X ? 0.06 : 0.45, 0.6, X ? 0.45 : 0.06); }); });
      g.decks.forEach(function(d, j){ stall(d, d.spawn.x, d.spawn.z, j, 0, Math.sign(d.spawn.z) || 1); kd(d, "lit", K.lit, d.spawn.x, AH - 1.4, d.spawn.z, 0.4, 0.3, 0.4); });
      kd(g.decks[0], "box", K.cream, 0, AH - 0.1, 0, 2*hx + 0.4, 0.2, 2*hz + 0.4);
      y = AH;
      [4.4, 4.0].forEach(function(h, s2){ var jx = hx + 0.3 + s2*0.4, jz = hz + 0.3 + s2*0.4, st = H.boxSt({ y0:y, h:h, hx:jx, hz:jz, nx:3, nz:3, pw:0.7, mw:0.6, fl:s2 + 1, MT:api.mat("wood"), deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.cream });
        st.walls.forEach(function(w, j){ halfTimber(w, h - 0.3, (j + s2) % 3 === 0); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.woodD, p.spawn.x, y + h/2, p.spawn.z, 2*p.half[0] + 0.06, h, 2*p.half[2] + 0.06); });
        kd(st.decks[0], "box", K.woodD, 0, y + h - 0.12, 0, 2*jx + 0.2, 0.24, 2*jz + 0.2);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; for(var q = -4; q <= 4; q++) kd(st.decks[0], "ibox", K.woodD, X ? f[0]*(jx + 0.05) : q*jx/4.4, y - 0.25, X ? q*jz/4.4 : f[1]*(jz + 0.05), X ? 0.3 : 0.18, 0.5, X ? 0.18 : 0.3); });   // jetty brackets
        y += h; });
      // the steep tiled roof (ridge along x), three dormers a side, the bell cupola with its spire
      var jx = hx + 0.7, jz = hz + 0.7, RR = P.rr || 6.0, at = gable(0, 0, y, jx, jz, RR, 3, K.tile, K.tileD, K.cream);
      [-1, 0, 1].forEach(function(e){ [-1, 1].forEach(function(z){ kd(at, "box", K.cream, e*jx*0.55, y + RR*0.35, z*jz*0.55, 1.4, 1.4, 1.0); kd(at, "box", K.lit, e*jx*0.55, y + RR*0.35, z*(jz*0.55 + 0.5), 0.8, 0.8, 0.04); kq(at, "box", K.tileD, e*jx*0.55, y + RR*0.35 + 0.95, z*jz*0.55, 1.7, 0.14, 1.4, 0, 0, 0); }); });
      H.oct(at, K.white, y + RR + 0.3, 2.4, 1.1); kd(at, "cone", K.gold, 0, y + RR + 1.6, 0, 1.0, 0.8, 1.0); kd(at, "cone", K.copper, 0, y + RR + 4.2, 0, 2.6, 3.4, 2.6); kd(at, "ibush", K.gold, 0, y + RR + 6.1, 0, 0.35, 0.35, 0.35); kd(at, "icyl", K.gold, 0, y + RR + 6.8, 0, 0.06, 1.2, 0.06);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { mhouse:{ members:blocks.length - n0, top:y + RR + 7.4 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hz + 5 };
    };
    // ============================================================== WOOD SET slot 5 "Red Barn" (farm: a gambrel bank barn and two stave silos)
    // The barn (hero): an open undercroft of 3 x 3 timber posts (two side by side gone and it tips that way), two board storeys painted
    // barn red with white trim and cross-braced doors, the gambrel roof (two pitches a side, decor on a roof body) with a hay hood and
    // a cupola with a weather vane.
    V5_PARTS.wsBarn = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), hx = P.hx || 6.0, hz = P.hz || 5.6, GH = P.gh || 4.6, SH = P.sh || 4.2, NS = P.ns || 2, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 5, 0.5, 2*hz + 5, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 4.6, 0.06, 2*hz + 4.6);
      var g = H.boxSt({ y0:0, h:GH, hx:hx, hz:hz, nx:3, nz:3, pw:1.1, mw:1.0, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.4, tp:K.woodD, td:K.plankD, split:[2, 2] });
      g.piers.forEach(function(p){ kd(p, "box", K.stone, p.spawn.x, 0.35, p.spawn.z, 1.6, 0.7, 1.6); });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, GH, (f[0] ? hz : hx) - 0.5, K.woodD, 0.24); });
      g.decks.forEach(function(d, j){ kd(d, "ibox", 0xE8C96A, d.spawn.x, 0.6, d.spawn.z, 1.6, 1.2, 1.2); kd(d, "ibox", 0xD9B24E, d.spawn.x + 0.3, 1.5, d.spawn.z, 1.4, 0.6, 1.0); });   // hay bales
      y = GH;
      for(var s2 = 0; s2 < NS; s2++){ var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hz, nx:3, nz:3, pw:0.6, mw:0.55, fl:s2 + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.white, td:K.plankD, tw:K.red });
        st.walls.forEach(function(w, j){ boards(w, K.red, K.redD); onF(w, "box", K.white, 0, SH/2 - 0.25, L2(w) + 0.1, 0.16, 0.08);
          if(w.a1face === "z+" && j % 2 === 0 && s2 === 0){ var l = L2(w); onF(w, "box", K.white, 0, -0.1, l*0.8, SH - 0.6, 0.06); onF(w, "box", K.redD, 0, -0.1, l*0.7, SH - 0.8, 0.08); bar(w, K.white, w.spawn.x - l*0.33, y + 0.4, w.spawn.z + w.half[2] + 0.1, w.spawn.x + l*0.33, y + SH - 0.6, w.spawn.z + w.half[2] + 0.1, 0.14); bar(w, K.white, w.spawn.x + l*0.33, y + 0.4, w.spawn.z + w.half[2] + 0.1, w.spawn.x - l*0.33, y + SH - 0.6, w.spawn.z + w.half[2] + 0.1, 0.14); }
          else win(w, 0, 0.3, 0.9, 0.9, (j + s2) % 3 === 0, 0); });
        st.piers.forEach(function(p){ kd(p, "ibox", K.white, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.08, SH, 2*p.half[2] + 0.08); });
        y += SH; }
      // the gambrel roof on a light body: steep lower pitches, shallow upper pitches (ridge along x), the hay hood, the cupola
      var at = mem("g7roofL", 0, y + 0.3, 0, 2*hx - 0.1, 0.6, 2*hz - 0.1, NS + 1, null, null, K.shingleD); at.tint = K.shingleD; var yt = y + 0.6, r1 = 3.2, w1 = 1.6, r2 = 2.0;
      [-1, 1].forEach(function(e){ var lw = Math.hypot(w1, r1), a1 = Math.atan2(r1, w1); kq(at, "box", K.slate, 0, yt + r1/2, e*(hz - w1/2), 2*hx + 0.6, 0.24, lw + 0.3, 0, e*a1, 0);
        var uw = hz - w1, lu = Math.hypot(uw, r2), a2 = Math.atan2(r2, uw); kq(at, "box", K.slateD, 0, yt + r1 + r2/2, e*uw/2, 2*hx + 0.6, 0.24, lu + 0.3, 0, e*a2, 0);
        kd(at, "box", K.red, e*(hx - 0.05), yt + r1/2, 0, 0.14, r1, 2*hz - 2*0.3); kd(at, "prism", K.red, e*(hx - 0.05), yt + r1 + r2/2, 0, 0.14, r2, 2*(hz - w1), 0, 0, 0); kd(at, "box", K.white, e*(hx + 0.02), yt + r1, 0, 0.08, 0.14, 2*hz - 0.4); });
      kd(at, "box", K.slateD, 0, yt + r1 + r2 + 0.05, 0, 2*hx + 0.7, 0.26, 0.4);
      kd(at, "box", K.red, 0, yt + r1 + 0.6, hz - 0.3, 1.8, 1.8, 1.4); kd(at, "box", K.white, 0, yt + r1 + 0.6, hz + 0.42, 1.2, 1.2, 0.04); kq(at, "box", K.slateD, 0, yt + r1 + 1.65, hz - 0.2, 2.2, 0.16, 1.8, 0, 0.25, 0);   // the hay hood
      kd(at, "box", K.white, 0, yt + r1 + r2 + 0.8, 0, 1.6, 1.4, 1.6); kd(at, "cone", K.slateD, 0, yt + r1 + r2 + 2.0, 0, 2.3, 1.2, 2.3); kd(at, "icyl", K.iron, 0, yt + r1 + r2 + 3.1, 0, 0.05, 1.2, 0.05); kd(at, "ibox", K.ink, 0.3, yt + r1 + r2 + 3.4, 0, 0.8, 0.3, 0.04);
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { barn:{ members:blocks.length - n0, top:yt + r1 + r2 + 3.6 } });
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*hx + 5, d:2*hz + 5 };
    };
    // A stave silo (side pair): 4 wide timber legs carry a round drum of P.ns storeys (board walls on the four faces, 16 stave sectors and
    // hoops as decor), a domed cap with a vent, the chute down the side.
    V5_PARTS.wsSilo = function(P){
      var n0 = blocks.length, MT = api.mat("wood"), r = P.r || 3.6, LH = P.lh || 4.2, SH = P.sh || 4.0, NS = P.ns || 3, y = 0;
      var base = addBlock(0, -0.25, 0, 2*r + 4, 0.5, 2*r + 4, "base", {anchor:true}); H.oct(base, K.stone, 0, 0.12, r + 1.2);
      var g = H.boxSt({ y0:0, h:LH, hx:r, hz:r, nx:2, nz:2, pw:1.0, mw:1.0, fl:0, MT:MT, deck:"mdW", skin:"open", dk:0.35, tp:K.woodD, td:K.plankD, split:[2, 2] });
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ xface(g, f, 0, LH, r - 0.45, K.woodD, 0.2); });
      y = LH; var sts = [];
      for(var s2 = 0; s2 < NS; s2++){ var st = H.boxSt({ y0:y, h:SH, hx:r, hz:r, nx:2, nz:2, pw:1.0, mw:1.0, fl:s2 + 1, MT:MT, deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.3, tp:K.woodD, td:K.plankD, tw:K.wood }); sts.push(st);
        var hosts = st.walls.concat(st.piers);
        for(var q = 0; q < 16; q++){ var an = (q + 0.5)*Math.PI/8, rr = r + 0.3, x = Math.cos(an)*rr, z = Math.sin(an)*rr, h0 = H.near(hosts, x, z), wd = 2*rr*Math.sin(Math.PI/16) + 0.08;
          kd(h0, "box", q % 2 ? K.wood : K.plank, x, y + SH/2, z, 0.25, SH, wd, 0, -an, 0); kd(h0, "ibox", K.iron, x*1.01, y + 0.5, z*1.01, 0.27, 0.12, wd, 0, -an, 0); kd(h0, "ibox", K.iron, x*1.01, y + SH - 0.5, z*1.01, 0.27, 0.12, wd, 0, -an, 0); }
        y += SH; }
      var at = mem("g7roofL", 0, y + 0.25, 0, 2*r - 0.8, 0.5, 2*r - 0.8, NS + 1, null, null, K.slate); at.tint = K.slate;
      kd(at, "ibush", K.slate, 0, y + 0.5, 0, 2*r + 0.5, 2*r*0.55, 2*r + 0.5); kd(at, "icyl", K.slateD, 0, y + 0.45, 0, 2*r + 0.6, 0.2, 2*r + 0.6); kd(at, "icyl", K.white, 0, y + r*0.55 + 0.8, 0, 0.8, 0.9, 0.8); kd(at, "cone", K.slateD, 0, y + r*0.55 + 1.5, 0, 1.2, 0.6, 1.2);
      var cs = H.near(sts[0].walls, 0, r); kd(cs, "box", K.woodD, 0.8, y/2 + 0.5, r + 0.3, 0.6, y - 2.0, 0.6);   // the chute
      plain(n0); if(P.bg) bgSet(n0, P.bg); return { w:2*r + 4, d:2*r + 4 };
    };
  })();
  // ---- end main/wslv-hero.js
