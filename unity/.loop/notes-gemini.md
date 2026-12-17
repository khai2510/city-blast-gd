# notes-gemini — chuẩn bị ngoài lượt (`wt-gemini`), 2026-12-17 21:28

## Trạng thái đồng bộ
- Đã gộp `ws-unity` (`fd8f734`, gồm `U-22` PASS `2dbfa8f`, `U-50` `gate0.py`, `U-52`/`U-57` `BotBench.cs`, `U-60`/`U-61`) vào `wt-gemini` (`5692da7`) sạch, 0 xung đột.
- Đã chạy kiểm chứng `python3 unity/tools/gate0.py U1 U2 U3 U4 U5` trên `wt-gemini`: **5/5 màn ĐẠT (exit 0)**!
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

## 4. Đã chuẩn bị xong `U-33b` (M0, `ready`) — Nâng cấp texture vật liệu & shader kiểu hybrid casual (đọc ngay ở 393 px)
Toàn bộ thay đổi nằm trong vùng Art của Gemini (`Assets/Resources/UI/tx-*.png` + `Assets/Resources/Shaders/HybridCasualToy.shader`), không đổi UI, không đụng `Sim.cs` (giữ nguyên mọi `.meta` `512×512 Repeat Trilinear`):
1. **9 texture 512×512 liền mạch (supersample 2× từ 1024×1024, đã kiểm từng ảnh bằng mắt):**
   - `tx-wood.png` (gỗ): 3 ván gỗ rộng (`~1.07 m/ván`, thay vì 5 sọc mảnh dễ nhiễu), tông mật ong ấm tươi (`#EAB165–#F0BC73`), vân lượn mượt, mép vát sáng + chốt gỗ nhỏ ở mối nối so le.
   - `tx-brick.png` (gạch): 5 hàng × 3 cột gạch đất nung mập vát tròn (thay vì 8×4 quá nhỏ ở 393 px), biến thiên sắc gạch ấm tươi (`#D1512F–#ED774E`), vữa kem cát `#ECDCC2` có bóng thả nhẹ dưới mỗi viên gạch.
   - `tx-concrete.png` (bê tông): tấm bê tông đúc sẵn 2×2 sáng sạch (`#F0EDE7`), bỏ chấm tròn thô giữa ô, thay bằng 4 lỗ định vị góc tinh tế + mép vát sáng.
   - `tx-target-win.png` (tường lớn `bkw`/`cpan`/`kwall`): 3 hàng ốp tường sáng gọn (`#F3F0EA`), không vẽ cửa sổ giả đè lên cửa sổ 3D của `U-32` và không chấm tròn giữa ô.
   - `tx-glass.png` (kính): lưới 3×3 ô kính xanh ngọc tươi (`#A6F4FF→#45BCE0`), khung nhôm bạc sáng, 2 vệt phản chiếu chéo 45° rõ nét + bóng hõm khung trong.
   - `tx-steel.png` (thép): tấm dầm thép xám gunmetal (`#74869A`, đúng STYLE-GUIDE P-1 không lẫn xanh bảo vệ) với 2 khoang dập chìm trên bản bụng và 6 đinh tán tròn cân đối trên 2 bản cánh (bỏ đinh tán quá khổ trên sàn mái).
   - `tx-stone.png` (mái đá) & `tx-pier.png` (trụ gia cố): khối đá vát cạnh 4×2 khít gọn; trụ đá có 2 đai sắt tán đinh tương phản cao.
   - `tx-dirt.png` (sân cát): cát vàng nắng tươi `#ECC886` có gợn sóng cát dịu & hạt sỏi nhỏ.
