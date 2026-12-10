# 35 Grand Stage · AI testers (r1, TNT 23, default build, play.js with cards)

| # | Persona | Result | % | TNT used | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | lose (blue) | 66 | 17/23 | 3 | 3 | wave 1: 5 TNT on the opera colonnade = 7 % (dud); tower fell sideways onto the blue clock tower (53 %) though charged on the open side |
| 2 | impatient | lose (pct) | 51 | 23/23 | 3 | 3 | wave 1: 8 TNT on the opera front = 10 % (dud); tower never charged: learned it was the target from the loss card |
| 3 | thrifty | lose (blue) | 44 | 11/23 | 3 | 2 | 2 waves on the opera ground floor +5 % each (upper floors on stubs); tower fell onto a blue (47 %) |

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.7/5
Lead bar (H): ~1/3 first-try wins, losses close (70–84 %): **not met** (0/3; losses 66/51/44, two on the blue keeps).
Causes (layout, not TNT count): the opera house eats TNT for ~5–10 % a wave; the 22 m tower sits between blue keeps and its fall direction is unreadable; the big drop (§8) never comes (bots: largest wave ≈ 30 %).
Bots at TNT 23: casual 3/10, losses 60–88 %. Kept at TNT 23 per Lead ("không đạt thì để 35 ở 23 TNT và dừng").

## r3 (WIP ?wip=1 only, Lead 10/12 last layout round): keeps to the front corners (±16, z 13), lobby F stiff-tip, tower A + R/F/D unchanged; TNT 22

Machine (check-r3-tnt22.txt + ws-level gate.js r3 @24: spread 95 % OK): casual 6/10 (band 30–50), losses 64/79/81/83, gate 3 35 % ✓, gate 4 100 % ✗, §8 big collapse 29–30 % on bot wins ✗ (a planned R 4 + A 2 blast = 85 %).
Probe: side fall of the tower = 0 keep damage (was the 53/47 % losses); 2 TNT on the lobby drop it whole (28.7 %).

| # | Persona | Result | % | TNT used | Waves | Phê | Notes |
|---|---|---|---|---|---|---|---|
| 1 | general | win | 91 | 22/22 | 4 | 3 | wave 1 lobby + tower = 62 %; waves 2–3 on the auditorium +6 % each (dud) |
| 2 | impatient | win | 85.5 | 19/22 | 3 | 3 | tower base hidden from the opening camera; tower drop 47 → 86 % |
| 3 | thrifty | win | 86 | 18/22 | 6 | 3 | auditorium ground floor blown 3 waves, roof shell stands (dud); tower drop 44 → 77 % |

TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.0/5
Lead bar (H ~1/3 first try, losses 70–84, phê ≥ 3.7): **not met** (3/3, phê 3.0). Fixed: blue-keep losses (0/3 now), lobby dud. Left: auditorium R grinds (roof shell stands on stubs), the tower's base hides behind R from the opening camera, no big drop for players who chip.
Lead rule: stop; live 35 kept (TNT 24, old layout).
