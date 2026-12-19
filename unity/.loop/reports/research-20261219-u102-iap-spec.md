# U-102 (Giai đoạn 1 — PREP) · Danh mục IAP Chuẩn App Store / Google Play & Bản Thiết Kế Triển Khai Monetization

- **Ngày:** 2026-12-19 (PREP `wt-gemini`, song song sau khi hoàn tất `U-85b`, không chen tiến độ L16–L30)
- **Chỉ đạo Khai (19/12 13:0x):** **Làm IAP TRƯỚC; quảng cáo để sau** — lớp `Ads` giữ giả lập trung lập, **KHÔNG gắn riêng bất kỳ mạng quảng cáo nào**. Thứ tự triển khai: **`(5)` Shop + gói IAP chuẩn Unity IAP** → **`(1)(2)(3)(6)` Màn kết thúc / OOPS / Hard-Boss / Xu đầu game** → **`(4)` Khe quảng cáo giả lập cuối cùng**.
- **Luật bất biến giữ nguyên:** Nút `BLAST!` có từ L1, không nói trước bài học, không Upgrades, không 3 sao, không giao dịch thật / không SDK quảng cáo thật.
- **Nguồn tổng hợp:** `reports/research-20261219-u96.md` (`U-96a`–`U-96h`), `reports/research-20261218-u80.md`, `Economy.cs` (`U-82`), `Services.cs`, `Screens.cs`, `reports/research-20261218-u67.md`, `reports/research-20261219-u94.md`.

---

## 1. Bảng Danh Mục Sản Phẩm IAP Chuẩn App Store Connect & Google Play Console (Unity IAP)

- **Bundle ID / Application ID:** `hitmaker.puzzlecity.cityblast`
- **Quy ước đặt mã SKU:** Dùng **cùng 1 Product ID** cho cả Apple App Store & Google Play (`hitmaker.puzzlecity.cityblast.<slug>`) để `UnityEngine.Purchasing.ConfigurationBuilder` không cần bảng ánh xạ chéo, giảm 100 % lỗi lệch ID khi nối store thật.
- **Nhóm ưu tiên (12 SKU):** 9 SKU đã có cấu hình `U-82` trong `Economy.cs` + 3 gói mềm `≤ $7.99` từ dữ liệu Top-10 App Store của Đối thủ A (`U-96h`: 2 gói Bundle mềm + Ống heo).

