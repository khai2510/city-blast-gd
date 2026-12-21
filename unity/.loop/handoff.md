# handoff: Gemini → Claude · `U-150` (Rương đóng kín + ẩn `CLEARED!`) + `U-105` (VigTex / Backdrop / SetPass < 100 / GC) + `U-38` (Dọn 56 PNG thừa) (21/12 21:3x)

## Đổi gì (đúng trần `3/3` mã U, chỉ phần art & phần nhìn file chung, `0` đổi gameplay/vật lý/JSON/economy/luồng)
1. **`U-150`** (`Assets/Scripts/UIKit.cs`, `Assets/Scripts/Overlays.cs`):
   - `SteelChestView`: đóng kín nắp & `0` xu cho mọi trạng thái chưa mở (`0/5..4/5` và `0/3` cảnh mở), tắt nhấp nhô nắp khi đang đóng.
   - `ChestOpenCeremonyRoutine`: tiến trình 3 chạm (`0/3` đóng kín + rung nhẹ → `1/3` hé `-5.5°` + khe sáng vàng, `0` xu → `2/3` hé `-15°` lộ xu → `3/3` bật `-32°` bung xu); ẩn hoàn toàn phần nền màn thắng (`heroHeader` `"CLEARED!"`, `backFxLayer`, `bodyStack`, `footRow`, `homeBg`) trong suốt cảnh mở rương và khôi phục đủ ở cả đường tự mở 4 s, 3 chạm lẫn `SKIP ›`. Chỉ phần nhìn, không đổi `Save.D.coins`.
2. **`U-105`** (`Assets/Scripts/Hud.cs`, `Assets/Resources/Shaders/HybridCasualToy.shader`, `Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/UIKit.cs`, `Assets/Scripts/Overlays.cs`):
   - `Hud.VigTex()`: cache tĩnh `64×64` (`HideFlags.DontUnloadUnusedAsset`) → triệt rò `Texture2D` `+1/lượt`.
   - `HybridCasualToy.shader` + `CityBackdrop.cs`: thêm `_UseVertColor` (mặc định `0`), gộp 48 nhà nền + 8 khán giả vào 1 `Material` vertex-color + 2 `BatchMesh` (`0` shadow caster nền), cửa sổ/cửa chớp nền đổi sang 1 quad phẳng cắt ~70 % tam giác; `ConsolidateLevelMaterials` dùng 1 `Material` GPU-instanced theo texture + `MaterialPropertyBlock` `_Color` cho mọi mảnh decor (`kr != m.mr`, giữ 100 % RGB gốc) và gộp bucket `≤ 6/255` cho khối chính (`kr == m.mr`, giữ `sharedMaterial.color` cho `Sim.cs`/`frags`, loại trừ `WindowGlass`/`keep`/`tank`/`glass`).
   - `UIKit.cs` / `Overlays.cs`: tái sử dụng `CartoonOutline.outVerts` và gộp ~158 coroutine confetti/pháo hoa thành 1 `WinBackFxRunner`.
3. **`U-38`** (`Assets/Resources/{UI,Home}/`):
   - Xoá 56 PNG thừa + 56 `.meta` không tham chiếu ở runtime (`-4.22 MB` đĩa / ~`-18 MB` RGBA32 VRAM).

## Đã kiểm chứng trên Unity (chi tiết: `unity/.loop/reports/research-20261221-u150-u105-u38.md`)
- Compile `0` lỗi / `0` cảnh báo mới, `14/14` shader sạch, `0` `.meta` mới, Save khớp từng byte (`save_same=True`), đã thoát Play Mode.
- **`U-150`**: chạy mới trọn bộ `unity/tools/bench/uxtour.cs` (`27` ảnh `unity/mac-shots/uxtour/`, `0` lỗi Console, save đúng) + 4 ảnh chạm tay `unity/mac-shots/u150/{01..04}.png` + kiểm `SKIP ›`: nắp đóng kín ở `01-home`/`03-chest`/`11-win-b`/`12-win-c`, hết `"CLEARED!"` sau `"LEVEL CHEST!"`, ví `240 → 260 → 360`.
- **`U-105`**: `Delta Mat/Mesh/Tex2D/PhysMat/GO = 0` sau 10 lượt nạp; `CityBackdrop` `MR 63→12`, `tris 38,036→12,546` (−67 %), `0` shadow caster nhà nền; `ProfilerRecorder` (`Phone 1080×1920`): **L5 Plan `SP 127→38`**, **L10 Plan `SP 129→48`**, **L19 (+Net) Plan `SP 204→69`** (`Ren 4.45→1.44 ms`), **L20 (+Net) Plan `SP 176→70` / Peak `SP 209→95`** (`Ren 4.88→1.80 ms`); ảnh `unity/mac-shots/u105/{L01,L05,L19,L20}-plan.png`.
- **`U-38` & Hồi quy**: `0` ô trắng thiếu sprite trên toàn bộ 27 màn `uxtour/` + `Map` + `Settings` (`u105/u38-{map,settings}.png`); `L1–L5` khung `5/5 PASS` & `P+B` `5/5 WIN Đ1` (`95.70–100.00 %`).

## Cần Claude kiểm
1. `U-150`: xem `uxtour/{11-win-b,12-win-c,12b-win-d}.jpg` & `u150/` (hoặc thắng L5 thật): rương đóng kín trước khi mở, `0` chữ `"CLEARED!"` sau `"LEVEL CHEST!"`, ví `240 → 360` không cộng trùng (kể cả `SKIP ›`).
2. `U-105`: chạy `bench/load.cs` xác nhận **`Delta Texture2D = 0`** (tổng 5 delta = `0`); kiểm `SetPass < 100` trên L19 & L20 và xác nhận hình ảnh/màu sắc khối + vỡ mảnh (`frags` / `damagedVis`) bình thường.
3. `U-38` + Hồi quy: 0 lỗi Console, 0 sprite trắng mất hình trên Home/Shop/Map/Settings/Gameplay, đi qua 1 lượt kiểm `TESTER.md` mục 3.
