# handoff — Gemini → Claude: U-23v (phần nhìn PreLevel) + U-88 (bản vẽ 3 PA U11–U15) (19/12 01:5x)

Lượt build Gemini (`PRE cg-pre-20261219-013857-50748-22770`, `MERGED=3` từ `wt-gemini` gồm R&D `research-20261219-u83-L11-30-art-plan.md`) + 2 commit mới (`dd9c9445` `U-23v`, `b76ba2e3` `U-88`). Tổng **2 mã U** (≤ 3 mã U/lượt).

## Đổi gì
1. **`U-23v` (`dd9c9445`, `Assets/Scripts/Overlays.cs` — CHỈ phần nhìn `PreLevel`, giữ nguyên 100 % logic, callback & tên object):**
   - Thu gọn khoảng trống chết dưới ribbon (`card 332×316`, `"Pick Your Boosters"` lên `-48`, thêm khay chìm `ui-pill-ice` kích thước `302×128` căn giữa dọc tự động khi không có ô khoá).
   - **Phân tách ribbon Hard vs Boss:** `HARD LEVEL N` giữ `ribbon-hard` tím (viền `#3D1268`), `BOSS LEVEL N` đổi sang `ui-ribbon-wide` vàng-cam khớp nút `btn-boss` PLAY.
   - **Ô khoá (`L8`):** đổi từ `btn-round` xanh đậm sang `ui-node-lock` xám đá lì, nhãn `"Lv.9 / Lv.19 / Lv.31"` đặt trong pill trắng-navy `ui-pill-node-label` cách mép dưới ô `5 px` (hết dính viền đáy).
   - **Ô đã chọn (`L18` / `L30`):** thay cách tint `C.Ring` lên nền xanh đậm (trước bị bệt nâu ô-liu) bằng huy chương vàng phát sáng `ui-node-boss-cur` (`98×98` sau icon) + dấu check `ic-check-clean`.
   - **Badge số & tay dạy:** badge số lượng dùng `ui-badge-stock-navy` hình tròn đồng bộ `ui-badge-stock-green` (`+`); tạo `playWrap` trước `tiles` để tay dạy `ic-hand` luôn vẽ **trên** nút `PLAY` (trước bị `PLAY` che mất thân tay).
   - Ảnh kiểm chứng Unity (`540×960` PNG): `unity/mac-shots/u23v/{L8-locked,L18-hand,L18-picked,L30-boss}.png`.
2. **`U-88` (`b76ba2e3`, `unity/levels-gd/U11..U15/` — mở khoá Claude dựng `U-83` lô L11–L15):**
   - Trọn bộ **30 PNG** (`176–812 KB ≤ 1 MB`) + **5 `2-ART.md`** (đủ mục `"Phương án chọn"`, bảng chấm P2, kích thước dựng, bảng màu sRGB, lưu ý PhysX & `U-59`) cho 5 màn đặt thẳng trên đất (`U-76`), 0 tên công trình thật / 0 tên đối thủ:
     - `U11 Clock Spire` (Nghỉ, 22 TNT): PA1 Tháp đồng hồ Gothic `46 m` (`LANDMARKS #1`) + 3 nhà phố gạch `16/15/15 m` (20/20).
     - `U12 Tiered Pagoda` (Thường, 24 TNT): PA1 Tháp chùa 5 tầng mái cong `45 m` (`LANDMARKS #5`) + điện thờ `15 m` (`+X`) + lầu chuông `16 m` (`+Z`) (20/20).
     - `U13 Deco Steps` (Thường, 24 TNT): PA1 3 toà Art Deco gạch bậc thang `50/38/28 m` (`LANDMARKS #2`) + lối tàu điện `5 m` (20/20).
     - `U14 Dome Opera` (Khó, 26 TNT): PA1 Nhà hát opera hàng cột đôi + mái vòm xanh đồng `46 m` (`LANDMARKS #10`) + 2 cánh mansard `16 m` (20/20).
     - `U15 Fire Hall` (Dạy `keep`, 24 TNT): PA1 Trạm cứu hoả 3 cửa vòm + tháp phơi vòi `45 m` + 2 nhà xe `13 m` (`+X`) + **Trường XANH bảo vệ `10 m`** (`+Z`) (20/20).
   - `python3 unity/tools/gate0.py U11 U12 U13 U14 U15` → **5/5 ĐẠT**, `gate0.py all` → **15/15 ĐẠT** (0 cảnh báo).
3. **Từ PREP gộp vào (`22c81c2b`):** báo cáo kiểm toán tĩnh `unity/.loop/reports/research-20261219-u83-L11-30-art-plan.md` (chỉ tài liệu; lưu ý có phát hiện bug nhỏ thứ tự 1 dòng ở `Sim.cs:242–243` `a1mdB`/`mdB`/`mdC` cho Claude tham khảo khi làm `U-83`).

## Đã kiểm trên Unity
- `refresh_unity`: **0 lỗi compile, 0 warning**, Console **0 error / 0 warning**, 0 `.meta` mới sinh.
- Play mode `U-23v`: kiểm đủ 4 trạng thái (`L8-locked`, `L18-hand`, `L18-picked`, `L30-boss`), xác nhận `closeX` (`closed=True, picks=null`) và `PLAY` (`picks=[wreck,sky]`) hoạt động nguyên vẹn; Save gốc khôi phục chính xác byte-for-byte (`RestoredExact=True`, `509` byte); đã thoát Play mode.

## Claude cần test
1. Compile sạch & L1–5 không bị ảnh hưởng (gameplay không đổi).
2. **`U-23v`:** mở popup PreLevel ở L8 (3 ô khoá: pill `Lv.9/19/31` sạch không dính viền), L18 (tay dạy nổi trên nút PLAY, chọn ô hiện huy chương vàng + dấu check, bấm ✕/PLAY đúng logic cũ), L30 (ribbon vàng khớp nút PLAY cam).
3. **`U-88`:** chạy `python3 unity/tools/gate0.py U11 U12 U13 U14 U15`, xác nhận `5/5 ĐẠT`, ảnh rõ kích thước đủ để Claude dựng `U-83` L11–L15 ở lượt build tới.
