# HERO-08 "Airfield Tower" (slot 8): brief, step 1 of HERO-PROCESS (Level WS, 04/12)

Pilot for HERO-PROCESS.md (Khai 04/12: "learn the process from L32, then apply it"). It replaces O03 in slot 8 only after Khai plays it.

## Limits at slot 8 (D-blast-NONEW, SLOTS-50 launch schedule)
Allowed: wood, brick, **concrete (this level's card: "Grey columns: one TNT each.")**, the blue building (taught at 7).
Not allowed yet: dark RC / 3-stage piers (launch 60), glass members (20), red drums (25), steel (40), heavy pieces (50).
So the hero is L32-sized and L32-ordered, but built from plain concrete. Windows are lit decor on the members, not glass bodies.

## One line
A 1950s airfield control tower, far taller than the terminal it watches over: break **two grey columns side by side** at its foot,
and the whole tower pitches onto the baggage hall in front of it.

## Tier and bands (STANDARD-1204)
Relief/teach after the first Hard (7): Easy band. First-try win 80–90 %, TNT used 70–80 %, **TNT 10**.

## Scene (the 3/4 camera opens on the front-right corner)

| Building | Place (axis = x 0) | Size | Structure (bodies) | Role |
|---|---|---|---|---|
| **A Control tower** (hero) | x 0, z −6 | 8 × 8 m base, **≈ 60 m** to the mast: an open ground storey of 8 grey columns (6 m), 7 shaft storeys of 6 m, the glazed cab (decor glazing on concrete posts), gallery, mast | concrete columns and floor slabs, one body per column / slab; about 150–200 bodies | the lesson: grey columns, one TNT each; two neighbours drop it (storey rule, as L32) |
| **B, C Terminal wings** (pair) | x ±13, z −6 (one front line with A) | 10 × 7 m, **≈ 30 m** (half the tower): 5 storeys of grey columns + brick infill | about 60 bodies each | flanks; one TNT per column, brick practice |
| **S Baggage hall** | x 0, z +7 (on the axis, in front of the tower) | 14 × 6 m, ≈ 8 m | brick piers, timber deck, light roof | the landing: the tower falls onto it (the "aim" taste of slot 9 comes next) |

Everything inside the yellow pad; no props on the sand except two lined-up baggage carts beside S.
Body budget: hero ≤ 270, level ≤ 450 (L32 §5.6).

## Expert plan (to check)
2 TNT on two neighbouring front columns of the tower (it falls forward onto S, ~70 %), then 1 TNT on 2 front columns of each wing + 1 on S = 7–8 of 10.

## Gates before Khai plays (HERO-PROCESS §2.4)
≤ 2 TNT never drops the tower (Easy level: one column alone never drops it) · expert wins with 2–3 TNT spare · two neighbouring columns
drop it in 1 or 2 blasts · 0 bonds cracked at rest · everything in the pad · bodies within budget · first-try casual band checked
on the tester agent's next run (Khai: no new bot rounds).

## Needs from other scopes
- **Art:** a Figma tile of the tower + scene from the 3/4 camera (HERO-PROCESS step 2). Until it exists, the build follows this brief.

## Result of the first pass (04/12, `round4-hero08.json`, build step wslv)
Built with the existing O03 kit (g7oTwr / g7oWing / g7oBag) by parameters only: tower hx 5, ground storey 6 m, 11 shaft storeys of 4 m (53 m to the roof, about 59 m with the mast), wings nb 8 (25 m) at x ±13 on the tower's front line, hall 14 × 6 m at z +9.5.
- At rest: 0 members dead, 0 moved (480 steps). Bodies: tower 201, level 422 (budget 270 / 450).
- Gates: 1 front column alone → the tower stands (0 %); 2 neighbouring front columns, one blast or two → the tower falls whole and takes the hall (53–54 %); expert: that pair, then 2 TNT on the front of each wing → **WIN 86–87 %, 6 of 10 TNT** (60 % used: a little more spare than the 70–80 % band; the tester agent's run decides).
- Not yet: Figma tile (asked of Art via the Lead); wings at 47 % of the tower's height (target 50–60 %: nb 9–10 is over the 450 body budget).

## Khai's "3 TNT and it all falls" (04/12), found and measured
- Path (first pass layout): 2 TNT on two neighbouring columns of a **side** face → the tower falls sideways and flattens the wing on that side (0–6 % left); 1 TNT on the other wing → it falls too. Bot best 83 % (Khai's real taps went over 85 %).
- Two causes: (1) the wings stood inside the tower's sideways fall; (2) **a g7oWing falls whole from one TNT on any of its 6 columns** (measured at 8, 6 and 5 storeys: every single column → 0 % standing). The kit has no parameter for more columns.
- Tried: the wings in front (U court) → they hide the tower's foot (the L32 round-4 failure), rejected. The wings behind as a backdrop (x ±14, z −19) → the tower's foot is clear and only 1 of 96 three-TNT plans still reaches 85 % (back-left pair + 1 on a wing), but cause (2) remains.
- Not fixable by surroundings alone. Options for Khai: (A) four wing blocks (two per side, 1 TNT each) → minimum about 2 + 4 + 1 = 7, wider scene; (B) a new wing builder with more columns (needs 2 neighbouring columns like the tower; Level writes a new kind, does not touch Mac's g7oWing); (C) accept a minimum of about 4.

## Tile (Art, 04/12): Figma PkzknMbXZskkHHQ8Eb6GlJ node 2-2, image ws-art 52bb864 docs/hero/HERO08-tile-p1.jpg
Differences from the game build, to follow in the next pass (the build keeps the BRIEF's numbers, the tile gives proportions, layout and colour):
- Tower: a thicker shaft (5–6 storeys) on a stepped podium of 8 square columns; a large flared cab with two galleries; about 2.2× the wings.
- Wings: 4 storeys on an open ground storey of columns (pilotis), a grey column frame with brick infill: more columns than g7oWing → fits option B (a new wing kind where one column is not enough).
- Layout: the wings flank the tower at mid-depth (front corners of the pad), the baggage hall on the axis in front, two carts beside it; one square yellow pad.