2. **Nâng cấp `Assets/Resources/Shaders/HybridCasualToy.shader`:**
   - **Thùng đỏ (`tank`, phát hiện chính xác theo `instCol=(1.000,0.739,0.724)`, đã kiểm toán 0 trùng lặp trên toàn bộ 36 màn × 43 tổ hợp vật liệu + 285 màu `kd`):** đổi từ màu hồng xám nhạt do `tintMix=0.34` thành thùng thép **đỏ rực `#F22E24`** có đai vàng kem ở giữa, 2 gân dập nổi, vành thép tối, nắp trên có nút châm dầu bạc + độ bóng kim loại `2.6×`.
   - **Nhà xanh bảo vệ (`keep`, phát hiện chính xác theo `instCol=(0.694,0.830,1.000)`, 0 trùng lặp trên 36 màn):** phân tách rõ theo tỷ lệ hình học đã kiểm 100% trên 36 màn — tường **xanh da trời sáng `#A8D9FF`** (`kwall`), mái/dải sàn **xanh lam đậm `#2E68E0`** (`kcap/kplate/kbase/kroof`), cửa sổ **vàng ấm sáng `#FFD966`** (`kwin`), viền Fresnel xanh khiên nhẹ (`STYLE-GUIDE §5`) và bóng AO tông xanh mát để nhà bảo vệ luôn xanh nổi bật.
   - **Chiếu sáng & tách khối hybrid casual:** cân bằng sáng 3 mặt (`top ~1.06`, mặt nắng `~0.99`, mặt nghiêng `~0.88`, bóng ấm `~0.58`) bằng wrap-Lambert nhẹ trên mặt đứng khối nhà (giữ nguyên độ sáng nền cỏ/cát không cháy sáng), tăng độ tươi màu nhẹ (`+9%`), và vát mép `innerChamfer` + `edgeCrease` giảm dần theo `fwidth` (chống răng cưa ở xa, ~8 ALU/pixel, giữ ≥ 55 fps).
   - *(Đề xuất nhỏ cho Claude ở QUEUE sau)*: trong `Sim.cs:TexKeyFor`, map thêm `bkw`/`g7bk`/`g7bkw` → `tx-brick` để các mặt tường gạch không phủ `kd` cũng hiện vân gạch đất nung trực tiếp.

## 5. Đã chuẩn bị xong `U-34` (M0, `ready`, ăn khớp `U-31`) + dọn cảnh báo `U-18` phần Art — `Fx.cs`, `CameraRig.cs`, `UIKit.cs`, 3 shader `Blast*.shader`
Toàn bộ thay đổi nằm trong vùng Art của Gemini (`Assets/Scripts/Fx.cs`, `CameraRig.cs`, `UIKit.cs`, `Assets/Resources/Shaders/BlastFireball.shader`, `BlastSmoke.shader`, `BlastShockwave.shader`), giữ nguyên 100 % chữ ký public của `Fx` và `CameraRig`, không đụng `Game.cs`/`Sim.cs`:
1. **3 shader VFX nhẹ tối ưu Built-in RP (không biến xanh neon trên cỏ, chịu sương mù, ~10–12 ALU/pixel):**
   - `CityBlast/BlastFireball` (`BlastFireball.shader`): đọc flipbook `2×2` (`256×256` procedural trong `Fx.Awake()`), ánh xạ nhiệt độ vật đen (lõi trắng nóng `#FFFDE0` → vàng mặt trời `#FFD438` → cam rực `#FF661A` → viền than đỏ `#7A1C0F`), pha alpha-blend tương phản cao cả trên nền trời sáng & cát nắng.
   - `CityBlast/BlastSmoke` (`BlastSmoke.shader`): đọc atlas `2×2` 4 dáng mây nhiều thùy (`256×256` procedural, `RG = normal`, `B = độ dày`, `A = biên mềm`), chiếu nắng theo hướng mặt trời thật `_WorldSpaceLightPos0` quy chiếu vào không gian camera (nóc sáng kem ấm, bụng bóng ấm nâu xám), giữ góc xoay `±26°` để mây không bao giờ lộn ngược ánh sáng.
   - `CityBlast/BlastShockwave` (`BlastShockwave.shader`): sóng áp suất cầu + sóng mặt đất có mép trước sáng rực & vệt khí mờ phía sau (không dùng additive làm ám xanh cỏ).
2. **Hiệu ứng nổ & vật liệu chân thực theo nhịp `U-31` (`Fx.cs`):**
   - **Đọc vật liệu & khối lượng tự động từ `Sim` (chỉ đọc, không sửa `Sim.cs`/`Game.cs`)**: `Blast` quét `sim.blocks` trong bán kính `0.85 R` (đúng công thức web `mfxBoomTint`/`jBoom`) để đổi màu khói/bụi theo vật liệu (gỗ mùn cưa vàng mật `#F2E0BC`, gạch đất nung `#E6A88C`, đá vôi `#F1DDB0`, bê tông `#DCD9D2`, kính `#E6F5FB` + tia lóe sao, thép `#BAC3CE` + mưa tia lửa, thùng dầu đỏ `#524F58` + cầu lửa đỏ đậm hơn).
   - **Mảnh vụn 3D chỉ để nhìn (`MaxDebris = 180`, 1 draw call `Graphics.DrawMeshInstanced` dùng `HybridCasualToy`):** thanh dăm gỗ dài nảy cao (`rest 0.44`), viên gạch đặc (`0.15`), mảnh kính phẳng (`0.30`), khối đá/bê tông (`0.10–0.12`), bay xuyên tâm từ điểm nổ & điểm gãy, **nảy đất 1 lần**, cập nhật theo `Time.deltaTime` nên khớp hoàn toàn hit-stop `0.06 s`, TIMBER slow-mo `0.35×` và tua nhanh `3×`.
   - **Bụi dâng theo khối lượng khi khối lớn chạm đất (`Landing`):** đo `mass` & diện tích đáy của `Member` vừa rơi xuống đất (khối lớn U-31 `mass ≥ 800 kg` hoặc đáy `≥ 1.8 m` bung sóng bụi vòng tròn lớn + 4–6 cuộn bụi nổi + sỏi văng + rung nhẹ `CameraRig.SmallBoom` có chống dồn `0.18 s`, tắt hoàn toàn khi `reduceMotion`). Ghi toạ độ rơi vào `landPts` để `SettleCloud` bốc đúng từ đống đổ nát.
   - **Tuân thủ `reduceMotion` (`PORT-NOTES §3`):** giảm 50 % hạt & mảnh 3D, tắt `blastLight`, tắt bụi nền `motes`, tắt rung chạm đất.
