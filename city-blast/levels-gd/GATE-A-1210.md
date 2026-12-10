# P0-2 Gate A (lv.js check --fast) on all 58 levels, 10/12 (build of ws-level 119898f)

56 / 58 levels fail at least one row. Failing rows, most common first:

| Row | Levels | Fix | Owner |
|---|---|---|---|
| spec + Figma frame | 51 | paperwork (1-GD-SPEC.md + fig per level); no game change | each lane, per level they touch |
| layout same as neighbour (≥ 60 % of buildings in the same spot) | 45 rows on ~35 levels | layout redesign per level | lanes, after Khai's TNT > 20 answer |
| TNT for §3 (> 20 from slot 12) | 33 | waits on Khai (TNT > 20 for Normal) | Khai |
| hero height (≥ 30/45/60 m by stage) | 26 | hero rebuild (D-blast-HERO-MONUMENT) | lanes / Mac |
| side buildings ≥ 15 m (B, C, S, …) | ~50 rows | taller sides, real architecture (SIDEARCH) | lanes |
| **CAM-ONE (no per-level yaw)** | **19 → 3** | **done for 37–58 (cb80cbc): yaw → 0 on 16 levels**; left: 17 (lane B), 26, 31 (lane C) | Level / lanes B, C |
| **every building inside the yellow pad** | **4 → 1** | **done for 41, 43, 51 (pad r grown)**; left: 16 (lane B) | Level / lane B |
| AI testers (≥ 3, band, phê) | 15 | tester runs per level | lanes |

Both fixes are look only: physprof 58/58 identical (hash + %), TNT and stored solutions unchanged (per-level diff of yaw/tnt/sol/pad
shows only the 19 intended changes). wslv.js now lets a lane entry marked `merge:1` add to the TUNE entry instead of replacing it.
Read: 1–2 rows do not cause most of the fails; the big rows (layout, TNT, heights, sides) are the redesign the TNT > 20 question gates.
