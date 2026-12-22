// U-133: the 7-step daily gift, and the clock every timed reward and offer reads (GuardedClock). Pure logic: no Unity calls,
// no Save access, no DateTime.Now; the caller passes time and state in and saves the state it gets back. Wiring:
// unity/docs/offers-wiring.md. State lives in ShopState (kept by "Restart from Level 1"), all zero = never used.
using System;
using System.Collections.Generic;

namespace CityBlast
{
    // every number of this file; may move into Economy.cs as it is
    public static class DailyGiftConfig
    {
        // coins of day 1..7; day 7 pays a booster instead. U-146(4) (Khai 22/12): day 1 100 (was 40: days 1-6 paid 400, under half
        // one Play On of 900) and day 3 adds 1 booster to its coins: 460 + two boosters of about 300 a week
        public static readonly int[] Coins = { 100, 50, 60, 70, 80, 100, 0 };
        public const int LastDayBoosterN = 1;
        public const int MidBoosterDay = 3, MidBoosterN = 1;   // day 3: coins AND a booster (none unlocked yet: coins only)
        public const int NoBoosterCoins = 300;   // day 7 before any booster is unlocked
        public const int MaxLockDays = 7;        // a clock that was years ahead when a gift was claimed never locks gifts for longer
        public const int ClockTolSec = 60;       // wall clock and boot clock may drift this much between two readings
    }

    // what a daily gift or a streak chest pays. The caller adds it to the save in the SAME Save.Write as the new state.
    public struct Gift
    {
        public int step;                 // day 1..7, or the chest's win count (3 / 5 / 7); 0 = nothing
        public int coins, boosterN;
        public string booster;           // Boosters key, or null
        public bool Any { get { return step > 0; } }
    }

    // [Serializable] state, JsonUtility: a save without these fields reads as zeros
    [Serializable] public struct ClockState { public long floor, loan, wall, boot; }
    [Serializable] public struct DailyState { public int claims, lastDay; }

    // Time that a changed device clock can't push forward. wall = device UTC, boot = seconds since the phone started, sleep
    // included (0 = unknown). While the phone stays on, only the boot clock counts. Across a restart the wall clock is all there is:
    // its jump is taken as a loan (floor + loan), which is handed back when the wall clock is set back later.
    public static class GuardedClock
    {
        public static long Read(ref ClockState s, long wall, long boot)
        {
            if (boot < 0) boot = 0;
            if (s.wall == 0) { s.floor = wall; s.loan = 0; }
            else
            {
                long ew = wall - s.wall;
                if (boot > 0 && s.boot > 0 && boot >= s.boot)
                {
                    long eb = boot - s.boot;
                    s.floor += ew >= 0 && Math.Abs(ew - eb) <= DailyGiftConfig.ClockTolSec ? ew : eb;
                }
                else
                {   // restarted (at least `boot` seconds are certain), or no boot clock (nothing is)
                    long sure = s.boot > 0 ? boot : 0;
                    s.floor += sure;
                    s.loan += Math.Max(0, ew - sure);
                }
            }
            s.wall = wall; s.boot = boot;
            return Math.Min(Math.Max(wall, s.floor), s.floor + s.loan);
        }

        // the player's calendar day of a time from Read; tzSec = local time minus UTC
        public static int Day(long now, int tzSec)
        {
            long t = now + tzSec;
            return (int)(t >= 0 ? t / 86400 : (t - 86399) / 86400);
        }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class DailyGift7
    {
        // once, at load. Old saves only have foDay ("yyyy-MM-dd" of the last claim): today's old claim still counts as today's
        public static void Migrate(ref DailyState s, string foDay)
        {
            DateTime d;
            if (s.lastDay == 0 && !string.IsNullOrEmpty(foDay) && DateTime.TryParseExact(foDay, "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d))
                s.lastDay = (int)(d - new DateTime(1970, 1, 1)).TotalDays;
        }

        public static int NextStep(in DailyState s) { return Math.Max(0, s.claims) % DailyGiftConfig.Coins.Length + 1; }   // 1..7
        // a missed day keeps the place on the ladder: the next claim is simply the next step
        public static bool CanClaim(ref DailyState s, int day)
        {
            if (s.lastDay > day + DailyGiftConfig.MaxLockDays) s.lastDay = day + DailyGiftConfig.MaxLockDays;   // claimed while the clock was far ahead
            return day > s.lastDay;
        }

        // the gift of this step without claiming it (for the 7 cells of the card)
        public static Gift Preview(int step, string booster)
        {
            var g = new Gift { step = step, coins = DailyGiftConfig.Coins[step - 1] };
            if (step == DailyGiftConfig.MidBoosterDay && booster != null) { g.booster = booster; g.boosterN = DailyGiftConfig.MidBoosterN; }
            if (step < DailyGiftConfig.Coins.Length) return g;
            if (booster == null) g.coins += DailyGiftConfig.NoBoosterCoins;
            else { g.booster = booster; g.boosterN = DailyGiftConfig.LastDayBoosterN; }
            return g;
        }

        // one claim a day; the second call of a day returns nothing. booster = PickBooster(...)
        public static Gift Claim(ref DailyState s, int day, string booster)
        {
            if (!CanClaim(ref s, day)) return default(Gift);
            var g = Preview(NextStep(s), booster);
            s.claims = NextStep(s) == DailyGiftConfig.Coins.Length ? 0 : NextStep(s);
            s.lastDay = day;
            return g;
        }

        // unlocked boosters (key, stock) in Boosters.All order: the one the player has least of; null = none unlocked
        public static string PickBooster(IList<KeyValuePair<string, int>> unlocked)
        {
            string best = null; int n = int.MaxValue;
            foreach (var b in unlocked) if (b.Value < n) { best = b.Key; n = b.Value; }
            return best;
        }
    }
}
