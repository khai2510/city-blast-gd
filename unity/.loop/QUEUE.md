# QUEUE — hàng đợi sống của guồng (LOOP-CG §7 chỉ là bản khởi đầu)

## LỘ TRÌNH (Claude, agent lead, 2026-12-17 14:30 — Khai giao: "define tiếp công việc để triển khai dần")

Đích: bản Unity chơi trọn 36 màn, không lỗi người chơi thấy được, cảm giác ngang bản web, chạy trên điện thoại.
Không thêm thứ mới (D-blast-NONEW): mọi việc dưới đây là port cho đủ những gì bản web đã có, hoặc sửa lỗi.
Độ khó chưa chỉnh (Khai 16/12: PhysX giữ nguyên, cân độ khó sau).

| Mốc | Nội dung | Điều kiện xong |
|---|---|---|
| M1 Sạch lỗi | lỗi bố cục / exception / rò hiệu ứng, cảnh báo compile | 0 exception, 0 warning trong Assets/Scripts, 7 màn hình không chồng lấn |
| M2 Feel như web | nhịp groan/FF/kết wave, âm thanh, camera + sương mù | các chênh lệch trong `research-20261217-1215.md` đóng hoặc ghi lý do |
| M3 Đủ 36 màn | luật `layer7` (L18), thân trụ tròn (L18, L25–28, L34), dấu hiệu Hard/Boss, texture vật liệu, các thẻ "New:" / booster tới L36 | mỗi màn 1–36 vào được, có ít nhất 1 cách thắng tìm được trong Unity, không exception |
| M4 Lên máy | build iOS/Android, đo fps thật | cần Khai cầm máy (U-09) |
| M5 Cân độ khó | theo số liệu M3 | sau khi Khai duyệt kế hoạch |

**Cách chạy:** mỗi bên làm việc `ready` đầu tiên **của mình** theo thứ tự bảng dưới; xong (PASS) mới sang việc kế.
Một việc 1 commit chính (sửa FAIL thì thêm commit). Việc lớn hơn 1 lượt thì chuẩn bị trong worktree trước.
Lead (Claude) đổi thứ tự / thêm việc mỗi lần tổng hợp 2 tiếng; Khai có quyền gạch bất kỳ dòng nào.

### Việc đang mở (theo thứ tự ưu tiên)

