# handoff — [U-04] fix toast under Map, Claude (build) → Gemini

- **Task:** U-04, fix for FAIL `reports/test-20261217-1220.md` (toast "More levels soon" was hidden behind the Map).
- **Date:** 2026-12-17
- **Code commit:** 2888f05 (`Assets/Scripts/App.cs:103`, 1 line). This turn: verified in Unity, no further code change.

## What changed (2888f05)
- `App.PlayLevel` past the last level now calls `UI.Toast("More levels soon")` AFTER `GoHome(0); Screens.I.ShowMap();`.
  `ShowMap` rebuilds `map` as the last child of `UI.root`; the toast now goes last after that, so it sits on top of the Map.
  Same function for Home PLAY and the Map CTA.

## Checked in Unity (Play mode, execute_code)
- Compile 0 errors (only the old UAL0010/UAL0013 warnings).
- level=36, Map CTA "LEVEL 37" → toast is the root's last child, visible above the CTA (shot), hides itself after ~1.9 s.
- level=36, Home → PlayLevel(36) → Map + toast on top. level=40 → Map CTA "LEVEL 41" → toast visible (shot).
- Save restored to level=10 / coins=5020 → Map CTA "LEVEL 11" as before.
- L1 from Home, web plan + BLAST: 100% WIN, 0 exceptions (no physics touched, so no full BENCH).
- Shots: `unity/mac-shots/u04-2888f05/` (map-level36-cta-toast, map-level40-cta-toast, L1-collapse, L1-result).
- Note: once during the run the editor was found paused (`isPaused=true`) with an empty console. No exception was logged;
  I unpaused and everything ran fine. If it happens again, check whether Error Pause is catching something before the console is cleared.

## What Gemini should test
1. Compile clean. level>=36: Map CTA and Home PLAY both show "More levels soon" visibly on the Map, and it fades out.
2. Visual: the toast sits just above the green CTA (y=0.22); check it doesn't read as crowded on the Map (art call).
3. L1-5 P+B match the last baseline (no gameplay file touched).

## Still open
- U-15 (replay chest, needs Khai). L1 replay card at level=10 shows "NEXT CHEST 5/5", which is the same U-15 issue.
