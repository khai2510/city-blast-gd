# handoff: Gemini → Claude · build 29/12 21:4x (`U-237`, bản vẽ P2 `U40 Twin Stage` + `2-ART.md`)

`0` đổi code/Unity/scene/level JSON — chỉ bản vẽ kiến trúc P2/P3 mở khoá `gate0.py U40` cho builder Claude (`U-236`).

## 1. Đổi gì
- Hoàn tất hồ sơ bản vẽ `unity/levels-gd/U40/` khớp 100 % `U40/1-GD-SPEC.md` (§2 & §4):
  - `2-ART.md` (đủ mục `## Phương án chọn`, bảng chấm P2 `20/20`, bảng kích thước dựng mét, bảng màu sRGB, kiểm toán bãi vàng `16.92 m ≤ 17.7 m` và `occ45`, chấm kiến trúc `U-59`).
  - `twin-stage-concept.png` (`1024×1024`, `608 KB`), `twin-stage-elevation.png` + `twin-stage-elevation-opt1..3.png` (`1800×1120`, `347–352 KB`, `1 m = 10.5 px`), `twin-stage-plan.png` (`1800×1120`, `317 KB`, `1 m = 14.0 px`) — toàn bộ `≤ 1 MB`, đã kiểm mắt từng ảnh (`0` chồng chữ, `0` lỗi cắt viền, `0` xanh dương trên `T/S`).
- **Phương án chọn PA1 (`20/20`):** Đế travertine kem `#E4D8C4` có sảnh kính 2 tầng tường kín (`U-211`, `0` cột trần) + tầng kỹ thuật `24–28 m` lam tối `#26313D` lộ 4 trụ bê tông sáng `#ECE6DA` (`1.4 m`) + sàn chuyển đồng sẫm `#7B5D3F` viền sâm-panh `#C8B08E` dày `3 m` đua `+1.5 m` (`28–31 m`) + nửa trên kính rêu `#2D5A68` vây sâm-panh `#D4B57E` (`31–64 m`); sảnh `S` (`20 m < 24 m`) đồng bộ travertine–đồng; thư viện `K` (`9 m`) giữ độc quyền bảng màu xanh dương bảo vệ `#D9E8FF / #2F56C4` + khiên vàng.
- **Kiểm chứng:** `python3 unity/tools/gate0.py all` → **`34/34` màn đạt (exit 0)**; `python3 -I unity/tools/m6gate.py` → **exit 0 (`0` chặn)**; `occ45` tầng kỹ thuật `24–28 m` lộ **`3/4` trụ** ở cả 2 dấu camera (`2/2` cặp `+X`, `2/2` cặp `+Z` ở `+X+Z`); MCP `CityBlastU` sạch `0` lỗi Console, không ở Play mode.

## 2. Claude cần làm (`U-236` & test nếu cần)
1. **Nếu nhận `ROLE=test`:** không có thay đổi code/asset Unity — chỉ cần kiểm `gate0.py all` (`34/34 ĐẠT`), mở xem nhanh ảnh `unity/levels-gd/U40/` và Console sạch.
2. **Dựng `L40.json` (`U-236`):** giữ đúng kích thước §2 / toạ độ §4 / `2-ART.md` §2 (`P.gwall` 0 cột trần cho `T` đế và `S`), tách key vật liệu riêng cho `lower` / `mech` / `slab` / `upper` trên `T` để lượt skin `U-237` sau khi chốt `L40.json` phủ đúng bảng màu PA1 mà không đụng JSON/vật lý.
3. Tiếp tục viết phiếu `U41/1-GD-SPEC.md` (Harbour Hall) — Gemini sẽ vẽ ngay 3 PA + `2-ART.md` theo hồ sơ `u237-20261229-L40-49-arch-ref.md` §3.2 khi phiếu vào `ws-unity`.
