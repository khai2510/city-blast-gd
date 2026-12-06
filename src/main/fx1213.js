  // ---- main/fx1213.js (ws-feel FIX-1213, tester 06/12 UX-158 data via Lead: save.coins 10 -> 125 in L2, 400 -> 644 in L3 during the
  // attempt, back at the card; D-blast-NONEW: no new element, no economy change).
  // FIX-1202d keeps an attempt's debris coins PENDING: they are inside save.coins in memory (the base addCoins), never written to the save,
  //   and tap2 R3 settles at the card (a win pays 10 / 20 / 30). The HUD pill already shows the settled count (polish P.pill). But the
  //   mid-level booster card read the raw save.coins: "You have 644" and Buy enabled with coins the player does not own, and after a buy
  //   the pill was set to the raw count (then fell at the card).
  // Fix: inside the mid-level buy card (bstBuyOpen / bstBuy) the pending coins are set aside for the call: the card shows and spends the
  //   settled coins only, the pill shows the settled count after a buy. Nothing changes when nothing is pending. ?fx1213=0 = before.
  (function(){
    var Q13 = new URLSearchParams(location.search), D2 = window.__blast.fx1202d;
    var FX = window.__blast.fx1213 = { on:Q13.get("fx1213") !== "0", wraps:0 };
    if(!FX.on || !D2 || !D2.on || !D2.coins) { FX.on = false; return; }
    var settled = function(fn){ return function(){
      var p = +D2.coins.pend || 0;
      if(!(p > 0) || screen !== "game" || manual) return fn.apply(this, arguments);
      FX.wraps++; save.coins -= p; D2.coins.pend = 0;
      try{ return fn.apply(this, arguments); }
      finally { save.coins += p; D2.coins.pend = p; var v = Math.max(0, save.coins - p); hudCoins = v; $("coinTxt").textContent = v; } }; };
    bstBuyOpen = settled(bstBuyOpen); bstBuy = settled(bstBuy);
  })();
  // ---- end main/fx1213.js
