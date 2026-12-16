// Editor tool that generates 100% seamless matte-plastic v2 hybrid-casual 3D textures
// and cleanly slices the 3x2 production UI icon sheet into fringe-free transparent PNG sprites.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CityBlast.EditorTools
{
    public static class HybridCasualAssetGenerator
    {
        const string UiDir = "Assets/Resources/UI";

        [MenuItem("CityBlast/Generate v2 Hybrid-Casual 3D Textures")]
        public static void GenerateAll3DTextures()
        {
            Directory.CreateDirectory(UiDir);
            SaveTex("tx-wood.png", MakeWood(512));
            SaveTex("tx-brick.png", MakeBrick(512));
            SaveTex("tx-concrete.png", MakeConcrete(512));
            SaveTex("tx-steel.png", MakeSteel(512));
            SaveTex("tx-glass.png", MakeGlass(512));
            SaveTex("tx-stone.png", MakeStone(512));
            SaveTex("tx-grass.png", MakeGrass(512));
            SaveTex("tx-dirt.png", MakeDirt(512));
            SaveTex("tx-hazard.png", MakeHazard(256));
            SaveTex("tx-road.png", MakeRoad(512));
            SaveTex("tx-facade-win.png", MakeCityFacadeWindows(512));
            SaveTex("tx-target-win.png", MakeTargetFacadeWindows(512));
            AssetDatabase.Refresh();
            Debug.Log("[HybridCasualAssetGenerator] Generated all 12 seamless v2/v3 hybrid-casual 3D textures.");
        }

        static void SaveTex(string fileName, Texture2D tex)
        {
            var path = Path.Combine(UiDir, fileName);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        static Color32 Hex(string h)
        {
            ColorUtility.TryParseHtmlString(h, out var c);
            return c;
        }

        static float Hash2(int x, int y, int seed)
        {
            unchecked
            {
                int n = x * 374761393 + y * 668265263 + seed * 1442695041;
                n = (n ^ (n >> 13)) * 1274126177;
                return ((n ^ (n >> 16)) & 0x7fffffff) / (float)0x7fffffff;
            }
        }

        // 1) Clean matte honey timber planks with crisp groove seams (zero photoreal noise)
        static Texture2D MakeWood(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cBase = Hex("#D69350"), cAlt = Hex("#C98442"), cGroove = Hex("#8C5422"), cHi = Hex("#E5AB6B");
            int planks = 4;
            int ph = n / planks;
            for (int y = 0; y < n; y++)
            {
                int row = y / ph;
                int ly = y % ph;
                Color rowBase = (row % 2 == 0) ? cBase : cAlt;
                for (int x = 0; x < n; x++)
                {
                    int seamX = (x + (row % 2) * (n / 2)) % n;
                    bool grooveH = ly < 4 || ly >= ph - 3;
                    bool grooveV = seamX < 4;
                    bool hiH = ly >= 4 && ly < 8;
                    Color col = rowBase;
                    // Super subtle horizontal stylized grain band (flat-clean, zero gritty noise)
                    float wave = Mathf.Sin((y + Mathf.Sin(x * 0.025f) * 3f) * 0.24f) * 0.028f;
                    col = Color.Lerp(col, wave > 0 ? cHi : cGroove, Mathf.Abs(wave));
                    if (hiH) col = Color.Lerp(col, cHi, 0.32f);
                    if (grooveH || grooveV) col = cGroove;
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 2) Clean 2-tone terracotta toy brick grid with crisp cream mortar
        static Texture2D MakeBrick(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cA = Hex("#DF613C"), cB = Hex("#D2532F"), cC = Hex("#E87049"), cMortar = Hex("#F2E5D0"), cHi = Hex("#F08A64"), cLo = Hex("#B64222");
            int rows = 8, cols = 4;
            int rh = n / rows, cw = n / cols;
            for (int y = 0; y < n; y++)
            {
                int r = y / rh, ly = y % rh;
                int xShift = (r % 2) * (cw / 2);
                for (int x = 0; x < n; x++)
                {
                    int sx = (x + xShift) % n;
                    int c = sx / cw, lx = sx % cw;
                    bool mortar = ly < 5 || lx < 5;
                    Color col;
                    if (mortar)
                    {
                        col = cMortar;
                    }
                    else
                    {
                        float h = Hash2(c, r, 11);
                        col = h < 0.33f ? cA : h < 0.66f ? cB : cC;
                        // Subtle crisp top highlight & bottom shade inside each brick
                        if (ly >= rh - 5) col = Color.Lerp(col, cHi, 0.35f);
                        else if (ly < 9) col = Color.Lerp(col, cLo, 0.28f);
                    }
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 3) Clean matte cream architectural concrete slabs with minimal panel seams
        static Texture2D MakeConcrete(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cA = Hex("#ECE7DC"), cB = Hex("#E4DFD2"), cSeam = Hex("#C6C0B2"), cHi = Hex("#F7F4EC");
            int cells = 2;
            int cs = n / cells;
            for (int y = 0; y < n; y++)
            {
                int r = y / cs, ly = y % cs;
                for (int x = 0; x < n; x++)
                {
                    int c = x / cs, lx = x % cs;
                    Color col = ((r + c) % 2 == 0) ? cA : cB;
                    bool seam = ly < 4 || lx < 4;
                    bool hi = (ly >= 4 && ly < 8) || (lx >= 4 && lx < 8);
                    if (hi) col = Color.Lerp(col, cHi, 0.45f);
                    if (seam) col = cSeam;
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 4) Clean flat-shaded slate steel girder with subtle flange border & crisp rivets
        static Texture2D MakeSteel(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cBody = Hex("#47586A"), cWeb = Hex("#3A4959"), cHi = Hex("#6C8299"), cDark = Hex("#2B3744");
            int band = n / 6;
            for (int y = 0; y < n; y++)
            {
                bool flange = y < band || y >= n - band;
                bool ridge = (y >= band && y < band + 5) || (y >= n - band - 5 && y < n - band);
                for (int x = 0; x < n; x++)
                {
                    Color col = flange ? cBody : cWeb;
                    if (y >= n - band && y < n - band + 5) col = cHi;
                    if (y < 4 || y >= n - 4) col = cDark;
                    if (ridge) col = cDark;
                    // Crisp circular rivets along flanges
                    int rx = (x % 64) - 32;
                    int ry1 = y - (band / 2);
                    int ry2 = y - (n - band / 2);
                    if (rx * rx + ry1 * ry1 < 49 || rx * rx + ry2 * ry2 < 49) col = cHi;
                    else if (rx * rx + (ry1 + 2) * (ry1 + 2) < 56 || rx * rx + (ry2 + 2) * (ry2 + 2) < 56) col = cDark;
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 5) Iconic 2-tone sky-blue window glass with diagonal white reflection slash
        static Texture2D MakeGlass(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cFrame = Hex("#D8E2EC"), cFrameDark = Hex("#9FB3C8"), cGlass1 = Hex("#49B4FF"), cGlass2 = Hex("#69C7FF"), cSlash = Hex("#BCE7FF");
            int panes = 2, ps = n / panes;
            for (int y = 0; y < n; y++)
            {
                int ly = y % ps;
                for (int x = 0; x < n; x++)
                {
                    int lx = x % ps;
                    int pad = 16;
                    Color col;
                    if (lx < pad || lx >= ps - pad || ly < pad || ly >= ps - pad)
                    {
                        col = (lx < 4 || ly < 4) ? cFrameDark : cFrame;
                    }
                    else
                    {
                        float grad = (float)ly / ps;
                        col = Color.Lerp(cGlass1, cGlass2, grad);
                        // Crisp clean diagonal reflection stripes
                        int diag = lx + ly;
                        if ((diag > ps - 34 && diag < ps - 10) || (diag > ps + 6 && diag < ps + 20))
                            col = cSlash;
                    }
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 6) Clean stylized cut stone blocks
        static Texture2D MakeStone(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cA = Hex("#BCC2CB"), cB = Hex("#B0B7C1"), cC = Hex("#C6CCD4"), cSeam = Hex("#8E96A3"), cHi = Hex("#DCE1E8");
            int rows = 4, cols = 2, rh = n / rows, cw = n / cols;
            for (int y = 0; y < n; y++)
            {
                int r = y / rh, ly = y % rh;
                int shift = (r % 2) * (cw / 2);
                for (int x = 0; x < n; x++)
                {
                    int sx = (x + shift) % n;
                    int c = sx / cw, lx = sx % cw;
                    if (ly < 5 || lx < 5) { px[y * n + x] = cSeam; continue; }
                    float h = Hash2(c, r, 23);
                    Color col = h < 0.33f ? cA : h < 0.66f ? cB : cC;
                    if (ly >= rh - 5) col = Color.Lerp(col, cHi, 0.4f);
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 7) Warm natural sage park grass (desaturated matte diorama tone — zero neon green!)
        static Texture2D MakeGrass(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cA = Hex("#84B85B"), cB = Hex("#7CB053");
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float w = 0.5f + 0.5f * Mathf.Sin(x * 0.0245f) * Mathf.Cos(y * 0.0245f);
                    px[y * n + x] = Color.Lerp(cA, cB, w * 0.25f);
                }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 8) Warm tactile sandy demolition pad (#E5C98E) with subtle dust & pebble variation
        static Texture2D MakeDirt(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color cA = Hex("#E5C98E"), cB = Hex("#DAB97B"), cPeb = Hex("#C2A268");
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float w = 0.5f + 0.5f * Mathf.Sin(x * 0.0368f + Mathf.Cos(y * 0.0245f)) * Mathf.Cos(y * 0.0368f);
                    Color col = Color.Lerp(cA, cB, w * 0.45f);
                    if (Hash2(x / 6, y / 6, 41) > 0.985f) col = Color.Lerp(col, cPeb, 0.5f);
                    px[y * n + x] = col;
                }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 9) Crisp yellow & dark-navy hazard curb stripes
        static Texture2D MakeHazard(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color yel = Hex("#FFD02E"), blk = Hex("#222B38");
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    bool stripe = (((x + y) / 32) % 2) == 0;
                    px[y * n + x] = stripe ? yel : blk;
                }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 10) Clean flat low-poly asphalt road with crisp white center dashes
        static Texture2D MakeRoad(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color asphalt = Hex("#5D6673"), curb = Hex("#CFD5DE"), dash = Hex("#F8FAFC");
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Color col = asphalt;
                    if (x < 28 || x >= n - 28) col = curb;
                    else if (Mathf.Abs(x - n / 2) < 9 && (y % 128) < 68) col = dash;
                    px[y * n + x] = col;
                }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 11) Clean modular low-poly background building window facade (white wall + crisp sky-blue windows)
        // Tinted per background building via MaterialPropertyBlock / Material.color!
        static Texture2D MakeCityFacadeWindows(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color wall = Hex("#FFFFFF"), ledge = Hex("#E3E7EE"), winA = Hex("#4DAEF2"), winB = Hex("#79CCFF"), frame = Hex("#D6DCE6");
            int cols = 4, rows = 4, cw = n / cols, rh = n / rows;
            for (int y = 0; y < n; y++)
            {
                int ly = y % rh;
                for (int x = 0; x < n; x++)
                {
                    int lx = x % cw;
                    Color col = (ly < 8) ? ledge : wall;
                    int wx0 = 26, wx1 = cw - 26, wy0 = 24, wy1 = rh - 24;
                    if (lx >= wx0 && lx < wx1 && ly >= wy0 && ly < wy1)
                    {
                        if (lx < wx0 + 6 || lx >= wx1 - 6 || ly < wy0 + 6 || ly >= wy1 - 6) col = frame;
                        else
                        {
                            int d = (lx - wx0) + (ly - wy0);
                            col = (d > 48 && d < 66) ? winB : winA;
                        }
                    }
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // 12) Architectural recessed dark-teal framed window facade for target building upper walls (matching Demo v2!)
        static Texture2D MakeTargetFacadeWindows(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            Color wall = Hex("#EDE6D6"), slab = Hex("#D8D0C0"), sill = Hex("#C6BDAE"), frame = Hex("#2F485E"), glassA = Hex("#3A89B8"), glassB = Hex("#5BAAD6"), shine = Hex("#A2DCF7");
            int cols = 2, rows = 2, cw = n / cols, rh = n / rows;
            for (int y = 0; y < n; y++)
            {
                int ly = y % rh;
                for (int x = 0; x < n; x++)
                {
                    int lx = x % cw;
                    Color col = (ly < 14 || ly >= rh - 12) ? slab : wall;
                    int wx0 = 26, wx1 = cw - 26, wy0 = 34, wy1 = rh - 30;
                    if (lx >= wx0 - 6 && lx < wx1 + 6 && ly >= wy0 - 10 && ly < wy0) col = sill;
                    else if (lx >= wx0 && lx < wx1 && ly >= wy0 && ly < wy1)
                    {
                        bool outerF = lx < wx0 + 12 || lx >= wx1 - 12 || ly < wy0 + 12 || ly >= wy1 - 12;
                        bool mullion = Mathf.Abs(lx - (wx0 + wx1) / 2) < 5;
                        if (outerF || mullion) col = frame;
                        else
                        {
                            float g = (float)(ly - wy0) / (wy1 - wy0);
                            col = Color.Lerp(glassA, glassB, g);
                            int diag = (lx - wx0) + (ly - wy0);
                            if (diag > 95 && diag < 122) col = shine;
                        }
                    }
                    px[y * n + x] = col;
                }
            }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // ------------------------------------------------------------------ Slice 3x2 icon sheet cleanly
        public static void SliceIconSheet(string sourceJpgPath)
        {
            if (!File.Exists(sourceJpgPath)) { Debug.LogError("Missing icon sheet: " + sourceJpgPath); return; }
            var bytes = File.ReadAllBytes(sourceJpgPath);
            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            src.LoadImage(bytes);

            string[,] names =
            {
                { "ic-shop-stall.png", "ic-chest.png", "ic-tasks.png" },
                { "ic-daily.png", "ic-boosts.png", "ic-check-medal.png" }
            };

            int cellW = src.width / 3;
            int cellH = src.height / 2;

            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    // Note: Texture2D y=0 is bottom; row 0 is top row!
                    int x0 = c * cellW;
                    int y0 = (1 - r) * cellH;
                    var sub = ExtractIconWithFloodFillAlpha(src, x0, y0, cellW, cellH, 256);
                    SaveTex(names[r, c], sub);
                }
            }
            Object.DestroyImmediate(src);
            AssetDatabase.Refresh();
            Debug.Log("[HybridCasualAssetGenerator] Sliced 6 transparent production UI icons cleanly.");
        }

        static Texture2D ExtractIconWithFloodFillAlpha(Texture2D src, int x0, int y0, int w, int h, int outSize)
        {
            var pix = src.GetPixels(x0, y0, w, h);
            var isBg = new bool[w * h];
            var q = new Queue<int>();

            bool IsNearWhite(Color c) { return c.r > 0.87f && c.g > 0.87f && c.b > 0.87f && Mathf.Abs(c.r - c.g) < 0.08f && Mathf.Abs(c.g - c.b) < 0.08f; }

            // Seed flood fill from all 4 cell borders
            for (int x = 0; x < w; x++)
            {
                int i1 = x, i2 = (h - 1) * w + x;
                if (IsNearWhite(pix[i1])) { isBg[i1] = true; q.Enqueue(i1); }
                if (IsNearWhite(pix[i2])) { isBg[i2] = true; q.Enqueue(i2); }
            }
            for (int y = 0; y < h; y++)
            {
                int i1 = y * w, i2 = y * w + (w - 1);
                if (!isBg[i1] && IsNearWhite(pix[i1])) { isBg[i1] = true; q.Enqueue(i1); }
                if (!isBg[i2] && IsNearWhite(pix[i2])) { isBg[i2] = true; q.Enqueue(i2); }
            }

            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };
            while (q.Count > 0)
            {
                int idx = q.Dequeue();
                int cx = idx % w, cy = idx / w;
                for (int d = 0; d < 4; d++)
                {
                    int nx = cx + dx[d], ny = cy + dy[d];
                    if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
                    int ni = ny * w + nx;
                    if (!isBg[ni] && IsNearWhite(pix[ni])) { isBg[ni] = true; q.Enqueue(ni); }
                }
            }

            // Compute tight bounding box of foreground + soft 1px edge de-fringe
            int minX = w, minY = h, maxX = -1, maxY = -1;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (isBg[i]) { pix[i] = new Color(0, 0, 0, 0); continue; }
                    // Soften white halo on pixels directly touching background
                    bool touchesBg = (x > 0 && isBg[i - 1]) || (x < w - 1 && isBg[i + 1]) || (y > 0 && isBg[i - w]) || (y < h - 1 && isBg[i + w]);
                    if (touchesBg)
                    {
                        float lum = (pix[i].r + pix[i].g + pix[i].b) / 3f;
                        if (lum > 0.62f) pix[i].a = Mathf.Clamp01((0.92f - lum) / 0.30f);
                    }
                    if (pix[i].a > 0.08f)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < minX || maxY < minY) { minX = 0; minY = 0; maxX = w - 1; maxY = h - 1; }

            int bw = maxX - minX + 1, bh = maxY - minY + 1;
            int side = Mathf.Max(bw, bh);
            int pad = Mathf.Max(6, Mathf.RoundToInt(side * 0.06f));
            int sq = side + pad * 2;

            var cropped = new Texture2D(sq, sq, TextureFormat.RGBA32, false);
            var clear = new Color[sq * sq];
            int ox = (sq - bw) / 2, oy = (sq - bh) / 2;
            for (int y = 0; y < bh; y++)
                for (int x = 0; x < bw; x++)
                    clear[(oy + y) * sq + (ox + x)] = pix[(minY + y) * w + (minX + x)];
            cropped.SetPixels(clear);
            cropped.Apply();

            // Bilinear downscale to crisp 256x256
            var rt = RenderTexture.GetTemporary(outSize, outSize, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(cropped, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var res = new Texture2D(outSize, outSize, TextureFormat.RGBA32, false);
            res.ReadPixels(new Rect(0, 0, outSize, outSize), 0, 0);
            res.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(cropped);
            return res;
        }
    }
}
