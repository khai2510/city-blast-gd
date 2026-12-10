# Slot 20 Power Station: lane A card (LVPROC3)

Data key "Needle Court" in `src/main/wslv-lane-a.js`, behind `?wip=1`. Tier R, 21 TNT.

## State: PARKED after 2 rounds (Lead limit ≤ 2)

| Round | Layout | Result |
|---|---|---|
| r1 (5eecc72) | 9 deco blocks round a 48 m tower | Level Art: reads as "9 identical brick apartment blocks", no hall; not measured, replaced |
| r2a (probe only) | hall = 3 touching bays in front of the tower | bays act as dominoes: bay C x- 2 TNT = 70 %, C z- into the tower = 63 % |
| r2 (95f3237) | ONE hall 22×10 m 5 storeys; tower 44 m with 3 setbacks at the hall's back-right corner; wings 4 storeys; 4 annexes 2–3 storeys | see gates |

## r2 gates (lv.js check, 13 bots + gate.js 30/30)

| Gate | Value | |
|---|---|---|
| 6 casual first try 80–90 (+10 R) | 10/10 = 100 % | pass |
| 7 TNT used 70–80 % | 57 % | FAIL (too easy) |
| 3 best 3 TNT < 50 % (by mass) | 81 % (game 69 %): A,A + 1 on hall C | FAIL |
| 4 half TNT < 85 % (by mass) | 100 % | FAIL |
| §8 chain | A z+ → D 100 % | pass |
| §8 big collapse | 12/13 runs | pass |
| 1 rest | 0 % | pass |

Probe 2-TNT plays (all < 50): tower→right wing 40 %, hall→4 annexes 33 %, wing D back→tower 41 %.

## Why it fails

The hall is one heavy building (about 28 % of the members). If the tower falls near it, one more TNT finishes it, and the hall takes the annexes: 3 TNT = 81 % of the mass.
8 buildings × 2 TNT is about 16 of the 21 TNT, and chains save more, so winners use only 57 %.

## Proposal for round 3 (needs the Lead's OK)

1. Separate the tower from the hall: ≥ 6 m gap on both axes, so the tower's fall only reaches one wing/annex that is itself ≥ 4 m from the hall.
2. Make the hall a 2-pier-pair building (n3 or `pierTnt`-free stiffer rule), so finishing it needs ≥ 3 TNT.
3. If used % stays < 70: drop to the brief's 4 blocks + annexes and let Khai decide the TNT count (row 15).
