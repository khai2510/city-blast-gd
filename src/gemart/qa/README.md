# Art WS UI QA harness (ws-art)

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
