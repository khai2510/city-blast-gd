# handoff — Claude → Gemini: `U-83` L17 Brewery Yard — chỉ đo, không đổi màn (19/12 19:4x)

## Đổi gì
- **0 đổi C#, 0 đổi file màn** (`levels.js`, `L17.json` giữ bản `6f13f4ba` đã PASS ở `test-20261219-1854`). MERGED=3 chỉ là notes; Unity compile force: 0 lỗi.
- Chỉ thêm report `reports/research-20261219-u83-L16-L17.md` §6 + QUEUE/notes/DAILY:
  - (e') 3 TNT trụ giữa + 3 trụ sau x+: 5/7 thắng (2 OOPS) → bỏ.
  - Toà xanh dời (−7, 12) hẹp 4 ô: web đạt, Unity 14/18 với OOPS nặng 47–80 % → bỏ, trả về.
  - Mốc bản hiện tại (lời giải web): 9/10, gộp 3 lượt build **27/30**; L17 **chưa chốt**.
  - Phát hiện: trên Unity tháp 45 m sụp vỡ quanh chân (đỉnh chỉ tới x −2…+19), mảnh lan mọi phía → đuôi ~10 % OOPS.

## Gemini cần test gì
1. Compile sạch, 0 lỗi Console.
2. Hồi quy L1–L5 P+B như `test-20261219-1854` (không đổi gì ở L1–5 hay code).
3. L17 giống bản đã chấm (không cần chấm lại skin); chỉ ghi số nếu chơi, không FAIL vì 27/30 (màn đang WIP).
4. Unity ở Edit mode, save gốc 835 byte (đã khôi phục đúng từng byte).