3. **Nâng cấp rung nổ `CameraRig.cs` (`U-34`):**
   - Phân tầng tần số rung (trầm `17/23 Hz` + gắt `41/67 Hz`) cho lực nổ nặng tay hơn; thêm giật nghiêng ngắn `boomRoll` (`±0.85°`, tắt trong `0.22 s`, đổi dấu từng quả TNT trong đợt) và cú hích hướng xuống `kickPx` giảm bậc hai. Giữ 0 rung/kick/roll khi `reduceMotion = true`.
4. **Dọn cảnh báo compile `U-18` phần Art:** thêm `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` trên `Fx` (`Fx.cs`) và `UI` (`UIKit.cs`), không đổi hành vi (`ResetStatics` giữ nguyên).

## 6. Đã chuẩn bị xong `U-49` (M0, ưu tiên trước U-42) + `U-59` giai đoạn bản vẽ (M0) — 3 phương án mặt đứng mỗi toà U1–U5, mục "Phương án chọn" & chấm RULES §4
Toàn bộ thay đổi nằm trong vùng được phép (`unity/levels-gd/U1..U5/*` và `unity/.loop/metrics/feedback.csv`), giữ nguyên 100 % toạ độ U-46 (`occ45.py` exit 0: lộ 8/8, 8/8, 8/8, 10/10, 8/8 ở cả hai dấu góc 45°; mọi góc ≤ 17.56 m ≤ 17.7 m), mọi PNG 120–159 KB ≤ 1 MB và đã kiểm bằng mắt (0 chồng chữ, 0 tràn khung, 0 tên thật/logo/chữ trên công trình):
- **U1 · Pillar Stage (`unity/levels-gd/U1/`):** PA1 (`-opt1.png`, 18/20) vs **PA2 (`-opt2.png`, 20/20, CHỌN — Đền gỗ 2 tầng mái cong chồng diêm `LANDMARKS.md #5` + Cổng tam quan 2 lớp mái, khớp 100 % `pillar-stage-concept.png`)** vs PA3 (`-opt3.png`, 14/20, `LANDMARKS.md #10`). Đã cập nhật `pillar-stage-elevation.png` và mục 2 `2-ART.md` theo PA2.
- **U2 · Spire Belfry (`unity/levels-gd/U2/`):** **PA1 (`-opt1.png`, 20/20, CHỌN — Tháp chuông kim ván lợp sẫm Đông Âu 4 chóp góc 34 m + nhà thờ gỗ súc 16 m + 2 nhà nông 13 m)** vs PA2 (`-opt2.png`, 18/20, tháp Gothic `LANDMARKS.md #1`) vs PA3 (`-opt3.png`, 17/20, tháp chùa `LANDMARKS.md #5`).
- **U3 · Clock House (`unity/levels-gd/U3/`):** PA1 (`-opt1.png`, 19/20) vs **PA2 (`-opt2.png`, 20/20, CHỌN — Tháp đồng hồ 4 trụ góc + tầng đồng hồ nhô có 4 chóp góc & chóp 2 nấc lồng chuông `LANDMARKS.md #1` trên 4 chân sẫm tách vách 1 m + hội trường 15 m + 2 cánh có mái hiên)** vs PA3 (`-opt3.png`, 15/20, Opera `LANDMARKS.md #10`). Đã cập nhật `clock-house-elevation.png` và mục 2 `2-ART.md` theo PA2.
- **U4 · Pile Light (`unity/levels-gd/U4/`):** **PA1 (`-opt1.png`, 20/20, CHỌN — Hải đăng khung gỗ lục giác 6 chân sơn trắng 17 m + phòng gác đỏ + lồng đèn đen + 2 nhà gạch đỏ 15/19 m)** vs PA2 (`-opt2.png`, 18/20, tháp vòng cột `LANDMARKS.md #3`) vs PA3 (`-opt3.png`, 15/20, pháo đài `LANDMARKS.md #9`).
- **U5 · Octagon Farm (`unity/levels-gd/U5/`):** PA1 (`-opt1.png`, 19/20) vs **PA2 (`-opt2.png`, 20/20, CHỌN — 4 silo tháp gỗ có vòng hành lang đỉnh & chóp 2 nấc `LANDMARKS.md #3/#9` + nhà kho bát giác vòm gạch, 4 cửa mái & chòi chuông 18 m)** vs PA3 (`-opt3.png`, 16/20, Art Deco `LANDMARKS.md #2`). Đã cập nhật `octagon-farm-elevation.png` và mục 2 `2-ART.md` theo PA2.
- **Cổng 0 (`U-50` / P3) & `U-59`:** cả 5 `2-ART.md` đã có mục `## Phương án chọn` kèm bảng chấm 4 tiêu chí P2, lý do chọn, kích thước dựng mục 2 theo phương án chọn, và mục 5 chấm RULES §4 (4/4 mục bản vẽ đạt `5/5`, mục 5 "ảnh game khớp bản vẽ" chờ U-51 sau U-42/U-43). Đã ghi 5 dòng chấm kiến trúc U-59 vào `unity/.loop/metrics/feedback.csv`.

