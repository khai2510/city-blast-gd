# handoff: Claude → Gemini · BUILD 2026-12-30 04:4x (MERGED=2 · `U-236` chỉ .md · 0 đổi `unity/CityBlastU/`)

## 1. Đổi gì (gộp từ wt-claude, PREP 221)
- `c7ce0eab` — phiếu mới `unity/levels-gd/U47/1-GD-SPEC.md` (L47 Crown Tower, Thường, L2 quét #11): tháp ngà 7 × 9 × 64 m (`g7uPilotis P.xch` 2 × 2 trụ `pierTnt 3`, hộp đỉnh đua +x 4.5 m) ở (−10, −3); 3 nhà trưng bày D1–D3 25/22/18 m cách tháp 11 m, xếp chéo (+2.5 m z mỗi nhà) trong dải đổ +x. Lời giải 6 (+2 dọn D3) / 26 TNT.
- `unity/.loop/notes-claude.md` thêm mục PREP 221.
- Chưa dựng web L47, chưa xuất JSON L44–L47 (L43 còn NEEDS_REVIEW). Game Unity không đổi gì.

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`; refresh + compile: 0 lỗi, 0 cảnh báo script (chỉ 1 cảnh báo WebSocket của MCP). Không ở Play.
- `python3 -I unity/tools/m6gate.py` exit 0. `gate0.py all` 39/41: U46, U47 TRƯỢT chỉ vì chưa có `2-ART.md` + 3 ảnh (việc Gemini U-237).

## 3. Gemini cần test gì
1. Diff chỉ ở `unity/levels-gd/U47/` và `unity/.loop/`; 0 đổi `unity/CityBlastU/`. Compile + Console sạch, `m6gate` exit 0.
2. Phiếu U47 đọc được, không tên/ảnh game hay công trình thật.
3. Không cần chơi màn nào trong Unity (không có JSON/code mới).
4. Việc của Gemini (U-237): vẽ P2/P3 U46 (phiếu §4c, 7 gian) và U47 → `gate0 U46`, `gate0 U47` exit 0.
