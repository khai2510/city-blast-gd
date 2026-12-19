// Pixel-accurate Unity-native screens matching all Approved Design Demos:
// - Home: Option 1 Final (clean sky diorama, illustrated CITY BLAST! logo, glossy blue AREA pill + builder avatar,
//   clean cream coin pill + green "+", blue rounded-square Settings + 4 side rail buttons CHEST/TASKS/DAILY/BOOSTS,
//   golden PLAY top tab over chunky green-gold LEVEL N CTA, flat edge-to-edge 3-tab dock SHOP · HOME · MAP).
// - City Map: Full-bleed scrollable illustrated coastal world map with S-curve road, glowing green+gold active node,
//   white name pills centered beneath each unlocked node, glossy blue "<" back button, tall wide CITY MAP ribbon.
// - Shop: Clean hybrid-casual Booster & Daily Gift shop on the 3-tab dock (permanent stat Upgrades tab removed).
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class Screens : MonoBehaviour
    {
        public static Screens I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; }

        RectTransform home, map, settings, shop;
        UnityEngine.UI.Text homeCoins, playLevelTxt, mapCoins, shopCoins, areaText;
        UnityEngine.UI.Image playImg, dailyRedDot;
        readonly List<Action> refreshers = new List<Action>();

        void Awake() { I = this; }

        // ---------------------------------------------------------------- studio card (cold start)
        public IEnumerator Studio()
        {
            var r = UI.Full("studio", UI.root);
            var bg = UI.Rect("bg", r, C.Hex("#18243D")); UI.Stretch(bg.rectTransform);
            var glow = UI.Img("glow", r, null, C.Hex("#26386A"));
            UI.Place(glow.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(640, 640));
            glow.sprite = Sprite.Create(Radial(), new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            glow.raycastTarget = false;

            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            var logo = UI.Img("logo", col, "Home/studio-logo");
            logo.type = UnityEngine.UI.Image.Type.Simple;
            logo.preserveAspect = true;
            logo.raycastTarget = false;
            UI.Place(logo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260, 260));

            var cg = r.gameObject.AddComponent<CanvasGroup>();
            logo.color = new Color(1, 1, 1, 0);
            float t0 = Time.unscaledTime;
            yield return new WaitForSecondsRealtime(0.06f);
            yield return UI.Tween(0.56f, x =>
            {
                logo.color = new Color(1, 1, 1, x);
                logo.transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, UI.OutCubic(x));
            });
            while (Time.unscaledTime - t0 < 1.2f) yield return null;
            yield return UI.Tween(0.32f, x => cg.alpha = 1 - x);
            Destroy(r.gameObject);
        }

        static Texture2D Radial()
        {
            var t = new Texture2D(64, 64);
            var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 32f;
                    px[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01(1 - d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        public void Refresh() { foreach (var f in refreshers) f(); }

        // ---------------------------------------------------------------- Home (Option 1 Final — Pixel-Accurate)
        public void ShowHome()
        {
            HideAll();
            AudioMan.I.Music("menu");
            if (home == null) BuildHome();
            home.gameObject.SetActive(true);
            Refresh();
        }

        public void HideAll()
        {
            foreach (var r in new[] { home, map, settings, shop })
                if (r != null) r.gameObject.SetActive(false);
        }

        public bool HomeVisible { get { return home != null && home.gameObject.activeSelf; } }
        public RectTransform HomeCoinPill;

        void BuildHome()
        {
            home = UI.Full("home", UI.root);
            home.SetAsFirstSibling();

            // Full-bleed atmospheric backdrop (covers wide tablets cleanly)
            var backdrop = UI.Img("backdrop", home, "Home/e1-plate-864x1536", new Color(0.75f, 0.88f, 1f, 1f));
            backdrop.type = UnityEngine.UI.Image.Type.Simple;
            backdrop.raycastTarget = false;
            backdrop.rectTransform.anchorMin = backdrop.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            backdrop.rectTransform.sizeDelta = new Vector2(864, 1536);
            backdrop.gameObject.AddComponent<PlateCover>().alwaysCover = true;

            // Main Option 1 clean sunlit 4-way diorama plate (includes warm brick building + scaffolding + crane + taxi + open sky!)
            var plate = UI.Node("plate", home);
            plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 0.5f);
            plate.pivot = new Vector2(0.5f, 0.5f);
            plate.sizeDelta = new Vector2(864, 1536);
            plate.gameObject.AddComponent<PlateCover>();

            var bg = UI.Img("bg", plate, "Home/e1-plate-864x1536");
            bg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Stretch(bg.rectTransform);
            bg.raycastTarget = true;

            // Safe foreground column
            var col = UI.SafeColumn("col", home, UI.MaxContentWidth);

            // ---------------- TOP BAR (Generous safe top margin -26px for iOS Dynamic Island / Android status bar!) ----------------
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1);
            top.anchorMax = new Vector2(1, 1);
            top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26);
            top.sizeDelta = new Vector2(0, 62);

            // Interactive glossy sky-blue Area pill (tapping opens City Map cleanly; compact margins so 393px top bar has >=24px gap!)
            var areaPill = UI.Img("areaPill", top, "ui-pill-area");
            UI.Place(areaPill.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(134, 40), new Vector2(0, 0.5f));
            var areaBtn = areaPill.gameObject.AddComponent<UnityEngine.UI.Button>();
            areaBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            areaBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); ShowMap(); });
            areaText = UI.Txt("t", areaPill.transform, "AREA 1  ·  1/10", 15, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.0f);
            areaText.font = UI.bodyBold;
            areaText.resizeTextForBestFit = true; areaText.resizeTextMinSize = 12; areaText.resizeTextMaxSize = 15;
            UI.Stretch(areaText.rectTransform, 20f, 4f, 8f, 2f);

            // Larger circular friendly builder portrait overlapping left edge of Area pill
            var av = UI.Img("avatar", top, "hm-avatar-v3");
            av.type = UnityEngine.UI.Image.Type.Simple; av.preserveAspect = true; av.raycastTarget = false;
            UI.Place(av.rectTransform, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(56, 56), new Vector2(0, 0.5f));

            // Clean warm-cream Coin Pill (NO heavy navy border) + embedded glossy green "+" button!
            homeCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-64, 0), out HomeCoinPill, showPlus: true, onPlus: ShowShop);

            // Glossy sky-blue rounded-square Settings button with crisp pure-white gear icon
            var gearBg = UI.Img("gear", top, "ui-sq-blue");
            UI.Place(gearBg.rectTransform, new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(46, 46), new Vector2(1, 0.5f));
            var gearBtn = gearBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            gearBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            gearBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); ShowSettings(null); });
            var gearIc = UI.Img("ic", gearBg.transform, "ui-ic-white-gear");
            gearIc.type = UnityEngine.UI.Image.Type.Simple; gearIc.preserveAspect = true; gearIc.raycastTarget = false;
            UI.Stretch(gearIc.rectTransform, 9f, 9f, 9f, 9f);

            // ---------------- ILLUSTRATED "CITY BLAST!" LOGO (Over clean open blue sky!) ----------------
            var logoImg = UI.Img("logo", col, "logo-city-blast");
            logoImg.type = UnityEngine.UI.Image.Type.Simple;
            logoImg.preserveAspect = true;
            logoImg.raycastTarget = false;
            UI.Place(logoImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -94), new Vector2(314, 146), new Vector2(0.5f, 1f));

            // ---------------- SIDE RAIL BUTTONS (Removed duplicate TASKS / fake permanent red dot! Dynamic dot ONLY on unclaimed DAILY!) ----------------
            HomeSideSquare(col, "CHEST", "ic-chest", new Vector2(0, 0.60f), new Vector2(14, 0), new Vector2(0, 0.5f), showRedDot: false, onClick: OnChestTap, out _);
            HomeSideSquare(col, "DAILY", "ic-daily", new Vector2(1, 0.60f), new Vector2(-14, 0), new Vector2(1, 0.5f), showRedDot: true, onClick: OnDailyTap, out dailyRedDot);
            HomeSideSquare(col, "BOOSTS", "ic-sky", new Vector2(1, 0.48f), new Vector2(-14, 0), new Vector2(1, 0.5f), showRedDot: false, onClick: ShowShop, out _);

            // ---------------- PRIMARY CTA: Notched Golden "PLAY" Ribbon Tab + Pill-Rounded Glossy Green-Gold "LEVEL N" (Optical lift +3px!) ----------------
            var playWrap = UI.Node("playWrap", col);
            UI.Place(playWrap, new Vector2(0.5f, 0), new Vector2(0, 118), new Vector2(262, 98), new Vector2(0.5f, 0));

            var playBtn = UI.Btn("play", playWrap, "ui-btn-play-green", null, 0, () => App.I.PlayLevel(Save.D.level));
            playImg = playBtn.targetGraphic as UnityEngine.UI.Image;
            UI.Place((RectTransform)playBtn.transform, new Vector2(0.5f, 0), Vector2.zero, new Vector2(256, 80), new Vector2(0.5f, 0));

            playLevelTxt = UI.Txt("lvl", playBtn.transform, "LEVEL 1", 34, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#135E24"), 3.8f);
            playLevelTxt.font = UI.bodyBold;
            UI.Stretch(playLevelTxt.rectTransform, 18f, 12f, 18f, 8f); // Optical lift onto lit top face!
            var playOutline = playLevelTxt.GetComponent<CartoonOutline>();

            // Overlapping notched golden ribbon tab locked cleanly onto top rim of pill CTA
            var playTab = UI.Img("playTab", playWrap, "ui-badge-play-tab");
            playTab.type = UnityEngine.UI.Image.Type.Simple;
            playTab.raycastTarget = false;
            UI.Place(playTab.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -5), new Vector2(114, 30), new Vector2(0.5f, 1f));
            var playTabTxt = UI.Txt("t", playTab.transform, "PLAY", 15, C.Hex("#5E3104"), true, TextAnchor.MiddleCenter);
            playTabTxt.font = UI.bodyBold;
            UI.Stretch(playTabTxt.rectTransform, 6f, 4f, 6f, 2f);

            // Flat edge-to-edge 3-tab bottom navigation dock (SHOP · HOME · MAP — ZERO Upgrades tab!)
            TabBar(home, 1);

            refreshers.Add(() =>
            {
                homeCoins.text = Save.D.coins.ToString("N0");
                int n = Save.D.level + 1;
                int area = (Save.D.level / 10) + 1;
                int inArea = (Save.D.level % 10) + 1;
                if (areaText != null) areaText.text = "AREA " + area + "  ·  " + inArea + "/10";
                if (dailyRedDot != null) dailyRedDot.gameObject.SetActive(Save.D.shop.foDay != DateTime.Now.ToString("yyyy-MM-dd"));
                var li = App.I.Info(Save.D.level);
                bool isBoss = li != null && li.boss;
                bool isHard = li != null && li.hard && !isBoss;
                playLevelTxt.text = "LEVEL " + n;
                playTabTxt.text = isBoss ? "BOSS" : isHard ? "HARD" : "PLAY";
                playTabTxt.color = isBoss ? C.BossOl : isHard ? C.HardOl : C.Hex("#5E3104");
                playImg.sprite = UI.S(isBoss ? "btn-boss" : isHard ? "btn-hard" : "ui-btn-play-green");
                if (playOutline != null)
                {
                    playOutline.outlineColor = isBoss ? C.BossOl : isHard ? C.HardOl : C.Hex("#135E24");
                    playLevelTxt.SetVerticesDirty();
                }
            });
        }

        public static UnityEngine.UI.Text BuildCleanCoinPill(Transform parent, Vector2 anchor, Vector2 pos, out RectTransform pillRt, bool showPlus, Action onPlus)
        {
            var pill = UI.Img("coinPill", parent, "ui-pill-cream");
            pillRt = pill.rectTransform;
            float w = showPlus ? 126f : 110f;
            UI.Place(pillRt, anchor, pos, new Vector2(w, 40f), new Vector2(anchor.x, 0.5f));

            var ci = UI.Img("ic", pillRt, "ic-coin-gold");
            ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            UI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(-2, 0), new Vector2(38, 38), new Vector2(0, 0.5f));

            var tx = UI.Txt("n", pillRt, Save.D.coins.ToString("N0"), 19, C.Ink, true, TextAnchor.MiddleCenter);
            tx.font = UI.bodyBold;
            tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 14; tx.resizeTextMaxSize = 19;
            UI.Stretch(tx.rectTransform, 34f, 2f, showPlus ? 34f : 12f, 2f);

            if (showPlus)
            {
                var pBg = UI.Img("plus", pillRt, "ui-btn-plus");
                UI.Place(pBg.rectTransform, new Vector2(1, 0.5f), new Vector2(-5, 0), new Vector2(30, 30), new Vector2(1, 0.5f));
                var pb = pBg.gameObject.AddComponent<UnityEngine.UI.Button>();
                pb.navigation = new Navigation { mode = Navigation.Mode.None };
                pb.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onPlus?.Invoke(); });
                var pIc = UI.Img("ic", pBg.transform, "ui-ic-white-plus");
                pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                UI.Stretch(pIc.rectTransform, 5f, 5f, 5f, 5f);
            }
            return tx;
        }

        void HomeSideSquare(Transform parent, string label, string iconSprite, Vector2 anchor, Vector2 pos, Vector2 pivot, bool showRedDot, Action onClick, out UnityEngine.UI.Image dotImg)
        {
            dotImg = null;
            var frame = UI.Img("side_" + label, parent, "ui-sq-blue");
            UI.Place(frame.rectTransform, anchor, pos, new Vector2(72, 72), pivot);
            // Soft downward contact shadow so side buttons detach crisply from the sunlit diorama!
            var sh = frame.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0.05f, 0.12f, 0.28f, 0.36f);
            sh.effectDistance = new Vector2(0f, -4f);

            var btn = frame.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.navigation = new Navigation { mode = Navigation.Mode.None };
            btn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); Services.Haptics.Play("ui_tap"); onClick?.Invoke(); });

            var ic = UI.Img("ic", frame.transform, iconSprite);
            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
            UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(44, 44), new Vector2(0.5f, 1f));

            // Crisp soft shadow instead of muddy heavy stroke on small 12px side-rail label
            var t = UI.Txt("t", frame.transform, label, 12, Color.white, true, TextAnchor.MiddleCenter);
            t.font = UI.bodyBold;
            var tSh = t.gameObject.AddComponent<Shadow>();
            tSh.effectColor = new Color(0.04f, 0.10f, 0.28f, 0.78f);
            tSh.effectDistance = new Vector2(0f, -1.5f);
            UI.Place(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(64, 16), new Vector2(0.5f, 0f));

            if (showRedDot)
            {
                dotImg = UI.Img("dot", frame.transform, "ui-dot-red");
                dotImg.type = UnityEngine.UI.Image.Type.Simple; dotImg.preserveAspect = true; dotImg.raycastTarget = false;
                UI.Place(dotImg.rectTransform, new Vector2(1, 1), new Vector2(3, 3), new Vector2(16, 16), new Vector2(1, 1));
            }
        }

        void OnChestTap()
        {
            int prog = Save.D.level % 5;
            UI.Toast("Level Chest: " + prog + "/5 levels cleared (+" + Economy.ChestCoins + " coins at 5/5!)");
        }

        void OnDailyTap()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (Save.D.shop.foDay == today) { UI.Toast("Daily gift claimed! Come back tomorrow."); return; }
            Save.D.shop.foDay = today;
            Save.D.coins += Economy.DailyCoins;
            Save.Write();
            AudioMan.I.Sfx("coin", 0.8f);
            Refresh();
            UI.Toast("Daily Gift: +" + Economy.DailyCoins + " Coins!");
        }

        // Compact sleek edge-to-edge dark-navy dock (~88px w/ iOS Home Indicator safe clearance!)
        void TabBar(RectTransform parent, int active)
        {
            var bar = UI.Img("tabbar", parent, "ui-tabbar-flat");
            bar.rectTransform.anchorMin = new Vector2(0, 0);
            bar.rectTransform.anchorMax = new Vector2(1, 0);
            bar.rectTransform.pivot = new Vector2(0.5f, 0);
            bar.rectTransform.anchoredPosition = Vector2.zero;
            bar.rectTransform.sizeDelta = new Vector2(0, 88);

            var inner = UI.Node("inner", bar.transform);
            UI.Stretch(inner);
            var col = inner.gameObject.AddComponent<SafeColumnFitter>();
            col.maxWidth = UI.MaxContentWidth;
            col.ApplyNow();

            string[] icons = { "ic-shop-stall", "ic-home-v3", "tab-map" };
            string[] names = { "SHOP", "HOME", "MAP" };
            float w = 1f / 3f;
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                bool isAct = i == active;
                var cell = UI.Node("tab" + i, inner);
                cell.anchorMin = new Vector2(i * w, 0);
                cell.anchorMax = new Vector2((i + 1) * w, 1);
                cell.offsetMin = new Vector2(isAct ? 5 : 0, 0);
                cell.offsetMax = new Vector2(isAct ? -5 : 0, isAct ? 12 : 0);

                if (isAct)
                {
                    var on = UI.Img("on", cell, "ui-tab-on-gold");
                    UI.Stretch(on.rectTransform);
                }

                var hit = cell.gameObject.AddComponent<UnityEngine.UI.Image>();
                hit.color = new Color(0, 0, 0, 0);
                var btn = cell.gameObject.AddComponent<UnityEngine.UI.Button>();
                btn.navigation = new Navigation { mode = Navigation.Mode.None };
                btn.onClick.AddListener(() =>
                {
                    AudioMan.I.Sfx("tap", 0.6f);
                    Services.Haptics.Play("ui_tap");
                    if (k == 0) ShowShop();
                    else if (k == 1) ShowHome();
                    else ShowMap();
                });

                var ic = UI.Img("ic", cell, icons[i]);
                ic.type = UnityEngine.UI.Image.Type.Simple;
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                float icSz = isAct ? 58f : 50f;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, isAct ? -2 : -5), new Vector2(icSz, icSz), new Vector2(0.5f, 1f));

                var t = UI.Txt("t", cell, names[i], 13, isAct ? C.Hex("#15284E") : Color.white, true, TextAnchor.MiddleCenter);
                t.font = UI.bodyBold;
                if (!isAct)
                {
                    var tSh = t.gameObject.AddComponent<Shadow>();
                    tSh.effectColor = new Color(0.03f, 0.08f, 0.22f, 0.72f);
                    tSh.effectDistance = new Vector2(0f, -1.5f);
                }
                UI.Place(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 15), new Vector2(110, 18), new Vector2(0.5f, 0f));
            }
        }

        // ---------------------------------------------------------------- City Map (Seamless Single-Plate Chapter Map — Zero Seams, All 7 Road Bends Populated!)
        int mapChapterOffset = 0;

        public void ShowMap()
        {
            HideAll();
            if (map != null) Destroy(map.gameObject);
            map = UI.Full("map", UI.root);

            var bg = UI.Rect("bg", map, C.Hex("#56BFE6")); UI.Stretch(bg.rectTransform);

            // Full-bleed seamless illustrated coastal world map (ZERO vertical tile seams!)
            var plate = UI.Node("mapPlate", map);
            plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 0.5f);
            plate.pivot = new Vector2(0.5f, 0.5f);
            plate.sizeDelta = new Vector2(864, 1536);
            plate.gameObject.AddComponent<PlateCover>().alwaysCover = true;

            var mapBg = UI.Img("bgImg", plate, "map-coastal-bg");
            mapBg.type = UnityEngine.UI.Image.Type.Simple;
            mapBg.raycastTarget = false;
            UI.Stretch(mapBg.rectTransform);

            var col = UI.SafeColumn("col", map, UI.MaxContentWidth);

            var lv = App.I.levels;
            int totalLv = lv.Count;
            // cur = next level to play; past the last exported level every node is beaten and none is "current" (PORT-NOTES D1)
            int cur = Mathf.Max(0, Save.D.level);
            int curView = Mathf.Min(cur, Mathf.Max(0, totalLv - 1));

            // Pick a clean 7-level chapter window ending near `cur` so ALL 7 S-curve road bends are richly populated!
            int windowSize = 7;
            int maxStart = Mathf.Max(0, totalLv - windowSize);
            int defaultStart = Mathf.Clamp(curView - 5, 0, maxStart);
            int startIdx = Mathf.Clamp(defaultStart + mapChapterOffset, 0, maxStart);
            int endIdx = Mathf.Min(totalLv - 1, startIdx + windowSize - 1);

            // Exact S-curve asphalt road centerline coordinates on map-coastal-bg (y in [0.29..0.835], clear of Header & Bottom CTA even when slot 0 is current!)
            Vector2[] roadPts =
            {
                new Vector2(-0.18f, 0.290f), // 0: Lower-left beach road (node + label cleanly above LEVEL button!)
                new Vector2( 0.21f, 0.365f), // 1: Lower-right bend near Red Barn
                new Vector2(-0.19f, 0.455f), // 2: Mid-left bend by Windmills
                new Vector2( 0.16f, 0.545f), // 3: Center-right Stone Bridge & Lighthouse curve
                new Vector2(-0.22f, 0.640f), // 4: Upper-left S-curve
                new Vector2( 0.23f, 0.740f), // 5: Upper-right coastal cliff curve
                new Vector2(-0.04f, 0.835f), // 6: Top-center harbor avenue (cleanly below CITY MAP ribbon!)
            };

            var nodesLayer = UI.Node("nodes", col);
            UI.Stretch(nodesLayer);

            for (int slot = 0; slot <= endIdx - startIdx && slot < roadPts.Length; slot++)
            {
                int i = startIdx + slot;
                int k = i;
                var li = lv[i];
                Vector2 rp = roadPts[slot];

                bool isCur = i == cur;
                bool isLock = i > cur;
                bool isBoss = li != null && li.boss;
                bool isHard = li != null && li.hard && !isBoss;
                string spr = isLock ? "ui-node-lock"
                    : isBoss ? (isCur ? "ui-node-boss-cur" : "ui-node-boss")
                    : isHard ? (isCur ? "ui-node-hard-cur" : "ui-node-hard")
                    : isCur ? "ui-node-cur" : "ui-node-done";
                Color numOl = isLock ? C.Hex("#4B5566")
                    : isBoss ? C.BossOl
                    : isHard ? C.HardOl
                    : isCur ? C.Hex("#144D12") : C.Ink;
                float sz = isCur ? 90f : 74f;

                var nodeAnchor = new Vector2(0.5f + rp.x, rp.y);

                // Radiant golden glow + 4-point sparkles behind the active current level node!
                if (isCur)
                {
                    var glow = UI.Img("glow", nodesLayer, "fx-sunburst-rays");
                    glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
                    UI.Place(glow.rectTransform, nodeAnchor, Vector2.zero, new Vector2(166, 166), new Vector2(0.5f, 0.5f));
                    glow.gameObject.AddComponent<SlowSpin>();

                    Vector2[] spOff = { new Vector2(-46, 36), new Vector2(48, 28), new Vector2(40, -34) };
                    float[] spSz = { 24f, 20f, 18f };
                    for (int s = 0; s < spOff.Length; s++)
                    {
                        var sp = UI.Img("sp" + s, nodesLayer, "fx-sparkle-4pt");
                        sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                        UI.Place(sp.rectTransform, nodeAnchor, spOff[s], new Vector2(spSz[s], spSz[s]), new Vector2(0.5f, 0.5f));
                    }
                }

                var node = UI.Btn("node" + i, nodesLayer, spr, (i + 1).ToString(), isCur ? 32 : 26,
                    () => { if (k <= Save.D.level) App.I.PlayLevel(k); },
                    isLock ? C.Hex("#DDE5F0") : Color.white, numOl);
                // Keep locked orb 100% OPAQUE glossy metallic silver (prevent Unity default 50% disabled alpha!)
                var nc = node.colors; nc.disabledColor = Color.white; node.colors = nc;
                var nImg = node.targetGraphic as UnityEngine.UI.Image;
                if (nImg != null) { nImg.type = UnityEngine.UI.Image.Type.Simple; nImg.preserveAspect = true; }
                var nTxt = node.GetComponentInChildren<UnityEngine.UI.Text>();
                if (nTxt != null) { nTxt.font = UI.bodyBold; UI.Stretch(nTxt.rectTransform, 4f, 6f, 4f, 2f); }
                UI.Place((RectTransform)node.transform, nodeAnchor, Vector2.zero, new Vector2(sz, sz), new Vector2(0.5f, 0.5f));
                node.interactable = !isLock;

                if (isBoss || isHard)
                {
                    var tierTag = UI.Img("tierTag", node.transform, isBoss ? "ui-pill-hud-boss" : "ui-pill-hud-hard");
                    tierTag.raycastTarget = false;
                    UI.Place(tierTag.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 4), new Vector2(46, 17), new Vector2(0.5f, 0.5f));
                    var tierTxt = UI.Txt("t", tierTag.transform, isBoss ? "BOSS" : "HARD", 10, Color.white, true, TextAnchor.MiddleCenter, isBoss ? C.BossOl : C.HardOl, 1.8f);
                    tierTxt.font = UI.bodyBold;
                    UI.Stretch(tierTxt.rectTransform, 3f, 1f, 3f, 1f);
                }

                if (isLock)
                {
                    var lk = UI.Img("lock", node.transform, "ic-lock");
                    lk.type = UnityEngine.UI.Image.Type.Simple; lk.preserveAspect = true; lk.raycastTarget = false;
                    UI.Place(lk.rectTransform, new Vector2(1, 1), (isBoss || isHard) ? new Vector2(6, -4) : new Vector2(4, 4), new Vector2(28, 28), new Vector2(1, 1));
                }
                else
                {
                    // Mini green completion checkmark badge on already-cleared nodes so completed vs current reads at a glance!
                    if (!isCur)
                    {
                        var ck = UI.Img("doneCk", node.transform, "ui-badge-check-green");
                        ck.type = UnityEngine.UI.Image.Type.Simple; ck.preserveAspect = true; ck.raycastTarget = false;
                        UI.Place(ck.rectTransform, new Vector2(1, 1), (isBoss || isHard) ? new Vector2(6, -4) : new Vector2(3, 3), new Vector2(24, 24), new Vector2(1, 1));
                    }
                    if (!string.IsNullOrEmpty(li.name))
                    {
                        var pill = UI.Img("lbl", node.transform, "ui-pill-node-label");
                        pill.raycastTarget = false;
                        UI.Place(pill.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -4), new Vector2(80, 24), new Vector2(0.5f, 0.5f));
                        var phlg = pill.gameObject.AddComponent<HorizontalLayoutGroup>();
                        phlg.padding = new RectOffset(12, 12, 2, 2);
                        phlg.childAlignment = TextAnchor.MiddleCenter;
                        phlg.childControlWidth = true; phlg.childControlHeight = true;
                        phlg.childForceExpandWidth = false; phlg.childForceExpandHeight = false;
                        var pcsf = pill.gameObject.AddComponent<ContentSizeFitter>();
                        pcsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                        pcsf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
                        var cap = UI.Txt("t", pill.transform, li.name, 12, C.Ink, true, TextAnchor.MiddleCenter);
                        cap.font = UI.bodyBold;
                        cap.horizontalOverflow = HorizontalWrapMode.Overflow;
                    }
                }
            }

            // Chapter scroll buttons so players can actually browse earlier levels (1-5) and upcoming chapters!
            if (startIdx > 0)
            {
                var prevBtn = UI.Btn("prevCh", col, "ui-pill-dark-trans", null, 0, () => { mapChapterOffset -= 5; ShowMap(); });
                UI.Place((RectTransform)prevBtn.transform, new Vector2(0, 0), new Vector2(16, 128), new Vector2(44, 44), new Vector2(0, 0));
                var pIc = UI.Img("ic", prevBtn.transform, "ui-ic-white-back"); pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                UI.Stretch(pIc.rectTransform, 10f, 10f, 10f, 10f); pIc.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            }
            if (endIdx < totalLv - 1)
            {
                var nextChBtn = UI.Btn("nextCh", col, "ui-pill-dark-trans", null, 0, () => { mapChapterOffset += 5; ShowMap(); });
                UI.Place((RectTransform)nextChBtn.transform, new Vector2(0, 1), new Vector2(16, -104), new Vector2(44, 44), new Vector2(0, 1));
                var nIc = UI.Img("ic", nextChBtn.transform, "ui-ic-white-back"); nIc.type = UnityEngine.UI.Image.Type.Simple; nIc.preserveAspect = true; nIc.raycastTarget = false;
                UI.Stretch(nIc.rectTransform, 10f, 10f, 10f, 10f); nIc.transform.localRotation = Quaternion.Euler(0, 0, -90f);
            }

            // ---------------- FLOATING TOP HEADER (Symmetrically centered CITY MAP ribbon + unified rounded-square Back!) ----------------
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26); top.sizeDelta = new Vector2(0, 68);

            var backBg = UI.Img("back", top, "ui-sq-blue");
            UI.Place(backBg.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(48, 48), new Vector2(0, 0.5f));
            var backBtn = backBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            backBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            backBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); mapChapterOffset = 0; ShowHome(); });
            var backIc = UI.Img("ic", backBg.transform, "ui-ic-white-back");
            backIc.type = UnityEngine.UI.Image.Type.Simple; backIc.preserveAspect = true; backIc.raycastTarget = false;
            UI.Stretch(backIc.rectTransform, 10f, 10f, 12f, 10f);

            Ribbon(top, "CITY MAP", new Vector2(0, 2), 184f, 64f);

            mapCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-12, 0), out _, showPlus: false, onPlus: null);

            // ---------------- FLOATING BOTTOM CTA: Optically centered [Play ▶] + "LEVEL N" floating cleanly above 3-Tab Dock! ----------------
            // same target as Home's PLAY: past the last level App.PlayLevel shows "More levels soon" (PORT-NOTES D1)
            int nx = Mathf.Max(0, Save.D.level);
            var nxInfo = App.I.Info(nx);
            bool nxBoss = nxInfo != null && nxInfo.boss;
            bool nxHard = nxInfo != null && nxInfo.hard && !nxBoss;
            var play = UI.Btn("play", col, nxBoss ? "btn-boss" : nxHard ? "btn-hard" : "ui-btn-play-green", null, 0, () => App.I.PlayLevel(nx));
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, 106), new Vector2(246, 74), new Vector2(0.5f, 0));
            var ph2 = UI.Node("h", play.transform); UI.Stretch(ph2, 18f, 12f, 18f, 8f);
            var pl2 = ph2.gameObject.AddComponent<HorizontalLayoutGroup>();
            pl2.spacing = 8f; pl2.childAlignment = TextAnchor.MiddleCenter;
            pl2.childControlWidth = true; pl2.childControlHeight = false; pl2.childForceExpandWidth = false; pl2.childForceExpandHeight = false;
            var pTri = UI.Img("tri", ph2, "ui-ic-white-playtri"); pTri.type = UnityEngine.UI.Image.Type.Simple; pTri.preserveAspect = true; pTri.raycastTarget = false;
            var pTriLe = pTri.gameObject.AddComponent<LayoutElement>(); pTriLe.preferredWidth = 22f; pTriLe.preferredHeight = 24f;
            var playT = UI.Txt("t", ph2, "LEVEL " + (nx + 1), 30, Color.white, true, TextAnchor.MiddleCenter,
                nxBoss ? C.BossOl : nxHard ? C.HardOl : C.Hex("#135E24"), 3.6f);
            playT.font = UI.bodyBold;
            playT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            playT.rectTransform.sizeDelta = new Vector2(140, 40);

            // Consistent 3-tab bottom navigation dock (MAP active!) matching Home & Shop IA 100%!
            TabBar(map, 2);
        }

        // Tall, wide curved golden-orange ribbon so single-line titles ALWAYS fit inside the ribbon folds (U-77e)
        public static RectTransform Ribbon(Transform parent, string title, Vector2 pos, float w, float h = 68f, bool hard = false)
        {
            var r = UI.Img("ribbon", parent, hard ? "ribbon-hard" : "ui-ribbon-wide");
            r.type = UnityEngine.UI.Image.Type.Simple;
            r.preserveAspect = false;
            UI.Place(r.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(w, h));
            int maxSz = Mathf.RoundToInt(Mathf.Clamp(h * 0.40f, 20f, 28f));
            const int minSz = 14;
            var t = UI.Txt("t", r.transform, title, maxSz, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#6E2D04"), 3.4f);
            t.font = UI.bodyBold;
            t.resizeTextForBestFit = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            float padX = w * (hard ? 0.16f : 0.14f);
            UI.Stretch(t.rectTransform, padX, h * 0.24f, padX, h * 0.16f);
            float maxW = Mathf.Max(40f, w - padX * 2f - 6f);
            int sz = maxSz;
            float pw = t.preferredWidth;
            if (pw > maxW && pw > 1f)
            {
                sz = Mathf.Clamp(Mathf.FloorToInt(sz * (maxW / pw)), minSz, maxSz);
                t.fontSize = sz;
                while (sz > minSz && t.preferredWidth > maxW) { sz--; t.fontSize = sz; }
            }
            return r.rectTransform;
        }

        // Upgrades tab removed per modern hybrid-casual economy; redirect any legacy call cleanly to Shop.
        public void ShowUpgrades() { ShowShop(); }

        // ---------------------------------------------------------------- Settings (Tight UX-safe modal with Close X + Red Danger Reset!)
        public void ShowSettings(Action onClose)
        {
            if (settings != null) Destroy(settings.gameObject);
            settings = UI.Full("settings", UI.root);
            // Richer scrim (0.72) so Home logo behind never competes visually with SETTINGS ribbon
            UI.Blocker(settings, new Color(0.05f, 0.08f, 0.18f, 0.72f));

            var col = UI.SafeColumn("col", settings, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(336, 360));

            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 24);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Narrower SETTINGS ribbon (222px) so top-right red Close X sits cleanly clear of the ribbon tail!
            var rib = Ribbon(panel.transform, "SETTINGS", Vector2.zero, 222f, 66f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 4f);

            var closeBg = UI.Img("closeX", panel.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(42, 42), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh(); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            ToggleRowLayout(panel.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v, "ui-ic-white-sound");
            ToggleRowLayout(panel.transform, "Music", () => Save.D.music, v => Save.D.music = v, "ui-ic-white-music");
            if (Application.isMobilePlatform)
                ToggleRowLayout(panel.transform, "Vibration", () => Save.D.vib, v => Save.D.vib = v, "ui-ic-white-motion");
            bool anyBooster = false;
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) anyBooster = true;
            if (anyBooster)
                ToggleRowLayout(panel.transform, "Booster confirmation", () => Save.D.bconf, v => Save.D.bconf = v, "ui-ic-white-shield");
            ToggleRowLayout(panel.transform, "Reduce motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, "ui-ic-white-motion");

            // Primary glossy DONE button cleanly positioned first with +3px optical label lift!
            var spTop = UI.Node("spTop", panel.transform);
            spTop.gameObject.AddComponent<LayoutElement>().preferredHeight = 6f;

            var doneWrap = UI.Node("doneWrap", panel.transform);
            doneWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 62f;
            var done = UI.Btn("done", doneWrap, "ui-btn-green-rect", "DONE", 24, () =>
            {
                Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh();
            }, Color.white, C.Hex("#135E24"));
            var doneTxt = done.GetComponentInChildren<UnityEngine.UI.Text>();
            if (doneTxt != null) { doneTxt.font = UI.bodyBold; UI.Stretch(doneTxt.rectTransform, 10f, 10f, 10f, 4f); }
            UI.Place((RectTransform)done.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(214, 58));

            var div = UI.Rect("div", panel.transform, new Color(0.75f, 0.78f, 0.85f, 0.55f));
            div.gameObject.AddComponent<LayoutElement>().preferredHeight = 1.5f;

            // Optically dead-center [Reset Icon + "Restart from Level 1"] using ContentSizeFitter!
            var restartWrap = UI.Node("restartWrap", panel.transform);
            restartWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            var restart = UI.Btn("restartAll", restartWrap, "ui-btn-danger-outline", null, 0, () => ConfirmRestart(panel.transform));
            UI.Place((RectTransform)restart.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 42));
            var rh = UI.Node("h", restart.transform); UI.Stretch(rh, 12f, 2f, 12f, 2f);
            var rl = rh.gameObject.AddComponent<HorizontalLayoutGroup>();
            rl.spacing = 7f; rl.childAlignment = TextAnchor.MiddleCenter;
            rl.childControlWidth = true; rl.childControlHeight = false; rl.childForceExpandWidth = false; rl.childForceExpandHeight = false;
            var rIc = UI.Img("ic", rh, "ui-ic-white-reset", C.Hex("#D6302B")); rIc.type = UnityEngine.UI.Image.Type.Simple; rIc.preserveAspect = true; rIc.raycastTarget = false;
            var rIcLe = rIc.gameObject.AddComponent<LayoutElement>(); rIcLe.preferredWidth = 16f; rIcLe.preferredHeight = 16f;
            var rt = UI.Txt("t", rh, "Restart from Level 1", 14, C.Hex("#C42420"), true, TextAnchor.MiddleCenter); rt.font = UI.bodyBold;
            rt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            rt.rectTransform.sizeDelta = new Vector2(140, 24);
        }

        public static void ToggleRowLayout(Transform parent, string label, Func<bool> get, Action<bool> set, string iconName = null)
        {
            var row = UI.Img("row " + label, parent, "ui-pill-ice");
            var le = row.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 48f; le.minHeight = 48f;

            float textLeft = 16f;
            if (!string.IsNullOrEmpty(iconName))
            {
                var ic = UI.Img("ic", row.transform, iconName, C.Hex("#254A8A"));
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(20, 20), new Vector2(0, 0.5f));
                textLeft = 42f;
            }

            var t = UI.Txt("t", row.transform, label, 15, C.Ink, true, TextAnchor.MiddleLeft);
            t.font = UI.bodyBold;
            UI.Stretch(t.rectTransform, textLeft, 4f, 82f, 4f);

            bool cur = get();
            var tog = UI.Img("tog", row.transform, cur ? "tog-on" : "tog-off");
            tog.type = UnityEngine.UI.Image.Type.Simple; tog.preserveAspect = true; tog.raycastTarget = false;
            // Crisp slate contrast for OFF switch so it never fades into the ice-blue row!
            tog.color = cur ? Color.white : C.Hex("#94A3B8");
            UI.Place(tog.rectTransform, new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(58, 28), new Vector2(1, 0.5f));

            var b = row.gameObject.AddComponent<UnityEngine.UI.Button>();
            b.targetGraphic = row;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() =>
            {
                bool v = !get(); set(v); Save.Write();
                tog.sprite = UI.S(v ? "tog-on" : "tog-off");
                tog.color = v ? Color.white : C.Hex("#94A3B8");
                AudioMan.I.Sfx("tap", 0.6f); Services.Haptics.Play("ui_tap");
            });
        }

        public static void ToggleRow(Transform parent, string label, Func<bool> get, Action<bool> set, ref float y)
        {
            ToggleRowLayout(parent, label, get, set);
            y -= 58f;
        }

        void ConfirmRestart(Transform panel)
        {
            var r = UI.Full("confirm", settings);
            UI.Blocker(r, new Color(0.04f, 0.07f, 0.16f, 0.62f));
            var p = UI.Panel("p", r, "ui-panel-clean", new Vector2(316, 244), 1.0f, out var inner, 24f, 22f, 20f);
            var t1 = UI.Txt("t1", inner, "Restart from Level 1?", 22, C.Ink, true, TextAnchor.MiddleCenter);
            t1.font = UI.bodyBold;
            UI.Place(t1.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(260, 34), new Vector2(0.5f, 1));
            var t2 = UI.Txt("t2", inner, "Level, coins and boosters will reset to zero.", 15, C.Body, false, TextAnchor.MiddleCenter);
            UI.Place(t2.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -52), new Vector2(250, 48), new Vector2(0.5f, 1));

            // Fixed UX hazard: CANCEL = neutral ice-blue, destructive RESTART = CRIMSON RED!
            var cancel = UI.Btn("cancel", inner, "ui-pill-ice", "CANCEL", 18, () => Destroy(r.gameObject), C.Ink, Color.clear);
            if (cancel.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct2) ct2.font = UI.bodyBold;
            UI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(-68, 6), new Vector2(124, 52), new Vector2(0.5f, 0));
            var ok = UI.Btn("restart", inner, "ui-btn-red-rect", "RESET", 18, () => { Save.Restart(); Destroy(settings.gameObject); settings = null; ShowHome(); }, Color.white, C.Hex("#6B0E0A"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT) { okT.font = UI.bodyBold; UI.Stretch(okT.rectTransform, 6f, 8f, 6f, 4f); }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(68, 6), new Vector2(124, 52), new Vector2(0.5f, 0));
        }

        // ---------------------------------------------------------------- Shop (Featured Offers FIRST, Centered Header, Warm Gold Tiles, ContentSizeFitter Prices!)
        public void ShowShop()
        {
            HideAll();
            if (shop != null) Destroy(shop.gameObject);
            shop = UI.Full("shop", UI.root);
            var bg = UI.Img("bg", shop, "ui-shop-bg");
            bg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Stretch(bg.rectTransform);
            var col = UI.SafeColumn("col", shop, UI.MaxContentWidth);

            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26); top.sizeDelta = new Vector2(0, 70);
            // Symmetrically CENTERED SHOP ribbon (x = 0, cleanly clears top-right Coin Pill!)
            Ribbon(top, "SHOP", new Vector2(0, 2), 166f, 64f);
            shopCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-12, 0), out _, showPlus: false, onPlus: null);

            var listHost = UI.Node("listHost", col);
            UI.Stretch(listHost, 0, 96, 0, 102);
            UI.ScrollList("scroll", listHost, out var content, 14f, new RectOffset(14, 14, 8, 18));

            // 1) DAILY FREE GIFT at TOP (high-value retention hook — bright emerald FREE button + warm gold icon tile!)
            var dailyCard = UI.Img("dailyDeal", content, "ui-card-shop-gold");
            dailyCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 96f;
            var din = UI.Node("inner", dailyCard.transform); UI.Stretch(din, 14f, 12f, 14f, 12f);
            var dicTile = UI.Img("dicTile", din, "ui-tile-gold");
            UI.Place(dicTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(68, 68), new Vector2(0, 0.5f));
            var dic = UI.Img("ic", dicTile.transform, "ic-daily"); dic.type = UnityEngine.UI.Image.Type.Simple; dic.preserveAspect = true; dic.raycastTarget = false;
            UI.Stretch(dic.rectTransform, 6f, 6f, 6f, 6f);
            var dInfo = UI.Node("dInfo", din); UI.Stretch(dInfo, 78f, 12f, 110f, 12f);
            var dVlg = dInfo.gameObject.AddComponent<VerticalLayoutGroup>();
            dVlg.spacing = 4f; dVlg.childAlignment = TextAnchor.MiddleLeft;
            dVlg.childControlWidth = true; dVlg.childControlHeight = true; dVlg.childForceExpandWidth = true; dVlg.childForceExpandHeight = false;
            var dtx = UI.Txt("tx", dInfo, "DAILY FREE GIFT", 16, C.Ink, true, TextAnchor.MiddleLeft); dtx.font = UI.bodyBold; dtx.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
            var dsub = UI.Txt("sub", dInfo, "+" + Economy.DailyCoins + " Coins every day", 13, C.Hex("#A85504"), true, TextAnchor.MiddleLeft); dsub.font = UI.bodyBold; dsub.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
            bool claimed = Save.D.shop.foDay == DateTime.Now.ToString("yyyy-MM-dd");
            var dbt = UI.Btn("claim", din, claimed ? "ui-btn-red-dim" : "ui-btn-green-rect", null, 0, () => { OnDailyTap(); ShowShop(); });
            UI.Place((RectTransform)dbt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 50), new Vector2(1, 0.5f));
            var dbtTxt = UI.Txt("t", dbt.transform, claimed ? "CLAIMED" : "FREE", 19, Color.white, true, TextAnchor.MiddleCenter, claimed ? C.Hex("#242E40") : C.Hex("#135E24"), 2.4f);
            dbtTxt.font = UI.bodyBold; UI.Stretch(dbtTxt.rectTransform, 6f, 8f, 6f, 4f);

            // 2) DEMOLITION BUNDLE featured anchor offer (warm-gold tile + multi-booster icon + clean BEST VALUE badge!)
            var bunCard = UI.Img("bundleDeal", content, "ui-card-shop-gold");
            bunCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 104f;
            var bin = UI.Node("inner", bunCard.transform); UI.Stretch(bin, 14f, 12f, 14f, 12f);
            var bicTile = UI.Img("bicTile", bin, "ui-tile-gold");
            UI.Place(bicTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(68, 68), new Vector2(0, 0.5f));
            // Trio booster cluster icon (distinct from playable TNT!)
            var bI1 = UI.Img("i1", bicTile.transform, "ic-ball"); bI1.type = UnityEngine.UI.Image.Type.Simple; bI1.preserveAspect = true; bI1.raycastTarget = false;
            UI.Place(bI1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-14, -10), new Vector2(34, 34));
            var bI2 = UI.Img("i2", bicTile.transform, "ic-net"); bI2.type = UnityEngine.UI.Image.Type.Simple; bI2.preserveAspect = true; bI2.raycastTarget = false;
            UI.Place(bI2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(14, -10), new Vector2(34, 34));
            var bI3 = UI.Img("i3", bicTile.transform, "ic-sky"); bI3.type = UnityEngine.UI.Image.Type.Simple; bI3.preserveAspect = true; bI3.raycastTarget = false;
            UI.Place(bI3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 12), new Vector2(38, 38));

            var bInfo = UI.Node("bInfo", bin); UI.Stretch(bInfo, 78f, 12f, 110f, 12f);
            var bVlg = bInfo.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.spacing = 4f; bVlg.childAlignment = TextAnchor.MiddleLeft;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true; bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;
            var bTitle = UI.Txt("nm", bInfo, "BOOSTER BUNDLE", 16, C.Ink, true, TextAnchor.MiddleLeft); bTitle.font = UI.bodyBold; bTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
            // U-82: the bundle gives +2 of each booster the player has unlocked (no early unlock of Net / Sky Strike)
            int bunKinds = 0; foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) bunKinds++;
            var bDesc = UI.Txt("ln", bInfo, bunKinds > 0 ? "+" + Economy.BundleN + " of every unlocked Booster!" : "Unlocks at Level " + Boosters.All[0].unlockAt, 13, C.Hex("#7D4204"), true, TextAnchor.MiddleLeft); bDesc.font = UI.bodyBold; bDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            var bTag = UI.Img("tag", bunCard.transform, "ui-badge-value-red"); bTag.raycastTarget = false;
            UI.Place(bTag.rectTransform, new Vector2(1, 1), new Vector2(-14, 6), new Vector2(96, 22), new Vector2(1, 1));
            var bTagT = UI.Txt("t", bTag.transform, "BEST VALUE", 10, Color.white, true, TextAnchor.MiddleCenter); bTagT.font = UI.bodyBold; UI.Stretch(bTagT.rectTransform, 4f, 1f, 4f, 1f);

            int bunCost = Economy.BundleCost;
            bool affordBun = bunKinds > 0 && Save.D.coins >= bunCost;
            var bbt = UI.Btn("buyBun", bin, affordBun ? "ui-btn-gold-rect" : "ui-btn-red-dim", null, 0, () =>
            {
                if (bunKinds == 0) { UI.Toast("Unlocks at Level " + Boosters.All[0].unlockAt); return; }
                if (Save.D.coins < bunCost) { UI.Toast("Not enough coins"); return; }
                Save.D.coins -= bunCost;
                foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) Boosters.Add(b.key, Economy.BundleN);
                AudioMan.I.Sfx("upgrade"); UI.Toast("Bundle Bought: +" + Economy.BundleN + " of every unlocked Booster!");
                ShowShop();
            });
            UI.Place((RectTransform)bbt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 50), new Vector2(1, 0.5f));
            var bbh = UI.Node("c", bbt.transform); UI.Stretch(bbh, 8f, 8f, 8f, 4f);
            var bbl = bbh.gameObject.AddComponent<HorizontalLayoutGroup>();
            bbl.spacing = 5f; bbl.childAlignment = TextAnchor.MiddleCenter;
            bbl.childControlWidth = true; bbl.childControlHeight = false; bbl.childForceExpandWidth = false; bbl.childForceExpandHeight = false;
            var bci = UI.Img("ci", bbh, "ic-coin-gold"); bci.type = UnityEngine.UI.Image.Type.Simple; bci.preserveAspect = true; bci.raycastTarget = false;
            var bciLe = bci.gameObject.AddComponent<LayoutElement>(); bciLe.preferredWidth = 22f; bciLe.preferredHeight = 22f;
            var bct = UI.Txt("ct", bbh, bunCost.ToString(), 19, Color.white, true, TextAnchor.MiddleCenter, affordBun ? C.Hex("#7D3B03") : C.Hex("#242E40"), 2.2f); bct.font = UI.bodyBold;
            bct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; bct.rectTransform.sizeDelta = new Vector2(44, 28);

            // 3) Individual Booster Packs (clean ×3 corner badge on icon tile, punchy short titles, ContentSizeFitter prices!)
            foreach (var b in Boosters.All)
            {
                var def = b;
                var row = UI.Img("bst_" + def.key, content, "ui-card-shop");
                var rle = row.gameObject.AddComponent<LayoutElement>();
                rle.preferredHeight = 104f; rle.minHeight = 104f;

                var inner = UI.Node("inner", row.transform);
                UI.Stretch(inner, 14f, 12f, 14f, 12f);

                var icTile = UI.Img("icTile", inner, "ui-pill-ice");
                UI.Place(icTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(68, 68), new Vector2(0, 0.5f));
                var ic = UI.Img("ic", icTile.transform, def.icon);
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Stretch(ic.rectTransform, 6f, 6f, 6f, 6f);
                // Clean ×3 pack quantity badge anchored bottom-right of icon tile!
                var qtyBg = UI.Img("qty", icTile.transform, "ui-badge-stock-navy");
                qtyBg.type = UnityEngine.UI.Image.Type.Simple; qtyBg.preserveAspect = true; qtyBg.raycastTarget = false;
                UI.Place(qtyBg.rectTransform, new Vector2(1, 0), new Vector2(4, -4), new Vector2(24, 24), new Vector2(1, 0));
                var qtyT = UI.Txt("t", qtyBg.transform, "×" + def.packN, 11, Color.white, true, TextAnchor.MiddleCenter); qtyT.font = UI.bodyBold; UI.Stretch(qtyT.rectTransform);

                var info = UI.Node("info", inner);
                UI.Stretch(info, 78f, 2f, 112f, 2f);
                var iVlg = info.gameObject.AddComponent<VerticalLayoutGroup>();
                iVlg.spacing = 4f; iVlg.childAlignment = TextAnchor.MiddleLeft;
                iVlg.childControlWidth = true; iVlg.childControlHeight = true; iVlg.childForceExpandWidth = false; iVlg.childForceExpandHeight = false;

                var nm = UI.Txt("nm", info, def.name.ToUpperInvariant(), 16, C.Ink, true, TextAnchor.MiddleLeft);
                nm.font = UI.bodyBold; nm.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                var ln = UI.Txt("ln", info, def.line, 12, C.Body, false, TextAnchor.MiddleLeft);
                ln.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

                var ownPill = UI.Img("ownPill", info, "ui-pill-ice");
                var opLe = ownPill.gameObject.AddComponent<LayoutElement>(); opLe.preferredHeight = 22f; opLe.preferredWidth = 88f;
                var st = UI.Txt("st", ownPill.transform, "OWNED: " + Boosters.Stock(def.key), 11, C.Hex("#133D7A"), true, TextAnchor.MiddleCenter);
                st.font = UI.bodyBold; UI.Stretch(st.rectTransform, 6f, 1f, 6f, 1f);

                var right = UI.Node("right", inner);
                right.anchorMin = new Vector2(1, 0); right.anchorMax = new Vector2(1, 1); right.pivot = new Vector2(1, 0.5f); right.sizeDelta = new Vector2(106f, 0f);

                bool afford = Save.D.coins >= def.packCost;
                var bt = UI.Btn("buy", right, afford ? "ui-btn-green-rect" : "ui-btn-red-dim", null, 0, () =>
                {
                    if (Save.D.coins < def.packCost) { UI.Toast("Not enough coins"); return; }
                    Save.D.coins -= def.packCost;
                    SaveData.Set(Save.D.bseen, def.key, 1);
                    Boosters.Add(def.key, def.packN);
                    AudioMan.I.Sfx("upgrade"); Services.Haptics.Play("upgrade");
                    UI.Toast("+" + def.packN + " " + def.name + "!");
                    ShowShop();
                });
                UI.Place((RectTransform)bt.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(104, 50));
                var bh = UI.Node("c", bt.transform); UI.Stretch(bh, 8f, 8f, 8f, 4f);
                var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 5f; hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = true; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                var ci = UI.Img("ci", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 22f; ciLe.preferredHeight = 22f;
                var ct = UI.Txt("ct", bh, def.packCost.ToString(), 19, Color.white, true, TextAnchor.MiddleCenter, afford ? C.Hex("#135E24") : C.Hex("#242E40"), 2.2f); ct.font = UI.bodyBold;
                ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; ct.rectTransform.sizeDelta = new Vector2(44, 28);
            }

            // 4) U-102 STEP 5: SPECIAL IAP OFFERS (Starter Pack 48h + Remove Ads — Unity IAP SKU-ready, Mock Checkout until SDK wired)
            ShopSectionHeader(content, "SPECIAL OFFERS");

            // 4a) Starter Pack ($2.99, 48h window from L10, 1-time purchase)
            var stDef = Iap.Starter;
            bool stUnlocked = (Save.D.level + 1) >= stDef.fromLevel;
            long nowSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (stUnlocked && !Save.D.shop.starter && Save.D.shop.starterT <= 0)
            {
                Save.D.shop.starterT = nowSec;
                Save.Write();
            }
            long stWindow = stDef.hours * 3600L;
            long stRemain = (stUnlocked && Save.D.shop.starterT > 0) ? (Save.D.shop.starterT + stWindow - nowSec) : stWindow;
            bool stExpired = stUnlocked && !Save.D.shop.starter && stRemain <= 0;
            if (!Save.D.shop.starter && !stExpired)
            {
                string stTimer = stUnlocked
                    ? string.Format("{0:D2}h {1:D2}m left", (int)(stRemain / 3600), (int)((stRemain % 3600) / 60))
                    : ("Unlocks at Level " + stDef.fromLevel);
                string stSub = stDef.coins.ToString("N0") + " Coins + " + stDef.boosterEach + "× Boosters · " + stTimer;
                BuildShopIapRow(
                    content, "iap_starter", stDef, StoreSkuOf(stDef.id), "Non-Consumable",
                    "STARTER PACK", stSub, "SAVE 60%", "ic-daily", true,
                    locked: !stUnlocked, owned: false,
                    lockMsg: "Unlocks at Level " + stDef.fromLevel,
                    onGrant: () => GrantIapProduct(stDef, StoreSkuOf(stDef.id)));
            }

            // 4b) Remove Ads ($7.99, Non-Consumable — always visible, flips to OWNED ✓ after purchase/restore)
            var naDef = Iap.NoAds;
            BuildShopIapRow(
                content, "iap_noads", naDef, StoreSkuOf(naDef.id), "Non-Consumable",
                "REMOVE ADS", Save.D.shop.noAds ? "Forced ads removed forever" : "No forced ads · Rewards stay free",
                Save.D.shop.noAds ? "ACTIVE" : "FOREVER", "ui-ic-white-shield", false,
                locked: false, owned: Save.D.shop.noAds,
                lockMsg: null,
                onGrant: () => GrantIapProduct(naDef, StoreSkuOf(naDef.id)));

            // 5) COIN PACKS (2-column grid covering all 6 Unity IAP Coin SKUs: $1.99 -> $99.99)
            ShopSectionHeader(content, "COIN PACKS");
            string[] coinBadges = { null, "+12%", "POPULAR", "+40%", "+60%", "BEST VALUE" };
            for (int rowIdx = 0; rowIdx < Iap.Coins.Length; rowIdx += 2)
            {
                var pair = UI.Node("coinRow_" + rowIdx, content);
                pair.gameObject.AddComponent<LayoutElement>().preferredHeight = 148f;
                var hlg = pair.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 10f;
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = true; hlg.childControlHeight = true;
                hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

                for (int c = 0; c < 2 && rowIdx + c < Iap.Coins.Length; c++)
                {
                    int idx = rowIdx + c;
                    BuildShopCoinTile(pair, Iap.Coins[idx], coinBadges[idx], idx);
                }
            }

            // 6) App Store Guideline 3.1.1 Restore Purchases + Sandbox Mock IAP disclosure
            var foot = UI.Node("iapFooter", content);
            foot.gameObject.AddComponent<LayoutElement>().preferredHeight = 76f;
            var fv = foot.gameObject.AddComponent<VerticalLayoutGroup>();
            fv.spacing = 6f; fv.padding = new RectOffset(0, 0, 6, 4);
            fv.childAlignment = TextAnchor.MiddleCenter;
            fv.childControlWidth = false; fv.childControlHeight = false;
            fv.childForceExpandWidth = false; fv.childForceExpandHeight = false;

            var restBtn = UI.Btn("restoreBtn", foot, "ui-pill-ice", "RESTORE PURCHASES", 13, OnRestorePurchases, C.Ink, Color.clear);
            restBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
            var restRt = (RectTransform)restBtn.transform; restRt.sizeDelta = new Vector2(210f, 36f);
            var restTxt = restBtn.GetComponentInChildren<UnityEngine.UI.Text>();
            if (restTxt != null) restTxt.font = UI.bodyBold;

            var modeNote = UI.Txt("modeNote", foot,
                Services.IAP.Ready ? "Store connected · Prices shown in local currency" : "IAP Preview Mode (Mock) · No real charge",
                11, new Color(0.86f, 0.93f, 1f, 0.88f), true, TextAnchor.MiddleCenter);
            modeNote.font = UI.bodyBold;
            modeNote.rectTransform.sizeDelta = new Vector2(340f, 18f);

            TabBar(shop, 0);
        }

        // Canonical Apple App Store Connect & Google Play Console product ID (matches Bundle Id hitmaker.puzzlecity.cityblast)
        public static string StoreSkuOf(string shortId) { return "hitmaker.puzzlecity.cityblast." + shortId; }

        public static string PriceTextOf(IapDef def)
        {
            string sku = StoreSkuOf(def.id);
            if (Services.IAP != null && Services.IAP.Ready)
            {
                string lbl = Services.IAP.PriceLabel(sku);
                if (!string.IsNullOrEmpty(lbl) && lbl != "—") return lbl;
            }
            return "$" + def.usd.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }

        void ShopSectionHeader(Transform parent, string title)
        {
            var row = UI.Node("sec_" + title, parent);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 8f; h.padding = new RectOffset(4, 4, 4, 0);
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true; h.childControlHeight = false;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            var lLine = UI.Rect("l", row, new Color(1f, 1f, 1f, 0.35f));
            var lLe = lLine.gameObject.AddComponent<LayoutElement>(); lLe.flexibleWidth = 1f; lLe.preferredHeight = 2f;

            var t = UI.Txt("t", row, title, 13, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 1.8f);
            t.font = UI.bodyBold;
            t.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            t.rectTransform.sizeDelta = new Vector2(120f, 20f);

            var rLine = UI.Rect("r", row, new Color(1f, 1f, 1f, 0.35f));
            var rLe = rLine.gameObject.AddComponent<LayoutElement>(); rLe.flexibleWidth = 1f; rLe.preferredHeight = 2f;
        }

        void BuildShopIapRow(Transform parent, string goName, IapDef def, string sku, string typeLabel,
            string title, string subtitle, string badge, string iconName, bool goldCard,
            bool locked, bool owned, string lockMsg, Action onGrant)
        {
            var card = UI.Img(goName, parent, goldCard ? "ui-card-shop-gold" : "ui-card-shop");
            card.gameObject.AddComponent<LayoutElement>().preferredHeight = 102f;
            var inner = UI.Node("inner", card.transform); UI.Stretch(inner, 14f, 12f, 14f, 12f);

            var tile = UI.Img("tile", inner, goldCard ? "ui-tile-gold" : "ui-pill-ice");
            UI.Place(tile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(66, 66), new Vector2(0, 0.5f));
            bool whiteIc = iconName.StartsWith("ui-ic-white-");
            var ic = UI.Img("ic", tile.transform, iconName, whiteIc ? C.Hex("#1E4E8C") : Color.white);
            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
            UI.Stretch(ic.rectTransform, whiteIc ? 14f : 6f, whiteIc ? 14f : 6f, whiteIc ? 14f : 6f, whiteIc ? 14f : 6f);

            var info = UI.Node("info", inner); UI.Stretch(info, 76f, 6f, 110f, 6f);
            var vlg = info.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f; vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            var nm = UI.Txt("nm", info, title, 16, C.Ink, true, TextAnchor.MiddleLeft);
            nm.font = UI.bodyBold; nm.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
            var sub = UI.Txt("sub", info, subtitle, 12, goldCard ? C.Hex("#7D4204") : C.Body, true, TextAnchor.MiddleLeft);
            sub.font = UI.bodyBold; sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 10; sub.resizeTextMaxSize = 12;
            sub.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            if (!string.IsNullOrEmpty(badge))
            {
                var tag = UI.Img("tag", card.transform, owned ? "ui-pill-hud-dark" : "ui-badge-value-red");
                tag.raycastTarget = false;
                UI.Place(tag.rectTransform, new Vector2(1, 1), new Vector2(-14, 6), new Vector2(88, 22), new Vector2(1, 1));
                var tagT = UI.Txt("t", tag.transform, badge, 10, owned ? C.Hex("#6CF29B") : Color.white, true, TextAnchor.MiddleCenter);
                tagT.font = UI.bodyBold; UI.Stretch(tagT.rectTransform, 4f, 1f, 4f, 1f);
            }

            string priceLbl = owned ? "OWNED" : PriceTextOf(def);
            string btnSpr = owned ? "ui-pill-ice" : locked ? "ui-btn-red-dim" : (goldCard ? "ui-btn-gold-rect" : "ui-btn-green-rect");
            Color txtCol = owned ? C.Hex("#135E24") : Color.white;
            Color olCol = owned ? Color.clear : locked ? C.Hex("#242E40") : (goldCard ? C.Hex("#7D3B03") : C.Hex("#135E24"));

            var bt = UI.Btn("buy", inner, btnSpr, null, 0, () =>
            {
                if (owned) { UI.Toast("Already owned!"); return; }
                if (locked) { UI.Toast(lockMsg ?? "Locked"); return; }
                StartIapFlow(def, sku, typeLabel, onGrant);
            });
            UI.Place((RectTransform)bt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 50), new Vector2(1, 0.5f));
            var bTxt = UI.Txt("t", bt.transform, priceLbl, 18, txtCol, true, TextAnchor.MiddleCenter, olCol, owned ? 0f : 2.2f);
            bTxt.font = UI.bodyBold; bTxt.resizeTextForBestFit = true; bTxt.resizeTextMinSize = 13; bTxt.resizeTextMaxSize = 18;
            UI.Stretch(bTxt.rectTransform, 6f, 8f, 6f, 4f);
        }

        void BuildShopCoinTile(Transform parent, IapDef def, string badge, int tierIdx)
        {
            bool featured = tierIdx == 2 || tierIdx == 5;
            var card = UI.Img("iap_" + def.id, parent, featured ? "ui-card-shop-gold" : "ui-card-shop");
            var inner = UI.Node("inner", card.transform); UI.Stretch(inner, 10f, 10f, 10f, 10f);

            if (!string.IsNullOrEmpty(badge))
            {
                var tag = UI.Img("tag", card.transform, featured ? "ui-badge-value-red" : "ui-pill-hud-dark");
                tag.raycastTarget = false;
                UI.Place(tag.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 6), new Vector2(featured ? 90f : 56f, 20f), new Vector2(0.5f, 1f));
                var tagT = UI.Txt("t", tag.transform, badge, 10, featured ? Color.white : C.Hex("#FFE259"), true, TextAnchor.MiddleCenter);
                tagT.font = UI.bodyBold; UI.Stretch(tagT.rectTransform, 4f, 1f, 4f, 1f);
            }

            float icSz = Mathf.Lerp(40f, 54f, tierIdx / 5f);
            var ic = UI.Img("ic", inner, "ic-coin-gold");
            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
            UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -6), new Vector2(icSz, icSz), new Vector2(0.5f, 1f));

            var amt = UI.Txt("amt", inner, def.coins.ToString("N0"), 20, C.Ink, true, TextAnchor.MiddleCenter);
            amt.font = UI.bodyBold; amt.resizeTextForBestFit = true; amt.resizeTextMinSize = 15; amt.resizeTextMaxSize = 20;
            UI.Place(amt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -8), new Vector2(144, 24), new Vector2(0.5f, 0.5f));

            string sku = StoreSkuOf(def.id);
            var bt = UI.Btn("buy", inner, featured ? "ui-btn-gold-rect" : "ui-btn-green-rect", null, 0, () =>
            {
                StartIapFlow(def, sku, "Consumable", () => GrantIapProduct(def, sku));
            });
            UI.Place((RectTransform)bt.transform, new Vector2(0.5f, 0f), new Vector2(0, 2), new Vector2(132, 42), new Vector2(0.5f, 0f));
            var pTxt = UI.Txt("t", bt.transform, PriceTextOf(def), 17, Color.white, true, TextAnchor.MiddleCenter,
                featured ? C.Hex("#7D3B03") : C.Hex("#135E24"), 2.0f);
            pTxt.font = UI.bodyBold; UI.Stretch(pTxt.rectTransform, 6f, 6f, 6f, 3f);
        }

        void StartIapFlow(IapDef def, string sku, string typeLabel, Action onGrant)
        {
            if (Services.IAP != null && Services.IAP.Ready)
            {
                Services.IAP.Purchase(sku, (ok, err) =>
                {
                    if (ok) { onGrant?.Invoke(); ShowShop(); }
                    else if (!string.IsNullOrEmpty(err) && err != "cancel") UI.Toast(err);
                });
                return;
            }
            ShowMockIapConfirm(def, sku, typeLabel, onGrant);
        }

        void ShowMockIapConfirm(IapDef def, string sku, string typeLabel, Action onGrant)
        {
            var host = shop != null ? shop : UI.root;
            var modal = UI.Full("mockIap", host);
            UI.Blocker(modal, new Color(0.04f, 0.07f, 0.16f, 0.68f));

            var panel = UI.Panel("p", modal, "ui-panel-clean", new Vector2(326, 294), 1.0f, out var inner, 20f, 20f, 18f);

            var hdr = UI.Img("hdr", panel.transform, "ui-pill-hud-dark");
            hdr.raycastTarget = false;
            UI.Place(hdr.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 6), new Vector2(214, 28), new Vector2(0.5f, 0.5f));
            var hdrT = UI.Txt("t", hdr.transform, "IAP PREVIEW (MOCK)", 12, C.Hex("#FFE259"), true, TextAnchor.MiddleCenter);
            hdrT.font = UI.bodyBold; UI.Stretch(hdrT.rectTransform);

            var t1 = UI.Txt("t1", inner, def.name, 22, C.Ink, true, TextAnchor.MiddleCenter);
            t1.font = UI.bodyBold;
            UI.Place(t1.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -6), new Vector2(280, 30), new Vector2(0.5f, 1f));

            var skuBox = UI.Img("skuBox", inner, "ui-pill-ice");
            UI.Place(skuBox.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -44), new Vector2(284, 42), new Vector2(0.5f, 1f));
            var skuT = UI.Txt("t", skuBox.transform, sku + "\n" + typeLabel + " · " + PriceTextOf(def), 11, C.Hex("#1E3A6D"), true, TextAnchor.MiddleCenter);
            skuT.font = UI.bodyBold; skuT.resizeTextForBestFit = true; skuT.resizeTextMinSize = 9; skuT.resizeTextMaxSize = 11;
            UI.Stretch(skuT.rectTransform, 8f, 3f, 8f, 3f);

            var rewardLines = new List<string>();
            if (def.coins > 0) rewardLines.Add("+" + def.coins.ToString("N0") + " Coins");
            if (def.boosterEach > 0) rewardLines.Add("+" + def.boosterEach + "× every unlocked Booster");
            if (def.tnt > 0) rewardLines.Add("+" + def.tnt + " TNT");
            if (def.ball > 0) rewardLines.Add("+" + def.ball + " Wrecking Ball");
            if (def.noAds) rewardLines.Add("Removes forced interstitial ads forever");

            var rew = UI.Txt("rew", inner, string.Join(" · ", rewardLines), 14, C.Hex("#135E24"), true, TextAnchor.MiddleCenter);
            rew.font = UI.bodyBold;
            UI.Place(rew.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -98), new Vector2(280, 44), new Vector2(0.5f, 1f));

            var disc = UI.Txt("disc", inner, "Mock checkout — no real payment is charged.", 12, C.Body, false, TextAnchor.MiddleCenter);
            UI.Place(disc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -148), new Vector2(280, 26), new Vector2(0.5f, 1f));

            var cancel = UI.Btn("cancel", inner, "ui-pill-ice", "CANCEL", 16, () => Destroy(modal.gameObject), C.Ink, Color.clear);
            if (cancel.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct3) ct3.font = UI.bodyBold;
            UI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0f), new Vector2(-72, 4), new Vector2(130, 50), new Vector2(0.5f, 0f));

            var ok = UI.Btn("confirm", inner, "ui-btn-green-rect", "BUY " + PriceTextOf(def), 16, () =>
            {
                Destroy(modal.gameObject);
                onGrant?.Invoke();
                ShowShop();
            }, Color.white, C.Hex("#135E24"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT3)
            {
                okT3.font = UI.bodyBold;
                okT3.resizeTextForBestFit = true; okT3.resizeTextMinSize = 12; okT3.resizeTextMaxSize = 16;
                UI.Stretch(okT3.rectTransform, 8f, 8f, 8f, 4f);
            }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0f), new Vector2(72, 4), new Vector2(138, 50), new Vector2(0.5f, 0f));
        }

        void GrantIapProduct(IapDef def, string sku)
        {
            if (def.coins > 0) Save.D.coins += def.coins;
            if (def.boosterEach > 0)
            {
                foreach (var b in Boosters.All)
                    if (Boosters.Unlocked(b.key)) Boosters.Add(b.key, def.boosterEach);
            }
            if (def.ball > 0) Boosters.Add("wreck", def.ball);
            if (def.noAds) { Save.D.shop.noAds = true; Save.D.shop.noAdsNew = true; }
            if (def.id == Iap.Starter.id) { Save.D.shop.starter = true; Save.D.shop.starterNew = true; }
            if (!Save.D.shop.txn.Contains(sku)) Save.D.shop.txn.Add(sku);
            Save.Write();
            Services.Log((Services.IAP != null && Services.IAP.Ready ? "iap_ok:" : "iap_mock_ok:") + sku);
            Services.Analytics.Event("iap_purchase", new Dictionary<string, object> { { "sku", sku }, { "usd", def.usd }, { "mock", Services.IAP == null || !Services.IAP.Ready } });
            AudioMan.I.Sfx(def.coins > 0 ? "coin" : "upgrade", 0.9f);
            Services.Haptics.Play("unlock_card");
            Refresh();
            UI.Toast(def.noAds ? "Remove Ads activated!" : (def.name + " received!"));
        }

        void OnRestorePurchases()
        {
            if (Services.IAP != null && Services.IAP.Ready)
            {
                Services.IAP.Restore(ids =>
                {
                    bool restored = false;
                    string noAdsSku = StoreSkuOf(Iap.NoAds.id);
                    if (ids != null && (ids.Contains(noAdsSku) || ids.Contains(Iap.NoAds.id)))
                    {
                        Save.D.shop.noAds = true; Save.Write(); restored = true;
                    }
                    UI.Toast(restored ? "Purchases restored!" : "No prior purchases found.");
                    ShowShop();
                });
                return;
            }
            string mockNoAds = StoreSkuOf(Iap.NoAds.id);
            if (Save.D.shop.noAds || Save.D.shop.txn.Contains(mockNoAds))
            {
                Save.D.shop.noAds = true; Save.Write();
                Services.Log("iap_mock_restore:no_ads");
                UI.Toast("Restored: Remove Ads!");
                ShowShop();
            }
            else
            {
                Services.Log("iap_mock_restore:empty");
                UI.Toast("Restore (Mock): No non-consumable purchases yet.");
            }
        }

        void LateUpdate()
        {
            if (shopCoins != null && shop != null && shop.gameObject.activeSelf) shopCoins.text = Save.D.coins.ToString("N0");
            if (mapCoins != null && map != null && map.gameObject.activeSelf) mapCoins.text = Save.D.coins.ToString("N0");
        }
    }

    public class PlateCover : MonoBehaviour
    {
        public bool alwaysCover = false;
        void LateUpdate()
        {
            var p = (RectTransform)transform.parent;
            if (p == null || p.rect.width < 1f || p.rect.height < 1f) return;
            float aspect = p.rect.width / p.rect.height;
            float sx = p.rect.width / 864f;
            float sy = p.rect.height / 1536f;
            float s = (alwaysCover || aspect <= 0.66f) ? Mathf.Max(sx, sy) : sy;
            transform.localScale = Vector3.one * s;
        }
    }

    public class Swing : MonoBehaviour
    {
        public float baseAngle = 0f;
        public float amplitude = 2f;
        void Update() { transform.localRotation = Quaternion.Euler(0, 0, baseAngle + amplitude * Mathf.Sin(Time.unscaledTime * 1.6f)); }
    }

    public class SafeTop : MonoBehaviour
    {
        public float extra;
        Vector2 basePos;
        bool init;
        void LateUpdate()
        {
            var r = (RectTransform)transform;
            if (!init) { basePos = r.anchoredPosition; init = true; }
            float inset = (Screen.height - Screen.safeArea.yMax) / Mathf.Max(0.01f, UI.Scale);
            r.anchoredPosition = basePos + new Vector2(0, -inset + extra);
        }
    }

    public class SafeBottom : MonoBehaviour
    {
        public float extra;
        Vector2 basePos;
        bool init;
        void LateUpdate()
        {
            var r = (RectTransform)transform;
            if (!init) { basePos = r.anchoredPosition; init = true; }
            float inset = Screen.safeArea.yMin / Mathf.Max(0.01f, UI.Scale);
            r.anchoredPosition = basePos + new Vector2(0, inset + extra);
        }
    }
}
