# Spread gate · 58 levels on next f852714 (10/12)

Lead 10/12: the gate number is **spread-touch** (bots.js profile `spread`: taps on screen like a player, all TNT in one blast, even per building, lowest storeys, keeps off blue). **spread-gate** (gate.js: TNT attached straight to each building's ground members) is the side number. < 70 % = WALL, > 95 % = EASY. ⚑ = tier N/R with touch < 70 % (flag even if gate ≥ 70). Exempt when human testers prove a stacking lesson (37, 47, 53, 55).

| # | Level | Tier | Touch % | Touch | Gate % | Gate | Flag |
|---|---|---|---|---|---|---|---|
| 1 | Twin Mills | T | 99 | EASY | 95 | OK |  |
| 2 | Pit Head | T | 99 | EASY | 96 | EASY |  |
| 3 | Market Hall | T | 99 | EASY | 33 | WALL |  |
| 4 | Lighthouse | N | 98 | EASY | 100 | EASY |  |
| 5 | Red Barn | N | 66 | WALL | 95 | OK | ⚑ |
| 6 | Seaside Pier | N | 99 | EASY | 98 | EASY |  |
| 7 | Grain Elevators | R | 92 | OK | 100 | EASY |  |
| 8 | Coaling Tower | H | 95 | OK | 28 | WALL |  |
| 9 | Water Tower | R | 91 | OK | 91 | OK |  |
| 10 | Fire Lookout | N | 98 | EASY | 97 | EASY |  |
| 11 | Hop Kiln | R | 97 | EASY | 95 | OK |  |
| 12 | Lakeside Tower | N | 98 | EASY | 93 | OK |  |
| 13 | Market House | N | 75 (next ee010dc, lane B) | OK | 37 | WALL |  |
| 14 | Old Tock Row | N | 79 (next ee010dc, lane B) | OK | 38 | WALL |  |
| 15 | Bell Tower Hall | R | 70 (next ee010dc, lane B) | OK | 17 | WALL |  |
| 16 | Doorstop Corner | N | 76 (next ee010dc, lane B) | OK | 95 (f852714, old) | OK |  |
| 17 | Guild Square | N | 78 (next ee010dc, lane B) | OK | 83 | OK |  |
| 18 | Watch Keep | H | 33 (next ee010dc, lane B) | WALL | 26 | WALL |  |
| 19 | College Towers | N | 100 | EASY | 98 | EASY |  |
| 20 | Needle Court | R | 75 | OK | 99 | EASY |  |
| 21 | Floodlit Stand | N | 77 | OK | 80 | OK |  |
| 22 | Roadside Motel | N | 100 | EASY | 98 | EASY |  |
| 23 | Glass Point | N | 92 | OK | 98 | EASY |  |
| 24 | Library | N | 68 | WALL | 97 | EASY | ⚑ |
| 25 | Tram Depot | N | 98 | EASY | 94 | OK |  |
| 26 | Rail Terminus | N | 92 | OK | 88 | OK |  |
| 27 | Tock Yard | N | 99 | EASY | 100 | EASY |  |
| 28 | Dome Works | H | 96 | EASY | 39 | WALL |  |
| 29 | Car Park | R | 97 | EASY | 95 | OK |  |
| 30 | Lift Bridge | B | 39 | WALL | 94 | OK |  |
| 31 | Star Dome | N | 81 | OK | 98 | EASY |  |
| 32 | The Bullet | N | 80 | OK | 99 | EASY |  |
| 33 | Shell Hall | R | 96 (next 9d88625, lane C r2) | EASY | 5 (f852714, old r1) | WALL | |
| 34 | Rivet Depot | N | 75 | OK | 98 | EASY |  |
| 35 | Grand Stage | H | 31 | WALL | 54 | WALL |  |
| 36 | Harbour Crane | R | 99 | EASY | 99 | EASY |  |
| 37 | Radio Mast | N | 46 | WALL | 96 | EASY | ⚑ |
| 38 | Parachute Tower | N | 72 | OK | 91 | OK |  |
| 39 | Sky Steps | B | 46 | WALL | 48 | WALL |  |
| 40 | Ice Rink | N | 97 | EASY | 90 | OK |  |
| 41 | The Pencil | N | 88 | OK | 100 | EASY |  |
| 42 | Tube Bundle | N | 87 | OK | 98 | EASY |  |
| 43 | The Splinter | N | 96 | EASY | 97 | EASY |  |
| 44 | Glass Spine | SH | 25 | WALL | 37 | WALL |  |
| 45 | Stack Tower | R | 96 | EASY | 98 | EASY |  |
| 46 | Palm House | N | 88 | OK | 91 | OK |  |
| 47 | Telephone Exchange | N | 38 | WALL | 33 | WALL | ⚑ |
| 48 | Five Eaves | SH | 54 | WALL | 28 | WALL |  |
| 49 | Long Legs | N | 96 | EASY | 68 | WALL |  |
| 50 | Big Bow | B | 88 | OK | 95 | OK |  |
| 51 | Water Tower Hill | N | 85 | OK | 86 | OK |  |
| 52 | Twin Hoppers | N | 75 | OK | 83 | OK |  |
| 53 | High Cistern | N | 69 | WALL | 72 | OK | ⚑ |
| 54 | Canal Row | SH | 21 | WALL | 9 | WALL |  |
| 55 | Sky Saucer | N | 14 | WALL | 17 | WALL | ⚑ |
| 56 | Deco Needle | H | 78 | OK | 98 | EASY |  |
| 57 | Grain Elevator | N | 85 | OK | 79 | OK |  |
| 58 | Sister Spires | H | 85 | OK | 99 | EASY |  |

Flagged (N/R, touch < 70 %): 5 Red Barn touch 66 / gate 95; 24 Library touch 68 / gate 97; 37 Radio Mast touch 46 / gate 96; 47 Telephone Exchange touch 38 / gate 33; 53 High Cistern touch 69 / gate 72; 55 Sky Saucer touch 14 / gate 17

Why the two differ: the tap bot only reaches members it can see and pick from the 3/4 camera (L3 99 vs 33, L5 66 vs 95, L8 95 vs 28).

Update 10/12: L33 re-measured on next 9d88625 (lane C r2): touch 96 %. L16 waits for staging70 (lane B V2).
Update 10/12: L16 re-measured on next fee8dd0 (lane B V2): touch 76 % (OK).

Update 10/12: lane B re-measured 13-18 on next ee010dc: 13 75, 14 79, 15 70, 16 76, 17 78, 18 33 (H).
