// Pixel-accurate Hybrid-Casual Gameplay HUD matching Approved Demo v2:
// - Top-Left: Dark-slate rounded-square Pause ("||") button.
// - Top-Center: Always-visible Demolition Progress Bar (dark track, vibrant orange-gold fill, bold % label, bright-green target marker & target %).
// - Top-Right: Sleek dark-slate Coin Pill with gold coin icon & formatted count.
// - Bottom-Center: Compact unified dock ([TNT icon + count] joined with opaque glossy red "BLAST!" button — never translucent brown!).
// - Unlocked boosters tuck cleanly as compact side badges only when unlocked.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class Hud : MonoBehaviour
    {
        public static Hud I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; }

        public RectTransform root;
        RectTransform col;
        UnityEngine.UI.Text tntN, meterPct, coinN, tipT, captionT, targetTxt;
        RectTransform tntCard, meter, meterFill, notch, coinPill, tip, blastR, pauseR, placeHintR, dockR;
        readonly List<GameObject> fxLayers = new List<GameObject>();
        readonly List<Coroutine> fxCoros = new List<Coroutine>();
        UnityEngine.UI.Image meterFillImg, notchImg, flash, vignette, blastImg, blastGlowImg;
        RectTransform blastGlowR;
        UnityEngine.UI.Text countT;   // U-61a: web #count (3-2-1)
        RectTransform ffR;            // U-61a: web #ff (fast-forward badge)
        Color baseVignette, vignetteTarget;
        UnityEngine.UI.Button blastBtn;
        public readonly Dictionary<string, UnityEngine.UI.Button> chips = new Dictionary<string, UnityEngine.UI.Button>();
        readonly Dictionary<string, UnityEngine.UI.Text> chipBadge = new Dictionary<string, UnityEngine.UI.Text>();
        readonly Dictionary<string, UnityEngine.UI.Image> chipBadgeBg = new Dictionary<string, UnityEngine.UI.Image>();
        float flashV, targetPct = Config.PASS;
        float meterTargetPct, meterShownPct;
        bool meterWasPast, blastArmedVisual, blastPopActive;
        CanvasGroup cg;
        public Action onBlast, onPause, onChipTap;
        public Action<string> onChip;

        void Awake() { I = this; }

        public float TopInsetCss { get { return 102f + UI.TopSafeCss; } }
        public float BotInsetCss { get { return 94f + UI.BotSafeCss; } }

        public void Build(LevelData L, int levelIdx)
        {
            ClearFx();
            if (root != null) Destroy(root.gameObject);
            chips.Clear();
            chipBadge.Clear();
            chipBadgeBg.Clear();
            meterTargetPct = 0f;
            meterShownPct = 0f;
            meterWasPast = false;
            blastArmedVisual = false;
            blastPopActive = false;
            targetPct = (L != null && L.target > 0.1f) ? L.target : Config.PASS;

            root = UI.Full("hud", UI.root);
            cg = root.gameObject.AddComponent<CanvasGroup>();

            // Full-screen screen-effect overlays (non-blocking)
            flash = UI.Rect("flash", root, C.Hex("#FFF6D6"));
            UI.Stretch(flash.rectTransform);
            flash.raycastTarget = false;
            flash.color = new Color(1, 0.96f, 0.84f, 0);

            bool isBoss = L != null && L.boss;
            bool isHard = L != null && L.hard && !isBoss;
            baseVignette = isBoss
                ? new Color(C.Boss.r, C.Boss.g, C.Boss.b, 0.24f)
                : isHard
                    ? new Color(C.Hard.r, C.Hard.g, C.Hard.b, 0.28f)
                    : new Color(0.05f, 0.03f, 0.1f, 0f);
            vignetteTarget = baseVignette;
            vignette = UI.Img("vignette", root, null, baseVignette);
            UI.Stretch(vignette.rectTransform);
            vignette.raycastTarget = false;
            vignette.sprite = Sprite.Create(VigTex(), new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));

            col = UI.SafeColumn("col", root, 520f);

            // ---------------- TOP BAND (Matches Approved Demo v2!) ----------------
            var band = UI.Node("top", col);
            band.anchorMin = new Vector2(0, 1);
            band.anchorMax = new Vector2(1, 1);
            band.pivot = new Vector2(0.5f, 1);
            band.anchoredPosition = Vector2.zero;
            band.sizeDelta = new Vector2(0, 150);

            // ---------------- TOP BAR: Compact single centerline (y = -36) freeing open sky above roof (U-73) ----------------
            var pBg = UI.Img("pause", band, "ui-btn-sq-navy");
            pauseR = pBg.rectTransform;
            UI.Place(pauseR, new Vector2(0, 1), new Vector2(14, -36), new Vector2(44, 44), new Vector2(0, 0.5f));
            var pb = pBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            pb.navigation = new Navigation { mode = Navigation.Mode.None };
            pb.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onPause?.Invoke(); });
            var pIc = UI.Img("ic", pauseR, "ui-ic-white-pause");
            pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
            UI.Stretch(pIc.rectTransform, 10f, 10f, 10f, 10f);

            var cBg = UI.Img("coinPill", band, "ui-pill-hud-dark");
            coinPill = cBg.rectTransform;
            UI.Place(coinPill, new Vector2(1, 1), new Vector2(-14, -36), new Vector2(102, 40), new Vector2(1, 0.5f));
            var cIc = UI.Img("ic", coinPill, "ic-coin-gold");
            cIc.type = UnityEngine.UI.Image.Type.Simple; cIc.preserveAspect = true; cIc.raycastTarget = false;
            UI.Place(cIc.rectTransform, new Vector2(0, 0.5f), new Vector2(7, 0), new Vector2(26, 26), new Vector2(0, 0.5f));
            coinN = UI.Txt("n", coinPill, Save.D.coins.ToString("N0"), 17, Color.white, true, TextAnchor.MiddleCenter);
            coinN.font = UI.bodyBold;
            UI.Stretch(coinN.rectTransform, 32f, 2f, 10f, 2f);

            string lvSpr = isBoss ? "ui-pill-hud-boss" : isHard ? "ui-pill-hud-hard" : "ui-pill-hud-dark";
            string lvText = isBoss ? "BOSS · LV " + (levelIdx + 1) : isHard ? "HARD · LV " + (levelIdx + 1) : "LEVEL " + (levelIdx + 1);
            float lvW = (isBoss || isHard) ? 122f : 104f;
            var lvBg = UI.Img("lvTagBg", band, lvSpr);
            UI.Place(lvBg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(lvW, 28), new Vector2(0.5f, 0.5f));
            Color? lvOl = isBoss ? C.BossOl : isHard ? C.HardOl : (Color?)null;
            var lvLbl = UI.Txt("lvTag", lvBg.transform, lvText, 14, Color.white, true, TextAnchor.MiddleCenter, lvOl, lvOl.HasValue ? 2.4f : 0f);
            lvLbl.font = UI.bodyBold;
            UI.Stretch(lvLbl.rectTransform, 8f, 1f, 8f, 1f);

            // Top-Center: Always-visible Progress Bar tucked high (y = -66) with crisp green target notch & 85% tag
            meter = UI.Node("meter", band);
            UI.Place(meter, new Vector2(0.5f, 1), new Vector2(0, -66), new Vector2(244, 26), new Vector2(0.5f, 1));
            var track = UI.Img("track", meter, "ui-bar-track-dark");
            UI.Stretch(track.rectTransform);
            meterFillImg = UI.Img("fill", meter, "ui-bar-fill-white", C.Hex("#FF8A1E"));
            meterFill = meterFillImg.rectTransform;
            meterFill.anchorMin = new Vector2(0, 0);
            meterFill.anchorMax = new Vector2(0, 1);
            meterFill.pivot = new Vector2(0, 0.5f);
            meterFill.offsetMin = new Vector2(4, 4);
            meterFill.offsetMax = new Vector2(4, -4);

            notchImg = UI.Img("notch", meter, "ui-notch-green");
            notchImg.type = UnityEngine.UI.Image.Type.Simple;
            notch = notchImg.rectTransform;
            notch.anchorMin = notch.anchorMax = new Vector2(targetPct, 0.5f);
            notch.sizeDelta = new Vector2(9, 32);

            var tTag = UI.Img("targetTag", notch, "ui-pill-dark-trans");
            tTag.raycastTarget = false;
            UI.Place(tTag.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -3), new Vector2(38, 17), new Vector2(0.5f, 1));
            targetTxt = UI.Txt("targetLbl", tTag.transform, Mathf.RoundToInt(targetPct * 100) + "%", 11, C.Hex("#5BFF7A"), true, TextAnchor.MiddleCenter);
            targetTxt.font = UI.bodyBold;
            UI.Stretch(targetTxt.rectTransform, 2f, 1f, 2f, 1f);

            meterPct = UI.Txt("pct", meter, "0%", 15, Color.white, true, TextAnchor.MiddleCenter);
            meterPct.font = UI.bodyBold;
            var mpSh = meterPct.gameObject.AddComponent<Shadow>();
            mpSh.effectColor = new Color(0.04f, 0.08f, 0.22f, 0.85f); mpSh.effectDistance = new Vector2(0, -1.5f);
            UI.Stretch(meterPct.rectTransform);
            meter.gameObject.SetActive(true);

            // Compact lesson tip pill cleanly below 85% tag (y=-123 gives 8 CSS px gap below 85% bottom y=-115 — U-77a)
            var bub = UI.Img("tip", band, "ui-tip-warm");
            bub.raycastTarget = false;
            tip = bub.rectTransform;
            UI.Place(tip, new Vector2(0.5f, 1), new Vector2(0, -123), new Vector2(286, 38), new Vector2(0.5f, 1));
            tipT = UI.Txt("t", tip, "", 13, C.Hex("#4B2D06"), true, TextAnchor.MiddleCenter);
            tipT.font = UI.bodyBold;
            tipT.resizeTextForBestFit = true; tipT.resizeTextMinSize = 11; tipT.resizeTextMaxSize = 14;
            UI.Stretch(tipT.rectTransform, 14f, 4f, 14f, 4f);
            tip.gameObject.SetActive(false);

            // ---------------- BOTTOM DOCK ([TNT N] [BLAST!]) + Compact Right-Side Booster Thumb Rail (U-73 / U-77a) ----------------
            var bot = UI.Node("bottom", col);
            bot.anchorMin = new Vector2(0, 0);
            bot.anchorMax = new Vector2(1, 0);
            bot.pivot = new Vector2(0.5f, 0);
            bot.anchoredPosition = Vector2.zero;
            bot.sizeDelta = new Vector2(0, 260);

            // Concentric rounded-rect bottom dock tucked low (y=20, h=60 frees maximum open center playfield!)
            var dock = UI.Img("dock", bot, "ui-dock-gameplay");
            dockR = dock.rectTransform;
            UI.Place(dockR, new Vector2(0.5f, 0), new Vector2(0, 20f), new Vector2(272f, 60f), new Vector2(0.5f, 0));

            var hintPill = UI.Img("placeHint", bot, "ui-pill-dark-trans", new Color(1f, 1f, 1f, 0.88f));
            hintPill.raycastTarget = false;
            placeHintR = hintPill.rectTransform;
            UI.Place(placeHintR, new Vector2(0.5f, 0), new Vector2(0, 86f), new Vector2(188f, 22f), new Vector2(0.5f, 0));
            var hintTxt = UI.Txt("t", placeHintR, "Tap building to place TNT", 11, Color.white, true, TextAnchor.MiddleCenter);
            hintTxt.font = UI.bodyBold; UI.Stretch(hintTxt.rectTransform, 10f, 1f, 10f, 1f);

            // Subtle recessed dark-navy pocket for [TNT N] on left of dock
            lastTnt = -1;
            var tPocket = UI.Img("tnt", dock.transform, "ui-bar-track-dark");
            tntCard = tPocket.rectTransform;
            UI.Place(tntCard, new Vector2(0, 0.5f), new Vector2(6f, 0), new Vector2(82f, 48f), new Vector2(0, 0.5f));
            var tIc = UI.Img("ic", tntCard, "ic-boosts");
            tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
            UI.Place(tIc.rectTransform, new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(30, 30), new Vector2(0, 0.5f));
            tntN = UI.Txt("n", tntCard, "0", 21, Color.white, true, TextAnchor.MiddleCenter);
            tntN.font = UI.bodyBold;
            UI.Place(tntN.rectTransform, new Vector2(1, 0.5f), new Vector2(-5, 0), new Vector2(38, 38), new Vector2(1, 0.5f));

            // Warm outer breathing halo behind BLAST! button (active only when armed & !ReduceMotion — U-73 / U-77a)
            blastGlowImg = UI.Img("blastGlow", dock.transform, "ui-glow-red-soft", new Color(1f, 0.90f, 0.55f, 0f));
            blastGlowImg.type = UnityEngine.UI.Image.Type.Simple;
            blastGlowImg.raycastTarget = false;
            blastGlowR = blastGlowImg.rectTransform;
            UI.Place(blastGlowR, new Vector2(1, 0.5f), new Vector2(4f, 0), new Vector2(194f, 74f), new Vector2(1, 0.5f));
            blastGlowR.gameObject.SetActive(false);

            blastBtn = UI.Btn("blast", dock.transform, "ui-btn-red-rect", "BLAST!", 22, () => onBlast?.Invoke(), Color.white, C.Hex("#6B0E0A"));
            var bLbl = blastBtn.GetComponentInChildren<UnityEngine.UI.Text>();
            if (bLbl != null) { bLbl.font = UI.bodyBold; UI.Stretch(bLbl.rectTransform, 8f, 7f, 8f, 4f); }
            blastR = (RectTransform)blastBtn.transform;
            blastImg = blastBtn.targetGraphic as UnityEngine.UI.Image;
            UI.Place(blastR, new Vector2(1, 0.5f), new Vector2(-6f, 0), new Vector2(170f, 48f), new Vector2(1, 0.5f));
            var cb = blastBtn.colors;
            cb.disabledColor = Color.white;
            blastBtn.colors = cb;

            // Compact right-side booster thumb rail tucked cleanly against outer edge so buildings stay unobstructed (U-73)
            float bs = 44f, bGap = 8f, rX = -10f, rY = 98f;
            int bi = 0;
            foreach (var b in Boosters.All)
            {
                if (!Boosters.Unlocked(b.key)) continue;
                Chip(bot, b.key, new Vector2(1, 0), new Vector2(rX, rY + bi * (bs + bGap)), bs);
                bi++;
            }

            // U-61a (web #ff, fastForward / ffOff): a dark pill with the fast-forward mark while the fall plays 3x,
            // at the right edge just over the booster rail (web: right, above the bottom bar). Logic only: Gemini owns the look.
            var ffBg = UI.Img("ff", bot, "ui-pill-dark-trans");
            ffBg.raycastTarget = false;
            ffR = ffBg.rectTransform;
            UI.Place(ffR, new Vector2(1, 0), new Vector2(rX, rY + bi * (bs + bGap)), new Vector2(52f, 30f), new Vector2(1, 0));
            for (int k = 0; k < 2; k++)
            {
                var tri = UI.Img("tri" + k, ffR, "ui-ic-white-playtri");
                tri.type = UnityEngine.UI.Image.Type.Simple; tri.preserveAspect = true; tri.raycastTarget = false;
                UI.Place(tri.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(k == 0 ? -7f : 7f, 0), new Vector2(16f, 16f), new Vector2(0.5f, 0.5f));
            }
            ffR.gameObject.SetActive(false);

            // U-61a (web #count, jCount with the uilayout HUD): the 3-2-1 digit stands in the left gutter under the pause
            // button (off the meter, its tag and the building), ~50 px, white with the ink outline
            countT = UI.Txt("count", band, "", 50, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4f);
            countT.raycastTarget = false;
            countT.horizontalOverflow = HorizontalWrapMode.Overflow; countT.verticalOverflow = VerticalWrapMode.Overflow;
            UI.Place(countT.rectTransform, new Vector2(0, 1), new Vector2(36f, -66f), new Vector2(61f, 58f), new Vector2(0.5f, 1));

            captionT = UI.Txt("caption", col, "", 66, C.Timber, true, TextAnchor.MiddleCenter, C.Ink, 7.5f);
            UI.Place(captionT.rectTransform, new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(368, 92));
        }

        static Texture2D VigTex()
        {
            var t = new Texture2D(64, 64);
            var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 45f;
                    px[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01((d - 0.45f) / 0.55f));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        void Chip(RectTransform parent, string key, Vector2 anchor, Vector2 pos, float bs)
        {
            var def = Boosters.Get(key);
            // Glossy sky-blue rounded square matching Home buttons so dark icons pop cleanly!
            var frame = UI.Img("chip_" + key, parent, "ui-sq-blue");
            var r = frame.rectTransform;
            UI.Place(r, anchor, pos, new Vector2(bs, bs), anchor);
            var b = frame.gameObject.AddComponent<UnityEngine.UI.Button>();
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onChip?.Invoke(key); });

            var ic = UI.Img("ic", r, def.icon);
            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
            UI.Stretch(ic.rectTransform, 6f, 6f, 6f, 6f);

            int stock = Boosters.Stock(key);
            // Semantic inventory badge: sleek dark-navy stock badge at bottom-right (bright green "+" ONLY when stock == 0!)
            var badge = UI.Img("badge", r, stock > 0 ? "ui-badge-stock-navy" : "ui-badge-stock-green");
            badge.type = UnityEngine.UI.Image.Type.Simple; badge.preserveAspect = true; badge.raycastTarget = false;
            UI.Place(badge.rectTransform, new Vector2(1, 0), new Vector2(4, -4), new Vector2(22, 22), new Vector2(1, 0));
            var bt = UI.Txt("n", badge.transform, stock > 0 ? stock.ToString() : "+", 12, Color.white, true, TextAnchor.MiddleCenter);
            bt.font = UI.bodyBold;
            UI.Stretch(bt.rectTransform);
            chips[key] = b;
            chipBadge[key] = bt;
            chipBadgeBg[key] = badge;
        }

        public void ChipState(string key, int n, bool live)
        {
            if (!chipBadge.TryGetValue(key, out var t) || !Boosters.Unlocked(key)) return;
            t.text = n > 0 ? n.ToString() : "+";
            if (chipBadgeBg.TryGetValue(key, out var bg) && bg != null)
                bg.sprite = UI.S(n > 0 ? "ui-badge-stock-navy" : "ui-badge-stock-green");
        }

        public void Wiggle(string key)
        {
            if (chips.TryGetValue(key, out var b) && b != null)
                UI.Run(UI.Tween(0.35f, x => { if (b != null) b.transform.localRotation = Quaternion.Euler(0, 0, 12f * Mathf.Sin(x * Mathf.PI * 4) * (1 - x)); }));
        }

        int lastTnt = -1;
        public void SetTnt(int n)
        {
            if (tntN == null) return;
            tntN.text = n.ToString();
            if (lastTnt >= 0 && n != lastTnt) UI.Bump(tntCard, 1.16f);
            lastTnt = n;
        }

        public void ShowBlast(bool visible, bool armed)
        {
            if (blastR == null) return;
            blastR.gameObject.SetActive(visible);
            blastArmedVisual = visible && armed;
            if (!blastArmedVisual && !blastPopActive)
            {
                blastR.localScale = Vector3.one;
                if (blastImg != null) blastImg.color = Color.white;
            }
            if (blastGlowR != null) blastGlowR.gameObject.SetActive(blastArmedVisual && !Save.D.rm);
            if (dockR != null) dockR.sizeDelta = new Vector2(visible ? 272f : 94f, 60f);
            blastBtn.interactable = armed;
            if (placeHintR != null) placeHintR.gameObject.SetActive(visible && !armed);
            if (blastImg != null) blastImg.sprite = UI.S(armed ? "ui-btn-red-rect" : "ui-btn-red-dim");
            var lbl = blastBtn.GetComponentInChildren<UnityEngine.UI.Text>();
            if (lbl != null)
            {
                lbl.text = armed ? "BLAST!" : "BLAST";
                lbl.color = armed ? Color.white : new Color(1f, 1f, 1f, 0.68f);
            }
            var co = blastBtn.GetComponentInChildren<CartoonOutline>();
            if (co != null) co.outlineColor = armed ? C.Hex("#6B0E0A") : new Color(0.14f, 0.18f, 0.26f, 0.55f);
        }

        public RectTransform BlastRect { get { return blastR; } }
        public RectTransform PauseRect { get { return pauseR; } }

        public void PopBlast() { UI.Run(PopGlow()); }
        IEnumerator PopGlow()
        {
            blastPopActive = true;
            var r = blastR;
            var img = blastImg;
            yield return UI.Tween(0.45f, x => { if (r != null) r.localScale = Vector3.one * (x < 0.6f ? Mathf.Lerp(0.4f, 1.15f, x / 0.6f) : Mathf.Lerp(1.15f, 1f, (x - 0.6f) / 0.4f)); });
            for (int i = 0; i < 3; i++)
            {
                if (img == null) { blastPopActive = false; yield break; }
                yield return UI.Tween(0.5f, x => { if (img != null) img.color = Color.Lerp(Color.white, C.Gold, Mathf.Sin(x * Mathf.PI)); });
            }
            blastPopActive = false;
        }
        public void GlowBlast()
        {
            var img = blastImg;
            if (img != null) UI.Run(UI.Tween(0.5f, x => { if (img != null) img.color = Color.Lerp(Color.white, C.Gold, Mathf.Sin(x * Mathf.PI)); }));
        }

        public void Meter(float pct, bool show)
        {
            if (meter == null) return;
            // Always keep progress bar visible in gameplay (matching Demo v2!)
            meter.gameObject.SetActive(true);
            meterTargetPct = Mathf.Clamp01(pct);
            if (Mathf.Abs(meterTargetPct - meterShownPct) < 0.002f) meterShownPct = meterTargetPct;
            ApplyMeterVisual(meterShownPct);
        }

        void ApplyMeterVisual(float pct)
        {
            float w = meter.rect.width - 8f;
            if (w < 1f) w = 228f;
            meterFill.sizeDelta = new Vector2(Mathf.Max(0, w * Mathf.Clamp01(pct)), meterFill.sizeDelta.y);
            bool past = pct >= targetPct;
            meterFillImg.color = past ? C.Hex("#3AE868") : Color.Lerp(C.Hex("#FF6A1A"), C.Hex("#FFC82E"), Mathf.Clamp01(pct / Mathf.Max(0.1f, targetPct)));
            meterPct.text = Mathf.FloorToInt(pct * 100) + "%";
            if (past && !meterWasPast) { meterWasPast = true; UI.Bump(meter, 1.14f, 0.22f); }
        }

        public void Coins(int n, bool show)
        {
            if (coinPill != null) coinPill.gameObject.SetActive(true);
            if (coinN != null) coinN.text = n.ToString("N0");
        }
        public void CoinBump() { UI.Bump(coinPill, 1.15f, 0.18f); }
        public RectTransform CoinPill { get { return coinPill; } }

        public void Tip(string s)
        {
            if (tip == null) return;
            if (string.IsNullOrEmpty(s)) { tip.gameObject.SetActive(false); return; }
            tipT.text = s;
            tip.gameObject.SetActive(true);
        }

        // U-61a: the BLAST countdown digit (3, 2, 1; 0 clears). Each digit punches 1.3 -> 1 in 120 ms (not under Reduce motion).
        public void CountDigit(int n)
        {
            if (countT == null) return;
            countT.text = n > 0 ? n.ToString() : "";
            var t = countT.transform;
            t.localScale = Vector3.one;
            if (n > 0 && !Save.D.rm)
                UI.Run(UI.Tween(0.12f, x => { if (t != null) t.localScale = Vector3.one * Mathf.Lerp(1.3f, 1f, 1f - (1f - x) * (1f - x)); }));
        }

        // U-61a: the fast-forward badge, on while the rest of the fall plays 3x after the stamp
        public void FastBadge(bool on) { if (ffR != null) ffR.gameObject.SetActive(on); }

        public void Flash(float a) { flashV = Mathf.Max(flashV, Mathf.Min(Save.D.rm ? 0.10f : 0.22f, a)); }
        public void Vignette(bool on) { vignetteTarget = on ? new Color(0.05f, 0.03f, 0.1f, 0.50f) : baseVignette; }

        public void Caption(string s) { if (captionT != null) UI.Run(CaptionRun(s)); }
        IEnumerator CaptionRun(string s)
        {
            var ct = captionT;
            if (ct == null) yield break;
            ct.text = s; ct.color = C.Timber;
            yield return UI.Tween(0.95f, x =>
            {
                if (ct == null) return;
                float p = UI.PopIn(Mathf.Min(1f, x / 0.46f));
                ct.transform.localScale = Vector3.one * p;
                ct.transform.localRotation = Quaternion.Euler(0, 0, Save.D.rm ? 0f : -2.6f * (1f - x));
                ct.color = new Color(C.Timber.r, C.Timber.g, C.Timber.b, x < 0.72f ? 1f : 1f - (x - 0.72f) / 0.28f);
            });
            if (ct != null) { ct.text = ""; ct.transform.localRotation = Quaternion.identity; }
        }

        void Update()
        {
            if (flash != null) { flashV *= Mathf.Pow(0.006f, Time.unscaledDeltaTime); flash.color = new Color(1, 0.96f, 0.84f, flashV); }
            if (vignette != null) vignette.color = Color.Lerp(vignette.color, vignetteTarget, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
            if (meter != null && meter.gameObject.activeSelf && Mathf.Abs(meterTargetPct - meterShownPct) > 0.0005f)
            {
                meterShownPct = Mathf.Lerp(meterShownPct, meterTargetPct, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
                ApplyMeterVisual(meterShownPct);
            }
            // U-61 / U-73 / U-77a: inviting heartbeat scale + pulsing outer warm halo on armed BLAST! button (respects Reduce motion)
            if (blastArmedVisual && !blastPopActive && blastR != null && blastR.gameObject.activeInHierarchy)
            {
                if (Save.D.rm)
                {
                    blastR.localScale = Vector3.one;
                    if (blastImg != null) blastImg.color = Color.white;
                    if (blastGlowR != null && blastGlowR.gameObject.activeSelf) blastGlowR.gameObject.SetActive(false);
                }
                else
                {
                    float w = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5.4f);
                    blastR.localScale = Vector3.one * (1f + 0.040f * (w * 2f - 1f));
                    if (blastImg != null) blastImg.color = Color.Lerp(Color.white, new Color(1f, 0.94f, 0.78f, 1f), w);
                    if (blastGlowR != null && blastGlowImg != null)
                    {
                        if (!blastGlowR.gameObject.activeSelf) blastGlowR.gameObject.SetActive(true);
                        blastGlowR.localScale = Vector3.one * (1.0f + 0.08f * w);
                        blastGlowImg.color = new Color(1f, 0.90f, 0.56f, Mathf.Lerp(0.28f, 0.86f, w));
                    }
                }
            }
            else if (blastGlowR != null && blastGlowR.gameObject.activeSelf)
            {
                blastGlowR.gameObject.SetActive(false);
            }
        }

        public void Hide(bool h) { if (cg != null) { cg.alpha = h ? 0 : 1; cg.blocksRaycasts = !h; } }
        public void ClearFx()
        {
            for (int i = 0; i < fxCoros.Count; i++) UI.Stop(fxCoros[i]);
            fxCoros.Clear();
            for (int i = 0; i < fxLayers.Count; i++)
                if (fxLayers[i] != null) Destroy(fxLayers[i]);
            fxLayers.Clear();
        }
        public void Teardown() { ClearFx(); if (root != null) Destroy(root.gameObject); root = null; }

        public void Confetti(int n, Color[] pal)
        {
            if (Save.D.rm) return;
            var layer = UI.Full("confetti", UI.root); layer.SetAsLastSibling();
            fxLayers.Add(layer.gameObject);
            for (int i = 0; i < n; i++)
            {
                var p = UI.Rect("c", layer, pal[UnityEngine.Random.Range(0, pal.Length)]); p.raycastTarget = false;
                UI.Place(p.rectTransform, new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(10, 18));
                float a = UnityEngine.Random.Range(0, Mathf.PI * 2), sp = UnityEngine.Random.Range(95f, 290f), spin = UnityEngine.Random.Range(-720f, 720f);
                var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp; var rt = p.rectTransform;
                UI.Run(UI.Tween(1.4f, x =>
                {
                    if (rt == null || p == null) return;
                    rt.anchoredPosition = v * x * 1.15f + new Vector2(0, -310f * x * x);
                    rt.localRotation = Quaternion.Euler(0, 0, spin * x);
                    p.color = new Color(p.color.r, p.color.g, p.color.b, 1 - Mathf.Max(0, x - 0.7f) / 0.3f);
                }));
            }
            Destroy(layer.gameObject, 1.6f);
        }

        static readonly string[] FW = { "#FF1A8C", "#FF2424", "#FF7A00", "#FFC800", "#A8FF00", "#00E85C", "#00E1FF", "#2F5BFF", "#9B30FF", "#FF2EF0" };
        public void Fireworks() { if (!Save.D.rm) { var c = UI.Run(FireworksRun()); if (c != null) fxCoros.Add(c); } }

        IEnumerator FireworksRun()
        {
            var layer = UI.Full("fireworks", UI.root); layer.SetAsLastSibling();
            fxLayers.Add(layer.gameObject);
            Vector2[] at = { new Vector2(0.22f, 0.76f), new Vector2(0.78f, 0.76f), new Vector2(0.5f, 0.84f) };
            for (int i = 0; i < 10; i++)
            {
                if (layer == null) yield break;
                var a = at[i % 3] + new Vector2(UnityEngine.Random.Range(-0.08f, 0.08f), UnityEngine.Random.Range(-0.05f, 0.05f));
                UI.Run(Burst(layer, a));
                yield return new WaitForSecondsRealtime(0.15f);
            }
            yield return new WaitForSecondsRealtime(2.4f);
            if (layer != null) Destroy(layer.gameObject);
        }

        IEnumerator Burst(RectTransform layer, Vector2 at)
        {
            if (layer == null) yield break;
            Color col = C.Hex(FW[UnityEngine.Random.Range(0, FW.Length)]);
            for (int i = 0; i < 12; i++)
            {
                if (layer == null) yield break;
                var p = UI.Rect("f", layer, col); p.raycastTarget = false;
                UI.Place(p.rectTransform, at, Vector2.zero, new Vector2(7, 7));
                float a = i / 12f * Mathf.PI * 2 + UnityEngine.Random.Range(-0.15f, 0.15f), sp = UnityEngine.Random.Range(50f, 110f);
                var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp; var rt = p.rectTransform;
                UI.Run(UI.Tween(0.75f, x =>
                {
                    if (rt == null || p == null) return;
                    rt.anchoredPosition = v * x + new Vector2(0, -110f * x * x);
                    rt.localScale = Vector3.one * (1f - x * 0.6f);
                    p.color = new Color(col.r, col.g, col.b, 1 - x);
                }));
            }
            yield break;
        }

        public void FlyCoin(Vector2 screenFrom, RectTransform target, Action onHit)
        {
            if (target == null) { onHit?.Invoke(); return; }
            var c = UI.Img("fly", UI.root, "ic-coin-gold");
            c.type = UnityEngine.UI.Image.Type.Simple; c.preserveAspect = true; c.raycastTarget = false;
            c.rectTransform.sizeDelta = new Vector2(30, 30);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, screenFrom, null, out var p0);
            var wTo = target.TransformPoint(target.rect.center);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, RectTransformUtility.WorldToScreenPoint(null, wTo), null, out var p1);
            var mid = (p0 + p1) * 0.5f + new Vector2(UnityEngine.Random.Range(-40f, 40f), 60f);
            UI.Run(FlyRun(c, p0, mid, p1, onHit));
        }

        IEnumerator FlyRun(UnityEngine.UI.Image c, Vector2 a, Vector2 b, Vector2 d, Action onHit)
        {
            yield return UI.Tween(0.42f, x =>
            {
                if (c == null) return;
                float u = 1 - x;
                c.rectTransform.anchoredPosition = u * u * a + 2 * u * x * b + x * x * d;
                c.transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, x);
            });
            if (c != null) Destroy(c.gameObject);
            onHit?.Invoke();
        }
    }

    public class ResponsiveBlastWidth : MonoBehaviour
    {
        public float sideReserve = 160f, minWidth = 176f, maxWidth = 250f;
        void LateUpdate()
        {
            var r = (RectTransform)transform;
            var p = r.parent as RectTransform;
            if (p == null || p.rect.width < 1f) return;
            float w = Mathf.Clamp(p.rect.width - sideReserve, minWidth, maxWidth);
            if (Mathf.Abs(r.sizeDelta.x - w) > 0.5f)
                r.sizeDelta = new Vector2(w, r.sizeDelta.y);
        }
    }
}
