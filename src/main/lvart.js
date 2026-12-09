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
    LA.RECIPES = RECIPES;
    var bs0 = buildScene;
    buildScene = function(P){ var r = bs0.apply(this, arguments); LA.lv = P && P.name;
      if(!OFFA && P && RECIPES[P.name]){ try{ RECIPES[P.name](parts(), H, P); LA.n++; }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); } }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs0) LANDMARK_BUILD.scene = buildScene;
  })();
  // ---- end main/lvart.js
