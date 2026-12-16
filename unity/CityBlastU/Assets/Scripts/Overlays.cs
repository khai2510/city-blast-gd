// Flow overlays (spec in unity/PORT-NOTES.md §Result / §Intro / §Tutorial): the CLEARED! stamp, the lose card, Pause, the
// "New:" and "Unlocked!" intro cards, the booster "Get more" sheet, and the tutorial layer (dim + gold ring + hand + label).
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    public static class Overlays
    {
        static readonly Color[] Confetti = { C.Hex("#FFCB2E"), C.Hex("#FD702A"), C.Hex("#4DBA2F"), C.Hex("#2F7CF6"), Color.white, C.Hex("#E5352B") };

        // ---------------------------------------------------------------- CLEARED! stamp (ux1208): 1.8 s, then the caller goes Home
        public static IEnumerator Stamp(int levelN, float pct, int coins)
        {
            var r = UI.Full("stamp", UI.root); r.SetAsLastSibling();
            var dim = UI.Blocker(r, new Color(C.Dim.r, C.Dim.g, C.Dim.b, 0)); dim.raycastTarget = false;
            var t = UI.Txt("t", r, "CLEARED!", 84, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 7); UI.Place(t.rectTransform, new Vector2(0.5f, 0.58f), Vector2.zero, new Vector2(390, 100));
            t.transform.localRotation = Quaternion.Euler(0, 0, 5f);
            var s = UI.Txt("s", r, "LEVEL " + levelN + " · " + Mathf.FloorToInt(pct * 100) + "%", 34, C.Gold, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Place(s.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 44));
            var row = UI.Node("coins", r); UI.Place(row, new Vector2(0.5f, 0.43f), Vector2.zero, new Vector2(200, 50));
            var ci = UI.Img("c", row, "ic-coin"); UI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(20, 0), new Vector2(44, 44), new Vector2(0, 0.5f));
            var cn = UI.Txt("n", row, "+0", 40, Color.white, true, TextAnchor.MiddleLeft, C.Ink, 4); UI.Place(cn.rectTransform, new Vector2(0, 0.5f), new Vector2(72, 0), new Vector2(120, 50), new Vector2(0, 0.5f));
            Hud.I.Confetti(42, Confetti); Hud.I.Fireworks();
            AudioMan.I.Sfx("star"); Services.Haptics.Play("win");
            UI.Run(UI.Tween(0.3f, x => { t.transform.localScale = Vector3.one * UI.PopIn(x); dim.color = new Color(C.Dim.r, C.Dim.g, C.Dim.b, 0.45f * x); }));
            UI.Run(UI.Tween(0.7f, x => cn.text = "+" + Mathf.RoundToInt(coins * UI.OutCubic(x))));
            yield return new WaitForSecondsRealtime(1.8f);
            yield return UI.Tween(0.25f, x => { var cg = r.GetComponent<CanvasGroup>(); if (cg == null) cg = r.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 1 - x; });
            UnityEngine.Object.Destroy(r.gameObject);
        }

        // ---------------------------------------------------------------- lose card
        public class LoseCard { public RectTransform r; public Button rescue; }

        public static LoseCard Lose(int levelN, float pct, string reason, string ftip, bool canRescue, bool replayBeaten, Action onRescue, Action onRetry, Action onSkip, Action onHome)
        {
            var lc = new LoseCard();
            var r = UI.Full("lose", UI.root); r.SetAsLastSibling(); lc.r = r;
            var dim = UI.Blocker(r, C.Dim);
            var home = UI.Btn("home", r, "btn-round", null, 0, onHome); UI.Place((RectTransform)home.transform, new Vector2(1, 1), new Vector2(-14, -18), new Vector2(56, 56), new Vector2(1, 1));
            home.gameObject.AddComponent<SafeTop>();
            var hi = UI.Img("i", home.transform, "Home/e6v2-home"); UI.Stretch(hi.rectTransform); hi.raycastTarget = false;
            var pillT = UI.CoinPill(r, new Vector2(1, 1), new Vector2(-80, -26), out var pill); pill.pivot = new Vector2(1, 1); pill.gameObject.AddComponent<SafeTop>();
            var card = UI.Img("card", r, "panel"); UI.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(340, 470)); card.pixelsPerUnitMultiplier = 1.5f;
            bool close = Config.PASS - pct <= 0.10f;
            string title = !string.IsNullOrEmpty(reason) ? reason : close ? "SO CLOSE!" : "NOT YET!";
            var tt = UI.Txt("title", card.transform, title, 52, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 6); UI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(320, 70));
            var lv = UI.Txt("lv", card.transform, "LEVEL " + levelN, 18, C.Body, true); UI.Place(lv.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -96), new Vector2(200, 24));
            // the meter with the PASS notch and the %
            var track = UI.Img("track", card.transform, "bar-track"); UI.Place(track.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -136), new Vector2(260, 30)); track.pixelsPerUnitMultiplier = 70f / 30f;
            var fill = UI.Img("fill", track.transform, "bar-fill", C.Orange); var fr = fill.rectTransform; fr.anchorMin = new Vector2(0, 0); fr.anchorMax = new Vector2(Mathf.Clamp01(pct), 1); fr.offsetMin = new Vector2(3, 4); fr.offsetMax = new Vector2(-1, -4); fill.pixelsPerUnitMultiplier = 63f / 22f;
            var notch = UI.Rect("notch", track.transform, C.Ink); notch.rectTransform.anchorMin = notch.rectTransform.anchorMax = new Vector2(Config.PASS, 0.5f); notch.rectTransform.sizeDelta = new Vector2(5, 40);
            var pt = UI.Txt("pct", card.transform, Mathf.FloorToInt(pct * 100) + "%", 40, C.Ink, true); UI.Place(pt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -185), new Vector2(200, 46));
            var tip = UI.Txt("tip", card.transform, ftip ?? "", 18, C.Body, false); UI.Place(tip.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -238), new Vector2(290, 54));
            float y = 150;
            if (canRescue)
            {
                bool afford = Save.D.coins >= Economy.RescueCost;
                var rb = UI.Btn("rescue", card.transform, "btn-cream", afford ? "+1 TNT    " + Economy.RescueCost : Economy.RescueCost + " · need more", 26, onRescue, C.Ink, Color.white);
                UI.Place((RectTransform)rb.transform, new Vector2(0.5f, 0), new Vector2(0, y), new Vector2(240, 60), new Vector2(0.5f, 0)); UI.FitSlice(rb.targetGraphic as Image);
                if (afford) { var ci = UI.Img("c", rb.transform, "ic-coin"); UI.Place(ci.rectTransform, new Vector2(1, 0.5f), new Vector2(-48, 0), new Vector2(30, 30), new Vector2(1, 0.5f)); ci.raycastTarget = false; }
                rb.interactable = afford; lc.rescue = rb; y -= 72;
            }
            var retry = UI.Btn("retry", card.transform, "btn-green", "TRY AGAIN", 34, onRetry);
            UI.Place((RectTransform)retry.transform, new Vector2(0.5f, 0), new Vector2(0, Mathf.Min(y, 78)), new Vector2(250, 72), new Vector2(0.5f, 0)); UI.FitSlice(retry.targetGraphic as Image);
            if (replayBeaten)
            {
                var sk = UI.Btn("skip", card.transform, null, null, 0, onSkip); ((Image)sk.targetGraphic).color = new Color(0, 0, 0, 0);
                UI.Place((RectTransform)sk.transform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(200, 36), new Vector2(0.5f, 0));
                var st = UI.Txt("t", sk.transform, "Skip for Now", 18, C.Body, false); UI.Stretch(st.rectTransform);
            }
            // "Hold to see": while held, the card hides and the pill reads "72% · need 85%"
            var hold = UI.Img("hold", r, "btn-cream"); UI.Place(hold.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(200, 46), new Vector2(0.5f, 0)); UI.FitSlice(hold);
            hold.gameObject.AddComponent<SafeBottom>();
            var ht = UI.Txt("t", hold.transform, "HOLD TO SEE", 22, C.Ink, true); UI.Stretch(ht.rectTransform);
            var hs = hold.gameObject.AddComponent<HoldToSee>(); hs.card = card.gameObject; hs.dim = dim; hs.label = ht; hs.held = Mathf.FloorToInt(pct * 100) + "% · need " + Mathf.RoundToInt(Config.PASS * 100) + "%";
            UI.Run(UI.Tween(0.3f, x => card.transform.localScale = Vector3.one * UI.PopIn(x)));
            AudioMan.I.Sting("lose"); Services.Haptics.Play("lose");
            return lc;
        }

        // ---------------------------------------------------------------- Pause
        public static RectTransform Pause(Action onResume, Action onRestart, Action onHome)
        {
            var r = UI.Full("pause", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var p = UI.Img("panel", r, "panel"); UI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 470)); p.pixelsPerUnitMultiplier = 1.5f;
            Screens.Ribbon(p.transform, "PAUSED", new Vector2(0, 225), 230);
            float y = 140;
            Screens.ToggleRow(p.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v, ref y);
            Screens.ToggleRow(p.transform, "Music", () => Save.D.music, v => Save.D.music = v, ref y);
            if (Application.isMobilePlatform) Screens.ToggleRow(p.transform, "Vibration", () => Save.D.vib, v => Save.D.vib = v, ref y);
            Screens.ToggleRow(p.transform, "Reduce motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, ref y);
            var rs = UI.Btn("restart", p.transform, "btn-cream", "RESTART", 24, onRestart, C.Ink, Color.white); UI.Place((RectTransform)rs.transform, new Vector2(0.5f, 0), new Vector2(-75, 112), new Vector2(136, 58), new Vector2(0.5f, 0)); UI.FitSlice(rs.targetGraphic as Image);
            var hm = UI.Btn("home", p.transform, "btn-cream", "HOME", 24, onHome, C.Ink, Color.white); UI.Place((RectTransform)hm.transform, new Vector2(0.5f, 0), new Vector2(75, 112), new Vector2(136, 58), new Vector2(0.5f, 0)); UI.FitSlice(hm.targetGraphic as Image);
            var rsm = UI.Btn("resume", p.transform, "btn-green", "RESUME", 34, onResume); UI.Place((RectTransform)rsm.transform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(240, 74), new Vector2(0.5f, 0)); UI.FitSlice(rsm.targetGraphic as Image);
            return r;
        }

        // ---------------------------------------------------------------- intro cards
        public static IEnumerator NewCard(string name, string line)
        {
            bool done = false;
            var r = UI.Full("newcard", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var p = UI.Img("panel", r, "panel"); UI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 300)); p.pixelsPerUnitMultiplier = 1.5f;
            Screens.Ribbon(p.transform, "NEW: " + name.ToUpperInvariant(), new Vector2(0, 150), 280);
            var t = UI.Txt("line", p.transform, line ?? "", 22, C.Body, false); UI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(270, 90));
            var ok = UI.Btn("ok", p.transform, "btn-green", "GOT IT", 32, () => done = true); UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(210, 70), new Vector2(0.5f, 0)); UI.FitSlice(ok.targetGraphic as Image);
            AudioMan.I.Sting("new");
            yield return UI.Tween(0.3f, x => p.transform.localScale = Vector3.one * UI.PopIn(x));
            while (!done) yield return null;
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);   // taps are swallowed for 450 ms after a card closes
        }

        public static IEnumerator UnlockCard(BoosterDef b)
        {
            bool done = false;
            var r = UI.Full("unlock", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var p = UI.Img("panel", r, "panel"); UI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 420)); p.pixelsPerUnitMultiplier = 1.5f;
            var rib = UI.Img("ribbon", p.transform, "ribbon", C.Blue); UI.Place(rib.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 210), new Vector2(280, 64)); UI.FitSlice(rib);
            var rt = UI.Txt("t", rib.transform, b.name.ToUpperInvariant(), 30, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Stretch(rt.rectTransform); rt.rectTransform.offsetMin = new Vector2(0, 10);
            var art = UI.Img("art", p.transform, "Cards/" + b.art); UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(160, 160)); art.preserveAspect = true;
            var un = UI.Txt("u", p.transform, "UNLOCKED!", 36, C.Gold, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Place(un.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(280, 44));
            var line = UI.Txt("l", p.transform, b.line, 20, C.Body, false); UI.Place(line.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -64), new Vector2(270, 40));
            var ok = UI.Btn("claim", p.transform, "btn-green", "CLAIM ×" + Boosters.INTRO_FREE, 32, () => done = true); UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(220, 70), new Vector2(0.5f, 0)); UI.FitSlice(ok.targetGraphic as Image);
            AudioMan.I.Sting("unlock"); Services.Haptics.Play("unlock_card");
            yield return UI.Tween(0.3f, x => p.transform.localScale = Vector3.one * UI.PopIn(x));
            while (!done) yield return null;
            Boosters.Add(b.key, Boosters.INTRO_FREE); SaveData.Set(Save.D.bseen, b.key, 1); Save.D.Intro(b.key).c = 1; Save.Write();
            yield return UI.Tween(0.3f, x => { p.transform.localScale = Vector3.one * (1 - x); });
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        // ---------------------------------------------------------------- booster "Get more" (coins): x3 for the pack price
        public static void GetMore(BoosterDef b, Action bought)
        {
            var r = UI.Full("getmore", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var p = UI.Img("panel", r, "panel"); UI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 330)); p.pixelsPerUnitMultiplier = 1.5f;
            Screens.Ribbon(p.transform, b.name.ToUpperInvariant(), new Vector2(0, 165), 260);
            var art = UI.Img("art", p.transform, b.icon); UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(110, 110));
            var x3 = UI.Txt("n", p.transform, "×" + b.packN, 40, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Place(x3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(70, 20), new Vector2(80, 50));
            bool afford = Save.D.coins >= b.packCost;
            var buy = UI.Btn("buy", p.transform, "btn-green", "   " + b.packCost, 30, () =>
            {
                if (Save.D.coins < b.packCost) return;
                Save.D.coins -= b.packCost; Boosters.Add(b.key, b.packN); Save.Write();
                UI.Toast("+" + b.packN + " " + b.name); UnityEngine.Object.Destroy(r.gameObject); bought?.Invoke();
            });
            UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(200, 66), new Vector2(0.5f, 0)); UI.FitSlice(buy.targetGraphic as Image);
            var ci = UI.Img("c", buy.transform, "ic-coin"); UI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(36, 36), new Vector2(0, 0.5f)); ci.raycastTarget = false;
            buy.interactable = afford;
            var close = UI.Btn("close", p.transform, null, null, 0, () => UnityEngine.Object.Destroy(r.gameObject)); ((Image)close.targetGraphic).color = new Color(0, 0, 0, 0);
            UI.Place((RectTransform)close.transform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(160, 36), new Vector2(0.5f, 0));
            var ct = UI.Txt("t", close.transform, "Not now", 18, C.Body, false); UI.Stretch(ct.rectTransform);
        }
    }

    public class HoldToSee : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public GameObject card; public Image dim; public Text label; public string held; string idle = "HOLD TO SEE";
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(false); dim.color = new Color(0, 0, 0, 0); label.text = held; }
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(true); dim.color = C.Dim; label.text = idle; }
    }

    // tutorial layer: dim with a hole (drawn as 4 bars around the ring), gold ring, hand, label. Follows a screen point.
    public class Tutor : MonoBehaviour
    {
        RectTransform ring, hand, top, bot, left, right; Text label; Image[] bars;
        public Func<Vector2?> target;   // screen px
        public bool dim = true; public float radius = 40f;
        public static Tutor Make(string text, bool dim)
        {
            var r = UI.Full("tutor", UI.root); r.SetAsLastSibling();
            var t = r.gameObject.AddComponent<Tutor>(); t.dim = dim;
            t.bars = new Image[4];
            for (int i = 0; i < 4; i++) { t.bars[i] = UI.Rect("dim" + i, r, dim ? C.Dim : new Color(0, 0, 0, 0)); t.bars[i].raycastTarget = false; }
            var ringI = UI.Img("ring", r, null, C.Ring); ringI.sprite = Sprite.Create(RingTex(), new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f)); ringI.raycastTarget = false; t.ring = ringI.rectTransform;
            var handI = UI.Img("hand", r, "ic-hand"); handI.raycastTarget = false; t.hand = handI.rectTransform; t.hand.sizeDelta = new Vector2(70, 70); t.hand.pivot = new Vector2(0.2f, 0.85f);
            t.label = UI.Txt("label", r, text, 30, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 5); t.label.rectTransform.sizeDelta = new Vector2(300, 40);
            return t;
        }
        static Texture2D RingTex()
        {
            var t = new Texture2D(128, 128); var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) { float d = new Vector2(x - 63.5f, y - 63.5f).magnitude / 64f; px[y * 128 + x] = new Color(1, 1, 1, Mathf.Clamp01(1f - Mathf.Abs(d - 0.86f) / 0.08f)); }
            t.SetPixels(px); t.Apply(); return t;
        }
        public void SetText(string s) { label.text = s; }
        void Update()
        {
            var sp = target != null ? target() : null;
            bool on = sp.HasValue; ring.gameObject.SetActive(on); hand.gameObject.SetActive(on); label.gameObject.SetActive(on);
            foreach (var b in bars) b.gameObject.SetActive(on && dim);
            if (!on) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, sp.Value, null, out var p);
            var size = UI.Size; float R = radius * (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
            ring.anchoredPosition = p; ring.sizeDelta = Vector2.one * R * 2.2f;
            float press = Mathf.Repeat(Time.unscaledTime, 1.2f); float k = press < 0.15f || (press > 0.3f && press < 0.45f) ? 0.85f : 1f;   // double press
            hand.anchoredPosition = p + new Vector2(-10, -14); hand.localScale = Vector3.one * k;
            label.rectTransform.anchoredPosition = p + new Vector2(0, R + 40);
            // the dim with a square hole around the ring
            float hx0 = p.x - R, hx1 = p.x + R, hy0 = p.y - R, hy1 = p.y + R, X0 = -size.x / 2, X1 = size.x / 2, Y0 = -size.y / 2, Y1 = size.y / 2;
            SetBar(bars[0], X0, hy1, X1, Y1); SetBar(bars[1], X0, Y0, X1, hy0); SetBar(bars[2], X0, hy0, hx0, hy1); SetBar(bars[3], hx1, hy0, X1, hy1);
        }
        static void SetBar(Image b, float x0, float y0, float x1, float y1)
        {
            var r = b.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.pivot = Vector2.zero;
            r.anchoredPosition = new Vector2(x0, y0); r.sizeDelta = new Vector2(Mathf.Max(0, x1 - x0), Mathf.Max(0, y1 - y0));
        }
        // does a screen point fall inside the ring?
        public bool Inside(Vector2 screen)
        {
            var sp = target != null ? target() : null; if (!sp.HasValue) return false;
            return Vector2.Distance(screen, sp.Value) <= (radius + 16f) * UI.Scale;
        }
    }
}
