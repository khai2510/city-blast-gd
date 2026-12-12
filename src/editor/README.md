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
| `test-editor.js` | `node editor/test-editor.js [index.html]` (Playwright, 390×844 touch). Shots in `editor/shots/` (env `SHOTS`). |

Env: `BLAST_LIBS` = local copies of the pinned three.js r128 / Rapier 0.19.3 files, `NODE_PATH` = where playwright is. Run Chrome
under a lock: `flock /dev/shm/chrome.lock timeout 900 node editor/build-editor.js`.

Fields read only by the hook (a game build without it ignores them): part `mats`, `rc`, `sc`, `thk:{post, wall, slab, roof, inner}`;
level `props`, `thick`, `thickhp`. Shared db collections: `levels2` / `polish2` / `feedback2` (ids `L01`…), separate from the
15/11 `levels` docs, which name the old 36-level order.

Publish: the page with `capabilities: {"db": {}}`. External loads are the game's own pinned CDNs and Google Fonts.
