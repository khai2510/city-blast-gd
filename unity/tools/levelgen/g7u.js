// ---- unity/tools/levelgen/g7u.js (U-42, 17/12/2026): builders of the remade L1-5 for the Unity port (unity/levels-gd/U1..U5).
// Injected by unity/tools/levelgen/build.js INSIDE the levels7 (g7) engine closure of a built web game (just before
// `LV7.L = function(){ return LEVELS; };`), so it uses the same toolkit as the g7 heroes: addBlock / A1.h (mem, boxSt, kq, bar,
// near, rng) / M14.api / l6KdAdd decor. city-blast/ is read only for agents (relay FORBID): nothing there is edited, these
// builders are added at build time only. Every structural box is a member (body), every detail is decor riding on a member.
// Coordinates: the part's own frame (buildScene shifts it by part.x / part.z and tags bid = part.id). +z faces the camera.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") { console.error("g7u: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };   // U-264: b.bgFix keeps its own group (the P.gcov glass)
  // palette: unity/levels-gd/U1/2-ART.md §3 (timber only: no blue / purple target colours)
  var K = { post:0x6A3626, postD:0x4E2519, deck:0xA46D42, wall:0xD8B07A, wall2:0xE0BC88, roof:0x4B6276, roofD:0x3E5265, tile:0x52697D,
    glass:0x5E7B8C, gold:0xE5B234, stone:0xB9B7B2, stoneD:0x8E9299, ink:0x2B2140, red:0xB8322A, lit:0xFFD98A, warm:0xFFF1C4, cream:0xF0E3C4 };
  MEMBERS.g7uRoof = Object.assign({}, MEMBERS.g7roofL || MEMBERS.wwall, { color:K.roof }); MATS.g7uRoof = MATS.g7roofL || MATS.wwall || MATS.concrete;
  // a curved tiled roof (decor) over a box of half sizes hx, hz at height y: two sloped layers per side (steep upper, flat lower =
  // the curve), gold edge trim, tile ribs, upturned corner tips with a gold ornament. Each piece rides the nearest of `hosts`.
  // (same drawing as the g7 kit's roof() in pipeline7/engine.js, which is private to its closure)
  function roofC(hosts, cx, cz, y, hx, hz, ov, rise, col, tip){
    var near = function(x, z){ return H.near(hosts, x, z); }, R = hx + ov, Rz = hz + ov, sl = Math.atan2(rise, ov + 0.6);
    [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(q){ var X = !!q[0], len = 2*(X ? Rz : R), s = X ? q[0] : q[1];
      var h = near(cx + q[0]*(hx + ov*0.5), cz + q[1]*(hz + ov*0.5));
      var px = cx + q[0]*(hx + ov*0.30), pz = cz + q[1]*(hz + ov*0.30), py = y + rise*0.55;
      kq(h, "box", col, px, py, pz, X ? ov*0.75 : len*0.86, 0.22, X ? len*0.86 : ov*0.75, 0, X ? 0 : -s*sl*1.25, X ? s*sl*1.25 : 0);
      var lx = cx + q[0]*(hx + ov*0.80), lz = cz + q[1]*(hz + ov*0.80), ly = y + rise*0.12;
      kq(h, "box", tip || col, lx, ly, lz, X ? ov*0.5 : len, 0.18, X ? len : ov*0.5, 0, X ? 0 : -s*sl*0.55, X ? s*sl*0.55 : 0);
      kd(h, "box", K.gold, cx + q[0]*(X ? R + 0.05 : 0), y - 0.02, cz + q[1]*(X ? 0 : Rz + 0.05), X ? 0.12 : 2*R, 0.14, X ? 2*Rz : 0.12);
      for(var k = -3; k <= 3; k++){ var u = k*(X ? Rz : R)/3.6; kd(h, "ibox", K.roofD, X ? lx + q[0]*0.02 : cx + u, ly + 0.14, X ? cz + u : lz + q[1]*0.02, X ? ov*0.5 : 0.14, 0.08, X ? 0.14 : ov*0.5); }
    });
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ var h = near(cx + q[0]*(R - 0.4), cz + q[1]*(Rz - 0.4)), tx = cx + q[0]*(R + 0.35), tz = cz + q[1]*(Rz + 0.35);
      bar(h, col, cx + q[0]*(R - 1.4), y + 0.15, cz + q[1]*(Rz - 1.4), tx, y + 0.95, tz, 0.32);
      bar(h, K.roofD, cx + q[0]*hx*0.55, y + rise*1.02, cz + q[1]*hz*0.55, cx + q[0]*(R - 0.6), y + 0.3, cz + q[1]*(Rz - 0.6), 0.22);
      kd(h, "ibush", K.gold, tx, y + 1.1, tz, 0.42, 0.42, 0.42); });
  }
  // a lantern (decor) hanging at (x, y, z) on host
  function lantern(h, x, y, z, s){ s = s || 1; kd(h, "icyl", K.red, x, y, z, 0.5*s, 0.62*s, 0.5*s); kd(h, "lit", K.lit, x, y, z, 0.3*s, 0.42*s, 0.3*s);
    kd(h, "icyl", K.gold, x, y + 0.36*s, z, 0.32*s, 0.08*s, 0.32*s); kd(h, "icyl", K.gold, x, y - 0.36*s, z, 0.32*s, 0.08*s, 0.32*s); }
  // a rail (decor) round a rectangle of half sizes hx, hz at height y, posts every `step` m, riding the nearest host
  function railRect(hosts, cx, cz, y, hx, hz, step, col){
    [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(q){ var X = !!q[0], L = X ? hz : hx, n = Math.max(2, Math.round(2*L/step));
      var h = H.near(hosts, cx + q[0]*hx, cz + q[1]*hz);
      kd(h, "box", col, cx + q[0]*hx, y + 0.9, cz + q[1]*hz, X ? 0.12 : 2*hx, 0.12, X ? 2*hz : 0.12);
      kd(h, "box", col, cx + q[0]*hx, y + 0.45, cz + q[1]*hz, X ? 0.08 : 2*hx, 0.08, X ? 2*hz : 0.08);
      for(var k = 0; k <= n; k++){ var u = -L + 2*L*k/n, hh = H.near(hosts, cx + (X ? q[0]*hx : u), cz + (X ? u : q[1]*hz));
        kd(hh, "ibox", col, cx + (X ? q[0]*hx : u), y + 0.48, cz + (X ? u : q[1]*hz), 0.12, 0.96, 0.12); } });
  }
  // the dress of a timber wall panel (b.a1face): plinth, frieze, latticed window or carved doors
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + t/2;
    kd(b.g7uHost || b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // U-83 (19/12): the wall panels of an OPEN boxSt ground storey (g = its record, built with skin "open") as DECOR on the corner pier at
  // the same end of the face (the panel geometry boxSt's pan() gives a member wall). Returns stand-ins { spawn, half, a1face, g7uHost }
  // that the builders' wall dressing (onF) draws on the host. Why: the tip rule kills the near piers (+ the walls touching them) and,
  // 0.4 s later, the mid line, but not the side walls between the mid and the far line: as members those walls held the tower up as
  // fins next to the hinge (L11-L13 Unity: 1 deg at 2 s, 45 deg at 6-7 s; web L13 D1 t45 6.5 -> 4.5 s once open). The L5 barn trap.
  function openSkin(g, tw){
    var o = g.o, dk = o.dk || 0.5, ch = o.h - dk, nx = o.nx || 2, nz = o.nz || 2, pw = o.pw || 1.1, mw = o.mw || 0.9, th = o.th || 0.26;
    var y0 = o.y0 || 0, hh = ch - 0.05, xs = [], zs = [], out = [], i, j;
    var corners = g.piers.filter(function(p){ return p.a1x != null && Math.abs(Math.abs(p.a1x) - (o.hx - pw/2)) < 0.01 && Math.abs(Math.abs(p.a1z) - (o.hz - pw/2)) < 0.01; });
    if(corners.length < 4) corners = g.piers;
    for(i = 0; i < nx; i++) xs.push(-o.hx + pw/2 + i*(2*o.hx - pw)/(nx - 1));
    for(j = 0; j < nz; j++) zs.push(-o.hz + pw/2 + j*(2*o.hz - pw)/(nz - 1));
    function pan(face, x, z, lx, lz){ if(Math.max(lx, lz) < 0.4) return;
      var near = corners.slice().sort(function(a, b){ return Math.hypot(a.spawn.x - x, a.spawn.z - z) - Math.hypot(b.spawn.x - x, b.spawn.z - z); })[0];
      kd(near, "box", tw, x, y0 + hh/2, z, lx, hh, lz);
      out.push({ spawn:{ x:x, y:y0 + hh/2, z:z }, half:[lx/2, hh/2, lz/2], a1face:face, g7uHost:near }); }
    for(i = 0; i < nx - 1; i++){ var xa = (i === 0 ? -o.hx + pw : xs[i] + mw/2) + 0.02, xb = (i === nx - 2 ? o.hx - pw : xs[i + 1] - mw/2) - 0.02;
      pan("z+", (xa + xb)/2, o.hz - th/2 - 0.02, xb - xa, th); pan("z-", (xa + xb)/2, -o.hz + th/2 + 0.02, xb - xa, th); }
    for(j = 0; j < nz - 1; j++){ var za = (j === 0 ? -o.hz + pw : zs[j] + mw/2) + 0.02, zb = (j === nz - 2 ? o.hz - pw : zs[j + 1] - mw/2) - 0.02;
      pan("x+", o.hx - th/2 - 0.02, (za + zb)/2, th, zb - za); pan("x-", -o.hx + th/2 + 0.02, (za + zb)/2, th, zb - za); }
    return out;
  }
  function dressWall(w, k, door){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1];
    onF(w, "box", K.postD, 0, -hh*0.47, L, 0.22, 0.08);
    onF(w, "box", K.post, 0, hh*0.44, L, 0.14, 0.08);
    if(door){ onF(w, "box", K.postD, 0, -hh*0.12, Math.min(L*0.6, 2.4), hh*0.70, 0.1); onF(w, "box", K.gold, 0, -hh*0.12, 0.06, hh*0.66, 0.16); return; }
    var ww = Math.min(L*0.56, 1.9), wh = Math.min(hh*0.42, 1.6);
    onF(w, "box", K.post, 0, hh*0.08, ww + 0.22, wh + 0.22, 0.08); onF(w, "box", K.glass, 0, hh*0.08, ww, wh, 0.1);
    for(var r = -2; r <= 2; r++) onF(w, "ibox", K.postD, r*ww*0.2, hh*0.08, 0.06, wh, 0.14);
    if(k % 2 === 0) onF(w, "lit", K.lit, 0, hh*0.08, ww*0.4, wh*0.5, 0.11);
  }
  // one timber storey (A1 boxSt): perimeter posts, a deck cassette grid, wall panels dressed; returns the storey record
  function storey(y0, h, hx, hz, nx, nz, fl, split, hpK){
    var st = H.boxSt({ y0:y0, h:h, hx:hx, hz:hz, nx:nx, nz:nz, pw:0.7, mw:0.55, fl:fl, MT:api.mat("wood"), deck:"mdW", skin:"wall", mat:"wood", wall:"wwall",
      split:split || [2, 1], dk:0.4, tp:K.post, td:K.deck, tw:K.wall });
    st.walls.forEach(function(w, k){ dressWall(w, k, w.a1face === "z+" && Math.abs(w.spawn.x) < 1.6); });
    // the posts of an upper storey take 8 TNT in one blast, its floor 4: TNT on the walls up high blows out panels, the hall stands ("hit the posts")
    st.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*(hpK || 8); }); st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; });
    return st;
  }
  // the eave ring of a storey top (members, key g7uRoof): four slabs round the next storey, overhang ov
  function eaves(y, hx, hz, ov, t, fl, ein){
    var out = []; ein = ein || 0.75;
    [[0, 1], [0, -1]].forEach(function(q){ out.push(mem("g7uRoof", 0, y + t/2, q[1]*(hz - ein + (ein + ov)/2), 2*(hx + ov), t, ein + ov, fl, null, null, K.roof)); });
    [[1, 0], [-1, 0]].forEach(function(q){ out.push(mem("g7uRoof", q[0]*(hx - ein + (ein + ov)/2), y + t/2, 0, ein + ov, t, 2*(hz - ein), fl, null, null, K.roof)); });
    return out;
  }
  // a hipped roof body (members): stacked slabs shrinking to a ridge; returns them (the heavy roof that lands whole)
  function hip(y, levels, fl, key){ var out = []; levels.forEach(function(l){ out.push(mem(key || "g7uRoof", 0, y + l[1]/2, 0, l[0], l[1], l[2], fl, null, null, K.roofD)); y += l[1]; }); out.top = y; return out; }

  // ==================================================================================================================
  // U1 · Pillar Stage (slot 1): a two-storey timber temple hall on a forest of tall posts (stilt stage on a hillside), and a
  // two-roof timber gate. Lesson: "A post holds a building up. Hit the posts." Spec: unity/levels-gd/U1/1-GD-SPEC.md + 2-ART.md (PA2).
  // ==================================================================================================================
  // A: P.xs / P.zs = post lines (part frame), P.ph = post height. bg P.bg0 = the post stage (posts, tie beams, deck),
  // bg P.bg0 + 1 = the hall on top (a separate body group: it rests on the deck and slides off when the deck tips).
  V5_PARTS.g7uStage = function(P){
    var n0 = blocks.length, xs = P.xs || [-6.9, -2.3, 2.3, 6.9], zs = P.zs || [-3.1, 3.1], ph = P.ph || 12.4, pw = P.pw || 0.9, bg0 = P.bg0 || 61, i, j;
    var DX = P.dx || 7.5, DZ = P.dz || 4.0, dk = 0.6;
    var base = addBlock(0, -0.25, 0, 2*DX + 1.4, 0.5, 2*DZ + 1.4, "base", {anchor:true});
    kd(base, "box", K.stone, 0, 0.1, 0, 2*DX + 1.2, 0.2, 2*DZ + 1.2);
    var posts = [];
    for(i = 0; i < xs.length; i++) for(j = 0; j < zs.length; j++){
      var p = mem("wpost", xs[i], ph/2, zs[j], pw, ph, pw, 0, i, j, K.post); p.a1x = xs[i]; p.a1z = zs[j]; posts.push(p);
      kd(p, "box", K.stoneD, xs[i], 0.38, zs[j], pw + 0.4, 0.75, pw + 0.4);                          // stone foot
      kd(p, "box", K.postD, xs[i], ph - 0.35, zs[j], pw + 0.24, 0.3, pw + 0.24);                     // capital
    }
    // three tiers of tie beams (nuki): members between the post faces, one per bay (a lost post drops only its own beams)
    var nuki = [];
    // heights: from the opening 45° view the line of sight to a back post's foot crosses the next post line at 3.9-4.6 m and the front
    // row at 3.9-5.7 m (occ45, both signs): x beams at 3.2 / 7.0 / 10.2 m stay clear of it, z beams only at the top tier
    var tier = P.nuki || [3.2, 7.0, 10.2];
    tier.forEach(function(y, t){
      for(j = 0; j < zs.length; j++) for(i = 0; i < xs.length - 1; i++){ var a = xs[i] + pw/2 + 0.01, b = xs[i + 1] - pw/2 - 0.01;
        nuki.push(mem("wpost", (a + b)/2, y, zs[j], b - a, 0.55, 0.42, 1, null, null, K.post)); }
      if(t === tier.length - 1) for(i = 0; i < xs.length; i++){ var c = zs[0] + pw/2 + 0.01, d = zs[zs.length - 1] - pw/2 - 0.01;
        nuki.push(mem("wpost", xs[i], y, (c + d)/2, 0.42, 0.55, d - c, 1, null, null, K.post)); }
    });
    // the stage deck: a 3 x 2 grid of timber cassettes on the post tops, overhanging at the front (the veranda)
    var decks = [], nxD = 3, nzD = 2, wx = 2*DX/nxD, wz = 2*DZ/nzD, zc = P.dzc || 0;
    for(i = 0; i < nxD; i++) for(j = 0; j < nzD; j++){ var dd = mem("mdW", -DX + wx*(i + 0.5), ph + dk/2, zc - DZ + wz*(j + 0.5), wx - 0.02, dk, wz - 0.02, P.deckF0 ? 0 : 1, null, null, K.deck); decks.push(dd); }
    // P.deckF0 (U-42 18/12): the stage deck on floor 0 = the BASE group's decks (floor === the posts' floor), so `shove` pushes the hall off
    // the falling posts towards the lost side (floor 1: decks [] and the shove did nothing, the hall dropped onto its own post pile)
    decks.forEach(function(dd){ kd(dd, "box", K.postD, dd.spawn.x, ph + 0.05, dd.spawn.z, 2*dd.half[0], 0.12, 2*dd.half[2]); });   // the fascia line
    decks.forEach(function(dd){ dd.hp = dd.hp0 = dd.hp*4; });   // the stage deck is the load-bearing floor: a TNT on the hall walls does not cut it
    railRect(decks, 0, zc, ph + dk, DX - 0.15, DZ - 0.15, 1.05, K.post);
    bgSet(n0, bg0);
    // the hall: storey 1 (12 x 7), its eave ring and curved roof, storey 2 set back 1.2 m, the big hipped roof on top
    var nH = blocks.length, y = ph + dk, hx1 = P.hx1 || 6.0, hz1 = P.hz1 || 3.5, h1 = P.h1 || 4.6, pd = P.pod || 1.8;
    // the hall's podium (two timber cassettes, part of the hall group): it lifts the walls so a TNT mid-wall (it goes off ~0.7 m under the tap) is > 3.8 m (web reach) /
    // 3.3 m (Unity, U-53) from the post tops: a TNT on the walls up high does not break a post (spec §6 moment 1)
    // the podium is a hollow timber box (P.podD of a deck's density, U-42 18/12): two 1.8 m solid cassettes were 31 % of the hall's mass and
    // lie on the rubble with their centre above groundY 1.5 (Unity 84-88 %, web 90.3: the score's floor); light, they barely count
    // key "wPod": Unity picks texture / FX by key (Sim.TexFor: "w*" = tx-wood; a new key with mdW's steel bond would get tx-steel)
    var podK = "mdW"; if(P.podD && P.podD !== 1) { podK = "wPod"; MEMBERS.wPod = Object.assign({}, MEMBERS.mdW, { density:(MEMBERS.mdW.density || 600)*P.podD }); MATS.wPod = MATS.mdW || MATS.wood; }
    // P.podT: the podium as a hollow box: a P.podT thick top slab on four 0.3 m skirt walls per half (thin pieces lie flat, low on the rubble)
    var podT = P.podT || 0, sk = [];
    var pods = [-1, 1].map(function(sg){ var cx = sg*(hx1 + 0.3)/2, wx = hx1 + 0.3 - 0.02, wz = 2*hz1 + 0.6, pp;
      if(podT > 0){
        pp = mem(podK, cx, y + pd - podT/2, 0, wx, podT, wz, 2, null, null, K.deck);
        var sh = pd - podT - 0.01, t = 0.3, yc = y + sh/2;
        [-1, 1].forEach(function(q){ sk.push(mem(podK, cx, yc, q*(wz/2 - t/2), wx, sh, t, 2, null, null, K.deck));
          sk.push(mem(podK, cx + q*(wx/2 - t/2), yc, 0, t, sh, wz - 2*t - 0.02, 2, null, null, K.deck)); });
      } else pp = mem(podK, cx, y + pd/2, 0, wx, pd, wz, 2, null, null, K.deck);
      kd(pp, "box", K.stoneD, pp.spawn.x, y + 0.12, 0, 2*pp.half[0] + 0.1, 0.24, 2*pp.half[2] + 0.1);
      kd(pp, "box", K.postD, pp.spawn.x, y + pd - 0.1, 0, 2*pp.half[0] + 0.12, 0.2, 2*pp.half[2] + 0.12); pp.hp = pp.hp0 = pp.hp*4; return pp; });
    sk.forEach(function(q){ q.hp = q.hp0 = q.hp*4; });
    [-1.2, 0, 1.2].forEach(function(u, k){ kd(H.near(pods, u, hz1), "box", K.post, u*0.8, y + pd*(0.25 + 0.25*k)/1.0, hz1 + 0.3 + 0.35*(2 - k) + 0.2, 3.2, pd*0.25, 0.7); });   // steps up to the doors
    y += pd;
    var s1 = storey(y, h1, hx1, hz1, 4, 3, 2, [2, 1]); y += h1;
    var hx2 = hx1 - 1.2, hz2 = hz1 - 0.7, h2 = P.h2 || 5.0;
    var e1 = eaves(y, hx1, hz1, 1.6, 0.34, 3, hz1 - hz2 - 0.05);   // inner edge clear of storey 2 (no overlapping bodies)
    roofC(e1, 0, 0, y + 0.34, hx1, hz1, 1.6, 1.3, K.roof, K.tile);
    var s2 = storey(y, h2, hx2, hz2, 3, 2, 3, [1, 1]);
    railRect(e1, 0, 0, y + 0.34, hx2 + 0.5, hz2 + 0.5, 1.0, K.post);
    y += h2;
    // big roof: a wide heavy slab (overhang 2.5 m) + a hipped body to the ridge (members), the curved tiled skin + tips (decor)
    // P.roofD (U-42 18/12 build): the big roof + hipped body at P.roofD of g7uRoof's density (key g7uRoofH). Unity end state: height 0,
    // but the roof lies whole on the rubble above groundY 1.5 = 8.4 % of the score (Unity TB 89.8); light, it counts less
    var rk = "g7uRoof"; if(P.roofD && P.roofD !== 1){ rk = "g7uRoofH"; MEMBERS.g7uRoofH = Object.assign({}, MEMBERS.g7uRoof, { density:(MEMBERS.g7uRoof.density || 600)*P.roofD }); MATS.g7uRoofH = MATS.g7uRoof; }
    var big = mem(rk, 0, y + 0.25, 0, 2*(hx2 + 2.5), 0.5, 2*(hz2 + 2.5), 4, null, null, K.roof);
    var body = hip(y + 0.5, [[2*hx2 + 1.4, 1.6, 2*hz2 + 1.0], [2*hx2 - 1.0, 1.6, 2*hz2 - 1.0], [2*hx2 - 3.2, 1.5, Math.max(1.4, 2*hz2 - 2.8)], [6.8, 1.1, 1.2]], 4, rk);
    var hosts = [big].concat(body);
    roofC([big], 0, 0, y + 0.5, hx2, hz2, 2.5, 2.2, K.roof, K.tile);
    // the curved roof planes up to the ridge (decor on the hipped body)
    [[0, 1], [0, -1]].forEach(function(q){ kq(body[1], "box", K.roofD, 0, y + 2.9, q[1]*(hz2*0.55), 2*hx2 + 1.2, 0.26, hz2 + 1.0, 0, -q[1]*0.62, 0); });
    [[1, 0], [-1, 0]].forEach(function(q){ kq(body[1], "box", K.roofD, q[0]*(hx2*0.7), y + 2.9, 0, hx2*0.9, 0.26, 2*hz2 + 0.6, 0, 0, q[0]*0.55); });
    var top = body.top;
    kd(body[3], "box", K.roofD, 0, top + 0.15, 0, 7.4, 0.3, 0.7);                                      // ridge cap
    [-1, 1].forEach(function(s){ kd(body[3], "ibush", K.gold, s*3.6, top + 0.55, 0, 0.6, 1.0, 0.6); kd(body[3], "box", K.gold, s*3.6, top + 1.2, 0, 0.12, 0.9, 0.12); });
    // the hall inside: a warm ceiling glow, lanterns at the eave tips and under the veranda
    var d0 = s1.decks[0]; kd(d0, "lit", K.warm, 0, ph + dk + pd + h1 - 0.5, 0, hx1*1.4, 0.06, hz1*1.4);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ lantern(H.near(e1, q[0]*(hx1 + 1.6), q[1]*(hz1 + 1.6)), q[0]*(hx1 + 1.3), ph + dk + pd + h1 - 0.5, q[1]*(hz1 + 1.3), 0.9);
      lantern(H.near(hosts, q[0]*(hx2 + 2.5), q[1]*(hz2 + 2.5)), q[0]*(hx2 + 2.2), y - 0.5, q[1]*(hz2 + 2.2), 0.9); });
    [-1, 1].forEach(function(s){ lantern(H.near(decks, s*DX*0.6, zc + DZ), s*DX*0.6, ph - 0.7, zc + DZ - 0.4, 1.1); });
    bgSet(nH, bg0 + 1);
    LV7.g7info = { u1:{ top:top, members:blocks.length - n0 } };
    return { w:2*DX + 2, d:2*DZ + 2 };
  };
  // B: the two-roof timber gate on 8 posts. P.xs / P.zs = post lines, P.ph = post height. One bond group P.bg.
  V5_PARTS.g7uGate = function(P){
    var n0 = blocks.length, xs = P.xs || [-3.9, -1.3, 1.3, 3.9], zs = P.zs || [-2.5, 2.5], ph = P.ph || 5.0, pw = P.pw || 0.75, i, j;
    var DX = 4.5, DZ = 3.0, dk = 0.5;
    var base = addBlock(0, -0.25, 0, 2*DX + 1.0, 0.5, 2*DZ + 1.0, "base", {anchor:true});
    kd(base, "box", K.stone, 0, 0.1, 0, 2*DX + 0.8, 0.2, 2*DZ + 0.8);
    for(i = 0; i < xs.length; i++) for(j = 0; j < zs.length; j++){
      var p = mem("wpost", xs[i], ph/2, zs[j], pw, ph, pw, 0, i, j, K.red); p.a1x = xs[i]; p.a1z = zs[j];
      kd(p, "box", K.stoneD, xs[i], 0.3, zs[j], pw + 0.35, 0.6, pw + 0.35);
      kd(p, "box", K.gold, xs[i], ph - 0.5, zs[j], pw + 0.16, 0.18, pw + 0.16);
    }
    var decks = [];
    [-1, 1].forEach(function(s){ decks.push(mem("mdW", s*DX/2, ph + dk/2, 0, DX - 0.02, dk, 2*DZ, 1, null, null, K.deck)); });
    // the tie beams (decor) between the posts at the lintel and a gold name board without text
    zs.forEach(function(z){ bar(H.near(decks, 0, z), K.postD, xs[0], ph - 1.1, z, xs[xs.length - 1], ph - 1.1, z, 0.36); });
    kd(H.near(decks, 0, DZ), "box", K.ink, 0, ph - 1.6, zs[zs.length - 1] + pw/2 + 0.06, 2.4, 0.7, 0.08); kd(H.near(decks, 0, DZ), "box", K.gold, 0, ph - 1.6, zs[zs.length - 1] + pw/2 + 0.1, 2.2, 0.5, 0.04);
    var y = ph + dk;
    var e1 = eaves(y, DX - 0.3, DZ - 0.3, 0.7, 0.3, 2, 0.65);   // inner edge 2.05 m: clear of the storey (hz 2.0)
    roofC(e1, 0, 0, y + 0.28, DX - 0.3, DZ - 0.3, 0.7, 0.9, K.roof, K.tile);
    var s = storey(y, 3.4, 3.0, 2.0, 3, 2, 2, [1, 1]); y += 3.4;
    railRect(e1, 0, 0, y - 3.4 + 0.3, 3.4, 2.4, 0.9, K.red);
    var big = mem("g7uRoof", 0, y + 0.2, 0, 8.2, 0.4, 5.4, 3, null, null, K.roof);
    var body = hip(y + 0.4, [[6.0, 1.3, 3.6], [4.2, 1.2, 1.8], [4.4, 0.9, 0.9]], 3);
    roofC([big], 0, 0, y + 0.4, 3.0, 2.0, 1.1, 1.6, K.roof, K.tile);
    [[0, 1], [0, -1]].forEach(function(q){ kq(body[0], "box", K.roofD, 0, y + 1.6, q[1]*1.3, 6.4, 0.22, 2.4, 0, -q[1]*0.7, 0); });
    kd(body[2], "ibush", K.gold, 0, body.top + 0.5, 0, 0.6, 0.9, 0.6);
    lantern(H.near(decks, -DX, DZ), -DX + 0.6, ph - 0.6, DZ - 0.4, 0.8); lantern(H.near(decks, DX, DZ), DX - 0.6, ph - 0.6, DZ - 0.4, 0.8);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*DX + 2, d:2*DZ + 2 };
  };

  // ==================================================================================================================
  // U2 · Spire Belfry (slot 2): a shingled timber bell tower with a needle spire on a 4-leg gate, a log church behind it on the
  // axis, two timber farmhouses either side. Lesson: "Break two tower legs on the same side." Spec: unity/levels-gd/U2 (PA1).
  // ==================================================================================================================
  var K2 = { leg:0x6A3626, legD:0x4E2519, shin:0x4D3A30, shinL:0x584236, log:0xB07C4C, logD:0x8A5E36, farm:0xD4AC76, gold:0xE5B234, glass:0x5E7B8C, lit:0xFFD98A, white:0xEFE6D2 };
  MEMBERS.g7uShin = Object.assign({}, MEMBERS.g7roofL || MEMBERS.wwall, { color:K2.shin }); MATS.g7uShin = MATS.g7roofL || MATS.wwall || MATS.concrete;
  function storeyK(y0, h, hx, hz, nx, nz, fl, split, tw, skin, hpK){
    var st = H.boxSt({ y0:y0, h:h, hx:hx, hz:hz, nx:nx, nz:nz, pw:0.7, mw:0.55, fl:fl, MT:api.mat("wood"), deck:"mdW", skin:skin || "wall", mat:"wood", wall:"wwall",
      split:split || [1, 1], dk:0.4, tp:K2.leg, td:K2.logD, tw:tw });
    st.walls.forEach(function(w, k){ dressWall(w, k, w.a1face === "z+" && Math.abs(w.spawn.x) < 1.2); });
    if(hpK) { st.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*hpK; }); st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*hpK; }); }
    return st;
  }
  // a gable roof (members): slabs stacked to a ridge along z (alongZ) or x; the sloped shingle planes + eave trim are decor
  // bare (U-206): members only, no shingle planes / eave / ridge decor (the caller draws its own roof on them)
  function gable(y, w, d, h, n, alongZ, fl, col, colD, key, bare){
    var out = [], y0 = y, lw = alongZ ? w : d, ll = alongZ ? d : w, dh = h/n;
    for(var k = 0; k < n; k++){ var f = 1 - k/n, a = Math.max(0.8, lw*f), b = ll - 0.2*k;
      out.push(mem(key || "g7uShin", 0, y + dh/2, 0, alongZ ? a : b, dh, alongZ ? b : a, fl, null, null, colD)); y += dh; }
    if(bare){ out.top = y; return out; }
    var sl = Math.atan2(h, lw/2), plen = Math.hypot(h, lw/2) + 0.5;
    [-1, 1].forEach(function(s){ var host = out[Math.min(1, n - 1)];
      if(alongZ) kq(host, "box", col, s*lw/4, y0 + h/2 + 0.12, 0, plen, 0.24, ll + 0.6, 0, 0, -s*sl);
      else kq(host, "box", col, 0, y0 + h/2 + 0.12, s*lw/4, ll + 0.6, 0.24, plen, 0, s*sl, 0);
      kd(out[0], "box", K2.legD, alongZ ? s*(lw/2 + 0.1) : 0, y0 + 0.1, alongZ ? 0 : s*(lw/2 + 0.1), alongZ ? 0.2 : ll + 0.6, 0.2, alongZ ? ll + 0.6 : 0.2); });
    kd(out[n - 1], "box", K2.legD, 0, y + 0.1, 0, alongZ ? 0.35 : ll + 0.7, 0.3, alongZ ? ll + 0.7 : 0.35);   // ridge board
    out.top = y; return out;
  }
  // A: the belfry. Legs at (±P.lx, ±P.lz), P.lh tall; the gate frame + deck = bg0, the tower on it = bg0 + 1 (rests, tips off)
  V5_PARTS.g7uBelfry = function(P){
    var n0 = blocks.length, lx = P.lx || 3.0, lz = P.lz || 4.0, lh = P.lh || 7.4, lw = 0.85, bg0 = P.bg0 || 71, i;
    var base = addBlock(0, -0.25, 0, 2*lx + 2.2, 0.5, 2*lz + 2.2, "base", {anchor:true}); kd(base, "box", K2.white, 0, 0.1, 0, 2*lx + 2.0, 0.2, 2*lz + 2.0);
    var legs = [];
    [[-1, -1], [1, -1], [-1, 1], [1, 1]].forEach(function(q, k){ var p = mem("wpost", q[0]*lx, lh/2, q[1]*lz, lw, lh, lw, 0, q[0] > 0 ? 1 : 0, q[1] > 0 ? 1 : 0, K2.leg);
      p.a1x = q[0]*lx; p.a1z = q[1]*lz; legs.push(p); kd(p, "box", 0x8E9299, q[0]*lx, 0.3, q[1]*lz, lw + 0.4, 0.6, lw + 0.4); });
    // the gate frame on the leg tops: two x beams (front / back), two z beams between them (members), knee braces (decor)
    var fy = lh + 0.3, fr = [];
    [-1, 1].forEach(function(s){ fr.push(mem("wpost", 0, fy, s*lz, 2*lx + lw + 0.4, 0.6, lw, 1, null, null, K2.legD)); });
    [-1, 1].forEach(function(s){ fr.push(mem("wpost", s*lx, fy, 0, lw, 0.6, 2*lz - lw - 0.02, 1, null, null, K2.legD)); });
    legs.forEach(function(p){ var sx = Math.sign(p.spawn.x), sz = Math.sign(p.spawn.z);
      bar(p, K2.legD, p.spawn.x, lh - 2.2, p.spawn.z, p.spawn.x - sx*1.6, lh - 0.1, p.spawn.z, 0.26);
      bar(p, K2.legD, p.spawn.x, lh - 2.2, p.spawn.z, p.spawn.x, lh - 0.1, p.spawn.z - sz*1.6, 0.26); });
    var deck = mem("mdW", 0, lh + 0.6 + 0.2, 0, 2*lx + 1.2, 0.4, 2*lz + 1.0, 1, null, null, K2.logD);
    deck.hp = deck.hp0 = deck.hp*4; fr.forEach(function(b){ b.hp = b.hp0 = b.hp*4; });
    bgSet(n0, bg0);
    // the tower: a shingled shaft (2 storeys), the skirt roof at its foot, the open bell storey with a rail and the bell, the spire
    var nT = blocks.length, y = lh + 1.0, hx = 2.5;
    var s1 = storeyK(y, 4.8, hx, hx, 2, 2, 2, [1, 1], K2.shin, "wall", 3); y += 4.8;
    var s2 = storeyK(y, 4.8, hx, hx, 2, 2, 3, [1, 1], K2.shinL, "wall", 3); y += 4.8;
    [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(q){ var X = !!q[0], h0 = H.near(s1.walls.concat(s1.piers), q[0]*hx, q[1]*hx);   // skirt roof (decor)
      kq(h0, "box", K2.shin, q[0]*(hx + 0.6), lh + 1.6, q[1]*(hx + 0.6), X ? 1.6 : 2*hx + 2.4, 0.2, X ? 2*hx + 2.4 : 1.6, 0, X ? 0 : -q[1]*0.55, X ? q[0]*0.55 : 0); });
    var sb = storeyK(y, 4.0, hx, hx, 2, 2, 4, [1, 1], K2.shin, "open", 3);   // same size as the shaft (its posts stand on the shaft deck); the rail shows the overhang
    railRect(sb.piers, 0, 0, y, 2.9, 2.9, 0.75, K2.leg);
    kd(sb.decks[0], "icyl", K2.gold, 0, y + 2.6, 0, 1.3, 1.3, 1.3); kd(sb.decks[0], "icyl", K2.legD, 0, y + 3.4, 0, 0.9, 0.3, 0.9);   // the bell
    y += 4.0;
    // the needle spire: five shingled sections tapering 4.8 -> 0.9 m (members: it comes down in long pieces)
    var sp = [[4.8, 2.6], [3.7, 2.4], [2.7, 2.2], [1.8, 2.0], [1.0, 2.0]], spire = [];
    sp.forEach(function(q, k){ var b = mem("g7uShin", 0, y + q[1]/2, 0, q[0], q[1], q[0], 5, null, null, k % 2 ? K2.shinL : K2.shin); spire.push(b);
      var nx2 = k + 1 < sp.length ? sp[k + 1][0] : 0.5;
      [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(q2){ var X = !!q2[0], sl = Math.atan2((q[0] - nx2)/2, q[1]);   // the taper (decor planes)
        kq(b, "box", K2.shin, q2[0]*(q[0] + nx2)/4, y + q[1]/2, q2[1]*(q[0] + nx2)/4, X ? 0.12 : (q[0] + nx2)/2 + 0.1, q[1] + 0.02, X ? (q[0] + nx2)/2 + 0.1 : 0.12, 0, X ? 0 : q2[1]*sl, X ? -q2[0]*sl : 0); });
      y += q[1]; });
    kd(spire[4], "sph", K2.gold, 0, y + 0.45, 0, 0.9, 0.9, 0.9);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(spire[0], "cone", K2.shin, q[0]*2.7, y - 11.2 + 1.7, q[1]*2.7, 0.9, 3.4, 0.9); kd(spire[0], "sph", K2.gold, q[0]*2.7, y - 11.2 + 3.5, q[1]*2.7, 0.3, 0.3, 0.3); });
    bgSet(nT, bg0 + 1);
    return { w:2*lx + 2, d:2*lz + 2 };
  };
  // B: the log church, P.hx x P.hz, two 5 m log storeys (corner + mid posts), a steep gable along z, a small onion-less turret (decor)
  V5_PARTS.g7uLogChurch = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 9.0;
    addBlock(0, -0.25, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8, "base", {anchor:true});
    // P.open1 (U-42 18/12): the ground storey's log walls are decor on its posts, not members. As members they hung the floor over them by
    // their bonds after the six posts were gone (the base rule kills posts, not walls): the church stood in ~1 run in 3 (web 55-60 %, Unity 79 %)
    var s1 = storeyK(0, 5.0, hx, hz, 2, 3, 0, [1, 3], K2.log, P.open1 ? "open" : null); var s2 = storeyK(5.0, 5.0, hx, hz, 2, 3, 1, [1, 3], K2.log);
    if(P.open1){ var ch = 5.0 - 0.4, pw = 0.7, mw = 0.55, t = 0.26, hh = ch - 0.05, spans = [];
      [-1, 1].forEach(function(q){ spans.push([0, q*(hz - t/2 - 0.02), 2*hx - 2*pw - 0.04, t]);
        [[-hz + pw, -mw/2], [mw/2, hz - pw]].forEach(function(z2){ spans.push([q*(hx - t/2 - 0.02), (z2[0] + z2[1])/2, t, z2[1] - z2[0] - 0.04]); }); });
      spans.forEach(function(w){ var X = w[2] < w[3], L = Math.max(w[2], w[3]), a = [w[0] - (X ? 0 : L/2 - 0.5), w[1] - (X ? L/2 - 0.5 : 0)], b = [w[0] + (X ? 0 : L/2 - 0.5), w[1] + (X ? L/2 - 0.5 : 0)];
        [[a, -1], [b, 1]].forEach(function(e){ var host = H.near(s1.piers, e[0][0], e[0][1]), cx = X ? w[0] : w[0] + e[1]*L/4, cz = X ? w[1] + e[1]*L/4 : w[1];   // each half rides its nearer post
          kd(host, "box", K2.log, cx, hh/2, cz, X ? w[2] : L/2, hh, X ? L/2 : w[3]);
          for(var k = 0; k < 6; k++) kd(host, "ibox", K2.logD, X ? cx + Math.sign(w[0])*(t/2 + 0.04) : cx, 0.4 + k*0.8, X ? cz : cz + Math.sign(w[1])*(t/2 + 0.04), X ? 0.08 : L/2 - 0.1, 0.1, X ? L/2 - 0.1 : 0.08); }); }); }
    [s1, s2].forEach(function(st){ st.walls.forEach(function(w){ for(var k = 0; k < 6; k++) onF(w, "ibox", K2.logD, 0, -w.half[1] + 0.4 + k*0.8, 2*Math.max(w.half[0], w.half[2]) - 0.1, 0.08, 0.1); }); });   // log courses
    // P.roofD: the stacked gable slabs stand for a hollow roof (U-42 18/12): solid they were half the church's mass and stayed stacked
    // 2.6-7 m up on the log rubble (Unity L2 79-98 %: the score's floor); at P.roofD of the shingle density they barely count
    var rk; if(P.roofD && P.roofD !== 1) { rk = "g7uShinH"; MEMBERS.g7uShinH = Object.assign({}, MEMBERS.g7uShin, { density:(MEMBERS.g7uShin.density || 600)*P.roofD }); MATS.g7uShinH = MATS.g7uShin; }
    var r = gable(10.0, 2*hx + 1.4, 2*hz + 0.6, 6.0, 4, true, 2, K2.shin, K2.shinL, rk);
    kd(r[3], "cone", K2.shin, 0, r.top + 1.2, hz*0.55, 1.0, 2.4, 1.0); kd(r[3], "sph", K2.gold, 0, r.top + 2.6, hz*0.55, 0.5, 0.5, 0.5);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // C / D: a two-storey timber farmhouse, P.hx x P.hz, a steep gable along x
  V5_PARTS.g7uFarmhouse = function(P){
    var n0 = blocks.length, hx = P.hx || 3.5, hz = P.hz || 4.5;
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    storeyK(0, 4.0, hx, hz, 2, 2, 0, [1, 1], K2.farm); storeyK(4.0, 4.0, hx, hz, 2, 2, 1, [1, 1], K2.farm);
    var r = gable(8.0, 2*hx + 1.0, 2*hz + 0.4, 5.0, 4, false, 2, K2.shin, K2.shinL);
    kd(r[0], "box", K2.white, 0, 9.6, hz + 0.25, 1.0, 1.0, 0.08); kd(r[0], "lit", K2.lit, 0, 9.6, hz + 0.3, 0.7, 0.7, 0.05);   // gable window
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U3 · Clock House (slot 3): a white clapboard hall with a red hipped roof, a clock tower on a 4-leg gate in front of its middle,
  // two wings. Lesson: "Blast the clock tower's legs, not its walls." Spec: unity/levels-gd/U3 (PA2).
  // ==================================================================================================================
  var K3 = { post:0x3D4D5E, postD:0x2C3846, wall:0xF4EFE2, wall2:0xFAF6EC, roof:0xC63E30, roofD:0xA5322A, glass:0x6C97AE, bell:0xFFD97A, face:0xFFFDF8, ink:0x2B2140 };
  function storey3(y0, h, hx, hz, nx, nz, fl, split, skin, hpK, tw){
    var st = H.boxSt({ y0:y0, h:h, hx:hx, hz:hz, nx:nx, nz:nz, pw:0.7, mw:0.6, fl:fl, MT:api.mat("wood"), deck:"mdW", skin:skin || "wall", mat:"wood", wall:"wwall",
      split:split || [1, 1], dk:0.4, tp:K3.post, td:K3.postD, tw:tw || K3.wall });
    st.walls.forEach(function(w, k){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1];
      for(var c = 0; c < 7; c++) onF(w, "ibox", 0xE2DCCB, 0, -hh/2 + 0.35 + c*hh/7, L, 0.05, 0.08);                 // clapboard lines
      if(L > 2.2){ var ww = Math.min(L*0.4, 1.3); onF(w, "box", K3.wall2, 0, hh*0.08, ww + 0.3, hh*0.5 + 0.3, 0.1); onF(w, "box", K3.glass, 0, hh*0.08, ww, hh*0.5, 0.12);
        onF(w, "cyl", K3.glass, 0, hh*0.08 + hh*0.25, ww, 0.12, ww); } });                                          // arched window
    st.piers.forEach(function(p){ if(hpK) p.hp = p.hp0 = p.hp*hpK; }); if(hpK) st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*hpK; });
    return st;
  }
  function clockFace(host, x, y, z, nx, nz, D){ var rx = nz ? Math.PI/2 : 0, rz = nx ? Math.PI/2 : 0, o = 0.08;
    kd(host, "cyl", K3.ink, x + nx*o, y, z + nz*o, D + 0.3, 0.1, D + 0.3, rx, 0, rz); kd(host, "cyl", K3.face, x + nx*(o + 0.06), y, z + nz*(o + 0.06), D, 0.1, D, rx, 0, rz);
    for(var k = 0; k < 12; k++){ var a = k*Math.PI/6, u = Math.sin(a)*D*0.4, v = Math.cos(a)*D*0.4;
      kd(host, "ibox", K3.ink, x + nx*(o + 0.12) + (nz ? u : 0), y + v, z + nz*(o + 0.12) + (nx ? u : 0), 0.14, 0.14, 0.14); }
    kd(host, "ibox", K3.ink, x + nx*(o + 0.14), y + D*0.15, z + nz*(o + 0.14), nz ? 0.1 : 0.06, D*0.32, nx ? 0.1 : 0.06);
    kd(host, "ibox", K3.ink, x + nx*(o + 0.14) + (nz ? D*0.12 : 0), y, z + nz*(o + 0.14) + (nx ? D*0.12 : 0), nz ? D*0.26 : 0.06, 0.1, nx ? D*0.26 : 0.06); }
  // T: the clock tower on its gate. Legs at (±P.lx, ±P.lz), P.lh tall. gate = bg0, tower = bg0 + 1.
  V5_PARTS.g7uClockTower = function(P){
    var n0 = blocks.length, lx = P.lx || 2.75, lz = P.lz || 3.5, lh = P.lh || 5.4, lw = 0.9, bg0 = P.bg0 || 81, hx = 2.8;
    // U-70 (Khai 18/12 14:4x, L3+ on the ground): P.ground = no leg gate; a walled ground storey (4 corner posts, clapboard walls) on a
    // stone plinth, P.ns storeys over it (default 3). The base rule acts on the 4 ground corner posts (floor 0).
    if(P.ground) return clockTowerGround(P, n0, bg0, hx);
    var base = addBlock(0, -0.25, 0, 2*lx + 2.0, 0.5, 2*lz + 2.0, "base", {anchor:true}); kd(base, "box", 0xD9D2C2, 0, 0.1, 0, 2*lx + 1.8, 0.2, 2*lz + 1.8);
    var legs = [];
    [[-1, -1], [1, -1], [-1, 1], [1, 1]].forEach(function(q){ var p = mem("wpost", q[0]*lx, lh/2, q[1]*lz, lw, lh, lw, 0, q[0] > 0 ? 1 : 0, q[1] > 0 ? 1 : 0, K3.post);
      p.a1x = q[0]*lx; p.a1z = q[1]*lz; legs.push(p); kd(p, "box", 0x8E9299, q[0]*lx, 0.3, q[1]*lz, lw + 0.4, 0.6, lw + 0.4); });
    var fy = lh + 0.3, fr = [];
    [-1, 1].forEach(function(s){ fr.push(mem("wpost", 0, fy, s*lz, 2*lx + lw + 0.3, 0.6, lw, 1, null, null, K3.postD)); });
    [-1, 1].forEach(function(s){ fr.push(mem("wpost", s*lx, fy, 0, lw, 0.6, 2*lz - lw - 0.02, 1, null, null, K3.postD)); });
    legs.forEach(function(p){ var sx = Math.sign(p.spawn.x), sz = Math.sign(p.spawn.z);
      bar(p, K3.postD, p.spawn.x, lh - 1.9, p.spawn.z, p.spawn.x - sx*1.4, lh - 0.1, p.spawn.z, 0.24);
      bar(p, K3.postD, p.spawn.x, lh - 1.9, p.spawn.z, p.spawn.x, lh - 0.1, p.spawn.z - sz*1.4, 0.24); });
    var deck = mem("mdW", 0, lh + 0.8, 0, 2*lx + 1.0, 0.4, 2*lz + 1.0, 1, null, null, K3.postD); deck.hp = deck.hp0 = deck.hp*4; fr.forEach(function(b){ b.hp = b.hp0 = b.hp*4; });
    bgSet(n0, bg0);
    clockUpper(lh + 1.0, 3, hx, bg0 + 1);
    return { w:2*lx + 2, d:2*lz + 2 };
  };
  // the clock tower over its base from height y: ns clapboard storeys, the clock storey, the stepped spire (body group bg)
  function clockUpper(y, ns, hx, bg){
    var nT = blocks.length, st = [];
    for(var k = 0; k < ns; k++){ st.push(storey3(y, 4.5, hx, hx, 2, 2, 2 + k, [1, 1], "wall", 8)); y += 4.5;   // frame x8: TNT on the tower walls blows panels only
      kd(st[k].decks[0], "box", K3.wall2, 0, y - 0.15, 0, 2*hx + 0.4, 0.3, 2*hx + 0.4); }                            // the storey band
    st.forEach(function(s3){ s3.piers.forEach(function(p){ kd(p, "box", K3.post, p.spawn.x, p.spawn.y, p.spawn.z, 2*p.half[0] + 0.2, 2*p.half[1], 2*p.half[2] + 0.2); }); });   // corner pilasters
    var sc = storey3(y, 5.0, hx, hx, 2, 2, 5, [1, 1], "wall", 8), cy = y + 2.4;
    kd(sc.decks[0], "box", K3.wall2, 0, y + 0.15, 0, 2*hx + 0.6, 0.3, 2*hx + 0.6); kd(sc.decks[0], "box", K3.post, 0, y + 4.85, 0, 2*hx + 0.6, 0.3, 2*hx + 0.6);
    sc.walls.forEach(function(w){ var n = FN[w.a1face]; clockFace(w, w.spawn.x + n[0]*w.half[0], cy, w.spawn.z + n[1]*w.half[2], n[0], n[1], 3.1); });
    y += 5.0;
    var sp = [[5.6, 1.3, K3.roof], [4.2, 1.3, K3.roofD], [2.5, 1.3, K3.bell], [1.6, 1.6, K3.roof]], top = [];
    sp.forEach(function(q, k){ var b = mem("g7uRoof", 0, y + q[1]/2, 0, q[0], q[1], q[0], 6, null, null, q[2]); top.push(b); y += q[1]; });
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(top[0], "cone", K3.roof, q[0]*(hx - 0.2), y - 5.5 + 0.85, q[1]*(hx - 0.2), 0.7, 1.7, 0.7); });
    kd(top[2], "lit", K3.bell, 0, top[2].spawn.y, 0, 1.6, 0.8, 1.6); kd(top[3], "cone", K3.roof, 0, y + 0.6, 0, 1.8, 1.2, 1.8); kd(top[3], "box", K3.ink, 0, y + 1.3, 0, 0.08, 1.6, 0.08);
    bgSet(nT, bg);
    return y;
  }
  // U-70 grounded tower: a stone plinth, a walled ground storey P.gh tall (corner posts P.pw, the door on z+), the tower over it.
  // The ground storey and the tower are ONE body group (bg0): it stands on its own posts, nothing rests loose.
  function clockTowerGround(P, n0, bg0, hx){
    var gh = P.gh || 5.0, ns = P.ns || 3;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hx + 1.6, "base", {anchor:true}); kd(base, "box", 0xD9D2C2, 0, 0.1, 0, 2*hx + 1.4, 0.2, 2*hx + 1.4);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hx, nx:2, nz:2, pw:P.pw || 0.9, mw:0.6, fl:0, MT:api.mat("wood"), deck:"mdW", skin:"wall", mat:"wood", wall:"wwall",
      split:[1, 1], dk:0.4, tp:K3.post, td:K3.postD, tw:K3.wall });
    g.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1];
      for(var c = 0; c < 7; c++) onF(w, "ibox", 0xE2DCCB, 0, -hh/2 + 0.35 + c*hh/7, L, 0.05, 0.08);
      if(w.a1face === "z+"){ onF(w, "box", K3.postD, 0, -hh*0.12, Math.min(L*0.5, 2.0), hh*0.72, 0.1); onF(w, "cyl", K3.postD, 0, hh*0.24, Math.min(L*0.5, 2.0), 0.12, Math.min(L*0.5, 2.0)); }
      else { var ww = Math.min(L*0.4, 1.3); onF(w, "box", K3.wall2, 0, hh*0.08, ww + 0.3, hh*0.5 + 0.3, 0.1); onF(w, "box", K3.glass, 0, hh*0.08, ww, hh*0.5, 0.12); } });
    g.piers.forEach(function(p){ kd(p, "box", 0x8E9299, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.4, 0.7, 2*p.half[2] + 0.4);                    // stone foot
      kd(p, "box", K3.post, p.spawn.x, p.spawn.y, p.spawn.z, 2*p.half[0] + 0.2, 2*p.half[1], 2*p.half[2] + 0.2); });                              // pilaster
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K3.wall2, 0, gh - 0.15, 0, 2*hx + 0.4, 0.3, 2*hx + 0.4); });
    clockUpper(gh, ns, hx, bg0);
    bgSet(n0, bg0);
    return { w:2*hx + 2, d:2*hx + 2 };
  }
  // A: the white hall, P.hx x P.hz, two 5 m storeys on dark posts every 7.65 m, a red hipped roof with two dormers
  V5_PARTS.g7uHall = function(P){
    var n0 = blocks.length, hx = P.hx || 8.0, hz = P.hz || 4.5;
    addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true});
    // 3 post lines (x -7.65 / 0 / 7.65): a post line at ±2.6 would stand 1.3 m behind the tower's back legs and die with their TNT
    var s1 = storey3(0, 5.0, hx, hz, 3, 2, 0, [2, 1], "wall"), s2 = storey3(5.0, 5.0, hx, hz, 3, 2, 1, [2, 1], "wall", 4);   // upper posts: wall TNT does not cut them
    [s1, s2].forEach(function(st){ st.piers.forEach(function(p){ kd(p, "box", K3.post, p.spawn.x, p.spawn.y, p.spawn.z, 2*p.half[0] + 0.16, 2*p.half[1], 2*p.half[2] + 0.16); }); });
    railRect(s1.decks, 0, hz + 0.45, 5.0, hx - 0.5, 0.4, 1.0, K3.post);   // the balcony rail along the front
    var y = 10.0, lv = [[2*hx + 1.2, 1.3, 2*hz + 0.8], [2*hx - 0.8, 1.3, 2*hz - 1.6], [2*hx - 2.6, 1.2, 2*hz - 3.8], [2*hx - 3.6, 1.2, 1.2]], r = [];
    lv.forEach(function(q){ r.push(mem("g7uRoof", 0, y + q[1]/2, 0, q[0], q[1], q[2], 2, null, null, K3.roofD)); y += q[1]; });
    [[0, 1], [0, -1]].forEach(function(q){ kq(r[1], "box", K3.roof, 0, 12.5, q[1]*(hz*0.55), 2*hx + 0.6, 0.24, hz*1.25, 0, -q[1]*0.82, 0); });
    [[1, 0], [-1, 0]].forEach(function(q){ kq(r[1], "box", K3.roof, q[0]*(hx - 1.4), 12.5, 0, 3.4, 0.24, 2*hz + 0.4, 0, 0, q[0]*0.82); });
    [-(hx - 2.7), hx - 2.7].forEach(function(x){ kd(r[0], "box", K3.wall, x, 12.0, hz - 0.5, 1.5, 1.6, 1.2); kd(r[0], "box", K3.glass, x, 12.0, hz + 0.12, 0.9, 1.0, 0.05); kd(r[0], "prism", K3.roof, x, 13.1, hz - 0.5, 1.4, 0.8, 1.7); });
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // B / C: a two-storey white wing, P.hx x P.hz, a red gable along z
  V5_PARTS.g7uWing = function(P){
    var n0 = blocks.length, hx = P.hx || 2.5, hz = P.hz || 3.5;
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    storey3(0, 4.5, hx, hz, 2, 2, 0, [1, 1], "wall", undefined, P.tw); storey3(4.5, 4.5, hx, hz, 2, 2, 1, [1, 1], "wall", 4, P.tw);   // P.tw (U-62 L7 sheds): wall colour, default white
    var r = gable(9.0, 2*hx + 1.0, 2*hz + 0.6, 4.0, 4, true, 2, K3.roof, K3.roofD);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U4 · Pile Light (slot 4, brick shown first): a white timber pile lighthouse on six splayed legs (hexagon, r 5.5 m at the foot), a
  // red watch room, a lantern; two brick houses either side. Lesson: "Two nearby legs topple the lighthouse." Spec: unity/levels-gd/U4 (PA1).
  // Members stay axis aligned (the web bonds touching boxes by their axis-aligned extents): a leg is two straight sections stepping in
  // at a transfer deck (r 5.5 -> 4.3 m); the splay and the X bracing are decor bars along the drawn lines.
  // ==================================================================================================================
  var K4 = { leg:0xEEF0F2, legD:0xC9CDD3, red:0xC63E30, redD:0xA5322A, dark:0x363A42, lamp:0xFFD060, brick:0xB84E38, brickD:0x9A3F2D, stone:0xD8D0C2, roof:0xA87648, roofD:0x8A5E36 };
  function hexAt(r, k){ var th = (30 + 60*k)*Math.PI/180; return [r*Math.cos(th), r*Math.sin(th)]; }
  // a cross-shaped deck reaching legs on a hexagon of radius r (vertices at 30 + 60k deg): a centre slab + front / back tongues
  function crossDeck(key, y, r, t, fl, col){ var a = hexAt(r, 0), w = 0.42, out = [];
    out.push(mem(key, 0, y + t/2, 0, 2*(a[0] + w), t, 2*(a[1] + w), fl, null, null, col));
    [-1, 1].forEach(function(s){ var z0 = a[1] + w + 0.01, z1 = r + w; out.push(mem(key, 0, y + t/2, s*(z0 + z1)/2, 1.4, t, z1 - z0, fl, null, null, col)); });
    return out; }
  V5_PARTS.g7uPileLight = function(P){
    var n0 = blocks.length, r0 = P.r0 || 5.5, r1 = P.r1 || 4.3, h0 = P.h0 || 9.25, h1 = P.h1 || 9.25, lw = 0.8, bg0 = P.bg0 || 91, k;
    if(P.ground) return pileLightGround(P, n0, bg0, lw);
    var base = addBlock(0, -0.25, 0, 2*r0 + 2.4, 0.5, 2*r0 + 2.4, "base", {anchor:true}); kd(base, "cyl", K4.stone, 0, 0.1, 0, 2*r0 + 2.2, 0.2, 2*r0 + 2.2);
    var lo = [], hi = [];
    for(k = 0; k < 6; k++){ var a = hexAt(r0, k), p = mem("wpost", a[0], h0/2, a[1], lw, h0, lw, 0, k, 0, K4.leg); p.a1x = a[0]; p.a1z = a[1]; lo.push(p);
      kd(p, "box", 0x8E9299, a[0], 0.35, a[1], lw + 0.5, 0.7, lw + 0.5); }
    var d1 = crossDeck("mdW", h0, r0, 0.5, 1, K4.legD);
    for(k = 0; k < 6; k++){ var b = hexAt(r1, k); hi.push(mem("wpost", b[0], h0 + 0.5 + h1/2, b[1], lw*0.9, h1, lw*0.9, 2, k, 1, K4.leg)); }
    var y = h0 + 0.5 + h1, d2 = crossDeck("mdW", y, r1, 0.5, 3, K4.legD);
    d1.concat(d2).forEach(function(d){ d.hp = d.hp0 = d.hp*4; }); hi.forEach(function(q){ q.hp = q.hp0 = q.hp*3; });
    // decor: the splayed leg line (foot r0 -> top 3.0 m), hexagon ring girts at each quarter, X braces in every face
    var top = y + 0.5, rt = 3.0;
    for(k = 0; k < 6; k++){ var f = hexAt(r0, k), t = hexAt(rt, k); bar(lo[k], K4.leg, f[0], 0.2, f[1], (f[0] + t[0])/2, top/2, (f[1] + t[1])/2, 0.5); bar(hi[k], K4.leg, (f[0] + t[0])/2, top/2, (f[1] + t[1])/2, t[0], top, t[1], 0.46); }
    [0.25, 0.5, 0.75, 1].forEach(function(q){ var yy = top*q, rr = r0 + (rt - r0)*q, host = q <= 0.5 ? lo : hi;
      for(k = 0; k < 6; k++){ var a = hexAt(rr, k), b = hexAt(rr, (k + 1) % 6); bar(host[k], K4.legD, a[0], yy, a[1], b[0], yy, b[1], 0.26);
        if(q < 1){ var rn = r0 + (rt - r0)*(q + 0.25), c = hexAt(rn, k), d = hexAt(rn, (k + 1) % 6), y2 = top*(q + 0.25);
          bar(host[k], K4.legD, a[0], yy, a[1], d[0], y2, d[1], 0.18); bar(host[k], K4.legD, b[0], yy, b[1], c[0], y2, c[1], 0.18); } } });
    bgSet(n0, bg0);
    pileTop(top, d2, bg0 + 1, 3.7);
    return { w:2*r0 + 2, d:2*r0 + 2 };
  };
  // U-70 grounded Pile Light (Khai 18/12 14:4x, L3+ on the ground): no tall leg gate; the lighthouse stands on a walled keeper's storey
  // (white clapboard, 4 corner posts P.pw, P.gh tall, door on z+) on a stone plinth, the upper six legs (r P.r1) on its deck, then the
  // watch room. The keeper's storey + upper legs are one body group (bg0); the base rule acts on its 4 corner posts (floor 0).
  function pileLightGround(P, n0, bg0, lw){
    var gh = P.gh || 5.0, hx = P.ghx || 4.0, r1 = P.r1 || 3.6, h1 = P.h1 || 9.25, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hx + 1.6, "base", {anchor:true}); kd(base, "box", K4.stone, 0, 0.1, 0, 2*hx + 1.4, 0.2, 2*hx + 1.4);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hx, nx:2, nz:2, pw:P.pw || 0.9, mw:0.6, fl:0, MT:api.mat("wood"), deck:"mdW", skin:"wall", mat:"wood", wall:"wwall",
      split:[1, 1], dk:0.4, tp:K4.legD, td:K4.legD, tw:K4.leg });
    g.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1];
      for(var c = 0; c < 7; c++) onF(w, "ibox", K4.legD, 0, -hh/2 + 0.35 + c*hh/7, L, 0.05, 0.08);                                         // clapboard lines
      if(w.a1face === "z+"){ onF(w, "box", K4.red, 0, -hh*0.12, Math.min(L*0.4, 1.8), hh*0.72, 0.1); }                                    // the red door
      else { var ww = Math.min(L*0.4, 1.3); onF(w, "box", K4.dark, 0, hh*0.08, ww + 0.3, hh*0.5 + 0.3, 0.1); onF(w, "lit", K4.lamp, 0, hh*0.08, ww, hh*0.5, 0.12); } });
    g.piers.forEach(function(p){ kd(p, "box", 0x8E9299, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.4, 0.7, 2*p.half[2] + 0.4); });           // stone foot
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K4.red, 0, gh - 0.15, 0, 2*hx + 0.4, 0.3, 2*hx + 0.4); });             // red band
    var hi = [];
    for(k = 0; k < 6; k++){ var b = hexAt(r1, k); hi.push(mem("wpost", b[0], gh + h1/2, b[1], lw*0.9, h1, lw*0.9, 1, k, 1, K4.leg)); }
    hi.forEach(function(q){ q.hp = q.hp0 = q.hp*3; });
    var y = gh + h1, d2 = crossDeck("mdW", y, r1, 0.5, 2, K4.legD); d2.forEach(function(d){ d.hp = d.hp0 = d.hp*4; });
    // decor: the legs lean in (foot r1 -> top 2.6 m), ring girts at each third, X braces in every face
    var top = y + 0.5, rt = 2.6;
    for(k = 0; k < 6; k++){ var f = hexAt(r1, k), t = hexAt(rt, k); bar(hi[k], K4.leg, f[0], gh, f[1], t[0], top, t[1], 0.46); }
    [1/3, 2/3, 1].forEach(function(q){ var yy = gh + (top - gh)*q, rr = r1 + (rt - r1)*q;
      for(k = 0; k < 6; k++){ var a = hexAt(rr, k), b = hexAt(rr, (k + 1) % 6); bar(hi[k], K4.legD, a[0], yy, a[1], b[0], yy, b[1], 0.26);
        var y0 = gh + (top - gh)*(q - 1/3), r0 = r1 + (rt - r1)*(q - 1/3), c = hexAt(r0, k), d = hexAt(r0, (k + 1) % 6);
        bar(hi[k], K4.legD, c[0], y0, c[1], b[0], yy, b[1], 0.18); bar(hi[k], K4.legD, d[0], y0, d[1], a[0], yy, a[1], 0.18); } });
    bgSet(n0, bg0);
    pileTop(top, d2, bg0 + 1, r1 - 0.6);
    return { w:2*hx + 2, d:2*hx + 2 };
  }
  // the watch room (red, hp x8: TNT on it blows panels), the gallery, the lantern, the black cap, from height top (body group bg)
  function pileTop(top, d2, bg, rr){
    var y, nT = blocks.length, room = H.boxSt({ y0:top, h:4.5, hx:2.9, hz:2.9, nx:2, nz:2, pw:0.6, mw:0.5, fl:4, MT:api.mat("wood"), deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.4, tp:K4.redD, td:K4.dark, tw:K4.red });
    room.piers.forEach(function(q){ q.hp = q.hp0 = q.hp*8; }); room.decks.forEach(function(q){ q.hp = q.hp0 = q.hp*4; });
    room.walls.forEach(function(w, i){ onF(w, "box", K4.dark, 0, 0.2, 1.0, 1.4, 0.08); onF(w, "lit", K4.lamp, 0, 0.2, 0.7, 1.0, 0.1); });
    railRect(d2, 0, 0, top, rr, rr, 0.7, K4.leg);
    y = top + 4.5;
    var gal = mem("mdW", 0, y + 0.2, 0, 6.0, 0.4, 6.0, 5, null, null, K4.dark); railRect([gal], 0, 0, y + 0.4, 2.9, 2.9, 0.6, K4.dark);
    y += 0.4;
    var lan = mem("glass", 0, y + 1.7, 0, 3.4, 3.4, 3.4, 5, null, null, K4.lamp); kd(lan, "lit", K4.lamp, 0, y + 1.7, 0, 2.6, 2.6, 2.6);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(lan, "box", K4.dark, q[0]*1.65, y + 1.7, q[1]*1.65, 0.16, 3.4, 0.16); });
    y += 3.4;
    var cap = mem("g7uRoof", 0, y + 0.5, 0, 4.2, 1.0, 4.2, 6, null, null, K4.dark), cap2 = mem("g7uRoof", 0, y + 1.0 + 0.6, 0, 2.2, 1.2, 2.2, 6, null, null, K4.dark);
    kd(cap2, "cone", K4.dark, 0, y + 2.8, 0, 2.4, 1.4, 2.4); kd(cap2, "sph", K4.dark, 0, y + 3.8, 0, 0.7, 0.7, 0.7);
    bgSet(nT, bg);
  }
  // B / C: a two-storey brick house (piers bk, panels bkw, decks mdB), a timber gable along x; P.chimney = x of a brick chimney (decor) through the roof
  // U-62 (L6 Leaning Bell): P.fh storey height (default 5.0), P.ns storeys (default 2), P.awn = striped shop awning colour on the z+ ground wall
  // U-83 L19 (warehouses, P.brittle): the same brick with shatter 3.5 (8): a crushed house breaks into many flying pieces (frags)
  MEMBERS.g7uGwPier = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { shatter:3.5 }); MATS.g7uGwPier = MATS.bk || MATS.concrete;
  MEMBERS.g7uGwWall = Object.assign({}, MEMBERS.bkw || MEMBERS.bk || MEMBERS.wwall, { shatter:3.5 }); MATS.g7uGwWall = MATS.bkw || MATS.bk || MATS.concrete;
  // U-206 (Khai 22/12 22h, L12 Tiered Pagoda): P.pg = the house dressed as a small pagoda-style hall to match the pagoda P (same
  // palette as K12): red lacquer posts over the piers, latticed timber doors / windows on the walls, a skirt roof + balcony rail
  // between the storeys, and a two-tier curved tiled roof on top. DECOR ONLY: the members are the same as the plain house (same
  // boxSt storeys, the same 4 gable slabs with the same size / density / floor), only the gable slabs are hidden (g7uShinPg = g7uShin
  // + hide) so the stepped slabs do not show under the curved roof. Mass, bonds, hp, layout: unchanged (difficulty unchanged).
  var KPG = { wall:0xEAE2D0, post:0x9A2E24, postD:0x6E1F1A, roof:0xA6342C, roofD:0x7E2620, wood:0x8C532B, woodD:0x5C3A22, shade:0x3A2A22,
    stone:0xBDB5A6, gold:0xC49A3E };
  MEMBERS.g7uShinPg = Object.assign({}, MEMBERS.g7uShin, { hide:true }); MATS.g7uShinPg = MATS.g7uShin;
  // one storey of a P.pg house (st = its boxSt record, bottom at y, fh high); skirt = a skirt roof + rail on its top (not the top storey)
  function pgStorey(st, f, y, fh, hx, hz, skirt){
    st.piers.forEach(function(q){ var sx = 2*q.half[0], sz = 2*q.half[2];
      kd(q, "box", KPG.post, q.spawn.x, y + fh/2, q.spawn.z, sx + 0.14, fh - 0.06, sz + 0.14);                                   // red lacquer post
      if(f === 0) kd(q, "box", KPG.stone, q.spawn.x, 0.35, q.spawn.z, sx + 0.4, 0.7, sz + 0.4);                                  // stone plinth
      kd(q, "box", KPG.woodD, q.spawn.x, y + fh - 0.7, q.spawn.z, sx + 0.3, 0.4, sz + 0.3); });                                  // bracket block
    st.walls.forEach(function(w){ var hgt = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), door = f === 0 && w.a1face === "z+";
      var dw = Math.min(L*0.6, door ? 2.2 : 1.8), dh = hgt*(door ? 0.62 : 0.42), dv = door ? -hgt*0.17 : hgt*0.06;
      onF(w, "box", KPG.woodD, 0, dv, dw + 0.3, dh + 0.3, 0.08);                                                                   // frame
      onF(w, "box", door ? KPG.shade : KPG.wood, 0, dv, dw, dh, 0.1);
      for(var b = -2; b <= 2; b++) onF(w, "ibox", KPG.woodD, b*dw*0.2, dv, 0.06, dh, 0.14);                                       // lattice
      onF(w, "box", KPG.woodD, 0, dv, dw, 0.06, 0.14);
      onF(w, "box", KPG.woodD, 0, hgt*0.42, L, 0.3, 0.12);                                                                        // head beam
      onF(w, "box", KPG.stone, 0, -hgt*0.46, L, 0.24, 0.1); });                                                                   // sill
    if(!skirt) return;
    var hs = st.decks.length ? st.decks : st.piers;
    roofC(hs, 0, 0, y + fh - 0.3, hx, hz, 0.9, 0.8, KPG.roof, KPG.roofD);                                                         // skirt roof
    railRect(hs, 0, 0, y + fh + 0.5, hx + 0.3, hz + 0.3, 0.9, KPG.woodD);                                                         // balcony rail
  }
  // the roof of a P.pg house on its hidden gable slabs r (r[0] lowest, the top of the walls at y): a wide curved lower roof, a small
  // plastered clerestory with red corner posts, a curved upper roof with a ridge, upturned ridge ends and gold finials
  function pgRoof(r, y, hx, hz){
    var n = r.length, r1 = r[Math.min(1, n - 1)], r2 = r[Math.min(2, n - 1)], rt = r[n - 1], lx = hx - 0.5, lz = hz*0.36, cx = hx - 0.5, cz = hz*0.7;
    kd(r[0], "box", KPG.roofD, 0, y + 0.12, 0, 2*hx + 0.2, 0.24, 2*hz + 0.2);
    roofC([r[0]], 0, 0, y, hx, hz, 1.2, 1.3, KPG.roof, KPG.roofD);                                                               // lower roof
    kd(r1, "box", KPG.wall, 0, y + 2.0, 0, 2*cx, 2.0, 2*cz);                                                                     // clerestory
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(r1, "icyl", KPG.post, q[0]*cx, y + 2.0, q[1]*cz, 0.4, 2.0, 0.4); });
    [1, -1].forEach(function(s){ kd(r1, "box", KPG.shade, 0, y + 2.0, s*(cz + 0.03), 2*cx - 1.6, 0.8, 0.06);
      for(var b = -4; b <= 4; b++) kd(r1, "ibox", KPG.woodD, b*(cx - 0.8)/4.5, y + 2.0, s*(cz + 0.07), 0.08, 0.8, 0.05); });
    kd(r2, "box", KPG.roofD, 0, y + 3.15, 0, 2*lx + 0.2, 0.3, 2*lz + 0.2);
    roofC([r2], 0, 0, y + 3.0, lx, lz, 0.9, 1.1, KPG.roof, KPG.roofD);                                                            // upper roof
    kd(rt, "box", KPG.roof, 0, y + 4.15, 0, 2*lx - 0.4, 0.5, 2*lz);                                                              // ridge
    kd(rt, "box", KPG.roofD, 0, y + 4.45, 0, 2*lx - 0.2, 0.14, 0.5);
    [1, -1].forEach(function(s){ bar(rt, KPG.roofD, s*(lx - 1.0), y + 4.3, 0, s*(lx - 0.1), y + 4.95, 0, 0.3);                    // upturned ends
      kd(rt, "sph", KPG.gold, s*(lx - 0.1), y + 5.05, 0, 0.36, 0.36, 0.36); });
    kd(rt, "icyl", KPG.gold, 0, y + 4.75, 0, 0.5, 0.3, 0.5); kd(rt, "sph", KPG.gold, 0, y + 5.1, 0, 0.5, 0.5, 0.5);
  }
  V5_PARTS.g7uBrickHouse = function(P){
    var n0 = blocks.length, hx = P.hx || 3.5, hz = P.hz || 4.0, y = 0, fh = P.fh || 5.0, ns = P.ns || 2;
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    // U-200 (L39): P.gn = piers per side on the ground storey only (3: a mid pier on every face, so a TNT on a wall's middle hits a pier)
    // U-83 (L12): P.open = an open ground storey (4 piers, no panels: a bell pavilion), P.bell = a bronze bell (decor) under its deck,
    // P.rc / P.rcD = roof colours, P.tw = wall colour (defaults = the old house)
    var sts = [];
    for(var f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:(f === 0 && P.gn) || P.nx || 2, nz:(f === 0 && P.gn) || P.nz || 2, pw:P.pw || 0.9, mw:0.7, fl:f, split:P.split, MT:P.brittle ? Object.assign({}, api.mat("brick"), { pier:"g7uGwPier" }) : api.mat("brick"), deck:"mdB", skin:(P.open && f === 0) ? "open" : "wall", mat:"brick", wall:P.brittle ? "g7uGwWall" : "bkw", dk:0.4, tp:P.tp || K4.brickD, td:P.tp || K4.brickD, tw:P.tw || K4.brick });
      if(P.bell && f === 0 && st.decks.length){ var dk0 = st.decks[0];
        kd(dk0, "icyl", 0x5C3A22, 0, y + fh - 0.9, 0, 0.3, 1.0, 0.3); kd(dk0, "cone", 0x8C6A30, 0, y + fh - 2.2, 0, 2.0, 2.0, 2.0);
        kd(dk0, "icyl", 0xC49A3E, 0, y + fh - 3.25, 0, 2.2, 0.2, 2.2); }
      if(P.pg){ pgStorey(st, f, y, fh, hx, hz, f < ns - 1); sts.push(st); y += fh; continue; }   // U-206 L12: a pagoda-style hall (decor only)
      var nq = Math.max(4, Math.round(fh/1.25));
      if(P.glz){ glzF(st, P); sts.push(st); y += fh; continue; }   // U-83 L27: a glass hall (concrete frame, glass panes, decor)
      st.piers.forEach(function(q){ for(var c = 0; c < nq; c++) kd(q, "ibox", K4.stone, q.spawn.x, y + 0.6 + c*(fh - 0.2)/nq, q.spawn.z, 2*q.half[0] + 0.1, 0.5, 2*q.half[2] + 0.1); });   // stone quoins
      st.walls.forEach(function(w){ onF(w, "box", K4.stone, 0, 0.5, 1.3, 1.9, 0.08); onF(w, "box", 0x6C97AE, 0, 0.5, 1.0, 1.6, 0.1); onF(w, "cyl", K4.stone, 0, 1.45, 1.3, 0.1, 1.3);
        if(P.awn && f === 0 && w.a1face === "z+"){ var L = 2*Math.max(w.half[0], w.half[2]);   // the shop front: a striped awning over the window
          for(var s = 0; s < 5; s++) kq(w, "box", s % 2 ? 0xF5F0E4 : P.awn, w.spawn.x + (s - 2)*L/5, w.spawn.y + 1.75, w.spawn.z + w.half[2] + 0.55, L/5, 0.12, 1.2, -0.35, 0, 0); }
        // U-236 L46: P.awnX = the same awning on the x+ ground walls too (decor only; unset = z+ only, as L6-L10 / L39)
        if(P.awn && P.awnX && f === 0 && w.a1face === "x+"){ var LX = 2*Math.max(w.half[0], w.half[2]);
          for(var sx = 0; sx < 5; sx++) kq(w, "box", sx % 2 ? 0xF5F0E4 : P.awn, w.spawn.x + w.half[0] + 0.55, w.spawn.y + 1.75, w.spawn.z + (sx - 2)*LX/5, 1.2, 0.12, LX/5, 0, 0, 0.35); } });
      sts.push(st); y += fh; }
    // U-83 L20 (nave, P.nave): the ridge runs along z (P.rh high), and flying buttresses (decor) down both x sides: a cream stone
    // buttress pier on the ground storey, a pinnacle on it, an arch bar up to the top storey's wall (they fall with the walls they ride)
    // U-83 L23 (shop blocks, P.flat): a flat roof (decor on the top decks: slab, parapet, two plant boxes) instead of the gable members
    // U-83 L25 (tram shed Y, P.saw = number of teeth): a roof slab and P.saw sawtooth ridges along x (decor prisms, dark red roofing)
    // each with a sky-blue glazed face toward +z, over the top decks; arched tram doors (dark, decor) on the z+ / x+ ground walls
    if(P.saw){ var sd = sts[ns - 1].decks, sp0 = H.near(sd, 0, 0), ht = P.sawH || 3.6, pz = 2*hz/P.saw;
      kd(sp0, "box", K25.brickD, 0, y + 0.15, 0, 2*hx + 0.5, 0.3, 2*hz + 0.5);
      for(var t = 0; t < P.saw; t++){ var rz = -hz + (t + 0.5)*pz, sh2 = H.near(sd, 0, rz);
        kq(sh2, "prism", t % 2 ? K25.brickD : 0x7A2E20, 0, y + 0.3 + ht/2, rz, 2*hx + 0.3, ht, pz, 0, 0, 0);
        kd(sh2, "box", K25.roofG, 0, y + 0.3 + ht*0.45, rz + pz/2 - 0.08, 2*hx - 0.4, ht*0.7, 0.08); }
      sts[0].walls.forEach(function(w){ if(w.a1face !== "z+" && w.a1face !== "x+") return; var hh = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), dw = Math.min(4.2, L*0.4);
        onF(w, "box", 0x2B2B30, 0, -hh*0.12, dw, hh*0.76, 0.12); onF(w, "cyl", K25.stone, 0, hh*0.26, dw + 0.4, 0.14, dw + 0.4); });
      if(P.bg) bgSet(n0, P.bg); drums(P);
      return { w:2*hx + 2, d:2*hz + 2 }; }
    if(P.flat){ var td = sts[ns - 1].decks, pc = P.pc || K4.stone, tp = H.near(td, 0, 0);
      kd(tp, "box", pc, 0, y + 0.15, 0, 2*hx + 0.5, 0.3, 2*hz + 0.5);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0]; kd(H.near(td, q[0]*hx, q[1]*hz), "box", pc, q[0]*(hx + 0.1), y + 0.7, q[1]*(hz + 0.1), X ? 0.3 : 2*hx + 0.5, 0.8, X ? 2*hz + 0.5 : 0.3); });
      if(P.wtk) wtkTop(td, y, P.wtk);   // U-83 L28 (water tower WT): a round tank on legs on the roof (decor)
      drums(P);
      if(P.cont) contStack(td, y, P);   // U-83 L26 (container warehouses K1 / K2): stacked containers instead of the plant boxes
      else if(!P.wtk){ kd(H.near(td, -hx*0.4, -hz*0.3), "box", 0x9CA3AF, -hx*0.4, y + 0.9, -hz*0.3, 2.2, 1.2, 1.6); kd(H.near(td, hx*0.35, -hz*0.4), "box", 0x9CA3AF, hx*0.35, y + 0.7, -hz*0.4, 1.4, 0.8, 1.4); }
      if(P.bg) bgSet(n0, P.bg);
      return { w:2*hx + 2, d:2*hz + 2 }; }
    if(P.pg){ var rp = gable(y, 2*hx, 2*hz, P.rh || 5.0, 4, false, 2, KPG.roof, KPG.roofD, "g7uShinPg", true); pgRoof(rp, y, hx, hz);
      if(P.bg) bgSet(n0, P.bg);
      return { w:2*hx + 2, d:2*hz + 2 }; }
    var r = gable(y, 2*hx, 2*hz, P.rh || 5.0, 4, !!P.nave, 2, P.rc || K4.roof, P.rcD || K4.roofD);   // the members stop at the walls (pad corner <= 17.7 m); the shingle planes overhang as decor
    if(P.nave){ var nb = Math.max(2, Math.round(2*hz/4)), bh = y*0.55, bo = 1.7;
      [1, -1].forEach(function(e){ for(var b = 0; b < nb; b++){ var bz = -hz + 2*hz*(b + 0.5)/nb, bx = e*(hx + bo);
        var h0 = H.near(sts[0].piers, e*hx, bz), h1 = H.near(sts[sts.length - 1].piers, e*hx, bz);
        kd(h0, "box", 0xD2C6AE, bx, bh/2, bz, 1.0, bh, 1.3); kd(h0, "box", 0xE4DAC6, bx, bh*0.33, bz, 1.25, 0.35, 1.55);
        kd(h0, "cone", 0x4A586A, bx, bh + 1.1, bz, 0.9, 2.2, 0.9);                                                                                  // pinnacle
        bar(h1, 0xE4DAC6, bx, bh - 0.4, bz, e*(hx + 0.12), y - 1.4, bz, 0.4); } }); }                                                           // flying arch
    // the brick chimney (to 19 m) is decor riding the roof: as a ground member it stood alone after the house fell (and held 1/4 of its mass)
    if(P.chimney){ var cx = P.chimney, cz = -hz*0.45; kd(r[1], "box", K4.brickD, cx, y + 4.0, cz, 1.5, 8.0, 1.5); kd(r[1], "box", K4.stone, cx, y + 8.3, cz, 1.8, 0.6, 1.8); kd(r[1], "box", K4.dark, cx, y + 8.62, cz, 1.0, 0.05, 1.0); }
    // U-83 L17 (malt house): P.vents = x of conical malt-kiln vents on the ridge (decor riding the roof: a brick drum, a slate cone, a cap)
    if(P.vents) P.vents.forEach(function(vx){ kd(r[1], "cyl", K4.brickD, vx, y + 4.6, 0, 2.0, 1.6, 2.0); kd(r[1], "cone", P.rcD || K4.roofD, vx, y + 6.4, 0, 2.6, 2.0, 2.6);
      kd(r[1], "box", 0x5E9E8A, vx, y + 7.6, 0, 0.9, 0.5, 0.9); kd(r[1], "cone", 0x4E8A76, vx, y + 8.1, 0, 1.2, 0.6, 1.2); });
    if(P.bg) bgSet(n0, P.bg);
    drums(P);   // U-83 L25 (rail house R): red drums by a pier (none unless P.drums)
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U5 · Octagon Farm (slot 5): an octagonal barn (brick base, red timber upper, grey roof, white cupola) and four stave silos on legs
  // on an arc in front of it, each turned to face the barn. Lesson: "Each silo needs two legs on one side." Spec: unity/levels-gd/U5 (PA2).
  // Members stay axis aligned: a silo's legs stand at their turned positions, the deck on them is their bounding box, the round staved
  // body is a hidden square core (inside the circle) wearing a decor cylinder; the barn's four diagonal walls are decor.
  // ==================================================================================================================
  var K5 = { brick:0xB84E38, brickD:0x9A3F2D, stone:0xDDD4C4, red:0xBA342C, trim:0xF5F0E4, roof:0x5F6770, roofD:0x666E78, siloW:0xB57F4D, siloF:0xD9B079, leg:0x6A3626, gal:0x8A5B36, band:0x363A42, gold:0xE5B234 };
  var CORE_D = 0.7;   // the staved body is a hollow drum: a hidden core at 0.7 of a timber wall (heavy enough to break the barn it lands on)
  MEMBERS.g7uCore = Object.assign({}, MEMBERS.mdW || MEMBERS.wwall, { density:+(MEMBERS.wwall && MEMBERS.wwall.density ? MEMBERS.wwall.density*CORE_D : 400), hide:true });
  MATS.g7uCore = MATS.mdW || MATS.wwall || MATS.concrete;
  var ROOF_D = 0.4;   // the barn's stacked roof slabs stand for a hollow timber cone
  MEMBERS.g7uRoofH = Object.assign({}, MEMBERS.g7uRoof, { hide:true, density:(MEMBERS.g7uRoof.density || 600)*ROOF_D }); MATS.g7uRoofH = MATS.g7uRoof;
  // P.phi (deg, from +z: the outward axis), P.lg = [in-out, across] leg spacing, P.D body diameter, P.h total height, P.col staves
  V5_PARTS.g7uStaveSilo = function(P){
    var n0 = blocks.length, a = (P.phi || 0)*Math.PI/180, lg = P.lg || [5.5, 5.5], D = P.D || 5.0, Ht = P.h || 30, lh = 6.0, lw = 0.8, bg0 = P.bg0 || 101, col = P.col || K5.siloW;
    var ux = Math.sin(a), uz = Math.cos(a), vx = Math.cos(a), vz = -Math.sin(a), legs = [], x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9;
    [-1, 1].forEach(function(i){ [-1, 1].forEach(function(j){ var x = i*lg[0]/2*ux + j*lg[1]/2*vx, z = i*lg[0]/2*uz + j*lg[1]/2*vz;
      var p = mem("wpost", x, lh/2, z, lw, lh, lw, 0, i > 0 ? 1 : 0, j > 0 ? 1 : 0, K5.leg); p.a1x = x; p.a1z = z; p.u42in = i < 0; legs.push(p);
      x0 = Math.min(x0, x - lw/2); x1 = Math.max(x1, x + lw/2); z0 = Math.min(z0, z - lw/2); z1 = Math.max(z1, z + lw/2); }); });
    var base = addBlock(0, -0.25, 0, x1 - x0 + 1.2, 0.5, z1 - z0 + 1.2, "base", {anchor:true});
    legs.forEach(function(p){ kd(p, "box", 0x8E9299, p.spawn.x, 0.3, p.spawn.z, lw + 0.4, 0.6, lw + 0.4); });
    // X braces (decor) on the four leg faces
    for(var k = 0; k < 4; k++){ var q0 = legs[[0, 1, 3, 2][k]], q1 = legs[[1, 3, 2, 0][k]];
      bar(q0, K5.leg, q0.spawn.x, 0.6, q0.spawn.z, q1.spawn.x, lh - 0.4, q1.spawn.z, 0.22); bar(q1, K5.leg, q1.spawn.x, 0.6, q1.spawn.z, q0.spawn.x, lh - 0.4, q0.spawn.z, 0.22); }
    // floor 0 (not 1): the deck must be the BASE group's deck (v15-base setup: floor === f0), so the tip `shove` pushes it and the
    // "no stubs" check sees it; on floor 1 the group had no deck: on PhysX the two hinge legs + deck stood as a rigid frame for the
    // whole hold and the silo then dropped straight down when "no stubs" took every leg (Unity 18/12: F/G sank, barn stood)
    var deck = mem("mdW", (x0 + x1)/2, lh + 0.25, (z0 + z1)/2, x1 - x0, 0.5, z1 - z0, 0, null, null, K5.gal); deck.hp = deck.hp0 = deck.hp*4;
    kd(deck, "cyl", K5.gal, 0, lh + 0.25, 0, D + 1.0, 0.5, D + 1.0);
    bgSet(n0, bg0);
    // the body: 3 hidden core sections (they break where the dark bands are), the staved cylinder + bands + gallery + roof as decor
    var nT = blocks.length, y = lh + 0.5, gH = 2.4, rH = Math.max(2.6, Ht*0.12), bH = Ht - y - gH - rH, s = D/Math.SQRT2 - 0.05, secs = [];
    for(k = 0; k < 3; k++){ var c = mem("g7uCore", 0, y + bH/6, 0, s, bH/3 - 0.02, s, 2 + k, null, null, col); c.hp = c.hp0 = c.hp*8; secs.push(c);
      kd(c, "icyl", col, 0, y + bH/6, 0, D, bH/3, D);
      for(var t = 0; t < 8; t++){ var an = t*Math.PI/4 + Math.PI/8; kd(c, "ibox", K5.gal, Math.sin(an)*D*0.5, y + bH/6, Math.cos(an)*D*0.5, 0.08, bH/3 - 0.1, 0.08); }   // stave seams
      y += bH/3; if(k < 2) kd(c, "icyl", K5.band, 0, y - 0.1, 0, D + 0.35, 0.7, D + 0.35); }
    var gal = mem("g7uCore", 0, y + gH/2, 0, s, gH, s, 5, null, null, K5.trim); gal.hp = gal.hp0 = gal.hp*8;
    kd(gal, "icyl", K5.gal, 0, y + 0.15, 0, D + 0.9, 0.3, D + 0.9); kd(gal, "icyl", K5.trim, 0, y + gH/2, 0, D + 0.3, gH - 0.3, D + 0.3); kd(gal, "icyl", K5.gal, 0, y + gH - 0.15, 0, D + 0.9, 0.3, D + 0.9);
    for(t = 0; t < 8; t++){ var an2 = t*Math.PI/4; kd(gal, "ibox", K5.gal, Math.sin(an2)*(D/2 + 0.16), y + gH/2, Math.cos(an2)*(D/2 + 0.16), 0.5, gH - 0.6, 0.5); }
    y += gH;
    var cap = mem("g7uCore", 0, y + rH*0.3, 0, s*0.8, rH*0.6, s*0.8, 6, null, null, K5.roof); cap.hp = cap.hp0 = cap.hp*8;
    kd(cap, "cone", K5.roof, 0, y + rH*0.3, 0, D + 1.1, rH*0.6, D + 1.1); kd(cap, "cone", K5.roofD, 0, y + rH*0.3, 0, D + 1.1, rH*0.6, D + 1.1, 0, Math.PI/4, 0);
    kd(cap, "cone", K5.roof, 0, y + rH*0.75, 0, 2.6, rH*0.5, 2.6); kd(cap, "sph", K5.gold, 0, y + rH + 0.2, 0, 0.5, 0.5, 0.5);
    bgSet(nT, bg0 + 1);
    return { w:x1 - x0 + 1, d:z1 - z0 + 1 };
  };
  // A: the octagonal barn, circumradius P.r (flats on the axes). 8 corner piers per storey; the 4 axis walls are members, the 4 diagonal
  // walls decor; a plus-shaped deck per storey (it reaches every pier); stacked roof slabs + an 8-sided decor roof; a white cupola.
  V5_PARTS.g7uOctoBarn = function(P){
    var n0 = blocks.length, R = P.r || 6.0, y = 0, pw = 0.9, i;
    var V = []; for(i = 0; i < 8; i++){ var an = (22.5 + 45*i)*Math.PI/180; V.push([R*Math.cos(an), R*Math.sin(an)]); }
    var f = V[0][0], g = V[0][1];   // flat half-width f (5.54), half edge g (2.30)
    addBlock(0, -0.25, 0, 2*R + 0.6, 0.5, 2*R + 0.6, "base", {anchor:true});
    function level(y0, h, fl, pk, wk, dk, tw, tp){
      var pr = V.map(function(v){ var p = mem(pk, v[0]*(1 - pw/(2*R)), y0 + (h - 0.4)/2, v[1]*(1 - pw/(2*R)), pw, h - 0.4, pw, fl, null, null, tp); p.a1x = p.spawn.x; p.a1z = p.spawn.z; return p; });
      var ws = [];
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0], len = 2*(g*(1 - pw/(2*R)) - pw/2) - 0.06;   // between the corner piers' inner faces
        var w = mem(wk, q[0]*(f - 0.15 - pw*0.05), y0 + (h - 0.45)/2, q[1]*(f - 0.15 - pw*0.05), X ? 0.26 : len, h - 0.45, X ? len : 0.26, fl, null, null, tw); w.a1face = (X ? "x" : "z") + (q[0] + q[1] > 0 ? "+" : "-"); ws.push(w); });
      for(i = 0; i < 8; i += 2){ var A = V[i], B = V[(i + 1) % 8], mx = (A[0] + B[0])/2, mz = (A[1] + B[1])/2, ln = Math.hypot(B[0] - A[0], B[1] - A[1]) - pw;   // diagonal walls (decor)
        if(Math.abs(mx) > 0.5 && Math.abs(mz) > 0.5) kd(H.near(pr, mx, mz), "box", tw, mx*0.97, y0 + (h - 0.45)/2, mz*0.97, ln, h - 0.45, 0.24, 0, -Math.atan2(B[1] - A[1], B[0] - A[0]), 0); }
      for(i = 1; i < 8; i += 2){ var A2 = V[i], B2 = V[(i + 1) % 8], mx2 = (A2[0] + B2[0])/2, mz2 = (A2[1] + B2[1])/2, ln2 = Math.hypot(B2[0] - A2[0], B2[1] - A2[1]) - pw;
        if(Math.abs(mx2) > 0.5 && Math.abs(mz2) > 0.5) kd(H.near(pr, mx2, mz2), "box", tw, mx2*0.97, y0 + (h - 0.45)/2, mz2*0.97, ln2, h - 0.45, 0.24, 0, -Math.atan2(B2[1] - A2[1], B2[0] - A2[0]), 0); }
      var t = 0.4, yd = y0 + h - t/2, gg = g + pw/2 + 0.02, ds = [];
      ds.push(mem(dk, 0, yd, 0, 2*gg, t, 2*(f + 0.05), fl, null, null, K5.brickD));
      [-1, 1].forEach(function(sg){ var a0 = gg + 0.01, a1 = f + 0.05; ds.push(mem(dk, sg*(a0 + a1)/2, yd, 0, a1 - a0, t, 2*gg, fl, null, null, K5.brickD)); });
      return { piers:pr, walls:ws, decks:ds };
    }
    var L0 = level(0, 5.3, 0, "bk", "bkw", "mdB", K5.brick, K5.brickD);
    L0.walls.forEach(function(w){ onF(w, "box", K5.stone, 0, -0.3, 2.2, 3.2, 0.08); onF(w, "box", K5.red, 0, -0.5, 1.8, 2.8, 0.1); onF(w, "cyl", K5.stone, 0, 1.25, 2.2, 0.1, 2.2); });
    kd(L0.decks[0], "cyl", K5.stone, 0, 5.15, 0, 2*R + 0.5, 0.3, 2*R + 0.5);
    var L1 = level(5.3, 4.7, 1, "wpost", "wwall", "mdW", K5.red, K5.trim);
    L1.piers.forEach(function(p){ kd(p, "box", K5.trim, p.spawn.x, p.spawn.y, p.spawn.z, pw + 0.12, 4.3, pw + 0.12); });
    L1.walls.forEach(function(w){ onF(w, "box", K5.trim, 0, 0.3, 1.4, 1.9, 0.08); onF(w, "box", 0x6C97AE, 0, 0.3, 1.1, 1.6, 0.1); });
    y = 10.0;
    var rs = [[2*f + 0.8, 1.4], [2*f - 1.6, 1.4], [2*f - 4.0, 1.4], [2.8, 1.6]], roof = [];
    rs.forEach(function(q){ roof.push(mem("g7uRoofH", 0, y + q[1]/2, 0, q[0], q[1], q[0], 2, null, null, K5.roof)); y += q[1]; });   // hidden: the 8-sided roof is drawn
    kd(roof[0], "cone", K5.roof, 0, 12.9, 0, 2*R + 1.6, 5.8, 2*R + 1.6, 0, Math.PI/8, 0); kd(roof[0], "cone", K5.roofD, 0, 12.9, 0, 2*R + 1.6, 5.8, 2*R + 1.6, 0, Math.PI/8 + Math.PI/4, 0);
    [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(q){ kd(roof[0], "box", K5.trim, q[0]*(R - 1.4), 11.6, q[1]*(R - 1.4), 1.3, 1.6, 1.3); kd(roof[0], "prism", K5.roof, q[0]*(R - 1.4), 12.7, q[1]*(R - 1.4), 1.5, 0.8, 1.6, 0, q[0] ? Math.PI/2 : 0, 0); });
    var cup = mem("wwall", 0, y + 1.0, 0, 2.2, 2.0, 2.2, 3, null, null, K5.trim);
    kd(cup, "cone", K5.roof, 0, y + 2.6, 0, 3.0, 1.2, 3.0, 0, Math.PI/8, 0); kd(cup, "box", K5.band, 0, y + 3.6, 0, 0.08, 1.4, 0.08); kd(cup, "box", K5.band, 0, y + 4.1, 0, 1.0, 0.06, 0.06);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*R + 2, d:2*R + 2 };
  };

  // ==================================================================================================================
  // U-70 (Khai 18/12 14:4x, L3+ on the ground): the current L5 "Red Barn" (web E02: wsBarn + four wsSilo, each on an OPEN ground storey
  // of posts) closed by walls, so the barn and the silos sit on the ground. The web builders (main/wslv-hero.js) are called as they
  // are; their floor-0 open boxSt gets wall panels as DECOR on its posts (P.gw colour, boards, a door on z+) while they run.
  // Not members: as wwall members (tried 18/12) the back and side walls held the back post row and its decks up (barn 82 % down,
  // plan 85.3 vs 98.2), the same trap as L2's log walls (notes 02:3x). As decor each panel goes with its post. The base rule still acts
  // on the floor-0 corner posts; pierTnt (level base) makes them sturdier.
  // ==================================================================================================================
  function skinOpen(st, o, tw){
    var P = st.piers, y0 = o.y0 || 0, hh = o.h - (o.dk || 0.4), xs = P.map(function(p){ return p.spawn.x; }), zs = P.map(function(p){ return p.spawn.z; });
    var X = Math.max.apply(null, xs), x0 = Math.min.apply(null, xs), Z = Math.max.apply(null, zs), z0 = Math.min.apply(null, zs), e = 0.05;
    [["z", Z, 1], ["z", z0, -1], ["x", X, 1], ["x", x0, -1]].forEach(function(f){
      var ax = f[0] === "z", line = P.filter(function(p){ return Math.abs((ax ? p.spawn.z : p.spawn.x) - f[1]) < 0.01; })
        .sort(function(a, b){ return ax ? a.spawn.x - b.spawn.x : a.spawn.z - b.spawn.z; });
      for(var i = 0; i + 1 < line.length; i++){ var a = line[i], b = line[i + 1], ha = ax ? a.half[2] : a.half[0];
        var u0 = (ax ? a.spawn.x + a.half[0] : a.spawn.z + a.half[2]), u1 = (ax ? b.spawn.x - b.half[0] : b.spawn.z - b.half[2]), L = u1 - u0, uc = (u0 + u1)/2;
        var w = f[1] + f[2]*(ha - 0.15), host = i % 2 ? b : a, t = 0.3;
        kd(host, "box", tw, ax ? uc : w, y0 + hh/2, ax ? w : uc, ax ? L : t, hh, ax ? t : L);
        var n = Math.max(3, Math.round(L/0.6));
        for(var q = 1; q < n; q++){ var u = u0 + q*L/n; kd(host, "ibox", 0x5E4330, ax ? u : w + f[2]*0.16, y0 + hh/2, ax ? w + f[2]*0.16 : u, ax ? 0.07 : 0.05, hh, ax ? 0.05 : 0.07); }   // battens
        if(ax && f[2] > 0 && i === Math.floor((line.length - 1)/2)){ var dw = Math.min(L*0.6, 2.6);                          // the door, white cross-braced
          kd(host, "box", 0xF6F2EA, uc, y0 + hh*0.42, w + 0.2, dw + 0.2, hh*0.84, 0.06); kd(host, "box", 0x8E3324, uc, y0 + hh*0.42, w + 0.24, dw, hh*0.8, 0.06);
          bar(host, 0xF6F2EA, uc - dw*0.45, y0 + 0.2, w + 0.3, uc + dw*0.45, y0 + hh*0.8, w + 0.3, 0.14); } } });
  }
  function grounded(kind, col){ return function(P){
    var bx = H.boxSt, tw = P.gw || col, fn = V5_PARTS[kind];
    if(!fn){ console.error("g7u: " + kind + " missing"); return { w:1, d:1 }; }
    H.boxSt = function(o){ var st = bx.call(this, o); if(o && o.fl === 0 && o.skin === "open") skinOpen(st, o, tw); return st; };
    try { return fn(P); } finally { H.boxSt = bx; }
  }; }
  V5_PARTS.g7uBarnG = grounded("wsBarn", 0xB8432F);   // barn red (wslv K.red)
  V5_PARTS.g7uSiloG = grounded("wsSilo", 0xC58B55);   // silo wood (wslv K.wood)

  // ==================================================================================================================
  // U6 · Leaning Bell (slot 6, U-62 / U-76: on the ground, brick, many bombs): a round ivory bell tower of arcaded rings on a square stone
  // ground storey, at the head of a row of brick shop houses. Lesson: "Drop the tall tower onto the row." Spec: unity/levels-gd/U6 (PA1).
  // The tip rule only falls along an axis (Sim.Go: dir = the dominant axis), so the row runs along +x (each house's z+ front shows at the
  // 45° camera, the next house stands right of it, not in front) and the tower falls +x down the row. The ground storey (brick piers bk,
  // 3 per side: the x+ front and mid piers are in view) carries the drum: P.ns hidden brick core sections (a hollow drum, CORE_BK of a
  // solid brick box: heavy enough to break the houses it lands on) wearing a decor cylinder with a column arcade, then the belfry and a
  // low cap. One body group (bg0): the base rule acts on the ground piers (floor 0). The 4° lean of the drawing is not built (PhysX would
  // creep): the camera reads the tower straight; the decor drum steps 0.15 m toward +x per ring as a hint of the lean.
  // ==================================================================================================================
  var K6 = { ivory:0xE9E1CF, ivoryD:0xCFC5AE, stone:0xBDB5A4, stoneD:0x948C7C, shade:0x5A5248, roof:0xB5533A, roofD:0x8F3F2C, bronze:0xC08A3E, dark:0x3A3631 };
  var CORE_BK = 0.45;
  MEMBERS.g7uBkCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:(MEMBERS.bk && MEMBERS.bk.density ? MEMBERS.bk.density : 1900)*CORE_BK, hide:true });
  MATS.g7uBkCore = MATS.bk || MATS.concrete;
  V5_PARTS.g7uBellTower = function(P){
    var n0 = blocks.length, hx = P.hx || 4.0, gh = P.gh || 6.0, ns = P.ns || 5, sh = P.sh || 6.4, D = P.D || 9.0, bg0 = P.bg0 || 111, k, t;
    var lean = P.lean == null ? 0.15 : P.lean, s = D/Math.SQRT2 - 0.05, chp = P.chp || 8;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hx + 1.6, "base", {anchor:true}); kd(base, "box", K6.stoneD, 0, 0.1, 0, 2*hx + 1.4, 0.2, 2*hx + 1.4);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hx, nx:2, nz:3, pw:P.pw || 1.0, mw:0.7, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:K6.stone, td:K6.stoneD, tw:K6.stone });
    g.piers.forEach(function(p){ kd(p, "box", K6.stoneD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4);                      // plinth
      for(var c = 0; c < 4; c++) kd(p, "ibox", K6.ivoryD, p.spawn.x, 1.3 + c*1.3, p.spawn.z, 2*p.half[0] + 0.12, 0.55, 2*p.half[2] + 0.12); });   // rusticated quoins
    g.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], aw = Math.min(L*0.6, 2.2);
      onF(w, "box", K6.shade, 0, -hh*0.1, aw, hh*0.62, 0.08); onF(w, "cyl", K6.shade, 0, hh*0.21, aw, 0.08, aw);                                      // round-arched opening
      if(w.a1face === "z+") onF(w, "box", K6.dark, 0, -hh*0.18, aw*0.7, hh*0.5, 0.12); });                                                            // the door
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K6.ivoryD, 0, gh - 0.2, 0, 2*hx + 0.5, 0.4, 2*hx + 0.5); });
    // the drum: per ring a 2 x 2 grid of hidden core columns (P.cols 2; 1 = one square core). A column is <= 2.9 m wide so that, lying on
    // the ground, it is "brought down" (score: P.y < 1.5); one 6.3 m core lay at y 3.2 and held 10 % of the score. Decor: the round
    // wall as 16 ivory panels, 16 arcade columns, dark arch recesses, a cornice; each piece rides the nearest core column.
    function cores(y0, h, w, fl, col){ var out = [], n = P.cols || 2, cw = w/n;
      for(var i = 0; i < n; i++) for(var j = 0; j < n; j++){ var q = mem("g7uBkCore", (i - (n - 1)/2)*cw, y0 + h/2, (j - (n - 1)/2)*cw, cw - 0.02, h - 0.02, cw - 0.02, fl, null, null, col);
        q.hp = q.hp0 = q.hp*chp; out.push(q); }
      return out; }
    var y = gh;
    for(k = 0; k < ns; k++){ var cs = cores(y, sh, s, 1 + k, K6.ivory), ox = lean*(k + 1), dd = D - 0.18*k, pwid = Math.PI*dd/16 + 0.08;
      for(t = 0; t < 16; t++){ var an = t*Math.PI/8, sx = Math.sin(an), cz0 = Math.cos(an), hst = H.near(cs, sx*dd*0.3, cz0*dd*0.3);
        kd(hst, "box", K6.ivory, ox + sx*(dd*0.5 - 0.35), y + sh/2, cz0*(dd*0.5 - 0.35), pwid, sh, 0.3, 0, an, 0);                                   // wall panel
        kd(hst, "icyl", K6.ivoryD, ox + sx*dd*0.5, y + sh*0.45, cz0*dd*0.5, 0.36, sh*0.7, 0.36);                                                       // arcade column
        var an2 = an + Math.PI/16; kd(H.near(cs, Math.sin(an2)*dd*0.3, Math.cos(an2)*dd*0.3), "ibox", K6.shade, ox + Math.sin(an2)*(dd*0.5 - 0.12), y + sh*0.42, Math.cos(an2)*(dd*0.5 - 0.12), 1.0, sh*0.55, 0.12, 0, an2, 0);   // arch recess
        kd(hst, "box", K6.ivoryD, ox + sx*(dd*0.5 - 0.1), y + sh - 0.3, cz0*(dd*0.5 - 0.1), pwid + 0.12, 0.5, 0.7, 0, an, 0); }                     // cornice
      y += sh; }
    // the belfry: a narrower ring of open arches round a bronze bell (core columns too), a low tiled cap
    var bw = s*0.78, bh = P.bh || 5.0, bs = cores(y, bh, bw, 1 + ns, K6.ivory), bel = bs[0];
    var ob = lean*(ns + 1), db = D*0.72;
    for(t = 0; t < 12; t++){ var a3 = t*Math.PI/6, bh3 = H.near(bs, Math.sin(a3), Math.cos(a3));
      kd(bh3, "icyl", K6.ivory, ob + Math.sin(a3)*db*0.5, y + bh*0.5, Math.cos(a3)*db*0.5, 0.45, bh - 0.6, 0.45);
      kd(bh3, "box", K6.ivoryD, ob + Math.sin(a3)*db*0.5, y + 0.2, Math.cos(a3)*db*0.5, Math.PI*db/12 + 0.2, 0.4, 0.8, 0, a3, 0);
      kd(bh3, "box", K6.ivoryD, ob + Math.sin(a3)*db*0.5, y + bh - 0.25, Math.cos(a3)*db*0.5, Math.PI*db/12 + 0.25, 0.5, 0.9, 0, a3, 0); }
    kd(bel, "cone", K6.bronze, ob, y + bh*0.45, 0, 2.2, 2.4, 2.2); kd(bel, "sph", K6.bronze, ob, y + bh*0.45 - 1.1, 0, 2.3, 0.7, 2.3);
    y += bh;
    var cap = mem("g7uBkCore", 0, y + 0.5, 0, bw*0.8, 1.0, bw*0.8, 2 + ns, null, null, K6.roof); cap.hp = cap.hp0 = cap.hp*chp;
    kd(cap, "cone", K6.roof, ob, y + 1.0, 0, db + 0.8, 2.0, db + 0.8); kd(cap, "cone", K6.roofD, ob, y + 1.0, 0, db + 0.8, 2.0, db + 0.8, 0, Math.PI/8, 0);
    kd(cap, "box", K6.dark, ob, y + 2.6, 0, 0.1, 1.4, 0.1); kd(cap, "box", K6.dark, ob, y + 2.9, 0, 0.8, 0.08, 0.08);
    bgSet(n0, bg0);
    return { w:2*hx + 2, d:2*hx + 2 };
  };

  // ==================================================================================================================
  // U7 · Mill Chimneys (slot 7, U-62 / U-76: on the ground, brick, many bombs, rest level): a red brick weaving mill with a sawtooth roof
  // and a water tank, three round brick chimneys (42 / 38 / 34 m) and two timber sheds. Spec unity/levels-gd/U7 (PA1). The spec's
  // chimneys stand in front of the mill and fall BACK onto it (-z): a hidden face at the 45° camera (+x +z sees the x+ / z+ faces) and
  // the base tip rule falls along an axis toward the lost pier. Laid out instead so that every chimney falls on a seen face: K1 left of
  // the mill falls +x along it, K2 front-left falls +x across the yard onto both sheds, K3 right of the mill falls +z (toward the
  // camera) onto shed S1. Each lesson pier's screen column (x - z) is clear of anything nearer the camera (notes-claude 18:3x).
  // ==================================================================================================================
  // the chimney drum: a hollow brick stack, CORE_CH of a solid brick box (heavier than L6's drum: it must break the mill it lands on)
  var CORE_CH = 0.7;
  MEMBERS.g7uChCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:(MEMBERS.bk && MEMBERS.bk.density ? MEMBERS.bk.density : 1900)*CORE_CH, hide:true });
  MATS.g7uChCore = MATS.bk || MATS.concrete;
  var K7 = { brick:0xB5523B, brickD:0x8E3B2A, soot:0x3B3431, stone:0xD9CDB8, glass:0x7FA6B8, frame:0xEDE6D8, roof:0x56606B, roofD:0x454D56, wood:0x9C6B43, woodD:0x6E4A2E };
  // a chimney: a square brick ground storey (3 piers a side, P.hx), then P.ns hidden brick core sections (CORE_BK: a hollow drum) wearing
  // a tapering decor cylinder (P.D at the foot to P.Dt at the top) with a dark band at each joint, and a corbelled crown. A core section
  // is <= 2.9 m wide so it lies below the 1.5 m "down" line. One body group (P.bg0); the base rule acts on the ground piers.
  V5_PARTS.g7uChimney = function(P){
    var n0 = blocks.length, hx = P.hx || 2.5, gh = P.gh || 5.0, Ht = P.h || 42, D0 = P.D || 4.0, D1 = P.Dt || 2.8, ns = P.ns || 6, chp = P.chp || 8, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hx + 1.2, "base", {anchor:true}); kd(base, "box", K7.stone, 0, 0.1, 0, 2*hx + 1.0, 0.2, 2*hx + 1.0);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hx, nx:3, nz:3, pw:1.0, mw:0.7, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:K7.brickD, td:K7.brickD, tw:K7.brick });
    g.piers.forEach(function(p){ kd(p, "box", K7.stone, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3); });            // plinth
    g.walls.forEach(function(w){ var hh = 2*w.half[1];
      onF(w, "box", K7.brickD, 0, hh*0.42, 2*Math.max(w.half[0], w.half[2]), 0.3, 0.08);                                                       // string course
      if(w.a1face === "z+") { onF(w, "box", K7.soot, 0, -hh*0.2, 1.0, hh*0.5, 0.1); onF(w, "cyl", K7.soot, 0, hh*0.05, 1.0, 0.1, 1.0); } });   // flue door
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K7.stone, 0, gh - 0.15, 0, 2*hx + 0.4, 0.3, 2*hx + 0.4); });
    var crH = 1.4, sh = (Ht - gh - crH)/ns, y = gh, last = null;
    for(k = 0; k < ns; k++){ var D = D0 + (D1 - D0)*(k + 0.5)/ns, s = Math.max(1.6, D/Math.SQRT2 - 0.05);
      var c = mem("g7uChCore", 0, y + sh/2, 0, s, sh - 0.02, s, 1 + k, null, null, K7.brick); c.hp = c.hp0 = c.hp*chp; last = c;
      kd(c, "icyl", K7.brick, 0, y + sh/2, 0, D, sh, D);
      kd(c, "icyl", K7.brickD, 0, y + 0.3, 0, D + 0.22, 0.6, D + 0.22);                                                                    // joint band
      for(var t = 0; t < 4; t++){ var an = t*Math.PI/2 + Math.PI/4; kd(c, "ibox", K7.brickD, Math.sin(an)*D*0.49, y + sh*0.55, Math.cos(an)*D*0.49, 0.18, sh*0.7, 0.18, 0, an, 0); }   // pilaster strips
      y += sh; }
    var cr = mem("g7uChCore", 0, y + crH/2, 0, Math.max(1.6, D1/Math.SQRT2), crH, Math.max(1.6, D1/Math.SQRT2), 1 + ns, null, null, K7.brickD); cr.hp = cr.hp0 = cr.hp*chp;
    kd(cr, "icyl", K7.brickD, 0, y + crH*0.5, 0, D1 + 0.8, crH, D1 + 0.8); kd(cr, "icyl", K7.stone, 0, y + crH - 0.1, 0, D1 + 1.0, 0.2, D1 + 1.0);
    kd(cr, "icyl", K7.soot, 0, y + crH + 0.01, 0, D1 - 0.2, 0.06, D1 - 0.2);
    bgSet(n0, P.bg0 || 121);
    return { w:2*hx + 2, d:2*hx + 2 };
  };
  // the mill: two brick storeys (P.fh each, nx piers along x), tall arched windows; a sawtooth roof of P.teeth light hidden slabs, each
  // dressed as a slope rising to +x and a glazed face toward +x (seen from the camera); a timber water tank on the roof (decor)
  MEMBERS.g7uRoofM = Object.assign({}, MEMBERS.g7uRoof, { hide:true, density:(MEMBERS.g7uRoof.density || 600)*0.4 }); MATS.g7uRoofM = MATS.g7uRoof;
  V5_PARTS.g7uSawMill = function(P){
    var n0 = blocks.length, hx = P.hx || 7.0, hz = P.hz || 4.0, fh = P.fh || 5.5, nx = P.nx || 5, nt = P.teeth || 5, tH = P.tH || 2.6, y = 0, f, i;
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    for(f = 0; f < 2; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:nx, nz:3, pw:0.9, mw:0.7, fl:f, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
        split:[nx - 1, 2], dk:0.4, tp:K7.brickD, td:K7.brickD, tw:K7.brick });
      st.walls.forEach(function(w){ var hh = 2*w.half[1];
        onF(w, "box", K7.stone, 0, hh*0.02, 1.5, hh*0.62, 0.08); onF(w, "box", K7.glass, 0, hh*0.02, 1.2, hh*0.58, 0.1); onF(w, "cyl", K7.stone, 0, hh*0.33, 1.5, 0.1, 1.5);
        for(var r = -1; r <= 1; r++) onF(w, "ibox", K7.frame, r*0.4, hh*0.02, 0.06, hh*0.56, 0.12);
        onF(w, "box", K7.brickD, 0, -hh*0.47, 2*Math.max(w.half[0], w.half[2]), 0.28, 0.08); });
      st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*(P.dhp || 2); });
      y += fh; }
    var wT = 2*hx/nt, sl = Math.atan2(tH, wT), plen = Math.hypot(tH, wT) + 0.1, teeth = [];
    for(i = 0; i < nt; i++){ var cx = -hx + wT*(i + 0.5), m = mem("g7uRoofM", cx, y + tH/4, 0, wT - 0.04, tH/2, 2*hz, 2, null, null, K7.roof); teeth.push(m);
      kq(m, "box", K7.roof, cx, y + tH/2, 0, plen, 0.22, 2*hz + 0.5, 0, 0, sl);                                                           // slope rising to +x
      kd(m, "box", K7.glass, cx + wT/2 - 0.08, y + tH/2, 0, 0.12, tH - 0.1, 2*hz);                                                         // north light (faces +x)
      for(var q = -3; q <= 3; q++) kd(m, "ibox", K7.frame, cx + wT/2 - 0.02, y + tH/2, q*hz/3.5, 0.08, tH - 0.1, 0.1);
      kd(m, "box", K7.roofD, cx, y + 0.06, hz + 0.25, wT, 0.12, 0.5); }
    // the water tank on legs over the second tooth (decor)
    var tk = teeth[Math.min(1, nt - 1)], tx = tk.spawn.x, tz = -hz*0.35, ty = y + tH;
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(tk, "ibox", K7.woodD, tx + q[0]*1.1, ty + 1.3, tz + q[1]*1.1, 0.22, 2.6, 0.22); });
    kd(tk, "cyl", K7.wood, tx, ty + 3.8, tz, 3.0, 2.6, 3.0); kd(tk, "icyl", K7.woodD, tx, ty + 3.2, tz, 3.08, 0.14, 3.08); kd(tk, "icyl", K7.woodD, tx, ty + 4.4, tz, 3.08, 0.14, 3.08);
    kd(tk, "cone", K7.roofD, tx, ty + 5.6, tz, 3.4, 1.0, 3.4);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U8 · Star Fort (slot 8, U-62 / U-76: on the ground, brick, many bombs, first Hard level): a square brick fort, round corner towers
  // with conical roofs, a tall square keep in the back line, curtain walls with battlements. Spec unity/levels-gd/U8 (PA a). The spec's
  // corner towers fall INWARD into the yard: for the two front towers that is -x / -z, a hidden face at the 45° camera (+x +z sees the
  // x+ / z+ faces), and the base tip rule falls along an axis. Re-laid (notes-claude 18/12 2x:xx): the keep stands in the BACK line between
  // the back towers, so the back-left tower falls +x onto the keep and the keep on to the back-right tower; the front-left tower falls +x
  // along the front wall onto the front-right one; the back-right tower falls +z along the right wall. No 20° turn (axis falls only).
  // ==================================================================================================================
  var K8 = { brick:0xB0654A, brickD:0x8C4B37, stone:0xD8CDB6, stoneD:0xA99D86, slit:0x2E2925, roof:0x4F5D78, roofD:0x3E4A61, flag:0xC8372D, pole:0x3A3631 };
  // a fort tower: a square brick ground storey (3 piers a side, P.hx), then P.ns hidden core sections, each a P.cols x P.cols grid of
  // columns (a lying column must be < 2.9 m wide: the 1.5 m "down" line), dressed round (P.round: a decor cylinder P.D) or square (the
  // keep: four decor wall slabs with arrow slits), a battlement ring and a roof (round: cone; keep: a low cap, a steep pyramid and a flag).
  // Core key P.core ("g7uChCore" 0.7 of brick: the corner towers must break what they land on; "g7uBkCore" 0.45 for the tall keep).
  V5_PARTS.g7uFortTower = function(P){
    var n0 = blocks.length, hx = P.hx || 2.5, gh = P.gh || 5.0, Ht = P.h || 22, D = P.D || 2*hx + 0.5, ns = P.ns || 3, chp = P.chp || 8, rnd = !!P.round, k, t;
    var core = P.core || "g7uChCore", n = P.cols || 2, s = rnd ? Math.max(1.6, D/Math.SQRT2 - 0.05) : 2*hx - 0.4, cw = s/n;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hx + 1.2, "base", {anchor:true}); kd(base, "box", K8.stoneD, 0, 0.1, 0, 2*hx + 1.0, 0.2, 2*hx + 1.0);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hx, nx:3, nz:3, pw:1.0, mw:0.7, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:K8.brickD, td:K8.brickD, tw:K8.brick });
    g.piers.forEach(function(p){ kd(p, "box", K8.stone, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3); });            // plinth
    // U-98 (Khai 22/12: "harder spots on the front and back"): P.hard = { rows: "z" | "x", k } -> every ground pier on the two rows across
    // that axis (both corners of each row too) is clad in pale stone, full height, and takes k x the hp (b.hpK, applied by build.js after
    // the base rule). The two mid piers of the other faces stay brick: the only place where 4 TNT on one pier still tips the tower.
    if(P.hard){ var hcx = 0, hcz = 0; g.piers.forEach(function(p){ hcx += p.spawn.x; hcz += p.spawn.z; }); hcx /= g.piers.length; hcz /= g.piers.length;
      g.piers.forEach(function(p){ var off = P.hard.rows === "x" ? p.spawn.x - hcx : p.spawn.z - hcz; if(Math.abs(off) < 0.5*hx) return;
        p.hpK = P.hard.k || 2;
        kd(p, "box", K8.stone, p.spawn.x, gh/2, p.spawn.z, 2*p.half[0] + 0.24, gh - 0.1, 2*p.half[2] + 0.24);                                  // stone cladding
        kd(p, "box", K8.stoneD, p.spawn.x, gh*0.42, p.spawn.z, 2*p.half[0] + 0.32, 0.22, 2*p.half[2] + 0.32);                               // band
        kd(p, "box", K8.stoneD, p.spawn.x, gh - 0.6, p.spawn.z, 2*p.half[0] + 0.32, 0.22, 2*p.half[2] + 0.32); }); }
    g.walls.forEach(function(w){ var hh = 2*w.half[1];
      onF(w, "box", K8.stoneD, 0, hh*0.42, 2*Math.max(w.half[0], w.half[2]), 0.3, 0.08);                                                     // string course
      if(w.a1face === "z+") { onF(w, "box", K8.slit, 0, -hh*0.2, 1.2, hh*0.5, 0.1); onF(w, "cyl", K8.slit, 0, hh*0.05, 1.2, 0.1, 1.2); } });   // door
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K8.stone, 0, gh - 0.15, 0, 2*hx + 0.4, 0.3, 2*hx + 0.4); });
    var crH = 1.6, sh = (Ht - gh - crH)/ns, y = gh, last = null;
    for(k = 0; k < ns; k++){ var cs = [];
      for(var i = 0; i < n; i++) for(var j = 0; j < n; j++){ var q = mem(core, (i - (n - 1)/2)*cw, y + sh/2, (j - (n - 1)/2)*cw, cw - 0.02, sh - 0.02, cw - 0.02, 1 + k, null, null, K8.brick);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      last = cs;
      if(rnd){ kd(H.near(cs, 0, 0), "icyl", K8.brick, 0, y + sh/2, 0, D, sh, D); kd(H.near(cs, 0, 0), "icyl", K8.brickD, 0, y + 0.25, 0, D + 0.2, 0.5, D + 0.2);
        for(t = 0; t < 4; t++){ var an = t*Math.PI/2 + Math.PI/4, hs = H.near(cs, Math.sin(an), Math.cos(an));
          kd(hs, "box", K8.slit, Math.sin(an)*(D*0.5 + 0.02), y + sh*0.55, Math.cos(an)*(D*0.5 + 0.02), 0.3, 1.4, 0.3, 0, an, 0); } }      // arrow slits
      else [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var hs = H.near(cs, f[0]*s, f[1]*s), e = s/2 + 0.12, X = !!f[0];
        kd(hs, "box", K8.brick, f[0]*e, y + sh/2, f[1]*e, X ? 0.24 : s + 0.48, sh, X ? s + 0.48 : 0.24);                                    // wall slab
        kd(hs, "box", K8.brickD, f[0]*(e + 0.05), y + 0.25, f[1]*(e + 0.05), X ? 0.3 : s + 0.6, 0.5, X ? s + 0.6 : 0.3);                      // course
        for(var r = -1; r <= 1; r += 2) kd(hs, "box", K8.slit, f[0]*(e + 0.13) + (X ? 0 : r*s*0.25), y + sh*0.55, f[1]*(e + 0.13) + (X ? r*s*0.25 : 0), X ? 0.06 : 0.35, 1.5, X ? 0.35 : 0.06); });
      y += sh; }
    // crown: a battlement ring (merlons) on a corbelled band, then the roof
    var cr = mem(core, 0, y + crH/2, 0, s*0.9, crH, s*0.9, 1 + ns, null, null, K8.brickD); cr.hp = cr.hp0 = cr.hp*chp;
    var R = rnd ? D/2 + 0.3 : s/2 + 0.4;
    if(rnd) kd(cr, "icyl", K8.stone, 0, y + 0.3, 0, 2*R + 0.2, 0.6, 2*R + 0.2); else kd(cr, "box", K8.stone, 0, y + 0.3, 0, 2*R + 0.2, 0.6, 2*R + 0.2);
    var nm = rnd ? 12 : 16;
    for(t = 0; t < nm; t++){
      if(rnd){ var a2 = t*2*Math.PI/nm; kd(cr, "box", K8.brickD, Math.sin(a2)*R, y + 1.05, Math.cos(a2)*R, 0.8, 0.9, 0.5, 0, a2, 0); }
      else { var side = Math.floor(t/4), u = -R + (t % 4 + 0.5)*2*R/4, F = [[1, 0], [-1, 0], [0, 1], [0, -1]][side];
        kd(cr, "box", K8.brickD, F[0] ? F[0]*R : u, y + 1.05, F[1] ? F[1]*R : u, F[0] ? 0.5 : 0.9, 0.9, F[0] ? 0.9 : 0.5); } }
    if(rnd){ kd(cr, "cone", K8.roof, 0, y + crH + 2.2, 0, D + 0.4, 4.4, D + 0.4); kd(cr, "cone", K8.roofD, 0, y + crH + 2.2, 0, D + 0.4, 4.4, D + 0.4, 0, Math.PI/8, 0); }
    else { kd(cr, "box", K8.brick, 0, y + crH + 1.2, 0, s*0.6, 2.4, s*0.6); kd(cr, "cone", K8.roof, 0, y + crH + 2.4 + 3.0, 0, s*0.75, 6.0, s*0.75, 0, Math.PI/4, 0); }
    var top = y + crH + (rnd ? 4.4 : 8.4);
    kd(cr, "box", K8.pole, 0, top + 1.2, 0, 0.12, 2.4, 0.12); kd(cr, "box", K8.flag, 0.75, top + 1.9, 0, 1.4, 0.8, 0.06);
    bgSet(n0, P.bg0 || 131);
    return { w:2*hx + 2, d:2*hx + 2 };
  };
  // a curtain wall: P.len along P.ax ("x" | "z"), 2 m thick (P.t), P.ns storeys of P.fh brick (piers bk every ~3.5 m, panels bkw, decks
  // mdB); a walk with merlons on top (decor). Walls score little each: spreading TNT on them is the losing way (spec §5).
  V5_PARTS.g7uFortWall = function(P){
    var n0 = blocks.length, L = P.len || 12, th = P.t || 2.0, alongX = (P.ax || "x") === "x", ns = P.ns || 2, fh = P.fh || 5.0, y = 0, f;
    var hx = alongX ? L/2 : th/2, hz = alongX ? th/2 : L/2, nAl = Math.max(2, Math.round(L/3.5) + 1);
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:alongX ? nAl : 2, nz:alongX ? 2 : nAl, pw:0.9, mw:0.8, fl:f, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
        split:alongX ? [nAl - 1, 1] : [1, nAl - 1], dk:0.4, tp:K8.brickD, td:K8.brickD, tw:K8.brick });
      st.walls.forEach(function(w){ var hh = 2*w.half[1], wl = 2*Math.max(w.half[0], w.half[2]); if(wl < 1.5) return;
        onF(w, "box", K8.brickD, 0, -hh*0.47, wl, 0.28, 0.08);
        if(f === ns - 1) onF(w, "box", K8.slit, 0, hh*0.1, 0.3, 1.3, 0.1); });
      if(f === ns - 1) st.decks.forEach(function(d){ var dx = 2*d.half[0], dz = 2*d.half[2], m = Math.max(1, Math.round((alongX ? dx : dz)/1.4)), yy = y + fh + 0.45;
        for(var i = 0; i < m; i++){ var u = -0.5 + (i + 0.5)/m;
          [-1, 1].forEach(function(sd){ kd(d, "box", K8.brickD, d.spawn.x + (alongX ? u*dx : sd*(hx - 0.25)), yy, d.spawn.z + (alongX ? sd*(hz - 0.25) : u*dz), alongX ? dx/m*0.55 : 0.5, 0.9, alongX ? 0.5 : dz/m*0.55); }); } });
      y += fh; }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U9 · Wedge Tower (slot 9, U-62 / U-76: on the ground, brick, rest level, the Wrecking Ball shown first): a 45 m brick office tower on
  // a triangular plot, the rounded nose toward the camera, rows of cream-framed windows, a cream stone shop storey, a heavy cornice crown
  // with a green dome over the nose. Spec unity/levels-gd/U9 (PA a). The base tip rule falls along an axis toward the lost pier, so the
  // triangle is a RIGHT triangle with the right angle at the nose: both legs are axis faces the 45° camera sees (x+ and z+), the
  // hypotenuse is the back. 4 TNT on the x+ mid pier and it falls +x onto the house on its right; on the z+ mid pier, +z onto the house in
  // front-left. The crown (two top sections) is its own body group (P.bg0 + 1) resting on the shaft, twice as heavy: the Ball knocks it
  // off backward, and in a fall it lands as one heavy block.
  // Members: a square brick podium (the ground storey, 3 x 3 piers, P.n x P.n hard deck cells), then a staircase of hidden core cells
  // (cells i + j <= n - 1 counted from the nose; cell P.L / P.n <= 2.9 m so a lying column is under the 1.5 m "down" line), dressed
  // as the triangle. Origin = the nose corner; the plot runs to -x and -z.
  // ==================================================================================================================
  var K9 = { brick:0xA9563E, brickD:0x86412F, cream:0xEADFC6, creamD:0xCDBF9F, glass:0x3E4C5A, lit:0xFFE3A3, roof:0x55636F, dome:0x5E9C86, domeD:0x467A68 };
  // the shaft is a hollow office block (CORE_WG of solid brick: its 84 m2 plan is twice L6's drum, the podium piers carry it); the crown twice that
  var CORE_WG = 0.15, bkD = MEMBERS.bk && MEMBERS.bk.density ? MEMBERS.bk.density : 1900;
  MEMBERS.g7uWgCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_WG, hide:true }); MATS.g7uWgCore = MATS.bk || MATS.concrete;
  MEMBERS.g7uWgHead = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_WG*2, hide:true }); MATS.g7uWgHead = MATS.bk || MATS.concrete;
  // U-188 (Khai 22/12 22h, TestFlight 103: "only half a tower"): P.twin = g m builds the other half too, the same wedge turned 180 deg
  // about the podium centre, its hypotenuse g m behind the first one's (a see-through slot between the two backs; the cornice and the
  // back skin are thinner there). The podium grows to Lp = L + g/sqrt2 square so both noses sit on its corners (A at the camera, B at
  // the back); both shafts are bonded to it (bg0), each crown is its own loose group (bg0 + 1, P.bgB). The diagonal core cells (half
  // outside the hypotenuse in the single wedge) become a quarter-cell box in the cell's inner corner, so no hidden collider sits in
  // the slot. The tower's centre of mass is now the podium centre (the single wedge
  // sat forward of it: 1 TNT on the nose pier, or the houses' blasts, tipped it, U-141 L9).
  // twin: both shafts keep the member keys g7uWgCore / g7uWgHead (Unity skins and debris key on those names: CityBackdrop.cs, Fx.cs) at
  // TWIN_WG of the single wedge's density, set per build (only this builder uses them): 7 cell units a section (6 + 4 quarters) x 0.57 ~
  // 4 = half the single wedge's 8, so the podium carries ~ the old load
  var TWIN_WG = 0.57, WG0 = { g7uWgCore:MEMBERS.g7uWgCore.density, g7uWgHead:MEMBERS.g7uWgHead.density };
  V5_PARTS.g7uWedge = function(P){
    var n0 = blocks.length, n = P.n || 4, Lg = P.L || 11.6, cw = Lg/n, gh = P.gh || 6.0, ns = P.ns || 6, sh = P.sh || 5.0, hs = P.hs || 2, hh = P.hh || 4.5;
    var chp = P.chp || 8, pw = P.pw || 1.0, MT = api.mat("brick"), bg0 = P.bg0 || 141, i, j, k, f, cells = [];
    var tw = P.twin || 0, Lp = tw ? Lg + tw/Math.SQRT2 : Lg;
    Object.keys(WG0).forEach(function(k2){ MEMBERS[k2].density = WG0[k2]*(tw ? (P.wg || TWIN_WG) : 1); });   // P.wg: per-level override (U-188 build: PhysX crush)
    // P.chpH (U-188 after FAIL test-20261223-0542): the crown cells' hp multiplier (default chp). At chp 8 a crown cell has 560 hp and the
    // Ball's swing (Game.Ball: CapsuleHit dmg 600, full within 1.3 m of its line, falling off to 0 at 2.6 m) only killed the 1-4 cells right
    // on its line (Unity: 1 swing 1.4 %); at chpH 4 (280 hp) it kills every crown cell within ~2 m of the line (600 f >= 280: f >= 0.47)
    var chpH = P.chpH || chp;
    for(i = 0; i < n; i++) for(j = 0; j < n; j++) if(i + j <= n - 1){
      if(tw && i + j === n - 1) cells.push([-i*cw - cw/4, -j*cw - cw/4, i, j, 1]);   // twin: the diagonal cell's inner quarter
      else cells.push([-(i + 0.5)*cw, -(j + 0.5)*cw, i, j, 0]); }
    var base = addBlock(-Lp/2, -0.25, -Lp/2, Lp + 1.6, 0.5, Lp + 1.6, "base", {anchor:true}); kd(base, "box", K9.creamD, -Lp/2, 0.1, -Lp/2, Lp + 1.4, 0.2, Lp + 1.4);
    // the ground storey is a SQUARE podium (L x L, 3 x 3 brick piers, a hard deck per grid cell): its far pier row is a straight hinge, so
    // the tower falls along the axis. (A triangular ground storey tipped about its single far pier and swung diagonally: the top went
    // back-right, the foot kicked forward onto the house in front.) The back half of its roof is a terrace with a parapet (single wedge).
    var g = H.boxSt({ y0:0, h:gh, hx:Lp/2, hz:Lp/2, cx:-Lp/2, cz:-Lp/2, nx:3, nz:3, pw:pw, mw:0.9, fl:0, MT:MT, deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
      split:[n, n], dk:0.5, tp:K9.cream, td:K9.creamD, tw:K9.cream });
    g.piers.forEach(function(p){ kd(p, "box", K9.creamD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4);
      for(var c = 0; c < 4; c++) kd(p, "ibox", K9.creamD, p.spawn.x, 1.4 + c*1.15, p.spawn.z, 2*p.half[0] + 0.12, 0.5, 2*p.half[2] + 0.12); });
    g.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hgt = 2*w.half[1], front = w.a1face === "x+" || w.a1face === "z+";
      if(front || tw){ onF(w, "box", K9.creamD, 0, -hgt*0.05, L*0.78, hgt*0.62, 0.08); onF(w, "box", K9.glass, 0, -hgt*0.05, L*0.7, hgt*0.55, 0.1); }   // shop window
      onF(w, "box", K9.brickD, 0, hgt*0.38, L, 0.6, 0.12); });                                                                                    // fascia
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; var x = d.spawn.x, z = d.spawn.z, w = 2*d.half[0] + 0.03;
      kd(d, "box", K9.creamD, x, gh - 0.2, z, w, 0.4, w);
      if(!tw && x + z < -Lg){ if(x < -Lg + cw) kd(d, "box", K9.cream, -Lg + 0.15, gh + 0.45, z, 0.3, 0.9, w); if(z < -Lg + cw) kd(d, "box", K9.cream, x, gh + 0.45, -Lg + 0.15, w, 0.9, 0.3); } });   // terrace parapet
    // the shaft (bg0) and the crown (bg0 + 1): one hidden core column per cell and section. One half = half(m): m 0 = the wedge at the
    // camera (nose at the origin), m 1 = the back one (every x, z through R: the point mirror about the podium centre; sizes and the
    // PI/4 yaw of the back slabs stay the same under a 180 deg turn).
    var hyp = Math.PI/4, hl = cw*Math.SQRT2, hb = tw ? 0.04 : 0.08, cb = tw ? 0.1 : 0.3, cd = tw ? 0.5 : 0.9;   // back skin / cornice: offset, depth
    function half(m, bgC){
      var R = function(v){ return m ? -Lp - v : v; }, nr = function(cs, x, z){ return H.near(cs, R(x), R(z)); };
      var D = function(h, g2, c, x, y2, z, sx, sy, sz){ kd(h, g2, c, R(x), y2, R(z), sx, sy, sz); };
      var y = gh, nS = blocks.length;
      function section(y0, h, key, fl, col){ var cs = []; cells.forEach(function(c){ var e = c[4] ? cw/2 : cw;
        var q = mem(key, R(c[0]), y0 + h/2, R(c[1]), e - 0.02, h - 0.02, e - 0.02, fl, c[2], c[3], col);
        q.hp = q.hp0 = q.hp*(key === "g7uWgHead" ? chpH : chp); cs.push(q); }); return cs; }
      // the skin of one section (decor on the column under each piece): the two faces cell by cell, the hypotenuse as slanted slabs, the round nose
      // (kq yaw +PI/4 turns a box's long x axis onto the hypotenuse direction (1, 0, -1): the line x + z = -L, from (0, -L) to (-L, 0))
      function skin(cs, y0, h, rows, crown){ var wall = crown ? K9.cream : K9.brick;
        for(var t = 0; t < n; t++){ var u = -(t + 0.5)*cw, hX = nr(cs, -cw/2, u), hZ = nr(cs, u, -cw/2), hx = u, hz = -Lg - u, hH = nr(cs, hx, hz);
          D(hX, "box", wall, 0.12, y0 + h/2, u, 0.24, h, cw + 0.01); D(hZ, "box", wall, u, y0 + h/2, 0.12, cw + 0.01, h, 0.24);
          kq(hH, "box", wall, R(hx - hb), y0 + h/2, R(hz - hb), hl + 0.05, h, 0.24, hyp);                                               // the back (hypotenuse)
          for(var r = 0; r < rows; r++){ var wy = y0 + (r + 0.55)*h/rows, lt = (t + r + Math.round(y0) + 2*m) % 4 === 0, wh = crown ? h/rows*0.62 : h/rows*0.56;
            D(hX, "box", K9.cream, 0.26, wy, u, 0.06, wh + 0.3, cw*0.55 + 0.3); D(hX, lt ? "lit" : "box", lt ? K9.lit : K9.glass, 0.3, wy, u, 0.06, wh, cw*0.55);
            D(hZ, "box", K9.cream, u, wy, 0.26, cw*0.55 + 0.3, wh + 0.3, 0.06); D(hZ, lt ? "lit" : "box", lt ? K9.lit : K9.glass, u, wy, 0.3, cw*0.55, wh, 0.06);
            if(crown){ D(hX, "box", K9.cream, 0.28, wy + wh/2 + 0.35, u, 0.08, 0.4, cw*0.55 + 0.5); D(hZ, "box", K9.cream, u, wy + wh/2 + 0.35, 0.28, cw*0.55 + 0.5, 0.4, 0.08); } }   // window heads
          for(var b2 = 0; b2 < 2; b2++){ var by = y0 + (b2 ? h - 0.2 : 0.2);                                                              // cream string courses
            D(hX, "box", K9.cream, 0.2, by, u, 0.36, 0.4, cw + 0.02); D(hZ, "box", K9.cream, u, by, 0.2, cw + 0.02, 0.4, 0.36); } }
        D(nr(cs, -cw/2, -cw/2), "icyl", crown ? K9.cream : K9.creamD, -0.35, y0 + h/2, -0.35, 1.6, h, 1.6); }                        // the rounded nose
      for(k = 0; k < ns; k++){ var cs = section(y, sh, "g7uWgCore", 1 + k, K9.brick); skin(cs, y, sh, 2, false); y += sh; }
      bgSet(m ? nS : n0, bg0);
      var n1 = blocks.length, crown = [];
      for(k = 0; k < hs; k++){ var cc = section(y, hh, "g7uWgHead", 1 + ns + k, K9.cream); crown.push(cc); skin(cc, y, hh, 1, true); y += hh; }
      // the cornice (overhangs the two faces and the back), a grey attic, the green dome over the nose, a flagpole
      var top = crown[crown.length - 1], hT = function(x, z){ return nr(top, x, z); };
      D(hT(-cw/2, -Lg/2), "box", K9.creamD, 0.45, y + 0.3, -Lg/2 + 0.2, 0.9, 0.6, Lg + 1.2); D(hT(-Lg/2, -cw/2), "box", K9.creamD, -Lg/2 + 0.2, y + 0.3, 0.45, Lg + 1.2, 0.6, 0.9);
      kq(hT(-Lg/2, -Lg/2), "box", K9.creamD, R(-Lg/2 - cb), y + 0.3, R(-Lg/2 - cb), Lg*Math.SQRT2 + 1.2, 0.6, cd, hyp);
      for(var a = 1; a < n - 1; a++){ var u2 = -(a + 0.5)*cw; D(hT(u2, -cw/2), "box", K9.roof, u2 + 0.3, y + 1.2, -cw/2 - 0.4, cw*0.9, 1.6, cw*0.8);
        D(hT(-cw/2, u2), "box", K9.roof, -cw/2 - 0.4, y + 1.2, u2 + 0.3, cw*0.8, 1.6, cw*0.9); }
      var dn = hT(-cw/2, -cw/2);
      D(dn, "icyl", K9.cream, -1.1, y + 1.2, -1.1, 3.0, 1.8, 3.0); D(dn, "sph", K9.dome, -1.1, y + 2.1, -1.1, 3.2, 3.2, 3.2); D(dn, "icyl", K9.domeD, -1.1, y + 2.15, -1.1, 3.3, 0.25, 3.3);
      D(dn, "box", K9.domeD, -1.1, y + 4.0, -1.1, 0.12, 1.6, 0.12); D(dn, "box", 0xC8372D, -0.45, y + 4.4, -1.1, 1.2, 0.7, 0.06);
      bgSet(n1, bgC);
    }
    half(0, bg0 + 1);
    if(tw) half(1, P.bgB || bg0 + 4);
    return { w:Lp + 2, d:Lp + 2 };
  };

  // ==================================================================================================================
  // U10 · Twin Bridge (slot 10, U-62 / U-76: on the ground, brick, many bombs, teaches "blast again"): two square brick towers with
  // slate pyramid roofs, joined high up by a glazed timber sky bridge, behind a long arcaded brick market hall. Spec unity/levels-gd/U10
  // (PA1). The market (two halves, 14 m) hides the towers' ground storeys from the opening 45° camera: wave 1 drops the market toward
  // the camera, wave 2 reaches the tower piers. The spec's towers fall INTO each other (T2 on its -x face: hidden at the camera, which
  // sees the x+ / z+ faces) -> re-laid: both towers fall +z over the market rubble (the bridge tears between them); T1 +x into T2 also wins.
  // The towers and the bridge share one bond group (the bridge is bonded to both cores, its bonds are small: it tears when one falls);
  // the base rule acts per tower (bid) on its ground piers.
  // ==================================================================================================================
  var K10 = { brick:0xBC523A, brickD:0x93402D, cream:0xEBE3D2, creamD:0xCFC3AA, slate:0x4A586A, slateD:0x3A4656, glass:0x76A4C2, lit:0xFFE3A3,
    wood:0xB07A4A, woodD:0x7E5532, mkt:0xD26C4E, mktD:0xA8553D, awnR:0xCE382E, awnW:0xF6F4EE, roof:0xB07A4A, roofD:0x8A5E36, shade:0x4A3A32 };
  // a tower shaft: a hollow brick block, CORE_TW of a solid brick box (light: the market must hold ~60 % of the mass so wave 1 scores ~35 %;
  // 0.16: wave 1 29 %; heavier market roofs instead (ROOF_MK 1.4 / 2) made the market fall back into T1 in wave 1 / lowered wave 2)
  var CORE_TW = 0.07;
  MEMBERS.g7uTwCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_TW, hide:true }); MATS.g7uTwCore = MATS.bk || MATS.concrete;
  // a tower: square brick ground storey (3 x 3 piers, P.hx), P.ns hidden core sections (P.cols x P.cols columns, a lying column < 2.9 m)
  // dressed as brick walls with two rows of cream-framed windows per section and cream quoins; a cream cornice, a steep slate pyramid,
  // a finial. Height to the cornice P.hc (37 m), the roof tip ~45 m.
  V5_PARTS.g7uTwinTower = function(P){
    var n0 = blocks.length, hx = P.hx || 4.0, gh = P.gh || 6.0, Hc = P.hc || 37, ns = P.ns || 5, chp = P.chp || 8, n = P.cols || 3, k, t;
    var s = 2*hx - 0.4, cw = s/n, crH = 1.2, sh = (Hc - gh - crH)/ns;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hx + 1.2, "base", {anchor:true}); kd(base, "box", K10.creamD, 0, 0.1, 0, 2*hx + 1.0, 0.2, 2*hx + 1.0);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hx, nx:3, nz:3, pw:P.pw || 1.0, mw:0.7, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:K10.brickD, td:K10.brickD, tw:K10.brick });
    g.piers.forEach(function(p){ kd(p, "box", K10.creamD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3);
      for(var c = 0; c < 4; c++) kd(p, "ibox", K10.cream, p.spawn.x, 1.4 + c*1.15, p.spawn.z, 2*p.half[0] + 0.12, 0.5, 2*p.half[2] + 0.12); });   // quoins
    g.walls.forEach(function(w){ var hh = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]);
      onF(w, "box", K10.creamD, 0, -hh*0.08, Math.min(L*0.7, 2.0), hh*0.6, 0.08); onF(w, "box", w.a1face === "z+" ? K10.shade : K10.glass, 0, -hh*0.1, Math.min(L*0.6, 1.7), hh*0.54, 0.1);
      onF(w, "box", K10.cream, 0, hh*0.4, L, 0.4, 0.12); });                                                                                  // shop arch + string course
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K10.cream, 0, gh - 0.2, 0, 2*hx + 0.4, 0.4, 2*hx + 0.4); });
    var y = gh, last = null;
    for(k = 0; k < ns; k++){ var cs = [];
      for(var i = 0; i < n; i++) for(var j = 0; j < n; j++){ var q = mem("g7uTwCore", (i - (n - 1)/2)*cw, y + sh/2, (j - (n - 1)/2)*cw, cw - 0.02, sh - 0.02, cw - 0.02, 1 + k, null, null, K10.brick);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      last = cs;
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = s/2 + 0.12;
        for(var c2 = 0; c2 < n; c2++){ var u = (c2 - (n - 1)/2)*cw, hs = H.near(cs, X ? f[0]*s/2 : u, X ? u : f[1]*s/2);
          kd(hs, "box", K10.brick, X ? f[0]*e : u, y + sh/2, X ? u : f[1]*e, X ? 0.24 : cw + 0.17, sh, X ? cw + 0.17 : 0.24);                  // wall slab
          for(var r = 0; r < 2; r++){ var wy = y + (r + 0.5)*sh/2, lt = (c2 + r + k) % 5 === 0;
            kd(hs, "box", K10.cream, X ? f[0]*(e + 0.12) : u, wy, X ? u : f[1]*(e + 0.12), X ? 0.06 : cw*0.55 + 0.3, sh*0.3 + 0.3, X ? cw*0.55 + 0.3 : 0.06);
            kd(hs, lt ? "lit" : "box", lt ? K10.lit : K10.glass, X ? f[0]*(e + 0.16) : u, wy, X ? u : f[1]*(e + 0.16), X ? 0.06 : cw*0.55, sh*0.3, X ? cw*0.55 : 0.06); } }
        kd(H.near(cs, f[0]*s/2, f[1]*s/2), "box", K10.cream, f[0]*(e + 0.05), y + 0.2, f[1]*(e + 0.05), X ? 0.3 : s + 0.6, 0.4, X ? s + 0.6 : 0.3); });   // course
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ kd(H.near(cs, q2[0]*s/2, q2[1]*s/2), "ibox", K10.cream, q2[0]*(s/2 + 0.1), y + sh/2, q2[1]*(s/2 + 0.1), 0.6, sh, 0.6); });   // quoin strips
      y += sh; }
    // the crown: a cornice member, then decor: the slate pyramid (two turned cones = four slopes), dormers, a finial
    var cr = mem("g7uTwCore", 0, y + crH/2, 0, s*0.9, crH, s*0.9, 1 + ns, null, null, K10.creamD); cr.hp = cr.hp0 = cr.hp*chp;
    kd(cr, "box", K10.cream, 0, y + 0.6, 0, s + 0.9, 0.6, s + 0.9); kd(cr, "box", K10.creamD, 0, y + 0.15, 0, s + 0.6, 0.3, s + 0.6);
    var rh = P.rh || 7.4, ry = y + crH;
    kd(cr, "cone", K10.slate, 0, ry + rh/2, 0, (s + 0.6)*Math.SQRT2, rh, (s + 0.6)*Math.SQRT2, 0, Math.PI/4, 0);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ kd(cr, "box", K10.slateD, f[0]*s*0.26, ry + rh*0.28, f[1]*s*0.26, f[0] ? 0.9 : 1.2, 1.4, f[0] ? 1.2 : 0.9);
      kd(cr, "box", K10.cream, f[0]*(s*0.26 + 0.46), ry + rh*0.26, f[1]*(s*0.26 + 0.46), f[0] ? 0.06 : 0.7, 0.9, f[0] ? 0.7 : 0.06); });            // dormers
    kd(cr, "box", K10.slateD, 0, ry + rh + 0.6, 0, 0.14, 1.6, 0.14); kd(cr, "sph", K10.cream, 0, ry + rh + 0.2, 0, 0.5, 0.5, 0.5);
    bgSet(n0, P.bg0 || 151);
    return { w:2*hx + 2, d:2*hx + 2 };
  };
  // the sky bridge between the two towers' cores (part origin = the bridge centre; P.len along x between the core faces, P.w along z, floor
  // P.y0, height P.h): a timber deck and roof (members, bonded to both cores when they share its bond group), glass sides (members, weak),
  // timber struts and window mullions (decor)
  V5_PARTS.g7uSkyBridge = function(P){
    var n0 = blocks.length, Lb = P.len || 6.4, wd = P.w || 4.0, y0 = P.y0 || 28, hb = P.h || 4.0, dt = 0.5, rt = 0.4;
    var dk = mem("mdW", 0, y0 + dt/2, 0, Lb, dt, wd, 6, null, null, K10.woodD);
    var rf = mem("mdW", 0, y0 + hb - rt/2, 0, Lb, rt, wd, 6, null, null, K10.wood);
    var gs = [-1, 1].map(function(sd){ return mem("glass", 0, y0 + dt + (hb - dt - rt)/2, sd*(wd/2 - 0.1), Lb - 0.1, hb - dt - rt, 0.2, 6, null, null, K10.glass); });
    gs.forEach(function(g2, q){ var sd = q ? 1 : -1;
      for(var m = 0; m <= 4; m++) kd(g2, "ibox", K10.woodD, -Lb/2 + 0.3 + m*(Lb - 0.6)/4, y0 + hb/2, sd*(wd/2 - 0.02), 0.18, hb - 0.9, 0.12);    // mullions
      kd(g2, "box", K10.woodD, 0, y0 + dt + 0.12, sd*(wd/2 + 0.02), Lb, 0.24, 0.1); });
    kd(dk, "box", K10.woodD, 0, y0 - 0.25, 0, Lb, 0.5, wd + 0.3);                                                                                  // fascia
    [-1, 1].forEach(function(sd){ bar(dk, K10.woodD, sd*Lb*0.42, y0 - 0.2, 0, sd*Lb*0.12, y0 - 2.2, 0, 0.3); });                                   // struts
    kd(rf, "box", K10.slate, 0, y0 + hb + 0.1, 0, Lb + 0.4, 0.2, wd + 0.6);
    bgSet(n0, P.bg || 151);
    return { w:Lb, d:wd };
  };
  // the market hall (one half): P.ns brick arcade storeys (P.nx piers along x), round arches + striped awnings on the z+ front, a timber
  // gable roof along x (light hidden slabs). Lesson part of wave 1: a lost front corner pier tips it toward the camera.
  // the roof slabs carry a heavy tiled roof (ROOF_MK of solid brick): with the light towers the market holds ~60 % of the mass
  var ROOF_MK = 0.8;
  MEMBERS.g7uRoofK = Object.assign({}, MEMBERS.g7uRoof, { hide:true, density:bkD*ROOF_MK }); MATS.g7uRoofK = MATS.g7uRoof;
  V5_PARTS.g7uMarket = function(P){
    var n0 = blocks.length, hx = P.hx || 6.5, hz = P.hz || 3.5, fh = P.fh || 5.25, ns = P.ns || 2, nx = P.nx || 5, y = 0, f, st;
    // U-236 L44: P.awn = [stripe A, stripe B] awning colours, P.roof = [tiles, ridge] (decor only; default the L6-L10 red / white, timber)
    var AW = P.awn || [K10.awnR, K10.awnW], RF = P.roof || [K10.roof, K10.roofD];
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    for(f = 0; f < ns; f++){ st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:nx, nz:2, pw:0.9, mw:0.7, fl:f, MT:api.mat("brick"), deck:"mdB", skin:P.open ? "open" : "wall", mat:"brick", wall:"bkw",
        split:[nx - 1, 1], dk:0.4, tp:P.tp || K10.mktD, td:P.tp || K10.mktD, tw:P.tw || K10.mkt });
      if(P.open) marketArcade(st, y, fh - 0.4, P.tw || K10.mkt, P.tp || K10.mktD);
      st.piers.forEach(function(q){ kd(q, "box", K10.cream, q.spawn.x, y + fh - 0.3, q.spawn.z, 2*q.half[0] + 0.2, 0.4, 2*q.half[2] + 0.2); });     // impost
      st.walls.forEach(function(w){ var hh = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]); if(L < 1.5) return; var aw = Math.min(L*0.7, 2.4);
        onF(w, "box", K10.shade, 0, -hh*0.12, aw, hh*0.56, 0.08); onF(w, "cyl", K10.shade, 0, hh*0.16, aw, 0.08, aw);                       // round arch
        onF(w, "box", K10.cream, 0, hh*0.16 + aw*0.5 + 0.1, aw*0.4, 0.3, 0.1);                                                               // keystone
        onF(w, "box", K10.mktD, 0, -hh*0.47, L, 0.3, 0.1);
        if(f === 0 && w.a1face === "z+"){ for(var s2 = 0; s2 < 5; s2++) kq(w, "box", s2 % 2 ? AW[1] : AW[0], w.spawn.x + (s2 - 2)*L/5, w.spawn.y + 1.6, w.spawn.z + w.half[2] + 0.55, L/5, 0.12, 1.2, -0.35, 0, 0); } });
      st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*(P.dhp || 2); });
      y += fh; }
    if(P.vault) marketVaults(st, y, hz, P.vault, ns); else gable(y, 2*hx, 2*hz, P.rh || 3.5, 3, false, ns, RF[0], RF[1], "g7uRoofK");
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // U-236 L41 (P.open): an OPEN arcade (no wall members: the piers carry the roof; the lesson columns of the tower behind it show through
  // the arches at the 45 deg opening view, as the open decks of L29). Decor per bay and face, riding the nearer pier: a spandrel band
  // over the opening, two 45 deg haunches at its upper corners (the arch read) and a low kerb
  function marketArcade(st, y0, hh, col, colD){
    var P = st.piers, xs = P.map(function(p){ return p.spawn.x; }), zs = P.map(function(p){ return p.spawn.z; });
    [["z", Math.max.apply(null, zs), 1], ["z", Math.min.apply(null, zs), -1], ["x", Math.max.apply(null, xs), 1], ["x", Math.min.apply(null, xs), -1]].forEach(function(f){
      var ax = f[0] === "z", line = P.filter(function(p){ return Math.abs((ax ? p.spawn.z : p.spawn.x) - f[1]) < 0.01; })
        .sort(function(a, b){ return ax ? a.spawn.x - b.spawn.x : a.spawn.z - b.spawn.z; });
      for(var i = 0; i + 1 < line.length; i++){ var a = line[i], b = line[i + 1], ha = ax ? a.half[2] : a.half[0];
        var u0 = ax ? a.spawn.x + a.half[0] : a.spawn.z + a.half[2], u1 = ax ? b.spawn.x - b.half[0] : b.spawn.z - b.half[2], L = u1 - u0, uc = (u0 + u1)/2;
        var w = f[1] + f[2]*(ha - 0.15), host = i % 2 ? b : a, sb = Math.min(hh*0.24, 2.2), yt = y0 + hh - sb, hs = Math.min(L*0.22, 1.4);
        var B = function(c, u, yy, lu, ly, t){ kd(host, "box", c, ax ? u : w, yy, ax ? w : u, ax ? lu : t, ly, ax ? t : lu); };
        B(col, uc, yt + sb/2, L, sb, 0.4);                                                                                       // spandrel
        B(colD, uc, yt + 0.12, L, 0.24, 0.46);                                                                                   // arch soffit line
        B(colD, uc, y0 + 0.2, L, 0.4, 0.3);                                                                                      // kerb
        [[u0 + hs*0.5, 1], [u1 - hs*0.5, -1]].forEach(function(q){ var r = q[1]*f[2]*Math.PI/4;
          kq(host, "box", col, ax ? q[0] : w, yt - hs*0.2, ax ? w : q[0], ax ? hs : 0.36, hs, ax ? 0.36 : hs, 0, ax ? 0 : r, ax ? r : 0); }); } });   // haunches
  }
  // U-236 L41 (P.vault = { th, rise, col, colD, rib }): the roof as one heavy slab per bay (g7uRoofK, on the bay's top deck: the bays
  // drop one by one when the tower lands) dressed as a barrel vault across z (a half-buried cylinder, decor) with concrete ribs at the
  // bay ends and an eave course; replaces the one gable along x
  function marketVaults(st, y, hz, V, fl){ var th = V.th || 0.6, rise = V.rise || 1.8, L = 2*hz;
    st.decks.forEach(function(d){ var w = 2*d.half[0], x = d.spawn.x;
      var r = mem("g7uRoofK", x, y + th/2, 0, w - 0.02, th, L, fl, null, null, V.colD);
      kq(r, "cyl", V.col, x, y + th, 0, w - 0.3, L + 0.3, 2*rise, 0, Math.PI/2, 0);                                             // the vault
      [-1, 1].forEach(function(s){ kd(r, "box", V.rib, x + s*(w/2 - 0.15), y + th + rise*0.45, 0, 0.3, rise*0.9, L + 0.5); });   // ribs
      kd(r, "box", V.rib, x, y + 0.15, 0, w, 0.3, L + 0.5); });                                                                  // eave
  }

  // ==================================================================================================================
  // U11 · Clock Spire (slot 11, U-83 / U-76: on the ground, brick, rest level after L10): a square Gothic brick clock tower (cream stone
  // corner buttresses, lancet windows) at the head of a row of three brick town houses; a heavy clock / bell room at 34-40 m, a slate
  // spire with four pinnacles to 46 m. Spec unity/levels-gd/U11 (PA1). As L6: the row runs along +x, the tower falls +x down it (n 1 base:
  // TNT on the x+ mid pier tips it that way; on a z+ pier it falls toward the camera and the row stands = the wrong way).
  // Members: a 3 x 3 pier brick ground storey (P.hx x P.hz), P.ns hidden core sections (P.cols x P.cols columns: a lying column is
  // < 2.9 m, under the 1.5 m "down" line) = bg0; the clock room = one section of heavier core columns, its own body group (bg0 + 1) resting
  // on the shaft (as the L9 crown): in the fall it swings out far and lands as one heavy block on R2 / R3. Spire and pinnacles are decor.
  // ==================================================================================================================
  var K11 = { brick:0xC25C3E, brickD:0x9A4630, stone:0xEAE2D0, stoneD:0xCFC5AE, slate:0x4A586A, slateD:0x3A4656, gold:0xC49A3E, glass:0x3E4C5A, shade:0x4A3A32, lit:0xFFE3A3 };
  var CORE_CS = 0.18, HEAD_CS = 0.36;   // shaft: a hollow brick tower; the clock room twice as heavy per m3 (bells, clockwork)
  MEMBERS.g7uCsCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_CS, hide:true, shatter:2.5 }); MATS.g7uCsCore = MATS.bk || MATS.concrete;
  MEMBERS.g7uCsHead = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*HEAD_CS, hide:true }); MATS.g7uCsHead = MATS.bk || MATS.concrete;
  var K19 = { wood:0x7A5232, woodD:0x4E3420, iron:0x3A3632, rope:0xC8B48A, sack:0xD8C08A };   // U-83 L19 grain hoist (P.hoist)
  var K20 = { stone:0xE4DAC6, stoneD:0xD2C6AE, rose:0x3B5B78, gold:0xE6B84C, shade:0x3A3430 };   // U-83 L20 minster towers (P.minster)
  V5_PARTS.g7uClockSpire = function(P){
    var n0 = blocks.length, hx = P.hx || 4.0, hz = P.hz || 4.5, gh = P.gh || 6.0, Hs = P.hs || 34, ns = P.ns || 4, hh = P.hh || 6.0, rh = P.rh || 6.0;
    var chp = P.chp || 8, n = P.cols || 3, bg0 = P.bg0 || 161, k, t, MS = !!P.minster, wc = MS ? K20.stone : K11.brick;
    var tc = MS ? K20.stoneD : K11.stone;   // U-83 L20: cream stone walls take darker stone trims (courses, buttresses, quoins)
    var sx = 2*hx - 0.4, sz = 2*hz - 0.4, cx = sx/n, cz = sz/n, sh = (Hs - gh)/ns;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.4, 0.5, 2*hz + 1.4, "base", {anchor:true}); kd(base, "box", K11.stoneD, 0, 0.1, 0, 2*hx + 1.2, 0.2, 2*hz + 1.2);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:3, nz:3, pw:P.pw || 1.0, mw:0.7, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"open", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:MS ? K20.stoneD : K11.brickD, td:MS ? K20.stoneD : K11.brickD, tw:wc });
    g.walls = openSkin(g, wc);   // U-83: decor walls (the tower tips on its far piers, no wall fins)
    // U-83 L18 (gate keep): P.pierKey = own member key for the ground piers (a copy of their brick member, same hp / TNT ladder) so that
    // L.layer7 { keys:[P.pierKey], n } acts on these piers only (one layer per BLAST, damage kept), not on the other buildings' bk piers
    if(P.pierKey){ var pk0 = g.piers[0].key; MEMBERS[P.pierKey] = MEMBERS[P.pierKey] || Object.assign({}, MEMBERS[pk0]); MATS[P.pierKey] = MATS[P.pierKey] || MATS[pk0];
      g.piers.forEach(function(p){ p.key = P.pierKey; p.def = MEMBERS[P.pierKey]; }); }
    g.piers.forEach(function(p){ kd(p, "box", K11.stoneD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.4, 0.8, 2*p.half[2] + 0.4);                     // plinth
      for(var c = 0; c < 4; c++) kd(p, "ibox", tc, p.spawn.x, 1.4 + c*1.15, p.spawn.z, 2*p.half[0] + 0.12, 0.5, 2*p.half[2] + 0.12); });   // quoins
    g.walls.forEach(function(w){ var hgt = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), aw = Math.min(L*0.55, 1.8);
      onF(w, "box", K11.stone, 0, -hgt*0.1, aw + 0.3, hgt*0.58, 0.08);                                                                            // pointed-arch surround
      onF(w, "box", w.a1face === "z+" ? K11.shade : K11.glass, 0, -hgt*0.12, aw, hgt*0.52, 0.1);                                                  // door (z+) / window
      onF(w, "box", K11.stone, 0, hgt*0.42, L, 0.35, 0.12); });                                                                                   // string course
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K11.stone, 0, gh - 0.2, 0, 2*hx + 0.4, 0.4, 2*hz + 0.4); });
    // one section of core columns + its skin: brick wall slabs, a tall lancet window (stone frame) per column on each face, stone courses,
    // stone corner buttresses (decor, full height), the four faces; key = core member key
    function section(y0, h, key, fl, col){ var cs = [];
      for(var i = 0; i < n; i++) for(var j = 0; j < n; j++){ var q = mem(key, (i - (n - 1)/2)*cx, y0 + h/2, (j - (n - 1)/2)*cz, cx - 0.02, h - 0.02, cz - 0.02, fl, null, null, col);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      return cs; }
    function skin(cs, y0, h, lancet, wall){
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], ex = sx/2 + 0.12, ez = sz/2 + 0.12;
        for(var c2 = 0; c2 < n; c2++){ var u = (c2 - (n - 1)/2)*(X ? cz : cx), hs = H.near(cs, X ? f[0]*sx/2 : u, X ? u : f[1]*sz/2), px = X ? f[0]*ex : u, pz = X ? u : f[1]*ez;
          kd(hs, "box", wall, px, y0 + h/2, pz, X ? 0.24 : cx + 0.17, h, X ? cz + 0.17 : 0.24);                                                   // wall slab
          if(lancet && c2 !== (n - 1)/2){ var wy = y0 + h*0.52, ww = Math.min(X ? cz : cx, 2.6)*0.36, wh = h*0.5, ox = X ? f[0]*0.12 : 0, oz = X ? 0 : f[1]*0.12;
            kd(hs, "box", K11.stone, px + ox, wy, pz + oz, X ? 0.06 : ww + 0.3, wh + 0.3, X ? ww + 0.3 : 0.06);
            kd(hs, "box", K11.glass, px + ox*1.4, wy, pz + oz*1.4, X ? 0.06 : ww, wh, X ? ww : 0.06);
            kd(hs, "cone", K11.stone, px + ox, wy + wh/2 + 0.45, pz + oz, X ? 0.1 : ww + 0.3, 0.9, X ? ww + 0.3 : 0.1); } }                         // pointed head
        kd(H.near(cs, f[0]*sx/2, f[1]*sz/2), "box", tc, f[0]*(ex + 0.05), y0 + 0.2, f[1]*(ez + 0.05), X ? 0.3 : sx + 0.6, 0.4, X ? sz + 0.6 : 0.3); });   // course
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ kd(H.near(cs, q2[0]*sx/2, q2[1]*sz/2), "ibox", tc, q2[0]*(sx/2 + 0.15), y0 + h/2, q2[1]*(sz/2 + 0.15), 0.9, h, 0.9); });   // buttresses
    }
    var y = gh, secs = [];
    for(k = 0; k < ns; k++){ var cs = section(y, sh, "g7uCsCore", 1 + k, wc); skin(cs, y, sh, true, wc); secs.push({ cs:cs, y0:y });
      if(P.hoist){ var dc = H.near(cs, 0, sz/2);   // U-83 L19: a timber loading door on the z+ middle column of every section (decor)
        kd(dc, "box", K11.stone, 0, y + sh*0.45, sz/2 + 0.27, cx*0.62, sh*0.6, 0.06); kd(dc, "box", K19.wood, 0, y + sh*0.45, sz/2 + 0.31, cx*0.5, sh*0.52, 0.08);
        kd(dc, "box", K19.woodD, 0, y + sh*0.45, sz/2 + 0.36, 0.12, sh*0.52, 0.04); kd(dc, "box", K19.woodD, 0, y + sh*0.18, sz/2 + 0.4, cx*0.7, 0.18, 0.5); }
      y += sh; }
    // U-83 L20 (P.rose = +1 / -1: the side of the gap to the twin tower): the west front between the two towers as DECOR riding this
    // tower (not a member, the towers stay free): a cream screen P.roseW wide, set back 0.4 m from the z+ face, from the ground to
    // 0.8 x the shaft, a pointed gable on it, the middle portal at the foot and a round rose window (blue glass, gold tracery) up high
    if(P.rose){ var rs = P.rose, rw = P.roseW || 3.4, rx = rs*(sx/2 + 0.12 + rw/2), rzf = sz/2 - 0.4, rtop = gh + (Hs - gh)*0.8, ry = gh + (Hs - gh)*0.62;
      var gp = H.near(g.piers, rs*hx, hz), pw3 = Math.min(rw*0.62, 2.2);
      kd(gp, "box", K20.stone, rx, gh/2, rzf, rw + 0.2, gh, 0.4);                                                                                  // screen, ground storey
      kd(gp, "box", tc, rx, gh*0.42, rzf + 0.22, pw3 + 0.3, gh*0.8 + 0.2, 0.06);                                                                   // portal surround
      kd(gp, "box", K20.shade, rx, gh*0.4, rzf + 0.26, pw3, gh*0.76, 0.06);                                                                        // middle portal
      kd(gp, "cone", tc, rx, gh*0.8 + 0.7, rzf + 0.24, pw3 + 0.3, 1.4, 0.08);                                                                      // pointed head
      secs.forEach(function(sc){ var y1 = Math.min(sc.y0 + sh, rtop); if(y1 <= sc.y0) return; var hs2 = H.near(sc.cs, rs*sx/2, sz/2);
        kd(hs2, "box", K20.stone, rx, (sc.y0 + y1)/2, rzf, rw + 0.2, y1 - sc.y0, 0.4);
        kd(hs2, "box", tc, rx, sc.y0 + 0.2, rzf + 0.22, rw + 0.2, 0.4, 0.06);                                                                   // course
        if(ry >= sc.y0 && ry < sc.y0 + sh){ var rr = Math.min(rw*0.42, 1.6);
          kd(hs2, "cyl", tc, rx, ry, rzf + 0.22, 2*rr + 0.5, 0.1, 2*rr + 0.5, Math.PI/2, 0, 0);                                                   // stone ring
          kd(hs2, "cyl", K20.rose, rx, ry, rzf + 0.27, 2*rr, 0.1, 2*rr, Math.PI/2, 0, 0);                                                         // glass
          for(var sp = 0; sp < 4; sp++) kd(hs2, "box", K20.gold, rx, ry, rzf + 0.33, 0.12, 2*rr, 0.06, 0, 0, sp*Math.PI/4);                       // tracery
          kd(hs2, "cyl", K20.gold, rx, ry, rzf + 0.34, rr*0.5, 0.08, rr*0.5, Math.PI/2, 0, 0); }
        if(rtop > sc.y0 && rtop <= sc.y0 + sh){ var ga = Math.atan2(2.2, rw/2), gl = Math.hypot(2.2, rw/2) + 0.3;                               // the gable on top
          [1, -1].forEach(function(e){ kd(hs2, "box", tc, rx + e*rw/4, rtop + 1.1, rzf, gl, 0.5, 0.5, 0, 0, -e*ga); });
          kd(hs2, "box", K20.stone, rx, rtop + 0.7, rzf, rw*0.5, 1.4, 0.4); } }); }
    bgSet(n0, bg0);
    // the clock room (bg0 + 1): heavier core columns, a cream stone block bulging 0.3 m, a clock on each face, a cornice; then the spire (decor)
    var n1 = blocks.length, hd = section(y, hh, "g7uCsHead", 1 + ns, K11.stone);
    skin(hd, y, hh, false, K11.stone);
    if(MS) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], hst = H.near(hd, f[0]*sx/2, f[1]*sz/2), e = (X ? sx : sz)/2 + 0.2, L = X ? sz : sx;
      [-1, 1].forEach(function(a){ var u = a*L*0.2, lw = Math.min(L*0.22, 1.5), lh = hh*0.62, ly = y + hh*0.46;   // U-83 L20: two tall louvred belfry lancets a face
        kd(hst, "box", K20.stoneD, X ? f[0]*e : u, ly, X ? u : f[1]*e, X ? 0.08 : lw + 0.4, lh + 0.3, X ? lw + 0.4 : 0.08);
        kd(hst, "box", K20.shade, X ? f[0]*(e + 0.03) : u, ly, X ? u : f[1]*(e + 0.03), X ? 0.08 : lw, lh, X ? lw : 0.08);
        for(var lv = 0; lv < 5; lv++) kd(hst, "box", K20.stoneD, X ? f[0]*(e + 0.08) : u, ly - lh*0.4 + lv*lh*0.2, X ? u : f[1]*(e + 0.08), X ? 0.08 : lw, 0.14, X ? lw : 0.08);
        kd(hst, "cone", K20.stoneD, X ? f[0]*e : u, ly + lh/2 + 0.6, X ? u : f[1]*e, X ? 0.1 : lw + 0.4, 1.2, X ? lw + 0.4 : 0.1); });
      kd(hst, "box", K20.stoneD, X ? f[0]*(e + 0.05) : 0, y + hh - 0.3, X ? 0 : f[1]*(e + 0.05), X ? 0.3 : sx + 0.5, 0.5, X ? sz + 0.5 : 0.3); })   // parapet band
    else if(P.hoist) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], hst = H.near(hd, f[0]*sx/2, f[1]*sz/2), e = (X ? sx : sz)/2 + 0.32;
      if(f[1] === 1){ kd(hst, "box", K11.stone, 0, y + hh*0.45, e, sx*0.42, hh*0.72, 0.08); kd(hst, "box", K19.wood, 0, y + hh*0.45, e + 0.05, sx*0.34, hh*0.64, 0.1);   // the top hatch
        for(var pl = -1; pl <= 1; pl++) kd(hst, "box", K19.woodD, pl*sx*0.1, y + hh*0.45, e + 0.11, 0.08, hh*0.64, 0.04); }
      else kd(hst, "cyl", K11.stone, X ? f[0]*e : 0, y + hh*0.5, X ? 0 : f[1]*e, 1.8, 0.12, 1.8, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); })   // round vents
    else [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], hst = H.near(hd, f[0]*sx/2, f[1]*sz/2), e = (X ? sx : sz)/2 + 0.42;
      kd(hst, "box", K11.stoneD, X ? f[0]*(e - 0.1) : 0, y + hh/2, X ? 0 : f[1]*(e - 0.1), X ? 0.2 : sx + 0.6, hh - 0.4, X ? sz + 0.6 : 0.2);    // bulge panel
      kd(hst, "cyl", K11.gold, X ? f[0]*(e + 0.02) : 0, y + hh*0.5, X ? 0 : f[1]*(e + 0.02), 4.3, 0.1, 4.3, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0);   // gold ring
      clockFace(hst, X ? f[0]*(e + 0.02) : 0, y + hh*0.5, X ? 0 : f[1]*(e + 0.02), f[0], f[1], 3.8); });
    y += hh;
    var top = H.near(hd, 0, 0);
    kd(top, "box", K11.stoneD, 0, y + 0.3, 0, sx + 1.2, 0.6, sz + 1.2); kd(top, "box", K11.gold, 0, y + 0.03, 0, sx + 1.0, 0.06, sz + 1.0);          // cornice
    if(P.mansard){   // U-83 L16 (hotel): a steep slate mansard with dormers and a low cap instead of the spire (decor, same members)
      var mh = rh*0.62;
      kd(top, "box", K11.slate, 0, y + 0.6 + mh/2, 0, sx + 0.2, mh, sz + 0.2);
      kd(top, "box", K11.slateD, 0, y + 0.6 + mh + 0.1, 0, sx + 0.5, 0.2, sz + 0.5);
      kd(top, "cone", K11.slate, 0, y + 0.8 + mh + (rh - mh - 0.2)/2, 0, sx, rh - mh - 0.2, sz);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0];
        for(var dI = -1; dI <= 1; dI += 2){ var u = dI*(X ? sz : sx)*0.22, px = X ? f[0]*(sx/2 + 0.25) : u, pz = X ? u : f[1]*(sz/2 + 0.25), dy = y + 0.6 + mh*0.45;
          kd(top, "box", K11.stone, px, dy, pz, X ? 0.5 : 1.3, 1.9, X ? 1.3 : 0.5); kd(top, "box", K11.glass, px + (X ? f[0]*0.06 : 0), dy - 0.1, pz + (X ? 0 : f[1]*0.06), X ? 0.5 : 0.8, 1.2, X ? 0.8 : 0.5);
          kd(top, "cone", K11.slateD, px, dy + 1.35, pz, X ? 0.6 : 1.5, 0.8, X ? 1.5 : 0.6); } });                                              // dormers
    } else if(P.copper){   // U-83 L17 (brewhouse): a green copper lantern with louvres, a copper dome and a short brick flue (decor, same members)
      var cu = 0x5E9E8A, cuD = 0x3E7A68, lh = rh*0.5;
      kd(top, "box", cu, 0, y + 0.6 + lh/2, 0, sx*0.8, lh, sz*0.8);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0];
        for(var lI = 0; lI < 4; lI++) kd(top, "box", cuD, X ? f[0]*(sx*0.4 + 0.05) : 0, y + 1.1 + lI*lh*0.22, X ? 0 : f[1]*(sz*0.4 + 0.05), X ? 0.1 : sx*0.6, 0.22, X ? sz*0.6 : 0.1); });   // louvres
      kd(top, "box", cuD, 0, y + 0.7 + lh, 0, sx*0.9, 0.25, sz*0.9);
      kd(top, "sph", cu, 0, y + 0.8 + lh, 0, sx*0.78, (rh - lh)*1.1, sz*0.78);                                                                      // dome
      kd(top, "box", K11.brickD, sx*0.3, y + 0.6 + lh + 1.4, -sz*0.3, 0.9, 2.8, 0.9); kd(top, "box", K11.stone, sx*0.3, y + 0.6 + lh + 2.9, -sz*0.3, 1.1, 0.3, 1.1);   // flue
    } else if(P.hoist){   // U-83 L19 (grain hoist): a slate gable (ridge along z) over a brick gable fill, and a timber hoist hood over the
      // z+ hatch: a beam out 3 m, a pulley wheel, a rope and a grain sack (decor, same members)
      var rise = rh*0.6, y0 = y + 0.6, ang = Math.atan2(rise, sx/2), pw2 = Math.sqrt(rise*rise + sx*sx/4) + 0.5;
      kd(top, "box", K11.brick, 0, y0 + rise*0.32, 0, sx*0.62, rise*0.64, sz);
      [1, -1].forEach(function(s){ kd(top, "box", K11.slate, s*sx/4, y0 + rise/2, 0, pw2, 0.3, sz + 1.0, 0, 0, -s*ang); });
      kd(top, "box", K11.slateD, 0, y0 + rise + 0.05, 0, 0.4, 0.3, sz + 1.1);                                                                          // ridge
      var hy = y0 + rise*0.4, hz2 = sz/2;
      kd(top, "box", K19.woodD, 0, hy, hz2 + 1.0, 0.45, 0.45, 3.4); bar(top, K19.woodD, 0, hy - 0.1, hz2 + 2.4, 0, hy - 2.2, hz2 + 0.3, 0.25);           // beam + strut
      [1, -1].forEach(function(s){ kd(top, "box", K11.slate, s*0.75, hy + 1.05, hz2 + 1.5, 1.7, 0.18, 3.0, 0, 0, -s*0.55); });                         // hood
      kd(top, "cyl", K19.wood, 0, hy - 0.5, hz2 + 2.5, 1.0, 0.25, 1.0, 0, 0, Math.PI/2); kd(top, "box", K19.iron, 0, hy - 0.5, hz2 + 2.5, 0.5, 0.15, 0.15);   // pulley
      kd(top, "box", K19.rope, 0, hy - 3.3, hz2 + 2.98, 0.07, 5.6, 0.07); kd(top, "box", K19.sack, 0, hy - 6.4, hz2 + 2.98, 0.8, 1.0, 0.6);           // rope + sack
    } else if(MS){   // U-83 L20 (minster): a tall slender slate spire with stone ribs and crockets up its four corners (decor, same members)
      var sh2 = rh - 0.6, sw = Math.min(sx, sz)*0.86;
      kd(top, "cone", K11.slate, 0, y + 0.6 + sh2/2, 0, sw, sh2, sw);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ var r0 = sw*0.5*0.72;
        bar(top, K20.stone, q2[0]*r0, y + 0.6, q2[1]*r0, 0, y + 0.6 + sh2, 0, 0.18);                                                               // rib
        for(var cr = 1; cr <= 4; cr++){ var fr2 = cr/5.2; kd(top, "ibox", K20.stone, q2[0]*r0*(1 - fr2), y + 0.6 + sh2*fr2, q2[1]*r0*(1 - fr2), 0.36, 0.36, 0.36); } });   // crockets
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ kd(top, "cone", K11.slateD, f[0]*(sx/2)*0.42, y + 2.2, f[1]*(sz/2)*0.42, f[0] ? 0.8 : 1.3, 2.8, f[0] ? 1.3 : 0.8); });   // lucarnes
    } else {
    kd(top, "cone", K11.slate, 0, y + 0.6 + (rh - 0.6)/2, 0, sx + 0.4, rh - 0.6, sz + 0.4);                                                          // spire
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ kd(top, "cone", K11.slateD, f[0]*(sx/2)*0.45, y + 1.9, f[1]*(sz/2)*0.45, f[0] ? 0.9 : 1.4, 2.4, f[0] ? 1.4 : 0.9); });   // lucarnes
    }
    if(!P.copper && !P.hoist) [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ var px = q2[0]*(sx/2 + 0.1), pz = q2[1]*(sz/2 + 0.1);
      kd(H.near(hd, q2[0]*sx/2, q2[1]*sz/2), "icyl", K11.stone, px, y + 1.0, pz, 0.9, 0.8, 0.9);
      kd(H.near(hd, q2[0]*sx/2, q2[1]*sz/2), "rcone", K11.slate, px, y + 2.6, pz, 1.0, 2.4, 1.0); });                                              // pinnacles
    if(!P.hoist){ kd(top, "box", MS ? K20.stone : K11.gold, 0, y + rh + 0.5, 0, 0.12, 1.4, 0.12); kd(top, "sph", MS ? K20.stone : K11.gold, 0, y + rh, 0, 0.45, 0.45, 0.45); }         // finial
    bgSet(n1, bg0 + 1);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U21 · Pilotis Tower (slot 21, U-83 lô L21-25: on the ground, concrete + brick, teaches concrete, rest level after the L20 boss): a
  // mid-century concrete office slab (9 x 14 m, 60 m) on an OPEN ground storey of 2 x 3 bare concrete columns (1.4 m, 7 m high), a deep
  // brise-soleil grid on the faces, a curved plant room + parapet on the roof. Spec unity/levels-gd/U21 (PA1, 2-ART.md §2).
  // Members: the 6 columns (boxSt nx 2 nz 3, skin "open", no wall at all: the "stands on columns" read), a transfer deck (hp x4),
  // P.ns hidden concrete core sections of 2 x 3 columns (one body group bg0). Lam grid, glass, roof: decor. stiff-tip on the columns
  // (two neighbours of the x+ row gone -> it tips +x onto the market), pierTnt 2 (one TNT only chips a column).
  // ==================================================================================================================
  var K21 = { col:0xA7A39A, colD:0x8C877E, colT:0xBDB8AE, body:0xCFCBC2, lite:0xE6E1D7, hole:0x8F8A80, glass:0x456E8D };
  var CORE_PT = 0.16, conD = (MEMBERS.concrete && MEMBERS.concrete.density) || 2400;
  MEMBERS.g7uPtCore = Object.assign({}, MEMBERS.concrete || MEMBERS.bk || MEMBERS.wwall, { density:conD*CORE_PT, hide:true, shatter:3.5 });
  MATS.g7uPtCore = MATS.concrete || MATS.bk;
  // ---- U-264 (spec unity/levels-gd/U264/1-GD-SPEC.md, PREP 288): a GLASS LOBBY round the ground storey of a g7uPilotis tower,
  // P.gcov = { g, h, faces, pane, t, roof, bg, col, fr } (P.gcov: 1 = all defaults). Each face in `faces` (default all four) is a row of
  // standing glass panes (MEMBERS.g7uGcov: the glass material, hp 14, glass bond; light, density 500, so a pane left standing costs ~0.1 %
  // of the score) whose OUTER face is g m off the column faces (default 3.0: a TNT on the glass does ~0.2 TNT to a column, spec §1 table;
  // a blast has no shielding, the gap is the shield), h high (default gh), standing on the tower's base (bonded to it: the base reaches
  // out under it, gcovE), each pane bonded to its neighbours and the corner panes to the next face. A flat glass roof (MEMBERS.g7uGcovR,
  // 0.15 m) over the gap on each face, bonded to the wall tops only, 0.05 m clear of the tower, so the ~30 deg look down cannot reach a
  // column over the wall. Never bonded to the tower (own bond group `bg`, default bg0 + 7, kept by bgSet through b.bgFix): the tower does
  // not hang on the glass, the glass carries no load. Floor tag GCF (99): "<bid>:z+" floor 99 = the z+ wall panes x ascending, "<bid>:x+"
  // floor 99 = the x+ panes z descending (so a sol opens the glass with ['tnt', 'G:z+', 99, i]); floor-0 selectors and the base rule (the
  // lowest floor's uprights) never see the glass. A face not in `faces` stays as before (its neighbours' ends are open there).
  // Unity: the panes are drawn clear later (Gemini, key prefix g7uGcov); until then they draw as opaque glass.
  var GCF = 99, GCFACES = ["x+", "x-", "z+", "z-"];
  MEMBERS.g7uGcov = Object.assign({}, MEMBERS.glass, { density:500 }); MATS.g7uGcov = MATS.glass || MATS.concrete;
  MEMBERS.g7uGcovR = Object.assign({}, MEMBERS.g7uGcov); MATS.g7uGcovR = MATS.g7uGcov;
  function gcovO(P){ var o = P.gcov; if(!o) return null; if(typeof o !== "object") o = {};
    return { g:o.g != null ? o.g : 3.0, h:o.h || P.gh || 7.0, faces:o.faces || GCFACES, pane:o.pane || 1.8, t:o.t || 0.2, roof:o.roof !== 0,
      bg:o.bg || (P.bg0 || 261) + 7, col:o.col || 0xA9DDE3, fr:o.fr || 0xE4ECF0 }; }
  // how far the base reaches out past each column face: g + 0.7 under a glass face, 0.7 elsewhere (= the old sx + 1.4)
  function gcovE(P){ var o = gcovO(P), e = {}; GCFACES.forEach(function(f){ e[f] = o && o.faces.indexOf(f) >= 0 ? o.g + 0.7 : 0.7; }); return e; }
  function gcovLobby(P, hx, hz){ var o = gcovO(P), out = []; if(!o) return out;
    var g = o.g, h = o.h, t = o.t, tr = 0.15, cl = 0.05, has = function(f){ return o.faces.indexOf(f) >= 0; };
    var fix = function(b, f){ b.bg = b.bgFix = o.bg; b.gcov = f; out.push(b); return b; };
    o.faces.forEach(function(f){ var n = FN[f]; if(!n) return; var X = !!n[0], s = X ? n[0] : n[1], e = (X ? hx : hz) + g, lo, hi, rlo, rhi;   // e = the outer face line
      // along the face: a z wall runs over the x walls (corners closed), an x wall runs up to the z walls' inner faces, an x roof up to the z roofs
      if(X){ lo = has("z-") ? -(hz + g - t) : -hz; hi = has("z+") ? hz + g - t : hz; rlo = has("z-") ? -(hz + cl) : -hz; rhi = has("z+") ? hz + cl : hz; }
      else { lo = has("x-") ? -(hx + g) : -hx; hi = has("x+") ? hx + g : hx; rlo = lo; rhi = hi; }
      var np = Math.max(1, Math.round((hi - lo)/o.pane)), w = (hi - lo)/np, c = s*(e - t/2);
      for(var i = 0; i < np; i++){ var u = lo + (i + 0.5)*w;
        var b = fix(mem("g7uGcov", X ? c : u, h/2, X ? u : c, X ? t : w, h, X ? w : t, GCF, null, null, o.col), f);
        [-1, 1].forEach(function(k){ var um = u + k*(w/2 - 0.04); kd(b, "box", o.fr, X ? c : um, h/2, X ? um : c, X ? t + 0.04 : 0.08, h, X ? 0.08 : t + 0.04); });   // mullions
        kd(b, "box", o.fr, X ? c : u, h - 0.06, X ? u : c, X ? t + 0.04 : w, 0.12, X ? w : t + 0.04);                                               // head
        kd(b, "box", o.fr, X ? c : u, 0.08, X ? u : c, X ? t + 0.04 : w, 0.16, X ? w : t + 0.04); }                                                 // sill
      if(!o.roof) return;
      var d0 = (X ? hx : hz) + cl, rd = e - d0, rc = s*(d0 + rd/2), nr = Math.max(1, Math.round((rhi - rlo)/o.pane)), wr = (rhi - rlo)/nr;
      for(var j = 0; j < nr; j++){ var ur = rlo + (j + 0.5)*wr;
        var r = fix(mem("g7uGcovR", X ? rc : ur, h + tr/2, X ? ur : rc, X ? rd : wr, tr, X ? wr : rd, GCF, null, null, o.col), f + "r");
        kd(r, "box", o.fr, X ? s*(e - 0.05) : ur, h + tr + 0.03, X ? ur : s*(e - 0.05), X ? 0.1 : wr, 0.06, X ? wr : 0.1); } });             // outer edge rail
    return out; }
  V5_PARTS.g7uPilotis = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 7.0, gh = P.gh || 7.0, H0 = P.hs || 58.2, ns = P.ns || 6, bg0 = P.bg0 || 261, k, KP = P.lift ? K30 : P.band ? K29 : P.ind ? K28 : P.xch ? K27 : P.tram ? K25 : P.civic ? K24 : P.office ? K24o : P.curt ? K23 : P.bal ? K22 : K21;
    // U-236 L41 (P.pal): colour override of the style palette (decor only; the P.band dress and crown read it through BANDK)
    if(P.pal) KP = Object.assign({}, KP, P.pal); BANDK = P.pal && P.band ? KP : null;
    // U-83 L23 (P.curt): P.gx x P.gz ground columns (default 2 x 3), the same grid of core columns per section, deck split P.split
    var nxc = P.gx || 2, nzc = P.gz || 3, sx = 2*hx, sz = 2*hz, cx = sx/nxc, cz = sz/nzc, sh = (H0 - gh)/ns, chp = P.chp || 8;
    // U-264 (P.gcov): the base reaches out under the glass lobby (gcovE: 0.7 m on a face without glass = the old sx + 1.4)
    var ge = gcovE(P), bw = P.gcov ? sx + ge["x-"] + ge["x+"] : sx + 1.4, bd = P.gcov ? sz + ge["z-"] + ge["z+"] : sz + 1.4;   // no gcov: the old numbers bit for bit
    var bcx = P.gcov ? (ge["x+"] - ge["x-"])/2 : 0, bcz = P.gcov ? (ge["z+"] - ge["z-"])/2 : 0;
    var base = addBlock(bcx, -0.25, bcz, bw, 0.5, bd, "base", {anchor:true}); kd(base, "box", KP.colD, bcx, 0.1, bcz, P.gcov ? bw - 0.2 : sx + 1.2, 0.2, P.gcov ? bd - 0.2 : sz + 1.2);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nxc, nz:nzc, pw:P.pw || 1.4, mw:P.pw || 1.4, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open",
      split:P.split || [1, 1], dk:1.0, tp:KP.col, td:KP.colT });
    g.piers.forEach(function(p){ kd(p, "box", KP.colT, p.spawn.x, gh - 1.25, p.spawn.z, 2*p.half[0] + 0.3, 0.5, 2*p.half[2] + 0.3);          // column head
      kd(p, "box", KP.colD, p.spawn.x, 0.25, p.spawn.z, 2*p.half[0] + 0.2, 0.5, 2*p.half[2] + 0.2); });                                       // foot
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", KP.lite, 0, gh - 0.5, 0, sx + 0.4, 1.0, sz + 0.4); });
    if(P.curt) curtLobby(g, sx, sz, gh);
    if(P.civic) civicGround(g, sx, sz, gh, P);   // U-83 L24: walled z+ / z- / x+ ground faces (decor), the dark recessed lobby behind the bare x- row, the stone steps S
    if(P.office) officeLobby(g, sx, sz, gh);
    if(P.gwall) groundWall(g, KP, gh, P.gwall);   // U-200 / U-211: walled ground storey (decor on the columns)
    if(P.gcov) gcovLobby(P, hx, hz);   // U-264: the glass lobby (own bond group, floor GCF)
    var y = gh, secs = [], XF = P.xfer, sx0 = sx, sz0 = sz;
    // U-236 L40 (P.xfer = { k, y, h, dk, pw, tnt, inset, uh, frame }): the lower stage is sections 0..k-1 from gh to XF.y, the upper
    // stage sections k..ns-1 from XF.y + XF.h to H0 (each stage its own section height)
    if(XF) sh = (XF.y - gh)/XF.k;
    for(k = 0; k < ns; k++){ var cs = [];
      // U-236 L40: catalog U-99 #13, a concrete TRANSFER storey between the two stages of the shaft: before section k, a plant storey of
      // 2 x 2 bare concrete columns (XF.pw, set XF.inset in from the lower stage's faces, each XF.tnt TNT in one blast, api.perTnt as the
      // base rule's pierTnt) under a thick transfer deck (XF.dk, hp x4, a bronze band 0.5 m proud of the faces: decor). All four gone: the
      // upper stage drops straight onto the lower one; two on one side: it tips that way. Columns + deck are floor 1 + k (selector
      // "T:x+", 1 + k, i); the upper sections go on from 2 + k. The upper stage is XF.uh x XF.uh half size (narrower than the lower one).
      if(XF && k === XF.k){ var xpw = XF.pw || 1.4, xin = XF.inset || 1.0, xdk = XF.dk || 3.0, xhx = hx - xin, xhz = hz - xin;
        var xg = H.boxSt({ y0:y, h:XF.h, hx:xhx, hz:xhz, nx:2, nz:2, pw:xpw, mw:xpw, fl:1 + k, MT:api.mat("concrete"), mat:"concrete",
          skin:"open", dk:xdk, tp:KP.col, td:KP.colT });
        xg.piers.forEach(function(p){ var per = api.perTnt ? api.perTnt(p) : 0; if(per > 0) p.hp = p.hp0 = Math.max(1, per*((XF.tnt || 2) - 1) + per*0.6); p.u236x = 1;
          kd(p, "box", KP.colT, p.spawn.x, y + XF.h - xdk - 0.3, p.spawn.z, 2*p.half[0] + 0.3, 0.6, 2*p.half[2] + 0.3);                          // column head
          kd(p, "box", KP.colD, p.spawn.x, y + 0.2, p.spawn.z, 2*p.half[0] + 0.2, 0.4, 2*p.half[2] + 0.2); });                                    // foot
        xg.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4;
          kd(d, "box", XF.col || KP.lite, 0, y + XF.h - xdk/2, 0, sx + 1.0, xdk - 0.1, sz + 1.0);                                              // the thick band, proud of the faces
          kd(d, "box", XF.colL || KP.colT, 0, y + XF.h - 0.1, 0, sx + 1.3, 0.2, sz + 1.3); kd(d, "box", XF.colL || KP.colT, 0, y + XF.h - xdk + 0.1, 0, sx + 1.3, 0.2, sz + 1.3); });
        var lt = H.near(secs[k - 1], 0, 0);   // the dark louvred plant room between the columns (decor on the lower stage's top section: it stays when the upper stage falls)
        kd(lt, "box", KP.colD, 0, y + (XF.h - xdk)/2, 0, 2*xhx - 2*xpw - 0.4, XF.h - xdk - 0.2, 2*xhz - 2*xpw - 0.4);
        for(var lv = 0; lv < 3; lv++) kd(lt, "box", KP.hole || KP.colT, 0, y + 0.6 + lv*(XF.h - xdk - 1.0)/2, 0, 2*xhx - 2*xpw - 0.2, 0.12, 2*xhz - 2*xpw - 0.2);
        kd(lt, "box", KP.lite, 0, y + 0.1, 0, sx + 0.5, 0.2, sz + 0.5);
        y += XF.h;
        if(XF.uh){ hx = hz = XF.uh; sx = sz = 2*XF.uh; cx = sx/nxc; cz = sz/nzc; }
        sh = (H0 - y)/(ns - XF.k); }
      var flk = XF && k >= XF.k ? 2 + k : 1 + k;
      // U-236 L40 (XF.frame = { n, pw, mw, dk }): the LOWER stage is a frame of slim concrete columns (n x n per storey, half width < 0.6 m:
      // the engine's crush rule takes them when a heavy body lands on them) under one floor cassette per storey, instead of the solid core
      // sections: the falling upper stage pancakes it storey by storey. Faces: the same fins and glass (decor on the columns / deck).
      if(XF && XF.frame && k < XF.k){ var fo = XF.frame, fg = H.boxSt({ y0:y, h:sh, hx:hx, hz:hz, nx:fo.n || 3, nz:fo.n || 3, pw:fo.pw || 1.1, mw:fo.mw || 1.0, fl:flk,
          MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:fo.dk || 0.6, tp:KP.col, td:KP.colT });
        fg.piers.concat(fg.decks).forEach(function(m){ cs.push(m); }); }
      else for(var i = 0; i < nxc; i++) for(var j = 0; j < nzc; j++){ var q = mem("g7uPtCore", (i - (nxc - 1)/2)*cx, y + sh/2, (j - (nzc - 1)/2)*cz, cx - 0.02, sh - 0.02, cz - 0.02, flk, null, null, KP.body);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      // U-83 L22 (P.bal, the hotel slab): continuous balcony bands instead of the fin grid, see balF below
      if(P.bal){ balF(cs, y, sh, sx, sz); secs.push(cs); y += sh; continue; }
      if(P.curt){ curtF(cs, y, sh, sx, sz, gh); secs.push(cs); y += sh; continue; }   // U-83 L23: the teal glass curtain wall
      if(P.band){ bandF(cs, y, sh, sx, sz); secs.push(cs); y += sh; continue; }   // U-83 L29: ribbon windows (dark bands) between light concrete bands
      if(P.lift){ liftF(cs, y, sh, sx, sz); secs.push(cs); y += sh; continue; }   // U-83 L30: plain concrete faces, window slits, corner piers
      // skin: a concrete face slab with a deep brise-soleil grid (fins every bay, a sill band per floor) over blue glass
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, nb = Math.round(L/1.75);
        var hst = function(u){ return H.near(cs, X ? f[0]*sx/2 : u, X ? u : f[1]*sz/2); };
        for(var b2 = 0; b2 < nb; b2++){ var u = -L/2 + (b2 + 0.5)*L/nb, hh = hst(u);
          kd(hh, "box", KP.glass, X ? f[0]*(e + 0.02) : u, y + sh/2, X ? u : f[1]*(e + 0.02), X ? 0.06 : L/nb - 0.1, sh - 0.1, X ? L/nb - 0.1 : 0.06); }
        for(var b3 = 0; b3 <= nb; b3++){ var u2 = -L/2 + b3*L/nb;
          kd(hst(u2), "box", KP.body, X ? f[0]*(e + 0.3) : u2, y + sh/2, X ? u2 : f[1]*(e + 0.3), X ? 0.6 : 0.22, sh, X ? 0.22 : 0.6); }          // fins
        for(var fl2 = 0; fl2 < Math.round(sh/3.2); fl2++){ var fy = y + fl2*sh/Math.round(sh/3.2) + 0.2;
          kd(hst(0), "box", fl2 % 2 ? KP.body : KP.lite, X ? f[0]*(e + 0.32) : 0, fy, X ? 0 : f[1]*(e + 0.32), X ? 0.64 : L + 0.6, 0.4, X ? L + 0.6 : 0.64); } });   // sills
      if(P.civic && k === ns - 1) clockFace(H.near(cs, sx/2, 0), sx/2 + 0.62, y + sh*0.45, 0, 1, 0, 3.4);   // U-83 L24: a plain clock on the x+ face (no numbers, no name)
      if(P.tram && k === ns - 1){ clockFace(H.near(cs, sx/2, 0), sx/2 + 0.62, y + sh*0.5, 0, 1, 0, 3.6); clockFace(H.near(cs, 0, sz/2), 0, y + sh*0.5, sz/2 + 0.62, 0, 1, 3.6); }   // U-83 L25: plain clocks on x+ and z+
      secs.push(cs); y += sh; }
    var top = H.near(secs[ns - 1], 0, 0), rf = secs[ns - 1];
    if(P.bal){   // L22 hotel roof: a flat slab, a parapet, a plant room and an EMPTY sign frame (no letters: no real names)
      kd(top, "box", K22.balc, 0, y + 0.15, 0, sx + 1.0, 0.3, sz + 1.0); railRect(rf, 0, 0, y + 0.3, hx + 0.3, hz + 0.3, 2.0, K22.balc);
      kd(top, "box", K22.col, -1.2, y + 1.0, -1.5, 4.2, 1.4, 6.0);
      [-3.2, 3.2].forEach(function(u){ kd(H.near(rf, hx*0.5, u), "box", K22.col, hx*0.55, y + 1.9, u, 0.3, 3.5, 0.3); });                            // sign posts
      kd(H.near(rf, hx*0.5, 0), "box", K22.sign, hx*0.55, y + 2.6, 0, 0.18, 2.0, 7.0);                                                             // blank panel
      kd(H.near(rf, hx*0.5, 0), "box", K22.col, hx*0.55, y + 3.65, 0, 0.3, 0.16, 7.2); kd(H.near(rf, hx*0.5, 0), "box", K22.col, hx*0.55, y + 1.55, 0, 0.3, 0.16, 7.2);
      bgSet(n0, bg0); return { w:sx + 2, d:sz + 2 }; }
    if(P.curt){ curtCrown(rf, y, sx, sz, P.crown || 3.0); bgSet(n0, bg0); return { w:sx + 2, d:sz + 2 }; }
    if(P.civic){ civicCrown(rf, y, sx, sz, P.cor || 2.8, K24); bgSet(n0, bg0); if(P.steps) civicSteps(P, hx, hz, bg0 + 5); return { w:sx + 2 + (P.steps ? 2*P.steps[0] : 0), d:sz + 2 }; }
    if(P.office){ civicCrown(rf, y, sx, sz, 1.2, K24o); bgSet(n0, bg0); return { w:sx + 2, d:sz + 2 }; }
    if(P.tram){ tramCrown(rf, y, sx, sz, P.tank || [6.2, 8.0]); bgSet(n0, bg0); drums(P); return { w:sx + 2, d:sz + 2 }; }   // U-83 L25
    if(P.xch){ xchCrown(rf, y, sx, sz, P, ns + 1); bgSet(n0, bg0); return { w:sx + (P.ov != null ? P.ov : 5.0) + 2, d:sz + 2 }; }   // U-83 L27
    if(P.harb){ harbCrown(rf, y, sx, sz, P.cab || [1.5, 5.5]); bgSet(n0, bg0); return { w:sx + 2 + 2*(P.cab ? P.cab[0] : 1.5), d:sz + 2 + 2*(P.cab ? P.cab[0] : 1.5) }; }   // U-83 L26
    if(P.band){ if(P.lant) lantCrown(rf, y, sx, sz, P); else bandCrown(rf, y, sx, sz); bgSet(n0, bg0); return { w:sx + 2, d:sz + 2 }; }   // U-83 L29; U-236 L49 P.lant
    if(P.lift){ liftCrown(rf, y, sx, sz, P); if(P.girder) liftGirder(secs, P.girder, sh, gh); bgSet(n0, bg0);   // U-83 L30: the machine room, the top girder (decor)
      if(P.clad) liftClad(P, hx, hz, gh, bg0 + 5); drums(P); var ct = P.clad ? 2*(P.ct || 1.5) : 0; return { w:sx + 2 + ct, d:sz + 2 + ct }; }
    if(P.ind){ indDress(secs, sx, sz, gh, sh, y); drums(P); }   // U-83 L28: standpipes, grating platforms, the drums in the column bay
    kd(top, "box", K21.lite, 0, y + 0.15, 0, sx + 0.9, 0.3, sz + 0.9);                                                                             // roof slab edge
    railRect(rf, 0, 0, y + 0.3, hx + 0.2, hz + 0.2, 2.0, K21.lite);                                                                               // parapet rail
    kd(top, "box", K21.colT, 0, y + 0.9, -0.8, 4.0, 1.2, 7.2);                                                                                    // plant room
    kd(top, "cyl", K21.lite, 0, y + 1.3, -0.8, 4.6, 7.6, 2.4, Math.PI/2, 0, 0);                                                                   // curved "sail" roof
    kd(top, "box", K21.hole, 2.2, y + 0.8, 3.6, 1.2, 1.0, 1.2);                                                                                   // vent
    bgSet(n0, bg0);
    return { w:Math.max(sx, sx0) + 2, d:Math.max(sz, sz0) + 2 };
  };

  // ==================================================================================================================
  // U22 · Shell Hall (slot 22, U-83 lô L21-25: on the ground, concrete + brick, normal, catalog U-99 #06 "two jobs, share the bombs"):
  // a 60 m concrete hotel slab T on bare columns (g7uPilotis P.bal: balcony bands), a harbour concert hall S with three white sail
  // shells on a stone terrace on its +x side (T tips +x onto it), and a ferry terminal F (concrete ground columns, brick body, sawtooth
  // roof) apart on +z: the player must keep TNT for F. Spec unity/levels-gd/U22 (PA1, 2-ART.md §2-3). No real names, no copied landmark.
  // ==================================================================================================================
  var K22 = { col:0xA8A49C, colD:0x8E8A82, colT:0xBDB8AE, body:0xD4D0C8, lite:0xE6E1D7, balc:0xECE8DF, glass:0x4A6B82, sign:0xF2EEE6,
    shell:0xF6F3EC, shellD:0xE2DED4, sGlass:0x3B5C73, terr:0xC7BCA6, terrD:0xA99E88,
    brick:0xC45B40, brickD:0x9E4A35, fcol:0x9CA3AF, fcolD:0x7F8792, froof:0x5E6E7D, froofD:0x4C5A67, fglass:0x6EA2C2 };
  // T's floors: per storey a glass band, a balcony slab (0.45 m out) and its rail, all round; a plain end strip at each corner
  function balF(cs, y, sh, sx, sz){
    var nf = Math.max(1, Math.round(sh/3.1)), fh = sh/nf;
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, h = H.near(cs, f[0]*sx/2, f[1]*sz/2);
      for(var q = 0; q < nf; q++){ var fy = y + q*fh;
        kd(h, "box", K22.glass, X ? f[0]*(e + 0.02) : 0, fy + fh*0.55, X ? 0 : f[1]*(e + 0.02), X ? 0.06 : L - 1.2, fh*0.5, X ? L - 1.2 : 0.06);
        kd(h, "box", K22.balc, X ? f[0]*(e + 0.22) : 0, fy + 0.15, X ? 0 : f[1]*(e + 0.22), X ? 0.45 : L + 0.45, 0.25, X ? L + 0.45 : 0.45);
        kd(h, "ibox", K22.col, X ? f[0]*(e + 0.42) : 0, fy + 0.95, X ? 0 : f[1]*(e + 0.42), X ? 0.06 : L + 0.4, 0.08, X ? L + 0.4 : 0.06); }
      [-1, 1].forEach(function(s2){ kd(H.near(cs, X ? f[0]*sx/2 : s2*sx/2, X ? s2*sz/2 : f[1]*sz/2), "box", K22.body,
        X ? f[0]*(e + 0.05) : s2*(L/2 - 0.3), y + sh/2, X ? s2*(L/2 - 0.3) : f[1]*(e + 0.05), X ? 0.1 : 0.6, sh, X ? 0.6 : 0.1); }); });
  }
  // S: a stone terrace storey (concrete, nx x nz piers, walls; weak-tip) and on its deck P.shells = [[x, z, h, w, d, lean]...] sail shells:
  // each a stack of 2 x 2 hidden concrete cores (P.th -> h) wearing a white half-dome leaning +x (decor) with a dark glass half-dome
  // inside. Light and brittle (CORE_SH): it is the slab's landing target, ~1/4 of the level.
  var CORE_SH = 0.14;
  MEMBERS.g7uShCore = Object.assign({}, MEMBERS.concrete || MEMBERS.bk || MEMBERS.wwall, { density:conD*CORE_SH, hide:true, shatter:3.0 });
  MATS.g7uShCore = MATS.concrete || MATS.bk;
  V5_PARTS.g7uShellHall = function(P){
    var n0 = blocks.length, hx = P.hx || 5.5, hz = P.hz || 6.0, th = P.th || 4.0, bg = P.bg || 264, chp = P.chp || 2;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", K22.terrD, 0, 0.12, 0, 2*hx + 1.4, 0.24, 2*hz + 1.4);
    // the terrace walls are decor on the piers (openSkin): as cpan members the 4 m terrace stood whole under the fallen slab (S 46 % down)
    var g = H.boxSt({ y0:0, h:th, hx:hx, hz:hz, nx:3, nz:3, pw:1.1, mw:0.9, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open",
      split:[2, 2], dk:0.5, tp:K22.terrD, td:K22.terr });
    openSkin(g, K22.terr).forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1];
      onF(w, "box", K22.terrD, 0, hh*0.42, L, 0.3, 0.1); onF(w, "box", K22.sGlass, 0, -hh*0.05, L*0.7, hh*0.45, 0.1); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*(P.dhp || 0.5); kd(d, "box", K22.shellD, d.spawn.x, th - 0.15, d.spawn.z, 2*d.half[0] + 0.2, 0.3, 2*d.half[2] + 0.2); });
    railRect(g.decks, 0, 0, th, hx + 0.05, hz + 0.05, 2.0, K22.shell);
    (P.shells || [[-1.5, 2.5, 20, 6.5, 6.0, 0.22], [1.5, -1.0, 17.5, 6.0, 5.5, 0.22], [3.5, -4.0, 14.5, 4.5, 4.0, 0.22]]).forEach(function(s, si){
      var x = s[0], z = s[1], h = s[2] - th, w = s[3], d = s[4], lean = s[5], ns = h > 12 ? 3 : 2, sh = h/ns, top = null;
      for(var k = 0; k < ns; k++){ var cw = w*(1 - 0.28*k/ns)*0.55, cd = d*(1 - 0.28*k/ns)*0.55;
        for(var i = 0; i < 2; i++) for(var j = 0; j < 2; j++){ var q = mem("g7uShCore", x + (i - 0.5)*cw/2 + k*sh*Math.tan(lean)*0.5, th + k*sh + sh/2, z + (j - 0.5)*cd/2, cw/2 - 0.02, sh - 0.02, cd/2 - 0.02, 1 + k, null, null, K22.shell);
          q.hp = q.hp0 = q.hp*chp; if(k === 0 && i === 0 && j === 0) top = q; if(k === ns - 1) top = q; } }
      var base0 = H.near(blocks.slice(n0).filter(function(b){ return b.key === "g7uShCore"; }), x, z);
      kq(base0, "dome", K22.shell, x + h*0.12, th + h/2, z, w, h, d, 0, 0, -lean);                                                                  // the sail
      kq(base0, "dome", K22.sGlass, x + h*0.12 - 0.5, th + h*0.42, z, w*0.82, h*0.8, d*0.82, 0, 0, -lean);                                          // glass inside
      kq(top, "box", K22.shellD, x + h*0.24, th + h*0.92, z, 0.5, 0.4, d*0.5, 0, 0, -lean); });                                                     // rib cap
    if(P.bg !== 0) bgSet(n0, bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // F: the ferry terminal, long along x: an open ground storey of P.nx x 2 concrete columns (P.gh high, pierTnt set in L.base), a heavy
  // deck, a brick storey (P.bh) with long glass bands, a roof slab and P.nt sawtooth roof ridges (decor prisms, ridges along z) to ~16 m.
  V5_PARTS.g7uFerry = function(P){
    var n0 = blocks.length, hx = P.hx || 8.0, hz = P.hz || 3.5, gh = P.gh || 5.5, bh = P.bh || 7.0, nx = P.nx || 4, nt = P.nt || 5, bg = P.bg || 265;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", K22.terrD, 0, 0.12, 0, 2*hx + 1.2, 0.24, 2*hz + 1.2);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nx, nz:2, pw:P.pw || 1.2, mw:P.pw || 1.2, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open",
      split:[2, 1], dk:0.6, tp:K22.fcol, td:K22.fcolD });
    g.piers.forEach(function(p){ kd(p, "box", K22.fcolD, p.spawn.x, 0.25, p.spawn.z, 2*p.half[0] + 0.2, 0.5, 2*p.half[2] + 0.2); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K22.fcolD, d.spawn.x, gh - 0.3, d.spawn.z, 2*d.half[0] + 0.3, 0.6, 2*d.half[2] + 0.3); });
    var u = H.boxSt({ y0:gh, h:bh, hx:hx, hz:hz, nx:nx, nz:2, pw:0.9, mw:0.8, fl:1, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
      split:[2, 1], dk:0.5, tp:K22.brickD, td:K22.froofD, tw:K22.brick });
    u.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*4; }); u.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*3; });
    u.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], lng = w.a1face === "z+" || w.a1face === "z-";
      onF(w, "box", K22.fcol, 0, hh*0.18, L, 0.18, 0.1);
      onF(w, "box", K22.fglass, 0, lng ? hh*0.02 : hh*0.1, L*0.84, lng ? hh*0.34 : hh*0.4, 0.1);
      if(lng) onF(w, "box", K22.fglass, 0, -hh*0.32, L*0.6, hh*0.16, 0.1); });
    var y = gh + bh, tops = u.decks;
    kd(H.near(tops, 0, 0), "box", K22.fcolD, 0, y + 0.1, 0, 2*hx + 0.6, 0.2, 2*hz + 0.6);
    for(var t = 0; t < nt; t++){ var rx = -hx + (t + 0.5)*2*hx/nt, ht = (P.rh || 3.3), h = H.near(tops, rx, 0);
      kq(h, "prism", t % 2 ? K22.froof : K22.froofD, rx, y + 0.2 + ht/2, 0, 2*hz + 0.4, ht, 2*hx/nt, Math.PI/2, 0, 0);                              // a sawtooth ridge along z
      kd(h, "box", K22.fglass, rx - hx/nt + 0.06, y + 0.2 + ht*0.45, 0, 0.08, ht*0.7, 2*hz - 0.2); }                                               // its glazed face
    bgSet(n0, bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U23 · Teal Curtain (slot 23, U-83 lô L21-25: on the ground, concrete + glass decor, normal, catalog U-99 #07 "wide base, break one
  // side together"): a 64 m teal glass office tower G (g7uPilotis P.curt: 16 x 10 m on 4 x 2 bare concrete columns, a dark recessed
  // lobby, a glass curtain wall with mullions and an aluminium band every 4 floors, a crown sloping up to -x with a light rig) and two
  // 3-storey cream / brick shop blocks A, B in front on +z (g7uBrickHouse P.flat). Spec unity/levels-gd/U23 (PA1, 2-ART.md §2-3).
  // Members as L21 (columns, transfer deck, hidden concrete core columns); all the glass is decor. No real names, no copied landmark.
  // ==================================================================================================================
  var K23 = { col:0xB4B8BC, colD:0x9EA3A8, colT:0xCBD5E1, lite:0xCBD5E1, body:0x9FB7B6, lobby:0x2E4A56, glass:0x2C8B8A, mull:0x7DD3CC,
    alu:0xE2E8F0, lamp:0xFFE3A3 };
  // the dark lobby glass box set 1.6 m inside the column line, under the transfer deck (decor on the deck)
  function curtLobby(g, sx, sz, gh){ var d = H.near(g.decks, 0, 0);
    kd(d, "box", K23.lobby, 0, (gh - 1.0)/2, 0, sx - 3.2, gh - 1.0, sz - 3.2);
    kd(d, "box", K23.alu, 0, gh - 1.1, 0, sx - 3.0, 0.2, sz - 3.0);
    for(var m = 0; m < 7; m++){ var u = -(sx - 3.2)/2 + (m + 0.5)*(sx - 3.2)/7; kd(d, "box", K23.colD, u, (gh - 1.0)/2, (sz - 3.2)/2 + 0.03, 0.12, gh - 1.0, 0.06); } }
  // one core section of the curtain wall: per face one glass pane per core column (riding that column), mullions every ~2 m, aluminium
  // corner posts, and an aluminium band at every 4th floor line (3.1 m floors from the deck at gh)
  function curtF(cs, y, sh, sx, sz, gh){
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, nc = X ? Math.round(sz/5) : Math.round(sx/4), nm = Math.round(L/2.0);
      var at = function(u){ return H.near(cs, X ? f[0]*sx/2 : u, X ? u : f[1]*sz/2); };
      for(var c = 0; c < nc; c++){ var u = -L/2 + (c + 0.5)*L/nc;
        kd(at(u), "box", K23.glass, X ? f[0]*(e + 0.03) : u, y + sh/2, X ? u : f[1]*(e + 0.03), X ? 0.06 : L/nc - 0.04, sh - 0.04, X ? L/nc - 0.04 : 0.06); }
      for(var m = 1; m < nm; m++){ var um = -L/2 + m*L/nm;
        kd(at(um), "box", K23.mull, X ? f[0]*(e + 0.1) : um, y + sh/2, X ? um : f[1]*(e + 0.1), X ? 0.12 : 0.1, sh, X ? 0.1 : 0.12); }
      [-1, 1].forEach(function(s2){ var uc = s2*(L/2 - 0.1); kd(at(uc), "box", K23.alu, X ? f[0]*(e + 0.08) : uc, y + sh/2, X ? uc : f[1]*(e + 0.08), X ? 0.2 : 0.25, sh, X ? 0.25 : 0.2); });
      for(var fl = Math.ceil((y - gh)/3.1 - 1e-6); gh + fl*3.1 < y + sh - 0.2; fl++){ if(fl % 4) continue; var fy = gh + fl*3.1;
        kd(at(0), "box", K23.alu, X ? f[0]*(e + 0.12) : 0, fy + 0.25, X ? 0 : f[1]*(e + 0.12), X ? 0.24 : L + 0.3, 0.5, X ? L + 0.3 : 0.24); } }); }
  // the crown: a roof edge, glass steps under an aluminium plate sloping up to -x (hc over the roof), a light rig on its high end
  function curtCrown(rf, y, sx, sz, hc){ var top = H.near(rf, 0, 0), ang = Math.atan2(hc, sx), ns = 4;
    kd(top, "box", K23.alu, 0, y + 0.15, 0, sx + 0.5, 0.3, sz + 0.5);
    for(var t = 0; t < ns; t++){ var xc = -sx/2 + (t + 0.5)*sx/ns, ht = hc*(1 - (t + 1)/ns) + 0.25;
      kd(H.near(rf, xc, 0), "box", K23.glass, xc, y + 0.3 + ht/2, 0, sx/ns - 0.05, ht, sz - 0.2); }
    kq(top, "box", K23.alu, 0, y + 0.3 + hc/2, 0, Math.hypot(sx, hc) + 0.3, 0.25, sz + 0.3, 0, 0, -ang);
    var hi = H.near(rf, -sx/2, 0), rx = -sx/2 + 0.6, ry = y + 0.3 + hc;
    [-1, 1].forEach(function(s2){ kd(hi, "box", K23.alu, rx, ry + 0.9, s2*(sz/2 - 0.8), 0.18, 1.8, 0.18); });
    kd(hi, "box", K23.alu, rx, ry + 1.75, 0, 0.16, 0.16, sz - 1.4); kd(hi, "box", K23.alu, rx, ry + 1.0, 0, 0.12, 0.12, sz - 1.4);
    for(var l = 0; l < 4; l++) kd(hi, "lit", K23.lamp, rx + 0.15, ry + 1.4, -sz/2 + 1.6 + l*(sz - 3.2)/3, 0.3, 0.3, 0.3); }

  // ==================================================================================================================
  // U24 · Civic Steps (slot 24, U-83 lô L21-25: on the ground, concrete + stone, HARD, catalog U-99 #04 "weak side hidden, turn the
  // camera" + #03 "a shield in front"): a 60 m concrete town-hall tower C (g7uPilotis P.civic: 10 x 14 m on 3 x 4 concrete columns, a
  // deep window grid, a thick cornice, a plain clock on x+) whose x+ front is a wide stone stair plinth S (P.steps, members of C on their
  // own bond group: they shield the x+ columns and go with C's ground storey when it comes down) and whose walled z+ / z- / x+ ground
  // faces hide their columns; only the x- back shows the bare columns (dark lobby behind). Two concrete office blocks O1, O2 behind it
  // on -x (g7uPilotis P.office) with an alley between them that lines up with the two middle x- columns. Spec unity/levels-gd/U24 (PA1).
  // No real names, no copied landmark.
  // ==================================================================================================================
  var K24 = { col:0x9CA3AF, colD:0x7F8792, colT:0xB0B6BE, body:0xC7C9CC, lite:0xD9DBDE, hole:0x3F4D5C, glass:0x3F4D5C, cor:0xA6ABB2,
    lobby:0x2B3542, wall:0xBFC2C6, wallD:0xA3A7AD, stone:0xD6D3CD, stoneD:0xB5B0A6, pole:0xE2E8F0 };
  var K24o = { col:0xA9B2BC, colD:0x8D96A1, colT:0xC3CBD3, body:0xBAC4CE, lite:0xD5DCE3, hole:0x64748B, glass:0x475569, cor:0x9AA5B1,
    lobby:0x334155, wall:0xBAC4CE, wallD:0x9AA5B1 };
  var CORE_ST = 0.2;   // a hollow stone stair: S is ~7 % of the level, not a 10 m stub of solid stone (score: 0.4 x height / tallest)
  MEMBERS.g7uStep = Object.assign({}, MEMBERS.stone || MEMBERS.concrete, { density:((MEMBERS.stone && MEMBERS.stone.density) || 2200)*CORE_ST, shatter:4 });
  MATS.g7uStep = MATS.stone || MATS.concrete;
  // the ground storey of C: solid concrete walls (decor) between the columns of z+ / z- / x+, every half bay riding its nearer column
  // (a TNT tapped on a wall sits on that column, as on the web's member raycast); x- stays open over a dark lobby box 1.6 m inside.
  // U-350 (b) (Lead 02/01: "make the load-bearing part visibly solid, no hidden hp"): P.wallK = k -> every column that carries one of
  // these walls (the three walled faces, the two x- corners too: their z+ / z- wall rides them) takes k x the hp (b.hpK, build.js
  // U-98, after the base rule's pierTnt). Only the bare columns of the x- back that no wall touches (the middle two) keep the plain hp.
  function civicGround(g, sx, sz, gh, P){ var d = H.near(g.decks, 0, 0), hh = gh - 1.05, K = K24;
    kd(d, "box", K.lobby, 0.6, hh/2, 0, sx - 2.0, hh, sz - 3.0);                                                                                 // dark lobby (seen through the x- row)
    for(var m = 0; m < 6; m++){ var u = -(sz - 3.0)/2 + (m + 0.5)*(sz - 3.0)/6; kd(d, "box", K.colD, -sx/2 + 1.57, hh/2, u, 0.06, hh, 0.12); }   // lobby mullions
    [[0, 1], [0, -1], [1, 0]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2 - 0.2,
      col = g.piers.filter(function(p){ return X ? Math.abs(p.a1x - f[0]*Math.abs(p.a1x)) < 0.01 && Math.abs(Math.abs(p.a1x) - (sx/2 - p.half[0])) < 0.01 : Math.abs(Math.abs(p.a1z) - (sz/2 - p.half[2])) < 0.01 && Math.sign(p.a1z) === f[1]; })
        .sort(function(a, b){ return X ? a.a1z - b.a1z : a.a1x - b.a1x; });
      if(P && P.wallK && col.length > 1) col.forEach(function(p){ p.hpK = P.wallK; });
      for(var i = 0; i + 1 < col.length; i++){ var a = col[i], b = col[i + 1], ua = X ? a.a1z + a.half[2] : a.a1x + a.half[0], ub = X ? b.a1z - b.half[2] : b.a1x - b.half[0], um = (ua + ub)/2;
        [[a, ua, um], [b, um, ub]].forEach(function(q){ var c = (q[1] + q[2])/2, L = q[2] - q[1] - 0.02;
          kd(q[0], "box", K.wall, X ? f[0]*e : c, hh/2, X ? c : f[1]*e, X ? 0.4 : L, hh, X ? L : 0.4);
          kd(q[0], "box", K.wallD, X ? f[0]*(e + 0.21) : c, hh - 0.4, X ? c : f[1]*(e + 0.21), X ? 0.06 : L, 0.3, X ? L : 0.06);                   // a reveal line under the deck
          kd(q[0], "box", K.wallD, X ? f[0]*(e + 0.21) : c, 0.35, X ? c : f[1]*(e + 0.21), X ? 0.06 : L, 0.7, X ? L : 0.06); }); } });            // plinth band
    g.piers.forEach(function(p){ kd(p, "box", K.colD, p.spawn.x, 0.25, p.spawn.z, 2*p.half[0] + 0.2, 0.5, 2*p.half[2] + 0.2); }); }
  // O1 / O2 ground storey: a glass lobby set 1.2 m in, behind the bare columns
  function officeLobby(g, sx, sz, gh){ var d = H.near(g.decks, 0, 0), hh = gh - 1.05;
    kd(d, "box", K24o.lobby, 0, hh/2, 0, sx - 2.4, hh, sz - 2.4); kd(d, "box", K24o.lite, 0, hh - 0.05, 0, sx - 2.2, 0.15, sz - 2.2);
    g.piers.forEach(function(p){ kd(p, "box", K24o.colD, p.spawn.x, 0.25, p.spawn.z, 2*p.half[0] + 0.2, 0.5, 2*p.half[2] + 0.2); }); }
  // U-200 / U-211 (Khai 22/12: no four-leg stilts from L7): P.gwall closes the ground storey of a g7uPilotis building with DECOR walls
  // between its columns (as L5's skinOpen / L24's civicGround: each half panel rides on its column, so the physics is the column grid's,
  // a blast on a wall still hits the column behind it). Faces in P.gwall.shop (default ["z+"]) are glass shop fronts (a dark pane, mullions,
  // a knee band), the others plain concrete walls with a plinth and a reveal under the deck.
  function groundWall(g, KP, gh, o){
    var hh = gh - 1.05, shop = (o && o.shop) || ["z+"], P = g.piers, e2 = 0.05, only = o && o.faces;
    var xs = P.map(function(p){ return p.spawn.x; }), zs = P.map(function(p){ return p.spawn.z; });
    // U-236 L42 (o.faces): wall only those ground faces (the rest stay bare columns: the one bare back court of L40-49, U-211)
    [["z+", Math.max.apply(null, zs), 1], ["z-", Math.min.apply(null, zs), -1], ["x+", Math.max.apply(null, xs), 1], ["x-", Math.min.apply(null, xs), -1]].forEach(function(f){
      if(only && only.indexOf(f[0]) < 0) return;
      var ax = f[0].charAt(0) === "z", line = P.filter(function(p){ return Math.abs((ax ? p.spawn.z : p.spawn.x) - f[1]) < 0.01; })
        .sort(function(a, b){ return ax ? a.spawn.x - b.spawn.x : a.spawn.z - b.spawn.z; }), gl = shop.indexOf(f[0]) >= 0;
      for(var i = 0; i + 1 < line.length; i++){ var a = line[i], b = line[i + 1], ha = ax ? a.half[2] : a.half[0];
        var u0 = ax ? a.spawn.x + a.half[0] : a.spawn.z + a.half[2], u1 = ax ? b.spawn.x - b.half[0] : b.spawn.z - b.half[2], um = (u0 + u1)/2;
        var w = f[1] + f[2]*(ha - 0.2);
        [[a, u0, um], [b, um, u1]].forEach(function(q){ var c = (q[1] + q[2])/2, L = q[2] - q[1] - 0.02, h = q[0];
          var B = function(col, wo, y, hy, t){ kd(h, "box", col, ax ? c : w + f[2]*wo, y, ax ? w + f[2]*wo : c, ax ? L : t, hy, ax ? t : L); };
          if(gl){ B(KP.colD, 0, 0.35, 0.7, 0.4);                                                                   // knee band
            B(KP.glass, 0.1, (0.7 + hh)/2, hh - 0.7, 0.08);                                                       // the shop pane
            var n = Math.max(2, Math.round(L/1.3));
            for(var m = 1; m < n; m++){ var u = q[1] + m*L/n; kd(h, "ibox", KP.colT, ax ? u : w + f[2]*0.16, (0.7 + hh)/2, ax ? w + f[2]*0.16 : u, ax ? 0.08 : 0.06, hh - 0.7, ax ? 0.06 : 0.08); }
            B(KP.colT, 0.12, hh - 0.25, 0.5, 0.2); }                                                               // the fascia over the pane
          else { B(KP.colT, 0, hh/2, hh, 0.4); B(KP.colD, 0.21 + e2, hh - 0.4, 0.3, 0.06); B(KP.colD, 0.21 + e2, 0.35, 0.7, 0.06); } }); } });
  }
  // the cornice: a thick dark band round the roof (hc high, 0.8 m out), a roof slab, a plant box and two vents (decor on the top core)
  function civicCrown(rf, y, sx, sz, hc, K){ var top = H.near(rf, 0, 0);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], h = H.near(rf, f[0]*sx/2, f[1]*sz/2);
      kd(h, "box", K.cor, X ? f[0]*(sx/2 + 0.4) : 0, y + hc/2 - 0.3, X ? 0 : f[1]*(sz/2 + 0.4), X ? 0.8 : sx + 1.6, hc, X ? sz + 1.6 : 0.8);
      kd(h, "box", K.lite, X ? f[0]*(sx/2 + 0.82) : 0, y - 0.35, X ? 0 : f[1]*(sz/2 + 0.82), X ? 0.06 : sx + 1.66, 0.25, X ? sz + 1.66 : 0.06); });
    kd(top, "box", K.colD, 0, y + 0.1, 0, sx, 0.2, sz);
    kd(top, "box", K.colT, -sx*0.12, y + hc*0.5 + 0.4, -sz*0.1, sx*0.45, hc + 0.4, sz*0.42);                                                     // plant box
    [[0.3, 0.3], [0.3, -0.32]].forEach(function(v){ kd(top, "box", K.hole, sx*v[0], y + 0.9, sz*v[1], 1.0, 1.4, 1.0); }); }
  // S: the stone stair plinth on x+ (part frame: from x = hx outwards P.steps[0] m, 2*P.steps[1] m along z, P.steps[2] m high) in 3 flights,
  // each a slab split in P.steps[3] along z: the top flight against the tower. Members key g7uStep (hollow stone), floor 0 like C's columns
  // (the base rule takes them as C's ground skin: when C's floors are down they go too), bond group bgS (glued to each other, not to C).
  function civicSteps(P, hx, hz, bgS){ var n1 = blocks.length, w = P.steps[0], hzS = P.steps[1], h = P.steps[2], nz = P.steps[3] || 3, nf = 3, k, j, S = [];
    for(k = 0; k < nf; k++){ var x0 = hx + 0.03, x1 = hx + w*(nf - k)/nf, y0 = k*h/nf, dz = 2*hzS/nz;
      for(j = 0; j < nz; j++){ var q = mem("g7uStep", (x0 + x1)/2, y0 + h/nf/2, -hzS + (j + 0.5)*dz, x1 - x0, h/nf - 0.02, dz - 0.02, 0, null, null, K24.stone); S.push(q);
        for(var t = 0; t < 4; t++){ var tx = x1 - (t + 0.5)*(w/nf)/4; if(tx < hx + 0.3) break;                                                    // stair treads on the flight's top
          kd(q, "box", t % 2 ? K24.stone : K24.stoneD, tx, y0 + h/nf + 0.03, -hzS + (j + 0.5)*dz, 0.1, 0.06, dz - 0.1); }
        kd(q, "box", K24.stoneD, x1 + 0.03, y0 + h/nf*0.5, -hzS + (j + 0.5)*dz, 0.06, h/nf*0.85, dz - 0.3); } }                                   // the riser face
    [-1, 1].forEach(function(sg){ var q = H.near(S, hx + w*0.5, sg*hzS);                                                                         // wing walls (decor)
      kd(q, "box", K24.stoneD, hx + w/2, h*0.5, sg*(hzS + 0.2), w, h, 0.4); });
    var low = S.filter(function(q){ return q.spawn.y < h/nf; });
    [-0.75, -0.25, 0.25, 0.75].forEach(function(v){ var q = H.near(low, hx + w - 0.8, v*hzS*1.6), z = v*hzS*1.6;                                  // 4 bare flag poles (no flags)
      kd(q, "icyl", K24.pole, hx + w - 0.8, h/nf + 4.0, z, 0.16, 8.0, 0.16); kd(q, "sph", K24.pole, hx + w - 0.8, h/nf + 8.1, z, 0.32, 0.32, 0.32); });
    bgSet(n1, bgS); }

  // ==================================================================================================================
  // U25 · Tram Depot (slot 25, U-83 lô L21-25: on the ground, concrete + brick, teaches the red drums): a 62 m concrete clock tower D
  // (g7uPilotis P.tram: 9 x 9 m on 2 x 2 bare concrete columns 10 m high, fin grid, plain clocks on x+ / z+, a square water tank on legs
  // on the roof) with two pairs of red fuel drums by its x+ columns; a brick tram shed Y with a sawtooth glass roof (g7uBrickHouse P.saw)
  // on +x where D lands; a brick rail house R on +z with a third pair of drums by its x+ z+ pier. Spec unity/levels-gd/U25 (PA1).
  // The drums are the web's L.tanks prop (key "tank": volatile, cooks off, the base rule skips props), placed by the part (P.drums).
  // No real names, no copied landmark.
  // ==================================================================================================================
  var K25 = { col:0x9CA3AF, colD:0x7F8792, colT:0xB4B9C0, body:0xC9C5BC, lite:0xDEDAD0, hole:0x5B6573, glass:0x55707F,
    tank:0x64748B, tankD:0x4B5563, band:0x374151, brick:0xBA4F37, brickD:0x8C3424, roofG:0x7DD3FC, stone:0xD8D2C4 };
  // P.drums = [[x, z], ...] (part frame): red drums standing on the ground, P.dd across, P.dh high (the web's L.tanks: 0.9 x 1.2)
  function drums(P){ var d = P.dd || 0.9, h = P.dh || 1.2; (P.drums || []).forEach(function(q){ addBlock(q[0], h/2, q[1], d, h, d, "tank", {floor:0}); }); }
  // the roof of D: a slab, a parapet, four short legs and a square water tank (t[0] wide, t[1] high) with steel bands, a lid and a ladder
  function tramCrown(rf, y, sx, sz, t){ var top = H.near(rf, 0, 0), tw = t[0], th = t[1], y1 = y + 1.6, K = K25;
    kd(top, "box", K.lite, 0, y + 0.15, 0, sx + 0.9, 0.3, sz + 0.9);
    railRect(rf, 0, 0, y + 0.3, sx/2 + 0.2, sz/2 + 0.2, 2.0, K.lite);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(H.near(rf, q[0]*sx/2, q[1]*sz/2), "box", K.tankD, q[0]*(tw/2 - 0.5), y + 0.95, q[1]*(tw/2 - 0.5), 0.6, 1.3, 0.6); });
    kd(top, "box", K.tankD, 0, y1 - 0.1, 0, tw + 0.2, 0.2, tw + 0.2);
    kd(top, "box", K.tank, 0, y1 + th/2, 0, tw, th, tw);
    for(var b = 0; b < 3; b++) kd(top, "box", K.band, 0, y1 + (b + 0.5)*th/3, 0, tw + 0.14, 0.3, tw + 0.14);
    kd(top, "box", K.tankD, 0, y1 + th + 0.15, 0, tw + 0.4, 0.3, tw + 0.4);
    [-0.3, 0.3].forEach(function(u){ kd(top, "ibox", K.band, tw/2 + 0.25, y1 + th/2, u, 0.08, th, 0.08); });                                       // ladder rails (x+)
    for(var r = 0; r < 8; r++) kd(top, "ibox", K.band, tw/2 + 0.25, y1 + (r + 0.5)*th/8, 0, 0.08, 0.06, 0.6); }

  // ==================================================================================================================
  // U26 · Harbour Control (slot 26, U-83 lô L26-30: on the ground, concrete, normal, catalog U-99 #05 "a blue building blocks the easy
  // way" + #01 "stack TNT on a concrete column"): a 62 m concrete harbour control tower H (g7uPilotis P.harb: 9 x 8 m on 2 x 2 bare
  // concrete columns, the fin grid, a glass control cab wider than the shaft on top, a radar mast) beside two container warehouses
  // K1 / K2 on +x (g7uBrickHouse P.flat + P.cont: stacked containers on the flat roof) and a blue clinic (keep6) behind it on +z.
  // Spec unity/levels-gd/U26 (PA a). The cab and the containers are decor riding the top deck / the roof decks (the spec's light
  // physical containers: off for now, see levels.js). No real names, no copied landmark.
  // ==================================================================================================================
  var K26 = { cab:0x5B8FB0, cabD:0x2F4F66, frame:0xE6E1D7, mast:0x6B7280, radar:0xF1F5F9, red:0xD9473A,
    cont:[0xC8473A, 0x2F7DB5, 0xE0A93A, 0x3F9A6B, 0xD9733A] };
  // the cab: a deck slab overhanging the shaft by c[0] each side, a sloped-look glass box c[1] high (dark lower band, glass, white
  // mullions), a roof slab, then a radar mast with a bar antenna (all decor on the top section, it falls with the shaft)
  function harbCrown(rf, y, sx, sz, c){ var top = H.near(rf, 0, 0), o = c[0], h = c[1], wx = sx + 2*o, wz = sz + 2*o, K = K26, i;
    kd(top, "box", K21.lite, 0, y + 0.25, 0, wx + 0.4, 0.5, wz + 0.4);
    kd(top, "box", K.cabD, 0, y + 0.5 + 0.5, 0, wx, 1.0, wz);
    kd(top, "box", K.cab, 0, y + 1.5 + (h - 1.0)/2, 0, wx - 0.1, h - 1.0, wz - 0.1);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], L = X ? wz : wx, nb = Math.round(L/2.2);
      for(i = 0; i <= nb; i++){ var u = -L/2 + i*L/nb; kd(H.near(rf, X ? f[0]*sx/2 : u, X ? u : f[1]*sz/2), "box", K.frame, X ? f[0]*(wx/2 + 0.02) : u, y + 1.5 + (h - 1.0)/2, X ? u : f[1]*(wz/2 + 0.02), X ? 0.12 : 0.25, h - 1.0, X ? 0.25 : 0.12); } });
    kd(top, "box", K.frame, 0, y + 0.5 + h + 0.3, 0, wx + 0.8, 0.6, wz + 0.8);
    kd(top, "box", K21.colT, -1.0, y + 0.5 + h + 1.2, -0.8, 3.6, 1.2, 3.2);
    kd(top, "icyl", K.mast, 1.6, y + 0.5 + h + 2.6, 1.2, 0.35, 4.0, 0.35);
    kd(top, "box", K.radar, 1.6, y + 0.5 + h + 4.7, 1.2, 4.2, 0.35, 0.7);
    kd(top, "box", K.red, 1.6, y + 0.5 + h + 5.0, 1.2, 0.4, 0.3, 0.4); }
  // containers on a flat roof: P.cont = [[x, z, colour index, layer, along z?], ...] (part frame), 6.0 x 2.5 x 2.4 m, ribbed doors
  function contStack(td, y, P){ (P.cont || []).forEach(function(q){ var X = !q[4], c = K26.cont[q[2] % K26.cont.length], cy = y + 0.3 + q[3]*2.55 + 1.25, h = H.near(td, q[0], q[1]);
    kd(h, "box", c, q[0], cy, q[1], X ? 6.0 : 2.4, 2.5, X ? 2.4 : 6.0);
    for(var r = 0; r < 5; r++){ var u = -2.4 + r*1.2; kd(h, "box", 0x1F2937, q[0] + (X ? u : 0), cy, q[1] + (X ? 0 : u), X ? 0.08 : 2.46, 2.3, X ? 2.46 : 0.08); } }); }

  // ==================================================================================================================
  // U27 · Crown Exchange (slot 27, U-83 lô L26-30: on the ground, concrete + glass, normal, catalog U-99 #08 "a big light block in front
  // vs a small core" + #11 "a heavy top off centre"): a 64 m concrete exchange tower X (g7uPilotis P.xch: 9 x 10 m on 2 x 2 bare concrete
  // columns 8 m high, fin grid, a solid concrete crown 10 m high that overhangs P.ov 5 m on +x: one member with real mass, so the
  // tower's centre of mass leans +x) tips +x along a wide low glass hall G (g7uBrickHouse P.glz: brittle walls dressed as glass) and
  // clips the annex A (g7uPilotis P.office). Spec unity/levels-gd/U27 (PA1). No real names, no copied landmark, no letters.
  // ==================================================================================================================
  var K27 = { col:0x94A3B8, colD:0x7F8792, colT:0xA8B0BA, body:0xD6D3CD, lite:0xE7E5E0, hole:0x334155, glass:0x456E8D,
    crown:0x9CA3AF, crownD:0x64748B, slit:0x334155, hall:0x7DD3FC, hallD:0x0284C7, frame:0xCBD5E1 };
  // the crown: solid concrete (CROWN_D x the concrete density; the shaft core is CORE_PT 0.16) -> about 45 % of X, top-heavy and off centre
  var CROWN_D = 0.4;
  MEMBERS.g7uXcCrown = Object.assign({}, MEMBERS.g7uPtCore, { density:conD*CROWN_D, hide:true, shatter:3.5 }); MATS.g7uXcCrown = MATS.g7uPtCore;
  // rf = the top core section, y = its top; the member spans the shaft plus ov on +x (its centre ov/2 off the shaft axis, still over it)
  // U-236 L47 (P.pal): the crown reads the level palette too (decor only; crownL = the coping / pinnacle trim, default K.lite); no P.pal:
  // K27 as before (L27 byte for byte)
  function xchCrown(rf, y, sx, sz, P, fl){ var ov = P.ov != null ? P.ov : 5.0, ch = P.ch || 10.0, wx = sx + ov, cx = ov/2, K = P.pal ? Object.assign({}, K27, P.pal) : K27, KL = K.crownL || K.lite;
    var cr = mem("g7uXcCrown", cx, y + ch/2, 0, wx - 0.02, ch - 0.02, sz - 0.02, fl, null, null, K.crown);
    cr.hp = cr.hp0 = cr.hp*(P.chp || 8);
    kd(cr, "box", K.crown, cx, y + ch/2 + 0.4, 0, wx, ch - 0.8, sz);                                                                    // the solid block
    if(!P.brk){ kd(cr, "box", K.crownD, cx, y + 0.4, 0, wx + 0.3, 0.8, sz + 0.3);                                                        // dark base band (reads the overhang)
      kd(cr, "box", KL, cx, y + ch - 0.25, 0, wx + 0.4, 0.5, sz + 0.4); }                                                               // coping
    else xchBrackets(cr, y, sx, sz, ov, ch, cx, wx, P.brk, K);
    // tall window slits on every face (decor), ~1.5 m apart
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], L = X ? sz : wx, e = X ? (f[0] > 0 ? cx + wx/2 : cx - wx/2) : f[1]*sz/2, n = Math.max(3, Math.round(L/1.5));
      for(var m = 0; m < n; m++){ var u = -L/2 + (m + 0.5)*L/n;
        kd(cr, "ibox", K.slit, X ? e + f[0]*0.04 : cx + u, y + ch/2 + 0.3, X ? u : e + f[1]*0.04, X ? 0.08 : 0.42, ch - 3.0, X ? 0.42 : 0.08); } });
    if(P.brk) return cr;                                                                                                                 // U-209: the stepped top replaces the plant box + mast
    kd(cr, "box", K.colT, cx - 2.0, y + ch + 0.6, -1.5, 3.2, 1.2, 3.0);                                                                  // plant box
    kd(cr, "icyl", K.crownD, cx + 2.5, y + ch + 1.5, 1.5, 0.25, 3.0, 0.25);                                                              // mast
    kd(cr, "sph", 0xEF4444, cx + 2.5, y + ch + 3.1, 1.5, 0.3, 0.3, 0.3);                                                                 // warning light
    return cr; }
  // U-209 (Khai 22/12: the crown read as a lid dropped on the shaft, overhanging for no reason). Decor only on the crown member (its box,
  // mass and hp are unchanged, so the lesson and the difficulty stay): (1) the base band and coping sit flush with the shaft on x- / z+ /
  // z- (no lip all round), the dark band only under the +x overhang (its soffit); (2) visible concrete brackets carry the overhang:
  // P.brk diagonal struts from the shaft's x+ face (below the crown) out to the overhang's tip, each under an outrigger beam; (3) the
  // top steps in over the shaft axis (two setback tiers + a short mast), so the crown reads as the tower's head, heavy on one side.
  function xchBrackets(cr, y, sx, sz, ov, ch, cx, wx, nb, KC){ var K = KC || K27, KL = K.crownL || K.lite, e = sx/2 + 0.64, tip = sx/2 + ov - 0.35, dh = Math.min(5.5, 0.9*ov);
    kd(cr, "box", K.crown, cx, y + 0.4, 0, wx, 0.8, sz);                                                                                   // base band, flush
    kd(cr, "box", K.crownD, sx/2 + ov/2 + 0.32, y + 0.04, 0, ov - 0.64, 0.08, sz - 0.1);                                                   // soffit (shadow) under the overhang
    kd(cr, "box", KL, cx, y + ch - 0.2, 0, wx + 0.12, 0.4, sz + 0.12);                                                                   // coping, near flush
    var L = Math.hypot(tip - e, dh), ang = Math.atan2(dh, tip - e);
    for(var i = 0; i < nb; i++){ var z = -sz/2 + (i + 0.5)*sz/nb;
      kd(cr, "box", K.crown, (e + tip)/2 + 0.1, y - 0.3, z, tip - e + 0.2, 0.6, 0.6);                                                       // outrigger beam under the crown
      kq(cr, "box", K.crown, (e + tip)/2, y - dh/2 - 0.2, z, L + 0.3, 0.6, 0.55, 0, 0, ang);                                                // the strut, foot on the shaft face
      kd(cr, "box", K.crownD, e + 0.15, y - dh - 0.2, z, 0.3, 1.0, 0.9); }                                                                  // foot plate on the shaft
    var t1 = Math.min(sx, sz) - 1.2, t2 = t1 - 2.6;                                                                                          // the stepped head, centred on the shaft axis
    kd(cr, "box", K.crown, 0, y + ch + 0.9, 0, t1, 1.8, t1 + Math.abs(sz - sx));
    kd(cr, "box", KL, 0, y + ch + 1.85, 0, t1 + 0.2, 0.3, t1 + Math.abs(sz - sx) + 0.2);
    kd(cr, "box", K.crown, 0, y + ch + 2.6, 0, t2, 1.4, t2 + Math.abs(sz - sx));
    kd(cr, "box", KL, 0, y + ch + 3.4, 0, t2 + 0.2, 0.25, t2 + Math.abs(sz - sx) + 0.2);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){                                                                              // four corner pinnacles on the first tier
      kd(cr, "box", KL, q[0]*(t1/2 - 0.35), y + ch + 2.35, q[1]*((t1 + Math.abs(sz - sx))/2 - 0.35), 0.5, 0.7, 0.5); });
    kd(cr, "icyl", K.crownD, 0, y + ch + 3.85, 0, 0.22, 0.7, 0.22);                                                                        // short mast
    kd(cr, "sph", 0xEF4444, 0, y + ch + 4.3, 0, 0.3, 0.3, 0.3); }                                                                         // warning light
  // glass hall walls (g7uBrickHouse P.glz): each wall member wears a sky-blue pane, white mullions every ~1.5 m and a sill (decor);
  // the piers wear a plain concrete casing (P.tp) instead of the stone quoins
  function glzF(st, P){ var K = K27;
    st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], n = Math.max(2, Math.round(L/1.5));
      onF(w, "box", P.gc || K.hall, 0, 0.1, L - 0.1, hh - 0.5, 0.06);
      for(var m = 1; m < n; m++) onF(w, "box", K.frame, -L/2 + m*L/n, 0.1, 0.12, hh - 0.5, 0.12);
      onF(w, "box", K.hallD, 0, -hh/2 + 0.3, L, 0.4, 0.14); onF(w, "box", K.frame, 0, hh/2 - 0.15, L, 0.3, 0.14); }); }

  // ==================================================================================================================
  // U28 · Tank Farm (slot 28, U-83 lô L26-30: on the ground, concrete + brick + red drums + a blue building, HARD, catalog U-99 #09 "red
  // drums inside the core" + #03 "a shield in front" + #05): a 62 m concrete process tower P (g7uPilotis P.ind: 10 x 10 m on 2 x 2 thick
  // columns, pierTnt 2.7, two standpipes and three grating platforms as decor) with three red drums round the inner corner of each x+
  // column, behind a low brick pump house W; two round fuel tanks T1, T2 (g7uFuelTank) on +x; a blue control room B on
  // +z next to a brick water tower WT with two trap drums at its foot on the B side. Spec unity/levels-gd/U28 (PA1). No names, no logos.
  // ==================================================================================================================
  var K28 = { col:0x94A3B8, colD:0x7F8792, colT:0xA8B0BA, body:0xC7C9CC, lite:0xDADCDF, hole:0x334155, glass:0x475569, pipe:0x475569,
    grate:0x475569, rail:0xF59E0B, tank:0xE8EDF2, tankB:0xB8C2CC, stair:0x475569, padC:0x9CA3AF, wt:0x8C9AA6 };
  // P.ind dress: two standpipes up the z+ face (a segment per section), grating platforms with a yellow rail at P.plat heights
  function indDress(secs, sx, sz, gh, sh, yTop){ var K = K28, ns = secs.length;
    for(var k = 0; k < ns; k++){ var y0 = gh + k*sh, cs = secs[k];
      [-sx*0.28, sx*0.18].forEach(function(u){ var hh = H.near(cs, u, sz/2);
        kd(hh, "icyl", K.pipe, u, y0 + sh/2, sz/2 + 0.75, 0.8, sh, 0.8);
        kd(hh, "icyl", K.colD, u, y0 + 0.3, sz/2 + 0.75, 1.1, 0.25, 1.1);
        kd(hh, "box", K.colD, u, y0 + sh*0.5, sz/2 + 0.3, 0.3, 0.3, 0.6); }); }
    [24, 40, 54].forEach(function(py){ if(py > yTop - 1) return; var k = Math.min(ns - 1, Math.max(0, Math.floor((py - gh)/sh))), cs = secs[k], o = 1.3;
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], L = (X ? sz : sx) + 2*o, hh = H.near(cs, X ? f[0]*sx/2 : 0, X ? 0 : f[1]*sz/2);
        kd(hh, "box", K.grate, X ? f[0]*(sx/2 + o/2) : 0, py, X ? 0 : f[1]*(sz/2 + o/2), X ? o : L, 0.15, X ? L : o);
        kd(hh, "box", K.rail, X ? f[0]*(sx/2 + o) : 0, py + 1.0, X ? 0 : f[1]*(sz/2 + o), X ? 0.08 : L, 0.08, X ? L : 0.08);
        for(var r = 0; r <= 4; r++){ var u = -L/2 + r*L/4; kd(hh, "ibox", K.rail, X ? f[0]*(sx/2 + o) : u, py + 0.5, X ? u : f[1]*(sz/2 + o), 0.08, 1.0, 0.08); } }); }); }
  // a round water tank on four legs on a flat roof (decor on the top decks td; y = the roof top, w = tank diameter)
  function wtkTop(td, y, w){ var K = K28, t = H.near(td, 0, 0);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(H.near(td, q[0], q[1]), "box", K.pipe, q[0]*w*0.3, y + 1.0, q[1]*w*0.3, 0.25, 2.0, 0.25); });
    kd(t, "icyl", K.wt, 0, y + 2.0 + w*0.45, 0, w, w*0.9, w); kd(t, "cone", K.pipe, 0, y + 2.1 + w*0.9 + 0.35, 0, w + 0.2, 0.7, w + 0.2);
    kd(t, "icyl", K.pipe, 0, y + 2.0 + w*0.3, 0, w + 0.1, 0.2, w + 0.1); }
  // T1, T2: a round fuel tank on the ground. P.D diameter, P.h height (P.rh of it a low dome), P.ns stacked hidden core sections
  // (inscribed squares, floors 1.. so no base rule: physics only), the drum, seams, a dome and a spiral stair as decor.
  // TANK_D x the concrete density (a hollow steel / concrete shell holding fuel), hp x P.chp (default 2: 2 TNT on the bottom ring)
  var TANK_D = 0.5;
  MEMBERS.g7uTkCore = Object.assign({}, MEMBERS.g7uPtCore, { density:conD*TANK_D, hide:true, shatter:3.5 }); MATS.g7uTkCore = MATS.g7uPtCore;
  // P.lite: a lighter shell (TANK_DL): the tank the tower lands on (a heavy one outweighs the tower's hidden core boxes, which then shatter on it)
  var TANK_DL = 0.2;
  MEMBERS.g7uTkCoreL = Object.assign({}, MEMBERS.g7uTkCore, { density:conD*TANK_DL }); MATS.g7uTkCoreL = MATS.g7uPtCore;
  V5_PARTS.g7uFuelTank = function(P){
    var n0 = blocks.length, D = P.D || 9.0, Ht = P.h || 16.0, ns = P.ns || 3, rH = P.rh || 2.0, bh = Ht - rH, s = D/Math.SQRT2, sh = bh/ns, y = 0, K = K28, secs = [];
    var base = addBlock(0, -0.25, 0, D + 0.6, 0.5, D + 0.6, "base", {anchor:true}); kd(base, "cyl", K.padC, 0, 0.1, 0, D + 1.2, 0.2, D + 1.2);
    for(var k = 0; k < ns; k++){ var c = mem(P.lite ? "g7uTkCoreL" : "g7uTkCore", 0, y + sh/2, 0, s - 0.02, sh - 0.02, s - 0.02, 1 + k, null, null, K.tank);
      c.hp = c.hp0 = c.hp*(P.chp || 2); secs.push(c);
      kd(c, "icyl", K.tank, 0, y + sh/2, 0, D, sh, D);
      y += sh; kd(c, "icyl", K.tankB, 0, y - 0.15, 0, D + 0.16, 0.3, D + 0.16); }                                                       // seam band
    var top = secs[ns - 1];
    kd(top, "sph", K.tank, 0, bh - 0.05, 0, D - 0.1, 2*rH, D - 0.1);                                                                      // low dome
    kd(top, "icyl", K.pipe, 0, bh + rH + 0.2, 0, 1.0, 0.5, 1.0);                                                                          // vent
    // spiral stair (decor): treads round the drum, a rail post every 3rd tread
    var nt = Math.max(8, Math.round(bh/0.75)), a0 = (P.a0 || 0)*Math.PI/180;
    for(var t = 0; t < nt; t++){ var a = a0 + t*1.6*Math.PI/nt, yy = 0.4 + t*(bh - 0.8)/nt, hs = secs[Math.min(ns - 1, Math.floor(yy/sh))], R = D/2 + 0.45;
      kd(hs, "ibox", K.stair, Math.sin(a)*R, yy, Math.cos(a)*R, 0.9, 0.12, 0.9, 0, a, 0);
      if(t % 3 === 0) kd(hs, "ibox", K.rail, Math.sin(a)*(R + 0.42), yy + 0.5, Math.cos(a)*(R + 0.42), 0.06, 1.0, 0.06); }
    bgSet(n0, P.bg || 341);
    return { w:D + 1.2, d:D + 1.2 };
  };

  // ==================================================================================================================
  // U12 · Tiered Pagoda (slot 12, U-83 / U-76: on the ground, brick + timber, normal level): a five-tier pagoda (cream plastered brick
  // body, red timber posts, a heavy curved tiled roof on every tier, a bronze ringed spire to ~45 m) on stone steps, a shrine hall H on
  // its +x side and a bell pavilion B on its +z side. Spec unity/levels-gd/U12 (PA1). Two right ways to fall: four TNT on the x+ mid pier
  // and it falls +x onto H, on the z+ mid pier +z onto B; TNT spread round all four faces drops the ground ring and it sinks in place.
  // Members: a 3 x 3 pier ground storey (P.hx x P.hz, P.th - P.rt high), then per tier a wide heavy roof slab (P.rt thick, P.ov past the
  // body each side: hidden, the curved roof is decor) and above it P.cols x P.cols hidden core columns of the next, narrower tier
  // (P.w0 -> P.w1 wide). Tiers are body groups P.grp (default ground + 2nd + 3rd / 4th + 5th): the top part leaves in a layer when it
  // lands. Web 19/12: [0, 0, 1, 1, 2] left the ground deck + first roof sitting on the hinge piers (the 2nd tier, a separate block, lay
  // under its near edge: P 86 % down, spread avg 90.3); one bigger lower group pulls the deck over (avg 93.9 with the core shatter 5).
  // ==================================================================================================================
  var K12 = { wall:0xEAE2D0, wallD:0xCFC3AA, stone:0xBDB5A6, stoneD:0x9E968A, roof:0xA6342C, roofD:0x7E2620, wood:0x8C532B, woodD:0x5C3A22,
    gold:0xC49A3E, bronze:0x8C6A30, shade:0x3A2A22 };
  var CORE_PG = 0.18, ROOF_PG = 0.45;   // a hollow plastered brick body; the roof slabs stand for heavy tiled timber roofs
  // shatter 5 (bk 8): a tier that lands breaks up instead of lying as an 8 m block of bonded columns (counted half above 1.5 m)
  MEMBERS.g7uPgCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_PG, hide:true, shatter:5 }); MATS.g7uPgCore = MATS.bk || MATS.concrete;
  MEMBERS.g7uPgRoof = Object.assign({}, MEMBERS.g7uRoof, { density:bkD*ROOF_PG, hide:true }); MATS.g7uPgRoof = MATS.g7uRoof;
  V5_PARTS.g7uPagoda = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 5.0, th = P.th || 7.5, nt = P.nt || 5, rt = P.rt || 0.8, ov = P.ov != null ? P.ov : 1.0;
    var w0 = P.w0 || 8.0, w1 = P.w1 || 5.2, chp = P.chp || 8, n = P.cols || 3, bg0 = P.bg0 || 171, grp = P.grp || [0, 0, 0, 1, 1], k, q;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hz + 1.6, "base", {anchor:true});
    kd(base, "box", K12.stone, 0, 0.12, 0, 2*hx + 1.5, 0.24, 2*hz + 1.5); kd(base, "box", K12.stoneD, 0, 0.3, 0, 2*hx + 0.8, 0.14, 2*hz + 0.8);   // stone steps
    var g = H.boxSt({ y0:0, h:th - rt, hx:hx, hz:hz, nx:3, nz:3, pw:P.pw || 1.0, mw:0.8, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"open", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:K12.wood, td:K12.woodD, tw:K12.wall });
    g.walls = openSkin(g, K12.wall);   // U-83: decor walls (the pagoda tips on its far piers, no wall fins)
    g.piers.forEach(function(p){ kd(p, "box", K12.stone, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.3, 0.7, 2*p.half[2] + 0.3);                  // pier plinth
      kd(p, "box", K12.woodD, p.spawn.x, th - rt - 0.9, p.spawn.z, 2*p.half[0] + 0.16, 0.4, 2*p.half[2] + 0.16); });                                // bracket band
    g.walls.forEach(function(w){ var hgt = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), dw = Math.min(L*0.6, 2.2);
      onF(w, "box", K12.woodD, 0, -hgt*0.12, dw + 0.3, hgt*0.62, 0.08); onF(w, "box", w.a1face === "z+" ? K12.shade : K12.wood, 0, -hgt*0.14, dw, hgt*0.56, 0.1);
      for(var r = -2; r <= 2; r++) onF(w, "ibox", K12.woodD, r*dw*0.2, -hgt*0.14, 0.06, hgt*0.56, 0.14);                                        // lattice doors
      onF(w, "box", K12.woodD, 0, hgt*0.4, L, 0.3, 0.12); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; });
    // a roof slab over a body of half sizes bx, bz (top of the body at y): the hidden heavy slab + the curved tiled roof, an eave beam (decor)
    function roofTier(y, bx, bz, fl){ var r = mem("g7uPgRoof", 0, y + rt/2, 0, 2*(bx + ov), rt, 2*(bz + ov), fl, null, null, K12.roof); r.hp = r.hp0 = r.hp*chp;
      kd(r, "box", K12.woodD, 0, y + 0.2, 0, 2*(bx + ov) + 0.1, 0.4, 2*(bz + ov) + 0.1);
      roofC([r], 0, 0, y + rt*0.6, bx + ov - 0.4, bz + ov - 0.4, P.ovd || 1.0, 1.3, K12.roof, K12.roofD);
      return r; }
    // one tier body: n x n hidden core columns (w wide, h high) dressed as plastered walls, red corner posts, a lattice window per face
    function section(y0, h, w, fl, t){ var cs = [], c = w/n, i, j;
      for(i = 0; i < n; i++) for(j = 0; j < n; j++){ var cq = mem("g7uPgCore", (i - (n - 1)/2)*c, y0 + h/2, (j - (n - 1)/2)*c, c - 0.02, h - 0.02, c - 0.02, fl, null, null, K12.wall);
        cq.hp = cq.hp0 = cq.hp*chp; cs.push(cq); }
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = w/2 + 0.1;
        for(var c2 = 0; c2 < n; c2++){ var u = (c2 - (n - 1)/2)*c, hs = H.near(cs, X ? f[0]*w/2 : u, X ? u : f[1]*w/2), px = X ? f[0]*e : u, pz = X ? u : f[1]*e;
          kd(hs, "box", K12.wall, px, y0 + h/2, pz, X ? 0.2 : c + 0.02, h, X ? c + 0.02 : 0.2);                                                    // plaster
          if(c2 === (n - 1)/2){ var ww = c*0.62, wh = h*0.5, wy = y0 + h*0.45, ox = X ? f[0]*0.1 : 0, oz = X ? 0 : f[1]*0.1;
            kd(hs, "box", K12.woodD, px + ox, wy, pz + oz, X ? 0.06 : ww + 0.3, wh + 0.3, X ? ww + 0.3 : 0.06);
            kd(hs, "box", (t % 2) ? K12.wood : K12.shade, px + ox*1.4, wy, pz + oz*1.4, X ? 0.06 : ww, wh, X ? ww : 0.06);
            for(var b = -1; b <= 1; b++) kd(hs, "ibox", K12.woodD, px + ox*1.8 + (X ? 0 : b*ww*0.3), wy, pz + oz*1.8 + (X ? b*ww*0.3 : 0), X ? 0.05 : 0.08, wh, X ? 0.08 : 0.05); } }
        kd(H.near(cs, f[0]*w/2, f[1]*w/2), "box", K12.woodD, f[0]*(e + 0.05), y0 + h - 0.5, f[1]*(e + 0.05), X ? 0.3 : w + 0.5, 0.4, X ? w + 0.5 : 0.3); });   // bracket band
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ kd(H.near(cs, q2[0]*w/2, q2[1]*w/2), "icyl", K12.wood, q2[0]*(w/2 + 0.05), y0 + h/2, q2[1]*(w/2 + 0.05), 0.6, h, 0.6); });   // posts
      return cs; }
    var starts = [n0], roofs = [], y = th - rt, bx = hx, bz = hz;
    roofs.push(roofTier(y, bx, bz, 1)); y += rt;
    for(k = 1; k < nt; k++){
      var w = w0 + (w1 - w0)*(k - 1)/Math.max(1, nt - 2);
      railRect([roofs[k - 1]], 0, 0, y, w/2 + 0.35, w/2 + 0.35, 1.1, K12.woodD);                                                                // balcony rail
      starts.push(blocks.length);
      section(y, th - rt, w, k, k); y += th - rt;
      bx = bz = w/2; roofs.push(roofTier(y, bx, bz, k + 1)); y += rt; }
    // the crown (decor on the top roof): a tiled hip cap, then a bronze mast with nine rings and a gold jewel, to ~45 m
    var top = roofs[roofs.length - 1], cw = 2*bx;
    kd(top, "cone", K12.roof, 0, y + 1.0, 0, (cw + 0.6)*Math.SQRT2, 2.0, (cw + 0.6)*Math.SQRT2, 0, Math.PI/4, 0);
    kd(top, "icyl", K12.bronze, 0, y + 2.4, 0, 1.4, 0.8, 1.4); kd(top, "icyl", K12.bronze, 0, y + 4.6, 0, 0.28, 4.4, 0.28);
    for(q = 0; q < 9; q++) kd(top, "icyl", K12.gold, 0, y + 3.0 + q*0.45, 0, 1.1 - q*0.06, 0.12, 1.1 - q*0.06);
    kd(top, "sph", K12.gold, 0, y + 7.0, 0, 0.6, 0.6, 0.6);
    starts.push(blocks.length);
    for(k = 0; k < nt; k++) for(q = starts[k]; q < starts[k + 1]; q++) if(!blocks[q].anchor) blocks[q].bg = bg0 + (grp[k] || 0);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U13 · Deco Steps (slot 13, U-83 / U-76: on the ground, brick, normal level before the Hard L14): three stepped brick Art Deco towers
  // in a row along +x, tallest on the left (D1 > D2 > D3). Spec unity/levels-gd/U13 (PA1). Domino: four TNT on D1's x+ mid pier tip it
  // +x onto D2, which tips onto D3. Each tower: a 3 x 3 pier brick ground storey (P.hx x P.hz, P.gh high: the base rule acts on it), then
  // the setback tiers P.tiers = [[top y, width x, depth z], ...]: per tier sections of P.cols x P.cols hidden core columns (CORE_DC of
  // solid brick, a column < 2.9 m wide lies below the 1.5 m "down" line), a cream stone ledge slab (hidden member, the setback step) on
  // top of every tier but the last. Skin (decor): brick wall panels, a dark vertical window strip per column with spandrel bands, raised
  // brick piers between the strips, cream courses; D1 wears a sunburst crown + needle (P.crown). Tiers = body groups bg0 + P.grp[k]
  // (default one group). P.cd scales the core density (the targets D2 / D3 lighter: they must go over when D1 lands on them).
  // ==================================================================================================================
  var K13 = { cream:0xEFE7D6, creamD:0xD8CCB2, glass:0x3B5266, glassD:0x2C3E4E, gold:0xE6D2A2, bronze:0x8C6A2E, steel:0x606E7B, shade:0x2E2622 };
  var CORE_DC = 0.18, LEDGE_DC = 0.45;
  MEMBERS.g7uDcCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_DC, hide:true, shatter:3.5 }); MATS.g7uDcCore = MATS.bk || MATS.concrete;
  MEMBERS.g7uDcCoreL = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_DC*0.7, hide:true, shatter:3.5 }); MATS.g7uDcCoreL = MATS.bk || MATS.concrete;
  MEMBERS.g7uDcLedge = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*LEDGE_DC, hide:true, shatter:5 }); MATS.g7uDcLedge = MATS.bk || MATS.concrete;
  V5_PARTS.g7uDecoTower = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 5.0, gh = P.gh || 6.0, n = P.cols || 3, chp = P.chp || 8, bg0 = P.bg0 || 181;
    var tiers = P.tiers || [[28, 2*hx, 2*hz], [39, 2*hx - 2.4, 2*hz - 2.4], [46, 2*hx - 4.8, 2*hz - 4.8]], grp = P.grp || [0, 0, 0];
    var brick = P.col || 0xC87A4B, brickD = P.colD || 0x9C5A36, key = P.light ? "g7uDcCoreL" : "g7uDcCore", sl = P.sl || 6.0, k, i, j;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.4, 0.5, 2*hz + 1.4, "base", {anchor:true});
    kd(base, "box", K13.creamD, 0, 0.1, 0, 2*hx + 1.2, 0.2, 2*hz + 1.2);
    // ground storey: brick piers in cream plinths, tall shop windows, a gold-framed entrance on the z+ front, a cream cornice
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:3, nz:3, pw:P.pw || 1.0, mw:0.7, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"open", mat:"brick", wall:"bkw",
      split:[1, 1], dk:0.5, tp:brickD, td:brickD, tw:brick });
    g.walls = openSkin(g, brick);   // U-83: decor walls (the tower tips on its far piers, no wall fins)
    g.piers.forEach(function(p){ kd(p, "box", K13.cream, p.spawn.x, 0.5, p.spawn.z, 2*p.half[0] + 0.3, 1.0, 2*p.half[2] + 0.3);
      kd(p, "ibox", K13.creamD, p.spawn.x, gh - 1.2, p.spawn.z, 2*p.half[0] + 0.14, 0.5, 2*p.half[2] + 0.14); });
    g.walls.forEach(function(w){ var hgt = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), dw = Math.min(L*0.7, 2.6), door = w.a1face === "z+" && Math.abs(w.spawn.x) < 1.0;
      onF(w, "box", door ? K13.gold : K13.cream, 0, -hgt*0.06, dw + 0.3, hgt*0.7, 0.08);
      onF(w, "box", door ? K13.shade : K13.glass, 0, -hgt*0.08, dw, hgt*0.64, 0.1);
      if(door) for(var r = 0; r < 3; r++) onF(w, "cone", K13.gold, (r - 1)*0.5, hgt*0.33, 0.4, 0.7, 0.12);                                      // sunburst over the door
      onF(w, "box", K13.cream, 0, hgt*0.44, L, 0.4, 0.12); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K13.cream, 0, gh - 0.2, 0, 2*hx + 0.5, 0.4, 2*hz + 0.5); });
    // one section of core columns (w x d plan, h high) + its skin
    function section(y0, h, w, d, fl){ var cs = [], cx = w/n, cz = d/n;
      for(i = 0; i < n; i++) for(j = 0; j < n; j++){ var q = mem(key, (i - (n - 1)/2)*cx, y0 + h/2, (j - (n - 1)/2)*cz, cx - 0.02, h - 0.02, cz - 0.02, fl, null, null, brick);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], ex = w/2 + 0.12, ez = d/2 + 0.12, c = X ? cz : cx;
        for(var c2 = 0; c2 < n; c2++){ var u = (c2 - (n - 1)/2)*c, hs = H.near(cs, X ? f[0]*w/2 : u, X ? u : f[1]*d/2), px = X ? f[0]*ex : u, pz = X ? u : f[1]*ez;
          kd(hs, "box", brick, px, y0 + h/2, pz, X ? 0.24 : c + 0.02, h, X ? c + 0.02 : 0.24);                                                     // wall panel
          var ww = c*0.42, ox = X ? f[0]*0.13 : 0, oz = X ? 0 : f[1]*0.13;
          kd(hs, "box", K13.glass, px + ox, y0 + h/2, pz + oz, X ? 0.06 : ww, h, X ? ww : 0.06);                                                 // window strip
          for(var b = 1; b < Math.round(h/3); b++) kd(hs, "ibox", K13.glassD, px + ox*1.3, y0 + b*h/Math.round(h/3), pz + oz*1.3, X ? 0.05 : ww, 0.5, X ? ww : 0.05);   // spandrels
          var e2 = (c2 - (n - 1)/2 + 0.5)*c;
          if(c2 < n - 1) kd(hs, "ibox", brickD, X ? f[0]*(ex + 0.12) : e2, y0 + h/2, X ? e2 : f[1]*(ez + 0.12), X ? 0.3 : 0.5, h, X ? 0.5 : 0.3); }   // raised pier
        kd(H.near(cs, f[0]*w/2, f[1]*d/2), "box", K13.creamD, f[0]*(ex + 0.04), y0 + 0.15, f[1]*(ez + 0.04), X ? 0.26 : w + 0.5, 0.3, X ? d + 0.5 : 0.26); });   // course
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ kd(H.near(cs, q2[0]*w/2, q2[1]*d/2), "ibox", brickD, q2[0]*(w/2 + 0.1), y0 + h/2, q2[1]*(d/2 + 0.1), 0.7, h, 0.7); });
      return cs; }
    var starts = [n0], y = gh, top = null, fl = 1;
    for(k = 0; k < tiers.length; k++){
      var t = tiers[k], w = t[1] - (k === 0 ? 0.4 : 0), d = t[2] - (k === 0 ? 0.4 : 0), ns = Math.max(1, Math.round((t[0] - y - (k < tiers.length - 1 ? 0.6 : 0))/sl));
      var hs = (t[0] - y - (k < tiers.length - 1 ? 0.6 : 0))/ns, cs = null;
      if(k > 0) starts.push(blocks.length);
      for(var s = 0; s < ns; s++){ cs = section(y, hs, w, d, fl++); y += hs; }
      if(k < tiers.length - 1){   // the setback ledge: a cream stone slab the width of this tier, the next tier stands on it
        var lg = mem("g7uDcLedge", 0, y + 0.3, 0, w + 0.4, 0.6, d + 0.4, fl++, null, null, K13.cream); lg.hp = lg.hp0 = lg.hp*chp;
        kd(lg, "box", K13.cream, 0, y + 0.3, 0, w + 0.7, 0.6, d + 0.7); kd(lg, "box", K13.gold, 0, y + 0.62, 0, w + 0.3, 0.06, d + 0.3);
        y += 0.6; }
      top = cs; }
    starts.push(blocks.length);
    // the crown (decor on the top section): D1 a stepped sunburst crown + steel needle, the others a cream parapet and a low stepped cap
    var tt = tiers[tiers.length - 1], tw = tt[1], td = tt[2], hc = H.near(top, 0, 0);
    kd(hc, "box", K13.creamD, 0, y + 0.3, 0, tw + 0.5, 0.6, td + 0.5);
    if(P.crown){
      for(k = 0; k < 3; k++){ var cw = tw*(0.8 - 0.22*k), cd = td*(0.8 - 0.22*k), cy = y + 0.6 + k*1.0;
        kd(hc, "box", K13.cream, 0, cy + 0.5, 0, cw, 1.0, cd);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0];
          for(var r = -2; r <= 2; r++) kd(hc, "cone", K13.gold, X ? f[0]*(cw/2 + 0.05) : r*cw*0.18, cy + 1.0 + 0.4, X ? r*cd*0.18 : f[1]*(cd/2 + 0.05), X ? 0.1 : 0.55, 0.8, X ? 0.55 : 0.1); }); }   // sunburst rays
      kd(hc, "icyl", K13.steel, 0, y + 4.2, 0, 0.5, 1.2, 0.5); kd(hc, "icyl", K13.steel, 0, y + 5.8, 0, 0.16, 2.0, 0.16); kd(hc, "sph", K13.gold, 0, y + 4.9, 0, 0.6, 0.6, 0.6);   // to ~53 m
    } else {
      kd(hc, "box", K13.cream, 0, y + 1.1, 0, tw*0.7, 1.0, td*0.7); kd(hc, "box", K13.creamD, 0, y + 1.9, 0, tw*0.4, 0.6, td*0.4);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(hc, "cone", K13.gold, X ? f[0]*(tw*0.35 + 0.05) : 0, y + 2.0, X ? 0 : f[1]*(td*0.35 + 0.05), X ? 0.1 : 1.2, 1.4, X ? 1.2 : 0.1); });
    }
    for(k = 0; k < tiers.length; k++) for(var q3 = (k === 0 ? n0 : starts[k]); q3 < starts[k + 1]; q3++) if(!blocks[q3].anchor) blocks[q3].bg = bg0 + (grp[k] || 0);
    return { w:2*hx + 2, d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U14 · Dome Opera (slot 14, U-83 / U-76: on the ground, brick, the second Hard level): a French-colonial opera house, a dome block V
  // (an arcaded brick ground storey on 8 thick piers, a cream body to 18 m, a round drum 18-30 m, a heavy copper-green ribbed dome
  // 30-42 m and a lantern to ~46 m), a columned portico F in front of it, two slate-roofed wings. Spec unity/levels-gd/U14 (PA1).
  // Hard by structure, not by fewer bombs: the V piers are stiff (base n 2, neighbours only, 4 TNT each): ONE lost pier only cracks the
  // skin next to it (sag); two neighbours on one face and the dome block tips that way. The portico columns are what the eye picks first
  // and score little. Members of V: the 3 x 3 pier ground storey (P.hx x P.hz, P.gh high, the base rule acts on it), P.nb body sections
  // of P.cb x P.cb hidden core columns (CORE_DO of solid brick), P.nd drum sections of P.cd x P.cd columns (the square in the drum
  // circle), all one body group bg0; the dome = its own heavier group bg0 + 1 (3 x 3 columns + one top column, HEAD_DO): it rides the
  // fall and lands as one heavy block (the decor dome + ribs ride its centre column), then shatters.
  // ==================================================================================================================
  var K14 = { cream:0xE4CFA6, creamD:0xDEC89E, pier:0xC8A674, pierD:0xA88A5E, white:0xFAF6EE, whiteD:0xEFE6D2, dome:0x52A088, rib:0x2A6150,
    slate:0x4A586A, slateD:0x3A4656, gold:0xD8B048, glass:0x3E4C5A, shade:0x4A3A32, lit:0xFFE3A3 };
  var CORE_DO = 0.18, HEAD_DO = 0.45;   // a hollow plastered brick body and drum; the dome heavy (copper on a brick shell)
  MEMBERS.g7uDoCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_DO, hide:true, shatter:3.5 }); MATS.g7uDoCore = MATS.bk || MATS.concrete;
  MEMBERS.g7uDoHead = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*HEAD_DO, hide:true, shatter:5 }); MATS.g7uDoHead = MATS.bk || MATS.concrete;
  V5_PARTS.g7uDomeOpera = function(P){
    var n0 = blocks.length, hx = P.hx || 6.5, hz = P.hz || 7.0, gh = P.gh || 8.0, bh = P.bh || 18, dy = P.dy || 30, D = P.D || 13, dh = P.dh || 12;
    var chp = P.chp || 8, bg0 = P.bg0 || 191, nb = P.nb || 2, nd = P.nd || 2, cb = P.cb || 5, cd = P.cd || 4, i, j, k, t;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hz + 1.6, "base", {anchor:true});
    kd(base, "box", K14.whiteD, 0, 0.12, 0, 2*hx + 1.5, 0.24, 2*hz + 1.5); kd(base, "box", K14.creamD, 0, 0.3, 0, 2*hx + 0.8, 0.14, 2*hz + 0.8);   // stone steps
    // ground storey: thick rusticated brick piers, a big round-arched opening in every panel (the doors on the z+ front), a white cornice
    // U-112 (L14-v2, Khai 20/12 "strength you can see"): P.cl = the ground storey stands on four corner pier CLUSTERS of P.cl x P.cl plain
    // brick columns (P.cs m each, material hp, no pierTnt), open arches between them (no wall panels hiding a pier). One TNT on a cluster
    // face kills the bricks within ~2.5 m (2 of 3 rows at cs 1.3); the back row stands: a thick pier visibly takes a second TNT.
    var cl = P.cl || 0, cs = P.cs || 1.3, inner = [], ca, cb2;
    if(cl) (P.clo || [[1, 1], [1, -1], [-1, 1], [-1, -1]]).forEach(function(c, ci){ var nc = P.clc ? P.clc[ci] : cl;   // U-127b: P.clc = bricks per side of each corner cluster (visibly thick or thin)
      for(ca = 0; ca < nc; ca++) for(cb2 = 0; cb2 < nc; cb2++){ if(!ca && !cb2) continue;
      inner.push([c[0]*(hx - (cs - 0.02)/2 - ca*cs), c[1]*(hz - (cs - 0.02)/2 - cb2*cs), cs - 0.02]); } });
    // U-127b: P.xw = the x+ arch is bricked up solid, P.xw bricks deep, between the two x+ clusters (the strong side: you see a full wall)
    if(cl && P.xw){ var nOf = function(sx, sz){ var o = P.clo || [[1, 1], [1, -1], [-1, 1], [-1, -1]]; for(var q = 0; q < 4; q++) if(o[q][0] === sx && o[q][1] === sz) return P.clc ? P.clc[q] : cl; };
      var za = -(hz - nOf(1, -1)*cs), zb = hz - nOf(1, 1)*cs, nz2 = Math.floor((zb - za)/cs + 0.01), pz2 = (zb - za)/nz2;
      for(ca = 0; ca < P.xw; ca++) for(cb2 = 0; cb2 < nz2; cb2++) inner.push([hx - (cs - 0.02)/2 - ca*cs, za + (cb2 + 0.5)*pz2, cs - 0.02]); }
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:cl ? 2 : 3, nz:cl ? 2 : 3, pw:cl ? cs - 0.02 : (P.pw || 1.6), mw:P.mw || 1.4, fl:0, MT:api.mat("brick"), deck:"mdB",
      skin:cl ? "open" : "wall", mat:"brick", wall:"bkw", inner:inner, split:[2, 2], dk:0.5, tp:K14.pier, td:K14.pierD, tw:K14.cream });
    g.piers.forEach(function(p){ kd(p, "box", K14.whiteD, p.spawn.x, 0.5, p.spawn.z, 2*p.half[0] + (cl ? 0.04 : 0.3), 1.0, 2*p.half[2] + (cl ? 0.04 : 0.3));   // plinth
      for(var c = 0; c < 5; c++) kd(p, "ibox", K14.pierD, p.spawn.x, 1.6 + c*1.2, p.spawn.z, 2*p.half[0] + 0.12, 0.35, 2*p.half[2] + 0.12); });     // rustication
    if(cl) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], ow = 2*(X ? hz : hx) - 2*cl*cs;   // a white arch head over each opening (decor on a deck)
      kd(H.near(g.decks, f[0]*hx, f[1]*hz), "box", K14.white, f[0]*(hx - 0.2), gh - 1.1, f[1]*(hz - 0.2), X ? 0.5 : ow + 0.2, 1.2, X ? ow + 0.2 : 0.5); });
    g.walls.forEach(function(w){ var hgt = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), aw = Math.min(L*0.62, 2.8);
      onF(w, "box", K14.white, 0, -hgt*0.1, aw + 0.4, hgt*0.62, 0.08); onF(w, "box", w.a1face === "z+" ? K14.shade : K14.glass, 0, -hgt*0.12, aw, hgt*0.56, 0.1);
      onF(w, "cyl", K14.white, 0, hgt*0.18, aw + 0.4, 0.1, aw + 0.4);                                                                              // the arch head
      onF(w, "box", K14.whiteD, 0, hgt*0.44, L, 0.4, 0.12); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*(P.dkK || 4); kd(d, "box", K14.white, d.spawn.x, gh - 0.2, d.spawn.z, 2*d.half[0] + 0.25, 0.4, 2*d.half[2] + 0.25); });
    // a section of n x n hidden core columns (w x d plan, h high)
    function cores(y0, h, w, d, n, key, fl){ var cs = [], cx = w/n, cz = d/n;
      for(i = 0; i < n; i++) for(j = 0; j < n; j++){ var q = mem(key, (i - (n - 1)/2)*cx, y0 + h/2, (j - (n - 1)/2)*cz, cx - 0.02, h - 0.02, cz - 0.02, fl, null, null, K14.cream);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      return cs; }
    // the body (gh -> bh): cream wall slabs, a tall window between white pilasters per column bay, a white course at each section foot
    var y = gh, fl = 1, w0 = 2*hx - 0.4, d0 = 2*hz - 0.4, sb = (bh - gh)/nb, cs;
    for(k = 0; k < nb; k++){ cs = cores(y, sb, w0, d0, cb, "g7uDoCore", fl++);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], ex = w0/2 + 0.12, ez = d0/2 + 0.12, c = (X ? d0 : w0)/cb;
        for(var c2 = 0; c2 < cb; c2++){ var u = (c2 - (cb - 1)/2)*c, hs = H.near(cs, X ? f[0]*w0/2 : u, X ? u : f[1]*d0/2), px = X ? f[0]*ex : u, pz = X ? u : f[1]*ez;
          kd(hs, "box", K14.cream, px, y + sb/2, pz, X ? 0.24 : c + 0.02, sb, X ? c + 0.02 : 0.24);                                                  // wall slab
          var ox = X ? f[0]*0.13 : 0, oz = X ? 0 : f[1]*0.13, ww = c*0.4, wh = sb*0.56;
          kd(hs, "box", K14.white, px + ox, y + sb*0.48, pz + oz, X ? 0.06 : ww + 0.3, wh + 0.3, X ? ww + 0.3 : 0.06);
          kd(hs, "box", K14.glass, px + ox*1.4, y + sb*0.48, pz + oz*1.4, X ? 0.06 : ww, wh, X ? ww : 0.06);
          if(c2 < cb - 1){ var e2 = (c2 - (cb - 1)/2 + 0.5)*c; kd(hs, "ibox", K14.whiteD, X ? f[0]*(ex + 0.12) : e2, y + sb/2, X ? e2 : f[1]*(ez + 0.12), X ? 0.3 : 0.45, sb, X ? 0.45 : 0.3); } }   // pilaster
        kd(H.near(cs, f[0]*w0/2, f[1]*d0/2), "box", K14.whiteD, f[0]*(ex + 0.04), y + 0.15, f[1]*(ez + 0.04), X ? 0.26 : w0 + 0.5, 0.3, X ? d0 + 0.5 : 0.26); });
      y += sb; }
    // the body top: a white cornice and a balustrade round the drum's foot (decor on the top body columns)
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(H.near(cs, f[0]*w0/2, f[1]*d0/2), "box", K14.white, f[0]*(w0/2 + 0.2), y - 0.25, f[1]*(d0/2 + 0.2), X ? 0.6 : w0 + 1.0, 0.5, X ? d0 + 1.0 : 0.6); });
    railRect(cs, 0, 0, y, w0/2 + 0.1, d0/2 + 0.1, 0.9, K14.white);
    // the drum (bh -> dy): the core square in the drum circle, dressed as 16 cream panels, 16 white columns, 8 tall windows, a cornice ring
    var s = D/Math.SQRT2 - 0.05, sd = (dy - bh)/nd;
    for(k = 0; k < nd; k++){ cs = cores(y, sd, s, s, cd, "g7uDoCore", fl++);
      for(t = 0; t < 16; t++){ var an = t*Math.PI/8, sx = Math.sin(an), cz0 = Math.cos(an), hst = H.near(cs, sx*s*0.4, cz0*s*0.4), pw = Math.PI*D/16 + 0.08;
        kd(hst, "box", K14.cream, sx*(D*0.5 - 0.3), y + sd/2, cz0*(D*0.5 - 0.3), pw, sd, 0.3, 0, an, 0);                                             // drum panel
        kd(hst, "icyl", K14.white, sx*D*0.5, y + sd/2, cz0*D*0.5, 0.42, sd, 0.42);                                                                    // column
        if(t % 2 === 0){ var an2 = an + Math.PI/16; kd(H.near(cs, Math.sin(an2)*s*0.4, Math.cos(an2)*s*0.4), "box", K14.glass, Math.sin(an2)*(D*0.5 - 0.1), y + sd*0.5, Math.cos(an2)*(D*0.5 - 0.1), 1.1, sd*0.62, 0.12, 0, an2, 0); } }
      kd(H.near(cs, 0, 0), "icyl", K14.whiteD, 0, y + 0.15, 0, D + 0.3, 0.3, D + 0.3);
      y += sd; }
    kd(H.near(cs, 0, 0), "icyl", K14.white, 0, y - 0.3, 0, D + 0.7, 0.6, D + 0.7);                                                                 // drum cornice
    bgSet(n0, bg0);
    // the dome (bg0 + 1): 3 x 3 heavy columns (dy -> dy + dh*0.46) and one top column; decor: the copper dome, 8 ribs, a gold ring, the lantern
    var n1 = blocks.length, ha = dh*0.46, sa = Math.min(s, D*0.66), da = cores(y, ha, sa, sa, 3, "g7uDoHead", fl++), mid = da[4];
    var tb = mem("g7uDoHead", 0, y + ha + 2.4, 0, sa/3 - 0.02, 4.8, sa/3 - 0.02, fl++, null, null, K14.dome); tb.hp = tb.hp0 = tb.hp*chp;
    kd(mid, "dome", K14.dome, 0, dy + dh/2, 0, D + 0.2, dh, D + 0.2);
    kd(mid, "icyl", K14.gold, 0, dy + 0.15, 0, D + 0.5, 0.3, D + 0.5);
    for(t = 0; t < 8; t++){ var ar = t*Math.PI/4 + Math.PI/8, ca = Math.sin(ar), cb2 = Math.cos(ar), pts = [0, 0.38, 0.7, 0.93].map(function(th){ var r = (D/2 + 0.12)*Math.cos(th*Math.PI/2); return [ca*r, dy + dh*Math.sin(th*Math.PI/2), cb2*r]; });
      for(var sg = 0; sg < 3; sg++) bar(mid, K14.rib, pts[sg][0], pts[sg][1], pts[sg][2], pts[sg + 1][0], pts[sg + 1][1], pts[sg + 1][2], 0.32); }
    var ly = dy + dh - 0.4;   // the lantern: a white columned drum, a small green cap, a gold finial (to ~46 m)
    kd(tb, "icyl", K14.white, 0, ly + 1.2, 0, 2.6, 2.4, 2.6); kd(tb, "icyl", K14.glass, 0, ly + 1.2, 0, 2.2, 1.8, 2.2);
    for(t = 0; t < 8; t++){ var al = t*Math.PI/4; kd(tb, "icyl", K14.whiteD, Math.sin(al)*1.35, ly + 1.2, Math.cos(al)*1.35, 0.28, 2.4, 0.28); }
    kd(tb, "dome", K14.dome, 0, ly + 3.0, 0, 3.0, 1.6, 3.0); kd(tb, "sph", K14.gold, 0, ly + 4.0, 0, 0.6, 0.6, 0.6); kd(tb, "box", K14.gold, 0, ly + 4.6, 0, 0.1, 1.0, 0.1);
    bgSet(n1, bg0 + 1);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // F: the columned portico (P.ns storeys of P.fh, P.nx piers along x, brick bk / bkw / mdB): arched doors in the ground storey, paired
  // white columns before every upper bay, a balustrade and a central attic with a gold crest on top. Light: what the eye picks first,
  // worth ~15 % of the level; it is the dome's landing target.
  V5_PARTS.g7uPortico = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 3.0, fh = P.fh || 7.0, ns = P.ns || 2, nx = P.nx || 4, y = 0, f, top = null;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true});
    kd(base, "box", K14.whiteD, 0, 0.12, 0.3, 2*hx + 0.5, 0.24, 2*hz + 1.1);                                                                       // front steps
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:nx, nz:2, pw:1.0, mw:0.9, fl:f, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw",
        split:[nx - 1, 1], dk:0.4, tp:K14.white, td:K14.whiteD, tw:K14.cream });
      st.walls.forEach(function(w){ var hh = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), aw = Math.min(L*0.6, 1.8), front = w.a1face === "z+";
        if(f === 0){ onF(w, "box", K14.white, 0, -hh*0.1, aw + 0.3, hh*0.62, 0.08); onF(w, "box", front ? K14.shade : K14.glass, 0, -hh*0.12, aw, hh*0.56, 0.1);
          onF(w, "cyl", K14.white, 0, hh*0.18, aw + 0.3, 0.1, aw + 0.3); }
        else { onF(w, "box", K14.glass, 0, hh*0.02, aw*0.8, hh*0.5, 0.1); onF(w, "box", K14.white, 0, hh*0.3, aw*0.8 + 0.3, 0.3, 0.12);
          if(front) [-1, 1].forEach(function(sg){ onF(w, "icyl", K14.white, sg*(L/2 - 0.45), 0, 0.62, hh, 0.62); onF(w, "icyl", K14.white, sg*(L/2 - 1.25), 0, 0.62, hh, 0.62); }); }   // paired columns
        onF(w, "box", K14.whiteD, 0, hh*0.46, L, 0.35, 0.12); });
      st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*2; });
      top = st.decks; y += fh; }
    kd(top[0], "box", K14.white, 0, y - 0.1, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6);                                                                       // cornice
    railRect(top, 0, 0, y + 0.15, hx - 0.1, hz - 0.1, 0.55, K14.white);                                                                           // balustrade
    var hc = H.near(top, 0, hz); kd(hc, "box", K14.creamD, 0, y + 1.0, hz - 0.6, Math.min(4.0, hx), 2.0, 0.8); kd(hc, "box", K14.white, 0, y + 2.1, hz - 0.6, Math.min(4.4, hx + 0.4), 0.25, 1.0);
    kd(hc, "sph", K14.gold, 0, y + 2.6, hz - 0.6, 0.9, 0.9, 0.9);                                                                                  // attic + crest
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };


  // ==================================================================================================================
  // U15 · Fire Hall (slot 15, U-83: teaches the blue building, `keep`): a red brick fire station (two storeys, three cream arched engine
  // doors on its x+ face) carrying a 45 m hose-drying tower (cream bands every section, narrow windows, a bell loggia, a slate cap), two
  // brick engine sheds along +x and a blue school (keep6, the scene's `keeps`) in front (+z). Spec unity/levels-gd/U15 (PA1).
  // Lesson: tip it away from the blue building. The n 1 base tips the tower toward the face that loses its pier: x+ (the doors) = it
  // falls down the shed row; z+ (the face toward the camera) = it falls on the school -> OOPS.
  // Members: two boxSt storeys (P.hx x P.hz, 3 x 4 piers: the x+ face has 4 piers = 3 door bays, P.gh each; the base rule acts on floor 0),
  // P.ns sections of P.cols x P.cols hidden core columns (P.tx x P.tz, narrower than the station) up to P.th = bg0; the bell loggia = one
  // section of heavier columns, its own body group (bg0 + 1, as the L11 clock room). Cap, bell, balcony = decor.
  // ==================================================================================================================
  var K15 = { brick:0xB84232, brickD:0x8F3326, cream:0xEFE7D6, creamD:0xD8CCB2, slate:0x4A586A, slateD:0x3A4656, bell:0xC49A3E,
    door:0x7E1F28, doorL:0x9A2B30, glass:0x3E4C5A, shade:0x3A2E2A, lit:0xFFE3A3 };
  var CORE_FH = 0.18, HEAD_FH = 0.36;
  MEMBERS.g7uFhCore = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*CORE_FH, hide:true }); MATS.g7uFhCore = MATS.bk || MATS.concrete;
  MEMBERS.g7uFhHead = Object.assign({}, MEMBERS.bk || MEMBERS.wwall, { density:bkD*HEAD_FH, hide:true }); MATS.g7uFhHead = MATS.bk || MATS.concrete;
  V5_PARTS.g7uFireHall = function(P){
    var n0 = blocks.length, hx = P.hx || 4.0, hz = P.hz || 4.5, gh = P.gh || 6.0, th = P.th || 39, hh = P.hh || 3.5, ns = P.ns || 3;
    var tx = P.tx || 5.8, tz = P.tz || 6.2, n = P.cols || 3, chp = P.chp || 8, bg0 = P.bg0 || 201, f, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.4, 0.5, 2*hz + 1.4, "base", {anchor:true}); kd(base, "box", K15.creamD, 0, 0.1, 0, 2*hx + 1.2, 0.2, 2*hz + 1.2);
    // the station: two brick storeys; ground: the engine doors (x+), windows and a door (z+); upper: two windows per bay, a cream course
    for(f = 0; f < 2; f++){ var y0 = f*gh, st = H.boxSt({ y0:y0, h:gh, hx:hx, hz:hz, nx:3, nz:4, pw:P.pw || 1.0, mw:0.8, fl:f, MT:api.mat("brick"), deck:"mdB", skin:"wall",
        mat:"brick", wall:"bkw", split:[1, 1], dk:0.5, tp:K15.brickD, td:K15.brickD, tw:K15.brick });
      st.piers.forEach(function(p){ if(f === 0) kd(p, "box", K15.creamD, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.3, 0.8, 2*p.half[2] + 0.3);           // plinth
        for(var c = 0; c < 4; c++) kd(p, "ibox", K15.cream, p.spawn.x, y0 + 1.2 + c*1.2, p.spawn.z, 2*p.half[0] + 0.1, 0.45, 2*p.half[2] + 0.1); });      // quoins
      // U-350 (a) (QUEUE 02/01, U-259: blind 4/10, new players 0/4, all OOPS: TNT tapped at random on the z+ face, the one the opening view
      // shows first, tipped the tower onto the school): P.hard = { face: "z+" | "z-" | "x+" | "x-", k } -> every ground pier on that face's
      // row (both corners too) is clad in pale stone, full height, and takes k x the hp (b.hpK, applied by build.js after the base rule, as
      // the L8 fort piers of U-98): strength you can see. The other rows stay brick, so random TNT tips the tower along the open ways.
      if(f === 0 && P.hard){ var hf = P.hard.face || "z+", hX = hf.charAt(0) === "x", hs = hf.charAt(1) === "-" ? -1 : 1, hcx = 0, hcz = 0;
        st.piers.forEach(function(p){ hcx += p.spawn.x; hcz += p.spawn.z; }); hcx /= st.piers.length; hcz /= st.piers.length;
        st.piers.forEach(function(p){ var off = hs*(hX ? p.spawn.x - hcx : p.spawn.z - hcz); if(off < 0.5*(hX ? hx : hz)) return;
          p.hpK = P.hard.k || 2;
          kd(p, "box", K8.stone, p.spawn.x, gh/2, p.spawn.z, 2*p.half[0] + 0.24, gh - 0.1, 2*p.half[2] + 0.24);                                    // stone cladding
          kd(p, "box", K8.stoneD, p.spawn.x, gh*0.42, p.spawn.z, 2*p.half[0] + 0.32, 0.22, 2*p.half[2] + 0.32);                                 // band
          kd(p, "box", K8.stoneD, p.spawn.x, gh - 0.6, p.spawn.z, 2*p.half[0] + 0.32, 0.22, 2*p.half[2] + 0.32); }); }
      st.walls.forEach(function(w){ var hgt = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]);
        if(f === 0 && w.a1face === "x+"){ var dw = Math.min(L*0.8, 2.4);                                                                             // engine door
          onF(w, "box", K15.cream, 0, -hgt*0.08, dw + 0.4, hgt*0.72, 0.08); onF(w, "box", K15.door, 0, -hgt*0.12, dw, hgt*0.66, 0.1);
          for(var r = 0; r < 4; r++) onF(w, "ibox", K15.doorL, 0, -hgt*0.4 + r*hgt*0.16, dw, 0.08, 0.14);
          onF(w, "cyl", K15.cream, 0, hgt*0.24, dw + 0.4, 0.1, dw + 0.4); return; }                                                                   // arch head
        var ww = Math.min(L*0.28, 0.9), wh = hgt*0.42;
        [-1, 1].forEach(function(sg){ onF(w, "box", K15.cream, sg*L*0.22, hgt*0.02, ww + 0.24, wh + 0.24, 0.08); onF(w, "box", K15.glass, sg*L*0.22, hgt*0.02, ww, wh, 0.1); });
        if(f === 1) onF(w, "lit", K15.lit, -L*0.22, hgt*0.02, ww*0.6, wh*0.5, 0.11);
        onF(w, "box", K15.cream, 0, hgt*0.45, L, 0.3, 0.12); });
      st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K15.cream, 0, y0 + gh - 0.15, 0, 2*hx + 0.4, 0.4, 2*hz + 0.4); }); }
    // the hose tower: P.ns core sections (gh*2 -> th), red brick slabs, two narrow windows per face, a cream band at each section foot
    var sx = tx - 0.4, sz = tz - 0.4, cx = sx/n, cz = sz/n, sh = (th - 2*gh)/ns, y = 2*gh, cs;
    function section(y0, h, key, fl, col){ var out = [];
      for(var i = 0; i < n; i++) for(var j = 0; j < n; j++){ var q = mem(key, (i - (n - 1)/2)*cx, y0 + h/2, (j - (n - 1)/2)*cz, cx - 0.02, h - 0.02, cz - 0.02, fl, null, null, col);
        q.hp = q.hp0 = q.hp*chp; out.push(q); }
      return out; }
    for(k = 0; k < ns; k++){ cs = section(y, sh, "g7uFhCore", 2 + k, K15.brick);
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0], ex = sx/2 + 0.12, ez = sz/2 + 0.12;
        for(var c2 = 0; c2 < n; c2++){ var u = (c2 - (n - 1)/2)*(X ? cz : cx), hs = H.near(cs, X ? q[0]*sx/2 : u, X ? u : q[1]*sz/2), px = X ? q[0]*ex : u, pz = X ? u : q[1]*ez;
          kd(hs, "box", K15.brick, px, y + sh/2, pz, X ? 0.24 : cx + 0.17, sh, X ? cz + 0.17 : 0.24);                                                  // wall slab
          if(c2 === (n - 1)/2) continue;
          var ox = X ? q[0]*0.12 : 0, oz = X ? 0 : q[1]*0.12, ww = 0.55;
          for(var fl3 = 0; fl3 < 3; fl3++){ var wy = y + sh*(fl3 + 0.55)/3, wh = sh/3*0.5;                                                         // three floors per section
            kd(hs, "box", K15.cream, px + ox, wy, pz + oz, X ? 0.06 : ww + 0.24, wh + 0.24, X ? ww + 0.24 : 0.06);
            kd(hs, "box", K15.glass, px + ox*1.4, wy, pz + oz*1.4, X ? 0.06 : ww, wh, X ? ww : 0.06); } }
        kd(H.near(cs, q[0]*sx/2, q[1]*sz/2), "box", K15.cream, q[0]*(ex + 0.05), y + 0.25, q[1]*(ez + 0.05), X ? 0.3 : sx + 0.6, 0.5, X ? sz + 0.6 : 0.3); });   // band
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ kd(H.near(cs, q2[0]*sx/2, q2[1]*sz/2), "ibox", K15.brickD, q2[0]*(sx/2 + 0.1), y + sh/2, q2[1]*(sz/2 + 0.1), 0.7, sh, 0.7); });   // corner piers
      y += sh; }
    bgSet(n0, bg0);
    // the bell loggia (bg0 + 1): heavier columns dressed as four cream corner piers with dark open arches, a balcony on a cream cornice,
    // the bronze alarm bell, a slate pyramid cap and a finial (decor) to ~46 m
    var n1 = blocks.length, hd = section(y, hh, "g7uFhHead", 2 + ns, K15.cream), top = H.near(hd, 0, 0);
    kd(top, "box", K15.creamD, 0, y + 0.2, 0, sx + 1.2, 0.4, sz + 1.2);                                                                              // balcony slab
    railRect(hd, 0, 0, y + 0.4, sx/2 + 0.5, sz/2 + 0.5, 0.6, K15.cream);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0], hs = H.near(hd, q[0]*sx/2, q[1]*sz/2), e = (X ? sx : sz)/2 + 0.08, L = (X ? sz : sx) - 1.4;
      kd(hs, "box", K15.shade, X ? q[0]*e : 0, y + hh*0.5, X ? 0 : q[1]*e, X ? 0.06 : L, hh*0.7, X ? L : 0.06);                                    // open arch
      kd(hs, "cyl", K15.cream, X ? q[0]*(e + 0.02) : 0, y + hh*0.85, X ? 0 : q[1]*(e + 0.02), L, 0.1, L, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); });
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q2){ kd(H.near(hd, q2[0]*sx/2, q2[1]*sz/2), "box", K15.cream, q2[0]*(sx/2 - 0.2), y + hh/2, q2[1]*(sz/2 - 0.2), 1.0, hh, 1.0); });
    kd(top, "cone", K15.bell, 0, y + hh*0.45, 0, 1.6, 1.4, 1.6);                                                                                      // the bell
    y += hh;
    kd(top, "box", K15.cream, 0, y + 0.25, 0, sx + 0.9, 0.5, sz + 0.9); kd(top, "cone", K15.slate, 0, y + 0.5 + 1.6, 0, sx + 0.5, 3.2, sz + 0.5);    // cornice + cap
    kd(top, "box", K15.slateD, 0, y + 0.55, 0, sx + 0.6, 0.12, sz + 0.6);
    kd(top, "sph", K15.bell, 0, y + 3.8, 0, 0.4, 0.4, 0.4); kd(top, "box", K15.bell, 0, y + 4.4, 0, 0.1, 1.0, 0.1);                                  // finial
    bgSet(n1, bg0 + 1);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // ==================================================================================================================
  // U29 · Car Park Tower (slot 29, U-83 lô L26-30: rest level, concrete, catalog U-99 #08 light: "the core falls and sweeps the low
  // block"): a 60 m 1970s concrete office tower O (g7uPilotis P.band: ribbon windows between light concrete bands, a plant box on the
  // roof) on 2 x 2 bare columns, and next to it on +x an open six-deck car park C (g7uCarPark: thin concrete decks on slim columns,
  // no walls, toy cars on every deck, a round ramp at the far end). O tips +x and the decks pancake. Spec unity/levels-gd/U29 (PA1).
  // No real names, no landmark, no letters.
  // ==================================================================================================================
  var K29 = { col:0x94A3B8, colD:0x7F8792, colT:0xA8B0BA, body:0xE2E8F0, lite:0xEEF2F6, band:0x334155, glass:0x334155, roof:0x64748B,
    deck:0xCBD5E1, deckD:0xA8B3C1, line:0xF8FAFC, ramp:0xB8C2CF, cars:[0xEF4444, 0xF59E0B, 0x3B82F6, 0x10B981, 0xEC4899] };
  // P.band dress of one hidden-core section (cs, y .. y + sh): per floor (~3.3 m) a dark ribbon window band over a light spandrel band
  var BANDK = null;   // U-236 L41: K29 with the P.pal override of the g7uPilotis part being built (null = K29)
  function bandF(cs, y, sh, sx, sz){ var K = BANDK || K29, nf = Math.max(1, Math.round(sh/3.3)), fh = sh/nf;
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, h = H.near(cs, f[0]*sx/2, f[1]*sz/2);
      for(var q = 0; q < nf; q++){ var fy = y + q*fh;
        kd(h, "box", K.body, X ? f[0]*(e + 0.12) : 0, fy + fh*0.25, X ? 0 : f[1]*(e + 0.12), X ? 0.24 : L + 0.24, fh*0.5, X ? L + 0.24 : 0.24);   // spandrel
        kd(h, "box", K.band, X ? f[0]*(e + 0.03) : 0, fy + fh*0.74, X ? 0 : f[1]*(e + 0.03), X ? 0.06 : L - 0.1, fh*0.48, X ? L - 0.1 : 0.06);   // ribbon window
        kd(h, "ibox", K.lite, X ? f[0]*(e + 0.25) : 0, fy + fh*0.5 + 0.02, X ? 0 : f[1]*(e + 0.25), X ? 0.1 : L + 0.5, 0.12, X ? L + 0.5 : 0.1); }   // sill
      [-1, 1].forEach(function(s2){ kd(H.near(cs, X ? f[0]*sx/2 : s2*sx/2, X ? s2*sz/2 : f[1]*sz/2), "box", K.body,
        X ? f[0]*(e + 0.06) : s2*(L/2 - 0.35), y + sh/2, X ? s2*(L/2 - 0.35) : f[1]*(e + 0.06), X ? 0.12 : 0.7, sh, X ? 0.7 : 0.12); }); });   // corner strips
  }
  // the roof of O: a slab edge, a parapet, a dark plant box (5.8 x 3 x 5.8 m), vents and a mast (decor)
  function bandCrown(rf, y, sx, sz){ var K = BANDK || K29, top = H.near(rf, 0, 0);
    kd(top, "box", K.lite, 0, y + 0.15, 0, sx + 0.7, 0.3, sz + 0.7);
    railRect(rf, 0, 0, y + 0.3, sx/2 + 0.2, sz/2 + 0.2, 2.0, K.lite);
    kd(top, "box", K.roof, 0, y + 1.8, 0, 5.8, 3.0, 5.8); kd(top, "box", K.col, 0, y + 3.4, 0, 6.1, 0.2, 6.1);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ kd(top, "box", K.band, f[0]*2.92, y + 1.8, f[1]*2.92, f[0] ? 0.06 : 4.2, 1.6, f[0] ? 4.2 : 0.06); });   // louvres
    kd(top, "icyl", K.colD, sx*0.3, y + 0.8, -sz*0.3, 1.0, 1.0, 1.0); kd(top, "icyl", K.colD, -sx*0.3, y + 0.8, sz*0.32, 1.0, 1.0, 1.0);
    kd(top, "box", K.col, 1.6, y + 5.5, 1.6, 0.14, 4.0, 0.14); }
  // U-236 L49 (P.lant, with P.band): a lantern crown instead of the plant box (decor only, 9 m over the roof): slab + parapet, a plinth,
  // four corner posts round a glass core, a ring beam and a pointed roof in P.lant (default verdigris 0x499488). Unset = bandCrown.
  function lantCrown(rf, y, sx, sz, P){ var K = BANDK || K29, top = H.near(rf, 0, 0), c = typeof P.lant === "number" && P.lant > 1 ? P.lant : 0x499488, cD = P.lantD || 0x2F6B61;
    kd(top, "box", K.lite, 0, y + 0.15, 0, sx + 0.7, 0.3, sz + 0.7);
    railRect(rf, 0, 0, y + 0.3, sx/2 + 0.2, sz/2 + 0.2, 2.0, K.lite);
    kd(top, "box", K.lite, 0, y + 0.6, 0, 6.2, 0.6, 6.2);                                                                                     // plinth
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(H.near(rf, q[0]*sx/4, q[1]*sz/4), "box", c, q[0]*2.5, y + 3.2, q[1]*2.5, 0.5, 4.6, 0.5); });   // posts
    kd(top, "box", K.glass, 0, y + 3.2, 0, 4.4, 4.2, 4.4);                                                                                    // glass core
    kd(top, "box", cD, 0, y + 5.75, 0, 6.0, 0.5, 6.0);                                                                                        // ring beam
    kd(top, "cone", c, 0, y + 7.5, 0, 6.4, 3.0, 6.4);                                                                                         // pointed roof (top y + 9)
  }
  // C: P.ns open decks P.fh apart (H.boxSt skin "open": P.nx x P.nz perimeter columns P.cw, decks split P.split, concrete), no walls; decor:
  // a round skin on every column, low parapets on the deck edges, white bay lines, toy cars (decor: they fly with their deck), and a
  // round ramp at the x+ end (P.ramp = radius, decor riding the x+ end decks)
  V5_PARTS.g7uCarPark = function(P){
    var n0 = blocks.length, hx = P.hx || 8.0, hz = P.hz || 5.5, fh = P.fh || 3.0, ns = P.ns || 6, cw = P.cw || 0.8, dk = P.dk || 0.4, K = K29, y = 0, f, R = P.ramp || 0;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd(base, "box", K.colD, 0, 0.1, 0, 2*hx + 0.2, 0.2, 2*hz + 0.2);
    var rnd = H.rng(P.seed || 29), ch = fh - dk, ci = 0, ends = [];
    for(f = 0; f < ns; f++){
      var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:P.nx || 4, nz:P.nz || 3, pw:cw, mw:cw, fl:f, MT:api.mat("concrete"), mat:"concrete", skin:"open",
        split:P.split || [3, 1], dk:dk, tp:K.col, td:K.deck }), yt = y + fh, y0 = y;
      st.piers.forEach(function(p){ kd(p, "icyl", K.colT, p.spawn.x, y0 + ch/2, p.spawn.z, cw*1.5, ch, cw*1.5); });
      st.decks.forEach(function(d){ var dx = d.spawn.x, w = 2*d.half[0];
        kd(d, "box", K.deckD, dx, y0 + ch + dk/2, 0, w + 0.06, dk + 0.04, 2*hz + 0.06);                                                          // slab edge (darker)
        [-1, 1].forEach(function(s2){ kd(d, "box", K.lite, dx, yt + 0.4, s2*(hz - 0.12), w, 0.8, 0.24); });                                     // z parapets
        if(dx + w/2 > hx - 0.1 && !R) kd(d, "box", K.lite, hx - 0.12, yt + 0.4, 0, 0.24, 0.8, 2*hz);
        if(dx - w/2 < -hx + 0.1) kd(d, "box", K.lite, -hx + 0.12, yt + 0.4, 0, 0.24, 0.8, 2*hz);                                                   // x parapets
        var nb = Math.max(1, Math.floor(w/2.6));
        for(var b = 0; b < nb; b++){ var bx = dx - w/2 + (b + 0.5)*w/nb;
          [-1, 1].forEach(function(s2){ var bz = s2*hz*0.55;
            kd(d, "ibox", K.line, bx - w/nb/2, yt + 0.01, bz, 0.08, 0.02, 2.4);                                                                   // bay line
            if(rnd() < 0.55){ var c = K.cars[ci++ % K.cars.length];
              kd(d, "box", c, bx, yt + 0.4, bz, 1.0, 0.5, 2.0); kd(d, "box", K.glass, bx, yt + 0.82, bz - 0.1, 0.86, 0.36, 1.0);                   // toy car + cabin
              kd(d, "box", c, bx, yt + 1.02, bz - 0.1, 0.9, 0.06, 1.04); } }); } });
      ends.push(H.near(st.decks, hx, 0)); y += fh; }
    if(R){ var rx = hx + R + 0.15, nt = 10, top = y;
      kd(ends[0], "icyl", K.colT, rx, top/2, 0, 1.0, top, 1.0);                                                                                 // ramp core
      for(f = 0; f < ns; f++){ for(var t = 0; t < nt; t++){ var a = t*2*Math.PI/nt, yy = f*fh + (t + 0.5)*fh/nt, rr = R*0.62;
        kd(ends[f], "ibox", K.ramp, rx + Math.sin(a)*rr, yy, Math.cos(a)*rr, 1.5, 0.25, R*0.8, 0, a, 0);                                       // helix slab
        kd(ends[f], "ibox", K.lite, rx + Math.sin(a)*R, yy + 0.45, Math.cos(a)*R, 1.4, 0.9, 0.2, 0, a, 0); } }                                  // outer upstand
      kd(ends[ns - 1], "icyl", K.lite, rx, top + 0.15, 0, 2*R + 0.3, 0.3, 2*R + 0.3); }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2 + (R ? 2*R + 0.3 : 0), d:2*hz + 2 };
  };

  // ==================================================================================================================
  // U30 · Lift Bridge (slot 30, U-83 lô L26-30: BOSS, concrete + stone + red drums + a blue building, catalog U-99 #06 "two jobs, share
  // the bombs" + #05 "a blue building blocks the easy way" + #09 red drums + #04 "weak side hidden, turn the camera"): two 62 m concrete
  // lift towers T1 / T2 (g7uPilotis P.lift: plain faces with window slits, a machine room with a dark red pitched roof and round
  // counterweight wheels on top) joined by a road span S (g7uLiftSpan) at 14 m and a top girder (decor riding T1). T1 stands on bare
  // columns with two pairs of red drums by its x+ columns; T2 (P.clad) wears a real stone cladding (members in their own bond group,
  // bonded to the ground only) over its x+ / z+ ground faces: its bare columns are on x- (turn the view). Spec unity/levels-gd/U30 (PA1).
  // No real names, no copied landmark, no letters.
  // ==================================================================================================================
  var K30 = { col:0x94A3B8, colD:0x7F8792, colT:0xA8B0BA, body:0xCBD5E1, lite:0xE2E8F0, hole:0x475569, glass:0x456E8D,
    room:0x94A3B8, roof:0x991B1B, roofD:0x7F1D1D, wheel:0x475569, hub:0xF59E0B, stone:0xA8A29E, stoneD:0x78716C, deck:0xB8C0CA, road:0x4B5563 };
  // a section's skin (decor on its core columns): a plain concrete face, two tall window slits per face, a light band at the joint,
  // a corner pier at each corner
  function liftF(cs, y, sh, sx, sz){ var K = K30;
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, hh = H.near(cs, X ? f[0]*sx/2 : 0, X ? 0 : f[1]*sz/2);
      kd(hh, "box", K.body, X ? f[0]*(e + 0.04) : 0, y + sh/2, X ? 0 : f[1]*(e + 0.04), X ? 0.08 : L, sh, X ? L : 0.08);
      [-0.22, 0.22].forEach(function(v){ var u = v*L, h2 = H.near(cs, X ? f[0]*sx/2 : u, X ? u : f[1]*sz/2);
        kd(h2, "box", K.glass, X ? f[0]*(e + 0.1) : u, y + sh/2, X ? u : f[1]*(e + 0.1), X ? 0.06 : 0.8, sh - 1.8, X ? 0.8 : 0.06); });
      kd(hh, "box", K.lite, X ? f[0]*(e + 0.12) : 0, y + 0.25, X ? 0 : f[1]*(e + 0.12), X ? 0.24 : L + 0.3, 0.5, X ? L + 0.3 : 0.24); });
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(H.near(cs, q[0]*sx/2, q[1]*sz/2), "box", K.col, q[0]*(sx/2 + 0.05), y + sh/2, q[1]*(sz/2 + 0.05), 0.9, sh, 0.9); }); }
  // the top (decor on the top section): slab edge, rail, a machine room, a dark red pitched roof (ridge along x), a round
  // counterweight wheel on each x side of the room (spokes, a yellow hub), a mast with a red light
  function liftCrown(rf, y, sx, sz, P){ var K = K30, top = H.near(rf, 0, 0), rh = P.rh || 3.4, mh = 3.0, w = P.wheel || 4.6;
    kd(top, "box", K.lite, 0, y + 0.15, 0, sx + 0.8, 0.3, sz + 0.8);
    railRect(rf, 0, 0, y + 0.3, sx/2 + 0.25, sz/2 + 0.25, 2.0, K.lite);
    var rx = sx - 1.6, rz = sz - 2.4, y0 = y + 0.3, yr = y0 + mh, ang = Math.atan2(rh, rz/2), pl = Math.sqrt(rh*rh + rz*rz/4) + 0.6;
    kd(top, "box", K.room, 0, y0 + mh/2, 0, rx, mh, rz);
    [1, -1].forEach(function(s){ kd(top, "box", K.hole, 0, y0 + mh*0.55, s*(rz/2 + 0.03), rx*0.6, mh*0.35, 0.06); });             // window bands
    kd(top, "box", K.room, 0, yr + rh*0.32, 0, rx - 0.2, rh*0.64, rz*0.6);                                                          // gable fill
    [1, -1].forEach(function(s){ kd(top, "box", K.roof, 0, yr + rh/2, s*rz/4, rx + 0.8, 0.3, pl, s*ang, 0, 0); });                   // roof planes
    kd(top, "box", K.roofD, 0, yr + rh + 0.05, 0, rx + 0.9, 0.3, 0.4);                                                              // ridge
    [1, -1].forEach(function(s){ var wx = s*(rx/2 + 0.35), wy = yr + 0.6;
      kd(top, "cyl", K.wheel, wx, wy, 0, w, 0.35, w, 0, 0, Math.PI/2);
      kd(top, "cyl", K.lite, wx, wy, 0, w*0.72, 0.4, w*0.72, 0, 0, Math.PI/2);
      for(var k = 0; k < 4; k++) kd(top, "box", K.wheel, wx, wy, 0, 0.45, w*0.7, 0.22, k*Math.PI/4, 0, 0);
      kd(top, "cyl", K.hub, wx, wy, 0, 0.8, 0.5, 0.8, 0, 0, Math.PI/2); });
    kd(top, "icyl", K.colD, sx*0.32, y + 2.8, -sz*0.32, 0.25, 5.0, 0.25); kd(top, "sph", 0xEF4444, sx*0.32, y + 5.4, -sz*0.32, 0.35, 0.35, 0.35); }
  // the top girder between the towers (decor riding the section of T1 at that height, so it leaves with T1): g = [x0, x1, z0, z1, y0, y1]
  // in T1's frame; two trusses (chords + diagonals) and cross beams
  function liftGirder(secs, g, sh, gh){ var K = K30, x0 = g[0], x1 = g[1], z0 = g[2], z1 = g[3], y0 = g[4], y1 = g[5], L = z1 - z0, zc = (z0 + z1)/2, i;
    var k = Math.min(secs.length - 1, Math.max(0, Math.floor((y0 - gh)/sh))), h = H.near(secs[k], (x0 + x1)/2, z0);
    [x0 + 0.3, x1 - 0.3].forEach(function(x){
      kd(h, "box", K.col, x, y1 - 0.25, zc, 0.5, 0.5, L); kd(h, "box", K.col, x, y0 + 0.25, zc, 0.5, 0.5, L);
      var n = Math.max(2, Math.round(L/1.8));
      for(i = 0; i < n; i++){ var za = z0 + i*L/n, zb = z0 + (i + 1)*L/n; bar(h, K.colD, x, i % 2 ? y1 - 0.4 : y0 + 0.4, za, x, i % 2 ? y0 + 0.4 : y1 - 0.4, zb, 0.22); } });
    for(i = 0; i <= 3; i++) kd(h, "box", K.colD, (x0 + x1)/2, y1 - 0.25, z0 + i*L/3, x1 - x0, 0.3, 0.3); }
  // the stone cladding of T2's ground storey (P.clad = faces, P.ct thick, 3 courses up to P.chh or the ground storey height): members
  // (key g7uLbStone, hollow-ish stone, not "upright": the base rule takes them as the storey's skin and crushes them once the tower
  // goes), their own bond group bgC (bonded to each other and to the ground anchor, never to the tower). A TNT tapped on the stone sits
  // on the stone, P.ct from the column behind it (spec §5: "the stone takes the blast").
  var CLAD_D = 0.35;
  MEMBERS.g7uLbStone = Object.assign({}, MEMBERS.stone || MEMBERS.concrete, { density:((MEMBERS.stone && MEMBERS.stone.density) || 2200)*CLAD_D, shatter:4, ns:true });
  // ns (web isUpright): the plan selectors ("T2:x-") skip the stone, it is no column (the z+ course's x- end sat within 0.5 m of the x- row)
  MATS.g7uLbStone = MATS.stone || MATS.concrete;
  function liftClad(P, hx, hz, gh, bgC){ var n1 = blocks.length, K = K30, t = P.ct || 1.5, ch = P.chh || gh, nt = 3, th = ch/nt, fs = P.clad || [];
    fs.forEach(function(f){ var X = f[0] === "x", s = f[1] === "+" ? 1 : -1, e = (X ? hx : hz) + 0.02 + t/2, a0 = -(X ? hz : hx), a1 = X ? hz : hx;
      if(X && fs.indexOf("z+") >= 0) a1 += 0.02 + t;   // the x faces take the corner with a z face
      if(X && fs.indexOf("z-") >= 0) a0 -= 0.02 + t;
      var Ln = a1 - a0, n = Math.max(2, Math.round(Ln/2.8)), dl = Ln/n, o = e + t/2 + 0.02;
      for(var k = 0; k < nt; k++) for(var j = 0; j < n; j++){ var u = a0 + (j + 0.5)*dl, yc = k*th + th/2;
        var q = mem("g7uLbStone", X ? s*e : u, yc, X ? u : s*e, X ? t : dl - 0.02, th - 0.02, X ? dl - 0.02 : t, 0, null, null, K.stone);
        kd(q, "box", K.stoneD, X ? s*o : u, yc + th/2 - 0.1, X ? u : s*o, X ? 0.06 : dl, 0.2, X ? dl : 0.06);                           // course joint
        kd(q, "box", K.stoneD, X ? s*o : u + dl/2 - 0.05, yc, X ? u + dl/2 - 0.05 : s*o, X ? 0.06 : 0.1, th, X ? 0.1 : 0.06);         // head joint
        if(k === nt - 1) kd(q, "box", K.stoneD, X ? s*e : u, ch + 0.12, X ? u : s*e, X ? t + 0.2 : dl, 0.24, X ? dl : t + 0.2); } });   // coping
    bgSet(n1, bgC); }
  // S: the road span (part frame). P.L = its length along z: from the T1 face (z -L/2 - 0.01) to the T2 face (z +L/2 + 0.01); P.w wide
  // (x), deck centre at P.y, P.t deep. The deck is in T1's body group P.bgA (bonded to T1's z+ face, weak); a stone corbel P.cl long
  // under its far end is in T2's group P.bgB (bonded to T2's z- face): the deck only RESTS on it, so it never pulls T2 when T1 goes
  // (spec §5 gate 3), and it slides off and drops when T1 tips. The top girder is decor on T1 (P.girder of g7uPilotis).
  var SPAN_D = 0.35;
  MEMBERS.g7uLbDeck = Object.assign({}, MEMBERS.g7uPtCore, { density:conD*SPAN_D, hide:true, shatter:3.5 }); MATS.g7uLbDeck = MATS.g7uPtCore;
  V5_PARTS.g7uLiftSpan = function(P){
    var K = K30, L = P.L || 5.5, w = P.w || 6.0, y = P.y || 14.0, t = P.t || 1.2, cl = P.cl || 1.0, ch = P.chc || 0.8, n0 = blocks.length, i;
    // P.gap: a movement joint at the T2 end (the body is P.gap short of T2's face, the decor still spans it): flush, the deck was a wedge
    // between the towers and rammed T2 off its columns when T1's core burst (Unity 21/12: T2 down in wave 1 in ~10-15 % of the runs)
    var gap = P.gap || 0, dk = mem("g7uLbDeck", 0, y, -gap/2, w - 0.02, t, L - gap, 2, null, null, K.deck); dk.weak = true;
    kd(dk, "box", K.deck, 0, y, 0, w, t, L);
    kd(dk, "box", K.road, 0, y + t/2 + 0.03, 0, w - 1.4, 0.06, L);                                                                     // road
    for(i = 0; i < 3; i++) kd(dk, "box", 0xF8FAFC, 0, y + t/2 + 0.07, -L/2 + (i + 0.5)*L/3, 0.15, 0.02, L/6);                        // centre dashes
    [-1, 1].forEach(function(s){ var xr = s*(w/2 - 0.25);
      kd(dk, "box", K.col, s*(w/2 - 0.1), y - 0.35, 0, 0.2, t + 0.7, L);                                                               // fascia girder
      kd(dk, "box", K.lite, xr, y + t/2 + 1.0, 0, 0.1, 0.1, L); kd(dk, "box", K.lite, xr, y + t/2 + 0.5, 0, 0.06, 0.06, L);              // rail
      for(var r = 0; r <= 5; r++) kd(dk, "ibox", K.lite, xr, y + t/2 + 0.5, -L/2 + r*L/5, 0.1, 1.0, 0.1); });
    bgSet(n0, P.bgA || 361);
    var n1 = blocks.length, cb = mem("g7uLbStone", 0, y - t/2 - ch/2 - 0.01, L/2 - cl/2 + 0.01, w - 0.02, ch, cl, 2, null, null, K.stone);
    kd(cb, "box", K.stoneD, 0, y - t/2 - ch - 0.1, L/2 - cl/2 + 0.01, w - 0.4, 0.2, cl - 0.2);
    bgSet(n1, P.bgB || 366);
    return { w:w + 1, d:L + 1 };
  };
  // ==================================================================================================================
  // U38 · Braced Tower (slot 38, U-200 lô L37-45: on the ground, concrete + steel, HARD, lesson L6 "pile the bombs on the hard spot",
  // catalog U-99 #10 steel braced frame + #01 a hard pier): a 66 m glass office tower on an open 8 m ground storey with NO grid of
  // columns: its x- side stands on a STEEL braced frame (two steel columns + a steel panel, X braces drawn on it: TNT only clangs on
  // steel), its x+ side on ONE fat concrete pier (P.pw, visibly thick; hp x P.pk via hpK, see build.js U-98) in the middle of the face,
  // the x+ corners cantilevered. Lose the pier and the tower hangs on the steel frame only: its bonds give and it falls +x. The upper
  // faces carry steel X bracing on x- / z+ / z- (the "braced" read) and plain concrete fins on x+ (the face that gives).
  // Physics only (no base rule: the ground storey is mostly steel, BASE setup skips it). Spec unity/levels-gd/U38. No real names.
  // ==================================================================================================================
  var K38 = { steel:0x5E6B7D, steelL:0x8A99AD, steelD:0x46505E, conc:0xA7A39A, concT:0xBDB8AE, concD:0x8C877E, body:0xB9C0C8,
    lite:0xDDE2E8, glass:0x35506A, glassL:0x4F7393, lobby:0x26323F };
  V5_PARTS.g7uBraced = function(P){
    var n0 = blocks.length, hx = P.hx || 5, hz = P.hz || 5, gh = P.gh || 8, H0 = P.hs || 66, ns = P.ns || 8, bg0 = P.bg0 || 401, K = P.pal ? Object.assign({}, K38, P.pal) : K38;   // U-236 L48 (P.pal): decor colours; no P.pal keeps K38 (L38)
    var sx = 2*hx, sz = 2*hz, cx = sx/2, cz = sz/2, sh = (H0 - gh)/ns, chp = P.chp || 8, dk = 1.0, ch = gh - dk, sw = P.sw || 1.0, pw = P.pw || 2.6, pt = P.pt || 0.4;
    var MT = api.mat("concrete"), dKey = MEMBERS.a1mdC ? "a1mdC" : MT.deck, i, k;
    var base = addBlock(0, -0.25, 0, sx + 1.4, 0.5, sz + 1.4, "base", {anchor:true}); kd(base, "box", K.concD, 0, 0.1, 0, sx + 1.2, 0.2, sz + 1.2);
    // x-: the steel frame, ONE steel member the full width of the face (a single heavy body: a blast only clangs on it and cannot shove
    // a lone column off its bonds, as two steel columns + a panel did on the web: 3 TNT on a corner column dropped T -x). The corner
    // columns, the X braces, the chords and the rivet bands are decor on it.
    var fx = -hx + sw/2, zl = hz - 0.02, fr = mem("steel", fx, ch/2, 0, sw, ch - 0.04, 2*zl, 0), perS = api.perTnt(fr);
    fr.hp = fr.hp0 = Math.max(fr.hp, perS*((P.ftnt || 8) - 1) + perS*0.6);   // steel is not immune (RULES): P.ftnt TNT in one blast, twice the pier
   
    [-1, 1].forEach(function(s){ var cz2 = s*(hz - 0.5);
      kd(fr, "box", K.steel, fx, ch/2, cz2, sw + 0.2, ch, 1.0); kd(fr, "box", K.steelL, fx, ch - 0.3, cz2, sw + 0.4, 0.4, 1.3); kd(fr, "box", K.steelL, fx, 0.3, cz2, sw + 0.4, 0.6, 1.3);
      var ox = fx + s*(sw/2 + 0.1);
      bar(fr, K.steelL, ox, 0.5, -zl + 1.0, ox, ch - 0.5, zl - 1.0, 0.36); bar(fr, K.steelL, ox, 0.5, zl - 1.0, ox, ch - 0.5, -zl + 1.0, 0.36);
      kd(fr, "box", K.steelL, ox, ch/2, 0, 0.12, 0.5, 2*zl - 1.6); kd(fr, "box", K.steelL, ox, ch - 0.4, 0, 0.12, 0.5, 2*zl - 1.6);
      kd(fr, "box", K.steelD, ox, ch/2, 0, 0.14, 1.0, 1.0); });
    kd(fr, "box", K.steelD, fx, ch/2, 0, sw - 0.1, ch - 1.6, 2*zl - 2.2);   // the dark web between the chords (reads as an open truss)
    // x+: the one concrete pier, middle of the face (thick on purpose: "this one takes a pile"), a wider head and foot
    // U-260 L38 v4 (P.pz): TWO fat piers at z = -P.pz / +P.pz instead of the one in the middle (both must go: one pile each; one left,
    // the tower still stands on the steel frame + the other pier, a wide stance a lone shove cannot tip). No P.pz keeps one pier (L48).
    (P.pz ? [-P.pz, P.pz] : [0]).forEach(function(pz){
      var pr = mem(MT.pier, hx - pw/2, ch/2, pz, pw, ch, pw, 0), per = api.perTnt(pr); pr.hp = pr.hp0 = Math.max(1, per*((P.ptnt || 4) - 1) + per*0.6);   // P.ptnt TNT in one blast
      kd(pr, "box", K.concT, hx - pw/2, ch - 0.4, pz, pw + 0.5, 0.8, pw + 0.5); kd(pr, "box", K.concD, hx - pw/2, 0.3, pz, pw + 0.3, 0.6, pw + 0.3);
      for(var bl = 0; bl < 3; bl++) kd(pr, "box", K.concD, hx - pw/2, 1.6 + bl*1.7, pz, pw + 0.06, 0.12, pw + 0.06); });   // board lines: a cast pier
    var d = mem(dKey, 0, ch + dk/2, 0, sx - 0.06, dk, sz - 0.06, 0); d.tint = K.concT; d.hp = d.hp0 = d.hp*4;
    kd(d, "box", K.lite, 0, gh - 0.5, 0, sx + 0.4, 1.0, sz + 0.4);
    kd(d, "box", K.lobby, -0.6, (gh - 1.2)/2 + 0.1, 0, sx - 6.2, gh - 1.3, sz - 4.0);                                 // a dark glass lobby set back
    kd(d, "box", K.steelD, -0.6, gh - 1.2, 0, sx - 6.0, 0.15, sz - 3.8);
    // the core sections (hidden concrete, 2 x 2 per section) and the faces
    var y = gh, secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(var j = 0; j < 2; j++){ var q = mem("g7uPtCore", (i - 0.5)*cx, y + sh/2, (j - 0.5)*cz, cx - 0.02, sh - 0.02, cz - 0.02, 1 + k);
        q.hp = q.hp0 = q.hp*chp; cs.push(q); }
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, sg = X ? f[0] : f[1], brace = !(X && f[0] > 0);
        var at = function(u){ return H.near(cs, X ? f[0]*sx/2 : u, X ? u : f[1]*sz/2); };
        var P3 = function(u, o){ return X ? [sg*(e + o), u] : [u, sg*(e + o)]; };
        for(var c = 0; c < 4; c++){ var u = -L/2 + (c + 0.5)*L/4, p = P3(u, 0.03);
          kd(at(u), "box", c % 2 ? K.glass : K.glassL, p[0], y + sh/2, p[1], X ? 0.06 : L/4 - 0.06, sh - 0.06, X ? L/4 - 0.06 : 0.06); }
        var nf = Math.max(1, Math.round(sh/3.6));
        for(var fl = 0; fl < nf; fl++){ var fy = y + fl*sh/nf + 0.2, pb = P3(0, 0.12);
          kd(at(0), "box", K.beam || K.lite, pb[0], fy, pb[1], X ? 0.24 : L + 0.2, 0.4, X ? L + 0.2 : 0.24); }   // K.beam: L48 gold floor beams
        if(brace){ var pa = P3(-L/2 + 0.4, 0.35), pz = P3(L/2 - 0.4, 0.35), y0 = y + 0.4, y1 = y + sh - 0.2;
          if(P.chev){ var pt2 = P3(0, 0.35);   // U-236 L48 (P.chev): chevron / K brace, both bottom corners up to the top middle (decor)
            bar(at(0), K.steel, pa[0], y0, pa[1], pt2[0], y1, pt2[1], 0.45); bar(at(0), K.steel, pz[0], y0, pz[1], pt2[0], y1, pt2[1], 0.45); }
          else { bar(at(0), K.steel, pa[0], y0, pa[1], pz[0], y1, pz[1], 0.45); bar(at(0), K.steel, pz[0], y0, pz[1], pa[0], y1, pa[1], 0.45); }
          var pm = P3(0, 0.3); kd(at(0), "box", K.steelD, pm[0], P.chev ? y1 - 0.4 : y + sh/2, pm[1], X ? 0.3 : 1.0, 1.0, X ? 1.0 : 0.3); }               // gusset plate
        else for(var m2 = 1; m2 < 8; m2++){ var um = -L/2 + m2*L/8, pf = P3(um, 0.3);
          kd(at(um), "box", K.body, pf[0], y + sh/2, pf[1], X ? 0.6 : 0.24, sh, X ? 0.24 : 0.6); }                                // x+: concrete fins
        [-1, 1].forEach(function(s2){ var pc = P3(s2*(L/2 - 0.15), 0.2); kd(at(s2*L/2), "box", K.steel, pc[0], y + sh/2, pc[1], X ? 0.4 : 0.5, sh, X ? 0.5 : 0.4); }); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = H.near(rf, 0, 0);
    kd(top, "box", K.lite, 0, y + 0.15, 0, sx + 0.8, 0.3, sz + 0.8); railRect(rf, 0, 0, y + 0.3, hx + 0.2, hz + 0.2, 2.0, K.steelL);
    kd(top, "box", K.steelD, -1.5, y + 1.3, 0, 4.5, 2.4, 6.0);                                                                    // plant room
    kd(H.near(rf, -hx, 0), "box", K.steel, -hx + 1.2, y + 4.0, 0, 0.5, 8.0, 0.5); kd(H.near(rf, -hx, 0), "lit", 0xFF6B5B, -hx + 1.2, y + 8.2, 0, 0.4, 0.4, 0.4);   // mast + warning lamp
    bar(H.near(rf, -hx, 0), K.steelL, -hx + 1.2, y + 0.3, -2.5, -hx + 1.2, y + 7.0, 0, 0.18); bar(H.near(rf, -hx, 0), K.steelL, -hx + 1.2, y + 0.3, 2.5, -hx + 1.2, y + 7.0, 0, 0.18);
    bgSet(n0, bg0);
    return { w:sx + 2, d:sz + 2 };
  };
})();
