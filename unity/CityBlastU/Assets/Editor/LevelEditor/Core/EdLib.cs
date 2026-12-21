// U-130a level editor, data core: Vietnamese names and the block palette.
using System.Collections.Generic;
using System.Linq;

namespace CityBlast.LevelEd
{
    public static class EdNames
    {
        static readonly Dictionary<string, string> M = new Dictionary<string, string> {
            { "base", "Nền móng" }, { "kbase", "Nền nhà xanh" }, { "bk", "Trụ gạch" }, { "bkw", "Tường gạch" }, { "wpost", "Trụ gỗ" }, { "wwall", "Tường gỗ" },
            { "concrete", "Trụ bê tông" }, { "cpan", "Tường bê tông" }, { "steel", "Trụ thép" }, { "rc", "Bê tông cốt thép" }, { "glass", "Kính" }, { "mglass", "Kính" },
            { "mdW", "Sàn gỗ" }, { "mdB", "Sàn gạch" }, { "mdC", "Sàn bê tông" }, { "mdS", "Sàn thép" }, { "a1mdB", "Sàn gạch dày" }, { "a1mdC", "Sàn bê tông dày" }, { "mdeck", "Sàn thép dày" },
            { "wfloor", "Sàn gỗ nhẹ" }, { "slab", "Tấm bê tông" }, { "tdeck", "Sàn dàn thép" }, { "tank", "Thùng xăng" }, { "crate", "Thùng gỗ" }, { "g7uRoof", "Mái ngói" }, { "g7uShin", "Mái gỗ" }, { "g7roofL", "Mái tôn" },
            { "kwall", "Tường nhà xanh" }, { "kwin", "Cửa sổ nhà xanh" }, { "kroof", "Mái nhà xanh" }, { "rail", "Lan can" }, { "awn2", "Mái hiên" }, { "g7uStep", "Bậc đá" }, { "g7uLbStone", "Khối đá" }, { "a1lite", "Khối nhẹ" }, { "wPod", "Bệ gỗ" } };
        public static string Mat(string key)
        {
            string s; if (key == null) return "?"; if (M.TryGetValue(key, out s)) return s;
            var k = key.ToLowerInvariant();
            if (k.StartsWith("k")) return "Khối nhà xanh"; if (k.Contains("roof") || k.Contains("shin")) return "Khối mái"; if (k.Contains("pier")) return "Trụ dày"; if (k.Contains("wall")) return "Tường";
            if (k.Contains("head") || k.Contains("crown")) return "Khối đỉnh tháp"; if (k.Contains("core")) return "Thân toà nhà"; if (k.Contains("deck") || k.StartsWith("md")) return "Sàn";
            return key;
        }
        public static readonly string[] TierKey = { "T", "N", "R", "H", "SH", "B" };
        public static readonly string[] TierName = { "Dạy chơi", "Thường", "Nghỉ (dễ thở)", "Khó", "Rất khó", "Boss" };
    }

    public class PaletteItem
    {
        public string cat, name, key; public double[] h; public bool cyl, prop, anchor;
        public PaletteItem(string c, string n, string k, double x, double y, double z) { cat = c; name = n; key = k; h = new[] { x / 2, y / 2, z / 2 }; }
    }

    public class EdLib
    {
        // materials and decor shapes met in any level: a block of a kind this level does not use yet brings its material along
        public readonly Dictionary<string, JV> mats = new Dictionary<string, JV>(), geos = new Dictionary<string, JV>();
        public void Learn(LevelDoc d)
        {
            foreach (var e in d.root["materials"].obj) if (!mats.ContainsKey(e.Key)) mats[e.Key] = e.Value;
            if (d.root["kdGeo"] != null) foreach (var e in d.root["kdGeo"].obj) if (!geos.ContainsKey(e.Key)) geos[e.Key] = e.Value;
        }
        public EdLib()
        {   // the web's wooden crate (no Unity level uses it yet); same numbers as its material table
            mats["crate"] = JV.Parse("{\"hp\":40,\"density\":450,\"fric\":0.55,\"rest\":0.2,\"dmg\":1.2,\"armor\":0,\"shatter\":6,\"bond\":\"none\",\"color\":\"#e6a65a\",\"glass\":false,\"volatile\":false,\"prop\":true,\"hide\":false}");
        }

        // sizes in metres (width, height, depth): the usual ones in L1-L36
        public static readonly PaletteItem[] Items = {
            new PaletteItem("Trụ", "Trụ gỗ", "wpost", 0.6, 3, 0.6), new PaletteItem("Trụ", "Trụ gạch", "bk", 0.7, 3, 0.7), new PaletteItem("Trụ", "Trụ bê tông", "concrete", 0.8, 3, 0.8), new PaletteItem("Trụ", "Trụ thép", "steel", 0.4, 3, 0.4),
            new PaletteItem("Tường", "Tường gỗ", "wwall", 3, 3, 0.3), new PaletteItem("Tường", "Tường gạch", "bkw", 3, 3, 0.3), new PaletteItem("Tường", "Tường bê tông", "cpan", 3, 3, 0.3),
            new PaletteItem("Sàn", "Sàn gỗ", "mdW", 4, 0.4, 4), new PaletteItem("Sàn", "Sàn gạch", "mdB", 4, 0.4, 4), new PaletteItem("Sàn", "Sàn bê tông", "mdC", 4, 0.4, 4), new PaletteItem("Sàn", "Sàn thép dày", "mdeck", 4, 0.4, 4),
            new PaletteItem("Mái", "Mái ngói", "g7uRoof", 4, 0.6, 4), new PaletteItem("Mái", "Mái gỗ", "g7uShin", 4, 0.6, 4), new PaletteItem("Mái", "Mái tôn", "g7roofL", 4, 0.6, 4),
            new PaletteItem("Kính", "Cửa kính", "glass", 2, 2.4, 0.2),
            new PaletteItem("Đồ rời", "Thùng xăng (nổ)", "tank", 1, 1.4, 1) { cyl = true, prop = true }, new PaletteItem("Đồ rời", "Thùng gỗ", "crate", 1, 1, 1) { prop = true },
            new PaletteItem("Nền", "Nền móng", "base", 8, 0.5, 8) { anchor = true } };

        public static readonly string[] DecorNames = { "Cửa sổ", "Cửa sổ sáng đèn", "Gờ viền", "Chóp nhọn" };
    }
}
