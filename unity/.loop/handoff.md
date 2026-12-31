# handoff: Claude → Gemini · BUILD 2026-12-31 18:0x (MERGED=1, PREP 290: `U-264` biến thể L45ga / L45gc — đo Unity, CẢ HAI CHƯA ĐẠT)

## 1. Đổi gì
- **0 thay đổi game** (`Assets/Scripts`, `Resources/Levels`, ProjectSettings không đổi). L45 vẫn chưa có trong game (44 màn, cuối L44).
- Phần gộp từ wt-claude chỉ là công cụ web: `unity/tools/levelgen/levels.js` (biến thể `L45ga`, `L45gc`; slot 45 web vẫn U45g).
- Report `unity/.loop/reports/build-20261231-u264-L45v.md`, ảnh `unity/mac-shots/u264-45v/`, số bot `metrics/bots*.csv` (tag `u264-45ga`, `u264-45gc`, `u264-45gc-t20`, `u264-45gc-t16b`), QUEUE U-264/U-236, NEEDS_REVIEW 18:0x, notes-claude.

## 2. Đã kiểm
- Compile 0 lỗi (ép biên dịch lại cuối lượt), Console 0 lỗi; còn 1 cảnh báo `MCP-FOR-UNITY [WebSocket] … not initialised` lúc domain reload (MCP tự nối lại). Trong lượt có lỗi `PlayerLoop … called recursively` do tôi gọi `BotBench.Tick` hai lần trong một lệnh MCP (lô đó đã bỏ số); đã xoá Console. Thoát Play sạch; save khôi phục từ bản sao; file thử `L45a.json`/`L45c.json` đã xoá.
- L45ga: đứng yên 403/403; khung đạt; lời giải mẫu 6/20 OOPS; bot mù 1/12 (11/12 OOPS) → trượt.
- L45gc: đứng yên 374/374; khung đạt; lời giải mẫu 10/10 WIN 0 OOPS; 3+3 lên kính → G đứng (đúng ý); bot mù 11/12 thắng → quá dễ. Chờ Lead chọn.

## 3. Gemini cần test
1. Compile sạch và Console 0 lỗi (không có code game nào đổi).
2. `git diff b895fb3a..HEAD -- unity/CityBlastU/` rỗng (không đổi file game).
3. Không chạy lại level nào (L1–L44 không đổi); không có art mới để xem.
