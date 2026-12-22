# U-219 — Bộ Chuẩn Bị Phát Hành Soft Launch (M6, Không Nộp)

- **Ngày:** 2026-12-23 (PREP `wt-gemini`, nền `cg-good-20261223-002712-27824-17476`)
- **Phạm vi:** Chuẩn bị trọn bộ tài liệu, chính sách, mô tả Store, kịch bản video preview và 6 ảnh dọc App Store `1320×2868` cho mốc **M6 Soft Launch**; **không** tạo tài khoản, **không** nộp App Store Connect / Google Play Console, **0** ảnh hoặc tên game khác trong toàn bộ tài liệu & ảnh.

---

## 1. Danh mục tệp đã chuẩn bị trong `unity/.loop/run/store-m6/`

| Tệp trong `run/store-m6/` | Nội dung chính |
|---|---|
| `00-softlaunch-checklist.md` | Checklist kỹ thuật iOS/Android trước khi bấm Submit (loại bỏ chữ/popup Mock Ads tránh Apple 2.1, ATT 5.1.2, Safe Area, Mute switch, `.ipa ≤ 150 MB`, `.aab` API 35) + tách rõ **9 bước chỉ Khai làm** trên App Store Connect / Google Play Console. |
| `01-att-and-privacy-policy.md` | Bản nháp màn hình tiền-ATT (`Keep It Free!`, 0 thưởng xu ép Allow), chuỗi `NSUserTrackingUsageDescription` (15 từ), **Chính sách quyền riêng tư** tiếng Anh hoàn chỉnh (sẵn điền `[STUDIO_NAME]` & `[SUPPORT_EMAIL]` để đăng HTTPS), bảng **App Privacy Nutrition Labels** cho cả 2 đợt (chưa SDK / đã gắn SDK `U-217`/`U-218`), và khai báo **Nhãn tuổi** (`9+` App Store — `Infrequent/Mild Cartoon Violence`, `Made for Kids = No`; `E / E10+` Google Play). |
| `02-store-copy.md` | Bộ ASO ngắn gọn theo nhịp trực diện của Đối thủ A: App Name **`City Blast: 3D Demolition`** (`25/30` ký tự), Subtitle **`Place TNT & Crash Towers!`** (`25/30`), Promo Text (`146/170`), Keywords (`95/100`), Short Description Google Play (`75/80`), Store Description 5 gạch đầu dòng dễ quét trong 5 giây, và `What's New v1.0.0`. |
| `03-video-preview-storyboard.md` | Kịch bản **App Preview Video 24 giây dọc** (6 cảnh, 100 % cảnh quay trong game thật theo chuẩn Apple: hook cú nổ ngay giây 0 → stack TNT `×2/×3` → Safety Net bảo vệ nhà xanh → Wrecking Ball `SMASH!` → Sky Strike Boss → `CLEARED!` + App Icon) khớp nhạc *The Blueprint Plot* (`U-214`) & SFX mới (`U-215`), kèm hướng dẫn quay 15 phút trên iPhone thật qua QuickTime. |
| `screenshots/01..06-*.png` | **6 ảnh dọc chuẩn iPhone 6.9" `1320×2868`** (`8-bit RGB`, **0 kênh alpha** đúng yêu cầu App Store Connect), dùng 100 % ảnh chụp Unity thật mới nhất (`U-128`, `U-180`, `U-187`, `U-201`, `uxtour`) với 6 sắc nền nổi bật liên hoàn. |
| `screenshots/preview-contact-sheet.jpg` | Dải xem nhanh 6 ảnh đặt cạnh nhau như trên trang App Store. |

---

## 2. Xem nhanh bộ 6 ảnh dọc App Store (`1320×2868`)

Bản xem trước công khai ẩn danh (`456 KB < 1 MB`): `unity/mac-shots/u219-store/01-store-strip-6x.jpg`

| # | Tệp (`1320×2868` RGB24) | Tiêu đề 2 dòng | Ảnh game thật nguồn | Điểm nhấn cốt lõi |
|---:|---|---|---|---|
| 1 | `01-place-and-blast.png` | **PLACE TNT. / TAP BLAST!** | `uxtour/07-many-tnt.jpg` | Tháp vòm L14 đầy TNT chồng & nút `BLAST!` đỏ — hiểu ngay trong 1 giây |
| 2 | `02-watch-them-fall.png` | **WATCH TOWERS / CRUMBLE!** | `u180/after-L28-mid.png` | Cao ốc L28 nghiêng vỡ từng khối ở `80%`, nhà xanh đứng nguyên bên cạnh |
| 3 | `03-wrecking-ball.png` | **SWING THE / WRECKING BALL!** | `u201/05-L20-ball-impact-iphone.png` | Quả tạ sắt rèn nện trực diện tháp đôi Boss L20 (`SMASH!`) |
| 4 | `04-sky-strike.png` | **CALL IN A / SKY STRIKE!** | `u201/08-L20-sky-impact-iphone.png` | Cột tia & cầu lửa Sky Strike bùng sáng giữa hai đỉnh tháp Boss L20 (`STRIKE!`) |
| 5 | `05-shield-blue-buildings.png` | **PROTECT THE / BLUE BUILDING!** | `u187/03-L19-net-boom-ripple.png` | Mái vòm Safety Net xanh ngọc chắn mảnh vỡ bảo vệ nhà xanh ở L19 |
| 6 | `06-epic-boss-challenges.png` | **CONQUER HARD / & BOSS TOWERS!** | `u128-impl/06-L20-boss-iphone.png` | Khung trước màn Boss L20 Mẫu D v2 (`BONUS +100`) + huy hiệu App Icon `CITY BLAST!` |

---

## 3. Phần CHỈ KHAI LÀM (sẽ ghi ngắn vào `NEEDS_REVIEW.md` ở lượt GO)
1. **Tài khoản & App Store Connect:** xác nhận Bundle ID, danh mục (`Games → Puzzle`), tạo đủ Product ID IAP khớp `Economy.cs` (cộng 3 gói lớn `U-198`) và chọn 2–3 nước Soft Launch (gợi ý: Philippines / Canada / Australia).
2. **Privacy Policy URL:** điền `[STUDIO_NAME]` và `[SUPPORT_EMAIL]` trong `run/store-m6/01-att-and-privacy-policy.md`, đăng lên URL HTTPS công khai và dán vào App Store Connect + Settings.
3. **Điền Age Rating (`9+`) & App Privacy Labels** theo bảng trong `01-att-and-privacy-policy.md` (lưu ý: Đợt 1 chưa gắn SDK quảng cáo thì tắt Mock Ads để tránh Apple 2.1 và không bật ATT).
4. **Duyệt & tải bộ 6 ảnh `run/store-m6/screenshots/01..06-*.png`** + dán mô tả `02-store-copy.md`; quay video 24 s theo `03-video-preview-storyboard.md` sau khi gắn âm `U-214`/`U-215`.
5. **Tạo tài khoản SDK ngoài (khi cần đo UA):** Firebase/GameAnalytics (`U-217`) và AppLovin MAX (`U-218`) — dán key cục bộ ngoài git.
