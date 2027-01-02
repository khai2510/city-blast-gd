// Automatic Unity asset import pipeline for CityBlast.
// Ensures all UI/Home/Cards PNGs import as crisp Sprite (2D and UI) with NPOT=None,
// Clamp wrap, AlphaIsTransparency, mathematically measured 9-slice borders, and UI mipmaps
// for icons/art rendered below 0.5x source size (U-314); all 3D tx-* and la-* textures import
// as Default textures with mipmaps and anisotropic filtering; and mobile targets (iOS/Android)
// use ASTC_4x4 for all UI, full-screen backgrounds, and la-* backdrop textures, keeping
// ASTC_6x6 strictly for 3D tiling tx-* textures (U-90, U-314).
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CityBlast.EditorTools
{
    public class CityBlastAssetPipeline : AssetPostprocessor
    {
        public const string AppIconAssetPath = "Assets/AppIcon/CityBlastAppIcon.png";

        static bool IsAppIcon(string assetPath)
        {
            return string.Equals(assetPath, AppIconAssetPath, System.StringComparison.OrdinalIgnoreCase);
        }

        static bool Is3DTexture(string assetPath)
        {
            var file = Path.GetFileName(assetPath);
            if (!assetPath.StartsWith("Assets/Resources/UI/")) return false;
            return file.StartsWith("tx-")
                || file == "la-atlas.png"
                || file == "la-sand.png"
                || file == "la-skyline.png";
        }

        static bool ShouldUseAstc4x4ForUI(string fileNameNoExt, int w, int h, Vector4 border)
        {
            // U-314 (DO-NET.md): ALL UI sprites and full-screen backgrounds use ASTC 4x4; only tx-* keeps 6x6.
            return true;
        }

        // U-314: Enable mipmaps + Trilinear filtering strictly for non-9-slice UI sprites displayed below half
        // their source pixel size (ratio > 2.0 at 1320x2868) per DO-NET.md ("Tren 2,0 bat mip").
        static bool ShouldEnableUIMipmaps(string assetPath, string fileNameNoExt, int w, int h, Vector4 border)
        {
            if (border != Vector4.zero) return false;
            if (fileNameNoExt == "ic-coin"
                || fileNameNoExt == "ic-coin-gold"
                || fileNameNoExt == "ic-coin-stack"
                || fileNameNoExt.StartsWith("ic-coins-pack-")
                || fileNameNoExt == "ic-tnt"
                || fileNameNoExt == "ic-tnt3"
                || fileNameNoExt == "ic-ball"
                || fileNameNoExt == "ic-sky"
                || fileNameNoExt == "ic-net"
                || fileNameNoExt == "ic-hand"
                || fileNameNoExt == "ic-daily"
                || fileNameNoExt == "ic-piggy"
                || fileNameNoExt == "ic-home-v3"
                || fileNameNoExt == "ic-boosts"
                || fileNameNoExt == "hm-avatar-v3"
                || fileNameNoExt.StartsWith("chest-steel-")
                || fileNameNoExt.StartsWith("ui-ic-white-")
                || fileNameNoExt == "ui-ic-no-ads"
                || fileNameNoExt == "fx-sparkle-4pt"
                || fileNameNoExt == "fx-sunburst-rays"
                || fileNameNoExt == "ui-k2-fw-ice")
                return Mathf.Max(w, h) >= 64;
            return false;
        }

        static void ApplyMobileOverride(TextureImporter imp, string platformName, int maxTexSize, TextureImporterFormat format)
        {
            var ps = imp.GetPlatformTextureSettings(platformName);
            if (string.IsNullOrEmpty(ps.name)) ps.name = platformName;
            ps.overridden = true;
            ps.maxTextureSize = maxTexSize;
            ps.format = format;
            ps.textureCompression = TextureImporterCompression.CompressedHQ;
            ps.compressionQuality = 100;
            ps.crunchedCompression = false;
            ps.allowsAlphaSplitting = false;
            ps.androidETC2FallbackOverride = AndroidETC2FallbackOverride.Quality32Bit;
            imp.SetPlatformTextureSettings(ps);
        }

        static void ClearMobileOverride(TextureImporter imp, string platformName)
        {
            var ps = imp.GetPlatformTextureSettings(platformName);
            if (string.IsNullOrEmpty(ps.name)) ps.name = platformName;
            ps.overridden = false;
            imp.SetPlatformTextureSettings(ps);
        }

        static float GetUiSpritePpu(string fileNameNoExt, int w)
        {
            // U-314: 3x HD vector UI chrome (PPU 300 -> exact 1.00x texel density at 1320x2868 scaleFactor=3)
            if (fileNameNoExt == "ui-k-bar-track" && w >= 400) return 400f;
            if ((fileNameNoExt == "ui-k-badge-navy" || fileNameNoExt == "ui-k-badge-green") && w >= 140) return 300f;
            if (fileNameNoExt == "ui-k2-bar-green" && w >= 360) return 320f;
            if ((fileNameNoExt == "ui-k-card-blue" || fileNameNoExt == "ui-k-card-hard" || fileNameNoExt == "ui-k-card-boss" || fileNameNoExt == "ui-k-card-mask") && w >= 500) return 300f;
            if ((fileNameNoExt == "ui-k-well-cream" || fileNameNoExt == "ui-k-well-mask") && w >= 360) return 300f;
            if ((fileNameNoExt == "ui-k-btn-green" || fileNameNoExt == "ui-k-btn-blue") && w >= 500) return 300f;
            if ((fileNameNoExt == "ui-k-offer-frame" || fileNameNoExt == "ui-k-chest-frame"
                || fileNameNoExt == "ui-k2-offer-frame" || fileNameNoExt == "ui-k2-chest-frame" || fileNameNoExt == "ui-k2-gift-day7"
                || fileNameNoExt == "ui-k2-hud-dock" || fileNameNoExt == "ui-k2-hud-dock-mask"
                || fileNameNoExt == "ui-k2-btn-blast-red" || fileNameNoExt == "ui-k2-btn-blast-grey"
                || fileNameNoExt == "ui-k2-shop-pill-red" || fileNameNoExt == "ui-k2-shop-bar-orange" || fileNameNoExt == "ui-k2-shop-bar-blue"
                || fileNameNoExt == "ui-k2-shop-one-pink" || fileNameNoExt == "ui-k2-shop-one-blue" || fileNameNoExt == "ui-k2-shop-one-orange"
                || fileNameNoExt == "ui-k2-btn-grey" || fileNameNoExt == "ui-k-home-pill-cream") && w >= 400) return 300f;
            if ((fileNameNoExt == "ui-k-offer-tile" || fileNameNoExt == "ui-k2-offer-tile") && w >= 220) return 300f;
            if ((fileNameNoExt == "ui-k-coin-pill" || fileNameNoExt == "ui-k2-bar-track"
                || fileNameNoExt == "ui-k2-piggy-track" || fileNameNoExt == "ui-k2-piggy-fill"
                || fileNameNoExt == "ui-k2-hud-pill-normal" || fileNameNoExt == "ui-k2-hud-pill-hard" || fileNameNoExt == "ui-k2-hud-pill-boss"
                || fileNameNoExt == "ui-k2-hud-meter") && w >= 340) return 300f;
            if ((fileNameNoExt == "ui-k2-gift-tile-done" || fileNameNoExt == "ui-k2-gift-tile-now" || fileNameNoExt == "ui-k2-gift-tile-next") && w >= 380) return 300f;
            if (fileNameNoExt == "ui-k2-hud-pause" && w >= 190) return 300f;
            if (fileNameNoExt == "ui-k2-hud-notch" && w >= 44) return 300f;
            if ((fileNameNoExt == "ui-k2-hud-boost-off" || fileNameNoExt == "ui-k2-hud-boost-on") && w >= 280) return 300f;
            if (fileNameNoExt == "ui-k-hex-plate" && w >= 300) return 300f;
            if (fileNameNoExt == "ui-k-hex-subpill" && w >= 280) return 300f;
            if (fileNameNoExt == "ui-k-tabbar-bg" && w >= 90) return 300f;
            if (fileNameNoExt == "ui-k-tab-active" && w >= 480) return 300f;
            return Is2xHdChrome(fileNameNoExt, w) ? 200f : 100f;
        }

        static bool Is2xHdChrome(string fileNameNoExt, int w)
        {
            if (fileNameNoExt.StartsWith("ui-k2-")
                && fileNameNoExt != "ui-k2-gift-bg" && fileNameNoExt != "ui-k2-gift-glow"
                && fileNameNoExt != "ui-k2-shop-bg" && fileNameNoExt != "ui-k2-shop-hero-bg"
                && fileNameNoExt != "ui-k2-win-glow" && fileNameNoExt != "ui-k2-fw-gold" && fileNameNoExt != "ui-k2-fw-ice"
                && fileNameNoExt != "ui-k2-title-cleared" && fileNameNoExt != "ui-k2-star-gold") return true;
            if (fileNameNoExt.StartsWith("ui-k-")
                && fileNameNoExt != "ui-k-well-rays" && fileNameNoExt != "ui-k-skyline-tile" && fileNameNoExt != "ui-k-dim-bot"
                && fileNameNoExt != "ui-k-gift-bg" && fileNameNoExt != "ui-k-gift-glow" && fileNameNoExt != "ui-k-win-glow"
                && fileNameNoExt != "ui-k-fw-gold" && fileNameNoExt != "ui-k-fw-ice"
                && fileNameNoExt != "ui-k-home-vignette") return true;
            if (fileNameNoExt == "ui-panel-clean" || fileNameNoExt == "ui-panel-lose-b" || fileNameNoExt == "ui-card-shop" || fileNameNoExt == "ui-card-shop-gold" || fileNameNoExt == "ui-dock-gameplay")
                return w >= 512;
            if (fileNameNoExt == "ui-sq-blue") return w >= 320;
            if (fileNameNoExt == "ui-btn-sq-navy") return w >= 288;
            if (fileNameNoExt == "ui-btn-green-rect" || fileNameNoExt == "ui-btn-teal-rect") return w >= 720;
            if (fileNameNoExt == "ui-header-lose-red") return w >= 900;
            if (fileNameNoExt == "ui-btn-gold-rect" || fileNameNoExt == "ui-btn-red-rect") return w >= 640;
            if (fileNameNoExt == "ui-pill-area" || fileNameNoExt == "ui-pill-cream") return w >= 560;
            if (fileNameNoExt == "ui-bar-track-dark") return w >= 640;
            if (fileNameNoExt == "ui-bar-fill-white") return w >= 480;
            // U-314: 2x upgraded legacy 9-slice sprites
            if (fileNameNoExt == "ui-pill-dark-trans") return w >= 520;
            if (fileNameNoExt == "ui-btn-plus") return w >= 180;
            if (fileNameNoExt == "ui-pill-node-label") return w >= 420;
            if (fileNameNoExt == "btn-hard") return w >= 680;
            return false;
        }

        static bool IsUISprite(string assetPath)
        {
            if (!assetPath.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase)) return false;
            if (Is3DTexture(assetPath)) return false;
            return assetPath.StartsWith("Assets/Resources/UI/")
                || assetPath.StartsWith("Assets/Resources/Home/")
                || assetPath.StartsWith("Assets/Resources/Cards/");
        }

        // Exact 9-slice borders in source texture pixels: Vector4(left, bottom, right, top)
        public static Vector4 GetSpriteBorder(string fileNameNoExt, int w, int h)
        {
            float ks = GetUiSpritePpu(fileNameNoExt, w) >= 290f ? 1.5f : 1f;
            // U-282 K2 Play HUD Kit (2x/3x HD, PPU 200/300; matches DG-2/K2/mk2.py)
            if (fileNameNoExt == "ui-k2-hud-pause") return new Vector4(48, 52, 48, 44) * ks;
            if (fileNameNoExt == "ui-k2-hud-pill-normal" || fileNameNoExt == "ui-k2-hud-pill-hard" || fileNameNoExt == "ui-k2-hud-pill-boss")
                return new Vector4(52, 0, 52, 0) * ks;
            if (fileNameNoExt == "ui-k2-hud-meter") return new Vector4(50, 0, 50, 0) * ks;
            if (fileNameNoExt == "ui-k2-hud-notch") return new Vector4(0, 18, 0, 18) * ks;
            if (fileNameNoExt == "ui-k2-hud-boost-off" || fileNameNoExt == "ui-k2-hud-boost-on")
                return new Vector4(64, 70, 64, 60) * ks;
            if (fileNameNoExt == "ui-k2-hud-dock" || fileNameNoExt == "ui-k2-hud-dock-mask")
                return new Vector4(80, 90, 80, 74) * ks;
            if (fileNameNoExt == "ui-k2-btn-blast-red" || fileNameNoExt == "ui-k2-btn-blast-grey")
                return new Vector4(76, 82, 76, 68) * ks;
            if (fileNameNoExt == "ui-k2-hud-badge-red" || fileNameNoExt.StartsWith("ic-hud-keep-") || fileNameNoExt == "ui-ic-white-crack-light")
                return Vector4.zero;

            // U-281 K2 Shop & Sales Kit (2x/3x HD, PPU 200/300; matches DG-2/K2/mk2.py)
            if (fileNameNoExt == "ui-k2-shop-pill-red") return new Vector4(66, 74, 66, 58) * ks;
            if (fileNameNoExt == "ui-k2-shop-bar-orange" || fileNameNoExt == "ui-k2-shop-bar-blue") return new Vector4(50, 50, 50, 16) * ks;
            if (fileNameNoExt == "ui-k2-shop-one-pink" || fileNameNoExt == "ui-k2-shop-one-blue" || fileNameNoExt == "ui-k2-shop-one-orange")
                return new Vector4(78, 86, 78, 76) * ks;
            if (fileNameNoExt == "ui-k2-btn-grey") return new Vector4(76, 82, 76, 68) * ks;
            if (fileNameNoExt == "ui-k2-shop-bg" || fileNameNoExt == "ui-k2-shop-hero-bg") return Vector4.zero;

            // U-287 K2 Shading & Celebration Kit (2x/3x HD, PPU 200/300; matches DG-2/K2/mk2.py)
            if (fileNameNoExt == "ui-k2-offer-frame") return new Vector4(78, 92, 78, 76) * ks;
            if (fileNameNoExt == "ui-k2-offer-tile") return new Vector4(42, 42, 42, 42) * ks;
            if (fileNameNoExt == "ui-k2-chest-frame") return new Vector4(78, 86, 78, 76) * ks;
            if (fileNameNoExt == "ui-k2-gift-day7") return new Vector4(78, 86, 78, 76) * ks;
            if (fileNameNoExt == "ui-k2-bar-track" || fileNameNoExt == "ui-k2-bar-green"
                || fileNameNoExt == "ui-k2-piggy-track" || fileNameNoExt == "ui-k2-piggy-fill")
            {
                // U-363(3): +4 px inset guarantees 9-slice caps terminate well inside the horizontally uniform center band (0 seam under bilinear UV)
                float cap = Mathf.Min(Mathf.Ceil(h * 0.5f) + 4f, Mathf.Floor(w * 0.45f));
                return new Vector4(cap, 0, cap, 0);
            }
            if (fileNameNoExt == "ui-k2-gift-tile-done" || fileNameNoExt == "ui-k2-gift-tile-now" || fileNameNoExt == "ui-k2-gift-tile-next")
                return new Vector4(74, 80, 74, 68) * ks;
            if (fileNameNoExt == "ui-k2-gift-bg" || fileNameNoExt == "ui-k2-gift-glow" || fileNameNoExt == "ui-k2-check-circle"
                || fileNameNoExt == "ui-k2-win-glow" || fileNameNoExt == "ui-k2-fw-gold" || fileNameNoExt == "ui-k2-fw-ice"
                || fileNameNoExt == "ui-k2-title-cleared" || fileNameNoExt == "ui-k2-star-gold")
                return Vector4.zero;

            // U-279 K1 Card Kit (2x/3x HD, PPU 200/300)
            if (fileNameNoExt == "ui-k-card-blue" || fileNameNoExt == "ui-k-card-hard" || fileNameNoExt == "ui-k-card-boss" || fileNameNoExt == "ui-k-card-mask")
                return new Vector4(158, 156, 158, 92) * ks;
            if (fileNameNoExt == "ui-k-header-blue" || fileNameNoExt == "ui-k-header-hard" || fileNameNoExt == "ui-k-header-red")
                return Vector4.zero;   // full-aspect arched plaque (Simple) so top curve & cylindrical vignette stay exact
            if (fileNameNoExt == "ui-k-well-cream") return new Vector4(66, 66, 66, 66) * ks;
            if (fileNameNoExt == "ui-k-well-mask") return new Vector4(58, 58, 58, 58) * ks;
            if (fileNameNoExt == "ui-k-btn-green" || fileNameNoExt == "ui-k-btn-blue") return new Vector4(110, 100, 110, 88) * ks;
            if (fileNameNoExt == "ui-k-offer-frame") return new Vector4(78, 86, 78, 76) * ks;
            if (fileNameNoExt == "ui-k-offer-bar") return Vector4.zero;   // full-aspect bar with baked skyline watermark
            if (fileNameNoExt == "ui-k-offer-tile") return new Vector4(42, 42, 42, 42) * ks;
            if (fileNameNoExt == "ui-k-chest-frame") return new Vector4(78, 86, 78, 76) * ks;
            if (fileNameNoExt == "ui-k-bar-track" || fileNameNoExt == "ui-k-bar-green" || fileNameNoExt == "ui-k-coin-pill"
                || fileNameNoExt == "ui-k-badge-navy" || fileNameNoExt == "ui-k-badge-green")
            {
                float cap = Mathf.Min(Mathf.Round(h * 0.5f), Mathf.Floor(w * 0.45f));
                return new Vector4(cap, 0, cap, 0);
            }
            if (fileNameNoExt == "ui-k-gift-tile-done" || fileNameNoExt == "ui-k-gift-tile-now" || fileNameNoExt == "ui-k-gift-tile-next")
                return new Vector4(68, 68, 68, 68) * ks;
            // U-285 K1 Home (Option A) & shared K1 TabBar (2x/3x HD, PPU 200/300)
            if (fileNameNoExt == "ui-k-home-pill-cream") return new Vector4(50, 56, 50, 44) * ks;
            if (fileNameNoExt == "ui-k-hex-plate") return new Vector4(42, 46, 42, 34) * ks;
            if (fileNameNoExt == "ui-k-hex-subpill")
            {
                float cap = Mathf.Min(Mathf.Round(h * 0.5f), Mathf.Floor(w * 0.45f));
                return new Vector4(cap, 0, cap, 0);
            }
            if (fileNameNoExt == "ui-k-tabbar-bg") return new Vector4(4, 8, 4, 28) * ks;
            if (fileNameNoExt == "ui-k-tab-active") return new Vector4(76, 8, 76, 76) * ks;
            if (fileNameNoExt == "ui-k-home-vignette" || fileNameNoExt == "ui-k-home-avatar-rim" || fileNameNoExt == "ui-k-home-avatar-mask"
                || fileNameNoExt == "ui-k-home-btn-plus" || fileNameNoExt == "ui-k-home-gear-frame"
                || fileNameNoExt == "ui-k-hex-blue" || fileNameNoExt == "ui-k-hex-amber" || fileNameNoExt == "ui-k-dot-bang"
                || fileNameNoExt == "ui-k-cta-normal" || fileNameNoExt == "ui-k-cta-hard" || fileNameNoExt == "ui-k-cta-boss"
                || fileNameNoExt == "ui-k-cta-head" || fileNameNoExt == "ui-k-cta-tag-hard" || fileNameNoExt == "ui-k-cta-tag-boss")
                return Vector4.zero;
            if (fileNameNoExt == "ui-k-btn-x" || fileNameNoExt == "ui-k-well-rays" || fileNameNoExt == "ui-k-skyline-tile" || fileNameNoExt == "ui-k-dim-bot"
                || fileNameNoExt == "ui-k-boost-on" || fileNameNoExt == "ui-k-boost-off" || fileNameNoExt == "ui-k-boost-empty" || fileNameNoExt == "ui-k-boost-lock"
                || fileNameNoExt == "ui-k-badge-red" || fileNameNoExt == "ui-k-badge-plus" || fileNameNoExt == "ui-k-badge-zero"
                || fileNameNoExt == "ui-k-bonus-hard" || fileNameNoExt == "ui-k-bonus-boss"
                || fileNameNoExt == "ui-k-gift-bg" || fileNameNoExt == "ui-k-gift-glow" || fileNameNoExt == "ui-k-check-circle"
                || fileNameNoExt == "ui-k-win-glow" || fileNameNoExt == "ui-k-fw-gold" || fileNameNoExt == "ui-k-fw-ice")
                return Vector4.zero;

            if (fileNameNoExt == "panel" || fileNameNoExt.StartsWith("panel-"))
                return new Vector4(72, 72, 72, 72);

            float m = Is2xHdChrome(fileNameNoExt, w) ? 2f : 1f;
            if (fileNameNoExt == "ui-panel-clean" || fileNameNoExt == "ui-panel-lose-b")
                return new Vector4(44 * m, 44 * m, 44 * m, 44 * m);

            if (fileNameNoExt == "ui-header-lose-red")
                return new Vector4(56, 16, 56, 56);

            if (fileNameNoExt == "ui-panel-hard-gold" || fileNameNoExt == "ui-panel-boss-gold")
                return new Vector4(48 * m, 48 * m, 48 * m, 48 * m);

            if (fileNameNoExt == "ui-card-shop" || fileNameNoExt == "ui-card-shop-gold")
                return new Vector4(36 * m, 36 * m, 36 * m, 36 * m);

            if (fileNameNoExt == "ui-sq-blue" || fileNameNoExt == "ui-btn-sq-navy" || fileNameNoExt == "ui-pill-ice"
                || fileNameNoExt == "ui-tray-dark-gold"
                || fileNameNoExt == "ui-tile-gold" || fileNameNoExt == "ui-tip-warm" || fileNameNoExt == "ui-dock-gameplay"
                || fileNameNoExt == "ui-btn-green-rect" || fileNameNoExt == "ui-btn-teal-rect" || fileNameNoExt == "ui-btn-gold-rect" || fileNameNoExt == "ui-btn-red-rect"
                || fileNameNoExt == "ui-btn-red-dim" || fileNameNoExt == "ui-btn-plus" || fileNameNoExt == "ui-btn-danger-outline"
                || fileNameNoExt == "ui-badge-value-red" || fileNameNoExt == "ui-pill-price-amber")
                return new Vector4(32 * m, 32 * m, 32 * m, 32 * m);

            if (fileNameNoExt == "ui-tabbar-flat")
                return new Vector4(4, 0, 4, 16);

            if (fileNameNoExt == "ui-tab-on-gold")
                return new Vector4(36, 8, 36, 36);

            if (fileNameNoExt == "ui-ribbon-wide" || fileNameNoExt == "ui-ribbon-red" || fileNameNoExt == "ui-badge-play-tab")
                return new Vector4(72, 0, 72, 0);

            if (fileNameNoExt == "ui-pill-area" || fileNameNoExt == "ui-pill-cream" || fileNameNoExt == "ui-pill-hud-dark"
                || fileNameNoExt == "ui-pill-hud-hard" || fileNameNoExt == "ui-pill-hud-boss"
                || fileNameNoExt == "ui-bar-track-dark" || fileNameNoExt == "ui-bar-fill-white" || fileNameNoExt == "ui-pill-node-label"
                || fileNameNoExt == "ui-btn-play-green" || fileNameNoExt == "ui-pill-dark-trans" || fileNameNoExt == "ui-pill-soon-flat")
            {
                float cap = Mathf.Min(Mathf.Round(h * 0.5f), Mathf.Floor(w * 0.45f));
                return new Vector4(cap, 0, cap, 0);
            }

            if (fileNameNoExt == "tabbar")
                return new Vector4(104, 0, 104, 72);

            if (fileNameNoExt == "tab-on")
                return new Vector4(42, 38, 42, 38);

            if (fileNameNoExt == "bubble")
                return new Vector4(124, 86, 48, 44);

            if (fileNameNoExt == "ribbon" || fileNameNoExt == "ribbon-hard")
                return new Vector4(96, 0, 96, 0);

            // Full horizontal pills / capsule buttons / progress bars (never apply to 3-slice sub-pieces or round buttons)
            bool isSubPiece = fileNameNoExt.EndsWith("-l") || fileNameNoExt.EndsWith("-m") || fileNameNoExt.EndsWith("-r");
            if (!isSubPiece && fileNameNoExt != "btn-round")
            {
                if (fileNameNoExt.StartsWith("btn-") || fileNameNoExt.StartsWith("pill-") || fileNameNoExt.StartsWith("bar-"))
                {
                    float cap = Mathf.Min(Mathf.Round(h * 0.5f), Mathf.Floor(w * 0.45f));
                    return new Vector4(cap, 0, cap, 0);
                }
            }

            return Vector4.zero;
        }

        void OnPreprocessTexture()
        {
            var imp = (TextureImporter)assetImporter;
            if (IsAppIcon(assetPath))
            {
                imp.textureType = TextureImporterType.Default;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.mipmapEnabled = false;
                imp.sRGBTexture = true;
                imp.alphaSource = TextureImporterAlphaSource.None;
                imp.alphaIsTransparency = false;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.filterMode = FilterMode.Bilinear;
                imp.maxTextureSize = 1024;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.ignoreMipmapLimit = true;
                ClearMobileOverride(imp, "iPhone");
                ClearMobileOverride(imp, "Android");
            }
            else if (Is3DTexture(assetPath))
            {
                imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                var file = Path.GetFileName(assetPath);
                bool isSkyline = file == "la-skyline.png";
                bool isAtlas = file == "la-atlas.png";
                bool isRoad = file == "tx-road.png";

                imp.textureType = TextureImporterType.Default;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.mipmapEnabled = true;
                imp.mipMapsPreserveCoverage = isAtlas;
                if (isAtlas) imp.alphaTestReferenceValue = 0.35f;
                imp.sRGBTexture = true;
                imp.alphaIsTransparency = isSkyline || isAtlas;

                if (isAtlas)
                {
                    imp.wrapMode = TextureWrapMode.Clamp;
                }
                else if (isSkyline)
                {
                    imp.wrapModeU = TextureWrapMode.Repeat;
                    imp.wrapModeV = TextureWrapMode.Clamp;
                    imp.wrapModeW = TextureWrapMode.Clamp;
                }
                else if (isRoad)
                {
                    imp.wrapModeU = TextureWrapMode.Clamp;
                    imp.wrapModeV = TextureWrapMode.Repeat;
                    imp.wrapModeW = TextureWrapMode.Clamp;
                }
                else
                {
                    imp.wrapMode = TextureWrapMode.Repeat;
                }

                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = isRoad ? 8 : 4;
                int maxSize = (isSkyline || Mathf.Max(w, h) > 2048) ? 4096 : (Mathf.Max(w, h) > 1024 ? 2048 : 1024);
                imp.maxTextureSize = maxSize;
                imp.textureCompression = (isSkyline || isAtlas)
                    ? TextureImporterCompression.Uncompressed
                    : TextureImporterCompression.CompressedHQ;
                imp.compressionQuality = 100;

                // U-314 (DO-NET.md): Only 3D tiling tx-* uses ASTC 6x6; la-skyline/la-atlas/la-sand use ASTC 4x4.
                bool isTx = file.StartsWith("tx-");
                var mobFmt = (isTx && Mathf.Max(w, h) >= 256)
                    ? TextureImporterFormat.ASTC_6x6
                    : TextureImporterFormat.ASTC_4x4;
                ApplyMobileOverride(imp, "iPhone", maxSize, mobFmt);
                ApplyMobileOverride(imp, "Android", maxSize, mobFmt);
            }
            else if (IsUISprite(assetPath))
            {
                imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                var name = Path.GetFileNameWithoutExtension(assetPath);
                float ppu = GetUiSpritePpu(name, w);
                int maxSize = Mathf.Max(w, h) > 2048 ? 4096 : 2048;

                var border = GetSpriteBorder(name, w, h);
                bool useMip = ShouldEnableUIMipmaps(assetPath, name, w, h, border);

                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = ppu;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.mipmapEnabled = useMip;
                imp.ignoreMipmapLimit = true;
                imp.sRGBTexture = true;
                imp.alphaIsTransparency = true;
                imp.wrapMode = name == "ui-k-skyline-tile" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                imp.filterMode = useMip ? FilterMode.Trilinear : FilterMode.Bilinear;
                imp.maxTextureSize = maxSize;
                imp.textureCompression = TextureImporterCompression.Uncompressed;

                imp.spriteBorder = border;

                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteBorder = border;
                settings.spritePivot = new Vector2(0.5f, 0.5f);
                imp.SetTextureSettings(settings);

                var mobFmt = ShouldUseAstc4x4ForUI(name, w, h, border)
                    ? TextureImporterFormat.ASTC_4x4
                    : TextureImporterFormat.ASTC_6x6;
                ApplyMobileOverride(imp, "iPhone", maxSize, mobFmt);
                ApplyMobileOverride(imp, "Android", maxSize, mobFmt);
            }
        }

        [MenuItem("CityBlast/Reimport All Assets (Consistent Sprite & 3D Pipeline)")]
        public static void ReimportAllAssets()
        {
            string[] roots = { "Assets/Resources/UI", "Assets/Resources/Home", "Assets/Resources/Cards" };
            var guids = AssetDatabase.FindAssets("t:Texture2D", roots);
            int count = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var g in guids)
                {
                    var p = AssetDatabase.GUIDToAssetPath(g);
                    if (IsUISprite(p) || Is3DTexture(p))
                    {
                        AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
                        count++;
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            AssetDatabase.Refresh();
            Debug.Log($"[CityBlastAssetPipeline] Reimported {count} assets with consistent Unity Sprite/3D settings.");
        }

        static long EstimateAstcBytes(int w, int h, int block, bool mip)
        {
            long total = 0;
            int cw = Mathf.Max(1, w), ch = Mathf.Max(1, h);
            while (true)
            {
                long bx = (cw + block - 1) / block;
                long by = (ch + block - 1) / block;
                total += bx * by * 16L;
                if (!mip || (cw == 1 && ch == 1)) break;
                cw = Mathf.Max(1, cw >> 1);
                ch = Mathf.Max(1, ch >> 1);
            }
            return total;
        }

        [MenuItem("CityBlast/Audit Mobile Texture Compression (U-90)")]
        public static string AuditMobileTextureSettings()
        {
            string[] roots = { "Assets/Resources/UI", "Assets/Resources/Home", "Assets/Resources/Cards" };
            var guids = AssetDatabase.FindAssets("t:Texture2D", roots);
            int total = 0, tex3D = 0, mip3DOk = 0, aniso3DOk = 0, uiMipOn = 0;
            int iosOk = 0, andOk = 0, cnt6x6 = 0, cnt4x4 = 0, bad = 0;
            long rgbaBytes = 0, astcBytes = 0;

            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (!IsUISprite(p) && !Is3DTexture(p)) continue;
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                total++;
                imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                rgbaBytes += (long)w * h * 4L;

                bool is3d = Is3DTexture(p);
                if (is3d)
                {
                    tex3D++;
                    if (imp.mipmapEnabled) mip3DOk++;
                    if (imp.anisoLevel >= 4) aniso3DOk++;
                }
                else if (imp.mipmapEnabled)
                {
                    uiMipOn++;
                }

                var ios = imp.GetPlatformTextureSettings("iPhone");
                var and = imp.GetPlatformTextureSettings("Android");
                bool isTx = Path.GetFileName(p).StartsWith("tx-");
                var expectedFmt = (isTx && Mathf.Max(w, h) >= 256)
                    ? TextureImporterFormat.ASTC_6x6
                    : TextureImporterFormat.ASTC_4x4;
                bool iOk = ios.overridden && ios.format == expectedFmt;
                bool aOk = and.overridden && and.format == ios.format;
                if (iOk) iosOk++;
                if (aOk) andOk++;
                if (!iOk || !aOk) bad++;

                int blk = ios.format == TextureImporterFormat.ASTC_6x6 ? 6 : 4;
                if (iOk)
                {
                    if (blk == 6) cnt6x6++;
                    else cnt4x4++;
                }
                astcBytes += iOk ? EstimateAstcBytes(w, h, blk, imp.mipmapEnabled) : (long)w * h * 4L;
            }

            var iconImp = AssetImporter.GetAtPath(AppIconAssetPath) as TextureImporter;
            bool iconClean = iconImp != null
                && iconImp.textureCompression == TextureImporterCompression.Uncompressed
                && !iconImp.GetPlatformTextureSettings("iPhone").overridden
                && !iconImp.GetPlatformTextureSettings("Android").overridden;

            float rgbaMB = rgbaBytes / 1048576f;
            float astcMB = astcBytes / 1048576f;
            float pct = rgbaBytes > 0 ? (1f - (float)astcBytes / rgbaBytes) * 100f : 0f;
            string msg = $"[U-90/U-314 Audit] total={total} 3D={tex3D}(mip={mip3DOk}/{tex3D},aniso>=4={aniso3DOk}/{tex3D}) uiMip={uiMipOn} "
                + $"iOS={iosOk}/{total} Android={andOk}/{total} ASTC_6x6={cnt6x6} ASTC_4x4={cnt4x4} bad={bad} "
                + $"RGBA32={rgbaMB:F2}MB -> ASTC={astcMB:F2}MB (-{pct:F1}%) appIconClean={iconClean}";
            Debug.Log(msg);
            return msg;
        }

        [MenuItem("CityBlast/U-140 Apply App Icon (iOS & Android)")]
        public static void ApplyAppIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(AppIconAssetPath);
            if (icon == null)
            {
                Debug.LogError("[CityBlastAssetPipeline] Missing AppIcon asset at " + AppIconAssetPath);
                return;
            }
            AssetDatabase.ImportAsset(AppIconAssetPath, ImportAssetOptions.ForceUpdate);

            // Default icon slot (used as fallback across all platforms)
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);

            // Assign across iOS icon slots
            void FillPlatformIcons(NamedBuildTarget target, IconKind kind)
            {
                int[] sizes = PlayerSettings.GetIconSizes(target, kind);
                if (sizes == null || sizes.Length == 0) return;
                var arr = new Texture2D[sizes.Length];
                for (int i = 0; i < arr.Length; i++) arr[i] = icon;
                PlayerSettings.SetIcons(target, arr, kind);
            }
            FillPlatformIcons(NamedBuildTarget.iOS, IconKind.Application);
            FillPlatformIcons(NamedBuildTarget.iOS, IconKind.Settings);
            FillPlatformIcons(NamedBuildTarget.iOS, IconKind.Notification);
            FillPlatformIcons(NamedBuildTarget.iOS, IconKind.Spotlight);
            FillPlatformIcons(NamedBuildTarget.iOS, IconKind.Store);
            FillPlatformIcons(NamedBuildTarget.Android, IconKind.Any);

            AssetDatabase.SaveAssets();
            Debug.Log($"[CityBlastAssetPipeline] U-140 AppIcon applied ({icon.width}x{icon.height}) to Default, iOS, and Android PlayerSettings.");
        }
    }
}
