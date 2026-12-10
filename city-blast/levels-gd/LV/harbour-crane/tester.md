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

## r2 (WIP ?wip=1 only, Lead 10/12): D to (-20,-3) out of the crane sight line, F/G one-TNT (base weak), D/E pierTnt 3

Machine gates (check-r2.txt): all pass. Casual 10/10, used 77 %, best-3 26 %, half 43 %, layout ≠ 35/37 (33 %).
Wave 1 one TNT per building: 21 % live → 38.5 %.

| # | Persona | Result | % | TNT used | Waves | Phê | Wave 1 |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 87 | 15/21 | 2 | 4 | 44 % |
| 2 | impatient | win | 86 | 18/21 | 3 | 3 | 31 % |
| 3 | thrifty | win | 86 | 17/21 | 6 | 3 | 43 % |

Wins 3/3 (live 2/3), phê 4/3/3 (live 2/4/4). Lead merge bar (phê ≥ 4 on ≥ 2/3) NOT met → stays WIP, live 36 unchanged.
Why: D/E pierTnt 3 reads as a dud: "TNT right on its legs did nothing twice" (t3), "lost ground floor but kept standing on stilts" (t2).
Wave-1 and the hidden tower are fixed (no tester lost D behind the crane); all 3 wins sat just over 85 %.

## r3 (WIP ?wip=1 only, Lead 10/12): D/E plain stiff (no pierTnt), relief block H (concrete 15.6 m, stiff) at (-19,-15) behind D, D keeps (-20,-3)

Machine gates (check-r3.txt): gate 7 FAILS (TNT used 85 %, band 70–80 %) and §8 big collapse FAILS (largest wave 37–49 %, no win has a ≥ 50 % wave).
Live 36 passes both. Wave 1, one TNT per building: 35 %. H's upper floors read from the opening camera; its legs sit behind B, as every back-row spot does.
No AI testers were run: it cannot merge with two machine gates red. Live 36 kept (Lead: "if it misses, keep live 36 and rest").

# Re-test (lane A measure for lane C, 10/12, next ee010dc, play.js before ws-feel 6d5a144: the "pending" harness bug may explain the 3-placements tap and the swipe-as-tap notes)
bots.js spread 3/3, 99 %
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| casual | win | 86 | 21/21 | 2 | hard | 3 | STEEL card + forced crane-base tap; 1st blast 45 %, towers stand as skeletons |
| spread | lose | 59 | 21/21 | 1 | unfair | 2 | ~3 per structure; buildings tiny on screen, unclear what holds the crane |
| impatient | lose | 49 | 21/21 | 2 | unfair | 1 | 11 TNT 25 %, crane stands |
Bot spread says EASY (99 %), people say too hard: tiny on screen, steel rule unclear.
TỔNG: người 3 · thắng lần đầu 1/3 · phê 2.0/5

> NOTE (Lead 10/12): the runs above used play.js before ws-feel 6d5a144. On L28 lane C found 1 tap = 3 TNT in every run (harness bug, not the level); its re-measure on the fixed play.js won 2/2, phê 4. Treat the L28 numbers above as INVALID; the L36 "swipe placed TNT" note and possibly its TNT counts are suspect too. L31/L32 had no such symptom but were not re-run.

<!-- merged by Lead 10/12: lane C notes below -->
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

## r2 (WIP ?wip=1 only, Lead 10/12): D to (-20,-3) out of the crane sight line, F/G one-TNT (base weak), D/E pierTnt 3

Machine gates (check-r2.txt): all pass. Casual 10/10, used 77 %, best-3 26 %, half 43 %, layout ≠ 35/37 (33 %).
Wave 1 one TNT per building: 21 % live → 38.5 %.

| # | Persona | Result | % | TNT used | Waves | Phê | Wave 1 |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 87 | 15/21 | 2 | 4 | 44 % |
| 2 | impatient | win | 86 | 18/21 | 3 | 3 | 31 % |
| 3 | thrifty | win | 86 | 17/21 | 6 | 3 | 43 % |

Wins 3/3 (live 2/3), phê 4/3/3 (live 2/4/4). Lead merge bar (phê ≥ 4 on ≥ 2/3) NOT met → stays WIP, live 36 unchanged.
Why: D/E pierTnt 3 reads as a dud: "TNT right on its legs did nothing twice" (t3), "lost ground floor but kept standing on stilts" (t2).
Wave-1 and the hidden tower are fixed (no tester lost D behind the crane); all 3 wins sat just over 85 %.

## r3 (WIP ?wip=1 only, Lead 10/12): D/E plain stiff (no pierTnt), relief block H (concrete 15.6 m, stiff) at (-19,-15) behind D, D keeps (-20,-3)

Machine gates (check-r3.txt): gate 7 FAILS (TNT used 85 %, band 70–80 %) and §8 big collapse FAILS (largest wave 37–49 %, no win has a ≥ 50 % wave).
Live 36 passes both. Wave 1, one TNT per building: 35 %. H's upper floors read from the opening camera; its legs sit behind B, as every back-row spot does.
No AI testers were run: it cannot merge with two machine gates red. Live 36 kept (Lead: "if it misses, keep live 36 and rest").

## Live re-measure on the fixed play.js (fc60364), 10/12 — lane A's 1/3, phê 2.0 was on the pre-fix harness
| # | Persona | Result | % | TNT | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 91 | 13/21 | 2 | 4 | wave 1 36 %: the 2 tall red towers need 2 TNT each |
| 2 | impatient | win | 93 | 17/21 | 3 | 4 | wave 1 22 % (7 TNT); wave 2 crane + towers 22 → 76 % |
| 3 | thrifty | win | 91.6 | 11/21 | 3 | 4 | used the steel hint ring; wave 2 brick row 23 → 73 % |
TỔNG: người 3 · thắng lần đầu 3/3 · phê 4.0/5
Used 62 / 81 / 52 → avg 65 % (band 70–80, R tier). No change proposed (R relief level, phê 4.0).
