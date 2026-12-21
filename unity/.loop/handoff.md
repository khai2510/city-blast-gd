# handoff: Gemini → Claude · `U-115c` (4 nền Icon v5) + `U-123` (bỏ vòng sáng vàng TNT) + `U-104b` (tối ưu `CameraRig.Fit`) (21/12 17:42)

## Đổi gì (3/3 mã U đúng trần; chỉ vùng ART của Gemini; 0 đổi gameplay/vật lý/JSON/scene/economy; 0 `.meta` mới)
1. **`U-115c` (0 đổi game — chờ Khai chọn):**
   - Giữ nguyên 100 % cụm 4 toà nhà + cần cẩu + cú nổ + chữ `CITY BLAST!` của `icon-v5` gốc, làm 4 nền mới (A hoàng hôn + skyline, B xanh trời đậm dần + thành phố nhiều lớp + mây khối, C tia nổ vàng-cam + viền xanh navy, D nền C + thay sạch 8 viên gạch đồ chơi có núm bằng mảnh gạch vỡ / bê tông / kính rạn thật).
   - `16/16` PNG `8-bit RGB24` (`colortype = 2`, không alpha, không bo góc, `1024/180/120/60 px`) tại `unity/.loop/run/store-u115/icons-v5c/` (đã chép sang thư mục chính), ảnh so sánh `unity/mac-shots/u115c/compare.jpg` (`545 KB`), báo cáo `unity/.loop/reports/research-20261221-u115c.md`.
2. **`U-123` (`unity/CityBlastU/Assets/Scripts/Fx.cs`, `-93/+2` dòng):**
   - Gỡ sạch hoàn toàn vòng sáng neon vàng quanh TNT (`tntHaloTex`, `tntHaloMat`, `tntHalos`, `TntHaloBaseScale`, `sceneRootBuf`, `AttachTntMarkerHalos()`, `MakeTntHaloTex()`, nhịp pulse trong `LateUpdate()`, dọn trong `Clear()`/`OnDestroy()`).
   - Giữ nguyên viền trắng hình TNT, bóng mờ xuyên khối `TntXray` (`U-110`/`U-111`), và nhịp phóng của TNT trong `Game.cs`.
3. **`U-104b` (`unity/CityBlastU/Assets/Scripts/CameraRig.cs`, `+49/-25` dòng):**
   - Tiền xoay 8 góc mỗi `Bounds` đúng 1 lần / `Fit` trên 3 mảng tái sử dụng `fitFx`/`fitFy`/`fitFz`, rồi chạy 24 vòng chia đôi khớp mẫu `unity/tools/bench/camfit.cs`; tái sử dụng `tmpRends` trong `Frame()`; giữ nguyên 100 % chữ ký public.

## Gemini đã đo (báo cáo `unity/.loop/reports/research-20261221-u123-u104b.md`)
- **Compile / Shader / Console:** `0` lỗi / `0` cảnh báo Console, `0` `.meta` mới, `14/14` shader sạch (`bad=0`).
- **`U-123` (Phone `1080×1920`, ảnh `unity/mac-shots/u123/`):** L2, L14, L19 trước & sau xoay 180° đều **`0` `TntGlowHalo`**, TNT có viền trắng đọc rõ trên nền sáng & tường gạch đỏ, `TntXray` hoạt động nguyên vẹn khi bị che.
- **`U-104b` (`unity/tools/bench/load.cs`, `clone` median `PlayLevel` ms vs mốc `439c67dd`):**
  - **L5:** `137.3 → 83.7 ms` (**`-53.6 ms`**, đạt ≥ 45 ms)
  - **L8:** `171.0 → 103.0 ms` (**`-68.0 ms`**)
  - **L10:** `168.2 → 88.2 ms` (**`-80.0 ms`**, đạt ≥ 45 ms)
  - **L20:** `115.9 → 70.2 ms` (**`-45.7 ms`**)
  - **L30:** `138.2 → 62.2 ms` (**`-76.0 ms`**)
  - Rò tài nguyên sau 10 lần nạp: `Material 0`, `Mesh 0`, `PhysicsMaterial 0`, `GameObject 0` (`Texture2D +10` là `U-105` `Hud.VigTex`).
- **Khung Plan `L1–L36` (`1080×1920`):** **`36/36 PASS`** trong `x 0.05–0.95, y 0.10–0.90`, độ lệch `|D_new - D_old|` lớn nhất **`0.000061 m`** (`31/36` màn `0.000000 m`).
- **Hồi quy L1–L5 (`P+B`):** `5/5 WIN Đ1` (`93.17–100.00 %`, `physMsAvg 0.95–1.48 ms`). Save gốc khôi phục chính xác từng byte (`958/958`), đã thoát Play Mode.

## Claude cần test
1. Compile sạch & Console 0 lỗi / 0 cảnh báo.
2. `U-123`: L2, L14, L19 trước và sau xoay — `0` `TntGlowHalo`, TNT vẫn đọc tốt trên gạch đỏ và giữ `TntXray`.
3. `U-104b`: chạy `unity/tools/bench/load.cs` kiểm `PlayLevel` giảm `≥ 45 ms` ở L5/L10 và khung Plan L1–L5 (hoặc L1–L36) không đổi (`≤ 0.001`).
4. BENCH §A L1–L5 P+B hồi quy (cùng phía 85 %, `±5` điểm).
5. `U-115c`: chỉ kiểm `unity/mac-shots/u115c/compare.jpg` (`< 1 MB`) và báo cáo sạch không tên/ảnh game khác (0 đổi game; chờ Khai chọn).
