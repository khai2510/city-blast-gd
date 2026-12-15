/* ux1208: UX/UI upgrades adopted from the 08/12 competitor scan (private research notes, LEARNING
 * rows 09, 12, 21-24). UI only, no game logic: nothing here changes a result, a reward, a level or a screen flow. ?ux1208=0 = off.
 *   1. Win stamp: the moment a level is cleared (result ok), the screen dims and a "CLEARED!" stamp squashes in with confetti and the
 *      coins earned, for 1.8 s, over the game's own win flow (which goes on underneath: pointer-events none, nothing waits for it).
  *   1b. the coins on the stamp count up from 0 (0.7 s, ease-out)
 *   2. Lose card "hold to see": a pill under the card; while it is held the card and its dim fade out so the player can look at what is
 *      still standing (how close it was), let go and the card comes back. Mouse, touch and keyboard (Space / Enter held).
 *   3. NEW / unlock cards: a confetti burst from behind the card when it opens.
 * Respects Reduce motion (html.rm or prefers-reduced-motion): no squash / confetti, a plain fade. */
(function () {
  try {
    if (new URLSearchParams(location.search).get('ux1208') === '0') return;
    var B = function () { return window.__blast; };
    var rm = function () { return document.documentElement.classList.contains('rm') || (window.matchMedia && matchMedia('(prefers-reduced-motion: reduce)').matches); };
    // the game's own result flight (flyBonus) restarts the pill from the old bank when its coins leave the card: once the stamp has
    // counted the pill to the bank, lower writes are put back until the screen changes (its coins still land and bump the pill)
    var hold = { v:null, mo:null, t:0 };
    function holdPill(v) { var ct = document.getElementById('coinTxt'); if (!ct || !window.MutationObserver) return; hold.v = v; hold.t = performance.now();
      if (hold.mo) return;
      hold.mo = new MutationObserver(function () { var b = B() && B().state && B().state(); if (hold.v == null) return;
        if (!b || b.screen === 'title' || b.screen === 'game' || performance.now() - hold.t > 6000) { hold.v = null; hold.mo.disconnect(); hold.mo = null; return; }
        var cur = +String(ct.textContent).replace(/\D/g, '') || 0; if (cur < hold.v) ct.textContent = hold.v; });
      hold.mo.observe(ct, { childList:true, characterData:true, subtree:true }); }
    var last = null, stampT = 0, gift = null, scr0 = '';   // gift: the reward the last stamp showed {c, t} (UX-201 hand-off)
    function stamp(r) {
      var old = document.getElementById('ux8Stamp'); if (old) old.remove();
      var d = document.createElement('div'); d.id = 'ux8Stamp'; d.setAttribute('aria-hidden', 'true');
      var lv = r && r.level ? r.level : '', c = r && r.t2Reward != null ? +r.t2Reward : 0;   // coins the wallet really gets (not the score bonus)
      var conf = '';
      if (!rm()) { var cols = ['#FFCB2E', '#FD702A', '#4DBA2F', '#2F7CF6', '#FFFFFF', '#E5352B']; for (var i = 0; i < 36; i++) conf += '<i style="left:' + Math.round(Math.random() * 100) + '%;background:' + cols[i % 6] + ';animation-delay:' + (Math.random() * 0.5).toFixed(2) + 's;animation-duration:' + (1.2 + Math.random() * 0.8).toFixed(2) + 's"></i>'; }
      d.innerHTML = '<div class="ux8c">' + conf + '</div><div class="ux8s">CLEARED!' + (lv ? '<small>LEVEL ' + (+lv) + '<span class="ux8pc"></span></small>' : '') + '<b class="ux8cr"' + (c > 0 ? '' : ' hidden') + '><span class="ux8coin"></span>+<em class="ux8n">0</em></b>' + '</div>';
      document.documentElement.appendChild(d);   // on <html>: the screen change to Home must not take it away
      if (rm()) d.classList.add('ux8rm');
      // the reward is final a moment after the result appears (t2Reward / coins): follow it for 1.5 s, count up to it
      var pc = d.querySelector('.ux8pc'), n = d.querySelector('.ux8n'), row = d.querySelector('.ux8cr'), tgt = c, shown = 0, t0 = performance.now() + 200;
      // run 09/12: the first result frame carries a provisional total (coins and debrisCoins both 181 -> "+362") before the
      // game settles on t2Reward (+10, what the wallet gets). Only t2Reward is trusted; plain coins only if it never comes.
      var lock = c > 0; gift = { c:c, t:performance.now(), el:d };
      // Feel via Lead 09/12: the in-level coin pill at the top kept the old bank (0) while the stamp counted +N, then jumped (L3) or never
      // moved before Home (L2). It now counts with the stamp, from the old bank to the bank Home shows (the wallet is already written at
      // the result: #hCoinTxt holds it). Display only; it never goes down and never above the wallet.
      var ct = document.getElementById('coinTxt'), hc = document.getElementById('hCoinTxt');
      var pill = function (t, sh) { if (!ct || !hc) return; var b = B() && B().state && B().state(); if (b && b.screen === 'title') return;
        var wal = +String(hc.textContent).replace(/\D/g, ''); if (!(wal >= t)) return; var cur = +String(ct.textContent).replace(/\D/g, '') || 0;
        var v = Math.min(wal, Math.max(cur, wal - t + sh)); if (v !== cur) ct.textContent = v; if (v === wal) holdPill(wal); };
      (function tick(now) { var b = B(), x = b && b.state && b.state().result;
        if (x && x.ok && x.t2Reward != null) { tgt = +x.t2Reward; lock = true; }
        if (gift && tgt > 0) gift.c = tgt;
        // lane B via Lead 10/12: the win stamp said nothing about how much came down. The final % joins the stamp's own LEVEL line
        // ("LEVEL 3 · 94%"), floored like the game's meter (v5Pct). No new element: the same small line, same style.
        if (x && x.ok && x.pct != null && pc) { var pv = Math.floor((+x.pct <= 1.5 ? +x.pct * 100 : +x.pct) + 1e-6); if (pv > 0 && pv <= 100) pc.textContent = ' \u00b7 ' + pv + '%'; }
        else if (!lock && x && x.ok && now - t0 > 1200) tgt = +x.coins || 0;
        if (tgt > 0) { row.hidden = false; var k = rm() ? 1 : Math.max(0, Math.min(1, (now - t0) / 700)); shown = Math.round(tgt * (1 - Math.pow(1 - k, 3))); n.textContent = shown; pill(tgt, shown); }
        if (d.isConnected && now - t0 < 1600) requestAnimationFrame(tick); else if (tgt > 0) { n.textContent = tgt; pill(tgt, tgt); } })(performance.now());
      // the game's screen change (tutorial levels go Home at once) clears foreign overlays: put the stamp back until its 1.8 s are up
      var alive = true, mo = window.MutationObserver ? new MutationObserver(function () { if (alive && !d.isConnected) document.documentElement.appendChild(d); }) : null;
      if (mo) { mo.observe(document.documentElement, { childList: true }); mo.observe(document.body, { childList: true }); }
      clearTimeout(stampT); stampT = setTimeout(function () { d.classList.add('ux8out'); setTimeout(function () { alive = false; if (mo) mo.disconnect(); d.remove(); }, 260); }, 1800);
    }
    // UX-201 (tester 09/12: the Home coin pill reads 0 right after the stamp said +10, then jumps to 10): Home starts the pill at the
    // old value and flies the coins in from the middle of the screen (main/polish.js homeCount, from x 50 %, y 45 %). The stamp's own
    // "+N" row is carried over to Home at that spot, so the coins visibly leave the "+N" and the 0 reads as "before", not as a loss.
    // It fades as the last coin lands (~1.1 s). Only right after a stamp (< 4.5 s), only when coins were earned. Reduce motion: plain fade.
    function handOff() {
      if (!gift || !(gift.c > 0) || performance.now() - gift.t > 4500) return; var c = gift.c; gift = null;
      var old = document.getElementById('ux8Gift'); if (old) old.remove();
      var g = document.createElement('div'); g.id = 'ux8Gift'; g.setAttribute('aria-hidden', 'true');
      g.innerHTML = '<b><span class="ux8coin"></span>+' + c + '</b>'; if (rm()) g.classList.add('ux8rm');
      var st = document.getElementById('ux8Stamp'); if (st) { st.classList.add('ux8out'); }   // a stamp still up hands over at once
      document.documentElement.appendChild(g);
      setTimeout(function () { g.classList.add('ux8go'); }, rm() ? 300 : 520);
      setTimeout(function () { g.remove(); }, rm() ? 700 : 1250);
    }
    // run 09/12: on a tall lose card (Hard levels) the bottom-pinned pill sat on TRY AGAIN. Keep it just under the card
    // (its frame overhangs ~10 px), or above the card when there is no room below.
    function place(p, res) {
      if (document.documentElement.classList.contains('ux8peek')) return;   // the card is hidden while peeking
      var c = res.querySelector('.card'); if (!c) return; var r = c.getBoundingClientRect(), h = p.offsetHeight || 36, y = r.bottom + 22;
      if (y + h > innerHeight - 8) y = r.top - h - 22;
      p.style.display = y < 96 ? 'none' : '';   // no room above or below a tall card: hide rather than cover the coins / title
      p.style.top = Math.round(y) + 'px'; p.style.bottom = 'auto';
    }
    function peekPill() {
      var res = document.getElementById('result'); if (!res) return;
      var p = document.getElementById('ux8Peek');
      var show = !res.classList.contains('hidden') && B() && B().state && B().state().result && B().state().result.ok === false;
      if (!show) { if (p) p.remove(); var sb = document.getElementById('ux8Lv'); if (sb) sb.remove(); document.documentElement.classList.remove('ux8peek'); return; }
      var tt = document.getElementById('rTitle'), lvn = B().state().result.level;
      if (tt && lvn && !document.getElementById('ux8Lv')) { var sub = document.createElement('div'); sub.id = 'ux8Lv'; sub.textContent = 'LEVEL ' + (+lvn); tt.insertAdjacentElement('afterend', sub); }
      if (p) { place(p, res); return; }
      p = document.createElement('button'); p.id = 'ux8Peek'; p.type = 'button';
      p.innerHTML = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" aria-hidden="true"><path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg><span>Hold to see</span>';
      p.setAttribute('aria-label', 'Hold to see the site');
      // UX-202 (tester 09/12): while held, the pill says how close it was (the card's own "72% · need 80%" line), since the card is hidden
      var lab = p.querySelector('span'), pctTxt = function () { var e = document.getElementById('rPct'), t = e ? e.textContent.trim() : '';
        if (!/\d/.test(t)) { var x = B() && B().state && B().state().result; t = x && x.pct != null ? Math.round(+x.pct <= 1 ? x.pct * 100 : x.pct) + '%' : ''; }
        var mp = document.getElementById('mPass'), need = mp && mp.getAttribute('data-pol'); if (t && need && !/need/i.test(t)) t += ' \u00b7 need ' + need; return t; };
      var on = function (e) { if (e) e.preventDefault(); document.documentElement.classList.add('ux8peek'); var t = pctTxt(); if (t) { lab.textContent = t; p.classList.add('ux8pct'); } };
      var off = function () { document.documentElement.classList.remove('ux8peek'); lab.textContent = 'Hold to see'; p.classList.remove('ux8pct'); };
      p.addEventListener('pointerdown', on); ['pointerup', 'pointercancel', 'pointerleave', 'blur'].forEach(function (t) { p.addEventListener(t, off); });
      p.addEventListener('keydown', function (e) { if (e.key === ' ' || e.key === 'Enter') on(e); });
      p.addEventListener('keyup', off);
      p.addEventListener('click', function (e) { e.preventDefault(); e.stopPropagation(); });
      p.addEventListener('contextmenu', function (e) { e.preventDefault(); });
      document.body.appendChild(p); place(p, res);
    }
    // 3. NEW / unlock cards: a confetti burst behind the card when it opens (once per card), like an item unlock moment
    var cardOpen = false;
    function cardConfetti() {
      var c = document.getElementById('inCard'); var open = !!(c && c.checkVisibility && c.checkVisibility({ opacityProperty: true }) && c.getBoundingClientRect().height > 40);
      if (open && !cardOpen && !rm()) {
        var old = document.getElementById('ux8Burst'); if (old) old.remove();
        var d = document.createElement('div'); d.id = 'ux8Burst'; d.setAttribute('aria-hidden', 'true'); var cols = ['#FFCB2E', '#FD702A', '#4DBA2F', '#2F7CF6', '#FFFFFF', '#E5352B'], h = '';
        for (var i = 0; i < 36; i++) { var a = Math.random() * Math.PI * 2, r = 210 + Math.random() * 170; /* UX-203: wider, so the pieces clear the card edges */ h += '<i style="--dx:' + Math.round(Math.cos(a) * r) + 'px;--dy:' + Math.round(Math.sin(a) * r - 60) + 'px;background:' + cols[i % 6] + ';animation-delay:' + (Math.random() * 0.15).toFixed(2) + 's"></i>'; }
        // UX-203 (tester 09/12: the confetti crossed the text and the GOT IT label): the burst goes inside the card layer, between the
        // rays and the card box (later in the DOM, so it paints over the burst): it flies out from behind the card, never over it
        d.innerHTML = h; var box = c.querySelector('.inBox'); if (box) c.insertBefore(d, box); else document.body.appendChild(d); setTimeout(function () { d.remove(); }, 1500);
      }
      cardOpen = open;
    }
    setInterval(function () {
      cardConfetti();
      var b = B(); if (!b || !b.state) return;
      var s = b.state(), r = s.result || null;
      if (r && r !== last && r.ok === true && !last) stamp(r);
      if (s.screen === 'title' && scr0 && scr0 !== 'title') handOff();
      scr0 = s.screen || '';
      last = r;
      peekPill();
    }, 120);
  } catch (e) {}
})();
