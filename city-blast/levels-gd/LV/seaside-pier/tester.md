# Tester AI · màn 6 Seaside Pier (08/12, play.js, 3 người mới, bản ws-level 978c065, 10 TNT)

| Người | Lượt 1 | Lượt 2 | Lượt 3 | Chấm |
|---|---|---|---|---|
| t1 | thua 68 %, 10/10, 1 đợt | thua 66 % | thua 53 % | khó |
| t2 | **thắng**, 7/10, 1 đợt | — | — | dễ |
| t3 | thua **81 %** ("SO CLOSE"), 10/10, 2 đợt | thua 65 % | thua 74 % | khó |

**Thắng lần đầu 1/3 (33 %)** — dải màn Thường 80–90 % → quá khó với người (bot casual 5/5: bot sai).

Nhận xét chung:
- Câu thua "Start the row from its first house" mơ hồ (nhà đầu là trái hay phải?).
- Hết 10 TNT vẫn thiếu; % nhảy chậm nên không biết quả nào có tác dụng.
- Camera sát vào sau đợt 1, tháp đỏ bên phải ra khỏi khung (scope Game Feel).
- Chạm lúc màn mờ sau TRY AGAIN bị mất, không báo (scope Game Feel).
- TRY AGAIN tốn 150 xu, người mới 0 xu (scope Kinh tế).
- Wow: đợt đầu cả dãy nhà đổ ào, mái xanh đập xuống. Công trình: đẹp, giống nhà cổ trên cọc ở bến cảng.

Sửa (08/12): TNT 10 → 12; câu thua → "Drop the tall pavilion onto the row." Chạy lại 3 tester trên bản sửa.

## Vòng 2 (08/12, 12 TNT, câu thua mới, play.js có % và ảnh giữa lúc đổ)

| Người | Lượt 1 | Lượt 2 | Chấm |
|---|---|---|---|
| t4 | **thắng** 94 %, 12/12, 3 đợt (đợt 2 dừng 84 %) | — | vừa |
| t5 | **thắng** 99 %, 11/12, 2 đợt | — | dễ |
| t6 | thua **83 %**, 12/12 | thắng 92 %, 11/12 | vừa |

Thắng lần đầu **2/3**, lần thua là thua sát (83 %). TNT dùng 92–100 % (dải 70–80 %) → vẫn hơi chặt.
Sửa: 12 → **13 TNT** (vẫn trong dải gỗ 10–13).
Ghi thêm cho scope Game Feel: camera sát đống đổ nát sau đợt 2 (phải vuốt mới thấy cột sót); bom cuối tự nổ khiến bất ngờ; thanh % không hiện lúc đặt bom.
Bot casual 5 lượt ở 13 TNT: thắng 5/5, dùng 62–69 %.


## Vòng 1 sau sửa (09/12): 7 tầng toà chính, B 3 tầng, yaw 0, 12 TNT, build sạch

| Người | Lượt 1 | Phê | Ghi chú |
|---|---|---|---|
| u1 | **thắng** 91 %, 10/12, 2 đợt (6 bom → 61 %) | 4 | wow: tháp giữa đổ cùng toà đỏ |
| u2 | **thắng** 98 %, 12/12, 2 đợt (8 bom → 72 %) | 4 | bom cuối tự nổ; camera sát đống đổ nát |
| u3 | **thắng** 97 %, 11/12, 2 đợt (7 bom → 65 %) | 4 | phải xoay camera sau đợt 1 |

Cả 3 "dễ", dùng 10–12/12 bom. Không ai nói ra bài "thả tháp đè dãy nhà"; họ đặt bom vào chân từng toà.

TỔNG: người 3 · thắng lần đầu 3/3 · phê 4/5

## Lane A · LVPROC3 round 3 (09/12): 6 bath houses (F added), 16 TNT, build ws-lv-a (no DEV_PICKER)

| Player | First try | % | TNT | Blasts | Feel | Phê |
|---|---|---|---|---|---|---|
| v1 | **win** | 99.6 | 16/16 | 3 | ok | 4 |
| v2 | **win** | 96 | 16/16 | 2 | easy | 4 |
| v3 | **win** | 92 | 16/16 | 2 | ok | 4 |

