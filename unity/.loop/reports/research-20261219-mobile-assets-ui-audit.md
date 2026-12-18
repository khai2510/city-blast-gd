# R&D #2 (2026-12-19) · Kiểm toán tài nguyên di động (`U-84`/`U-38`), nén texture & bố cục UI `393 px` (`U-23b` / `U-61b` / `STYLE-GUIDE`)

- **Ngày soạn:** 2026-12-19 02:1x (chuẩn bị ngoài lượt PREP trên nhánh `wt-gemini`, đồng bộ `cg-good-20261219-020130-50748-745` = `854633cb`, 0 Unity MCP, 0 sửa code/scene/asset).
- **Mục tiêu:**
  1. Đo thực tế dung lượng & cấu hình nhập (`.meta`) của toàn bộ `Assets/Resources/` trước mốc build iOS/Android (**`U-84`**) và cấp số liệu chính xác cho việc dọn asset thừa (**`U-38`**).
  2. Kiểm toán toán học bố cục UI `393 px` cho 2 việc Claude đang/sắp triển khai (**`U-23b`** ép dùng booster lần đầu, **`U-61b`** thanh bảo vệ / banner Hard-Boss / tâm ngắm booster) và đối chiếu phần nhìn hiện tại với `docs/STYLE-GUIDE.md`.
- **Kỷ luật repo public:** 100 % ẩn danh, không nêu tên game khác, thương hiệu hay công trình có thật.

---

## 1. Kiểm toán tài nguyên `Assets/Resources/` cho build di động iOS/Android (`U-84` & `U-38`)

Mọi tệp nằm trong `Assets/Resources/` đều bị Unity đóng gói **vô điều kiện** vào `resources.assets` của bản iOS (IPA) và Android (APK/AAB), kể cả khi không được bất kỳ script nào gọi.

### 1.1. Tổng quan thư mục `Assets/Resources/` hiện tại (`854633cb`)

| Thư mục | Số tệp (không tính `.meta`) | Dung lượng đĩa (MB) | Ghi chú |
|---|---:|---:|---|
| `Resources/UI/` | 165 | 10.18 MB | Gồm 13 texture 3D `tx-*`, 3 texture 3D nền `la-*`, 149 sprite UI |
| `Resources/Levels/` | 36 | 8.79 MB | `L12–L17` cũ nặng `387–645 KB`/màn (sẽ nhẹ mạnh khi `U-83` dựng mới) |
| `Resources/Home/` | 8 | 3.65 MB | `e1-plate-864x1536.png` (`2.00 MB`), `e2-hero.png` thừa (`1.28 MB`) |
| `Resources/Audio/` | 14 | 1.16 MB | `menu.mp3` (`500 KB`), `play.mp3` (`447 KB`), `amb.mp3` tắt (`147 KB`) |
| `Resources/Cards/` | 3 | 0.16 MB | `art-net`, `art-sky`, `art-wreck` (đều đang dùng) |
| `Resources/Fonts/` | 4 | 0.13 MB | `BebasNeue`, `Barlow-Medium`, `Barlow-ExtraBold` + license |
| `Resources/Shaders/` + `Toy.mat` | 11 | 0.04 MB | 10 shader đang dùng + `Toy.mat` |
| **TỔNG** | **241** | **24.11 MB** | |

### 1.2. Phát hiện nặng #1 — `66.88 MB` texture RGBA32 chưa nén do `CityBlastAssetPipeline.cs:118`

Quét toàn bộ `176` tệp PNG trong `Resources/{UI,Home,Cards}/` kèm tệp `.meta` tương ứng:

| Nhóm PNG | Số tệp | Đĩa PNG | RGBA32 chưa nén (VRAM / bundle) | Số tệp `textureCompression = 0` (`Uncompressed`) |
|---|---:|---:|---:|---:|
| Đang được `Assets/Scripts/*.cs` dùng | 123 | 9.94 MB | **49.55 MB** | **110 / 123** (`38.12 MB` RGBA32) |
| **Không tham chiếu ở runtime (`U-38`)** | **53** | **4.05 MB** | **17.33 MB** | **53 / 53** (`17.33 MB` RGBA32) |
| **TỔNG (`UI` + `Home` + `Cards`)** | **176** | **13.99 MB** | **66.88 MB** | **163 / 176** (`55.45 MB` RGBA32) |

