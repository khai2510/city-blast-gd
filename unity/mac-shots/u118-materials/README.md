# U-118 — Quay cảnh vỡ từng vật liệu (`Fx.MatClass`, 9/9 vật liệu)

Tài liệu tổng hợp cảnh quay cận cảnh cho cả **9 `MatClass`** trong `Assets/Scripts/Fx.cs` (`Timber` làm mốc so sánh cùng 8 vật liệu: `Concrete`, `Brick`, `Stone`, `Steel`, `Rc`, `RoofTile`, `Glass`, `Tank`) để Khai kiểm tra trực tiếp. **Không sửa code/Fx, không chấm điểm và không đề xuất sửa trong bản giao này.**

## 1. Ảnh tổng quan (cùng khung `+0.4 s` sau lúc khối vỡ)
- **`all-materials.jpg`** (`1676×1890`, `700 KB`) — lưới `3×3` ghép cả 9 vật liệu tại đúng mốc `+0.4 s` sau lúc khối mục tiêu vỡ (`Timber` ở góc trên trái làm mốc đối chiếu).

## 2. Cách quay
- **Nguồn dựng:** chạy thật trong Unity Editor Play Mode trên nhánh `ws-unity` hiện tại (`Reduce Motion = False`, không sửa code/shader/asset/Fx, đã khôi phục `Save` gốc `937` byte và thoát Play Mode, Console `0` lỗi / `0` cảnh báo).
- **Camera:** đặt cố định hoàn toàn (`CameraRig` tạm tắt trong lúc quay nên `0` rung/zoom/xoay), `FOV = 34°`, chiếu trực diện mặt đón nắng của khối mục tiêu và vẫn thấy nền/cấu kiện xung quanh để quan sát trọn quá trình `nổ → vỡ → mảnh rơi & nảy → bụi tan`.
- **Tốc độ & thời lượng:** bắt khung trực tiếp từ `Camera.main` qua `RenderTexture` `540×540` (MSAA 4×) trong `Camera.onPostRender` ở `Time.captureFramerate = 30`, ghi `timestamps.csv` theo thời gian mô phỏng `sim.gameT` cho tới khi đủ `≥ 3.05 s` sau lúc khối mục tiêu vỡ (`tgt.dead == true`), sau đó lấy mẫu lại đúng **`30 fps`** (`33 ms/khung`, `0.13–0.20 s` trước nổ + `3.00 s` sau lúc vỡ, tổng ~`3.2 s`).
- **Định dạng giao:**
  - `<vatlieu>.gif`: động `30 fps`, rộng `440–540 px`, dung lượng `1.76–3.80 MB` (`≤ 4 MB`).
  - `<vatlieu>-frames.jpg`: 4 khung tĩnh cạnh nhau tại đúng **`+0.1 s` / `+0.4 s` / `+1.0 s` / `+2.5 s`** tính từ lúc khối mục tiêu vỡ, kèm số `debris` và `fx` (số hạt ParticleSystem đang sống).

## 3. Danh sách màn, toà & khối quay

| # | Tệp giao | `MatClass` | Màn | Toà (`bid`) & khối mục tiêu (`key`, `hp`) | Số TNT | GIF (`30 fps`) | Tình trạng trong L1–30 |
|---|---|---|---|---|---|---|---|
| 1 | `timber.gif` · `timber-frames.jpg` | `Timber` *(mốc)* | `L01 Pillar Stage` | Toà `A` — xà/cột gỗ #14 (`wpost`, `hp=30`) | 1 | `3.68 MB` (`480 px`, `95 f`) | Có ở 7 màn (`L01–05`, `L07`, `L10`) |
| 2 | `concrete.gif` · `concrete-frames.jpg` | `Concrete` | `L29 Car Park Tower` | Toà `C` (nhà xe 6 tầng) — cột bê tông #49 (`concrete`, `hp=394`) | 2 | `3.71 MB` (`540 px`, `103 f`) | Có ở 8 màn (`L21–27`, `L29`) |
| 3 | `brick.gif` · `brick-frames.jpg` | `Brick` | `L08 Star Fort` | Toà `F` (tường thành ngoài) — tường gạch #244 (`bkw`/`bk`, `hp=40`) | 2 | `2.91 MB` (`540 px`, `97 f`) | Có ở 21 màn (`L04`, `L06–20`, `L23`, `L25`…) |
| 4 | `stone.gif` · `stone-frames.jpg` | `Stone` | `L20 Twin Spire Minster` | Toà `W2` (tháp đá đông) — thân đá vôi #73 (`g7uCsCore`, `hp=560`) | 3 | `3.80 MB` (`440 px`, `95 f`) | Có ở 14 màn (`L06`, `L09`, `L12`, `L14`, `L18`, `L20`, `L22`…) |
| 5 | `steel.gif` · `steel-frames.jpg` | `Steel` | `L36 Harbour Crane` | Toà `A` (khung cần cẩu) — trụ/sàn thép #10 (`steel`/`mdS`, `hp=300`) | 2 | `3.43 MB` (`540 px`, `103 f`) | **Không có trong L1–30** *(trừ L28/L30 chưa đọc để giữ chuẩn mù U-45; đầu tiên gặp ở L34 `rail`, L35 `mdeck`, nhiều nhất ở L36 `steel`/`mdS` — 6 khối)* |
| 6 | `rc.gif` · `rc-frames.jpg` | `Rc` | `L24 Civic Steps` | Toà `O1` (tháp bê tông cốt thép) — lõi #103 (`g7uPtCore`, `hp=1040`) | 5 | `3.62 MB` (`500 px`, `95 f`) | Có ở 8 màn (`L21–27`, `L29`) |
| 7 | `rooftile.gif` · `rooftile-frames.jpg` | `RoofTile` | `L03 Clock House` | Toà `A` (mái dốc đỏ) — mái ngói #29 (`g7uRoof`, `hp=15`) | 1 | `3.09 MB` (`540 px`, `97 f`) | Có ở 21 màn (`L01–04`, `L06–20`, `L25`…) |
| 8 | `glass.gif` · `glass-frames.jpg` | `Glass` | `L32 The Bullet` | Toà `A` (mặt tiền kính) — mảng kính #38 (`mglass`, `hp=14`) | 1 | `3.77 MB` (`500 px`, `95 f`) | **Hiếm khối `glass` độc lập trong L1–30** *(chỉ 1 khối ở chóp hải đăng `L04`, 2 khối ở `L10`; các màn `L23`/`L26`/`L27`/`L29` dùng lớp kính cửa sổ `WindowGlass` gắn trên khối bê tông/gạch kích hoạt `EmitWindowGlassShatter`. Khối mặt tiền `mglass` nguyên bản bắt đầu ở `L31` (8 khối) và `L32` (16 khối) nên quay tại `L32`)* |
| 9 | `tank.gif` · `tank-frames.jpg` | `Tank` | `L25 Tram Depot` | Toà `D` (cụm 4 thùng dầu) — thùng đỏ #26 (`tank`, `hp=16`) | 1 | `1.76 MB` (`540 px`, `97 f`) | Có ở `L25` (6 thùng đỏ `tank`, nổ thứ cấp `OnFuel`) |

