# Art WS UI QA harness (ws-art)

**Before any UI change read `src/gemart/UI-STANDARDS.md`.** `uilint.js` measures a build against it (tap targets, text size, cut text,
ribbon title centring on the screenshot, contrast, same-role sizes): `QA_BUILD=rel2 node src/gemart/qa/uilint.js i15,se [state,...]`
(states: home map settings shop picker newcard unlock pause buy lose). `lib.js` = shared Playwright helpers (seeded saves, open, tap, plan).

Screenshots every UI screen of a build on iPhone 15 (`i15`, 393x852, notch insets) and iPhone SE (`se`, 375x667), and diffs two sets so a
fix can't silently change another screen (process agreed 05/12 after the 5 QA rounds: a fix is done only when the diff shows no change
outside what it meant to change).

```bash
bash src/gemart/qa/setup.sh rel            # build -> /tmp/cbqa/site/rel.html, start the server on :8098
QA_SET=base node src/gemart/qa/cap.js i15 rel      # Home, Map, Settings, Upgrades, picker, tutorial, L2, lose, win flow
QA_SET=base node src/gemart/qa/ext.js  i15 rel     # Home (lv panel / store), picker L5, in-game, pause, reset
QA_SET=base node src/gemart/qa/ext2.js i15 rel buy,buypoor,tut3   # buy sheet, tutorial / NEW cards (tut1..tut12)
QA_SET=base node src/gemart/qa/ext5.js i15 rel icons             # booster icons everywhere
# ... make the fix, then build it as rel2 and shoot QA_SET=after with build "rel2" ...
python3 src/gemart/qa/snapdiff.py /tmp/cbqa/shots/base /tmp/cbqa/shots/after /tmp/cbqa/shots/diff
```
Known noise in the diff: the win-flow frames (`wf*`), tutorial rays (`tut*`), the taxi on Home, the BLAST pulse.
Scope: UI only (HUD, buttons, panels, icons, text, cards). Never level data, camera, ground or gameplay.

## Preview link rules (Khai 08/12, after the p1.html mistake)
The preview artifact (Kq7Q7tQ14wPnFj2qEYE91L) shows **approved main + ws-art only**: `bash src/gemart/qa/setup.sh rel2` then
`node src/gemart/ws-preview.js /tmp/cbqa/rel2.html <scratchpad>/city-blast-art-ws.html`, publish that one file.
Before every publish:
1. The artifact holds exactly ONE file (`Artifact list scope:files` → only index.html). Old pages left in an artifact keep being served.
2. Never merge other workspaces (ws-feel, ws-level) into the preview: they are not approved.
3. Open the preview once with the switches at default: the Home scene and the HUD must match a build of origin/main (same Home art,
   only the art-skin changes on top). Preview-only experiments (headline caps, compact buttons, fonts) default OFF.
4. Things Khai has not approved (e.g. the Gemini Home layers, FX3E_HOME) never appear by default, only behind a labelled switch.

## Main -> preview -> main loop (Khai 08/12)
1. When origin/main gets a new commit: merge it into ws-art (no force, no rebase), build rel2, wrap with ws-preview.js and republish the
   preview link the same day. Check: the preview = main + ws-art (Home / HUD / Map identical to a build of origin/main except the art skin).
2. Khai gives feedback on the preview link; Art fixes on ws-art and republishes the same link.
3. When Khai approves ("duyệt"), Lead merges ws-art into main; step 1 then runs again on the new main.
A scheduled check (every 2 h) does step 1 automatically and tells Khai only when the link changed.
