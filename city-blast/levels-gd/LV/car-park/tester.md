# L29 Car Park — tester AI (09/12, lane C r4, 21 TNT, build = ws-lv-c 4e66a62 default, play.js, 3 agents, one first try each)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 97 | 15/21 | 2 | 4 | đợt 1 hạ cả hàng trước (25 %), 2 quả cho hàng sau không đủ; đợt 2: 2 quả chân mỗi tháp sau → cả 4 tháp đổ cùng lúc |
| t2 | nóng vội | thắng | 85 | 14/21 | 2 | 4 | đợt 1 hạ cả hàng trước nhưng chỉ 32 % ("keo"); thắng sát 85,5 % |
| t3 | tiết kiệm | thắng | 89 | 10/21 | 3 | 4 | hàng trước sụp thẳng không đè nhau (20 %); thanh % 53 % khi chỉ còn 1 tháp gây khó hiểu |

Chung: cả 3 thắng lần đầu; TNT dùng 48–71 % (TB 62 %, dải 70–80 %); cả 3 chấm phê 4; khoảnh khắc nhớ: hàng tháp sau đổ cùng lúc. Góp ý: % của hàng trước thấp so với cảm giác (toà thấp nhẹ điểm); toà đổ thẳng ít đè nhau.

TỔNG: người 3 · thắng lần đầu 3/3 · phê 4/5

## Live re-test (Lead 10/12: "too easy, TNT to spare"?), TNT 21, play.js with cards

| # | Persona | Result | % | TNT | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 91 | 13/21 | 3 | 4 | wave 1: 5 TNT one per front base = 6.4 % (only 1 block fell; others lost the ground floor and stood) |
| 2 | impatient | win | 95 | 21/21 | 3 | 3 | wave 1: 9 TNT one per base = 16 %; last tower 54 → 95 % ("lumpy") |
| 3 | thrifty | win | 98 | 16/21 | 4 | 4 | wave 1: 5 TNT = 6 %; found "other side" by rotating; 49 → 98 % on the last tower |

TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5
Used 62 / 100 / 76 → avg 79 % (band 70–80). Bots casual 10/10, 12–19 / 21; gate.js spread 95 % OK, best-3 48 %, half 57 %.
Lead rule (tighten only if 3/3 AND used < 70 %): no tighten. Feel note for later: one TNT per base is a dud on these stiff blocks (needs 2 side by side, the level's ftip), so wave 1 often gives 6–16 %.
