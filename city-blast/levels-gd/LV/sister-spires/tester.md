# Màn 58 · Sister Spires · tester AI

## AI tester 10/12 — live (ws-level c15d25a) (play.js, 3 players, first-time, up to 3 runs)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b | thắng | 96 | 8/8,2w | 4 | right tower ignores 3 TNT w1; bridge stub floats; reads as Petronas |
| a | thua | 36 | 5/8,1w | 3 | blue hit 13%; ftip 'side away' read backwards; won run3 |
| c | thua | 39 | 5/8,1w | 3 | 3rd tower hidden behind another in default view; blue hit; won run3 |

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.3/5

## AI tester 10/12 — r1 (81bff86): school 5 m further back, hospital 4 m further out
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| a | thắng | 90.6 | 8/8,2w | 3 | right tower ignored w1; bridge piece floats |
| b | thua | 36 | 8/8,2w | 3.5 | 3rd spire hidden; w1 glass only 4%; won run2 |
| b | thua | 95 | 8/8,2w | 3.5 | hidden 3rd tower fell on blue; won run2 |

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.3/5 — park (Lead): tháp R bị che ở góc mở màn → Cần Khai

## AI tester 10/12 — r1 (ws-level db2f68e, WIPX: the school beside the back spire x -9 -> -13), next f3afbf3, 8 TNT (play.js ws-feel 4fdd4d4)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c (impatient) | thắng | 94.7 | 5/8,2w | 4 | no blue; bridge slab left hanging in the air |
| a (careful) | thắng | 88.4 | 3/8,2w | 3.5 | 1 TNT low on each tower front → 82 %, settle crept past 85 %; 2 vs 3 towers unclear |
| b (spreader) | thua | 38 | 8/8,1w | 4 | even spread up the height: no topple; run 2 win 96 % after rotating (3rd spire hidden behind the tall one) |

Lane B before (x -9): 0/3 (1 win in 9 runs), blue 11–36 %, phê 2.7. Now 2/3, blue 0 in 5 runs, phê 3.8. 2/3 is above H ≈ 1/3 and the wins used 3–5 of 8 TNT. Still seen: the 3rd spire hides behind the tall one from the start view (Level Art / opening); bridge slab hangs after one tower falls.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.8/5

## AI tester 10/12 — r2 (WIPX: r1 + TNT 8 -> 6), with and without Level Art `&lvspire=1` (ws-lvart bef9c42, back spire R darkened), next 7764b06 (play.js ws-feel 4fdd4d4)

| Build | Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|
| plain | c (impatient) | thắng | 91 | 6/6,2w | 3 | saw 2 spires; bridge hangs |
| plain | b (spreader) | thua | 37.7 | 6/6,1w | 3.5 | saw 2 (overlap); run 2 win 91.7 % after rotating |
| plain | a (careful) | thua | 90.6 | 6/6,1w | 3 | blue 7 % (faces toward the camera); 38, 23.9 next |
| lvspire | a (careful) | thua | 91 | 3/6,1w | 4 | blue 42 %; saw 2 at start, 3 after a swipe; run 2 win 90.7 % |
| lvspire | b (spreader) | thua | 38 | 6/6,1w | 4 | dark spire hidden behind the right one; run 2 win 90 % |
| lvspire | c (impatient) | thua | 60 | 6/6,2w | 3 | dark steel cage stands after 2 TNT; 44, 90 (blue 20 %) next |

First try 1/6 (plain 1/3, phê 3.2; lvspire 0/3, phê 3.7). All 6 counted 2 spires at the start, with or without lvspire: darkening R does not reveal it, it sits almost exactly behind Q from the opening view. Blue losses are back at 6 TNT (7, 42, 20 %): with less TNT people put charges on the camera-facing faces and the spires fall toward the blue. r2 is too hard and loses the blue fix; not for live. r1 (8 TNT, live) stays.

TỔNG: người 6 · thắng lần đầu 1/6 · phê 3.4/5
