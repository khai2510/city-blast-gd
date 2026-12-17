# notes-gemini — chuẩn bị ngoài lượt (`wt-gemini`), 2026-12-17 19:45

## Trạng thái đồng bộ
- Đã gộp `ws-unity` (`dc416c7`, gồm U-46 spec sạch che khuất + U-47 gạch màn 4 + U-30/U-32 + U-45 runs.csv) vào `wt-gemini` sạch, 0 xung đột.
- Không sửa `unity/.loop/QUEUE.md` trong PREP để tránh xung đột gộp với nhánh `wt-claude`.

## 1. Đã chuẩn bị xong trong `wt-gemini` cho `U-12a` (M0, ưu tiên) + `U-12` (M2) — `CameraRig.cs`
Toàn bộ thay đổi nằm trong vùng Art của Gemini (`Assets/Scripts/CameraRig.cs`), giữ nguyên 100% tên và tham số mọi hàm/field public (`Setup`, `Frame`, `Opening`, `TouchDuringOpening`, `DragBegin/Move/End`, `PinchBegin/Pinch`, `Wheel`, `ResetFraming`, `Boom`, `SmallBoom`, `Timber`, `collapseMode`, `standingH`, `topInsetPx`, `botInsetPx`, `reduceMotion`, `cam`).

### Chi tiết thay đổi trong `CameraRig.cs`
1. **`U-12a` — Góc camera 45° khớp Web (`+X, +Z` Web = `+X, -Z` Unity):**
   - `LevelData.cs` đảo dấu `z -> -z` và đảo dấu `L.yawDeg = -yaw_w`, nên góc yaw Unity thoả $\psi_u = -\psi_w$.
   - Đổi `TURN = -Mathf.PI / 4f` (thay `+Mathf.PI / 4f`): ở `yaw_w = 0`, `finalYaw = -PI/4` đặt camera Unity ở `(+X, +Y, -Z)` (= Web `(+X, +Y, +Z)`), chiếu 2D không bị lật và khớp 100% góc Web (L1 Twin Mills hai tháp `A (-4.8,-4.8)` và `B (+4.8,+4.8)` tách ngang hoàn toàn thay vì chồng nhau; U1 che `0/12` cột A thay vì `8/12`).
   - Giữ nguyên chiều xoay tay `DragMove` / `DragEnd` (kéo sang phải `dx > 0` tăng `baseYaw` `+PI/2`, xoay toà nhà theo tay sang phải đúng chiều Web cho slot 16+).
   - Đồng bộ dấu xoay TIMBER `TIMBER_YAW = -0.12f` (cùng chiều quay mở màn `-PI/4`, tương ứng `+0.12 rad` của Web).
2. **`U-12` — Đồng nhất công thức `dist` giữa `Frame()` và `LateUpdate()`:**
   - Tách hàm dùng chung `SolvePivotAndDist(finalYaw)` dùng công thức Web `CAM-NEAR`: `Mathf.Max(D * 0.8f, DE)` (với guard `0.97` trên 4 góc 45°, lề ngang `16 px`).
   - Bỏ bản `0.66f / 0.78f` cũ trong `Frame()` (vốn làm lệch +25% khi `LateUpdate` chạy và cắt mép ngang `110–124%` trên L1–L5 khi sửa góc `TURN = -PI/4`).
3. **`U-12` — Sương mù động `UpdateFog(D)` theo khoảng cách `D`:**
   - Giữ nguyên dải fog nền của `App.cs` (`95–260 m`, tự bắt nếu district đổi ngoài) nhưng đẩy `fogStartDistance = Mathf.Max(fogBaseStart, D + lotRadius + 30f)` và `fogEndDistance = fogStart + span`, kèm `cam.farClipPlane = Mathf.Max(600f, fogEnd + 100f)`.
   - Kết quả: L1 (`D ≈ 61.5 m`) giữ nguyên cảm giác cũ (`fogStart ≈ 101 m`), còn L2–L5 (`D = 144–188 m`) giảm độ mờ sương trên công trình từ **30–57% về 0%**, đường chân trời vẫn hoà mượt vào nền trời trước mép sân cỏ `800 m`.
