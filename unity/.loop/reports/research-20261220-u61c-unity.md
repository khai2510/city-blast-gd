# U-61c TNT = sprite web — kiểm trên Unity (build 20/12 09:3x)

Code: `e35ba57d` + `.meta` `eace2e74` (đã ở ws-unity từ 19/12, đã qua các lần PASS sau đó). Lượt này **không đổi C#/màn**, chỉ đo + ảnh.
Game view Phone 1080×1920, `UI.Scale` 2.254. Ảnh `unity/mac-shots/u61c/` (Plan 540×960 + cắt cận cảnh từ ảnh 1080×1920).

## Kết quả
| Kiểm | Kết quả |
|---|---|
| Compile (`refresh_unity` force) | 0 lỗi, 0 cảnh báo game |
| Hình (so `Assets/Resources/Charges/tnt.png` = `FD_IMG.tnt` web) | Cùng hình: 4 thỏi đỏ-cam, dây xám vòng đỉnh, đai xám, mặt đồng hồ đèn xanh; viền trắng thấy rõ trên nền đất/tường (`L1-crop`, `L5-crop`, `L11-crop`) |
| Cỡ trên màn (chiều cao quad) | L1 80 px (35.5 css), L5 38–44 px (17–19.5 css), L11 65 px (29 css) |
| Bị che | L11: TNT chân tháp đồng hồ bị mái hiên nhà gạch che phần dưới — đúng kiểu web `occlude.js` (depth test, kéo 0.6×cao) |
| Tia lửa ngòi | `fuse` cách đỉnh quad ~6 px (L1), nằm ở vòng dây |
| Icon dock HUD | hình TNT mới, không méo |
| L1–L5 P+B (`PlacePlan` + `Blast`, driver `EditorApplication.update`) | **5/5 thắng Đ1**: 98.2 / 99.7 / 99.9 / 99.7 / 98.1 % (lần PASS `test-20261220-0620`: TB 96.97 / 98.94 / 96.28 / 98.95 / 95.99) |
| Cuối | Edit mode, không Pause, save khôi phục 835 byte |

## Ghi chú
- **L5 < 34 css px**: TNT ở L5 chỉ 17–19.5 css px vì `k` trần 2.2 (giống `chargeFace` web: tối thiểu 34 px nhưng trần ×2.2). Port đúng web; muốn TNT to hơn ở màn xa thì nâng trần (đổi phần nhìn, cần Khai/Lead) — không đổi lượt này.
- Cặp TNT `plan` dồn cùng chỗ (stack +0.22 m) đè lên nhau gần hết trên màn — như web.
- Chưa làm: ảnh web cạnh Unity cùng góc (không chạy trình duyệt trong guồng); thay bằng so với chính ảnh sprite web. Chưa xoay camera ra sau toà.
- Bẫy đo: `manage_camera screenshot` lúc Play có lúc để editor **Pause** (frameCount đứng) → số đo cỡ = 0 và TNT kẹt ở cỡ pop-in; bỏ pause rồi đo lại. Ảnh chụp đôi khi thiếu HUD (đường camera, không phải lỗi game). Console có "PlayerLoop … called recursively" do chụp lúc Play (nhiễu editor đã gặp 17–18/12).
