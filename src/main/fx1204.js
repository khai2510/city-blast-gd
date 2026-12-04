  // ---- main/fx1204.js (FIX-1204, Khai 04/12: "the shaking is still random, on very many levels" = on the phone the CAMERA itself
  // suddenly jolts; "the camera angle is still not fixed on many levels, above all the hard ones"). Group A, camera only (D-blast-NONEW:
  // no new button, text, rule or element; no member, level data, physics or score change; R-11 / physprof unchanged).
  // Measured on v59 (= main 577d287), 393 x 852, a fake 60 Hz clock, 8 fixed world points projected through the drawn camera each frame
  // (levels-gd/FIX-1204): the planning view is still on every level, the BLAST shake is the designed one (trauma / kick, 0.25-0.4 s), but
  //   J1 every time planning RESUMES after a blast (any wave that does not end the level: most first waves), FIX-1202a's reframe ran the
  //      whole camera chain at 8x game time from the first plan frame. frame.js' 0.5 s R22 refit is an ease-out cubic, so at 8x its first
  //      frame does 61 % of the move: 8-105 px in ONE frame (median 34 px) on 54 of 56 slots, then decaying over ~10 frames. When it
  //      fires depends on the plan (how much fell, whether TNT is left), which is why it felt random.
  //   J2 on the Mac hard levels (14 19 34 39 44) the F5 (b) live correction ping-ponged the view offset 1-3 px every 3rd frame once
  //      planning opened (a lot box a little wider than the window, pushed against one side, then the other) and kept a 0.1 px flicker
  //      for 2 s (fix in frame.js FIX-1204 (b): a box that cannot fit is centred).
  //   J3 a touch in the opening whipped the locked turn (FIX-1203a, merged into this branch).
  // J1 fix: the reframe keeps its rule (taps wait until the view is still, then planning is exactly as before), but its speed follows
  //   the view: it starts at K0 x game time and each frame scales by (VPX px/s x dt) / (what the view moved last frame), at most x GROW
  //   per frame, between K0 and the old WARP 8. A big reframe now runs as an ease-in / ease-out at <= ~6 px a frame (0.6-0.9 s); a small one
  //   reaches 8x within ~8 frames, as before. It may not end before the speed has reached READY_K (a slow first frame is not "still"); cap
  //   WARP_MAX 3 s (was 1.5 s; the old cap was never reached at 8x). Reduce Motion: unchanged (the reframe is a cut).
  // ?fx1204=0 = today's camera exactly (also frame.js FIX-1204 a / b); ?fx1204cam=0 = only the hard-level camera (frame.js a) off.
  // Test API: window.__blast.fx1204.
  (function(){
    var Q4 = new URLSearchParams(location.search), OFF4 = Q4.get("fx1204") === "0" || Q4.get("fx1204jit") === "0", F2 = window.__blast.fx1202a, FR4 = window.__blast.frame;   // ?fx1204jit=0 = the jolt fixes off, the hard-level camera kept
    var FX = window.__blast.fx1204 = { on:!OFF4, warps:0, maxK:0, frames:0, hcam:Q4.get("fx1204") !== "0" && Q4.get("fx1204cam") !== "0", log:[] };
    if(OFF4 || !F2 || !F2.on) return;
    var K0 = 0.35, KMAX = 8, GROW = 1.5, VPX = 360, READY_K = 4;
    FX.cfg = { K0:K0, KMAX:KMAX, GROW:GROW, VPX:VPX, READY_K:READY_K, WARP_MAX:3000 };
    F2.warpMax = 3000;
    F2.warpK = function(W, rdt){
      if(W.k4 == null){ W.k4 = K0; W.mv4 = null; FX.warps++; }
      else { var mv = +F2.mv || 0, tgt = VPX*Math.max(1/240, Math.min(0.1, rdt || 1/60)), f = mv > 1e-3 ? tgt/mv : GROW;
        W.k4 = Math.max(K0, Math.min(KMAX, W.k4*Math.max(0.5, Math.min(GROW, f)))); }
      FX.frames++; if(W.k4 > FX.maxK) FX.maxK = +W.k4.toFixed(2);
      return W.k4; };
    F2.warpReady = function(W){ return W.k4 == null || W.k4 >= READY_K; };
    FX.state = function(){ var w = null; try{ w = F2.state(); }catch(e){} return { on:FX.on, hcam:FX.hcam, camHard:FR4 && FR4.camHard ? FR4.camHard() : null, warps:FX.warps, maxK:FX.maxK, frames:FX.frames, warp:w && w.warp, mv:w && w.mv }; };
  })();
  // ---- end main/fx1204.js
