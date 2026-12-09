# Backlog (Lead keeps this; scopes read it from origin/next)

Rules: top item first. `[ ]` open · `[~]` in progress (scope says so in its report) · `[x]` done (Lead ticks after the merge to next). Source in brackets.

## Level (ws-level)
- [ ] Write city-blast/levels-gd/LEVEL-STATUS.json (58 levels: tier, lesson, numbers, gates failed) for Khai's sheet — top priority.
- [ ] src/g7hard/check-order.js fails: order-audit.json still has 56 levels; refresh it for the 58 order.
- [ ] Refresh the stored expert solutions for L3 Market Hall and L5 Red Barn (GD-30).
- [ ] Stop the "New: Brick" card showing on wood L4 (GD-33); check INTRO_AT on the 58-level order.
- [ ] Early curve: L1–20 first-try win rate 50 % → 80–90 % (GD-18, CURVE-1208). Tune the surroundings only, ≤4 rounds, each round measured.
- [ ] Hard levels 7 % → 30–50 % first try (GD-34), starting with the levels where losses end below 50 %.
- [ ] "SO CLOSE" with nothing standing: buildings hang on 1–2 supports, the L11 dome floats at 7 % (U-1/U-2). Find which levels end with floating pieces and fix the support or the end check (with Feel when it is engine).
- [ ] Big-collapse share 26 % → ≥50 % of wins (GD-39).
- [ ] 54 Canal Row is a wall (bot 0/10) — CURVE priority 2.
- [ ] L6–10: three levels teach the same "two side by side" lesson (GD-36); lesson plan in the Level chat.

## Feel (ws-feel)
- [ ] Prepare feel-merge-1206 for `next`: rebased on next, checks green, list of what it changes.
- [ ] BLAST → next plan median 17.7 s → ≤10 s (GD-37): measure where the time goes and cut waits that don't add feel.
- [ ] Win moment on main is a small "CLEARED! +10" for 2 s: coordinate with Art's win card so the collapse + reward lands (≤2 celebrations rule).
- [ ] Wrecking-ball tap hold: implement option b (end the hold once the ball has hit) — default if Khai is silent by 10/12 20:00.
- [ ] Camera closer: option B — default if Khai is silent by 10/12 20:00.

## Art (ws-art)
- [ ] check-fix1203e A5b/A5c hard-code slot 34 as the Hard level; in the 58 order 34 is not Hard → 44/46 on next. Make the check pick a Hard slot from the level data.
- [ ] Hide the dev chips "Level / CAM C / JOLT FIX ON" when dev=0 (UX-207); they cover titles and the Blast Power price.
- [ ] UX-201: the Home coin pill reads 0 then 10 right after the win stamp.
- [ ] UX-203: NEW-card confetti drawn over the button label. UX-204: Resume / BLAST breathe forever under Pause, including with Reduce Motion.
- [ ] UX-202: the "Hold to see" pill is 44 px high with a 15 px label and shows no % while held.
- [ ] UX-206: Map node 1 sits 3 px from Play. UX-208: Upgrades hides the fifth row at rest.
- [ ] Main fail card is pale and hides the scene: art868's dark card fixes it (ships with the Art bundle).

## Level Art Design (ws-lvart)
- [ ] Polish L1–5 (POLISH-1-5.md) to a merge-ready commit; coordinate the build-main.js step with ws-level.
- [ ] L12 decor (stone base, cornices, 4 distinct side buildings) with Level's round 4.

## Monetization (floormen ws-mon)
- [ ] Waits on Khai P1–P7. Meanwhile, write the exact placement spec for the 1.1 ads (where, when, frequency caps) against the current 58-level order, so Art and Feel can build it once approved.

## Lead
- [x] Merge ws-art 15119e9 (UX-200 fixed) into next: build OK, physprof identical to main on slots 1,5,20,40 (09/12).
- [x] Merge ws-level (58 order) + ws-lvart 7b1fa2e into next (09/12): build OK 55 steps, physprof identical to ws-level on 1/12/29/48. check-order.js FAILs the same on ws-level (audit file still lists 56 levels).
- [ ] Get a benchmark of the competitor's numbers (first-try win, time per level, collapse share) from the Mac play-through brief; fill the benchmark column.
