// U-319 (Khai 01/01/2027 14:0x, "thêm đi"): lives. 5 lives, one back every 30 minutes of real time (the app closed included),
// from L20 on. Pure logic like Streak.cs: no Unity calls, no Save access, no DateTime.Now; the caller passes the time
// (GameClock.Now) and saves the state. State: SaveData.lives ("Restart from Level 1" starts full again; a save without it reads
// as zeros = full, nothing owed).
// A try costs its life once it is spent (its first BLAST / Ball swing / Sky Strike: Game.TrySpent -> Spend) and then left without
// a win (App.SettleTry: the Lose card's buttons, Pause > Restart / Home, or the next app start when the app closed on it). Play On
// keeps the same try open, so a Play On that wins costs nothing, and a try never costs more than one life. A Play with no life
// left for it opens the More Lives card (App.Gate, Overlays.MoreLives). The look (Home pill, the card, the broken heart) is U-320.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace CityBlast
{
    // every number of lives. U-218 (remote config) sets them with Apply; Reset puts the build's values back
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class LivesConfig
    {
        public const bool OnDefault = true;
        public const int MaxDefault = 5, RegenMinDefault = 30, FromLevelDefault = 20, RefillCoinsDefault = 900;
        public static bool On = OnDefault;                    // off: no lives anywhere (nothing shown, nothing taken, Play never asks)
        public static int Max = MaxDefault;                   // lives when full
        public static int RegenSec = RegenMinDefault * 60;    // real seconds for one life to come back
        public static int FromLevel = FromLevelDefault;       // 1-based: lives count once the player has reached this level
        public static int RefillCoins = RefillCoinsDefault;   // More Lives > Refill: full again for this many coins

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            On = OnDefault; Max = MaxDefault; RegenSec = RegenMinDefault * 60; FromLevel = FromLevelDefault; RefillCoins = RefillCoinsDefault;
        }

        // U-218: the remote config keys; a key missing or out of range keeps what is set. lives_on (bool), lives_max (1-10),
        // lives_regen_min (1-1440), lives_from_level (1+), lives_refill_coins (1+)
        public static void Apply(IDictionary<string, object> d)
        {
            if (d == null) return;
            object v; int n;
            if (d.TryGetValue("lives_on", out v) && v is bool) On = (bool)v;
            if (Int(d, "lives_max", out n) && n >= 1 && n <= 10) Max = n;
            if (Int(d, "lives_regen_min", out n) && n >= 1 && n <= 1440) RegenSec = n * 60;
            if (Int(d, "lives_from_level", out n) && n >= 1) FromLevel = n;
            if (Int(d, "lives_refill_coins", out n) && n >= 1) RefillCoins = n;
        }

        // a whole number as MiniJson (long, double) or anything else gives it
        static bool Int(IDictionary<string, object> d, string k, out int n)
        {
            n = 0; object v;
            if (!d.TryGetValue(k, out v) || v == null) return false;
            if (v is int) { n = (int)v; return true; }
            if (v is long) { long l = (long)v; if (l < int.MinValue || l > int.MaxValue) return false; n = (int)l; return true; }
            if (v is double) { double x = (double)v; if (double.IsNaN(x) || x < int.MinValue || x > int.MaxValue || x != Math.Floor(x)) return false; n = (int)x; return true; }
            var s = v as string;
            return s != null && int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out n);
        }
    }

    // lost = lives missing (0 = full); next = GameClock time the next one comes back (0 = no clock running, full);
    // owe = level number (1-based) of a try spent and not won yet: its life goes when it is left (0 = none); at = GameClock time
    // it was spent (its first BLAST): a life taken later (the Lose card left, the next app start) comes back counted from then
    [Serializable] public struct LivesState { public int lost, owe; public long next, at; }

    public static class Lives
    {
        public static int Max { get { return Math.Max(1, LivesConfig.Max); } }   // lives when full
        static long Per { get { return Math.Max(60, LivesConfig.RegenSec); } }

        // lives count (shown, taken, asked for) once the player has reached FromLevel; beaten = Save.D.level (levels won so far).
        // Old levels played again after that count too.
        public static bool Active(int beaten) { return LivesConfig.On && beaten + 1 >= LivesConfig.FromLevel; }

        // brings the state up to now: a life back every Per seconds, never past Max, the clock stops when full. A clock set back
        // (next further than one Per away) waits one Per from now, never longer and never below zero; set forward, it only fills
        // up to Max.
        public static void Tick(ref LivesState s, long now)
        {
            int max = Max; long per = Per;
            if (s.lost < 0) s.lost = 0;
            if (s.lost > max) s.lost = max;   // Max lowered (remote config)
            if (s.lost == 0) { s.next = 0; return; }
            if (s.next <= 0 || s.next - now > per) s.next = now + per;
            if (now < s.next) return;
            long n = (now - s.next) / per + 1;   // lives due at next, next + per, ... up to now
            if (n >= s.lost) { s.lost = 0; s.next = 0; return; }
            s.lost -= (int)n; s.next += n * per;
        }

        // lives now (the open try's life not taken yet)
        public static int Count(ref LivesState s, long now) { Tick(ref s, now); return Max - s.lost; }
        // lives left once the try now open is settled (worked out on a copy): what a new try may spend
        public static int Left(ref LivesState s, long now)
        {
            Tick(ref s, now);
            if (s.owe == 0) return Max - s.lost;
            var c = s; Settle(ref c, now); return Count(ref c, now);
        }
        // a new try needs a life and none is left: Play opens More Lives
        public static bool Blocks(ref LivesState s, int beaten, long now) { return Active(beaten) && Left(ref s, now) <= 0; }
        // seconds to the next life once the try now open is settled; 0 = full
        public static long SecsToNext(ref LivesState s, long now)
        {
            Tick(ref s, now);
            if (s.owe != 0) { var c = s; Settle(ref c, now); return SecsToNext(ref c, now); }
            return s.lost > 0 ? Math.Max(1L, s.next - now) : 0L;
        }

        // Game.TrySpent on a level where lives count (lv 1-based, now = GameClock.Now). true = save now. A second call of the same
        // try (a Play On and its next BLAST) changes nothing
        public static bool Spend(ref LivesState s, int lv, long now)
        {
            if (s.owe != 0) return false;
            s.owe = lv > 0 ? lv : 1; s.at = now;
            return true;
        }

        // the try is won: it costs nothing. true = save now
        public static bool Won(ref LivesState s) { if (s.owe == 0) return false; s.owe = 0; s.at = 0; return true; }

        // the try is left without a win (or the app starts again after closing on it): its life goes, gone since the try was spent
        // (a clock started by it runs from then: an app closed 3 h after its BLAST finds that life back). Returns the level number
        // it was spent on, 0 = nothing was owed (nothing changes)
        public static int Settle(ref LivesState s, long now)
        {
            int lv = s.owe; if (lv == 0) return 0;
            long from = s.at > 0 && s.at <= now ? s.at : now;   // no time (an old save) or one ahead of the clock: now
            s.owe = 0; s.at = 0;
            Tick(ref s, now);
            if (s.lost < Max) { if (s.lost == 0) s.next = from + Per; s.lost++; }
            Tick(ref s, now);
            return lv;
        }

        // More Lives > Refill: full now. The caller settles the open try first (App.SettleTry sends its event); an owed life
        // left here would be taken from the full stock later, so it is dropped
        public static void Refill(ref LivesState s) { s.owe = 0; s.at = 0; s.lost = 0; s.next = 0; }

        // More Lives > Free +1 (a rewarded ad): one more life now, after the open try's life is taken (the clock goes on)
        public static void AddOne(ref LivesState s, long now)
        {
            Settle(ref s, now);
            Tick(ref s, now);
            if (s.lost == 0) return;
            s.lost--;
            if (s.lost == 0) s.next = 0;
        }

        // "28:24" (the Home pill, the More Lives card); "1:02:03" from an hour
        public static string Clock(long secs)
        {
            if (secs < 0) secs = 0;
            long h = secs / 3600, m = secs % 3600 / 60, sec = secs % 60;
            return h > 0 ? string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", h, m, sec)
                         : string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", m, sec);
        }
    }
}
