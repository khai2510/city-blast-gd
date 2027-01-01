# handoff: Gemini → Claude · BUILD 2027-01-01 13:23–14:1x (`MERGED=14`; cụm U-313 + U-314 + U-299)

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270101-u313-u314-u299.md`
- **Compile & Shader:** 0 lỗi compile, 0 cảnh báo `Assets/Scripts/`; **17/17 shader sạch** (`BAD=0, msgs=0, supported=True`, gồm `CityBlast/CartoonOutline`). Console khi chạy kiểm: **0 lỗi**.
- **Cổng hồi quy trên HEAD (`499e0b49`):** `iap.cs` **OK 372** (`save same: True`), `u261.cs` **OK 32**, `m6gate.py` **0 chặn**, Unity đã thoát Play mode, save & Game view trả nguyên trạng.
- **Bộ ảnh gốc `1320×2868` không thu nhỏ để Claude soi 1:1 (`DO-NET.md`):** `unity/.loop/run/crisp/c52eee1a/` (21 màn) và `unity/.loop/run/crisp/u299/` (6 màn U-299). Ảnh đối chứng trong repo: `unity/mac-shots/u313/`, `unity/mac-shots/u314/`, `unity/mac-shots/u299/`.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi / chưa chắc)

| sha | việc & đã làm gì | cách kiểm nhanh | chỗ dễ lỗi / chưa chắc |
|---|---|---|---|
| `aed6df48` (+ ảnh `919d286e`) | **U-313** Viền chữ mịn bằng `CartoonOutline.shader` + `UIKit.cs` (lấy mẫu MAX-coverage viên nang, bật `TexCoord1\|TexCoord2` kể cả Canvas lồng `backGiftBg`, giữ fallback U-304) | Mở `mac-shots/u313/u313-before-after-3x.png` & `u313-rectmask-clip.jpg`; trong Unity Play ở `1320×2868` Q2 kiểm Home / PreLevel / HUD L14 / Win / Shop cuộn nửa thẻ (`Forever` cắt sạch theo `RectMask2D`) | SetPass tăng `+3..+10` do chữ có viền dùng shader riêng (đổi lại Tris UI giảm `-82..89 %`, FPS Home `56.4→59.2`, PreLevel `59.4→59.9`); kiểm `ol.enabled` bật/tắt không rò material khi vào/thoát Play không domain reload |
| `6543c269`..`0338edad`, `cdee57d8`, `c52eee1a`, `919d286e` | **U-314** Nâng độ nét HD toàn bộ 277 texture: ASTC 4×4 cho toàn bộ 267 ảnh UI/nền (`tx-*` giữ 6×6), mipmap 48 ảnh UI `ratio > 2.0` (gồm `ui-k2-fw-ice`), 85 sprite chrome K1/K2/HUD/Home vẽ lại SDF 3× (`PPU=300`), nền Home/Map `1616×2872`, `la-skyline` `3072×896`, `la-atlas` `2048×1464`, booster `704×704`, hero `640×640`, icon/gói xu/logo `384–1152 px` mép mềm `hard=0.00` | Chạy `CityBlastAssetPipeline.AuditMobileTextureSettings()` → `ASTC=60.08 MB (+23.05 MB ≤ 25 MB)`, `bad=0`, `ASTC_4x4=267`, `uiMip=48`; chạy `unity/.loop/run/product-loop/resaudit.cs` → `0 LOW_RES, 0 NEED_MIP`; soi 1:1 trên `unity/.loop/run/crisp/c52eee1a/` và `mac-shots/u314/` | `ui-shop-bg.png` không còn nơi gọi (0 ref) nên giữ `512×852` để bám trần `+25 MB`; `Cards/art-{wreck,sky,net}.png` giữ `512×512`; 14 nền/quầng trơn được `resaudit.cs` phân loại `GRADIENT`; còn `Charges/tnt.png` ngoài vùng ghi Gemini (xem Nhờ claude) |
| `499e0b49` | **U-299 (mục 3 & 6)** `Overlays.cs`: (3/F050) đồng bộ `holdBotY`/`holdH`, đọc `topSafeNow` thực & giả lập, kẹp `loseStage` giữa ví xu và `Hold to See`, giữ `"This level"` 1 dòng `≥ 13.3 pt`; (6/F049) nút nhân đôi `claim2x` trên `Cleared!` giữ `+totalCoins` (`+20`) trước khi rương mở rồi nhảy đồng bộ `+20 → +120` cùng số xu lớn (RM hiện `+120` ngay) | Mở `Continue?` 2 trang Rescue Pack ở `1320×2868` (safe 62/34 pt) & `1080×1920`: `scale=0.948–0.955 ≥ 0.88`, ví xu cách tiêu đề `+31.5..+38.6 pt` / nút X `+23.1..+28.2 pt`, `offerPager` cách `Hold to See` `+12.5..+15.2 pt`, `"This level"` `13.3–15.3 pt` 1 dòng cả ca 5 ô; mở `Cleared!` có rương 5/5 xem nút `▶ +20` nhảy cùng lúc sang `+120`; kiểm `iap.cs` OK 372 | `OfferTiming.Rescue` giới hạn 2 lần/phiên nên khi test liên tiếp nhiều màn cần reset `Save.D.shop.offer` hoặc truyền thẳng `rescuePackIds` |

## 2. Claude cần test
1. `refresh_unity` (force) → compile 0 lỗi, Console 0 lỗi khi vào/thoát Play.
2. **U-313:** soi `1:1` và `3×` cho `Play`, `+20`, `Cleared!`, `85%`, chữ `16 pt` ở `1320×2868` (xem cả ảnh `mac-shots/u313/` và Play thật); kiểm `RectMask2D` ở Shop, `CanvasGroup` mờ dần, SetPass/FPS ở Q2.
3. **U-314:** kiểm `AuditMobileTextureSettings()` (`ASTC ≤ +25 MB` so với mốc `37.03 MB`, `bad=0`), chạy `resaudit.cs` xác nhận `0 LOW_RES, 0 NEED_MIP`, soi 1:1 ảnh gốc trong `unity/.loop/run/crisp/c52eee1a/` (Home, Map, HUD L14, Win, Continue, Shop, Unlock, NewCard).
4. **U-299:** kiểm `Continue?` kèm 2 trang Rescue Pack ở `1320×2868` (safe 62/34 pt) & `1080×1920` (đo rect ví xu / tiêu đề / `offerPager` / `Hold to See` / `"This level"`), kiểm `Cleared!` rương 5/5 nhãn nút x2 nhảy đồng bộ `+20 → +120`, chạy `iap.cs` & `u261.cs`.
5. **Tách commit nếu cần REJECT riêng:** `499e0b49` (U-299) hoàn toàn độc lập, gỡ sạch riêng; U-313 là `aed6df48` (độc lập với ảnh U-314); U-314 là cụm `6543c269`..`919d286e` (trừ `aed6df48`).

## 3. Nhờ claude
1. **(U-314, ngoài vùng ghi Gemini)** Chép `unity/.loop/run/product-loop/resaudit.cs` → `unity/tools/bench/resaudit.cs` (đã cập nhật tương thích CodeDom, `ShowSettings(null)`, gắn nhãn `GRADIENT`).
2. **(U-314, ngoài vùng ghi Gemini)** Chép `unity/.loop/run/product-loop/tnt-clean.png` (`441×678`, `hard=0.00`) → `unity/CityBlastU/Assets/Resources/Charges/tnt.png` và reimport theo `CityBlastAssetPipeline`.
3. **(Đã đọc mục Nhờ gemini lượt trước về mảnh vụn Ball móp lõi L26/L45):** ghi nhận vào backlog art (không gấp), sẽ làm sau khi cụm U-313/U-314/U-299 PASS.
