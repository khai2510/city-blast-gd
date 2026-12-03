  // ---- main/fx1203d.js (FIX-1203d, D-blast-SUBMIT 03/12 "hide the Shop tab in 1.0": real-money items exist but StoreKit is not
  // wired, and App Review 2.1 rejects purchase buttons that do nothing). Closed economy in 1.0: coins earned in play, Upgrades and
  // the booster "Get more" sheet paid with coins stay; every real-money / "coming soon" entry point is hidden.
  // The hiding itself is CSS in <head> (main/fx1203d-patch.js, classes set before the first paint):
  //   html.fx3shop: the Shop tab (the tab bar re-spaced to 2 columns), the coin "+", Daily, No Ads (Home), the Shop screen, Restore
  //     Purchases (Shop footer + Settings), the Fail Offer row; the map's last "MORE SOON" board reads "CITY LIMITS" (no padlock).
  //   html.fx3nodev: the dev level picker ("Level" button + its panel); ?dev=1 shows it (it used to be on unless ?dev=0).
  // This part (inside main): relabels the "MORE SOON" board on every map (re)build, keeps the Shop tab out of the tab order, and the
  // test API. Nothing else links into the shop: "Get more" / the +1 TNT rescue / Upgrades are coin-priced and say "need more".
  // ?shop=1 = the shop entries as before (for the 1.1 work); ?dev=1 = the picker; ?fx1203d=0 = everything as before.
  (function(){
    var Q3 = new URLSearchParams(location.search), D = document.documentElement;
    var FX = window.__blast.fx1203d = { on:Q3.get("fx1203d") !== "0", shopHidden:D.classList.contains("fx3shop"), devHidden:D.classList.contains("fx3nodev"), soonMarked:0, err:null };
    if(!FX.on || !FX.shopHidden) return;
    try{
      var ts = document.getElementById("toStore"); if(ts){ ts.setAttribute("tabindex", "-1"); ts.setAttribute("aria-hidden", "true"); }
      // the painted map has a district sign under that board, so the board stays and only its words change (no promise of more)
      var mark = function(){
        var w = document.getElementById("cmWorld"); if(!w) return;
        var bs = w.querySelectorAll(".cmBoard:not(.fx3end)");
        for(var i = 0; i < bs.length; i++) if(/^\s*more soon\s*$/i.test(bs[i].textContent || "")){ bs[i].classList.add("fx3end"); bs[i].innerHTML = "<b>CITY LIMITS</b>"; FX.soonMarked++; }
      };
      var w0 = document.getElementById("cmWorld");
      if(w0 && typeof MutationObserver === "function") new MutationObserver(mark).observe(w0, { childList:true, subtree:true });
      mark();
    }catch(e){ FX.err = String(e && e.message || e); }
  })();
  // ---- end main/fx1203d.js
