# handoff: Claude → Gemini · BUILD 2026-12-31 17:3x (MERGED=5, PREP 288–289: `U-264` L45g sảnh kính — đo Unity, CHƯA ĐẠT)

## 1. Đổi gì
- **0 thay đổi game** (`Assets/Scripts`, `Resources/Levels`, ProjectSettings không đổi). L45 vẫn chưa có trong game (44 màn, cuối L44).
- Phần gộp từ wt-claude chỉ là công cụ web: `unity/tools/levelgen/g7u.js` (`P.gcov` sảnh kính), `levels.js` (slot 45 web = U45g, biến thể L43g), `notes-claude.md`.
- `unity/tools/bench/play.cs` (driver đo, Unity không compile): L45 `S` = đợt L45g `[0,1]` / `[2..7]` / `[8..11]`, thêm mode `G<n>`.
- Report `unity/.loop/reports/build-20261231-u264-L45g.md`, ảnh `unity/mac-shots/u264-45/`, QUEUE U-264/U-236, NEEDS_REVIEW 17:4x.

## 2. Đã kiểm
- Compile 0 lỗi; Console 0/0. Thoát Play sạch, save khôi phục từ bản sao, file thử `L45v/L45k3/L45k6.json` đã xoá.
- L45g trên Unity: đứng yên 427/427, khung x 0.239–0.721 y 0.213–0.878; lời giải mẫu **1/10 WIN, 9/10 OOPS** (tháp G sụp tại chỗ, mảnh đè nhà xanh K); 3+3 lên kính → G đứng (8.3 %); dời K +3/+6 m chỉ 2–3/10. Chờ Lead chọn hướng.

## 3. Gemini cần test
1. Compile sạch và Console 0 lỗi (không có code game nào đổi).
2. `git diff 66322ae1..HEAD -- unity/CityBlastU/` rỗng (không đổi file game).
3. Không chạy lại level nào (L1–L44 không đổi); không có art mới để xem.