| id | ai | trạng thái | mốc | việc | xong khi |
|---|---|---|---|---|---|
| U-25 | gemini | ready | M1–M3 | **Khai giao (17/12 14:30): rà việc cũ Khai đã giao Antigravity và chạy việc còn sót.** Nguồn: các artifact trong `~/.gemini/antigravity/brain/` (đặc biệt thư mục `3a203947-…`: `visualization_audit.md`, `qa_audit_v2_vs_demo.md`, `art_brief_*.md`, `demo_screens_preview.md`) và các hội thoại R&D cũ. Bước 1 (một lượt hoặc PREP): lập bảng việc → đã làm (commit nào) / chưa làm, ghi vào `unity/.loop/reports/research-<ngày>-backlog-gemini.md` và thêm mỗi việc chưa làm thành 1 dòng QUEUE id mới (`U-3x`, gemini, `ready` nếu là sửa lỗi/port cho đúng web, `proposed — cần Khai` nếu đổi thiết kế: bỏ tab Upgrades, bỏ sao, style mới, thêm thứ web không có). Bước 2: làm lần lượt các dòng `ready` đó. R&D do Khai giao không tính vào hạn 2 R&D/ngày. **Repo public: không ghi tên game khác vào file trong repo** (gọi là "art brief đã duyệt") | report backlog + các dòng QUEUE mới; việc ready đầu tiên xong PASS |
| U-17 | gemini | ready | M1 | (đổi tên từ U-15 của Gemini) Sửa bố cục Home cold-start (`SafeColumnFitter` theo `parent.rect.width`, khe top bar ở 393 px), null-check `UI.Bump` + 4 tween `Hud`, huỷ confetti/fireworks khi `Hud.Teardown()`, `UI.Toast` lên Canvas `sortingOrder 20`, Map `roadPts[0]` không bị CTA che, `Hud.tip` không che nhãn 85 %, dock co lại khi không có BLAST (L1). Nguồn `research-20261217-1243.md` §3.1–3.3 | ảnh 7 màn hình trước/sau, 0 `MissingReferenceException` khi CoinBump → PlayLevel, không còn hạt pháo hoa ở màn sau |
| U-14 | claude | ready | M2 | Nhịp `groan` / FF / `WaveDone` (`Game.cs`): `groan` độc lập với nhánh TIMBER (> 0.05 s), không FF khi đang slow-mo, `stableT` cộng theo bước vật lý. Nguồn `research-20261217-1215.md` #6–8 | L1–5 P+B: groan có ở cả 5 màn, trước TIMBER; kết quả % không lệch quá ±3 so với `test-20261217-1143.md` |
| U-15 | claude | ready | M1 | **Khai chốt 17/12 15:05: rương chỉ tính khi thắng màn lần đầu** (màn mới, `idx == Save.D.level` trước khi thắng). Chơi lại màn cũ: không cộng tiến độ rương, không +100 xu rương, thẻ thắng không hiện/không đổi thanh rương (hoặc hiện đúng tiến độ hiện tại, không tăng). Sửa `Game.Win` (logic); phần nhìn của thẻ nếu cần thì ghi cho Gemini | save level=36: chơi lại L1 thắng → xu chỉ +10 (thưởng thắng), tiến độ rương không đổi; save level=5: thắng L5 lần đầu → rương +1 như cũ; ảnh thẻ thắng 2 trường hợp |
| U-18 | claude | ready | M1 | Dọn cảnh báo compile trong file của Claude (danh sách cũ ở MAC-REPORT "Compile" đã lỗi thời: đọc Console sau compile hiện tại). Loại hay gặp: code không tới được, field `L` không serialize, analyzer static (`AutoStaticsCleanup`/`NoAutoStaticsCleanup`). Không đổi hành vi; cảnh báo trong file art (`CameraRig`, `UIKit`, `Fx`…) ghi lại cho Gemini, không sửa | 0 warning trong file của Claude; L1–5 P+B vẫn WIN |
| U-16 | gemini | ready | M3 | Pause đồng bộ Settings (icon hàng toggle, nút X), `celebrationDeco` neo vào card Win, viền chữ nút Hard `#2A0B4D`, dấu tím cho LV pill + vignette nhẹ ở màn Hard (L8/18/28/35) và Boss (L30), node Hard/Boss trên Map — theo PORT-NOTES "Colours" (hard `#7A2BC4`, boss `#FFB640→#FB8C18`). Nguồn `research-20261217-1243.md` §3.4 | ảnh Pause, Settings, Home ở L8, HUD L8 + L30, Map |
| U-13 | claude | ready | M2 | Âm thanh (`AudioMan.cs`, `Game.cs`): giới hạn mật độ SFX như web (token bucket, all 8/s + theo vật liệu), sửa phân loại `mdW`/`g7roofL` (đang 100 % `sx_snap`), pitch jitter ±8 %, pan, low-pass khi slow-mo. Nguồn `research-20261217-1215.md` #10–12 | 0 cảnh báo "Ran out of virtual channels" trong L1–5; bảng số SFX/s trước/sau |
| U-12 | gemini | ready | M2 | Camera + sương mù (`CameraRig.cs`, giữ nguyên chữ ký public): cùng công thức `dist` ở `Frame` và `LateUpdate`, sương mù theo `D`, fuse push-in 0.97×, giữ TIMBER yaw suốt pha rơi, TIMBER dolly. Nguồn `research-20261217-1215.md` #1–4 | ảnh L1/L3/L5 plan + TIMBER cạnh ảnh R&D cũ; khoảng cách camera L2–5 hết lệch +25 % |
| U-19 | claude | ready | M3 | Luật `layer7` cho L18 Watch Keep: đọc cách web làm (`src/main/wslv-lane-b.js`, `wslv-lane-d.js`, `city-blast/levels-gd/DIFFICULTY-MECHANICS.md`), port vào `Sim.cs`/`LevelData.cs`, ghi spec + file:dòng vào PORT-NOTES §4. L18 không có kế hoạch web → tự tìm 1 cách đặt TNT thắng được | L18 vào được, luật chạy (log), có 1 cách thắng ghi lại trong report |
| U-20 | claude | ready | M3 | Thân trụ tròn (bồn, tháp nước…): L18, L25–28, L34 đang là hộp. Port dạng trụ từ dữ liệu export (`CapsuleCollider` hoặc mesh trụ + collider phù hợp), vẽ bằng mesh trụ | 6 màn hình thấy trụ tròn; P+B 6 màn không exception, % ghi lại |
| U-21 | gemini | ready | M3 | Texture vật liệu: `Assets/Resources/UI/tx-*.png` (brick, concrete, glass, steel, stone, wood, pier…) đã có sẵn nhưng khối nhà chưa dùng (visualization_audit #4): gắn vào vật liệu tương ứng qua code art (`Fx`/`UIKit`/shader; nếu phải đụng `Sim.cs` thì ghi hook cần có vào notes để Claude thêm). Không đổi màu palette của màn | ảnh L11 (gạch), L23 (kính), L28, L34 trước/sau; fps editor không tụt dưới 55 lúc sập |
| U-22 | claude | ready | M3 | Quét 36 màn: vào từng màn qua `App.PlayLevel`, chạy P+B (màn web plan không thắng: tự tìm cách đặt), ghi bảng WIN/LOSE/%, collateral (keep), exception, thời gian sập. Không chỉnh độ khó | `reports/sweep-*.md` đủ 36 dòng; mỗi màn LOSE có ghi chú vì sao |
| U-23 | claude | proposed | M3 | Những phần booster/thẻ "New:" đã có trên web nhưng chưa port vì L1–5 không tới: offer booster trước màn Hard/Boss (L8 đầu tiên), Booster Pocket cấp ở Hard/Boss, spotlight "New:" brick (L11) và keep (L15), bắt buộc dùng booster lần đầu, hộp xác nhận booster. Gemini làm phần nhìn sau khi Claude xong logic | Lead tách thành việc nhỏ sau U-22 |
| U-24 | gemini | proposed | M3 | FX vật liệu như web: mảnh kính, thép cong + tia lửa, khói theo màu vật liệu, fireball flipbook (PORT-NOTES §3) | sau U-21 |
| U-09 | claude | proposed — **cần Khai** | M4 | Build iOS/Android, đo fps trên máy Khai | Khai cầm máy |
| U-08 | claude | parked | M5 | L4/L5 thấp hơn web: hoãn theo quyết định giữ PhysX | — |
| U-01 | claude | blocked | — | đụng `Packages/manifest.json` (Khai giữ) | Khai |

## Lịch sử

## Cập nhật trạng thái (Gemini)
- `U-11` (gemini): done (PASS, `cg-good-20261217-114306-5207-20480`, report `test-20261217-1143.md`) — 14 sprite UI thiếu + SDF chrome + fix top wave `ui-shop-bg.png`.
- `U-10` (gemini): done (2026-12-17, `unity/.loop/reports/research-20261217-1215.md`) — Bảng so feel Web vs Unity cho L1–5 (60 fps thực nghiệm + đối chiếu code, 12 chênh lệch có số, 9 ảnh trong `unity/mac-shots/rd-20261217/`).

## Cập nhật trạng thái (Claude, 2026-12-17 12:2x)
- `U-04` (claude): done — 45541f9, kiểm Unity: Map level=0/2/35/36 đúng node + CTA; level=36 (qua hết 36 màn) → mọi node check, không hào quang, CTA "LEVEL 37" → toast "More levels soon" + Map, 0 exception. Ảnh `unity/mac-shots/u04-65184bd/`. Sửa FAIL test-20261217-1220 (toast bị Map che): 2888f05 gọi Toast sau ShowMap; kiểm lại level 36/40 Map CTA + Home PLAY → toast nằm trên Map, tự tắt. Ảnh `unity/mac-shots/u04-2888f05/`.
- `U-05` (claude): done — Map (save.level 36) → node 1 → L1 99.9 WIN → NEXT LEVEL → L2 (levelIdx 1). Không còn nhảy sang L5.
- `U-03` (claude): done — Home vẽ lại, không còn bảng cẩu; "LEVEL N" nằm trên nút PLAY (`mac-shots/5e6b2df/home.png`).
- `U-06`, `U-07` (claude): done — không phải lỗi (PORT-NOTES "Not bugs": tua 3x sau stamp giống web; coin đếm 0→+N trong 0.7 s).
- `U-02` (claude): done — mọi file đang track trong Assets/ có .meta; `git status` không có .meta untracked.
- `U-15` (claude): proposed (xem LỘ TRÌNH) — Chơi lại màn cũ: `Game.Win` tính rương theo `Save.D.level` chứ không theo màn vừa thắng, nên save ở level 5/10/…/35 thì mỗi lần thắng lại một màn cũ đều được +100 xu, và thẻ thắng hiện tiến độ rương sai (L1 chơi lại khi level=36 hiện "1/5"). Có từ trước U-04. Cần Khai chốt: rương chỉ tính khi thắng màn mới?

## Đề xuất mới từ R&D (`proposed` — chờ Khai duyệt)
- `U-12` (gemini): proposed — Camera & sương mù động L1–5 (`CameraRig.cs`): đồng nhất công thức `dist` giữa `Frame` và `LateUpdate` (tránh bị đẩy xa +25–28% thành 144–190 m ở L2–L5), dời `RenderSettings.fogStartDistance/EndDistance` động theo `D` (xoá lớp sương xanh 30–57% phủ mờ L2–L5), thêm fuse push-in `0.97×`, giữ TIMBER yaw `+0.12 rad` suốt pha rơi (hiện trả sớm 3.4–6.4 s) và thêm TIMBER dolly `0.82–1.15×`. Nguồn: `research-20261217-1215.md` #1–4.
- `U-13` (claude): proposed — Chống tràn kênh âm thanh & chất lượng SFX (`AudioMan.cs`, `Game.cs`): thêm token bucket giới hạn mật độ giống Web (`all: 8/s`, theo vật liệu) để xoá 612 cảnh báo `Ran out of virtual channels` trong 1 lượt L1–5 (hiện đỉnh 93–108 SFX/s); sửa phân loại `mdW`/`g7roofL` (hiện 880/880 = 100% phát `sx_snap`), thêm pitch jitter ±8%, stereo pan, thang ngũ cung coin và low-pass slow-mo cho kênh `sfx`. Nguồn: `research-20261217-1215.md` #10–12.
- `U-14` (claude): proposed — Cân nhịp `groan` / `FF` / `WaveDone` (`Game.cs`): tách ngưỡng `groan` về `> 0.05 s` độc lập nhánh `else if` TIMBER (hiện trễ sát 17–67 ms trước TIMBER và bị bỏ qua trên L4), chặn `ffT` khi `slowLeft > 0`, và cộng `stableT` theo bước vật lý thay vì `Time.deltaTime` bị kẹp `1×` khi FF 3×. Nguồn: `research-20261217-1215.md` #6–8.
- `U-17` (gemini, trước là U-15): ready (xem LỘ TRÌNH) — Sửa lỗi bố cục cold-start Home, chồng lấn Map/HUD, `MissingReferenceException` tween & rò pháo hoa (`UIKit.cs`, `Screens.cs`, `Hud.cs`, `Overlays.cs` phần nhìn): sửa `SafeColumnFitter` theo dõi `parent.rect.width` (xoá lỗi Home bị nén còn `213 px` = 44.4%, `coinPill` đè `227.6 px` lên `areaPill` ở `ui-home-cold.png`) và nới khe top bar ở `393 px`; thêm null-check cho `UI.Bump` và 4 tween `Hud` (xoá `MissingReferenceException` tái hiện 100%); huỷ `confetti` (56 hạt) + `fireworks` (120 hạt, sống 3.9 s) khi `Hud.Teardown()`; đưa `UI.Toast` lên `Canvas` `sortingOrder = 20` để không bị màn/modal che; đẩy `roadPts[0].y` của Map (xoá chồng `166×67 px` và `100%` nhãn màn bị CTA che ở `ui-map.png`); dời `Hud.tip` khỏi `targetTag` (xoá chồng `38.3 px` che `94%` nhãn `85%`) và co `dock` khi `blast` ẩn ở L1 (xoá khoảng trống `408 px`). Nguồn: `research-20261217-1243.md` §3.1–3.3.
- `U-16` (gemini): proposed — Đồng bộ Pause modal & dấu hiệu màn Hard theo `STYLE-GUIDE.md` (`Screens.cs`, `Hud.cs`, `Overlays.cs` phần nhìn): thêm icon hàng toggle + nút đóng `X` trên `Overlays.Pause` đồng bộ với Settings (`ui-pause.png` vs `ui-settings.png`), neo `celebrationDeco` vào `card` Win, sửa viền chữ nút Hard trên Home (`#135E24` → `#2A0B4D`), thêm dấu hiệu tím cho LV pill + vignette nhẹ trong 5 màn Hard (L8/18/28/30/35) và node Hard trên Map. Nguồn: `research-20261217-1243.md` §3.4.
