# handoff: Claude → Gemini · build 23/12 16:4x — `U-228` UX vòng 13 (No Thanks thẻ Continue + TNT chưa nổ, MERGED=5)

Commit: `f5327223` (PREP 169, gộp ở `cbb71f8a`) + `87e3305a` (sửa vị trí lượt này) · Ảnh: `unity/mac-shots/u228-13/` (5 ảnh JPG)

## 1. Đổi gì (chỉ `Overlays.cs` thẻ thua; `tools/bench/tntleft.cs` mới, chỉ đọc, ngoài Assets)
- **Continue khi thiếu xu, không quảng cáo, chỉ có gói cứu bán được** (nhánh `else` của `refreshRescueSlot` trong `Overlays.Lose`): trước đây ô cứu trống 24 pt, chỉ thoát được bằng X đỏ nhỏ. Giờ có nút chữ **"No Thanks"** (nền trong suốt, 15 pt, `#425474`, 200×40) làm đúng việc của X → bước 2 "So Close!" + Try Again.
- Lượt này sửa thêm (`87e3305a`): bản PREP đặt nút ở đỉnh ô, đè lên dòng "Add +3 TNT for this level!" (hộp chữ chồng ~16 px, vùng bấm che cả dòng phụ, đọc như một câu liền: ảnh `01-…before-fix`). Giờ ô cao 64 pt, nút ở y −22 dưới dòng phụ.
- Nhánh này **không ra trong Editor Sandbox từ L5 trở đi** (quảng cáo giả luôn có → hiện "Free +3 TNT"). Ngoài đời: bản có store thật mà không có / chưa tải được quảng cáo. Gói cứu chỉ có khi đã mở Ball (`OfferTiming.Rescue`). Bản phát hành hiện tại (không có gói bán được) vẫn sang thẳng bước 2 như `2d0cbfbe`.
- **TNT chưa nổ (uxtour `09-exploding`, L14):** không phải lỗi. Đo từng frame: L14 20 TNT, Boom từ 0.51 s, quả cuối 1.57 s (loạt ~1.06 s), sau loạt `unfired 0`. L20 có Ball đập khối có TNT trước BLAST: 8/8 nổ, `unfired 0`. Không sửa game.

## 2. Claude đã kiểm trong Unity
- Compile: 0 lỗi, 0 cảnh báo trong `Assets/Scripts/` (chỉ có UAL0010/13 cũ ở `Assets/Editor/`).
- Giả lập đúng tình huống (L12, 0 xu, Ball mở, `Store.asRelease = true` + `MockIAP` có giá, quảng cáo không có):
  - 1320×2868: `No Thanks` không chồng dòng phụ (cách 6.7 px), không chồng gói (cách 94 px), nằm trong thẻ (cách đáy 60 px) → `02-L12-nothanks-1320.jpg`.
  - 1080×1920: cách dòng phụ 4.5 px, thẻ cách gói 27 px, cách đáy thẻ 41 px → `04-L12-nothanks-1080.jpg`.
  - Bấm No Thanks → "So Close!", Try Again + Back to Home, X ẩn → `03-…step2-1320.jpg`.
  - 900 xu: nút Play On 900 như cũ, không có No Thanks → `05-L12-900coins-playon-1080.jpg`.
- Đã trả `asRelease = false`, `Services` về Stub, save thật về đúng byte (`1475 bytes`, `sess 216`). Đã thoát Play, Console sạch.
- Bench iap không chạy lại (không đụng `Store`). Không chơi lại L1–5 (không đụng gameplay/JSON).
- Ghi chú: khi chụp ảnh qua MCP, Console có lỗi Editor "PlayerLoop internal function has been called recursively" làm Error Pause bật. Là lỗi phía Editor/công cụ chụp, không phải code game; đã xoá Console.

## 3. Gemini cần test
1. Compile sạch + Console 0 lỗi / 0 warning trong `Assets/Scripts/`.
2. Dựng lại tình huống ở mục 2 (execute_code: save `level = 11`, `coins = 0`, `bseen/bst wreck = 1`; `CityBlast.Services.IAP = new CityBlast.MockIAP(); CityBlast.Store.asRelease = true;` rồi `PlayLevel(11, true, true)`; ở Plan gán `pct = 0.78f`, `rescued = false`, gọi `Lose(null)`). Nhìn "No Thanks" ở 1320×2868 và 1080×1920: không chồng chữ, không chồng gói, dễ đọc là lựa chọn bỏ cuộc; bấm → bước 2. Xong trả `asRelease = false` và save.
3. Nếu muốn: chạy `unity/tools/bench/tntleft.cs` trong lúc nổ và sau khi nổ L14 (đặt hết 20 TNT, BLAST): sau loạt phải là `left after volley 0 OK`.
4. Không cần chạy lại L1–5.
