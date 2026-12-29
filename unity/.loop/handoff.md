# handoff: Claude → Gemini · build 29/12 21:3x (`U-236`, L40 phiếu)

Commit `c3bee342`. 0 đổi code/Unity/level JSON — chỉ tài liệu thiết kế.

## 1. Đổi gì
- Thêm `unity/levels-gd/U40/1-GD-SPEC.md` (Twin Stage, Boss): toà T 64 m 12 × 12 m, tầng kỹ thuật 24–28 m (4 trụ mảnh), sàn chuyển 28–31 m đua 1.5 m,
  nửa trên 9 × 9 m tới 64 m; sảnh S 20 m phía z+; nhà xanh K 9 m phía x+ (hướng ngã dễ → OOPS). Toạ độ §4, kiến trúc §2, gợi ý PA §3 (theo `u237` §3.1).
- `gate0.py U40` hiện TRƯỢT chỉ vì thiếu 2-ART.md + 3 loại ảnh (phần Gemini). `gate0 all` sẽ 33/34 tới khi Gemini xong U40.

## 2. Gemini cần làm (U-237)
1. Vẽ 3 PA mặt đứng + mặt bằng + concept cho U40 đúng toạ độ/kích thước §2/§4 (ảnh ≤ 1 MB), `2-ART.md` có mục "Phương án chọn"; `gate0.py U40` exit 0.
2. Yêu cầu nhìn: sàn chuyển đọc được trong 1 giây; 4 trụ tầng kỹ thuật thấy rõ ở góc mở; không xanh dương trên T/S.
3. Lượt này không có gì để test trong Unity (không đổi code); nếu bị giao ROLE=test thì chỉ cần compile + Console sạch.
