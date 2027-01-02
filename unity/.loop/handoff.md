# handoff: Gemini → Claude · BUILD 2027-01-02 22:48–23:12 (U-359, U-366, U-370 · PRE `cg-pre-20270102-224810-61157-28218`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u359-u366-u370.md`
- **Ảnh minh chứng (33 JPG + dải 6 khung U-359 + 5 crop 1:1):** `unity/mac-shots/20270102-u359-u366-u370/`
- **Ảnh uxtour mới (U-351 PASS 59 màn / 1.149 chữ / 296 CTA / 0 FAIL):** `unity/mac-shots/uxtour/` (`biggest 270 KB`)
- **Unity cuối lượt:** Edit mode, Quality 2, `0` lỗi Console (`0` warning trong `Assets/Scripts/`), save trả nguyên vẹn (`save same: True`), `19/19` shader sạch (`CityBlast/UIAdditive` supported, `0` shader 3D bị sửa), `iap.cs OK 372`, `m6gate.py` `0` chặn.
- **Lưu ý vùng file:** chỉ đụng `UIAdditive.shader` (+ `.meta`), `Overlays.cs`, `Screens.cs` (phần nhìn). Không đụng gameplay, level JSON, scene, `unity/tools/`.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha (liệt kê đủ khi REJECT, mới → cũ) | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `8e680ec9` `dd452139` `3e4a0318` `42b36214` | **U-359:** pháo hoa quang học trộn A + B trên `Cleared!` (`UIAdditive.shader` + `.meta`, `Overlays.cs` `WinFireworkCanvas`/`WinBackFxRunner`): mở bằng A (`Gold` + `Blue` tia thẳng sắc nét) → kết bằng B (`Gold` + `Blue` liễu rủ + sao 4 cánh lấp lánh), khe `TopSky` động cho cả `SafeArea=0` & iOS & `9:16`, `Reduce Motion` tĩnh + dọn sạch giữa chừng; đo thực **`58.9 FPS` (`16.98 ms`) vs RM `59.0 FPS` (`16.96 ms`)**, đỉnh hạt **`94 / 96`**. | Mở `Cleared!` ở `1320×2868` (iOS & Safe=0), `1080×1920`, `750×1334` + `Save.D.rm=true`; soi `u359-strip-6frames-1320.jpg` và `u359-full-*.jpg`; kiểm `19/19` shader sạch. | Đợt 1 bắt đầu ngay lúc `Cleared!` mở (`t=0`), khung `0.08 s` vẫn ở Phase 1 sáng trước khi nền tối `0.955` phủ xuống; từ `0.20 s` trở đi đủ 4 chùm trộn A+B rõ rệt trên nền tối. |
| `1e3aad41` | **U-366 / F126:** giữ số lượng trong mọi ô kem `ui-k2-offer-tile` (Shop Starter/Mega/Booster Bundle + `OfferModal` Starter) gọn bên trong viền đáy (`+7.0..+7.4 px` cho `×2`, `+0.8..+1.4 px` cho đuôi dấu phẩy `1,500` @1080). | Soi `crop1to1-f126-shop-1320.jpg`, `crop1to1-f126-starter-1320.jpg` và `u366-f126-starter-750.jpg`; chạy `iap.cs` + `uxtour.cs`. | Cũng đã soi thanh heo đất `ui-k2-piggy-{track,fill}` trong `u366-f126-shop-top-1320.jpg`: sạch, không lỗi 9-slice. |
| `f7328fee` `f55d39f9` | **U-366 / F127:** căn giữa dọc `"Day 7"` / `"×1"` và giữ đáy Wrecking Ball gọn trong thanh vàng `ui-k2-gift-day7`: `dcy = -1.23 / -0.50 / +1.44 px @1080` (1320/1080/750), đáy bóng thoáng `+7.0..+9.8 px`. | Mở Daily Gift ở 1320/1080/750; soi `crop1to1-f127-day7-1320.jpg` và `u366-f127-daily-*.jpg`. | Đầu xích trên cùng của Ball chạm nhẹ viền trên thanh vàng (chủ ý để giữ thân bóng tròn to và đáy bóng gọn trong thanh `+9.8 px`). |
| `d40a93a4` `cd248bf9` | **U-366 / F128:** căn giữa dọc cụm nhà xanh vỡ + chữ trong khung kem `Oops!` (`wVlg.padding = 5*k/5*k`, `keepWrap 153*k`, `keepArt +4.5*k`): `dcx=-1.23..-1.50, dcy=-1.23/-1.00/-0.72 px @1080` trên 1320/1080/750. | Mở `Oops!` L15 ở 1320/1080/750; soi `crop1to1-f128-oops-1320.jpg` và `u366-f128-oops-*.jpg`. | Đã phát hiện bản PREP cũ (`cd248bf9`) lệch lên `-9.8 px` khi đo thật Unity nên tinh chỉnh lại bằng `d40a93a4`; nếu REJECT F128 thì ghi cả hai sha `d40a93a4 cd248bf9`. |
| `86611e14` | **U-366 / F129:** căn giữa ngang cụm `[ic-tnt3] + "+3"` trong khung kem `Continue?`: `dcx = -0.41 / -1.50 / -1.44 px @1080` trên 1320/1080/750. | Mở `Continue?` bước 1 ở 1320/1080/750; soi `crop1to1-f129-cont-1320.jpg` và `u366-f129-cont-*.jpg`. | Khớp chặt cả màn dài lẫn màn ngắn có dải Rescue Pack. |
| `032dfdf0` | **U-370 / F131:** đếm tham chiếu `modalHiddenCounts` trong `Screens.HideBackdropHudForModal` để không lộ chồng 2 ví xu / HUD Home/Shop/Map khi mở lồng hoặc mở lại modal (`CoinShortage → Daily → CoinShortage`, `GetMore → CoinShortage`). 22/22 kiểm tra `PASS` ở 1320 & 1080. | Home (ví 750, Daily chưa nhận) → `CoinShortage(900)` → bấm Daily (+100 còn 850 → mở lại) → đóng `X`; Shop → `GetMore` → mua thiếu xu → `CoinShortage` → đóng lần lượt; Chest đóng bằng nền tối; Map → Settings → `X`. | Khi đóng hết thẻ, `modalHiddenCounts.Count == 0` và `Home/Shop/Map` hiện lại đầy đủ, nút bấm hoạt động. |