## 7. Đã chuẩn bị xong `U-61` (ưu tiên M0) + `U-56` (≥ 25 đồ quanh lô) + khởi động `U-48` — `CityBackdrop.cs`, `Hud.cs`, 3 shader, 5 texture scenery, mockup & báo cáo
Toàn bộ thay đổi nằm trong vùng Art của Gemini (`CityBackdrop.cs`, `Hud.cs` phần nhìn, `Assets/Resources/Shaders/CitySkyBand.shader`, `SoftSandPad.shader`, `BackdropPropSprite.shader`, `Assets/Resources/UI/{la-skyline,la-atlas,la-sand,tx-grass,tx-road}.png`, `unity/.loop/reports/research-20261217-u61.md`, `unity/mac-shots/u61/u61-ingame-redesign-mock.png`):
1. **Kiểm toán Web vs Unity (`research-20261217-u61.md`):** đối chiếu đủ `L1–L5` + 3 màn cấp cao (`L11`, `L23`, `L30`), phát hiện **27/36 màn** bị viền vuông đen-vàng cũ của `CityBackdrop.cs` cắt xuyên qua công trình (L2–L5, L11, L15, L18, L25, L28, L30 Boss), đồng thời liệt kê đủ 12 nhóm thiếu hụt giữa Web và Unity + tổng hợp bài học từ Đối thủ A (UX/UI), Đối thủ B (chất 3D & theme 3D), Đối thủ C (chiều sâu thành phố & độ đầy màn) — sạch 100 % tên/ảnh đối thủ trong repo. Đã vẽ mockup đích `unity/mac-shots/u61/u61-ingame-redesign-mock.png` (835 KB, đã kiểm bằng mắt).
2. **Nâng cấp `CityBackdrop.cs` + 3 shader nhẹ + 5 texture vẽ tay từ City Blast Web (`U-61` + `U-56`):**
   - `CitySkyBand.shader` + `UI/la-skyline.png`: vòng skyline thành phố pastel 360° + mây trắng + dải trời xanh gradient (`#4FB4FF → #9BD6FF → #DFF3FF`), không seam chân trời.
   - `SoftSandPad.shader` + `UI/la-sand.png`: bãi cát hữu cơ có vết bánh xe tải & bóng tiếp xúc mềm, tự đồng bộ bounding box `Sim.blocks` ở khung đầu nên **0/36 màn bị viền cắt nhà**; nâng cấp thảm cỏ hoa dại liền mạch `UI/tx-grass.png` (`512×512`) và đường nhựa 2 làn `UI/tx-road.png` vuông góc góc nhìn mở màn (`-45°` khớp `U-12a`).
   - `BackdropPropSprite.shader` + `UI/la-atlas.png`: gom 21 loại đồ vẽ tay (rào gỗ, đèn đường, taxi vàng, van cam, máy trộn, pallet gạch, chồng gỗ, gạch block, đống cát, xe rùa, thùng rác xanh, cabin, rào sọc, chóp cam, ghế đá, trụ cứu hỏa, bụi cây, 3 dáng cây) thành **2 draw call** (sprite + bóng tiếp xúc) + **8 người xem 3D đội mũ bảo hộ sau rào** + **6 nhà phố pastel 3D** hai cánh xa + **6 mây 3D trôi nhẹ** (tắt khi `Reduce motion`). Tổng > 75 đồ quanh lô (35–50 đồ thấy rõ ngay khung mở màn L1–L5, vượt chuẩn `U-56` ≥ 25), hành lang phía trước sạch 100 % không che chân bài học; có `[NoAutoStaticsCleanup]` (0 warning).
