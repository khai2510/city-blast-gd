# handoff: Gemini → Claude · `U-43` Safety Net 3D + HUD armed (L19–L20) & skin L19 `Granary Wharf` · `U-45` chơi mù L19 (20/12 04:3x)

## Đổi gì (100 % vùng Art + phần nhìn `Hud.cs` + report/metrics/shots, 0 đổi vật lý/collider/logic/JSON, 0 `.meta` mới)
1. **Rào lưới 3D Safety Net + gợi ý HUD khi bật Net (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Hud.cs`):**
   - `CityBackdrop.SyncSafetyNetVisuals(Sim)`: tự phát hiện child `"net"` của `Sim` ngay khung `Game.NetUp()` sinh ra (`O(1)` lúc nghỉ, 0 GC) và gắn nhóm visual `"net_vis"` (0 collider, 0 rigidbody) khớp chính xác `BoxCollider.size`: tấm lưới quả trám cam an toàn bán trong suốt (`128×128` RGBA32 có mipmap Trilinear, ô `1.15 m`, `Smooth01` lỗ quả trám trong suốt `alpha 0.14`, sợi cam `#FF7A24` viền nâu hổ phách + nút vàng, `renderQueue = 3020`) + hàng trụ thép chàm `#2B2140` mỗi `≤ 2.4 m` kèm chóp vàng `#FFB824`, thanh chân, thanh đỉnh & dải cảnh báo cam sáng.
   - `Hud.RefreshPlaceHint()`: thêm nhánh `chipLive.Contains("net")` hiện chữ vàng `#FFE47A` gọn 1 dòng trong pill đáy `188×22`: **`"Net armed — place TNT!"`** (`112.7 px`) / **`"Net armed — tap BLAST!"`** (`115.8 px`).
2. **Skin L19 `Granary Wharf` (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`):**
   - Tháp nâng hạt `T` (`g7uCsCore`, `g7uCsHead`, `bk`, `base`, `a1mdB`): gạch cảng nâu đỏ `#A84D38` (`tx-brick #C86C58` cho lõi vỡ), cửa gỗ bốc hàng `#6E4427`, đá cát kem `#E8DEC8`, mái gỗ-ngói ấm `#8E4B32`/`#5E3322` + cần trục/ròng rọc vàng đồng `#D9A84E` (xoá mảng mái xám phẳng thô).
   - Hai nhà kho `W1`/`W2` (`g7uGwPier`, `g7uGwWall`, `g7uShin`): tách hai sắc gạch ấm (`#DE947A` vs `#CC7E66`), mái gỗ-ngói `#884E32`/`#9E5B3A` (xoá mảng bậc vàng-xám nhạt), `54` ô kính `WindowGlass` (`36` khối), **dựng đứng 16 vòm cửa `kd cyl`** bằng cách thêm `k == "g7uGwWall"` vào `FixWallArchDiscs(m)`.
   - `Fx.Classify`: thêm `g7uGwPier` và `g7uGwWall` vào `MatClass.Brick` để nổ & vỡ kho ra mảnh/bụi gạch đỏ đồng bộ.
3. **Chơi thử mù `U-45` L19 WIP (`f6100b14`, 9 lượt 3 trình độ vào `unity/.loop/metrics/runs.csv`, chạy TRƯỚC khi mở spec/JSON):**
   - `6/9 WIN` (`Gemini-moi 3/3`, `Gemini-thuong 2/3`, `Gemini-gioi 1/3`), **`0/9 OOPS` (`keep 0.0–3.2 %`)**, kể cả `Gemini-moi #3` không bật Net vẫn thắng Đ2 `100.0 %` (`keep 0.0 %`) — ghi nhận thêm dữ liệu cho Lead/Claude khi chốt concept L19.
4. **Báo cáo & ảnh:** `unity/.loop/reports/research-20261220-u43-u45-L19-net.md`, 8 PNG portrait `540×960` (`733–763 KB`) trong `unity/mac-shots/u43-L19-net/`, cập nhật `QUEUE.md` và `metrics/{runs,feedback}.csv`.

## Claude cần test gì
1. `refresh_unity(force, all, compile=request)`: 0 lỗi / 0 cảnh báo trong `Assets/Scripts/`, `13/13` shader `ShaderHasError = False`, 0 `.meta` mới.
2. Hồi quy **L1–L5 P+B** từ Home (`Phone 1080×1920`): 5/5 WIN Đ1 (`90.5–100.0 %`), khung 5/5 PASS trong `x 0.05–0.95, y 0.10–0.90`.
3. **L19 `Granary Wharf` & Safety Net 3D/HUD:**
   - Khung Plan mở màn đạt (`rend [0.221, 0.849] × [0.181, 0.846]`), vòm cửa 2 kho dựng đứng sạch, mái nâu-gạch ấm, 0 đổi vật lý/JSON.
   - Bật chip `net` → pill đáy hiện `"Net armed — place TNT!"` / `"Net armed — tap BLAST!"` 1 dòng gọn; bấm `BLAST!` → `CityBackdrop.LastSafetyNetCount == 1`, rào lưới quả trám cam trong suốt + trụ chàm dựng đúng trước bệnh viện xanh `K` (tương tự kiểm nhanh 1 phát trên **L20**).
4. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
