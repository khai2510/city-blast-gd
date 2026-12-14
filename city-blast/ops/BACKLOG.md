# Backlog (Lead keeps this; scopes read it from origin/next)

Rules: top item first. `[ ]` open · `[~]` in progress (scope says so in its report) · `[x]` done (Lead ticks after the merge to next). Source in brackets.

## Level (ws-level)
**Priority plan 09/12 (Lead, from LEVEL-STATUS vs RULES; top-down):**
- [ ] P0-1 Re-measure all 58 on current next (gates 3, 4, 6, 7; one commit, same tools). Most numbers are the 04/12 table. No tuning in this step.
- [ ] P0-2 Gate A fails on 45 levels: lv.js check all 58, report the top failing rows; propose one batch fix if 1–2 rows cause most.
- [ ] P1 Too-hard walls in play order: 7, 33, 18 (Khai A/B/C), 28, 30, 49, 50, 52, 55 (Khai), 54 (Khai). Easier to FIND, never spare TNT on H+. ≤ 2 rounds each.
- [ ] P2 L1–10: tune only after tomorrow's real-tester numbers on next.
- [ ] Tester 10/12: open next with ?debug=1; after each win read window.__blast.fx1216.winLog (win → Home ms, taps, auto/tap; PROBE-1235). Feel tunes the card → Home hand-off only from these numbers.
- [ ] P3 Missing spikes: 39 Boss, 44 SH, 48 SH (round 2), 56 H are too easy.
- [ ] P4 Normal mass 13–47 too easy: after P0 and Khai's answer on TNT > 20 (Cần Khai); batches of 5, ≤ 2 rounds.
- Parked: L12 (Khai a/b/c), L6 (Khai 11/12 TNT), GD-33 Brick card on L4 (small, fill-in).
- When you reach L8: Level Art (09/12) found the main building reads as a crate at 393 px and look-only fixes do not help; change its shape (narrow tall bin + steep roof, or a machine house on top). Level Art is checking readability of the weak points for P1 levels (7, 33, 28, 30, 49, 50, 52).
- [ ] Tools: bots.js loses L44 Glass Spine at 37 % on every build (old and new identical, 25 and 22 TNT): its hints stop after the podium; refresh the L44 bot hints / stored multi-wave solution (not blocking; AI testers decide L44).
**Older items (kept for reference):**
- [x] (a085036, synced to sheet 09/12) Write city-blast/levels-gd/LEVEL-STATUS.json (58 levels: tier, lesson, numbers, gates failed) for Khai's sheet — top priority.
- [x] (c68e59c: PASS 58 levels) src/g7hard/check-order.js fails: order-audit.json still has 56 levels; refresh it for the 58 order.
- [x] (ca6dcb9 + cbb1602: 47/58 run; left 18 38 44 48 49 53 54 55 57 need multi-wave) Refresh the stored expert solutions for L3 Market Hall and L5 Red Barn (GD-30).
- [x] (10/12, checked on ws-level 119898f with the fixed play.js) Stop the "New: Brick" card showing on wood L4 (GD-33): L4 Lighthouse starts with no card; "New: Brick" shows on L11 (wslv brick:11).
- [ ] Early curve: L1–20 first-try win rate 50 % → 80–90 % (GD-18, CURVE-1208). Tune the surroundings only, ≤4 rounds, each round measured.
- [ ] Hard levels 7 % → 30–50 % first try (GD-34), starting with the levels where losses end below 50 %.
- [ ] "SO CLOSE" with nothing standing: buildings hang on 1–2 supports, the L11 dome floats at 7 % (U-1/U-2). Find which levels end with floating pieces and fix the support or the end check (with Feel when it is engine).
- [ ] Big-collapse share 26 % → ≥50 % of wins (GD-39).
- [ ] 54 Canal Row is a wall (bot 0/10) — CURVE priority 2.
- [ ] Order vs launch schedule (moved from Level Art 09/12): 31 (multi-wave before card 33) and 49 (heavy before 50) — options A/B/C in levels-gd/LAUNCH-1209.md, waits on Khai (rec. B).
- [ ] L12 after round 4 (bc5d783, limit reached): waits on Khai a/b/c (rec. a: stepped row for the look, difficulty from B–G needing 2–3 TNT each). Commit the r4 before/after PNG.
- [ ] L6–10: three levels teach the same "two side by side" lesson (GD-36); lesson plan in the Level chat.

