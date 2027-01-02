# Build Report — Gemini (`CONT=1`) · 2027-01-02 06:59–07:11 (`U-314`: khôi phục `resaudit` `0 LOW_RES` & `0 NEED_MIP`)

- **Commit:** `6406df4a` (`ws-unity`, tiếp nối ca `cg-pre-20270102-062552-61157-23390` sau `f9eed294`).
- **Mục tiêu:** Đóng nốt **6 sprite `LOW_RES (< 1.0)`** và **1 sprite `NEED_MIP (> 2.0, mip=0)`** còn sót trên báo cáo `resaudit.md` lúc 06:32 (phát sinh sau các lượt `U-333`, `F096`, `F099`) mà **không đổi dáng, màu, độ dày viền U-337 hay bố cục** và **không nội suy ảnh raster cũ**.
- **Phạm vi file (100 % vùng art/nhìn):**
  - `Assets/Editor/V3ChromeGenerator.cs`: thêm hỗ trợ `s_aa` cho `MakeK1RoundBadge`, thêm `GenerateU314CrispBadgesAndTrack()` và đồng bộ vào `GenerateU314Chrome3x()`.
  - `Assets/Editor/CityBlastAssetPipeline.cs`: bật `ui-ic-no-ads` trong `ShouldEnableUIMipmaps`, đặt `PPU = 400` cho `ui-k-bar-track` (`480×144`, `border = (72,0,72,0)` giữ nguyên đúng bán kính góc `18 pt`) và `PPU = 300` cho `ui-k-badge-navy`/`ui-k-badge-green` (`144×108`, `border = (54,0,54,0)` giữ nguyên bán kính `18 pt`).
  - `Assets/Resources/UI/`: sinh mới 8 PNG SDF gốc (`ui-k-bar-track`, `ui-notch-green`, `ui-k-badge-navy`, `ui-k-badge-green`, `ui-k-badge-red`, `ui-k-badge-plus`, `ui-k-badge-zero`, `ui-ic-white-eye`) + cập nhật 4 `.meta` (`ui-ic-no-ads`, `ui-k-bar-track`, `ui-k-badge-navy`, `ui-k-badge-green`).
  - `Assets/Scripts/Overlays.cs`: đồng bộ cỡ hình chính `NewCard` (`240→232*k`, `shortScr 204→198*k`) khớp `UnlockCard` (`232*k = 696 px @1320`) để toàn bộ thẻ vật liệu `704×704` (`card-brick`/`concrete`/`steel`) hiển thị đúng `1.01×` nguyên bản.
  - **0 đổi gameplay/vật lý/luật/giá/JSON/scene/shader.**

## 1. Kết quả `resaudit.cs` (`1320×2868`, Quality 2, 21 màn, 943 Image, 121 sprite)

- **Trước (`f9eed294`, 06:32):** `LOW_RES = 6`, `NEED_MIP = 1`.
- **Sau (`6406df4a`, 07:06):** **`LOW_RES = 0`, `NEED_MIP = 0`** (`save_same = True`, `console_errors = 0`, `36 s`).

| Sprite | Màn tệ nhất | Kiểu | Trước (px · ratio · flag) | Sau (px · ratio · mip · flag) |
|---|---|---|---|---|
| `ui-k-bar-track` | `13-lose` | Sliced (`942×120`) | `240×72` · `0.60` · `LOW_RES` | `480×144` (`PPU 400`, `b=72`) · **`1.20`** · N · **`OK`** |
| `ui-notch-green` | `13-lose` | Simple (`24×132`) | `32×96` · `0.73` · `LOW_RES` | `64×192` · **`1.45`** · N · **`OK`** |
| `ui-k-badge-navy` | `20-shop-top` | Simple (`108×81`) / Oops Sliced | `96×72` · `0.89` · `LOW_RES` | `144×108` (`PPU 300`, `b=54`) · **`1.33`** · N · **`OK`** |
| `ui-k-badge-red` | `04-before-hard` | Simple (`102×102`) | `96×96` · `0.94` · `LOW_RES` | `144×144` · **`1.41`** · N · **`OK`** |
| `ui-ic-white-eye` | `13-lose` | Simple (`102×102`) | `96×96` · `0.94` · `LOW_RES` | `192×192` · **`1.88`** · Y · **`OK`** |
| `card-brick` | `25-new-material` | Simple (`720→696`) | `704×704` · `0.98` · `LOW_RES` | `704×704` (`696×696`) · **`1.01`** · N · **`OK`** |
| `ui-ic-no-ads` | `20-shop-top` | Simple (`198×198`) | `512×512` · `2.59` · `NEED_MIP` | `512×512` · **`2.59`** · **Y (Trilinear)** · **`OK`** |

## 2. Cổng kiểm & Soi 1:1 gốc `1320×2868` (`unity/mac-shots/20270102-u314-resaudit/`)

- **Compile & Console:** 0 lỗi, 0 cảnh báo (`read_console(error, warning)` = 0, Edit mode).
- **`AuditMobileTextureSettings`:** `total=279`, `uiMip=49` (+1 `ui-ic-no-ads`), `ASTC_6x6=10`, `ASTC_4x4=269`, **`bad=0`**, `ASTC = 61.09 MB` (`+0.23 MB` so với `60.86 MB`), `appIconClean=True`.
- **`iap.cs`:** **`OK 372, save same: True`**.
- **`m6gate.py`:** **exit 0** (0 chặn).
- **Soi 1:1 trên 5 vùng cắt gốc `1320×2868`:**
  1. `crop1to1-badge-red-prehard.jpg`: hai huy hiệu tròn đỏ `2` (`144×144`) viền trắng mịn tròn tuyệt đối, 0 răng cưa, giữ nguyên kích thước & bóng đổ.
  2. `crop1to1-track-notch-eye-lose.jpg` & `13-lose-1320.jpg`: thanh tiến độ `42%` (`480×144`, bán kính bo góc `18 pt` y nguyên) và vạch xanh `85%` (`64×192`) cùng icon con mắt (`192×192`) sắc nét không nhoè.
  3. `crop1to1-badge-navy-eye-oops.jpg`: viên `×1` viền vàng (`144×108`, `Sliced PPU 300`) trên nút `Use Safety Net` nét căng, giữ đúng dáng & lề chữ.
  4. `crop1to1-noads-badge-shop.jpg`: icon `Remove Ads` (`512×512`, `mip=1` Trilinear) mịn, không gắt răng cưa khi thu `2.59×`, 2 dòng mô tả nguyên vẹn.
  5. `crop1to1-card-brick-new.jpg`: khối gạch `card-brick` (`704×704` tại `696×696`) sắc cạnh, đồng bộ cỡ hình với màn mở khoá booster `UnlockCard`.
