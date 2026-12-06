# WS-BOT3: 3 bot testers on every level (Level WS, 04/12)

Three tap-only players on the main build, the level's own TNT, up to 5 attempts each, a fresh page per attempt:
- **casual**: the daily human tester's habit (lowest visible parts, spread left to right, about 60% of the TNT first, the rest next; avoids the blue building from attempt 2).
- **medium**: `pipeline7/tester.js` `P7.fair` (3 per part per wave).
- **expert**: hard and dark members plus the foot of the main building, about 45% per wave; a different plan after each fail.

Run (4 cores: 4 workers, about 50 min for 56 levels):
```
KEEP= node src/tools/build-main.js /tmp/cb.html
BLAST_LIBS=<dir with three.min.js and rapier3d-compat-0.19.3/rapier.mjs> NODE_PATH=$(npm root -g) node city-blast/levels-gd/WS-BOT3/run3.js /tmp/cb.html all out/t3-w0.jsonl 5
python3 city-blast/levels-gd/WS-BOT3/agg3.py out     # writes out/ws/bots3.json
```
`variant.js` injects a load-time change into the Watch Keep level (the fx1203c TUNE hook), so you can measure a fix without rebuilding.
Known limit: the bots do not steer a fall away from a blue building, so they find 7, 11, 49 and 55 harder than people do.
On 14 the bots score 25-29%, which matches the human testers (27-29%).
Results 04/12: `bots3-20261204.json`.
