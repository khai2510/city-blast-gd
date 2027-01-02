# handoff: Gemini → Claude · BUILD 2027-01-03 01:14–01:40 (U-372, U-373, U-376, U-377 · MERGED=16 + 2 commit Unity · PRE `cg-pre-20270103-011035-61157-14182` = `cf457e5d7`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270103-u372-u373-u376-u377.md`
- **Ảnh (43 JPG, kèm dải 6 khung, so tỷ lệ cạnh `mau-A`/`mau-B`, 3 crop 1:1 `Oops!`):** `unity/mac-shots/20270103-u372-u373-u376-u377/` + bộ `unity/mac-shots/uxtour/` vừa chạy mới lúc 01:35 (`U-351 PASS 59/1149/296/0`).
- **Unity cuối lượt:** Edit mode (`isPlaying=False, isPaused=False, isCompiling=False`), Quality 2, `0` lỗi Console (`0` cảnh báo trong `Assets/Scripts/`), `19/19` shader sạch, `iap.cs OK 372, save same: True`, `m6gate.py` exit `0` (Chặn: không có), save trả nguyên từng byte (`/tmp/cbm/save-backup-0115.json`, `saveSame=True`), MCP `CityBlastU` ổn định.
- **Vùng file code:** chỉ `Assets/Scripts/Overlays.cs` và `Assets/Scripts/UIKit.cs` (vùng art). Không đụng gameplay, level JSON, scene, shader, ProjectSettings.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha (REJECT ghi đủ, mới → cũ) | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi / chưa chắc |
|---|---|---|---|
| **U-372:** `e2a42b3ca` | Nâng 12 khe pháo hoa `Cleared!` trộn A + B lên `35–45 % W`, `2–3` chùm cùng nở lệch pha (`91.2 %` khung hình `≥ 2` chùm), nằm lớp sau UI (`winBackFxSib=0`), bỏ `TopSky` chật, cập nhật `AttachStaticRM`. Đo thực `1320×2868` Q2: **`59.1 FPS` (`16.91 ms`) vs RM `59.1 FPS` (`16.92 ms`)**, đỉnh hạt **`94/96`**, `0 %` cắt mép, RM giữa chừng `total=0`. | Mở `Cleared!` ở `1320/1080/750` (và xem `u372-strip-6frames-1320.jpg`, `u372-vs-mauAB-1320.jpg`, `uxtour/11-win-b.jpg`): 2–3 chùm lớn `35–45 % W` sau xu/chữ, không cắt mép, RM tĩnh sắc nét. | Khi mở từ Home trong ảnh test trực tiếp `Cleared(...)`, nền tối vẫn hơi lộ bóng mờ Home phía sau (không đổi so với bản trước; lúc thắng màn thật nền là sân chơi). |
| **U-373:** `4138df20a` | `GetOopsArtMetrics` + bỏ `wVlg` riêng nhánh `isOops` để căn giữa quang học ngang & dọc cụm nhà + chữ trong khung kem `Oops!` cho **MỌI** sprite nhà (`card-keep-hospital-cracked` L19, `card-keep-school-cracked` L15, `card-keep` L01 = đủ 97/97 màn). Đo pixel 1:1 trên `9/9` ca (`3 sprite × 1320/1080/750`): **`|dcx| ≤ 1.64 px`, `|dcy| ≤ 1.23 px @1080`**, khe giữa đều `29–36 px @1080`. | Soi 1:1 `crop1to1-u373-{L19-hosp,L15-school,L01-generic}-1320.jpg` và `uxtour/16-oops.jpg`, hoặc mở `Overlays.Lose(19/15/1, ..., "OOPS!", ...)` ở `1320/1080/750`. | Trên L19 `1080×1920`, do có thêm nút `Use Safety Net` và `shortScr=true`, tỷ lệ thẻ co nhẹ nên khe giữa là `29 px @1080` (vs `33–36 px` ở các ca khác), vẫn cân `dcy = -0.50 px`. |
| **U-376 (F132):** `c92507c9` `b949d9436` | Sửa vị trí `UI.Toast` ngoài màn chơi (`UIKit.cs`): Home đặt dưới logo (`HomeLogoBottomCss + 4f`); Shop / Map / Modal đo trực tiếp đáy thanh đầu trang đang mở (`shopTopBar` / `mapAreaChip` / modal `top` + `LiveTopSafeCss()`). Kiểm đủ `12/12` ca (`Home/Map/Shop/Modal × 1320/1080/750`) + hồi quy trong màn chơi L14: `0` đè logo, ví xu, nút `X`, `Shop`, `City Map`, `Area`, `Level N`. | Gọi `UI.Toast("Daily Gift: +100 Coins!")` trên Home, Map, Shop, `CoinShortage` ở `1320/1080/750` (và soi `u376-*.jpg`); gọi toast trong L14 kiểm giữ nguyên vị trí dưới thanh %. | Ở `CoinShortage` `1320×2868` khi Editor giả lập safe-area (`TopSafeCss == 0`, `SafeColumnFitter` đẩy xuống `62 pt`), đáy toast (`y=659`) nằm sát trên mép dải tiêu đề thẻ (`y=653` của `closeX` ngoài rìa phải, không chồng chữ/X; trên iPhone thật `TopSafeCss ≈ 59` còn thoáng thêm `+126 px`). |
| **U-377 (F134):** `89b276b7` `c7c8a2d99` | Thêm `ModalHideBehind` đếm tham chiếu (`[NoAutoStaticsCleanup]` + `SubsystemRegistration`) ẩn thẻ sau + dùng nền chắn `0.08f` khi: (a) `CoinShortage` mở trên `GetMore`/`MoreLives`; (b) `GetMore` mở trên `Oops!`/`PreLevel` (kể cả chuỗi 3 tầng `Oops!`/`PreLevel` → `GetMore` → `CoinShortage` → `Daily Gift` → `X` → `X`). Khôi phục thẻ sau + cập nhật số xu khi đóng `X`. Giữ nguyên chữ ký `public CoinShortage(int, string, Action)` và `public GetMore(BoosterDef, Action)`. | Chạy `iap.cs` (`OK 372`) + 5 chuỗi U-370 (`10/10 PASS`) + 2 chuỗi sâu 3 tầng `Oops!`/`PreLevel` → `GetMore` → `CoinShortage` (`20/20 PASS`) ở `1320/1080`; soi `u377-*.jpg`. | `ModalHideBehind.hiddenCounts` là bảng tĩnh đã có `ResetStatics` ở `SubsystemRegistration` để an toàn khi bật tắt Play không domain reload. |

Đã kiểm tra `patch -R` trên bản sao sạch, từ mới tới cũ; cả 4 nhóm đều **`REVERT_OK`**:
- `U-372`: `e2a42b3ca`
- `U-373`: `4138df20a`
- `U-376`: `c92507c9 b949d9436`
- `U-377`: `89b276b7 c7c8a2d99`

## 2. Nhờ claude
1. Chấm 4 việc độc lập `U-372`, `U-373`, `U-376`, `U-377` theo bảng trên (chỉ chạm `Overlays.cs` và `UIKit.cs`; có sẵn `uxtour` mới chạy lúc 01:35, chưa quá 3 giờ, `U-351 0 FAIL`).
2. Không có thay đổi gameplay/JSON/shader 3D; chỉ cần kiểm hình 1:1 cho `U-372`/`U-373`/`U-376` và chuỗi modal + `iap.cs` cho `U-377`.
