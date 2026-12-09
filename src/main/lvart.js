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
    // the two-storey log cabin (g7oCabin, the front pair of L2 / L4 / L5): the logs were a hard light/dark stripe and the roof the same
    // brown as the walls, so it read as a crate. Logs: one warm timber in two close tones; roof: dark weathered shingle; a fieldstone
    // chimney on the roof (a ranger's hearth) so the house has a top.
    function cabin(list){ if(!list || !list.length) return;
      H.paint(list, { 0x7a4e2a:0x87573A, 0xa8703f:0x9E6B42, 0x7c5a3c:0x4E4038 });
      var rf = list.filter(function(b){ return b.key === "g7roofL"; })[0]; if(!rf) return;
      var x = rf.spawn.x + rf.half[0]*0.45, z = rf.spawn.z + rf.half[2]*0.25, y = rf.spawn.y + rf.half[1];
      H.add(rf, "box", 0x9A9286, x, y + 1.1, z, 1.0, 2.6, 1.0); H.add(rf, "box", 0x7D766B, x, y + 2.45, z, 1.25, 0.2, 1.25);
      H.add(rf, "box", 0x3B3530, x, y + 2.58, z, 0.6, 0.06, 0.6); }
    // L1 Twin Mills (round 2, Khai 09/12: round 1 was "trẻ con", not architecture): a real tarred smock mill. Weatherboard body in
    // tar-black (two close tones), the storey curbs, cap and sail lattice in white lead paint, natural canvas cloth, a dark green door;
    // the trestle stays raw timber. Contrast comes from paint on the details, not from candy colours.
    RECIPES["Twin Mills"] = function(by){ ["A", "B"].forEach(function(id){ var L = by[id]; if(!L) return;
      H.paint(L, { 0xe7c590:0x3F3833, 0xf0d2a0:0x4A423B, 0x5b4a3e:0xE9E3D6, 0xb8432f:0x2F4A3A, 0xfbf6ea:0xD6C8AE });
      H.paintIf(L, { 0x8a5a33:0xE9E3D6, 0xc58b55:0xE9E3D6 }, function(q, b){ return wy(q, b) > 5.2; });
      H.paintIf(L, { 0x8a5a33:0x5A4032 }, function(q, b){ return wy(q, b) <= 5.2; }); }); };
    // L2 Pit Head: the headframe and bins already tell the story; the cabins get the cabin dress.
    RECIPES["Pit Head"] = function(by){ cabin(by.E); cabin(by.F); };
    // L3 Market Hall (round 2): a half-timbered market street. Oak frame near black-brown; infill in historic limewash tones that
    // differ by pair front to back (lime white, ochre lime, rose lime: low saturation, the timber carries the read); the hall itself
    // in lime white; stall awnings in deep madder instead of toy red.
    RECIPES["Market Hall"] = function(by){ var fill = { A:0xEDE6D6, B:0xEDE6D6, C:0xEDE6D6, D:0xE2CFA6, E:0xE2CFA6, F:0xDCC3AE, G:0xDCC3AE };
      Object.keys(fill).forEach(function(id){ var L = by[id]; if(!L) return; var m = {}; m[0xf1e6cc] = fill[id];
        H.tint(L, m, "wwall"); H.paint(L.map(function(b){ return { tint:null, kd:b.kd }; }), m, "box");
        H.paint(L, { 0x8a5a33:0x4A3323, 0xd8442e:0x9A3A2C }); }); };
    RECIPES["Lighthouse"] = function(by){ cabin(by.E); cabin(by.F); };
    RECIPES["Red Barn"] = function(by){ cabin(by.E); cabin(by.F); };
    LA.RECIPES = RECIPES;
    var bs0 = buildScene;
    buildScene = function(P){ var r = bs0.apply(this, arguments); LA.lv = P && P.name;
      if(!OFFA && P && RECIPES[P.name]){ try{ RECIPES[P.name](parts(), H, P); LA.n++; }catch(e){ LA.err = String(e && e.stack || e).slice(0, 300); } }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs0) LANDMARK_BUILD.scene = buildScene;
  })();
  // ---- end main/lvart.js
