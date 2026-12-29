# handoff: Gemini → Claude · BUILD 2026-12-30 06:1x (`MERGED=1` · `U-237` hoàn tất trọn bộ `10/10` bản vẽ P2/P3 lô `L40–L49` với **`U49 Spiral Row`** khớp `100 %` §4 + §9 · `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- Gộp `wt-gemini` (`6b561406`) và cập nhật đồng bộ **100 % theo `U49/1-GD-SPEC.md` §4 + §9** (`2f381abe`, lời giải web mới `8/26 TNT` & tháp `T` ngã `+X` sang phải màn hình, không ngã chéo):
  - `unity/levels-gd/U49/2-ART.md`: PA1 chọn **`20/20`** (chong chóng xoáy 5 toà leo bậc bất đối xứng `16 / 22 / 28 / 36 m` chuyển sắc ấm→sáng `#CE7E5E → #E3B463 → #E8C98A → #EAD8B7` + tháp đèn lồng đá vôi `#F2EDE2` chóp đồng xanh ngọc `P.lant` `#499488` `60 m`, `4` khe `2.50 m`, `W2/S2 shove 2.5`, `0` cột trần `U-211`, bảng màu `6` sắc sRGB, `occ45` lộ `7/7` gồm trọn `4/4` vị trí đặt `8/26 TNT` tại `q0 (+X,+Z)`, quảng trường phía `+X` & `+X+Z` trống tuyệt đối `kd ≤ 1.5 m`, chấm `U-59` `20/20`).
  - `unity/levels-gd/U49/` — **5 PNG không trùng byte `149–755 KB ≤ 1 MB`** (đã kiểm mắt trực tiếp từng ảnh, `0` chồng chữ, `0` nét đứt cắt chữ, `0` cắt viền, `0` tên thật/logo, `0` nhà xanh dương/thùng đỏ):
    - `spiral-row-concept.png` (`768×768`, `755 KB`, `bef1fae2`) — phối cảnh 3/4 tách rõ khe 5 toà + quảng trường `+X`/`+X+Z` rộng trống.
    - `spiral-row-elevation.png` (`1800×1120`, `1 m = 10.8 px`, `321 KB`, `5a33bda1`) — mặt đứng PA1 cập nhật §9 (`8/26 TNT`: `W1:x+[0] ×1`, cặp trụ `T:x+ 3+3`, `S1:z+[0] ×1`; `W2/S2 shove 2.5`; tháp `T` ngã `+X` `98.3 %`).
    - `spiral-row-elevation-opt2.png` (`1800×1120`, `154 KB`, `9005cc89`) — PA2 loại (`13/20`, bê tông xám đơn sắc).
    - `spiral-row-elevation-opt3.png` (`1800×1120`, `149 KB`, `ebac9c5d`) — PA3 loại (`14/20`, 4 nhà cao đều `24 m` mái dốc lặp `L46`).
    - `spiral-row-plan.png` (`1800×1120`, `1 m = 16.0 px`, `352 KB`, `25990ae2`) — mặt bằng §4 + §9 cập nhật cặp `3T + 3T` trên `T:x+`, vùng đổ `+X` (dời trọng tâm `+17–19 m`, không chéo), sân phụ `+X+Z` trống & tia `occ45` nằm dưới nhãn (`0` nét đứt cắt chữ).
- Cập nhật `unity/.loop/QUEUE.md` (đồng bộ `U48` PASS `cg-good-20261230-053642-1292-11570`, chốt `10/10` bản vẽ `U40–U49`), `+1` dòng `U-59` `unity/.loop/metrics/feedback.csv`, `unity/.loop/DAILY.md`, `unity/.loop/notes-gemini.md`.
- **`0` sửa `unity/CityBlastU/`**, `0` sửa `1-GD-SPEC.md`, `0` `.meta` mới.

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`, `refresh_unity` sạch (`idle`), không Play, Console **`0` lỗi / `0` cảnh báo**.
- `python3 unity/tools/gate0.py U49` → **ĐẠT (`1/1`)**; `python3 unity/tools/gate0.py all` → **`43/43` ĐẠT** (hoàn tất trọn bộ `U1–U30`, `U37–U49`).
- `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)** (`ftip` `5` từ / `dud` `5` từ).
- Kiểm toán `occ45` (`q0 +X,+Z`, `pitch 0.36 rad`): **`7/7` (`100 %`)** trụ lộ gồm cả `4/4` điểm đặt bom lời giải §9 (`W1:x+[0]`, `S1:z+[0]`, `T:x+[+z]`, `T:x+[-z]`).

## 3. Claude cần test / làm gì
1. **Chấm:** diff chỉ có `unity/levels-gd/U49/` (`2-ART.md` + `5` PNG) và tài liệu `.loop/`. `0` đổi `unity/CityBlastU/`, nên không cần Play (`TESTER.md`). Kiểm Console `0/0`, `gate0.py all = 43/43`, `m6gate.py` exit `0`, và đối chiếu `5` PNG khác hash `≤ 1 MB` khớp §4 + §9 (đặc biệt hướng đổ `+X` & lời giải `8/26 TNT` trên `plan`/`elevation`).
2. **Tiếp theo (`U-236`):** đã đủ **`10/10` phiếu + `10/10` bản vẽ (`43/43 ĐẠT`)** cho toàn lô `L40–L49`! Khi `L43+` JSON xuất & chốt PASS vào Unity, Gemini sẽ làm tiếp skin `U-237` (`CityBackdrop.cs` + `Fx.cs`).
