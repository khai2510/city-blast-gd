# L40 Ice Rink (Normal), AI testers 10/12, round 2 WIP (ws-level 5ccf8e2, ?wip=1): 6 brick cottages in two rows behind the hall, 22 TNT

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| i1 | lose 60 % | lose 72 % | lose 65 % | 2.5 |
| i2 | lose 64 % | lose 75 % | lose 70 % | 2 |
| i3 | lose 80 % | lose 66 % | lose 78 % | 2.5 |

First try 0/3 (Normal band 80–90 %): far too hard. 9 runs, 0 wins. Causes, all three agree:
- the cottages are a big share of the % and a chore ("demolish the whole block, not the ice rink"); 22 TNT never covers hall + houses;
- the cottages are as tall as the hall and read as one block with it: the hall is no longer the star (Level Art: feet of the back row hidden too);
- the red drums (the lesson) are tiny / hidden, nobody saw a chain; following the lose line gave WORSE results.
Bots said casual 10/10 (deterministic hints that know the drums); players do not. Round 2 of 2 spent → parked, WIP off.
Learning: for a Normal level with a low hero, added side buildings turn the lesson into cleanup and steal the hero (HERO-MONUMENT).

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.3/5

## AI tester 10/12 — live (ws-level c15d25a) (play.js, 3 players, first-time, up to 3 runs)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c | thua | 52 | 9/9,1w | 3 | drums invisible; grey block stubborn; lose 52,80,74 |
| b | thua | 76 | 9/9,2w | 2 | drums invisible; roof looks pre-smashed; camera only 2 views; waves unexplained |
| a | thua | 73 | 9/9,2w | 2 | drums invisible; hall shell stays; roof looks like paper |

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.3/5

## AI tester 10/12 — live L40 + Level Art drums (ws-lvart 7d58762: signal-red skin, dark lid) on next f3afbf3, 9 TNT (play.js, 3 players)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c | thua | 47 | 9/9,1w | 3 | never found the drums; run 2 win 88.6 % (shield first, then the rink) |
| b | thua | 73 | 9/9,1w | 2 | drums tiny behind the front, seen only after turning; no visible chain; 53, 66 next |
| a | thua | 81 | 9/9,2w | 3 | one tiny red barrel, did nothing; following the hint literally made it worse; run 3 win 97 % |

Red skin alone does not help: the drums sit behind the shield piers (Level Art said the same). Backup r3 (WIP, ws-level 90119a7: shorter, lower shield, 11 TNT) bots: casual 10/10, even spread 77-82 %.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.7/5

## AI tester 10/12 — r3 (ws-level 90119a7: shield B 17.6 -> 12 m, 4 bays, lower; 11 TNT) + Level Art red drums (ws-lvart 7d58762), next f3afbf3 (play.js ws-feel 4fdd4d4, 3 players)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c | thắng | 86.6 | 11/11,2w | 4 | found the 2-wave way in run 1; saw the drum at the seam, effect unclear; roof looks pre-broken |
| b | thắng | 88.7 | 11/11,2w | 4 | TNT on the drum, bigger burst there; kept 4 for wave 2 in run 1 |
| a | thua | 74 | 11/11,2w | 4 | even spread, too few for wave 2; run 2 win 97 % (6 on the grey base) |

Before (live 9 TNT + red drums): 0/3, phê 2.7. Now 2/3, phê 4.0. gate.js best-3 89 % shortcut: no tester found or used it (all used 11 TNT in 2 waves). Lead condition (≥ 2/3, phê ≥ 3.7) met → r3 goes live.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 4.0/5