## 4. Profile `Fx.cs` đang dùng cho từng `MatClass` (`Assets/Scripts/Fx.cs:44–154`, `1173–1189`)

| `MatClass` | `shape` | `smoke` | `dust` | `debrisCol` (`blend` pha với màu khối) | `debrisSize` (m) | `altSize` (m) | `rest` | `drag` | `spin` (rad/s) | `life` (s) | `matStyle` |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `Concrete` | `Chunk` | `#C8CCD2` | `#A8AEB6` | `#B0B4BA` (`0.42`) | `0.50 × 0.34 × 0.46` | `0.28 × 0.21 × 0.26` | `0.24` | `0.10` | `7.8` | `2.4–3.8` | `0.10` |
| `Timber` | `Plank` | `#F2DCAF` | `#E8C486` | `#C88440` (`0.20`) | `1.10 × 0.14 × 0.23` | `0.64 × 0.11 × 0.15` | `0.44` | `0.42` | `15.0` | `2.1–3.4` | `0.34` |
| `RoofTile` | `Tile` | `#E6A892` | `#DA8B70` | `#D45236` (`0.16`) | `0.68 × 0.17 × 0.50` | `0.42 × 0.14 × 0.32` | `0.36` | `0.32` | `13.5` | `2.3–3.7` | `0.36` |
| `Brick` | `Chunk` | `#E67252` | `#DC5636` | `#CE4A2C` (`0.58`) | `0.53 × 0.28 × 0.32` | `0.30 × 0.19 × 0.23` | `0.34` | `0.12` | `10.5` | `2.4–3.9` | `0.12` |
| `Stone` | `Chunk` | `#EEDAB2` | `#DFC69C` | `#CCBC9E` (`0.25`) | `0.44 × 0.32 × 0.38` | `0.25 × 0.20 × 0.24` | `0.22` | `0.10` | `7.4` | `2.4–3.8` | `0.10` |
| `Glass` | `Shard` | `#E2F5FC` | `#C0ECFA` | `#A8ECFF` (`0.72`) | `0.64 × 0.54 × 0.07` | `0.38 × 0.33 × 0.06` | `0.38` | `0.24` | `17.5` | `2.0–3.2` | `0.95` |
| `Steel` | `Metal` | `#B4BECA` | `#909CAA` | `#6E7F94` (`0.25`) | `0.64 × 0.17 × 0.39` | `0.37 × 0.12 × 0.26` | `0.40` | `0.08` | `12.0` | `2.3–3.6` | `0.66` |
| `Rc` | `Chunk` | `#B8BCC4` | `#989EA8` | `#92969E` (`0.42`) | `0.48 × 0.32 × 0.44` | `0.28 × 0.20 × 0.26` | `0.20` | `0.08` | `6.2` | `2.5–3.9` | `0.10` |
| `Tank` | `Metal` | `#4E4A54` | `#886E58` | `#D83426` (`0.25`) | `0.52 × 0.14 × 0.34` | `0.30 × 0.10 × 0.22` | `0.38` | `0.10` | `12.5` | `2.2–3.5` | `0.62` |

*Ghi chú bổ sung từ `Fx.cs`:*
- **5 mesh mảnh 3D thủ tục (`DebrisShape`):** `Plank` (thanh gỗ gãy vát 24 tris), `Tile` (ngói cong vát cạnh 24 tris), `Chunk` (cục đa diện lồi lõm 24 tris — dùng chung cho `Concrete`, `Brick`, `Stone`, `Rc`), `Shard` (mảnh kính mỏng sắc cạnh, có loé sáng `glints` trên không), `Metal` (tấm kim loại cong — dùng cho `Steel` và `Tank`).
- **Hiệu ứng riêng theo vật liệu:** `Glass` bắn chớp loé `glints`; `Steel` bắn tia lửa hàn xanh-trắng `SteelSpark` (`#D4F4FF`); `Tank` bắn thêm tàn lửa `embers` và khói dầu sẫm `#4E4A54`/`#3A3433` qua `OnFuel`.
- **Nảy đất & biến mất:** mọi mảnh rơi với `g = 19.5 m/s²`, nảy tối đa `3` lần trên bãi theo `rest`, giảm tốc ngang theo `drag`, rồi thu nhỏ dần về `0` trong `22 %` cuối vòng đời (`lifeMin–lifeMax`).
