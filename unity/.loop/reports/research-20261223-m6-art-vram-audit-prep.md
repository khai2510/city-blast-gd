# R&D Prep (2026-12-23 06:06, offline trong `wt-gemini`) — Kiểm toán Art, VRAM Mobile & VFX/UI cho M6 Soft Launch (`L01–L39` + `Resources/`)

> **Trạng thái:** Bản soạn số liệu offline ngoài lượt (`PREP`, `0` gọi Unity MCP, `0` sửa code/scene/asset). Ở lượt `GO ROLE=build` kế tiếp (nếu chưa có việc art `ready` mới như `U40`/`U-206`), chỉ cần chạy phần **Đo chứng thực Unity MCP (§5)** để hoàn thiện thành bản R&D #1/2 của ngày `23/12` (`reports/research-20261223-HHMM.md`) và mở `≤ 3` đề xuất `proposed` vào `QUEUE.md`.

---

## 1. Câu hỏi nghiên cứu (theo ưu tiên M6 Soft Launch)

Bản M6 Soft Launch hướng tới `45` màn chạy mượt trên iOS/Android. Sau khi hoàn tất skin `L01–L30` và `L37–L39`, còn 3 câu hỏi kỹ thuật – hình ảnh trực tiếp ảnh hưởng tới chất lượng bản lên máy:
1. **Diện tích bộ nhớ đồ hoạ (iOS/Android VRAM) trong `Assets/Resources/`:** sau khi thêm bộ popup `U-128` (`ui-pre-*`), `U-204`, và `tnt.png` (`U-61c`), tổng VRAM texture thực tế đã tăng lên bao nhiêu và tệp nào đang rò/nén sai chuẩn `U-90`?
2. **Độ đồng nhất hình ảnh & mảnh vỡ `U-180` trên toàn bộ `39` màn đang chạy (`L01–L39`):** còn bao nhiêu màn bê tông vẫn vỡ thành hộp xám trơn (`U-180 = False`), bao nhiêu màn trong cụm `L31–L36` chưa có skin `CityBackdrop.cs`, và bao nhiêu khóa vật liệu mới bị rơi sai nhánh trong `Fx.Classify()`?
3. **Kỷ luật `Reduce Motion` (`Save.D.rm`) & dọn tài nguyên thừa:** còn bao nhiêu điểm gọi `UI.Bump()` bỏ qua `Save.D.rm` (`U-151`) và còn ảnh PNG nào không dùng trong `Resources/`?

---

## 2. Kiểm toán VRAM & dung lượng đĩa `Assets/Resources/` (157 PNG + 33 Audio + 39 Levels)

### 2a. Dung lượng đĩa theo thư mục (`Assets/Resources/`)
| Thư mục | Số tệp | Dung lượng đĩa | 3 tệp lớn nhất |
|---|---:|---:|---|
| `Resources/UI` | 149 | `15.17 MB` | `map-coastal-bg.png` (`2,363 KB`), `ui-shop-bg.png` (`1,387 KB`), `ui-pre-frame-hard.png` (`941 KB`) |
| `Resources/Levels` | 39 | `6.30 MB` | `L39.json` (`356 KB`), `L14.json` (`333 KB`), `L31.json` (`312 KB`) |
| `Resources/Audio` | 33 | `3.06 MB` | `menu.mp3` (`500 KB`), `play.mp3` (`447 KB`), `sx_dust.wav` (`275 KB`) |
| `Resources/Home` | 4 | `2.03 MB` | `e1-plate-864x1536.png` (`1,756 KB`), `studio-logo.png` (`136 KB`), `studio-wordmark.png` (`101 KB`) |
| `Resources/Cards` | 3 | `0.34 MB` | `art-net.png` (`264 KB`), `art-sky.png` (`50 KB`), `art-wreck.png` (`35 KB`) |
| `Resources/Charges` | 1 | `0.31 MB` | `tnt.png` (`314 KB`) |
| `Resources/Fonts` | 4 | `0.13 MB` | `Barlow-ExtraBold.ttf` (`53 KB`), `Barlow-Medium.ttf` (`49 KB`), `BebasNeue.ttf` (`34 KB`) |
| `Resources/Shaders` | 15 | `0.10 MB` | `HybridCasualToy.shader` (`42 KB`), `TntXray.shader` (`8 KB`), `WindowGlass.shader` (`7 KB`) |
| **Tổng** | **248** | **`27.44 MB`** | — |

### 2b. Phát hiện nặng về iOS/Android VRAM (`157` PNG: `106.96 MB` RGBA32 → `18.97 MB` iOS ASTC hiện tại)

