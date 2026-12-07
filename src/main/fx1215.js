  // ---- main/fx1215.js (ws-feel FIX-1215, tester 07/12 P1 via Lead: "ở thẻ thua NOT YET!, nút ngôi nhà #rHome chạm 5 lần không về Home";
  // D-blast-NONEW: nothing new, nothing moved).
  // Reproduced (main 973fc66 + ws-feel, L3, one TNT, fail card, 393 x 852): polish R20 UX-54 parks #rHome in the in-level Pause slot
  //   (fixed, 325,22 54 x 54), but the level's #top row is still drawn there and its #pauseBtn sits ABOVE it: elementFromPoint at the
  //   button's centre = the Pause svg, so every tap went to Pause (which does nothing on the result screen); #rHome's click never fired
  //   (0 of 3 taps at 0.3 / 1.5 / 3 s).
  // Fix: while the result screen shows, the in-level Pause button is hidden and takes no taps (the result card has its own Home there).
  //   ?fx1215=0 = before.
  (function(){
    var FX = window.__blast.fx1215 = { on:new URLSearchParams(location.search).get("fx1215") !== "0" };
    if(!FX.on) return;
    var st15 = document.createElement("style"); st15.id = "fx1215Css";
    st15.textContent = "body.fx15res #top #pauseBtn{visibility:hidden!important;pointer-events:none!important}";
    document.head.appendChild(st15);
    var sync = function(){ document.body.classList.toggle("fx15res", screen === "result"); };
    var sr15 = showResult; showResult = function(){ var o = sr15.apply(this, arguments); sync(); return o; };
    var sh15 = show; show = function(){ var o = sh15.apply(this, arguments); sync(); return o; };
  })();
  // ---- end main/fx1215.js
