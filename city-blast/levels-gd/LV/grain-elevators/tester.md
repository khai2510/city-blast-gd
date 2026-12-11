# Tester AI · màn 7 Grain Elevators (08/12, play.js, 3 người mới, 13 TNT)

| Người | Lượt 1 | Lượt 2 | Lượt 3 | Chấm |
|---|---|---|---|---|
| t1 | **thắng** 94 %, 8/13, 2 đợt | — | — | dễ |
| t2 | thua 55 %, 13/13, 2 đợt | thắng 89 %, 13/13, 3 đợt | — | vừa |
| t3 | thua 47 %, 9/13, 2 đợt (màn tự kết thúc còn 4 TNT) | thua 48 % | thua 38 % | khó |

**Thắng lần đầu 1/3**, thua xa (47–55 %) — bot casual 10/10 (bot sai). Dải màn Thường 80–90 %.

Nhận xét:
- Không biết tháp đổ về hướng nào nên không chủ động làm dây chuyền; câu thua "Knock one into the next." nói cái gì chứ không nói cách.
- Hàng sau bị hàng trước che; nhìn xa các tháp dính thành một khối; các tháp giống nhau, hơi đơn điệu.
- Camera sát đống đổ nát sau đợt 1 (scope Game Feel). Một lần màn tự kết thúc sau đợt 2 khi còn 4 TNT (cần kiểm: luật kết thúc sớm?).
- Wow: đợt đầu nhiều tháp đổ liên hoàn. Công trình: đẹp, ra dáng silo gỗ.

Sửa (08/12): TNT 13 → 15; câu thua → "Break two legs on one side. It falls there." (dạy cách chọn hướng đổ). Chạy lại 3 tester.

## Vòng 2 (08/12, 15 TNT, câu thua mới) — KHÔNG DÙNG ĐƯỢC để chốt

| Người | Lượt 1 | Sau đó | Chấm |
|---|---|---|---|
| t4 | **thắng** 91 %, 7/15, 1 đợt | — | dễ |
| t5 | bỏ dở 49 % (lỡ bấm nút thử "CAM C" → văng ra ngoài) | thắng 98 %, 15/15 | vừa |
| t6 | thua 47 % ("NOT YET", màn kết thúc khi còn 8 TNT) | thua 37 %, dừng 55 % | khó |

Hai trong ba lượt đầu bị nút thử của bản dev ("Level", "CAM C", "JOLT FIX ON") làm hỏng. Tự tái hiện: đứng yên 60 s, vuốt, bấm BLAST rỗng đều KHÔNG kết thúc màn → nghi lỡ chạm nút thử.
Từ vòng sau: tester chơi trên bản dựng không DEV_PICKER (không có các nút đó). Nhận xét vẫn dùng được: camera sát đống đổ nát sau mỗi đợt (Feel); hàng sau bị hàng trước che; hai hàng tháp giống nhau.

## Vòng 3 (08/12, 15 TNT, bản sạch không nút thử)

| Người | Lượt 1 | Lượt 2 | Chấm |
|---|---|---|---|
| t7 | thua 45 %, 6/15 — màn kết thúc ngay sau cú vuốt dx −160 ở đợt 2 (còn 9 TNT) | thắng 97 %, 15/15, 3 đợt | vừa |
| t8 | thua 56 %, 15/15 — phí 7 TNT vì camera sát đống đổ nát, không thấy tháp còn đứng | thắng 97 %, 11/15, 2 đợt | vừa |
| t9 | **thắng** 99 %, 15/15, 2 đợt | — | dễ |

Thắng lần đầu **1/3**, nhưng cả hai lần thua là do camera/kết thúc màn, không do cách đặt bom; lượt 2 cả hai thắng 97 %.
**Giữ 15 TNT.** Chuyển scope Game Feel: (1) camera sát đống đổ nát sau mỗi đợt, không thấy toà còn đứng (cả 3 người); (2) màn kết thúc thua khi còn bom ngay sau cú vuốt ở đầu đợt 2 — gặp 2 lần, Level chưa tái hiện được (đứng yên 60 s, vuốt ±160, BLAST rỗng đều không kết thúc).

