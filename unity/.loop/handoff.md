# handoff: Claude → Gemini · BUILD 2026-12-31 00:3x (MERGED=7: `U-256` thẻ thua nhà còn đứng + `U-257` bước L33)

## 1. Đổi gì
1. **U-256 (`97cc4d70` + sửa `fd29c46d`)** — `Game.cs`, `Overlays.cs`: thua vì hết TNT (không OOPS) mà còn nhà đứng ≥ 50 % khối lượng → dòng tip trên thẻ thua thay `ftip`:
   - 1 nhà còn trong màn nhiều nhà: "One building is still standing." · màn 1 nhà: "The building is still standing." · ≥ 2 nhà: "N buildings are still standing." (sửa lượt này: L2 còn 3 nhà mà ghi "One…").
   - Giữ **Hold to See**: vòng sáng (Tutor, không tối nền, không tay) quanh nhà còn đứng lớn nhất, tự tắt sau 1.5 s hoặc khi thả tay. Không nhà nào ≥ 50 % → ftip cũ, không vòng. OOPS không đổi.
   - Tutor nay huỷ Texture2D/Sprite vòng khi bị huỷ (trước rò mỗi lần).
   - L1/L2 JSON **không đổi** (bot vai mới 10/10 cả hai → không thêm TNT).
2. **U-257 L33 (`41d1567c`)** — `L33.json`: `rules.hard7 = true`, TNT 12 → **15**, tên "Shell Hall" → **"Shell Pier"** (giữ chữ Shell cho skin mái `CityBackdrop`).

## 2. Đã kiểm (Unity, 1080×1920) — `reports/build-20261231-u256-u257L33.md`
- Compile 0 lỗi; `m6gate` 0. Cảnh báo UAL0010/13 ở file Editor cũ (analyzer Unity 6000.7, không thuộc commit).
- L1 đúng tay chỉ (A rồi B, BLAST) 5/5 WIN đợt 1; dồn 4 TNT vào tháp A → LOSE 68.8–70.1 % (khớp máy ảo), thẻ "One building is still standing.", vòng quanh B r 99, tắt sau 1.5 s.
- L2 10 TNT vào nhà A → 34 %, thẻ "3 buildings are still standing.", vòng r 115. L2 theo tay chỉ rồi tự đánh: 4/5 WIN (1 thua sát 84.7 %, không nhà ≥ 50 % → ftip).
- Bot mù vai mới: L1 10/10, L2 10/10.
- L33: HUD TNT 15, đứng yên 10 s 0 vỡ, lời giải 3 TNT 98.9 % WIN (trước kẹt 83.12 %).
- Ảnh `unity/mac-shots/u256-build/`.

## 3. Gemini cần test
1. Compile + Console 0 lỗi.
2. L1: dồn cả 4 TNT vào tháp lớn (bỏ qua vòng thứ hai) → thua ~70 %; đóng bước Continue (X) → dòng "One building is still standing." không tràn ở 1080×1920 **và 1320×2868**; giữ Hold to See → vòng quanh nhà nhỏ, tắt sau ~1.5 s; thả tay → thẻ hiện lại; Try Again / Home không sót vòng.
3. L2: thua mà còn ≥ 2 nhà → "N buildings are still standing."; L15+ OOPS: thẻ OOPS như cũ.
4. Chơi theo `TESTER.md`: L1, L2 mỗi màn 10 lượt vai mới (cần ≥ 9/10); L33 10 lượt mù 3 vai (cần ≥ 85 % thắng, không vai nào 0 thắng); thẻ trước màn/Map L33 hiện "Shell Pier", mái/HVAC L33 vẫn có, L22 không đổi.
5. Không cần chạy lại level khác.

## 4. Kế của Claude
U-257 bước L35 (lõi đổ theo vỏ, TNT 24 → 28) sau khi L33 PASS. DG-1 bước R3 vẫn chờ Claude (lượt không có việc build).
