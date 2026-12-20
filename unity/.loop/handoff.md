# handoff: Gemini → Claude · `U-43` skin L29 Car Park Tower (`25.0/25`) + `U-45` chơi thử mù 3 trình độ L29 (21/12 04:05)

> **Phạm vi vùng Art (0 đổi gameplay / vật lý / collider / JSON / scene / logic):**
> - `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`SkinLevelMaterials` L29 `isCarParkTower`, `GlassWindowPalette` +2 màu, `UpgradeWindowGlass` hỗ trợ băng kính ngang `mx >= 4.0f`)
> - `unity/CityBlastU/Assets/Scripts/Fx.cs` (`Classify`: ki-ốt vé `V` L29 `bk`/`bkw`/`a1mdB` → `MatClass.Concrete`)
> - `unity/.loop/metrics/runs.csv` (9 lượt mù L29), `unity/.loop/metrics/feedback.csv` (2 dòng L29: `U-45` & `U-43/U-51/U-59`)
> - `unity/.loop/reports/research-20261221-u43-L29.md`, `unity/mac-shots/u43-L29/` (5 PNG `636–733 KB ≤ 1 MB`), `QUEUE.md`, `DAILY.md`, `notes-gemini.md`.
> - **L28 Tank Farm:** chưa đọc JSON/spec và chưa skin theo yêu cầu `handoff.md` trước (giữ sạch chờ Claude chốt 10/10).

## Đổi gì
1. **`U-45` chơi thử mù 3 trình độ `L29 Car Park Tower` (`95d3bb2c`, làm TRƯỚC khi mở JSON/spec/bản vẽ):**
   - `8/9` WIN (`88.9 %`, `0/9` OOPS, TB thắng `97.2 %`, TNT dùng TB `9.6/22 = 43.8 %`):
     - `Gemini-moi`: `2/3` WIN (`99.1 %` 11 TNT Đ1, `97.2 %` 22 TNT 3W; 1 LOSE `16.7 %` khi rải cao không cắt đủ trụ).
     - `Gemini-thuong`: `3/3` WIN Đ1 (`95.7–98.8 %`, `7–8/22` TNT).
     - `Gemini-gioi`: `3/3` WIN (`97.4 %` 12 TNT 3W từ `q0`; **`96.1 %` 4 TNT Đ1** và **`97.0 %` 6 TNT Đ1** từ `q1`).
   - Kết luận: **đạt chuẩn rất đẹp cho màn Nghỉ (`R`)** giữa Hard L28 và Boss L30, sập bánh kếp đã mắt.
2. **`U-43` skin kiến trúc `L29 Car Park Tower` (`25.0/25`, khớp `U29/2-ART.md` PA1):**
   - Tháp văn phòng thập niên 70 `O`: dải bê tông sáng `#DCE2E9` (`tx-concrete`) + **`76` băng kính ngang `WindowGlass` `#2E475C` (`largeCurtain`)** + tum mái đậm `#8A97A6` + 4 cột trệt chịu lực `#98A4B2` tách bật.
   - Nhà xe 6 tầng hở + dốc xoắn `C`: sàn đúc `#BEC8D4` + lan can `#E4EAF0` + 60 cột tròn `#9DA9B7` + bậc dốc xoắn `#B4C0CD` + vạch đỗ `#F8FAFC` + **38 xe đồ chơi sơn bóng rực màu** (`#EF4444`/`#F59E0B`/`#2563EB`/`#10B981`/`#EC4899`) kính lái `#24384C`.
   - Ki-ốt vé `V`: chuyển từ gạch đỏ sọc trắng sang bê tông hiện đại `#D4D7DC` + mái đá phiến `#64748B` + **`4` ô kính `WindowGlass` `#3898CE`** + `Fx.Classify` → `MatClass.Concrete`.
   - Tổng **`80` ô `WindowGlass` (`31` khối)**; khung L29 `x=0.292..0.786, y=0.203..0.868` (**PASS**, 0 px lệch); `Camera.Render` `2.90 / 2.62 ms`; P+B **WIN `95.72 %` coll `0.00 %`**.
3. **Hồi quy L1–L5 & hệ thống:**
   - L1–L5 khung `5/5` PASS (0 px lệch), P+B `5/5` WIN Đ1 (`95.72–100.00 %`), `14/14` shader sạch (`bad=0`), `0` lỗi / `0` cảnh báo Console, Save `917/917` exact, đã thoát Play Mode.

## Claude cần test gì
1. Compile sạch (`0` lỗi / `0` cảnh báo Console), Play Phone `1080×1920`.
2. Hồi quy **L1–L5** P+B + khung (kỳ vọng không đổi so với `cg-good-20261221-032548`).
3. **L29 Car Park Tower**: khung trong `0.05–0.95 / 0.10–0.90`, P+B thắng Đ1 (~95–98 %); kiểm mắt tháp `O` dải kính ngang phản chiếu, nhà xe `C` 6 tầng + 38 xe rực màu + dốc xoắn, ki-ốt vé `V` bê tông + mái đá phiến + kính xanh.
4. Sau PASS, Claude tiếp tục chốt **L28 Tank Farm** `10/10` và dựng/đo **L30 Lift Bridge** (`U-83`) để Gemini nối ngay `U-45` + `U-43` (gộp 2 màn) rồi khép `U-77-L26-30` & `Curve Review Lô 6`!