First try 3/3. All three use every TNT: after the first blast (46–47 %) they put all the rest into the second, and the last TNT fires the blast by itself.
So tester "TNT used" = 100 % whatever the stock (round 1 at 12 TNT: 10–12/12). Bots: 74 %.
Best moment (all 3): the first blast drops the pavilion with the two right-hand houses.
Confusions: tiny TNT markers; % bar not shown while planning; the last TNT auto-blasts (Feel/UI, reported).

TỔNG: người 3 · thắng lần đầu 3/3 · phê 4/5

# New-player run (lane A, 10/12: first-time-player session L1->L6 in order, next 1a07ea6, fixed play.js; 3 fresh players: casual / careful / impatient; seconds include the tester's thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 1 | 12/16 | 63 | 5 |
| careful | yes | 1 | 1 | 13/16 | 68 | 3 |
| impatient | yes | 1 | 2 | 13/16 | 92 | 3 |
Confusing: the win card still showed L5's silo tip; all rubble after the 1st blast but only 80.6 % (what still counts?); UPGRADES red dot never explained. Best moment of the session for the casual player (tower tips onto the houses).
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

# "Is L6 just L3 retextured?" (Lead 10/12, next 077238e): 3 fresh players played L3 → L6 in order
| Player | L3 | L4 | L5 | L6 first try | L6 tries / % | L6 phê |
|---|---|---|---|---|---|---|
| casual | win 98, phê 3 | win 91, 3.5 | win 98, 4 | yes | 1 / 99 | 2.5 |
| careful | lost 79, win 99, phê 4 | win 97, 4 | win 96, 3.5 | yes | 1 / 93 | 2.5 |
| impatient | win 96, phê 4 | win 88, 3 | win 86, 4 | NO | 4 lost: 57 / 66 / 62 / 56 | 2 |
L6 = lowest phê of L3-L6 for all 3 (2.3 mean); first try 2/3.
What makes it L3 (3/3 said "level 3 again"):
- layout: one tall decorated tower dead centre, straight row of narrow stilt houses each side, all in one diagonal line, same sand patch / road / fence;
- main building: tall narrow tower with a pointed decorated top on short legs; only the skin changes (clock spire -> banded pagoda with turrets/flags);
- trick: "TNT on the centre tower's legs, then the houses" = L3's lose-card advice (careful: "I won first try only because L3 taught me");
- camera: same 3/4 opening angle with the tower centred, same view after one swipe;
- flow: wave 1 drops the centre, wave 2 cleans the end houses (as L4/L5). Colours differ (cream/teal/green/red) but the silhouette is the same.
New in L6: nothing the players named except the taller, skinnier houses (frames stay as shells) and, for the impatient player, the lose tip "Drop the tall pavilion onto the row" — his tower fell straight down or toward the camera in all 4 tries, even with all TNT on one side.
No pier / no water on screen although the level is "Seaside Pier" (casual).
Fixes proposed by the players: change the trick, not the skin — row beside the tower (not in line), a visibly weak / leaning side so the fall direction reads, or a real pier over water where the deck/supports are the key; break the row–tower–row symmetry (L-shape / ring).
TỔNG: người 3 · thắng lần đầu 2/3 · phê 2.3/5

