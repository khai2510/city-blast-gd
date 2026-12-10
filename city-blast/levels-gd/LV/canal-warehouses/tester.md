# L13 Canal Warehouses — tester AI (09/12, lane B, vòng 1 chốt, 22 TNT, play.js trên build ws-lv-b)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 93 | 21/22 | 3 | 4 | rải mỗi toà 1–2 quả; tháp mòn dần thành khung rỗng, đợt 3 mới đổ |
| t2 | nóng vội (đặt nhiều một lúc) | **thua** | 41 | 22/22 | 3 | 2 | rải 12 quả mọi toà; khung kho còn đứng; tháp không đổ (3 quả rải quanh chân, không cùng một mặt); chỉ hiểu mẹo sau câu khi thua |
| t3 | cẩn thận (ngắm chân) | thắng | 97 | 16/22 | 2 | 4 | đợt 1 phá 4 toà ngoài (28 %); đợt 2 tháp + kho giữa đổ cùng lúc 28 → 97 % |

Chung:
- Không ai tự nhìn ra "thả tháp xuống kênh" trước khi thua; t3 đổ tháp bằng 3 quả chân trước và quét kho giữa (đúng bài học, không chủ đích).
- Đợt đầu thấy yếu: 4 kho nhỏ đổ nhưng chỉ 26–28 % (tháp chiếm phần lớn điểm).
- Bom đã đặt (chấm đỏ nhỏ) khó thấy trên tường gạch (UI, ngoài scope làn).
- t2: đặt quả cuối tự nổ không cần bấm BLAST (UI/flow, ngoài scope làn).

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.3/5

## Thử lại với TNT 23 (10/12, ?wip=1, play.js đã sửa) — không đưa lên
| t4 rải giữa/cao | thua 78 % | 23/23 | phê 3 |
| t5 "1 quả chân mọi toà" + tháp | thắng 94 % | 16/23 | phê 5 |
| t6 nóng vội 23 quả một lần | thua 71 % | 23/23 | phê 3 |
