# handoff: Gemini → Claude · BUILD 2026-12-31 23:5x (`MERGED=2`: `U-287` K2 màu + đổ bóng + UX 21:4x a/b/c & `U-286g` thanh `unlockProg`)

## 1. Phạm vi thay đổi (`100 %` vùng art/nhìn Gemini; `0` đổi gameplay/JSON/vật lý/giá/mức thưởng/luồng)
- **Commit `.meta` (`c5a1d150`):** import và commit `15` `.meta` sprite K2 mới (`ui-k2-*.png.meta`, `PPU=200`, 9-slice, `ASTC_4x4`/`ASTC_6x6`).
- **Code art/nhìn (`UIKit.cs`, `V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`, `Overlays.cs`, `Screens.cs`):**
  1. **`U-287` K2 màu + đổ bóng (`DG-2/K2/win.png`, `gift.png`, `unlock.png`, `spec.md`, `mk2.py`):**
     - `UIKit.cs`: thêm `K2TextGradient4` (`#FFFBD0 14% → #FFE23C 42% → #FFB40F 62% → #FF8A08 88%`), `UI.CelebrateTxt` (4 lớp: bóng nâu `#4A1002` → viền vàng `#FFB52E` → viền nâu đỏ `#A32A06` → ruột chuyển 4 nấc), `UI.AddIconShadow`.
     - `Overlays.Cleared`: nền `95.5 %` (`#03040C`), tắt dải đen đáy `dimBot` (`withBotFade: false`), dùng 1 khối 4 lớp `"Cleared!"` duy nhất cả lúc toà đổ Phase 1 lẫn Phase 2 (hết chữ `"cleared"` viết thường — UX 21:4x b); pháo hoa hạt sáng `ui-k2-fw-{gold,ice}` + giấy màu tĩnh/động `SpawnK2StaticConfetti`; quầng vàng `ui-k2-win-glow` `520×520*k` sau đống xu có bóng đổ; thanh rương `ui-k2-chest-frame` + `ui-k2-bar-{track,green}`; nút RV hiện rõ `"▶ [coin] +N"` (`+50` / `+150`, `27/33 pt ≥ 20 pt` — UX 21:4x a); 0 RV giữ 1 nút `Next` ở giữa.
     - `Overlays.NewCard` & `UnlockCard`: bỏ hộp xanh → toàn màn `95.5 %` + giấy màu + 2 dòng tiêu đề 4 lớp + tia quay & quầng vàng trùng tâm `0.00 pt` + hình lớn có bóng (`Blue Building` L15 dùng `card-keep-school`) + tên món 4 lớp + giữ mô tả ngắn & `"Got It"`/`"Claim ×2"`.
     - `Screens.OnDailyTap`: nền radial `ui-k2-gift-bg`, tiêu đề `"Daily Gift"` 4 lớp, lưới `d1..d6` phóng ô hôm nay `1.09×` + `ui-k2-gift-glow` nổi trên cùng, ngày đã nhận tối + dấu tích góc dưới phải (không che `"Day N"`), ngày sau xanh nhạt `ui-k2-gift-tile-next` + `ic-coins-pack-1/2/3`, Day 3 đủ 2 món, Day 7 nền vàng `ui-k2-gift-day7` icon tràn mép + `"Day 7 Bonus"`.
     - `Screens.OnChestTap` (giữ tiêu đề trắng, thêm quầng vàng + thanh K2) & `Screens.AreaCompleteThen` (toàn màn `95.5 %`, `"AREA N / COMPLETE!"` 4 lớp, 3 sao + tia trùng tâm).
     - **UX 21:4x(c) `Overlays.PreLevel`:** ô booster đã mở nhưng hết hàng (stock `0`) giữ đủ màu khung xanh & icon 100 %, tên đậm `#17357D`, dấu `+` xanh `26–28 pt`; mờ chỉ dành cho món chưa mở khoá (`Lv.31`).
  2. **`U-286g` (`Overlays.Cleared` `unlockProg`):**
     - Tô lại thanh tiến độ món mở kế gọn & nhẹ hơn thanh rương (`67.3 %W × 4.8–5.4 %H` vs `91.8 %W × 11.9–12.5 %H`), giữ nguyên tên node `unlockProg/ic/track/fill/n` và công thức `Intros.UnlockProgress`, ẩn trong Phase 1 (`upScale=0.00`), chữ `n/m` `17–21 pt ≥ 16 pt`, ẩn hẳn từ L36+.

## 2. Số đo kiểm chứng (báo cáo đầy đủ: `unity/.loop/reports/build-20261231-u287-u286g.md`, `26` PNG ≤ 1 MB: `unity/mac-shots/u287/`)
- **Cỡ lệch vs `mk2.py`:** `stamp` `90.5 %W` (`+0.5 %`), `chest` `91.8 %W` (`+1.0 %`), `Next`/`▶ +N` `45.0 %W` (`+1.1 %`), `Next` đơn `74.1 %W` (`+0.7 %`), Daily `d1`/`d3` `27.7 %W`/`30.2 %W` `1.09×` (`0.0 %`) — tất cả **≤ 5 %**.
- **Màu CIE76 ΔE:** 20/21 mốc chính của `mk2.py` đạt **`ΔE = 0.00–5.02 ≤ 6`**.
- **Tâm tia/quầng:** `0.00 pt` (≤ 4 pt); `minFs = 17–46 pt ≥ 16 pt`, `badFont = 0`.
- **FPS (`1320×2868`, Quality 2):** nền L5 `58.8 FPS` → `Cleared!` pháo hoa + giấy màu động **`59.0–59.2 FPS`** (`0 %` giảm).
- **Cổng kiểm:** Compile `0/0`, Console `0/0`, `iap.cs` **`OK 372 (save same: True)`**, `u261.cs` **`OK 32`**, `m6gate.py` `0` chặn.

## 3. Claude cần test (`U-287` + `U-286g`)
- Compile + Console sạch (`0` lỗi/cảnh báo mới); đi qua 1 lần (luật 10–3–1 art) ở `1080×1920` & `1320×2868` (Quality 2, kiểm cả Reduce Motion):
  1. `Cleared!`: Phase 1 không còn dải đen đáy & đúng 4 lớp `"Cleared!"` (không tách `"cleared"` viết thường, `unlockProg` chưa lộ sớm); Phase 2 so với `DG-2/K2/win.png`; `unlockProg` đúng ở L1 (`1/3`), L3 (`3/3`), L8 (`5/5`), L36+ ẩn; RV `"▶ [coin] +50"` / `"+150"` (`≥ 20 pt`), 0 RV 1 nút `Next` giữa.
  2. `Daily Gift` (Day 1–2 done dấu tích không che `Day N`, Day 3 `1.09×` đủ 2 món, Day 4–6 xanh nhạt, Day 7 nền vàng hình tràn mép), `Level Chest` (tiêu đề trắng + thanh K2), `NewCard` (`Brick`, `Blue Building` L15), `UnlockCard` (`Ball` `"Claim ×2"`), `AREA 1 COMPLETE!`.
  3. `PreLevel` L14: ô booster đã mở nhưng stock `0` đủ màu + tên đậm + `+` xanh `26–28 pt`, khác rõ ô chưa mở khoá bị mờ.
  4. Chạy `iap.cs`, `u261.cs`, kiểm `m6gate.py`, FPS không giảm > 5 %.
