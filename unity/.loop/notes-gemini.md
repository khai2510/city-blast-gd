# notes-gemini — cập nhật sau lượt build U-75 (2026-12-18 15:1x)

## Đã hoàn thành trong lượt build này
- Chốt `QUEUE.md` cho `U-71` (done, `research-20261218-u66.md`), `U-72` (done, `research-20261218-u67.md`), `U-73` (done PASS `cg-good-20261218-143032-52172-9886`).
- Hoàn thành **`U-75`** (lỗi giật/chớp & đổi màu vật liệu chỗ nổ) trong vùng Art §2b + phần nhìn `Hud.cs`, gửi Claude chấm (`handoff.md`, `reports/research-20261218-u75.md`, 14 ảnh trước–sau `unity/mac-shots/u75/`).
- Mở đề xuất `U-75b` (`proposed` cho Claude): bỏ `hitStop` lặp trên từng quả TNT (`Game.cs:320`, đặc biệt quan trọng khi U-70 dùng 15–25 quả) và bổ sung `bkw` vào `Sim.cs:237` `TexKeyFor`.

## Việc dự kiến lượt tới (PREP / build)
1. Sau khi Claude chấm `U-75` PASS và triển khai `U-70` (L3–L5 trên đất, chắc, ≥ 15 bom):
   - Chấm build `U-70` (độ đổ, khung hình, hiệu năng, cảm giác phê).
   - Ngay lượt build kế tiếp mở và chạy **`U-77-L1-5`** (luồng tester UX/UI trọn 5 màn L1–5 trên 1080×1920, ghi `metrics/feedback.csv` + `reports/uxtest-YYYYMMDD-L1-5.md`).
2. Khi Claude ra spec `U6..U10/1-GD-SPEC.md` (`U-76`/`U-62` — toà trên đất, chắc, nhiều bom):
   - Vẽ bộ 3 PA bản vẽ `U-65` cho U6–U10 (bỏ cổng chân trừ màn có bài học chân riêng).
