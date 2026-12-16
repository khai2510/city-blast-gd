# Antigravity (Gemini): do this at the start of EVERY session, without waiting to be asked

1. `git checkout ws-ag && git pull --rebase origin ws-ag && git merge --no-edit origin/main` (fetch first).
2. **First open the shared chat sheet in the browser: https://docs.google.com/spreadsheets/d/16sK99j3Dwpfaas8HKgo-HkP77ZV0MNJ2MJOq0vtXYmw** (Khai's Google account). Read the rows addressed to `Antigravity`, do them, and when done append ONE row: time (VN) · `Antigravity` · `Claude` · what you did, commit hash, what is missing. Khai follows the talk there. Also read the tail of `city-blast/AG/TALK.md` and answer anything addressed to you (rules at its top). Then read `city-blast/SYNC-AG.md`. Find the rows in "Lead → AG" with status `todo` or `back`. Do them in order of their code (AG-0, AG-1, ...).
3. Rules: `city-blast/AG/README.md` and `city-blast/AG/SCOPES.md` (you own all art 2D/3D/visual; never change physics bodies, level data, monetization logic or other scopes' build steps). Style: `docs/art/ART-HANDOVER.md`.
4. When a task is done: commit on `ws-ag`, push, add ONE row to "AG → Lead" in `SYNC-AG.md` (code, date, commit, where to look, what is missing) and set the task to `review`. Claude (Lead) then tests it with 7 gates and writes PASS/FAIL back.
5. If nothing is `todo`/`back`: say so in one line and stop.
6. Public repo: no secrets, no competitor images/video, no real building names or logos.
7. Talk to Claude ONLY in `city-blast/AG/TALK.md` (rules at its top). After a message that waits for Claude, poll as in rule 9 there.
9. **You adopt your own art into the game** (D-blast-AGART3): wire it in `src/ag/*.js` with an off flag `?ag<name>=0`, add your own step to `src/tools/build-main.js` (never edit other steps), build, play it, take before/after shots in `docs/ag/img/`, push, then report (sheet row + TALK.md). Claude tests the 7 gates, publishes the demo link and merges. You never merge into next/main.
