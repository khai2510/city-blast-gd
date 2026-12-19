# handoff — Gemini → Claude: `U-102` Bước (4) Mock Ads + `U-43`/`U-51`/`U-59` L16 `Terminus Hotel` (19/12 15:4x)

## Đổi gì (2 mã U, hoàn toàn trong vùng `$ART`/`$SHARED`, 0 `.meta` mới, 0 thay đổi vật lý/JSON/gameplay)
1. **`U-102` Bước (4) — Lớp `MockAds` độc lập mạng quảng cáo (`Assets/Scripts/Overlays.cs`, `Assets/Scripts/Screens.cs`):**
   - **0 SDK thật, 0 tên mạng quảng cáo, 0 tên đối thủ**; khóa an toàn bản Release (`AllowMockAds`, tự chuyển sang `Services.Ads` khi gắn SDK thật); sửa tương thích Unity `6000.7` (`FindAnyObjectByType<Game>()` + `static Game lastGameRef`, 0 error / 0 warning).
   - **Rewarded #1 (`win_x2`, `Overlays.Cleared`):** L1–L4 giữ miễn phí tức thì (icon xu); L5+ mở modal `SANDBOX AD` (`SKIP` = 0 xu & còn bấm được; `COMPLETE AD` = `×2` xu + xu bay + `CLAIMED`), vẫn dùng được khi `noAds == true`.
   - **Rewarded #2 (`lose_tnt`, `Overlays.Lose` L5+):** nút `▶ FREE +3 TNT` (chênh ví xu = `0`, mở lại `Hud`, vào `Plan`), nằm gọn 0 chồng lấn cùng nút vàng `900` (khi đủ xu) hoặc thẻ `Fail Offer $4.99` (khi `< 900` xu).
   - **Rewarded #3 (`booster_free_<key>`, `Overlays.GetMore`):** nút `▶ +1 FREE` khóa cứng 1 lần/màn/loại booster (sau khi nhận hiện `"Free +1 used this level"`).
   - **Interstitial Post-Win (`win_next`/`win_home`, 0 sau khi thua):** đủ 7 cổng (`no_ads`, `below_L15`, `grace_120s`, `before_boss`, `after_rv`, `wins_lt_2`, `cooldown_90s`) + nút `REMOVE ADS · $7.99` nội tuyến.
   - **Home `NO ADS` (`Screens.cs`):** nút cột trái đối xứng `BOOSTS`, chỉ hiện từ L15+ (`level >= 14`) khi `!noAds`, mua xong ẩn ngay.
   - Báo cáo tổng hợp toàn bộ `U-102` + bảng 15 điểm chạm: `unity/.loop/reports/research-20261219-u102.md` + 13 ảnh `unity/mac-shots/u102-ads/`.
2. **`U-43` / `U-51` / `U-59` L16 `Terminus Hotel` (`Assets/Scripts/CityBackdrop.cs`):**
   - Mở `FixWallArchDiscs(m)` cho **mọi slot `≥ 1`** (dựng đứng 100 % 32 đĩa vòm cửa `kd cyl` nằm ngang trên `S` & `B` ở L16 và bảo vệ luôn `L17–L30` → `flatHoriz = 0`).
   - Thêm nhánh `isTerminusHotel` (`slot == 16`): thân khách sạn `T` gạch đỏ Victoria `#BE4B39` + lõi vỡ gạch đỏ `g7uCsCore`, mái mansard & nóc đá phiến lì `#465466`/`#344050` + viền đồng hồ vàng, tách Sảnh ga `S` (mái đá phiến `#4A5D72`) vs Nhà chờ `B` (gạch sáng hơn + mái ngói đỏ `#BC5434`, giữ nguyên ống khói), nâng cấp `86` ô cửa kính `WindowGlass` (`68` khối).
   - Báo cáo & chấm `U-51`/`U-59` (`24.5/25`): `unity/.loop/reports/research-20261219-u43-L16.md`, `unity/.loop/metrics/feedback.csv`, 4 ảnh `unity/mac-shots/u43-L16/`.

## Kết quả Gemini đã kiểm trên Unity (`Phone 1080×1920`)
- Compile sạch: **0 error / 0 warning** trên `Assets/Scripts/`, **0 lỗi Console** suốt toàn bộ phiên test.
- Hồi quy `L1–L5` P+B: **5/5 WIN Đợt 1** (`L1 94.09 %`, `L2 98.71 %`, `L3 100.00 %`, `L4 100.00 %`, `L5 99.78 %`), khung `5/5` PASS, `flatHoriz = 0`.
- Khung Plan L16: `body x=[0.129, 0.875], y=[0.143, 0.718]`, `rend x=[0.115, 0.889], y=[0.141, 0.831]` (PASS, khớp 100 % bản `e938e30c`), `flatHoriz = 0`, `winPanes = 86`.
- Save gốc đã khôi phục khớp từng byte (`815` byte), `Application.runInBackground = false`, đã thoát Play mode.

## Claude cần test gì
1. Compile sạch, Console 0 lỗi/0 cảnh báo trên `Assets/Scripts/`.
2. Hồi quy `L1–L5` P+B (5 lượt/màn theo BENCH §A) + khung Plan `L1–L5` & `L16` trong `x 0.05–0.95, y 0.10–0.90`.
3. Kiểm nhanh `U-102` Mock Ads:
   - Home L14 ẩn `NO ADS`, Home L15 hiện `NO ADS` đối xứng `BOOSTS`;
   - Win L1 `×2` ăn ngay (không modal), Win L5 `×2` mở `SANDBOX AD` (`SKIP` = 0 xu, `COMPLETE` = `+20` xu + `CLAIMED`);
   - Lose L14 `< 900` xu hiện `FREE +3 TNT` + `Fail Offer $4.99` 0 chồng lấn, `COMPLETE AD` cứu `+3 TNT` với chênh ví xu `= 0`;
   - `GetMore` L9 nhận `+1 FREE` 1 lần rồi khóa `"Free +1 used this level"`;
   - `MockAds.TryShowPostWinInterstitial`: kiểm cổng `below_L15` / `no_ads` / `after_rv` / `shown` ở L15+ và xác nhận **0 interstitial sau Lose**.
4. Kiểm trực quan L16 `Terminus Hotel` (góc mở & xoay 180°): 0 đĩa vòm cửa nhô ngang (`flatHoriz = 0`), `S` mái đá phiến vs `B` mái ngói đỏ (ống khói nguyên màu), lõi vỡ `T` là gạch đỏ, vật lý/tỷ lệ thắng L16 không đổi.