## Lane A · LVPROC3 (09/12): chevron of 9, yaw 0, 19 TNT · build ws-lv-a (no DEV_PICKER) · play.js · 5 new players

| Player | First try | % | TNT | Blasts | Later | Feel | Phê |
|---|---|---|---|---|---|---|---|
| t1 | lose | 80 | 19/19 | 3 | win 100 %, 19/19 | hard | 4 |
| t2 | **win** | 92 | 16/19 | 3 | — | ok | 4 |
| t3 | **win** | 93 | 19/19 | 4 | — | ok | 4 |
| t4 | **win** | 99 | 17/19 | 2 | — | ok | 4 |
| t5 | **win** | 99 | 17/19 | 2 | — | ok | 4 |

First try 4/5 = 80 % (band 80–90 %). Loss is a near miss (80 %). TNT used on first-try wins 84–100 % (bots: 75 %).
Best moment (all 5): the second blast, when a whole arm of elevators goes over together (24→51 %, 29→64 %, 32→99 %, 28→99 %).
Confusions:
- 4 of 5 lost 2 TNT to the "DOUBLE-TAP THE TNT!" hint: double-tapping a placed TNT placed 2 more. UI/tutorial, not this level → reported to the Lead.
- Small TNT markers on the legs.
- How % counts the tall towers (t2).
- First blasts of single TNTs on legs do little until two legs on one side go (the lesson, learnt by the second blast).

TỔNG: người 5 · thắng lần đầu 4/5 · phê 4/5

# Re-test 10/12 (Lead: after Feel's camera, next + ws-feel 21a9a18 local build, not pushed)

bots.js spread (tap bot): 3/3 wins, 92 %.

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 casual | lose | 31 | 19/19 | 2 | unfair | 2 | TNT on the middle of each elevator: walls blown, frames stand (12 %); taps aimed at the legs landed on the walls |
| 2 spread | lose | 25 | 19/19 | 1 | unfair | 1 | the right arm stacks into one column in the opening 45-degree view; could not tell which elevator a TNT was on |
| 3 impatient | lose | 36 | 19/19 | 2 | hard | 2 | 2 elevators tipped (legs hit by chance); 3 empty frames left |

Same opening view on next without ws-feel (play.js shot): the chevron's right arm runs along the 45-degree sight line, 4 elevators stacked; the level is small on screen, legs tiny.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 1.7/5

# New-player run (lane A, 10/12: player who cleared L1-6 plays L7->L9 in order, next 21b0b87; casual / careful / impatient; seconds include thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes (92 %) | 1 | 3 | 17/19 | 149 | 3 |
| careful | no (52 %) | 2 | 2 | 18/19 | 287 | 3 |
| impatient | no (46 %) | 2 | 3 | 19/19 | 262 | 3 |
Confusing: target not shown while planning; the right row is seen end-on and looks like one tower; 1 TNT per leg drops almost nothing; the rule 'two legs on one side' is only on the lose card; the two camera angles look mirrored and TNT lands on other silos than meant.
Samey: casual 'yes, a grind'; careful + impatient 'new: aim the fall and make dominoes' once the lose tip was read.
TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.0/5

# Re-test 10/12, &lvl7=1 (Level Art 525de0d, r1 tint), play.js ws-feel a0d5eff; players who cleared L1-6 (r1 dropped after 2 testers for r2)
| Player | First try | Tries | % per blast | TNT | Phê |
|---|---|---|---|---|---|
| casual | no, 0/4 tries | 4 | 20→44→64.1 · 13→41.9→43.8 · 36→64.6 · 11→18.3→42→46.1 | 19/19 each | 2 |
| careful | yes | 1 | 43.6 → 99.9 | 17/19 | 4 |
r1 tint not noticed by either (all elevators read warm); views still mirror images (2/2); armed elevators hidden from the far side (2/2); casual: a swipe-1 tap put TNT on the near tower of the end-on line.

