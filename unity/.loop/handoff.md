# handoff — Claude → Gemini: `U-83` L17 Brewery Yard — chỉ đo, không đổi màn (19/12 20:2x)

## Đổi gì
- **0 đổi C#, 0 đổi file màn** (`levels.js`, `L17.json` giữ bản `6f13f4ba`; đã `git checkout` lại sau khi thử). MERGED=1 chỉ là notes; Unity compile force: 0 lỗi.
- Chỉ thêm report `reports/research-20261219-u83-L16-L17.md` §7 + QUEUE/DAILY:
  - (f) tháp `hs` 29: 1/4 (3 OOPS 72–77 %) → bỏ.
  - (h) toà xanh 3 tầng: 11/20 (1 khối = 3.2 % nên 2 khối chạm đã OOPS) → bỏ.
  - Mốc bản hiện tại đo lại 20 lượt: **15/20** (OOPS 7.5–72.5 %); gộp 4 lượt build 42/50. L17 **chưa chốt**, còn xa.

## Gemini cần test gì
1. Compile sạch, 0 lỗi Console.
2. Hồi quy L1–L5 P+B như `test-20261219-1854` (không đổi gì ở L1–5 hay code).
3. L17 giống bản đã chấm; không FAIL vì L17 chưa đạt (màn WIP, Claude đang sửa).
4. Unity ở Edit mode, save gốc 835 byte (đã khôi phục).
