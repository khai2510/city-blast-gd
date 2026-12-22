# U-213 — Rà soát mật độ chữ toàn game so với Đối thủ A & Đề xuất cắt gọn (chờ Khai duyệt)

- **Ngày:** 2026-12-23 (chuẩn bị PREP, **0 đổi code runtime**, chưa sửa JSON)
- **Nguồn đối chiếu:** Bộ ảnh Đối thủ A trong `unity/.loop/run/rd-competitors/` (bản đầy đủ có tên/ảnh đối thủ đặt tại `unity/.loop/run/rd-competitors/text-audit/`; báo cáo này ẩn danh 100 % cho repo công khai) và toàn bộ chuỗi UI thực tế trong `Hud.cs`, `Overlays.cs`, `Screens.cs`, `Game.cs`, `Economy.cs`, `L01–L37.json`.

---

## 1. Bước 1 — Mật độ chữ của Đối thủ A qua 10 thời điểm

| # | Màn hình / Thời điểm | Chữ hiện trên màn hình | Tổng từ | Cỡ / vị trí | Cách thay chữ bằng hình |
|---|---|---|---:|---|---|
| 1 | **Mở app / Loading** | Logo + `Loading...` + (thẻ tải màn: tên nhân vật + 3–5 từ) | 1–6 | Giữa & đáy | Thanh tải mượt, không hiện số % |
| 2 | **Home** | Số xu, tim `5 FULL`, nút viền 1–2 từ (`NO ADS`, `START`, `Level 91`), nút `Level 70` + `Super Hard!` + `x5`, đáy chỉ 1 từ ở tab đang chọn | ~14 | Viền ngoài, giữa thoáng | Icon 3D + đồng hồ thay mọi dòng giới thiệu |
| 3 | **Trước màn (Pre-level)** | `Level 70`, `Super Hard!`, `Rewards x5`, `Select Boosters:`, `Play` | **8** | 4 cấp chữ rõ | Ô booster chỉ có icon + số `1` (0 chữ tên) |
| 4 | **Đang chơi (HUD)** | **Chỉ 1 từ** (nhãn đếm lượt) + con số lớn | **1** | Góc trên trái | **0 thanh `"Tap to..."`**, **0 toast giảng bài**, **0 tên màn**; nút booster chỉ icon + số / `▶ +1` |
| 5 | **Thẻ mở mới (New / Unlock)** | `New Item Unlocked!` + tên vật (1–2 từ) + `Tap to Continue` | **6–7** | Trên → vật phát sáng → đáy | **0 đoạn văn giải thích công dụng** |
| 6 | **Thắng (Win)** | `Well Done!`, số xu (0 chữ `Coins`), 1 dòng thanh mở vật mới `10/10`, `Continue`, `Limited Time` + `x3 Rewards` | **12–13** | Trên → đống xu → thanh → 2 nút | **0 dòng thống kê `% Down · TNT Left`**, **0 dòng chữ heo đất** |
| 7 | **Thua Bước 1 (`Continue?`)** | `Continue?`, `+15`, 1 câu 5 từ, `Play On 900`; gói dưới: `Special Offer`, icon `+15 + x1 + 1000`, 1 dòng ngắn, nút giá | **10 + 9** | Thẻ giữa + băng chuyền đáy | Không lặp % thanh thành câu; món gói bán dùng icon + số |
| 8 | **Thua Bước 2 (`Try Again`)** | `Level 70`, `Super Hard!`, `Select Boosters:`, `Try Again` | **7** | Y hệt Pre-level | **0 dòng mẹo 8–12 từ**, **0 nút chữ `Back to Home`** (đóng bằng `X`) |
| 9 | **Shop** | `Shop`, số ví, mỗi hàng chỉ **`1.000` + `$1.99`** | **2 + số** | 1 cột thoáng | **0 tên gói chữ dài**, **0 mô tả**, **0 chân trang kỹ thuật** |
| 10 | **Quà ngày / Rương** | `Daily Gift`, `125`, `Tap to Continue` | **5** | Trên → đống xu → đáy | **0 dòng `"Claimed today — see you tomorrow!"`** |

---

## 2. Bước 2 — Đối chiếu với City Blast & Mức giảm đề xuất

| Màn hình | City Blast hiện tại | Đối thủ A | Đề xuất mới | Mức cắt |
|---|---:|---:|---:|---:|
| **Đang chơi (HUD + toasts)** | ~14–22 từ | **1 từ** | **1–2 từ** | **−88 %** |
| **Thua Bước 2 (`Try Again` / `OOPS!`)** | ~27–32 từ | 7 từ | **7–9 từ** | **−72 %** |
| **Shop (1 khung nhìn)** | ~78 từ | 2 từ + số | **~22 từ + số** | **−72 %** |
| **Thắng (Win)** | ~34 từ | 12–13 từ | **~12 từ** | **−65 %** |
| **Thua Bước 1 (`Continue?` + Rescue)** | ~36 từ | 19 từ | **~13 từ** | **−64 %** |
| **Quà ngày / Rương** | ~26 từ | 5 từ | **~9 từ** | **−65 %** |
| **Home** | ~28 từ | ~14 từ | **~11 từ** | **−61 %** |
| **37 câu `ftip` trong `L01–L37.json`** | TB **8.4 từ/màn** (5–12 từ) | **0 từ** | **0 từ ở `Try Again`** (PA-A) | **−100 %** |

### Các nhóm chuỗi đề xuất cắt mạnh nhất (chi tiết đầy đủ từng dòng xem `unity/.loop/run/rd-competitors/text-audit/cityblast-text-audit-and-cuts.md`)

