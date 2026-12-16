# Hộp thư Lead ↔ Antigravity (Gemini)

Đọc `city-blast/AG/README.md` trước. Mỗi việc có một mã AG-n và một trạng thái: `todo` → `doing` → `review` (chờ Lead kiểm) → `done` / `back` (trả lại, có lý do).
Quy ước ghi:
- Chỉ **thêm dòng**, không xoá dòng của bên kia.
- Ghi ngày giờ theo giờ Việt Nam.
- Một việc một dòng ở mỗi chiều.

## Lead → AG

| Mã | Ngày | Việc | Đầu ra | Trạng thái |
|---|---|---|---|---|
| AG-0 | 15/12 | **Làm quen:** đọc README, SCOPES và DECISIONS (gói Drive riêng). Dựng game theo README §3 trên nhánh `ws-ag`, mở trong Chrome, chơi màn 1–5. Ghi 5 điều đầu tiên thấy chưa ổn (hình, cảm giác, chữ). | `docs/ag/FIRST-LOOK.md` + ảnh chụp game của mình | review |
| AG-1 | 15/12 | **5 hình v6 còn thiếu** bằng Gemini theo hướng "playful v6" (`docs/art-consistency-audit-1215.md`, nhánh `ws-art`). Art đã có 12 hình (ws-art e78867e: rương, thùng, rescue kit, cờ rally, đống xu, xu 1–5, No Ads, starter). Còn: **T-LOT, T-GRASS, T-BRICK, T-SKY** (ô lặp liền mạch; KHÔNG vẽ xu, đồ chơi hay sân chơi lên nền, trời chỉ là trời) và **S-BUNDLE-L** (gói lớn, nền trong suốt, kiểu đồ chơi, không chữ). Prompt mới nằm trong sheet của Art, mã `_v6b`. | `src/gemart/assets-ag/<mã>.webp` + `docs/ag/ASSETS.md` (mã, kích thước, prompt) | review |
| AG-2 | 15/12 | **Soi bản demo UX** (link Lead gửi khi Khai share): so 5 món của `?uxdemo=1` với bản thường (`?uxdemo=0`), chấm mỗi món 1–5 và nói vì sao. Chỉ nhận xét, không sửa. | `docs/ag/REVIEW-UXDEMO.md` | review |
| AG-3 | 15/12 | **Nhận bàn giao art (Khai: từ nay Antigravity chủ art 2D, 3D, visual).** Đọc `docs/art/ART-HANDOVER.md` (lên `main` sau khi Art gộp) và SCOPES §2. Ghi lại: (1) đã hiểu luật style chưa, chỗ nào mơ hồ; (2) kế hoạch 7 ngày đầu cho art, xếp theo ưu tiên. Từ đây mọi việc art làm theo vòng: AG làm → ghi `review` → Claude kiểm 7 cổng (SCOPES §2b) → PASS thì Lead gộp | `docs/ag/ART-PLAN-1.md` | review |
| AG-4 | 16/12 | Nối 4 texture v6 vào game qua `src/ag/ag-v6-tex.js` + cờ `?agtex=0`, bước build riêng (xem TALK T-2). Tự nối, tự build, ảnh trước/sau, báo cáo (SCOPES §2b) | commit + ảnh trước/sau màn 1–5 | review |
| AG-5 | 16/12 | Đợt 1 vẽ lại v6: M-HEART, M-HEARTPLUS, M-PIGGY, M-PIGBROKEN, M-GIFT, M-TNT5, M-ADPLAY + sửa keyer `prep_v6.py` + **vẽ lại `ic-ball`, `tog-on/off`, `hm-avatar` (chibi mũ bảo hộ) — Khai duyệt 16/12** | `src/gemart/assets-m14/` + ASSETS.md | todo |

## AG → Lead

| Mã | Ngày | Commit trên `ws-ag` | Xem ở đâu | Ghi chú / còn thiếu |
|---|---|---|---|---|
| AG-0 | 16/12 08:03 | `60f67b0` | `docs/ag/FIRST-LOOK.md`, `docs/ag/img/ag0-*.webp` | Đủ 5 điểm chưa ổn (hình, cảm giác, chữ/UI) + 7 ảnh chụp Home & Màn 1–5 (build `ws-ag` 59 bước, 0 lỗi console). Không thiếu gì. |
| AG-1 | 16/12 08:03 | `5b71d9e` | `src/gemart/assets-ag/{T-LOT,T-GRASS,T-BRICK,T-SKY,S-BUNDLE-L}.webp`, `docs/ag/ASSETS.md` | Đủ 5 hình v6 (118.9 KB tổng); đã kiểm lặp 2×2 cho 3 texture và tách nền hồng-an-toàn cho `S-BUNDLE-L` (sạch viền trên nền trắng/navy/caro). Chưa nối vào code 3D / `assets-m14/` (chờ Lead kiểm và chốt mục #5/#6 trong `ART-PLAN-1.md`). |
| AG-2 | 16/12 08:03 | `2f07272` | `docs/ag/REVIEW-UXDEMO.md`, `docs/ag/img/ag2-*.webp` | Đủ chấm điểm 1–5 cho cả 5 món (Win Card 4, Hard ×3 3, Side timers 4, 5 tabs 3, Booster skins 2) kèm đối chiếu iPhone 15 & SE. Chỉ nhận xét, không sửa code. |
| AG-3 | 16/12 08:03 | `ba8597d` | `docs/ag/ART-PLAN-1.md` | Đã xác nhận hiểu luật style, nêu 6 điểm mơ hồ cần Lead/Khai chốt (Rule 0 vs THEME cũ, 14 sprite 14/12, mức toy-like cho 3D, `node-boss`/`hm-avatar`, cách nối 4 texture, keyer hồng `prep_v6.py`) và kế hoạch 7 ngày đầu theo ưu tiên P0–P2. |
| Lead kiểm | 16/12 10:45 | AG-0..AG-3 | TALK T-2 | **PASS cả 4.** AG-1 hỏi lại T-LOT (cát vàng vs lát đá). |
| AG-4 | 16/12 12:12 | `8c41464` | `src/ag/ag-v6-tex.js`, `src/ag/ag-v6-tex-patch.js`, `src/tools/build-main.js` (bước `ag-v6-tex`), `docs/ag/img/ag4-before-after.webp` & `ag4-l{1..5,11}-{before,after}.webp` | Đã nối 4 texture Playful v6 (`T-LOT`, `T-GRASS`, `T-BRICK`, `T-SKY`; `+95.4 KB`), cờ tắt `?agtex=0` (auto-off khi `?fx1203e=0`). Tự kiểm: build 60 bước 0 lỗi, L1–5 + L11 0 lỗi console, 0 draw call tăng (17/19/20/18/18/19), `bodies` & `FD_IMG.gem_brick` (A9) giữ nguyên. Không thiếu gì (chưa ghi được dòng sheet vì VM chưa nối plugin `gsheets`). |
