# L5 Red Barn — option a (Khai row 33), prepared by lane B, PARKED until Khai picks

Lead 10/12: build behind ?wip=1 only, measure so Khai's choice can ship the same hour. Code: `src/main/wslv-lane-b.js` (`// L5 Red Barn option a`), patches lane A's entry after it registers (lane B loads after lane A). Lane A's file untouched. Build: next 72c3f6d.

## Change
The 4 silos are rearranged 2 back / 2 front so they stop hiding each other and the barn's legs show. Silo sizes, barn, TNT 15, base rules and loss line are unchanged; yaw 0 (CAM-ONE).

| Silo | Live | Option a |
|---|---|---|
| B (ns 6) | (17, −15) | (−3, −12) back |
| C (ns 5) | (7.8, −5.8) | (13, −12) back |
| E (ns 4) | (−1.4, 3.4) | (5, 6) front |
| F (ns 3) | (−8, 12.6) | (20, 4) front |

I picked these from 4 screenshot candidates. They give the clearest stagger: barn legs fully visible, B's legs visible, C showing between E and F. The opening frame is slightly wider than live. Before/after (same camera): `docs/levels/05-red-barn-option-a-before-after.png`.

## Numbers
| | Live | Option a |
|---|---|---|
| Spread-touch (bots spread, 1 run) | 66 % (lose, WALL) | **94 %** (win) |
| Casual bot first try | 10/10, TNT used ~80 % | 10/10, TNT used ~76 % (67–87) |
| Expert bot | 10/10, 80 % | 10/10, 93 % |
| AI testers L4 → L5, first try | not re-measured | **2/3** (95 · 90 · lose 47) |
| Phê | — | **4.0** (4 · 4 · 4) |
| TNT used on the testers' wins | — | 67 % (10/15) · 60 % (9/15) · 100 % (15/15, run 2) |
| physprof, ?wip=1 off: L1–4, L6–10, L12, L32 (and L5 itself) | — | **unchanged** |
| physprof L5 with ?wip=1 | e0b18303 630 97.8 | 0c178f8c 627 96.8 |

Hashes with ?wip=1 off (same as the pre-patch build): 5449e90e · f3bce871 · 77a09a9e · 795f5971 · e0b18303 · 44ad0a67 · 5f70303a · 7a4ec051 · 8457597f · 31ee4e78 · b27bdf33 · 0ad23797.

## Testers (fresh, L4 then L5)
| Player | Style | L4 | L5 run 1 | L5 run 2 | Phê | Note |
|---|---|---|---|---|---|---|
| a | spreads evenly | lose 56, win 93 | **win 95 %** (10/15, 1w) | — | 4 | turned the camera once, 2 TNT on the legs of every silo and the barn; "too easy once I knew about the legs" |
| b | aims at supports | win 97 | **win 90 %** (9/15, 2w) | — | 4 | 1 per building's legs → barn + 2 silos chain, 47 %; wave 2 on the last 2 silos |
| c | impatient, tallest | lose 44, win 99 | lose 47 % (15/15, 1w) | win 90 % (15/15, 1w) | 4 | run 1: half the bombs on bodies; back silos' legs still partly hidden behind the front ones at the start view; run 2 turned the camera, 2 legs per silo |

Readout: option a turns L5 from a spread-WALL (66 %) into a readable level (94 %), with first try 2/3 and phê 4.0. The L4 lose-card hint about legs carries straight into L5 for all three. Remaining: from the start view the back silos' legs are still partly behind the front silos (c had to turn the camera). Two testers found it easy once they knew about the legs (5–6 TNT spare).
Not level: some taps near legs place nothing (no feedback); % hidden between waves; the wallet reads 10 after both levels in this harness because each /start reopens the game.
