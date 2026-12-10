# L44 Glass Spine (Super Hard), AI testers 09/12 at 26 TNT, ws-level build (sources 393792ee5cd9)

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| x1 | **win** 86 %, 22/26 TNT, 3 waves | — | — | 4 |
| x2 | **win** 86 % (near-win), 26/26, 4 waves | — | — | 4 |
| x3 | lose 81 % ("SO CLOSE"), 26/26, 5 waves | lose 75 % | lose 78 % | 3 |

First try 2/3 at 26: too easy for SH (25–35 %). Every loss a near-miss (75–81 %). Fail lines read as conflicting ("more blasts, not more TNT" vs "aim LOW") → for Feel/UI.
Bots (casual / expert first try): 26 10/10·10/10, 25 7/10·10/10, 24 6/10·10/10, 23 7/10·0/10, 22 4/10·0/10; bot losses below 26 include far ones (38–39 %) from under-blasting, not seen in AI testers.
Lead card: TNT 24 if testers win ≥ 2/3 at 26 → set 24 (x1 used 22, x2 needed 26). Expected ~1/3 for players.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5

## Round 2: AI testers 09/12 at 24 TNT (build sources 03cf44213dc0 / fixed)

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| k1 | lose 23 % (TNT spread on podium/glass) | lose 78 % | lose 82 % | 3 |
| k2 | lose 28 % | lose 81 % | lose 76 % | 4 |
| k3 | lose 82 % ("3 % short") | **win** 85 % | — | 4 |

First try 0/3 at 24, and two first-try losses are FAR (23 %, 28 %): too hard. At 26 it was 2/3. Players learn "hit the core, several waves" by run 2, then miss by 3–9 %.
4-round limit reached. Recommendation: 25 TNT (between 24 = 0/3 and 26 = 2/3), then park.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.7/5

## Round 3: AI testers 09/12 at 25 TNT, new look (core shown on the street face, Level Art next 843942f, physics unchanged)

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| m1 | lose 82.7 % (tower fell wave 3) | lose 68 % | lose 82–83 % | 3 |
| m2 | lose 76 % (tower fell wave 2) | lose 79 % | lose 82 % | 3 |
| m3 | lose 25 % (tower never fell) | lose 16 % | lose 15 % | 1.5 |

First try 0/3 at 25 (SH band 25–35 %). Two near misses (76–83 %), one far (25 %).
Core: all three saw the dark strip before the first blast, all first bombed it at mid height (wasted). The lose line
("Hit the core low, at the ground floor…", lane D ftip) reached the card for all three and fixed the plan for m1/m2.
m3 opened the podium, found a grey block inside, could not tell if it was the core, ~20 TNT only chipped it: no damage feedback.
Side towers: low TNT/% payoff, decide the last 3–9 %. Bugs seen (Feel): after /retry the game sat in "build" and ignored taps or fired wave 1 by itself.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.5/5

## Round 4 (core rule, Lead 09/12 option a): AI testers at 24 TNT, rcKeep flag build a2a8e37 (stages NOT visible yet)

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| c1 | lose 81 % (tower fell wave 2) | lose 51 % | lose 16 % | 2.5 |
| c2 | lose 15 % | lose 17 % | lose 17 % | 2 |
| c3 | lose 20 % | lose 18 % | lose 75–76 % (tower fell wave 4) | 3 |