Quét toàn bộ `157/157` tệp `.png.meta` (cả `iOS` và `Android`, `isReadable = 0` sạch `157/157`):

1. **LỖI LỌT PIPELINE #1 — `Assets/Resources/Charges/tnt.png` (`441×678`, `314.2 KB`) là tệp DUY NHẤT (`1/157`) không có override nén ASTC iOS/Android:**
   - Nguyên nhân: `CityBlastAssetPipeline.IsUISprite()` (`Assets/Editor/CityBlastAssetPipeline.cs:86–93`) chỉ kiểm `Resources/UI/`, `Resources/Home/`, `Resources/Cards/` — bỏ sót `Resources/Charges/`.
   - Hậu quả đo từ `tnt.png.meta`: `overridden: 0` (iOS & Android đều rơi về **RGBA32 không nén**), `enableMipMap: 1` (+33 % VRAM), `nPOTScale: 1` (ép `441×678` thành `512×512` làm bóp tỉ lệ/nhòe billboard TNT!), `wrapU/V: 0` (`Repeat`), `alphaIsTransparency: 0` (dễ viền tối khi lọc bilinear).
   - Chiếm **`1.52 MB` VRAM** (ước tính kích thước gốc + mipmap; hoặc `1.33 MB` sau `ToNearest 512×512`) — **đứng thứ #2 toàn game** chỉ sau nền Shop `1320×2868` (`1.61 MB`), dù chỉ là 1 icon bó TNT!
   - Đổi sang `NPOT=None`, `MipMap=0` (hoặc giữ mipmap có `AlphaIsTransparency=1, Clamp`), **`ASTC_4x4`** cắt xuống còn **`0.29 MB`** (**tiết kiệm `−1.23 MB`**, giảm `81 %` và nét hơn do không bị ép `512×512`).
   - *Lưu ý vùng file `relay.sh:61`:* `Assets/Resources/Charges/tnt.png.meta` nằm ngoài vùng `ART` của Gemini (thuộc vùng Claude), nên phần reimport `.meta` này cần giao Claude (hoặc mở quyền).

2. **LÃNG PHÍ VRAM #2 — `6` ảnh khung lớn `ui-pre-*` (`990–1200 px`, `border = 0`) bị ép `ASTC_4x4` (8 bpp) thay vì `ASTC_6x6` (3.56 bpp):**
   - Nguyên nhân: `CityBlastAssetPipeline.cs:41` ghi thẳng `fileNameNoExt.StartsWith("ui-pre-")` vào `ShouldUseAstc4x4ForUI()` nên toàn bộ `12` tệp `ui-pre-*` — kể cả 6 tấm đồ họa lớn không dùng 9-slice (`border = (0,0,0,0)`) — đều bị ép `ASTC_4x4`.
   - Bảng 6 tấm lớn `ui-pre-*` (`Assets/Resources/UI/`, vùng `ART` Gemini):
     | Tệp | Kích thước | Định dạng hiện tại | VRAM hiện tại | VRAM nếu `ASTC_6x6` | Tiết kiệm |
     |---|---:|---|---:|---:|---:|
     | `ui-pre-frame-hard.png` | `1040×1170` | `ASTC_4x4` | `1.16 MB` | `0.52 MB` | `−0.64 MB` |
     | `ui-pre-frame-boss.png` | `1040×1170` | `ASTC_4x4` | `1.16 MB` | `0.52 MB` | `−0.64 MB` |
     | `ui-pre-tray-hard.png` | `990×546` | `ASTC_4x4` | `0.52 MB` | `0.23 MB` | `−0.29 MB` |
     | `ui-pre-tray-boss.png` | `990×546` | `ASTC_4x4` | `0.52 MB` | `0.23 MB` | `−0.29 MB` |
     | `ui-pre-header-hard.png` | `1200×290` | `ASTC_4x4` | `0.33 MB` | `0.15 MB` | `−0.18 MB` |
     | `ui-pre-header-boss.png` | `1200×290` | `ASTC_4x4` | `0.33 MB` | `0.15 MB` | `−0.18 MB` |
     | **Cộng 6 tấm lớn** | — | — | **`4.02 MB`** (`21.2 %` toàn game!) | **`1.80 MB`** | **`−2.22 MB` (−55.2 %)** |
   - Tổng tiết kiệm VRAM iOS từ 2 mục trên: **`18.97 MB → 15.52 MB` (`−3.45 MB`, `−18.2 %` toàn bộ VRAM texture của game)** mà không giảm kích thước pixel hay độ nét nút/icon nhỏ (`≤ 512 px` giữ nguyên `ASTC_4x4`).
   - Ngoài ra còn `1` PNG thừa thực sự không tham chiếu: `Assets/Resources/UI/ui-badge-ring-empty.png` (`5 KB`, 0 hit toàn `Assets/Scripts` & `Assets/Editor`; 2 tệp `card-keep-*-cracked.png` được nạp động qua `Overlays.cs:1401` nên ĐANG dùng).

