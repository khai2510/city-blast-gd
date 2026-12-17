// Tables of the meta game, as the web store build has them (src/main/shop.js, tap2.js, boosters2, intro.js; numbers in
// unity/PORT-NOTES.md). Level numbers are the BUILD's play order (LV7O remap), 1-based.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public static class Config
    {
        public static readonly bool IAP_READY = false;   // web: hidden in the store build (Shop, No Ads, Restore, Fail Offer, coin "+")
        public static readonly bool ADS_READY = false;   // web: rewarded / interstitial off
        public const float PASS = 0.85f;
    }

    public class UpgDef { public string id, name; public int max; public int[] cost; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Economy
    {
        static int Cur(float b, int l) { return Mathf.RoundToInt(b * Mathf.Pow(1.4f, l) / 5f) * 5; }
        static int[] Curve(float b, int n) { var a = new int[n]; for (int i = 0; i < n; i++) a[i] = Cur(b, i); return a; }

        // row order of the Upgrades screen
        public static readonly UpgDef[] Upgrades =
        {
            new UpgDef { id = "power",  name = "Blast Power",    max = 8, cost = Curve(40, 8) },
            new UpgDef { id = "charge", name = "Starting TNT",   max = 2, cost = new[] { 250, 600 } },
            new UpgDef { id = "magnet", name = "Coin Bonus",     max = 5, cost = new[] { 50, 70, 100, 140, 195 } },
            new UpgDef { id = "pocket", name = "Booster Pocket", max = 3, cost = new[] { 150, 250, 400 } },
            new UpgDef { id = "slowmo", name = "Slow-mo",        max = 6, cost = Curve(40, 6) },
        };

        public static int Level(string id)
        {
            var u = Save.D.upg;
            switch (id) { case "power": return u.power; case "charge": return u.charge; case "magnet": return u.magnet; case "pocket": return u.pocket; case "slowmo": return u.slowmo; }
            return 0;
        }
        public static void SetLevel(string id, int l)
        {
            var u = Save.D.upg;
            switch (id) { case "power": u.power = l; break; case "charge": u.charge = l; break; case "magnet": u.magnet = l; break; case "pocket": u.pocket = l; break; case "slowmo": u.slowmo = l; break; }
        }

        // effects
        public static float PowD { get { return 1f + 0.08f * Save.D.upg.power; } }
        public static float PowP { get { return 1f + 0.06f * Save.D.upg.power; } }
        public static float PowR { get { return 1f + 0.03f * Save.D.upg.power; } }
        public static float SlowDur { get { return 0.8f + 0.1f * Save.D.upg.slowmo; } }

        public static string Effect(string id, int l)
        {
            switch (id)
            {
                case "power": return "+" + (8 * l) + "%";
                case "charge": return "+" + l + " TNT";
                case "magnet": return "+" + (10 * l) + "%";
                case "pocket": return l + (l == 1 ? " use" : " uses");
                case "slowmo": return (0.8f + 0.1f * l).ToString("0.0") + " s";
            }
            return "";
        }

        // D-blast-COIN: a win pays 10 / Hard 20 / Boss 30, times Coin Bonus; a loss pays 0
        public static int WinCoins(LevelInfo li) { int b = li.boss ? 30 : li.hard ? 20 : 10; return Mathf.CeilToInt(b * (10 + Save.D.upg.magnet) / 10f); }

        public const int RescueCost = 150;
    }

    public class LevelInfo { public int slot; public string name; public bool hard, boss; }

    public class BoosterDef { public string key, name, shortName, line, icon, art; public int unlockAt, packN, packCost; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Boosters
    {
        // build play order: the card + forced first use come at L9 / L19 / L31 (won after L8 / L18 / L30)
        public static readonly BoosterDef[] All =
        {
            new BoosterDef { key = "wreck", name = "Wrecking Ball", shortName = "Ball",   line = "Smash a whole chunk.",   icon = "ic-ball", art = "art-wreck", unlockAt = 9,  packN = 3, packCost = 360 },
            new BoosterDef { key = "net",   name = "Safety Net",    shortName = "Net",    line = "Catches flying rubble.", icon = "ic-net",  art = "art-net",   unlockAt = 19, packN = 3, packCost = 300 },
            new BoosterDef { key = "sky",   name = "Sky Strike",    shortName = "Strike", line = "Drop it from the sky.",  icon = "ic-sky",  art = "art-sky",   unlockAt = 31, packN = 3, packCost = 300 },
        };
        public const int INTRO_FREE = 2;
        public static BoosterDef Get(string k) { foreach (var b in All) if (b.key == k) return b; return null; }
        public static bool Unlocked(string k) { return SaveData.Get(Save.D.bseen, k) != 0; }
        public static int Stock(string k) { return SaveData.Get(Save.D.bst, k); }
        public static void Add(string k, int n) { SaveData.Set(Save.D.bst, k, Mathf.Max(0, Stock(k) + n)); Save.Write(); }
    }

    // intro schedule (build level numbers). how: hand = tutorial only, new = "New:" card, unlock = booster Unlocked card + forced use
    public class IntroDef { public string id, how, title, line, mode; public int at; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Intros
    {
        public static readonly IntroDef[] All =
        {
            new IntroDef { id = "tnt",      at = 1,  how = "hand" },
            new IntroDef { id = "timber",   at = 1,  how = "hand" },
            new IntroDef { id = "dbltap",   at = 1,  how = "hand" },
            new IntroDef { id = "blast",    at = 2,  how = "new", title = "BLAST", line = "Tap to place. BLAST to blow them all.", mode = "noForce" },
            new IntroDef { id = "wreck",    at = 9,  how = "unlock" },
            new IntroDef { id = "steps",    at = 10, how = "moment", title = "Blast again!" },
            new IntroDef { id = "brick",    at = 4,  how = "new", title = "Brick", mode = "place" },   // Khai 17/12: brick opens at 4 (EASY-PACK SLOTS-50; web build: 11)
            new IntroDef { id = "keep",     at = 15, how = "new", title = "Blue Building", mode = "look" },
            new IntroDef { id = "rotate",   at = 16, how = "moment", title = "Swipe to turn" },
            new IntroDef { id = "net",      at = 19, how = "unlock" },
            new IntroDef { id = "concrete", at = 21, how = "new", title = "Concrete", mode = "place" },
            new IntroDef { id = "barrels",  at = 25, how = "new", title = "Barrels", mode = "noForce" },
            new IntroDef { id = "sky",      at = 31, how = "unlock" },
            new IntroDef { id = "steel",    at = 36, how = "new", title = "Steel", mode = "noForce" },
        };

        // cards due when the player presses Play on level n (1-based); Hard levels never show cards
        public static List<IntroDef> Due(int n, bool hard)
        {
            var r = new List<IntroDef>();
            if (hard) return r;
            foreach (var d in All) if (d.at == n && (d.how == "new" || d.how == "unlock") && !Save.D.IntroDone(d.id)) r.Add(d);
            return r;
        }

        // a player past a booster's level without its card gets it quietly (+2, no card)
        public static void QuietGrants(int n)
        {
            foreach (var b in Boosters.All)
                if (n > b.unlockAt && !Boosters.Unlocked(b.key)) { SaveData.Set(Save.D.bseen, b.key, 1); Boosters.Add(b.key, Boosters.INTRO_FREE); var m = Save.D.Intro(b.key); m.c = 1; m.f = 1; }
            Save.Write();
        }
    }
}
