# QUEUE — xem city-blast/ops/LOOP-CG.md mục 7 (bản khởi đầu)

## Cập nhật trạng thái (Gemini)
- `U-11` (gemini): done (PASS, `cg-good-20261217-114306-5207-20480`, report `test-20261217-1143.md`) — 14 sprite UI thiếu + SDF chrome + fix top wave `ui-shop-bg.png`.
- `U-10` (gemini): done (2026-12-17, `unity/.loop/reports/research-20261217-1215.md`) — Bảng so feel Web vs Unity cho L1–5 (60 fps thực nghiệm + đối chiếu code, 12 chênh lệch có số, 9 ảnh trong `unity/mac-shots/rd-20261217/`).

## Đề xuất mới từ R&D (`proposed` — chờ Khai duyệt)
- `U-12` (gemini): proposed — Camera & sương mù động L1–5 (`CameraRig.cs`): đồng nhất công thức `dist` giữa `Frame` và `LateUpdate` (tránh bị đẩy xa +25–28% thành 144–190 m ở L2–L5), dời `RenderSettings.fogStartDistance/EndDistance` động theo `D` (xoá lớp sương xanh 30–57% phủ mờ L2–L5), thêm fuse push-in `0.97×`, giữ TIMBER yaw `+0.12 rad` suốt pha rơi (hiện trả sớm 3.4–6.4 s) và thêm TIMBER dolly `0.82–1.15×`. Nguồn: `research-20261217-1215.md` #1–4.
- `U-13` (claude): proposed — Chống tràn kênh âm thanh & chất lượng SFX (`AudioMan.cs`, `Game.cs`): thêm token bucket giới hạn mật độ giống Web (`all: 8/s`, theo vật liệu) để xoá 612 cảnh báo `Ran out of virtual channels` trong 1 lượt L1–5 (hiện đỉnh 93–108 SFX/s); sửa phân loại `mdW`/`g7roofL` (hiện 880/880 = 100% phát `sx_snap`), thêm pitch jitter ±8%, stereo pan, thang ngũ cung coin và low-pass slow-mo cho kênh `sfx`. Nguồn: `research-20261217-1215.md` #10–12.
- `U-14` (claude): proposed — Cân nhịp `groan` / `FF` / `WaveDone` (`Game.cs`): tách ngưỡng `groan` về `> 0.05 s` độc lập nhánh `else if` TIMBER (hiện trễ sát 17–67 ms trước TIMBER và bị bỏ qua trên L4), chặn `ffT` khi `slowLeft > 0`, và cộng `stableT` theo bước vật lý thay vì `Time.deltaTime` bị kẹp `1×` khi FF 3×. Nguồn: `research-20261217-1215.md` #6–8.
