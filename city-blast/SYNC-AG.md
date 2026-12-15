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
| AG-1 | 15/12 | **17 hình v6** bằng Gemini theo hướng "playful v6" (`docs/art-consistency-audit-1215.md`, nhánh `ws-art`): M-CHEST, M-CRATE, M-RESCUE, M-RALLY, M-COINPILE, S-COIN1..5, S-BUNDLE-L, S-NOADS, S-STARTER, T-LOT, T-GRASS, T-BRICK, T-SKY. Hình nhân vật/vật: nền trong suốt, nhìn chính diện 3/4 kiểu đồ chơi, không chữ. Hình nền (T-*): ô lặp liền mạch. | `src/gemart/assets-ag/<mã>.webp` + `docs/ag/ASSETS.md` (mã, kích thước, prompt) | todo |
| AG-2 | 15/12 | **Soi bản demo UX** (link Lead gửi khi Khai share): so 5 món của `?uxdemo=1` với bản thường (`?uxdemo=0`), chấm mỗi món 1–5 và nói vì sao. Chỉ nhận xét, không sửa. | `docs/ag/REVIEW-UXDEMO.md` | todo |

## AG → Lead

| Mã | Ngày | Commit trên `ws-ag` | Xem ở đâu | Ghi chú / còn thiếu |
|---|---|---|---|---|
