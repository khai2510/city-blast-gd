# L39 Sky Steps (Boss), AI testers 09/12, ws-level build (sources 83b0dcee08ac), 8 TNT, no change

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| s1 | lose 45 % (blue building hit 20 %) | **win** 93 % | — | 4 |
| s2 | **win** 92 %, 4/8 TNT, 1 wave | — | — | 3 ("too easy") |
| s3 | lose 45 % (blue hit) | lose 49 % (steel tower did not fall) | lose 48 % | 3 |

First try 1/3: inside the Boss band (25–35 %). But the losses are FAR (45–49 %): the blue-building loss comes early, and the steel tower ("hit more legs, one TNT each") is hard to read; with 8 TNT for three buildings a wrong split leaves the steel standing.
Phê 3.3 (< 4). No TNT change (monument under 20 TNT, parked per Lead). Look fix candidate: make the steel legs readable (which legs are cut).

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.3/5

## Round 2: AI testers 09/12, striped steel legs (Level Art, next 0fbce10, physics unchanged), 8 TNT

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| s1 | lose 51 % (steel stood, 2 TNT on its legs) | lose 45 % (dud) | lose 76 % (blue hit 20 %) | 3 |
| s2 | **win** 85.3 %, 5/8 TNT, 1 real wave | — | — | 4 |
| s3 | lose 55 % (steel stood) | lose 28 % (taps went to the wooden tower in front) | **win** 92 % | 3.5 |

First try 1/3 (Boss band 25–35 %), same as round 1. Losses still far (51 %, 55 %; round 1 45–49 %).
Stripes: all three found the legs at once and aimed there (helped). Still unreadable: how many legs, which are cut (cut and standing look the same, rubble hides them).
Feel items: tap on overlapping buildings goes to the front one, removing a TNT by tap often misses or adds one, win at exactly 85 % only shows after the next BLAST press.

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.5/5

## Round 3: AI testers 09/12, concrete pads under the steel legs (Level Art b8b5d2a, next da507d7, physics unchanged), 8 TNT

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| e1 | lose 86 % (blue hit 12 %) | lose 33 % (blue hit 20 %) | **win** 91 % | 3.5 |
| e2 | lose 52 % (steel stood) | **win** 97 %, 1 wave | — | 4 |
| e3 | lose 46 % (steel stood) | lose 77 % | **win** 93 % | 4 |

First try 0/3 (round 1–2: 1/3; Boss band 25–35 %). Phê 3.3 → 3.5 → 3.8. Everyone wins by run 2–3 once the lose line "one TNT each" lands.
Pads: nobody noticed an empty pad after a cut (dust / rubble cover the base; the legs are ~40 px apart and overlap). The stripes still
help aiming. Loss causes: steel stood (2 TNT on the same front legs), blue hit by the glass tower.
Read: in band within noise (0–1/3 over 9 first tries = 2/9 = 22 %); losses now mostly near or "blue", not far. No level change; parked.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.8/5

## AI tester 10/12 — live on next f852714 (spread-gate check)
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b | thua | 44 | 4/8,1w | 3 | tower fell onto blue; won run2 85.3 |
| a | thua | 47 | 8/8,2w | 4 | steel frame stands after walls gone; won run2 95 one TNT per leg |
| c | thua | 50 | 8/8,1w | 3 | steel legs hidden from default view; won run3 one per leg |

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.3/5

## AI tester 10/12 — last round: steel grid 3x2, steel legs front row (bc37355) + lvart c4a5e1c stripes
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c | thắng | 97.9 | 4/8,1w | 3 | easy with half TNT; no win screen |
| b | thắng | 92 | 8/8,2w | 4 | dark frame stands after w1; cleanup |
| a | thua | 81 | 8/8,2w | 3 | so close; then blue hits; fall direction unclear |

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.3/5 · bot casual 5/10 (thua ~45 %)

# Re-test (lane A measure for Level, 10/12, next bf3e178 with fixed play.js; no tap placed more than 1 TNT)
bots.js spread 3/3, 100 %
| Run | First try | % / target | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| careful | lose | 60 / 85 | 8/8 | 1 | unfair | 2 | lost on blue damage 24 % (max 5): the skyscraper drops onto the blue building at its base |
| spread | lose | 47 / 85 | 8/8 | 1 | unfair | 1 | blue 28 % |
| impatient | lose | 42 / 85 | 8/8 | 1 | hard | 2 | blue safe, 43 points short; tip 'Steel is tough. Hit more legs' |
Losses far, not close; the blue building sits in the tower's footprint and the 5 % rule is only shown on failing.
TỔNG: người 3 · thắng lần đầu 0/3 · phê 1.7/5
