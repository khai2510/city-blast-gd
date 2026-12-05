# City Blast! — tóm tắt đề xuất UX/UI (xếp hạng)

Ưu tiên P1/P2/P3 · công sức S/M/L · ảnh = before/after trong thư mục `ux/`.

| # | Đề xuất (nói gọn) | Màn | Ưu tiên | Công sức | Ảnh |
|---|---|---|---|---|---|
| 1 | Nút tạm dừng trong trận dùng icon **II**, không dùng bánh răng (bánh răng = Cài đặt) | HUD | P1 | S | 01 |
| 2 | Thanh tab cố định 3 ô **Nâng cấp \| Home \| Bản đồ**, bỏ nút MAP nổi, tab không đổi tên khi chuyển màn | Home, Map | P1 | M | 02 |
| 3 | Màn Nâng cấp là một tab: giữ thanh tab, bỏ nút X, PLAY gọn lại | Upgrades | P1 | M | 05 |
| 4 | Thẻ thua nói rõ kết quả ("6% đổ · cần 85%"), ghi số level, gợi ý trong ô TIP với câu cụ thể, thêm "Back to Home" | Lose | P1 | S (copy: M) | 04 |
| 5 | Chọn booster: ghi tên từng ô, ô chưa có booster không bị mờ mà hiện giá, 1 dòng mô tả | Picker | P1 | S | 03 |
| 6 | Hướng dẫn L1: bong bóng nói chạm vào đâu và để làm gì, có đuôi chỉ tay; ẩn booster khi đang dạy; hiện mục tiêu | Tutorial | P1 | S | 08 |
| 7 | Hiện mục tiêu (GOAL 85%) ngay khi đang đặt TNT — cần Owner xác nhận vì đang ẩn có chủ ý | HUD | P1 | S | 01 |
| 8 | Tạm dừng: RESUME lên đầu, âm thanh gom thành 1 hàng nút tròn → thẻ thấp, không che BLAST (sửa luôn lỗi SE) | Pause | P2 | S | 07 |
| 9 | Khoảnh khắc thắng: băng rôn "LEVEL 3 CLEAR!" + số xu to + "Next: Level 4" trong 2 giây chờ (vẫn tự về Home) | Win | P2 | M | 09 |
| 10 | Bản đồ: header có nền đặc, chip cố định "Downtown 9/10" cạnh túi xu | Map | P2 | M | 06 |
| 11 | Nâng cấp: chấm cấp độ nhìn thấy được + "LV 0/8"; món chưa đủ xu ghi "Need 190 more" | Upgrades | P2 | S | 05 |
| 12 | Nhãn tên dưới các chip booster trong trận | HUD | P2 | S | 01 |
| 13 | Cài đặt: chữ ON/OFF trong công tắc, đổi "Confirm boosters" → "Ask before boosters", tách nút xoá tiến độ (chữ đỏ, vạch ngăn) | Settings | P3 | S | 10 |
| 14 | Home: bỏ một trong hai chỗ ghi "LEVEL 20" (giữ biển cần cẩu) | Home | P3 | S | — |
| 15 | Chấm đỏ tab Nâng cấp chỉ hiện khi mua được, có số | Home | P3 | S | — |
| 16 | Sao 1–3 trên node bản đồ đã qua — **new element, needs approval** | Map | P3 | L | — |

## Làm trước
1. **#1 + #7 + #12 (HUD)** — một lượt CSS nhỏ, người chơi gặp ở mọi trận.
2. **#4 Thẻ thua** và **#6 Hướng dẫn L1** — hai chỗ quyết định người mới có ở lại hay không; chủ yếu là chữ và bố cục.
3. **#5 Picker** — chỉ thêm nhãn và giá, nhưng bỏ được cảm giác "bị khoá".
4. **#2 + #3 Thanh tab 3 ô** — sửa điều hướng cho cả Home / Map / Nâng cấp cùng lúc (phần tử `#toMap` đã có sẵn, đang bị ẩn).
5. Sau đó: #8 Pause (sửa luôn lỗi che HUD trên SE), rồi #9–#11.