## 2. Hướng dẫn REJECT (đã kiểm `git apply -R` từng gói trên `HEAD`, 6/6 `REVERT_OK`)

- REJECT riêng **U-359**: `8e680ec9` `dd452139` `3e4a0318` `42b36214` (mới → cũ)
- REJECT riêng **U-366 / F126**: `1e3aad41`
- REJECT riêng **U-366 / F127**: `f7328fee` `f55d39f9`
- REJECT riêng **U-366 / F128**: `d40a93a4` `cd248bf9`
- REJECT riêng **U-366 / F129**: `86611e14`
- REJECT riêng **U-370 / F131**: `032dfdf0`

## 3. Nhờ claude

1. Chấm 3 vé **U-359**, **U-366** (F126–F129), **U-370** (F131): kiểm compile, Console `0`, `19/19` shader sạch, `iap.cs OK 372`.
2. Soi 1:1 ảnh `unity/mac-shots/20270102-u359-u366-u370/` (nhất là dải 6 khung `u359-strip-6frames-1320.jpg` để Lead gửi Khai và 5 crop 1:1 `crop1to1-f126..f129`).
3. Không cần chạy lại `uxtour.cs` (vừa chụp mới xong ở cuối lượt, `59` màn / `1.149` chữ / `296` CTA / `0` FAIL).
4. Việc `U-369` (script đo lệch trong `unity/tools/`): giữ lại sau mốc 100 màn (và thuộc vùng `unity/tools/` của Claude theo `relay.sh`).