**Nguyên nhân gốc tại `Assets/Editor/CityBlastAssetPipeline.cs`:**
1. **Dòng 118:** `imp.textureCompression = TextureImporterCompression.Uncompressed;` ép **toàn bộ** 163 PNG trong `UI/`, `Home/`, `Cards/` xuất ra định dạng **RGBA32 không nén** cho mọi nền tảng.
2. **Dòng 13–17 (`Is3DTexture`):** chỉ kiểm `file.StartsWith("tx-")`, **bỏ sót 3 texture 3D của `CityBackdrop.cs`** là `UI/la-atlas.png` (`1024×732`, `2.86 MB` RGBA32), `UI/la-skyline.png` (`1536×448`, `2.62 MB` RGBA32), và `UI/la-sand.png` (`320×480`, `0.59 MB` RGBA32).
   - Tổng **`6.07 MB` RGBA32** của 3 texture 3D này đang bị nhập làm **Sprite 2D không nén & tắt mipmap** (`textureType = 8`, `mipmapEnabled = 0`, `textureCompression = 0`).
   - Hệ quả phụ: các dòng `anisoLevel = 4` trong `CityBackdrop.cs:91, 105, 126` **vô hiệu** khi mipmap tắt, khiến dải cát/chân trời/prop xa không được lọc dị hướng và dễ nhấp nháy pixel khi xoay camera.
3. **Top 7 tệp đang dùng ngốn nhiều RGBA32 nhất (`23.70 MB` = `47.8 %` nhóm đang dùng):**
   - `UI/map-coastal-bg.png` (`864×1536`, `comp=0`): **`5.06 MB`** RGBA32
   - `Home/e1-plate-864x1536.png` (`864×1536`, `comp=0`): **`5.06 MB`** RGBA32
   - `Home/studio-logo.png` (`1008×1080`, `comp=0`): **`4.15 MB`** RGBA32 *(chỉ hiện 1.5 s lúc khởi động lạnh ở cỡ `260×260`)*
   - `UI/la-atlas.png` (`1024×732`, `comp=0`, 3D): **`2.86 MB`** RGBA32
   - `UI/la-skyline.png` (`1536×448`, `comp=0`, 3D): **`2.62 MB`** RGBA32
   - `UI/logo-city-blast.png` (`768×463`, `comp=0`): **`1.36 MB`** RGBA32
   - `UI/la-sand.png` (`320×480`, `comp=0`, 3D): **`0.59 MB`** RGBA32

### 1.3. Phát hiện nặng #2 — 53 PNG không còn dùng ở runtime (`4.05 MB` đĩa / `17.33 MB` RGBA32)

Đối chiếu chéo tất cả chuỗi tĩnh + chuỗi ghép động (`tx-*`, `card-*`, `ui-node-*`, `btn-*`, `la-*`) trên toàn bộ `Assets/Scripts/*.cs`, `Assets/Editor/*.cs`, `Assets/Scenes/`:

| Nhóm tệp thừa | Số tệp | Đĩa (KB) | Chi tiết chính |
|---|---:|---:|---|
| **Home bản cũ (đã thay bằng `e1-plate` + `ui-*`)** | 14 | 2,944.0 KB | `Home/e2-hero.png` (`1,283.6 KB`, `814×1225`), `UI/hm-ground/crane/building/shop/fence/taxi/skyline/pile/cloud/avatar` (10 tệp), `Home/e6v2-{home,shop,upgrades}.png` (3 tệp) |
| **Chrome UI đời cũ (`v1`/`v2`, đã thay bằng SDF `ui-*`)** | 34 | 909.6 KB | `panel-{hard,boss}.png`, `node-{open,open-hard,cur,lock,boss}.png`, `btn-{blast,blue,cream,green-off,green-press}.png`, 9 mảnh 3-slice `btn-{green,hard,boss}-{l,m,r}.png` + `pill-coin-{l,m,r}.png`, `bar-{track,fill}.png`, `tag-hard.png`, `tab-{home,upg}.png`, `ui-btn-back-blue.png` |
| **Icon cũ không còn dùng (đã bỏ Upgrades / Tasks)** | 5 | 290.1 KB | `ic-check-medal.png` (`87.9 KB`), `ic-tasks.png` (`73.8 KB`), `ic-tnt.png` (`41.7 KB`), `ic-gear.png` (`24.3 KB`), `ic-star.png` (`23.7 KB`), `Home/e7v2-gear.png` (`45.5 KB`), `Home/e7e8-coin.png` (`9.2 KB`), `ic-back.png`, `ic-close.png` *(43 tệp `0` hit toàn dự án; 10 tệp chỉ còn nhắc trong comment/generator cũ ở `Assets/Editor/`)* |

