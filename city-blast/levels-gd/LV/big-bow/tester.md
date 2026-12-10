# L50 Big Bow (Boss), AI testers 09/12, ws-level build (sources 393792ee5cd9), 6 TNT

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| v1 | **win** 90 %, 4/6 TNT, blue 4 % | — | — | 4 |
| v2 | lose 90 %, blue 30 % (fell onto it) | lose 90 %, blue 7 % | unfinished (quit at 30 %) | 4 |
| v3 | lose 90 %, blue 33 % | lose 31 % (bombs on the arch) | **win** 91 %, blue 4 % | 4 |

First-try win 1/3 (Boss band 25–35 %). Every first-try loss was the blue building, not a wall; the fail line "Steer the fall the other way / Hit the side away from it" taught the lesson (v3 won on run 3).
Asks (Feel/UI scope): show the 5 % blue limit during play; tap misses give no feedback.

TỔNG: người 3 · thắng lần đầu 1/3 · phê 4/5

# Re-test (lane A measure for Level, 10/12, next bf3e178 with fixed play.js; no tap placed more than 1 TNT)
bots.js spread 0/3, 88 % (pct over the target; the loss must come from blue damage)
| Run | First try | % / target | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| careful | lose | 90.9 / 85 | 6/6 | 1 | unfair | 2 | passed the target, lost on blue 9 % (max 5) |
| spread | lose | 29 / 85 | 6/6 | 1 | unfair | 1 | arch + a pylon stood, blue 6 % |
| impatient | win | 88.9 / 85 | 6/6 | 1 | ok | 4 | low-middle of all four pylons |
Win/lose decided by 1-4 % of blue damage the player cannot judge beforehand.
TỔNG: người 3 · thắng lần đầu 1/3 · phê 2.3/5

<!-- merged by Lead 10/12: ws-level notes below -->
# L50 Big Bow (Boss), AI testers 09/12, ws-level build (sources 393792ee5cd9), 6 TNT

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| v1 | **win** 90 %, 4/6 TNT, blue 4 % | — | — | 4 |
| v2 | lose 90 %, blue 30 % (fell onto it) | lose 90 %, blue 7 % | unfinished (quit at 30 %) | 4 |
| v3 | lose 90 %, blue 33 % | lose 31 % (bombs on the arch) | **win** 91 %, blue 4 % | 4 |

First-try win 1/3 (Boss band 25–35 %). Every first-try loss was the blue building, not a wall; the fail line "Steer the fall the other way / Hit the side away from it" taught the lesson (v3 won on run 3).
Asks (Feel/UI scope): show the 5 % blue limit during play; tap misses give no feedback.

TỔNG: người 3 · thắng lần đầu 1/3 · phê 4/5

## AI tester 10/12 — r1 (ws-level d273d8b, WIPX: the two schools beside tower pair A from x -13/-13.6 to -15.5), next f3afbf3, 6 TNT (play.js ws-feel 4fdd4d4)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c (impatient) | thua | 96.8 | 6/6,1w | 3 | front faces low → blue 7 %; run 3 96.6 % blue 24 % |
| a (careful) | thua | 82.8 | 6/6,3w | 4 | piecemeal waves, no blue; run 2 win 89.8 % (inner faces, one blast) |
| b (spreader) | thua | 28 | 6/6,1w | 3 | even spread: no topple; run 2 96 % blue 7 % (left pair fell outward onto the blue); run 3 34 % |

1 win in 9 runs; 3 of 8 losses still on blue (7/7/24 %). Bots at -15.5 said blue 0 (bots topple sideways along x; people hit the front faces and the left pair falls outward/forward onto the schools). r1 does not fix the blue losses: not for live. Also seen: hints "Each falls toward the row you break" vs "Hit the side away from it" read as opposite; arch left standing with nothing under it (physics/visual).

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.3/5