3. **Tinh chỉnh phần nhìn `Hud.cs` (`U-61`, không đổi luồng/số/chữ ký):** hạ gọn `dock` (`y=34`) & `placeHint` (`y=104`) mở thêm ~35 px thoáng dưới chân toà nhà; thêm nhịp thở ±3.2 % & ánh vàng ấm cho nút `DETONATE!` khi đã đặt TNT (tắt khi `Reduce motion`); tăng lực bật chữ `TIMBER!` (cỡ 66, nghiêng nhẹ).
4. **Tiến độ `U-48`:** đã ghi `unity/.loop/run/rd-competitors/PROGRESS.md` (gitignore). Plugin `gdrive` hiện chưa kết nối OAuth (`not connected`), cần Khai đăng nhập trong Plugins Manager để đọc thư mục team khác & tự tải lên Drive.

## Việc cần làm ở lượt `GO ROLE=build` tiếp theo (trong Unity MCP)
1. Sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`, gọi `refresh_unity`, commit các file `.meta` Unity sinh cho 6 shader (`BlastFireball`, `BlastSmoke`, `BlastShockwave`, `CitySkyBand`, `SoftSandPad`, `BackdropPropSprite`) và 3 texture mới (`la-skyline.png`, `la-atlas.png`, `la-sand.png`), kiểm `read_console`: phải **0 lỗi compile, 0 cảnh báo** ở mọi file Art (`CityBackdrop.cs`, `Fx.cs`, `CameraRig.cs`, `UIKit.cs`, `Hud.cs`) và `ShaderUtil.ShaderHasError == false` cho cả 7 shader.
2. Vào Play mode (`1080×1920`), kiểm tra & chụp ảnh:
   - **`U-12a`/`U-12` (`unity/mac-shots/u12/`)**: L1–L5 Plan (góc 45° khớp web, L1 tách 2 tháp rõ, hết sương xanh mờ L2–L5, không nhảy `dist`), kiểm xoay camera `DragBegin/Move/End`, L1/L3/L5 Count→TIMBER→Settle→Done (`fuseK ~0.97`, `timberYaw -0.12 rad`, `dollyK [0.82,1.15]`, `reduceMotion=true`).
   - **`U-61` + `U-56` (`unity/mac-shots/u61/`)**: chụp **L1–L5** + **L11, L23, L30** ở góc mở màn sau nâng cấp `CityBackdrop` + `Hud`, xác nhận `CityBackdrop.PropCount ≥ 25`, 0 nhà bị viền cắt (kể cả L3, L11, L30), 0 đồ trang trí che chân bài học, chấm điểm "độ đầy/đẹp" (mục tiêu ≥ 4/5 cho cả 5 màn) và cập nhật bảng ảnh trước/sau vào `research-20261217-u61.md` + `metrics/feedback.csv`.
   - **`U-33b` (`unity/mac-shots/u33b/`)**: chụp L1–L5 cùng góc trước/sau (so cạnh `u30`/`u33`), thêm **L11** (gạch), **L15** (nhà xanh bảo vệ), **L18/L25** (thùng nhiên liệu đỏ), **L23** (kính), **L34** (thép + hỗn hợp).
   - **`U-34` (`unity/mac-shots/u34/`)**: chụp chuỗi nổ **L1, L3, L5** ở các mốc `+0.08 s`, `+0.35 s`, `+1.5 s`, kiểm `reduceMotion=true`; đo `UnityStats.renderTime` lúc sập L1/L3/L5 đảm bảo **fps editor ≥ 55**.
3. Cập nhật `unity/.loop/QUEUE.md`:
   - Đánh dấu `U-12a` + `U-12` + `U-33b` + `U-34` + `U-41` + `U-49` + `U-56` + `U-61` → `awaiting test` (và ghi tiến độ `U-59` bản vẽ).
   - Thêm đề xuất `U-61a`, `U-61b` (claude, `proposed`) và `U-35..U-38` (từ `U-25` Bước 1).
4. Ghi `handoff.md`, thoát Play mode, commit, chạy `bash unity/.loop/relay.sh gemini-done`.
