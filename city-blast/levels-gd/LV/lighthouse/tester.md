# Tester AI · slot 4 Lighthouse (lane A, 09/12, play.js, clean build ws-lv-a, round 4, 13 TNT)

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 96 | 10/13 | 2 | easy | 4 | lighthouse collapsing after leg TNT |
| 2 | win | 99 | 13/13 | 4 | ok | 4 | mid-height TNT only half-breaks towers |
| 3 | win | 97 | 11/13 | 2 | easy | 4 | camera turn showed the second house |
| 4 | win | 99 | 13/13 | 3 | ok | 4 | 2 TNT jumped 56 → 99 % |
| 5 | win | 98 | 9/13 | 2 | easy | 3 | some taps placed nothing (UI) |
First try 5/5 (band 80–90 %, upper side). TNT used on wins 69–100 %.

(round 4 total: 5 people, 5/5 first try, phê 3.8)

# Round 5 (10/12): lighthouse pair reach 1.6 -> 2.6, "spread" testers (Lead: all TNT spread over every building, one blast)

Why: a new tester on next f852714 lost 3/3 (35/74/74 %): spread players rarely put 2 TNT on side-by-side lighthouse legs.

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 96 | 13/13 | 1 | easy | 4 | split 2/2/3/2/4, 4 on the lighthouse front legs; one big chain |
| 2 | win | 98 | 13/13 | 1 | easy | 4 | 4 on the lighthouse; "double-tap" hint bubble covered its legs (UI) |
| 3 | lose | 40 | 13/13 | 1 | unfair | 2 | placed from the turned view: 2 on far-apart lighthouse legs (orange bath house hides the rest); tip "Two nearby legs topple the lighthouse." read as fair |

Probe, 8 seeded random-face spread plans of 13 TNT: wins 4/8 -> 8/8. Bot spread gate (ws-level gate.js): 98 % before, 100 % after (EASY, side gate, not blocking).
Lead target "spread testers win first try >= 2/3": 2/3.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.3/5

# New-player run (lane A, 10/12: first-time-player session L1->L6 in order, next 1a07ea6, fixed play.js; 3 fresh players: casual / careful / impatient; seconds include the tester's thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 2 | 13/13 | 81 | 3 |
| careful | yes (89.7 %) | 1 | 1 | 11/13 | 87 | 4 |
| impatient | yes | 1 | 3 | 13/13 | 96 | 3 |
Confusing: each camera angle hides one building (back house at the start, a tower behind the lighthouse after rotating); the lighthouse base survived 3 TNT; leftover bits cost extra blasts.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.3/5

# Re-test 10/12 on next 99b0d4e (lane D r1 live: 12 TNT), 3 fresh players who cleared L1-3
| Player | First try | Blasts | TNT | Seconds | % per blast | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 11/12 | 65 | 98.9 | 3 |
| careful | yes | 2 | 12/12 | 125 | 45 → 94 | 4 |
| impatient | yes | 3 | 12/12 | 122 | 66 → 72 → 93 | 4 |
Where the short blasts came from (no losses): 1 TNT on one leg of a 4-legged building leaves it standing (green tower leaning, both stilt houses) (2/3); the two middle stilt houses overlap on screen, so taps go to the wrong house's legs (2/3); the impatient player skipped the small houses in blast 1. The yellow tower falls from 1 TNT while the look-alike green one does not ("felt random").
Casual: "looks scary, plays easy, no real puzzle". 85 % target only visible during a blast (3/3).
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

# Re-test 10/12 on next cd24fec with &fx1275=1 (dust puff + x1.8 scorch + small camera kick when one charge kills a leg and the building stays up), 3 fresh players; each put ONE TNT on a single leg in blast 1
| Player | First try | % per blast | TNT | Phê | Did the single TNT read as "something happened"? |
|---|---|---|---|---|---|
| casual | win | 52 → 98 | 12/12 | 4 | yes: green tower lost the leg and leaned ("I could tell it was hurt") |
| careful | win | 44 → 98 | 12/12 | 4 | kind of: yellow tower straight on 3 legs, dark patch ("only if you look for it") |
| impatient | lose 75, win 99 on retry | 32 → 75 · 74 → 99 | 12/12 | 3 | barely: lighthouse unmoved, scorch + 2 chips ("felt like that TNT was wasted") |
Reads only where the lost leg makes the building lean; camera kick not seen in any run (stills / slow container).
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5
