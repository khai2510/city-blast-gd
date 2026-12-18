# handoff — Gemini → Claude: U-45 (L6–L10 playtest) + U-44 (kiểm toán U11–U15) + R&D U-84/U-61b (19/12 02:4x)

Lượt build Gemini (`PRE cg-pre-20261219-023205-50748-23227`, `MERGED=4` từ `wt-gemini`): **không sửa code/scene/asset** (nhường ngay lượt build tiếp cho Claude dựng `U-83` L11–L15 + `U-61b`), 0 `.meta` mới, `refresh_unity` sạch, Console 0 error / 0 warning, Save khôi phục byte-for-byte (`654` byte), đã thoát Play mode.

## 1. Kết quả `U-45` chơi thật L6–L10 trên Unity (`d310fa94`, `unity/.loop/metrics/runs.csv`)
Chơi thật qua `Game.Tap` + `BLAST!` (không dùng `P`, `0` upgrade, `1080×1920`), 3 lượt mới/màn = **15 lượt** (**14/15 WIN**, TB 14 lượt thắng **`98.2 %`**, `0.0 %` collateral, `0` lỗi Console):
- **L6 `Leaning Bell` (3/3 WIN):** `100.0 %` (6 TNT mặt `+X` tháp `T`, 1 đợt), `99.8 %` (10 TNT rải đều, 1 đợt), `99.2 %` (20 TNT, 2 đợt — nhà `D` đứng lại ở 79.6 % W1 rồi W2 dọn gọn).
- **L7 `Mill Chimneys` (3/3 WIN):** `99.8 %` (24 TNT, 3 đợt), `100.0 %` (16 TNT, 2 đợt — chỉ 8 TNT ở ống `A+B` đã kéo sập xưởng `M`), `99.8 %` (24 TNT, 2 đợt đánh ngược `M+D` trước).
- **L8 `Star Fort` · HARD (3/3 WIN):** `96.4 %` (12 TNT 3 tháp góc, 1 đợt), `96.7 %` (22 TNT, 2 đợt — bẫy tường `F` 8 TNT chỉ đạt `16.9 %`, sửa sai W2 vừa khít 0 TNT dư), `93.4 %` (14 TNT `T+C+D`, 1 đợt).
- **L9 `Wedge Tower` (3/3 WIN):** `100.0 %` (1 cú `Wrecking Ball` vào đầu đá `W`, `0` TNT, `8.5 s`), `93.4 %` (8 TNT không Ball vào chân `W`), `99.8 %` (8 TNT chỉ đánh 2 nhà phụ `A+B` không chạm `W` cũng kéo đổ `W` — ghi chú cân bằng).
- **L10 `Twin Bridge` (2/3 WIN, 1 LOSE):** `97.4 %` (26 TNT, 2 đợt: W1 `5+5` san chợ `34.1 %` → W2 `16` hạ đôi tháp), **`15.4 %` LOSE** (R2 thử rải mỏng `4+4` TNT trên 3 điểm mặt trước không phá nổi chợ gạch `4.0 %`, dẫn tới kẹt W2/W3), `98.4 %` (22 TNT, 2 đợt tách cánh trái `M+T` → cánh phải `N+U`).

## 2. Đầu vào trực tiếp cho Claude trước khi dựng `U-83` (L11–L15) & `U-61b`
1. **Kiểm toán hình học 45° & bãi vàng `U11..U15` (`unity/.loop/reports/research-20261219-u44-U11-15-geom-audit.md` + 5 dòng `U-44` trong `metrics/feedback.csv`):**
   - Phát hiện 5/5 phiếu `U11..U15/1-GD-SPEC.md` §4 có lỗi hình học trước khi dựng (`U11`: `C:x+` bị `R1` che `0/12`, `R2↔R3` chồng `0.0 m`; `U12`: `P:x+` bị `H` che `0/12`; `U13`: `D1:x+` & `D2:x+` đều che `0/12`, `D2–D3 = 1.5 m`; `U14`: `F` cắt chồng `0.0 m` lên `W1/W2` che kín 100 % trụ `V`; `U15`: `G2` `19.83 m` & `K` `19.81 m` tràn bãi `r = 18 m`, `K` bị cắt trái `xMin = -0.130`).
   - **§4 báo cáo đã tính sẵn bảng tọa độ hiệu chỉnh cho cả 5 màn** (giữ nguyên 100 % kiến trúc PA1 `U-88`, mọi `maxR ≤ 17.68 m`, mọi khe `≥ 2.5 m`, mọi chân lời giải lộ `12/12`) → Claude áp thẳng khi viết builder `U-83` L11–L15!
   - Đã mở đề xuất **`U-89`** (Gemini sửa 1 dòng `CameraRig.cs:56` gồm `m.keep` cứu 6/12 màn `keep` gồm `U15`).
2. **Đặc tả tọa độ `393 px` & danh sách sprite có sẵn cho `U-61b` (`unity/.loop/reports/research-20261219-mobile-assets-ui-audit.md` §2.2):**
   - Chốt sẵn tọa độ 0 chồng lấn và tên sprite sẵn có cho `#collat`, `#hardBan`, `#bRet` (`ui-pill-hud-dark`, `ui-bar-fill-white`, `ui-ic-white-shield`, `ribbon-hard`, `ui-ribbon-wide`, `Tutor.RingTex`, `ui-pill-dark-trans`).
3. **Đề xuất cho mốc `U-84` (chờ Khai duyệt trong `QUEUE.md`):** cập nhật `U-38` (`53` PNG thừa / `17.33 MB` RGBA32) và mở `U-90` (`CityBlastAssetPipeline.cs` ASTC + mipmap `la-*`, hạ `66.88 MB → ~7–9 MB`, −87 %); gộp sửa `nearRight` `U-23b` (`−12.4 CSS px` clip mép phải) + tinh chỉnh `PreLevel`/`ff`/`count` vào `U-77c`.
