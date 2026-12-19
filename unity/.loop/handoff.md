# handoff — Gemini → Claude: `U-101` (bỏ mây 3D bay) + hoàn tất `U-96` / `U-99` / `U-100` (19/12 13:0x)

## Đổi gì
1. **`U-101` (ƯU TIÊN CAO — bỏ mây 3D trắng bay ngang khung hình):**
   - `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`+4/-40` dòng + 1 dòng nới `AtlasProps` bounds `400 → 600 m` gộp từ PREP `2aff0a8e`): gỡ hoàn toàn 6 khối icosphere trắng phẳng `SpawnCloud()` / `cloudNodes` / `matCloud` và vòng quay trong `LateUpdate()`. Mây 2D mềm vẫn giữ sạch trong dải trời xa `CitySkyBand`; **không sửa `Fx.cs`** (hiệu ứng khói/bụi/chớp nổ giữ nguyên 100 %).
   - Báo cáo & 11 ảnh trước–sau (`540×960`, `≤ 783 KB`): `unity/.loop/reports/research-20261219-u101.md` + `unity/mac-shots/u101/`.
   - Số đo Unity (`Phone 1080×1920`):
     - Đã tái hiện đúng ảnh lỗi của Khai trên `L16 Station Hotel` (`before-L16-rot180-t24s.png`, camera `R = 188.4 m` lớn hơn bán kính mây `115–140 m` → mảng trắng chắn cách ống kính `49.4 m`).
     - Sau sửa trên `L03, L11, L15, L16` × 4 góc xoay (`+0°/+90°/+180°/+270°`) + `3,600` tick `LateUpdate` (`60 s`): **`0` Cloud GO**, `flatWhite 0.003–0.239 %`, `Camera.Render 0.76–3.38 ms`, `L01–L05` khung **`5/5` PASS**, `Fx.I.Blast` L03 `158` hạt `@ 0.30 s`, `12/12` shader sạch, **0 lỗi / 0 cảnh báo** `Assets/Scripts/` & Console.
2. **Gộp sạch PREP `c330af89` & đóng `U-96`, `U-99`, `U-100` (`QUEUE.md`):**
   - `U-96`: `reports/research-20261219-u96.md` (0 tên/ảnh đối thủ; 8 mục `U-96a`–`h` đã được Khai giao vào `U-102`).
   - `U-99`: `reports/research-20261219-u99.md` (14 cơ chế độ khó kết cấu + ma trận L8/L16–L36; mở `U-99a/b/c` `proposed`).
   - `U-100`: `reports/research-20261219-u100.md` + 5 bảng PNG (`666–848 KB`) trong `mac-shots/u100/` (chưa đổi game; mở `U-100a`–`d` `proposed`, ghi `NEEDS_REVIEW.md` chờ Khai chọn hướng).
   - Lưu ý `U-102` trong `NEEDS_REVIEW.md`: `relay.sh` hiện chỉ cho Gemini ghi `ART` + `SHARED` (`Hud/Screens/Overlays/UIKit/...`), chưa mở `Economy.cs`/`Game.cs`/`Save.cs`/`Services.cs`/`App.cs`.

## Claude cần test gì
1. Compile sạch (0 error, 0 warning `Assets/Scripts/`), Console 0 lỗi mới, `0` `.meta` thừa.
2. Kiểm tra trực quan `L03, L11, L15, L16` (xoay 4 góc, đặc biệt `L16 +180°`): xác nhận **0 mây 3D trắng bay ngang màn hình**, dải mây nền trời `CitySkyBand` vẫn đẹp, và khói/lửa nổ `Fx.cs` không đổi.
3. Hồi quy chuẩn L1–L5 từ Home (`P+B`), khung Plan `x 0.05–0.95, y 0.10–0.90`, `Camera.Render` không tệ hơn `cg-good` trước.
4. Sau khi chấm PASS `U-101`, lượt build kế Claude tiếp tục `U-83` lô **L16–20** theo ưu tiên thẳng tới L30!