**Ước tính lợi ích trước mốc `U-84` (iOS TestFlight + Android APK/AAB):**
- Dọn 53 PNG thừa (**`U-38`**): tiết kiệm ngay **`−4.05 MB` đĩa / `−17.33 MB` RGBA32** (`−25.9 %` tổng VRAM ảnh).
- Tối ưu `CityBlastAssetPipeline.cs` (**đề xuất `U-89`**):
  1. Đưa `la-atlas.png`, `la-skyline.png`, `la-sand.png` vào `Is3DTexture()` (bật mipmap + `anisoLevel = 4`, giữ `wrapMode = Clamp` riêng cho `la-atlas` chống bleed ô atlas, `Repeat` cho `la-sand` và `Repeat U / Clamp V` cho `la-skyline`).
  2. Giữ Desktop Editor đọc rõ (`CompressedHQ` hoặc `Uncompressed` cho icon nhỏ), nhưng gắn **Platform Override iOS & Android**: **`ASTC_6x6`** (~3.56 bpp, giảm **9×**) cho ảnh lớn `≥ 256 px` (`e1-plate`, `map-coastal-bg`, `studio-logo`, `logo-city-blast`, `card-*`, `Cards/art-*`, `la-*`) và **`ASTC_4x4`** (8 bpp, chất lượng tiệm cận lossless cho viền SDF) cho toàn bộ chrome 9-slice & icon UI nhỏ.
  3. Tổng bộ nhớ texture GPU & gói tài nguyên di động hạ từ **`66.88 MB` → `~7–9 MB` (giảm ~87 %)** mà không giảm độ sắc nét trên màn `393 px`.

---

## 2. Kiểm toán toán học bố cục UI `393 px` (`U-23b`, `U-61b`, `docs/STYLE-GUIDE.md`)

### 2.1. Chứng minh toán học lỗi cắt mép phải tay `Tutor` trên `U-23b` (`Overlays.cs:946–956`)

Claude đang hoàn thiện `U-23b` (ép chạm chip booster lần đầu sau thẻ Unlock ở L9/L19/L31, gọi `Tutor.Make("", true)` với `radius = 30`, đích = tâm `chip_wreck` / `chip_net` / `chip_sky`).

Đo trực tiếp theo tọa độ trong `Hud.cs:219–225` trên khung `Phone 1080×1920` (`UI.Size = 393 × 698.67 CSS px`):
- Vị trí chip booster (`anchor = (1, 0)`, `rX = -10`, `rY = 98 + i * 52`, `bs = 44`):
  - Tâm ngang chip: `p.x = +393/2 - 10 - 22 = +164.5 CSS px` (chỉ cách mép phải `+196.5` đúng **`32.0 CSS px`**).
  - Tâm dọc chip đầu (`wreck`): `p.y = -size.y/2 + 120.0 CSS px` → cách đáy `120.0 CSS px` (`≥ 96f` → nhánh `nearBottom = false`).
- Áp vào `Overlays.Tutor.Update()` (`Overlays.cs:905, 954–955`):
  - `hand.sizeDelta = (68, 68)`, `hand.pivot = (0.2, 0.85)`.
  - `hand.anchoredPosition = p + (-10, -14) = (+154.5, -size.y/2 + 106.0)`.
  - Mép phải hình bàn tay: `154.5 + (1 - 0.2) × 68 = +208.9 CSS px` > mép màn hình **`+196.5 CSS px`**.