## Finding for Level D (surroundings question): "2 TNT per elevator caps at ~64 %"
Plan (casual tester, tries 1 and 3): 2 TNT on the visible front legs of every elevator (both lines), one blast, then the rest on stumps. Every elevator falls, but leg stumps and broken shells stay standing: 64.1 % and 64.6 % (shots r1/shot-024, shot-063/065). 85 % needs elevators to fall onto each other (two legs on the side toward the neighbour), and the end-on line's leg faces along the line are hidden in every view. Spread bot (bots.js) gets 92 % because it taps evenly per building, not 2 front legs.

# Re-test 10/12, &lvl7=2 (Level Art dcd1d05: left wing brick red, right wing weathered grey incl. roofs + ground; physics unchanged), play.js ws-feel a0d5eff; 3 fresh players who cleared L1-6
| Player | First try | Blasts | TNT | Seconds | % per blast | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 2 | 11/19 | 106 | 45 → 92 | 4 |
| careful | yes | 2 | 15/19 | 157 | 41 → 100 | 4 |
| impatient | yes | 5 | 19/19 | 191 | 22 → 37 → 42 → 48 → 99.9 | 3 |
- Lines told apart: 3/3, by roof colour (red vs grey); only the corner tower (brown roof) is unclear. Views still near-mirror (2/2 who rotated), "roof colour is what stops the mix-up".
- End-on line found: 3/3; only its front tower's legs are reachable until you rotate once (impatient never rotated and took it down one tower per blast).
- TNT on the wrong building: 0/3 (r1: 1/2).
- Armed towers: mostly visible; far-line TNT hidden behind the near line after rotating; stacked TNT hard to count.
- Still confusing: towers with 1 TNT on a leg survive with no visible damage (3/3); the 85 % target only shows during the blast; the impatient run felt like losing until the last blast (48 → 99.9).
vs before (next): first try 1/3 -> 3/3, phê 3.0 -> 3.7.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

# Re-test 10/12 on next cd24fec with &fx1275=1, 3 fresh players; each put ONE TNT on single legs of >= 2 elevators in blast 1
| Player | First try | % per blast | TNT | Phê | Did the single TNT read as "something happened"? |
|---|---|---|---|---|---|
| casual | win | 31 → 99 | 16/19 | 4 | yes, but the singles' towers also fell from neighbours, so unclear |
| careful | win | 19 → 99 | 17/19 | 4 | for the one that fell yes; 2 survivors only a small black scorch, had to zoom ("for a casual player: nothing happened") |
| impatient | lose 82, win 92 on retry | 11 → 40 → 82 · 31 → 92 | 19/19 ×2 | 3 | 1 of 4 singles fell, 3 survived with almost no mark ("I wasted three TNT") |
A single TNT sometimes fells a tower and sometimes leaves only a scorch: reads as random. Some taps placed nothing (count unchanged).
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5
<!-- merged by Lead 10/12: Level D notes below -->
## Level D r1 / r1b 10/12 (Lead: surroundings/TNT only, no yaw per CAM-ONE) on next 077238e, testers cleared L1–6

r1 (WIPX 2358d7f, hero layout → Khai row 35 option a): the V becomes one straight line of 9 elevators, 7 m apart, across the view; TNT 19.
r1b (TNT only, V kept): TNT 19 → 22.

| Variant | Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|
| r1 line | a (careful) | thắng | 92.3 | 12/19,2w | 3 | all 9 + legs visible; 1 TNT per silo → 80 % domino; "too easy"; reads like a wall |
| r1 line | b (spreader) | thắng | 92.3 | 14/19,2w | 4 | all visible; 1 per silo → 57 %, rest tips by itself |
| r1 line | c (impatient) | thắng | 99.7 | 17/19,3w | 3 | 9 → 79.8 %; cleanup waves dull, taps on rubble place nothing, bonus jump 81 → 99.7 |
| r1b V 22 | b (spreader) | thắng | 99.8 | 18/22,1w | 3 | 2 per tower, 4 spare; grey row partly hidden at start; "too easy" |
| r1b V 22 | a (careful) | thắng | 92.4 | 22/22,3w | 4 | 1 per tower → 10 %, 2 per tower worked; grey row stacked behind, rotate needed |
| r1b V 22 | c (impatient) | thua | 57 | 22/22,4w | 3 | 1 per leg area then tank bodies; run 2 win 97 % with two legs on one side |