First try 0/3; all three: "the core never looked damaged", so blasts on it felt wasted.
Root cause found after this run (probe via window.__laneD.rc()): layer7 ALREADY keeps the core damage between blasts (it sets hp0 = hp
after each hit, so the v10 restore restores the damaged hp; Feel's "heals every BLAST" was the hp0 read, not the hp). What was broken is
the SIGHT: v14 rcStage reads 1 - hp/hp0 = this blast's share only (<= 1/3), so stage 1 at most and on core members hidden behind the
glass, never on the street strip players look at. Fix (lane D, L.rcKeep = core7 + hrc, L44 only): stage reads the whole layer7 hp;
the same v14 stages also go on the Level Art spine strip. Probe: 2 blasts on the street core column -> hp 200 -> 133 -> 67, stage 1 -> 2,
rebar shows on the strip (docs/level/L44-core-stages-before-after.png). Next: 3 AI testers on that build.

## Round 5: AI testers 09/12 at 25 TNT, core stages visible (next with 2bf2d92), compare with round 3 (25 TNT, no stages: 0/3, 83/76/25 %)

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| d1 | lose 17 % | lose 16 % | lose 70 % (tower fell wave 3) | 2 |
| d2 | lose 9 % | lose 26 % | lose 75 % (tower fell wave 5) | 3 |
| d3 | lose 17 % | lose 72 % (tower fell wave 4) | lose 16 % | 2 |
(+ one 24 TNT tester before a container restart: lose 74 %, 84 %, 71 %, phê 3)

First try 0/3 again, and all three first losses FAR (9–17 %). Every player first bombs the dark spine at floors 2–6: +0 %. Only TNT at ground
level (podium core + columns) counts, and only from a rotated view; the tower then drops in one blast (+50–57 %) and 25 TNT leaves too little for
the side annexes (last 4–7 TNT: +1–13 %). Stages: d2 saw cracks then rebar and aimed at them ("best moment"); d1/d3 saw nothing (their TNT
never reached the core); all: the marks are small at phone size.
Read: the stages work where the core is hit, but the level teaches "the spine" (Level Art strip up the whole tower) while only its ground
storey counts. Rec (Lead): strip = ground + podium storeys only, or the upper strip reads as armour; bigger stage marks (Level Art);
TNT stays 25, parked (rounds spent).

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.3/5

## Round 6 (final): AI testers 10/12 at 25 TNT, strip on the podium only (Level Art 638ad59) + core marks x1.8 (3c984d5)

| Player | Run 1 | Run 2 | Run 3 | Phê |
|---|---|---|---|---|
| f1 | lose 67 % (tower fell wave 4) | lose 83 % | lose 22 % | 3 |
| f2 | lose 12 % | lose 80 % | lose 73 % | 3 |
| f3 | lose 59 % (tower fell wave 4) | lose 75 % | lose 81 % | 3 |

First try 0/3; first losses 67, 59 % (round 5: 9–17 %) and one far (12 %). Phê 2.3 -> 3. Players now go for the ground core (podium strip),
the tower drops after 3–4 core blasts, and the loss is the cleanup: side towers + rubble taps that place nothing, 3–5 % short.
Marks: one player read the rebar stump and aimed by it; two still needed to zoom; the % stays flat (9-12 %) until the drop.
Over 4 rounds at 24–25 TNT: 0/12 first tries; at 26 (round 1, healing-look core): 2/3. Rec: 26 TNT (SH band 25–35 %), then park.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3/5

Lead 10/12: 26 TNT approved (SH band; losses now come from cleanup = the right kind). Parked.

## AI tester 10/12 — live on next f852714 (26 TNT, rcKeep)
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b | thua | 23 | 26/26,3w | 2 | lost all 3 (23,17,68); tower floats on core after base gone; core shrugs 11 TNT |
| c | thua | 17 | 26/26,4w | 2 | lost all 3 (17,70,77); tower floats on columns after podium gone; core blocks shrug 14 TNT |
| a | thua | 20 | 26/26,3w | 3 | lost all 3 (20,80,80); glass-only waves; wings grind; tower froze leaning |

TỔNG: người 3 · thắng lần đầu 0/3 · phê 2.3/5

## AI tester 10/12 — r1 (19a72b5): podium 1 storey, wings 2 storeys
| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b | thua | 13 | 26/26,3w | 4 | glass only; won run2 86 (podium then core 6 TNT) |
| c | thua | 23 | 26/26,5w | 3 | core ground hidden by podium; won run2 87 |
| a | thua | 17 | 26/26,3w | 2 | lost all 3 (17,77,47); floats on 2-3 columns several waves |

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.0/5 (trước 2,3) · 2/3 thắng ở lần 2 · bot casual 0/10, spread 0/10 (25 %)

## AI tester 10/12 — lvlegs (Level Art ws-lvart 25d605c, `?lvlegs=1`: readable core feet) on ws-level r1 (play.js, 3 players, first-time, up to 3 runs)

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| a | thua | 68 | 26/26,3w | 3 | first blast only glass (6 %); annex frames read indestructible; then 77, 77 |
| b | thua | 17 | 26/26,3w | 3 | spread up the tower useless; run 2 84.7 % near-miss, run 3 win 87.8 % |
| c | thua | 14 | 26/26,4w | 3 | tower stands on one thin core column for waves; run 3 83 % near-miss |

Same as r1 (0/3, phê 3.0): readable feet alone do not lift first try. Shared notes: the first blast only strips glass and feels like a dud; the podium hides the ground floor; annexes eat the last ~8 %; retry left the game stuck in "build" (UI, not level).

TỔNG: người 3 · thắng lần đầu 0/3 · phê 3.0/5
