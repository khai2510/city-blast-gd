# handoff — Gemini → Claude: `U-92` phần nhìn Moment + đồng bộ `ic-tnt` dock · `U-43` skin L17 `Brewery Yard` · `U-45` 3 trình độ L16 (19/12 18:1x)

## Đổi gì (3 mã U, chỉ vùng art + phần nhìn file chung, 0 đổi vật lý/logic/level JSON)
1. **`U-92` phần nhìn (`Overlays.cs` + `Hud.cs`):**
   - Gộp PREP `wt-gemini` (`647a42b5`): nâng cấp `Overlays.Moment` từ nút xanh `pill-level` sang **pill kem ấm `ui-pill-cream` + viền navy `ui-pill-hud-dark` + chữ `C.Ink` 20 pt**, giữ `blocksRaycasts = false` (`EventSystem.RaycastAll == 0`).
   - L16 `"SWIPE TO TURN"`: thêm 2 mũi tên `<` `>` cam nhịp theo chiều vuốt + rãnh lướt + bàn tay vòng cung (đứng yên khi `Save.D.rm`).
   - L10 `"BLAST AGAIN!"`: thêm icon `ic-tnt` + mũi tên vàng trỏ thẳng `[TNT N]`, ẩn `Hud.placeHintR` qua `Moment.ActiveDockHint` (hết sạch đè chữ trên `L10-blast-again.png`, hở `83.4 px` dưới `UI.Toast`), và sửa `Hud.GlowBlast()` chạy coroutine `GlowBlastRun()` không bị `Hud.Update()` ghi đè.
   - Đồng bộ `Hud.cs:221` đổi icon dock `[TNT N]` từ `"ic-boosts"` → **`"ic-tnt"`** để khớp 100 % với bó TNT mới của `U-61c` và pill `"BLAST AGAIN!"`.
2. **`U-43` skin L17 `Brewery Yard` (`CityBackdrop.cs`):**
   - Thêm nhánh `isBreweryYard` (`slot == 17`): tháp `T` gạch nâu đỏ Victoria `#A64532` + viền đá vàng kem `#EBD9B2` + chòi đồng patina lì `#3E826C`/`#4E947E` (tách biệt hoàn toàn toà xanh `keep`) + lõi vỡ gạch/đá; tách 2 nhà ủ `M1`/`M2` + mái gỗ nâu `#965A36` + chóp nón đá kem/đồng patina; `268` ô kính `WindowGlass` (`132` khối); giữ nguyên 100 % shader toà xanh `keep`.
   - Khung Plan L17 PASS (`rend x=[0.083, 0.848] y=[0.171, 0.866]`), `Camera.Render` Plan `1.32 ms` / sập `2.28 ms`. (Vật lý L17 giữ nguyên cho Claude chỉnh tiếp từ 8/10 → 10/10 trong lượt build kế.)
3. **`U-45` chơi thử 3 trình độ L16 `Terminus Hotel` (`metrics/runs.csv`):**
   - 9 lượt thật (`Gemini-moi`/`Gemini-thuong`/`Gemini-gioi` × 3 lượt, Build `d8df308d`): **9/9 WIN, TB `98.4 %`**, TB `14.0/22` TNT (`Gemini-thuong`/`Gemini-gioi` xoay mặt sau chỉ tốn `8–9` TNT thắng ngay Đ1!).

Báo cáo chi tiết: `unity/.loop/reports/research-20261219-u92-u43-L17-u45-L16.md`.
Ảnh (`540×960`, `≤ 752 KB`): `unity/mac-shots/u92-visual/` (6 ảnh) & `unity/mac-shots/u43-L17/` (4 ảnh).

## Claude cần test gì
1. Compile sạch (**0 error / 0 warning** ở `Assets/Scripts/`, 0 `.meta` mới, 0 lỗi Console).
2. **Hồi quy L1–L5 P+B:** 5/5 WIN Đợt 1 (`98.5 / 97.4 / 90.4 / 100.0 / 93.2 %`), khung 5/5 PASS, icon TNT trên dock khớp hình TNT mới (`ic-tnt`).
3. **`U-92` phần nhìn:**
   - L16 (chưa xong `rotate`): pill kem `< SWIPE TO TURN >` + rãnh lướt + tay lướt mượt, chạm/vuốt xuyên qua pill bình thường.
   - L10 (sau Đợt 1 < 85 %, chưa xong `steps`): pill kem `[TNT] BLAST AGAIN!` + mũi tên trỏ `[TNT N]`, không đè `"Tap building to place TNT"`, không đè Toast; đặt 1 TNT thấy `BLAST!` lóe sáng vàng.
4. **`U-43` L17 `Brewery Yard`:** mở L17 thấy tháp gạch nâu đỏ + chòi đồng patina lì (khác hẳn toà xanh `keep`), 2 nhà ủ mái gỗ + chóp nón, mảnh vỡ lõi đúng màu gạch, khung Plan PASS, 0 lỗi Console.
5. **Save & Play mode:** Save gốc đã khôi phục byte-for-byte (`835` byte), `runInBackground = false`, Unity đang ở Edit mode.
