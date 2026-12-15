/* City Blast! Art 15/12: UX demo of the 5 competitor gaps (docs/competitor-ux-gap-1214.md). ONLY with ?uxdemo=1.
 * D-blast-NONEW: these are proposals for Khai, not features. Nothing here changes rewards, prices, levels or saves:
 * the new buttons (x2 coins, locked tabs) only show a "demo" toast. 1 win card, 2 Hard x3 badge, 3 side-icon timers,
 * 4 five-tab bar with a raised Home, 5 booster launcher skins. Art from window.__M14 (test build). */
(function(){
  if(new URLSearchParams(location.search).get("uxdemo") !== "1") return;
  var A = window.__M14 || {}, B = function(){ return window.__blast; };
  var u = function(k){ return A[k] ? 'url("' + A[k] + '")' : "none"; };
  var BEB = "'Bebas Neue',ULClean,system-ui", INK = "#3A2E54";
  var css = [
  /* 2 Hard x3 badge on PLAY and on the picker head */
  ".uxX3{position:fixed;display:flex;align-items:center;gap:2px;padding:3px 9px 3px 4px;border-radius:16px;background:linear-gradient(#FFD84A,#F2A51A);border:3px solid #FFF8E1;box-shadow:0 3px 0 #7A3B00;font:400 24px/1 " + BEB + ";color:#fff;-webkit-text-stroke:2px #7A3B00;paint-order:stroke fill;z-index:60;pointer-events:none;transform:rotate(6deg)}",
  ".uxX3 i{width:24px;height:24px;background:" + u("ic-coin") + " center/contain no-repeat}",
  /* 3 side icons: a timer / status pill under each round icon */
  "#rsmHome{gap:26px!important}#rsmHome button{position:relative;overflow:visible!important}",
  ".uxTm{position:absolute;left:50%;bottom:-20px;transform:translateX(-50%);white-space:nowrap;font:400 16px/1 " + BEB + ";color:#fff;background:#2B2140;border:2px solid #FFF8E1;border-radius:11px;padding:2px 7px;pointer-events:none;font-size:16px!important}",
  /* 4 five tabs, Home raised in the middle; locked tabs show their unlock level */
  "#ulTabs{grid-template-columns:repeat(5,1fr)!important;align-items:end}",
  "#ulTabs>#toStore{order:1}#ulTabs>#toShop{order:2}#ulTabs>#toHome{order:3}#ulTabs>.uxLk0{order:4}#ulTabs>.uxLk1{order:5}",
  "#ulTabs>button{min-width:0!important;width:auto!important}",
  "#toHome{transform:translateY(-14px) scale(1.12);z-index:2}",
  ".uxLk{position:relative;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:2px;min-height:56px;border:0;background:none;font:400 16px/1 " + BEB + ";color:#B9C2E8;filter:grayscale(1);opacity:.85}",
  ".uxLk svg{width:30px;height:30px}.uxLk small{font:400 16px/1 " + BEB + ";color:#fff;background:#56607F;border-radius:9px;padding:2px 6px}",
  /* 1 win card */
  "#uxWin{position:fixed;inset:0;z-index:9000;display:flex;align-items:center;justify-content:center;background:radial-gradient(circle at 50% 42%,rgba(255,216,74,.35),rgba(10,20,70,.92) 60%);overflow:hidden}",
  "#uxWin::before{content:'';position:absolute;left:50%;top:40%;width:170vmax;height:170vmax;margin:-85vmax 0 0 -85vmax;background:repeating-conic-gradient(rgba(255,241,184,.12) 0 9deg,transparent 9deg 22.5deg);animation:uxSpin 40s linear infinite}",
  "#uxWin .c{position:relative;width:min(345px,92vw);box-sizing:border-box;border:solid transparent;border-width:44px;border-image:" + u("panel") + " 77 fill/44px/10px stretch;padding:40px 0 4px;text-align:center;font:700 18px/1.3 Barlow,system-ui;color:" + INK + ";animation:uxIn .34s cubic-bezier(.2,.9,.3,1.2) both}",
  "#uxWin h3{position:absolute;left:50%;top:-84px;transform:translateX(-50%);width:310px;height:96px;margin:0;background:" + u("ribbon") + " center/contain no-repeat;display:flex;align-items:center;justify-content:center;padding-bottom:12px;box-sizing:border-box;font:400 36px/1 " + BEB + ";color:#fff;-webkit-text-stroke:3px #7A2E0A;paint-order:stroke fill}",
  "#uxWin .pile{display:block;width:230px;margin:0 auto -6px;filter:drop-shadow(0 6px 6px rgba(58,46,84,.3));animation:uxBob 2.4s ease-in-out infinite}",
  "#uxWin .amt{font:400 52px/1 " + BEB + ";color:#fff;-webkit-text-stroke:3px #7A3B00;paint-order:stroke fill;display:flex;align-items:center;justify-content:center;gap:6px}#uxWin .amt i{width:40px;height:40px;background:" + u("ic-coin") + " center/contain no-repeat}",
  "#uxWin .ul{margin:12px 0 4px;font:700 16px/1.2 Barlow,system-ui}#uxWin .bar{height:24px;border-radius:12px;background:linear-gradient(#26328A,#1A2466);border:3px solid #5B6FC9;padding:2px;box-sizing:border-box;margin-top:6px;position:relative}",
  "#uxWin .bar i{display:block;height:100%;border-radius:8px;background:linear-gradient(#FF9B4A,#E4571B)}#uxWin .bar b{position:absolute;inset:0;font:400 18px/18px " + BEB + ";color:#fff}",
  "#uxWin button{display:flex;align-items:center;justify-content:center;gap:8px;width:100%;min-height:64px;margin-top:12px;border:solid transparent;border-width:0 28px;background:none;font:400 30px/1 " + BEB + ";color:#fff;-webkit-text-stroke:2.5px #14460F;paint-order:stroke fill}",
  "#uxWin .go{border-image:" + u("K-BTNGREEN") + " 0 81 fill/0 28px stretch;animation:uxPulse 1.6s ease-in-out .6s infinite}",
  "#uxWin .rv{border-width:0 30px;border-image:" + u("btn-blue") + " 0 76 fill/0 30px stretch;-webkit-text-stroke-color:#12306E;font-size:26px}#uxWin .rv i{width:32px;height:32px;background:" + u("M-ADPLAY") + " center/contain no-repeat}",
  ".uxTag{position:fixed;left:50%;top:max(14px,env(safe-area-inset-top));transform:translateX(-50%);z-index:9100;font:400 16px/1 " + BEB + ";color:#fff;background:#C8400B;border-radius:10px;padding:4px 10px;pointer-events:none}",
  /* 5 booster launcher skins: round launcher plates, red count badge; BLAST takes the armed booster's colour */
  "#bottom .bst{border-radius:50%!important;background:radial-gradient(circle at 50% 35%,#7FA8FF,#2F64D6 60%,#1A3F9E)!important;border:3px solid #FFF8E1!important;box-shadow:0 5px 0 #12245E,0 0 0 3px #12245E!important}",
  "#bottom .bst .bn{background:#E0262B!important;border-color:#FFF8E1!important}",
  "#bottom .bst.uxArm{background:radial-gradient(circle at 50% 35%,#FFE27A,#F2A51A 60%,#B76A00)!important;box-shadow:0 5px 0 #7A3B00,0 0 0 3px #7A3B00,0 0 18px #FFD84A!important;transform:scale(1.08)}",
  "#blast.uxArm{filter:hue-rotate(-75deg) saturate(1.3)}",
  "@keyframes uxSpin{to{transform:rotate(360deg)}}@keyframes uxIn{0%{transform:scale(.6);opacity:0}70%{transform:scale(1.05);opacity:1}100%{transform:scale(1)}}",
  "@keyframes uxBob{0%,100%{transform:translateY(0)}50%{transform:translateY(-5px)}}@keyframes uxPulse{0%,100%{transform:scale(1)}50%{transform:scale(1.045)}}",
  "@media (prefers-reduced-motion:reduce){#uxWin::before,#uxWin .c,#uxWin .pile,#uxWin .go{animation:none!important}}"
  ].join("\n");
  var st = document.createElement("style"); st.id = "uxDemoCss"; st.textContent = css; document.head.appendChild(st);
  var tag = document.createElement("div"); tag.className = "uxTag"; tag.textContent = "UX DEMO (needs Khai)"; document.body.appendChild(tag);
  function toast(t){ var e = document.getElementById("toast"); if(e){ e.textContent = t; e.classList.add("show"); setTimeout(function(){ e.classList.remove("show"); }, 1600); } }
  var hard = function(){ var p = document.getElementById("play"); return p && /hard/.test(p.className) && !/boss/.test(p.className); };
  // badge lives on <body>, over the host's top-right corner (never inside game DOM that other scripts re-render)
  function x3(id, host){ var b = document.getElementById(id), r = host && host.checkVisibility() ? host.getBoundingClientRect() : null;
    if(!r || !r.width){ if(b) b.style.display = "none"; return; }
    if(!b){ b = document.createElement("span"); b.id = id; b.className = "uxX3"; b.innerHTML = "<i></i>\u00D73"; document.body.appendChild(b); }
    b.style.display = ""; b.style.left = (r.right - 62) + "px"; b.style.top = (r.top - 16) + "px"; }
  var LOCK = '<svg viewBox="0 0 24 24"><rect x="5" y="10" width="14" height="11" rx="3" fill="#8D96B8"/><path d="M8 10V7a4 4 0 0 1 8 0v3" fill="none" stroke="#8D96B8" stroke-width="2.6"/></svg>';
  function tabs(){ var T = document.getElementById("ulTabs"); if(!T || T.querySelector(".uxLk")) return;
    [["Team", 30], ["Events", 40]].forEach(function(t, i){ var b = document.createElement("button"); b.type = "button"; b.className = "uxLk uxLk" + i; b.innerHTML = LOCK + t[0] + "<small>LV " + t[1] + "</small>"; b.onclick = function(){ toast("Unlocks at level " + t[1] + " (demo)"); }; T.appendChild(b); }); }
  function pad(n){ return (n < 10 ? "0" : "") + n; }
  function side(){ var H = document.getElementById("rsmHome"); if(!H) return;
    var now = new Date(), mid = new Date(now); mid.setHours(24, 0, 0, 0); var s = Math.max(0, (mid - now) / 1000 | 0), tl = pad(s / 3600 | 0) + ":" + pad(s % 3600 / 60 | 0) + ":" + pad(s % 60);
    H.querySelectorAll("button").forEach(function(b){ var t = b.querySelector(".uxTm"); if(!t){ t = document.createElement("span"); t.className = "uxTm"; b.appendChild(t); }
      var tx = b.id === "rsmGift" ? tl : b.id === "rsmRally" ? ((/(\d+\/7)/.exec(b.textContent) || [0, "0/7"])[1]) : b.id === "rsmPig" ? "SAVE" : ""; if(t.textContent !== tx) t.textContent = tx; }); }
  var winShown = null;
  function win(){ var b = B(); if(!b || !b.state) return; var s = b.state(); if(!(s.result && s.result.ok)){ winShown = null; return; }
    var key = s.level + ":" + (s.gameT | 0); if(winShown) return; winShown = key;
    setTimeout(function(){ if(document.getElementById("uxWin")) return; var lv = s.level, k = (lv - 1) % 10 + 1, got = (s.result && (s.result.coins || s.result.reward)) || null;
      var o = document.createElement("div"); o.id = "uxWin";
      o.innerHTML = '<div class="c"><h3>Level ' + lv + ' cleared!</h3><img class="pile" alt="" src="' + (A["M-COINPILE"] || "") + '">' +
        '<div class="amt"><i></i>' + (got != null ? "+" + got : "") + '</div><div class="ul">Next map area<div class="bar"><i style="width:' + (k * 10) + '%"></i><b>' + k + ' / 10</b></div></div>' +
        '<button type="button" class="go">Next level</button><button type="button" class="rv"><i></i>×2 coins</button></div>';
      document.body.appendChild(o);
      o.querySelector(".go").onclick = function(){ o.remove(); };
      o.querySelector(".rv").onclick = function(){ toast("x2 coins needs Khai (demo)"); };
    }, 2000); }
  function boosters(){ var b = B(); if(!b || !b.state) return; var sel = b.state().selected, any = false;
    document.querySelectorAll("#bottom .bst").forEach(function(e){ var on = e.classList.contains("on"); e.classList.toggle("uxArm", on); any = any || on; });
    var bl = document.getElementById("blast"); if(bl) bl.classList.toggle("uxArm", any); }
  function all(){ try{ tabs(); var pk = document.getElementById("bPick"); x3("uxX3a", hard() && !(pk && pk.checkVisibility()) ? document.getElementById("play") : null);
    var bp = document.getElementById("bpLv"); x3("uxX3b", bp && /Hard/.test(bp.textContent) && !/Boss/.test(bp.textContent) ? bp : null); }catch(e){} }
  setInterval(function(){ all(); try{ side(); win(); boosters(); }catch(e){} }, 250);
  all();
})();
