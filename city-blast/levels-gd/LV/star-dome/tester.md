# L31 Star Dome r3 (WIP) — tester AI (09/12, build ws-lv-c with WIP on, TNT 26, play.js, 3 agents, one first try each)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 91 | 18/26 | 2 | 4 | đợt 1: lõi đổ kéo 4 nhà góc (64 %); bậc vòm xám còn đứng, đợt 2 xong |
| t2 | nóng vội | thắng | 86 | 21/26 | 3 | 4 | đợt 2 kẹt 81 %, đợt 3 nhặt mảnh còn lại mới qua 85 % (thắng sát) |
| t3 | tiết kiệm | thắng | 88 | 20/26 | 4 | 3 | vòm trên cột "gần như không nhúc nhích" khi nổ bậc trên; xoay camera mới thấy cột; 2 quả cuối 82 → 88 % |

Chung: thắng lần đầu 3/3; TNT dùng 69 / 81 / 77 % (TB 76 %, dải 70–80 ĐẠT); phê 3,7. Nửa số bom một lần nổ (cổng 4) theo % trong game: 93 % (r3 lv.js). Lõi dễ đổ; vòm giật cấp là phần "cày".

TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

# Re-test (lane A measure for lane C, 10/12, next ee010dc, play.js before ws-feel 6d5a144: the "pending" harness bug may explain the 3-placements tap and the swipe-as-tap notes)
bots.js spread 0/3, 81 % (A 32/51 down)
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| casual | win | 93 | 10/19 +strike | 1 | easy | 3 | forced Sky Strike on the dome ~52 % alone; taps silently ignored ~5-8 s after the strike |
| spread | win | 92 | 19/19 +strike | 1 | easy | 3 | strike on a wing only 6.5 % |
| impatient | win | 89 | 8/19 +strike | 1 | easy | 2 | ~20 taps ignored for ~6 s after the strike |
Too easy: the strike does most of the work; half the TNT left in 2 runs.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 2.7/5

> NOTE (Lead 10/12): the runs above used play.js before ws-feel 6d5a144. On L28 lane C found 1 tap = 3 TNT in every run (harness bug, not the level); its re-measure on the fixed play.js won 2/2, phê 4. Treat the L28 numbers above as INVALID; the L36 "swipe placed TNT" note and possibly its TNT counts are suspect too. L31/L32 had no such symptom but were not re-run.

<!-- merged by Lead 10/12: ws-lv-c notes below -->
# L31 Star Dome r3 (WIP) — tester AI (09/12, build ws-lv-c with WIP on, TNT 26, play.js, 3 agents, one first try each)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 91 | 18/26 | 2 | 4 | đợt 1: lõi đổ kéo 4 nhà góc (64 %); bậc vòm xám còn đứng, đợt 2 xong |
| t2 | nóng vội | thắng | 86 | 21/26 | 3 | 4 | đợt 2 kẹt 81 %, đợt 3 nhặt mảnh còn lại mới qua 85 % (thắng sát) |
| t3 | tiết kiệm | thắng | 88 | 20/26 | 4 | 3 | vòm trên cột "gần như không nhúc nhích" khi nổ bậc trên; xoay camera mới thấy cột; 2 quả cuối 82 → 88 % |

Chung: thắng lần đầu 3/3; TNT dùng 69 / 81 / 77 % (TB 76 %, dải 70–80 ĐẠT); phê 3,7. Nửa số bom một lần nổ (cổng 4) theo % trong game: 93 % (r3 lv.js). Lõi dễ đổ; vòm giật cấp là phần "cày".

TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

# Live re-measure + tune on the fixed play.js (lane C, 10/12)
## Live (TNT 19, 3 buildings, forced Sky Strike ×2)
| # | Persona | Result | % | TNT | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 92 | 6/19 | 1 | 4 | strike alone → 53–71 % |
| 2 | impatient | win | 92 | 9/19 | 1 | 4 | strike → 54–70 % |
| 3 | thrifty | win | 88 | 7/19 | 1 | 3 | strike → 69 %; got stuck in strike mode (13 taps ignored, BLAST dead) until the red X |
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5 · used 32/47/37 → 39 %

## r1 (WIP): + brick blocks D/E (x ±18, 15.6 m, stiff), TNT 19 kept
Bots (check-live-r1.txt): casual 10/10, used 61 %, best-3 49 %, half 85 % (edge), big collapse 81–88 %; layout same type as 32.
| # | Persona | Result | % | TNT | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 85.2 | 14/19 | 2 | 3 | strike stuck ("TAP A BUILDING", nothing dropped) until the red X; wave 1 14 % |
| 2 | impatient | win | 92 | 11/19 | 1 | 4 | strike → 27 %; ~6 taps ignored while debris settled |
| 3 | thrifty | win | 89.7 | 7/19 | 1 | 4 | strike → 34 %; taps ignored ~10 s after the strike |
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5 · used 74/58/37 → 56 % (live 39 %)
Bug for Feel: after the forced Sky Strike, taps are silently ignored for 4–10 s (debris settling) and the strike mode can stick (2 of 6 testers).

## r2 (WIP): D/E 19 m + concrete F/G behind (x ±9, z −13), TNT 19
| # | Persona | Result | % | TNT | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 94.5 | 12/19 | 2 | 4 | strike ≈ 16–18 %; wave 1 18 → 76 % (both red towers + sides); taps ignored ~20 s after the strike |
| 2 | impatient | win | 93 | 13/19 | 3 | 4 | strike 16 %; 2nd strike + 6 taps ignored while debris fell |
| 3 | thrifty | win | 88 | 19/19 | 3 | 4 | kept the strikes (red X); wave 1 8 TNT = 39 %; tight finish |
TỔNG: người 3 · thắng lần đầu 3/3 · phê 4.0/5 · used 63/68/100 → avg 77 % (band 70–80)
Before → after (live → r2): used 39 % → 77 %, phê 3.7 → 4.0, strike share ≈ 70 % → ≈ 17 %. First try 3/3 both.
