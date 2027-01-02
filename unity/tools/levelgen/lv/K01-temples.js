// K01-temples.js (L1 remade, Khai 02/01/2027; needs the timber toolkit of g7u.js): three timber temples in the look of the first L1 (dark red-brown posts, light
// plank walls, blue-black curved roofs with gold tips).
//   g7uGreatTemple = the big one: it stands on the ground. Thick round-the-edge posts on stone feet with plank walls and doors between them, a second storey of the
//   same size, then two set-back storeys, a curved roof over each step and the great hipped roof.
//   g7uShrine = a small temple on six open posts: one hall storey, a skirt roof and a hipped roof. P.pw = post size (thick posts take two TNT).
(function(){
  var Z = typeof A1 !== "undefined" && A1.h && A1.h.timber; if(!Z){ console.error("K01: g7u.js timber toolkit missing"); return; }
  var H = A1.h, kd = l6KdAdd, mem = H.mem, api = M14.api, K = Z.K, kq = Z.kq, bar = Z.bar;
  function light(key, k, from){ MEMBERS[key] = Object.assign({}, MEMBERS[from], { density:(MEMBERS[from].density || 600)*k }); MATS[key] = MATS[from] || MATS.wood; return key; }
  // a storey as in the first L1, its floor of hollow planks (P.deckD): the two small temples keep about a third of the level's weight
  function hall(y, h, hx, hz, nx, nz, fl, key){ var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:nx, nz:nz, pw:0.7, mw:0.55, fl:fl, MT:api.mat("wood"), deck:key, skin:"wall", mat:"wood", wall:"wwall", split:[2, 1], dk:0.4, tp:K.post, td:K.deck, tw:K.wall });
    st.walls.forEach(function(w, k){ Z.dressWall(w, k, fl === 1 && w.a1face === "z+" && Math.abs(w.spawn.x) < 1.6); }); st.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*8; }); st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; }); return st; }
  function foot(p, w, h){ kd(p, "box", K.stoneD, p.spawn.x, h/2, p.spawn.z, w + 0.5, h, w + 0.5); }
  // a hipped great roof: a wide slab, stacked bodies to the ridge, the curved skin, gold finials
  function crown(y, hx, hz, ov, rise, levels, fl, key){
    var big = mem(key, 0, y + 0.25, 0, 2*(hx + ov), 0.5, 2*(hz + ov), fl, null, null, K.roof), body = Z.hip(y + 0.5, levels, fl, key), hosts = [big].concat(body), R = levels.length - 1, rl = levels[R][0];
    Z.roofC([big], 0, 0, y + 0.5, hx, hz, ov, rise, K.roof, K.tile); var h2 = (body.top - y - 0.5), sl = Math.atan2(h2*0.72, hz + 0.3);
    [1, -1].forEach(function(q){ kq(body[Math.min(1, R)], "box", K.roofD, 0, y + 0.5 + h2*0.5, q*hz*0.56, 2*hx + 0.8, 0.26, hz*1.25, 0, -q*sl, 0); kq(body[Math.min(1, R)], "box", K.roofD, q*hx*0.72, y + 0.5 + h2*0.42, 0, hx*0.8, 0.26, 2*hz + 0.3, 0, 0, q*0.6); });
    kd(body[R], "box", K.roofD, 0, body.top + 0.15, 0, rl + 0.5, 0.3, 0.7); [-1, 1].forEach(function(s){ kd(body[R], "ibush", K.gold, s*rl*0.52, body.top + 0.55, 0, 0.6, 1.0, 0.6); kd(body[R], "box", K.gold, s*rl*0.52, body.top + 1.2, 0, 0.12, 0.9, 0.12); });
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ Z.lantern(big, q[0]*(hx + ov - 0.3), y - 0.5, q[1]*(hz + ov - 0.3), 0.9); });
    hosts.top = body.top; return hosts; }
  V5_PARTS.g7uGreatTemple = function(P){
    var n0 = blocks.length, hx = P.hx || 7.2, hz = P.hz || 4.8, h0 = P.h0 || 7.2, pw = P.pw || 1.1, y = 0, k, rk = light("g7uRoofH", P.roofD || 0.3, "g7uRoof"), dkey = light("mdWH", P.deckD || 0.3, "mdW");
    var base = addBlock(0, -0.25, 0, 2*hx + 2.2, 0.5, 2*hz + 2.2, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.1, 0, 2*hx + 2.0, 0.2, 2*hz + 2.0);
    // ground storey: the posts are the building's legs, the plank walls between them are drawn on the posts (as members they would prop the falling temple)
    var g = H.boxSt({ y0:0, h:h0, hx:hx, hz:hz, nx:4, nz:3, pw:pw, mw:pw, fl:0, MT:api.mat("wood"), deck:dkey, skin:"open", mat:"wood", wall:"wwall", split:[2, 1], dk:0.5, tp:K.post, td:K.deck, tw:K.wall });
    Z.openSkin(g, K.wall).forEach(function(w, n){ var door = (w.a1face === "z+" && Math.abs(w.spawn.x) < 2) || (w.a1face === "x+" && w.spawn.z > 0); Z.dressWall(w, n, door);
      if(door){ Z.onF(w, "box", K.gold, 0, w.half[1]*0.58, 2.6, 0.24, 0.14); } });
    g.piers.forEach(function(p){ var x = p.spawn.x, z = p.spawn.z; kd(p, "box", K.post, x, p.spawn.y, z, pw + 0.24, h0 - 0.5, pw + 0.24); foot(p, pw, 0.9); kd(p, "box", K.gold, x, 1.05, z, pw + 0.34, 0.16, pw + 0.34); kd(p, "box", K.postD, x, h0 - 0.85, z, pw + 0.44, 0.45, pw + 0.44); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K.postD, d.spawn.x, h0 - 0.25, d.spawn.z, 2*d.half[0] + 0.3, 0.5, 2*d.half[2] + 0.5); });
    y = h0; Z.railRect(g.decks, 0, 0, y, hx + 0.1, hz + 0.1, 1.1, K.post);
    // the storeys over it: [height, set-back, post lines]
    var st = P.st || [[6.0, 0.35, 4, 3], [5.6, 1.3, 3, 2], [5.4, 2.2, 3, 2], [5.2, 3.1, 3, 2]], ax = hx, az = hz, lit;
    st.forEach(function(q, n){ var sx = hx - q[1], sz = hz - q[1]*0.72, e = null;
      if(n){ e = Z.eaves(y, ax, az, 1.6, 0.34, n + 1, az - sz - 0.05); Z.roofC(e, 0, 0, y + 0.34, ax, az, 1.6, 1.3, K.roof, K.tile); }
      var s = hall(y, q[0], sx, sz, q[2], q[3], n + 1, dkey); if(e) Z.railRect(e, 0, 0, y + 0.34, sx + 0.45, sz + 0.45, 1.0, K.post);
      kd(s.decks[0], "lit", K.warm, 0, y + q[0] - 0.6, 0, sx*1.3, 0.06, sz*1.3); y += q[0]; ax = sx; az = sz; });
    var hosts = crown(y, ax, az, 2.5, 2.2, [[2*ax + 1.4, 1.7, 2*az + 1.0], [2*ax - 1.0, 1.7, 2*az - 1.0], [2*ax - 3.0, 1.6, Math.max(1.4, 2*az - 2.8)], [5.4, 1.2, 1.2]], st.length + 2, rk);
    // steps and a name board at the doors
    [0, 1, 2].forEach(function(n){ kd(base, "box", K.stoneD, 0, 0.12 + 0.18*n, hz + 1.5 - 0.35*n, 3.6, 0.3, 0.9); }); var fd = H.near(g.decks, 0, hz); kd(fd, "box", K.ink, 0, h0 - 1.3, hz + 0.3, 3.0, 0.8, 0.12); kd(fd, "box", K.gold, 0, h0 - 1.3, hz + 0.34, 2.7, 0.56, 0.1);
    [-1, 1].forEach(function(s){ Z.lantern(fd, s*2.5, h0 - 1.2, hz + 0.75, 1.1); });
    Z.bgSet(n0, P.bg); return { w:2*hx + 4, d:2*hz + 4 }; };
  V5_PARTS.g7uShrine = function(P){
    var n0 = blocks.length, ph = P.ph || 5.0, pw = P.pw || 0.75, X = P.X || 2.9, Zz = P.Z || 2.3, DX = X + 0.7, DZ = Zz + 0.7, dk = 0.5, xs = [-X, 0, X], i, j, decks = [];
    var base = addBlock(0, -0.25, 0, 2*DX + 0.8, 0.5, 2*DZ + 0.8, "base", {anchor:true}); kd(base, "box", K.stone, 0, 0.1, 0, 2*DX + 0.6, 0.2, 2*DZ + 0.6);
    for(i = 0; i < 3; i++) for(j = -1; j < 2; j += 2){ var p = mem("wpost", xs[i], ph/2, j*Zz, pw, ph, pw, 0, i, j > 0 ? 1 : 0, K.red); p.a1x = xs[i]; p.a1z = j*Zz; foot(p, pw - 0.1, 0.6); kd(p, "box", K.gold, xs[i], ph - 0.5, j*Zz, pw + 0.16, 0.18, pw + 0.16); if(pw > 0.9) kd(p, "box", K.gold, xs[i], 1.0, j*Zz, pw + 0.16, 0.18, pw + 0.16); }
    [-1, 1].forEach(function(s){ var d = mem("mdW", s*DX/2, ph + dk/2, 0, DX - 0.02, dk, 2*DZ, 1, null, null, K.deck); decks.push(d); });
    [-Zz, Zz].forEach(function(z){ bar(H.near(decks, 0, z), K.postD, -X, ph - 1.1, z, X, ph - 1.1, z, 0.34); });
    var y = ph + dk, e1 = Z.eaves(y, DX - 0.2, DZ - 0.2, 0.7, 0.3, 2, 0.6); Z.roofC(e1, 0, 0, y + 0.28, DX - 0.2, DZ - 0.2, 0.7, 0.9, K.roof, K.tile);
    var hx = DX - 0.95, hz = DZ - 0.95, h1 = P.h1 || 4.6, s = Z.storey(y, h1, hx, hz, 3, 2, 2, [1, 1]); Z.railRect(e1, 0, 0, y + 0.3, hx + 0.35, hz + 0.35, 0.9, K.red); y += h1;
    var big = mem("g7uRoof", 0, y + 0.2, 0, 2*hx + 2.4, 0.4, 2*hz + 2.2, 3, null, null, K.roof), body = Z.hip(y + 0.4, [[2*hx + 0.4, 1.3, 2*hz], [2*hx - 1.2, 1.2, 2*hz - 1.6], [2*hx - 1.4, 0.9, 0.9]], 3);
    Z.roofC([big], 0, 0, y + 0.4, hx, hz, 1.1, 1.6, K.roof, K.tile); [1, -1].forEach(function(q){ kq(body[0], "box", K.roofD, 0, y + 1.7, q*hz*0.66, 2*hx + 0.6, 0.22, hz*1.3, 0, -q*0.72, 0); });
    kd(body[2], "ibush", K.gold, 0, body.top + 0.5, 0, 0.6, 0.9, 0.6); [-1, 1].forEach(function(q){ Z.lantern(H.near(decks, q*DX, DZ), q*(DX - 0.6), ph - 0.6, DZ - 0.4, 0.8); });
    Z.bgSet(n0, P.bg); return { w:2*DX + 2, d:2*DZ + 2 }; };
})();