1. **Đang chơi (`Hud.cs`, `Game.cs`):**
   - **BỎ từ L2+:** thanh `"Tap to place TNT"` (`Hud.cs:285`, hiện treo suốt 36 màn).
   - **BỎ toast giảng bài:** `"Didn't budge. Try another spot."` (`Game.cs:1127`), `"Safety Net off"` (`Game.cs:1342` — vòm tắt là đủ), `"Nothing to protect on this level"` (`Game.cs:1354` — làm mờ nút khi màn không có nhà xanh).
   - **RÚT GỌN ≤ 2 từ:** `"Protected! Hands off."` → `"Protected!"`; `"Hit what still stands."` → `"Blast Again!"` (chỉ L10) hoặc bỏ; `"+3 TNT! Tap the building"` → `"+3 TNT!"`; `"Unlocks at Level N"` → `"Lv.N"`.
   - **GIỮ 1 từ cảm giác phê:** `"TIMBER!"`, `"SMASH!"`, `"CLANG!"`, `"STRIKE!"`.
2. **Thua Bước 1 (`Continue?`), Bước 2 (`Try Again`) & `OOPS!` (`Overlays.Lose` + `L01–L37.json`):**
   - **BỎ câu lặp số đã có trên thanh:** `"Reached 42% of 85% goal"` / `"Only 3% short of 85%!"` (`Overlays.cs:1667–1668`) và `"Add +3 TNT for this level!"` (`Overlays.cs:1799` — nút dưới đã ghi `Free +3 TNT`).
   - **Áp gọn `U-120b` v4 cho thẻ Rescue Pack:** bỏ `"Rescue Pack · +3 TNT"`, `"+1,000 Coins +1 Ball"`, `"Keep playing this level!"` → chỉ `Special Offer` + 3 icon số (`+3`, `1,000`, `×1`) + nút `$3.99`.
   - **Gọn `OOPS!` từ 27 → 8 từ:** `"You hit the blue building!"` → `"Blue Building Hit!"`; **BỎ** dòng mẹo `"Raise the Safety Net before you blast."` và dòng phụ `"Protects the blue building · 1 owned"` (thay bằng badge `×1` ngay trên icon nút `Use Safety Net`); **BỎ** `"Back to Home"` (đã có nút Home góc trên trái & `X`).
   - **37 câu `ftip` (5–12 từ, TB 8.4 từ):** đề xuất **PA-A (khuyên dùng)** — bỏ hẳn dòng `ftip` trên màn `Try Again` (giống Đối thủ A); hoặc **PA-B** — chỉ giữ bản ≤ 3–4 từ cho L1–L5 (`"Hit the legs"`, `"Blast one side"`).
3. **Thắng (`Overlays.Cleared`):**
   - **BỎ / ICON HOÁ:** `"99% Down · 2 TNT Left"` → đã có 3 sao nảy (`U-204`) hoặc chỉ số + icon gọn; `"Saved in Piggy Bank +150"` → `[icon heo] +150`; `"New levels fill the chest"` → `"Level Chest"` + `4/5`; `"Tap to Open! (0/3)"` → `"Tap! (0/3)"`; bỏ toast trùng `"+40 Bonus Coins!"`.
4. **Shop, Rương, Quà ngày (`Screens.cs`, `Economy.cs`):**
   - **Coin Packs:** bỏ tên `"Mini/Small/Medium/Big/Super/Mega Coin Pack"` → chỉ icon xu + số lớn `1,000` / `5,000` / `10,000` + nút giá.
   - **Starter Pack / Booster Bundle:** thay câu `"1,500 Coins + 2× each unlocked Booster"` bằng dãy icon + số (`[xu] 1,500` + `[Ball] ×2` + `[Net] ×2`).
   - **Piggy Bank:** bỏ `"Break it: get 2,850 coins"` / `"Clear levels to fill (Min 1,500)"` (thanh `2,850 / 5,000` + nút `Open Now` đã đủ rõ).
   - **Remove Ads:** `"No pop-up ads forever"` → `"No Pop-up Ads"` (3 từ); bỏ câu kỹ thuật `(Non-Consumable)`.
   - **Rương (Home):** bỏ dòng lặp (`"Beat 2 more..."` vs `"2 MORE TO OPEN"`, UX vòng 7), giữ thanh `3/5` + `[xu] +100` + `Play`.
   - **Daily Gift:** `"Claimed today — see you tomorrow!"` → `"Claimed!"`.

---

## 3. Ảnh mockup Trước / Sau cho Khai duyệt
- Ảnh công khai (chỉ dùng ảnh game mình, 0 ảnh/tên đối thủ):
  - `unity/mac-shots/u213-demo/01-before-after-hud-continue.jpg` (HUD L14 + Thẻ `Continue?` L14: Trước vs Đề xuất sau cắt chữ)
  - `unity/mac-shots/u213-demo/02-before-after-oops-shop.jpg` (Màn `OOPS!` L19 + Shop: Trước vs Đề xuất sau cắt chữ)
- Ảnh đặt cạnh Đối thủ A (trong `run/`, gitignore):
  - `unity/.loop/run/rd-competitors/text-audit/mockup-vs-competitorA.jpg`

## 4. Điểm cần Khai duyệt trước khi sửa code
1. Chốt **PA-A** (bỏ `ftip` trên `Try Again` như Đối thủ A) hay **PA-B** (chỉ giữ L1–L5 ≤ 4 từ)?
2. Chốt bỏ thanh `"Tap to place TNT"` từ L2+ & bỏ các toast giảng bài trong màn?
3. Chốt gọn `OOPS!`, `Continue?`, `Win` và đổi mô tả Shop sang icon + số như 2 ảnh mockup?
