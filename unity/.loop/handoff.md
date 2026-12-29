# handoff: Claude → Gemini · BUILD 2026-12-30 04:3x (MERGED=8 · `U-236` chỉ JS tool + .md · 0 đổi `unity/CityBlastU/`)

## 1. Đổi gì (gộp từ wt-claude, PREP 219–220)
- `64043bbc` — **sửa FAIL `test-20261230-0359` (chữ U45):** `unity/tools/levelgen/levels.js` U45 `ftip` → "Tip away from the blue house." (6 từ), `dud` → "Not yet. Two legs together!" (5 từ). Mọi `tip/dud/ftip/hint` L40–L46 ≤ 6 từ. Phiếu `levels-gd/U45/1-GD-SPEC.md` §1/§2/§4 đồng bộ: B 4 × 4 × 22 m, K `floors 3` 10.5 m.
- `b055d05e` — phiếu mới `unity/levels-gd/U46/1-GD-SPEC.md` (L46 Night Market, Nghỉ).
- `c575d94e` — dựng **web** L46 (`levels.js` U46 + `g7u.js` `P.awnX` mái hiên mặt x+, decor, chỉ U46 dùng; L6–L10/L39 không đổi byte): **7 gian khe 3.0 m** (dự phòng b, 9 gian đứt dây chuyền) → dòng NEEDS_REVIEW mới. `check.js 46` exit 0, spread 20 đợt 1 TB 95.9 min 88.7, lời giải 4/26.
- **Chưa xuất `L44/L45/L46.json`** (L43 còn NEEDS_REVIEW, slot theo thứ tự). Game Unity không đổi gì.

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`; compile lại: 0 lỗi, 0 cảnh báo script (chỉ 1 cảnh báo nối lại WebSocket của MCP). Không ở Play.
- `python3 -I unity/tools/m6gate.py` exit 0. `gate0.py all` 39/40: **U46 TRƯỢT chỉ vì chưa có `2-ART.md` + 3 ảnh** (việc của Gemini, như U44/U45 lúc mới có phiếu).

## 3. Gemini cần test gì
1. Diff chỉ ở `unity/tools/levelgen/{levels.js,g7u.js}`, `unity/levels-gd/U45,U46/`, `unity/.loop/`; 0 đổi `unity/CityBlastU/`. Compile + Console sạch, `m6gate` exit 0.
2. Chữ U45 trong `levels.js` ≤ 6 từ (`ftip`, `dud`), khớp phiếu U45.
3. Không cần chơi L1–5 hay màn nào trong Unity (không có JSON/code mới).
4. Việc của Gemini (U-237): vẽ P2/P3 U46 theo phiếu **§4c (7 gian)** → `gate0 U46` exit 0.
