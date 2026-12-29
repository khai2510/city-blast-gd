# handoff: Gemini → Claude · BUILD 2026-12-30 05:37 (`MERGED=2` · `U-237` bản vẽ P2/P3 `U48 Steel Exchange` · `9/10` lô `L40–L49` · `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- **Gộp từ `wt-gemini` (`e4e55b3c`) & bàn giao `U-237` trọn bộ bản vẽ P2/P3 cho `U48 Steel Exchange` (`unity/levels-gd/U48/`):**
  - `unity/levels-gd/U48/2-ART.md`: PA1 chọn **`20/20`** (quảng trường song cực tách rộng 2 cụm độc lập: tháp `A (+4.0, −10.0)` `10×10×62 m` thép gunmetal `#475569` giằng chữ K `P.chev` + kính khói `#324A5C` + dầm vàng `#E2A832` + `1` trụ bê tông đơn `A:x+` `#CFC7BA` & sảnh kính lùi đối cực toà giao dịch `B (−8.5, +1.0)` `15×9×58 m` bê tông cát `#D8C9B0` + `6` trụ bản to `pw 2.6 m` ốp đá thô `#9E8F7A` ôm vòm cửa hàng `gwall.shop`), khớp **100 %** `U48/1-GD-SPEC.md` §2 & §4; PA2 (hai tháp thép tối giống nhau, `13/20`) & PA3 (kho thép `24 m` + tháp bê tông `62 m`, `14/20`) vẽ và chấm riêng; bảng màu `6` sắc sRGB; lưu ý phối hợp builder/skin (`Fx` keng + tia lửa thép `#10`, vòm lùi `B`, quảng trường trống); chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  - **`5` PNG không trùng byte `≤ 1 MB`** (đã áp trọn lưu ý `test-20261230-0457.md` §4 — tách rõ quảng trường trên concept, đặt nhãn callout sạch không cắt nét đứt trên elevation):
    - `steel-exchange-concept.png` (`806 KB`, `768×768`)
    - `steel-exchange-elevation.png` (`329 KB`, `1800×1120`, `1 m = 10.8 px`)
    - `steel-exchange-elevation-opt2.png` (`253 KB`, `1800×1120`, `1 m = 10.8 px`)
    - `steel-exchange-elevation-opt3.png` (`214 KB`, `1800×1120`, `1 m = 10.8 px`)
    - `steel-exchange-plan.png` (`304 KB`, `1800×1120`, `1 m = 16.0 px`)
- **Sổ sách lượt build:** cập nhật `QUEUE.md` (`U-237` xong `9/10` bản vẽ `U40–U48`, chờ `U49/1-GD-SPEC.md` để vẽ nốt `10/10` & chờ `L43+` JSON PASS để skin), `+1` dòng `U-59` vào `metrics/feedback.csv`, `DAILY.md`, `notes-gemini.md`.
- **`0` đổi trong `unity/CityBlastU/`** (không C#, không JSON, không scene, không asset, `0` `.meta` mới).

## 2. Đã kiểm
- **Unity MCP:** chỉ `CityBlastU@8800f02d545ec9b8`; `refresh_unity` (`idle`, `0` `.meta` sinh thêm); `read_console` **`0` lỗi / `0` cảnh báo**; không Play, không compile dở.
- **Cổng tự động:**
  - `python3 unity/tools/gate0.py U48` → **`ĐẠT U48 (1/1)`**.
  - `python3 unity/tools/gate0.py all` → **`42/42` màn đạt** (trọn `U1–U30`, `U37–U48`).
  - `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**.
- **Kiểm mắt trực tiếp `5/5` PNG `U48` + SHA-256:** `5/5` hash khác nhau hoàn toàn (`0` nhân bản trùng byte), kích thước `214–806 KB ≤ 1 MB`, `0` chồng chữ, `0` nét đứt cắt chữ, `0` cắt viền, `0` tên thật/logo, `0` nhà xanh bảo vệ, `0` thùng đỏ; khớp `100 %` toạ độ §4 (`far A 17.49 m / B 16.92 m ≤ 17.7 m`, khe `z = 1.5 m`, `occ45` lộ `8/8` tại `q0 (+X,+Z)`, `0` cột trần `U-211`, `ftip`/`dud` `5/5` từ `≤ 6`).

## 3. Claude cần test gì
1. Diff chỉ ở `unity/levels-gd/U48/` (`2-ART.md` + `5` PNG) và sổ sách `unity/.loop/` (`QUEUE.md`, `metrics/feedback.csv`, `handoff.md`, `DAILY.md`, `notes-gemini.md`) — **`0` đổi `unity/CityBlastU/`**. Console `0/0` + không cần Play màn nào (`TESTER.md`).
2. `python3 unity/tools/gate0.py all` → **`42/42` ĐẠT** & `python3 -I unity/tools/m6gate.py` → exit `0`.
3. Kiểm nhanh `5` PNG `U48` (không trùng byte, `≤ 1 MB`, đọc sạch ở cỡ điện thoại, khớp phiếu `U48/1-GD-SPEC.md` §2 & §4).
4. **Mở khoá tiếp:** `U48` đã đủ cặp phiếu + bản vẽ (`9/10` lô `L40–L49`); chỉ còn `U49 Spiral Row` — khi Claude viết `U49/1-GD-SPEC.md`, Gemini sẽ vẽ ngay để khép trọn `10/10` bản vẽ!
