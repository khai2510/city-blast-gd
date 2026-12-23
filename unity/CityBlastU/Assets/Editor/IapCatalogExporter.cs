// U-102 Step (5): Standard Unity IAP Product Catalog & App Store / Google Play SKU exporter.
// Bundle ID: hitmaker.puzzlecity.cityblast (confirmed in U-84).
// Generates Unity IAP compatible IAPProductCatalog.json + store-skus.csv into unity/.loop/run/iap-export/
// without adding any live SDK or real payment code yet (ready to drop into com.unity.purchasing).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace CityBlast.EditorTools
{
    public static class IapCatalogExporter
    {
        public const string BundleId = "hitmaker.puzzlecity.cityblast";

        public struct SkuSpec
        {
            public string InternalId;
            public string StoreSku;
            public int UnityProductType; // 0 = Consumable, 1 = NonConsumable
            public string Title;
            public string Description;
            public float Usd;
            public int ApplePriceTier;
            public int Coins;
            public int BoosterEach;
            public int Tnt;
            public int Ball;
            public bool NoAds;
            public string Notes;
        }

        public static List<SkuSpec> BuildCatalog()
        {
            return new List<SkuSpec>
            {
                new SkuSpec {
                    InternalId = "no_ads", StoreSku = BundleId + ".noads", UnityProductType = 1,
                    Title = "Remove Ads", Description = "Removes all automatic interstitial ads forever. Optional rewarded ads remain available.",
                    Usd = 7.99f, ApplePriceTier = 8, NoAds = true, Notes = "Non-Consumable; must support Restore Purchases (Apple 3.1.1)"
                },
                new SkuSpec {
                    InternalId = "starter", StoreSku = BundleId + ".starter", UnityProductType = 0,
                    Title = "Starter Pack", Description = "One-time offer from Lv.10 (48h): 1,500 Coins + 2 of each unlocked Booster.",
                    Usd = 2.99f, ApplePriceTier = 3, Coins = 1500, BoosterEach = 2, Notes = "One-time offer enforced in Save.D.shop.starter, 48h timer"
                },
                new SkuSpec {
                    InternalId = "piggy_bank", StoreSku = BundleId + ".piggybank", UnityProductType = 0,
                    Title = "Piggy Bank", Description = "Break your full Piggy Bank to claim 1,500 to 5,000 saved Coins.",
                    Usd = 2.99f, ApplePriceTier = 3, Coins = 5000, Notes = "Passive accumulation +150 coins per new level cleared; cap 5,000"
                },
                new SkuSpec {
                    InternalId = "fail_offer", StoreSku = BundleId + ".failoffer", UnityProductType = 0,
                    Title = "Rescue Pack (Legacy)", Description = "Continue right now with +3 TNT, 1,500 Coins, and 1 Wrecking Ball.",
                    Usd = 4.99f, ApplePriceTier = 5, Coins = 1500, Tnt = 3, Ball = 1, Notes = "Legacy Fail Offer kept for pending delivery"
                },
                new SkuSpec {
                    InternalId = "rescue_pack", StoreSku = BundleId + ".rescue.pack", UnityProductType = 0,
                    Title = "Rescue Pack", Description = "Continue right now with +3 TNT for this level, 1,000 Coins, and 1 Wrecking Ball.",
                    Usd = 3.99f, ApplePriceTier = 4, Coins = 1000, Tnt = 3, Ball = 1, Notes = "U-132 Lose page 1 rescue pack"
                },
                new SkuSpec {
                    InternalId = "rescue_mega", StoreSku = BundleId + ".rescue.mega", UnityProductType = 0,
                    Title = "Rescue Mega", Description = "Continue right now with +3 TNT for this level, 1,500 Coins, and 2 of each unlocked Booster.",
                    Usd = 5.99f, ApplePriceTier = 6, Coins = 1500, Tnt = 3, BoosterEach = 2, Notes = "U-132 Lose page 2 rescue pack; U-173 +1,500 Coins"
                },
                new SkuSpec {
                    InternalId = "progress_1", StoreSku = BundleId + ".progress.1", UnityProductType = 0,
                    Title = "Builder Offer", Description = "Limited 48h offer after Boss Lv.20: 1,200 Coins + 1 of each unlocked Booster.",
                    Usd = 1.99f, ApplePriceTier = 2, Coins = 1200, BoosterEach = 1, Notes = "U-132 one-time 48h offer after L20"
                },
                new SkuSpec {
                    InternalId = "progress_2", StoreSku = BundleId + ".progress.2", UnityProductType = 0,
                    Title = "Master Offer", Description = "Limited 48h offer after Boss Lv.30: 1,800 Coins + 2 of each unlocked Booster.",
                    Usd = 2.99f, ApplePriceTier = 3, Coins = 1800, BoosterEach = 2, Notes = "U-132 one-time 48h offer after L30"
                },
                new SkuSpec {
                    InternalId = "bundle_small", StoreSku = BundleId + ".bundle.small", UnityProductType = 0,
                    Title = "Demolition Pack", Description = "2,500 Coins + 2 of each unlocked Booster.",
                    Usd = 4.99f, ApplePriceTier = 5, Coins = 2500, BoosterEach = 2, Notes = "Soft IAP bundle (<= $7.99 Top-10 tier; U-137)"
                },
                new SkuSpec {
                    InternalId = "bundle_mega", StoreSku = BundleId + ".bundle.mega", UnityProductType = 0,
                    Title = "Mega Demolition Pack", Description = "4,500 Coins + 3 of each unlocked Booster.",
                    Usd = 7.99f, ApplePriceTier = 8, Coins = 4500, BoosterEach = 3, Notes = "Soft IAP bundle (<= $7.99 Top-10 tier; U-137)"
                },
                new SkuSpec {
                    InternalId = "coins_1", StoreSku = BundleId + ".coins.1000", UnityProductType = 0,
                    Title = "Mini Coin Pack", Description = "1,000 Coins for Boosters and extra TNT.",
                    Usd = 1.99f, ApplePriceTier = 2, Coins = 1000, Notes = "Entry pack; covers 1 Rescue (900 coins)"
                },
                new SkuSpec {
                    InternalId = "coins_2", StoreSku = BundleId + ".coins.2800", UnityProductType = 0,
                    Title = "Small Coin Pack", Description = "2,800 Coins (+12% value).",
                    Usd = 4.99f, ApplePriceTier = 5, Coins = 2800, Notes = "Standard coin pack"
                },
                new SkuSpec {
                    InternalId = "coins_3", StoreSku = BundleId + ".coins.6200", UnityProductType = 0,
                    Title = "Medium Coin Pack", Description = "6,200 Coins (Most Popular).",
                    Usd = 9.99f, ApplePriceTier = 10, Coins = 6200, Notes = "Popular badge"
                },
                new SkuSpec {
                    InternalId = "coins_4", StoreSku = BundleId + ".coins.14000", UnityProductType = 0,
                    Title = "Big Coin Pack", Description = "14,000 Coins.",
                    Usd = 19.99f, ApplePriceTier = 20, Coins = 14000, Notes = "Standard coin pack"
                },
                new SkuSpec {
                    InternalId = "coins_5", StoreSku = BundleId + ".coins.24000", UnityProductType = 0,
                    Title = "Super Coin Pack", Description = "24,000 Coins.",
                    Usd = 29.99f, ApplePriceTier = 30, Coins = 24000, Notes = "High-tier coin pack (U-198)"
                },
                new SkuSpec {
                    InternalId = "coins_6", StoreSku = BundleId + ".coins.48000", UnityProductType = 0,
                    Title = "Giant Coin Pack", Description = "48,000 Coins.",
                    Usd = 54.99f, ApplePriceTier = 51, Coins = 48000, Notes = "High-tier coin pack (U-198; Apple Price Point USD 54.99)"
                },
                new SkuSpec {
                    InternalId = "coins_7", StoreSku = BundleId + ".coins.100000", UnityProductType = 0,
                    Title = "Mega Coin Pack", Description = "100,000 Coins (Best Value).",
                    Usd = 99.99f, ApplePriceTier = 87, Coins = 100000, Notes = "Best Value badge (Apple Price Point USD 99.99)"
                },
            };
        }

        [MenuItem("CityBlast/Export Unity IAP Catalog (U-102)")]
        public static void ExportMenu()
        {
            Debug.Log(ExportAndValidate());
        }

        public static string ExportAndValidate()
        {
            var list = BuildCatalog();
            var seenInternal = new HashSet<string>();
            var seenSku = new HashSet<string>();
            var errors = new List<string>();

            foreach (var p in list)
            {
                if (!seenInternal.Add(p.InternalId)) errors.Add("Duplicate InternalId: " + p.InternalId);
                if (!seenSku.Add(p.StoreSku)) errors.Add("Duplicate StoreSku: " + p.StoreSku);
                if (!p.StoreSku.StartsWith(BundleId + ".")) errors.Add("Bad prefix: " + p.StoreSku);
                if (p.Usd <= 0f) errors.Add("Bad USD: " + p.StoreSku);
            }

            // Cross-check against Economy.Iap constants so Shop UI and Store Catalog never drift
            foreach (var c in CityBlast.Iap.Coins)
            {
                var found = list.Find(x => x.InternalId == c.id);
                if (string.IsNullOrEmpty(found.StoreSku) || found.Coins != c.coins || Mathf.Abs(found.Usd - c.usd) > 0.01f)
                    errors.Add("Economy.Iap mismatch for " + c.id);
            }
            var st = list.Find(x => x.InternalId == CityBlast.Iap.Starter.id);
            if (st.Coins != CityBlast.Iap.Starter.coins || Mathf.Abs(st.Usd - CityBlast.Iap.Starter.usd) > 0.01f)
                errors.Add("Economy.Iap mismatch for starter");
            foreach (var d in new[] { CityBlast.Iap.RescuePack, CityBlast.Iap.RescueMega, CityBlast.Iap.Progress1, CityBlast.Iap.Progress2 })
            {
                var q = list.Find(x => x.InternalId == d.id);
                if (string.IsNullOrEmpty(q.StoreSku) || q.Coins != d.coins || q.Tnt != d.tnt || q.Ball != d.ball || q.BoosterEach != d.boosterEach || Mathf.Abs(q.Usd - d.usd) > 0.01f)
                    errors.Add("Economy.Iap mismatch for " + d.id);
            }
            var na = list.Find(x => x.InternalId == CityBlast.Iap.NoAds.id);
            if (!na.NoAds || Mathf.Abs(na.Usd - CityBlast.Iap.NoAds.usd) > 0.01f)
                errors.Add("Economy.Iap mismatch for no_ads");
            var bs = list.Find(x => x.InternalId == CityBlast.Iap.BundleSmall.id);
            if (bs.Coins != CityBlast.Iap.BundleSmall.coins || bs.BoosterEach != CityBlast.Iap.BundleSmall.boosterEach || Mathf.Abs(bs.Usd - CityBlast.Iap.BundleSmall.usd) > 0.01f)
                errors.Add("Economy.Iap mismatch for bundle_small");
            var bm = list.Find(x => x.InternalId == CityBlast.Iap.BundleMega.id);
            if (bm.Coins != CityBlast.Iap.BundleMega.coins || bm.BoosterEach != CityBlast.Iap.BundleMega.boosterEach || Mathf.Abs(bm.Usd - CityBlast.Iap.BundleMega.usd) > 0.01f)
                errors.Add("Economy.Iap mismatch for bundle_mega");

            // Export into unity/.loop/run/store-iap/ (U-129b: ready for App Store Connect & Google Play Console)
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".loop", "run", "store-iap"));
            Directory.CreateDirectory(outDir);

            // 1) Unity IAP standard IAPProductCatalog.json
            var json = new StringBuilder();
            json.AppendLine("{");
            json.AppendLine("  \"appleSKU\": \"" + BundleId + "\",");
            json.AppendLine("  \"appleTeamID\": \"\",");
            json.AppendLine("  \"enableCodelessAutoInitialization\": false,");
            json.AppendLine("  \"enableUnityGamingServicesAutoInitialization\": false,");
            json.AppendLine("  \"products\": [");
            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i];
                string usdStr = p.Usd.ToString("0.00", CultureInfo.InvariantCulture);
                int micros = Mathf.RoundToInt(p.Usd * 100f);
                json.AppendLine("    {");
                json.AppendLine("      \"id\": \"" + p.StoreSku + "\",");
                json.AppendLine("      \"type\": " + p.UnityProductType + ",");
                json.AppendLine("      \"storeIDs\": [");
                json.AppendLine("        { \"store\": \"AppleAppStore\", \"id\": \"" + p.StoreSku + "\" },");
                json.AppendLine("        { \"store\": \"GooglePlay\", \"id\": \"" + p.StoreSku + "\" }");
                json.AppendLine("      ],");
                json.AppendLine("      \"defaultDescription\": {");
                json.AppendLine("        \"googleLocale\": 4,");
                json.AppendLine("        \"title\": \"" + Esc(p.Title) + "\",");
                json.AppendLine("        \"description\": \"" + Esc(p.Description) + "\"");
                json.AppendLine("      },");
                json.AppendLine("      \"screenshotPath\": \"\",");
                json.AppendLine("      \"applePriceTier\": " + p.ApplePriceTier + ",");
                json.AppendLine("      \"googlePrice\": { \"data\": [" + (micros / 100) + ", " + (micros % 100) + ", 0, 131072], \"num\": " + usdStr + " },");
                json.AppendLine("      \"pricingTemplateID\": \"\",");
                json.AppendLine("      \"descriptions\": [],");
                json.AppendLine("      \"udpPrice\": { \"data\": [0, 0, 0, 0], \"num\": 0.0 },");
                json.AppendLine("      \"payouts\": []");
                json.Append("    }");
                json.AppendLine(i + 1 < list.Count ? "," : "");
            }
            json.AppendLine("  ]");
            json.AppendLine("}");
            string jsonPath = Path.Combine(outDir, "IAPProductCatalog.json");
            File.WriteAllText(jsonPath, json.ToString(), new UTF8Encoding(false));

            // 2) Store console CSV (App Store Connect & Google Play Console reference)
            var csv = new StringBuilder();
            csv.AppendLine("InternalId,StoreSku,Type,Title,USD,AppleTier,Coins,BoosterEach,TNT,Ball,NoAds,Description,Notes");
            foreach (var p in list)
            {
                csv.AppendFormat(CultureInfo.InvariantCulture,
                    "{0},{1},{2},\"{3}\",{4:0.00},{5},{6},{7},{8},{9},{10},\"{11}\",\"{12}\"\n",
                    p.InternalId, p.StoreSku, p.UnityProductType == 1 ? "NonConsumable" : "Consumable",
                    p.Title, p.Usd, p.ApplePriceTier, p.Coins, p.BoosterEach, p.Tnt, p.Ball, p.NoAds,
                    p.Description.Replace("\"", "\"\""), p.Notes.Replace("\"", "\"\""));
            }
            string csvPath = Path.Combine(outDir, "store-skus.csv");
            File.WriteAllText(csvPath, csv.ToString(), new UTF8Encoding(false));

            return string.Format(CultureInfo.InvariantCulture,
                "IAP_CATALOG count={0} errors={1} json={2} csv={3}",
                list.Count, errors.Count, jsonPath, csvPath) + (errors.Count > 0 ? " ERR=[" + string.Join("; ", errors) + "]" : "");
        }

        static string Esc(string s) { return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\""); }
    }
}
