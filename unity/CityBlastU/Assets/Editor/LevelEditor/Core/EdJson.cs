// U-130a level editor, data core (no UnityEngine here, so it can be tested outside Unity).
// Ordered JSON tree that keeps every number and string exactly as written: a file opened and saved without a change is byte-identical.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CityBlast.LevelEd
{
    public class JV   // treat as immutable once it is inside a document: replace nodes, do not change them
    {
        public enum K { Null, Bool, Num, Str, Arr, Obj }
        public K kind;
        public string raw;    // Bool / Num / Null: the token; Str: with quotes and escapes
        public List<JV> arr;
        public List<KeyValuePair<string, JV>> obj;

        public static readonly JV Null = new JV { kind = K.Null, raw = "null" };
        public static JV B(bool v) { return new JV { kind = K.Bool, raw = v ? "true" : "false" }; }
        public static JV N(double v) { return new JV { kind = K.Num, raw = JsNum(v) }; }
        public static JV S(string s) { return s == null ? Null : new JV { kind = K.Str, raw = Quote(s) }; }
        public static JV Obj() { return new JV { kind = K.Obj, obj = new List<KeyValuePair<string, JV>>() }; }
        public static JV Arr() { return new JV { kind = K.Arr, arr = new List<JV>() }; }
        public static JV Nums(IList<double> a) { var r = Arr(); foreach (var x in a) r.arr.Add(N(x)); return r; }
        public static JV Ints(IEnumerable<int> a) { var r = Arr(); foreach (var x in a) r.arr.Add(N(x)); return r; }

        public JV this[string k] { get { if (obj != null) foreach (var e in obj) if (e.Key == k) return e.Value; return null; } }
        public bool Has(string k) { var v = this[k]; return v != null && v.kind != K.Null; }
        public double Num(double def = 0) { return kind == K.Num ? double.Parse(raw, NumberStyles.Float, CultureInfo.InvariantCulture) : def; }
        public bool Bool() { return kind == K.Bool ? raw == "true" : kind == K.Num && Num() != 0; }
        public string Str() { return kind == K.Str ? Unquote(raw) : null; }
        public double D(string k, double def = 0) { var v = this[k]; return v == null ? def : v.Num(def); }
        public int I(string k, int def = 0) { return (int)Math.Round(D(k, def)); }
        public bool Bo(string k) { var v = this[k]; return v != null && v.Bool(); }
        public string St(string k) { var v = this[k]; return v == null ? null : v.Str(); }
        public double[] Ds(string k) { var v = this[k]; if (v == null || v.arr == null) return null; var r = new double[v.arr.Count]; for (int i = 0; i < r.Length; i++) r[i] = v.arr[i].Num(); return r; }

        // a copy with one field set (same place when the field exists, at the end otherwise)
        public JV With(string k, JV v) { var c = Shallow(); c.Put(k, v); return c; }
        public JV Without(string k) { var c = Shallow(); c.obj.RemoveAll(e => e.Key == k); return c; }
        public JV Shallow() { return new JV { kind = kind, raw = raw, arr = arr == null ? null : new List<JV>(arr), obj = obj == null ? null : new List<KeyValuePair<string, JV>>(obj) }; }
        public void Put(string k, JV v)
        {
            for (int i = 0; i < obj.Count; i++) if (obj[i].Key == k) { obj[i] = new KeyValuePair<string, JV>(k, v); return; }
            obj.Add(new KeyValuePair<string, JV>(k, v));
        }

        // ---- numbers as JavaScript prints them (the exporter is JSON.stringify)
        public static string JsNum(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) return "null";
            if (v == 0) return "0";
            if (Math.Abs(v) < 1e15 && v == Math.Floor(v)) return ((long)v).ToString(CultureInfo.InvariantCulture);
            var s = v.ToString("R", CultureInfo.InvariantCulture);
            int e = s.IndexOf('E'); if (e < 0) return s;
            int ex = int.Parse(s.Substring(e + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            bool neg = s[0] == '-'; var m = s.Substring(neg ? 1 : 0, e - (neg ? 1 : 0)); var dg = m.Replace(".", "");
            string r;
            if (ex < 0 && ex >= -7 + 1) r = "0." + new string('0', -ex - 1) + dg;
            else if (ex >= 0 && ex < 21) r = dg.Length <= ex + 1 ? dg + new string('0', ex + 1 - dg.Length) : dg.Substring(0, ex + 1) + "." + dg.Substring(ex + 1);
            else r = m + "e" + (ex < 0 ? "-" : "+") + Math.Abs(ex);
            return (neg ? "-" : "") + r;
        }

        static string Quote(string s)
        {
            var b = new StringBuilder("\"");
            foreach (var c in s)
                switch (c)
                {
                    case '"': b.Append("\\\""); break;
                    case '\\': b.Append("\\\\"); break;
                    case '\n': b.Append("\\n"); break;
                    case '\r': b.Append("\\r"); break;
                    case '\t': b.Append("\\t"); break;
                    default: if (c < 32) b.Append("\\u").Append(((int)c).ToString("x4")); else b.Append(c); break;
                }
            return b.Append('"').ToString();
        }

        static string Unquote(string r)
        {
            if (r.IndexOf('\\') < 0) return r.Substring(1, r.Length - 2);
            var b = new StringBuilder();
            for (int i = 1; i < r.Length - 1; i++)
            {
                if (r[i] != '\\') { b.Append(r[i]); continue; }
                char c = r[++i];
                switch (c)
                {
                    case 'n': b.Append('\n'); break;
                    case 't': b.Append('\t'); break;
                    case 'r': b.Append('\r'); break;
                    case 'b': b.Append('\b'); break;
                    case 'f': b.Append('\f'); break;
                    case 'u': b.Append((char)Convert.ToInt32(r.Substring(i + 1, 4), 16)); i += 4; break;
                    default: b.Append(c); break;
                }
            }
            return b.ToString();
        }

        // ---- write (no spaces, as JSON.stringify)
        public string Write() { var b = new StringBuilder(1 << 16); Write(b); return b.ToString(); }
        void Write(StringBuilder b)
        {
            if (kind == K.Arr) { b.Append('['); for (int i = 0; i < arr.Count; i++) { if (i > 0) b.Append(','); arr[i].Write(b); } b.Append(']'); }
            else if (kind == K.Obj) { b.Append('{'); for (int i = 0; i < obj.Count; i++) { if (i > 0) b.Append(','); b.Append(Quote(obj[i].Key)).Append(':'); obj[i].Value.Write(b); } b.Append('}'); }
            else b.Append(raw);
        }

        // ---- read
        public static JV Parse(string s)
        {
            int i = 0; var v = Val(s, ref i); Ws(s, ref i);
            if (i != s.Length) throw new FormatException("JSON: thừa ký tự ở vị trí " + i);
            return v;
        }
        static void Ws(string s, ref int i) { while (i < s.Length && (s[i] == ' ' || s[i] == '\n' || s[i] == '\r' || s[i] == '\t' || s[i] == '\uFEFF')) i++; }
        static JV Val(string s, ref int i)
        {
            Ws(s, ref i); if (i >= s.Length) throw new FormatException("JSON: file bị cụt");
            char c = s[i];
            if (c == '{')
            {
                var o = Obj(); i++; Ws(s, ref i); if (i < s.Length && s[i] == '}') { i++; return o; }
                while (true)
                {
                    Ws(s, ref i); var k = Unquote(Tok(s, ref i)); Ws(s, ref i); if (i >= s.Length || s[i++] != ':') throw new FormatException("JSON: thiếu ':' ở vị trí " + i);
                    o.obj.Add(new KeyValuePair<string, JV>(k, Val(s, ref i))); Ws(s, ref i);
                    if (i < s.Length && s[i] == ',') { i++; continue; }
                    if (i < s.Length && s[i] == '}') { i++; return o; }
                    throw new FormatException("JSON: thiếu ',' hoặc '}' ở vị trí " + i);
                }
            }
            if (c == '[')
            {
                var a = Arr(); i++; Ws(s, ref i); if (i < s.Length && s[i] == ']') { i++; return a; }
                while (true)
                {
                    a.arr.Add(Val(s, ref i)); Ws(s, ref i);
                    if (i < s.Length && s[i] == ',') { i++; continue; }
                    if (i < s.Length && s[i] == ']') { i++; return a; }
                    throw new FormatException("JSON: thiếu ',' hoặc ']' ở vị trí " + i);
                }
            }
            if (c == '"') return new JV { kind = K.Str, raw = Tok(s, ref i) };
            int st = i; while (i < s.Length && ",]} \n\r\t".IndexOf(s[i]) < 0) i++;
            var t = s.Substring(st, i - st);
            if (t == "null") return Null;
            if (t == "true" || t == "false") return new JV { kind = K.Bool, raw = t };
            double d; if (!double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) throw new FormatException("JSON: không hiểu '" + t + "' ở vị trí " + st);
            return new JV { kind = K.Num, raw = t };
        }
        static string Tok(string s, ref int i)
        {
            if (i >= s.Length || s[i] != '"') throw new FormatException("JSON: thiếu dấu nháy ở vị trí " + i);
            int st = i++;
            while (i < s.Length && s[i] != '"') i += s[i] == '\\' ? 2 : 1;
            if (i >= s.Length) throw new FormatException("JSON: chuỗi không đóng");
            i++; return s.Substring(st, i - st);
        }
    }
}
