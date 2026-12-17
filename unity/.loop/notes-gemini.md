# notes-gemini — chuẩn bị ngoài lượt (`wt-gemini`), 2026-12-17 14:35

## Trạng thái đồng bộ
- Đã gộp `ws-unity` vào `wt-gemini` (fast-forward `39c5392..4f0296d`, sạch, 0 xung đột).
- Không sửa code/asset trong lượt PREP này vì chưa có việc Gemini ở trạng thái `ready` và đã đủ 2/2 bản R&D trong ngày.

## Trạng thái hàng đợi Gemini (`QUEUE.md`)
- `U-11`: done (PASS `cg-good-20261217-114306-5207-20480`).
- `U-10`: done (`unity/.loop/reports/research-20261217-1215.md`).
- R&D ngày 2026-12-17: đã đủ 2/2 (`research-20261217-1215.md`, `research-20261217-1243.md`).
- Các việc Gemini đang `proposed` (chờ Khai duyệt mới chuyển `ready`, không làm trước theo `D-blast-NONEW` / `GEMINI.md`):
  - `U-12`: Camera & sương mù động L1–5 (`CameraRig.cs`).
  - `U-15` *(trùng ID với mục rương chơi lại của Claude — cần Khai/Lead đổi số khi duyệt)*: Sửa cold-start Home (`SafeColumnFitter`), chồng lấn Map/HUD, `MissingReferenceException` tween, rò hạt `confetti`/`fireworks`, z-order `UI.Toast`.
  - `U-16`: Đồng bộ Pause modal (icon + nút `X`) & dấu hiệu màn Hard theo `STYLE-GUIDE.md`.

## Phương án kỹ thuật chuẩn bị sẵn (chỉ chạy khi Khai duyệt sang `ready`)
1. **`U-12` (`CameraRig.cs`)**:
   - Line 215 (`LateUpdate`): đồng nhất công thức `dist = Mathf.Max(D * 0.66f, DE * 0.78f)` khớp `Frame()` (line 70) để không bị đẩy xa +25–28% ở L2–L5.
   - Line 260–263 (`Apply`): cập nhật `RenderSettings.fogStartDistance` / `fogEndDistance` động theo `D` (ví dụ `near = D + 60f`, `far = D + 225f`, không phủ mờ công trình 30–57% ở L2–L5, giữ chiều sâu thành phố nền).
   - Giữ nguyên toàn bộ chữ ký hàm public (`Setup`, `Frame`, `Drag*`, `Pinch*`, `Wheel`, `Boom`, `SmallBoom`, `Timber`, `ResetFraming`) theo `LOOP-CG §2b`; bổ sung giữ TIMBER yaw `+0.12 rad` tới hết `collapseMode` (rồi trả về trong `0.6 s`), đẩy `0.97×` khi countdown và dolly nhẹ theo khối sập nếu không cần thêm tham số từ gameplay.
2. **`U-15` (Gemini, `UIKit.cs` + phần nhìn `Screens.cs`/`Hud.cs`/`Overlays.cs`)**:
   - `UIKit.cs:462-501` (`SafeColumnFitter`): lưu thêm `float lastParentW` và gọi lại `ApplyNow()` khi `Mathf.Abs(parent.rect.width - lastParentW) > 0.5f` + `OnRectTransformDimensionsChange()` → xoá triệt để lỗi Home cold-start bị bóp còn `213 px` (`44.4%`).
   - `UIKit.cs:374` (`UI.Bump`): thêm `if (t == null) return;` trong callback tween; kiểm tương tự 4 tween trong `Hud.cs`.
   - `UIKit.cs:384-399` (`UI.Toast`): gắn `Canvas` (`overrideSorting = true`, `sortingOrder = 20`) trên `toastBg` để không bao giờ bị Map/Shop/modal mới che.
   - `Hud.cs`: huỷ sạch container `confetti`/`fireworks` trong `Teardown()`; dời `tip` xuống dưới `targetTag` (hết chồng `38.3 px`); thu `dock` khi `blast` ẩn ở L1.
   - `Screens.cs`: đẩy `roadPts[0].y` từ `0.22` → `~0.255` (hết chồng `166×67 px` lên nút `LEVEL N` CTA).

## Lưu ý cho lượt Gemini tiếp theo trong Unity
- `DAILY.md` ghi nhận `mcp-down` liên tiếp từ 14:22 (`CityBlastU` mất phiên MCP, chỉ còn `My project`). Đầu lượt `GO`, bắt buộc kiểm `mcpforunity://instances` thấy đúng `CityBlastU` rồi `read_console`; nếu vẫn mất kết nối thì ghi 1 dòng `skip mcp-down` trong `DAILY.md` và dừng theo `GEMINI.md`.
- Lượt `GO ROLE=build` tới: nếu `MERGED>0` chỉ có file `notes-gemini.md` này (không có code/asset), không cần commit code; kiểm `QUEUE.md` xem Khai đã duyệt `U-12`/`U-15`/`U-16` chưa, nếu chưa (và còn trong ngày 2026-12-17) thì ghi 1 dòng `idle` trong `DAILY.md` rồi `relay.sh gemini-done`.