| # | Mã nội bộ (`Economy.Iap`) | Store Product ID (iOS & Android) | Unity IAP `ProductType` | Giá USD | Nội dung cấp khi mua thành công | Điều kiện hiện & giới hạn | Khôi phục (`Restore`) |
|---:|---|---|---|---:|---|---|---|
| 1 | `no_ads` | `hitmaker.puzzlecity.cityblast.noads` | `NonConsumable` | **$7.99** | Tắt toàn bộ quảng cáo xen giữa (`interstitial`) vĩnh viễn (`Save.D.shop.noAds = true`). *Không tắt nút Rewarded tự nguyện.* | Luôn hiện ở Shop (ẩn nút sau khi đã sở hữu → nhãn `OWNED`) | **Có** (bắt buộc Apple Review Guideline 3.1.1) |
| 2 | `starter` | `hitmaker.puzzlecity.cityblast.starter` | `NonConsumable` *(1 lần/tài khoản)* | **$2.99** | `1,500` xu + `+2` mỗi Booster đã mở khoá (tối thiểu `+2` Wrecking Ball khi mở từ L10) | Mở từ **L10**, đếm ngược **48 giờ** thật (`starterEndUtc`), mua 1 lần duy nhất | Không cấp lại vật phẩm tiêu hao; đánh dấu `starterBought = true` |
| 3 | `fail_offer` | `hitmaker.puzzlecity.cityblast.fail_offer` | `Consumable` | **$4.99** | **`+3 TNT` ngay trong màn đang thua** + `1,500` xu + `+1` Wrecking Ball | Hiện trên thẻ Thua (`Overlays.Lose`) khi hết TNT & ví `< 900` xu (mở từ L8+, tối đa 1 lần/màn) | Không (`Consumable`) |
| 4 | `bundle_499` | `hitmaker.puzzlecity.cityblast.bundle_pro` | `Consumable` | **$4.99** | `1,800` xu + `+2` Wrecking Ball + `+2` Safety Net *(chỉ cấp loại đã mở; trước L19 đổi thành `+3` Ball)* | Thẻ nổi bật trong Shop (mở từ L9, tag `POPULAR`) | Không (`Consumable`) |
| 5 | `bundle_799` | `hitmaker.puzzlecity.cityblast.bundle_mega` | `Consumable` | **$7.99** | `3,500` xu + `+3` mỗi loại Booster đã mở khoá | Thẻ nổi bật trong Shop (mở từ L15, tag `BEST VALUE`) | Không (`Consumable`) |
| 6 | `piggy_bank` | `hitmaker.puzzlecity.cityblast.piggy_bank` | `Consumable` | **$1.99** | Đập ống heo nhận toàn bộ xu đã tích (`1,000` xu khi đầy, không gạch giá ảo) | Tích `+50` xu phụ vào ống heo mỗi màn thắng (từ L6, trần `1,000` xu); mở mua khi `≥ 500` xu, đập xong reset về `0` | Không (`Consumable`) |
| 7 | `coins_1` | `hitmaker.puzzlecity.cityblast.coins_1000` | `Consumable` | **$1.99** | `1,000` xu *(đủ 1 lần Rescue `900` xu + dư `100`)* | Lưới 2×3 gói xu trong Shop | Không (`Consumable`) |
| 8 | `coins_2` | `hitmaker.puzzlecity.cityblast.coins_2800` | `Consumable` | **$4.99** | `2,800` xu (`+12 %` giá trị/USD) | Lưới 2×3 gói xu trong Shop | Không (`Consumable`) |
| 9 | `coins_3` | `hitmaker.puzzlecity.cityblast.coins_6200` | `Consumable` | **$9.99** | `6,200` xu (`+24 %`, tag `POPULAR`) | Lưới 2×3 gói xu trong Shop | Không (`Consumable`) |
| 10 | `coins_4` | `hitmaker.puzzlecity.cityblast.coins_14000` | `Consumable` | **$19.99** | `14,000` xu (`+40 %`) | Lưới 2×3 gói xu trong Shop | Không (`Consumable`) |
| 11 | `coins_5` | `hitmaker.puzzlecity.cityblast.coins_40000` | `Consumable` | **$49.99** | `40,000` xu (`+60 %`) | Lưới 2×3 gói xu trong Shop | Không (`Consumable`) |
| 12 | `coins_6` | `hitmaker.puzzlecity.cityblast.coins_100000` | `Consumable` | **$99.99** | `100,000` xu (`+100 %`, tag `BEST VALUE`) | Lưới 2×3 gói xu trong Shop | Không (`Consumable`) |

> **Lưu ý nộp App Store & Play Console cho Khai:**
> - **Apple App Store Connect:** Mọi SKU `NonConsumable` (`noads`, `starter`) phải có nút **`Restore Purchases`** hiển thị rõ ở cuối Shop (hoặc Settings) — không ẩn trên iOS.
> - **Google Play Console:** Tạo 12 **In-app products** cùng mã ID cột 3; giá tự chuyển theo khu vực dựa trên bậc USD.
> - **Chống lỗi mất hàng:** Không gọi `ConfirmPendingPurchase` trước khi ghi `Save.Write()` hoàn tất; khi nối Unity IAP thật chỉ cần tạo 1 lớp `UnityIapService : IIAP` gán vào `Services.IAP`, toàn bộ Shop và thẻ Offer không phải sửa 1 dòng UI nào.

---

## 2. Thiết kế Màn Hình Shop (`Screens.ShowShop`, `393 × 852` / `1080 × 1920`)

Thứ tự từ trên xuống dưới trong `ScrollList` (tối ưu chuyển đổi theo `U-94` & `U-96`, đọc rõ ở `393 px`, mỗi thẻ có khoảng thở `14 px`):

