# U-121b Audit Table — Native Pixel Ratios at 1320×2868 (iPhone 16 Pro Max)

Regenerated from analytical SDF / procedural sources (zero interpolation upscaling). Total disk delta: **~+1.3 MB** (well inside `≤ 25 MB` budget). All 2× UI chrome sprites use `spritePixelsPerUnit = 200` + doubled 9-slice borders in both `.meta` and `CityBlastAssetPipeline.cs` so on-screen logical corner radii stay 100% identical.

| Asset | Before | After | Target @ 1320×2868 | Ratio After | Import Settings | Status |
|---|---:|---:|---:|---:|---|---|
| `UI/ui-shop-bg.png` | 512×852 (0.30) | **1320×2868** | 1320×2868 | **1.00** | Max 4096, Uncompressed | Regenerated (procedural) |
| `UI/ui-panel-clean.png` | 256×256 (0.50) | **512×512** | 512×512 | **1.00** | PPU 200, border 88 | Regenerated (2× SDF) |
| `UI/ui-card-shop.png` | 256×256 (0.50) | **512×512** | 512×512 | **1.00** | PPU 200, border 72 | Regenerated (2× SDF) |
| `UI/ui-card-shop-gold.png` | 256×256 (0.50) | **512×512** | 512×512 | **1.00** | PPU 200, border 72 | Regenerated (2× SDF) |
| `UI/ui-dock-gameplay.png` | 256×128 (0.50) | **512×256** | 512×256 | **1.00** | PPU 200, border 64 | Regenerated (2× SDF) |
| `UI/ui-sq-blue.png` | 160×160 (0.50) | **320×320** | 320×320 | **1.00** | PPU 200, border 64 | Regenerated (2× SDF) |
| `UI/ui-btn-sq-navy.png` | 144×144 (0.50) | **288×288** | 288×288 | **1.00** | PPU 200, border 64 | Regenerated (2× SDF) |
| `UI/ui-btn-green-rect.png` | 360×124 (0.50) | **720×248** | 720×248 | **1.00** | PPU 200, border 64 | Regenerated (2× SDF) |
| `UI/ui-btn-gold-rect.png` | 320×116 (0.50) | **640×232** | 640×232 | **1.00** | PPU 200, border 64 | Regenerated (2× SDF) |
| `UI/ui-btn-red-rect.png` | 320×116 (0.50) | **640×232** | 640×232 | **1.00** | PPU 200, border 64 | Regenerated (2× SDF) |
| `UI/ui-pill-area.png` | 280×92 (0.50) | **560×184** | 560×184 | **1.00** | PPU 200, cap 92 | Regenerated (2× SDF) |
| `UI/ui-pill-cream.png` | 280×92 (0.50) | **560×184** | 560×184 | **1.00** | PPU 200, cap 92 | Regenerated (2× SDF) |
| `UI/ui-bar-track-dark.png` | 320×64 (0.50) | **640×128** | 640×128 | **1.00** | PPU 200, cap 64 | Regenerated (2× SDF) |
| `UI/ui-bar-fill-white.png` | 240×52 (0.50) | **480×104** | 480×104 | **1.00** | PPU 200, cap 52 | Regenerated (2× SDF) |
| `UI/tx-wood.png` | 512×512 (0.50) | 512×512 (kept shaded art) | 1024×1024 | 0.50 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer beveled art (needs 1024 beveled source) |
| `UI/tx-brick.png` | 512×512 (0.50) | 512×512 (kept shaded art) | 1024×1024 | 0.50 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer beveled art (needs 1024 beveled source) |
| `UI/tx-concrete.png` | 512×512 (0.50) | 512×512 (kept shaded art) | 1024×1024 | 0.50 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer beveled art (needs 1024 beveled source) |
| `UI/tx-steel.png` | 512×512 (0.50) | 512×512 (kept shaded art) | 1024×1024 | 0.50 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer beveled art (needs 1024 beveled source) |
| `UI/tx-glass.png` | 512×512 (0.50) | 512×512 (kept shaded art) | 1024×1024 | 0.50 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer beveled art (needs 1024 beveled source) |
| `UI/tx-stone.png` | 512×512 (0.50) | 512×512 (kept shaded art) | 1024×1024 | 0.50 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer beveled art (needs 1024 beveled source) |
| `UI/la-sand.png` | 320×480 (0.31) | 320×480 (kept painted art) | 1024×1024 | 0.31 | Upgraded: Mipmap + Trilinear + Aniso 4 | Kept richer painted sand (needs 1024 painted source) |
| `UI/la-skyline.png` | 1536×448 (0.58) | 1536×448 (kept painted art) | 2640×770 | 0.58 | Upgraded to Mipmap + Trilinear + Aniso 4 + Uncompressed | Kept painted art (no interpolation upscale); needs 3K painted source in Unity |
| `Home/e1-plate-864x1536.png` | 864×1536 (0.54) | 864×1536 (kept painted art) | 1320×2347 | 0.54 | Uncompressed | Needs 1440×2560 painted/3D-rendered Home plate (not interpolated) |
| `UI/la-atlas.png` | 1024×732 (0.50) | 1024×732 (kept painted sheet) | 2048×1464 | 0.50 | AlphaIsTransparency | Needs 2K painted prop sheet (not interpolated) |

**Verification pending in Unity:** reimport via `CityBlast/Reimport All Assets`, inspect Home/Shop/L14/Popups at `1320×2868` to confirm zero 9-slice border drift and crisp edges.
