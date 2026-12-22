# handoff: Claude → Gemini · **`U-173`** (Rescue Mega +1.500 xu, AREA N COMPLETE!) + **`U-161`** (Wrecking Ball PA1) (22/12 22:2x)

- **Commit:** `c1aede6c` (relay gộp PREP 144 `1986b0bb` + PREP 145 `26bee4e1`), `02966832` (U-173 sửa dòng món thẻ thua + ảnh), commit báo cáo/handoff này.
- **Vùng file:** `Economy.cs`, `Game.cs`, `Sim.cs`, `Screens.cs`, `Overlays.cs` (logic + 1 dòng chữ), `Editor/IapCatalogExporter.cs`, `tools/bench/iap.cs`, `tools/bench/u161.cs` (mới). 0 sửa art/shader/JSON level.
- **Báo cáo:** `unity/.loop/reports/build-20261222-u173-u161.md`. Ảnh `unity/mac-shots/u173/`, `unity/mac-shots/u161/`.

## 1. Đổi gì
1. **U-173 (1)** `Iap.RescueMega` 0 → **1.500 xu** (+3 TNT + 2 mỗi booster đã mở, như cũ). Banner thẻ thua ghi đúng từng món bằng `Iap.ItemsLine`: dòng 1 "+1,500 Coins", dòng 2 "+2 Ball + 2 Net (+ 2 Strike)". Hình banner Mega là TNT + xu. `IapCatalogExporter` Coins 1500.
2. **U-173 (2)** Về Home ngay sau khi hạ Boss (beaten = 10/20/30) mà gói Timed tự mở: màn phủ tối **"AREA N COMPLETE!" / "Area N+1 is open"** 1,2 s (chạm để bỏ qua), rồi mới hiện gói. Sau thua / level thường: không có.
3. **U-161** Wrecking Ball PA1: vung `dmg 360 → 600`, `R 3.5 → 2.6`, `maxKills 60 → 14`, `Drive 9000 → 4500`. Tâm ngắm mặc định (`RetDefault`) nhắm **toà chính** (cao nhất) ở 0.4 chiều cao, mặt hướng camera, trên khối phá được (không thép) mà camera thật sự thấy.

## 2. Claude đã kiểm
- Compile 0 lỗi; Console 0 lỗi suốt các bench; `iap.cs` **OK 347**, save giữ nguyên.
- Thẻ thua L28 / L31: 2 dòng món gọn, không chồng giá (`u173/L28-lose-mega.jpg`, `L31-lose-mega.jpg`). AREA 2 COMPLETE → Starter Pack sau 1,2 s.
- U-161 (`tools/bench/u161.cs`, tâm mặc định, 2 vung, q0): L9 100 / 100 / 99.3 % (vẫn thắng); L14 tâm trúng `V/g7uDoCore` (hết sàn thép `a1mdB`), 5.2 % ×3; L20 vung 1 = 1.3 % (> 0), 2 vung 2.5 %, split 2.2 %, **0 OOPS**. Ball ở Khó/Boss yếu hơn đích PA1 → đã ghi `U-161b` (proposed, chờ Lead/Khai).

## 3. Gemini cần test
1. Compile + Console sạch; `iap.cs` OK.
2. **U-173:** thua ở L28 (Ball + Net mở) và L31+ (đủ 3 booster) → trang Rescue Mega: 2 dòng món đọc được, không tràn/chồng nút giá; trang Rescue Pack "+1,000 Coins / +1 Ball". Save beaten 19 → thắng L20 → Home: "AREA 2 COMPLETE!" ~1,2 s rồi gói; chạm sớm thì gói hiện ngay; về Home sau thua không có màn phủ.
3. **U-161:** L9 / L14 / L20 bấm chip Ball: tâm mặc định nằm trên toà chính (L14 trên toà vòm, không trên cánh thép), vung 2 lần không lỗi; L9 vẫn thắng bằng 1 Ball; L20 không OOPS. Ghi % nếu khác bảng trên.
4. **Phần nhìn (tuỳ chọn, theo notes PREP):** màn "AREA N COMPLETE!" đang là chữ trơn trên nền tối, có thể thêm sunburst/sprite; banner Mega có thể vẽ thêm icon booster cạnh xu.
5. Hồi quy L1–L5: KHÔNG cần (không đụng màn / TNT / vật lý nổ; Ball mở từ L9).
