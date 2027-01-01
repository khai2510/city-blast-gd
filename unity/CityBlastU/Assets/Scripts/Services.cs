// Ads / IAP / analytics / haptics: interfaces with stub implementations only (no SDK, no keys, no purchases; group C,
// Khai decides later). The facades follow the web's (src/main/shop.js): rewardedReady / showRewarded / showInterstitial,
// purchase / restore, and the web's local event names.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CityBlast
{
    public interface IAds
    {
        bool RewardedReady();
        void ShowRewarded(string placement, Action<bool> done);           // win_x2 | lose_tnt
        void ShowInterstitial(string placement, int levelIdx);
    }

    public enum BuyResult { Ok, Cancel, Fail, Pending }

    // U-129a / U-129b. Contract for a real provider: every PAID transaction goes through Deliver(productId, transactionId) first,
    // at once, when approved later, or again at the next launch while unfinished; only when Deliver returns true is the transaction
    // finished with the store. Reject(productId, reason) clears a persisted pending/waiting purchase when declined or expired.
    // done() then only says how the checkout ended. Store.cs is the only caller.
    public interface IIAP
    {
        bool Ready { get; }
        string PriceLabel(string productId);                              // from the store, in the player's currency; null = unknown
        Func<string, string, bool> Deliver { set; }
        Action<string, string> Reject { set; }                             // U-129b / U-142: declined or expired pending purchase
        void Purchase(string productId, Action<BuyResult, string> done);  // the message is for the player (Fail only), may be null
        void Restore(Action<bool, List<string>> done);                    // reached the store?, owned non-consumables
    }

    public interface IAnalytics { void Event(string name, Dictionary<string, object> p = null); }

    // U-109: the web's haptics2 facade (Haptics.cs WebHaptics). lv = the first hit's level instead of the table's (web
    // opts.lv), delayMs = web opts.delay, stretch = web opts.stretch; Cancel(null) = every scheduled hit
    public interface IHaptics
    {
        void Play(string evt);
        void Play(string evt, string lv, float delayMs, float stretch = 1f);
        void Cancel(string evt);
        void NewWave();
        void Reset();
    }

    public class StubAds : IAds
    {
        public bool RewardedReady() { return false; }
        public void ShowRewarded(string placement, Action<bool> done) { Services.Log("rv_watch:" + placement + " (stub: no ad)"); done?.Invoke(false); }
        public void ShowInterstitial(string placement, int levelIdx) { Services.Log("int_show:" + placement + " (stub: nothing shown)"); }
    }

    // U-265: a fake ad network for the bench (unity/tools/bench/u265.cs) and QA; game code never assigns it. It drives RewardedOnce
    // the way a real SDK adapter must (one RewardedOnce per ShowRewarded call), including the event orders networks really send.
    public sealed class FakeAds : IAds
    {
        public enum Mode { Complete, CloseEarly, NoFill, Error, DoubleReward, LateReward }
        public Mode mode;
        public int shows, interstitials;
        public FakeAds(Mode mode) { this.mode = mode; }
        public bool RewardedReady() { return mode != Mode.NoFill; }
        public void ShowRewarded(string placement, Action<bool> done)
        {
            shows++;
            var once = new RewardedOnce(done);
            switch (mode)
            {
                case Mode.Complete: once.OnRewarded(); once.OnClosed(); break;
                case Mode.CloseEarly: once.OnClosed(); break;                                          // closed mid-ad: false after the grace
                case Mode.NoFill: case Mode.Error: once.OnFailed(); break;                             // failed to show
                case Mode.DoubleReward: once.OnRewarded(); once.OnRewarded(); once.OnClosed(); once.OnClosed(); break;
                case Mode.LateReward: once.OnClosed(); once.OnRewarded(); break;                       // reward after close, inside the grace
            }
        }
        public void ShowInterstitial(string placement, int levelIdx) { interstitials++; }
    }

    public class StubIAP : IIAP
    {
        public bool Ready { get { return false; } }
        public string PriceLabel(string productId) { return null; }
        public Func<string, string, bool> Deliver { set { } }
        public Action<string, string> Reject { set { } }
        public void Purchase(string productId, Action<BuyResult, string> done) { Services.Log("iap_start:" + productId + " (stub)"); done?.Invoke(BuyResult.Fail, null); }
        public void Restore(Action<bool, List<string>> done) { Services.Log("restore (stub)"); done?.Invoke(false, null); }
    }

    // U-129b / U-142 / U-147.5: merges SDK "earned reward" + "ad closed" events into a single guaranteed-once done(bool rewarded) callback.
    // Real ad SDK adapters (LevelPlay / MAX / AdMob) create one per ShowRewarded call so rewards never double-fire or fire before close.
    // If OnClosed arrives before OnRewarded, waits GraceSec (1.5 s real time) for a late reward before emitting false.
    public sealed class RewardedOnce
    {
        public const float GraceSec = 1.5f;
        Action<bool> done;
        bool rewarded, closed, sent;
        Coroutine graceCo;

        public RewardedOnce(Action<bool> done) { this.done = done; }

        public void OnRewarded()
        {
            if (sent) return;
            rewarded = true;
            if (closed) Emit(true);
        }

        public void OnClosed()
        {
            if (sent || closed) return;
            closed = true;
            if (rewarded) { Emit(true); return; }
            graceCo = UI.Run(WaitGrace());
            if (graceCo == null) Emit(false);
        }

        public void OnFailed()
        {
            if (sent) return;
            rewarded = false;
            closed = true;
            Emit(false);
        }

        IEnumerator WaitGrace()
        {
            yield return new WaitForSecondsRealtime(GraceSec);
            graceCo = null;
            Emit(rewarded);
        }

        void Emit(bool ok)
        {
            if (sent) return;
            sent = true;
            if (graceCo != null) { UI.Stop(graceCo); graceCo = null; }
            var cb = done; done = null;
            cb?.Invoke(ok);
        }
    }

#if UNITY_PURCHASING
    // U-129b / U-147.6: ready-to-wire Unity IAP 4.x adapter (com.unity.purchasing 4.9–4.15.x, 4.15.1 installed 29/12; compiled only when UNITY_PURCHASING is defined).
    // No keys or store secrets live in repo; product IDs come directly from Economy.Iap + Screens.StoreSku.
    public class UnityIapProvider : IIAP, UnityEngine.Purchasing.IDetailedStoreListener
    {
        static readonly float[] RetryDelays = { 5f, 15f, 30f, 60f, 120f };
        UnityEngine.Purchasing.IStoreController ctrl;
        UnityEngine.Purchasing.IExtensionProvider ext;
        Func<string, string, bool> deliver;
        Action<string, string> reject;
        string activeSku;
        Action<BuyResult, string> activeDone;
        bool initializing;
        int retryAttempt;
        Coroutine retryCo;

        public bool Ready { get { return ctrl != null; } }
        public Func<string, string, bool> Deliver { set { deliver = value; } }
        public Action<string, string> Reject { set { reject = value; } }

        public void Initialize()
        {
            if (ctrl != null || initializing) return;
            initializing = true;
            if (retryCo != null) { UI.Stop(retryCo); retryCo = null; }
            var b = UnityEngine.Purchasing.ConfigurationBuilder.Instance(UnityEngine.Purchasing.StandardPurchasingModule.Instance());
            foreach (var d in Iap.All)
                if (!Store.NotSoldLive(d.id))   // U-229: 1.0 lists 15 products on App Store Connect (no noads / failoffer)
                b.AddProduct(Screens.StoreSku(d.id), d.noAds ? UnityEngine.Purchasing.ProductType.NonConsumable : UnityEngine.Purchasing.ProductType.Consumable);
#if UNITY_ANDROID
            b.Configure<UnityEngine.Purchasing.IGooglePlayConfiguration>().SetDeferredPurchaseListener(p =>
            {
                if (p != null && p.definition.id == activeSku) CompleteCheckout(BuyResult.Pending, null);
            });
#endif
            UnityEngine.Purchasing.UnityPurchasing.Initialize(this, b);
        }

        void ScheduleRetry()
        {
            if (ctrl != null || initializing || retryCo != null) return;
            float delay = RetryDelays[Mathf.Min(retryAttempt, RetryDelays.Length - 1)];
            retryAttempt++;
            retryCo = UI.Run(RetryAfter(delay));
        }

        IEnumerator RetryAfter(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            retryCo = null;
            if (ctrl == null) Initialize();
        }

        public string PriceLabel(string productId)
        {
            if (ctrl == null) return null;
            var p = ctrl.products.WithID(productId);
            return p != null && p.availableToPurchase ? p.metadata.localizedPriceString : null;
        }

        public void Purchase(string productId, Action<BuyResult, string> done)
        {
            if (ctrl == null) { Initialize(); done?.Invoke(BuyResult.Fail, "Store not ready. Please try again later."); return; }
            // U-229: a product App Store Connect does not list (or rejected) is answered here, before the store sheet
            var p = ctrl.products.WithID(productId);
            if (p == null || !p.availableToPurchase) { Services.Log("unity_iap_unavailable:" + productId); done?.Invoke(BuyResult.Fail, "This item is currently unavailable."); return; }
            activeSku = productId; activeDone = done;
            ctrl.InitiatePurchase(productId);
        }

        public void Restore(Action<bool, List<string>> done)
        {
            if (ctrl == null || ext == null) { done?.Invoke(false, null); return; }
            Action<bool, string> finish = (ok, _) =>
            {
                var owned = new List<string>();
                if (ok && ctrl != null)
                    foreach (var p in ctrl.products.all)
                        if (p.definition.type == UnityEngine.Purchasing.ProductType.NonConsumable && p.hasReceipt) owned.Add(p.definition.id);
                done?.Invoke(ok, owned);
            };
#if UNITY_IOS || UNITY_TVOS || UNITY_STANDALONE_OSX
            ext.GetExtension<UnityEngine.Purchasing.IAppleExtensions>().RestoreTransactions(finish);
#elif UNITY_ANDROID
            ext.GetExtension<UnityEngine.Purchasing.IGooglePlayStoreExtensions>().RestoreTransactions(finish);
#else
            finish(false, "unsupported");
#endif
        }

        public void OnInitialized(UnityEngine.Purchasing.IStoreController c, UnityEngine.Purchasing.IExtensionProvider e)
        {
            initializing = false;
            retryAttempt = 0;
            if (retryCo != null) { UI.Stop(retryCo); retryCo = null; }
            ctrl = c; ext = e;
            Services.Log("unity_iap_ready:" + (c != null ? c.products.all.Length : 0));
#if UNITY_IOS || UNITY_TVOS || UNITY_STANDALONE_OSX
            ext.GetExtension<UnityEngine.Purchasing.IAppleExtensions>().RegisterPurchaseDeferredListener(p =>
            {
                if (p != null && p.definition.id == activeSku) CompleteCheckout(BuyResult.Pending, null);
            });
#endif
            if (Screens.I != null) Screens.I.WalletChanged();
            if (App.I != null) App.I.WalletChanged();
        }

        public void OnInitializeFailed(UnityEngine.Purchasing.InitializationFailureReason error)
        {
            initializing = false;
            Services.Log("unity_iap_init_fail:" + error);
            ScheduleRetry();
        }
        public void OnInitializeFailed(UnityEngine.Purchasing.InitializationFailureReason error, string message)
        {
            initializing = false;
            Services.Log("unity_iap_init_fail:" + error + ":" + message);
            ScheduleRetry();
        }

        public UnityEngine.Purchasing.PurchaseProcessingResult ProcessPurchase(UnityEngine.Purchasing.PurchaseEventArgs args)
        {
            var prod = args != null ? args.purchasedProduct : null;
            string sku = prod != null ? prod.definition.id : "";
            string txn = prod != null ? prod.transactionID : "";
#if UNITY_ANDROID
            if (prod != null && ext != null)
            {
                var gp = ext.GetExtension<UnityEngine.Purchasing.IGooglePlayStoreExtensions>();
                if (gp != null && gp.IsPurchasedProductDeferred(prod))
                {
                    Services.Log("unity_iap_deferred:" + sku);
                    if (sku == activeSku) CompleteCheckout(BuyResult.Pending, null);
                    return UnityEngine.Purchasing.PurchaseProcessingResult.Pending;
                }
            }
#endif
            // U-229: Complete only once the goods are in the save; false keeps the transaction open (Pending) so the store hands it
            // over again at the next launch. The checkout still ends as Ok: Store.Buy shows "on the way" (never "thanks") when
            // nothing was delivered, and marks the pack as waiting
            bool ok = deliver != null && deliver(sku, txn);
            if (!ok) Services.Log("unity_iap_kept_open:" + sku);
            if (sku == activeSku) CompleteCheckout(BuyResult.Ok, null);
            return ok ? UnityEngine.Purchasing.PurchaseProcessingResult.Complete : UnityEngine.Purchasing.PurchaseProcessingResult.Pending;
        }

        public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, UnityEngine.Purchasing.PurchaseFailureReason reason)
        {
            OnPurchaseFailed(product, new UnityEngine.Purchasing.Extension.PurchaseFailureDescription(product != null ? product.definition.id : "", reason, reason.ToString()));
        }

        public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, UnityEngine.Purchasing.Extension.PurchaseFailureDescription desc)
        {
            string sku = product != null ? product.definition.id : (desc != null ? desc.productId : "");
            var r = desc != null ? desc.reason : UnityEngine.Purchasing.PurchaseFailureReason.Unknown;
            Services.Log("unity_iap_fail:" + sku + ":" + r + (desc != null && !string.IsNullOrEmpty(desc.message) ? ":" + desc.message : ""));
            if (sku == activeSku)
                CompleteCheckout(r == UnityEngine.Purchasing.PurchaseFailureReason.UserCancelled ? BuyResult.Cancel : BuyResult.Fail, PlayerFailMessage(r));
            else if (!string.IsNullOrEmpty(sku))
                reject?.Invoke(sku, r.ToString());
        }

        static string PlayerFailMessage(UnityEngine.Purchasing.PurchaseFailureReason r)
        {
            switch (r)
            {
                case UnityEngine.Purchasing.PurchaseFailureReason.PurchasingUnavailable:
                    return "Purchases are disabled on this device.";
                case UnityEngine.Purchasing.PurchaseFailureReason.ProductUnavailable:
                    return "This item is currently unavailable.";
                case UnityEngine.Purchasing.PurchaseFailureReason.PaymentDeclined:
                    return "Payment was declined. You weren't charged.";
                default:
                    return null;
            }
        }

        void CompleteCheckout(BuyResult res, string msg)
        {
            var cb = activeDone; activeDone = null; activeSku = null;
            cb?.Invoke(res, msg);
        }
    }