---

## 3. Kiểm toán khoảng trống Art `U-43`, mảnh vỡ `U-180` & `Fx.Classify()` trên `L01–L39`

### 3a. Khoảng trống `U-180` (`FragFacadeSpec`) & Skin trên các màn bê tông/tháp cao (`L21–L36`)
Hiện tại `U-180` (`CityBackdrop.cs:5260–5335`) mới gắn cho **7 màn** (`L20, L26, L27, L28, L29, L37, L38`), còn bỏ sót **12 màn bê tông/panel lớn (`914` khối kết cấu)**:

| Nhóm màn | Màn cụ thể | Số khối bê tông/lõi | Skin `CityBackdrop` | `U-180` `FragFacadeSpec` | Tác động nhìn thấy khi chơi |
|---|---|---:|:---:|:---:|---|
| **L21–L25 + L30** *(đã có skin)* | `L21 Pilotis Tower` (mở bê tông) | `43` | Có | **Thiếu** | Màn đầu tiên dạy bê tông vỡ thành hộp xám trơn |
| | `L22 Shell Hall` | `65` | Có | **Thiếu** | Tháp `T` + ga phà `F` vỡ mất mặt kính/tường |
| | `L23 Teal Curtain` | `58` | Có | **Thiếu** | Tháp vách kính xanh ngọc vỡ thành hộp xám |
| | `L24 Civic Steps` (**HARD**) | `110` | Có | **Thiếu** | 110 khối bậc thang vỡ thành hộp xám trơn |
| | `L25 Tram Depot` (mở thùng nổ) | `25` | Có | **Thiếu** | Đề-pô bê tông vỡ mất chi tiết |
| | `L30 Lift Bridge` (**BOSS**) | `75` | Có | **Thiếu** | Boss chốt Area 3 (`75` khối cầu nâng) vỡ thành hộp xám |
| **L31–L36** *(cụm giữa L30 & L37)* | `L31 Star Dome` (mở Sky Strike) | `74` (+ `113` gạch) | **Chưa có** | **Thiếu** | Chưa skin (`295` khối, `1,784` decor) |
| | `L32 The Bullet` (mở kính `mglass`) | `53` (+ `48` gạch, `16` kính) | **Chưa có** | **Thiếu** | Chưa skin (`162` khối) |
| | `L33 Shell Hall` (`47` nhà xanh) | `48` | Chỉ vá mái `U-192` | **Thiếu** | Mái bê tông `tdeck` đang bắn dăm gỗ (`Fx.cs:1665`) |
| | `L34 Rivet Depot` (`4` thùng nổ) | `29` (+ `88` gạch đỏ) | **Chưa có** | **Thiếu** | **88 khối gạch đỏ `#c9583a` trùng màu 4 thùng nổ đỏ (`ΔE = 4.88`)** |
| | `L35 Grand Stage` (**HARD**, `87` keep) | **`256`** (`120 cpan` + `116 concrete`) | **Chưa có** | **Thiếu** | **256 khối xám/kem trơn** chưa skin & chưa `U-180` |
| | `L36 Harbour Crane` (`4` thép) | `78` (+ `136` gạch) | **Chưa có** | **Thiếu** | Chưa skin (`276` khối, `1,346` decor) |

### 3b. Sai phân loại mảnh vỡ & bụi trong `Fx.Classify()` (`Assets/Scripts/Fx.cs:1609–1675`)
Quét đủ `68` khóa block trên `L01–L39` (cộng khóa `g7uShinPg` của `U-206`):
| Khóa block | Đang rơi vào `MatClass` | Cần đúng `MatClass` | Màn bị ảnh hưởng |
|---|---|---|---|
| `tdeck` (`Fx.cs:1665`) | **`Timber` (gỗ!)** | **`Concrete`** | **`L33 Shell Hall`** (`6` tấm mái bê tông-sỏi `U-192` — chỉ dùng duy nhất ở `L33`, khi vỡ lại bắn dăm gỗ nâu) |
| `g7uLbStone` | `Concrete` (fallback) | **`Stone`** | **`L30 Lift Bridge` (BOSS)** (`22` khối tháp cầu đá vôi) |
| `g7uLbDeck` | `Concrete` (fallback) | **`Steel`** | **`L30 Lift Bridge` (BOSS)** (`1` nhịp cầu thép nâng) |
| `g7uTkCoreL`, `g7uTkCore` | `Concrete` (fallback) | **`Rc`** | **`L28 Tank Farm` (HARD)** (`6` khối lõi bồn công nghiệp) |
| `g7uXcCrown` | `Concrete` (fallback) | **`Rc`** | **`L27 Crown Exchange`** (`1` khối vương miện đỉnh) |
| `g7uShinPg` | `Concrete` (fallback) | **`RoofTile`** | **`L12 Tiered Pagoda` (`U-206`)** (`test-20261223-0542.md` §6 đã chụp `10-L12-roof-debris.png` mảnh kem/xám nhạt thay vì ngói đỏ) |

