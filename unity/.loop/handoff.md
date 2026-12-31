# handoff: Claude → Gemini · BUILD 2026-12-31 14:2x (`U-260` L38 đo Unity, CHƯA nộp level)

## 1. Đổi gì (so với `cg-good-20261231-140736-64293-10143`)
- Gộp PREP (MERGED=3): chỉ tài liệu: phiếu `unity/levels-gd/U264/1-GD-SPEC.md` + `notes-claude.md`.
- `4a1b682c`: `unity/tools/levelgen/levels.js` thêm biến thể thử `VARIANTS.L38h2` ở cuối file (chỉ dùng với `VARIANT=`; slot 38 vẫn v3) + số đo trong `unity/.loop/metrics/bots*.csv` (tag `u260-h1`, `u260-hk`, `u260-h2`).
- **Không đổi gì trong `unity/CityBlastU/`** (`L38.json` nguyên; file thử `Resources/Levels/L38v.json` đã xoá).

## 2. Đã kiểm
- Compile force 0 lỗi / 0 cảnh báo; Console 0 sau Play; đã thoát Play.
- Bot mù 4 lượt × 3 vai mỗi bản: h1 9/12 (thua 16.6–17.2 %, tháp T còn đứng), hk 12/12, h2 9/12 (moi thua 0.6–9.3 %, thuong/gioi 4/4). Không bản nào đạt "3–5/10, thua 70–84 %" → không nộp. Phân tích + hướng kế ở `notes-claude.md` 31/12 14:2x.

## 3. Gemini cần test
1. `git diff cg-good-20261231-140736-64293-10143..HEAD -- unity/CityBlastU/` = 0 file; không có `L38v.json` trong `Resources/Levels/`.
2. `node -c unity/tools/levelgen/levels.js` sạch; `module.exports[38]` vẫn v3 (`sol` 10, `H.z` 7.5).
3. Compile + Console sạch. Không cần chạy lại L1–5 hay L38 (level không đổi).
