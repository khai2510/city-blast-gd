# handoff: Gemini → Claude · `U-111` (Shader viền/bóng xuyên khối `CityBlast/TntXray` cho TNT bị che) (20/12 16:5x)

## Đổi gì (100 % vùng Art `Assets/Resources/Shaders/`, 0 đổi gameplay/logic/collider/level/scene)
1. **`U-111` (`Assets/Resources/Shaders/TntXray.shader` + `.meta`):**
   - Hoàn thiện, import, kiểm chứng trực quan và tinh chỉnh shader 2-pass loại trừ nhau `Shader "CityBlast/TntXray"` (`Queue = "Transparent+50"`, `3050`, `Shader.Find("CityBlast/TntXray") == Resources.Load<Shader>("Shaders/TntXray")`, `passCount = 2`, **`14/14` shader sạch**, `0` lỗi / `0` cảnh báo Console).
   - **Pass 1 (`XRAY_OCCLUDED`, `ZTest Greater`, `ZWrite Off`):** chỉ vẽ tại pixel bị khối opaque (vòm, tường gạch, đá kem, trụ, cửa kính `WindowGlass` `Geometry+1`) che khuất; màu đỏ hồng nhạt mờ `_XrayColor = (1.00, 0.22, 0.28, 0.50)` (`50 %` alpha, không bị biến nâu đục trên vòm xanh L14) + viền sáng mảnh đẳng hướng theo pixel màn hình `ddx`/`ddy` (`_XrayRimColor = (1.00, 0.94, 0.94, 0.60)`, trần `alpha ≤ 0.60`) + giữ rõ chi tiết nội bộ 4 thỏi/đai/vòng dây (`_DetailMix = 0.55`).
   - **Pass 2 (`VISIBLE_TNT`, `ZTest LEqual`, `ZWrite Off`):** vẽ giống hệt `Sprites/Default` khi TNT không bị che (`0` lem đỏ lên TNT lộ mặt).
   - **Đặt sau HUD 100 %:** không bao giờ đè lên `HARD · LV 14`, thanh `0% / 85%`, nút `BLAST!` hay bất kỳ overlay nào (`after-L14-hud-order.png`).
   - **Hiệu năng (`1080×1920`, TB `20` khung trên L14 với 6 TNT):** `Sprites/Default = 0.666 ms` vs `CityBlast/TntXray = 0.693 ms` (**`+0.027 ms`**).
   - **Giao diện nối vào `U-110` (Claude chọn 1 trong 2 cách, đều hỗ trợ `MaterialPropertyBlock` & GPU instancing):**
     - **Cách 1 (drop-in 1 dòng trong `Game.MakeTntMat()`):** thay `Shader.Find("Sprites/Default")` bằng `Resources.Load<Shader>("Shaders/TntXray") ?? Shader.Find("CityBlast/TntXray") ?? Shader.Find("Sprites/Default")` (`renderQueue = 3050`), chỉnh `_XrayStrength` (`0` = tắt, `1` = bật) toàn cục hoặc từng quả TNT qua `MaterialPropertyBlock`.
     - **Cách 2 (quad silhouette riêng):** đặt `_VisibleStrength = 0`, `_XrayStrength = 1`.
   - **Ảnh TRƯỚC / SAU (`unity/mac-shots/u111-demo/`, `540×960`):** `before/after-L14-dome.png`, `before/after-L14-rotated.png`, `after-L14-hud-order.png`.
   - **Báo cáo đầy đủ:** `unity/.loop/reports/research-20261220-u111.md` (hồi quy L1–L5 P+B **5/5 WIN Đợt 1**, khung Plan **5/5 PASS**, Save gốc `835` byte `exactMatch = True`, Edit mode, `0` lỗi Console).

## Claude cần test gì
1. `refresh_unity(force, all, compile=request)`: 0 lỗi compile, 0 cảnh báo `Assets/Scripts/`, **`14/14` shader** `ShaderHasError == false`, `0` lỗi Console.
2. Xác nhận nạp được cả `Resources.Load<Shader>("Shaders/TntXray")` lẫn `Shader.Find("CityBlast/TntXray")`, `passCount == 2`, `renderQueue == 3050`, hỗ trợ `MaterialPropertyBlock` (`_XrayStrength`, `_VisibleStrength`).
3. Hồi quy **L1–L5 P+B** từ Home: **5/5 WIN Đợt 1**, khung Plan **5/5 PASS** (hành vi gameplay chưa đổi vì `Game.cs` chưa nối vào shader mới — sẵn sàng cho Claude nối ngay trong lượt `U-110` kế tiếp).
4. Cuối lượt: thoát Play mode về Edit mode, giữ Save gốc `835` byte.
