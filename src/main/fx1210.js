  // ---- main/fx1210.js (ws-feel FIX-1210, tester 05/12 UX-158 via Art / Lead: "số xu trong game tăng ngay trong màn (L1 0 -> 86), lúc ra
  // kết quả tụt về số đầu màn + 10"; D-blast-NONEW: no new element, no economy change).
  // The coin rule is tap2 R3 (decided): a win pays 10 / 20 / 30, a loss 0; "debris coins still fly as a show". The base addCoins still
  //   adds every broken member's coins to save.coins (FIX-1202d keeps them pending, never saved) and hudFlush wrote save.coins into the
  //   HUD counter, so the counter climbed with the show coins during the attempt and fell back at the card (R3 settles: start + reward).
  // Fix: while an attempt's coins are pending (FIX-1202d C.pend) and R3 is on, the HUD counter shows the settled coins (save.coins - pending):
  //   it stays at the start value during the level; the card's payout then counts up to start + reward as before. The flying coins, the
  //   clink and the pill bump stay (the show). ?fx1210=0 = before; ?coin=0 (old base coins) or ?fx1202d=0: not active.
  (function(){
    var Q10 = new URLSearchParams(location.search), D2 = window.__blast.fx1202d, T2a = window.__blast.tap2;
    var FX = window.__blast.fx1210 = { on:Q10.get("fx1210") !== "0", held:0 };
    if(!FX.on || !D2 || !D2.on || !D2.coins || !T2a || !T2a.flags || !T2a.flags().coin) { FX.on = false; return; }
    var hf10 = hudFlush;
    hudFlush = function(){
      var p = +D2.coins.pend || 0;
      if(!(p > 0) || screen !== "game" || manual) return hf10.apply(this, arguments);
      if(!hudDirty) return; hudDirty = false;
      var v = Math.max(0, save.coins - p); FX.held = p;
      if(v !== hudCoins){ hudCoins = v; $("coinTxt").textContent = v; } };
  })();
  // ---- end main/fx1210.js
