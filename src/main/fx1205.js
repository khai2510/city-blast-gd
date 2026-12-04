  // ---- main/fx1205.js (ws-feel FIX-1205, Khai 04/12 "trên điện thoại camera tự nhiên rung"; group A, camera only, D-blast-NONEW: no new
  // button, text, rule or element; no member, level data, physics or score change; physprof unchanged).
  // Measured on ws-feel (= main + fix-1204), 393 x 852, a PHONE-LIKE fake clock (src/tools/camjit.js): planning is still (0 px) on every
  // level tried, but the post-blast reframe (FIX-1202a warp + FIX-1204 speed) is a chain of separate moves that read as a shudder:
  //   the turn eases in, slows to 0.45 px a frame mid-way, speeds up again (the speed follows the view it just moved = a loop that hunts),
  //   then frame.js F5 (b) reads the drawn box and adds a sideways correction TWICE (every 3rd frame, each with its own 0.25 s ease):
  //   L3 per-frame speed 1.9 -> 0.5 -> 1.5 -> 2.9 -> 0.2 -> 3.3 -> 0 px, the picture also goes up then back down 7 px.
  // Fix ("one glide"): on the first frame of the warp the camera chain is run to rest inside that frame (the Reduce Motion cut of UX-152:
  //   every correction, F5 (b) included, lands there), the pose at rest is the target, and what is DRAWN glides once from the old pose to
  //   it: an orbit around the point the new view looks at (azimuth / elevation / radius), the turn slerped, the view offset eased, one
  //   ease-in-out (sine) of 0.45-1.0 s by how far the picture moves (<= ~8 px a frame at the peak for a 200 px reframe). The chain itself
  //   stays at rest under it: each frame the rest pose is put back before the chain runs and the glide pose set after it, so every reader
  //   (frame.js offset bookkeeping, taps, overlays) sees a coherent camera. Taps wait until the glide is over (FX.warpReady).
  //   Reduce Motion: unchanged (the cut). ?fx1205=0 = FIX-1204 as merged; ?fx1204jit=0 (JOLT FIX OFF) turns it off too. Test API: window.__blast.fx1205.
  (function(){
    var Q5 = new URLSearchParams(location.search), OFF5 = Q5.get("fx1205") === "0" || Q5.get("fx1204jit") === "0",   /* the test panel's JOLT FIX OFF = the v59 jolt, this glide off too */ F2 = window.__blast.fx1202a;
    var FX = window.__blast.fx1205 = { on:!OFF5, glides:0, last:null, log:[] };
    if(OFF5 || !F2 || !F2.on) return;
    var T_MIN = 0.45, T_MAX = 1.1, T0 = 0.35, PXS = 420, FF_N = 80;   // peak = pi/2 x d/T: <= ~7.5 px a 16.7 ms frame up to ~300 px
    FX.cfg = { T_MIN:T_MIN, T_MAX:T_MAX, T0:T0, PXS:PXS };
    var G = null, V3 = THREE.Vector3, _a = new V3(), _b = new V3(), _c = new V3(), _q = new THREE.Quaternion();
    var pose = function(){ var v = camera.view; return { p:camera.position.clone(), q:camera.quaternion.clone(), ox:v ? v.offsetX : 0, oy:v ? v.offsetY : 0, hv:!!v }; };
    var put = function(P){ camera.position.copy(P.p); camera.quaternion.copy(P.q); if(P.hv) camera.setViewOffset(VW, VH, P.ox, P.oy, VW, VH); camera.updateMatrixWorld(); };
    var proj = function(P, w){ var s = pose(); put(P); camera.updateProjectionMatrix(); _a.copy(w).project(camera); var r = [(_a.x + 1)/2*VW, (1 - _a.y)/2*VH]; put(s); camera.updateProjectionMatrix(); return r; };
    var sph = function(p, c){ var x = p.x - c.x, y = p.y - c.y, z = p.z - c.z, h = Math.hypot(x, z); return { az:Math.atan2(x, z), el:Math.atan2(y, h), r:Math.hypot(h, y) }; };
    var pivot = function(E){ var f = _b.set(0, 0, -1).applyQuaternion(E.q), fy = typeof focusY === "number" ? focusY : 0, t = f.y < -0.05 ? (fy - E.p.y)/f.y : -1;
      if(!(t > 0) || t > 400){ t = E.p.distanceTo(_c.set(0, fy, 0)); } return E.p.clone().addScaledVector(f, t); };
    var start = function(S0, E){
      var c = pivot(E), a = sph(S0.p, c), b = sph(E.p, c), daz = b.az - a.az; while(daz > Math.PI) daz -= 2*Math.PI; while(daz < -Math.PI) daz += 2*Math.PI;
      var W = [c, c.clone().add(_c.set(5, 0, 0)), c.clone().add(_c.set(-5, 0, 0)), c.clone().add(_c.set(0, 0, 5)), c.clone().add(_c.set(0, 0, -5)), c.clone().add(_c.set(0, 6, 0))], d = 0;
      W.forEach(function(w){ var u = proj(S0, w), v = proj(E, w); d = Math.max(d, Math.hypot(u[0] - v[0], u[1] - v[1])); });
      var T = Math.max(T_MIN, Math.min(T_MAX, T0 + d/PXS));
      G = { S0:S0, rest:E, c:c, a:a, daz:daz, b:b, T:T, t:0, d:d, n:0 };
      FX.glides++; FX.last = { d:+d.toFixed(1), T:+T.toFixed(2), daz:+(daz*180/Math.PI).toFixed(1), frames:0 }; FX.log.push(FX.last); if(FX.log.length > 12) FX.log.shift();
    };
    var draw = function(){   // the glide pose for G.t, toward the CURRENT rest pose (a HUD change during the glide is followed)
      var e = Math.min(1, G.t/G.T); e = 0.5 - 0.5*Math.cos(Math.PI*e);
      var R = G.rest, b = sph(R.p, G.c), daz = b.az - G.a.az; while(daz > Math.PI) daz -= 2*Math.PI; while(daz < -Math.PI) daz += 2*Math.PI;
      var az = G.a.az + daz*e, el = G.a.el + (b.el - G.a.el)*e, r = G.a.r + (b.r - G.a.r)*e, ch = Math.cos(el)*r;
      camera.position.set(G.c.x + Math.sin(az)*ch, G.c.y + Math.sin(el)*r, G.c.z + Math.cos(az)*ch);
      _q.copy(G.S0.q).slerp(R.q, e); camera.quaternion.copy(_q);
      if(R.hv) camera.setViewOffset(VW, VH, G.S0.ox + (R.ox - G.S0.ox)*e, G.S0.oy + (R.oy - G.S0.oy)*e, VW, VH);
      camera.updateMatrixWorld(); };
    var wr0 = F2.warpReady;
    F2.warpReady = function(W){ if(G) return false; return wr0 ? wr0(W) : true; };
    var ucG = updateCamera;
    updateCamera = function(rdt){
      if(G){ put(G.rest); }
      var before = G ? null : pose(), r = ucG.apply(this, arguments), W2 = F2.w;
      if(!G && W2 && !W2.rm && W2.n === 1 && phase === "plan" && !(typeof REDUCED !== "undefined" && REDUCED)){
        // run the chain (FIX-1202a's warp, at its own speed) to rest inside this frame: the same loop as the Reduce Motion cut
        G = { pending:true };   // FIX-1202a's warp (the tap gate) may not end inside the loop below
        var lp = new V3(), lq = new THREE.Quaternion(), lo = [0, 0], k, q0 = 0, vv;
        for(k=0;k<FF_N;k++){ ucG.call(this, 0.1); vv = camera.view || { offsetX:0, offsetY:0 };   // at rest = position, turn AND view offset (F5 (b) moves the offset only)
          if(k && camera.position.distanceToSquared(lp) < 1e-8 && Math.abs(camera.quaternion.dot(lq)) > 1 - 1e-10 && Math.abs(vv.offsetX - lo[0]) < 0.01 && Math.abs(vv.offsetY - lo[1]) < 0.01){ if(++q0 >= 4) break; } else q0 = 0;
          lp.copy(camera.position); lq.copy(camera.quaternion); lo[0] = vv.offsetX; lo[1] = vv.offsetY; }
        start(before, pose()); G.ff = k; }
      if(G){
        if(phase !== "plan"){ G = null; return r; }   // a level end / result during the glide: the chain's own pose
        G.rest = pose(); G.t += Math.max(0, Math.min(0.1, rdt || 0)); G.n++;
        if(G.t >= G.T){ FX.last.frames = G.n; G = null; } else draw(); }
      return r; };
    FX.state = function(){ return { on:FX.on, glides:FX.glides, active:!!G, t:G ? +G.t.toFixed(3) : null, T:G ? G.T : null, last:FX.last }; };
  })();
  // ---- end main/fx1205.js
