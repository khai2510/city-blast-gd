# L14 Crescent Row — tester AI (10/12, phương án bãi rộng W2, chỉ với ?wip=1, 22 TNT, play.js đã sửa của next)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | rải đều | thua | 47 | 22/22 | 2 | 2 | đợt 1 12 quả chỉ 19 %: bom đặt cao/giữa toà, khoét lỗ nhưng không toà nào đổ |
| t2 | giỏi: 1 quả chân mọi toà + thêm tháp, 1 đợt (kiểu Lead nêu) | thắng | 95 | 21/22 | 2 | 4 | đợt 1 0 → 70 %, tháp và phần lớn dãy đổ cùng lúc; chân tháp bị nhà trước che ở góc mở, phải xoay 2 lần |
| t3 | nghĩ hướng đổ tháp | thua sát | 81 | 22/22 | 3 | 3 | tháp đổ về phía camera thay vì dọc dãy; 3 nhà sau còn đứng |

Chung: bot thắng 10/10 nhưng người thua 2/3: bot đặt bom chân, người thường đặt cao hơn. Câu khi thua chỉ hiện sau khi thua. Gợi ý "DOUBLE-TAP THE TNT!" hiện sau lần xoay đầu (UI, ngoài scope).

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3/5

Lead 10/12: chọn đưa W2 lên (mọi cổng máy đạt; 2 trận thua có lý do đọc được). Vòng tester tới: thêm 3 tester để xác nhận; nếu vẫn ≤ 1/3 thì làm một vòng dễ hơn.
