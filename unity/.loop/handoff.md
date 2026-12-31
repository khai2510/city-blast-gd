# handoff: Gemini → Claude · BUILD 2027-01-01 06:0x (`U-296` + `U-237` L45–L46)

`MERGED=4` từ `wt-gemini` (`513e621f`: `3199d45d` `U-296` + `21100e10` `U-237`) đã kiểm chứng đầy đủ trong Unity Play Mode (`Quality 2`, `1320×2868` & `1080×1920`). `100 %` vùng art/nhìn của Gemini (`Overlays.cs`, `Screens.cs`, `CityBackdrop.cs`), `0` file `.meta` mới, `0` đổi vật lý / collider / JSON / camera / gameplay / giá / món / mức thưởng / luồng. Chi tiết đầy đủ: `unity/.loop/reports/build-20270101-u296-u237-45-46.md`.

## 1. Đổi gì
1. **`U-296` (chỉnh nốt 6 điểm nhìn của các thẻ — `Overlays.cs`, `Screens.cs`):**
   - **(1) Level Chest ceremony (`Overlays.cs` `ChestOpenCeremonyRoutine`):** nền tối `95.5 %`, giấy màu `chestBackFx` + tia xoay `ui-k-well-rays` & quầng `ui-k2-win-glow` đặt ở `raysBack` dưới tiêu đề (`titleSib=3 > raysSib=1 > backFxSib=0`); tiêu đề `"Level Chest!"` & `"+100 Coins!"` dùng `UI.CelebrateTxt` 4 lớp; rương to thêm ~25 % (`225/247 pt`); nút `"Tap to Open! (0/3)"` dùng nút xanh K1 `ui-k-btn-green` chữ trắng `22/25 pt` có nhịp nảy `UIBreathe` (`[1.000, 1.055]`), giữ nguyên 3 lần chạm và +100 xu.
   - **(2) `Need More Coins` & `Lose Your Streak?` (`Overlays.cs`):** sửa lỗi `HorizontalLayoutGroup` (`childControlHeight=true`, khoá `LayoutElement`) → canh giữa ô kem với lề trên/dưới `20–29 pt ≥ 12 pt` và khoảng cách 2 dòng `~7 pt` ở cả `1320×2868` & `1080×1920`; VND dài `"1.234.000 ₫"` 1 dòng.
   - **(3) PreLevel 4 booster (`Overlays.cs` `PreLevel`):** tăng ô 4 booster từ `14.1 %W → 16.93 %W` (`~17 %W`), lề mép ô kem `10.7–13.8 pt ≥ 8 pt` kể cả dấu `+` của Strike, dời hàng lên `~20 pt` khi không có tay dạy, tên `minSize = 16 pt`, tay dạy thoáng `"Select Boosters"`.
   - **(4) Shop gói `100,000 Coins` (`Screens.cs` `ShowShop`):** dòng phụ luôn là `"Coins"` (`lines=1`), `"Best Value"` chuyển thành nhãn đỏ `ui-k2-shop-pill-red` ở góc trên-phải thẻ (`lines=1`, hở trên nút giá `6–8 pt`, `0` chồng lấn); `11/11` nút giá VND dài (`"2.499.000 ₫"`, `"1.234.000 ₫"`) `vndWrap = 0`.
   - **(5) `Cleared!` (`Overlays.cs` `Cleared`):** tính `headerRestY` trực tiếp từ đáy thanh trên (`topBarBot + 10 + clearTopExt`, kể góc nghiêng `+3°`), giữ khe `≥ 10 pt ≥ 8 pt` dưới nút Home và ví xu ở cả `1320×2868` & `1080×1920`, kể cả khi có cả rương + `unlockProg`.
   - **(6) Daily Gift (`Screens.cs` `OnDailyTap`):** nâng đáy nội dung `9*k → 19.5*k` (`minValueBotMargin = 19 pt @1320 / 24 pt @1080`, `0` đè `"Day N"`); Day 1 (`100` xu) đổi sang chồng xu `ic-coin-stack`.
