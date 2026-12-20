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

    public interface IIAP
    {
        bool Ready { get; }
        string PriceLabel(string productId);                              // from the store, in the player's currency
        void Purchase(string productId, Action<bool, string> done);       // ok, error ("cancel" | message)
        void Restore(Action<List<string>> done);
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
        public string PriceLabel(string productId) { return "—"; }
        public void Purchase(string productId, Action<bool, string> done) { Services.Log("iap_start:" + productId + " (stub)"); done?.Invoke(false, "Purchase didn't go through. You weren't charged."); }
        public void Restore(Action<List<string>> done) { Services.Log("restore (stub)"); done?.Invoke(new List<string>()); }
    }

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
