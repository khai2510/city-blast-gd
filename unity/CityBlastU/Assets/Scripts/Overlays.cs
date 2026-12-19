// Responsive Unity-native flow overlays: CLEARED! stamp, Lose card, Pause, Intro cards, Booster GetMore, and Tutorial ring.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Overlays
    {
        static readonly Color[] Confetti = { C.Hex("#FFCB2E"), C.Hex("#FD702A"), C.Hex("#4DBA2F"), C.Hex("#2F7CF6"), Color.white, C.Hex("#E5352B") };

        // ---------------------------------------------------------------- Binary LEVEL CLEARED! Modal (Exact Match to Demo 04b — ZERO 3-Star Rating!)
        public static RectTransform Cleared(int levelN, float pct, int baseCoins, int chestProg, Action onNext, Action onHome)
        {
            int totalCoins = baseCoins;   // U-82: no TNT BONUS; CLAIM x2 doubles the win pay only (not the chest)
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("cleared", UI.root); r.SetAsLastSibling();
            r.gameObject.AddComponent<ToastTopGuard>();   // U-77c: keep chest/+2x toasts in top sky, never overlapping Win card bottom border
            // Balanced dark-navy scrim (alpha 0.42) giving crisp modal focal hierarchy over sunlit 3D scene!
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.42f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // Tall airy cream card positioned cleanly so gap to CLAIM 2x is balanced (~22px!)
            var card = UI.Img("card", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(332, 420));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 56, 26);
            vlg.spacing = 14f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Joyful upward-arched 3D golden-orange curved ribbon ("LEVEL X CLEARED!" cleanly on ONE single line!)
            var rib = Screens.Ribbon(card.transform, "LEVEL " + levelN + " CLEARED!", Vector2.zero, 352f, 94f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            // Centerpiece: Smooth glossy gold-bezel emerald Checkmark medallion backed by bright radial sunburst rays
            var medalWrap = UI.Node("medalWrap", card.transform);
            medalWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 124f;
            var rays = UI.Img("rays", medalWrap, "fx-sunburst-rays", new Color(1f, 0.90f, 0.48f, 1f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(252, 252));
            rays.gameObject.AddComponent<SlowSpin>();

            var medal = UI.Img("medal", medalWrap, "ic-check-clean");
            medal.type = UnityEngine.UI.Image.Type.Simple; medal.preserveAspect = true; medal.raycastTarget = false;
            UI.Place(medal.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 110));

            // Multi-coin gold stack + optically dead-center "+70" using ContentSizeFitter!
            var coinRow = UI.Node("coinRow", card.transform);
            coinRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var ch = coinRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            ch.spacing = 8f; ch.childAlignment = TextAnchor.MiddleCenter;
            ch.childControlWidth = true; ch.childControlHeight = false;
            ch.childForceExpandWidth = false; ch.childForceExpandHeight = false;
            var ci = UI.Img("c", coinRow, "ic-coin-stack");
            ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 52f; ciLe.preferredHeight = 46f;
            var cn = UI.Txt("n", coinRow, "+0", 42, C.Hex("#FFD12E"), true, TextAnchor.MiddleCenter, C.Hex("#6E3A00"), 3.8f);
            cn.font = UI.bodyBold;
            cn.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            cn.rectTransform.sizeDelta = new Vector2(80, 50);

            // Compact centered breakdown pill (~204 px, 1 crisp row: [check] LEVEL CLEAR +N — U-77c after U-82 removed TNT BONUS)
            var pills = UI.Node("pills", card.transform);
            pills.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            var ph = pills.gameObject.AddComponent<HorizontalLayoutGroup>();
            ph.spacing = 10f; ph.childAlignment = TextAnchor.MiddleCenter;
            ph.childControlWidth = true; ph.childControlHeight = true;
            ph.childForceExpandWidth = false; ph.childForceExpandHeight = true;

            var p1 = UI.Img("clearPill", pills, "ui-pill-ice");
            var p1Le = p1.gameObject.AddComponent<LayoutElement>(); p1Le.preferredWidth = 204f; p1Le.minWidth = 196f;
            var p1Row = UI.Node("row", p1.transform); UI.Stretch(p1Row, 12f, 4f, 12f, 4f);
            var p1Hlg = p1Row.gameObject.AddComponent<HorizontalLayoutGroup>();
            p1Hlg.spacing = 8f; p1Hlg.childAlignment = TextAnchor.MiddleCenter;
            p1Hlg.childControlWidth = true; p1Hlg.childControlHeight = false; p1Hlg.childForceExpandWidth = false; p1Hlg.childForceExpandHeight = false;
            var p1ic = UI.Img("ic", p1Row, "ui-badge-check-green"); p1ic.type = UnityEngine.UI.Image.Type.Simple; p1ic.preserveAspect = true; p1ic.raycastTarget = false;
            var p1icLe = p1ic.gameObject.AddComponent<LayoutElement>(); p1icLe.preferredWidth = 24f; p1icLe.preferredHeight = 24f;
            var p1Lbl = UI.Txt("l", p1Row, "LEVEL CLEAR", 13, C.Ink, true, TextAnchor.MiddleCenter); p1Lbl.font = UI.bodyBold;
            p1Lbl.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; p1Lbl.rectTransform.sizeDelta = new Vector2(90, 24);
            var p1Val = UI.Txt("v", p1Row, "+" + baseCoins, 20, C.Hex("#FFC824"), true, TextAnchor.MiddleCenter, C.Hex("#6E3A00"), 2.4f); p1Val.font = UI.bodyBold;
            p1Val.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; p1Val.rectTransform.sizeDelta = new Vector2(46, 28);

            // U-82 (Khai 18/12): TNT BONUS pill removed (no coins for leftover TNT); CLEAR is the only pill

            // Clean labeled Chest Meter: "NEXT CHEST" + "3/5" cleanly ABOVE glossy mint bar (zero text over dark/mint split!)
            var chestWrap = UI.Node("chestWrap", card.transform);
            chestWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            // U-77b: chestProg 5 only on the first win that fills the chest (Game.Win pays +100 then); say so on the card
            bool chestOpen = chestProg >= 5;
            var cLblLeft = UI.Txt("cl", chestWrap, chestOpen ? "+100 CHEST!" : "NEXT CHEST", chestOpen ? 13 : 12, chestOpen ? C.Hex("#D97A06") : C.Hex("#4A5D82"), true, TextAnchor.MiddleLeft); cLblLeft.font = UI.bodyBold;
            UI.Place(cLblLeft.rectTransform, new Vector2(0, 1), new Vector2(4, -2), new Vector2(120, 18), new Vector2(0, 1));
            var cLblRight = UI.Txt("cr", chestWrap, chestProg + " / 5", 13, C.Ink, true, TextAnchor.MiddleRight); cLblRight.font = UI.bodyBold;
            UI.Place(cLblRight.rectTransform, new Vector2(1, 1), new Vector2(-60, -2), new Vector2(60, 18), new Vector2(1, 1));
            var trk = UI.Img("track", chestWrap, "ui-bar-track-dark");
            UI.Place(trk.rectTransform, new Vector2(0, 0), new Vector2(2, 6), new Vector2(226, 24), new Vector2(0, 0));
            var fl = UI.Img("fill", trk.transform, "ui-bar-fill-white", C.Hex("#26E09B"));
            var fr = fl.rectTransform;
            fr.anchorMin = new Vector2(0, 0);
            fr.anchorMax = new Vector2(Mathf.Clamp01(chestProg / 5f), 1);
            fr.offsetMin = new Vector2(4, 4);
            fr.offsetMax = new Vector2(-3, -4);
            var chestIc = UI.Img("chest", chestWrap, "ic-chest");
            chestIc.type = UnityEngine.UI.Image.Type.Simple; chestIc.preserveAspect = true; chestIc.raycastTarget = false;
            UI.Place(chestIc.rectTransform, new Vector2(1, 0.5f), new Vector2(-2, -2), new Vector2(52, 52), new Vector2(1, 0.5f));

            // Refined glowing 4-point sparkles anchored to the Win card's arched ribbon (scales & tracks card across all aspect ratios!)
            var deco = UI.Node("celebrationDeco", card.transform);
            deco.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            deco.SetAsLastSibling();
            UI.Place(deco, new Vector2(0.5f, 1f), new Vector2(0, 18f), new Vector2(360, 96), new Vector2(0.5f, 0.5f));
            Vector2[] starPos = { new Vector2(-128, 8), new Vector2(-64, 28), new Vector2(0, 36), new Vector2(68, 26), new Vector2(132, 6), new Vector2(-156, -16), new Vector2(158, -14) };
            float[] starSz = { 26f, 20f, 24f, 22f, 26f, 16f, 18f };
            for (int i = 0; i < starPos.Length; i++)
            {
                var sp = UI.Img("sp" + i, deco, "fx-sparkle-4pt");
                sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                UI.Place(sp.rectTransform, new Vector2(0.5f, 0.5f), starPos[i], new Vector2(starSz[i], starSz[i]));
            }

            // Glossy golden-orange "CLAIM 2x" button (optically dead-center via ContentSizeFitter + exact reward clarity!)
            bool claimed2x = false;
            UnityEngine.UI.Button claimBtn = null; UnityEngine.UI.Text c2t = null;
            claimBtn = UI.Btn("claim2x", col, "ui-btn-gold-rect", null, 0, () =>
            {
                if (claimed2x) return;
                claimed2x = true;
                Save.D.coins += totalCoins; Save.Write();
                AudioMan.I.Sfx("coin", 0.9f);
                cn.text = "+" + (totalCoins * 2);
                UI.Toast("2x Bonus Claimed: +" + totalCoins + " extra coins!");
                // U-77b: the button answers the tap: CLAIMED, greyed, no second tap
                if (c2t != null) c2t.text = "CLAIMED";
                if (claimBtn != null) claimBtn.interactable = false;
            });
            UI.Place((RectTransform)claimBtn.transform, new Vector2(0.5f, 0), new Vector2(0, 122), new Vector2(216, 52), new Vector2(0.5f, 0));
            var c2h = UI.Node("h", claimBtn.transform); UI.Stretch(c2h, 12f, 8f, 12f, 4f);
            var c2l = c2h.gameObject.AddComponent<HorizontalLayoutGroup>();
            c2l.spacing = 8f; c2l.childAlignment = TextAnchor.MiddleCenter;
            c2l.childControlWidth = true; c2l.childControlHeight = false; c2l.childForceExpandWidth = false; c2l.childForceExpandHeight = false;
            var vIc = UI.Img("v", c2h, "ui-ic-white-play"); vIc.type = UnityEngine.UI.Image.Type.Simple; vIc.preserveAspect = true; vIc.raycastTarget = false;
            var vIcLe = vIc.gameObject.AddComponent<LayoutElement>(); vIcLe.preferredWidth = 26f; vIcLe.preferredHeight = 20f;
            c2t = UI.Txt("t", c2h, "CLAIM +" + totalCoins, 20, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7D3B02"), 2.6f); c2t.font = UI.bodyBold;
            c2t.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; c2t.rectTransform.sizeDelta = new Vector2(110, 32);

            // Centered Bottom Footer Container: [Home rounded square] + 14px gap + [NEXT LEVEL >] dead-center via ContentSizeFitter!
            var footRow = UI.Node("footRow", col);
            UI.Place(footRow, new Vector2(0.5f, 0), new Vector2(0, 44), new Vector2(318, 64), new Vector2(0.5f, 0));
            var fHlg = footRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 14f; fHlg.childAlignment = TextAnchor.MiddleCenter;
            fHlg.childControlWidth = false; fHlg.childControlHeight = false; fHlg.childForceExpandWidth = false; fHlg.childForceExpandHeight = false;

            var homeBg = UI.Img("home", footRow, "ui-btn-sq-navy");
            homeBg.rectTransform.sizeDelta = new Vector2(64, 64);
            var homeBtn = homeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            homeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            homeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); UnityEngine.Object.Destroy(r.gameObject); onHome?.Invoke(); });
            var homeIc = UI.Img("ic", homeBg.transform, "ui-ic-white-home");
            homeIc.type = UnityEngine.UI.Image.Type.Simple; homeIc.preserveAspect = true; homeIc.raycastTarget = false;
            UI.Stretch(homeIc.rectTransform, 14f, 14f, 14f, 14f);

            var nextBtn = UI.Btn("next", footRow, "ui-btn-green-rect", null, 0, () => { UnityEngine.Object.Destroy(r.gameObject); onNext?.Invoke(); });
            ((RectTransform)nextBtn.transform).sizeDelta = new Vector2(240, 64);
            var nh = UI.Node("h", nextBtn.transform); UI.Stretch(nh, 12f, 10f, 12f, 4f);
            var nl = nh.gameObject.AddComponent<HorizontalLayoutGroup>();
            nl.spacing = 8f; nl.childAlignment = TextAnchor.MiddleCenter;
            nl.childControlWidth = true; nl.childControlHeight = false; nl.childForceExpandWidth = false; nl.childForceExpandHeight = false;
            var nt = UI.Txt("t", nh, "NEXT LEVEL", 24, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#114D16"), 3.0f); nt.font = UI.bodyBold;
            nt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; nt.rectTransform.sizeDelta = new Vector2(140, 40);
            var nCh = UI.Img("ch", nh, "ui-ic-white-chevron"); nCh.type = UnityEngine.UI.Image.Type.Simple; nCh.preserveAspect = true; nCh.raycastTarget = false;
            var nChLe = nCh.gameObject.AddComponent<LayoutElement>(); nChLe.preferredWidth = 22f; nChLe.preferredHeight = 24f;

            Hud.I.Confetti(56, Confetti); Hud.I.Fireworks();
            AudioMan.I.Sfx("star"); Services.Haptics.Play("win");
            UI.Run(UI.Tween(0.32f, x => { if (card == null || medal == null) return; card.transform.localScale = Vector3.one * UI.PopIn(x); medal.transform.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.1f) / 0.9f)); }));
            UI.Run(UI.Tween(0.75f, x => { if (cn == null) return; cn.text = "+" + Mathf.RoundToInt(totalCoins * UI.OutCubic(x)); }));
            return r;
        }

        // Compatibility stub if Stamp is ever referenced directly
        public static IEnumerator Stamp(int levelN, float pct, int coins)
        {
            bool done = false;
            Cleared(levelN, pct, coins, Mathf.Max(1, levelN % 5), () => done = true, () => done = true);
            while (!done) yield return null;
        }

        // ---------------------------------------------------------------- Unified v4 Lose Modal (100% Theme-Consistent!)
        public class LoseCard { public RectTransform r; public UnityEngine.UI.Button rescue; }

        public static LoseCard Lose(int levelN, float pct, string reason, string ftip, bool canRescue, bool replayBeaten, Action onRescue, Action onRetry, Action onSkip, Action onHome)
        {
            var lc = new LoseCard();
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("lose", UI.root); r.SetAsLastSibling(); lc.r = r;
            var dim = UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.52f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // Symmetric Top Bar: Home at TOP-LEFT (matching Pause/Back IA!) + Coin Pill at TOP-RIGHT!
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26); top.sizeDelta = new Vector2(0, 56);

            var homeBg = UI.Img("home", top, "ui-btn-sq-navy");
            UI.Place(homeBg.rectTransform, new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(46, 46), new Vector2(0, 0.5f));
            var homeBtn = homeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            homeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            homeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onHome?.Invoke(); });
            var homeIc = UI.Img("ic", homeBg.transform, "ui-ic-white-home");
            homeIc.type = UnityEngine.UI.Image.Type.Simple; homeIc.preserveAspect = true; homeIc.raycastTarget = false;
            UI.Stretch(homeIc.rectTransform, 10f, 10f, 10f, 10f);

            Screens.BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-16, 0), out _, showPlus: false, onPlus: null);

            // Unified cream card + chunky dark-navy 3D border (matches Cleared & Settings 100%!)
            var card = UI.Img("card", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(332, 390));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 58, 26);
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Arched Crimson-Red top header ribbon matching LEVEL CLEARED! geometry!
            bool close = Config.PASS - pct <= 0.10f;
            string title = !string.IsNullOrEmpty(reason) ? reason.ToUpperInvariant() : close ? "SO CLOSE!" : "OUT OF TNT!";
            var rib = UI.Img("ribbon", card.transform, "ui-ribbon-red");
            rib.type = UnityEngine.UI.Image.Type.Simple; rib.preserveAspect = false;
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.rectTransform.anchorMin = rib.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            rib.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rib.rectTransform.anchoredPosition = new Vector2(0, 6f);
            rib.rectTransform.sizeDelta = new Vector2(316f, 88f);
            var ribTxt = UI.Txt("t", rib.transform, title, 28, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#590808"), 3.4f);
            ribTxt.font = UI.bodyBold;
            UI.Stretch(ribTxt.rectTransform, 42f, 20f, 42f, 14f);

            var lv = UI.Txt("lv", card.transform, "LEVEL " + levelN, 15, C.Hex("#526485"), true, TextAnchor.MiddleCenter);
            lv.font = UI.bodyBold;
            lv.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            // Exact Gameplay Progress Bar Chrome: crisp single "78%" inside + rounded green capsule & clean 85% pill tag (ZERO duplicate 85%!)
            var meterWrap = UI.Node("meterWrap", card.transform);
            meterWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var track = UI.Img("track", meterWrap, "ui-bar-track-dark");
            UI.Place(track.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(268, 28), new Vector2(0.5f, 1f));
            var fill = UI.Img("fill", track.transform, "ui-bar-fill-white", C.Hex("#FF6324"));
            var fr = fill.rectTransform;
            fr.anchorMin = new Vector2(0, 0);
            fr.anchorMax = new Vector2(Mathf.Clamp01(pct), 1);
            fr.offsetMin = new Vector2(4, 4);
            fr.offsetMax = new Vector2(-3, -4);
            var notch = UI.Img("notch", track.transform, "ui-notch-green");
            notch.type = UnityEngine.UI.Image.Type.Simple;
            notch.rectTransform.anchorMin = notch.rectTransform.anchorMax = new Vector2(Config.PASS, 0.5f);
            notch.rectTransform.sizeDelta = new Vector2(9, 34);
            var passTag = UI.Img("passTag", notch.transform, "ui-pill-dark-trans");
            passTag.raycastTarget = false;
            UI.Place(passTag.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -4), new Vector2(40, 18), new Vector2(0.5f, 1));
            var passLbl = UI.Txt("passLbl", passTag.transform, Mathf.RoundToInt(Config.PASS * 100) + "%", 11, C.Hex("#5BFF7A"), true, TextAnchor.MiddleCenter);
            passLbl.font = UI.bodyBold;
            UI.Stretch(passLbl.rectTransform, 2f, 1f, 2f, 1f);
            var pctInBar = UI.Txt("pctIn", track.transform, Mathf.FloorToInt(pct * 100) + "%", 16, Color.white, true, TextAnchor.MiddleCenter);
            pctInBar.font = UI.bodyBold;
            var pibSh = pctInBar.gameObject.AddComponent<Shadow>(); pibSh.effectColor = new Color(0.04f, 0.08f, 0.22f, 0.85f); pibSh.effectDistance = new Vector2(0, -1.5f);
            UI.Stretch(pctInBar.rectTransform);

            // Warm coaching tip callout with lightbulb icon — multi-line wrap with dynamic height (U-77a)
            if (!string.IsNullOrEmpty(ftip))
            {
                var tipBox = UI.Img("tipBox", card.transform, "ui-tip-warm");
                var tipBoxLe = tipBox.gameObject.AddComponent<LayoutElement>();
                tipBoxLe.minHeight = 40f;
                var thl = tipBox.gameObject.AddComponent<HorizontalLayoutGroup>();
                thl.padding = new RectOffset(12, 12, 8, 8);
                thl.spacing = 8f;
                thl.childAlignment = TextAnchor.MiddleLeft;
                thl.childControlWidth = true;
                thl.childControlHeight = true;
                thl.childForceExpandWidth = false;
                thl.childForceExpandHeight = false;
                var bulb = UI.Img("bulb", tipBox.transform, "ui-ic-white-bulb", C.Hex("#D97A06"));
                bulb.type = UnityEngine.UI.Image.Type.Simple; bulb.preserveAspect = true; bulb.raycastTarget = false;
                var bulbLe = bulb.gameObject.AddComponent<LayoutElement>();
                bulbLe.minWidth = 18f; bulbLe.preferredWidth = 18f; bulbLe.minHeight = 18f; bulbLe.preferredHeight = 18f; bulbLe.flexibleWidth = 0f;
                var tip = UI.Txt("tip", tipBox.transform, ftip, 13, C.Hex("#5E3808"), true, TextAnchor.MiddleLeft);
                tip.font = UI.bodyBold;
                tip.horizontalOverflow = HorizontalWrapMode.Wrap;
                tip.verticalOverflow = VerticalWrapMode.Overflow;
                tip.lineSpacing = 1.08f;
                var tipTxtLe = tip.gameObject.AddComponent<LayoutElement>();
                tipTxtLe.flexibleWidth = 1f;
            }

            // Split Action / Price CTA: [TNT +1 TNT] left + Recessed warm-amber price pill [coin 150] right!
            if (canRescue)
            {
                bool afford = Save.D.coins >= Economy.RescueCost;
                var rbWrap = UI.Node("rescueWrap", card.transform);
                rbWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 58f;
                var rb = UI.Btn("rescue", rbWrap, afford ? "ui-btn-gold-rect" : "ui-btn-red-dim", null, 0, onRescue);
                UI.Place((RectTransform)rb.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(264, 54));

                if (afford)
                {
                    var leftG = UI.Node("left", rb.transform);
                    UI.Place(leftG, new Vector2(0, 0.5f), new Vector2(16, 2), new Vector2(130, 36), new Vector2(0, 0.5f));
                    var lhl = leftG.gameObject.AddComponent<HorizontalLayoutGroup>();
                    lhl.spacing = 6f; lhl.childAlignment = TextAnchor.MiddleLeft;
                    lhl.childControlWidth = true; lhl.childControlHeight = false; lhl.childForceExpandWidth = false; lhl.childForceExpandHeight = false;
                    var ti = UI.Img("ti", leftG, "ic-boosts"); ti.type = UnityEngine.UI.Image.Type.Simple; ti.preserveAspect = true; ti.raycastTarget = false;
                    var tiLe = ti.gameObject.AddComponent<LayoutElement>(); tiLe.preferredWidth = 28f; tiLe.preferredHeight = 28f;
                    var t1 = UI.Txt("t1", leftG, "+" + Economy.RescueTnt(levelN) + " TNT", 20, Color.white, true, TextAnchor.MiddleLeft, C.Hex("#7D3902"), 2.6f); t1.font = UI.bodyBold;
                    t1.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; t1.rectTransform.sizeDelta = new Vector2(72, 34);

                    var pricePill = UI.Img("price", rb.transform, "ui-pill-price-amber");
                    pricePill.raycastTarget = false;
                    UI.Place(pricePill.rectTransform, new Vector2(1, 0.5f), new Vector2(-12, 2), new Vector2(88, 34), new Vector2(1, 0.5f));
                    var ph2 = UI.Node("ph", pricePill.transform); UI.Stretch(ph2, 6f, 2f, 6f, 2f);
                    var phl = ph2.gameObject.AddComponent<HorizontalLayoutGroup>();
                    phl.spacing = 5f; phl.childAlignment = TextAnchor.MiddleCenter;
                    phl.childControlWidth = true; phl.childControlHeight = false; phl.childForceExpandWidth = false; phl.childForceExpandHeight = false;
                    var ci = UI.Img("c", ph2, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                    var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 22f; ciLe.preferredHeight = 22f;
                    var t2 = UI.Txt("t2", ph2, Economy.RescueCost.ToString(), 18, Color.white, true, TextAnchor.MiddleCenter); t2.font = UI.bodyBold;
                    t2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; t2.rectTransform.sizeDelta = new Vector2(40, 28);
                }
                else
                {
                    var t1 = UI.Txt("t1", rb.transform, "+" + Economy.RescueTnt(levelN) + " TNT (" + Economy.RescueCost + " coins)", 16, Color.white, true, TextAnchor.MiddleCenter); t1.font = UI.bodyBold;
                    UI.Stretch(t1.rectTransform, 10f, 8f, 10f, 4f);
                }
                rb.interactable = afford;
                lc.rescue = rb;
            }

            var retryWrap = UI.Node("retryWrap", card.transform);
            retryWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 66f;
            var retry = UI.Btn("retry", retryWrap, "ui-btn-green-rect", "TRY AGAIN", 25, onRetry, Color.white, C.Hex("#135E24"));
            var retryT = retry.GetComponentInChildren<UnityEngine.UI.Text>();
            if (retryT != null) { retryT.font = UI.bodyBold; UI.Stretch(retryT.rectTransform, 10f, 10f, 10f, 4f); }
            UI.Place((RectTransform)retry.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(264, 62));

            if (replayBeaten)
            {
                var sk = UI.Btn("skip", card.transform, null, null, 0, onSkip);
                ((UnityEngine.UI.Image)sk.targetGraphic).color = new Color(0, 0, 0, 0);
                sk.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
                var st = UI.Txt("t", sk.transform, "Skip for Now", 15, C.Body, true); st.font = UI.bodyBold;
                UI.Stretch(st.rectTransform);
            }

            // Sleek translucent dark-navy "HOLD TO SEE" pill optically centered via ContentSizeFitter!
            var hold = UI.Img("hold", col, "ui-pill-dark-trans");
            UI.Place(hold.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 42), new Vector2(196, 44), new Vector2(0.5f, 0));
            var hh = UI.Node("h", hold.transform); UI.Stretch(hh, 14f, 2f, 14f, 2f);
            var hhl = hh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hhl.spacing = 8f; hhl.childAlignment = TextAnchor.MiddleCenter;
            hhl.childControlWidth = true; hhl.childControlHeight = false; hhl.childForceExpandWidth = false; hhl.childForceExpandHeight = false;
            var eyeIc = UI.Img("eye", hh, "ui-ic-white-eye"); eyeIc.type = UnityEngine.UI.Image.Type.Simple; eyeIc.preserveAspect = true; eyeIc.raycastTarget = false;
            var eyeLe = eyeIc.gameObject.AddComponent<LayoutElement>(); eyeLe.preferredWidth = 22f; eyeLe.preferredHeight = 22f;
            var ht = UI.Txt("t", hh, "HOLD TO SEE", 15, Color.white, true, TextAnchor.MiddleCenter); ht.font = UI.bodyBold;
            ht.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; ht.rectTransform.sizeDelta = new Vector2(110, 28);
            var hs = hold.gameObject.AddComponent<HoldToSee>();
            hs.card = card.gameObject;
            hs.dim = dim;
            hs.label = ht;
            hs.held = Mathf.FloorToInt(pct * 100) + "% · need " + Mathf.RoundToInt(Config.PASS * 100) + "%";

            UI.Run(UI.Tween(0.3f, x => { if (card == null) return; card.transform.localScale = Vector3.one * UI.PopIn(x); }));
            AudioMan.I.Sting("lose"); Services.Haptics.Play("lose");
            return lc;
        }

        // ---------------------------------------------------------------- Pause (unified v4 modal matching Settings!)
        public static RectTransform Pause(Action onResume, Action onRestart, Action onHome)
        {
            var r = UI.Full("pause", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.08f, 0.18f, 0.68f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var p = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(336, 390));

            var vlg = p.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 24);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = p.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(p.transform, "PAUSED", Vector2.zero, 222f, 66f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 4f);

            var closeBg = UI.Img("closeX", p.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(42, 42), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onResume?.Invoke(); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            Screens.ToggleRowLayout(p.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v, "ui-ic-white-sound");
            Screens.ToggleRowLayout(p.transform, "Music", () => Save.D.music, v => Save.D.music = v, "ui-ic-white-music");
            if (Application.isMobilePlatform)
                Screens.ToggleRowLayout(p.transform, "Vibration", () => Save.D.vib, v => Save.D.vib = v, "ui-ic-white-motion");
            Screens.ToggleRowLayout(p.transform, "Reduce motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, "ui-ic-white-motion");

            var sp = UI.Node("spacer", p.transform);
            sp.gameObject.AddComponent<LayoutElement>().preferredHeight = 6f;

            var pair = UI.Node("pair", p.transform);
            pair.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var ph = pair.gameObject.AddComponent<HorizontalLayoutGroup>();
            ph.spacing = 12f; ph.childControlWidth = true; ph.childControlHeight = true; ph.childForceExpandWidth = true; ph.childForceExpandHeight = true;
            var rBtn = UI.Btn("restart", pair, "ui-pill-ice", "RESTART", 18, onRestart, C.Ink, Color.clear);
            if (rBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text rt2) rt2.font = UI.bodyBold;
            var hBtn = UI.Btn("home", pair, "ui-pill-ice", "HOME", 18, onHome, C.Ink, Color.clear);
            if (hBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ht2) ht2.font = UI.bodyBold;

            var rsmWrap = UI.Node("resumeWrap", p.transform);
            rsmWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 66f;
            var rsm = UI.Btn("resume", rsmWrap, "ui-btn-green-rect", "RESUME", 26, onResume, Color.white, C.Hex("#135E24"));
            if (rsm.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text rsmT) rsmT.font = UI.bodyBold;
            UI.Place((RectTransform)rsm.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(246, 62));

            return r;
        }

        // ---------------------------------------------------------------- intro cards (v4 1-second readable spotlight, U-73)
        static string NewCardArt(string name)
        {
            string k = (name ?? "").ToLowerInvariant();
            if (k.Contains("brick")) return "card-brick";
            if (k.Contains("concrete")) return "card-concrete";
            if (k.Contains("blue") || k.Contains("keep")) return "card-keep";
            if (k.Contains("steel")) return "card-steel";
            if (k.Contains("barrel")) return "card-barrels";
            return "ic-boosts";
        }

        static string NewCardFallbackLine(string name)
        {
            string k = (name ?? "").ToLowerInvariant();
            if (k.Contains("brick")) return null;   // U-77a (Khai 18/12): no gameplay hint on NEW: BRICK card
            if (k.Contains("blue") || k.Contains("keep")) return "Protect it — keep it standing!";
            if (k.Contains("concrete")) return null;   // U-77c: drop outdated "target the supports!" hint (on-ground buildings U-76)
            if (k.Contains("barrel")) return "Blast one to trigger a chain boom!";
            if (k.Contains("steel")) return "Super strong — break the joints!";
            return "Tap to place, then BLAST!";
        }

        public static IEnumerator NewCard(string name, string line)
        {
            bool done = false;
            var r = UI.Full("newcard", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.56f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var card = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(332, 340));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 24);
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(card.transform, "NEW: " + (name ?? "").ToUpperInvariant(), Vector2.zero, 316f, 82f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            string caption = !string.IsNullOrEmpty(line) ? line : NewCardFallbackLine(name);
            bool hasCaption = !string.IsNullOrEmpty(caption);

            // Centered 1-second visual emblem with warm rotating sunburst rays behind it
            var artWrap = UI.Node("artWrap", card.transform);
            artWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = hasCaption ? 136f : 152f;
            var rays = UI.Img("rays", artWrap, "fx-sunburst-rays", new Color(1f, 0.90f, 0.48f, 0.92f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(210, 210));
            rays.gameObject.AddComponent<SlowSpin>();

            var art = UI.Img("art", artWrap, NewCardArt(name));
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, hasCaption ? new Vector2(124, 124) : new Vector2(132, 132));

            // Single concise 1-line utility callout (omitted when card has no hint, e.g. NEW: BRICK — U-77a)
            if (hasCaption)
            {
                var tipPill = UI.Img("captionBox", card.transform, "ui-pill-ice");
                tipPill.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
                var t = UI.Txt("line", tipPill.transform, caption, 14, C.Ink, true, TextAnchor.MiddleCenter);
                t.font = UI.bodyBold;
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 11; t.resizeTextMaxSize = 14;
                // Keep 1-line captions from dropping an orphan last word (e.g. "all." on NEW: BLAST)
                UI.Stretch(t.rectTransform, 8f, 8f, 8f, 8f);
            }

            var okWrap = UI.Node("okWrap", card.transform);
            okWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
            var ok = UI.Btn("ok", okWrap, "ui-btn-green-rect", "GOT IT", 24, () => done = true, Color.white, C.Hex("#114D16"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT) { okT.font = UI.bodyBold; UI.Stretch(okT.rectTransform, 10f, 9f, 10f, 4f); }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(230, 58));

            AudioMan.I.Sting("new");
            yield return UI.Tween(0.3f, x => { if (card != null) card.transform.localScale = Vector3.one * UI.PopIn(x); });
            while (!done) yield return null;
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        public static IEnumerator UnlockCard(BoosterDef b)
        {
            bool done = false;
            var r = UI.Full("unlock", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.56f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var card = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(332, 410));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 24);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(card.transform, b.name.ToUpperInvariant(), Vector2.zero, 316f, 82f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var artWrap = UI.Node("artWrap", card.transform);
            artWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 148f;
            var rays = UI.Img("rays", artWrap, "fx-sunburst-rays", new Color(1f, 0.90f, 0.48f, 0.95f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(224, 224));
            rays.gameObject.AddComponent<SlowSpin>();

            var art = UI.Img("art", artWrap, "Cards/" + b.art);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(138, 138));

            var un = UI.Txt("u", card.transform, "UNLOCKED!", 30, C.Hex("#FFD12E"), true, TextAnchor.MiddleCenter, C.Hex("#6E3A00"), 3.4f);
            un.font = UI.bodyBold;
            un.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            var linePill = UI.Img("lineBox", card.transform, "ui-pill-ice");
            linePill.gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;
            var line = UI.Txt("l", linePill.transform, b.line, 15, C.Ink, true, TextAnchor.MiddleCenter);
            line.font = UI.bodyBold;
            UI.Stretch(line.rectTransform, 12f, 4f, 12f, 4f);

            var okWrap = UI.Node("okWrap", card.transform);
            okWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
            var ok = UI.Btn("claim", okWrap, "ui-btn-green-rect", "CLAIM ×" + Boosters.INTRO_FREE, 24, () => done = true, Color.white, C.Hex("#114D16"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT) { okT.font = UI.bodyBold; UI.Stretch(okT.rectTransform, 10f, 9f, 10f, 4f); }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 58));

            AudioMan.I.Sting("unlock"); Services.Haptics.Play("unlock_card");
            yield return UI.Tween(0.3f, x => { if (card != null) card.transform.localScale = Vector3.one * UI.PopIn(x); });
            while (!done) yield return null;
            Boosters.Add(b.key, Boosters.INTRO_FREE); SaveData.Set(Save.D.bseen, b.key, 1); Save.D.Intro(b.key).c = 1; Save.Write();
            yield return UI.Tween(0.3f, x => { if (card != null) card.transform.localScale = Vector3.one * (1 - x); });
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        // ---------------------------------------------------------------- booster "Get more" (v4 unified modal, U-73)
        public static void GetMore(BoosterDef b, Action bought)
        {
            var r = UI.Full("getmore", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.56f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var card = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(322, 340));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 20);
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(card.transform, b.name.ToUpperInvariant(), Vector2.zero, 286f, 76f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var closeBg = UI.Img("closeX", card.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(40, 40), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); UnityEngine.Object.Destroy(r.gameObject); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            var artWrap = UI.Node("artWrap", card.transform);
            artWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 120f;
            var rays = UI.Img("rays", artWrap, "fx-sunburst-rays", new Color(1f, 0.90f, 0.48f, 0.85f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-22, 0), new Vector2(180, 180));
            rays.gameObject.AddComponent<SlowSpin>();

            var art = UI.Img("art", artWrap, b.icon);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-24, 0), new Vector2(96, 96));

            var x3 = UI.Txt("n", artWrap, "×" + b.packN, 40, C.Hex("#FFD12E"), true, TextAnchor.MiddleLeft, C.Hex("#6E3A00"), 3.6f);
            x3.font = UI.bodyBold;
            UI.Place(x3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(56, 0), new Vector2(80, 50));

            bool afford = Save.D.coins >= b.packCost;
            var buyWrap = UI.Node("buyWrap", card.transform);
            buyWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 62f;
            var buy = UI.Btn("buy", buyWrap, afford ? "ui-btn-green-rect" : "ui-btn-red-dim", null, 0, () =>
            {
                if (Save.D.coins < b.packCost) return;
                Save.D.coins -= b.packCost; Boosters.Add(b.key, b.packN); Save.Write();
                UI.Toast("+" + b.packN + " " + b.name); UnityEngine.Object.Destroy(r.gameObject); bought?.Invoke();
            });
            UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(226, 58));

            var bh = UI.Node("content", buy.transform);
            UI.Stretch(bh, 12f, 8f, 12f, 4f);
            var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f; hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
            var ci = UI.Img("c", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 28f; ciLe.preferredHeight = 28f;
            var ct = UI.Txt("cost", bh, b.packCost.ToString(), 24, Color.white, true, TextAnchor.MiddleCenter, afford ? C.Hex("#114D16") : C.Body, 2.8f);
            ct.font = UI.bodyBold;
            ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; ct.rectTransform.sizeDelta = new Vector2(72, 34);
            buy.interactable = afford;

            var close = UI.Btn("close", card.transform, null, null, 0, () => UnityEngine.Object.Destroy(r.gameObject));
            ((UnityEngine.UI.Image)close.targetGraphic).color = new Color(0, 0, 0, 0);
            close.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            var ct2 = UI.Txt("t", close.transform, "Not now", 15, C.Hex("#526485"), true); ct2.font = UI.bodyBold; UI.Stretch(ct2.rectTransform);
        }

        // ---------------------------------------------------------------- pre-level booster pick (U-23a, web main/prelevel.js)
        // Before a Hard / Boss level: "Hard Level N" / "Boss Level N", "Pick Your Boosters", the 3 tray boosters as round tiles
        // (owned count, "+" when 0 = Get more, locked = lock + "Lv.N", picked = gold tile + check), one PLAY, ✕ (nothing spent).
        // Teach: the first unlocked + owned booster not yet taught gets the hand on its tile (0 words), once per booster.
        // onPlay gets the picked keys (spent by Game.PrePaid at the level start); ✕ calls onClose. Layout = logic skeleton:
        // the look (U-23 visual) is Gemini's.
        public static IEnumerator PreLevel(int levelN, bool boss, Action<List<string>> onPlay, Action onClose)
        {
            bool done = false, closed = false;
            var picks = new List<string>();
            string teach = null;
            foreach (var b in Boosters.All)
                if (Boosters.Unlocked(b.key) && Boosters.Stock(b.key) > 0 && Save.D.Intro("pre_" + b.key).f == 0) { teach = b.key; break; }
            Action teachOff = () => { if (teach != null) { Save.D.Intro("pre_" + teach).f = 1; Save.Write(); teach = null; } };

            var r = UI.Full("prelevel", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.66f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            var card = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(332, 308));

            var rib = Screens.Ribbon(card.transform, (boss ? "BOSS LEVEL " : "HARD LEVEL ") + levelN, Vector2.zero, 314f, 78f, !boss);
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);
            if (!boss)
            {
                var ribOl = rib.GetComponentInChildren<CartoonOutline>();
                if (ribOl != null) ribOl.outlineColor = C.Hex("#3D1268");
            }

            var closeBg = UI.Img("closeX", card.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(10, 10), new Vector2(40, 40), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); teachOff(); closed = true; done = true; });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            var sub = UI.Txt("sub", card.transform, "Pick Your Boosters", 18, C.Hex("#2C3B5C"), true, TextAnchor.MiddleCenter);
            sub.font = UI.bodyBold;
            UI.Place(sub.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -48f), new Vector2(290, 26), new Vector2(0.5f, 1f));

            var tray = UI.Img("tray", card.transform, "ui-pill-ice");
            tray.raycastTarget = false;
            UI.Place(tray.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -82f), new Vector2(302, 120), new Vector2(0.5f, 1f));

            // Create PLAY before tiles row so the tutorial hand renders cleanly above PLAY
            var playWrap = UI.Node("playWrap", card.transform);
            UI.Place(playWrap, new Vector2(0.5f, 0f), new Vector2(0, 22f), new Vector2(238, 64), new Vector2(0.5f, 0f));
            var play = UI.Btn("play", playWrap, boss ? "btn-boss" : "btn-hard", "PLAY", 28, () => { teachOff(); done = true; },
                Color.white, boss ? C.BossOl : C.HardOl);
            if (play.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text playT)
            {
                playT.font = UI.bodyBold;
                UI.Stretch(playT.rectTransform, 10f, 8f, 10f, 4f);
            }
            UI.Stretch((RectTransform)play.transform);

            var row = UI.Node("tiles", card.transform);
            UI.Place(row, new Vector2(0.5f, 1f), new Vector2(0, -82f), new Vector2(302, 120), new Vector2(0.5f, 1f));

            Action render = null;
            render = () =>
            {
                if (row == null) return;
                for (int i = row.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(row.GetChild(i).gameObject);
                var all = Boosters.All;
                bool anyLocked = false;
                for (int i = 0; i < all.Length; i++) if (!Boosters.Unlocked(all[i].key)) { anyLocked = true; break; }
                float tileY = anyLocked ? -50f : -60f;
                for (int i = 0; i < all.Length; i++)
                {
                    var b = all[i]; string k = b.key;
                    bool lck = !Boosters.Unlocked(k); int n = Boosters.Stock(k);
                    if (lck || n <= 0) picks.Remove(k);
                    bool sel = picks.Contains(k);
                    string bgSp = lck ? "ui-node-lock" : "btn-round";
                    var tile = UI.RoundBtn("t-" + k, row, lck ? "ic-lock" : b.icon, lck ? 22f : 12f, 80f, () =>
                    {
                        teachOff();
                        if (Boosters.Unlocked(k) == false) { UI.Toast("Unlocks at Level " + b.unlockAt); render(); return; }
                        if (Boosters.Stock(k) <= 0) { GetMore(b, render); render(); return; }
                        if (picks.Contains(k)) picks.Remove(k); else picks.Add(k);
                        render();
                    }, bgSp);
                    UI.Place((RectTransform)tile.transform, new Vector2(0.5f, 1f), new Vector2((i - 1) * 96f, tileY), new Vector2(80, 80), new Vector2(0.5f, 0.5f));
                    var bg = tile.targetGraphic as UnityEngine.UI.Image;
                    if (lck)
                    {
                        if (bg != null) bg.color = new Color(0.92f, 0.94f, 0.98f, 0.95f);
                        var ic = tile.transform.Find("ic")?.GetComponent<UnityEngine.UI.Image>();
                        if (ic != null) ic.color = new Color(0.95f, 0.96f, 0.99f, 0.92f);
                        var lvPill = UI.Img("lvPill", tile.transform, "ui-pill-node-label");
                        lvPill.raycastTarget = false;
                        UI.Place(lvPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, -4f), new Vector2(66, 22), new Vector2(0.5f, 1f));
                        UI.FitSlice(lvPill);
                        var lv = UI.Txt("lv", lvPill.transform, "Lv." + b.unlockAt, 13, C.Hex("#3A4A68"), true, TextAnchor.MiddleCenter);
                        lv.font = UI.bodyBold;
                        UI.Stretch(lv.rectTransform, 4f, 1f, 4f, 1f);
                        continue;
                    }
                    if (sel)
                    {
                        if (bg != null) bg.color = new Color(1f, 1f, 1f, 0f);
                        var selBg = UI.Img("selBg", tile.transform, "ui-node-boss-cur");
                        selBg.type = UnityEngine.UI.Image.Type.Simple; selBg.preserveAspect = true; selBg.raycastTarget = false;
                        selBg.transform.SetAsFirstSibling();
                        UI.Place(selBg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(98, 98));
                    }
                    else if (bg != null) bg.color = Color.white;

                    var badge = UI.Img("n", tile.transform, n > 0 ? "ui-badge-stock-navy" : "ui-badge-stock-green");
                    badge.type = UnityEngine.UI.Image.Type.Simple; badge.preserveAspect = true; badge.raycastTarget = false;
                    UI.Place(badge.rectTransform, new Vector2(1, 1), new Vector2(5, 5), new Vector2(30, 30), new Vector2(1, 1));
                    var nt = UI.Txt("t", badge.transform, n > 0 ? n.ToString() : "+", 16, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2f);
                    nt.font = UI.bodyBold;
                    UI.Stretch(nt.rectTransform, 1f, 1f, 1f, 1f);
                    if (sel)
                    {
                        var ok = UI.Img("ok", tile.transform, "ic-check-clean");
                        ok.type = UnityEngine.UI.Image.Type.Simple; ok.preserveAspect = true; ok.raycastTarget = false;
                        UI.Place(ok.rectTransform, new Vector2(0, 0), new Vector2(-4, -4), new Vector2(28, 28), new Vector2(0, 0));
                    }
                    if (k == teach)
                    {
                        var hand = UI.Img("hand", tile.transform, "ic-hand");
                        hand.type = UnityEngine.UI.Image.Type.Simple; hand.preserveAspect = true; hand.raycastTarget = false;
                        UI.Place(hand.rectTransform, new Vector2(0.5f, 0f), new Vector2(12f, -6f), new Vector2(56, 56), new Vector2(0.22f, 0.88f));
                        if (!Save.D.rm) hand.gameObject.AddComponent<PreHandBob>();
                    }
                }
            };
            render();

            yield return UI.Tween(0.3f, x => { if (card != null) card.transform.localScale = Vector3.one * UI.PopIn(x); });
            while (!done && r != null) yield return null;
            if (r != null) UnityEngine.Object.Destroy(r.gameObject);
            row = null;
            if (closed || r == null) { if (onClose != null) onClose(); }
            else if (onPlay != null) onPlay(picks);
        }
    }

    // U-23a: the pre-level teach hand taps up and down on its tile (unscaled time; off with Reduce Motion)
    public class PreHandBob : MonoBehaviour
    {
        Vector2 p0; bool init;
        void Update()
        {
            var rt = (RectTransform)transform;
            if (!init) { p0 = rt.anchoredPosition; init = true; }
            float k = Mathf.Repeat(Time.unscaledTime, 1.2f) / 1.2f;
            float y = k < 0.5f ? Mathf.Sin(k * 2f * Mathf.PI) * 10f : 0f;
            rt.anchoredPosition = p0 + new Vector2(0, y);
        }
    }

    public class SlowSpin : MonoBehaviour
    {
        void Update() { if (!Save.D.rm) transform.Rotate(0f, 0f, -18f * Time.unscaledDeltaTime); }
    }

    public class HoldToSee : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public GameObject card; public UnityEngine.UI.Image dim; public UnityEngine.UI.Text label; public string held; string idle = "HOLD TO SEE";
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(false); dim.color = new Color(0, 0, 0, 0); label.text = held; }
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(true); dim.color = new Color(0.05f, 0.09f, 0.19f, 0.52f); label.text = idle; }
    }

    // tutorial layer: soft circular spotlight dim, gold ring, hand, label. Follows a screen point cleanly at any resolution.
    public class Tutor : MonoBehaviour
    {
        RectTransform ring, hand; UnityEngine.UI.Text label;
        UnityEngine.UI.Image dimImg; Material dimMat;
        static readonly int PropHole = Shader.PropertyToID("_Hole");
        static readonly int PropRectSize = Shader.PropertyToID("_RectSize");
        public Func<Vector2?> target;
        public bool dim = true; public float radius = 40f;

        public static Tutor Make(string text, bool dim)
        {
            var r = UI.Full("tutor", UI.root); r.SetAsLastSibling();
            var t = r.gameObject.AddComponent<Tutor>(); t.dim = dim;

            t.dimImg = UI.Rect("dim", r, dim ? C.Dim : new Color(0, 0, 0, 0));
            UI.Stretch(t.dimImg.rectTransform);
            t.dimImg.raycastTarget = false;
            var sh = Shader.Find("CityBlast/TutorSpotlight") ?? Resources.Load<Shader>("Shaders/TutorSpotlight");
            if (sh != null)
            {
                t.dimMat = new Material(sh);
                t.dimImg.material = t.dimMat;
            }

            var ringI = UI.Img("ring", r, null, C.Ring);
            ringI.sprite = Sprite.Create(RingTex(), new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            ringI.raycastTarget = false; t.ring = ringI.rectTransform;
            var handI = UI.Img("hand", r, "ic-hand");
            handI.type = UnityEngine.UI.Image.Type.Simple; handI.preserveAspect = true; handI.raycastTarget = false;
            t.hand = handI.rectTransform; t.hand.sizeDelta = new Vector2(68, 68); t.hand.pivot = new Vector2(0.2f, 0.85f);
            t.label = UI.Txt("label", r, text, 28, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4.5f);
            t.label.rectTransform.sizeDelta = new Vector2(300, 42);
            return t;
        }

        void OnDestroy()
        {
            if (dimMat != null) { Destroy(dimMat); dimMat = null; }
        }

        static Texture2D RingTex()
        {
            var t = new Texture2D(128, 128); var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float d = new Vector2(x - 63.5f, y - 63.5f).magnitude / 64f;
                    px[y * 128 + x] = new Color(1, 1, 1, Mathf.Clamp01(1f - Mathf.Abs(d - 0.86f) / 0.08f));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        public void SetText(string s) { label.text = s; }

        void Update()
        {
            var sp = target != null ? target() : null;
            bool on = sp.HasValue;
            ring.gameObject.SetActive(on); hand.gameObject.SetActive(on); label.gameObject.SetActive(on);
            if (dimImg != null) dimImg.gameObject.SetActive(on && dim);
            if (!on) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, sp.Value, null, out var p);
            var size = UI.Size;
            float R = radius * (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
            ring.anchoredPosition = p; ring.sizeDelta = Vector2.one * R * 2.2f;

            float press = Mathf.Repeat(Time.unscaledTime, 1.2f);
            float k = press < 0.15f || (press > 0.3f && press < 0.45f) ? 0.85f : 1f;

            // U-77a / U-77c: flip hand vertically near bottom edge (BLAST! button) & horizontally near right edge (booster rail) so wrist never clips
            bool nearBottom = (p.y - (-size.y * 0.5f)) < 96f;
            bool nearRight = (size.x * 0.5f - p.x) < 68f;
            float ox = nearRight ? 6f : (nearBottom ? 6f : -10f);
            float oy = nearBottom ? 14f : -14f;
            hand.anchoredPosition = p + new Vector2(ox, oy);
            hand.localScale = new Vector3(nearRight ? -k : k, nearBottom ? -k : k, 1f);

            // Clamp tutorial label inside horizontal bounds so it never clips at 393 px width
            float halfW = Mathf.Max(0f, size.x * 0.5f - 156f);
            float lx = Mathf.Clamp(p.x, -halfW, halfW);
            float ly = nearBottom ? p.y + R + 68f : p.y + R + 40f;
            label.rectTransform.anchoredPosition = new Vector2(lx, ly);

            if (dimMat != null)
            {
                Vector2 holeCenter = p + size * 0.5f;
                dimMat.SetVector(PropRectSize, new Vector4(size.x, size.y, 0f, 0f));
                dimMat.SetVector(PropHole, new Vector4(holeCenter.x, holeCenter.y, R * 0.94f, 24f));
            }
        }

        public bool Inside(Vector2 screen)
        {
            var sp = target != null ? target() : null; if (!sp.HasValue) return false;
            return Vector2.Distance(screen, sp.Value) <= (radius + 16f) * UI.Scale;
        }
    }
}
