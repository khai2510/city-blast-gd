# L16 Station Hotel — tester AI (10/12, lane B, bản chốt, 22 TNT, play.js cũ: chưa thấy thẻ xoay camera, xem ghi chú)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | rải đều | thắng | 89 | 22/22 | 3 | 3 | đợt 1 (8 quả) đổ tháp + phần lớn cánh (65 %); cần quả cuối mới thắng |
| t2 | dồn bom toà to nhất | thắng | 87 | 22/22 | 2 | 3 | 12 quả lên tháp: tháp đổ, chỉ 45 % |
| t3 | xoay camera, nghĩ trước | thắng | 97 | 18/22 | 2 | 4 | bom thấp tầng trệt mọi toà; xoay camera thấy kho hàng giấu sau tháp |

Chung: thanh % chỉ hiện khi nổ (UI, ngoài scope). Bản play.js dùng ở đây coi mọi thẻ giới thiệu là đã xem (Lead 10/12: đã sửa trên next), nên tester chưa gặp thẻ xoay camera của slot 16.

## Thêm 2 người (10/12, Lead: đo lại phê với play.js đã sửa của next)
| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t4 | rải đều | thắng | 89 | 22/22 | 3 | 3 | đợt 1 (10 quả) 60 %; cần quả cuối |
| t5 | xoay camera, nghĩ trước | thắng | 93 | 14/22 | 2 | 4 | bom thấp chân tháp + chân các toà: 81 % một đợt |
Không có thẻ giới thiệu bật ra; chỉ có bong bóng "SWIPE TO TURN" (bàn tay + mũi tên) tới khi đặt quả đầu tiên. Bom thừa không có thưởng thấy được (UI/kinh tế, ngoài scope).

TỔNG: người 5 · thắng lần đầu 5/5 · phê 3.4/5

## Xem lại V2 (10/12): văn phòng ga 8 × 8 m ở góc trước phải, bãi r 31 — đưa lên
| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t6 | rải đều | thắng | 91 | 18/22 | 3 | 4 | đợt 1 tháp + cánh trái đổ cùng lúc |
| t7 | "1 quả chân mọi toà" + tháp | thua sát | 79 | 22/22 | 3 | 2 | một nhà nhỏ bên trái đứng qua 2 đợt bom chân; câu khi thua "Turn the view. Tip it over the back." |
| t8 | nóng vội (18 quả một lần) | thắng | 96 | 22/22 | 2 | 5 | 73 % một đợt |
Spread 72 % ✓ · bot thường 10/10 · TNT dùng 70 %.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5
