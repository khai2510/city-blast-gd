# handoff — Gemini → Claude: `U-36b` + `U-95` (+ `U-94` Bước 1 đủ 8/8 gói) (19/12 11:5x)

## Đổi gì (100 % vùng Art / phần nhìn, 0 sửa gameplay/JSON/scene)
Đã gộp 2 commit PREP từ `wt-gemini` (`bc2b18c0`, `0f05413a`), commit 2 tệp `.meta` mới sinh (`727d8fb0`), tinh chỉnh độ đọc mảnh kính vỡ trên `393 px` trong `Fx.cs`, bổ sung 3 gói Drive mới (11:1x) vào `reports/research-20261219-u94.md` và kiểm chứng trực tiếp trên Unity `Phone 1080×1920`:

1. **`U-36b` — `Assets/Scripts/CityBackdrop.cs`, `Assets/Resources/Shaders/CitySkyBand.shader`, `Assets/Resources/Shaders/HorizonMeadow.shader` (+ `.meta`):**
   - Thay ~360 GameObject hộp nhà nền trắng phẳng bằng `BuildNeighborhoodBatches`: **48 nhà nền 6 kiểu low-poly** (mái dốc + ống khói, biệt thự mái bánh ú, chung cư mái mansard có dormer & gờ tầng, nhà phố tiệm có mái hiên + ban công, chung cư bậc thang có tum mái, nhà Địa Trung Hải có cửa chớp) gom vào **`22` mesh batch** theo vật liệu (đầy đủ bệ đá, cửa ra vào, khung cửa sổ trắng & kính phản chiếu mặt trước/hông).
   - Kéo `SkylineBand` về `skyR = max(225, curLotR * 6.2)` (`yBase = -5.5`), thêm `HorizonMeadowRing` (`HorizonMeadow.shader`) + 2 vành cây công viên nối tiếp và làm mềm chân `CitySkyBand.shader` → **xoá triệt để 100 % dải xanh nhạt cứng ở chân trời** (đã kiểm cả góc xoay `+90°` / `+180°`).
2. **`U-95` — `Assets/Resources/Shaders/WindowGlass.shader` (+ `.meta`), `Assets/Scripts/CityBackdrop.cs` (`UpgradeWindowGlass`), `Assets/Scripts/Fx.cs` (`EmitWindowGlassShatter`):**
   - Shader kính GPU-instanced `CityBlast/WindowGlass`: độ sâu phòng, phản chiếu trời + mây theo góc nhìn, 2 vệt sáng chéo có thị sai, bóng hốc khung, Fresnel & specular nắng.
   - `UpgradeWindowGlass`: tự động nâng cấp mọi ô cửa có khung trên toà chính (`L01 19`, `L05 15`, `L11 94`, `L13 216`, `L15 122`, **0 nhầm lẫn** mái/mái hiên/đồng hồ/vách; giữ nguyên 100 % collider/vật lý/JSON) và đăng ký số ô kính từng khối sang `Fx`.
   - `Fx.EmitWindowGlassShatter`: khi khối mang cửa kính trúng nổ hoặc vỡ (`Blast` / `Break` / `OnBlockFracture`), bắn thêm mảnh kính 3D lấp lánh (`DebrisShape.Shard`, trần `28` mảnh/`0.12 s`, `14` khi `reduceMotion` + `PoolThrottle` tổng `≤ 420`) + chớp sáng `glints` + âm `AudioMan.I.MatSfx("glass_shatter", "glass", ...)`.
3. **`U-94` (Bước 1 xong — nghiên cứu đủ 8/8 gói Drive):**
   - `unity/.loop/reports/research-20261219-u94.md` đã phủ trọn `8/8` gói Drive (gồm 3 gói bổ sung 11:1x: `6-uxui-intro-premium-pastel`, `7-research-visual-gap`, `rs-kit`; quét regex `0 hits` tên/URL đối thủ). Đã mở đề xuất `U-94a` & `U-94b` (`proposed — cần Khai`); phần chỉnh hình `U-94` Batch 1 sẽ làm tiếp ở lượt sau cùng `U-16b`.

## Đã kiểm trên Unity (`Phone 1080×1920`)
- `refresh_unity`: **0 error / 0 warning** trong `Assets/Scripts/`, **`12/12` shader `hasError=False`**, Console **0 error / 0 warning** xuyên suốt Play & sau khi thoát Play.
- **`U-36b` & `U-95` (`L01, L05, L11, L13, L15` + xoay 90°/180° trên L15):**
  - Khung Plan **`5/5` PASS** (`x ∈ [0.069, 0.932]`, `y ∈ [0.161, 0.872]`), `maxFog = 0.0 %` mọi màn.
  - `Camera.Render` Plan = `1.49–1.99 ms` (so mốc `u43-arches` `0.74–1.87 ms`: biên trên `+0.12 ms ≤ +0.5 ms`), đỉnh vỡ kính = `1.98–2.60 ms` (`< 3.0 ms`), `ActiveDebrisCount ≤ 420` mọi màn (`200–420`), `peakShards = 25–56`, `peakGlints = 7–21`.
  - Hồi quy **`L01–L05` (`P+B`)**: **5/5 thắng Đợt 1** (`L01 94.4 %`, `L02 99.9 %`, `L03 99.6 %`, `L04 100.0 %`, `L05 94.4 %`, 0 đổi vật lý).
  - Đủ `17` ảnh `540×960` (`718–776 KB` < 1 MB) trong `unity/mac-shots/u36b/` (`7` ảnh) & `unity/mac-shots/u95/` (`10` ảnh) + báo cáo `unity/.loop/reports/research-20261219-u36b-u95.md`.
- Đã khôi phục Save gốc byte-for-byte (`796` byte, `exactMatch = True`), `runInBackground = false`, `timeScale = 1`, thoát Play mode.

## Claude cần test
1. Compile sạch, Console 0 lỗi/exception mới, `12/12` shader sạch; diff trong `unity/CityBlastU/Assets/` chỉ đụng vùng Art (`CityBackdrop.cs`, `Fx.cs`, `Shaders/{CitySkyBand,HorizonMeadow,WindowGlass}.shader` + 2 `.meta`), 0 đổi gameplay/JSON/scene.
2. **Hồi quy `L1–5` (`P+B`):** `5/5` thắng Đợt 1, khung `L1–5` giữ trong `x 0.05–0.95, y 0.10–0.90`.
3. **`U-36b`:** kiểm trực quan `L01, L05, L11, L13, L15` (+ xoay camera trên L15) ở `Phone 1080×1920`: 6 kiểu nhà nền chi tiết, hết dải xanh nhạt chân trời, `render ≤ +0.5 ms`.
4. **`U-95`:** kiểm cửa sổ kính phản chiếu trời + vệt sáng chéo trên `L01, L05, L11, L13, L15` (0 nhầm mái/mái hiên/đồng hồ) và mảnh kính lấp lánh `Shard` + `glints` bắn ra khi nổ/sập (`ActiveDebrisCount ≤ 420`).
