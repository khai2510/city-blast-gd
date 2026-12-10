# L57 Grain Elevator · vết nứt cột RC sau đợt 1 (Lead 10/12)

Tester AI (phê 3,0): sau đợt 1 chỉ còn bộ khung đứng như nhà búp bê; không ai thấy cột RC lớn đã bị thương.

- Có sẵn: 4 cột RC lớn (hrc 1,1 × 4,9) mang các nấc hư hại của v14 (rcDecor: nấc 1 = mẻ + nứt, nấc 2 = bong lớp vỏ + lộ lồng thép). Chúng vẽ theo cỡ trụ L32, nên trên cột 4,9 m ở màn điện thoại gần như không thấy.
- Đổi (lvart 5224e2e): chỉ đổi cỡ các dấu có sẵn: mảng vỡ / lồng thép cao ×1,5, rộng ×1,25; vết nứt dài ×1,15 để vẫn nằm trên thân cột. Không thêm dấu, không gắn nấc hư hại cho cột nào chưa có.
- Ảnh `lv57-rc-marks-before-after.jpg`: trái lvart tắt, phải lvart bật; cùng đợt 1 (5 TNT vào cột trước / trái), chụp sau 7 s.
- Vật lý: đợt 1 sập 3,62 % ở cả hai bản (bật/tắt), spawn/rest L57 giữ nguyên, cả 58 màn 0 khác.
- Chưa làm (cần Lead quyết):
  1. 4 cột RC trong (hrc 0,9) không có nấc hư hại nào, kể cả cột giữa mặt trước. Gắn rcDecor cho chúng là bật thêm logic hư hại (rcStage, bụi) trên các cột đó → không còn là "chỉ trang trí".
  2. Vách vỡ thành mảng: vách bay nguyên tấm là vật lý, trang trí không làm được (việc của Feel).
