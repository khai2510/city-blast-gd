  // ---- main/lvart.js (Level Art polish, Khai 08/12: "polish lại về mặt design ... cấu trúc tòa nhà không thay đổi"). Appended LAST
  // inside main(). After buildScene() of an approved level (by name), recolours members (b.tint: render only) and decor (L6_KD .c),
  // drops decor that tells no story, and adds a few decor pieces (l6KdAdd on members that already exist). No body, bond, key, hp, pose
  // or rule is added, moved or changed, so physics is bit-identical (fingerprint check: city-blast/levels-gd/LVART/). ?lvart=0 = off.
  (function(){
    var QA = new URLSearchParams(location.search), OFFA = QA.get("lvart") === "0";
    var LA = window.__blast.lvart = { on:!OFFA, lv:null, n:0, err:null, dump:null };
    if(typeof buildScene !== "function" || typeof l6KdAdd !== "function") { LA.err = "no buildScene / l6KdAdd"; return; }
    function parts(){ var by = {}; blocks.forEach(function(b){ if(b.keep || b.prop || b.bid == null) return; var k = b.anchor ? b.bid + "_base" : b.bid; (by[k] = by[k] || []).push(b); }); return by; }
    var hx = function(c){ return c == null ? "-" : (typeof c === "number" ? "#" + ("00000" + c.toString(16)).slice(-6) : String(c)); };
    LA.dump = function(){ var by = parts(), out = {}; Object.keys(by).forEach(function(id){ var keys = {}, tints = {}, kdc = {}, kdg = {};
        by[id].forEach(function(b){ keys[b.key] = (keys[b.key] || 0) + 1; tints[hx(b.tint)] = (tints[hx(b.tint)] || 0) + 1;
          (b.kd || []).forEach(function(q){ var k = q.g + " " + hx(q.c); kdc[k] = (kdc[k] || 0) + 1; }); });
        out[id] = { n:by[id].length, keys:keys, tints:tints, kd:kdc }; }); return out; };
    // helpers for the recipes: every one touches render data only (b.tint, kd entries)
    var H = LA.h = {
      kdc:function(c){ return typeof L6_KDC !== "undefined" && L6_KDC[c] != null ? L6_KDC[c] : c; },
      // recolour: m = {fromHex:toHex}; on the members' tint and every decor entry; g = decor kind filter (optional)
      paint:function(list, m, g){ list.forEach(function(b){ if(b.tint != null && m[b.tint] != null && !g) b.tint = m[b.tint];
        (b.kd || []).forEach(function(q){ if(m[q.c] != null && (!g || g === q.g)) q.c = m[q.c]; }); }); },
      tint:function(list, m, key){ list.forEach(function(b){ if(b.tint != null && m[b.tint] != null && (!key || b.key === key)) b.tint = m[b.tint]; }); },
      // drop decor entries for which f(q, b) is true
      drop:function(list, f){ var n = 0; list.forEach(function(b){ if(!b.kd) return; var k = b.kd.filter(function(q){ return !f(q, b); }); n += b.kd.length - k.length; b.kd = k; }); return n; },
      add:function(b){ return l6KdAdd.apply(null, arguments); },
      top:function(list){ var t = -1e9; list.forEach(function(b){ t = Math.max(t, b.spawn.y + b.half[1]); }); return t; },
      box:function(list){ var r = { x0:1e9, x1:-1e9, z0:1e9, z1:-1e9, y1:-1e9 }; list.forEach(function(b){ r.x0 = Math.min(r.x0, b.spawn.x - b.half[0]); r.x1 = Math.max(r.x1, b.spawn.x + b.half[0]);
        r.z0 = Math.min(r.z0, b.spawn.z - b.half[2]); r.z1 = Math.max(r.z1, b.spawn.z + b.half[2]); r.y1 = Math.max(r.y1, b.spawn.y + b.half[1]); }); return r; }
    };
    var RECIPES = {};   // name -> function(by, H, P); by = { bid: [members] }
    // world height of a decor entry
    var wy = function(q, b){ return b.spawn.y + q.o.y; };
    H.paintIf = function(list, m, f){ list.forEach(function(b){ (b.kd || []).forEach(function(q){ if(m[q.c] != null && f(q, b)) q.c = m[q.c]; }); }); };
    // per-level recipes go here (only levels whose design is too plain; Khai 09/12)
    // L29 Car Park (Khai 09/12: only plain levels; Lead: first one). A 1960s municipal multi-storey car park between two brick office
    // blocks. Before: the car park was four bare grey slabs (no face), the blocks plain brick boxes with a flat roof edge. Surface only:
    //  - car park: a precast parapet band (crash barrier) round every deck edge with a recess line and a thin ochre stripe: the
    //    horizontal banding that tells "car park"; a striped barrier arm at the entrance bay
    //  - brick blocks: stone cornice with a dentil course and coping, a stone string course at each floor slab, a stone plinth,
    //    the corner piers tinted stone so they read as pilasters
    // L21 Floodlit Stand: a concrete football grandstand between two floodlight towers. Before: bare grey box, seats striped red /
    // white row by row (toy), open ends, a flat roof slab with no edge. Surface only:
    //  - seats one deep red, the treads concrete (no candy stripes); stepped concrete end screens following the rake, with coping
    //  - a dark roof fascia with a cream edge under the roof slab; turnstile doors dark grey (blue is for protected buildings)
    var floodlitR1 = function(by){ var A = by.A; if(!A) return;
      H.paint(A, { 0xb8432f:0x9A3A2C, 0xf6f2ea:0xCFCBC2 }, "box");
      ["A_base", "A", "B", "C", "B_base", "C_base"].forEach(function(id){ if(by[id]) H.paint(by[id], { 0x2f4a6e:0x2B2F36, 0x376c86:0x4A5560 }); });
      // one continuous row of red seats on every tread (the white tread surface between the old half-width seat strips read as candy stripes)
      A.forEach(function(b){ if(b.key !== "mdC" || b.tint !== 0xe6e3dc) return; var y = b.spawn.y + b.half[1], z = b.spawn.z + b.half[2] - 0.55;
        H.add(b, "box", 0x9A3A2C, b.spawn.x, y + 0.24, z, 2*b.half[0] - 0.06, 0.46, 0.75); H.add(b, "box", 0x7E2E24, b.spawn.x, y + 0.6, z - 0.33, 2*b.half[0] - 0.06, 0.4, 0.1); });
      ["B", "C"].forEach(function(id){ if(by[id]) H.paint(by[id], { 0x2f4a6e:0x2B2F36 }); });
      var dk = A.filter(function(b){ return b.key === "mdC" && b.tint === 0xe6e3dc; }), bx = H.box(A);
      dk.forEach(function(d){ var ex = d.spawn.x + d.half[0]; if(Math.abs(Math.abs(d.spawn.x) - 4.35) > 0.2) return; var sg = d.spawn.x > 0 ? 1 : -1, x = d.spawn.x + sg*(d.half[0] + 0.12);
        var top = d.spawn.y + d.half[1] + 1.1; H.add(d, "box", 0xCFCBC2, x, top/2, d.spawn.z, 0.24, top, 2*d.half[2] + 0.02); H.add(d, "box", 0xE3DCCB, x, top + 0.06, d.spawn.z, 0.36, 0.12, 2*d.half[2] + 0.04); });
      var rf = A.filter(function(b){ return b.key === "mdC" && b.tint === 0x9ea2a8; }); var ry = rf.reduce(function(a, b){ return Math.max(a, b.spawn.y); }, 0);
      rf.forEach(function(r){ if(r.spawn.y < ry - 0.1) return; var y = r.spawn.y - r.half[1], z1 = r.spawn.z + r.half[2];
        H.add(r, "box", 0x3B4450, r.spawn.x, y - 0.25, z1 + 0.06, 2*r.half[0], 0.6, 0.14); H.add(r, "box", 0xE3DCCB, r.spawn.x, y - 0.58, z1 + 0.1, 2*r.half[0], 0.08, 0.16); });
    };
    var CP = { band:0xD3CEC4, recess:0x8C9096, stripe:0xC9963A, stone:0xE3DCCB, stoneD:0xB9B2A6, dent:0xCFC6B3 };
    var floodlitR2 = function(by){ var STEEL = 0x707A84, DARK = 0x3E454E;
      // r2 (Level ws-level a40615c: two 61 m towers on 4 RC legs; AI testers read them as "office blocks on stilts", not floodlight
      // masts). Look only, from storey 2 up (nothing on the leg storey, the TNT spot): window slits off, panels steel grey, columns
      // dark steel, an X-brace lattice on the street face and the outer face of every storey, and a big lamp bank on the crown.
      ["T", "Q"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, W = b.x1 - b.x0, D = b.z1 - b.z0;
        var outer = Math.abs(b.x0) > Math.abs(b.x1) ? -1 : 1;
        H.drop(L, function(q){ return q.g === "box" && (q.c === 0x6e7f88 || (q.c === 0xffd27a && q.s.y > 2)); });
        var sl = L.filter(function(m){ return m.key === "mdC"; }).sort(function(p, q){ return p.spawn.y - q.spawn.y; }), yLeg = sl.length ? sl[0].spawn.y : 6;
        L.forEach(function(m){ (m.kd || []).forEach(function(q){ if(m.spawn.y + q.o.y < yLeg) return;   // the leg storey keeps its built tones
          if(q.c === 0xcfcac0 && q.s.y > 3.5) q.c = STEEL; else if(q.c === 0xa9a398 && q.s.y > 4) q.c = DARK; }); });
        for(var i = 0; i + 1 < sl.length; i++){ var y0 = sl[i].spawn.y, y1 = sl[i + 1].spawn.y, h = y1 - y0, ym = (y0 + y1)/2, host = sl[i];
          var wf = W - 1.8, lf = Math.sqrt(wf*wf + h*h), af = Math.atan2(h, wf), wd = D - 1.8, ld = Math.sqrt(wd*wd + h*h), ad = Math.atan2(h, wd);
          [af, -af].forEach(function(r){ H.add(host, "box", DARK, cx, ym, b.z1 + 0.1, lf, 0.22, 0.12, 0, 0, r); });
          [ad, -ad].forEach(function(r){ H.add(host, "box", DARK, outer > 0 ? b.x1 + 0.1 : b.x0 - 0.1, ym, cz, 0.12, 0.22, ld, r, 0, 0); }); }
        var top = L.filter(function(m){ return m.key === "g7roofL"; })[0] || sl[sl.length - 1];
        if(top){ var yt = b.y1 + 3.2, zf = b.z1 + 0.6;
          H.add(top, "box", DARK, cx, b.y1 + 1.0, cz, 0.5, 2.0, 0.5); H.add(top, "box", DARK, cx - 2.6, b.y1 + 1.2, cz, 0.35, 2.4, 0.35); H.add(top, "box", DARK, cx + 2.6, b.y1 + 1.2, cz, 0.35, 2.4, 0.35);
          H.add(top, "box", 0x2B2F36, cx, yt, zf, 8.4, 4.2, 0.4, -0.22, 0, 0);
          for(var r = 0; r < 3; r++) for(var c = 0; c < 4; c++) H.add(top, "box", 0xFFE7A8, cx - 3.0 + c*2.0, yt - 1.3 + r*1.3, zf + 0.25, 1.6, 0.95, 0.1, -0.22, 0, 0); } });
      // the stand: its steel and roof were saturated blue (the colour kept for the protected building) -> steel grey
      if(by.S) by.S.forEach(function(m){ if(m.tint === 0x4e8fb0) m.tint = 0x6E737A; (m.kd || []).forEach(function(q){ if(q.c === 0x2f4a6e || q.c === 0x376c86) q.c = 0x5A6068; else if(q.c === 0x4e8fb0) q.c = 0x6E737A; }); });
    };
    // L21: round 1 layout (stand between two towers, built on next) keeps its dressing; Level's round 2 (two 61 m RC-leg towers T, Q
    // + stand S + U, V) gets the floodlight-mast reading.
    RECIPES["Floodlit Stand"] = function(by){ if(by.T && by.Q && by.S) floodlitR2(by); else floodlitR1(by); };
    // the brick office wing (g7oWing, L23 / L29): stone cornice with dentils and coping, string course per slab, stone plinth, stone piers
    function wing(L){ if(!L) return; var b = H.box(L), sl = L.filter(function(m){ return m.key === "mdC"; });
        L.forEach(function(m){ if(m.key === "concrete") m.tint = CP.stone; });
        var roof = sl.reduce(function(a, m){ return !a || m.spawn.y > a.spawn.y ? m : a; }, null), W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
        sl.forEach(function(m){ var y = m.spawn.y + m.half[1];
          if(m === roof){ H.add(m, "box", CP.stone, cx, y + 0.3, cz, W + 0.5, 0.42, D + 0.5); H.add(m, "box", CP.dent, cx, y - 0.12, cz, W + 0.3, 0.2, D + 0.3);
            H.add(m, "box", CP.stoneD, cx, y + 0.55, cz, W + 0.6, 0.08, D + 0.6); }
          else H.add(m, "box", CP.stone, cx, y - 0.05, cz, W + 0.18, 0.24, D + 0.18); });
        var gw = L.filter(function(m){ return m.key === "bkw" && m.spawn.y < 2; });
        gw.forEach(function(w){ var fx = w.half[0] > w.half[2]; H.add(w, "box", CP.stoneD, w.spawn.x, 0.3, w.spawn.z, 2*w.half[0] + (fx ? 0 : 0.14), 0.6, 2*w.half[2] + (fx ? 0.14 : 0)); }); }
    // L23 Glass Point: a glass office tower with a pyramid glass roof, a corner cafe in front, two brick wings. Before: the tower a
    // stack of identical glass boxes, the cafe awning orange / white candy stripes, the wings plain. Surface only:
    //  - tower: a dark spandrel band at every floor slab on the visible faces (the floors read), a cream crown band under the
    //    pyramid, a dark lobby canopy over the entrance bay
    //  - cafe awning deep green / cream; wings as L29
    // the two-storey brick cottage (g7oCott): the same red-brick, red-roof pair flanked the hero on 22 / 32 / 41 / 42 (and 14 / 27).
    // Each level gets its own brick, roof, shutters and one signature detail; all get a stone string course at the floor slab.
    //   st = { brick:[ground, upper], pier, shut, roof, quoin, render, band }
    function cott(L, st){ if(!L) return; var m = {};
      m[0xb5543a] = st.render || st.brick[0]; m[0xc9714e] = st.brick[1]; m[0x8c3e2b] = st.pier; if(st.shut != null) m[0x3f6f55] = st.shut;
      L.forEach(function(b){ if(b.tint != null && m[b.tint] != null) b.tint = m[b.tint]; });
      L.forEach(function(b){ (b.kd || []).forEach(function(q){
        if(b.key === "g7roofL" && st.roof != null && q.g === "box" && (q.c === 0xb0503a || q.c === 0x8e3e2d)){ q.c = q.c === 0xb0503a ? st.roof : st.roofD; return; }
        if(m[q.c] != null) q.c = m[q.c]; }); });
      var bx = H.box(L), W = bx.x1 - bx.x0, D = bx.z1 - bx.z0, cx = (bx.x0 + bx.x1)/2, cz = (bx.z0 + bx.z1)/2;
      L.forEach(function(b){ if(b.key !== "mdB") return; var y = b.spawn.y;
        if(y < 5) H.add(b, "box", st.band || 0xE3DCCB, cx, y, cz, W + 0.16, 0.26, D + 0.16); else H.add(b, "box", st.band || 0xE3DCCB, cx, y + 0.05, cz, W + 0.3, 0.3, D + 0.3); });
      if(st.quoin != null) L.forEach(function(b){ if(b.key !== "bk") return; var corner = Math.abs(b.spawn.x - cx) > W/2 - 0.8; if(!corner) return;
        for(var k = 0; k < 6; k++){ var yy = b.spawn.y - b.half[1] + 0.3 + k*(2*b.half[1] - 0.4)/6; H.add(b, "box", st.quoin, b.spawn.x, yy, b.spawn.z, 2*b.half[0] + (k % 2 ? 0.06 : 0.22), 0.26, 2*b.half[2] + (k % 2 ? 0.22 : 0.06)); } });
    }
    // L22 r1 (Level WIP: hotel tower T 62 m behind the L motel podium P; AI testers: tower reads thin, floor debris like cardboard,
    // the tower "grows out of the motel roof"). Look only, all above the motel roof (the tower feet are behind the podium, not touched):
    //  - a continuous balcony (0.45 m slab + rail) on the street face of every storey above the podium, returning 1.5 m on both sides:
    //    the PICK-22 hotel read, a wider silhouette, and every floor piece that falls carries its balcony (thicker debris)
    //  - the motel: a stone cornice + dark coping on its roof edge, so the roof line reads as its own building in front of the tower
    var motelR1 = function(by){ var T = by.T, P = by.P; if(!T || !P) return; var b = H.box(T), cx = (b.x0 + b.x1)/2, W = b.x1 - b.x0, pTop = H.top(P);
      T.filter(function(m){ return m.key === "mdC" && m.spawn.y > pTop + 1; }).forEach(function(m){ var y = m.spawn.y;
        H.add(m, "box", 0xE3DED4, cx, y, b.z1 + 0.75, W + 0.6, 0.45, 1.5); H.add(m, "box", 0x9EA2A8, cx, y + 0.65, b.z1 + 1.45, W + 0.6, 0.85, 0.06);
        [-1, 1].forEach(function(sx){ var x = sx < 0 ? b.x0 - 0.75 : b.x1 + 0.75; H.add(m, "box", 0xE3DED4, x, y, b.z1 - 0.75, 1.5, 0.45, 3.0); H.add(m, "box", 0x9EA2A8, x + sx*0.7, y + 0.65, b.z1 - 0.75, 0.06, 0.85, 3.0); }); });
      var pb = H.box(P), top = P.filter(function(m){ return m.key === "g7roofL"; })[0] || P[0];
      H.add(top, "box", 0xE9E1CF, (pb.x0 + pb.x1)/2, pTop - 0.15, (pb.z0 + pb.z1)/2, pb.x1 - pb.x0 + 0.5, 0.5, pb.z1 - pb.z0 + 0.5);
      H.add(top, "box", 0x3B4450, (pb.x0 + pb.x1)/2, pTop + 0.15, (pb.z0 + pb.z1)/2, pb.x1 - pb.x0 + 0.6, 0.18, pb.z1 - pb.z0 + 0.6); };
    RECIPES["Roadside Motel"] = function(by){ if(by.T && by.P){ motelR1(by); return; } [by.B, by.C].forEach(function(L){ cott(L, { brick:[0xD2A86E, 0xC99B60], pier:0xA67A48, shut:0x2E5541, roof:0x5B6470, roofD:0x464E58 }); }); };
    RECIPES["The Bullet"] = function(by){ [by.B, by.C].forEach(function(L){ cott(L, { brick:[0x9C4A33, 0x8E4430], pier:0x6E3324, shut:0x2B2F36, quoin:0xE3DCCB }); }); };
    RECIPES["The Pencil"] = function(by){ [by.B, by.C].forEach(function(L){ cott(L, { brick:[0xC4B08A, 0xB9A47E], pier:0x9E8A66, shut:0xF1E6CC, roof:0x4F5560, roofD:0x3E434C, band:0xA0503A }); }); };
    RECIPES["Tube Bundle"] = function(by){ [by.B, by.C].forEach(function(L){ cott(L, { render:0xEDE6D6, brick:[0xB5543A, 0xB5543A], pier:0x8C3E2B, shut:0x7A2E2A, roof:0x4A4F5C, roofD:0x3A3E48 }); }); };
    RECIPES["Tock Yard"] = function(by){ [by.B, by.C].forEach(function(L){ cott(L, { brick:[0x8E5A44, 0x835240], pier:0x5E3A2C, shut:0x2E5541, quoin:0xD9CFBD }); }); };
    RECIPES["The Splinter"] = function(by){ wing(by.B); wing(by.C); };
    // L12 Lakeside Tower (ART-REVIEW 08/12, gate 10 failed on details 2 / drawing match 2): an 1890s brick skyscraper and a stepped
    // brick street. Surface only (Level round 4 changes only the base rule):
    //  - tower: a darker, warmer granite base with an arched main door on the front; the bay-window strips deeper; the stone bands
    //    every four storeys thicker and deeper; a deep cornice with a dentil course
    //  - side blocks: four distinct facades from the approved drawing (brown loft, sand-brick club, red-orange corner shop with
    //    green awnings, terracotta row) and a stone cornice on each
    function cornice(L, col, colD){ var b = H.box(L), top = L.reduce(function(a, m){ return !a || m.spawn.y + m.half[1] > a.spawn.y + a.half[1] ? m : a; }, null);
      var W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, y = top.spawn.y - top.half[1];
      H.add(top, "box", col, cx, y + 0.1, cz, W + 0.7, 0.5, D + 0.7); H.add(top, "box", colD, cx, y - 0.25, cz, W + 0.4, 0.22, D + 0.4); }
    RECIPES["Lakeside Tower"] = function(by){ var A = by.A;
      // round 2 (independent gate-10 review 09/12: 3·3·4·3·2): one BIG detail per side building readable at 393 px, the tower the
      // most stone-dressed object in the scene (bands doubled, the bay strips in cream stone, arched heads on the top storey)
      if(A){ var bx = H.box(A);
        H.paint(A, { 0xb9b2a6:0x8A8176, 0x8e877c:0x625A52 });
        var adds = [];
        A.forEach(function(b){ (b.kd || []).forEach(function(q){
          if(q.g === "box" && q.c === 0xefe6d2 && q.s.y < 0.35 && Math.max(q.s.x, q.s.z) > 4){ q.s.y = 0.95; if(q.s.x > q.s.z) q.s.z += 0.5; else q.s.x += 0.5; }
          if(q.g === "box" && q.c === 0x9c4a2b && q.s.z > 0.4 && q.s.z < 0.6 && q.s.x > 2){ q.s.z = 0.95; q.o.z += 0.22; q.c = 0xE6DCC8; }
          if(q.g === "box" && q.c === 0x6e97ad && q.s.z > 0.5 && q.s.z < 0.6){ q.s.z = 1.0; q.o.z += 0.22; q.s.y *= 0.8; }
          if(q.g === "box" && q.c === 0xefe6d2 && Math.abs(q.s.x - 1.0) < 0.05 && Math.abs(q.s.y - 1.9) < 0.05 && q.s.z < 0.1) adds.push([b, b.spawn.x + q.o.x, b.spawn.y + q.o.y + 0.95, b.spawn.z + q.o.z]); }); });
        // (09/12 18:30) the arched heads over the top storey are dropped: lane A's laSkyscraper builds its own round-headed top
        // arcade, and on top of it these read as a row of black dots at 393 px.
        var fw = A.filter(function(b){ return b.key === "bkw" && b.spawn.y < 3 && b.spawn.z > bx.z1 - 0.5; })[0];
        if(fw){ var z = bx.z1 + 0.08, x = (bx.x0 + bx.x1)/2; H.add(fw, "box", 0x2B2622, x, 1.6, z, 2.2, 3.0, 0.1); H.add(fw, "cyl", 0x2B2622, x, 3.1, z, 2.2, 0.1, 2.2, Math.PI/2, 0, 0);
          H.add(fw, "box", 0xEFE6D2, x - 1.3, 1.7, z + 0.05, 0.4, 3.4, 0.16); H.add(fw, "box", 0xEFE6D2, x + 1.3, 1.7, z + 0.05, 0.4, 3.4, 0.16); H.add(fw, "box", 0xEFE6D2, x, 4.45, z + 0.05, 3.0, 0.4, 0.16);
          H.add(fw, "box", 0xB9B2A6, x, 0.12, z + 0.6, 3.2, 0.24, 1.2); }
        var top = A.filter(function(b){ return b.key === "g7roofL"; })[0];
        if(top){ var y = top.spawn.y, W = bx.x1 - bx.x0, D = bx.z1 - bx.z0, cx = (bx.x0 + bx.x1)/2, cz = (bx.z0 + bx.z1)/2;
          H.add(top, "box", 0xEFE6D2, cx, y - 0.1, cz, W + 2.2, 0.8, D + 2.2);
          for(var k = 0; k < 15; k++){ var u = -W/2 + (k + 0.5)*W/15; H.add(top, "box", 0xD9CFBD, cx + u, y - 0.65, bx.z1 + 0.45, 0.3, 0.32, 0.5); H.add(top, "box", 0xD9CFBD, bx.x1 + 0.45, y - 0.65, cz + u*D/W, 0.5, 0.32, 0.3); } } }
      // round 3 (09/12 18:40, independent gate-10 review on lane A's rebuild 0cf3f6e: 3·2·3·3·3). Look only.
      //  - tower: per-storey cream sills -> dark brick, so only the 4-storey stone bands (made 2x thick) split the shaft;
      //    granite base 2 storeys dark; an arched cream door surround on the street face; cream round heads on the top arcade
      //  - all five buildings: teal glass -> dark slate glass; B cream arch rings bigger
      if(A){ var tb = H.box(A), tcx = (tb.x0 + tb.x1)/2;
        A.forEach(function(b){ if(b.tint === 0x7a7268) b.tint = 0x5A554F;
          (b.kd || []).forEach(function(q){ if(q.g !== "box") return;
            if(q.c === 0xefe6d2 && Math.abs(q.s.y - 0.75) < 0.02 && Math.abs(Math.max(q.s.x, q.s.z) - 2.2) < 0.05) q.c = 0x7A3A28;
            else if(q.c === 0xefe6d2 && Math.abs(q.s.y - 0.45) < 0.02 && Math.max(q.s.x, q.s.z) > 6){ q.s.y = 0.9; if(q.s.x > q.s.z) q.s.z = 0.45; else q.s.x = 0.45; }
            else if(q.c === 0x7a7268) q.c = 0x5A554F; else if(q.c === 0x9e958a) q.c = 0x6A645D; }); });
        var fr = A.filter(function(b){ return b.spawn.y < 3 && Math.abs(b.spawn.z + b.half[2] - tb.z1) < 0.3; }).sort(function(p, q){ return Math.abs(p.spawn.x - tcx) - Math.abs(q.spawn.x - tcx); })[0];
        if(fr){ var dz = tb.z1 + 0.1; H.add(fr, "box", 0x2B2622, tcx, 1.5, dz, 1.8, 3.0, 0.1); H.add(fr, "cyl", 0x2B2622, tcx, 3.0, dz, 1.8, 0.1, 1.8, Math.PI/2, 0, 0);
          H.add(fr, "cyl", 0xE6D9BC, tcx, 3.0, dz - 0.04, 2.8, 0.12, 2.8, Math.PI/2, 0, 0); H.add(fr, "box", 0xE6D9BC, tcx - 1.2, 1.5, dz - 0.02, 0.5, 3.0, 0.16); H.add(fr, "box", 0xE6D9BC, tcx + 1.2, 1.5, dz - 0.02, 0.5, 3.0, 0.16);
          H.add(fr, "box", 0x8A8176, tcx, 0.1, dz + 0.5, 3.0, 0.2, 1.0); }
        A.forEach(function(b){ (b.kd || []).slice().forEach(function(q){ if(q.g === "box" && q.c === 0xefe6d2 && Math.abs(q.s.y - 1.9) < 0.05 && Math.min(q.s.x, q.s.z) < 0.1){
          var X = b.spawn.x + q.o.x, Y = b.spawn.y + q.o.y + 0.95, Z = b.spawn.z + q.o.z, onZ = q.s.x > q.s.z;
          H.add(b, "cyl", 0xE6D9BC, X, Y, Z + (onZ ? 0.03 : 0), 1.25, 0.1, 1.25, onZ ? Math.PI/2 : 0, 0, onZ ? 0 : Math.PI/2); } }); }); }
      ["A", "B", "C", "F", "G"].forEach(function(id){ if(by[id]) H.paint(by[id], { 0x6e97ad:0x3A4652 }, "box"); });
      var ST = { B:{ brick:0x7E4630, brickL:0x8E5440 }, C:{ brick:0xC4985F, brickL:0xD0A46C }, F:{ brick:0xB9502F, brickL:0xC85E3A }, G:{ brick:0xC9BDA6, brickL:0xD6CBB6 } };
      Object.keys(ST).forEach(function(id){ var L = by[id]; if(!L) return;
        // lane A rebuild (LVPROC3, 09/12): a side building that already carries its own pitched slate roof + shutters is detailed
        // enough; leave it as built (Khai 09/12: only dress what is plain). Pilasters etc. stop at the wall top, never into a roof.
        if(L.some(function(m){ return (m.kd || []).some(function(q){ return q.g === "prism" && q.c === 0x4f5a68; }); })) return;
        var bw = L.filter(function(m){ return m.key === "bkw"; });
        var st = ST[id], b = H.box(L), W = b.x1 - b.x0, cx = (b.x0 + b.x1)/2, z1 = b.z1, H0 = b.y1, Hw = bw.length ? Math.max.apply(null, bw.map(function(m){ return m.spawn.y + m.half[1]; })) : H0;
        L.forEach(function(m){ if(m.key === "bkw") m.tint = st.brick; });
        L.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.g === "box" && (q.c === 0x8c4a36 || q.c === 0xb5543a || q.c === 0xc0673f || q.c === 0x9e5a3c)) q.c = st.brick; else if(q.g === "box" && q.c === 0xc9714e) q.c = st.brickL; }); });
        // the shared shop front (lit glazing + colour sign + white bar on the ground storey front) goes
        H.drop(L, function(q, m){ var y = m.spawn.y + q.o.y, z = m.spawn.z + q.o.z; return y < 4.2 && z > z1 - 0.6 && q.g === "box" && (q.c === 0xffd98a || q.c === 0x2f6fb0 || q.c === 0x3f6f55 || q.c === 0xb8432f || q.c === 0xe8b23a || q.c === 0x6a4c93 || (q.c === 0xf6f2ea && q.s.y < 0.25 && q.s.x < 1.0)); });
        var fw = L.filter(function(m){ return m.key === "bkw" && m.spawn.y < 3 && m.spawn.z > z1 - 0.5; }), host = fw[0] || L[0];
        var wallsAt = function(y){ return L.filter(function(m){ return m.key === "bkw" && m.spawn.z > z1 - 0.5 && Math.abs(m.spawn.y - y) < 1.9; })[0] || host; };
        cornice(L, 0xE3DCCB, 0xB9B2A6);
        if(id === "G"){   // limestone: a two-storey arched door in the middle, four cream pilasters
          H.add(host, "box", 0x2B2622, cx, 3.2, z1 + 0.08, 2.6, 6.4, 0.1); H.add(host, "cyl", 0x2B2622, cx, 6.4, z1 + 0.08, 2.6, 0.1, 2.6, Math.PI/2, 0, 0);
          H.add(host, "box", 0xF3EEE4, cx, 7.85, z1 + 0.15, 3.6, 0.5, 0.2);
          [-W/2 + 0.35, -2.0, 2.0, W/2 - 0.35].forEach(function(dx){ for(var y = 0; y < Math.min(H0, Hw + 0.8) - 0.8; y += 3.6){ var hm = wallsAt(y + 1.8); H.add(hm, "box", 0xF3EEE4, cx + dx, y + 1.8, z1 + 0.15, 0.6, 3.6, 0.3); } }); }
        if(id === "F"){   // red-orange corner shop: a green awning the whole length of the ground storey
          H.add(host, "box", 0x2E5541, cx, 3.75, z1 + 0.8, W + 0.2, 0.22, 1.6, 0.25, 0, 0); H.add(host, "box", 0x2E5541, cx, 3.35, z1 + 1.58, W + 0.2, 0.55, 0.08);
          H.add(host, "box", 0xF1E6CC, cx, 3.06, z1 + 1.6, W + 0.2, 0.08, 0.1); H.add(host, "box", 0x3B4450, cx, 1.6, z1 + 0.06, W - 1.2, 2.6, 0.08); }
        if(id === "B"){   // brown loft: arched top-storey windows, dark corner piers
          L.forEach(function(m){ if(m.key === "bk" && (Math.abs(m.spawn.x - b.x0) < 0.9 || Math.abs(m.spawn.x - b.x1) < 0.9)){ m.tint = 0x4A2A1E; H.add(m, "box", 0x4A2A1E, m.spawn.x, m.spawn.y, m.spawn.z, 2*m.half[0] + 0.12, 2*m.half[1], 2*m.half[2] + 0.12); } });
          var ty = H0 - 2.4, tw = wallsAt(ty); [-W*0.3, 0, W*0.3].forEach(function(dx){ H.add(tw, "box", 0x3B4450, cx + dx, ty, z1 + 0.1, 1.3, 2.0, 0.08); H.add(tw, "cyl", 0x3B4450, cx + dx, ty + 1.0, z1 + 0.1, 1.3, 0.08, 1.3, Math.PI/2, 0, 0);
            H.add(tw, "cyl", 0xE6D9BC, cx + dx, ty + 1.0, z1 + 0.06, 2.1, 0.08, 2.1, Math.PI/2, 0, 0); H.add(tw, "box", 0xE3DCCB, cx + dx, ty - 1.05, z1 + 0.14, 1.6, 0.16, 0.2); }); }
        if(id === "C"){   // sand-brick club: a pediment over the front eave
          var top = L.reduce(function(a, m){ return !a || m.spawn.y > a.spawn.y ? m : a; }, null);
          H.add(top, "prism", 0xEFE6D2, cx, H0 - 0.2 + 1.1, z1 + 0.15, 0.5, 2.2, W + 0.4, 0, Math.PI/2, 0); H.add(top, "box", 0xE3DCCB, cx, H0 - 0.2, z1 + 0.15, W + 0.7, 0.35, 0.6);
          H.add(top, "prism", 0xC4985F, cx, H0 - 0.2 + 1.05, z1 + 0.42, 0.06, 1.4, W - 1.6, 0, Math.PI/2, 0); }
      });
    };
    // P1 readability (Lead 09/12, docs/lvart/weakpoint): make the lesson's load members read at 393 px. Look only.
    // L25 Tram Depot (lane C rebuild, Level Art pick C): the 63 m tower-gate read as one pale slab lost in the sky haze. A 1960s
    // concrete office tower: body one value darker (warm concrete) so the cream slab edges carry the storeys; two dark full-height
    // fins on the street face frame the shaft (one segment per storey, hosted on that storey, so they fall with it); a dark plant-
    // room band at the crown. The open gate legs and the red drums stay as built (that is the lesson).
    RECIPES["Tram Depot"] = function(by){ var T = by.T; if(!T) return; var b = H.box(T), z = b.z1 + 0.12;
      H.paint(T, { 0xcfcac0:0x8F887C }, "box"); T.forEach(function(m){ if(m.tint === 0xcfcac0) m.tint = 0x8F887C; });
      var sl = T.filter(function(m){ return m.key === "mdC"; }).map(function(m){ return m.spawn.y; }).sort(function(p, q){ return p - q; });
      sl.forEach(function(y, i){ var y2 = i + 1 < sl.length ? sl[i + 1] : b.y1 - 0.8; if(y2 - y < 0.5) return; var ym = (y + y2)/2;
        var host = T.filter(function(m){ return m.key !== "mdC" && Math.abs(m.spawn.y - ym) < 1.9; }).sort(function(p, q){ return (q.spawn.z + q.half[2]) - (p.spawn.z + p.half[2]); })[0]; if(!host) return;
        [b.x0 + 0.6, b.x1 - 0.6].forEach(function(x){ H.add(host, "box", 0x2F333B, x, ym, z, 1.2, y2 - y, 0.4); }); });
      var top = T.filter(function(m){ return m.key === "g7roofL"; })[0];
      if(top) H.add(top, "box", 0x2F333B, (b.x0 + b.x1)/2, b.y1 - 0.9, (b.z0 + b.z1)/2, b.x1 - b.x0 + 0.6, 2.2, b.z1 - b.z0 + 0.6); };
    // L13 Canal Warehouses (lane B rebuild, gate-10 independent review 09/12 19:30: 4·2·3·3·3). Hanseatic brick warehouse
    // tower + six stepped-gable warehouses. Look only:
    //  - tower: cream string course every 3 storeys + a cream parapet band (base / middle / top), dark brick corner piers per
    //    storey, a round rose window (cream ring, dark glass, cross tracery) on the storey under the parapet
    //  (the spire is left as built: its faces are one mesh, a recolour by kd broke it into floating bands)
    //  - warehouses: one value warmer brick (orange-red) than the tower; gable copings thicker cream
    RECIPES["Canal Warehouses"] = function(by){ var A = by.A, CR = 0xE8DCB8;
      if(A){ var b = H.box(A), cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, W = b.x1 - b.x0, D = b.z1 - b.z0;
        var bw = A.filter(function(m){ return m.key === "bkw" || m.key === "bk"; }), wt = H.top(bw);
        var sl = A.filter(function(m){ return m.key === "mdB"; }).map(function(m){ return m.spawn.y; }).sort(function(p, q){ return p - q; });
        var at = function(y){ return bw.filter(function(m){ return Math.abs(m.spawn.y - y) < 1.9; }).sort(function(p, q){ return (q.spawn.z + q.half[2]) - (p.spawn.z + p.half[2]); })[0]; };
        sl.forEach(function(y, i){ if(i === 0 || i % 3 !== 0) return; var h = at(y + 0.5) || at(y - 0.5); if(h) H.add(h, "box", CR, cx, y, cz, W + 0.5, 0.7, D + 0.5); });
        var hp = at(wt - 1); if(hp) H.add(hp, "box", CR, cx, wt - 0.35, cz, W + 0.6, 0.7, D + 0.6);
        var ys = sl.concat([wt]); for(var i = 0; i + 1 < ys.length; i++){ var y0 = ys[i], y1 = ys[i + 1]; if(y1 - y0 < 0.5) continue; var h2 = at((y0 + y1)/2); if(!h2) continue;
          [b.x0 + 0.5, b.x1 - 0.5].forEach(function(x){ H.add(h2, "box", 0x6A2519, x, (y0 + y1)/2, b.z1 + 0.12, 1.0, y1 - y0, 0.3); }); }
        var ry = (sl[sl.length - 3] + sl[sl.length - 2])/2 - 0.2, hr = at(ry);   // the storey with the old square window
        if(hr){ var z = b.z1 + 0.14; H.add(hr, "cyl", CR, cx, ry, z, 3.4, 0.12, 3.4, Math.PI/2, 0, 0); H.add(hr, "cyl", 0x2E3A4A, cx, ry, z + 0.05, 2.6, 0.12, 2.6, Math.PI/2, 0, 0);
          H.add(hr, "box", CR, cx, ry, z + 0.1, 2.6, 0.2, 0.1); H.add(hr, "box", CR, cx, ry, z + 0.1, 0.2, 2.6, 0.1); H.add(hr, "cyl", CR, cx, ry, z + 0.12, 0.8, 0.12, 0.8, Math.PI/2, 0, 0); }
        // round 2 (re-score 4·3·3·3·4): a base. Dark granite plinth all round the ground storey with a cream cap, a tall
        // cream-framed entrance arch on the canal face; the four corner turret caps 1.7x (grown upward from their base)
        var g0 = sl[0], hb = at(g0/2); if(hb){ H.add(hb, "box", 0x5A4A40, cx, 0.6, cz, W + 0.3, 1.2, D + 0.3); H.add(hb, "box", CR, cx, 1.25, cz, W + 0.4, 0.2, D + 0.4);
          var zb = b.z1 + 0.16; H.add(hb, "box", CR, cx, 1.9, zb, 3.0, 3.8, 0.12); H.add(hb, "cyl", CR, cx, 3.8, zb, 3.0, 0.12, 3.0, Math.PI/2, 0, 0);
          H.add(hb, "box", 0x3A2A22, cx, 1.7, zb + 0.05, 2.0, 3.4, 0.12); H.add(hb, "cyl", 0x3A2A22, cx, 3.4, zb + 0.05, 2.0, 0.12, 2.0, Math.PI/2, 0, 0); }
        A.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.g === "cone" && (q.c === 0x6e9c9a || q.c === 0x4f7f7c) && q.s.y < 5 && Math.abs(m.spawn.x + q.o.x - cx) > W/2 - 1.8 && Math.abs(m.spawn.z + q.o.z - cz) > D/2 - 1.8){ var h0 = q.s.y; q.s.x *= 1.7; q.s.y *= 1.7; q.s.z *= 1.7; q.o.y += (q.s.y - h0)/2; } }); });
      }
      ["B", "C", "D", "E", "F", "G"].forEach(function(id){ var L = by[id]; if(!L) return; var wt = H.top(L.filter(function(m){ return m.key === "bkw" || m.key === "bk"; }));
        L.forEach(function(m){ if(m.tint === 0xb8452e) m.tint = 0xC0583C; else if(m.tint === 0x7e2e1f) m.tint = 0x9A3A28; else if(m.tint === 0x9c3a26) m.tint = 0xB04A32;
          (m.kd || []).forEach(function(q){ if(q.g === "box" && q.c === 0xb8452e) q.c = 0xC0583C; else if(q.g === "box" && q.c === 0x9c3a26) q.c = 0xB04A32;
            else if(q.g === "box" && q.c === 0xf3e6cc && m.spawn.y + q.o.y > wt - 0.3){ q.c = CR; q.s.y *= 1.6; } }); }); }); };
    // L3 Market Hall (lane A rebuild, tower 30.2 m): two market stalls (counters, striped awnings, goods) stood between the tower's
    // ground posts, right on the lesson's members. They go (the stalls under the side houses stay); the posts read clean.
    // (21:30, Lead: "legs still do not read at the opening camera") the posts stood brown on the grey paving in the tower's own shadow:
    // the paving under the tower goes pale stone and the ground-storey posts one value darker, so the post / gap rhythm reads.
    RECIPES["Market Hall"] = function(by){ var A = by.A; if(!A) return;
      H.drop(A, function(q, m){ return m.spawn.y + q.o.y < 3 && (q.g === "box" || q.g === "ibox") && (q.c === 0xc58b55 || q.c === 0xd8442e || q.c === 0xf4ede0 || q.c === 0xf2c230 || q.c === 0x5ba35a || q.c === 0xe8803a); });
      if(by.A_base) H.paint(by.A_base, { 0xb9b2a6:0xE6DCC6, 0x8e877c:0xCFC3AA }, "box");
      // ?lvl3=1 (Lead 10/12, lane A first-time notes: "the stilts look decorative"): the striped stalls at the feet of the six houses
      // sit between their stilts; dropped (subtraction only) so the dark stilts read as the legs
      if(QA.get("lvl3") === "1") ["B", "C", "D", "E", "F", "G"].forEach(function(id){ if(by[id]) H.drop(by[id], function(q, m){ return m.spawn.y + q.o.y < 3 && (q.g === "box" || q.g === "ibox") && (q.c === 0xc58b55 || q.c === 0xd8442e || q.c === 0xf4ede0 || q.c === 0xf2c230 || q.c === 0x5ba35a || q.c === 0xe8803a); }); });
      A.forEach(function(m){ if(m.key !== "wpost" || m.spawn.y - m.half[1] > 0.5) return; if(m.tint === 0x8a5a33) m.tint = 0x5A3A22;
        (m.kd || []).forEach(function(q){ if((q.g === "box" || q.g === "ibox") && q.c === 0x8a5a33) q.c = 0x5A3A22; }); }); };
    // L14 Crescent Row (lane B rebuild ed59bea) vs ART-BRIEF: two signature details missing on T. The slate dome over the clock
    // storey is a "bush" mesh that does not render (cream disc, then the lantern floating 4 m above); it becomes four stepped slate
    // drums (a low round dome) stopping just under the lantern. The 4-column portico has no pediment; a cream entablature + triangular pediment go on it.
    RECIPES["Crescent Row"] = function(by){ var T = by.T || by.A; if(!T) return; var b = H.box(T), cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
      var top = T.reduce(function(a, m){ return !a || m.spawn.y > a.spawn.y ? m : a; }, null), dy = 0;
      T.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.g === "bush" && q.c === 0x5b6470){ dy = m.spawn.y + q.o.y; } }); });
      H.drop(T, function(q){ return q.g === "bush" && q.c === 0x5b6470; });
      if(top && dy){ [[6.8, 1.0, 0], [6.0, 0.9, 0.9], [4.8, 0.8, 1.7], [3.0, 0.7, 2.4]].forEach(function(r){ H.add(top, "cyl", 0x5B6470, cx, dy + r[2] + r[1]/2 - 0.3, cz, r[0], r[1], r[0]); });
        H.add(top, "cyl", 0xE9E1CF, cx, dy - 0.25, cz, 7.0, 0.25, 7.0); }
      var cols = []; T.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.g === "cyl" && q.c === 0xf6f2ea && q.s.y > 8) cols.push({ m:m, x:m.spawn.x + q.o.x, y:m.spawn.y + q.o.y + q.s.y/2, z:m.spawn.z + q.o.z }); }); });
      if(cols.length >= 2){ var yt = Math.max.apply(null, cols.map(function(c){ return c.y; })), z = cols[0].z, xs = cols.map(function(c){ return c.x; }), w = Math.max.apply(null, xs) - Math.min.apply(null, xs) + 2.4;
        var host = T.filter(function(m){ return Math.abs(m.spawn.y - yt) < 2.2; }).sort(function(p, q){ return (q.spawn.z + q.half[2]) - (p.spawn.z + p.half[2]); })[0] || cols[0].m;
        H.add(host, "box", 0xE9E1CF, cx, yt + 0.35, z, w, 0.7, 1.4); H.add(host, "box", 0xCFC6B3, cx, yt + 0.75, z + 0.05, w + 0.3, 0.12, 1.5);
        H.add(host, "prism", 0xE9E1CF, cx, yt + 0.8 + 1.1, z, 1.3, 2.2, w + 0.2, 0, Math.PI/2, 0);
        H.add(host, "prism", 0xCFC6B3, cx, yt + 0.8 + 1.0, z + 0.62, 0.06, 1.4, w - 2.0, 0, Math.PI/2, 0); } };
    // L44 Glass Spine (Level, SH): AI testers could not FIND the core (4 concrete columns 1.5 m at x/z +-1.7, ground to roof) behind
    // the glass and the podium; they spread TNT on the podium / glass. Look only: the core is drawn on the street face as a dark
    // "spine": a solid strip as wide as the core on the podium face (the storeys whose core counts), one piece per core storey hosted
    // on that core member (it falls with the core), with a cream edge.
    RECIPES["Glass Spine"] = function(by){ var A = by.A; if(!A) return; var b = H.box(A);
      var core = A.filter(function(m){ return (m.key === "core7" || m.key === "hrc") && m.spawn.z > 0 && m.spawn.x < 0; });
      var zt = Math.max.apply(null, A.filter(function(m){ return m.key === "mglass"; }).map(function(m){ return m.spawn.z + m.half[2]; })), zp = b.z1;
      core.forEach(function(m){ var y0 = m.spawn.y - m.half[1], y1 = m.spawn.y + m.half[1], ym = (y0 + y1)/2, h = y1 - y0;
        var inPod = A.some(function(o){ return (o.key === "cpan" || o.key === "a1lite") && Math.abs(o.spawn.y - ym) < o.half[1] + 0.1 && o.spawn.z + o.half[2] > zt + 0.5; });
        // (23:35, Lead: testers threw TNT at the strip on storeys 2-6, +0 %: only the core INSIDE the podium counts, so a full-height
        // strip taught the wrong target) the spine is drawn only where it counts: the podium storeys. Above it the glass is back.
        if(!inPod) return; var z = zp + 0.12;
        H.add(m, "box", 0x5A6068, 0, ym, z, 4.6, h, 0.16); H.add(m, "box", 0xE9E1CF, -2.45, ym, z + 0.02, 0.3, h, 0.18); H.add(m, "box", 0xE9E1CF, 2.45, ym, z + 0.02, 0.3, h, 0.18); }); };
    // the pale kerb round a protected building's footprint (first drawn for L39; Lead 10/12 also L47, where testers saw the protected
    // building only after tapping it): ground decor on the keep's own base, the same on every level that uses it
    var keepKerb = function(){ blocks.forEach(function(K){ if(!K.keep || K.key !== "kbase") return;
      var x0 = K.spawn.x - K.half[0] - 0.5, x1 = K.spawn.x + K.half[0] + 0.5, z0 = K.spawn.z - K.half[2] - 0.5, z1 = K.spawn.z + K.half[2] + 0.5, y = 0.12, c = 0xF3EEE4;
      H.add(K, "box", c, (x0 + x1)/2, y, z0, x1 - x0, 0.24, 0.4); H.add(K, "box", c, (x0 + x1)/2, y, z1, x1 - x0, 0.24, 0.4);
      H.add(K, "box", c, x0, y, (z0 + z1)/2, 0.4, 0.24, z1 - z0); H.add(K, "box", c, x1, y, (z0 + z1)/2, 0.4, 0.24, z1 - z0); }); };
    // L39 Sky Steps (Boss): AI testers lost far: on the black steel tower Q they "can't see which legs are cut", and two hit the blue
    // (protected) house. Look only:
    //  - Q's ground storey steel legs get the yellow / ink hazard band of L50 (STYLE-GUIDE §5 tape colours), hosted on each leg: a leg
    //    that is cut takes its band with it, so the remaining banded legs say what still stands
    //  - the protected house gets a pale kerb round its footprint on the ground, so its edge reads against the tower base
    RECIPES["Sky Steps"] = function(by){ var Q = by.Q;
      if(Q){ var legs = Q.filter(function(m){ return m.key === "steel" && m.spawn.y - m.half[1] < 0.3; });
        // (Lead 10/12, testers 0/3: from the opening view the back legs hide exactly behind the front ones and players put two TNT
        // on the same front legs) bands hug the leg (+0.04, was +0.14: the fat bands hid the back legs' edges) and the back pair
        // wears white / ink so the sliver that shows beside a front leg reads as a second leg, not as its shadow.
        var zMid = legs.reduce(function(a, m){ return a + m.spawn.z; }, 0)/(legs.length || 1);
        legs.forEach(function(m){ var w = 2*m.half[0] + 0.04, d = 2*m.half[2] + 0.04, y0 = m.spawn.y - m.half[1] + 0.4, back = m.spawn.z < zMid - 0.5;
          for(var k = 0; k < 4; k++) H.add(m, "box", k % 2 ? 0x2B2140 : (back ? 0xF3EEE4 : 0xFFB400), m.spawn.x, y0 + k*0.45 + 0.35, m.spawn.z, w, 0.45, d); });
        // (21:50, Lead: testers still cannot tell a cut leg from a standing one) each leg stands on a concrete footing that belongs
        // to the GROUND (hosted on Q_base, which never moves), with a yellow top edge. A cut leg leaves its footing bare: an empty
        // yellow-rimmed pad = a leg that is gone. Nothing new is shown on the leg itself.
        var G = by.Q_base && by.Q_base[0];
        if(G) legs.forEach(function(m){ var w = 2*m.half[0] + 0.7, d = 2*m.half[2] + 0.7;
          H.add(G, "box", 0x8A8478, m.spawn.x, 0.25, m.spawn.z, w, 0.5, d); H.add(G, "box", 0xFFB400, m.spawn.x, 0.53, m.spawn.z, w + 0.04, 0.08, d + 0.04); }); }
      keepKerb(); };
    // L34 Rivet Depot (lane C WIP, PICK-34c): AI testers never used the red drums: six small drums loose on the sand did not read as a
    // fuel store. Look only, with what a real depot has: a dark oil-stained concrete apron under the drums and a low concrete bund
    // wall round it (open towards the tower). No marker, no colour accent: concrete tones only.
    RECIPES["Rivet Depot"] = function(by){ var G = by.T_base && by.T_base[0]; if(!G) return;
      var D = blocks.filter(function(b){ return b.key === "tank" && !b.dead; }); if(!D.length) return;
      var x0 = Math.min.apply(null, D.map(function(b){ return b.spawn.x - b.half[0]; })) - 1.2, x1 = Math.max.apply(null, D.map(function(b){ return b.spawn.x + b.half[0]; })) + 1.2;
      var z0 = Math.min.apply(null, D.map(function(b){ return b.spawn.z - b.half[2]; })) - 1.2, z1 = Math.max.apply(null, D.map(function(b){ return b.spawn.z + b.half[2]; })) + 1.2;
      var cx = (x0 + x1)/2, cz = (z0 + z1)/2, c = 0xA9A398;
      H.add(G, "box", 0x5E5A55, cx, 0.04, cz, x1 - x0, 0.08, z1 - z0);
      H.add(G, "box", c, cx, 0.3, z0, x1 - x0 + 0.4, 0.6, 0.3); H.add(G, "box", c, cx, 0.3, z1, x1 - x0 + 0.4, 0.6, 0.3); H.add(G, "box", c, x1, 0.3, cz, 0.3, 0.6, z1 - z0); };
    // L10 Fire Lookout (lane A d00d7b1): the two lodges B, C are the market-house kit of L3 and still carry its market stalls (counters,
    // striped awnings, goods) on the ground storey: a market at a forest lookout tells the wrong story and repeats L3. Stalls go.
    RECIPES["Fire Lookout"] = function(by){ ["B", "C"].forEach(function(id){ var L = by[id]; if(!L) return;
      H.drop(L, function(q, m){ return m.spawn.y + q.o.y < 3 && (q.g === "box" || q.g === "ibox") && (q.c === 0xc58b55 || q.c === 0xd8442e || q.c === 0xf4ede0 || q.c === 0xf2c230 || q.c === 0x5ba35a || q.c === 0xe8803a); });
      // (Lead 09/12 23:00, approved) the red market-house roof -> the brown board roof of the bins D, G (their own two tones)
      var top = H.top(L); L.forEach(function(m){ (m.kd || []).forEach(function(q){ if(m.spawn.y + q.o.y < top - 2.5) return;
        if(q.c === 0x8e3e2d) q.c = 0x5E4330; else if(q.c === 0xb0503a) q.c = 0x7C5A3C; }); }); }); };
    // L4 Lighthouse (lane A 989eeac): the two bath houses E, F are L6's kit in L6's own teal / red, and the two bins B, C are the
    // green-board bins of L7 / L10: three levels in a row looked alike. Same kits, new story by tone only (a fishing harbour):
    //  - E, F keeper's / boat houses: white boards kept, trims + roof weathered sea-green and ochre
    //  - B, C net sheds: tarred black timber instead of green boards
    RECIPES["Lighthouse"] = function(by){
      [["E", 0x3d8cb0, 0x4F7A6A], ["F", 0xd8482e, 0xB8873A]].forEach(function(t){ var L = by[t[0]]; if(!L) return;
        L.forEach(function(m){ if(m.tint === t[1]) m.tint = t[2]; (m.kd || []).forEach(function(q){ if(q.c === t[1]) q.c = t[2]; }); }); });
      ["B", "C"].forEach(function(id){ var L = by[id]; if(!L) return;
        L.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.c === 0x2e5541) q.c = 0x3A3632; else if(q.c === 0x3f6f55) q.c = 0x4A4540; }); }); });
      // GD-42 (designer 10/12): E and F stood on a saturated blue pad (#4c8db0), the colour of the protected-building pad (taught at
      // L15): the designer kept them and lost. Their pads go the neutral paving of the early levels.
      ["E_base", "F_base"].forEach(function(id){ if(by[id]) H.paint(by[id], { 0x4c8db0:0xB9B2A6 }, "box"); }); };
    // L6 Seaside Pier (GD-42 scan 10/12): the sea under every pier building was the same saturated blue as the protected pad. The
    // water stays (it is the pier's story) but goes a grey-green sea tone, far from the protected blue.
    // Lead 10/12: the three pier houses painted protected-blue (#3d8cb0 walls / roof) still read as "keep it": sage green instead.
    RECIPES["Seaside Pier"] = function(by){ Object.keys(by).forEach(function(id){ if(/_base$/.test(id)) H.paint(by[id], { 0x4c8db0:0x4F7C78, 0x7fb3cf:0x7FA39C }, "box");
      else H.paint(by[id], { 0x3d8cb0:0x6B8A5E }); }); };
    // L15 Bell Tower Hall (lane B f20e96e): built from the same brick kit as L13 Canal Warehouses (same bricks, stepped gables, copper
    // pyramid tower), two levels apart: it read as L13 again. ART-BRIEF 15 = a Victorian civic hall. Look only, by its stone dressing:
    //  - every hall / wing: a cream stone string course at every floor + alternating cream quoins on the two street corners
    //  - the bell tower: thick cream bands at storeys 1, 6 and 11 (brief §2)
    RECIPES["Bell Tower Hall"] = function(by){ var CR = 0xE9E1CF;
      ["B", "C", "D", "E", "F", "G", "H", "I"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
        var sl = L.filter(function(m){ return m.key === "mdB"; }).sort(function(p, q){ return p.spawn.y - q.spawn.y; });
        var lv = [0].concat(sl.map(function(m){ return m.spawn.y + m.half[1]; }));
        sl.forEach(function(m){ var y = m.spawn.y + m.half[1]; H.add(m, "box", CR, cx, y - 0.1, cz, W + 0.3, 0.4, D + 0.3); });
        for(var i = 0; i + 1 < lv.length; i++){ var y0 = lv[i], y1 = lv[i + 1], host = i ? sl[i - 1] : L.filter(function(m){ return m.spawn.y < 2.5; })[0]; if(!host) continue;
          var n = Math.max(2, Math.round((y1 - y0)/0.9)), h = (y1 - y0 - 0.4)/n;
          for(var k = 0; k < n; k++){ var w = (k + i) % 2 ? 1.0 : 0.6, yy = y0 + 0.2 + (k + 0.5)*h;
            [[b.x0, -1], [b.x1, 1]].forEach(function(c){ H.add(host, "box", CR, c[0] - c[1]*(w/2 - 0.12), yy, b.z1 + 0.06, w, h - 0.08, 0.16); H.add(host, "box", CR, c[0] + c[1]*0.06, yy, b.z1 - w/2 + 0.12, 0.16, h - 0.08, w); }); } } });
      var A = by.A; if(A){ var b = H.box(A), W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
        var sl = A.filter(function(m){ return m.key === "mdB"; }).sort(function(p, q){ return p.spawn.y - q.spawn.y; });
        [1, 6, 11].forEach(function(i){ var m = sl[i - 1]; if(!m) return; H.add(m, "box", CR, cx, m.spawn.y + m.half[1] - 0.2, cz, W + 0.5, 0.9, D + 0.5); }); } };
    // L2 Pit Head (lane A 817d905): four identical red-board ore bins (phê 3.6). Same kit and blocks; each bin its own board tone
    // from tones already in the game (a pit head is built and patched over years): F keeps the red oxide, B weathered grey timber,
    // C yellow ochre, E dark creosote brown. Battens follow one value darker.
    RECIPES["Pit Head"] = function(by){
      [["B", 0x8C8478, 0x6F675E], ["C", 0xB8873A, 0x8E6A2E], ["E", 0x5E4330, 0x4A3526]].forEach(function(t){ var L = by[t[0]]; if(!L) return;
        L.forEach(function(m){ if(m.tint === 0xb8432f) m.tint = t[1];
          (m.kd || []).forEach(function(q){ if(q.c === 0xb8432f) q.c = t[1]; else if(q.c === 0x8e3324) q.c = t[2]; }); }); }); };
    // L58 Sister Spires (AI tester 10/12: "looks like a real famous twin tower"; public repo rule, no copy of a real building).
    // The tell was the stepped glass crown + centred pinnacle on each slim glass tower, plus the sky bridge between them. Look only:
    // the stepped crown, its 4 corner posts and the centre mast go; each tower gets a flat dark cornice and an open steel crown
    // frame around a plant box (the back tower R taller, with one short mast off-centre); the every-3-storeys bands go dark so the
    // shafts read as horizontal stacks, not silver needles. Nothing at the foot.
    RECIPES["Sister Spires"] = function(by){ var DK = 0x3B4450, FR = 0x4A525C;
      ["A", "Q", "R"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, w = b.x1 - b.x0, d = b.z1 - b.z0;
        if(w > 7 || d > 7) return;   // only the slim glass towers this recipe was written for
        H.drop(L, function(q, m){ return q.g === "box" && m.spawn.y + q.o.y > b.y1 - 0.3 && (q.c === 0x8d9aa3 || q.c === 0x86ccdd || q.c === 0x8e9299); });
        L.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.g === "box" && q.c === 0x8d9aa3 && q.s.y < 0.35 && q.s.x >= w - 0.1) q.c = FR; }); });
        var top = L.reduce(function(a, m){ return (!a || m.spawn.y + m.half[1] > a.spawn.y + a.half[1]) ? m : a; }, null), y = b.y1, hf = id === "R" ? 4.2 : 3.0;
        H.add(top, "box", DK, cx, y + 0.35, cz, w + 0.5, 0.7, d + 0.5);
        H.add(top, "box", 0x6E7680, cx, y + 0.7 + 0.7, cz, w*0.5, 1.4, d*0.5);
        [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ H.add(top, "box", FR, cx + q[0]*(w/2 - 0.1), y + 0.7 + hf/2, cz + q[1]*(d/2 - 0.1), 0.28, hf, 0.28); });
        [-1, 1].forEach(function(s){ H.add(top, "box", FR, cx, y + 0.7 + hf - 0.15, cz + s*(d/2 - 0.1), w, 0.3, 0.28); H.add(top, "box", FR, cx + s*(w/2 - 0.1), y + 0.7 + hf - 0.15, cz, 0.28, 0.3, d); });
        if(id === "R") H.add(top, "box", 0x8E9299, cx + w*0.28, y + 0.7 + hf + 1.2, cz - d*0.28, 0.18, 2.4, 0.18); });
      // ?lvspire=1 (Lead 10/12, Level D r1: testers lose the third spire behind the front one): the back spire R's glass goes a deeper
      // blue-grey and its frame a darker grey, so it reads as a separate tower behind, not as part of the front one. Colour only.
      if(QA.get("lvspire") === "1" && by.R) by.R.forEach(function(m){ if(m.key === "glass") m.tint = 0x5F7F92;
        else if(m.key === "concrete" || m.key === "slab") m.tint = 0x7C828A; (m.kd || []).forEach(function(q){ if(q.c === 0x86ccdd) q.c = 0x5F7F92; else if(q.c === 0x4A525C || q.c === 0x8d9aa3) q.c = 0x3B4450; }); }); };
    // red drums (L.tanks, prop "tank": red cylinder 0.9 x 1.2): AI testers 10/12 on 40 / 55 did not see them before losing. The
    // game's drum look stays (red body); two white hoops per drum make the "fuel drum" read at 393 px. Decor on the prop itself, so
    // it goes with the drum when it pops.
    // drum skin (Lead 10/12, L40 / L46: drums in shade beside red-orange brick read dark and brownish): a bright signal-red skin and a
    // dark lid on the drum itself (decor on the prop, same size + 1.5 cm), under the white hoops. Collider untouched.
    var drumSkin = function(){ blocks.forEach(function(b){ if(b.key !== "tank" || b.dead) return; var d = 2*b.half[0] + 0.03, h = 2*b.half[1];
      H.add(b, "cyl", 0xF2362A, b.spawn.x, b.spawn.y, b.spawn.z, d, h + 0.01, d); H.add(b, "cyl", 0x2E3238, b.spawn.x, b.spawn.y + h/2 + 0.02, b.spawn.z, d*0.92, 0.04, d*0.92); }); };
    // drum pad (behind ?lvdrumpad=1, Lead 10/12 L40 fallback): each drum stands on a dark asphalt pad with a yellow rim, the same
    // pad as the L39 leg footings / the L55 drum plate; ground decor on the level's base under the drum, the drum itself untouched
    var drumPad = function(by){ if(QA.get("lvdrumpad") !== "1") return 0; var G = null, n = 0;
      Object.keys(by).forEach(function(id){ if(!G && /_base$/.test(id)) G = by[id][0]; });
      if(!G) return 0;
      blocks.forEach(function(b){ if(b.key !== "tank" || b.dead) return; var d = 2*b.half[0] + 0.7;
        H.add(G, "box", 0x3A3D42, b.spawn.x, 0.04, b.spawn.z, d, 0.08, d); H.add(G, "box", 0xFFB400, b.spawn.x, 0.05, b.spawn.z, d + 0.16, 0.06, d + 0.16); n++; }); return n; };
    var drumHoops = function(){ var n = 0; blocks.forEach(function(b){ if(b.key !== "tank" || b.dead) return; var d = 2*b.half[0] + 0.05, y = b.spawn.y;
      [-0.3, 0.3].forEach(function(o){ H.add(b, "cyl", 0xF4F1EA, b.spawn.x, y + o, b.spawn.z, d, 0.12, d); }); n++; }); return n; };
    // L55 Sky Saucer: the lesson is the red drums at the tower foot; the yellow / ink hazard plate under them was the loudest thing
    // there (a "target mat"). Plate dark asphalt with yellow chevrons so the red drums are the brightest; hoops on the drums.
    RECIPES["Sky Saucer"] = function(by){ if(by.A_base) H.paint(by.A_base, { 0xf2c230:0x3A3D42, 0x2b2140:0xE8B23A }, "box"); drumHoops(); };
    // L54 Canal Row (AI testers 10/12: 0/3 first try, "dark piers invisible / unmarked"). The dark piers of each house's ground
    // storey sat inside a full shopfront (glass, lit panes, striped awnings, stone collars round every pier) and read as a shop
    // frame. Subtraction only, no accent on the piers (L44 rule): the shopfront decor of the ground storey goes, so the dark piers
    // stand as posts between the house's own coloured panels; the fascia band and the cornice line stay.
    RECIPES["Canal Row"] = function(by){ Object.keys(by).forEach(function(id){ var L = by[id]; if(/_base$/.test(id)) return;
      if(!L.some(function(m){ return (m.key === "hrc" || m.key === "hard7i") && m.tint === 0x6e6a60; })) return;
      H.drop(L, function(q, m){ var y = m.spawn.y + q.o.y; if(y > 4.0) return false;
        if(q.g === "lit") return true;
        if(q.g !== "box") return false;
        if(q.c === 0x9fc3d6 && q.s.y > 2) return true;                                    // shop glass
        if(q.s.y < 0.1 && q.s.x < 1.4 && q.s.z > 1.0) return true;                           // awning stripes
        if(q.c === 0x8e8676 && q.s.y <= 0.6) return true;                                    // pier collars, shop side trims
        return false; }); }); };
    // L57 Grain Elevator (AI testers 10/12, phê 3.0: "after wave 1 a weightless doll-house skeleton stands", nobody saw that the big
    // RC columns were hurt). The 4 big RC columns (hrc) already carry v14's hidden damage stages (rcDecor: chips + cracks at stage 1,
    // cover gone + rebar at stage 2), drawn at the L32 pier size: on a 4.9 m column at phone size they vanish. Size only, like lane D's
    // RC_K for L44: each stage mark 1.5x taller (offset 1.3x, so it stays on the 4.9 m column), 1.25x wider. No mark is added and no member gets the stage logic it
    // did not have (m14s stays as built), so the damage path is the same code on the same members.
    RECIPES["Grain Elevator"] = function(by){ var A = by.A; if(!A) return;
      A.forEach(function(b){ if(b.key !== "hrc" || b.m14s == null || !b.kd || b.lvartRC) return; b.lvartRC = 1;
        b.kd.forEach(function(e){ if(!e.m14) return; var crack = Math.min(e.m14.s.x, e.m14.s.z) < 0.07 && e.m14.s.y > 1.2; e.m14.s.x *= 1.25; e.m14.s.z *= 1.25; e.m14.s.y *= crack ? 1.15 : 1.5; e.m14.v *= crack ? 1.0 : 1.3; }); }); };
    // L37 Radio Mast (Lead 10/12, lane B testers spent wave 1 on the steel: nothing said which part was steel). The mast's steel legs
    // were painted in aviation bands, orange / white by storey, and read as brick and timber. Tone only: the legs take the game's own
    // steel (the member's material colour, as the steel legs of L39 / L52); the red / white pole on top keeps the radio-mast story.
    RECIPES["Radio Mast"] = function(by){ Object.keys(by).forEach(function(id){ if(/_base$/.test(id)) return;
      by[id].forEach(function(m){ if(m.key === "steel" && (m.tint === 0xe07b2e || m.tint === 0xf6f2ea)) m.tint = undefined; }); }); };
    // L51 Water Tower Hill (Lead 10/12, option b): players could not tell which way the tank falls because the two houses either side
    // were the same red brick. One house (C) goes buff / yellow brick so they can be named apart; the tank legs stay neutral (no colour
    // on the legs: NOHINT).
    RECIPES["Water Tower Hill"] = function(by){ var C = by.C; if(!C) return;
      H.paint(C, { 0xb5543a:0xD2B06E, 0x8c3e2b:0xA8864E, 0xc9714e:0xC9A463 }); };
    // L5 Red Barn (?lvbarn=1, Lead 10/12, lane A first-time notes: 3/3 testers lost the red barn behind the silos). The four silos were
    // the same warm orange timber as the barn's red boards, so barn and silos merged. Tone only: the silos go weathered silver-grey
    // timber (the L2 / L9 tone), the barn keeps its red and white: it is the one warm building on the yard.
    RECIPES["Red Barn"] = function(by){ if(QA.get("lvbarn") !== "1") return;
      ["B", "C", "E", "F"].forEach(function(id){ if(by[id]) H.paint(by[id], { 0xc58b55:0x9C968C, 0xd3a06a:0xB3ADA2, 0x8a5a33:0x7E786E }); }); };
    // L40 Ice Rink (Level WIP, agreed with Level 10/12): the brick cottages round the rink hall had bright red-orange roofs that pulled
    // the eye off the hall (and read as candy). Tone only: their roofs go slate; the hall stays the brightest object.
    RECIPES["Ice Rink"] = function(by){ Object.keys(by).forEach(function(id){ var L = by[id]; if(/_base$/.test(id)) return;
      if(!L.some(function(m){ return m.key === "g7roofL" && m.tint === 0xc9714e; })) return;
      var top = H.top(L);
      L.forEach(function(m){ if(m.key === "g7roofL" && m.tint === 0xc9714e) m.tint = 0x4F5A68;
        (m.kd || []).forEach(function(q){ if(m.spawn.y + q.o.y < top - 3) return; if(q.c === 0xc9714e) q.c = 0x4F5A68; else if(q.c === 0xb0503a) q.c = 0x4F5A68; else if(q.c === 0x8e3e2d && q.g !== "box") q.c = 0x3B4450; }); }); });
      // AI testers 10/12: "the roof looks like paper / pre-smashed" (white folded sheets over the rink hall) and "drums invisible".
      // Hall roof sheets -> zinc grey (two tones keep the folds); hoops on the red drums.
      if(by.A){ var tA = H.top(by.A); H.paintIf(by.A, { 0xd9d3c6:0x8C939B, 0xeee9df:0x9EA5AD }, function(q, m){ return q.g === "box" && q.s.y < 0.3 && q.s.x > 4 && m.spawn.y + q.o.y > tA - 2.5; }); }
      drumSkin(); drumHoops(); drumPad(by); };
    // L46 Palm House (Lead 10/12: the red drums "look like they do nothing"): the same drum skin + hoops as L40 / L55.
    RECIPES["Palm House"] = function(by){ drumSkin(); drumHoops(); };
    // L9 Water Tower (lane A f7cb727): the two bins B, C are the green-board bins of L7 / L10 (L10 is the next level). Tone only:
    // weathered silver-grey boards (the green kit stays the L7 / L10 look; L4 uses tarred black).
    RECIPES["Water Tower"] = function(by){ ["B", "C"].forEach(function(id){ var L = by[id]; if(!L) return;
      L.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.c === 0x2e5541) q.c = 0x8C8478; else if(q.c === 0x3f6f55) q.c = 0x6F675E; }); }); }); };
    // L16 Station Hotel (lane B rebuild) vs ART-BRIEF 16: the clock tower's two signature details were missing / too small:
    //  (1) the great arched gateway at the tower foot: NOT drawn (Lead 10/12: it frames the TNT spot, NOHINT; L16 sits at the gate-3
    //      limit) -> the built small arched door stays
    //  (2) the clock storey's stone balcony -> a stone slab all round under the clock storey with a low balustrade
    RECIPES["Station Hotel"] = function(by){ var T = null, th = -1;
      Object.keys(by).forEach(function(id){ if(/_base$/.test(id)) return; var t = H.top(by[id]); if(t > th){ th = t; T = by[id]; } }); if(!T) return;
      var b = H.box(T), cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, W = b.x1 - b.x0, D = b.z1 - b.z0, CR = 0xE9DCC0;
      var at = function(y){ return T.filter(function(m){ return Math.abs(m.spawn.y - y) < 2.2; }).sort(function(p, q){ return (q.spawn.z + q.half[2]) - (p.spawn.z + p.half[2]); })[0]; };
      var sl = T.filter(function(m){ return /^md/.test(m.key); }).sort(function(p, q){ return p.spawn.y - q.spawn.y; });
      var cs = sl[sl.length - 2]; if(cs){ var y = cs.spawn.y + cs.half[1];
        H.add(cs, "box", CR, cx, y + 0.15, cz, W + 2.0, 0.35, D + 2.0);
        [[0, D/2 + 0.95, W + 2.0, 0.18], [0, -D/2 - 0.95, W + 2.0, 0.18], [W/2 + 0.95, 0, 0.18, D + 2.0], [-W/2 - 0.95, 0, 0.18, D + 2.0]].forEach(function(r){
          H.add(cs, "box", CR, cx + r[0], y + 0.75, cz + r[1], r[2], 0.12, r[3]); });
        for(var k = -3; k <= 3; k++) H.add(cs, "box", CR, cx + k*(W + 1.8)/6, y + 0.5, b.z1 + 0.95, 0.16, 0.5, 0.16); } };
    // L11 Hop Kiln (lane A 9477c33): the two flank cottages E, F (g7oCott) wear the same red roof tone as the kiln cones: four red
    // cones of the same value fight for the eye. Tone only: cottage roofs slate, shutters dark; the kilns' red cones stay the only red.
    RECIPES["Hop Kiln"] = function(by){ ["E", "F"].forEach(function(id){ var L = by[id]; if(!L) return; var top = H.top(L);
      L.forEach(function(m){ if(m.key === "g7roofL" && m.tint === 0xc9714e) m.tint = 0x4F5A68;
        (m.kd || []).forEach(function(q){ if(q.c === 0x3f6f55) q.c = 0x2B2F36; else if(m.spawn.y + q.o.y > top - 3 && (q.c === 0xb0503a || q.c === 0xc9714e)) q.c = 0x4F5A68; else if(m.spawn.y + q.o.y > top - 3 && q.c === 0x8e3e2d && q.g !== "box") q.c = 0x3B4450; }); }); }); };
    // L23 / L24 round 1 (Level WIP, ws-level): the ~62 m heroes reuse the floodlight-tower builder (wsdFlood), so they still carry its
    // lamp bank on the crown (a dark frame + lit lamp panels): a stadium floodlight on a glass office / a library stack tower. The lamp
    // bank (frame + lamps) goes; the stepped crown stays. Nothing below the crown is touched.
    var dropFloodLamps = function(by){ Object.keys(by).forEach(function(id){ var L = by[id]; if(/_base$/.test(id)) return; var top = H.top(L);
      H.drop(L, function(q, m){ var y = m.spawn.y + q.o.y; return y > top - 4 && q.g === "box" && ((q.c === 0x2b2f36 && q.s.x > 4 && q.s.y > 1.5) || (q.c === 0xffd27a && q.s.y < 1.0 && q.s.x > 1.0)); }); }); };
    // L24 Library r1 (Level WIP): the reading hall R is a 7 m brick cottage ("a suburban house", Lead). PICK-24: a reading hall with a
    // portico and a copper dome. Look only: R in stone tones (no red brick / red roof), a 6-column cream portico with entablature and
    // pediment on the street face, and a copper dome on a stone drum on the roof. Physics unchanged; nothing on the tower T.
    RECIPES["Library"] = function(by){ dropFloodLamps(by); var R = by.R; if(!R) return;
      var b = H.box(R), cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, W = b.x1 - b.x0, top = b.y1, ST = 0xE3DCCB, STD = 0xCFC6B3, CR = 0xEFE6D2;
      var mp = {}; mp[0xb5543a] = ST; mp[0x8c3e2b] = STD; mp[0xc9714e] = STD; mp[0xb0503a] = 0x6E9C9A; mp[0x8e3e2d] = 0x4F7F7C;
      R.forEach(function(m){ if(m.tint != null && mp[m.tint] != null) m.tint = (m.key === "g7roofL" ? 0x6E9C9A : mp[m.tint]); (m.kd || []).forEach(function(q){ if(mp[q.c] != null) q.c = mp[q.c]; }); });
      var g = R.filter(function(m){ return m.spawn.y < 2.5; }).sort(function(p, q){ return (q.spawn.z + q.half[2]) - (p.spawn.z + p.half[2]); })[0] || R[0];
      var z = b.z1 + 1.4, ch = top - 1.4;
      H.add(g, "box", STD, cx, 0.2, z, W + 1.2, 0.4, 3.2); H.add(g, "box", ST, cx, 0.5, z - 0.3, W + 0.6, 0.3, 2.4);
      for(var k = 0; k < 6; k++){ var x = b.x0 + 0.9 + k*(W - 1.8)/5; H.add(g, "cyl", CR, x, 0.65 + ch/2, z, 0.7, ch, 0.7); }
      var t = R.reduce(function(a, m){ return !a || m.spawn.y > a.spawn.y ? m : a; }, null);
      H.add(t, "box", CR, cx, top + 0.15, z, W + 0.6, 0.7, 1.4); H.add(t, "prism", CR, cx, top + 0.5 + 1.2, z, 1.3, 2.4, W + 0.6, 0, Math.PI/2, 0);
      H.add(t, "cyl", ST, cx, top + 1.3, cz, 5.2, 2.0, 5.2); [[5.6, 0.9, 0], [4.8, 0.9, 0.8], [3.6, 0.8, 1.6], [2.0, 0.7, 2.3]].forEach(function(r){ H.add(t, "cyl", 0x6E9C9A, cx, top + 2.3 + r[2] + r[1]/2, cz, r[0], r[1], r[0]); });
      H.add(t, "cyl", CR, cx, top + 5.4, cz, 0.9, 1.1, 0.9); };
    // L30 Lift Bridge: the two towers' piers were the same beige as the panel walls; piers (and their cladding) one value darker.
    RECIPES["Lift Bridge"] = function(by){ ["A", "B"].forEach(function(id){ var L = by[id]; if(!L) return;
      L.forEach(function(b){ if(b.key !== "concrete") return; b.tint = 0x8E7F6A;
        (b.kd || []).forEach(function(q){ if(q.g === "box" || q.g === "ibox") q.c = q.c === 0x4a5560 ? q.c : 0x8E7F6A; }); }); }); };
    // L49 Long Legs: pale legs over a green lawn. The ground-storey legs (and their cladding) gunmetal; the lawn under the block paved.
    RECIPES["Long Legs"] = function(by){ var A = by.A; if(A){ var y0 = Math.min.apply(null, A.filter(function(b){ return b.key === "mdC"; }).map(function(b){ return b.spawn.y; }));
        A.forEach(function(b){ if(b.key !== "concrete" || b.spawn.y > y0) return; b.tint = 0x5E6B7D; (b.kd || []).forEach(function(q){ if(q.g === "box" || q.g === "ibox" || q.g === "icyl") q.c = 0x5E6B7D; }); }); }
      if(by.A_base) H.paint(by.A_base, { 0x7fb069:0xCFC8B8 }, "box"); };
    // L7 Grain Elevators: twelve caps in five loud colours pulled the eye to the roofline; the lesson is at the legs. The cap houses
    // (top decor in the silo's own colour) go to two muted weathered tones, alternating by silo.
    RECIPES["Grain Elevators"] = function(by){ Object.keys(by).sort().forEach(function(id, k){ var L = by[id]; if(!L || /_base$/.test(id)) return;
      var wall = L.filter(function(b){ return b.key === "wwall"; })[0]; if(!wall) return; var c = wall.tint, top = -1e9;
      L.forEach(function(b){ (b.kd || []).forEach(function(q){ top = Math.max(top, b.spawn.y + q.o.y); }); });
      var to = k % 2 ? 0x6E6A66 : 0x8A6A52;
      L.forEach(function(b){ (b.kd || []).forEach(function(q){ if(q.c === c && q.g === "box" && b.spawn.y + q.o.y > top - 4.5) q.c = to; }); });
      L.forEach(function(b){ if(b.key === "g7roofL" && b.tint === c) b.tint = to; }); });
      // ?lvl7=1 (Lead 10/12, lane A: the right row is seen end-on and the two camera angles look mirrored): the silo colours were
      // mirror-symmetric (E/H red, D/G grey, C/F green). Each wing gets one family so the two views differ: left wing warm (red /
      // ochre), right wing cool (grey / sage), centre A stays red. Walls only (the silo's own colour), legs untouched.
      // ?lvl7=2 (r2, Lead 10/12: r1 read as a slight tint): one strong colour per wing on every face, cap and roof, and the ground
      // under each line in the wing's tone. Left: barn red on terracotta paving. Right: pale weathered grey on grey concrete.
      // Lead 10/12: r2 passed (lane A 3/3 first try, phê 3.0 -> 3.7) -> DEFAULT. ?lvl7=0 = before, ?lvl7=1 = r1 (kept reachable).
      // The centre A (red walls, the corner of the V) kept a brown cap and read ambiguous: its cap goes the red wing's dark red.
      var L7Q = QA.get("lvl7"); if(L7Q !== "0" && L7Q !== "1"){ var WING = { A:-1, B:-1, C:-1, D:-1, E:-1, F:1, G:1, H:1, I:1 };
        Object.keys(WING).forEach(function(id){ var L = by[id]; if(!L) return; var left = WING[id] < 0, wallC = id === "A" ? null : (left ? 0xB0352A : 0xC9C6BE), capC = left ? 0x7A2A22 : 0x8E9196;
          var wall = L.filter(function(b){ return b.key === "wwall"; })[0]; var c = wall ? wall.tint : null, top = -1e9;
          L.forEach(function(b){ (b.kd || []).forEach(function(q){ top = Math.max(top, b.spawn.y + q.o.y); }); });
          L.forEach(function(b){ if(b.key === "wwall" && wallC != null) b.tint = wallC; if(b.key === "g7roofL") b.tint = capC;
            (b.kd || []).forEach(function(q){ if(q.c === c && wallC != null) q.c = wallC; else if((q.c === 0x6E6A66 || q.c === 0x8A6A52) && b.spawn.y + q.o.y > top - 4.5) q.c = capC; }); });
          var G = by[id + "_base"]; if(G) G.forEach(function(g){ (g.kd || []).forEach(function(q){ if(q.g === "box" && q.s.y < 0.3) q.c = left ? 0xC08A62 : 0x9EA2A6; }); }); }); }
      if(QA.get("lvl7") === "1"){ var W = { B:0xd19428, C:0xc0392b, D:0xd19428, E:0xc0392b, F:0x889b78, G:0x919191, H:0x889b78, I:0x919191 };
        Object.keys(W).forEach(function(id){ var L = by[id]; if(!L) return; var wall = L.filter(function(b){ return b.key === "wwall"; })[0]; if(!wall) return; var c = wall.tint, to = W[id]; if(c === to) return;
          L.forEach(function(b){ if(b.key === "wwall" && b.tint === c) b.tint = to; (b.kd || []).forEach(function(q){ if(q.c === c) q.c = to; }); }); }); } };
    // L50 Big Bow: the lesson is the whole OUTER row of piers; a yellow / ink hazard band (STYLE-GUIDE §5 target tape colours) wraps
    // the foot of every outer-row pier on both pylons.
    RECIPES["Big Bow"] = function(by){ [["A", -1], ["Q", 1]].forEach(function(t){ var L = by[t[0]]; if(!L) return; var b = H.box(L), edge = t[1] < 0 ? b.x0 : b.x1;
      var piers = L.filter(function(m){ return m.key === "concrete" && Math.abs((m.spawn.x + t[1]*m.half[0]) - edge) < 0.6; }), y0 = Math.min.apply(null, piers.map(function(m){ return m.spawn.y - m.half[1]; }));
      piers.forEach(function(m){ if(m.spawn.y - m.half[1] > y0 + 0.2) return;
        for(var k = 0; k < 4; k++) H.add(m, "box", k % 2 ? 0x2B2140 : 0xFFB400, m.spawn.x, y0 + 0.35 + k*0.3, m.spawn.z, 2*m.half[0] + 0.1, 0.3, 2*m.half[2] + 0.1); }); }); };
    RECIPES["Glass Point"] = function(by){ dropFloodLamps(by);
      // r1 WIP (Level): the glass storeys' 0.35 m slabs fell as "plastic tables". Each slab of the glass tower T gets a 0.6 m concrete
      // edge beam round it (same footprint, on the slab): the floor pieces read as concrete floors. Only where the tower is the r1 one.
      if(by.T && by.T.some(function(m){ return m.key === "mglass"; })) by.T.filter(function(m){ return m.key === "mdC"; }).forEach(function(m){
        H.add(m, "box", 0xCFCAC0, m.spawn.x, m.spawn.y - 0.3, m.spawn.z, 2*m.half[0] + 0.12, 0.6, 2*m.half[2] + 0.12); }); wing(by.B); wing(by.C);
      if(by.S) H.paint(by.S, { 0xe0863f:0x2E5541 });
      var A = by.A; if(!A) return; var b = H.box(A), sl = A.filter(function(m){ return m.key === "mdC"; }).sort(function(p, q){ return p.spawn.y - q.spawn.y; });
      var W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
      sl.forEach(function(m, i){ var y = m.spawn.y; if(i === sl.length - 1){ H.add(m, "box", CP.stone, cx, y + 0.1, cz, W + 0.4, 0.7, D + 0.4); H.add(m, "box", CP.stoneD, cx, y - 0.32, cz, W + 0.3, 0.14, D + 0.3); return; }
        H.add(m, "box", 0x5E6B7D, cx, y, b.z1 + 0.03, W + 0.04, 0.3, 0.08); H.add(m, "box", 0x5E6B7D, b.x1 + 0.03, y, cz, 0.08, 0.3, D + 0.04); H.add(m, "box", 0x5E6B7D, b.x0 - 0.03, y, cz, 0.08, 0.3, D + 0.04); });
      if(sl[0]){ var m = sl[0]; H.add(m, "box", 0x3B4450, cx, m.spawn.y - 0.9, b.z1 + 0.9, W*0.7, 0.18, 1.8); H.add(m, "box", CP.stone, cx, m.spawn.y - 0.78, b.z1 + 1.78, W*0.7, 0.1, 0.06); }
    };
    // L47 Telephone Exchange: a 1930s exchange (concrete panels) on a two-storey podium. Before: grey panel boxes with small square
    // windows (no read of an era). Surface only, Art Deco vertical order:
    //  - every window becomes a full-height bay: a dark spandrel panel behind it from slab to slab, stone piers either side
    //  - a stepped stone cornice at the roof and at the podium top; a dark granite plinth on the podium
    RECIPES["Telephone Exchange"] = function(by){ var A = by.A; if(!A) return; var bx = H.box(A);
      A.forEach(function(w){ if(w.key !== "cpan") return; var h = 2*w.half[1], y = w.spawn.y;
        (w.kd || []).slice().forEach(function(q){ if(q.g !== "box" || q.c !== 0x9fc3d6) return; var X = w.spawn.x + q.o.x, Z = w.spawn.z + q.o.z, sx = q.s.x, sz = q.s.z, alongX = sx > sz;
          var ww = alongX ? sx : sz, dx = alongX ? 1 : 0, dz = alongX ? 0 : 1, nx = alongX ? 0 : Math.sign(X - (bx.x0 + bx.x1)/2), nz = alongX ? Math.sign(Z - (bx.z0 + bx.z1)/2) : 0;
          H.add(w, "box", 0x4A5560, X - nx*0.01, y, Z - nz*0.01, alongX ? ww : 0.06, h - 0.3, alongX ? 0.06 : ww);
          [-1, 1].forEach(function(e){ var o = ww/2 + 0.18; H.add(w, "box", 0xE3DCCB, X + dx*e*o + nx*0.06, y, Z + dz*e*o + nz*0.06, alongX ? 0.3 : 0.2, h, alongX ? 0.2 : 0.3); }); }); });
      var sl = A.filter(function(m){ return m.key === "mdC"; }), top = sl.reduce(function(a, m){ return !a || m.spawn.y > a.spawn.y ? m : a; }, null);
      if(top){ var t = H.box(sl.filter(function(m){ return Math.abs(m.spawn.y - top.spawn.y) < 0.1; })), y = top.spawn.y + top.half[1], W = t.x1 - t.x0, D = t.z1 - t.z0, cx = (t.x0 + t.x1)/2, cz = (t.z0 + t.z1)/2;
        H.add(top, "box", 0xE3DCCB, cx, y + 0.25, cz, W + 0.5, 0.5, D + 0.5); H.add(top, "box", 0xCFC6B3, cx, y + 0.65, cz, W + 0.2, 0.3, D + 0.2); H.add(top, "box", 0xB9B2A6, cx, y - 0.1, cz, W + 0.3, 0.14, D + 0.3); }
      // podium: the widest slab level below the tower
      var wide = sl.filter(function(m){ return m.spawn.x - m.half[0] < bx.x0 + 0.3; }).sort(function(p, q){ return q.spawn.y - p.spawn.y; })[0];
      if(wide){ var pw = H.box(sl.filter(function(m){ return Math.abs(m.spawn.y - wide.spawn.y) < 0.1; })), py = wide.spawn.y + wide.half[1];
        H.add(wide, "box", 0xE3DCCB, (pw.x0 + pw.x1)/2, py + 0.15, (pw.z0 + pw.z1)/2, pw.x1 - pw.x0 + 0.4, 0.3, pw.z1 - pw.z0 + 0.4); }
      var g = A.filter(function(m){ return m.key === "cpan" && m.spawn.y < 2; });
      g.forEach(function(w){ var fx = w.half[0] > w.half[2]; H.add(w, "box", 0x4A4A4E, w.spawn.x, 0.35, w.spawn.z, 2*w.half[0] + (fx ? 0 : 0.16), 0.7, 2*w.half[2] + (fx ? 0.16 : 0)); });
      keepKerb();
    };
    // L29 Car Park (lane C rebuild 5b93f73 = Level Art pick A: 9 blocks in two staggered rows). Lane C built all nine as the same
    // windowed block, so the "car park" read as offices. Look only, each block its own type (PICK-29):
    //  - F, I (front, outer) open-deck car parks: windows / shop fronts off; per deck a concrete parapet band and a dark open void
    //    behind it, three slim columns per bay; nothing else
    //  - A, E (back, outer) offices: continuous dark ribbon glazing per storey (horizontal strips)
    //  - B, D (back) flats: a balcony slab + railing per storey on the street face
    //  - C (back, middle) brick store: a slate pitched roof, gable to the camera
    //  every band / void / balcony is one piece per storey, hosted on that storey's slab, so it falls with it
    RECIPES["Car Park"] = function(by){
      var decks = function(L, key){ return L.filter(function(m){ return m.key === key; }).sort(function(p, q){ return p.spawn.y - q.spawn.y; }); };
      ["F", "I"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2, top = b.y1;
        H.drop(L, function(q){ return (q.g === "box" || q.g === "ibox") && (q.c === 0xf6f2ea || q.c === 0x6e97ad || q.c === 0xffd98a || q.c === 0x8a5a33 || q.c === 0xc9c3b5 || q.c === 0x3f6f55 || q.c === 0xb8432f || q.c === 0xe8b23a || q.c === 0x2f6fb0 || q.c === 0x6a4c93); });
        var sl = decks(L, "mdC"), lv = [0].concat(sl.map(function(d){ return d.spawn.y + d.half[1]; }));
        lv.forEach(function(y, i){ var host = i ? sl[i - 1] : L.filter(function(m){ return m.spawn.y < 2.5; })[0]; if(!host) return; var y2 = i + 1 < lv.length ? lv[i + 1] - sl[i].half[1]*2 : top - 0.4;
          if(i){ H.add(host, "box", 0xCFCAC0, cx, y + 0.5, b.z1 + 0.1, W + 0.2, 1.0, 0.2); H.add(host, "box", 0xCFCAC0, b.x0 - 0.1, y + 0.5, cz, 0.2, 1.0, D + 0.2); H.add(host, "box", 0xCFCAC0, b.x1 + 0.1, y + 0.5, cz, 0.2, 1.0, D + 0.2);
            H.add(host, "box", 0x9E988C, cx, y + 0.06, b.z1 + 0.12, W + 0.22, 0.12, 0.2); }
          var v0 = i ? y + 1.0 : 0.1, vh = y2 - v0; if(vh < 0.4) return;
          H.add(host, "box", 0x3A3F44, cx, v0 + vh/2, b.z1 + 0.04, W - 0.2, vh, 0.08); H.add(host, "box", 0x3A3F44, b.x0 - 0.04, v0 + vh/2, cz, 0.08, vh, D - 0.2); H.add(host, "box", 0x3A3F44, b.x1 + 0.04, v0 + vh/2, cz, 0.08, vh, D - 0.2);
          [-W/3, 0, W/3].forEach(function(dx){ H.add(host, "box", 0xBDB7AB, cx + dx, v0 + vh/2, b.z1 + 0.08, 0.35, vh, 0.12); }); }); });
      ["A", "E", "G", "H"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
        H.drop(L, function(q, m){ return m.spawn.y + q.o.y > 3.8 && (q.g === "box" || q.g === "ibox") && (q.c === 0xf6f2ea || q.c === 0x6e97ad || q.c === 0xffd98a || q.c === 0x8a5a33); });
        var sl = decks(L, "mdC"), lv = [0].concat(sl.map(function(d){ return d.spawn.y + d.half[1]; }));
        lv.forEach(function(y, i){ if(i === 0) return; var host = sl[i - 1]; var ym = y + 1.7;
          if(ym + 0.8 > b.y1 - 0.5) return;
          H.add(host, "box", 0x3A4652, cx, ym, b.z1 + 0.08, W - 0.6, 1.5, 0.08); H.add(host, "box", 0x3A4652, b.x0 - 0.08, ym, cz, 0.08, 1.5, D - 0.6); H.add(host, "box", 0x3A4652, b.x1 + 0.08, ym, cz, 0.08, 1.5, D - 0.6);
          H.add(host, "box", 0xE3DCCB, cx, ym + 0.8, b.z1 + 0.1, W - 0.4, 0.1, 0.12); }); });
      ["B", "D"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), W = b.x1 - b.x0, cx = (b.x0 + b.x1)/2;
        decks(L, "mdC").forEach(function(d, i, all){ var y = d.spawn.y + d.half[1]; if(i === all.length - 1) return;
          H.add(d, "box", 0xE3DCCB, cx, y + 0.18, b.z1 + 0.85, W - 0.8, 0.36, 1.7); H.add(d, "box", 0xF3EEE4, cx, y + 0.75, b.z1 + 1.68, W - 0.8, 0.85, 0.1);
          H.add(d, "box", 0x4A4F5C, cx, y + 0.75, b.z1 + 1.62, W - 1.0, 0.6, 0.04); }); });
      var C = by.C; if(C){ var b = H.box(C), W = b.x1 - b.x0, D = b.z1 - b.z0, top = C.filter(function(m){ return m.key === "g7roofL"; })[0];
        // r2: a concrete store, not a brick tenement: grey walls, the window grid off, two small high openings a storey
        C.forEach(function(m){ if(m.key === "bk" || m.key === "bkw") m.tint = 0xA9A398; (m.kd || []).forEach(function(q){ if(q.g === "box" || q.g === "ibox"){ if(q.c === 0xb5543a || q.c === 0x8c3e2b || q.c === 0xc9714e) q.c = 0xA9A398; } }); });
        H.drop(C, function(q, m){ return m.spawn.y + q.o.y > 3.8 && (q.g === "box" || q.g === "ibox") && (q.c === 0xf6f2ea || q.c === 0x6e97ad || q.c === 0xffd98a || q.c === 0x8a5a33 || q.c === 0xf1e6cc); });
        decks(C, "mdB").forEach(function(d, i, all){ if(i === all.length - 1) return; var y = d.spawn.y + d.half[1] + 2.3;
          [-W/4, W/4].forEach(function(dx){ H.add(d, "box", 0x3A3F44, (b.x0 + b.x1)/2 + dx, y, b.z1 + 0.06, 1.2, 0.6, 0.08); }); });
        if(top){ H.add(top, "prism", 0x4F5A68, (b.x0 + b.x1)/2, b.y1 + 1.6, (b.z0 + b.z1)/2, D + 0.5, 3.2, W + 0.6, 0, Math.PI/2, 0);
          H.add(top, "box", 0xE3DCCB, (b.x0 + b.x1)/2, b.y1 - 0.1, (b.z0 + b.z1)/2, W + 0.5, 0.35, D + 0.5); } }
    };
    LA.RECIPES = RECIPES;
    // ---- ?lvid=1 per-level visual identity for L1-10 (Lead 10/12: lane C's full run L1->L10 read 23/30 "samey"; L1-10 all use
    // district A). Only the existing theme levers (applyTheme): sky gradient, fog, hemisphere / key / fill light colour + intensity
    // (= time of day) and the lot ground colour. No new element, no shape, no physics.
    var IDQ = QA.get("lvid") === "1";
    var TOD = {
      noon:{ sky:["#6EC6FF", "#BDE6FF", "#FFE7B3"], fog:0xDDF0C8, hemi:[0xFFF6E0, 0xB08A60, 0.70], key:[0xFFF8EC, 0.72], fill:[0xBFE0FF, 0.08] },
      morning:{ sky:["#86CFFF", "#D3EEFF", "#FFF4DC"], fog:0xE4F2DA, hemi:[0xF4F8FF, 0xA8906A, 0.74], key:[0xFFF2DC, 0.66], fill:[0xCDE6FF, 0.12] },
      overcast:{ sky:["#9DB0C2", "#C8D2DB", "#E3E6E3"], fog:0xD8DDD8, hemi:[0xEEF2F6, 0x9A9284, 0.86], key:[0xEEF0F3, 0.50], fill:[0xDDE6F0, 0.16] },
      seaside:{ sky:["#45ADFF", "#A8DDFF", "#F2FAFF"], fog:0xE0F1F4, hemi:[0xF6FBFF, 0xA8987A, 0.72], key:[0xFFFFFF, 0.78], fill:[0xC4E6FF, 0.10] },
      golden:{ sky:["#6A9FE0", "#FFC6A4", "#FFD98C"], fog:0xF2E0BE, hemi:[0xFFE6C8, 0xA07656, 0.62], key:[0xFFD49A, 0.84], fill:[0xC8C8FF, 0.10] } };
    var LVID = {
      "Twin Mills":     { t:"noon",     ground:0xE6C79A, lot:0xFFFFFF, lawn:[1.00, 1.00, 1.00] },
      "Pit Head":       { t:"overcast", ground:0x958B7C, lot:0x8C8680, lawn:[0.80, 0.84, 0.74] },
      "Market Hall":    { t:"morning",  ground:0xD9B68C, lot:0xE8D2C0, lawn:[0.94, 1.04, 0.90] },
      "Lighthouse":     { t:"seaside",  ground:0xEFE3C4, lot:0xFFF6E6, lawn:[0.88, 0.96, 0.92] },
      "Red Barn":       { t:"golden",   ground:0xD3B66E, lot:0xD8C08A, lawn:[1.16, 1.02, 0.58] },
      "Seaside Pier":   { t:"overcast", ground:0xC9C0AA, lot:0xC8C4BA, lawn:[0.80, 0.90, 0.88] },
      "Grain Elevators":{ t:"noon",     ground:0xDDB978, lot:0xF2D9A0, lawn:[1.20, 1.00, 0.56] },
      "Coaling Tower":  { t:"overcast", ground:0x877F74, lot:0x7A746E, lawn:[0.66, 0.76, 0.62] },
      "Water Tower":    { t:"morning",  ground:0xBBC98E, lot:0xD9D2BE, lawn:[1.02, 1.06, 0.90] },
      "Fire Lookout":   { t:"golden",   ground:0xB39065, lot:0xB89470, lawn:[0.62, 0.72, 0.56] } };
    // lawn tint: the near lawn's colour comes from the Figma lawn texture (the lawn shader replaces diffuseColor), so the material
    // colour does not reach it. A multiply uniform after that replacement (render only) gives each level its own field tone.
    var uLawn = { value:new THREE.Vector3(1, 1, 1) }, lawnHooked = false;
    var hookLawn = function(){ if(lawnHooked || typeof grass === "undefined" || !grass.material) return; lawnHooked = true; var m = grass.material, prev = m.onBeforeCompile, key = m.customProgramCacheKey;
      m.onBeforeCompile = function(sh, r){ if(prev) prev.call(this, sh, r); sh.uniforms.uLvidLawn = uLawn;
        sh.fragmentShader = sh.fragmentShader.replace("#include <common>", "#include <common>\nuniform vec3 uLvidLawn;").replace("\nfloat gd", "\ndiffuseColor.rgb *= uLvidLawn;\nfloat gd"); };
      m.customProgramCacheKey = function(){ return (key ? key.call(this) : "") + "-lvid"; }; m.needsUpdate = true; };
    // ?lvidbd=1 / 2 (mock for Khai, Cần Khai row 48): take zone B / C's sky, light and city backdrop as the base under the level's
    // identity, instead of zone A
    var IDBD = QA.get("lvidbd");
    if(IDQ && typeof applyTheme === "function"){ var at1 = applyTheme;
      applyTheme = function(d){ var id = LVID[LA.lv];
        if(!id){ if(LA.idOn){ LA.idOn = false; curD = -1; uLawn.value.set(1, 1, 1); } return at1.apply(this, arguments); }
        curD = -1; var r = at1.apply(this, (IDBD === "1" || IDBD === "2") ? [+IDBD] : arguments), T = TOD[id.t], rs = document.documentElement.style;
        try{ hookLawn(); uLawn.value.set(id.lawn[0], id.lawn[1], id.lawn[2]); }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); }
        if(IDBD === "1" || IDBD === "2"){ try{ linSet(grass.material.color, id.ground); if(typeof lot !== "undefined" && lot && lot.material) linSet(lot.material.color, id.lot || 0xFFFFFF); }catch(e){} return r; }
        try{ rs.setProperty("--sky1", T.sky[0]); rs.setProperty("--sky2", T.sky[1]); rs.setProperty("--sky3", T.sky[2]);
          scene.fog.color.setHex(T.fog); linSet(hemi.color, T.hemi[0]); linSet(hemi.groundColor, T.hemi[1]); hemi.intensity = T.hemi[2];
          linSet(sun.color, T.key[0]); sun.intensity = T.key[1]; linSet(fillLt.color, T.fill[0]); fillLt.intensity = T.fill[1];
          linSet(grass.material.color, id.ground);
          if(typeof lot !== "undefined" && lot && lot.material && lot.material.color) linSet(lot.material.color, id.lot || 0xFFFFFF);
          shadowDirty = true; LA.idOn = true; LA.id = id.t;
          if(QA.get("lviddbg") === "1"){ LA.meshes = []; scene.traverse(function(x){ if(!x.isMesh || !x.geometry || !x.material || x.material.length) return; var p = x.geometry.parameters || {};
            if(/Circle|Plane|Ring/.test(x.geometry.type)) LA.meshes.push([x.geometry.type, p.radius || p.width || p.outerRadius, !!x.material.map, x.material.color ? x.material.color.getHexString() : null, x === grass, typeof lot !== "undefined" && x === lot, +x.position.y.toFixed(2), x.name || ""]); }); } }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); }
        return r; }; }
    // ---- legs readable (Lead 10/12; see LEGS below for what is on by default): on 3 / 5 / 7 / 8 players do not see that the
    // legs are the target (L7 leg / wall luminance ratio 1.33, the legs LIGHTER than the walls). Tone only, no new piece, no outline,
    // nothing at the TNT spot itself: the ground-storey timber legs (wpost, bottom at the ground, > 2 m) and their own brackets go
    // creosote dark, so the legs read as the dark load-bearing frame against the sand and the plank walls above.
    // Lead 10/12: ON by default for 3 / 5 / 7 / 8 and 38 (L38 testers: phê 3.3 -> 4.0, legs vs deck now read); ?lvlegs=0 turns it off;
    // L44 stays behind ?lvlegs=1 (testers 0/3 with it)
    // ?lvdrumdbg=1 / 2 (measurement only): red drums black / white (render tint only), for the drum / surround contrast measure
    var DRUMDBG = QA.get("lvdrumdbg");
    var LEGQ = QA.get("lvlegs"), LEGS = LEGQ !== "0", LEGDK = 0x3E2C20, LEGOPT = { "Glass Spine":1 };
    var BROWN = { 0x8a5a33:1, 0x7a4e2a:1, 0x5a3a22:1, 0x6b4428:1 };
    var legsWood = function(by){ var n = 0; Object.keys(by).forEach(function(id){ if(/_base$/.test(id)) return;
      by[id].forEach(function(m){ if(m.key !== "wpost" || m.spawn.y - m.half[1] > 0.6 || 2*m.half[1] < 2) return;
        m.tint = LEGDK; n++; (m.kd || []).forEach(function(q){ if((q.g === "box" || q.g === "ibox") && BROWN[q.c]) q.c = LEGDK; }); }); }); return n; };
    // L44 Glass Spine (testers 0/3, bots never hit it): the core inside the podium is the target; the podium's pale concrete panels and
    // the mid-grey spine strip read alike. Tone only: the spine strip (already drawn on the core, podium storeys only) and the core
    // members go charcoal, the podium panels go a paler stone, so the dark core reads through the podium front. No new piece, no edge.
    var legsSpine = function(by){ var A = by.A; if(!A) return 0; var n = 0, top = 0;
      A.forEach(function(m){ (m.kd || []).forEach(function(q){ if(q.g === "box" && q.c === 0x5A6068){ q.c = 0x2E3238; n++; top = Math.max(top, m.spawn.y + q.o.y + q.s.y/2); } }); });
      if(!n) return 0;
      A.forEach(function(m){ var bot = m.spawn.y - m.half[1];
        if((m.key === "core7" || m.key === "hrc") && bot < top){ m.tint = 0x4A5058; }
        else if(m.key === "cpan" && bot < top){ if(m.tint === 0xd8d2c4) m.tint = 0xEFEBE3; (m.kd || []).forEach(function(q){ if(q.c === 0xd8d2c4) q.c = 0xEFEBE3; }); } });
      return n; };
    // L38 Parachute Tower (Lead 10/12): the tower stands on four short concrete piers (2 m) as pale as the pad under them, under a dark
    // bottom deck: they read as the plinth, not as legs. Tone only: the piers (and their own trim) take the maroon of the tower posts above, so they read as the frame running down to the ground, not as grey plinth blocks under a grey deck.
    var legsPiers = function(by){ var n = 0; Object.keys(by).forEach(function(id){ if(/_base$/.test(id)) return;
      by[id].forEach(function(m){ if(m.key !== "concrete" || m.spawn.y - m.half[1] > 0.6 || 2*m.half[1] < 1.6 || 2*Math.max(m.half[0], m.half[2]) > 1.5) return;
        m.tint = 0x8E3A2E; n++; (m.kd || []).forEach(function(q){ if(q.g === "box" || q.g === "ibox") q.c = 0x7A2F25; }); }); }); return n; };
    // L9 Water Tower / L10 Fire Lookout (Lead 10/12): the same creosote timber legs, each behind its own flag (?lvl9=1 / ?lvl10=1) so
    // lane A / lane B measure them one at a time
    var legsWoodIf = function(flag){ return function(by){ return QA.get(flag) === "1" ? legsWood(by) : 0; }; };
    var LEGFIX = { "Water Tower":legsWoodIf("lvl9"), "Fire Lookout":legsWoodIf("lvl10"), "Parachute Tower":legsPiers, "Market Hall":legsWood, "Red Barn":legsWood, "Grain Elevators":legsWood, "Coaling Tower":legsWood, "Glass Spine":legsSpine };
    LA.legs = { on:LEGS, n:0 };
    // ?lvlegdbg=1 / 2 (measurement only): legs black / white, the walls of the storeys above cyan: two screenshots give the leg mask (the pixels that change), one the wall mask
    var LEGDBG = QA.get("lvlegdbg"), LEGDC = LEGDBG === "2" ? 0xFFFFFF : 0x000000;
    var legDbg = function(by){ Object.keys(by).forEach(function(id){ if(/_base$/.test(id)) return;
      by[id].forEach(function(m){ var bot = m.spawn.y - m.half[1], leg = bot < 0.6 && 2*m.half[1] > 1.8 && 2*Math.max(m.half[0], m.half[2]) < 1.7 && /^(wpost|steel|hrc|core7|concrete|bk|rc|hard7i|mcol)$/.test(m.key);
        if(leg){ m.tint = LEGDC; (m.kd || []).forEach(function(q){ if(!(q.s.y < 0.6 && q.s.x > 0.9 && q.s.z > 0.9)) q.c = LEGDC; }); }
        else if(bot >= 0.6 && bot < 12){ m.tint = 0x00FFFF; (m.kd || []).forEach(function(q){ q.c = 0x00FFFF; }); } }); }); };
    var bs0 = buildScene;
    buildScene = function(P){ var r = bs0.apply(this, arguments); LA.lv = P && P.name;
      if(!OFFA && P && RECIPES[P.name]){ try{ RECIPES[P.name](parts(), H, P); LA.n++; }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); } }
      if(!OFFA && LEGS && P && LEGFIX[P.name] && (!LEGOPT[P.name] || LEGQ === "1")){ try{ LA.legs.n = LEGFIX[P.name](parts(), H, P); }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); } }
      if(DRUMDBG){ blocks.forEach(function(b){ if(b.key === "tank"){ b.tint = DRUMDBG === "2" ? 0xFFFFFF : 0x000000; (b.kd || []).forEach(function(q){ q.c = b.tint; }); } }); }
      if(LEGDBG){ try{ legDbg(parts()); }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); } }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs0) LANDMARK_BUILD.scene = buildScene;
  })();
  // ---- end main/lvart.js
