// Responsive Unity-native flow overlays: CLEARED! stamp, Lose card, Pause, Intro cards, Booster GetMore, and Tutorial ring.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Overlays
    {
        static readonly Color[] Confetti = { C.Hex("#FFCB2E"), C.Hex("#FD702A"), C.Hex("#4DBA2F"), C.Hex("#2F7CF6"), Color.white, C.Hex("#E5352B") };
        static Sprite pagerDotSpr;

        static Sprite GetPagerDotSprite()
        {
            if (pagerDotSpr != null) return pagerDotSpr;
            const int S = 16;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontUnloadUnusedAsset };
            var px = new Color[S * S];
            float c = (S - 1) * 0.5f, r = S * 0.44f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(r - d + 0.65f);
                    px[y * S + x] = new Color(1f, 1f, 1f, a);
                }
            tex.SetPixels(px); tex.Apply(false, true);
            pagerDotSpr = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f));
            pagerDotSpr.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return pagerDotSpr;
        }

        // Helper: next upcoming material/booster unlock within 3 levels (U-96e / U-102)
        static bool TryNextUnlock(int levelN, out string label, out string iconSprite)
        {
            label = null; iconSprite = null;
            int bestAt = int.MaxValue;
            IntroDef best = null;
            foreach (var d in Intros.All)
            {
                if (d.at <= levelN || d.at > levelN + 3) continue;
                if (d.how != "unlock" && d.how != "new") continue;
                if (Save.D.IntroDone(d.id)) continue;
                if (d.at < bestAt) { bestAt = d.at; best = d; }
            }
            if (best == null) return false;
            if (best.how == "unlock")
            {
                var b = Boosters.Get(best.id);
                string nm = b != null ? b.name : best.id;
                label = "Next: " + nm + " at Lv." + best.at;
                iconSprite = b != null ? b.icon : "ic-boosts";
            }
            else
            {
                string nm = !string.IsNullOrEmpty(best.title) ? best.title : best.id;
                label = "Next: " + nm + " at Lv." + best.at;
                iconSprite = NewCardArt(nm);
            }
            return true;
        }

        // U-204: Self-contained coin-fountain scatter + bounce into pile + curved flight to wallet (with wallet pop & sparkle hit!)
        static void FlyCoinsDelta(RectTransform overlayRoot, RectTransform fromRt, RectTransform toRt, int delta, Action<int> addShown, int count, float delay, Action onComplete = null)
        {
            if (overlayRoot == null || delta <= 0) { onComplete?.Invoke(); return; }
            UI.Run(FlyCoinsRoutine(overlayRoot, fromRt, toRt, delta, addShown, count, delay, onComplete));
        }

        static IEnumerator FlyCoinsRoutine(RectTransform overlayRoot, RectTransform fromRt, RectTransform toRt, int delta, Action<int> addShown, int count, float delay, Action onComplete = null)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (overlayRoot == null) { onComplete?.Invoke(); yield break; }
            if (Save.D.rm || fromRt == null || toRt == null || count <= 0)
            {
                addShown?.Invoke(delta);
                if (toRt != null) UI.Bump(toRt, 1.12f, 0.16f);
                onComplete?.Invoke();
                yield break;
            }
            Canvas.ForceUpdateCanvases();
            var wFrom = fromRt.TransformPoint(fromRt.rect.center);
            var wTo = toRt.TransformPoint(toRt.rect.center);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, RectTransformUtility.WorldToScreenPoint(null, wFrom), null, out var p0);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, RectTransformUtility.WorldToScreenPoint(null, wTo), null, out var p1);
            int landed = 0;
            int paid = 0;
            for (int i = 0; i < count; i++)
            {
                if (overlayRoot == null) { onComplete?.Invoke(); yield break; }
                var coin = UI.Img("flyCoin" + i, overlayRoot, "ic-coin-gold");
                coin.type = UnityEngine.UI.Image.Type.Simple; coin.preserveAspect = true; coin.raycastTarget = false;
                coin.rectTransform.sizeDelta = new Vector2(30f, 30f);
                coin.rectTransform.anchoredPosition = p0;
                // U-204(b): Keep scatter bounce around the coin pile and arc along the right flank so coins never cover the "% Down" stat pill or CLEARED!
                float fan = count > 1 ? ((float)i / (count - 1) * 2f - 1f) : 0f;
                bool toTopRightWallet = p1.x > p0.x + 20f && p1.y > p0.y + 80f;
                var pilePos = p0 + new Vector2(
                    fan * 48f + UnityEngine.Random.Range(-8f, 8f),
                    toTopRightWallet
                        ? UnityEngine.Random.Range(-28f, -4f) - Mathf.Abs(fan) * 8f
                        : UnityEngine.Random.Range(-18f, 14f) - Mathf.Abs(fan) * 10f);
                float hopHeight = toTopRightWallet ? UnityEngine.Random.Range(22f, 38f) : UnityEngine.Random.Range(32f, 56f);
                float flyDelay = 0.06f + i * 0.048f;
                var ctrl = toTopRightWallet
                    ? new Vector2(
                        Mathf.Max(pilePos.x, p1.x) + UnityEngine.Random.Range(36f, 76f),
                        Mathf.Lerp(pilePos.y, p1.y, 0.24f) + UnityEngine.Random.Range(-18f, 14f))
                    : (pilePos + p1) * 0.5f + new Vector2(
                        (fan >= 0f ? 1f : -1f) * UnityEngine.Random.Range(36f, 78f),
                        UnityEngine.Random.Range(48f, 96f));
                UI.Run(FlyOneCoin(overlayRoot, coin, p0, pilePos, hopHeight, flyDelay, ctrl, p1, () =>
                {
                    landed++;
                    int targetPaid = landed == count ? delta : Mathf.RoundToInt(delta * (float)landed / count);
                    int step = targetPaid - paid;
                    paid = targetPaid;
                    if (step > 0) addShown?.Invoke(step);
                    if (toRt != null)
                    {
                        UI.Bump(toRt, 1.16f, 0.13f);
                        SpawnWalletHitSparkles(overlayRoot, p1);
                    }
                    if (AudioMan.I != null) AudioMan.I.Sfx("coin", landed == count ? 0.88f : 0.50f);
                    if (landed >= count) { Services.Haptics.Play("coin_last"); onComplete?.Invoke(); }
                    else if (landed % 2 == 1 && landed < count - 1) Services.Haptics.Play("coin_tick");   // U-109: web glue coin
                }));
                yield return new WaitForSecondsRealtime(0.018f);
            }
        }

        static void SpawnWalletHitSparkles(RectTransform overlayRoot, Vector2 at)
        {
            if (overlayRoot == null || Save.D.rm) return;
            for (int k = 0; k < 3; k++)
            {
                var sp = UI.Img("wSp" + k, overlayRoot, "fx-sparkle-4pt", k == 0 ? Color.white : C.Hex("#FFE048"));
                sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                float sz = UnityEngine.Random.Range(12f, 20f);
                sp.rectTransform.sizeDelta = new Vector2(sz, sz);
                float ang = k * 2.094f + UnityEngine.Random.Range(-0.45f, 0.45f);
                float dist = UnityEngine.Random.Range(18f, 34f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist;
                UI.Run(AnimateHitSparkle(sp, at, at + dir));
            }
        }

        static IEnumerator AnimateHitSparkle(UnityEngine.UI.Image sp, Vector2 a, Vector2 b)
        {
            Color c0 = sp != null ? sp.color : Color.white;
            yield return UI.Tween(0.24f, x =>
            {
                if (sp == null) return;
                float e = UI.OutCubic(x);
                sp.rectTransform.anchoredPosition = Vector2.Lerp(a, b, e);
                float sc = x < 0.35f ? Mathf.Lerp(0.3f, 1.2f, x / 0.35f) : Mathf.Lerp(1.2f, 0f, (x - 0.35f) / 0.65f);
                sp.rectTransform.localScale = new Vector3(sc, sc, 1f);
                sp.rectTransform.localEulerAngles = new Vector3(0f, 0f, x * 90f);
                sp.color = new Color(c0.r, c0.g, c0.b, 1f - x * x);
            });
            if (sp != null) UnityEngine.Object.Destroy(sp.gameObject);
        }

        static IEnumerator FlyOneCoin(RectTransform overlayRoot, UnityEngine.UI.Image coin, Vector2 origin, Vector2 pilePos, float hopHeight, float holdBeforeFly, Vector2 ctrl, Vector2 dest, Action onHit)
        {
            // Phase 1: Pop out into a scattered bouncing pile around the coin stack
            float spinDir = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            yield return UI.Tween(0.24f, x =>
            {
                if (coin == null) return;
                float e = UI.OutCubic(x);
                Vector2 pos = Vector2.Lerp(origin, pilePos, e);
                // Main arc + playful small secondary bounce on landing
                float arc = x < 0.74f
                    ? Mathf.Sin((x / 0.74f) * Mathf.PI) * hopHeight
                    : Mathf.Sin(((x - 0.74f) / 0.26f) * Mathf.PI) * (hopHeight * 0.22f);
                coin.rectTransform.anchoredPosition = pos + new Vector2(0f, arc);
                float sc = x < 0.35f ? Mathf.Lerp(0.32f, 1.22f, x / 0.35f) : Mathf.Lerp(1.22f, 0.96f, (x - 0.35f) / 0.65f);
                coin.transform.localScale = new Vector3(sc, sc, 1f);
                coin.rectTransform.localEulerAngles = new Vector3(0f, 0f, spinDir * x * 140f);
            });
            if (coin == null) { onHit?.Invoke(); yield break; }
            if (holdBeforeFly > 0f) yield return new WaitForSecondsRealtime(holdBeforeFly);
            if (coin == null) { onHit?.Invoke(); yield break; }

            // Phase 2: Graceful curved flight from the scattered pile into the top-right wallet
            float flipPhase = UnityEngine.Random.Range(0f, 6.28f);
            yield return UI.Tween(0.42f, x =>
            {
                if (coin == null) return;
                float u = 1f - x;
                coin.rectTransform.anchoredPosition = u * u * pilePos + 2f * u * x * ctrl + x * x * dest;
                float sc = Mathf.Lerp(1.04f, 0.70f, x);
                float flipX = 0.55f + 0.45f * Mathf.Abs(Mathf.Cos(x * 9.5f + flipPhase));
                coin.transform.localScale = new Vector3(sc * flipX, sc, 1f);
                coin.rectTransform.localEulerAngles = new Vector3(0f, 0f, spinDir * (140f + x * 200f));
            });
            if (coin != null) UnityEngine.Object.Destroy(coin.gameObject);
            onHit?.Invoke();
        }

        // U-129a: buy from inside a card. The reward is already saved when onOk runs (Store.Grant)
        internal static void BuyInline(RectTransform hostRoot, string internalId, string title, string rewardLine, Action onOk)
        {
            Store.Buy(internalId, confirm => ShowInlineMockIap(hostRoot, internalId, title, rewardLine, Iap.Get(internalId).usd, confirm), onOk);
        }

        // Inline Sandbox IAP Confirmation Modal for Lose Fail Offer / Quick Coin Pack / No Ads (U-102 Steps 2, 4 & 5, zero real charge!)
        static void ShowInlineMockIap(RectTransform hostRoot, string internalId, string title, string rewardLine, float usd, Action confirm)
        {
            if (hostRoot == null) return;
            string sku = Screens.StoreSku(internalId);
            string priceStr = "$" + usd.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            var m = UI.Full("inlineMockIap", hostRoot); m.SetAsLastSibling();
            UI.Blocker(m, new Color(0.04f, 0.07f, 0.16f, 0.72f));
            var col = UI.SafeColumn("col", m, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(326, 300));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 52, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(panel.transform, Store.TestStore ? "TEST STORE · IAP" : "TEST · SANDBOX IAP", Vector2.zero, 266f, 70f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var tTitle = UI.Txt("tTitle", panel.transform, title + " · " + priceStr, 18, C.Ink, true, TextAnchor.MiddleCenter);
            tTitle.font = UI.bodyBold;
            tTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            var box = UI.Img("box", panel.transform, "ui-pill-ice");
            var bVlg = box.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(12, 12, 8, 8); bVlg.spacing = 4f;
            bVlg.childAlignment = TextAnchor.MiddleCenter;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;
            var tRew = UI.Txt("rew", box.transform, rewardLine, 14, C.Ink, true, TextAnchor.MiddleCenter);
            tRew.font = UI.bodyBold; tRew.horizontalOverflow = HorizontalWrapMode.Wrap; tRew.verticalOverflow = VerticalWrapMode.Overflow;
            tRew.gameObject.AddComponent<LayoutElement>().minHeight = 20f;
            var tSku = UI.Txt("sku", box.transform, "SKU: " + sku, 11, C.Hex("#4A5D82"), false, TextAnchor.MiddleCenter);
            tSku.font = UI.bodyBold; tSku.resizeTextForBestFit = true; tSku.resizeTextMinSize = 9; tSku.resizeTextMaxSize = 11;
            tSku.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            var note = UI.Txt("note", panel.transform, "Local mock checkout — no real payment.", 12, C.Hex("#6B4208"), false, TextAnchor.MiddleCenter);
            note.font = UI.bodyBold;
            note.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            var row = UI.Node("btns", panel.transform);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 10f; hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;

            var cancelBtn = UI.Btn("cancel", row, "ui-pill-ice", "CANCEL", 16, () =>
            {
                if (Services.Analytics != null) Services.Analytics.Event("iap_cancel", new Dictionary<string, object> { { "sku", sku }, { "id", internalId }, { "usd", usd }, { "mock", true }, { "level", Save.D.level + 1 }, { "coins", Save.D.coins } });
                UnityEngine.Object.Destroy(m.gameObject);
            }, C.Ink, Color.clear);
            if (cancelBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct) ct.font = UI.bodyBold;

            var buyBtn = UI.Btn("simBuy", row, "ui-btn-green-rect", "SIMULATE BUY", 16, () =>
            {
                UnityEngine.Object.Destroy(m.gameObject);
                confirm();
            }, Color.white, C.Hex("#135E24"));
            if (buyBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text bt) { bt.font = UI.bodyBold; UI.Stretch(bt.rectTransform, 6f, 6f, 6f, 3f); }

            UI.Run(UI.Tween(0.22f, x => { if (panel != null) panel.transform.localScale = Vector3.one * UI.PopIn(x); }));
        }

        // ---------------------------------------------------------------- U-102 Step (1)/(3): 2-Phase Win Celebration (CLEARED! Stamp -> Reward Card + Coin Fly, ZERO 3-Star, ZERO Duplicate Coins!)
        public static RectTransform Cleared(int levelN, float pct, int baseCoins, int chestFrom, int chestTo, Action onNext, Action onHome, int piggyAdd = 0, int streakChestStep = 0, int streakChestCoins = 0)
        {
            int totalCoins = baseCoins;   // U-82: no TNT BONUS
            // U-125b: chestFrom -> chestTo = chest level before and after this win; equal = an old level replayed, nothing added
            bool chestOpen = chestTo >= Economy.ChestEvery, chestReplay = chestTo == chestFrom;
            int chestPay = chestOpen ? Economy.ChestCoins : 0;
            // U-146(2) (Khai 22/12): the 2x ad doubles the level chest too when it opens on this win (+20 next to +100 felt mean)
            int x2Pay = totalCoins + chestPay;
            int finalWallet = Save.D.coins;
            int startWallet = Mathf.Max(0, finalWallet - totalCoins - chestPay - streakChestCoins);

            var li = App.I != null ? App.I.Info(levelN - 1) : null;
            bool isBoss = li != null && li.boss;
            bool isHard = li != null && li.hard && !isBoss;
            bool claimed2x = false, watchedRvThisWin = false, rvBusy = false;
            bool useRvFor2x = levelN >= MockAds.RewardedFromLevel && MockAds.RewardedAvailable();
            bool lastLv = App.I != null && App.I.levels.Count > 0 && levelN >= App.I.levels.Count;   // U-240(3): the build's last level, no next one
            MockAds.RecordWin();

            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("cleared", UI.root); r.SetAsLastSibling();
            r.gameObject.AddComponent<ToastTopGuard>();   // U-77c: keep chest/+2x toasts in top sky, never overlapping Win card bottom border

            // U-117b / U-131b: Full-screen multi-layer celebration over lightly darkened smoking rubble
            float targetDimA = isBoss ? 0.50f : isHard ? 0.47f : 0.44f;
            var dim = UI.Blocker(r, new Color(0.04f, 0.08f, 0.18f, Save.D.rm ? targetDimA : 0.16f));
            bool skipAnim = Save.D.rm;
            var dimSkipBtn = dim.gameObject.AddComponent<UnityEngine.UI.Button>();
            dimSkipBtn.transition = Selectable.Transition.None;
            dimSkipBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            var dimSkipGuard = dim.gameObject.AddComponent<WinDimSkipGuard>();
            dimSkipBtn.onClick.AddListener(() => { if (dimSkipGuard.AllowSkip()) skipAnim = true; });
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // U-131b: Back FX layer behind CLEARED! title so Wave-1 confetti never obscures the letters (UX #12)
            var backFxLayer = UI.Full("winBackFx", col);

            // Phase 2 Container (always active in hierarchy so buttons are queryable; CanvasGroup handles clean reveal)
            var p2 = UI.Full("phase2", col);
            var p2Cg = p2.gameObject.AddComponent<CanvasGroup>();
            p2Cg.alpha = Save.D.rm ? 1f : 0f;
            p2Cg.blocksRaycasts = Save.D.rm;

            // U-131b: Out-of-frame giant celebratory title ("CLEARED!" tight per-letter slam, responsive for 667pt & 956pt)
            bool compactH = UI.Size.y < 740f;
            float headerRestY = compactH ? -108f : -120f;
            float headerSlamY = compactH ? -238f : -286f;
            float tierScale = isBoss ? 1.10f : isHard ? 1.05f : 1.0f;
            var heroHeader = UI.Node("clearStamp", col);
            UI.Place(heroHeader, new Vector2(0.5f, 1f), new Vector2(0, Save.D.rm ? headerRestY : headerSlamY), new Vector2(372, 114), new Vector2(0.5f, 0.5f));
            var headerCg = heroHeader.gameObject.AddComponent<CanvasGroup>();
            headerCg.blocksRaycasts = false;
            headerCg.alpha = Save.D.rm ? 1f : 0f;

            var stampRays = UI.Img("sRays", heroHeader, "fx-sunburst-rays", isBoss ? new Color(1f, 0.72f, 0.28f, 0.78f) : isHard ? new Color(0.86f, 0.62f, 1f, 0.72f) : new Color(1f, 0.88f, 0.36f, 0.62f));
            stampRays.type = UnityEngine.UI.Image.Type.Simple; stampRays.preserveAspect = true; stampRays.raycastTarget = false;
            float raySz = isBoss ? 360f : isHard ? 330f : 300f;
            UI.Place(stampRays.rectTransform, new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(raySz, raySz));
            stampRays.gameObject.AddComponent<SlowSpin>();

            var lvPill = UI.Img("lvPill", heroHeader, isBoss ? "ui-pill-hud-boss" : isHard ? "ui-pill-hud-hard" : "ui-pill-area");
            lvPill.raycastTarget = false;
            UI.Place(lvPill.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -2f), new Vector2(182, 28), new Vector2(0.5f, 1f));
            var lvTxt = UI.Txt("t", lvPill.transform, (isBoss ? "Boss Level " : isHard ? "Hard Level " : "Level ") + levelN, 14, Color.white, true, TextAnchor.MiddleCenter, isBoss ? C.BossOl : isHard ? C.HardOl : C.Ink, 2.4f);
            lvTxt.font = UI.bodyBold;
            UI.Stretch(lvTxt.rectTransform, 8f, 1f, 8f, 1f);

            // U-131b / U-105 / U-117d UX round 7: Rounded UI.bodyBold per-letter "CLEARED!" slam with smooth 16-angle thick outline
            int letterFontSz = isBoss ? 54 : isHard ? 51 : 48;
            var lettersRow = UI.Node("sTxt", heroHeader);
            UI.Place(lettersRow, new Vector2(0.5f, 0f), new Vector2(0, 4f), new Vector2(364, 84), new Vector2(0.5f, 0f));
            var lHlg = lettersRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            lHlg.spacing = 1.5f; lHlg.childAlignment = TextAnchor.MiddleCenter;
            lHlg.childControlWidth = false; lHlg.childControlHeight = false;
            lHlg.childForceExpandWidth = false; lHlg.childForceExpandHeight = false;
            var letterRts = new RectTransform[ClearLetters.Length];
            Color titleCol = isBoss ? C.Hex("#FFE85C") : isHard ? C.Hex("#FFE44D") : C.Hex("#FFE042");
            for (int ci = 0; ci < ClearLetters.Length; ci++)
            {
                string ch = ClearLetters[ci];
                var lt = UI.Txt("ch" + ci, lettersRow, ch, letterFontSz, titleCol, true, TextAnchor.MiddleCenter, C.Hex("#1A1038"), 7.2f);
                lt.font = UI.bodyBold;
                lt.horizontalOverflow = HorizontalWrapMode.Overflow;
                lt.verticalOverflow = VerticalWrapMode.Overflow;
                if (lt.GetComponent<CartoonOutline>() is CartoonOutline stOl) { stOl.thickness = 4.2f; stOl.shadowDrop = 2.8f; }
                float measuredW = lt.preferredWidth;
                float fallbackW = ch == "!" ? 18f : (ch == "I" || ch == "L") ? 28f : 36f;
                float cw = measuredW > 4f ? Mathf.Clamp(measuredW + 2f, 16f, 48f) : fallbackW;
                lt.rectTransform.sizeDelta = new Vector2(cw, 80f);
                if (!Save.D.rm) lt.rectTransform.localScale = Vector3.zero;
                letterRts[ci] = lt.rectTransform;
            }

            // U-204: Diagonal glossy golden sheen sweeping periodically across CLEARED! letters (clipped cleanly to lettersRow)
            var titleSheenClip = UI.Node("titleSheenClip", heroHeader);
            UI.Place(titleSheenClip, new Vector2(0.5f, 0f), new Vector2(0, 4f), new Vector2(356, 78), new Vector2(0.5f, 0f));
            titleSheenClip.gameObject.AddComponent<RectMask2D>();
            var titleSheenBar = UI.Img("sheen", titleSheenClip, "ui-glow-round-soft", new Color(1f, 0.99f, 0.84f, 0f));
            titleSheenBar.type = UnityEngine.UI.Image.Type.Simple;
            titleSheenBar.raycastTarget = false;
            UI.Place(titleSheenBar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-240f, 0f), new Vector2(82f, 156f));
            titleSheenBar.rectTransform.localEulerAngles = new Vector3(0f, 0f, -20f);
            var titleSheen = titleSheenBar.gameObject.AddComponent<WinTitleSheen>();
            titleSheen.bar = titleSheenBar.rectTransform;
            titleSheen.img = titleSheenBar;

            // Twinkling celebration sparkles around the out-of-frame hero title
            var deco = UI.Node("celebrationDeco", heroHeader);
            UI.Stretch(deco);
            for (int i = 0; i < WinStarPos.Length; i++)
            {
                var sp = UI.Img("sp" + i, deco, "fx-sparkle-4pt");
                sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                UI.Place(sp.rectTransform, new Vector2(0.5f, 0.5f), WinStarPos[i], new Vector2(WinStarSz[i], WinStarSz[i]));
                var tw = sp.gameObject.AddComponent<WinSparkleTwinkle>();
                tw.phase = i * 0.92f;
            }

            // Symmetric Top Bar: Home at TOP-LEFT (matching Lose!) + Live Coin Wallet at TOP-RIGHT!
            var top = UI.Node("top", p2);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -14); top.sizeDelta = new Vector2(0, 48);

            var homeBg = UI.Img("home", top, "ui-btn-sq-navy");
            UI.Place(homeBg.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(46, 46), new Vector2(0, 0.5f));
            var homeBtn = homeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            homeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            homeBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap", 0.6f);
                UnityEngine.Object.Destroy(r.gameObject);
                MockAds.TryShowPostWinInterstitial(levelN, "win_home", watchedRvThisWin, onHome);
            });
            var homeIc = UI.Img("ic", homeBg.transform, "ui-ic-white-home");
            homeIc.type = UnityEngine.UI.Image.Type.Simple; homeIc.preserveAspect = true; homeIc.raycastTarget = false;
            UI.Stretch(homeIc.rectTransform, 10f, 10f, 10f, 10f);

            var walletTxt = Screens.BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-14, 0), out var walletRt, showPlus: false, onPlus: null);
            int shownWallet = startWallet;
            if (walletTxt != null) walletTxt.text = shownWallet.ToString("N0");
            Action<int> addShownWallet = d =>
            {
                shownWallet = Mathf.Min(Save.D.coins, shownWallet + d);
                if (walletTxt != null) walletTxt.text = shownWallet.ToString("N0");
            };

            // U-131b(b): Unified responsive vertical stack between CLEARED! header and bottom buttons — zero overlap on 667pt & 956pt!
            var bodyStack = UI.Node("bodyStack", p2);
            bodyStack.anchorMin = new Vector2(0.5f, 0f);
            bodyStack.anchorMax = new Vector2(0.5f, 1f);
            bodyStack.pivot = new Vector2(0.5f, 0.5f);
            bodyStack.offsetMin = new Vector2(-170f, compactH ? 96f : 108f);
            bodyStack.offsetMax = new Vector2(170f, compactH ? -168f : -184f);
            var bsVlg = bodyStack.gameObject.AddComponent<VerticalLayoutGroup>();
            bsVlg.spacing = compactH ? 10f : 14f;
            bsVlg.childAlignment = TextAnchor.MiddleCenter;
            bsVlg.childControlWidth = true; bsVlg.childControlHeight = true;
            bsVlg.childForceExpandWidth = true; bsVlg.childForceExpandHeight = false;

            // U-117b: Open floating coin centerpiece (no boxy cream frame hiding the smoking rubble!)
            var coinStage = UI.Node("coinStage", bodyStack);
            var csVlg = coinStage.gameObject.AddComponent<VerticalLayoutGroup>();
            csVlg.spacing = compactH ? 3f : 5f;
            csVlg.childAlignment = TextAnchor.UpperCenter;
            csVlg.childControlWidth = true; csVlg.childControlHeight = true;
            csVlg.childForceExpandWidth = true; csVlg.childForceExpandHeight = false;

            // U-204: Celebratory performance stars (visual feedback for destruction/efficiency, 0 progression/save gating)
            int pctInt = UI.PctInt(pct);
            int tntLeft = Hud.I != null ? Hud.I.LastTntLeft : 0;
            int celebStars = (pct >= 0.97f || (pct >= 0.92f && tntLeft >= 4)) ? 3 : (pct >= 0.91f || tntLeft >= 2) ? 2 : 1;
            var starRts = new RectTransform[3];
            {
                var starsRow = UI.Node("celebStars", coinStage);
                starsRow.gameObject.AddComponent<LayoutElement>().preferredHeight = compactH ? 28f : 34f;
                float starSpan = compactH ? 34f : 40f;
                float[] sx = { -starSpan, 0f, starSpan };
                float[] sy = { -3f, 4f, -3f };
                float[] ssz = compactH ? new[] { 24f, 30f, 24f } : new[] { 28f, 36f, 28f };
                float[] srot = { 12f, 0f, -12f };
                for (int si = 0; si < 3; si++)
                {
                    bool earned = si < celebStars;
                    var stSlot = UI.Node("star" + si, starsRow);
                    UI.Place(stSlot, new Vector2(0.5f, 0.5f), new Vector2(sx[si], sy[si]), new Vector2(ssz[si], ssz[si]));
                    stSlot.localEulerAngles = new Vector3(0f, 0f, srot[si]);
                    if (earned)
                    {
                        var stGlow = UI.Img("glow", stSlot, "ui-glow-round-soft", new Color(1f, 0.86f, 0.28f, 0.58f));
                        stGlow.type = UnityEngine.UI.Image.Type.Simple; stGlow.preserveAspect = true; stGlow.raycastTarget = false;
                        UI.Place(stGlow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(ssz[si] * 2.15f, ssz[si] * 2.15f));
                    }
                    var stImg = UI.Img("ic", stSlot, "ic-star", earned ? C.Hex("#FFE44A") : new Color(0.28f, 0.36f, 0.56f, 0.42f));
                    stImg.type = UnityEngine.UI.Image.Type.Simple; stImg.preserveAspect = true; stImg.raycastTarget = false;
                    UI.Stretch(stImg.rectTransform);
                    if (!Save.D.rm && earned) stSlot.localScale = Vector3.zero;
                    starRts[si] = stSlot;
                }
            }

            // U-136(5): Replace duplicate coin-reward pill with performance praise ("97% DOWN · 12 TNT LEFT", praise-only, 0 extra coins)
            {
                string praiseStr = tntLeft > 0 ? (pctInt + "% Down · " + tntLeft + " TNT Left") : (pctInt + "% Down!");
                var tierWrap = UI.Node("tierWrap", coinStage);
                tierWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
                var tierPill = UI.Img("tierPill", tierWrap, isBoss ? "ui-pill-hud-boss" : isHard ? "ui-pill-hud-hard" : "ui-pill-hud-dark");
                tierPill.raycastTarget = false;
                UI.Place(tierPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(224, 24));
                var tierTxt = UI.Txt("t", tierPill.transform, praiseStr, 12, Color.white, true, TextAnchor.MiddleCenter, isBoss ? C.BossOl : isHard ? C.HardOl : C.Ink, 2.2f);
                tierTxt.font = UI.bodyBold;
                UI.Stretch(tierTxt.rectTransform, 8f, 1f, 8f, 1f);
            }

            // U-204: Distinct Coin Glitter Shimmer Aura (NO duplicate spinning sunburst! Soft breathing golden glow + pulsing star-flares + rising glints)
            var heroWrap = UI.Node("heroWrap", coinStage);
            heroWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = compactH ? 94f : 110f;
            var coinAuraRoot = UI.Node("coinAura", heroWrap);
            UI.Place(coinAuraRoot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(240f, 160f));
            var coinAura = coinAuraRoot.gameObject.AddComponent<WinCoinAura>();
            coinAura.Build(compactH);

            var coinHero = UI.Img("coinHero", heroWrap, "ic-coin-stack");
            coinHero.type = UnityEngine.UI.Image.Type.Simple; coinHero.preserveAspect = true; coinHero.raycastTarget = false;
            UI.Place(coinHero.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 2), compactH ? new Vector2(106, 94) : new Vector2(124, 110));
            coinHero.gameObject.AddComponent<WinHeroBob>();

            var okBadge = UI.Img("okBadge", coinHero.transform, "ui-badge-check-green");
            okBadge.type = UnityEngine.UI.Image.Type.Simple; okBadge.preserveAspect = true; okBadge.raycastTarget = false;
            float okSz = compactH ? 36f : 40f;
            UI.Place(okBadge.rectTransform, new Vector2(1f, 0f), new Vector2(8, -2), new Vector2(okSz, okSz), new Vector2(1f, 0f));

            // Single bold coin reward counter (+20 / +50 / +100) floating cleanly above NEXT CHEST with guaranteed gap
            var cn = UI.Txt("n", coinStage, "+0", compactH ? 48 : 54, C.Hex("#FFE042"), true, TextAnchor.MiddleCenter, C.Hex("#5E2D00"), 5.5f);
            cn.font = UI.bodyBold;
            if (cn.GetComponent<CartoonOutline>() is CartoonOutline cnOl) { cnOl.thickness = 3.0f; cnOl.shadowDrop = 2.4f; }
            cn.gameObject.AddComponent<LayoutElement>().preferredHeight = compactH ? 50f : 58f;

            // Compact translucent navy rounded-rect progress strip (child of bodyStack so it NEVER overlaps +N coins!)
            var card = UI.Img("card", bodyStack, "ui-dock-gameplay", new Color(0.84f, 0.90f, 1f, 0.88f));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 11, 11);
            vlg.spacing = 7f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Chest Progress 5-Notch Meter + animated milestone flash (U-96b / U-125a / U-131b)
            var chestWrap = UI.Node("chestWrap", card.transform);
            chestWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            string chestTitle0 = chestReplay ? "New levels fill the chest" : "Next Chest";
            var cLblLeft = UI.Txt("cl", chestWrap, chestTitle0, 13, C.Hex("#D8E8FF"), true, TextAnchor.MiddleLeft, C.Ink, 2.0f);
            cLblLeft.font = UI.bodyBold;
            UI.Place(cLblLeft.rectTransform, new Vector2(0, 1), new Vector2(4, -1), new Vector2(182, 18), new Vector2(0, 1));
            var cLblRight = UI.Txt("cr", chestWrap, "", 14, Color.white, true, TextAnchor.MiddleRight, C.Ink, 2.0f); cLblRight.font = UI.bodyBold;
            UI.Place(cLblRight.rectTransform, new Vector2(1, 1), new Vector2(-60, -1), new Vector2(60, 18), new Vector2(1, 1));
            var notchRow = UI.Node("notchRow", chestWrap);
            UI.Place(notchRow, new Vector2(0, 0), new Vector2(2, 5), new Vector2(236, 26), new Vector2(0, 0));
            var nHlg = notchRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            nHlg.spacing = 6f; nHlg.childAlignment = TextAnchor.MiddleLeft;
            nHlg.childControlWidth = true; nHlg.childControlHeight = true;
            nHlg.childForceExpandWidth = true; nHlg.childForceExpandHeight = true;
            var notchImgs = new UnityEngine.UI.Image[Economy.ChestEvery];
            for (int ni = 0; ni < notchImgs.Length; ni++)
            {
                var ntBg = UI.Img("n" + ni, notchRow, "ui-bar-fill-white", C.Hex("#1A2A52"));
                ntBg.raycastTarget = false;
                var nStar = UI.Img("st", ntBg.transform, "ic-star", new Color(0.45f, 0.56f, 0.78f, 0.45f));
                nStar.type = UnityEngine.UI.Image.Type.Simple; nStar.preserveAspect = true; nStar.raycastTarget = false;
                UI.Stretch(nStar.rectTransform, 4f, 4f, 4f, 4f);
                notchImgs[ni] = ntBg;
            }
            // U-125a: 4-layer painted steel & brass construction chest on Win strip
            var chestView = SteelChestView.Create(chestWrap, 56f);
            UI.Place(chestView.root, new Vector2(1, 0.5f), new Vector2(-2, -1), new Vector2(56, 56), new Vector2(1, 0.5f));
            // U-125b: false = the level before this win, true = after it (count, notches, title change together; a replayed level changes nothing)
            Action<bool> setChest = after =>
            {
                if (cLblRight == null || cLblLeft == null) return;
                int n = after ? chestTo : chestFrom;
                cLblRight.text = n + "/" + Economy.ChestEvery;
                for (int i = 0; i < notchImgs.Length; i++)
                {
                    if (notchImgs[i] == null) continue;
                    notchImgs[i].color = i < n ? C.Hex("#FFC82E") : C.Hex("#1A2A52");
                    var st = notchImgs[i].transform.GetChild(0).GetComponent<UnityEngine.UI.Image>();
                    if (st != null) st.color = i < n ? Color.white : new Color(0.45f, 0.56f, 0.78f, 0.45f);
                }
                if (chestView != null) chestView.SetState(n, Economy.ChestEvery, openBurst: after && chestOpen && (Save.D.rm || skipAnim));
                if (!after || chestReplay) return;
                if (chestOpen) cLblLeft.text = "Chest Ready! +" + Economy.ChestCoins;
                else if (n == Economy.ChestEvery - 1 && !lastLv) cLblLeft.text = "1 more to open!";
                else return;
                cLblLeft.color = C.Hex("#FFD84D");
            };
            setChest(Save.D.rm);

            // U-132 / U-156(5): Piggy Bank savings line on new level wins ("Saved in Piggy Bank +150") so it is never confused with wallet payout
            if (piggyAdd > 0)
            {
                var pgRow = UI.Img("piggyAdd", card.transform, "ui-pill-dark-trans");
                pgRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;
                var pgIn = UI.Node("row", pgRow.transform); UI.Stretch(pgIn, 10f, 1f, 10f, 1f);
                var pgH = pgIn.gameObject.AddComponent<HorizontalLayoutGroup>();
                pgH.spacing = 6f; pgH.childAlignment = TextAnchor.MiddleCenter;
                pgH.childControlWidth = true; pgH.childControlHeight = false;
                pgH.childForceExpandWidth = false; pgH.childForceExpandHeight = false;
                var pgIc = UI.Img("ic", pgIn, "ic-piggy"); pgIc.type = UnityEngine.UI.Image.Type.Simple; pgIc.preserveAspect = true; pgIc.raycastTarget = false;
                var pgIcLe = pgIc.gameObject.AddComponent<LayoutElement>(); pgIcLe.preferredWidth = 20f; pgIcLe.preferredHeight = 20f;
                var pgT = UI.Txt("t", pgIn, "Saved in Piggy Bank +" + piggyAdd, 12, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter);
                pgT.font = UI.bodyBold;
                pgT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                pgT.rectTransform.sizeDelta = new Vector2(160f, 20f);
            }
            // U-133: Win Streak Chest (3 / 5 / 7) opened on this first-try win
            RectTransform streakChestRt = null;
            if (streakChestStep > 0 && streakChestCoins > 0)
            {
                var scRow = UI.Img("streakChest", card.transform, "ui-pill-hud-hard");
                streakChestRt = scRow.rectTransform;
                scRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;
                var scT = UI.Txt("t", scRow.transform, streakChestStep + "-Win Streak Chest +" + streakChestCoins + " Coins!", 12, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter, C.HardOl, 2.0f);
                scT.font = UI.bodyBold; UI.Stretch(scT.rectTransform, 8f, 1f, 8f, 1f);
            }

            // U-96e: Next Unlock anticipation pill (only when an unlock is <= 3 levels away)
            if (TryNextUnlock(levelN, out string nextLbl, out string nextIc))
            {
                var nuPill = UI.Img("nextUnlock", card.transform, "ui-pill-ice");
                nuPill.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
                var nuRow = UI.Node("row", nuPill.transform); UI.Stretch(nuRow, 10f, 2f, 10f, 2f);
                var nuH = nuRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                nuH.spacing = 6f; nuH.childAlignment = TextAnchor.MiddleCenter;
                nuH.childControlWidth = true; nuH.childControlHeight = false;
                nuH.childForceExpandWidth = false; nuH.childForceExpandHeight = false;
                var ni = UI.Img("ic", nuRow, nextIc); ni.type = UnityEngine.UI.Image.Type.Simple; ni.preserveAspect = true; ni.raycastTarget = false;
                ni.rectTransform.sizeDelta = new Vector2(20f, 20f);
                var niLe = ni.gameObject.AddComponent<LayoutElement>(); niLe.preferredWidth = 20f; niLe.preferredHeight = 20f;
                var nt2 = UI.Txt("t", nuRow, nextLbl, 12, C.Ink, true, TextAnchor.MiddleCenter); nt2.font = UI.bodyBold;
                nt2.resizeTextForBestFit = true; nt2.resizeTextMinSize = 10; nt2.resizeTextMaxSize = 12;
                nt2.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                nt2.rectTransform.sizeDelta = new Vector2(220, 24);
            }

            // U-117b: Equal-size prominent Bottom Action Row (172x68 each) + glowing pulsing rewarded-ad button!
            var footRow = UI.Node("footRow", p2);
            UI.Place(footRow, new Vector2(0.5f, 0), new Vector2(0, compactH ? 18 : 26), new Vector2(356, 68), new Vector2(0.5f, 0));
            var fHlg = footRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 12f; fHlg.childAlignment = TextAnchor.MiddleCenter;
            fHlg.childControlWidth = false; fHlg.childControlHeight = false;
            fHlg.childForceExpandWidth = false; fHlg.childForceExpandHeight = false;

            var claimWrap = UI.Node("claimWrap", footRow);
            claimWrap.sizeDelta = new Vector2(172, 68);
            var claimLe = claimWrap.gameObject.AddComponent<LayoutElement>();
            claimLe.minWidth = claimLe.preferredWidth = 172f; claimLe.minHeight = claimLe.preferredHeight = 68f;
            claimWrap.gameObject.SetActive(useRvFor2x);   // U-129a: no rewarded ad ready = no x2 button (it used to pay for nothing); NEXT LEVEL centres itself
            var claimGlow = UI.Img("claimGlow", claimWrap, "ui-glow-red-soft", new Color(1f, 0.96f, 0.72f, 0.86f));
            claimGlow.type = UnityEngine.UI.Image.Type.Simple; claimGlow.raycastTarget = false;
            UI.Place(claimGlow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(228, 116));

            UnityEngine.UI.Button claimBtn = null; UnityEngine.UI.Text c2t = null; UnityEngine.UI.Image claimImg = null;
            Action grant2x = () =>
            {
                if (claimed2x || r == null) return;
                claimed2x = true;
                Save.D.coins += x2Pay; Save.Write();
                Economy.TrackCoins(x2Pay, "win_x2", levelN);
                AudioMan.I.Sfx("coin", 0.9f);
                cn.text = "+" + (totalCoins * 2);
                UI.Bump(cn.transform, 1.22f, 0.22f);
                UI.Toast("+" + x2Pay + " Bonus Coins!");
                if (c2t != null) c2t.text = "Claimed";
                if (claimImg != null) claimImg.sprite = UI.S("ui-btn-red-dim");
                if (claimBtn != null) claimBtn.interactable = false;
                FlyCoinsDelta(r, (RectTransform)claimBtn.transform, walletRt, x2Pay, addShownWallet, 8, 0.04f);
            };
            claimBtn = UI.Btn("claim2x", claimWrap, "ui-btn-gold-rect", null, 0, () =>
            {
                if (claimed2x || rvBusy || !useRvFor2x) return;
                rvBusy = true;
                MockAds.ShowRewarded("win_x2", "+" + x2Pay + " Extra Coins (2× Win Bonus)", ok =>
                {
                    rvBusy = false;
                    if (!ok) { UI.Toast("Finish video for +" + x2Pay + " Coins"); return; }
                    watchedRvThisWin = true;
                    grant2x();
                });
            });
            claimImg = claimBtn.targetGraphic as UnityEngine.UI.Image;
            UI.Stretch((RectTransform)claimBtn.transform);

            // Glossy diagonal sheen sweeping across the rewarded button (rounded-shape stencil mask, U-171(6))
            var sheenClip = UISheenSweep.CreateShapeClip(claimBtn.transform, 5f, out _, out _);
            var sheenBar = UI.Rect("sheen", sheenClip, new Color(1f, 0.99f, 0.86f, 0.36f));
            sheenBar.raycastTarget = false;
            UI.Place(sheenBar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-140f, 0f), new Vector2(36f, 120f));
            sheenBar.rectTransform.localEulerAngles = new Vector3(0f, 0f, -22f);

            var c2h = UI.Node("h", claimBtn.transform); UI.Stretch(c2h, 8f, 8f, 8f, 4f);
            var c2l = c2h.gameObject.AddComponent<HorizontalLayoutGroup>();
            c2l.spacing = 5f; c2l.childAlignment = TextAnchor.MiddleCenter;
            c2l.childControlWidth = true; c2l.childControlHeight = false; c2l.childForceExpandWidth = false; c2l.childForceExpandHeight = false;
            var c2Ic = UI.Img("ic", c2h, useRvFor2x ? "ui-ic-white-play" : "ic-coin-gold"); c2Ic.type = UnityEngine.UI.Image.Type.Simple; c2Ic.preserveAspect = true; c2Ic.raycastTarget = false;
            var c2IcLe = c2Ic.gameObject.AddComponent<LayoutElement>(); c2IcLe.preferredWidth = useRvFor2x ? 20f : 24f; c2IcLe.preferredHeight = useRvFor2x ? 20f : 24f;
            // U-181(4) + U-117d: State exact extra coins granted in Title Case ("+20 More"); reward amount unchanged
            c2t = UI.Txt("t", c2h, "+" + x2Pay + " More", 20, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7D3B02"), 3.0f); c2t.font = UI.bodyBold;
            c2t.resizeTextForBestFit = true; c2t.resizeTextMinSize = 14; c2t.resizeTextMaxSize = 20;
            c2t.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; c2t.rectTransform.sizeDelta = new Vector2(118, 34);

            var pulse = claimWrap.gameObject.AddComponent<WinPulseGlow>();
            pulse.btn = claimBtn; pulse.glow = claimGlow; pulse.sheen = sheenBar.rectTransform; pulse.sheenImg = sheenBar;

            // U-204: Delicate corner glitter sparkles framing the rewarded x2 button
            if (useRvFor2x)
            {
                Vector2[] btnSpPos = { new Vector2(-84f, 28f), new Vector2(82f, 30f), new Vector2(-78f, -26f), new Vector2(80f, -28f) };
                float[] btnSpSz = { 16f, 18f, 13f, 15f };
                for (int bi = 0; bi < btnSpPos.Length; bi++)
                {
                    var bsp = UI.Img("bsp" + bi, claimWrap, "fx-sparkle-4pt", bi % 2 == 0 ? Color.white : C.Hex("#FFE258"));
                    bsp.type = UnityEngine.UI.Image.Type.Simple; bsp.preserveAspect = true; bsp.raycastTarget = false;
                    UI.Place(bsp.rectTransform, new Vector2(0.5f, 0.5f), btnSpPos[bi], new Vector2(btnSpSz[bi], btnSpSz[bi]));
                    bsp.gameObject.AddComponent<WinSparkleTwinkle>().phase = bi * 1.45f;
                }
            }

            var nextBtn = UI.Btn("next", footRow, "ui-btn-green-rect", null, 0, null);
            var nextGuard = nextBtn.gameObject.AddComponent<WinNextTapGuard>();
            nextGuard.Init();
            nextBtn.onClick.RemoveAllListeners();
            nextBtn.onClick.AddListener(() =>
            {
                if (!nextGuard.AllowClick()) return;
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                if (AudioMan.I != null) AudioMan.I.Sfx("tap", 0.6f);
                Services.Haptics.Play("ui_tap");
                UnityEngine.Object.Destroy(r.gameObject);
                MockAds.TryShowPostWinInterstitial(levelN, "win_next", watchedRvThisWin, lastLv ? onHome : onNext);
            });
            ((RectTransform)nextBtn.transform).sizeDelta = new Vector2(172, 68);
            var nextLe = nextBtn.gameObject.AddComponent<LayoutElement>();
            nextLe.minWidth = nextLe.preferredWidth = 172f; nextLe.minHeight = nextLe.preferredHeight = 68f;
            nextBtn.gameObject.AddComponent<WinNextBreathe>();
            var nh = UI.Node("h", nextBtn.transform); UI.Stretch(nh, 10f, 9f, 10f, 4f);
            var nl = nh.gameObject.AddComponent<HorizontalLayoutGroup>();
            nl.spacing = 5f; nl.childAlignment = TextAnchor.MiddleCenter;
            nl.childControlWidth = true; nl.childControlHeight = false; nl.childForceExpandWidth = false; nl.childForceExpandHeight = false;
            var nt = UI.Txt("t", nh, lastLv ? "Home" : "Next Level", 19, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#114D16"), 3.2f); nt.font = UI.bodyBold;
            nt.resizeTextForBestFit = true; nt.resizeTextMinSize = 14; nt.resizeTextMaxSize = 19;
            nt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; nt.rectTransform.sizeDelta = new Vector2(118, 36);
            var nCh = UI.Img("ch", nh, lastLv ? "ui-ic-white-home" : "ui-ic-white-chevron"); nCh.type = UnityEngine.UI.Image.Type.Simple; nCh.preserveAspect = true; nCh.raycastTarget = false;
            var nChLe = nCh.gameObject.AddComponent<LayoutElement>(); nChLe.preferredWidth = 18f; nChLe.preferredHeight = 20f;

            // U-131b(d) / U-204: Full-screen fluttering confetti, streaking fireworks & continuous celebration behind CLEARED!
            if (!Save.D.rm)
            {
                SpawnLayeredConfetti(backFxLayer, isBoss ? 52 : isHard ? 42 : 34, Confetti);
                SpawnBackFireworks(backFxLayer, isBoss ? 5 : isHard ? 4 : 3);
                WinBackFxRunner.Get(backFxLayer).StartContinuous(backFxLayer, isHard, isBoss);
            }
            AudioMan.I.Sfx("star"); Services.Haptics.Play("win");

            // U-150: Hide CLEARED! header, FX, bodyStack, footRow, home button behind the full-screen chest ceremony (keep top-right wallet visible for flying coins)
            Action<bool> setWinBackdropVisible = vis =>
            {
                if (heroHeader != null) heroHeader.gameObject.SetActive(vis);
                if (backFxLayer != null) backFxLayer.gameObject.SetActive(vis);
                if (bodyStack != null) bodyStack.gameObject.SetActive(vis);
                if (footRow != null) footRow.gameObject.SetActive(vis);
                if (homeBg != null) homeBg.gameObject.SetActive(vis);
            };

            // U-227: Update label once the 5/5 chest has opened so Win never reads "Chest Ready! +100" after coins already arrived
            Action markChestOpened = () =>
            {
                if (cLblLeft == null || !chestOpen || chestReplay) return;
                cLblLeft.text = "Chest Opened! +" + Economy.ChestCoins;
                cLblLeft.color = C.Hex("#7DFF8E");
            };

            UI.Run(WinSequenceRoutine(
                r, dim, targetDimA, backFxLayer, heroHeader, headerCg, letterRts, tierScale, headerSlamY, headerRestY,
                p2Cg, coinStage, card.rectTransform, coinHero.rectTransform, claimWrap, (RectTransform)nextBtn.transform,
                cn, () => claimed2x ? totalCoins * 2 : totalCoins, totalCoins, walletRt, addShownWallet,
                chestOpen, chestPay, chestView, chestReplay || chestTo < 1 ? null : notchImgs[chestTo - 1].rectTransform, setChest,
                isHard, isBoss, () => skipAnim, streakChestCoins, streakChestRt, setWinBackdropVisible, starRts, celebStars, markChestOpened, nextGuard));
            return r;
        }

        static readonly string[] ClearLetters = { "C", "L", "E", "A", "R", "E", "D", "!" };
        static readonly Vector2[] WinStarPos = { new Vector2(-150, 22), new Vector2(-114, 48), new Vector2(114, 48), new Vector2(150, 22), new Vector2(-168, -18), new Vector2(168, -18) };
        static readonly float[] WinStarSz = { 26f, 20f, 20f, 26f, 18f, 18f };
        static readonly Vector2[] FwCorners = { new Vector2(0.16f, 0.80f), new Vector2(0.84f, 0.80f), new Vector2(0.15f, 0.56f), new Vector2(0.85f, 0.58f), new Vector2(0.24f, 0.88f), new Vector2(0.76f, 0.88f) };

        // U-105 / U-204: Zero-coroutine particle driver for full-screen 3D-fluttering confetti, streaking sky fireworks, and continuous celebration (capped <= 96 live particles for 60 FPS on iPhone!)
        sealed class WinBackFxRunner : MonoBehaviour
        {
            public enum PKind { Confetti, FwStreak, FwGlow, Sparkle }

            struct Particle
            {
                public PKind kind;
                public RectTransform rt;
                public UnityEngine.UI.Image img;
                public Vector2 vel;
                public Color col;
                public float delay, age, dur, grav, spin, fadeStart, baseAlpha;
                public float flipSpeed, swayAmp, swayFreq, phase, baseAngle, baseW, baseH;
                public bool shrink;
            }

            const int MaxParticles = 96;
            readonly List<Particle> items = new List<Particle>(128);
            RectTransform contLayer;
            bool continuous;
            float confettiTimer, fwTimer, fwInterval;
            int fwSide;

            public static WinBackFxRunner Get(RectTransform layer)
            {
                var r = layer.GetComponent<WinBackFxRunner>();
                return r != null ? r : layer.gameObject.AddComponent<WinBackFxRunner>();
            }

            public void StartContinuous(RectTransform layer, bool isHard, bool isBoss)
            {
                contLayer = layer;
                continuous = !Save.D.rm;
                confettiTimer = 0.55f;
                fwInterval = isBoss ? 1.05f : isHard ? 1.25f : 1.50f;
                fwTimer = 0.95f;
            }

            public bool HasRoom(int need = 1) { return items.Count + need <= MaxParticles; }

            public void Add(RectTransform rt, UnityEngine.UI.Image img, Vector2 vel, Color col, float delay, float dur, float grav, float spin, float fadeStart, float baseAlpha, bool shrink,
                PKind kind = PKind.Confetti, float flipSpeed = 0f, float swayAmp = 0f, float swayFreq = 0f, float baseAngle = 0f, float baseW = 0f, float baseH = 0f)
            {
                if (delay > 0f && rt != null) rt.gameObject.SetActive(false);
                items.Add(new Particle
                {
                    kind = kind, rt = rt, img = img, vel = vel, col = col,
                    delay = delay, age = 0f, dur = dur, grav = grav, spin = spin,
                    fadeStart = fadeStart, baseAlpha = baseAlpha, shrink = shrink,
                    flipSpeed = flipSpeed, swayAmp = swayAmp, swayFreq = swayFreq,
                    phase = UnityEngine.Random.Range(0f, 6.283f),
                    baseAngle = baseAngle, baseW = baseW, baseH = baseH
                });
            }

            void Update()
            {
                float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                if (continuous && !Save.D.rm && contLayer != null && gameObject.activeInHierarchy)
                {
                    confettiTimer -= dt;
                    if (confettiTimer <= 0f)
                    {
                        confettiTimer = UnityEngine.Random.Range(0.18f, 0.28f);
                        if (HasRoom(2)) SpawnAmbientConfettiPiece(this, contLayer);
                    }
                    fwTimer -= dt;
                    if (fwTimer <= 0f)
                    {
                        fwTimer = fwInterval * UnityEngine.Random.Range(0.85f, 1.18f);
                        if (HasRoom(20))
                        {
                            bool left = (fwSide++ % 2 == 0);
                            var at = new Vector2(left ? UnityEngine.Random.Range(0.11f, 0.24f) : UnityEngine.Random.Range(0.76f, 0.89f), UnityEngine.Random.Range(0.48f, 0.84f));
                            SpawnOneFireworkBurst(this, contLayer, at, 0f, 14);
                        }
                    }
                }
                for (int i = items.Count - 1; i >= 0; i--)
                {
                    var p = items[i];
                    if (p.rt == null || p.img == null) { items.RemoveAt(i); continue; }
                    if (p.delay > 0f)
                    {
                        p.delay -= dt;
                        if (p.delay <= 0f) p.rt.gameObject.SetActive(true);
                        items[i] = p;
                        continue;
                    }
                    p.age += dt;
                    float x = p.age / p.dur;
                    if (x >= 1f)
                    {
                        UnityEngine.Object.Destroy(p.rt.gameObject);
                        items.RemoveAt(i);
                        continue;
                    }
                    if (p.kind == PKind.Confetti)
                    {
                        float sway = p.swayAmp > 0f ? Mathf.Sin(p.age * p.swayFreq + p.phase) * p.swayAmp * Mathf.Clamp01(x * 3f) : 0f;
                        p.rt.anchoredPosition = p.vel * x + new Vector2(sway, p.grav * x * x);
                        if (p.spin != 0f) p.rt.localRotation = Quaternion.Euler(0f, 0f, p.baseAngle + p.spin * x);
                        float flip = p.flipSpeed > 0f ? (0.24f + 0.76f * Mathf.Abs(Mathf.Cos(p.age * p.flipSpeed + p.phase))) : 1f;
                        p.rt.localScale = new Vector3(flip, 1f, 1f);
                    }
                    else if (p.kind == PKind.FwStreak)
                    {
                        float e = UI.OutCubic(x);
                        p.rt.anchoredPosition = p.vel * e + new Vector2(0f, p.grav * x * x);
                        p.rt.localRotation = Quaternion.Euler(0f, 0f, p.baseAngle);
                        float lenK = x < 0.28f ? Mathf.Lerp(0.35f, 1.22f, x / 0.28f) : Mathf.Lerp(1.22f, 0.30f, (x - 0.28f) / 0.72f);
                        float wK = Mathf.Lerp(1.05f, 0.40f, x);
                        p.rt.localScale = new Vector3(wK, lenK, 1f);
                    }
                    else if (p.kind == PKind.FwGlow)
                    {
                        float sc = x < 0.25f ? Mathf.Lerp(0.25f, 1.15f, UI.OutCubic(x / 0.25f)) : Mathf.Lerp(1.15f, 1.45f, (x - 0.25f) / 0.75f);
                        p.rt.localScale = new Vector3(sc, sc, 1f);
                    }
                    else
                    {
                        float e = UI.OutCubic(x);
                        p.rt.anchoredPosition = p.vel * e + new Vector2(0f, p.grav * x * x);
                        if (p.spin != 0f) p.rt.localRotation = Quaternion.Euler(0f, 0f, p.spin * x);
                        float sc = x < 0.30f ? Mathf.Lerp(0.35f, 1.20f, x / 0.30f) : Mathf.Lerp(1.20f, 0.05f, (x - 0.30f) / 0.70f);
                        p.rt.localScale = new Vector3(sc, sc, 1f);
                    }
                    float a = p.fadeStart > 0f
                        ? (1f - Mathf.Max(0f, x - p.fadeStart) / (1f - p.fadeStart)) * p.baseAlpha
                        : (1f - x * x) * p.baseAlpha;
                    p.img.color = new Color(p.col.r, p.col.g, p.col.b, Mathf.Clamp01(a));
                    items[i] = p;
                }
            }
        }

        static void SpawnAmbientConfettiPiece(WinBackFxRunner runner, RectTransform layer)
        {
            Color col = Confetti[UnityEngine.Random.Range(0, Confetti.Length)];
            var p = UI.Rect("wcA", layer, col); p.raycastTarget = false;
            float w = UnityEngine.Random.Range(9f, 14f), h = UnityEngine.Random.Range(15f, 23f);
            UI.Place(p.rectTransform, new Vector2(UnityEngine.Random.Range(0.05f, 0.95f), 1.04f), Vector2.zero, new Vector2(w, h));
            float vx = UnityEngine.Random.Range(-48f, 48f);
            float vy = UnityEngine.Random.Range(-140f, -240f);
            float dur = UnityEngine.Random.Range(3.2f, 4.4f);
            runner.Add(p.rectTransform, p, new Vector2(vx, vy), col, 0f, dur, -780f,
                UnityEngine.Random.Range(-420f, 420f), 0.76f, 0.96f, false,
                WinBackFxRunner.PKind.Confetti, UnityEngine.Random.Range(5.5f, 10.5f), UnityEngine.Random.Range(16f, 34f), UnityEngine.Random.Range(2.4f, 4.2f),
                UnityEngine.Random.Range(0f, 360f), w, h);
        }

        // U-131b(d) / U-204: Full-screen side-edge confetti streamers with 3D flutter & long cascade (strictly behind CLEARED! & cards)
        static void SpawnLayeredConfetti(RectTransform layer, int n, Color[] pal)
        {
            if (layer == null || Save.D.rm) return;
            var runner = WinBackFxRunner.Get(layer);
            for (int i = 0; i < n; i++)
            {
                if (!runner.HasRoom(1)) break;
                bool left = (i % 2 == 0);
                Color col = pal[UnityEngine.Random.Range(0, pal.Length)];
                var p = UI.Rect("wc", layer, col); p.raycastTarget = false;
                float startY = UnityEngine.Random.Range(0.54f, 0.92f);
                float w = UnityEngine.Random.Range(9f, 15f), h = UnityEngine.Random.Range(16f, 25f);
                UI.Place(p.rectTransform, new Vector2(left ? 0.01f : 0.99f, startY), Vector2.zero, new Vector2(w, h));
                float vx = (left ? 1f : -1f) * UnityEngine.Random.Range(100f, 320f);
                float vy = UnityEngine.Random.Range(110f, 300f);
                float dur = UnityEngine.Random.Range(2.4f, 3.3f);
                float spin = UnityEngine.Random.Range(-720f, 720f);
                runner.Add(p.rectTransform, p, new Vector2(vx, vy), col, UnityEngine.Random.Range(0f, 0.14f), dur, -920f, spin, 0.72f, 1f, false,
                    WinBackFxRunner.PKind.Confetti, UnityEngine.Random.Range(6.5f, 12.5f), UnityEngine.Random.Range(12f, 28f), UnityEngine.Random.Range(2.8f, 4.6f),
                    UnityEngine.Random.Range(0f, 360f), w, h);
            }
        }

        static readonly Color[] FwPal = { C.Hex("#FFE44D"), C.Hex("#5CE1FF"), C.Hex("#FF75B5"), C.Hex("#7DFF82"), C.Hex("#FFA93A") };

        static void SpawnOneFireworkBurst(WinBackFxRunner runner, RectTransform layer, Vector2 at, float delay, int rays)
        {
            if (runner == null || layer == null || !runner.HasRoom(rays + 5)) return;
            Color col = FwPal[UnityEngine.Random.Range(0, FwPal.Length)];
            // Bright circular radial bloom flash at burst core (uses true radial ui-glow-round-soft, zero box edges)
            var glow = UI.Img("bfwG", layer, "ui-glow-round-soft", new Color(col.r, col.g, col.b, 0.72f));
            glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
            float gSz = UnityEngine.Random.Range(86f, 118f);
            UI.Place(glow.rectTransform, at, Vector2.zero, new Vector2(gSz, gSz));
            runner.Add(glow.rectTransform, glow, Vector2.zero, col, delay, 0.56f, 0f, 0f, 0f, 0.72f, false, WinBackFxRunner.PKind.FwGlow);

            // Elongated radiating light needles (clearly visible firework burst on 1320x2868!)
            for (int k = 0; k < rays; k++)
            {
                float a = k / (float)rays * Mathf.PI * 2f + UnityEngine.Random.Range(-0.12f, 0.12f);
                float sp = UnityEngine.Random.Range(82f, 154f);
                bool bright = (k % 2 == 0);
                Color sc = bright ? Color.Lerp(col, Color.white, 0.45f) : col;
                var p = UI.Rect("bfw", layer, sc); p.raycastTarget = false;
                float rw = bright ? 4.5f : 3.5f;
                float rh = bright ? UnityEngine.Random.Range(26f, 40f) : UnityEngine.Random.Range(18f, 30f);
                UI.Place(p.rectTransform, at, Vector2.zero, new Vector2(rw, rh));
                float deg = a * Mathf.Rad2Deg - 90f;
                runner.Add(p.rectTransform, p, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp, sc, delay, 0.86f, -68f, 0f, 0.25f, 0.96f, false,
                    WinBackFxRunner.PKind.FwStreak, 0f, 0f, 0f, deg, rw, rh);
            }
            // Twinkling sparkle tips around burst perimeter
            for (int t = 0; t < 4; t++)
            {
                float a = (t + 0.5f) / 4f * Mathf.PI * 2f + UnityEngine.Random.Range(-0.3f, 0.3f);
                float sp = UnityEngine.Random.Range(96f, 146f);
                var spImg = UI.Img("bfwS", layer, "fx-sparkle-4pt", Color.white);
                spImg.type = UnityEngine.UI.Image.Type.Simple; spImg.preserveAspect = true; spImg.raycastTarget = false;
                float sz = UnityEngine.Random.Range(14f, 20f);
                UI.Place(spImg.rectTransform, at, Vector2.zero, new Vector2(sz, sz));
                runner.Add(spImg.rectTransform, spImg, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp, Color.white, delay + 0.08f, 0.72f, -40f, 160f, 0.35f, 0.95f, false,
                    WinBackFxRunner.PKind.Sparkle);
            }
        }

        static void SpawnBackFireworks(RectTransform layer, int bursts)
        {
            if (layer == null || Save.D.rm) return;
            var runner = WinBackFxRunner.Get(layer);
            for (int b = 0; b < bursts; b++)
            {
                var at = FwCorners[b % FwCorners.Length] + new Vector2(UnityEngine.Random.Range(-0.04f, 0.04f), UnityEngine.Random.Range(-0.04f, 0.04f));
                SpawnOneFireworkBurst(runner, layer, at, 0.08f + b * 0.24f, 14);
            }
        }

        static IEnumerator WinSequenceRoutine(
            RectTransform r, UnityEngine.UI.Image dim, float targetDimA, RectTransform backFxLayer,
            RectTransform headerRt, CanvasGroup headerCg, RectTransform[] letterRts, float tierScale, float slamY, float restY,
            CanvasGroup p2Cg, RectTransform coinStageRt, RectTransform cardRt, RectTransform coinHeroRt,
            RectTransform claimWrapRt, RectTransform nextBtnRt,
            UnityEngine.UI.Text cn, Func<int> getDisplayedTotal, int totalCoins,
            RectTransform walletRt, Action<int> addShownWallet,
            bool chestOpen, int chestPay, SteelChestView chestView,
            RectTransform newNotch, Action<bool> setChest,
            bool isHard, bool isBoss, Func<bool> isSkip,
            int streakChestCoins = 0, RectTransform streakChestRt = null, Action<bool> setWinBackdropVisible = null,
            RectTransform[] starRts = null, int celebStars = 0, Action markChestOpened = null, WinNextTapGuard nextGuard = null)
        {
            // Phase 1 (<= 0.28 s wall-clock, frame-rate independent, skippable on upper/mid tap):
            // Tight per-letter "CLEARED!" slam -> glide up so Next reaches full size at ~0.38-0.44 s + 0.60 s U-253 guard <= 1.08 s (passes U-204 <= 1.2 s & wallet.cs NEXT at 1.1 s)
            if (headerRt != null && headerCg != null && !Save.D.rm && (isSkip == null || !isSkip()))
            {
                if (coinStageRt != null) coinStageRt.localScale = Vector3.zero;
                if (cardRt != null) cardRt.localScale = Vector3.zero;
                if (claimWrapRt != null) claimWrapRt.localScale = Vector3.zero;
                if (nextBtnRt != null) nextBtnRt.localScale = Vector3.zero;

                headerCg.alpha = 1f;
                headerRt.localScale = Vector3.one * tierScale;
                float p1Start = Time.unscaledTime;
                if (letterRts != null)
                {
                    int nextL = 0;
                    const float letterStagger = 0.014f;
                    while (nextL < letterRts.Length)
                    {
                        if (isSkip != null && isSkip()) break;
                        float elapsed = Time.unscaledTime - p1Start;
                        while (nextL < letterRts.Length && elapsed >= nextL * letterStagger)
                        {
                            var lrt = letterRts[nextL];
                            bool isBang = (nextL == letterRts.Length - 1);
                            nextL++;
                            if (lrt == null) continue;
                            float peakIn = isBang ? 1.28f : 1.42f;
                            UI.Run(UI.Tween(0.18f, x =>
                            {
                                if (lrt == null) return;
                                float s = x < 0.50f
                                    ? Mathf.Lerp(peakIn, 0.90f, UI.OutCubic(x / 0.50f))
                                    : (x < 0.78f ? Mathf.Lerp(0.90f, isBang ? 1.05f : 1.08f, (x - 0.50f) / 0.28f) : Mathf.Lerp(isBang ? 1.05f : 1.08f, 1.00f, (x - 0.78f) / 0.22f));
                                float sx = (x > 0.44f && x < 0.64f) ? s * 1.08f : s;
                                float sy = (x > 0.44f && x < 0.64f) ? s * 0.92f : s;
                                lrt.localScale = new Vector3(sx, sy, 1f);
                            }));
                        }
                        if (nextL < letterRts.Length) yield return null;
                    }
                }
                float holdUntil = p1Start + 0.12f;
                while (Time.unscaledTime < holdUntil && (isSkip == null || !isSkip())) yield return null;

                if (isSkip == null || !isSkip())
                {
                    float glideStart = Time.unscaledTime;
                    const float glideDur = 0.12f;
                    while (true)
                    {
                        if (isSkip != null && isSkip()) break;
                        float gx = Mathf.Clamp01((Time.unscaledTime - glideStart) / glideDur);
                        float e = UI.OutCubic(gx);
                        if (headerRt != null)
                        {
                            headerRt.anchoredPosition = new Vector2(0f, Mathf.Lerp(slamY, restY, e));
                            headerRt.localScale = Vector3.one * Mathf.Lerp(tierScale, 0.96f * tierScale, e);
                        }
                        if (dim != null) dim.color = new Color(0.04f, 0.08f, 0.18f, Mathf.Lerp(0.16f, targetDimA, e));
                        if (p2Cg != null) p2Cg.alpha = e;
                        if (nextBtnRt != null) nextBtnRt.localScale = Vector3.one * UI.PopIn(gx);
                        if (gx >= 1f) break;
                        yield return null;
                    }
                    SpawnLayeredConfetti(backFxLayer, isBoss ? 36 : isHard ? 28 : 20, Confetti);
                    if (isBoss) SpawnBackFireworks(backFxLayer, 4);
                }
            }

            // Snap final Phase-1 / interactive state: Next Level is now at full size (<= 0.35 s) so the 0.60 s U-253 guard arms at ~0.90-1.00 s (passes U-204 <= 1.2 s & wallet.cs NEXT at 1.1 s)
            if (r == null) yield break;
            if (letterRts != null) foreach (var lrt in letterRts) if (lrt != null) lrt.localScale = Vector3.one;
            if (headerRt != null) { headerRt.anchoredPosition = new Vector2(0f, restY); headerRt.localScale = Vector3.one * (0.96f * tierScale); }
            if (headerCg != null) headerCg.alpha = 1f;
            if (dim != null) dim.color = new Color(0.04f, 0.08f, 0.18f, targetDimA);
            if (p2Cg != null) { p2Cg.alpha = 1f; p2Cg.blocksRaycasts = true; }
            if (nextBtnRt != null) nextBtnRt.localScale = Vector3.one;
            if (nextGuard != null) nextGuard.MarkFullSize();

            if (Save.D.rm || (isSkip != null && isSkip()))
            {
                if (starRts != null) for (int si = 0; si < starRts.Length; si++) if (starRts[si] != null) starRts[si].localScale = Vector3.one;
                if (coinStageRt != null) coinStageRt.localScale = Vector3.one;
                if (cardRt != null) cardRt.localScale = Vector3.one;
                if (coinHeroRt != null) coinHeroRt.localScale = Vector3.one;
                if (claimWrapRt != null) claimWrapRt.localScale = Vector3.one;
                if (cn != null) cn.text = "+" + (getDisplayedTotal != null ? getDisplayedTotal() : totalCoins);
                addShownWallet?.Invoke(totalCoins + chestPay + streakChestCoins);
                if (setChest != null) setChest(true);
                if (chestOpen && chestPay > 0) markChestOpened?.Invoke();
                yield break;
            }

            UI.Run(UI.Tween(0.28f, x =>
            {
                if (coinStageRt != null) coinStageRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01(x / 0.50f));
                if (cardRt != null) cardRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.04f) / 0.50f));
                if (coinHeroRt != null) coinHeroRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.06f) / 0.48f));
                if (claimWrapRt != null) claimWrapRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.08f) / 0.42f));
            }));
            // U-204: Sequential bouncy entrance for earned celebration stars (with sparkle burst on each pop)
            if (starRts != null && celebStars > 0)
            {
                for (int si = 0; si < Mathf.Min(celebStars, starRts.Length); si++)
                {
                    var srt = starRts[si];
                    if (srt == null) continue;
                    float sDelay = 0.06f + si * 0.095f;
                    UI.Run(PopWinStar(r, srt, sDelay));
                }
            }
            UI.Run(CountUpWinCoins(cn, getDisplayedTotal, totalCoins));

            bool levelCoinsDone = totalCoins <= 0;
            FlyCoinsDelta(r, coinHeroRt, walletRt, totalCoins, addShownWallet, isBoss ? 12 : isHard ? 10 : 8, 0.24f, () => { levelCoinsDone = true; });

            // U-125a: Star flies from coin reward into the newly earned chest notch -> notch lights up & steel chest jostles!
            yield return new WaitForSecondsRealtime(0.28f);
            if (r == null) yield break;
            if (newNotch != null && coinHeroRt != null)
            {
                Canvas.ForceUpdateCanvases();
                var star = UI.Img("flyChestStar", r, "ic-star");
                star.type = UnityEngine.UI.Image.Type.Simple; star.preserveAspect = true; star.raycastTarget = false;
                star.rectTransform.sizeDelta = new Vector2(26f, 26f);
                var w0 = coinHeroRt.TransformPoint(coinHeroRt.rect.center);
                var w1 = newNotch.TransformPoint(newNotch.rect.center);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(r, RectTransformUtility.WorldToScreenPoint(null, w0), null, out var sp0);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(r, RectTransformUtility.WorldToScreenPoint(null, w1), null, out var sp1);
                var smid = (sp0 + sp1) * 0.5f + new Vector2(-36f, 34f);
                yield return UI.Tween(0.28f, x =>
                {
                    if (star == null) return;
                    float u = 1f - x;
                    star.rectTransform.anchoredPosition = u * u * sp0 + 2f * u * x * smid + x * x * sp1;
                    star.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.25f, 0.85f, x);
                    star.rectTransform.localEulerAngles = new Vector3(0f, 0f, x * 240f);
                });
                if (star != null) UnityEngine.Object.Destroy(star.gameObject);
            }
            if (r == null) yield break;
            if (setChest != null) setChest(true);
            if (newNotch != null)
            {
                UI.Bump(newNotch, 1.32f, 0.22f);
                if (AudioMan.I != null) AudioMan.I.Sfx("tap", 0.75f);
                if (chestView != null)
                {
                    UI.Bump(chestView.root, chestOpen ? 1.24f : 1.16f, 0.24f);
                    chestView.Shake(chestOpen ? 10f : 6f, 0.28f);
                }
            }

            // U-125a / U-150 / U-171(4): 5/5 Interactive Chest Open Ceremony (visual-only; coins are ALREADY in Save.D.coins!)
            if (chestOpen && chestPay > 0)
            {
                // U-171(4): wait until all level reward coins finish landing in the wallet before opening the chest ceremony
                float waitCoins = 0f;
                while (r != null && !levelCoinsDone && waitCoins < 2.0f)
                {
                    waitCoins += Time.unscaledDeltaTime;
                    yield return null;
                }
                yield return new WaitForSecondsRealtime(0.18f);
                if (r == null) yield break;
                yield return ChestOpenCeremonyRoutine(r, chestView, chestPay, walletRt, addShownWallet, setWinBackdropVisible);
                markChestOpened?.Invoke();
            }
            if (streakChestCoins > 0)
            {
                yield return new WaitForSecondsRealtime(chestOpen && chestPay > 0 ? 0.36f : (Save.D.rm ? 0.40f : 0.68f));
                if (r == null) yield break;
                if (streakChestRt != null) UI.Bump(streakChestRt, 1.18f, 0.24f);
                if (AudioMan.I != null) AudioMan.I.Sfx("coin", 0.9f);
                FlyCoinsDelta(r, streakChestRt ?? cardRt, walletRt, streakChestCoins, addShownWallet, 6, 0.04f);
            }
        }

        static IEnumerator PopWinStar(RectTransform overlayRoot, RectTransform srt, float delay)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (srt == null) yield break;
            yield return UI.Tween(0.28f, x =>
            {
                if (srt == null) return;
                float s = x < 0.52f
                    ? Mathf.Lerp(0f, 1.38f, UI.OutCubic(x / 0.52f))
                    : (x < 0.78f ? Mathf.Lerp(1.38f, 0.90f, (x - 0.52f) / 0.26f) : Mathf.Lerp(0.90f, 1.00f, (x - 0.78f) / 0.22f));
                srt.localScale = new Vector3(s, s, 1f);
            });
            if (srt != null) srt.localScale = Vector3.one;
            if (overlayRoot != null && srt != null && !Save.D.rm)
            {
                var wp = srt.TransformPoint(srt.rect.center);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, RectTransformUtility.WorldToScreenPoint(null, wp), null, out var lp);
                SpawnWalletHitSparkles(overlayRoot, lp);
            }
        }

        static IEnumerator CountUpWinCoins(UnityEngine.UI.Text cn, Func<int> getDisplayedTotal, int totalCoins)
        {
            yield return UI.Tween(0.58f, x =>
            {
                if (cn == null) return;
                int target = getDisplayedTotal != null ? getDisplayedTotal() : totalCoins;
                cn.text = "+" + Mathf.RoundToInt(target * UI.OutCubic(x));
            });
            if (cn != null)
            {
                int target = getDisplayedTotal != null ? getDisplayedTotal() : totalCoins;
                cn.text = "+" + target;
                UI.Bump(cn.transform, 1.18f, 0.18f);
            }
        }

        // U-125a / U-150: 5/5 interactive chest ceremony — hides CLEARED! backdrop completely, chest starts sealed (0/3 -> 1/3 crack glow -> 2/3 wide crack -> 3/3 burst), coins fly to wallet (VISUAL ONLY, never mutates Save.D.coins!)
        static IEnumerator ChestOpenCeremonyRoutine(RectTransform winRoot, SteelChestView cardChest, int chestPay, RectTransform walletRt, Action<int> addShownWallet, Action<bool> setWinBackdropVisible = null)
        {
            if (winRoot == null) yield break;
            if (Save.D.rm)
            {
                if (cardChest != null) cardChest.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
                addShownWallet?.Invoke(chestPay);
                yield break;
            }

            setWinBackdropVisible?.Invoke(false);
            var modal = UI.Full("chestOpenCeremony", winRoot);
            modal.SetAsLastSibling();
            var scrim = UI.Blocker(modal, new Color(0.03f, 0.06f, 0.16f, 0f));
            var col = UI.SafeColumn("col", modal, UI.MaxContentWidth);

            // U-171(4): Lift wallet coin pill above the dark scrim at its exact top-right slot so the balance stays crisp & readable
            Transform origWalletParent = walletRt != null ? walletRt.parent : null;
            int origWalletSibling = walletRt != null ? walletRt.GetSiblingIndex() : 0;
            bool walletRestored = false;
            Action restoreWallet = () =>
            {
                if (walletRestored || walletRt == null || origWalletParent == null) return;
                walletRestored = true;
                walletRt.SetParent(origWalletParent, false);
                walletRt.SetSiblingIndex(origWalletSibling);
            };
            if (walletRt != null)
            {
                var walletTop = UI.Node("walletTop", col);
                walletTop.anchorMin = new Vector2(0, 1); walletTop.anchorMax = new Vector2(1, 1); walletTop.pivot = new Vector2(0.5f, 1);
                walletTop.anchoredPosition = new Vector2(0, -14); walletTop.sizeDelta = new Vector2(0, 48);
                walletRt.SetParent(walletTop, false);
            }

            // U-117d UX round 7: Rounded UI.bodyBold font + smooth 16-angle thick outline for Level Chest!
            var titleTxt = UI.Txt("title", col, "Level Chest!", 40, C.Hex("#FFE44D"), true, TextAnchor.MiddleCenter, C.Hex("#1A1038"), 6f);
            titleTxt.font = UI.bodyBold;
            if (titleTxt.GetComponent<CartoonOutline>() is CartoonOutline tOl) { tOl.thickness = 3.8f; tOl.shadowDrop = 2.6f; }
            UI.Place(titleTxt.rectTransform, new Vector2(0.5f, 0.77f), Vector2.zero, new Vector2(340, 58));

            var hero = SteelChestView.Create(col, 196f);
            UI.Place(hero.root, new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(196f, 196f));
            hero.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: false, tapStage: 0);
            hero.root.localScale = Vector3.zero;

            var rewardTxt = UI.Txt("rew", col, "+" + chestPay + " Coins!", 42, C.Hex("#FFE042"), true, TextAnchor.MiddleCenter, C.Hex("#5E2D00"), 5.5f);
            rewardTxt.font = UI.bodyBold;
            if (rewardTxt.GetComponent<CartoonOutline>() is CartoonOutline rOl) { rOl.thickness = 3.4f; rOl.shadowDrop = 2.4f; }
            UI.Place(rewardTxt.rectTransform, new Vector2(0.5f, 0.32f), Vector2.zero, new Vector2(300, 56));
            rewardTxt.gameObject.SetActive(false);

            var promptPill = UI.Img("promptPill", col, "ui-pill-hud-dark");
            promptPill.raycastTarget = false;
            UI.Place(promptPill.rectTransform, new Vector2(0.5f, 0.30f), Vector2.zero, new Vector2(236f, 38f));
            var promptTxt = UI.Txt("t", promptPill.transform, "Tap to Open! (0/3)", 16, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter);
            promptTxt.font = UI.bodyBold; UI.Stretch(promptTxt.rectTransform, 10f, 2f, 10f, 2f);

            int taps = 0;
            bool opened = false, skipAll = false, dismissAfterOpen = false;

            // Tap anywhere on scrim to strike chest (or dismiss once opened)
            var tapBtn = scrim.gameObject.AddComponent<UnityEngine.UI.Button>();
            tapBtn.transition = Selectable.Transition.None;
            tapBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            tapBtn.onClick.AddListener(() =>
            {
                if (!opened) taps++;
                else dismissAfterOpen = true;
            });

            // Explicit Skip button in top-right with >= 44 pt HIG touch target (U-171(4))
            var skipBtn = UI.Btn("skipChest", col, null, null, 0, () => { skipAll = true; });
            if (skipBtn.targetGraphic is UnityEngine.UI.Image skHit) skHit.color = new Color(0f, 0f, 0f, 0f);
            UI.Place((RectTransform)skipBtn.transform, new Vector2(1f, 1f), new Vector2(-10f, -64f), new Vector2(88f, 44f), new Vector2(1f, 1f));
            var skipPill = UI.Img("pill", skipBtn.transform, "ui-pill-dark-trans");
            skipPill.raycastTarget = false;
            UI.Place(skipPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80f, 32f));
            var skt = UI.Txt("t", skipPill.transform, "Skip ›", 13, Color.white, true, TextAnchor.MiddleCenter);
            skt.font = UI.bodyBold;
            UI.Stretch(skt.rectTransform, 6f, 2f, 6f, 2f);

            // Entrance pop
            yield return UI.Tween(0.28f, x =>
            {
                if (scrim != null) scrim.color = new Color(0.03f, 0.06f, 0.16f, 0.84f * UI.OutCubic(x));
                if (hero != null && hero.root != null) hero.root.localScale = Vector3.one * Motion.OutBack(x);
            });

            int lastHandledTap = 0;
            float idleT = 0f;
            while (modal != null && !skipAll && taps < 3 && idleT < 4.0f)
            {
                if (taps > lastHandledTap)
                {
                    lastHandledTap = taps;
                    idleT = 0f;
                    if (taps < 3)
                    {
                        hero.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: false, tapStage: taps);
                        hero.Shake(8f + taps * 4f, 0.24f);
                        UI.Bump(hero.root, 1.14f + taps * 0.04f, 0.18f);
                        if (promptTxt != null) promptTxt.text = "Tap to Open! (" + taps + "/3)";
                        if (AudioMan.I != null) AudioMan.I.Sfx("tap", 0.85f);
                        Services.Haptics.Play(taps == 2 ? "upgrade" : "ui_tap");
                    }
                }
                idleT += Time.unscaledDeltaTime;
                yield return null;
            }
            if (winRoot == null) { restoreWallet(); yield break; }

            if (skipAll)
            {
                if (cardChest != null) cardChest.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
                addShownWallet?.Invoke(chestPay);
                restoreWallet();
                setWinBackdropVisible?.Invoke(true);
                if (modal != null) UnityEngine.Object.Destroy(modal.gameObject);
                yield break;
            }

            // Burst open! (Tap 3/3 or 4 s auto-open)
            opened = true;
            if (hero != null)
            {
                hero.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
                UI.Bump(hero.root, 1.24f, 0.26f);
            }
            if (cardChest != null) cardChest.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
            if (promptPill != null) promptPill.gameObject.SetActive(false);
            if (rewardTxt != null)
            {
                rewardTxt.gameObject.SetActive(true);
                rewardTxt.rectTransform.localScale = Vector3.zero;
                UI.Run(UI.Tween(0.26f, x => { if (rewardTxt != null) rewardTxt.rectTransform.localScale = Vector3.one * Motion.OutBack(x); }));
            }
            if (AudioMan.I != null) { AudioMan.I.Sfx("star", 0.9f); AudioMan.I.Sfx("coin", 0.95f); }
            Services.Haptics.Play("win");
            FlyCoinsDelta(winRoot, hero != null ? hero.root : null, walletRt, chestPay, addShownWallet, 10, 0.05f);

            float waitDone = 0f;
            while (modal != null && !dismissAfterOpen && waitDone < 1.15f)
            {
                waitDone += Time.unscaledDeltaTime;
                yield return null;
            }
            restoreWallet();
            setWinBackdropVisible?.Invoke(true);
            if (modal != null)
            {
                yield return UI.Tween(0.18f, x =>
                {
                    if (scrim != null) scrim.color = new Color(0.03f, 0.06f, 0.16f, 0.84f * (1f - x));
                    if (col != null) col.localScale = Vector3.one * Mathf.Lerp(1f, 0.92f, x);
                });
                if (modal != null) UnityEngine.Object.Destroy(modal.gameObject);
            }
        }

        // Compatibility stub if Stamp is ever referenced directly
        public static IEnumerator Stamp(int levelN, float pct, int coins)
        {
            bool done = false;
            Cleared(levelN, pct, coins, (levelN - 1) % Economy.ChestEvery, (levelN - 1) % Economy.ChestEvery + 1, () => done = true, () => done = true);
            while (!done) yield return null;
        }

        // U-171(1): Pick the OOPS blue-building illustration matching the level's actual keep building (school clock tower vs 3-story hospital)
        static string KeepSpriteForLevel(int levelN)
        {
            string kn = null;
            int slot = LevelData.SlotAt(levelN);   // U-258: levelN is the position; the keep belongs to the file
            if (App.I != null)
            {
                var g = App.I.GetComponentInChildren<Game>();
                if (g != null && g.L != null && g.L.slot == slot) kn = g.L.keepName;
            }
            if (string.IsNullOrEmpty(kn))
            {
                var ld = LevelData.Load(slot);
                if (ld != null) kn = ld.keepName;
            }
            if (!string.IsNullOrEmpty(kn) && kn.IndexOf("school", StringComparison.OrdinalIgnoreCase) >= 0)
                return "card-keep-school";
            return "card-keep-hospital";
        }

        // U-139 + U-238: Cracked/tilted blue-building illustration for OOPS! Option B (graceful fallback to intact sprite)
        static string KeepCrackedSpriteForLevel(int levelN)
        {
            string baseName = KeepSpriteForLevel(levelN);
            string cracked = baseName + "-cracked";
            return Resources.Load<Sprite>("UI/" + cracked) != null ? cracked : baseName;
        }

        // ---------------------------------------------------------------- U-102 + U-139 Option B: Lose / OOPS! / Live Fail Offer
        public class LoseCard { public RectTransform r; public UnityEngine.UI.Button rescue; public Action refresh; }

        public static LoseCard Lose(int levelN, float pct, string reason, string ftip, bool canRescue, bool replayBeaten, Action onRescue, Action onRetry, Action onSkip, Action onHome, Action onRetryNet = null, Action onDecline = null, string streakLine = null, string[] rescuePackIds = null, Action onRescueAd = null, string standLine = null, Action onSeeDown = null, Action onSeeUp = null, bool freeRescue = false, Action onRescueFree = null, int streakN = 0)
        {
            var lc = new LoseCard();
            freeRescue = freeRescue && onRescueFree != null;   // U-261 N1: the one free rescue of a player's life (OfferTiming.FreeRescue)
            bool isOops = !string.IsNullOrEmpty(reason) && reason.IndexOf("OOPS", StringComparison.OrdinalIgnoreCase) >= 0;
            var li = App.I != null ? App.I.Info(levelN - 1) : null;
            bool isBoss = li != null && li.boss;
            bool isHard = li != null && li.hard && !isBoss;

            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("lose", UI.root); r.SetAsLastSibling(); lc.r = r;
            var dim = UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.62f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // Symmetric Top Bar: Home at TOP-LEFT + Live Coin Pill (with "+" quick coin pack mock!) at TOP-RIGHT
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -18); top.sizeDelta = new Vector2(0, 48);

            var homeBg = UI.Img("home", top, "ui-btn-sq-navy");
            UI.Place(homeBg.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(46, 46), new Vector2(0, 0.5f));
            var homeBtn = homeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            homeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            Action<Action> streakGate = null;   // U-262(2): set below; Home in Step 1 also gives the streak up
            homeBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap", 0.6f);
                if (streakGate != null) streakGate(() => onHome?.Invoke()); else onHome?.Invoke();
            });
            var homeIc = UI.Img("ic", homeBg.transform, "ui-ic-white-home");
            homeIc.type = UnityEngine.UI.Image.Type.Simple; homeIc.preserveAspect = true; homeIc.raycastTarget = false;
            UI.Stretch(homeIc.rectTransform, 10f, 10f, 10f, 10f);

            UnityEngine.UI.Text loseCoinTxt = null;
            RectTransform loseCoinRt = null;
            RectTransform loseCardRt = null;
            int loseShownCoins = Save.D.coins;
            Action<int> addLoseCoins = d =>
            {
                loseShownCoins = Mathf.Min(Save.D.coins, loseShownCoins + d);
                if (loseCoinTxt != null) loseCoinTxt.text = loseShownCoins.ToString("N0");
            };
            Action refreshRescueSlot = null;
            bool inStep2 = false, step2PlayOn = false;
            int lastWalletCoins = Save.D.coins;
            Action noteWalletChange = () =>
            {
                if (Save.D.coins == lastWalletCoins) return;
                lastWalletCoins = Save.D.coins;
                if (inStep2 && !isOops && canRescue && Save.D.coins >= Economy.RescueCost) step2PlayOn = true;
            };
            lc.refresh = () =>
            {
                if (r == null) return;
                noteWalletChange();
                loseShownCoins = Save.D.coins;
                if (loseCoinTxt != null) loseCoinTxt.text = loseShownCoins.ToString("N0");
                refreshRescueSlot?.Invoke();
            };
            Action openQuickCoins = () =>
            {
                var p = Iap.Coins[0];   // Mini Coin Pack $1.99 = 1,000 coins
                string quickDesc = "+" + p.coins.ToString("N0") + " Coins" + (!isOops && canRescue ? " (enough for +" + Economy.RescueTnt(levelN) + " TNT Rescue!)" : "");
                BuyInline(r, p.id, p.name, quickDesc, () =>
                {
                    if (r == null) return;   // the card is gone: the coins are in the wallet
                    noteWalletChange();
                    UI.Toast("+" + p.coins.ToString("N0") + " Coins added");
                    FlyCoinsDelta(r, loseCardRt ?? top, loseCoinRt, p.coins, addLoseCoins, 6, 0.02f);
                    refreshRescueSlot?.Invoke();
                });
            };
            bool quickOk = Store.Sellable(Iap.Coins[0].id);   // U-228: no "+" on the wallet when the store can't sell coins
            loseCoinTxt = Screens.BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-14, 0), out loseCoinRt, showPlus: quickOk, onPlus: quickOk ? openQuickCoins : null);

            // U-117c / U-139 Option B: two-step lose flow stage (card + optional separate IAP banner below, both hidden together by HoldToSee)
            var loseStage = UI.Node("loseStage", col);
            UI.Place(loseStage, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(338, 420));
            var stageVlg = loseStage.gameObject.AddComponent<VerticalLayoutGroup>();
            stageVlg.spacing = 12f;
            stageVlg.childAlignment = TextAnchor.UpperCenter;
            stageVlg.childControlWidth = true;
            stageVlg.childControlHeight = true;
            stageVlg.childForceExpandWidth = true;
            stageVlg.childForceExpandHeight = false;
            var stageCsf = loseStage.gameObject.AddComponent<ContentSizeFitter>();
            stageCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            stageCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // U-139 Option B card: warm cream body with soft toy-gold trim & dark-navy outer stroke (matching U-128 v2)
            string panelSp = UI.S("ui-panel-lose-b") != null ? "ui-panel-lose-b" : "ui-panel-clean";
            var card = UI.Img("card", loseStage, panelSp);
            loseCardRt = card.rectTransform;
            card.rectTransform.sizeDelta = new Vector2(338, 300);

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 82, 16);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // U-139 Option B: Flush top diagonal-striped red header band (replaces old fabric ribbon)
            bool close = !isOops && Config.PASS - pct <= 0.10f;
            string step2Title = isOops ? "OOPS!" : !string.IsNullOrEmpty(reason) ? reason : close ? "So Close!" : "Not Quite!";
            string headSp = UI.S("ui-header-lose-red") != null ? "ui-header-lose-red" : "ui-ribbon-red";
            var headerBand = UI.Img("ribbon", card.transform, headSp);
            headerBand.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            headerBand.rectTransform.anchorMin = new Vector2(0f, 1f);
            headerBand.rectTransform.anchorMax = new Vector2(1f, 1f);
            headerBand.rectTransform.pivot = new Vector2(0.5f, 1f);
            headerBand.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            headerBand.rectTransform.sizeDelta = new Vector2(-16f, 66f);

            var ribTxt = UI.Txt("t", headerBand.transform, step2Title, isOops ? 36 : 30, isOops ? C.Hex("#FFE44D") : Color.white, true, TextAnchor.MiddleCenter, C.Hex("#590808"), isOops ? 3.8f : 3.4f);
            ribTxt.font = UI.bodyBold;
            // U-139 (UX v8/v9): Keep OOPS! centered on the red header band (illustration sits below the band)
            UI.Place(ribTxt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(230f, 52f));
            if (isOops) ribTxt.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -2.5f);

            // Step 1 top-right X button (declines Continue -> reveals Step 2 Try Again)
            var closeXBg = UI.Img("loseClose", card.transform, "ui-btn-close-red");
            closeXBg.type = UnityEngine.UI.Image.Type.Simple; closeXBg.preserveAspect = true;
            closeXBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeXBg.rectTransform, new Vector2(1f, 1f), new Vector2(8f, 8f), new Vector2(44f, 44f), new Vector2(1f, 1f));
            var closeXBtn = closeXBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeXBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            var closeXIc = UI.Img("x", closeXBg.transform, "ui-ic-white-x");
            closeXIc.type = UnityEngine.UI.Image.Type.Simple; closeXIc.preserveAspect = true; closeXIc.raycastTarget = false;
            UI.Stretch(closeXIc.rectTransform, 10f, 10f, 10f, 10f);

            // Helper: Hard/Boss reward pill with real "$" gold coin icon (UX v7 fix: clear coin icon beside +50/+100)
            Action<Transform> buildTierPill = parent =>
            {
                if (!isHard && !isBoss) return;
                int pay = Economy.WinCoins(li);
                var tp = UI.Img("tierPill", parent, isBoss ? "ui-pill-hud-boss" : "ui-pill-hud-hard");
                tp.raycastTarget = false;
                tp.rectTransform.sizeDelta = new Vector2(106f, 22f);
                UI.FitSlice(tp);
                var tpLe = tp.gameObject.AddComponent<LayoutElement>(); tpLe.preferredWidth = 106f; tpLe.preferredHeight = 22f;
                var rowT = UI.Node("row", tp.transform); UI.Stretch(rowT, 7f, 1f, 7f, 1f);
                var hT = rowT.gameObject.AddComponent<HorizontalLayoutGroup>();
                hT.spacing = 4f; hT.childAlignment = TextAnchor.MiddleCenter;
                hT.childControlWidth = true; hT.childControlHeight = false;
                hT.childForceExpandWidth = false; hT.childForceExpandHeight = false;
                var lblT = UI.Txt("l", rowT, isBoss ? "Boss" : "Hard", 11, Color.white, true, TextAnchor.MiddleCenter, isBoss ? C.BossOl : C.HardOl, 1.6f);
                lblT.font = UI.bodyBold;
                lblT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                lblT.rectTransform.sizeDelta = new Vector2(30f, 18f);
                var cIcT = UI.Img("c", rowT, "ic-coin-gold"); cIcT.type = UnityEngine.UI.Image.Type.Simple; cIcT.preserveAspect = true; cIcT.raycastTarget = false;
                var cLeT = cIcT.gameObject.AddComponent<LayoutElement>(); cLeT.preferredWidth = 14f; cLeT.preferredHeight = 14f;
                var payT = UI.Txt("p", rowT, "+" + pay, 11, C.Hex("#FFF3A8"), true, TextAnchor.MiddleCenter, isBoss ? C.BossOl : C.HardOl, 1.6f);
                payT.font = UI.bodyBold;
                payT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                payT.rectTransform.sizeDelta = new Vector2(28f, 18f);
            };

            // U-139 Option B: OOPS! vs Normal Lose hero & 3-level typography (zero stacked boxes!)
            bool showOopsNetBtn = isOops && levelN >= 19 && Boosters.Unlocked("net") && Boosters.Stock("net") > 0;
            // U-271: OOPS from L19 with the Net open but none left: a "Get Safety Net" button in the same place opens GetMore
            bool showOopsNetSlot = isOops && levelN >= 19 && Boosters.Unlocked("net");
            UnityEngine.UI.Text oopsTipRef = null;
            UnityEngine.UI.Text mainHeadRef = null;
            LayoutElement mainHeadLe = null;

            if (isOops)
            {
                // Side-by-side Option B hero: large cracked/tilted Blue Building on left (overlapping red band) + clean 3-level typography on right
                var oopsRow = UI.Node("oopsHero", card.transform);
                oopsRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 134f;

                var keepArt = UI.Img("keepArt", oopsRow, KeepCrackedSpriteForLevel(levelN));
                keepArt.type = UnityEngine.UI.Image.Type.Simple; keepArt.preserveAspect = true; keepArt.raycastTarget = false;
                UI.Place(keepArt.rectTransform, new Vector2(0f, 0.5f), new Vector2(-10f, 24f), new Vector2(140f, 140f), new Vector2(0f, 0.5f));

                var copyCol = UI.Node("oopsCopy", oopsRow);
                UI.Stretch(copyCol, 132f, 2f, 0f, 2f);
                var cVlg = copyCol.gameObject.AddComponent<VerticalLayoutGroup>();
                cVlg.spacing = 4f; cVlg.childAlignment = TextAnchor.MiddleLeft;
                cVlg.childControlWidth = true; cVlg.childControlHeight = true;
                cVlg.childForceExpandWidth = true; cVlg.childForceExpandHeight = false;

                // Level 0 eyebrow
                var lvRow = UI.Node("lvRow", copyCol);
                lvRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                var lvHlg = lvRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                lvHlg.spacing = 6f; lvHlg.childAlignment = TextAnchor.MiddleLeft;
                lvHlg.childControlWidth = true; lvHlg.childControlHeight = false;
                lvHlg.childForceExpandWidth = false; lvHlg.childForceExpandHeight = false;
                var lv = UI.Txt("lv", lvRow, "LEVEL " + levelN, 12, C.Hex("#D93829"), true, TextAnchor.MiddleLeft);
                lv.font = UI.bodyBold;
                lv.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                lv.rectTransform.sizeDelta = new Vector2(62f, 18f);
                buildTierPill(lvRow);

                // Level 1 big navy headline (intentional 2-line break, zero orphan word)
                var headTxt = UI.Txt("oopsHead", copyCol, "You hit the\nblue building!", 21, C.Hex("#172B56"), true, TextAnchor.UpperLeft);
                headTxt.font = UI.bodyBold;
                headTxt.lineSpacing = 1.00f;
                headTxt.resizeTextForBestFit = true; headTxt.resizeTextMinSize = 17; headTxt.resizeTextMaxSize = 21;
                headTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;

                // Crisp crimson accent underline right below "blue"
                var accWrap = UI.Node("accWrap", copyCol);
                accWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 5f;
                var accBar = UI.Img("bar", accWrap, null, C.Hex("#E33E38"));
                accBar.raycastTarget = false;
                UI.Place(accBar.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 2f), new Vector2(46f, 3.5f), new Vector2(0f, 0.5f));

                // Level 2 short human coaching line (no yellow box!)
                string oopsTip = showOopsNetBtn ? "Raise the Safety Net\nbefore you blast." : "Tip it away from\nthe blue building.";
                var tipTxt = UI.Txt("oopsTip", copyCol, oopsTip, 13, C.Hex("#5E6D86"), true, TextAnchor.UpperLeft);
                tipTxt.font = UI.bodyBold;
                tipTxt.lineSpacing = 1.12f;
                tipTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
                tipTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
                oopsTipRef = tipTxt;
            }
            else
            {
                // Level 0 eyebrow row (centered)
                var lvRow = UI.Node("lvRow", card.transform);
                lvRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
                var lvHlg = lvRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                lvHlg.spacing = 8f; lvHlg.childAlignment = TextAnchor.MiddleCenter;
                lvHlg.childControlWidth = true; lvHlg.childControlHeight = false;
                lvHlg.childForceExpandWidth = false; lvHlg.childForceExpandHeight = false;

                var lv = UI.Txt("lv", lvRow, "LEVEL " + levelN, 12, C.Hex("#D93829"), true, TextAnchor.MiddleCenter);
                lv.font = UI.bodyBold;
                lv.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                lv.rectTransform.sizeDelta = new Vector2(68, 20);
                buildTierPill(lvRow);

                // Animated Progress Bar (0 -> pct)
                var meterWrap = UI.Node("meterWrap", card.transform);
                meterWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;
                var track = UI.Img("track", meterWrap, "ui-bar-track-dark");
                UI.Place(track.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -2), new Vector2(280, 28), new Vector2(0.5f, 1f));
                var fill = UI.Img("fill", track.transform, "ui-bar-fill-white", C.Hex("#FF6324"));
                var fr = fill.rectTransform;
                fr.anchorMin = new Vector2(0, 0);
                fr.anchorMax = new Vector2(Save.D.rm ? Mathf.Clamp01(pct) : 0f, 1);
                fr.offsetMin = new Vector2(4, 4);
                fr.offsetMax = new Vector2(-3, -4);
                var notch = UI.Img("notch", track.transform, "ui-notch-green");
                notch.type = UnityEngine.UI.Image.Type.Simple;
                notch.rectTransform.anchorMin = notch.rectTransform.anchorMax = new Vector2(Config.PASS, 0.5f);
                notch.rectTransform.sizeDelta = new Vector2(9, 34);
                var passTag = UI.Img("passTag", notch.transform, "ui-pill-dark-trans");
                passTag.raycastTarget = false;
                UI.Place(passTag.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -3), new Vector2(40, 17), new Vector2(0.5f, 1));
                var passLbl = UI.Txt("passLbl", passTag.transform, Mathf.RoundToInt(Config.PASS * 100) + "%", 11, C.Hex("#5BFF7A"), true, TextAnchor.MiddleCenter);
                passLbl.font = UI.bodyBold;
                UI.Stretch(passLbl.rectTransform, 2f, 1f, 2f, 1f);
                int targetInt = UI.PctInt(pct);
                var pctInBar = UI.Txt("pctIn", track.transform, (Save.D.rm ? targetInt : 0) + "%", 16, Color.white, true, TextAnchor.MiddleCenter);
                pctInBar.font = UI.bodyBold;
                var pibSh = pctInBar.gameObject.AddComponent<Shadow>(); pibSh.effectColor = new Color(0.04f, 0.08f, 0.22f, 0.85f); pibSh.effectDistance = new Vector2(0, -1.5f);
                UI.Stretch(pctInBar.rectTransform);

                if (!Save.D.rm)
                {
                    float endPct = Mathf.Clamp01(pct);
                    UI.Run(UI.Tween(0.55f, x =>
                    {
                        if (fr == null || pctInBar == null) return;
                        float cur = endPct * UI.OutCubic(x);
                        fr.anchorMax = new Vector2(cur, 1f);
                        int shown = x >= 0.999f ? targetInt : Mathf.Min(targetInt, UI.PctInt(cur));
                        pctInBar.text = shown + "%";
                    }));
                }

                // Level 1 big navy headline (same 3-level hierarchy as Option B, zero boxes!)
                int goalInt = Mathf.RoundToInt(Config.PASS * 100);
                int shortPct = goalInt - targetInt;
                string mainLine = (shortPct > 0 && shortPct <= 15)
                    ? "Only " + shortPct + "% short of " + goalInt + "%!"
                    : "Reached " + targetInt + "% of " + goalInt + "% goal";
                var mainHead = UI.Txt("shortNote", card.transform, mainLine, 20, C.Hex("#172B56"), true, TextAnchor.MiddleCenter);
                mainHead.font = UI.bodyBold;
                mainHead.resizeTextForBestFit = true; mainHead.resizeTextMinSize = 15; mainHead.resizeTextMaxSize = 20;
                mainHeadLe = mainHead.gameObject.AddComponent<LayoutElement>();
                mainHeadLe.preferredHeight = 26f;
                mainHeadRef = mainHead;
            }

            // U-117c / U-147.3: Step 1 ("Continue?") vs Step 2 ("Try Again") containers
            string[] activeOfferIds = Store.SellableOnly(rescuePackIds != null ? rescuePackIds : new[] { Iap.FailOffer.id });   // U-228
            int rescueSeq0 = Store.RescueDeliverySeq;
            Func<bool> rescueOfferHidden = () =>
            {
                if (Store.RescueDeliverySeq != rescueSeq0) return true;
                if (Store.IsWaiting(Iap.FailOffer.id)) return true;
                for (int i = 0; i < activeOfferIds.Length; i++) if (Store.IsWaiting(activeOfferIds[i])) return true;
                return false;
            };
            bool hasInitialStep1 = !isOops && canRescue && (freeRescue || Save.D.coins >= Economy.RescueCost || CoinPackFor(Economy.RescueCost - Save.D.coins) != null || (levelN >= MockAds.RewardedFromLevel && MockAds.RewardedAvailable()) || (Store.CanSell && activeOfferIds.Length > 0 && !rescueOfferHidden()));
            inStep2 = !hasInitialStep1;

            // Optional U-133 streak keep reminder (shown in Step 1 only while continue is available)
            UnityEngine.UI.Text streakTxt = null;
            if (!string.IsNullOrEmpty(streakLine) && !isOops && canRescue)
            {
                streakTxt = UI.Txt("streakKeep", card.transform, streakLine, 13, C.Hex("#B53B08"), true, TextAnchor.MiddleCenter);
                streakTxt.font = UI.bodyBold;
                streakTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
            }

            // Step 1 container inside card: ONE primary Continue CTA (Play On 900 coins OR Free +3 TNT ad)
            var rbWrap = UI.Node("rescueWrap", card.transform);
            var rbWrapLe = rbWrap.gameObject.AddComponent<LayoutElement>();
            rbWrapLe.preferredHeight = 76f;

            // Separate IAP Special Offer Banner BELOW the card in Step 1 (U-117c + U-132 paged packs + U-120b Style A hero art)
            var offerBanner = UI.Img("offerBanner", loseStage, "ui-card-shop-gold");
            var offerBannerLe = offerBanner.gameObject.AddComponent<LayoutElement>();
            offerBannerLe.preferredHeight = 112f;
            // U-156(4): Dedicated >=44 pt page switcher below offerBanner (2 page dots + arrow, never overlapping price button)
            var offerPager = UI.Node("offerPager", loseStage);
            var offerPagerLe = offerPager.gameObject.AddComponent<LayoutElement>();
            offerPagerLe.preferredHeight = 44f;
            offerPager.gameObject.SetActive(false);
            int offerPage = 0;

            // Step 2 container inside card: Tip + OOPS Net toggle + Booster strip + TRY AGAIN + Skip
            var step2Group = UI.Node("step2Group", card.transform);
            var s2Vlg = step2Group.gameObject.AddComponent<VerticalLayoutGroup>();
            s2Vlg.spacing = 9f;
            s2Vlg.childAlignment = TextAnchor.UpperCenter;
            s2Vlg.childControlWidth = true;
            s2Vlg.childControlHeight = true;
            s2Vlg.childForceExpandWidth = true;
            s2Vlg.childForceExpandHeight = false;

            // U-262(2): turning the continue down while a win streak is on asks ONCE (per card) with the real count; the second
            // tap goes through. No streak (streakN 0), OOPS or no rescue left: straight through as before
            bool streakWarned = false;
            streakGate = go =>
            {
                if (!inStep2 && streakN > 0 && !streakWarned && !isOops && canRescue && r != null)
                {
                    streakWarned = true;
                    StreakWarn(r, streakN, go);
                    return;
                }
                go();
            };
            Action declineStep = () =>
            {
                inStep2 = true;
                step2PlayOn = false;
                lastWalletCoins = Save.D.coins;
                onDecline?.Invoke();
                refreshRescueSlot?.Invoke();
            };

            bool rvRescueBusy = false;
            var shownOfferIds = new HashSet<string>();   // U-147.11: fire offer_show at most once per viewed offer per card open

            refreshRescueSlot = () =>
            {
                if (rbWrap == null || offerBanner == null) return;
                for (int i = rbWrap.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(rbWrap.GetChild(i).gameObject);
                for (int i = offerBanner.transform.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(offerBanner.transform.GetChild(i).gameObject);
                for (int i = offerPager.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(offerPager.GetChild(i).gameObject);

                bool afford = Save.D.coins >= Economy.RescueCost;
                // U-262(1): Play On 900 is always there in Step 1; short of coins, a tap opens the smallest coin pack that covers it
                bool playOnOk = afford || CoinPackFor(Economy.RescueCost - Save.D.coins) != null;
                int addTnt = Economy.RescueTnt(levelN);
                bool showFreeRv = levelN >= MockAds.RewardedFromLevel && MockAds.RewardedAvailable();
                bool showOffer = Store.CanSell && activeOfferIds.Length > 0 && !rescueOfferHidden();
                bool canShowStep1 = !inStep2 && !isOops && canRescue && (freeRescue || playOnOk || showFreeRv || showOffer);
                if (!canShowStep1) inStep2 = true;
                bool showStep2PlayOn = inStep2 && step2PlayOn && !isOops && canRescue && afford;

                rbWrap.gameObject.SetActive(!inStep2 || showStep2PlayOn);
                offerBanner.gameObject.SetActive(!inStep2 && showOffer);
                offerPager.gameObject.SetActive(!inStep2 && showOffer && activeOfferIds.Length > 1);
                if (streakTxt != null) streakTxt.gameObject.SetActive(!inStep2);
                closeXBg.gameObject.SetActive(!inStep2);
                step2Group.gameObject.SetActive(inStep2);
                ribTxt.text = inStep2 ? step2Title : "Continue?";
                if (!isOops)
                {
                    ribTxt.color = inStep2 ? C.Hex("#FFE44D") : Color.white;
                    ribTxt.fontSize = inStep2 ? 32 : 29;
                    ribTxt.rectTransform.localRotation = inStep2 ? Quaternion.Euler(0f, 0f, -1.8f) : Quaternion.identity;
                    // U-268(c): when Step 2 shows the standing-buildings statement, soften "Reached X%..." so the standing line is clearly bolder
                    if (mainHeadRef != null)
                    {
                        bool standSub = inStep2 && !string.IsNullOrEmpty(standLine);
                        mainHeadRef.fontSize = standSub ? 14 : 20;
                        mainHeadRef.resizeTextMinSize = standSub ? 12 : 15;
                        mainHeadRef.resizeTextMaxSize = standSub ? 14 : 20;
                        mainHeadRef.color = standSub ? C.Hex("#5E6D86") : C.Hex("#172B56");
                        if (mainHeadLe != null) mainHeadLe.preferredHeight = standSub ? 20f : 26f;
                    }
                }

                if (inStep2 && !showStep2PlayOn) { lc.rescue = null; return; }

                Action<float, float, string, Color> buildFreeRvBtn = (yTop, width, spriteName, olCol) =>
                {
                    var rvBtn = UI.Btn("rescueRv", rbWrap, spriteName, null, 0, () =>
                    {
                        if (rvRescueBusy) return;
                        rvRescueBusy = true;
                        MockAds.ShowRewarded("lose_tnt", "+" + addTnt + " TNT Free Rescue", ok =>
                        {
                            rvRescueBusy = false;
                            if (r == null) return;
                            if (!ok) { UI.Toast("Finish video for +" + addTnt + " TNT"); return; }
                            if (onRescueAd != null)
                            {
                                if (Hud.I != null) Hud.I.Hide(false);
                                onRescueAd.Invoke();
                            }
                            else if (onRescue != null)
                            {
                                Save.D.coins += Economy.RescueCost;
                                Save.Write();
                                if (Hud.I != null) Hud.I.Hide(false);
                                onRescue.Invoke();
                            }
                        });
                    });
                    UI.Place((RectTransform)rvBtn.transform, new Vector2(0.5f, 1f), new Vector2(0f, yTop), new Vector2(width, 54f), new Vector2(0.5f, 1f));
                    UISheenSweep.Attach(rvBtn.transform, 5f, 38f, 170f);
                    var rvRow = UI.Node("row", rvBtn.transform); UI.Stretch(rvRow, 12f, 5f, 12f, 3f);
                    var rvH = rvRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                    rvH.spacing = 7f; rvH.childAlignment = TextAnchor.MiddleCenter;
                    rvH.childControlWidth = true; rvH.childControlHeight = false;
                    rvH.childForceExpandWidth = false; rvH.childForceExpandHeight = false;
                    var pIc = UI.Img("play", rvRow, "ui-ic-white-play"); pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                    var pLe = pIc.gameObject.AddComponent<LayoutElement>(); pLe.preferredWidth = 18f; pLe.preferredHeight = 18f;
                    var ti2 = UI.Img("ti", rvRow, "ic-tnt"); ti2.type = UnityEngine.UI.Image.Type.Simple; ti2.preserveAspect = true; ti2.raycastTarget = false;
                    var ti2Le = ti2.gameObject.AddComponent<LayoutElement>(); ti2Le.preferredWidth = 26f; ti2Le.preferredHeight = 26f;
                    var rTxt = UI.Txt("t", rvRow, "Free +" + addTnt + " TNT", 19, Color.white, true, TextAnchor.MiddleCenter, olCol, 2.5f); rTxt.font = UI.bodyBold;
                    rTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    rTxt.rectTransform.sizeDelta = new Vector2(144f, 30f);
                };

                // U-262(1): Play On with the coins -> rescue; short of coins -> the smallest coin pack covering the gap (chosen at the tap,
                // the wallet may have changed), then the card refreshes and the same button rescues
                Action playOnTap = () =>
                {
                    if (r == null) return;
                    if (Save.D.coins >= Economy.RescueCost)
                    {
                        if (Hud.I != null) Hud.I.Hide(false);
                        onRescue?.Invoke();
                        return;
                    }
                    var p = CoinPackFor(Economy.RescueCost - Save.D.coins);
                    if (p == null) { refreshRescueSlot?.Invoke(); return; }
                    BuyInline(r, p.id, p.name, "+" + p.coins.ToString("N0") + " Coins (enough for +" + addTnt + " TNT Rescue!)", () =>
                    {
                        if (r == null) return;   // the card is gone: the coins are in the wallet
                        noteWalletChange();
                        UI.Toast("+" + p.coins.ToString("N0") + " Coins added");
                        FlyCoinsDelta(r, loseCardRt ?? top, loseCoinRt, p.coins, addLoseCoins, 6, 0.02f);
                        refreshRescueSlot?.Invoke();
                    });
                };

                // One primary invitation in Step 1: Play On (coins) if affordable, else Free +N TNT (RV), else prompt for Special Offer below
                var prompt = UI.Txt("addPrompt", rbWrap, "Add +" + addTnt + " TNT for this level!", 13, C.Hex("#5E6D86"), true, TextAnchor.MiddleCenter);
                prompt.font = UI.bodyBold;
                UI.Place(prompt.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(280f, 20f), new Vector2(0.5f, 1f));

                // U-146(1) (Khai 22/12): with a rewarded ad ready (Step 1), FREE +N TNT is the primary button and "Play On 900" a small
                // secondary one under it (only when affordable); no ad -> Play On is the primary as before. Step 2's Play On stays coins only.
                bool rvPrimary = showFreeRv && !inStep2;
                if (freeRescue && !inStep2)
                {
                    // U-261 N1: one green "Free +N TNT" button, no ad and no price; the card then works as after any rescue
                    rbWrapLe.preferredHeight = 82f;
                    lc.rescue = null;
                    var frBtn = UI.Btn("rescueFree", rbWrap, "ui-btn-green-rect", null, 0, () =>
                    {
                        if (r == null) return;
                        if (Hud.I != null) Hud.I.Hide(false);
                        onRescueFree.Invoke();
                    });
                    UI.Place((RectTransform)frBtn.transform, new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(288f, 54f), new Vector2(0.5f, 1f));
                    UISheenSweep.Attach(frBtn.transform, 5f, 38f, 170f);
                    var frRow = UI.Node("row", frBtn.transform); UI.Stretch(frRow, 12f, 5f, 12f, 3f);
                    var frH = frRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                    frH.spacing = 7f; frH.childAlignment = TextAnchor.MiddleCenter;
                    frH.childControlWidth = true; frH.childControlHeight = false;
                    frH.childForceExpandWidth = false; frH.childForceExpandHeight = false;
                    var frTi = UI.Img("ti", frRow, "ic-tnt"); frTi.type = UnityEngine.UI.Image.Type.Simple; frTi.preserveAspect = true; frTi.raycastTarget = false;
                    var frTiLe = frTi.gameObject.AddComponent<LayoutElement>(); frTiLe.preferredWidth = 26f; frTiLe.preferredHeight = 26f;
                    var frTxt = UI.Txt("t", frRow, "Free +" + addTnt + " TNT", 19, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#135E24"), 2.5f); frTxt.font = UI.bodyBold;
                    frTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    frTxt.rectTransform.sizeDelta = new Vector2(144f, 30f);
                }
                else if (rvPrimary)
                {
                    rbWrapLe.preferredHeight = playOnOk ? 128f : 82f;
                    buildFreeRvBtn(-24f, 288f, "ui-btn-green-rect", C.Hex("#135E24"));
                    lc.rescue = null;
                    if (playOnOk)
                    {
                        var rb2 = UI.Btn("rescue", rbWrap, "ui-btn-gold-rect", null, 0, () => playOnTap());
                        UI.Place((RectTransform)rb2.transform, new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(220f, 40f), new Vector2(0.5f, 1f));
                        var row2 = UI.Node("row", rb2.transform); UI.Stretch(row2, 10f, 3f, 10f, 3f);
                        var h2 = row2.gameObject.AddComponent<HorizontalLayoutGroup>();
                        h2.spacing = 6f; h2.childAlignment = TextAnchor.MiddleCenter;
                        h2.childControlWidth = true; h2.childControlHeight = false;
                        h2.childForceExpandWidth = false; h2.childForceExpandHeight = false;
                        var s1 = UI.Txt("t1", row2, "Play On", 16, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7A4A06"), 2f); s1.font = UI.bodyBold;
                        s1.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; s1.rectTransform.sizeDelta = new Vector2(70f, 26f);
                        var c2 = UI.Img("c", row2, "ic-coin-gold"); c2.type = UnityEngine.UI.Image.Type.Simple; c2.preserveAspect = true; c2.raycastTarget = false;
                        var c2Le = c2.gameObject.AddComponent<LayoutElement>(); c2Le.preferredWidth = 18f; c2Le.preferredHeight = 18f;
                        var s2 = UI.Txt("t2", row2, Economy.RescueCost.ToString("N0"), 16, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7A4A06"), 2f); s2.font = UI.bodyBold;
                        s2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; s2.rectTransform.sizeDelta = new Vector2(40f, 26f);
                        lc.rescue = afford ? rb2 : null;
                    }
                }
                else if (playOnOk)
                {
                    rbWrapLe.preferredHeight = 82f;
                    var rb = UI.Btn("rescue", rbWrap, "ui-btn-green-rect", null, 0, () => playOnTap());
                    UI.Place((RectTransform)rb.transform, new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(288, 56), new Vector2(0.5f, 1f));
                    UISheenSweep.Attach(rb.transform, 5f, 38f, 170f);

                    var leftG = UI.Node("left", rb.transform);
                    UI.Place(leftG, new Vector2(0, 0.5f), new Vector2(16, 2), new Vector2(150, 36), new Vector2(0, 0.5f));
                    var lhl = leftG.gameObject.AddComponent<HorizontalLayoutGroup>();
                    lhl.spacing = 6f; lhl.childAlignment = TextAnchor.MiddleLeft;
                    lhl.childControlWidth = true; lhl.childControlHeight = false; lhl.childForceExpandWidth = false; lhl.childForceExpandHeight = false;
                    var ti = UI.Img("ti", leftG, "ic-tnt"); ti.type = UnityEngine.UI.Image.Type.Simple; ti.preserveAspect = true; ti.raycastTarget = false;
                    var tiLe = ti.gameObject.AddComponent<LayoutElement>(); tiLe.preferredWidth = 26f; tiLe.preferredHeight = 26f;
                    var t1 = UI.Txt("t1", leftG, "Play On", 20, Color.white, true, TextAnchor.MiddleLeft, C.Hex("#135E24"), 2.6f); t1.font = UI.bodyBold;
                    t1.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; t1.rectTransform.sizeDelta = new Vector2(88, 34);

                    var pricePill = UI.Img("price", rb.transform, "ui-pill-price-amber");
                    pricePill.raycastTarget = false;
                    UI.Place(pricePill.rectTransform, new Vector2(1, 0.5f), new Vector2(-12, 2), new Vector2(88, 34), new Vector2(1, 0.5f));
                    var ph2 = UI.Node("ph", pricePill.transform); UI.Stretch(ph2, 6f, 2f, 6f, 2f);
                    var phl = ph2.gameObject.AddComponent<HorizontalLayoutGroup>();
                    phl.spacing = 5f; phl.childAlignment = TextAnchor.MiddleCenter;
                    phl.childControlWidth = true; phl.childControlHeight = false; phl.childForceExpandWidth = false; phl.childForceExpandHeight = false;
                    var ci = UI.Img("c", ph2, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                    var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 22f; ciLe.preferredHeight = 22f;
                    var t2 = UI.Txt("t2", ph2, Economy.RescueCost.ToString("N0"), 18, Color.white, true, TextAnchor.MiddleCenter); t2.font = UI.bodyBold;
                    t2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; t2.rectTransform.sizeDelta = new Vector2(40, 28);
                    lc.rescue = afford ? rb : null;
                }
                else if (showFreeRv)
                {
                    rbWrapLe.preferredHeight = 82f;
                    buildFreeRvBtn(-24f, 288f, "ui-btn-green-rect", C.Hex("#135E24"));
                    lc.rescue = null;
                }
                else
                {
                    // U-228(7): only the pack below can save the level (short of coins, no ad): a plain "No Thanks" here, not just
                    // the small red X; same as the X (Step 2 = Try Again)
                    rbWrapLe.preferredHeight = 68f;   // U-230: 22 pt "Add +N TNT" prompt at top + 44 pt HIG button below (zero overlap)
                    lc.rescue = null;
                    // the X's own steps (closeXBtn listener) without its second tap sound
                    var noBtn = UI.Btn("rescueNo", rbWrap, null, null, 0, () => streakGate(declineStep));
                    ((UnityEngine.UI.Image)noBtn.targetGraphic).color = new Color(0, 0, 0, 0);
                    UI.Place((RectTransform)noBtn.transform, new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(200f, 44f), new Vector2(0.5f, 1f));
                    var noTxt = UI.Txt("t", noBtn.transform, "No Thanks", 15, C.Hex("#425474"), true); noTxt.font = UI.bodyBold; UI.Stretch(noTxt.rectTransform);
                }

                // Separate illustrated Special Offer IAP Banner below the card (U-117c; supports 1 or 2 paged offers for U-132)
                if (showOffer && !inStep2)
                {
                    offerPage = Mathf.Clamp(offerPage, 0, activeOfferIds.Length - 1);
                    var fo = Iap.Get(activeOfferIds[offerPage]) ?? Iap.FailOffer;
                    bool ballOk = Boosters.Unlocked("wreck");
                    string foItems = Iap.ItemsLine(fo, 40);   // U-173(1): name each item ("+1,500 Coins + 2 Ball + 2 Net"); longer than 3 boosters: "+2 each Booster"
                    string rewSummary = "+" + addTnt + " TNT for this level!" + (foItems.Length > 0 ? " " + foItems : "");
                    string priceStr = Store.Price(fo.id);
                    if (shownOfferIds.Add(fo.id))
                    {
                        Economy.TrackOfferView(fo.id, "lose", levelN);
                        if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", fo.id }, { "trigger", "lose" }, { "level", levelN }, { "slot", LevelData.SlotAt(levelN) }, { "pct", pct } });
                    }

                    var bIn = UI.Node("bIn", offerBanner.transform); UI.Stretch(bIn, 8f, 8f, 8f, 8f);   // U-230: keeps 144 pt info width beside 92 pt price button
                    // U-144 / U-156(1): Draw only the items this rescue pack actually grants (RescuePack: TNT+Coins+Ball; RescueMega since U-173: TNT + Coins + unlocked boosters, drawn as TNT + coins)
                    var artTile = UI.Img("art", bIn, "ui-tile-gold"); artTile.raycastTarget = false;
                    UI.Place(artTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(76, 76), new Vector2(0, 0.5f));
                    var aGlow = UI.Img("gl", artTile.transform, "fx-sunburst-rays", new Color(1f, 0.90f, 0.44f, 0.65f));
                    aGlow.type = UnityEngine.UI.Image.Type.Simple; aGlow.preserveAspect = true; aGlow.raycastTarget = false;
                    UI.Place(aGlow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(98f, 98f));
                    if (fo.coins > 0 && (fo.ball == 0 || ballOk) && fo.boosterEach == 0)
                    {
                        var aHero = UI.Img("hero", artTile.transform, "offer-rescue-hero");
                        aHero.type = UnityEngine.UI.Image.Type.Simple; aHero.preserveAspect = true; aHero.raycastTarget = false;
                        UI.Place(aHero.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(74f, 74f));
                        var aFloat = aHero.gameObject.AddComponent<UIIdleFloat>(); aFloat.amplitude = 2.4f; aFloat.period = 2.8f;
                    }
                    else
                    {
                        var heroGroup = UI.Node("hero", artTile.transform);
                        UI.Place(heroGroup, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(74f, 74f));
                        var aFloat = heroGroup.gameObject.AddComponent<UIIdleFloat>(); aFloat.amplitude = 2.4f; aFloat.period = 2.8f;
                        if (fo.coins > 0)
                        {
                            var tIc = UI.Img("tnt", heroGroup, "ic-tnt"); tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
                            UI.Place(tIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-15f, 2f), new Vector2(46f, 46f));
                            var cIc = UI.Img("c", heroGroup, "ic-coin-stack"); cIc.type = UnityEngine.UI.Image.Type.Simple; cIc.preserveAspect = true; cIc.raycastTarget = false;
                            UI.Place(cIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(15f, -6f), new Vector2(44f, 44f));
                        }
                        else
                        {
                            var openRescueIcons = new List<string>();
                            if (fo.boosterEach > 0)
                                foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) openRescueIcons.Add(b.icon);
                            if (openRescueIcons.Count == 0)
                            {
                                var tIc = UI.Img("tnt", heroGroup, "ic-tnt"); tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
                                UI.Place(tIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(54f, 54f));
                            }
                            else if (openRescueIcons.Count == 1)
                            {
                                var tIc = UI.Img("tnt", heroGroup, "ic-tnt"); tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
                                UI.Place(tIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-16f, -2f), new Vector2(46f, 46f));
                                var b0 = UI.Img("b0", heroGroup, openRescueIcons[0]); b0.type = UnityEngine.UI.Image.Type.Simple; b0.preserveAspect = true; b0.raycastTarget = false;
                                UI.Place(b0.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(16f, 4f), new Vector2(44f, 44f));
                            }
                            else if (openRescueIcons.Count == 2)
                            {
                                var tIc = UI.Img("tnt", heroGroup, "ic-tnt"); tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
                                UI.Place(tIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-17f, -6f), new Vector2(42f, 42f));
                                var b0 = UI.Img("b0", heroGroup, openRescueIcons[0]); b0.type = UnityEngine.UI.Image.Type.Simple; b0.preserveAspect = true; b0.raycastTarget = false;
                                UI.Place(b0.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(17f, -12f), new Vector2(34f, 34f));
                                var b1 = UI.Img("b1", heroGroup, openRescueIcons[1]); b1.type = UnityEngine.UI.Image.Type.Simple; b1.preserveAspect = true; b1.raycastTarget = false;
                                UI.Place(b1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(10f, 16f), new Vector2(36f, 36f));
                            }
                            else
                            {
                                var tIc = UI.Img("tnt", heroGroup, "ic-tnt"); tIc.type = UnityEngine.UI.Image.Type.Simple; tIc.preserveAspect = true; tIc.raycastTarget = false;
                                UI.Place(tIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-17f, -12f), new Vector2(40f, 40f));
                                var b0 = UI.Img("b0", heroGroup, openRescueIcons[0]); b0.type = UnityEngine.UI.Image.Type.Simple; b0.preserveAspect = true; b0.raycastTarget = false;
                                UI.Place(b0.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(17f, -13f), new Vector2(32f, 32f));
                                var b1 = UI.Img("b1", heroGroup, openRescueIcons[1]); b1.type = UnityEngine.UI.Image.Type.Simple; b1.preserveAspect = true; b1.raycastTarget = false;
                                UI.Place(b1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-15f, 16f), new Vector2(32f, 32f));
                                var b2 = UI.Img("b2", heroGroup, openRescueIcons[2]); b2.type = UnityEngine.UI.Image.Type.Simple; b2.preserveAspect = true; b2.raycastTarget = false;
                                UI.Place(b2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(15f, 16f), new Vector2(34f, 34f));
                            }
                        }
                    }

                    var info = UI.Node("info", bIn); UI.Stretch(info, 82f, 2f, 96f, 2f);   // U-230: restores 144 pt info width beside 92 pt price button
                    var iVlg = info.gameObject.AddComponent<VerticalLayoutGroup>();
                    iVlg.spacing = 2f; iVlg.childAlignment = TextAnchor.MiddleLeft;
                    iVlg.childControlWidth = true; iVlg.childControlHeight = true;
                    iVlg.childForceExpandWidth = true; iVlg.childForceExpandHeight = false;
                    var foHead = UI.Txt("h", info, fo.name + " · +" + addTnt + " TNT", 14, C.Ink, true, TextAnchor.MiddleLeft);
                    foHead.font = UI.bodyBold; foHead.resizeTextForBestFit = true; foHead.resizeTextMinSize = 11; foHead.resizeTextMaxSize = 14;
                    foHead.verticalOverflow = VerticalWrapMode.Truncate;
                    foHead.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                    // coins and boosters on two lines of their own, so the wrap never splits an item ("+ 2 / Net")
                    string subLine = foItems; int coinsEnd = foItems.IndexOf(" Coins + ");
                    if (coinsEnd > 0) subLine = foItems.Substring(0, coinsEnd + 6) + "\n+" + foItems.Substring(coinsEnd + 9);
                    bool twoLines = subLine.IndexOf('\n') >= 0;
                    var foSub = UI.Txt("s", info, string.IsNullOrEmpty(subLine) ? "For this level!" : subLine, 12, C.Hex("#9B4B04"), true, TextAnchor.MiddleLeft);
                    foSub.font = UI.bodyBold; foSub.resizeTextForBestFit = true; foSub.resizeTextMinSize = 10; foSub.resizeTextMaxSize = 12;
                    if (twoLines) foSub.lineSpacing = 0.9f;
                    foSub.gameObject.AddComponent<LayoutElement>().preferredHeight = twoLines ? 30f : 16f;
                    var foScope = UI.Txt("sc", info, "Keep playing this level!", 11, C.Hex("#4A5D82"), true, TextAnchor.MiddleLeft);
                    foScope.font = UI.bodyBold; foScope.gameObject.AddComponent<LayoutElement>().preferredHeight = 14f;

                    var foBtn = UI.Btn("rescueOffer", bIn, "ui-btn-green-rect", null, 0, () =>
                    {
                        BuyInline(r, fo.id, fo.name, rewSummary, () =>
                        {
                            if (r == null) return;
                            if (Hud.I != null) Hud.I.Hide(false);
                            onRescue?.Invoke();
                        });
                    });
                    UI.Place((RectTransform)foBtn.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(92, 44), new Vector2(1, 0.5f));   // U-230: +8 pt for long localized prices
                    var pTxt = UI.Txt("pt", foBtn.transform, priceStr, 15, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#135E24"), 2.2f);
                    pTxt.font = UI.bodyBold; UI.Stretch(pTxt.rectTransform, 4f, 4f, 4f, 2f); Screens.FitPrice(pTxt);
                    if (lc.rescue == null) lc.rescue = foBtn;

                    // U-156(4): 2 page dots + right arrow in a >=44 pt touch target centered below offerBanner (never overlaps price button)
                    if (activeOfferIds.Length > 1)
                    {
                        var sw = UI.Btn("nextOffer", offerPager, null, null, 0, () =>
                        {
                            AudioMan.I.Sfx("tap", 0.5f);
                            offerPage = (offerPage + 1) % activeOfferIds.Length;
                            refreshRescueSlot?.Invoke();
                        });
                        if (sw.targetGraphic is UnityEngine.UI.Image swHit) swHit.color = new Color(0f, 0f, 0f, 0f);
                        UI.Place((RectTransform)sw.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(124f, 44f));

                        var pill = UI.Img("pill", sw.transform, "ui-pill-hud-dark");
                        pill.raycastTarget = false;
                        UI.Place(pill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(92f, 28f));
                        var rowP = UI.Node("row", pill.transform); UI.Stretch(rowP, 12f, 2f, 10f, 2f);
                        var hP = rowP.gameObject.AddComponent<HorizontalLayoutGroup>();
                        hP.spacing = 8f; hP.childAlignment = TextAnchor.MiddleCenter;
                        hP.childControlWidth = true; hP.childControlHeight = false;
                        hP.childForceExpandWidth = false; hP.childForceExpandHeight = false;
                        var dotSp = GetPagerDotSprite();
                        for (int pi = 0; pi < activeOfferIds.Length; pi++)
                        {
                            bool act = pi == offerPage;
                            var dImg = UI.Img("dot" + pi, rowP, null, act ? C.Hex("#FFD84D") : new Color(1f, 1f, 1f, 0.42f));
                            dImg.sprite = dotSp; dImg.type = UnityEngine.UI.Image.Type.Simple; dImg.preserveAspect = true; dImg.raycastTarget = false;
                            float dSz = act ? 9f : 7f;
                            var dLe = dImg.gameObject.AddComponent<LayoutElement>(); dLe.preferredWidth = dSz; dLe.preferredHeight = dSz;
                        }
                        var arr = UI.Img("arr", rowP, "ui-ic-white-chevron", Color.white);
                        arr.type = UnityEngine.UI.Image.Type.Simple; arr.preserveAspect = true; arr.raycastTarget = false;
                        var aLe = arr.gameObject.AddComponent<LayoutElement>(); aLe.preferredWidth = 13f; aLe.preferredHeight = 13f;
                    }
                }
            };

            closeXBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap", 0.6f);
                streakGate(declineStep);
            });

            // U-195: Plain everyday player language on Lose coaching tips (no structural jargon like "piers")
            // U-256 / U-268(c): a building still mostly standing -> bold headline above Try Again (Hold to See marks each standing building)
            if (!isOops && (!string.IsNullOrEmpty(standLine) || !string.IsNullOrEmpty(ftip)))
            {
                bool isStandMsg = !string.IsNullOrEmpty(standLine);
                string plainTip = isStandMsg ? standLine : PlainLoseTip(ftip);
                var tipWrap = UI.Node("tipBox", step2Group);
                var tipHlg = tipWrap.gameObject.AddComponent<HorizontalLayoutGroup>();
                tipHlg.padding = new RectOffset(8, 8, 0, 2);
                tipHlg.childAlignment = TextAnchor.MiddleCenter;
                tipHlg.childControlWidth = true; tipHlg.childControlHeight = true;
                tipHlg.childForceExpandWidth = true; tipHlg.childForceExpandHeight = false;
                var tip = UI.Txt("tip", tipWrap, plainTip, isStandMsg ? 20 : 13, isStandMsg ? C.Hex("#172B56") : C.Hex("#5E6D86"), true, TextAnchor.MiddleCenter);
                tip.font = UI.bodyBold;
                if (isStandMsg) { tip.resizeTextForBestFit = true; tip.resizeTextMinSize = 15; tip.resizeTextMaxSize = 20; }
                tip.horizontalOverflow = HorizontalWrapMode.Wrap;
                tip.verticalOverflow = VerticalWrapMode.Overflow;
                tip.lineSpacing = 1.12f;
                var tipLe = tip.gameObject.AddComponent<LayoutElement>();
                tipLe.minHeight = isStandMsg ? 26f : 20f;
            }

            // U-139 Option B: Dedicated glossy teal "Use Safety Net" button (replaces old pre-checked checkbox & Boosters strip on OOPS L19+)
            // U-271: with none left the same slot says "Get Safety Net" and opens the Net's GetMore card; bought -> rebuilt as "Use"
            if (showOopsNetSlot)
            {
                var netWrap = UI.Node("oopsNetWrap", step2Group);
                netWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 60f;
                Action buildNet = null;
                buildNet = () =>
                {
                    if (netWrap == null) return;
                    for (int ni = netWrap.childCount - 1; ni >= 0; ni--) UnityEngine.Object.Destroy(netWrap.GetChild(ni).gameObject);
                    bool have = Boosters.Stock("net") > 0;
                    if (oopsTipRef != null) oopsTipRef.text = have ? "Raise the Safety Net\nbefore you blast." : "Tip it away from\nthe blue building.";
                    string tealSp = UI.S("ui-btn-teal-rect") != null ? "ui-btn-teal-rect" : "ui-btn-green-rect";
                    var netBtn = UI.Btn(have ? "oopsNetBtn" : "oopsGetNetBtn", netWrap, tealSp, null, 0, () =>
                    {
                        if (!have)
                        {
                            AudioMan.I.Sfx("tap", 0.6f);
                            var nd = Boosters.Get("net");
                            if (nd != null) GetMore(nd, () =>
                            {
                                if (r == null) return;
                                // the card's own wallet pill showed the coins from before the buy
                                noteWalletChange();
                                loseShownCoins = Save.D.coins;
                                if (loseCoinTxt != null) loseCoinTxt.text = loseShownCoins.ToString("N0");
                                buildNet();
                            });
                            return;
                        }
                        if (onRetryNet != null) onRetryNet.Invoke();
                        else onRetry?.Invoke();
                    });
                    UI.Place((RectTransform)netBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(292f, 58f));
                    UISheenSweep.Attach(netBtn.transform, 5f, 38f, 170f);

                    var netIc = UI.Img("ic", netBtn.transform, "ic-net");
                    netIc.type = UnityEngine.UI.Image.Type.Simple; netIc.preserveAspect = true; netIc.raycastTarget = false;
                    UI.Place(netIc.rectTransform, new Vector2(0f, 0.5f), new Vector2(14f, 1f), new Vector2(38f, 38f), new Vector2(0f, 0.5f));

                    var nCopy = UI.Node("copy", netBtn.transform);
                    UI.Stretch(nCopy, 54f, 6f, 12f, 5f);
                    var nVlg = nCopy.gameObject.AddComponent<VerticalLayoutGroup>();
                    nVlg.spacing = 1f; nVlg.childAlignment = TextAnchor.MiddleCenter;
                    nVlg.childControlWidth = true; nVlg.childControlHeight = true;
                    nVlg.childForceExpandWidth = true; nVlg.childForceExpandHeight = false;

                    var nTitle = UI.Txt("t", nCopy, have ? "Use Safety Net" : "Get Safety Net", 18, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#075259"), 2.6f);
                    nTitle.font = UI.bodyBold;
                    nTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 25f;

                    var nSub = UI.Txt("sub", nCopy, have ? "Protects the blue building · " + Boosters.Stock("net") + " owned" : "Protects the blue building · none left", 10, C.Hex("#E6FFFC"), true, TextAnchor.MiddleCenter);
                    nSub.font = UI.bodyBold;
                    nSub.resizeTextForBestFit = true; nSub.resizeTextMinSize = 9; nSub.resizeTextMaxSize = 11;
                    nSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 15f;
                };
                buildNet();
            }

            var retryWrap = UI.Node("retryWrap", step2Group);
            retryWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 58f;
            var retry = UI.Btn("retry", retryWrap, "ui-btn-green-rect", "Try Again", 23, () =>
            {
                onRetry?.Invoke();
            }, Color.white, C.Hex("#135E24"));
            var retryT = retry.GetComponentInChildren<UnityEngine.UI.Text>();
            if (retryT != null) { retryT.font = UI.bodyBold; UI.Stretch(retryT.rectTransform, 10f, 9f, 10f, 4f); }
            UI.Place((RectTransform)retry.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(292, 56));
            UISheenSweep.Attach(retry.transform, 5f, 38f, 170f);

            // U-139 Option B / U-227: Clean "Back to Home" text link (+ optional "Next Level ›") with >= 44pt iOS tap height & readable contrast
            var footRow = UI.Node("footLinks", step2Group);
            footRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
            var fHlg = footRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 20f; fHlg.childAlignment = TextAnchor.MiddleCenter;
            fHlg.childControlWidth = false; fHlg.childControlHeight = false;
            fHlg.childForceExpandWidth = false; fHlg.childForceExpandHeight = false;

            var bh = UI.Btn("backHome", footRow, null, null, 0, () => { AudioMan.I.Sfx("tap", 0.5f); onHome?.Invoke(); });
            ((UnityEngine.UI.Image)bh.targetGraphic).color = new Color(0, 0, 0, 0);
            ((RectTransform)bh.transform).sizeDelta = new Vector2(148f, 44f);
            var bht = UI.Txt("t", bh.transform, "Back to Home", 14, C.Hex("#4A5B7A"), true, TextAnchor.MiddleCenter);
            bht.font = UI.bodyBold; UI.Stretch(bht.rectTransform);

            if (replayBeaten)
            {
                // U-195 / U-227: Clear action label "Next Level ›" with >= 44pt iOS tap height
                var sk = UI.Btn("skip", footRow, null, null, 0, onSkip);
                ((UnityEngine.UI.Image)sk.targetGraphic).color = new Color(0, 0, 0, 0);
                ((RectTransform)sk.transform).sizeDelta = new Vector2(130f, 44f);
                var st = UI.Txt("t", sk.transform, "Next Level ›", 14, C.Hex("#4A5B7A"), true, TextAnchor.MiddleCenter); st.font = UI.bodyBold;
                UI.Stretch(st.rectTransform);
            }

            refreshRescueSlot();

            // Sleek translucent dark-navy "HOLD TO SEE" pill optically centered via ContentSizeFitter!
            var hold = UI.Img("hold", col, "ui-pill-dark-trans");
            UI.Place(hold.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(196, 42), new Vector2(0.5f, 0));
            var hh = UI.Node("h", hold.transform); UI.Stretch(hh, 14f, 2f, 14f, 2f);
            var hhl = hh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hhl.spacing = 8f; hhl.childAlignment = TextAnchor.MiddleCenter;
            hhl.childControlWidth = true; hhl.childControlHeight = false; hhl.childForceExpandWidth = false; hhl.childForceExpandHeight = false;
            var eyeIc = UI.Img("eye", hh, "ui-ic-white-eye"); eyeIc.type = UnityEngine.UI.Image.Type.Simple; eyeIc.preserveAspect = true; eyeIc.raycastTarget = false;
            var eyeLe = eyeIc.gameObject.AddComponent<LayoutElement>(); eyeLe.preferredWidth = 20f; eyeLe.preferredHeight = 20f;
            var ht = UI.Txt("t", hh, "Hold to See", 14, Color.white, true, TextAnchor.MiddleCenter); ht.font = UI.bodyBold;
            ht.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; ht.rectTransform.sizeDelta = new Vector2(110, 26);
            var hs = hold.gameObject.AddComponent<HoldToSee>();
            hs.card = loseStage.gameObject;
            hs.dim = dim;
            hs.label = ht;
            if (!isOops) { hs.onDown = onSeeDown; hs.onUp = onSeeUp; }
            hs.held = isOops
                ? "Keep Blue Building safe!"
                : UI.PctInt(pct) + "% · Goal " + Mathf.RoundToInt(Config.PASS * 100) + "%";

            // U-131c batch 3: elastic OutBack pop-in using shared Motion.PopIn (instant under Reduce Motion)
            if (!Save.D.rm)
                UI.Run(UI.Tween(Motion.PopIn, x => { if (loseStage != null) loseStage.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, Motion.OutBack(x)); }));
            else if (loseStage != null) loseStage.localScale = Vector3.one;
            AudioMan.I.Sting("lose"); Services.Haptics.Play(isOops ? "lose_rule" : "lose");   // U-109: web result (collateral -> lose_rule)
            return lc;
        }

        // U-195: Replace technical architectural jargon ("piers") in level coaching tips with everyday player words (visual-only)
        public static string PlainLoseTip(string ftip)
        {
            if (string.IsNullOrEmpty(ftip)) return ftip;
            if (ftip == "Turn the camera. Some piers are thinner.")
                return "Spin the view — some legs are thinner.";
            if (ftip == "Stone piers need two BLASTs. Hit the same side again.")
                return "Stone legs need two BLASTs. Hit the same side again.";
            if (ftip == "Shed first. Then the piers.")
                return "Shed first. Then the legs.";
            string s = System.Text.RegularExpressions.Regex.Replace(ftip, @"\bpiers\b", "legs");
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\bPiers\b", "Legs");
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\bpier\b", "leg");
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\bPier\b", "Leg");
            return s;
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

            var rib = Screens.Ribbon(p.transform, "Paused", Vector2.zero, 222f, 66f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 4f);

            var closeBg = UI.Img("closeX", p.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(44, 44), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); onResume?.Invoke(); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            Screens.ToggleRowLayout(p.transform, "Sound", () => !Save.D.mute, v => Save.D.mute = !v, "ui-ic-white-sound");
            Screens.ToggleRowLayout(p.transform, "Music", () => Save.D.music, v => Save.D.music = v, "ui-ic-white-music");
            if (Application.isMobilePlatform)
                Screens.ToggleRowLayout(p.transform, "Vibration", () => Save.D.vib, v => { Save.D.vib = v; if (v) Services.Haptics.Play("toggle_on"); else Services.Haptics.Cancel(null); }, "ui-ic-white-motion");   // U-109
            Screens.ToggleRowLayout(p.transform, "Reduce Motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, "ui-ic-white-motion");

            var sp = UI.Node("spacer", p.transform);
            sp.gameObject.AddComponent<LayoutElement>().preferredHeight = 6f;

            var pair = UI.Node("pair", p.transform);
            pair.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var ph = pair.gameObject.AddComponent<HorizontalLayoutGroup>();
            ph.spacing = 12f; ph.childControlWidth = true; ph.childControlHeight = true; ph.childForceExpandWidth = true; ph.childForceExpandHeight = true;
            var rBtn = UI.Btn("restart", pair, "ui-pill-ice", "Restart", 18, onRestart, C.Ink, Color.clear);
            if (rBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text rt2) rt2.font = UI.bodyBold;
            var hBtn = UI.Btn("home", pair, "ui-pill-ice", "Home", 18, onHome, C.Ink, Color.clear);
            if (hBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ht2) ht2.font = UI.bodyBold;

            var rsmWrap = UI.Node("resumeWrap", p.transform);
            rsmWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 66f;
            var rsm = UI.Btn("resume", rsmWrap, "ui-btn-green-rect", "Resume", 26, onResume, Color.white, C.Hex("#135E24"));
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
            // U-136(7): Unlock cards share the exact same icon as booster buttons
            if (k.Contains("wreck") || k.Contains("ball")) return "ic-ball";
            if (k.Contains("net") || k.Contains("safety")) return "ic-net";
            if (k.Contains("sky") || k.Contains("strike")) return "ic-sky";
            return "ic-boosts";
        }

        static string NewCardFallbackLine(string name)
        {
            string k = (name ?? "").ToLowerInvariant();
            if (k.Contains("brick")) return null;   // U-77a (Khai 18/12): no gameplay hint on New: Brick card
            if (k.Contains("blue") || k.Contains("keep")) return "Keep it standing!";
            if (k.Contains("concrete")) return null;   // U-77c: drop outdated hint
            if (k.Contains("barrel")) return null;     // U-43 L25 (Khai no-spoiler rule)
            if (k.Contains("steel")) return "Extra tough!";
            return "Tap to place TNT";
        }

        public static IEnumerator NewCard(string name, string line)
        {
            bool done = false;
            var r = UI.Full("newcard", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.56f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            // U-131c batch 3: celebratory side-edge confetti behind Unlock card
            var unlockBackFx = UI.Full("unlockBackFx", col);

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

            var rib = Screens.Ribbon(card.transform, "New: " + (name ?? ""), Vector2.zero, 316f, 82f);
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
            var ok = UI.Btn("ok", okWrap, "ui-btn-green-rect", "Got It", 24, () => done = true, Color.white, C.Hex("#114D16"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT) { okT.font = UI.bodyBold; UI.Stretch(okT.rectTransform, 10f, 9f, 10f, 4f); }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(230, 58));

            AudioMan.I.Sting("new");
            // U-131c batch 1: elastic bounce-in using shared Motion.PopIn (0.28 s) & Motion.OutBack
            if (!Save.D.rm)
                yield return UI.Tween(Motion.PopIn, x => { if (card != null) card.transform.localScale = Vector3.one * Mathf.Lerp(0.80f, 1.0f, Motion.OutBack(x)); });
            else if (card != null) card.transform.localScale = Vector3.one;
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
            // U-131c batch 3: celebratory side-edge confetti behind Unlock card
            var unlockBackFx = UI.Full("unlockBackFx", col);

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

            var rib = Screens.Ribbon(card.transform, "New Booster!", Vector2.zero, 316f, 82f);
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

            // U-156(6): Unlock card uses the exact same booster icon as HUD/PreLevel/Shop buttons
            var art = UI.Img("art", artWrap, b.icon);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(138, 138));
            var artFloat = art.gameObject.AddComponent<UIIdleFloat>(); artFloat.amplitude = 3.5f; artFloat.period = 2.6f;

            var un = UI.Txt("u", card.transform, b.name, 28, C.Hex("#FFD12E"), true, TextAnchor.MiddleCenter, C.Hex("#6E3A00"), 3.4f);
            un.font = UI.bodyBold;
            un.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            var linePill = UI.Img("lineBox", card.transform, "ui-pill-ice");
            linePill.gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;
            string bLine = UI.BoosterLine(b);
            var line = UI.Txt("l", linePill.transform, bLine, 15, C.Ink, true, TextAnchor.MiddleCenter);
            line.font = UI.bodyBold;
            line.resizeTextForBestFit = true; line.resizeTextMinSize = 12; line.resizeTextMaxSize = 15;
            UI.Stretch(line.rectTransform, 12f, 4f, 12f, 4f);

            var okWrap = UI.Node("okWrap", card.transform);
            okWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
            var ok = UI.Btn("claim", okWrap, "ui-btn-green-rect", "Claim ×" + Boosters.INTRO_FREE, 24, () => done = true, Color.white, C.Hex("#114D16"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT) { okT.font = UI.bodyBold; UI.Stretch(okT.rectTransform, 10f, 9f, 10f, 4f); }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 58));
            UISheenSweep.Attach(ok.transform, 5f, 38f, 160f);

            AudioMan.I.Sting("unlock"); Services.Haptics.Play("unlock_card");
            if (!Save.D.rm) SpawnLayeredConfetti(unlockBackFx, 28, Confetti);
            // U-131c batch 1: elastic bounce-in using shared Motion.PopIn (0.28 s) & Motion.OutBack
            if (!Save.D.rm)
                yield return UI.Tween(Motion.PopIn, x => { if (card != null) card.transform.localScale = Vector3.one * Mathf.Lerp(0.80f, 1.0f, Motion.OutBack(x)); });
            else if (card != null) card.transform.localScale = Vector3.one;
            while (!done) yield return null;
            Boosters.Add(b.key, Boosters.INTRO_FREE); SaveData.Set(Save.D.bseen, b.key, 1); Save.D.Intro(b.key).c = 1; Save.Write();
            yield return UI.Tween(0.3f, x => { if (card != null) card.transform.localScale = Vector3.one * (1 - x); });
            UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        // ---------------------------------------------------------------- booster "Get more" (v4 unified modal, U-73)
        public static void GetMore(BoosterDef b, Action bought)
        {
            if (!Boosters.Unlocked(b.key)) { UI.Toast("Unlocks at Lv." + b.unlockAt); return; }   // U-129a
            var r = UI.Full("getmore", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.56f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            // U-131c batch 3: celebratory side-edge confetti behind Unlock card
            var unlockBackFx = UI.Full("unlockBackFx", col);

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

            var rib = Screens.Ribbon(card.transform, b.name, Vector2.zero, 286f, 76f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var closeBg = UI.Img("closeX", card.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(44, 44), new Vector2(1, 1));   // U-230: Apple HIG >= 44 pt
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

            // U-144(7) / U-251(3): 1-line booster utility description directly below the icon in Get More popup
            string bDesc = UI.BoosterLine(b);
            if (!string.IsNullOrEmpty(bDesc))
            {
                var descPill = UI.Img("descPill", card.transform, "ui-pill-ice");
                descPill.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
                var descT = UI.Txt("t", descPill.transform, bDesc, 13, C.Ink, true, TextAnchor.MiddleCenter);
                descT.font = UI.bodyBold;
                descT.resizeTextForBestFit = true; descT.resizeTextMinSize = 11; descT.resizeTextMaxSize = 13;
                UI.Stretch(descT.rectTransform, 10f, 2f, 10f, 2f);
            }

            bool afford = Save.D.coins >= b.packCost;
            var buyWrap = UI.Node("buyWrap", card.transform);
            buyWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = afford ? 62f : 78f;
            // U-145 / U-196 / U-227 (UX v13 #3): Unified blue coin-purchase button family (vibrant blue when affordable, muted slate-blue + "Need N" when short; matches Shop)
            var buy = UI.Btn("buy", buyWrap, afford ? "ui-sq-blue" : "ui-btn-teal-rect", null, 0, () =>
            {
                if (Save.D.coins < b.packCost)
                {
                    AudioMan.I.Sfx("tap", 0.6f);
                    CoinShortage(b.packCost, b.name, () =>
                    {
                        if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                        GetMore(b, bought);
                    });
                    return;
                }
                Save.D.coins -= b.packCost; Boosters.Add(b.key, b.packN);
                Economy.TrackCoins(-b.packCost, "getmore_" + b.key);
                UI.Toast("+" + b.packN + " " + b.name + "!"); UnityEngine.Object.Destroy(r.gameObject); bought?.Invoke();
            });
            UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 0.5f), afford ? Vector2.zero : new Vector2(0f, 8f), new Vector2(226, 56));
            if (!afford && buy.targetGraphic is UnityEngine.UI.Image buyBg)
                buyBg.color = new Color(0.58f, 0.60f, 0.82f, 1f);

            var bh = UI.Node("content", buy.transform);
            UI.Stretch(bh, 12f, 8f, 12f, 4f);
            var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f; hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
            var ci = UI.Img("c", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 28f; ciLe.preferredHeight = 28f;
            var ct = UI.Txt("cost", bh, b.packCost.ToString("N0"), 24, Color.white, true, TextAnchor.MiddleCenter, afford ? C.Hex("#0E3268") : C.Hex("#1E3148"), 2.8f);
            ct.font = UI.bodyBold;
            ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; ct.rectTransform.sizeDelta = new Vector2(72, 34);
            buy.interactable = true;
            if (!afford)
            {
                int needCoins = Mathf.Max(1, b.packCost - Save.D.coins);
                var needT = UI.Txt("need", buyWrap, "Need " + needCoins.ToString("N0") + " more coins", 12, C.Hex("#475A77"), true, TextAnchor.MiddleCenter);
                needT.font = UI.bodyBold;
                UI.Place(needT.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 1f), new Vector2(226f, 16f), new Vector2(0.5f, 0f));
            }

            // U-96f / U-102 Step (4): Rewarded +1 Free Booster (capped 1 / level / booster type; stays available even with No Ads!)
            if (MockAds.RewardedAvailable())
            {
                bool canFree = MockAds.CanClaimFreeBooster(b.key);
                var rvWrap = UI.Node("rvFreeWrap", card.transform);
                rvWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = canFree ? 52f : 28f;
                if (canFree)
                {
                    bool rvBstBusy = false;
                    var rvBtn = UI.Btn("rvFree", rvWrap, "ui-btn-gold-rect", null, 0, () =>
                    {
                        if (rvBstBusy) return;
                        rvBstBusy = true;
                        MockAds.ShowRewarded("booster_free_" + b.key, "+1 " + b.name + " (Free Ad Reward)", ok =>
                        {
                            rvBstBusy = false;
                            if (!ok) { UI.Toast("Finish video for +1 " + b.name); return; }
                            MockAds.MarkFreeBoosterClaimed(b.key);
                            Boosters.Add(b.key, 1); Save.Write();
                            AudioMan.I.Sfx("coin", 0.8f);
                            UI.Toast("+1 " + b.name + "!");
                            if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                            bought?.Invoke();
                        });
                    });
                    UI.Place((RectTransform)rvBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(226, 48));
                    var rvh = UI.Node("content", rvBtn.transform); UI.Stretch(rvh, 12f, 6f, 12f, 4f);
                    var rvl = rvh.gameObject.AddComponent<HorizontalLayoutGroup>();
                    rvl.spacing = 7f; rvl.childAlignment = TextAnchor.MiddleCenter;
                    rvl.childControlWidth = true; rvl.childControlHeight = false;
                    rvl.childForceExpandWidth = false; rvl.childForceExpandHeight = false;
                    var rpi = UI.Img("play", rvh, "ui-ic-white-play"); rpi.type = UnityEngine.UI.Image.Type.Simple; rpi.preserveAspect = true; rpi.raycastTarget = false;
                    var rpiLe = rpi.gameObject.AddComponent<LayoutElement>(); rpiLe.preferredWidth = 18f; rpiLe.preferredHeight = 18f;
                    var rvt = UI.Txt("lbl", rvh, "Free +1", 20, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#7D3B02"), 2.6f);
                    rvt.font = UI.bodyBold;
                    rvt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    rvt.rectTransform.sizeDelta = new Vector2(88, 30);
                }
                else
                {
                    var usedPill = UI.Img("rvUsed", rvWrap, "ui-pill-ice");
                    UI.Place(usedPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(226, 26));
                    UI.FitSlice(usedPill);
                    var ut = UI.Txt("t", usedPill.transform, "Used for this level", 12, C.Hex("#526485"), true, TextAnchor.MiddleCenter);
                    ut.font = UI.bodyBold; UI.Stretch(ut.rectTransform, 8f, 2f, 8f, 2f);
                }
            }

            var close = UI.Btn("close", card.transform, null, null, 0, () => UnityEngine.Object.Destroy(r.gameObject));
            ((UnityEngine.UI.Image)close.targetGraphic).color = new Color(0, 0, 0, 0);
            close.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
            var ct2 = UI.Txt("t", close.transform, "Not Now", 15, C.Hex("#425474"), true); ct2.font = UI.bodyBold; UI.Stretch(ct2.rectTransform);
        }

        // U-262(2): "Lose your N-win streak?" over the lose card. Keep It closes it (the card stays on Continue); Give Up runs go
        static void StreakWarn(RectTransform host, int n, Action go)
        {
            var r = UI.Full("streakWarn", host); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.04f, 0.07f, 0.16f, 0.62f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            UI.Panel("p", col, "ui-panel-clean", new Vector2(320, 236), 1.0f, out var inner, 24f, 22f, 20f);
            var t1 = UI.Txt("t1", inner, "Lose your " + n + "-win streak?", 22, C.Ink, true, TextAnchor.MiddleCenter);
            t1.font = UI.bodyBold; t1.resizeTextForBestFit = true; t1.resizeTextMinSize = 17; t1.resizeTextMaxSize = 22;
            UI.Place(t1.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(272, 34), new Vector2(0.5f, 1));
            var t2 = UI.Txt("t2", inner, "Continue this level to keep it.", 14, C.Body, false, TextAnchor.MiddleCenter);
            t2.horizontalOverflow = HorizontalWrapMode.Wrap;
            UI.Place(t2.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -46), new Vector2(270, 34), new Vector2(0.5f, 1));
            var keep = UI.Btn("keep", inner, "ui-btn-green-rect", "Keep It", 18, () =>
            {
                AudioMan.I.Sfx("tap", 0.6f);
                if (r != null) UnityEngine.Object.Destroy(r.gameObject);
            }, Color.white, C.Hex("#135E24"));
            var kt = keep.GetComponentInChildren<UnityEngine.UI.Text>();
            if (kt != null) kt.font = UI.bodyBold;
            UI.Place((RectTransform)keep.transform, new Vector2(0.5f, 0), new Vector2(0, 54), new Vector2(240, 52), new Vector2(0.5f, 0));
            var no = UI.Btn("giveUp", inner, null, null, 0, () =>
            {
                AudioMan.I.Sfx("tap", 0.6f);
                if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                go?.Invoke();
            });
            ((UnityEngine.UI.Image)no.targetGraphic).color = new Color(0, 0, 0, 0);
            UI.Place((RectTransform)no.transform, new Vector2(0.5f, 0), new Vector2(0, 4), new Vector2(200, 44), new Vector2(0.5f, 0));
            var nt = UI.Txt("t", no.transform, "Give Up Streak", 15, C.Hex("#425474"), true); nt.font = UI.bodyBold; UI.Stretch(nt.rectTransform);
        }

        // U-262(1): the smallest coin pack the store can sell that covers a shortfall; null when nothing is short or none covers it
        internal static IapDef CoinPackFor(int shortfall)
        {
            if (shortfall <= 0) return null;
            for (int i = 0; i < Iap.Coins.Length; i++)
                if (Iap.Coins[i].coins >= shortfall && Store.Sellable(Iap.Coins[i].id)) return Iap.Coins[i];
            return null;
        }

        // ---------------------------------------------------------------- U-145: Coin Shortage modal ("Need N more coins" -> smallest coin pack + claimable Daily Gift -> return to item)
        public static void CoinShortage(int cost, string itemName, Action onReturn)
        {
            if (UI.root == null) return;
            var prev = UI.root.Find("coinShortage");
            if (prev != null) { prev.name = "_oldShortage"; prev.gameObject.SetActive(false); UnityEngine.Object.Destroy(prev.gameObject); }

            int shortfall = Mathf.Max(1, cost - Save.D.coins);
            IapDef pickPack = Iap.Coins[Iap.Coins.Length - 1];
            int pickIdx = Iap.Coins.Length - 1;
            // U-229: smallest pack the store can sell that covers the shortfall, else the biggest sellable one
            int lastSellable = -1;
            for (int i = 0; i < Iap.Coins.Length; i++)
            {
                if (!Store.Sellable(Iap.Coins[i].id)) continue;
                lastSellable = i;
                if (Iap.Coins[i].coins >= shortfall) { pickPack = Iap.Coins[i]; pickIdx = i; lastSellable = -2; break; }
            }
            if (lastSellable >= 0) { pickPack = Iap.Coins[lastSellable]; pickIdx = lastSellable; }

            GameClock.Read();
            bool dailyReady = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);
            int dailyStep = DailyGift7.NextStep(Save.D.shop.gift);
            var dailyPrev = DailyGift7.Preview(dailyStep, Screens.PickDailyBoosterPublic());
            bool showDaily = dailyReady && dailyPrev.coins > 0;

            Economy.TrackOfferView(pickPack.id, "coin_shortage");

            var r = UI.Full("coinShortage", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.05f, 0.09f, 0.19f, 0.62f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var card = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.50f), Vector2.zero, new Vector2(332, 320));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 54, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(card.transform, "Need More Coins", Vector2.zero, 274f, 70f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var closeBg = UI.Img("closeX", card.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(44, 44), new Vector2(1, 1));   // U-230: Apple HIG >= 44 pt
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); UnityEngine.Object.Destroy(r.gameObject); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            // Headline: exact shortfall ("Need 50 more coins") + current balance vs target item
            var head = UI.Txt("shortfall", card.transform, "Need " + shortfall.ToString("N0") + " more coins", 20, C.Hex("#B81D24"), true, TextAnchor.MiddleCenter);
            head.font = UI.bodyBold;
            head.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            var balPill = UI.Img("balPill", card.transform, "ui-pill-ice");
            balPill.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;
            var balRow = UI.Node("row", balPill.transform); UI.Stretch(balRow, 10f, 2f, 10f, 2f);
            var balH = balRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            balH.spacing = 5f; balH.childAlignment = TextAnchor.MiddleCenter;
            balH.childControlWidth = true; balH.childControlHeight = false;
            balH.childForceExpandWidth = false; balH.childForceExpandHeight = false;
            var balIc = UI.Img("ic", balRow, "ic-coin-gold"); balIc.type = UnityEngine.UI.Image.Type.Simple; balIc.preserveAspect = true; balIc.raycastTarget = false;
            var balIcLe = balIc.gameObject.AddComponent<LayoutElement>(); balIcLe.preferredWidth = 18f; balIcLe.preferredHeight = 18f;
            string balStr = Save.D.coins.ToString("N0") + " / " + cost.ToString("N0") + (string.IsNullOrEmpty(itemName) ? "" : (" for " + itemName));
            var balTxt = UI.Txt("t", balRow, balStr, 12, C.Ink, true, TextAnchor.MiddleCenter);
            balTxt.font = UI.bodyBold;
            balTxt.resizeTextForBestFit = true; balTxt.resizeTextMinSize = 10; balTxt.resizeTextMaxSize = 12;
            balTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            balTxt.rectTransform.sizeDelta = new Vector2(210f, 22f);

            // Option 1: Smallest Coin Pack covering the shortfall
            if (Store.Sellable(pickPack.id))   // U-228: not when the store can't sell it (release build without IAP)
            {
                var packCard = UI.Img("shortagePack", card.transform, "ui-card-shop-gold");
                packCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 90f;
                var pin = UI.Node("in", packCard.transform); UI.Stretch(pin, 12f, 10f, 12f, 10f);

                var pTile = UI.Img("tile", pin, "ui-tile-gold");
                UI.Place(pTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(60, 60), new Vector2(0, 0.5f));
                var pIc = UI.Img("ic", pTile.transform, Screens.CoinPackSprite(pickIdx));   // U-239(1): escalating star-coin tier art
                pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                UI.Stretch(pIc.rectTransform, 6f, 6f, 6f, 6f);

                var pInfo = UI.Node("info", pin); UI.Stretch(pInfo, 68f, 4f, 96f, 4f);
                var pVlg = pInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                pVlg.spacing = 3f; pVlg.childAlignment = TextAnchor.MiddleLeft;
                pVlg.childControlWidth = true; pVlg.childControlHeight = true;
                pVlg.childForceExpandWidth = true; pVlg.childForceExpandHeight = false;
                var pAmt = UI.Txt("amt", pInfo, "+" + pickPack.coins.ToString("N0") + " Coins", 17, C.Ink, true, TextAnchor.MiddleLeft);
                pAmt.font = UI.bodyBold; pAmt.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
                var pSub = UI.Txt("sub", pInfo, pickPack.name, 12, C.Hex("#7D4204"), true, TextAnchor.MiddleLeft);
                pSub.font = UI.bodyBold; pSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

                string rewSummary = "+" + pickPack.coins.ToString("N0") + " Coins";
                var buyBtn = UI.Btn("buyCoinPack", pin, "ui-btn-green-rect", null, 0, () =>
                {
                    AudioMan.I.Sfx("tap", 0.6f);
                    BuyInline(r, pickPack.id, pickPack.name, rewSummary, () =>
                    {
                        AudioMan.I.Sfx("coin", 0.9f); Services.Haptics.Play("upgrade");
                        UI.Toast((Store.Live ? "" : "[Mock] ") + "+" + pickPack.coins.ToString("N0") + " Coins!");
                        if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                        onReturn?.Invoke();
                    });
                });
                UI.Place((RectTransform)buyBtn.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(90, 46), new Vector2(1, 0.5f));
                var bt = UI.Txt("t", buyBtn.transform, Store.Price(pickPack.id), 16, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#135E24"), 2.2f);
                bt.font = UI.bodyBold; UI.Stretch(bt.rectTransform, 4f, 6f, 4f, 3f); Screens.FitPrice(bt);
                UISheenSweep.Attach(buyBtn.transform, 4f, 28f, 80f);
            }
            else if (Store.Waiting)   // U-240(4): the store has no prices yet: one line, not an empty gap
            {
                var wait = UI.Txt("storeWait", card.transform, Store.WaitLine, 13, C.Ink, true, TextAnchor.MiddleCenter);
                wait.font = UI.bodyBold; wait.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
            }

            // Option 2 (conditional): Unclaimed Daily Gift if it grants coins today
            if (showDaily)
            {
                var dCard = UI.Img("shortageDaily", card.transform, "ui-card-shop");
                dCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 84f;
                var din = UI.Node("in", dCard.transform); UI.Stretch(din, 12f, 10f, 12f, 10f);

                var dTile = UI.Img("tile", din, "ui-tile-gold");
                UI.Place(dTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(56, 56), new Vector2(0, 0.5f));
                var dIc = UI.Img("ic", dTile.transform, "ic-daily");
                dIc.type = UnityEngine.UI.Image.Type.Simple; dIc.preserveAspect = true; dIc.raycastTarget = false;
                UI.Stretch(dIc.rectTransform, 5f, 5f, 5f, 5f);

                var dInfo = UI.Node("info", din); UI.Stretch(dInfo, 64f, 4f, 96f, 4f);
                var dVlg = dInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                dVlg.spacing = 3f; dVlg.childAlignment = TextAnchor.MiddleLeft;
                dVlg.childControlWidth = true; dVlg.childControlHeight = true;
                dVlg.childForceExpandWidth = true; dVlg.childForceExpandHeight = false;
                var dHead = UI.Txt("nm", dInfo, "Daily Gift", 15, C.Ink, true, TextAnchor.MiddleLeft);
                dHead.font = UI.bodyBold; dHead.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                var dSub = UI.Txt("sub", dInfo, "+" + dailyPrev.coins.ToString("N0") + " Coins · Day " + dailyStep + "/7", 12, C.Hex("#135E24"), true, TextAnchor.MiddleLeft);
                dSub.font = UI.bodyBold; dSub.resizeTextForBestFit = true; dSub.resizeTextMinSize = 10; dSub.resizeTextMaxSize = 12;
                dSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

                var dBtn = UI.Btn("claimDailyShortage", din, "ui-btn-green-rect", null, 0, () =>
                {
                    var got = Screens.ClaimDailyGiftNow();
                    if (!got.Any) { UI.Toast("Claimed today — see you tomorrow!"); return; }
                    UI.Toast("Daily Gift: +" + got.coins.ToString("N0") + " Coins!");
                    if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                    if (Save.D.coins >= cost) onReturn?.Invoke();
                    else CoinShortage(cost, itemName, onReturn);
                });
                UI.Place((RectTransform)dBtn.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(90, 44), new Vector2(1, 0.5f));
                var dt = UI.Txt("t", dBtn.transform, "Free", 17, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#135E24"), 2.2f);
                dt.font = UI.bodyBold; UI.Stretch(dt.rectTransform, 6f, 6f, 6f, 3f);
            }

            var close = UI.Btn("close", card.transform, null, null, 0, () => { AudioMan.I.Sfx("tap", 0.5f); UnityEngine.Object.Destroy(r.gameObject); });
            ((UnityEngine.UI.Image)close.targetGraphic).color = new Color(0, 0, 0, 0);
            close.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
            var ct3 = UI.Txt("t", close.transform, "Not Now", 15, C.Hex("#425474"), true); ct3.font = UI.bodyBold; UI.Stretch(ct3.rectTransform);

            if (!Save.D.rm)
                UI.Run(UI.Tween(Motion.PopIn, x => { if (card != null) card.transform.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, Motion.OutBack(x)); }));
        }

        // ---------------------------------------------------------------- pre-level booster pick (U-23a, web main/prelevel.js)
        // Before a Hard / Boss level: "Hard Level N" / "Boss Level N", "Pick Your Boosters", the 3 tray boosters as round tiles
        // (owned count, "+" when 0 = Get more, locked = lock + "Lv.N", picked = gold tile + check), one PLAY, ✕ (nothing spent).
        // Teach: the first unlocked + owned booster not yet taught gets the hand on its tile (0 words), once per booster.
        // onPlay gets the picked keys (spent by Game.PrePaid at the level start); ✕ calls onClose. Layout = logic skeleton:
        // the look (U-23 visual) is Gemini's.
        // U-277: hasKeep false (no blue building on the level) = no Safety Net tile; the other tiles close up and centre.
        public static IEnumerator PreLevel(int levelN, bool boss, Action<List<string>> onPlay, Action onClose, bool hasKeep = true)
        {
            bool done = false, closed = false;
            var picks = new List<string>();
            var tiles = new List<BoosterDef>();
            foreach (var b in Boosters.Pick) if (hasKeep || b.key != "net") tiles.Add(b);
            string teach = null;
            foreach (var b in tiles)   // U-263: +3 TNT is a tile here too
                if (Boosters.Unlocked(b.key) && Boosters.Stock(b.key) > 0 && Save.D.Intro("pre_" + b.key).f == 0) { teach = b.key; break; }
            Action teachOff = () => { if (teach != null) { Save.D.Intro("pre_" + teach).f = 1; Save.Write(); teach = null; } };

            // U-128 Sample D v2 (Khai 22/12): sculpted arched frame with warm toy-gold trim, seamless curved header,
            // hanging tilted BONUS tag with toy-gold hook, spacious difficulty pill with toy flame badges, deeply recessed tray,
            // and 3-layer puffed toy Play button (visual-only; zero changes to booster logic, economy, callbacks, or node names)
            var r = UI.Full("prelevel", UI.root); r.SetAsLastSibling();
            UI.Blocker(r, new Color(0.01f, 0.02f, 0.07f, 0.72f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            var card = UI.Img("panel", col, boss ? "ui-pre-frame-boss" : "ui-pre-frame-hard");
            card.type = UnityEngine.UI.Image.Type.Simple;
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.49f), Vector2.zero, new Vector2(346, 388));

            var tray = UI.Img("tray", card.transform, boss ? "ui-pre-tray-boss" : "ui-pre-tray-hard");
            tray.type = UnityEngine.UI.Image.Type.Simple; tray.raycastTarget = false;
            UI.Place(tray.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -88f), new Vector2(298, 174), new Vector2(0.5f, 1f));

            bool anyUnlockedPre = false;
            foreach (var b in tiles) if (Boosters.Unlocked(b.key)) { anyUnlockedPre = true; break; }
            var sub = UI.Txt("sub", card.transform, anyUnlockedPre ? "Select Boosters:" : "Boosters unlock at Lv.9", 15, Color.white, true, TextAnchor.MiddleCenter, boss ? C.Hex("#4A0B06") : C.Hex("#26084D"), 2.4f);
            sub.font = UI.bodyBold; sub.raycastTarget = false;
            UI.Place(sub.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -95f), new Vector2(280, 22), new Vector2(0.5f, 1f));

            // Spacious recessed Hard/Boss banner pill with stylized toy flame badges (clear of BONUS tag)
            var diffPill = UI.Img("diffPill", card.transform, boss ? "ui-pre-diffpill-boss" : "ui-pre-diffpill-hard");
            diffPill.type = UnityEngine.UI.Image.Type.Simple; diffPill.raycastTarget = false;
            UI.Place(diffPill.rectTransform, new Vector2(0.5f, 1f), new Vector2(24f, -40f), new Vector2(204, 38), new Vector2(0.5f, 1f));
            var diffTxt = UI.Txt("t", diffPill.transform, boss ? "Boss Level!" : "Hard Level!", 18, C.Hex("#FFD84D"), true, TextAnchor.MiddleCenter, boss ? C.Hex("#4A0B06") : C.Hex("#26084D"), 2.4f);
            diffTxt.font = UI.bodyBold; diffTxt.raycastTarget = false;
            diffTxt.resizeTextForBestFit = true; diffTxt.resizeTextMinSize = 13; diffTxt.resizeTextMaxSize = 18;
            UI.Stretch(diffTxt.rectTransform, 32f, 2f, 32f, 2f);

            // Seamless curved header band wrapping wider than the sculpted frame (replaces fabric ribbon)
            var header = UI.Img("headerBand", card.transform, boss ? "ui-pre-header-boss" : "ui-pre-header-hard");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 14f), new Vector2(364, 88), new Vector2(0.5f, 0.5f));
            var titleTxt = UI.Txt("title", header.transform, "Level " + levelN, 32, Color.white, true, TextAnchor.MiddleCenter, boss ? C.Hex("#4A0D0A") : C.Hex("#2A0D4A"), 3.2f);
            titleTxt.font = UI.bodyBold; titleTxt.raycastTarget = false;
            titleTxt.resizeTextForBestFit = true; titleTxt.resizeTextMinSize = 22; titleTxt.resizeTextMaxSize = 32;
            if (titleTxt.GetComponent<CartoonOutline>() is CartoonOutline tOl) tOl.shadowDrop = 2.6f;
            UI.Stretch(titleTxt.rectTransform, 58f, 12f, 58f, 14f);

            var closeBg = UI.Img("closeX", card.transform, "ui-pre-btn-close");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(16, 48), new Vector2(50, 50), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap", 0.6f); teachOff(); closed = true; done = true; });

            // Tilted hanging BONUS tag on top-left shoulder with warm toy-gold hook & gentle inertial sway
            int rewardCoins = boss ? Economy.WinCoinsBoss : Economy.WinCoinsHard;
            var bonusTag = UI.Img("rewardBadge", card.transform, boss ? "ui-pre-bonus-tag-boss" : "ui-pre-bonus-tag-hard");
            bonusTag.type = UnityEngine.UI.Image.Type.Simple; bonusTag.raycastTarget = false;
            UI.Place(bonusTag.rectTransform, new Vector2(0f, 1f), new Vector2(34f, -22f), new Vector2(90, 106), new Vector2(0.5f, 0.85f));
            bonusTag.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 7f);
            if (!Save.D.rm) bonusTag.gameObject.AddComponent<PreBonusTagSway>();

            var bonusLbl = UI.Txt("lbl", bonusTag.transform, "BONUS", 11, Color.white, true, TextAnchor.MiddleCenter, boss ? C.Hex("#4A0B06") : C.Hex("#26084D"), 2.0f);
            bonusLbl.font = UI.bodyBold; bonusLbl.raycastTarget = false;
            UI.Place(bonusLbl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -28f), new Vector2(72, 16), new Vector2(0.5f, 1f));

            var rewIc = UI.Img("ic", bonusTag.transform, "ic-coin-gold");
            rewIc.type = UnityEngine.UI.Image.Type.Simple; rewIc.preserveAspect = true; rewIc.raycastTarget = false;
            UI.Place(rewIc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -45f), new Vector2(28, 28), new Vector2(0.5f, 1f));

            var rewTxt = UI.Txt("t", bonusTag.transform, "+" + rewardCoins, 20, C.Hex("#FFE156"), true, TextAnchor.MiddleCenter, boss ? C.Hex("#4A0B06") : C.Hex("#26084D"), 2.4f);
            rewTxt.font = UI.bodyBold; rewTxt.raycastTarget = false;
            rewTxt.resizeTextForBestFit = true; rewTxt.resizeTextMinSize = 14; rewTxt.resizeTextMaxSize = 20;
            UI.Place(rewTxt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -73f), new Vector2(74, 24), new Vector2(0.5f, 1f));

            // Create chunky 3-layer puffed toy Play button before tiles row so tutorial hand renders above PLAY
            var playWrap = UI.Node("playWrap", card.transform);
            UI.Place(playWrap, new Vector2(0.5f, 0f), new Vector2(0, 26f), new Vector2(232, 76), new Vector2(0.5f, 0f));
            playWrap.gameObject.AddComponent<UIBreathe>();
            var play = UI.Btn("play", playWrap, "ui-pre-btn-play", "Play", 32, () => { teachOff(); Motion.FlashTransition(); done = true; },
                Color.white, C.BtnOl);
            if (play.targetGraphic is UnityEngine.UI.Image playImg) playImg.type = UnityEngine.UI.Image.Type.Simple;
            UISheenSweep.Attach(play.transform, 6f, 40f, 180f);
            if (play.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text playT)
            {
                playT.font = UI.bodyBold;
                if (playT.GetComponent<CartoonOutline>() is CartoonOutline pOl) { pOl.thickness = 3.2f; pOl.shadowDrop = 2.6f; }
                UI.Stretch(playT.rectTransform, 14f, 10f, 14f, 6f);
            }
            UI.Stretch((RectTransform)play.transform);

            var row = UI.Node("tiles", card.transform);
            UI.Place(row, new Vector2(0.5f, 1f), new Vector2(0, -118f), new Vector2(298, 140), new Vector2(0.5f, 1f));

            Action render = null;
            render = () =>
            {
                if (row == null) return;
                for (int i = row.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(row.GetChild(i).gameObject);
                var all = tiles;
                if (!hasKeep) picks.Remove("net");   // U-277: never carry a Net pick into a level without a blue building
                float tileY = -44f;
                // U-263: four tiles (+3 TNT first) fit the 298 pt tray closer and a little smaller (3 tiles: 96 pt apart, full size)
                bool four = all.Count > 3;
                float gap = four ? 74f : 96f, tsc = four ? 0.9f : 1f;
                for (int i = 0; i < all.Count; i++)
                {
                    var b = all[i]; string k = b.key;
                    bool lck = !Boosters.Unlocked(k); int n = Boosters.Stock(k);
                    if (lck || n <= 0) picks.Remove(k);
                    bool sel = picks.Contains(k);
                    string bgSp = lck ? "ui-node-lock" : "btn-round";
                    // U-136(8): Locked tile shows faded booster icon + mini lock badge; unlocked unselected shows "+" badge; selected shows gold ring + check
                    // U-263: each tile sits in a slot node that carries the 4-tile scale (UIPressSpring springs the tile itself back to 1)
                    var slotN = UI.Node("s-" + k, row);
                    UI.Place(slotN, new Vector2(0.5f, 1f), new Vector2((i - (all.Count - 1) * 0.5f) * gap, tileY), new Vector2(80, 80), new Vector2(0.5f, 0.5f));
                    slotN.localScale = Vector3.one * tsc;
                    var tile = UI.RoundBtn("t-" + k, slotN, b.icon, lck ? 14f : 12f, 80f, () =>
                    {
                        teachOff();
                        if (Boosters.Unlocked(k) == false) { UI.Toast("Unlocks at Lv." + b.unlockAt); render(); return; }
                        if (Boosters.Stock(k) <= 0)
                        {
                            // U-263: no retail price for +3 TNT yet (Khai): only say it is out
                            if (k == Boosters.Tnt3.key) UI.Toast("No +3 TNT left"); else GetMore(b, render);
                            render(); return;
                        }
                        if (picks.Contains(k)) picks.Remove(k); else picks.Add(k);
                        render();
                    }, bgSp);
                    UI.Place((RectTransform)tile.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80, 80), new Vector2(0.5f, 0.5f));
                    var bg = tile.targetGraphic as UnityEngine.UI.Image;
                    // U-136(7) / U-227: Consistent short booster label under every PreLevel tile (Ball / Net / Strike) so locked pills never crowd edges
                    string shortNm = !string.IsNullOrEmpty(b.shortName) ? b.shortName : (k == "wreck" ? "Ball" : k == "net" ? "Net" : k == "sky" ? "Strike" : k);
                    if (lck)
                    {
                        if (bg != null) bg.color = new Color(0.84f, 0.87f, 0.94f, 0.92f);
                        var ic = tile.transform.Find("ic")?.GetComponent<UnityEngine.UI.Image>();
                        if (ic != null) ic.color = new Color(0.75f, 0.80f, 0.90f, 0.44f);
                        var miniLock = UI.Img("miniLock", tile.transform, "ic-lock");
                        miniLock.type = UnityEngine.UI.Image.Type.Simple; miniLock.preserveAspect = true; miniLock.raycastTarget = false;
                        UI.Place(miniLock.rectTransform, new Vector2(1f, 1f), new Vector2(4f, 4f), new Vector2(28f, 28f), new Vector2(1f, 1f));
                        var lvPill = UI.Img("lvPill", tile.transform, "ui-pill-node-label");
                        lvPill.raycastTarget = false;
                        UI.Place(lvPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, -4f), new Vector2(four ? 80 : 92, 22), new Vector2(0.5f, 1f));
                        UI.FitSlice(lvPill);
                        var lv = UI.Txt("lv", lvPill.transform, shortNm.Replace(" ", "\u00A0") + "\u00A0·\u00A0Lv." + b.unlockAt, 11, C.Hex("#3A4A68"), true, TextAnchor.MiddleCenter);
                        lv.font = UI.bodyBold;
                        lv.resizeTextForBestFit = true; lv.resizeTextMinSize = 8; lv.resizeTextMaxSize = 11;
                        lv.verticalOverflow = VerticalWrapMode.Truncate;
                        UI.Stretch(lv.rectTransform, 6f, 1f, 6f, 1f);
                        continue;
                    }
                    // U-181(3): Unselected drops ambiguous empty ring & shows "TAP TO USE" under name; selected wraps entire tile in green border + large green checkmark
                    if (sel)
                    {
                        if (bg != null) bg.color = new Color(1f, 1f, 1f, 0f);
                        var selGlow = UI.Img("selGlow", tile.transform, "ui-glow-red-soft", new Color(0.22f, 0.94f, 0.44f, 0.72f));
                        selGlow.type = UnityEngine.UI.Image.Type.Simple; selGlow.preserveAspect = true; selGlow.raycastTarget = false;
                        selGlow.transform.SetAsFirstSibling();
                        UI.Place(selGlow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(114, 114));

                        var selRing = UI.Img("selBg", tile.transform, "ui-badge-stock-green");
                        selRing.type = UnityEngine.UI.Image.Type.Simple; selRing.preserveAspect = true; selRing.raycastTarget = false;
                        selRing.transform.SetSiblingIndex(1);
                        UI.Place(selRing.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(92, 92));

                        var selInner = UI.Img("selInner", tile.transform, "btn-round");
                        selInner.type = UnityEngine.UI.Image.Type.Simple; selInner.preserveAspect = true; selInner.raycastTarget = false;
                        selInner.transform.SetSiblingIndex(2);
                        UI.Place(selInner.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(74, 74));

                        tile.transform.localScale = Vector3.one * 1.04f;
                        var chk = UI.Img("selCheck", tile.transform, "ui-badge-check-green");
                        chk.type = UnityEngine.UI.Image.Type.Simple; chk.preserveAspect = true; chk.raycastTarget = false;
                        UI.Place(chk.rectTransform, new Vector2(1f, 0f), new Vector2(9f, -5f), new Vector2(36f, 36f), new Vector2(1f, 0f));
                    }
                    else
                    {
                        if (bg != null) bg.color = Color.white;
                        tile.transform.localScale = Vector3.one;
                    }

                    var nmLbl = UI.Txt("nm", tile.transform, shortNm, 12, sel ? C.Hex("#7BFF96") : Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2.2f);
                    nmLbl.font = UI.bodyBold;
                    nmLbl.resizeTextForBestFit = true; nmLbl.resizeTextMinSize = 10; nmLbl.resizeTextMaxSize = 12;
                    UI.Place(nmLbl.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, -3f), new Vector2(88, 16), new Vector2(0.5f, 1f));

                    if (!sel && n > 0)
                    {
                        var tapHint = UI.Txt("tapHint", tile.transform, "Tap to Use", 10, C.Hex("#FFE85C"), true, TextAnchor.MiddleCenter, C.Ink, 1.8f);
                        tapHint.font = UI.bodyBold; tapHint.raycastTarget = false;
                        tapHint.resizeTextForBestFit = true; tapHint.resizeTextMinSize = 8; tapHint.resizeTextMaxSize = 10;
                        UI.Place(tapHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, -19f), new Vector2(88, 15), new Vector2(0.5f, 1f));
                    }

                    bool noBuy = k == Boosters.Tnt3.key;   // U-263: nothing to buy -> "0", not the green "+"
                    var badge = UI.Img("n", tile.transform, n > 0 || noBuy ? "ui-badge-stock-navy" : "ui-badge-stock-green");
                    badge.type = UnityEngine.UI.Image.Type.Simple; badge.preserveAspect = true; badge.raycastTarget = false;
                    UI.Place(badge.rectTransform, new Vector2(1, 1), new Vector2(5, 5), new Vector2(30, 30), new Vector2(1, 1));
                    var nt = UI.Txt("t", badge.transform, n > 0 || noBuy ? n.ToString() : "+", 16, Color.white, true, TextAnchor.MiddleCenter, C.Ink, 2f);
                    nt.font = UI.bodyBold;
                    UI.Stretch(nt.rectTransform, 1f, 1f, 1f, 1f);
                    if (k == teach)
                    {
                        // U-268(a): place fingertip on the right rim of the circular icon so the hand never covers "Ball"/"Net", "Tap to Use", or the stock badge
                        var hand = UI.Img("hand", tile.transform, "ic-hand");
                        hand.type = UnityEngine.UI.Image.Type.Simple; hand.preserveAspect = true; hand.raycastTarget = false;
                        UI.Place(hand.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(18f, 4f), new Vector2(44f, 44f), new Vector2(0.22f, 0.88f));
                        if (!Save.D.rm) hand.gameObject.AddComponent<PreHandBob>();
                    }
                }
            };
            render();

            // U-131c batch 1: elastic bounce-in using shared Motion.PopIn (0.28 s) & Motion.OutBack
            if (!Save.D.rm)
                yield return UI.Tween(Motion.PopIn, x => { if (card != null) card.transform.localScale = Vector3.one * Mathf.Lerp(0.80f, 1.0f, Motion.OutBack(x)); });
            else if (card != null) card.transform.localScale = Vector3.one;
            while (!done && r != null) yield return null;
            if (r != null) UnityEngine.Object.Destroy(r.gameObject);
            row = null;
            if (closed || r == null) { if (onClose != null) onClose(); }
            else if (onPlay != null) onPlay(picks);
        }
    }

    // U-23a / U-268(a): the pre-level teach hand taps gently inward toward the icon rim without ever dipping over the labels below
    public class PreHandBob : MonoBehaviour
    {
        Vector2 p0; bool init;
        void Update()
        {
            var rt = (RectTransform)transform;
            if (!init) { p0 = rt.anchoredPosition; init = true; }
            float k = Mathf.Repeat(Time.unscaledTime, 1.2f) / 1.2f;
            float tap = k < 0.5f ? Mathf.Sin(k * 2f * Mathf.PI) : 0f;
            rt.anchoredPosition = p0 + new Vector2(-3.5f * tap, 4.5f * tap);
        }
    }

    // U-128 Sample D v2: gentle inertial pendulum sway on the hanging BONUS tag (off when Reduce Motion is enabled)
    public class PreBonusTagSway : MonoBehaviour
    {
        float t0 = -1f;
        void Update()
        {
            if (Save.D != null && Save.D.rm) { transform.localRotation = Quaternion.Euler(0f, 0f, 7f); return; }
            if (t0 < 0f) t0 = Time.unscaledTime;
            float dt = Time.unscaledTime - t0;
            // Initial damped entry swing + subtle steady breathing pendulum (±2.2 deg)
            float entry = Mathf.Exp(-dt * 2.8f) * Mathf.Sin(dt * 9.5f) * 6.5f;
            float idle = Mathf.Sin(dt * 2.2f) * 2.2f;
            transform.localRotation = Quaternion.Euler(0f, 0f, 7f + entry + idle);
        }
    }

    public class SlowSpin : MonoBehaviour
    {
        void Update() { if (!Save.D.rm) transform.Rotate(0f, 0f, -18f * Time.unscaledDeltaTime); }
    }

    // U-117b: Celebratory pulsing halo + sweeping glossy sheen for the rewarded-ad button on the Win screen
    public class WinPulseGlow : MonoBehaviour
    {
        public UnityEngine.UI.Button btn;
        public UnityEngine.UI.Image glow;
        public RectTransform sheen;
        public UnityEngine.UI.Image sheenImg;

        void Update()
        {
            bool active = btn != null && btn.interactable;
            if (!active)
            {
                transform.localScale = Vector3.one;
                if (glow != null && glow.gameObject.activeSelf) glow.gameObject.SetActive(false);
                if (sheen != null && sheen.gameObject.activeSelf) sheen.gameObject.SetActive(false);
                return;
            }
            if (Save.D != null && Save.D.rm)
            {
                transform.localScale = Vector3.one;
                if (glow != null) glow.color = new Color(1f, 0.96f, 0.72f, 0.78f);
                if (sheen != null && sheen.gameObject.activeSelf) sheen.gameObject.SetActive(false);
                return;
            }
            if (transform.localScale.x < 0.92f) return;   // U-204: wait for staggered entrance pop before breathing
            float t = Time.unscaledTime;
            float s = 1.0f + 0.022f * (1f + Mathf.Sin(t * 4.4f));
            transform.localScale = new Vector3(s, s, 1f);
            if (glow != null)
            {
                float a = 0.60f + 0.36f * (0.5f + 0.5f * Mathf.Sin(t * 4.4f));
                glow.color = new Color(1f, 0.96f, 0.72f, a);
            }
            if (sheen != null)
            {
                float cycle = Mathf.Repeat(t, 2.2f);
                float u = Mathf.Clamp01(cycle / 0.62f);
                sheen.anchoredPosition = new Vector2(Mathf.Lerp(-148f, 148f, u), 0f);
                if (sheenImg != null) sheenImg.color = new Color(1f, 0.99f, 0.86f, cycle < 0.62f ? 0.38f * Mathf.Sin(u * Mathf.PI) : 0f);
            }
        }
    }

    // U-117b: Gentle staggered twinkle on celebration sparkles (static when Reduce Motion is on)
    public class WinSparkleTwinkle : MonoBehaviour
    {
        public float phase;
        UnityEngine.UI.Image img;
        void Awake() { img = GetComponent<UnityEngine.UI.Image>(); }
        void Update()
        {
            if (Save.D != null && Save.D.rm) return;
            float w = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.8f + phase);
            float sc = Mathf.Lerp(0.72f, 1.18f, w);
            transform.localScale = new Vector3(sc, sc, 1f);
            if (img != null) img.color = new Color(1f, 0.98f, 0.84f, Mathf.Lerp(0.45f, 1f, w));
        }
    }

    // U-117b: Subtle celebratory bob on the floating Win coin stack (static when Reduce Motion is on)
    public class WinHeroBob : MonoBehaviour
    {
        Vector2 p0; bool init;
        void Update()
        {
            var rt = (RectTransform)transform;
            if (!init) { p0 = rt.anchoredPosition; init = true; }
            if (Save.D != null && Save.D.rm) { rt.anchoredPosition = p0; return; }
            rt.anchoredPosition = p0 + new Vector2(0f, Mathf.Sin(Time.unscaledTime * 3.2f) * 4.5f);
        }
    }

    // U-131b: Gentle breathing pulse on NEXT LEVEL CTA after staggered entrance (static when Reduce Motion is on)
    public class WinNextBreathe : MonoBehaviour
    {
        void Update()
        {
            if (Save.D != null && Save.D.rm) { transform.localScale = Vector3.one; return; }
            if (transform.localScale.x < 0.95f) return;
            float s = 1.0f + 0.025f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.8f + 1.2f));
            transform.localScale = new Vector3(s, s, 1f);
        }
    }

    // U-253: Prevent stray bottom BLAST taps from fast-skipping Phase 1 of Cleared card while keeping upper/mid screen tap-to-skip intact
    public class WinDimSkipGuard : MonoBehaviour, IPointerDownHandler
    {
        float lastDownY = -1f;

        public void OnPointerDown(PointerEventData e)
        {
            lastDownY = e != null ? e.position.y : -1f;
        }

        public bool AllowSkip()
        {
            float y = lastDownY;
            lastDownY = -1f;
            if (y >= 0f && Screen.height > 0 && y < Screen.height * 0.22f) return false;
            return true;
        }
    }

    // U-253: Ignore taps on Cleared Next Level for 0.60 s after the button reaches full size and reject any touch/pointer that began before Cleared appeared
    public class WinNextTapGuard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public const float GuardDelay = 0.60f;

        bool fullSizeMarked;
        float fullSizeAt = -1f;
        bool preMouseDown;
        int preTouchBlockedUntilFrame = -1;
        readonly HashSet<int> preTouchIds = new HashSet<int>();
        readonly List<int> pruneBuf = new List<int>();
        bool pointerActive;
        bool pointerDownAllowed;
        int lastUpFrame = -1;

        public void Init()
        {
            fullSizeMarked = false;
            fullSizeAt = -1f;
            pointerActive = false;
            pointerDownAllowed = false;
            lastUpFrame = -1;
            preTouchIds.Clear();
            preMouseDown = Input.GetMouseButton(0);
            int tc = Input.touchCount;
            for (int i = 0; i < tc; i++)
            {
                var t = Input.GetTouch(i);
                if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                    preTouchIds.Add(t.fingerId);
            }
            if (preMouseDown || preTouchIds.Count > 0)
                preTouchBlockedUntilFrame = Time.frameCount + 1;
        }

        public void MarkFullSize()
        {
            if (fullSizeMarked) return;
            fullSizeMarked = true;
            fullSizeAt = Time.unscaledTime;
        }

        public bool IsArmed()
        {
            return fullSizeMarked && (Time.unscaledTime - fullSizeAt) >= GuardDelay;
        }

        void Update()
        {
            if (preMouseDown && !Input.GetMouseButton(0))
                preMouseDown = false;
            if (preTouchIds.Count > 0)
            {
                pruneBuf.Clear();
                int tc = Input.touchCount;
                foreach (int fid in preTouchIds)
                {
                    bool stillDown = false;
                    for (int i = 0; i < tc; i++)
                    {
                        var t = Input.GetTouch(i);
                        if (t.fingerId == fid && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                        {
                            stillDown = true;
                            break;
                        }
                    }
                    if (!stillDown) pruneBuf.Add(fid);
                }
                for (int i = 0; i < pruneBuf.Count; i++)
                    preTouchIds.Remove(pruneBuf[i]);
            }
            if (preMouseDown || preTouchIds.Count > 0)
                preTouchBlockedUntilFrame = Time.frameCount + 1;
        }

        public void OnPointerDown(PointerEventData e)
        {
            pointerActive = true;
            bool isPreTouch = false;
            if (e != null)
            {
                if (e.pointerId >= 0) isPreTouch = preTouchIds.Contains(e.pointerId);
                else isPreTouch = preMouseDown;
            }
            if (Time.frameCount <= preTouchBlockedUntilFrame && (preMouseDown || preTouchIds.Count > 0))
                isPreTouch = true;
            pointerDownAllowed = IsArmed() && !isPreTouch;
        }

        public void OnPointerUp(PointerEventData e)
        {
            pointerActive = false;
            lastUpFrame = Time.frameCount;
        }

        public bool AllowClick()
        {
            if (!IsArmed()) return false;
            if (pointerActive || Time.frameCount == lastUpFrame)
                return pointerDownAllowed;
            if (preMouseDown || preTouchIds.Count > 0 || Time.frameCount <= preTouchBlockedUntilFrame)
                return false;
            return true;
        }
    }

    // U-204: Periodic glossy diagonal sheen sweeping across the CLEARED! title after letter slam
    public class WinTitleSheen : MonoBehaviour
    {
        public RectTransform bar;
        public UnityEngine.UI.Image img;
        float elapsed;

        void Update()
        {
            if (bar == null || img == null) return;
            if (Save.D != null && Save.D.rm) { img.color = new Color(1f, 0.99f, 0.84f, 0f); return; }
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (elapsed < 0.36f) { img.color = new Color(1f, 0.99f, 0.84f, 0f); return; }
            float cycle = Mathf.Repeat(elapsed - 0.36f, 2.65f);
            if (cycle < 0.58f)
            {
                float u = cycle / 0.58f;
                bar.anchoredPosition = new Vector2(Mathf.Lerp(-220f, 220f, u), 0f);
                img.color = new Color(1f, 0.99f, 0.86f, 0.44f * Mathf.Sin(u * Mathf.PI));
            }
            else img.color = new Color(1f, 0.99f, 0.86f, 0f);
        }
    }

    // U-204: Distinct golden glitter & rising shimmer aura behind the Win coin stack (replaces duplicate spinning sunburst)
    public class WinCoinAura : MonoBehaviour
    {
        UnityEngine.UI.Image halo;
        UnityEngine.UI.Image flareA, flareB;
        readonly RectTransform[] glints = new RectTransform[8];
        readonly UnityEngine.UI.Image[] glintImgs = new UnityEngine.UI.Image[8];
        readonly float[] baseX = { -66f, -44f, -20f, 18f, 46f, 68f, -54f, 54f };
        readonly float[] baseY = { -16f, 12f, -24f, 18f, -12f, 10f, 28f, -26f };
        readonly float[] phases = { 0.0f, 0.9f, 1.8f, 2.7f, 3.6f, 4.5f, 5.4f, 6.0f };
        readonly float[] speeds = { 1.15f, 1.35f, 0.95f, 1.25f, 1.05f, 1.40f, 1.10f, 1.20f };

        public void Build(bool compactH)
        {
            var rt = (RectTransform)transform;
            halo = UI.Img("coinHalo", rt, "ui-glow-round-soft", new Color(1f, 0.84f, 0.28f, 0.62f));
            halo.type = UnityEngine.UI.Image.Type.Simple; halo.raycastTarget = false;
            float hSz = compactH ? 210f : 244f;
            UI.Place(halo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(hSz, hSz * 0.88f));

            flareA = UI.Img("flareA", rt, "fx-sparkle-4pt", new Color(1f, 0.95f, 0.64f, 0.56f));
            flareA.type = UnityEngine.UI.Image.Type.Simple; flareA.preserveAspect = true; flareA.raycastTarget = false;
            float fSz = compactH ? 156f : 182f;
            UI.Place(flareA.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(fSz, fSz));

            flareB = UI.Img("flareB", rt, "fx-sparkle-4pt", new Color(1f, 0.86f, 0.36f, 0.42f));
            flareB.type = UnityEngine.UI.Image.Type.Simple; flareB.preserveAspect = true; flareB.raycastTarget = false;
            UI.Place(flareB.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(fSz * 0.84f, fSz * 0.84f));
            flareB.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);

            for (int i = 0; i < glints.Length; i++)
            {
                var g = UI.Img("cg" + i, rt, "fx-sparkle-4pt", i % 2 == 0 ? Color.white : C.Hex("#FFE45C"));
                g.type = UnityEngine.UI.Image.Type.Simple; g.preserveAspect = true; g.raycastTarget = false;
                float sz = (i % 3 == 0) ? 20f : (i % 3 == 1) ? 15f : 12f;
                UI.Place(g.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(baseX[i], baseY[i]), new Vector2(sz, sz));
                glints[i] = g.rectTransform;
                glintImgs[i] = g;
            }
        }

        void Update()
        {
            if (Save.D != null && Save.D.rm)
            {
                if (halo != null) halo.color = new Color(1f, 0.84f, 0.28f, 0.56f);
                if (flareA != null) { flareA.rectTransform.localScale = Vector3.one; flareA.color = new Color(1f, 0.95f, 0.64f, 0.44f); }
                if (flareB != null) { flareB.rectTransform.localScale = Vector3.one; flareB.color = new Color(1f, 0.86f, 0.36f, 0.34f); }
                for (int i = 0; i < glints.Length; i++)
                {
                    if (glints[i] != null) { glints[i].anchoredPosition = new Vector2(baseX[i], baseY[i]); glints[i].localScale = Vector3.one * 0.85f; }
                    if (glintImgs[i] != null) glintImgs[i].color = new Color(1f, 0.96f, 0.72f, 0.72f);
                }
                return;
            }
            float t = Time.unscaledTime;
            if (halo != null)
            {
                float w = 0.5f + 0.5f * Mathf.Sin(t * 2.8f);
                float sc = Mathf.Lerp(0.94f, 1.10f, w);
                halo.rectTransform.localScale = new Vector3(sc, sc, 1f);
                halo.color = new Color(1f, 0.85f, 0.30f, Mathf.Lerp(0.48f, 0.72f, w));
            }
            if (flareA != null)
            {
                float w = 0.5f + 0.5f * Mathf.Sin(t * 3.4f);
                float sc = Mathf.Lerp(0.76f, 1.14f, w);
                flareA.rectTransform.localScale = new Vector3(sc, sc, 1f);
                flareA.color = new Color(1f, 0.96f, 0.66f, Mathf.Lerp(0.24f, 0.64f, w));
            }
            if (flareB != null)
            {
                float w = 0.5f + 0.5f * Mathf.Sin(t * 3.4f + 2.2f);
                float sc = Mathf.Lerp(0.72f, 1.12f, w);
                flareB.rectTransform.localScale = new Vector3(sc, sc, 1f);
                flareB.color = new Color(1f, 0.86f, 0.38f, Mathf.Lerp(0.18f, 0.52f, w));
            }
            for (int i = 0; i < glints.Length; i++)
            {
                if (glints[i] == null || glintImgs[i] == null) continue;
                float u = Mathf.Repeat(t * speeds[i] * 0.42f + phases[i] * 0.16f, 1f);
                float driftX = Mathf.Sin(t * 2.2f + phases[i]) * 7f;
                glints[i].anchoredPosition = new Vector2(baseX[i] + driftX, baseY[i] + u * 44f - 10f);
                float s = Mathf.Sin(u * Mathf.PI);
                glints[i].localScale = Vector3.one * (0.35f + 0.95f * s);
                glints[i].localEulerAngles = new Vector3(0f, 0f, u * 45f);
                Color c0 = i % 2 == 0 ? Color.white : C.Hex("#FFE45C");
                glintImgs[i].color = new Color(c0.r, c0.g, c0.b, s * 0.96f);
            }
        }
    }

    public class HoldToSee : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public GameObject card; public UnityEngine.UI.Image dim; public UnityEngine.UI.Text label; public string held; string idle = "HOLD TO SEE";
        public Action onDown, onUp;   // U-256: ring the still-standing building while held
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(false); dim.color = new Color(0, 0, 0, 0); label.text = held; if (onDown != null) onDown(); }
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { card.SetActive(true); dim.color = new Color(0.05f, 0.09f, 0.19f, 0.52f); label.text = idle; if (onUp != null) onUp(); }
        void OnDestroy() { if (onUp != null) onUp(); }
    }

    // U-92: moment lesson pill (web intro.js #inMom / #inSwipe): a warm cream label pill with crisp ink lip that never takes
    // taps or drags (the game keeps playing under it). swipe: centred with directional chevrons + arched sweeping hand under it.
    // Otherwise it sits above the TNT pocket with a downward pointer (and clears Hud.placeHintR while visible).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Moment : MonoBehaviour
    {
        static int activeDockCount;
        public static bool ActiveDockHint => activeDockCount > 0;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { activeDockCount = 0; }

        RectTransform pill, hand, ptr, chevL, chevR, track;
        UnityEngine.UI.Image chevLImg, chevRImg;
        bool swipe, outing, dockCounted;
        float t;
        public Func<Vector2?> above;

        void ReleaseDockCount()
        {
            if (!dockCounted) return;
            dockCounted = false;
            if (activeDockCount > 0) activeDockCount--;
        }

        void OnDestroy() { ReleaseDockCount(); }

        public static Moment Make(string text, bool swipe)
        {
            var r = UI.Full("moment", UI.root); r.SetAsLastSibling();
            var cg = r.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
            var m = r.gameObject.AddComponent<Moment>(); m.swipe = swipe;
            if (!swipe) { m.dockCounted = true; activeDockCount++; }

            var size = UI.Size;
            float pillH = 40f;
            float maxW = Mathf.Max(180f, size.x - 24f);

            // Outer wrapper holds rim + cream face + callout pointer so pop-in scale & screen clamping move as one unit
            var pillWrap = UI.Node("pill", r);
            pillWrap.pivot = new Vector2(0.5f, 0.5f);
            m.pill = pillWrap;

            var rim = UI.Img("rim", pillWrap, "ui-pill-hud-dark", Color.white);
            rim.raycastTarget = false;

            var bg = UI.Img("bg", pillWrap, "ui-pill-cream", Color.white);
            bg.raycastTarget = false;

            string momentLabel = text ?? "";
            if (momentLabel.Equals("Blast again!", StringComparison.OrdinalIgnoreCase)) momentLabel = "Blast Again!";
            else if (momentLabel.Equals("Swipe to turn", StringComparison.OrdinalIgnoreCase)) momentLabel = "Swipe to Turn";
            var tx = UI.Txt("t", bg.transform, momentLabel, 20, C.Ink, true, TextAnchor.MiddleCenter);
            tx.font = UI.bodyBold;
            tx.horizontalOverflow = HorizontalWrapMode.Overflow;
            tx.raycastTarget = false;

            float padSide = swipe ? 76f : 56f;
            float w = Mathf.Clamp(tx.preferredWidth + padSide, 168f, maxW);
            if (tx.preferredWidth + padSide > maxW && tx.preferredWidth > 1f)
                tx.fontSize = Mathf.Clamp(Mathf.FloorToInt(20f * (maxW - padSide) / tx.preferredWidth), 15, 20);

            pillWrap.sizeDelta = new Vector2(w, pillH);

            // Explicit sizeDelta on centered anchors so UI.FitSlice reads exact height on frame 0
            rim.rectTransform.anchorMin = rim.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rim.rectTransform.anchoredPosition = new Vector2(0f, -0.5f);
            rim.rectTransform.sizeDelta = new Vector2(w + 6f, pillH + 6f);
            UI.FitSlice(rim);

            bg.rectTransform.anchorMin = bg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            bg.rectTransform.anchoredPosition = Vector2.zero;
            bg.rectTransform.sizeDelta = new Vector2(w, pillH);
            UI.FitSlice(bg);

            if (swipe)
            {
                UI.Stretch(tx.rectTransform, 34f, 1f, 34f, 2f);

                var cl = UI.Img("chevL", bg.transform, "ui-ic-white-chevron", C.Hex("#D97A2B"));
                cl.type = UnityEngine.UI.Image.Type.Simple; cl.preserveAspect = true; cl.raycastTarget = false;
                UI.Place(cl.rectTransform, new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(14f, 14f), new Vector2(0.5f, 0.5f));
                cl.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                m.chevL = cl.rectTransform; m.chevLImg = cl;

                var cr = UI.Img("chevR", bg.transform, "ui-ic-white-chevron", C.Hex("#D97A2B"));
                cr.type = UnityEngine.UI.Image.Type.Simple; cr.preserveAspect = true; cr.raycastTarget = false;
                UI.Place(cr.rectTransform, new Vector2(1f, 0.5f), new Vector2(-18f, 0f), new Vector2(14f, 14f), new Vector2(0.5f, 0.5f));
                m.chevR = cr.rectTransform; m.chevRImg = cr;

                var tr = UI.Img("track", r, "ui-pill-dark-trans", new Color(1f, 1f, 1f, 0.42f));
                tr.raycastTarget = false;
                m.track = tr.rectTransform;
                m.track.sizeDelta = new Vector2(164f, 8f);
                UI.FitSlice(tr);

                var h = UI.Img("hand", r, "ic-hand");
                h.type = UnityEngine.UI.Image.Type.Simple; h.preserveAspect = true; h.raycastTarget = false;
                m.hand = h.rectTransform; m.hand.sizeDelta = new Vector2(64f, 64f); m.hand.pivot = new Vector2(0.22f, 0.85f);
            }
            else
            {
                var ic = UI.Img("ic", bg.transform, "ic-tnt");
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(19f, 0f), new Vector2(21f, 21f), new Vector2(0.5f, 0.5f));
                UI.Stretch(tx.rectTransform, 35f, 1f, 14f, 2f);

                // Crisp downward gold chevron kissing the bottom rim and aiming straight at the TNT pocket (enlarged per test-20261219-1816 §3)
                var pWrap = UI.Node("ptr", pillWrap);
                pWrap.anchorMin = pWrap.anchorMax = new Vector2(0.5f, 0.5f);
                pWrap.anchoredPosition = new Vector2(0f, -pillH * 0.5f - 10.5f);
                pWrap.sizeDelta = new Vector2(22f, 16f);
                pWrap.SetAsFirstSibling();
                var pSh = UI.Img("sh", pWrap, "ui-ic-white-chevron", C.Ink);
                pSh.type = UnityEngine.UI.Image.Type.Simple; pSh.preserveAspect = true; pSh.raycastTarget = false;
                pSh.rectTransform.sizeDelta = new Vector2(20f, 20f);
                pSh.rectTransform.anchoredPosition = new Vector2(0f, -0.5f);
                pSh.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                var pFg = UI.Img("fg", pWrap, "ui-ic-white-chevron", C.Hex("#FFD24A"));
                pFg.type = UnityEngine.UI.Image.Type.Simple; pFg.preserveAspect = true; pFg.raycastTarget = false;
                pFg.rectTransform.sizeDelta = new Vector2(14.5f, 14.5f);
                pFg.rectTransform.anchoredPosition = new Vector2(0f, 0.5f);
                pFg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                m.ptr = pWrap;
            }

            pillWrap.anchoredPosition = new Vector2(0f, swipe ? -0.5f * size.y + UI.BotSafeCss + 190f : -0.5f * size.y + 108f);
            if (m.track != null) m.track.anchoredPosition = pillWrap.anchoredPosition + new Vector2(0f, -46f);
            pillWrap.localScale = Save.D.rm ? Vector3.one : Vector3.zero;
            m.Update();
            return m;
        }

        void Update()
        {
            if (pill == null) return;
            t += Time.unscaledDeltaTime;
            if (!outing) pill.localScale = Vector3.one * (Save.D.rm ? 1f : UI.PopIn(Mathf.Clamp01(t / 0.3f)));
            var size = UI.Size;
            if (!swipe && above != null)
            {
                var sp = above();
                if (sp.HasValue)
                {
                    Vector2 p;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, sp.Value, null, out p);
                    float halfW = Mathf.Max(0f, size.x * 0.5f - (pill.sizeDelta.x * 0.5f + 3f) - 8f);
                    float px = Mathf.Clamp(p.x, -halfW, halfW);
                    float bob = Save.D.rm ? 0f : 1.5f * Mathf.Sin(t * 3.8f);
                    // Sits at y = 84.5..130.5 CSS px above bottom (clears dock 80, hides placeHintR, and stays below Toast 132.7 at 1080x1920)
                    pill.anchoredPosition = new Vector2(px, p.y + pill.sizeDelta.y * 0.5f + 14f + bob);
                    if (ptr != null)
                    {
                        float ptrX = Mathf.Clamp(p.x - px, -pill.sizeDelta.x * 0.5f + 22f, pill.sizeDelta.x * 0.5f - 22f);
                        ptr.anchoredPosition = new Vector2(ptrX, -pill.sizeDelta.y * 0.5f - 10.5f);
                    }
                }
            }
            if (hand != null)
            {
                float s = Save.D.rm ? 0f : Mathf.Sin(t * 2.6f);
                float arcY = Save.D.rm ? -44f : (-46f + 5f * (1f - s * s));
                hand.anchoredPosition = pill.anchoredPosition + new Vector2(68f * s, arcY);
                hand.localRotation = Save.D.rm ? Quaternion.identity : Quaternion.Euler(0f, 0f, -10f * s);
                if (track != null) track.anchoredPosition = pill.anchoredPosition + new Vector2(0f, -46f);
                if (chevL != null && chevR != null)
                {
                    float lP = Save.D.rm ? 0f : Mathf.Clamp01(-s);
                    float rP = Save.D.rm ? 0f : Mathf.Clamp01(s);
                    chevL.anchoredPosition = new Vector2(18f - 3f * lP, 0f);
                    chevR.anchoredPosition = new Vector2(-18f + 3f * rP, 0f);
                    if (chevLImg != null) chevLImg.color = Color.Lerp(C.Hex("#D97A2B"), C.Hex("#FF6A1A"), lP);
                    if (chevRImg != null) chevRImg.color = Color.Lerp(C.Hex("#D97A2B"), C.Hex("#FF6A1A"), rP);
                }
            }
        }

        public void Out()
        {
            if (outing) return;
            outing = true;
            UI.Run(OutRun());
        }

        IEnumerator OutRun()
        {
            var cg = GetComponent<CanvasGroup>();
            var pl = pill;
            yield return UI.Tween(0.25f, x => { if (cg != null) cg.alpha = 1f - x; if (pl != null) pl.localScale = Vector3.one * (1f - 0.1f * x); });
            if (this != null) Destroy(gameObject);
        }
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
        public bool noHand;          // U-256: ring only (lose card "still standing" ring)
        public float life = -1f;     // U-256: > 0 = destroy itself after this many unscaled seconds
        Texture2D ringTex, standTex;
        Sprite standSpr;
        bool standInit;
        readonly List<Bounds> standBoxes = new List<Bounds>();
        readonly List<RectTransform> standRings = new List<RectTransform>();
        readonly List<Vector2> standCenters = new List<Vector2>();
        readonly List<float> standRadii = new List<float>();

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
            t.ringTex = RingTex();
            ringI.sprite = Sprite.Create(t.ringTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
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
            if (ring != null) { var im = ring.GetComponent<UnityEngine.UI.Image>(); if (im != null && im.sprite != null && im.sprite != standSpr) Destroy(im.sprite); }
            if (ringTex != null) { Destroy(ringTex); ringTex = null; }   // U-256: was left behind on every Make
            if (standSpr != null) { Destroy(standSpr); standSpr = null; }
            if (standTex != null) { Destroy(standTex); standTex = null; }
        }

        // U-268(c): Crisp compact gold-and-navy ring texture for Hold to See standing-building markers
        static Texture2D StandRingTex()
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[128 * 128];
            Color ink = C.Hex("#13203A");
            Color gold = C.Hex("#FFD83D");
            Color hi = C.Hex("#FFF7C2");
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float d = new Vector2(x - 63.5f, y - 63.5f).magnitude / 64f;
                    float outerMask = Mathf.Clamp01((0.94f - d) * 28f) * Mathf.Clamp01((d - 0.64f) * 28f);
                    float goldMask = Mathf.Clamp01((0.88f - d) * 32f) * Mathf.Clamp01((d - 0.70f) * 32f);
                    float hiMask = Mathf.Clamp01((0.83f - d) * 36f) * Mathf.Clamp01((d - 0.75f) * 36f);
                    Color c = Color.Lerp(ink, gold, goldMask);
                    c = Color.Lerp(c, hi, hiMask * 0.55f);
                    c.a = outerMask * 0.96f;
                    px[y * 128 + x] = c;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-268(c): Collect every still-standing building (same >=50% mass criterion as Game.StillStanding) so marker count always matches the Lose card text
        void InitStandingMarkers()
        {
            standInit = true;
            standBoxes.Clear();
            standRings.Clear();
            var sim = UnityEngine.Object.FindAnyObjectByType<Sim>();
            if (sim == null || sim.blocks == null || sim.L == null) return;
            var tot = new Dictionary<string, float>();
            var up = new Dictionary<string, float>();
            var boxes = new Dictionary<string, Bounds>();
            foreach (var b in sim.blocks)
            {
                if (b == null || b.anchor || b.keep || b.prop) continue;
                string id = b.d != null && b.d.bid != null ? b.d.bid : "";
                if (id.Length == 0) continue;
                float tv; tot.TryGetValue(id, out tv); tot[id] = tv + b.mass;
                if (b.dead || !sim.Standing(b)) continue;
                if (b.spawn.y - b.P.y > sim.L.standDrop && b.P.y < sim.L.groundY) continue;
                float uv; up.TryGetValue(id, out uv); up[id] = uv + b.mass;
                var bx = new Bounds(b.P, b.half * 2f);
                if (!boxes.TryGetValue(id, out var acc)) boxes[id] = bx;
                else { acc.Encapsulate(bx); boxes[id] = acc; }
            }
            foreach (var kv in up)
            {
                if (kv.Value < 0.5f * tot[kv.Key]) continue;
                if (boxes.TryGetValue(kv.Key, out var bx)) standBoxes.Add(bx);
            }
            if (standBoxes.Count == 0) return;

            standTex = StandRingTex();
            standSpr = Sprite.Create(standTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            var r0 = ring.GetComponent<UnityEngine.UI.Image>();
            if (r0 != null) { if (r0.sprite != null) Destroy(r0.sprite); r0.sprite = standSpr; r0.color = Color.white; }
            standRings.Add(ring);
            for (int i = 1; i < standBoxes.Count; i++)
            {
                var im = UI.Img("standRing" + i, transform, null, Color.white);
                im.sprite = standSpr; im.raycastTarget = false;
                standRings.Add(im.rectTransform);
            }
        }

        void UpdateStandingMarkers()
        {
            if (target != null) target();   // keep Game.seeRing.radius updated for bench compatibility
            hand.gameObject.SetActive(false);
            label.gameObject.SetActive(false);
            if (dimImg != null) dimImg.gameObject.SetActive(false);
            var cam = Camera.main;
            if (cam == null)
            {
                for (int i = 0; i < standRings.Count; i++) standRings[i].gameObject.SetActive(false);
                return;
            }
            standCenters.Clear();
            standRadii.Clear();
            float invScale = 1f / Mathf.Max(0.01f, UI.Scale);
            for (int i = 0; i < standBoxes.Count; i++)
            {
                var box = standBoxes[i];
                Vector2 lo = new Vector2(float.MaxValue, float.MaxValue), hi = new Vector2(float.MinValue, float.MinValue);
                bool ok = true;
                for (int c = 0; c < 8; c++)
                {
                    var w = new Vector3((c & 1) == 0 ? box.min.x : box.max.x, (c & 2) == 0 ? box.min.y : box.max.y, (c & 4) == 0 ? box.min.z : box.max.z);
                    var s = cam.WorldToScreenPoint(w);
                    if (s.z <= 0f) { ok = false; break; }
                    lo = Vector2.Min(lo, new Vector2(s.x, s.y));
                    hi = Vector2.Max(hi, new Vector2(s.x, s.y));
                }
                if (!ok) { standCenters.Add(Vector2.zero); standRadii.Add(-1f); continue; }
                Vector2 mid = new Vector2((lo.x + hi.x) * 0.5f, Mathf.Lerp(lo.y, hi.y, 0.58f));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, mid, null, out var p);
                Vector2 half = (hi - lo) * 0.5f * invScale;
                // Compact marker strictly inside each building's visible upper footprint so it never cuts across adjacent roofs
                float r = Mathf.Clamp(Mathf.Min(half.x, half.y) * 0.44f, 18f, 28f);
                standCenters.Add(p);
                standRadii.Add(r);
            }
            // Shrink neighboring markers slightly if two standing buildings sit very close in screen space
            for (int a = 0; a < standRadii.Count; a++)
            {
                if (standRadii[a] <= 0f) continue;
                for (int b = a + 1; b < standRadii.Count; b++)
                {
                    if (standRadii[b] <= 0f) continue;
                    float dist = Vector2.Distance(standCenters[a], standCenters[b]);
                    float maxSum = Mathf.Max(28f, dist - 6f);
                    float sum = standRadii[a] + standRadii[b];
                    if (sum > maxSum)
                    {
                        float k = maxSum / sum;
                        standRadii[a] = Mathf.Max(15f, standRadii[a] * k);
                        standRadii[b] = Mathf.Max(15f, standRadii[b] * k);
                    }
                }
            }
            float pul = (Save.D != null && Save.D.rm) ? 1f : (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
            for (int i = 0; i < standRings.Count; i++)
            {
                bool on = i < standRadii.Count && standRadii[i] > 0f;
                standRings[i].gameObject.SetActive(on);
                if (!on) continue;
                standRings[i].anchoredPosition = standCenters[i];
                standRings[i].sizeDelta = Vector2.one * (standRadii[i] * 2f * pul);
            }
            if (standRadii.Count > 0 && standRadii[0] > 0f) radius = standRadii[0];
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
            if (life > 0f)
            {
                life -= Time.unscaledDeltaTime;
                if (life <= 0f) { Destroy(gameObject); return; }
            }
            if (noHand && !dim)
            {
                if (!standInit) InitStandingMarkers();
                if (standRings.Count > 0) { UpdateStandingMarkers(); return; }
            }
            var sp = target != null ? target() : null;
            bool on = sp.HasValue;
            ring.gameObject.SetActive(on); hand.gameObject.SetActive(on && !noHand); label.gameObject.SetActive(on);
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

    // ---------------------------------------------------------------- U-102 Step (4): Network-Agnostic Mock Ads Layer
    // Zero ad network SDKs, zero network branding. Delegates automatically to Services.Ads once a real SDK is wired;
    // in Editor & Development builds provides a Sandbox Ad preview modal + full cadence/guard logging:
    // - Rewarded (L5+): win_x2, lose_tnt, booster_free_<key> (1/level/type); stays available even after buying No Ads.
    // - Interstitial (L15+, POST-WIN ONLY — NEVER after Lose): skips when noAds, <L15, first 120s of session,
    //   before Boss, right after RV (<60s), <2 wins since last interstitial, or <90s cooldown.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class MockAds
    {
        public const int RewardedFromLevel = Economy.RvFromLevel;
        public const int InterstitialFromLevel = Economy.InterstitialFromLevel;
        public const float SessionGraceSec = Economy.AdSessionGraceSec;
        public const float InterstitialCooldownSec = Economy.AdInterstitialCooldownSec;
        public const float PostRewardedCooldownSec = Economy.AdPostRewardedCooldownSec;
        public const int WinsBetweenInterstitials = Economy.AdWinsBetweenInterstitials;

        static float sessionStart = -1f;
        static float lastIntTime = -999f;
        static float lastRvTime = -999f;
        static int winsSinceInt;
        static int intShownSession;
        static Game lastGameRef;
        static string lastIntDecision = "";
        static readonly HashSet<string> freeBoosterUsed = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            sessionStart = -1f;
            lastIntTime = -999f;
            lastRvTime = -999f;
            rvBusySince = -1f;
            winsSinceInt = 0;
            intShownSession = 0;
            lastGameRef = null;
            lastIntDecision = "";
            freeBoosterUsed.Clear();
        }

        public static bool AllowMockAds { get { return Store.Sandbox; } }
        // U-265: the real network is asked only when the master switch is on (Services.RewardedOn, OFF by default)
        public static bool RealRewardedReady() { return Services.RewardedOn && Services.Ads != null && !(Services.Ads is StubAds) && Services.Ads.RewardedReady(); }
        // U-265: one rewarded ad at a time (a double tap on a reward button opened two ads = two rewards); freed by the answer,
        // or after RvBusyMaxSec if a network never answers
        public const float RvBusyMaxSec = 90f;
        static float rvBusySince = -1f;
        public static bool RewardedBusy { get { return rvBusySince >= 0f && Time.realtimeSinceStartup - rvBusySince < RvBusyMaxSec; } }
        public static bool RewardedAvailable() { return RealRewardedReady() || AllowMockAds; }
        public static bool UsingRealAdsSdk() { return Services.Ads != null && !(Services.Ads is StubAds); }

        public static int WinsSinceInterstitial { get { return winsSinceInt; } }
        public static int InterstitialShownCount { get { return intShownSession; } }
        public static string LastInterstitialDecision { get { return lastIntDecision; } }

        // Editor/QA test helper: simulates session age & resets cadence counters cleanly without waiting 2 real minutes
        public static void ResetSessionForTest(float fakeElapsedSec = 0f, int initialWinsSinceInt = 0)
        {
            float now = Time.realtimeSinceStartup;
            sessionStart = now - Mathf.Max(0f, fakeElapsedSec);
            lastIntTime = -999f;
            lastRvTime = -999f;
            winsSinceInt = Mathf.Max(0, initialWinsSinceInt);
            rvBusySince = -1f;
            intShownSession = 0;
            lastIntDecision = "";
            freeBoosterUsed.Clear();
        }

        static void EnsureSession()
        {
            if (sessionStart < 0f) sessionStart = Time.realtimeSinceStartup;
        }

        static void SyncCurrentRun()
        {
            var g = UnityEngine.Object.FindAnyObjectByType<Game>();
            if (g != lastGameRef)
            {
                lastGameRef = g;
                freeBoosterUsed.Clear();
            }
        }

        public static void RecordWin()
        {
            EnsureSession();
            winsSinceInt++;
            freeBoosterUsed.Clear();
        }

        public static bool CanClaimFreeBooster(string boosterKey)
        {
            if (string.IsNullOrEmpty(boosterKey) || !RewardedAvailable()) return false;
            SyncCurrentRun();
            if (lastGameRef != null) return !lastGameRef.RvBoosterUsed;   // U-147.7: shared per-try cap (max 1 booster RV per try)
            return freeBoosterUsed.Count == 0;
        }

        public static void MarkFreeBoosterClaimed(string boosterKey)
        {
            if (string.IsNullOrEmpty(boosterKey)) return;
            SyncCurrentRun();
            freeBoosterUsed.Add(boosterKey);
            if (lastGameRef != null) lastGameRef.MarkRvBoosterUsed();
        }

        public static void ShowRewarded(string placement, string rewardDesc, Action<bool> done)
        {
            // U-129a: one answer per ad, whatever the network's SDK sends (a second "completed" paid twice)
            if (RewardedBusy) { Services.Log("rv_busy:" + placement); return; }   // U-265: the open ad answers; this tap does nothing
            var answer = done; bool answered = false;
            rvBusySince = Time.realtimeSinceStartup;
            done = ok => { if (answered) return; answered = true; rvBusySince = -1f; if (answer != null) answer(ok); };
            EnsureSession();
            Services.Log("rv_tap:" + placement);
            Services.Analytics.Event("ad_rv_tap", new Dictionary<string, object> { { "placement", placement }, { "mock", !RealRewardedReady() } });

            if (RealRewardedReady())
            {
                Services.Ads.ShowRewarded(placement, ok =>
                {
                    if (ok)
                    {
                        lastRvTime = Time.realtimeSinceStartup;
                        Services.Log("rv_complete:" + placement);
                        Services.Analytics.Event("ad_rv_complete", new Dictionary<string, object> { { "placement", placement }, { "mock", false } });
                        Services.Analytics.Event("ad_rv_reward", new Dictionary<string, object> { { "placement", placement }, { "mock", false } });
                    }
                    else
                    {
                        Services.Log("rv_cancel:" + placement);
                        Services.Analytics.Event("ad_rv_cancel", new Dictionary<string, object> { { "placement", placement }, { "mock", false } });
                    }
                    done?.Invoke(ok);
                });
                return;
            }

            if (!AllowMockAds || UI.root == null)
            {
                Services.Log("rv_unavailable:" + placement);
                done?.Invoke(false);
                return;
            }

            // Sandbox Rewarded Ad Preview Modal (zero real network/SDK)
            var m = UI.Full("mockAdModal", UI.root); m.SetAsLastSibling();
            UI.Blocker(m, new Color(0.03f, 0.06f, 0.14f, 0.80f));
            var col = UI.SafeColumn("col", m, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(332, 316));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 52, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(panel.transform, Store.TestStore ? "TEST STORE · AD" : "TEST · SANDBOX AD", Vector2.zero, 260f, 68f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var tagWrap = UI.Node("tagWrap", panel.transform);
            tagWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            var tagPill = UI.Img("tagPill", tagWrap, "ui-pill-hud-dark");
            tagPill.raycastTarget = false;
            UI.Place(tagPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 24));
            UI.FitSlice(tagPill);
            var tagTxt = UI.Txt("t", tagPill.transform, "REWARDED · " + (placement ?? "ad").ToUpperInvariant(), 11, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter);
            tagTxt.font = UI.bodyBold; tagTxt.resizeTextForBestFit = true; tagTxt.resizeTextMinSize = 9; tagTxt.resizeTextMaxSize = 11;
            UI.Stretch(tagTxt.rectTransform, 8f, 2f, 8f, 2f);

            var box = UI.Img("box", panel.transform, "ui-pill-ice");
            var bVlg = box.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(14, 14, 12, 12); bVlg.spacing = 8f;
            bVlg.childAlignment = TextAnchor.MiddleCenter;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;

            var playWrap = UI.Node("playWrap", box.transform);
            playWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            var playBadge = UI.Img("playBadge", playWrap, "ui-btn-sq-navy");
            playBadge.raycastTarget = false;
            UI.Place(playBadge.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 46));
            var playIc = UI.Img("ic", playBadge.transform, "ui-ic-white-play");
            playIc.type = UnityEngine.UI.Image.Type.Simple; playIc.preserveAspect = true; playIc.raycastTarget = false;
            UI.Stretch(playIc.rectTransform, 11f, 11f, 11f, 11f);

            var rewTxt = UI.Txt("rew", box.transform, rewardDesc ?? "Bonus Reward", 15, C.Ink, true, TextAnchor.MiddleCenter);
            rewTxt.font = UI.bodyBold; rewTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            rewTxt.gameObject.AddComponent<LayoutElement>().minHeight = 22f;

            var note = UI.Txt("note", panel.transform, "Mock ad preview — no real ad SDK attached.", 12, C.Hex("#6B4208"), false, TextAnchor.MiddleCenter);
            note.font = UI.bodyBold;
            note.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            var row = UI.Node("btns", panel.transform);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 10f; hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;

            var skipBtn = UI.Btn("skipAd", row, "ui-pill-ice", "SKIP", 16, () =>
            {
                Services.Log("rv_mock_skip:" + placement);
                Services.Analytics.Event("ad_rv_cancel", new Dictionary<string, object> { { "placement", placement }, { "mock", true } });
                UnityEngine.Object.Destroy(m.gameObject);
                done?.Invoke(false);
            }, C.Ink, Color.clear);
            if (skipBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text st) st.font = UI.bodyBold;

            var okBtn = UI.Btn("completeAd", row, "ui-btn-green-rect", "COMPLETE AD", 15, () =>
            {
                lastRvTime = Time.realtimeSinceStartup;
                Services.Log("rv_mock_ok:" + placement);
                Services.Analytics.Event("ad_rv_complete", new Dictionary<string, object> { { "placement", placement }, { "mock", true } });
                Services.Analytics.Event("ad_rv_reward", new Dictionary<string, object> { { "placement", placement }, { "mock", true } });
                UnityEngine.Object.Destroy(m.gameObject);
                done?.Invoke(true);
            }, Color.white, C.Hex("#135E24"));
            if (okBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ot) { ot.font = UI.bodyBold; UI.Stretch(ot.rectTransform, 6f, 6f, 6f, 3f); }

            UI.Run(UI.Tween(0.20f, x => { if (panel != null) panel.transform.localScale = Vector3.one * UI.PopIn(x); }));
        }

        // POST-WIN Interstitial ONLY (never called after Lose!)
        public static void TryShowPostWinInterstitial(int levelN, string placement, bool watchedRvThisWin, Action onContinue)
        {
            EnsureSession();
            float now = Time.realtimeSinceStartup;

            if (Save.D.shop.noAds)
            {
                lastIntDecision = "skip:no_ads"; Services.Log("int_skip:no_ads");
                onContinue?.Invoke(); return;
            }
            if (levelN < InterstitialFromLevel)
            {
                lastIntDecision = "skip:below_L15"; Services.Log("int_skip:below_L15:" + levelN);
                onContinue?.Invoke(); return;
            }
            if (now - sessionStart < SessionGraceSec)
            {
                lastIntDecision = "skip:grace_120s"; Services.Log("int_skip:grace_120s");
                onContinue?.Invoke(); return;
            }
            var nextLi = App.I != null ? App.I.Info(levelN) : null;
            if (nextLi != null && nextLi.boss)
            {
                lastIntDecision = "skip:before_boss"; Services.Log("int_skip:before_boss");
                onContinue?.Invoke(); return;
            }
            if (watchedRvThisWin || (now - lastRvTime < PostRewardedCooldownSec))
            {
                lastIntDecision = "skip:after_rv"; Services.Log("int_skip:after_rv");
                onContinue?.Invoke(); return;
            }
            if (winsSinceInt < WinsBetweenInterstitials)
            {
                lastIntDecision = "skip:wins_lt_2"; Services.Log("int_skip:wins_lt_2:" + winsSinceInt);
                onContinue?.Invoke(); return;
            }
            if (now - lastIntTime < InterstitialCooldownSec)
            {
                lastIntDecision = "skip:cooldown_90s"; Services.Log("int_skip:cooldown_90s");
                onContinue?.Invoke(); return;
            }

            bool isMock = !UsingRealAdsSdk();
            if (isMock && (!AllowMockAds || UI.root == null))
            {
                lastIntDecision = "skip:no_sdk";
                Services.Log("int_skip:no_sdk");
                onContinue?.Invoke();
                return;
            }

            // All cadence guards passed: fire interstitial!
            winsSinceInt = 0;
            lastIntTime = now;
            intShownSession++;
            lastIntDecision = "shown:" + placement;
            Services.Ads?.ShowInterstitial(placement, levelN - 1);
            Services.Analytics.Event("ad_int_show", new Dictionary<string, object>
            {
                { "placement", placement }, { "level", levelN }, { "mock", isMock }
            });

            if (!isMock)
            {
                onContinue?.Invoke();
                return;
            }

            // Sandbox Interstitial Preview Modal (with Remove Ads upsell & instant Continue)
            var m = UI.Full("mockIntModal", UI.root); m.SetAsLastSibling();
            UI.Blocker(m, new Color(0.03f, 0.05f, 0.12f, 0.88f));
            var col = UI.SafeColumn("col", m, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(332, 336));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 52, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(panel.transform, Store.TestStore ? "TEST STORE · AD" : "TEST · SANDBOX AD", Vector2.zero, 260f, 68f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var tagWrap = UI.Node("tagWrap", panel.transform);
            tagWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            var tagPill = UI.Img("tagPill", tagWrap, "ui-pill-hud-dark");
            tagPill.raycastTarget = false;
            UI.Place(tagPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(256, 24));
            UI.FitSlice(tagPill);
            var tagTxt = UI.Txt("t", tagPill.transform, "INTERSTITIAL · POST-WIN · LV." + levelN, 11, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter);
            tagTxt.font = UI.bodyBold; tagTxt.resizeTextForBestFit = true; tagTxt.resizeTextMinSize = 9; tagTxt.resizeTextMaxSize = 11;
            UI.Stretch(tagTxt.rectTransform, 8f, 2f, 8f, 2f);

            var box = UI.Img("box", panel.transform, "ui-pill-ice");
            var bVlg = box.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(14, 14, 10, 10); bVlg.spacing = 6f;
            bVlg.childAlignment = TextAnchor.MiddleCenter;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;

            var desc = UI.Txt("desc", box.transform, "Full-screen ad break (mock)\nPost-win only from Lv.15+ (≥2 wins & ≥90s)\nNever shown after losing.", 13, C.Ink, true, TextAnchor.MiddleCenter);
            desc.font = UI.bodyBold; desc.horizontalOverflow = HorizontalWrapMode.Wrap; desc.lineSpacing = 1.12f;
            desc.gameObject.AddComponent<LayoutElement>().minHeight = 56f;

            var contWrap = UI.Node("contWrap", panel.transform);
            contWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            var contBtn = UI.Btn("closeInt", contWrap, "ui-btn-green-rect", "CLOSE & CONTINUE", 18, () =>
            {
                Services.Log("int_mock_close:" + placement);
                UnityEngine.Object.Destroy(m.gameObject);
                onContinue?.Invoke();
            }, Color.white, C.Hex("#135E24"));
            if (contBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct) { ct.font = UI.bodyBold; UI.Stretch(ct.rectTransform, 8f, 6f, 8f, 3f); }
            UI.Place((RectTransform)contBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(262, 52));

            if (Store.NoAdsForSale)   // U-228
            {
                var naDef = Iap.NoAds;
                string pStr = Store.Price(naDef.id);
                var naWrap = UI.Node("naWrap", panel.transform);
                naWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;
                var naBtn = UI.Btn("removeAdsInt", naWrap, "ui-btn-gold-rect", "REMOVE ADS · " + pStr, 15, () =>
                {
                    Overlays.BuyInline(m, naDef.id, "REMOVE ADS", "Removes all interstitial ads forever\n(Rewarded bonuses stay free!)", () =>
                    {
                        UI.Toast("Remove Ads activated!");
                        if (m == null) return;   // already closed: the game has moved on
                        UnityEngine.Object.Destroy(m.gameObject);
                        onContinue?.Invoke();
                    });
                }, Color.white, C.Hex("#7D3B02"));
                if (naBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text nat) { nat.font = UI.bodyBold; UI.Stretch(nat.rectTransform, 8f, 4f, 8f, 2f); }
                UI.Place((RectTransform)naBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(246, 40));
            }

            UI.Run(UI.Tween(0.20f, x => { if (panel != null) panel.transform.localScale = Vector3.one * UI.PopIn(x); }));
        }
    }
}
