// Local save, the web's blastRush.save.v2 object (spec: unity/PORT-NOTES.md §Save). Stored as JSON in PlayerPrefs under the
// same key name. Dictionaries of the web save are kept as key lists (JsonUtility has no dictionaries).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    [Serializable] public class KV { public string k; public int v; }
    [Serializable] public class PendingWait { public string id; public long t; }   // U-147.2: waiting IAP entry with UTC timestamp (24h expiry)
    [Serializable] public class IntroMark { public string id; public int c, f; }
    // U-300(1): a rescue paid for (900 coins, a rescue pack or a rewarded ad) whose TNT has not all gone off yet. slot = the level
    // file it was bought on, tnt = TNT still unused, src = "coins" / "pack" / "ad". tnt 0 = none (old saves read as none).
    [Serializable] public class RescueHold { public int slot, tnt; public string src = ""; }
    // U-307(a): boosters paid on the pre-level pick card of level file `slot`, held until the try is spent (Boosters.HoldPick)
    [Serializable] public class PickHold { public int slot; public List<string> keys = new List<string>(); }
    [Serializable] public class Upg { public int power, charge, magnet, slowmo, pocket; }
    [Serializable] public class AdsState { public int lastLv = -99; public float lastT; public string day = ""; public int nDay, autoDay; }
    [Serializable] public class ShopState
    {
        public bool noAds, noAdsNew, starter, starterNew; public long starterT; public int sess;
        public List<string> txn = new List<string>(); public List<int> pk = new List<int>();
        public List<string> waiting = new List<string>();   // legacy U-129b waiting ids (migrated into waitingAt on read)
        public List<PendingWait> waitingAt = new List<PendingWait>();   // U-147.2: pending/late product ids with timestamp (24h expiry)
        public AdsState ads = new AdsState(); public string foDay = ""; public int foN;
        public ClockState clock; public DailyState gift; public StreakState streak; public OfferState offer;   // U-132 / U-133
    }

    [Serializable]
    public class SaveData
    {
        public int cv = 7;
        public int level;            // 0-based index of the next unbeaten level (position in LevelData.Slots, not a file number)
        public int coins;
        public Upg upg = new Upg();
        public List<KV> best = new List<KV>(), bp = new List<KV>();   // best % (x10) per level slot (file number; cv 6 = per index), best passing %
        public bool mute, rm, zh, bconf;
        public bool music = true;
        public bool vib = true;      // web: localStorage blastRush.haptics.v1 {enabled}
        public List<KV> bst = new List<KV>();     // booster stock
        public List<KV> bseen = new List<KV>();   // booster introduced (usable)
        public List<KV> nu = new List<KV>();
        public List<IntroMark> intro = new List<IntroMark>();
        public List<KV> pre = new List<KV>();     // pre-level lesson taught per booster
        public int tutv = Save.TUT_V;
        public ShopState shop = new ShopState();
        public RescueHold resc = new RescueHold();   // U-300(1)
        public PickHold pick = new PickHold();       // U-307(a)
        public LivesState lives;                     // U-319 (Lives.cs): a save without it = full, nothing owed
        public LoopState loop = new LoopState();     // U-343 (LevelLoop.cs): a save without it = nothing drawn yet

        public static int Get(List<KV> l, string k) { foreach (var e in l) if (e.k == k) return e.v; return 0; }
        public static void Set(List<KV> l, string k, int v) { foreach (var e in l) if (e.k == k) { e.v = v; return; } l.Add(new KV { k = k, v = v }); }
        public IntroMark Intro(string id) { foreach (var e in intro) if (e.id == id) return e; var m = new IntroMark { id = id }; intro.Add(m); return m; }
        public bool IntroDone(string id) { foreach (var e in intro) if (e.id == id) return e.c != 0 || e.f != 0; return false; }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Save
    {
        public const string Key = "blastRush.save.v2";
        public const int TUT_V = 3;   // U-77b: L1 lesson now teaches BLAST or double-tap
        public static SaveData D = new SaveData();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { D = new SaveData(); }

        public static void Load()
        {
            var s = PlayerPrefs.GetString(Key, "");
            SaveData d = null;
            if (!string.IsNullOrEmpty(s)) { try { d = JsonUtility.FromJson<SaveData>(s); } catch (Exception e) { Debug.LogWarning("save: unreadable, fresh start (" + e.Message + ")"); } }
            D = d ?? new SaveData();
            if (D.pick == null) D.pick = new PickHold();   // U-307(a)
            if (D.pick.keys == null) D.pick.keys = new List<string>();
            if (d != null && !s.Contains("\"tutv\"")) D.tutv = 0;   // saves from before tutv existed relearn the lessons
            if (D.cv == 6) { SlotKeys(D.best); SlotKeys(D.bp); D.cv = 7; }   // U-258: build 105 saves keep their scores
            else if (D.cv != 7) { D.best.Clear(); D.bp.Clear(); D.cv = 7; }
            if (D.tutv < TUT_V) { D.intro.RemoveAll(m => m.id == "t2l1" || m.id == "t2l2" || m.id == "blast"); D.tutv = TUT_V; }
            OfferTiming.Migrate(ref D.shop.offer, D.shop.starter, D.shop.starterT);
            DailyGift7.Migrate(ref D.shop.gift, D.shop.foDay);
            D.shop.sess++;
            Write();
        }

        // U-258: cv 6 keyed best/bp by 0-based level index in file-number order (the only order up to build 105): index i -> file
        // FileSlots[i]. Keys out of range (no such file any more) are dropped.
        static void SlotKeys(List<KV> l)
        {
            var files = LevelData.FileSlots; var r = new List<KV>();
            foreach (var e in l)
            {
                int i; if (!int.TryParse(e.k, out i) || i < 0 || i >= files.Length) continue;
                SaveData.Set(r, files[i].ToString(), Math.Max(SaveData.Get(r, files[i].ToString()), e.v));
            }
            l.Clear(); l.AddRange(r);
        }

        public static void Write() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(D)); PlayerPrefs.Save(); }

        // Settings: "Restart from Level 1" (keeps purchases)
        public static void Restart()
        {
            var keep = D.shop; bool mute = D.mute, music = D.music, vib = D.vib, rm = D.rm;
            Streak.Restart(ref keep.streak);
            D = new SaveData { shop = keep, mute = mute, music = music, vib = vib, rm = rm };
            Write();
        }
    }
}