#endif

#if UNITY_EDITOR
    // U-129a: a store that misbehaves on demand (tools/bench/iap.cs). Editor only.
    public class MockIAP : IIAP
    {
        // ok | cancel | fail | pending (approved at Flush) | twice (the same transaction handed over twice, two answers) |
        // killed (paid, then the app dies: no hand-over, no answer; Flush = the next launch) | late (answer Ok first, goods at Flush)
        public string mode = "ok";
        public bool online = true, restoreOk = true;
        public readonly List<KeyValuePair<string, string>> open = new List<KeyValuePair<string, string>>();   // paid, not finished
        public readonly List<string> owned = new List<string>();
        Func<string, string, bool> deliver; Action<string, string> reject; int n;
        public Func<string, string, bool> Deliver { set { deliver = value; } }
        public Action<string, string> Reject { set { reject = value; } }
        public bool Ready { get { return online; } }
        public readonly HashSet<string> unlisted = new HashSet<string>();   // U-229: store skus App Store Connect would not return
        public Func<string, string> label;   // U-229 bench (review screenshots): a price per store sku; null = the long default
        public string PriceLabel(string productId) { return unlisted.Contains(productId) ? null : label != null ? label(productId) : "1.234.000 ₫"; }

        public void Expire(string productId, string reason = "expired")
        {
            open.RemoveAll(t => t.Key == productId);
            reject?.Invoke(productId, reason);
        }

        public void Purchase(string productId, Action<BuyResult, string> done)
        {
            if (mode == "cancel") { done(BuyResult.Cancel, null); return; }
            if (mode == "fail") { done(BuyResult.Fail, null); return; }
            open.Add(new KeyValuePair<string, string>(productId, "T" + (++n) + "-" + GetHashCode()));
            if (mode == "killed") return;
            if (mode == "pending") { done(BuyResult.Pending, null); return; }
            if (mode == "late") { done(BuyResult.Ok, null); return; }
            var t = open[open.Count - 1];
            Flush();
            if (mode == "twice") { if (deliver != null) deliver(t.Key, t.Value); done(BuyResult.Ok, null); }
            done(BuyResult.Ok, null);
        }

        public void Flush()
        {
            foreach (var t in open.ToArray()) if (deliver != null && deliver(t.Key, t.Value)) open.Remove(t);
        }

        public void Restore(Action<bool, List<string>> done) { done(restoreOk, owned); }
    }
