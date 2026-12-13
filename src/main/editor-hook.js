  // ---- main/editor-hook.js: the LEVEL EDITOR hook (src/editor/). Dev tool, OFF in the game: nothing below runs unless the page is the
  // editor's embedded copy (window.__CB_EDITOR set by src/editor/build-editor.js, or ?editor=1). Appended LAST inside main() by the
  // editor build only; tools/build-main.js does not carry it, so the game build is unchanged. Ported from levels6 v15-editor (15/11);
  // same API and postMessage protocol, so the editor page keeps working.
  //   window.__blast.editor.defs()            deep copy of the live level defs (LEVELS after every patch, in PLAY ORDER: index = slot)
  //   window.__blast.editor.play(i, def)      put `def` in slot i of this page's LEVELS and start it like a tap on the map (retry keeps it)
  //   window.__blast.editor.load(i, def)      same def through the test harness (manual stepping, settled at once)
  //   window.__blast.editor.measure()         footprint of every part / protected building + its member sizes (metres, lot coords)
  //   window.__blast.editor.sig()             a number string that identifies the built level (member keys + spawn boxes)
  //   postMessage {cb:"editor", cmd:"defs"|"play"|"state"|"measure"|..., id, i, def}  ->  parent gets {cb:"editor-reply", id, ok, data}
  // Optional fields read here and nowhere else (a game build without this hook ignores them):
  //   level  props:[{k:"crate"|"tree"|"car", x, z, r}]   decoration (r = quarter turns, car only)
  //   part   mats:{col, floor, deck, wall, glass}       material of a member group, a name of the ladder below
  //   part   rc:{k, keep}                               RC-family members: hp x k; keep true = damage stays between blasts, false = reset
  //   part   sc                                         uniform scale of the whole part, about its own origin
  //   part   thk:{post, wall, slab, roof, inner}        12/12: member THICKNESS x k per type (outer faces kept, growth goes inward,
  //                                                     overlaps trimmed), inner:1 = one interior wall per storey. Same method as the
  //                                                     ws-level D-blast-THICK test flag (?thick=1, 78f4ce2), per building.
  //   level  thick:1                                    every building: thk {post:2, wall:2, slab:2, roof:2, inner:1} (= ?thick=1)
  //   level  thickhp:N                                  with thick / thk: member hit points x N (geometry alone does not change damage)
  (function(){
    if(!(window.__CB_EDITOR || /[?&]editor=1(&|$)/.test(location.search))) return;
    var clone = function(o){ return JSON.parse(JSON.stringify(o)); };
    var PR = MEMBERS.crate;
    Object.assign(MEMBERS, {
      etrunk: Object.assign({}, PR, { hp:40, density:700, color:0x8A5A34 }),
      eleaf:  Object.assign({}, PR, { hp:20, density:300, color:0x5DBB63 }),
      ecar:   Object.assign({}, PR, { hp:60, density:500, color:0xFF5A3C }),
      ecab:   Object.assign({}, PR, { hp:20, density:300, color:0x34405E })
    });
    var PROPS = {
      crate: function(x, z){ for(var h=0;h<3;h++) addBlock(x + (h===2?0.25:0), 0.44 + h*0.88, z + (h===1?0.15:0), 0.88, 0.88, 0.88, "crate", {floor:h}); },
      tree:  function(x, z){ addBlock(x, 1.2, z, 0.5, 2.4, 0.5, "etrunk", {floor:0}); addBlock(x, 3.5, z, 2.4, 2.2, 2.4, "eleaf", {floor:1}); },
      car:   function(x, z, r){ var a = r % 2 ? [1.8, 4.2] : [4.2, 1.8], c = r % 2 ? [1.6, 2.2] : [2.2, 1.6];
        addBlock(x, 0.55, z, a[0], 0.9, a[1], "ecar", {floor:0}); addBlock(x, 1.35, z, c[0], 0.7, c[1], "ecab", {floor:1}); }
    };
    var scene0 = LANDMARK_BUILD.scene;
    LANDMARK_BUILD.scene = function(P){
      var fp = scene0.apply(this, arguments);
      (P.props || []).forEach(function(p){ if(p && PROPS[p.k]) PROPS[p.k](+p.x || 0, +p.z || 0, (p.r|0) & 3); });
      return fp;
    };
    // ---- v2: member groups, the material ladder per group, per-part overrides
    var GROUP = {}, setG = function(g, keys){ keys.forEach(function(k){ if(MEMBERS[k]) GROUP[k] = g; }); };
    Object.keys(L11_COL).forEach(function(k){ GROUP[k] = "col"; }); Object.keys(L11_SLAB).forEach(function(k){ GROUP[k] = "floor"; }); Object.keys(L11_WALL).forEach(function(k){ GROUP[k] = "wall"; });
    setG("col", ["concrete", "bk", "wpost", "steel", "rc", "core", "pier", "hrc", "mcol", "mpost", "iron", "timber", "pylon", "brick", "stone", "gate"]);
    setG("floor", ["slab", "wfloor", "sdeck", "rcs", "mdeck", "plate"]); setG("deck", ["tdeck", "deck", "truss", "road"]);
    setG("wall", ["cpan", "bkw", "wwall", "wall", "panel", "screen"]); setG("glass", ["glass", "mglass", "aqua"]);
    setG("col", ["g7post", "post", "colm", "g7bk", "core7", "g7oConcT"]); setG("wall", ["g7bkw", "g7oCpanT"]);   // 12/12: the g7 / levels7 kits
    var LADDER = { col:{ wood:"wpost", brick:"bk", conc:"concrete", rc:"rc", rcm:"hrc", steel:"steel" },
      floor:{ wood:"wfloor", conc:"slab", rc:"rcs", rcm:"mdeck", steel:"sdeck" }, deck:{ conc:"tdeck", rc:"rcs", steel:"sdeck" },
      wall:{ wood:"wwall", brick:"bkw", conc:"cpan", rc:"wall", glass:"glass" }, glass:{ glass:"glass", clear:"mglass", conc:"cpan", brick:"bkw", wood:"wwall" } };
    Object.keys(LADDER).forEach(function(g){ Object.keys(LADDER[g]).forEach(function(m){ if(!MEMBERS[LADDER[g][m]]) delete LADDER[g][m]; }); });
    var RCFAM = {}; ["rc", "rcs", "hrc", "mdeck", "core", "pier"].forEach(function(k){ if(MEMBERS[k]) RCFAM[k] = 1; });
    var cur = null, PREVIEW = false, FOCUS = null, lastT = null;
    var has = function(P){ return P && (P.mats || P.rc || P.sc); };
    var wrapB = function(fn){ return function(P){ var o = cur; if(has(P)) cur = P; try{ return fn.apply(this, arguments); } finally { cur = o; } }; };
    Object.keys(V5_PARTS).forEach(function(k){ V5_PARTS[k] = wrapB(V5_PARTS[k]); });
    Object.keys(LANDMARK_BUILD).forEach(function(k){ if(k !== "scene") LANDMARK_BUILD[k] = wrapB(LANDMARK_BUILD[k]); });
    buildFrame = wrapB(buildFrame);
    var add0 = addBlock;
    addBlock = function(x, y, z, sx, sy, sz, key, opt){
      var P = cur; if(!P || (opt && (opt.anchor || opt.keep) && !P.sc)) return add0.apply(this, arguments);
      var k = +P.sc > 0 ? +P.sc : 1, g = GROUP[key], m = P.mats && g && !(opt && (opt.anchor || opt.keep)) ? P.mats[g] : null, nk = m && LADDER[g][m] ? LADDER[g][m] : key;
      var b = add0.call(this, x*k, y*k, z*k, sx*k, sy*k, sz*k, nk, opt);
      if(nk !== key) b.key0 = key;
      if(P.rc && RCFAM[nk]){ var hk = +P.rc.k > 0 ? +P.rc.k : 1; b.hp *= hk; b.hp0 = b.hp; if(P.rc.keep != null) b.edKeep = !!P.rc.keep; }
      return b; };
    var kd0 = l6KdAdd;
    l6KdAdd = function(host, g, c, x, y, z, sx, sy, sz, rx, ry, rz){ var k = cur && +cur.sc > 0 ? +cur.sc : 1; return k === 1 ? kd0.apply(this, arguments) : kd0.call(this, host, g, c, x*k, y*k, z*k, sx*k, sy*k, sz*k, rx, ry, rz); };
    var det0 = detonateAll;   // rc.keep: true = this part's RC damage stays (as v14 does for its own tier), false = restored at every BLAST
    detonateAll = function(){ var hold = [], reset = [];
      blocks.forEach(function(b){ if(b.dead || b.edKeep == null || b.hp0 == null) return; if(b.edKeep){ if(b.hp < b.hp0) hold.push([b, b.hp]); } else reset.push(b); });
      var r = det0.apply(this, arguments); hold.forEach(function(q){ if(!q[0].dead) q[0].hp = q[1]; }); reset.forEach(function(b){ if(!b.dead) b.hp = b.hp0; }); return r; };
    // ---- v2: 3D preview (the same game, HUD hidden, quiet, never ends) + camera on one part
    var st = document.createElement("style"); st.textContent = "body.edprev #inCard,body.edprev #inDim,body.edprev #bbar,body.edprev #zhint,body.edprev #feelLay,body.edprev #bottom,body.edprev #lvBtn,body.edprev #hand,body.edprev #tip,body.edprev #collat,body.edprev #hardBan,body.edprev #lvPill,body.edprev #coinPill,body.edprev #coins,body.edprev #pauseBtn,body.edprev #meter,body.edprev #count,body.edprev #tapRing,body.edprev #pop,body.edprev #toast,body.edprev #result,body.edprev #hardTag,body.edprev #lvPanel{visibility:hidden!important;pointer-events:none!important}"; document.head.appendChild(st);
    var snd0 = snd; snd = function(){ return PREVIEW ? null : snd0.apply(this, arguments); };
    var ws0 = writeSave; writeSave = function(){ if(PREVIEW) return; return ws0.apply(this, arguments); };   // the preview frame never touches the player's save
    // the hidden HUD reserves no room in the preview, and a view of one part is fitted to that part (not to the hero's fillMax share)
    var th0 = topH, bh0 = botH; topH = function(){ return PREVIEW ? 0 : th0.apply(this, arguments); }; botH = function(){ return PREVIEW ? 0 : bh0.apply(this, arguments); };
    var fd0 = fitDist; fitDist = function(){ if(!PREVIEW || FOCUS == null) return fd0.apply(this, arguments); var fm = L.fillMax; L.fillMax = 0; try{ return fd0.apply(this, arguments); } finally { L.fillMax = fm; } };
    var fb0 = frameBox;
    frameBox = function(){ if(!PREVIEW || FOCUS == null) return fb0.apply(this, arguments);
      var bx = { x0:1e9, x1:-1e9, y0:0, y1:1, z0:1e9, z1:-1e9 };
      blocks.forEach(function(b){ if(b.anchor || b.prop || (b.keep ? "k" + b.kid : b.bid) !== FOCUS) return; var p = b.spawn;
        bx.x0 = Math.min(bx.x0, p.x - b.half[0]); bx.x1 = Math.max(bx.x1, p.x + b.half[0]); bx.z0 = Math.min(bx.z0, p.z - b.half[2]); bx.z1 = Math.max(bx.z1, p.z + b.half[2]); bx.y1 = Math.max(bx.y1, p.y + b.half[1]); });
      return bx.x0 > bx.x1 ? fb0.apply(this, arguments) : bx; };
    var partBlocks = function(id){ return blocks.filter(function(b){ return !b.anchor && !b.prop && (b.keep ? "k" + b.kid : b.bid) === id; }); };
    var mInfo = function(b){ return { i:blocks.indexOf(b), key:b.key, group:GROUP[b.key] || null, hp:Math.round(b.hp*10)/10, hp0:Math.round((b.hp0 == null ? b.hp : b.hp0)*10)/10, floor:b.floor, dead:!!b.dead, keep:b.edKeep == null ? null : b.edKeep,
      base:b.baseG ? b.baseG.sp.rule : null, py:b.P ? Math.round(b.P.y*100)/100 : null, color:b.def && b.def.color != null ? b.def.color : null, w:Math.round(2*Math.min(b.half[0], b.half[2])*100)/100, h:Math.round(2*b.half[1]*100)/100, y:Math.round(b.spawn.y*100)/100 }; };
    var blastTest = function(id, n){
      var list = partBlocks(id).filter(function(b){ return !b.dead && !b.keep && GROUP[b.key] === "col"; }); if(!list.length) list = partBlocks(id).filter(function(b){ return !b.dead && !b.keep; });
      if(!list.length) return null;
      var y0 = Math.min.apply(null, list.map(function(b){ return b.spawn.y - b.half[1]; })), cp = camera.position;
      list = list.filter(function(b){ return b.spawn.y - b.half[1] < y0 + 0.6; }).sort(function(a, b){ return a.P.distanceTo(cp) - b.P.distanceTo(cp); });
      var t = list[0], dx = cp.x - t.P.x, dz = cp.z - t.P.z, nx = Math.abs(dx) > Math.abs(dz) ? Math.sign(dx) : 0, nz = nx ? 0 : (Math.sign(dz) || 1), before = mInfo(t);
      for(var k=0;k<Math.max(1, Math.min(4, n|0));k++) window.__blast.test.charge("tnt", blocks.indexOf(t), nx, nz, -0.2 + 0.25*k);
      lastT = { b:t, before:before, n:Math.max(1, Math.min(4, n|0)) }; window.__blast.test.detonate(); return before; };
    var blastResult = function(){ if(!lastT) return null; var a = mInfo(lastT.b), b0 = lastT.before; return { n:lastT.n, before:b0, after:a, share:a.dead ? 1 : Math.max(0, Math.round((1 - a.hp/b0.hp0)*1000)/1000), phase:phase }; };
    // contact factor: what share of CHARGES.tnt.dmg one TNT placed on a member really does to it (distance fall-off), measured on the level on screen
    var contactK = null;
    var probeContact = function(){ var tk = blocks.filter(function(b){ return b.key === "tank"; }), far = function(b){ var d = 1e9; tk.forEach(function(t){ d = Math.min(d, Math.hypot(t.spawn.x - b.spawn.x, t.spawn.z - b.spawn.z)); }); return d; };
      var c = blocks.filter(function(b){ return !b.anchor && !b.prop && !b.keep && !b.dead && GROUP[b.key] === "col" && b.hp*1 > CHARGES.tnt.dmg*(1 - (b.def.armor || 0)) && b.floor === 0 && far(b) > 8; }).sort(function(a, b){ return far(b) - far(a); })[0]; if(!c) return null;
      var h0 = c.hp; window.__blast.test.charge("tnt", blocks.indexOf(c), 1, 0, 0); window.__blast.test.detonate(); window.__blast.test.step(150);
      var k = (h0 - c.hp)/(CHARGES.tnt.dmg*c.def.dmg*(1 - (c.def.armor || 0))); if(k > 0.3 && k <= 1.01) contactK = Math.round(k*1000)/1000; return contactK; };
    var info = function(){ var M = {}; Object.keys(MEMBERS).forEach(function(k){ var m = MEMBERS[k]; if(m.prop || m.bond === "anchor") return; M[k] = { hp:m.hp, armor:m.armor || 0, dmg:m.dmg, density:m.density, bond:m.bond, color:m.color, group:GROUP[k] || null, rc:RCFAM[k] ? 1 : 0 }; });
      return { members:M, ladder:LADDER, mat:L6_MAT, tnt:{ dmg:CHARGES.tnt.dmg, radius:CHARGES.tnt.radius }, contactK:contactK,
        rc:(typeof M14 !== "undefined" && M14.RC) ? { hp:M14.RC.hp, armor:M14.RC.armor, s1:M14.RC.s1, s2:M14.RC.s2 } : null,
        mon14:!!V5_PARTS.mon14, base:typeof BASE !== "undefined" && BASE.PRESET ? { on:BASE.on, presets:clone(BASE.PRESET) } : null }; };
    // intro (main/intro.js): mark every scheduled card and forced tap as seen, in memory (the editor frame's save is its own)
    var introOff = function(){ try{ var I = window.__blast.intro; if(!I || !I.sched) return; save.intro = save.intro || {};
      I.sched().forEach(function(e){ var s = save.intro[e.id] = save.intro[e.id] || {}; s.c = 1; s.f = 1; }); }catch(e){} };
    var put = function(i, def){ i = Math.max(0, Math.min(LEVELS.length - 1, i|0)); if(def){ LEVELS[i] = clone(def); pbDrop(); } return i; };
    // convex hull of 2D points [[x, z], ...] (monotone chain), rounded to cm
    var hull2 = function(P){ if(P.length < 3) return P; P = P.map(function(q){ return [Math.round(q[0]*100)/100, Math.round(q[1]*100)/100]; }).sort(function(a, b){ return a[0] - b[0] || a[1] - b[1]; });
      var cr = function(o, a, b){ return (a[0] - o[0])*(b[1] - o[1]) - (a[1] - o[1])*(b[0] - o[0]); }, lo = [], up = [], i;
      for(i = 0; i < P.length; i++){ while(lo.length >= 2 && cr(lo[lo.length - 2], lo[lo.length - 1], P[i]) <= 0) lo.pop(); lo.push(P[i]); }
      for(i = P.length - 1; i >= 0; i--){ while(up.length >= 2 && cr(up[up.length - 2], up[up.length - 1], P[i]) <= 0) up.pop(); up.push(P[i]); }
      lo.pop(); up.pop(); return lo.concat(up); };
    var _q4 = new THREE.Vector3();
    // the world half-extents of a box of half size h turned by quaternion q (a sloping strut is long in y, not in x / z)
    var _m3 = new THREE.Matrix4(); var ext = function(hx, hy, hz, q){ if(!q) return [hx, hy, hz]; var e = _m3.makeRotationFromQuaternion(q).elements;
      return [Math.abs(e[0])*hx + Math.abs(e[4])*hy + Math.abs(e[8])*hz, Math.abs(e[1])*hx + Math.abs(e[5])*hy + Math.abs(e[9])*hz, Math.abs(e[2])*hx + Math.abs(e[6])*hy + Math.abs(e[10])*hz]; };
    // the 4 ground corners of a member (its rotation applied), world x / z: what frame.padOut() tests against the pad
    var corners = function(b){ var p = b.spawn, h = b.half, q = b.Q, out = [];
      for(var c = 0; c < 4; c++){ _q4.set(c & 1 ? h[0] : -h[0], 0, c & 2 ? h[2] : -h[2]); if(q) _q4.applyQuaternion(q); out.push([p.x + _q4.x, p.z + _q4.z]); } return out; };
    var measure = function(){
      var out = { parts:{}, keeps:{}, lot:{ pad:LOT_PAD, disc:LOT_DISC, k:L.lotK || 1 }, street:streetZ, level:levelIdx + 1 };
      var px = {}, HP = {}; (L.parts || []).forEach(function(p){ px[p.id || "A"] = [p.x || 0, p.z || 0]; });
      blocks.forEach(function(b){
        if(b.prop || b.bonus || (b.anchor && (b.keep || b.bid == null))) return;   // 13/12: a building's own base slab (anchor with its bid) is part of its outline
        var id = b.keep ? b.kid : b.bid, g = b.keep ? out.keeps : out.parts; if(id == null) return;
        var o = b.keep ? [((L.keeps || [])[id] || {}).x || 0, ((L.keeps || [])[id] || {}).z || 0] : (px[id] || [0, 0]);
        var e = g[id] = g[id] || { x0:1e9, x1:-1e9, z0:1e9, z1:-1e9, h:0, r:0, n:0 };
        var box = function(cx, cy, cz, hx, hy, hz){ var dx = cx - o[0], dz = cz - o[1];
          e.x0 = Math.min(e.x0, dx - hx); e.x1 = Math.max(e.x1, dx + hx); e.z0 = Math.min(e.z0, dz - hz); e.z1 = Math.max(e.z1, dz + hz);
          e.h = Math.max(e.h, cy + hy); e.r = Math.max(e.r, Math.hypot(Math.abs(dx) + hx, Math.abs(dz) + hz)); };
        box(b.spawn.x, b.spawn.y, b.spawn.z, b.half[0], b.half[1], b.half[2]);   // spawn box (b.Q is the live physics pose, not the build)
        if(b.anchor){ e.base = 1; return; }
        e.zf = Math.max(e.zf == null ? -1e9 : e.zf, b.spawn.z - o[1] + b.half[2]);   // front-most member z (no decor, no rotation): what v5Extent() puts the street behind
        e.n++; var hk = (b.keep ? "k" : "p") + id; HP[hk] = HP[hk] || { e:e, o:o, P:[] }; corners(b).forEach(function(c){ HP[hk].P.push([c[0] - o[0], c[1] - o[1]]); });
        var k0 = b.key0 || b.key; (e.keys = e.keys || {})[k0] = (e.keys[k0] || 0) + 1;
        var dm = [b.half[0], b.half[1], b.half[2]].map(function(v){ return Math.round(v*200)/100; }).sort(function(p, q){ return q - p; }), dk = (b.edInner ? "+" : "") + b.key;   // member size: length, width, thickness (m)
        e.dims = e.dims || {}; var dd = e.dims[dk] = e.dims[dk] || { n:0, t:typeOf(k0), from:k0 !== b.key ? k0 : undefined, L:dm[0], W:dm[1], T:dm[2], Tmin:dm[2], Tmax:dm[2] };
        dd.n++; dd.Tmin = Math.min(dd.Tmin, dm[2]); dd.Tmax = Math.max(dd.Tmax, dm[2]); if(dm[0] > dd.L){ dd.L = dm[0]; dd.W = dm[1]; dd.T = dm[2]; }
        (b.kd || []).forEach(function(q){ if(!q || !q.o || !q.s || q.m14 || q.hide || q.mark) return; var kh = ext(Math.abs(q.s.x)/2, Math.abs(q.s.y)/2, Math.abs(q.s.z)/2, q.q); box(b.spawn.x + q.o.x, b.spawn.y + q.o.y, b.spawn.z + q.o.z, kh[0], kh[1], kh[2]); });
      });
      Object.keys(HP).forEach(function(k){ HP[k].e.hull = hull2(HP[k].P); });   // member corners (no decor, no base slab): the pad test
      var rd = function(g){ Object.keys(g).forEach(function(k){ var e = g[k]; ["x0","x1","z0","z1","h","r","zf"].forEach(function(f){ if(e[f] != null) e[f] = Math.round(e[f]*100)/100; }); }); };
      rd(out.parts); rd(out.keeps);
      if(typeof M14 !== "undefined" && L.mon && M14.info) out.m14 = JSON.parse(JSON.stringify(M14.info));
      if(window.__blast.base && window.__blast.base.info) out.base = window.__blast.base.info();
      out.thk = clone(L.edThk || thkLast);
      if(typeof M14 !== "undefined" && L.mon && M14.info && out.parts.A){ out.parts.A.r = Math.round(M14.info.r*100)/100; out.parts.A.round = 1; }
      return out;
    };
    var sig = function(){ var h = 2166136261, n = 0;
      blocks.forEach(function(b){ var s = b.key + "|" + [b.spawn.x, b.spawn.y, b.spawn.z, b.half[0], b.half[1], b.half[2]].map(function(v){ return Math.round(v*1000); }).join(",") + "|" + (b.anchor ? 1 : 0) + (b.keep ? 1 : 0) + (b.bid || "");
        for(var i=0;i<s.length;i++){ h ^= s.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } n++; });
      return n + ":" + h + ":" + links.length; };
    // ---- 12/12 member THICKNESS per building (thk) and the level-wide thick test (D-blast-THICK, same method as ?thick=1 on ws-level):
    // runs just before linkAll(), so the bonds are made on the new sizes; nothing changes when no part carries thk and L.thick is off.
    var ROOFK = /roof|tile|eave/i, typeOf = function(k){ if(ROOFK.test(k)) return "roof"; var g = GROUP[k]; return g === "col" ? "post" : g === "wall" || g === "glass" ? "wall" : g === "floor" || g === "deck" ? "slab" : "other"; };
    var THK2 = { post:2, wall:2, slab:2, roof:2, inner:1 }, PRI = { slab:3, roof:3, post:2, wall:1 }, thkLast = { resized:0, walls:0, trims:0, err:null };
    var thkOf = function(L, id){ var p = (L.parts || []).filter(function(q){ return (q.id || "A") === id; })[0], t = p && p.thk;
      if(L.thick && !window.__thick) t = Object.assign({}, THK2, t || {});
      if(!t) return null; var o = {}, any = false; ["post", "wall", "slab", "roof"].forEach(function(k){ var v = +t[k]; o[k] = v > 0 ? Math.max(0.25, Math.min(4, v)) : 1; if(o[k] !== 1) any = true; });
      o.inner = !!t.inner; return any || o.inner ? o : null; };
    var thkApply = function(){
      var st = thkLast = L.edThk = { resized:0, walls:0, trims:0, err:null }, G = {}, HPM = +L.thickhp > 0 ? +L.thickhp : 1;
      var box = function(b){ return { b:b, c:[b.spawn.x, b.spawn.y, b.spawn.z], h:b.half.slice(), t:typeOf(b.key0 || b.key), ch:false }; };
      blocks.forEach(function(b){ if(b.anchor || b.keep || b.prop || b.bid == null || b.dead) return; (G[b.bid] = G[b.bid] || []).push(box(b)); });
      Object.keys(G).forEach(function(bid){ var K = thkOf(L, bid); if(!K) return; var A = G[bid], x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9;
        A.forEach(function(q){ x0 = Math.min(x0, q.c[0] - q.h[0]); x1 = Math.max(x1, q.c[0] + q.h[0]); z0 = Math.min(z0, q.c[2] - q.h[2]); z1 = Math.max(z1, q.c[2] + q.h[2]); });
        var mx = (x0 + x1)/2, mz = (z0 + z1)/2, inw = function(q, k, d){ var m = k === 0 ? mx : mz; q.c[k] += (q.c[k] < m ? 1 : -1)*d; };
        // 1) thickness x k, outer face kept: posts x and z, walls their thin axis, slabs / roofs downward (top face kept)
        A.forEach(function(q){ var k = K[q.t]; if(!k || k === 1) return;
          if(q.t === "post"){ [0, 2].forEach(function(a){ inw(q, a, (k - 1)*q.h[a]); q.h[a] *= k; }); q.ch = true; }
          else if(q.t === "wall"){ var a = q.h[0] < q.h[2] ? 0 : 2; inw(q, a, (k - 1)*q.h[a]); q.h[a] *= k; q.ch = true; }
          else if(q.t === "slab" || q.t === "roof"){ q.c[1] -= (k - 1)*q.h[1]; q.h[1] *= k; q.ch = true; } });
        // 2) interior wall per storey: along the longer axis through the middle, between that storey's posts, cut around posts on the line
        if(K.inner){ var F = {}; A.forEach(function(q){ if(q.t === "post") (F[q.b.floor || 0] = F[q.b.floor || 0] || []).push(q); });
          Object.keys(F).forEach(function(f){ var P = F[f]; if(P.length < 4) return;
            var a0 = 1e9, a1 = -1e9, c0 = 1e9, c1 = -1e9, y0 = 1e9, y1 = -1e9, ax = (x1 - x0) >= (z1 - z0) ? 0 : 2, cx = 2 - ax;
            P.forEach(function(q){ a0 = Math.min(a0, q.c[ax] - q.h[ax]); a1 = Math.max(a1, q.c[ax] + q.h[ax]); c0 = Math.min(c0, q.c[cx] - q.h[cx]); c1 = Math.max(c1, q.c[cx] + q.h[cx]); y0 = Math.min(y0, q.c[1] - q.h[1]); y1 = Math.max(y1, q.c[1] + q.h[1]); });
            var c = (c0 + c1)/2, T = 0.26*(K.wall || 1), segs = [], s = a0 + 0.02, e = a1 - 0.02;
            P.filter(function(q){ return Math.abs(q.c[cx] - c) < q.h[cx] + T/2 + 0.02; }).map(function(q){ return [q.c[ax] - q.h[ax] - 0.02, q.c[ax] + q.h[ax] + 0.02]; })
              .sort(function(p, r){ return p[0] - r[0]; }).forEach(function(r){ if(r[1] <= s || r[0] >= e) return; if(r[0] > s) segs.push([s, r[0]]); s = Math.max(s, r[1]); });
            if(s < e) segs.push([s, e]);
            var wk = (A.filter(function(q){ return q.t === "wall"; })[0] || {}).b; wk = wk ? (wk.key0 || wk.key) : "wwall";
            segs.forEach(function(g){ if(g[1] - g[0] < 0.6) return; var q = { b:null, key:wk, c:[0, (y0 + y1)/2, 0], h:[0, (y1 - y0)/2 - 0.02, 0], t:"wall", ch:true, add:+f };
              q.c[ax] = (g[0] + g[1])/2; q.h[ax] = (g[1] - g[0])/2; q.c[cx] = c; q.h[cx] = T/2; A.push(q); }); }); }
        // 3) trim overlaps: the lower-priority member gives way along the axis of least overlap
        for(var pass = 0; pass < 3; pass++) for(var i = 0; i < A.length; i++) for(var j = i + 1; j < A.length; j++){ var p = A[i], r = A[j]; if(!p.ch && !r.ch) continue;
          var pen = [0, 1, 2].map(function(k){ return Math.min(p.c[k] + p.h[k], r.c[k] + r.h[k]) - Math.max(p.c[k] - p.h[k], r.c[k] - r.h[k]); });
          if(Math.min(pen[0], pen[1], pen[2]) <= 0.005) continue;
          var lo = (PRI[p.t] || 4) < (PRI[r.t] || 4) ? p : (PRI[r.t] || 4) < (PRI[p.t] || 4) ? r : (p.ch ? p : r), hi = lo === p ? r : p, k = pen.indexOf(Math.min(pen[0], pen[1], pen[2])), d = pen[k] + 0.01;
          if(lo.h[k] - d/2 < 0.05){ lo.dead = true; continue; }
          lo.h[k] -= d/2; lo.c[k] += (lo.c[k] < hi.c[k] ? -1 : 1)*d/2; lo.ch = true; st.trims++; }
        // 4) apply: new bodies at the new size (same member, same key)
        A.forEach(function(q){ if(!q.ch) return;
          if(!q.b){ if(q.dead) return; var w = add0(q.c[0], q.c[1], q.c[2], 2*q.h[0], 2*q.h[1], 2*q.h[2], q.key, { floor:q.add }); w.bid = bid; w.edInner = 1; if(A[0].b && A[0].b.bg) w.bg = A[0].b.bg; if(HPM !== 1) w.hp *= HPM; st.walls++; return; }
          var b = q.b; if(q.dead) q.h = q.h.map(function(v){ return Math.max(v, 0.05); });
          var m0 = b.mass; world.removeRigidBody(b.rb); if(colMap[b.col.handle]) delete colMap[b.col.handle];
          var bb = makeBody(b.key, q.c[0], q.c[1], q.c[2], 2*q.h[0], 2*q.h[1], 2*q.h[2], false); b.rb = bb.rb; b.col = bb.col; b.half = q.h;
          b.spawn.set(q.c[0], q.c[1], q.c[2]); b.P.copy(b.spawn); b.P0.copy(b.spawn);
          b.mass = b.def.density*bodyVolume(b.key, 2*q.h[0], 2*q.h[1], 2*q.h[2]); structuralMass += b.mass - m0;
          if(isColumn(b) && (b.def.bond === "concrete" || b.def.bond === "masonry")){ bb.col.setActiveEvents(RAPIER.ActiveEvents.CONTACT_FORCE_EVENTS); bb.col.setContactForceEventThreshold(CRUSH_N*0.5); colMap[bb.col.handle] = b; }
          if(HPM !== 1){ b.hp *= HPM; if(b.hp0 != null) b.hp0 *= HPM; } b.edThk = 1; st.resized++; });
      });
    };
    var lk0 = linkAll;
    linkAll = function(){ var any = L && (L.thick || (L.parts || []).some(function(p){ return p && p.thk; }));
      if(any){ try{ thkApply(); }catch(e){ thkLast.err = String(e && e.stack || e).slice(0, 300); } } else thkLast = L.edThk = { resized:0, walls:0, trims:0, err:null };
      return lk0.apply(this, arguments); };
    // ---- 13/13 plan truth: what the game really built, in world metres (x right, z toward the street), for the editor's plan and its check
    var r2w = function(v){ return Math.round(v*100)/100; };
    var truth = function(){
      var out = { level:levelIdx + 1, parts:{}, keeps:{}, anchors:[], loose:[], tanks:[], pad:null, lot:null, street:streetZ, road:null, yaw:{ base:baseYaw, def:typeof defYaw !== "undefined" ? defYaw : null, cur:yaw, cam:r2w(Math.atan2(camera.position.x - focus.x, camera.position.z - focus.z)*1000)/1000, focus:[r2w(focus.x), r2w(focus.z)] } };
      var grow = function(e, cx, cz, hx, hz){ e.x0 = Math.min(e.x0, cx - hx); e.x1 = Math.max(e.x1, cx + hx); e.z0 = Math.min(e.z0, cz - hz); e.z1 = Math.max(e.z1, cz + hz); };
      var nb = function(){ return { x0:1e9, x1:-1e9, z0:1e9, z1:-1e9, n:0 }; };
      blocks.forEach(function(b){ var p = b.spawn, h = b.half;
        if(b.key === "tank"){ out.tanks.push([r2w(p.x), r2w(p.z), r2w(h[0])]); return; }
        if(b.anchor && !(b.bid != null && !b.keep)){ out.anchors.push({ key:b.key, bid:b.bid == null ? null : b.bid, x0:r2w(p.x - h[0]), x1:r2w(p.x + h[0]), z0:r2w(p.z - h[2]), z1:r2w(p.z + h[2]), y1:r2w(p.y + h[1]) }); return; }
        if(b.prop || b.bonus || (b.bid == null && !b.keep)){ out.loose.push({ key:b.key, prop:!!b.prop, bonus:!!b.bonus, x:r2w(p.x), z:r2w(p.z), hx:r2w(h[0]), hz:r2w(h[2]) }); return; }
        var g = b.keep ? out.keeps : out.parts, id = b.keep ? b.kid : b.bid, e = g[id] = g[id] || nb(); e.n++;
        grow(e, p.x, p.z, h[0], h[2]);
        if(b.anchor) return;
        (b.kd || []).forEach(function(q){ if(!q || !q.o || !q.s || q.m14 || q.hide || q.mark) return; var kh = ext(Math.abs(q.s.x)/2, Math.abs(q.s.y)/2, Math.abs(q.s.z)/2, q.q); grow(e, p.x + q.o.x, p.z + q.o.z, kh[0], kh[2]); }); });
      [out.parts, out.keeps].forEach(function(g){ Object.keys(g).forEach(function(k){ var e = g[k]; ["x0","x1","z0","z1"].forEach(function(f){ e[f] = r2w(e[f]); }); }); });
      try{ var F = window.__blast.frame; if(F && F.pad) out.pad = F.pad(); }catch(e){}
      out.lot = { x:r2w(lot.position.x), z:r2w(lot.position.z), k:r2w(lot.scale.x), visible:!!lot.visible };
      try{ out.road = { z:r2w(LA_ROAD.z), w:LA_ROAD.w, visible:!!(laRoad && laRoad.visible) }; }catch(e){}
      try{ out.la = { ground:!!LA.ground, R:LA_LOT.r }; }catch(e){}
      return out; };
    // a straight-down orthographic view of the world (x right, z down), [-R, R] metres round (cx, cz), px pixels square
    var topView = function(R, px, cx, cz){ R = R || 40; px = px || 800; cx = cx || 0; cz = cz || 0;
      var oc = new THREE.OrthographicCamera(-R, R, R, -R, 1, 1000); oc.position.set(cx, 400, cz); oc.up.set(0, 0, -1); oc.lookAt(cx, 0, cz); oc.updateProjectionMatrix(); oc.updateMatrixWorld();
      var fog = scene.fog, sz = new THREE.Vector2(); renderer.getSize(sz); var pr = renderer.getPixelRatio(), vp = new THREE.Vector4(); renderer.getViewport(vp);
      scene.fog = null; renderer.setPixelRatio(1); renderer.setSize(px, px, false); renderer.setViewport(0, 0, px, px); renderer.setScissorTest(false);
      try{ renderer.render(scene, oc); var url = renderer.domElement.toDataURL("image/png"); return url; }
      finally { scene.fog = fog; renderer.setPixelRatio(pr); renderer.setSize(sz.x, sz.y, false); } };
    var api = window.__blast.editor = {
      defs: function(){ return clone(LEVELS); },
      play: function(i, def, o){ o = o || {}; PREVIEW = !!o.preview; FOCUS = PREVIEW && o.focus != null ? o.focus : null;
        i = put(i, def); document.body.classList.toggle("edprev", PREVIEW);
        if(PREVIEW){ save.mute = true; save.music = false; try{ if(window.SFX && SFX.ctx){ SFX.mute(true); SFX.music(false); } }catch(e){} }
        introOff(); manual = false; noFinish = PREVIEW; startLevel(i); return i + 1; },
      screen: function(i){ var b = blocks[i]; if(!b) return null; var s = toScreen(b.P); return { x:s.x, y:s.y, on:s.on }; },
      info: info, members: function(id){ return partBlocks(id).map(mInfo); },
      boxes: function(id){ return blocks.filter(function(b){ return (b.keep ? "k" + b.kid : b.bid) === id; }).map(function(b){ var p = b.spawn, h = b.half;   // debug: every block of a part, with its decor boxes
        return { key:b.key, a:b.anchor ? 1 : 0, x:r2w(p.x), z:r2w(p.z), hx:r2w(h[0]), hz:r2w(h[2]), y:r2w(p.y), hy:r2w(h[1]), kd:(b.kd || []).filter(function(q){ return q && q.o && q.s; }).map(function(q){ return { x:r2w(p.x + q.o.x), z:r2w(p.z + q.o.z), sx:r2w(Math.abs(q.s.x)), sz:r2w(Math.abs(q.s.z)), hide:q.hide ? 1 : 0, mark:q.mark ? 1 : 0, m14:q.m14 ? 1 : 0, vis:q.mesh ? !!q.mesh.visible : null }; }) }; }); }, blastTest: blastTest, blastResult: blastResult, probeContact: probeContact,
      load: function(i, def, seed){ i = put(i, def); return window.__blast.test.load(i, seed); },
      measure: measure, sig: sig, truth: truth, topView: topView, owner: function(i){ var b = blocks[i]; return !b ? null : b.keep ? "k" + b.kid : "p" + b.bid; },
      props: function(){ return Object.keys(PROPS); }
    };
    window.addEventListener("message", function(ev){
      var m = ev.data; if(!m || m.cb !== "editor") return;
      var re = { cb:"editor-reply", id:m.id, ok:true, data:null };
      try{
        if(m.cmd === "defs") re.data = api.defs();
        else if(m.cmd === "play"){ re.data = api.play(m.i, m.def, m.opts); }
        else if(m.cmd === "info") re.data = info();
        else if(m.cmd === "members") re.data = api.members(m.part);
        else if(m.cmd === "blast") re.data = blastTest(m.part, m.n);
        else if(m.cmd === "blastResult") re.data = blastResult();
        else if(m.cmd === "state"){ var s = window.__blast.state(); re.data = { screen:s.screen, phase:s.phase, level:s.level, name:s.name, pct:s.pct, total:s.total, yaw:s.yaw }; }
        else if(m.cmd === "measure") re.data = measure();
        else if(m.cmd === "base") re.data = window.__blast.base ? window.__blast.base.info() : null;
        else re.ok = false;
      }catch(e){ re.ok = false; re.data = String(e && e.message || e); }
      try{ (ev.source || window.parent).postMessage(re, "*"); }catch(e){}
    });
    // inside the editor's frame there is no sfx/ folder next to the page: keep the built-in procedural sounds, fetch nothing
    try{ if(window.parent && window.parent !== window && window.SFX && SFX.loadSamples) SFX.loadSamples = function(){}; }catch(e){}
    try{ if(window.parent && window.parent !== window) window.parent.postMessage({ cb:"editor-reply", id:"ready", ok:true, data:{ levels:LEVELS.length } }, "*"); }catch(e){}
  })();
  // ---- end main/editor-hook.js