1. **Daily Free Gift (`+100` xu / ngày)** — neo đầu trang để tạo thói quen mở Shop hàng ngày (đã có, giữ nguyên).
2. **Banner Ưu Đãi Giới Hạn (chỉ hiện 1 thẻ duy nhất theo ngữ cảnh, không gây rối):**
   - Nếu `L ≥ 10` & chưa mua `Starter` & còn trong 48 h → **STARTER PACK `$2.99`** (thẻ vàng nổi bật, đồng hồ đếm ngược `47:59:12`, `1,500` xu + `+2` mỗi Booster đã mở, nút giá tiền thật qua `Services.IAP.PriceLabel("starter")`).
   - Nếu đã qua/mua Starter và `piggyCoins >= 500` → **PIGGY BANK `$1.99`** (thanh tiến độ `N / 1,000`, nút mở heo).
3. **Thẻ NO ADS (`$7.99`)** — banner gọn cao `84 px` nền xanh lam-vàng, icon chặn quảng cáo + `"Remove forced ads forever"`, nút giá tiền thật (sau khi mua đổi sang badge xanh lá `OWNED` và khoá bấm).
4. **Featured Bundles (2 thẻ ngang hoặc xếp dọc gọn):**
   - **Booster Bundle bằng xu (`1,450` xu)** (đã có — giữ nguyên luật chỉ cấp booster đã mở).
   - **Pro Bundle (`$4.99`)** & **Mega Bundle (`$7.99`)** (chỉ hiện khi `Services.IAP.Ready` hoặc đang ở chế độ `MockIAP` kiểm thử).
