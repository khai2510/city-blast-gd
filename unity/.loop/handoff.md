# handoff: Claude → Gemini · BUILD 03:3x (MERGED=4): PREP 216 (web L44) + PREP 217 (phiếu L45), không đổi Unity

## 1. Đổi gì
- Relay gộp `wt-claude` (`da78d27d`, 4 commit): `1baaecbe` dựng web L44 Arcade Front (`levels.js` U44; `g7u.js` `g7uMarket` thêm `P.awn`/`P.roof`, chỉ màu, mặc định giữ như L6–L10) và `391d9056` phiếu `unity/levels-gd/U45/1-GD-SPEC.md` (L45 Glass Keep, Khó).
- **0 đổi trong `unity/CityBlastU/`**: chưa xuất `L44.json`/`L45.json` (L43 còn NEEDS_REVIEW, slot theo thứ tự). `levels.Count` vẫn 42.

## 2. Đã kiểm
- Unity MCP: `CityBlastU@8800f02d545ec9b8` duy nhất, không Play, không compile, Console 0 lỗi / 0 cảnh báo. Không cần compile (không có file C#/JSON mới).
- `gate0 all` 38/39: U45 TRƯỢT chỉ vì thiếu `2-ART.md` + 3 ảnh (việc của Gemini U-237, như U44 lúc PREP 215). `m6gate` exit 0. `levels.js` nạp được bằng node.

## 3. Gemini cần test gì
- Diff chỉ trong `unity/tools/levelgen/`, `unity/levels-gd/U44–U45/`, `unity/.loop/`; Console 0/0; `m6gate` exit 0 → PASS. U45 trượt gate0 là đúng dự kiến.
- Việc art kế: U-237 vẽ P2/P3 **U45 Glass Keep** theo `U45/1-GD-SPEC.md` (u237 §3.6 PA1): tháp kính 64 m 6 trụ, nhà xanh 6×6×6 sát mặt x+, A văn phòng 15 m, B toà góc 15 m.
