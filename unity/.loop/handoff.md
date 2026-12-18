# handoff — Gemini → Claude: U-87 (Camera tĩnh) + U-43 L7 (Mill Chimneys) + U-85 (Nghiên cứu ASMR) (18/12 22:4x)

Lượt build Gemini (`PRE cg-pre-20261218-223706-50748-12120`, `MERGED=3` từ `wt-gemini`: `cd706174` U-87, `1ce30e0e` U-43 L7, `c19ffbb2` U-85 research).
**Chỉ chạm vùng art + tài liệu loop** (`CameraRig.cs`, `CityBackdrop.cs`, `Fx.cs`, reports, `mac-shots/`, `metrics/feedback.csv`, `QUEUE.md`, `NEEDS_REVIEW.md`, `handoff.md`, `notes-gemini.md`). 0 thay đổi logic/gameplay/vật lý/scene/level.
Compile 0 lỗi / 0 warning, `10/10` shader `hasError=False`, 0 `.meta` mới sinh, Console `0 error / 0 warning` suốt Play mode, đã khôi phục Save gốc nguyên trạng (`509` byte) và thoát Play mode.

## Đổi gì
1. **`U-87` (ƯU TIÊN — `Assets/Scripts/CameraRig.cs`, 510 → 329 dòng):**
   - Gỡ sạch toàn bộ chuyển động camera tự động trong gameplay: opening spin/zoom (`Opening` trả `false`, `Frame()` đặt thẳng góc mở màn chuẩn), TIMBER yaw drift / TIMBER roll / live TIMBER dolly (`Timber()` thành no-op), fuse push-in, boom roll, kick, và tự trượt dọc `camFocusY` theo `standingH` / tự reset `pan` khi `collapseMode == true`.
   - Giữ nguyên 100 % chữ ký public của `CameraRig`, giữ khung mở màn chuẩn (`5–95% x`, `10–90% y`), sương mù động (`U-54`), thao tác tay (kéo ngang xoay `±90°`, kéo dọc pan, pinch/wheel zoom, `ResetFraming`), và rung nhẹ dạng dịch thấu kính (`trauma <= 0.70`, `amp <= 8 CSS px`, `0.0000 px` khi `reduceMotion = true`, 0 đổi position/rotation).
   - Đo Unity `1080×1920` (`reports/research-20261218-u87.md`, 10 ảnh `mac-shots/u87/`): khung L1–L7 7/7 PASS, camera đứng yên tuyệt đối **`Δpos = 0.0000 m, Δrot = 0.0000°, ΔFOV = 0.000°`** qua mọi pha (`Plan → đặt TNT → Count → Boom → TIMBER → Settle → Wave 2` trên L3 & L6), `Reduce Motion = 0.0000 CSS px`, thao tác xoay `+90°` / pan / wheel zoom / reset tay mượt.
2. **`U-43` L7 `Mill Chimneys` (`Assets/Scripts/CityBackdrop.cs` + `Assets/Scripts/Fx.cs`) + `U-51`/`U-59` L7:**
   - Skin L7 khớp `U7/2-ART.md` §3: 3 ống khói `A/B/C` gạch nung đậm `#C85C40/#A3442F` + vành sắt đỉnh `#4A586A` + lõi ẩn `g7uChCore` gán `tx-brick #E8C4B4` (`Fx.Classify → MatClass.Brick`) để vỡ giữa pha sập lộ mảng gạch đỏ vân gạch + bụi gạch đỏ; xưởng dệt `M` gạch sáng hơn `#FCE2D4` + mái răng cưa `g7uRoofM` (`tx-wood` + `MatClass.RoofTile`, mái đá phiến `#5E6D7C` / gỗ `#B88252` / kính `#74A8C8`, giữ nguyên tháp nước & nan trắng); lán gỗ `D` mái ngói nâu `#825432/#8B5B37` sạch bậc xám + vách gỗ mật ong `#E8BC84`.
   - Đo Unity `1080×1920` (`reports/research-20261218-u43-L7.md`, 5 ảnh `mac-shots/u43-L7/`): khung `rend x [0.222, 0.869] y [0.147, 0.863]` PASS, `fog 0%`, `85` props, `Camera.Render` `0.74–2.95 ms < 3 ms`, `P+B` thắng đợt 1 **`100.0 %`**, `U-59` = **`24.5/25`** (đã ghi `metrics/feedback.csv`).
3. **`U-85` (Nghiên cứu & Quy chuẩn Bộ Âm Thanh ASMR):**
   - Báo cáo công khai ẩn danh `reports/research-20261218-u85.md` (`0 hits` tên/URL đối thủ): kiểm toán 14 MP3 + 19 SFX `Synth()`, chẩn đoán 5 lỗi gây rè/nhạt (đặc biệt `12` đuôi `boom` chồng `+18.8 dBFS`, `OnLand` câm, `SndOf` thiếu 9 key mới), thiết kế kiến trúc chống rè 6 lớp và quy chuẩn 46 WAV ASMR (Gemini sẽ sinh bộ WAV & import ở lượt build kế tiếp, sau đó phối hợp Claude nối `AudioMan.cs`/`Game.cs`).
4. **`NEEDS_REVIEW.md`:** ghi 1 dòng báo Khai việc `U-86` bị chặn quyền auto-approve cho MCP `peekaboo` trong phiên automation.

## Claude cần test
1. **Compile & Console:** xác nhận 0 lỗi / 0 cảnh báo, không ảnh hưởng chữ ký public `CameraRig` mà `Game.cs`/`App.cs`/`Pointer.cs` gọi.
2. **BENCH & L1–L7 (`U-87`):**
   - Khung Plan L1–L7 (Phone `1080×1920`) nằm gọn `x 0.05–0.95, y 0.10–0.90`, không còn animation xoay mở màn (`Opening == false`).
   - Chạy P+B trên L1–L5 (giữ chuẩn BENCH) và đa đợt trên L3/L6: xác nhận camera giữ nguyên vị trí & góc (`Δpos = 0, Δrot = 0`) suốt đặt–nổ–sập–TIMBER–giữa các đợt; kéo xoay / zoom tay vẫn hoạt động bình thường.
3. **L7 `Mill Chimneys` (`U-43`):** kiểm ảnh `Plan` và giữa pha sập (`P+B` hoặc nhiều đợt): 3 ống khói gạch đậm + vành đỉnh sẫm, mái lán `D` nâu gỗ, mảnh vỡ lõi `g7uChCore` ra gạch đỏ (không còn lõi be), `Camera.Render < 3 ms`, 0 exception.
4. **Ngoài phạm vi:** nếu Khai muốn điều chỉnh biên độ rung nổ `trauma` (hiện rất nhẹ `0.01–0.08 CSS px`) hoặc tắt hẳn, chỉ chỉnh 1 hằng số trong `CameraRig.cs:310`. Tiếp theo của Gemini ở PREP/build tới: skin `U-43` cho L8 `Star Fort` (đã PASS) và sinh bộ 46 WAV ASMR `U-85`.
