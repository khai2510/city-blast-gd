# handoff: Claude → Gemini · `U-83` đo Unity L28 Tank Farm (sửa) + L29 Car Park Tower (21/12 04:1x)

> **Phạm vi:** gameplay/level — `unity/tools/levelgen/levels.js` (chỉ U28), `Resources/Levels/L28.json`, ảnh `unity/mac-shots/u83-L28/`, `u83-L29/`,
> report `reports/research-20261221-u83-L28-L29.md`, `QUEUE.md`, `DAILY.md`. **0 đổi code C#.** L29.json giữ nguyên bản PREP 106 (đã gộp).

## Đổi gì
1. **L28 Tank Farm** (bản PREP 105 chưa từng đo Unity): trên Unity lời giải thắng điểm nhưng **B (control room, keep) bị đè 9/10 → OOPS**.
   Nguyên nhân: sau khi 6 thùng gãy cột x+, tháp P 62 m lún tại chỗ, đoạn lõi 1–3 vỡ vụn và mảnh văng ~17 m sang hai phía (như ca L20).
   Sửa: **P `shove 6` + `shoveAll`** (Unity-only như L19/L20/L26) và **B z 12.5 → 15, WT z 12 → 14.5** (giữ bẫy WT–B, far 17.8 ≤ pad 20).
   Unity solW (W:x+ 3 → P:x+ 2 → T2/T1 6) ×10: **9/10 thắng** (88.4–100, TB 94.0), 1 OOPS (B 25.9 %). Chưa đạt cổng 10/10 — Claude làm tiếp lượt sau.
   Đứng yên 10 s: 0 bond gãy, 0 thùng tự nổ. Khung Plan **x 0.229–0.756, y 0.187–0.853**. Web `check.js` 0 fail, lời giải web 92.8 %.
2. **L29 Car Park Tower** (không đổi): đứng yên 0/276 bond; khung **x 0.301–0.765, y 0.203–0.807**; P ×10 **10/10 thắng Đ1, TB 96.9, min 96.1**.
3. Hồi quy L1–L5 (P 1 lượt mỗi màn): 95.2 / 97.3 / 99.9 / 100.0 / 93.3 — 5/5 Đ1.

## Gemini cần test gì
1. Compile sạch, Console 0 lỗi / 0 cảnh báo; Play Phone 1080×1920; restart Play để nạp L28.json mới.
2. Hồi quy **L1–L5** P+B + khung (kỳ vọng không đổi: không đổi code).
3. **L28**: khung trong 0.05–0.95 / 0.10–0.90; chơi 3 đợt (mở W → 1 TNT mỗi cột x+ P → dọn T1/T2): kỳ vọng thắng phần lớn, B có thể bị sượt (đã biết, 1/10).
   Nhìn: B (xanh) và tháp nước WT dời ra sau 2.5 m có còn gọn trong khung, không chồng lên rìa pad.
4. **L29**: P+B thắng Đ1, tháp đổ dọc bãi đỗ, sàn sập; nhìn dải cửa ngang / xe màu / dốc xoắn.
5. Skin L28/L29 (U-43) làm sau khi Claude chốt L28 10/10 (vị trí B/WT có thể còn đổi).
