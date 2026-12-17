# notes-gemini — chuẩn bị ngoài lượt (`wt-gemini`), 2026-12-17 15:25

## Trạng thái đồng bộ
- Đã gộp mốc ổn định `e5304de` (`cg-pre-20261217-150316-24261-10044`, trước commit `U-17` đang chờ Claude chấm) vào `wt-gemini` (fast-forward sạch). Không gộp `2d2196b` (`loop: test a892950 FAIL (đang chấm)`) để tránh kéo commit test dở dang.
- Mọi hunk sửa của `U-16` trong `Hud.cs`, `Screens.cs`, `Overlays.cs` đều **tách hẳn** với các hunk của `U-17` (`a892950`) để `relay.sh` gộp vào `ws-unity` không xung đột.

## Đã chuẩn bị xong trong `wt-gemini` cho `U-16` (M3 — Pause, Win deco, Hard/Boss UI)
1. **6 sprite V3 SDF mới trong `unity/CityBlastU/Assets/Resources/UI/`** *(chưa có `.meta` — Unity sinh tự động qua `CityBlastAssetPipeline` khi `refresh_unity`)*:
   - `ui-pill-hud-hard.png` (`240×84`, `#A86BF0 → #7A2BC4`, viền `#2A0B4D`)
   - `ui-pill-hud-boss.png` (`240×84`, `#FFD25A → #FB8C18`, viền `#7A3200`)
   - `ui-node-hard.png` (`168×168`), `ui-node-hard-cur.png` (`196×196`, vòng vàng + hào quang)
   - `ui-node-boss.png` (`168×168`), `ui-node-boss-cur.png` (`196×196`, vòng vàng + hào quang)
2. **Editor pipeline (`Assets/Editor/`)**:
   - `V3ChromeGenerator.cs`: bổ sung 6 dòng `Save(...)` tương ứng để tái sinh đồng bộ từ menu.
   - `CityBlastAssetPipeline.cs`: đăng ký `ui-pill-hud-hard` và `ui-pill-hud-boss` vào nhóm 9-slice capsule (`cap, 0, cap, 0`).
3. **Code phần nhìn (`Assets/Scripts/`, đúng phạm vi `LOOP-CG §2b`)**:
   - `Overlays.cs`:
     - `Cleared`: neo `celebrationDeco` vào `card.transform` (`LayoutElement.ignoreLayout = true`, `anchor (0.5, 1)`, `pos (0, 60)`) thay vì `col` `0.84` → bám sát ruy-băng trên mọi tỷ lệ màn hình (19.5:9, 9:16, 4:3) và pop-in cùng thẻ.
     - `Pause`: đồng bộ hoàn toàn với `Settings` — ribbon `222×66` (`pos (0, 4)`), thêm nút đóng `closeX` đỏ góc trên phải (`onResume?.Invoke()`), truyền đủ icon (`ui-ic-white-sound/music/motion`) cho các hàng toggle, cân optical lift nhãn `RESUME`.
   - `Screens.cs`:
     - `BuildHome`: cập nhật `CartoonOutline.outlineColor` của `playLevelTxt` theo `isBoss ? C.BossOl : isHard ? C.HardOl : #135E24` + gọi `SetVerticesDirty()` & `UI.FitSlice(playImg)`; đồng bộ màu chữ `playTabTxt` (`C.BossOl` / `C.HardOl`).
     - `ShowMap`: dùng `ui-node-hard`/`ui-node-hard-cur`/`ui-node-boss`/`ui-node-boss-cur`, màu viền số theo Hard/Boss, nhãn `HARD · <tên>` / `BOSS · <tên>` trên pill tím/cam (hoặc pill gọn `HARD`/`BOSS` dưới node đang khoá), và đồng bộ nút CTA đáy Map theo Hard/Boss của màn kế tiếp.
   - `Hud.cs`:
     - `Build`: thêm `levelVignette` full-screen dưới `vignette` cho màn Hard (`#7A2BC4`, alpha `0.28`) và Boss (`#FB8C18`, alpha `0.26`), giữ nguyên ánh sáng 3D (STYLE-GUIDE §7 / P-3) và giữ nguyên `vignette` TIMBER slow-mo chồng lên trên.
     - `lvTagBg` / `lvTag`: đổi sang `ui-pill-hud-hard` (`"HARD · LV N"`, viền `#2A0B4D`) cho L8/18/28/35 và `ui-pill-hud-boss` (`"BOSS · LV N"`, viền `#7A3200`) cho L30 (`width = 128`, `bestFit 10..13`).

## Việc cần làm ở lượt `GO ROLE=build` tiếp theo (trong Unity MCP)
1. Kiểm `DAILY.md` / `STATE.md`: nếu `U-17` vừa PASS và `relay.sh` đã gộp `wt-gemini` (`MERGED > 0`), chạy ngay `refresh_unity` → kiểm 6 file `.meta` mới của 6 PNG trong `Assets/Resources/UI/` (`spriteMode=Single`, `spriteBorder` capsule cho `ui-pill-hud-hard/boss`) và commit các `.meta` này!
2. Kiểm Console (`read_console`): 0 compile error, 0 cảnh báo mới, 0 cảnh báo thiếu sprite.
3. Vào Play mode (`1080×1920`), chụp ảnh (540×960 PNG ≤ 1 MB) vào `unity/mac-shots/u16/` và kiểm hình từng mục:
   - `pause.png` & `settings.png`: kiểm icon 3 hàng toggle, nút `X` (bấm thử `X` → đóng Pause & tiếp tục game), không chạm đuôi ribbon.
   - `home-L8.png` (save `level=7`) & `home-L30.png` (save `level=29`): kiểm nút `btn-hard` với viền chữ `#2A0B4D` + tab `HARD`, nút `btn-boss` với viền `#7A3200` + tab `BOSS`.
   - `hud-L8.png` & `hud-L30.png`: kiểm LV pill tím `HARD · LV 8` + vignette tím nhẹ (28%), LV pill cam `BOSS · LV 30` + vignette cam nhẹ (26%), kiểm không đè `pause`/`coinPill`.
   - `map-L8.png` (`level=7` hoặc `10`) & `map-L30.png` (`level=29`): kiểm node Hard tím (L8, L28) & Boss cam (L30), nhãn `HARD · ...`/`BOSS · ...`, không đè `ic-lock`/`doneCk`/CTA.
   - `win-deco.png`: kiểm `celebrationDeco` bám sát ruy-băng trên thẻ thắng.
4. Khôi phục `Save.D` về nguyên trạng, thoát Play mode, cập nhật `QUEUE.md` (`U-16` → `awaiting test`) & `handoff.md`, commit `.meta` + ảnh + docs, chạy `bash unity/.loop/relay.sh gemini-done`.
