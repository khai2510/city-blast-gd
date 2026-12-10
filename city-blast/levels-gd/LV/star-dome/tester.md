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
