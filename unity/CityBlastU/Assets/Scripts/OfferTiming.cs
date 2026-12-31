// U-132: which offer shows when. Pure logic: the caller passes the player's state and the guarded time (GuardedClock.Read) in, shows
// what comes back and saves OfferState. What a pack costs and gives stays in Economy.cs (Iap). Wiring: unity/docs/offers-wiring.md.
// Ceilings: nothing is offered in L1-8, one card at most opens by itself per arrival on Home, one timed offer lives at a time,
// no pack opens by itself on the way out of a lost level, and nothing is offered (no clock starts) while the store can't sell.
// U-261: player groups N1-N7 and their ceilings (run/plan-3010/monet/report.md §3): see PackPopOk, Rescue, FreeRescue, OnSession.
using System;

namespace CityBlast
{
    public class TimedOfferDef { public string id; public int afterLevel, hours; }

    // every number of this file; may move into Economy.cs as it is
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class OfferConfig
    {
        public const int FromLevel = Economy.OfferFromLevel;            // first level with any offer (the first booster opens here too)
        public const int GiftOpensFromLevel = Economy.GiftOpensFromLevel;   // the daily gift opens by itself from here; its button works from the start
        public const int GapSec = Economy.OfferGapSec;            // between two packs that open by themselves
        public const int RvBoosterN = Economy.RvBoosterN;           // "▶ +1"
        // U-261 groups and ceilings (numbers in Economy.cs)
        public const int PacksPerDay = Economy.PacksPerDay;
        public const int PiggyInvite = Economy.PiggyInvite;
        public const int NewPayerQuietSec = Economy.NewPayerQuietSec;
        public const int BigPayerN = Economy.BigPayerN;
        public const float BigPayerUsd = Economy.BigPayerUsd;
        public const int BigPayerGapSec = Economy.BigPayerGapSec;
        public const int BackAfterDays = Economy.BackAfterDays, BackEveryDays = Economy.BackEveryDays;
        public const float NearLossPct = Economy.NearLossPct;
        public const int FreeRescueFromLevel = Economy.FreeRescueFromLevel;
        public const int LosePacksPerSession = Economy.LosePacksPerSession, LosePacksPerDay = Economy.LosePacksPerDay;
        public static readonly int[] RescueOffLevels = Economy.RescuePackOffLevels;
        // each one once in a player's life, in this order; the next waits until the one before is bought or has ended
        public static readonly TimedOfferDef[] Timed =
        {
            new TimedOfferDef { id = Iap.Starter.id,   afterLevel = Iap.Starter.fromLevel - 1,   hours = Iap.Starter.hours },
            new TimedOfferDef { id = Iap.Progress1.id, afterLevel = Iap.Progress1.fromLevel - 1, hours = Iap.Progress1.hours },
            new TimedOfferDef { id = Iap.Progress2.id, afterLevel = Iap.Progress2.fromLevel - 1, hours = Iap.Progress2.hours },
        };
        public static readonly string Piggy = Iap.Piggy.id;
        public static readonly string[] RescuePages = { Iap.RescuePack.id, Iap.RescueMega.id };   // Lose card, page 1 and 2

        // U-261: Win card > Next goes through Home after the first win of this level (Economy.NextViaHomeLevels)
        public static bool NextViaHome(int levelN) { return Array.IndexOf(Economy.NextViaHomeLevels, levelN) >= 0; }
    }

