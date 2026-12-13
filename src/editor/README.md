# City Blast! level editor (dev tool)

A one-page editor for the levels of the **current** game: top-down plan, drag buildings, shape / materials / strength / base,
**structure** (member length × width × thickness per building, thickness × per member type, interior walls), the level-wide
**thick test** (`def.thick`, same method as the `?thick=1` flag of D-blast-THICK), TNT 4–19, a 3D preview and **Play test in the
real game**, duplicate / copy-paste, VI (default) / EN, export JSON, shared `db`. Ported 12/12 from the 15/11 editor
(levels6 v15-editor) to the main build; the editor follows the play order (index = slot, 58 levels) and opens on levels 1–10.

| File | What |
|---|---|
| `editor.html` | The page source (placeholders filled by the build). |
| `build-editor.js` | `node editor/build-editor.js [outDir] [--no-measure]` from `src/`. Builds the game with `tools/build-main.js` (or takes `BLAST_BASE=<file>`), appends `main/editor-hook.js` inside `main()` of that copy only, measures every level headless into `defaults.json`, writes `<outDir>/index.html` (self-contained, ~7 MB) + `game.html`. Default outDir `editor/out/`. |
| `../main/editor-hook.js` | The hook (`window.__blast.editor`, postMessage `{cb:"editor"}`). Runs only in the editor's copy (`window.__CB_EDITOR`, or `?editor=1`). **Not a step of `tools/build-main.js`: the game build is unchanged.** |
| `defaults.json` | Live level defs (play order) + measured footprint and member sizes of every part + material tables. |
| `verify-plan.js` | `node editor/verify-plan.js [outDir]`: is the plan the game? For each of the 58 levels it compares what the plan draws (`__editor.planShapes`) with what the game builds after `play` (`__blast.editor.truth`, `__blast.frame.pad / padOut`): building / protected outlines, barrels, the 8-direction pad edge, street, back road (0.5 m), opening camera (0.06 rad), buildings off the pad (0.15 m). Table in `<outDir>/verify-plan.txt`; env `SIDE="2,7,9"` = side-by-side shots (game straight down \| plan) in `<outDir>/shots/plan-Lnn.png`. |
| `test-editor.js` | `node editor/test-editor.js [index.html]` (Playwright, 390×844 touch). Shots in `editor/shots/` (env `SHOTS`). |

Env: `BLAST_LIBS` = local copies of the pinned three.js r128 / Rapier 0.19.3 files, `NODE_PATH` = where playwright is. Run Chrome
under a lock: `flock /dev/shm/chrome.lock timeout 900 node editor/build-editor.js`.

Plan from the game: `defaults.json` `plan[i]` holds what the build measured per level (pad `{la, k, R0, c, rMin, edge}`, `lotK`,
street, back road, barrels, ground slabs, `padOut` by owner, opening camera yaw) and `foot[sig]` holds each part's outline, member
hull (pad test), front-most member `zf` (street rule) and member sizes. The plan draws the wobbly pad edge
`k*(R0 + 0.35 - padWob(a))` (D-blast-PAD) and marks a building whose member corners pass `R0 - 0.28` in coral, live while dragging.

Fields read only by the hook (a game build without it ignores them): part `mats`, `rc`, `sc`, `thk:{post, wall, slab, roof, inner}`;
level `props`, `thick`, `thickhp`. Shared db collections: `levels2` / `polish2` / `feedback2` (ids `L01`…), separate from the
15/11 `levels` docs, which name the old 36-level order.

Publish: the page with `capabilities: {"db": {}}`. External loads are the game's own pinned CDNs and Google Fonts.
