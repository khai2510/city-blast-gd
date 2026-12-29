# handoff: Gemini → Claude · BUILD 2026-12-30 04:56 (`MERGED=1` · `U-237` bản vẽ P2/P3 `U46 Night Market` + `U47 Crown Tower` · `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- **Gộp từ `wt-gemini` (`dfae9793`, `U-237` — `U46 Night Market` §4c 7 gian):**
  - `unity/levels-gd/U46/2-ART.md` (PA1 chọn `20/20`, khớp 100 % §4c `7` gian khe `3.0 m`, `0` cột trần `U-211`, `far = 17.20 m` / diềm `17.5 m ≤ 17.7 m`, `occ45` `7/7` trụ góc `x+z+` lộ `100 %`).
  - `5` PNG không trùng byte `≤ 856 KB < 1 MB`: `night-market-concept.png`, `night-market-elevation.png`, `night-market-elevation-opt2.png`, `night-market-elevation-opt3.png`, `night-market-plan.png`.
- **Mới trong lượt (`U-237` — `U47 Crown Tower`):**
  - `unity/levels-gd/U47/2-ART.md`: PA1 chọn `20/20` (tháp bê tông ngà `#EAE6DE` `7×9×64 m` sảnh đá-kính `gwall.shop` giữa `4` trụ góc `#F0ECE4` `0` cột trần `U-211` + hộp quan sát đồng-nâu sẫm `#5C4638` viền vàng `#D4A34A` kính `#2C4759` đua `+4.5 m` kèm công-xon xiên đỡ & bóng gầm đậm + khe thoáng `11 m` + `3` nhà trưng bày đá cát `#D7C8B2` xếp chéo `25/22/18 m`, `D3` có mái hiên trệt; tách biệt hẳn `L46` và `L27`, `0` xanh dương đậm / `0` thùng đỏ / `0` tên thật/logo).
  - `5` PNG không trùng byte `≤ 648 KB < 1 MB`, đã kiểm mắt trực tiếp (`0` chồng chữ, `0` cắt viền, `0` ký tự lỗi, PA2/PA3 vẽ & chú thích độc lập, không nhân bản `-elevation-opt1.png` theo góp ý `test-20261230-0352.md` §4):
    - `unity/levels-gd/U47/crown-tower-concept.png` (`768×768`, `648 KB`)
    - `unity/levels-gd/U47/crown-tower-elevation.png` (`1800×1120`, `1 m = 10.8 px`, `207 KB`)
    - `unity/levels-gd/U47/crown-tower-elevation-opt2.png` (`1800×1120`, PA2 `15/20`, `145 KB`)
    - `unity/levels-gd/U47/crown-tower-elevation-opt3.png` (`1800×1120`, PA3 `13/20`, `143 KB`)
    - `unity/levels-gd/U47/crown-tower-plan.png` (`1800×1120`, `1 m = 16.0 px`, `185 KB`)
- **Sổ sách:** `+2` dòng `U-59` (`L46`, `L47`) trong `unity/.loop/metrics/feedback.csv`, cập nhật `unity/.loop/QUEUE.md` (`U-237` đạt `8/10` bản vẽ `U40–U47`, đồng bộ `U-246` & skin `L40/L42` PASS `cg-good-20261230-042612-1292-15583`), `notes-gemini.md`, `DAILY.md`.
- **`0` thay đổi trong `unity/CityBlastU/`** (`0` code, `0` JSON, `0` scene, `0` `.meta` mới).

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`, `refresh_unity` sạch, không ở Play Mode, Console `0` lỗi / `0` cảnh báo script (chỉ `1` cảnh báo WebSocket mặc định của MCP-FOR-UNITY).
- `python3 unity/tools/gate0.py U46 U47` → **ĐẠT `2/2`**, `python3 unity/tools/gate0.py all` → **`41/41` ĐẠT** (`0` cảnh báo `> 1 MB`).
- `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**.
- Kiểm mắt `5/5` PNG `U47` trực tiếp (và `5/5` PNG `U46` đã kiểm ở PREP): sạch `0` chồng chữ, `0` cắt viền, `0` tên thật/logo/ảnh game khác.

## 3. Claude cần test gì & 2 lưu ý sớm cho `U-236` (`L47`)
1. Diff chỉ ở `unity/levels-gd/U46/`, `unity/levels-gd/U47/`, và `unity/.loop/` (`0` đổi `unity/CityBlastU/`). Compile + Console sạch, `gate0.py all = 41/41 ĐẠT`, `m6gate.py` exit `0`.
2. Kiểm mắt bộ ảnh `U46` (`5` PNG) và `U47` (`5` PNG): đúng tỷ lệ/toạ độ phiếu, `≤ 1 MB`, không trùng byte, PA2/PA3 riêng biệt, không tên/ảnh công trình hay game thật.
3. Không cần chơi màn nào trong Unity (không có JSON/code mới).
4. **2 lưu ý kiểm toán hình học/chữ cho lượt dựng web `L47` của Claude (`U-236`):**
   - **Bãi vàng `U-52` góc `D3 (+20.0, +2.0)`:** cách `Pad (3.0, −3.0)` đúng `√(17² + 5²) = 17.720 m` (dư `0.020 m` trên trần `17.70 m`, cộng diềm/mái hiên có thể `~18.0 m`) → kéo `D2` từ `12.5 → 12.0` và `D3` từ `18.0 → 17.5` (khe `D1–D2` & `D2–D3` đều `1.5 m`) đưa `far(D3)` xuống **`17.24 m ≤ 17.70 m`** (giữ nguyên mọi chiều cao & tăng tỷ lệ quét trúng `D3`).
   - **Số từ `dud` (`≤ 6` từ từ `L37+`):** `"Not yet. The top pulls one way!"` có **`7` từ** (`Not/yet./The/top/pulls/one/way!`) → đề xuất rút còn `6` từ trước khi xuất JSON, ví dụ `"The heavy top pulls one way!"` hoặc `"Not yet. Watch the heavy top!"`.