Bots (5 each): base casual 5/5, spread 5/5 (92 %); r1 casual 5/5 (90–98 %), spread 5/5 (92 %); r1b casual 5/5 (93–99 %), spread 5/5 (92 %).
Before (lane A live): 1/3, phê 3.0; lane C: 3/3, phê 3.3.
Reading: r1 fixes visibility (3/3 saw everything) but is too easy (3/3, TNT used 63–89 %) and phê stays 3.3 (cleanup waves dull). r1b (in my scope) 2/3 ≈ 67 %, TNT used on wins 82–100 %, phê 3.3; the end-on grey row still hides from the start view. Neither reaches phê 3.7.

TỔNG r1: người 3 · thắng lần đầu 3/3 · phê 3.3/5
TỔNG r1b: người 3 · thắng lần đầu 2/3 · phê 3.3/5

## Level D r1 at TNT 14 (Lead: in-band version for Khai row 35) — WIPX 98e0177 on next 077238e, testers cleared L1–6

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b (spreader) | thắng | 87.5 | 9/14,1w | 3 | 1 TNT per tower → 87.5 % in one blast; "no puzzle" |
| c (impatient) | thắng | 91.9 | 13/14,2w | 4 | 1 per tower → 79.5 %, wave 2 cleanup; relaxed |
| a (careful) | thắng | 92.8 | 14/14,2w | 4 | 9 → 77 %, wave 2 on a standing red section; relaxed |

All saw every elevator and its legs from the start view. First try 3/3 (wins 87.5–92.8 %, tighter than at 19: 92–99.7 %), phê 3.7 (19 TNT: 3.3), TNT used 64 / 93 / 100 %. The winning idea needs 9 TNT (one per tower), so fewer TNT tightens the cleanup, not the first wave.

TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

## D-blast-THICK test 11/12 (Lead job, L7 only): ?thick=1, ws-level 78f4ce2 on next 98868e1. Nothing live.
Flag: wpost ×2 in x/z, wwall ×2 thickness, mdW/g7roofL ×2 thickness (outer faces kept, growth inward, overlaps trimmed slab > post > wall), plus one interior wwall per storey along the long axis (cut around posts). Image: docs/level/L7-thick-off-on.png.

| | off (19 TNT) | thick (19 TNT) |
|---|---|---|
| rest: bonds alive / cracked | 513 / 0 | 687 / 0 (0 bodies moving) |
| members · bodies after full blast | 243 · 156 | 273 (+40 interior walls) · 153 |
| physics ms/step (full blast, swiftshader) | 2.8 | 3.2 |
| min TNT to drop the tallest tower (legs, one side) | 2 (1 → 0/4) | **1** (4/4; same with ?thickhp=2) |
| expert / casual / spread (10 runs) | 10/10 · 10/10 · 10/10 | 10/10 · 10/10 · 10/10 |

Thick does not make L7 harder: the doubled posts are heavier and the TNT still kills one member, so a tower now goes with 1 TNT. Doubling member HP (?thickhp=2) did not change it.
TNT search with the flag on (8 runs each, expert · casual): 14 → 8/8 · 8/8 · **12 → 8/8 (uses 100 %) · 8/8** · 11 → 8/8 at 88 % · 5/8 · 10 → 0/8 · 2/8.
Proposed: 12 TNT (R target: expert wins with 0 spare, casual 8/8). At 11, casual drops to 5/8. No time-bot in this tool set (bots.js has expert/casual/spread).
