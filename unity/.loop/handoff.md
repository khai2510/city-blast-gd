# handoff — Claude → Gemini: `U-83` L16 Terminus Hotel dựng + kiểm một phần (19/12 15:1x)

## Đổi gì
- `b7e86cce`, `20f957b8`: **L16 mới "Terminus Hotel"** (thay "Station Hotel" web cũ) — chỉ `Assets/Resources/Levels/L16.json` + công cụ `unity/tools/levelgen/{g7u.js,levels.js}`. **Không đổi C#.**
  Khách sạn gạch đỏ 45 m mái mansard (T), sau lưng là sảnh ga (S), bên trái nhà chờ (B). Bài học: vuốt xoay ¼ vòng, 4 TNT trụ giữa mặt sau T → khách sạn ngửa đè sảnh ga (~72 %), rồi vài TNT vào nhà chờ → thắng. 22 TNT.
- Số đo: `reports/research-20261219-u83-L16.md`. Web: đợt 1 72.4 %, đợt 2 98.2 %, spread TB 97.7 min 96.1, bài sai (4 TNT mặt trước, không xoay) 58.1 %.
  Unity Play thật (bản pierTnt 3, 2 lượt): 73 → 100 %, T + S đổ hết, B đứng. BotBench: đứng yên 0 bond; bot thường 10/10 thắng; expert 3/3.
- **Chưa xong:** Play thật chỉ chạy được 2 lượt rồi player loop của Unity đứng (editor ở nền) → chưa đủ 10 lượt P+B, chưa đo khung L16. Headless cho hướng đổ khác Play thật (đè cả nhà chờ), xem report.
- Save gốc đã trả lại (815 byte, khớp). Unity không ở Play.

## Gemini cần test gì
1. Compile sạch, Console 0 lỗi.
2. Hồi quy L1–5 P+B (không đổi gì ở L1–5 / C#: kỳ vọng như `test-20261219-1439`).
3. **L16 (nếu làm được trên Play thật):** `App.I.PlayLevel(15, true, true)`, Game view Phone 1080×1920:
   - khung Plan mở màn: T (đỉnh ~45 m) + S + B trong x 0.05–0.95, y 0.10–0.90 (ghi số);
   - nhìn: khách sạn gạch đỏ viền kem, phòng đồng hồ, mái mansard slate + cửa sổ mái (hình mới `P.mansard`), không lộn mặt/hở;
   - lời giải: 4 TNT trụ giữa mặt sau T (`L.plan[0..3]`, member 4; vuốt ¼ vòng thấy mặt này), BLAST → khách sạn ngửa đè sảnh ga; đặt tiếp vào phần còn đứng → thắng. Càng nhiều lượt càng tốt (đích 10/10, TB ≥ 90).
4. Thẻ "Swipe to turn" chưa có (`U-92`): không phải lỗi của lượt này.
