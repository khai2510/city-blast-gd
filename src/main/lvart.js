  // ---- main/lvart.js (Level Art polish, Khai 08/12: "polish lại về mặt design ... cấu trúc tòa nhà không thay đổi"). Appended LAST
  // inside main(). After buildScene() of an approved level (by name), recolours members (b.tint: render only) and decor (L6_KD .c),
  // drops decor that tells no story, and adds a few decor pieces (l6KdAdd on members that already exist). No body, bond, key, hp, pose
  // or rule is added, moved or changed, so physics is bit-identical (fingerprint check: city-blast/levels-gd/LVART/). ?lvart=0 = off.
  (function(){
    var QA = new URLSearchParams(location.search), OFFA = QA.get("lvart") === "0";
    var LA = window.__blast.lvart = { on:!OFFA, lv:null, n:0, err:null, dump:null };
    if(typeof buildScene !== "function" || typeof l6KdAdd !== "function") { LA.err = "no buildScene / l6KdAdd"; return; }
    function parts(){ var by = {}; blocks.forEach(function(b){ if(b.anchor || b.keep || b.prop || b.bid == null) return; (by[b.bid] = by[b.bid] || []).push(b); }); return by; }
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
    var CP = { band:0xD3CEC4, recess:0x8C9096, stripe:0xC9963A, stone:0xE3DCCB, stoneD:0xB9B2A6, dent:0xCFC6B3 };
    RECIPES["Car Park"] = function(by){
      var A = by.A; if(A){ var dk = A.filter(function(b){ return b.key === "mdC"; }), bx = H.box(A);
        dk.forEach(function(d){ var y = d.spawn.y + d.half[1], x0 = d.spawn.x - d.half[0], x1 = d.spawn.x + d.half[0], z0 = d.spawn.z - d.half[2], z1 = d.spawn.z + d.half[2];
          var band = function(cx, cz, w, dd){ H.add(d, "box", CP.band, cx, y + 0.5, cz, w, 0.9, dd); H.add(d, "box", CP.recess, cx, y + 0.02, cz, w + (dd < w ? 0 : 0.04), 0.14, dd + (dd < w ? 0.04 : 0));
            H.add(d, "box", CP.stripe, cx, y + 0.78, cz, w + (dd < w ? 0.002 : 0.03), 0.1, dd + (dd < w ? 0.03 : 0.002)); };
          if(z1 > bx.z1 - 0.5) band((x0 + x1)/2, z1 + 0.08, x1 - x0, 0.16);
          if(x0 < bx.x0 + 0.5) band(x0 - 0.08, (z0 + z1)/2, 0.16, z1 - z0);
          if(x1 > bx.x1 - 0.5) band(x1 + 0.08, (z0 + z1)/2, 0.16, z1 - z0); });
        // the entrance barrier on the front middle bay, on the column at its left
        var col = A.filter(function(b){ return b.key === "concrete" && b.spawn.y < 2 && b.spawn.z > 3 && Math.abs(b.spawn.x + 1.53) < 0.1; })[0];
        if(col){ var cz = col.spawn.z + 0.2; H.add(col, "box", 0x3B4048, col.spawn.x + 0.45, 0.55, cz, 0.3, 1.1, 0.3);
          for(var k = 0; k < 5; k++) H.add(col, "box", k % 2 ? 0xF4F1E8 : 0xD8442E, col.spawn.x + 0.75 + k*0.5, 1.0, cz, 0.5, 0.12, 0.12); } }
      ["B", "C"].forEach(function(id){ var L = by[id]; if(!L) return; var b = H.box(L), sl = L.filter(function(m){ return m.key === "mdC"; });
        L.forEach(function(m){ if(m.key === "concrete") m.tint = CP.stone; });
        var roof = sl.reduce(function(a, m){ return !a || m.spawn.y > a.spawn.y ? m : a; }, null), W = b.x1 - b.x0, D = b.z1 - b.z0, cx = (b.x0 + b.x1)/2, cz = (b.z0 + b.z1)/2;
        sl.forEach(function(m){ var y = m.spawn.y + m.half[1];
          if(m === roof){ H.add(m, "box", CP.stone, cx, y + 0.3, cz, W + 0.5, 0.42, D + 0.5); H.add(m, "box", CP.dent, cx, y - 0.12, cz, W + 0.3, 0.2, D + 0.3);
            H.add(m, "box", CP.stoneD, cx, y + 0.55, cz, W + 0.6, 0.08, D + 0.6); }
          else H.add(m, "box", CP.stone, cx, y - 0.05, cz, W + 0.18, 0.24, D + 0.18); });
        var gw = L.filter(function(m){ return m.key === "bkw" && m.spawn.y < 2; });
        gw.forEach(function(w){ var fx = w.half[0] > w.half[2]; H.add(w, "box", CP.stoneD, w.spawn.x, 0.3, w.spawn.z, 2*w.half[0] + (fx ? 0 : 0.14), 0.6, 2*w.half[2] + (fx ? 0.14 : 0)); }); });
    };
    LA.RECIPES = RECIPES;
    var bs0 = buildScene;
    buildScene = function(P){ var r = bs0.apply(this, arguments); LA.lv = P && P.name;
      if(!OFFA && P && RECIPES[P.name]){ try{ RECIPES[P.name](parts(), H, P); LA.n++; }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); } }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs0) LANDMARK_BUILD.scene = buildScene;
  })();
  // ---- end main/lvart.js