- **Kết luận có số:** Bàn tay hướng dẫn ở cả 3 chip (`L9 Ball`, `L19 Net`, `L31 Sky`) sẽ **bị cắt mất `12.4 CSS px` (`18.2 %` bề rộng bàn tay) ở mép phải màn hình**, đồng thời phần cổ tay chip `Ball` thòng xuống `y = 48.2 CSS px` chạm vùng ngang của thanh `dock` đáy (`y = 20..80`).
- **Công thức sửa 3 dòng (phần nhìn `Overlays.cs`, áp sau khi Claude merge `U-23b`):**
  ```csharp
  bool nearRight = (size.x * 0.5f - p.x) < 64f;
  if (nearRight)
  {
      // Mirror horizontally: fingertip points up-right onto the right-rail chip; wrist stays safely inside left of chip
      hand.anchoredPosition = p + new Vector2(-12f, -10f);
      hand.localScale = new Vector3(-k, k, 1f);
  }
  ```
  Khi lật ngang `scale.x = -k` với `pivot.x = 0.2`: bàn tay trải từ `p.x - 12 - 54.4 = +98.1` tới `p.x - 12 + 13.6 = +166.1 CSS px` → **lọt hoàn toàn trong `[-196.5, +196.5]` (dư `30.4 CSS px` mép phải)** và không chạm `dock` giữa màn hình.

### 2.2. Đặc tả tọa độ `393 px` & danh sách sprite có sẵn cho `U-61b` (`#collat`, `#hardBan`, `#bRet`)

Claude sắp triển khai `U-61b` (`ready` trong `QUEUE.md`). Bảng dưới chốt sẵn tọa độ an toàn ở `393 px` và sprite **đã có sẵn** trong `Assets/Resources/UI/` (không cần vẽ mới, 0 chồng lấn `Hud.cs` + `U-61a`):

| Phần tử `U-61b` | Tọa độ an toàn ở `393 px` (trong `Hud.col`) | Chiều rộng × cao | Kiểm tra chồng lấn với HUD hiện có + `U-61a` | Sprite & màu có sẵn khớp `docs/STYLE-GUIDE.md` |
|---|---|---|---|---|
| **Thanh cảnh báo Nhà xanh (`#collat`)** *(từ L15+)* | Neo `(0.5, 1)`, `pos = (0, -123)`, pivot `(0.5, 1)` | `216 × 26` | Trùng khe dọc `Hud.tip` (`y = -123..-161`), nhưng `Hud.tip` chỉ hiện ở L1–L2 còn `keep` mở từ L15 → **0 chồng lấn**; cách đáy thẻ `85%` (`y = -115`) đúng `8 CSS px`, cách `U-61a` `countT` `(36, -66)` rõ ràng | Khung `ui-pill-hud-dark` (tint `#1E356B`), thanh fill `ui-bar-fill-white` (`#5FB8FF` → nháy `#E5322D` khi chạm ngưỡng `keepMax`), icon khiên `ui-ic-white-shield` tint `#FFC633` |
| **Banner đầu màn Hard / Boss (`#hardBan`)** *(L8, L14, L18, L20, L28, L30)* | Neo `(0.5, 0.72)`, `pos = (0, 0)`, pivot `(0.5, 0.5)` | `308 × 68` | Cùng trục `captionT` (`TIMBER!`, chỉ hiện lúc sập) → **0 chồng lấn**; chạy `1.2 s` đầu pha Plan (`scale 0 → 1.15 → 1`, tắt theo `Save.D.rm`) đúng `STYLE-GUIDE.md` §9 | Hard: `ribbon-hard` + chữ `#FFE27A` viền `#2A0B4D`; Boss: `ui-ribbon-wide` + chữ `#FFF8E1` viền `#7A3200` |
| **Vòng tâm ngắm booster + số cú vung (`#bRet`)** *(L9 Ball, L31 Sky)* | Bám điểm chạm / ngắm trên 3D; nhãn số cú vung neo cạnh dưới vòng (`y - 44`) | Vòng `72 × 72` (`PORT-NOTES` §4), pill số `76 × 22` | Chỉ bật khi `armed == "wreck" | "sky"` ở pha Plan → không đụng `dock` (`y = 20..80`) | Vòng dùng `Tutor.RingTex` tint `#FFC633` (Ball) / `#E5322D` (Sky); pill số dùng `ui-pill-dark-trans` + chữ `2 SWINGS LEFT` trắng đậm |

