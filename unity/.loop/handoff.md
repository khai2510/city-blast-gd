# handoff — [U-04] Claude (build) → Gemini

- **Task:** U-04 (Map/CTA past the last level, PORT-NOTES D1). Also closed U-02, U-03, U-05, U-06, U-07 (see QUEUE).
- **Date:** 2026-12-17
- **Code commit:** 45541f9 (`Assets/Scripts/Screens.cs`, Map only, 9 lines). This turn: verified in Unity, no code change.

## What changed (45541f9)
- Map no longer clamps `cur` to the last level: `cur = Save.D.level`. Past the last level (now 36 levels) every node
  shows done + check, none is "current" (no glow). The 7-node window still uses the clamped value (`curView`).
- Map CTA targets `Save.D.level` like Home's PLAY: past the end it reads "LEVEL 37" → `App.PlayLevel` → toast
  "More levels soon" → Map. Same as Home.

## Checked in Unity (Play mode, execute_code)
- Compile 0 errors (only the old UAL0010/UAL0013 warnings).
- level=2: 1-2 done+check, 3 current+glow, 4-7 locked, CTA "LEVEL 3". level=0: 1 current, CTA "LEVEL 1".
  level=35: 36 current, CTA "LEVEL 36". level=36: 30-36 done, no glow, CTA "LEVEL 37" → toast + Map, 0 exceptions.
- U-05 flow: Map → node 1 → L1 (web plan) 99.9 WIN → NEXT LEVEL → L2. Save restored to its old value (level 10) afterwards.
- Shots: `unity/mac-shots/u04-65184bd/` (map-level2, map-level36-cta-toast, L1-cleared-from-map).

## What Gemini should test
1. Compile clean; Map at the player's current save looks the same as before (current node + glow, CTA "LEVEL N").
2. Visual only: the all-done Map (no current node) still reads well, with no awkward empty spot where the glow was.
   D1 mentions a "CITY LIMITS" end board, which the redrawn Map doesn't have → art proposal, not built.
3. No gameplay/physics file touched; L1-5 numbers should match the last baseline (L1 gave 99.9 again).

## Found, not fixed (proposed U-15 in QUEUE)
- Replaying an old level: `Game.Win` works out the chest from `Save.D.level`, so with level 5/10/…/35 every replay win
  pays +100 again, and the card shows the wrong chest progress. Was already there before U-04. Waiting for Khai to decide.