# L6 r1 (lane A, ?wip=1, 784f37a): right pair moved behind the left row (tower at the end of an L); hero A untouched, TNT 16
## RULES §9 gates (lv.js check on a copy with the wip block on; next + ws-lv-a)
| Gate | Value | |
|---|---|---|
| architecture rows (heights, pad r 33, CAM-ONE, TNT 16) | all pass | ✓ |
| §8 chain | A:x- → C 100 % | ✓ |
| 6 casual first try 80–90 (+10 N) | 10/10 | ✓ |
| 7 TNT used 70–80 % | 72 % | ✓ |
| §8 big collapse | 13/13 runs ≥ ~50 % | ✓ |
| 1 rest | 0 % | ✓ |
| 3 best 3 < 50 % | 59 % | ✗ (open as before: the sweep lesson, Lead-accepted) |
| 4 half < 85 % | 66 % | ✓ |
| layout vs L5 / L7 | different (25 % / 20 %) | ✓ |
| bots.js spread | 3/3, 98 % | EASY (side gate) |
## 3 fresh players L3 → L6 in order (next + ws-lv-a, ?wip=1)
| Player | L6 first try | L6 tries / % | L6 phê | "already played?" |
|---|---|---|---|---|
| casual | yes | 1 / 99 | 3 | "level 4 again" (tower on a stilt platform on the right, row on its left, same two-legs trick) |
| careful | yes | 1 / 92 | 4 | "partly level 4"; own level: castle tower on a pier deck that tips onto its neighbours |
| impatient | no | 3 / 67 → 68 → 91 | 4 | "partly level 3 with the camera moved"; own level: "direction mattered for the first time" |
vs before (same protocol, next 077238e): first try 2/3 → 2/3, phê 2.3 → 3.7 (3.67), "L3 again" 3/3 → 0/3 (1 "partly L3", 2 "L4 / partly L4").
Still open: the fall direction is not readable from the opening view (3/3); the ramp/deck pulls the eye right, the row reads as a separate group; the row-side legs are clearest after one swipe. Back-row house stilts hard to reach (careful).
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5

# L6 r2 (lane A, ?wip=1, 6c7febf on next 0a3e471): short leg J/K moved from behind the row (z -12) to in front of it (z +12); hero A, TNT 16, yaw untouched
Tried first (opening shots + gates, dropped): leg forward at the far-left end (x -28.5 / -24 / -21): gate 4 93–95 %, spread 0/3, J/K out of pad r33 at -28.5 / -24.
Leg next to the tower (x -10, z+) hides the row; leg behind the tower (x -10, z-) reads "falls backwards".
## RULES §9 gates (lv.js check on a copy with the wip block on; next 0a3e471 + lane file)
| Gate | r1 (same base) | r2 | |
|---|---|---|---|
| architecture rows (heights, pad r 33, CAM-ONE, TNT 16) | pass | pass | ✓ |
| §8 chain | A:x- → C 100 % | pass | ✓ |
| 6 casual first try 80–90 (+10 N) | 10/10 | 10/10 | ✓ |
| 7 TNT used 70–80 % | 72 % | 72 % | ✓ |
| 3 best 3 < 50 % | 59 % ✗ | **46 %** | ✓ (open gate now closed) |
| 4 half < 85 % | 66 % | 66 % | ✓ |
| bots.js spread | 3/3, 98 % | 0/3, 72 % | side gate: no longer EASY |
## 3 fresh players L3 → L6 in order (next 0a3e471 + ws-lv-a, ?wip=1)
| Player | L6 first try | L6 blasts / % | L6 phê | opening-view guess | tower onto the row on blast 1 | "already played?" |
|---|---|---|---|---|---|---|
| casual | yes | 2 / 89 | 3 | left onto the row ("lined up next to it") | yes: front-left over the front pair (J/K), back houses stand | "L3: tower + stilt row" |
| careful | yes | 3 / 98 | 3 | left onto the row ("right side is only sand and the pier") | no: 2 TNT on the left legs, tower did not fall; blast 2 fell toward the camera onto sand | "L4" |
| impatient | yes | 2 / 92 | 3 | left onto the row ("like dominoes, nothing on its right") | yes (partly): left + toward camera over the front row, back row stands | "L4" |
vs r1: first try 2/3 → 3/3; opening view read "falls left onto the row" 0/3 → 3/3 (all three still call it a guess: no tilt/crack cue); tower onto the row on blast 1 2/3 → 2/3;
"L3 again" 0/3 → 1/3; phê 3.7 → 3.0 ✗ (bar ≥ 3.7 missed).
Still open: the tower falls toward the camera (front-left) in 4/4 falls seen; with the pair now in front that lands on them, so the hit looks lucky, not steered. Back row survives blast 1 (2/2). Not a surroundings fix (hero lean / leg strength = hero, not allowed).
Also seen (Feel/UI): "CLEARED!" card has no button (3/3), the 85 % line shows only after BLAST, taps during the build animation are dropped.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.0/5
