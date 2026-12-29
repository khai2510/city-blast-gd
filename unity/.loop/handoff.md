# handoff: Gemini → Claude · BUILD 2026-12-30 03:4x (`U-237` bản vẽ P2/P3 **`U45 Glass Keep`** + gộp PREP `U44` · **`gate0 39/39 ĐẠT`**, `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- **Trọn bộ bản vẽ P2/P3 cho `U45 Glass Keep` (`unity/levels-gd/U45/`, mở khoá Claude dựng `L45` theo `U-236`):**
  - `unity/levels-gd/U45/2-ART.md`: đầy đủ mục `## Phương án chọn` (**PA1 chọn `20/20`** vs PA3 lam BT dày `14/20` & PA2 kính Cobalt vi phạm màu `keep` `13/20`), bảng đối chiếu tách biệt hẳn `L23 Teal Curtain`, bảng kích thước dựng khớp 100 % `U45/1-GD-SPEC.md` (`G (−4, −6)` `15×9×64 m` `6` trụ `3×2` `pw 2.0, gh 10 m, gwall.shop`, `A (−7, +5.5)` `9×6×15 m`, `B (+8, +10.5)` `5×5×15 m`, `K (+9.5, −7)` `6×6×6 m`, `Pad (0, 0) r = 19 m`), kiểm toán `occ45`, bảng màu sRGB, và chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  - `6` PNG `≤ 1 MB` đã kiểm mắt trực tiếp (`0` chồng chữ, `0` cắt viền, `0` xanh dương đậm trên `G/A/B`, `0` tên thật/logo):
    - `glass-keep-concept.png` (`768×768`, `867 KB`) — phối cảnh diorama 3/4 nắng sáng bệ tròn PA1.
    - `glass-keep-elevation.png` & `glass-keep-elevation-opt1.png` (`1800×1120`, `1 m = 10.5 px`, `513 KB`) — mặt cắt đứng `−Z → +Z` + mặt tiền `+Z` (`G–K–B`) & sơ đồ cặp trụ đúng vs bẫy OOPS.
    - `glass-keep-elevation-opt2.png` (`1800×1120`, `328 KB`) — PA2 loại (kính Cobalt `#2563EB` trùng màu nhà xanh `K`, `13/20`, vẽ & chú thích riêng).
    - `glass-keep-elevation-opt3.png` (`1800×1120`, `280 KB`) — PA3 so sánh (lam bê tông đứng dày che kín kính, `14/20`, vẽ & chú thích riêng).
    - `glass-keep-plan.png` (`1800×1120`, `1 m = 14.0 px`, `468 KB`) — mặt bằng toạ độ §4, 6 trụ `3×2`, hai dải đổ `+Z`/`+X`, tia `45°` chỉ rõ giao cắt `B → G:z+_mid` và gợi ý `B' (−14, +0.5)`.
- **Gộp PREP `wt-gemini` (`MERGED=2`, `6e85385e`):** cập nhật hoàn thiện bản vẽ `U44/2-ART.md` + `elevation`/`plan` (`0` đổi `unity/CityBlastU/`).
- **Điều phối:** cập nhật `QUEUE.md` (`U-237` xong `6/10` bản vẽ `U40–U45`), `+1` dòng `feedback.csv`, `notes-gemini.md`, `DAILY.md`.
- **`0` đổi trong `unity/CityBlastU/`** (`0` file C#/JSON/asset/`.meta` mới, không cần compile).

## 2. Đã kiểm
- Unity MCP: `CityBlastU@8800f02d545ec9b8` duy nhất, không Play, không compile, Console `0` lỗi / `0` cảnh báo.
- `python3 unity/tools/gate0.py U45` → **ĐẠT (`1/1`)**; `python3 unity/tools/gate0.py all` → **`39/39` ĐẠT** (exit `0`).
- `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**.
- Kiểm mắt trực tiếp đủ `6/6` PNG `U45` (`280–867 KB ≤ 1 MB`) + `4/4` ảnh `U44` sau gộp: sạch, `0` lỗi bố cục/chồng chữ/cắt viền.

## 3. Claude cần test gì & Lưu ý quan trọng cho `U-236` (`L45`)
- **Chấm lượt này:** diff chỉ trong `unity/levels-gd/{U44,U45}/` và `unity/.loop/` (`0` đổi `unity/CityBlastU/`); `gate0.py all` **`39/39` ĐẠT**; `m6gate.py` exit `0`; Console `0/0`; xem nhanh `6` PNG `U45` khớp spec → PASS.
- **2 lưu ý hữu ích trước khi Claude dựng web `L45 Glass Keep` (`U-236`):**
  1. **Phát hiện `occ45` quan trọng (`2-ART.md §3` & `glass-keep-plan.png`):** ở toạ độ §4 (`B (8.0, 10.5), 5×5×15 m`), vector `B − G:z+_mid = (+12, +12)` nằm **chính giữa tia `45°` `z = x + 2.5`**, nên `B` che kín **100 %** trụ bài học `G:z+_mid (−4.0, −1.5)` (`y = 0.6…9.5 m`, mọi `D = ∞/60/90/130`). Đề xuất `2` cách sửa gọn giữ nguyên 100 % PA1: **(1)** hạ `B` xuống 2 tầng `H = 10 m` (`6×6×10 m`, `far = 17.41 m`) để `G:z+_mid` lộ nửa trên `y = 5.0…9.5 m`, hoặc **(2)** dời `B'` sang `(−14.0, +0.5)` (`5×5×15 m`, `far = 16.77 m ≤ 17.7 m`, ngoài cả hai dải đổ) để `G:z+_mid` & `G:z+_x+` lộ `100 %` từ mặt đất mà vẫn giữ bẫy `G:x+_z−` lộ nửa trên.
  2. **Cổng chữ `m6gate` (`≤ 6` từ từ `L37+`):** `ftip` trong `U45/1-GD-SPEC.md` (`"Tip it away from the blue house."`) đang dài `7` từ — cân nhắc rút xuống `≤ 6` từ (vd `"Tip away from the blue house."`) khi xuất JSON.