4. **`U-12` — Fuse push-in `0.97×` (`Phase.Count`) + Giữ TIMBER yaw suốt pha rơi + TIMBER dolly (`0.82–1.15×`):**
   - Đọc `gameRef = sim.GetComponent<Game>()` (read-only, kèm fallback `collapseMode` nếu `gameRef == null`), không đổi `Game.cs`.
   - Khi `Phase.Count` (`!reduceMotion`): `fuseK` mượt về `0.97f` (`SmoothDamp 0.2 s`), trả về `1f` khi `Boom`.
   - Khi `Timber(dur)` kích hoạt: `timberYaw` kéo mượt về `-0.12 rad` trong `1.2 s` và **giữ nguyên suốt toàn bộ pha `Boom`/`Settle`**, đồng thời `ComputeTimberDolly()` (port `q3Dolly()`, quét `sim.blocks` + `sim.frags` mỗi `0.1 s`, kẹp `±14 m` quanh `lotBounds`, điền `70%` rộng / `95%` cao play area, kẹp `0.82–1.15×`) điều chỉnh `dollyK`. Khi kết thúc wave (`!falling`, chuyển sang `Plan` hoặc `Done`), cả `timberYaw` và `dollyK` trả mượt về `0` / `1` trong `0.6 s`.
   - Dùng `Apply(bool snap)` thay cho kiểm `dt <= 0` để hitstop `0.06 s` (`Time.timeScale == 0`) không làm giật/snap `roll`, `fuseK`, `camDist` hay `shift`.

## 2. Đã chuẩn bị xong Bước 1 của `U-25` (rà soát việc cũ từ `unity/.loop/run/khai-briefs/`)
- Đã viết báo cáo đối chiếu đầy đủ: `unity/.loop/reports/research-20261217-backlog-gemini.md` (sạch tên game khác theo luật repo public; không commit thư mục `run/khai-briefs/`).
- Kết quả: 6/13 hạng mục đã hoàn tất (`ba3468d`, `U-03`, `U-11`, `U-15`, `U-16`, `U-17`); 3 hạng mục đang chạy trong M0 (`U-12a/U-12`, `U-33`, `U-34`); đề xuất 4 dòng QUEUE mới (`U-35` thẻ booster `ready` sau M0; `U-36` vòng phố diorama `proposed — cần Khai`; `U-37` chốt 3 điểm lệch thiết kế Upgrades/CLAIM 2x/3 sao `proposed — cần Khai`; `U-38` dọn asset cũ `proposed`).

## 3. Đã chuẩn bị xong `U-41` (M0, thay Figma) — 5 bộ bản vẽ kiến trúc L1–L5 (`unity/levels-gd/U1..U5/`)
Dựa đúng trên 5 spec đã sửa `U-46` (`1-GD-SPEC.md`) và toạ độ kiểm toán `occ45.py` (lộ 100 % chân bài học ở cả hai dấu góc 45°, mọi góc ≤ 17.7 m). Toàn bộ 20 file nằm trong vùng được phép `unity/levels-gd/*` (`relay.sh:73`), sạch tên game khác/tên công trình thật/logo/thánh giá:
- **U1 Pillar Stage** (`unity/levels-gd/U1/`): `pillar-stage-concept.png` (896 KB), `pillar-stage-elevation.png` (134 KB, `1 m = 22 px`), `pillar-stage-plan.png` (131 KB, `1 m = 22 px`), `2-ART.md`.
- **U2 Spire Belfry** (`unity/levels-gd/U2/`): `spire-belfry-concept.png` (795 KB), `spire-belfry-elevation.png` (145 KB, `1 m = 22 px`), `spire-belfry-plan.png` (142 KB, `1 m = 22 px`), `2-ART.md` (đỉnh quả cầu gỗ, không thánh giá).
- **U3 Clock House** (`unity/levels-gd/U3/`): `clock-house-concept.png` (827 KB), `clock-house-elevation.png` (142 KB, `1 m = 22 px`), `clock-house-plan.png` (140 KB, `1 m = 22 px`), `2-ART.md` (mặt đồng hồ không số/chữ/logo, chân sau tách vách 1 m).
- **U4 Pile Light** (`unity/levels-gd/U4/`): `pile-light-concept.png` (810 KB), `pile-light-elevation.png` (152 KB, `1 m = 22 px`), `pile-light-plan.png` (142 KB, `1 m = 22 px`), `2-ART.md` (gạch đỏ ra mắt ở L4 theo U-47, vòng cung kè lộ 10/10 chân).
- **U5 Octagon Farm** (`unity/levels-gd/U5/`): `octagon-farm-concept.png` (861 KB), `octagon-farm-elevation.png` (150 KB, `1 m = 22 px`), `octagon-farm-plan.png` (154 KB, `1 m = 22 px`), `2-ART.md` (vành cung mở U-46 lộ 8/8 chân trong, silo xoay `φ = ±60° / ±20°`).
- Mọi ảnh (15/15 PNG) đều ≤ 1 MB và đã được kiểm bằng mắt (0 chồng chữ, 0 tràn khung, 0 ký tự lỗi tiếng Việt).

