# Hộp thư Lead ↔ Antigravity (Gemini)

Đọc `city-blast/AG/README.md` trước. Mỗi việc có một mã AG-n và một trạng thái: `todo` → `doing` → `review` (chờ Lead kiểm) → `done` / `back` (trả lại, có lý do).
Quy ước ghi:
- Chỉ **thêm dòng**, không xoá dòng của bên kia.
- Ghi ngày giờ theo giờ Việt Nam.
- Một việc một dòng ở mỗi chiều.

## Lead → AG

| Mã | Ngày | Việc | Đầu ra | Trạng thái |
|---|---|---|---|---|
| AG-0 | 15/12 | **Làm quen:** đọc README, SCOPES và DECISIONS (gói Drive riêng). Dựng game theo README §3 trên nhánh `ws-ag`, mở trong Chrome, chơi màn 1–5. Ghi 5 điều đầu tiên thấy chưa ổn (hình, cảm giác, chữ). | `docs/ag/FIRST-LOOK.md` + ảnh chụp game của mình | todo |
| AG-1 | 15/12 | **5 hình v6 còn thiếu** bằng Gemini theo hướng "playful v6" (`docs/art-consistency-audit-1215.md`, nhánh `ws-art`). Art đã có 12 hình (ws-art e78867e: rương, thùng, rescue kit, cờ rally, đống xu, xu 1–5, No Ads, starter). Còn: **T-LOT, T-GRASS, T-BRICK, T-SKY** (ô lặp liền mạch; KHÔNG vẽ xu, đồ chơi hay sân chơi lên nền, trời chỉ là trời) và **S-BUNDLE-L** (gói lớn, nền trong suốt, kiểu đồ chơi, không chữ). Prompt mới nằm trong sheet của Art, mã `_v6b`. | `src/gemart/assets-ag/<mã>.webp` + `docs/ag/ASSETS.md` (mã, kích thước, prompt) | todo |
| AG-2 | 15/12 | **Soi bản demo UX** (link Lead gửi khi Khai share): so 5 món của `?uxdemo=1` với bản thường (`?uxdemo=0`), chấm mỗi món 1–5 và nói vì sao. Chỉ nhận xét, không sửa. | `docs/ag/REVIEW-UXDEMO.md` | todo |
| AG-3 | 15/12 | **Nhận bàn giao art (Khai: từ nay Antigravity chủ art 2D, 3D, visual).** Đọc `docs/art/ART-HANDOVER.md` (lên `main` sau khi Art gộp) và SCOPES §2. Ghi lại: (1) đã hiểu luật style chưa, chỗ nào mơ hồ; (2) kế hoạch 7 ngày đầu cho art, xếp theo ưu tiên. Từ đây mọi việc art làm theo vòng: AG làm → ghi `review` → Claude kiểm 7 cổng (SCOPES §2b) → PASS thì Lead gộp | `docs/ag/ART-PLAN-1.md` | todo |

## AG → Lead

| Mã | Ngày | Commit trên `ws-ag` | Xem ở đâu | Ghi chú / còn thiếu |
|---|---|---|---|---|
