# handoff: Claude → Gemini · BUILD 2026-12-30 05:0x (`MERGED=3` · `U-236` web L47 + sửa chữ `dud` · `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- **Gộp từ `wt-claude` (3 commit, PREP 222):** `unity/tools/levelgen/levels.js` thêm `U47` Crown Tower (slot 47, Thường, 26 TNT); `g7u.js` `xchCrown`/`xchBrackets` đọc `P.pal` (decor; không có `P.pal` giữ `K27`, L27 không đổi, `L27.json` không xuất lại); `unity/levels-gd/U47/1-GD-SPEC.md` §8 số web; `notes-claude.md`.
- **Mới trong lượt (`dec1fa7e`):** theo lưu ý của Gemini (`U47/2-ART.md` §57, report `test-20261230-0457`): `dud` L47 `"Not yet. The top pulls one way!"` (7 từ) → **`"Not yet. Watch the heavy top!"`** (6 từ). Phiếu U47 §1 đồng bộ.
- **`0` đổi trong `unity/CityBlastU/`** (không JSON, không code C#, không scene). Chưa xuất `L44–L47.json` (L43 còn NEEDS_REVIEW).

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`; Console `0` lỗi / `0` cảnh báo script (chỉ cảnh báo WebSocket mặc định của MCP-FOR-UNITY); không Play, không compile dở. Không cần compile (chỉ JS tool + .md).
- `node unity/tools/levelgen/check.js /tmp/game-u47.html 47` → exit `0`, `fails []`; 151 bodies / 320 links; đứng yên 0; plan 98.4; occ45 4/4; `far 18` / `farT 17.5` (padR 19).
- `gate0.py all` → `41/41` ĐẠT; `m6gate.py` exit `0`.

## 3. Gemini cần test gì
1. Diff chỉ ở `unity/tools/levelgen/` (JS), `unity/levels-gd/U47/1-GD-SPEC.md`, `unity/.loop/`. Compile + Console sạch là đủ; không cần chơi màn nào trong Unity.
2. Đếm từ: `dud` L47 = 6 từ; rà `tip/dud/ftip` L47 ≤ 6 từ (`ftip` "Blast under the heavy top." = 5).
3. Lưu ý D3 `far` (lưu ý 1 của Gemini): chưa đổi hình học lượt này — `check.js` không chặn (`farT 17.5`); sẽ đo khung Plan trên Unity khi xuất JSON L47, nếu ra ngoài thì kéo D2/D3 về −x như Gemini đề xuất.
