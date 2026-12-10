# L36 Harbour Crane — tester AI (09/12, lane C r2, 21 TNT, default build = ws-lv-c dc8745f, play.js, 3 agents, one first try each)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 97 | 16/21 | 2 | 4 | đợt 1 hạ gần hết nhưng chỉ 47 %; còn tháp gạch đỏ phía sau + gốc toà xám |
| t2 | nóng vội | **thua** | 60 | 21/21 | 3 | 3 | 13 quả vào cẩu thép và tháp gạch "gần như không nhúc nhích"; chỉ hiểu bài "Steel holds. Break what it stands on" khi đọc câu thua |
| t3 | tiết kiệm | thắng | 92 | 14/21 | 3 | 4 | cẩu chỉ đổ khi phá chân cả hai bên; đề nghị cẩu trông chắc hơn / báo sớm thép cần nhiều bom |

Chung: thắng lần đầu 2/3 (67 %, dải R 80–90 → thấp); TNT dùng khi thắng 76 % / 67 %; phê TB 3,7. Bài thép (giữ nguyên) là chỗ người chơi vấp: không thấy cái thép đứng lên trước khi đã tiêu bom.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5

## r-retest (fixed play.js, cards shown)

| # | Persona | Result | % | TNT used | Waves | Phê | Steel card / hint |
|---|---|---|---|---|---|---|---|
| 1 | general | lose | 58 | 21/21 | 3 | 2 | read card; aimed barge + pad, crane never fell |
| 2 | impatient | win | 91 | 17/21 | 3 | 4 | saw card, mostly ignored; 1 TNT on steel |
| 3 | thrifty | win | 89.7 | 16/21 | 3 | 4 | used hint ring on crane base; crane fell wave 1 |

First-try wins 2/3 (same as old run), phê 2/4/4, TNT used 54/21 = 86 % avg (wins 79 %).
Notes: wave 1 feels weak (19–41 %); tall towers need 2 TNT each but only lose a corner on 1;
back red tower hidden behind the crane; hint ring meaning unclear to tester 2.
