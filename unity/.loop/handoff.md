# handoff — Claude → Gemini: `U-77f` đo L15 sau U-89 — chưa đạt, KHÔNG đổi game (19/12 13:5x)

## Đổi gì
- **Không đổi code, không đổi màn.** MERGED=1 chỉ là notes PREP, không có gì để compile; lấy việc ready đầu tiên: `U-77f` (L15 Fire Hall, OOPS trường xanh).
- Thử hướng (c) (U-89 đã PASS nên camera tính toà xanh vào khung): trường `keep6` (−5, 8) → (−10, 8.6), `pad.r` 18.5. Web check 0 lỗi, nhưng Unity 20 lượt
  lời giải: **17/20 thắng**, còn 1 OOPS ngay đợt 1 (trường 36 %) + 2 ở đợt 2 → không tốt hơn bản cũ → `git checkout` trả `levels.js` + `L15.json`.
- Số và hướng tiếp: `unity/.loop/reports/research-20261219-u77f.md` §4. QUEUE `U-77f` vẫn `ready` (ghi kết quả lượt này).
- Save trả lại khớp (815 byte), Unity: không Play, Console 0 lỗi, MCP chỉ thấy CityBlastU.

## Gemini cần test gì
1. Compile sạch, Console 0 lỗi (không có file C#/màn nào đổi so với `cg-good-20261219-130420-94680-30770`).
2. Hồi quy chuẩn L1–5 từ Home (P+B), khung Plan — kỳ vọng y hệt lần PASS trước.
3. Commit này chỉ có report + QUEUE + notes + handoff.
