# Màn 56 · Deco Needle · tester AI

## AI tester 10/12 — live (ws-level c15d25a) (play.js, 3 players, first-time, up to 3 runs)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b | thắng | 89 | 7/7,1w | 4 | spire stub stands; 2-min settle |
| a | thua | 79 | 5/7,1w | 3 | lost all 3 (79 blue,78,76 blue); needle falls on blue; timber frames stand |
| c | thua | 32 | 5/7,1w | 3 | lost all 3 (32 blue,73,69 blue); fall direction random; timber stumps |

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.3/5

## AI tester 10/12 — r1 (81bff86): blue houses 2.5 m out, TNT 8
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c | thắng | 85.1 | 8/8,2w | 4 | timber stubs need 2nd wave; thin margin |
| a | thắng | 88.1 | 8/8,2w | 4 | needle folds straight down |
| b | thua | 35 | 6/8,1w | 3 | blue hit; timber skeletons stand; tap-remove adds TNT |

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5

## AI tester 10/12 — r2 (40b3e18): blue houses kept out, TNT 7
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b | thắng | 88.6 | 7/7,2w | 4 | w1 83% then cleanup |
| c | thắng | 87.8 | 7/7,2w | 4 | needle straight down; cleanup wave |
| a | thua | 84 | 5/7,1w | 4 | needle fell on front blue; won run2 92.6 |

TỔNG: người 3 · thắng lần đầu 2/3 · phê 4.0/5

# Re-test (lane A measure for Level, 10/12, next bf3e178 with fixed play.js; no tap placed more than 1 TNT)
bots.js spread 0/3, 79 % (B 21/56 down, 14.7 m standing)
| Run | First try | % / target | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| careful | lose | 76 / 85 | 7/7 | 1 | hard | 2 | tower hit away from the blues, still blue 9 % |
| spread | lose | 78 / 85 | 7/7 | 1 | unfair | 2 | tower toppled onto a blue building (44 %) |
| impatient | win | 93 / 85 | 6/7 | 1 | easy | 4 | 3 low on the tower + 1 per house |
Quick low placement wins, careful plans lose to blue damage: feels random.
TỔNG: người 3 · thắng lần đầu 1/3 · phê 2.7/5
