// Tables of the meta game, as the web store build has them (src/main/shop.js, tap2.js, boosters2, intro.js; numbers in
// unity/PORT-NOTES.md). Level numbers are the BUILD's play order (LV7O remap), 1-based.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public static class Config
    {
        public const float PASS = 0.85f;
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Economy
    {
        // U-82 (Khai 18/12 21:0x/21:1x, numbers from reports/research-20261218-u80.md §5): hybrid casual, no permanent
        // upgrades. The Upgrades tree (Blast Power, Starting TNT, Coin Bonus, Booster Pocket, Slow-mo) is gone: nothing
        // reads Save.D.upg any more (kept in SaveData only so old saves still load). Coins buy boosters and rescue TNT.
        public const float SlowDur = 0.8f;   // TIMBER slow-mo (was 0.8 + 0.1 x Slow-mo level)

        // =================================================================== U-137: SINGLE MONETIZATION & ECONOMY CONFIG TABLE
        // Every coin earn/spend rate, booster price, bundle tier, piggy threshold, and offer cadence lives here so post-test tuning
        // is a one-file edit. OfferConfig (OfferTiming.cs) and Screens.cs read these constants directly.
        public const int WinCoinsNormal = 20, WinCoinsHard = 50, WinCoinsBoss = 100;
        public static int WinCoins(LevelInfo li) { return li.boss ? WinCoinsBoss : li.hard ? WinCoinsHard : WinCoinsNormal; }

        public const int ChestCoins = 100;   // level chest, every 5 new levels (U-146: the 2x ad doubles it too on the win it opens)
        public const int ChestEvery = 5;
        // U-125b: chest level before and after a win. beaten = levels beaten BEFORE this win. First win of a new level: one step,
        // ChestEvery = the chest opens (Home then shows 0). Replay: no step (U-15), from == to.
        public static void ChestStep(int beaten, int levelIdx, out int from, out int to)
        {
            bool first = levelIdx >= beaten;
            from = (first ? levelIdx : beaten) % ChestEvery;
            to = first ? from + 1 : from;
        }

        // Piggy Bank passive savings (+150 per new level cleared, breakable 1,500..5,000)
        public const int PiggyPerLevel = 150, PiggyMin = 1500, PiggyCap = 5000;

        // Rescue (Lose card, once per try): 900 coins, +3 TNT from L3 (buildings on the ground, 15+ TNT), +1 TNT at L1-2
        public const int RescueCost = 900;
        // U-307(c) (Khai 01/01/2027, F013): a loss under this share (a deep loss: 17 % on L14 was asked for 900 coins) gets no
        // Continue? card at all (no Play On 900, no free +3 TNT ad, no rescue pack): straight to Try Again. Read on the percent the
        // card shows (UI.PctInt, floored): "49%" is not asked, "50%" is.
        public const int RescueMinPct = 50;
        public static int RescueTnt(int levelN) { return levelN >= 3 ? 3 : 1; }
        public const int PreTnt = 3;   // U-263: the +3 TNT pre-level booster (Boosters.Tnt3) adds this many at the level start
        // U-319: lives (5, one back per 30 min, from L20, Refill 900 coins, on/off) are in LivesConfig (Lives.cs), settable from
        // remote config (U-218: LivesConfig.Apply)

        // U-137: Booster Bundle (+2 of each unlocked booster) scales with 1 / 2 / 3 unlocked boosters so it always beats single packs
        // (1 booster: 2 Ball = 500 vs ~600 retail; 2 boosters: 950 vs ~1,100; 3 boosters: 1,450 vs ~1,700)
        public const int BundleN = 2;
        public static readonly int[] BundleCosts = { 0, 500, 950, 1450 };
        public static int BundlePrice(int unlockedCount) { return BundleCosts[Mathf.Clamp(unlockedCount, 0, BundleCosts.Length - 1)]; }

        // Offer cadence & ad gates (single source of truth read by OfferConfig, Iap & MockAds)
        public const int OfferFromLevel = 9;
        public const int GiftOpensFromLevel = 6;
        public const int OfferGapSec = 3600;
        public const int RvBoosterN = 1;
        public const int RvFromLevel = 5;
        public const int InterstitialFromLevel = 15;
        public const float AdSessionGraceSec = 120f;
        public const float AdInterstitialCooldownSec = 90f;
        public const float AdPostRewardedCooldownSec = 60f;
        public const int AdWinsBetweenInterstitials = 2;
        public const int StarterAfterLevel = 9;
        public const int Progress1AfterLevel = 20;
        public const int Progress2AfterLevel = 30;
        public const int TimedOfferHours = 48;
        // U-261 (PLAN-1.1 Bán hàng, Khai 30/12 QĐ 7): Win card > Next goes through Home on the FIRST win of these levels
        public static readonly int[] NextViaHomeLevels = { 10, 20, 30 };
        // U-261 player groups and ceilings (run/plan-3010/monet/report.md §3.2-3.4; starting guesses, same price for everyone)
        public const int PacksPerDay = 2;                         // packs that open by themselves on Home; 1 per session (OfferTiming)
        public const int PiggyInvite = 3000;                      // the piggy bank asks once here (and again when full, as before)
        public const int NewPayerQuietSec = 72 * 3600;            // N5: no pack opens by itself 72 h after the first purchase
        public const int BigPayerN = 3; public const float BigPayerUsd = 20f;   // N6: 3+ purchases or $20+ in all
        public const int BigPayerGapSec = 3 * 24 * 3600;          // N6: one pack by itself per 3 days
        public const int BackAfterDays = 3, BackEveryDays = 14;   // N7: away 3+ days -> return gift, at most once per 14 days
        public const int BackGiftCoins = 200, BackGiftBoosters = 1;   // + 1 of the first unlocked booster
        public const float NearLossPct = 0.70f;                   // N3: a near loss; no rescue pack under it
        public const int LosePacksPerSession = 2, LosePacksPerDay = 4;   // Lose card shows its packs this often, then only coins / ad
        // PLAN-1.1: rescue packs off on levels not yet measured to be fair (L32, L33, L35, L36); a level comes off when it PASSes
        public static readonly int[] RescuePackOffLevels = { 32, 33, 35, 36 };

        // U-137: economy & offer funnel analytics helpers (view/buy rate per pack, coin earn/spend per level)
        public static void TrackCoins(int delta, string source, int level = 0)
        {
            if (delta == 0 || Services.Analytics == null) return;
            Services.Analytics.Event("coin_delta", new Dictionary<string, object>
            {
                { "delta", delta }, { "source", source }, { "balance", Save.D.coins }, { "level", level > 0 ? level : Save.D.level + 1 }
            });
        }
        public static void TrackOfferView(string id, string placement, int level = 0)
        {
            if (Services.Analytics == null) return;
            Services.Analytics.Event("offer_view", new Dictionary<string, object>
            {
                { "id", id }, { "placement", placement }, { "level", level > 0 ? level : Save.D.level + 1 }, { "coins", Save.D.coins }
            });
        }
    }

    // U-82: in-app products, config only (IAP_READY stays false until M4; nothing sells these yet)
    public class IapDef { public string id, name; public float usd; public int coins, tnt, ball, boosterEach, fromLevel, hours; public bool noAds; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Iap
    {
        public static readonly IapDef[] Coins =
        {
            new IapDef { id = "coins_1", name = "Mini Coin Pack",   usd = 1.99f,  coins = 1000 },
            new IapDef { id = "coins_2", name = "Small Coin Pack",  usd = 4.99f,  coins = 2800 },
            new IapDef { id = "coins_3", name = "Medium Coin Pack", usd = 9.99f,  coins = 6200 },
            new IapDef { id = "coins_4", name = "Big Coin Pack",    usd = 19.99f, coins = 14000 },
            // U-198 (Khai 22/12 B1, top 3 tiers like Competitor A): $29.99 / $54.99 / $99.99, coins per $ keep rising 700 -> 800 -> 873 -> 1000.
            // $49.99 (40,000) dropped: one step below $54.99. Kept sorted by price: Overlays picks the first pack covering a shortfall, Shop badges the last
            new IapDef { id = "coins_5", name = "Super Coin Pack",  usd = 29.99f, coins = 24000 },
            new IapDef { id = "coins_6", name = "Giant Coin Pack",  usd = 54.99f, coins = 48000 },
            new IapDef { id = "coins_7", name = "Mega Coin Pack",   usd = 99.99f, coins = 100000 },
        };
        // Starter: after L9 (from L10), 48 h; 1,500 coins + 2 of each unlocked booster
        public static readonly IapDef Starter = new IapDef { id = "starter", name = "Starter Pack", usd = 2.99f, coins = 1500, boosterEach = 2, fromLevel = Economy.StarterAfterLevel + 1, hours = Economy.TimedOfferHours };
        // Legacy Fail Offer kept in All so any pending old transaction still delivers
        public static readonly IapDef FailOffer = new IapDef { id = "fail_offer", name = "Rescue Pack", usd = 4.99f, coins = 1500, tnt = 3, ball = 1 };
        // U-132: Lose 2-page rescue offers + Post-Boss Progress Offers (48 h each, once per lifetime)
        public static readonly IapDef RescuePack = new IapDef { id = "rescue_pack", name = "Rescue Pack", usd = 3.99f, coins = 1000, tnt = 3, ball = 1 };
        // U-173(1) Khai 22/12: +1,500 coins; it paid less than the $3.99 Rescue Pack in Shop value (600-1,700 coins vs 1,300)
        public static readonly IapDef RescueMega = new IapDef { id = "rescue_mega", name = "Rescue Mega", usd = 5.99f, coins = 1500, tnt = 3, boosterEach = 2 };
        public static readonly IapDef Progress1 = new IapDef { id = "progress_1", name = "Builder Offer", usd = 1.99f, coins = 1200, boosterEach = 1, fromLevel = Economy.Progress1AfterLevel + 1, hours = Economy.TimedOfferHours };
        public static readonly IapDef Progress2 = new IapDef { id = "progress_2", name = "Master Offer", usd = 2.99f, coins = 1800, boosterEach = 2, fromLevel = Economy.Progress2AfterLevel + 1, hours = Economy.TimedOfferHours };
        public static readonly IapDef NoAds = new IapDef { id = "no_ads", name = "Remove Ads", usd = 7.99f, noAds = true };
        // U-129a: moved here from the Shop screen, numbers unchanged. Piggy: pays what is saved (Screens.SyncPiggyBank)
        public static readonly IapDef Piggy = new IapDef { id = "piggy_bank", name = "Piggy Bank", usd = 2.99f };   // U-146(3) Khai 22/12: $1.99 gave 1,500+ coins, the $1.99 coin pack 1,000
        // U-137: Demolition $4.99 boosted 1,200 -> 2,500 coins; Mega $7.99 boosted 2,500 -> 4,500 coins so bundles beat raw coin packs
        public static readonly IapDef BundleSmall = new IapDef { id = "bundle_small", name = "Demolition Pack", usd = 4.99f, coins = 2500, boosterEach = 2 };
        public static readonly IapDef BundleMega = new IapDef { id = "bundle_mega", name = "Mega Pack", usd = 7.99f, coins = 4500, boosterEach = 3 };

        public static readonly List<IapDef> All = new List<IapDef>(Coins) { Starter, FailOffer, RescuePack, RescueMega, Progress1, Progress2, NoAds, Piggy, BundleSmall, BundleMega };
        public static IapDef Get(string id) { return All.Find(d => d.id == id); }

        // U-173(1): what a pack pays besides its TNT, item by item as Store.Grant gives it: "+1,500 Coins + 2 Ball + 2 Net"
        // (only boosters already unlocked, so never a locked one); "" when it pays nothing else
        // maxLen > 0: a line longer than that, with the same count of every unlocked booster, says "+2 each Booster" instead
        // (all three boosters, L31+, wrapped mid-item on the Lose card banner: "+ 2 Ball + 2 / Net + 2 Strike")
        public static string ItemsLine(IapDef d, int maxLen = 0)
        {
            var sb = new System.Text.StringBuilder();
            if (d.coins > 0) sb.Append("+").Append(d.coins.ToString("N0")).Append(" Coins");
            int kinds = 0; bool same = true; int n0 = -1;
            foreach (var b in Boosters.All)
            {
                if (!Boosters.Unlocked(b.key)) continue;
                int n = d.boosterEach + (b.key == "wreck" ? d.ball : 0);
                if (n <= 0) continue;
                kinds++; if (n0 >= 0 && n != n0) same = false; n0 = n;
                sb.Append(sb.Length > 0 ? " + " : "+").Append(n).Append(" ").Append(b.shortName);
            }
            if (maxLen > 0 && sb.Length > maxLen && kinds > 1 && same)
                return (d.coins > 0 ? "+" + d.coins.ToString("N0") + " Coins + " : "+") + n0 + " each Booster";
            return sb.ToString();
        }
    }

    public class LevelInfo { public int slot; public string name, tier; public bool hard, boss; }   // tier: the JSON's ("R" = rest, U-343)

    public class BoosterDef { public string key, name, shortName, line, icon, art; public int unlockAt, packN, packCost; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Boosters
    {
        // build play order: the card + forced first use come at L9 / L19 / L31 (won after L8 / L18 / L30)
        public static readonly BoosterDef[] All =
        {
            new BoosterDef { key = "wreck", name = "Wrecking Ball", shortName = "Ball",   line = "Smash a whole chunk.",   icon = "ic-ball", art = "art-wreck", unlockAt = 9,  packN = 3, packCost = 900 },
            new BoosterDef { key = "net",   name = "Safety Net",    shortName = "Net",    line = "Catches flying rubble.", icon = "ic-net",  art = "art-net",   unlockAt = 19, packN = 3, packCost = 750 },
            new BoosterDef { key = "sky",   name = "Sky Strike",    shortName = "Strike", line = "Drop it from the sky.",  icon = "ic-sky",  art = "art-sky",   unlockAt = 31, packN = 3, packCost = 900 },
        };
        // U-263 (PLAN-1.1, opens at 12): +3 TNT, the one pre-level booster. Picked on the Hard / Boss pick card, it adds
        // Economy.PreTnt to the level's TNT at the start. NOT in All (no HUD chip, Shop, packs, gifts, Daily Gift); same save
        // keys (bst / bseen). No retail price yet (Khai): out of stock only says so, nothing to buy.
        public static readonly BoosterDef Tnt3 = new BoosterDef { key = "tnt3", name = "+3 TNT", shortName = "+3 TNT", line = "Start the level with 3 more TNT.", icon = "ic-tnt3", art = "art-tnt3", unlockAt = 12, packN = 0, packCost = 0 };
        // the pick card's tiles, left to right: the pre-level booster first, then the in-level ones
        public static readonly BoosterDef[] Pick = MakePick();
        static BoosterDef[] MakePick()
        {
            var r = new BoosterDef[All.Length + 1];
            r[0] = Tnt3;
            for (int i = 0; i < All.Length; i++) r[i + 1] = All[i];
            return r;
        }
        public const int INTRO_FREE = 2;
        public static BoosterDef Get(string k) { foreach (var b in Pick) if (b.key == k) return b; return null; }
        public static bool Unlocked(string k) { return SaveData.Get(Save.D.bseen, k) != 0; }
        public static int Stock(string k) { return SaveData.Get(Save.D.bst, k); }
        public static void Add(string k, int n) { SaveData.Set(Save.D.bst, k, Mathf.Max(0, Stock(k) + n)); Save.Write(); }

        // U-307(a) (Khai 01/01/2027): a booster paid on the pre-level pick card stays held in the save (Save.D.pick) until the try
        // is spent: the first BLAST, Ball swing or Sky Strike (Game.TrySpent). Leaving the level before that (Pause > Home or
        // Restart, Android Back > Pause, the app closed) puts it back in stock, once. Each key goes into the hold before the Add
        // that takes it from stock and out of the hold before the Add that gives it back (Add writes the save), so the app dying
        // at any point neither doubles nor loses a use. The +3 TNT the L12 card uses at once is a gift, not a pick: not held.
        public static void HoldPick(int slot, string k)
        {
            var h = Save.D.pick;
            if (h.keys.Count > 0 && h.slot != slot) RefundPick("stale");   // never happens: App.EndLevel gives back the last level's
            h.slot = slot; h.keys.Add(k);
        }
        // the try on level file `slot` is spent: its held picks are used up. True = the save changed (the caller writes it).
        public static bool SpendPick(int slot)
        {
            var h = Save.D.pick;
            if (h.keys.Count == 0 || h.slot != slot) return false;
            h.keys.Clear(); h.slot = 0;
            return true;
        }
        // give the held picks back to stock (the level was left before its try was spent); returns how many came back
        public static int RefundPick(string why)
        {
            var h = Save.D.pick; int n = 0, slot = h.slot;
            while (h.keys.Count > 0)
            {
                string k = h.keys[h.keys.Count - 1];
                h.keys.RemoveAt(h.keys.Count - 1);
                if (h.keys.Count == 0) h.slot = 0;
                Add(k, 1); n++;   // writes the save: out of the hold and back in stock in the same write
                if (Services.Analytics == null) continue;
                int lvAt = LevelLoop.PositionOf(slot);   // U-343: a level played past the last one has its own position
                if (lvAt <= 0) lvAt = slot > 0 ? LevelData.IndexOfSlot(slot) + 1 : 0;
                Services.Analytics.Event("booster_refund", new Dictionary<string, object> { { "key", k }, { "level", lvAt }, { "slot", slot }, { "why", why } });
            }
            return n;
        }
    }

    // intro schedule (build level numbers). how: hand = tutorial only, new = "New:" card, unlock = booster Unlocked card + forced use
    // how = moment (U-92, web intro.js "swipe" / "wave" lessons): no card, a pill that never takes taps, at its moment in the level;
    // mode swipe = "Swipe to turn" on plan (levels at..at+3 until the player turns the view), wave = "Blast again!" after a wave
    // that was not enough (levels at..upto)
    public class IntroDef { public string id, how, title, line, mode; public int at, upto; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Intros
    {
        public static readonly IntroDef[] All =
        {
            new IntroDef { id = "tnt",      at = 1,  how = "hand" },
            new IntroDef { id = "timber",   at = 1,  how = "hand" },
            // U-360 (Khai 02/01/2027): the double tap fires nothing any more, so its "dbltap" entry is gone (only the web kept it;
            // no Unity code read it). An old save's "dbltap" mark is never read.
            new IntroDef { id = "blast",    at = 1,  how = "hand" },   // U-77b (Khai 18/12): BLAST is in the L1 lesson, no "New: BLAST" card at L2
            new IntroDef { id = "wreck",    at = 9,  how = "unlock" },
            new IntroDef { id = "tnt3",     at = 12, how = "unlock" },   // U-263: card gives 2, the first one is used on L12 at once (App.PlayRun)
            new IntroDef { id = "steps",    at = 10, how = "moment", title = "Blast again!", mode = "wave", upto = 14 },   // web L11-15 (lv..upto)
            new IntroDef { id = "brick",    at = 4,  how = "new", title = "Brick", mode = "place" },   // Khai 17/12: brick opens at 4 (EASY-PACK SLOTS-50; web build: 11)
            new IntroDef { id = "keep",     at = 15, how = "new", title = "Blue Building", mode = "look" },
            // U-361 (Khai 02/01/2027): no "rotate" moment any more ("Swipe to turn" on L2, reminded on L3, U-138): the L1 lesson
            // teaches the turn (Game.LessonTo(2)). An old save's "rotate" mark is never read.
            new IntroDef { id = "net",      at = 19, how = "unlock" },
            new IntroDef { id = "concrete", at = 21, how = "new", title = "Concrete", mode = "place" },
            new IntroDef { id = "barrels",  at = 25, how = "new", title = "Barrels", mode = "noForce" },
            new IntroDef { id = "sky",      at = 31, how = "unlock" },
            new IntroDef { id = "steel",    at = 36, how = "new", title = "Steel", mode = "noForce" },
        };

        // U-286: progress to the next thing that opens (booster or new material, the card shown on Play of level next.at),
        // counted from the previous step (or level 1) after `beaten` levels won. Full (done == total) = its card comes on the
        // next level. False when nothing is left to open.
        public static bool UnlockProgress(int beaten, out IntroDef next, out int done, out int total)
        {
            next = null; done = total = 0;
            int prevAt = 1;
            foreach (var d in All)
            {
                if (d.how != "unlock" && d.how != "new") continue;
                if (d.at <= beaten) { if (d.at > prevAt) prevAt = d.at; continue; }
                if (Save.D.IntroDone(d.id)) continue;
                if (next == null || d.at < next.at) next = d;
            }
            if (next == null) return false;
            total = Mathf.Max(1, next.at - prevAt);
            done = Mathf.Clamp(beaten - prevAt + 1, 0, total);
            return true;
        }

        // cards due when the player presses Play on level n (1-based); Hard levels never show cards
        public static List<IntroDef> Due(int n, bool hard)
        {
            var r = new List<IntroDef>();
            if (hard) return r;
            foreach (var d in All) if (d.at == n && (d.how == "new" || d.how == "unlock") && !Save.D.IntroDone(d.id)) r.Add(d);
            return r;
        }

        // U-92: the moment lesson of this mode due on level n (1-based), or null. Moments only set f (IntroDone = done).
        public static IntroDef MomentDue(int n, bool hard, string mode)
        {
            if (hard) return null;
            foreach (var d in All)
            {
                if (d.how != "moment" || d.mode != mode) continue;
                int hi = d.upto > 0 ? d.upto : (mode == "swipe" ? d.at + 3 : d.at);
                if (n >= d.at && n <= hi && !Save.D.IntroDone(d.id)) return d;
            }
            return null;
        }
        public static void MomentDone(string id) { var m = Save.D.Intro(id); if (m.f == 0) { m.f = 1; Save.Write(); } }

        // a player past a booster's level without its card gets it quietly (+2, no card). U-263: +3 TNT too (a 105 save past L12)
        public static void QuietGrants(int n)
        {
            foreach (var b in Boosters.Pick)
                if (n > b.unlockAt && !Boosters.Unlocked(b.key)) { SaveData.Set(Save.D.bseen, b.key, 1); Boosters.Add(b.key, Boosters.INTRO_FREE); var m = Save.D.Intro(b.key); m.c = 1; m.f = 1; }
            Save.Write();
        }
    }
}
