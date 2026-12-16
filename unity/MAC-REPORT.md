# Mac test report — bdac7d0

## Decision (Khai, 2026-12-16)

- **Keep Unity's own physics (PhysX) as it is.** Do not try to match Rapier 1:1; web % is a reference, not a target.
- **Adopt all 36 levels now.** `Resources/Levels/L01–L36.json` exported from the current web build (L01–L05 unchanged,
  byte-identical). Difficulty gets re-tuned later in Unity, level by level.
- Known gaps for later: `layer7` (L18) not in Unity; cylinders (L18, L25–L28, L34) are boxes; the web's own P plan does not
  win on L7, L13–L19, L25, L27 even on the web, so P + B is not a check there.

- **Date:** 2026-12-16 (14:20–14:31, ICT)
- **Unity:** 6000.7.0f1 (ea2b73bb28cf), Apple Silicon, Metal, Built-in pipeline
- **Commit tested:** `bdac7d0` (`ws-unity`)
- **How:** MCP for Unity was **not connected** for this project (no server on 127.0.0.1:8080, no UnityMCP entry for this repo),
  so the round was done by driving the Editor UI directly and reading `unity/CityBlastU/Logs/Editor.log`.
  Game view: custom fixed resolution 1080x1920 portrait.
- **Code edits:** none.

## Round 2: all-levels run via MCP (2026-12-16 18:45–19:05, partial)