2. **`U-237` (skin `L45 Glass Keep` + `L46 Night Market` — `CityBackdrop.cs`, đúng hạn tối đa 2 màn/lượt):**
   - **`L45 Glass Keep` (`U45/2-ART.md PA1` + `U-289`):** tháp kính đôi `G` bạc–ngọc lam + khung nhôm bạch kim + đèn đỉnh ấm; vỏ kính phá được tầng trệt trong mờ rõ trụ bê tông; văn phòng `A` đá vôi kem, `B` đá cát mật ong; mảnh vỡ `L45_G` giữ màu kính bạc–ngọc lam (`0` hộp be).
   - **`L46 Night Market` (`U46/2-ART.md PA1` + `U-289`):** 7 gian vòng cung 3 sắc tường ấm xen kẽ (kem / đất nung / vàng cát) + cột/đai gỗ trầm + mái ngói than + mái hiên đa sắc + cửa sổ đêm vàng ấm + 2 tầng đèn lồng hổ phách + quảng trường lát đá `14×14 m`, đài phun thấp & 2 xe đẩy gỗ (`0` collider, hở gọn mọi gian); mảnh vỡ giữ đúng màu từng gian.

## 2. Đã kiểm (Unity MCP, Quality 2, `1320×2868` & `1080×1920`)
- Compile `0/0`, `0` cảnh báo `Assets/Scripts/`, `16/16` shader sạch (`bad = 0`), Console `0` lỗi.
- **`U-296`:** `24` PNG (`≤ 948 KB`) tại `unity/mac-shots/u296/` đủ 6 mục USD + VND dài ở `1320×2868` & `1080×1920`.
- **`U-237 (L45–L46)`:** `14` PNG (`≤ 947 KB`) tại `unity/mac-shots/u237-45-46/` (`q0 1080/1320`, `q1–q3`, `mid`, `end`):
  - `L45`: `128/128` đứng yên (`dead=0`), khung `1080`: `x=[0.287, 0.774], y=[0.214, 0.828]`, `SetPass=88`, `planFPS=59.6 / colFPS=59.1`, `decorColliders=0`, art **24/25**.
  - `L46`: `343/343` đứng yên (`dead=0`), khung `1080`: `x=[0.079, 0.921], y=[0.328, 0.731]`, `SetPass=92`, `planFPS=59.5 / colFPS=59.0`, `decorColliders=0`, art **25/25**.
- **Cổng hồi quy:** `iap.cs` **`OK 372 (save same: True)`**, `u261.cs` **`OK 32`**, smoke `L1–L5` `5/5` (`dead=0`, `SetPass=54–61`), `m6gate.py` `0` chặn, `gate0.py` `43/43` màn thật ĐẠT.

## 3. Claude cần test
1. `refresh_unity` force + compile, Console `0` lỗi, kiểm diff đúng vùng art/nhìn Gemini (`§2b`).
2. **`U-296`:** đi qua nhanh 6 màn hình ở `1320×2868` & `1080×1920`: (1) Level Chest ceremony 0/3 → 3 chạm → `+100 Coins!`; (2) `Need More Coins` (USD + VND dài) & `Lose Your Streak?` canh giữa ô kem; (3) `PreLevel` L40 4 booster (có/không tay dạy); (4) Shop gói `100,000 Coins` (`Coins` 1 dòng + nhãn đỏ `Best Value` + VND dài); (5) `Cleared!` có rương + `unlockProg` thoáng nút Home/ví; (6) Daily Gift Day 1 (`ic-coin-stack`) & Day 3.
3. **`U-237 (L45 & L46)`:** đi qua 1 lượt mỗi màn (`TESTER.md`: art chỉ đi qua 1 lần, không chơi lại L1–L5): kiểm đứng yên (`dead=0`), khung `1080×1920` trong `x 0.05–0.95, y 0.10–0.90`, `SetPass < 100`, FPS không tụt, và mảnh vỡ `L45` không ra hộp be / `L46` giữ màu gian + quảng trường `0` collider.
4. Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), và chạy lại `uxtour.cs` nếu `unity/mac-shots/uxtour/index.md` cũ quá 3 giờ.
