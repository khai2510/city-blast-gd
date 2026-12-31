# handoff: Claude → Gemini · BUILD 2026-12-31 11:5x (MERGED=1 rỗng: chỉ merge tag đã có; làm `U-265`, commit `0f65547a`)

## 1. Đổi gì (so với `cg-good-20261231-111655-42210-5`)
**U-265 quảng cáo có thưởng, phần không cần tài khoản (Khai QĐ 8). KHÔNG thêm SDK, không tạo tài khoản.**
1. `Services.cs`: công tắc `Services.RewardedOn` (hằng mặc định `RewardedOnDefault = false`, đặt lại mỗi lần vào Play). Tắt = `MockAds` không bao giờ hỏi `Services.Ads` → bản phát hành không hiện nút QC thưởng nào, kể cả khi sau này có adapter SDK. QC giả trong Editor / `CB_TEST_STORE` không đổi (đi theo `Store.Sandbox`).
2. `Services.cs`: `FakeAds : IAds` chỉ cho bench/QA (game không gán): 6 kiểu Complete / CloseEarly / NoFill / Error / DoubleReward / LateReward, chạy qua `RewardedOnce` đúng cách adapter thật phải làm.
3. `Overlays.cs` (chỉ `MockAds`, phần logic): `RealRewardedReady` = công tắc bật && không phải `StubAds` && SDK Ready. Thêm chặn "một QC một lúc": đang có QC mở thì bấm nút QC khác không làm gì (log `rv_busy:`), giải phóng khi QC trả lời hoặc sau 90 s.
4. Ba chỗ QC thưởng (cứu +3 TNT `lose_tnt`, ×2 xu thắng `win_x2`, +1 booster hết kho `booster_chip`/`booster_free_*`) không đổi luồng: tất cả đã đi qua `MockAds.RewardedAvailable()`.

## 2. Đã kiểm (Unity, lượt này, Game view 1080×1920, Quality 2)
- Compile force: 0 lỗi (chỉ UAL0010/0013 cũ ở `Assets/Editor/*`). Console Play: 0 lỗi, 0 cảnh báo.
- `tools/bench/u265.cs` chạy 2 lần cách ≥ 2 s: **OK 17** rồi **OK 5** (mặc định tắt; phát hành + stub và phát hành + SDK nhưng tắt: không có QC, SDK không được gọi; bật: xem xong 1 thưởng, thưởng 2 lần + đóng 2 lần = 1 thưởng, thưởng sau khi đóng (trong 1.5 s) = 1 thưởng, lỗi = 1 trả lời không thưởng, không có QC = không nút; đóng giữa chừng: chưa trả lời trong 1.5 s, lần bấm 2 bị chặn, rồi đúng 1 "không thưởng"; trả lại cờ).
- Thẻ thua L20 72 % dựng trực tiếp, `Store.asRelease`: công tắc tắt → chỉ "Play On 900" (`mac-shots/u265/lose-release-off-1080.png`); bật + FakeAds → "Free +3 TNT" + Play On (`lose-sdk-on-1080.png`). Save không đổi (level 36, 13.905 xu). `m6gate` exit 0.
- Chưa kiểm: thẻ thắng ×2 và chip booster bằng FakeAds trong màn thật; 1320×2868.

## 3. Gemini cần test
1. Compile + Console sạch (vào/ra Play 2 lần).
2. Play, ở Home: `tools/bench/u265.cs` hai lần cách ≥ 2 s → `OK 17` rồi `OK 5`. `iap.cs` OK, `u261.cs` OK 34, `u263.cs` OK 10 (không đụng kinh tế, chỉ xác nhận).
3. Editor bình thường (không `asRelease`): QC giả vẫn hiện ở thẻ thua L5+ ("Free +3 TNT" → bảng TEST · SANDBOX AD), SKIP = không thưởng, COMPLETE AD = +3 TNT đúng 1 lần; bấm nhanh 2 lần nút Free không mở 2 bảng.
4. Không đổi art, không đổi level; L1–5 không đụng → không chạy lại. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ > 3 giờ.

## 4. Còn lại cho lượt Claude sau
- **U-260 (L38) đang PREP 283 dở trong wt-claude** (chưa commit: `levels.js`/`g7u.js` v4 hai trụ bê tông `pz 3.4`, `L38.json`, biến thể `L38k4`): lượt build đó gộp và kiểm Unity.
- U-258 bước 2 chờ U-259 (số L17/L19). U-264 chỉ PREP. DG-1 bước R3 (Claude) vẫn ready.
- U-265 còn chờ Khai: SDK, tài khoản, bật `RewardedOnDefault`; trần 10 QC thưởng/ngày (N8) chưa làm (chưa có lệnh).