Driven through MCP for Unity (`execute_code`: `App.PlayLevel(i, retry)`, then the game's own `PlacePlan` + `Blast`), Spring mode,
editor in the background (~10 fps, physics still 1/60 per step, so % is valid, fps is not). Result from `[analytics] level_end`.
Stopped at L15: a script recompile in the editor (not from this run) exited Play mode and the MCP bridge dropped.

| Lv | Unity (P + B) | Web (P plan) | | Lv | Unity (P + B) | Web (P plan) |
|---|---|---|---|---|---|---|
| 1 | 88.5 % WIN | 97.0 % | | 8 | **83.7 % LOSE** | 88.9 % |
| 2 | 95.5 % WIN | 93.9 % | | 9 | **84.2 %, wave 1 short → wave 2** | 88.5 % |
| 3 | 92.4 % WIN | 91.1 % | | 10 | 97.6 % WIN | 96.1 % |
| 4 | 90.0 % WIN | 98.6 % | | 11 | 93.7 % WIN | 97.3 % |
| 5 | 93.6 % WIN | 98.2 % | | 12 | 92.7 % WIN | 85.7 % |
| 6 | 90.7 % WIN | 91.4 % | | 13 | 92.6 % WIN | 58.2 % (web plan fails) |
| 7 | 97.7 % WIN | 51 % (web plan fails) | | 14 | **74.0 %, wave 1 short → wave 2** | 69.9 % LOSE |

L15–L36 (run 19:50–20:10, Enter Play Mode Options → Do not reload Domain enabled first):

| Lv | Unity (P + B) | Web (P plan) | | Lv | Unity (P + B) | Web (P plan) |
|---|---|---|---|---|---|---|
| 15 | **82.2 % LOSE** | 61.9 % | | 26 | **100 % LOSE (keep)** | 85.9 % |
| 16 | 85.8 % WIN | 59.8 % | | 27 | **98.1 % LOSE (keep)** | 76.2 % |
| 17 | **79.9 % LOSE** | 65.7 % | | 28 | 94.0 % WIN | 85.2 % |
| 18 | no web plan (0 TNT), not scored | — | | 29 | 94.4 % WIN | 96.4 % |
| 19 | **94.5 % LOSE (keep)** | 98.2 % collateral | | 30 | **78.6 % LOSE** (SH boss) | 95.1 % |
| 20 | **87.9 % LOSE (keep)** | 99.0 % | | 31 | 94.4 % WIN | 90.8 % |
| 21 | 94.7 % WIN | 95.9 % | | 32 | 95.7 % WIN | 85.3 % |
| 22 | 100 % WIN | 100 % | | 33 | **81.9 % LOSE** | 85.6 % |
| 23 | 96.8 % WIN | 97.7 % | | 34 | 96.4 % WIN | 100 % |
| 24 | **96.8 % LOSE (keep)** | 96.6 % | | 35 | **77.8 % LOSE** | 88.6 % |
| 25 | 91.8 % WIN | 94 % | | 36 | 96.7 % WIN | 98.6 % |

"(keep)" = score over 85 % but lost, i.e. the protected building took more than its limit (collateral). Every one of these
levels has keep bodies (L19, L20, L24, L26, L27); the web plan keeps them safe, PhysX does not.
No runtime exceptions in the log for the whole run.

**Totals, 36 levels, one wave of the web plan:** 22 WIN · 11 LOSE (5 of them collateral) · L9 and L14 need a 2nd wave · L18 no plan.

L1–L5 differ from round 1 (99.2 / 93.3 / 93.6 / 93.8 / 91.0) because the code changed since (c95d1cf +
local edits), and PhysX runs are not bit-identical.

## Compile

**0 errors.** 58 unique warnings from `Assets/Scripts` (no fix needed to compile). Grouped:

- `CS0618` obsolete API (6000.7):
  - `Boot.cs(11,17)`, `UIKit.cs(65,17)`: `Object.FindFirstObjectByType<T>()` is obsolete → use `FindAnyObjectByType`.
  - `Boot.cs(13,31) (13,64) (14,31) (14,63) (15,31) (15,71)`: `FindObjectsByType<T>(FindObjectsSortMode)` / `FindObjectsSortMode`
    are obsolete → use `FindObjectsByType<T>()` or `FindObjectsByType<T>(FindObjectsInactive)`.
- `CS0414` `CameraRig.cs(34,66)`: field `CameraRig.timberYaw` is assigned but its value is never used.
- `CS0162` unreachable code: `Screens.cs(241,17)`, `Screens.cs(288,13)`.
- `UAC1001` `Game.cs(22,26)`, `Sim.cs(61,26)`: field `L` of type `CityBlast.LevelData` is skipped by serialization (no `[Serializable]`).
- `UAL0010` / `UAL0013` (new 6000.7 analyzer: types with static fields need `AutoStaticsCleanup` or `NoAutoStaticsCleanup`):
  `App.cs` (9,18)(11,27); `AudioMan.cs` (12,18)(14,32); `Economy.cs` (17,25)(23,41)(73,25)(76,45)(92,25)(94,43); `Fx.cs` (9,18)(11,26);
  `Game.cs` (15,18)(27,32); `Hud.cs` (14,18)(16,27); `LevelData.cs` (45,18)(68,22); `Pointer.cs` (15,25)(17,34)(19,21);
  `Save.cs` (45,25)(49,32); `Screens.cs` (11,18)(13,31); `Services.cs` (56,18)(58,41)(71,25)(73..77); `UIKit.cs` (22,25)(24..28)(161,21/42/68).

No runtime exceptions or errors in the log during the whole session.

## Results, P + B, Spring mode (default)

% from the `[analytics] level_end` log line; overlay values read at the moments of the screenshots.

| Level | Unity result | Web | Bodies (before → peak) | Bonds before BLAST | Peak physics ms/step | fps |
|---|---|---|---|---|---|---|
| L1 | **99.2 % WIN**, 1 wave | 97.0 % | 84 → 123 | 178 / 178 | 1.00 | 59–60 |
| L2 | **93.3 % WIN**, 1 wave | 93.9 % | 290 → 305 | 676 / 676 | 1.55 | 59–60 |
| L3 | **93.6 % WIN**, 1 wave | 91.1 % | 264 → 283 | 625 / 625 | 1.34 | 59–60 |
| L4 | **93.8 % WIN**, 1 wave | 98.6 % | 280 → 297 | 597 / 597 | 1.24 | 59–60 |
| L5 | **91.0 % WIN**, 1 wave | 98.2 % | 262 → 262 | 583 / 583 | 1.70 | 59–60 |

Fragments reach the 60 cap in every collapse. Editor fps never dropped below 59 during collapses.

## Rigid mode (J)

Only L5 tested (out of time). **After J reloads L5 the tall tower collapses on its own before any TNT**: overlay right after the
reload showed `bonds 104 / 583 [Rigid, J]`, bodies 246, frags 59, tower already rubble, only the left block standing
(`L5-rigid-1-selfcollapse-before-blast.png`). P + B then gave 96 % CLEARED, which is meaningless since most of it fell under its
own weight. Rigid mode as written cannot hold the buildings up (load from `Joint.currentForce/currentTorque` breaks bonds at rest).

## README §5 checklist

| # | Check | Result |
|---|---|---|
| 1 | Unity version used | 6000.7.0f1 (ea2b73bb28cf), Apple Silicon |
| 2 | Project opens; Console compile errors | Opens. **0 errors**, 58 warnings (above) |
| 3 | Play: level 1 shows, camera eases in, HUD and debug overlay visible | Yes. Studio card → Home → L1. HUD (TNT card, Level pill, gear, 3 locked chips Lv.9/19/31, tip bubble), lesson ring + hand + "DOUBLE-TAP!", debug overlay visible. No BLAST button on L1 (until P places the plan) |
| 4 | Tap / click places a TNT on a post; BLAST fires it | Yes (P places, B fires). A replay of L1 by click placed TNT and fired |
| 5 | L1 P + B | **99.2 % WIN** (web 97 %) |
| 6 | L2 P + B | **93.3 % WIN** (web 93.9 %) |
| 7 | L3 / L4 / L5 P + B | **93.6 / 93.8 / 91.0 %, all WIN** (web 91.1 / 98.6 / 98.2 %) |
| 8 | Buildings stand still before BLAST (Spring) | Yes, `bonds a / b` equal in Plan on all 5 levels; no visible sag |
| 9 | Same with J (Rigid) | **Fails**: L5 self-collapses after J before BLAST (bonds 104/583). L1–L4 not tested |
| 10 | Editor fps and physics ms during the L2 collapse | 59–60 fps, physics 1.55 ms/step peak (0.30 ms idle) |
| 11 | Device fps | Not tested (no device build this round) |
| 12 | Collapse feel vs web | Looks plausible: posts go, buildings drop and pancake into rubble. L1 drops straight down (bonds 0/178 within 2.5 s). L4/L5 end ~5–7 points lower than web |
| 13 | Screenshots | `unity/mac-shots/bdac7d0/` (list below) |

## Observations

1. **First click into the Game view is swallowed** (it only focuses the view): PLAY on Home needed two clicks the first time.
   Editor-only, probably harmless.
2. **Home "LEVEL n" crane sign:** the green sign board under "LEVEL n" is empty (text sits above it, the board has no text).
3. **After L5, Home shows "PLAY Level 6"** although only L1–5 exist. Clicking it shows the toast "More levels soon" and the Map.
4. **Unclear flow after a Map replay:** from that Map a click started L1 (3 TNT placed at once on the post, TNT 4 → 1, then WIN 100 %),
   and after that win the game went straight into **L5** with no input from me. It may be my second click landing on a Map node,
   but the jump L1-win → L5 needs a look (`App.PlayLevel` / Map / GoHome flow).
5. Overlay shows `physics … x0` and `x3` on some frames (README says max 2 steps per frame).
6. Coins: +10 per level, +8 then +10 on L5 card (the number changes while the card is up).
7. Rigid mode self-collapse (above) is the main physics issue found.

## Screenshots (`unity/mac-shots/bdac7d0/`, PNG, portrait, all < 1 MB)

- L1: `L1-1-before.png`, `L1-2-mid.png`, `L1-3-after-home.png` (result card missed; went back to Home, coins 10, Level 2)
- L2: `L2-1-before.png`, `L2-2-mid.png`, `L2-3-result.png` (CLEARED 93 %)
- L3: `L3-1-before.png`, `L3-2-mid.png`, `L3-3-result.png` (CLEARED 93 %)
- L4: `L4-1-before.png`, `L4-2-mid.png`, `L4-3-settle-92.png`, `L4-4-after-home.png` (result card missed)
- L5: `L5-1-before.png`, `L5-2-mid.png`, `L5-3-result.png` (CLEARED 91 %)
- Rigid: `L5-rigid-1-selfcollapse-before-blast.png`, `L5-rigid-2-result.png`
- `L6-more-levels-soon-toast.png`

## Local state not committed

- Before pulling, Unity had locally rewritten `Packages/manifest.json` (inputsystem 6.7.0 + extra modules) and
  `ProjectVersion.txt` on the old commit; those were stashed (`git stash`: "mac local unity upgrade"), not committed.
- Unity generated `.meta` files for the new assets/scripts (untracked); not committed per the brief.
