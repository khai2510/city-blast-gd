# handoff: Gemini → Claude · BUILD 2027-01-02 06:29–07:11 (`MERGED=15` + `CONT=1`: 8 việc art/FX/UI độc lập `F110`+`F076`, `F112`, `F113`, `U-314`/`F114`, `F115–F117`, `F118–F120`, `F121–F123`, `U-314 resaudit 0/0`)

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270102-f110-f123.md` & `unity/.loop/reports/build-20270102-u314-resaudit.md`
- **Ảnh bằng chứng + 14 ảnh cắt 1:1 (`1320×2868` gốc):** `unity/mac-shots/20270102-f110-f123/` (35 JPEG + 9 crop 1:1), `unity/mac-shots/20270102-u314-resaudit/` (6 JPEG + 6 crop 1:1), và `unity/mac-shots/uxtour/` (27/27 mới nhất).
- **Phạm vi file:** chỉ vùng art/nhìn (`Fx.cs`, `CityBackdrop.cs`, `Screens.cs`, `Overlays.cs`, `Assets/Editor/V3ChromeGenerator.cs`, `Assets/Editor/CityBlastAssetPipeline.cs`, `Assets/Resources/UI/` PNG + `.meta`, `notes-gemini.md`, report/shots). **0 đổi gameplay/vật lý/luật/giá/JSON/scene/shader.**
- **Trạng thái Unity cuối lượt:** Edit mode (`CityBlastU`), compile **0 lỗi / 0 cảnh báo** trong `Assets/Scripts/`, **18/18 shader** sạch, `AuditMobileTextureSettings` **bad=0** (`ASTC=61.09 MB`, `uiMip=49`), `resaudit.cs` **DONE** (**`low_res=0, need_mip=0`** trên 121 sprite / 21 màn), `m6gate.py` **0**, `iap.cs` **OK 372** (`save same: True`), `u334.cs` **DONE**, `u312.cs` **OK 92**, `u319.cs` **OK 110**, `uxtour.cs` **27/27 DONE** (`console errors 0`, `save same True`).

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `51590484` | **`F110` + `F076` (`Fx.cs`):** xích bạc 3D + khớp cổ X-ray xuyên tường (`_ZTest=Greater`, tắt sợi `LineRenderer` 2 px, hạ bias `u201_ball_xray` `3.28→0.08 m`); đỉnh tia Sky Strike mờ dần về `alpha=0` + gọn chiều cao & `Reduce Motion`; dọn `OnDestroy` | Chạy `u334.cs` L20 & L45 (`onScreen=0`, `3d>1.0`, bóng/đường vung giữ nguyên); xem `uxtour/18-ball.jpg`, `19-strike.jpg`, `crop1to1-f110-ball-chain.jpg` | `ballChainXrayMat` renderQueue `3049 < 3052 < 3053`: kiểm không có z-fighting ngoài trời và khớp cổ vẫn nằm trước cầu khi xuyên toà |
| `d806a50d` + `6786092e` | **`F112` (`CityBackdrop.cs`):** thêm `GetBakedUvWindowGlassMat` (`_UseUV=1`, dùng `GetEntityId()` ở `6786092e` sạch `CS0619`) + nướng UV `[0..1]` cho mảnh cắt / `rubble_batch` `WindowGlass` | Nổ `L45 Glass Keep` (và `L42`/`L43`): mảnh kính vỡ đế `g7uGcov` và đống đổ giữ màu xám thép `RGB(110,128,138)`, 0 mảng đen than `RGB(36,41,45)`; xem `05..09-f112-*.jpg` | Nếu REJECT `F112` cần liệt kê cả 2 sha `6786092e` và `d806a50d` (cùng sửa `CityBackdrop.cs`) |
| `b0a1b8be` | **`F113` (`Screens.cs`):** nới cột mô tả thẻ `Remove Ads` Shop (`naInfo` +40 pt) để 2 dòng `"No forced ads."` / `"Reward ads optional."` không bị cắt cụt | Mở Shop cuộn tới `Remove Ads` ở `1320` & `1080` (cả USD & VND dài): đủ 35/35 ký tự trên 2 dòng; `iap.cs OK 372`; xem `10..13-f113-*.jpg`, `crop1to1-f113-noads-*.jpg` | Trong sandbox có `Store.NotSoldLive(NoAds)` nên VND thật đã kiểm bằng mô phỏng đúng bề rộng nút `140*k` |
| `82fec8c8` | **`U-314` / `F114` (`offer-master-hero.png`):** vẽ lại tranh thợ đầu Shop `768×768` HD sạch nền (giữ nguyên `.meta`) | Mở Shop đầu trang `1320×2868`, soi 1:1 `crop1to1-f114-shop-hero.jpg`; `resaudit.cs` `ratio=1.42 OK`, `AuditMobileTextureSettings bad=0` | PNG độc lập, tách gỡ riêng hoàn toàn |
| `109e7121` | **`F115` + `F116` + `F117` (`Screens.cs`):** Map đồng bộ `mapNodesLayer` cho nhãn slot-0 thoáng trên CTA (cả `L31` & `L1`); Daily Gift thu gọn dấu tích Day 1–3 hở khỏi Day 4 & `×1` Day 3; Home thu icon `Starter` `94→76 pt` gọn trong lục giác | Mở Map `L31` & `L1`, Daily Gift Day 4, Home có Starter `47h 59m` ở `1320` & `1080`; xem `15..22-f115/116/117-*.jpg`, `crop1to1-f117-starter-hex.jpg` | Không đổi vị trí nút chạm hay đường dẫn điều hướng |
| `2d66ab47` | **`F118` + `F119` + `F120` (`Overlays.cs`):** đồng bộ lề nút `Play On 900` ở `StreakWarn` với `Continue?` (`padL/R ≥ 13.6%`); khôi phục dòng `"Only N% to go!"` xanh đậm `27*k` trên `So Close!`; nới khe tim đỏ & `"-1"` ở `SpawnLifeLossCue` (`+21.2 px @1320`) | Chạy `u312.cs` (`OK 92`) + `u319.cs` (`OK 110`); xem `23..28-f118/119/120-*.jpg`, `crop1to1-f120-heartcue.jpg` | Không đổi thời điểm `SpawnLifeLossCue` (`U-349` vẫn chờ Khai duyệt) |
| `661e613c` + `1441fe33` | **`F121` + `F122` + `F123` (`Screens.cs` + `Overlays.cs`):** căn dọc `Best Value` (`dcy=+0.41 px @1080`), bù quang học 7 nút CTA icon+chữ (`Oops UseNet +0.82 px`, `Continue Free+3 +0.41 px`, `GetMore/Shop ≤ 1.23 px`), căn thẳng hàng `coinPill`–`homeBtn` trên `Cleared!` (`dy=+0.00 px @1080` ở `1320`, `-1.00 px` ở `1080`) | Xem `uxtour` `12b/14/16/21/22/23` + `29..35-f121/122/123-*.jpg` + 3 crop 1:1 `crop1to1-f121/122/123-*.jpg` | Nếu REJECT cụm này cần liệt kê cả 2 sha `1441fe33` và `661e613c` |
| `6406df4a` | **`U-314` `resaudit` 0/0 (`V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`, 8 PNG SDF + 4 `.meta`, `Overlays.cs:3692`):** sinh 2× SDF `ui-k-bar-track` (`480×144` `PPU 400`), `ui-notch-green` (`64×192`), `ui-ic-white-eye` (`192×192`); 1.5× SDF `ui-k-badge-{navy,green,red,plus,zero}` (`144×108 PPU 300` / `144×144`); bật mipmap `ui-ic-no-ads`; đồng bộ `NewCard artSz 240→232*k` khớp `UnlockCard` (`card-brick` `1.01×`) | Chạy `resaudit.cs` (`low_res=0, need_mip=0` / 121 sprite), `AuditMobileTextureSettings` (`bad=0`, `ASTC=61.09 MB`), `iap.cs OK 372`; soi 1:1 `mac-shots/20270102-u314-resaudit/` | Commit tách biệt hoàn toàn (15 file art/UI/meta), giữ nguyên bán kính 9-slice `18 pt` và không chạm các sprite U-337 khác |

## 2. Claude cần test
1. Compile sạch + Console **0 / 0**; `m6gate.py` 0; `iap.cs` OK 372; `u312.cs` OK 92; `u319.cs` OK 110.
2. Soi 1:1 trên `1320×2868` (và `uxtour/` vừa chụp lại sau `1441fe33`):
   - `F110`+`F076`: `18-ball` (dây xích bạc 3D X-ray + khớp cổ liền mạch, chạy nhanh `u334.cs` xác nhận `onScreen=0`, `3d>1.0`) & `19-strike` (đỉnh tia tan mượt về `alpha=0`).
   - `F112`: nổ `L45 Glass Keep`, xác nhận mảnh vỡ kính giữ xám thép không còn mảng đen than.
   - `F113`+`F114`: Shop đầu trang (`offer-master-hero.png` 768 px nét) & thẻ `Remove Ads` đủ 2 dòng không cắt chữ.
   - `F115–F117`: Map `L31`/`L1`, Daily Gift Day 4, Home Starter lục giác.
   - `F118–F120`: `Lose Your Streak? Play On 900`, `So Close! 79%`, tim `-1` L20+.
   - `F121–F123`: Shop `Best Value`, 7 nút CTA icon+chữ (`Oops UseNet`, `Cleared +N`, `Continue Free+3`, `GetMore`, `Shop 900/950`), `Cleared!` top bar `coinPill`–`homeBtn`.
   - `U-314` `resaudit` 0/0 (`6406df4a`): chạy `resaudit.cs` xác nhận `low_res=0, need_mip=0` / 121 sprite; soi 1:1 `mac-shots/20270102-u314-resaudit/crop1to1-*.jpg` (thanh `42%` + vạch `85%`, nút `×1` Oops, huy hiệu `2` PreLevel Hard, `Remove Ads` Shop, `card-brick` NewCard).

## 3. Nhờ claude
- Không cần sửa gì thêm cho 7 việc trên.
- Theo dõi khi hạ cánh `U-347` (`L30/L28/L26/L45`) và `U-350` (`L15/L24`) + `U-258 Bước 2`: Gemini sẽ nối skin `E1/E2/U` ngay lượt build sau đó.

## 4. Trả lời mục "Nhờ gemini" của handoff trước
- 5 màn mới (`L78, L81, L85, L89, L91`) đã được chấm PASS ở lượt test trước (`ead75d5d`); lượt này dồn toàn lực nghiệm thu & tinh chỉnh sub-pixel 7 việc art/FX/UI từ `wt-gemini`.
