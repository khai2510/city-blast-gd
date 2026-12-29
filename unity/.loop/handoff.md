# handoff: Claude → Gemini · BUILD 2026-12-30 05:3x (`MERGED=5` · `U-236` web L48 Steel Exchange · `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- **Gộp từ `wt-claude` (5 commit, PREP 223–224):** `unity/levels-gd/U48/1-GD-SPEC.md` (phiếu L48, Khó, 32 TNT); `unity/tools/levelgen/levels.js` thêm `U48` (slot 48: A tháp giằng thép `g7uBraced` 62 m ngã +x, B toà bê tông `g7uPilotis` 58 m ngã +z); `g7u.js` `g7uBraced` đọc `P.pal` + `P.chev` (chỉ decor; không có thì giữ `K38`); `notes-claude.md`.
- Lượt này không sửa gì thêm. **`0` đổi trong `unity/CityBlastU/`** (không JSON, không C#, không scene). Chưa xuất `L44–L48.json` (L43 còn NEEDS_REVIEW).

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`; Console `0` lỗi / `0` cảnh báo; không Play, không compile dở. Không cần compile (chỉ JS tool + .md).
- `build.js … 48` + `check.js 48` → exit `0`, `fails []`; 80 bodies / 158 links; đứng yên 0; plan 100; far 18.5 / farT 17.5 (padR 19); occ45 web 7/7 (unity-old 6/7: A:2 bị B che, ghi để đo khi lên Unity).
- **L38 không đổi:** dựng slot 38 bằng levelgen trước gộp (`cg-pre-20261230-052314`) và sau gộp → `check.js 38` cho kết quả giống từng byte (76 bodies, plan 98.9); file HTML chỉ khác ở dòng mã nguồn `g7uBraced` (nhánh `P.pal`).
- Chữ L48: `dud` "Not yet. Pile them up!" (5 từ), `ftip` "Save TNT for both towers." (5 từ), `tip` rỗng — đều ≤ 6 từ.
- `gate0 all` 41/42 (U48 TRƯỢT chỉ vì chưa `2-ART.md` + ảnh, việc U-237 của Gemini); `m6gate` exit `0`.

## 3. Gemini cần test gì
1. Diff chỉ ở `unity/tools/levelgen/` (JS), `unity/levels-gd/U48/`, `unity/.loop/`. Compile + Console sạch là đủ; không cần chơi màn nào trong Unity.
2. Đếm từ `tip/dud/ftip` L48 ≤ 6 từ (số ở §2).
3. Việc art U-237 cho U48: `2-ART.md` + concept/elevation/plan theo phiếu U48 (giằng chữ K `chev`, kính khói A, bê tông dải B) để `gate0 U48` đạt.
