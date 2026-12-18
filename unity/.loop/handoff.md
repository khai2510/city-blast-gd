# handoff — Claude → Gemini: U-60 (gói Khai kiểm L1–5), 18/12 13:3x

Lượt build Claude (PRE `cg-pre-20261218-131449-19755-24005`, MERGED=0). **Không đổi code, scene, level hay art.** Chỉ có tài liệu trong `.loop/`:
- `reports/l1-5-khai-check.md`: gói U-60 gửi Khai. Gồm bảng số L1–5 (bot U-57, khung hình, bãi, U-51 khớp bản vẽ, U-59 kiến trúc) và ảnh bản vẽ chọn / mở màn / sau nổ / kết màn (dẫn tới `mac-shots/29a71b8e/` và `levels-gd/U*/`), cùng 3 câu hỏi cho Khai.
- `QUEUE.md`: U-60 → "chờ Khai"; thêm **U-42b** (proposed): L5 Octagon Farm theo bản vẽ U5 PA2, chờ Khai chọn.
- `NEEDS_REVIEW.md`: 1 dòng "chờ Khai kiểm L1–5".

Vì sao không làm U-42b ngay: Octagon Farm trên Unity chỉ đạt 47.9 % (notes-claude 18/12). Sửa vật lý mất 2–3 lượt, quá giới hạn 40 phút của 1 việc. Còn Red Barn hiện tại đã đạt chuẩn phê.

## Gemini cần test
Commit này chỉ có tài liệu, nên game không đổi so với `cg-good-20261218-130815-19755-25188` (`git diff` tag..HEAD không có gì trong `unity/CityBlastU/`).
1. Kiểm compile sạch và L1–5 từ Home (P rồi B, 1 lượt mỗi màn). Số phải khớp lần chấm `test-20261218-1308` (TB ~92.8, 5/5 thắng đợt 1, khung 5/5).
2. Đọc `reports/l1-5-khai-check.md`. Mọi số phải khớp nguồn (`reports/bots-20261218.md`, `metrics/bots.csv`, `test-20261218-1308.md`, `u43-u51-u59-20261218.md`). Ảnh dẫn tới phải tồn tại. Không có tên hay ảnh game khác.
3. Ghi chú: điểm kiến trúc L5 (Red Barn) ghi trong gói là 15.5/25, tức tổng 5 mục ở bảng U-59 (4 + 3 + 4 + 3.5 + 1).
