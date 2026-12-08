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
    var last = null, stampT = 0;
    function stamp(r) {
      var old = document.getElementById('ux8Stamp'); if (old) old.remove();
      var d = document.createElement('div'); d.id = 'ux8Stamp'; d.setAttribute('aria-hidden', 'true');
      var lv = r && r.level ? r.level : '', c = r ? (r.coins || 0) + (r.bonus || 0) + (r.debrisCoins || 0) : 0;
      var conf = '';
      if (!rm()) { var cols = ['#FFCB2E', '#FD702A', '#4DBA2F', '#2F7CF6', '#FFFFFF', '#E5352B']; for (var i = 0; i < 36; i++) conf += '<i style="left:' + Math.round(Math.random() * 100) + '%;background:' + cols[i % 6] + ';animation-delay:' + (Math.random() * 0.5).toFixed(2) + 's;animation-duration:' + (1.2 + Math.random() * 0.8).toFixed(2) + 's"></i>'; }
      d.innerHTML = '<div class="ux8c">' + conf + '</div><div class="ux8s">CLEARED!' + (lv ? '<small>LEVEL ' + (+lv) + '</small>' : '') + (c > 0 ? '<b><span class="ux8coin"></span>+<em class="ux8n">' + (rm() ? (+c) : 0) + '</em></b>' : '') + '</div>';
      document.body.appendChild(d);
      if (rm()) d.classList.add('ux8rm');
      else if (c > 0) { var n = d.querySelector('.ux8n'), t0 = performance.now() + 250, dur = 700; (function tick(now) { var k = Math.max(0, Math.min(1, (now - t0) / dur)); n.textContent = Math.round(c * (1 - Math.pow(1 - k, 3))); if (k < 1 && d.isConnected) requestAnimationFrame(tick); })(performance.now()); }
      clearTimeout(stampT); stampT = setTimeout(function () { d.classList.add('ux8out'); setTimeout(function () { d.remove(); }, 260); }, 1800);
    }
    function peekPill() {
      var res = document.getElementById('result'); if (!res) return;
      var p = document.getElementById('ux8Peek');
      var show = !res.classList.contains('hidden') && B() && B().state && B().state().result && B().state().result.ok === false;
      if (!show) { if (p) p.remove(); document.documentElement.classList.remove('ux8peek'); return; }
      if (p) return;
      p = document.createElement('button'); p.id = 'ux8Peek'; p.type = 'button';
      p.innerHTML = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" aria-hidden="true"><path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg><span>Hold to see</span>';
      p.setAttribute('aria-label', 'Hold to see the site');
      var on = function (e) { if (e) e.preventDefault(); document.documentElement.classList.add('ux8peek'); };
      var off = function () { document.documentElement.classList.remove('ux8peek'); };
      p.addEventListener('pointerdown', on); ['pointerup', 'pointercancel', 'pointerleave', 'blur'].forEach(function (t) { p.addEventListener(t, off); });
      p.addEventListener('keydown', function (e) { if (e.key === ' ' || e.key === 'Enter') on(e); });
      p.addEventListener('keyup', off);
      p.addEventListener('click', function (e) { e.preventDefault(); e.stopPropagation(); });
      p.addEventListener('contextmenu', function (e) { e.preventDefault(); });
      document.body.appendChild(p);
    }
    // 3. NEW / unlock cards: a confetti burst behind the card when it opens (once per card), like an item unlock moment
    var cardOpen = false;
    function cardConfetti() {
      var c = document.getElementById('inCard'); var open = !!(c && c.checkVisibility && c.checkVisibility({ opacityProperty: true }) && c.getBoundingClientRect().height > 40);
      if (open && !cardOpen && !rm()) {
        var old = document.getElementById('ux8Burst'); if (old) old.remove();
        var d = document.createElement('div'); d.id = 'ux8Burst'; d.setAttribute('aria-hidden', 'true'); var cols = ['#FFCB2E', '#FD702A', '#4DBA2F', '#2F7CF6', '#FFFFFF', '#E5352B'], h = '';
        for (var i = 0; i < 28; i++) { var a = Math.random() * Math.PI * 2, r = 140 + Math.random() * 160; h += '<i style="--dx:' + Math.round(Math.cos(a) * r) + 'px;--dy:' + Math.round(Math.sin(a) * r - 60) + 'px;background:' + cols[i % 6] + ';animation-delay:' + (Math.random() * 0.15).toFixed(2) + 's"></i>'; }
        d.innerHTML = h; document.body.appendChild(d); setTimeout(function () { d.remove(); }, 1500);
      }
      cardOpen = open;
    }
    setInterval(function () {
      cardConfetti();
      var b = B(); if (!b || !b.state) return;
      var s = b.state(), r = s.result || null;
      if (r && r !== last && r.ok === true && !last) stamp(r);
      last = r;
      peekPill();
    }, 120);
  } catch (e) {}
})();
