  // ---- main/fx1211.js (ws-feel FIX-1211, tester 06/12 UX-174 via Art / Lead: "sau một cú vung mà còn lượt ném thì ô bóng giữ viền vàng
  // mà bấm không làm gì"; D-blast-NONEW: no new element, no rule change).
  // Measured (main 81961e3, L9, 3 Wrecking Balls, a swing through window.__blast.boost.throwSug): from the swing until ballResolve (here
  //   ~5 s of game time: hit at 4.2 s, the ball gone at 4.55 s, resolved after it) the chip is DISABLED (bstSync: ballBusyNow) but polish R20
  //   draws it ARMED (r20arm = gold ring + 1.08 scale, because ballAim is still true), so a tap in that window does nothing on a gold
  //   button. After ballResolve the chip is fine (not armed, enabled, badge x1; a tap re-opens the aim).
  // Fix: the armed look needs a usable chip: r20arm only while the ball is aimed AND not swinging (ballLive null). During the swing the
  //   chip shows its disabled look; nothing else changes. ?fx1211=0 = before.
  (function(){
    var FX = window.__blast.fx1211 = { on:new URLSearchParams(location.search).get("fx1211") !== "0", fixed:0 };
    if(!FX.on) return;
    var bs11 = bstSync;
    bstSync = function(){ var o = bs11.apply(this, arguments);
      try{ var w = $("bbar") && $("bbar").querySelector('[data-k="wreck"]');
        if(w && w.classList.contains("r20arm") && (ballLive || w.disabled)){ w.classList.remove("r20arm"); FX.fixed++; } }catch(e){}
      return o; };
  })();
  // ---- end main/fx1211.js
