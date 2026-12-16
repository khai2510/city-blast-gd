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
    public class Screens : MonoBehaviour
    {
        public static Screens I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; }

        RectTransform home, map, settings, shop;
        UnityEngine.UI.Text homeCoins, playLevelTxt, mapCoins, shopCoins, areaText;
        UnityEngine.UI.Image playImg;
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

            // Glossy sky-blue double-bevel Area pill (zero metallic silver rim!)
            var areaPill = UI.Img("areaPill", top, "ui-pill-area");
            UI.Place(areaPill.rectTransform, new Vector2(0, 0.5f), new Vector2(44, 0), new Vector2(138, 40), new Vector2(0, 0.5f));
            areaText = UI.Txt("t", areaPill.transform, "AREA 1 · 1/10", 17, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.6f);
            areaText.font = UI.bodyBold;
            UI.Stretch(areaText.rectTransform, 22f, 2f, 8f, 2f);

            // Larger circular friendly builder portrait overlapping left edge of Area pill
            var av = UI.Img("avatar", top, "hm-avatar-v3");
            av.type = UnityEngine.UI.Image.Type.Simple; av.preserveAspect = true; av.raycastTarget = false;
            UI.Place(av.rectTransform, new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(60, 60), new Vector2(0, 0.5f));

            // Clean warm-cream Coin Pill (NO heavy navy border) + embedded glossy green "+" button!
            homeCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-68, 0), out HomeCoinPill, showPlus: true, onPlus: ShowShop);

            // Glossy sky-blue rounded-square Settings button with crisp pure-white gear icon
            var gearBg = UI.Img("gear", top, "ui-sq-blue");
            UI.Place(gearBg.rectTransform, new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(48, 48), new Vector2(1, 0.5f));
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

            // ---------------- 4 SIDE RAIL GLOSSY BLUE ROUNDED-SQUARE BUTTONS ----------------
            HomeSideSquare(col, "CHEST", "ic-chest", new Vector2(0, 0.62f), new Vector2(12, 0), new Vector2(0, 0.5f), showRedDot: false, onClick: OnChestTap);
            HomeSideSquare(col, "TASKS", "ic-tasks", new Vector2(0, 0.50f), new Vector2(12, 0), new Vector2(0, 0.5f), showRedDot: true, onClick: () =>
            {
                int rem = 5 - (Save.D.level % 5);
                UI.Toast("Clear " + rem + " more level" + (rem == 1 ? "" : "s") + " for the Chest!");
            });
            HomeSideSquare(col, "DAILY", "ic-daily", new Vector2(1, 0.62f), new Vector2(-12, 0), new Vector2(1, 0.5f), showRedDot: false, onClick: OnDailyTap);
            HomeSideSquare(col, "BOOSTS", "ic-boosts", new Vector2(1, 0.50f), new Vector2(-12, 0), new Vector2(1, 0.5f), showRedDot: false, onClick: ShowShop);

            // ---------------- PRIMARY CTA: Notched Golden "PLAY" Ribbon Tab + Pill-Rounded Glossy Green-Gold "LEVEL N" ----------------
            var playWrap = UI.Node("playWrap", col);
            UI.Place(playWrap, new Vector2(0.5f, 0), new Vector2(0, 114), new Vector2(262, 98), new Vector2(0.5f, 0));

            var playBtn = UI.Btn("play", playWrap, "ui-btn-play-green", null, 0, () => App.I.PlayLevel(Save.D.level));
            playImg = playBtn.targetGraphic as UnityEngine.UI.Image;
            UI.Place((RectTransform)playBtn.transform, new Vector2(0.5f, 0), Vector2.zero, new Vector2(256, 80), new Vector2(0.5f, 0));

            playLevelTxt = UI.Txt("lvl", playBtn.transform, "LEVEL 1", 35, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#135E24"), 4.2f);
            playLevelTxt.font = UI.bodyBold;
            UI.Stretch(playLevelTxt.rectTransform, 18f, 6f, 18f, 12f);

            // Overlapping notched golden ribbon tab locked cleanly onto top rim of pill CTA
            var playTab = UI.Img("playTab", playWrap, "ui-badge-play-tab");
            playTab.type = UnityEngine.UI.Image.Type.Simple;
            playTab.raycastTarget = false;
            UI.Place(playTab.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -5), new Vector2(114, 30), new Vector2(0.5f, 1f));
            var playTabTxt = UI.Txt("t", playTab.transform, "PLAY", 16, C.Hex("#5E3104"), true, TextAnchor.MiddleCenter);
            playTabTxt.font = UI.bodyBold;
            UI.Stretch(playTabTxt.rectTransform, 6f, 2f, 6f, 2f);

            // Flat edge-to-edge 3-tab bottom navigation dock (SHOP · HOME · MAP — ZERO Upgrades tab!)
            TabBar(home, 1);

            refreshers.Add(() =>
            {
                homeCoins.text = Save.D.coins.ToString("N0");
                int n = Save.D.level + 1;
                int area = (Save.D.level / 10) + 1;
                int inArea = (Save.D.level % 10) + 1;
                if (areaText != null) areaText.text = "AREA " + area + " · " + inArea + "/10";
                var li = App.I.Info(Save.D.level);
                bool isBoss = li != null && li.boss;
                bool isHard = li != null && li.hard && !isBoss;
                playLevelTxt.text = "LEVEL " + n;
                playTabTxt.text = isBoss ? "BOSS" : isHard ? "HARD" : "PLAY";
                playImg.sprite = UI.S(isBoss ? "btn-boss" : isHard ? "btn-hard" : "ui-btn-play-green");
            });
        }

        public static UnityEngine.UI.Text BuildCleanCoinPill(Transform parent, Vector2 anchor, Vector2 pos, out RectTransform pillRt, bool showPlus, Action onPlus)
        {
            var pill = UI.Img("coinPill", parent, "ui-pill-cream");
            pillRt = pill.rectTransform;
            float w = showPlus ? 132f : 110f;
            UI.Place(pillRt, anchor, pos, new Vector2(w, 40f), new Vector2(anchor.x, 0.5f));

            var ci = UI.Img("ic", pillRt, "ic-coin-gold");
            ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            UI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(-4, 0), new Vector2(40, 40), new Vector2(0, 0.5f));

            var tx = UI.Txt("n", pillRt, Save.D.coins.ToString("N0"), 20, C.Ink, true, TextAnchor.MiddleCenter);
            tx.font = UI.bodyBold;
            UI.Stretch(tx.rectTransform, 36f, 2f, showPlus ? 36f : 12f, 2f);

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

        void HomeSideSquare(Transform parent, string label, string iconSprite, Vector2 anchor, Vector2 pos, Vector2 pivot, bool showRedDot, Action onClick)
        {
            // True glossy sky-blue ROUNDED-SQUARE matching Option 1 Demo!
            var frame = UI.Img("side_" + label, parent, "ui-sq-blue");
            UI.Place(frame.rectTransform, anchor, pos, new Vector2(72, 72), pivot);

            var btn = frame.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.navigation = new Navigation { mode = Navigation.Mode.None };
            btn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); Services.Haptics.Play("ui_tap"); onClick?.Invoke(); });

            var ic = UI.Img("ic", frame.transform, iconSprite);
            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
            UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(44, 44), new Vector2(0.5f, 1f));

            var t = UI.Txt("t", frame.transform, label, 12, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.2f);
            t.font = UI.bodyBold;
            UI.Place(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 7), new Vector2(64, 16), new Vector2(0.5f, 0f));

            if (showRedDot)
            {
                var dot = UI.Img("dot", frame.transform, "ui-dot-red");
                dot.type = UnityEngine.UI.Image.Type.Simple; dot.preserveAspect = true; dot.raycastTarget = false;
                UI.Place(dot.rectTransform, new Vector2(1, 1), new Vector2(4, 4), new Vector2(16, 16), new Vector2(1, 1));
            }
        }

        void OnChestTap()
        {
            int prog = Save.D.level % 5;
            UI.Toast("Level Chest: " + prog + "/5 levels cleared (+100 coins at 5/5!)");
        }

        void OnDailyTap()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (Save.D.shop.foDay == today) { UI.Toast("Daily gift claimed! Come back tomorrow."); return; }
            Save.D.shop.foDay = today;
            Save.D.coins += 50;
            Save.Write();
            AudioMan.I.Sfx("coin", 0.8f);
            Refresh();
            UI.Toast("Daily Gift: +50 Coins!");
        }

        // Compact sleek edge-to-edge dark-navy dock (~80px height, tight icon-label pairing, rounded active golden tab!)
        void TabBar(RectTransform parent, int active)
        {
            var bar = UI.Img("tabbar", parent, "ui-tabbar-flat");
            bar.rectTransform.anchorMin = new Vector2(0, 0);
            bar.rectTransform.anchorMax = new Vector2(1, 0);
            bar.rectTransform.pivot = new Vector2(0.5f, 0);
            bar.rectTransform.anchoredPosition = Vector2.zero;
            bar.rectTransform.sizeDelta = new Vector2(0, 82);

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
                float icSz = isAct ? 60f : 52f;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, isAct ? -2 : -4), new Vector2(icSz, icSz), new Vector2(0.5f, 1f));

                var t = UI.Txt("t", cell, names[i], 14, isAct ? C.Hex("#15284E") : Color.white, true, TextAnchor.MiddleCenter, isAct ? Color.clear : C.Ink, isAct ? 0f : 2.2f);
                t.font = UI.bodyBold;
                UI.Place(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 9), new Vector2(110, 18), new Vector2(0.5f, 0f));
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
            int cur = Mathf.Clamp(Save.D.level, 0, Mathf.Max(0, totalLv - 1));

            // Pick a clean 7-level chapter window ending near `cur` so ALL 7 S-curve road bends are richly populated!
            int windowSize = 7;
            int maxStart = Mathf.Max(0, totalLv - windowSize);
            int defaultStart = Mathf.Clamp(cur - 5, 0, maxStart);
            int startIdx = Mathf.Clamp(defaultStart + mapChapterOffset, 0, maxStart);
            int endIdx = Mathf.Min(totalLv - 1, startIdx + windowSize - 1);

            // Exact S-curve asphalt road centerline coordinates on map-coastal-bg (y in [0.22..0.84], clear of Header & Bottom CTA!)
            Vector2[] roadPts =
            {
                new Vector2(-0.18f, 0.22f), // 0: Lower-left beach road (cleanly above LEVEL button!)
                new Vector2( 0.21f, 0.30f), // 1: Lower-right bend near Red Barn
                new Vector2(-0.19f, 0.41f), // 2: Mid-left bend by Windmills
                new Vector2( 0.16f, 0.52f), // 3: Center-right Stone Bridge & Lighthouse curve
                new Vector2(-0.22f, 0.63f), // 4: Upper-left S-curve
                new Vector2( 0.23f, 0.74f), // 5: Upper-right coastal cliff curve
                new Vector2(-0.04f, 0.84f), // 6: Top-center harbor avenue (cleanly below CITY MAP ribbon!)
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
                string spr = isCur ? "ui-node-cur" : isLock ? "ui-node-lock" : "ui-node-done";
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

                var node = UI.Btn("node" + i, nodesLayer, spr, (i + 1).ToString(), isCur ? 32 : 27,
                    () => { if (k <= Save.D.level) App.I.PlayLevel(k); },
                    Color.white, isCur ? C.Hex("#144D12") : isLock ? C.Hex("#323C4A") : C.Ink);
                // Keep locked orb 100% OPAQUE glossy metallic silver (prevent Unity default 50% disabled alpha!)
                var nc = node.colors; nc.disabledColor = Color.white; node.colors = nc;
                var nImg = node.targetGraphic as UnityEngine.UI.Image;
                if (nImg != null) { nImg.type = UnityEngine.UI.Image.Type.Simple; nImg.preserveAspect = true; }
                var nTxt = node.GetComponentInChildren<UnityEngine.UI.Text>();
                if (nTxt != null) nTxt.font = UI.bodyBold;
                UI.Place((RectTransform)node.transform, nodeAnchor, Vector2.zero, new Vector2(sz, sz), new Vector2(0.5f, 0.5f));
                node.interactable = !isLock;

                if (isLock)
                {
                    var lk = UI.Img("lock", node.transform, "ic-lock");
                    lk.type = UnityEngine.UI.Image.Type.Simple; lk.preserveAspect = true; lk.raycastTarget = false;
                    UI.Place(lk.rectTransform, new Vector2(1, 1), new Vector2(4, 4), new Vector2(28, 28), new Vector2(1, 1));
                }
                else if (!string.IsNullOrEmpty(li.name))
                {
                    // True ContentSizeFitter content-hugging white pill tucked neatly onto orb bottom edge!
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

            // ---------------- FLOATING TOP HEADER (Generous safe top margin -26px, single glossy "<" orb!) ----------------
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26); top.sizeDelta = new Vector2(0, 68);

            var backBg = UI.Img("back", top, "ui-btn-back-blue");
            backBg.type = UnityEngine.UI.Image.Type.Simple; backBg.preserveAspect = true;
            UI.Place(backBg.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(52, 52), new Vector2(0, 0.5f));
            var backBtn = backBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            backBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            backBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); mapChapterOffset = 0; ShowHome(); });
            var backIc = UI.Img("ic", backBg.transform, "ui-ic-white-back");
            backIc.type = UnityEngine.UI.Image.Type.Simple; backIc.preserveAspect = true; backIc.raycastTarget = false;
            UI.Stretch(backIc.rectTransform, 11f, 11f, 13f, 11f);

            Ribbon(top, "CITY MAP", new Vector2(-12, 2), 214f, 68f);

            mapCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-14, 0), out _, showPlus: false, onPlus: null);

            // ---------------- FLOATING BOTTOM CTA (Pill-rounded glossy green-gold CTA matching Home!) ----------------
            int nx = Mathf.Min(Save.D.level, Mathf.Max(0, lv.Count - 1));
            var play = UI.Btn("play", col, "ui-btn-play-green", "LEVEL " + (nx + 1), 32, () => App.I.PlayLevel(nx), Color.white, C.Hex("#135E24"));
            var playT = play.GetComponentInChildren<UnityEngine.UI.Text>();
            if (playT != null) playT.font = UI.bodyBold;
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, 44), new Vector2(236, 76), new Vector2(0.5f, 0));
        }

        // Tall, wide curved golden-orange ribbon so single-line titles ALWAYS fit with >=15% vertical margin!
        public static RectTransform Ribbon(Transform parent, string title, Vector2 pos, float w, float h = 68f, bool hard = false)
        {
            var r = UI.Img("ribbon", parent, hard ? "ribbon-hard" : "ui-ribbon-wide");
            r.type = UnityEngine.UI.Image.Type.Simple;
            r.preserveAspect = false;
            UI.Place(r.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(w, h));
            var t = UI.Txt("t", r.transform, title, Mathf.Clamp(h * 0.40f, 20f, 28f), Color.white, true, TextAnchor.MiddleCenter, C.Hex("#6E2D04"), 3.4f);
            t.font = UI.bodyBold;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 15;
            t.resizeTextMaxSize = Mathf.RoundToInt(Mathf.Clamp(h * 0.40f, 20f, 28f));
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            UI.Stretch(t.rectTransform, w * 0.14f, h * 0.24f, w * 0.14f, h * 0.16f);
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

            var rib = Ribbon(panel.transform, "SETTINGS", Vector2.zero, 252f, 70f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 2f);

            // Chunky circular glossy red Close "X" button overlapping top-right corner of card
            var closeBg = UI.Img("closeX", panel.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(10, 10), new Vector2(44, 44), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh(); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            ToggleRowLayout(panel.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v);
            ToggleRowLayout(panel.transform, "Music", () => Save.D.music, v => Save.D.music = v);
            if (Application.isMobilePlatform)
                ToggleRowLayout(panel.transform, "Vibration", () => Save.D.vib, v => Save.D.vib = v);
            bool anyBooster = false;
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) anyBooster = true;
            if (anyBooster)
                ToggleRowLayout(panel.transform, "Booster confirmation", () => Save.D.bconf, v => Save.D.bconf = v);
            ToggleRowLayout(panel.transform, "Reduce motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); });

            // Primary glossy DONE button cleanly positioned first (safe from accidental destructive taps!)
            var spTop = UI.Node("spTop", panel.transform);
            spTop.gameObject.AddComponent<LayoutElement>().preferredHeight = 6f;

            var doneWrap = UI.Node("doneWrap", panel.transform);
            doneWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 62f;
            var done = UI.Btn("done", doneWrap, "ui-btn-green-rect", "DONE", 24, () =>
            {
                Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh();
            }, Color.white, C.Hex("#135E24"));
            var doneTxt = done.GetComponentInChildren<UnityEngine.UI.Text>();
            if (doneTxt != null) doneTxt.font = UI.bodyBold;
            UI.Place((RectTransform)done.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(214, 58));

            // Subtle divider + distinct outlined red danger button separated cleanly below DONE!
            var div = UI.Rect("div", panel.transform, new Color(0.75f, 0.78f, 0.85f, 0.55f));
            div.gameObject.AddComponent<LayoutElement>().preferredHeight = 1.5f;

            var restartWrap = UI.Node("restartWrap", panel.transform);
            restartWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            var restart = UI.Btn("restartAll", restartWrap, "ui-btn-danger-outline", null, 0, () => ConfirmRestart(panel.transform));
            UI.Place((RectTransform)restart.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 42));
            var rh = UI.Node("h", restart.transform); UI.Stretch(rh, 12f, 2f, 12f, 2f);
            var rl = rh.gameObject.AddComponent<HorizontalLayoutGroup>();
            rl.spacing = 8f; rl.childAlignment = TextAnchor.MiddleCenter;
            rl.childControlWidth = false; rl.childControlHeight = false; rl.childForceExpandWidth = false; rl.childForceExpandHeight = false;
            var rIc = UI.Img("ic", rh, "ui-ic-white-reset", C.Hex("#D6302B")); rIc.type = UnityEngine.UI.Image.Type.Simple; rIc.preserveAspect = true; rIc.raycastTarget = false; rIc.rectTransform.sizeDelta = new Vector2(18, 18);
            var rt = UI.Txt("t", rh, "Restart from Level 1", 14, C.Hex("#C42420"), true, TextAnchor.MiddleCenter); rt.font = UI.bodyBold; rt.rectTransform.sizeDelta = new Vector2(162, 24);
        }

        public static void ToggleRowLayout(Transform parent, string label, Func<bool> get, Action<bool> set)
        {
            var row = UI.Img("row " + label, parent, "ui-pill-ice");
            var le = row.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 48f; le.minHeight = 48f;

            var t = UI.Txt("t", row.transform, label, 15, C.Ink, true, TextAnchor.MiddleLeft);
            t.font = UI.bodyBold;
            UI.Stretch(t.rectTransform, 16f, 4f, 114f, 4f);

            bool cur = get();
            var tog = UI.Img("tog", row.transform, cur ? "tog-on" : "tog-off");
            tog.type = UnityEngine.UI.Image.Type.Simple; tog.preserveAspect = true; tog.raycastTarget = false;
            tog.color = cur ? Color.white : C.Hex("#D0DCEB");
            UI.Place(tog.rectTransform, new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(58, 28), new Vector2(1, 0.5f));

            var st = UI.Txt("s", row.transform, cur ? "ON" : "OFF", 13, cur ? C.Hex("#1A7A2C") : C.Hex("#64748B"), true, TextAnchor.MiddleRight);
            st.font = UI.bodyBold;
            UI.Place(st.rectTransform, new Vector2(1, 0.5f), new Vector2(-76, 0), new Vector2(36, 26), new Vector2(1, 0.5f));

            var b = row.gameObject.AddComponent<UnityEngine.UI.Button>();
            b.targetGraphic = row;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() =>
            {
                bool v = !get(); set(v); Save.Write();
                tog.sprite = UI.S(v ? "tog-on" : "tog-off");
                tog.color = v ? Color.white : C.Hex("#D0DCEB");
                st.text = v ? "ON" : "OFF";
                st.color = v ? C.Hex("#1A7A2C") : C.Hex("#64748B");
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
            UI.Blocker(r, new Color(0, 0, 0, 0.45f));
            var p = UI.Panel("p", r, "ui-panel-clean", new Vector2(316, 244), 1.0f, out var inner, 24f, 22f, 20f);
            var t1 = UI.Txt("t1", inner, "You'll lose all progress", 24, C.Ink, true, TextAnchor.MiddleCenter);
            UI.Place(t1.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(260, 36), new Vector2(0.5f, 1));
            var t2 = UI.Txt("t2", inner, "Level, coins and boosters go back to zero.", 17, C.Body, false, TextAnchor.MiddleCenter);
            UI.Place(t2.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -54), new Vector2(250, 52), new Vector2(0.5f, 1));

            var cancel = UI.Btn("cancel", inner, "ui-pill-ice", "CANCEL", 20, () => Destroy(r.gameObject), C.Ink, Color.clear);
            UI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(-68, 4), new Vector2(122, 52), new Vector2(0.5f, 0));
            var ok = UI.Btn("restart", inner, "ui-btn-green-rect", "RESTART", 20, () => { Save.Restart(); Destroy(settings.gameObject); settings = null; ShowHome(); });
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(68, 4), new Vector2(122, 52), new Vector2(0.5f, 0));
        }

        // ---------------------------------------------------------------- Shop (Atmospheric Sky + Sleek Rounded-Rect Cards + Unified Outlined Icons!)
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
            // Balanced arched SHOP ribbon + clean top-right coin pill
            Ribbon(top, "SHOP", new Vector2(-24, 2), 192f, 68f);
            shopCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-12, 0), out _, showPlus: false, onPlus: null);

            var listHost = UI.Node("listHost", col);
            UI.Stretch(listHost, 0, 92, 0, 102);
            UI.ScrollList("scroll", listHost, out var content, 12f, new RectOffset(14, 14, 6, 18));

            foreach (var b in Boosters.All)
            {
                var def = b;
                var row = UI.Img("bst_" + def.key, content, "ui-card-shop");
                var rle = row.gameObject.AddComponent<LayoutElement>();
                rle.preferredHeight = 112f; rle.minHeight = 112f;

                var inner = UI.Node("inner", row.transform);
                UI.Stretch(inner, 14f, 14f, 14f, 14f);

                // Clean glossy sky-blue icon tile behind each booster icon for cohesive visual framing
                var icTile = UI.Img("icTile", inner, "ui-pill-ice");
                UI.Place(icTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(74, 74), new Vector2(0, 0.5f));
                var ic = UI.Img("ic", icTile.transform, def.icon);
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Stretch(ic.rectTransform, 6f, 6f, 6f, 6f);

                var info = UI.Node("info", inner);
                UI.Stretch(info, 84f, 0f, 114f, 0f);
                var nm = UI.Txt("nm", info, def.name.ToUpperInvariant() + " ×" + def.packN, 17, C.Ink, true, TextAnchor.UpperLeft);
                nm.font = UI.bodyBold;
                nm.rectTransform.anchorMin = new Vector2(0, 1); nm.rectTransform.anchorMax = new Vector2(1, 1); nm.rectTransform.pivot = new Vector2(0, 1); nm.rectTransform.sizeDelta = new Vector2(0, 24);
                var ln = UI.Txt("ln", info, def.line, 13, C.Body, false, TextAnchor.MiddleLeft);
                ln.rectTransform.anchorMin = new Vector2(0, 0.36f); ln.rectTransform.anchorMax = new Vector2(1, 0.72f); ln.rectTransform.offsetMin = Vector2.zero; ln.rectTransform.offsetMax = Vector2.zero;

                // Clean bold light-blue pill badge for OWNED count
                var ownPill = UI.Img("ownPill", info, "ui-pill-ice");
                UI.Place(ownPill.rectTransform, new Vector2(0, 0), new Vector2(0, 2), new Vector2(96, 24), new Vector2(0, 0));
                var st = UI.Txt("st", ownPill.transform, "OWNED: " + Boosters.Stock(def.key), 12, C.Hex("#133D7A"), true, TextAnchor.MiddleCenter);
                st.font = UI.bodyBold;
                UI.Stretch(st.rectTransform, 4f, 1f, 4f, 1f);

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
                UI.Place((RectTransform)bt.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(104, 52));
                var bh = UI.Node("c", bt.transform); UI.Stretch(bh, 8f, 4f, 8f, 4f);
                var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 6f; hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = false; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                var ci = UI.Img("ci", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false; ci.rectTransform.sizeDelta = new Vector2(24, 24);
                var ct = UI.Txt("ct", bh, def.packCost.ToString(), 20, Color.white, true, TextAnchor.MiddleCenter, afford ? C.Hex("#134A14") : C.Hex("#2A3342"), 2.4f); ct.font = UI.bodyBold; ct.rectTransform.sizeDelta = new Vector2(48, 30);
            }

            // Free Daily Coin Deal card (distinct warm-gold featured card tint!)
            var dailyCard = UI.Img("dailyDeal", content, "ui-card-shop-gold");
            dailyCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 104f;
            var din = UI.Node("inner", dailyCard.transform); UI.Stretch(din, 14f, 14f, 14f, 14f);
            var dicTile = UI.Img("dicTile", din, "ui-pill-ice");
            UI.Place(dicTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(74, 74), new Vector2(0, 0.5f));
            var dic = UI.Img("ic", dicTile.transform, "ic-daily"); dic.type = UnityEngine.UI.Image.Type.Simple; dic.preserveAspect = true; dic.raycastTarget = false;
            UI.Stretch(dic.rectTransform, 6f, 6f, 6f, 6f);
            var dtx = UI.Txt("tx", din, "DAILY FREE GIFT", 17, C.Ink, true, TextAnchor.UpperLeft);
            dtx.font = UI.bodyBold;
            UI.Place(dtx.rectTransform, new Vector2(0, 1), new Vector2(84, -8), new Vector2(160, 24), new Vector2(0, 1));
            var dsub = UI.Txt("sub", din, "+50 Coins every day", 14, C.Hex("#B85D04"), true, TextAnchor.LowerLeft);
            dsub.font = UI.bodyBold;
            UI.Place(dsub.rectTransform, new Vector2(0, 0), new Vector2(84, 12), new Vector2(160, 24), new Vector2(0, 0));
            bool claimed = Save.D.shop.foDay == DateTime.Now.ToString("yyyy-MM-dd");
            var dbt = UI.Btn("claim", din, claimed ? "ui-btn-red-dim" : "ui-btn-gold-rect", null, 0, () => { OnDailyTap(); ShowShop(); });
            UI.Place((RectTransform)dbt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 52), new Vector2(1, 0.5f));
            var dbtTxt = UI.Txt("t", dbt.transform, claimed ? "CLAIMED" : "FREE", 20, Color.white, true, TextAnchor.MiddleCenter, claimed ? C.Hex("#2A3342") : C.Hex("#7D3B03"), 2.4f);
            dbtTxt.font = UI.bodyBold; UI.Stretch(dbtTxt.rectTransform, 6f, 4f, 6f, 4f);

            // Featured Starter Booster Bundle (golden highlight + bold red BEST VALUE corner pill overlapping top-right!)
            var bunCard = UI.Img("bundleDeal", content, "ui-card-shop-gold");
            bunCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 114f;
            var bin = UI.Node("inner", bunCard.transform); UI.Stretch(bin, 14f, 14f, 14f, 14f);
            var bicTile = UI.Img("bicTile", bin, "ui-pill-ice");
            UI.Place(bicTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(74, 74), new Vector2(0, 0.5f));
            var bic = UI.Img("ic", bicTile.transform, "ic-boosts"); bic.type = UnityEngine.UI.Image.Type.Simple; bic.preserveAspect = true; bic.raycastTarget = false;
            UI.Stretch(bic.rectTransform, 6f, 6f, 6f, 6f);
            var bTitle = UI.Txt("nm", bin, "DEMOLITION BUNDLE", 16, C.Ink, true, TextAnchor.UpperLeft); bTitle.font = UI.bodyBold;
            UI.Place(bTitle.rectTransform, new Vector2(0, 1), new Vector2(84, -8), new Vector2(170, 24), new Vector2(0, 1));
            var bDesc = UI.Txt("ln", bin, "+2 of EVERY Booster!", 14, C.Hex("#6B3A04"), true, TextAnchor.LowerLeft); bDesc.font = UI.bodyBold;
            UI.Place(bDesc.rectTransform, new Vector2(0, 0), new Vector2(84, 14), new Vector2(166, 22), new Vector2(0, 0));
            // Bold red-gold BEST VALUE ribbon badge overlapping top-right rim of the featured card!
            var bTag = UI.Img("tag", bunCard.transform, "ui-badge-value-red"); bTag.raycastTarget = false;
            UI.Place(bTag.rectTransform, new Vector2(1, 1), new Vector2(-14, 10), new Vector2(106, 26), new Vector2(1, 1));
            var bTagT = UI.Txt("t", bTag.transform, "BEST VALUE", 11, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#6E0D08"), 1.8f); bTagT.font = UI.bodyBold; UI.Stretch(bTagT.rectTransform, 4f, 1f, 4f, 1f);
            int bunCost = 550;
            bool affordBun = Save.D.coins >= bunCost;
            var bbt = UI.Btn("buyBun", bin, affordBun ? "ui-btn-gold-rect" : "ui-btn-red-dim", null, 0, () =>
            {
                if (Save.D.coins < bunCost) { UI.Toast("Not enough coins"); return; }
                Save.D.coins -= bunCost;
                foreach (var b in Boosters.All) { SaveData.Set(Save.D.bseen, b.key, 1); Boosters.Add(b.key, 2); }
                AudioMan.I.Sfx("upgrade"); UI.Toast("Bundle Bought: +2 of every Booster!");
                ShowShop();
            });
            UI.Place((RectTransform)bbt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 52), new Vector2(1, 0.5f));
            var bbh = UI.Node("c", bbt.transform); UI.Stretch(bbh, 8f, 4f, 8f, 4f);
            var bbl = bbh.gameObject.AddComponent<HorizontalLayoutGroup>();
            bbl.spacing = 6f; bbl.childAlignment = TextAnchor.MiddleCenter; bbl.childControlWidth = false; bbl.childControlHeight = false; bbl.childForceExpandWidth = false; bbl.childForceExpandHeight = false;
            var bci = UI.Img("ci", bbh, "ic-coin-gold"); bci.type = UnityEngine.UI.Image.Type.Simple; bci.preserveAspect = true; bci.raycastTarget = false; bci.rectTransform.sizeDelta = new Vector2(24, 24);
            var bct = UI.Txt("ct", bbh, bunCost.ToString(), 20, Color.white, true, TextAnchor.MiddleCenter, affordBun ? C.Hex("#7D3B03") : C.Hex("#2A3342"), 2.4f); bct.font = UI.bodyBold; bct.rectTransform.sizeDelta = new Vector2(48, 30);

            TabBar(shop, 0);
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
