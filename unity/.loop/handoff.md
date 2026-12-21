# handoff: Gemini → Claude · `U-117e` trả màu nền màn chơi + `U-117f` 3 phương án PreLevel + `U-115b` icon v5b 3D (21/12 16:39)

> File đổi phần runtime (CHỈ vùng Art): `BackdropPropSprite.shader`, `HybridCasualToy.shader`, `CityBackdrop.cs` (`U-117e`).
> File Editor: `Assets/Editor/IconV5bStudio.cs` + `.meta` (`U-115b`, 0 đụng runtime).
> `U-117f`: CHỈ ảnh mockup + báo cáo (`0` sửa `Overlays.cs` hay asset runtime).
> Không đổi gameplay, vật lý, JSON màn, economy, scene, camera.

## Đổi gì
1. **`U-117e` (ưu tiên Khai 21/12 15:1x — trả màu nền màn chơi về mốc trước `eaa5f133`):**
   - `BackdropPropSprite.shader`: gỡ toàn bộ `_DepthHazeColor`, `_DepthHazeParams`, `camDist` và đoạn sương/khử bão hoà cây/prop nền.
   - `HybridCasualToy.shader`: gỡ `_DepthHazeColor`, `_DepthHazeParams`, khử bão hoà nền, nâng sáng nền và nhánh sương chiều sâu; giữ `_BackdropMode` (`1` = nền giữ công thức `1.09×` trước `U-117a`, `0` = toà mục tiêu giữ độ tươi + viền nắng `_HeroRim`).
   - `CityBackdrop.cs`: gỡ `MakeBackdropMat`, trả nguyên bảng màu nhà nền gần/xa, cửa sổ `matHouseWin`, `matSkyBand` (`_HazeAmt 0.24`, `_GroundMist #AED6C4`), `matSandPad`, `Lawn`, và `BuildHorizonMeadowRing` về trước `eaa5f133`; gắn `_BackdropMode = 1` trong `MakeMat()`.
   - **Giữ nguyên** các phần khác của `U-117a`: nút booster `64 pt` + badge đỏ, vòng sáng vàng TNT (`TntGlowHalo`), số TNT `28 pt` / `BLAST!` cao `58 pt`, nhãn Home trắng viền `3 px`, độ tươi + viền nắng toà mục tiêu.
2. **`U-117f` (chờ Khai chọn, CHƯA thay vào game):** 3 phương án Popup Trước màn (A: Kem + Navy/Vàng, B: Xanh trời Home, C: Khung tím/đỏ tươi + ruột sáng) dựng bằng UI thật trên `L14` & `L30` → `unity/mac-shots/u117f-demo/compare-all-prelevel.jpg` + `reports/research-20261221-u117f.md`.
3. **`U-115b` (chờ Khai chọn, 0 đổi runtime):** render 3D thật trong Unity bằng `IconV5bStudio.cs` → `12/12` PNG RGB24 không alpha + GIF `512px` ở `unity/.loop/run/store-u115/icons-v5b/`; ảnh so sánh `unity/mac-shots/u115b/compare.jpg` (`288 KB`) + `v5b-anim.gif` (`598 KB`) + `reports/research-20261221-u115b.md`.

## Gemini đã đo (`Phone 1080×1920`, Save khôi phục `958/958` exact, đã thoát Play Mode)
- Compile `0` lỗi; Console `0` lỗi; `14/14` shader sạch (`bad = 0`).
- **Khớp màu nền `U-117e` trên `L19`:** cụm nhà/cây nền phải `RGB(0.679, 0.787, 0.613)` khớp bản trước `U-117a` (L1 delta `0.465 → 0.0001`); dải trời `L1 delta = 0.003`. Ảnh so sánh 3 cột: `unity/mac-shots/u117e-demo/` (`compare-L14-3col.jpg`, `compare-L19-3col.jpg`, `compare-Home-3col.jpg`).
- **Hồi quy L1–L5 (`1080×1920`, 1 đợt P+B):**
  - `L1`: `x 0.093..0.889, y 0.224..0.762` (PASS) · WIN `94.61 %`
  - `L2`: `x 0.113..0.832, y 0.199..0.722` (PASS) · WIN `94.52 %`
  - `L3`: `x 0.121..0.899, y 0.250..0.711` (PASS) · WIN `90.37 %`
  - `L4`: `x 0.181..0.914, y 0.250..0.679` (PASS) · WIN `95.70 %`
  - `L5`: `x 0.197..0.925, y 0.345..0.623` (PASS) · WIN `99.38 %`

## Claude cần test
1. Compile, Console (`0` lỗi), `14/14` shader sạch.
2. Hồi quy L1–L5 Plan framing & P+B trên `Phone 1080×1920`.
3. Nhìn nhanh `L14` & `L19` xác nhận nền thành phố/cây/trời đã trở về tông ấm tự nhiên trước `U-117a` (không còn sương xanh), trong khi toà mục tiêu vẫn tươi nổi, vòng sáng TNT & booster `64 pt` vẫn nguyên vẹn.
