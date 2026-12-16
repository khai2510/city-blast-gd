// Minimal JSON reader (objects -> Dictionary<string, object>, arrays -> List<object>, numbers -> double).
// JsonUtility cannot read dictionaries (materials, bond tables), so the level files are read with this.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CityBlast
{
    public static class MiniJson
    {
        public static object Parse(string s) { int i = 0; var v = Value(s, ref i); return v; }

        static void Ws(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }

        static object Value(string s, ref int i)
        {
            Ws(s, ref i);
            if (i >= s.Length) throw new FormatException("json: unexpected end");
            char c = s[i];
            if (c == '{') return Obj(s, ref i);
            if (c == '[') return Arr(s, ref i);
            if (c == '"') return Str(s, ref i);
            if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
            if (s.Length - i >= 5 && string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
            if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return null; }
            int st = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            if (st == i) throw new FormatException("json: bad char '" + c + "' at " + i);
            return double.Parse(s.Substring(st, i - st), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        static Dictionary<string, object> Obj(string s, ref int i)
        {
            var d = new Dictionary<string, object>(); i++;
            Ws(s, ref i); if (s[i] == '}') { i++; return d; }
            while (true)
            {
                Ws(s, ref i); string k = Str(s, ref i); Ws(s, ref i);
                if (s[i] != ':') throw new FormatException("json: ':' expected at " + i); i++;
                d[k] = Value(s, ref i); Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; return d; }
                throw new FormatException("json: ',' or '}' expected at " + i);
            }
        }

        static List<object> Arr(string s, ref int i)
        {
            var a = new List<object>(); i++;
            Ws(s, ref i); if (s[i] == ']') { i++; return a; }
            while (true)
            {
                a.Add(Value(s, ref i)); Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; return a; }
                throw new FormatException("json: ',' or ']' expected at " + i);
            }
        }

        static string Str(string s, ref int i)
        {
            if (s[i] != '"') throw new FormatException("json: string expected at " + i);
            var sb = new StringBuilder(); i++;
            while (s[i] != '"')
            {
                char c = s[i++];
                if (c != '\\') { sb.Append(c); continue; }
                char e = s[i++];
                switch (e)
                {
                    case 'n': sb.Append('\n'); break;
                    case 't': sb.Append('\t'); break;
                    case 'r': sb.Append('\r'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u': sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16)); i += 4; break;
                    default: sb.Append(e); break;
                }
            }
            i++;
            return sb.ToString();
        }

        // ---- typed access helpers
        public static Dictionary<string, object> O(this object o, string k) { var d = o as Dictionary<string, object>; return d != null && d.TryGetValue(k, out var v) ? v as Dictionary<string, object> : null; }
        public static List<object> A(this object o, string k) { var d = o as Dictionary<string, object>; return d != null && d.TryGetValue(k, out var v) ? v as List<object> : null; }
        public static bool Has(this object o, string k) { var d = o as Dictionary<string, object>; return d != null && d.ContainsKey(k) && d[k] != null; }
        public static float F(this object o, string k, float def = 0f)
        {
            var d = o as Dictionary<string, object>;
            if (d == null || !d.TryGetValue(k, out var v) || v == null) return def;
            if (v is double x) return (float)x;
            if (v is bool b) return b ? 1f : 0f;
            return def;
        }
        public static double D(this object o, string k, double def = 0) { var d = o as Dictionary<string, object>; return d != null && d.TryGetValue(k, out var v) && v is double x ? x : def; }
        public static int I(this object o, string k, int def = 0) { var d = o as Dictionary<string, object>; return d != null && d.TryGetValue(k, out var v) && v is double x ? (int)Math.Round(x) : def; }
        public static bool B(this object o, string k) { var d = o as Dictionary<string, object>; if (d == null || !d.TryGetValue(k, out var v) || v == null) return false; return v is bool b ? b : v is double x ? x != 0 : true; }
        public static string S(this object o, string k) { var d = o as Dictionary<string, object>; return d != null && d.TryGetValue(k, out var v) ? v as string : null; }
    }
}
