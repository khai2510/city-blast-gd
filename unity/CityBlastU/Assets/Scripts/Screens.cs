// Menu screens of the store build (spec: unity/PORT-NOTES.md §Screens): studio card, Home, City Map, Upgrades, Settings,
// and the Shop (built, hidden while Config.IAP_READY is false, as the web store build hides it).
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
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        RectTransform home, map, upg, settings, shop;
        Text homeCoins, signText, playSub, upgCoins, mapCoins;
        Image playImg;
        readonly List<Action> refreshers = new List<Action>();

        void Awake() { I = this; }

        // ---------------------------------------------------------------- studio card (cold start)
        public IEnumerator Studio()
        {
            var r = UI.Full("studio", UI.root);
            var bg = UI.Rect("bg", r, C.Hex("#18243D")); UI.Stretch(bg.rectTransform);
            var glow = UI.Img("glow", r, null, C.Hex("#26386A")); UI.Place(glow.rectTransform, new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(700, 700));
            glow.sprite = Sprite.Create(Radial(), new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            var logo = UI.Img("logo", r, "Home/studio-logo"); logo.preserveAspect = true;
            UI.Place(logo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Mathf.Min(UI.Size.x * 0.6f, 300f), 300f));
            var cg = r.gameObject.AddComponent<CanvasGroup>();
            logo.color = new Color(1, 1, 1, 0);
            float t0 = Time.unscaledTime;
            yield return new WaitForSecondsRealtime(0.06f);
            yield return UI.Tween(0.56f, x => { logo.color = new Color(1, 1, 1, x); logo.transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, UI.OutCubic(x)); });
            while (Time.unscaledTime - t0 < 1.2f) yield return null;   // shown at least 1.2 s (the game is ready: it is built in Awake)
            yield return UI.Tween(0.32f, x => cg.alpha = 1 - x);
            Destroy(r.gameObject);
        }

        static Texture2D Radial()
        {
            var t = new Texture2D(64, 64); var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 32f; px[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01(1 - d)); }
            t.SetPixels(px); t.Apply(); return t;
        }

        public void Refresh() { foreach (var f in refreshers) f(); }

        // ---------------------------------------------------------------- Home
        public void ShowHome()
        {
            HideAll();
            AudioMan.I.Music("menu");
            if (home == null) BuildHome();
            home.gameObject.SetActive(true);
            Refresh();
        }

        public void HideAll() { foreach (var r in new[] { home, map, upg, settings, shop }) if (r != null) r.gameObject.SetActive(false); }
        public bool HomeVisible { get { return home != null && home.gameObject.activeSelf; } }
        public RectTransform HomeCoinPill;

        void BuildHome()
        {
            home = UI.Full("home", UI.root);
            home.SetAsFirstSibling();
            // the plate (864 x 1536 px art), scaled to cover the screen
            var plate = UI.Node("plate", home); plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 0.5f); plate.sizeDelta = new Vector2(864, 1536);
            var cover = plate.gameObject.AddComponent<PlateCover>();
            var bg = UI.Img("bg", plate, "Home/e1-plate-864x1536"); UI.Stretch(bg.rectTransform); bg.raycastTarget = true;
            var hero = UI.Img("hero", plate, "Home/e2-hero"); PlatePx(hero.rectTransform, 358, 348, 391, 588);
            // logo "CITY / BLAST!"
            var logo = UI.Node("logo", plate); PlatePx(logo, 246, 140, 373, 238);
            var l1 = UI.Txt("city", logo, "CITY", 110, Color.white, true, TextAnchor.UpperCenter, C.Ink, 10); UI.Stretch(l1.rectTransform);
            var l2 = UI.Txt("blast", logo, "BLAST!", 150, C.Gold, true, TextAnchor.LowerCenter, C.Ink, 12); UI.Stretch(l2.rectTransform);
            // crane sign "LEVEL N" (swings +-2 deg), opens the Map
            var sign = UI.Node("sign", plate); PlatePx(sign, 437 - 62, 452, 124, 64);
            signText = UI.Txt("t", sign, "LEVEL 1", 36, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 5); UI.Stretch(signText.rectTransform);
            var sb = sign.gameObject.AddComponent<Image>(); sb.color = new Color(0, 0, 0, 0); var sbb = sign.gameObject.AddComponent<Button>(); sbb.onClick.AddListener(ShowMap);
            sign.gameObject.AddComponent<Swing>();
            // Map bubble
            var mb = UI.Btn("mapB", plate, "node-cur", null, 0, ShowMap); PlatePx((RectTransform)mb.transform, 711 - 70, 463 - 70, 140, 140);
            var mt = UI.Txt("t", mb.transform, "MAP", 46, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 6); UI.Stretch(mt.rectTransform);
            // top row: avatar, coin pill, gear (screen-anchored, inside the safe area)
            var top = UI.Node("top", home); top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1); top.sizeDelta = new Vector2(0, 60);
            top.gameObject.AddComponent<SafeTop>();
            var av = UI.Img("avatar", top, "hm-avatar"); UI.Place(av.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(50, 50), new Vector2(0, 0.5f));
            homeCoins = UI.CoinPill(top, new Vector2(0.5f, 0.5f), Vector2.zero, out HomeCoinPill);
            var gear = UI.Btn("gear", top, "btn-round", null, 0, () => ShowSettings(null)); UI.Place((RectTransform)gear.transform, new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(52, 52), new Vector2(1, 0.5f));
            var gi = UI.Img("i", gear.transform, "Home/e7v2-gear"); UI.Stretch(gi.rectTransform); gi.raycastTarget = false;
            // Play button above the tab bar
            var play = UI.Btn("play", home, "btn-green", "PLAY", 40, () => App.I.PlayLevel(Save.D.level));
            playImg = play.targetGraphic as Image;
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(250, 92), new Vector2(0.5f, 0)); UI.FitSlice(playImg);
            var lab = play.GetComponentInChildren<Text>(); lab.rectTransform.offsetMin = new Vector2(0, 18);
            playSub = UI.Txt("sub", play.transform, "Level 1", 16, Color.white, false, TextAnchor.LowerCenter, C.BtnOl, 2); UI.Stretch(playSub.rectTransform); playSub.rectTransform.offsetMin = new Vector2(0, 12);
            TabBar(home, 0);
            refreshers.Add(() =>
            {
                homeCoins.text = Save.D.coins.ToString();
                int n = Save.D.level + 1; var li = App.I.Info(Save.D.level);
                signText.text = "LEVEL " + n;
                playSub.text = li != null && li.boss ? "Boss · Level " + n : li != null && li.hard ? "Hard · Level " + n : "Level " + n;
                playImg.sprite = UI.S(li != null && li.boss ? "btn-boss-m" : li != null && li.hard ? "btn-hard-m" : "btn-green");
            });
        }

        static void PlatePx(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h);
        }

        void TabBar(RectTransform parent, int active)
        {
            var bar = UI.Img("tabbar", parent, "tabbar"); UI.Place(bar.rectTransform, new Vector2(0.5f, 0), Vector2.zero, new Vector2(UI.Size.x + 4, 96), new Vector2(0.5f, 0));
            bar.rectTransform.anchorMin = new Vector2(0, 0); bar.rectTransform.anchorMax = new Vector2(1, 0); bar.rectTransform.sizeDelta = new Vector2(0, 96);
            string[] icons = { "Home/e6v2-home", "Home/e6v2-upgrades" }; string[] names = { "HOME", "UPGRADES" };
            for (int i = 0; i < 2; i++)
            {
                int k = i;
                var cell = UI.Node("tab" + i, bar.transform); cell.anchorMin = new Vector2(i * 0.5f, 0); cell.anchorMax = new Vector2(i * 0.5f + 0.5f, 1); cell.offsetMin = new Vector2(8, 8); cell.offsetMax = new Vector2(-8, -6);
                if (i == active) { var on = UI.Img("on", cell, "tab-on"); UI.Stretch(on.rectTransform); }
                var b = cell.gameObject.AddComponent<Image>(); b.color = new Color(0, 0, 0, 0);
                var btn = cell.gameObject.AddComponent<Button>(); btn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); if (k == 0) ShowHome(); else ShowUpgrades(); });
                var ic = UI.Img("ic", cell, icons[i]); UI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -2), new Vector2(54, 54), new Vector2(0.5f, 1)); ic.raycastTarget = false;
                var t = UI.Txt("t", cell, names[i], 18, Color.white, true, TextAnchor.LowerCenter, C.Ink, 3); UI.Stretch(t.rectTransform);
            }
            bar.gameObject.AddComponent<SafeBottom>();
        }

        // ---------------------------------------------------------------- City Map (replay beaten levels)
        public void ShowMap()
        {
            HideAll();
            if (map != null) Destroy(map.gameObject);
            map = UI.Full("map", UI.root);
            var bg = UI.Rect("bg", map, C.Hex("#8CCBFF")); UI.Stretch(bg.rectTransform);
            var top = UI.Node("top", map); top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1); top.sizeDelta = new Vector2(0, 64); top.gameObject.AddComponent<SafeTop>();
            var back = UI.Btn("back", top, "btn-round", null, 0, ShowHome); UI.Place((RectTransform)back.transform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(52, 52), new Vector2(0, 0.5f));
            var bi = UI.Img("i", back.transform, "ic-back"); UI.Stretch(bi.rectTransform); bi.raycastTarget = false;
            Ribbon(top, "CITY MAP", new Vector2(0, -2), 220);
            mapCoins = UI.CoinPill(top, new Vector2(1, 0.5f), new Vector2(-14, 0), out var _); ((RectTransform)mapCoins.transform.parent).pivot = new Vector2(1, 0.5f);
            var lv = App.I.levels; int cur = Save.D.level;
            float y0 = 190;
            for (int i = 0; i < lv.Count; i++)
            {
                int k = i; var li = lv[i];
                string spr = i == cur ? "node-cur" : i > cur ? "node-lock" : li.boss ? "node-boss" : li.hard ? "node-open-hard" : "node-open";
                var n = UI.Btn("node" + i, map, spr, i > cur ? null : (i + 1).ToString(), 40, () => { if (k <= Save.D.level) App.I.PlayLevel(k); });
                float x = (i % 2 == 0 ? -1 : 1) * 70f * Mathf.Sin(i * 1.3f);
                UI.Place((RectTransform)n.transform, new Vector2(0.5f, 0), new Vector2(x, y0 + i * 110), new Vector2(92, 92), new Vector2(0.5f, 0.5f));
                n.interactable = i <= cur;
            }
            var lim = UI.Img("limits", map, "btn-cream"); UI.Place(lim.rectTransform, new Vector2(0.5f, 0), new Vector2(0, y0 + lv.Count * 110 + 10), new Vector2(220, 64), new Vector2(0.5f, 0.5f)); UI.FitSlice(lim);
            var lt = UI.Txt("t", lim.transform, "CITY LIMITS", 30, C.Ink, true); UI.Stretch(lt.rectTransform);
            int nx = Mathf.Min(Save.D.level, lv.Count - 1);
            var play = UI.Btn("play", map, "btn-green", "LEVEL " + (nx + 1), 34, () => App.I.PlayLevel(nx));
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(240, 80), new Vector2(0.5f, 0)); UI.FitSlice(play.targetGraphic as Image);
            play.gameObject.AddComponent<SafeBottom>();
        }

        public static void Ribbon(Transform parent, string title, Vector2 pos, float w, bool hard = false)
        {
            var r = UI.Img("ribbon", parent, hard ? "ribbon-hard" : "ribbon"); UI.Place(r.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(w, 64)); UI.FitSlice(r);
            var t = UI.Txt("t", r.transform, title, 32, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Stretch(t.rectTransform); t.rectTransform.offsetMin = new Vector2(0, 10);
        }

        // ---------------------------------------------------------------- Upgrades
        public void ShowUpgrades()
        {
            HideAll();
            if (upg != null) Destroy(upg.gameObject);
            upg = UI.Full("upgrades", UI.root);
            var bg = UI.Rect("bg", upg, C.Hex("#9FD6FF")); UI.Stretch(bg.rectTransform);
            var top = UI.Node("top", upg); top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1); top.sizeDelta = new Vector2(0, 64); top.gameObject.AddComponent<SafeTop>();
            Ribbon(top, "UPGRADES", new Vector2(-40, -2), 230);
            upgCoins = UI.CoinPill(top, new Vector2(1, 0.5f), new Vector2(-14, 0), out var _); ((RectTransform)upgCoins.transform.parent).pivot = new Vector2(1, 0.5f);
            var sub = UI.Txt("sub", upg, "Permanent. Paid with coins only.", 18, C.Body, false); UI.Place(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(360, 30));
            sub.gameObject.AddComponent<SafeTop>().extra = -70;
            bool anyBooster = false; foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) anyBooster = true;
            for (int i = 0; i < Economy.Upgrades.Length; i++)
            {
                var u = Economy.Upgrades[i];
                var row = UI.Img("row " + u.id, upg, "panel"); UI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -175 - i * 106), new Vector2(370, 96), new Vector2(0.5f, 1));
                row.gameObject.AddComponent<SafeTop>().extra = -70; row.pixelsPerUnitMultiplier = 2f;
                int l = Economy.Level(u.id);
                var nm = UI.Txt("name", row.transform, u.name.ToUpperInvariant(), 26, C.Ink, true, TextAnchor.UpperLeft); UI.Place(nm.rectTransform, new Vector2(0, 1), new Vector2(18, -10), new Vector2(220, 30), new Vector2(0, 1));
                bool locked = u.id == "pocket" && !anyBooster;
                string eff = locked ? "Unlocks with your first booster" : l >= u.max ? Economy.Effect(u.id, l) : Economy.Effect(u.id, l) + "  ›  " + Economy.Effect(u.id, l + 1);
                var ef = UI.Txt("eff", row.transform, eff, 17, C.Body, false, TextAnchor.UpperLeft); UI.Place(ef.rectTransform, new Vector2(0, 1), new Vector2(18, -40), new Vector2(220, 24), new Vector2(0, 1));
                for (int p = 0; p < u.max; p++) { var pip = UI.Rect("pip", row.transform, p < l ? C.Gold : new Color(0, 0, 0, 0.15f)); UI.Place(pip.rectTransform, new Vector2(0, 0), new Vector2(18 + p * 22, 14), new Vector2(18, 10), Vector2.zero); }
                if (locked)
                {
                    var lk = UI.Img("lock", row.transform, "ic-lock"); UI.Place(lk.rectTransform, new Vector2(1, 0.5f), new Vector2(-60, 0), new Vector2(44, 44));
                    var lt = UI.Txt("lv", row.transform, "Lv." + Boosters.All[0].unlockAt, 22, C.Ink, true); UI.Place(lt.rectTransform, new Vector2(1, 0.5f), new Vector2(-20, -24), new Vector2(60, 24));
                }
                else if (l >= u.max)
                {
                    var mx = UI.Txt("max", row.transform, "MAX", 30, C.Green, true, TextAnchor.MiddleCenter, Color.white, 2); UI.Place(mx.rectTransform, new Vector2(1, 0.5f), new Vector2(-70, 0), new Vector2(110, 50));
                }
                else
                {
                    int cost = u.cost[l]; var id = u.id;
                    var bt = UI.Btn("buy", row.transform, "btn-green", "  " + cost, 28, () => Buy(id));
                    UI.Place((RectTransform)bt.transform, new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(118, 58), new Vector2(1, 0.5f)); UI.FitSlice(bt.targetGraphic as Image);
                    var ci = UI.Img("c", bt.transform, "ic-coin"); UI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(34, 34), new Vector2(0, 0.5f)); ci.raycastTarget = false;
                    if (Save.D.coins < cost) { var g = bt.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0.55f; }
                }
            }
            TabBar(upg, 1);
        }

        void Buy(string id)
        {
            UpgDef u = null; foreach (var x in Economy.Upgrades) if (x.id == id) u = x;
            int l = Economy.Level(id); if (u == null || l >= u.max) return;
            int cost = u.cost[l];
            if (Save.D.coins < cost) { UI.Toast("Not enough coins"); return; }
            Save.D.coins -= cost; Economy.SetLevel(id, l + 1); Save.Write();
            AudioMan.I.Sfx("upgrade"); Services.Haptics.Play("upgrade"); Services.Analytics.Event("upgrade", new Dictionary<string, object> { { "id", id }, { "level", l + 1 } });
            ShowUpgrades();
        }

        // ---------------------------------------------------------------- Settings (Home gear) and its rows (also used by Pause)
        public void ShowSettings(Action onClose)
        {
            if (settings != null) Destroy(settings.gameObject);
            settings = UI.Full("settings", UI.root);
            UI.Blocker(settings, C.Dim);
            var panel = UI.Img("panel", settings, "panel"); UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 520)); panel.pixelsPerUnitMultiplier = 1.5f;
            Ribbon(panel.transform, "SETTINGS", new Vector2(0, 250), 250);
            float y = 170;
            ToggleRow(panel.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v, ref y);
            ToggleRow(panel.transform, "Music", () => Save.D.music, v => Save.D.music = v, ref y);
            if (Application.isMobilePlatform) ToggleRow(panel.transform, "Vibration", () => Save.D.vib, v => Save.D.vib = v, ref y);
            bool anyBooster = false; foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) anyBooster = true;
            if (anyBooster) ToggleRow(panel.transform, "Booster confirmation", () => Save.D.bconf, v => Save.D.bconf = v, ref y);
            ToggleRow(panel.transform, "Reduce motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, ref y);
            if (Config.IAP_READY)
            {
                var rs = UI.Btn("restore", panel.transform, "btn-cream", "RESTORE PURCHASES", 22, () => Services.IAP.Restore(l => UI.Toast(l.Count > 0 ? "Restored: " + string.Join(", ", l) : "Nothing to restore on this Apple ID")), C.Ink, Color.white);
                UI.Place((RectTransform)rs.transform, new Vector2(0.5f, 0.5f), new Vector2(0, y - 10), new Vector2(260, 48)); UI.FitSlice(rs.targetGraphic as Image); y -= 58;
            }
            var restart = UI.Btn("restartAll", panel.transform, null, null, 0, () => ConfirmRestart(panel.transform));
            ((Image)restart.targetGraphic).color = new Color(0, 0, 0, 0);
            UI.Place((RectTransform)restart.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(260, 36));
            var rt = UI.Txt("t", restart.transform, "Restart from Level 1", 18, C.Body, false); UI.Stretch(rt.rectTransform);
            var done = UI.Btn("done", panel.transform, "btn-green", "DONE", 32, () => { Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh(); });
            UI.Place((RectTransform)done.transform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(200, 70), new Vector2(0.5f, 0)); UI.FitSlice(done.targetGraphic as Image);
        }

        public static void ToggleRow(Transform parent, string label, Func<bool> get, Action<bool> set, ref float y)
        {
            var row = UI.Img("row " + label, parent, "btn-cream"); UI.Place(row.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(292, 48)); UI.FitSlice(row);
            var t = UI.Txt("t", row.transform, label, 20, C.Body, false, TextAnchor.MiddleLeft); UI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(22, 0), new Vector2(180, 40), new Vector2(0, 0.5f));
            var tog = UI.Img("tog", row.transform, get() ? "tog-on" : "tog-off"); UI.Place(tog.rectTransform, new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(70, 36), new Vector2(1, 0.5f));
            var st = UI.Txt("s", row.transform, get() ? "ON" : "OFF", 16, C.Body, true); UI.Place(st.rectTransform, new Vector2(1, 0.5f), new Vector2(-88, 0), new Vector2(40, 30), new Vector2(1, 0.5f));
            var b = row.gameObject.AddComponent<Button>(); b.targetGraphic = row;
            b.onClick.AddListener(() => { bool v = !get(); set(v); Save.Write(); tog.sprite = UI.S(v ? "tog-on" : "tog-off"); st.text = v ? "ON" : "OFF"; AudioMan.I.Sfx("tap", 0.6f); Services.Haptics.Play("ui_tap"); });
            y -= 56;
        }

        void ConfirmRestart(Transform panel)
        {
            var r = UI.Full("confirm", settings);
            UI.Blocker(r, new Color(0, 0, 0, 0.35f));
            var p = UI.Img("p", r, "panel"); UI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 260)); p.pixelsPerUnitMultiplier = 1.5f;
            var t1 = UI.Txt("t1", p.transform, "You'll lose all progress", 28, C.Ink, true); UI.Place(t1.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(270, 40));
            var t2 = UI.Txt("t2", p.transform, "Level, coins and upgrades go back to zero.", 18, C.Body, false); UI.Place(t2.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -95), new Vector2(250, 60));
            var cancel = UI.Btn("cancel", p.transform, "btn-cream", "CANCEL", 24, () => Destroy(r.gameObject), C.Ink, Color.white);
            UI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(-70, 24), new Vector2(124, 56), new Vector2(0.5f, 0)); UI.FitSlice(cancel.targetGraphic as Image);
            var ok = UI.Btn("restart", p.transform, "btn-green", "RESTART", 24, () => { Save.Restart(); Destroy(settings.gameObject); settings = null; ShowHome(); });
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(70, 24), new Vector2(124, 56), new Vector2(0.5f, 0)); UI.FitSlice(ok.targetGraphic as Image);
        }

        // ---------------------------------------------------------------- Shop (hidden in the store build: Config.IAP_READY = false)
        public static readonly string[,] Catalog =
        {
            { "cb.coins.600", "600 coins", "" }, { "cb.coins.1700", "1,700 coins", "+13% bonus" }, { "cb.coins.3800", "3,800 coins", "POPULAR" },
            { "cb.coins.8500", "8,500 coins", "+41% bonus" }, { "cb.coins.24000", "24,000 coins", "BEST VALUE" },
            { "cb.bundle.small", "Small Bundle: 1,000 coins + 2 of each booster", "" }, { "cb.bundle.builder", "Builder Bundle: 2,500 coins + 4 of each booster", "POPULAR" },
            { "cb.bundle.mega", "Mega Bundle: 6,000 coins + 10 of each booster", "" },
        };

        public void ShowShop()
        {
            if (!Config.IAP_READY) { UI.Toast("Shop: coming soon"); return; }
            HideAll();
            if (shop != null) Destroy(shop.gameObject);
            shop = UI.Full("shop", UI.root);
            var bg = UI.Rect("bg", shop, C.Hex("#9FD6FF")); UI.Stretch(bg.rectTransform);
            Ribbon(shop, "SHOP", new Vector2(0, 340), 220);
            for (int i = 0; i < Catalog.GetLength(0); i++)
            {
                string id = Catalog[i, 0];
                var row = UI.Btn("p" + i, shop, "btn-cream", Catalog[i, 1] + "   " + Services.IAP.PriceLabel(id), 18, () => Services.IAP.Purchase(id, (ok, err) => { if (!ok && err != "cancel") UI.Toast(err); }), C.Ink, Color.white);
                UI.Place((RectTransform)row.transform, new Vector2(0.5f, 0.5f), new Vector2(0, 260 - i * 62), new Vector2(350, 54)); UI.FitSlice(row.targetGraphic as Image);
            }
            var foot = UI.Txt("foot", shop, "Prices come from the App Store in your currency. Coins and boosters are consumable; No Ads is permanent.", 14, C.Body, false);
            UI.Place(foot.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(340, 50));
            TabBar(shop, 0);
        }

        void LateUpdate()
        {
            if (upgCoins != null && upg != null && upg.gameObject.activeSelf) upgCoins.text = Save.D.coins.ToString();
        }
    }

    // keeps the 864 x 1536 Home plate covering the screen
    public class PlateCover : MonoBehaviour
    {
        void LateUpdate()
        {
            var p = (RectTransform)transform.parent; var s = Mathf.Max(p.rect.width / 864f, p.rect.height / 1536f);
            transform.localScale = Vector3.one * s;
        }
    }

    public class Swing : MonoBehaviour { void Update() { transform.localRotation = Quaternion.Euler(0, 0, 2f * Mathf.Sin(Time.unscaledTime * 1.6f)); } }

    // top / bottom bands follow the device safe area
    public class SafeTop : MonoBehaviour
    {
        public float extra; Vector2 basePos; bool init;
        void LateUpdate()
        {
            var r = (RectTransform)transform; if (!init) { basePos = r.anchoredPosition; init = true; }
            float inset = (Screen.height - Screen.safeArea.yMax) / Mathf.Max(0.01f, UI.Scale);
            r.anchoredPosition = basePos + new Vector2(0, -inset);
        }
    }
    public class SafeBottom : MonoBehaviour
    {
        Vector2 basePos; bool init;
        void LateUpdate()
        {
            var r = (RectTransform)transform; if (!init) { basePos = r.anchoredPosition; init = true; }
            float inset = Screen.safeArea.yMin / Mathf.Max(0.01f, UI.Scale);
            r.anchoredPosition = basePos + new Vector2(0, inset);
        }
    }
}