    // ends = 0: never started. popped = its card has opened by itself. done = bought or ended, for good
    [Serializable] public struct TimedOfferState { public long ends; public bool popped, done; }
    [Serializable] public struct OfferState
    {
        public TimedOfferState starter, progress1, progress2;
        public long lastPop;        // when a pack last opened by itself
        public int giftDay;         // day the daily gift last opened by itself
        public bool piggyPopped;    // this filling of the piggy bank has had its card
        // U-261 (all 0 / false in saves from before: nothing to migrate)
        public bool piggyAsked;     // this filling has had its PiggyInvite card
        public int firstDay, lastSeenDay;          // GameClock.Day of the first session / last session or Home arrival
        public int popSess, popDay, popsToday;     // packs that opened by themselves: session of the last one, count on popDay
        public int backDay, noSellSess;            // N7: day of the last return gift; the session it came in sells nothing
        public bool freeRescueUsed;                // N1: the one free rescue has been offered
        public int loseLv, nearN;                  // N3: level of the last loss, near losses in a row on it
        public int losePackSess, losePackSessN, losePackDay, losePackDayN;   // Lose card packs shown per session / day
    }

    public struct OfferCtx
    {
        public int beaten;          // Save.D.level: levels beaten
        public long now; public int day;      // GuardedClock.Read / Day
        public bool canSell;        // Store.CanSell
        public int boostersOpen;    // unlocked boosters
        public int piggy, piggyCap;
        public bool giftReady;      // DailyGift7.CanClaim
        public bool afterLoss;      // came Home from a level that was lost or left
        public int sess;            // Save.D.shop.sess (counted at every app start)
        public int livePays; public long lastPayT; public float paidUsd;   // real purchases (shop.txn "live:"), last one, $ in all
        public bool buying;         // Store.AnyWaiting: a purchase waits for approval
    }

    public enum OfferKind { None, Timed, Piggy, DailyGift }
    public struct OfferPick { public OfferKind kind; public string id; public long secsLeft; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class OfferTiming
    {
        static TimedOfferState Get(in OfferState s, int i) { return i == 0 ? s.starter : i == 1 ? s.progress1 : s.progress2; }
        static void Put(ref OfferState s, int i, TimedOfferState t) { if (i == 0) s.starter = t; else if (i == 1) s.progress1 = t; else s.progress2 = t; }

        // once, at load: the Starter clock and purchase of saves from before OfferState (shop.starterT / shop.starter)
        public static void Migrate(ref OfferState s, bool starterOwned, long starterT)
        {
            if (starterOwned) s.starter.done = true;
            if (s.starter.ends == 0 && starterT > 0) s.starter.ends = starterT;
        }

        // Store.Grant, whenever the purchase arrives (also approved after the offer has ended)
        public static void Bought(ref OfferState s, string id)
        {
            for (int i = 0; i < OfferConfig.Timed.Length; i++)
                if (OfferConfig.Timed[i].id == id) { var t = Get(s, i); t.done = true; Put(ref s, i, t); }
        }

        // the running timed offer (chip with its countdown on Home, Shop card). Never starts one. Ends the expired one for good.
        public static OfferPick Live(ref OfferState s, in OfferCtx c)
        {
            for (int i = 0; i < OfferConfig.Timed.Length; i++)
            {
                var t = Get(s, i);
                if (t.done || t.ends == 0) continue;
                if (c.now >= t.ends) { t.done = true; Put(ref s, i, t); continue; }
                long full = OfferConfig.Timed[i].hours * 3600L;
                if (t.ends - c.now > full) { t.ends = c.now + full; Put(ref s, i, t); }   // started while the clock was ahead
                if (!c.canSell || c.boostersOpen < 1) return default(OfferPick);
                return new OfferPick { kind = OfferKind.Timed, id = OfferConfig.Timed[i].id, secsLeft = t.ends - c.now };
            }
            return default(OfferPick);
        }

        // opening the Shop: the running timed offer, or the next one due starts its clock here
        public static OfferPick Open(ref OfferState s, in OfferCtx c)
        {
            var live = Live(ref s, c);
            if (live.kind != OfferKind.None || !Sellable(c)) return live;
            for (int i = 0; i < OfferConfig.Timed.Length; i++)
            {
                var d = OfferConfig.Timed[i]; var t = Get(s, i);
                if (t.done) continue;
                if (c.beaten < d.afterLevel) break;
                t.ends = c.now + d.hours * 3600L; Put(ref s, i, t);
                return Live(ref s, c);
            }
            return live;
        }

