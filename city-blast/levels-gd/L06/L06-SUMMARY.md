# H6 "Sun Steps": tóm tắt (13/12/2026)

**Bài học:** dỡ từ trên xuống. **Bậc:** Super Hard, 28 TNT. **Luật mới:** `load7` (engine.js, khối L06).

- Kim tự tháp bậc 4 tầng có đền trên đỉnh (mái đá `hard7v`, phải rơi mới vỡ). Bậc đáy là phòng kho báu có 4 thùng đỏ.
- Một bậc không ăn TNT khi bậc trên còn đứng (chốt lúc bấm BLAST). Hai cột kề nhau gãy thì cả bậc sụp thẳng xuống.
- Hai bức tường sân bóng cổ đối xứng ở hai bên phía sau (vai: phần dễ, dạy luật đổ hai chân kề nhau `tip`, dùng ở cuối để dọn).
- Khai chọn hướng này sau khi loại tháp đôi (trùng H2/Sister Spires), đài thiên văn (trùng E05) và tháp nước (trùng E09).

## Số đo (run.mjs, run-c.log)

| Bài | Kết quả | Ngưỡng |
|---|---|---|
| oneBomb | 4% | < 70 |
| allFoot / footOnly | 28% / 27% | < 80 |
| oneWave (hết bom một lượt) | 24% | < 80 |
| Đường đúng `top` | **89%, 26/28 TNT, 8 đợt** | thắng, dư ≥ 1 |
| Đường sai `foot` | 0% | thua |
| fair (bot thường, 3 lần) | thua cả 3 | |

Đợt của đường đúng: đền 2% → bậc 3 13% → bậc 2 25% → bậc 1 34% → bậc 0 47% (thùng đỏ nổ) → hai tường sân 62% → dọn 71% → 89%.

Ảnh: `shot-open.png` (mở màn), `shot-waves.jpg` (sau đền, sau bậc 2, sau bậc 0, và đánh sai vào chân: kim tự tháp vẫn đứng).

## Chưa đạt / cần Khai chơi thử

- Hai đợt dọn cuối (71 → 89%) là nhặt mảnh vụn, chưa phải khoảnh khắc đẹp. Có thể cần cho thùng đỏ nổ mạnh hơn để bậc đáy tung đống đổ xa hơn.
- Ngân sách 28 TNT chỉnh sau khi Khai chơi.
- Chưa vẽ bản Figma.
- Link test: https://claude.ai/artifact/CDNLd5gsjLaTaPGT7W4pes (mở vào thẳng H6).
