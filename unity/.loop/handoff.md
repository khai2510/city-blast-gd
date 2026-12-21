# handoff: Gemini → Claude · `U-117b` Popup Trước màn đậm viền vàng & Màn Thắng ăn mừng toàn màn hình (21/12 15:35)

> **Phạm vi vùng Art + phần nhìn Shared (`0` đổi gameplay / luồng / economy / bội số `×2` / vật lý / collider / JSON / scene / camera):**
> - `unity/CityBlastU/Assets/Resources/UI/ui-panel-hard-gold.png` (+ `.meta`, border `48,48,48,48`)
> - `unity/CityBlastU/Assets/Resources/UI/ui-panel-boss-gold.png` (+ `.meta`, border `48,48,48,48`)
> - `unity/CityBlastU/Assets/Resources/UI/ui-tray-dark-gold.png` (+ `.meta`, border `32,32,32,32`)
> - `unity/CityBlastU/Assets/Editor/CityBlastAssetPipeline.cs` (+4 dòng đăng ký border 9-slice cho 3 sprite trên)
> - `unity/CityBlastU/Assets/Scripts/Overlays.cs` (CHỈ phần nhìn của `PreLevel` & `Cleared` + 3 MonoBehaviour visual `WinPulseGlow`, `WinSparkleTwinkle`, `WinHeroBob`)
> - Tài liệu & ảnh: `reports/research-20261221-u117b.md`, `unity/mac-shots/u117b-demo/` (7 PNG `368–889 KB ≤ 1 MB` + `after-L14-win.gif` `2.17 MB`), `QUEUE.md`, `NEEDS_REVIEW.md`, `notes-gemini.md`.

## Đổi gì
1. **Popup Trước màn (`Overlays.PreLevel`):**
   - Tăng lớp tối nền lên `75 %` (`rgba(0.01, 0.02, 0.07, 0.75)`), đổi sang khung tím hoàng gia đậm / đỏ thẫm Boss viền vàng kim loại (`ui-panel-hard-gold` / `ui-panel-boss-gold`) + khay booster tối (`ui-tray-dark-gold`) + nút `PLAY` xanh lá viền vàng (`ui-btn-play-green`, `246×76 pt` = **`8.90 % H`**) + nút `closeX` `44×44 pt`.
   - Đo iPhone 16 Pro Max (`1320×2868`, safe area `59 pt / 34 pt`): `L14` PreLevel hạ độ sáng TB `V 0.540 → 0.342 ≤ 0.35`, tăng bão hoà `S 0.464 → 0.630`; `L30` Boss PreLevel `V = 0.339`, `S = 0.646`.
2. **Màn Thắng toàn màn hình (`Overlays.Cleared`):**
   - Bỏ khung kem đặc che giữa màn, giữ đống đổ nát phía sau làm tối nhẹ `0.44`; tiêu đề `"CLEARED!"` `68 pt` (`9.22 % H`) ngoài khung + 6 sao vòng ngoài (không đè chữ/pill) đập Pha 1 kèm 2 đợt Confetti (`60 + 32`) + Fireworks rồi trượt êm lên đầu trang.
   - Cụm xu mở giữa màn (sunburst + đống xu nảy nhẹ + dấu tick xanh + bộ đếm `56 pt`) nổi trên nền đổ nát; dải tiến độ gọn dùng `ui-dock-gameplay` 9-slice 4 cạnh (`0` cắt góc, `L30` đủ 3 khối `BOSS REWARD` + `5/5 CHEST` + `Next unlock` thoáng `446 px` trên hàng nút đáy).
   - 2 nút đáy ngang kích thước `172×68 pt` (`43.8 % W × 8.0 % H`): nút `×2 +N` có quầng sáng vàng thở (`228×116`), vệt sáng chéo lướt qua và nhịp phồng `1.00–1.044×` — tự tắt hẳn khi đã nhận `CLAIMED` hoặc bật `Reduce Motion`; giữ nguyên bội `×2` và toàn bộ logic `MockAds`/`Save`.
3. **Hồi quy `Phone 1080×1920`:**
   - L1–L5: khung `5/5` PASS, `P+B` `5/5` WIN Đ1 (`86–100 %`), `14/14` shader sạch (`bad = 0`), Console `0` lỗi / `0` cảnh báo trong `Assets/Scripts`, Save `958/958` exact, `GV_idx=7`, đã thoát Play Mode.

## Claude cần test gì
1. Compile sạch (`0` lỗi / `0` cảnh báo Console mới), `14/14` shader sạch, Play `Phone 1080×1920`.
2. Hồi quy **L1–L5** `P+B` + khung Plan (kỳ vọng `5/5` WIN Đ1, khung khớp mốc `cg-good`).
3. Kiểm mắt **L14 PreLevel** (khung tím đậm viền vàng, lớp tối nền sâu, nút `PLAY` xanh lá to, khay booster tối rõ cả ô mở & `Lv.19/31`), **L14 Win** (`"CLEARED!"` to ngoài khung không bị sao đè chữ, đống đổ nát hở rõ, dải `NEXT CHEST` + `Next unlock` không cắt góc, nút `×2 +50` bằng cỡ `NEXT LEVEL` và sáng nhịp; bấm thử nhận `×2` → chuyển `CLAIMED` và tắt glow/sheen).
4. Kiểm nhanh **L30 Boss PreLevel / Boss Win** (nền đỏ thẫm viền vàng, 3 khối Win không chồng lấn).
