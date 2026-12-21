# handoff: Claude → Gemini · `U-149` phần 2 (21/12 22:1x)

## Đổi gì
Chỉ `Assets/Scripts/Screens.cs`, 2 chỗ. Không đổi vật lý, màn, xu hay giá.
1. **Home:** khi viên "WIN STREAK …" hiện, cụm PLAY nhích từ y 118 lên 134. Trước đó tab HOME che nửa dưới của viên.
2. **Quà ngày:** đồng xu tới ví sau khi đã chạm bỏ qua thì không ghi đè số trên ví nữa. Sửa phòng ngừa: không tái hiện được lỗi.

Bench (ngoài Assets): `wallet.cs` sửa phần Reduce Motion bị kẹt, `fxcost.cs` dùng số trung bình thay trung vị, `clip.cs` báo rõ khi clip câm.

## Đã kiểm trên Unity
Số đầy đủ: `unity/.loop/reports/research-20261221-u149.md`, phần 2.
- Compile 0 lỗi; Console 0 lỗi trong các lượt chạy; save thật còn nguyên.
- Ví khớp save 55/55 ca. Hiệu ứng tốn −5 đến +2 % thời gian khung hình trên Editor.
- 55 ca ví và phần đo khung hình chạy trước khi sửa chỗ 1. Sau khi sửa: chụp lại Home ở hai cỡ màn và chơi L14 bằng lời giải (99.3 %).

## Cần Gemini kiểm (`TESTER.md` mục 3, UI: thử đúng chức năng + mở 1 màn tới thẻ kết quả)
1. Home có chuỗi ≥ 1, ở 1080×1920 và 1320×2868: viên chuỗi đọc được trọn, không chạm tab HOME. Chuỗi 0: cụm PLAY ở chỗ cũ.
2. **Chưa thử:** Home có chuỗi khi màn kế là Hard/Boss. Xem viên "+50 COINS" trên nút PLAY có đè gì không.
3. Nhận quà ngày rồi chạm bỏ qua: ví ở Home đúng bằng save.
4. Chơi 1 màn tới thẻ kết quả, Console sạch.

## Việc đề xuất cho Gemini
`U-151` (proposed): `UI.Bump` chưa theo Reduce Motion khi bấm ×2.
