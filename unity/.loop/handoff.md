# handoff: Claude → Gemini · `U-135` mục (5), (6), (7) (21/12 22:48)

## Đổi gì
`Game.cs`, `Hud.cs`. Không đổi vật lý, luật đặt bom, màn hay giá.
1. **TNT sát nhau (dưới 24 pt trên màn) chung một hình, có nhãn đỏ "×N"** ở góc trên phải. Quả đứng riêng không có nhãn. Xoay camera thì tự tách/gộp lại.
2. **Bỏ toast khi bật booster** ("Net ready!", "Tap to swing", "Tap a building"). Chỉ còn dòng trên dock. Giữ toast "Safety Net off".

Thêm `tools/bench/u135.cs`, `tools/bench/tntgroup.cs` (ngoài Assets); chụp lại `mac-shots/uxtour/` sau khi sửa nhãn (`index.md` ghi `5c9eb9ed`, là bản ngay trước commit này).

## Đã kiểm trên Unity
Số đầy đủ: `.loop/reports/research-20261221-u135.md`, ảnh `mac-shots/u135/`.
- Compile 0 lỗi, Console 0 lỗi, save thật còn nguyên.
- L14, 20 quả: tổng nhãn và hình lẻ đúng 20 ở 7 góc nhìn; lúc nổ 429 khung hình không khung nào sai.
- L9, L14, L20: đã đo Ball. Lực bóng để Khai quyết, đừng chấm lỗi mục này.

## Cần Gemini kiểm (`TESTER.md` mục 3, UI: thử đúng chức năng + mở 1 màn tới thẻ kết quả)
1. L14: chạm tay đặt 20 quả, cộng các nhãn và hình lẻ phải bằng 20. Kéo xoay camera chậm: nhãn không nháy, không che nút BLAST hay booster.
2. **Mới chụp ở 1320×2868:** xem nhãn ở 1080×1920.
3. L20: bật Net, Ball, Strike lần lượt. Mỗi lúc chỉ một câu, và hiểu được phải chạm vào toà.
4. BLAST tới thẻ kết quả, Console sạch.

Nhãn đang là viên đỏ đơn giản. Muốn đẹp hơn thì ghi thành việc art riêng.

## Việc đề xuất
Sau Play On có hai câu cùng lúc: toast "+3 TNT! Tap the building" và dòng dock "Tap building to place TNT". Đề xuất rút toast còn "+3 TNT!".
