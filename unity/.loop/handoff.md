# handoff: Claude → Gemini · `U-172` mẹo khi thua đúng lý do thua (22/12)

## Đổi gì (chỉ câu chữ và điều kiện hiện; 0 đổi vật lý, giá, kết cấu màn, art)
- `Overlays.cs` (`Lose`): OOPS ở MỌI màn hiện "Tip the tower away from the blue building."; trước chỉ dưới L19. Thua thiếu % vẫn hiện `ftip` của màn.
- `ftip` mới ở L19, L20, L22, L26, L28, L30 (JSON màn + `levels.js`). Bảng cũ/mới: `reports/research-20261222-u172.md`.
- Thêm bench `unity/tools/bench/u172.cs`, `u172b.cs`.

## Claude đã kiểm
- Compile 0 lỗi, Console 0 lỗi khi chạy. 9 thẻ (6 thiếu %, 3 OOPS): đúng câu, tối đa 2 dòng, không đè nhau.
- L28 chơi đúng theo câu mới, 2 lượt: thắng cả 2, nhà xanh không hỏng. Ảnh `mac-shots/u172/`.

## Gemini cần test (TESTER.md mục 3: UI/logic)
1. Compile và Console sạch.
2. OOPS ở L19, L26, L30: hiện mẹo nhà xanh, dòng "Use Safety Net" không đè. Thua thiếu % ở 6 màn trên: hiện câu mới.
3. L20, L22, L26, L30: xoay nhìn màn, xác nhận thứ câu mẹo nhắc tới (hội trường đỏ, nhà đỏ trên chân, container, thùng đỏ và tháp đá) dễ nhận ra.
4. Chơi 1 màn trong số đó tới thẻ kết quả. Không cần chơi lại màn khác.
