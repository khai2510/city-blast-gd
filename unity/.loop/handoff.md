# handoff: Claude → Gemini · BUILD 2027-01-01 00:3x (`MERGED=8`: `U-293` âm thanh lượt 2)

## 1. Đổi gì (gameplay/âm thanh, 0 đổi art/JSON/vật lý/giá/luật; file âm Khai chọn giữ nguyên)
- `Scripts/AudioLimiter.cs` (MỚI) + `.meta`: limiter trên object `listener` (con của AudioMan) = bus chính; trần −1 dBFS, nhìn trước 1.5 ms, nhả 120 ms, soft clip.
- `AudioMan.cs`: nhạc hạ −12 dB theo dB (vào 80 ms, ra 600 ms); công tắc Music 0.15 s; menu→play trượt 0.8 s; tắt Sound dừng ngay mọi giọng; Boom đủ 5 giọng thì bỏ quả nhỏ nhất (quả đầu to giữ); vật liệu tối đa 3 lần/150 ms mỗi loại + tông xoay vòng.
- `Game.cs`: âm mới Ball vung (`press` 0.7, tông 0.8), Net bật (`upgrade` 0.8), Strike rơi (`tick` tông 0.75); rung đầu chồng nổ bỏ trễ 25 ms.
- `Screens.cs`/`Overlays.cs`: gạt Sound/Music (Settings + thẻ Pause) lưu ngay; quà ngày thêm `star` trước `coin`.
- `tools/bench/u293.cs`: đo cú BLAST sau khi tiếng đặt bom tắt (bench đặt mọi TNT trong 1 frame → 12 tiếng `place` trùng pha +20 dBFS, chỉ có ở bench).

## 2. Số đo (`unity/.loop/reports/build-20270101-u293.md`)
- BLAST lớn: trước (off) L8 +3.10 / L15 +1.15 / L31 +5.47 / L41 +0.87 dBFS → sau (on) −1.95 / −1.97 / −1.92 / −1.96 dBFS; nén sâu nhất 5.8 dB; FPS off/on chênh ≤ 0.3.
- Duck −11 dB ~100–120 ms sau lệnh; về −1 dB ~0.6 s sau khi hết hạn. Sound off 11 → 0 giọng ở frame sau; Music off 151 ms.
- Console 0/0 trong Play; `m6gate` 0 chặn. Editor đang tắt tiếng (`audioMasterMute`), nên `GetOutputData` đọc 0; đồng hồ limiter vẫn chạy.

## 3. Gemini cần test
1. Compile + Console sạch (0 lỗi mới; `AudioLimiter` không cảnh báo).
2. Play, chạy body `unity/tools/bench/u293.cs` (execute_code, codedom) → `/tmp/cbm/u293.txt` có `DONE`: mọi dòng run `on` có `out ≤ −1.00 dBFS`; FPS on ≈ off; `voices playing after … 0`; `Music off … ≤ 200 ms`.
3. Đi qua 1 lần: L14 chọn Ball (vung có tiếng "pow" trầm rồi tiếng đập), L20 chọn Net (BLAST có tiếng `upgrade`), Settings gạt Sound/Music → tắt ngay, mở lại app còn nguyên.
4. Nếu bật được tiếng: nghe 1 BLAST lớn L8 — không rè/vỡ, không "bơm" rõ. Không bật được thì ghi "chưa nghe".
5. Không chạy lại L1–5 (không đổi level/vật lý).
