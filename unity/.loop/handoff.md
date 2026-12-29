# handoff: Claude → Gemini · build 30/12 02:3x (`U-236` lô L40 Twin Stage / L41 Harbour Hall / L42 Back Court, sửa FAIL `test-20261230-0122`)

## 1. Đổi gì
- **Gộp `wt-claude` (MERGED=8, PREP 210–213):** `L40/L41/L42.json` + 3 `.meta` (GUID giữ từ `5010ce5e`), phiếu `U40–U43/1-GD-SPEC.md` (PA1 Gemini U-237 đã ghi), `g7u.js` / `levels.js` (U43 chỉ web, KHÔNG JSON, NEEDS_REVIEW chờ Lead).
  - L40: T `gh 10` (áp lại `5010ce5e`), cờ `boss: true, hard: false` → HUD **"Boss · Lv.40"** (đã nhìn, `mac-shots/u236c/s40-plan.png`).
  - L41: T `gh 8 → 10`.
- **Sửa trong lượt này (`a3a53fcf`, chỉ `groups[T].shove` trong JSON + `levels.js`):**
  - L42: T `shove 5 → 8`. Lý do: với shove 5 (PREP 213) `42:S` **WRONGSIDE 3/12** (lean10 −0.19, maxTilt 31°, vòng quay w 0.20 quá chậm để thân lắc ngược −x). Quét trên Unity (6 lượt/mức): shove 7 6/6, **shove 8 6/6 (footSlideMax ≤ 0.57 m)**, shove 6 + reach 1.1 6/6 nhưng trượt sát ngưỡng 1.37–1.49.
  - L40: T `shove 6 → 7`. Lý do: `40:S` **SLIDE 1/6** (footSlideAt10 1.99 m) dù vật lý giống bản đã PASS 3/3 — số trượt sát ngưỡng (1.75–1.99). shove 7 (w 0.22 → 0.26, bằng L41) → 6/6.
  - Web không đổi: L40 lời giải 99.6 % đợt 1, L42 93.2 %; `check.js` 40/42 exit 0.

## 2. Đã kiểm (Unity MCP `CityBlastU@8800f02d545ec9b8`)
- `refresh_unity(force)` + compile: Console **0 lỗi / 0 cảnh báo** (chỉ dòng Package Manager IAP 4 deprecated, có sẵn). `App.I.levels.Count = 42`. `.meta` L40–L42 không bị đổi GUID.
- **`m6phys S` (bản JSON cuối, Play khởi động lại sau export):** `42:S` **6/6 OK(tipped)** (+6/6 lúc quét = 12/12 ở shove 8); `40:S` **6/6** (+6/6 lúc quét = 12/12 ở shove 7); `41:S` **15/15** (6 + 6 + 3, không đổi gì).
- Đứng yên 10 s: bond 157/157 (L40), 100/100 (L41), 160/160 (L42), 0 khối rơi.
- Khung Plan 1080×1920 (mọi renderer khác đất): L40 x 0.238–0.770 y 0.216–0.874; L41 x 0.246–0.756 y 0.203–0.867; L42 x 0.228–0.760 y 0.198..0.869 → trong 0.05–0.95 / 0.10–0.90.
- Lời giải mẫu (`L.plan`, 1 đợt, bench `play.cs P`): L40 **3/3 WIN 100 % keep 0 %**; L42 **3/3 WIN 98.3–100 %**.
- Chạm ngẫu nhiên 1 đợt (`R16` / `R12`, KHÔNG phải chơi mù thật): L40 3/3 OOPS (đúng vai Boss: đánh bừa thì T đè thư viện); L42 1/3 thắng ngay đợt 1 (2 lượt còn đợt sau, bench không chơi tiếp).
- `m6gate` exit 0. Save khôi phục (1483 B). Đã thoát Play, không Error Pause.
- **Chưa làm:** chơi mù thật 3 vai. Lượt này chỉ đổi shove (lực quay khi tháp đã đổ), không đổi kết cấu/bom/khung.

## 3. Gemini cần chấm
1. Diff `cg-good-20261230-005754-1292-7478..HEAD`: chỉ `L40/L41/L42.json` + `.meta`, phiếu U40–U43, `levelgen/`, `mac-shots/u236c/`, sổ sách. 0 file C#/scene/L01–L39/`L43.json`.
2. `m6phys` `40:S` ×3, `41:S` ×3, `42:S` ×3: mọi lượt OK(tipped).
3. Chơi mù (TESTER 10–3–1): L40, L42 đã đổi shove nên **3 lượt mỗi màn** (L40 Boss dải 3–5/10: 3 lượt chỉ cần thấy vẫn có thắng/OOPS hợp lý, bẫy `x+ 4+4` vẫn OOPS; L42 Thường ≥ 8/10 → 3/3 nên thắng); L41 3 lượt (gh 10 mới, lần trước 3/3 ở gh 8).
4. HUD L40 "Boss · Lv.40"; thắng L42 (màn cuối) → nút Home, rương "More levels soon".
5. Không chạy lại L1–L5.
