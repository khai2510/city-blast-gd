  // ---- g7 AG02 "Ring Arena" (Level D, 14/12, Khai picked option B): PAIR THE ARCHES. An oval arena of 3 stacked arcade rings.
  // Toolbox rule `ring` only (M14.api.ring, the STD-v1 storey rule): every ring's piers are tagged by their sector round the oval;
  // two NEIGHBOURING sectors gone = that ring crushes straight down in place (no sideways domino). Single scattered hits do nothing
  // much, a pair drops one ring, and the ring above lands on the rubble still standing, so it needs its own pair in a later blast.
  // Physics = axis-aligned members on an elongated octagon (piers, arch panels on the straight sides, deck bands); the oval look,
  // the curved arches, the seating bowl, cornices and flags are decor on those members. Inspired by old arenas; no real site, no names.
  // Side buildings: 2 gate towers (L32 tip rule) diagonal behind, a ticket kiosk on the axis behind. Lives in levels-gd/AG02/ag02.js.
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
    var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
    var K = { sand:0xE8D6AA, sandL:0xF3E7C6, sandD:0xC9AE7C, cream:0xF6EEDC, terra:0xC8643E, terraD:0x9E4A2C, red:0xE0523E, stone:0xBFB29A,
      dark:0x6E5A40, seat:0xD8C08E, seatD:0xB99B66, flag:0xE53935, flag2:0xFBC02D, awn:0xE0523E, awnL:0xFFF3E0, roof:0xC8643E };
    var plain = function(n0, key){ for(var q = n0; q < blocks.length; q++){ var d = blocks[q]; if(/^(a1lite|a1mdC|mdeck)$/.test(d.key) && MEMBERS[key]){ d.key = key; d.def = MEMBERS[key]; d.hp = d.hp0 = MEMBERS[key].hp; } } };
    var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };

    // ---- g7arena: P.A, P.B half axes of the outer oval (15 x 10), P.c corner chamfer (4.5), P.tiers [[h, pierW], ...]
    V5_PARTS.g7arena = function(P){
      window.__ag02 = { piers:[] };   // pier index, ring, sector, for the AG02 bot (ag02-tester.js)
      var n0 = blocks.length, A = P.A || 15, B = P.B || 10, c = P.c || 4.5, TI = P.tiers || [[5.6, 1.5], [5.0, 1.3], [4.4, 1.15]], y = 0, t, DK = 0.45;
      addBlock(0, -0.25, 0, 2*A + 6, 0.5, 2*B + 6, "base", {anchor:true});
      kd(blocks[blocks.length - 1], "box", K.stone, 0, 0.1, 0, 2*A + 3, 0.2, 2*B + 3);
      for(t = 0; t < TI.length; t++){
        var hh = TI[t][0], pw = TI[t][1], ch = hh - DK, tag = api.ring(), nT = blocks.length, inset = t*0.6, a = A - inset, b = B - inset, cc = c, piers = [];
        // pier positions round the elongated octagon (outer face at a / b): long sides (z = +-b) and short sides (x = +-a), chamfer corners
        var xsL = [], zsS = [], nL = Math.max(3, Math.round(2*(a - cc)/4.2) + 1), nS = Math.max(2, Math.round(2*(b - cc)/4.2) + 1), i;
        for(i = 0; i < nL; i++) xsL.push(-(a - cc) + i*2*(a - cc)/(nL - 1)); for(i = 0; i < nS; i++) zsS.push(-(b - cc) + i*2*(b - cc)/(nS - 1));
        var P2 = function(x, z){ var p = mem("rc", x, y + ch/2, z, pw, ch, pw, t); if((P.hrcUp ? t >= 1 : t < (P.hrcT || 0)) && MEMBERS.hrc){ p.key = "hrc"; p.def = MEMBERS.hrc; p.hp = p.hp0 = MEMBERS.hrc.hp; var X = Math.abs(x/a) > Math.abs(z/b); api.rcDecor(p, X ? Math.sign(x) : 0, X ? 0 : Math.sign(z), X ? x + Math.sign(x)*pw/2 : x, X ? z : z + Math.sign(z)*pw/2, pw); }   /* P.hrcT: rings below it get massive RC piers (damage kept between blasts); P.hrcUp: instead the upper rings (t>=1) do, the ground ring stays plain RC */ p.tint = t % 2 ? K.sandL : K.sand; p.a1x = x; p.a1z = z; tag(p, t, x/a, z/b); piers.push(p); (window.__ag02 = window.__ag02 || { piers:[] }).piers.push({ i:blocks.length - 1, t:t, k:p.m14ring.k, x:x, z:z });
          kd(p, "box", K.sandD, x, y + ch - 0.2, z, pw + 0.24, 0.4, pw + 0.24); kd(p, "box", K.sandD, x, y + 0.25, z, pw + 0.2, 0.5, pw + 0.2); return p; };
        [-1, 1].forEach(function(s){ xsL.forEach(function(x){ P2(x, s*(b - pw/2)); }); });
        [-1, 1].forEach(function(s){ zsS.forEach(function(z){ P2(s*(a - pw/2), z); }); });
        // arch panels (cpan) between neighbouring piers on the straight sides, set back 0.15; the arch opening + keystone are decor on them
        var arch = function(x0, z0, x1, z1, X){ var L = X ? Math.abs(x1 - x0) - pw - 0.06 : Math.abs(z1 - z0) - pw - 0.06; if(L < 0.8) return;
          var mx = (x0 + x1)/2, mz = (z0 + z1)/2, th = 0.35, ph = ch*0.32, w = mem("cpan", X ? mx : mx - Math.sign(mx)*0.15, y + ch - ph/2, X ? mz - Math.sign(mz)*0.15 : mz, X ? L : th, ph, X ? th : L, t);
          w.tint = t % 2 ? K.cream : K.sandL;
          kd(w, "box", K.dark, X ? mx : mx + Math.sign(mx)*0.05, y + ch*0.42, X ? mz + Math.sign(mz)*0.05 : mz, X ? L*0.7 : 0.1, ch*0.62, X ? 0.1 : L*0.7);   // the arch opening (shadow)
          kd(w, "cyl", K.dark, X ? mx : mx + Math.sign(mx)*0.05, y + ch*0.73, X ? mz + Math.sign(mz)*0.05 : mz, L*0.7, 0.1, L*0.7, X ? Math.PI/2 : 0, 0, X ? 0 : Math.PI/2);   // round top
          kd(w, "box", K.terra, X ? mx : mx + Math.sign(mx)*0.2, y + ch - 0.1, X ? mz + Math.sign(mz)*0.2 : mz, X ? 0.5 : 0.18, 0.5, X ? 0.18 : 0.5); };   // keystone
        [-1, 1].forEach(function(s){ for(i = 0; i < nL - 1; i++) arch(xsL[i], s*(b - pw/2), xsL[i + 1], s*(b - pw/2), true); });
        // short sides: the arch infill is decor on the pier next to it (a hung panel there broke at rest)
        [-1, 1].forEach(function(s){ for(i = 0; i < nS - 1; i++){ var z0 = zsS[i], z1 = zsS[i + 1], mz = (z0 + z1)/2, L = Math.abs(z1 - z0) - pw - 0.06, hp = piers.filter(function(p){ return Math.abs(p.spawn.x - s*(a - pw/2)) < 0.1 && Math.abs(p.spawn.z - z0) < 0.1; })[0];
          if(!hp || L < 0.8) continue; kd(hp, "box", t % 2 ? K.cream : K.sandL, s*(a - pw/2 - 0.15), y + ch - ch*0.16, mz, 0.35, ch*0.32, L);
          kd(hp, "box", K.dark, s*(a - pw/2 + 0.05), y + ch*0.42, mz, 0.1, ch*0.62, L*0.7); kd(hp, "box", K.terra, s*(a - pw/2 + 0.2), y + ch - 0.1, mz, 0.18, 0.5, 0.5); } });
        // chamfer arches (decor only, angled) between the long-side end pier and the short-side end pier
        [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ var x0 = q[0]*(a - cc), z0 = q[1]*(b - pw/2), x1 = q[0]*(a - pw/2), z1 = q[1]*(b - cc), host = piers[0];
          var mx = (x0 + x1)/2, mz = (z0 + z1)/2, L = Math.hypot(x1 - x0, z1 - z0), ang = Math.atan2(z1 - z0, x1 - x0);
          var near = piers.reduce(function(m, p){ return Math.hypot(p.spawn.x - mx, p.spawn.z - mz) < Math.hypot(m.spawn.x - mx, m.spawn.z - mz) ? p : m; }, host);
          kd(near, "box", t % 2 ? K.cream : K.sandL, mx, y + ch - ch*0.16, mz, L, ch*0.32, 0.35, 0, -ang, 0); });
        // deck bands (the ring's walkway + seats) on top of the piers: two long bands, two short bands, four corner pads
        var dy = y + ch + DK/2, bd = 3.2, d = [];
        [-1, 1].forEach(function(s){ d.push(mem("mdC", 0, dy, s*(b - bd/2), 2*(a - cc), DK, bd, t)); d.push(mem("mdC", s*(a - bd/2), dy, 0, bd, DK, 2*(b - cc) - 2*bd + 0.1, t)); });
        [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ d.push(mem("mdC", q[0]*(a - cc/2), dy, q[1]*(b - cc/2), cc, DK, cc, t)); });
        d.forEach(function(m){ m.tint = K.sandD; kd(m, "box", K.seat, m.spawn.x, dy + 0.35, m.spawn.z, 2*m.half[0] - 0.4, 0.3, 2*m.half[2] - 0.4); });   // the seat rows
        // cornice band on the outer face (decor on the long-side decks), red accents
        [-1, 1].forEach(function(s){ var m = d[s < 0 ? 0 : 2]; kd(m, "box", K.terra, 0, dy + 0.05, s*(b + 0.05), 2*(a - cc) + 0.4, 0.3, 0.3); });
        plain(nT, "mdC");
        y += hh; }
      // top rim: flags on the 4 chamfer corners (decor on the last ring's corner pads)
      var top = blocks.slice(n0).filter(function(m){ return m.key === "mdC"; }).slice(-4);
      top.forEach(function(m, k){ kd(m, "icyl", K.dark, m.spawn.x, y + 1.6, m.spawn.z, 0.1, 3.2, 0.1); kd(m, "box", k % 2 ? K.flag : K.flag2, m.spawn.x + 0.6, y + 2.8, m.spawn.z, 1.2, 0.7, 0.06); });
      // the arena floor (decor on the base): sand oval
      kd(blocks[n0], "cyl", K.seat, 0, 0.22, 0, 2*(A - 5), 0.05, 2*(B - 5));
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { ag02:{ top:y + 3 } });
      if(P.bg) bgSet(n0, P.bg);
      return { w:2*A + 6, d:2*B + 6 };
    };

    // ---- g7gatetower: a square gate tower (side, easy): 3 storeys, arched gateway on 4 corner piers, terracotta pyramid roof (roof member)
    V5_PARTS.g7gatetower = function(P){
      var n0 = blocks.length, hx = P.hx || 3.2, y = 0, s, sts = [];
      addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hx + 3, "base", {anchor:true});
      for(s = 0; s < 3; s++){ var hh = s ? 3.8 : 4.6;
        var st = H.boxSt({ y0:y, h:hh, hx:hx, hz:hx, nx:2, nz:2, pw:1.0, mw:1.0, fl:s, MT:{ pier:"rc", deck:"mdC" }, deck:"mdC", skin:(s || P.gw) ? "wall" : "open", wall:"cpan", dk:0.4, tp:K.sandD, td:K.sandD, tw:s % 2 ? K.sandL : K.cream }); sts.push(st);
        st.walls.forEach(function(wl){ var n = wl.a1face, X = n === "x+" || n === "x-", sg = (n === "x+" || n === "z+") ? 1 : -1, ox = X ? wl.spawn.x + sg*(wl.half[0] + 0.04) : wl.spawn.x, oz = X ? wl.spawn.z : wl.spawn.z + sg*(wl.half[2] + 0.04);
          kd(wl, "box", K.dark, ox, y + hh*0.45, oz, X ? 0.06 : 0.8, 1.4, X ? 0.8 : 0.06); kd(wl, "cyl", K.dark, ox, y + hh*0.45 + 0.7, oz, 0.8, 0.06, 0.8, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); });
        if(s === 0) api.tip({ piers:st.piers, skin:st.walls, decks:st.decks, hinge:1.5, xz:function(p){ return p.a1x == null ? null : [p.a1x, p.a1z]; } });
        y += hh; }
      var rf = mem("wwall", 0, y + 0.45, 0, 2*hx, 0.9, 2*hx, 3); rf.tint = K.roof;
      kd(rf, "cone", K.roof, 0, y + 0.9 + 1.5, 0, 2*hx + 0.9, 3.0, 2*hx + 0.9, 0, Math.PI/4, 0); kd(rf, "icyl", K.dark, 0, y + 4.6, 0, 0.08, 1.6, 0.08); kd(rf, "box", K.flag, 0.45, y + 5.1, 0, 0.9, 0.5, 0.05);
      plain(n0, "mdC"); if(P.bg) bgSet(n0, P.bg);
      return { w:2*hx + 3, d:2*hx + 3 };
    };

    // ---- g7kiosk: a round ticket kiosk on the axis behind (the easy finish): one storey on 4 posts, striped awning, cone roof (roof member)
    V5_PARTS.g7kiosk = function(P){
      var n0 = blocks.length, hx = P.hx || 2.2, y = 0;
      addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hx + 3, "base", {anchor:true});
      var st = H.boxSt({ y0:0, h:3.4, hx:hx, hz:hx, nx:2, nz:2, pw:0.8, mw:0.8, fl:0, MT:{ pier:"rc", deck:"mdC" }, deck:"mdC", skin:"wall", wall:"cpan", dk:0.35, tp:K.sandD, td:K.sandD, tw:K.cream });
      kd(st.decks[0], "cyl", K.cream, 0, 1.6, 0, 2*hx + 0.2, 3.0, 2*hx + 0.2);
      for(var k = 0; k < 12; k++){ var an = k*Math.PI/6; kd(st.decks[0], "box", k % 2 ? K.awn : K.awnL, Math.cos(an)*(hx + 0.3), 3.0, Math.sin(an)*(hx + 0.3), 1.2, 0.5, 0.2, 0, -an + Math.PI/2, 0); }
      var rf = mem("wwall", 0, 3.4 + 0.35, 0, 2*hx, 0.7, 2*hx, 1); rf.tint = K.roof; kd(rf, "cone", K.roof, 0, 3.4 + 0.7 + 1.1, 0, 2*hx + 0.8, 2.2, 2*hx + 0.8);
      plain(n0, "mdC"); if(P.bg) bgSet(n0, P.bg);
      return { w:2*hx + 3, d:2*hx + 3 };
    };
  })();
