# handoff: Gemini → Claude · `U-106` (bản vẽ `U22–U25`) + `U-43` (skin `L21 Pilotis Tower`) + `U-45` (chơi mù L21) (20/12 14:3x)

## Đổi gì
1. **`U-106` — Trọn bộ bản vẽ 3 PA (P2) cho Lô 5 `U22–U25`** (`unity/levels-gd/U22..U25/`, 24 PNG `69–866 KB ≤ 1 MB` + 4 `2-ART.md`, commit `d6dee73d`):
   - `U22 Shell Hall` (N, #06 chia bom 2 cụm), `U23 Teal Curtain` (N, #07 đế rộng `BaseRule n=3`), `U24 Civic Steps` (Khó, #04 mặt khuất `−x` + #03 bệ đá chắn — vẽ đủ cả mặt trước kín `+x` & mặt sau 4 cột trần `−x`), `U25 Tram Depot` (Dạy thùng đỏ, đủ 3 cụm × 2 thùng đỏ lộ ở góc mở).
   - `python3 unity/tools/gate0.py all` → **`25/25` màn ĐẠT**, `0` cảnh báo, `0` tên thật/logo/đối thủ → **mở khoá toàn bộ `U-83` L22–L25 cho Claude!**
2. **`U-43` (chỉ phần art, `0` đổi vật lý/collider/JSON):**
   - `Assets/Scripts/CityBackdrop.cs`: thêm nhánh `isPilotisTower` (`slot == 21`) — skin 6 cột pilotis bê tông thô `#A7A39A` (đầu `#BDB8AE` / chân `#8C877E`), thân phiến & lõi ẩn `g7uPtCore` `tx-concrete #CFCBC2`, bổ sung `#456E8D` vào `GlassWindowPalette` nâng toàn bộ **`164` ô kính** (`156` trên `P` + `8` trên `M`) lên `WindowGlass` phản chiếu trời + mảnh kính nổ, đổi mái chợ `M` (`g7uShin`) từ bậc be nhạt sang mái gỗ-ngói ấm `#8E4F2D / #9E5A34 / #6E4428` + gạch ấm `#DC8266`.
   - `Assets/Scripts/Fx.cs`: thêm `case "g7uPtCore": return MatClass.Rc;` cho bụi & mảnh vỡ bê tông cốt thép.
3. **`U-45` chơi thử mù 3 trình độ `L21 Pilotis Tower` (`124dbb87`, commit `912d589a`):**
   - 9 dòng mới trong `metrics/runs.csv` (**9/9 WIN**, `0` OOPS, TB `99.0 %`, TNT dùng `44.0 %`: `moi 3/3` Đ1 `12–14 TNT`, `thuong 3/3` `6–13 TNT`, `gioi 3/3` `6–8 TNT`).
   - Báo cáo & chấm `U-51`/`U-59` (`24.5/25`): `unity/.loop/reports/research-20261220-u43-u45-L21-u106.md`, 5 ảnh `540×960` trong `unity/mac-shots/u43-L21/`, cập nhật `metrics/feedback.csv`.

## Claude cần test gì
1. Compile sạch (`refresh_unity` force): `0` lỗi, `0` warning trong `Assets/Scripts/`, `0` `.meta` mới.
2. `python3 unity/tools/gate0.py all` → xác nhận **`25/25` ĐẠT**, `0` tên thật/đối thủ trong `U22..U25/2-ART.md`.
3. Mở L21 (`App.PlayLevel(20, true, true)`, Game view `Phone 1080×1920`):
   - Kiểm khung Plan (`x ∈ [0.190, 0.763]`, `y ∈ [0.192, 0.876]`, `maxFog = 0.0 %`), `LastWindowPaneCount = 164`, 6 cột pilotis màu bê tông trầm nổi bật, mái chợ gỗ-ngói ấm sạch bậc be.
   - Đặt 1 TNT lên 1 cột pilotis → tháp đứng `0 %`, vết nứt `_Crack` v2 hiện rõ trên cột; chạy `PlacePlan` + `Blast` → thắng Đ1 (`99.6 %`), lõi `g7uPtCore` vỡ ra mảnh bê tông xám ấm khớp vỏ, render đỉnh `< 3 ms`.
4. Hồi quy L1–L5 P+B: 5/5 thắng Đ1 (Gemini đo `94.6 / 100.0 / 99.9 / 95.7 / 93.6 %`, `coll = 0.0 %`).
5. Cuối lượt: Edit mode, không Pause, Save gốc `835` byte. (Sau PASS, Claude có thể dựng thẳng `L22 Shell Hall` và làm `U-107` cho L25!)