## Feel (ws-feel)
- [x] (merged 3c2ee5e: CAM-NEAR behind flag, default unchanged) Prepare feel-merge-1206 for `next`: rebased on next, checks green, list of what it changes.
- [x] (FIX-1232, next 41b8733: median 9.5 → 6.4 s, worst 14.2 → 10.0 s; tester to re-measure on phone) BLAST → next plan median 17.7 s → ≤10 s (GD-37): measure where the time goes and cut waits that don't add feel.
- [x] (done: FIX-1255 3 s hold + FIX-1259 stamp then card, merged) Win moment on main is a small "CLEARED! +10" for 2 s: coordinate with Art's win card so the collapse + reward lands (≤2 celebrations rule).
- [x] (done: FIX-1231 default ON since Lead 09/12 "go", in next) Wrecking-ball tap hold: implement option b (end the hold once the ball has hit) — default if Khai is silent by 10/12 20:00.
- [x] (done: CAM-NEAR k 0.8 default since Lead 09/12 "go", frame.js CAM_NEAR_DEFAULT) Camera closer: option B — default if Khai is silent by 10/12 20:00.
- [ ] (owner Art/UI → Khai, 10/12 L9 A/B 4/6 confused; Feel checked: NOT a count bug) Ball count: the chip shows BALLS left in stock (bstSave().wreck), the aim crosshair badge #bRetN shows SWINGS left of the ball in use (ballLeft, BALL.throws = 2 per ball). Claim ×2 = 2 balls = 4 swings; after the 1st chip tap: chip "1", crosshair "2". Two numbers for two units on one object: needs one unit or a label (new visual / copy).
- [ ] (owner Art/UI copy → Khai, 10/12 L9 A/B 2/6) "CLAIM ×2" on the Wrecking Ball card read as "2 per try"; it is 2 for the level (the stock carries over retries).
- [ ] (owner Level/boosters; Feel measured 10/12, t109s) L9 "ball bounces off the tank at 0 %" (3 sightings): NOT a physics bug. A swing aimed at the tank top (g7roofL, y 23.5 m) breaks 3 of the 4 members near its path (roof + 2 planks: B2 hits kill 3, cand 4, timber, no armor, no clang); the score moves only ~+4-9 % because the "tank" is a light roof cap (A = 24 wpost + 5 mdW + 1 roof) and the % counts the whole site. The default crosshair swing instead hits the stilt building behind (wwall, kill 27). If the tank should be a ball target, it needs more mass/members at the top (Level) or a wider ball reach there (boosters BPOW); else keep the level's own answer "Two legs on one side drop the tank".
- [ ] (owner Khai — decided design, not a bug; lane A 3/3 L3→L6, Feel L6/L7 A/B 6/6) The win has no card and no button: uiclean S1 (Owner 11/11 "Smash Fest": CLEARED! stamp, coins fly, Home by itself after FIX-1255's 3 s). Testers read it as "skipped my win screen". Re-open only if Khai wants a CONTINUE button.
- [ ] (owner Khai, row 20 — decided design; lane A 3/3, Feel A/B 6/6) The 85 % meter is hidden while planning (UX-212) and shows only from BLAST: players can't judge what is left. Feel numbers are on row 20.
- [x] (done: FIX-1284 default ON, Lead 10/12, merged; retries = FIX-1288 OFF) (owner Feel, flag OFF; lane A 3/3, Feel L9 measure) Taps during the "build" drop-in of a FIRST play are dropped with a grey ring only (FIX-1225 keeps retries only: on a first play the opening camera moves, so a screen point can't be replayed). FIX-1283 covers levels with a forced booster step; the general case = keep by MEMBER and place when planning opens (~1 s, FIX-1282b-like). Proposal, not built.
- [ ] (owner Feel + Khai's phone, needs TestFlight) PHONE-CHECK list (the software-GL harness can't judge these): FIX-1275 lean ?fx1275lean=1 (shudder + 4° lean after a leg dies; testers only see post-blast shots), FIX-1280 ×3 fast-forward feel (harness reaches ×1.6), the 0.3 s post-swing zoom-out on L9 (taps in a moving view), haptics, FIX-1267 cue timing, real double tap. Khai row 55: lean first, then a timber damage state / leg read-out.
- [x] (Feel, 10/12) FIX-1285 "Ball put away" toast on chip cancel: OFF, not shown to help (6 L9 A/B testers: 0/3 ON cancelled; 2/2 OFF who cancelled could already tell from the visuals). Ball count → Khai row 56 (a: one unit, swings left, on chip + crosshair; b: a + drop the badge colours).

## Art (ws-art)
- [x] (7b0e156: 46/46) check-fix1203e A5b/A5c hard-code slot 34 as the Hard level; in the 58 order 34 is not Hard → 44/46 on next. Make the check pick a Hard slot from the level data.
- [x] (cc143cc + 3c2ee5e: panel only with ?debug=1, never with ?dev=0) Hide the dev chips "Level / CAM C / JOLT FIX ON" when dev=0 (UX-207); they cover titles and the Blast Power price.
- [x] (9a6da9e) UX-201: the Home coin pill reads 0 then 10 right after the win stamp.
- [x] (ws-art2 439193b/f38ef63, next 144f6f0) In-level top coin pill counts with the win stamp (was 0 for 2.4 s).
- [x] (FIX-1233 9ba4518) CLEARED! shown once per win (2 → 1).
- [x] (FIX-1234 4c09fb8) Volley length cap: 30 TNT 12.3 → 5.8 s, force timing unchanged.
- [ ] Khai: approve chapter sheet 21–30 (docs/lvart/CH21-30-ARCH-DRAFT.md; sheet Cần Khai row 18). Then Level Art draws 3 options per level.
- [x] (66924e3) UX-203: NEW-card confetti drawn over the button label. UX-204: Resume / BLAST breathe forever under Pause, including with Reduce Motion.
- [x] (0a27691, image ebf93c5) UX-202: the "Hold to see" pill is 44 px high with a 15 px label and shows no % while held.
- [x] (abf5ea6 / ebf93c5) UX-206 + UX-208: Map node 1 sits 3 px from Play. UX-208: Upgrades hides the fifth row at rest.
- [ ] Main fail card is pale and hides the scene: art868's dark card fixes it (ships with the Art bundle).

## Level Art Design (ws-lvart)
- [x] (dropped: Khai 09/12 'trẻ con'; polished 21 23 27 29 43 47 + cottages 22 32 41 42 instead) Polish L1–5 (POLISH-1-5.md) to a merge-ready commit; coordinate the build-main.js step with ws-level.
- [ ] L12 decor (stone base (done baeeadb/aec6c9d); street band + 3 small fixes wait on Khai's a/b/c for L12 layout, cornices, 4 distinct side buildings) with Level's round 4.

- [x] (fc20e86 ribbon titles, c6bf196 Buy icon, 49842a3 Settings gap, 5f4a385 card drop; HUD gutters OK) Art queue empty: propose the biggest visual gaps vs the scorecard as new items (Art, 09/12).
- [ ] Win results screen (stars/coins): new screen = Khai decides (Cần Khai row 17; Art recommends no).

## Monetization (floormen ws-mon)
- [ ] Waits on Khai P1–P7. Meanwhile, write the exact placement spec for the 1.1 ads (where, when, frequency caps) against the current 58-level order, so Art and Feel can build it once approved.

## Lead
- [x] Merge ws-art 15119e9 (UX-200 fixed) into next: build OK, physprof identical to main on slots 1,5,20,40 (09/12).
- [x] Merge ws-level (58 order) + ws-lvart 7b1fa2e into next (09/12): build OK 55 steps, physprof identical to ws-level on 1/12/29/48. check-order.js FAILs the same on ws-level (audit file still lists 56 levels).
- [ ] Get a benchmark of the competitor's numbers (first-try win, time per level, collapse share) from the Mac play-through brief; fill the benchmark column.
- [x] 09/12 17:05 CAM-NEAR guard (Feel 23da3d5): camera B không cắt toà lúc mở màn (L18/L30/L35/L48), merged next 8fa2f7f, gates xanh.
- [ ] Làn A L7 r4 + L12 card · Làn B L13 · Làn C L28 r2: WIP, gộp khi lane báo xong.
- [x] 09/12 18:05 L7 Grain Elevators (lane A ed17811, AI tester 1/3→4/5) + Level Art LV07-LOOK đạt; L28 Dome Works parked (lane C d368102, 0/10→9/10, sảnh 2 nửa → Khai); FIX-1236 chạm kép TNT = BLAST + CAM-NEAR mọi mặt (Feel). next 75fbd72, gates xanh.
- [ ] Lane C: L30/L35 (giữ toà chính H/SH) chỉ sửa tầm nhìn rồi park tới khi Khai chọn luật TNT>20 (Cần Khai dòng 15). Đang L25.
- [x] Feel: hạ khung mở màn cho cụm thấp (FIX-1237, b8a7592).
- [x] 09/12 19:00 merged: L12 lane A parked (2f43372), lvart L12 r3 + L28/L7 look pass, L25 r3 + L30 look fix (lane C), P0-1 all-58 re-measure + RULES §3 engine note (Level), L52 wall fix (Level), FIX-1236 double-tap. next 01e2a70.
- [x] Feel: FIX-1225 + FIX-1237 merged b8a7592.
- [ ] Lane A L6 r3 (16 TNT, AI tester) · Lane B L13 r4 (no push since 15:31, nudged) · Lane C L29/L25 r4, 33 look fix · Level L55 TNT-only.
- [ ] Khai: TNT>20 rule (28/30/33/35 parked on it), L28 hall 2-stage, L12 lesson, L55 slot/tier.
- [x] 09/12 20:05 merged since 19:00: L13 lane B final (parked, gate 8) + L13 look pass; Feel bundle (FIX-1225/1237/1238/1239, camhard 58/58); L29 Car Park lane C + look pass; L33 look fix; L48 35 TNT, L50 testers (Level); L26 re-pick + CH31-36 draft (Level Art). next 0f9cbab. Cards 44–51.
- [ ] Lane C: 27 r2 → 26b (PICK-26b A) → 31/32/34 (option A) → 36. 35 parked.
- [ ] Lane A L3 r3 (14 TNT) · Lane B L18 (AI testers) · Level L48 testers @35 → L44 @26 · Level Art gate-10 score L29.
- [ ] Khai: TNT sprite rim (TF6, Cần Khai 23); % bar + blue-limit + tap-miss UI (row 21).
- [x] 09/12 20:50 merged: L18 r4 (lane B), L3 r3 (lane A) + L3 stalls off (lvart), L29 testers + look r2, L36 Harbour Crane + testers (lane C), L44 24 TNT (+ syntax fix e48466d), L48 keep 35 (Level), lvart c-sheets 26/27/31/32/34. next b129954. Cards 52–56.
- [ ] Lane C: L25 hero:"T" (camhard 57/58) · 26c/27c/31c/32c/34c behind ?wip=1 until gate 7.
- [ ] Feel: result card "par 9" vs 24–35 TNT; L44 generic fail line duplicates level tip.
- [ ] Lane A L3 r4 testers · L5 r1 · Lane B L18 r5 · Level L44 testers @24.
- [x] 09/12 21:00 merged: L14 Crescent Row r2 (lane B, parked gate 7), L25 hero=T fix (lane C, camhard), L44 testers @24 (Level; 25 TNT approved, park). next pushed.
- [ ] Level Art: L14 look pass; L44 core-contrast look fix. Level: L44 → 25 TNT; L56 parked (kept-hero <20 TNT, Khai TNT>20 question); L39 testers.
- [x] 09/12 22:00 merged since 21:00: lvart L14 portico/dome + L44 core spine (843942f), L5 Red Barn (lane A, 6662c6b), L39 stripes + L1/6/7 review, FIX-1240/1241 (0fbce10), L3 contrast (eba2f36), FIX-1242 Retry P0 (23ce85e), L39 footings (da507d7), FIX-1243 win during planning (8ef042e). Cards 58–66.
- [ ] Level: L44 core7 keeps damage per level (Lead chose (a), c39230e WIP) → re-tune TNT + testers · L39 testers w/ footings · L49 r2.
- [ ] Lane A: L10 TNT 11 → merge (parked, arch 9→0) · L5 barn 4 m left · L3 re-run. Lane C: 31 r3 · 26c · 27. Lane B: L15 / L14 B1 (last push 20:55).
- [ ] Khai row 21 data: tap grid L39 41 % / L44 33 % hit nothing; ~1/3 of hero hits land on glass; tapping a TNT adds one (no remove by design).
- [x] 09/12 23:00 merged since 22:00: L10 Fire Lookout 11 TNT (lane A, parked gate 3) + lvart stalls off/brown roof; L5 barn visibility (measured 2a90f57); L35 yaw (lane C); L34c/L10 look (lvart); FIX-1244 combo after end; L44 core wear stages visible (Level 2bf2d92, TNT kept 25). next ce5ac11. Cards 67–71.
- [ ] Level: L44 3 AI testers @25 with wear stages → L39 pedestal re-run → 37/38/40/41. L49 parked (wip, Khai row 15).
- [ ] Lane A: L4 Lighthouse rounds (WIP) → one L3 layout round. Lane B: L15 r4 → L14 B1. Lane C: 31 r5 (497 bodies, off), 34 r3 per LV34C-LOOK (off).
- [ ] Feel: FIX-1243 win path completeness check. Khai row 15 now has AI tester evidence (31/34c 3/3 first try, half-TNT 93–96 %).

## 10/12 00:00 Lead hourly
- Merged: lvart L15 look (9210d31), lvart PICK 21c–24c docs (0dffb11), Level L44 marks x1.8 + LEVEL-STATUS (89c29aa^), lane C L34 r4 off (89c29aa). Gates: syntax ok, hashes L1/7/12/15/32/34/40/44 unchanged, 46/46.
- Not merged: ws-lv-a (L2 WIP), ws-lv-b (L14 B1 WIP).
- New Khai proposals: Cần Khai row 24 (situational fail line, Feel), row 25 (drum-blast cue, L34).
- Lane B later: L15 school cupola hides tower foot; 508 bodies → drop lodges H/I (426); then 21–24 from PICK c.
- Cards 76 (L15 look), 77 (L44 marks).

## 10/12 01:00 Lead hourly
- Merged: L2 tones (1a42983), L9 Water Tower r2 (f7cb727), play.js intro-card fix (8bde736), L44 26 TNT parked, docs from lanes (2df7516), gate A CAM-ONE 19→3 + pad 4→1 (Level cb80cbc) + L9 bin tones grey (lvart db5ce61). All: hashes unchanged outside owned slots, 46/46.
- Parked waiting Khai row 15: 37, 38, 40, 41, 49 (two levers failed on low-hero Normal levels).
- Lead decision: L9 keeps the water tower as hero (legacy exemption from RULES §4; tested 3/3, fun 3.7).
- Feel: Wrecking Ball UI bugs (camera zoom-out after swing, first tap ignored, count off by one, cancel hit area).
- Lane C: L36 one tuning round (back tower visible, wave 1). Lane B: L16 r2 WIP. Lane A: L11.
- Level next: GD-33 Brick card on L4, then spec files 37–58.

## 10/12 02:00 Lead hourly
- Merged since 01:00: L16 Station Hotel r1 parked (7d35fd0) + look (balcony only, arch removed: NOHINT) (3c53534), L48 fail line (c4a7454), L11 Hop Kiln r2 (11076f0), Feel FIX-1245/1246/1247 Wrecking Ball (zoom kept after swing, crosshair tap swings, chip tap cancels), L15 revisit + L36 r2 behind ?wip=1 (live unchanged).
- Slot reassignment: 19–20 → lane A, 21–24 → Level (lane D). Lane B keeps 13–18.
- L36: r3 last try (D/E stiff, +1 relief). L15: variant (d) hospital-blue only check. L19 quad ≤2 rounds. L21 r2 running.
- Feel next: L11 title "Dome Hall" mismatch (all 58), report on phê 3.2–3.8 causes.
- Playtest artifact: https://claude.ai/artifact/LprZHWUt3put7GTozXcahq (republish on notable merges).

## 10/12 06:00–07:00 Lead hourly
- Lên next: fee8dd0 (staging70: L16 V2, L39 3×2, L56 r2, L57 rcKeep, lvart L39/L57, Feel FIX-1254…1258 + CAM_NEAR 0.8 + FIX-1231), 430e685 (staging71: L3 r2, L44 r1, L52 r2 lane B + d4d7646, Feel FIX-1259 bật / FIX-1260 tắt). Hash: chỉ slot sở hữu đổi; 46/46 cả hai.
- Park sau 2 vòng → Cần Khai: L5 (dòng 33, hàng silo), L8 (34, khung lưới trong), L7 (35, chữ V + chân 4,7 px), L30 (32, nhà bảo vệ sát tháp).
- Designer 10/12: 2,5/5; GD-40 P0 màn nghỉ khó hơn màn thường (Cần Khai 36, đổi chỗ L15); vùng chạm chân ≥ 44 pt (37, TAPEXACT).
- Mở: Level Art "chân dễ đọc" L44 → L7 → L3/L5/L8 + nền xanh L4 (GD-42); Feel GD-44 (bàn tay L9), GD-45 (đo 3 màn gạch ở 60 fps); Level GD-46 (độ lệch chạm cho gate 6, đề xuất); lane A L9 /retry trên fee8dd0 rồi L11/L10/L1/L2; lane B rà 13–18 spread-touch; lane C L27 → L29.

## 10/12 07:00–09:00 Lead hourly
- Lên next: f3afbf3 (s73: chân dễ đọc L3/5/7/8, L6 nhà xanh), bf3e178 (s74: FIX-1261/1262 L9), 1a07ea6 (s75: trống đỏ L40/L46, L47 giữ màu trường, L38 chân sau cờ), 62635e8 (s76: L38 lvlegs bật, dấu thắng hiện %, FIX-1263 tắt), 0c8b276 (s77: L38 r1, L40 r3, L47 r1), e8d9366 (s78: L42 r2, L37 chân thép xám, L51 nhà kem/đỏ). Mỗi lần: chỉ slot sở hữu đổi hash; 46/46.
- Duyệt: L28/L29/L36 giữ; L47 r1 (0/3→2/3, 3,7); L38 r1 (2/3, 4,0); L40 r3 (0/3→2/3, 4,0); L42 r2 (3/3, 3,5). Đóng GD-45, GD-46.
- → Cần Khai: dòng 39 (L29 sóng đầu tịt), 40 (L44 vẫn 0/3), 41 (FIX-1263 xu bay), 42 (sát thương nhà xanh khó thấy).
- Chờ: Level L50 → L56 → L58 → L48; lane C L31 đo lại; lane A L1–L6 người mới; lane B L52/53/55/57.
- Playtest v9 = e8d9366; thẻ before/after c107–c113.

## 10/12 08:45 FOCUS L1–10 (Khai)
- Khai: dừng làm level, chỉ làm màn 1–10. Màn 11–58 dừng, các WIP (L58 r2, L31…) để nguyên.
- Giao: Level D → L4 (camera che nhà, dễ quá) · lane C → L6 (nhãn thắng sai màn, dễ quá; chưa đổi TNT, chờ Khai 11/12) · lane A → đo người mới L7–L10 · lane B chờ slot · Feel FIX-1264 → FIX-1267 (L3 im 30 s, TNT cuối tự nổ L1 nhưng không ở L3) + nhãn L6 · Level Art → L5 chuồng đỏ khuất sau silo, rồi L7–L10.

## 10/12 09:00 Lead hourly (focus L1–10)
- Lên next: ba86908 (FIX-1264 Sky Strike hết khoá chạm; FIX-1266 nút mối nối, chưa dùng), 96454e1 (FIX-1267 BLAST sáng sau 4 s, cờ tắt; play.js chỉ đọc dòng hiện; lvart ?lvbarn=1 L5 + ?lvspire=1 L58 tắt; số đo lane A/B/C; L32 r1 chỉ WIP). Hash 1/3/5/7/12/32/40/58 giữ; 46/46.
- Giữ lại (đóng băng 11–58): ws-level L56 r2 (6 TNT) + L58 r1 (8 TNT) đã duyệt, chờ Khai mở lại. L4 r1 (WIPX) đang thử 12 TNT.
- Cần Khai mới: 43 (L48 chùa), 44 (L56 ngọn kim), 45 (L1 nút BLAST/thẻ thắng), 46 (L3 'Blast again!' sớm).
- Chờ: lane A L7–9 → L5 lvbarn → L3 fx1267 · lane B L10 · lane C L6 · Level D L4 @12 TNT · Level Art L7–10 sau ghi chú lane A.

## 10/12 10:00 Lead hourly (focus L1–10)
- next ea3ebaa (staging86): lane A L3/L7 notes, Feel FIX-1272 OFF + FIX-1267 r2 (counter pulse, flag off) + play.js game-s, Level Art L7 r2 (&lvl7=2). physprof L1/3/4/6/7/8/10/12/32 identical, check-fix 46/46.
- FIX-1272 closed: wave-1 waits 3.8–6.4 game-s; tester "30–47 s" = box wall time.
- Feel tap audit L1–10: placement 6–21 ms except FIX-1236 double-tap hold (600–900 ms on L3/L6/L8) → FIX-1273 approved (hold only on the TNT's own member; default ON if TAP2 + hashes + ms pass). FIX-1274 (nearest-visible snap) parked under Khai row 37 (TAPEXACT). Haptic: phone check.
- L10 r1 (lane B, wip): 2/3 phê 3.5, gates 3/7 fail → r2 approved (last round): 11 TNT, bin D in fall line, house C moved. Ships only if ~2/3, phê ≥ 3.7, TNT used ≥ 70 %.
- L7: colour r1 failed (0/4 tries); Level Art r2 strong red/grey wings (&lvl7=2), lane A testing. Then Level D surroundings round if still failing (2 TNT per elevator caps ~64 %).
- Sheet "Level · Hiện trạng" rows L1–10 rewritten with tester numbers (English).

## 10/12 11:00 Lead hourly (focus L1–10)
- Merged since 10:00: f6f1117 L7 colour r2 default (lane A 3/3, phê 3.7); 3218fa3 L10 r2 default (2/3, phê 3.67, Lead override: beats live on every player metric); 99b0d4e FIX-1273 ON (tap→TNT 600–900 ms → 8–16 ms); cd24fec FIX-1276 ON (BLAST during a ball swing fires after it) + FIX-1275 off; fbe9d0f lvid (per-level sky/ground, flag) + FIX-1267 r3 (flag, parked: needs phone). All gates: hashes same except owned slot, 46/46.
- L4 stays (4/6, phê 3.7). L9 fx1268 data → Khai row 39 (phê 3.7→4.0, lost taps 5→0).
- Lane C full run L1→10 (a56602b): 26/30 first try, phê ~2.9, samey 23/30 → Khai row 48 (a visual identity in progress, b hero change, c reorder). Lane C re-running on cd24fec, then &lvid=1.
- FIX-1275: helps only when the building leans → default ON (dust+scorch) + r2 render-only lean/wobble requested.
- Lane A: L6→L10 difficulty-order check. Khai row 47 new (L9 ball hint timing).

## 10/12 12:00 Lead hourly (focus L1–10)
- Merged: 18f2dfb lvid r2 (flag); 644acbc L5 option a (lane B, ?wip=1, for Khai row 33: 2/3, phê 3.7→4.0, spread 66→94); 077238e FIX-1275 default ON (dust + scorch on a single-leg hit; lean r2b flag) + lane notes; this staging96: Level D L7 r1 (WIPX, one straight line of 9 elevators = hero layout → Khai row 35) + lane A order note + lane B row 34 check. Hashes same on 1/5/6/7/8/12/32/40, 46/46.
- Lane C full run on cd24fec: 26/30, phê 3.2 (was 2.9), samey 16.5/30 (was 23). Weakest: L6 "L3 retextured" 2.3, L9 (ball tutorial swallows taps, Khai row 47). Lane C now on &lvid=1.
- Lane A order L6–10: L7 hardest (mean rank 4.3) though R tier. CAM-ONE forbids per-level yaw (Level D flagged it). L7 r1b (surroundings/TNT only) requested in parallel.
- Row 34 (L8 inner frame) closed: stall gone on r2 live (2/3, phê 3.67, first waves 81–91 %). L8 a bit easy for H.
- Next: lane A L6 "why like L3"; lane B L1→L3 distinctiveness; Feel UI clarity (lock button, "+1 TNT · 150 · NEED MORE", HOLD TO SEE).

## 13:00 (Lead, 10/12) — focus L1–10
- Lên next: 9aa7cfc (FIX-1258z ON, FIX-1278 pill ON; FIX-1279 cờ; L6 r1 lane A + L8 r3 lane B dưới ?wip=1), 11df7ba (L8 TNT 8→7 mặc định, ?l8live=1 = 8). Hash: chỉ màn 8 đổi; 46/46.
- Thẻ trước/sau: c125 (FIX-1258z/1278), c126 (L8 7 TNT).
- Đo: L7 r1 line @14 TNT 3/3, phê 3.7 (chờ Khai dòng 36). lvid r2: không giảm 'na ná' → tắt (Khai dòng 48). L6 = 'L3 lần nữa' 6/6 người → lane A r1 xung quanh.
- [ ] FIX-1279 copy mặc định ON (Feel đang làm), bỏ nhấp nháy.
- [ ] '+15% BONUS' trên thẻ kết quả là phần vượt 85 %, người chơi tưởng có thưởng (E10 nói thẻ CLEARED không hiện dòng này) — chủ: Art/UI, chờ giao.
- [ ] L7 %: silo nằm bẹp chỉ tính một nửa (tâm ≥ 1,5 m) — ghi chú cho Khai nếu chọn a.
- Đang làm: lane A L6 r1 · lane B chạy liền 1→10 trên 11df7ba · lane C L4 r1 (diff qua Level D) · Feel 'Skip ahead' · Level Art phương án biển L4/L6 (ac89fe2, chờ Khai).

## 14:00 (Lead, 10/12) — focus L1–10
- Lên next: d02f0ff (FIX-1279 'Tap the building' mặc định), 07f577e (L6 r1 lane A: tháp ở đầu chữ L; 'lại màn 3' 3/3→0/3, phê 2,3→3,7; ?l6live=1), cbd73b9 (FIX-1280 nút tua ghi ×3; ?fx1280=0). Thẻ c127–c129.
- L4 lane C: 2 vòng chưa đạt (r1 0/3 phê 3,2; r2 0/2 phê 3,0) → giữ live; vòng 3 = Cần Khai dòng 50 (docs lane C gộp vào next).
- [ ] FIX-1281 (Feel, cờ tắt): giữ lần chạm TNT lúc toà đang đổ, đặt khi tới lượt nếu chỗ đó còn đứng — đang đo.
- [ ] Lane B chạy liền 1→10 trên 07f577e → chọn việc tiếp cho lane A/C.
- [ ] '+15% BONUS' trên thẻ kết quả (chủ Art/UI) vẫn mở.

## 15:00 (Lead, 10/12) — focus L1–10
- Lên next (chỉ cờ/WIP, bản mặc định không đổi; hash L1/2/6/7/10/12 giống, 46/46): L6 r2 (?wip=1), L10 r3 (?wip=1), FIX-1281 (?fx1281=1, GIỮ TẮT: 2/3 người bị đặt TNT ngoài ý muốn, phê 4,0→3,7), FIX-1282 (?fx1282=1, đang đo), lvart L6 review.
- Đo: L2 2/3, phê ~4, thua do thói quen 'tường không phải chân' → giữ. Lane B chạy liền 1→10 (11df7ba): 20/30, phê 3,33, na ná 16,5/30; màn 8 phê 4,0 cao nhất; thấp: màn 5, 7 (2,7).
- [ ] Đề xuất cho Khai (hình mới): dấu TNT mờ hiện ngay khi chạm lúc toà đang đổ (điều kiện để FIX-1281 dùng được).
- [ ] L10 r3 (lane B) · L6 r2 (lane A) · FIX-1282 A/B (Feel) đang đo.

## 16:00 (Lead, 10/12) — focus L1–10
- Lên next: L10 TNT 11→12 mặc định (lane B 6fc70ae → 157b73f; phê 3,5→4,0, thắng lần đầu vẫn 1/3). L8: thử lại 8 TNT (ba6e75e) dựa trên số đo của bản màn 8 CŨ (lỗi của Lead: build Feel 542538b chưa có L8 r1/r2) → 8 TNT đo thật 3/3 thắng ngay 98–100 %, phê 3,7, quá dễ cho H → hoàn về 7 (Level D c1e092c → 5587c7f, hash L8 = 3afad0da như cũ). L6 r2 bỏ (phê 3,7→3,0), r1 giữ (05ad67c chỉ comment).
- Quy tắc mới cho mọi người đo: build tester phải merge origin/next mới nhất trước khi đo; báo kèm hash next đã dùng.
- [ ] Khai: Cần Khai dòng 51 (câu 'Try the Wrecking Ball first' màn 9), 52 (dạy luật 'nổ chân một bên' màn 10 trước khi thua), 53 (câu gợi ý khi thua màn 8), 48 thêm: tháp màn 6 luôn đổ về phía camera = chỉnh toà chính.
- [ ] Feel: FIX-1282 (b) mặc định BẬT chờ cổng kiểm (ws-feel 42adf8e); FIX-1283 (giữ 1–2 lần chạm trước khi dim hiện) + FIX-1284 (giữ lần chạm lúc nhà đang dựng, lần chơi đầu) đang đo 3+3 mỗi cái, play.js EARLY=1.
- [ ] Level D: 3 người mới L7→L8 trên 7 TNT (gộp với 3 người lane B = 6).
- [ ] Art/Khai: nhãn 'HARD' ở màn 8 bị tester thấy lạ; 'CLAIM ×2' đọc sai; chip quả cầu vs số trên tâm ngắm là 2 đơn vị khác nhau (by design, cần chữ/hình).
- Lane A, B, C: rảnh, chưa giao việc L1–10.

## 17:00 (Lead, 10/12) — focus L1–10
- Lên next: FIX-1282b (giữ lần chạm lúc quả cầu vung) BẬT (ff2e47b); L8 chốt 7 TNT (6 người: 4/6, thắng sát vạch, phê 3,9); docs Level D + lane C.
- Baseline chạy liền L1→10 (lane C, ff2e47b): 27/30 thắng lần đầu (quá dễ), phê 3,2, na ná 19,5/30. Sửa chạm không kéo phê lên → cần Khai (dòng 48–53).
- [ ] Feel: FIX-1284 BẬT + 1282b quiet (ws-feel 290a641) chờ cổng kiểm; đo camera lùi sau cú vung; chip quả cầu bật lại thay vì huỷ; L9 dừng 83 % còn 2 TNT.
- [ ] Khai: L8 toà chính nhìn như cái thùng ở 393 px (đổi dáng = đổi toà chính, sau số người thật) — Cần Khai dòng 54.
- FIX-1283 GIỮ TẮT (chỉ có ích kèm câu chữ dòng 51). Ví 0 xu = lỗi công cụ test, không phải game.

## 18:00 (Lead, 10/12) — focus L1–10
- Lên next: FIX-1284 (giữ lần chạm lúc nhà đang dựng) + 1282b không còn toast 'Wait' BẬT (af1db5b); FIX-1285 (chỉ cờ, TẮT, không giúp được); bằng chứng L9 83 % của lane C.
- Đo Feel: toà nghiêng khi gãy 1 chân (?fx1275lean=1) không đo được trên công cụ test (ảnh trễ) → thử trên điện thoại; 5/6 người: '1 chân chưa đủ mà không có gì báo' → Cần Khai dòng 55. Đếm quả cầu rối 5/6 → Cần Khai dòng 56. Bồn màn 9 'bật ra' = nắp mái nhẹ, không phải lỗi.
- L9 dừng 83 % còn 2 TNT: chưa rõ (không có log); FIX-1227 đã chặn khoá sai; lane C từ nay lưu replies.jsonl.
- [ ] Danh sách thử trên điện thoại (cần TestFlight, Khai): ×3 speed, camera lùi 0,3 s sau cú vung, toà nghiêng khi gãy chân.
- [ ] Feel: tự chọn vấn đề tiếp theo L1–10 (thuộc Feel, chỉ dùng thứ có sẵn, đo được).

## 10/12 19:00 Lead hourly
- Merged ws-feel 83fc781 + 01649da → next 1875a81 (FIX-1287 rotate lesson on L6, FIX-1288 retry build taps; both OFF). L1/4/6/8/10 hashes are unchanged and check-fix is 46/46.
- FIX-1287 waits for Khai on Cần Khai row 57 (rec a: pin rotate lesson to slot 6). The L6 hint "Drop the tall pavilion onto the row" can't be acted on (2/6) and has the same root as row 48 b. Fix the hint together with b.
- No Khai inputs, no reviews. Lanes A/B/C, Level and Feel are idle. L1–10 work waits on Khai rows 34, 36, 45–57 or a phone/TestFlight check.

## 10/12 20:00 Lead hourly
- L9 r1 live (next 202a867 + 55c02a7): tank body 1.0→4.8 m, so knocking the tank off scores ~16 % (was 4–9 %). Across 9 testers: ~6/9 first try (was 7/8, within noise). Level D bot check, 20 runs per cell: tank-first is not a trap. Good leg pairs win 20/20 either way; sloppy play wins 14/20 tank-first vs 12/20 legs-first. Card c134.
- FIX-1289 (L9 crosshair on the tank, ?fx1289=1) is merged OFF. It lifts first-swing tank hits 0/3→3/3, but first-try clears went 2/3→1/3 at n=3, so it stays OFF until real testers have played.
- No Khai inputs or reviews. The other lanes are idle and waiting on Khai rows (34, 36, 45–57) or TestFlight.

## 10/12 21:00 Lead hourly
- Merged ws-lvart cb4de47, the L9 r1 look pass. The tank reads the same, slightly darker wood, and needs no fix. Docs only.
- No Khai inputs or reviews. FIX-1289 stays OFF until real-tester numbers. All lanes are idle on Khai rows (34, 36, 45–57) or TestFlight.
