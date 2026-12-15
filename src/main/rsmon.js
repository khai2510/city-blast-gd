// ---- main/rsmon.js (build step "rsmon", main/rsmon-patch.js; D-blast-RSMON, Khai 14/12/2026 "Ok triển khai hết" on
// floormen games/blast/monetization/SPEC-RS-ADOPT.md, the recommended option of RS-1..RS-8). Royal-Smash-style monetisation,
// PROTOTYPE: OFF unless ?rsmon=1. No ad SDK, no real store: rewarded uses the shop stub (?adsdev=1), real-money packs use a
// simulated store only with ?iapdev=1 (hidden otherwise, App Review 2.1 / 3.1.1). Appended last in main(): wraps the final
// showResult / startLevel / goHome / rescue / bstBuyOpen and the tap2 payout hook.
//  M1  RS-1 A  "+5 TNT" continue on the lose card: 300 coins, then 700 (max 2 per attempt), after the free rewarded rescue.
//              Leaving the card with a live Crew Rally streak asks once: "You will lose Crew Rally N/7".
//  M1b RS-2 A  two real-money packs under the continue ($2.99 Rescue Kit, $4.99 Builder Crate), replacing the single Fail Offer.
//  M2  RS-3 A  Crew Rally: 7 first-time wins in a row; chests at 3 / 5 / 7; rivals are labelled CPU crews (no fake players);
//              a loss resets it; 30 min cooldown after a fail or a finish. From save.level >= 8.
//  M3  RS-4 A  Piggy Bank: wins fill it (60 .. 1,500 coins), break it for $1.99; auto pop-up after 2 wins in a row, once a day.
//  M4  RS-7 A  Hard (purple, not Boss) pays 30 coins base (was 20). The 2+1 rhythm itself is a Level task, not code.
//  M5  (P-3)   empty booster: the "Get more" sheet adds "▶ +1 Free" (rewarded, once per booster per level).
//  M6  RS-5 A  Lives from L21: 5 hearts, -1 per lost attempt on L21+, +1 every 10 min; More Lives = ▶ +1 or refill 300 coins;
//              30 min infinite lives after a Boss win. RS-8 B: Daily Gift, pick 1 of 9 cards then all flip. No pass.
//  RS-6 A      interstitials unchanged (D-blast-SHOP rules in main/shop.js).
//  T1  D-blast-RSMON-T1 (15/12/2026, review REVIEW-ART-1215): (a) no crossed-out price / "-NN%" anywhere in the shop, bundle
//              tags are the real value (+13% / +29% / +57%, booster prices 120/100/130 coins vs 302 coins per $) or none;
//              (b) lose card: "+5 TNT" from L5, the 2 real-money packs from L10 and only on Hard/Boss or from the 2nd loss of
//              the level; (c) Piggy never auto-opens in the first session or before L5, and at most 1 auto pop-up per return
//              to Home (intro / new-booster card > No Ads > Piggy).
// Test hook: window.__blast.rsmon.
try{ (function(){
if(QS.get("rsmon") === "0" || (QS.get("rsmon") !== "1" && !(window.CB_MON && window.CB_MON.rsmon))) return;   // web: ?rsmon=1; native app: monetization.json "rsmon"
var SH = window.__blast.shop; if(!SH) return;
var H = document.documentElement; H.classList.add("rsm");
var LOG = []; function lg(s){ LOG.push(s); if(LOG.length > 120) LOG.shift(); }
function fmt(n){ return String(Math.max(0, n|0)).replace(/\B(?=(\d{3})+(?!\d))/g, ","); }
function today(){ var d = new Date(); return d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate(); }
var NOW = function(){ return Date.now(); };
var MIN = 60000;

// ---- save.rsm (the base loader drops unknown fields: read it back, as main/shop.js does for save.shop)
// kept under its own key too: steps that run before this one (main/shop.js) write the save without it
var RKEY = SAVE_KEY + ".rsm";
(function(){ var s = null; try{ s = JSON.parse(localStorage.getItem(RKEY) || "null"); }catch(e){} if(!s){ try{ var a = JSON.parse(localStorage.getItem(SAVE_KEY) || "null"); s = a && a.rsm; }catch(e){} }
  if(s && typeof s === "object") save.rsm = s; })();
var ws0 = writeSave; writeSave = function(){ var r = ws0.apply(this, arguments); try{ if(save.rsm) localStorage.setItem(RKEY, JSON.stringify(save.rsm)); }catch(e){} return r; };
function R(){ var o = save.rsm; if(!o || typeof o !== "object") o = save.rsm = {};
  if(typeof o.lives !== "number") o.lives = 5; if(!o.lt) o.lt = NOW();
  if(!o.st || typeof o.st !== "object") o.st = { n:0, cool:0, ch:{} };
  if(!o.pg || typeof o.pg !== "object") o.pg = { w:0, row:0, auto:"" };
  if(!o.dg || typeof o.dg !== "object") o.dg = {};
  return o; }
R(); writeSave();
var clr0 = clearSave; clearSave = function(){ var r = clr0.apply(this, arguments); try{ localStorage.removeItem(RKEY); }catch(e){} save.rsm = {}; R(); writeSave(); return r; };

// ---- ads / store bridges (shop stub only)
// ads and purchases go through main/shop.js: its stub (?adsdev / ?iapdev) on the web, AdMob + RevenueCat in the native app
function adsOk(){ return SH.ads.ready ? SH.ads.ready() : SH.ads.provider() !== "none"; }
function playRv(pl){ lg("rv:" + pl); var p = SH.ads.show ? SH.ads.show(pl) : Promise.resolve(false); return Promise.resolve(p).then(function(ok){ SH.ads.setRv(true); return !!ok; }); }
function storeOn(){ return !!SH.flags().shopOn; }
var SKU = {
  "cb.rescuekit":   { usd:2.99, name:"Rescue Kit",    tnt:5, coins:500, b:{ wreck:1 } },
  "cb.buildercrate":{ usd:4.99, name:"Builder Crate", tnt:5, coins:0,   b:{ wreck:2, net:2 } },
  "cb.piggy":       { usd:1.99, name:"Piggy Bank" }
};
var BUSY = null, NEXT = null;
function buy(id){ if(!storeOn() || BUSY) return Promise.resolve(false); BUSY = id; lg("iap_start:" + id);
  if(NEXT){ SH.iap.next(NEXT); NEXT = null; }
  return SH.iap.buy(id).then(function(ok){ BUSY = null; lg((ok ? "iap_success:" : "iap_fail:") + id); return !!ok; }); }
function price(id){ var q = SH.iap.prices()[id]; return q && q.price ? q.price : "$" + SKU[id].usd.toFixed(2); }
function syncCoins(){ ["hCoinTxt", "coinTxt", "cmCoinTxt", "sh2CoinTxt", "shopCoinTxt"].forEach(function(id){ var e = $(id); if(e) e.textContent = id === "sh2CoinTxt" || id === "shopCoinTxt" ? fmt(save.coins) : save.coins; }); hudCoins = save.coins; }
function giveB(b){ var s = bstSave(); Object.keys(b || {}).forEach(function(k){ if(BOOST[k]) s[k] = (s[k] || 0) + b[k]; }); }
function bName(k){ return BOOST[k] ? BOOST[k].name : k; }

// ---- M6 lives (L21+)
var LIFE_MS = 10*MIN, LIFE_MAX = 5, LIFE_FROM = 20, REFILL = 300;
function regen(){ var o = R(), t = NOW(); if(o.lives >= LIFE_MAX){ o.lt = t; return; }
  var k = Math.floor((t - o.lt)/LIFE_MS); if(k > 0){ o.lives = Math.min(LIFE_MAX, o.lives + k); o.lt = o.lives >= LIFE_MAX ? t : o.lt + k*LIFE_MS; } }
function infOn(){ return (R().inf || 0) > NOW(); }
function livesOn(i){ return (i == null ? save.level : i) >= LIFE_FROM; }
function lifeLeftMs(){ var o = R(); return o.lives >= LIFE_MAX ? 0 : Math.max(0, o.lt + LIFE_MS - NOW()); }
function mmss(ms){ var s = Math.ceil(ms/1000); return Math.floor(s/60) + ":" + String(s%60).padStart(2, "0"); }
function giveInf(min){ var o = R(); o.inf = Math.max(NOW(), o.inf || 0) + min*MIN; writeSave(); lg("inf:" + min); }

// ---- per-attempt state
var A = { front:false, cont:0, pend:false, warned:false, rvB:{} };
var CONT = [300, 700];
var TNT_FROM = 4, PACK_FROM = 9, PIG_FROM = 4;   // T1: levelIdx 4 = L5, 9 = L10
function hardOrBoss(i){ var Lv = LEVELS[i == null ? levelIdx : i]; return !!Lv && (!!Lv.boss || isHard(Lv)); }
function losses(i){ var f = R().fl; return f && f.i === i ? f.n | 0 : 0; }
function packsOk(){ return storeOn() && levelIdx >= PACK_FROM && (hardOrBoss() || losses(levelIdx) >= 2); }
function contOk(r){ return !!r && !r.ok && !manual && phase === "done" && screen === "result" && levelIdx >= TNT_FROM && (r.code === "pct" || r.code === "core" || r.code === "height") && A.cont < CONT.length; }
function rvShown(){ var b = $("sh2Rv"); return !!b && !b.classList.contains("hidden"); }
function doContinue(paid){
  var r = lastResult; if(!r || r.ok || phase !== "done") return false;
  var g = RESCUE_GAP; RESCUE_GAP = 1e9; rescueUsed = false; save.coins += RESCUE_COST;
  try{ rescue(); }finally{ RESCUE_GAP = g; }
  if(phase !== "plan"){ save.coins -= RESCUE_COST; writeSave(); syncCoins(); return false; }
  var k = rescueKind(); stock[k] = (stock[k] || 0) + 4; totalCharges += 4;
  try{ buildChips(); syncTop(); syncHUD(); updateLiveHUD(); }catch(e){}
  A.cont++; A.pend = false; writeSave(); syncCoins(); toast("+5 TNT! Keep going"); lg("cont:" + A.cont + ":" + paid);
  return true;
}

// ---- M2 Crew Rally (7 first-time wins in a row)
var ST_FROM = 7, ST_N = 7, ST_COOL = 30*MIN, CPU = [100, 87, 58, 50, 43, 32, 18, 9];
var CHEST = { 3:{ coins:100 }, 5:{ coins:150, each:1 }, 7:{ coins:500, inf:30 } };
function stOn(){ return save.level >= ST_FROM; }
function stLive(){ var s = R().st; return stOn() && NOW() >= (s.cool || 0); }
function stWin(){ var s = R().st; if(!stLive()) return null; s.n++; lg("st_win:" + s.n);
  var c = CHEST[s.n], got = null;
  if(c){ got = []; if(c.coins){ save.coins += c.coins; got.push("+" + c.coins + " coins"); }
    if(c.each){ BOOST_ORDER.forEach(function(k){ if(BOOST[k] && !BOOST[k].hidden && bstUnlocked(k)){ bstSave()[k] = (bstSave()[k] || 0) + c.each; got.push("+" + c.each + " " + bName(k)); } }); }
    if(c.inf){ giveInf(c.inf); got.push(c.inf + " min infinite lives"); } }
  if(s.n >= ST_N){ s.n = 0; s.cool = NOW() + ST_COOL; s.done = (s.done | 0) + 1; lg("st_done"); }
  writeSave(); return got; }
function stLose(){ var s = R().st; if(!stOn() || !s.n) return; lg("st_lose:" + s.n); s.n = 0; s.cool = NOW() + ST_COOL; writeSave(); }

// ---- M3 Piggy Bank
var PIG = [[0, 0], [1, 60], [2, 80], [3, 100], [5, 200], [10, 400], [15, 600], [30, 1000], [50, 1500]], PIG_MAX = 1500;
function pigVal(w){ for(var i=1;i<PIG.length;i++){ if(w <= PIG[i][0]){ var a = PIG[i-1], b = PIG[i]; return Math.round(a[1] + (b[1] - a[1])*(w - a[0])/(b[0] - a[0])); } } return PIG_MAX; }
function pig(){ return pigVal(R().pg.w); }

// ---- M4 Hard pays 30 base (tap2 payout hook, Coin Bonus from main/shop.js still applies on top)
var T2 = window.__blast.tap2;
if(T2 && T2.payout){ var po0 = T2.payout; T2.payout = function(base, Lv){ Lv = Lv || LEVELS[levelIdx]; if(Lv && !Lv.boss && isHard(Lv) && base > 0 && base < 30){ lg("hard30"); base = 30; } return po0.call(this, base, Lv); }; }

// ---- style (placeholder kit; Art restyles in ART-TOY, SYNC.md §A)
var css = document.createElement("style"); css.id = "rsmCss"; css.textContent = [
".rsm #ulDaily{display:none!important}",
"#rsmHome{position:absolute;left:12px;top:calc(env(safe-area-inset-top,0px) + 150px);display:flex;flex-direction:column;gap:10px;z-index:6}",
"#rsmHome button{width:64px;min-height:64px;border-radius:18px;border:3px solid #1E3A12;background:#FFF8E1;font:800 13px/1.1 Barlow,Nunito,system-ui;color:#1E3A12;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:2px;box-shadow:0 4px 0 #1E3A12;position:relative}",
"#rsmHome button i{font-style:normal;font-size:24px;line-height:1}",
"#rsmHome button .dot{position:absolute;top:-6px;right:-6px;min-width:22px;height:22px;border-radius:11px;background:#E8531E;color:#fff;font:800 13px/22px Barlow,system-ui;padding:0 5px}",
"#rsmLives{display:flex;flex-direction:column;align-items:center;justify-content:center;width:64px;min-height:52px;padding:4px 2px;border-radius:999px;background:#FFF8E1;border:3px solid #1E3A12;font:800 16px/1 Barlow,Nunito,system-ui;color:#1E3A12}",
"#rsmLives small{font-size:13px;opacity:.8}","#rsmLives.hidden,#rsmHome button.hidden,#rsmHome .dot.hidden{display:none}",
"#rsmCont{margin-top:8px}",
"#rsmCont .rsmGo{width:100%;min-height:56px;border-radius:16px;border:3px solid #1E3A12;background:#5BC236;color:#fff;font:800 20px/1 Barlow,Nunito,system-ui;box-shadow:0 4px 0 #1E3A12}",
"#rsmCont .rsmGo[disabled]{background:#B9C2B0;color:#4A5244}","#rsmCont .rsmGo.rsmLow{margin-top:10px;min-height:48px;font-size:17px;box-shadow:none}",
"#rsmCont .need{font:700 16px/1.3 Barlow,Nunito,system-ui;color:#4A5244;margin:6px 0 0}",
"#rsmCar{display:flex;gap:8px;overflow-x:auto;scroll-snap-type:x mandatory;margin-top:10px;padding-bottom:4px}",
"#rsmCar .pk{flex:0 0 86%;scroll-snap-align:center;border-radius:14px;border:3px solid #1E3A12;background:#FFF1C9;padding:10px;display:flex;align-items:center;gap:10px;text-align:left}",
"#rsmCar .pk div{flex:1;font:700 16px/1.25 Barlow,Nunito,system-ui;color:#1E3A12}#rsmCar .pk b{display:block;font-size:18px}",
"#rsmCar .pk button{min-width:96px;min-height:48px;border-radius:24px;border:3px solid #1E3A12;background:#5BC236;color:#fff;font:800 18px/1 Barlow,system-ui}",
".rsm #sh2Fo{display:none!important}",
"#rsmPop{position:fixed;inset:0;z-index:9000;background:rgba(20,24,40,.62);display:flex;align-items:center;justify-content:center;padding:16px}",
"#rsmPop.hidden{display:none}",
"#rsmPop .card{width:min(360px,100%);border-radius:22px;border:4px solid #1E3A12;background:#FFF8E1;padding:20px 16px 16px;text-align:center;color:#1E3A12;font:700 16px/1.35 Barlow,Nunito,system-ui;position:relative}",
"#rsmPop h3{font:400 30px/1 'Bebas Neue',ULClean,system-ui;margin:0 0 8px;letter-spacing:.5px}",
"#rsmPop .big2{width:100%;min-height:56px;border-radius:16px;border:3px solid #1E3A12;background:#5BC236;color:#fff;font:800 20px/1 Barlow,system-ui;margin-top:12px;box-shadow:0 4px 0 #1E3A12}",
"#rsmPop .big2[disabled]{background:#B9C2B0;color:#4A5244}",
"#rsmPop .lnk{background:none;border:0;min-height:48px;font:800 17px/1 Barlow,system-ui;color:#3A4A8C;margin-top:6px;width:100%}",
"#rsmPop .x{position:absolute;top:8px;right:8px;width:48px;height:48px;border:0;background:none;font:800 26px/1 system-ui;color:#1E3A12}",
"#rsmPop .bar{height:18px;border-radius:9px;background:#E3DCC6;border:2px solid #1E3A12;overflow:hidden;margin:10px 0 4px}#rsmPop .bar i{display:block;height:100%;background:#F2B522}",
"#rsmPop .steps{display:flex;justify-content:space-between;font-size:15px}#rsmPop .steps span.on{color:#2E8A12}",
"#rsmPop .grid{display:grid;grid-template-columns:repeat(3,1fr);gap:8px;margin-top:10px}",
"#rsmPop .grid button{min-height:84px;border-radius:14px;border:3px solid #1E3A12;background:#3A4A8C;color:#fff;font:800 16px/1.2 Barlow,system-ui;padding:4px}",
"#rsmPop .grid button.open{background:#FFF1C9;color:#1E3A12}#rsmPop .grid button.mine{background:#F2B522;color:#1E3A12;outline:3px solid #2E8A12}",
"#rsmPop .pigAmt{font:400 44px/1 'Bebas Neue',ULClean,system-ui;margin:6px 0}"
].join("\n"); document.head.appendChild(css);

// ---- pop-up (one at a time)
var pop = document.createElement("div"); pop.id = "rsmPop"; pop.className = "hidden"; pop.setAttribute("role", "dialog"); pop.setAttribute("aria-modal", "true"); document.body.appendChild(pop);
var POP = { kind:null, on:null };
function popShow(kind, html, on){ POP.kind = kind; POP.on = on || null; pop.innerHTML = '<div class="card">' + html + '</div>'; pop.setAttribute("aria-label", kind); pop.classList.remove("hidden"); lg("pop:" + kind); }
function popClose(){ pop.classList.add("hidden"); POP.kind = null; POP.on = null; }
pop.addEventListener("click", function(e){ var b = e.target.closest && e.target.closest("button"); if(!b || b.disabled) return; try{ audioInit(); snd("ui_tap"); }catch(x){}
  if(b.dataset.a === "x"){ popClose(); return; } if(POP.on) POP.on(b.dataset.a, b); });
var X = '<button type="button" class="x" data-a="x" aria-label="Close">×</button>';

// ---- M1 / M1b on the lose card
var card = $("result") && $("result").querySelector(".card");
var cont = document.createElement("div"); cont.id = "rsmCont"; cont.className = "hidden";
if(card && $("rNext")) card.insertBefore(cont, $("rNext"));
function syncCont(){
  var r = lastResult, on = contOk(r) && !rvShown();
  cont.classList.toggle("hidden", !on); if(!on) return;
  var c = CONT[A.cont], can = save.coins >= c, resc = $("rRescue"); if(resc) resc.classList.add("hidden");
  var go = '<button type="button" class="rsmGo' + (can ? "" : " rsmLow") + '" data-a="cont"' + (can ? "" : " disabled") + ' aria-label="Five more TNT for ' + c + ' coins">+5 TNT · ' + fmt(c) + ' coins</button>' +
    (can ? "" : '<p class="need">You have ' + fmt(save.coins) + ' coins</p>'), h = "", pk = packsOk();
  // short of coins with packs on offer: the packs lead, the grey "+5 TNT" drops under them (Lead 15/12, REVIEW-ART-1215b P1-4)
  if(can || !pk) h = go;
  if(pk) h += '<div id="rsmCar" aria-label="Offers">' + ["cb.rescuekit", "cb.buildercrate"].map(function(id){ var p = SKU[id], bits = ["+5 TNT"];
      if(p.coins) bits.push("+" + fmt(p.coins) + " coins"); Object.keys(p.b).forEach(function(k){ bits.push("+" + p.b[k] + " " + bName(k)); });
      return '<div class="pk"><div><b>' + p.name + '</b>' + bits.join(" · ") + '</div><button type="button" data-a="buy" data-id="' + id + '"' + (BUSY ? " disabled" : "") + ' aria-label="Buy ' + p.name + ' for ' + price(id) + '">' + (BUSY === id ? "···" : price(id)) + '</button></div>'; }).join("") + '</div>';
  if(!can && pk) h += go;
  cont.innerHTML = h; $("rNext").classList.add("sh2Sec2"); lg("cont_offer:" + (A.cont + 1));
}
cont.addEventListener("click", function(e){ var b = e.target.closest && e.target.closest("button"); if(!b || b.disabled) return; try{ audioInit(); snd("ui_tap"); }catch(x){}
  if(b.dataset.a === "cont"){ var c = CONT[A.cont]; if(save.coins < c) return; save.coins -= c; if(!doContinue("coins:" + c)){ save.coins += c; writeSave(); syncCoins(); } cont.classList.add("hidden"); return; }
  if(b.dataset.a === "buy"){ var id = b.dataset.id; b.textContent = "···"; b.disabled = true;
    buy(id).then(function(ok){ if(!ok){ syncCont(); return; } var p = SKU[id]; save.coins += p.coins || 0; giveB(p.b); writeSave(); try{ bstSync(); }catch(x){}
      doContinue("iap:" + id); cont.classList.add("hidden"); }); }
});
// leaving the lose card with a live streak: warn once ("You will lose Crew Rally N/7")
function warnNeeded(){ var r = lastResult; return !!r && !r.ok && !manual && screen === "result" && A.front && stLive() && R().st.n > 0 && !A.warned; }
function warn(go){ A.warned = true; var s = R().st;
  popShow("warn", X + '<h3>Give up?</h3><p>You will lose Crew Rally <b>' + s.n + '/' + ST_N + '</b>.</p>' +
    (contOk(lastResult) ? '<button type="button" class="big2" data-a="keep">Keep going</button>' : '') + '<button type="button" class="lnk" data-a="quit">Give up</button>',
    function(a){ popClose(); if(a === "quit") go(); }); }
["rNext", "rAgain", "rHome"].forEach(function(id){ var b = $(id); if(!b) return;
  b.addEventListener("click", function(e){ if(!warnNeeded()) return; e.stopImmediatePropagation(); e.preventDefault(); warn(function(){ b.click(); }); }, true); });

// ---- results: win / loss bookkeeping
var sr0 = showResult;
showResult = function(){
  var r = lastResult, res = sr0.apply(this, arguments);
  try{
    if(r && !manual){
      if(r.ok){ A.pend = false; if(R().fl && R().fl.i === levelIdx) delete R().fl;
        if(A.front){ var o = R(); o.pg.w++; o.pg.row = (o.pg.row | 0) + 1; var got = stWin(); writeSave();
          if(got && got.length) setTimeout(function(){ toast("Crew Rally chest: " + got.join(", ")); }, 900); }
        var Lv = LEVELS[levelIdx]; if(Lv && Lv.boss && livesOn(levelIdx)) giveInf(30);
        cont.classList.add("hidden");
      } else { A.pend = true; var o2 = R(); if(!o2.fl || o2.fl.i !== levelIdx) o2.fl = { i:levelIdx, n:0 }; o2.fl.n++; writeSave(); syncCont(); }
    }
  }catch(e){ console.error("rsmon result", e); }
  return res;
};
var rs0 = rescue; rescue = function(){ var x = rs0.apply(this, arguments); if(phase === "plan"){ A.pend = false; cont.classList.add("hidden"); } return x; };
// a lost attempt counts once the player leaves it (Try Again / Replay / Home), never while a continue is still possible
function commitLoss(){ if(!A.pend) return; A.pend = false; var o = R(); o.pg.row = 0;
  if(A.front) stLose();
  if(livesOn(levelIdx) && !infOn()){ regen(); if(o.lives >= LIFE_MAX) o.lt = NOW(); o.lives = Math.max(0, o.lives - 1); lg("life:-1:" + o.lives); }
  writeSave(); syncHome(); }

// ---- start gate (lives) + per-attempt reset
var sl0 = startLevel;
startLevel = function(i){
  try{ commitLoss(); }catch(e){}
  var tgt = typeof i === "number" ? i : levelIdx;
  if(!livesGate(tgt)) return;
  var res = sl0.apply(this, arguments);
  A.front = levelIdx >= save.level; A.cont = 0; A.warned = false; A.rvB = {}; A.pend = false;
  return res;
};
// the Play paths (Home PLAY, Try Again, Next) open the pre-level card through bstPlay: check hearts there first
function livesGate(i){ if(manual || !livesOn(i) || infOn()) return true; regen(); if(R().lives > 0) return true; lg("blocked:lives"); moreLives(); return false; }
var bp0 = bstPlay;
bstPlay = function(i){ try{ commitLoss(); }catch(e){} if(!livesGate(typeof i === "number" ? i : save.level)) return; return bp0.apply(this, arguments); };
var gh0 = goHome;
goHome = function(){ try{ commitLoss(); }catch(e){} var r = gh0.apply(this, arguments);
  try{ syncHome(); var o = R(); if(pigAutoOk()){ setTimeout(function(){ if(pigAutoOk() && !otherPop()){ o.pg.auto = today(); writeSave(); piggy("auto"); } else lg("piggy_auto_skip"); }, 700); } }catch(e){}
  return r; };

// T1 (c): Piggy auto pop-up never in the first session, never before L5, and never on top of another pop-up of this Home return
function pigAutoOk(){ var o = R(); return storeOn() && !SH.flags().firstSession && save.level >= PIG_FROM && o.pg.row >= 2 && o.pg.row % 2 === 0 && o.pg.auto !== today() && pig() > 0 && screen === "title" && !POP.kind; }
function vis(id){ var e = $(id); return !!e && !e.classList.contains("hidden") && e.getBoundingClientRect().width > 0; }
function otherPop(){ return !!document.getElementById("inCard") || vis("bNew") || vis("sh2Pop") || vis("sh2Win"); }

// ---- M6 More Lives
function moreLives(){ regen(); var o = R();
  popShow("lives", X + '<h3>More Lives</h3><p>' + (o.lives > 0 ? o.lives + ' of 5 hearts' : 'Out of hearts') + (o.lives < LIFE_MAX ? ' · next in ' + mmss(lifeLeftMs()) : '') + '</p>' +
    (adsOk() ? '<button type="button" class="big2" data-a="rv">▶ +1 heart</button>' : '') +
    '<button type="button" class="big2" data-a="refill"' + (save.coins >= REFILL && o.lives < LIFE_MAX ? '' : ' disabled') + '>Refill · ' + REFILL + ' coins</button>',
    function(a){ var o = R();
      if(a === "rv") playRv("life").then(function(ok){ if(ok){ regen(); o.lives = Math.min(LIFE_MAX, o.lives + 1); writeSave(); syncHome(); toast("+1 heart"); } popClose(); });
      if(a === "refill" && save.coins >= REFILL){ save.coins -= REFILL; o.lives = LIFE_MAX; o.lt = NOW(); writeSave(); syncCoins(); syncHome(); popClose(); toast("Hearts full"); } }); }

// ---- M3 Piggy pop-up
function piggy(from){ var v = pig(), o = R();
  popShow("piggy", X + '<h3>Piggy Bank</h3><p>Every new level you clear drops coins in.</p><div class="pigAmt">' + fmt(v) + '</div><div class="bar"><i style="width:' + Math.round(v/PIG_MAX*100) + '%"></i></div><p>' + fmt(v) + ' / ' + fmt(PIG_MAX) + ' coins</p>' +
    '<button type="button" class="big2" data-a="buy"' + (v > 0 && storeOn() && !BUSY ? '' : ' disabled') + ' aria-label="Break the piggy bank for ' + price("cb.piggy") + '">Break it · ' + price("cb.piggy") + '</button>',
    function(a, b){ if(a !== "buy") return; b.disabled = true; b.textContent = "···";
      buy("cb.piggy").then(function(ok){ if(!ok){ piggy("retry"); return; } var got = pig(); save.coins += got; o.pg.w = 0; writeSave(); syncCoins(); syncHome(); popClose(); toast("+" + fmt(got) + " coins"); try{ snd("upgrade"); }catch(x){} }); });
  lg("piggy:" + from); }

// ---- M2 Crew Rally pop-up
function rally(){ var s = R().st, live = stLive(), n = s.n;
  var steps = []; for(var k=1;k<=ST_N;k++) steps.push('<span class="' + (k <= n ? "on" : "") + '">' + (CHEST[k] ? "▣" : "•") + '</span>');
  popShow("rally", X + '<h3>Crew Rally</h3><p>Clear ' + ST_N + ' new levels in a row. Chests at 3, 5 and 7.</p>' +
    (live ? '<div class="bar"><i style="width:' + Math.round(n/ST_N*100) + '%"></i></div><div class="steps">' + steps.join("") + '</div><p>' + n + '/' + ST_N + ' · CPU crews still in: <b>' + CPU[n] + '</b></p>'
          : stOn() ? '<p>Next rally in ' + mmss(Math.max(0, s.cool - NOW())) + '</p>' : '<p>Unlocks at level ' + (ST_FROM + 1) + '</p>') +
    '<p style="font-size:16px;opacity:.8">Rivals are computer crews, not real players.</p><button type="button" class="big2" data-a="x">OK</button>'); }

// ---- RS-8 B Daily Gift: pick 1 of 9, then all flip
function giftSet(day){ var base = [{ c:50 }, { c:100 }, { c:200 }, { b:"wreck" }, { b:"net" }, { b:"sky" }, { inf:15 }, { inf:30 }, { c:150 }], h = 0;
  for(var i=0;i<day.length;i++) h = (h*31 + day.charCodeAt(i)) >>> 0;
  for(var j=base.length-1;j>0;j--){ h = (h*1103515245 + 12345) >>> 0; var k = h % (j + 1), t = base[j]; base[j] = base[k]; base[k] = t; }
  return base.map(function(g){ if(g.b && !(BOOST[g.b] && bstUnlocked(g.b))) return { c:80 }; if(g.inf && !livesOn()) return { c:g.inf*4 }; return g; }); }
function giftTxt(g){ return g.c ? "+" + g.c + " coins" : g.b ? "+1 " + bName(g.b) : g.inf + " min ∞ hearts"; }
function giftReady(){ return R().dg.day !== today(); }
function gift(){ var d = today(), o = R(), set = giftSet(d), picked = o.dg.day === d ? o.dg.pick : -1;
  function cells(){ return set.map(function(g, i){ return '<button type="button" data-a="pick" data-i="' + i + '" class="' + (picked < 0 ? "" : i === picked ? "open mine" : "open") + '"' + (picked < 0 ? "" : " disabled") + '>' + (picked < 0 ? "?" : giftTxt(g)) + '</button>'; }).join(""); }
  popShow("gift", X + '<h3>Daily Gift</h3><p>' + (picked < 0 ? "Pick one card." : "See you tomorrow!") + '</p><div class="grid">' + cells() + '</div>',
    function(a, b){ if(a !== "pick" || picked >= 0) return; picked = +b.dataset.i; var g = set[picked];
      if(g.c) save.coins += g.c; if(g.b) giveB((function(){ var x = {}; x[g.b] = 1; return x; })()); if(g.inf) giveInf(g.inf);
      o.dg = { day:d, pick:picked }; writeSave(); syncCoins(); syncHome(); lg("gift:" + picked + ":" + giftTxt(g)); gift(); toast(giftTxt(g)); }); }

// ---- Home: Rally / Piggy / Gift column + hearts pill
var home = document.createElement("div"); home.id = "rsmHome";
home.innerHTML = '<button type="button" id="rsmRally" aria-label="Crew Rally"><i>🏁</i>Rally<span class="dot hidden"></span></button>' +
  '<button type="button" id="rsmPig" aria-label="Piggy Bank"><i>🐷</i>Piggy<span class="dot hidden"></span></button>' +
  '<button type="button" id="rsmGift" aria-label="Daily Gift"><i>🎁</i>Gift<span class="dot hidden">1</span></button>';
var plate = $("ulHome") || $("title"); if(plate) plate.appendChild(home);
var lives = document.createElement("div"); lives.id = "rsmLives"; lives.setAttribute("role", "button"); lives.setAttribute("tabindex", "0");
home.insertBefore(lives, home.firstChild);
home.addEventListener("click", function(e){ var b = e.target.closest && e.target.closest("button"); if(!b) return; try{ audioInit(); snd("ui_tap"); }catch(x){}
  if(b.id === "rsmRally") rally(); if(b.id === "rsmPig") piggy("home"); if(b.id === "rsmGift") gift(); });
lives.addEventListener("click", function(){ try{ audioInit(); snd("ui_tap"); }catch(x){} moreLives(); });
function syncHome(){ regen(); var o = R(), s = o.st;
  var lOn = livesOn(); lives.classList.toggle("hidden", !lOn);
  if(lOn) lives.innerHTML = '♥ ' + (infOn() ? "∞" : o.lives) + (infOn() ? ' <small>' + mmss(o.inf - NOW()) + '</small>' : o.lives < LIFE_MAX ? ' <small>' + mmss(lifeLeftMs()) + '</small>' : '');
  var rb = $("rsmRally"); if(rb){ rb.classList.toggle("hidden", !stOn()); var d = rb.querySelector(".dot"); d.textContent = s.n + "/" + ST_N; d.classList.toggle("hidden", !stLive() || !s.n); }
  var pb = $("rsmPig"); if(pb){ pb.classList.toggle("hidden", !storeOn() || pig() <= 0); pb.querySelector(".dot").textContent = fmt(pig()); pb.querySelector(".dot").classList.toggle("hidden", pig() <= 0); }
  var gb = $("rsmGift"); if(gb) gb.querySelector(".dot").classList.toggle("hidden", !giftReady());
}
var hl0 = homeLabels; homeLabels = function(){ var r = hl0.apply(this, arguments); try{ syncHome(); }catch(e){} return r; };
setInterval(function(){ if(screen === "title") syncHome(); }, 1000);
syncHome();

// ---- T1 (a) honest shop tags: no crossed-out "was" price or "-NN%" (never sold at that price); bundle tag = real value or none
var TAG = { "cb.bundle.small":"+13%", "cb.bundle.builder":"+29%", "cb.bundle.mega":"+57%" };
function truth(){ var L = $("sh2List"); if(!L) return 0; var n = 0;
  [].forEach.call(L.querySelectorAll("*"), function(e){ var t = (e.childElementCount ? "" : e.textContent || "").trim(), cs = getComputedStyle(e);
    if(/^-\s*\d+\s*%$/.test(t) || (cs.textDecorationLine || cs.textDecoration || "").indexOf("line-through") >= 0 && /\$|\d/.test(t)){ e.remove(); n++; return; }
    if(/^x\s*[\d.]+\s*VALUE$/i.test(t)){ var c = e.closest("[data-card]"), g = c && TAG[c.dataset.card]; if(g){ e.textContent = g + " VALUE"; } else e.remove(); n++; } });
  if(n) lg("truth:" + n); return n; }
var shopL = $("sh2List"); if(shopL && window.MutationObserver){ var tq = 0; new MutationObserver(function(){ if(tq) return; tq = 1; Promise.resolve().then(function(){ tq = 0; truth(); }); }).observe(shopL, { childList:true, subtree:true }); }

// ---- M5 empty booster: "▶ +1 Free" on the Get more sheet (once per booster per level)
var bbRv = document.createElement("button"); bbRv.type = "button"; bbRv.id = "rsmBbRv"; bbRv.className = "big mint hidden"; bbRv.style.marginTop = "8px";
var bb = $("bbBuy"); if(bb && bb.parentNode) bb.parentNode.insertBefore(bbRv, bb.nextSibling);
var bo0 = bstBuyOpen;
bstBuyOpen = function(k){ var r = bo0.apply(this, arguments);
  try{ var on = adsOk() && !A.rvB[k]; bbRv.classList.toggle("hidden", !on); if(on){ bbRv.textContent = "▶ +1 " + bName(k) + " Free"; bbRv.dataset.k = k; lg("rv_offer:booster:" + k); } }catch(e){}
  return r; };
bbRv.addEventListener("click", function(){ var k = bbRv.dataset.k; if(!k || A.rvB[k]) return; bbRv.disabled = true; try{ audioInit(); snd("ui_tap"); }catch(x){}
  playRv("booster_" + k).then(function(ok){ bbRv.disabled = false; if(ok){ A.rvB[k] = 1; var x = {}; x[k] = 1; giveB(x); writeSave(); $("bBuy").classList.add("hidden");
    if(bstBuyFromPick){ bstPick[k] = true; bstPickRender(); } else bstSync(); toast("+1 " + bName(k)); } }); });

window.__blast.rsmon = {
  on:true, log:function(){ return LOG.slice(); }, state:function(){ regen(); var o = R(); return { lives:o.lives, inf:infOn(), streak:o.st.n, cool:o.st.cool, piggy:pig(), pigW:o.pg.w, row:o.pg.row, gift:o.dg, cont:A.cont, front:A.front, pend:A.pend }; },
  cont:function(){ var g = cont.querySelector(".rsmGo"), k = $("rsmCar"); return { shown:!cont.classList.contains("hidden"), price:CONT[A.cont] || null, car:!!k, goFirst:!!g && (!k || !!(g.compareDocumentPosition(k) & 4)) }; },
  contOk:function(r){ return contOk(r || lastResult); }, doContinue:doContinue, syncCont:syncCont,
  pop:function(){ return { open:!pop.classList.contains("hidden"), kind:POP.kind }; }, popClose:popClose, piggy:piggy, rally:rally, gift:gift, moreLives:moreLives,
  pigVal:pigVal, giftSet:giftSet, set:function(k, v){ var o = R(); if(k === "lives") o.lives = v; if(k === "streak") o.st.n = v; if(k === "cool") o.st.cool = v; if(k === "pigW") o.pg.w = v; if(k === "row") o.pg.row = v; if(k === "inf") o.inf = v; writeSave(); syncHome(); },
  iap:{ next:function(m){ NEXT = m; }, buy:buy }, truth:truth, tags:TAG, packsOk:packsOk, hardOrBoss:hardOrBoss, losses:losses, pigAutoOk:pigAutoOk, otherPop:otherPop, stWin:stWin, stLose:stLose, commitLoss:commitLoss,
  _finish:function(){ finish(); return lastResult; }   // test only: end the attempt now (an untouched level = a 0 % loss)
};
lg("rsmon on");
})(); }catch(e){ console.error("main/rsmon.js", e); }
// ---- end main/rsmon.js
