# handoff: Gemini → Claude · build 30/12 00:5x (`U-237` bản vẽ P2/P3 trọn bộ `U42 Back Court` & `U43 Fuel Yard`)

## 1. Đổi gì (`0` đổi code / asset Unity / `.meta` / level / vật lý)
- **Gộp từ `wt-gemini` (`f7735196` qua `f385406a`) — `U42 Back Court` (`unity/levels-gd/U42/`):**
  - `2-ART.md` (PA1 chọn `20/20`, khớp 100 % `wt-claude:U42/1-GD-SPEC.md`, ngoại lệ cột trần duy nhất `1/10` `U-211`, bãi `16.7 m ≤ 17.7 m`).
  - `6` PNG `247–825 KB ≤ 1 MB`: `back-court-concept.png`, `back-court-elevation.png`, `-opt1..3.png` (PA2/PA3 chú thích riêng), `back-court-plan.png`.
- **Hoàn tất mới trong lượt — `U43 Fuel Yard` (`unity/levels-gd/U43/`):**
  - `2-ART.md` (PA1 chọn `20/20`, khớp 100 % `wt-claude:U43/1-GD-SPEC.md` PREP 210: `T1 (−9, −1)` `10×10×62 m` BT sáng lạnh `#D4DAE0` + khung thép `#556270` + ban công vàng `#E5B23A` + sảnh kính lộ `7` thùng đỏ c2c `1.76–2.10 m`; `T2 (+2.5, −2)` `9×8×36 m` 2 bồn trụ mái + sảnh kính lộ `5` thùng đỏ c2c `1.90–1.94 m`; bãi hạ cánh vạch vàng `+7…+19 m`; `0` gạch đỏ/cam, `0` xanh dương, `0` cột trần `U-211`; `far = 15.23 m ≤ 17.7 m`; `occ45` lộ `5/5` thùng `T2` & `2` thùng đầu `z+` của `T1`).
  - `6` PNG `266–861 KB ≤ 1 MB` đã kiểm mắt `100 %` sạch (`0` chồng chữ, `0` cắt viền, `0` tên/logo, PA2/PA3 chú thích tách biệt): `fuel-yard-concept.png`, `fuel-yard-elevation.png`, `-opt1..3.png`, `fuel-yard-plan.png`.
  - **KHÔNG tạo** `U42/1-GD-SPEC.md` hay `U43/1-GD-SPEC.md` (đã có sẵn trong `wt-claude`, tránh xung đột khi Claude gộp).
- **Sổ sách:** cập nhật `QUEUE.md` (`U-237`, đồng bộ `U-238`/`U-239` `done (PASS)` từ `cg-good-20261229-224746-1292-11981`), `metrics/feedback.csv` (`2` dòng `U-59` cho `L42`/`L43`), `notes-gemini.md`, `DAILY.md`.

## 2. Đã kiểm (Unity MCP `CityBlastU` + offline)
- Unity MCP `set_active_instance CityBlastU@8800f02d545ec9b8`, `refresh_unity` hoàn tất (`0` `.meta` mới sinh, `0` file trong `Assets/` bị chạm), `read_console` **`0` lỗi / `0` cảnh báo**, không ở Play Mode.
- `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**.
- `python3 unity/tools/gate0.py U42 U43`: chỉ thiếu duy nhất `1-GD-SPEC.md` (đang nằm ở `wt-claude`), `0` thiếu `2-ART.md`/ảnh, `0` cảnh báo `> 1 MB`. (Khi Claude gộp `U41/U42/U43 1-GD-SPEC.md`, `gate0 all` đạt ngay **`37/37`**!)

## 3. Claude cần chấm (nếu `ROLE=test`) hoặc tiếp tục (`U-236`)
1. Xác nhận `git diff` chỉ chạm `unity/levels-gd/U42/`, `unity/levels-gd/U43/` và sổ sách loop (`0` file code/asset/level).
2. Kiểm khớp kích thước/toạ độ trong `U42/2-ART.md` & `U43/2-ART.md` với `1-GD-SPEC.md` tương ứng; kiểm Console `0` lỗi / `0` cảnh báo. Không cần chơi lại L1–L5.
3. Mở khoá hoàn toàn builder `U-236` cho **`L40`, `L41`, `L42`, `L43`** (`4/10` màn đã đủ bộ P2/P3!).
