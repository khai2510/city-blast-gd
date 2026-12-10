# L4 Lighthouse · lane C tune (Lead 10/12: "not like L3", phê ≥ 3.7; surroundings only, hero unchanged, no new assets)
Owner of the data: lane D (wslv-lane-d.js loads after lane C) → the round ships as a ?wip=1 diff for Level D to commit; lane C measures.

## Live (next 9aa7cfc, TNT 12) · 3 fresh players L3 → L4
| # | Persona | L4 first try | TNT | Waves | Fun | Samey vs L3 | Note |
|---|---|---|---|---|---|---|---|
| 1 | general | win 93 % | 7/12 | 1 | 2–3 | yes | one charge per stilt set, one blast, done |
| 2 | impatient | win 98 % | 11/12 | 1 | 3 | partly | looks different (lighthouse), plays the same |
| 3 | thrifty | win 98 % | 10/12 | 2 | 3 | partly | two small houses hidden behind the towers |
TỔNG: người 3 · thắng lần đầu 3/3 · phê 2.8/5 · samey 2/3 · used 58/92/83 %
All 3 asked for the same thing: make toppling the lighthouse the move, with less TNT than "one charge per leg".

## r1 trials (probe, lighthouse charged on x−, falls towards −x)
- ore bins B/C in the fall line (end to end / side by side): only the first is hit (38.8 / 32.9 %), bins do not chain.
- bath houses E/F in the fall line (+ shove 3): only E falls (41.9 %); no 2-step domino with these pieces.
- picked: one bath house E in the fall line (3, −8), F out front (−9, 5), bins back (−14, −19) / (−2, −20); TNT 12 → 9 (topple 2 + F 2 + B 2 + C 2 = 8 vs 10 without the topple).
Bots (check-laneC-r1.txt): casual 10/10, used 83 %, big collapse 53–99 %, best-3 51 %, half 43 %, layout ≠ L3/L5 (0 %).

## r1 testers (TNT 9: E in the fall line, F front, bins back)
| # | Persona | L4 first try | Retry | Fun | Samey | Note |
|---|---|---|---|---|---|---|
| 1 | general | lose 74.4 % | win 97.7 % | 3.5 | partly | "plays different: 9 TNT, 2 waves, placement matters"; best: lighthouse onto the yellow tower (51 % in wave 1) |
| 2 | impatient | lose 51 %, 75 % | win 96 % (3rd) | 3 | partly | bins hidden behind the green tower from the opening camera |
| 3 | thrifty | lose 74 % | win 97 % | 3 | partly | green tower with 1 charge stood; hint points at the already-fallen lighthouse |
TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.2/5 · samey 1.5/3 (live 2/3)

## r2 (TNT 10; bins + yellow house forward-left so the bins show; E kept in the fall line)
| # | Persona | L4 first try | Retry | Fun | Samey | Note |
|---|---|---|---|---|---|---|
| 1 | general | lose 58.2 % | win 96.7 % | 3 | partly | the tall yellow house's stilts now hide behind the two bins |
| 2 | impatient | lose 56 %, 58 % | win 97.5 % (3rd) | 3 | partly | same hidden legs; loss hint points at the lighthouse |
Tester 3 skipped (same failure twice). TỔNG: người 2 · thắng lần đầu 0/2 · phê 3.0/5 · samey 1/2

## Verdict: 2 rounds used, bar not met (phê ≥ 3.7). Keep live L4 (lane D r1: 3/3, phê 2.8, samey 2/3).
- What worked: the topple-onto-a-neighbour cut reads as "not L3" (5 of 5 testers: "partly", none "yes"; "placement matters").
- What failed: every rearrangement hid some legs from the fixed 3/4 opening camera (r1 the bins, r2 the yellow house), and the loss hint "Two nearby legs topple the lighthouse" points at the hero even when another building is left. 9–10 TNT with 5 buildings left no slack for one hidden building.
- For a 3rd try (lane D / Lead): keep E in the fall line, put the other three in one row along the camera's left edge (nothing behind anything), TNT 11; the ftip should name "every building" not only the lighthouse (text change = Lead's call).
- laneC-r1-lane-d.diff = the r1 ?wip=1 block for wslv-lane-d.js (not sent for commit: the round did not pass).
