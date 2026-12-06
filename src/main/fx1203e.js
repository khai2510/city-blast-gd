  // ---- main/fx1203e.js (FIX-1203e, Khai 03/12: a TEST build with the new Gemini art; view only). The skin itself is CSS in <head>
  // (main/fx1203e-patch.js: html.fx3e + gem-art's html.gem with the new images) and the member / ground textures (GEM_TEX).
  // This part (inside main): the Home layers (H02 skyline, H01 ground, H08 clouds, H07 shop, H05 fence, H06 pile, H03 crane, H04
  // building, L14 taxi; the baked hero layer and the drifting taxi hidden), --gh on the new 9-slice slots, and the test API.
  // No rule, level, tap target, button position / size or flow changes. ?fx1203e=0 = everything as before.
  (function(){
    var FX = window.__blast.fx1203e = { on:!!window.FX3E_ON && document.documentElement.classList.contains("fx3e"), gem:document.documentElement.classList.contains("gem"),
      ids:window.FX3E_IDS || {}, layers:0, sized:0, err:null };
    if(!FX.on) return;
    try{
      var pl = document.getElementById("ulPlate");
      if(pl && !window.FX3E_NOHOME && !document.getElementById("fx3eHome")){
        var h = document.createElement("div"); h.id = "fx3eHome"; h.setAttribute("aria-hidden", "true");
        // back to front; the logo, LEVEL sign, Map bubble and Play stay above (they come later in #ulPlate)
        ["sk", "gr", "c1", "c2", "sh", "pi", "fe", "cr", "bu", "tx"].forEach(function(c){ var i = document.createElement("i"); i.className = c; h.appendChild(i); FX.layers++; });
        pl.insertBefore(h, pl.firstChild);
      }
      // --gh (the element's own height) on the new 9-slice slots, as gemart.js does for its own
      var SEL = "#hCoins,#cmCoins,#coinPill,#shopCoins,#lvPill";
      var setH = function(el){ var v = el.offsetHeight; if(v > 0){ el.style.setProperty("--gh", Math.round(v*10)/10 + "px"); } };
      var scan = function(){ var L = document.querySelectorAll(SEL); for(var i = 0; i < L.length; i++) setH(L[i]); FX.sized = L.length; };
      scan();
      if(typeof ResizeObserver === "function"){ var ro = new ResizeObserver(function(es){ es.forEach(function(e){ setH(e.target); }); });
        var L = document.querySelectorAll(SEL); for(var i = 0; i < L.length; i++) ro.observe(L[i]); }
      else setInterval(scan, 500);
      // the 3D inputs in use (check-fix1203e compares them with the asset files): family -> texture key, key -> image length
      FX.tex = function(){ var o = { fam:{}, img:{} };
        try{ Object.keys(FD_MAT).forEach(function(n){ o.fam[n] = { tex:FD_MAT[n].tex, keys:FD_MAT[n].keys.length }; });
          ["gem_glass", "gem_brick", "gem_concrete", "gem_steel", "gem_stone", "gem_pier", "gem_wood", "la_sand", "grass", "tnt"].forEach(function(k){ var d = FD_IMG[k]; o.img[k] = d ? d.src.length + ":" + d.src.slice(-24) : null; });
        }catch(e){ o.err = String(e && e.message || e); }
        return o; };
      // which slot shows which Sheet ID (for check-fix1203e and the report)
      FX.slots = function(){
        var cs = function(sel, pseudo, prop){ var e = document.querySelector(sel); if(!e) return null; var s = getComputedStyle(e, pseudo || null); return s.getPropertyValue(prop || "background-image") || ""; };
        return { home:{ plate:!!document.getElementById("fx3eHome"), hero:cs("#u2Hero", null, "display") }, avatar:cs("#ulTop .ulAv"), gear:cs("#gearBtn"), coinPill:cs("#hCoins", null, "border-image-source"),
          play:cs("#play", null, "border-image-source"), tabs:cs("#ulTabs", null, "border-image-source"), tabOn:cs("#ulTabs .ulTab.on", null, "border-image-source"), homeIc:cs("#toHome .u2ic") };
      };
    }catch(e){ FX.err = String(e && e.message || e); }
  })();
  // ---- end main/fx1203e.js
