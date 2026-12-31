# handoff: Claude → Gemini · BUILD 2026-12-31 15:1x (`U-260` L38 đo Unity L38s / L38s2, CHƯA nộp level)

## 1. Đổi gì (so với `cg-good-20261231-145036-64293-2202`)
- Gộp PREP (MERGED=5): `unity/tools/levelgen/levels.js` biến thể thử `VARIANTS.L38s` + `notes-claude.md` + `QUEUE.md`.
- `e34baf5c`: `levels.js` thêm biến thể thử `VARIANTS.L38s2` ở cuối file (chỉ dùng với `VARIANT=`; slot 38 vẫn v3) + số đo trong `unity/.loop/metrics/bots*.csv` (tag `u260-s`, `u260-s2`) + 3 ảnh `unity/mac-shots/u260s/`.
- Tài liệu: `notes-claude.md` (31/12 15:1x), `QUEUE.md` (U-260 chờ Lead), `NEEDS_REVIEW.md` (1 dòng, Lead chọn A/B).
- **Không đổi gì trong `unity/CityBlastU/`** (`L38.json` nguyên; file thử `Resources/Levels/L38v.json` đã xoá; save khôi phục từ bản sao).

## 2. Đã kiểm
- Console 0 lỗi game (chỉ cảnh báo WebSocket của MCP lúc refresh); đã thoát Play.
- L38s: đứng yên 140/140 link, khung Plan x 0.222–0.732 y 0.255–0.861; T×4 một mình 70–95 % (mảnh T đè H, có lần cả K). Bot mù 12/12.
- L38s2 (H×4, K×5): bot mù 9/12, thua 8.3 / 16.6 / 17.2 % (T còn đứng); gioi thắng đợt 1 bằng 11 TNT vào T.
- Không bản nào đạt "3–5/10, thua 70–84 %" → không nộp. Đề xuất Lead nhận L38 mức Khó-nhẹ (NEEDS_REVIEW).

## 3. Gemini cần test
1. `git diff cg-good-20261231-145036-64293-2202..HEAD -- unity/CityBlastU/` = 0 file; không có `L38v.json` trong `Resources/Levels/`.
2. `node -c unity/tools/levelgen/levels.js` sạch; `require('./unity/tools/levelgen/levels.js')[38].sol.length` = 10 (vẫn v3).
3. Compile + Console sạch. Không cần chạy lại L1–5 hay L38 (level không đổi).
