// Responsive Unity-native flow overlays: CLEARED! stamp, Lose card, Pause, Intro cards, Booster GetMore, and Tutorial ring.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    public static class Overlays
    {
        static readonly Color[] Confetti = { C.Hex("#FFCB2E"), C.Hex("#FD702A"), C.Hex("#4DBA2F"), C.Hex("#2F7CF6"), Color.white, C.Hex("#E5352B") };

        // ---------------------------------------------------------------- Binary LEVEL CLEARED! Modal (Exact Match to Demo 04b — ZERO 3-Star Rating!)
        public static RectTransform Cleared(int levelN, float pct, int baseCoins, int tntBonus, int chestProg, Action onNext, Action onHome)
        {
            int totalCoins = baseCoins + tntBonus;
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("cleared", UI.root); r.SetAsLastSibling();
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

            // Multi-coin gold stack + chunky golden "+70" with warm dark-brown outline (#6E3A00)
            var coinRow = UI.Node("coinRow", card.transform);
            coinRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var ch = coinRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            ch.spacing = 8f; ch.childAlignment = TextAnchor.MiddleCenter;
            ch.childControlWidth = false; ch.childControlHeight = false;
            ch.childForceExpandWidth = false; ch.childForceExpandHeight = false;
            var ci = UI.Img("c", coinRow, "ic-coin-stack");
            ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            ci.rectTransform.sizeDelta = new Vector2(54, 48);
            var cn = UI.Txt("n", coinRow, "+0", 42, C.Hex("#FFD12E"), true, TextAnchor.MiddleLeft, C.Hex("#6E3A00"), 3.8f);
            cn.font = UI.bodyBold;
            cn.rectTransform.sizeDelta = new Vector2(102, 50);

            // Side-by-side recessed soft ice-blue rounded-rect breakdown cards (tightly centered content!)
            var pills = UI.Node("pills", card.transform);
            pills.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
            var ph = pills.gameObject.AddComponent<HorizontalLayoutGroup>();
            ph.spacing = 10f; ph.childControlWidth = true; ph.childControlHeight = true;
            ph.childForceExpandWidth = true; ph.childForceExpandHeight = true;

            var p1 = UI.Img("clearPill", pills, "ui-pill-ice");
            var p1Lbl = UI.Txt("l", p1.transform, "CLEAR", 13, C.Ink, true, TextAnchor.UpperCenter);
            p1Lbl.font = UI.bodyBold;
            UI.Place(p1Lbl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -10), new Vector2(120, 18), new Vector2(0.5f, 1f));
            var p1Val = UI.Txt("v", p1.transform, "+" + baseCoins, 22, C.Hex("#FFC824"), true, TextAnchor.LowerCenter, C.Hex("#6E3A00"), 2.6f);
            p1Val.font = UI.bodyBold;
            UI.Place(p1Val.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(120, 26), new Vector2(0.5f, 0f));

            var p2 = UI.Img("tntPill", pills, "ui-pill-ice");
            var p2Row = UI.Node("row", p2.transform); UI.Stretch(p2Row, 6f, 6f, 6f, 6f);
            var p2Hlg = p2Row.gameObject.AddComponent<HorizontalLayoutGroup>();
            p2Hlg.spacing = 4f; p2Hlg.childAlignment = TextAnchor.MiddleCenter;
            p2Hlg.childControlWidth = false; p2Hlg.childControlHeight = false; p2Hlg.childForceExpandWidth = false; p2Hlg.childForceExpandHeight = false;
            var p2ic = UI.Img("ic", p2Row, "ic-boosts");
            p2ic.type = UnityEngine.UI.Image.Type.Simple; p2ic.preserveAspect = true; p2ic.raycastTarget = false;
            p2ic.rectTransform.sizeDelta = new Vector2(30, 30);
            var p2Col = UI.Node("col", p2Row); p2Col.sizeDelta = new Vector2(78, 46);
            var p2Lbl = UI.Txt("l", p2Col, "TNT BONUS", 12, C.Hex("#B8251E"), true, TextAnchor.UpperCenter);
            p2Lbl.font = UI.bodyBold; UI.Place(p2Lbl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -2), new Vector2(78, 18), new Vector2(0.5f, 1f));
            var p2Val = UI.Txt("v", p2Col, "+" + tntBonus, 21, C.Hex("#FFC824"), true, TextAnchor.LowerCenter, C.Hex("#6E3A00"), 2.6f);
            p2Val.font = UI.bodyBold; UI.Place(p2Val.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 0), new Vector2(78, 24), new Vector2(0.5f, 0f));

            // Vibrant bright emerald-teal "NEXT CHEST 3/5" bar with chunky label & inset chest!
            var chestRow = UI.Node("chestRow", card.transform);
            chestRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var trk = UI.Img("track", chestRow, "ui-bar-track-dark");
            UI.Place(trk.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-18, 0), new Vector2(230, 32));
            var fl = UI.Img("fill", trk.transform, "ui-bar-fill-white", C.Hex("#26E09B"));
            var fr = fl.rectTransform;
            fr.anchorMin = new Vector2(0, 0);
            fr.anchorMax = new Vector2(Mathf.Clamp01(chestProg / 5f), 1);
            fr.offsetMin = new Vector2(4, 4);
            fr.offsetMax = new Vector2(-3, -4);
            var ct = UI.Txt("t", trk.transform, "NEXT CHEST  " + chestProg + "/5", 14, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.4f);
            ct.font = UI.bodyBold;
            UI.Stretch(ct.rectTransform);
            var chestIc = UI.Img("chest", chestRow, "ic-chest");
            chestIc.type = UnityEngine.UI.Image.Type.Simple; chestIc.preserveAspect = true; chestIc.raycastTarget = false;
            UI.Place(chestIc.rectTransform, new Vector2(1, 0.5f), new Vector2(-4, 1), new Vector2(54, 54), new Vector2(1, 0.5f));

            // Organic festive celebration confetti streamers + varied 4-point sparkles bursting ABOVE the arched ribbon!
            var deco = UI.Node("celebrationDeco", col);
            deco.SetAsLastSibling();
            UI.Place(deco, new Vector2(0.5f, 0.87f), Vector2.zero, new Vector2(360, 120));
            Vector2[] confPos = { new Vector2(-152, -16), new Vector2(-118, 30), new Vector2(-72, 16), new Vector2(-34, 48), new Vector2(18, 34), new Vector2(68, 52), new Vector2(116, 22), new Vector2(154, -18), new Vector2(-134, -36), new Vector2(132, -32), new Vector2(-86, 54), new Vector2(94, -4) };
            float[] confRot = { -42f, 18f, -26f, 34f, -15f, 24f, -38f, 44f, 52f, -48f, -12f, 28f };
            Vector2[] confSz = { new Vector2(7, 20), new Vector2(9, 24), new Vector2(6, 16), new Vector2(8, 22), new Vector2(7, 18), new Vector2(9, 25), new Vector2(7, 19), new Vector2(8, 22), new Vector2(6, 17), new Vector2(8, 20), new Vector2(7, 16), new Vector2(6, 18) };
            for (int i = 0; i < confPos.Length; i++)
            {
                var cf = UI.Rect("cf" + i, deco, Confetti[i % Confetti.Length]);
                cf.raycastTarget = false;
                UI.Place(cf.rectTransform, new Vector2(0.5f, 0.5f), confPos[i], confSz[i]);
                cf.transform.localRotation = Quaternion.Euler(0, 0, confRot[i]);
            }
            Vector2[] starPos = { new Vector2(-102, 4), new Vector2(-46, 28), new Vector2(44, 24), new Vector2(106, 12), new Vector2(-156, -24), new Vector2(158, -14), new Vector2(0, 52) };
            float[] starSz = { 30f, 20f, 26f, 22f, 18f, 22f, 18f };
            for (int i = 0; i < starPos.Length; i++)
            {
                var sp = UI.Img("sp" + i, deco, "fx-sparkle-4pt");
                sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                UI.Place(sp.rectTransform, new Vector2(0.5f, 0.5f), starPos[i], new Vector2(starSz[i], starSz[i]));
            }

            // Glossy golden-orange "CLAIM 2x" button cleanly centered above bottom CTA row!
            bool claimed2x = false;
            var claimBtn = UI.Btn("claim2x", col, "ui-btn-gold-rect", null, 0, () =>
            {
                if (claimed2x) return;
                claimed2x = true;
                Save.D.coins += totalCoins; Save.Write();
                AudioMan.I.Sfx("coin", 0.9f);
                cn.text = "+" + (totalCoins * 2);
                UI.Toast("2x Bonus Claimed: +" + totalCoins + " extra coins!");
            });
            UI.Place((RectTransform)claimBtn.transform, new Vector2(0.5f, 0), new Vector2(0, 122), new Vector2(204, 52), new Vector2(0.5f, 0));
            var c2h = UI.Node("h", claimBtn.transform); UI.Stretch(c2h, 12f, 4f, 12f, 4f);
            var c2l = c2h.gameObject.AddComponent<HorizontalLayoutGroup>();
            c2l.spacing = 8f; c2l.childAlignment = TextAnchor.MiddleCenter;
            c2l.childControlWidth = false; c2l.childControlHeight = false; c2l.childForceExpandWidth = false; c2l.childForceExpandHeight = false;
            var vIc = UI.Img("v", c2h, "ui-ic-white-play"); vIc.type = UnityEngine.UI.Image.Type.Simple; vIc.preserveAspect = true; vIc.raycastTarget = false; vIc.rectTransform.sizeDelta = new Vector2(28, 22);
            var c2t = UI.Txt("t", c2h, "CLAIM 2x", 21, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7D3B02"), 2.8f); c2t.font = UI.bodyBold; c2t.rectTransform.sizeDelta = new Vector2(108, 32);

            // Centered Bottom Footer Container: [Home rounded square] + 14px gap + [NEXT LEVEL > rounded rect] aligned symmetrically!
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
            var nh = UI.Node("h", nextBtn.transform); UI.Stretch(nh, 12f, 4f, 12f, 4f);
            var nl = nh.gameObject.AddComponent<HorizontalLayoutGroup>();
            nl.spacing = 6f; nl.childAlignment = TextAnchor.MiddleCenter;
            nl.childControlWidth = false; nl.childControlHeight = false; nl.childForceExpandWidth = false; nl.childForceExpandHeight = false;
            var nt = UI.Txt("t", nh, "NEXT LEVEL", 25, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#114D16"), 3.2f); nt.font = UI.bodyBold; nt.rectTransform.sizeDelta = new Vector2(158, 40);
            var nCh = UI.Img("ch", nh, "ui-ic-white-chevron"); nCh.type = UnityEngine.UI.Image.Type.Simple; nCh.preserveAspect = true; nCh.raycastTarget = false; nCh.rectTransform.sizeDelta = new Vector2(24, 28);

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
            Cleared(levelN, pct, coins, 0, Mathf.Max(1, levelN % 5), () => done = true, () => done = true);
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

            // Unified Top Bar (safe top -26px): rounded-square dark-navy Home button + clean cartoon star-coin pill ("1,250" w/ comma!)
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26); top.sizeDelta = new Vector2(0, 56);

            var homeBg = UI.Img("home", top, "ui-btn-sq-navy");
            UI.Place(homeBg.rectTransform, new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(48, 48), new Vector2(1, 0.5f));
            var homeBtn = homeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            homeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            homeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onHome?.Invoke(); });
            var homeIc = UI.Img("ic", homeBg.transform, "ui-ic-white-home");
            homeIc.type = UnityEngine.UI.Image.Type.Simple; homeIc.preserveAspect = true; homeIc.raycastTarget = false;
            UI.Stretch(homeIc.rectTransform, 11f, 11f, 11f, 11f);

            Screens.BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-72, 0), out _, showPlus: false, onPlus: null);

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

            // Exact Gameplay Progress Bar Chrome (dark navy track, orange-red fill, bright-green 85% target marker!)
            var meterWrap = UI.Node("meterWrap", card.transform);
            meterWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var track = UI.Img("track", meterWrap, "ui-bar-track-dark");
            UI.Place(track.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(268, 30), new Vector2(0.5f, 1f));
            var fill = UI.Img("fill", track.transform, "ui-bar-fill-white", C.Hex("#FF6324"));
            var fr = fill.rectTransform;
            fr.anchorMin = new Vector2(0, 0);
            fr.anchorMax = new Vector2(Mathf.Clamp01(pct), 1);
            fr.offsetMin = new Vector2(4, 4);
            fr.offsetMax = new Vector2(-3, -4);
            var notch = UI.Rect("notch", track.transform, C.Hex("#3BE858"));
            notch.rectTransform.anchorMin = notch.rectTransform.anchorMax = new Vector2(Config.PASS, 0.5f);
            notch.rectTransform.sizeDelta = new Vector2(5, 34);
            var nOl = notch.gameObject.AddComponent<Outline>(); nOl.effectColor = C.Hex("#0E4018"); nOl.effectDistance = new Vector2(1.5f, -1.5f);
            var passLbl = UI.Txt("passLbl", notch.transform, Mathf.RoundToInt(Config.PASS * 100) + "%", 13, C.Hex("#28B540"), true, TextAnchor.UpperCenter, C.Hex("#0D3B16"), 2.0f);
            passLbl.font = UI.bodyBold;
            UI.Place(passLbl.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -3), new Vector2(48, 16), new Vector2(0.5f, 1));
            var pctInBar = UI.Txt("pctIn", track.transform, Mathf.FloorToInt(pct * 100) + "% / " + Mathf.RoundToInt(Config.PASS * 100) + "%", 16, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.4f);
            pctInBar.font = UI.bodyBold;
            UI.Stretch(pctInBar.rectTransform);

            if (!string.IsNullOrEmpty(ftip))
            {
                var tipBox = UI.Img("tipBox", card.transform, "ui-pill-ice");
                tipBox.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
                var tip = UI.Txt("tip", tipBox.transform, ftip, 14, C.Ink, true, TextAnchor.MiddleCenter);
                tip.font = UI.bodyBold;
                UI.Stretch(tip.rectTransform, 12f, 4f, 12f, 4f);
            }

            if (canRescue)
            {
                bool afford = Save.D.coins >= Economy.RescueCost;
                var rbWrap = UI.Node("rescueWrap", card.transform);
                rbWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 58f;
                var rb = UI.Btn("rescue", rbWrap, afford ? "ui-btn-gold-rect" : "ui-btn-red-dim", null, 0, onRescue);
                UI.Place((RectTransform)rb.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(264, 54));

                var bh = UI.Node("content", rb.transform);
                UI.Stretch(bh, 12f, 4f, 12f, 4f);
                var hl = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
                hl.spacing = 8f; hl.childAlignment = TextAnchor.MiddleCenter;
                hl.childControlWidth = false; hl.childControlHeight = false; hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;

                if (afford)
                {
                    var ti = UI.Img("ti", bh, "ic-boosts"); ti.type = UnityEngine.UI.Image.Type.Simple; ti.preserveAspect = true; ti.raycastTarget = false; ti.rectTransform.sizeDelta = new Vector2(28, 28);
                    var t1 = UI.Txt("t1", bh, "+1 TNT", 20, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7D3902"), 2.6f); t1.font = UI.bodyBold; t1.rectTransform.sizeDelta = new Vector2(74, 34);
                    var ci = UI.Img("c", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false; ci.rectTransform.sizeDelta = new Vector2(24, 24);
                    var t2 = UI.Txt("t2", bh, Economy.RescueCost.ToString(), 20, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7D3902"), 2.6f); t2.font = UI.bodyBold; t2.rectTransform.sizeDelta = new Vector2(46, 34);
                }
                else
                {
                    var t1 = UI.Txt("t1", bh, Economy.RescueCost + " · need more", 17, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.0f); t1.font = UI.bodyBold; t1.rectTransform.sizeDelta = new Vector2(200, 34);
                }
                rb.interactable = afford;
                lc.rescue = rb;
            }

            var retryWrap = UI.Node("retryWrap", card.transform);
            retryWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 66f;
            var retry = UI.Btn("retry", retryWrap, "ui-btn-green-rect", "TRY AGAIN", 26, onRetry, Color.white, C.Hex("#135E24"));
            var retryT = retry.GetComponentInChildren<UnityEngine.UI.Text>();
            if (retryT != null) retryT.font = UI.bodyBold;
            UI.Place((RectTransform)retry.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(264, 62));

            if (replayBeaten)
            {
                var sk = UI.Btn("skip", card.transform, null, null, 0, onSkip);
                ((UnityEngine.UI.Image)sk.targetGraphic).color = new Color(0, 0, 0, 0);
                sk.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
                var st = UI.Txt("t", sk.transform, "Skip for Now", 15, C.Body, true); st.font = UI.bodyBold;
                UI.Stretch(st.rectTransform);
            }

            // Sleek translucent dark-navy "HOLD TO SEE" pill with crisp white Eye icon (safe bottom 42px!)
            var hold = UI.Img("hold", col, "ui-pill-dark-trans");
            UI.Place(hold.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 42), new Vector2(206, 44), new Vector2(0.5f, 0));
            var hh = UI.Node("h", hold.transform); UI.Stretch(hh, 14f, 2f, 14f, 2f);
            var hhl = hh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hhl.spacing = 8f; hhl.childAlignment = TextAnchor.MiddleCenter;
            hhl.childControlWidth = false; hhl.childControlHeight = false; hhl.childForceExpandWidth = false; hhl.childForceExpandHeight = false;
            var eyeIc = UI.Img("eye", hh, "ui-ic-white-eye"); eyeIc.type = UnityEngine.UI.Image.Type.Simple; eyeIc.preserveAspect = true; eyeIc.raycastTarget = false; eyeIc.rectTransform.sizeDelta = new Vector2(24, 24);
            var ht = UI.Txt("t", hh, "HOLD TO SEE", 16, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.0f); ht.font = UI.bodyBold; ht.rectTransform.sizeDelta = new Vector2(132, 30);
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

            var rib = Screens.Ribbon(p.transform, "PAUSED", Vector2.zero, 236f, 68f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 2f);

            Screens.ToggleRowLayout(p.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v);
            Screens.ToggleRowLayout(p.transform, "Music", () => Save.D.music, v => Save.D.music = v);
            if (Application.isMobilePlatform)
                Screens.ToggleRowLayout(p.transform, "Vibration", () => Save.D.vib, v => Save.D.vib = v);
            Screens.ToggleRowLayout(p.transform, "Reduce motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); });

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

        // ---------------------------------------------------------------- intro cards
        public static IEnumerator NewCard(string name, string line)
        {
            bool done = false;
            var r = UI.Full("newcard", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var p = UI.Panel("panel", col, "panel", new Vector2(332, 290), 1.9f, out var inner, 28f, 40f, 26f);
            var rib = Screens.Ribbon(p.transform, "NEW: " + name.ToUpperInvariant(), Vector2.zero, 270f, 54f);
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, -4f);

            var t = UI.Txt("line", inner, line ?? "", 20, C.Body, false, TextAnchor.MiddleCenter);
            UI.Stretch(t.rectTransform, 6f, 82f, 6f, 8f);

            var ok = UI.Btn("ok", inner, "btn-green", "GOT IT", 30, () => done = true);
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(0, 2), new Vector2(210, 66), new Vector2(0.5f, 0));

            AudioMan.I.Sting("new");
            yield return UI.Tween(0.3f, x => p.transform.localScale = Vector3.one * UI.PopIn(x));
            while (!done) yield return null;
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        public static IEnumerator UnlockCard(BoosterDef b)
        {
            bool done = false;
            var r = UI.Full("unlock", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var p = UI.Panel("panel", col, "panel", new Vector2(332, 420), 1.9f, out var inner, 28f, 42f, 26f);
            var rib = Screens.Ribbon(p.transform, b.name.ToUpperInvariant(), Vector2.zero, 274f, 54f);
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, -4f);

            var art = UI.Img("art", inner, "Cards/" + b.art);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(150, 150), new Vector2(0.5f, 1));

            var un = UI.Txt("u", inner, "UNLOCKED!", 34, C.Gold, true, TextAnchor.MiddleCenter, C.Ink, 4f);
            UI.Place(un.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -166), new Vector2(260, 42), new Vector2(0.5f, 1));

            var line = UI.Txt("l", inner, b.line, 18, C.Body, false, TextAnchor.MiddleCenter);
            UI.Place(line.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -212), new Vector2(260, 44), new Vector2(0.5f, 1));

            var ok = UI.Btn("claim", inner, "btn-green", "CLAIM ×" + Boosters.INTRO_FREE, 30, () => done = true);
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(0, 2), new Vector2(220, 66), new Vector2(0.5f, 0));

            AudioMan.I.Sting("unlock"); Services.Haptics.Play("unlock_card");
            yield return UI.Tween(0.3f, x => p.transform.localScale = Vector3.one * UI.PopIn(x));
            while (!done) yield return null;
            Boosters.Add(b.key, Boosters.INTRO_FREE); SaveData.Set(Save.D.bseen, b.key, 1); Save.D.Intro(b.key).c = 1; Save.Write();
            yield return UI.Tween(0.3f, x => p.transform.localScale = Vector3.one * (1 - x));
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        // ---------------------------------------------------------------- booster "Get more"
        public static void GetMore(BoosterDef b, Action bought)
        {
            var r = UI.Full("getmore", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, C.Dim);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var p = UI.Panel("panel", col, "panel", new Vector2(316, 336), 1.9f, out var inner, 26f, 40f, 22f);
            var rib = Screens.Ribbon(p.transform, b.name.ToUpperInvariant(), Vector2.zero, 256f, 54f);
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, -4f);

            var art = UI.Img("art", inner, b.icon);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 1), new Vector2(-18, -14), new Vector2(104, 104), new Vector2(0.5f, 1));

            var x3 = UI.Txt("n", inner, "×" + b.packN, 40, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 4f);
            UI.Place(x3.rectTransform, new Vector2(0.5f, 1), new Vector2(64, -46), new Vector2(80, 48), new Vector2(0.5f, 1));

            bool afford = Save.D.coins >= b.packCost;
            var buy = UI.Btn("buy", inner, afford ? "btn-green" : "btn-green-off", null, 0, () =>
            {
                if (Save.D.coins < b.packCost) return;
                Save.D.coins -= b.packCost; Boosters.Add(b.key, b.packN); Save.Write();
                UI.Toast("+" + b.packN + " " + b.name); UnityEngine.Object.Destroy(r.gameObject); bought?.Invoke();
            });
            UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 0), new Vector2(0, 48), new Vector2(204, 62), new Vector2(0.5f, 0));

            var bh = UI.Node("content", buy.transform);
            UI.Stretch(bh, 12f, 4f, 12f, 4f);
            var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f; hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false; hlg.childControlHeight = false;
            var ci = UI.Img("c", bh, "ic-coin"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false; ci.rectTransform.sizeDelta = new Vector2(30, 30);
            var ct = UI.Txt("cost", bh, b.packCost.ToString(), 28, Color.white, true, TextAnchor.MiddleCenter, afford ? C.BtnOl : C.Body, 3f); ct.rectTransform.sizeDelta = new Vector2(72, 38);
            buy.interactable = afford;

            var close = UI.Btn("close", inner, null, null, 0, () => UnityEngine.Object.Destroy(r.gameObject));
            ((UnityEngine.UI.Image)close.targetGraphic).color = new Color(0, 0, 0, 0);
            UI.Place((RectTransform)close.transform, new Vector2(0.5f, 0), new Vector2(0, 4), new Vector2(160, 34), new Vector2(0.5f, 0));
            var ct2 = UI.Txt("t", close.transform, "Not now", 17, C.Body, false); UI.Stretch(ct2.rectTransform);
        }
    }

    public class SlowSpin : MonoBehaviour
    {
        void Update() { transform.Rotate(0f, 0f, -18f * Time.unscaledDeltaTime); }
    }

    public class HoldToSee : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public GameObject card; public UnityEngine.UI.Image dim; public UnityEngine.UI.Text label; public string held; string idle = "HOLD TO SEE";
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(false); dim.color = new Color(0, 0, 0, 0); label.text = held; }
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(true); dim.color = C.Dim; label.text = idle; }
    }

    // tutorial layer: dim with a hole, gold ring, hand, label. Follows a screen point cleanly at any resolution.
    public class Tutor : MonoBehaviour
    {
        RectTransform ring, hand; UnityEngine.UI.Text label; UnityEngine.UI.Image[] bars;
        public Func<Vector2?> target;
        public bool dim = true; public float radius = 40f;

        public static Tutor Make(string text, bool dim)
        {
            var r = UI.Full("tutor", UI.root); r.SetAsLastSibling();
            var t = r.gameObject.AddComponent<Tutor>(); t.dim = dim;
            t.bars = new UnityEngine.UI.Image[4];
            for (int i = 0; i < 4; i++) { t.bars[i] = UI.Rect("dim" + i, r, dim ? C.Dim : new Color(0, 0, 0, 0)); t.bars[i].raycastTarget = false; }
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
            foreach (var b in bars) b.gameObject.SetActive(on && dim);
            if (!on) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, sp.Value, null, out var p);
            var size = UI.Size;
            float R = radius * (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
            ring.anchoredPosition = p; ring.sizeDelta = Vector2.one * R * 2.2f;
            float press = Mathf.Repeat(Time.unscaledTime, 1.2f);
            float k = press < 0.15f || (press > 0.3f && press < 0.45f) ? 0.85f : 1f;
            hand.anchoredPosition = p + new Vector2(-10, -14); hand.localScale = Vector3.one * k;
            label.rectTransform.anchoredPosition = p + new Vector2(0, R + 40);
            float hx0 = p.x - R, hx1 = p.x + R, hy0 = p.y - R, hy1 = p.y + R;
            float X0 = -size.x / 2, X1 = size.x / 2, Y0 = -size.y / 2, Y1 = size.y / 2;
            SetBar(bars[0], X0, hy1, X1, Y1); SetBar(bars[1], X0, Y0, X1, hy0);
            SetBar(bars[2], X0, hy0, hx0, hy1); SetBar(bars[3], hx1, hy0, X1, hy1);
        }

        static void SetBar(UnityEngine.UI.Image b, float x0, float y0, float x1, float y1)
        {
            var r = b.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.pivot = Vector2.zero;
            r.anchoredPosition = new Vector2(x0, y0); r.sizeDelta = new Vector2(Mathf.Max(0, x1 - x0), Mathf.Max(0, y1 - y0));
        }

        public bool Inside(Vector2 screen)
        {
            var sp = target != null ? target() : null; if (!sp.HasValue) return false;
            return Vector2.Distance(screen, sp.Value) <= (radius + 16f) * UI.Scale;
        }
    }
}
