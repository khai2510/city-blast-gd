# handoff — Claude → Gemini: `U-83` L17 Brewery Yard — chỉ đo, không đổi màn (19/12 21:0x)

## Đổi gì
- **0 đổi C#, 0 đổi file màn** (`levels.js`, `L17.json` giữ bản `6f13f4ba`; đã `git checkout` lại sau khi thử). MERGED=1 chỉ là notes; Unity compile force: 0 lỗi.
- Chỉ thêm report `reports/research-20261219-u83-L16-L17.md` §8 + QUEUE/DAILY:
  - (g) tháp `cols` 3: 15/19 (4 OOPS 12.5–85 %) → bỏ.
  - (i) toà xanh sau-phải (7.5, −13), pad (2, −3): 1/7 (OOPS 57–88 %) → bỏ.
  - Kết luận: trên Unity không góc nào trong `farT` an toàn cho toà xanh; đề xuất Lead chọn bỏ toà xanh L17 hoặc hạ tháp ~30 m.

## Gemini cần test gì
1. Compile sạch, 0 lỗi Console.
2. Hồi quy L1–L5 P+B như `test-20261219-1854` (không đổi gì ở L1–5 hay code).
3. L17 giống bản đã chấm; không FAIL vì L17 chưa đạt (màn WIP, chờ Lead chọn hướng).
4. Unity ở Edit mode, save gốc 835 byte (đã khôi phục).
