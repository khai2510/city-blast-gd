// U-129a: the one door for real-money purchases. Every screen buys through Store.Buy; every PAID transaction comes back through
// Deliver, whether the player waits for it, it is approved an hour later, or the app was closed in between (the store hands an
// unfinished transaction over again at the next launch). What a product gives is decided here from its id (Economy.cs Iap), never
// by the button that sold it, and the reward and the transaction id are saved in ONE write: paid = granted exactly once.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class Store
    {
        class Order { public string id; public bool delivered; }

        static Order cur; static float curT, restoreT = -999f;
        public static bool asRelease;   // bench: behave like a release build (no sandbox purchase, no sandbox ad)
        public static int RescueDeliverySeq { get; private set; }   // U-147.3: incremented whenever a rescue pack (d.tnt > 0) is delivered

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { cur = null; curT = 0f; restoreT = -999f; asRelease = false; RescueDeliverySeq = 0; }

        // U-129b: CB_TEST_STORE (OFF by default) enables fake purchases/ads in internal TestFlight builds with an explicit TEST badge.
        // Any non-Editor build WITHOUT CB_TEST_STORE has Sandbox == false and NEVER grants fake rewards (even in Debug builds).
        public static bool TestStore
        {
            get
            {
#if CB_TEST_STORE
                return !asRelease;
#else
                return false;
#endif
            }
        }
        public static bool Sandbox
        {
            get
            {
                if (asRelease) return false;
#if UNITY_EDITOR || CB_TEST_STORE
                return true;
#else
                return false;
#endif
            }
        }
        public static bool Live { get { return Services.IAP != null && Services.IAP.Ready; } }
        public static bool CanSell { get { return Live || Sandbox; } }
        // U-240(4): a real store is set up (the release build's Unity IAP) but has not answered yet (offline, App Store slow):
        // the Shop and the Coin Shortage card say so instead of showing nothing. Never in the Editor / TEST sandbox.
        public static bool Waiting { get { return !Sandbox && Services.IAP != null && !(Services.IAP is StubIAP); } }
        public const string WaitLine = "Store is loading. Check your connection.";
        static void Contacting() { UI.Toast("Contacting the App Store..."); }

        // U-228 (iOS release): a pack is drawn only when it can really be bought: the live store knows it and has a price for it
        // (a product missing or rejected on App Store Connect has none), or the fake store of the Editor / CB_TEST_STORE build.
        // A release build without the store package shows no pack, no "—" price, no "Store not connected".
        public static bool Sellable(string id)
        {
            if (Iap.Get(id) == null) return false;
            if (Live) return !NotSoldLive(id) && !string.IsNullOrEmpty(Services.IAP.PriceLabel(Screens.StoreSku(id)));
            return Sandbox;
        }
        // U-229 (iOS 1.0, Khai 29/12): never sold by the live store even if App Store Connect ever lists them: Remove Ads (1.0 has
        // no ads) and the old Fail Offer (kept in Iap.All only so an old open transaction would still deliver)
        public static bool NotSoldLive(string id) { return id == Iap.NoAds.id || id == Iap.FailOffer.id; }
        // U-228: Remove Ads is sold only when there are ads to remove: a real ad SDK, or the fake ads of the Editor / TEST build
        public static bool AdsToRemove { get { return MockAds.UsingRealAdsSdk() || MockAds.AllowMockAds; } }
        public static bool NoAdsForSale { get { return !Save.D.shop.noAds && AdsToRemove && Sellable(Iap.NoAds.id); } }
        // U-228: Restore Purchases (Apple 3.1.1) wherever a store can answer it
        public static bool CanRestore { get { return Live || Sandbox; } }
        public static string[] SellableOnly(string[] ids)
        {
            if (ids == null) return null;
            var keep = new List<string>();
            foreach (var id in ids) if (Sellable(id)) keep.Add(id);
            return keep.Count == ids.Length ? ids : keep.ToArray();
        }

        // App start, after Save.Load: purchases left open by the last session may arrive from now on
        public static void Init() { PruneWaiting(true); BindProvider(Services.IAP); }
        internal static void BindProvider(IIAP p)
        {
            if (p == null) return;
            p.Deliver = (sku, txn) => Deliver(sku, txn, false);
            p.Reject = OnReject;
        }

        public const long WaitingExpirySec = 24L * 3600L;   // U-147.2: auto-clear stale pending locks after 24 h (late delivery still grants once via txn)
        static long NowSec() { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }

        static void PruneWaiting(bool writeIfChanged)
        {
            if (Save.D == null || Save.D.shop == null) return;
            var S = Save.D.shop;
            if (S.waitingAt == null) S.waitingAt = new List<PendingWait>();
            long now = NowSec();
            bool dirty = false;
            // Migrate old saves that only had List<string> waiting (no timestamp)
            if (S.waiting != null && S.waiting.Count > 0)
            {
                foreach (var oldId in S.waiting)
                {
                    if (string.IsNullOrEmpty(oldId)) continue;
                    if (!S.waitingAt.Exists(e => e != null && e.id == oldId))
                        S.waitingAt.Add(new PendingWait { id = oldId, t = now });
                }
                S.waiting.Clear();
                dirty = true;
            }
            for (int i = S.waitingAt.Count - 1; i >= 0; i--)
            {
                var e = S.waitingAt[i];
                if (e == null || string.IsNullOrEmpty(e.id)) { S.waitingAt.RemoveAt(i); dirty = true; continue; }
                if (e.t <= 0 || e.t > now + 3600L) { e.t = now; dirty = true; continue; }
                if (now - e.t >= WaitingExpirySec) { S.waitingAt.RemoveAt(i); dirty = true; }
            }
            if (dirty && writeIfChanged) Save.Write();
        }

        public static bool IsWaiting(string id)
        {
            if (string.IsNullOrEmpty(id) || Save.D == null || Save.D.shop == null) return false;
            PruneWaiting(true);
            var w = Save.D.shop.waitingAt;
            return w != null && w.Exists(e => e != null && e.id == id);
        }
        // U-261 (monet §3.3 step 0): a purchase is waiting (Ask to Buy, pending) -> no pack opens by itself
        public static bool AnyWaiting
        {
            get
            {
                if (Save.D == null || Save.D.shop == null) return false;
                PruneWaiting(true);
                var w = Save.D.shop.waitingAt;
                return w != null && w.Count > 0;
            }
        }
        static void MarkWaiting(string id)
        {
            if (string.IsNullOrEmpty(id) || Save.D == null || Save.D.shop == null) return;
            PruneWaiting(false);
            var w = Save.D.shop.waitingAt;
            long now = NowSec();
            var curItem = w.Find(e => e != null && e.id == id);
            if (curItem != null) curItem.t = now;
            else w.Add(new PendingWait { id = id, t = now });
            Save.Write();
        }
        static void ClearWaitingNoSave(string id)
        {
            if (string.IsNullOrEmpty(id) || Save.D == null || Save.D.shop == null) return;
            var S = Save.D.shop;
            if (S.waiting != null) S.waiting.Remove(id);
            if (S.waitingAt != null) S.waitingAt.RemoveAll(e => e == null || e.id == id);
        }
        static void OnReject(string sku, string reason)
        {
            var d = Iap.All.Find(x => Screens.StoreSku(x.id) == sku);
            if (d == null) return;
            bool had = IsWaiting(d.id);
            ClearWaitingNoSave(d.id);
            if (had) Save.Write();
            if (had && App.I != null) App.I.WalletChanged();
            Services.Log("iap_reject:" + sku + ":" + (reason ?? ""));
            Track("iap_fail", sku, d, false);
            if (had) UI.Toast("Purchase was declined or expired.");
        }

        // the store's own price in the player's currency; the $ of Economy.cs only stands in where purchases are fake
        public static string Price(string id)
        {
            if (Live)
            {
                string s = Services.IAP.PriceLabel(Screens.StoreSku(id));
                if (!string.IsNullOrEmpty(s)) return s;
            }
            var d = Iap.Get(id);
            return Sandbox && d != null ? "$" + d.usd.ToString("0.00", CultureInfo.InvariantCulture) : "—";
        }

        // sandboxSheet(confirm): shows the fake checkout when no store is connected. onOk: the reward is already in the save; only
        // the screen's own follow-up (toast, coins flying, back to the level). Not called when the purchase arrives later.
        public static void Buy(string id, Action<Action> sandboxSheet, Action onOk)
        {
            var d = Iap.Get(id); if (d == null) return;
            if (d.noAds && Save.D.shop.noAds) { UI.Toast("Ads are already off"); return; }
            if (IsWaiting(id)) { UI.Toast("Waiting for approval. It arrives by itself."); return; }
            if (cur != null && Time.realtimeSinceStartup - curT < 120f) { UI.Toast("Purchase in progress"); return; }   // one checkout at a time (120 s: a store that never answers)
            string sku = Screens.StoreSku(id);
            Track("iap_tap", sku, d, !Live);
            if (Live)
            {
                Init();   // the provider may have been set after App start
                Contacting();   // U-240(4): the App Store sheet can take seconds to come up; the tap is answered now
                var o = new Order { id = id }; cur = o; curT = Time.realtimeSinceStartup;
                bool answered = false;
                Services.IAP.Purchase(sku, (res, err) =>
                {
                    if (answered) return;
                    answered = true;
                    if (cur == o) cur = null;
                    if (o.delivered) { if (onOk != null) onOk(); return; }
                    if (res == BuyResult.Cancel) { Track("iap_cancel", sku, d, false); return; }
                    if (res == BuyResult.Fail)
                    {
                        Track("iap_fail", sku, d, false);
                        UI.Toast(string.IsNullOrEmpty(err) ? "Purchase didn't go through. You weren't charged." : err);
                        return;
                    }
                    // Pending (a parent has to approve, a slow payment), or paid but not handed over yet: nothing is given now
                    MarkWaiting(id);
                    if (App.I != null) App.I.WalletChanged();
                    Track("iap_pending", sku, d, false);
                    UI.Toast(res == BuyResult.Pending ? "Waiting for approval. It arrives by itself." : "Payment received. Your items are on the way.");
                });
                return;
            }
            if (!Sandbox || sandboxSheet == null) { UI.Toast("Store unavailable. Please try again later."); return; }
            sandboxSheet(() =>
            {
                var o = new Order { id = id }; cur = o; curT = Time.realtimeSinceStartup;
                Deliver(sku, "mock-" + Guid.NewGuid().ToString("N"), true);
                cur = null;
                if (o.delivered && onOk != null) onOk();
            });
        }

        // true = the reward is saved (now or earlier): the provider may finish the transaction. false = keep it open.
        static bool Deliver(string sku, string txn, bool mock)
        {
            var d = Iap.All.Find(x => Screens.StoreSku(x.id) == sku);
            if (d == null || string.IsNullOrEmpty(txn)) { Services.Log("iap_refused:" + sku); return false; }
            var S = Save.D.shop; if (S.txn == null) S.txn = new List<string>();
            ClearWaitingNoSave(d.id);
            string tail = "#" + txn;
            if (S.txn.Exists(t => t.EndsWith(tail, StringComparison.Ordinal))) { Services.Log("iap_repeat:" + sku); return true; }
            int coinsAdded = Grant(d);
            S.txn.Add((mock ? "mock:" : "live:") + sku + ":" + DateTimeOffset.UtcNow.ToUnixTimeSeconds() + tail);
            Save.Write();   // reward + transaction id together
            if (coinsAdded > 0) Economy.TrackCoins(coinsAdded, "iap_" + d.id);
            Services.Log((mock ? "iap_mock_ok:" : "iap_ok:") + sku);
            Track("iap_purchase", sku, d, mock);
            bool here = cur != null && cur.id == d.id;
            if (here) cur.delivered = true;
            if (d.tnt > 0) RescueDeliverySeq++;
            if (Screens.I != null) Screens.I.WalletChanged();
            if (App.I != null) App.I.WalletChanged();
            bool loseGone = d.tnt > 0 && (App.I == null || !App.I.LoseCardOpen);
            if (!here) UI.Toast(loseGone ? "Rescue Pack added to your wallet" : (d.name + " delivered!"));   // approved later, or paid in the last session
            else if (loseGone) UI.Toast("Rescue Pack added to your wallet");   // Lose card closed while checkout was running
            return true;
        }

        // no Save.Write in here; returns total coins granted for coin_delta analytics
        static int Grant(IapDef d)
        {
            var S = Save.D.shop;
            if (d.noAds) S.noAds = true;
            if (d.id == Iap.Starter.id) S.starter = true;
            OfferTiming.Bought(ref S.offer, d.id);   // U-132: closes timed offer even if approved late
            int coins = d.coins;
            if (d.id == Iap.Piggy.id)
            {   // what is saved up at the moment of delivery; never under the minimum the pack is sold for
                coins = Mathf.Max(Economy.PiggyMin, Screens.SyncPiggyBank(false));
                S.pk[0] = 0;
            }
            // the TNT of a rescue pack goes in as the price of a rescue: the open Lose card spends it at once (Game.Rescue); a pack
            // that arrives after the card is gone leaves those coins in the wallet
            if (d.tnt > 0) coins += Economy.RescueCost;
            Save.D.coins += coins;
            foreach (var b in Boosters.All)
            {
                if (!Boosters.Unlocked(b.key)) continue;   // never opens a booster early
                int n = d.boosterEach + (b.key == "wreck" ? d.ball : 0);
                if (n > 0) SaveData.Set(Save.D.bst, b.key, Boosters.Stock(b.key) + n);
            }
            return coins;
        }

        public static void Restore()
        {
            if (!Live)
            {
                if (!Sandbox) { UI.Toast("Store unavailable. Please try again later."); return; }
                Services.Log("restore_mock");
                bool had = Save.D.shop.noAds || (Save.D.shop.txn != null && Save.D.shop.txn.Exists(t => t.Contains(".noads:")));
                Restored(had, "[Mock] ");
                return;
            }
            if (Time.realtimeSinceStartup - restoreT < 60f) return;   // already asking
            restoreT = Time.realtimeSinceStartup;
            Init();
            Contacting();   // U-240(4)
            Services.IAP.Restore((ok, owned) =>
            {
                restoreT = -999f;
                if (!ok) { UI.Toast("Couldn't reach the store. Please try again."); return; }
                Restored(Save.D.shop.noAds || (owned != null && owned.Contains(Screens.StoreSku(Iap.NoAds.id))), "");
            });
        }

        static void Restored(bool noAds, string pre)
        {
            if (noAds && !Save.D.shop.noAds) { Save.D.shop.noAds = true; Save.Write(); }
            if (Screens.I != null) Screens.I.WalletChanged();
            UI.Toast(pre + (noAds ? "Purchases restored. Ads are off." : "Nothing to restore."));
        }

        static void Track(string ev, string sku, IapDef d, bool mock)
        {
            if (Services.Analytics != null) Services.Analytics.Event(ev, new Dictionary<string, object> { { "sku", sku }, { "id", d.id }, { "usd", d.usd }, { "mock", mock }, { "level", Save.D.level + 1 }, { "coins", Save.D.coins } });
        }
    }
}