        static bool Sellable(in OfferCtx c) { return c.canSell && c.boostersOpen >= 1 && c.beaten + 1 >= OfferConfig.FromLevel; }

        // U-261 ceilings (monet report §3.3-3.4): 1 pack by itself per session, PacksPerDay per day, GapSec apart (BigPayerGapSec
        // for N6); none in the session of a return gift (N7) nor for NewPayerQuietSec after a first purchase (N5)
        static bool PackPopOk(ref OfferState s, in OfferCtx c)
        {
            if (s.popDay != c.day) { s.popDay = c.day; s.popsToday = 0; }
            if (c.buying) return false;
            if (c.sess != 0 && s.noSellSess == c.sess) return false;
            if (c.sess != 0 && s.popSess == c.sess) return false;
            if (s.popsToday >= OfferConfig.PacksPerDay) return false;
            long sincePay = c.now - c.lastPayT;
            if (c.livePays == 1 && sincePay < OfferConfig.NewPayerQuietSec && sincePay > -OfferConfig.NewPayerQuietSec) return false;
            long gap = BigPayer(c) ? OfferConfig.BigPayerGapSec : OfferConfig.GapSec;
            return s.lastPop == 0 || c.now - s.lastPop >= gap;
        }

        static void Popped(ref OfferState s, in OfferCtx c) { s.lastPop = c.now; s.popSess = c.sess; s.popDay = c.day; s.popsToday++; }

        public static bool BigPayer(in OfferCtx c) { return c.livePays >= OfferConfig.BigPayerN || c.paidUsd >= OfferConfig.BigPayerUsd; }

        // ONCE per arrival on Home (app start, or back from a level; not for the Home tab): the one card that opens by itself.
        // Packs go before the daily gift, which keeps its red dot: a player who only sees Home at app start would never meet them.
        public static OfferPick OnHome(ref OfferState s, in OfferCtx c)
        {
            if (c.piggy < c.piggyCap) s.piggyPopped = false;   // broken open: the next filling asks again
            if (c.piggy < OfferConfig.PiggyInvite) s.piggyAsked = false;
            if (s.lastPop > c.now) s.lastPop = 0;              // shown while the clock was ahead
            if (c.day > s.lastSeenDay) s.lastSeenDay = c.day;
            if (Sellable(c) && !c.afterLoss && PackPopOk(ref s, c))
            {
                var o = Open(ref s, c);
                for (int i = 0; i < OfferConfig.Timed.Length; i++)
                {
                    var t = Get(s, i);
                    if (o.id != OfferConfig.Timed[i].id || t.popped) continue;
                    t.popped = true; Put(ref s, i, t); Popped(ref s, c);
                    return o;
                }
                bool full = c.piggy >= c.piggyCap && !s.piggyPopped;
                bool invite = c.piggy >= OfferConfig.PiggyInvite && !s.piggyAsked;   // U-261: once at 3,000, not only when full
                if (o.kind == OfferKind.None && c.piggyCap > 0 && (full || invite))
                {
                    s.piggyAsked = true; if (full) s.piggyPopped = true;
                    Popped(ref s, c);
                    return new OfferPick { kind = OfferKind.Piggy, id = OfferConfig.Piggy };
                }
            }
            if (c.giftReady && c.beaten + 1 >= OfferConfig.GiftOpensFromLevel && s.giftDay != c.day)
            {
                s.giftDay = c.day;
                return new OfferPick { kind = OfferKind.DailyGift };
            }
            return default(OfferPick);
        }

