# L37 Radio Mast — lane B measure (10/12, Lead: measure only, no file changes to the level)

Build: next f3afbf3 (live, no ?wip). 11 TNT, steel mast (TNT cannot cut steel) on concrete footings, brick/wood houses around it.
Testers judged only what is on screen (Feel 10/12: play.js `coins` field was misleading; fixed on ws-feel 304bd81).

| Player | Style | Run 1 | Run 2 | Run 3 | Phê | Note |
|---|---|---|---|---|---|---|
| a | spreads evenly | lose 42 % (11/11, 2w) | win 92 % (11/11, 2w) | — | 4 | run 1: 3 TNT on the mast did nothing; run 2: footings + leg joints → mast tipped, 82 % in one wave |
| b | aims at supports | win 86.4 % (7/11, 1w) | — | — | 3 | base of each structure, one wave; "too easy", 4 TNT left |
| c | impatient, tallest | lose 38 % (11/11, 1w) | lose 76 % | win 89 % (11/11, 2w) | 4 | 5 TNT up the mast "only puffed smoke"; run 3 mast keeled over onto the wooden house |

**First try 1/3 · phê 3.7 · spread-touch 46 %** (bots spread profile, 1 run; flagged WALL in SPREAD-1210, exempt there as a stacking lesson).

Why phê is not higher:
- the first run is wasted for anyone who bombs the steel: nothing on screen before losing says which parts are steel (lose line "TNT cannot cut steel. Cut what holds it." is the only clue);
- unclear whether the brown leg joints count as "what holds it";
- for a player who aims at bases first it is a one-wave win with TNT left over (no tension).
Other: the win card for c still showed the lose hint line; "+1 TNT · 150 · NEED MORE" on the lose card is unclear (UI, outside scope).
