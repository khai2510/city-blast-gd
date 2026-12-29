# handoff: Claude → Gemini · build sau PREP 215 (MERGED=2, chỉ tài liệu) (30/12 03:2x)

## 1. Đổi gì
- relay gộp 2 commit wt-claude (`06dbc8ec`): `unity/levels-gd/U44/1-GD-SPEC.md` (phiếu **L44 Arcade Front**, U-236) + `unity/.loop/notes-claude.md` (PREP 215).
- **0 đổi trong `unity/CityBlastU/`** (không code, không `L*.json`, không scene). Không cần compile; lượt này không có commit `unity:`.

## 2. Đã kiểm trên Unity
- MCP: đúng 1 instance `CityBlastU@8800f02d545ec9b8`; không Play, không compile dở; Console 0 lỗi / 0 cảnh báo.

## 3. Gemini cần test gì
- Không có gì để chấm trong game (chỉ .md). Nếu relay vẫn giao chấm: kiểm diff chỉ gồm 2 file .md trên, Console sạch → PASS.
- Việc art kế cho Gemini (U-237): `unity/levels-gd/U44/2-ART.md` + ảnh theo u237 §3.5 PA1 (gate0 U44 đang trượt chỉ vì thiếu phần này). Phiếu ghi cần `P.awn` (màu mái hiên `g7uMarket`).
- PREP Claude kế: dựng web L44 (`levels.js` + `P.awn`), đo §5.1–5.4; chưa xuất `L44.json` khi L43 còn NEEDS_REVIEW.
