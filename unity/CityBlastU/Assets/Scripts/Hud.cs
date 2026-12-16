// In-level HUD and overlays (web sflay layout + uiclean / ux1208 / polish; spec in unity/PORT-NOTES.md §HUD):
//   top-left TNT card, top-centre level pill + the meter (only after BLAST) with the 85 % notch, top-right pause (gear),
//   coin pill under it (boom / settle / done only), tip bubble (L1-2), booster chips in the bottom corners, BLAST bottom-centre
//   (hidden on L1). Overlays: screen flash, slow-mo vignette, TIMBER! caption, CLEARED! stamp + confetti + fireworks,
//   lose card, pause, intro cards, tutorial dim / ring / hand, booster "Get more" sheet.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    public class Hud : MonoBehaviour
    {
        public static Hud I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        public RectTransform root;
        Text tntN, pillT, meterPct, coinN, tipT, captionT;
        RectTransform tntCard, meter, meterFill, notch, coinPill, tip, blastR, pauseR;
        Image meterFillImg, notchImg, flash, vignette, blastImg;
        Button blastBtn;
        public readonly Dictionary<string, Button> chips = new Dictionary<string, Button>();
        readonly Dictionary<string, Text> chipBadge = new Dictionary<string, Text>();
        float flashV;
        CanvasGroup cg;
        public Action onBlast, onPause, onChipTap;
        public Action<string> onChip;

        void Awake() { I = this; }

        public float TopInsetCss { get { return 150f + (Screen.height - Screen.safeArea.yMax) / Mathf.Max(0.01f, UI.Scale); } }
        public float BotInsetCss { get { return 120f + Screen.safeArea.yMin / Mathf.Max(0.01f, UI.Scale); } }

        public void Build(LevelData L, int levelIdx)
        {
            if (root != null) Destroy(root.gameObject);
            root = UI.Full("hud", UI.root);
            cg = root.gameObject.AddComponent<CanvasGroup>();
            bool hard = L.hard && !L.boss, boss = L.boss;
            var band = UI.Node("top", root); band.anchorMin = new Vector2(0, 1); band.anchorMax = new Vector2(1, 1); band.pivot = new Vector2(0.5f, 1); band.sizeDelta = new Vector2(0, 140); band.gameObject.AddComponent<SafeTop>();
            // TNT card (x1.5 chip): blue / Hard purple / Boss orange
            lastTnt = -1;
            var card = UI.Img("tnt", band, "btn-blue", boss ? C.Hex("#FB8C18") : hard ? C.Hex("#8A3ED8") : Color.white); tntCard = card.rectTransform;
            UI.Place(tntCard, new Vector2(0, 1), new Vector2(14, -26), new Vector2(110, 62), new Vector2(0, 1)); card.type = Image.Type.Simple;
            var tag = UI.Txt("tag", tntCard, "TNT", 18, Color.white, true, TextAnchor.LowerCenter, C.Ink, 3); UI.Place(tag.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 2), new Vector2(80, 22), new Vector2(0.5f, 0));
            var ic = UI.Img("ic", tntCard, "ic-tnt"); UI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(50, 50), new Vector2(0, 0.5f));
            tntN = UI.Txt("n", tntCard, "0", 40, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Place(tntN.rectTransform, new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(54, 56), new Vector2(1, 0.5f));
            // level pill
            var pill = UI.Img("level", band, "pill-level", boss ? C.Hex("#FFB640") : hard ? C.Hex("#A86BF0") : Color.white);
            UI.Place(pill.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(150, 50), new Vector2(0.5f, 1)); UI.FitSlice(pill);
            pillT = UI.Txt("t", pill.transform, "Level " + (levelIdx + 1), 28, Color.white, true, TextAnchor.MiddleCenter, boss ? C.BossOl : hard ? C.HardOl : C.Ink, 3); UI.Stretch(pillT.rectTransform);
            // meter (shown after BLAST)
            meter = UI.Node("meter", band); UI.Place(meter, new Vector2(0.5f, 1), new Vector2(0, -74), new Vector2(Mathf.Clamp(UI.Size.x * 0.45f, 120, 200), 26), new Vector2(0.5f, 1));
            var track = UI.Img("track", meter, "bar-track"); UI.Stretch(track.rectTransform); UI.FitSlice(track); track.pixelsPerUnitMultiplier = 70f / 26f;
            meterFillImg = UI.Img("fill", meter, "bar-fill", C.Orange); meterFill = meterFillImg.rectTransform; meterFill.anchorMin = new Vector2(0, 0); meterFill.anchorMax = new Vector2(0, 1); meterFill.pivot = new Vector2(0, 0.5f);
            meterFill.offsetMin = new Vector2(2, 3); meterFill.offsetMax = new Vector2(2, -3); meterFillImg.pixelsPerUnitMultiplier = 63f / 20f;
            notchImg = UI.Rect("notch", meter, C.Ink); notch = notchImg.rectTransform; notch.anchorMin = notch.anchorMax = new Vector2(Config.PASS, 0.5f); notch.sizeDelta = new Vector2(5, 36);
            var nl = UI.Txt("85", notch, "85%", 14, Color.white, true, TextAnchor.UpperCenter, C.Ink, 2); UI.Place(nl.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -2), new Vector2(40, 16), new Vector2(0.5f, 1));
            meterPct = UI.Txt("pct", meter, "0%", 20, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 3); UI.Stretch(meterPct.rectTransform);
            meter.gameObject.SetActive(false);
            // pause (gear) and the coin pill under it
            var pb = UI.Btn("pause", band, "btn-round", null, 0, () => onPause?.Invoke()); pauseR = (RectTransform)pb.transform;
            UI.Place(pauseR, new Vector2(1, 1), new Vector2(-14, -18), new Vector2(56, 56), new Vector2(1, 1));
            var gi = UI.Img("i", pauseR, "ic-gear"); UI.Stretch(gi.rectTransform); gi.raycastTarget = false; gi.rectTransform.offsetMin = new Vector2(8, 8); gi.rectTransform.offsetMax = new Vector2(-8, -8);
            coinN = UI.CoinPill(band, new Vector2(1, 1), new Vector2(-14, -84), out coinPill); coinPill.pivot = new Vector2(1, 1); coinPill.gameObject.SetActive(false);
            // tip bubble (L1-2)
            var bub = UI.Img("tip", band, "bubble"); tip = bub.rectTransform; UI.Place(tip, new Vector2(0, 1), new Vector2(14, -100), new Vector2(240, 64), new Vector2(0, 1)); bub.pixelsPerUnitMultiplier = 2.5f;
            tipT = UI.Txt("t", tip, "", 17, C.Body, false); UI.Stretch(tipT.rectTransform); tipT.rectTransform.offsetMin = new Vector2(12, 8); tipT.rectTransform.offsetMax = new Vector2(-12, -6);
            tip.gameObject.SetActive(false);
            // bottom: booster chips + BLAST
            var bot = UI.Node("bottom", root); bot.anchorMin = new Vector2(0, 0); bot.anchorMax = new Vector2(1, 0); bot.pivot = new Vector2(0.5f, 0); bot.sizeDelta = new Vector2(0, 160); bot.gameObject.AddComponent<SafeBottom>();
            float W = UI.Size.x, bs = Mathf.Clamp(W * 0.158f, 52, 64), side = 14;
            Chip(bot, "wreck", new Vector2(0, 0), new Vector2(side, 18), bs);
            Chip(bot, "net", new Vector2(0, 0), new Vector2(side, 18 + bs + 12), bs);
            Chip(bot, "sky", new Vector2(1, 0), new Vector2(-side, 18), bs);
            blastBtn = UI.Btn("blast", bot, "btn-blast", "BLAST!", 40, () => onBlast?.Invoke(), Color.white, C.Ink); blastR = (RectTransform)blastBtn.transform; blastImg = blastBtn.targetGraphic as Image;
            UI.Place(blastR, new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(W - 2 * (side + bs + 10), Mathf.Clamp(W * 0.19f, 64, 80)), new Vector2(0.5f, 0)); UI.FitSlice(blastImg);
            // overlays
            flash = UI.Rect("flash", root, C.Hex("#FFF6D6")); UI.Stretch(flash.rectTransform); flash.raycastTarget = false; flash.color = new Color(1, 0.96f, 0.84f, 0);
            vignette = UI.Img("vignette", root, null, new Color(0.05f, 0.03f, 0.1f, 0)); UI.Stretch(vignette.rectTransform); vignette.raycastTarget = false;
            vignette.sprite = Sprite.Create(VigTex(), new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            captionT = UI.Txt("caption", root, "", 64, C.Timber, true, TextAnchor.MiddleCenter, C.Ink, 10); UI.Place(captionT.rectTransform, new Vector2(0.5f, 0.78f), Vector2.zero, new Vector2(380, 90));
        }

        static Texture2D VigTex()
        {
            var t = new Texture2D(64, 64); var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 45f; px[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01((d - 0.45f) / 0.55f)); }
            t.SetPixels(px); t.Apply(); return t;
        }

        void Chip(RectTransform parent, string key, Vector2 anchor, Vector2 pos, float bs)
        {
            var def = Boosters.Get(key);
            bool un = Boosters.Unlocked(key);
            var b = UI.Btn("chip " + key, parent, "btn-round", null, 0, () => onChip?.Invoke(key));
            var r = (RectTransform)b.transform; UI.Place(r, anchor, pos, new Vector2(bs, bs), anchor);
            if (!un) ((Image)b.targetGraphic).color = C.Hex("#E9DCC0");
            var ic = UI.Img("ic", r, un ? def.icon : "ic-lock"); UI.Stretch(ic.rectTransform); ic.rectTransform.offsetMin = new Vector2(6, 6); ic.rectTransform.offsetMax = new Vector2(-6, -6); ic.raycastTarget = false;
            var badge = UI.Rect("badge", r, un ? C.Badge : new Color(0, 0, 0, 0)); UI.Place(badge.rectTransform, new Vector2(1, 1), new Vector2(6, 6), new Vector2(28, 28), new Vector2(1, 1)); badge.raycastTarget = false;
            var bt = UI.Txt("n", badge.transform, un ? Boosters.Stock(key).ToString() : "", 20, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2); UI.Stretch(bt.rectTransform);
            if (!un) { var lv = UI.Txt("lv", r, "Lv." + def.unlockAt, 16, C.Ink, true, TextAnchor.LowerCenter, Color.white, 2); UI.Place(lv.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -16), new Vector2(60, 20), new Vector2(0.5f, 0)); }
            chips[key] = b; chipBadge[key] = bt;
        }

        public void ChipState(string key, int n, bool live)
        {
            if (!chipBadge.TryGetValue(key, out var t) || !Boosters.Unlocked(key)) return;
            t.text = n > 0 ? n.ToString() : "+";
            ((Image)t.transform.parent.GetComponent<Image>()).color = live ? C.Blue : n > 0 ? C.Badge : C.Green;
        }

        public void Wiggle(string key) { if (chips.TryGetValue(key, out var b)) UI.Run(UI.Tween(0.35f, x => b.transform.localRotation = Quaternion.Euler(0, 0, 12f * Mathf.Sin(x * Mathf.PI * 4) * (1 - x)))); }

        // ---------------------------------------------------------------- state
        int lastTnt = -1; Color tntCol;
        public void SetTnt(int n)
        {
            tntN.text = n.ToString();
            var im = tntCard.GetComponent<Image>(); if (lastTnt < 0) tntCol = im.color;
            im.color = n > 0 ? tntCol : new Color(0.6f, 0.6f, 0.65f);
            if (lastTnt >= 0 && n != lastTnt) UI.Bump(tntCard, 1.18f);
            lastTnt = n;
        }

        public void ShowBlast(bool visible, bool armed) { blastR.gameObject.SetActive(visible); blastBtn.interactable = armed; }
        public RectTransform BlastRect { get { return blastR; } }
        public RectTransform PauseRect { get { return pauseR; } }

        public void PopBlast()
        {   // L2: BLAST pops in (0.4 -> 1.15 -> 1) and glows gold 3 times
            UI.Run(PopGlow());
        }
        IEnumerator PopGlow()
        {
            yield return UI.Tween(0.45f, x => blastR.localScale = Vector3.one * (x < 0.6f ? Mathf.Lerp(0.4f, 1.15f, x / 0.6f) : Mathf.Lerp(1.15f, 1f, (x - 0.6f) / 0.4f)));
            for (int i = 0; i < 3; i++) yield return UI.Tween(0.5f, x => blastImg.color = Color.Lerp(Color.white, C.Gold, Mathf.Sin(x * Mathf.PI)));
        }
        public void GlowBlast() { UI.Run(UI.Tween(0.5f, x => blastImg.color = Color.Lerp(Color.white, C.Gold, Mathf.Sin(x * Mathf.PI)))); }

        public void Meter(float pct, bool show)
        {
            meter.gameObject.SetActive(show);
            if (!show) return;
            float w = meter.rect.width - 4;
            meterFill.sizeDelta = new Vector2(Mathf.Max(0, w * Mathf.Clamp01(pct)), meterFill.sizeDelta.y);
            bool past = pct >= Config.PASS, near = pct >= Config.PASS - 0.08f;
            meterFillImg.color = past ? Color.Lerp(C.Hex("#FFE27A"), C.Hex("#FFB400"), 0.5f) : C.Orange;
            notchImg.color = past ? C.Hex("#FFC93A") : near ? C.Hex("#FFB400") : C.Ink;
            meterPct.text = Mathf.FloorToInt(pct * 100) + "%";
        }

        public void Coins(int n, bool show) { coinPill.gameObject.SetActive(show); coinN.text = n.ToString(); }
        public void CoinBump() { UI.Bump(coinPill, 1.15f, 0.18f); }
        public RectTransform CoinPill { get { return coinPill; } }

        public void Tip(string s)
        {
            if (string.IsNullOrEmpty(s)) { tip.gameObject.SetActive(false); return; }
            tipT.text = s; tip.gameObject.SetActive(true);
        }

        public void Flash(float a) { flashV = Mathf.Max(flashV, Mathf.Min(Save.D.rm ? 0.15f : 0.85f, a)); }
        public void Vignette(bool on) { vignette.color = new Color(0.05f, 0.03f, 0.1f, on ? 0.65f : 0f); }

        public void Caption(string s)
        {   // "TIMBER!" (42 px web, 22 % from the top), popin 0.9 s: scale 0 -> 1.2 -> 1 then fade
            UI.Run(CaptionRun(s));
        }
        IEnumerator CaptionRun(string s)
        {
            captionT.text = s; captionT.color = C.Timber;
            yield return UI.Tween(0.9f, x => { captionT.transform.localScale = Vector3.one * UI.PopIn(Mathf.Min(1, x / 0.5f)); captionT.color = new Color(C.Timber.r, C.Timber.g, C.Timber.b, x < 0.7f ? 1 : 1 - (x - 0.7f) / 0.3f); });
            captionT.text = "";
        }

        void Update()
        {
            if (flash == null) return;
            flashV *= Mathf.Pow(0.0005f, Time.unscaledDeltaTime);
            flash.color = new Color(1, 0.96f, 0.84f, flashV);
        }

        public void Hide(bool h) { if (cg != null) { cg.alpha = h ? 0 : 1; cg.blocksRaycasts = !h; } }
        public void Teardown() { if (root != null) Destroy(root.gameObject); root = null; }

        // ---------------------------------------------------------------- confetti + fireworks (UI-space particles)
        public void Confetti(int n, Color[] pal)
        {
            if (Save.D.rm) return;
            var layer = UI.Full("confetti", UI.root); layer.SetAsLastSibling();
            for (int i = 0; i < n; i++)
            {
                var p = UI.Rect("c", layer, pal[UnityEngine.Random.Range(0, pal.Length)]); p.raycastTarget = false;
                UI.Place(p.rectTransform, new Vector2(0.5f, 0.6f), Vector2.zero, new Vector2(9, 14));
                float a = UnityEngine.Random.Range(0, Mathf.PI * 2), sp = UnityEngine.Random.Range(90f, 270f), spin = UnityEngine.Random.Range(-720f, 720f);
                var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp; var rt = p.rectTransform;
                UI.Run(UI.Tween(1.2f, x => { rt.anchoredPosition = v * x * 1.2f + new Vector2(0, -330f * x * x); rt.localRotation = Quaternion.Euler(0, 0, spin * x); p.color = new Color(p.color.r, p.color.g, p.color.b, 1 - Mathf.Max(0, x - 0.7f) / 0.3f); }));
            }
            Destroy(layer.gameObject, 1.4f);
        }

        static readonly string[] FW = { "#FF1A8C", "#FF2424", "#FF7A00", "#FFC800", "#A8FF00", "#00E85C", "#00E1FF", "#2F5BFF", "#9B30FF", "#FF2EF0" };
        public void Fireworks()
        {
            if (Save.D.rm) return;
            UI.Run(FireworksRun());
        }
        IEnumerator FireworksRun()
        {
            var layer = UI.Full("fireworks", UI.root); layer.SetAsLastSibling();
            Vector2[] at = { new Vector2(0.18f, 0.62f), new Vector2(0.82f, 0.62f), new Vector2(0.5f, 0.8f) };
            for (int i = 0; i < 12; i++)
            {
                var a = at[i % 3];   // BL, BR, TC x4
                a += new Vector2(UnityEngine.Random.Range(-0.08f, 0.08f), UnityEngine.Random.Range(-0.05f, 0.05f));
                UI.Run(Burst(layer, a));
                yield return new WaitForSecondsRealtime(0.15f);
            }
            yield return new WaitForSecondsRealtime(2.7f);
            Destroy(layer.gameObject);
        }
        IEnumerator Burst(RectTransform layer, Vector2 at)
        {
            var f = UI.Rect("flash", layer, Color.white); f.raycastTarget = false; UI.Place(f.rectTransform, at, Vector2.zero, new Vector2(64, 64));
            UI.Run(UI.Tween(0.3f, x => { f.color = new Color(1, 1, 1, 1 - x); f.rectTransform.localScale = Vector3.one * (0.5f + x); }));
            var hues = new Color[4]; for (int k = 0; k < 4; k++) hues[k] = C.Hex(FW[UnityEngine.Random.Range(0, FW.Length)]);
            for (int i = 0; i < 24; i++)
            {
                var c = i < 4 ? Color.white : hues[i % 4];
                var p = UI.Rect("p", layer, c); p.raycastTarget = false; UI.Place(p.rectTransform, at, Vector2.zero, new Vector2(7, 7));
                float a = i / 24f * Mathf.PI * 2 + UnityEngine.Random.Range(-0.1f, 0.1f), sp = UnityEngine.Random.Range(110f, 170f);
                var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp; var rt = p.rectTransform;
                UI.Run(UI.Tween(0.98f, x => { rt.anchoredPosition = v * UI.OutCubic(x) + new Vector2(0, -40 * x * x); p.color = new Color(c.r, c.g, c.b, 1 - x * x); }));
            }
            yield return null;
        }

        // a coin flies from a screen point to a target rect (visual only)
        public void FlyCoin(Vector2 fromScreen, RectTransform to, Action arrive)
        {
            var c = UI.Img("coin", UI.root, "ic-coin"); c.raycastTarget = false; var rt = c.rectTransform; rt.sizeDelta = new Vector2(30, 30);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, fromScreen, null, out var a);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            Vector2 b = UI.root.InverseTransformPoint(to.position);
            var ctrl = (a + b) / 2 + new Vector2(UnityEngine.Random.Range(-80, 80), 120);
            UI.Run(UI.Tween(UnityEngine.Random.Range(0.5f, 0.68f), x => { float e = UI.InOutCubic(x); rt.anchoredPosition = (1 - e) * (1 - e) * a + 2 * (1 - e) * e * ctrl + e * e * b; if (x >= 1) { Destroy(c.gameObject); arrive?.Invoke(); } }));
        }
    }
}
