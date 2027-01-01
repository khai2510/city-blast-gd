// U-133: first-try win streak with chests at 3 / 5 / 7. Pure logic, like DailyGift7.cs. Only new levels count (replays of beaten
// levels neither add nor break). An attempt is spent by its first blast or booster and stays open until it is won, so closing the
// app on the Lose card doesn't save a streak; paying to continue does. Levels are 1-based, days come from GuardedClock.Day.
using System;

namespace CityBlast
{
    // every number of this file; may move into Economy.cs as it is
    public static class StreakConfig
    {
        public const int FromLevel = 6;                          // L1-5 stay as they are
        public static readonly int[] ChestAt = { 3, 5, 7 };
        public static readonly int[] ChestCoins = { 40, 60, 100 };   // 200 a set; with the daily gift's 700: about 900 a week
        public const int SetDays = 7;                            // a new set of chests at most every 7 days
        public const int ShowFrom = 2;                           // chip and Lose line from a 2-win streak
    }

    // count = streak shown; step = 0..7 progress on the chest row; mask = chests already paid in this set; setDay = day the set's
    // first chest was paid; tried = level with an attempt not won yet; failed = level that can no longer be a first-try win
    [Serializable] public struct StreakState { public int count, step, mask, setDay, tried, failed; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class Streak
    {
        static int Last { get { return StreakConfig.ChestAt[StreakConfig.ChestAt.Length - 1]; } }
        static bool Counts(int level, bool isNew) { return isNew && level >= StreakConfig.FromLevel; }
        static void Break(ref StreakState s, int level) { s.count = 0; s.step = 0; s.failed = level; }

        // isNew = the level was not beaten before (levelIdx >= Save.D.level, read BEFORE a win raises it)
        // a level starts (first try, retry, restart, next app start)
        public static void Begin(ref StreakState s, int level, bool isNew)
        {
            if (Counts(level, isNew) && s.tried == level) Break(ref s, level);
        }

        // the attempt is spent: first BLAST or booster of a level (calling it at every wave is harmless). True = save now
        public static bool Used(ref StreakState s, int level, bool isNew)
        {
            if (!Counts(level, isNew) || s.tried == level) return false;
            s.tried = level;
            return true;
        }

        // the player turned the offer to continue down (Try again / Home): only makes the chip drop at once, Begin would do it anyway
        public static void GiveUp(ref StreakState s, int level, bool isNew)
        {
            if (Counts(level, isNew) && s.tried == level) Break(ref s, level);
        }

        // U-300(3): the app starts (no level is open, and a level never resumes): an attempt of the next new level that was spent
        // and not won breaks now rather than at that level's next start (Begin), so Home shows the streak there really is.
        // next = Save.D.level + 1. True = save now.
        public static bool Leave(ref StreakState s, int next)
        {
            if (!Counts(next, true) || s.tried != next) return false;
            Break(ref s, next);
            return true;
        }

        // returns the chest this win opens, or nothing. A second call for the same win pays nothing.
        public static Gift Win(ref StreakState s, int level, bool isNew, int day)
        {
            if (!Counts(level, isNew) || s.tried != level) return default(Gift);
            bool first = s.failed != level;
            s.tried = 0; s.failed = 0;
            if (!first) return default(Gift);
            s.count++;
            if (s.setDay > day) s.setDay = day;   // paid while the clock was ahead
            // a set never restarts in the middle of a run: only from the bottom of the row or after its last chest
            if (s.mask != 0 && (s.step == 0 || s.step >= Last) && day - s.setDay >= StreakConfig.SetDays) { s.mask = 0; s.step = 0; }
            if (s.step >= Last) return default(Gift);   // set done, the next one is not due yet; the count goes on
            s.step++;
            int i = Array.IndexOf(StreakConfig.ChestAt, s.step);
            if (i < 0 || (s.mask & (1 << i)) != 0) return default(Gift);
            if (s.mask == 0) s.setDay = day;
            s.mask |= 1 << i;
            return new Gift { step = StreakConfig.ChestAt[i], coins = StreakConfig.ChestCoins[i] };
        }

        // "Restart from Level 1": the streak goes, the paid chests stay paid
        public static void Restart(ref StreakState s) { s.count = s.step = s.tried = s.failed = 0; }

        // chip on the HUD and the Play button: 0 = hide it
        public static int Shown(in StreakState s) { return s.count >= StreakConfig.ShowFrom ? s.count : 0; }
        // next chest this run can still open (3 / 5 / 7), 0 = none left in this set
        public static int NextChest(in StreakState s)
        {
            for (int i = 0; i < StreakConfig.ChestAt.Length; i++)
                if (StreakConfig.ChestAt[i] > s.step && (s.mask & (1 << i)) == 0) return StreakConfig.ChestAt[i];
            return 0;
        }
        // U-325(2): leaving this level now (Pause > Home / Restart) ends the streak shown: the try is spent (tried) and not won, and
        // the streak is one the chip shows. Only tells; GiveUp / Begin still do the breaking.
        public static bool LostByLeaving(StreakState s, int level, bool isNew)
        {
            return Counts(level, isNew) && s.tried == level && s.failed != level && Shown(s) > 0;
        }

        // Lose card, while continuing is still possible; null = no line
        public static string LoseLine(in StreakState s, int level, bool isNew)
        {
            if (!Counts(level, isNew) || s.failed == level || Shown(s) == 0) return null;
            return "Continue to keep your " + s.count + "-win streak!";
        }
    }
}
