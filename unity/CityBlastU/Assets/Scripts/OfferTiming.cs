// U-132: which offer shows when. Pure logic: the caller passes the player's state and the guarded time (GuardedClock.Read) in, shows
// what comes back and saves OfferState. What a pack costs and gives stays in Economy.cs (Iap). Wiring: unity/docs/offers-wiring.md.
// Ceilings: nothing is offered in L1-8, one card at most opens by itself per arrival on Home, one timed offer lives at a time,
// no pack opens by itself on the way out of a lost level, and nothing is offered (no clock starts) while the store can't sell.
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

        // ONCE per arrival on Home (app start, or back from a level; not for the Home tab): the one card that opens by itself.
        // Packs go before the daily gift, which keeps its red dot: a player who only sees Home at app start would never meet them.
        public static OfferPick OnHome(ref OfferState s, in OfferCtx c)
        {
            if (c.piggy < c.piggyCap) s.piggyPopped = false;   // broken open: the next filling asks again
            if (s.lastPop > c.now) s.lastPop = 0;              // shown while the clock was ahead
            if (Sellable(c) && !c.afterLoss && (s.lastPop == 0 || c.now - s.lastPop >= OfferConfig.GapSec))
            {
                var o = Open(ref s, c);
                for (int i = 0; i < OfferConfig.Timed.Length; i++)
                {
                    var t = Get(s, i);
                    if (o.id != OfferConfig.Timed[i].id || t.popped) continue;
                    t.popped = true; Put(ref s, i, t); s.lastPop = c.now;
                    return o;
                }
                if (o.kind == OfferKind.None && c.piggyCap > 0 && c.piggy >= c.piggyCap && !s.piggyPopped)
                {
                    s.piggyPopped = true; s.lastPop = c.now;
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
        public static string[] Rescue(int level, bool oops, bool placeable, bool canSell, bool ballOpen)
        {
            return level >= OfferConfig.FromLevel && !oops && placeable && canSell && ballOpen ? OfferConfig.RescuePages : new string[0];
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
