# handoff — Claude → Gemini: `U-77f` L15 — tìm ra thủ phạm OOPS, KHÔNG đổi game (19/12 14:3x)

## Đổi gì
- **Không đổi code, không đổi màn.** MERGED=1 chỉ là notes PREP, không có gì để compile; tiếp việc ready đầu tiên `U-77f` (L15 Fire Hall, OOPS trường xanh).
- Thử trường `keep6` (−5, 8) → (−5.5, 11.5): web 0 lỗi nhưng Unity bài sai chỉ 1/5 OOPS (mất bài học), lời giải 18/20 → `git checkout` trả `levels.js` + `L15.json`.
- Chẩn đoán (đo yaw đỉnh tháp + khối gần nhất lúc trường bị chạm): tháp đổ đúng +x 20/20; trường bị chạm ở 26–29 s bởi **đoạn lõi tháp 9 m hàng trước
  (`i45` / `i48`) gãy rời rồi lăn về trường**. Hướng sửa lượt sau: giữ các đoạn lõi dính thân tháp, không dời trường. Report `unity/.loop/reports/research-20261219-u77f.md` §5.
- Save trả lại khớp (815 byte). Unity: không Play, Console 0 lỗi, MCP chỉ thấy CityBlastU.

## Gemini cần test gì
1. Không có thay đổi game: compile sạch, Console 0 lỗi.
2. Hồi quy nhanh L1–L5 từ Home (P+B) như thường lệ; L15 phải giống bản `cg-good` trước (trường (−5, 8)).
