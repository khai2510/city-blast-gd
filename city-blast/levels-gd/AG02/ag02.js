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

    // ---- g7arena: P.A, P.B half axes of the oval (15 x 10), P.N piers per ring (16), P.tiers [[h, pierW], ...]
    // r3 (Lead 14/12, match the Figma): a true oval. Each ring = N piers round the ellipse, each carrying its own deck pad (axis-aligned
    // members, no overlap), so every ring sector has 2 piers (sector dead = any of its piers dead). Curved arches, the outer wall,
    // the cornice, the seat rows of the bowl, banners and flags are rotated decor on those members.
    V5_PARTS.g7arena = function(P){
      window.__ag02 = { piers:[] };   // pier index, ring, sector, for the AG02 bot (ag02-tester.js)
      var n0 = blocks.length, A = P.A || 15, B = P.B || 10, N = P.N || 16, TI = P.tiers || [[5.6, 1.5], [5.0, 1.3], [4.4, 1.15]], y = 0, t, DK = 0.45, PAD = P.pad || 3.0;
      addBlock(0, -0.25, 0, 2*A + 6, 0.5, 2*B + 6, "base", {anchor:true});
      kd(blocks[blocks.length - 1], "cyl", K.stone, 0, 0.1, 0, 2*A + 4, 0.2, 2*B + 4);
      var seg = function(host, col, x0, z0, x1, z1, yc, h, th, off){ var mx = (x0 + x1)/2, mz = (z0 + z1)/2, L = Math.hypot(x1 - x0, z1 - z0), ang = Math.atan2(z1 - z0, x1 - x0), nx = mz === 0 && mx === 0 ? 0 : 1;
        var r = Math.hypot(mx/A, mz/B) || 1, ox = mx/r/A*A, oz = mz/r/B*B, u = Math.hypot(mx, mz) || 1; off = off || 0;
        kd(host, "box", col, mx + mx/u*off, yc, mz + mz/u*off, L, h, th, 0, -ang, 0); };
      for(t = 0; t < TI.length; t++){
        var hh = TI[t][0], pw = TI[t][1], ch = hh - DK, tag = api.ring(), nT = blocks.length, a = A - pw/2 - t*0.6, b = B - pw/2 - t*0.6, piers = [], pads = [], i;
        var th = function(k){ return (k + 0.5)*2*Math.PI/N; }, X = function(k){ return a*Math.cos(th(k)); }, Z = function(k){ return b*Math.sin(th(k)); };
        for(i = 0; i < N; i++){ var x = X(i), z = Z(i), p = mem("rc", x, y + ch/2, z, pw, ch, pw, t);
          if((P.hrcUp ? t >= 1 : t < (P.hrcT || 0)) && MEMBERS.hrc){ p.key = "hrc"; p.def = MEMBERS.hrc; p.hp = p.hp0 = MEMBERS.hrc.hp; var XA = Math.abs(x/a) > Math.abs(z/b); api.rcDecor(p, XA ? Math.sign(x) : 0, XA ? 0 : Math.sign(z), XA ? x + Math.sign(x)*pw/2 : x, XA ? z : z + Math.sign(z)*pw/2, pw); }   /* P.hrcT: rings below it get massive RC piers (damage kept between blasts) */
          p.tint = t % 2 ? K.sandL : K.sand; p.a1x = x; p.a1z = z; tag(p, t, x/a, z/b); piers.push(p); window.__ag02.piers.push({ i:blocks.length - 1, t:t, k:p.m14ring.k, x:x, z:z });
          kd(p, "box", K.sandD, x, y + ch - 0.2, z, pw + 0.24, 0.4, pw + 0.24); kd(p, "box", K.terra, x, y + ch - 0.05, z, pw + 0.1, 0.3, pw + 0.1); if(t === 0) kd(p, "box", K.stone, x, y + 0.6, z, pw + 0.5, 1.2, pw + 0.5); else kd(p, "box", K.sandD, x, y + 0.25, z, pw + 0.2, 0.5, pw + 0.2); }   // capital + plinth
        // the arcade: between pier k and k+1, a curved wall strip over a dark round-topped opening (decor on pier k)
        for(i = 0; i < N; i++){ var j2 = (i + 1) % N, x0 = X(i), z0 = Z(i), x1 = X(j2), z1 = Z(j2), L = Math.hypot(x1 - x0, z1 - z0) - pw;
          seg(piers[i], t % 2 ? K.cream : K.sandL, x0, z0, x1, z1, y + ch - ch*0.16, ch*0.32, 0.35, 0);
          var mx = (x0 + x1)/2, mz = (z0 + z1)/2, u = Math.hypot(mx, mz), ang = Math.atan2(z1 - z0, x1 - x0);
          if(t === TI.length - 1){ seg(piers[i], K.sandL, x0, z0, x1, z1, y + ch*0.42, ch*0.68, 0.3, 0);   // attic: a solid wall with small windows
            [-0.25, 0.25].forEach(function(f){ kd(piers[i], "box", K.dark, mx + (x1 - x0)*f + mx/u*0.18, y + ch*0.5, mz + (z1 - z0)*f + mz/u*0.18, 0.45, 0.8, 0.06, 0, -ang, 0); }); }
          else { kd(piers[i], "box", K.dark, mx + mx/u*0.1, y + ch*0.38, mz + mz/u*0.1, L*0.78, ch*0.6, 0.08, 0, -ang, 0);   // the opening (shadow)
          kd(piers[i], "cyl", K.dark, mx + mx/u*0.1, y + ch*0.68, mz + mz/u*0.1, L*0.78, 0.08, L*0.78, Math.PI/2, -ang, 0); }   // round top
          kd(piers[i], "box", K.terra, mx + mx/u*0.22, y + ch - 0.12, mz + mz/u*0.22, 0.5, 0.5, 0.16, 0, -ang, 0); }   // keystone
        // deck pads: one per pier (axis-aligned, PAD square, centred a bit inward), the walkway + seat rows are decor
        var dy = y + ch + DK/2;
        for(i = 0; i < N; i++){ var px = X(i)*(1 - 0.6/a), pz = Z(i)*(1 - 0.6/b), d = mem("mdC", px, dy, pz, PAD, DK, PAD, t); d.tint = K.sandD; pads.push(d); }
        for(i = 0; i < N; i++){ var j3 = (i + 1) % N;
          seg(pads[i], K.sandD, X(i), Z(i), X(j3), Z(j3), dy, DK, 2.6, -0.9);   // walkway band
          seg(pads[i], K.terra, X(i), Z(i), X(j3), Z(j3), dy + 0.05, 0.3, 0.3, 0.75);   // cornice
          seg(pads[i], K.seat, X(i)*0.93, Z(i)*0.93, X(j3)*0.93, Z(j3)*0.93, dy + 0.4, 0.35, 1.1, -0.6);   // seat rows
          seg(pads[i], K.seatD, X(i)*0.86, Z(i)*0.86, X(j3)*0.86, Z(j3)*0.86, dy + 0.75, 0.35, 1.0, -0.6); }
        plain(nT, "mdC");
        // banners: red drops on the outer face of every ground pier (as the Figma)
        if(t === 0) piers.forEach(function(p, k){ var u = Math.hypot(p.a1x, p.a1z); kd(p, "box", K.red, p.a1x + p.a1x/u*(pw/2 + 0.06), y + ch*0.6, p.a1z + p.a1z/u*(pw/2 + 0.06), 0.9, ch*0.7, 0.06, 0, -Math.atan2(p.a1z, p.a1x) + Math.PI/2, 0); });
        if(t === TI.length - 1) pads.forEach(function(m, k){ if(k % 2) return; var top = dy + DK/2; kd(m, "icyl", K.dark, m.spawn.x, top + 1.6, m.spawn.z, 0.1, 3.2, 0.1); kd(m, "box", K.flag, m.spawn.x + 0.6, top + 2.8, m.spawn.z, 1.2, 0.7, 0.06); });
        y += hh; }
      kd(blocks[n0], "cyl", K.seat, 0, 0.22, 0, 2*(A - 5), 0.05, 2*(B - 5));   // the arena floor (sand oval)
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