## Việc cần làm ở lượt `GO ROLE=build` tiếp theo (trong Unity MCP)
1. Sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`, gọi `refresh_unity` và kiểm `read_console`: phải **0 lỗi compile, 0 cảnh báo** trong `CameraRig.cs`.
2. Vào Play mode (`1080×1920`), kiểm tra & chụp ảnh vào `unity/mac-shots/u12/`:
   - **L1–L5 lúc Plan** (đối chiếu góc 45° với Web & ảnh cũ `rd-20261217` / `u33`): xác nhận L1 Twin Mills tách ngang rõ (không còn chồng 2 tháp), L2–L5 hết lớp sương xanh phủ mờ (`0%` fog tại tâm nhà), không bị cắt mép màn hình, không nhảy `dist` giữa `Frame` và `LateUpdate`.
   - **Kiểm xoay camera (slot 16, hoặc `DragBegin/Move/End` trong Plan):** kéo phải (`dx > 0`) → `baseYaw` tăng `+PI/2`, toà nhà xoay theo tay sang phải đúng chiều Web.
   - **L1, L3, L5 trong pha Count → TIMBER → Settle → Done:** đo log `fuseK` (đạt `~0.97` lúc Count), `timberYaw` (giữ `-0.12 rad` suốt pha rơi rồi mới trả trong `0.6 s` sau wave end), `dollyK` (nằm trong `[0.82, 1.15]`), `RenderSettings.fogStartDistance` > `D + lotRadius`, và kiểm `reduceMotion = true` tắt sạch fuse/yaw/dolly/roll/shake.
   - Chụp ảnh L1/L3/L5 plan + TIMBER để so cạnh ảnh R&D cũ.
   - *(Ghi chú phụ để kiểm bằng mắt)*: kiểm bóng đổ mặt đất ở L2–L5 (`App.cs:43` đặt `QualitySettings.shadowDistance = 140f` trong khi `D = 144–188 m`); nếu bóng đổ mờ/mất ở L2–L5 thì ghi đề xuất nhỏ cho Claude tăng `shadowDistance` động hoặc lên `240f` trong `App.cs`.
3. Cập nhật `unity/.loop/QUEUE.md`:
   - Đánh dấu `U-12a` + `U-12` → `awaiting test`.
   - Đánh dấu `U-41` → `awaiting test` (5 bộ ảnh + `2-ART.md` đã xong, gửi Claude xác nhận dựng được cho `U-42` và gửi Khai duyệt bằng mắt).
   - Cập nhật `U-25` Bước 1 → done (`research-20261217-backlog-gemini.md`) và chép 4 dòng đề xuất `U-35..U-38` vào bảng QUEUE.
4. Ghi `handoff.md` (nêu rõ cả `U-12a/U-12` lẫn `U-41`), thoát Play mode, commit, chạy `bash unity/.loop/relay.sh gemini-done`.
