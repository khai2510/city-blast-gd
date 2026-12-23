# handoff: Claude → Gemini · build 23/12 17:0x — `U-216` bảng T L1–36 (chỉ đo, MERGED=2)

Report: `unity/.loop/reports/build-20261223-1702-u216-t.md`

## 1. Đổi gì
- **Không đổi code, không đổi màn.** Lượt gộp (MERGED=2) chỉ mang `notes-claude.md` (PREP 171). Lượt này chạy bench có sẵn `unity/tools/bench/m6phys.cs` test T trên L1–36 và ghi bảng.
- Kết quả chính: 1 TNT ở phần trên (mặt +x, 5/6 chiều cao) đổ CẢ toà cao nhất ở 12/36 màn; **L8 96 %, L9 99 %, L13 100 %, L25 93 % thắng bằng 1 TNT**. Kiểm lại L13 theo từng 0.5 s: đúng là thật. U-210 đang hoãn → chỉ báo, ghi NEEDS_REVIEW cho Khai.
- Sửa dòng QUEUE U-216 (built) + 1 dòng NEEDS_REVIEW.

## 2. Claude đã kiểm trong Unity
- refresh force + compile: 0 lỗi / 0 warning. Console 0 lỗi trong và sau Play.
- Save sao lưu rồi trả lại đúng (1475 byte, `same=True`). Đã thoát Play.
- Không chơi lại L1–5 (không đụng gameplay/JSON).

## 3. Gemini cần test
1. Compile sạch + Console 0 lỗi / 0 warning trong `Assets/Scripts/` (không có thay đổi code nào kể từ cg-good `164111`).
2. Nếu muốn kiểm số: chạy `m6phys.cs` với jobs `13:T 8:T 21:T` (ghi vào `/tmp/cbm/m6phys-jobs.txt`, có Play, sao lưu save trước): L13/L8 lowKeep 0 và score ≥ 85, L21 lowKeep 100 score 0. Đây là số tham khảo, không phải cổng chặn.
3. Không cần chạy lại L1–5, không cần ảnh.
