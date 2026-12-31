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
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class Screens : MonoBehaviour
    {
        public static Screens I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; shopEdgeFadeTopSpr = null; shopEdgeFadeBotSpr = null; homeDotSpr = null; }

        RectTransform home, map, settings, shop, iapModal, offerModal, dailyModal, chestModal, shopCoinPill, mapSoonRt;
        Coroutine soonBumpCo;
        SteelChestView homeChestView;
        UnityEngine.UI.Image homeChestPillImg, homeChestGlowImg, areaBarFill;
        UnityEngine.UI.Image[] homeChestDots;
        UnityEngine.UI.Text homeChestProgTxt;
        int homeChestProg = -1;
        static Sprite homeDotSpr;
        UnityEngine.UI.Text homeCoins, playLevelTxt, mapCoins, shopCoins, areaText, starterTimerTxt, offerChipLabelTxt, offerChipTimerTxt, offerModalTimerTxt;
        UnityEngine.UI.Image playImg, dailyRedDot, offerChipIconImg;
        GameObject offerChipGo;
        string liveOfferId, shopShownOfferId, offerModalId;
        long liveOfferSecs, shopOfferSecs, offerModalSecs;
        float liveOfferRefT, shopOfferRefT, offerModalRefT, homeBuiltW, homeBuiltH;
        Action homeRefresher;
        readonly List<Action> refreshers = new List<Action>();

        // U-102 Step (5): Standard Unity IAP / App Store / Google Play SKU mapping (Bundle ID: hitmaker.puzzlecity.cityblast)
        public const string IapBundlePrefix = "hitmaker.puzzlecity.cityblast.";

        public static string StoreSku(string internalId)
        {
            switch (internalId)
            {
                case "no_ads":       return IapBundlePrefix + "noads";
                case "starter":      return IapBundlePrefix + "starter";
                case "piggy_bank":   return IapBundlePrefix + "piggybank";
                case "fail_offer":   return IapBundlePrefix + "failoffer";
                case "rescue_pack":  return IapBundlePrefix + "rescue.pack";
                case "rescue_mega":  return IapBundlePrefix + "rescue.mega";
                case "progress_1":   return IapBundlePrefix + "progress.1";
                case "progress_2":   return IapBundlePrefix + "progress.2";
                case "bundle_small": return IapBundlePrefix + "bundle.small";
                case "bundle_mega":  return IapBundlePrefix + "bundle.mega";
                case "coins_1":      return IapBundlePrefix + "coins.1000";
                case "coins_2":      return IapBundlePrefix + "coins.2800";
                case "coins_3":      return IapBundlePrefix + "coins.6200";
                case "coins_4":      return IapBundlePrefix + "coins.14000";
                case "coins_5":      return IapBundlePrefix + "coins.24000";
                case "coins_6":      return IapBundlePrefix + "coins.48000";
                case "coins_7":      return IapBundlePrefix + "coins.100000";
                default:             return IapBundlePrefix + (internalId ?? "item");
            }
        }

        internal static int SyncPiggyBank(bool write = true)
        {
            var pk = Save.D.shop.pk;
            if (pk == null) { pk = new List<int>(); Save.D.shop.pk = pk; }
            while (pk.Count < 2) pk.Add(0);
            int curLv = Mathf.Max(0, Save.D.level);
            if (curLv > pk[1])
            {
                int delta = curLv - pk[1];
                pk[0] = Mathf.Min(Economy.PiggyCap, pk[0] + delta * Economy.PiggyPerLevel);
                pk[1] = curLv;
                if (write) Save.Write();
            }
            else if (curLv < pk[1])
            {
                pk[1] = curLv;
                if (write) Save.Write();
            }
            return Mathf.Clamp(pk[0], 0, Economy.PiggyCap);
        }

        // U-132 / U-133: single OfferCtx builder reading GameClock (no raw DateTime.Now)
        internal static OfferCtx OfferNow(bool afterLoss)
        {
            GameClock.Read();
            int open = 0; foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) open++;
            int pays; long lastPay; float usd; LivePays(out pays, out lastPay, out usd);
            return new OfferCtx
            {
                beaten = Save.D.level, now = GameClock.Now, day = GameClock.Day,
                canSell = Store.CanSell, boostersOpen = open,
                piggy = SyncPiggyBank(), piggyCap = Economy.PiggyCap,
                giftReady = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day),
                afterLoss = afterLoss,
                sess = Save.D.shop.sess, livePays = pays, lastPayT = lastPay, paidUsd = usd,
                buying = Store.AnyWaiting
            };
        }

        // U-261: real purchases only (Store.Deliver writes "live:<sku>:<unix time>#<txn>"; "mock:" ones are tests)
        internal static void LivePays(out int n, out long lastT, out float usd)
        {
            n = 0; lastT = 0; usd = 0f;
            var txn = Save.D.shop.txn; if (txn == null) return;
            foreach (var t in txn)
            {
                if (t == null || !t.StartsWith("live:", StringComparison.Ordinal)) continue;
                n++;
                int hash = t.IndexOf('#'); string head = hash >= 0 ? t.Substring(0, hash) : t;
                int colon = head.LastIndexOf(':');
                long at;
                if (colon > 5 && long.TryParse(head.Substring(colon + 1), out at)) { if (at > lastT) lastT = at; }
                string sku = colon > 5 ? head.Substring(5, colon - 5) : "";
                var d = Iap.All.Find(x => StoreSku(x.id) == sku);
                if (d != null) usd += d.usd;
            }
        }

        public void CheckHomeOffer(bool afterLoss)
        {
            // U-228(6) / U-227 C4: the auto cards are for a player on Home; a level already starting (App.Start after the studio
            // card, a quick Play) keeps them for the next Home arrival (the pick is not taken, OfferTiming unchanged)
            if (!AutoCardOk) { Refresh(); return; }
            var ctx = OfferNow(afterLoss);
            var pick = OfferTiming.OnHome(ref Save.D.shop.offer, ctx);
            Save.Write();
            Refresh();
            // U-225: "AREA N COMPLETE!" comes on the first Home arrival after a first win of an area's Boss (L10/20/30/40), with or
            // without a pack to sell (U-173(2) tied it to OfferKind.Timed, so L10/L40 and packless areas had none); the card picked
            // by OfferTiming (unchanged) opens after it.
            int area = afterLoss ? 0 : areaPending;
            areaPending = 0;
            if (area > 0) StartCoroutine(AreaCompleteThen(area, pick));
            else ShowHomePick(pick);
        }

        // U-225: set by Game.Win on the first win of a level 10k; cleared when the next level starts (Win card > Next skips Home)
        public int areaPending;

        bool AutoCardOk { get { return HomeVisible && (App.I == null || !App.I.InLevel); } }

        void ShowHomePick(OfferPick pick)
        {
            if (!AutoCardOk) return;   // U-228(6): Home was left while "AREA N COMPLETE!" ran; the pack waits on the chip / in the Shop
            if (pick.kind == OfferKind.Timed || pick.kind == OfferKind.Piggy)
                ShowOfferModal(pick, "home");
            else if (pick.kind == OfferKind.DailyGift)
            {
                if (Services.Analytics != null) Services.Analytics.Event("gift_show", new Dictionary<string, object> { { "step", DailyGift7.NextStep(Save.D.shop.gift) } });
                OnDailyTap();
            }
        }

        public const float AreaCompleteSecs = 1.2f;
        RectTransform areaDone;

        // U-173(2) / U-225 / U-287: K2 full-screen "AREA N COMPLETE!" celebration for AreaCompleteSecs (a tap ends it), then the Home card (if any)
        IEnumerator AreaCompleteThen(int area, OfferPick pick)
        {
            if (areaDone != null) { Destroy(areaDone.gameObject); areaDone = null; }
            float k = Overlays.K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            var ov = UI.Full("areaComplete", UI.root);
            ov.SetAsLastSibling();
            areaDone = ov;
            var cleanup = HideBackdropHudForModal(ov.gameObject);
            bool skip = false;
            var bl = Overlays.BuildK1Backdrop(ov, k, out _, 0.955f, withBotFade: false);
            var bb = bl.gameObject.AddComponent<UnityEngine.UI.Button>();
            bb.transition = UnityEngine.UI.Selectable.Transition.None;
            bb.navigation = new Navigation { mode = Navigation.Mode.None };
            bb.onClick.AddListener(() => { skip = true; });
            var col = UI.SafeColumn("col", ov, UI.MaxContentWidth);
            var areaBackFx = UI.Full("areaBackFx", col);
            Overlays.SpawnK2StaticConfetti(areaBackFx, k, seed: 7, count: 36);

            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);
            Overlays.BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            var card = UI.Node("panel", col);
            card.anchorMin = new Vector2(0.5f, 0f);
            card.anchorMax = new Vector2(0.5f, 1f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.offsetMin = new Vector2(-212f * k, (shortScr ? 68f : 92f) * k);
            card.offsetMax = new Vector2(212f * k, -(coinTopY + (shortScr ? 54f : 72f) * k));
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = (shortScr ? 14f : 22f) * k;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;

            // U-287 K2 4-layer celebratory "AREA N COMPLETE!"
            var hdrBox = UI.Node("hdrBox", card);
            float hdrH = (shortScr ? 122f : 146f) * k;
            hdrBox.sizeDelta = new Vector2(412f * k, hdrH);
            var hdrLe = hdrBox.gameObject.AddComponent<LayoutElement>();
            hdrLe.minWidth = hdrLe.preferredWidth = 412f * k; hdrLe.minHeight = hdrLe.preferredHeight = hdrH;
            var h1 = UI.CelebrateTxt("h1", hdrBox, "AREA " + area, (shortScr ? 52f : 60f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f);
            UI.Place(h1, new Vector2(0.5f, 1f), new Vector2(0f, -2f * k), new Vector2(400f * k, (shortScr ? 56f : 64f) * k), new Vector2(0.5f, 1f));
            var h2 = UI.CelebrateTxt("h2", hdrBox, "COMPLETE!", (shortScr ? 62f : 72f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f, bestFit: true, minFit: 36);
            UI.Place(h2, new Vector2(0.5f, 0f), new Vector2(0f, 2f * k), new Vector2(408f * k, (shortScr ? 70f : 82f) * k), new Vector2(0.5f, 0f));

            // Glowing 3-star hero cluster (rays + K2 warm halo centered 0 pt on star cluster)
            var starStage = UI.Node("starStage", card);
            float starH = (shortScr ? 186f : 220f) * k;
            starStage.sizeDelta = new Vector2(360f * k, starH);
            var starLe = starStage.gameObject.AddComponent<LayoutElement>();
            starLe.minWidth = starLe.preferredWidth = 360f * k; starLe.minHeight = starLe.preferredHeight = starH;

            var rays = UI.Img("areaRays", starStage, "ui-k-well-rays", new Color(1f, 0.90f, 0.56f, 0.48f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            float raySz = (shortScr ? 560f : 680f) * k;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(raySz, raySz));
            rays.gameObject.AddComponent<SlowSpin>();

            var glow = UI.Img("areaGlow", starStage, "ui-k2-win-glow");
            glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
            float glowSz = (shortScr ? 340f : 410f) * k;
            UI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(glowSz, glowSz));

            var stL = UI.Img("stL", starStage, "ic-star");
            stL.type = UnityEngine.UI.Image.Type.Simple; stL.preserveAspect = true; stL.raycastTarget = false;
            UI.Place(stL.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-86f * k, -14f * k), new Vector2(82f * k, 82f * k));
            stL.rectTransform.localEulerAngles = new Vector3(0f, 0f, 16f);
            UI.AddIconShadow(stL, -8f * k, 0.44f);
            var stR = UI.Img("stR", starStage, "ic-star");
            stR.type = UnityEngine.UI.Image.Type.Simple; stR.preserveAspect = true; stR.raycastTarget = false;
            UI.Place(stR.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(86f * k, -14f * k), new Vector2(82f * k, 82f * k));
            stR.rectTransform.localEulerAngles = new Vector3(0f, 0f, -16f);
            UI.AddIconShadow(stR, -8f * k, 0.44f);
            var stC = UI.Img("stC", starStage, "ic-star");
            stC.type = UnityEngine.UI.Image.Type.Simple; stC.preserveAspect = true; stC.raycastTarget = false;
            UI.Place(stC.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f * k), new Vector2(132f * k, 132f * k));
            UI.AddIconShadow(stC, -10f * k, 0.48f);

            bool nextOpen = App.I == null || area * 10 < App.I.levels.Count;   // U-225: the last area of the build has no next one
            int subFs = Mathf.Max(22, Mathf.RoundToInt(30f * k));
            var sub = UI.CardTxt("s", card, nextOpen ? "Area " + (area + 1) + " is open!" : "More levels soon!", subFs, C.Hex("#FFF3D6"), TextAnchor.MiddleCenter, C.Hex("#0A1A44"), 3.0f * k, 1.4f * k);
            sub.raycastTarget = false;
            sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 18; sub.resizeTextMaxSize = subFs;
            sub.rectTransform.sizeDelta = new Vector2(380f * k, 42f * k);
            var subLe = sub.gameObject.AddComponent<LayoutElement>();
            subLe.minWidth = subLe.preferredWidth = 380f * k; subLe.minHeight = subLe.preferredHeight = 42f * k;

            var tapHint = UI.CardTxt("tapHint", col, "Tap to continue", Mathf.Max(16, Mathf.RoundToInt(22f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A1A44"), 2.4f * k, 1.2f * k);
            tapHint.raycastTarget = false;
            UI.Place(tapHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 44f * k), new Vector2(320f * k, 36f * k), new Vector2(0.5f, 0f));

            if (Services.Haptics != null) Services.Haptics.Play("ui_tap");

            float t = 0f;
            while (t < AreaCompleteSecs && !skip && ov != null)
            {
                float pk = Mathf.Clamp01(t / 0.25f);   // pop in: 0.6 -> 1.06 -> 1.0
                float s = Save.D.rm ? 1f : (pk < 1f ? Mathf.Lerp(0.6f, 1.06f, pk) : Mathf.Lerp(1.06f, 1f, Mathf.Clamp01((t - 0.25f) / 0.15f)));
                if (card != null) card.localScale = new Vector3(s, s, 1f);
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            if (cleanup != null) cleanup.RestoreNow();
            if (ov != null) Destroy(ov.gameObject);
            if (areaDone == ov) areaDone = null;
            if (ov == null) yield break;   // Home was left meanwhile (HideAll): the pack waits for the chip / Shop
            ShowHomePick(pick);
        }

        void ShowOfferModal(OfferPick pick, string trigger)
        {
            var d = Iap.Get(pick.id);
            if (d == null || !Store.Sellable(d.id)) return;   // U-228: no pack card the store can't sell
            if (offerModal != null) { offerModal.name = "_oldOffer"; offerModal.gameObject.SetActive(false); Destroy(offerModal.gameObject); offerModal = null; }
            offerModalTimerTxt = null; offerModalId = null; offerModalSecs = 0;
            if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", d.id }, { "trigger", trigger }, { "level", Save.D.level + 1 }, { "secs_left", pick.secsLeft } });
            Economy.TrackOfferView(d.id, trigger, Save.D.level + 1);

            offerModal = UI.Full("offerModal", UI.root);
            offerModal.SetAsLastSibling();
            UI.Blocker(offerModal, new Color(0.05f, 0.08f, 0.18f, 0.72f));
            var col = UI.SafeColumn("col", offerModal, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.50f), Vector2.zero, new Vector2(332, 300));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 22);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Ribbon(panel.transform, d.name, Vector2.zero, 256f, 68f, false, OfferRibbonSprite(d.id), OfferRibbonOutline(d.id));
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 4f);

            var closeX = UI.Img("close", panel.transform, "ui-btn-close-red");
            closeX.type = UnityEngine.UI.Image.Type.Simple; closeX.preserveAspect = true;
            closeX.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeX.rectTransform, new Vector2(1f, 1f), new Vector2(10f, 10f), new Vector2(44f, 44f), new Vector2(1f, 1f));   // U-230: Apple HIG >= 44 pt
            var closeBtn = closeX.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap");
                if (Services.Analytics != null) Services.Analytics.Event("offer_close", new Dictionary<string, object> { { "id", d.id }, { "trigger", trigger } });
                offerModalTimerTxt = null; offerModalId = null; offerModalSecs = 0;
                if (offerModal != null) { Destroy(offerModal.gameObject); offerModal = null; }
            });
            var cIc = UI.Img("x", closeX.transform, "ui-ic-white-x");
            cIc.type = UnityEngine.UI.Image.Type.Simple; cIc.preserveAspect = true; cIc.raycastTarget = false;
            UI.Stretch(cIc.rectTransform, 10f, 10f, 10f, 10f);

            // U-144 / U-120b Style A / U-239(2): Distinct illustrated hero art & ribbon color for Starter / Builder / Master / Piggy offers
            var heroWrap = UI.Node("offerHero", panel.transform);
            heroWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 136f;
            var rays = UI.Img("rays", heroWrap, "fx-sunburst-rays", OfferRayTint(d.id));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            // U-284(D): Center rays directly behind heroArt at (0, 2)
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(210f, 210f));
            rays.gameObject.AddComponent<SlowSpin>();
            string heroSpr = OfferHeroSprite(d.id);
            var heroArt = UI.Img("heroArt", heroWrap, heroSpr);
            heroArt.type = UnityEngine.UI.Image.Type.Simple; heroArt.preserveAspect = true; heroArt.raycastTarget = false;
            UI.Place(heroArt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(138f, 134f));
            var hFloat = heroArt.gameObject.AddComponent<UIIdleFloat>(); hFloat.amplitude = 3.0f; hFloat.period = 2.8f;

            // U-234(1): name each granted item using Iap.ItemsLine so copy always matches Store.Grant
            string summary = d.id == Iap.Piggy.id
                ? "Break your full Piggy Bank for +" + SyncPiggyBank().ToString("N0") + " Coins!"
                : PackItemsLine(d);

            var box = UI.Img("box", panel.transform, "ui-tip-warm");
            box.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            var bt = UI.Txt("t", box.transform, summary, 14, C.Hex("#5E3808"), true, TextAnchor.MiddleCenter);
            bt.font = UI.bodyBold; bt.horizontalOverflow = HorizontalWrapMode.Wrap;
            UI.Stretch(bt.rectTransform, 12f, 6f, 12f, 6f);

            if (pick.kind == OfferKind.Timed && pick.secsLeft > 0)
            {
                var tm = UI.Txt("tm", panel.transform, "Limited Time · " + FormatCountdown(pick.secsLeft), 13, C.Hex("#B53B08"), true, TextAnchor.MiddleCenter);
                tm.font = UI.bodyBold; tm.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                offerModalTimerTxt = tm;
                offerModalId = d.id;
                offerModalSecs = pick.secsLeft;
                offerModalRefT = Time.realtimeSinceStartup;
            }

            var buy = UI.Btn("buyOffer", panel.transform, "ui-btn-green-rect", Store.Price(d.id), 20, () =>
            {
                offerModalTimerTxt = null; offerModalId = null; offerModalSecs = 0;
                if (offerModal != null) { Destroy(offerModal.gameObject); offerModal = null; }
                RequestIapPurchase(d.id, d.name, summary);
            }, Color.white, C.Hex("#135E24"));
            buy.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            if (buy.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text buyT) { buyT.font = UI.bodyBold; UI.Stretch(buyT.rectTransform, 8f, 8f, 8f, 4f); FitPrice(buyT); }
            UISheenSweep.Attach(buy.transform, 5f, 38f, 175f);
            if (!Save.D.rm)
                UI.Run(UI.Tween(Motion.PopIn, x => { if (panel != null) panel.transform.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, Motion.OutBack(x)); }));
        }

        // U-234(1): list exact granted items like Lose card ("1,500 Coins + 2 Ball + 2 Net") via Iap.ItemsLine
        static string PackItemsLine(IapDef d)
        {
            string s = Iap.ItemsLine(d);
            return s.StartsWith("+") ? s.Substring(1) : s;
        }

        // U-239(1): 7 escalating star-coin pack icons matching Iap.Coins[0..6] (cluster -> stack -> pouch -> crate -> chest -> wheelbarrow -> minecart)
        public static string CoinPackSprite(int idx)
        {
            int tier = Mathf.Clamp(idx + 1, 1, 7);
            return "ic-coins-pack-" + tier;
        }

        // U-239(2): Distinct hero art, ribbon sprite, outline & sunburst tint for Starter / Builder / Master / Piggy offers
        static string OfferHeroSprite(string id)
        {
            if (id == Iap.Piggy.id) return "ic-piggy";
            if (id == Iap.Progress1.id) return "offer-builder-hero";
            if (id == Iap.Progress2.id) return "offer-master-hero";
            return "offer-starter-hero";
        }

        static string OfferRibbonSprite(string id)
        {
            if (id == Iap.Progress1.id) return "ui-ribbon-builder-teal";
            if (id == Iap.Progress2.id) return "ui-ribbon-master-purple";
            return "ui-ribbon-wide";
        }

        static Color OfferRibbonOutline(string id)
        {
            if (id == Iap.Progress1.id) return C.Hex("#0B4F4A");
            if (id == Iap.Progress2.id) return C.Hex("#3E126B");
            return C.Hex("#6E2D04");
        }

        static Color OfferRayTint(string id)
        {
            if (id == Iap.Progress1.id) return new Color(0.52f, 0.96f, 0.92f, 0.90f);
            if (id == Iap.Progress2.id) return new Color(0.86f, 0.62f, 1.00f, 0.90f);
            return new Color(1f, 0.90f, 0.44f, 0.90f);
        }

        static string FormatCountdown(long secs)
        {
            if (secs <= 0) return "00:00:00";
            long h = secs / 3600;
            long m = (secs % 3600) / 60;
            long s = secs % 60;
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", h, m, s);
        }

        void Awake() { I = this; }

        // ---------------------------------------------------------------- studio splash (U-100a / U-100e: HitMaker Direction A + Snap & Bloom 2.55s, still hold 1.15s)
        static float StudioOutBack(float t)
        {
            t = Mathf.Clamp01(t);
            const float c1 = 1.35f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        public IEnumerator Studio()
        {
            var r = UI.Full("studio", UI.root);
            r.SetAsLastSibling();
            var cg = r.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = true;

            var bg = UI.Rect("bg", r, Color.white);
            UI.Stretch(bg.rectTransform);
            bg.raycastTarget = true;

            Material irisMat = null;
            var irisShader = Shader.Find("CityBlast/SplashIris") ?? Resources.Load<Shader>("Shaders/SplashIris");
            if (irisShader != null)
            {
                irisMat = new Material(irisShader);
                bg.material = irisMat;
            }
            else
            {
                bg.color = C.Hex("#EB381F");
            }

            Texture2D radTex = null, ringTex = null;
            Sprite radSpr = null, ringSpr = null;
            AudioClip stingClip = null;

            try
            {
                // Reduce Motion: calm 1.80s crossfade (0.30s fade-in + 1.05s pure still hold + 0.45s soft ease-out fade)
                if (Save.D != null && Save.D.rm)
                {
                    var colRm = UI.SafeColumn("col", r, UI.MaxContentWidth);
                    var fullLogo = UI.Img("logo", colRm, "Home/studio-logo");
                    fullLogo.type = UnityEngine.UI.Image.Type.Simple;
                    fullLogo.preserveAspect = true;
                    fullLogo.raycastTarget = false;
                    UI.Place(fullLogo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(306f, 115f));
                    fullLogo.color = new Color(1f, 1f, 1f, 0f);

                    float tRm = 0f;
                    while (tRm < 1.80f)
                    {
                        if (r == null) yield break;
                        if (irisMat != null)
                        {
                            Vector2 szRm = r.rect.size;
                            if (szRm.x < 1f || szRm.y < 1f) szRm = UI.Size;
                            irisMat.SetVector("_RectSize", new Vector4(szRm.x, szRm.y, 0f, 0f));
                            irisMat.SetVector("_Iris", new Vector4(szRm.x * 0.5f, szRm.y * 0.5f, -24f, 24f));
                            irisMat.SetVector("_Sheen", new Vector4(-1f, 0.22f, 0f, 0f));
                        }
                        if (tRm < 0.30f)
                            fullLogo.color = new Color(1f, 1f, 1f, UI.OutCubic(tRm / 0.30f));
                        else if (tRm < 1.35f)
                            fullLogo.color = Color.white;
                        else
                        {
                            float fp = UI.OutCubic((tRm - 1.35f) / 0.45f);
                            cg.alpha = 1f - fp;
                            if (fp > 0.65f) { bg.raycastTarget = false; cg.blocksRaycasts = false; }
                        }
                        yield return null;
                        tRm += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                    }
                    yield break;
                }

                // Normal mode (U-100e): Snap & Bloom (2.55s)
                // 0.00-0.25s Instant Color + seed spark | 0.25-0.75s Elastic Pop + chime + subtitle settle
                // 0.75-1.90s Pure Still Brand Hold (1.15s >= 1.0s, zero wobble/scale; 1 light bg sheen early)
                // 1.90-2.55s Soft Ease-Out Iris Reveal (~0.60s) onto live Home
                radTex = Radial();
                radSpr = Sprite.Create(radTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
                ringTex = SplashRingTex();
                ringSpr = Sprite.Create(ringTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));

                var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
                var stage = UI.Node("stage", col);
                UI.Stretch(stage);

                var bloomGlow = UI.Img("bloomGlow", stage, null, new Color(1f, 0.88f, 0.45f, 0f));
                bloomGlow.sprite = radSpr;
                bloomGlow.raycastTarget = false;
                UI.Place(bloomGlow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(180f, 180f));

                var bloomRing = UI.Img("bloomRing", stage, null, new Color(1f, 0.92f, 0.62f, 0f));
                bloomRing.sprite = ringSpr;
                bloomRing.raycastTarget = false;
                UI.Place(bloomRing.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(168f, 168f));

                // 4 subtle accent sparkles bursting softly on Elastic Pop
                var burstSparks = new UnityEngine.UI.Image[4];
                var burstDirs = new[]
                {
                    new Vector2(-118f, 64f), new Vector2(104f, 72f),
                    new Vector2(-92f, -52f), new Vector2(124f, -44f)
                };
                for (int i = 0; i < burstSparks.Length; i++)
                {
                    var sp = UI.Img("sp" + i, stage, "Home/studio-spark", new Color(1f, 1f, 1f, 0f));
                    sp.type = UnityEngine.UI.Image.Type.Simple;
                    sp.preserveAspect = true;
                    sp.raycastTarget = false;
                    float sSz = (i % 2 == 0) ? 16f : 12f;
                    UI.Place(sp.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(sSz, sSz));
                    burstSparks[i] = sp;
                }

                var logoGroup = UI.Node("logoGroup", stage);
                UI.Place(logoGroup, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360f, 160f));
                var logoCg = logoGroup.gameObject.AddComponent<CanvasGroup>();

                const float wmW = 306f;
                const float wmH = 76.5f;
                const float wmY = 16f;
                var wordmark = UI.Img("wordmark", logoGroup, "Home/studio-wordmark", new Color(1f, 1f, 1f, 0f));
                wordmark.type = UnityEngine.UI.Image.Type.Simple;
                wordmark.preserveAspect = true;
                wordmark.raycastTarget = false;
                UI.Place(wordmark.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, wmY), new Vector2(wmW, wmH));

                // Measured exact dotless-'i' center in studio-wordmark.png: (-0.25408, +0.24169)
                var sparkStart = new Vector2(0f, 8f);
                var sparkTarget = new Vector2(-0.25408f * wmW, wmY + 0.24169f * wmH);
                var spark = UI.Img("spark", logoGroup, "Home/studio-spark", new Color(1f, 1f, 1f, 0f));
                spark.type = UnityEngine.UI.Image.Type.Simple;
                spark.preserveAspect = true;
                spark.raycastTarget = false;
                UI.Place(spark.rectTransform, new Vector2(0.5f, 0.5f), sparkStart, new Vector2(35f, 35f));

                var studioTxt = UI.Txt("studioSub", logoGroup, "S  T  U  D  I  O", 15f, new Color(1f, 0.985f, 0.96f, 0f), false, TextAnchor.MiddleCenter);
                studioTxt.font = UI.body;
                studioTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                UI.Place(studioTxt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(260f, 28f));
                var subShadow = studioTxt.gameObject.AddComponent<UnityEngine.UI.Shadow>();
                subShadow.effectColor = new Color(0.42f, 0.04f, 0.01f, 0.30f);
                subShadow.effectDistance = new Vector2(0f, -1.5f);

                AudioSource stingSrc = null;
                if (Save.D == null || !Save.D.mute)
                {
                    stingClip = CreateSplashSting();
                    stingSrc = r.gameObject.AddComponent<AudioSource>();
                    stingSrc.playOnAwake = false;
                    stingSrc.spatialBlend = 0f;
                    stingSrc.volume = 0.85f;
                }

                bool playedSting = false;
                const float totalDur = 2.55f;
                const float irisFeather = 28f;
                float t = 0f;

                while (t < totalDur)
                {
                    if (r == null) yield break;

                    Vector2 sz = r.rect.size;
                    if (sz.x < 1f || sz.y < 1f) sz = UI.Size;

                    // Phase 1: 0.00 - 0.25s — Instant Color & seed spark pulse + anticipation
                    if (t < 0.25f)
                    {
                        float p = t / 0.25f;
                        float s = p < 0.72f
                            ? Mathf.Lerp(0.32f, 1.55f, UI.OutCubic(p / 0.72f))
                            : Mathf.Lerp(1.55f, 0.96f, (p - 0.72f) / 0.28f);
                        spark.rectTransform.anchoredPosition = sparkStart;
                        spark.rectTransform.localScale = Vector3.one * s;
                        spark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-20f, 12f, p));
                        spark.color = new Color(1f, 1f, 1f, Mathf.Clamp01(p * 3.2f));

                        float ga = Mathf.Sin(p * Mathf.PI) * 0.65f + 0.22f * p;
                        bloomGlow.color = new Color(1f, 0.88f, 0.45f, Mathf.Clamp01(ga));
                        bloomGlow.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.35f, 1.15f, p);
                    }
                    else
                    {
                        if (!playedSting)
                        {
                            playedSting = true;
                            if (stingSrc != null && stingClip != null && (Save.D == null || !Save.D.mute))
                                stingSrc.PlayOneShot(stingClip, 0.85f);
                        }

                        // Phase 2: 0.25 - 0.75s — Elastic Pop + bloom ring + spark lands on 'i' + subtitle settles cleanly by 0.75s
                        float popP = Mathf.Clamp01((t - 0.25f) / 0.40f);
                        float wmScale = Mathf.Lerp(0.58f, 1f, StudioOutBack(popP));
                        float wmAlpha = Mathf.Clamp01((t - 0.25f) / 0.12f);
                        wordmark.rectTransform.localScale = Vector3.one * wmScale;
                        wordmark.color = new Color(1f, 1f, 1f, wmAlpha);

                        // Radial bloom ring & central warm glow dissipate gracefully by 0.75s
                        float ringP = Mathf.Clamp01((t - 0.25f) / 0.45f);
                        bloomRing.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.28f, 2.55f, UI.OutCubic(ringP));
                        bloomRing.color = new Color(1f, 0.92f, 0.62f, (1f - ringP) * (1f - ringP) * 0.68f);

                        float glowP = Mathf.Clamp01((t - 0.25f) / 0.50f);
                        bloomGlow.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.15f, 2.15f, UI.OutCubic(glowP));
                        bloomGlow.color = new Color(1f, 0.86f, 0.42f, (1f - glowP) * 0.55f);

                        // Accent sparkles fan outward and fade completely by 0.74s
                        for (int i = 0; i < burstSparks.Length; i++)
                        {
                            float bp = Mathf.Clamp01((t - (0.26f + i * 0.020f)) / 0.40f);
                            float be = UI.OutCubic(bp);
                            burstSparks[i].rectTransform.anchoredPosition = Vector2.Lerp(sparkStart, burstDirs[i], be);
                            burstSparks[i].rectTransform.localScale = Vector3.one * Mathf.Sin(bp * Mathf.PI);
                            burstSparks[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, bp * (i % 2 == 0 ? 55f : -55f));
                            burstSparks[i].color = new Color(1f, 0.95f, 0.72f, Mathf.Sin(bp * Mathf.PI) * 0.85f);
                        }

                        // Golden spark glides cleanly into exact 'i'-dot by 0.65s and holds 100% still (zero twinkle/wobble in Brand Hold)
                        float arcE = UI.OutCubic(popP);
                        Vector2 arcPos = Vector2.Lerp(sparkStart, sparkTarget, arcE);
                        arcPos.y += Mathf.Sin(arcE * Mathf.PI) * 26f;
                        float spScale = Mathf.Lerp(1.38f, 1f, arcE);
                        spark.rectTransform.anchoredPosition = arcPos;
                        spark.rectTransform.localScale = Vector3.one * spScale;
                        spark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(45f, 0f, arcE));
                        spark.color = Color.white;

                        // STUDIO subtitle settles completely by t = 0.75s so 0.75 - 1.90s (1.15s) is a pure motionless Brand Hold
                        float subP = Mathf.Clamp01((t - 0.50f) / 0.25f);
                        float subE = UI.OutCubic(subP);
                        studioTxt.color = new Color(1f, 0.985f, 0.96f, 0.94f * subE);
                        studioTxt.rectTransform.anchoredPosition = new Vector2(0f, Mathf.Lerp(-44f, -32f, subE));
                    }

                    // Phase 3: 0.75 - 1.90s (1.15s) — Pure Still Brand Hold (1 subtle background sheen early at 0.76 - 1.14s, logo 100% static)
                    float sheenProgress = -1f;
                    float sheenIntensity = 0f;
                    if (t >= 0.76f && t <= 1.14f)
                    {
                        float sp = (t - 0.76f) / 0.38f;
                        sheenProgress = Mathf.Lerp(-0.25f, 1.55f, sp);
                        sheenIntensity = Mathf.Sin(sp * Mathf.PI) * 0.11f;
                    }

                    // Phase 4: 1.90 - 2.55s — Gentle logo fade + soft ease-out Iris Reveal (~0.60s) onto live Home
                    float irisRadius = -irisFeather;
                    float rimStrength = 0f;
                    if (t >= 1.90f)
                    {
                        float logoFade = Mathf.Clamp01((t - 1.90f) / 0.30f);
                        float lfE = UI.OutCubic(logoFade);
                        logoCg.alpha = 1f - lfE;
                        logoGroup.localScale = Vector3.one * Mathf.Lerp(1f, 1.04f, lfE);
                    }
                    if (t >= 1.95f)
                    {
                        float ip = Mathf.Clamp01((t - 1.95f) / 0.60f);
                        float ie = UI.OutCubic(ip);
                        float maxRad = Mathf.Sqrt(sz.x * sz.x + sz.y * sz.y) * 0.56f + irisFeather + 12f;
                        irisRadius = Mathf.Lerp(-irisFeather, maxRad, ie);
                        rimStrength = Mathf.Sin(ip * Mathf.PI) * 0.85f;
                        if (ip > 0.65f) { bg.raycastTarget = false; cg.blocksRaycasts = false; }
                        if (irisMat == null) cg.alpha = 1f - ie;
                    }

                    if (irisMat != null)
                    {
                        irisMat.SetVector("_RectSize", new Vector4(sz.x, sz.y, 0f, 0f));
                        irisMat.SetVector("_Iris", new Vector4(sz.x * 0.5f, sz.y * 0.5f, irisRadius, irisFeather));
                        irisMat.SetVector("_Sheen", new Vector4(sheenProgress, 0.20f, sheenIntensity, rimStrength));
                    }

                    yield return null;
                    t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                }
            }
            finally
            {
                if (r != null) Destroy(r.gameObject);
                if (irisMat != null) Destroy(irisMat);
                if (radSpr != null) Destroy(radSpr);
                if (radTex != null) Destroy(radTex);
                if (ringSpr != null) Destroy(ringSpr);
                if (ringTex != null) Destroy(ringTex);
                if (stingClip != null) Destroy(stingClip);
            }
        }

        static Texture2D Radial()
        {
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 31.5f;
                    float a = Mathf.Clamp01(1f - d);
                    px[y * 64 + x] = new Color(1f, 1f, 1f, a * a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D SplashRingTex()
        {
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var px = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 31.5f;
                    float band = Mathf.Exp(-Mathf.Pow((d - 0.82f) / 0.085f, 2f));
                    px[y * 64 + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(band));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Warm 2-note pop-marimba audio sting (0.38s, peak <= -7.9 dBFS, respects Save.D.mute)
        static AudioClip CreateSplashSting()
        {
            const int sr = 44100;
            const float dur = 0.38f;
            int n = Mathf.CeilToInt(sr * dur);
            var data = new float[n];
            float peak = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr;
                float s = 0f;
                // Note 1: warm C5 (523.25 Hz) marimba pop
                float e1 = t < 0.005f ? t / 0.005f : Mathf.Exp(-(t - 0.005f) / 0.085f);
                s += (Mathf.Sin(2f * Mathf.PI * 523.25f * t) + 0.16f * Mathf.Sin(2f * Mathf.PI * 1046.5f * t)) * e1 * 0.55f;
                // Note 2: bright G5 (783.99 Hz) bloom fifth + gentle E6 sparkle
                if (t >= 0.085f)
                {
                    float u = t - 0.085f;
                    float e2 = u < 0.005f ? u / 0.005f : Mathf.Exp(-(u - 0.005f) / 0.135f);
                    s += (Mathf.Sin(2f * Mathf.PI * 783.99f * u)
                        + 0.14f * Mathf.Sin(2f * Mathf.PI * 1567.98f * u)
                        + 0.05f * Mathf.Sin(2f * Mathf.PI * 1318.51f * u)) * e2 * 0.65f;
                }
                // Smooth tail fade last 25ms
                if (t > dur - 0.025f) s *= Mathf.Clamp01((dur - t) / 0.025f);
                data[i] = s;
                float a = Mathf.Abs(s);
                if (a > peak) peak = a;
            }
            float gain = peak > 0.0001f ? 0.40f / peak : 1f; // -7.96 dBFS <= -6 dBFS
            for (int i = 0; i < n; i++) data[i] *= gain;
            var clip = AudioClip.Create("hitmaker_splash_sting", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void Refresh() { if (homeRefresher != null) homeRefresher(); foreach (var f in refreshers) f(); }

        // U-285: Responsive scale mapping 440x956 K1 Home reference cleanly onto both 1320x2868 and 1080x1920
        static float HomeK1Scale(out bool shortScr)
        {
            float w = Mathf.Min(UI.Size.x, UI.MaxContentWidth);
            float h = UI.Size.y;
            shortScr = h / Mathf.Max(1f, w) < 1.95f;
            float kx = w > 1f ? w / 440f : 393f / 440f;
            float ky = h > 1f ? h / 956f : 852f / 956f;
            return Mathf.Min(kx, ky);
        }

        // ---------------------------------------------------------------- Home (U-285 K1 Option A)
        public void ShowHome()
        {
            HideAll();
            AudioMan.I.Music("menu");
            if (home != null && (Mathf.Abs(UI.Size.x - homeBuiltW) > 1f || Mathf.Abs(UI.Size.y - homeBuiltH) > 1f))
            {
                home.name = "_oldHome";
                home.gameObject.SetActive(false);
                Destroy(home.gameObject);
                home = null;
                homeRefresher = null;
            }
            if (home == null) BuildHome();
            home.gameObject.SetActive(true);
            Refresh();
        }

        public void HideAll()
        {
            shopShownOfferId = null;
            if (chestModal != null) { chestModal.gameObject.SetActive(false); Destroy(chestModal.gameObject); chestModal = null; }   // never left open over the next screen
            // U-222: the Home cards (pack offer, its "AREA N COMPLETE!" lead-in, daily gift) live on UI.root, not under Home, so a
            // screen change used to leave them up behind the level and its lose / OOPS card. Leaving Home drops them (= their ✕);
            // the offer stays on the Home chip / in the Shop. Offer timing is not changed (U-220h).
            if (offerModal != null) { offerModal.name = "_oldOffer"; offerModal.gameObject.SetActive(false); Destroy(offerModal.gameObject); offerModal = null; }
            offerModalTimerTxt = null; offerModalId = null; offerModalSecs = 0;
            if (areaDone != null) { areaDone.gameObject.SetActive(false); Destroy(areaDone.gameObject); areaDone = null; }
            if (dailyModal != null) { dailyModal.name = "_oldDaily"; dailyModal.gameObject.SetActive(false); Destroy(dailyModal.gameObject); dailyModal = null; }
            foreach (var r in new[] { home, map, settings, shop })
                if (r != null) r.gameObject.SetActive(false);
        }

        public bool HomeVisible { get { return home != null && home.gameObject.activeSelf; } }
        // U-228(6) / U-251(1): every level of the build won; flat "New Levels Soon" label opens Map with a gentle 1-beat bounce (no duplicate toast)
        static bool PastLast { get { return App.I != null && App.I.levels.Count > 0 && Save.D.level >= App.I.levels.Count; } }
        public RectTransform HomeCoinPill;

        void BumpSoonLabel(RectTransform rt)
        {
            if (soonBumpCo != null) { UI.Stop(soonBumpCo); soonBumpCo = null; }
            if (rt == null) return;
            rt.localScale = Vector3.one;
            if (Save.D.rm) return;
            soonBumpCo = UI.Run(UI.Tween(0.22f, x =>
            {
                if (rt != null) rt.localScale = Vector3.one * (1f + 0.07f * Mathf.Sin(x * Mathf.PI));
                if (x >= 1f) soonBumpCo = null;
            }));
        }

        void BuildHome()
        {
            homeBuiltW = UI.Size.x;
            homeBuiltH = UI.Size.y;
            float ks = HomeK1Scale(out _);
            float topOff = Mathf.Max(6f * ks, 54f * ks - UI.TopSafeCss);
            float sideShift = topOff - 54f * ks;

            home = UI.Full("home", UI.root);
            home.SetAsFirstSibling();

            // Full-bleed atmospheric backdrop (covers wide tablets cleanly; U-113 brighter sunlit sky tint)
            var backdrop = UI.Img("backdrop", home, "Home/e1-plate-864x1536", new Color(0.88f, 0.95f, 1f, 1f));
            backdrop.type = UnityEngine.UI.Image.Type.Simple;
            backdrop.raycastTarget = false;
            backdrop.rectTransform.anchorMin = backdrop.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            backdrop.rectTransform.sizeDelta = new Vector2(864, 1536);
            backdrop.gameObject.AddComponent<PlateCover>().alwaysCover = true;

            // Main sunlit 4-way diorama plate
            var plate = UI.Node("plate", home);
            plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 0.5f);
            plate.pivot = new Vector2(0.5f, 0.5f);
            plate.sizeDelta = new Vector2(864, 1536);
            plate.gameObject.AddComponent<PlateCover>();

            var bg = UI.Img("bg", plate, "Home/e1-plate-864x1536");
            bg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Stretch(bg.rectTransform);
            bg.raycastTarget = true;

            // U-285 K1 subtle top sky contrast & edge framing vignette (mk.py line 25)
            var vig = UI.Img("vignette", home, "ui-k-home-vignette");
            vig.type = UnityEngine.UI.Image.Type.Simple;
            vig.raycastTarget = false;
            UI.Stretch(vig.rectTransform);

            // Safe foreground column
            var col = UI.SafeColumn("col", home, UI.MaxContentWidth);

            // ---------------- TOP BAR (U-285 K1 Option A: 70x70 gold-rimmed avatar, 156x46 cream Area+bar pill, 124x46 cream wallet + 58 coin + 27 green +, 56x56 gold-rimmed gear) ----------------
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1);
            top.anchorMax = new Vector2(1, 1);
            top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -topOff);
            top.sizeDelta = new Vector2(0, 70f * ks);

            // Cream Area pill with gold rim + "Area N · x/10" + green progress bar (spec.md: must keep x/10 readable!)
            var areaPill = UI.Img("areaPill", top, "ui-k-home-pill-cream");
            Overlays.ApplyK1Slice(areaPill, ks);
            UI.Place(areaPill.rectTransform, new Vector2(0, 1), new Vector2(48f * ks, -9f * ks), new Vector2(164f * ks, 59f * ks), new Vector2(0, 1));
            var areaBtn = areaPill.gameObject.AddComponent<UnityEngine.UI.Button>();
            areaBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            areaBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowMap(); });

            int areaFs = Mathf.Max(14, Mathf.RoundToInt(16f * ks));
            areaText = UI.CardTxt("t", areaPill.transform, "Area 1 · 1/10", areaFs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            areaText.raycastTarget = false;
            areaText.resizeTextForBestFit = true; areaText.resizeTextMinSize = 12; areaText.resizeTextMaxSize = areaFs;
            UI.Stretch(areaText.rectTransform, 38f * ks, 28f * ks, 12f * ks, 9f * ks);

            var areaTrack = UI.Img("areaTrack", areaPill.transform, "ui-k-bar-track");
            areaTrack.raycastTarget = false;
            Overlays.ApplyK1Slice(areaTrack, ks);
            areaTrack.rectTransform.anchorMin = new Vector2(0, 0);
            areaTrack.rectTransform.anchorMax = new Vector2(1, 0);
            areaTrack.rectTransform.pivot = new Vector2(0.5f, 0);
            areaTrack.rectTransform.offsetMin = new Vector2(40f * ks, 17f * ks);
            areaTrack.rectTransform.offsetMax = new Vector2(-14f * ks, 27f * ks);

            var areaFillHost = UI.Node("fillClip", areaTrack.transform);
            UI.Stretch(areaFillHost, 2f * ks, 2f * ks, 2f * ks, 2f * ks);
            areaBarFill = UI.Img("fill", areaFillHost, "ui-k-bar-green");
            areaBarFill.raycastTarget = false;
            Overlays.ApplyK1Slice(areaBarFill, ks);
            areaBarFill.rectTransform.anchorMin = new Vector2(0, 0);
            areaBarFill.rectTransform.anchorMax = new Vector2(0.4f, 1);
            areaBarFill.rectTransform.offsetMin = Vector2.zero;
            areaBarFill.rectTransform.offsetMax = Vector2.zero;

            // 70x70 gold-rimmed builder portrait overlapping left edge of Area pill
            var avRoot = UI.Node("avatar", top);
            UI.Place(avRoot, new Vector2(0, 1), new Vector2(14f * ks, 0f), new Vector2(70f * ks, 70f * ks), new Vector2(0, 1));
            var avHit = avRoot.gameObject.AddComponent<UnityEngine.UI.Image>();
            avHit.color = new Color(0, 0, 0, 0);
            var avBtn = avRoot.gameObject.AddComponent<UnityEngine.UI.Button>();
            avBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            avBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowMap(); });

            var avMask = UI.Img("mask", avRoot, "ui-k-home-avatar-mask");
            avMask.type = UnityEngine.UI.Image.Type.Simple; avMask.raycastTarget = false;
            UI.Stretch(avMask.rectTransform);
            var avMaskComp = avMask.gameObject.AddComponent<Mask>();
            avMaskComp.showMaskGraphic = false;

            var avSky = UI.Rect("sky", avMask.transform, C.Hex("#4FB4FF"));
            avSky.raycastTarget = false;
            UI.Stretch(avSky.rectTransform);

            var avImg = UI.Img("img", avMask.transform, "hm-avatar-v3");
            avImg.type = UnityEngine.UI.Image.Type.Simple; avImg.preserveAspect = true; avImg.raycastTarget = false;
            UI.Place(avImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-1f * ks, 1f * ks), new Vector2(78f * ks, 78f * ks));

            var avRim = UI.Img("rim", avRoot, "ui-k-home-avatar-rim");
            avRim.type = UnityEngine.UI.Image.Type.Simple; avRim.raycastTarget = false;
            UI.Place(avRim.rectTransform, new Vector2(0, 1), new Vector2(-5f * ks, 4f * ks), new Vector2(80f * ks, 86f * ks), new Vector2(0, 1));

            // 124x46 gold-rimmed cream Coin Wallet + 58 coin + 27 green "+" (keeps HomeCoinPill & "coinPill"/"n" for wallet.cs)
            var coinPill = UI.Img("coinPill", top, "ui-k-home-pill-cream");
            Overlays.ApplyK1Slice(coinPill, ks);
            HomeCoinPill = coinPill.rectTransform;
            UI.Place(HomeCoinPill, new Vector2(1, 1), new Vector2(-80f * ks, -9f * ks), new Vector2(132f * ks, 59f * ks), new Vector2(1, 1));
            var coinPillBtn = coinPill.gameObject.AddComponent<UnityEngine.UI.Button>();
            coinPillBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            coinPillBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowShop(); });

            int coinFs = Mathf.Max(16, Mathf.RoundToInt(23f * ks));
            homeCoins = UI.CardTxt("n", HomeCoinPill, Save.D.coins.ToString("N0"), coinFs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            homeCoins.raycastTarget = false;
            homeCoins.resizeTextForBestFit = true; homeCoins.resizeTextMinSize = 15; homeCoins.resizeTextMaxSize = coinFs;
            UI.Stretch(homeCoins.rectTransform, 44f * ks, 15f * ks, 8f * ks, 9f * ks);

            var coinIc = UI.Img("ic", HomeCoinPill, "ic-coin-gold");
            coinIc.type = UnityEngine.UI.Image.Type.Simple; coinIc.preserveAspect = true; coinIc.raycastTarget = false;
            UI.Place(coinIc.rectTransform, new Vector2(0, 0.5f), new Vector2(-18f * ks, 3.5f * ks), new Vector2(58f * ks, 58f * ks), new Vector2(0, 0.5f));

            // Green "+" badge with >= 44pt invisible hit target (spec.md: all touch zones >= 44 pt)
            var plusHit = UI.Node("plus", HomeCoinPill);
            UI.Place(plusHit, new Vector2(0, 0.5f), new Vector2(20f * ks, -19f * ks), new Vector2(Mathf.Max(44f, 44f * ks), Mathf.Max(44f, 44f * ks)));
            var plusHitImg = plusHit.gameObject.AddComponent<UnityEngine.UI.Image>();
            plusHitImg.color = new Color(0, 0, 0, 0);
            var plusBtn = plusHit.gameObject.AddComponent<UnityEngine.UI.Button>();
            plusBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            plusBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowShop(); });
            var plusVis = UI.Img("vis", plusHit, "ui-k-home-btn-plus");
            plusVis.type = UnityEngine.UI.Image.Type.Simple; plusVis.preserveAspect = true; plusVis.raycastTarget = false;
            UI.Place(plusVis.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34f * ks, 34f * ks));

            // 56x56 gold-rimmed blue Settings gear button
            var gearBg = UI.Img("gear", top, "ui-k-home-gear-frame");
            gearBg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Place(gearBg.rectTransform, new Vector2(1, 1), new Vector2(-9f * ks, -2f * ks), new Vector2(66f * ks, 72f * ks), new Vector2(1, 1));
            var gearBtn = gearBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            gearBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            gearBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowSettings(null); });
            var gearIc = UI.Img("ic", gearBg.transform, "ui-ic-white-gear");
            gearIc.type = UnityEngine.UI.Image.Type.Simple; gearIc.preserveAspect = true; gearIc.raycastTarget = false;
            UI.Place(gearIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f * ks), new Vector2(36f * ks, 36f * ks));
            var gearSh = gearIc.gameObject.AddComponent<Shadow>();
            gearSh.effectColor = C.Hex("#0A2358");
            gearSh.effectDistance = new Vector2(0f, -2f * ks);

            // ---------------- COMPACT "CITY BLAST!" LOGO (248pt wide at y=134pt, mk.py line 36) ----------------
            var logoStage = UI.Node("logoStage", col);
            UI.Place(logoStage, new Vector2(0.5f, 1f), new Vector2(0f, -(topOff + 80f * ks)), new Vector2(248f * ks, 130f * ks), new Vector2(0.5f, 1f));
            var logoImg = UI.Img("logo", logoStage, "logo-city-blast");
            logoImg.type = UnityEngine.UI.Image.Type.Simple;
            logoImg.preserveAspect = true;
            logoImg.raycastTarget = false;
            UI.Stretch(logoImg.rectTransform);
            var logoFloat = logoImg.gameObject.AddComponent<UIIdleFloat>();
            logoFloat.amplitude = 2.4f * ks; logoFloat.period = 3.4f;

            // ---------------- SIDE HEXAGONAL BADGES (100x106 hex + 94x33 gold-rimmed nameplate, mk.py lines 13-20 & 30) ----------------
            float yTopHex = 318f * ks + sideShift;
            float yBotHex = 488f * ks + sideShift;

            // Left Top: Chest + 5-dot sub-pill
            var chestSideGo = HomeHexBadge(col, "Chest", null, false, ks, new Vector2(0, 1), new Vector2(8f * ks, -yTopHex), new Vector2(0, 1), 68f, Vector2.zero, false, OnChestTap, out _);
            homeChestGlowImg = UI.Img("chestGlow4", chestSideGo.transform, "chest-steel-glow", new Color(1f, 0.90f, 0.36f, 0.92f));
            homeChestGlowImg.type = UnityEngine.UI.Image.Type.Simple; homeChestGlowImg.preserveAspect = true; homeChestGlowImg.raycastTarget = false;
            UI.Place(homeChestGlowImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -44f * ks), new Vector2(86f * ks, 86f * ks), new Vector2(0.5f, 0.5f));
            homeChestGlowImg.transform.SetSiblingIndex(1);
            homeChestGlowImg.gameObject.SetActive(false);

            homeChestView = SteelChestView.Create(chestSideGo.transform, 68f * ks);
            UI.Place(homeChestView.root, new Vector2(0.5f, 1f), new Vector2(0f, -43f * ks), new Vector2(68f * ks, 68f * ks), new Vector2(0.5f, 0.5f));
            homeChestView.transform.SetSiblingIndex(2);
            homeChestView.SetState(Save.D.level % Economy.ChestEvery, Economy.ChestEvery);

            homeChestPillImg = UI.Img("chestProgPill", chestSideGo.transform, "ui-k-hex-subpill");
            homeChestPillImg.raycastTarget = false;
            Overlays.ApplyK1Slice(homeChestPillImg, ks);
            UI.Place(homeChestPillImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -120f * ks), new Vector2(104f * ks, 22f * ks), new Vector2(0.5f, 1f));
            var cDotRow = UI.Node("dots", homeChestPillImg.transform);
            UI.Stretch(cDotRow, 8f * ks, 2f * ks, 8f * ks, 2f * ks);
            var cDotHlg = cDotRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            cDotHlg.spacing = 2f * ks; cDotHlg.childAlignment = TextAnchor.MiddleCenter;
            cDotHlg.childControlWidth = false; cDotHlg.childControlHeight = false;
            cDotHlg.childForceExpandWidth = false; cDotHlg.childForceExpandHeight = false;
            var dotSpr = GetHomeDotSprite();
            homeChestDots = new UnityEngine.UI.Image[Economy.ChestEvery];
            for (int di = 0; di < Economy.ChestEvery; di++)
            {
                var dGo = new GameObject("d" + di, typeof(RectTransform), typeof(UnityEngine.UI.Image));
                dGo.transform.SetParent(cDotRow, false);
                var dRt = (RectTransform)dGo.transform;
                dRt.sizeDelta = new Vector2(7.5f * ks, 7.5f * ks);
                var dImg = dGo.GetComponent<UnityEngine.UI.Image>();
                dImg.sprite = dotSpr;
                dImg.raycastTarget = false;
                homeChestDots[di] = dImg;
            }
            var cSp = UI.Node("sp", cDotRow);
            cSp.sizeDelta = new Vector2(3f * ks, 2f * ks);
            int cpFs = Mathf.Max(12, Mathf.RoundToInt(12.5f * ks));
            homeChestProgTxt = UI.CardTxt("cnt", cDotRow, "0/" + Economy.ChestEvery, cpFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter);
            homeChestProgTxt.raycastTarget = false;
            homeChestProgTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            homeChestProgTxt.rectTransform.sizeDelta = new Vector2(24f * ks, 18f * ks);
            SyncHomeChestProgress(Save.D.level % Economy.ChestEvery);

            // Left Bottom: Starter / Builder / Master amber hex + countdown sub-pill
            offerChipGo = HomeHexBadge(col, "Starter", "offer-starter-hero", true, ks, new Vector2(0, 1), new Vector2(8f * ks, -yBotHex), new Vector2(0, 1), 88f, new Vector2(0f, 3f), false, () =>
            {
                var live = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                if (live.kind != OfferKind.Timed) { Refresh(); return; }
                if (Services.Analytics != null) Services.Analytics.Event("offer_open", new Dictionary<string, object> { { "id", live.id }, { "from", "chip" } });
                ShowOfferModal(live, "chip");
            }, out _);
            offerChipLabelTxt = offerChipGo.transform.Find("plate/t")?.GetComponent<UnityEngine.UI.Text>();
            offerChipIconImg = offerChipGo.transform.Find("ic")?.GetComponent<UnityEngine.UI.Image>();
            var ocTimerPill = UI.Img("timerPill", offerChipGo.transform, "ui-k-hex-subpill");
            ocTimerPill.raycastTarget = false;
            Overlays.ApplyK1Slice(ocTimerPill, ks);
            UI.Place(ocTimerPill.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -120f * ks), new Vector2(96f * ks, 22f * ks), new Vector2(0.5f, 1f));
            int tmFs = Mathf.Max(12, Mathf.RoundToInt(14f * ks));
            offerChipTimerTxt = UI.CardTxt("tm", ocTimerPill.transform, "", tmFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter);
            offerChipTimerTxt.raycastTarget = false;
            offerChipTimerTxt.resizeTextForBestFit = true; offerChipTimerTxt.resizeTextMinSize = 11; offerChipTimerTxt.resizeTextMaxSize = tmFs;
            UI.Stretch(offerChipTimerTxt.rectTransform, 6f * ks, 2f * ks, 6f * ks, 2f * ks);
            offerChipGo.SetActive(false);

            // Right Top: Daily + red "!" badge (dynamic: only shown when unclaimed)
            var dailyGo = HomeHexBadge(col, "Daily", "ic-daily", false, ks, new Vector2(1, 1), new Vector2(-8f * ks, -yTopHex), new Vector2(1, 1), 72f, new Vector2(0f, -2f), true, OnDailyTap, out dailyRedDot);
            // Right Bottom: Boosters
            var boostsGo = HomeHexBadge(col, "Boosters", LatestUnlockedBoosterIcon(), false, ks, new Vector2(1, 1), new Vector2(-8f * ks, -yBotHex), new Vector2(1, 1), 76f, new Vector2(2f, 1f), false, ShowShop, out _);
            var boostsIcImg = boostsGo.transform.Find("ic")?.GetComponent<UnityEngine.UI.Image>();
            // 5th side button: No Ads (shown under Boosters on right rail when active; reflows right rail cleanly so all 5 clear CTA!)
            var noAdsGo = HomeHexBadge(col, "No Ads", "ui-ic-no-ads", false, ks, new Vector2(1, 1), new Vector2(-8f * ks, -(530f * ks + sideShift)), new Vector2(1, 1), 62f, Vector2.zero, false, () =>
            {
                RequestIapPurchase(Iap.NoAds.id, "Remove Ads", "Removes all interstitial ads forever.\nRewarded bonuses stay free!");
            }, out _);
            noAdsGo.SetActive(false);

            var chestRt = (RectTransform)chestSideGo.transform;
            var offerChipRt = (RectTransform)offerChipGo.transform;
            var dailyRt = (RectTransform)dailyGo.transform;
            var boostsRt = (RectTransform)boostsGo.transform;
            var noAdsRt = (RectTransform)noAdsGo.transform;

            // ---------------- PRIMARY CTA: 316x116 K1 Gold-Rimmed Striped Level Button + Hard!/Boss! Top Tab + Tilted Bonus Tag (mk.py lines 31-33) ----------------
            var playWrap = UI.Node("playWrap", col);
            UI.Place(playWrap, new Vector2(0.5f, 0f), new Vector2(0f, 168f * ks), new Vector2(316f * ks, 116f * ks), new Vector2(0.5f, 0f));
            var playBreathe = playWrap.gameObject.AddComponent<UIBreathe>();

            // Gold top arch tab behind CTA ("Hard!" / "Boss!", hidden on normal levels)
            var playTab = UI.Img("playTab", playWrap, "ui-k-cta-head");
            playTab.type = UnityEngine.UI.Image.Type.Simple;
            playTab.raycastTarget = false;
            UI.Place(playTab.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 38f * ks), new Vector2(140f * ks, 70f * ks), new Vector2(0.5f, 1f));
            int tabFs = Mathf.Max(20, Mathf.RoundToInt(27f * ks));
            var playTabTxt = UI.CardTxt("t", playTab.transform, "Hard!", tabFs, C.Hex("#2A0C66"), TextAnchor.MiddleCenter);
            playTabTxt.raycastTarget = false;
            playTabTxt.resizeTextForBestFit = true; playTabTxt.resizeTextMinSize = 18; playTabTxt.resizeTextMaxSize = tabFs;
            UI.Stretch(playTabTxt.rectTransform, 8f * ks, 28f * ks, 8f * ks, 6f * ks);
            playTab.gameObject.SetActive(false);

            var playBtn = UI.Btn("play", playWrap, "ui-k-cta-normal", null, 0, () =>
            {
                Services.Haptics.Play("play_tap");
                if (PastLast) { ShowMap(); BumpSoonLabel(mapSoonRt); return; }   // U-251(1): open Map with gentle bounce, no duplicate toast
                Motion.FlashTransition();
                App.I.PlayLevel(Save.D.level);
            });
            playImg = playBtn.targetGraphic as UnityEngine.UI.Image;
            if (playImg != null) playImg.type = UnityEngine.UI.Image.Type.Simple;
            var playBtnRt = (RectTransform)playBtn.transform;
            var playSpring = playBtn.GetComponent<UIPressSpring>();
            UI.Place(playBtnRt, new Vector2(0.5f, 0.5f), new Vector2(0f, -4f * ks), new Vector2(328f * ks, 132f * ks));
            var playSheen = UISheenSweep.Attach(playBtn.transform, 8f, 46f, 220f);

            int lvlFs = Mathf.Max(32, Mathf.RoundToInt(52f * ks));
            playLevelTxt = UI.CardTxt("lvl", playBtn.transform, "Level 1", lvlFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 5.4f * ks, 2.6f * ks);
            playLevelTxt.raycastTarget = false;
            playLevelTxt.resizeTextForBestFit = true; playLevelTxt.resizeTextMinSize = 26; playLevelTxt.resizeTextMaxSize = lvlFs;
            UI.Stretch(playLevelTxt.rectTransform, 18f * ks, 18f * ks, 18f * ks, 10f * ks);
            var playOutline = playLevelTxt.GetComponent<CartoonOutline>();

            // Tilted +7 deg (CSS clockwise = Unity -7 Z) right-side bonus coin tag (+50 Hard / +100 Boss; hidden on normal levels)
            var playRewPill = UI.Img("playRewPill", playWrap, "ui-k-cta-tag-hard");
            playRewPill.type = UnityEngine.UI.Image.Type.Simple;
            playRewPill.raycastTarget = false;
            UI.Place(playRewPill.rectTransform, new Vector2(1f, 1f), new Vector2(15f * ks, 0f), new Vector2(88f * ks, 88f * ks), new Vector2(1f, 1f));
            playRewPill.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -7f);

            var prIc = UI.Img("ic", playRewPill.transform, "ic-coin-gold");
            prIc.type = UnityEngine.UI.Image.Type.Simple; prIc.preserveAspect = true; prIc.raycastTarget = false;
            UI.Place(prIc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -13f * ks), new Vector2(32f * ks, 32f * ks), new Vector2(0.5f, 1f));

            int rewFs = Mathf.Max(18, Mathf.RoundToInt(24f * ks));
            var playRewTxt = UI.CardTxt("t", playRewPill.transform, "+50", rewFs, C.Hex("#FFE04A"), TextAnchor.MiddleCenter, C.Hex("#2A0C66"), 3.4f * ks, 1.4f * ks);
            playRewTxt.raycastTarget = false;
            playRewTxt.resizeTextForBestFit = true; playRewTxt.resizeTextMinSize = 16; playRewTxt.resizeTextMaxSize = rewFs;
            UI.Place(playRewTxt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 16f * ks), new Vector2(68f * ks, 28f * ks), new Vector2(0.5f, 0f));
            var playRewOl = playRewTxt.GetComponent<CartoonOutline>();
            playRewPill.gameObject.SetActive(false);

            // Compact Win Streak chip below CTA (hidden when Streak.Shown == 0; U-285 UX 21:4x: "Win Streak 4 · 1 more: +60" + coin icon)
            var playStreakPill = UI.Img("playStreakPill", playWrap, "ui-k-hex-subpill");
            playStreakPill.raycastTarget = false;
            Overlays.ApplyK1Slice(playStreakPill, ks);
            UI.Place(playStreakPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -8f * ks), new Vector2(268f * ks, 26f * ks), new Vector2(0.5f, 1f));
            var stRow = UI.Node("row", playStreakPill.transform);
            UI.Stretch(stRow, 10f * ks, 2f * ks, 10f * ks, 2f * ks);
            var stHlg = stRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            stHlg.spacing = 5f * ks; stHlg.childAlignment = TextAnchor.MiddleCenter;
            stHlg.childControlWidth = true; stHlg.childControlHeight = false;
            stHlg.childForceExpandWidth = false; stHlg.childForceExpandHeight = false;
            int stFs = Mathf.Max(12, Mathf.RoundToInt(14f * ks));
            var playStreakTxt = UI.CardTxt("t", stRow, "", stFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter);
            playStreakTxt.raycastTarget = false;
            playStreakTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            playStreakTxt.rectTransform.sizeDelta = new Vector2(210f * ks, 20f * ks);
            var playStreakCoin = UI.Img("ic", stRow, "ic-coin-gold");
            playStreakCoin.type = UnityEngine.UI.Image.Type.Simple; playStreakCoin.preserveAspect = true; playStreakCoin.raycastTarget = false;
            float stCoinSz = 17f * ks;
            var stCoinLe = playStreakCoin.gameObject.AddComponent<LayoutElement>();
            stCoinLe.preferredWidth = stCoinSz; stCoinLe.preferredHeight = stCoinSz;
            playStreakCoin.gameObject.SetActive(false);
            playStreakPill.gameObject.SetActive(false);

            // Shared K1 3-tab bottom dock (Shop · Home · Map)
            TabBar(home, 1);

            // Responsive safe-area vertical layout: matches mk.py exactly on tall phones (1320x2868) and guarantees 0 overlap on 1080x1920 + notched devices even with 5 side badges + Win Streak + Boss!
            Action layoutHomeVert = () =>
            {
                if (home == null || col == null) return;
                float topSafe = col.anchorMax.y < 0.999f ? (1f - col.anchorMax.y) * UI.Size.y : UI.TopSafeCss;
                float botSafe = col.anchorMin.y > 0.001f ? col.anchorMin.y * UI.Size.y : UI.BotSafeCss;
                float colH = col.rect.height > 100f ? col.rect.height : Mathf.Max(320f, UI.Size.y - topSafe - botSafe);
                bool compactH = colH < 700f;

                float curTopOff = topSafe > 4f ? 6f * ks : (compactH ? 12f : 54f) * ks;
                top.anchoredPosition = new Vector2(0f, -curTopOff);
                float curLogoH = (compactH ? 106f : 130f) * ks;
                float curLogoY = curTopOff + (compactH ? 66f : 78f) * ks;
                logoStage.anchoredPosition = new Vector2(0f, -curLogoY);
                logoStage.sizeDelta = new Vector2(248f * ks, curLogoH);

                bool hasStreak = playStreakPill != null && playStreakPill.gameObject.activeSelf;
                float activeTabTopInCol = 158f * ks;   // TabBar active pill always rises 158*ks above inner bottom (= col bottom)
                float ctaBotInCol = activeTabTopInCol + (hasStreak ? 42f : 16f) * ks;
                playWrap.anchoredPosition = new Vector2(0f, ctaBotInCol);

                float ctaTopFromColTop = colH - (ctaBotInCol + 116f * ks);
                float railMinTop = curTopOff + 74f * ks;
                float idealTopHex = Mathf.Max(railMinTop, 318f * ks - topSafe);
                float idealBotHex = 488f * ks - topSafe;
                float maxBotHex = ctaTopFromColTop - 142f * ks - 12f * ks;
                float curBotHex = Mathf.Min(idealBotHex, maxBotHex);
                float curTopHex = Mathf.Max(railMinTop, Mathf.Min(idealTopHex, curBotHex - 150f * ks));

                chestRt.anchoredPosition = new Vector2(8f * ks, -curTopHex);
                offerChipRt.anchoredPosition = new Vector2(8f * ks, -curBotHex);

                bool showNoAdsNow = noAdsGo != null && noAdsGo.activeSelf;
                if (showNoAdsNow)
                {
                    float rMaxBot = ctaTopFromColTop - 116f * ks - 12f * ks;
                    float span = Mathf.Max(180f * ks, rMaxBot - railMinTop);
                    float step = Mathf.Min(134f * ks, span * 0.5f);
                    float r2 = rMaxBot;
                    float r1 = r2 - step;
                    float r0 = Mathf.Max(railMinTop, r2 - 2f * step);
                    dailyRt.anchoredPosition = new Vector2(-8f * ks, -r0);
                    boostsRt.anchoredPosition = new Vector2(-8f * ks, -r1);
                    noAdsRt.anchoredPosition = new Vector2(-8f * ks, -r2);
                }
                else
                {
                    dailyRt.anchoredPosition = new Vector2(-8f * ks, -curTopHex);
                    boostsRt.anchoredPosition = new Vector2(-8f * ks, -curBotHex);
                }
            };
            var homeWatch = col.gameObject.AddComponent<RectHeightWatcher>();
            homeWatch.Bind(col, layoutHomeVert);

            homeRefresher = () =>
            {
                if (home == null) return;
                homeCoins.text = Save.D.coins.ToString("N0");
                int n = Save.D.level + 1;
                int pillLv = Save.D.level;
                if (App.I != null && App.I.levels.Count > 0) pillLv = Mathf.Min(pillLv, App.I.levels.Count - 1);
                int area = (pillLv / 10) + 1;
                int inArea = (pillLv % 10) + 1;
                if (areaText != null) areaText.text = "Area " + area + " · " + inArea + "/10";
                if (areaBarFill != null) areaBarFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(inArea / 10f), 1f);
                GameClock.Read();
                int chestProg = Save.D.level % Economy.ChestEvery;
                if (homeChestView != null) homeChestView.SetState(chestProg, Economy.ChestEvery);
                SyncHomeChestProgress(chestProg);
                if (dailyRedDot != null) dailyRedDot.gameObject.SetActive(DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day));
                if (boostsIcImg != null) boostsIcImg.sprite = UI.S(LatestUnlockedBoosterIcon());
                if (playStreakPill != null && playStreakTxt != null)
                {
                    int stShown = Streak.Shown(Save.D.shop.streak);
                    int stNext = Streak.NextChest(Save.D.shop.streak);
                    int stLeft = stNext > stShown ? stNext - stShown : 0;
                    int stCoins = 0;
                    if (stNext > 0)
                    {
                        int sci = Array.IndexOf(StreakConfig.ChestAt, stNext);
                        if (sci >= 0 && sci < StreakConfig.ChestCoins.Length) stCoins = StreakConfig.ChestCoins[sci];
                    }
                    playStreakPill.gameObject.SetActive(stShown > 0);
                    if (stShown > 0)
                    {
                        bool showGoal = stLeft > 0 && stCoins > 0;
                        playStreakTxt.text = showGoal
                            ? ("Win Streak " + stShown + " · " + stLeft + " more: +" + stCoins)
                            : ("Win Streak " + stShown);
                        if (playStreakCoin != null) playStreakCoin.gameObject.SetActive(showGoal);
                    }
                }
                bool showNoAds = Save.D.level >= MockAds.InterstitialFromLevel - 1 && Store.NoAdsForSale;
                if (noAdsGo != null) noAdsGo.SetActive(showNoAds);
                layoutHomeVert();
                if (offerChipGo != null)
                {
                    var live = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                    bool showChip = live.kind == OfferKind.Timed && live.secsLeft > 0 && Store.Sellable(live.id);
                    offerChipGo.SetActive(showChip);
                    liveOfferId = showChip ? live.id : null;
                    liveOfferSecs = showChip ? live.secsLeft : 0;
                    liveOfferRefT = Time.realtimeSinceStartup;
                    if (showChip && offerChipLabelTxt != null)
                        offerChipLabelTxt.text = live.id == Iap.Progress1.id ? "Builder" : live.id == Iap.Progress2.id ? "Master" : "Starter";
                    if (showChip && offerChipIconImg != null)
                        offerChipIconImg.sprite = UI.S(OfferHeroSprite(live.id));
                    if (showChip && offerChipTimerTxt != null) offerChipTimerTxt.text = FormatCountdown(liveOfferSecs);
                }
                var li = App.I.Info(Save.D.level);
                bool past = PastLast;
                bool isBoss = !past && li != null && li.boss;
                bool isHard = !past && li != null && li.hard && !isBoss;
                bool hasBonus = isBoss || isHard;

                playBtnRt.sizeDelta = past ? new Vector2(228f * ks, 48f * ks) : new Vector2(328f * ks, 132f * ks);
                playBtnRt.anchoredPosition = past ? Vector2.zero : new Vector2(0f, -4f * ks);
                playLevelTxt.text = past ? "New Levels Soon" : "Level " + n;
                int targetLvlFs = past ? Mathf.Max(16, Mathf.RoundToInt(18f * ks)) : lvlFs;
                playLevelTxt.fontSize = targetLvlFs;
                playLevelTxt.resizeTextMaxSize = targetLvlFs;
                playLevelTxt.resizeTextMinSize = past ? 14 : 26;
                playLevelTxt.color = past ? C.Hex("#DCE8F8") : Color.white;
                if (past)
                    UI.Stretch(playLevelTxt.rectTransform, 14f * ks, 6f * ks, 14f * ks, 6f * ks);
                else
                    UI.Stretch(playLevelTxt.rectTransform, 18f * ks, 18f * ks, (hasBonus ? 56f : 18f) * ks, 10f * ks);

                playTab.gameObject.SetActive(hasBonus);
                if (hasBonus)
                {
                    playTabTxt.text = isBoss ? "Boss!" : "Hard!";
                    playTabTxt.color = isBoss ? C.Hex("#5A080C") : C.Hex("#2A0C66");
                }

                playImg.sprite = UI.S(past ? "ui-pill-soon-flat" : isBoss ? "ui-k-cta-boss" : isHard ? "ui-k-cta-hard" : "ui-k-cta-normal");
                playImg.type = past ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
                if (past) UI.FitSlice(playImg);

                if (playBreathe != null) { playBreathe.enabled = !past; if (past) playWrap.localScale = Vector3.one; }
                if (playSpring != null) { playSpring.enabled = !past; if (past) playBtnRt.localScale = Vector3.one; }
                playBtn.transition = past ? Selectable.Transition.None : Selectable.Transition.ColorTint;
                if (playSheen != null) playSheen.gameObject.SetActive(!past);
                if (playOutline != null)
                {
                    playOutline.enabled = !past;
                    if (!past) playOutline.outlineColor = isBoss ? C.Hex("#5A080C") : isHard ? C.Hex("#2A0C66") : C.Hex("#0A2358");
                    playLevelTxt.SetVerticesDirty();
                }
                if (playRewPill != null)
                {
                    playRewPill.gameObject.SetActive(hasBonus);
                    if (hasBonus)
                    {
                        playRewPill.sprite = UI.S(isBoss ? "ui-k-cta-tag-boss" : "ui-k-cta-tag-hard");
                        playRewTxt.text = "+" + Economy.WinCoins(li);
                        if (playRewOl != null) { playRewOl.outlineColor = isBoss ? C.Hex("#5A080C") : C.Hex("#2A0C66"); playRewTxt.SetVerticesDirty(); }
                    }
                }
            };
        }

        // U-171(5): Home BOOSTS button shows the most recently unlocked booster (never a locked booster; TNT icon before L9)
        static string LatestUnlockedBoosterIcon()
        {
            for (int i = Boosters.All.Length - 1; i >= 0; i--)
            {
                var b = Boosters.All[i];
                if (Boosters.Unlocked(b.key)) return b.icon;
            }
            return "ic-boosts";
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
                pb.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); onPlus?.Invoke(); });
                var pIc = UI.Img("ic", pBg.transform, "ui-ic-white-plus");
                pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                UI.Stretch(pIc.rectTransform, 5f, 5f, 5f, 5f);
            }
            return tx;
        }

        // U-285 K1 Hexagonal Home Side Badge (100x106 hex + 94x33 gold-rimmed navy nameplate, mk.py lines 13-19)
        GameObject HomeHexBadge(Transform parent, string label, string iconSprite, bool amber, float ks,
            Vector2 anchor, Vector2 pos, Vector2 pivot, float iconSizePt, Vector2 iconOffPt, bool showBangDot,
            Action onClick, out UnityEngine.UI.Image dotImg)
        {
            dotImg = null;
            var root = UI.Node("side_" + label, parent);
            UI.Place(root, anchor, pos, new Vector2(100f * ks, 122f * ks), pivot);

            var hit = root.gameObject.AddComponent<UnityEngine.UI.Image>();
            hit.color = new Color(0, 0, 0, 0);
            var btn = root.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.navigation = new Navigation { mode = Navigation.Mode.None };
            btn.gameObject.AddComponent<UIPressSpring>();
            btn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); Services.Haptics.Play("ui_tap"); onClick?.Invoke(); });

            var hex = UI.Img("hex", root, amber ? "ui-k-hex-amber" : "ui-k-hex-blue");
            hex.type = UnityEngine.UI.Image.Type.Simple; hex.raycastTarget = false;
            UI.Place(hex.rectTransform, new Vector2(0, 1), new Vector2(-9f * ks, 7f * ks), new Vector2(118f * ks, 128f * ks), new Vector2(0, 1));

            if (!string.IsNullOrEmpty(iconSprite))
            {
                var ic = UI.Img("ic", root, iconSprite);
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(iconOffPt.x * ks, (-44f + iconOffPt.y) * ks), new Vector2(iconSizePt * ks, iconSizePt * ks), new Vector2(0.5f, 0.5f));
                var sh = ic.gameObject.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.35f);
                sh.effectDistance = new Vector2(0f, -4f * ks);
            }

            var plate = UI.Img("plate", root, "ui-k-hex-plate");
            plate.raycastTarget = false;
            Overlays.ApplyK1Slice(plate, ks);
            UI.Place(plate.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -79f * ks), new Vector2(104f * ks, 46f * ks), new Vector2(0.5f, 1f));

            int lblFs = Mathf.Max(15, Mathf.RoundToInt(19f * ks));
            var t = UI.CardTxt("t", plate.transform, label, lblFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#071C4C"), 3.2f * ks, 1.4f * ks);
            t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 14; t.resizeTextMaxSize = lblFs;
            UI.Stretch(t.rectTransform, 10f * ks, 14f * ks, 10f * ks, 7f * ks);

            if (showBangDot)
            {
                dotImg = UI.Img("dot", root, "ui-k-dot-bang");
                dotImg.type = UnityEngine.UI.Image.Type.Simple; dotImg.preserveAspect = true; dotImg.raycastTarget = false;
                UI.Place(dotImg.rectTransform, new Vector2(1, 1), new Vector2(7f * ks, 13f * ks), new Vector2(38f * ks, 38f * ks), new Vector2(1, 1));
                var bang = UI.CardTxt("b", dotImg.transform, "!", Mathf.Max(16, Mathf.RoundToInt(21f * ks)), Color.white, TextAnchor.MiddleCenter);
                bang.raycastTarget = false;
                UI.Stretch(bang.rectTransform, 2f * ks, 4f * ks, 2f * ks, 2f * ks);
            }
            return root.gameObject;
        }

        internal PopupCleanupGuard HideBackdropHudForModal(GameObject modalHost)
        {
            var hidden = new List<GameObject>();
            Action<RectTransform> hideScreenHud = screen =>
            {
                if (screen == null || !screen.gameObject.activeInHierarchy) return;
                for (int i = 0; i < screen.childCount; i++)
                {
                    var ch = screen.GetChild(i);
                    if ((ch.name == "col" || ch.name == "tabbar") && ch.gameObject.activeSelf)
                    {
                        ch.gameObject.SetActive(false);
                        hidden.Add(ch.gameObject);
                    }
                }
            };
            hideScreenHud(home);
            hideScreenHud(shop);
            hideScreenHud(map);
            return Overlays.AttachCleanup(modalHost, () =>
            {
                for (int i = 0; i < hidden.Count; i++)
                    if (hidden[i] != null) hidden[i].SetActive(true);
            });
        }

        void OnChestTap()
        {
            if (chestModal != null)
            {
                var oldG = chestModal.GetComponent<PopupCleanupGuard>();
                if (oldG != null) oldG.RestoreNow();
                chestModal.name = "_oldChest"; chestModal.gameObject.SetActive(false); Destroy(chestModal.gameObject); chestModal = null;
            }
            int prog = Save.D.level % Economy.ChestEvery;
            int need = Economy.ChestEvery - prog;
            int nextLv = Save.D.level + 1;
            float k = Overlays.K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            chestModal = UI.Full("chestModal", UI.root);
            chestModal.SetAsLastSibling();
            var cleanup = HideBackdropHudForModal(chestModal.gameObject);
            Action closeChest = () =>
            {
                if (cleanup != null) cleanup.RestoreNow();
                if (chestModal != null) { Destroy(chestModal.gameObject); chestModal = null; }
            };
            var dim = Overlays.BuildK1Backdrop(chestModal, k, out _, 0.90f);
            var dimBtn = dim.gameObject.AddComponent<UnityEngine.UI.Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            dimBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closeChest(); });
            var col = UI.SafeColumn("col", chestModal, UI.MaxContentWidth);

            // Top-left K1 coin pill only (Home HUD hidden behind 90% dark scrim)
            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);
            Overlays.BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            // U-280 K1 gold-rimmed deep-blue card (visible width 388*k = 88.2% screen width)
            var panel = UI.Img("panel", col, "ui-k-card-blue");
            Overlays.ApplyK1Slice(panel, k);
            Overlays.AttachK1Skyline(panel, k);
            float cardW = 396f * k;
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(cardW, 500f * k));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(26f * k), Mathf.RoundToInt(26f * k), Mathf.RoundToInt(74f * k), Mathf.RoundToInt(38f * k));
            vlg.spacing = 20f * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var headerBand = UI.Img("ribbon", panel.transform, "ui-k-header-blue");
            headerBand.type = UnityEngine.UI.Image.Type.Simple;
            headerBand.raycastTarget = false;
            headerBand.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(headerBand.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(424f * k, 118f * k), new Vector2(0.5f, 1f));
            int hdrFs = Mathf.Max(26, Mathf.RoundToInt(44f * k));
            var ribTxt = UI.CardTxt("t", headerBand.transform, "Level Chest", hdrFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.2f * k, 2.2f * k);
            ribTxt.resizeTextForBestFit = true; ribTxt.resizeTextMinSize = 24; ribTxt.resizeTextMaxSize = hdrFs;
            UI.Stretch(ribTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            var closeX = UI.Img("close", panel.transform, "ui-k-btn-x");
            closeX.type = UnityEngine.UI.Image.Type.Simple; closeX.preserveAspect = true;
            closeX.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeX.rectTransform, new Vector2(1f, 1f), new Vector2(22f * k, 52f * k), new Vector2(78f * k, 78f * k), new Vector2(1f, 1f));
            var closeBtn = closeX.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closeChest(); });

            // U-284(D): Align sunburst rays directly behind chest hero visual center (was 38*k, ~41pt below chest)
            var well = Overlays.BuildK0Well(panel.transform, out var wellContent, raysOffsetY: (shortScr ? 78f : 81f) * k, withRays: true, k: k);
            well.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 286f : 316f) * k;
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.spacing = (shortScr ? 8f : 10f) * k;
            wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            var stage = UI.Node("chestStage", wellContent);
            float stageH = (shortScr ? 136f : 158f) * k;
            var stageLe = stage.gameObject.AddComponent<LayoutElement>();
            stageLe.minHeight = stageLe.preferredHeight = stageH;
            float chestSz = (shortScr ? 120f : 138f) * k;
            var chestGlow = UI.Img("chestGlow", stage, "ui-k2-win-glow", new Color(1f, 0.88f, 0.42f, 0.68f));
            chestGlow.type = UnityEngine.UI.Image.Type.Simple; chestGlow.preserveAspect = true; chestGlow.raycastTarget = false;
            UI.Place(chestGlow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f * k), new Vector2(chestSz * 1.65f, chestSz * 1.65f));
            var chestHero = SteelChestView.Create(stage, chestSz);
            // Compensate SteelChestView's -0.16*size body offset so the chest sits high & clear of caption
            UI.Place(chestHero.root, new Vector2(0.5f, 0.5f), new Vector2(0f, 18f * k), new Vector2(chestSz, chestSz));
            chestHero.SetState(prog, Economy.ChestEvery);

            string subStr = PastLast
                ? "More levels soon!"
                : need == 1
                    ? "<color=#1C6FE0>1</color> more win to open!"
                    : "<color=#1C6FE0>" + need + "</color> more wins to open!";
            int subFs = Mathf.Max(18, Mathf.RoundToInt(25f * k));
            var sub = UI.CardTxt("sub", wellContent, subStr, subFs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
            sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 16; sub.resizeTextMaxSize = subFs;
            var subLe = sub.gameObject.AddComponent<LayoutElement>();
            subLe.minHeight = subLe.preferredHeight = 32f * k;

            var barWrap = UI.Node("barWrap", wellContent);
            var barLe = barWrap.gameObject.AddComponent<LayoutElement>();
            barLe.minHeight = barLe.preferredHeight = 38f * k;
            var track = UI.Img("track", barWrap, "ui-k2-bar-track");
            track.raycastTarget = false;
            Overlays.ApplyK1Slice(track, k);
            UI.Place(track.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(296f * k, 36f * k));
            var fill = UI.Img("fill", track.transform, "ui-k2-bar-green");
            fill.raycastTarget = false;
            Overlays.ApplyK1Slice(fill, k);
            float frac = Mathf.Clamp01((float)prog / Mathf.Max(1, Economy.ChestEvery));
            var fr = fill.rectTransform;
            float pb = 4f * k;
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(frac, 1f);
            fr.offsetMin = new Vector2(pb, pb); fr.offsetMax = new Vector2(frac > 0.01f ? -pb : 0f, -pb);
            fill.gameObject.SetActive(prog > 0);
            int pFs = Mathf.Max(17, Mathf.RoundToInt(22f * k));
            var progTxt = UI.CardTxt("progTxt", track.transform, prog + "/" + Economy.ChestEvery, pFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.4f * k, 1.2f * k);
            UI.Stretch(progTxt.rectTransform, 4f, 1f, 4f, 1f);

            var rewRow = UI.Node("rewardRow", wellContent);
            var rewLe = rewRow.gameObject.AddComponent<LayoutElement>();
            rewLe.minHeight = rewLe.preferredHeight = 36f * k;
            var rh = rewRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            rh.spacing = 8f * k; rh.childAlignment = TextAnchor.MiddleCenter;
            rh.childControlWidth = true; rh.childControlHeight = true;
            rh.childForceExpandWidth = false; rh.childForceExpandHeight = false;
            var rc = UI.Img("c", rewRow, "ic-coin-gold"); rc.type = UnityEngine.UI.Image.Type.Simple; rc.preserveAspect = true; rc.raycastTarget = false;
            float coinIcSz = 32f * k;
            rc.rectTransform.sizeDelta = new Vector2(coinIcSz, coinIcSz);
            var rcLe = rc.gameObject.AddComponent<LayoutElement>(); rcLe.minWidth = rcLe.preferredWidth = coinIcSz; rcLe.minHeight = rcLe.preferredHeight = coinIcSz;
            int rewFs = Mathf.Max(18, Mathf.RoundToInt(24f * k));
            var rt = UI.CardTxt("t", rewRow, "+" + Economy.ChestCoins.ToString("N0") + " Coins", rewFs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            var rtLe = rt.gameObject.AddComponent<LayoutElement>(); rtLe.minHeight = rtLe.preferredHeight = 32f * k;
            rt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Primary green K1 button (326*k x 100*k = 74.1% x 22.7% screen width)
            var playWrap = UI.Node("playWrap", panel.transform);
            playWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 100f * k;
            var playBtn = UI.Btn("playChest", playWrap, "ui-k-btn-green", null, 0, () =>
            {
                closeChest();
                if (PastLast) { ShowMap(); BumpSoonLabel(mapSoonRt); return; }   // U-251(1): view Map cleanly without duplicate toast
                Motion.FlashTransition();
                App.I.PlayLevel(Save.D.level);
            });
            Overlays.ApplyK1Slice(playBtn.targetGraphic as UnityEngine.UI.Image, k);
            UI.Place((RectTransform)playBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(326f * k, 100f * k));
            UISheenSweep.Attach(playBtn.transform, 8f, 38f, 170f);
            int ptFs = Mathf.Max(24, Mathf.RoundToInt(36f * k));
            var pt = UI.CardTxt("t", playBtn.transform, PastLast ? "View Map" : "Play Level " + nextLv, ptFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.8f * k, 2.0f * k);
            pt.resizeTextForBestFit = true; pt.resizeTextMinSize = 22; pt.resizeTextMaxSize = ptFs;
            UI.Stretch(pt.rectTransform, 18f * k, 12f * k, 18f * k, 14f * k);

            if (!Save.D.rm)
                UI.Run(UI.Tween(Motion.PopIn, x => { if (panel != null) panel.transform.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, Motion.OutBack(x)); }));
        }

        static string PickDailyBooster()
        {
            var list = new List<KeyValuePair<string, int>>();
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) list.Add(new KeyValuePair<string, int>(b.key, Boosters.Stock(b.key)));
            return DailyGift7.PickBooster(list);
        }

        internal static string PickDailyBoosterPublic() { return PickDailyBooster(); }

        // U-145: Shared atomic daily gift claim (used by Daily modal and CoinShortage quick-claim)
        internal static Gift ClaimDailyGiftNow()
        {
            GameClock.Read();
            var got = DailyGift7.Claim(ref Save.D.shop.gift, GameClock.Day, PickDailyBooster());
            if (!got.Any) return got;
            if (got.coins > 0) Save.D.coins += got.coins;
            if (got.booster != null && got.boosterN > 0) SaveData.Set(Save.D.bst, got.booster, Boosters.Stock(got.booster) + got.boosterN);
            Save.Write();
            if (got.coins > 0) Economy.TrackCoins(got.coins, "daily_gift");
            if (Services.Analytics != null) Services.Analytics.Event("gift_claim", new Dictionary<string, object> { { "step", got.step }, { "coins", got.coins }, { "booster", got.booster ?? "" } });
            AudioMan.I.Sfx("star"); AudioMan.I.Sfx("coin"); Services.Haptics.Play("upgrade");   // U-293: a gift opens with "star" (as the chest)
            if (I != null) I.Refresh();
            return got;
        }

        static string DailyRewardLabel(Gift g)
        {
            if (g.booster != null)
            {
                var b = Boosters.Get(g.booster);
                string bs = "+" + g.boosterN + " " + (b != null ? (b.key == "net" ? b.name : b.shortName) : g.booster);
                return g.coins > 0 ? "+" + g.coins + " Coins " + bs : bs;   // U-146(4): day 3 pays both
            }
            return "+" + g.coins + " Coins";
        }

        // U-280: Full-screen K1 Daily Gift matching K1/gift.png (blue gradient #1450B8->#081D52, rays, 2x3 tiles with Day 3 dual items & non-overlapping checkmarks, Day 7 skyline bar, K1 Claim button)
        void OnDailyTap()
        {
            GameClock.Read();
            if (dailyModal != null)
            {
                var oldG = dailyModal.GetComponent<PopupCleanupGuard>();
                if (oldG != null) oldG.RestoreNow();
                dailyModal.name = "_oldDaily"; dailyModal.gameObject.SetActive(false); Destroy(dailyModal.gameObject); dailyModal = null;
            }
            string day7Bst = PickDailyBooster();
            int nextStep = DailyGift7.NextStep(Save.D.shop.gift);
            bool canClaim = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);
            float k = Overlays.K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            dailyModal = UI.Full("dailyModal", UI.root);
            dailyModal.SetAsLastSibling();
            var cleanup = HideBackdropHudForModal(dailyModal.gameObject);
            Action closeDaily = () =>
            {
                if (cleanup != null) cleanup.RestoreNow();
                if (dailyModal != null) { Destroy(dailyModal.gameObject); dailyModal = null; }
            };

            // U-287 K2: Radial royal-blue backdrop (#2A78EA -> #0F3F9F -> #06184A) blocking clicks behind
            var bgImg = UI.Img("giftBg", dailyModal, "ui-k2-gift-bg");
            bgImg.type = UnityEngine.UI.Image.Type.Simple;
            bgImg.raycastTarget = true;
            UI.Stretch(bgImg.rectTransform);

            // Subtle rotating golden radial rays matching K2/gift.png (opacity 0.22 over radial blue)
            var bgRays = UI.Img("giftRays", dailyModal, "ui-k-well-rays", new Color(1f, 0.88f, 0.56f, 0.22f));
            bgRays.type = UnityEngine.UI.Image.Type.Simple; bgRays.preserveAspect = true; bgRays.raycastTarget = false;
            UI.Place(bgRays.rectTransform, new Vector2(0.5f, 0.58f), Vector2.zero, new Vector2(1300f * k, 1300f * k));
            bgRays.gameObject.AddComponent<SlowSpin>();

            var col = UI.SafeColumn("col", dailyModal, UI.MaxContentWidth);

            // Top bar: K1 Coin Pill at top-left + clean K1 red/gold X button at top-right (allows closing without claiming)
            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 56f * k);
            Overlays.BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            var closeX = UI.Img("close", top, "ui-k-btn-x");
            closeX.type = UnityEngine.UI.Image.Type.Simple; closeX.preserveAspect = true;
            UI.Place(closeX.rectTransform, new Vector2(1f, 0.5f), new Vector2(-18f * k, 0f), new Vector2(62f * k, 62f * k), new Vector2(1f, 0.5f));
            var closeBtn = closeX.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closeDaily(); });

            // Main vertical layout centered in full-screen safe area
            var stage = UI.Node("panel", col);
            stage.anchorMin = new Vector2(0.5f, 0f);
            stage.anchorMax = new Vector2(0.5f, 1f);
            stage.pivot = new Vector2(0.5f, 0.5f);
            stage.offsetMin = new Vector2(-210f * k, (shortScr ? 18f : 32f) * k);
            stage.offsetMax = new Vector2(210f * k, -(coinTopY + (shortScr ? 54f : 62f) * k));
            var vlg = stage.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = (shortScr ? 14f : 22f) * k;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;

            // U-287 K2: 4-layer celebratory tilted "Daily Gift" title (mk2.py: 72px, rotate(-2deg))
            var titleWrap = UI.Node("titleWrap", stage);
            float titleH = (shortScr ? 74f : 90f) * k;
            titleWrap.sizeDelta = new Vector2(404f * k, titleH);
            var titleLe = titleWrap.gameObject.AddComponent<LayoutElement>();
            titleLe.minWidth = titleLe.preferredWidth = 404f * k;
            titleLe.minHeight = titleLe.preferredHeight = titleH;
            var titleTxt = UI.CelebrateTxt("t", titleWrap, "Daily Gift", (shortScr ? 64f : 72f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f);
            UI.Place(titleTxt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f * k, titleH));

            // Days 1-6: 2 rows x 3 K2 tiles (exact mk2.py: width 400*k, tile 122x154*k, today scaled 1.09x on top via SetAsLastSibling!)
            float gridW = 400f * k;
            float tileH = (shortScr ? 136f : 154f) * k;
            float tileGap = 17f * k;
            float rowGap = shortScr ? 14f * k : 22f * k;
            float tileW = (gridW - tileGap * 2f) / 3f;
            float gridH = tileH * 2f + rowGap;
            var gridBox = UI.Node("grid", stage);
            gridBox.sizeDelta = new Vector2(gridW, gridH);
            var gLe = gridBox.gameObject.AddComponent<LayoutElement>();
            gLe.minWidth = gLe.preferredWidth = gridW;
            gLe.minHeight = gLe.preferredHeight = gridH;
            gLe.flexibleHeight = 0f;

            RectTransform highlightSlot = null;
            for (int row = 0; row < 2; row++)
            {
                float cy = (row == 0 ? (tileH * 0.5f + rowGap * 0.5f) : -(tileH * 0.5f + rowGap * 0.5f));
                for (int c = 0; c < 3; c++)
                {
                    int step = row * 3 + c + 1;
                    var g = DailyGift7.Preview(step, day7Bst);
                    bool past = step < nextStep;
                    bool cur = step == nextStep;
                    bool highlight = cur && canClaim;

                    float cx = (c - 1) * (tileW + tileGap);
                    var slot = UI.Node("d" + step, gridBox);
                    UI.Place(slot, new Vector2(0.5f, 0.5f), new Vector2(cx, cy), new Vector2(tileW, tileH), new Vector2(0.5f, 0.5f));
                    if (highlight)
                    {
                        slot.localScale = Vector3.one * 1.09f;
                        highlightSlot = slot;
                        var glow = UI.Img("glow", slot, "ui-k2-gift-glow");
                        glow.type = UnityEngine.UI.Image.Type.Simple; glow.raycastTarget = false;
                        UI.Stretch(glow.rectTransform, -28f * k, -28f * k, -28f * k, -28f * k);
                    }

                    string tileSpr = past ? "ui-k2-gift-tile-done" : highlight ? "ui-k2-gift-tile-now" : "ui-k2-gift-tile-next";
                    var cell = UI.Img("bg", slot, tileSpr);
                    cell.raycastTarget = false;
                    Overlays.ApplyK1Slice(cell, k);
                    UI.Stretch(cell.rectTransform, -6f * k, -4f * k, -6f * k, -12f * k);

                    var contentHost = UI.Node("in", slot);
                    UI.Stretch(contentHost, 8f * k, 9f * k, 8f * k, 10f * k);
                    var cv = contentHost.gameObject.AddComponent<VerticalLayoutGroup>();
                    cv.spacing = (shortScr ? 2f : 3f) * k; cv.childAlignment = TextAnchor.MiddleCenter;
                    cv.childControlWidth = true; cv.childControlHeight = true;
                    cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;

                    int dayFs = Mathf.Max(17, Mathf.RoundToInt((shortScr ? 19f : 21f) * k));
                    var dLbl = UI.CardTxt("d", contentHost, "Day " + step, dayFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.4f * k, 1.2f * k);
                    dLbl.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 24f : 26f) * k;

                    float iconAlpha = past ? 0.50f : 1f;
                    Color valOl = highlight ? C.Hex("#5A2F08") : C.Hex("#0A2358");
                    if (g.booster != null)
                    {
                        // U-287 / U-272(2) / spec.md: Day 3 MUST show BOTH items (coins + Net/Ball), each with its own clear number!
                        var pair = UI.Node("dual", contentHost);
                        pair.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 82f : 96f) * k;
                        var pHlg = pair.gameObject.AddComponent<HorizontalLayoutGroup>();
                        pHlg.spacing = 2f * k; pHlg.childAlignment = TextAnchor.MiddleCenter;
                        pHlg.childControlWidth = true; pHlg.childControlHeight = true;
                        pHlg.childForceExpandWidth = true; pHlg.childForceExpandHeight = true;

                        var vb = Boosters.Get(g.booster);
                        string bSpr = (vb != null && !string.IsNullOrEmpty(vb.icon)) ? vb.icon : "ic-boosts";

                        Action<string, string, string, float> addMini = (nm, spr, txt, iconSz) =>
                        {
                            var colM = UI.Node(nm, pair);
                            var mVlg = colM.gameObject.AddComponent<VerticalLayoutGroup>();
                            mVlg.spacing = 2f * k; mVlg.childAlignment = TextAnchor.MiddleCenter;
                            mVlg.childControlWidth = true; mVlg.childControlHeight = true;
                            mVlg.childForceExpandWidth = true; mVlg.childForceExpandHeight = false;
                            var iw = UI.Node("iw", colM);
                            iw.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 44f : 54f) * k;
                            var ic = UI.Img("ic", iw, spr, new Color(1f, 1f, 1f, iconAlpha));
                            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                            UI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(iconSz, iconSz));
                            if (!past) UI.AddIconShadow(ic, -4f * k, 0.32f);
                            int mf = Mathf.Max(16, Mathf.RoundToInt((shortScr ? 18f : 20f) * k));
                            var lb = UI.CardTxt("v", colM, txt, mf, Color.white, TextAnchor.MiddleCenter, valOl, 2.4f * k, 1.2f * k);
                            lb.horizontalOverflow = HorizontalWrapMode.Overflow;
                            lb.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 24f : 26f) * k;
                        };
                        addMini("mCoin", "ic-coin-gold", "+" + g.coins, (shortScr ? 42f : 48f) * k);
                        addMini("mBst", bSpr, "×" + g.boosterN, (shortScr ? 44f : 52f) * k);
                    }
                    else
                    {
                        var icWrap = UI.Node("icWrap", contentHost);
                        float icWrapH = (shortScr ? 56f : 72f) * k;
                        icWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = icWrapH;
                        string coinSpr = step == 4 ? "ic-coins-pack-1" : step == 5 ? "ic-coins-pack-2" : step == 6 ? "ic-coins-pack-3" : "ic-coin-gold";
                        var coinIc = UI.Img("ic", icWrap, coinSpr, new Color(1f, 1f, 1f, iconAlpha));
                        coinIc.type = UnityEngine.UI.Image.Type.Simple; coinIc.preserveAspect = true; coinIc.raycastTarget = false;
                        float baseSz = step <= 2 ? 56f : step == 4 ? 68f : step == 5 ? 72f : 76f;
                        float icSz = (shortScr ? baseSz * 0.86f : baseSz) * k;
                        UI.Place(coinIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(icSz, icSz));
                        if (!past) UI.AddIconShadow(coinIc, -4f * k, 0.34f);

                        int valFs = Mathf.Max(20, Mathf.RoundToInt((shortScr ? 26f : 29f) * k));
                        var vLbl = UI.CardTxt("v", contentHost, g.coins.ToString("N0"), valFs, Color.white, TextAnchor.MiddleCenter, valOl, 3.0f * k, 1.5f * k);
                        vLbl.resizeTextForBestFit = true; vLbl.resizeTextMinSize = 18; vLbl.resizeTextMaxSize = valFs;
                        vLbl.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 28f : 34f) * k;
                    }

                    // U-287 K2: radial green checkmark at bottom-right corner so it NEVER overlaps "Day N"!
                    if (past)
                    {
                        var chk = UI.Img("chk", slot, "ui-k2-check-circle");
                        chk.type = UnityEngine.UI.Image.Type.Simple; chk.preserveAspect = true; chk.raycastTarget = false;
                        float ckSz = (shortScr ? 36f : 42f) * k;
                        UI.Place(chk.rectTransform, new Vector2(1f, 0f), new Vector2(9f * k, -9f * k), new Vector2(ckSz, ckSz), new Vector2(1f, 0f));
                    }
                }
            }
            if (highlightSlot != null) highlightSlot.SetAsLastSibling();

            // U-287 K2: Day 7 Full-Width Radial Gold Bonus Bar with overflowing shadowed hero icon (matches mk2.py F2 & gift.png)
            {
                var g7 = DailyGift7.Preview(7, day7Bst);
                bool cur7 = nextStep == 7;
                bool hi7 = cur7 && canClaim;

                float d7H = (shortScr ? 96f : 112f) * k;
                var d7Slot = UI.Node("d7", stage);
                d7Slot.sizeDelta = new Vector2(gridW, d7H);
                var d7Le = d7Slot.gameObject.AddComponent<LayoutElement>();
                d7Le.minWidth = d7Le.preferredWidth = gridW;
                d7Le.minHeight = d7Le.preferredHeight = d7H;

                if (hi7)
                {
                    var g7Glow = UI.Img("glow", d7Slot, "ui-k2-gift-glow");
                    g7Glow.type = UnityEngine.UI.Image.Type.Simple; g7Glow.raycastTarget = false;
                    UI.Stretch(g7Glow.rectTransform, -24f * k, -20f * k, -24f * k, -20f * k);
                }

                var d7Frame = UI.Img("frame", d7Slot, "ui-k2-gift-day7");
                d7Frame.raycastTarget = false;
                Overlays.ApplyK1Slice(d7Frame, k);
                UI.Stretch(d7Frame.rectTransform, -6f * k, -4f * k, -6f * k, -14f * k);

                string d7Spr = "ic-coin-stack";
                if (g7.booster != null)
                {
                    var b7 = Boosters.Get(g7.booster);
                    if (b7 != null && !string.IsNullOrEmpty(b7.icon)) d7Spr = b7.icon;
                }
                // Hero Day 7 icon overflows the top rim (matching mk2.py top:-30px height:134px)
                float d7IcSz = (shortScr ? 104f : 126f) * k;
                var c7Ic = UI.Img("ic", d7Slot, d7Spr);
                c7Ic.type = UnityEngine.UI.Image.Type.Simple; c7Ic.preserveAspect = true; c7Ic.raycastTarget = false;
                UI.Place(c7Ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(22f * k, 14f * k), new Vector2(d7IcSz, d7IcSz), new Vector2(0f, 0.5f));
                UI.AddIconShadow(c7Ic, -8f * k, 0.44f);

                var d7TxtCol = UI.Node("row", d7Slot);
                UI.Place(d7TxtCol, new Vector2(0f, 0.5f), new Vector2(168f * k, 2f * k), new Vector2(216f * k, d7H - 18f * k), new Vector2(0f, 0.5f));
                var d7Vlg = d7TxtCol.gameObject.AddComponent<VerticalLayoutGroup>();
                d7Vlg.spacing = 0f; d7Vlg.childAlignment = TextAnchor.MiddleLeft;
                d7Vlg.childControlWidth = true; d7Vlg.childControlHeight = true;
                d7Vlg.childForceExpandWidth = true; d7Vlg.childForceExpandHeight = false;

                int d7HeadFs = Mathf.Max(20, Mathf.RoundToInt((shortScr ? 24f : 27f) * k));
                var t7Head = UI.CardTxt("h", d7TxtCol, "Day 7 Bonus", d7HeadFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#8A3A04"), 3.0f * k, 1.4f * k);
                t7Head.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 28f : 32f) * k;

                string d7ValStr = g7.booster != null ? ("×" + g7.boosterN) : ("+" + g7.coins.ToString("N0"));
                int d7ValFs = Mathf.Max(28, Mathf.RoundToInt((shortScr ? 36f : 44f) * k));
                var t7Val = UI.CardTxt("v", d7TxtCol, d7ValStr, d7ValFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#8A3A04"), 3.8f * k, 1.8f * k);
                t7Val.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 40f : 48f) * k;
            }

            // Primary K1 Claim Button (326*k x 100*k = 74.1% x 22.7% screen width, exact match to K1/gift.png)
            var claimWrap = UI.Node("claimWrap", stage);
            float claimH = (shortScr ? 90f : 100f) * k;
            claimWrap.sizeDelta = new Vector2(326f * k, claimH);
            var cwLe = claimWrap.gameObject.AddComponent<LayoutElement>();
            cwLe.minWidth = cwLe.preferredWidth = 326f * k;
            cwLe.minHeight = cwLe.preferredHeight = claimH;

            var claimBtn = UI.Btn("claimDaily", claimWrap, canClaim ? "ui-k-btn-green" : "ui-k-btn-blue", null, 0, () =>
            {
                GameClock.Read();
                var got = DailyGift7.Claim(ref Save.D.shop.gift, GameClock.Day, PickDailyBooster());
                if (!got.Any) { UI.Toast("Claimed today — see you tomorrow!"); return; }
                // Reward + gift state written in ONE Save.Write()
                if (got.coins > 0) Save.D.coins += got.coins;
                if (got.booster != null && got.boosterN > 0) SaveData.Set(Save.D.bst, got.booster, Boosters.Stock(got.booster) + got.boosterN);
                Save.Write();
                if (got.coins > 0) Economy.TrackCoins(got.coins, "daily_gift");
                if (Services.Analytics != null) Services.Analytics.Event("gift_claim", new Dictionary<string, object> { { "step", got.step }, { "coins", got.coins }, { "booster", got.booster ?? "" } });
                AudioMan.I.Sfx("coin"); Services.Haptics.Play("upgrade");
                closeDaily();
                Refresh();
                if (shop != null && shop.gameObject.activeSelf) ShowShop();
                // U-131c batch 3: Interactive <= 1.2 s Daily Gift ceremony (box pops center, big +N, coins fly to wallet, tap-to-skip) instead of toast over LEVEL!
                UI.Run(DailyGiftCeremonyRoutine(got));
            });
            Overlays.ApplyK1Slice(claimBtn.targetGraphic as UnityEngine.UI.Image, k);
            if (!canClaim && claimBtn.targetGraphic is UnityEngine.UI.Image dimIm) dimIm.color = new Color(0.76f, 0.84f, 0.96f, 1f);
            UI.Stretch((RectTransform)claimBtn.transform);
            int cbFs = Mathf.Max(22, Mathf.RoundToInt((canClaim ? 43f : 26f) * k));
            var cbt = UI.CardTxt("t", claimBtn.transform, canClaim ? "Claim" : "Come Back Tomorrow", cbFs, Color.white, TextAnchor.MiddleCenter, canClaim ? C.Hex("#0F5A06") : C.Hex("#0A3A80"), (canClaim ? 4.2f : 3.0f) * k, (canClaim ? 2.2f : 1.5f) * k);
            cbt.resizeTextForBestFit = true; cbt.resizeTextMinSize = 18; cbt.resizeTextMaxSize = cbFs;
            UI.Stretch(cbt.rectTransform, 18f * k, 12f * k, 18f * k, 14f * k);
            if (canClaim) UISheenSweep.Attach(claimBtn.transform, 8f, 38f, 170f);

            if (!Save.D.rm)
                UI.Run(UI.Tween(Motion.PopIn, x => { if (stage != null) stage.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, Motion.OutBack(x)); }));
        }

        // U-131c batch 3: <= 1.2 s Daily Gift open ceremony (visual-only — reward is ALREADY written in Save.D!)
        IEnumerator DailyGiftCeremonyRoutine(Gift got)
        {
            if (UI.root == null) yield break;
            bool onShop = shop != null && shop.gameObject.activeSelf;
            RectTransform targetWalletRt = (onShop && shopCoinPill != null) ? shopCoinPill : HomeCoinPill;
            UnityEngine.UI.Text targetWalletTxt = (onShop && shopCoins != null) ? shopCoins : homeCoins;
            int finalCoins = Save.D.coins;
            int shownCoins = got.coins > 0 ? Mathf.Max(0, finalCoins - got.coins) : finalCoins;
            if (got.coins > 0 && targetWalletTxt != null) targetWalletTxt.text = shownCoins.ToString("N0");

            var modal = UI.Full("dailyGiftCeremony", UI.root);
            modal.SetAsLastSibling();
            var scrim = UI.Blocker(modal, new Color(0.03f, 0.06f, 0.16f, 0f));
            bool skip = false;
            var tapBtn = scrim.gameObject.AddComponent<UnityEngine.UI.Button>();
            tapBtn.transition = Selectable.Transition.None;
            tapBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            tapBtn.onClick.AddListener(() => { skip = true; });
            var col = UI.SafeColumn("col", modal, UI.MaxContentWidth);

            var rays = UI.Img("rays", col, "fx-sunburst-rays", new Color(1f, 0.90f, 0.42f, 0f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(300f, 300f));
            rays.gameObject.AddComponent<SlowSpin>();

            string heroIcon = "ic-daily";
            if (got.booster != null)
            {
                var bd = Boosters.Get(got.booster);
                if (bd != null && !string.IsNullOrEmpty(bd.icon)) heroIcon = bd.icon;
            }
            var giftBox = UI.Img("giftBox", col, "ic-daily");
            giftBox.type = UnityEngine.UI.Image.Type.Simple; giftBox.preserveAspect = true; giftBox.raycastTarget = false;
            UI.Place(giftBox.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(142f, 142f));

            var dayPill = UI.Img("dayPill", col, "ui-pill-hud-dark");
            dayPill.raycastTarget = false;
            UI.Place(dayPill.rectTransform, new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(204f, 36f));
            var dayTxt = UI.CardTxt("t", dayPill.transform, "Day " + got.step + " Gift!", 17f, C.Hex("#FFE27A"), TextAnchor.MiddleCenter, C.Hex("#0B1B42"), 2.0f, 1.0f);
            UI.Stretch(dayTxt.rectTransform, 8f, 2f, 8f, 2f);

            string bigStr = got.coins > 0 ? ("+" + got.coins.ToString("N0")) : DailyRewardLabel(got);
            var amtTxt = UI.CardTxt("amt", col, bigStr, 54f, C.Hex("#FFE042"), TextAnchor.MiddleCenter, C.Hex("#5E2D00"), 3.4f, 2.4f);
            UI.Place(amtTxt.rectTransform, new Vector2(0.5f, 0.39f), Vector2.zero, new Vector2(300f, 64f));

            if (Save.D.rm)
            {
                scrim.color = new Color(0.03f, 0.06f, 0.16f, 0.72f);
                rays.color = new Color(1f, 0.90f, 0.42f, 0.85f);
                if (got.booster != null) giftBox.sprite = UI.S(heroIcon);
                if (targetWalletTxt != null) targetWalletTxt.text = finalCoins.ToString("N0");
                float rmT = 0f;
                while (modal != null && !skip && rmT < 0.85f) { rmT += Time.unscaledDeltaTime; yield return null; }
                if (modal != null) Destroy(modal.gameObject);
                yield break;
            }

            giftBox.rectTransform.localScale = Vector3.zero;
            amtTxt.rectTransform.localScale = Vector3.zero;

            // 1) Box pops to center + bursts open (0.24 s)
            float t1 = 0f;
            while (modal != null && !skip && t1 < 0.24f)
            {
                float x = Mathf.Clamp01(t1 / 0.24f);
                scrim.color = new Color(0.03f, 0.06f, 0.16f, 0.72f * UI.OutCubic(x));
                rays.color = new Color(1f, 0.90f, 0.42f, 0.90f * x);
                float sc = Motion.OutBack(x);
                giftBox.rectTransform.localScale = Vector3.one * sc;
                giftBox.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(x * Mathf.PI * 3f) * 8f * (1f - x));
                t1 += Time.unscaledDeltaTime;
                yield return null;
            }

            if (modal != null && !skip)
            {
                // Pop open: swap to booster icon if Day 7 booster, burst 6 sparkles, punch "+N" headline!
                if (got.booster != null) giftBox.sprite = UI.S(heroIcon);
                UI.Bump(giftBox.rectTransform, 1.24f, 0.20f);
                for (int i = 0; i < 6; i++)
                {
                    var sp = UI.Img("gsp" + i, col, "fx-sparkle-4pt", i % 2 == 0 ? C.Hex("#FFE44D") : Color.white);
                    sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                    UI.Place(sp.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(20f, 20f));
                    float ang = i * (Mathf.PI * 2f / 6f) + 0.2f;
                    var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(68f, 108f);
                    var srt = sp.rectTransform;
                    UI.Run(UI.Tween(0.45f, u =>
                    {
                        if (srt == null || sp == null) return;
                        srt.anchoredPosition = dir * UI.OutCubic(u);
                        srt.localScale = Vector3.one * Mathf.Sin(u * Mathf.PI);
                        sp.color = new Color(sp.color.r, sp.color.g, sp.color.b, 1f - u);
                    }));
                    Destroy(sp.gameObject, 0.48f);
                }
                UI.Run(UI.Tween(0.22f, u => { if (amtTxt != null) amtTxt.rectTransform.localScale = Vector3.one * Motion.OutBack(u); }));

                // Fly 7 coins to wallet (pure visual counter; Save.D.coins is untouched!)
                if (got.coins > 0 && targetWalletRt != null)
                {
                    Canvas.ForceUpdateCanvases();
                    var w0 = giftBox.rectTransform.TransformPoint(giftBox.rectTransform.rect.center);
                    var w1 = targetWalletRt.TransformPoint(targetWalletRt.rect.center);
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(modal, RectTransformUtility.WorldToScreenPoint(null, w0), null, out var p0);
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(modal, RectTransformUtility.WorldToScreenPoint(null, w1), null, out var p1);
                    const int coinCount = 7;
                    int landed = 0, paid = 0;
                    for (int ci = 0; ci < coinCount; ci++)
                    {
                        if (modal == null || skip) break;
                        var cImg = UI.Img("dgCoin" + ci, modal, "ic-coin-gold");
                        cImg.type = UnityEngine.UI.Image.Type.Simple; cImg.preserveAspect = true; cImg.raycastTarget = false;
                        cImg.rectTransform.sizeDelta = new Vector2(26f, 26f);
                        var start = p0 + new Vector2(UnityEngine.Random.Range(-22f, 22f), UnityEngine.Random.Range(-14f, 14f));
                        var mid = (start + p1) * 0.5f + new Vector2(UnityEngine.Random.Range(-48f, 48f), UnityEngine.Random.Range(34f, 70f));
                        var crt = cImg.rectTransform;
                        UI.Run(UI.Tween(0.36f, u =>
                        {
                            if (skip || crt == null) return;   // U-149: after a tap the wallet already shows the save; a coin landing in the same frame must not write its older number over it
                            float inv = 1f - u;
                            crt.anchoredPosition = inv * inv * start + 2f * inv * u * mid + u * u * p1;
                            crt.localScale = Vector3.one * Mathf.Lerp(1.05f, 0.68f, u);
                            if (u >= 0.999f)
                            {
                                landed++;
                                int tgt = landed >= coinCount ? got.coins : Mathf.RoundToInt(got.coins * (float)landed / coinCount);
                                int step = tgt - paid; paid = tgt;
                                if (step > 0)
                                {
                                    shownCoins = Mathf.Min(finalCoins, shownCoins + step);
                                    if (targetWalletTxt != null) targetWalletTxt.text = shownCoins.ToString("N0");
                                }
                                if (targetWalletRt != null) UI.Bump(targetWalletRt, 1.12f, 0.12f);
                                if (AudioMan.I != null) AudioMan.I.Sfx("coin");
                            }
                        }));
                        Destroy(cImg.gameObject, 0.40f);
                        float dt = 0f;
                        while (dt < 0.042f && !skip) { dt += Time.unscaledDeltaTime; yield return null; }
                    }
                }

                // Hold briefly so total ceremony stays <= 1.2 s (tap skips anytime!)
                float hold = 0f;
                while (modal != null && !skip && hold < 0.54f) { hold += Time.unscaledDeltaTime; yield return null; }
            }

            // Always snap wallet display to exact Save.D.coins before closing
            if (targetWalletTxt != null) targetWalletTxt.text = Save.D.coins.ToString("N0");
            if (modal != null)
            {
                if (!skip)
                {
                    yield return UI.Tween(0.14f, x =>
                    {
                        if (scrim != null) scrim.color = new Color(0.03f, 0.06f, 0.16f, 0.72f * (1f - x));
                        if (col != null) col.localScale = Vector3.one * Mathf.Lerp(1f, 0.90f, x);
                    });
                }
                if (modal != null) Destroy(modal.gameObject);
            }
        }

        // U-285 Shared K1 3-tab bottom navigation dock (120*ks + iOS Home Indicator safe clearance, raised 160x158 gold-rimmed active pod, 45-deg diagonal stripes)
        void TabBar(RectTransform parent, int active)
        {
            float ks = HomeK1Scale(out _);
            float barH = 120f * ks;
            var bar = UI.Img("tabbar", parent, "ui-k-tabbar-bg");
            Overlays.ApplyK1Slice(bar, ks);
            bar.rectTransform.anchorMin = new Vector2(0, 0);
            bar.rectTransform.anchorMax = new Vector2(1, 0);
            bar.rectTransform.pivot = new Vector2(0.5f, 0);
            bar.rectTransform.anchoredPosition = Vector2.zero;
            bar.rectTransform.sizeDelta = new Vector2(0, barH);

            // 45-deg diagonal stripe overlay below the top gold rim
            var stripeNode = UI.Node("stripes", bar.transform);
            UI.Stretch(stripeNode, 0f, 0f, 0f, 13f * ks);
            var stripeRaw = stripeNode.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            stripeRaw.raycastTarget = false;
            var stripeTex = Resources.Load<Texture2D>("UI/ui-k-skyline-tile");
            if (stripeTex != null) stripeRaw.texture = stripeTex;
            var tiler = stripeNode.gameObject.AddComponent<K1SkylineTiler>();
            tiler.tileW = 56f * ks;
            tiler.tileH = 56f * ks;
            tiler.RefreshNow();

            var inner = UI.Node("inner", bar.transform);
            UI.Stretch(inner);
            var tabFit = bar.gameObject.AddComponent<TabBarSafeFitter>();
            tabFit.inner = inner;
            tabFit.baseHeight = barH;
            tabFit.maxWidth = UI.MaxContentWidth;
            tabFit.ApplyNow();

            string[] icons = { "ic-shop-stall", "ic-home-v3", "tab-map" };
            string[] names = { "Shop", "Home", "Map" };
            float[] inactIconSizes = { 74f, 76f, 78f };
            float w = 1f / 3f;
            RectTransform activeCellRt = null;

            for (int i = 0; i < 3; i++)
            {
                int k = i;
                bool isAct = i == active;
                var cell = UI.Node("tab" + i, inner);
                cell.anchorMin = new Vector2(i * w, 0);
                cell.anchorMax = new Vector2((i + 1) * w, 1);
                cell.offsetMin = Vector2.zero;
                cell.offsetMax = new Vector2(0f, isAct ? 30f * ks : 0f);
                if (isAct) activeCellRt = cell;

                if (isAct)
                {
                    var on = UI.Img("on", cell, "ui-k-tab-active");
                    on.raycastTarget = false;
                    Overlays.ApplyK1Slice(on, ks);
                    float botExt = Mathf.Max(10f * ks, UI.BotSafeCss + 6f);
                    UI.Place(on.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -botExt), new Vector2(170f * ks, 158f * ks + botExt), new Vector2(0.5f, 0f));
                }

                var hit = cell.gameObject.AddComponent<UnityEngine.UI.Image>();
                hit.color = new Color(0, 0, 0, 0);
                var btn = cell.gameObject.AddComponent<UnityEngine.UI.Button>();
                btn.navigation = new Navigation { mode = Navigation.Mode.None };
                btn.onClick.AddListener(() =>
                {
                    AudioMan.I.Sfx("tap");
                    Services.Haptics.Play("ui_tap");
                    if (k == 0) ShowShop();
                    else if (k == 1) ShowHome();
                    else ShowMap();
                });

                var ic = UI.Img("ic", cell, icons[i]);
                ic.type = UnityEngine.UI.Image.Type.Simple;
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                float icSz = (isAct ? 102f : inactIconSizes[i]) * ks;
                float icBot = (isAct ? 50f : 44f) * ks;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, icBot), new Vector2(icSz, icSz), new Vector2(0.5f, 0f));
                var icSh = ic.gameObject.AddComponent<Shadow>();
                icSh.effectColor = new Color(0f, 0f, 0f, 0.38f);
                icSh.effectDistance = new Vector2(0f, -(isAct ? 5f : 4f) * ks);

                int tFs = Mathf.Max(16, Mathf.RoundToInt((isAct ? 25f : 20f) * ks));
                Color tabOl = isAct ? C.Hex("#0A2358") : C.Hex("#071C4C");
                var t = UI.CardTxt("t", cell, names[i], tFs, Color.white, TextAnchor.MiddleCenter, tabOl, (isAct ? 4.0f : 3.4f) * ks, 1.8f * ks);
                t.raycastTarget = false;
                UI.Place(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 16f * ks), new Vector2(130f * ks, 30f * ks), new Vector2(0.5f, 0f));
            }
            if (activeCellRt != null) activeCellRt.SetAsLastSibling();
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

            // S-curve asphalt road centerline coordinates inside the safe nodesLayer (U-249(4): bottom margin 188 pt clears CTA top 180 pt on every aspect ratio)
            Vector2[] roadPts =
            {
                new Vector2(-0.18f, 0.135f), // 0: Lower-left beach road (node + label cleanly above CTA button!)
                new Vector2( 0.21f, 0.250f), // 1: Lower-right bend near Red Barn
                new Vector2(-0.19f, 0.380f), // 2: Mid-left bend by Windmills
                new Vector2( 0.16f, 0.510f), // 3: Center-right Stone Bridge & Lighthouse curve
                new Vector2(-0.22f, 0.640f), // 4: Upper-left S-curve
                new Vector2( 0.23f, 0.770f), // 5: Upper-right coastal cliff curve
                new Vector2(-0.04f, 0.900f), // 6: Top-center harbor avenue (cleanly below CITY MAP ribbon!)
            };

            var nodesLayer = UI.Node("nodes", col);
            UI.Stretch(nodesLayer, 0f, 208f, 0f, 92f);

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
                    var tierTxt = UI.Txt("t", tierTag.transform, isBoss ? "Boss" : "Hard", 10, Color.white, true, TextAnchor.MiddleCenter, isBoss ? C.BossOl : C.HardOl, 1.8f);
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
                UI.Place((RectTransform)prevBtn.transform, new Vector2(0, 0), new Vector2(16, 148), new Vector2(44, 44), new Vector2(0, 0));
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
            backBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); mapChapterOffset = 0; ShowHome(); });
            var backIc = UI.Img("ic", backBg.transform, "ui-ic-white-back");
            backIc.type = UnityEngine.UI.Image.Type.Simple; backIc.preserveAspect = true; backIc.raycastTarget = false;
            UI.Stretch(backIc.rectTransform, 10f, 10f, 12f, 10f);

            Ribbon(top, "City Map", new Vector2(-24f, 2f), 168f, 60f);

            mapCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-12, 0), out _, showPlus: false, onPlus: null);

            // ---------------- FLOATING BOTTOM CTA: Optically centered [Play ▶] + "LEVEL N" floating cleanly above 3-Tab Dock! ----------------
            // U-250(1) / U-251(1): past last level, flat status label gives a gentle 1-beat bounce with no duplicate "More levels soon" toast
            int nx = Mathf.Max(0, Save.D.level);
            bool mapPast = PastLast;
            var nxInfo = App.I.Info(nx);
            bool nxBoss = !mapPast && nxInfo != null && nxInfo.boss;
            bool nxHard = !mapPast && nxInfo != null && nxInfo.hard && !nxBoss;
            UnityEngine.UI.Button play = null;
            play = UI.Btn("play", col, mapPast ? "ui-pill-soon-flat" : nxBoss ? "btn-boss" : nxHard ? "btn-hard" : "ui-btn-play-green", null, 0, () =>
            {
                if (mapPast) { Services.Haptics.Play("play_tap"); BumpSoonLabel(play != null ? (RectTransform)play.transform : null); return; }
                App.I.PlayLevel(nx);
            });
            mapSoonRt = mapPast ? (RectTransform)play.transform : null;
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, mapPast ? 136f : 126f), mapPast ? new Vector2(220f, 46f) : new Vector2(246f, 74f), new Vector2(0.5f, 0));
            if (mapPast)
            {
                var mpSpring = play.GetComponent<UIPressSpring>();
                if (mpSpring != null) mpSpring.enabled = false;
                play.transition = Selectable.Transition.None;
                UI.FitSlice(play.targetGraphic as UnityEngine.UI.Image);
            }
            var ph2 = UI.Node("h", play.transform); UI.Stretch(ph2, mapPast ? 14f : 16f, mapPast ? 6f : 12f, mapPast ? 14f : 16f, mapPast ? 6f : 8f);
            var pl2 = ph2.gameObject.AddComponent<HorizontalLayoutGroup>();
            pl2.spacing = 8f; pl2.childAlignment = TextAnchor.MiddleCenter;
            pl2.childControlWidth = true; pl2.childControlHeight = false; pl2.childForceExpandWidth = false; pl2.childForceExpandHeight = false;
            if (!mapPast)
            {
                var pTri = UI.Img("tri", ph2, "ui-ic-white-playtri"); pTri.type = UnityEngine.UI.Image.Type.Simple; pTri.preserveAspect = true; pTri.raycastTarget = false;
                var pTriLe = pTri.gameObject.AddComponent<LayoutElement>(); pTriLe.preferredWidth = 22f; pTriLe.preferredHeight = 24f;
            }
            var playT = UI.Txt("t", ph2, mapPast ? "New Levels Soon" : "Level " + (nx + 1), mapPast ? 17 : 30, mapPast ? C.Hex("#DCE8F8") : Color.white, true, TextAnchor.MiddleCenter,
                mapPast ? (Color?)null : nxBoss ? C.BossOl : nxHard ? C.HardOl : C.Hex("#135E24"), mapPast ? 0f : 3.6f);
            playT.font = UI.bodyBold;
            playT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            playT.rectTransform.sizeDelta = new Vector2(140, 40);

            // Consistent 3-tab bottom navigation dock (MAP active!) matching Home & Shop IA 100%!
            TabBar(map, 2);
        }

        // Tall, wide curved ribbon so single-line titles ALWAYS fit inside the ribbon folds (U-77e, U-239(2) custom offer ribbon tint/sprite)
        public static RectTransform Ribbon(Transform parent, string title, Vector2 pos, float w, float h = 68f, bool hard = false, string spriteOverride = null, Color? outlineOverride = null)
        {
            string sprName = !string.IsNullOrEmpty(spriteOverride) ? spriteOverride : (hard ? "ribbon-hard" : "ui-ribbon-wide");
            var r = UI.Img("ribbon", parent, sprName);
            r.type = UnityEngine.UI.Image.Type.Simple;
            r.preserveAspect = false;
            UI.Place(r.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(w, h));
            int maxSz = Mathf.RoundToInt(Mathf.Clamp(h * 0.40f, 20f, 28f));
            const int minSz = 14;
            var t = UI.Txt("t", r.transform, title, maxSz, Color.white, true, TextAnchor.MiddleCenter, outlineOverride ?? C.Hex("#6E2D04"), 3.4f);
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
            vlg.padding = new RectOffset(22, 22, 54, 14);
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
            var rib = Ribbon(panel.transform, "Settings", Vector2.zero, 222f, 66f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 4f);

            var closeBg = UI.Img("closeX", panel.transform, "ui-btn-close-red");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(12, 12), new Vector2(44, 44), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh(); });
            var closeIc = UI.Img("ic", closeBg.transform, "ui-ic-white-x");
            closeIc.type = UnityEngine.UI.Image.Type.Simple; closeIc.preserveAspect = true; closeIc.raycastTarget = false;
            UI.Stretch(closeIc.rectTransform, 10f, 10f, 10f, 10f);

            // U-293: saved at once (was only on close: a kill with Settings open lost it)
            ToggleRowLayout(panel.transform, "Sound", () => !Save.D.mute, v => { Save.D.mute = !v; Save.Write(); }, "ui-ic-white-sound");
            ToggleRowLayout(panel.transform, "Music", () => Save.D.music, v => { Save.D.music = v; Save.Write(); }, "ui-ic-white-music");
            if (Application.isMobilePlatform)
                ToggleRowLayout(panel.transform, "Vibration", () => Save.D.vib, v => { Save.D.vib = v; if (v) Services.Haptics.Play("toggle_on"); else Services.Haptics.Cancel(null); }, "ui-ic-white-motion");   // U-109
            // U-240(2): no "Confirm Boosters" row — nothing ever read Save.D.bconf (the field stays so old saves load)
            ToggleRowLayout(panel.transform, "Reduce Motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, "ui-ic-white-motion");

            // Primary glossy DONE button cleanly positioned first with +3px optical label lift!
            var spTop = UI.Node("spTop", panel.transform);
            spTop.gameObject.AddComponent<LayoutElement>().preferredHeight = 6f;

            var doneWrap = UI.Node("doneWrap", panel.transform);
            doneWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 62f;
            var done = UI.Btn("done", doneWrap, "ui-btn-green-rect", "Done", 24, () =>
            {
                Destroy(settings.gameObject); settings = null; Save.Write(); onClose?.Invoke(); Refresh();
            }, Color.white, C.Hex("#135E24"));
            var doneTxt = done.GetComponentInChildren<UnityEngine.UI.Text>();
            if (doneTxt != null) { doneTxt.font = UI.bodyBold; UI.Stretch(doneTxt.rectTransform, 10f, 10f, 10f, 4f); }
            UI.Place((RectTransform)done.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(214, 58));

            var div = UI.Rect("div", panel.transform, new Color(0.75f, 0.78f, 0.85f, 0.55f));
            div.gameObject.AddComponent<LayoutElement>().preferredHeight = 1.5f;

            // U-228 (Apple 3.1.1): Restore Purchases in Settings too, wherever a store can answer it
            if (Store.CanRestore)
            {
                var restWrap = UI.Node("restoreWrap", panel.transform);
                restWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
                var rest = UI.Btn("restorePurchases", restWrap, "ui-pill-ice", "Restore Purchases", 14, () => { AudioMan.I.Sfx("tap"); Store.Restore(); }, C.Ink, Color.clear);
                if (rest.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text restT) restT.font = UI.bodyBold;
                UI.Place((RectTransform)rest.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 44));   // U-230: Apple HIG >= 44 pt
            }

            // U-229 (App Store 1.0): Privacy Policy / Support links; placed above Reset Progress so Reset sits separated at the bottom
            bool hasPrivacy = !string.IsNullOrEmpty(PrivacyPolicyUrl), hasSupport = !string.IsNullOrEmpty(SupportUrl);
            if (hasPrivacy || hasSupport)
            {
                var linkWrap = UI.Node("linksWrap", panel.transform);
                linkWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
                bool both = hasPrivacy && hasSupport;
                if (hasPrivacy)
                {
                    var pb = UI.Btn("privacyPolicy", linkWrap, "ui-pill-ice", "Privacy Policy", 13, () => Application.OpenURL(PrivacyPolicyUrl), C.Ink, Color.clear);
                    var pt = pb.GetComponentInChildren<UnityEngine.UI.Text>(); if (pt != null) pt.font = UI.bodyBold;
                    UI.Place((RectTransform)pb.transform, new Vector2(0.5f, 0.5f), new Vector2(both ? -61f : 0f, 0f), new Vector2(both ? 114f : 236f, 44f));
                }
                if (hasSupport)
                {
                    var sb = UI.Btn("support", linkWrap, "ui-pill-ice", "Support", 13, () => Application.OpenURL(SupportUrl), C.Ink, Color.clear);
                    var st = sb.GetComponentInChildren<UnityEngine.UI.Text>(); if (st != null) st.font = UI.bodyBold;
                    UI.Place((RectTransform)sb.transform, new Vector2(0.5f, 0.5f), new Vector2(both ? 61f : 0f, 0f), new Vector2(both ? 114f : 236f, 44f));
                }
            }

            // U-234(2): subtle bottom text link for Reset Progress (no red frame, below Privacy/Support, separated from Restore, >= 44 pt hit target)
            var restartWrap = UI.Node("restartWrap", panel.transform);
            restartWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
            var restart = UI.Btn("restartAll", restartWrap, null, "Reset Progress", 13, () => ConfirmRestart(panel.transform), C.Hex("#9B4745"), Color.clear);
            if (restart.targetGraphic is UnityEngine.UI.Image rBg) rBg.color = Color.clear;
            if (restart.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text rt)
            {
                rt.font = UI.body; rt.fontStyle = FontStyle.Normal;
                UI.Stretch(rt.rectTransform, 8f, 2f, 8f, 2f);
            }
            UI.Place((RectTransform)restart.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, 44));
        }

        // U-229: URLs chốt bởi Khai 29/12; "" = the button is hidden (Settings)
        public const string PrivacyPolicyUrl = "https://floormen.tech/cityblast/privacy";
        public const string SupportUrl = "https://floormen.tech/cityblast/support";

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
                AudioMan.I.Sfx("tap"); Services.Haptics.Play("ui_tap");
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
            // U-234(2): warn explicitly that purchased coins and boosters are lost and can't be restored
            var p = UI.Panel("p", r, "ui-panel-clean", new Vector2(320, 276), 1.0f, out var inner, 24f, 22f, 20f);
            var t1 = UI.Txt("t1", inner, "Reset All Progress?", 22, C.Ink, true, TextAnchor.MiddleCenter);
            t1.font = UI.bodyBold;
            UI.Place(t1.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(272, 34), new Vector2(0.5f, 1));
            var t2 = UI.Txt("t2", inner, "Levels, Coins, and Boosters will reset.", 14, C.Body, false, TextAnchor.MiddleCenter);
            t2.horizontalOverflow = HorizontalWrapMode.Wrap;
            UI.Place(t2.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -46), new Vector2(270, 34), new Vector2(0.5f, 1));
            var t3 = UI.Txt("t3", inner, "Purchased coins and boosters will be lost and can't be restored.", 13, C.Hex("#A82A26"), true, TextAnchor.MiddleCenter);
            t3.font = UI.bodyBold; t3.horizontalOverflow = HorizontalWrapMode.Wrap; t3.lineSpacing = 1.08f;
            UI.Place(t3.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -84), new Vector2(270, 56), new Vector2(0.5f, 1));

            // Fixed UX hazard: CANCEL = neutral ice-blue, destructive RESTART = CRIMSON RED!
            var cancel = UI.Btn("cancel", inner, "ui-pill-ice", "Cancel", 18, () => Destroy(r.gameObject), C.Ink, Color.clear);
            if (cancel.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct2) ct2.font = UI.bodyBold;
            UI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(-68, 6), new Vector2(124, 52), new Vector2(0.5f, 0));
            var ok = UI.Btn("restart", inner, "ui-btn-red-rect", "Reset", 18, () => { Save.Restart(); Destroy(settings.gameObject); settings = null; ShowHome(); }, Color.white, C.Hex("#6B0E0A"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okT) { okT.font = UI.bodyBold; UI.Stretch(okT.rectTransform, 6f, 8f, 6f, 4f); }
            UI.Place((RectTransform)ok.transform, new Vector2(0.5f, 0), new Vector2(68, 6), new Vector2(124, 52), new Vector2(0.5f, 0));
        }

        // ---------------------------------------------------------------- Shop (U-102 Step 5: Unity IAP Catalog + Special Offers + Bundles + Boosters + 2x3 Coin Packs + Restore!)
        public void ShowShop() { ShowShop(null); }

        public void ShowShop(string focusCardName)
        {
            bool shopWasOpen = shop != null && shop.gameObject.activeSelf;
            string prevShownOffer = shopWasOpen ? shopShownOfferId : null;
            HideAll();
            shopShownOfferId = prevShownOffer;
            if (iapModal != null) { iapModal.name = "_oldIap"; iapModal.gameObject.SetActive(false); Destroy(iapModal.gameObject); iapModal = null; }
            if (shop != null) { shop.name = "_oldShop"; shop.gameObject.SetActive(false); Destroy(shop.gameObject); }
            starterTimerTxt = null;

            shop = UI.Full("shop", UI.root);
            var bg = UI.Img("bg", shop, "ui-shop-bg");
            bg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Stretch(bg.rectTransform);
            var col = UI.SafeColumn("col", shop, UI.MaxContentWidth);

            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -26); top.sizeDelta = new Vector2(0, 70);
            // U-144(2): Shift & slim SHOP ribbon left so its tail never touches the wallet coin pill
            Ribbon(top, "Shop", new Vector2(-46f, 2f), 148f, 60f);
            shopCoins = BuildCleanCoinPill(top, new Vector2(1, 0.5f), new Vector2(-12, 0), out shopCoinPill, showPlus: false, onPlus: null);

            var listHost = UI.Node("listHost", col);
            // U-227 / U-285: Clear shared K1 TabBar top edge cleanly on all aspect ratios
            UI.Stretch(listHost, 0, 110, 0, 102);
            var shopScroll = UI.ScrollList("scroll", listHost, out var content, 12f, new RectOffset(14, 14, 12, 36));
            AddScrollEdgeFade(listHost, topEdge: true, 16f, C.Hex("#6AC5FA"));

            // -------- SECTION 1: DAILY & SPECIAL OFFERS --------
            ShopSectionHeader(content, "Special Offers");

            // 1a) DAILY FREE GIFT (retention anchor)
            var dailyCard = UI.Img("dailyDeal", content, "ui-card-shop-gold");
            dailyCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 94f;
            var din = UI.Node("inner", dailyCard.transform); UI.Stretch(din, 14f, 12f, 14f, 12f);
            var dicTile = UI.Img("dicTile", din, "ui-tile-gold");
            UI.Place(dicTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(66, 66), new Vector2(0, 0.5f));
            var dic = UI.Img("ic", dicTile.transform, "ic-daily"); dic.type = UnityEngine.UI.Image.Type.Simple; dic.preserveAspect = true; dic.raycastTarget = false;
            UI.Stretch(dic.rectTransform, 6f, 6f, 6f, 6f);
            var dInfo = UI.Node("dInfo", din); UI.Stretch(dInfo, 76f, 10f, 110f, 10f);
            var dVlg = dInfo.gameObject.AddComponent<VerticalLayoutGroup>();
            dVlg.spacing = 4f; dVlg.childAlignment = TextAnchor.MiddleLeft;
            dVlg.childControlWidth = true; dVlg.childControlHeight = true; dVlg.childForceExpandWidth = true; dVlg.childForceExpandHeight = false;
            GameClock.Read();
            int nextDailyStep = DailyGift7.NextStep(Save.D.shop.gift);
            var dailyPreview = DailyGift7.Preview(nextDailyStep, PickDailyBooster());
            var dtx = UI.Txt("tx", dInfo, "Daily Gift · Day " + nextDailyStep + "/7", 16, C.Ink, true, TextAnchor.MiddleLeft); dtx.font = UI.bodyBold; dtx.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
            var dsub = UI.Txt("sub", dInfo, DailyRewardLabel(dailyPreview) + " today!", 13, C.Hex("#A85504"), true, TextAnchor.MiddleLeft); dsub.font = UI.bodyBold; dsub.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
            bool claimed = !DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);
            var dbt = UI.Btn("claim", din, claimed ? "ui-btn-red-dim" : "ui-btn-green-rect", null, 0, () => { OnDailyTap(); });
            UI.Place((RectTransform)dbt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 48), new Vector2(1, 0.5f));
            var dbtTxt = UI.Txt("t", dbt.transform, claimed ? "Claimed" : "Free", 18, Color.white, true, TextAnchor.MiddleCenter, claimed ? C.Hex("#242E40") : C.Hex("#135E24"), 2.4f);
            dbtTxt.font = UI.bodyBold; UI.Stretch(dbtTxt.rectTransform, 6f, 7f, 6f, 4f);

            int unlockedBoosterCount = 0;
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) unlockedBoosterCount++;
            if (!shopWasOpen && Services.Analytics != null) Services.Analytics.Event("shop_view", new Dictionary<string, object> { { "level", Save.D.level + 1 }, { "coins", Save.D.coins }, { "boosters_open", unlockedBoosterCount } });

            // 1b) ACTIVE TIMED OFFER (U-132: Starter after L9, Builder Offer after L20, Master Offer after L30 — 48 h real timer)
            var shopOffer = OfferTiming.Open(ref Save.D.shop.offer, OfferNow(false));
            Save.Write();
            if (shopOffer.kind == OfferKind.Timed && shopOffer.secsLeft > 0 && Store.Sellable(shopOffer.id))   // U-228
            {
                var od = Iap.Get(shopOffer.id);
                if (od != null)
                {
                    if (shopShownOfferId != od.id)
                    {
                        shopShownOfferId = od.id;
                        if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", od.id }, { "trigger", "shop" }, { "level", Save.D.level + 1 }, { "secs_left", shopOffer.secsLeft } });
                    }
                    shopOfferSecs = shopOffer.secsLeft; shopOfferRefT = Time.realtimeSinceStartup;
                    string stSummary = PackItemsLine(od);
                    var stCard = UI.Img("iap_" + od.id, content, "ui-card-shop-gold");
                    // U-144(1) / U-234(1): Taller Starter card + 2-3 line item list height so ENDS timer pill has clean clearance
                    stCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 136f;
                    var stIn = UI.Node("inner", stCard.transform); UI.Stretch(stIn, 14f, 12f, 14f, 12f);

                    var stTile = UI.Img("tile", stIn, "ui-tile-gold");
                    UI.Place(stTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(74, 74), new Vector2(0, 0.5f));
                    var stHero = UI.Img("hero", stTile.transform, OfferHeroSprite(od.id)); stHero.type = UnityEngine.UI.Image.Type.Simple; stHero.preserveAspect = true; stHero.raycastTarget = false;
                    UI.Stretch(stHero.rectTransform, 3f, 3f, 3f, 3f);
                    var stFloat = stHero.gameObject.AddComponent<UIIdleFloat>(); stFloat.amplitude = 2.4f; stFloat.period = 2.8f;

                    var stInfo = UI.Node("info", stIn); UI.Stretch(stInfo, 84f, 2f, 112f, 2f);
                    var stV = stInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                    stV.spacing = 4f; stV.childAlignment = TextAnchor.MiddleLeft;
                    stV.childControlWidth = true; stV.childControlHeight = true; stV.childForceExpandWidth = true; stV.childForceExpandHeight = false;
                    var stTitle = UI.Txt("nm", stInfo, od.name, 16, C.Ink, true, TextAnchor.MiddleLeft); stTitle.font = UI.bodyBold; stTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                    var stDesc = UI.Txt("ln", stInfo, stSummary, 12, C.Hex("#7D4204"), true, TextAnchor.UpperLeft); stDesc.font = UI.bodyBold; stDesc.horizontalOverflow = HorizontalWrapMode.Wrap; stDesc.lineSpacing = 1.05f;
                    stDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
                    var stGap = UI.Node("gap", stInfo); stGap.gameObject.AddComponent<LayoutElement>().preferredHeight = 6f;
                    var stTimerPill = UI.Img("timerPill", stInfo, "ui-pill-dark-trans");
                    var stTpLe = stTimerPill.gameObject.AddComponent<LayoutElement>(); stTpLe.preferredHeight = 20f; stTpLe.preferredWidth = 112f;
                    starterTimerTxt = UI.Txt("tm", stTimerPill.transform, "Ends " + FormatCountdown(shopOfferSecs), 11, C.Gold, true, TextAnchor.MiddleCenter);
                    starterTimerTxt.font = UI.bodyBold; UI.Stretch(starterTimerTxt.rectTransform, 6f, 1f, 6f, 1f);

                    ShopBadge(stCard.transform, "Limited " + od.hours + "h");
                    ShopPriceButton(stIn, "buy_" + od.id, Store.Price(od.id), "ui-btn-green-rect", C.Hex("#135E24"), () => RequestIapPurchase(od.id, od.name, stSummary));
                    var stBuyTr = stIn.Find("buy_" + od.id);
                    if (stBuyTr != null) UISheenSweep.Attach(stBuyTr, 4f, 28f, 86f);
                }
            }

            // 1c) REMOVE ADS ($7.99 Non-Consumable); U-228: only with ads to remove and a store that sells it (or already owned)
            if (Save.D.shop.noAds || Store.NoAdsForSale)
            {
                bool ownedNoAds = Save.D.shop.noAds;
                var naCard = UI.Img("iap_noads", content, "ui-card-shop");
                naCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 96f;
                var naIn = UI.Node("inner", naCard.transform); UI.Stretch(naIn, 14f, 12f, 14f, 12f);

                var naTile = UI.Img("tile", naIn, "ui-sq-blue");
                UI.Place(naTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(66, 66), new Vector2(0, 0.5f));
                // U-144(6): Remove Ads uses crossed-out video screen icon (shield is reserved exclusively for protected blue buildings)
                var naIc = UI.Img("ic", naTile.transform, "ui-ic-no-ads"); naIc.type = UnityEngine.UI.Image.Type.Simple; naIc.preserveAspect = true; naIc.raycastTarget = false;
                UI.Stretch(naIc.rectTransform, 10f, 10f, 10f, 10f);

                var naInfo = UI.Node("info", naIn); UI.Stretch(naInfo, 76f, 8f, 112f, 8f);
                var naV = naInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                naV.spacing = 4f; naV.childAlignment = TextAnchor.MiddleLeft;
                naV.childControlWidth = true; naV.childControlHeight = true; naV.childForceExpandWidth = true; naV.childForceExpandHeight = false;
                var naTitle = UI.Txt("nm", naInfo, "Remove Ads", 16, C.Ink, true, TextAnchor.MiddleLeft); naTitle.font = UI.bodyBold; naTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                var naDesc = UI.Txt("ln", naInfo, ownedNoAds ? "Active" : "No pop-up ads forever", 12, C.Body, false, TextAnchor.MiddleLeft); naDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

                if (ownedNoAds)
                {
                    var own = UI.Img("owned", naIn, "ui-pill-ice");
                    UI.Place(own.rectTransform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 44), new Vector2(1, 0.5f));
                    var owt = UI.Txt("t", own.transform, "Owned", 16, C.Hex("#135E24"), true, TextAnchor.MiddleCenter); owt.font = UI.bodyBold; UI.Stretch(owt.rectTransform);
                }
                else
                {
                    ShopPriceButton(naIn, "buyNoAds", Store.Price(Iap.NoAds.id), "ui-btn-green-rect", C.Hex("#135E24"), () => RequestIapPurchase(Iap.NoAds.id, "Remove Ads", "Removes all automatic interstitial ads forever (Non-Consumable)."));
                }
            }

            // 1d) PIGGY BANK ($2.99, U-146 — passive coin savings from cleared levels, no fake discount); U-228: only if sellable
            if (Store.Sellable(Iap.Piggy.id))
            {
                int piggy = SyncPiggyBank();
                bool canBreak = piggy >= Economy.PiggyMin;
                var pgCard = UI.Img("iap_piggy", content, "ui-card-shop-gold");
                pgCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 114f;
                var pgIn = UI.Node("inner", pgCard.transform); UI.Stretch(pgIn, 14f, 10f, 14f, 10f);

                var pgTile = UI.Img("tile", pgIn, "ui-tile-gold");
                UI.Place(pgTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(66, 66), new Vector2(0, 0.5f));
                // U-156(5): Dedicated Piggy Bank icon instead of reusing coin-stack art
                var pgIc = UI.Img("ic", pgTile.transform, "ic-piggy"); pgIc.type = UnityEngine.UI.Image.Type.Simple; pgIc.preserveAspect = true; pgIc.raycastTarget = false;
                UI.Stretch(pgIc.rectTransform, 4f, 4f, 4f, 4f);

                var pgInfo = UI.Node("info", pgIn); UI.Stretch(pgInfo, 76f, 4f, 112f, 4f);
                var pgV = pgInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                pgV.spacing = 2f; pgV.childAlignment = TextAnchor.MiddleLeft;
                pgV.childControlWidth = true; pgV.childControlHeight = true; pgV.childForceExpandWidth = true; pgV.childForceExpandHeight = false;
                var pgTitle = UI.Txt("nm", pgInfo, "Piggy Bank", 16, C.Ink, true, TextAnchor.MiddleLeft); pgTitle.font = UI.bodyBold; pgTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                // U-144(5): State exact coins received on break ("Break it: get 2,850 coins"); FULL! only at 5,000
                string pgLine = canBreak ? ("Break it: get " + piggy.ToString("N0") + " coins") : (piggy.ToString("N0") + " / " + Economy.PiggyCap.ToString("N0") + " Coins saved");
                var pgSub = UI.Txt("sub", pgInfo, pgLine, 12, C.Hex("#7D4204"), true, TextAnchor.MiddleLeft); pgSub.font = UI.bodyBold; pgSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

                // U-181(1) / U-191 / U-227 (UX v13 #4): "2,850 / 5,000" above the bar, white 30% tick inside the bar, and crisp "Min 1,500" label directly under the tick
                var pgBarWrap = UI.Node("barWrap", pgInfo);
                pgBarWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;

                var pgBarTxt = UI.Txt("barTxt", pgBarWrap, piggy.ToString("N0") + " / " + Economy.PiggyCap.ToString("N0"), 11, C.Ink, true, TextAnchor.MiddleCenter);
                pgBarTxt.font = UI.bodyBold;
                pgBarTxt.raycastTarget = false;
                pgBarTxt.resizeTextForBestFit = true; pgBarTxt.resizeTextMinSize = 9; pgBarTxt.resizeTextMaxSize = 11;
                var pgBtR = pgBarTxt.rectTransform;
                pgBtR.anchorMin = new Vector2(0f, 0.64f); pgBtR.anchorMax = new Vector2(1f, 1f);
                pgBtR.offsetMin = new Vector2(2f, 0f); pgBtR.offsetMax = new Vector2(-2f, 0f);

                var pgTrk = UI.Img("trk", pgBarWrap, "ui-bar-track-dark");
                var pgTrkR = pgTrk.rectTransform;
                pgTrkR.anchorMin = new Vector2(0f, 0.30f); pgTrkR.anchorMax = new Vector2(1f, 0.62f);
                pgTrkR.offsetMin = Vector2.zero; pgTrkR.offsetMax = Vector2.zero;
                var pgFill = UI.Img("fl", pgTrk.transform, "ui-bar-fill-white", canBreak ? C.Hex("#26E09B") : C.Gold);
                var pgFr = pgFill.rectTransform; pgFr.anchorMin = Vector2.zero; pgFr.anchorMax = new Vector2(Mathf.Clamp01((float)piggy / Economy.PiggyCap), 1f);
                pgFr.offsetMin = new Vector2(2.5f, 2.5f); pgFr.offsetMax = new Vector2(-2.5f, -2.5f);

                // Vertical threshold tick at Economy.PiggyMin (1,500 / 5,000 = 30%), completely below the text row
                float minFrac = Mathf.Clamp01((float)Economy.PiggyMin / Economy.PiggyCap);
                var tickShadow = UI.Rect("minTickSh", pgTrk.transform, new Color(0.06f, 0.10f, 0.18f, 0.72f));
                tickShadow.raycastTarget = false;
                var tsR = tickShadow.rectTransform;
                tsR.anchorMin = new Vector2(minFrac, 0f); tsR.anchorMax = new Vector2(minFrac, 1f);
                tsR.pivot = new Vector2(0.5f, 0.5f); tsR.sizeDelta = new Vector2(4f, -4f); tsR.anchoredPosition = Vector2.zero;
                var tickLine = UI.Rect("minTick", pgTrk.transform, new Color(1f, 0.98f, 0.88f, 0.96f));
                tickLine.raycastTarget = false;
                var tlR = tickLine.rectTransform;
                tlR.anchorMin = new Vector2(minFrac, 0f); tlR.anchorMax = new Vector2(minFrac, 1f);
                tlR.pivot = new Vector2(0.5f, 0.5f); tlR.sizeDelta = new Vector2(2f, -4f); tlR.anchoredPosition = Vector2.zero;

                var minLbl = UI.Txt("minTickLbl", pgBarWrap, "Min " + Economy.PiggyMin.ToString("N0"), 9, canBreak ? C.Hex("#156B45") : C.Hex("#7D4204"), true, TextAnchor.MiddleCenter);
                minLbl.font = UI.bodyBold;
                minLbl.raycastTarget = false;
                minLbl.horizontalOverflow = HorizontalWrapMode.Overflow;
                var mlR = minLbl.rectTransform;
                mlR.anchorMin = new Vector2(minFrac, 0f); mlR.anchorMax = new Vector2(minFrac, 0.30f);
                mlR.pivot = new Vector2(0.5f, 0.5f);
                mlR.sizeDelta = new Vector2(64f, 0f);
                mlR.anchoredPosition = Vector2.zero;

                if (canBreak)
                {
                    ShopBadge(pgCard.transform, piggy >= Economy.PiggyCap ? "Full!" : "Open Now");
                    ShopPriceButton(pgIn, "buyPiggy", Store.Price(Iap.Piggy.id), "ui-btn-green-rect", C.Hex("#135E24"), () => RequestIapPurchase(Iap.Piggy.id, "Piggy Bank", "Break bank for +" + SyncPiggyBank().ToString("N0") + " saved Coins!"));
                }
                else
                {
                    var lockBtn = UI.Btn("piggyWait", pgIn, "ui-btn-red-dim", null, 0, () => UI.Toast("Clear levels to fill (" + piggy.ToString("N0") + "/" + Economy.PiggyMin.ToString("N0") + ")"));
                    UI.Place((RectTransform)lockBtn.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 48), new Vector2(1, 0.5f));
                    var lt = UI.Txt("t", lockBtn.transform, "Min " + Economy.PiggyMin.ToString("N0"), 14, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#242E40"), 2.0f);
                    lt.font = UI.bodyBold; UI.Stretch(lt.rectTransform, 6f, 6f, 6f, 4f);
                }
            }

            // -------- SECTION 2: BUNDLES (Soft IAP + Coin Bundle) --------
            ShopSectionHeader(content, "Bundles");

            // 2a) Soft IAP Demolition Pack ($4.99); U-136(6): no POPULAR / BEST VALUE on bundles
            BuildIapBundleRow(content, Iap.BundleSmall, "Demolition Pack", unlockedBoosterCount, null);
            // 2b) Soft IAP Mega Demolition Pack ($7.99)
            BuildIapBundleRow(content, Iap.BundleMega, "Mega Pack", unlockedBoosterCount, null);

            // 2c) Existing Coin Booster Bundle (1,450 Coins — U-82 preserved 100%)
            var bunCard = UI.Img("bundleDeal", content, "ui-card-shop-gold");
            bunCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 104f;
            var bin = UI.Node("inner", bunCard.transform); UI.Stretch(bin, 14f, 12f, 14f, 12f);
            var bicTile = UI.Img("bicTile", bin, "ui-tile-gold");
            UI.Place(bicTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(68, 68), new Vector2(0, 0.5f));
            // U-156(1): Only draw boosters that are actually unlocked (never show locked Sky Strike before Lv.31)
            {
                var openBstIcons = new List<string>();
                foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) openBstIcons.Add(b.icon);
                if (openBstIcons.Count == 0)
                {
                    var lk = UI.Img("lk", bicTile.transform, "ic-lock"); lk.type = UnityEngine.UI.Image.Type.Simple; lk.preserveAspect = true; lk.raycastTarget = false;
                    UI.Place(lk.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(36, 36));
                }
                else if (openBstIcons.Count == 1)
                {
                    var bI1 = UI.Img("i1", bicTile.transform, openBstIcons[0]); bI1.type = UnityEngine.UI.Image.Type.Simple; bI1.preserveAspect = true; bI1.raycastTarget = false;
                    UI.Place(bI1.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48, 48));
                }
                else if (openBstIcons.Count == 2)
                {
                    var bI1 = UI.Img("i1", bicTile.transform, openBstIcons[0]); bI1.type = UnityEngine.UI.Image.Type.Simple; bI1.preserveAspect = true; bI1.raycastTarget = false;
                    UI.Place(bI1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-13, -5), new Vector2(36, 36));
                    var bI2 = UI.Img("i2", bicTile.transform, openBstIcons[1]); bI2.type = UnityEngine.UI.Image.Type.Simple; bI2.preserveAspect = true; bI2.raycastTarget = false;
                    UI.Place(bI2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(13, 6), new Vector2(36, 36));
                }
                else
                {
                    var bI1 = UI.Img("i1", bicTile.transform, openBstIcons[0]); bI1.type = UnityEngine.UI.Image.Type.Simple; bI1.preserveAspect = true; bI1.raycastTarget = false;
                    UI.Place(bI1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-14, -10), new Vector2(34, 34));
                    var bI2 = UI.Img("i2", bicTile.transform, openBstIcons[1]); bI2.type = UnityEngine.UI.Image.Type.Simple; bI2.preserveAspect = true; bI2.raycastTarget = false;
                    UI.Place(bI2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(14, -10), new Vector2(34, 34));
                    var bI3 = UI.Img("i3", bicTile.transform, openBstIcons[2]); bI3.type = UnityEngine.UI.Image.Type.Simple; bI3.preserveAspect = true; bI3.raycastTarget = false;
                    UI.Place(bI3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 12), new Vector2(38, 38));
                }
            }

            // U-230: give 2-line bundle subtitle dedicated vertical room so it never touches the title
            var bInfo = UI.Node("bInfo", bin); UI.Stretch(bInfo, 78f, 4f, 110f, 4f);
            var bVlg = bInfo.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.spacing = 4f; bVlg.childAlignment = TextAnchor.MiddleLeft;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true; bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;
            string bunItems = Iap.ItemsLine(new IapDef { boosterEach = Economy.BundleN });
            var bTitle = UI.Txt("nm", bInfo, "Booster Bundle", 16, C.Ink, true, TextAnchor.MiddleLeft); bTitle.font = UI.bodyBold; bTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
            var bDesc = UI.Txt("ln", bInfo, unlockedBoosterCount > 0 ? bunItems : "Unlocks at Lv." + Boosters.All[0].unlockAt, 13, C.Hex("#7D4204"), true, TextAnchor.UpperLeft);
            bDesc.font = UI.bodyBold; bDesc.horizontalOverflow = HorizontalWrapMode.Wrap; bDesc.lineSpacing = 1.02f;
            bDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            ShopBadge(bunCard.transform, "Coin Deal");
            int bunCost = Economy.BundlePrice(Mathf.Max(1, unlockedBoosterCount));   // U-137: 500 / 950 / 1,450 by 1 / 2 / 3 unlocked boosters
            if (unlockedBoosterCount == 0)
            {
                // U-145: Only locked items use grey button
                ShopLockButton(bin, Boosters.All[0].unlockAt);
            }
            else
            {
                bool affordBun = Save.D.coins >= bunCost;
                // U-145 / U-196(2) / U-227 (UX v13 #3): Unified blue coin-purchase button (bright blue when affordable, muted slate-blue + "Need N" when short; green reserved for $ IAP / Play)
                var bbt = UI.Btn("buyBun", bin, affordBun ? "ui-sq-blue" : "ui-btn-teal-rect", null, 0, () =>
                {
                    if (Save.D.coins < bunCost)
                    {
                        AudioMan.I.Sfx("tap");
                        Overlays.CoinShortage(bunCost, "Booster Bundle", () => ShowShop("bundleDeal"));
                        return;
                    }
                    Save.D.coins -= bunCost;
                    foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) Boosters.Add(b.key, Economy.BundleN);
                    Economy.TrackCoins(-bunCost, "booster_bundle");
                    AudioMan.I.Sfx("upgrade"); UI.Toast("Bundle Bought: " + bunItems + "!");
                    ShowShop("bundleDeal");
                });
                UI.Place((RectTransform)bbt.transform, new Vector2(1, 0.5f), affordBun ? Vector2.zero : new Vector2(0f, 8f), new Vector2(104, affordBun ? 50 : 44), new Vector2(1, 0.5f));
                if (!affordBun && bbt.targetGraphic is UnityEngine.UI.Image bbtBg)
                    bbtBg.color = new Color(0.58f, 0.60f, 0.82f, 1f);
                var bbh = UI.Node("c", bbt.transform); UI.Stretch(bbh, 8f, affordBun ? 8f : 6f, 8f, 4f);
                var bbl = bbh.gameObject.AddComponent<HorizontalLayoutGroup>();
                bbl.spacing = 5f; bbl.childAlignment = TextAnchor.MiddleCenter;
                bbl.childControlWidth = true; bbl.childControlHeight = false; bbl.childForceExpandWidth = false; bbl.childForceExpandHeight = false;
                var bci = UI.Img("ci", bbh, "ic-coin-gold"); bci.type = UnityEngine.UI.Image.Type.Simple; bci.preserveAspect = true; bci.raycastTarget = false;
                var bciLe = bci.gameObject.AddComponent<LayoutElement>(); bciLe.preferredWidth = affordBun ? 22f : 20f; bciLe.preferredHeight = affordBun ? 22f : 20f;
                var bct = UI.Txt("ct", bbh, bunCost.ToString("N0"), affordBun ? 19 : 18, Color.white, true, TextAnchor.MiddleCenter, affordBun ? C.Hex("#0E3268") : C.Hex("#1E3148"), 2.2f); bct.font = UI.bodyBold;
                bct.resizeTextForBestFit = true; bct.resizeTextMinSize = 13; bct.resizeTextMaxSize = affordBun ? 19 : 18;
                bct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; bct.rectTransform.sizeDelta = new Vector2(54, 26);
                if (!affordBun)
                {
                    int needBun = Mathf.Max(1, bunCost - Save.D.coins);
                    var needPill = UI.Img("needPill", bin, "ui-pill-ice");
                    needPill.raycastTarget = false;
                    UI.Place(needPill.rectTransform, new Vector2(1, 0.5f), new Vector2(0f, -24f), new Vector2(104f, 18f), new Vector2(1, 0.5f));
                    var nt = UI.Txt("t", needPill.transform, "Need " + needBun.ToString("N0"), 11, C.Hex("#2F466B"), true, TextAnchor.MiddleCenter);
                    nt.font = UI.bodyBold; nt.resizeTextForBestFit = true; nt.resizeTextMinSize = 9; nt.resizeTextMaxSize = 11;
                    UI.Stretch(nt.rectTransform, 4f, 1f, 4f, 1f);
                }
            }

            // -------- SECTION 3: BOOSTERS (Coins) --------
            ShopSectionHeader(content, "Boosters");

            foreach (var b in Boosters.All)
            {
                var def = b;
                bool isUnlocked = Boosters.Unlocked(def.key);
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
                var qtyBg = UI.Img("qty", icTile.transform, "ui-badge-stock-navy");
                qtyBg.type = UnityEngine.UI.Image.Type.Simple; qtyBg.preserveAspect = true; qtyBg.raycastTarget = false;
                UI.Place(qtyBg.rectTransform, new Vector2(1, 0), new Vector2(4, -4), new Vector2(24, 24), new Vector2(1, 0));
                var qtyT = UI.Txt("t", qtyBg.transform, "×" + def.packN, 11, Color.white, true, TextAnchor.MiddleCenter); qtyT.font = UI.bodyBold; UI.Stretch(qtyT.rectTransform);

                var info = UI.Node("info", inner);
                UI.Stretch(info, 78f, 2f, 112f, 2f);
                var iVlg = info.gameObject.AddComponent<VerticalLayoutGroup>();
                iVlg.spacing = 4f; iVlg.childAlignment = TextAnchor.MiddleLeft;
                iVlg.childControlWidth = true; iVlg.childControlHeight = true; iVlg.childForceExpandWidth = false; iVlg.childForceExpandHeight = false;

                var nm = UI.Txt("nm", info, def.name, 16, C.Ink, true, TextAnchor.MiddleLeft);
                nm.font = UI.bodyBold; nm.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
                string bLine = UI.BoosterLine(def);
                var ln = UI.Txt("ln", info, bLine, 12, C.Body, false, TextAnchor.MiddleLeft);
                ln.resizeTextForBestFit = true; ln.resizeTextMinSize = 10; ln.resizeTextMaxSize = 12;
                ln.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

                var ownPill = UI.Img("ownPill", info, "ui-pill-ice");
                var opLe = ownPill.gameObject.AddComponent<LayoutElement>(); opLe.preferredHeight = 22f; opLe.preferredWidth = isUnlocked ? 88f : 112f;
                var st = UI.Txt("st", ownPill.transform, isUnlocked ? ("Owned: " + Boosters.Stock(def.key)) : ("Unlocks Lv." + def.unlockAt), 11, isUnlocked ? C.Hex("#133D7A") : C.Hex("#6B7280"), true, TextAnchor.MiddleCenter);
                st.font = UI.bodyBold; UI.Stretch(st.rectTransform, 6f, 1f, 6f, 1f);

                var right = UI.Node("right", inner);
                right.anchorMin = new Vector2(1, 0); right.anchorMax = new Vector2(1, 1); right.pivot = new Vector2(1, 0.5f); right.sizeDelta = new Vector2(106f, 0f);

                if (!isUnlocked) { ShopLockButton(right, def.unlockAt); continue; }   // U-129a: not sold before its level (buying one used to open it early)

                bool afford = Save.D.coins >= def.packCost;
                // U-145 / U-196(2) / U-227 (UX v13 #3): Unified blue coin-purchase button (bright blue when affordable, muted slate-blue + "Need N" when short; matches Booster Bundle & GetMore)
                var bt = UI.Btn("buy", right, afford ? "ui-sq-blue" : "ui-btn-teal-rect", null, 0, () =>
                {
                    if (Save.D.coins < def.packCost)
                    {
                        AudioMan.I.Sfx("tap");
                        Overlays.CoinShortage(def.packCost, def.name, () => ShowShop("bst_" + def.key));
                        return;
                    }
                    Save.D.coins -= def.packCost;
                    Boosters.Add(def.key, def.packN);
                    Economy.TrackCoins(-def.packCost, "booster_" + def.key);
                    AudioMan.I.Sfx("upgrade"); Services.Haptics.Play("upgrade");
                    UI.Toast("+" + def.packN + " " + def.name + "!");
                    ShowShop("bst_" + def.key);
                });
                UI.Place((RectTransform)bt.transform, new Vector2(0.5f, 0.5f), afford ? Vector2.zero : new Vector2(0f, 8f), new Vector2(104, afford ? 50 : 44));
                if (!afford && bt.targetGraphic is UnityEngine.UI.Image btBg)
                    btBg.color = new Color(0.58f, 0.60f, 0.82f, 1f);
                var bh = UI.Node("c", bt.transform); UI.Stretch(bh, 8f, afford ? 8f : 6f, 8f, 4f);
                var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 5f; hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = true; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                var ci = UI.Img("ci", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = afford ? 22f : 20f; ciLe.preferredHeight = afford ? 22f : 20f;
                var ct = UI.Txt("ct", bh, def.packCost.ToString("N0"), afford ? 19 : 18, Color.white, true, TextAnchor.MiddleCenter, afford ? C.Hex("#0E3268") : C.Hex("#1E3148"), 2.2f); ct.font = UI.bodyBold;
                ct.resizeTextForBestFit = true; ct.resizeTextMinSize = 13; ct.resizeTextMaxSize = afford ? 19 : 18;
                ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; ct.rectTransform.sizeDelta = new Vector2(54, 26);
                if (!afford)
                {
                    int needBst = Mathf.Max(1, def.packCost - Save.D.coins);
                    var needPill = UI.Img("needPill", right, "ui-pill-ice");
                    needPill.raycastTarget = false;
                    UI.Place(needPill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -24f), new Vector2(104f, 18f));
                    var nt = UI.Txt("t", needPill.transform, "Need " + needBst.ToString("N0"), 11, C.Hex("#2F466B"), true, TextAnchor.MiddleCenter);
                    nt.font = UI.bodyBold; nt.resizeTextForBestFit = true; nt.resizeTextMinSize = 9; nt.resizeTextMaxSize = 11;
                    UI.Stretch(nt.rectTransform, 4f, 1f, 4f, 1f);
                }
            }

            // -------- SECTION 4: COIN PACKS (2x3 Hybrid-Casual Grid matching Economy.Iap.Coins) --------
            // U-228: only the packs the store can sell (none in a release build without IAP: no header, no "—" prices)
            var coinIdx = new List<int>();
            for (int i = 0; i < Iap.Coins.Length; i++) if (Store.Sellable(Iap.Coins[i].id)) coinIdx.Add(i);
            if (coinIdx.Count > 0) ShopSectionHeader(content, "Coin Packs");
            else if (Store.Waiting)   // U-240(4): the store has no prices yet: one line, not an empty Shop (redrawn when it answers)
            {
                ShopSectionHeader(content, "Coin Packs");
                var wait = UI.Txt("storeWait", content, Store.WaitLine, 15, C.Ink, true, TextAnchor.MiddleCenter);   // no outline: it squeezed the spaces at 14 px
                wait.font = UI.bodyBold; wait.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
            }

            for (int rowIdx = 0; rowIdx < coinIdx.Count; rowIdx += 2)
            {
                bool soloRow = rowIdx + 1 >= coinIdx.Count;
                var gridRow = UI.Node("coinRow_" + rowIdx, content);
                gridRow.gameObject.AddComponent<LayoutElement>().preferredHeight = soloRow ? 106f : 148f;
                var gh = gridRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                gh.spacing = 10f; gh.childAlignment = TextAnchor.MiddleCenter;
                gh.childControlWidth = true; gh.childControlHeight = true;
                gh.childForceExpandWidth = true; gh.childForceExpandHeight = true;

                if (soloRow)
                {
                    // U-234(3): lone last coin pack (100,000 Best Value) spans full row width as a clean horizontal hero card
                    int idx = coinIdx[rowIdx];
                    var def = Iap.Coins[idx];
                    bool highlight = idx == Iap.Coins.Length - 1;
                    var card = UI.Img("iap_" + def.id, gridRow, highlight ? "ui-card-shop-gold" : "ui-card-shop");
                    var cle = card.GetComponent<LayoutElement>() ?? card.gameObject.AddComponent<LayoutElement>(); cle.minWidth = 0f; cle.preferredWidth = 0f; cle.flexibleWidth = 1f;

                    var cin = UI.Node("inner", card.transform); UI.Stretch(cin, 14f, 12f, 14f, 12f);
                    var tile = UI.Img("tile", cin, "ui-tile-gold");
                    UI.Place(tile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(72, 72), new Vector2(0, 0.5f));
                    var cIc = UI.Img("ic", tile.transform, CoinPackSprite(idx));   // U-239(1): escalating star-coin tier art
                    cIc.type = UnityEngine.UI.Image.Type.Simple; cIc.preserveAspect = true; cIc.raycastTarget = false;
                    UI.Place(cIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(62, 62));

                    var info = UI.Node("info", cin); UI.Stretch(info, 84f, 4f, 134f, 4f);
                    var iv = info.gameObject.AddComponent<VerticalLayoutGroup>();
                    iv.spacing = 2f; iv.childAlignment = TextAnchor.MiddleLeft;
                    iv.childControlWidth = true; iv.childControlHeight = true; iv.childForceExpandWidth = true; iv.childForceExpandHeight = false;
                    var amt = UI.Txt("amt", info, def.coins.ToString("N0"), 24, C.Ink, true, TextAnchor.MiddleLeft);
                    amt.font = UI.bodyBold; amt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
                    var sub = UI.Txt("sub", info, "Coins", 13, highlight ? C.Hex("#7D4204") : C.Body, true, TextAnchor.MiddleLeft);
                    sub.font = UI.bodyBold; sub.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

                    var buyBtn = UI.Btn("buy", cin, highlight ? "ui-btn-gold-rect" : "ui-btn-green-rect", null, 0, () => RequestIapPurchase(def.id, def.name, "+" + def.coins.ToString("N0") + " Coins"));
                    UI.Place((RectTransform)buyBtn.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(126, 48), new Vector2(1, 0.5f));
                    var pt = UI.Txt("t", buyBtn.transform, Store.Price(def.id), 18, Color.white, true, TextAnchor.MiddleCenter, highlight ? C.Hex("#7D3B03") : C.Hex("#135E24"), 2.2f);
                    pt.font = UI.bodyBold; UI.Stretch(pt.rectTransform, 6f, 6f, 6f, 3f); FitPrice(pt);

                    if (highlight) ShopBadge(card.transform, "Best Value");
                    continue;
                }

                for (int colIdx = 0; colIdx < 2 && rowIdx + colIdx < coinIdx.Count; colIdx++)
                {
                    int idx = coinIdx[rowIdx + colIdx];
                    var def = Iap.Coins[idx];
                    bool highlight = idx == Iap.Coins.Length - 1;   // U-157(2) (Khai 22/12): no "Popular" pack until real sales say so; U-198: Best Value = last (most coins per $)
                    var card = UI.Img("iap_" + def.id, gridRow, highlight ? "ui-card-shop-gold" : "ui-card-shop");
                    // U-198: equal cells, the sprite's own size must not widen a card next to the blank pad
                    var cle = card.GetComponent<LayoutElement>() ?? card.gameObject.AddComponent<LayoutElement>(); cle.minWidth = 0f; cle.preferredWidth = 0f; cle.flexibleWidth = 1f;

                    var cv = UI.Node("cv", card.transform); UI.Stretch(cv, 10f, 10f, 10f, 12f);
                    var cvl = cv.gameObject.AddComponent<VerticalLayoutGroup>();
                    cvl.spacing = 4f; cvl.childAlignment = TextAnchor.UpperCenter;
                    cvl.childControlWidth = true; cvl.childControlHeight = true; cvl.childForceExpandWidth = true; cvl.childForceExpandHeight = false;

                    var iconWrap = UI.Node("iw", cv); iconWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
                    var cIc = UI.Img("ic", iconWrap, CoinPackSprite(idx));   // U-239(1): escalating star-coin pack art (7 tiers)
                    cIc.type = UnityEngine.UI.Image.Type.Simple; cIc.preserveAspect = true; cIc.raycastTarget = false;
                    float icSz = Mathf.Min(60f, 46f + idx * 2.5f);
                    UI.Place(cIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(icSz, icSz));

                    var amt = UI.Txt("amt", cv, def.coins.ToString("N0"), 22, C.Ink, true, TextAnchor.MiddleCenter);
                    amt.font = UI.bodyBold; amt.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

                    var btnWrap = UI.Node("bw", cv); btnWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
                    var buyBtn = UI.Btn("buy", btnWrap, highlight ? "ui-btn-gold-rect" : "ui-btn-green-rect", null, 0, () => RequestIapPurchase(def.id, def.name, "+" + def.coins.ToString("N0") + " Coins"));
                    UI.Place((RectTransform)buyBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(126, 44));
                    var pt = UI.Txt("t", buyBtn.transform, Store.Price(def.id), 17, Color.white, true, TextAnchor.MiddleCenter, highlight ? C.Hex("#7D3B03") : C.Hex("#135E24"), 2.2f);
                    pt.font = UI.bodyBold; UI.Stretch(pt.rectTransform, 6f, 6f, 6f, 3f); FitPrice(pt);

                    if (highlight) ShopBadge(card.transform, "Best Value");
                }
            }

            // -------- SECTION 5: RESTORE PURCHASES (Apple Guideline 3.1.1) & SANDBOX STATUS --------
            // U-228: Restore only where a store can answer; the status line only in the Editor / TEST build (never "Sandbox Mock IAP"
            // or "Store not connected" in a release build)
            if (Store.CanRestore)
            {
            // U-230: Apple HIG >= 44 pt restore button + compact footer when sandbox footNote is hidden
            bool showFootNote = Store.Sandbox && !Store.Live;
            var footWrap = UI.Node("shopFooter", content);
            footWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = showFootNote ? 74f : 52f;
            var fv = footWrap.gameObject.AddComponent<VerticalLayoutGroup>();
            fv.spacing = 6f; fv.childAlignment = showFootNote ? TextAnchor.UpperCenter : TextAnchor.MiddleCenter;
            fv.childControlWidth = true; fv.childControlHeight = true; fv.childForceExpandWidth = false; fv.childForceExpandHeight = false;

            var restBtn = UI.Btn("restoreBtn", footWrap, "ui-pill-ice", "Restore Purchases", 14, () => { AudioMan.I.Sfx("tap"); Store.Restore(); }, C.Ink, Color.clear);
            if (restBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text rbt) rbt.font = UI.bodyBold;
            var rLe = restBtn.gameObject.AddComponent<LayoutElement>(); rLe.preferredWidth = 220f; rLe.preferredHeight = 44f;

            if (showFootNote)
            {
                var footNote = UI.Txt("footNote", footWrap, "Sandbox Mock IAP · No real charge", 12, new Color(1f, 1f, 1f, 0.90f), true, TextAnchor.MiddleCenter);
                footNote.font = UI.bodyBold;
                var fnLe = footNote.gameObject.AddComponent<LayoutElement>(); fnLe.preferredWidth = 320f; fnLe.preferredHeight = 20f;
            }
            }

            TabBar(shop, 0);

            if (!string.IsNullOrEmpty(focusCardName))
                UI.Run(FocusShopCardRoutine(shopScroll, content, focusCardName));
        }

        // U-145: Return to & highlight the exact Shop card the player tried to buy after topping up coins
        static IEnumerator FocusShopCardRoutine(ScrollRect sr, RectTransform content, string cardName)
        {
            yield return null;
            if (sr == null || content == null) yield break;
            Canvas.ForceUpdateCanvases();
            var target = content.Find(cardName) as RectTransform;
            if (target == null) yield break;
            var vp = sr.viewport != null ? sr.viewport : (RectTransform)sr.transform;
            float contentH = content.rect.height;
            float vpH = vp.rect.height;
            float maxScroll = Mathf.Max(0f, contentH - vpH);
            if (maxScroll > 1f)
            {
                float cardCenterFromTop = -target.anchoredPosition.y + (target.pivot.y - 0.5f) * target.rect.height;
                float desiredTop = Mathf.Clamp(cardCenterFromTop - vpH * 0.5f, 0f, maxScroll);
                sr.verticalNormalizedPosition = Mathf.Clamp01(1f - desiredTop / maxScroll);
            }
            if (!Save.D.rm) UI.Bump(target, 1.045f, 0.26f);
        }

        static Sprite shopEdgeFadeTopSpr, shopEdgeFadeBotSpr;

        static Sprite GetEdgeFadeSprite(bool topOpaque)
        {
            if (topOpaque && shopEdgeFadeTopSpr != null) return shopEdgeFadeTopSpr;
            if (!topOpaque && shopEdgeFadeBotSpr != null) return shopEdgeFadeBotSpr;
            const int H = 32;
            var tex = new Texture2D(2, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[2 * H];
            for (int y = 0; y < H; y++)
            {
                float v = y / (float)(H - 1); // 0=bottom, 1=top
                float a = topOpaque ? (v * v) : ((1f - v) * (1f - v));
                var c = new Color(1f, 1f, 1f, a);
                px[y * 2] = c; px[y * 2 + 1] = c;
            }
            tex.SetPixels(px); tex.Apply(false, true);
            var spr = Sprite.Create(tex, new Rect(0, 0, 2, H), new Vector2(0.5f, 0.5f));
            if (topOpaque) shopEdgeFadeTopSpr = spr; else shopEdgeFadeBotSpr = spr;
            return spr;
        }

        static void AddScrollEdgeFade(RectTransform host, bool topEdge, float height, Color col)
        {
            var fade = UI.Img(topEdge ? "fadeTop" : "fadeBot", host, null, col);
            fade.sprite = GetEdgeFadeSprite(topEdge);
            fade.type = UnityEngine.UI.Image.Type.Simple;
            fade.raycastTarget = false;
            var rt = fade.rectTransform;
            rt.anchorMin = new Vector2(0f, topEdge ? 1f : 0f);
            rt.anchorMax = new Vector2(1f, topEdge ? 1f : 0f);
            rt.pivot = new Vector2(0.5f, topEdge ? 1f : 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, height);
        }

        void ShopSectionHeader(Transform parent, string label)
        {
            var h = UI.Node("sec_" + label, parent);
            h.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            var t = UI.Txt("t", h, label, 13, Color.white, true, TextAnchor.MiddleLeft, C.Ink, 2.0f);
            t.font = UI.bodyBold;
            UI.Stretch(t.rectTransform, 4f, 0f, 4f, 0f);
        }

        static void ShopBadge(Transform card, string text)
        {
            var tag = UI.Img("tag", card, "ui-badge-value-red"); tag.raycastTarget = false;
            UI.Place(tag.rectTransform, new Vector2(1, 1), new Vector2(-12, 6), new Vector2(96, 22), new Vector2(1, 1));
            var tt = UI.Txt("t", tag.transform, text, 10, Color.white, true, TextAnchor.MiddleCenter); tt.font = UI.bodyBold; UI.Stretch(tt.rectTransform, 4f, 1f, 4f, 1f);
        }

        static void ShopPriceButton(Transform parent, string name, string price, string sprite, Color ol, Action onClick)
        {
            var bt = UI.Btn(name, parent, sprite, null, 0, onClick);
            UI.Place((RectTransform)bt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 48), new Vector2(1, 0.5f));
            var t = UI.Txt("t", bt.transform, price, 18, Color.white, true, TextAnchor.MiddleCenter, ol, 2.4f);
            t.font = UI.bodyBold; UI.Stretch(t.rectTransform, 6f, 7f, 6f, 4f); FitPrice(t);
        }

        // U-129a: store prices come in any currency ("1.234.000 ₫"): shrink instead of cutting
        internal static void FitPrice(UnityEngine.UI.Text t) { t.resizeTextForBestFit = true; t.resizeTextMinSize = 9; t.resizeTextMaxSize = t.fontSize; }

        // U-129a: in the place of the price for what cannot be bought yet
        static void ShopLockButton(Transform parent, int unlockAt)
        {
            var bt = UI.Btn("locked", parent, "ui-btn-red-dim", null, 0, () => UI.Toast("Unlocks at Lv." + unlockAt));
            UI.Place((RectTransform)bt.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(104, 48), new Vector2(1, 0.5f));
            var t = UI.Txt("t", bt.transform, "Lv." + unlockAt, 18, Color.white, true, TextAnchor.MiddleCenter, C.Hex("#242E40"), 2.2f);
            t.font = UI.bodyBold; UI.Stretch(t.rectTransform, 6f, 7f, 6f, 4f);
        }

        void BuildIapBundleRow(Transform content, IapDef d, string title, int unlockedCount, string badge)
        {
            if (!Store.Sellable(d.id)) return;   // U-228
            string internalId = d.id;
            string summary = PackItemsLine(d);
            var card = UI.Img("iap_" + internalId, content, "ui-card-shop");
            card.gameObject.AddComponent<LayoutElement>().preferredHeight = 104f;
            var cin = UI.Node("inner", card.transform); UI.Stretch(cin, 14f, 12f, 14f, 12f);

            var tile = UI.Img("tile", cin, "ui-tile-gold");
            UI.Place(tile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(66, 66), new Vector2(0, 0.5f));
            // U-156(1): Only draw coins + actually unlocked boosters (never draw locked Sky Strike on Mega Pack before Lv.31)
            var openPackIcons = new List<string>();
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) openPackIcons.Add(b.icon);
            if (openPackIcons.Count == 0)
            {
                var ic1 = UI.Img("c", tile.transform, "ic-coin-stack"); ic1.type = UnityEngine.UI.Image.Type.Simple; ic1.preserveAspect = true; ic1.raycastTarget = false;
                UI.Place(ic1.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 46));
            }
            else if (openPackIcons.Count == 1)
            {
                var ic1 = UI.Img("c", tile.transform, "ic-coin-stack"); ic1.type = UnityEngine.UI.Image.Type.Simple; ic1.preserveAspect = true; ic1.raycastTarget = false;
                UI.Place(ic1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-10, -7), new Vector2(42, 42));
                var ic2 = UI.Img("b0", tile.transform, openPackIcons[0]); ic2.type = UnityEngine.UI.Image.Type.Simple; ic2.preserveAspect = true; ic2.raycastTarget = false;
                UI.Place(ic2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(14, 11), new Vector2(32, 32));
            }
            else if (openPackIcons.Count == 2)
            {
                var ic1 = UI.Img("c", tile.transform, "ic-coin-stack"); ic1.type = UnityEngine.UI.Image.Type.Simple; ic1.preserveAspect = true; ic1.raycastTarget = false;
                UI.Place(ic1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-12, -10), new Vector2(38, 38));
                var ic2 = UI.Img("b0", tile.transform, openPackIcons[0]); ic2.type = UnityEngine.UI.Image.Type.Simple; ic2.preserveAspect = true; ic2.raycastTarget = false;
                UI.Place(ic2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(14, -10), new Vector2(28, 28));
                var ic3 = UI.Img("b1", tile.transform, openPackIcons[1]); ic3.type = UnityEngine.UI.Image.Type.Simple; ic3.preserveAspect = true; ic3.raycastTarget = false;
                UI.Place(ic3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(6, 14), new Vector2(30, 30));
            }
            else
            {
                var ic1 = UI.Img("c", tile.transform, "ic-coin-stack"); ic1.type = UnityEngine.UI.Image.Type.Simple; ic1.preserveAspect = true; ic1.raycastTarget = false;
                UI.Place(ic1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-13, -11), new Vector2(36, 36));
                var ic2 = UI.Img("b0", tile.transform, openPackIcons[0]); ic2.type = UnityEngine.UI.Image.Type.Simple; ic2.preserveAspect = true; ic2.raycastTarget = false;
                UI.Place(ic2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(15, -12), new Vector2(26, 26));
                var ic3 = UI.Img("b1", tile.transform, openPackIcons[1]); ic3.type = UnityEngine.UI.Image.Type.Simple; ic3.preserveAspect = true; ic3.raycastTarget = false;
                UI.Place(ic3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-12, 13), new Vector2(26, 26));
                var ic4 = UI.Img("b2", tile.transform, openPackIcons[2]); ic4.type = UnityEngine.UI.Image.Type.Simple; ic4.preserveAspect = true; ic4.raycastTarget = false;
                UI.Place(ic4.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(13, 13), new Vector2(30, 30));
            }

            // U-230: give 2-line IAP bundle subtitle dedicated height so wrapped line 1 stays clear of title descenders
            var info = UI.Node("info", cin); UI.Stretch(info, 76f, 4f, 112f, 4f);
            var iv = info.gameObject.AddComponent<VerticalLayoutGroup>();
            iv.spacing = 4f; iv.childAlignment = TextAnchor.MiddleLeft;
            iv.childControlWidth = true; iv.childControlHeight = true; iv.childForceExpandWidth = true; iv.childForceExpandHeight = false;
            var nm = UI.Txt("nm", info, title, 16, C.Ink, true, TextAnchor.MiddleLeft); nm.font = UI.bodyBold; nm.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
            var ln = UI.Txt("ln", info, summary, 12, C.Body, true, TextAnchor.UpperLeft);
            ln.font = UI.bodyBold; ln.horizontalOverflow = HorizontalWrapMode.Wrap; ln.lineSpacing = 1.05f;
            ln.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            if (!string.IsNullOrEmpty(badge)) ShopBadge(card.transform, badge);
            if (unlockedCount == 0) { ShopLockButton(cin, Boosters.All[0].unlockAt); return; }   // U-129a: a booster pack with no booster in it is not sold
            ShopPriceButton(cin, "buy_" + internalId, Store.Price(internalId), "ui-btn-green-rect", C.Hex("#135E24"), () => RequestIapPurchase(internalId, title, summary));
        }

        // U-129a: the reward is Store's business (Store.Grant); this screen only says thanks
        void RequestIapPurchase(string internalId, string title, string summary)
        {
            AudioMan.I.Sfx("tap");
            Store.Buy(internalId, confirm => ShowMockIapConfirm(StoreSku(internalId), title, Iap.Get(internalId).usd, summary, confirm), () =>
            {
                AudioMan.I.Sfx("coin"); Services.Haptics.Play("upgrade");
                UI.Toast((Store.Live ? "" : "[Mock] ") + title + " unlocked!");
            });
        }

        void ShowMockIapConfirm(string sku, string title, float usd, string summary, Action confirm)
        {
            if (iapModal != null) { iapModal.name = "_oldIap"; iapModal.gameObject.SetActive(false); Destroy(iapModal.gameObject); }
            iapModal = UI.Full("iapMockModal", UI.root);
            iapModal.SetAsLastSibling();
            UI.Blocker(iapModal, new Color(0.05f, 0.08f, 0.18f, 0.72f));
            var col = UI.SafeColumn("col", iapModal, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.50f), Vector2.zero, new Vector2(332, 300));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 54, 22);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Ribbon(panel.transform, Store.TestStore ? "TEST STORE · IAP" : "TEST · SANDBOX IAP", Vector2.zero, 256f, 66f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 4f);

            var nm = UI.Txt("nm", panel.transform, title + " · $" + usd.ToString("0.00", CultureInfo.InvariantCulture), 19, C.Ink, true, TextAnchor.MiddleCenter);
            nm.font = UI.bodyBold; nm.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            var sumPill = UI.Img("sumPill", panel.transform, "ui-tip-warm");
            sumPill.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            var sumT = UI.Txt("t", sumPill.transform, summary, 13, C.Hex("#5E3808"), true, TextAnchor.MiddleCenter);
            sumT.font = UI.bodyBold; sumT.horizontalOverflow = HorizontalWrapMode.Wrap;
            UI.Stretch(sumT.rectTransform, 10f, 4f, 10f, 4f);

            var skuPill = UI.Img("skuPill", panel.transform, "ui-pill-ice");
            skuPill.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
            var skuT = UI.Txt("t", skuPill.transform, "SKU: " + sku, 11, C.Hex("#254A8A"), true, TextAnchor.MiddleCenter);
            skuT.font = UI.bodyBold; skuT.resizeTextForBestFit = true; skuT.resizeTextMinSize = 9; skuT.resizeTextMaxSize = 11;
            UI.Stretch(skuT.rectTransform, 8f, 2f, 8f, 2f);

            var warn = UI.Txt("warn", panel.transform, "Mock purchase for testing — you will NOT be charged.", 12, C.Body, false, TextAnchor.MiddleCenter);
            warn.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            var row = UI.Node("btns", panel.transform);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            var rh = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            rh.spacing = 10f; rh.childControlWidth = true; rh.childControlHeight = true;
            rh.childForceExpandWidth = true; rh.childForceExpandHeight = true;

            var cancel = UI.Btn("cancel", row, "ui-pill-ice", "CANCEL", 16, () => { Services.Analytics.Event("iap_cancel", new Dictionary<string, object> { { "sku", sku }, { "usd", usd }, { "mock", true } }); if (iapModal != null) { iapModal.name = "_oldIap"; iapModal.gameObject.SetActive(false); Destroy(iapModal.gameObject); iapModal = null; } }, C.Ink, Color.clear);
            if (cancel.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct) ct.font = UI.bodyBold;

            var ok = UI.Btn("confirm", row, "ui-btn-green-rect", "SIMULATE BUY", 16, () =>
            {
                if (iapModal != null) { iapModal.name = "_oldIap"; iapModal.gameObject.SetActive(false); Destroy(iapModal.gameObject); iapModal = null; }
                confirm();
            }, Color.white, C.Hex("#135E24"));
            if (ok.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text okt) { okt.font = UI.bodyBold; UI.Stretch(okt.rectTransform, 6f, 7f, 6f, 4f); }
        }

        // U-129a: a purchase or a restore changed the save: redraw what shows it
        public void WalletChanged()
        {
            Refresh();
            if (shop != null && shop.gameObject.activeSelf) ShowShop();
        }

        // U-147.12: returning from background refreshes daily red dot, Home countdown chip, open Shop, and open offer modal timer
        public void OnAppResume()
        {
            Refresh();
            if (shop != null && shop.gameObject.activeSelf) ShowShop();
            if (offerModal != null && offerModalTimerTxt != null && !string.IsNullOrEmpty(offerModalId))
            {
                var live = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                if (live.kind == OfferKind.Timed && live.id == offerModalId && live.secsLeft > 0)
                {
                    offerModalSecs = live.secsLeft;
                    offerModalRefT = Time.realtimeSinceStartup;
                    offerModalTimerTxt.text = "Limited Time · " + FormatCountdown(offerModalSecs);
                }
                else
                {
                    offerModalSecs = 0;
                    offerModalTimerTxt.text = "Offer Ended";
                }
            }
        }

        void LateUpdate()
        {
            if (shopCoins != null && shop != null && shop.gameObject.activeSelf) shopCoins.text = Save.D.coins.ToString("N0");
            if (mapCoins != null && map != null && map.gameObject.activeSelf) mapCoins.text = Save.D.coins.ToString("N0");
            if (starterTimerTxt != null && shop != null && shop.gameObject.activeSelf && shopOfferSecs > 0)
            {
                long rem = shopOfferSecs - (long)(Time.realtimeSinceStartup - shopOfferRefT);
                if (rem > 0) starterTimerTxt.text = "Ends " + FormatCountdown(rem);
                else { shopOfferSecs = 0; starterTimerTxt.text = "Ended"; }
            }
            if (offerChipTimerTxt != null && offerChipGo != null && offerChipGo.activeSelf && liveOfferSecs > 0)
            {
                long rem = liveOfferSecs - (long)(Time.realtimeSinceStartup - liveOfferRefT);
                if (rem > 0) offerChipTimerTxt.text = FormatCountdown(rem);
                else { liveOfferSecs = 0; Refresh(); }
            }
            if (offerModalTimerTxt != null && offerModal != null && offerModalSecs > 0)
            {
                long rem = offerModalSecs - (long)(Time.realtimeSinceStartup - offerModalRefT);
                if (rem > 0) offerModalTimerTxt.text = "Limited Time · " + FormatCountdown(rem);
                else { offerModalSecs = 0; offerModalTimerTxt.text = "Offer Ended"; Refresh(); }
            }
            // U-196(1): Warm golden pulse on Home Chest button & subtle shimmer on 5th empty dot at 4/5 (static under Reduce Motion)
            if (home != null && home.gameObject.activeSelf && homeChestProg == Economy.ChestEvery - 1 && !PastLast)   // U-240(3): no pulse past the last level
            {
                float p = Save.D.rm ? 0.72f : (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.8f));
                if (homeChestGlowImg != null)
                {
                    homeChestGlowImg.color = new Color(1f, 0.91f, 0.38f, Mathf.Lerp(0.62f, 1.00f, p));
                    float sc = Save.D.rm ? 1.04f : Mathf.Lerp(0.96f, 1.12f, p);
                    homeChestGlowImg.rectTransform.localScale = new Vector3(sc, sc, 1f);
                }
                if (homeChestDots != null && homeChestDots.Length >= Economy.ChestEvery && homeChestDots[Economy.ChestEvery - 1] != null)
                {
                    homeChestDots[Economy.ChestEvery - 1].color = Color.Lerp(C.Hex("#2F4878"), C.Hex("#6B5B35"), p);
                }
            }
        }

        // U-196(1): Crisp anti-aliased circle sprite for Home Chest 5-dot progress pill
        static Sprite GetHomeDotSprite()
        {
            if (homeDotSpr != null) return homeDotSpr;
            const int S = 32;
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color[S * S];
            float c = (S - 1) * 0.5f, r = S * 0.44f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01((r - d) * 1.4f + 0.5f);
                    px[y * S + x] = new Color(1f, 1f, 1f, a);
                }
            }
            t.SetPixels(px); t.Apply();
            homeDotSpr = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
            return homeDotSpr;
        }

        void SyncHomeChestProgress(int prog)
        {
            homeChestProg = prog;
            bool almost = prog == Economy.ChestEvery - 1 && !PastLast;   // U-240(3)
            if (homeChestPillImg != null)
            {
                var sp = UI.S("ui-k-hex-subpill");
                if (sp != null) homeChestPillImg.sprite = sp;
                homeChestPillImg.color = almost ? new Color(1.0f, 0.96f, 0.86f, 1f) : Color.white;
            }
            if (homeChestGlowImg != null)
            {
                homeChestGlowImg.gameObject.SetActive(almost);
                if (almost)
                {
                    homeChestGlowImg.color = new Color(1f, 0.91f, 0.38f, 0.88f);
                    homeChestGlowImg.rectTransform.localScale = Vector3.one;
                }
            }
            if (homeChestProgTxt != null)
            {
                homeChestProgTxt.text = prog + "/" + Economy.ChestEvery;
                homeChestProgTxt.color = almost ? C.Hex("#FFF3A6") : C.Hex("#FFE27A");
            }
            if (homeChestDots != null)
            {
                for (int i = 0; i < homeChestDots.Length; i++)
                {
                    if (homeChestDots[i] == null) continue;
                    if (i < prog)
                        homeChestDots[i].color = almost ? C.Hex("#FFE866") : C.Hex("#FFD23C");
                    else if (almost && i == Economy.ChestEvery - 1)
                        homeChestDots[i].color = C.Hex("#4A5A88");
                    else
                        homeChestDots[i].color = C.Hex("#28488C");
                }
            }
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

    // U-113b: Lightweight urban city skyline accent behind Home "CITY BLAST!" logo (pure uGUI, static cached sprites, 0 GPU shaders, respects Save.D.rm)
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class HomeLogoUrbanStage : MonoBehaviour
    {
        static Sprite s_haloSpr, s_cloudFadeSpr, s_starSpr, s_towerFadeSpr;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { s_haloSpr = null; s_cloudFadeSpr = null; s_starSpr = null; s_towerFadeSpr = null; }

        struct TowerRec
        {
            public RectTransform rt;
            public Vector2 basePos;
            public float delay, phase, amp;
        }
        struct WinRec
        {
            public UnityEngine.UI.Image img;
            public float phase, speed;
            public Color onCol, offCol;
        }
        struct SparkRec
        {
            public RectTransform rt;
            public UnityEngine.UI.Image img;
            public Vector2 basePos, burstDir;
            public float phase, baseAngle, baseScale;
        }

        RectTransform logoRt, haloRt, craneJibRt, craneHookRt;
        Vector2 logoBasePos;
        readonly List<TowerRec> towers = new List<TowerRec>();
        readonly List<WinRec> windows = new List<WinRec>();
        readonly List<SparkRec> sparks = new List<SparkRec>();
        float enableT;
        bool built;

        static Sprite GetHaloSprite()
        {
            if (s_haloSpr != null) return s_haloSpr;
            const int N = 64;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[N * N];
            float half = (N - 1) * 0.5f;
            for (int y = 0; y < N; y++)
            {
                float dy = (y - half) / half;
                for (int x = 0; x < N; x++)
                {
                    float dx = (x - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a);
                    px[y * N + x] = new Color32(255, 252, 232, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            s_haloSpr = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f);
            return s_haloSpr;
        }

        static Sprite GetCloudFadeSprite()
        {
            if (s_cloudFadeSpr != null) return s_cloudFadeSpr;
            const int W = 96, H = 32;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float v = y / (float)(H - 1); // 0 bottom, 1 top
                float vMask = Mathf.Sin(v * Mathf.PI);
                vMask = Mathf.Pow(Mathf.Clamp01(vMask), 1.25f);
                for (int x = 0; x < W; x++)
                {
                    float u = (x / (float)(W - 1)) * 2f - 1f;
                    float hMask = Mathf.Clamp01(1f - u * u);
                    float puff = 0.80f + 0.20f * Mathf.Sin(x * 0.38f) * Mathf.Cos(x * 0.17f);
                    float a = Mathf.Clamp01(vMask * hMask * puff);
                    px[y * W + x] = new Color32(226, 246, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            s_cloudFadeSpr = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f);
            return s_cloudFadeSpr;
        }

        static Sprite GetStarSprite()
        {
            if (s_starSpr != null) return s_starSpr;
            const int N = 32;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[N * N];
            float half = (N - 1) * 0.5f;
            for (int y = 0; y < N; y++)
            {
                float ay = Mathf.Abs((y - half) / half);
                for (int x = 0; x < N; x++)
                {
                    float ax = Mathf.Abs((x - half) / half);
                    // Crisp 4-point star diamond
                    float d = Mathf.Pow(ax, 0.62f) + Mathf.Pow(ay, 0.62f);
                    float a = Mathf.Clamp01((1.02f - d) * 3.8f);
                    px[y * N + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            s_starSpr = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f);
            return s_starSpr;
        }

        static Sprite GetTowerFadeSprite()
        {
            if (s_towerFadeSpr != null) return s_towerFadeSpr;
            const int W = 4, H = 64;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float v = y / (float)(H - 1); // 0 bottom -> 1 top
                float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(v / 0.34f)); // bottom 34% smoothly dissolves into sky!
                byte ab = (byte)Mathf.RoundToInt(a * 255f);
                for (int x = 0; x < W; x++) px[y * W + x] = new Color32(255, 255, 255, ab);
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            s_towerFadeSpr = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f);
            return s_towerFadeSpr;
        }

        static UnityEngine.UI.Image MakeBox(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Vector2 pivot, Color col, Sprite spr = null)
        {
            var r = UI.Node(name, parent);
            var im = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            if (spr != null) im.sprite = spr;
            im.color = col;
            im.raycastTarget = false;
            UI.Place(r, anchor, pos, size, pivot);
            return im;
        }

        public void Build(RectTransform logo)
        {
            if (built) return;
            built = true;
            logoRt = logo;
            logoBasePos = logo != null ? logo.anchoredPosition : Vector2.zero;

            // Back layer sits behind logoImg inside logoStage
            var back = UI.Node("urbanBack", transform);
            UI.Stretch(back);
            back.SetAsFirstSibling();

            // 1) Soft sunlit warm-sky radial glow behind the logo
            var haloGo = UI.Node("halo", back);
            var haloImg = haloGo.gameObject.AddComponent<UnityEngine.UI.Image>();
            haloImg.sprite = GetHaloSprite();
            haloImg.color = new Color(1f, 0.98f, 0.88f, 0.44f);
            haloImg.raycastTarget = false;
            haloRt = haloGo;
            UI.Place(haloRt, new Vector2(0.5f, 0.5f), new Vector2(0, 2), new Vector2(356, 180), new Vector2(0.5f, 0.5f));

            // 2) Stylized urban metropolis skyline silhouette arc peeking above & flanking "CITY BLAST!"
            var sky = UI.Node("skyline", back);
            UI.Place(sky, new Vector2(0.5f, 0.5f), new Vector2(0, -34), new Vector2(332, 114), new Vector2(0.5f, 0f));
            var towerSpr = GetTowerFadeSprite();

            // 7 architectural towers tuned so even central spire stays cleanly below Top Bar on 393px iPhone!
            var specs = new[]
            {
                new { x = -120f, w = 30f, h = 58f, style = 0, front = false, wc = 2, wr = 2, delay = 0.20f },
                new { x =  -88f, w = 36f, h = 82f, style = 1, front = true,  wc = 3, wr = 3, delay = 0.12f },
                new { x =  -48f, w = 42f, h = 98f, style = 1, front = false, wc = 3, wr = 3, delay = 0.06f },
                new { x =    0f, w = 46f, h = 108f, style = 2, front = true,  wc = 3, wr = 3, delay = 0.00f },
                new { x =   48f, w = 40f, h = 96f, style = 1, front = false, wc = 3, wr = 3, delay = 0.07f },
                new { x =   88f, w = 36f, h = 80f, style = 0, front = true,  wc = 3, wr = 3, delay = 0.14f },
                new { x =  120f, w = 30f, h = 56f, style = 0, front = false, wc = 2, wr = 2, delay = 0.22f },
            };

            Color backBody = new Color(0.18f, 0.45f, 0.80f, 0.34f);
            Color frontBody = new Color(0.14f, 0.38f, 0.72f, 0.44f);
            Color rimHi = new Color(0.86f, 0.97f, 1.00f, 0.55f);
            Color winOn = new Color(1.00f, 0.93f, 0.56f, 0.84f);
            Color winOff = new Color(0.76f, 0.92f, 1.00f, 0.22f);

            int winIdx = 0;
            for (int i = 0; i < specs.Length; i++)
            {
                var sp = specs[i];
                var tRt = UI.Node("t" + i, sky);
                var basePos = new Vector2(sp.x, 0f);
                UI.Place(tRt, new Vector2(0.5f, 0f), basePos, new Vector2(sp.w, sp.h), new Vector2(0.5f, 0f));

                Color bCol = sp.front ? frontBody : backBody;
                MakeBox("body", tRt, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(sp.w, sp.h), new Vector2(0.5f, 0f), bCol, towerSpr);
                // Sunlit left & top architectural cornice rim (gives crisp hybrid-casual depth)
                MakeBox("topRim", tRt, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(sp.w, 2.8f), new Vector2(0.5f, 1f), rimHi);
                MakeBox("leftRim", tRt, new Vector2(0f, 0f), Vector2.zero, new Vector2(2.8f, sp.h), new Vector2(0f, 0f), new Color(rimHi.r, rimHi.g, rimHi.b, 0.35f), towerSpr);

                if (sp.style == 1)
                {
                    MakeBox("crown", tRt, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(sp.w * 0.62f, 8.5f), new Vector2(0.5f, 0f), bCol);
                    MakeBox("crownRim", tRt, new Vector2(0.5f, 1f), new Vector2(0f, 8.5f), new Vector2(sp.w * 0.62f, 2.2f), new Vector2(0.5f, 1f), rimHi);
                }
                else if (sp.style == 2)
                {
                    MakeBox("crown", tRt, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(sp.w * 0.64f, 9f), new Vector2(0.5f, 0f), bCol);
                    MakeBox("tier2", tRt, new Vector2(0.5f, 1f), new Vector2(0f, 9f), new Vector2(sp.w * 0.36f, 6.5f), new Vector2(0.5f, 0f), bCol);
                    MakeBox("spire", tRt, new Vector2(0.5f, 1f), new Vector2(0f, 15.5f), new Vector2(2.6f, 10f), new Vector2(0.5f, 0f), rimHi);
                }

                // Upper visible window grid (twinkling living-city windows!)
                float padX = 6f;
                float stepX = sp.wc > 1 ? (sp.w - padX * 2f) / (sp.wc - 1) : 0f;
                for (int r = 0; r < sp.wr; r++)
                {
                    float wy = sp.h - 10f - r * 11f;
                    if (wy < 22f) break;
                    for (int c = 0; c < sp.wc; c++)
                    {
                        float wx = sp.wc > 1 ? (-sp.w * 0.5f + padX + c * stepX) : 0f;
                        var wImg = MakeBox("w", tRt, new Vector2(0.5f, 0f), new Vector2(wx, wy), new Vector2(5.5f, 6.5f), new Vector2(0.5f, 0.5f), winOff);
                        windows.Add(new WinRec
                        {
                            img = wImg,
                            phase = winIdx * 1.17f + i * 0.63f,
                            speed = 1.05f + (winIdx % 4) * 0.28f,
                            onCol = winOn,
                            offCol = winOff
                        });
                        winIdx++;
                    }
                }

                // 3) Mini Golden Construction Crane perched on right-shoulder tower #5 (echoes the Home diorama crane!)
                if (i == 5)
                {
                    var craneRoot = UI.Node("miniCrane", tRt);
                    UI.Place(craneRoot, new Vector2(0.5f, 1f), new Vector2(8f, 0f), new Vector2(6f, 26f), new Vector2(0.5f, 0f));
                    Color craneGold = new Color(1.00f, 0.84f, 0.28f, 0.92f);
                    Color craneShade = new Color(0.84f, 0.54f, 0.08f, 0.90f);
                    MakeBox("mast", craneRoot, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(4f, 22f), new Vector2(0.5f, 0f), craneGold);
                    MakeBox("mastRim", craneRoot, new Vector2(0.5f, 0f), new Vector2(1.5f, 0f), new Vector2(1.5f, 22f), new Vector2(0.5f, 0f), craneShade);

                    craneJibRt = UI.Node("jib", craneRoot);
                    UI.Place(craneJibRt, new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(44f, 5f), new Vector2(0.28f, 0.5f));
                    MakeBox("arm", craneJibRt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44f, 4f), new Vector2(0.5f, 0.5f), craneGold);
                    MakeBox("cw", craneJibRt, new Vector2(0f, 0.5f), new Vector2(2f, -1f), new Vector2(8f, 6.5f), new Vector2(0f, 0.5f), craneShade);
                    MakeBox("cab", craneJibRt, new Vector2(0.28f, 0.5f), new Vector2(0f, 2f), new Vector2(7f, 6f), new Vector2(0.5f, 0f), new Color(1f, 0.96f, 0.78f, 0.95f));

                    craneHookRt = UI.Node("hookPivot", craneJibRt);
                    UI.Place(craneHookRt, new Vector2(0.88f, 0.5f), new Vector2(0f, -1f), new Vector2(6f, 14f), new Vector2(0.5f, 1f));
                    MakeBox("cable", craneHookRt, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1.5f, 11f), new Vector2(0.5f, 1f), new Color(0.22f, 0.34f, 0.56f, 0.75f));
                    MakeBox("hook", craneHookRt, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(5f, 4f), new Vector2(0.5f, 0f), craneShade);
                }

                towers.Add(new TowerRec
                {
                    rt = tRt,
                    basePos = basePos,
                    delay = sp.delay,
                    phase = i * 0.85f,
                    amp = sp.front ? 2.2f : 1.5f
                });
            }

            // Soft cloud-horizon mist band blending skyline bottom cleanly into the sky behind "BLAST!"
            var mistGo = UI.Node("skyMist", back);
            var mistImg = mistGo.gameObject.AddComponent<UnityEngine.UI.Image>();
            mistImg.sprite = GetCloudFadeSprite();
            mistImg.color = new Color(0.82f, 0.95f, 1.0f, 0.62f);
            mistImg.raycastTarget = false;
            UI.Place(mistGo, new Vector2(0.5f, 0.5f), new Vector2(0, -34), new Vector2(360, 44), new Vector2(0.5f, 0.5f));

            // 4) Crisp festive star sparkles & urban confetti flecks orbiting the logo edges
            var starSpr = GetStarSprite();
            var sparkSpecs = new[]
            {
                new { x = -146f, y =  46f, sz = 16f, col = new Color(1.00f, 0.92f, 0.36f, 0.95f), ang =  0f, ph = 0.0f },
                new { x =  146f, y =  42f, sz = 14f, col = new Color(1.00f, 1.00f, 1.00f, 0.92f), ang = 12f, ph = 1.6f },
                new { x = -114f, y =  72f, sz = 11f, col = new Color(1.00f, 1.00f, 1.00f, 0.88f), ang = 25f, ph = 2.9f },
                new { x =   74f, y =  76f, sz = 13f, col = new Color(1.00f, 0.86f, 0.28f, 0.92f), ang = -8f, ph = 4.1f },
                new { x = -154f, y = -10f, sz = 12f, col = new Color(1.00f, 0.54f, 0.24f, 0.90f), ang = 18f, ph = 5.0f },
                new { x =  154f, y = -16f, sz = 12f, col = new Color(1.00f, 0.88f, 0.32f, 0.90f), ang = -15f, ph = 0.9f },
            };
            for (int i = 0; i < sparkSpecs.Length; i++)
            {
                var ss = sparkSpecs[i];
                var sr = UI.Node("sp" + i, back);
                var si = sr.gameObject.AddComponent<UnityEngine.UI.Image>();
                si.sprite = starSpr;
                si.color = ss.col;
                si.raycastTarget = false;
                var bp = new Vector2(ss.x, ss.y);
                UI.Place(sr, new Vector2(0.5f, 0.5f), bp, new Vector2(ss.sz, ss.sz), new Vector2(0.5f, 0.5f));
                sparks.Add(new SparkRec
                {
                    rt = sr,
                    img = si,
                    basePos = bp,
                    burstDir = bp.normalized,
                    phase = ss.ph,
                    baseAngle = ss.ang,
                    baseScale = 1f
                });
            }

            ApplyFrame(0f, true);
        }

        void OnEnable()
        {
            enableT = Time.unscaledTime;
            if (built) ApplyFrame(0f, Save.D.rm);
        }

        void Update()
        {
            if (!built) return;
            float elapsed = Mathf.Max(0f, Time.unscaledTime - enableT);
            ApplyFrame(elapsed, Save.D.rm);
        }

        static float OutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float u = Mathf.Clamp01(x) - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        void ApplyFrame(float elapsed, bool reduceMotion)
        {
            float t = reduceMotion ? 10f : elapsed;

            // Halo gentle breathe
            if (haloRt != null)
            {
                float hs = reduceMotion ? 1.0f : (1.0f + 0.035f * Mathf.Sin(t * 1.55f));
                haloRt.localScale = new Vector3(hs, hs, 1f);
            }

            // Skyline staggered rise on Home entrance + calm urban wave
            for (int i = 0; i < towers.Count; i++)
            {
                var tw = towers[i];
                if (tw.rt == null) continue;
                float u = reduceMotion ? 1f : Mathf.Clamp01((elapsed - tw.delay) / 0.42f);
                float sy = reduceMotion ? 1f : Mathf.Lerp(0.12f, 1f, OutBack(u));
                float bob = reduceMotion ? 0f : (tw.amp * Mathf.Sin(t * 1.45f + tw.phase));
                tw.rt.localScale = new Vector3(1f, Mathf.Max(0.05f, sy), 1f);
                tw.rt.anchoredPosition = tw.basePos + new Vector2(0f, bob);
            }

            // Twinkling warm city windows (smooth breathing, never harsh flicker)
            for (int i = 0; i < windows.Count; i++)
            {
                var w = windows[i];
                if (w.img == null) continue;
                float s = reduceMotion ? ((i % 3 == 0) ? 0.85f : 0.25f) : (0.5f + 0.5f * Mathf.Sin(t * w.speed + w.phase));
                float lit = Mathf.SmoothStep(0.35f, 0.85f, s);
                w.img.color = Color.Lerp(w.offCol, w.onCol, lit);
            }

            // Mini rooftop crane gentle jib nod + lagged hook pendulum
            if (craneJibRt != null)
            {
                float jibAng = reduceMotion ? 4f : (4f + 3.2f * Mathf.Sin(t * 1.25f));
                craneJibRt.localRotation = Quaternion.Euler(0f, 0f, jibAng);
                if (craneHookRt != null)
                {
                    float hookAng = reduceMotion ? -4f : (-jibAng + 5.5f * Mathf.Sin(t * 1.25f - 0.8f));
                    craneHookRt.localRotation = Quaternion.Euler(0f, 0f, hookAng);
                }
            }

            // Festive sparkles: soft entrance outward pop + gentle twinkle
            for (int i = 0; i < sparks.Count; i++)
            {
                var sp = sparks[i];
                if (sp.rt == null || sp.img == null) continue;
                float u = reduceMotion ? 1f : Mathf.Clamp01(elapsed / 0.45f);
                float pop = reduceMotion ? 0f : ((1f - UI.OutCubic(u)) * -18f);
                float drift = reduceMotion ? 0f : (2.6f * Mathf.Sin(t * 1.9f + sp.phase));
                sp.rt.anchoredPosition = sp.basePos + sp.burstDir * pop + new Vector2(0f, drift);
                float tw = reduceMotion ? 0.85f : (0.55f + 0.45f * Mathf.Sin(t * 2.6f + sp.phase));
                float sc = sp.baseScale * (0.72f + 0.42f * tw);
                sp.rt.localScale = new Vector3(sc, sc, 1f);
                sp.rt.localRotation = Quaternion.Euler(0f, 0f, sp.baseAngle + (reduceMotion ? 0f : 12f * Mathf.Sin(t * 1.4f + sp.phase)));
                var col = sp.img.color;
                col.a = 0.40f + 0.55f * tw;
                sp.img.color = col;
            }

            // Enlarged logo subtle entrance pop + calm floating breath
            if (logoRt != null)
            {
                float u = reduceMotion ? 1f : Mathf.Clamp01(elapsed / 0.34f);
                float sc = reduceMotion ? 1f : Mathf.Lerp(0.90f, 1f, OutBack(u));
                float floatY = reduceMotion ? 0f : (1.5f * Mathf.Sin(t * 1.75f));
                logoRt.localScale = new Vector3(sc, sc, 1f);
                logoRt.anchoredPosition = logoBasePos + new Vector2(0f, floatY);
            }
        }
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

    // U-227: Extends bottom TabBar backdrop into iOS Home Indicator zone while lifting tab icons/labels cleanly above 34 pt safe inset
    public class TabBarSafeFitter : MonoBehaviour
    {
        public RectTransform inner;
        public float baseHeight = 88f;
        public float maxWidth = UI.MaxContentWidth;
        float lastBot = -1f, lastW = -1f;

        void OnEnable() { ApplyNow(); }
        void LateUpdate() { ApplyNow(); }

        public void ApplyNow()
        {
            if (inner == null) return;
            var bar = (RectTransform)transform;
            var parent = bar.parent as RectTransform;
            if (parent == null || Screen.height <= 0) return;

            float scale = Mathf.Max(0.01f, UI.Scale);
            float botInset = Screen.safeArea.yMin / scale;
            // Also mirror simulated SafeColumnFitter bottom inset (e.g. Editor iPhone safe-area QA/uxtour)
            if (botInset < 0.5f)
            {
                var sib = parent.Find("col") as RectTransform;
                if (sib != null && sib.anchorMin.y > 0.001f)
                {
                    float ph = parent.rect.height > 1f ? parent.rect.height : UI.Size.y;
                    botInset = sib.anchorMin.y * ph;
                }
            }
            float pw = parent.rect.width > 1f ? parent.rect.width : UI.Size.x;
            if (Mathf.Abs(botInset - lastBot) < 0.25f && Mathf.Abs(pw - lastW) < 0.5f) return;
            lastBot = botInset;
            lastW = pw;

            bar.sizeDelta = new Vector2(0f, baseHeight + botInset);
            float xInset = pw > maxWidth ? (pw - maxWidth) * 0.5f : 0f;
            inner.anchorMin = Vector2.zero;
            inner.anchorMax = Vector2.one;
            inner.offsetMin = new Vector2(xInset, botInset);
            inner.offsetMax = new Vector2(-xInset, 0f);
        }
    }
}
