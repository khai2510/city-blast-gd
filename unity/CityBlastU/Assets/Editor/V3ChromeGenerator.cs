// Generates razor-sharp vector-quality 9-slice UI chrome sprites, pure-white UI glyphs, map nodes,
// radiant sunburst rays, and clean cutout icons/plates matching every Approved Design Demo element-for-element!
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CityBlast.EditorTools
{
    public static class V3ChromeGenerator
    {
        const string UiDir = "Assets/Resources/UI";
        const string HomeDir = "Assets/Resources/Home";

        static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

        static void Save(string dir, string name, Texture2D t)
        {
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, name), t.EncodeToPNG());
            Object.DestroyImmediate(t);
        }

        // Signed distance to a rounded box centered at (0,0) with half-extents (bx, by) and corner radius r
        static float SdRoundedBox(float px, float py, float bx, float by, float r)
        {
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        static float SdSegment(float px, float py, float ax, float ay, float bx, float by)
        {
            float pax = px - ax, pay = py - ay;
            float bax = bx - ax, bay = by - ay;
            float denom = bax * bax + bay * bay;
            float h = denom > 1e-6f ? Mathf.Clamp01((pax * bax + pay * bay) / denom) : 0f;
            float dx = pax - bax * h, dy = pay - bay * h;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        static float s_aa = 1f;
        static float SmoothAlpha(float d)
        {
            float t = Mathf.Clamp01(0.5f - d * s_aa / 2.9f);
            return t * t * (3f - 2f * t);
        }

        // Builds a crisp cartoon glossy rounded-rect / capsule with optional outer stroke, inner bevel, top highlight, bottom shade
        static Texture2D MakeRoundedChrome(int w, int h, float radius, float borderPx, float bevelPx,
            Color topCol, Color botCol, Color borderCol, Color hiCol, Color shadeCol, bool glossBand = true, bool bottomFlush = false)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 2f, by = h * 0.5f - 2f;

            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01(y / Mathf.Max(1f, h - 1)); // 0 bottom -> 1 top
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx;
                    float ry = y - cy;
                    float useR = (bottomFlush && ry < 0f) ? 2f : radius;
                    float dOuter = SdRoundedBox(rx, ry, bx, by, useR);
                    float aOuter = SmoothAlpha(dOuter);
                    if (aOuter <= 0.002f) { px[iy * W + ix] = Color.clear; continue; }

                    float dInner = dOuter + borderPx;
                    Color fill = Color.Lerp(botCol, topCol, ny);

                    // Top inner bevel highlight & deep chunky 3D bottom lip
                    if (bevelPx > 0.5f)
                    {
                        float bottomLip = Mathf.Clamp01((bevelPx - (y - borderPx)) / bevelPx);
                        if (!bottomFlush && bottomLip > 0f && dInner < 0f)
                            fill = Color.Lerp(fill, shadeCol, bottomLip * 0.78f);

                        float topLip = Mathf.Clamp01((bevelPx * 0.75f - ((h - 1 - y) - borderPx)) / (bevelPx * 0.75f));
                        if (topLip > 0f && dInner < 0f)
                            fill = Color.Lerp(fill, hiCol, topLip * 0.62f);
                    }

                    // Soft glossy top pill shine
                    if (glossBand && ny > 0.54f && dInner < -bevelPx * 0.45f)
                    {
                        float g = Mathf.SmoothStep(0.54f, 0.88f, ny);
                        fill = Color.Lerp(fill, hiCol, g * 0.30f);
                    }

                    float borderMix = borderPx > 0.1f ? Mathf.Clamp01(0.5f + dInner * 0.9f * s_aa) : 0f;
                    Color c = Color.Lerp(fill, borderCol, borderMix);
                    c.a *= aOuter;
                    px[iy * W + ix] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        [MenuItem("CityBlast/Generate v3 Pixel-Accurate UI Chrome Sprites")]
        public static void GenerateAllUiChrome()
        {
            // 1. Glossy sky-blue rounded-square (Home 4 side buttons + Settings + Gameplay Boosters — true rounded square!)
            Save(UiDir, "ui-sq-blue.png", MakeRoundedChrome(160, 160, 28f, 5.5f, 11f,
                Hex("#54C2FF"), Hex("#1E76EA"), Hex("#143061"), Hex("#A8E6FF"), Hex("#124899"), glossBand: true));

            // 2. Glossy sky-blue Area pill (Home top-left "AREA 1 · 5/10")
            Save(UiDir, "ui-pill-area.png", MakeRoundedChrome(280, 92, 42f, 4.5f, 8f,
                Hex("#4FB8FF"), Hex("#1F73E3"), Hex("#143061"), Hex("#A8E6FF"), Hex("#144C9E"), glossBand: true));

            // 3. Soft warm-cream coin pill
            Save(UiDir, "ui-pill-cream.png", MakeRoundedChrome(280, 92, 42f, 3f, 7f,
                Hex("#FFFDF5"), Hex("#F6E9C8"), Hex("#D6C39A"), Color.white, Hex("#DFC99A"), glossBand: false));

            // 4. Embedded glossy green "+" button
            Save(UiDir, "ui-btn-plus.png", MakeRoundedChrome(96, 96, 22f, 4f, 7f,
                Hex("#62E84B"), Hex("#2DB526"), Hex("#165912"), Hex("#B8FF9E"), Hex("#1E8219"), glossBand: true));

            // 5. Flat edge-to-edge dark-navy bottom tab bar
            Save(UiDir, "ui-tabbar-flat.png", MakeFlatTabBar(64, 144));

            // 6. Bottom-flush warm golden-yellow rounded-top active tab (26px smooth corner radius + top sheen)
            Save(UiDir, "ui-tab-on-gold.png", MakeRoundedChrome(180, 160, 34f, 4.5f, 10f,
                Hex("#FFE85C"), Hex("#F5A614"), Hex("#B86E05"), Hex("#FFF9C9"), Hex("#D18108"), glossBand: true, bottomFlush: true));

            // 7. Pill-rounded glossy 3D green CTA with chunky metallic gold bevel frame (matches Demo 01f & 02!)
            Save(UiDir, "ui-btn-play-green.png", MakePlayGreenGoldBtn(440, 148));

            // 8. Notched overlapping golden ribbon tab reading "PLAY"
            Save(UiDir, "ui-badge-play-tab.png", MakeNotchedPlayTab(240, 68));
            Save(UiDir, "ui-badge-value-red.png", MakeRoundedChrome(240, 72, 22f, 4.5f, 7f,
                Hex("#FF5B3B"), Hex("#D91E18"), Hex("#700C08"), Hex("#FFB8A8"), Hex("#99110E"), glossBand: true));

            // 9. Curved joyful upward-arched 3D ribbons (Golden-Orange + Crimson-Red for Lose modal!)
            Save(UiDir, "ui-ribbon-wide.png", MakeWideRibbon(640, 176, Hex("#FFCF45"), Hex("#F78914"), Hex("#D65906"), Hex("#B54103"), Hex("#732601"), Hex("#FFF4B8"), Hex("#632402")));
            Save(UiDir, "ui-ribbon-red.png", MakeWideRibbon(640, 176, Hex("#FF6852"), Hex("#E82E25"), Hex("#BA1816"), Hex("#8F1010"), Hex("#590707"), Hex("#FFC0B5"), Hex("#520909")));

            // 10. Chunky 3D beveled modal card & Shop cards (standard + warm-gold featured bundle/gift highlight!)
            Save(UiDir, "ui-panel-clean.png", MakeRoundedChrome(256, 256, 32f, 11.5f, 11f,
                Hex("#FFFDF7"), Hex("#FAF2DE"), Hex("#173166"), Color.white, Hex("#DFD3B6"), glossBand: false));
            Save(UiDir, "ui-card-shop.png", MakeRoundedChrome(256, 256, 28f, 7f, 14f,
                Hex("#FFFDF8"), Hex("#F5F0E1"), Hex("#1A3569"), Color.white, Hex("#CBD6E8"), glossBand: false));
            Save(UiDir, "ui-card-shop-gold.png", MakeRoundedChrome(256, 256, 28f, 8f, 14f,
                Hex("#FFFBE6"), Hex("#FFE9A8"), Hex("#B86B08"), Color.white, Hex("#E5B95C"), glossBand: false));

            // 11. Crisp recessed soft ice-blue + warm cream-gold tile + coaching tip callout + concentric gameplay dock + amber price pill
            Save(UiDir, "ui-pill-ice.png", MakeRoundedChrome(220, 124, 20f, 3.5f, 5f,
                Hex("#EDF6FC"), Hex("#DFEEF9"), Hex("#A6C2D9"), Color.white, Hex("#BDD5E8"), glossBand: false));
            Save(UiDir, "ui-tile-gold.png", MakeRoundedChrome(160, 160, 22f, 3.5f, 5f,
                Hex("#FFF7DC"), Hex("#FCEBB5"), Hex("#DFAF4E"), Color.white, Hex("#E8C46D"), glossBand: false));
            Save(UiDir, "ui-tip-warm.png", MakeRoundedChrome(260, 88, 22f, 3.5f, 4f,
                Hex("#FFF8E3"), Hex("#FCEFD0"), Hex("#DFBA6A"), Color.white, Hex("#EAD296"), glossBand: false));
            Save(UiDir, "ui-dock-gameplay.png", MakeRoundedChrome(320, 132, 34f, 4.5f, 7f,
                Hex("#314A78"), Hex("#1A2C4F"), Hex("#0C1833"), Hex("#5776AB"), Hex("#111D38"), glossBand: false));
            Save(UiDir, "ui-pill-price-amber.png", MakeRoundedChrome(180, 76, 20f, 3f, 4f,
                Hex("#B85804"), Hex("#8F3E02"), Hex("#692B01"), Hex("#D67113"), Hex("#6E2D01"), glossBand: false));
            Save(UiDir, "ui-btn-danger-outline.png", MakeRoundedChrome(320, 96, 24f, 5f, 5f,
                Hex("#FFF4F4"), Hex("#FFE3E3"), Hex("#D6302B"), Color.white, Hex("#F2B8B5"), glossBand: false));
            Save(UiDir, "ui-pill-dark-trans.png", MakeRoundedChrome(280, 84, 38f, 3.5f, 4f,
                new Color(0.11f, 0.19f, 0.35f, 0.86f), new Color(0.07f, 0.13f, 0.25f, 0.88f), new Color(0.32f, 0.48f, 0.72f, 0.90f),
                new Color(0.45f, 0.62f, 0.88f, 0.35f), new Color(0.04f, 0.08f, 0.16f, 0.88f), glossBand: false));
            // U-250(1): Flat, muted, zero-gloss status pill for "New Levels Soon" past last level (distinct from glossy Play / Settings / Daily buttons)
            Save(UiDir, "ui-pill-soon-flat.png", MakeRoundedChrome(280, 72, 34f, 2.0f, 0f,
                new Color(0.16f, 0.24f, 0.38f, 0.78f), new Color(0.13f, 0.20f, 0.32f, 0.82f), new Color(0.60f, 0.72f, 0.88f, 0.48f),
                Color.clear, Color.clear, glossBand: false));

            // 12. Dark-navy sleek progress bar track + PURE WHITE glossy fill
            Save(UiDir, "ui-bar-track-dark.png", MakeRoundedChrome(320, 64, 28f, 4.5f, 7f,
                Hex("#1A2E57"), Hex("#243E73"), Hex("#0D1C3D"), Hex("#36548F"), Hex("#0F1F42"), glossBand: false));
            Save(UiDir, "ui-bar-fill-white.png", MakeRoundedChrome(240, 52, 22f, 0f, 6f,
                Color.white, new Color(0.86f, 0.88f, 0.90f, 1f), Color.clear, Color.white, new Color(0.75f, 0.78f, 0.82f, 1f), glossBand: true));

            // 13. Glossy golden-orange rounded-rect ("CLAIM 2x", "FREE", "+1 TNT") with deep 3D lip
            Save(UiDir, "ui-btn-gold-rect.png", MakeRoundedChrome(320, 116, 28f, 5.5f, 14f,
                Hex("#FFDA45"), Hex("#F28811"), Hex("#7D3902"), Hex("#FFF6BA"), Hex("#BD5C04"), glossBand: true));

            // 14. Chunky glossy emerald-green rounded-rect ("NEXT LEVEL >", "DONE", "TRY AGAIN", Shop Buy)
            Save(UiDir, "ui-btn-green-rect.png", MakeRoundedChrome(360, 124, 28f, 5.5f, 14f,
                Hex("#62ED4E"), Hex("#22AD2E"), Hex("#125918"), Hex("#BAFFB0"), Hex("#15781D"), glossBand: true));

            // 15. Punchy opaque glossy red rounded-rect ("DETONATE!") + warm muted red-slate inactive state
            Save(UiDir, "ui-btn-red-rect.png", MakeRoundedChrome(340, 118, 28f, 5.5f, 14f,
                Hex("#FF5B3B"), Hex("#DB241A"), Hex("#6B0E0A"), Hex("#FFB0A0"), Hex("#96140E"), glossBand: true));
            Save(UiDir, "ui-btn-red-dim.png", MakeRoundedChrome(340, 118, 28f, 5.5f, 12f,
                Hex("#7888A0"), Hex("#526078"), Hex("#242E40"), Hex("#9AA9C2"), Hex("#3A465C"), glossBand: false));

            // 16. Dark-slate rounded-square + circular red close X + dark-slate HUD capsule
            Save(UiDir, "ui-btn-sq-navy.png", MakeRoundedChrome(144, 144, 28f, 5.5f, 12f,
                Hex("#3E5B8C"), Hex("#1E3259"), Hex("#0D1A36"), Hex("#6E90C7"), Hex("#13203B"), glossBand: true));
            Save(UiDir, "ui-btn-close-red.png", MakeMapNode(128, Hex("#FF6857"), Hex("#D6221C"), Hex("#FF9E94"), Hex("#690E0B"), false));
            Save(UiDir, "ui-pill-hud-dark.png", MakeRoundedChrome(240, 84, 38f, 4.5f, 7f,
                Hex("#344D7A"), Hex("#1B2D50"), Hex("#0D1933"), Hex("#5776AB"), Hex("#111E38"), glossBand: false));

            // 17. Glossy 3D Dome City Map nodes (NO flat white outer ring! Opaque metallic silver locked orb!)
            Save(UiDir, "ui-node-done.png", MakeMapNode(168, Hex("#6FD4FF"), Hex("#166EE0"), Hex("#9AE5FF"), Hex("#122D5E"), false));
            Save(UiDir, "ui-node-cur.png", MakeMapNode(196, Hex("#6DF550"), Hex("#1AA824"), Hex("#FFD93B"), Hex("#7D4704"), true));
            Save(UiDir, "ui-node-lock.png", MakeMapNode(168, Hex("#BDC8D6"), Hex("#69788C"), Hex("#DCE4EE"), Hex("#323C4A"), false));
            Save(UiDir, "ui-pill-node-label.png", MakeRoundedChrome(220, 62, 26f, 4.5f, 4f,
                Color.white, Hex("#F1F6FC"), Hex("#173363"), Color.white, Hex("#D5E0ED"), glossBand: false));
            Save(UiDir, "ui-btn-back-blue.png", MakeMapNode(144, Hex("#6FD4FF"), Hex("#186FE0"), Hex("#9CE5FF"), Hex("#122D5E"), false));
            Save(UiDir, "ic-coin-gold.png", MakeBrightGoldCoin(128));
            Save(UiDir, "ui-shop-bg.png", MakeShopBackdrop(512, 852));

            // 18. Radiant golden sunburst rays (U-284(D): 1024px soft-edged HD) + 4-point cartoon sparkle + semantic badges
            Save(UiDir, "fx-sunburst-rays.png", MakeSunburst(1024));
            Save(UiDir, "fx-sparkle-4pt.png", MakeSparkle4Pt(96));
            Save(UiDir, "ui-dot-red.png", MakeCircleBadge(96, Hex("#FF594A"), Hex("#D91E18"), Color.white, Hex("#7A0F0C")));
            Save(UiDir, "ui-badge-stock-navy.png", MakeCircleBadge(96, Hex("#2E4B80"), Hex("#14264A"), Color.white, Hex("#0C1833")));
            Save(UiDir, "ui-badge-stock-green.png", MakeCircleBadge(96, Hex("#62ED4E"), Hex("#1FA828"), Color.white, Hex("#125918")));
            Save(UiDir, "ui-badge-check-green.png", MakeCheckBadge(96));
            Save(UiDir, "ui-notch-green.png", MakeRoundedChrome(32, 96, 14f, 4f, 3f,
                Hex("#6BFF7B"), Hex("#24D448"), Hex("#0D471A"), Color.white, Hex("#169930"), glossBand: false));

            // 19. Crisp pure-white vector UI icons (U-314: 192x192 smooth SDF anti-aliased)
            Save(UiDir, "ui-ic-white-pause.png", MakePauseIcon(192));
            Save(UiDir, "ui-ic-white-chevron.png", MakeChevronIcon(192, false));
            Save(UiDir, "ui-ic-white-back.png", MakeChevronIcon(192, true));
            Save(UiDir, "ui-ic-white-play.png", MakeVideoPlayIcon(192));
            Save(UiDir, "ui-ic-white-playtri.png", MakePlayTriangleIcon(192));
            Save(UiDir, "ui-ic-white-home.png", MakeWhiteHomeIcon(192));
            Save(UiDir, "ui-ic-white-gear.png", MakeWhiteGearIcon(192));
            Save(UiDir, "ui-ic-white-plus.png", MakePlusIcon(192));
            Save(UiDir, "ui-ic-white-x.png", MakeXIcon(192));
            Save(UiDir, "ui-ic-white-eye.png", MakeEyeIcon(192));
            Save(UiDir, "ui-ic-white-reset.png", MakeResetIcon(192));
            Save(UiDir, "ui-ic-white-bulb.png", MakeBulbIcon(192));
            Save(UiDir, "ui-ic-white-sound.png", MakeSpeakerIcon(192));
            Save(UiDir, "ui-ic-white-music.png", MakeMusicIcon(192));
            Save(UiDir, "ui-ic-white-shield.png", MakeShieldIcon(192));
            Save(UiDir, "ui-ic-white-crack.png", MakeCrackIcon(192));
            Save(UiDir, "ui-ic-white-warn.png", MakeWarnIcon(192));
            Save(UiDir, "ui-ic-white-motion.png", MakeMotionIcon(192));

            WriteHardBossChrome();
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated all pixel-accurate v3 UI chrome & icon sprites!");
        }

        static void WriteHardBossChrome()
        {
            // Hard (#7A2BC4 / #2A0B4D) & Boss (U-250(2) red-orange #F2633D -> #CE2C19 / #6B1209 matching PreLevel Boss card) HUD LV pills and Map dome nodes
            Save(UiDir, "ui-pill-hud-hard.png", MakeRoundedChrome(240, 84, 38f, 4.5f, 7f,
                Hex("#A86BF0"), Hex("#7A2BC4"), Hex("#2A0B4D"), Hex("#D9B8FF"), Hex("#4E1784"), glossBand: true));
            Save(UiDir, "ui-pill-hud-boss.png", MakeRoundedChrome(240, 84, 38f, 4.5f, 7f,
                Hex("#F2633D"), Hex("#CE2C19"), Hex("#6B1209"), Hex("#FFA88A"), Hex("#991B0E"), glossBand: true));

            Save(UiDir, "ui-node-hard.png", MakeMapNode(168, Hex("#B57CF5"), Hex("#7A2BC4"), Hex("#DFC2FF"), Hex("#2A0B4D"), false));
            Save(UiDir, "ui-node-hard-cur.png", MakeMapNode(196, Hex("#B57CF5"), Hex("#7A2BC4"), Hex("#FFD93B"), Hex("#2A0B4D"), true));
            // U-251(2): synchronize Boss map nodes & Boss CTA pill to C.Boss red-orange (#E04528 / #6B1209) with gold accents
            Save(UiDir, "ui-node-boss.png", MakeMapNode(168, Hex("#F87046"), Hex("#CE2C19"), Hex("#FFD6A8"), Hex("#6B1209"), false));
            Save(UiDir, "ui-node-boss-cur.png", MakeMapNode(196, Hex("#F87046"), Hex("#CE2C19"), Hex("#FFD93B"), Hex("#6B1209"), true));
            Save(UiDir, "btn-boss.png", MakeBossCtaBtn(354, 162));
        }

        // U-251(2): Glossy 3D red-orange Boss CTA matching btn-hard.png geometry (354x162, 9-slice 81,0,81,0) & C.Boss palette with chunky gold bevel
        static Texture2D MakeBossCtaBtn(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 2.5f, by = h * 0.5f - 2.5f;
            float pillR = by;
            Color outerEdge = Hex("#6B1209"), innerEdge = Hex("#6B1209");
            Color goldHi = Hex("#FFF399"), goldMid = Hex("#F5B82E"), goldLo = Hex("#B86D06");
            Color bTop = Hex("#F46A40"), bBot = Hex("#C42616"), bHi = Hex("#FFAE8E"), bLo = Hex("#8A160A");

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float d0 = SdRoundedBox(x - cx, y - cy, bx, by, pillR);
                    float a = SmoothAlpha(d0);
                    if (a <= 0.002f) { px[y * w + x] = Color.clear; continue; }

                    Color goldCol = ny > 0.56f ? Color.Lerp(goldMid, goldHi, (ny - 0.56f) / 0.44f) : Color.Lerp(goldLo, goldMid, ny / 0.56f);
                    Color bodyCol = Color.Lerp(bBot, bTop, ny);
                    if (ny > 0.50f)
                    {
                        float hiT = Mathf.Clamp01((ny - 0.50f) / 0.44f);
                        hiT = hiT * hiT * (3f - 2f * hiT);
                        bodyCol = Color.Lerp(bodyCol, bHi, hiT * 0.34f);
                    }
                    if (y < 40)
                    {
                        float loT = Mathf.Clamp01((40f - y) / 40f);
                        loT = loT * loT * (3f - 2f * loT);
                        bodyCol = Color.Lerp(bodyCol, bLo, loT * 0.46f);
                    }

                    float mBodyToInner = Mathf.Clamp01(0.5f + (d0 + 17.5f) * 0.9f);
                    float mInnerToGold = Mathf.Clamp01(0.5f + (d0 + 14.0f) * 0.9f);
                    float mGoldToOuter = Mathf.Clamp01(0.5f + (d0 + 3.2f) * 0.9f);
                    Color c = Color.Lerp(bodyCol, innerEdge, mBodyToInner);
                    c = Color.Lerp(c, goldCol, mInnerToGold);
                    c = Color.Lerp(c, outerEdge, mGoldToOuter);
                    c.a = a;
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        [MenuItem("CityBlast/Generate Hard & Boss UI Chrome Sprites")]
        public static void GenerateHardBossChrome()
        {
            WriteHardBossChrome();
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated 6 Hard & Boss v3 UI chrome sprites!");
        }

        static Texture2D MakeFlatTabBar(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color topLine = Hex("#5384C7"), topCol = Hex("#243E73"), botCol = Hex("#172A54"), stroke = Hex("#0D1B3B");
            for (int y = 0; y < h; y++)
            {
                Color c;
                if (y >= h - 4) c = stroke;
                else if (y >= h - 10) c = topLine;
                else c = Color.Lerp(botCol, topCol, (float)y / (h - 10));
                for (int x = 0; x < w; x++) px[y * w + x] = c;
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Pill-rounded glossy 3D emerald-green CTA with chunky metallic gold bevel frame (exact match to Demo 01f & 02!)
        static Texture2D MakePlayGreenGoldBtn(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 3f, by = h * 0.5f - 3f;
            float pillR = by * 0.94f; // smooth pill ends matching Demo 01f!
            Color ink = Hex("#154512"), goldHi = Hex("#FFF499"), goldMid = Hex("#F7BA1C"), goldLo = Hex("#B86B06");
            Color gTop = Hex("#6BF252"), gBot = Hex("#1FA828"), gHi = Hex("#CCFFC0"), gLo = Hex("#127518");

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float d0 = SdRoundedBox(x - cx, y - cy, bx, by, pillR);
                    float a = SmoothAlpha(d0);
                    if (a <= 0.002f) { px[y * w + x] = Color.clear; continue; }

                    Color goldCol = ny > 0.58f ? Color.Lerp(goldMid, goldHi, (ny - 0.58f) / 0.42f) : Color.Lerp(goldLo, goldMid, ny / 0.58f);
                    Color greenCol = Color.Lerp(gBot, gTop, ny);
                    // Crisp glossy upper pill specular band + deep 3D bottom lip
                    if (ny > 0.54f) greenCol = Color.Lerp(greenCol, gHi, Mathf.SmoothStep(0.54f, 0.88f, ny) * 0.40f);
                    if (y < 36) greenCol = Color.Lerp(greenCol, gLo, (36f - y) / 36f * 0.55f);

                    float mGreenToGold = Mathf.Clamp01(0.5f + (d0 + 16.5f) * 0.9f);
                    float mGoldToInk = Mathf.Clamp01(0.5f + (d0 + 5.0f) * 0.9f);
                    Color c = Color.Lerp(greenCol, goldCol, mGreenToGold);
                    c = Color.Lerp(c, ink, mGoldToInk);
                    c.a = a;
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Notched golden ribbon tab reading "PLAY" (tapered ribbon ends + crisp warm-brown outline!)
        static Texture2D MakeNotchedPlayTab(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            Color top = Hex("#FFE866"), bot = Hex("#F2A814"), hi = Hex("#FFF9C4"), stroke = Hex("#7A4304");
            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                float halfW = w * 0.5f - 3f;
                // Subtle inward notch on left/right center of the ribbon tab
                float midPinch = (1f - Mathf.Abs(ny * 2f - 1f)) * 12f;
                for (int x = 0; x < w; x++)
                {
                    float d = SdRoundedBox(x - cx, y - cy, halfW - midPinch, h * 0.5f - 3f, 10f);
                    float a = SmoothAlpha(d);
                    if (a <= 0.002f) { px[y * w + x] = Color.clear; continue; }
                    Color fill = Color.Lerp(bot, top, ny);
                    if (ny > 0.68f) fill = Color.Lerp(fill, hi, (ny - 0.68f) / 0.32f * 0.45f);
                    Color c = Color.Lerp(fill, stroke, Mathf.Clamp01(0.5f + (d + 4f) * 0.9f));
                    c.a = a;
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Saturated glossy golden star-coin icon (replaces washed-out brass ic-coin)
        static Texture2D MakeBrightGoldCoin(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f, r0 = n * 0.45f;
            Color rimHi = Hex("#FFF27A"), rimMid = Hex("#FFB81C"), rimLo = Hex("#C76D06"), stroke = Hex("#6E3602");
            Color faceHi = Hex("#FFE84D"), faceLo = Hex("#F29B0C"), starCol = Hex("#FFF7B2");
            for (int y = 0; y < n; y++)
            {
                float ny = (float)y / (n - 1);
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = SmoothAlpha(r - r0);
                    if (a <= 0.002f) { px[y * n + x] = Color.clear; continue; }
                    Color face = Color.Lerp(faceLo, faceHi, ny);
                    // Crisp 5-point star embossed in center
                    float ang = Mathf.Atan2(dy, dx) - Mathf.PI * 0.5f;
                    float starR = (0.14f + 0.13f * Mathf.Pow(0.5f + 0.5f * Mathf.Cos(ang * 5f), 1.8f)) * n;
                    if (r < starR) face = Color.Lerp(face, starCol, 0.72f);
                    Color rim = ny > 0.55f ? Color.Lerp(rimMid, rimHi, (ny - 0.55f) / 0.45f) : Color.Lerp(rimLo, rimMid, ny / 0.55f);
                    float mFaceToRim = Mathf.Clamp01(0.5f + (r - (r0 - 11f)) * 0.9f);
                    float mRimToStroke = Mathf.Clamp01(0.5f + (r - (r0 - 4f)) * 0.9f);
                    Color c = Color.Lerp(face, rim, mFaceToRim);
                    c = Color.Lerp(c, stroke, mRimToStroke);
                    c.a = a;
                    px[y * n + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Soft atmospheric Shop sky backdrop with subtle sunlit diagonal stripes & soft horizon clouds (zero barren flat void!)
        static Texture2D MakeShopBackdrop(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color top = Hex("#4EB3FF"), mid = Hex("#8AD4FF"), bot = Hex("#CDEEFF");
            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                Color baseC = ny > 0.45f ? Color.Lerp(mid, top, (ny - 0.45f) / 0.55f) : Color.Lerp(bot, mid, ny / 0.45f);
                for (int x = 0; x < w; x++)
                {
                    float stripe = Mathf.Sin((x * 0.045f + y * 0.032f)) * 0.5f + 0.5f;
                    Color c = Color.Lerp(baseC, Color.white, stripe > 0.65f ? 0.055f : 0f);
                    // Subtle soft rolling clouds near bottom horizon & faint sky puffs near top
                    float cloudH = 0.14f + 0.04f * Mathf.Sin(x * 0.022f) + 0.025f * Mathf.Cos(x * 0.053f);
                    if (ny < cloudH) c = Color.Lerp(c, Color.white, Mathf.Clamp01((cloudH - ny) * 9f) * 0.55f);
                    float topCloud = 0.91f + 0.028f * Mathf.Sin(x * 0.025f + 1.2f);
                    float xFade = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - w * 0.16f) / (w * 0.40f)));
                    if (ny > topCloud) c = Color.Lerp(c, Color.white, Mathf.Clamp01((ny - topCloud) * 14f) * 0.24f * xFade);
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Curved joyful upward-arched 3D ribbon with folded dark shadow flaps & glossy top highlight
        static Texture2D MakeWideRibbon(int w, int h, Color top, Color mid, Color bot, Color tail, Color foldDark, Color hi, Color border)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = (x / (float)(w - 1)) * 2f - 1f;
                    float arch = (1f - u * u) * 30f; // pronounced joyful upward arch matching Demo 02 & 04b!
                    float cy = h * 0.46f + arch;
                    bool inMain = Mathf.Abs(u) <= 0.78f;
                    float halfH = inMain ? h * 0.32f : h * 0.25f;
                    float targetCy = inMain ? cy : cy - 14f;
                    float dy = Mathf.Abs(y - targetCy);

                    bool inTail = !inMain && Mathf.Abs(u) <= 0.98f;
                    if (inTail)
                    {
                        float tailFrac = (Mathf.Abs(u) - 0.78f) / 0.20f;
                        float notch = 1f - dy / halfH;
                        if (tailFrac > 0.50f && notch > (1f - (tailFrac - 0.50f) / 0.50f)) { px[y * w + x] = Color.clear; continue; }
                    }
                    if (!inMain && !inTail) { px[y * w + x] = Color.clear; continue; }

                    float d = dy - halfH;
                    float a = SmoothAlpha(d);
                    if (a <= 0.002f) { px[y * w + x] = Color.clear; continue; }

                    float ny = Mathf.Clamp01((y - (targetCy - halfH)) / (halfH * 2f));
                    Color c;
                    if (inMain)
                    {
                        c = Color.Lerp(bot, top, ny);
                        if (ny > 0.66f) c = Color.Lerp(c, hi, (ny - 0.66f) / 0.34f * 0.55f);
                    }
                    else
                    {
                        float foldProx = Mathf.Clamp01(1f - (Mathf.Abs(u) - 0.78f) / 0.06f);
                        c = Color.Lerp(Color.Lerp(tail, mid, ny), foldDark, foldProx * 0.75f);
                    }
                    c = Color.Lerp(c, border, Mathf.Clamp01(0.5f + (d + 4.8f) * 0.9f));
                    c.a = a;
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Glossy 3D Dome Map Node with upper-left specular crescent, radial golden halo & 4-point sparkles when active!
        static Texture2D MakeMapNode(int n, Color topCol, Color botCol, Color ringCol, Color strokeCol, bool glow)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            float outerR = glow ? n * 0.36f : n * 0.44f;
            float ringW = glow ? n * 0.075f : n * 0.042f;

            for (int y = 0; y < n; y++)
            {
                float ny = (float)y / (n - 1);
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist > outerR + 3.5f)
                    {
                        if (glow)
                        {
                            float g = Mathf.Clamp01(1f - (dist - outerR) / (n * 0.15f));
                            px[y * n + x] = new Color(1f, 0.89f, 0.36f, g * g * 0.88f);
                        }
                        else
                        {
                            // Subtle grounded drop shadow beneath orb
                            float sd = Mathf.Sqrt(dx * dx + (dy + 5f) * (dy + 5f));
                            float sa = Mathf.Clamp01(1f - (sd - outerR) / 7f) * 0.24f;
                            px[y * n + x] = new Color(0.05f, 0.12f, 0.25f, sa);
                        }
                        continue;
                    }
                    float a = SmoothAlpha(dist - outerR);
                    Color dome = Color.Lerp(botCol, topCol, ny);
                    // Crisp curved glossy 3D dome highlight crescent at upper-left
                    float specD = Mathf.Sqrt((dx + outerR * 0.24f) * (dx + outerR * 0.24f) + (dy - outerR * 0.30f) * (dy - outerR * 0.30f));
                    if (specD < outerR * 0.42f) dome = Color.Lerp(dome, Color.white, Mathf.Pow(Mathf.Clamp01(1f - specD / (outerR * 0.42f)), 1.4f) * 0.62f);
                    // Bottom inner shadow lip for chunky 3D orb depth
                    if (dy < -outerR * 0.28f) dome = Color.Lerp(dome, strokeCol, Mathf.Clamp01((-dy - outerR * 0.28f) / (outerR * 0.65f)) * 0.28f);

                    float mDomeToRing = Mathf.Clamp01(0.5f + (dist - (outerR - 4.8f - ringW)) * 0.9f);
                    float mRingToStroke = Mathf.Clamp01(0.5f + (dist - (outerR - 4.8f)) * 0.9f);
                    Color col = Color.Lerp(dome, ringCol, mDomeToRing);
                    col = Color.Lerp(col, strokeCol, mRingToStroke);
                    col.a = a;
                    px[y * n + x] = col;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeSparkle4Pt(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float ax = Mathf.Abs(x - c0) / c0, ay = Mathf.Abs(y - c0) / c0;
                    // Sharp 4-point cartoon diamond star
                    float d = Mathf.Pow(ax, 0.58f) + Mathf.Pow(ay, 0.58f);
                    float a = SmoothAlpha((d - 0.88f) * c0 * 0.65f);
                    Color c = Color.Lerp(Hex("#FFE652"), Color.white, Mathf.Clamp01(1f - d * 1.15f));
                    c.a = a;
                    px[y * n + x] = c;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeSunburst(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x - c0) / c0, dy = (y - c0) / c0;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r >= 1f) { px[y * n + x] = Color.clear; continue; }
                    float ang = Mathf.Atan2(dy, dx);
                    float rays = 0.5f + 0.5f * Mathf.Cos(ang * 14f);
                    float softBeam = rays * rays * (3f - 2f * rays);
                    float rad = Mathf.Clamp01(1f - r);
                    rad = rad * rad * (3f - 2f * rad);
                    float coreGlow = Mathf.Exp(-r * r * 5.5f) * 0.55f;
                    float alpha = Mathf.Clamp01(rad * (0.18f + 0.62f * softBeam) + coreGlow);
                    px[y * n + x] = new Color(1f, 0.88f, 0.40f, alpha);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeCircleBadge(int n, Color topCol, Color botCol, Color rimCol, Color outerStroke)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f, r0 = n * 0.45f;
            float strokeW = n * 0.032f;
            float rimW = n * 0.068f;
            for (int y = 0; y < n; y++)
            {
                float ny = (float)y / (n - 1);
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = SmoothAlpha(d - r0);
                    if (a <= 0.002f) { px[y * n + x] = Color.clear; continue; }
                    Color fill = Color.Lerp(botCol, topCol, ny);
                    if (ny > 0.55f) fill = Color.Lerp(fill, Color.white, Mathf.SmoothStep(0.55f, 0.90f, ny) * 0.22f);
                    float mFillToRim = Mathf.Clamp01(0.5f + (d - (r0 - strokeW - rimW)) * 0.9f);
                    float mRimToStroke = Mathf.Clamp01(0.5f + (d - (r0 - strokeW)) * 0.9f);
                    Color c = Color.Lerp(fill, rimCol, mFillToRim);
                    c = Color.Lerp(c, outerStroke, mRimToStroke);
                    c.a = a;
                    px[y * n + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeCheckBadge(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f, r0 = n * 0.45f;
            float strokeW = n * 0.036f;
            float rimW = n * 0.065f;
            Color topCol = Hex("#62ED4E"), botCol = Hex("#1FA828"), rimCol = Color.white, darkRim = Hex("#125918");
            float ax = -0.185f * n, ay = 0.005f * n;
            float bx = -0.045f * n, by = -0.140f * n;
            float cx2 = 0.205f * n, cy2 = 0.135f * n;
            float checkHalfW = 0.066f * n;
            for (int y = 0; y < n; y++)
            {
                float ny = (float)y / (n - 1);
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = SmoothAlpha(d - r0);
                    if (a <= 0.002f) { px[y * n + x] = Color.clear; continue; }
                    Color fill = Color.Lerp(botCol, topCol, ny);
                    if (ny > 0.55f) fill = Color.Lerp(fill, Color.white, Mathf.SmoothStep(0.55f, 0.90f, ny) * 0.24f);
                    float mFillToRim = Mathf.Clamp01(0.5f + (d - (r0 - strokeW - rimW)) * 0.9f);
                    float mRimToStroke = Mathf.Clamp01(0.5f + (d - (r0 - strokeW)) * 0.9f);
                    Color c = Color.Lerp(fill, rimCol, mFillToRim);
                    c = Color.Lerp(c, darkRim, mRimToStroke);
                    // Crisp anti-aliased rounded checkmark centered inside circle
                    float d1 = SdSegment(dx, dy, ax, ay, bx, by);
                    float d2 = SdSegment(dx, dy, bx, by, cx2, cy2);
                    float checkA = SmoothAlpha(Mathf.Min(d1, d2) - checkHalfW);
                    // Subtle dark-green drop shadow beneath checkmark for toy depth
                    float ds1 = SdSegment(dx, dy + 0.03f * n, ax, ay, bx, by);
                    float ds2 = SdSegment(dx, dy + 0.03f * n, bx, by, cx2, cy2);
                    float shA = SmoothAlpha(Mathf.Min(ds1, ds2) - checkHalfW) * (1f - mFillToRim);
                    c = Color.Lerp(c, darkRim, shA * 0.35f);
                    c = Color.Lerp(c, Color.white, checkA);
                    c.a = a;
                    px[y * n + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakePlayTriangleIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            float xL = -0.22f * n, xR = 0.28f * n, yH = 0.30f * n;
            float cornerR = 0.035f * n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = Mathf.Abs(y - c0);
                    // Signed distance to symmetric right-pointing triangle with slightly rounded corners
                    float dLeft = xL - dx;
                    float nx = yH, ny = xR - xL;
                    float invLen = 1f / Mathf.Sqrt(nx * nx + ny * ny);
                    float dSlope = ((dx - xR) * nx + dy * ny) * invLen;
                    float d = Mathf.Max(dLeft, dSlope) - cornerR;
                    // Smooth corner rounding via segment distances when outside
                    if (dLeft > 0f && dSlope > 0f)
                        d = Mathf.Sqrt((dx - xL) * (dx - xL) + (dy - yH) * (dy - yH)) - cornerR;
                    else if (dx > xR)
                        d = Mathf.Sqrt((dx - xR) * (dx - xR) + dy * dy) - cornerR;
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeBulbIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float rx = (x - c0) / n, ry = (y - c0) / n;
                    float bulb = SmoothAlpha((Mathf.Sqrt(rx * rx + (ry - 0.10f) * (ry - 0.10f)) - 0.24f) * n);
                    float neck = SmoothAlpha(SdRoundedBox(rx * n, (ry + 0.14f) * n, n * 0.12f, n * 0.09f, 3f));
                    float baseBar = SmoothAlpha(SdRoundedBox(rx * n, (ry + 0.28f) * n, n * 0.10f, n * 0.045f, 3f));
                    px[y * n + x] = new Color(1, 1, 1, Mathf.Max(bulb, Mathf.Max(neck, baseBar)));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeSpeakerIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = Mathf.Abs(y - c0);
                    float dBox = SdRoundedBox(dx + 0.23f * n, dy, 0.10f * n, 0.13f * n, 0.03f * n);
                    // Anti-aliased speaker cone trapezoid
                    float dConeL = (-0.16f * n) - dx;
                    float dConeR = dx - (0.07f * n);
                    float slopeY = 0.13f * n + (dx + 0.16f * n) * 0.82f;
                    float dConeTop = (dy - slopeY) * 0.773f;
                    float dCone = Mathf.Max(Mathf.Max(dConeL, dConeR), dConeTop);
                    float aBody = SmoothAlpha(Mathf.Min(dBox, dCone));

                    // Anti-aliased sound wave arcs
                    float wx = dx - 0.06f * n;
                    float r = Mathf.Sqrt(wx * wx + dy * dy);
                    float ang = Mathf.Atan2(dy, wx);
                    float angMask = SmoothAlpha((ang - 0.88f) * r);
                    float aW1 = SmoothAlpha(Mathf.Abs(r - 0.16f * n) - 0.032f * n) * angMask;
                    float aW2 = SmoothAlpha(Mathf.Abs(r - 0.27f * n) - 0.032f * n) * angMask;
                    px[y * n + x] = new Color(1, 1, 1, Mathf.Max(aBody, Mathf.Max(aW1, aW2)));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeMusicIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float h1 = Mathf.Sqrt((dx + 0.16f * n) * (dx + 0.16f * n) + (dy + 0.22f * n) * (dy + 0.22f * n)) - 0.115f * n;
                    float h2 = Mathf.Sqrt((dx - 0.18f * n) * (dx - 0.18f * n) + (dy + 0.16f * n) * (dy + 0.16f * n)) - 0.115f * n;
                    float s1 = SdSegment(dx, dy, -0.075f * n, -0.22f * n, -0.075f * n, 0.24f * n) - 0.038f * n;
                    float s2 = SdSegment(dx, dy, 0.265f * n, -0.16f * n, 0.265f * n, 0.29f * n) - 0.038f * n;
                    float beam = SdSegment(dx, dy, -0.075f * n, 0.24f * n, 0.265f * n, 0.29f * n) - 0.052f * n;
                    float d = Mathf.Min(Mathf.Min(h1, h2), Mathf.Min(Mathf.Min(s1, s2), beam));
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        [MenuItem("CityBlast/Generate U-61b Icons")]
        public static void GenerateU61bIcons()
        {
            Save(UiDir, "ui-ic-white-shield.png", MakeShieldIcon(96));
            Save(UiDir, "ui-ic-white-crack.png", MakeCrackIcon(96));
            Save(UiDir, "ui-ic-white-warn.png", MakeWarnIcon(96));
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated U-61b/U-276 shield, crack & warning icons!");
        }

        // U-276(2): Crisp cracked-shield icon (white shield split by a bold jagged fracture crack) for damaged blue-building roof tags (no numbers)
        static Texture2D MakeCrackIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            float ShieldSd(float sx, float sy)
            {
                float ax = Mathf.Abs(sx);
                float topY = 0.375f - 0.255f * ax;
                float tBody = Mathf.Clamp01((0.285f - sy) / 0.680f);
                float halfW = 0.345f * (1f - 0.10f * tBody - 0.90f * tBody * tBody);
                float dTop = (sy - topY) * 0.96f;
                float dSide = (ax - halfW) * (0.78f + 0.22f * (1f - tBody));
                float dBot = -0.395f - sy;
                return Mathf.Max(Mathf.Max(dTop, dSide), dBot) * n;
            }
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float sx = dx / n, sy = dy / n;
                    // Jagged zigzag crack path x_crack(sy) splitting the shield cleanly from top crest to bottom point
                    float cx = sy > 0.12f ? Mathf.Lerp(0.055f, -0.025f, (sy - 0.12f) / 0.28f)
                             : sy > -0.10f ? Mathf.Lerp(-0.070f, 0.055f, (sy + 0.10f) / 0.22f)
                             : Mathf.Lerp(0.030f, -0.070f, (sy + 0.42f) / 0.32f);
                    // Slight separation & tilt between left and right halves so the fracture pops even at 20 pt
                    float sep = sx >= cx ? 0.026f : -0.026f;
                    float tiltY = sx >= cx ? -0.014f : 0.010f;
                    float dShield = ShieldSd(sx - sep, sy - tiltY);
                    // Bold crisp zigzag fracture cutout + side splinter crack
                    float dCrack = SdSegment(dx, dy, -0.025f * n, 0.40f * n, 0.060f * n, 0.12f * n) - 0.042f * n;
                    dCrack = Mathf.Min(dCrack, SdSegment(dx, dy, 0.060f * n, 0.12f * n, -0.075f * n, -0.10f * n) - 0.040f * n);
                    dCrack = Mathf.Min(dCrack, SdSegment(dx, dy, -0.075f * n, -0.10f * n, 0.035f * n, -0.40f * n) - 0.036f * n);
                    dCrack = Mathf.Min(dCrack, SdSegment(dx, dy, 0.060f * n, 0.12f * n, 0.24f * n, 0.19f * n) - 0.024f * n);
                    dCrack = Mathf.Min(dCrack, SdSegment(dx, dy, -0.075f * n, -0.10f * n, -0.22f * n, -0.05f * n) - 0.022f * n);
                    float d = Mathf.Max(dShield, -dCrack);
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeShieldIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float sx = (x - c0) / n;
                    float ax = Mathf.Abs(sx);
                    float sy = (y - c0) / n;

                    // Classic peaked heraldic heater shield: arched crest top, wide shoulders, smoothly curved lower point
                    float topY = 0.375f - 0.255f * ax;
                    float tBody = Mathf.Clamp01((0.285f - sy) / 0.680f);
                    float halfW = 0.345f * (1f - 0.10f * tBody - 0.90f * tBody * tBody);
                    float dTop = (sy - topY) * 0.96f;
                    float dSide = (ax - halfW) * (0.78f + 0.22f * (1f - tBody));
                    float dBot = -0.395f - sy;
                    float dOuter = Mathf.Max(Mathf.Max(dTop, dSide), dBot) * n;

                    // Carve right interior half (leaving thick 0.105n outer rim + solid left half) so it reads unmistakably as a shield even at 17 px
                    float rim = 0.105f * n;
                    float dInner = Mathf.Max(dOuter + rim, (0.012f - sx) * n);
                    float d = Mathf.Max(dOuter, -dInner);
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeWarnIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            // Rounded equilateral warning triangle with bold transparent '!' cutout (filled cleanly by CartoonOutline underneath)
            float ax = 0f, ay = 0.33f * n;
            float bx = -0.37f * n, by = -0.28f * n;
            float cx = 0.37f * n, cy = -0.28f * n;
            float cornerR = 0.068f * n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float dTri = SdTriangle(dx, dy, ax, ay, bx, by, cx, cy) - cornerR;
                    float dStem = SdSegment(dx, dy, 0f, 0.155f * n, 0f, -0.040f * n) - 0.048f * n;
                    float dDot = Mathf.Sqrt(dx * dx + (dy + 0.168f * n) * (dy + 0.168f * n)) - 0.052f * n;
                    float dBang = Mathf.Min(dStem, dDot);
                    float d = Mathf.Max(dTri, -dBang);
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static float SdTriangle(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
        {
            float e0x = bx - ax, e0y = by - ay;
            float e1x = cx - bx, e1y = cy - by;
            float e2x = ax - cx, e2y = ay - cy;
            float v0x = px - ax, v0y = py - ay;
            float v1x = px - bx, v1y = py - by;
            float v2x = px - cx, v2y = py - cy;
            float t0 = Mathf.Clamp01((v0x * e0x + v0y * e0y) / (e0x * e0x + e0y * e0y));
            float t1 = Mathf.Clamp01((v1x * e1x + v1y * e1y) / (e1x * e1x + e1y * e1y));
            float t2 = Mathf.Clamp01((v2x * e2x + v2y * e2y) / (e2x * e2x + e2y * e2y));
            float pq0x = v0x - e0x * t0, pq0y = v0y - e0y * t0;
            float pq1x = v1x - e1x * t1, pq1y = v1y - e1y * t1;
            float pq2x = v2x - e2x * t2, pq2y = v2y - e2y * t2;
            float s = Mathf.Sign(e0x * e2y - e0y * e2x);
            float d0 = pq0x * pq0x + pq0y * pq0y;
            float d1 = pq1x * pq1x + pq1y * pq1y;
            float d2 = pq2x * pq2x + pq2y * pq2y;
            float dist = Mathf.Sqrt(Mathf.Min(d0, Mathf.Min(d1, d2)));
            float s0 = s * (v0x * e0y - v0y * e0x);
            float s1 = s * (v1x * e1y - v1y * e1x);
            float s2 = s * (v2x * e2y - v2y * e2x);
            return (s0 > 0f && s1 > 0f && s2 > 0f) ? -dist : dist;
        }

        static Texture2D MakeMotionIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float dot = Mathf.Sqrt((dx - 0.15f * n) * (dx - 0.15f * n) + dy * dy) - 0.145f * n;
                    float l1 = SdSegment(dx, dy, -0.31f * n, 0.135f * n, -0.07f * n, 0.135f * n) - 0.036f * n;
                    float l2 = SdSegment(dx, dy, -0.36f * n, 0f, -0.07f * n, 0f) - 0.036f * n;
                    float l3 = SdSegment(dx, dy, -0.27f * n, -0.135f * n, -0.07f * n, -0.135f * n) - 0.036f * n;
                    float d = Mathf.Min(Mathf.Min(dot, l1), Mathf.Min(l2, l3));
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakePauseIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d1 = SdRoundedBox(x - (c0 - n * 0.16f), y - c0, n * 0.085f, n * 0.28f, n * 0.045f);
                    float d2 = SdRoundedBox(x - (c0 + n * 0.16f), y - c0, n * 0.085f, n * 0.28f, n * 0.045f);
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(Mathf.Min(d1, d2)));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakePlusIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d1 = SdRoundedBox(x - c0, y - c0, n * 0.28f, n * 0.085f, n * 0.04f);
                    float d2 = SdRoundedBox(x - c0, y - c0, n * 0.085f, n * 0.28f, n * 0.04f);
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(Mathf.Min(d1, d2)));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeChevronIcon(int n, bool left)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            float s = left ? -1f : 1f;
            float ax = -0.10f * s * n, ay = 0.25f * n;
            float bx = 0.14f * s * n, by = 0f;
            float cx = -0.10f * s * n, cy = -0.25f * n;
            float r = 0.082f * n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float d = Mathf.Min(SdSegment(dx, dy, ax, ay, bx, by), SdSegment(dx, dy, bx, by, cx, cy)) - r;
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeVideoPlayIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float rx = (x - c0), ry = (y - c0);
                    float box = SdRoundedBox(rx, ry, n * 0.38f, n * 0.28f, n * 0.085f);
                    // Smooth signed distance for inner play triangle cutout
                    float dLeft = (-0.10f * n) - rx;
                    float slope = 0.62f, invN = 1f / Mathf.Sqrt(1f + slope * slope);
                    float dTop = (ry - (0.16f * n - rx) * slope) * invN;
                    float dBot = (-ry - (0.16f * n - rx) * slope) * invN;
                    float dTri = Mathf.Max(dLeft, Mathf.Max(dTop, dBot));
                    float a = SmoothAlpha(box) * (1f - SmoothAlpha(dTri));
                    px[y * n + x] = new Color(1, 1, 1, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeWhiteHomeIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            float invS = 1f / Mathf.Sqrt(1f + 0.98f * 0.98f);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float rx = x - c0, ry = y - c0;
                    // Smooth SDF gable roof triangle
                    float dRoofBot = (0.00f * n) - ry;
                    float dRoofSlope = (Mathf.Abs(rx) - (0.36f * n - ry * 0.98f)) * invS;
                    float dRoof = Mathf.Max(dRoofBot, dRoofSlope) - 0.015f * n;
                    // Smooth SDF house body minus rounded doorway
                    float dBody = SdRoundedBox(rx, ry + 0.14f * n, 0.24f * n, 0.18f * n, 0.025f * n);
                    float dDoor = SdRoundedBox(rx, ry + 0.21f * n, 0.075f * n, 0.13f * n, 0.020f * n);
                    float dHouse = Mathf.Min(dRoof, Mathf.Max(dBody, -dDoor));
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(dHouse));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeWhiteGearIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x - c0) / n, dy = (y - c0) / n;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float tooth = 0.28f + 0.095f * Mathf.Clamp01((Mathf.Cos(ang * 8f) + 0.15f) * 3.0f);
                    float outer = SmoothAlpha((r - tooth) * n);
                    float innerHole = SmoothAlpha((r - 0.125f) * n);
                    px[y * n + x] = new Color(1, 1, 1, Mathf.Clamp01(outer * (1f - innerHole)));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeXIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            float e = 0.22f * n, r = 0.082f * n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - c0, dy = y - c0;
                    float d = Mathf.Min(SdSegment(dx, dy, -e, -e, e, e), SdSegment(dx, dy, -e, e, e, -e)) - r;
                    px[y * n + x] = new Color(1, 1, 1, SmoothAlpha(d));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeEyeIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float rx = (x - c0) / n, ry = (y - c0) / n;
                    float almond = Mathf.Abs(ry) - (0.24f * Mathf.Clamp01(1f - (rx * rx) / 0.145f));
                    float ring = SmoothAlpha(almond * n) * (1f - SmoothAlpha((almond + 0.08f) * n));
                    float pupil = SmoothAlpha((Mathf.Sqrt(rx * rx + ry * ry) - 0.105f) * n);
                    float a = Mathf.Abs(rx) < 0.38f ? Mathf.Clamp01(ring + pupil) : 0f;
                    px[y * n + x] = new Color(1, 1, 1, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeResetIcon(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c0 = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float rx = (x - c0) / n, ry = (y - c0) / n;
                    float r = Mathf.Sqrt(rx * rx + ry * ry);
                    float ang = Mathf.Atan2(ry, rx); // -pi..pi
                    bool inArc = !(ang > 0.25f && ang < 1.25f);
                    float arc = inArc ? SmoothAlpha((Mathf.Abs(r - 0.26f) - 0.065f) * n) : 0f;
                    // Arrow head near top-right of gap
                    bool arrow = rx > 0.08f && rx < 0.36f && ry > 0.04f && ry < 0.34f && (rx + ry < 0.44f);
                    px[y * n + x] = new Color(1, 1, 1, Mathf.Clamp01(arc + (arrow ? 1f : 0f)));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Copy clean full-bleed background plates + extract transparent Logo & extra 2x2 icons
        public static void ImportV3GeneratedArt(string homePlateJpg, string mapPlateJpg, string logoJpg, string extraIconsJpg)
        {
            if (File.Exists(homePlateJpg)) CopyAsPng(homePlateJpg, Path.Combine(HomeDir, "e1-plate-864x1536.png"), 864, 1536);
            if (File.Exists(mapPlateJpg)) CopyAsPng(mapPlateJpg, Path.Combine(UiDir, "map-coastal-bg.png"), 864, 1536);
            if (File.Exists(logoJpg)) ExtractSingleTransparent(logoJpg, Path.Combine(UiDir, "logo-city-blast.png"), 768);
            if (File.Exists(extraIconsJpg)) Slice2x2ExtraIcons(extraIconsJpg);
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Imported Home plate, Coastal Map, Logo, and 4 extra transparent icons!");
        }

        static void CopyAsPng(string srcPath, string dstPath, int tw, int th)
        {
            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            src.LoadImage(File.ReadAllBytes(srcPath));
            var rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var res = new Texture2D(tw, th, TextureFormat.RGBA32, false);
            res.ReadPixels(new Rect(0, 0, tw, th), 0, 0); res.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(dstPath, res.EncodeToPNG());
            Object.DestroyImmediate(src); Object.DestroyImmediate(res);
        }

        static void ExtractSingleTransparent(string srcPath, string dstPath, int maxDim)
        {
            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            src.LoadImage(File.ReadAllBytes(srcPath));
            var cut = FloodFillCrop(src, 0, 0, src.width, src.height, maxDim, keepAspect: true);
            File.WriteAllBytes(dstPath, cut.EncodeToPNG());
            Object.DestroyImmediate(src); Object.DestroyImmediate(cut);
        }

        public static void SliceBoosters3x1(string srcPath)
        {
            if (!File.Exists(srcPath)) return;
            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            src.LoadImage(File.ReadAllBytes(srcPath));
            int cw = src.width / 3;
            string[] names = { "ic-ball.png", "ic-net.png", "ic-sky.png" };
            for (int c = 0; c < 3; c++)
            {
                var cut = FloodFillCrop(src, c * cw, 0, cw, src.height, 256, keepAspect: false);
                Save(UiDir, names[c], cut);
            }
            Object.DestroyImmediate(src);
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Replaced ic-ball, ic-net, ic-sky with unified cartoon outlined icons!");
        }

        static void Slice2x2ExtraIcons(string srcPath)
        {
            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            src.LoadImage(File.ReadAllBytes(srcPath));
            int cw = src.width / 2, ch = src.height / 2;
            string[,] names =
            {
                { "ic-check-clean.png", "ic-coin-stack.png" },
                { "hm-avatar-v3.png", "ic-home-v3.png" }
            };
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 2; c++)
                {
                    var cut = FloodFillCrop(src, c * cw, (1 - r) * ch, cw, ch, 256, keepAspect: false);
                    Save(UiDir, names[r, c], cut);
                }
            Object.DestroyImmediate(src);
        }

        // ===================================================================== U-279: K1 Card Kit (2x HD, PPU 200; matches K1/mk1.py)
        static float SdRoundedBoxAsym(float px, float py, float bx, float by, float rTop, float rBot)
        {
            float r = py >= 0f ? rTop : rBot;
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        // Exact-gradient elliptical-corner SDF: top circular rTop, bottom elliptical (rBotX, rBotY)
        static float SdRoundedBoxEllip(float px, float py, float bx, float by, float rTopX, float rTopY, float rBotX, float rBotY)
        {
            float rx = py >= 0f ? rTopX : rBotX;
            float ry = py >= 0f ? rTopY : rBotY;
            float ax = Mathf.Abs(px), ay = Mathf.Abs(py);
            float qx = ax - (bx - rx);
            float qy = ay - (by - ry);
            if (qx > 0f && qy > 0f && rx > 0.5f && ry > 0.5f)
            {
                float ux = qx / rx, uy = qy / ry;
                float k0 = Mathf.Sqrt(ux * ux + uy * uy);
                float k1 = Mathf.Sqrt((ux / rx) * (ux / rx) + (uy / ry) * (uy / ry));
                return k0 * (k0 - 1f) / Mathf.Max(1e-5f, k1);
            }
            return Mathf.Max(ax - bx, ay - by);
        }

        // U-285 (Khai 31/12 19:0x): 45-degree diagonal stripes (56x56 pt tile @ 2x = 112x112 px, 28 pt horizontal stripe, white 7.5%, seamless)
        // Replaces building silhouette skyline across cards, offer bar, Level CTA, and TabBar.
        static float DiagonalStripeAlpha(float pxX, float topDownY, float period = 112f)
        {
            float half = period * 0.5f;
            float p = ((pxX + topDownY) % period + period) % period;
            float d = p >= half
                ? Mathf.Min(p - half, period - p) * 0.70710678f
                : -Mathf.Min(p, half - p) * 0.70710678f;
            return Mathf.Clamp01(0.5f + d * 0.9f);
        }

        static Color BlendOver(Color dst, Color src)
        {
            float oa = src.a + dst.a * (1f - src.a);
            if (oa <= 1e-5f) return Color.clear;
            return new Color(
                (src.r * src.a + dst.r * dst.a * (1f - src.a)) / oa,
                (src.g * src.a + dst.g * dst.a * (1f - src.a)) / oa,
                (src.b * src.a + dst.b * dst.a * (1f - src.a)) / oa,
                oa);
        }

        static Color GoldGrad(float ny)
        {
            // #ffe27a (top, ny=1) -> #f5a623 (ny=0.55) -> #d97a10 (bottom, ny=0)
            Color top = Hex("#FFE27A"), mid = Hex("#F5A623"), bot = Hex("#D97A10");
            return ny >= 0.55f ? Color.Lerp(mid, top, (ny - 0.55f) / 0.45f) : Color.Lerp(bot, mid, ny / 0.55f);
        }

        static Texture2D MakeK1CardFrame(int w, int h, float rTop, float rBotX, float rBotY,
            float padX, float padTop, float padBot, float strokePx, float rimPx, float innerStrokePx,
            Color outerCol, Color innerStrokeCol, Color fillTop, Color fillBot, float shadowOffY)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;

            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;

                    float ds = SdRoundedBoxEllip(rx, ry - shadowOffY, bx, by, rTop, rTop, rBotX, rBotY);
                    float ashd = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ashd > 0.001f) outC = new Color(0f, 0f, 0f, 0.28f * ashd);

                    float dOut = SdRoundedBoxEllip(rx, ry, bx, by, rTop, rTop, rBotX, rBotY);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dInStroke = dRim + rimPx;
                        float dFill = dInStroke + innerStrokePx;

                        Color c = Color.Lerp(fillBot, fillTop, ny);
                        if (innerStrokePx > 0.1f)
                            c = Color.Lerp(c, innerStrokeCol, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        if (rimPx > 0.1f)
                            c = Color.Lerp(c, GoldGrad(ny), Mathf.Clamp01(0.5f + dInStroke * 0.9f * s_aa));
                        if (strokePx > 0.1f)
                            c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK1CardMask(int w, int h, float rTop, float rBotX, float rBotY, float padX, float padTop, float padBot, float insetPx)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float d = SdRoundedBoxEllip(x - cx, y - cy, bx, by, rTop, rTop, rBotX, rBotY) + insetPx;
                    float a = SmoothAlpha(d);
                    px[iy * W + ix] = a > 0.001f ? new Color(1f, 1f, 1f, a) : Color.clear;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK1SkylineTile(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float tdY = (h - 1) - y;
                for (int x = 0; x < w; x++)
                {
                    float a = DiagonalStripeAlpha(x, tdY, w) * 0.075f;
                    px[y * w + x] = a > 0.001f ? new Color(1f, 1f, 1f, a) : Color.clear;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Full-aspect gently arched K1 header plaque (.pl in mk1.py: 412x98 @ 2x = 824x196 + shadow margin)
        static Texture2D MakeK1HeaderPlaque(int w, int h, Color fillTop, Color fillBot)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 12f, padTop = 10f, padBot = 30f;
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            float rTopX = bx, rTopY = 52f, rBot = 40f;
            // U-337 (Khai 01/01 22:35): keep exact curved plaque shape & colors; halve gold rim (14->7.5) & hairline brown outer stroke (6->1.5)
            float strokePx = 1.5f, rimPx = 7.5f;
            Color outerCol = Hex("#7A3D05");
            Color shdCol = new Color(8f / 255f, 34f / 255f, 90f / 255f, 0.35f);
            float bxIn = bx - strokePx - rimPx;
            float byIn = by - strokePx - rimPx;
            float rTopYIn = 46f, rBotIn = 34f;

            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;

                    float ds = SdRoundedBoxEllip(rx, ry + 14f, bx + 6f, by + 6f, rTopX + 6f, rTopY + 6f, rBot + 6f, rBot + 6f);
                    float ashd = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ashd > 0.001f) outC = new Color(shdCol.r, shdCol.g, shdCol.b, shdCol.a * ashd);

                    float dOut = SdRoundedBoxEllip(rx, ry, bx, by, rTopX, rTopY, rBot, rBot);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = SdRoundedBoxEllip(rx, ry, bx - strokePx, by - strokePx, bx - strokePx, rTopY - 4f, rBot - strokePx, rBot - strokePx);
                        float dFill = SdRoundedBoxEllip(rx, ry, bxIn, byIn, bxIn, rTopYIn, rBotIn, rBotIn);

                        Color fill = Color.Lerp(fillBot, fillTop, ny);
                        // Cylindrical side shading: rgba(0,0,0,0.38) at 0%->16% and 84%->100%
                        float u = Mathf.Clamp01((rx + bxIn) / Mathf.Max(1f, bxIn * 2f));
                        float sideDark = 0f;
                        if (u < 0.16f) sideDark = 0.38f * (1f - u / 0.16f);
                        else if (u > 0.84f) sideDark = 0.38f * ((u - 0.84f) / 0.16f);
                        if (sideDark > 0.001f) fill = Color.Lerp(fill, Color.black, sideDark);

                        // Subtle inner top gloss band along the arched top rim
                        if (ry > 0f && dFill < 0f && dFill > -11f)
                        {
                            float g = 1f - Mathf.SmoothStep(4f, 11f, -dFill);
                            fill = Color.Lerp(fill, Color.white, g * 0.24f);
                        }

                        Color c = Color.Lerp(fill, GoldGrad(ny), Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 puffy button (.btn / .b2 in mk1.py): solid #FDB82C gold rim, #6B3605 outer stroke, 5px inner dark stroke, top-left oval specular
        static Texture2D MakeK1Button(int w, int h, Color fillTop, Color fillMid, Color fillBot, Color innerStrokeCol, float specAlpha)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 12f, padTop = 8f, padBot = 24f;
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            float r = 72f;
            // U-337 (Khai 01/01 22:35): keep exact puffy button shape & colors; halve gold rim (14->7.5), hairline brown outer (6->1.5), thin inner stroke (10->3)
            float strokePx = 1.5f, rimPx = 7.5f, innerStrokePx = 3f;
            Color outerCol = Hex("#6B3605");
            Color goldTop = Hex("#FDBE34"), goldMid = Hex("#FDB82C"), goldBot = Hex("#F4AE22");

            // Top-left radial specular oval sits safely inside left corner slice (never stretches horizontally)
            float specCx = -bx + 84f;
            float specCy = by - 44f;
            float specRx = 46f, specRy = 14f;

            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;

                    float ds = SdRoundedBox(rx, ry + 16f, bx + 6f, by + 6f, r + 6f);
                    float ashd = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ashd > 0.001f) outC = new Color(0f, 0f, 0f, 0.35f * ashd);

                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dInStroke = dRim + rimPx;
                        float dFill = dInStroke + innerStrokePx;

                        Color fill = ny >= 0.5f
                            ? Color.Lerp(fillMid, fillTop, (ny - 0.5f) / 0.5f)
                            : Color.Lerp(fillBot, fillMid, ny / 0.5f);

                        if (dFill < 0f && specAlpha > 0.001f)
                        {
                            float sx = (rx - specCx) / specRx;
                            float sy = (ry - specCy) / specRy;
                            float sr = Mathf.Sqrt(sx * sx + sy * sy);
                            if (sr < 1f)
                            {
                                float sg = 1f - sr * sr;
                                fill = Color.Lerp(fill, Color.white, sg * specAlpha);
                            }
                        }

                        Color gold = ny >= 0.55f
                            ? Color.Lerp(goldMid, goldTop, (ny - 0.55f) / 0.45f)
                            : Color.Lerp(goldBot, goldMid, ny / 0.55f);

                        Color c = fill;
                        c = Color.Lerp(c, innerStrokeCol, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, gold, Mathf.Clamp01(0.5f + dInStroke * 0.9f * s_aa));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK0GoldCard(int w, int h, float rTop, float rBot, float padX, float padTop, float padBot,
            float strokePx, float rimPx, float innerStrokePx, Color innerStrokeCol,
            Color fillTop, Color fillMid, float midStop, Color fillBot, float topGlossPx, float topGlossAlpha,
            float shadowOffY, float shadowSpread, Color shadowCol)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            Color outerCol = Hex("#7A3D05");

            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;

                    if (shadowCol.a > 0.001f)
                    {
                        float ds = SdRoundedBoxAsym(rx, ry - shadowOffY, bx + shadowSpread, by + shadowSpread, rTop + shadowSpread, rBot + shadowSpread);
                        float ashd = Mathf.Clamp01(0.5f - ds * 0.45f);
                        if (ashd > 0.001f) outC = new Color(shadowCol.r, shadowCol.g, shadowCol.b, shadowCol.a * ashd);
                    }

                    float dOut = SdRoundedBoxAsym(rx, ry, bx, by, rTop, rBot);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dInStroke = dRim + rimPx;
                        float dFill = dInStroke + innerStrokePx;

                        Color fill = ny >= midStop
                            ? Color.Lerp(fillMid, fillTop, (ny - midStop) / Mathf.Max(0.01f, 1f - midStop))
                            : Color.Lerp(fillBot, fillMid, ny / Mathf.Max(0.01f, midStop));

                        if (topGlossPx > 0.5f && topGlossAlpha > 0.001f && dFill < 0f)
                        {
                            float topEdge = (cy + by) - strokePx - rimPx - innerStrokePx;
                            float distTop = topEdge - y;
                            if (distTop >= 0f && distTop < topGlossPx)
                            {
                                float g = 1f - Mathf.SmoothStep(topGlossPx * 0.55f, topGlossPx, distTop);
                                fill = Color.Lerp(fill, Color.white, g * topGlossAlpha);
                            }
                        }

                        Color c = fill;
                        if (innerStrokePx > 0.1f)
                            c = Color.Lerp(c, innerStrokeCol, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        Color gold = GoldGrad(ny);
                        if (rimPx > 0.1f)
                            c = Color.Lerp(c, gold, Mathf.Clamp01(0.5f + dInStroke * 0.9f * s_aa));
                        if (strokePx > 0.1f)
                            c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));

                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 Cream Well (.well in mk1.py: #FFF8EC -> #FDEEDA, inset 3px #FFF, outer 4px rgba(0,0,0,0.35))
        static Texture2D MakeK0WellCream(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 2f, by = h * 0.5f - 2f, r = 52f;
            Color outerRing = new Color(0f, 0f, 0f, 0.35f);
            Color topC = Hex("#FFF8EC"), botC = Hex("#FDEEDA");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01(y / Mathf.Max(1f, h - 1));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float d = SdRoundedBox(x - cx, y - cy, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a <= 0.001f) { px[iy * W + ix] = Color.clear; continue; }
                    float dWhite = d + 4f;    // U-337: halved outer shadow ring (8->4)
                    float dFill = dWhite + 3.5f; // U-337: crisp thin white inner rim (6->3.5)
                    Color body = Color.Lerp(botC, topC, ny);
                    body = Color.Lerp(body, Color.white, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                    float aBody = SmoothAlpha(dWhite);
                    Color outC = new Color(outerRing.r, outerRing.g, outerRing.b, outerRing.a * a);
                    if (aBody > 0.001f)
                    {
                        body.a = aBody;
                        outC = BlendOver(outC, body);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK0WellMask(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 16f, by = h * 0.5f - 16f, r = 38f;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float d = SdRoundedBox(x - cx, y - cy, bx, by, r);
                    float a = SmoothAlpha(d);
                    px[iy * W + ix] = a > 0.001f ? new Color(1f, 1f, 1f, a) : Color.clear;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK0WellRays(int sz)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f, maxR = sz * 0.5f;
            Color rayCol = Hex("#FFBE46");
            for (int y = 0; y < sz; y++)
                for (int x = 0; x < sz; x++)
                {
                    float dx = x - c, dy = y - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / maxR;
                    if (r >= 0.99f) { px[y * sz + x] = Color.clear; continue; }
                    float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                    if (ang < 0f) ang += 360f;
                    float m = ang % 24f;
                    // U-284(D): Smooth wide-feathered ray edges & soft center halo (zero pixelation or aliasing at 1320x2868)
                    float edge = Mathf.Clamp(2.8f / Mathf.Max(0.08f, r * 2.2f), 1.35f, 5.5f);
                    float beam = Mathf.Clamp01(Mathf.Min(m, 11f - m) / edge + 0.5f);
                    beam = beam * beam * (3f - 2f * beam);
                    float radial = Mathf.Clamp01(1f - r / 0.96f);
                    radial = radial * radial * (3f - 2f * radial);
                    float coreSoft = Mathf.Exp(-r * r * 6.0f) * 0.35f;
                    float a = Mathf.Clamp01(beam * radial + coreSoft * (1f - r));
                    px[y * sz + x] = new Color(rayCol.r, rayCol.g, rayCol.b, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK0CloseX(int sz)
        {
            int W = Mathf.RoundToInt(sz * s_aa), H = W;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (sz - 1) * 0.5f, cy = (sz - 1) * 0.5f + 5f;
            // U-337: keep red X button shape & colors; halve gold rim (10->5.5) & hairline brown outer stroke (6->1.5)
            float rOut = 64f, stroke = 1.5f, rim = 5.5f;
            Color outerCol = Hex("#7A3D05"), hiRed = Hex("#FF8A7A"), midRed = Hex("#E02A22"), darkRed = Hex("#B51414");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float dx = x - cx, dy = y - cy;
                    Color outC = Color.clear;
                    float ds = Mathf.Sqrt(dx * dx + (dy + 10f) * (dy + 10f)) - (rOut + 3f);
                    float ash = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ash > 0.001f) outC = new Color(0f, 0f, 0f, 0.30f * ash);

                    float d = Mathf.Sqrt(dx * dx + dy * dy) - rOut;
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        float dRim = d + stroke;
                        float dFill = dRim + rim;
                        float rFill = rOut - stroke - rim;
                        float gx = (dx + rFill * 0.22f) / (rFill * 1.55f);
                        float gy = (dy - rFill * 0.42f) / (rFill * 1.55f);
                        float gr = Mathf.Clamp01(Mathf.Sqrt(gx * gx + gy * gy));
                        Color fill = gr < 0.6f ? Color.Lerp(hiRed, midRed, gr / 0.6f) : Color.Lerp(midRed, darkRed, (gr - 0.6f) / 0.4f);

                        float segSh1 = SdSegment(dx, dy + 3f, -20f, -20f, 20f, 20f) - 7.8f;
                        float segSh2 = SdSegment(dx, dy + 3f, -20f, 20f, 20f, -20f) - 7.8f;
                        float xSh = SmoothAlpha(Mathf.Min(segSh1, segSh2));
                        if (xSh > 0.001f) fill = Color.Lerp(fill, Hex("#7A0D0D"), xSh * 0.45f);

                        float seg1 = SdSegment(dx, dy, -20f, -20f, 20f, 20f) - 7.8f;
                        float seg2 = SdSegment(dx, dy, -20f, 20f, 20f, -20f) - 7.8f;
                        float xA = SmoothAlpha(Mathf.Min(seg1, seg2));
                        if (xA > 0.001f) fill = Color.Lerp(fill, Color.white, xA);

                        float ny = Mathf.Clamp01((dy + rOut) / (2f * rOut));
                        Color c = Color.Lerp(fill, GoldGrad(ny), Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 Offer Bottom Bar (.off .bar: #2460CC -> #103A90 + U-285 45-deg diagonal stripes 7.5%)
        static Texture2D MakeK0OfferBar(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 1f, by = h * 0.5f - 1f;
            Color topC = Hex("#2460CC"), botC = Hex("#103A90"), sep = Hex("#0E327C");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01(y / Mathf.Max(1f, h - 1));
                float tdY = (h - 1) - y;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float d = SdRoundedBoxAsym(x - cx, y - cy, bx, by, 0f, 44f);
                    float a = SmoothAlpha(d);
                    if (a <= 0.001f) { px[iy * W + ix] = Color.clear; continue; }
                    Color c = Color.Lerp(botC, topC, ny);
                    float sm = DiagonalStripeAlpha(x, tdY, 112f) * 0.075f;
                    if (sm > 0.001f) c = Color.Lerp(c, Color.white, sm);
                    if (y >= h - 3) c = Color.Lerp(c, sep, 0.55f);
                    c.a = a;
                    px[iy * W + ix] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK0OfferTile(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 2f, by = h * 0.5f - 2f, r = 36f;
            Color topC = Hex("#F0D7AE"), botC = Hex("#EAD0A4"), rim = Hex("#DFBE88");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01(y / Mathf.Max(1f, h - 1));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float d = SdRoundedBox(x - cx, y - cy, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a <= 0.001f) { px[iy * W + ix] = Color.clear; continue; }
                    Color c = Color.Lerp(botC, topC, ny);
                    c = Color.Lerp(c, rim, Mathf.Clamp01(0.5f + (d + 3f) * 0.9f * s_aa) * 0.45f);
                    c.a = a;
                    px[iy * W + ix] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 PreLevel square booster tile (bo in mk1.py: 104x104 @ 2x, r=28, borderPx border, shadow 0 5px 0 rgba(0,0,0,0.25))
        static Texture2D MakeK1BoostTile(int w, int h, Color fillTop, Color fillBot, Color borderCol, float borderPx = 10f)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 12f, padTop = 8f, padBot = 24f;
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            float r = 56f;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 10f, bx, by, r);
                    float ashd = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ashd > 0.001f) outC = new Color(0f, 0f, 0f, 0.25f * ashd);

                    float d = SdRoundedBox(rx, ry, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        float dFill = d + borderPx;
                        Color fill = Color.Lerp(fillBot, fillTop, ny);
                        Color c = Color.Lerp(fill, borderCol, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 PreLevel circular red count badge (#E3241C + 3px white border)
        static Texture2D MakeK1RoundBadge(int sz, Color fillCol, Color ringCol)
        {
            int W = Mathf.RoundToInt(sz * s_aa), H = Mathf.RoundToInt(sz * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (sz - 1) * 0.5f, cy = (sz - 1) * 0.5f + 2f;
            float rOut = 40f, ringPx = 6f;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float dx = x - cx, dy = y - cy;
                    Color outC = Color.clear;
                    float ds = Mathf.Sqrt(dx * dx + (dy + 4f) * (dy + 4f)) - rOut;
                    float ash = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ash > 0.001f) outC = new Color(0f, 0f, 0f, 0.28f * ash);

                    float d = Mathf.Sqrt(dx * dx + dy * dy) - rOut;
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        Color c = Color.Lerp(fillCol, ringCol, Mathf.Clamp01(0.5f + (d + ringPx) * 0.9f * s_aa));
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 PreLevel tilted Bonus tag frame (92x102 @ 2x, gold rim + #6B3605 stroke + purple/red fill)
        static Texture2D MakeK1BonusTag(int w, int h, Color innerCol)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 12f, padTop = 8f, padBot = 22f;
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            // U-337: halve gold rim (12->6.5) & hairline outer brown stroke (6->1.5)
            float r = 36f, strokePx = 1.5f, rimPx = 6.5f;
            Color outerCol = Hex("#6B3605");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 12f, bx, by, r);
                    float ashd = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ashd > 0.001f) outC = new Color(0f, 0f, 0f, 0.30f * ashd);

                    float d = SdRoundedBox(rx, ry, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        float dRim = d + strokePx;
                        float dFill = dRim + rimPx;
                        Color c = innerCol;
                        c = Color.Lerp(c, GoldGrad(ny), Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // K1 bottom scrim fade (transparent -> #05070F at 45% from top, matching mk1.py line 29)
        static Texture2D MakeK1DimBottom(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            Color c = Hex("#05070F");
            for (int y = 0; y < h; y++)
            {
                // y=0 is bottom (solid), y=h-1 is top (transparent); reaches solid at 45% down from top (y <= 0.55*h)
                float fracFromTop = 1f - (float)y / (h - 1);
                float a = Mathf.Clamp01(fracFromTop / 0.45f);
                Color col = new Color(c.r, c.g, c.b, a);
                for (int x = 0; x < w; x++) px[y * w + x] = col;
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-280 K1 Daily Gift full-screen vertical gradient (#1450B8 -> #081D52, mk1.py line 69)
        static Texture2D MakeK1VerticalGrad(int w, int h, Color topCol, Color botCol)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / Mathf.Max(1, h - 1);
                Color col = Color.Lerp(botCol, topCol, ny);
                for (int x = 0; x < w; x++) px[y * w + x] = col;
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-280 K1 Daily Gift tile (122x162 @ 2x = 244x324, r=48, 12px border + 6px #6B3605 outer stroke, mk1.py line 65-68)
        static Texture2D MakeK1GiftTile(int w, int h, Color topCol, Color botCol, Color borderCol)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - 2f, by = h * 0.5f - 2f;
            float r = 52f, outerStroke = 6f, innerBorder = 12f;
            Color outerCol = Hex("#6B3605");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((float)y / Mathf.Max(1, h - 1));
                for (int x = 0; x < w; x++)
                {
                    float d = SdRoundedBox(x - cx, y - cy, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a <= 0.001f) { px[y * w + x] = Color.clear; continue; }
                    float dRim = d + outerStroke;
                    float dFill = dRim + innerBorder;
                    Color c = Color.Lerp(botCol, topCol, ny);
                    c = Color.Lerp(c, borderCol, Mathf.Clamp01(0.5f + dFill * 0.9f));
                    c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f));
                    c.a = a;
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-280 K1 Daily Gift "today" soft golden outer halo (rgba(255,200,60,0.85), mk1.py line 66)
        static Texture2D MakeK1GiftGlow(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.36f, by = h * 0.37f, r = 34f, spread = w * 0.14f;
            Color glowC = new Color(1f, 200f / 255f, 60f / 255f, 1f);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float d = SdRoundedBox(x - cx, y - cy, bx, by, r);
                    float u = 1f - Mathf.Clamp01(Mathf.Max(0f, d) / spread);
                    float a = u * u * (3f - 2f * u) * 0.85f;
                    px[y * w + x] = a > 0.002f ? new Color(glowC.r, glowC.g, glowC.b, a) : Color.clear;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-280 K1 Daily Gift green checkmark badge (#36B012 + 3px@2x white border + crisp white check, mk1.py line 67)
        static Texture2D MakeK1CheckCircle(int sz)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float cx = (sz - 1) * 0.5f, cy = (sz - 1) * 0.5f + 1.5f;
            float rOut = 40f, ringPx = 6f;
            Color fillCol = Hex("#36B012");
            for (int y = 0; y < sz; y++)
                for (int x = 0; x < sz; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    Color outC = Color.clear;
                    float ds = Mathf.Sqrt(dx * dx + (dy + 4f) * (dy + 4f)) - rOut;
                    float ash = Mathf.Clamp01(0.5f - ds * 0.45f);
                    if (ash > 0.001f) outC = new Color(0f, 0f, 0f, 0.28f * ash);

                    float d = Mathf.Sqrt(dx * dx + dy * dy) - rOut;
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        Color c = fillCol;
                        float s1 = SdSegment(dx, dy, -14f, 0f, -3f, -11f) - 5.2f;
                        float s2 = SdSegment(dx, dy, -3f, -11f, 16f, 12f) - 5.2f;
                        float chk = SmoothAlpha(Mathf.Min(s1, s2));
                        if (chk > 0.001f) c = Color.Lerp(c, Color.white, chk);
                        c = Color.Lerp(c, Color.white, Mathf.Clamp01(0.5f + (d + ringPx) * 0.9f));
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[y * sz + x] = outC;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-280 K1 Win golden radial halo behind coins (radial-gradient(circle, rgba(255,176,40,0.55), transparent 60%), mk1.py line 43)
        static Texture2D MakeK1WinGlow(int sz)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f, maxR = sz * 0.5f;
            Color glowC = new Color(1f, 176f / 255f, 40f / 255f, 1f);
            for (int y = 0; y < sz; y++)
                for (int x = 0; x < sz; x++)
                {
                    float dx = x - c, dy = y - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / maxR;
                    float a = Mathf.Clamp01(1f - r / 0.62f);
                    a = a * a * (3f - 2f * a) * 0.55f;
                    px[y * sz + x] = a > 0.002f ? new Color(glowC.r, glowC.g, glowC.b, a) : Color.clear;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-280 K1 Win radial firework burst matching mk1.py fw() (46 crisp round-capped rays with gentle gravity droop)
        static Texture2D MakeK1FireworkBurst(int sz, int seed, Color[] pal)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f, maxR = sz * 0.46f;
            var rng = new System.Random(seed);
            const int rays = 46;
            float[] ax = new float[rays], ay = new float[rays], bx = new float[rays], by = new float[rays], rw = new float[rays], ra = new float[rays];
            Color[] rc = new Color[rays];
            for (int i = 0; i < rays; i++)
            {
                float ang = (float)(rng.NextDouble() * Mathf.PI * 2.0);
                float q = maxR * (0.55f + (float)rng.NextDouble() * 0.45f);
                float p = q * (0.25f + (float)rng.NextDouble() * 0.25f);
                ax[i] = Mathf.Cos(ang) * p;
                ay[i] = Mathf.Sin(ang) * p;
                bx[i] = Mathf.Cos(ang) * q;
                by[i] = Mathf.Sin(ang) * q - maxR * 0.06f; // slight gravity droop downward in Unity +Y up
                rw[i] = (1.6f + (float)rng.NextDouble() * 2.2f) * (sz / 260f);
                ra[i] = 0.58f + (float)rng.NextDouble() * 0.42f;
                rc[i] = pal[rng.Next(pal.Length)];
            }
            for (int y = 0; y < sz; y++)
            {
                float dy = y - c;
                for (int x = 0; x < sz; x++)
                {
                    float dx = x - c;
                    Color acc = Color.clear;
                    for (int i = 0; i < rays; i++)
                    {
                        float d = SdSegment(dx, dy, ax[i], ay[i], bx[i], by[i]) - rw[i] * 0.5f;
                        if (d > 1.5f) continue;
                        float a = SmoothAlpha(d) * ra[i];
                        if (a > 0.002f) acc = BlendOver(acc, new Color(rc[i].r, rc[i].g, rc[i].b, a));
                    }
                    px[y * sz + x] = acc;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        [MenuItem("CityBlast/Generate U-274 K0 Card Kit Sprites")]
        public static void GenerateK0CardKit()
        {
            // 1. K1 Main Card Frames (Blue, Hard Purple, Boss Red) + exact interior mask + tiled skyline watermark
            Save(UiDir, "ui-k-card-blue.png", MakeK1CardFrame(360, 380, 60f, 148f, 120f, 8f, 8f, 30f,
                strokePx: 6f, rimPx: 16f, innerStrokePx: 6f, outerCol: Hex("#7A3D05"), innerStrokeCol: Hex("#071C4C"),
                fillTop: Hex("#1C4FAE"), fillBot: Hex("#0B2A6C"), shadowOffY: -24f));
            Save(UiDir, "ui-k-card-hard.png", MakeK1CardFrame(360, 380, 60f, 148f, 120f, 8f, 8f, 30f,
                strokePx: 6f, rimPx: 16f, innerStrokePx: 6f, outerCol: Hex("#7A3D05"), innerStrokeCol: Hex("#1C0648"),
                fillTop: Hex("#5B22B4"), fillBot: Hex("#2A0C66"), shadowOffY: -24f));
            Save(UiDir, "ui-k-card-boss.png", MakeK1CardFrame(360, 380, 60f, 148f, 120f, 8f, 8f, 30f,
                strokePx: 6f, rimPx: 16f, innerStrokePx: 6f, outerCol: Hex("#7A3D05"), innerStrokeCol: Hex("#42060A"),
                fillTop: Hex("#B51F24"), fillBot: Hex("#630C12"), shadowOffY: -24f));
            Save(UiDir, "ui-k-card-mask.png", MakeK1CardMask(360, 380, 60f, 148f, 120f, 8f, 8f, 30f, insetPx: 28f));
            Save(UiDir, "ui-k-skyline-tile.png", MakeK1SkylineTile(112, 112));

            // 2. K1 Gently Arched Header Plaques (Blue, Hard Purple, Red for OOPS & Boss)
            Save(UiDir, "ui-k-header-blue.png", MakeK1HeaderPlaque(848, 236, Hex("#2C6FE0"), Hex("#123F9C")));
            Save(UiDir, "ui-k-header-hard.png", MakeK1HeaderPlaque(848, 236, Hex("#8A3FF0"), Hex("#5116AC")));
            Save(UiDir, "ui-k-header-red.png", MakeK1HeaderPlaque(848, 236, Hex("#EE4C3A"), Hex("#B81818")));

            // 3. Cream well + interior mask + golden sunburst rays
            Save(UiDir, "ui-k-well-cream.png", MakeK0WellCream(256, 256));
            Save(UiDir, "ui-k-well-mask.png", MakeK0WellMask(256, 256));
            Save(UiDir, "ui-k-well-rays.png", MakeK0WellRays(1024));

            // 4. K1 Primary Green & Secondary Blue Puffy Buttons
            Save(UiDir, "ui-k-btn-green.png", MakeK1Button(360, 228, Hex("#79EA40"), Hex("#4FCF25"), Hex("#36B012"), Hex("#1F8A0C"), 0.55f));
            Save(UiDir, "ui-k-btn-blue.png", MakeK1Button(360, 228, Hex("#5CC4FF"), Hex("#2A92F4"), Hex("#1470D6"), Hex("#0E55AB"), 0.50f));

            // 5. Circular red/gold X button (64pt @ 2x)
            Save(UiDir, "ui-k-btn-x.png", MakeK0CloseX(156));

            // 6. Offer banner frame, skyline blue bottom bar, item tile, and Cleared chest bar frame
            Save(UiDir, "ui-k-offer-frame.png", MakeK0GoldCard(280, 280, 60f, 60f, 10f, 8f, 24f,
                strokePx: 6f, rimPx: 14f, innerStrokePx: 0f, innerStrokeCol: Color.clear,
                fillTop: Hex("#FFF3DC"), fillMid: Hex("#FFF3DC"), midStop: 0.5f, fillBot: Hex("#FFF3DC"),
                topGlossPx: 0f, topGlossAlpha: 0f, shadowOffY: -18f, shadowSpread: 4f, shadowCol: new Color(0f, 0f, 0f, 0.28f)));

            Save(UiDir, "ui-k-offer-bar.png", MakeK0OfferBar(780, 148));
            Save(UiDir, "ui-k-offer-tile.png", MakeK0OfferTile(160, 160));

            Save(UiDir, "ui-k-chest-frame.png", MakeK0GoldCard(280, 184, 56f, 56f, 10f, 8f, 24f,
                strokePx: 6f, rimPx: 14f, innerStrokePx: 0f, innerStrokeCol: Color.clear,
                fillTop: Hex("#2460CC"), fillMid: Hex("#1A4DAE"), midStop: 0.5f, fillBot: Hex("#103A90"),
                topGlossPx: 8f, topGlossAlpha: 0.22f, shadowOffY: -16f, shadowSpread: 4f, shadowCol: new Color(0f, 0f, 0f, 0.28f)));

            // 7. Bars, coin pill, badges, PreLevel booster tiles, bonus tags, bottom scrim fade
            Save(UiDir, "ui-k-bar-track.png", MakeRoundedChrome(240, 72, 34f, 4f, 8f,
                Hex("#061A45"), Hex("#0B2A6C"), Hex("#041232"), Hex("#041438"), Hex("#164096"), glossBand: false));
            Save(UiDir, "ui-k-bar-green.png", MakeRoundedChrome(240, 56, 26f, 0f, 6f,
                Hex("#A4F55A"), Hex("#38B81A"), Color.clear, Hex("#D9FFB0"), Hex("#258A10"), glossBand: true));
            Save(UiDir, "ui-k-coin-pill.png", MakeRoundedChrome(240, 84, 40f, 4f, 4f,
                Hex("#FFF6E2"), Hex("#FFF6E2"), Hex("#D9A94C"), Color.white, Hex("#EBD5A7"), glossBand: false));
            Save(UiDir, "ui-k-badge-navy.png", MakeRoundedChrome(96, 72, 34f, 5f, 4f,
                Hex("#1A52B8"), Hex("#0D2F7A"), Hex("#FFE27A"), Hex("#4A85EE"), Hex("#092159"), glossBand: false));
            Save(UiDir, "ui-k-badge-green.png", MakeRoundedChrome(96, 72, 34f, 5f, 4f,
                Hex("#7AE842"), Hex("#259C12"), Color.white, Hex("#C8FF9E"), Hex("#1A780B"), glossBand: true));

            // U-279 UX(3): 4 distinct PreLevel booster states: selected (vivid green border + checkmark), unselected (blue), empty (muted slate-blue), locked (cool dark slate)
            Save(UiDir, "ui-k-boost-on.png", MakeK1BoostTile(232, 240, Hex("#54C4FF"), Hex("#1E7FE8"), Hex("#3CD81F"), borderPx: 14f));
            Save(UiDir, "ui-k-boost-off.png", MakeK1BoostTile(232, 240, Hex("#4FB4FF"), Hex("#1C74E0"), Hex("#0D4EA6"), borderPx: 10f));
            Save(UiDir, "ui-k-boost-empty.png", MakeK1BoostTile(232, 240, Hex("#8EA5C9"), Hex("#607AA6"), Hex("#455D88"), borderPx: 10f));
            Save(UiDir, "ui-k-boost-lock.png", MakeK1BoostTile(232, 240, Hex("#627CB8"), Hex("#3D558F"), Hex("#1E356B"), borderPx: 10f));
            Save(UiDir, "ui-k-badge-red.png", MakeK1RoundBadge(96, Hex("#E3241C"), Color.white));
            Save(UiDir, "ui-k-badge-plus.png", MakeK1RoundBadge(96, Hex("#36B012"), Color.white));
            Save(UiDir, "ui-k-badge-zero.png", MakeK1RoundBadge(96, Hex("#637698"), Color.white));
            Save(UiDir, "ui-k-bonus-hard.png", MakeK1BonusTag(212, 228, Hex("#4A16A0")));
            Save(UiDir, "ui-k-bonus-boss.png", MakeK1BonusTag(212, 228, Hex("#8C161B")));
            Save(UiDir, "ui-k-dim-bot.png", MakeK1DimBottom(8, 128));

            // U-280 K1 Win & Daily Gift sprites (9 PNGs)
            Save(UiDir, "ui-k-gift-bg.png", MakeK1VerticalGrad(16, 256, Hex("#1450B8"), Hex("#081D52")));
            Save(UiDir, "ui-k-gift-tile-done.png", MakeK1GiftTile(244, 324, Hex("#5D79B8"), Hex("#3F5C9E"), Hex("#0A2358")));
            Save(UiDir, "ui-k-gift-tile-now.png", MakeK1GiftTile(244, 324, Hex("#FFFDF6"), Hex("#FFE9B8"), Hex("#FDB82C")));
            Save(UiDir, "ui-k-gift-tile-next.png", MakeK1GiftTile(244, 324, Hex("#FFF6E2"), Hex("#ECD3A6"), Hex("#0A2358")));
            Save(UiDir, "ui-k-gift-glow.png", MakeK1GiftGlow(256, 256));
            Save(UiDir, "ui-k-check-circle.png", MakeK1CheckCircle(96));
            Save(UiDir, "ui-k-win-glow.png", MakeK1WinGlow(512));
            Save(UiDir, "ui-k-fw-gold.png", MakeK1FireworkBurst(320, 41, new[] { Hex("#FFF3B0"), Hex("#FFD23C"), Hex("#FF9A2A") }));
            Save(UiDir, "ui-k-fw-ice.png", MakeK1FireworkBurst(320, 42, new[] { Hex("#CFEFFF"), Hex("#59C2FF"), Color.white }));

            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated U-279/U-280 K1 Card Kit sprites (40 PNGs) in Assets/Resources/UI/.");
        }

        // ===================================================================== U-287: K2 Shading & Celebration Kit (2x HD, PPU 200; matches DG-2/K2/mk2.py)
        static Color GoldGradK2(float ny)
        {
            // CSS top->bottom: #FFF0A8 0% -> #FDBB30 30% -> #E58A14 75% -> #B95C08 100% (ny=1 top, ny=0 bottom)
            float t = 1f - Mathf.Clamp01(ny);
            Color c0 = Hex("#FFF0A8"), c1 = Hex("#FDBB30"), c2 = Hex("#E58A14"), c3 = Hex("#B95C08");
            if (t <= 0.30f) return Color.Lerp(c0, c1, t / 0.30f);
            if (t <= 0.75f) return Color.Lerp(c1, c2, (t - 0.30f) / 0.45f);
            return Color.Lerp(c2, c3, (t - 0.75f) / 0.25f);
        }

        static Texture2D MakeK2GoldFrame(int w, int h, float r, Color fillTop, Color fillBot, bool radialGold, float topGlossA, float botShadeA)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 14f, padTop = 8f, padBot = 30f;
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            // U-337: halve gold rim (14->7.5) & hairline brown outer stroke (6->1.5)
            float strokePx = 1.5f, rimPx = 7.5f;
            Color outerCol = Hex("#5E2F05");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    // Soft CSS shadow: 0 12px 14px 2px rgba(0,0,0,0.42)
                    float ds = SdRoundedBox(rx, ry + 18f, bx + 4f, by + 4f, r + 4f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 18f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 0f, 0.42f * ashd);

                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dFill = dRim + rimPx;
                        Color fill;
                        if (radialGold)
                        {
                            float gx = (x - w * 0.25f) / (w * 0.72f);
                            float gy = (y - cy) / (h * 0.78f);
                            float gr = Mathf.Clamp01(Mathf.Sqrt(gx * gx + gy * gy));
                            fill = gr < 0.45f
                                ? Color.Lerp(Hex("#FFF3B0"), Hex("#FFC83C"), gr / 0.45f)
                                : Color.Lerp(Hex("#FFC83C"), Hex("#F08A14"), (gr - 0.45f) / 0.55f);
                        }
                        else
                        {
                            fill = Color.Lerp(fillBot, fillTop, ny);
                        }
                        if (dFill < 0f)
                        {
                            float innerTop = (cy + by) - strokePx - rimPx;
                            float innerBot = (cy - by) + strokePx + rimPx;
                            if (topGlossA > 0.001f && innerTop - y < 9f)
                            {
                                float g = 1f - GlSmooth(2f, 9f, innerTop - y);
                                fill = Color.Lerp(fill, Color.white, g * topGlossA);
                            }
                            if (botShadeA > 0.001f && y - innerBot < 22f)
                            {
                                float s = 1f - GlSmooth(0f, 22f, y - innerBot);
                                fill = Color.Lerp(fill, new Color(0f, 0f, 0.12f, 1f), s * botShadeA);
                            }
                        }
                        Color c = Color.Lerp(fill, GoldGradK2(ny), Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2OfferTile(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f + 2f;
            float bx = w * 0.5f - 4f, by = h * 0.5f - 6f, r = 34f;
            Color innerC = Hex("#FFF6DF"), edgeC = Hex("#EFCF9C"), shdC = new Color(120f / 255f, 70f / 255f, 10f / 255f, 1f);
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    // Bottom crisp white bevel: 0 2px 0 #FFF
                    float db = SdRoundedBox(rx, ry + 4f, bx, by, r);
                    float ab = SmoothAlpha(db);
                    if (ab > 0.001f) outC = new Color(1f, 1f, 1f, ab);

                    float d = SdRoundedBox(rx, ry, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        // radial-gradient(circle at 50% 38% from top -> 62% from bottom in Unity +Y)
                        float gx = rx / (bx * 1.15f);
                        float gy = (ry - by * 0.24f) / (by * 1.15f);
                        float gr = Mathf.Clamp01(Mathf.Sqrt(gx * gx + gy * gy) / 0.78f);
                        Color c = Color.Lerp(innerC, edgeC, gr);
                        // Recessed inner top shadow: inset 0 3px 5px rgba(120,70,10,0.28)
                        float dIn = SdRoundedBox(rx, ry - 5f, bx - 2f, by - 2f, r - 2f);
                        float inSh = Mathf.Clamp01((dIn + 10f) / 12f);
                        c = Color.Lerp(c, shdC, inSh * 0.28f);
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2BarTrack(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f + 2f;
            float bx = w * 0.5f - 2f, by = h * 0.5f - 4f, r = by;
            Color bg = Hex("#04123A");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float db = SdRoundedBox(rx, ry + 4f, bx, by, r);
                    float ab = SmoothAlpha(db);
                    if (ab > 0.001f) outC = new Color(1f, 1f, 1f, 0.20f * ab);

                    float d = SdRoundedBox(rx, ry, bx, by, r);
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        Color c = bg;
                        float topDist = (cy + by) - y;
                        if (topDist < 12f) c = Color.Lerp(c, Color.black, (1f - topDist / 12f) * 0.55f);
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2BarGreen(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float pad = 6f, bx = w * 0.5f - pad, by = h * 0.5f - pad, r = by;
            Color c0 = Hex("#D6FF9A"), c1 = Hex("#74E030"), c2 = Hex("#2EA512");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                float td = 1f - ny;
                Color fill = td <= 0.40f ? Color.Lerp(c0, c1, td / 0.40f) : Color.Lerp(c1, c2, (td - 0.40f) / 0.60f);
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float d = SdRoundedBox(x - cx, y - cy, bx, by, r);
                    Color outC = Color.clear;
                    if (d > -1f)
                    {
                        float g = Mathf.Clamp01(1f - Mathf.Max(0f, d) / pad);
                        outC = new Color(120f / 255f, 1f, 60f / 255f, g * g * 0.45f);
                    }
                    float a = SmoothAlpha(d);
                    if (a > 0.001f) { Color c = fill; c.a = a; outC = BlendOver(outC, c); }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2GiftBg(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            // radial-gradient(circle at 50% 42% from top -> y=0.58 in Unity +Y): #2A78EA -> #0F3F9F 52% -> #06184A
            float cx = w * 0.5f, cy = h * 0.58f, maxR = Mathf.Sqrt(cx * cx + cy * cy);
            Color c0 = Hex("#2A78EA"), c1 = Hex("#0F3F9F"), c2 = Hex("#06184A");
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float r = Mathf.Clamp01(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / maxR);
                    px[y * w + x] = r <= 0.52f ? Color.Lerp(c0, c1, r / 0.52f) : Color.Lerp(c1, c2, (r - 0.52f) / 0.48f);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2GiftTile(int w, int h, bool isNow, Color rimTop, Color rimMid, Color rimBot, Color outerStroke, Color fillTop, Color fillBot)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 12f, padTop = 8f, padBot = 24f;
            float cx = (w - 1) * 0.5f;
            float bx = (w - padX * 2f) * 0.5f;
            float by = (h - padTop - padBot) * 0.5f;
            float cy = padBot + by;
            // U-337: halve border rim (12->6.5) & hairline outer stroke (6->1.5)
            float r = 52f, strokePx = 1.5f, rimPx = 6.5f;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                float td = 1f - ny;
                Color rim = td <= 0.40f ? Color.Lerp(rimTop, rimMid, td / 0.40f) : Color.Lerp(rimMid, rimBot, (td - 0.40f) / 0.60f);
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 14f, bx + 2f, by + 2f, r + 2f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 12f);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 20f / 255f, 0.30f * ashd);

                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dFill = dRim + rimPx;
                        Color fill;
                        if (isNow)
                        {
                            float gx = rx / (bx * 0.95f);
                            float gy = (ry - by * 0.16f) / (by * 0.95f);
                            float gr = Mathf.Clamp01(Mathf.Sqrt(gx * gx + gy * gy) / 0.80f);
                            fill = Color.Lerp(fillTop, fillBot, gr);
                        }
                        else
                        {
                            fill = Color.Lerp(fillBot, fillTop, ny);
                        }
                        if (dFill < 0f)
                        {
                            float topEdge = (cy + by) - strokePx - rimPx;
                            if (topEdge - y < 8f)
                                fill = Color.Lerp(fill, Color.white, (1f - Mathf.SmoothStep(2f, 8f, topEdge - y)) * 0.35f);
                        }
                        Color c = Color.Lerp(fill, rim, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, outerStroke, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2CheckCircle(int sz)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float cx = (sz - 1) * 0.5f, cy = (sz - 1) * 0.5f + 2f;
            float rOut = 44f, ringPx = 6f;
            Color hi = Hex("#7BE83E"), lo = Hex("#279C0B");
            for (int y = 0; y < sz; y++)
                for (int x = 0; x < sz; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    Color outC = Color.clear;
                    float ds = Mathf.Sqrt(dx * dx + (dy + 6f) * (dy + 6f)) - rOut;
                    float ash = Mathf.Clamp01(0.5f - ds / 6f);
                    if (ash > 0.002f) outC = new Color(0f, 0f, 0f, 0.32f * ash);

                    float d = Mathf.Sqrt(dx * dx + dy * dy) - rOut;
                    float a = SmoothAlpha(d);
                    if (a > 0.001f)
                    {
                        float gx = (dx + rOut * 0.20f) / (rOut * 1.4f);
                        float gy = (dy - rOut * 0.36f) / (rOut * 1.4f);
                        Color c = Color.Lerp(hi, lo, Mathf.Clamp01(Mathf.Sqrt(gx * gx + gy * gy)));
                        float s1 = SdSegment(dx, dy, -15f, 0f, -3f, -12f) - 5.6f;
                        float s2 = SdSegment(dx, dy, -3f, -12f, 17f, 13f) - 5.6f;
                        float chk = SmoothAlpha(Mathf.Min(s1, s2));
                        if (chk > 0.001f) c = Color.Lerp(c, Color.white, chk);
                        c = Color.Lerp(c, Color.white, Mathf.Clamp01(0.5f + (d + ringPx) * 0.9f));
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[y * sz + x] = outC;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2WinGlow(int sz)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f, maxR = sz * 0.5f;
            Color glowC = new Color(1f, 186f / 255f, 50f / 255f, 1f);
            for (int y = 0; y < sz; y++)
                for (int x = 0; x < sz; x++)
                {
                    float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / maxR;
                    float a;
                    if (r <= 0.38f) a = Mathf.Lerp(0.85f, 0.32f, r / 0.38f);
                    else if (r <= 0.68f) { float u = (r - 0.38f) / 0.30f; a = 0.32f * (1f - u) * (1f - u); }
                    else a = 0f;
                    px[y * sz + x] = a > 0.002f ? new Color(glowC.r, glowC.g, glowC.b, a) : Color.clear;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-287 K2 dotted spark firework burst matching mk2.py spark(cx, cy, r, pal, n=54)
        static Texture2D MakeK2SparkFirework(int sz, int seed, Color[] pal)
        {
            var t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f, maxR = sz * 0.42f;
            Color core0 = Hex("#FFF6C8"), core1 = Hex("#FFB52E"), core2 = Hex("#FF7A10");
            for (int y = 0; y < sz; y++)
                for (int x = 0; x < sz; x++)
                {
                    float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (maxR * 0.52f);
                    if (r < 1f)
                    {
                        Color gc = r < 0.30f ? Color.Lerp(core0, core1, r / 0.30f) : Color.Lerp(core1, core2, (r - 0.30f) / 0.70f);
                        float ga = (r < 0.30f ? Mathf.Lerp(1f, 0.7f, r / 0.30f) : Mathf.Lerp(0.7f, 0f, (r - 0.30f) / 0.70f)) * 0.72f;
                        px[y * sz + x] = new Color(gc.r, gc.g, gc.b, ga);
                    }
                }
            var rng = new System.Random(seed);
            const int rays = 54;
            float scale = sz / 260f;
            Color tipC = Hex("#FFFBE6");
            for (int k = 0; k < rays; k++)
            {
                float a = 6.283185f * k / rays + ((float)rng.NextDouble() * 0.10f - 0.05f);
                float q = maxR * (0.60f + (float)rng.NextDouble() * 0.45f);
                for (int z = 0; z < 14; z++)
                {
                    float u = 0.12f + 0.88f * z / 13f;
                    float dx = Mathf.Cos(a) * q * u;
                    float dy = Mathf.Sin(a) * q * u - maxR * 0.16f * u * u;
                    float dr = (1.0f + 1.7f * u) * scale;
                    Color dc = z > 11 ? tipC : pal[Mathf.Min(pal.Length - 1, z / 5)];
                    float da = z > 9 ? 0.95f : (0.35f + 0.05f * z);
                    int x0 = Mathf.Max(0, Mathf.FloorToInt(c + dx - dr - 2f));
                    int x1 = Mathf.Min(sz - 1, Mathf.CeilToInt(c + dx + dr + 2f));
                    int y0 = Mathf.Max(0, Mathf.FloorToInt(c + dy - dr - 2f));
                    int y1 = Mathf.Min(sz - 1, Mathf.CeilToInt(c + dy + dr + 2f));
                    for (int py = y0; py <= y1; py++)
                        for (int pxX = x0; pxX <= x1; pxX++)
                        {
                            float dd = Mathf.Sqrt((pxX - (c + dx)) * (pxX - (c + dx)) + (py - (c + dy)) * (py - (c + dy))) - dr;
                            float aa = SmoothAlpha(dd) * da;
                            if (aa > 0.002f) px[py * sz + pxX] = BlendOver(px[py * sz + pxX], new Color(dc.r, dc.g, dc.b, aa));
                        }
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        [MenuItem("CityBlast/Generate U-287 K2 Shading & Celebration Kit")]
        public static void GenerateK2ShadingKit()
        {
            Save(UiDir, "ui-k2-offer-frame.png", MakeK2GoldFrame(280, 280, 60f, Hex("#FFFAF0"), Hex("#FFE8C4"), false, 0f, 0f));
            Save(UiDir, "ui-k2-offer-tile.png", MakeK2OfferTile(160, 160));
            Save(UiDir, "ui-k2-chest-frame.png", MakeK2GoldFrame(280, 184, 56f, Hex("#2460CC"), Hex("#103A90"), false, 0.28f, 0.35f));
            Save(UiDir, "ui-k2-gift-day7.png", MakeK2GoldFrame(280, 196, 56f, Hex("#FFF3B0"), Hex("#F08A14"), true, 0.50f, 0.14f));
            Save(UiDir, "ui-k2-bar-track.png", MakeK2BarTrack(240, 84));
            Save(UiDir, "ui-k2-bar-green.png", MakeK2BarGreen(240, 64));
            Save(UiDir, "ui-k2-gift-bg.png", MakeK2GiftBg(256, 512));
            Save(UiDir, "ui-k2-gift-tile-done.png", MakeK2GiftTile(264, 332, false, Hex("#3766B8"), Hex("#204792"), Hex("#0B2A6C"), Hex("#061A45"), Hex("#3F5F9F"), Hex("#2B4580")));
            Save(UiDir, "ui-k2-gift-tile-now.png", MakeK2GiftTile(264, 332, true, Hex("#FFF0A8"), Hex("#FDBB30"), Hex("#C96D0A"), Hex("#5E2F05"), Color.white, Hex("#FFEEB8")));
            Save(UiDir, "ui-k2-gift-tile-next.png", MakeK2GiftTile(264, 332, false, Hex("#3766B8"), Hex("#204792"), Hex("#0B2A6C"), Hex("#061A45"), Hex("#C9D4EA"), Hex("#8EA5CF")));
            Save(UiDir, "ui-k2-gift-glow.png", MakeK1GiftGlow(320, 384));
            Save(UiDir, "ui-k2-check-circle.png", MakeK2CheckCircle(112));
            Save(UiDir, "ui-k2-win-glow.png", MakeK2WinGlow(512));
            Save(UiDir, "ui-k2-fw-gold.png", MakeK2SparkFirework(512, 11, new[] { Hex("#FFE27A"), Hex("#FFC02E"), Hex("#FF8A1F") }));
            Save(UiDir, "ui-k2-fw-ice.png", MakeK2SparkFirework(512, 12, new[] { Hex("#E6F7FF"), Hex("#6FD0FF"), Hex("#2A9CFF") }));
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated U-287 K2 Shading & Celebration Kit (15 PNGs) in Assets/Resources/UI/.");
        }

        // U-337: Matching rounded-rect inner mask for ui-k2-hud-dock-mask.png (tracks halved gold rim cleanly)
        static Texture2D MakeK2RoundedMask(int w, int h, float r, float padX, float padTop, float padBot, float insetPx)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, bx = (w - padX * 2f) * 0.5f - insetPx, by = (h - padTop - padBot) * 0.5f - insetPx;
            float cy = padBot + (h - padTop - padBot) * 0.5f;
            float rr = Mathf.Max(4f, r - insetPx);
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float a = SmoothAlpha(SdRoundedBox(x - cx, y - cy, bx, by, rr));
                    px[iy * W + ix] = a > 0.001f ? new Color(1f, 1f, 1f, a) : Color.clear;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337: Matching rounded-rect inner mask for ui-k-home-avatar-mask.png (217x217, tucks 4.5px under halved avatar gold rim so corners never tear)
        static Texture2D MakeU337AvatarMask(int w, int h, float padPx, float r)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bx = w * 0.5f - padPx, by = h * 0.5f - padPx;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(0.5f - SdRoundedBox(x - cx, y - cy, bx, by, r) * 0.9f);
                    px[y * w + x] = a > 0.001f ? new Color(1f, 1f, 1f, a) : Color.clear;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337: Hollow squircle gold rim for Home avatar (exact 248x267 pixel dims, halved gold rim & hairline outer brown, unclipped soft shadow)
        static Texture2D MakeU337AvatarRim(int w, int h, float r, float strokePx, float rimPx, float padX, float padTop, float padBot)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, bx = (w - padX * 2f) * 0.5f, by = (h - padTop - padBot) * 0.5f, cy = padBot + by;
            Color outerCol = Hex("#5E2F05");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 11f, bx + 2f, by + 2f, r + 2f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 18f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float dRim = dOut + strokePx;
                    float dHole = dRim + rimPx;
                    if (ashd > 0.002f && dHole > -2f) outC = new Color(0f, 0f, 0f, 0.34f * ashd * Mathf.Clamp01((dHole + 2f) * 0.5f));
                    float aOut = SmoothAlpha(dOut);
                    float aRing = aOut * (1f - SmoothAlpha(dHole));
                    if (aRing > 0.001f)
                    {
                        Color innerLip = Hex("#8C4A0A");
                        Color c = Color.Lerp(GoldGradK2(ny), innerLip, Mathf.Clamp01(0.5f - (dHole + 1.4f) * 0.9f * s_aa) * 0.55f);
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aRing;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static float GlSmooth(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / Mathf.Max(1e-5f, e1 - e0));
            return t * t * (3f - 2f * t);
        }

        // U-337: Home Level CTA button (1023x412, exact mk.py 45-deg bottom-left-to-top-right stripes, inner outline, gloss & unclipped shadow; halved gold rim + hairline brown outer)
        static Texture2D MakeU337HomeCta(int w, int h, float r, Color topC, Color botC, Color innerCol, float strokePx, float rimPx, float innerPx, float padX, float padTop, float padBot)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = (w - 1) * 0.5f, bx = (w - padX * 2f) * 0.5f, by = (h - padTop - padBot) * 0.5f, cy = padBot + by;
            Color outerCol = Hex("#5E2F05");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int x = 0; x < w; x++)
                {
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 13f, bx + 2f, by + 2f, r + 2f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 20f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 0f, 0.35f * ashd);

                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = Mathf.Clamp01(0.5f - dOut * 0.85f);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dInner = dRim + rimPx;
                        float dFill = dInner + innerPx;
                        Color fill = Color.Lerp(botC, topC, ny);
                        // Exact 45-deg bottom-left to top-right diagonal stripes (matches mk.py 56px tile @ 3.07x = 172px period)
                        float st = Mathf.Repeat((x - y) / 172f, 1f);
                        float stripe = GlSmooth(0.01f, 0.03f, st) * (1f - GlSmooth(0.49f, 0.51f, st));
                        fill = Color.Lerp(fill, Color.white, stripe * 0.085f);
                        float innerTop = (cy + by) - strokePx - rimPx - innerPx;
                        float innerBot = (cy - by) + strokePx + rimPx + innerPx;
                        if (innerTop - y >= 0f && innerTop - y < 28f)
                            fill = Color.Lerp(fill, Color.white, (1f - GlSmooth(4f, 28f, innerTop - y)) * 0.24f);
                        if (y - innerBot >= 0f && y - innerBot < 34f)
                            fill = Color.Lerp(fill, new Color(0f, 0f, 0.14f, 1f), (1f - GlSmooth(0f, 34f, y - innerBot)) * 0.14f);
                        Color c = Color.Lerp(fill, innerCol, Mathf.Clamp01(0.5f + dFill * 0.85f));
                        c = Color.Lerp(c, GoldGradK2(ny), Mathf.Clamp01(0.5f + dInner * 0.85f));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.85f));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[y * w + x] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337: Exact POINTY-TOP Home hex badge (366x397, flat sides at x=+-r, vertices at top/bottom; exact silhouette 297x340, chevron gloss & halved gold rim)
        static float SdHexPointy(float px, float py, float r)
        {
            const float kx = -0.8660254f, ky = 0.5f, kz = 0.57735027f;
            float ax = Mathf.Abs(py), ay = Mathf.Abs(px);
            float dot = 2f * Mathf.Min(kx * ax + ky * ay, 0f);
            ax -= dot * kx; ay -= dot * ky;
            ax -= Mathf.Clamp(ax, -kz * r, kz * r);
            ay -= r;
            return Mathf.Sqrt(ax * ax + ay * ay) * Mathf.Sign(ay);
        }

        static float DistToSeg(float px, float py, float ax, float ay, float bx, float by)
        {
            float vx = bx - ax, vy = by - ay;
            float l2 = vx * vx + vy * vy;
            float t = l2 > 1e-5f ? Mathf.Clamp01(((px - ax) * vx + (py - ay) * vy) / l2) : 0f;
            float dx = px - (ax + t * vx), dy = py - (ay + t * vy);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        static Texture2D MakeU337HomeHex(int w, int h, Color topC, Color midC, Color botC, Color innerCol, float strokePx, float rimPx, float innerPx)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            // Matches original ui-k-hex-blue.png opaque bbox x=[34..330] (w=297), y_top=[17..356] (h=340) -> Unity y_up cy=209.5
            float cx = 182.5f, cy = 209.5f;
            float hexR = 139.5f;
            Color outerCol = Hex("#5E2F05");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((y - (cy - 170f)) / 340f);
                for (int x = 0; x < w; x++)
                {
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdHexPointy(rx, ry + 16f, hexR + 1f) - 10f;
                    float ashd = Mathf.Clamp01(0.5f - ds / 22f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0.04f, 0.08f, 0.20f, 0.36f * ashd);

                    float dOut = SdHexPointy(rx, ry, hexR) - 9f;
                    float aOut = Mathf.Clamp01(0.5f - dOut * 0.85f);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx;
                        float dInner = dRim + rimPx;
                        float dFill = dInner + innerPx;
                        // Radial gradient centered at (50%, 35% from top = cy+49) matching original ui-k-hex-blue/amber
                        float distC = Mathf.Clamp01(Mathf.Sqrt(rx * rx + (ry - 49f) * (ry - 49f)) / 215f);
                        Color fill = distC < 0.55f ? Color.Lerp(topC, midC, distC / 0.55f) : Color.Lerp(midC, botC, (distC - 0.55f) / 0.45f);
                        // Crisp white top chevron gloss matching mk.py M20 31 L50 14 L80 31
                        float dChev = Mathf.Min(DistToSeg(rx, ry, -84f, 54f, 0f, 102f), DistToSeg(rx, ry, 0f, 102f, 84f, 54f));
                        if (dChev < 8.5f)
                        {
                            float hiA = 1f - GlSmooth(5.5f, 8.2f, dChev);
                            fill = Color.Lerp(fill, Color.white, hiA * 0.46f);
                        }
                        Color c = Color.Lerp(fill, innerCol, Mathf.Clamp01(0.5f + dFill * 0.85f));
                        c = Color.Lerp(c, GoldGradK2(ny), Mathf.Clamp01(0.5f + dInner * 0.85f));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.85f));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[y * w + x] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-281 K2 Shop hero radial sky (#8FE0FF -> #2B86EE 45% -> #0F3F9F at 50% 78% from top)
        static Texture2D MakeK2ShopHeroBg(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float cx = w * 0.5f, cy = h * 0.22f;
            float maxR = Mathf.Sqrt((w * 0.5f) * (w * 0.5f) + (h * 0.78f) * (h * 0.78f));
            Color c0 = Hex("#8FE0FF"), c1 = Hex("#2B86EE"), c2 = Hex("#0F3F9F");
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float r = Mathf.Clamp01(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / maxR);
                    px[y * w + x] = r <= 0.45f ? Color.Lerp(c0, c1, r / 0.45f) : Color.Lerp(c1, c2, (r - 0.45f) / 0.55f);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-281 K2 Shop bottom bar for multi-item bundle cards (top flat, bottom rounded r=46px, inset sheen & shade)
        static Texture2D MakeK2ShopBar(int w, int h, Color topC, Color botC, float rBot = 46f)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f, bx = w * 0.5f - 1f, by = h * 0.5f - 1f;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01(y / Mathf.Max(1f, h - 1));
                Color baseC = Color.Lerp(botC, topC, ny);
                float distTop = (h - 1) - y;
                if (distTop < 7f) baseC = Color.Lerp(baseC, Color.white, (1f - GlSmooth(1f, 7f, distTop)) * 0.28f);
                if (y < 22f) baseC = Color.Lerp(baseC, new Color(0f, 0f, 0.12f, 1f), (1f - GlSmooth(0f, 22f, y)) * 0.35f);
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float a = SmoothAlpha(SdRoundedBoxAsym(x - cx, y - cy, bx, by, 0f, rBot));
                    px[iy * W + ix] = a > 0.001f ? new Color(baseC.r, baseC.g, baseC.b, a) : Color.clear;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2GoldFrameCustom(int w, int h, float r, Color fillTop, Color fillBot,
            float strokePx, float rimPx, float padX, float padTop, float padBot, float topGlossA, float botShadeA,
            Color? innerStrokeCol = null, float innerStrokePx = 0f, float specOrbA = 0f, float shAlpha = 0.42f)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, bx = (w - padX * 2f) * 0.5f, by = (h - padTop - padBot) * 0.5f, cy = padBot + by;
            // Safe shadow strictly contained within padBot so bottom shadow never clips into a flat horizontal bar
            float shOff = Mathf.Min(14f, padBot * 0.40f);
            float shExp = Mathf.Min(3f, padX * 0.20f);
            float shBlur = Mathf.Min(18f, Mathf.Max(6f, (padBot - shOff - shExp) * 1.45f));
            Color outerCol = Hex("#5E2F05");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + shOff, bx + shExp, by + shExp, r + shExp);
                    float ashd = Mathf.Clamp01(0.5f - ds / shBlur);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 0f, shAlpha * ashd);
                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx, dInner = dRim + rimPx, dFill = dInner + innerStrokePx;
                        Color fill = Color.Lerp(fillBot, fillTop, ny);
                        if (dFill < 0f)
                        {
                            float innerTop = (cy + by) - strokePx - rimPx - innerStrokePx;
                            float innerBot = (cy - by) + strokePx + rimPx + innerStrokePx;
                            if (topGlossA > 0.001f && innerTop - y >= 0f && innerTop - y < 12f)
                                fill = Color.Lerp(fill, Color.white, (1f - GlSmooth(2f, 12f, innerTop - y)) * topGlossA);
                            if (specOrbA > 0.001f)
                            {
                                float sx = (rx + bx * 0.44f) / Mathf.Max(20f, bx * 0.48f);
                                float sy = (ry - by * 0.46f) / Mathf.Max(16f, by * 0.40f);
                                float orb = Mathf.Clamp01(1f - Mathf.Sqrt(sx * sx + sy * sy));
                                fill = Color.Lerp(fill, Color.white, orb * orb * specOrbA);
                            }
                            if (botShadeA > 0.001f && y - innerBot >= 0f && y - innerBot < 22f)
                                fill = Color.Lerp(fill, new Color(0f, 0f, 0.12f, 1f), (1f - GlSmooth(0f, 22f, y - innerBot)) * botShadeA);
                        }
                        Color c = fill;
                        if (innerStrokeCol.HasValue && innerStrokePx > 0.01f)
                            c = Color.Lerp(c, innerStrokeCol.Value, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, GoldGradK2(ny), Mathf.Clamp01(0.5f + dInner * 0.9f * s_aa));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2PillBar(int w, int h, Color topC, Color botC, float insetTopDark, float botRimAlpha)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f + (botRimAlpha > 0f ? 2f : 0f);
            float bx = w * 0.5f - 2f, by = h * 0.5f - (botRimAlpha > 0f ? 4f : 2f), r = by;
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    if (botRimAlpha > 0.001f)
                    {
                        float ab = SmoothAlpha(SdRoundedBox(rx, ry + 4f, bx, by, r));
                        if (ab > 0.001f) outC = new Color(1f, 1f, 1f, botRimAlpha * ab);
                    }
                    float a = SmoothAlpha(SdRoundedBox(rx, ry, bx, by, r));
                    if (a > 0.001f)
                    {
                        float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                        Color c = Color.Lerp(botC, topC, ny);
                        if (insetTopDark > 0.001f && (cy + by) - y < 12f)
                            c = Color.Lerp(c, Color.black, Mathf.Clamp01(1f - ((cy + by) - y) / 12f) * insetTopDark);
                        c.a = a;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeK2BtnGrey(int w, int h)
        {
            int W = Mathf.RoundToInt(w * s_aa), H = Mathf.RoundToInt(h * s_aa);
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            float padX = 16f, padTop = 10f, padBot = 26f;
            float cx = (w - 1) * 0.5f, bx = (w - padX * 2f) * 0.5f, by = (h - padTop - padBot) * 0.5f, cy = padBot + by;
            // U-337: halve silver rim (12->6.5), hairline outer stroke (6->1.5), thin inner stroke (8->2.5)
            float r = Mathf.Min(by, 56f), strokePx = 1.5f, rimPx = 6.5f, inPx = 2.5f;
            Color c0 = Hex("#94A6C2"), c1 = Hex("#687B99"), c2 = Hex("#4B5B76"), inCol = Hex("#35435B"), rimLo = Hex("#9BAAC2"), rimHi = Hex("#E2EAF5"), outCol = Hex("#243047");
            for (int iy = 0; iy < H; iy++)
            {
                float y = (iy + 0.5f) / s_aa - 0.5f;
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                float td = 1f - ny;
                Color baseC = td <= 0.5f ? Color.Lerp(c0, c1, td / 0.5f) : Color.Lerp(c1, c2, (td - 0.5f) / 0.5f);
                Color rimC = Color.Lerp(rimLo, rimHi, ny);
                for (int ix = 0; ix < W; ix++)
                {
                    float x = (ix + 0.5f) / s_aa - 0.5f;
                    float rx = x - cx, ry = y - cy;
                    Color outC = new Color(0f, 0f, 0f, 0.34f * Mathf.Clamp01(0.5f - SdRoundedBox(rx, ry + 14f, bx + 2f, by + 2f, r + 2f) / 10f));
                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx, dIn = dRim + rimPx, dFill = dIn + inPx;
                        Color fill = baseC;
                        if (dFill < 0f)
                        {
                            float sp = Mathf.Clamp01(1f - Mathf.Sqrt(((rx + bx * 0.55f) / 68f) * ((rx + bx * 0.55f) / 68f) + ((ry - by * 0.52f) / 18f) * ((ry - by * 0.52f) / 18f))) * 0.30f;
                            fill = Color.Lerp(fill, Color.white, sp);
                        }
                        Color c = Color.Lerp(fill, inCol, Mathf.Clamp01(0.5f + dFill * 0.9f * s_aa));
                        c = Color.Lerp(c, rimC, Mathf.Clamp01(0.5f + dIn * 0.9f * s_aa));
                        c = Color.Lerp(c, outCol, Mathf.Clamp01(0.5f + dRim * 0.9f * s_aa));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[iy * W + ix] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337 (#19): Thin-rim gold arch header tab behind Home Hard!/Boss! CTA (440x220, exact solid bbox L13 R14 T14 B9, hairline brown stroke)
        static Texture2D MakeU337CtaHead(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float padL = 13f, padR = 14f, padTop = 14f, padBot = 9f;
            float bx = (w - padL - padR) * 0.5f, by = (h - padTop - padBot) * 0.5f;
            float cx = padL + bx, cy = padBot + by;
            float strokePx = 2.25f;
            Color outerCol = Hex("#5E2F05");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int x = 0; x < w; x++)
                {
                    float rx = x - cx, ry = y - cy;
                    float dOut = SdRoundedBoxAsym(rx, ry, bx, by, 76f, 4f);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut <= 0.001f) { px[y * w + x] = Color.clear; continue; }
                    float dRim = dOut + strokePx;
                    Color fill = GoldGradK2(ny);
                    float topEdge = (cy + by) - strokePx;
                    if (topEdge - y >= 0f && topEdge - y < 22f)
                        fill = Color.Lerp(fill, Color.white, (1f - GlSmooth(2f, 22f, topEdge - y)) * 0.38f);
                    Color c = Color.Lerp(fill, outerCol, Mathf.Clamp01(0.5f + dRim * 0.85f));
                    c.a = aOut;
                    px[y * w + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337 (#19): Thin-rim tilted Home CTA bonus coin tag (304x304, exact solid bbox L18 R17 T15 B27, halved gold rim & hairline brown stroke)
        static Texture2D MakeU337CtaTag(int w, int h, Color fillTop, Color fillBot, Color innerCol)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float padX = 18f, padTop = 15f, padBot = 27f;
            float bx = (w - padX * 2f) * 0.5f, by = (h - padTop - padBot) * 0.5f;
            float cx = (w - 1) * 0.5f, cy = padBot + by;
            float r = 56f, strokePx = 2.25f, rimPx = 10.5f, innerPx = 4.0f;
            Color outerCol = Hex("#5E2F05");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int x = 0; x < w; x++)
                {
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 11f, bx + 2f, by + 2f, r + 2f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 18f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 0f, 0.34f * ashd);

                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx, dInner = dRim + rimPx, dFill = dInner + innerPx;
                        Color fill = Color.Lerp(fillBot, fillTop, ny);
                        float innerTop = (cy + by) - strokePx - rimPx - innerPx;
                        if (dFill < 0f && innerTop - y >= 0f && innerTop - y < 22f)
                            fill = Color.Lerp(fill, Color.white, (1f - GlSmooth(2f, 22f, innerTop - y)) * 0.28f);
                        Color c = Color.Lerp(fill, innerCol, Mathf.Clamp01(0.5f + dFill * 0.85f));
                        c = Color.Lerp(c, GoldGradK2(ny), Mathf.Clamp01(0.5f + dInner * 0.85f));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.85f));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[y * w + x] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337 (#19): Thin-rim bottom-flush active tab pod (510x498, exact solid bbox L16 R16 T13 B0, halved gold rim & hairline brown stroke)
        static Texture2D MakeU337TabActive(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float padX = 16f, padTop = 13f;
            float bx = (w - padX * 2f) * 0.5f, by = (h - padTop + 40f) * 0.5f;
            float cx = (w - 1) * 0.5f, cy = -40f + by;
            float rTop = 78f, strokePx = 2.25f, rimPx = 10.5f;
            Color outerCol = Hex("#5E2F05"), topC = Hex("#3896FA"), midC = Hex("#247CF0"), botC = Hex("#1659CA");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((float)y / Mathf.Max(1f, h - padTop));
                for (int x = 0; x < w; x++)
                {
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBoxAsym(rx, ry, bx + 2f, by + 2f, rTop + 2f, 0f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 16f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 0f, 0.24f * ashd);

                    float dOut = SdRoundedBoxAsym(rx, ry, bx, by, rTop, 0f);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx, dFill = dRim + rimPx;
                        float distC = Mathf.Clamp01(Mathf.Sqrt(rx * rx + (y - h * 0.62f) * (y - h * 0.62f)) / 280f);
                        Color fill = Color.Lerp(botC, topC, ny);
                        fill = Color.Lerp(fill, Hex("#6AD4FF"), (1f - distC) * 0.32f);
                        float innerTop = (h - padTop) - strokePx - rimPx;
                        if (dFill < 0f && innerTop - y >= 0f && innerTop - y < 22f)
                            fill = Color.Lerp(fill, Color.white, (1f - GlSmooth(2f, 22f, innerTop - y)) * 0.30f);
                        Color c = Color.Lerp(fill, GoldGradK2(ny), Mathf.Clamp01(0.5f + dFill * 0.85f));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.85f));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[y * w + x] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-337 (#19): Thin-rim gold/navy City Map title plaque (312x138, exact solid bbox L12 R12 T10 B24, halved gold rim & hairline brown stroke)
        static Texture2D MakeU337HexPlate(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            float padX = 12f, padTop = 10f, padBot = 24f;
            float bx = (w - padX * 2f) * 0.5f, by = (h - padTop - padBot) * 0.5f;
            float cx = (w - 1) * 0.5f, cy = padBot + by;
            float r = 40f, strokePx = 2.25f, rimPx = 8.5f;
            Color outerCol = Hex("#5E2F05"), topC = Hex("#1F57B8"), botC = Hex("#0E3280");
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Clamp01((y - (cy - by)) / Mathf.Max(1f, by * 2f));
                for (int x = 0; x < w; x++)
                {
                    float rx = x - cx, ry = y - cy;
                    Color outC = Color.clear;
                    float ds = SdRoundedBox(rx, ry + 10f, bx + 2f, by + 2f, r + 2f);
                    float ashd = Mathf.Clamp01(0.5f - ds / 16f);
                    ashd = ashd * ashd * (3f - 2f * ashd);
                    if (ashd > 0.002f) outC = new Color(0f, 0f, 0f, 0.34f * ashd);

                    float dOut = SdRoundedBox(rx, ry, bx, by, r);
                    float aOut = SmoothAlpha(dOut);
                    if (aOut > 0.001f)
                    {
                        float dRim = dOut + strokePx, dFill = dRim + rimPx;
                        Color fill = Color.Lerp(botC, topC, ny);
                        float innerTop = (cy + by) - strokePx - rimPx;
                        if (dFill < 0f && innerTop - y >= 0f && innerTop - y < 16f)
                            fill = Color.Lerp(fill, Color.white, (1f - GlSmooth(2f, 16f, innerTop - y)) * 0.22f);
                        Color c = Color.Lerp(fill, GoldGradK2(ny), Mathf.Clamp01(0.5f + dFill * 0.85f));
                        c = Color.Lerp(c, outerCol, Mathf.Clamp01(0.5f + dRim * 0.85f));
                        c.a = aOut;
                        outC = BlendOver(outC, c);
                    }
                    px[y * w + x] = outC;
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        [MenuItem("CityBlast/Generate U-281 K2 Shop & Sales Kit")]
        public static void GenerateK2ShopKit()
        {
            Save(UiDir, "ui-k2-shop-bg.png", MakeK1VerticalGrad(256, 512, Hex("#1A55BF"), Hex("#081D52")));
            Save(UiDir, "ui-k2-shop-hero-bg.png", MakeK2ShopHeroBg(256, 256));
            Save(UiDir, "ui-k2-shop-pill-red.png", MakeK2GoldFrameCustom(280, 148, 48f, Hex("#FF6A4A"), Hex("#C81E14"), 6f, 12f, 14f, 8f, 24f, 0.28f, 0.24f));
            Save(UiDir, "ui-k2-shop-bar-orange.png", MakeK2ShopBar(280, 160, Hex("#FF9D2A"), Hex("#C9560A"), 46f));
            Save(UiDir, "ui-k2-shop-bar-blue.png", MakeK2ShopBar(280, 160, Hex("#3B8BFF"), Hex("#123F9C"), 46f));
            Save(UiDir, "ui-k2-shop-one-pink.png", MakeK2GoldFrameCustom(280, 196, 56f, Hex("#E0529A"), Hex("#8A1C58"), 6f, 16f, 16f, 10f, 30f, 0.30f, 0.30f));
            Save(UiDir, "ui-k2-shop-one-blue.png", MakeK2GoldFrameCustom(280, 196, 56f, Hex("#3B8BFF"), Hex("#123F9C"), 6f, 16f, 16f, 10f, 30f, 0.30f, 0.30f));
            Save(UiDir, "ui-k2-shop-one-orange.png", MakeK2GoldFrameCustom(280, 196, 56f, Hex("#FF9D2A"), Hex("#C9560A"), 6f, 16f, 16f, 10f, 30f, 0.30f, 0.30f));
            Save(UiDir, "ui-k2-piggy-track.png", MakeK2PillBar(240, 68, Hex("#2C0420"), Hex("#2C0420"), 0.45f, 0.18f));
            Save(UiDir, "ui-k2-piggy-fill.png", MakeK2PillBar(240, 52, Hex("#FFE88A"), Hex("#F59A14"), 0f, 0f));
            Save(UiDir, "ui-k2-btn-grey.png", MakeK2BtnGrey(280, 160));
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated U-281 K2 Shop & Sales Kit (11 PNGs) in Assets/Resources/UI/.");
        }

        [MenuItem("CityBlast/Generate U-314 3x HD UI Chrome Sprites")]
        public static void GenerateU314Chrome3x()
        {
            try
            {
                // U-337 (Khai 01/01 22:35): 3x HD (PPU 300) keeping exact curved frames, stripes, gold rim & colors with ~50% thinner gold rim & hairline brown outer stroke
                s_aa = 1.5f;
                Save(UiDir, "ui-k-card-blue.png", MakeK1CardFrame(360, 380, 60f, 148f, 120f, 8f, 8f, 30f, 1.5f, 7.5f, 2.0f, Hex("#6B3605"), Hex("#082058"), Hex("#1950B8"), Hex("#0C2B74"), -14f));
                Save(UiDir, "ui-k-card-hard.png", MakeK1CardFrame(360, 380, 60f, 148f, 120f, 8f, 8f, 30f, 1.5f, 7.5f, 2.0f, Hex("#6B3605"), Hex("#200648"), Hex("#6320BD"), Hex("#340C7A"), -14f));
                Save(UiDir, "ui-k-card-boss.png", MakeK1CardFrame(360, 380, 60f, 148f, 120f, 8f, 8f, 30f, 1.5f, 7.5f, 2.0f, Hex("#6B3605"), Hex("#4E0A0C"), Hex("#B8201E"), Hex("#6C0E10"), -14f));
                Save(UiDir, "ui-k-card-mask.png", MakeK1CardMask(360, 380, 60f, 148f, 120f, 8f, 8f, 30f, insetPx: 11f));
                Save(UiDir, "ui-k-header-blue.png", MakeK1HeaderPlaque(848, 236, Hex("#2C6FE0"), Hex("#123F9C")));
                Save(UiDir, "ui-k-header-hard.png", MakeK1HeaderPlaque(848, 236, Hex("#8A3FF0"), Hex("#5116AC")));
                Save(UiDir, "ui-k-header-red.png", MakeK1HeaderPlaque(848, 236, Hex("#EE4C3A"), Hex("#B81818")));
                Save(UiDir, "ui-k-well-cream.png", MakeK0WellCream(256, 256));
                Save(UiDir, "ui-k-well-mask.png", MakeK0WellMask(256, 256));
                Save(UiDir, "ui-k-btn-green.png", MakeK1Button(360, 228, Hex("#79EA40"), Hex("#4FCF25"), Hex("#36B012"), Hex("#1F8A0C"), 0.55f));
                Save(UiDir, "ui-k-btn-blue.png", MakeK1Button(360, 228, Hex("#5CC4FF"), Hex("#2A92F4"), Hex("#1470D6"), Hex("#0E55AB"), 0.50f));
                Save(UiDir, "ui-k-offer-frame.png", MakeK0GoldCard(280, 280, 60f, 60f, 10f, 8f, 24f, 1.5f, 7.5f, 0f, Color.clear, Hex("#FFF6E4"), Hex("#FFF2D8"), 0.5f, Hex("#FBE9C4"), 0f, 0f, -12f, 2f, new Color(0f, 0f, 0f, 0.30f)));
                Save(UiDir, "ui-k-offer-bar.png", MakeK0OfferBar(780, 148));
                Save(UiDir, "ui-k-offer-tile.png", MakeK0OfferTile(160, 160));
                Save(UiDir, "ui-k-chest-frame.png", MakeK0GoldCard(280, 184, 56f, 56f, 10f, 8f, 24f, 1.5f, 7.5f, 0f, Color.clear, Hex("#2460CC"), Hex("#1A4DB0"), 0.5f, Hex("#103A90"), 0f, 0f, -12f, 2f, new Color(0f, 0f, 0f, 0.30f)));
                Save(UiDir, "ui-k-coin-pill.png", MakeRoundedChrome(240, 84, 40f, 2f, 4f, Hex("#FFF8EB"), Hex("#F7E6C4"), Hex("#7A450A"), Color.white, Hex("#DFC18A"), false));
                Save(UiDir, "ui-k-badge-navy.png", MakeRoundedChrome(96, 72, 34f, 5f, 4f, Hex("#1A52B8"), Hex("#0D2F7A"), Hex("#FFE27A"), Hex("#4A85EE"), Hex("#092159"), glossBand: false));
                Save(UiDir, "ui-k-badge-green.png", MakeRoundedChrome(96, 72, 34f, 5f, 4f, Hex("#7AE842"), Hex("#259C12"), Color.white, Hex("#C8FF9E"), Hex("#1A780B"), glossBand: true));
                Save(UiDir, "ui-k-badge-red.png", MakeK1RoundBadge(96, Hex("#E3241C"), Color.white));
                Save(UiDir, "ui-k-badge-plus.png", MakeK1RoundBadge(96, Hex("#36B012"), Color.white));
                Save(UiDir, "ui-k-badge-zero.png", MakeK1RoundBadge(96, Hex("#637698"), Color.white));
                Save(UiDir, "ui-k-boost-on.png", MakeK1BoostTile(232, 240, Hex("#54C4FF"), Hex("#1E7FE8"), Hex("#3CD81F"), borderPx: 7.5f));
                Save(UiDir, "ui-k-boost-off.png", MakeK1BoostTile(232, 240, Hex("#4FB4FF"), Hex("#1C74E0"), Hex("#0D4EA6"), borderPx: 5f));
                Save(UiDir, "ui-k-boost-empty.png", MakeK1BoostTile(232, 240, Hex("#8EA5C9"), Hex("#607AA6"), Hex("#455D88"), borderPx: 5f));
                Save(UiDir, "ui-k-boost-lock.png", MakeK1BoostTile(232, 240, Hex("#627CB8"), Hex("#3D558F"), Hex("#1E356B"), borderPx: 5f));

                Save(UiDir, "ui-k2-offer-frame.png", MakeK2GoldFrame(280, 280, 60f, Hex("#FFFAF0"), Hex("#FFE8C4"), false, 0f, 0f));
                Save(UiDir, "ui-k2-offer-tile.png", MakeK2OfferTile(160, 160));
                Save(UiDir, "ui-k2-chest-frame.png", MakeK2GoldFrame(280, 184, 56f, Hex("#2460CC"), Hex("#103A90"), false, 0.28f, 0.35f));
                Save(UiDir, "ui-k2-gift-day7.png", MakeK2GoldFrame(280, 196, 56f, Hex("#FFF3B0"), Hex("#F08A14"), true, 0.50f, 0.14f));
                Save(UiDir, "ui-k2-bar-track.png", MakeK2BarTrack(240, 84));
                Save(UiDir, "ui-k2-gift-tile-done.png", MakeK2GiftTile(264, 332, false, Hex("#3766B8"), Hex("#204792"), Hex("#0B2A6C"), Hex("#061A45"), Hex("#3F5F9F"), Hex("#2B4580")));
                Save(UiDir, "ui-k2-gift-tile-now.png", MakeK2GiftTile(264, 332, true, Hex("#FFF0A8"), Hex("#FDBB30"), Hex("#C96D0A"), Hex("#5E2F05"), Color.white, Hex("#FFEEB8")));
                Save(UiDir, "ui-k2-gift-tile-next.png", MakeK2GiftTile(264, 332, false, Hex("#3766B8"), Hex("#204792"), Hex("#0B2A6C"), Hex("#061A45"), Hex("#C9D4EA"), Hex("#8EA5CF")));
                Save(UiDir, "ui-k2-shop-pill-red.png", MakeK2GoldFrameCustom(280, 148, 48f, Hex("#FF6A4A"), Hex("#C81E14"), 1.5f, 6.5f, 14f, 8f, 24f, 0.28f, 0.24f));
                Save(UiDir, "ui-k2-shop-bar-orange.png", MakeK2ShopBar(280, 160, Hex("#FF9D2A"), Hex("#C9560A"), 46f));
                Save(UiDir, "ui-k2-shop-bar-blue.png", MakeK2ShopBar(280, 160, Hex("#3B8BFF"), Hex("#123F9C"), 46f));
                Save(UiDir, "ui-k2-shop-one-pink.png", MakeK2GoldFrameCustom(280, 196, 56f, Hex("#E0529A"), Hex("#8A1C58"), 1.5f, 8f, 16f, 10f, 30f, 0.30f, 0.30f));
                Save(UiDir, "ui-k2-shop-one-blue.png", MakeK2GoldFrameCustom(280, 196, 56f, Hex("#3B8BFF"), Hex("#123F9C"), 1.5f, 8f, 16f, 10f, 30f, 0.30f, 0.30f));
                Save(UiDir, "ui-k2-shop-one-orange.png", MakeK2GoldFrameCustom(280, 196, 56f, Hex("#FF9D2A"), Hex("#C9560A"), 1.5f, 8f, 16f, 10f, 30f, 0.30f, 0.30f));
                Save(UiDir, "ui-k2-piggy-track.png", MakeK2PillBar(240, 68, Hex("#2C0420"), Hex("#2C0420"), 0.45f, 0.18f));
                Save(UiDir, "ui-k2-piggy-fill.png", MakeK2PillBar(240, 52, Hex("#FFE88A"), Hex("#F59A14"), 0f, 0f));
                Save(UiDir, "ui-k2-btn-grey.png", MakeK2BtnGrey(280, 160));

                // U-337: Matching halved gold rim + hairline outer brown stroke for Home & Play HUD chrome (exact pixel dimensions, interiors, unclipped shadows & 9-slice margins preserved)
                Save(UiDir, "ui-k-home-pill-cream.png", MakeK2GoldFrameCustom(280, 118, 37.3f, Hex("#FFF8EA"), Hex("#F7E2BD"), 1.5f, 4.5f, 10f, 6.7f, 16f, 0f, 0f, shAlpha: 0.34f));
                Save(UiDir, "ui-k-home-gear-frame.png", MakeK2GoldFrameCustom(152, 166, 38f, Hex("#3F8DFF"), Hex("#123F9C"), 1.5f, 5.5f, 12f, 10f, 22.7f, 0.22f, 0f, shAlpha: 0.36f));
                Save(UiDir, "ui-k2-hud-pause.png", MakeK2GoldFrameCustom(136, 136, 34f, Hex("#338BF5"), Hex("#1554BA"), 1.5f, 5.0f, 12f, 8.7f, 16f, 0.26f, 0.10f, shAlpha: 0.36f));
                Save(UiDir, "ui-k2-hud-meter.png", MakeK2GoldFrameCustom(240, 92, 36.6f, Hex("#091A45"), Hex("#0B1F50"), 1.5f, 4.5f, 10f, 6.7f, 12f, 0f, 0f, shAlpha: 0.34f));
                Save(UiDir, "ui-k2-hud-dock.png", MakeK2GoldFrameCustom(280, 216, 62f, Hex("#245AC4"), Hex("#103484"), 1.5f, 6.5f, 14f, 10.7f, 26f, 0.24f, 0.14f, shAlpha: 0.38f));
                Save(UiDir, "ui-k2-hud-dock-mask.png", MakeK2RoundedMask(280, 216, 62f, 14f, 10.7f, 26f, 8.2f));
                Save(UiDir, "ui-k2-hud-boost-off.png", MakeK2GoldFrameCustom(196, 200, 46f, Hex("#44A8F9"), Hex("#1C6ED2"), 1.5f, 5.5f, 14f, 10.7f, 22f, 0.24f, 0.08f, specOrbA: 0.52f, shAlpha: 0.36f));
                Save(UiDir, "ui-k2-hud-boost-on.png", MakeK2GoldFrameCustom(196, 200, 46f, Hex("#FFDE66"), Hex("#D37E12"), 1.5f, 5.5f, 14f, 10.7f, 22f, 0.24f, 0.06f, specOrbA: 0.44f, shAlpha: 0.36f));
                Save(UiDir, "ui-k2-btn-blast-red.png", MakeK2GoldFrameCustom(280, 184, 52f, Hex("#F85642"), Hex("#C41D14"), 1.5f, 6.0f, 12f, 8.7f, 20f, 0.34f, 0.14f, innerStrokeCol: Hex("#8E0F0A"), innerStrokePx: 3.5f, specOrbA: 0.48f, shAlpha: 0.36f));
                Save(UiDir, "ui-k2-btn-blast-grey.png", MakeK2GoldFrameCustom(280, 184, 52f, Hex("#9BA8BF"), Hex("#4F5D78"), 1.5f, 6.0f, 12f, 8.7f, 20f, 0.24f, 0.12f, innerStrokeCol: Hex("#36435A"), innerStrokePx: 3.5f, specOrbA: 0.32f, shAlpha: 0.34f));

                s_aa = 1.6f;
                Save(UiDir, "ui-k2-bar-green.png", MakeK2BarGreen(240, 64));

                s_aa = 1.75f;
                Save(UiDir, "ui-k-btn-x.png", MakeK0CloseX(156));

                s_aa = 2.0f;
                Save(UiDir, "ui-k-bar-track.png", MakeRoundedChrome(240, 72, 34f, 4f, 8f, Hex("#061A45"), Hex("#0B2A6C"), Hex("#041232"), Hex("#041438"), Hex("#164096"), glossBand: false));
                Save(UiDir, "ui-notch-green.png", MakeRoundedChrome(32, 96, 14f, 4f, 3f, Hex("#6BFF7B"), Hex("#24D448"), Hex("#0D471A"), Color.white, Hex("#169930"), glossBand: false));
                Save(UiDir, "ui-k-bonus-hard.png", MakeK1BonusTag(212, 228, Hex("#4A16A0")));
                Save(UiDir, "ui-k-bonus-boss.png", MakeK1BonusTag(212, 228, Hex("#8C161B")));
                Save(UiDir, "ui-pill-dark-trans.png", MakeRoundedChrome(280, 84, 38f, 2f, 4f, new Color(0.06f, 0.11f, 0.22f, 0.86f), new Color(0.03f, 0.06f, 0.15f, 0.90f), new Color(0.28f, 0.46f, 0.72f, 0.65f), new Color(0.45f, 0.70f, 1f, 0.25f), Color.black, false));
                Save(UiDir, "ui-btn-plus.png", MakeRoundedChrome(96, 96, 22f, 2f, 7f, Hex("#5DF249"), Hex("#1D9E24"), Hex("#105414"), Hex("#BAFFA8"), Hex("#106E18"), true));
                Save(UiDir, "ui-pill-node-label.png", MakeRoundedChrome(220, 62, 26f, 2f, 4f, Color.white, Hex("#EFF4FA"), Hex("#1C3463"), Color.white, Hex("#D5E1F2"), false));

                s_aa = 1.0f;
                Save(UiDir, "ui-k-home-avatar-rim.png", MakeU337AvatarRim(248, 267, 68f, 2.25f, 9.5f, 16f, 16f, 33f));
                Save(UiDir, "ui-k-home-avatar-mask.png", MakeU337AvatarMask(217, 217, 7.0f, 61.5f));
                Save(UiDir, "ui-k-cta-head.png", MakeU337CtaHead(440, 220));
                Save(UiDir, "ui-k-cta-tag-hard.png", MakeU337CtaTag(304, 304, Hex("#7B2FE3"), Hex("#4914A4"), Hex("#2A0C66")));
                Save(UiDir, "ui-k-cta-tag-boss.png", MakeU337CtaTag(304, 304, Hex("#E33B2E"), Hex("#961317"), Hex("#5A080C")));
                Save(UiDir, "ui-k-tab-active.png", MakeU337TabActive(510, 498));
                Save(UiDir, "ui-k-hex-plate.png", MakeU337HexPlate(312, 138));
                Save(UiDir, "ui-k-cta-normal.png", MakeU337HomeCta(1023, 412, 118f, Hex("#3F8DFF"), Hex("#123F9C"), Hex("#0A2358"), 2.25f, 11f, 5.5f, 19f, 14f, 37f));
                Save(UiDir, "ui-k-cta-hard.png", MakeU337HomeCta(1023, 412, 118f, Hex("#9A4BFF"), Hex("#4F12A8"), Hex("#2A0C66"), 2.25f, 11f, 5.5f, 19f, 14f, 37f));
                Save(UiDir, "ui-k-cta-boss.png", MakeU337HomeCta(1023, 412, 118f, Hex("#F35546"), Hex("#B81F1C"), Hex("#6B0A0A"), 2.25f, 11f, 5.5f, 19f, 14f, 37f));
                Save(UiDir, "ui-k-hex-blue.png", MakeU337HomeHex(366, 397, Hex("#6FD0FF"), Hex("#2580E8"), Hex("#0F479F"), Hex("#0A3176"), 2.25f, 10f, 4.5f));
                Save(UiDir, "ui-k-hex-amber.png", MakeU337HomeHex(366, 397, Hex("#FFD98A"), Hex("#F58A1F"), Hex("#B94A08"), Hex("#0A3176"), 2.25f, 10f, 4.5f));
                Save(UiDir, "ui-k2-fw-gold.png", MakeK2SparkFirework(1024, 11, new[] { Hex("#FFE27A"), Hex("#FFC02E"), Hex("#FF8A1F") }));
                Save(UiDir, "ui-k2-fw-ice.png", MakeK2SparkFirework(896, 12, new[] { Hex("#E6F7FF"), Hex("#6FD0FF"), Hex("#2A9CFF") }));
                Save(UiDir, "ui-node-done.png", MakeMapNode(256, Hex("#6FD4FF"), Hex("#166EE0"), Hex("#9AE5FF"), Hex("#122D5E"), false));
                Save(UiDir, "ui-node-cur.png", MakeMapNode(324, Hex("#6DF550"), Hex("#1AA824"), Hex("#FFD93B"), Hex("#7D4704"), true));
                Save(UiDir, "ui-node-lock.png", MakeMapNode(256, Hex("#BDC8D6"), Hex("#69788C"), Hex("#DCE4EE"), Hex("#323C4A"), false));
                Save(UiDir, "ui-node-hard-cur.png", MakeMapNode(324, Hex("#C77CFF"), Hex("#6B1BD4"), Hex("#FFD93B"), Hex("#3D1268"), true));
                Save(UiDir, "ui-node-boss-cur.png", MakeMapNode(324, Hex("#FF7D5C"), Hex("#D62018"), Hex("#FFD93B"), Hex("#660E0A"), true));
                Save(UiDir, "ui-ribbon-wide.png", MakeWideRibbon(800, 220, Hex("#FFCF45"), Hex("#F78914"), Hex("#D65906"), Hex("#B54103"), Hex("#732601"), Hex("#FFF4B8"), Hex("#632402")));
                Save(UiDir, "ui-ic-white-eye.png", MakeEyeIcon(192));
            }
            finally
            {
                s_aa = 1f;
            }
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated U-314 3x HD UI Chrome Sprites (58 PNGs) in Assets/Resources/UI/.");
        }

        [MenuItem("CityBlast/Generate U-314 Crisp Track, Badges & Eye Sprites")]
        public static void GenerateU314CrispBadgesAndTrack()
        {
            try
            {
                s_aa = 2.0f;
                Save(UiDir, "ui-k-bar-track.png", MakeRoundedChrome(240, 72, 34f, 4f, 8f, Hex("#061A45"), Hex("#0B2A6C"), Hex("#041232"), Hex("#041438"), Hex("#164096"), glossBand: false));
                Save(UiDir, "ui-notch-green.png", MakeRoundedChrome(32, 96, 14f, 4f, 3f, Hex("#6BFF7B"), Hex("#24D448"), Hex("#0D471A"), Color.white, Hex("#169930"), glossBand: false));

                s_aa = 1.5f;
                Save(UiDir, "ui-k-badge-navy.png", MakeRoundedChrome(96, 72, 34f, 5f, 4f, Hex("#1A52B8"), Hex("#0D2F7A"), Hex("#FFE27A"), Hex("#4A85EE"), Hex("#092159"), glossBand: false));
                Save(UiDir, "ui-k-badge-green.png", MakeRoundedChrome(96, 72, 34f, 5f, 4f, Hex("#7AE842"), Hex("#259C12"), Color.white, Hex("#C8FF9E"), Hex("#1A780B"), glossBand: true));
                Save(UiDir, "ui-k-badge-red.png", MakeK1RoundBadge(96, Hex("#E3241C"), Color.white));
                Save(UiDir, "ui-k-badge-plus.png", MakeK1RoundBadge(96, Hex("#36B012"), Color.white));
                Save(UiDir, "ui-k-badge-zero.png", MakeK1RoundBadge(96, Hex("#637698"), Color.white));

                s_aa = 1.0f;
                Save(UiDir, "ui-ic-white-eye.png", MakeEyeIcon(192));
            }
            finally
            {
                s_aa = 1f;
            }
            AssetDatabase.Refresh();
            Debug.Log("[V3ChromeGenerator] Generated U-314 Crisp Track, Badges & Eye Sprites (8 PNGs) in Assets/Resources/UI/.");
        }

        static Texture2D FloodFillCrop(Texture2D src, int x0, int y0, int w, int h, int maxOut, bool keepAspect)
        {
            var pix = src.GetPixels(x0, y0, w, h);
            var isBg = new bool[w * h];
            var q = new Queue<int>();
            bool IsWhite(Color c) { return c.r > 0.87f && c.g > 0.87f && c.b > 0.87f && Mathf.Abs(c.r - c.g) < 0.08f && Mathf.Abs(c.g - c.b) < 0.08f; }

            for (int x = 0; x < w; x++)
            {
                int i1 = x, i2 = (h - 1) * w + x;
                if (IsWhite(pix[i1])) { isBg[i1] = true; q.Enqueue(i1); }
                if (IsWhite(pix[i2])) { isBg[i2] = true; q.Enqueue(i2); }
            }
            for (int y = 0; y < h; y++)
            {
                int i1 = y * w, i2 = y * w + (w - 1);
                if (!isBg[i1] && IsWhite(pix[i1])) { isBg[i1] = true; q.Enqueue(i1); }
                if (!isBg[i2] && IsWhite(pix[i2])) { isBg[i2] = true; q.Enqueue(i2); }
            }
            int[] dx = { -1, 1, 0, 0 }, dy = { 0, 0, -1, 1 };
            while (q.Count > 0)
            {
                int idx = q.Dequeue(); int cx = idx % w, cy = idx / w;
                for (int d = 0; d < 4; d++)
                {
                    int nx = cx + dx[d], ny = cy + dy[d];
                    if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
                    int ni = ny * w + nx;
                    if (!isBg[ni] && IsWhite(pix[ni])) { isBg[ni] = true; q.Enqueue(ni); }
                }
            }
            int minX = w, minY = h, maxX = -1, maxY = -1;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (isBg[i]) { pix[i] = Color.clear; continue; }
                    bool edge = (x > 0 && isBg[i - 1]) || (x < w - 1 && isBg[i + 1]) || (y > 0 && isBg[i - w]) || (y < h - 1 && isBg[i + w]);
                    if (edge) { float lum = (pix[i].r + pix[i].g + pix[i].b) / 3f; if (lum > 0.62f) pix[i].a = Mathf.Clamp01((0.92f - lum) / 0.30f); }
                    if (pix[i].a > 0.08f) { if (x < minX) minX = x; if (x > maxX) maxX = x; if (y < minY) minY = y; if (y > maxY) maxY = y; }
                }
            if (maxX < minX) { minX = 0; minY = 0; maxX = w - 1; maxY = h - 1; }
            int bw = maxX - minX + 1, bh = maxY - minY + 1;
            int pad = Mathf.Max(6, Mathf.RoundToInt(Mathf.Max(bw, bh) * 0.04f));
            int tw = keepAspect ? bw + pad * 2 : Mathf.Max(bw, bh) + pad * 2;
            int th = keepAspect ? bh + pad * 2 : Mathf.Max(bw, bh) + pad * 2;
            var crop = new Texture2D(tw, th, TextureFormat.RGBA32, false);
            var buf = new Color[tw * th];
            int ox = (tw - bw) / 2, oy = (th - bh) / 2;
            for (int y = 0; y < bh; y++)
                for (int x = 0; x < bw; x++)
                    buf[(oy + y) * tw + (ox + x)] = pix[(minY + y) * w + (minX + x)];
            crop.SetPixels(buf); crop.Apply();

            float scale = Mathf.Min(1f, (float)maxOut / Mathf.Max(tw, th));
            int ow = Mathf.Max(16, Mathf.RoundToInt(tw * scale));
            int oh = Mathf.Max(16, Mathf.RoundToInt(th * scale));
            var rt = RenderTexture.GetTemporary(ow, oh, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(crop, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var res = new Texture2D(ow, oh, TextureFormat.RGBA32, false);
            res.ReadPixels(new Rect(0, 0, ow, oh), 0, 0); res.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(crop);
            return res;
        }
    }
}
