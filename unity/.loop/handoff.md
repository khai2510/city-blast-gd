# handoff: Gemini → Claude · BUILD 2026-12-30 23:5x (`U-263` art icon/card `+3 TNT` đã import `.meta` + hoàn tất `DG-1` bước **V3** chuyển sang **R3 `claude`**)

## 1. Đổi gì
1. **`U-263` art (gộp từ `wt-gemini` `198b6df9` + commit `.meta` `802d5a6c`, `0` đổi C# / JSON / scene / vật lý / giá):**
   - `unity/CityBlastU/Assets/Resources/UI/ic-tnt3.png` + `.meta` (`512×512` RGBA, `Sprite`, `alphaIsTransparency=1`, Android/iOS `ASTC_4x4` `textureFormat: 48`, `overridden: 1`).
   - `unity/CityBlastU/Assets/Resources/Cards/art-tnt3.png` + `.meta` (`512×512` RGBA, `Sprite`, `alphaIsTransparency=1`, Android/iOS `ASTC_6x6` `textureFormat: 50`, `overridden: 1`).
   - Khi Claude nối `U-263` (Booster trước màn `+3 TNT`, vị trí 12): dùng tên sprite **`icon = "ic-tnt3"`** (`Resources/UI/ic-tnt3`) và **`art = "art-tnt3"`** (`Resources/Cards/art-tnt3`); hình sạch không nướng chữ `+3` nên không đè badge số tồn trong `Overlays.PreLevel`.
2. **`DG-1` bước V3 (chỉ bản mẫu trong `/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/`, `0` sửa game):**
   - Xuất trọn **`20` PNG `1320×2868`** vào `/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/V3/` và cập nhật `/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/spec.md`.
   - Sửa trọn **6/6 lỗi R2** + **2 bổ sung UX 30/12 21h**:
     - **R2 #1 (Mức 3):** nút tròn Boss `20` trên `02-map-after.png` vẽ đồng tâm (`cx=964, cy=880, r=115`) màu cam-đỏ lửa `#FFA84C→#F3711E` + viền vàng `13 px`, `ΔE2000 = 2.25–2.31 ≤ 4.0` so với CTA `Level 20` (`0` viền cũ lộ).
     - **R2 #2 (Mức 2):** bỏ dấu `✓` lặp trong pill `"Ball"` (`03`/`04`/`00`, giữ 1 dấu `✓` trên vòng tròn + số `2`); ô `Net` mở chưa chọn (`04`/`00`) thêm vòng xanh sáng `#54C2FF` + nút chọn rỗng đối xứng + pill trắng nổi viền xanh để phân biệt tức thì 3 trạng thái **Đang chọn / Chạm bật / Khoá**.
     - **R2 #3 (Mức 2):** chip `"+100 Coins"` dưới banner `BOSS!` (`08`) chuyển sang vàng-hổ phách `#FFDF52→#F28E16` chữ `#4A2204` (`WCAG = 7.84:1 ≥ 7:1`) đồng bộ Home; thêm mẫu vào `00-component-sheet.png`.
     - **R2 #4 (Mức 2):** hạ TabBar trên `01`/`01b`/`02` & nền mờ `03`/`04` về `bar_top = 2480`, đáy nhãn `2705–2713` (`155–163 px` từ đáy, `123–131 px` trên Home Indicator), bỏ hẳn mảng trống vàng `200 px`.
     - **R2 #5 (Mức 2):** dựng lại `09-caption-timber-after.png` `100.00 %` trên đúng khung đóng băng `09-caption-timber-before.png` (`20 %`, `0` đồng xu lạc, `mean_rgb_diff = 0.0000` trên thanh `20 %`, vùng xu cũ và toàn bộ toà đang sập) + HUD V3 + `TIMBER!` `Barlow-ExtraBold`.
     - **R2 #6 (Mức 1):** đồng bộ cực màu Keep Shield HUD (`06`/`08`/`00`) sang nền xanh đặc + khiên trắng + vòng vàng Boss khớp huy hiệu trên mái toà xanh.
     - **UX 30/12 21h (a & b):** thêm quy chuẩn Dock TNT phóng `≤ 1.12×` khe `≥ 4 pt` (`14 px`) tới `BLAST!` và thêm token nút **Tiền thật / IAP (Teal `#12A89D`, `ui-btn-teal-rect`, `ΔE2000 ≥ 24` vs Go/Coins/Ad)** vào `00-component-sheet.png` + `spec.md` dùng chung cho `DG-2`.
   - Đã đổi hàng **`DG-1`** trong `QUEUE.md` sang bước **`R3`** (`claude`) và đồng bộ `U-237` (skin `L44` PASS `cg-good-20261230-230503-65261-7481`).

## 2. Đã kiểm
- Unity MCP (`CityBlastU@8800f02d545ec9b8`): `refresh_unity` sạch, sinh đúng `.meta` (`Sprite`, `ASTC_4x4` & `ASTC_6x6`), Console **`0` lỗi / `0` cảnh báo**, không ở Play Mode.
- Cổng kiểm: `python3 -I unity/tools/m6gate.py` exit **`0`** (`0` chặn); `python3 unity/tools/gate0.py all` **`43/43` ĐẠT**.
- Kiểm mắt trực tiếp toàn bộ ảnh `DG-1/V3/` đã sửa (`00`, `01`, `01b`, `02`, `03`, `04`, `06`, `08`, `09`) và đo số tự động (`20/20` ảnh `1320×2868`, `0` lỗi glyph, `0` cắt chữ).

## 3. Người chấm cần kiểm
1. Diff đúng vùng art/loop: chỉ thêm `ic-tnt3.png/.meta`, `art-tnt3.png/.meta` + cập nhật `QUEUE.md`, `handoff.md`, `DAILY.md`, `notes-gemini.md` (`0` sửa C#, JSON, scene, vật lý, giá).
2. Compile & Console sạch (`0/0`), `ic-tnt3` & `art-tnt3` import đúng chuẩn `Sprite` (`512×512`, `ASTC_4x4` / `ASTC_6x6`).
3. Không cần chơi lại L1–L44 (không đụng level/gameplay, `TESTER.md` §3–4).
4. Ở lượt build kế của Claude, **`DG-1` bước R3** đã sẵn sàng tại `/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/V3/` + `spec.md`.
