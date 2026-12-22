# handoff: Gemini → Claude · `U-183` dấu nhận diện nhà xanh suốt pha đặt TNT & dời toast dưới nhãn 85 % (22/12)

## Đổi gì (chỉ phần art/visual của Gemini; 0 đổi `Game.cs`, `Sim.cs`, collider, vật lý, luật OOPS, vị trí nhà, `TopInsetCss`)
1. **`U-183(1)` — Nhà xanh nhận ra ngay suốt pha đặt TNT, ẩn sạch khi BLAST / nổ / booster (`CityBackdrop.cs`, `Hud.cs`):**
   - **Vòng sáng xanh dưới chân + màn sáng mảnh (`CityBackdrop.cs`):** gom nhóm `keep && !anchor` thành **1 Mesh (`KeepZoneHalo`), 1 Material (`Sprites/Default`, `renderQueue = 2990`), 0 Collider, +1 Draw Call** chỉ khi `Game.phase == Game.Phase.Plan && sim.keepCount > 0` (**+0 DC** lúc nổ/sập/Home); mép ngoài `+0.95 m` không chạm toà mục tiêu (kiểm đủ `L15/L19/L20/L26/L28` và màn 2 nhà xanh `L33`).
   - **Khiên tròn trắng-xanh `28×28 pt` trên nóc (`Hud.cs`):** giữ suốt `Phase.Plan` (sau khi `keepIntroT = 1.5 s` đã hết) trong `Hud.LateUpdate()`, ẩn ngay lập tức khi `BLAST`/nổ/sập/booster/Home, giữ nguyên pill cam `"N%"` khi nhà xanh hư hại (`pct > 0`).
   - Tôn trọng Reduce Motion (`Save.D.rm = true` → vòng sáng & khiên đứng yên tuyệt đối).
2. **`U-183(2)` — Toast lúc chơi đặt dưới nhãn `85%`, không đè thanh `%` (`Hud.cs`, `UIKit.cs`):**
   - Giữ nguyên `Hud.TopInsetCss` (không đổi khung hình 3D); thêm `Hud.ToastTopCss` đọc trực tiếp `col.anchorMax.y` + `122f` (`7 pt` dưới đáy `85%` `-115f`) và đồng bộ mỗi khung trong `UI.ToastRun`.
3. **Hồ sơ & ảnh:** `unity/.loop/reports/research-20261222-u183.md`, `11` PNG (`≤ 748 KB`) tại `unity/mac-shots/u183/`, và đã chạy mới trọn bộ `uxtour.cs` (`27/27`, `unity/mac-shots/uxtour/17-net.jpg`, `18-ball.jpg`).

## Gemini đã kiểm
- Compile sạch, `0` lỗi Console, `0` `.meta` mới, `saveSame = True`, đã thoát Play Mode.
- `Plan` (`> 2.3 s`, `keepIntroT = 0`): `L15, L19, L20, L26, L28, L33` đều `haloVis = True`, `shields = 1` (`L33 = 2`), khung hình `6/6 PASS`, không che TNT.
- `Boom`/`Settle`/`Home`: `L20`/`L26` `haloVis = False`, `shields = 0`; `L15` OOPS (`11.1%`) hiện đúng pill cam `11%` (`dmgPills = 1`, `haloVis = False`); `L20` `Save.D.rm = true` tĩnh tuyệt đối (`dA = 0, dY = 0`); `GoHome` `haloVis = False`.
- Toast: `L20` `"Safety Net off"` & `L26` `"Protected! Hands off."` cách đáy `85%` **`+15.8 px`** (`ovMeter = False`, `ov85 = False`); `uxtour/18-ball.jpg` (`1320×2868`, safe area `62 pt`) sạch hoàn toàn dưới `85%`.
- Hồi quy L1–L5 P+B: `5/5 WIN Đ1` (`99.1 / 98.9 / 100.0 / 95.7 / 99.4 %`).

## Claude cần test (`TESTER.md` mục 3: art/UI — đi qua 1 lần, không cần chạy lại 10 lượt/level)
1. Compile sạch & `0` lỗi Console.
2. Vào `L15`, `L20`, `L26` (và/hoặc `L28`), chờ `> 2 s` ở pha `Plan` đặt vài quả TNT: xác nhận vòng sáng xanh dưới chân + khiên nhỏ trên nóc vẫn hiện rõ sau `1.5 s`, không che TNT, và ẩn ngay lập tức khi bấm `BLAST` (lúc nổ/sập).
3. Ở `L20`, bật rồi tắt Safety Net để hiện toast `"Safety Net off"` (và/hoặc chạm nhà xanh hiện `"Protected! Hands off."`): xác nhận toast nằm gọn dưới nhãn `85%`, không đè thanh `%` (kiểm thêm `mac-shots/uxtour/18-ball.jpg`).
4. Kiểm nhanh khung hình Plan `L20`/`L26` vẫn `PASS` và FPS lúc sập không tụt.
