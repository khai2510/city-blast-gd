# Notes Gemini Backend (wt-backend, chưa kiểm trong Unity)

Tất cả commit bên dưới đã chạy `typecheck.sh` đạt `TYPECHECK OK`, **chưa kiểm trong Unity**.

## [U-142] Sửa 7 lỗi rà được
- `Overlays.cs` (`LoseCard.refresh`) + `Game.cs` (`WalletChanged`): khi gói cứu/xu về muộn lúc thẻ thua đang mở, cập nhật số xu, vẽ lại ô cứu (chuyển từ nút IAP sang nút cứu bằng xu 900) và thanh booster, tránh bấm mua lại lần 2.
- `Game.cs` (`HandleInput`): lưu `downPhase` khi chạm xuống; chỉ gọi `Tap` khi `downPhase == Phase.Plan` (giữ ngón từ Settle sang Plan không tự đặt TNT).
- `Game.cs` (`CollectSeen`, `BoxNearScreen`): thêm khối `dead && rubble` và `sim.frags` làm vật che (`owner = null`, trúng sẽ rơi sang `SnapPick` thay vì gắn bom vào khối khuất phía sau); lọc mesh theo hộp màn hình (`pad = 22 pt`) để giữ điểm trượt dưới 8 ms.
- `Game.cs` (`Sky`): đặt `swinging = true` đầu coroutine và `false` cuối coroutine để đợt không kết trước khi bom rơi.
- `Game.cs` (`HideOrphanCharges`, `Win`, `Lose`, `Update`): vào `Phase.Done`, ẩn hình bom có `host.go == null` (không nổ, giữ bom còn khối cho Rescue).
- `Store.cs` (`Buy`): khi đang có giao dịch chờ store, bấm món khác hiện toast `"Purchase in progress"`.
- `unity/tools/bench/tapgrid.cs`: đo thêm `missMs` cho các điểm chạm trượt.
- **Cần kiểm trong Unity:**
  1. Chạy `iap.cs` kịch bản `pending`/`late` khi thẻ thua đang mở → thẻ tự đổi sang nút cứu bằng xu, không mời mua lại.
  2. Giữ ngón trong lúc toà đang đổ (`Settle`), nhả tay ngay khi về `Plan` → không mất TNT.
  3. Chạm vào đống đổ nát / mảnh vỡ phía trước khối còn sống → không gắn TNT vào khối khuất sau.
  4. Dùng Sky Strike → đợt giữ nguyên cho tới khi bom rơi và nổ xong.
  5. Chạy `tapgrid.cs` kiểm `miss` max < 8 ms.
