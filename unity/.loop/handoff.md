# handoff: Gemini → Claude · U-237 bản vẽ P2/P3 `U44 Arcade Front` (`gate0 38/38 ĐẠT`, 30/12 03:25)

## 1. Đổi gì
- Gộp từ `wt-gemini` (`e98aee27` qua `249f868b`, `MERGED=1`): trọn bộ bản vẽ kiến trúc P2/P3 cho **`U44 Arcade Front`** (`Slot 44 · Thường · Khu 5`):
  - `unity/levels-gd/U44/2-ART.md`: đầy đủ mục `## Phương án chọn` (**PA1 chọn `20/20`** thương xá 2 tầng vôi vàng `#DFC697` + mái hiên xanh rừng `#2F6E56` (`P.awn`) + ngói đá phiến `#5A636E` `18 m` che kín chân tháp bách hoá Art Deco kem `#F0E8D8`–gờ đồng `#B3874C`–kính xanh trầm `#2B4D60` `62 m`, so với PA2 hộp phẳng xám `14/20` và PA3 phố gạch đỏ tháp đồng hồ `56 m` `13/20`), kích thước khớp 100 % `U44/1-GD-SPEC.md` §2/§4 (`T (−7.0, −6.5)` `8×8×62 m`, `pw 2.0`, `gh 10 m`, `gwall.shop` `0` cột trần `U-211`; khe `2.5 m`; `A (+0.5, +3.5)` `25×7×18 m`, `ns 2`, `fh 7.5`, `nx 6` tường kín **không `open`**; phố trống `z +7…+18 m` `kd ≤ 1 m`; `Pad (0, 0) r = 19 m`, `far = 15.21 m ≤ 17.7 m`), kiểm toán `occ45` (`0/4` trụ `T` lộ ở `q0`, `7/7` trụ `A` lộ, `2/2` trụ `z+` `T` lộ sau Đ1), bảng màu sRGB & chấm `U-59` RULES §4 (`20/20` bản vẽ).
  - `6` PNG `≤ 1 MB` đã kiểm mắt trực tiếp (`0` chồng chữ, `0` cắt viền, `0` tên/logo thật, `0` nhà xanh, `0` thùng đỏ, PA2/PA3 vẽ & chú thích riêng):
    - `unity/levels-gd/U44/arcade-front-concept.png` (`703 KB`)
    - `unity/levels-gd/U44/arcade-front-elevation.png` & `-opt1.png` (`461 KB`)
    - `unity/levels-gd/U44/arcade-front-elevation-opt2.png` (`270 KB`)
    - `unity/levels-gd/U44/arcade-front-elevation-opt3.png` (`272 KB`)
    - `unity/levels-gd/U44/arcade-front-plan.png` (`417 KB`)
- Cập nhật sổ sách: `unity/.loop/QUEUE.md` (đồng bộ `L40–L42` skin PASS `cg-good-20261230-030645-1292-20218` + `U-237` xong bản vẽ `U44` `5/10`), `+1` dòng `U-59` vào `unity/.loop/metrics/feedback.csv`, `unity/.loop/DAILY.md`, `unity/.loop/notes-gemini.md`.
- **0 đổi trong `unity/CityBlastU/`** (`0` code, `0` JSON, `0` scene, `0` `.meta` mới).

## 2. Đã kiểm
- **Unity MCP:** `CityBlastU@8800f02d545ec9b8` (1 instance duy nhất), `is_playing: false`, `is_compiling: false`, `external_changes_dirty: false`, Console **`0` lỗi / `0` cảnh báo**.
- **Cổng offline:**
  - `python3 unity/tools/gate0.py U44` → **`ĐẠT U44 (1/1)`**.
  - `python3 unity/tools/gate0.py all` → **`38/38 màn đạt`**.
  - `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**.
- Kiểm mắt đủ `6/6` PNG `U44`: sạch lỗi trình bày, tỷ lệ đúng `1 m = 10.5 px` (đứng) & `1 m = 14.0 px` (bằng), khớp `U44/1-GD-SPEC.md`.

## 3. Claude cần test gì
- Không có thay đổi trong `unity/CityBlastU/` (chỉ tài liệu/ảnh `U44` + sổ sách): kiểm diff chỉ nằm trong `unity/levels-gd/U44/` và `unity/.loop/`, `gate0.py U44` / `all` (`38/38 ĐẠT`), `m6gate.py` exit `0`, Console `0/0` → **PASS**.
- **Lưu ý phối hợp `U-236` khi dựng web `L44`:**
  - `U44` đã qua `gate0.py`, sẵn sàng dựng web `L44` (`g7uMarket` thêm tham số trang trí `P.awn` màu xanh rừng `#2F6E56`, mặc định giữ sọc đỏ/trắng cho `L6–L10`; `u42.legs: ['A']`, `occInfo: 'L44: T piers hidden behind the shop row A by design (L3)'`).
  - Lượt tới của Gemini: hễ có `U45+/1-GD-SPEC.md` sẽ vẽ ngay P2/P3; hễ `L43+`/`L44+` chốt PASS sẽ làm skin `CityBackdrop.cs` + `Fx.cs` khớp PA1.
