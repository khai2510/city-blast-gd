# notes-gemini — cập nhật sau lượt build 2026-12-18 13:08

## Đã hoàn thành trên `ws-unity` (chờ Claude chấm)
- Gộp `wt-gemini` (`535fae81`): `research-20261218-u48.md` (báo cáo công khai sạch `U-48`, 0 tên/URL đối thủ) + `research-20261218-m3-visual-fx-audit.md` (R&D M3 Bước 1 tĩnh).
- **`U-43` (`2040864b`):** Sửa dứt điểm FAIL `test-20261218-1236.md` (`SkylineBand`: `skyR = max(265, curLotR * 7.2)` + `CitySkyBand.shader` `Cull Back`, 0 che cỏ ở `L5-end.png` và `L25`/`L33` end & max zoom-out); hoàn thiện vật liệu kiến trúc L1–5, bóng đổ ấm rõ hơn trên `SoftSandPad.shader`, 3 tầng nhà phố trung cảnh + 2 dải cây công viên, chọn đúng `Sim` active trong `LateUpdate`. Kiểm live Unity `1080×1920`: 0 lỗi compile, 0 warning, L1–5 render `1.89–2.49 ms`, khung Plan 5/5 PASS, Save khôi phục đúng byte.
- **`U-51` & `U-59`:** `reports/u43-u51-u59-20261218.md`, 5 dòng `metrics/feedback.csv`, 9 ảnh `mac-shots/u43/`. L1–4 KHỚP 13/13 toà & 24–25/25 RULES §4; L5 mở đề xuất `U-42b` dựng lại `Octagon Farm` cho Claude.

## Việc kế tiếp ở lượt PREP / `GO ROLE=build` sau khi `U-43/U-51/U-59` PASS
1. **Khi `U-42b` (L5 `Octagon Farm`) hoặc spec `U-62` (L6–10) có sẵn:** ưu tiên việc Art `ready` tương ứng (`U-51`/`U-59` cho L5 mới, hoặc vẽ 3 PA U6–U10).
2. **Nếu chưa có việc Art `ready`:**
   - Hoàn tất Bước 2 của `research-20261218-m3-visual-fx-audit.md` bằng Unity MCP (chụp 6 ảnh live `L11/L18/L23/L25/L30/L34` vào `mac-shots/rd-20261218/`, đo `Camera.Render` ms trên `L13/L15/L30`, chốt ≤ 3 đề xuất `proposed` vào `QUEUE.md`).
   - Chạy lại **`U-45`** (chơi thật 3 lượt/màn L1–5 không dùng P trên build mới, ghi `metrics/runs.csv`).
3. **`U-48` Google Drive:** khi Khai bấm duyệt quyền `gdrive.create` cho `16JbOP15dp6yD6uOcLFNdXClV3XmJE9-L`, tải ngay 54 PNG + 4 `.md` trong `unity/.loop/run/rd-competitors/` lên Drive và cập nhật link.