---

## 4. Kiểm toán `Reduce Motion` (`UI.Bump` — củng cố bằng chứng cho `U-151`)

- `UIKit.cs:376` (`UI.Bump(Transform t, float k, float dur)`) hiện **không kiểm tra `Save.D.rm`**.
- Thống kê toàn mã nguồn `Assets/Scripts/`: có **`21` điểm gọi `UI.Bump()`** (`Hud.cs` 9 chỗ, `Overlays.cs` 9 chỗ, `Screens.cs` 3 chỗ), trong đó chỉ **`4/21`** chỗ có tự kiểm `!Save.D.rm`, còn **`17/21` chỗ (`81 %`)** vẫn co giãn nảy mạnh khi người chơi bật `Reduce Motion` (gồm thanh `%`, mốc `85%`, ví `CoinBump`, nút `+N` thẻ Win, rương `5/5`, quà ngày).
- Chỉ cần thêm 1 dòng `if (Save.D != null && Save.D.rm) return;` tại `UIKit.cs:378` (thuộc `U-151` đã `proposed`) là đóng sạch cả `17` chỗ rò rỉ một lần.

---

## 5. Kế hoạch đo chứng thực bằng Unity MCP ở lượt `GO ROLE=build` (nếu chưa có việc art `ready`)

1. Chạy Play Mode (`Quality = 2`, `1080×1920`, không sửa bất kỳ script/scene/asset nào):
   - **Đo trực tiếp `L31, L32, L33, L34, L35, L36`:** chụp `Plan` + `Mid-collapse` vào `unity/mac-shots/rd-20261223/` (`≤ 1 MB`), đo `SetPass`, `DrawCalls`, `Camera.Render ms`, `LastWindowPaneCount`, khung `U-89`, và đối chiếu màu gạch đỏ vs thùng nổ đỏ ở `L34`.
   - **Đo cận cảnh mảnh vỡ `L33` (`tdeck` bắn dăm gỗ) và `L24`/`L30` (bê tông vỡ thành hộp xám vì thiếu `U-180`)** làm ảnh minh chứng trước-sau cho đề xuất.
   - **Đo `Profiler.GetRuntimeMemorySizeLong()` của `tnt.png` và 6 tấm `ui-pre-*`** ngay trong Unity Editor để chốt số VRAM thực tế trên runtime (so với bảng ước tính ở §2b).
2. Xuất báo cáo chính thức `unity/.loop/reports/research-20261223-HHMM.md` (R&D #1/2 ngày 23/12) và mở `≤ 3` đề xuất `proposed` vào `QUEUE.md`:
   - **Đề xuất 1 (Gemini, `proposed`):** Tối ưu VRAM mobile `CityBlastAssetPipeline.cs` (6 tấm lớn `ui-pre-*` sang `ASTC_6x6` `−2.22 MB` + xoá `ui-badge-ring-empty.png`) + đồng bộ `Fx.Classify()` (`tdeck`, `g7uLbStone`, `g7uLbDeck`, `g7uTkCore*`, `g7uXcCrown`, `g7uShinPg`) + gộp `U-151` (`UI.Bump` tuân `Save.D.rm`).
   - **Đề xuất 2 (Gemini, `proposed`):** Hoàn thiện `U-180` `FragFacadeSpec` cho `6` màn bê tông đã skin còn thiếu (`L21–L25`, `L30 Boss` = `376` khối) để toàn bộ `L01–L30` & `L37–L39` không còn hộp xám trơn khi sập.
   - **Đề xuất 3 (Claude + Gemini, `proposed`):** Chuẩn hoá `Assets/Resources/Charges/tnt.png.meta` (bỏ `nPOTScale`, bật `ASTC_4x4` iOS/Android, `AlphaIsTransparency=1`, `Clamp` — cắt `−1.23 MB` VRAM & sắc nét hơn) và chốt kế hoạch skin/tách màu thùng đỏ cho cụm `L31–L36` trước M6 Soft Launch (đặc biệt `L34` `ΔE = 4.88` & `L35` `256` khối xám).