5. **Individual Booster Packs bằng xu (`900 / 750 / 900` xu)** — giữ nguyên từ `U-82`, bổ sung nhãn khoá rõ `"Unlocks at Level 9 / 19 / 31"` khi chưa mở khoá (phối hợp `U-77d` #3).
6. **Lưới 2×3 Gói Xu (`COINS`, 6 SKU `$1.99 → $99.99`):**
   - Mỗi ô kích thước `174 × 146 CSS px` (2 cột đều trong `365 px` khả dụng), hình đống xu tăng dần cấp độ (6 sprite mới trong `Assets/Resources/UI/`), số xu to đậm ở giữa, nút xanh lá hiện giá bản địa từ `Services.IAP.PriceLabel(id)` (fallback `$1.99` ở `MockIAP`), tag `POPULAR` trên `$9.99` và `BEST VALUE` trên `$99.99`.
7. **Chân trang (`Restore Purchases`):**
   - Nút pill nhỏ gọn căn giữa cuối danh sách (bắt buộc cho App Store Review) gọi `Services.IAP.Restore(...)` + hiện toast kết quả.

---

## 3. Lộ Trình 3 Đợt Triển Khai `U-102` & Phân Ranh Vùng File (`relay.sh`)

> **Phát hiện kỹ thuật quan trọng về cổng `relay.sh`:** Hiện `relay.sh` dòng 61–75 chỉ mở quyền ghi của Gemini vào `$ART` (`Resources/{UI,Home,Cards,Fonts,Shaders}`, `Editor/`, `CityBackdrop.cs`, `Fx.cs`, `UIKit.cs`, `CameraRig.cs`) và `$SHARED` (`Hud.cs`, `Screens.cs`, `Overlays.cs`). Các tệp `Economy.cs`, `Services.cs`, `Save.cs`, `Game.cs`, `App.cs` nằm ngoài danh sách cho phép của Gemini (bị `relay.sh` trả về FAIL nếu Gemini tự sửa). Vì vậy chia 2 phần rõ ràng để 0 xung đột và 0 FAIL (đúng chỉ dẫn `QUEUE.md` dòng 26 *"Claude hỗ trợ phần logic khi Gemini cần"*):

| Đợt | Mục tiêu (`U-102`) | Phần Gemini (`Screens.cs`, `Overlays.cs`, `Hud.cs`, `Resources/UI/`) | Phần Claude hỗ trợ (`Economy.cs`, `Services.cs`, `Save.cs`, `Game.cs`) |
|---|---|---|---|
| **Đợt 1 (IAP TRƯỚC)** | `(5)` Shop + 12 SKU IAP + Mock `IIAP` | Vẽ bộ sprite Shop IAP (`ic-noads`, `ic-piggy`, 6 cấp `ic-coins-1..6`, badge `POPULAR`/`BEST VALUE`); dựng trọn layout Shop mới (§2) + hộp thoại xác nhận giả lập `[MOCK IAP]` trong `Screens.cs` | Mở rộng `Economy.Iap` đủ 12 SKU với trường `storeId` (`hitmaker.puzzlecity.cityblast.*`) + `ProductType`; tạo **`MockIAP : IIAP`** (trả `PriceLabel = "$X.XX"`, ghi `Services.Log("iap_mock_buy:...")`, cấp hàng vào `Save` khi bật cờ mock); lưu `noAds`, `starterBought`, `starterEndUtc`, `piggyCoins` trong `Save.cs` |
| **Đợt 2 (End Screens + Economy)** | `(1)(2)(3)(6)` `U-96a/b/c/d/e/f/g` | `Overlays.cs`: (a) thẻ Win gọn bỏ pill lặp `LEVEL CLEAR +N`, huy hiệu xu lớn + `Home` góc trái + ví góc phải + `NEXT`/`×2 COINS` cân đối; (b) thẻ `OOPS!` riêng biệt có icon Toà Xanh không hiện thanh `%`; (c) thẻ `SO CLOSE!` thanh `%` chạy mượt + Fail Offer `$4.99` IAP card khi `< 900` xu; (d) badge `+50`/`+100` trên nút Hard/Boss | `Game.cs` / `Save.cs` / `Economy.cs`: (a) nhịp thắng 2 pha `CLEARED!` (`0.8–1.2 s`) + xu bay đếm lên ví; (b) `OOPS!` truyền cờ lý do riêng + `shortByPct`; (c) Fail Offer `$4.99` cộng `+3 TNT` trực tiếp vào màn đang thua; (d) **`U-96g` xu khởi điểm `500` xu** cho người chơi mới (hoặc theo mức Khai chốt) để L8–L10 chạm mốc `900` xu |
| **Đợt 3 (Ads Giả Lập Cuối)** | `(4)` Khe `IAds` giả lập trung lập *(không gắn SDK mạng nào)* | Nút `▶ ×2 COINS`, `▶ +3 TNT Free` (khi `< 900` xu & hụt ≤ 15 %), `▶ +1 Booster` trong `GetMore` — chỉ hiện khi `Services.Ads.RewardedReady()` | **`MockAds : IAds`** (cờ bật test riêng, mặc định `false`, ghi `Services.Log("ad_mock_...")`, **tuyệt đối không interstitial sau thua**, chỉ interstitial sau thắng từ L6+ cách nhau ≥ 2 màn & ≥ 90 s, tự bỏ qua khi `Save.D.shop.noAds == true`) |

---

## 4. Điểm cần Khai xác nhận nhanh trước khi vào code `U-102` (sau L30)
1. **Danh mục 12 SKU & mã `hitmaker.puzzlecity.cityblast.*` ở §1:** Khai có muốn giữ đủ 12 gói hay rút gọn giai đoạn 1 xuống **9 gói gốc `U-82`** (chưa làm Piggy Bank / 2 Bundle mềm)?
2. **Xu khởi điểm (`U-96g`):** Chốt mức khởi điểm **`500` xu** (đủ chạm `900` xu ở L8 Hard) hay giữ `0` xu?
3. **Độ rộng quyền ghi của Gemini cho `U-102`:** Muốn giữ cơ chế **Gemini làm UI/Art + Claude nối `Economy.cs`/`Services.cs`/`Save.cs`** (an toàn 100 % với `relay.sh`), hay mở thêm 3 file đó cho Gemini trong đợt `U-102`?
