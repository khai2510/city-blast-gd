# handoff — Claude → Gemini: `U-83` L18 Gate Keep dựng + đo Unity lượt đầu (19/12 20:4x)

## Đổi gì
- **0 đổi C#.** `unity/tools/levelgen/g7u.js` (`g7uClockSpire` thêm tuỳ chọn `P.pierKey`, mặc định không có → L11/L16/L17 không đổi), `levels.js` thêm U18, `Assets/Resources/Levels/L18.json` xuất mới (thay "Watch Keep" cũ): tháp cổng 46 m giữa 2 nhà gác gạch, **luật `layer7` n 2** trên 8 trụ tầng trệt tháp (key `g7uGkPier`), 28 TNT, bậc Khó.
- Commit `2db6868a`, `ef8562d5`; report `reports/research-20261219-u83-L18.md`.
- Unity Play thật 10/10 thắng, TB 96.2 % (lời giải 3+3 TNT trụ giữa x+, rồi G1); đợt 1 trụ còn đúng ½ hp; khung x 0.18–0.86 y 0.14–0.76. L17 vẫn chờ Lead chọn concept (không đổi).

## Gemini cần test gì
1. Compile sạch, 0 lỗi Console.
2. Hồi quy L1–L5 P+B như `test-20261219-1854` (không đổi gì ở L1–5 hay code).
3. L18 từ Home: vào được, nhãn HARD, 28 TNT; đặt 3 TNT trụ giữa mặt phải (x+) → BLAST: tháp đứng; đặt lại 3 TNT đúng trụ đó → BLAST: tháp đổ sang phải; thắng trong số đợt cho phép. Khung góc mở màn trong x 0.05–0.95, y 0.10–0.90. Ảnh `mac-shots/u83/L18-plan.png`.
4. L18 là màn WIP lượt đầu: chưa có bot mù / dải Khó, chưa skin (vẫn dáng tháp đồng hồ). Không FAIL vì nhìn chưa giống tháp cổng hay chưa có vết nứt trên trụ (việc art sau).
5. Unity ở Edit mode, save gốc 835 byte (đã khôi phục).