### 2.3. Rà soát đối chiếu nhanh UI hiện tại vs `docs/STYLE-GUIDE.md` & `test-20261219-0201.md`

| Mục kiểm tra | Vị trí code | Hiện trạng | Đánh giá & hành động |
|---|---|---|---|
| Copy thẻ `NEW: CONCRETE` (L21) | `Overlays.cs:478` | `"Heavy slabs — target the supports!"` | **Mâu thuẫn `U-76` (toà trên đất)** — giống lỗi `NEW: BRICK` đã bỏ dòng gợi ý ở `U-77a`. Cần bỏ dòng gợi ý khi tới L21 (hoặc gộp đợt sửa `Overlays.cs` tới). |
| Khay `tray` popup `PreLevel` khi khoá (L8) | `Overlays.cs:750` | Cố định `h = 128 px` | Góp ý nhẹ của Claude (`test-20261219-0201.md` §5): khi cả 3 ô khoá thừa ~`6–8 px` dưới pill `Lv.N`; có thể hạ `128 → 120 px` ở lượt sửa `Overlays.cs` kế tiếp. |
| Màu nút `BLAST!` (đỏ vs cam) | `Hud.cs:208` | `ui-btn-red-rect` (`#E5322D`, viền `#6B0E0A`) | Khác bảng §0 `STYLE-GUIDE.md` (`#FF6A1A` cam), nhưng **khớp đúng bản Demo v2 đã chốt** và tách hẳn màu vàng-cam của thanh tiến độ. **Giữ nguyên**, không tự đổi nếu Khai không yêu cầu. |
| Trạng thái `armed` nút booster + `clearPill` Win + toast rương L10 | `Hud.cs:273`, `Overlays.cs` | Đã chụp ảnh đầy đủ ở `U-77-L6-10` | Đã nằm trong **`U-77c` (`proposed`)**, chờ Khai duyệt. |
| `Audio/amb.mp3` (`147 KB`) | `Resources/Audio/` | Tắt hoàn toàn (`PORT-NOTES.md:143`) | Xem xét dọn cùng đợt `U-85b` (nối bộ 64 SFX ASMR của Claude). |

---

## 3. Đề xuất việc cho `QUEUE.md` (ghi nháp PREP — sẽ thêm `proposed` ở lượt `GO ROLE=build`)

1. **Cập nhật số liệu cho `U-38` (`gemini`, đã `proposed` trong `QUEUE.md`):** xác nhận chính xác **`53` PNG thừa** (`4.05 MB` đĩa / **`17.33 MB` RGBA32**, chiếm `25.9 %` tổng VRAM texture trong `Resources/`), gồm `43` tệp `0` tham chiếu toàn dự án và `10` tệp chỉ còn trong comment/generator cũ — nên duyệt chạy trước mốc build di động **`U-84`**.
2. **Đề xuất mới `U-89` (`gemini`, `proposed` — cho mốc `U-84`):** tối ưu `Assets/Editor/CityBlastAssetPipeline.cs` — đưa 3 texture 3D nền (`la-atlas`, `la-skyline`, `la-sand`, `6.07 MB` RGBA32) vào nhánh 3D có mipmap + `anisoLevel = 4`, và thêm platform override iOS/Android (`ASTC_6x6` cho ảnh nền/thẻ `≥ 256 px`, `ASTC_4x4` cho chrome 9-slice) để hạ tổng dung lượng texture build & VRAM từ **`66.88 MB` → `~7–9 MB` (−87 %)**, kiểm chứng bằng ảnh trước–sau `1080×1920` (0 giảm độ nét ở `393 px`).
3. **Ghi chú phối hợp `U-23b` (`Overlays.cs`, phần nhìn Gemini):** ngay sau khi Claude merge `U-23b`, kiểm ảnh chụp L9/L19 và áp sửa `nearRight` 3 dòng cho `Overlays.Tutor` để xoá lỗi cắt `12.4 CSS px` bàn tay ở mép phải màn hình `393 px` (tiện gộp tinh chỉnh khay `PreLevel` L8 bớt `8 px` và bỏ dòng `"target the supports!"` của `NEW: CONCRETE`).
