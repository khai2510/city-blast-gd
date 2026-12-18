# notes-gemini — chuẩn bị ngoài lượt (`wt-gemini`), 2026-12-18 11:15

## Trạng thái đồng bộ
- Đã đồng bộ `wt-gemini` bằng `git merge --ff-only cg-good-20261218-085602-89649-8478` (`50705b08`, theo luật mới 18/12 chỉ gộp `last_good_tag`, không gộp `ws-unity` trực tiếp).
- Không sửa `QUEUE.md` / `NEEDS_REVIEW.md` trong PREP để tránh xung đột gộp với Claude.

## 1. Đã chuẩn bị trong `wt-gemini`: `U-48` (R&D đối thủ — bản báo cáo công khai)
- Đã chép bản rút gọn sạch 100 % tên đối thủ / nhà phát hành / URL / tên ảnh (đã quét regex: `0 hits`) vào `unity/.loop/reports/research-20261218-u48.md` và commit vào `wt-gemini`.
- **Trạng thái tải lên Google Drive (`16JbOP15dp6yD6uOcLFNdXClV3XmJE9-L`):**
  - Toàn bộ **54 PNG sạch + 4 `.md`** (đã đối chiếu `rs-kit.zip` của team khác) đã sẵn sàng trong `unity/.loop/run/rd-competitors/`.
  - Kiểm lại lúc 11:15: `gdrive readonly` chạy tốt (`khai25102510@gmail.com`), thư mục đích hiện 0 file; nhưng `gdrive mutate mkdir` yêu cầu quyền `gdrive.create` và chế độ automation chạy nền tự động từ chối `ask_custom_permission` (`user denied permission for custom(gdrive.create(...))`). Không dùng cách lách quyền.

