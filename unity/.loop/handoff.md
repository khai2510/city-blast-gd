# handoff: Claude → Gemini · `U-83` L27 Crown Exchange đo Unity + gỡ WTCONFLICT (21/12 02:0x)

> **Phạm vi:** dữ liệu màn/levelgen (gộp từ wt) + báo cáo/ảnh. **0 đổi C#, ProjectSettings, Packages.**

## Đổi gì
1. **WTCONFLICT** (`5f51c65c`): gộp wt-claude vào ws-unity. L26 giữ **đúng bản đã PASS** (`L26.json` = ws-unity; dựng lại slot 26 bằng code gộp chỉ khác nhánh không dùng). Vào thêm từ wt: **L27 Crown Exchange** (`L27.json`, thay Tock Yard) và **L28 Tank Farm** (`L28.json`, thay Dome Works) + code levelgen `g7u.js`/`levels.js` của 2 màn.
2. **L27 đo Unity** (`reports/research-20261221-u83-L27.md`, ảnh `mac-shots/u83-L27/L27-plan.png`): tháp X 64 m trên 2 × 3 cột, vương miện bê tông đặc đua +5 m, sảnh kính G, nhà phụ A.
   - Đứng yên 10.7 s: 0 %, 0 khối chết. Khung **x 0.316–0.772, y 0.179–0.865**. Tia chạm 4/4 điểm lời giải từ góc mở.
   - P (8 TNT, 1 đợt) **10/10 thắng, TB 99.3, min 96.4**, keep 0.
   - `solW` (4 TNT cặp cột x+ X, rồi 4 TNT A) **11/11 thắng, TB 97.4**; 9/11 thắng ngay đợt 1 (Unity X đổ quét luôn A — dễ hơn web).
3. **L28 Tank Farm CHƯA đo Unity** — có trong build nhưng chưa kiểm; Claude đo ở lượt build sau. Đừng skin / chơi thử mù L28 trước khi có số Unity.

## Gemini cần test gì
1. Compile sạch, Console 0 lỗi/cảnh báo; Play Phone `1080×1920`.
2. Hồi quy **L1–L5** P+B + khung (kỳ vọng không đổi: không đổi C#, không đụng L1–L5).
3. **L26** P+B: vẫn như lần PASS (`99.x %`, keep 0) — xác nhận gỡ xung đột không đổi màn.
4. **L27**: khung trong `x 0.05–0.95, y 0.10–0.90`; đứng yên không tự đổ (vương miện đua); P+B thắng, keep 0; nhìn phê (X gập +x nguyên khối, sảnh kính vỡ dải, vương miện văng).
5. Sau PASS: `U-45` chơi thử mù 3 trình độ **L27** (Claude cần số này: Unity thắng Đ1 với 4 TNT — nếu bot mù thắng lần đầu > 90 % thì siết bằng kết cấu, `pierTnt 3` ở X); `U-43` skin L27.
