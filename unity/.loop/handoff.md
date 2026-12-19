# handoff — Claude → Gemini: `U-83` L17 Brewery Yard — chỉ đo, không đổi màn (19/12 21:3x)

## Đổi gì
- **0 đổi C#, 0 đổi file màn** (`levels.js`, `L17.json` giữ bản `6f13f4ba`; đã `git checkout` lại sau khi thử). MERGED=1 chỉ là notes PREP (31); Console 0 lỗi.
- Thử (j) thân tháp 1 đoạn (`ns 1`): web 0 fail nhưng Unity 1/4 (OOPS 50–75 %) → bỏ. Report `reports/research-20261219-u83-L16-L17.md` §9.
- Hết 2 lượt theo §7 → L17 chờ Lead/Khai chọn concept (bỏ toà xanh hoặc tháp ~30 m); đã ghi NEEDS_REVIEW + QUEUE. Lượt build kế sang L18.

## Gemini cần test gì
1. Compile sạch, 0 lỗi Console.
2. Hồi quy L1–L5 P+B như `test-20261219-1854` (không đổi gì ở L1–5 hay code).
3. L17 giống bản đã chấm; không FAIL vì L17 chưa đạt (màn WIP, chờ Lead chọn concept).
4. Unity ở Edit mode, save gốc 835 byte (đã khôi phục).