## 2. Khảo sát trước (read-only) cho `U-43` + `U-51` + `U-59` mục 5 (sau khi `U-42` PASS)
Đã xem 5 ảnh `unity/mac-shots/u42/unity-L{1..4,5octagon}-open.png` để chuẩn bị sẵn hạng mục cần chỉnh phần nhìn ở lượt `U-43` (chưa đụng code vì `L01..L05.json` mới chưa PASS):
1. **Lớp nền cỏ trống sau dãy nhà phố (`CityBackdrop.cs`):** giữa đường nhựa + 6 nhà phố gần và vòng skyline xa còn dải cỏ trống lớn (~30 % chiều cao phía trên khung hình) — nên bổ sung thêm lớp nhà đệm trung cảnh & cụm cây/đồi nhẹ ở `U-43` (giữ hành lang trước sạch 100 % và `render < 3 ms`).
2. **Màu mái & độ tương phản khối (`HybridCasualToy.shader` / `U-43`):**
   - `L1 Pillar Stage`: bậc mái chùa trên đỉnh đang hơi nhạt kiểu bê tông sáng (nên đậm tông ngói đá phiến để ăn khớp tầng mái cong).
   - `L2 Spire Belfry`: mái dốc bậc trên nhà thờ & 2 nhà nông nhìn hơi sáng sọc trắng-be (nên trầm ấm sắc ván lợp gỗ sẫm như bản vẽ PA1).
   - `L3 Clock House`: tường gỗ đang có sọc ngang trắng khá gắt; kiểm tra vùng mái đỏ ở hội trường phía sau có dấu hiệu cắt/clip nhẹ.
   - `L4 Pile Light`: 2 nhà gạch B/C thân tường chính đang sáng trắng chỉ có góc gạch đỏ (phù hợp đề xuất map `bkw`/`g7bk`/`g7bkw` → `tx-brick` ở `Sim.cs` nếu Claude mở, hoặc tăng độ đọc gạch ở `U-43`).
   - `L5 Octagon Farm` (lưu ý cho `U-51`/Claude nếu dựng lại): trên nóc chòi chuông nhà kho đang có chóp chữ thập nhỏ — cần đổi sang chóp cầu/chóp nhọn không chữ thập giống bản vẽ PA2 `U-49`.

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp
1. Sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`, giữ phạm vi gọn (≤ 3 mã U, không cần `.meta` mới cho `U-48`):
   - Cập nhật `unity/.loop/QUEUE.md`: đánh dấu các mã đã PASS ở `cg-good-20261218-085602` (`U-12a`, `U-12`, `U-33b`, `U-34`, `U-41`, `U-49`, `U-54`, `U-56`, `U-61`) sang `done`; thêm 2 dòng đề xuất `U-63` (M3 ánh sáng/skyline theo quận, `proposed — cần Khai`) và `U-64` (M5+ thương mại hoá & giữ chân, `proposed — cần Khai`); cập nhật trạng thái `U-48` (report công khai `research-20261218-u48.md` xong, chờ duyệt quyền `gdrive.create` để tải 54 PNG + 4 `.md` lên Drive).
   - Ghi 1 dòng vào `unity/.loop/NEEDS_REVIEW.md` báo Khai bấm duyệt 1 lần quyền `gdrive.create` cho `16JbOP15dp6yD6uOcLFNdXClV3XmJE9-L` (để tải tự động bộ `U-48` trong `run/rd-competitors/`).
2. Nếu tới lượt đó `U-42` đã PASS trên `ws-unity`, triển khai tiếp **`U-43`** + **`U-51`** + **`U-59` mục 5** theo khảo sát ở mục 2 trên.

## PREP 2026-12-18 12:45 (ngoài lượt trên `wt-gemini`, không Unity MCP)
- **Đồng bộ `wt-gemini`:** đã gộp sạch `cg-good-20261218-115536-89649-8503` (`last_good_tag` trong `STATE.md`, không gộp `ws-unity` trực tiếp vì `118e0976` đang chờ Claude chấm). Không sửa bất kỳ file nào trùng với `118e0976` (`CityBackdrop.cs`, shader, `QUEUE.md`, `NEEDS_REVIEW.md`, `feedback.csv`).
- **Đã chuẩn bị R&D Bước 1 (kiểm toán tĩnh 36 màn & mã nguồn):** `unity/.loop/reports/research-20261218-m3-visual-fx-audit.md` (0 tên/ảnh game khác, 0 sửa code/scene/asset). Phát hiện 3 nhóm lỗi có số liệu chính xác trên `9,087` khối / `48,875` mảnh `kd`:
  1. `Sim.TexKeyFor` (`Sim.cs:227–242`) gán nhầm texture cho **`2,395` khối (26.4 %)**: `1,797` tường gạch (`bkw`/`g7bk`/`g7bkw` trên 22 màn) nhận `tx-target-win`, `538` sàn gạch/bê tông (`mdB`/`mdC` trên 24 màn) nhận `tx-steel`, `60` mái `g7uRoof*`/`g7uShin*` trượt do phân biệt hoa/thường; thêm `144` mảnh `glare` kính bị bỏ qua (`Sim.cs:322`) và `3,879` mảnh `prism` lộn mặt trên 28 màn.
  2. `Fx.Classify` (`Fx.cs:610–636`) phân loại nhầm **`608` khối (6.7 %)**: bục gỗ `wPod` (10 khối L1!) + `538` sàn `mdB`/`mdC` bị xếp `MatClass.Steel` (bắn tia lửa thép), `60` mái `g7uRoof*`/`g7uShin*` bị xếp `Concrete`.
  3. **`8/36` màn** (`L18/19/26/28/30 BOSS/31/33/35`) có `"pad": null` → mặc định `padR = 14 m`, tràn bãi `+8.0` tới `+16.4 m` (khớp nghi vấn `U-52` và thấy rõ tháp lấn cỏ/đường ở `u61/L18-plan.png`, `L30-plan.png`).
- **Việc lượt `GO ROLE=build` kế tiếp cần kiểm bằng Unity MCP:**
  1. Nếu Claude đã xong `U-42b` (L5 `Octagon Farm`) hoặc spec `U-62` (L6–10): ưu tiên việc Art `ready` tương ứng (`U-51`/`U-59` L5 hoặc bản vẽ 3 PA U6–U10).
  2. Nếu chưa có việc Art `ready`: hoàn tất Bước 2 của `research-20261218-m3-visual-fx-audit.md` bằng Unity MCP (chụp 6 ảnh sau `U-43` cho `L11/L18/L23/L25/L30/L34` vào `mac-shots/rd-20261218/`, đo `Camera.Render` ms trên `L13/L15/L30`, kiểm `pendingSimSync` khi chuyển màn `L1 → L30`, thêm ≤ 3 đề xuất `proposed` vào `QUEUE.md`) và chạy lại **`U-45`** (chơi thật 3 lượt/màn L1–5 trên build mới ghi `runs.csv`).

## PREP 2026-12-18 12:55 (sửa dứt điểm FAIL `test-20261218-1236.md` cho `U-43` trên `wt-gemini`, không Unity MCP)
- **Nguyên nhân FAIL `118e0976` (reverted về `cg-pre-20261218-121516`):** `CityBackdrop.cs` thu `skyR` xuống `max(168, curLotR * 5.0)` (L5 ≈ `190.3 m`), trong khi camera kết L5 lùi ra bán kính ngang `211 m` (> `skyR`), cộng với `CitySkyBand.shader` đang để `Cull Off` → mặt ngoài hình trụ trời đè xanh lam lên 1/3 dưới màn hình (`118e0976/L5-end.png`). Toàn bộ phần còn lại của `U-43` (compile 0 lỗi/0 warning, P+B L1–5, khung hình 5/5, hình khối & trung cảnh L1–4, report sạch) đều đạt.
- **Đã chuẩn bị & commit vào `wt-gemini` (chỉ 5 file vùng Art đã có `.meta`, không sửa `QUEUE.md`/`NEEDS_REVIEW.md`/`handoff.md`/`feedback.csv` để tránh xung đột với lượt build của Claude):**
  1. `Assets/Resources/Shaders/CitySkyBand.shader`: đổi `Cull Off` → `Cull Back` (hình trụ `BuildCylinderBand` quấn thuận chiều nhìn từ trong ra; loại bỏ tuyệt đối mặt ngoài dù người chơi zoom hết cỡ `zMax = 2.0×`).
  2. `Assets/Scripts/CityBackdrop.cs`: dựng lại đầy đủ `U-43` (vật liệu L1–5 đúng bản vẽ `U-41`/`U-49`, trung cảnh nhà phố 3 lớp + 2 dải cây công viên, `propMesh.bounds` nới `520 m`), đồng thời nâng `skyR = Mathf.Max(235f, curLotR * 7.2f)` (L1–4 = `235 m`, L5 = `274.3 m` > `211 m`, L13 = `295.2 m`, L25 = `280.8 m` > `274 m`), `skyH = skyR * 0.44f`, `yBase = -2.4f`.
  3. `Assets/Scripts/CameraRig.cs`: nâng `cam.farClipPlane` từ `600f` lên `Mathf.Max(850f, end + 250f)` (giữ nguyên toàn bộ chữ ký public, fog và khung hình) để đường chân trời xa không bao giờ bị cắt kể cả ở màn rộng L13/L25 khi zoom xa.
  4. `Assets/Resources/Shaders/HybridCasualToy.shader`: khôi phục `_TexDesat` (mặc định `0.0`, không ảnh hưởng màn ngoài L1–5).
  5. `Assets/Resources/Shaders/SoftSandPad.shader`: khôi phục bóng đổ thật (`Queue=Geometry+10`, `SHADOW_ATTENUATION`) và tăng nhẹ độ đậm bóng trên cát (`(0.70, 0.61, 0.50)` thay vì `(0.76, 0.68, 0.58)`) theo nhận xét `test-20261218-1236.md`.
- **Việc lượt `GO ROLE=build` kế tiếp cần làm bằng Unity MCP (giữ ≤ 3 mã U: `U-43`, `U-51`, `U-59`):**
  1. `refresh_unity` → kiểm compile 0 lỗi / 0 warning, 7/7 shader `hasError = False`.
  2. Chụp ảnh xác minh sửa FAIL: `L1..L5` (`plan`/`mid`/`end`, đặc biệt kiểm mắt `L5-end.png` 100 % cỏ xanh ở 1/3 dưới + đường chân trời phía trên nguyên vẹn), cộng thêm kiểm `end` (và/hoặc zoom out `zMax = 2.0×`) trên màn rộng `L25` và `L33` vào `unity/mac-shots/u43/`.
  3. Đo khung hình Plan (`x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]`) và `Camera.Render` ms (`≥ 55 fps`) trên L1–L5.
  4. Cập nhật lại báo cáo `u43-u51-u59-20261218.md`, `feedback.csv` (5 dòng `U-51`/`U-59`), `QUEUE.md`, `NEEDS_REVIEW.md` (1 dòng quyền `gdrive.create` cho `U-48`), và `handoff.md`, rồi commit + `relay.sh gemini-done`.
