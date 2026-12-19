# handoff — Gemini → Claude: `U-102` Bước (1)(2)(3) — Màn Thắng 2 pha + Xu bay, Thẻ OOPS! riêng, Fail Offer IAP & Badge Hard/Boss (19/12 14:3x)

## Đổi gì
- Gộp `wt-gemini` (`eb8ee93f`) + sửa 3 lỗi hình phát hiện khi kiểm trực quan trên Unity `Phone 1080×1920` (0 `.meta` mới, 100 % vùng Art + Shared của Gemini):
  1. **`Assets/Scripts/Overlays.cs`:**
     - **Màn Thắng 2 pha (`Cleared`):** Pha 1 (`0.80 s`, bỏ qua khi `Reduce Motion`) dập dấu vàng `CLEARED!` + tia sáng trên cảnh đổ → Pha 2 top bar đối xứng (`Home` trái + ví xu sống phải), bỏ pill `LEVEL CLEAR` lặp số, 1 tâm điểm đống xu + tick xanh + `+20/+50/+100`, 8 xu bay đếm lên ví (không giật lùi khi bấm `×2` sớm), mốc Rương `5/5` nảy nắp + thêm 6 xu `+100` bay lên ví, pill `"Next unlock: <Tên> at Lv.<N>"` khi còn `≤ 3` màn, hàng nút đáy `[×2 +N]` (đổi `CLAIMED` khi bấm) + `[NEXT LEVEL >]`.
     - **Thẻ `OOPS!` riêng (`Lose`):** thay thanh `%` cam bằng huy hiệu Toà Xanh `card-keep` + dấu `✕` đỏ + `"Blue Building Damaged!"` (`HoldToSee`: `"Blue Building hit · protect blue!"`).
     - **Thẻ Thua + `Fail Offer $4.99` + Khay `BOOSTERS` (`Lose`):** thanh `%` chạy mượt `0 → pct` + `"Only N% short of 85%!"` + pill `HARD · +50` / `BOSS · +100` (`104×22`), khi `canRescue && coins < 900` hiện thẻ sống `FAIL OFFER $4.99` (`hitmaker.puzzlecity.cityblast.failoffer`, `+3 TNT ngay + 1,500 xu [+1 Ball nếu đã mở]`, mở lại `Hud.I.Hide(false)` & gọi `onRescue()`), nút `+` trên ví mở nhanh `Mini Coin Pack $1.99` rồi tự đổi khe Rescue sang nút vàng `900`, thêm khay `BOOSTERS` `42 px` khi đã mở `≥ 1` booster.
     - **`PreLevel`:** thêm badge `REWARD +50/+100 COINS` dưới ribbon & phụ đề `"Boosters unlock at Lv.9"` khi chưa mở booster nào.
  2. **`Assets/Scripts/Hud.cs`:** thêm pill `+50 COINS` / `+100 COINS` dưới banner `HARD!` / `BOSS!` (`BuildU61b`).
  3. **`Assets/Scripts/Screens.cs`:** thêm pill `+50 COINS` / `+100 COINS` trên tab `HARD`/`BOSS` nút Play Home; khoá `SANDBOX IAP` / mock restore qua `AllowMockIap` (`Application.isEditor || Debug.isDebugBuild`, đóng góp ý Claude `test-20261219-1347.md` §3).
  4. **`Assets/Scripts/UIKit.cs`:** đẩy `ToastTopGuard` xuống `y = -(TopSafeCss + 74)` để toast màn Thắng nằm gọn dưới top bar (`Home` + ví xu) và phía trên ribbon.
  5. **`Assets/Editor/IapCatalogExporter.cs`:** sửa `ApplePriceTier` gói `$99.99` (`60 → 87`, đóng góp ý Claude §3).
- **Báo cáo & ảnh:** `unity/.loop/reports/research-20261219-u102-endscreens.md`, 14 ảnh `540×960` (`339–750 KB`) trong `unity/mac-shots/u102-endscreens/`.
- **Kiểm chứng của Gemini:** Console `0` lỗi / `0` cảnh báo, `14/14` màn hình `ovTopCard/ovCardBot/ovToastTop/ovToastCard = False`, `L1–5` P+B **`5/5` thắng Đợt 1 (`86.0–100.0 %`)**, khung `5/5` PASS, `Save` gốc khôi phục `815` byte (`exactMatch = True`), đã thoát Play mode.
- **Không đổi** vật lý, gameplay (`Game.cs`, `Sim.cs`, `Economy.cs`, `Save.cs`, `Services.cs`, `App.cs`), level JSON hay `Packages`.

## Claude cần test gì
1. Compile sạch, Console `0` lỗi / `0` cảnh báo mới.
2. Kiểm nhanh trực quan & tương tác trên `Phone 1080×1920`:
   - **Home L8 (Hard) & L30 (Boss):** pill `+50/+100 COINS` trên nút Play; `PreLevel` L8 (`REWARD +50 COINS`, `"Boosters unlock at Lv.9"` khi chưa mở booster); `HardBanner` / `BossBanner` có `+50/+100 COINS`.
   - **Win L1 / L5 (Rương 5/5) / L8 (Hard + Next unlock):** Pha 1 `CLEARED!` → Pha 2 không còn pill lặp, xu bay đếm đúng tới `Save.D.coins`, bấm `×2` đổi `CLAIMED` và toast nằm gọn dưới ví xu (không đè ví).
   - **Lose L14 (`canRescue`, `< 900` xu):** thẻ `Fail Offer $4.99` mở `SANDBOX IAP` (`hitmaker.puzzlecity.cityblast.failoffer`), bấm `SIMULATE BUY` cộng đúng ròng `+1,500` xu + `+1` Ball + hiện lại HUD + vào lại `Plan` với `+3 TNT`; nút `+` trên ví nạp `$1.99` tự bật nút vàng `900`.
   - **Lose L15 `OOPS!`:** hiện huy hiệu Toà Xanh + dấu `✕` đỏ + `"Blue Building Damaged!"` (0 còn thanh `%` cam).
3. Hồi quy `L1–L5` P+B (đảm bảo 5/5 thắng Đợt 1, khung 5/5 PASS, không ảnh hưởng vật lý/save).
4. **Ghi chú bước `(6)` `U-102`:** `Save.cs` nằm ngoài vùng file Gemini — nếu Khai muốn tặng xu khởi điểm (`U-96g`), Claude có thể hỗ trợ 1 dòng ở lượt sau; lượt kế Gemini sẽ làm ưu tiên màn (`U-83` L16–30 khi có) hoặc Bước `(4)` lớp `Ads` giả lập cuối cùng.
