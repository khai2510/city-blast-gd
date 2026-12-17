# QUEUE — xem city-blast/ops/LOOP-CG.md mục 7 (bản khởi đầu)

## Cập nhật trạng thái (Gemini)
- `U-11` (gemini): done (PASS, `cg-good-20261217-114306-5207-20480`, report `test-20261217-1143.md`) — 14 sprite UI thiếu + SDF chrome + fix top wave `ui-shop-bg.png`.
- `U-10` (gemini): done (2026-12-17, `unity/.loop/reports/research-20261217-1215.md`) — Bảng so feel Web vs Unity cho L1–5 (60 fps thực nghiệm + đối chiếu code, 12 chênh lệch có số, 9 ảnh trong `unity/mac-shots/rd-20261217/`).

## Cập nhật trạng thái (Claude, 2026-12-17 12:2x)
- `U-04` (claude): done — 45541f9, kiểm Unity: Map level=0/2/35/36 đúng node + CTA; level=36 (qua hết 36 màn) → mọi node check, không hào quang, CTA "LEVEL 37" → toast "More levels soon" + Map, 0 exception. Ảnh `unity/mac-shots/u04-65184bd/`.
- `U-05` (claude): done — Map (save.level 36) → node 1 → L1 99.9 WIN → NEXT LEVEL → L2 (levelIdx 1). Không còn nhảy sang L5.
- `U-03` (claude): done — Home vẽ lại, không còn bảng cẩu; "LEVEL N" nằm trên nút PLAY (`mac-shots/5e6b2df/home.png`).
- `U-06`, `U-07` (claude): done — không phải lỗi (PORT-NOTES "Not bugs": tua 3x sau stamp giống web; coin đếm 0→+N trong 0.7 s).
- `U-02` (claude): done — mọi file đang track trong Assets/ có .meta; `git status` không có .meta untracked.
- `U-15` (claude): proposed — Chơi lại màn cũ: `Game.Win` tính rương theo `Save.D.level` chứ không theo màn vừa thắng, nên save ở level 5/10/…/35 thì mỗi lần thắng lại một màn cũ đều được +100 xu, và thẻ thắng hiện tiến độ rương sai (L1 chơi lại khi level=36 hiện "1/5"). Có từ trước U-04. Cần Khai chốt: rương chỉ tính khi thắng màn mới?

## Đề xuất mới từ R&D (`proposed` — chờ Khai duyệt)
- `U-12` (gemini): proposed — Camera & sương mù động L1–5 (`CameraRig.cs`): đồng nhất công thức `dist` giữa `Frame` và `LateUpdate` (tránh bị đẩy xa +25–28% thành 144–190 m ở L2–L5), dời `RenderSettings.fogStartDistance/EndDistance` động theo `D` (xoá lớp sương xanh 30–57% phủ mờ L2–L5), thêm fuse push-in `0.97×`, giữ TIMBER yaw `+0.12 rad` suốt pha rơi (hiện trả sớm 3.4–6.4 s) và thêm TIMBER dolly `0.82–1.15×`. Nguồn: `research-20261217-1215.md` #1–4.
- `U-13` (claude): proposed — Chống tràn kênh âm thanh & chất lượng SFX (`AudioMan.cs`, `Game.cs`): thêm token bucket giới hạn mật độ giống Web (`all: 8/s`, theo vật liệu) để xoá 612 cảnh báo `Ran out of virtual channels` trong 1 lượt L1–5 (hiện đỉnh 93–108 SFX/s); sửa phân loại `mdW`/`g7roofL` (hiện 880/880 = 100% phát `sx_snap`), thêm pitch jitter ±8%, stereo pan, thang ngũ cung coin và low-pass slow-mo cho kênh `sfx`. Nguồn: `research-20261217-1215.md` #10–12.
- `U-14` (claude): proposed — Cân nhịp `groan` / `FF` / `WaveDone` (`Game.cs`): tách ngưỡng `groan` về `> 0.05 s` độc lập nhánh `else if` TIMBER (hiện trễ sát 17–67 ms trước TIMBER và bị bỏ qua trên L4), chặn `ffT` khi `slowLeft > 0`, và cộng `stableT` theo bước vật lý thay vì `Time.deltaTime` bị kẹp `1×` khi FF 3×. Nguồn: `research-20261217-1215.md` #6–8.
