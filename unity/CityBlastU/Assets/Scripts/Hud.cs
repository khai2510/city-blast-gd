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
        UnityEngine.UI.Text tntN, meterPct, coinN, tipT, captionT, boostCaptionT, targetTxt, placeHintT;
        CanvasGroup boostCaptionCg;
        Coroutine boostCaptionCo, captionCo, tntPulseCo;
        UnityEngine.UI.Text activeBoostPop;
        int activeBoostPopTotal;
        Coroutine activeBoostPopCo;
        RectTransform tntCard, tntIconR, meter, meterFill, notch, coinPill, tip, blastR, pauseR, placeHintR, dockR;
        UISheenSweep blastSheen;
        static readonly int PropTntXraySuppress = Shader.PropertyToID("_TntXraySuppress");
        bool xraySuppressed;
        readonly Dictionary<string, int> chipPrevStock = new Dictionary<string, int>();
        readonly List<GameObject> fxLayers = new List<GameObject>();
        readonly List<Coroutine> fxCoros = new List<Coroutine>();
        static Texture2D cachedVigTex;
        static Sprite cachedVigSprite;
        UnityEngine.UI.Image meterFillImg, notchImg, flash, vignette, blastImg, blastGlowImg;
        RectTransform blastGlowR;
        UnityEngine.UI.Text countT;   // U-61a / U-136: web #count (3-2-1)
        public int LastTntLeft { get; private set; }   // U-136(5): read-only remaining TNT for Win praise pill
        RectTransform ffR;            // U-61a: web #ff (fast-forward badge)
        // U-61b: web #hardBan (Hard / Boss banner at the level start), #feelRules .k (the protected-building chip by the
        // meter on Hard / Boss levels), .shield (a damage % tag over each hit protected building), #bRet (the Ball reticle)
        RectTransform banR, keepR, retR, retBadgeR, tagLayer, streakChipR;
        CanvasGroup banCg;
        Coroutine banCo;
        UnityEngine.UI.Image keepBg, keepRing, keepIc, retRing;
        UnityEngine.UI.Text keepN, retN, streakChipT;
        readonly List<UnityEngine.UI.Image> retLines = new List<UnityEngine.UI.Image>();
        readonly List<RectTransform> keepTags = new List<RectTransform>();
        readonly List<RectTransform> tntTags = new List<RectTransform>();   // U-135(6)
        readonly List<UnityEngine.UI.Image> tntTagBg = new List<UnityEngine.UI.Image>();   // U-181(2)
        readonly List<UnityEngine.UI.Text> tntTagT = new List<UnityEngine.UI.Text>();
        readonly List<int> tntTagN = new List<int>();
        readonly List<Vector2> tntTagRaw = new List<Vector2>();            // U-246(1): raw corner in tagLayer space
        readonly List<Vector2> tntTagPrevRaw = new List<Vector2>();        // U-246(1): previous frame raw corner for lag-free orbit tracking
        readonly List<Vector2> tntTagPlaced = new List<Vector2>();         // U-246(1): resolved non-overlapping anchoredPosition
        readonly List<bool> tntTagHasPlaced = new List<bool>();
        readonly List<bool> tntTagActive = new List<bool>();
        readonly List<int> tntTagTouch = new List<int>();                  // U-246(1): recency sequence so last-tapped badge stays on top
        readonly List<int> tntActiveOrder = new List<int>(16);
        readonly List<int> tntActiveSorted = new List<int>(16);
        readonly List<Vector2> tntSolveCenter = new List<Vector2>(16);
        int tntTouchSeq;
        readonly List<UnityEngine.UI.Text> keepTagN = new List<UnityEngine.UI.Text>();
        readonly List<UnityEngine.UI.Image> keepTagBg = new List<UnityEngine.UI.Image>();
        readonly List<UnityEngine.UI.Image> keepTagCore = new List<UnityEngine.UI.Image>();   // U-183(1)
        readonly List<UnityEngine.UI.Image> keepTagIc = new List<UnityEngine.UI.Image>();
        readonly List<CanvasGroup> keepTagCg = new List<CanvasGroup>();   // U-267(b)
        readonly List<int> keepTagPct = new List<int>();   // U-183(1)
        readonly List<Vector3> keepRoofWorlds = new List<Vector3>(4);   // U-183(1)
        CityBackdrop cityBackdrop;
        Color keepRingCol;
        string keepTxt;
        float keepMaxDefault = 0.05f;
        int keepToneNow = -1;
        bool retBadNow;
        float retShakeT = -1f;
        Vector2 retPos;
        Color baseVignette, vignetteTarget;
        UnityEngine.UI.Button blastBtn;
        public readonly Dictionary<string, UnityEngine.UI.Button> chips = new Dictionary<string, UnityEngine.UI.Button>();
        readonly Dictionary<string, UnityEngine.UI.Text> chipBadge = new Dictionary<string, UnityEngine.UI.Text>();
        readonly Dictionary<string, UnityEngine.UI.Image> chipBadgeBg = new Dictionary<string, UnityEngine.UI.Image>();
        readonly Dictionary<string, UnityEngine.UI.Image> chipFrame = new Dictionary<string, UnityEngine.UI.Image>();
        readonly Dictionary<string, UnityEngine.UI.Image> chipGlow = new Dictionary<string, UnityEngine.UI.Image>();
        readonly HashSet<string> chipLive = new HashSet<string>();
        float flashV, targetPct = Config.PASS;
        float meterTargetPct, meterShownPct, meterBumpT = -9f, boosterDeltaT = -9f;
        int boosterDeltaRefPct;
        bool meterWasPast, blastVisibleVisual, blastArmedVisual, blastPopActive;
        Game activeGame;
        CanvasGroup cg;
        public Action onBlast, onPause, onChipTap;
        public Action<string> onChip;

        void Awake() { I = this; }

        public float TopInsetCss
        {
            get
            {
                float colTop = UI.TopSafeCss;
                if (col != null && UI.root != null && UI.root.rect.height > 1f)
                    colTop = Mathf.Max(colTop, (1f - col.anchorMax.y) * UI.root.rect.height);
                return 102f + colTop;
            }
        }
        public float BotInsetCss
        {
            get
            {
                float colBot = UI.BotSafeCss;
                if (col != null && UI.root != null && UI.root.rect.height > 1f)
                    colBot = Mathf.Max(colBot, col.anchorMin.y * UI.root.rect.height);
                return 94f + colBot;
            }
        }
        // U-183(2): exact y offset (in UI.root logical units from top) cleanly below the 85% target pill (bottom y=-115 inside col),
        // reading col.anchorMax.y directly so it stays aligned under both real Screen.safeArea and SafeColumnFitter overrides.
        public float ToastTopCss
        {
            get
            {
                float colTop = UI.TopSafeCss;
                if (col != null && UI.root != null && UI.root.rect.height > 1f)
                    colTop = Mathf.Max(colTop, (1f - col.anchorMax.y) * UI.root.rect.height);
                return colTop + 124f;
            }
        }
        public bool Visible { get { return root != null && root.gameObject.activeInHierarchy && (cg == null || cg.alpha > 0.5f); } }
        public bool NetArmedVisual { get { return chipLive.Contains("net"); } }

        public void Build(LevelData L, int levelIdx)
        {
            ClearFx();
            if (root != null) Destroy(root.gameObject);
            chips.Clear();
            chipBadge.Clear();
            chipBadgeBg.Clear();
            chipFrame.Clear();
            chipGlow.Clear();
            chipLive.Clear();
            chipPrevStock.Clear();
            xraySuppressed = false;
            Shader.SetGlobalFloat(PropTntXraySuppress, 0f);
            meterTargetPct = 0f;
            meterShownPct = 0f;
            meterBumpT = -9f;
            boosterDeltaT = -9f;
            boosterDeltaRefPct = 0;
            meterWasPast = false;
            blastVisibleVisual = false;
            blastArmedVisual = false;
            blastPopActive = false;
            var gs = GetComponentsInChildren<Game>();
            activeGame = gs.Length > 0 ? gs[gs.Length - 1] : null;
            targetPct = (L != null && L.target > 0.1f) ? L.target : Config.PASS;

            root = UI.Full("hud", UI.root);
            cg = root.gameObject.AddComponent<CanvasGroup>();

            // Full-screen screen-effect overlays (non-blocking)
            flash = UI.Rect("flash", root, C.Hex("#FFF6D6"));
            UI.Stretch(flash.rectTransform);
            flash.raycastTarget = false;
            flash.color = new Color(1, 0.96f, 0.84f, 0);

            keepMaxDefault = L != null && L.keepMax > 0f ? L.keepMax : 0.05f;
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
            vignette.sprite = VigSprite();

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
            pb.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); onPause?.Invoke(); });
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
            string lvText = isBoss ? "Boss · Lv." + (levelIdx + 1) : isHard ? "Hard · Lv." + (levelIdx + 1) : "Level " + (levelIdx + 1);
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

            // U-268(b): Place goal % cleanly inside the progress bar right beside the green tick (0 protrusion below meter over tall L27/L30 towers)
            var tTag = UI.Node("targetTag", meter);
            if (targetPct <= 0.87f)
            {
                tTag.anchorMin = new Vector2(targetPct, 0f);
                tTag.anchorMax = new Vector2(1f, 1f);
                tTag.offsetMin = new Vector2(4f, 1f);
                tTag.offsetMax = new Vector2(-3f, -1f);
            }
            else
            {
                UI.Place(tTag, new Vector2(targetPct, 0.5f), new Vector2(-6f, 0f), new Vector2(32f, 22f), new Vector2(1f, 0.5f));
            }
            targetTxt = UI.Txt("targetLbl", tTag, Mathf.RoundToInt(targetPct * 100) + "%", 11, C.Hex("#6CFF8A"), true, TextAnchor.MiddleCenter, C.Hex("#09162E"), 1.6f);
            targetTxt.font = UI.bodyBold;
            targetTxt.raycastTarget = false;
            targetTxt.resizeTextForBestFit = true; targetTxt.resizeTextMinSize = 8; targetTxt.resizeTextMaxSize = 11;
            UI.Stretch(targetTxt.rectTransform, 1f, 1f, 1f, 1f);

            meterPct = UI.Txt("pct", meter, "0%", 15, Color.white, true, TextAnchor.MiddleCenter);
            meterPct.font = UI.bodyBold;
            var mpSh = meterPct.gameObject.AddComponent<Shadow>();
            mpSh.effectColor = new Color(0.04f, 0.08f, 0.22f, 0.85f); mpSh.effectDistance = new Vector2(0, -1.5f);
            UI.Stretch(meterPct.rectTransform);
            meter.gameObject.SetActive(true);

            // U-133 / U-171(2): compact orange win-streak chip on HUD (flame icon + count, no "x" prefix; hidden when streak < 2)
            var scBg = UI.Img("streakChip", band, "ui-pill-hud-boss");
            scBg.raycastTarget = false;
            streakChipR = scBg.rectTransform;
            UI.Place(streakChipR, new Vector2(0, 1), new Vector2(14, -79), new Vector2(56, 26), new Vector2(0, 0.5f));
            UI.FitSlice(scBg);
            var scRow = UI.Node("row", streakChipR); UI.Stretch(scRow, 5f, 1f, 6f, 1f);
            var scHlg = scRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            scHlg.spacing = 3f; scHlg.childAlignment = TextAnchor.MiddleCenter;
            scHlg.childControlWidth = true; scHlg.childControlHeight = false;
            scHlg.childForceExpandWidth = false; scHlg.childForceExpandHeight = false;
            var scIc = UI.Img("ic", scRow, "ic-flame");
            scIc.type = UnityEngine.UI.Image.Type.Simple; scIc.preserveAspect = true; scIc.raycastTarget = false;
            var scIcLe = scIc.gameObject.AddComponent<LayoutElement>(); scIcLe.preferredWidth = 16f; scIcLe.preferredHeight = 19f;
            streakChipT = UI.Txt("t", scRow, "", 14, Color.white, true, TextAnchor.MiddleCenter, C.BossOl, 2.2f);
            streakChipT.font = UI.bodyBold;
            streakChipT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            streakChipT.rectTransform.sizeDelta = new Vector2(18, 22);
            streakChipR.gameObject.SetActive(false);

            // Compact lesson tip pill cleanly below meter (y=-104 gives 12 CSS px gap below meter bottom y=-92 — U-268(b))
            var bub = UI.Img("tip", band, "ui-tip-warm");
            bub.raycastTarget = false;
            tip = bub.rectTransform;
            UI.Place(tip, new Vector2(0.5f, 1), new Vector2(0, -104), new Vector2(286, 38), new Vector2(0.5f, 1));
            tipT = UI.Txt("t", tip, "", 13, C.Hex("#4B2D06"), true, TextAnchor.MiddleCenter);
            tipT.font = UI.bodyBold;
            tipT.resizeTextForBestFit = true; tipT.resizeTextMinSize = 11; tipT.resizeTextMaxSize = 14;
            UI.Stretch(tipT.rectTransform, 14f, 4f, 14f, 4f);
            tip.gameObject.SetActive(false);

            // ---------------- BOTTOM DOCK ([TNT N] [BLAST!]) + Large Corner Boosters >=60pt (U-117a) ----------------
            var bot = UI.Node("bottom", col);
            bot.anchorMin = new Vector2(0, 0);
            bot.anchorMax = new Vector2(1, 0);
            bot.pivot = new Vector2(0.5f, 0);
            bot.anchoredPosition = Vector2.zero;
            bot.sizeDelta = new Vector2(0, 290);

            // Taller concentric rounded-rect bottom dock (y=14, h=70; U-278(1): widened to 308pt + centered BLAST pivot so 2-digit TNT never clips)
            var dock = UI.Img("dock", bot, "ui-dock-gameplay");
            dockR = dock.rectTransform;
            UI.Place(dockR, new Vector2(0.5f, 0), new Vector2(0, 14f), new Vector2(308f, 70f), new Vector2(0.5f, 0));

            var hintPill = UI.Img("placeHint", bot, "ui-pill-dark-trans", new Color(1f, 1f, 1f, 0.90f));
            hintPill.raycastTarget = false;
            placeHintR = hintPill.rectTransform;
            UI.Place(placeHintR, new Vector2(0.5f, 0), new Vector2(0, 90f), new Vector2(194f, 24f), new Vector2(0.5f, 0));
            var hintTxt = UI.Txt("t", placeHintR, "Tap to place TNT", 12, Color.white, true, TextAnchor.MiddleCenter);
            hintTxt.font = UI.bodyBold; UI.Stretch(hintTxt.rectTransform, 10f, 1f, 10f, 1f);
            placeHintT = hintTxt;

            // Prominent recessed dark-navy pocket for [TNT N] on left of dock (U-278(1): 108pt pocket, centered <=1.12x pulse keeps >=4pt clear of BLAST!)
            lastTnt = -1;
            var tPocket = UI.Img("tnt", dock.transform, "ui-bar-track-dark");
            tntCard = tPocket.rectTransform;
            UI.Place(tntCard, new Vector2(0, 0.5f), new Vector2(6f, 0), new Vector2(108f, 58f), new Vector2(0, 0.5f));
            var tIc = UI.Img("ic", tntCard, "ic-tnt");
            tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
            tntIconR = tIc.rectTransform;
            UI.Place(tntIconR, new Vector2(0, 0.5f), new Vector2(22f, 0), new Vector2(34f, 34f), new Vector2(0.5f, 0.5f));
            tntN = UI.Txt("n", tntCard, "0", 27, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.8f);
            tntN.font = UI.bodyBold;
            tntN.horizontalOverflow = HorizontalWrapMode.Overflow;
            UI.Place(tntN.rectTransform, new Vector2(0, 0.5f), new Vector2(71f, 0), new Vector2(56f, 46f), new Vector2(0.5f, 0.5f));

            // Warm outer breathing halo behind BLAST! button (active only when armed & !ReduceMotion — U-73 / U-77a / U-117a)
            blastGlowImg = UI.Img("blastGlow", dock.transform, "ui-glow-red-soft", new Color(1f, 0.90f, 0.55f, 0f));
            blastGlowImg.type = UnityEngine.UI.Image.Type.Simple;
            blastGlowImg.raycastTarget = false;
            blastGlowR = blastGlowImg.rectTransform;
            UI.Place(blastGlowR, new Vector2(1, 0.5f), new Vector2(-96f, 0), new Vector2(200f, 82f), new Vector2(0.5f, 0.5f));
            blastGlowR.gameObject.SetActive(false);

            blastBtn = UI.Btn("blast", dock.transform, "ui-btn-red-rect", "BLAST!", 26, () => { SetXraySuppress(true); onBlast?.Invoke(); }, Color.white, C.Hex("#6B0E0A"));
            blastSheen = UISheenSweep.Attach(blastBtn.transform, 5f, 36f, 130f);
            if (blastSheen != null) blastSheen.gameObject.SetActive(false);
            var bLbl = blastBtn.GetComponentInChildren<UnityEngine.UI.Text>();
            if (bLbl != null) { bLbl.font = UI.bodyBold; UI.Stretch(bLbl.rectTransform, 8f, 8f, 8f, 5f); }
            blastR = (RectTransform)blastBtn.transform;
            blastImg = blastBtn.targetGraphic as UnityEngine.UI.Image;
            UI.Place(blastR, new Vector2(1, 0.5f), new Vector2(-96f, 0), new Vector2(180f, 58f), new Vector2(0.5f, 0.5f));
            var cb = blastBtn.colors;
            cb.disabledColor = Color.white;
            blastBtn.colors = cb;

            // U-117a: Large >=60pt booster buttons (64pt) placed cleanly at bottom-right & bottom-left corners (78-95% band) with bold red badges
            float bs = 64f, bGap = 10f, rX = -10f, lX = 10f, rY = 92f;
            int bi = 0, rightCount = 0;
            // U-277: no Safety Net chip on a level without a blue building. bi still counts it, so Ball / Strike keep their
            // places (Net is the left chip) and CameraRig.CurrentChipMask reads the same layout
            bool netOff = L != null && !L.HasKeep;
            foreach (var b in Boosters.All)
            {
                if (!Boosters.Unlocked(b.key)) continue;
                if (netOff && b.key == "net") { bi++; continue; }
                if (bi == 1)
                {
                    Chip(bot, b.key, new Vector2(0, 0), new Vector2(lX, rY), bs);
                }
                else
                {
                    Chip(bot, b.key, new Vector2(1, 0), new Vector2(rX, rY + rightCount * (bs + bGap)), bs);
                    rightCount++;
                }
                bi++;
            }

            // U-61a / U-77c (web #ff, fastForward / ffOff): dark HUD pill with gold dual arrows + "3×" label over the right booster rail
            var ffBg = UI.Img("ff", bot, "ui-pill-hud-dark");
            ffBg.raycastTarget = false;
            ffR = ffBg.rectTransform;
            UI.Place(ffR, new Vector2(1, 0), new Vector2(rX - 32f, rY + rightCount * (bs + bGap) + 18f), new Vector2(64f, 30f), new Vector2(0.5f, 0.5f));
            for (int k = 0; k < 2; k++)
            {
                var tri = UI.Img("tri" + k, ffR, "ui-ic-white-playtri", C.Timber);
                tri.type = UnityEngine.UI.Image.Type.Simple; tri.preserveAspect = true; tri.raycastTarget = false;
                UI.Place(tri.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(k == 0 ? -18f : -8f, 0), new Vector2(12f, 12f), new Vector2(0.5f, 0.5f));
            }
            var ffLbl = UI.Txt("lbl", ffR, "3×", 14, Color.white, true, TextAnchor.MiddleCenter);
            ffLbl.font = UI.bodyBold;
            UI.Place(ffLbl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(13f, 0), new Vector2(28f, 24f), new Vector2(0.5f, 0.5f));
            ffR.gameObject.SetActive(false);

            // U-61a / U-77c (web #count): bold 3-2-1 digit under the pause button with strong ink outline & 3->2->1 warm tint
            // U-136(4): Big upper-center 3-2-1 countdown so it reads unmistakably over the building
            countT = UI.Txt("count", band, "", 76, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 7.5f);
            countT.font = UI.bodyBold;
            countT.raycastTarget = false;
            countT.horizontalOverflow = HorizontalWrapMode.Overflow; countT.verticalOverflow = VerticalWrapMode.Overflow;
            UI.Place(countT.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(120f, 84f), new Vector2(0.5f, 1f));

            BuildU61b(band, isHard, isBoss);

            captionT = UI.Txt("caption", col, "", 66, C.Timber, true, TextAnchor.MiddleCenter, C.Ink, 7.5f);
            captionT.raycastTarget = false;
            UI.Place(captionT.rectTransform, new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(368, 92));

            // U-171(3) / U-227: Booster impact callout (CLANG!/SMASH!/STRIKE!) with CanvasGroup fade so gold fill never darkens over navy outline
            boostCaptionT = UI.Txt("boostCaption", band, "", 40, C.Timber, true, TextAnchor.MiddleCenter, C.Ink, 4.5f);
            boostCaptionT.raycastTarget = false;
            boostCaptionT.horizontalOverflow = HorizontalWrapMode.Overflow;
            boostCaptionT.verticalOverflow = VerticalWrapMode.Overflow;
            boostCaptionCg = boostCaptionT.gameObject.AddComponent<CanvasGroup>();
            boostCaptionCg.blocksRaycasts = false; boostCaptionCg.interactable = false;
            UI.Place(boostCaptionT.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(280f, 50f), new Vector2(0.5f, 1f));

            // U-227 (UX v13 #1): Brief opening highlight pulse on the 85% goal notch so the win line catches the eye at level start (off under Reduce Motion)
            if (!Save.D.rm && notch != null)
            {
                var introCo = UI.Run(GoalIntroPulseRun());
                if (introCo != null) fxCoros.Add(introCo);
            }
        }

        IEnumerator GoalIntroPulseRun()
        {
            if (notch == null) yield break;
            var halo = UI.Img("goalIntroGlow", notch, "ui-glow-round-soft", new Color(0.45f, 1f, 0.62f, 0f));
            halo.type = UnityEngine.UI.Image.Type.Simple; halo.raycastTarget = false;
            UI.Place(halo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(38f, 38f));
            fxLayers.Add(halo.gameObject);
            yield return new WaitForSecondsRealtime(0.18f);
            yield return UI.Tween(0.95f, x =>
            {
                if (notch == null || halo == null) return;
                float s = Mathf.Sin(x * Mathf.PI);
                notch.localScale = Vector3.one * (1f + 0.12f * s);
                halo.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.75f, 1.55f, s);
                halo.color = new Color(0.45f, 1f, 0.62f, 0.72f * s);
            });
            if (notch != null) notch.localScale = Vector3.one;
            if (halo != null) { fxLayers.Remove(halo.gameObject); Destroy(halo.gameObject); }
        }

        // U-105: Static cached vignette Texture2D + Sprite (0 native texture leaks across level loads)
        static Sprite VigSprite()
        {
            if (cachedVigSprite != null && cachedVigTex != null) return cachedVigSprite;
            cachedVigTex = VigTex();
            cachedVigTex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            cachedVigSprite = Sprite.Create(cachedVigTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            cachedVigSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return cachedVigSprite;
        }

        static Texture2D VigTex()
        {
            if (cachedVigTex != null) return cachedVigTex;
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 45f;
                    px[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01((d - 0.45f) / 0.55f));
                }
            t.SetPixels(px); t.Apply(false, true); return t;
        }

        void Chip(RectTransform parent, string key, Vector2 anchor, Vector2 pos, float bs)
        {
            var def = Boosters.Get(key);
            float cx = anchor.x > 0.5f ? pos.x - bs * 0.5f : pos.x + bs * 0.5f;
            var centerPos = new Vector2(cx, pos.y + bs * 0.5f);
            // U-77c: warm golden halo behind chip when armed
            var glow = UI.Img("chipGlow_" + key, parent, "ui-glow-red-soft", new Color(1f, 0.86f, 0.28f, 0.85f));
            glow.type = UnityEngine.UI.Image.Type.Simple; glow.raycastTarget = false;
            UI.Place(glow.rectTransform, anchor, centerPos, new Vector2(bs + 28f, bs + 28f), new Vector2(0.5f, 0.5f));
            glow.gameObject.SetActive(false);

            // Glossy sky-blue rounded square matching Home buttons (switches to golden ui-btn-gold-rect when armed — U-77c / U-117a)
            var frame = UI.Img("chip_" + key, parent, "ui-sq-blue");
            var r = frame.rectTransform;
            UI.Place(r, anchor, centerPos, new Vector2(bs, bs), new Vector2(0.5f, 0.5f));
            var fSh = frame.gameObject.AddComponent<Shadow>();
            fSh.effectColor = new Color(0.04f, 0.10f, 0.28f, 0.42f);
            fSh.effectDistance = new Vector2(0f, -4f);
            var b = frame.gameObject.AddComponent<UnityEngine.UI.Button>();
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); onChip?.Invoke(key); });

            var ic = UI.Img("ic", r, def.icon);
            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
            UI.Stretch(ic.rectTransform, 8f, 8f, 8f, 8f);

            int stock = Boosters.Stock(key);
            // U-117a: High-visibility glossy red stock badge at bottom-right (bright green "+" ONLY when stock == 0!)
            var badge = UI.Img("badge", r, stock > 0 ? "ui-dot-red" : "ui-badge-stock-green");
            badge.type = UnityEngine.UI.Image.Type.Simple; badge.preserveAspect = true; badge.raycastTarget = false;
            UI.Place(badge.rectTransform, new Vector2(1, 0), new Vector2(6, -6), new Vector2(28, 28), new Vector2(1, 0));
            var bt = UI.Txt("n", badge.transform, stock > 0 ? stock.ToString() : "+", 14, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#5A0A0A"), 2.4f);
            bt.font = UI.bodyBold;
            bt.horizontalOverflow = HorizontalWrapMode.Overflow;
            UI.Stretch(bt.rectTransform);
            chips[key] = b;
            chipBadge[key] = bt;
            chipBadgeBg[key] = badge;
            chipFrame[key] = frame;
            chipGlow[key] = glow;
            chipPrevStock[key] = stock;
        }

        public void ChipState(string key, int n, bool live, bool showRv = false)
        {
            if (!chipBadge.TryGetValue(key, out var t) || !Boosters.Unlocked(key)) return;
            bool wasLive = chipLive.Contains(key);
            int prevN = chipPrevStock.TryGetValue(key, out var pn) ? pn : n;
            chipPrevStock[key] = n;
            bool netArmed = key == "net" && live && n > 0;
            // U-227: Clean checkmark on active Safety Net badge instead of technical "-1"
            t.text = netArmed ? "✓" : (n > 0 ? n.ToString() : (showRv ? "▶+1" : "+"));
            t.resizeTextForBestFit = n <= 0 && showRv;
            if (n <= 0 && showRv) { t.resizeTextMinSize = 8; t.resizeTextMaxSize = 11; }
            var bOl = t.GetComponent<CartoonOutline>();
            if (bOl != null) bOl.outlineColor = netArmed ? C.Hex("#064952") : (n > 0 ? C.Hex("#5A0A0A") : C.BtnOl);
            if (chipBadgeBg.TryGetValue(key, out var bg) && bg != null)
            {
                bg.sprite = UI.S(netArmed ? "ui-badge-stock-green" : (n > 0 ? "ui-dot-red" : "ui-badge-stock-green"));
                bg.color = netArmed ? C.Hex("#16C4D4") : Color.white;
                if ((n != prevN || (key == "net" && wasLive != live)) && !Save.D.rm) UI.Bump(bg.rectTransform, 1.32f, 0.20f);
            }
            if (live) chipLive.Add(key); else chipLive.Remove(key);
            if (chipFrame.TryGetValue(key, out var frame) && frame != null)
            {
                frame.sprite = UI.S(live ? "ui-btn-gold-rect" : "ui-sq-blue");
                frame.color = Color.white;
                if (!live) frame.rectTransform.localScale = Vector3.one;
                if (!Save.D.rm && ((!wasLive && live) || (n < prevN)))
                {
                    UI.Bump(frame.rectTransform, 1.20f, 0.20f);
                    SpawnChipBurst(frame.rectTransform);
                }
            }
            if (chipGlow.TryGetValue(key, out var glow) && glow != null)
            {
                glow.gameObject.SetActive(live);
                glow.color = netArmed ? new Color(0.32f, 0.94f, 1f, 0.85f) : new Color(1f, 0.86f, 0.30f, 0.78f);
                if (!live) glow.rectTransform.localScale = Vector3.one;
            }
            RefreshPlaceHint();
        }

        void RefreshPlaceHint()
        {
            if (placeHintR == null || placeHintT == null) return;
            bool inPlan = activeGame == null || activeGame.phase == Game.Phase.Plan;
            bool tutorUp = UI.root != null && UI.root.Find("tutor") != null;
            if (!inPlan || Moment.ActiveDockHint || Moment.ActiveSwipeHint || tutorUp)   // U-295: not under "Swipe to Turn"
            {
                if (placeHintR.gameObject.activeSelf) placeHintR.gameObject.SetActive(false);
                return;
            }
            string txt;
            Color colTxt;
            bool show;
            if (chipLive.Contains("wreck"))
            {
                show = true; txt = "Tap to Swing"; colTxt = C.Hex("#FFE47A");
            }
            else if (chipLive.Contains("sky"))
            {
                show = true; txt = "Tap to Strike"; colTxt = C.Hex("#FFE47A");
            }
            else if (chipLive.Contains("net"))
            {
                show = true;
                // U-227: Friendly player copy without technical "(-1)"
                txt = blastArmedVisual ? "Net is up! Tap BLAST!" : "Net is up! Place TNT";
                colTxt = C.Hex("#8EF6FF");
            }
            else
            {
                show = blastVisibleVisual && !blastArmedVisual;
                txt = "Tap to place TNT"; colTxt = Color.white;
            }
            if (placeHintR.gameObject.activeSelf != show) placeHintR.gameObject.SetActive(show);
            if (show)
            {
                if (placeHintT.text != txt) placeHintT.text = txt;
                if (placeHintT.color != colTxt) placeHintT.color = colTxt;
            }
        }

        public void Wiggle(string key)
        {
            if (chips.TryGetValue(key, out var b) && b != null)
                UI.Run(UI.Tween(0.35f, x => { if (b != null) b.transform.localRotation = Quaternion.Euler(0, 0, 12f * Mathf.Sin(x * Mathf.PI * 4) * (1 - x)); }));
        }

        int lastTnt = -1;
        public void SetTnt(int n)
        {
            LastTntLeft = Mathf.Max(0, n);
            if (tntN == null) return;
            tntN.text = n.ToString();
            if (lastTnt >= 0 && n != lastTnt)
            {
                // U-278(1): pulse TNT count & icon cleanly <= 1.12x inside stationary pocket so 2-digit numbers always stay >= 4pt clear of BLAST!
                if (!Save.D.rm)
                {
                    if (tntPulseCo != null) { UI.Stop(tntPulseCo); fxCoros.Remove(tntPulseCo); tntPulseCo = null; }
                    var nRt = tntN.rectTransform;
                    var iRt = tntIconR;
                    var ntRef = tntN;
                    Color flashCol = n < lastTnt ? C.Hex("#FFE259") : C.Hex("#7DFF8E");
                    tntPulseCo = UI.Run(UI.Tween(0.20f, x =>
                    {
                        float p = Mathf.Sin(x * Mathf.PI);
                        if (nRt != null) nRt.localScale = Vector3.one * (1f + 0.12f * p);
                        if (ntRef != null) ntRef.color = Color.Lerp(Color.white, flashCol, p);
                        if (iRt != null)
                        {
                            iRt.localScale = Vector3.one * (1f + 0.12f * p);
                            iRt.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(x * Mathf.PI * 2f) * 8f * (1f - x));
                        }
                    }));
                    if (tntPulseCo != null) fxCoros.Add(tntPulseCo);
                }
            }
            lastTnt = n;
        }

        public void ShowBlast(bool visible, bool armed)
        {
            if (blastR == null) return;
            bool wasArmed = blastArmedVisual;
            blastR.gameObject.SetActive(visible);
            blastVisibleVisual = visible;
            blastArmedVisual = visible && armed;
            if (!blastArmedVisual && !blastPopActive)
            {
                blastR.localScale = Vector3.one;
                if (blastImg != null) blastImg.color = Color.white;
            }
            if (blastGlowR != null) blastGlowR.gameObject.SetActive(blastArmedVisual && !Save.D.rm);
            if (blastSheen != null) blastSheen.gameObject.SetActive(blastArmedVisual && !Save.D.rm);
            if (blastArmedVisual && !wasArmed && !Save.D.rm && !blastPopActive) UI.Bump(blastR, 1.08f, 0.20f);
            if (dockR != null) dockR.sizeDelta = new Vector2(visible ? 308f : 120f, 70f);
            blastBtn.interactable = armed;
            RefreshPlaceHint();
            if (blastImg != null) blastImg.sprite = UI.S(armed ? "ui-btn-red-rect" : "ui-btn-red-dim");
            var lbl = blastBtn.GetComponentInChildren<UnityEngine.UI.Text>();
            if (lbl != null)
            {
                // U-227: Keep button text consistent across dim/armed states (only sprite/color changes)
                lbl.text = "BLAST!";
                lbl.color = armed ? Color.white : new Color(1f, 1f, 1f, 0.68f);
            }
            var co = blastBtn.GetComponentInChildren<CartoonOutline>();
            if (co != null) co.outlineColor = armed ? C.Hex("#6B0E0A") : new Color(0.14f, 0.18f, 0.26f, 0.55f);
        }

        public RectTransform BlastRect { get { return blastR; } }
        public RectTransform TntRect { get { return tntCard; } }   // U-92: the "Blast again!" pill sits above the TNT count
        public RectTransform PauseRect { get { return pauseR; } }

        public void PopBlast() { UI.Run(PopGlow()); }
        IEnumerator PopGlow()
        {
            blastPopActive = true;
            var r = blastR;
            var img = blastImg;
            yield return UI.Tween(0.45f, x => { if (r != null) r.localScale = Vector3.one * (x < 0.6f ? Mathf.Lerp(0.4f, 1.10f, x / 0.6f) : Mathf.Lerp(1.10f, 1f, (x - 0.6f) / 0.4f)); });
            for (int i = 0; i < 3; i++)
            {
                if (img == null) { blastPopActive = false; yield break; }
                yield return UI.Tween(0.5f, x => { if (img != null) img.color = Color.Lerp(Color.white, C.Gold, Mathf.Sin(x * Mathf.PI)); });
            }
            blastPopActive = false;
        }
        public void GlowBlast()
        {
            if (Save.D.rm || blastPopActive || blastImg == null || blastR == null) return;
            UI.Run(GlowBlastRun());
        }
        IEnumerator GlowBlastRun()
        {
            blastPopActive = true;
            var img = blastImg; var r = blastR;
            yield return UI.Tween(0.42f, x =>
            {
                float s = Mathf.Sin(x * Mathf.PI);
                if (img != null) img.color = Color.Lerp(Color.white, C.Gold, s);
                if (r != null) r.localScale = Vector3.one * (1f + 0.08f * s);
            });
            if (r != null) r.localScale = Vector3.one;
            if (img != null) img.color = Color.white;
            blastPopActive = false;
        }

        public void Meter(float pct, bool show)
        {
            if (meter == null) return;
            // Always keep progress bar visible in gameplay (matching Demo v2!)
            meter.gameObject.SetActive(true);
            float prevTarget = meterTargetPct;
            meterTargetPct = Mathf.Clamp01(pct);
            int curInt = UI.PctInt(meterTargetPct);
            bool inBooster = activeGame != null && activeGame.phase == Game.Phase.Booster;
            if (!inBooster) boosterDeltaRefPct = curInt;
            bool boosterJump = inBooster && (meterTargetPct - prevTarget) >= 0.005f;
            if (boosterJump || Mathf.Abs(meterTargetPct - meterShownPct) < 0.002f)
                meterShownPct = meterTargetPct;
            ApplyMeterVisual(meterShownPct);
            // U-201(b): instant tactile % readout pop + floating "+N%" rising into progress bar on booster strike
            if (inBooster && meterPct != null)
            {
                if (boosterJump && !Save.D.rm && Time.unscaledTime - meterBumpT >= 0.24f)
                {
                    meterBumpT = Time.unscaledTime;
                    UI.Bump(meterPct.rectTransform, 1.24f, 0.22f);
                }
                int gain = curInt - boosterDeltaRefPct;
                if (gain >= 1 && Time.unscaledTime - boosterDeltaT >= 0.26f)
                {
                    boosterDeltaRefPct = curInt;
                    boosterDeltaT = Time.unscaledTime;
                    SpawnBoosterPctPop(gain);
                }
            }
        }

        // U-201(b) / U-227: Coalesced "+N%" readout below the meter on booster damage (never stacks duplicate "+1%" labels!)
        void SpawnBoosterPctPop(int gain)
        {
            if (meter == null || gain <= 0) return;
            if (activeBoostPop != null)
            {
                activeBoostPopTotal += gain;
                activeBoostPop.text = "+" + activeBoostPopTotal + "%";
                if (activeBoostPopCo != null) { UI.Stop(activeBoostPopCo); fxCoros.Remove(activeBoostPopCo); activeBoostPopCo = null; }
                activeBoostPopCo = UI.Run(BoosterPctPopRun(activeBoostPop, activeBoostPop.rectTransform));
                if (activeBoostPopCo != null) fxCoros.Add(activeBoostPopCo);
                return;
            }
            activeBoostPopTotal = gain;
            var pop = UI.Txt("boostPctPop", meter, "+" + activeBoostPopTotal + "%", 18, C.Hex("#FFF36B"), true, TextAnchor.MiddleCenter, C.Hex("#5E2200"), 2.8f);
            pop.font = UI.bodyBold;
            pop.raycastTarget = false;
            var popCg = pop.gameObject.AddComponent<CanvasGroup>();
            popCg.blocksRaycasts = false; popCg.interactable = false;
            var prt = pop.rectTransform;
            UI.Place(prt, new Vector2(0.5f, 0.5f), new Vector2(0f, -34f), new Vector2(96f, 28f));
            activeBoostPop = pop;
            fxLayers.Add(pop.gameObject);
            activeBoostPopCo = UI.Run(BoosterPctPopRun(pop, prt));
            if (activeBoostPopCo != null) fxCoros.Add(activeBoostPopCo);
        }

        IEnumerator BoosterPctPopRun(UnityEngine.UI.Text pop, RectTransform prt)
        {
            if (pop == null || prt == null) yield break;
            var popCg = pop.GetComponent<CanvasGroup>();
            if (popCg != null) popCg.alpha = 1f;
            if (Save.D.rm)
            {
                yield return new WaitForSecondsRealtime(0.45f);
            }
            else
            {
                yield return UI.Tween(0.60f, x =>
                {
                    if (pop == null || prt == null) return;
                    float rise = UI.OutCubic(x);
                    prt.anchoredPosition = new Vector2(0f, Mathf.Lerp(-44f, -28f, rise));
                    float sc = x < 0.22f ? Mathf.Lerp(0.75f, 1.20f, UI.OutCubic(x / 0.22f))
                                         : Mathf.Lerp(1.20f, 0.94f, (x - 0.22f) / 0.78f);
                    prt.localScale = Vector3.one * sc;
                    float a = x < 0.65f ? 1f : Mathf.Clamp01(1f - (x - 0.65f) / 0.35f);
                    if (popCg != null) popCg.alpha = a;
                });
            }
            if (pop != null)
            {
                if (activeBoostPop == pop) { activeBoostPop = null; activeBoostPopTotal = 0; activeBoostPopCo = null; }
                fxLayers.Remove(pop.gameObject);
                Destroy(pop.gameObject);
            }
        }

        void ApplyMeterVisual(float pct)
        {
            float w = meter.rect.width - 8f;
            if (w < 1f) w = 228f;
            meterFill.sizeDelta = new Vector2(Mathf.Max(0, w * Mathf.Clamp01(pct)), meterFill.sizeDelta.y);
            bool past = pct >= targetPct;
            meterFillImg.color = past ? C.Hex("#3AE868") : Color.Lerp(C.Hex("#FF6A1A"), C.Hex("#FFC82E"), Mathf.Clamp01(pct / Mathf.Max(0.1f, targetPct)));
            meterPct.text = UI.PctInt(pct) + "%";
            if (targetTxt != null) targetTxt.color = past ? Color.white : C.Hex("#6CFF8A");
            if (past && !meterWasPast)
            {
                meterWasPast = true;
                UI.Bump(meter, 1.14f, 0.22f);
                // U-131c batch 2: bright glow & sparkle pop on the 85% target notch the moment destruction passes target!
                if (!Save.D.rm && notch != null) SpawnNotchBurst();
            }
        }

        void SetXraySuppress(bool on)
        {
            if (xraySuppressed == on) return;
            xraySuppressed = on;
            Shader.SetGlobalFloat(PropTntXraySuppress, on ? 1f : 0f);
        }

        void SpawnNotchBurst()
        {
            if (notch == null) return;
            UI.Bump(notch, 1.48f, 0.28f);
            var halo = UI.Img("notchGlow", notch, "ui-glow-round-soft", new Color(0.45f, 1f, 0.62f, 0.95f));
            halo.type = UnityEngine.UI.Image.Type.Simple; halo.raycastTarget = false;
            UI.Place(halo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44f, 44f));
            UI.Run(UI.Tween(0.42f, x =>
            {
                if (halo == null) return;
                float e = UI.OutCubic(x);
                halo.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 2.2f, e);
                halo.color = new Color(0.45f, 1f, 0.62f, (1f - e) * 0.92f);
            }));
            Destroy(halo.gameObject, 0.46f);
            for (int i = 0; i < 6; i++)
            {
                var sp = UI.Img("nsp" + i, notch, "fx-sparkle-4pt", i % 2 == 0 ? C.Hex("#FFF38A") : C.Hex("#6BFF8A"));
                sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                UI.Place(sp.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(14f, 14f));
                float ang = i * (Mathf.PI * 2f / 6f) + 0.35f;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(24f, 38f);
                var rt = sp.rectTransform;
                UI.Run(UI.Tween(0.45f, x =>
                {
                    if (rt == null || sp == null) return;
                    float e = UI.OutCubic(x);
                    rt.anchoredPosition = dir * e;
                    rt.localScale = Vector3.one * Mathf.Sin(x * Mathf.PI);
                    rt.localEulerAngles = new Vector3(0f, 0f, x * 120f);
                    sp.color = new Color(sp.color.r, sp.color.g, sp.color.b, 1f - x);
                }));
                Destroy(sp.gameObject, 0.48f);
            }
        }

        void SpawnChipBurst(RectTransform target)
        {
            if (target == null) return;
            var burst = UI.Img("chipBurst", target, "ui-glow-red-soft", new Color(1f, 0.92f, 0.46f, 0.85f));
            burst.type = UnityEngine.UI.Image.Type.Simple; burst.raycastTarget = false;
            UI.Place(burst.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(72f, 72f));
            UI.Run(UI.Tween(0.28f, x =>
            {
                if (burst == null) return;
                float e = UI.OutCubic(x);
                burst.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.75f, 1.75f, e);
                burst.color = new Color(1f, 0.92f, 0.46f, (1f - e) * 0.85f);
            }));
            Destroy(burst.gameObject, 0.32f);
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

        // U-61a / U-77c: the BLAST countdown digit (3, 2, 1; 0 clears). Each digit punches 1.3 -> 1 in 120 ms (not under Reduce motion).
        public void CountDigit(int n)
        {
            if (countT == null) return;
            countT.text = n > 0 ? n.ToString() : "";
            countT.color = n == 1 ? C.Hex("#FFB82E") : n == 2 ? C.Hex("#FFE259") : Color.white;
            var t = countT.transform;
            t.localScale = Vector3.one;
            if (n > 0 && !Save.D.rm)
                UI.Run(UI.Tween(0.12f, x => { if (t != null) t.localScale = Vector3.one * Mathf.Lerp(1.3f, 1f, 1f - (1f - x) * (1f - x)); }));
        }

        // U-61a: the fast-forward badge, on while the rest of the fall plays 3x after the stamp
        public void FastBadge(bool on)
        {
            if (ffR == null) return;
            ffR.gameObject.SetActive(on);
            if (!on) ffR.localScale = Vector3.one;
        }

        // ------------------------------------------------------------------ U-61b (logic + a plain look; Gemini owns the look)
        void BuildU61b(RectTransform band, bool isHard, bool isBoss)
        {
            tntTags.Clear(); tntTagBg.Clear(); tntTagT.Clear(); tntTagN.Clear();
            tntTagRaw.Clear(); tntTagPrevRaw.Clear(); tntTagPlaced.Clear(); tntTagHasPlaced.Clear(); tntTagActive.Clear(); tntTagTouch.Clear();
            tntTouchSeq = 0;
            keepTags.Clear(); keepTagN.Clear(); keepTagBg.Clear(); keepTagCore.Clear(); keepTagIc.Clear(); keepTagCg.Clear(); keepTagPct.Clear(); retLines.Clear();
            keepTxt = null; keepToneNow = -1; retBadNow = false; retShakeT = -1f;
            if (banCo != null) { UI.Stop(banCo); banCo = null; }

            // web #hardBan: at 24 % from the top, the play column's width, a purple (Boss: orange) band that fades out at its
            // top and bottom edges, 44 px gold-top text with the Hard / Boss outline. Hidden until HardBanner.
            var banCol = isBoss ? new Color(C.Orange.r, C.Orange.g, C.Orange.b, 0.94f) : new Color(C.Hard.r, C.Hard.g, C.Hard.b, 0.92f);
            var ban = UI.Img("hardBan", col, null, banCol);
            ban.sprite = BandSprite(); ban.type = UnityEngine.UI.Image.Type.Simple; ban.raycastTarget = false;
            banR = ban.rectTransform;
            banR.anchorMin = new Vector2(0, 0.77f); banR.anchorMax = new Vector2(1, 0.77f); banR.pivot = new Vector2(0.5f, 1f);
            banR.anchoredPosition = Vector2.zero; banR.sizeDelta = new Vector2(0, 102f);
            banCg = ban.gameObject.AddComponent<CanvasGroup>(); banCg.alpha = 0f; banCg.blocksRaycasts = false; banCg.interactable = false;
            // web text "⚠ Hard! ⚠": flanked with crisp SDF warning icons matching the gold headline & Hard / Boss outline (U-61b art)
            var banOl = isBoss ? C.BossOl : C.HardOl;
            var banRow = UI.Node("row", banR);
            UI.Stretch(banRow, 0f, 30f, 0f, 8f);
            var banHl = banRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            banHl.childAlignment = TextAnchor.MiddleCenter;
            banHl.spacing = 10f;
            banHl.childControlWidth = false; banHl.childControlHeight = false;
            banHl.childForceExpandWidth = false; banHl.childForceExpandHeight = false;
            for (int side = 0; side < 2; side++)
            {
                if (side == 1)
                {
                    var bt = UI.Txt("t", banRow, isBoss ? "Boss!" : "Hard!", 42, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter, banOl, 8f);
                    bt.horizontalOverflow = HorizontalWrapMode.Overflow;
                    var csf = bt.gameObject.AddComponent<ContentSizeFitter>();
                    csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                }
                var wi = UI.Img(side == 0 ? "warnL" : "warnR", banRow, "ui-ic-white-warn", C.Hex("#FFE27A"));
                wi.type = UnityEngine.UI.Image.Type.Simple; wi.preserveAspect = true; wi.raycastTarget = false;
                wi.rectTransform.sizeDelta = new Vector2(32f, 32f);
                var wco = wi.gameObject.AddComponent<CartoonOutline>();
                wco.outlineColor = banOl; wco.thickness = 2.6f; wco.shadowDrop = 2.2f;
            }
            // U-96e / U-102 Step (3): explicit coin reward badge (+50 / +100 COINS) beneath Hard / Boss banner headline
            var banRew = UI.Img("rewardPill", banR, "ui-pill-dark-trans");
            banRew.raycastTarget = false;
            UI.Place(banRew.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(142f, 24f), new Vector2(0.5f, 0f));
            var brRow = UI.Node("row", banRew.transform); UI.Stretch(brRow, 8f, 1f, 8f, 1f);
            var brH = brRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            brH.spacing = 5f; brH.childAlignment = TextAnchor.MiddleCenter;
            brH.childControlWidth = true; brH.childControlHeight = false;
            brH.childForceExpandWidth = false; brH.childForceExpandHeight = false;
            var brIc = UI.Img("ic", brRow, "ic-coin-gold"); brIc.type = UnityEngine.UI.Image.Type.Simple; brIc.preserveAspect = true; brIc.raycastTarget = false;
            var brIcLe = brIc.gameObject.AddComponent<LayoutElement>(); brIcLe.preferredWidth = 16f; brIcLe.preferredHeight = 16f;
            var brT = UI.Txt("t", brRow, "+" + (isBoss ? Economy.WinCoinsBoss : Economy.WinCoinsHard) + " Coins", 13, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter, banOl, 2.0f);
            brT.font = UI.bodyBold;
            brT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            brT.rectTransform.sizeDelta = new Vector2(96f, 20f);
            ban.gameObject.SetActive(false);

            // web #feelRules .k (Q8) + U-276(2): single collateral readout "v/max%" (e.g. "0/5%", "2/5%", "4/5%") beside meter right end
            keepRingCol = isBoss ? C.Orange : C.Hard;
            keepRing = UI.Img("keepRules", band, "ui-pill-cream", keepRingCol);
            keepRing.raycastTarget = false;
            keepR = keepRing.rectTransform;
            UI.Place(keepR, new Vector2(0.5f, 1), new Vector2(126f, -63.5f), new Vector2(58f, 31f), new Vector2(0, 1));
            UI.FitSlice(keepRing);
            keepBg = UI.Img("bg", keepR, "ui-pill-cream");
            keepBg.raycastTarget = false;
            UI.Stretch(keepBg.rectTransform, 2.5f, 2.5f, 2.5f, 2.5f);
            UI.FitSlice(keepBg);
            keepIc = UI.Img("ic", keepR, "ui-ic-white-shield", C.Ink);
            keepIc.type = UnityEngine.UI.Image.Type.Simple; keepIc.preserveAspect = true; keepIc.raycastTarget = false;
            UI.Place(keepIc.rectTransform, new Vector2(0, 0.5f), new Vector2(6f, 0), new Vector2(15f, 15f), new Vector2(0, 0.5f));
            keepN = UI.Txt("n", keepR, "", 12, C.Ink, false, TextAnchor.MiddleCenter);
            keepN.font = UI.bodyBold; keepN.horizontalOverflow = HorizontalWrapMode.Overflow;
            keepN.resizeTextForBestFit = true; keepN.resizeTextMinSize = 9; keepN.resizeTextMaxSize = 12;
            keepN.rectTransform.anchorMin = new Vector2(0f, 0f);
            keepN.rectTransform.anchorMax = new Vector2(1f, 1f);
            keepN.rectTransform.offsetMin = new Vector2(21f, 2f);
            keepN.rectTransform.offsetMax = new Vector2(-4f, -2f);
            keepR.gameObject.SetActive(false);

            // web .shield (ui2: only once hit): the per-building damage tags, under the HUD column
            tagLayer = UI.Full("keepTags", root);
            tagLayer.SetSiblingIndex(col.GetSiblingIndex());

            // web #bRet: 72 px ring (white 4 px border, ink 3 px outside and inside), a white cross 14 px past the ring, a coral
            // dot, the blue "swings left" badge at its top right; red + a shake on a refused tap; pulses 1 -> 1.08 in 1.2 s
            retR = UI.Node("bRet", root);
            UI.Place(retR, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(72f, 72f), new Vector2(0.5f, 0.5f));
            retRing = UI.Img("ring", retR, null, Color.white);
            retRing.sprite = RingSprite(); retRing.type = UnityEngine.UI.Image.Type.Simple; retRing.raycastTarget = false;
            UI.Place(retRing.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(78f, 78f));
            var inkC = C.Hex("#2B2140");
            for (int k = 0; k < 2; k++)
            {
                var ln = UI.Rect(k == 0 ? "v" : "h", retR, Color.white);
                ln.raycastTarget = false;
                UI.Place(ln.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, k == 0 ? new Vector2(4f, 100f) : new Vector2(100f, 4f));
                var o = ln.gameObject.AddComponent<UnityEngine.UI.Outline>();
                o.effectColor = inkC; o.effectDistance = new Vector2(2f, -2f);
                retLines.Add(ln);
            }
            var dot = UI.Img("i", retR, "ui-dot-red");
            dot.type = UnityEngine.UI.Image.Type.Simple; dot.preserveAspect = true; dot.raycastTarget = false;
            UI.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f));
            var bb = UI.Img("b", retR, "ui-pill-cream", C.Hex("#2F7CF6"));
            bb.raycastTarget = false;
            retBadgeR = bb.rectTransform;
            UI.Place(retBadgeR, new Vector2(1, 1), new Vector2(30f, 26f), new Vector2(30f, 30f), new Vector2(1, 1));
            var bo = bb.gameObject.AddComponent<UnityEngine.UI.Outline>();
            bo.effectColor = inkC; bo.effectDistance = new Vector2(2f, -2f);
            retN = UI.Txt("n", retBadgeR, "", 20, Color.white, true, TextAnchor.MiddleCenter);
            UI.Stretch(retN.rectTransform);
            retR.gameObject.SetActive(false);
        }

        // web startLevel (isHard && !manual): the banner shows on every start of a Hard / Boss level. As released the
        // hardIn animation is replaced by fadeOnly for everyone: full for 80 % of 1.2 s, then it fades out.
        public void HardBanner(bool on)
        {
            if (banR == null) return;
            if (banCo != null) { UI.Stop(banCo); banCo = null; }
            banR.gameObject.SetActive(on);
            if (!on) return;
            banCg.alpha = 1f;
            banCo = UI.Run(BanRun(banCg, banR));
        }
        IEnumerator BanRun(CanvasGroup g, RectTransform r)
        {
            // HardBanner is called from Game.Begin, in the frame that builds the level: skip that frame, else its whole build
            // time lands in the tween's first delta (L8 editor: the banner was gone after 0.47 s instead of 1.2 s)
            yield return null;
            yield return UI.Tween(1.2f, x => { if (g != null) g.alpha = x < 0.8f ? 1f : 1f - (x - 0.8f) / 0.2f; });
            if (r != null) r.gameObject.SetActive(false);
            if (r == banR) banCo = null;
        }

        public void StreakChip(int n)
        {
            if (streakChipR == null || streakChipT == null) return;
            streakChipR.gameObject.SetActive(n > 0);
            if (n > 0) streakChipT.text = n.ToString();
        }

        public void KeepRules(bool on)
        {
            if (keepR == null) return;
            keepR.gameObject.SetActive(on);
            keepTxt = null; keepToneNow = -1;
            KeepLive(0f, keepMaxDefault);
        }

        // U-276(2): single authoritative HUD collateral display "v/max%" (using L.keepMax); amber warning on light damage, red past half
        public void KeepLive(float cl, float km)
        {
            if (keepR == null || !keepR.gameObject.activeSelf) return;
            float effMax = km > 0f ? km : keepMaxDefault;
            int maxV = Mathf.Max(1, Mathf.RoundToInt(effMax * 100f));
            int v = cl > 0f ? Mathf.Max(1, Mathf.RoundToInt(cl * 100f)) : 0;
            string t = v + "/" + maxV + "%";
            int tone = v <= 0 ? 0 : (v > maxV * 0.5f ? 2 : 1);   // 0 = intact, 1 = warning (<= half), 2 = danger (> half)
            if (t == keepTxt && tone == keepToneNow) return;
            keepTxt = t; keepToneNow = tone;
            keepN.text = t;
            keepR.sizeDelta = new Vector2(t.Length <= 4 ? 58f : 63f, 31f);
            UI.FitSlice(keepRing);
            UI.FitSlice(keepBg);
            var red = C.Hex("#A8161B");
            var warn = C.Hex("#C8520A");
            keepRing.color = tone == 2 ? red : (tone == 1 ? C.Orange : keepRingCol);
            keepBg.color = tone == 2 ? C.Hex("#FFD5CC") : (tone == 1 ? C.Hex("#FFF2D6") : Color.white);
            keepIc.color = tone == 2 ? red : (tone == 1 ? warn : C.Ink);
            keepN.color = tone == 2 ? red : (tone == 1 ? C.Hex("#8A3400") : C.Ink);
        }

        // web .shield under ui2 + U-276(2): compact white-rimmed blue shield during Plan (pct <= 0), or orange-red crack badge when hit (pct > 0, no number)
        public void KeepTag(int i, bool on, Vector2 screen, int pct)
        {
            if (tagLayer == null || i < 0) return;
            while (keepTags.Count <= i)
            {
                var bg = UI.Img("keep" + keepTags.Count, tagLayer, "ui-pill-cream", Color.white);
                bg.raycastTarget = false;
                var sh = bg.gameObject.AddComponent<Shadow>();
                sh.effectColor = new Color(0.04f, 0.10f, 0.28f, 0.45f);
                sh.effectDistance = new Vector2(0f, -2f);
                var r = bg.rectTransform;
                UI.Place(r, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(28f, 28f));
                var core = UI.Img("core", r, "ui-pill-cream", C.Hex("#1E78FF"));
                core.raycastTarget = false;
                UI.Stretch(core.rectTransform, 2.5f, 2.5f, 2.5f, 2.5f);
                core.enabled = false;
                var t = UI.Txt("n", r, "", 16, Color.white, false, TextAnchor.MiddleCenter);
                t.font = UI.bodyBold;
                UI.Stretch(t.rectTransform, 4f, 0f, 4f, 0f);
                t.enabled = false;
                var ic = UI.Img("ic", core.transform, "ui-ic-white-shield", Color.white);
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Stretch(ic.rectTransform, 4.5f, 4.5f, 4.5f, 4.5f);
                ic.enabled = false;
                var cgTag = bg.gameObject.AddComponent<CanvasGroup>();
                cgTag.blocksRaycasts = false; cgTag.interactable = false;
                r.gameObject.SetActive(false);
                keepTags.Add(r); keepTagN.Add(t); keepTagBg.Add(bg); keepTagCore.Add(core); keepTagIc.Add(ic); keepTagCg.Add(cgTag); keepTagPct.Add(0);
            }
            keepTagPct[i] = pct;
            var tag = keepTags[i];
            if (tag == null) return;
            if (tag.gameObject.activeSelf != on) tag.gameObject.SetActive(on);
            if (!on) return;
            Vector2 p;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(tagLayer, screen, null, out p);
            tag.anchoredPosition = p;
            // U-135 / U-183(1) / U-276(2): pct <= 0 renders the blue shield over the roof during Plan; pct > 0 renders an orange-red crack badge with NO number
            bool intro = pct <= 0;
            if (keepTagBg[i] != null) keepTagBg[i].color = Color.white;
            if (keepTagCore[i] != null)
            {
                keepTagCore[i].enabled = true;
                keepTagCore[i].color = intro ? C.Hex("#1E78FF") : C.Hex("#E84522");
            }
            tag.sizeDelta = intro ? new Vector2(28f, 28f) : new Vector2(30f, 30f);
            if (!intro) { tag.localScale = Vector3.one; if (i < keepTagCg.Count && keepTagCg[i] != null) keepTagCg[i].alpha = 1f; }
            if (keepTagIc[i] != null)
            {
                keepTagIc[i].enabled = true;
                var wanted = UI.S(intro ? "ui-ic-white-shield" : "ui-ic-white-crack");
                if (keepTagIc[i].sprite != wanted) keepTagIc[i].sprite = wanted;
            }
            if (keepTagN[i] != null) keepTagN[i].enabled = false;
        }

        // U-135(6) / U-181(2): "xN" by the picture that stands for N TNT — red when any TNT in cluster is visible, grey when fully occluded
        static readonly Color TntTagVisibleCol = C.Hex("#D6261C");
        static readonly Color TntTagOccludedCol = C.Hex("#64748B");

        public void TntCount(int i, bool on, Vector2 screen, int n)
        {
            if (tagLayer == null || i < 0 || (!on && i >= tntTags.Count)) return;
            while (tntTags.Count <= i)
            {
                var bg = UI.Img("tnt" + tntTags.Count, tagLayer, "ui-pill-cream", TntTagVisibleCol);
                bg.raycastTarget = false;
                UI.Place(bg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(28f, 19f));
                bg.rectTransform.pivot = new Vector2(0.2f, 0.2f);   // out over the corner: centred on it, the pill hid the top half of the picture
                var t = UI.Txt("n", bg.transform, "", 13, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#1A2233"), 1.6f);
                t.font = UI.bodyBold; t.horizontalOverflow = HorizontalWrapMode.Overflow;
                UI.Stretch(t.rectTransform);
                bg.gameObject.SetActive(false);
                tntTags.Add(bg.rectTransform); tntTagBg.Add(bg); tntTagT.Add(t); tntTagN.Add(0);
                tntTagRaw.Add(Vector2.zero); tntTagPrevRaw.Add(Vector2.zero); tntTagPlaced.Add(Vector2.zero);
                tntTagHasPlaced.Add(false); tntTagActive.Add(false); tntTagTouch.Add(0);
            }
            var tag = tntTags[i];
            if (tag == null) return;
            if (tag.gameObject.activeSelf != on) tag.gameObject.SetActive(on);
            if (!on)
            {
                tntTagN[i] = 0;
                tntTagActive[i] = false;
                tntTagHasPlaced[i] = false;
                return;
            }
            Vector2 p;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(tagLayer, screen, null, out p);
            bool newlyShown = !tntTagActive[i];
            tntTagActive[i] = true;
            if (newlyShown)
            {
                tntTagPrevRaw[i] = p;
                tntTagTouch[i] = ++tntTouchSeq;
            }
            tntTagRaw[i] = p;
            if (!tntTagHasPlaced[i]) tag.anchoredPosition = p;
            if (tntTagBg[i] != null)
            {
                bool occ = IsTntClusterFullyOccluded(screen);
                var wantCol = occ ? TntTagOccludedCol : TntTagVisibleCol;
                if (tntTagBg[i].color != wantCol) tntTagBg[i].color = wantCol;
            }
            if (tntTagN[i] == n) return;
            // one more on the pile: its own picture is not seen, so the count answers the tap
            tntTagTouch[i] = ++tntTouchSeq;
            if (n > tntTagN[i] && !Save.D.rm) UI.Bump(tag, 1.25f, 0.18f);
            tntTagN[i] = n;
            tag.sizeDelta = n >= 10 ? new Vector2(32f, 19f) : new Vector2(28f, 19f);
            tntTagT[i].text = "×" + n;
        }

        // U-246(1): Spread overlapping "xN" badges laterally/cleanly without covering TNT sprites, keeping last-tapped badge on top and zero frame-to-frame hopping
        void LayoutTntTags()
        {
            if (tagLayer == null || tntTags.Count == 0) return;
            tntActiveOrder.Clear();
            for (int i = 0; i < tntTags.Count; i++)
            {
                if (tntTagActive[i] && tntTags[i] != null && tntTags[i].gameObject.activeSelf)
                    tntActiveOrder.Add(i);
            }
            int count = tntActiveOrder.Count;
            if (count == 0) return;

            // Sort draw order by recency (last tapped / incremented draws on top)
            tntActiveSorted.Clear();
            for (int m = 0; m < count; m++) tntActiveSorted.Add(tntActiveOrder[m]);
            for (int a = 1; a < count; a++)
            {
                int key = tntActiveSorted[a];
                int keyTouch = tntTagTouch[key];
                int b = a - 1;
                while (b >= 0 && (tntTagTouch[tntActiveSorted[b]] > keyTouch || (tntTagTouch[tntActiveSorted[b]] == keyTouch && tntActiveSorted[b] > key)))
                {
                    tntActiveSorted[b + 1] = tntActiveSorted[b];
                    b--;
                }
                tntActiveSorted[b + 1] = key;
            }
            for (int m = 0; m < count; m++)
                tntTags[tntActiveSorted[m]].SetAsLastSibling();

            Rect bounds = tagLayer.rect;
            float minX = bounds.xMin + 12f, maxX = bounds.xMax - 12f;
            float minY = bounds.yMin + 92f, maxY = bounds.yMax - 76f;

            // Initialize solver centers in deterministic index order (tntActiveOrder is ascending by tag index)
            tntSolveCenter.Clear();
            for (int m = 0; m < count; m++)
            {
                int idx = tntActiveOrder[m];
                Vector2 sz = tntTags[idx].sizeDelta;
                Vector2 cOff = new Vector2(sz.x * 0.3f, sz.y * 0.3f);
                tntSolveCenter.Add(tntTagRaw[idx] + cOff);
            }

            if (count >= 2)
            {
                const int Iterations = 16;
                for (int it = 0; it < Iterations; it++)
                {
                    // 1) Badge-vs-badge separation: push laterally when close so every number stays legible
                    for (int a = 0; a < count; a++)
                    {
                        int idxA = tntActiveOrder[a];
                        Vector2 szA = tntTags[idxA].sizeDelta;
                        Vector2 rawA = tntTagRaw[idxA];
                        for (int b = a + 1; b < count; b++)
                        {
                            int idxB = tntActiveOrder[b];
                            Vector2 szB = tntTags[idxB].sizeDelta;
                            Vector2 rawB = tntTagRaw[idxB];
                            float minDx = (szA.x + szB.x) * 0.5f + 3.5f;
                            float minDy = (szA.y + szB.y) * 0.5f + 3.0f;
                            Vector2 d = tntSolveCenter[b] - tntSolveCenter[a];
                            float ox = minDx - Mathf.Abs(d.x);
                            float oy = minDy - Mathf.Abs(d.y);
                            if (ox <= 0f || oy <= 0f) continue;

                            float rawDx = rawB.x - rawA.x;
                            float rawDy = rawB.y - rawA.y;
                            float sx;
                            if (Mathf.Abs(rawDx) > 3.5f) sx = rawDx >= 0f ? 1f : -1f;
                            else if (tntTagHasPlaced[idxA] && tntTagHasPlaced[idxB] && Mathf.Abs(tntTagPlaced[idxB].x - tntTagPlaced[idxA].x) > 3.0f)
                                sx = (tntTagPlaced[idxB].x - tntTagPlaced[idxA].x) >= 0f ? 1f : -1f;
                            else if (Mathf.Abs(rawDy) > 2.0f) sx = rawDy >= 0f ? 1f : -1f;
                            else sx = 1f;

                            float sy = Mathf.Abs(rawDy) > 2.0f ? (rawDy >= 0f ? 1f : -1f) : (Mathf.Abs(d.y) > 0.5f ? (d.y >= 0f ? 1f : -1f) : 1f);

                            // Prefer lateral spread so stacked / clustered bombs fan out left & right cleanly
                            if (ox * 0.80f <= oy || (Mathf.Abs(rawDx) < 18f && Mathf.Abs(rawDy) < 22f && it < 6))
                            {
                                float push = ox * 0.52f;
                                Vector2 ca = tntSolveCenter[a]; ca.x -= sx * push; tntSolveCenter[a] = ca;
                                Vector2 cb = tntSolveCenter[b]; cb.x += sx * push; tntSolveCenter[b] = cb;
                            }
                            else
                            {
                                float push = oy * 0.52f;
                                Vector2 ca = tntSolveCenter[a]; ca.y -= sy * push; tntSolveCenter[a] = ca;
                                Vector2 cb = tntSolveCenter[b]; cb.y += sy * push; tntSolveCenter[b] = cb;
                            }
                        }
                    }

                    // 2) Keep badges clear of TNT bomb icons (push outward sideways or upward, never downward over a bomb)
                    for (int a = 0; a < count; a++)
                    {
                        int idxA = tntActiveOrder[a];
                        Vector2 szA = tntTags[idxA].sizeDelta;
                        Vector2 ca = tntSolveCenter[a];
                        for (int k = 0; k < count; k++)
                        {
                            int idxK = tntActiveOrder[k];
                            Vector2 bc = tntTagRaw[idxK] + new Vector2(-10f, -13f);
                            float reqX = szA.x * 0.5f + 10.5f;
                            float reqY = szA.y * 0.5f + 13.5f;
                            float dx = ca.x - bc.x;
                            float dy = ca.y - bc.y;
                            float ox = reqX - Mathf.Abs(dx);
                            float oy = reqY - Mathf.Abs(dy);
                            if (ox <= 0f || oy <= 0f) continue;

                            if (ox <= oy * 1.15f)
                            {
                                float s = Mathf.Abs(dx) > 1.5f ? (dx >= 0f ? 1f : -1f) : (ca.x >= tntTagRaw[idxA].x ? 1f : -1f);
                                ca.x += s * ox * 0.65f;
                            }
                            else
                            {
                                ca.y += oy * 0.65f;
                            }
                        }

                        // 3) Gentle tether back toward own bomb during early iterations only; final 6 iterations enforce hard separation
                        Vector2 anchorC = tntTagRaw[idxA] + new Vector2(szA.x * 0.3f, szA.y * 0.3f);
                        if (it < 10)
                            ca = Vector2.Lerp(ca, anchorC, 0.08f);
                        Vector2 off = ca - anchorC;
                        if (off.sqrMagnitude > 68f * 68f)
                            ca = anchorC + off.normalized * 68f;
                        ca.x = Mathf.Clamp(ca.x, minX + szA.x * 0.5f, maxX - szA.x * 0.5f);
                        ca.y = Mathf.Clamp(ca.y, minY + szA.y * 0.5f, maxY - szA.y * 0.5f);
                        tntSolveCenter[a] = ca;
                    }
                }

                // 4) Final hard badge-vs-badge pass after bomb clearance so dense clusters (6+ stacks) still guarantee 0 overlaps
                for (int pass = 0; pass < 4; pass++)
                {
                    for (int a = 0; a < count; a++)
                    {
                        int idxA = tntActiveOrder[a];
                        Vector2 szA = tntTags[idxA].sizeDelta;
                        for (int b = a + 1; b < count; b++)
                        {
                            int idxB = tntActiveOrder[b];
                            Vector2 szB = tntTags[idxB].sizeDelta;
                            float minDx = (szA.x + szB.x) * 0.5f + 3.0f;
                            float minDy = (szA.y + szB.y) * 0.5f + 2.5f;
                            Vector2 d = tntSolveCenter[b] - tntSolveCenter[a];
                            float ox = minDx - Mathf.Abs(d.x);
                            float oy = minDy - Mathf.Abs(d.y);
                            if (ox <= 0f || oy <= 0f) continue;
                            if (ox <= oy)
                            {
                                float sx = d.x >= 0f ? 1f : -1f;
                                float push = ox * 0.52f;
                                Vector2 ca = tntSolveCenter[a]; ca.x = Mathf.Clamp(ca.x - sx * push, minX + szA.x * 0.5f, maxX - szA.x * 0.5f); tntSolveCenter[a] = ca;
                                Vector2 cb = tntSolveCenter[b]; cb.x = Mathf.Clamp(cb.x + sx * push, minX + szB.x * 0.5f, maxX - szB.x * 0.5f); tntSolveCenter[b] = cb;
                            }
                            else
                            {
                                float sy = d.y >= 0f ? 1f : -1f;
                                float push = oy * 0.52f;
                                Vector2 ca = tntSolveCenter[a]; ca.y = Mathf.Clamp(ca.y - sy * push, minY + szA.y * 0.5f, maxY - szA.y * 0.5f); tntSolveCenter[a] = ca;
                                Vector2 cb = tntSolveCenter[b]; cb.y = Mathf.Clamp(cb.y + sy * push, minY + szB.y * 0.5f, maxY - szB.y * 0.5f); tntSolveCenter[b] = cb;
                            }
                        }
                    }
                }
            }

            bool instant = Save.D != null && Save.D.rm;
            float smooth = 1f - Mathf.Exp(-24f * Mathf.Min(0.05f, Time.unscaledDeltaTime));
            for (int m = 0; m < count; m++)
            {
                int idx = tntActiveOrder[m];
                Vector2 sz = tntTags[idx].sizeDelta;
                Vector2 cOff = new Vector2(sz.x * 0.3f, sz.y * 0.3f);
                Vector2 center = tntSolveCenter[m];
                center.x = Mathf.Clamp(center.x, minX + sz.x * 0.5f, maxX - sz.x * 0.5f);
                center.y = Mathf.Clamp(center.y, minY + sz.y * 0.5f, maxY - sz.y * 0.5f);
                Vector2 target = center - cOff;
                Vector2 rawDelta = tntTagRaw[idx] - tntTagPrevRaw[idx];
                tntTagPrevRaw[idx] = tntTagRaw[idx];

                if (!tntTagHasPlaced[idx] || instant)
                {
                    tntTagPlaced[idx] = target;
                    tntTagHasPlaced[idx] = true;
                }
                else
                {
                    // Carry raw camera motion immediately without lag, then ease separation delta with deadband so steady frames have 0 jitter
                    Vector2 cur = tntTagPlaced[idx] + rawDelta;
                    Vector2 diff = target - cur;
                    tntTagPlaced[idx] = diff.sqrMagnitude <= 0.16f ? cur : cur + diff * smooth;
                }
                tntTags[idx].anchoredPosition = tntTagPlaced[idx];
            }
        }

        // U-181(2): True iff every live TNT in the screen cluster at tagScreen is occluded behind building colliders
        static bool IsTntClusterFullyOccluded(Vector2 tagScreen)
        {
            var cam = Camera.main;
            if (cam == null) return false;
            var roots = Fx.LiveTntRoots;
            if (roots.Count == 0 && Fx.I != null) Fx.I.SyncTntXrayGhosts();
            if (roots.Count == 0) return false;

            Transform leadRoot = null;
            Transform leadArt = null;
            float bestD = 12f * Mathf.Max(1f, UI.Scale);
            for (int r = 0; r < roots.Count; r++)
            {
                var tr = roots[r];
                if (tr == null || !tr.gameObject.activeInHierarchy) continue;
                var art = tr.Find("art");
                if (art == null || !art.gameObject.activeSelf) continue;
                Vector3 corner = cam.WorldToScreenPoint(art.TransformPoint(0.42f, 0.34f, 0f));
                if (corner.z <= 0f) continue;
                float d = Vector2.Distance(new Vector2(corner.x, corner.y), tagScreen);
                if (d < bestD) { bestD = d; leadRoot = tr; leadArt = art; }
            }
            if (leadRoot == null || leadArt == null) return false;

            Vector3 camPos = cam.transform.position;
            Vector3 leadScr = cam.WorldToScreenPoint(leadRoot.position);
            Vector2 lead2 = new Vector2(leadScr.x, leadScr.y);
            float clusterR = 28f * UI.Scale;

            // Check lead + every cluster member within 28 pt; if ANY is unoccluded, cluster stays red
            bool checkedAny = false;
            for (int r = 0; r < roots.Count; r++)
            {
                var tr = roots[r];
                if (tr == null || !tr.gameObject.activeInHierarchy) continue;
                bool isLead = tr == leadRoot;
                if (!isLead)
                {
                    Vector3 s = cam.WorldToScreenPoint(tr.position);
                    if (s.z <= 0f || Vector2.Distance(new Vector2(s.x, s.y), lead2) > clusterR) continue;
                }
                checkedAny = true;
                Vector3 testPt = isLead ? leadArt.position : tr.position;
                Vector3 delta = testPt - camPos;
                float dist = delta.magnitude;
                float margin = isLead ? 0.12f : 0.36f;
                if (dist <= margin + 0.05f) return false;
                if (!Physics.Raycast(camPos, delta / dist, dist - margin))
                    return false; // At least one TNT in this cluster is visible
            }
            return checkedAny;
        }

        // the Ball reticle at a screen point; bad = a refused tap (red); n = swings left
        public void Reticle(bool on, Vector2 screen, bool bad, int n)
        {
            if (retR == null) return;
            if (retR.gameObject.activeSelf != on) retR.gameObject.SetActive(on);
            if (!on) { retShakeT = -1f; return; }
            Vector2 p;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, null, out p);
            retPos = p;
            if (retShakeT < 0f) retR.anchoredPosition = p;
            if (bad != retBadNow)
            {
                retBadNow = bad;
                var c = bad ? C.Hex("#FF5A3C") : Color.white;
                retRing.color = c;
                foreach (var l in retLines) if (l != null) l.color = c;
            }
            string s = n.ToString();
            if (retN.text != s) retN.text = s;
        }
        public void RetShake() { retShakeT = 0f; }

        static Sprite bandSpr, ringSpr;
        // 0 -> 1 over the bottom 22 %, 1 -> 0 over the top 22 % (web: the banner's linear-gradient)
        static Sprite BandSprite()
        {
            if (bandSpr != null) return bandSpr;
            const int h = 64;
            var t = new Texture2D(4, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[4 * h];
            for (int y = 0; y < h; y++)
            {
                float v = (y + 0.5f) / h, a = v < 0.22f ? v / 0.22f : v > 0.78f ? (1f - v) / 0.22f : 1f;
                for (int x = 0; x < 4; x++) px[y * 4 + x] = new Color(1f, 1f, 1f, a);
            }
            t.SetPixels(px); t.Apply();
            bandSpr = Sprite.Create(t, new Rect(0, 0, 4, h), new Vector2(0.5f, 0.5f));
            return bandSpr;
        }
        // the reticle ring over 78 css px: ink 36-39 px from the centre, white 32-36, ink 29-32 (web border + box-shadows)
        static Sprite RingSprite()
        {
            if (ringSpr != null) return ringSpr;
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            var ink = C.Hex("#2B2140");
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f) * 39f;
                    float a = Mathf.Clamp01((39f - d) * 1.6f) * Mathf.Clamp01((d - 29f) * 1.6f);
                    var c = d > 36f || d < 32f ? ink : Color.white;
                    px[y * n + x] = new Color(c.r, c.g, c.b, a);
                }
            t.SetPixels(px); t.Apply();
            ringSpr = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return ringSpr;
        }

        public void Flash(float a) { flashV = Mathf.Max(flashV, Mathf.Min(Save.D.rm ? 0.10f : 0.22f, a)); }
        public void Vignette(bool on) { vignetteTarget = on ? new Color(0.05f, 0.03f, 0.1f, 0.50f) : baseVignette; }

        static bool IsBoosterCaption(string s)
        {
            return s == "CLANG!" || s == "SMASH!" || s == "STRIKE!";
        }

        public void Caption(string s)
        {
            if (IsBoosterCaption(s))
            {
                if (boostCaptionT == null) return;
                // U-249(2): only one center callout visible at a time
                if (captionCo != null) { UI.Stop(captionCo); captionCo = null; }
                if (captionT != null) { captionT.text = ""; captionT.transform.localScale = Vector3.one; captionT.transform.localRotation = Quaternion.identity; }
                if (boostCaptionCo != null) { UI.Stop(boostCaptionCo); boostCaptionCo = null; }
                boostCaptionCo = UI.Run(BoostCaptionRun(s, meterTargetPct));
                return;
            }
            // U-249(2): while a booster callout ("STRIKE!"/"SMASH!"/"CLANG!") is active, do not draw "TIMBER!" over it (slow-mo & voice stay untouched)
            if (boostCaptionCo != null) return;
            if (captionT != null)
            {
                if (captionCo != null) { UI.Stop(captionCo); captionCo = null; }
                captionCo = UI.Run(CaptionRun(s));
            }
        }

        // U-171(3) / U-201 / U-227 / U-249(3): Scale booster callout ("SMASH!" / "STRIKE!" / "CLANG!") size & intensity by actual % dealt,
        // and fade Text.color.a directly through CartoonOutline's overlap-compensated alpha so face & outline fade together without a dark silhouette
        IEnumerator BoostCaptionRun(string s, float basePct)
        {
            var ct = boostCaptionT;
            if (ct == null) yield break;
            ct.text = "";
            yield return new WaitForSecondsRealtime(0.05f);
            if (ct == null) yield break;
            UI.HideToast();
            bool isClang = s == "CLANG!";
            float peakGain = 0f;
            {
                float live = meterTargetPct;
                if (activeGame != null && activeGame.sim != null) live = Mathf.Max(live, activeGame.sim.Score());
                peakGain = Mathf.Max(0f, (live - basePct) * 100f);
            }
            float curScale = (isClang || peakGain < 5f) ? 0.58f : (peakGain < 15f ? 0.86f : 1.10f);
            Color curCol = isClang ? C.Hex("#D8E2EE") : (peakGain < 5f ? C.Hex("#FFE09A") : (peakGain < 15f ? C.Timber : C.Hex("#FFF05A")));
            float curTilt = Save.D.rm ? 0f : ((isClang || peakGain < 5f) ? 0f : (peakGain < 15f ? -1.6f : -2.4f));

            ct.text = s; ct.color = curCol;
            if (boostCaptionCg != null) boostCaptionCg.alpha = 1f;
            yield return UI.Tween(0.72f, x =>
            {
                if (ct == null) return;
                float live = meterTargetPct;
                if (activeGame != null && activeGame.sim != null) live = Mathf.Max(live, activeGame.sim.Score());
                float g = Mathf.Max(0f, (live - basePct) * 100f);
                if (g > peakGain) peakGain = g;

                float tScale = (isClang || peakGain < 5f) ? 0.58f : (peakGain < 15f ? 0.86f : 1.10f);
                Color tCol = isClang ? C.Hex("#D8E2EE") : (peakGain < 5f ? C.Hex("#FFE09A") : (peakGain < 15f ? C.Timber : C.Hex("#FFF05A")));
                float tTilt = Save.D.rm ? 0f : ((isClang || peakGain < 5f) ? 0f : (peakGain < 15f ? -1.6f : -2.4f));

                float k = 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime);
                curScale = Mathf.Lerp(curScale, tScale, k);
                curCol = Color.Lerp(curCol, tCol, k);
                curTilt = Mathf.Lerp(curTilt, tTilt, k);

                float p = UI.PopIn(Mathf.Min(1f, x / 0.20f)) * curScale;
                ct.transform.localScale = Vector3.one * p;
                ct.transform.localRotation = Quaternion.Euler(0, 0, curTilt * (1f - x));
                float a = x < 0.74f ? 1f : Mathf.Clamp01(1f - (x - 0.74f) / 0.26f);
                ct.color = new Color(curCol.r, curCol.g, curCol.b, a);
                if (boostCaptionCg != null) boostCaptionCg.alpha = 1f;
            });
            if (ct != null) { ct.text = ""; ct.transform.localScale = Vector3.one; ct.transform.localRotation = Quaternion.identity; }
            if (boostCaptionCg != null) boostCaptionCg.alpha = 1f;
            boostCaptionCo = null;
        }
        IEnumerator CaptionRun(string s)
        {
            var ct = captionT;
            if (ct == null) { captionCo = null; yield break; }
            ct.text = s; ct.color = C.Timber;
            yield return UI.Tween(0.95f, x =>
            {
                if (ct == null) return;
                float p = UI.PopIn(Mathf.Min(1f, x / 0.46f));
                ct.transform.localScale = Vector3.one * p;
                ct.transform.localRotation = Quaternion.Euler(0, 0, Save.D.rm ? 0f : -2.6f * (1f - x));
                ct.color = new Color(C.Timber.r, C.Timber.g, C.Timber.b, x < 0.72f ? 1f : Mathf.Clamp01(1f - (x - 0.72f) / 0.28f));
            });
            if (ct != null) { ct.text = ""; ct.transform.localRotation = Quaternion.identity; }
            captionCo = null;
        }

        void Update()
        {
            if (flash != null) { flashV *= Mathf.Pow(0.006f, Time.unscaledDeltaTime); flash.color = new Color(1, 0.96f, 0.84f, flashV); }
            if (vignette != null) vignette.color = Color.Lerp(vignette.color, vignetteTarget, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
            // U-61b: the reticle's pulse (web bret, off under Reduce motion) and the refused-tap shake (web bshake, 0.3 s)
            if (retR != null && retR.gameObject.activeSelf)
            {
                float sx = 0f;
                if (retShakeT >= 0f)
                {
                    retShakeT += Time.unscaledDeltaTime;
                    float x = retShakeT / 0.3f;
                    if (x >= 1f) retShakeT = -1f;
                    else sx = x < 0.25f ? -8f * x / 0.25f : x < 0.75f ? Mathf.Lerp(-8f, 8f, (x - 0.25f) / 0.5f) : 8f * (1f - x) / 0.25f;
                }
                retR.anchoredPosition = retPos + new Vector2(sx, 0f);
                float pul = Save.D.rm || retShakeT >= 0f ? 0f : 0.04f * (1f - Mathf.Cos(Time.unscaledTime * Mathf.PI * 2f / 1.2f));
                retR.localScale = Vector3.one * (1f + pul);
            }
            if (meter != null && meter.gameObject.activeSelf && meterShownPct != meterTargetPct)
            {
                if (Mathf.Abs(meterTargetPct - meterShownPct) <= 0.002f) meterShownPct = meterTargetPct;
                else meterShownPct = Mathf.Lerp(meterShownPct, meterTargetPct, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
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
            // U-77e / U-77c / U-131c(2): keep bottom hint synced to Game.phase AND hide TNT X-ray silhouettes during BLAST/collapse!
            if (root != null)
            {
                if (activeGame == null) { var gs = GetComponentsInChildren<Game>(); if (gs.Length > 0) activeGame = gs[gs.Length - 1]; }
                SetXraySuppress(activeGame != null && activeGame.phase != Game.Phase.Plan);
                RefreshPlaceHint();
            }
            // U-77c: clear armed booster visual pulse (static gold highlight under Reduce Motion)
            if (chipLive.Count > 0)
            {
                float cw = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5.8f);
                foreach (var key in chipLive)
                {
                    if (chipFrame.TryGetValue(key, out var fr) && fr != null)
                        fr.rectTransform.localScale = Vector3.one * (Save.D.rm ? 1.06f : (1.03f + 0.055f * cw));
                    if (chipGlow.TryGetValue(key, out var gl) && gl != null)
                    {
                        gl.rectTransform.localScale = Vector3.one * (Save.D.rm ? 1.0f : (1.02f + 0.12f * cw));
                        gl.color = new Color(1f, 0.86f, 0.28f, Save.D.rm ? 0.72f : Mathf.Lerp(0.45f, 0.92f, cw));
                    }
                }
            }
            // U-77c: subtle 3x fast-forward pulse (off under Reduce Motion)
            if (ffR != null && ffR.gameObject.activeSelf)
                ffR.localScale = Save.D.rm ? Vector3.one : Vector3.one * (1f + 0.03f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6.4f)));
        }

        // U-183(1): keep the compact roof shield visible throughout Plan phase (hiding cleanly on BLAST / collapse / Build)
        // Runs after Game.Update -> Game.KeepHud so orange damage % pills (pct > 0) are always preserved untouched.
        void LateUpdate()
        {
            if (root == null || tagLayer == null || activeGame == null || activeGame.sim == null) return;
            LayoutTntTags();
            if (activeGame.sim.keepCount == 0) return;

            bool inPlan = activeGame.phase == Game.Phase.Plan && Visible;
            if (inPlan)
            {
                if (cityBackdrop == null) cityBackdrop = GetComponent<CityBackdrop>();
                var cam = Camera.main;
                if (cityBackdrop != null && cam != null)
                {
                    cityBackdrop.FillKeepRoofWorlds(activeGame.sim, keepRoofWorlds);
                    bool rm = Save.D != null && Save.D.rm;
                    for (int i = 0; i < keepRoofWorlds.Count; i++)
                    {
                        if (i < keepTagPct.Count && keepTagPct[i] > 0) continue;   // preserve live damage % pill
                        var s = cam.WorldToScreenPoint(keepRoofWorlds[i]);
                        if (s.z > 0f)
                        {
                            KeepTag(i, true, new Vector2(s.x, s.y), 0);
                            if (i < keepTags.Count && keepTags[i] != null)
                            {
                                // U-267(b): dim shield badge when the blue building is hidden behind a foreground tower so it does not look pasted onto the tower
                                bool occ = cityBackdrop.IsKeepZoneOccluded(i, cam);
                                if (i < keepTagCg.Count && keepTagCg[i] != null)
                                    keepTagCg[i].alpha = occ ? 0.42f : 1f;
                                if (i < keepTagCore.Count && keepTagCore[i] != null)
                                    keepTagCore[i].color = occ ? C.Hex("#68B4FF") : C.Hex("#1E78FF");
                                keepTags[i].localScale = occ ? Vector3.one * 0.88f : Vector3.one;
                                if (!rm && !occ)
                                {
                                    float bob = 1.6f * Mathf.Sin(Time.unscaledTime * 2.8f + i * 0.9f);
                                    keepTags[i].anchoredPosition += new Vector2(0f, bob);
                                }
                            }
                        }
                        else if (i < keepTags.Count && keepTags[i] != null && keepTags[i].gameObject.activeSelf)
                        {
                            keepTags[i].gameObject.SetActive(false);
                        }
                    }
                }
            }
            else
            {
                // Hide undamaged blue roof shields immediately on BLAST, collapse, booster swing, Build, or Done
                for (int i = 0; i < keepTags.Count; i++)
                {
                    if (i < keepTagPct.Count && keepTagPct[i] <= 0 && keepTags[i] != null && keepTags[i].gameObject.activeSelf)
                        keepTags[i].gameObject.SetActive(false);
                }
            }
        }

        public void Hide(bool h) { if (cg != null) { cg.alpha = h ? 0 : 1; cg.blocksRaycasts = !h; } }
        public void ClearFx()
        {
            if (boostCaptionCo != null) { UI.Stop(boostCaptionCo); boostCaptionCo = null; }
            if (captionCo != null) { UI.Stop(captionCo); captionCo = null; }
            if (tntPulseCo != null) { UI.Stop(tntPulseCo); tntPulseCo = null; }
            if (boostCaptionT != null) boostCaptionT.text = "";
            if (captionT != null) captionT.text = "";
            if (activeBoostPopCo != null) { UI.Stop(activeBoostPopCo); activeBoostPopCo = null; }
            activeBoostPop = null; activeBoostPopTotal = 0;
            for (int i = 0; i < fxCoros.Count; i++) UI.Stop(fxCoros[i]);
            fxCoros.Clear();
            for (int i = 0; i < fxLayers.Count; i++)
                if (fxLayers[i] != null) Destroy(fxLayers[i]);
            fxLayers.Clear();
        }
        public void Teardown() { SetXraySuppress(false); ClearFx(); activeGame = null; chipLive.Clear(); if (root != null) Destroy(root.gameObject); root = null; }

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
            bool trackHudFx = root != null && target == coinPill;
            // U-204 (test-20261223-0305 §3): Parent HUD-bound collapse coins under Hud.root so Hud.Hide(true) hides them cleanly when CLEARED!/OOPS! opens
            var parentRt = trackHudFx ? root : UI.root;
            var c = UI.Img("fly", parentRt, "ic-coin-gold");
            c.type = UnityEngine.UI.Image.Type.Simple; c.preserveAspect = true; c.raycastTarget = false;
            c.rectTransform.sizeDelta = new Vector2(30, 30);
            if (trackHudFx)
            {
                c.rectTransform.SetAsLastSibling();
                fxLayers.Add(c.gameObject);
            }
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRt, screenFrom, null, out var p0);
            var wTo = target.TransformPoint(target.rect.center);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRt, RectTransformUtility.WorldToScreenPoint(null, wTo), null, out var p1);
            var mid = (p0 + p1) * 0.5f + new Vector2(UnityEngine.Random.Range(-40f, 40f), 60f);
            var co = UI.Run(FlyRun(c, target, trackHudFx, p0, mid, p1, onHit));
            if (trackHudFx) fxCoros.Add(co);
        }

        IEnumerator FlyRun(UnityEngine.UI.Image c, RectTransform target, bool trackHudFx, Vector2 a, Vector2 b, Vector2 d, Action onHit)
        {
            var go = c != null ? c.gameObject : null;
            yield return UI.Tween(0.42f, x =>
            {
                if (c == null) return;
                if (target == null)
                {
                    Destroy(c.gameObject);
                    return;
                }
                float u = 1 - x;
                c.rectTransform.anchoredPosition = u * u * a + 2 * u * x * b + x * x * d;
                c.transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, x);
            });
            if (trackHudFx && go != null) fxLayers.Remove(go);
            if (c != null) Destroy(c.gameObject);
            if (target != null) onHit?.Invoke();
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
