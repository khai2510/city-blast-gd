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
        static void ResetStatics() { I = null; homeDotSpr = null; lastActiveTab = -1; lastMapCurLevel = -1; }

        static int lastActiveTab = -1, lastMapCurLevel = -1;
        RectTransform home, map, settings, shop, iapModal, offerModal, dailyModal, chestModal, shopCoinPill, mapSoonRt;
        RectTransform homeCol, homeTabBarRt;
        UIGiftWiggle dailyWiggle;
        Coroutine soonBumpCo;
        SteelChestView homeChestView;
        UnityEngine.UI.Image homeChestPillImg, homeChestGlowImg;
        UnityEngine.UI.Image[] homeChestDots;
        UnityEngine.UI.Text homeChestProgTxt;
        int homeChestProg = -1;
        static Sprite homeDotSpr;
        UnityEngine.UI.Text homeCoins, playLevelTxt, mapCoins, shopCoins, starterTimerTxt, offerChipLabelTxt, offerChipTimerTxt, offerModalTimerTxt;
        UnityEngine.UI.Image playImg, dailyRedDot, offerChipIconImg;
        GameObject offerChipGo;
        string liveOfferId, shopShownOfferId, offerModalId;
        long liveOfferSecs, shopOfferSecs, offerModalSecs;
        float liveOfferRefT, shopOfferRefT, offerModalRefT, homeBuiltW, homeBuiltH;
        // U-338: Cached Map & Shop shells + staggered warmup + live dual-page horizontal tab swipe
        float mapBuiltW, mapBuiltH, shopBuiltW, shopBuiltH;
        string mapBuiltKey, shopDynKey, shopCoinKey;
        RectTransform mapCol, mapNodesLayer, mapTabBarRt;
        UnityEngine.UI.Text mapAreaChipTxt;
        GameObject mapPrevChGo, mapNextChGo, mapPlayBtnGo;
        UISwipeGesture mapSwipeComp;
        Action mapLayoutBottom;
        ScrollRect shopScrollRef;
        RectTransform shopContentRt, shopListHostRt, shopTabBarRt;
        readonly List<GameObject> shopDynItems = new List<GameObject>();
        readonly List<GameObject> shopCoinItems = new List<GameObject>();
        Coroutine tabWarmCo, tabSlideCo;
        int swipeFromTab = -1, swipeNeighborTab = -1;
        // U-319: Home lives pill (livesPill: ic / n / tm / plus); livesSecs = seconds to the next life at livesRefT, 0 = full
        GameObject livesPillGo, livesPlusGo;
        UnityEngine.UI.Text livesNTxt, livesTmTxt;
        long livesSecs; float livesRefT;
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

        Coroutine waitDailyAfterToastCo;   // U-272(1): defer auto Daily Gift until Welcome Back toast finishes

        void ShowHomePick(OfferPick pick)
        {
            if (!AutoCardOk) return;   // U-228(6): Home was left while "AREA N COMPLETE!" ran; the pack waits on the chip / in the Shop
            if (pick.kind == OfferKind.Timed || pick.kind == OfferKind.Piggy)
                ShowOfferModal(pick, "home");
            else if (pick.kind == OfferKind.DailyGift)
            {
                if (UI.BackGiftToastActive)
                {
                    if (waitDailyAfterToastCo != null) StopCoroutine(waitDailyAfterToastCo);
                    waitDailyAfterToastCo = StartCoroutine(WaitBackGiftToastThenDaily());
                    return;
                }
                if (Services.Analytics != null) Services.Analytics.Event("gift_show", new Dictionary<string, object> { { "step", DailyGift7.NextStep(Save.D.shop.gift) } });
                OnDailyTap();
            }
        }

        // U-272(1): Wait for the Welcome Back gift toast to close before auto-opening Daily Gift on Home
        IEnumerator WaitBackGiftToastThenDaily()
        {
            while (UI.BackGiftToastActive)
            {
                if (!AutoCardOk) { waitDailyAfterToastCo = null; yield break; }
                yield return null;
            }
            waitDailyAfterToastCo = null;
            if (!AutoCardOk || dailyModal != null || offerModal != null) yield break;
            if (Services.Analytics != null) Services.Analytics.Event("gift_show", new Dictionary<string, object> { { "step", DailyGift7.NextStep(Save.D.shop.gift) } });
            OnDailyTap();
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
            if (Save.D.rm) Overlays.SpawnK2StaticConfetti(areaBackFx, k, seed: 7, count: 36);
            else Overlays.StartCelebrationFx(areaBackFx, k, confettiCount: 24, fwCount: 2, continuous: true, continuousFireworks: false);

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

            // U-294(2): Rays & halo live at child index 0 (ignoreLayout) so they render strictly BEHIND "Area N Complete!" title while staying centered 0 pt on star cluster
            var raysBack = UI.Node("raysBack", card);
            raysBack.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(raysBack, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            var rays = UI.Img("areaRays", raysBack, "ui-k-well-rays", new Color(1f, 0.90f, 0.56f, 0.48f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            float raySz = (shortScr ? 560f : 680f) * k;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(raySz, raySz));
            rays.gameObject.AddComponent<SlowSpin>();

            var glow = UI.Img("areaGlow", raysBack, "ui-k2-win-glow");
            glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
            float glowSz = (shortScr ? 360f : 430f) * k;
            UI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(glowSz, glowSz));

            // U-287 / U-294(3): K2 4-layer celebratory "Area N Complete!" (title case matching other celebration cards)
            var hdrBox = UI.Node("hdrBox", card);
            float hdrH = (shortScr ? 122f : 146f) * k;
            hdrBox.sizeDelta = new Vector2(412f * k, hdrH);
            var hdrLe = hdrBox.gameObject.AddComponent<LayoutElement>();
            hdrLe.minWidth = hdrLe.preferredWidth = 412f * k; hdrLe.minHeight = hdrLe.preferredHeight = hdrH;
            var h1 = UI.CelebrateTxt("h1", hdrBox, "Area " + area, (shortScr ? 54f : 62f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f);
            UI.Place(h1, new Vector2(0.5f, 1f), new Vector2(0f, -2f * k), new Vector2(400f * k, (shortScr ? 58f : 66f) * k), new Vector2(0.5f, 1f));
            var h2 = UI.CelebrateTxt("h2", hdrBox, "Complete!", (shortScr ? 64f : 74f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f, bestFit: true, minFit: 36);
            UI.Place(h2, new Vector2(0.5f, 0f), new Vector2(0f, 2f * k), new Vector2(408f * k, (shortScr ? 70f : 84f) * k), new Vector2(0.5f, 0f));

            // U-294(3): Vibrant coin-gold 3-star cluster (+20% larger than U-287, brighter than text; raysBack synced 0 pt)
            var starStage = UI.Node("starStage", card);
            float starH = (shortScr ? 208f : 246f) * k;
            starStage.sizeDelta = new Vector2(380f * k, starH);
            var starLe = starStage.gameObject.AddComponent<LayoutElement>();
            starLe.minWidth = starLe.preferredWidth = 380f * k; starLe.minHeight = starLe.preferredHeight = starH;
            var raysSync = raysBack.gameObject.AddComponent<UISyncCenter>();
            raysSync.target = starStage;

            var stL = UI.Img("stL", starStage, "ui-k2-star-gold");
            stL.type = UnityEngine.UI.Image.Type.Simple; stL.preserveAspect = true; stL.raycastTarget = false;
            UI.Place(stL.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-102f * k, -16f * k), new Vector2(98f * k, 98f * k));
            stL.rectTransform.localEulerAngles = new Vector3(0f, 0f, 16f);
            UI.AddIconShadow(stL, -9f * k, 0.44f);
            var stR = UI.Img("stR", starStage, "ui-k2-star-gold");
            stR.type = UnityEngine.UI.Image.Type.Simple; stR.preserveAspect = true; stR.raycastTarget = false;
            UI.Place(stR.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(102f * k, -16f * k), new Vector2(98f * k, 98f * k));
            stR.rectTransform.localEulerAngles = new Vector3(0f, 0f, -16f);
            UI.AddIconShadow(stR, -9f * k, 0.44f);
            var stC = UI.Img("stC", starStage, "ui-k2-star-gold");
            stC.type = UnityEngine.UI.Image.Type.Simple; stC.preserveAspect = true; stC.raycastTarget = false;
            UI.Place(stC.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 12f * k), new Vector2(158f * k, 158f * k));
            UI.AddIconShadow(stC, -11f * k, 0.48f);

            bool nextOpen = App.I == null || LevelLoop.On || area * 10 < App.I.levels.Count;   // U-225: the last area of the build has no next one (U-343: unless the loop is on)
            int subFs = Mathf.Max(22, Mathf.RoundToInt(30f * k));
            var sub = UI.CardTxt("s", card, nextOpen ? "Area " + (area + 1) + " is open!" : "More levels soon!", subFs, C.Hex("#FFF3D6"), TextAnchor.MiddleCenter, C.Hex("#0A1A44"), 3.0f * k, 1.4f * k);
            sub.raycastTarget = false;
            sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 18; sub.resizeTextMaxSize = subFs;
            sub.rectTransform.sizeDelta = new Vector2(380f * k, 42f * k);
            var subLe = sub.gameObject.AddComponent<LayoutElement>();
            subLe.minWidth = subLe.preferredWidth = 380f * k; subLe.minHeight = subLe.preferredHeight = 42f * k;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(card);
            raysSync.SyncNow();

            var tapHint = UI.CardTxt("tapHint", col, "Tap to continue", Mathf.Max(16, Mathf.RoundToInt(22f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A1A44"), 2.4f * k, 1.2f * k);
            tapHint.raycastTarget = false;
            UI.Place(tapHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 44f * k), new Vector2(320f * k, 36f * k), new Vector2(0.5f, 0f));

            if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
            if (!Save.D.rm)
            {
                stL.rectTransform.localScale = Vector3.zero;
                stC.rectTransform.localScale = Vector3.zero;
                stR.rectTransform.localScale = Vector3.zero;
            }

            float t = 0f;
            while (t < AreaCompleteSecs && !skip && ov != null)
            {
                float pk = Mathf.Clamp01(t / Motion.ModalPopIn);
                float s = Save.D.rm ? 1f : Mathf.Lerp(0.84f, 1.0f, Motion.OutBack(pk));
                if (card != null) card.localScale = new Vector3(s, s, 1f);
                if (!Save.D.rm)
                {
                    float sL = Motion.OutBack(Mathf.Clamp01((t - 0.04f) / Motion.AreaStarPopDur));
                    float sC = Motion.OutBack(Mathf.Clamp01((t - (0.04f + Motion.AreaStarStagger)) / Motion.AreaStarPopDur));
                    float sR = Motion.OutBack(Mathf.Clamp01((t - (0.04f + Motion.AreaStarStagger * 2f)) / Motion.AreaStarPopDur));
                    stL.rectTransform.localScale = new Vector3(Mathf.Max(0f, sL), Mathf.Max(0f, sL), 1f);
                    stC.rectTransform.localScale = new Vector3(Mathf.Max(0f, sC), Mathf.Max(0f, sC), 1f);
                    stR.rectTransform.localScale = new Vector3(Mathf.Max(0f, sR), Mathf.Max(0f, sR), 1f);
                }
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            if (cleanup != null) cleanup.RestoreNow();
            if (ov != null) Destroy(ov.gameObject);
            if (areaDone == ov) areaDone = null;
            if (ov == null) yield break;   // Home was left meanwhile (HideAll): the pack waits for the chip / Shop
            ShowHomePick(pick);
        }

        struct ShopItemTile
        {
            public string icon;
            public string label;
            public string subLabel; // U-316(2): short booster name ("Ball", "Net", "Strike")
        }

        static List<ShopItemTile> BuildPackItemTiles(IapDef d)
        {
            var list = new List<ShopItemTile>();
            if (d == null) return list;
            if (d.id == Iap.Piggy.id)
            {
                list.Add(new ShopItemTile { icon = "ic-piggy", label = SyncPiggyBank().ToString("N0") });
                return list;
            }
            if (d.noAds)
            {
                list.Add(new ShopItemTile { icon = "ui-ic-no-ads", label = "Forever" });
                return list;
            }
            if (d.coins > 0) list.Add(new ShopItemTile { icon = "ic-coin-stack", label = d.coins.ToString("N0") });
            if (d.tnt > 0) list.Add(new ShopItemTile { icon = "ic-tnt3", label = "+" + d.tnt });
            // U-333(g): drop booster names under pack item tiles; icon + quantity is self-explanatory
            if (d.ball > 0 && d.boosterEach == 0) list.Add(new ShopItemTile { icon = "ic-ball", label = "×" + d.ball });
            if (d.boosterEach > 0)
            {
                foreach (var b in Boosters.All)
                    if (Boosters.Unlocked(b.key))
                        list.Add(new ShopItemTile { icon = b.icon, label = "×" + d.boosterEach });
            }
            return list;
        }

        static RectTransform BuildK2TileRow(Transform parent, List<ShopItemTile> items, float k, float rowH, float spacingPt = 10f)
        {
            var row = UI.Node("tiles", parent);
            row.sizeDelta = new Vector2(0f, rowH);
            var rle = row.gameObject.AddComponent<LayoutElement>();
            rle.preferredHeight = rowH; rle.minHeight = rowH;
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = spacingPt * k;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;

            int count = items != null ? items.Count : 0;
            int lblFsBase = Mathf.Max(16, Mathf.RoundToInt((count >= 4 ? 21f : 26f) * k));
            int lblFsSub = Mathf.Max(16, Mathf.RoundToInt((count >= 4 ? 19f : 23f) * k));
            int subFs = Mathf.Max(13, Mathf.RoundToInt((count >= 4 ? 13.5f : 14.5f) * k));
            for (int i = 0; i < count; i++)
            {
                var it = items[i];
                bool hasSub = !string.IsNullOrEmpty(it.subLabel);
                var tile = UI.Img("tl" + i, row, "ui-k2-offer-tile");
                tile.raycastTarget = false;
                Overlays.ApplyK1Slice(tile, k);
                var tle = tile.gameObject.AddComponent<LayoutElement>();
                tle.minWidth = 0f; tle.preferredWidth = 0f; tle.flexibleWidth = 1f;

                float icMax = hasSub
                    ? Mathf.Clamp(rowH - 54f * k, 36f * k, (count >= 4 ? 54f : 62f) * k)
                    : Mathf.Clamp(rowH * (count >= 4 ? 0.54f : 0.60f), 40f * k, 68f * k);
                var ic = UI.Img("ic", tile.transform, it.icon);
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, (hasSub ? -5f : -4f) * k), new Vector2(icMax, icMax), new Vector2(0.5f, 1f));
                UI.AddIconShadow(ic, -4f * k, 0.40f);

                int lblFs = hasSub ? lblFsSub : lblFsBase;
                var tx = UI.CardTxt("t", tile.transform, it.label, lblFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#5A2F08"), (hasSub ? 2.8f : 3.2f) * k, (hasSub ? 1.3f : 1.5f) * k);
                tx.raycastTarget = false;
                tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 14; tx.resizeTextMaxSize = lblFs;
                tx.rectTransform.anchorMin = new Vector2(0f, 0f);
                tx.rectTransform.anchorMax = new Vector2(1f, 0f);
                tx.rectTransform.pivot = new Vector2(0.5f, 0f);
                if (hasSub)
                {
                    tx.rectTransform.offsetMin = new Vector2(3f * k, 21f * k);
                    tx.rectTransform.offsetMax = new Vector2(-3f * k, 46f * k);

                    var sub = UI.CardTxt("sub", tile.transform, it.subLabel, subFs, C.Hex("#5A2F08"), TextAnchor.MiddleCenter);
                    sub.font = UI.bodyBold;
                    sub.raycastTarget = false;
                    sub.horizontalOverflow = HorizontalWrapMode.Wrap;
                    sub.verticalOverflow = VerticalWrapMode.Truncate;
                    sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 13; sub.resizeTextMaxSize = subFs;
                    sub.rectTransform.anchorMin = new Vector2(0f, 0f);
                    sub.rectTransform.anchorMax = new Vector2(1f, 0f);
                    sub.rectTransform.pivot = new Vector2(0.5f, 0f);
                    sub.rectTransform.offsetMin = new Vector2(3f * k, 4f * k);
                    sub.rectTransform.offsetMax = new Vector2(-3f * k, 22f * k);
                }
                else
                {
                    // F126: keep outlined bundle counts ("1,500", "4,500", "x2") cleanly inside ui-k2-offer-tile bottom bevel
                    tx.rectTransform.offsetMin = new Vector2(4f * k, 10f * k);
                    tx.rectTransform.offsetMax = new Vector2(-4f * k, 40f * k);
                }
            }
            return row;
        }

        // U-281 (UX 31/12 18:4x #2): Starter / Builder / Master / Piggy offer modal in unified K1/K2 card frame, 88% dark backdrop, 1 recessed K2 tile per item
        void ShowOfferModal(OfferPick pick, string trigger)
        {
            var d = Iap.Get(pick.id);
            if (d == null || !Store.Sellable(d.id)) return;   // U-228: no pack card the store can't sell
            if (offerModal != null) { offerModal.name = "_oldOffer"; offerModal.gameObject.SetActive(false); Destroy(offerModal.gameObject); offerModal = null; }
            offerModalTimerTxt = null; offerModalId = null; offerModalSecs = 0;
            if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", d.id }, { "trigger", trigger }, { "level", Save.D.level + 1 }, { "secs_left", pick.secsLeft } });
            Economy.TrackOfferView(d.id, trigger, Save.D.level + 1);

            float k = Overlays.K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;
            bool isPiggy = d.id == Iap.Piggy.id;
            string summary = isPiggy
                ? "Break your full Piggy Bank for +" + SyncPiggyBank().ToString("N0") + " Coins!"
                : PackItemsLine(d);

            offerModal = UI.Full("offerModal", UI.root);
            offerModal.SetAsLastSibling();
            var cleanup = HideBackdropHudForModal(offerModal.gameObject);
            Overlays.BuildK1Backdrop(offerModal, k, out _, 0.88f);
            var col = UI.SafeColumn("col", offerModal, UI.MaxContentWidth);

            Action closeOffer = () =>
            {
                offerModalTimerTxt = null; offerModalId = null; offerModalSecs = 0;
                if (cleanup != null) cleanup.RestoreNow();
                if (offerModal != null)
                {
                    var go = offerModal.gameObject;
                    var pTr = offerModal.Find("col/panel");
                    offerModal = null;
                    Motion.ModalClose(go, pTr);
                }
            };

            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);
            Overlays.BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            var panel = UI.Img("panel", col, "ui-k-card-blue");
            Overlays.ApplyK1Slice(panel, k);
            Overlays.AttachK1Skyline(panel, k);
            float cardW = 396f * k;
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(cardW, 460f * k));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(24f * k), Mathf.RoundToInt(24f * k), Mathf.RoundToInt(70f * k), Mathf.RoundToInt(32f * k));
            vlg.spacing = (shortScr ? 14f : 18f) * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Arched K1 header plaque
            var header = UI.Img("ribbon", panel.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple;
            header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 44f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(26, Mathf.RoundToInt(42f * k));
            var hTxt = UI.CardTxt("t", header.transform, d.name, hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.2f * k, 2.0f * k);
            hTxt.resizeTextForBestFit = true; hTxt.resizeTextMinSize = 22; hTxt.resizeTextMaxSize = hFs;
            UI.Stretch(hTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            // K1 red/gold Close X button (U-302: 88*k @ (14*k, 55*k) matches PreLevel/Continue/Oops)
            var closeX = UI.Img("close", panel.transform, "ui-k-btn-x");
            closeX.type = UnityEngine.UI.Image.Type.Simple; closeX.preserveAspect = true;
            closeX.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeX.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1f, 1f));
            var closeBtn = closeX.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap");
                if (Services.Analytics != null) Services.Analytics.Event("offer_close", new Dictionary<string, object> { { "id", d.id }, { "trigger", trigger } });
                closeOffer();
            });

            // Cream well with centered hero art + 1 recessed K2 tile per granted item
            var well = Overlays.BuildK0Well(panel.transform, out var wellContent, raysOffsetY: (isPiggy ? 22f : 56f) * k, withRays: true, k: k);
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(8f * k), Mathf.RoundToInt(10f * k));
            wVlg.spacing = 10f * k;
            wVlg.childAlignment = TextAnchor.UpperCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            float heroH = (isPiggy ? 132f : (shortScr ? 112f : 126f)) * k;
            var heroWrap = UI.Node("offerHero", wellContent);
            heroWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = heroH;
            var heroArt = UI.Img("heroArt", heroWrap, OfferHeroSprite(d.id));
            heroArt.type = UnityEngine.UI.Image.Type.Simple; heroArt.preserveAspect = true; heroArt.raycastTarget = false;
            float artSz = isPiggy ? 128f * k : heroH;
            UI.Place(heroArt.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(artSz * 1.18f, artSz));
            UI.AddIconShadow(heroArt, -7f * k, 0.44f);
            var hFloat = heroArt.gameObject.AddComponent<UIIdleFloat>(); hFloat.amplitude = 2.6f * k; hFloat.period = 2.8f;

            if (isPiggy)
            {
                int piggy = SyncPiggyBank();
                var pAmt = UI.CardTxt("pigAmt", wellContent, "+" + piggy.ToString("N0") + " Coins", Mathf.Max(22, Mathf.RoundToInt(30f * k)), C.Hex("#17357D"), TextAnchor.MiddleCenter);
                pAmt.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f * k;

                var pTrack = UI.Img("pigTrack", wellContent, "ui-k2-piggy-track");
                pTrack.raycastTarget = false;
                Overlays.ApplyK1Slice(pTrack, k);
                pTrack.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f * k;
                var pFillHost = UI.Node("fillHost", pTrack.transform);
                UI.Stretch(pFillHost, 5f * k, 5f * k, 5f * k, 5f * k);
                var pFill = UI.Img("fill", pFillHost, "ui-k2-piggy-fill");
                pFill.raycastTarget = false;
                Overlays.ApplyK1Slice(pFill, k);
                pFill.rectTransform.anchorMin = Vector2.zero;
                pFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01((float)piggy / Economy.PiggyCap), 1f);
                pFill.rectTransform.offsetMin = Vector2.zero; pFill.rectTransform.offsetMax = Vector2.zero;
                float pMinFrac = Mathf.Clamp01((float)Economy.PiggyMin / Economy.PiggyCap);
                var pTick = UI.Rect("minTick", pTrack.transform, new Color(1f, 0.98f, 0.88f, 0.55f));
                pTick.raycastTarget = false;
                var ptR = pTick.rectTransform;
                ptR.anchorMin = new Vector2(pMinFrac, 0f); ptR.anchorMax = new Vector2(pMinFrac, 1f);
                ptR.pivot = new Vector2(0.5f, 0.5f); ptR.sizeDelta = new Vector2(2f, -6f * k); ptR.anchoredPosition = Vector2.zero;
                var pBarTxt = UI.CardTxt("t", pTrack.transform, piggy.ToString("N0") + " / " + Economy.PiggyCap.ToString("N0"), Mathf.Max(16, Mathf.RoundToInt(19f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#4A0A30"), 2.4f * k, 1.1f * k);
                UI.Stretch(pBarTxt.rectTransform, 10f * k, 4f * k, 10f * k, 4f * k);
            }
            else
            {
                var tiles = BuildPackItemTiles(d);
                BuildK2TileRow(wellContent, tiles, k, (shortScr ? 110f : 122f) * k, spacingPt: 8f);
            }

            if (pick.kind == OfferKind.Timed && pick.secsLeft > 0)
            {
                int tmFs = Mathf.Max(16, Mathf.RoundToInt(18f * k));
                var tm = UI.CardTxt("tm", wellContent, "Ends " + FormatCountdown(pick.secsLeft), tmFs, C.Hex("#B84404"), TextAnchor.MiddleCenter);
                tm.resizeTextForBestFit = true; tm.resizeTextMinSize = 15; tm.resizeTextMaxSize = tmFs;
                tm.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f * k;
                offerModalTimerTxt = tm;
                offerModalId = d.id;
                offerModalSecs = pick.secsLeft;
                offerModalRefT = Time.realtimeSinceStartup;
            }

            var wellCsf = well.gameObject.AddComponent<ContentSizeFitter>();
            wellCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            wellCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var wellV = well.gameObject.AddComponent<VerticalLayoutGroup>();
            wellV.padding = new RectOffset(Mathf.RoundToInt(8f * k), Mathf.RoundToInt(8f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(12f * k));
            wellV.childControlWidth = true; wellV.childControlHeight = true;
            wellV.childForceExpandWidth = true; wellV.childForceExpandHeight = false;

            float buyH = (shortScr ? 98f : 112f) * k;
            var buyWrap = UI.Node("buyWrap", panel.transform);
            buyWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = buyH;
            var buy = UI.Btn("buyOffer", buyWrap, "ui-k-btn-green", null, 0, () =>
            {
                closeOffer();
                RequestIapPurchase(d.id, d.name, summary);
            });
            if (buy.targetGraphic is UnityEngine.UI.Image buyIm) Overlays.ApplyK1Slice(buyIm, k);
            UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(336f * k, buyH));
            int prFs = Mathf.Max(26, Mathf.RoundToInt(40f * k));
            var buyT = UI.CardTxt("t", buy.transform, Store.Price(d.id), prFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 4.2f * k, 2.0f * k);
            // F124: 48*k inset reserves 4.2*k stroke so long VND prices stay >= 13.0% padded inside 336*k modal CTA
            UI.Stretch(buyT.rectTransform, 48f * k, 22f * k, 48f * k, 14f * k);
            FitPrice(buyT);
            UISheenSweep.Attach(buy.transform, 10f * k, 42f * k, 180f * k);

            Motion.ModalOpen(panel.transform);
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

        // U-239(2): Distinct hero art for Starter / Builder / Master / Piggy offers
        static string OfferHeroSprite(string id)
        {
            if (id == Iap.Piggy.id) return "ic-piggy";
            if (id == Iap.Progress1.id) return "offer-builder-hero";
            if (id == Iap.Progress2.id) return "offer-master-hero";
            return "offer-starter-hero";
        }

        static string FormatCountdown(long secs)
        {
            if (secs <= 0) return "0m 00s";
            long h = secs / 3600;
            long m = (secs % 3600) / 60;
            long s = secs % 60;
            // U-322(g): compact competitor-style countdown ("47h 59m" / "12m 34s") so sub-pills stay >= 13 pt & crisp
            if (h > 0) return string.Format(CultureInfo.InvariantCulture, "{0}h {1:00}m", h, m);
            return string.Format(CultureInfo.InvariantCulture, "{0}m {1:00}s", m, s);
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
            int prevTab = lastActiveTab;
            lastActiveTab = 1;
            HideAll();
            AudioMan.I.Music("menu");
            EnsureHomeBuilt();
            home.gameObject.SetActive(true);
            home.SetAsLastSibling();
            Refresh();
            if (prevTab >= 0 && prevTab != 1)
            {
                var actIc = homeTabBarRt != null ? homeTabBarRt.Find("inner/tab1/ic") as RectTransform : null;
                Motion.TabEnter(homeCol, actIc, 1 > prevTab ? 1f : -1f);
            }
            ScheduleTabWarmup();
        }

        void EnsureHomeBuilt()
        {
            if (home != null && (Mathf.Abs(UI.Size.x - homeBuiltW) > 1f || Mathf.Abs(UI.Size.y - homeBuiltH) > 1f))
            {
                home.name = "_oldHome";
                home.gameObject.SetActive(false);
                home.SetParent(null, false);
                Destroy(home.gameObject);
                home = null;
                homeCol = null;
                homeTabBarRt = null;
                dailyWiggle = null;
                homeRefresher = null;
            }
            if (home == null) BuildHome();
        }

        static void ClearChildrenImmediateSafe(Transform host)
        {
            if (host == null) return;
            for (int i = host.childCount - 1; i >= 0; i--)
            {
                var ch = host.GetChild(i);
                ch.gameObject.SetActive(false);
                ch.SetParent(null, false);
                Destroy(ch.gameObject);
            }
        }

        static void DestroyAndDetachList(List<GameObject> items)
        {
            if (items == null) return;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var go = items[i];
                if (go == null) continue;
                go.SetActive(false);
                go.transform.SetParent(null, false);
                Destroy(go);
            }
            items.Clear();
        }

        void StopTabTransitions()
        {
            if (tabWarmCo != null) { StopCoroutine(tabWarmCo); tabWarmCo = null; }
            if (tabSlideCo != null) { UI.Stop(tabSlideCo); tabSlideCo = null; }
            swipeFromTab = -1;
            swipeNeighborTab = -1;
            if (home != null) home.anchoredPosition = Vector2.zero;
            if (map != null) map.anchoredPosition = Vector2.zero;
            if (shop != null) shop.anchoredPosition = Vector2.zero;
        }

        void ScheduleTabWarmup()
        {
            if (tabWarmCo != null) { StopCoroutine(tabWarmCo); tabWarmCo = null; }
            if (!gameObject.activeInHierarchy) return;
            tabWarmCo = StartCoroutine(WarmupTabsRoutine());
        }

        IEnumerator WarmupTabsRoutine()
        {
            // Yield 2 frames so Home finishes its first render with 0 added latency
            yield return null;
            yield return null;
            if (!HomeVisible) { tabWarmCo = null; yield break; }

            // Slice 1: Map static shell
            if (map == null || Mathf.Abs(UI.Size.x - mapBuiltW) > 1f || Mathf.Abs(UI.Size.y - mapBuiltH) > 1f)
            {
                EnsureMapShell();
                yield return null;
                if (!HomeVisible) { tabWarmCo = null; yield break; }
            }

            // Slice 2: Map level nodes & CTA
            if (map != null && mapBuiltKey != ComputeMapKey())
            {
                RebuildMapDynamic(out _, out _, out _);
                yield return null;
                if (!HomeVisible) { tabWarmCo = null; yield break; }
            }

            // Slice 3: Shop static shell + hero
            if (shop == null || Mathf.Abs(UI.Size.x - shopBuiltW) > 1f || Mathf.Abs(UI.Size.y - shopBuiltH) > 1f)
            {
                EnsureShopShell();
                yield return null;
                if (!HomeVisible) { tabWarmCo = null; yield break; }
            }

            // Slice 4: Shop dynamic offers / bundles / boosters (read-only Live check, no Save.Write)
            if (shop != null)
            {
                var liveOffer = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                if (shopDynKey != ComputeShopDynKey(liveOffer))
                {
                    RebuildShopDynamic(liveOffer, trackOfferShow: false);
                    yield return null;
                    if (!HomeVisible) { tabWarmCo = null; yield break; }
                }
            }

            // Slice 5: Shop coin packs + footer
            if (shop != null && shopCoinKey != ComputeShopCoinKey())
            {
                RebuildShopCoinsAndFooter();
            }
            tabWarmCo = null;
        }

        RectTransform TabRootOf(int tab)
        {
            if (tab == 0) return shop;
            if (tab == 1) return home;
            if (tab == 2) return map;
            return null;
        }

        RectTransform TabBarOf(int tab)
        {
            if (tab == 0) return shopTabBarRt;
            if (tab == 1) return homeTabBarRt;
            if (tab == 2) return mapTabBarRt;
            return null;
        }

        RectTransform PrepareTabForSwipe(int tab)
        {
            if (tab == 1)
            {
                EnsureHomeBuilt();
                if (home != null)
                {
                    home.gameObject.SetActive(true);
                    Refresh();
                }
                return home;
            }
            if (tab == 2)
            {
                mapChapterOffset = 0;
                EnsureMapShell();
                RebuildMapDynamic(out _, out _, out _);
                if (map != null)
                {
                    map.gameObject.SetActive(true);
                    if (mapCoins != null) mapCoins.text = Save.D.coins.ToString("N0");
                }
                return map;
            }
            if (tab == 0)
            {
                var shopOffer = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                EnsureShopShell();
                bool wasActive = shop != null && shop.gameObject.activeSelf;
                RebuildShopDynamic(shopOffer, trackOfferShow: false);
                RebuildShopCoinsAndFooter();
                if (shop != null)
                {
                    shop.gameObject.SetActive(true);
                    if (shopCoins != null) shopCoins.text = Save.D.coins.ToString("N0");
                    if (!wasActive && shopScrollRef != null)
                    {
                        shopScrollRef.StopMovement();
                        shopScrollRef.verticalNormalizedPosition = 1f;
                    }
                }
                return shop;
            }
            return null;
        }

        // U-338(b): Interactive side-by-side tab drag — neighbor page is immediately visible next to the finger (zero blank gap, zero mixed backgrounds)
        void OnTabHorizDrag(int fromTab, float dxPt)
        {
            bool interruptedSlide = tabSlideCo != null;
            if (tabSlideCo != null) { UI.Stop(tabSlideCo); tabSlideCo = null; }
            if (tabWarmCo != null) { StopCoroutine(tabWarmCo); tabWarmCo = null; }
            var fromRt = TabRootOf(fromTab);
            if (fromRt == null) return;
            float pageW = Mathf.Max(320f, UI.Size.x);
            int wantNeighbor = dxPt > 0.5f ? fromTab - 1 : (dxPt < -0.5f ? fromTab + 1 : -1);
            if (interruptedSlide)
            {
                for (int t = 0; t <= 2; t++)
                {
                    if (t == fromTab || t == wantNeighbor) continue;
                    var other = TabRootOf(t);
                    if (other != null && other.gameObject.activeSelf) { other.anchoredPosition = Vector2.zero; other.gameObject.SetActive(false); }
                }
                if (swipeNeighborTab != wantNeighbor) swipeNeighborTab = -1;
            }
            swipeFromTab = fromTab;

            if (wantNeighbor < 0 || wantNeighbor > 2)
            {
                if (swipeNeighborTab >= 0 && swipeNeighborTab != fromTab)
                {
                    var oldN = TabRootOf(swipeNeighborTab);
                    if (oldN != null) { oldN.anchoredPosition = Vector2.zero; oldN.gameObject.SetActive(false); }
                    swipeNeighborTab = -1;
                }
                fromRt.anchoredPosition = new Vector2(UISwipeGesture.RubberBand(dxPt, 140f), 0f);
                return;
            }

            if (swipeNeighborTab != wantNeighbor)
            {
                if (swipeNeighborTab >= 0 && swipeNeighborTab != fromTab)
                {
                    var oldN = TabRootOf(swipeNeighborTab);
                    if (oldN != null) { oldN.anchoredPosition = Vector2.zero; oldN.gameObject.SetActive(false); }
                }
                PrepareTabForSwipe(wantNeighbor);
                swipeNeighborTab = wantNeighbor;
            }

            var nbRt = TabRootOf(wantNeighbor);
            float clamped = Mathf.Clamp(dxPt, -pageW, pageW);
            fromRt.anchoredPosition = new Vector2(clamped, 0f);
            if (nbRt != null)
            {
                if (!nbRt.gameObject.activeSelf) nbRt.gameObject.SetActive(true);
                float nbOff = wantNeighbor > fromTab ? pageW : -pageW;
                nbRt.anchoredPosition = new Vector2(clamped + nbOff, 0f);
            }
        }

        void OnTabHorizEnd(int fromTab, float dxPt, float velXPt)
        {
            if (tabSlideCo != null) { UI.Stop(tabSlideCo); tabSlideCo = null; }
            var fromRt = TabRootOf(fromTab);
            if (fromRt == null) { swipeFromTab = -1; swipeNeighborTab = -1; return; }
            float pageW = Mathf.Max(320f, UI.Size.x);
            float thresh = Mathf.Max(68f, pageW * 0.22f);
            bool rm = Save.D != null && Save.D.rm;

            int targetTab = -1;
            if (fromTab < 2 && (dxPt < -thresh || (velXPt < -420f && dxPt < -22f))) targetTab = fromTab + 1;
            else if (fromTab > 0 && (dxPt > thresh || (velXPt > 420f && dxPt > 22f))) targetTab = fromTab - 1;

            if (targetTab >= 0)
            {
                // Hide any opposite neighbor if direction reversed right before release
                if (swipeNeighborTab >= 0 && swipeNeighborTab != targetTab && swipeNeighborTab != fromTab)
                {
                    var wrongN = TabRootOf(swipeNeighborTab);
                    if (wrongN != null) { wrongN.anchoredPosition = Vector2.zero; wrongN.gameObject.SetActive(false); }
                }
                var toRt = PrepareTabForSwipe(targetTab);
                if (toRt == null) { fromRt.anchoredPosition = Vector2.zero; swipeFromTab = -1; swipeNeighborTab = -1; return; }

                if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                lastActiveTab = targetTab;

                if (targetTab == 0)
                {
                    var shopOffer = OfferTiming.Open(ref Save.D.shop.offer, OfferNow(false));
                    Save.Write();
                    RebuildShopDynamic(shopOffer, trackOfferShow: true);
                    int unlockedBoosterCount = 0;
                    foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) unlockedBoosterCount++;
                    if (Services.Analytics != null) Services.Analytics.Event("shop_view", new Dictionary<string, object> { { "level", Save.D.level + 1 }, { "coins", Save.D.coins }, { "boosters_open", unlockedBoosterCount } });
                }
                else if (targetTab == 1)
                {
                    AudioMan.I.Music("menu");
                    Refresh();
                }

                float sideSign = targetTab > fromTab ? 1f : -1f; // target starts at +pageW (Map) or -pageW (Shop)
                float fromStart = fromRt.anchoredPosition.x;
                float toStart = (swipeNeighborTab == targetTab) ? toRt.anchoredPosition.x : (fromStart + sideSign * pageW);
                float fromEnd = -sideSign * pageW;
                swipeFromTab = -1;
                swipeNeighborTab = -1;

                Action finishCommit = () =>
                {
                    tabSlideCo = null;
                    if (fromRt != null) { fromRt.anchoredPosition = Vector2.zero; fromRt.gameObject.SetActive(false); }
                    if (toRt != null) { toRt.anchoredPosition = Vector2.zero; toRt.SetAsLastSibling(); }
                    if (targetTab != 0) shopShownOfferId = null;
                    var tb = TabBarOf(targetTab);
                    var actIc = tb != null ? tb.Find("inner/tab" + targetTab + "/ic") as RectTransform : null;
                    if (actIc != null && !rm) UI.Bump(actIc, 1.16f, 0.22f);
                    if (targetTab == 1) ScheduleTabWarmup();
                };

                if (rm)
                {
                    finishCommit();
                    return;
                }

                // Prevent 1-frame overlap flash at (0,0) when committing from a 1-frame flick without prior OnTabHorizDrag
                toRt.anchoredPosition = new Vector2(toStart, 0f);
                tabSlideCo = UI.Run(UI.Tween(0.20f, u =>
                {
                    float e = Motion.OutCubic(u);
                    if (fromRt != null) fromRt.anchoredPosition = new Vector2(Mathf.Lerp(fromStart, fromEnd, e), 0f);
                    if (toRt != null) toRt.anchoredPosition = new Vector2(Mathf.Lerp(toStart, 0f, e), 0f);
                    if (u >= 0.999f) finishCommit();
                }));
            }
            else
            {
                int nbTab = swipeNeighborTab;
                var nbRt = (nbTab >= 0 && nbTab != fromTab) ? TabRootOf(nbTab) : null;
                float fromStart = fromRt.anchoredPosition.x;
                float nbStart = nbRt != null ? nbRt.anchoredPosition.x : 0f;
                float nbEnd = nbTab > fromTab ? pageW : -pageW;
                swipeFromTab = -1;
                swipeNeighborTab = -1;

                Action finishCancel = () =>
                {
                    tabSlideCo = null;
                    if (fromRt != null) fromRt.anchoredPosition = Vector2.zero;
                    if (nbRt != null) { nbRt.anchoredPosition = Vector2.zero; nbRt.gameObject.SetActive(false); }
                };

                if (rm || Mathf.Abs(fromStart) < 0.5f)
                {
                    finishCancel();
                    return;
                }

                tabSlideCo = UI.Run(UI.Tween(0.18f, u =>
                {
                    float e = Motion.OutCubic(u);
                    if (fromRt != null) fromRt.anchoredPosition = new Vector2(Mathf.Lerp(fromStart, 0f, e), 0f);
                    if (nbRt != null) nbRt.anchoredPosition = new Vector2(Mathf.Lerp(nbStart, nbEnd, e), 0f);
                    if (u >= 0.999f) finishCancel();
                }));
            }
        }

        public void HideAll()
        {
            StopTabTransitions();
            if (waitDailyAfterToastCo != null) { StopCoroutine(waitDailyAfterToastCo); waitDailyAfterToastCo = null; }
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
        // U-343: never with LevelLoop.On (past the last level the loop gives the next one)
        static bool PastLast { get { return !LevelLoop.On && App.I != null && App.I.levels.Count > 0 && Save.D.level >= App.I.levels.Count; } }
        public RectTransform HomeCoinPill;
        // U-272(1): exact Home sky-gap anchor below CITY BLAST! logo and clear width between left/right hex rails
        public float HomeLogoBottomCss { get; private set; }
        public float HomeBannerClearWidthCss { get; private set; }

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

            // U-338(b): Clip oversized PlateCover backdrop/diorama strictly to this screen's rect so sliding pages never bleed backgrounds
            var homeBgClip = UI.Full("bgClip", home);
            homeBgClip.gameObject.AddComponent<RectMask2D>();

            // Full-bleed atmospheric backdrop (covers wide tablets cleanly; U-113 brighter sunlit sky tint)
            var backdrop = UI.Img("backdrop", homeBgClip, "Home/e1-plate-864x1536", new Color(0.88f, 0.95f, 1f, 1f));
            backdrop.type = UnityEngine.UI.Image.Type.Simple;
            backdrop.raycastTarget = false;
            backdrop.rectTransform.anchorMin = backdrop.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            backdrop.rectTransform.sizeDelta = new Vector2(864, 1536);
            backdrop.gameObject.AddComponent<PlateCover>().alwaysCover = true;

            // Main sunlit 4-way diorama plate
            var plate = UI.Node("plate", homeBgClip);
            plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 0.5f);
            plate.pivot = new Vector2(0.5f, 0.5f);
            plate.sizeDelta = new Vector2(864, 1536);
            plate.gameObject.AddComponent<PlateCover>();

            var bg = UI.Img("bg", plate, "Home/e1-plate-864x1536");
            bg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Stretch(bg.rectTransform);
            bg.raycastTarget = true;

            // U-305 Batch 2: Subtle sunlit ambient motion (drifting sky clouds, swaying rooftop pennant, soft window glints; RM-safe)
            UIHomeAmbient.Attach(plate);

            // U-285 K1 subtle top sky contrast & edge framing vignette (mk.py line 25)
            var vig = UI.Img("vignette", home, "ui-k-home-vignette");
            vig.type = UnityEngine.UI.Image.Type.Simple;
            vig.raycastTarget = false;
            UI.Stretch(vig.rectTransform);

            // Safe foreground column
            var col = UI.SafeColumn("col", home, UI.MaxContentWidth);
            homeCol = col;

            // ---------------- TOP BAR (U-285 K1 + U-333 22:45: drop Area progress pill — livesPill moves into its top-bar slot beside Coins) ----------------
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1);
            top.anchorMax = new Vector2(1, 1);
            top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -topOff);
            top.sizeDelta = new Vector2(0, 70f * ks);

            // 70x70 gold-rimmed builder portrait (opens City Map; aligned to y=36*ks visible center)
            var avRoot = UI.Node("avatar", top);
            UI.Place(avRoot, new Vector2(0, 1), new Vector2(14f * ks, -1.15f * ks), new Vector2(70f * ks, 70f * ks), new Vector2(0, 1));
            var avHit = avRoot.gameObject.AddComponent<UnityEngine.UI.Image>();
            avHit.color = new Color(0, 0, 0, 0);
            var avBtn = avRoot.gameObject.AddComponent<UnityEngine.UI.Button>();
            avBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            avBtn.gameObject.AddComponent<UIPressSpring>();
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
            UI.Place(avImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -4.5f * ks), new Vector2(84f * ks, 84f * ks));

            var avRim = UI.Img("rim", avRoot, "ui-k-home-avatar-rim");
            avRim.type = UnityEngine.UI.Image.Type.Simple; avRim.raycastTarget = false;
            UI.Place(avRim.rectTransform, new Vector2(0, 1), new Vector2(-5f * ks, 5.25f * ks), new Vector2(80f * ks, 86f * ks), new Vector2(0, 1));

            // 124x59 gold-rimmed cream Coin Wallet + 48 coin + green "+" (left-anchored & positioned dynamically with exact equal top-bar gaps; shifts left next to avatar on L1-L19)
            var coinPill = UI.Img("coinPill", top, "ui-k-home-pill-cream");
            Overlays.ApplyK1Slice(coinPill, ks);
            HomeCoinPill = coinPill.rectTransform;
            UI.Place(HomeCoinPill, new Vector2(0, 1), new Vector2(108.3f * ks, -9f * ks), new Vector2(124f * ks, 59f * ks), new Vector2(0, 1));
            var coinPillBtn = coinPill.gameObject.AddComponent<UnityEngine.UI.Button>();
            coinPillBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            coinPillBtn.gameObject.AddComponent<UIPressSpring>();
            coinPillBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowShop(); });

            int coinFs = Mathf.Max(16, Mathf.RoundToInt(22f * ks));
            homeCoins = UI.CardTxt("n", HomeCoinPill, Save.D.coins.ToString("N0"), coinFs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            homeCoins.raycastTarget = false;
            homeCoins.resizeTextForBestFit = true; homeCoins.resizeTextMinSize = 13; homeCoins.resizeTextMaxSize = coinFs;
            UI.Stretch(homeCoins.rectTransform, 36f * ks, 15f * ks, 12f * ks, 9f * ks);

            var coinIc = UI.Img("ic", HomeCoinPill, "ic-coin-gold");
            coinIc.type = UnityEngine.UI.Image.Type.Simple; coinIc.preserveAspect = true; coinIc.raycastTarget = false;
            UI.Place(coinIc.rectTransform, new Vector2(0, 0.5f), new Vector2(-12f * ks, 3f * ks), new Vector2(48f * ks, 48f * ks), new Vector2(0, 0.5f));

            // Green "+" badge with >= 44pt invisible hit target (Lead 23:22: explicit (0.5,0.5) pivot, same 24pt size & corner pos as heart "+", flush inside bottom rim)
            var plusHit = UI.Node("plus", HomeCoinPill);
            UI.Place(plusHit, new Vector2(0, 0.5f), new Vector2(24f * ks, -9.5f * ks), new Vector2(Mathf.Max(44f, 44f * ks), Mathf.Max(44f, 44f * ks)), new Vector2(0.5f, 0.5f));
            var plusHitImg = plusHit.gameObject.AddComponent<UnityEngine.UI.Image>();
            plusHitImg.color = new Color(0, 0, 0, 0);
            var plusBtn = plusHit.gameObject.AddComponent<UnityEngine.UI.Button>();
            plusBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            plusBtn.gameObject.AddComponent<UIPressSpring>();
            plusBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowShop(); });
            var plusVis = UI.Img("vis", plusHit, "ui-k-home-btn-plus");
            plusVis.type = UnityEngine.UI.Image.Type.Simple; plusVis.preserveAspect = true; plusVis.raycastTarget = false;
            UI.Place(plusVis.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24f * ks, 24f * ks), new Vector2(0.5f, 0.5f));

            // 62x68 gold-rimmed blue Settings gear button (symmetric outer margin & exact y=36*ks visible center with avatar/pills; VI-TRI #13)
            var gearBg = UI.Img("gear", top, "ui-k-home-gear-frame");
            gearBg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Place(gearBg.rectTransform, new Vector2(1, 1), new Vector2(-9.25f * ks, -4.75f * ks), new Vector2(62f * ks, 68f * ks), new Vector2(1, 1));
            var gearBtn = gearBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            gearBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            gearBtn.gameObject.AddComponent<UIPressSpring>();
            gearBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); ShowSettings(null); });
            var gearIc = UI.Img("ic", gearBg.transform, "ui-ic-white-gear");
            gearIc.type = UnityEngine.UI.Image.Type.Simple; gearIc.preserveAspect = true; gearIc.raycastTarget = false;
            UI.Place(gearIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2.7f * ks), new Vector2(36f * ks, 36f * ks));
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
            logoFloat.amplitude = 1.8f * ks; logoFloat.period = 3.8f;

            // ---------------- U-319 + U-333 (22:45) / U-320: LIVES PILL IN TOP BAR BESIDE COINS ----------------
            // Kept as direct child of col ("home/col/livesPill") so u319.cs path stays 100% intact, positioned evenly between avatar and coinPill.
            var livesPill = UI.Img("livesPill", col, "ui-k-home-pill-cream");
            Overlays.ApplyK1Slice(livesPill, ks);
            var livesPillRt = livesPill.rectTransform;
            UI.Place(livesPillRt, new Vector2(0f, 1f), new Vector2(108.1f * ks, -(topOff + 9f * ks)), new Vector2(112f * ks, 59f * ks), new Vector2(0f, 1f));
            livesPillGo = livesPill.gameObject;
            var livesBtn = livesPillGo.AddComponent<UnityEngine.UI.Button>();
            livesBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            livesBtn.gameObject.AddComponent<UIPressSpring>();
            livesBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); OnLivesTap(); });
            var livesIc = UI.Img("ic", livesPillRt, "ic-heart");
            livesIc.type = UnityEngine.UI.Image.Type.Simple; livesIc.preserveAspect = true; livesIc.raycastTarget = false;
            UI.Place(livesIc.rectTransform, new Vector2(0f, 0.5f), new Vector2(-12f * ks, 3f * ks), new Vector2(48f * ks, 48f * ks), new Vector2(0f, 0.5f));
            int livesNFs = Mathf.Max(16, Mathf.RoundToInt(21f * ks));
            livesNTxt = UI.CardTxt("n", livesIc.transform, Lives.Max.ToString(), livesNFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#8B0E0A"), 2.4f * ks, 1.2f * ks);
            livesNTxt.raycastTarget = false;
            UI.Stretch(livesNTxt.rectTransform, 0f, 4f * ks, 0f, 0f);
            int livesTmFs = Mathf.Max(14, Mathf.RoundToInt(20f * ks));
            livesTmTxt = UI.CardTxt("tm", livesPillRt, "Full", livesTmFs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            livesTmTxt.raycastTarget = false;
            livesTmTxt.resizeTextForBestFit = true; livesTmTxt.resizeTextMinSize = 12; livesTmTxt.resizeTextMaxSize = livesTmFs;
            UI.Stretch(livesTmTxt.rectTransform, 36f * ks, 15f * ks, 12f * ks, 9f * ks);
            var livesPlus = UI.Img("plus", livesPillRt, "ui-k-home-btn-plus");
            livesPlus.type = UnityEngine.UI.Image.Type.Simple; livesPlus.preserveAspect = true; livesPlus.raycastTarget = false;
            UI.Place(livesPlus.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f * ks, -9.5f * ks), new Vector2(24f * ks, 24f * ks), new Vector2(0.5f, 0.5f));
            livesPlusGo = livesPlus.gameObject;
            livesPillGo.SetActive(false);

            // ---------------- SIDE HEXAGONAL BADGES (U-355: compact ~18%W 80x86 hex, icons pop 15-20% over top rim while sides/bottom stay inside) ----------------
            float yTopHex = 296f * ks + sideShift;
            float yBotHex = 434f * ks + sideShift;

            // Left Top: Chest + 5-dot sub-pill (U-355: 80x86 hex, chest lid pops ~16% above top rim)
            var chestSideGo = HomeHexBadge(col, "Chest", null, false, ks, new Vector2(0, 1), new Vector2(10f * ks, -yTopHex), new Vector2(0, 1), 84f, Vector2.zero, false, OnChestTap, out _);
            homeChestGlowImg = UI.Img("chestGlow4", chestSideGo.transform, "chest-steel-glow", new Color(1f, 0.90f, 0.36f, 0.92f));
            homeChestGlowImg.type = UnityEngine.UI.Image.Type.Simple; homeChestGlowImg.preserveAspect = true; homeChestGlowImg.raycastTarget = false;
            UI.Place(homeChestGlowImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -31f * ks), new Vector2(80f * ks, 80f * ks), new Vector2(0.5f, 0.5f));
            homeChestGlowImg.transform.SetSiblingIndex(1);
            homeChestGlowImg.gameObject.SetActive(false);

            homeChestView = SteelChestView.Create(chestSideGo.transform, 82f * ks);
            UI.Place(homeChestView.root, new Vector2(0.5f, 1f), new Vector2(0f, -27f * ks), new Vector2(82f * ks, 82f * ks), new Vector2(0.5f, 0.5f));
            homeChestView.transform.SetSiblingIndex(2);
            homeChestView.SetState(Save.D.level % Economy.ChestEvery, Economy.ChestEvery);

            homeChestPillImg = UI.Img("chestProgPill", chestSideGo.transform, "ui-k-hex-subpill");
            homeChestPillImg.raycastTarget = false;
            Overlays.ApplyK1Slice(homeChestPillImg, ks);
            UI.Place(homeChestPillImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -75f * ks), new Vector2(88f * ks, 21f * ks), new Vector2(0.5f, 1f));
            var cDotRow = UI.Node("dots", homeChestPillImg.transform);
            UI.Stretch(cDotRow, 6f * ks, 2.5f * ks, 6f * ks, 2.5f * ks);
            var cDotHlg = cDotRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            cDotHlg.spacing = 1.6f * ks; cDotHlg.childAlignment = TextAnchor.MiddleCenter;
            cDotHlg.childControlWidth = false; cDotHlg.childControlHeight = false;
            cDotHlg.childForceExpandWidth = false; cDotHlg.childForceExpandHeight = false;
            var dotSpr = GetHomeDotSprite();
            homeChestDots = new UnityEngine.UI.Image[Economy.ChestEvery];
            for (int di = 0; di < Economy.ChestEvery; di++)
            {
                var dGo = new GameObject("d" + di, typeof(RectTransform), typeof(UnityEngine.UI.Image));
                dGo.transform.SetParent(cDotRow, false);
                var dRt = (RectTransform)dGo.transform;
                dRt.sizeDelta = new Vector2(6.2f * ks, 6.2f * ks);
                var dImg = dGo.GetComponent<UnityEngine.UI.Image>();
                dImg.sprite = dotSpr;
                dImg.raycastTarget = false;
                homeChestDots[di] = dImg;
            }
            var cSp = UI.Node("sp", cDotRow);
            cSp.sizeDelta = new Vector2(2.5f * ks, 2f * ks);
            int cpFs = Mathf.Max(12, Mathf.RoundToInt(12f * ks));
            homeChestProgTxt = UI.CardTxt("cnt", cDotRow, "0/" + Economy.ChestEvery, cpFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter);
            homeChestProgTxt.raycastTarget = false;
            homeChestProgTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            homeChestProgTxt.rectTransform.sizeDelta = new Vector2(23f * ks, 15f * ks);
            SyncHomeChestProgress(Save.D.level % Economy.ChestEvery);

            // Left Bottom: Starter / Builder / Master amber hex + countdown sub-pill (U-355: 80x86 hex, hero pops ~16% above top rim)
            offerChipGo = HomeHexBadge(col, "Starter", "offer-starter-hero", true, ks, new Vector2(0, 1), new Vector2(10f * ks, -yBotHex), new Vector2(0, 1), 84f, new Vector2(0f, 18f), false, () =>
            {
                var live = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                if (live.kind != OfferKind.Timed) { Refresh(); return; }
                if (Services.Analytics != null) Services.Analytics.Event("offer_open", new Dictionary<string, object> { { "id", live.id }, { "from", "chip" } });
                ShowOfferModal(live, "chip");
            }, out _);
            offerChipLabelTxt = null;
            offerChipIconImg = offerChipGo.transform.Find("ic")?.GetComponent<UnityEngine.UI.Image>();
            var ocTimerPill = UI.Img("timerPill", offerChipGo.transform, "ui-k-hex-subpill");
            ocTimerPill.raycastTarget = false;
            Overlays.ApplyK1Slice(ocTimerPill, ks);
            UI.Place(ocTimerPill.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -75f * ks), new Vector2(84f * ks, 22f * ks), new Vector2(0.5f, 1f));
            int tmFs = Mathf.Max(12, Mathf.RoundToInt(13f * ks));
            offerChipTimerTxt = UI.CardTxt("tm", ocTimerPill.transform, "", tmFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter);
            offerChipTimerTxt.raycastTarget = false;
            offerChipTimerTxt.resizeTextForBestFit = true; offerChipTimerTxt.resizeTextMinSize = 11; offerChipTimerTxt.resizeTextMaxSize = tmFs;
            UI.Stretch(offerChipTimerTxt.rectTransform, 7f * ks, 2.5f * ks, 7f * ks, 2.5f * ks);
            offerChipGo.SetActive(false);

            // Right Top: Daily + red "!" badge (U-355: 80x86 hex, ribbon pops ~16% above top rim, box stays cleanly inside hex sides)
            var dailyGo = HomeHexBadge(col, "Daily", "ic-daily", false, ks, new Vector2(1, 1), new Vector2(-10f * ks, -yTopHex), new Vector2(1, 1), 82f, new Vector2(0f, 13f), true, OnDailyTap, out dailyRedDot);
            var dailyIcTr = dailyGo.transform.Find("ic");
            dailyWiggle = dailyIcTr != null ? dailyIcTr.gameObject.AddComponent<UIGiftWiggle>() : null;
            if (dailyWiggle != null) dailyWiggle.phase = 1.8f;
            // Right Mid: Boosters (LEAD-16: jump directly to Shop Boosters section; keeps exact "side_Boosters" name for u307b.cs!)
            var boostsGo = HomeHexBadge(col, "Boosters", LatestUnlockedBoosterIcon(), false, ks, new Vector2(1, 1), new Vector2(-10f * ks, -yBotHex), new Vector2(1, 1), 84f, new Vector2(0f, 21f), false, () => ShowShop("sec_Boosters"), out _);
            var boostsIcImg = boostsGo.transform.Find("ic")?.GetComponent<UnityEngine.UI.Image>();
            // 5th side button: No Ads (U-355: amber hex + new "ADS" crossed-out monitor popping ~16% over top rim + "No Ads" label pill + gentle 7s sheen)
            var noAdsGo = HomeHexBadge(col, "No Ads", "ui-ic-no-ads", true, ks, new Vector2(1, 1), new Vector2(-10f * ks, -(490f * ks + sideShift)), new Vector2(1, 1), 80f, new Vector2(0f, 15f), false, () =>
            {
                RequestIapPurchase(Iap.NoAds.id, "Remove Ads", "Removes all interstitial ads forever.\nRewarded bonuses stay free!");
            }, out _);
            var noAdsHexTr = noAdsGo.transform.Find("hex");
            if (noAdsHexTr != null)
            {
                var noAdsSheen = UISheenSweep.Attach(noAdsHexTr, 5f * ks, 26f * ks, 95f * ks);
                noAdsSheen.interval = 7.0f;
                noAdsSheen.duration = 0.65f;
            }
            var noAdsPill = UI.Img("noAdsPill", noAdsGo.transform, "ui-k-hex-subpill");
            noAdsPill.raycastTarget = false;
            Overlays.ApplyK1Slice(noAdsPill, ks);
            UI.Place(noAdsPill.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -75f * ks), new Vector2(82f * ks, 22f * ks), new Vector2(0.5f, 1f));
            int naLblFs = Mathf.Max(12, Mathf.RoundToInt(13.5f * ks));
            var noAdsLblTxt = UI.CardTxt("t", noAdsPill.transform, "No Ads", naLblFs, Color.white, TextAnchor.MiddleCenter);
            noAdsLblTxt.raycastTarget = false;
            noAdsLblTxt.resizeTextForBestFit = true; noAdsLblTxt.resizeTextMinSize = 10; noAdsLblTxt.resizeTextMaxSize = naLblFs;
            UI.Stretch(noAdsLblTxt.rectTransform, 10f * ks, 2.5f * ks, 10f * ks, 2.5f * ks);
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
            int tabFs = Mathf.Max(19, Mathf.RoundToInt(26f * ks));
            var playTabTxt = UI.CardTxt("t", playTab.transform, "Hard!", tabFs, C.Hex("#2A0C66"), TextAnchor.MiddleCenter);
            playTabTxt.raycastTarget = false;
            playTabTxt.resizeTextForBestFit = true; playTabTxt.resizeTextMinSize = 17; playTabTxt.resizeTextMaxSize = tabFs;
            UI.Stretch(playTabTxt.rectTransform, 14f * ks, 34f * ks, 14f * ks, 7f * ks);
            playTab.gameObject.SetActive(false);

            var playBtn = UI.Btn("play", playWrap, "ui-k-cta-normal", null, 0, () =>
            {
                Services.Haptics.Play("play_tap");
                if (PastLast) { ShowMap(); BumpSoonLabel(mapSoonRt); return; }   // U-251(1): open Map with gentle bounce, no duplicate toast
                App.I.Gate("home", () => { Motion.FlashTransition(); App.I.PlayLevel(Save.D.level); });   // U-319: out of lives = More Lives
            });
            playImg = playBtn.targetGraphic as UnityEngine.UI.Image;
            if (playImg != null) playImg.type = UnityEngine.UI.Image.Type.Simple;
            var playBtnRt = (RectTransform)playBtn.transform;
            var playSpring = playBtn.GetComponent<UIPressSpring>();
            UI.Place(playBtnRt, new Vector2(0.5f, 0.5f), new Vector2(0f, -4f * ks), new Vector2(328f * ks, 132f * ks));
            var playSheen = UISheenSweep.Attach(playBtn.transform, 8f, 46f, 220f);

            int lvlFs = Mathf.Max(30, Mathf.RoundToInt(48f * ks));
            playLevelTxt = UI.CardTxt("lvl", playBtn.transform, "Level 1", lvlFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 5.2f * ks, 2.5f * ks);
            playLevelTxt.raycastTarget = false;
            playLevelTxt.resizeTextForBestFit = true; playLevelTxt.resizeTextMinSize = 24; playLevelTxt.resizeTextMaxSize = lvlFs;
            UI.Stretch(playLevelTxt.rectTransform, 38f * ks, 24f * ks, 38f * ks, 16f * ks);
            var playOutline = playLevelTxt.GetComponent<CartoonOutline>();

            // Tilted +7 deg (CSS clockwise = Unity -7 Z) right-side bonus coin tag (+50 Hard / +100 Boss; hidden on normal levels)
            var playRewPill = UI.Img("playRewPill", playWrap, "ui-k-cta-tag-hard");
            playRewPill.type = UnityEngine.UI.Image.Type.Simple;
            playRewPill.raycastTarget = false;
            UI.Place(playRewPill.rectTransform, new Vector2(1f, 1f), new Vector2(15f * ks, 0f), new Vector2(88f * ks, 88f * ks), new Vector2(1f, 1f));
            playRewPill.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -7f);

            var prIc = UI.Img("ic", playRewPill.transform, "ic-coin-gold");
            prIc.type = UnityEngine.UI.Image.Type.Simple; prIc.preserveAspect = true; prIc.raycastTarget = false;
            UI.Place(prIc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -14f * ks), new Vector2(30f * ks, 30f * ks), new Vector2(0.5f, 1f));

            int rewFs = Mathf.Max(17, Mathf.RoundToInt(23f * ks));
            var playRewTxt = UI.CardTxt("t", playRewPill.transform, "+50", rewFs, C.Hex("#FFE04A"), TextAnchor.MiddleCenter, C.Hex("#2A0C66"), 3.2f * ks, 1.4f * ks);
            playRewTxt.raycastTarget = false;
            playRewTxt.resizeTextForBestFit = true; playRewTxt.resizeTextMinSize = 15; playRewTxt.resizeTextMaxSize = rewFs;
            UI.Place(playRewTxt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 17f * ks), new Vector2(64f * ks, 26f * ks), new Vector2(0.5f, 0f));
            var playRewOl = playRewTxt.GetComponent<CartoonOutline>();
            playRewPill.gameObject.SetActive(false);

            // Compact Win Streak chip below CTA (VI-TRI #9: auto-sizes to hug text + 18*ks padding each side instead of hardcoded 268*ks)
            var playStreakPill = UI.Img("playStreakPill", playWrap, "ui-k-hex-subpill");
            playStreakPill.raycastTarget = false;
            Overlays.ApplyK1Slice(playStreakPill, ks);
            UI.Place(playStreakPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -8f * ks), new Vector2(120f * ks, 26f * ks), new Vector2(0.5f, 1f));
            var stHlg = playStreakPill.gameObject.AddComponent<HorizontalLayoutGroup>();
            int stPadH = Mathf.RoundToInt(18f * ks);
            stHlg.padding = new RectOffset(stPadH, stPadH, 2, 2);
            stHlg.spacing = 5f * ks; stHlg.childAlignment = TextAnchor.MiddleCenter;
            stHlg.childControlWidth = true; stHlg.childControlHeight = false;
            stHlg.childForceExpandWidth = false; stHlg.childForceExpandHeight = false;
            var stCsf = playStreakPill.gameObject.AddComponent<ContentSizeFitter>();
            stCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            stCsf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            int stFs = Mathf.Max(12, Mathf.RoundToInt(14f * ks));
            var playStreakTxt = UI.CardTxt("t", playStreakPill.transform, "", stFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter);
            playStreakTxt.raycastTarget = false;
            playStreakTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            playStreakTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            playStreakTxt.rectTransform.sizeDelta = new Vector2(80f * ks, 20f * ks);
            var playStreakCoin = UI.Img("ic", playStreakPill.transform, "ic-coin-gold");
            playStreakCoin.type = UnityEngine.UI.Image.Type.Simple; playStreakCoin.preserveAspect = true; playStreakCoin.raycastTarget = false;
            float stCoinSz = 17f * ks;
            var stCoinLe = playStreakCoin.gameObject.AddComponent<LayoutElement>();
            stCoinLe.preferredWidth = stCoinSz; stCoinLe.preferredHeight = stCoinSz;
            playStreakCoin.gameObject.SetActive(false);
            playStreakPill.gameObject.SetActive(false);

            // Shared K1 3-tab bottom dock (Shop · Home · Map)
            var homeTabFit = TabBar(home, 1);
            homeTabBarRt = homeTabFit != null ? (RectTransform)homeTabFit.transform : null;

            // U-321(2) + U-338(b): Live side-by-side horizontal swipe on Home (right -> Shop, left -> Map)
            var homeSwipeHit = UI.Rect("homeSwipe", home, new Color(0f, 0f, 0f, 0f));
            homeSwipeHit.rectTransform.SetAsFirstSibling();
            var homeSwipe = home.gameObject.AddComponent<UISwipeGesture>();
            homeSwipe.mode = UISwipeGesture.Mode.HorizontalTab;
            homeSwipe.trackRt = home;
            homeSwipe.canSwipeRight = true;
            homeSwipe.canSwipeLeft = true;
            homeSwipe.onHorizDrag = dx => OnTabHorizDrag(1, dx);
            homeSwipe.onHorizEnd = (dx, vx) => OnTabHorizEnd(1, dx, vx);
            homeSwipe.onSwipeRight = () => ShowShop();
            homeSwipe.onSwipeLeft = () => { mapChapterOffset = 0; ShowMap(); };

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
                float colW = col.rect.width > 100f ? col.rect.width : Mathf.Min(UI.Size.x, UI.MaxContentWidth);
                // VI-TRI #4 & #14 + Lead 00:07: exact equal visual gaps (49/49/49 px @1320) & identical cy (141.5 px) across avatar, livesPill, coinPill & gear (coinPill shifts left on L1-L19)
                float avVisR = 83.33f * ks;
                float gearVisL = colW - 66.33f * ks;
                float availTop = Mathf.Max(220f * ks, gearVisL - avVisR);
                float livesVisW = 115.3f * ks, coinVisW = 125.7f * ks;
                bool livesVis = livesPillGo != null && livesPillGo.activeSelf;
                if (livesVis)
                {
                    float gapTop = (availTop - livesVisW - coinVisW) / 3f;
                    float lx = avVisR + gapTop + 8.6f * ks;
                    float cx = avVisR + gapTop + livesVisW + gapTop + 7.4f * ks;
                    livesPillRt.anchoredPosition = new Vector2(lx, -(curTopOff + 9f * ks));
                    if (HomeCoinPill != null) HomeCoinPill.anchoredPosition = new Vector2(cx, -9f * ks);
                }
                else
                {
                    float cx = avVisR + 16.4f * ks + 7.4f * ks;
                    livesPillRt.anchoredPosition = new Vector2(cx, -(curTopOff + 9f * ks));
                    if (HomeCoinPill != null) HomeCoinPill.anchoredPosition = new Vector2(cx, -9f * ks);
                }
                HomeLogoBottomCss = topSafe + curLogoY + curLogoH;
                HomeBannerClearWidthCss = Mathf.Max(160f * ks, colW - 188f * ks);

                bool hasStreak = playStreakPill != null && playStreakPill.gameObject.activeSelf;
                TabBarSafeFitter.ComputeMetrics(botSafe, ks, out _, out _, out float activeTabTopFromScreen);
                float activeTabTopInCol = activeTabTopFromScreen - botSafe;   // U-309: sync CTA cleanly with compact TabBar active pod
                float ctaBotInCol = activeTabTopInCol + (hasStreak ? 42f : 16f) * ks;
                playWrap.anchoredPosition = new Vector2(0f, ctaBotInCol);

                float ctaTopFromColTop = colH - (ctaBotInCol + 116f * ks);
                float railMinTop = curTopOff + 86f * ks;
                // U-355: 80x86 compact hex rails with 15-20% top-pop icons & sub-pills cleanly spaced above CTA
                float idealTopHex = Mathf.Max(railMinTop, 300f * ks - topSafe);
                float idealBotHex = 434f * ks - topSafe;
                float maxBotHex = ctaTopFromColTop - 118f * ks - 16f * ks;
                float curBotHex = Mathf.Min(idealBotHex, maxBotHex);
                float curTopHex = Mathf.Max(railMinTop, Mathf.Min(idealTopHex, curBotHex - 134f * ks));

                chestRt.anchoredPosition = new Vector2(10f * ks, -curTopHex);
                offerChipRt.anchoredPosition = new Vector2(10f * ks, -curBotHex);

                bool showNoAdsNow = noAdsGo != null && noAdsGo.activeSelf;
                bool showBoostsNow = boostsGo != null && boostsGo.activeSelf;
                if (showNoAdsNow && showBoostsNow)
                {
                    float rMaxBot = ctaTopFromColTop - 108f * ks - 14f * ks;
                    float span = Mathf.Max(190f * ks, rMaxBot - railMinTop);
                    float step = Mathf.Min(124f * ks, span * 0.5f);
                    float r2 = rMaxBot;
                    float r1 = r2 - step;
                    float r0 = Mathf.Max(railMinTop, r2 - 2f * step);
                    dailyRt.anchoredPosition = new Vector2(-10f * ks, -r0);
                    boostsRt.anchoredPosition = new Vector2(-10f * ks, -r1);
                    noAdsRt.anchoredPosition = new Vector2(-10f * ks, -r2);
                }
                else if (showNoAdsNow)
                {
                    // F097: when No Ads is visible (L7+) while Boosters is hidden (L7-L8 or un-unlocked),
                    // stack Daily & No Ads cleanly in the 2-tier slots aligned with the left rail (no ~230 px mid-rail gap)
                    dailyRt.anchoredPosition = new Vector2(-10f * ks, -curTopHex);
                    noAdsRt.anchoredPosition = new Vector2(-10f * ks, -curBotHex);
                }
                else
                {
                    dailyRt.anchoredPosition = new Vector2(-10f * ks, -curTopHex);
                    boostsRt.anchoredPosition = new Vector2(-10f * ks, -curBotHex);
                }
            };
            var homeWatch = col.gameObject.AddComponent<RectHeightWatcher>();
            homeWatch.Bind(col, layoutHomeVert);
            if (homeTabFit != null) homeTabFit.onLayoutUpdated = layoutHomeVert;

            homeRefresher = () =>
            {
                if (home == null) return;
                homeCoins.text = Save.D.coins.ToString("N0");
                int n = Save.D.level + 1;
                GameClock.Read();
                int chestProg = Save.D.level % Economy.ChestEvery;
                if (homeChestView != null) homeChestView.SetState(chestProg, Economy.ChestEvery);
                SyncHomeChestProgress(chestProg);
                bool dailyCanClaim = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);
                if (dailyRedDot != null) dailyRedDot.gameObject.SetActive(dailyCanClaim);
                if (dailyWiggle != null) dailyWiggle.active = dailyCanClaim;
                RefreshLivesPill();   // U-319
                if (boostsIcImg != null) boostsIcImg.sprite = UI.S(LatestUnlockedBoosterIcon());
                // U-307(b) (Khai 01/01/2027): the Boosters button waits for the first booster (the Ball's card at L9); a save past L9
                // has it at once (Intros.QuietGrants at the start). No booster reaches Home before that (Daily day 7 and the Welcome
                // back gift give coins / nothing until one is open), so nothing flies to the hidden button.
                bool anyBooster = false;
                foreach (var bd in Boosters.All) if (Boosters.Unlocked(bd.key)) { anyBooster = true; break; }
                if (boostsGo.activeSelf != anyBooster) boostsGo.SetActive(anyBooster);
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
                        // U-357(4) (tester bản 110, 1/1: Home after the last level read "Streak 2 · +40"): only a new level's win moves
                        // the streak (Streak.Counts: replays neither add nor break), and past the last level there is none, so no
                        // chest can be won: the streak shows as it is, without a goal, as when a set is done. New levels bring it back.
                        bool showGoal = stLeft > 0 && stCoins > 0 && !PastLast;
                        playStreakTxt.text = showGoal
                            ? ("Streak " + stShown + " · +" + stCoins)
                            : ("Streak " + stShown);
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

                playBtnRt.sizeDelta = past ? new Vector2(240f * ks, 58f * ks) : new Vector2(328f * ks, 132f * ks);
                playBtnRt.anchoredPosition = past ? Vector2.zero : new Vector2(0f, -4f * ks);
                playLevelTxt.text = past ? "New Levels Soon" : "Level " + n;
                int targetLvlFs = past ? Mathf.Max(16, Mathf.RoundToInt(19f * ks)) : lvlFs;
                playLevelTxt.fontSize = targetLvlFs;
                playLevelTxt.resizeTextMaxSize = targetLvlFs;
                playLevelTxt.resizeTextMinSize = past ? 14 : 24;
                playLevelTxt.color = Color.white;
                if (past)
                    UI.Stretch(playLevelTxt.rectTransform, 24f * ks, 14f * ks, 24f * ks, 9f * ks);
                else if (hasBonus)
                    // F125: preserve VI-TRI #6 (40/60) for 2-digit Hard/Boss levels; for 3-digit (Level 100+ Boss/Hard), clear tilted +100/+50 tag (tagLeft ~248*ks)
                    UI.Stretch(playLevelTxt.rectTransform, (n >= 100 ? 32f : 40f) * ks, 24f * ks, (n >= 100 ? 94f : 60f) * ks, 16f * ks);
                else
                    UI.Stretch(playLevelTxt.rectTransform, 38f * ks, 24f * ks, 38f * ks, 16f * ks);

                playTab.gameObject.SetActive(hasBonus);
                if (hasBonus)
                {
                    playTabTxt.text = isBoss ? "Boss!" : "Hard!";
                    playTabTxt.color = isBoss ? C.Hex("#5A080C") : C.Hex("#2A0C66");
                }

                // U-322(m) (F059): keep K1 blue-gold frame on "New Levels Soon" instead of legacy flat grey pill
                playImg.sprite = UI.S(past ? "ui-k-btn-blue" : isBoss ? "ui-k-cta-boss" : isHard ? "ui-k-cta-hard" : "ui-k-cta-normal");
                playImg.type = past ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
                playImg.color = past ? new Color(0.76f, 0.85f, 0.98f, 1f) : Color.white;
                if (past) Overlays.ApplyK1Slice(playImg, ks, 1.45f);

                if (playBreathe != null) { playBreathe.enabled = !past; if (past) playWrap.localScale = Vector3.one; }
                if (playSpring != null) { playSpring.enabled = !past; if (past) playBtnRt.localScale = Vector3.one; }
                playBtn.transition = past ? Selectable.Transition.None : Selectable.Transition.ColorTint;
                if (playSheen != null) playSheen.gameObject.SetActive(!past);
                if (playOutline != null)
                {
                    playOutline.enabled = true;
                    playOutline.outlineColor = past ? C.Hex("#0A2358") : isBoss ? C.Hex("#5A080C") : isHard ? C.Hex("#2A0C66") : C.Hex("#0A2358");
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
            float w = showPlus ? 130f : 116f;
            UI.Place(pillRt, anchor, pos, new Vector2(w, 40f), new Vector2(anchor.x, 0.5f));

            var ci = UI.Img("ic", pillRt, "ic-coin-gold");
            ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            UI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(-2, 0), new Vector2(38, 38), new Vector2(0, 0.5f));

            var tx = UI.Txt("n", pillRt, Save.D.coins.ToString("N0"), 19, C.Ink, true, TextAnchor.MiddleCenter);
            tx.font = UI.bodyBold;
            tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 14; tx.resizeTextMaxSize = 19;
            UI.Stretch(tx.rectTransform, 36f, 3f, showPlus ? 36f : 14f, 3f);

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

        // U-285 / U-333(a) / U-355: Compact ~18%W (80x86) K1 Hexagonal Home Side Badge with top-popping icon (keeps exact "side_<label>" name)
        GameObject HomeHexBadge(Transform parent, string label, string iconSprite, bool amber, float ks,
            Vector2 anchor, Vector2 pos, Vector2 pivot, float iconSizePt, Vector2 iconOffPt, bool showBangDot,
            Action onClick, out UnityEngine.UI.Image dotImg)
        {
            dotImg = null;
            var root = UI.Node("side_" + label, parent);
            UI.Place(root, anchor, pos, new Vector2(80f * ks, 86f * ks), pivot);

            var hit = root.gameObject.AddComponent<UnityEngine.UI.Image>();
            hit.color = new Color(0, 0, 0, 0);
            var btn = root.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.navigation = new Navigation { mode = Navigation.Mode.None };
            btn.gameObject.AddComponent<UIPressSpring>();
            btn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); Services.Haptics.Play("ui_tap"); onClick?.Invoke(); });

            var hex = UI.Img("hex", root, amber ? "ui-k-hex-amber" : "ui-k-hex-blue");
            hex.type = UnityEngine.UI.Image.Type.Simple; hex.raycastTarget = false;
            UI.Place(hex.rectTransform, new Vector2(0, 1), new Vector2(-7.2f * ks, 5.6f * ks), new Vector2(94.4f * ks, 102.4f * ks), new Vector2(0, 1));

            if (!string.IsNullOrEmpty(iconSprite))
            {
                var ic = UI.Img("ic", root, iconSprite);
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(iconOffPt.x * ks, (-42f + iconOffPt.y) * ks), new Vector2(iconSizePt * ks, iconSizePt * ks), new Vector2(0.5f, 0.5f));
                var sh = ic.gameObject.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.35f);
                sh.effectDistance = new Vector2(0f, -3.5f * ks);
            }

            if (showBangDot)
            {
                dotImg = UI.Img("dot", root, "ui-k-dot-bang");
                dotImg.type = UnityEngine.UI.Image.Type.Simple; dotImg.preserveAspect = true; dotImg.raycastTarget = false;
                UI.Place(dotImg.rectTransform, new Vector2(1, 1), new Vector2(7f * ks, 14f * ks), new Vector2(30f * ks, 30f * ks), new Vector2(1, 1));
                var bang = UI.CardTxt("b", dotImg.transform, "!", Mathf.Max(14, Mathf.RoundToInt(17f * ks)), Color.white, TextAnchor.MiddleCenter);
                bang.raycastTarget = false;
                UI.Stretch(bang.rectTransform, 2f * ks, 3f * ks, 2f * ks, 2f * ks);
            }
            return root.gameObject;
        }

        readonly Dictionary<GameObject, int> modalHiddenCounts = new Dictionary<GameObject, int>();

        internal PopupCleanupGuard HideBackdropHudForModal(GameObject modalHost)
        {
            var hidden = new List<GameObject>();
            Action<RectTransform> hideScreenHud = screen =>
            {
                if (screen == null || !screen.gameObject.activeInHierarchy) return;
                for (int i = 0; i < screen.childCount; i++)
                {
                    var ch = screen.GetChild(i);
                    if (ch.name != "col" && ch.name != "tabbar") continue;
                    var go = ch.gameObject;
                    // F131: Ref-count Home/Shop/Map col & tabbar hiding (matching Hud.PushModalHide)
                    // so nested/re-opened modals (e.g. CoinShortage -> Daily Gift -> CoinShortage, GetMore -> CoinShortage)
                    // never leak a duplicate coin pill & Home/Shop HUD back behind the top modal when the prior modal destroys at frame end.
                    int depth;
                    if (modalHiddenCounts.TryGetValue(go, out depth) && depth > 0)
                    {
                        modalHiddenCounts[go] = depth + 1;
                        hidden.Add(go);
                    }
                    else if (go.activeSelf)
                    {
                        go.SetActive(false);
                        modalHiddenCounts[go] = 1;
                        hidden.Add(go);
                    }
                }
            };
            hideScreenHud(home);
            hideScreenHud(shop);
            hideScreenHud(map);
            // U-341 (F074): Ref-count gameplay HUD hiding behind modal scrim so nested/re-opened modals
            // (e.g. GetMore -> CoinShortage -> Daily Gift -> CoinShortage) never leak Pause/0%/BLAST back behind the top modal,
            // across level 1 and every subsequent level after Cleared/Lose/PreLevel.
            var hudRef = Hud.I;
            bool pushedHudHide = hudRef != null && hudRef.PushModalHide();
            return Overlays.AttachCleanup(modalHost, () =>
            {
                for (int i = 0; i < hidden.Count; i++)
                {
                    var go = hidden[i];
                    int depth;
                    if (modalHiddenCounts.TryGetValue(go, out depth))
                    {
                        depth--;
                        if (depth <= 0)
                        {
                            modalHiddenCounts.Remove(go);
                            if (go != null) go.SetActive(true);
                        }
                        else
                        {
                            modalHiddenCounts[go] = depth;
                        }
                    }
                    else if (go != null)
                    {
                        go.SetActive(true);
                    }
                }
                if (pushedHudHide && hudRef != null) hudRef.PopModalHide();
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
                if (chestModal != null)
                {
                    var go = chestModal.gameObject;
                    var pTr = chestModal.Find("col/panel");
                    chestModal = null;
                    Motion.ModalClose(go, pTr);
                }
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
            // U-321(5): Pull down to dismiss Level Chest preview card (non-critical info modal)
            var chestSwipe = panel.gameObject.AddComponent<UISwipeGesture>();
            chestSwipe.mode = UISwipeGesture.Mode.PullDownDismiss;
            chestSwipe.trackRt = panel.rectTransform;
            chestSwipe.fadeBackdrop = dim;
            chestSwipe.onDismiss = closeChest;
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
            UI.Place(headerBand.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hdrFs = Mathf.Max(26, Mathf.RoundToInt(44f * k));
            var ribTxt = UI.CardTxt("t", headerBand.transform, "Level Chest", hdrFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.2f * k, 2.2f * k);
            ribTxt.resizeTextForBestFit = true; ribTxt.resizeTextMinSize = 24; ribTxt.resizeTextMaxSize = hdrFs;
            UI.Stretch(ribTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            var closeX = UI.Img("close", panel.transform, "ui-k-btn-x");
            closeX.type = UnityEngine.UI.Image.Type.Simple; closeX.preserveAspect = true;
            closeX.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeX.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1f, 1f));
            var closeBtn = closeX.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closeChest(); });

            // U-284(D) + U-322(c): drop redundant "N more wins to open!" (the 3/5 bar already says it) and drop "Coins" next to gold coin icon
            var well = Overlays.BuildK0Well(panel.transform, out var wellContent, raysOffsetY: (shortScr ? 62f : 66f) * k, withRays: true, k: k);
            well.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 256f : 284f) * k;
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.spacing = (shortScr ? 10f : 12f) * k;
            wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            var stage = UI.Node("chestStage", wellContent);
            float stageH = (shortScr ? 138f : 158f) * k;
            var stageLe = stage.gameObject.AddComponent<LayoutElement>();
            stageLe.minHeight = stageLe.preferredHeight = stageH;
            float chestSz = (shortScr ? 122f : 140f) * k;
            var chestGlow = UI.Img("chestGlow", stage, "ui-k2-win-glow", new Color(1f, 0.88f, 0.42f, 0.68f));
            chestGlow.type = UnityEngine.UI.Image.Type.Simple; chestGlow.preserveAspect = true; chestGlow.raycastTarget = false;
            UI.Place(chestGlow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f * k), new Vector2(chestSz * 1.65f, chestSz * 1.65f));
            var chestHero = SteelChestView.Create(stage, chestSz);
            // Compensate SteelChestView's -0.16*size body offset so the chest sits high & clear of caption
            UI.Place(chestHero.root, new Vector2(0.5f, 0.5f), new Vector2(0f, 18f * k), new Vector2(chestSz, chestSz));
            chestHero.SetState(prog, Economy.ChestEvery);

            if (PastLast)
            {
                int subFs = Mathf.Max(18, Mathf.RoundToInt(23f * k));
                var sub = UI.CardTxt("sub", wellContent, "More levels soon!", subFs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
                sub.resizeTextForBestFit = true; sub.resizeTextMinSize = 16; sub.resizeTextMaxSize = subFs;
                var subLe = sub.gameObject.AddComponent<LayoutElement>();
                subLe.minHeight = subLe.preferredHeight = 30f * k;
            }

            var barWrap = UI.Node("barWrap", wellContent);
            var barLe = barWrap.gameObject.AddComponent<LayoutElement>();
            barLe.minHeight = barLe.preferredHeight = 40f * k;
            var track = UI.Img("track", barWrap, "ui-k2-bar-track");
            track.raycastTarget = false;
            Overlays.ApplyK1Slice(track, k);
            UI.Place(track.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(296f * k, 38f * k));
            var fill = UI.Img("fill", track.transform, "ui-k2-bar-green");
            fill.raycastTarget = false;
            Overlays.ApplyK1Slice(fill, k);
            float frac = Mathf.Clamp01((float)prog / Mathf.Max(1, Economy.ChestEvery));
            var fr = fill.rectTransform;
            float pb = 4f * k;
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(frac, 1f);
            fr.offsetMin = new Vector2(pb, pb); fr.offsetMax = new Vector2(frac > 0.01f ? -pb : 0f, -pb);
            fill.gameObject.SetActive(prog > 0);
            int pFs = Mathf.Max(18, Mathf.RoundToInt(23f * k));
            var progTxt = UI.CardTxt("progTxt", track.transform, prog + "/" + Economy.ChestEvery, pFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.4f * k, 1.2f * k);
            UI.Stretch(progTxt.rectTransform, 4f, 3f, 4f, 0f);

            var rewRow = UI.Node("rewardRow", wellContent);
            var rewLe = rewRow.gameObject.AddComponent<LayoutElement>();
            rewLe.minHeight = rewLe.preferredHeight = 38f * k;
            var rh = rewRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            rh.spacing = 8f * k; rh.childAlignment = TextAnchor.MiddleCenter;
            rh.childControlWidth = true; rh.childControlHeight = true;
            rh.childForceExpandWidth = false; rh.childForceExpandHeight = false;
            var rc = UI.Img("c", rewRow, "ic-coin-gold"); rc.type = UnityEngine.UI.Image.Type.Simple; rc.preserveAspect = true; rc.raycastTarget = false;
            float coinIcSz = 34f * k;
            rc.rectTransform.sizeDelta = new Vector2(coinIcSz, coinIcSz);
            var rcLe = rc.gameObject.AddComponent<LayoutElement>(); rcLe.minWidth = rcLe.preferredWidth = coinIcSz; rcLe.minHeight = rcLe.preferredHeight = coinIcSz;
            int rewFs = Mathf.Max(20, Mathf.RoundToInt(27f * k));
            var rt = UI.CardTxt("t", rewRow, "+" + Economy.ChestCoins.ToString("N0"), rewFs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            var rtLe = rt.gameObject.AddComponent<LayoutElement>(); rtLe.minHeight = rtLe.preferredHeight = 32f * k;
            rt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Primary green K1 button (326*k x 100*k = 74.1% x 22.7% screen width)
            var playWrap = UI.Node("playWrap", panel.transform);
            playWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 100f * k;
            var playBtn = UI.Btn("playChest", playWrap, "ui-k-btn-green", null, 0, () =>
            {
                closeChest();
                if (PastLast) { ShowMap(); BumpSoonLabel(mapSoonRt); return; }   // U-251(1): view Map cleanly without duplicate toast
                App.I.Gate("chest", () => { Motion.FlashTransition(); App.I.PlayLevel(Save.D.level); });   // U-319
            });
            Overlays.ApplyK1Slice(playBtn.targetGraphic as UnityEngine.UI.Image, k);
            UI.Place((RectTransform)playBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(326f * k, 100f * k));
            UISheenSweep.Attach(playBtn.transform, 8f, 38f, 170f);
            int ptFs = Mathf.Max(24, Mathf.RoundToInt(34f * k));
            // U-333(d): Level Chest CTA reads concise "Play" instead of "Play Level N"
            var pt = UI.CardTxt("t", playBtn.transform, PastLast ? "View Map" : "Play", ptFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.6f * k, 1.8f * k);
            pt.resizeTextForBestFit = true; pt.resizeTextMinSize = 22; pt.resizeTextMaxSize = ptFs;
            // U-302 / LEAD-2: >= 12% L/R & >= 18% T/B margins + optical vertical centering above 9-slice bottom shadow
            UI.Stretch(pt.rectTransform, 38f * k, 22f * k, 38f * k, 16f * k);

            Motion.ModalOpen(panel.transform);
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
                if (dailyModal != null)
                {
                    var go = dailyModal.gameObject;
                    var pTr = dailyModal.Find("col/panel");
                    dailyModal = null;
                    Motion.ModalClose(go, pTr);
                }
            };

            // U-287 K2: Radial royal-blue backdrop (#2A78EA -> #0F3F9F -> #06184A) blocking clicks behind
            var bgImg = UI.Img("giftBg", dailyModal, "ui-k2-gift-bg");
            bgImg.type = UnityEngine.UI.Image.Type.Simple;
            bgImg.raycastTarget = true;
            UI.Stretch(bgImg.rectTransform);

            var col = UI.SafeColumn("col", dailyModal, UI.MaxContentWidth);

            // U-304(4): Center rotating radial rays strictly on the safe-column center (0 px left/right drift across every aspect ratio)
            var bgRays = UI.Img("giftRays", col, "ui-k-well-rays", new Color(1f, 0.88f, 0.56f, 0.22f));
            bgRays.type = UnityEngine.UI.Image.Type.Simple; bgRays.preserveAspect = true; bgRays.raycastTarget = false;
            UI.Place(bgRays.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(1300f * k, 1300f * k));
            bgRays.gameObject.AddComponent<SlowSpin>();

            // Top bar: K1 Coin Pill at top-left + clean K1 red/gold X button at top-right (allows closing without claiming)
            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 56f * k);
            Overlays.BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            var closeX = UI.Img("close", top, "ui-k-btn-x");
            closeX.type = UnityEngine.UI.Image.Type.Simple; closeX.preserveAspect = true;
            // VI-TRI #25: compensate ui-k-btn-x +2*k optical circle offset so X aligns vertically with coin pill
            UI.Place(closeX.rectTransform, new Vector2(1f, 0.5f), new Vector2(-18f * k, -2f * k), new Vector2(62f * k, 62f * k), new Vector2(1f, 0.5f));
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
            // U-321(5): Pull down to dismiss Daily Gift ONLY after today's reward has already been claimed
            if (!canClaim)
            {
                var dgSwipe = dailyModal.gameObject.AddComponent<UISwipeGesture>();
                dgSwipe.mode = UISwipeGesture.Mode.PullDownDismiss;
                dgSwipe.trackRt = stage;
                dgSwipe.fadeBackdrop = bgImg;
                dgSwipe.onDismiss = closeDaily;
            }
            var vlg = stage.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = (shortScr ? 14f : 22f) * k;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;

            // U-287 K2 + VI-TRI #25: lift title cleanly above Day 2 tile shadow; tighten Day 4 glow inset so left edge never clips
            var titleWrap = UI.Node("titleWrap", stage);
            float titleH = (shortScr ? 78f : 96f) * k;
            titleWrap.sizeDelta = new Vector2(404f * k, titleH);
            var titleLe = titleWrap.gameObject.AddComponent<LayoutElement>();
            titleLe.minWidth = titleLe.preferredWidth = 404f * k;
            titleLe.minHeight = titleLe.preferredHeight = titleH;
            var titleTxt = UI.CelebrateTxt("t", titleWrap, "Daily Gift", (shortScr ? 64f : 72f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f);
            UI.Place(titleTxt, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f * k), new Vector2(400f * k, titleH));

            // Days 1-6: 2 rows x 3 K2 tiles (exact mk2.py: width 392*k so today 1.09x glow stays cleanly inside screen edges)
            float gridW = 392f * k;
            float tileH = (shortScr ? 136f : 154f) * k;
            float tileGap = 16f * k;
            float rowGap = shortScr ? 16f * k : 22f * k;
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
                        UI.Stretch(glow.rectTransform, -15f * k, -15f * k, -15f * k, -15f * k);
                    }

                    string tileSpr = past ? "ui-k2-gift-tile-done" : highlight ? "ui-k2-gift-tile-now" : "ui-k2-gift-tile-next";
                    var cell = UI.Img("bg", slot, tileSpr);
                    cell.raycastTarget = false;
                    Overlays.ApplyK1Slice(cell, k);
                    UI.Stretch(cell.rectTransform, -6f * k, -4f * k, -6f * k, -12f * k);

                    // U-296(6): Lift Daily Gift reward numbers 8-10 pt cleanly off bottom tile rim (sprite bot_pad=12.5pt + border)
                    var contentHost = UI.Node("in", slot);
                    UI.Stretch(contentHost, 8f * k, 19.5f * k, 8f * k, 8f * k);
                    var cv = contentHost.gameObject.AddComponent<VerticalLayoutGroup>();
                    cv.spacing = (shortScr ? 1f : 2f) * k; cv.childAlignment = TextAnchor.MiddleCenter;
                    cv.childControlWidth = true; cv.childControlHeight = true;
                    cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;

                    // U-322(f) + Lead 01/01 16:40: keep clear "Day 1..6" labels (not abbreviated "D1")
                    int dayFs = Mathf.Max(16, Mathf.RoundToInt((shortScr ? 19f : 21f) * k));
                    var dLbl = UI.CardTxt("d", contentHost, "Day " + step, dayFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.4f * k, 1.2f * k);
                    dLbl.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 22f : 24f) * k;

                    float iconAlpha = past ? 0.50f : 1f;
                    Color valOl = highlight ? C.Hex("#5A2F08") : C.Hex("#0A2358");
                    if (g.booster != null)
                    {
                        // U-287 / U-272(2) / spec.md: Day 3 MUST show BOTH items (coins + Net/Ball), each with its own clear number!
                        var pair = UI.Node("dual", contentHost);
                        pair.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 78f : 90f) * k;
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
                            mVlg.spacing = 1f * k; mVlg.childAlignment = TextAnchor.MiddleCenter;
                            mVlg.childControlWidth = true; mVlg.childControlHeight = true;
                            mVlg.childForceExpandWidth = true; mVlg.childForceExpandHeight = false;
                            var iw = UI.Node("iw", colM);
                            iw.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 42f : 50f) * k;
                            var ic = UI.Img("ic", iw, spr, new Color(1f, 1f, 1f, iconAlpha));
                            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                            UI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(iconSz, iconSz));
                            if (!past) UI.AddIconShadow(ic, -4f * k, 0.32f);
                            int mf = Mathf.Max(16, Mathf.RoundToInt((shortScr ? 18f : 20f) * k));
                            var lb = UI.CardTxt("v", colM, txt, mf, Color.white, TextAnchor.MiddleCenter, valOl, 2.4f * k, 1.2f * k);
                            lb.horizontalOverflow = HorizontalWrapMode.Overflow;
                            lb.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 22f : 24f) * k;
                        };
                        addMini("mCoin", "ic-coin-gold", "+" + g.coins, (shortScr ? 40f : 46f) * k);
                        addMini("mBst", bSpr, "×" + g.boosterN, (shortScr ? 42f : 50f) * k);
                    }
                    else
                    {
                        var icWrap = UI.Node("icWrap", contentHost);
                        float icWrapH = (shortScr ? 52f : 64f) * k;
                        icWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = icWrapH;
                        // U-296(6): Day 1 (100 Coins) uses coin stack (ic-coin-stack) instead of a single coin
                        string coinSpr = step == 1 ? "ic-coin-stack" : step == 4 ? "ic-coins-pack-1" : step == 5 ? "ic-coins-pack-2" : step == 6 ? "ic-coins-pack-3" : "ic-coin-gold";
                        var coinIc = UI.Img("ic", icWrap, coinSpr, new Color(1f, 1f, 1f, iconAlpha));
                        coinIc.type = UnityEngine.UI.Image.Type.Simple; coinIc.preserveAspect = true; coinIc.raycastTarget = false;
                        float baseSz = step == 1 ? 64f : step == 2 ? 54f : step == 4 ? 64f : step == 5 ? 66f : 70f;
                        float icSz = (shortScr ? baseSz * 0.85f : baseSz) * k;
                        UI.Place(coinIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(icSz, icSz));
                        if (!past) UI.AddIconShadow(coinIc, -4f * k, 0.34f);

                        int valFs = Mathf.Max(20, Mathf.RoundToInt((shortScr ? 25f : 28f) * k));
                        var vLbl = UI.CardTxt("v", contentHost, g.coins.ToString("N0"), valFs, Color.white, TextAnchor.MiddleCenter, valOl, 3.0f * k, 1.5f * k);
                        vLbl.resizeTextForBestFit = true; vLbl.resizeTextMinSize = 18; vLbl.resizeTextMaxSize = valFs;
                        vLbl.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 28f : 32f) * k;
                    }

                    // U-287 K2 + F116: radial green checkmark tucked cleanly on bottom-right corner so it clears Day 4..6 (even at 1.09x on 1080) & adjacent tiles without touching Day 3 "×1"
                    if (past)
                    {
                        var chk = UI.Img("chk", slot, "ui-k2-check-circle");
                        chk.type = UnityEngine.UI.Image.Type.Simple; chk.preserveAspect = true; chk.raycastTarget = false;
                        float ckSz = (shortScr ? 30f : 34f) * k;
                        UI.Place(chk.rectTransform, new Vector2(1f, 0f), new Vector2(5f * k, -2f * k), new Vector2(ckSz, ckSz), new Vector2(1f, 0f));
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
                // U-345 (F086) + F127: Center [hero icon + Day 7 text] vertically inside visible gold bar of ui-k2-gift-day7
                // (d7Frame stretches -4*k bot / -14*k top = +5.0*k up, sprite opaque body shifts +5.83*k up -> visible gold center = +10.83*k)
                float d7IcSz = (shortScr ? 98f : 114f) * k;
                var c7Ic = UI.Img("ic", d7Slot, d7Spr);
                c7Ic.type = UnityEngine.UI.Image.Type.Simple; c7Ic.preserveAspect = true; c7Ic.raycastTarget = false;
                UI.Place(c7Ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-72f * k, 20f * k), new Vector2(d7IcSz, d7IcSz), new Vector2(0.5f, 0.5f));
                UI.AddIconShadow(c7Ic, -6f * k, 0.40f);

                var d7TxtCol = UI.Node("row", d7Slot);
                UI.Place(d7TxtCol, new Vector2(0.5f, 0.5f), new Vector2(72f * k, 10.2f * k), new Vector2(150f * k, d7H - 18f * k), new Vector2(0.5f, 0.5f));
                var d7Vlg = d7TxtCol.gameObject.AddComponent<VerticalLayoutGroup>();
                d7Vlg.spacing = 0f; d7Vlg.childAlignment = TextAnchor.MiddleLeft;
                d7Vlg.childControlWidth = true; d7Vlg.childControlHeight = true;
                d7Vlg.childForceExpandWidth = true; d7Vlg.childForceExpandHeight = false;

                int d7HeadFs = Mathf.Max(22, Mathf.RoundToInt((shortScr ? 26f : 30f) * k));
                var t7Head = UI.CardTxt("h", d7TxtCol, "Day 7", d7HeadFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#8A3A04"), 3.0f * k, 1.4f * k);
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
            int cbFs = Mathf.Max(22, Mathf.RoundToInt((canClaim ? 40f : 30f) * k));
            var cbt = UI.CardTxt("t", claimBtn.transform, canClaim ? "Claim" : "Tomorrow", cbFs, Color.white, TextAnchor.MiddleCenter, canClaim ? C.Hex("#0F5A06") : C.Hex("#0A3A80"), (canClaim ? 4.0f : 3.2f) * k, (canClaim ? 2.0f : 1.5f) * k);
            cbt.resizeTextForBestFit = true; cbt.resizeTextMinSize = 16; cbt.resizeTextMaxSize = cbFs;
            // U-302 / LEAD-2: compensate K1 bottom shadow (bot 22*k > top 14*k) & >=12% horizontal margin (40/326=12.3%)
            UI.Stretch(cbt.rectTransform, 40f * k, 22f * k, 40f * k, 14f * k);
            if (canClaim) UISheenSweep.Attach(claimBtn.transform, 8f, 38f, 170f);

            if (!Save.D.rm)
                UI.Run(UI.Tween(Motion.ModalPopIn, x => { if (stage != null) stage.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, Motion.OutBack(x)); }));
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

                // U-305 Batch 3: When Daily Gift includes a booster (Day 3 / Day 7), fly its icon cleanly to the Home Boosters badge or Shop tab!
                if (got.booster != null && !string.IsNullOrEmpty(heroIcon))
                {
                    RectTransform bstTarget = homeCol != null ? homeCol.Find("side_Boosters") as RectTransform : null;
                    if (bstTarget == null && shop != null && shop.gameObject.activeSelf)
                        bstTarget = shop.Find("tabbar/inner/tab0/ic") as RectTransform;
                    if (bstTarget != null)
                    {
                        Vector2 startScr = RectTransformUtility.WorldToScreenPoint(null, giftBox.rectTransform.TransformPoint(giftBox.rectTransform.rect.center));
                        Motion.FlyRewards(heroIcon, Mathf.Clamp(got.boosterN, 1, 3), startScr, bstTarget);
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

        // U-285 + U-309 (LEAD-6): Shared K1 3-tab bottom navigation dock (compact 112*ks base, 20-24 pt label bottom on iPhone Home Indicator / 12-16 pt flat / full clearance on Android 3-btn, full-bleed active pod to screen bottom)
        TabBarSafeFitter TabBar(RectTransform parent, int active)
        {
            float ks = HomeK1Scale(out _);
            float barH = 112f * ks;
            float podW = 170f * ks;
            float podH = 148f * ks;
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
            tabFit.ks = ks;
            tabFit.activePodWidth = podW;
            tabFit.activePodHeight = podH;
            tabFit.maxWidth = UI.MaxContentWidth;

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
                cell.offsetMax = new Vector2(0f, isAct ? 36f * ks : 0f);
                if (isAct) activeCellRt = cell;

                if (isAct)
                {
                    var on = UI.Img("on", cell, "ui-k-tab-active");
                    on.raycastTarget = false;
                    Overlays.ApplyK1Slice(on, ks);
                    UI.Place(on.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -8f), new Vector2(podW, podH + 8f), new Vector2(0.5f, 0f));
                    tabFit.activePod = on.rectTransform;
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
                // U-322(g): icon-only on inactive tabs (matching competitors); active tab shows raised icon + bold label
                float icSz = (isAct ? 102f : inactIconSizes[i] * 1.08f) * ks;
                float icBot = (isAct ? 42f : 20f) * ks;
                UI.Place(ic.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, icBot), new Vector2(icSz, icSz), new Vector2(0.5f, 0f));
                var icSh = ic.gameObject.AddComponent<Shadow>();
                icSh.effectColor = new Color(0f, 0f, 0f, 0.38f);
                icSh.effectDistance = new Vector2(0f, -(isAct ? 5f : 4f) * ks);

                if (isAct)
                {
                    int tFs = Mathf.Max(16, Mathf.RoundToInt(25f * ks));
                    var t = UI.CardTxt("t", cell, names[i], tFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.0f * ks, 1.8f * ks);
                    t.raycastTarget = false;
                    UI.Place(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 12f * ks), new Vector2(130f * ks, 28f * ks), new Vector2(0.5f, 0f));
                }
            }
            if (activeCellRt != null) activeCellRt.SetAsLastSibling();
            tabFit.ApplyNow();
            return tabFit;
        }

        // ---------------------------------------------------------------- City Map (Seamless Single-Plate Chapter Map — Zero Seams, All 7 Road Bends Populated!)
        int mapChapterOffset = 0;

        static readonly Vector2[] MapRoadPts =
        {
            new Vector2(-0.18f, 0.175f), // 0: Lower-left beach road (U-356: node + label pill cleanly above CTA across 1320/1080/750 & short Android ratios)
            new Vector2( 0.21f, 0.280f), // 1: Lower-right bend near Red Barn
            new Vector2(-0.19f, 0.395f), // 2: Mid-left bend by Windmills
            new Vector2( 0.16f, 0.515f), // 3: Center-right Stone Bridge & Lighthouse curve
            new Vector2(-0.22f, 0.635f), // 4: Upper-left S-curve
            new Vector2( 0.23f, 0.750f), // 5: Upper-right coastal cliff curve
            new Vector2(-0.04f, 0.865f), // 6: Top-center harbor avenue (F098/F115: clean gap below Area chip even for Hard/Boss/padlock)
        };

        string ComputeMapKey()
        {
            int totalLv = App.I != null && App.I.levels != null ? App.I.levels.Count : 0;
            string key = Save.D.level + "|" + mapChapterOffset + "|" + totalLv;
            // U-343: past the last level the node to play shows the loop's level, which a replay won from the Map can change
            return LevelLoop.On ? key + "|" + LevelData.SlotAt(Save.D.level + 1) : key;
        }

        void EnsureMapShell()
        {
            if (map != null && (Mathf.Abs(UI.Size.x - mapBuiltW) > 1f || Mathf.Abs(UI.Size.y - mapBuiltH) > 1f))
            {
                map.name = "_oldMap";
                map.gameObject.SetActive(false);
                map.SetParent(null, false);
                Destroy(map.gameObject);
                map = null;
                mapCol = null;
                mapNodesLayer = null;
                mapTabBarRt = null;
                mapAreaChipTxt = null;
                mapCoins = null;
                mapPrevChGo = null;
                mapNextChGo = null;
                mapPlayBtnGo = null;
                mapSoonRt = null;
                mapSwipeComp = null;
                mapLayoutBottom = null;
                mapBuiltKey = null;
            }
            if (map != null) return;

            mapBuiltW = UI.Size.x;
            mapBuiltH = UI.Size.y;
            mapBuiltKey = null;

            map = UI.Full("map", UI.root);
            map.gameObject.SetActive(false);

            var bg = UI.Rect("bg", map, C.Hex("#56BFE6")); UI.Stretch(bg.rectTransform);

            // Full-bleed seamless illustrated coastal world map (ZERO vertical tile seams; clipped strictly to page bounds during U-338 tab slide!)
            var mapBgClip = UI.Full("bgClip", map);
            mapBgClip.gameObject.AddComponent<RectMask2D>();
            var plate = UI.Node("mapPlate", mapBgClip);
            plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 0.5f);
            plate.pivot = new Vector2(0.5f, 0.5f);
            plate.sizeDelta = new Vector2(864, 1536);
            plate.gameObject.AddComponent<PlateCover>().alwaysCover = true;

            var mapBg = UI.Img("bgImg", plate, "map-coastal-bg");
            mapBg.type = UnityEngine.UI.Image.Type.Simple;
            mapBg.raycastTarget = false;
            UI.Stretch(mapBg.rectTransform);

            mapCol = UI.SafeColumn("col", map, UI.MaxContentWidth);
            mapNodesLayer = UI.Node("nodes", mapCol);
            UI.Stretch(mapNodesLayer, 0f, 234f, 0f, 110f);

            // ---------------- FLOATING TOP HEADER (U-322 / F066 / F067: K1 centered "City Map" plaque + Area sub-pill + K1 gold-rimmed coin pill!) ----------------
            float mapK = HomeK1Scale(out _);
            var top = UI.Node("top", mapCol);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -24); top.sizeDelta = new Vector2(0, 68);

            var backBg = UI.Img("back", top, "ui-k-btn-blue");
            Overlays.ApplyK1Slice(backBg, mapK, 1.6f);
            UI.Place(backBg.rectTransform, new Vector2(0, 0.5f), new Vector2(10f * mapK, -2.2f * mapK), new Vector2(48f * mapK, 48f * mapK), new Vector2(0, 0.5f));
            var backBtn = backBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            backBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            backBtn.gameObject.AddComponent<UIPressSpring>();
            backBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); mapChapterOffset = 0; ShowHome(); });
            var backIc = UI.Img("ic", backBg.transform, "ui-ic-white-back");
            backIc.type = UnityEngine.UI.Image.Type.Simple; backIc.preserveAspect = true; backIc.raycastTarget = false;
            UI.Stretch(backIc.rectTransform, 10f * mapK, 12f * mapK, 12f * mapK, 8f * mapK);

            var mapTitlePlaque = UI.Img("mapTitlePlaque", top, "ui-k-hex-plate");
            mapTitlePlaque.raycastTarget = false;
            Overlays.ApplyK1Slice(mapTitlePlaque, mapK, 1.25f);
            UI.Place(mapTitlePlaque.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -1.9f * mapK), new Vector2(148f * mapK, 50f * mapK), new Vector2(0.5f, 0.5f));
            int mtFs = Mathf.Max(18, Mathf.RoundToInt(23f * mapK));
            var mapTitleTxt = UI.CardTxt("t", mapTitlePlaque.transform, "City Map", mtFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#071C4C"), 3.0f * mapK, 1.4f * mapK);
            mapTitleTxt.raycastTarget = false;
            mapTitleTxt.resizeTextForBestFit = true; mapTitleTxt.resizeTextMinSize = 16; mapTitleTxt.resizeTextMaxSize = mtFs;
            UI.Stretch(mapTitleTxt.rectTransform, 12f * mapK, 12f * mapK, 12f * mapK, 6f * mapK);

            var areaChip = UI.Img("mapAreaChip", top, "ui-k-hex-subpill");
            areaChip.raycastTarget = false;
            Overlays.ApplyK1Slice(areaChip, mapK, 1.25f);
            // F098: tuck Area chip cleanly under City Map plaque so it never touches top node padlock or Hard/Boss pill
            UI.Place(areaChip.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -6f * mapK), new Vector2(138f * mapK, 22f * mapK), new Vector2(0.5f, 0.5f));
            int acFs = Mathf.Max(13, Mathf.RoundToInt(13.5f * mapK));
            mapAreaChipTxt = UI.CardTxt("t", areaChip.transform, "", acFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter, C.Hex("#071C4C"), 1.8f * mapK, 0.8f * mapK);
            mapAreaChipTxt.raycastTarget = false;
            mapAreaChipTxt.resizeTextForBestFit = true; mapAreaChipTxt.resizeTextMinSize = 12; mapAreaChipTxt.resizeTextMaxSize = acFs;
            UI.Stretch(mapAreaChipTxt.rectTransform, 8f * mapK, 3f * mapK, 8f * mapK, 2f * mapK);

            mapCoins = Overlays.BuildK0CoinPill(top, new Vector2(1, 0.5f), new Vector2(-10f * mapK, 0f), out _, showPlus: false, onPlus: null, k: mapK * 0.88f);

            // Consistent 3-tab bottom navigation dock (MAP active!) matching Home & Shop IA 100%!
            var mapTabFit = TabBar(map, 2);
            mapTabBarRt = mapTabFit != null ? (RectTransform)mapTabFit.transform : null;

            // U-321(2,3) + U-338(b): Live side-by-side horizontal swipe to Home + vertical chapter swipe
            mapSwipeComp = map.gameObject.AddComponent<UISwipeGesture>();
            mapSwipeComp.mode = UISwipeGesture.Mode.HorizontalAndVertical;
            mapSwipeComp.trackRt = map;
            mapSwipeComp.verticalRt = mapNodesLayer;
            mapSwipeComp.canSwipeRight = true;
            mapSwipeComp.canSwipeLeft = false;
            mapSwipeComp.onHorizDrag = dx => OnTabHorizDrag(2, dx);
            mapSwipeComp.onHorizEnd = (dx, vx) => OnTabHorizEnd(2, dx, vx);
            mapSwipeComp.onSwipeRight = () => { mapChapterOffset = 0; ShowHome(); };
            mapSwipeComp.onSwipeDown = () => { mapChapterOffset += 5; ShowMap(); };
            mapSwipeComp.onSwipeUp = () => { mapChapterOffset -= 5; ShowMap(); };

            float mapKs = HomeK1Scale(out _);
            mapLayoutBottom = () =>
            {
                if (mapCol == null || mapPlayBtnGo == null) return;
                bool isPast = PastLast;
                float botSafe = mapCol.anchorMin.y > 0.001f ? mapCol.anchorMin.y * UI.Size.y : UI.BotSafeCss;
                TabBarSafeFitter.ComputeMetrics(botSafe, mapKs, out _, out _, out float activeTopScreen);
                float ctaY = (activeTopScreen - botSafe) + (isPast ? 18f : 16f) * mapKs;
                ((RectTransform)mapPlayBtnGo.transform).anchoredPosition = new Vector2(0f, ctaY);
                if (mapNodesLayer != null)
                {
                    // U-356 / F115: keep bottom node label pill cleanly above live CTA top across 1320, 1080, 750 & compact heights even when slot 0 is current 90pt
                    float ctaTopInCol = ctaY + (isPast ? 56f : 106f);
                    mapNodesLayer.offsetMin = new Vector2(0f, Mathf.Max(234f, ctaTopInCol + 28f));
                }
                if (mapPrevChGo != null) ((RectTransform)mapPrevChGo.transform).anchoredPosition = new Vector2(34f * mapKs - 22f, ctaY + 16f * mapKs);
            };
            if (mapTabFit != null) mapTabFit.onLayoutUpdated = mapLayoutBottom;
        }

        void RebuildMapDynamic(out RectTransform curNodeRt, out int prevSlotIdx, out int curSlotIdx)
        {
            curNodeRt = null;
            prevSlotIdx = -1;
            curSlotIdx = -1;
            if (map == null || mapCol == null || mapNodesLayer == null) return;

            string key = ComputeMapKey();
            if (mapBuiltKey == key && mapPlayBtnGo != null)
            {
                if (mapCoins != null) mapCoins.text = Save.D.coins.ToString("N0");
                mapLayoutBottom?.Invoke();
                return;
            }
            mapBuiltKey = key;

            ClearChildrenImmediateSafe(mapNodesLayer);
            if (mapPrevChGo != null) { mapPrevChGo.SetActive(false); mapPrevChGo.transform.SetParent(null, false); Destroy(mapPrevChGo); mapPrevChGo = null; }
            if (mapNextChGo != null) { mapNextChGo.SetActive(false); mapNextChGo.transform.SetParent(null, false); Destroy(mapNextChGo); mapNextChGo = null; }
            if (mapPlayBtnGo != null) { mapPlayBtnGo.SetActive(false); mapPlayBtnGo.transform.SetParent(null, false); Destroy(mapPlayBtnGo); mapPlayBtnGo = null; }
            mapSoonRt = null;

            // U-343: with LevelLoop.On the road goes on past the last level: the position after the one to play is always drawn
            // (locked), the nodes past the last level show what the loop gives them (App.Info)
            int totalLv = LevelLoop.On ? Mathf.Max(App.I.levels.Count, Save.D.level + 2) : App.I.levels.Count;
            int cur = Mathf.Max(0, Save.D.level);
            int curView = Mathf.Min(cur, Mathf.Max(0, totalLv - 1));

            int windowSize = 7;
            int maxStart = Mathf.Max(0, totalLv - windowSize);
            int defaultStart = Mathf.Clamp(curView - 5, 0, maxStart);
            int startIdx = Mathf.Clamp(defaultStart + mapChapterOffset, 0, maxStart);
            int endIdx = Mathf.Min(totalLv - 1, startIdx + windowSize - 1);

            for (int slot = 0; slot <= endIdx - startIdx && slot < MapRoadPts.Length; slot++)
            {
                int i = startIdx + slot;
                int k = i;
                var li = App.I.Info(i);
                Vector2 rp = MapRoadPts[slot];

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

                UnityEngine.UI.Image curGlow = null;
                UnityEngine.UI.Image[] curSparkles = null;
                if (isCur)
                {
                    curSlotIdx = slot;
                    if (slot > 0) prevSlotIdx = slot - 1;
                    var glow = UI.Img("glow", mapNodesLayer, "fx-sunburst-rays");
                    glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
                    UI.Place(glow.rectTransform, nodeAnchor, Vector2.zero, new Vector2(166, 166), new Vector2(0.5f, 0.5f));
                    glow.gameObject.AddComponent<SlowSpin>();
                    curGlow = glow;

                    Vector2[] spOff = { new Vector2(-46, 36), new Vector2(48, 28), new Vector2(40, -34) };
                    float[] spSz = { 24f, 20f, 18f };
                    curSparkles = new UnityEngine.UI.Image[spOff.Length];
                    for (int s = 0; s < spOff.Length; s++)
                    {
                        var sp = UI.Img("sp" + s, mapNodesLayer, "fx-sparkle-4pt");
                        sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                        UI.Place(sp.rectTransform, nodeAnchor, spOff[s], new Vector2(spSz[s], spSz[s]), new Vector2(0.5f, 0.5f));
                        curSparkles[s] = sp;
                    }
                }

                var node = UI.Btn("node" + i, mapNodesLayer, spr, (i + 1).ToString(), isCur ? 32 : 26,
                    () => { if (k <= Save.D.level) App.I.Gate("map", () => { Motion.FlashTransition(); App.I.PlayLevel(k); }); },   // U-319
                    isLock ? C.Hex("#DDE5F0") : Color.white, numOl);
                if (isCur)
                {
                    curNodeRt = (RectTransform)node.transform;
                    var pulse = node.gameObject.AddComponent<UIMapNodePulse>();
                    pulse.glowImg = curGlow;
                    pulse.sparkles = curSparkles;
                }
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
                    if (!isCur)
                    {
                        var ck = UI.Img("doneCk", node.transform, "ui-badge-check-green");
                        ck.type = UnityEngine.UI.Image.Type.Simple; ck.preserveAspect = true; ck.raycastTarget = false;
                        UI.Place(ck.rectTransform, new Vector2(1, 1), (isBoss || isHard) ? new Vector2(6, -4) : new Vector2(3, 3), new Vector2(24, 24), new Vector2(1, 1));
                    }
                    if (li != null && !string.IsNullOrEmpty(li.name))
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

            float mapColK = HomeK1Scale(out _);
            float arrowLeftX = 34f * mapColK - 22f;
            if (startIdx > 0)
            {
                var prevBtn = UI.Btn("prevCh", mapCol, "ui-pill-dark-trans", null, 0, () => { mapChapterOffset -= 5; ShowMap(); });
                mapPrevChGo = prevBtn.gameObject;
                UI.Place((RectTransform)prevBtn.transform, new Vector2(0, 0), new Vector2(arrowLeftX, 152), new Vector2(44, 44), new Vector2(0, 0));
                var pIc = UI.Img("ic", prevBtn.transform, "ui-ic-white-back"); pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                UI.Stretch(pIc.rectTransform, 10f, 10f, 10f, 10f); pIc.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            }
            if (endIdx < totalLv - 1)
            {
                var nextChBtn = UI.Btn("nextCh", mapCol, "ui-pill-dark-trans", null, 0, () => { mapChapterOffset += 5; ShowMap(); });
                mapNextChGo = nextChBtn.gameObject;
                UI.Place((RectTransform)nextChBtn.transform, new Vector2(0, 1), new Vector2(arrowLeftX, -118), new Vector2(44, 44), new Vector2(0, 1));
                var nIc = UI.Img("ic", nextChBtn.transform, "ui-ic-white-back"); nIc.type = UnityEngine.UI.Image.Type.Simple; nIc.preserveAspect = true; nIc.raycastTarget = false;
                UI.Stretch(nIc.rectTransform, 10f, 10f, 10f, 10f); nIc.transform.localRotation = Quaternion.Euler(0, 0, -90f);
            }

            // F083: Show Area number matching current level (when visible in this page) or page midpoint so Home and City Map always agree
            int focusLv = (curView >= startIdx && curView <= endIdx) ? curView : (startIdx + endIdx) / 2;
            int mapAreaNum = (focusLv / 10) + 1;
            if (mapAreaChipTxt != null)
                mapAreaChipTxt.text = "Area " + mapAreaNum + " · Lv." + (startIdx + 1) + "–" + (endIdx + 1);
            if (mapCoins != null)
                mapCoins.text = Save.D.coins.ToString("N0");

            // Keep top header above newly added scroll arrows
            var mapTopTr = mapCol.Find("top");
            if (mapTopTr != null) mapTopTr.SetAsLastSibling();

            int nx = Mathf.Max(0, Save.D.level);
            bool mapPast = PastLast;
            var nxInfo = App.I.Info(nx);
            bool nxBoss = !mapPast && nxInfo != null && nxInfo.boss;
            bool nxHard = !mapPast && nxInfo != null && nxInfo.hard && !nxBoss;
            // VI-TRI #18 & #19: Map Play CTA uses thin-rim Home CTA sprite + Lilita One font + centered cluster with aligned play triangle
            UnityEngine.UI.Button play = null;
            play = UI.Btn("play", mapCol, mapPast ? "ui-k-btn-blue" : nxBoss ? "ui-k-cta-boss" : nxHard ? "ui-k-cta-hard" : "ui-k-cta-normal", null, 0, () =>
            {
                if (mapPast) { Services.Haptics.Play("play_tap"); BumpSoonLabel(play != null ? (RectTransform)play.transform : null); return; }
                App.I.Gate("map", () => { Motion.FlashTransition(); App.I.PlayLevel(nx); });   // U-319
            });
            mapPlayBtnGo = play.gameObject;
            mapSoonRt = mapPast ? (RectTransform)play.transform : null;
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, mapPast ? 138f : 124f), mapPast ? new Vector2(236f, 56f) : new Vector2(268f, 106f), new Vector2(0.5f, 0));
            if (play.targetGraphic is UnityEngine.UI.Image mpIm)
            {
                if (mapPast)
                {
                    var mpSpring = play.GetComponent<UIPressSpring>();
                    if (mpSpring != null) mpSpring.enabled = false;
                    play.transition = Selectable.Transition.None;
                    mpIm.color = new Color(0.76f, 0.85f, 0.98f, 1f);
                    Overlays.ApplyK1Slice(mpIm, mapColK, 1.45f);
                }
                else
                {
                    mpIm.type = UnityEngine.UI.Image.Type.Simple;
                }
            }
            var ph2 = UI.Node("h", play.transform); UI.Stretch(ph2, mapPast ? 26f : 26f, mapPast ? 14f : 20f, mapPast ? 26f : 30f, mapPast ? 9f : 14f);
            var pl2 = ph2.gameObject.AddComponent<HorizontalLayoutGroup>();
            pl2.spacing = 8f; pl2.childAlignment = TextAnchor.MiddleCenter;
            pl2.childControlWidth = true; pl2.childControlHeight = false; pl2.childForceExpandWidth = false; pl2.childForceExpandHeight = false;
            if (!mapPast)
            {
                var pTriSlot = UI.Node("triSlot", ph2);
                pTriSlot.sizeDelta = new Vector2(20f, 34f);
                var pTriLe = pTriSlot.gameObject.AddComponent<LayoutElement>(); pTriLe.preferredWidth = 20f; pTriLe.preferredHeight = 34f;
                var pTri = UI.Img("tri", pTriSlot, "ui-ic-white-playtri"); pTri.type = UnityEngine.UI.Image.Type.Simple; pTri.preserveAspect = true; pTri.raycastTarget = false;
                UI.Place(pTri.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -1.5f), new Vector2(20f, 22f));
            }
            var playT = mapPast
                ? UI.CardTxt("t", ph2, "New Levels Soon", 18, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.4f, 1.2f)
                : UI.CardTxt("t", ph2, "Level " + (nx + 1), 32, Color.white, TextAnchor.MiddleCenter, nxBoss ? C.Hex("#5A080C") : nxHard ? C.Hex("#2A0C66") : C.Hex("#0A2358"), 3.8f, 1.8f);
            playT.resizeTextForBestFit = true; playT.resizeTextMinSize = 15; playT.resizeTextMaxSize = mapPast ? 18 : 32;
            playT.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            playT.rectTransform.sizeDelta = new Vector2(140, 40);

            if (mapSwipeComp != null)
            {
                mapSwipeComp.canSwipeDown = endIdx < totalLv - 1;
                mapSwipeComp.canSwipeUp = startIdx > 0;
            }
            mapLayoutBottom?.Invoke();
        }

        public void ShowMap()
        {
            int prevTab = lastActiveTab;
            lastActiveTab = 2;
            HideAll();
            EnsureMapShell();
            RebuildMapDynamic(out var curNodeRt, out int prevSlotIdx, out int curSlotIdx);
            map.gameObject.SetActive(true);
            map.SetAsLastSibling();
            if (mapCoins != null) mapCoins.text = Save.D.coins.ToString("N0");

            // U-305 Batch 2: Tab slide + active icon bounce when switching from Shop/Home
            if (prevTab >= 0 && prevTab != 2)
            {
                var actIc = mapTabBarRt != null ? mapTabBarRt.Find("inner/tab2/ic") as RectTransform : null;
                Motion.TabEnter(mapCol, actIc, 1f);
            }

            // U-305 Batch 2: When opening Map after advancing a level, run a golden light trail from previous node to new current node (0.42 s OutCubic, <= 6 particles, RM-safe)
            int cur = Mathf.Max(0, Save.D.level);
            bool justAdvanced = lastMapCurLevel >= 0 && cur > lastMapCurLevel && prevSlotIdx >= 0 && curSlotIdx >= 0;
            lastMapCurLevel = cur;
            if (justAdvanced && !Save.D.rm && mapNodesLayer != null)
            {
                Vector2 a0 = new Vector2(0.5f + MapRoadPts[prevSlotIdx].x, MapRoadPts[prevSlotIdx].y);
                Vector2 a1 = new Vector2(0.5f + MapRoadPts[curSlotIdx].x, MapRoadPts[curSlotIdx].y);
                Vector2 mid = (a0 + a1) * 0.5f + new Vector2((a1.x - a0.x) * -0.18f, 0.025f);
                var orb = UI.Img("pathOrb", mapNodesLayer, "ui-glow-round-soft", new Color(1f, 0.92f, 0.40f, 0.95f));
                orb.type = UnityEngine.UI.Image.Type.Simple; orb.raycastTarget = false;
                UI.Place(orb.rectTransform, a0, Vector2.zero, new Vector2(44f, 44f), new Vector2(0.5f, 0.5f));
                var trail = new UnityEngine.UI.Image[4];
                for (int ti = 0; ti < trail.Length; ti++)
                {
                    var dot = UI.Img("pathDot" + ti, mapNodesLayer, "fx-sparkle-4pt", C.Hex("#FFE65C"));
                    dot.type = UnityEngine.UI.Image.Type.Simple; dot.preserveAspect = true; dot.raycastTarget = false;
                    UI.Place(dot.rectTransform, a0, Vector2.zero, new Vector2(18f - ti * 2f, 18f - ti * 2f), new Vector2(0.5f, 0.5f));
                    trail[ti] = dot;
                }
                var targetNodeRef = curNodeRt;
                UI.Run(UI.Tween(Motion.MapPathRunDur, x =>
                {
                    float e = Motion.OutCubic(x);
                    float inv = 1f - e;
                    Vector2 p = inv * inv * a0 + 2f * inv * e * mid + e * e * a1;
                    if (orb != null)
                    {
                        orb.rectTransform.anchorMin = orb.rectTransform.anchorMax = p;
                        orb.rectTransform.localScale = Vector3.one * (0.85f + 0.45f * Mathf.Sin(x * Mathf.PI));
                        orb.color = new Color(1f, 0.92f, 0.40f, x < 0.85f ? 0.95f : Mathf.Lerp(0.95f, 0f, (x - 0.85f) / 0.15f));
                    }
                    for (int ti = 0; ti < trail.Length; ti++)
                    {
                        var dot = trail[ti];
                        if (dot == null) continue;
                        float te = Mathf.Clamp01(e - (ti + 1) * 0.08f);
                        float tinv = 1f - te;
                        Vector2 tp = tinv * tinv * a0 + 2f * tinv * te * mid + te * te * a1;
                        dot.rectTransform.anchorMin = dot.rectTransform.anchorMax = tp;
                        dot.color = new Color(1f, 0.92f, 0.45f, Mathf.Clamp01(1f - x) * (0.85f - ti * 0.15f));
                    }
                    if (x >= 0.999f)
                    {
                        if (targetNodeRef != null) UI.Bump(targetNodeRef, 1.18f, 0.22f);
                        if (orb != null) Destroy(orb.gameObject);
                        for (int ti = 0; ti < trail.Length; ti++) if (trail[ti] != null) Destroy(trail[ti].gameObject);
                    }
                }));
            }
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

        // ---------------------------------------------------------------- U-281: Settings in unified K1/K2 card frame
        public void ShowSettings(Action onClose)
        {
            if (settings != null) Destroy(settings.gameObject);
            float k = Overlays.K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            settings = UI.Full("settings", UI.root);
            settings.SetAsLastSibling();
            var cleanup = HideBackdropHudForModal(settings.gameObject);
            var setDim = Overlays.BuildK1Backdrop(settings, k, out _, 0.88f);
            var col = UI.SafeColumn("col", settings, UI.MaxContentWidth);

            Action closeSettings = () =>
            {
                if (cleanup != null) cleanup.RestoreNow();
                if (settings != null)
                {
                    var go = settings.gameObject;
                    var pTr = settings.Find("col/panel");
                    settings = null;
                    Motion.ModalClose(go, pTr);
                }
                Save.Write(); onClose?.Invoke(); Refresh();
            };

            var panel = UI.Img("panel", col, "ui-k-card-blue");
            Overlays.ApplyK1Slice(panel, k);
            Overlays.AttachK1Skyline(panel, k);
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.49f), Vector2.zero, new Vector2(396f * k, 460f * k));
            // U-321(5): Pull down to dismiss Settings card
            var setSwipe = panel.gameObject.AddComponent<UISwipeGesture>();
            setSwipe.mode = UISwipeGesture.Mode.PullDownDismiss;
            setSwipe.trackRt = panel.rectTransform;
            setSwipe.fadeBackdrop = setDim;
            setSwipe.onDismiss = closeSettings;

            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(22f * k), Mathf.RoundToInt(22f * k), Mathf.RoundToInt(68f * k), Mathf.RoundToInt(24f * k));
            vlg.spacing = (shortScr ? 10f : 12f) * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", panel.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 44f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(26, Mathf.RoundToInt(42f * k));
            var hTxt = UI.CardTxt("t", header.transform, "Settings", hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.2f * k, 2.0f * k);
            UI.Stretch(hTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            float xSz = Mathf.Max(52f, 88f * k);
            var closeBg = UI.Img("closeX", panel.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(14f * k, 55f * k), new Vector2(xSz, xSz), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closeSettings(); });

            // Cream well holding toggle rows (VI-TRI #24: compensate cream well bottom lip so top & bottom optical padding match)
            var well = Overlays.BuildK0Well(panel.transform, out var wellContent, raysOffsetY: 0f, withRays: false, k: k);
            var wellV = well.gameObject.AddComponent<VerticalLayoutGroup>();
            wellV.padding = new RectOffset(Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(12f * k), Mathf.RoundToInt(8f * k));
            wellV.childControlWidth = true; wellV.childControlHeight = true;
            wellV.childForceExpandWidth = true; wellV.childForceExpandHeight = false;
            var wellCsf = well.gameObject.AddComponent<ContentSizeFitter>();
            wellCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            wellCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var togVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            togVlg.spacing = 8f * k;
            togVlg.childAlignment = TextAnchor.UpperCenter;
            togVlg.childControlWidth = true; togVlg.childControlHeight = true;
            togVlg.childForceExpandWidth = true; togVlg.childForceExpandHeight = false;

            // U-293: saved at once (was only on close: a kill with Settings open lost it)
            ToggleRowLayout(wellContent, "Sound", () => !Save.D.mute, v => { Save.D.mute = !v; Save.Write(); }, "ui-ic-white-sound");
            ToggleRowLayout(wellContent, "Music", () => Save.D.music, v => { Save.D.music = v; Save.Write(); }, "ui-ic-white-music");
            if (Application.isMobilePlatform)
                ToggleRowLayout(wellContent, "Vibration", () => Save.D.vib, v => { Save.D.vib = v; if (v) Services.Haptics.Play("toggle_on"); else Services.Haptics.Cancel(null); }, "ui-ic-white-vib");   // U-109 + U-304(5)
            // U-240(2): no "Confirm Boosters" row — nothing ever read Save.D.bconf (the field stays so old saves load)
            ToggleRowLayout(wellContent, "Reduce Motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, "ui-ic-white-motion");

            float doneH = (shortScr ? 82f : 92f) * k;
            var doneWrap = UI.Node("doneWrap", panel.transform);
            doneWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = doneH;
            var done = UI.Btn("done", doneWrap, "ui-k-btn-green", null, 0, () => { AudioMan.I.Sfx("tap"); closeSettings(); });
            if (done.targetGraphic is UnityEngine.UI.Image dIm) Overlays.ApplyK1Slice(dIm, k);
            UI.Place((RectTransform)done.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(332f * k, doneH));
            var doneTxt = UI.CardTxt("t", done.transform, "Done", Mathf.Max(24, Mathf.RoundToInt(36f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.8f * k, 1.8f * k);
            UI.Stretch(doneTxt.rectTransform, 42f * k, 22f * k, 42f * k, 14f * k);

            // U-228 (Apple 3.1.1): Restore Purchases in Settings too, wherever a store can answer it
            if (Store.CanRestore)
            {
                float restH = Mathf.Max(50f, 58f * k);
                var restWrap = UI.Node("restoreWrap", panel.transform);
                restWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = restH;
                var rest = UI.Btn("restorePurchases", restWrap, "ui-k-btn-blue", null, 0, () => { AudioMan.I.Sfx("tap"); Store.Restore(); });
                if (rest.targetGraphic is UnityEngine.UI.Image rIm) Overlays.ApplyK1Slice(rIm, k, 1.45f);
                UI.Place((RectTransform)rest.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f * k, restH));
                var restT = UI.CardTxt("t", rest.transform, "Restore Purchases", Mathf.Max(16, Mathf.RoundToInt(20f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.4f * k, 1.1f * k);
                restT.resizeTextForBestFit = true; restT.resizeTextMinSize = 14; restT.resizeTextMaxSize = restT.fontSize;
                UI.Stretch(restT.rectTransform, 36f * k, 14f * k, 36f * k, 9f * k);
            }

            // U-229 (App Store 1.0): Privacy Policy / Support links; placed above Reset Progress so Reset sits separated at the bottom
            bool hasPrivacy = !string.IsNullOrEmpty(PrivacyPolicyUrl), hasSupport = !string.IsNullOrEmpty(SupportUrl);
            if (hasPrivacy || hasSupport)
            {
                float linkH = Mathf.Max(48f, 54f * k);
                var linkWrap = UI.Node("linksWrap", panel.transform);
                linkWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = linkH;
                bool both = hasPrivacy && hasSupport;
                float lw = both ? 160f * k : 300f * k;
                float lx = both ? 86f * k : 0f;
                if (hasPrivacy)
                {
                    var pb = UI.Btn("privacyPolicy", linkWrap, "ui-k2-btn-grey", null, 0, () => { AudioMan.I.Sfx("tap"); Application.OpenURL(PrivacyPolicyUrl); });
                    if (pb.targetGraphic is UnityEngine.UI.Image pIm) Overlays.ApplyK1Slice(pIm, k, 1.45f);
                    UI.Place((RectTransform)pb.transform, new Vector2(0.5f, 0.5f), new Vector2(-lx, 0f), new Vector2(lw, linkH));
                    var pt = UI.CardTxt("t", pb.transform, "Privacy Policy", Mathf.Max(15, Mathf.RoundToInt(16f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#243047"), 2.0f * k, 1.0f * k);
                    pt.resizeTextForBestFit = true; pt.resizeTextMinSize = 13; pt.resizeTextMaxSize = pt.fontSize;
                    UI.Stretch(pt.rectTransform, 20f * k, 13f * k, 20f * k, 8f * k);
                }
                if (hasSupport)
                {
                    var sb = UI.Btn("support", linkWrap, "ui-k2-btn-grey", null, 0, () => { AudioMan.I.Sfx("tap"); Application.OpenURL(SupportUrl); });
                    if (sb.targetGraphic is UnityEngine.UI.Image sIm) Overlays.ApplyK1Slice(sIm, k, 1.45f);
                    UI.Place((RectTransform)sb.transform, new Vector2(0.5f, 0.5f), new Vector2(lx, 0f), new Vector2(lw, linkH));
                    var st = UI.CardTxt("t", sb.transform, "Support", Mathf.Max(15, Mathf.RoundToInt(16f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#243047"), 2.0f * k, 1.0f * k);
                    st.resizeTextForBestFit = true; st.resizeTextMinSize = 13; st.resizeTextMaxSize = st.fontSize;
                    UI.Stretch(st.rectTransform, 20f * k, 13f * k, 20f * k, 8f * k);
                }
            }

            // U-234(2): subtle bottom text link for Reset Progress (no red frame, below Privacy/Support, separated from Restore, >= 44 pt hit target)
            var restartWrap = UI.Node("restartWrap", panel.transform);
            restartWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
            var restart = UI.Btn("restartAll", restartWrap, null, null, 0, () => { AudioMan.I.Sfx("tap"); ConfirmRestart(panel.transform); });
            if (restart.targetGraphic is UnityEngine.UI.Image rBg) rBg.color = Color.clear;
            UI.Place((RectTransform)restart.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(220f * k, 44f));
            var rt = UI.CardTxt("t", restart.transform, "Reset Progress", Mathf.Max(16, Mathf.RoundToInt(18f * k)), C.Hex("#FFB0AC"), TextAnchor.MiddleCenter, C.Hex("#3A0A10"), 1.8f * k, 0.8f * k);
            UI.Stretch(rt.rectTransform, 8f, 2f, 8f, 2f);

            Motion.ModalOpen(panel.transform);
        }

        // U-229: URLs chốt bởi Khai 29/12; "" = the button is hidden (Settings)
        public const string PrivacyPolicyUrl = "https://floormen.tech/cityblast/privacy";
        public const string SupportUrl = "https://floormen.tech/cityblast/support";

        public static void ToggleRowLayout(Transform parent, string label, Func<bool> get, Action<bool> set, string iconName = null)
        {
            float k = Overlays.K1Scale();
            var row = UI.Img("row " + label, parent, "ui-k2-offer-tile");
            Overlays.ApplyK1Slice(row, k);
            var le = row.gameObject.AddComponent<LayoutElement>();
            float rowH = Mathf.Max(48f, 54f * k);
            le.preferredHeight = rowH; le.minHeight = rowH;

            float textLeft = 16f * k;
            if (!string.IsNullOrEmpty(iconName))
            {
                var ic = UI.Img("ic", row.transform, iconName, C.Hex("#1C4FAE"));
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(14f * k, 0f), new Vector2(24f * k, 24f * k), new Vector2(0, 0.5f));
                textLeft = 46f * k;
            }

            int lblFs = Mathf.Max(16, Mathf.RoundToInt(20f * k));
            var t = UI.CardTxt("t", row.transform, label, lblFs, C.Hex("#17357D"), TextAnchor.MiddleLeft);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 14; t.resizeTextMaxSize = lblFs;
            UI.Stretch(t.rectTransform, textLeft, 4f * k, 86f * k, 4f * k);

            bool cur = get();
            var tog = UI.Img("tog", row.transform, cur ? "tog-on" : "tog-off");
            tog.type = UnityEngine.UI.Image.Type.Simple; tog.preserveAspect = true; tog.raycastTarget = false;
            tog.color = cur ? Color.white : C.Hex("#889BB8");
            UI.Place(tog.rectTransform, new Vector2(1, 0.5f), new Vector2(-12f * k, 0f), new Vector2(62f * k, 30f * k), new Vector2(1, 0.5f));

            var b = row.gameObject.AddComponent<UnityEngine.UI.Button>();
            b.targetGraphic = row;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() =>
            {
                bool v = !get(); set(v); Save.Write();
                tog.sprite = UI.S(v ? "tog-on" : "tog-off");
                tog.color = v ? Color.white : C.Hex("#889BB8");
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
            float k = Overlays.K1Scale();
            // LEAD-15: mount directly on UI.root with closeX so Android Back closes ONLY ConfirmRestart, and use K2 sliced red button inside card padding
            var r = UI.Full("confirm", UI.root);
            r.SetAsLastSibling();
            UI.Blocker(r, new Color(3f / 255f, 4f / 255f, 12f / 255f, 0.80f));
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var card = UI.Img("p", col, "ui-k-card-blue");
            Overlays.ApplyK1Slice(card, k);
            Overlays.AttachK1Skyline(card, k);
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(388f * k, 360f * k));
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(28f * k), Mathf.RoundToInt(28f * k), Mathf.RoundToInt(68f * k), Mathf.RoundToInt(32f * k));
            vlg.spacing = 14f * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", card.transform, "ui-k-header-red");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 44f * k), new Vector2(412f * k, 114f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(24, Mathf.RoundToInt(36f * k));
            var hTxt = UI.CardTxt("t", header.transform, "Reset Progress?", hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#6E0B08"), 3.8f * k, 1.8f * k);
            hTxt.resizeTextForBestFit = true; hTxt.resizeTextMinSize = 20; hTxt.resizeTextMaxSize = hFs;
            UI.Stretch(hTxt.rectTransform, 28f * k, 22f * k, 28f * k, 12f * k);

            Action closeConfirm = () => { if (r != null) Motion.ModalClose(r.gameObject, card != null ? card.transform : null); };
            var closeBg = UI.Img("closeX", card.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(82f * k, 82f * k), new Vector2(1f, 1f));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closeConfirm(); });

            // U-234(2) + U-322: concise explicit warning that purchased coins/boosters can't be restored
            var well = Overlays.BuildK0Well(card.transform, out var wellContent, raysOffsetY: 0f, withRays: false, k: k);
            var wV = well.gameObject.AddComponent<VerticalLayoutGroup>();
            wV.padding = new RectOffset(Mathf.RoundToInt(14f * k), Mathf.RoundToInt(14f * k), Mathf.RoundToInt(14f * k), Mathf.RoundToInt(14f * k));
            wV.childControlWidth = true; wV.childControlHeight = true;
            wV.childForceExpandWidth = true; wV.childForceExpandHeight = false;
            var wCsf = well.gameObject.AddComponent<ContentSizeFitter>();
            wCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            wCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var cVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            cVlg.spacing = 8f * k; cVlg.childAlignment = TextAnchor.MiddleCenter;
            cVlg.childControlWidth = true; cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true; cVlg.childForceExpandHeight = false;

            var t2 = UI.CardTxt("t2", wellContent, "Resets levels, coins & boosters.", Mathf.Max(16, Mathf.RoundToInt(19f * k)), C.Hex("#17357D"), TextAnchor.MiddleCenter);
            t2.horizontalOverflow = HorizontalWrapMode.Wrap;
            t2.gameObject.AddComponent<LayoutElement>().preferredHeight = 38f * k;

            var t3 = UI.CardTxt("t3", wellContent, "Purchases cannot be restored.", Mathf.Max(16, Mathf.RoundToInt(17f * k)), C.Hex("#C81E14"), TextAnchor.MiddleCenter);
            t3.horizontalOverflow = HorizontalWrapMode.Wrap;
            t3.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f * k;

            var btnRow = UI.Node("btns", card.transform);
            btnRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 76f * k;
            var bh = btnRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            bh.spacing = 14f * k; bh.childControlWidth = true; bh.childControlHeight = true;
            bh.childForceExpandWidth = true; bh.childForceExpandHeight = true;

            var cancel = UI.Btn("cancel", btnRow, "ui-k-btn-blue", null, 0, () => { AudioMan.I.Sfx("tap"); closeConfirm(); });
            if (cancel.targetGraphic is UnityEngine.UI.Image cIm) Overlays.ApplyK1Slice(cIm, k, 1.35f);
            var ct2 = UI.CardTxt("t", cancel.transform, "Cancel", Mathf.Max(20, Mathf.RoundToInt(25f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 3.0f * k, 1.4f * k);
            UI.Stretch(ct2.rectTransform, 22f * k, 18f * k, 22f * k, 12f * k);

            var ok = UI.Btn("restart", btnRow, "ui-k2-btn-blast-red", null, 0, () => { AudioMan.I.Sfx("tap"); Save.Restart(); if (r != null) Destroy(r.gameObject); if (settings != null) { Destroy(settings.gameObject); settings = null; } ShowHome(); });
            if (ok.targetGraphic is UnityEngine.UI.Image okIm) Overlays.ApplyK1Slice(okIm, k, 1.35f);
            var okT = UI.CardTxt("t", ok.transform, "Reset", Mathf.Max(20, Mathf.RoundToInt(25f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#6B0E0A"), 3.0f * k, 1.4f * k);
            UI.Stretch(okT.rectTransform, 22f * k, 18f * k, 22f * k, 12f * k);

            Motion.ModalOpen(card.transform);
        }

        // ---------------------------------------------------------------- U-281 + U-338: Cached K2 Shop (shell + dynamic offers/bundles/boosters + coin packs/footer)
        string ComputeShopDynKey(OfferPick shopOffer)
        {
            GameClock.Read();
            int piggy = SyncPiggyBank(false);
            bool dailyCan = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);
            var sb = new System.Text.StringBuilder(256);
            sb.Append(Save.D.level).Append('|').Append(Save.D.coins).Append('|')
              .Append(Save.D.shop.noAds ? '1' : '0').Append(Save.D.shop.starter ? '1' : '0')
              .Append('|').Append(piggy).Append('|').Append(dailyCan ? '1' : '0')
              .Append(':').Append(Save.D.shop.gift.claims).Append(':').Append(GameClock.Day)
              .Append('|').Append((int)shopOffer.kind).Append(':').Append(shopOffer.id ?? "").Append(':').Append(shopOffer.secsLeft > 0 ? '1' : '0')
              .Append('|').Append(Store.asRelease ? '1' : '0').Append(Store.CanSell ? '1' : '0').Append(Store.NoAdsForSale ? '1' : '0')
              .Append(Services.RewardedOn ? '1' : '0');
            if (!string.IsNullOrEmpty(shopOffer.id))
                sb.Append('|').Append(Store.Sellable(shopOffer.id) ? '1' : '0').Append(':').Append(Store.Price(shopOffer.id) ?? "");
            sb.Append('|').Append(Store.Sellable(Iap.Piggy.id) ? '1' : '0').Append(':').Append(Store.Price(Iap.Piggy.id) ?? "")
              .Append('|').Append(Store.Price(Iap.NoAds.id) ?? "")
              .Append('|').Append(Store.Sellable(Iap.BundleSmall.id) ? '1' : '0').Append(':').Append(Store.Price(Iap.BundleSmall.id) ?? "")
              .Append('|').Append(Store.Sellable(Iap.BundleMega.id) ? '1' : '0').Append(':').Append(Store.Price(Iap.BundleMega.id) ?? "");
            foreach (var b in Boosters.All)
                sb.Append('|').Append(b.key).Append(':').Append(Boosters.Unlocked(b.key) ? '1' : '0').Append(':').Append(Boosters.Stock(b.key));
            return sb.ToString();
        }

        string ComputeShopCoinKey()
        {
            var sb = new System.Text.StringBuilder(256);
            sb.Append(Store.asRelease ? '1' : '0').Append(Store.CanSell ? '1' : '0')
              .Append(Store.CanRestore ? '1' : '0').Append(Store.Sandbox ? '1' : '0')
              .Append(Store.Live ? '1' : '0').Append(Store.Waiting ? '1' : '0');
            for (int i = 0; i < Iap.Coins.Length; i++)
            {
                string id = Iap.Coins[i].id;
                sb.Append('|').Append(Store.Sellable(id) ? '1' : '0').Append(':').Append(Store.Price(id) ?? "");
            }
            return sb.ToString();
        }

        void EnsureShopShell()
        {
            if (shop != null && (Mathf.Abs(UI.Size.x - shopBuiltW) > 1f || Mathf.Abs(UI.Size.y - shopBuiltH) > 1f))
            {
                shop.name = "_oldShop";
                shop.gameObject.SetActive(false);
                shop.SetParent(null, false);
                Destroy(shop.gameObject);
                shop = null;
                shopScrollRef = null;
                shopContentRt = null;
                shopListHostRt = null;
                shopTabBarRt = null;
                shopCoins = null;
                shopCoinPill = null;
                starterTimerTxt = null;
                shopDynItems.Clear();
                shopCoinItems.Clear();
                shopDynKey = null;
                shopCoinKey = null;
            }
            if (shop != null) return;

            shopBuiltW = UI.Size.x;
            shopBuiltH = UI.Size.y;
            shopDynKey = null;
            shopCoinKey = null;
            shopDynItems.Clear();
            shopCoinItems.Clear();
            starterTimerTxt = null;

            float k = Overlays.K1Scale();
            float ks = HomeK1Scale(out _);
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            shop = UI.Full("shop", UI.root);
            shop.gameObject.SetActive(false);
            // Fullscreen K2 royal-blue vertical gradient (#1A55BF -> #081D52) + 45-deg diagonal stripes
            var bg = UI.Img("bg", shop, "ui-k2-shop-bg");
            bg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Stretch(bg.rectTransform);
            var bgStripes = UI.Node("bgStripes", shop);
            UI.Stretch(bgStripes);
            var bgRaw = bgStripes.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            bgRaw.raycastTarget = false;
            var stripeTex = Resources.Load<Texture2D>("UI/ui-k-skyline-tile");
            if (stripeTex != null) bgRaw.texture = stripeTex;
            var bgTiler = bgStripes.gameObject.AddComponent<K1SkylineTiler>();
            bgTiler.tileW = 56f * k; bgTiler.tileH = 56f * k; bgTiler.RefreshNow();

            var col = UI.SafeColumn("col", shop, UI.MaxContentWidth);

            // Fixed K2 royal-blue top header bar height: clears top safe area + coin pill / "Shop" title + breathing room so scrolled cards never slip under the header
            float coinTopY = shortScr ? 10f * k : Mathf.Max(10f * k, 32f * k - UI.TopSafeCss * 0.5f);
            float topBarRowH = 54f * k;
            float headerTotalH = UI.TopSafeCss + coinTopY + topBarRowH + (shortScr ? 8f : 10f) * k;

            // Scrollable content sits strictly between the fixed K2 top header bar and the shared K1 TabBar (synced live by TabBarSafeFitter)
            TabBarSafeFitter.ComputeMetrics(UI.BotSafeCss, ks, out _, out float initTabTotalH, out _);
            float colW = Mathf.Min(UI.Size.x, UI.MaxContentWidth);
            var listHost = UI.Node("listHost", shop);
            shopListHostRt = listHost;
            listHost.anchorMin = new Vector2(0.5f, 0f); listHost.anchorMax = new Vector2(0.5f, 1f);
            listHost.pivot = new Vector2(0.5f, 0.5f);
            listHost.offsetMin = new Vector2(-colW * 0.5f, Mathf.Max(0f, initTabTotalH - 6f * ks));
            listHost.offsetMax = new Vector2(colW * 0.5f, -headerTotalH);
            int padX = Mathf.RoundToInt(14f * k);
            var shopScroll = UI.ScrollList("scroll", listHost, out var content, Mathf.Max(14f, 16f * k), new RectOffset(padX, padX, 0, Mathf.RoundToInt(74f * k)));
            shopScrollRef = shopScroll;
            shopContentRt = content;

            // -------- HERO HEADER (U-333: drop redundant red "Special Offers" banner pill; hero art sits cleanly above first card) --------
            float heroSkyH = (shortScr ? 178f : 202f) * k;
            float heroTotalH = heroSkyH;
            var heroNode = UI.Node("shopHero", content);
            heroNode.gameObject.AddComponent<LayoutElement>().preferredHeight = heroTotalH;

            var heroSky = UI.Img("heroSky", heroNode, "ui-k2-shop-hero-bg");
            heroSky.type = UnityEngine.UI.Image.Type.Simple;
            heroSky.raycastTarget = false;
            heroSky.rectTransform.anchorMin = new Vector2(0f, 0f);
            heroSky.rectTransform.anchorMax = new Vector2(1f, 1f);
            heroSky.rectTransform.pivot = new Vector2(0.5f, 1f);
            heroSky.rectTransform.offsetMin = new Vector2(-padX - 4f, 0f);
            heroSky.rectTransform.offsetMax = new Vector2(padX + 4f, 0f);
            heroSky.gameObject.AddComponent<RectMask2D>();

            var heroRays = UI.Img("rays", heroSky.transform, "ui-k-well-rays", new Color(1f, 1f, 1f, 0.30f));
            heroRays.type = UnityEngine.UI.Image.Type.Simple; heroRays.preserveAspect = true; heroRays.raycastTarget = false;
            UI.Place(heroRays.rectTransform, new Vector2(0.5f, 0.24f), Vector2.zero, new Vector2(880f * k, 880f * k));

            var heroLeftCoins = UI.Img("heroCoinsL", heroSky.transform, "ic-coins-pack-5");
            heroLeftCoins.type = UnityEngine.UI.Image.Type.Simple; heroLeftCoins.preserveAspect = true; heroLeftCoins.raycastTarget = false;
            UI.Place(heroLeftCoins.rectTransform, new Vector2(0f, 0f), new Vector2(12f * k, 6f * k), new Vector2(118f * k, 108f * k), new Vector2(0f, 0f));
            UI.AddIconShadow(heroLeftCoins, -5f * k, 0.44f);

            var heroRightCoins = UI.Img("heroCoinsR", heroSky.transform, "ic-coins-pack-6");
            heroRightCoins.type = UnityEngine.UI.Image.Type.Simple; heroRightCoins.preserveAspect = true; heroRightCoins.raycastTarget = false;
            UI.Place(heroRightCoins.rectTransform, new Vector2(1f, 0f), new Vector2(-10f * k, 6f * k), new Vector2(124f * k, 112f * k), new Vector2(1f, 0f));
            UI.AddIconShadow(heroRightCoins, -5f * k, 0.44f);

            var heroChar = UI.Img("heroChar", heroSky.transform, "offer-master-hero");
            heroChar.type = UnityEngine.UI.Image.Type.Simple; heroChar.preserveAspect = true; heroChar.raycastTarget = false;
            // F102: keep hard-hat cleanly below top gold divider with breathing room
            float hcW = (shortScr ? 168f : 188f) * k;
            UI.Place(heroChar.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 2f * k), new Vector2(hcW, hcW * 0.96f), new Vector2(0.5f, 0f));
            UI.AddIconShadow(heroChar, -7f * k, 0.46f);

            // Fixed K2 royal-blue top header strip behind wallet pill and "Shop" title (never overlapped by scrolling cards)
            var topBar = UI.Node("shopTopBar", shop);
            topBar.anchorMin = new Vector2(0f, 1f); topBar.anchorMax = new Vector2(1f, 1f); topBar.pivot = new Vector2(0.5f, 1f);
            topBar.anchoredPosition = Vector2.zero; topBar.sizeDelta = new Vector2(0f, headerTotalH);
            var topBarBg = topBar.gameObject.AddComponent<UnityEngine.UI.Image>();
            topBarBg.sprite = UI.S("ui-k2-shop-bg");
            topBarBg.type = UnityEngine.UI.Image.Type.Simple;
            topBarBg.raycastTarget = true;
            var topBarClip = UI.Node("clip", topBar);
            UI.Stretch(topBarClip);
            topBarClip.gameObject.AddComponent<RectMask2D>();
            var topBarStripes = UI.Node("stripes", topBarClip);
            UI.Stretch(topBarStripes);
            var topBarRaw = topBarStripes.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            topBarRaw.raycastTarget = false;
            if (stripeTex != null) topBarRaw.texture = stripeTex;
            var topBarTiler = topBarStripes.gameObject.AddComponent<K1SkylineTiler>();
            topBarTiler.tileW = 56f * k; topBarTiler.tileH = 56f * k; topBarTiler.RefreshNow();
            var topGold = UI.Img("goldRim", topBar, null, C.Hex("#F5B82E"));
            topGold.raycastTarget = false;
            topGold.rectTransform.anchorMin = new Vector2(0f, 0f); topGold.rectTransform.anchorMax = new Vector2(1f, 0f); topGold.rectTransform.pivot = new Vector2(0.5f, 0f);
            topGold.rectTransform.anchoredPosition = new Vector2(0f, 2f * k); topGold.rectTransform.sizeDelta = new Vector2(0f, 3f * k);
            var topRim = UI.Img("rim", topBar, null, C.Hex("#05153A"));
            topRim.raycastTarget = false;
            topRim.rectTransform.anchorMin = new Vector2(0f, 0f); topRim.rectTransform.anchorMax = new Vector2(1f, 0f); topRim.rectTransform.pivot = new Vector2(0.5f, 0f);
            topRim.rectTransform.anchoredPosition = Vector2.zero; topRim.rectTransform.sizeDelta = new Vector2(0f, 2f * k);
            // F102: use smooth quadratic gradient fade (flipped BottomFadeSprite) instead of flat 6*k solid strip under gold divider
            var topDrop = UI.Img("drop", topBar, null, new Color(1f, 1f, 1f, 0.50f));
            topDrop.sprite = UI.BottomFadeSprite();
            topDrop.type = UnityEngine.UI.Image.Type.Simple;
            topDrop.raycastTarget = false;
            topDrop.rectTransform.anchorMin = new Vector2(0f, 0f); topDrop.rectTransform.anchorMax = new Vector2(1f, 0f); topDrop.rectTransform.pivot = new Vector2(0.5f, 0f);
            topDrop.rectTransform.anchoredPosition = Vector2.zero; topDrop.rectTransform.sizeDelta = new Vector2(0f, 12f * k);
            topDrop.rectTransform.localScale = new Vector3(1f, -1f, 1f);

            col.SetAsLastSibling();
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0f, -coinTopY); top.sizeDelta = new Vector2(0f, topBarRowH);

            shopCoins = Overlays.BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(18f * k, 0f), out shopCoinPill, showPlus: false, onPlus: null, k: k);
            int shopTitleFs = Mathf.Max(28, Mathf.RoundToInt(38f * k));
            var shopTitle = UI.CardTxt("shopTitle", top, "Shop", shopTitleFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.0f * k, 2.0f * k);
            shopTitle.raycastTarget = false;
            UI.Place(shopTitle.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(180f * k, 50f * k), new Vector2(0.5f, 0.5f));

            var topSync = shop.gameObject.AddComponent<ShopTopSafeFitter>();
            topSync.col = col;
            topSync.topBar = topBar;
            topSync.listHost = listHost;
            topSync.baseBelowSafe = coinTopY + topBarRowH + (shortScr ? 8f : 10f) * k;
            topSync.ApplyNow();

            var shopTabFit = TabBar(shop, 0);
            shopTabBarRt = shopTabFit != null ? (RectTransform)shopTabFit.transform : null;
            shopTabFit.onLayoutUpdated = () =>
            {
                if (listHost == null) return;
                var om = listHost.offsetMin;
                listHost.offsetMin = new Vector2(om.x, Mathf.Max(0f, shopTabFit.CurrentBarHeight - 6f * ks));
            };
            shopTabFit.onLayoutUpdated();

            var botFade = UI.Img("shopBotFade", listHost, null, Color.white);
            botFade.sprite = UI.BottomFadeSprite();
            botFade.type = UnityEngine.UI.Image.Type.Simple;
            botFade.raycastTarget = false;
            botFade.rectTransform.anchorMin = new Vector2(0f, 0f);
            botFade.rectTransform.anchorMax = new Vector2(1f, 0f);
            botFade.rectTransform.pivot = new Vector2(0.5f, 0f);
            botFade.rectTransform.anchoredPosition = Vector2.zero;
            botFade.rectTransform.sizeDelta = new Vector2(0f, 34f * k);
            var botFadeCg = botFade.gameObject.AddComponent<CanvasGroup>();
            botFadeCg.blocksRaycasts = false;
            botFadeCg.interactable = false;

            var shopRouter = shopScroll.viewport != null
                ? shopScroll.viewport.gameObject.AddComponent<UIScrollSwipeRouter>()
                : shopScroll.gameObject.AddComponent<UIScrollSwipeRouter>();
            shopRouter.scrollRect = shopScroll;
            shopRouter.tabSlideRt = shop;
            shopRouter.bottomFadeCg = botFadeCg;
            shopRouter.canSwipeLeft = true;
            shopRouter.canSwipeRight = false;
            shopRouter.onHorizDrag = dx => OnTabHorizDrag(0, dx);
            shopRouter.onHorizEnd = (dx, vx) => OnTabHorizEnd(0, dx, vx);
            shopRouter.onSwipeLeft = () => ShowHome();
        }

        void RebuildShopDynamic(OfferPick shopOffer, bool trackOfferShow)
        {
            if (shop == null || shopContentRt == null) return;
            string key = ComputeShopDynKey(shopOffer);
            if (shopDynKey == key)
            {
                if (shopCoins != null) shopCoins.text = Save.D.coins.ToString("N0");
                if (shopOffer.kind == OfferKind.Timed && shopOffer.secsLeft > 0)
                {
                    shopOfferSecs = shopOffer.secsLeft;
                    shopOfferRefT = Time.realtimeSinceStartup;
                    if (starterTimerTxt != null) starterTimerTxt.text = FormatCountdown(shopOfferSecs);
                    if (trackOfferShow && !string.IsNullOrEmpty(shopOffer.id) && shopShownOfferId != shopOffer.id)
                    {
                        shopShownOfferId = shopOffer.id;
                        if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", shopOffer.id }, { "trigger", "shop" }, { "level", Save.D.level + 1 }, { "secs_left", shopOffer.secsLeft } });
                    }
                }
                return;
            }
            shopDynKey = key;
            starterTimerTxt = null;
            DestroyAndDetachList(shopDynItems);

            float k = Overlays.K1Scale();
            var content = shopContentRt;
            int startChildCount = content.childCount;

            int unlockedBoosterCount = 0;
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) unlockedBoosterCount++;

            // -------- SECTION 1: SPECIAL OFFERS (Starter/Timed -> Piggy Bank -> Remove Ads -> Daily Gift) --------
            // 1a) ACTIVE TIMED OFFER (Starter after L9, Builder after L20, Master after L30 — 48 h real timer)
            if (shopOffer.kind == OfferKind.Timed && shopOffer.secsLeft > 0 && Store.Sellable(shopOffer.id))   // U-228
            {
                var od = Iap.Get(shopOffer.id);
                if (od != null)
                {
                    if (trackOfferShow && shopShownOfferId != od.id)
                    {
                        shopShownOfferId = od.id;
                        if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", od.id }, { "trigger", "shop" }, { "level", Save.D.level + 1 }, { "secs_left", shopOffer.secsLeft } });
                    }
                    shopOfferSecs = shopOffer.secsLeft; shopOfferRefT = Time.realtimeSinceStartup;
                    string stSummary = PackItemsLine(od);
                    bool isStarter = od.id == Iap.Starter.id;
                    string barSpr = isStarter ? "ui-k2-shop-bar-orange" : "ui-k2-shop-bar-blue";
                    Color nameOl = isStarter ? C.Hex("#6E2D04") : C.Hex("#0A2358");

                    BuildK2BundleShell(content, "iap_" + od.id, BuildPackItemTiles(od), barSpr, k, out var stBar, tileRowH: 114f * k, barH: 84f * k);
                    string priceStr = Store.Price(od.id);
                    // U-322 layout (K2/shop.png 33.4%W & CHU.md 34%W): prominent price CTA & bold pack title
                    float btnW = (priceStr != null && priceStr.Length > 7 ? 166f : 156f) * k;

                    var stLeft = UI.Node("info", stBar.transform);
                    UI.Stretch(stLeft, 14f * k, 4f * k, btnW + 14f * k, 4f * k);
                    var stV = stLeft.gameObject.AddComponent<VerticalLayoutGroup>();
                    stV.spacing = 2f * k; stV.childAlignment = TextAnchor.MiddleLeft;
                    stV.childControlWidth = true; stV.childControlHeight = true;
                    stV.childForceExpandWidth = true; stV.childForceExpandHeight = false;

                    int nmFs = Mathf.Max(22, Mathf.RoundToInt(30f * k));
                    var stTitle = UI.CardTxt("nm", stLeft, od.name, nmFs, Color.white, TextAnchor.MiddleLeft, nameOl, 3.2f * k, 1.5f * k);
                    stTitle.verticalOverflow = VerticalWrapMode.Truncate;
                    stTitle.resizeTextForBestFit = true; stTitle.resizeTextMinSize = 18; stTitle.resizeTextMaxSize = nmFs;
                    stTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f * k;

                    int tmFs = Mathf.Max(15, Mathf.RoundToInt(17.5f * k));
                    starterTimerTxt = UI.CardTxt("tm", stLeft, FormatCountdown(shopOfferSecs), tmFs, C.Hex("#FFF3C4"), TextAnchor.MiddleLeft, nameOl, 2.0f * k, 0.9f * k);
                    starterTimerTxt.verticalOverflow = VerticalWrapMode.Truncate;
                    starterTimerTxt.resizeTextForBestFit = true; starterTimerTxt.resizeTextMinSize = 14; starterTimerTxt.resizeTextMaxSize = tmFs;
                    starterTimerTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f * k;

                    var stBuy = Overlays.BuildK2PriceBtn(stBar.transform, "buy_" + od.id, priceStr, k, btnW, 72f * k, () => RequestIapPurchase(od.id, od.name, stSummary));
                    ((RectTransform)stBuy.transform).anchoredPosition = new Vector2(-8f * k, -2.8f * k);
                    UISheenSweep.Attach(stBuy.transform, 6f * k, 32f * k, 96f * k);
                }
            }

            // 1b) PIGGY BANK ($2.99, K2 pink single-item card matching shop.png; real saved/cap + Min 1,500 threshold)
            if (Store.Sellable(Iap.Piggy.id))
            {
                int piggy = SyncPiggyBank(write: trackOfferShow);
                bool canBreak = piggy >= Economy.PiggyMin;
                var pgCard = UI.Img("iap_piggy", content, "ui-k2-shop-one-pink");
                Overlays.ApplyK1Slice(pgCard, k);
                Overlays.AttachK2Stripes(pgCard.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                pgCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 134f * k;
                var pgIn = UI.Node("inner", pgCard.transform); UI.Stretch(pgIn, 22f * k, 26f * k, 22f * k, 16f * k);

                var pgTile = Overlays.BuildK2ItemTile(pgIn, "tile", "ic-piggy", null, k, iconSz: 72f * k);
                UI.Place(pgTile.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(90f * k, 84f * k), new Vector2(0f, 0.5f));

                string pgPrice = Store.Price(Iap.Piggy.id);
                float pgBtnW = (pgPrice != null && pgPrice.Length > 7 ? 148f : 140f) * k;
                var pgInfo = UI.Node("info", pgIn); UI.Stretch(pgInfo, 98f * k, 0f, pgBtnW + 8f * k, 0f);
                var pgV = pgInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                pgV.spacing = 2f * k; pgV.childAlignment = TextAnchor.MiddleLeft;
                pgV.childControlWidth = true; pgV.childControlHeight = true;
                pgV.childForceExpandWidth = true; pgV.childForceExpandHeight = false;

                int pgTitleFs = Mathf.Max(20, Mathf.RoundToInt(27f * k));
                var pgTitle = UI.CardTxt("nm", pgInfo, "Piggy Bank", pgTitleFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#4A0A30"), 3.0f * k, 1.4f * k);
                pgTitle.verticalOverflow = VerticalWrapMode.Truncate;
                pgTitle.resizeTextForBestFit = true; pgTitle.resizeTextMinSize = 17; pgTitle.resizeTextMaxSize = pgTitleFs;
                pgTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f * k;

                // Dark plum bar + golden gradient fill (RectMask2D prevents 9-slice cap squish at 1-27%) + white Min 1,500 tick + real count / cap
                var pgTrk = UI.Img("trk", pgInfo, "ui-k2-piggy-track");
                pgTrk.raycastTarget = false;
                Overlays.ApplyK1Slice(pgTrk, k);
                pgTrk.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f * k;
                var pgFillHost = UI.Node("fillHost", pgTrk.transform);
                UI.Stretch(pgFillHost, 4f * k, 4f * k, 4f * k, 4f * k);
                float pgFrac = Mathf.Clamp01((float)piggy / Economy.PiggyCap);
                var pgFillClip = UI.Node("flClip", pgFillHost);
                pgFillClip.anchorMin = Vector2.zero;
                pgFillClip.anchorMax = new Vector2(pgFrac, 1f);
                pgFillClip.offsetMin = Vector2.zero; pgFillClip.offsetMax = Vector2.zero;
                pgFillClip.gameObject.AddComponent<RectMask2D>();
                var pgFill = UI.Img("fl", pgFillClip, "ui-k2-piggy-fill");
                pgFill.raycastTarget = false;
                Overlays.ApplyK1Slice(pgFill, k);
                if (pgFrac <= 0.001f)
                {
                    pgFill.enabled = false;
                }
                else if (pgFrac < 0.28f)
                {
                    pgFill.rectTransform.anchorMin = new Vector2(0f, 0f);
                    pgFill.rectTransform.anchorMax = new Vector2(0f, 1f);
                    pgFill.rectTransform.pivot = new Vector2(0f, 0.5f);
                    pgFill.rectTransform.anchoredPosition = Vector2.zero;
                    pgFill.rectTransform.sizeDelta = new Vector2(30f * k, 0f);
                }
                else
                {
                    UI.Stretch(pgFill.rectTransform);
                }

                float minFrac = Mathf.Clamp01((float)Economy.PiggyMin / Economy.PiggyCap);
                var tickLine = UI.Rect("minTick", pgTrk.transform, new Color(1f, 0.98f, 0.88f, 0.55f));
                tickLine.raycastTarget = false;
                var tlR = tickLine.rectTransform;
                tlR.anchorMin = new Vector2(minFrac, 0f); tlR.anchorMax = new Vector2(minFrac, 1f);
                tlR.pivot = new Vector2(0.5f, 0.5f); tlR.sizeDelta = new Vector2(2f, -6f * k); tlR.anchoredPosition = Vector2.zero;

                int barFs = Mathf.Max(14, Mathf.RoundToInt(15.5f * k));
                var pgBarTxt = UI.CardTxt("barTxt", pgTrk.transform, piggy.ToString("N0") + "/" + Economy.PiggyCap.ToString("N0"), barFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#4A0A30"), 2.0f * k, 0.9f * k);
                pgBarTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
                pgBarTxt.verticalOverflow = VerticalWrapMode.Truncate;
                pgBarTxt.resizeTextForBestFit = true; pgBarTxt.resizeTextMinSize = 13; pgBarTxt.resizeTextMaxSize = barFs;
                UI.Stretch(pgBarTxt.rectTransform, 8f * k, 3f * k, 8f * k, 3f * k);

                // U-333: drop "Ready to break!" / "Full!" subtitle — green price CTA & bar already communicate breakability!

                if (canBreak)
                {
                    Overlays.BuildK2PriceBtn(pgIn, "buyPiggy", pgPrice, k, pgBtnW, 68f * k, () => RequestIapPurchase(Iap.Piggy.id, "Piggy Bank", "Break bank for +" + SyncPiggyBank().ToString("N0") + " saved Coins!"));
                }
                else
                {
                    Overlays.BuildK2PriceBtn(pgIn, "piggyWait", "Min " + Economy.PiggyMin.ToString("N0"), k, pgBtnW, 60f * k, () => UI.Toast("Clear levels to fill (" + piggy.ToString("N0") + "/" + Economy.PiggyMin.ToString("N0") + ")"), "ui-k2-btn-grey", C.Hex("#243047"), Mathf.Max(15, Mathf.RoundToInt(17f * k)));
                }
            }

            // 1c) REMOVE ADS ($7.99, K2 blue single-item card matching shop.png)
            if (Save.D.shop.noAds || Store.NoAdsForSale)
            {
                bool ownedNoAds = Save.D.shop.noAds;
                var naCard = UI.Img("iap_noads", content, "ui-k2-shop-one-blue");
                Overlays.ApplyK1Slice(naCard, k);
                Overlays.AttachK2Stripes(naCard.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                naCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 136f * k;
                var naIn = UI.Node("inner", naCard.transform); UI.Stretch(naIn, 18f * k, 24f * k, 18f * k, 14f * k);

                var naTile = Overlays.BuildK2ItemTile(naIn, "tile", "ui-ic-no-ads", null, k, iconSz: 66f * k);
                UI.Place(naTile.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(82f * k, 82f * k), new Vector2(0f, 0.5f));

                string naPrice = Store.Price(Iap.NoAds.id);
                float naBtnW = (!ownedNoAds && naPrice != null && naPrice.Length > 7 ? 140f : 130f) * k;
                var naInfo = UI.Node("info", naIn); UI.Stretch(naInfo, 88f * k, 2f * k, naBtnW + 6f * k, 2f * k);
                var naV = naInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                naV.spacing = 2f * k; naV.childAlignment = TextAnchor.MiddleLeft;
                naV.childControlWidth = true; naV.childControlHeight = true;
                naV.childForceExpandWidth = true; naV.childForceExpandHeight = false;

                int naFs = Mathf.Max(20, Mathf.RoundToInt(26f * k));
                var naTitle = UI.CardTxt("nm", naInfo, "Remove Ads", naFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 3.0f * k, 1.4f * k);
                naTitle.verticalOverflow = VerticalWrapMode.Truncate;
                naTitle.resizeTextForBestFit = true; naTitle.resizeTextMinSize = 17; naTitle.resizeTextMaxSize = naFs;
                naTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f * k;

                // U-316(3) (F034) + F113: keep "No forced ads.\nReward ads optional." on 2 complete lines across 1320/1080/SE & USD/VND without truncating "optional."
                int naSubFs = Mathf.Max(13, Mathf.RoundToInt((ownedNoAds ? 18f : 14.5f) * k));
                var naDesc = UI.CardTxt("ln", naInfo, ownedNoAds ? "Active" : "No forced ads.\nReward ads optional.", naSubFs, C.Hex("#FFE27A"), TextAnchor.MiddleLeft, C.Hex("#0A2358"), 1.8f * k, 0.8f * k);
                if (!ownedNoAds)
                {
                    naDesc.font = UI.bodyBold;
                    naDesc.lineSpacing = 0.94f;
                }
                naDesc.horizontalOverflow = HorizontalWrapMode.Wrap;
                naDesc.verticalOverflow = VerticalWrapMode.Truncate;
                naDesc.resizeTextForBestFit = true; naDesc.resizeTextMinSize = 11; naDesc.resizeTextMaxSize = naSubFs;
                naDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = (ownedNoAds ? 24f : 46f) * k;

                if (ownedNoAds)
                {
                    var own = UI.Img("owned", naIn, "ui-k2-bar-green");
                    Overlays.ApplyK1Slice(own, k);
                    UI.Place(own.rectTransform, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(110f * k, 46f * k), new Vector2(1f, 0.5f));
                    var owt = UI.CardTxt("t", own.transform, "Owned", Mathf.Max(16, Mathf.RoundToInt(20f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 2.4f * k, 1.1f * k);
                    UI.Stretch(owt.rectTransform, 6f * k, 2f * k, 6f * k, 2f * k);
                }
                else
                {
                    Overlays.BuildK2PriceBtn(naIn, "buyNoAds", naPrice, k, naBtnW, 68f * k, () => RequestIapPurchase(Iap.NoAds.id, "Remove Ads", "Removes all automatic interstitial ads forever.\nOptional reward ads stay available!"));
                }
            }

            // 1d) DAILY FREE GIFT (K2 orange single-item card; kept per K2/spec.md)
            {
                GameClock.Read();
                int nextDailyStep = DailyGift7.NextStep(Save.D.shop.gift);
                var dailyPreview = DailyGift7.Preview(nextDailyStep, PickDailyBooster());
                bool claimed = !DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);

                var dailyCard = UI.Img("dailyDeal", content, "ui-k2-shop-one-orange");
                Overlays.ApplyK1Slice(dailyCard, k);
                Overlays.AttachK2Stripes(dailyCard.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                dailyCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 140f * k;
                var din = UI.Node("inner", dailyCard.transform); UI.Stretch(din, 24f * k, 30f * k, 24f * k, 20f * k);

                var dicTile = Overlays.BuildK2ItemTile(din, "dicTile", "ic-daily", null, k, iconSz: 74f * k);
                UI.Place(dicTile.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(96f * k, 88f * k), new Vector2(0f, 0.5f));

                float dBtnW = 130f * k;
                var dInfo = UI.Node("dInfo", din); UI.Stretch(dInfo, 104f * k, 4f * k, dBtnW + 8f * k, 4f * k);
                var dVlg = dInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                dVlg.spacing = 4f * k; dVlg.childAlignment = TextAnchor.MiddleLeft;
                dVlg.childControlWidth = true; dVlg.childControlHeight = true;
                dVlg.childForceExpandWidth = true; dVlg.childForceExpandHeight = false;

                int dFs = Mathf.Max(20, Mathf.RoundToInt(26f * k));
                var dtx = UI.CardTxt("tx", dInfo, "Daily Gift", dFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#6E2D04"), 2.8f * k, 1.3f * k);
                dtx.resizeTextForBestFit = true; dtx.resizeTextMinSize = 17; dtx.resizeTextMaxSize = dFs;
                dtx.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f * k;

                int dSubFs = Mathf.Max(14, Mathf.RoundToInt(15.5f * k));
                // U-300(4): claimed today -> the day just claimed ("Day 1/7", the button says Claimed), not tomorrow's step and gift.
                // claims = the last step paid (1..6), 0 after day 7 or never (never claimed can't be "claimed" here)
                int claimedStep = Save.D.shop.gift.claims > 0 ? Save.D.shop.gift.claims : 7;
                string dailyCompact;
                if (!string.IsNullOrEmpty(dailyPreview.booster))
                {
                    string bk = dailyPreview.booster;
                    string shortB = bk == "wreck" ? "Ball"
                        : bk == "net" ? "Net"
                        : bk == "sky" ? "Strike"
                        : bk;
                    dailyCompact = dailyPreview.coins > 0
                        ? ("+" + dailyPreview.coins.ToString("N0") + " & ×" + dailyPreview.boosterN)
                        : ("×" + dailyPreview.boosterN + " " + shortB);
                }
                else
                {
                    dailyCompact = "+" + dailyPreview.coins.ToString("N0");
                }
                string dsubLine = claimed ? "Day " + claimedStep + "/7" : "Day " + nextDailyStep + "/7 · " + dailyCompact;
                var dsub = UI.CardTxt("sub", dInfo, dsubLine, dSubFs, C.Hex("#FFF3C4"), TextAnchor.MiddleLeft, C.Hex("#6E2D04"), 2.0f * k, 0.9f * k);
                dsub.resizeTextForBestFit = true; dsub.resizeTextMinSize = 11; dsub.resizeTextMaxSize = dSubFs;
                dsub.verticalOverflow = VerticalWrapMode.Truncate;
                dsub.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f * k;

                Overlays.BuildK2PriceBtn(din, "claim", claimed ? "Claimed" : "Free", k, dBtnW, 64f * k, () => { OnDailyTap(); },
                    claimed ? "ui-k2-btn-grey" : "ui-k-btn-green",
                    claimed ? C.Hex("#243047") : C.Hex("#0F5A06"),
                    Mathf.Max(16, Mathf.RoundToInt((claimed ? 19f : 25f) * k)));
            }

            // -------- SECTION 2: BUNDLES (U-333: drop redundant section header text) --------
            BuildIapBundleRow(content, Iap.BundleSmall, "Demolition Pack", unlockedBoosterCount, k);
            BuildIapBundleRow(content, Iap.BundleMega, "Mega Pack", unlockedBoosterCount, k);

            // 2c) Existing Coin Booster Bundle (U-333: drop subLabel & "Need N" extra bar height)
            {
                var bunTiles = new List<ShopItemTile>();
                foreach (var b in Boosters.All)
                    if (Boosters.Unlocked(b.key))
                        bunTiles.Add(new ShopItemTile { icon = b.icon, label = "×" + Economy.BundleN });
                if (bunTiles.Count == 0)
                    bunTiles.Add(new ShopItemTile { icon = "ic-lock", label = "Lv." + Boosters.All[0].unlockAt });

                string bunItems = Iap.ItemsLine(new IapDef { boosterEach = Economy.BundleN });
                int bunCost = Economy.BundlePrice(Mathf.Max(1, unlockedBoosterCount));
                BuildK2BundleShell(content, "bundleDeal", bunTiles, "ui-k2-shop-bar-blue", k, out var bBar, tileRowH: 118f * k, barH: 84f * k);
                float bBtnW = 152f * k;

                // F079: single-line vertically centered title with guaranteed gap before button
                var bTitle = UI.CardTxt("nm", bBar.transform, "Booster Bundle", Mathf.Max(20, Mathf.RoundToInt(27f * k)), Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 3.2f * k, 1.5f * k);
                bTitle.verticalOverflow = VerticalWrapMode.Truncate;
                bTitle.resizeTextForBestFit = true; bTitle.resizeTextMinSize = 16; bTitle.resizeTextMaxSize = bTitle.fontSize;
                bTitle.rectTransform.anchorMin = new Vector2(0f, 0.5f); bTitle.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                bTitle.rectTransform.offsetMin = new Vector2(14f * k, -17f * k); bTitle.rectTransform.offsetMax = new Vector2(-(bBtnW + 18f * k), 17f * k);

                if (unlockedBoosterCount == 0)
                {
                    ShopLockButton(bBar.transform, Boosters.All[0].unlockAt, k, bBtnW);
                }
                else
                {
                    ShopCoinButton(bBar.transform, "buyBun", bunCost, k, bBtnW, () =>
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
                        if (shopCoinPill != null) UI.Bump(shopCoinPill, 1.12f, 0.16f);
                        var mapTabIc = shop != null ? shop.Find("tabbar/inner/tab1/ic") as RectTransform : null;
                        if (mapTabIc != null) Motion.FlyRewards(LatestUnlockedBoosterIcon(), 4, new Vector2(Screen.width * 0.5f, Screen.height * 0.45f), mapTabIc);
                    }, rightOff: -8f);
                }
            }

            // -------- SECTION 3: BOOSTERS (U-333: zero-height invisible anchor keeps ShowShop("sec_Boosters") scrolling cleanly; drop "Boosters" header text & replace "Owned: N" with compact count badge) --------
            var bstAnchor = UI.Node("sec_Boosters", content);
            var bstAnchorLe = bstAnchor.gameObject.AddComponent<LayoutElement>();
            bstAnchorLe.preferredHeight = 0f; bstAnchorLe.minHeight = 0f;

            foreach (var b in Boosters.All)
            {
                var def = b;
                bool isUnlocked = Boosters.Unlocked(def.key);
                var row = UI.Img("bst_" + def.key, content, "ui-k2-shop-one-blue");
                Overlays.ApplyK1Slice(row, k);
                Overlays.AttachK2Stripes(row.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                var rle = row.gameObject.AddComponent<LayoutElement>();
                rle.preferredHeight = 132f * k; rle.minHeight = 132f * k;

                var inner = UI.Node("inner", row.transform);
                UI.Stretch(inner, 22f * k, 26f * k, 22f * k, 16f * k);

                // VI-TRI #22: slightly smaller icon (50*k) so "x3" clears Wrecking Ball cleanly; single-line name with lineSpacing guard
                var icTile = Overlays.BuildK2ItemTile(inner, "icTile", def.icon, "×" + def.packN, k, iconSz: 50f * k, labelFs: Mathf.Max(16, Mathf.RoundToInt(21f * k)));
                UI.Place(icTile.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(92f * k, 88f * k), new Vector2(0f, 0.5f));
                if (isUnlocked)
                {
                    int ownedN = Boosters.Stock(def.key);
                    // F096: use K1 navy 4:3 inventory pill (not red alert dot) so owned stock reads distinctly from notification badges
                    var ownBadge = UI.Img("ownedBadge", icTile.transform, ownedN > 0 ? "ui-k-badge-navy" : "ui-k-badge-zero");
                    ownBadge.type = UnityEngine.UI.Image.Type.Simple; ownBadge.preserveAspect = true; ownBadge.raycastTarget = false;
                    UI.Place(ownBadge.rectTransform, new Vector2(1f, 1f), new Vector2(6f * k, 6f * k), ownedN > 0 ? new Vector2(36f * k, 27f * k) : new Vector2(28f * k, 28f * k), new Vector2(1f, 1f));
                    int obFs = Mathf.Max(14, Mathf.RoundToInt(16f * k));
                    var obTxt = UI.CardTxt("t", ownBadge.transform, ownedN.ToString(), obFs, Color.white, TextAnchor.MiddleCenter);
                    obTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                    UI.Stretch(obTxt.rectTransform, 1f, 1f, 1f, 1f);
                }

                // U-333 + VI-TRI #22: single crisp booster name centered vertically on 1 line (stock shown on tile badge; locked level shown on grey button)
                float bstBtnW = 134f * k;
                var info = UI.Node("info", inner);
                UI.Stretch(info, 100f * k, 0f, bstBtnW + 8f * k, 0f);

                int nmFs = Mathf.Max(19, Mathf.RoundToInt(24f * k));
                var nm = UI.CardTxt("nm", info, def.name, nmFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 2.8f * k, 1.3f * k);
                nm.verticalOverflow = VerticalWrapMode.Truncate;
                nm.lineSpacing = 1.6f;
                nm.resizeTextForBestFit = true; nm.resizeTextMinSize = 14; nm.resizeTextMaxSize = nmFs;
                nm.rectTransform.anchorMin = new Vector2(0f, 0.5f); nm.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                nm.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                nm.rectTransform.offsetMin = new Vector2(0f, -16f * k); nm.rectTransform.offsetMax = new Vector2(0f, 16f * k);

                var right = UI.Node("right", inner);
                right.anchorMin = new Vector2(1f, 0f); right.anchorMax = new Vector2(1f, 1f);
                right.pivot = new Vector2(1f, 0.5f); right.sizeDelta = new Vector2(bstBtnW, 0f);

                if (!isUnlocked) { ShopLockButton(right, def.unlockAt, k, bstBtnW); continue; }   // U-129a: not sold before its level

                ShopCoinButton(right, "buy", def.packCost, k, bstBtnW, () =>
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
                    if (shopCoinPill != null) UI.Bump(shopCoinPill, 1.12f, 0.16f);
                    var homeTabIc = shop != null ? shop.Find("tabbar/inner/tab1/ic") as RectTransform : null;
                    if (homeTabIc != null) Motion.FlyRewards(def.icon, Mathf.Clamp(def.packN, 2, 4), new Vector2(Screen.width * 0.5f, Screen.height * 0.48f), homeTabIc);
                });
            }

            // Collect dynamic section items and place them right after shopHero (sibling 1..N) above cached Coin Packs
            for (int ci = startChildCount; ci < content.childCount; ci++)
                shopDynItems.Add(content.GetChild(ci).gameObject);
            for (int di = 0; di < shopDynItems.Count; di++)
                shopDynItems[di].transform.SetSiblingIndex(1 + di);
        }

        void RebuildShopCoinsAndFooter()
        {
            if (shop == null || shopContentRt == null) return;
            string key = ComputeShopCoinKey();
            if (shopCoinKey == key) return;
            shopCoinKey = key;
            DestroyAndDetachList(shopCoinItems);

            float k = Overlays.K1Scale();
            var content = shopContentRt;
            int startChildCount = content.childCount;

            // -------- SECTION 4: COIN PACKS (U-333: drop redundant "Coin Packs" header text) --------
            var coinIdx = new List<int>();
            for (int i = 0; i < Iap.Coins.Length; i++) if (Store.Sellable(Iap.Coins[i].id)) coinIdx.Add(i);
            if (coinIdx.Count == 0 && Store.Waiting)   // U-240(4): the store has no prices yet: one line, not an empty Shop (redrawn when it answers)
            {
                var wait = UI.CardTxt("storeWait", content, Store.WaitLine, Mathf.Max(16, Mathf.RoundToInt(18f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.2f * k, 1.0f * k);
                wait.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f * k;
            }

            for (int rowIdx = 0; rowIdx < coinIdx.Count; rowIdx += 2)
            {
                bool soloRow = rowIdx + 1 >= coinIdx.Count;
                var gridRow = UI.Node("coinRow_" + rowIdx, content);
                gridRow.gameObject.AddComponent<LayoutElement>().preferredHeight = (soloRow ? 144f : 206f) * k;
                var gh = gridRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                gh.spacing = 14f * k; gh.childAlignment = TextAnchor.MiddleCenter;
                gh.childControlWidth = true; gh.childControlHeight = true;
                gh.childForceExpandWidth = true; gh.childForceExpandHeight = true;

                if (soloRow)
                {
                    int idx = coinIdx[rowIdx];
                    var def = Iap.Coins[idx];
                    bool highlight = idx == Iap.Coins.Length - 1;
                    var card = UI.Img("iap_" + def.id, gridRow, highlight ? "ui-k2-shop-one-orange" : "ui-k2-shop-one-blue");
                    Overlays.ApplyK1Slice(card, k);
                    Overlays.AttachK2Stripes(card.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                    var cle = card.GetComponent<LayoutElement>(); if (cle == null) cle = card.gameObject.AddComponent<LayoutElement>(); cle.minWidth = 0f; cle.preferredWidth = 0f; cle.flexibleWidth = 1f;

                    var cin = UI.Node("inner", card.transform); UI.Stretch(cin, 24f * k, 30f * k, 24f * k, 20f * k);
                    var tile = Overlays.BuildK2ItemTile(cin, "tile", CoinPackSprite(idx), null, k, iconSz: 76f * k);
                    UI.Place(tile.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(96f * k, 88f * k), new Vector2(0f, 0.5f));

                    string cPrice = Store.Price(def.id);
                    float cBtnW = (cPrice != null && cPrice.Length > 7 ? 156f : 146f) * k;
                    Color strokeCol = highlight ? C.Hex("#6E2D04") : C.Hex("#0A2358");
                    var info = UI.Node("info", cin); UI.Stretch(info, 104f * k, 4f * k, cBtnW + 8f * k, 4f * k);
                    var iv = info.gameObject.AddComponent<VerticalLayoutGroup>();
                    iv.spacing = 3f * k; iv.childAlignment = TextAnchor.MiddleLeft;
                    iv.childControlWidth = true; iv.childControlHeight = true;
                    iv.childForceExpandWidth = true; iv.childForceExpandHeight = false;

                    // U-322(a): drop redundant "Coins" word (matches 6 coin cards above & competitors) -> bigger hero number
                    int amtFs = Mathf.Max(24, Mathf.RoundToInt(34f * k));
                    var amt = UI.CardTxt("amt", info, def.coins.ToString("N0"), amtFs, Color.white, TextAnchor.MiddleLeft, strokeCol, 3.4f * k, 1.6f * k);
                    amt.resizeTextForBestFit = true; amt.resizeTextMinSize = 20; amt.resizeTextMaxSize = amtFs;
                    amt.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f * k;

                    Overlays.BuildK2PriceBtn(cin, "buy", cPrice, k, cBtnW, 68f * k, () => RequestIapPurchase(def.id, def.name, "+" + def.coins.ToString("N0") + " Coins"));

                    if (highlight)
                    {
                        var bvPill = UI.Img("bestValueBadge", card.transform, "ui-k2-shop-pill-red");
                        bvPill.raycastTarget = false;
                        Overlays.ApplyK1Slice(bvPill, k, 1.75f);
                        bvPill.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                        UI.Place(bvPill.rectTransform, new Vector2(1f, 1f), new Vector2(-14f * k, 12f * k), new Vector2(144f * k, 44f * k), new Vector2(1f, 1f));
                        int bvFs = Mathf.Max(15, Mathf.RoundToInt(16f * k));
                        var bvTxt = UI.CardTxt("t", bvPill.transform, "Best Value", bvFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#6E0B08"), 2.2f * k, 1.0f * k);
                        bvTxt.verticalOverflow = VerticalWrapMode.Truncate;
                        bvTxt.resizeTextForBestFit = true; bvTxt.resizeTextMinSize = 14; bvTxt.resizeTextMaxSize = bvFs;
                        // F121 (Lead 02/01 07:15): 8.7/7.3*k centers "Best Value" on the visible red pill interior (white -0.6 px, outline +0.6 px @1080)
                        UI.Stretch(bvTxt.rectTransform, 18f * k, 8.7f * k, 18f * k, 7.3f * k);
                    }
                    continue;
                }

                for (int colIdx = 0; colIdx < 2 && rowIdx + colIdx < coinIdx.Count; colIdx++)
                {
                    int idx = coinIdx[rowIdx + colIdx];
                    var def = Iap.Coins[idx];
                    bool highlight = idx == Iap.Coins.Length - 1;
                    var card = UI.Img("iap_" + def.id, gridRow, "ui-k2-offer-frame");
                    Overlays.ApplyK1Slice(card, k);
                    var cle = card.GetComponent<LayoutElement>(); if (cle == null) cle = card.gameObject.AddComponent<LayoutElement>(); cle.minWidth = 0f; cle.preferredWidth = 0f; cle.flexibleWidth = 1f;

                    var cin = UI.Node("cin", card.transform);
                    UI.Stretch(cin, 11f * k, 20f * k, 11f * k, 11f * k);

                    float barH = 72f * k;
                    var tileWrap = UI.Node("tw", cin);
                    tileWrap.anchorMin = Vector2.zero; tileWrap.anchorMax = Vector2.one;
                    tileWrap.offsetMin = new Vector2(6f * k, barH + 4f * k);
                    tileWrap.offsetMax = new Vector2(-6f * k, -6f * k);

                    // F126: balance coin pack icon + amount cleanly inside the recessed cream tile (no bottom bevel spill)
                    float icSz = Mathf.Min(57f, 51f + idx * 1.2f) * k;
                    var cTile = Overlays.BuildK2ItemTile(tileWrap, "tile", CoinPackSprite(idx), def.coins.ToString("N0"), k, iconSz: icSz, labelFs: Mathf.Max(19, Mathf.RoundToInt(24f * k)));
                    UI.Stretch(cTile.rectTransform);

                    var bar = UI.Img("bar", cin, highlight ? "ui-k2-shop-bar-orange" : "ui-k2-shop-bar-blue");
                    bar.raycastTarget = false;
                    Overlays.ApplyK1Slice(bar, k);
                    bar.rectTransform.anchorMin = new Vector2(0f, 0f); bar.rectTransform.anchorMax = new Vector2(1f, 0f);
                    bar.rectTransform.pivot = new Vector2(0.5f, 0f);
                    bar.rectTransform.anchoredPosition = Vector2.zero;
                    bar.rectTransform.sizeDelta = new Vector2(0f, barH);
                    Overlays.AttachK2Stripes(bar.transform, k, -5f * k, -5f * k, -5f * k, -5f * k);

                    string cPrice = Store.Price(def.id);
                    var buyBtn = Overlays.BuildK2PriceBtn(bar.transform, "buy", cPrice, k, 152f * k, 62f * k, () => RequestIapPurchase(def.id, def.name, "+" + def.coins.ToString("N0") + " Coins"));
                    UI.Place((RectTransform)buyBtn.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -2.8f * k), new Vector2(152f * k, 62f * k));
                }
            }

            // -------- SECTION 5: RESTORE PURCHASES (Apple Guideline 3.1.1; guarded by Store.CanRestore for iap.cs) --------
            if (Store.CanRestore)
            {
                bool showFootNote = Store.Sandbox && !Store.Live;
                var footWrap = UI.Node("shopFooter", content);
                footWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = showFootNote ? 84f * k : 60f * k;
                var fv = footWrap.gameObject.AddComponent<VerticalLayoutGroup>();
                fv.spacing = 6f * k; fv.childAlignment = showFootNote ? TextAnchor.UpperCenter : TextAnchor.MiddleCenter;
                fv.childControlWidth = true; fv.childControlHeight = true; fv.childForceExpandWidth = false; fv.childForceExpandHeight = false;

                var restBtn = UI.Btn("restoreBtn", footWrap, "ui-k-btn-blue", null, 0, () => { AudioMan.I.Sfx("tap"); Store.Restore(); });
                if (restBtn.targetGraphic is UnityEngine.UI.Image rIm) Overlays.ApplyK1Slice(rIm, k, 1.45f);
                var rLe = restBtn.gameObject.AddComponent<LayoutElement>(); rLe.preferredWidth = 280f * k; rLe.preferredHeight = Mathf.Max(50f, 58f * k);
                var rbt = UI.CardTxt("t", restBtn.transform, "Restore Purchases", Mathf.Max(16, Mathf.RoundToInt(19f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.4f * k, 1.1f * k);
                rbt.resizeTextForBestFit = true; rbt.resizeTextMinSize = 14; rbt.resizeTextMaxSize = rbt.fontSize;
                UI.Stretch(rbt.rectTransform, 34f * k, 15f * k, 34f * k, 9f * k);

                if (showFootNote)
                {
                    var footNote = UI.CardTxt("footNote", footWrap, "Sandbox · No charge", Mathf.Max(14, Mathf.RoundToInt(15f * k)), new Color(0.86f, 0.92f, 1f, 0.90f), TextAnchor.MiddleCenter, C.Hex("#071C4C"), 1.6f * k, 0.7f * k);
                    footNote.resizeTextForBestFit = true; footNote.resizeTextMinSize = 13; footNote.resizeTextMaxSize = footNote.fontSize;
                    var fnLe = footNote.gameObject.AddComponent<LayoutElement>(); fnLe.preferredWidth = 340f * k; fnLe.preferredHeight = 22f * k;
                }
            }

            for (int ci = startChildCount; ci < content.childCount; ci++)
                shopCoinItems.Add(content.GetChild(ci).gameObject);
        }

        public void ShowShop() { ShowShop(null); }

        public void ShowShop(string focusCardName)
        {
            int prevTab = lastActiveTab;
            lastActiveTab = 0;
            bool shopWasOpen = shop != null && shop.gameObject.activeSelf;
            string prevShownOffer = shopWasOpen ? shopShownOfferId : null;
            HideAll();
            shopShownOfferId = prevShownOffer;
            if (iapModal != null) { iapModal.name = "_oldIap"; iapModal.gameObject.SetActive(false); Destroy(iapModal.gameObject); iapModal = null; }

            var shopOffer = OfferTiming.Open(ref Save.D.shop.offer, OfferNow(false));
            Save.Write();

            EnsureShopShell();
            RebuildShopDynamic(shopOffer, trackOfferShow: true);
            RebuildShopCoinsAndFooter();

            shop.gameObject.SetActive(true);
            shop.SetAsLastSibling();
            if (shopCoins != null) shopCoins.text = Save.D.coins.ToString("N0");

            int unlockedBoosterCount = 0;
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) unlockedBoosterCount++;
            if (!shopWasOpen && Services.Analytics != null) Services.Analytics.Event("shop_view", new Dictionary<string, object> { { "level", Save.D.level + 1 }, { "coins", Save.D.coins }, { "boosters_open", unlockedBoosterCount } });

            if (!shopWasOpen && string.IsNullOrEmpty(focusCardName) && shopScrollRef != null)
            {
                shopScrollRef.StopMovement();
                shopScrollRef.verticalNormalizedPosition = 1f;
            }

            // U-305 Batch 2: Tab slide + active icon bounce when switching from Home/Map
            if (prevTab >= 0 && prevTab != 0)
            {
                var actIc = shopTabBarRt != null ? shopTabBarRt.Find("inner/tab0/ic") as RectTransform : null;
                Motion.TabEnter(shopListHostRt, actIc, -1f);
            }

            if (!string.IsNullOrEmpty(focusCardName) && shopScrollRef != null && shopContentRt != null)
                UI.Run(FocusShopCardRoutine(shopScrollRef, shopContentRt, focusCardName));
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
                // LEAD-16: section headers ("sec_Boosters") align cleanly near top of viewport; individual cards center
                float desiredTop;
                if (cardName.StartsWith("sec_", StringComparison.Ordinal))
                {
                    float cardTopFromTop = -target.anchoredPosition.y - (1f - target.pivot.y) * target.rect.height;
                    desiredTop = Mathf.Clamp(cardTopFromTop - 12f, 0f, maxScroll);
                }
                else
                {
                    float cardCenterFromTop = -target.anchoredPosition.y + (target.pivot.y - 0.5f) * target.rect.height;
                    desiredTop = Mathf.Clamp(cardCenterFromTop - vpH * 0.5f, 0f, maxScroll);
                }
                sr.verticalNormalizedPosition = Mathf.Clamp01(1f - desiredTop / maxScroll);
            }
            if (!Save.D.rm) UI.Bump(target, 1.045f, 0.26f);
        }

        static UnityEngine.UI.Image BuildK2BundleShell(Transform parent, string name, List<ShopItemTile> items, string barSprite, float k, out UnityEngine.UI.Image barImg, float tileRowH = 108f, float barH = 80f)
        {
            // VI-TRI #17: tighten padX/padBot so blue footer bar hugs inner gold rim without leaving 13-14 px cream gap
            float padTop = 11f * k, padBot = 20f * k, padX = 11f * k;
            float tilePad = 8f * k;
            float totalH = padTop + padBot + tilePad * 2f + tileRowH + barH;

            var card = UI.Img(name, parent, "ui-k2-offer-frame");
            Overlays.ApplyK1Slice(card, k);
            card.gameObject.AddComponent<LayoutElement>().preferredHeight = totalH;

            var cin = UI.Node("inner", card.transform);
            UI.Stretch(cin, padX, padBot, padX, padTop);

            var tilesHost = UI.Node("tilesHost", cin);
            tilesHost.anchorMin = Vector2.zero; tilesHost.anchorMax = Vector2.one;
            tilesHost.offsetMin = new Vector2(tilePad, barH + tilePad);
            tilesHost.offsetMax = new Vector2(-tilePad, -tilePad);
            var row = BuildK2TileRow(tilesHost, items, k, tileRowH, spacingPt: items != null && items.Count >= 4 ? 6f : 10f);
            UI.Stretch(row);

            barImg = UI.Img("bar", cin, barSprite);
            barImg.raycastTarget = false;
            Overlays.ApplyK1Slice(barImg, k);
            barImg.rectTransform.anchorMin = new Vector2(0f, 0f);
            barImg.rectTransform.anchorMax = new Vector2(1f, 0f);
            barImg.rectTransform.pivot = new Vector2(0.5f, 0f);
            barImg.rectTransform.anchoredPosition = Vector2.zero;
            barImg.rectTransform.sizeDelta = new Vector2(0f, barH);
            Overlays.AttachK2Stripes(barImg.transform, k, -5f * k, -5f * k, -5f * k, -5f * k);
            return card;
        }

        // U-129a: store prices come in any currency ("1.234.000 ₫"): shrink instead of cutting
        internal static void FitPrice(UnityEngine.UI.Text t) { t.resizeTextForBestFit = true; t.resizeTextMinSize = 9; t.resizeTextMaxSize = t.fontSize; }

        // U-129a / U-281: grey K2 lock button (keeps exact name "locked" for iap.cs!)
        static void ShopLockButton(Transform parent, int unlockAt, float k, float w = 126f)
        {
            var bt = Overlays.BuildK2PriceBtn(parent, "locked", "Lv." + unlockAt, k, w, 58f * k, () => UI.Toast("Unlocks at Lv." + unlockAt), "ui-k2-btn-grey", C.Hex("#243047"), Mathf.Max(16, Mathf.RoundToInt(22f * k)));
            ((RectTransform)bt.transform).anchoredPosition = new Vector2(-4f * k, -2.8f * k);
        }

        // U-281 / U-333 + VI-TRI #10: Unified GREEN coin-purchase button optically centered (-2.8*k compensates bottom PNG shadow)
        static void ShopCoinButton(Transform parent, string name, int cost, float k, float w, Action onClick, float rightOff = -4f)
        {
            bool afford = Save.D.coins >= cost;
            float btnH = 64f * k;
            var bt = UI.Btn(name, parent, "ui-k-btn-green", null, 0, onClick);
            if (bt.targetGraphic is UnityEngine.UI.Image bi) Overlays.ApplyK1Slice(bi, k, 1.44f);
            UI.Place((RectTransform)bt.transform, new Vector2(1f, 0.5f), new Vector2(rightOff * k, -2.8f * k), new Vector2(w, btnH), new Vector2(1f, 0.5f));

            var bh = UI.Node("c", bt.transform);
            // F122 (R5-S8): -1.3*k left optical shift compensates ic-coin-gold.png 7.8% transparent left pad vs right outline (dcx +3.27->~0px@1080)
            UI.Stretch(bh, 12.7f * k, 13f * k, 15.3f * k, 8f * k);
            var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 5f * k; hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true; hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
            var ci = UI.Img("ci", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = 24f * k; ciLe.preferredHeight = 24f * k;
            int costFs = Mathf.Max(16, Mathf.RoundToInt(22f * k));
            var ct = UI.CardTxt("ct", bh, cost.ToString("N0"), costFs, afford ? Color.white : C.Hex("#FF4A4A"), TextAnchor.MiddleCenter, afford ? C.Hex("#0F5A06") : C.Hex("#640808"), 2.4f * k, 1.1f * k);
            ct.resizeTextForBestFit = true; ct.resizeTextMinSize = 14; ct.resizeTextMaxSize = costFs;
            ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            ct.rectTransform.sizeDelta = new Vector2(64f * k, 28f * k);
        }

        void BuildIapBundleRow(Transform content, IapDef d, string title, int unlockedCount, float k)
        {
            if (!Store.Sellable(d.id)) return;   // U-228
            string internalId = d.id;
            string summary = PackItemsLine(d);
            var tiles = BuildPackItemTiles(d);
            if (unlockedCount == 0)
                tiles.Add(new ShopItemTile { icon = "ic-lock", label = "Lv." + Boosters.All[0].unlockAt });

            BuildK2BundleShell(content, "iap_" + internalId, tiles, "ui-k2-shop-bar-blue", k, out var bar, tileRowH: 118f * k, barH: 84f * k);
            string priceStr = Store.Price(internalId);
            float btnW = (unlockedCount > 0 && priceStr != null && priceStr.Length > 7 ? 164f : 152f) * k;

            // F079: single-line vertically centered title so "Demolition Pack" never wraps awkwardly next to long VND prices
            var nm = UI.CardTxt("nm", bar.transform, title, Mathf.Max(20, Mathf.RoundToInt(27f * k)), Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 3.2f * k, 1.5f * k);
            nm.verticalOverflow = VerticalWrapMode.Truncate;
            nm.resizeTextForBestFit = true; nm.resizeTextMinSize = 16; nm.resizeTextMaxSize = nm.fontSize;
            nm.rectTransform.anchorMin = new Vector2(0f, 0.5f); nm.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            nm.rectTransform.offsetMin = new Vector2(14f * k, -17f * k); nm.rectTransform.offsetMax = new Vector2(-(btnW + 18f * k), 17f * k);

            if (unlockedCount == 0) { ShopLockButton(bar.transform, Boosters.All[0].unlockAt, k, btnW); return; }   // U-129a: a booster pack with no booster in it is not sold
            var buy = Overlays.BuildK2PriceBtn(bar.transform, "buy_" + internalId, priceStr, k, btnW, 70f * k, () => RequestIapPurchase(internalId, title, summary));
            ((RectTransform)buy.transform).anchoredPosition = new Vector2(-8f * k, -2.8f * k);
        }

        // U-129a / U-305 Batch 3: the reward is Store's business (Store.Grant); this screen says thanks & flies granted items to wallet/home
        void RequestIapPurchase(string internalId, string title, string summary)
        {
            AudioMan.I.Sfx("tap");
            int coinsBefore = Save.D.coins;
            Store.Buy(internalId, confirm => ShowMockIapConfirm(StoreSku(internalId), title, Iap.Get(internalId).usd, summary, confirm), () =>
            {
                AudioMan.I.Sfx("coin"); Services.Haptics.Play("upgrade");
                UI.Toast((Store.Live ? "" : "[Mock] ") + title + " unlocked!");
                int coinsAfter = Save.D.coins;
                bool onShop = shop != null && shop.gameObject.activeSelf;
                RectTransform walletRt = (onShop && shopCoinPill != null) ? shopCoinPill : HomeCoinPill;
                UnityEngine.UI.Text walletTxt = (onShop && shopCoins != null) ? shopCoins : homeCoins;
                if (coinsAfter > coinsBefore && walletRt != null)
                    Motion.FlyRewards("ic-coin-gold", 7, new Vector2(Screen.width * 0.5f, Screen.height * 0.48f), walletRt, walletTxt, coinsBefore, coinsAfter);
                var def = Iap.Get(internalId);
                if (def != null && (def.boosterEach > 0 || def.ball > 0))
                {
                    RectTransform bstTgt = onShop ? (shop.Find("tabbar/inner/tab1/ic") as RectTransform) : (homeCol != null ? homeCol.Find("side_Boosters") as RectTransform : null);
                    if (bstTgt != null)
                        Motion.FlyRewards(LatestUnlockedBoosterIcon(), 3, new Vector2(Screen.width * 0.5f, Screen.height * 0.48f), bstTgt);
                }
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

        // U-319: the Home lives pill from the save (the caller read GameClock); hidden before lives count
        void RefreshLivesPill()
        {
            if (livesPillGo == null) return;
            bool on = Lives.Active(Save.D.level);
            if (livesPillGo.activeSelf != on) livesPillGo.SetActive(on);
            livesSecs = 0;
            if (!on) return;
            int left = Lives.Left(ref Save.D.lives, GameClock.Now);
            livesSecs = Lives.SecsToNext(ref Save.D.lives, GameClock.Now);
            livesRefT = Time.realtimeSinceStartup;
            if (livesNTxt != null) livesNTxt.text = left.ToString();
            if (livesTmTxt != null) livesTmTxt.text = livesSecs > 0 ? Lives.Clock(livesSecs) : "Full";
            if (livesPlusGo != null) livesPlusGo.SetActive(livesSecs > 0);
        }

        // U-319 / U-333(a): tap full lives pill -> gentle heart bounce instead of overlapping "Lives are full!" toast over Level CTA
        void OnLivesTap()
        {
            GameClock.Read();
            if (Lives.SecsToNext(ref Save.D.lives, GameClock.Now) <= 0)
            {
                if (livesPillGo != null)
                {
                    var icTr = livesPillGo.transform.Find("ic") as RectTransform;
                    UI.Bump(icTr != null ? icTr : (RectTransform)livesPillGo.transform, 1.18f, 0.22f);
                }
                return;
            }
            Overlays.MoreLives("pill", Refresh, Refresh);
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
                    offerModalTimerTxt.text = "Ends " + FormatCountdown(offerModalSecs);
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
            if (shopCoins != null && shop != null && shop.gameObject.activeSelf && !Motion.CoinRollActive) shopCoins.text = Save.D.coins.ToString("N0");
            if (mapCoins != null && map != null && map.gameObject.activeSelf && !Motion.CoinRollActive) mapCoins.text = Save.D.coins.ToString("N0");
            if (starterTimerTxt != null && shop != null && shop.gameObject.activeSelf && shopOfferSecs > 0)
            {
                long rem = shopOfferSecs - (long)(Time.realtimeSinceStartup - shopOfferRefT);
                if (rem > 0) starterTimerTxt.text = FormatCountdown(rem);
                else
                {
                    shopOfferSecs = 0;
                    starterTimerTxt.text = "Ended";
                    var liveCheck = OfferTiming.Live(ref Save.D.shop.offer, OfferNow(false));
                    if (liveCheck.kind != OfferKind.Timed || liveCheck.secsLeft <= 0)
                    {
                        shopDynKey = null;
                        ShowShop();
                    }
                }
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
                if (rem > 0) offerModalTimerTxt.text = "Ends " + FormatCountdown(rem);
                else { offerModalSecs = 0; offerModalTimerTxt.text = "Offer Ended"; Refresh(); }
            }
            if (livesTmTxt != null && livesPillGo != null && livesPillGo.activeInHierarchy && livesSecs > 0)   // U-319
            {
                long rem = livesSecs - (long)(Time.realtimeSinceStartup - livesRefT);
                if (rem > 0) livesTmTxt.text = Lives.Clock(rem);
                else { livesSecs = 0; GameClock.Read(); RefreshLivesPill(); }   // a life is back (or the clock moved): read again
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

    // U-227 + U-309 (LEAD-6): Compact bottom TabBar safe-area fitter.
    // - iPhone Home Indicator (8..13 pt) / simulated safe area: label bottom sits 20..24 pt above screen bottom (no 50 pt empty gap)
    // - Flat screen (no indicator): label bottom sits 12..16 pt above screen bottom
    // - Android 3-button nav bar: stays completely above OS nav buttons
    // - Active tab pod always extends seamlessly past screen bottom (0 px gap)
    public class TabBarSafeFitter : MonoBehaviour
    {
        public RectTransform inner;
        public RectTransform activePod;
        public float baseHeight = 112f;
        public float ks = 1f;
        public float activePodWidth = 170f;
        public float activePodHeight = 148f;
        public float maxWidth = UI.MaxContentWidth;
        public Action onLayoutUpdated;
        public float CurrentBarHeight { get; private set; }
        public float CurrentActiveTop { get; private set; }
        float lastBot = -1f, lastW = -1f;

        public static void ComputeMetrics(float botInset, float kScale, out float contentLift, out float barTotalH, out float activeTopFromScreen)
        {
            float baseBarH = 112f * kScale;
            float podH = 148f * kScale;
            float labelY = 12f * kScale;
            bool isAndroidThreeBtn = (Application.platform == RuntimePlatform.Android && botInset >= 36f) || botInset > 42f;
            if (botInset < 1f)
            {
                contentLift = 0f;
            }
            else if (isAndroidThreeBtn)
            {
                contentLift = botInset;
            }
            else
            {
                // Label box sits at y = labelY inside inner; aim box bottom at 20 pt (glyph bottom ~21.5..24 pt, cleanly above 8..13 pt Home Indicator)
                float targetBoxBot = Mathf.Min(20f, botInset);
                contentLift = Mathf.Max(0f, targetBoxBot - labelY);
            }
            barTotalH = baseBarH + contentLift;
            activeTopFromScreen = podH + contentLift;
        }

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

            ComputeMetrics(botInset, ks, out float contentLift, out float totalBarH, out float activeTop);
            // Respect custom baseHeight if overridden
            if (Mathf.Abs(baseHeight - 112f * ks) > 0.5f) totalBarH = baseHeight + contentLift;
            CurrentBarHeight = totalBarH;
            CurrentActiveTop = activeTop;

            bar.sizeDelta = new Vector2(0f, totalBarH);
            float xInset = pw > maxWidth ? (pw - maxWidth) * 0.5f : 0f;
            inner.anchorMin = Vector2.zero;
            inner.anchorMax = Vector2.one;
            inner.offsetMin = new Vector2(xInset, contentLift);
            inner.offsetMax = new Vector2(-xInset, 0f);

            if (activePod != null)
            {
                // Run seamlessly below bottom edge of screen so active pod is never cut off above the safe zone
                float botExt = contentLift + 8f;
                activePod.anchoredPosition = new Vector2(0f, -botExt);
                activePod.sizeDelta = new Vector2(activePodWidth, activePodHeight + botExt);
            }
            onLayoutUpdated?.Invoke();
        }
    }

    // U-322(a) (F052): Keeps Shop fixed top bar & scroll viewport strictly synced with SafeColumn's live top inset
    // (works under both real hardware notches and Editor simulated SafeColumnFitter overrides so cards NEVER slip behind wallet/"Shop").
    public class ShopTopSafeFitter : MonoBehaviour
    {
        public RectTransform col;
        public RectTransform topBar;
        public RectTransform listHost;
        public float baseBelowSafe;
        float lastH = -1f;

        void OnEnable() { ApplyNow(); }
        void LateUpdate() { ApplyNow(); }

        public void ApplyNow()
        {
            if (topBar == null || listHost == null) return;
            var root = (RectTransform)transform;
            float ph = root.rect.height > 1f ? root.rect.height : UI.Size.y;
            float colTop = (col != null && col.anchorMax.y < 0.999f) ? (1f - col.anchorMax.y) * ph : 0f;
            float topSafe = Mathf.Max(UI.TopSafeCss, colTop);
            float totalH = topSafe + baseBelowSafe;
            if (Mathf.Abs(totalH - lastH) < 0.25f) return;
            lastH = totalH;
            topBar.sizeDelta = new Vector2(0f, totalH);
            var om = listHost.offsetMax;
            listHost.offsetMax = new Vector2(om.x, -totalH);
        }
    }
}