#endif

    public class LogAnalytics : IAnalytics
    {
        public void Event(string name, Dictionary<string, object> p = null)
        {
            if (!Debug.isDebugBuild) return;
            var s = name; if (p != null) foreach (var kv in p) s += " " + kv.Key + "=" + kv.Value;
            Debug.Log("[analytics] " + s);
        }
    }

    // U-132 / U-133: single monotonic-guarded clock for offers, daily gift, and streak chests (unity/docs/offers-wiring.md §4)
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class GameClock
    {
        public static long Now { get; private set; }
        public static int Day { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Now = 0; Day = 0; }
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern long CBBootSeconds();   // Assets/Plugins/iOS/CBClock.mm (CLOCK_MONOTONIC_RAW)
        static long Boot() { return CBBootSeconds(); }
#elif UNITY_ANDROID && !UNITY_EDITOR
        static long Boot() { using (var c = new AndroidJavaClass("android.os.SystemClock")) return c.CallStatic<long>("elapsedRealtime") / 1000; }
#else
        static long Boot() { return 0; }
#endif
        public static void Read()
        {
            Now = GuardedClock.Read(ref Save.D.shop.clock, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), Boot());
            Day = GuardedClock.Day(Now, (int)TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalSeconds);
        }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Services
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Ads = new StubAds(); RewardedOn = RewardedOnDefault; iap = new StubIAP(); Analytics = new LocalAnalytics(); Haptics = new WebHaptics(); log.Clear(); }
        public static IAds Ads = new StubAds();
        // U-265 (Khai QĐ 8): master switch for REAL rewarded ads, OFF in every build until Khai wires an SDK + account and turns it on.
        // Off = MockAds never asks Services.Ads, so a release build shows no rewarded button even with an SDK adapter set. The Editor /
        // CB_TEST_STORE mock modal does not depend on it (Store.Sandbox). Placements: lose_tnt (+3 TNT), win_x2, booster_chip / getmore (+1).
        public const bool RewardedOnDefault = false;
        public static bool RewardedOn = RewardedOnDefault;
        static IIAP iap = new StubIAP();
        // U-129b / U-142: late assignment of Services.IAP always auto-wires Store.Deliver and Store.Reject
        public static IIAP IAP { get { return iap; } set { iap = value ?? new StubIAP(); Store.BindProvider(iap); } }
        // U-217: every build writes the events to a file on the phone (Analytics.cs, unity/docs/analytics-events.md); LogAnalytics
        // is the old console-only sink. A real SDK goes in AnalyticsLog.Forward, not here.
        public static IAnalytics Analytics = new LocalAnalytics();
        public static IHaptics Haptics = new WebHaptics();
        public static readonly List<string> log = new List<string>();
        public static void Log(string s) { log.Add(s); if (log.Count > 200) log.RemoveAt(0); }
    }
}
