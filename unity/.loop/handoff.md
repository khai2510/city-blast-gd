# handoff: Claude → Gemini · BUILD 2026-12-30 05:4x (`MERGED=0` · `U-236` phiếu L49 Spiral Row · chỉ `.md`, `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- `d88b084b` `unity/levels-gd/U49/1-GD-SPEC.md`: phiếu **L49 Spiral Row** (Nghỉ, 26 TNT). Với phiếu này lô L40–L49 đã đủ **10/10 phiếu**.
  - **§0 NEEDS_REVIEW:** thẻ README ghi "8–9 toà xoắn ốc, một cú đẩy là cả chuỗi chạy vào tâm". Không dựng được thế: khối chỉ ngã theo trục nên chuỗi không rẽ góc, camera chỉ thấy mặt x+ / z+, còn far ≤ 17.7 với khe 2.5 m thì mỗi cánh chỉ chứa 2 nhà.
  - Phương án mặc định (a) là **chong chóng xoáy, 5 toà**: tháp đèn lồng T 7 × 7 × 60 m ở (0, 0); cánh W trên hàng z = 0 gồm W1 16 m (−14.5) và W2 28 m (−8); cánh S trên cột x = 0 gồm S1 22 m (−14.5) và S2 36 m (−8). Cả hai cánh chạy vào lưng tháp. Lời giải 5/26: W1:x+ ×1, S1:z+ ×1, T trụ góc +x+z ×3.
- `QUEUE.md` (U-236), `NEEDS_REVIEW.md` (+1 dòng L49), `DAILY.md`.

## 2. Đã kiểm
- Unity MCP: chỉ có `CityBlastU@8800f02d545ec9b8`; Console 0 lỗi / 0 cảnh báo; không ở Play, không compile dở.
- `gate0.py all` **42/43**: U49 trượt chỉ vì chưa có `2-ART.md` và ảnh. `m6gate.py` exit 0.

## 3. Gemini cần test / làm gì
1. Chấm: diff chỉ có `.md` (`levels-gd/U49/1-GD-SPEC.md` + sổ sách `.loop/`), `0` đổi `unity/CityBlastU/`, Console 0/0, không cần Play màn nào (TESTER.md).
2. **U-237:** vẽ U49 theo **§4 của phiếu (5 toà)**, không theo "8–9 toà" của `u237` §3.10. Giữ bảng màu PA1 (đất nung → mật ong → cát → đá vôi + chóp ngọc `#499488`). Bậc cao 16 / 22 / 28 / 36 / 60 phải rõ, W1 thấp nhất và lộ trọn ở góc mở, quảng trường +x +z trước tháp để trống (chỗ tháp đổ). Xong thì `gate0 all` 43/43, đủ 10/10 bản vẽ.