        // Lose card: the packs under the offer to continue, every time the TNT runs out. None after a collateral loss (OOPS) or when
        // nothing is left to put TNT on. Both packs hold a booster, so none before the first one is unlocked.
        // U-261: only on a near loss (N3, pct >= NearLossPct), not on a level still being made fair (RescuePackOffLevels), at most
        // LosePacksPerSession / LosePacksPerDay cards with packs (counted here: call once per Lose card). From the second near loss
        // in a row on one level the bigger pack is the first page. canRescue = a rescue can still be taken in this try.
        public static string[] Rescue(ref OfferState s, int level, float pct, bool oops, bool canRescue, bool canSell, bool ballOpen, int sess, int day, int slot = 0)
        {
            if (level < OfferConfig.FromLevel || oops || !canRescue || !canSell || !ballOpen) return new string[0];
            if (pct < OfferConfig.NearLossPct || Array.IndexOf(OfferConfig.RescueOffLevels, slot > 0 ? slot : level) >= 0) return new string[0];   // U-258: the list names files (slot)
            if (sess != 0 && s.noSellSess == sess) return new string[0];   // N7: the session of a return gift sells nothing
            if (s.losePackSess != sess) { s.losePackSess = sess; s.losePackSessN = 0; }
            if (s.losePackDay != day) { s.losePackDay = day; s.losePackDayN = 0; }
            if (s.losePackSessN >= OfferConfig.LosePacksPerSession || s.losePackDayN >= OfferConfig.LosePacksPerDay) return new string[0];
            s.losePackSessN++; s.losePackDayN++;
            var p = OfferConfig.RescuePages;
            return s.loseLv == level && s.nearN >= 2 ? new[] { p[1], p[0] } : new[] { p[0], p[1] };
        }

        // U-261 N3: every loss, before Rescue / FreeRescue: near losses in a row on one level
        public static void NoteLoss(ref OfferState s, int level, float pct, bool oops)
        {
            if (s.loseLv != level) { s.loseLv = level; s.nearN = 0; }
            if (!oops && pct >= OfferConfig.NearLossPct) s.nearN++;
        }

        // U-261: a win ends the row of near losses on that level
        public static void NoteWin(ref OfferState s, int level) { if (s.loseLv == level) { s.loseLv = 0; s.nearN = 0; } }

        // U-261 N1: one free rescue in a player's life, at the first near loss from FreeRescueFromLevel. Spent when offered.
        public static bool FreeRescue(ref OfferState s, int level, float pct, bool oops, bool canRescue)
        {
            if (s.freeRescueUsed || oops || !canRescue || level < OfferConfig.FreeRescueFromLevel || pct < OfferConfig.NearLossPct) return false;
            s.freeRescueUsed = true;
            return true;
        }

        // U-261 N7: once per app start (App.Start, after GameClock.Read). true = away BackAfterDays+ days: give the return gift;
        // this session then sells nothing by itself. beaten = Save.D.level (no gift before the first level is beaten).
        public static bool OnSession(ref OfferState s, int day, int sess, int beaten)
        {
            if (s.firstDay == 0) s.firstDay = day;
            bool back = s.lastSeenDay > 0 && beaten >= 1 && day - s.lastSeenDay >= OfferConfig.BackAfterDays
                && (s.backDay == 0 || day - s.backDay >= OfferConfig.BackEveryDays);
            if (day > s.lastSeenDay) s.lastSeenDay = day;
            if (back) { s.backDay = day; s.noSellSess = sess; }
            return back;
        }

        // the "▶ +1" tag on a booster chip; usedThisTry = one was already taken in this try, whichever booster
        public static bool RvBooster(int level, bool unlocked, int stock, bool rvReady, bool usedThisTry)
        {
            return level >= OfferConfig.FromLevel && unlocked && stock <= 0 && rvReady && !usedThisTry;
        }

        // "+N" of the piggy bank on the win card: coins this first win added; 0 = no line (replay, early level, bank full)
        public static int PiggyLine(int level, bool isNew, int before, int after)
        {
            return isNew && level >= OfferConfig.FromLevel ? Math.Max(0, after - before) : 0;
        }
    }
}
