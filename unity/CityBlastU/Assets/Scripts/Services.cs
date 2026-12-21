// Ads / IAP / analytics / haptics: interfaces with stub implementations only (no SDK, no keys, no purchases; group C,
// Khai decides later). The facades follow the web's (src/main/shop.js): rewardedReady / showRewarded / showInterstitial,
// purchase / restore, and the web's local event names.
using System;
using System.Collections.Generic;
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

    // U-129a. Contract for a real provider: every PAID transaction goes through Deliver(productId, transactionId) first, at once,
    // when it is approved later, or again at the next launch while it is unfinished; only when Deliver returns true is the
    // transaction finished with the store. done() then only says how the checkout ended. Store.cs is the only caller.
    public interface IIAP
    {
        bool Ready { get; }
        string PriceLabel(string productId);                              // from the store, in the player's currency; null = unknown
        Func<string, string, bool> Deliver { set; }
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

    public class StubIAP : IIAP
    {
        public bool Ready { get { return false; } }
        public string PriceLabel(string productId) { return null; }
        public Func<string, string, bool> Deliver { set { } }
        public void Purchase(string productId, Action<BuyResult, string> done) { Services.Log("iap_start:" + productId + " (stub)"); done?.Invoke(BuyResult.Fail, null); }
        public void Restore(Action<bool, List<string>> done) { Services.Log("restore (stub)"); done?.Invoke(false, null); }
    }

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
        Func<string, string, bool> deliver; int n;
        public Func<string, string, bool> Deliver { set { deliver = value; } }
        public bool Ready { get { return online; } }
        public string PriceLabel(string productId) { return "1.234.000 ₫"; }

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

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Services
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Ads = new StubAds(); IAP = new StubIAP(); Analytics = new LogAnalytics(); Haptics = new WebHaptics(); log.Clear(); }
        public static IAds Ads = new StubAds();
        public static IIAP IAP = new StubIAP();
        public static IAnalytics Analytics = new LogAnalytics();
        public static IHaptics Haptics = new WebHaptics();
        public static readonly List<string> log = new List<string>();
        public static void Log(string s) { log.Add(s); if (log.Count > 200) log.RemoveAt(0); }
    }
}
