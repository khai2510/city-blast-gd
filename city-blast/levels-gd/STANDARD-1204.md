# Level standard 04/12 (Khai)

Khai, 04/12, in the Level Design chat. This standard replaces the first-try win bands of `docs/GAME-DESIGN-CHECKLIST.md` §3 for City Blast levels.
The Lead records it in 02_decisions.

## 1. Bands per tier

| Tier | First-try win | TNT used on a win | Minimum TNT |
|---|---|---|---|
| Easy / Normal (and teach, relief) | **80–90 %** | **70–80 %** (20–30 % left) | **10** |
| Hard | **30–50 %** | **about 90 %** | **10** |
| Super Hard / Boss | **25–35 %** | **about 90 %** | **10** |

The old rules still apply: no two Hard levels in a row; a relief level after each Hard or Boss; change one lever at a time and measure again.

## 2. The buildings

- A level only works if it gives a sense of breaking apart and blowing up. That needs at least 10 TNT **and** massive buildings.
- The layout is strategic and architectural: straight lines, right angles, symmetry, or another clear order. Buildings are never placed at random.
- This builds on D-blast-SIDEARCH (04/12) and D-blast-HERO-MONUMENT.

## 3. Open questions for Khai

1. Does the 10-TNT minimum also apply to tutorial levels 1–3? Slot 1 has 4 TNT and slot 3 has 6, by the tutorial bars and D-blast-O23.
2. Is "win rate" the first-try win rate? This file assumes it is.
3. Does Boss share the Super Hard band?

## 4. Measured against the bands on 04/12

Data: the 3 WS-BOT3 bots, plus the human testers where 5 or more people played.

- Easy/Normal: 33 of 43 levels are too easy (everyone wins on the first try), 8 are too hard, 2 are in the band.
- Hard: 3 of 7 are in the band.
- Super Hard/Boss: none of the 6 is in the band.
- 14 levels have fewer than 10 TNT: 1, 3, 10, 11, 24, 26, 29, 35, 37, 49, 51, 52, 53, 55.

The bot estimate is coarse: 3 runs give steps of 0/20/30/50/70/80/100 %. Before tuning, measure each level 15–20 times with varied casual players.
