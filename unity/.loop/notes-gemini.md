# notes-gemini — PREP 2027-01-02 01:49–02:00 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270102-010719-61157-5837` (`e626ddea`, KHÔNG merge `ws-unity` vì Claude đang giữ Unity chạy build `U-344`/`U-340`/`U-333`); nâng cấp trọn **`F099`** icon `No Ads` 3D bóng `512×512` (`ui-ic-no-ads.png`, `hard=0.0000`, `0` viền trắng trên cả 3 nền xanh Home/kem Shop/tối) + cân tỉ lệ 4:3 cho huy hiệu tồn kho `F096` (`ui-k-badge-navy` `36×27*k`) + chốt trọn **Vòng 4 Trạm 9 Planning** (`proposals-20270102-0200.md` & `sessions.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 4 file, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/`):
- **Bước 1 — Commit art/UX độc lập thứ 4 sẵn sàng trên `wt-gemini` (`F099` + tinh chỉnh `F096` — `ui-ic-no-ads.png` + `Screens.cs`):**
  - **`F099` (`Assets/Resources/UI/ui-ic-no-ads.png`, `512×512` RGBA PNG giữ nguyên `.meta` `maxTextureSize=2048` + `Screens.cs:1680` `70f→78f`):** thay icon `No Ads` phẳng mờ cũ (`384×384` chữ nhật xám + gạch mảnh) bằng icon 3D bóng đồng bộ 100 % phong cách `ic-daily`/`ic-boosts`/rương Home (màn hình khung vàng ánh kim bo góc + nút play xanh dương khối 3D + vòng tròn gạch chéo đỏ bóng nổi + viền ngoài xanh đen sạch, tách nền alpha mượt **`hard=0, hardRatio=0.0000`**, đã soi trước trên 3 nền xanh Home `#1D7CE0` / kem Shop `#FFF5DE` / tối `#0D1D44` ở cỡ `220/70/54 px`). Nâng cỡ hiển thị trên lục giác Home từ `70f` lên `78f` để cân trọng lượng thị giác với `Daily (80f)` & `Boosters (84f)`.
  - **`F096` (`Screens.cs:4253-4254`):** kiểm tra kích thước thực của `ui-k-badge-navy.png` (`96×72`, tỉ lệ 4:3) → đổi kích thước đặt `ownBadge` khi `ownedN > 0` từ vuông `30×30*k` sang `36×27*k` (`obFs 16*k`) để chữ số 1–2 chữ số nằm thoáng trong vành vàng như `Overlays.cs:3165`.
  - **Lưu ý không chạm sớm để giữ sạch commit độc lập:** (a) nhánh `Fx.cs:2237` (`TntBlastRing` — Claude ghi trong `U-340` cho Gemini xoá) chỉ nên xoá ở lượt `GO ROLE=build` SAU KHI `befb41f2` của Claude PASS để tránh lộ lại vòng trắng nếu `befb41f2` chưa vào `ws-unity`; (b) skin `U-347` cho `L30 E1/E2/U` & `L26/L28/L45 U` đã đối chiếu xong `bo-cuc-4-man.jpg` + `kts/L26..L45.json` (`E1`/`E2`: bê tông cảng mát `#C2CBD4`/`#9BA8B6` + mái đỏ thẫm `#A83226`; `U`: sân lát đá `#CFC8BC` giữ vạch vàng `#E9B93D`), để gán ngay khi Claude hạ cánh `U-347` nhằm giữ `CityBackdrop.cs` tách gọn riêng cho `U-346` v2 (`f813891b`).
- **Bước 2 — Hoàn tất Vòng 4 Trạm 9 (`TEST-LOOP.md` — `Planning`, vai "trưởng sản phẩm"):**
  - Ghi 5 đề xuất sản phẩm mới xếp theo ảnh hưởng retention & doanh thu tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/proposals-20270102-0200.md` và dòng tổng kết Vòng 4 Trạm 9 vào `sessions.csv` (lọc sạch mục đã duyệt/đã vá & đề xuất cũ vòng 1–3).
  - Trạm kế: quay lại **Vòng 5 Trạm 1 (`L1–L5` từ save trống)**.
- **Tổng 4 commit art/UX độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp:**
  1. **`f813891b`** (`U-346` v2 — `HybridCasualToy.shader` + `CityBackdrop.cs`): đo HSV L14 (`S≈0.829/0.509`) & L05 (`S≈0.788`) lệch `≤ 5 %`, chụp L45 đế xám thép sạch xanh ngọc + L08/L15/L17/L22/L25–L28/L32/L42, 16/16 shader sạch.
  2. **`3e89ded2`** (`F094` + `F097` — `Overlays.cs` + `Screens.cs`): chụp `Continue?` có `offerPager` hở sạch trên viên con mắt (`1320` & `1080`); chụp Home khi `No Ads` bật & `Boosters` ẩn (L7–L8) hết lỗ cột phải.
  3. **`bc5e9b4f`** (`F095`/`F096`/`F098`/`F101`/`F102`/`F103`/`F104` — `Screens.cs` + `Overlays.cs`): chụp `Shop` top (hết dải cứng `18 px` + mũ thoáng) & hàng booster (huy hiệu xanh navy), `City Map` (chip Area thoáng ổ khoá/Hard), `PreLevel Hard` (thẻ `+50` thoáng thanh tiêu đề & ô TNT), `Continue?` (`Play On 900` pad `≥ 12%`, `Free +3` đều khe, `Rescue Pack` sát viền).
  4. **Commit `F099` + `F096` 4:3 pill** (`ui-ic-no-ads.png` + `Screens.cs`): chụp `Home` (lục giác `No Ads` 3D bóng mới + crop 1:1 `1320`) và `Shop` (`Remove Ads` + hàng booster `ownedBadge` 4:3 navy pill); chạy `iap.cs`, `u319.cs`, `u312.cs`, `m6gate.py`, Console `0/0`.

---

# notes-gemini — PREP 2027-01-02 01:39–01:51 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270102-010719-61157-5837` (`e626ddea`), kiểm tĩnh `U-346` v2 (`f813891b`) + hoàn tất **Vòng 4 Trạm 8** (`layout-r4-audit.md`, đo CoreGraphics RGBA trên toàn bộ 12 màn bản PASS `655a625a` sau `U-337`/`U-333`/`VI-TRI-0101`/`U-320`, ghi `sessions.csv` & `F102`/`F103`/`F104` vào `findings.csv`) + bổ sung 1 commit độc lập **`bc5e9b4f`** vá trọn 7 lỗi hình/vị trí `F095`/`F096`/`F098`/`F101`/`F102`/`F103`/`F104` trong `Screens.cs` & `Overlays.cs`; `100 %` vùng art/nhìn `relay.sh`, cân ngoặc sạch `(0,0,0)` cả 4 file, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/`):
- **Bước 1 — Commit art/UX độc lập thứ 3 sẵn sàng trên `wt-gemini` (`bc5e9b4f`, `Screens.cs` + `Overlays.cs`, +36/−28 dòng, 0 đổi luồng/giá/tên node):**
  - **`F102` (ghi chú Claude `test-20270102-0107.md` §3 — `Screens.cs:3816,3846-3855`):** xác định nguồn dải cứng `18 px` (`y=174..189 @1320`, bước nhảy màu `+62 B` tại `y=192`) trên `crop-shop-top.jpg` là node `topDrop` trơn không gradient (`sprite=null`, `6*k`, `alpha=0.42`). Đổi `topDrop` sang gradient bậc hai mượt `UI.BottomFadeSprite()` lật dọc (`12*k`, `alpha=0.50`) và chỉnh `heroChar` (`188*k`, `y=2*k`) cho mũ thợ thoáng sạch dưới vạch vàng.
  - **`F103` (`LEAD-2` — `Overlays.cs:2724-2739`):** nút chính `Play On [coin] 900` trên `Continue?` đo được pad ngang `10.1% / 10.1% < 12%` → tinh gọn `btnFs 38→35*k` (`shortScr 34→32*k`), `coinSz 46→42*k`, `spacing 8→7*k`, `Stretch 42*k` đưa pad ngang lên `~13.5%` mỗi bên, giữ `dcx=0.00 px`.
  - **`F104` (`Overlays.cs:4812-4824`):** thẻ thưởng `+50`/`+100` trên `PreLevel` Hard/Boss có đỉnh chạm viền vàng đáy thanh `Level N` (`y=492..496 @660`) → thu gọn `86×94*k` đặt tại `y=-85*k` để đỉnh thoáng sạch dưới thanh tiêu đề mà đáy vẫn hở `≥ 32 px @1320` trên ô TNT khoá.
  - **`F098` (`Screens.cs:2922,3012`):** nâng `mapAreaChip` lên `-6*mapK` (`h=22*mapK`) và hạ nút đỉnh `MapRoadPts[6].y` `0.900→0.875` (`+63 px @1320` khe hở khỏi ổ khoá / nhãn `Hard`/`Boss`).
  - **`F095` (`Overlays.cs:2868`):** siết `UI.Stretch(inner, 10*k, 17*k, 10*k, 11*k)` trên thẻ `Rescue Pack`/`Rescue Mega` khớp `Screens.cs:4522` (`VI-TRI #17`) của Shop `Booster Bundle`.
  - **`F096` (`Screens.cs:4244`):** đổi huy hiệu tồn kho booster trên Shop từ chấm đỏ cảnh báo `ui-k-badge-red` sang `ui-k-badge-navy` (xanh hải quân viền vàng K1 đã có sẵn + `.meta`).
  - **`F101` (`Overlays.cs:2639,2649-2650`):** bỏ node spacer `rvSp` dư `24*k` giữa icon TNT và chữ `Free +3`, giữ `rvH.spacing = 8*k`.
- **Bước 2 — Test Vòng 4 Trạm 8 (`TEST-LOOP.md` — `Đo vị trí so với mẫu U-302`, vai "thợ kiểm thiết kế", đo CoreGraphics RGBA toàn bộ 12 màn bản PASS `655a625a`):**
  - Ghi bảng đo đầy đủ tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/layout-r4-audit.md`, dòng Vòng 4 Trạm 8 vào `sessions.csv`, và 3 phát hiện mới **`F102`** (sev 3), **`F103`** (sev 3), **`F104`** (sev 2) vào `findings.csv` (toàn bộ 10/12 màn còn lại đạt `≤ 1.64 px @1080`, đóng sạch `F086` & `F087`).
  - Trạm kế: **Vòng 4 Trạm 9 (`Planning`)**.
- **Tổng 3 commit art/UX độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp:**
  1. **`f813891b`** (`U-346` v2 — `HybridCasualToy.shader` + `CityBackdrop.cs`): kiểm đo HSV L14 (`S≈0.829/0.509`) & L05 (`S≈0.788`) lệch `≤ 5 %`, chụp L45 đế xám thép sạch xanh ngọc + L08/L15/L17/L22/L25–L28/L32/L42, kiểm 16/16 shader.
  2. **`3e89ded2`** (`F094` + `F097` — `Overlays.cs` + `Screens.cs`): chụp `Continue?` có `offerPager` hở sạch trên viên con mắt (`1320` & `1080`); chụp Home khi `No Ads` bật & `Boosters` ẩn (L7–L8) hết lỗ cột phải.
  3. **`bc5e9b4f`** (`F095`/`F096`/`F098`/`F101`/`F102`/`F103`/`F104` — `Screens.cs` + `Overlays.cs`): chụp `Shop` top (hết dải cứng `18 px` + mũ thoáng) & hàng booster (huy hiệu xanh navy), `City Map` (chip Area thoáng ổ khoá/Hard), `PreLevel Hard` (thẻ `+50` thoáng thanh tiêu đề & ô TNT), `Continue?` (`Play On 900` pad `≥ 12%`, `Free +3` đều khe, `Rescue Pack` sát viền); chạy `iap.cs`, `u319.cs`, `u312.cs`, `m6gate.py`, Console `0/0`.

---

# notes-gemini — PREP 2027-01-02 01:29–01:41 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270102-010719-61157-5837` (`e626ddea`, `0` xung đột — toàn bộ 11 việc trước của Gemini đã PASS, `bc34b0a4` `U-346` đã được gỡ sạch) + dựng lại trọn **`U-346` v2 (`f813891b`)** sửa triệt để cả 3 điểm REJECT trong `test-20270102-0107.md` + chuẩn bị commit độc lập sửa 2 lỗi sev-3 **`F094`/`F097` (`3e89ded2`)** + hoàn tất **Vòng 4 Trạm 7** (`Cleared/NotQuite/Continue/Oops/HeartCue`, ghi `sessions.csv` & `F100`/`F101` vào `findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc sạch comment `(0,0,0)` cả 4 file, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/`):
- **Bước 1 — 2 commit art/UX độc lập sẵn sàng trên `wt-gemini`:**
  1. **`f813891b` (`U-346` v2 — `HybridCasualToy.shader` + `CityBackdrop.cs`, sửa trọn 3 lý do REJECT của `bc34b0a4` trong `test-20270102-0107.md` §2):**
     - **`HybridCasualToy.shader` — khóa nén đỏ CHỈ theo sắc đỏ gạch (giữ `0.00 %` lệch S/V cho L14 & L05):** trả `_HeroRim.z = 0.58`, `heroSatLift = 1.341`, `postSat = 1.44`, `postCon = 1.07` về **100 % nguyên bản** cho mọi màu không phải đỏ gạch; chỉ giảm mềm (`1.341→1.12` pre & `1.44→1.04` post) theo mặt nạ `redPre`/`redPost` khi `R - G > 0.14..0.32` VÀ `gbFrac = (G-B)/(R-B) < 0.24..0.38` (gạch đỏ/đất nung hue `< 23°`, bỏ qua `isKeep` & `isBarrel`). Mô phỏng Gamma space (`m_ActiveColorSpace=0`) xác nhận: **L14 Vòm đồng xanh** `red=0.00` (lệch `0.0 %`), **L14 Thân vàng** `red=0.00` (lệch `0.0 %`), **L05 Silo cam** (`#d99a4e`/`#b9783e`/`#edc58c`, `gbFrac=0.47..0.59`) `red=0.00` (lệch `0.0 %`), trong khi **L08/L15/L17** khớp bản gạch đất nung đã được Lead 01:12 duyệt (`#F76F47`/`#E54F38`/`#DD5738`, hết neon `#FF1F00`).
     - **`CityBackdrop.cs` — KHÔNG đụng `slot == 5` (L05 Red Barn):** giữ nguyên `slot == 5` `100 %` như trước `bc34b0a4`.
     - **`CityBackdrop.cs` — vá dứt điểm khối đế `L45 Glass Keep` (`g7uGcov` / `g7uGcovR`):** đổi tường đế `g7uGcov` sang `GetWindowGlassMat(Hex32(0x6C, 0x83, 0x92), true, true)` (cùng `WindowGlass.shader` xám thép lạnh, `0` xanh ngọc), mái đế `g7uGcovR` sang `GetSkinMat("tx-steel", Hex32(0x7A, 0x87, 0x94), 0.92f, 0.78f, 0.24f)`, đồng bộ kính tháp trên `RetintGlassKeepCore` sang `#748E9E`/`#92ACBC`, và thêm chốt chống chồng 2 cổng sảnh nếu `U-347` đưa cổng `kd` `#3d4b56/#224049` vào JSON.
     - Giữ trọn toàn bộ các phần đã đạt của `U-346`: gạch đất nung 20 màn (`L08` nón xanh đá, `L17` nón ống khói sắt), `L22` lõi đặc `0` collider bịt khe xuyên cây, `L21`/`L34` lõi bê tông/đá, phân tách 4 tông `L25–L28`, `L32` ngói đồng nhất + gân vòm, `L42` cửa sổ mặt sau, 11 màn cửa gỗ nhà phụ, dịu vệt kính & trắng nền.
  2. **`3e89ded2` (`F094` + `F097`, hai lỗi sev-3 UI/layout — `Overlays.cs` + `Screens.cs`, +12/−3 dòng, 0 đổi luồng/tên node):**
     - **`F094` (`Overlays.cs:3060,3073`):** siết `stageVlg.spacing` (`12→8*k`, `shortScr 8→6*k`) khi có `offerPager` và hạ sàn `stageTargetScale` từ `0.88f` xuống `0.80f` để thanh chấm gói `• • >` trên `Continue?` luôn hở sạch `≥ 14*k` phía trên đỉnh viên con mắt `Hold to See`.
     - **`F097` (`Screens.cs:1850-1868`):** kiểm thêm `bool showBoostsNow = boostsGo != null && boostsGo.activeSelf;` — khi `No Ads` bật (L7+) mà `Boosters` ẩn thì xếp `Daily` + `No Ads` thành 2 tầng ngang cột trái (`-curTopHex` / `-curBotHex`), xoá hẳn lỗ trống `~230 px` giữa cột phải.
- **Bước 2 — Test Vòng 4 Trạm 7 (`TEST-LOOP.md` — `Thẻ thắng, thua, OOPS, chơi tiếp, chuỗi thắng`, vai "người vừa thua sát", trên ảnh PASS `cg-good-20270102-010719-61157-5837`: `uxtour` 12b/13/14/15/16 + `vitri` 14/15 + `u320` 05 + `655a625a` `crop-lose/oops`, theo `LEAD-4` không chạy adb):**
  - Ghi dòng Vòng 4 Trạm 7 vào `sessions.csv` và 2 phát hiện mới vào `findings.csv`: **`F100`** (sev 2, khai: tim `−1` bật ngay trên thẻ thua L20+ dù thực tế chỉ mất mạng khi từ chối Continue / bấm Try Again hay Home) và **`F101`** (sev 2, gemini: node spacer `rvSp` ở `Overlays.cs:2649-2650` tạo khe trống `24*k` thừa giữa icon TNT nhỏ và chữ `Free +3`). Xác nhận viền ló gói bên phải `Continue?` là có chủ ý theo `U-321(1)` (`~14 pt peek`).
  - Trạm kế: **Vòng 4 Trạm 8 (`Đo vị trí so với mẫu U-302`)**.
- **Cần kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp:**
  1. `refresh_unity`: 0 lỗi compile/warning, Console 0, kiểm cả 16 shader sạch (`HybridCasualToy.shader`).
  2. **Kiểm đo HSV `U-346` v2 (`f813891b`) bắt buộc theo `test-20270102-0107.md` §2:** đo trực tiếp **L14 Dome Opera** (vòm đồng xanh `S≈0.829, V≈0.840` & thân vàng `S≈0.509, V≈0.914`, lệch `≤ 5 %`) và **L05 Red Barn** (silo cam `S≈0.788, V≈0.931`, lệch `≤ 5 %`), chụp **L45 Glass Keep** mặt trước + sau nổ xác nhận đế xám thép sạch xanh bạc hà & cổng sảnh gọn, kèm ảnh trước/sau L08, L15, L17, L22, L25–L28, L32, L42.
  3. **Kiểm `F094` + `F097` (`3e89ded2`):** chụp `Continue?` có `Rescue Pack` + `offerPager` ở `1320` & `1080` xác nhận khe hở sạch trên viên con mắt; chụp Home khi `No Ads` bật & `Boosters` ẩn (L7–L8) xác nhận 2 tầng ngang cột trái không còn lỗ `230 px`; chạy `iap.cs`, `u319.cs`, `u312.cs`, `m6gate.py`.

---

# notes-gemini — PREP 2027-01-02 01:19–01:30 (`wt-gemini`, KHÔNG merge `ws-unity` vì `commit_awaiting_verdict: 655a625a` đang được Claude chấm ở `37cb1cd1`, và KHÔNG sửa thêm C# trên nền cũ `a0ec717d` để tránh xung đột merge với 8 commit `82fe1a35..bc34b0a4`; chẩn đoán chính xác nguyên nhân gốc phản hồi Lead 01:12 về khối đế xanh ngọc **`U-346` L45** `22-L45-front.png` + hoàn tất **Vòng 4 Trạm 6** (`Home/Map/DailyGift/LevelChest/Settings`, vai "người quay lại sau 3 ngày", ghi `sessions.csv` & 3 phát hiện mới **`F097`/`F098`/`F099`** vào `findings.csv`); `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/`):
- **Bước 1 — Chẩn đoán triệt để lỗi Lead 01:12 (`LEAD-NOTES.md`: khối đế `L45` trong `22-L45-front.png` vẫn xanh ngọc thay vì xám thép, sẵn vá trong 2 phút ở lượt `GO ROLE=build` kế tiếp):**
  - **Đo trực tiếp trên `mac-shots/20270102-u346/22-L45-front.png`:** tháp kính trên (`g7uPtCore`, dùng `GetWindowGlassMat` `WindowGlass.shader` tại `CityBackdrop.cs:8153`) lên đúng màu xám thép mát **`#76919A`** (`RGB 118, 145, 154`), trong khi khối đế 38 khối (`g7uGcov` 20 tường + `g7uGcovR` 18 mái, `CityBackdrop.cs:3596-3605`) vẫn ra xanh ngọc rực **`#72B8AD`** (`RGB 114, 184, 173`) / **`#75A79B`**!
  - **3 nguyên nhân cộng dồn đã xác minh trong mã `bc34b0a4`:**
    1. Màu gán `Hex32(0x7F, 0xA9, 0xB0)` tự thân vẫn mang sắc xanh ngọc (`G=169, B=176` vượt `R=127` tới `+49`, hue `189°`).
    2. `GetSkinMat("tx-glass", ..., 0.68f)` chạy qua **`HybridCasualToy.shader`** (không phải `WindowGlass.shader` như thân tháp trên): `texDesat=0.68f` vẫn giữ lại `32 %` sắc xanh cyan gốc của `tx-glass.png`, rồi `HybridCasualToy.shader:777` cộng thêm **`postSat = 1.14`** vibrance lift trên vật liệu bão hoà thấp + ánh sáng mặt trời ấm đẩy `#7FA9B0` thành xanh ngọc sáng `#72B8AD` trên cả tường lẫn mặt mái `g7uGcovR`!
  - **Cách vá chính xác (`CityBackdrop.cs:3596-3605`, 2 dòng — 0 đổi vật lý/JSON):**
    - Tường kính đế `k == "g7uGcov"`: chuyển sang **`GetWindowGlassMat(Hex32(0x6C, 0x83, 0x92), true, true)`** (cùng `WindowGlass.shader` hệ xám thép của thân tháp `RetintGlassKeepCore`, đậm hơn thân trên một nấc nhẹ để giữ chân đế vững, `0` xanh ngọc!).
    - Mái kính/sàn đế `k == "g7uGcovR"`: dùng **`GetSkinMat("tx-steel", Hex32(0x7A, 0x87, 0x94), 0.92f, 0.78f, 0.24f)`** (sàn mái thép xám lạnh `R≈122, G≈135, B≈148`, `desat=0.92` không còn mảng mái xanh ngọc chói nắng!).
    - Đồng bộ với bản đồ `U-347` `kts/L45.json`: khi `g7uGcov` đã có sẵn `kd` sảnh `#3d4b56/#224049`, bỏ qua `BuildGlassKeepEntrance(m)` tránh chồng 2 cửa.
- **Bước 2 — Test Vòng 4 Trạm 6 (`TEST-LOOP.md` — `Home, Map, quà ngày, cài đặt`, vai "người quay lại sau 3 ngày", trên bộ ảnh mới nhất `655a625a/37cb1cd1`: `20270102-vitri` 01/02/03/05/09/10/11/16 + `uxtour` 00/01/02/03 + `655a625a` `home/crop-home-topbar`, theo `LEAD-4` không chạy adb):**
  - Ghi dòng Vòng 4 Trạm 6 vào `sessions.csv` (xác nhận thanh trên Home sạch viền/đều khe, L10 đẩy ví xu sang trái gọn, Daily Gift Day 7 canh giữa đóng `F086`, City Map Area 4 khớp L31 đóng `F083` & ví xu 9,999,999 1 dòng, Level Chest & Settings sạch đẹp) và 3 phát hiện mới vào `findings.csv` sẵn sửa ngay sau khi `655a625a` có verdict:
    1. **`F097` (sev 3, gemini, `mac-shots/20270102-vitri/01-home-L31-lives.jpg`):** trong `Screens.cs:1850-1862`, nhánh `if (showNoAdsNow)` luôn xếp 3 tầng `r0/r1/r2` mà **không kiểm `boostsGo.activeSelf`**, nên khi `No Ads` hiện (từ L7+) mà `Boosters` ẩn (chặng L7–L8 hoặc save chưa mở booster), `No Ads` bị đẩy xuống đáy tạo lỗ trống `~230 px` giữa cột phải và lệch độ cao với cột trái. **Vá chính xác (`Screens.cs:1850-1867`):** thêm `bool showBoostsNow = boostsGo != null && boostsGo.activeSelf;` — chỉ xếp 3 tầng khi `showNoAdsNow && showBoostsNow`; nếu `!showBoostsNow` thì xếp 2 tầng ngang cột trái (`dailyRt` `-curTopHex`, `noAdsRt` `-curBotHex`).
    2. **`F098` (sev 2, gemini, `mac-shots/20270102-vitri/05-map-L31-9m.jpg`):** chip `Area 4 · Lv.26–32` (`Screens.cs:3004`, `y=-13*mapK`) chạm sát móc ổ khoá `ic-lock` đỉnh nút `32` (sẽ đè mạnh hơn nếu đỉnh trang là `Hard`/`Boss`). **Vá:** kéo `mapAreaChip` lên `-6f*mapK` (`h=22f*mapK`) & hạ tung độ nút đỉnh `~2.5%H` bảo đảm khe `≥ 16 px`.
    3. **`F099` (sev 2, gemini, `mac-shots/20270102-vitri/03-home-L34-hard-streak.jpg`):** icon `No Ads` (`ui-ic-no-ads`) là khung phát video xám mờ phẳng + gạch đỏ mảnh trên lục giác xanh sáng, độ tương phản thấp và lệch tông 3D bóng của Chest/Daily/Boosters → vẽ lại 512 px 3D bóng (thẻ `AD`/TV có viền vàng nổi + vòng cấm đỏ 3D dày có bóng mềm).
  - Trạm kế: **Vòng 4 Trạm 7 (`Thẻ thắng, thua, OOPS, chơi tiếp, chuỗi thắng`)**.
- **Thứ tự ưu tiên khi vào lượt `GO ROLE=build` kế tiếp (sau khi `655a625a` có verdict):**
  1. Nếu Claude `REJECT` mục nào trong `655a625a`: vá sạch đúng mục đó trước.
  2. Vá **Lead 01:12 `U-346` L45 đế xanh ngọc** (`CityBackdrop.cs:3596-3605` → `WindowGlass` `#6C8392` + mái thép `#7A8794`) + 2 lỗi sev 3 mới phát hiện: **`F094`** (`Overlays.cs:3060-3079` pager đè nút con mắt `Continue?`) & **`F097`** (`Screens.cs:1850-1867` hở lỗ cột phải Home khi `No Ads` bật mà `Boosters` ẩn), kèm gói nhỏ **`F095`/`F096`/`F098`/`F099`**.
  3. Rồi làm `U-259` (chơi mù L8/L17) / `U-332` (nếu Khai chốt `bang4.jpg`) / `U-347` skin `L30 E1/E2/U` khi Claude hạ cánh `U-347`.

---

# notes-gemini — PREP 2027-01-02 01:09–01:20 (`wt-gemini`, KHÔNG merge `ws-unity` vì `commit_awaiting_verdict: 655a625a` của chính Gemini đang được Claude chấm ở `37cb1cd1`, và KHÔNG sửa thêm file C# trên nền cũ `a0ec717d` đã gộp vào `ws-unity` ở `2f994ac6` để tránh 100 % xung đột merge với 8 commit mới `82fe1a35..bc34b0a4` khi `655a625a` PASS; hoàn tất **Vòng 4 Trạm 5** (`Shop/Starter/Piggy/Bundles/Boosters/Coins/GetMore/CoinShortage/Continue/MoreLives` trên bộ ảnh mới nhất `655a625a`, ghi `sessions.csv` & 3 phát hiện mới `F094`/`F095`/`F096` vào `findings.csv`) + chuẩn bị bản thiết kế kỹ thuật chi tiết `U-347` cho 4 màn `L30/L28/L26/L45` từ `run/plan-3010/levels/json/kts/` + rà các mục phụ còn lại của `KIEN-TRUC-SU-0101.md` §6; `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/`):
- **Bước 1 — Chuẩn bị bản đồ kỹ thuật `U-347` (da cho `L30` `E1`/`E2`/`U` & kiểm tương thích `L28`/`L26`/`L45` từ `run/plan-3010/levels/json/kts/` + `bo-cuc-4-man.jpg`, sẵn sàng áp trong <10 phút ngay khi Claude đưa `U-347` vào `ws-unity`):**
  1. **`L30 Lift Bridge` (`kts/L30.json`, 184 → 181 khối):** bỏ `bid=P` & `bid=Y`, thêm mới **`E1`** (`28` khối: `base`, `g7uGwPier`, `g7uGwWall`, `a1mdB`), **`E2`** (`19` khối: `base`, `bk`, `bkw`, `a1mdB`), và **`U`** (`1` khối `base` sân lát có `34` `kd` gồm đá `#a49d90/#d6d1c5/#c9c3b6` + vạch vàng an toàn `#e9b93d`). **Điểm bẫy cần vá ngay trong `CityBackdrop.cs` (`isLiftBridge`, ~5508):** JSON gốc của `E1`/`E2` vẫn gán `color` gạch đỏ `#c9583a`/`#d9714a`/`#c66a48` trong khi vỏ `kd` là bê tông cảng mát `#cdd5de`/`#aeb9c5` + cửa kính `#406079` + mái đỏ thẫm `#a83226`/`#7e221c` đồng bộ tháp đôi `T1/T2`! Phải thêm nhánh `else if (bid == "E1" || bid == "E2")` với `tx-concrete` mát (`#B4C0CC` tường, `#8E9CAE` trụ, `#A83226` mái) và `blockFragSpec` tương ứng để khi `E1`/`E2` vỡ ra đúng lõi bê tông/ngói thẫm, không lóe lõi cam gạch; nhánh `bid == "U"` dùng `tx-stone` mờ nhẹ (giữ nguyên `#e9b93d`).
  2. **`L45 Glass Keep` (`kts/L45.json`, 128 → 129 khối):** thêm `bid=U` (`base` sân lát `23` `kd` `#a49d90/#d6d1c5/#c9c3b6`) và tích hợp sẵn cửa sảnh + mái che kính-thép (`#3d4b56`, `#224049`, `#ffe3a3`, `#e9a52a`) trực tiếp trong `kd` của `bid=G` `g7uGcov` (để khi kính vỡ thì cửa/mái che biến mất gọn). **Điểm bẫy cần vá trong `CityBackdrop.cs:8213`:** khi `U-347` L45 vào game, kiểm tra `g7uGcov` đã có `kd` màu `#3d4b56`/`#224049` chưa → nếu có thì bỏ qua cổng procedural `AddL45LobbyEntrancePortal` của `U-346` (tránh hai cửa chồng nhau) và bảo toàn bảng màu `#3d4b56/#224049/#ffe3a3` không bị retint.
  3. **`L28 Tank Farm` (`105→106`) & `L26 Harbour Control` (`114→121`):** cả hai chỉ thêm `bid=U` (`base` sân lát kỹ thuật; `L26` thêm `6` container `prop=true` trên đất thay vì trên nóc nhà đá) → giữ nguyên toàn bộ nhánh skin `U-346`, chỉ áp `tx-stone` mịn cho `bid == "U"` `base`.
  4. **Rà `KIEN-TRUC-SU-0101.md` §6 (nếu Khai duyệt đợt 2 cho `U-346`):** `L18 Gate Keep` (`CityBackdrop.cs:3084`) cố tình ẩn kim đồng hồ để đọc như ô hoa thị Gothic (có thể thêm nan hoa thị hoặc phục hồi kim sáng nếu Khai muốn), `L20` cửa sổ hoa hồng đưa ra trước khe, và sân lát phẳng `0` collider nối toà cho `L14`/`L21`/`L47`.
- **Bước 2 — Test Vòng 4 Trạm 5 (`TEST-LOOP.md` — `Shop, gói, ví, thiếu xu, heo đất`, vai "người định mua lần đầu", trên bộ ảnh mới nhất `655a625a`: `uxtour` 01:09 + `20270102-vitri` 00:25 + `20270102-u320` 00:34, theo `LEAD-4` không chạy adb):**
  - Ghi dòng Vòng 4 Trạm 5 vào `sessions.csv` (xác nhận bước nhảy lớn về độ sạch/tin cậy sau `U-337`/`U-333`/`VI-TRI-0101`/`U-320`, `F091` đã đóng) và 3 phát hiện mới vào `findings.csv` sẵn sửa ngay sau khi `655a625a` PASS:
    1. **`F094` (sev 3, gemini, `mac-shots/uxtour/14-continue-coins.jpg`):** thanh chấm chuyển gói `• • >` (`offerPager`) chạm đè lên đỉnh viên nút con mắt `Hold to See` (`eyePill`, cao `42*k`) trên `Continue?` vì `Overlays.cs:3073` kẹp `stageTargetScale >= 0.88f` khiến `visualH > availVisualH` ép `loseStage` vượt quá `minBotY`. **Vá chính xác:** hạ sàn `stageTargetScale` xuống `0.82f` (hoặc giảm `stageVlg.spacing` `12→8*k` & `offerH` `224→212*k` khi `multiOffer`), bảo đảm hở sạch `≥ 14*k` giữa đáy `offerPager` và đỉnh `eyePill`.
    2. **`F095` (sev 2, gemini, `mac-shots/uxtour/14-continue-coins.jpg`):** thẻ `Rescue Pack`/`Rescue Mega` trên `Continue?` vẫn hở viền kem dày `15*k/22*k` quanh dải xanh đáy (`Overlays.cs:2868`) chưa khớp `Screens.cs:4476` của Shop `Booster Bundle` sau `VI-TRI #17`.
    3. **`F096` (sev 2, gemini, `mac-shots/20270102-vitri/07-shop-boosters.jpg`):** huy hiệu số lượng đang có trên hàng booster lẻ ở Shop (`Screens.cs:4236`) dùng chấm đỏ cảnh báo `ui-k-badge-red` cạnh `×3` dễ nhầm với chấm thông báo/giới hạn mua → đổi sang tông xanh hải quân/xám trầm tách biệt chấm đỏ thông báo.
  - Trạm kế: **Vòng 4 Trạm 6 (`Home, Map, quà ngày, cài đặt`)**.
- **Lưu ý cho lượt `GO ROLE=build` kế tiếp:**
  - Nếu `655a625a` PASS: kéo ngay `F094` (`Overlays.cs:3060-3079`), `F095` (`Overlays.cs:2868`), `F096` (`Screens.cs:4236`) + làm `U-259` (chơi mù L8/L17) hoặc `U-332` (nếu Khai duyệt `bang4.jpg`) / `U-347` skin `L30 E1/E2/U` khi Claude hạ cánh `U-347`.
  - Nếu Claude có `REJECT` mục nào trong `655a625a`: ưu tiên vá sạch đúng mục bị trả về trước.

---

# notes-gemini — PREP 2027-01-01 22:54–23:20 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-220701-61157-27684` — KHÔNG merge `ws-unity` vì Claude đang build `U-328`; bổ sung trọn **3 commit art/UX độc lập mới** theo chốt Khai 22:56 & 22:10: **`U-333` phần 2 (`7567ac8b`)** áp đủ danh sách 22:45 `chu-royal-so-minh.jpg`, **`U-335` (`29f206c6`)** cục Wrecking Ball đen bóng + xích bạc sáng + `WreckingBallMetal.shader` + sửa triệt để `F090`/`F093` & mảnh bụi đúng màu toà, và **`U-337` (`2c9a9a68`)** mở rộng vành vàng mảnh + viền nâu hairline đồng bộ cho trọn bộ chrome Home & Play HUD trong `V3ChromeGenerator.cs` + hoàn tất **Vòng 4 Trạm 4** (`L31–L51`, vai "người giỏi", ghi `sessions.csv` & `F092`/`F093` vào `findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` mọi file C#/shader, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/`):
- **Bước 1 — 3 commit art/UX độc lập bổ sung trên `wt-gemini`:**
  1. **`7567ac8b` (`U-333` phần 2 — `Hud.cs`, `Overlays.cs`, `Screens.cs`, +89/−129 dòng, đúng `LEAD-NOTES.md` 22:45 & chốt Khai 22:56 "ok chốt thử đi"):**
     - **Trong lúc chơi (`Hud.cs`):** bỏ bảng `Level N`/`Boss · Lv.N` (`lvTagBg`) và kéo thanh `%` lên thẳng hàng nút Pause (`y=-22*k`); ẩn ví xu trên HUD (vẫn giữ biến/node `coinN` cập nhật nền để `wallet.cs` reflection `fHud` không lỗi; ví xu vẫn hiện trên mọi thẻ mua/Shop/Continue/MoreLives); giữ chữ `85%` ở `L1–L3`, từ `L4+` chỉ giữ vạch xanh; ẩn chip `0/5%` khi nhà xanh còn nguyên (`hasKeepRules` + `KeepLive`: chỉ bật chip & dịch thanh `%` khi `v > 0`, kèm nảy nhẹ, `0` đổi luật/ngưỡng OOPS). Lưu `Hud.CurrentLevelLabel` cho thẻ Pause.
     - **Thẻ Pause & Mở món mới (`Overlays.cs`):** thêm dòng tên màn `CurrentLevelLabel` (vàng nhạt nét) ngay trên ô cài đặt trong `Pause`; bỏ ví xu top-left và dòng giải thích dưới hình trên cả `NewCard` lẫn `UnlockCard`, canh giữa lại thẻ gọn.
     - **Home (`Screens.cs`):** bỏ hẳn thanh `Area 2 · 10/10` (`areaPill`, xoá luôn field `areaText`/`areaBarFill` tránh warning CS0649); dời `livesPill` lên đúng khe thanh trên giữa `avatar` và `coinPill` (cùng hàng `y=-(curTopOff+9*ks)`, cao `59*ks`, dấu `+` xanh dưới tim giống ví xu, **giữ nguyên đường dẫn `home/col/livesPill` + `ic/n`, `tm`, `plus`** để `u319.cs` đạt `100 %`).
  2. **`29f206c6` (`U-335` + `F090`/`F093` — `Fx.cs` + `Assets/Resources/Shaders/WreckingBallMetal.shader`, +226/−70 dòng, theo chốt Khai 22:10 "cục ĐEN bóng, dây xích BẠC"):**
     - Viết mới `WreckingBallMetal.shader` (compile sạch, `0` texture ngoài): hai chế độ `_Metallic=0` (cục đen tuyền bóng gương `#0D1016` có điểm sáng studio trên-trái cố định theo camera + rim bạc sắc nét tách mọi nền) và `_Metallic=1` (xích & nắp chỏm bạc chrome `#DEE6F0` chuyển sắc trời/đất sáng rõ từng mắt xích tới mép trên màn).
     - `DecorateBallVisual`: bỏ đai xám + 8 đinh tán kiểu cũ, giữ cầu đen bóng trơn + nắp chỏm bạc + clevis/chốt bạc khớp icon `G2/ic-ball.png`.
     - **Đóng `F090`:** đổi `boosterRibbonMat` từ `TntXray` sang `Sprites/Default` + texture vệt bạc mềm `MakeBallTrailTex` có `ZTest LEqual` (`renderQueue=3015`) và neo lùi sau mặt sau quả cầu (`-tangN * ballWorldRadius * 0.88f * u`) → `0` mảng nêm xám cắt xuyên mặt trước quả cầu 3D.
     - **Đóng `F093`:** đổi `ballChainMat` X-ray sang bạc sáng mát (`#C2D6F0` + viền trắng) và thu hẹp `LineRenderer` xuống `0.15 * BallSizeK` (hết sọc vàng cam trên xích); `ballXrayMat` đổi sang lõi đen tuyền viền bạc sắc.
     - **Hiệu ứng va chạm theo màu toà:** dùng `FindNearestMember` + `EffectiveBlockColor` + `SpawnMaterialDebrisBurst` bắn `N(16)` (và `N(8)` khi xuyên) mảnh 3D + bụi đúng màu vật liệu toà bay dọc hướng vung `fwd`.
  3. **`2c9a9a68` (`U-337` — `Assets/Editor/V3ChromeGenerator.cs`, +184 dòng):**
     - Mở rộng `GenerateU314Chrome3x()` sinh luôn toàn bộ 16 sprite chrome Home & Play HUD (`ui-k-home-pill-cream`, `ui-k-home-gear-frame`, `ui-k-home-avatar-rim`, `ui-k-cta-{normal,hard,boss}`, `ui-k-hex-{blue,amber}`, `ui-k2-hud-{pause,meter,dock,dock-mask,boost-off,boost-on}`, `ui-k2-btn-blast-{red,grey}`) ở đúng kích thước pixel & lề 9-slice hiện tại với vành vàng giảm nửa + viền nâu ngoài hairline (`1.5 px @2x` / `2.25 px @3x`). Chạy 1 lần `CityBlast/Generate U-314 3x HD UI Chrome Sprites` trong lượt `GO ROLE=build` là đồng bộ 100 % cả 9 màn!
- **Bước 2 — Test Vòng 4 Trạm 4 (`TEST-LOOP.md` — `L31–L51`, vai "người giỏi", trên ảnh PASS `cg-good-20270101-220701-61157-27684`, theo `LEAD-4` không chạy adb):**
  - Soi bộ ảnh mới `u334` (`hit-l45`, `strip-l45`, `crop-chain-xray-1to1`, `u334-bench.txt`), `u301-L51` (`q0`, `settled`), `u317-F077` (`L40`, `L43`, `L45`), `u317-F073` (`L35`), `u329` (`L40` 99%): ghi nhận bước tiến lớn của `L51 Lantern Street` & đống đổ đặc khối `U-329`+`F077`; ghi dòng Vòng 4 Trạm 4 vào `sessions.csv` và 2 phát hiện **`F092`** (sev 3, claude, `dup U-334`: cú Ball 1 vào thân L45/L40 chỉ 1.5–1.6% rồi cú 2 nhảy thẳng 87.4%) và **`F093`** (sev 2, gemini, `dup U-335`: dây X-ray vàng cam phẳng sau toà, đã vá sẵn ở `29f206c6`). Trạm kế: **Vòng 4 Trạm 5 (`Shop, gói, ví, thiếu xu, heo đất`)**.
- **Thứ tự kiểm & nộp trong lượt `GO ROLE=build` kế tiếp (đúng `LEAD-NOTES.md` 22:56):**
  1. `refresh_unity` (sinh `.meta` cho `WreckingBallMetal.shader`, kiểm 0 lỗi compile/warning) →
  2. **`U-339` (`22a9913c`) + `U-340` (`681f7b4d`)** →
  3. **`U-341` (`c2c52b49` + `F085` `7e57c017`)** →
  4. **`U-337` (`e3a6d28c` + `2c9a9a68` → chạy menu `CityBlast/Generate U-314 3x HD UI Chrome Sprites`, commit PNG, chụp trước–sau 9 màn 1320)** →
  5. **`U-333` (`b0395589` + `7567ac8b` + `F088` `5f1154cc` → kiểm `u319.cs`, `wallet.cs`, `iap.cs`, chụp đủ 9 màn & bảng chuỗi 27 ảnh uxtour)** →
  6. **`U-338` (`f461e401` + `eeee252d` + `aa52a031` + `cfda1861`)** →
  7. **`U-335` (`29f206c6` — chụp dải 6 khung L20 & L45 + crop 1:1 cầu đen bóng / xích bạc / 0 nêm xám `F090` / 0 sọc vàng `F093`)**, `U-329` follow-up (`e6259b53`) & `U-342` (`ce32d820`).

---

# notes-gemini — PREP 2027-01-01 22:34–22:58 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-220701-61157-27684` (`227dd6d5`, kéo về `U-319` mạng tim + `U-334` Wrecking Ball 6.0 m, gỡ 2 xung đột `Screens.cs` giữ trọn cả `U-319` lẫn `U-338`) + hoàn tất ưu tiên #1 **`U-332` Quả lắc G2 dây bạc + quả đen bóng** (`booster-mau/G2/ic-ball.png` `512×512` & `booster-mau/bang4.jpg` `1960×1180`, không commit, chờ Khai xem) + chuẩn bị trọn 2 commit mới theo chốt Khai 22:35/22:38 (**`U-333` `b0395589`** cắt chữ thừa/che/lặp theo `chu-bo-them.jpg` trên `Screens.cs`/`Overlays.cs`/`Hud.cs` và **`U-337` `e3a6d28c`** giảm nửa vành vàng & viền nâu mảnh trên `V3ChromeGenerator.cs`, sẵn chạy regen trong Unity) + hoàn tất **Vòng 4 Trạm 3** (`L16–L30`, soi bộ ảnh mới `U-319` & `U-334`, ghi `sessions.csv` & `F090`/`F091`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 7 file C#, `0` Unity MCP, `0` đụng `Game.cs` hay `kieu-chu-mau.jpg`/`U-336`):
- **Bước 1 — Ưu tiên #1 `U-332` Quả lắc G2 (dây xích BẠC + quả ĐEN bóng, `LEAD-NOTES.md` 22:12, không commit):**
  - Xuất nguồn trong suốt `512×512` tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/booster-mau/G2/ic-ball.png` (giữ khớp `1 px` hình/góc/vệt vung/độ bóng của `G/ic-ball.png`, khoét sạch `4,344` pixel lỗ mắt xích, `0` viền mực đen, `0` ngòi lửa/vũ khí, quả đen bóng thật có specular trắng rõ + viền sáng bạc mảnh tách nền xanh HUD `175.8` / ô kem `306.3` / nền tối `97.6`, vệt vung bạc trong sáng) và ảnh bảng so **`booster-mau/bang4.jpg`** (`1960×1180`: G cũ vs G2, cỡ lớn 180 px 3 nền, cỡ thật `54 px` 3 nền, `74 px` Shop/Rescue, và trọn bộ 4 icon G + Ball G2), kèm cập nhật `booster-mau/README.md`. Đã soi 1:1 sạch hoàn toàn. CHƯA gắn vào game tới khi Khai duyệt.
- **Bước 2 — 2 commit art/UX độc lập mới trên `wt-gemini` (theo chốt Khai 22:35 & `LEAD-NOTES.md` 22:33/22:38):**
  1. **`b0395589` (`U-333` — `Screens.cs`, `Overlays.cs`, `Hud.cs`, +145/−336 dòng, cân ngoặc `(0,0,0)`, giữ trọn tên node cho `iap.cs`/`u319.cs`/`u312.cs`/`u307b.cs`):**
     - **Home:** bỏ `"Area N · "` còn `x/10`; bỏ biển tên `Chest`/`Starter`/`Daily`/`Boosters`/`No Ads` (giữ tên node `side_*`, phóng icon ~10 %, kéo chấm rương & đồng hồ sát hex); chạm tim đầy đổi từ toast `"Lives are full!"` đè lên `Level 20` sang nhịp tim nảy nhẹ (`UI.Bump`).
     - **Trước màn:** bỏ `"Boosters"`, bỏ 4 tên booster dưới ô, bỏ nhãn `Lv.12`/`Lv.31` trên ô khoá (giữ ổ khoá giữa ô, chạm vào vẫn toast `"Unlocks at Lv.N"`), thu gọn chiều cao ô kem cho 4 ô cân giữa.
     - **Thua / Continue / Oops:** bỏ `"N buildings still up!"` ở `Not Quite!`; đổi chữ `"Hold to See"` sang pill biểu tượng con mắt `ui-ic-white-eye` (giữ tên node `hold` & cơ chế giữ xem ở cả `Continue?`, `Not Quite!`, `Oops!`); đổi `"Free +3 TNT"` → `"Free +3"`; bỏ `"Need N"` trên `Continue?`, `Get More`, `More Lives`, và `Shop` (số đỏ đã báo thiếu xu, căn giữa nút sạch); bỏ tên `Ball`/`Net`/`Strike` dưới ô trong gói `Rescue`/`Starter`/`Mega`/`Demolition`/`Booster Bundle`.
     - **Shop / Rương / Mở khoá / HUD:** bỏ biển đỏ `"Special Offers"`, bỏ tiêu đề `"Bundles"`/`"Boosters"`/`"Coin Packs"` (giữ neo rỗng `sec_Boosters` để Home > Boosters vẫn cuộn đúng chỗ), bỏ `"Ready to break!"`/`"Full!"` ở Piggy Bank, thay `"Owned: N"` bằng huy hiệu số góc trên ô booster; `Get More` bỏ dòng giải thích; `Level Chest` đổi `"Play Level N"` → `"Play"`; `NewCard` & `UnlockCard` bỏ `"New Material!/Booster!"` đưa TÊN lên làm tiêu đề lớn phía trên; `Hud.cs` bỏ `"Net up · Place TNT"` / `"Net up · Tap BLAST!"` và bỏ `+1%` trên `SMASH!`/`STRIKE!`.
     - **Lưu ý phần trong `Game.cs` (ngoài vùng `relay.sh` của Gemini):** `Game.cs:1836` (`"Hit what still stands."`, đã ghi `F089`) và `"Blast again!"` / `"N TNT left..."` sau L3 (`U-310`/`U-92`) nhờ Claude tắt sau L3; tương tự `U-340` (`Fx.cs` `681f7b4d` đã ẩn 100 % `TntBlastRing`, còn xoá hẳn hàm `CreateGroundBlastRing`/`MakeDashedRingMat` trong `Game.cs` cần Claude hoặc ngoại lệ `relay.sh`).
  2. **`e3a6d28c` (`U-337` — `Assets/Editor/V3ChromeGenerator.cs`, +36/−29 dòng, cân ngoặc `(0,0,0)`):**
     - Giữ nguyên khung cong, sọc chéo, vành vàng, nút `✕`, bố cục và màu; giảm nửa độ dày vành vàng (`14–16 → 7–8 px @2x`), giảm nét nâu ngoài từ `6 px` xuống `1.5 px` (hairline), giảm viền trong `6–10 → 2–3 px` cho toàn bộ 35 sprite K1/K2 trong `GenerateU314Chrome3x()` (thẻ xanh/tím/đỏ + `ui-k-card-mask` inset `28→11`, bảng tên cong, nút xanh lá/xanh dương/xám, nút `✕`, khung gói/rương/Shop/Day 7, ô quà ngày, ô booster trước màn, tem Bonus, ô kem, ví xu, nút `+`).
     - **Cần làm ngay đầu lượt `GO ROLE=build`:** chạy menu `CityBlast/Generate U-314 3x HD UI Chrome Sprites` để sinh lại các PNG 3x HD, đồng thời làm mỏng viền đồng bộ cho cụm sprite Home/HUD (`ui-k-home-pill-cream`, `ui-k-cta-*`, `ui-k-hex-*`, `ui-k2-hud-*`, `ui-k2-btn-blast-*`), rồi chụp bộ ảnh trước–sau 9 màn `1320×2868`!
- **Bước 3 — Test Vòng 4 Trạm 3 (`TEST-LOOP.md` — `L16–L30`, vai "người chơi bình thường", trên ảnh PASS `cg-good-20270101-220701-61157-27684`, theo `LEAD-4` không chạy adb):**
  - Soi trọn bộ ảnh mới `u319/` (Home L20 & More Lives 1320) và `u334/` (`hit-l20`, `strip-l20`, `crop-ball-1to1-1320`): xác nhận cú Ball 6.0 m & dây vượt mép trên cực đã mắt; ghi dòng Vòng 4 Trạm 3 vào `sessions.csv` và 2 phát hiện mới vào `findings.csv`: **`F090`** (sev 3, `dup_of=U-335`: `BallTrail` cắt nêm xám qua vỏ cục 3D & vật liệu vẫn là cục xám đinh tán cũ) và **`F091`** (sev 2, `dup_of=U-320`: `More Lives` khi `0` xu chưa đảo `Free +1` lên nút xanh lá trên cùng như `Continue?`/`Get More`). Trạm kế: **Vòng 4 Trạm 4 (`L31–hết`)**.
- **Thứ tự kiểm & nộp trong lượt `GO ROLE=build` kế tiếp (đúng `LEAD-NOTES.md` 22:38):**
  1. `U-339` (`22a9913c`) + `U-340` (`681f7b4d`) → 2. `U-341` (`c2c52b49` + `F085` `7e57c017`) → 3. `U-337` (`e3a6d28c` + chạy `GenerateU314Chrome3x` + làm mỏng viền Home/HUD + chụp trước–sau 9 màn 1320) → 4. `U-333` (`b0395589` + `F088` `5f1154cc` + bảng chuỗi 27 ảnh uxtour & 9 màn) → 5. `U-338` (`f461e401` + `eeee252d` + `aa52a031` + `cfda1861`) → 6. `U-329` follow-up (`e6259b53`) & `U-342` (`ce32d820`), rồi sang `U-320` & `U-335`.

---

# notes-gemini — PREP 2027-01-01 21:59–22:06 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-205207-61157-19391` — KHÔNG merge `ws-unity` vì Claude đang build `U-334`/`U-319`; kiểm toán tĩnh sâu toàn bộ diff `U-338` + `U-342` và bổ sung 1 commit vá 3 lỗi biên thật cho **`U-338`** trong `UIKit.cs` & `Screens.cs` + hoàn tất **Vòng 4 Trạm 2** (`L6–L15`, vai "người ít chơi game", kiểm ảnh PASS mới `U-329`/`U-330`/`U-323`/`U-324`/`uxtour`, ghi `sessions.csv` & **`F089`** vào `findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `0` Unity MCP, `0` đụng mẫu `U-332`/`U-336`/`U-337`/`U-333` chờ Khai gật theo `LEAD-NOTES.md` 21:32):
- **Bước 1 — Kiểm toán tĩnh sâu `U-338` & `U-342`, vá 3 lỗi biên thật trong `U-338` (`UIKit.cs` + `Screens.cs`, +34/−11 dòng):**
  1. **Sửa lỗi giữ ngón đứng yên rồi nhấc tay bị hất trôi Shop (`UIKit.cs`, `UIScrollSwipeRouter.OnEndDrag`):** bản trước luôn lấy `avgVelY = (e.position.y - startPos.y) / totalDt` nếu `|avgVelY| > |velY|`, nên nếu người chơi cuộn chậm Shop xuống 600 px rồi dừng tay đọc gói >0.1 s và nhấc ngón lên (`velY ≈ 0`), Shop bất ngờ bị hất trôi mạnh theo `avgVelY`. Nay theo dõi `pressTime`, `lastMoveTime`, `dragTicks`: chỉ dùng `avgVelY` khi thật sự là cú hất nhanh (`dragTicks <= 1 || totalDt <= 0.22f`) và chỉ nạp quán tính khi ngón vừa di chuyển gần đây (`dragTicks == 0 || now - lastMoveTime <= 0.085f`), dùng `totalDt` tính từ `pressTime` (`≥ 0.03 s`) cho tốc độ hất thật ở `15 fps`.
  2. **Khôi phục vuốt ngang 1 khung trong Shop ở `15 fps` (`UIKit.cs`, `UIScrollSwipeRouter.OnEndDrag`):** khi `!routeHoriz && !routingScroll` mà `|endDPt.x| >= 48 pt` & `|endDPt.x| > |endDPt.y| * 1.35f` trên vùng hợp lệ, chuyển thẳng sang `onHorizEnd(endDPt.x, endDPt.x / flickDt)` thay vì nuốt mất cú vuốt Shop → Home ở FPS thấp.
  3. **Chặn nháy 1 khung tại `(0,0)` khi cam kết vuốt tab 1 khung (`Screens.cs`, `OnTabHorizEnd`):** đặt ngay `toRt.anchoredPosition = new Vector2(toStart, 0f);` trước khi khởi chạy `UI.Tween(0.20f, ...)` để trang đích không chớp đè tại `(0,0)` trong khung trước nhịp tween đầu tiên.
- **Bước 2 — Test Vòng 4 Trạm 2 (`TEST-LOOP.md` — `L6–L15`, vai "người ít chơi game", trên ảnh PASS mới nhất `cg-good-20270101-205207-61157-19391`, theo `LEAD-4` không chạy adb):**
  - Soi trọn cụm ảnh `L6–L15`: `u329-L07/L08-settled-1320.jpg`, `5e907a66/u329-L07-w2plan-660.jpg` & `u330-L07-hud-meter38-crop1to1.png`, `u323/1080-ball-9-shown.jpg` & `1080-dud-8-shown.jpg` (L13 hết TNT còn Ball bật ngay tay chỉ Ball không che số `2` + `"Smash a whole chunk."`), `u324/L11/L14-full-settled.jpg`, `uxtour/07,13,16,18,23,24`, `u330-01-f074-getmore-L4-1320.jpg`.
  - Ghi dòng Vòng 4 Trạm 2 vào `sessions.csv` và phát hiện mới **`F089`** (sev 2, claude, `dup_of=U-333`: `Game.cs:1836` vẫn bật toast `"Hit what still stands."` giữa trời ở L7 đợt 2 trên `5e907a66/u329-L07-w2plan-660.jpg`, trái luật `U-333(i)` không hiện chữ trong màn sau L3 trừ cảnh báo) vào `findings.csv`. Trạm kế: **Vòng 4 Trạm 3 (`L16–L30`)**.
- **Tổng 11 commit art/UX sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp (theo thứ tự `LEAD-NOTES.md` 21:20):**
  1. `U-339` (`22a9913c`) → 2. `U-340` (`681f7b4d`) → 3. `U-341` (`c2c52b49` + `F085` `7e57c017`) → 4. `U-329` follow-up (`e6259b53`) → 5. `U-338` (`f461e401` + `eeee252d` + `aa52a031` + hardening stationary-lift/1-frame-flick) → 6. `U-342` (`ce32d820` skin L31/L32/L34/L35/L36) → 7. `F088` (`5f1154cc` `Tutor` frame-0 hide).

---

# notes-gemini — PREP 2027-01-01 21:49–22:00 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-205207-61157-19391` — KHÔNG merge `ws-unity` vì Claude đang trong ca build `U-319`/`U-334`; kiểm toán tĩnh toàn bộ 8 commit trên `wt-gemini` + bổ sung 2 commit vá gọn độc lập (**`U-338`** xoá `shopShownOfferId` khi vuốt rời Shop để `offer_show` đồng nhất với bấm tab; **`F088`** ẩn `Tutor` `dimImg/ring/hand/label/box` ở khung 0 tới khi `Update()` đặt đúng toạ độ `target()`, xoá chớp đè tâm màn hình `(0,0)` trên `u292/L3-0-swipe.jpg`) + hoàn tất **Vòng 4 Trạm 1** (`L1–L5` từ save trống, kiểm trọn bộ ảnh `U-310` L2 nổ nhiều đợt, ghi `sessions.csv` & `F088` vào `findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `0` Unity MCP, `0` đụng mẫu `U-332`/`U-336`/`U-337`/`U-333` đang chờ Khai gật theo `LEAD-NOTES.md` 21:32):
- **Bước 1 — Kiểm toán tĩnh 8 commit sẵn có & bổ sung 2 commit vá biên sạch trên `wt-gemini`:**
  - Rà soát trực tiếp diff của `Fx.cs` (`U-340`), `Hud.cs` (`U-341`), `Overlays.cs` (`F085`), `UIKit.cs` (`U-338`), `Screens.cs` (`U-338` — xác nhận `SetSiblingIndex(1 + di)` giữ đúng thứ tự Special Offers trên Coin Packs, `SyncPiggyBank(write: false)` chỉ đọc), và `CityBackdrop.cs` (`U-342` nằm sau điều kiện `!m.keep && !m.prop && !m.def.glass && !m.def.hide` nên `87` khối nhà xanh L35 an toàn `100 %`). Kiểm cân ngoặc Python `(0, 0, 0)` cả 6 file C#.
  - Vá thêm 2 điểm biên độc lập:
    1. **`U-338` (`Assets/Scripts/Screens.cs`, +1 dòng):** đặt `if (targetTab != 0) shopShownOfferId = null;` trong `OnTabHorizEnd` `finishCommit` để vuốt rời Shop → Home → Shop vẫn ghi nhận `offer_show` đồng nhất 100 % với bấm tab (`HideAll()`).
    2. **`F088` (`Assets/Scripts/Overlays.cs`, +6 dòng):** khởi tạo `dimImg`, `ring`, `hand`, `label`, `box` của `Tutor.Make()`/`Tutor.Boxed()` ở trạng thái `SetActive(false)` cho tới nhịp `Update()` đầu tiên đặt đúng toạ độ mục tiêu (bảo toàn 100 % `Transform.Find("box")` của `u292.cs` và loại bỏ chớp đè tâm màn hình `(0,0)` khi mở gợi ý L1–L3/L9/L19/L31 và `Hold to See`).
- **Bước 2 — Test Vòng 4 Trạm 1 (`TEST-LOOP.md` — `L1–L5` từ save trống, vai "người chưa chơi bao giờ", theo `LEAD-4` không chạy adb):**
  - Lần đầu soi bộ ảnh mới **`U-310`** (`mac-shots/u310/1320-1pill..8blast3.jpg`, `1080-1pill/4blast.jpg`), `u330-03-f075-meter-2pct-1320.jpg`, `uxtour/25-new-material.jpg` & `13-lose.jpg`, `u317/L03..L05`, `u292/L1..L3`: xác nhận L2 dạy nổ nhiều đợt (`8 TNT left. Blast again!` → `Hit what's left!` → `Tap BLAST!`) rất tự nhiên; thanh 2 % L4 sạch; ghi dòng Vòng 4 Trạm 1 vào `sessions.csv` và **`F088`** (sev 2, gemini, đã vá sẵn) vào `findings.csv`. Trạm kế: **Vòng 4 Trạm 2 (`L6–L15`)**.
- **Tổng 10 commit art/UX sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp (theo thứ tự `LEAD-NOTES.md` 21:20):**
  1. `U-339` (`22a9913c`) → 2. `U-340` (`681f7b4d`) → 3. `U-341` (`c2c52b49` + `F085` `7e57c017`) → 4. `U-329` follow-up (`e6259b53`) → 5. `U-338` (`f461e401` + `eeee252d` + `shopShownOfferId`) → 6. `U-342` (`ce32d820` skin L31/L32/L34/L35/L36) → 7. `F088` (`Tutor` frame-0 hide).

---

# notes-gemini — PREP 2027-01-01 21:39–21:50 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-205207-61157-19391` — KHÔNG merge `ws-unity` vì Claude đang build `U-319` chưa gắn tag `cg-good-*`; kiểm toán tĩnh toàn bộ 7 commit art/UX sẵn sàng trên `wt-gemini` & bổ sung 1 commit gia cố **`U-338` (`eeee252d`)** + chốt trọn **Vòng 3 Trạm 9 Planning** (`proposals-20270101-2145.md` & `sessions.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `0` Unity MCP, `0` đụng mẫu `U-332`/`U-336`/`U-337`/`U-333` chờ Khai gật theo `LEAD-NOTES.md` 21:32):
- **Bước 1 — Kiểm toán tĩnh toàn bộ 7 commit trên `wt-gemini` & gia cố `U-338` (`eeee252d`, `Screens.cs`, +29/−2 dòng):**
  - Đã rà soát kỹ mã nguồn + đối chiếu JSON thực tế cho cả 7 commit trước (`U-339` `22a9913c`, `U-340` `681f7b4d` khớp `TntBlastRing` root object trong `Game.cs:1328`, `U-341` `c2c52b49`, `U-329` `e6259b53`, `U-338` `f461e401`, `U-342` `ce32d820` khớp 5/5 tên & `bid` trong `L31/L32/L34/L35/L36.json` và giữ nguyên `87` khối `keep` L35, `F085` `7e57c017` giữ ẩn HUD suốt cả `Pause` lẫn `PauseStreakWarn` con) + kiểm cân ngoặc `(0,0,0)` cho cả 6 file C#.
  - Phát hiện và vá sẵn 3 lỗi biên thật trong **`U-338`** (`eeee252d`, `Assets/Scripts/Screens.cs`):
    1. **Ngắt giữa chừng tween trượt `0.20 s` (`OnTabHorizDrag`):** nếu người chơi vuốt tiếp trước khi `tabSlideCo` chạy xong `finishCommit()`, tab cũ từng bị bỏ quên `activeSelf=true` ngoài khung → khi ngắt `tabSlideCo`, tắt sạch mọi tab `t != fromTab && t != wantNeighbor` và đặt lại `anchoredPosition = Vector2.zero`.
    2. **Cuộn đầu Shop khi vuốt từ Home (`PrepareTabForSwipe(0)`) & không ghi save khi warmup (`RebuildShopDynamic`):** đặt lại `shopScrollRef.StopMovement(); verticalNormalizedPosition = 1f;` khi kích hoạt Shop từ trạng thái tắt để vuốt Home→Shop luôn thấy đầu Shop; đổi `SyncPiggyBank()` trong `RebuildShopDynamic` sang `SyncPiggyBank(write: trackOfferShow)` để `WarmupTabsRoutine` chạy nền hoàn toàn chỉ đọc (`0` `Save.Write()`).
    3. **Tự làm mới Shop khi gói có hạn hết giờ ngay lúc đang mở Shop (`LateUpdate`):** khi đếm ngược chạm `0` và `OfferTiming.Live` xác nhận `secsLeft <= 0`, xoá `shopDynKey` và gọi `ShowShop()` ngay (đạt đủ yêu cầu `U-338(a)` "hết giờ gói đều phải làm mới", chống vòng lặp vô hạn nếu đồng hồ chưa qua giây).
- **Bước 2 — Hoàn tất Vòng 3 Trạm 9 Planning (`TEST-LOOP.md`, vai "trưởng sản phẩm"):**
  - Tổng hợp trọn vòng 3 (`F074–F087`, `layout-r3-audit.md`, `109.md` Vòng 2–3, `LEAD-NOTES.md` 21:32) thành 5 đề xuất sản phẩm xếp theo Retention & Revenue tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/proposals-20270101-2145.md` và ghi dòng Trạm 9 vào `sessions.csv` (phiên kế bắt đầu **Vòng 4 Trạm 1**).
- **Tổng 8 commit art/UX sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp (theo thứ tự `LEAD-NOTES.md` 21:20):**
  1. `U-339` (`22a9913c`) → 2. `U-340` (`681f7b4d`) → 3. `U-341` (`c2c52b49` + `F085` `7e57c017`) → 4. `U-329` follow-up (`e6259b53`) → 5. `U-338` (`f461e401` + `eeee252d`) → 6. `U-342` (`ce32d820` skin L31/L32/L34/L35/L36).

---

# notes-gemini — PREP 2027-01-01 21:29–21:40 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-205207-61157-19391` + thêm **2 commit art độc lập mới** trên `wt-gemini`: **`U-342`** áo/skin đầy đủ cho 5 màn cuối chưa có nhánh skin trong `CityBackdrop.cs` (`L31 Star Dome`, `L32 The Bullet`, `L34 Rivet Depot`, `L35 Grand Stage`, `L36 Harbour Crane`, đóng `F078`, `0` collider, `0` đổi vật lý/JSON, bảo toàn 100 % nhà xanh L35 & thùng đỏ L34) và **`F085`** ẩn `Hud.I` sau scrim khi mở `Pause` & `PauseStreakWarn` trong `Overlays.cs` + hoàn tất **Vòng 3 Trạm 8** (`layout-r3-audit.md`, đo pixel CoreGraphics trên 8 màn bản PASS `3efaf02c`, xác nhận đạt 8/8 lỗi vòng 2, ghi `F086`/`F087` sev 2 vào `findings.csv` & `sessions.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `0` Unity MCP, `0` đụng mẫu `U-332`/`U-336`/`U-337`/`U-333` đang chờ Khai gật theo `LEAD-NOTES.md` 21:32):
- **Bước 1 — 2 commit art độc lập bổ sung trên `wt-gemini` (nâng tổng lên 7 commit art sẵn sàng cho lượt `GO ROLE=build` kế tiếp):**
  1. **`U-342` (`Assets/Scripts/CityBackdrop.cs`, +395/−1 dòng — đóng `F078`, theo `LEAD-NOTES.md` 21:20):**
     - Bổ sung 5 nhánh skin kiến trúc hoàn chỉnh (`isStarDome` L31, `isTheBullet` L32, `isRivetDepot` L34, `isGrandStage` L35, `isHarbourCrane` L36) kèm đăng ký đủ `blockFragSpec` cho mảnh vỡ đúng màu:
       - **L31 `Star Dome`:** gạch đỏ neon `#FF3000` → gạch Siena cổ điển (`#B65A42/#C2664C` ở nhà tròn `A`, `#BA6347/#C87153` ở tháp `D/E`), cánh gỗ `B/C` sang gỗ tuyết tùng mật ong (`#A87246/#CFA16B`), tháp ngoài `F/G` đá vôi ấm, toàn bộ mái `g7roofL` có vân đá phiến `useWorldUv=true`.
       - **L32 `The Bullet`:** vòm đài thiên văn trắng chói (`dome #cfe3ec/#afcad7` trên `mdC`) → vòm kim loại titan-bạc xước (`#C4CFD9/#8E9EAE`, `tx-steel`, `spec=0.26`, `0` chói trắng, `0` nhầm nhà xanh); hai nhà gạch `B/C` sang gạch terracotta trầm + mái ngói terracotta có vân; nhà gỗ trước `S` sang gỗ sồi dầu + mái đá phiến.
       - **L34 `Rivet Depot`:** tháp trung tâm `A` sang khung thép tán đinh gunmetal (`#4A5868/#6E7B88`, `tx-steel`) + trụ bê tông ấm; nhà kho `B/C/S` sang gạch nâu-đất nung trầm (`#A85942/#B6654C`, `desat=0.70`) tương phản mạnh với 4 thùng nổ đỏ `#ff3b30` (`tank` giữ nguyên 100 %), cửa xanh rêu trầm & mái tôn kẽm đá phiến.
       - **L35 `Grand Stage`:** mặt tiền `F` gạch đỏ kiểu Venetian (`#B65A44/#C2664E`) + hàng cột đá vôi kem `#EFE8DA`; tháp hậu trường & cánh `A/R/D` đá vôi Beaux-Arts; tấm `a1lite` thay lõi cam `#ff8f5e` bằng đá phiến `#546270`/đá vôi `#E5DDCC` (tránh lóe cam khi vỡ theo `U-324`), mái vòm nhỏ phủ đồng xanh rêu `#5B8078` + chóp đồng vàng; 87 khối nhà xanh (`keep=true`) giữ nguyên 100 %.
       - **L36 `Harbour Crane`:** khung cần cẩu `A` sang thép xám gunmetal `#4F5E6E/#58697B` + cabin vàng hổ phách `#D19442`; sà lan `S` gỗ mạn tàu; kho `B/C` gạch bến cảng trầm + cửa xanh rêu; chung cư `D/E` gạch terracotta ấm tách sắc với kho; tháp `F/G` đá vôi + mái đá phiến có vân.
  2. **`F085` (`Assets/Scripts/Overlays.cs`, +1 dòng):** gọi `Screens.I.HideBackdropHudForModal(r.gameObject)` trong `Overlays.Pause` (dùng bộ đếm `U-341` `PushModalHide/PopModalHide`, tự khôi phục khi Resume và tự reset về 0 khi Restart/Home) để cả `Paused` lẫn `Lose Your Streak?` mở từ Pause đều ẩn sạch HUD sau lớp nền tối `88 %`.
- **Bước 2 — Test Vòng 3 Trạm 8 (`TEST-LOOP.md` — `Đo vị trí so với mẫu (U-302)`, vai "thợ kiểm thiết kế", đo pixel CoreGraphics trên bản PASS `3efaf02c`, theo `LEAD-4` không chạy adb):**
  - Ghi bảng đo đầy đủ 8 màn (`Home`, `Play`, `PreLevel`, `Cleared!`, `Continue?`, `Daily Gift`, `Shop`, `Map`, `Settings`) vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/layout-r3-audit.md`: xác nhận 8/8 lỗi vòng 2 đều đã ĐẠT (`City Map 49.93%`, `Cleared! Next 0.9 px`, `PreLevel Play 0.9 px`, `Shop Starter $2.99 0.6 px`, `Settings Done 1.5 px`).
  - Ghi dòng Vòng 3 Trạm 8 vào `sessions.csv` và 2 lệch nhẹ sev 2 mới (**`F086`** Daily Gift thanh `Day 7` trống `36 %W` bên phải + chiều cao ruột `Claim`; **`F087`** `Cleared!` chiều cao ruột 2 nút đáy `Next` / `▶ +108` vs `K2/win`) vào `findings.csv` để gom gọn khi áp `U-337` sau khi Khai gật `kieu-chu-mau.jpg`. Trạm kế: **Vòng 3 Trạm 9 (`Planning`)**.
- **Tổng 7 commit art độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp (theo thứ tự `LEAD-NOTES.md` 21:20):**
  1. `U-339` (`22a9913c`) → 2. `U-340` (`681f7b4d`) → 3. `U-341` (`c2c52b49`) → 4. `U-329` follow-up (`e6259b53`) → 5. `U-338` (`f461e401`) → 6. `U-342` (L31/L32/L34/L35/L36 skins, kiểm trước/giữa/sau sập cả 5 màn + xác nhận `0` neon `#FF3000`, `0` chói trắng vòm L32, `0` cam lạ `a1lite` L35, `0` đổi vật lý/JSON) → 7. `F085` (mở Pause & Pause > Home có chuỗi kiểm HUD ẩn sạch sau scrim, Resume hiện lại đủ HUD, `u325.cs` & `u312.cs` đạt).

---

# notes-gemini — PREP 2027-01-01 21:14–21:38 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-205207-61157-19391` (`0` xung đột, toàn bộ `U-301` L51 / `U-317` F073+F077 / `U-330` F075+F079..F082 / `U-329` đã PASS; `1d417164`+`6b6ea856` F074 đã bị gỡ trên `ws-unity`) + chuẩn bị trọn **5 commit art độc lập** theo đúng thứ tự `LEAD-NOTES.md` 21:20 (`U-339` → `U-340` → `U-341` → `U-329` follow-up → `U-338`) + hoàn tất **Vòng 3 Trạm 7** (`Cleared/NotQuite/Continue/Oops/StreakWarn/PauseStreakWarn`, `sessions.csv`/`findings.csv`, ghi `F085` sev 2); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 5 file C#, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`; mẫu `U-332` `bang3.jpg` & `U-336`/`U-337`/`U-333` `kieu-chu-mau.jpg` đã xong từ phiên trước và đang chờ Khai duyệt):
- **Bước 1 — 5 commit art độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp (đúng thứ tự `LEAD-NOTES.md` 21:20: `U-339 + U-340 → U-341 → U-329 → U-338`):**
  1. **`22a9913c` (`U-339` — `Assets/Resources/Shaders/TntXray.shader`):** trả `TntXray.shader` về trùng từng byte với `ebf0a3cd` (đỏ nhạt trong suốt `48 %` `_XrayColor=(1.0, 0.26, 0.24, 0.48)`, viền trắng mảnh `_XrayRimPx=2.0`, bỏ đỏ sẫm `65 %` / viền `5.5 px` / đai đen `isDarkBelt` của `893ddbff`). Ball (`ballXrayMat`/`ballChainMat`/`boosterRibbonMat`) & Sky Strike tự set property riêng trên cùng shader nên giữ nguyên 100 %.
  2. **`681f7b4d` (`U-340` — `Assets/Scripts/Fx.cs`):** ẩn vòng tròn trắng nét đứt dưới đất khi đặt TNT (`TntBlastRing` `MeshRenderer.enabled = false` trong `Fx.SyncTntXrayGhosts()` gọi ngay mỗi lần `Game.Place()` → `Fx.PlaceRing()`), KHÔNG chạm `Game.cs`, giữ nguyên vòng đời `ch.ringGo` và hiệu ứng lóe/tia đặt TNT.
  3. **`c2c52b49` (`U-341` — `Assets/Scripts/Hud.cs` + `Assets/Scripts/Screens.cs`, làm lại `F074` theo `test-20270101-2052.md` §1):** khôi phục cơ chế ref-count `Hud.PushModalHide()`/`PopModalHide()`/`ApplyVisibility()` trong `Screens.HideBackdropHudForModal()` VÀ **reset `hiddenByExternal = false; modalHideDepth = 0;` trong cả `Hud.Build()` lẫn `Hud.Teardown()`** (kèm `cg = null` trong `Teardown()`), xoá triệt để lỗi cờ `hiddenByExternal` bị kẹt `true` từ màn thứ 2 sau thẻ `Cleared`/`Lose`.
  4. **`e6259b53` (`U-329` follow-up — `Assets/Scripts/CityBackdrop.cs` + `Assets/Scripts/Hud.cs`, theo mục "Nhờ gemini" `test-20270101-2052.md` §2):** (a) gọi `cityBackdrop.ClearFragmentVisuals()` ngay trong `Hud.Teardown()` để về Home dọn sạch 100 % `staticRubbleBatches` / `fallingRubblePieces` (`0` draw call thừa trên Home); (b) mảnh văng ra ngoài lưới `±32 m` (`|x| >= 32 || |z| >= 32`) tự tan bằng `SpawnDissolveGhost` thay vì đưa vào đống đổ tĩnh ở độ cao mép bị kẹp.
  5. **`f461e401` (`U-338` — `Assets/Scripts/UIKit.cs` + `Assets/Scripts/Screens.cs`, kèm vá nhẹ `F083`):**
     - **(a) Giữ Map & Shop như Home + dựng sẵn rải khung (`WarmupTabsRoutine`):** `ShowHome()` chờ 2 khung rồi dựng từng lát (`EnsureMapShell` → `RebuildMapDynamic` → `EnsureShopShell` → `RebuildShopDynamic` dùng `OfferTiming.Live` không ghi save → `RebuildShopCoinsAndFooter`), đổi cỡ màn hình thì dựng lại, mọi đổi xu/gói/giá/màn/quà/`Store.asRelease` bắt qua fingerprint `ComputeMapKey()`/`ComputeShopDynKey()`/`ComputeShopCoinKey()` và tách parent trước khi `Destroy` (`ClearChildrenImmediateSafe`/`DestroyAndDetachList`, bảo toàn 100 % `iap.cs` & `FocusShopCardRoutine`). Tiện vá `F083` (`mapAreaNum` tính theo màn hiện tại trong trang).
     - **(b) Kéo ngang thấy ngay trang kế bên ngón tay (`OnTabHorizDrag`/`OnTabHorizEnd`):** Home/Map/Shop nối `onHorizDrag`/`onHorizEnd`, cắt nền `PlateCover` bằng `RectMask2D` (`bgClip`) chống lẫn hai nền, cả 2 trang trượt 1:1 theo ngón và trôi êm `0.20 s` (`OutCubic`) khi thả (hoặc bật về `0.18 s`; RM nhảy tức thì).
     - **(c) Sửa mất vuốt dọc nhanh ở FPS thấp (`UIScrollSwipeRouter`):** `BeginScrollFromPress` neo `scrollRect.OnBeginDrag` ở `pressPosition` rồi truyền đủ quãng dịch chuyển + khôi phục cú hất 1 khung trong `OnEndDrag` + giữ quán tính `scrollRect.velocity.y` khi Unity `ScrollRect` rơi vận tốc ở `15 fps`.
- **Bước 2 — Test Vòng 3 Trạm 7 (`TEST-LOOP.md` — `Thẻ thắng, thua, OOPS, chơi tiếp, chuỗi thắng`, vai "người vừa thua sát", trên ảnh `3efaf02c` + `uxtour` 20:24 + `5db13f40`, theo `LEAD-4` không chạy adb):**
  - Ghi nhận `U-312(a)` đóng dứt điểm `F039` (`Lose Your Streak?` có nút `✕` đỏ quay về `Continue?`), `Oops!`/`Not Quite!` đổi sang nút Home xanh dương (đóng `F041`), `Cleared!` khớp số xu `+20/+108`, `Continue?` rõ phân cấp nút & khe `Free +3 TNT`.
  - Ghi dòng Vòng 3 Trạm 7 vào `sessions.csv` và 1 phát hiện nhẹ mới **`F085`** (sev 2, gemini: `u312-1320-pausewarn.jpg` mở `Lose Your Streak?` từ Pause vẫn lộ HUD mờ sau scrim) vào `findings.csv`. Trạm kế: **Vòng 3 Trạm 8 (`Đo vị trí so với mẫu`)**.
- **Kế hoạch kiểm trong lượt `GO ROLE=build` kế tiếp (lần lượt từng commit tách rời):**
  1. `refresh_unity` → kiểm `0` lỗi compile, `0` cảnh báo `Assets/Scripts/`, `0` lỗi Console.
  2. **`U-339` (`22a9913c`):** chụp L14 3 cột (31/12, trước, sau sửa) + L2, L8, L21 mặt khuất + kiểm Ball & Sky Strike X-ray không đổi, `17/17` shader sạch.
  3. **`U-340` (`681f7b4d`):** đặt TNT trên L1/L4/L14 kiểm `0` vòng trắng nét đứt dưới đất, xếp chồng TNT & nổ giữ nguyên 100 %.
  4. **`U-341` (`c2c52b49`):** kiểm đúng chuỗi Claude yêu cầu: thắng L1 → Next sang L2 → mở `GetMore` → `CoinShortage` → đóng từng cái, VÀ Home → Play (qua PreLevel) → L4 → `GetMore` → `CoinShortage` (cả màn 1 lẫn màn 2+, `0` HUD/2 ví lộ sau scrim).
  5. **`U-329` (`e6259b53`):** nổ sập L7/L51 → `GoHome()` xác nhận `staticRubblePieces=0, batches=0, falling=0`, và mảnh văng ngoài `±32 m` tan sạch không kẹp độ cao mép.
  6. **`U-338` (`f461e401`):** đo `Stopwatch` mở Map/Shop/Home lần 1 & lần 2 ở Quality 2 (`≤ 16 ms`, `0` khung `> 33 ms`), chụp dải 12 ảnh kéo ngang & thả (`0` nền trống, `0` lẫn nền), chạy `20` cú vuốt dọc nhanh ở `15 fps` đều cuộn, kiểm `iap.cs OK 372` (`saveSame=True`), `u312.cs`, `u261.cs OK 32`, `m6gate 0`.

---

# notes-gemini — PREP 2027-01-01 20:54–21:10 (`wt-gemini`, không đụng code game theo yêu cầu chờ Khai duyệt mẫu `U-332`/`U-336`/`U-337`/`U-333`; hoàn tất trọn ưu tiên số 1 **`U-332` Icon booster vòng 3: 3D bóng không viền mực** tại `run/product-loop/booster-mau/bang3.jpg` + `G/` & `H/` `512×512` + cập nhật `booster-mau/README.md`, hoàn tất **Bảng mẫu chung 7 màn `U-336` (8 kiểu chữ) + `U-337` (bớt viền ≤ 1.4 %, 0 viền nâu) + `U-333` (cắt chữ lần 2)** tại `run/product-loop/kieu-chu-mau.jpg`, và hoàn tất **Vòng 3 Trạm 6** `Home/Map/DailyGift/Chest/Settings/StarterArrival` ghi vào `sessions.csv`/`findings.csv` với `F083`/`F084`; `0` Unity MCP, `0` sửa code game, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`/`LEAD-NOTES.md`):
- **Bước 1 — Hoàn tất 2 bảng mẫu ưu tiên hàng đầu từ `LEAD-NOTES.md` (20:25–21:35, CHƯA áp vào game trước khi Khai xem):**
  1. **`U-332` Icon booster vòng 3 (`unity/.loop/run/product-loop/booster-mau/bang3.jpg`, `1960×1540`, kèm 8 PNG trong suốt `512×512` ở `G/` & `H/` + `booster-mau/README.md`, không commit):**
     - Học đúng kỹ thuật 3D khối bóng của Đối thủ A (vật thể 3D thật, specular + rim light, **0 viền mực đen**, vàng kim nối liền 4 món, hình to tràn vành vàng kim mảnh `≤ 1.4 %` trên ô xanh K1, có vệt chuyển động/tác động) với **chủ đề công trường thành phố sạch & sang** (0 xiếc, 0 mặt cười/nơ, 0 đầu đạn/khiên/đinh tán/sọc cảnh báo).
     - **Hướng G (Công trường sạch & sang):** TNT 3 thỏi đỏ bóng đai vàng trơn + tia lửa (`pop 211 / sat 0.63`) · Quả lắc thép sơn đỏ cam bóng nắp & xích vàng + vệt vung (`206 / 0.58`) · Toà nhà trắng cửa kính xanh trong vòm kính đế vàng (`151 / 0.30`) · Tia sét vàng khối 3D giáng thẳng xuống mái nhà (`201 / 0.33`).
     - **Hướng H (Công trường đậm & mạnh):** TNT 1 thỏi lớn trước + 2 thỏi sau đai vàng (`219 / 0.63`) · Quả lắc thép xanh đậm bóng vành vàng đập vỡ gạch đất nung (`175 / 0.43`) · Vòm kính góc thấp + nhà mái ngói đỏ đế vàng (`159 / 0.36`) · Cột sáng vàng–trắng thẳng đứng + 2 vòng chấn động vàng kim (`203 / 0.36`).
     - Đã soi `1:1` toàn bộ `bang3.jpg` (có hàng Đối thủ A để so chất liệu, hàng Hiện tại, cỡ lớn `160 px`, cỡ thật `54 px` trên HUD xanh & ô kem Trước màn, và `74 px` ô Shop/Rescue) — `8/8` icon đọc rõ công dụng trong `1 giây` ở `54 px`, sạch viền, không quầng trắng thừa ở tia lửa TNT hay vết tối trên nền trắng Shop.
  2. **Bảng mẫu chung 7 màn `U-336` + `U-337` + `U-333` (`unity/.loop/run/product-loop/kieu-chu-mau.jpg`, `2040×2230`, không commit):**
     - Dựng đủ **7 màn hình điện thoại thật (`440×956`)** gắn thử bộ icon 3D Hướng G + **1 bảng quy ước 8 kiểu chữ & độ dày viền**: `1. Home (Boss L20 + Tim U-320)`, `2. Trước màn Boss`, `3. Màn thắng (Cleared!)`, `4. Quà ngày (Daily Gift)`, `5. Mở Booster mới (Wrecking Ball)`, `6. Continue? + Rescue Mega`, `7. Shop (Starter + Piggy + Remove Ads + USD/VND)` + `8. Quy ước 8 kiểu chữ + mẫu Oops! (từ khoá xanh dương) + More Lives (U-333h) + Level Chest Play (U-333d)`.
     - Đạt đủ `8` kiểu chữ `U-336` (chỉ dùng `Lilita One` & `Barlow ExtraBold`, chữ ăn mừng uốn cong 3 cặp màu riêng theo dịp, câu giải thích không viền chỉ 1 từ khoá màu, nút có số tiền to hơn chữ, giá tiền gọn không viền dày), giảm viền `U-337` (`3.0 % → 1.36 %` chỉ 1 vành vàng kim cho thẻ & nút chính, 0 viền nâu ngoài, ví xu/tim/thanh tiến độ/nút phụ/ô món/tem `+100` không viền, icon Home 1 vành mảnh tràn viền 0 biển tên), và cắt chữ lần 2 `U-333` (`Home 8→3`, `PreLevel Boss 11→4`, `Daily 1..7` ở góc, `New Booster` bỏ tựa thừa, `Shop/Rescue` bỏ tên món). Tự chấm nheo mắt đạt `7/7` màn chỉ 1 điểm nhấn nổi nhất.
- **Bước 2 — Test Vòng 3 Trạm 6 (`TEST-LOOP.md` — `Home, Map, quà ngày, cài đặt`, vai "người quay lại sau 3 ngày", trên ảnh `8375c9fe` `U-312` PASS + `uxtour` 20:24 + `u322`, theo `LEAD-4` không chạy adb):**
  - Ghi nhận bước tiến lớn từ `U-312(c)`: lần về Home đầu mở `Daily Gift` miễn phí trước (`u312/1320-4arrival1-daily.jpg`), lần về thứ 2 mới chào `Starter Pack` (`1320-5arrival2-starter.jpg`); City Map đầu trang K1 (`u322/01-map-1320.jpg`) & Settings (`06-settings-1320.jpg`) gọn dễ tìm.
  - Ghi dòng Vòng 3 Trạm 6 vào `sessions.csv` và 2 phát hiện nhẹ mới vào `findings.csv`: **`F083`** (sev 2, gemini: chip `Area` của City Map tính theo `startIdx/10+1` nên khi người chơi ở Lv.14 thuộc Area 2 lại hiện `Area 1 · Lv.9–15`), **`F084`** (sev 2, claude: `uxtour.cs` chưa đóng Daily Gift sau `U-312(c)` nên cả `00-home-offer.jpg` và `01-home.jpg` đều chụp Daily Gift thay vì Home). Trạm kế: **Vòng 3 Trạm 7 (`Thẻ thắng/thua/OOPS/chuỗi thắng`)**.
- **Lưu ý cho lượt `GO ROLE=build` kế tiếp:**
  - Chờ Claude chấm xong `5e907a66` (`U-301` L51, `U-317` F073/F077, `U-330`, `U-329`, `DG-3` V1→R1).
  - Chờ Khai chọn hướng **`U-332`** (`bang3.jpg`: G hay H) và duyệt bảng mẫu **`kieu-chu-mau.jpg`** (`U-336`/`U-337`/`U-333`) trước khi áp vào game; khi có `U-319` vào `ws-unity` thì gắn `U-320` (mạng tim); rảnh thì làm `U-259` (chơi mù L8/L17) và vá nhẹ `F083` (`Screens.cs:2759`).

---

# notes-gemini — PREP 2027-01-01 19:24–19:36 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-181127-61157-7499` + thêm 1 commit art/UI độc lập mới **`3d10f04c`** (`U-330`: sửa 4 lỗi nhìn Shop & `Need More Coins` phát hiện trên bản PASS `8cad3de2`: `F079` `Demolition Pack` rớt 2 dòng VND, `F080` `Need 250` chạm viền vàng đáy `Booster Bundle` + lệch cột `4*k` so với `Mega Pack`, `F081` nút VND `1.234.000 ₫` trong `Need More Coins` quá chật `114→132*k` + đồng bộ nút `Free` `112*k` & dòng `Day N/7 · +100`, `F082` Piggy Bank bỏ lặp đôi `"Min 1,500"` → `"Need N more"` + bọc thanh vàng `RectMask2D` chống bóp méo 9-slice dưới `28 %`) + hoàn tất **Vòng 3 Trạm 5** (`Shop/Starter/Piggy/Bundles/Boosters/Coins/GetMore/CoinShortage/Continue`, vai "người định mua lần đầu", `sessions.csv`/`findings.csv`, ghi `F079..F082`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 5 file C#, giữ nguyên cây path `shortagePack/in/info/amt` cho `iap.cs`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`; `U-331` vẫn chờ Khai chọn `D/E/F` nên chưa gắn icon):
- **Bước 1 — Sửa sẵn 4 lỗi nhìn Shop & `Need More Coins` trong `.wt/gemini` (`3d10f04c`, `Screens.cs` + `Overlays.cs`, +61/−35 dòng, `0` đổi giá/món/luồng, tuân thủ `U-327` sửa thẳng đối tượng cũ):**
  - **`F079` (`Screens.cs:3571, 4045`):** khoá khung chữ `nm` của `BuildIapBundleRow` (`Demolition Pack`, `Mega Pack`) và `Booster Bundle` ở cao `34*k` canh giữa dọc + `VerticalWrapMode.Truncate` + lề phải `-(btnW + 18*k)` để toán học không thể rớt 2 dòng dù đứng cạnh giá VND `1.234.000 ₫` (`btnW=164*k`).
  - **`F080` (`Screens.cs:3567, 3999–4028`):** tăng `barH` `Booster Bundle` lên `92*k` khi thiếu xu, chỉnh `ShopCoinButton` lúc `!afford` còn `btnH=52*k` (`y=+12*k`) và `needLbl` `y=-25*k` (`h=20*k`) tạo khe hở đáy `≥ 6.5 pt` (hết chạm viền vàng đáy trên `21-shop-middle` & `05-shop-vnd-mid`), thêm `rightOff=-8f` cho `Booster Bundle` thẳng cột tuyệt đối với `Mega Pack` phía trên.
  - **`F081` (`Overlays.cs:4390–4458`):** mở rộng nút `buyCoinPack` trong `Need More Coins` từ `114/102*k` lên `132/112*k` (`+16 %` bề ngang cho VND `1.234.000 ₫`), đồng bộ `dBtnW = 112*k` của `Daily Gift` thẳng cột ở USD, rút dòng phụ sang `"Day N/7 · +100"` khớp Shop (`F063`) và hạ `resizeTextMinSize` xuống `13–14` chống cắt chữ; giữ nguyên `shortagePack/in/info/amt` (`"+1,000 Coins"`) cho `iap.cs`.
  - **`F082` (`Screens.cs:3406–3445`):** khi Piggy Bank `< 1,500` đổi dòng phụ từ lặp đôi `"Min 1,500"` sang `"Need N more"` (vd. `"Need 600 more"`) và bọc `pgFill` trong `RectMask2D` (`flClip`, giữ đầu trái `30*k > 26*k` khi `0 < frac < 0.28`, tắt khi `0`) để thanh vàng không bị bóp méo đầu 9-slice ở `1–27 %`.
- **Bước 2 — Test Vòng 3 Trạm 5 (`TEST-LOOP.md` — `Shop, gói, ví, thiếu xu, heo đất`, vai "người định mua lần đầu", trên ảnh nét `1320/1080/SE 750` bản PASS `8cad3de2` `u322` + `uxtour`, theo `LEAD-4` không chạy adb):**
  - Ghi dòng Vòng 3 Trạm 5 vào `run/product-loop/sessions.csv` và 4 phát hiện mới `F079` (sev 3), `F080` (sev 3), `F081` (sev 3), `F082` (sev 2) — cả 4 đều đã vá sẵn trong `3d10f04c` — vào `findings.csv` (trạm kế tiếp: **Vòng 3 Trạm 6 `Home, Map, quà ngày, cài đặt`**).
- **Tổng 7 commit art độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp:**
  1. `refresh_unity` → kiểm `0` lỗi compile/warning/Console.
  2. **`U-301` L51 Lantern Street (`f362a71b`)** — chụp `q0..q3` + sập, kiểm `alive=272 dead=0`, khung `1320/1080`.
  3. **`U-317` / `F073` slice frame budget (`6394e903`)** — nổ sập trọn L7 & L35 kiểm `0` khựng khung, mảnh vỏ khớp 100 %.
  4. **`U-317` / `F077` solid backing core for hollow L-shaped curtain frags (`986c7419`)** — nổ sập `L45`, `L43`, `L40`, `L08` kiểm mảnh L45/L43/L40 đặc khối cùng tông (hết vỏ chữ L rỗng, `0` z-fighting) và mảnh cong L08 giữ nguyên dáng cong.
  5. **`U-330` (`F074` modal HUD hide + ref-count `1d417164` + `6b6ea856`)** — kiểm `GetMore`, `GetMore → CoinShortage`, `CoinShortage → Claim Daily → CoinShortage` trong L1/L4; `iap.cs OK 372`, `wallet.cs DONE all ok`.
  6. **`U-330` (`F075` HUD progress bar `RectMask2D` `e510cf94`)** — kiểm `Meter(0 / 0.02 / 0.05 / 0.50 / 0.85 / 1.0)` ở `1320×2868` & `1080×1920`.
  7. **`U-330` (`F079..F082` Shop & `Need More Coins` polish `3d10f04c`)** — kiểm Shop VND (`Demolition Pack` 1 dòng, `Booster Bundle` `Need 250` hở đáy & thẳng cột `Mega Pack`, Piggy Bank `900/5,000` `"Need 600 more"` + thanh vàng mượt), `Need More Coins` VND `1.234.000 ₫` thoáng & thẳng cột `Free` ở `1320/1080/SE 750`; `iap.cs OK 372`, `wallet.cs DONE all ok`.
  8. Đổi hàng **`DG-3`** trong `QUEUE.md` sang **`R1` (`ai = claude`)**, làm **`U-259`** / **`U-320`** (khi `U-319` vào `ws-unity`), và gắn bộ icon booster `U-331` sau khi Khai chọn trong `bang2.jpg`.

---

# notes-gemini — PREP 2027-01-01 19:09–19:24 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-181127-61157-7499` + thêm 1 commit art độc lập mới **`986c7419`** (`U-317` / `F077`: vá lỗi mảnh vỡ vỏ kính/mặt tiền chữ L rỗng ruột trên 21 màn cao tầng / 750 khối trong `CityBackdrop.BuildSlicedCellMeshes`) + hoàn tất **Vòng 3 Trạm 4** (`L31–L51`, vai "người giỏi", `sessions.csv`/`findings.csv`, ghi `F077` sev 3 & `F078` sev 2); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 5 file C#, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`; `LEAD-NOTES.md` 19:12 xác nhận `U-331` đạt & chờ Khai chọn `D/E/F` nên chưa gắn icon):
- **Bước 1 — Sửa sẵn lỗi nhìn sev 3 mới phát hiện trong `.wt/gemini` (`986c7419`, `CityBackdrop.cs`, +21/−6 dòng, `0` collider, `0` đổi vật lý):**
  - **`986c7419` (`U-317` / `F077`):** kiểm ảnh `L45-03-settled.png`, `L43-03-settled.png`, `L40-03-settled.png`, `L42-03-settled.png`, `L47-03-settled.png` phát hiện các mảnh góc nhà cao tầng bọc vỏ kính/tấm mặt tiền mỏng (`snap.coreVisible == false`, vd `g7uPtCore`) rơi thành 2 tấm vỏ chữ L mỏng `0.06 m` rỗng ruột. Truy ngược toán học trên cả 49 JSON xác nhận **21 màn / 750 khối** có 2 tấm vỏ vuông góc tạo AABB gộp `≥ 100 %` thể tích ô (`4.32×` ở L45, `4.70×` ở L40, `4.85×` ở L43) dù thể tích đặc thật chỉ `3.9–16 %` → đánh lừa điều kiện `kdVol < fullCellVol * 0.28f` làm `needBacking` sai thành `false`. Đã đổi sang cộng dồn thể tích riêng từng mảnh `kd` sau cắt (`kdPieceVolSum`) kèm cờ bảo vệ hình trụ cong thể tích (`hasVolumetricCurved = pieceIsCurved[p] && pVol >= fullCellVol * 0.25f`): mọi mảnh vỏ chữ L mỏng đều tự nhận lõi đặc lùi `0.90*ch` cùng tông vỏ (`#6E8494` cho L45 kính, kem/đá cho L40/L42/L47, xám đậm cho L38/L43; kiểm Python `0/750` tấm vỏ nằm bên trong `0.90*h` → `0` z-fighting, `0` khối trụ cong `cyl=true` bị ảnh hưởng).
- **Bước 2 — Test Vòng 3 Trạm 4 (`TEST-LOOP.md` — `L31–L51`, vai "người giỏi", trên ảnh nét `1320×2868` bản PASS `8cad3de2`/`59ef9112` + `u237-49` + `u317-all L31–L51`, theo `LEAD-4` không chạy adb):**
  - Đã soi trọn 19 màn cuối theo đúng thứ tự `LevelData.Order` (`31..33, 35, 34, 36, 38, 37, 39..47, 49, 51`), ghi dòng Vòng 3 Trạm 4 vào `run/product-loop/sessions.csv` và ghi 2 phát hiện mới `F077` (sev 3, đã vá sẵn `986c7419`) & `F078` (sev 2: `L31/L32/L34/L35/L36` là 5 màn duy nhất trong 49 màn chưa có nhánh skin `CityBackdrop` nên còn gạch đỏ `#FF3000` & vòm/mái phẳng thô) vào `findings.csv` (trạm kế tiếp: **Vòng 3 Trạm 5 `Shop, gói, ví, thiếu xu, heo đất`**).
- **Tổng 6 commit art độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp:**
  1. `refresh_unity` → kiểm `0` lỗi compile/warning/Console.
  2. **`U-301` L51 Lantern Street (`f362a71b`)** — chụp `q0..q3` + sập, kiểm `alive=272 dead=0`, khung `1320/1080`.
  3. **`U-317` / `F073` slice frame budget (`6394e903`)** — nổ sập trọn L7 & L35 kiểm `0` khựng khung, mảnh vỏ khớp 100 %.
  4. **`U-317` / `F077` solid backing core for hollow L-shaped curtain frags (`986c7419`)** — nổ sập `L45`, `L43`, `L40`, `L08` kiểm mảnh L45/L43/L40 đặc khối cùng tông (hết vỏ chữ L rỗng, `0` z-fighting) và mảnh cong L08 giữ nguyên dáng cong.
  5. **`U-330` (`U-322` / `F074` modal HUD hide + ref-count `1d417164` + `6b6ea856`)** — kiểm `GetMore`, `GetMore → CoinShortage`, `CoinShortage → Claim Daily → CoinShortage` trong L1/L4; `iap.cs OK 372`, `wallet.cs DONE all ok`.
  6. **`U-330` (`U-322` / `F075` HUD progress bar `RectMask2D` `e510cf94`)** — kiểm `Meter(0 / 0.02 / 0.05 / 0.50 / 0.85 / 1.0)` ở `1320×2868` & `1080×1920`.
  7. Đổi hàng **`DG-3`** trong `QUEUE.md` sang **`R1` (`ai = claude`)**, làm **`U-259`** / **`U-320`** (khi `U-319` vào `ws-unity`), và gắn bộ icon booster `U-331` sau khi Khai chọn trong `bang2.jpg`.

---

# notes-gemini — PREP 2027-01-01 18:54–19:05 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-181127-61157-7499` + 2 commit sửa lỗi HUD độc lập mới trên `wt-gemini`: **`6b6ea856`** (`F074` ref-count `Hud.PushModalHide/PopModalHide` chống rò HUD khi mở chồng/mở lại `GetMore → CoinShortage → ClaimDaily`) & **`e510cf94`** (`F075` bọc `meterFill` trong `RectMask2D` `fillMask` + fit 9-slice `pixelsPerUnitMultiplier` + `pillW >= barH` xoá sạch vệt cam tràn mép trái ở `1–6 %` trên `18-ball`/`19-strike`) + hoàn tất **Vòng 3 Trạm 3** (`L16–L30`, `sessions.csv`/`findings.csv`, ghi `F076` `dup_of=U-227`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 5 file C#, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Kiểm toán tĩnh & sửa sẵn 2 lỗi thật trong `.wt/gemini` (`Hud.cs`, `Screens.cs`, `0` đổi luồng/vật lý):**
  1. **`6b6ea856` (`U-322` / `F074` gia cố ref-count, `Hud.cs` + `Screens.cs`):** kiểm toán toàn bộ chỗ gọi `HideBackdropHudForModal` phát hiện khi `GetMore → CoinShortage` hoặc `CoinShortage → Claim Daily Gift → CoinShortage` gọi `Destroy(old)` (trễ cuối khung) rồi mở modal mới ngay cùng khung, bản cũ kiểm `Hud.I.IsShown` thấy `false` nên modal mới không giữ khoá và cuối khung `old.OnDestroy()` bật lại `Hud.I` ngay sau modal đang mở. Đổi sang bộ đếm `modalHideDepth` + cờ `hiddenByExternal` (`Hud.PushModalHide()` / `PopModalHide()` / `ApplyVisibility()`), đảm bảo HUD chỉ hiện lại khi đóng hết mọi modal xếp chồng và không bao giờ đè lên `Hide(true)` từ `Cleared`/`Lose`/`Oops`/`PreLevel`.
  2. **`e510cf94` (`U-322` / `F075`, `Hud.cs`):** xác nhận lại trên cả `uxtour/18-ball.jpg` và `19-strike.jpg` ở mức `2 %`, `meterFill` dùng 9-slice `ui-bar-fill-white` (`border=52 px @200 PPU`) không có mask bị ép thành vệt cam dọc lòi sang mép trái khung thanh. Bọc `meterFill` trong `meterFillMask` (`RectMask2D` khớp lòng rãnh thanh), tắt khi `fillW < 0.5f`, đặt `pixelsPerUnitMultiplier = sprite.rect.height / barH * 100 / sprite.pixelsPerUnit` và giữ `pillW = Mathf.Max(fillW, barH)` để `1–6 %` có đầu trái bo tròn gọn trong rãnh và cắt phải sạch, `≥ 9 %` giữ nguyên viên thuốc bo tròn 2 đầu.
- **Bước 2 — Test Vòng 3 Trạm 3 (`TEST-LOOP.md` — `L16–L30`, vai "người chơi bình thường", trên ảnh nét `1320×2868` bản PASS `8cad3de2`/`59ef9112` `uxtour/05,16,17,18,19` + `u324/L16..L20` + `u318` + `u317-all/L17,L21..L30`, theo `LEAD-4` không chạy adb):**
  - Ghi dòng Vòng 3 Trạm 3 vào `run/product-loop/sessions.csv` và ghi `F076` (`dup_of=U-227`, sev 2: cột sáng `Sky Strike` trên `19-strike.jpg` cắt lên tận mép đỉnh sau biển `Boss · Lv.20` và chưa tôn trọng `Reduce Motion`; chưa sửa vì `U-227` đang chờ Khai duyệt) vào `findings.csv` (trạm kế tiếp: **Vòng 3 Trạm 4 `L31–hết`**).
- **Tổng 5 commit art độc lập sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp:**
  1. `refresh_unity` → kiểm `0` lỗi compile/warning/Console.
  2. **`U-301` L51 Lantern Street (`f362a71b`)** — chụp `q0..q3` + sập, kiểm `alive=272 dead=0`, khung `1320/1080`.
  3. **`U-317` / `F073` slice frame budget (`6394e903`)** — nổ sập trọn L7 & L35 kiểm `0` khựng khung, mảnh vỏ khớp 100 %.
  4. **`U-322` / `F074` modal HUD hide + ref-count (`1d417164` + `6b6ea856`)** — mở `GetMore`, `GetMore → CoinShortage`, và `CoinShortage → Claim Daily → CoinShortage` trong L1/L4 kiểm `Hud.I` ẩn sạch suốt chuỗi modal và bật lại đúng khi đóng hết; `iap.cs OK 372`, `wallet.cs DONE all ok`.
  5. **`U-322` / `F075` HUD progress bar 1–6 % (`e510cf94`)** — kiểm `Meter(0f)`, `Meter(0.02f)`, `Meter(0.05f)`, `Meter(0.50f)`, `Meter(0.85f)`, `Meter(1.0f)` ở `1320×2868` & `1080×1920` xác nhận `0` vệt cam tràn mép trái ở `2 %` và bo tròn đẹp ở mọi mức.
  6. Đổi hàng **`DG-3`** trong `QUEUE.md` sang **`R1` (`ai = claude`)**, làm **`U-259`** / **`U-320`** (khi `U-319` vào `ws-unity`), và gắn bộ icon booster `U-331` sau khi Khai chọn trong `bang2.jpg`.

---

# notes-gemini — PREP 2027-01-01 18:44–18:54 (`wt-gemini`, nền đã ở `last_good_tag: cg-good-20270101-181127-61157-7499` + hoàn tất ưu tiên số 1 **`U-331` Icon booster vòng 2: VUI, ĐỒ CHƠI (không chiến tranh)** tại `run/product-loop/booster-mau/bang2.jpg` & 12 PNG `512×512` `booster-mau/{D,E,F}/` (CHƯA gắn vào game) + hoàn tất **Vòng 3 Trạm 2** (`L6–L15`, `sessions.csv`/`findings.csv`, ghi `F075` sev 2); `0` sửa code ngoài kế hoạch, giữ nguyên 3 commit art độc lập sẵn sàng `f362a71b`/`6394e903`/`1d417164`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md` & `LEAD-NOTES.md`):
- **Bước 1 — `U-331` (Ưu tiên số 1 từ `LEAD-NOTES.md` 18:35, CHƯA gắn vào game):**
  - Sinh và xử lý trọn bộ **3 hướng icon booster vui, mập, tròn, bóng kiểu đồ chơi/kẹo** (cấm hoàn toàn đầu đạn/tên lửa quân sự, sọc cảnh báo, khiên, đinh tán, kim loại nặng, lửa dữ; không chép icon đối thủ), tách nền sạch BFS + khoét sạch lỗ xích/dây cháy/dây treo + khử viền trắng `512×512` tại `unity/.loop/run/product-loop/booster-mau/{D,E,F}/ic-{tnt3,ball,net,sky}.png` và ghép bảng tổng hợp gửi Khai chọn tại **`unity/.loop/run/product-loop/booster-mau/bang2.jpg`** (`1960×1484`, cùng bố cục `bang.jpg`, đủ cỡ `156 px` nền xanh HUD, cỡ thật `54 px` nền xanh HUD & ô kem Trước màn, và `74 px` ô gói Shop/Rescue) kèm cập nhật `booster-mau/README.md`:
    - **Hướng D — Đồ chơi (`Toy Box`):** bó 3 TNT mập thắt nơ vàng (`pop 222 / sat 0.65`) · quả lắc nhựa bóng sọc cam–vàng xích nhựa ngọc (`227 / 0.66`) · nhà nhỏ trong bong bóng xà phòng cầu vồng (`207 / 0.28`) · tên lửa đồ chơi lùn tím–vàng có cửa sổ tròn (`170 / 0.49`).
    - **Hướng E — Có mặt cười (`Playful Faces`):** TNT háo hức cười toe (`210 / 0.58`) · quả lắc nháy mắt tinh nghịch (`238 / 0.63`) · bong bóng ôm ngôi nhà đang ngủ (`215 / 0.19`) · tên lửa vàng–hồng reo vui (`222 / 0.37`).
    - **Hướng F — Tiệc pháo hoa (`Party Festival`):** bó 3 pháo giấy tung hoa & sao (`185 / 0.59`) · quả cầu lễ hội tím–vàng có sao (`186 / 0.55`) · ô kẻ sọc cam–vàng che ngôi nhà (`203 / 0.51`) · pháo hoa thăng thiên kẹo sọc đuôi sao (`203 / 0.57`).
  - **Tự chấm mù 1 giây** trên ảnh không nhãn ở `140 px` và `54 px` nền xanh HUD: `12/12` icon đạt ngay từ giây đầu (thấy vui + đoán đúng công dụng), `0` viền trắng, `0` mảng trắng kẹt trong lỗ xích/dây cháy, `0` yếu tố quân sự.
- **Bước 2 — Test Vòng 3 Trạm 2 (`TEST-LOOP.md` — `L6–L15`, vai "người ít chơi game", trên ảnh nét `1320×2868` bản PASS mới `8cad3de2`/`59ef9112` `u324` + `uxtour` + `u317-all L06–L15`, theo `LEAD-4` không chạy adb):**
  - Ghi dòng Vòng 3 Trạm 2 vào `run/product-loop/sessions.csv` và phát hiện nhẹ mới **`F075`** (sev 2, `uxtour/18-ball.jpg`: ở `2%`, sprite 9-slice `meterFill` tràn 1 vệt cam dọc nhẹ mép trái khung thanh) vào `findings.csv` (trạm kế tiếp: **Vòng 3 Trạm 3 `L16–L30`**).
- **Sẵn sàng cho lượt `GO ROLE=build` kế tiếp trên `wt-gemini`:**
  1. `refresh_unity` → kiểm `0` lỗi compile/warning/Console.
  2. Kiểm lần lượt 3 commit art độc lập đã chuẩn bị: **`U-301` L51 Lantern Street (`f362a71b`)**, **`U-317`/`F073` slice frame budget (`6394e903`)**, **`U-322`/`F074` modal HUD hide (`1d417164`)**.
  3. Đổi hàng **`DG-3`** trong `QUEUE.md` sang **`R1` (`ai = claude`)** (19 PNG `DG-3/V1` + `spec.md` đã xong), làm **`U-259`** / **`U-320`** (khi `U-319` vào `ws-unity`), và gắn bộ icon booster sau khi Khai chọn trong `bang2.jpg` (`U-331`).

---

# notes-gemini — PREP 2027-01-01 18:24–18:48 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-181127-61157-7499` (`0` xung đột, toàn bộ `U-324`/`U-322`/`U-321`/`U-237 L49`/`U-151` đã PASS!) + hoàn tất trọn bộ bản mẫu **`DG-3` V1** tại `run/design-gate/DG-3/` (19 PNG gốc `1320×2868` + `spec.md`, CHƯA sửa game & CHƯA đổi `QUEUE.md` trong wt để tránh xung đột với lượt Claude) + 2 commit sửa lỗi thật độc lập trên `wt-gemini`: **`F073`** (`6394e903`, `CityBackdrop.cs` đặt hạn mức `BuildSlicedCellMeshes` mỗi khung + cache `wholeCellCache` + track fallback + nâng trần `DissolveGhost 36→72`) & **`F074`** (`1d417164`, `Hud.cs` + `Screens.cs` ẩn `Hud.I` sau scrim trong `HideBackdropHudForModal`) + hoàn tất **Vòng 3 Trạm 1** (`L1–L5` người mới, `sessions.csv`/`findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)`, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/design-gate/DG-3/` & `run/product-loop/` theo `DESIGN-GATE.md`/`TEST-LOOP.md`):
- **Bước 1 — Gộp `last_good_tag` & hoàn tất `DG-3` V1 + 2 commit độc lập trong `.wt/gemini`:**
  1. **Gộp `cg-good-20270101-181127-61157-7499` sạch `0` xung đột** vào `wt-gemini` (giữ nguyên commit `f362a71b` skin `L51 Lantern Street` phía trên nền mới nhất).
  2. **`DG-3` V1 (`/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-3/V1/` + `spec.md`, `0` sửa game, `0` ảnh/tên đối thủ):**
     - Đã dựng đủ **19 PNG gốc `1320×2868`** (`00-visual-contract.png` + 9 cặp trước/sau `01-L04`..`06-L40`, `07-L24-0pct-scorch`, `08-L15-keep-xray`, `09-vfx-boosters`) và kiểm soi bằng mắt từng ảnh:
       - Nhất quán 6 màn đại diện (`L4, L9, L14, L20, L31, L40`): mạch vữa gạch ấm `#E8DFD0`, hạ chói tường trắng nhà nền `-7 %` (`#EFECE4`, `0` sương mờ theo `U-308`), dịu dải ngang nhà xanh (`L20/L40`), cụm đồ công trường mép bãi (`L31`, `0` collider).
       - TNT mặt khuất trên gạch đỏ (`03-L14`): thêm viền ngoài than chì `2 px` `#1A1412` bọc ngoài viền trắng `2 pt`.
       - UX 31/12 00h (`07-L24-0pct-scorch`): decal vết cháy bồ hóng bề mặt tại đúng 6 tâm nổ `0 %` trên L24 (`0` nứt U-108, `0` collider).
       - UX 31/12 03h (`08-L15-keep-xray`): `KeepXrayOutline.shader` Pass 2 `ZTest Always` + Pass 0 Stencil vẽ viền xanh liền mạch quanh CẢ nhà xanh (bỏ dạng ô kính cắt nửa trên mặt tháp đỏ).
       - Vụ nổ & 3 Booster 3D (`09-vfx-boosters`): bụi đất nung ấm + lõi chớp nóng, vòng chân vòm Net, viền/bóng kim loại Ball & xích, lõi trắng-vàng + sóng mái Sky Strike.
     - *(Lưu ý khi vào lượt `GO ROLE=build` kế: cập nhật hàng `DG-3` trong `QUEUE.md` sang bước `R1` cột `ai = claude` và commit `QUEUE.md` — cố ý KHÔNG sửa `QUEUE.md` trong PREP để tránh merge conflict khi Claude đang sửa `QUEUE.md`.)*
  3. **`6394e903` (`U-317` / `F073` — `CityBackdrop.cs`, +67/−9 dòng, `0` collider, `0` đổi vật lý):**
     - Đặt hạn mức `MaxSliceBuildsPerFrame = 6` cho `BuildSlicedCellMeshes` trong `SyncShellSlicedFragments` (mảnh vượt hạn mức nhận `GetFragMat` cùng tông ngay khung 0 và nhận lưới cắt đầy đủ ở khung kế tiếp → hết khựng 2–3 s khi sập hàng loạt như L7); thêm `wholeCellCache` tránh cắt lại `1×1×1` cho khối vượt `maxFrag`; theo dõi cả mảnh fallback trong `trackedFrags`; nâng trần `MaxDissolveGhosts` từ `36 → 72` (nhẹ, không bóng đổ, không collider) giảm biến mất 1 khung khi `Sim.FreeFragSlots` dọn mảnh cũ.
  4. **`1d417164` (`U-322` / `F074` — `Hud.cs` + `Screens.cs`, +5 dòng, `0` đổi luồng):**
     - Phát hiện khi soi Vòng 3 Trạm 1 (`09-hud-L1-1320.png` & `10-hud-L4-1320.png`): mở `Need More Coins` / `GetMore` trong màn không ẩn `Hud.I` nên nút Pause, thanh `0%`, ví xu thứ 2 và thanh `BLAST!` vẫn nổi sau scrim làm ví xu của thẻ chồng thẳng sau Pause & `0%`. Thêm `Hud.IsShown` và ẩn/khôi phục `Hud.I` an toàn lồng nhau trong `Screens.HideBackdropHudForModal`.
- **Bước 2 — Test Vòng 3 Trạm 1 (`TEST-LOOP.md` — `L1–L5` từ save trống, vai "người chưa chơi bao giờ", trên ảnh nét `1320×2868` bản PASS mới `8cad3de2` + `u317-all L1–L5`, theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Vòng 3 Trạm 1 vào `run/product-loop/sessions.csv` và phát hiện mới `F074` (sev 3, đã vá sẵn trong `1d417164`) vào `findings.csv` (trạm kế tiếp: **Vòng 3 Trạm 2 `L6–L15`**).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (3 commit art độc lập + nộp `DG-3` V1):**
  1. `refresh_unity` (force) → kiểm `0` lỗi compile, `0` cảnh báo `Assets/Scripts/`, `0` lỗi Console.
  2. **`U-301` skin `L51 Lantern Street` (`f362a71b`):** mở L51 kiểm `alive=272 dead=0`, khung `1320/1080`, chụp `q0..q3` + trước/giữa/sau sập.
  3. **`U-317` / `F073` (`6394e903`):** kiểm nổ sập trọn L7 Mill Chimneys & L35 Grand Stage xác nhận `0` khựng khung hình, mảnh cắt vỏ vẫn khớp 100 % sau khung kế, `0` khối biến mất đột ngột, `0` đổi vật lý.
  4. **`U-322` / `F074` (`1d417164`):** mở `GetMore` và `Need More Coins` khi đang trong L1/L4/L14 kiểm `Hud.I` ẩn sạch (`0` chồng Pause/0%, `0` 2 ví xu) và khôi phục đúng khi đóng; chạy `iap.cs OK 372`, `wallet.cs DONE all ok`, `u261.cs OK 32`.
  5. **Đổi hàng `DG-3` trong `QUEUE.md`** sang bước **`R1` (`ai = claude`)** (vì `run/design-gate/DG-3/V1/` + `spec.md` đã xong trọn 19 PNG `1320×2868`) và làm tiếp **`U-259`** (chơi mù L8/L17) hoặc **`U-320`** nếu `U-319` đã vào `ws-unity`!

---

# notes-gemini — PREP 2027-01-01 18:14–18:32 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-164933-61157-1871` (`0` xung đột) + chuẩn bị mới hoàn chỉnh **`U-301` skin `L51 Lantern Street` (`f362a71b`)** theo `U51/1-GD-SPEC.md` §3/§8 + chốt trọn **Vòng 2 Trạm 9 Planning** (`proposals-20270101-1830.md`, `F073`, `sessions.csv`); `100 %` vùng art `relay.sh`, cân ngoặc `(0,0,0)`, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Gộp `last_good_tag` & sửa sẵn `U-301` skin `L51 Lantern Street` trong `.wt/gemini` (`f362a71b`, `CityBackdrop.cs`, +225/−1 dòng, `0` collider, `0` đổi vật lý):**
  - `L51.json` (`Lantern Street`, 6 toà / 10 ngôi nhà khung gỗ châu Âu, đã PASS và đang chơi ở vị trí 49) trước đây chưa có nhánh skin trong `CityBackdrop.cs` nên toàn bộ khối `wwall`/`wpost`/`mdW` hiện màu cam bẹt bão hoà không vân, gạch trệt `bk`/`bkw` đỏ cam trơn, cửa sổ `#5f7f8c` không kính, mái phẳng không vân.
  - Đã thêm `isLanternStreet` (`slot == 51`), `LanternStreetHousePalette` (khớp chính xác 6 màu vữa phấn ấm `#F2E3C6/#F0D48A/#E6B596/#D98C5F/#C9D2B4/#E9C9A0` & mái xen kẽ đỏ gạch `#9A4A36` / đá phiến `#52606F` cho từng nửa nhà `A1L/A1R/A2/A3L/A3R/B1L/B1R/B2/B3L/B3R`), `RetintLanternStreetGround` (gạch `tx-brick` trầm nổi TNT đỏ, cửa xanh rêu `tx-wood`, đèn lồng cam hổ phách & cửa tiệm sáng ấm), `RetintLanternStreetUpper` (kính `WindowGlass #324F5E`, khung gỗ sồi đậm `tx-wood`, vữa có vân đá mịn `tx-stone`), `RetintLanternStreetRoof` (mái ngói đỏ/đá phiến có vân + ống khói gạch chóp đá), `BuildLanternStreetPlanters` (4 bồn hoa đá thấp `≤ 0.62 m`, `0` collider ở hai đầu phố `x=±14.5`, ngoài toàn bộ chân nhà & gọn trong bán kính bãi `19 m`), và đăng ký đủ `blockFragSpec` (`L51_BK`, `L51_WW_*`, `L51_RF_*`) cho mảnh vỡ đúng màu.
- **Bước 2 — Hoàn tất Vòng 2 Trạm 9 Planning (`TEST-LOOP.md`, vai "trưởng sản phẩm"):**
  - Ghi 5 đề xuất sản phẩm mới xếp theo Retention & Revenue tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/proposals-20270101-1830.md` (lọc sạch toàn bộ mục vòng 1 Khai đã duyệt và các mục art/UX đang có việc): (1) gỡ 5 màn Thường/Nghỉ dưới 80 % (`L6/L7/L15/L26/L39`) + chốt Hard `44/47` & Boss `50`; (2) xóa xung đột `Starter Pack $2.99` vs `Piggy Bank $2.99` cạnh nhau trên Shop (`F065`); (3) chống mất đống đổ `L7` & khựng cắt lưới đồng bộ (`F073`, `dong-do-bien-mat-L7.jpg` + `109.md`); (4) đồng bộ `Lose Your Streak?` (`+60` vs `Play On 900`) trước khi bật 5 mạng tim (`F040`/`U-319`); (5) chọn 1 hướng icon booster `U-326` (`booster-mau/bang.jpg`) & vá nút thoát offline ở `Need More Coins`.
  - Ghi `F073` vào `findings.csv` và thêm dòng Vòng 2 Trạm 9 vào `sessions.csv` (phiên PREP kế bắt đầu **Vòng 3 Trạm 1**).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (kiểm `L51 Lantern Street` `f362a71b` trên Unity):**
  1. `refresh_unity` (force) → kiểm `0` lỗi compile, `0` cảnh báo `Assets/Scripts/`, `0` lỗi Console.
  2. Mở `L51 Lantern Street` (`slot 51`): kiểm `alive=272 dead=0`, khung `1320×2868` & `1080×1920`, chụp `q0..q3` + trước/giữa/sau sập (xác nhận 6 màu vữa phấn + kính phản chiếu + đèn lồng ấm + 4 bồn hoa thấp không vướng nhà + mảnh vỡ khớp màu tường/mái `ΔE ≤ 5`, `0` đổi vật lý).
  3. Lưu ý `f44802ff` (`U-324`, `U-322/U-327`, `U-321`, `U-237 L49`, `U-151`) hiện đang chờ Claude chấm — nếu có mục nào bị trả về thì xử lý trước; nếu tất cả PASS thì `L51` (`f362a71b`) là commit mới duy nhất cần kiểm và nộp (sau đó còn `U-259`, `DG-3`, `U-320` khi `U-319` vào `ws-unity`, và gắn `U-326` sau khi Khai chọn hướng).

---

# notes-gemini — PREP 2027-01-01 16:39–16:50 (`wt-gemini`, xử lý ngay toàn bộ chỉ đạo trong `LEAD-NOTES.md` 16:40 & 16:42: hoàn tất **`U-326` vẽ 3 hướng icon booster** tại `run/product-loop/booster-mau/bang.jpg` (CHƯA gắn vào game) + cập nhật **`U-322` rev 2** (giữ `Day 1..6`, bỏ hẳn nhãn dưới `+3` gói cứu, chỉnh bố cục thật theo `K2`/`CHU.md` cho Shop/Win/PreLevel/Home, vá luôn `F066`/`F067` City Map K1 header+ví & `F068` khe `Free +3 TNT`, tuân thủ `U-327` sửa đúng đối tượng cũ) + hoàn tất **Vòng 2 Trạm 8** (`layout-r2-audit.md`, `sessions.csv`/`findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — `U-326` (LÀM NGAY theo `LEAD-NOTES.md` 16:42, CHƯA gắn vào game):**
  - Đã tạo 3 hướng icon booster thống nhất (viền navy đồng đều, mỗi booster 1 màu mạnh, `Ball`/`Strike` hết xám chìm trên nền xanh HUD), tách nền BFS + khoét lỗ xích + khử viền trắng `512×512` tại `unity/.loop/run/product-loop/booster-mau/{A,B,C}/ic-{tnt3,ball,net,sky}.png` và ghép bảng tổng hợp gửi Khai chọn tại **`unity/.loop/run/product-loop/booster-mau/bang.jpg`** (1960×1484, có hàng **Hiện tại** + **Hướng A Toy Glossy** + **Hướng B Bold Arcade Emblem** + **Hướng C Vibrant Toy-Box 3D**, đủ cỡ lớn `164 px` nền xanh HUD, **cỡ thật `54 px`** trên nền xanh HUD & ô kem Trước màn, và `74 px` ô gói Shop/Rescue) kèm `booster-mau/README.md`.
  - Độ nổi màu `pop` so với nền xanh HUD `#285CC4`: Hiện tại `Ball 120 / Strike 122` (xám chìm) → **Hướng A** `Ball 218 (vàng đồng) / Strike 183 (tím vàng)` · **Hướng B** `Ball 163 (tím vàng) / Strike 235 (vàng–đỏ cảnh báo)` · **Hướng C** `Ball 237 (cam vàng) / Strike 229 (hồng vàng)`.
- **Bước 2 — `U-322` rev 2 theo nhận xét Lead 16:40 & đo Trạm 8 (`Screens.cs`, `Overlays.cs`, tuân thủ `U-327` sửa đúng đối tượng cũ, `0` lớp đè):**
  - **`(2)` Daily Gift (`Screens.cs:2085`):** trả `"D1".."D6"` về rõ ràng **`"Day 1"`..`"Day 6"`** (cập nhật đồng bộ `CHU.md`).
  - **`(3)` Gói cứu Rescue Pack / Rescue Mega (`Overlays.cs:2855`):** bỏ hẳn nhãn `"Now"` dưới `"+3"` (`packSubs.Add(null)`).
  - **`(4)` Chỉnh BỐ CỤC thật theo `K2`/`CHU.md` (có bảng trước/sau tại `run/product-loop/layout-r2-audit.md`):**
    - **Shop (`Screens.cs` + `Overlays.cs` `BuildK2PriceBtn`):** nút giá mặc định `25→29*k` (`longStr 20→23*k`, lề `side 12% / bot 21% / top 12%`); Starter `barH 74→84*k`, `btnW 140/152→156/166*k` (`35.5%W` khớp `K2 33.4%W` / đối thủ `34%W`), `btnH 64→72*k`, tên gói `27→30*k`; Piggy/NoAds/Solo `btnW 130→140*k`, `btnH 64→68*k`, tên `24→27*k`; Bundles `barH 80→84*k`, `btnW 138→152*k`, `btnH 64→70*k`, tên `26/27→29*k`; Coin 2 cột `barH 68→72*k`, `btn 148×58→152×62*k`, số `23→27*k`.
    - **Thắng / `Cleared!` (`Overlays.cs`):** nâng `footRow` `44→56*k` (`~83–91%H`), nới `bsVlg.spacing 22→44*k` (có `hasExtraBar` giữ `22/14*k`), `stageH 246→238*k`, `topReserve 224→212*k`, `botReserve 146→162*k` — sửa lệch `gap(num→chest)=5.2%H / gap(chest→next)=13.1%H` về khớp `K2/win.png` (`~8–9%H / ~7–8%H`).
    - **Trước màn (`Overlays.cs`):** `wellH 208→218*k` (`21.6%H` khớp `K1/pre 21.3%H`), `rowH 144→152*k`, `boxSz` 2 ô `94→100*k`, 3 ô `82→90*k` (`20.5%W`), 4 ô `74.5→75*k` (giữ lề trong `≥ 10 pt` cả 2 mép), `gap 30/16/7.5 → 28/18/7.5*k`, `vlg.spacing 16→18*k`.
    - **Home (`Screens.cs`):** cụm thẻ hai bên `idealTopHex 318→296*ks`, `idealBotHex 488→452*ks` (bước `156*ks` → khe `~2.2%H` khớp đối thủ `2.0%H`, tăng khoảng thở trên tab `Hard!/Boss!`, lề mép `8→10*ks`).
  - **`(5)` `F066`/`F067` City Map (`Screens.cs:ShowMap`) & `F068` (`Overlays.cs:buildFreeRvBtn`):**
    - Thay đúng đối tượng đầu trang City Map: nút Back `ui-k-btn-blue`, biển tên K1 `ui-k-hex-plate` `148*mapK × 50*mapK` canh đúng tâm `cx=50.0%W` (hết lệch `-2.4%W`), thêm chip `Area N · Lv.x–y`, đổi ví xu sang K1 `BuildK0CoinPill(k: mapK*0.88f)` (hở `≥ 11 pt` ở cả `1320/1080/SE`).
    - `Free +3 TNT`: `ti2 34→31*k`, `rvH.spacing 8→10*k` + spacer `4*k` giữa TNT và `"Free"` (`14*k ≈ 42 px @1320`).
- **Bước 3 — Test Vòng 2 Trạm 8 (`TEST-LOOP.md` — Đo vị trí so với mẫu `U-302`):**
  - Đã đo trên ảnh nét `1320×2868` `c52eee1a` vs `DG-1/K1-home`, `DG-2/K1`, `DG-2/K2` & `CHU.md`, ghi bảng đầy đủ vào `run/product-loop/layout-r2-audit.md`, thêm dòng Trạm 8 vào `sessions.csv` và `F070..F072` vào `findings.csv` (trạm kế tiếp: **Vòng 2 Trạm 9 Planning**).
- **Lượt `GO ROLE=build` kế tiếp (nhớ chụp ảnh GAME THẬT `1320×2868` + `1080×1920` + `750×1334`, KHÔNG dùng ảnh vá đè, kèm bảng vùng khác nhau trước/sau theo `U-327`):**
  1. `U-324` (`b1769dec`): L11/L13/L14/L16/L18/L19/L20 + quét 49 màn `0` mặt vỡ vàng/cam lạ.
  2. `U-322` (`4e0fa544` + commit rev 2 này): chụp ảnh game thật `1320/1080/SE` cho đủ 8 màn + City Map + ConfirmRestart + VND dài, đối chiếu bảng vùng trước/sau (`U-327`).
  3. `U-321` (`7cf7fd67` + `8d849bc5`): kiểm 7 thao tác vuốt + `20` cuộn Shop `0` mua nhầm + `20` chạm lệch `6 pt` + `20` xoay nhà `0` đặt TNT nhầm + `Reduce Motion`.
  4. `U-237` L49 Spiral Row (`63b88a38`): chụp `q0..q3` + trước/giữa/sau sập.

---

# notes-gemini — PREP 2027-01-01 16:29–16:41 (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-154143-61157-7057`; rà soát tĩnh và vá dứt điểm 4 lỗi thật trong **`U-321` (`8d849bc5`)** + chuẩn bị mới hoàn chỉnh **`U-237` skin `L49 Spiral Row` (`63b88a38`)** theo đúng `U49/2-ART.md` PA1 + hoàn tất **Vòng 2 Trạm 7** (`Cleared/Continue/Oops/StreakWarn`, `sessions.csv`/`findings.csv`); `100 %` vùng art/camera/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn & kiểm toán tĩnh trong `.wt/gemini` (2 commit sạch bổ sung, giữ từng việc độc lập):**
  1. **`8d849bc5` (`U-321` — Vá 4 lỗi thật phát hiện khi kiểm toán tĩnh `UIKit.cs` & `Overlays.cs`):**
     - **`UIScrollSafeButton : UnityEngine.UI.Button` (`UIKit.cs`):** phát hiện ở `7cf7fd67`, `UIScrollTapGuard` mới chỉ `return` trong listener âm thanh nội bộ của `UI.Btn`, KHÔNG chặn các `btn.onClick.AddListener(...)` mua hàng mà `Screens.cs` gắn thêm sau đó! Chuyển `UI.Btn` sang `UIScrollSafeButton` ghi đè `OnPointerClick` kiểm `UIScrollTapGuard.ShouldBlockClick(this)` (chặn toàn bộ listener bấm tay khi đang cuộn, trong `0.14 s` sau thả tay, hoặc khi `ScrollRect.velocity.sqrMagnitude > 2500f` đang trôi nhanh — bấm phanh Shop sẽ không mở mua nhầm; gọi `onClick.Invoke()` trong `iap.cs`/`u261.cs` vẫn chạy `100 %`).
     - **`UIScrollSwipeRouter` (`UIKit.cs`):** sửa lỗi `OnBeginDrag` trước đó khoá ngay vào `routingScroll` khi `e.delta == (0,0)` (làm nhánh `10 pt` thành mã chết) hoặc khoá ngang ngay ở `1 px`; giờ đo từ `e.pressPosition`, chỉ khoá sau `≥ 10 pt` (`TryLockAxis`), trừ `lockDx` cho trượt ngang không giật khung đầu, và dọn `MarkScrollDrag(false)` trong `OnDisable`.
     - **`UISwipeGesture` (`UIKit.cs`):** đo từ `e.pressPosition` (bỏ vùng chết kép `9+10 = 19 pt`) + trừ `dragLockOffset` khi khoá trục để thẻ bám ngón 1:1 không nhảy đột ngột, thêm `OnDisable` dọn trạng thái kéo.
     - **Carousel `Continue?` (`Overlays.cs`):** chỉnh công thức `cardW = offerW - 22*k`, `cardGap = 8*k`, `cardPitch = cardW + cardGap`, `pageStep = (totalTrackW - offerW)/(N-1)` để trang 0 hé gói kế `14*k` bên phải và trang cuối hé gói trước `14*k` bên trái (hết khoảng trống rỗng `20*k` bên phải trang cuối), đồng thời cập nhật `lc.rescue = pageBuyBtns[offerPage]` mỗi khi đổi trang.
  2. **`63b88a38` (`U-237` — Skin `L49 Spiral Row` theo `U49/2-ART.md` PA1, `CityBackdrop.cs`, `0` collider, `0` đổi vật lý):**
     - `L49.json` (`39c71d24`) đã vào `ws-unity` nhưng đang dùng màu gạch đỏ–sọc trắng thô của builder cho cả 4 nhà `W1/W2/S1/S2`.
     - Thêm `isSpiralRow` (`slot == 49`) cùng `RetintSpiralRowTower`, `RetintSpiralRowGroundPier`, `RetintSpiralRowHouseWall` và `blockFragSpec` (`L49_T/TC/W1/W2/S1/S2`): chuyển sắc ấm→sáng đúng bảng PA1 (`W1 #CE7E5E` đất nung `tx-brick` → `S1 #E8C98A` mật ong nhạt → `W2 #E3B463` vàng mật ong → `S2 #EAD8B7` đá cát → tháp tâm `T #F2EDE2` đá vôi sáng + băng đá `#DBD3C4` + kính xám-ngọc `#314654` + chóp đèn lồng đồng patin `#499488`/`#3B7D72` + mái hiên cánh W `#B85C3A` & cánh S `#5E7F6E`, giữ trống tuyệt đối quảng trường đổ `+X`/`+X+Z`, `0` xanh bảo vệ, `0` thùng đỏ).
- **Bước 2 — Test Vòng 2 Trạm 7 (`TEST-LOOP.md` — `Cleared/Continue/Oops/StreakWarn`, vai "người vừa thua sát", trên ảnh nét `1320×2868` `dffc2f6c`/`f0bee05a`/`u299`/`u316`):**
  - Đã ghi 1 dòng Vòng 2 Trạm 7 vào `run/product-loop/sessions.csv` và 2 phát hiện `F068` (sev 2: nút `Free +3 TNT` đặt bó TNT nghiêng sát chữ `Free ~4 px`) & `F069` (`dup_of=F013`: xác nhận 42 % vẫn mời 900 xu chờ `U-307(c)` và 2 câu trùng đã vá trong `U-322`) vào `findings.csv`.
- **Tổng danh sách 4 việc tách rời đang sẵn sàng trên `wt-gemini` cho lượt `GO ROLE=build` kế tiếp (kiểm từng việc theo thứ tự ưu tiên):**
  1. **`U-324` (`b1769dec`):** `L11/L13/L14/L16/L18/L19/L20` + quét 49 màn `0` mặt vỡ vàng/cam lạ.
  2. **`U-322` (`4e0fa544`):** 8 màn chính + `Level Chest`, `Get More`, `CoinShortage`, `ConfirmRestart`, `City Map` ở `1320/1080/750` + VND + safe-area Shop.
  3. **`U-321` (`7cf7fd67` + `8d849bc5`):** kiểm đủ 7 mục vuốt mượt + `20` lần cuộn Shop `0` mở mua nhầm + `20` chạm lệch `6 pt` ăn nút + `20` lần xoay nhà `0` TNT đặt nhầm + `Reduce Motion` + `iap.cs OK 372`.
  4. **`U-237` L49 Spiral Row (`63b88a38`):** chụp `q0..q3` `1320/1080` + trước/giữa/sau sập (xác nhận mảnh vỡ đúng màu PA1 + chóp đồng ngọc `#499488`, khung `x 0.05–0.95 y 0.10–0.90`, `0` lỗi Console).

---

# notes-gemini — PREP 2027-01-01 16:04–16:28 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-154143-61157-7057` (`U-317` + `U-316` + `U-320` assets PASS) + hoàn tất 2 commit độc lập tách rời cho **`U-324` (`b1769dec`)** và **`U-321` (`7cf7fd67`)** cùng với **`U-322` (`4e0fa544`)** sẵn sàng trên nhánh + hoàn tất **Vòng 2 Trạm 6** (`Home/Map/DailyGift/Chest/Settings/StarterOffer`, `sessions.csv`/`findings.csv`); `100 %` vùng art/camera/nhìn `relay.sh`, cân ngoặc `(0,0,0)` cả 6 file C#, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Gộp `last_good_tag` & sửa sẵn trong `.wt/gemini` (mỗi việc 1 commit độc lập):**
  1. **Gộp `cg-good-20270101-154143-61157-7057` sạch `0` xung đột** vào `wt-gemini`.
  2. **`b1769dec` (`U-324` — ƯU TIÊN ĐẦU LƯỢT BUILD KẾ, TRƯỚC `U-322`, `CityBackdrop.cs`, +41/−9 dòng, `0` đổi vật lý):**
     - Đã quét đủ **49/49 màn (`L01–L47, L49, L51`)** đối chiếu ảnh `run/product-loop/manh-vo-vang-cam.jpg` & `run/u317-all/L11..L20`, truy ra chính xác 100 % nguồn màu vàng/cam lộ ra sau khi sập:
       - **L13 (`Deco Steps`):** 6 tấm sàn giật cấp `g7uDcLedge` (`kd: box #f4ead1`, cỡ `5.5×0.06×6.5`..`8.9×0.06×9.9 m`) bị `RetintKdMatches` tô vàng `#D8A844` (nhân `_HeroRim` `1.341×` thành vàng chói `#FFE010`) → đổi sang đá kem trầm `#DBD1BD` (`spec=0.04`, tối hơn nhẹ ~8 % so với gờ `#EFE7D6`); đồng bộ luôn lõi trong `kd=0` của `g7uDcCore`/`g7uDcCoreL` sang `tx-brick desat=0.82` khớp tường từng tháp `A/B/C`.
       - **L11, L16, L18, L19, L20 (`g7uCsHead`) & L14 (`g7uDoHead`):** tấm trần phẳng ẩn `box #e3cc87` (`8.6×0.075×9.6` / `10.6×0.075×8.6` / `7.6×0.075×8.6 m`), đĩa nền vòm `L14 icyl #edd891` (`13.5×0.3×13.5 m`) và 4 đĩa tròn `4.3×0.1×4.3 m` sau mặt đồng hồ bị tô vàng đậm rồi bị `PartitionSharedHiddenShells` cắt chia lên toàn bộ `9–16` khối `g7uCsHead` — vừa tạo ô vuông cam giữa tấm nâu + tấm vàng sau đồng hồ ở **L18**, vừa chiếm chỗ `ResolveVisibleShellMaterials` biến hàng loạt khối lõi 3D `g7uCsHead` thành khối vàng cam ở **L16** (và lộ dải vàng ở **L11/L14/L19/L20**).
       - Thêm `RetintKdFlatPlateMatches(..., minSpan=3.5f, maxThick=0.35f)` chạy TRƯỚC `RetintKdMatches` vàng để đưa toàn bộ tấm phẳng/đĩa sau đồng hồ ẩn này về đúng tông đá/gờ của chính toà nhà (`L11 #DAD0BA`, `L14 #D8C6A2`, `L16 #D8CEB8` + lõi `g7uCsCore` `tx-brick #C65240 desat=0.82`, `L18 #968E80`, `L19 #D4C7AE`, `L20 #D4C9B4`), giữ nguyên chi tiết chóp nhỏ `< 1.5 m` ánh vàng.
  3. **`7cf7fd67` (`U-321` — Bộ vuốt mượt iPhone 7 chỗ, `UIKit.cs` + `Overlays.cs` + `Screens.cs` + `CameraRig.cs`, cân ngoặc `(0,0,0)`, `m6gate 0`):**
     - **Một lớp vuốt dùng chung (`UISwipeGesture` + `UIScrollSwipeRouter` + `UIScrollTapGuard` + `DragThresholdSync` trong `UIKit.cs`):** chặn vùng vuốt hệ thống iPhone (`y < 24 pt`, `x < 16 pt`), khoá hướng sau `~10 pt`, đi theo ngón 1:1 (`≤ 1` khung), bật mềm rubber-band ở hai đầu, dùng đường cong `Motion.OutCubic` (`0.18–0.20 s`, tắt trôi tức thì khi `Save.D.rm`), rung nhẹ `Services.Haptics.Play("ui_tap")` khi sang trang/tab/đóng thẻ.
     - **`(1)` Gói ở `Continue?` (`Overlays.cs`):** `offerBanner` dùng `RectMask2D` + `offerTrack` chứa đủ các gói ngang nhau, hé mép gói kế `~16 pt`, thả quá `25 %` hoặc vuốt nhanh `> 360 pt/s` sang gói kế + đổi chấm `offerPager` + giữ nguyên nút chạm `nextOffer` và tên nút `rescueOffer` cho `iap.cs`.
     - **`(2)` Đổi tab `Shop ↔ Home ↔ Map` (`Screens.cs`):** gắn trên `home`, `map`, và qua `UIScrollSwipeRouter` trên `shopScroll.viewport` (vuốt dọc trong Shop khoá sau `10 pt`, không đổi tab nhầm; hai đầu bật nhẹ).
     - **`(3)` `City Map` (`Screens.cs`):** vuốt dọc đổi chương (`mapChapterOffset ± 5`), giữ nguyên nút mũi tên `prevCh`/`nextCh`, mở lại Map từ Home tự đặt lại `mapChapterOffset = 0`.
     - **`(4)` `Shop` (`UIKit.cs` + `Screens.cs`):** `elasticity=0.08`, `decelerationRate=0.09`, thêm dải mờ đáy `shopBotFade` (`34*k`, tự mờ về `0` khi tới cuối danh sách), và `UIScrollTapGuard` chặn bấm nhầm nút mua trong khi đang cuộn & `0.12 s` ngay sau thả tay.
     - **`(5)` Kéo xuống để đóng (`Screens.cs`):** chỉ gắn trên `Settings`, `Daily Gift` khi đã nhận (`!canClaim`), và `Level Chest` xem trước; **tuyệt đối không gắn** lên `Continue?`, `Not Quite!`, `Oops!`, `Lose Your Streak?`, `GetMore`, `CoinShortage`, `OfferModal`, `PreLevel`.
     - **`(6)` Ngưỡng kéo (`UIKit.cs`):** `DragThresholdSync` đặt `EventSystem.pixelDragThreshold = Clamp(Round(9 * UI.Scale), 12, 36)` (`~9 pt` ở mọi mật độ màn hình để chạm lệch `6 pt` vẫn ăn nút).
     - **`(7)` Xoay nhà trong màn (`CameraRig.cs`, giữ nguyên chữ ký public, không đụng `Game.cs`/`Pointer.cs`):** bám ngón 1:1 (`smoothTime 0.032 s` khi đang kéo, `0.12 s` khi thả, đổi ngay khi `reduceMotion`), nhận flick `> 360 pt/s` hoặc `> 38 pt` để xoay đúng 1/4 vòng + rung nhẹ.
- **Bước 2 — Test Vòng 2 Trạm 6 (`TEST-LOOP.md` — `Home/Map/DailyGift/Chest/Settings/StarterOffer`, vai "người quay lại sau 3 ngày", trên ảnh nét `1320×2868` `f0bee05a` & `c52eee1a`):**
  - Đã ghi 1 dòng Vòng 2 Trạm 6 vào `run/product-loop/sessions.csv` và 2 phát hiện `F066..F067` (cùng `dup_of=F037`: thanh đầu City Map thiếu nhãn Area/chương và ví xu phẳng lệch K1/K2) vào `findings.csv`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (kiểm lần lượt từng việc tách rời trên Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới.
  2. **Việc 1 — `U-324` (`b1769dec`):** chụp trước/sau `1320×2868` cho **`L11, L13, L14, L16, L18, L19, L20`** + quét nhanh lại 49 màn xác nhận `0` mặt vỡ vàng/cam lạ, vật lý `0` đổi.
  3. **Việc 2 — `U-322` (`4e0fa544`):** chụp đủ 8 màn chính + `Level Chest`, `Get More`, `CoinShortage`, `ConfirmRestart`, `City Map` (`PastLast`) ở `1320×2868`, `1080×1920`, iPhone SE `750×1334` + VND dài + safe-area Shop; xác nhận `iap.cs OK 372`, `u261.cs OK 32`.
  4. **Việc 3 — `U-321` (`7cf7fd67`):** chạy bench/dải khung từng mục 1–7 ở `1320` và `1080`: Continue swipe + peek `~16 pt`, đổi tab Home/Map/Shop & khoá dọc Shop, City Map vuốt dọc, 20 lần cuộn Shop `0` mở mua nhầm, kéo xuống đóng Settings/Daily đã nhận, `pixelDragThreshold ~ 9 pt` (20 chạm lệch `6 pt` ăn nút), 20 lần xoay nhà `0` TNT đặt nhầm, `Reduce Motion` đổi ngay; đo FPS & `iap.cs OK 372`, Console `0/0`. (Lưu ý mục thử 120 Hz ProMotion chỉ đo/báo số liệu, không bật mặc định.)

---

# notes-gemini — PREP 2027-01-01 15:44–16:05 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-143633-61157-508` (U-315 PASS) + hoàn tất trọn bộ **`U-322`** Bước 1 (`run/product-loop/CHU.md`), Bước 2 (8 mẫu so sánh `run/product-loop/chu-mau/01..08.jpg` + `00-overview.jpg`), Bước 3 (1 commit độc lập sửa `UIKit.cs`, `Hud.cs`, `Overlays.cs`, `Screens.cs` gồm đủ mục `(a)–(m)` + `LEAD-15` + `LEAD-16` + `F062`) + hoàn tất **Vòng 2 Trạm 5** (`Shop/Starter/Piggy/RemoveAds/GetMore/Rescue`, `sessions.csv`/`findings.csv`); `100 %` vùng art/nhìn `relay.sh`, cân ngoặc `(0,0,0)`, `m6gate 0`, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Gộp `last_good_tag` & hoàn tất trọn bộ `U-322` (`LEAD-13`, `LEAD-15`, `LEAD-16`) trong `.wt/gemini`:**
  1. **Gộp `cg-good-20270101-143633-61157-508` sạch `0` xung đột** vào `wt-gemini`.
  2. **`U-322` Bước 1 — `run/product-loop/CHU.md`:** bảng đo bố cục Đối thủ A & B theo `%` màn hình cho 8 màn chính (đỉnh–đáy thẻ, cỡ tựa, cỡ số chính, nút chính, khoảng cách, số dòng), kiểm toán đầy đủ từng chuỗi UI trong `Screens.cs`/`Overlays.cs`/`Hud.cs`/`UIKit.cs` (GIỮ/RÚT/BỎ/SỬA), và bảng giảm số từ đạt **`−41.7 %` tới `−62.5 %` (`≥ 40 %`)** ở cả 5 màn mục tiêu (Home `−45.5 %`, Trước màn `−41.7 %` / chữ nhãn `−62.5 %`, Thua/Continue `−44.4 %`, Shop `−46.9 %`, Daily Gift `−45.5 %`, Level Chest `−53.8 %`).
  3. **`U-322` Bước 2 — `run/product-loop/chu-mau/` (`01-home.jpg`..`08-daily-gift.jpg` + `00-overview.jpg`):** 8 bảng 3 cột **Cũ (City Blast) · Mới (U-322) · Đối thủ** (tiêu đề tiếng Việt rõ nét, ảnh đối thủ chỉ ở thư mục `run/` bị ignore, không vào repo).
  4. **`U-322` Bước 3 — 1 commit độc lập (`UIKit.cs`, `Hud.cs`, `Overlays.cs`, `Screens.cs`, cân ngoặc `0, 0, 0`, `m6gate 0`):**
     - **`(a)` Shop (`F052` + chữ rõ hơn):** thêm `ShopTopSafeFitter` đồng bộ live `shopTopBar` & `listHost.offsetMax.y` theo `col.anchorMax.y` (cả notch thật lẫn safe-area giả lập) + viền vàng `#F5B82E` + tựa `"Shop"` canh giữa như đối thủ; bỏ dòng mô tả dài ở 3 hàng Booster (`Screens.cs`), giữ 2 dòng to (`24*k` tên + `18*k` `Owned: N`/`Lv.N`), tăng cỡ tên gói (`27*k`) & `Need N` (`16*k`, `min 14`), bỏ chữ `"Coins"` lặp dưới `100,000`, rút `Daily Gift` Shop thành `"Day 1/7 · +100"` (`F063`), rút footer thành `"Sandbox · No charge"` (giữ tên `footNote` cho `iap.cs`).
     - **`(b)` Thẻ thua / `Continue?` (`Overlays.cs`):** Step 1 chỉ **đúng 1 câu ≤ 5 từ** (`Only N% to go!` / `4 buildings still up!` / `42% of 85% goal`, bỏ câu trùng thứ hai); Step 2 (`Not Quite!`) thanh `%` + **đúng 1 câu** (`4 buildings still up!` / `A few pieces left.` / `PlainLoseTip`).
     - **`(c)` `Level Chest` (`Screens.cs`):** bỏ câu lặp `"2 more wins to open!"` (đã có thanh `3/5`), rút `"+100 Coins"` → `"+100"` cạnh icon xu; `Tap to Open! (0/3)` → `"Tap to Open!"`.
     - **`(d)` Trước màn Khó/Boss (`Overlays.cs`):** `"Hard Level!"`/`"Boss Level!"` → `"Hard!"`/`"Boss!"`; tem thưởng bỏ chữ `"Bonus"` nhỏ, giữ icon xu lớn + `"+50"`/`"+100"`; `"Select Boosters"` → `"Boosters"` (`"Unlocks Lv.9"`).
     - **`(e)` `Get More` & `CoinShortage` (`Overlays.cs`):** bỏ nút `"Not Now"` thừa (đã có nút đỏ `closeX`), rút `"Need N more"` → `"Need N"`, rút `UI.BoosterLine` còn ≤ 5 từ.
     - **`(f)` `Daily Gift` (`Screens.cs`):** ô ngày 1–6 rút `"Day N"` → `"D1"`..`"D6"`, `"Day 7 Bonus"` → `"Day 7"`, `"Come Back Tomorrow"` → `"Tomorrow"`.
     - **`(g)` Home & `TabBar` (`Screens.cs`):** chỉ hiện chữ ở **tab đang chọn** (2 tab không chọn chỉ hiện icon lớn như đối thủ); đồng hồ ưu đãi đổi sang dạng gọn `"47h 59m"` / `"12m 34s"` cỡ `≥ 13 pt`; chuỗi thắng rút `"Streak 4 · +60"`; `homeChestProgTxt` nâng `≥ 13 pt`.
     - **`(h)` & `(l)` Trong màn (`Hud.cs`, `F057`):** `"Tap to place TNT"` chỉ hiện ở L1–L3 (`curLvIdx < 3`); `"Net up · Place TNT"` / `"Net up · Tap BLAST!"` đổi sang chữ vàng `#FFE47A` + viền tối trên pill xanh đậm đồng bộ `"Tap to Swing"`.
     - **`(i)` & `(k)` & `F062` Gói cứu (`Overlays.cs`, `F054`):** `"This level"` → `"Now"` (`≥ 13 pt`); nút phụ `Play On 900` tăng chiều cao `78/86*k` + `"Need N"` nâng lên `y=19*k` cách viền vàng đáy `≥ 6 pt`; `foHead` (`Rescue Pack`/`Rescue Mega`) khống chế 1 dòng `38*k` + `Truncate` để không ngắt 2 dòng khi hiện giá VND dài.
     - **`(j)` Heo đất (`Screens.cs`, `F051`):** `"Full!"` / `"Ready to break!"` / `"Min 1,500"` (`minSize=14`, hết cắt cụt `"Min 1,500 ·"`).
     - **`(m)` `New Levels Soon` (`Screens.cs`, `F059`):** chuyển từ hộp xám phẳng cũ sang khung K1 `ui-k-btn-blue` (sắc dịu + `UI.CardTxt` viền xanh đậm) trên cả City Map và Home.
     - **`LEAD-15` (`ConfirmRestart`, `Screens.cs`):** gắn `confirm` trực tiếp vào `UI.root` + thêm `closeX` (`ui-k-btn-x`) để nút Back Android đóng đúng thẻ; đổi nút `Reset` sang `ui-k2-btn-blast-red` sliced gọn trong lề `28*k` (hết lấn góc bo thẻ); rút cảnh báo gọn 2 dòng.
     - **`LEAD-16` (`Home > Boosters`, `Screens.cs`):** gắn `() => ShowShop("sec_Boosters")` và cho `FocusShopCardRoutine` canh đầu mục `sec_*` sát đỉnh khung nhìn.
- **Bước 2 — Test Vòng 2 Trạm 5 (`TEST-LOOP.md` — Shop/gói/ví/thiếu xu/heo đất, vai "người định mua lần đầu", trên ảnh `1320×2868` bản `dffc2f6c` `mac-shots/u316/` + `uxtour`):**
  - Đã ghi 1 dòng Vòng 2 Trạm 5 vào `run/product-loop/sessions.csv` và 4 phát hiện `F062..F065` vào `findings.csv` (trong đó `F062` `Rescue Pack` ngắt 2 dòng khi giá VND dài & `F063` `Daily Gift` Shop xuống dòng chữ `Coins` đã được sửa sẵn ngay trong commit `U-322`!).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (kiểm `U-322` trên Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới.
  2. Chụp đủ 8 màn chính + `Level Chest`, `Get More`, `CoinShortage`, `ConfirmRestart`, `City Map` (`PastLast`) ở cả **`1320×2868`, `1080×1920` và iPhone SE (`750×1334`)**, kèm giá VND dài `1.234.000 ₫` & giả lập safe-area Shop cuộn: kiểm `0` chồng đầu trang Shop (`F052`), `0` cắt cụt Piggy (`F051`), `Need N` cách viền `≥ 6 pt` (`F054`), `Rescue Pack` 1 dòng (`F062`), `Tap to place TNT` hiện ở L1–L3 & tắt ở L4+, `Net up` vàng nổi (`F057`), Home > Boosters cuộn tới `sec_Boosters` (`LEAD-16`), `Reset Progress` bấm `App.I.OnBack()` đóng đúng `confirm` & nút đỏ gọn trong thẻ (`LEAD-15`), chữ nhỏ nhất `≥ 13 pt`, lệch tâm chữ trong nút `≤ 1 pt`.
  3. Chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`; lưu ảnh trước/sau cho Claude chấm 1:1 và Lead gửi Khai.
  4. Việc PREP kế tiếp: **`U-321`** (bộ vuốt mượt iPhone 7 chỗ: gói Continue?, đổi tab Home/Map/Shop, City Map, Shop cuộn mượt, kéo xuống đóng thẻ phụ, `pixelDragThreshold`, xoay nhà).

---

# notes-gemini — PREP 2027-01-01 14:34–14:48 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-141651-61157-19832` (U-313 + U-314 + U-299 đã PASS) + hoàn tất 2 commit tách rời cho **`U-316`** & tài nguyên tim **`U-320`** + xuất đủ bộ ảnh mẫu `1320×2868` Home & `More Lives` cho Lead gửi Khai duyệt (`LEAD-12`) + hoàn tất **Vòng 2 Trạm 4** (`L31–L49`, `sessions.csv`/`findings.csv`); `100 %` vùng art `relay.sh`, `m6gate 0` chặn, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Gộp `last_good_tag` & sửa sẵn trong `.wt/gemini` (mỗi việc 1 commit độc lập):**
  1. **Gộp `cg-good-20270101-141651-61157-19832` sạch `0` xung đột** vào `wt-gemini` (giữ nguyên commit `81ba6e3a` **`U-317`** Mảnh vỡ cắt lưới vỏ `kd` + world/cyl UV + tan mượt `≥ 0.48 s` phía trên nền mới nhất).
  2. **`d41e4904` (`U-316` — Thẻ bán rõ hơn, phần nhìn và chữ, `Overlays.cs` + `Screens.cs`, cân ngoặc `0, 0, 0`, `m6gate 0`):**
     - **`U-316(1)` (`Overlays.GetMore`, `F035`):** khi thiếu xu (`!afford`) VÀ có quảng cáo sẵn (`MockAds.RewardedAvailable() && MockAds.CanClaimFreeBooster(b.key)`), đưa nút `Free +1` lên TRÊN dùng nút chính xanh lá `ui-k-btn-green` (`336×96/106*k`, sheen sweep, `ui-ic-white-play` + `"Free +1"` `38*k`), và đẩy nút mua xu xuống dưới thành nút phụ xanh dương `ui-k-btn-blue` (`308×74/80*k`, giữ `"Need N more"` sạch phía dưới nút không chạm viền vàng) — khớp đúng kiểu `Continue?` ở `U-288(2)`. Khi đủ xu hoặc hết quảng cáo giữ nguyên bố cục hiện tại.
     - **`U-316(2)` (`Screens.cs` & `Overlays.Lose`, `F033`):** thêm tên ngắn booster (`b.shortName`: `"Ball"`, `"Net"`, `"Strike"`) bên dưới số lượng ở **mọi gói bán** có booster (`Starter/Builder/Master` modal & Shop, `Demolition Pack`, `Mega Pack`, `Booster Bundle`, và `Rescue Pack / Rescue Mega` trên `Continue?`); tăng `tileRowH` (`110–122*k`) đủ chỗ cho icon + số + tên ngắn không đè, giữ `"This level"` 1 dòng `≥ 13 pt` trên TNT tile.
     - **`U-316(3)` (`Screens.cs:3344`, `F034`):** đổi phụ đề `Remove Ads` từ `"Forever"` sang **`"No forced ads.\nReward ads optional."`** (**đúng 6 từ tiếng Anh**, `UI.bodyBold`, `bestFit 12..15*k`, 2 dòng gọn trong `naInfo` `124–132*k`) và cập nhật mô tả xác nhận mua tương ứng; không đụng dòng heo đất (`F032` chưa duyệt).
  3. **`U-320` (`LEAD-12` — Tài nguyên tim nét `512×512` & bộ ảnh mẫu `1320×2868` cho Lead gửi Khai trước khi gắn):**
     - Tự vẽ và tách nền sạch 2 icon tim K1 gốc: `Assets/Resources/UI/ic-heart.png` (`512×512`, `hard = 0.000`) & `Assets/Resources/UI/ic-heart-broken.png` (`512×512`, `hard = 0.000`), kiểm 1:1 trên nền tối `#12234C` & nền trời `#3AA8F5`: `0` viền trắng, `0` bóng lem. (Chưa gắn code UI theo đúng luật `U-320`: chờ Khai duyệt mẫu + `U-319` của Claude vào `ws-unity`.)
     - Đã xuất đủ bộ ảnh mẫu `1320×2868` tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/u320-mockups/` (`u320-overview.png`, `home-L20-full.png`, `home-L20-timer.png`, `more-lives-rv.png`, `more-lives-no-rv.png`, `lose-heart-break-strip.png`, `README.md`) để Lead gửi Khai xem.
- **Bước 2 — Test Vòng 2 Trạm 4 (`TEST-LOOP.md` — `L31–L49`, vai "người giỏi", trên ảnh mới `f0bee05a` + `u308/u298/u237` + `u236-49/u301-51`, theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Vòng 2 Trạm 4 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 4 phát hiện `F058..F061` vào `findings.csv` (`F058` `dup_of=U-318`: L41–L49 trên Map toàn màn thường; `F059` `dup_of=F037`: nhãn `"New Levels Soon"` xám mờ lệch K1; `F060` sev 2: TNT đỏ trên vòm cam-đỏ L46 hơi gần tông; `F061` sev 2: sảnh kính L45 hơi sáng xanh ngọc hơn thân xám).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (kiểm theo thứ tự ưu tiên trên Unity):**
  1. `refresh_unity` (force) → kiểm `0` lỗi compile C#, commit `.meta` mới sinh cho `ic-heart.png` & `ic-heart-broken.png` (kiểm `ASTC 4×4` + mipmap, tổng `ASTC ≤ +25 MB`), kiểm `17/17` shader sạch (`HybridCasualToy.shader` biên dịch sạch Metal + GLES3).
  2. **Kiểm `U-317` (ưu tiên số 1):** chạy bench chụp đủ `L1–L47, L49, L51` (trước / `+0.5 s` / đứng yên, lưu ảnh gốc `1320×2868` cho Claude soi 1:1), đo `ΔE ≤ 5` từng mặt mảnh vs vỏ gốc, kiểm mảnh cong L5/L8, gạch răng cưa L4, thân đứng L8 có vân, tan mượt `≥ 0.48 s` khi quá `maxFrag`, đo vật lý cùng chuỗi TNT ở `L3/L8/L20/L45` lệch `≤ 1` điểm %, FPS tụt `≤ 5 %`.
  3. **Kiểm `U-316`:** chụp `1080×1920` & `1320×2868` soi 1:1 cho `Get More` (thiếu xu + có QC → `Free +1` xanh lá to ở trên, mua xu xanh dương ở dưới; đủ xu hoặc hết QC → như cũ), mọi gói bán (`Starter`/`Builder`/`Master` modal & Shop, `Demolition`/`Mega`/`Booster Bundle`, `Rescue`/`Rescue Mega`) có tên ngắn `Ball`/`Net`/`Strike` gọn không đè, `Remove Ads` hiện rõ `"No forced ads. / Reward ads optional."`; chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`.
  4. Việc PREP kế tiếp: **`U-321`** (vuốt mượt cho iPhone: gói `Continue?`, đổi tab Home/Map/Shop, City Map, Shop cuộn mượt, kéo xuống đóng thẻ phụ, `pixelDragThreshold`, xoay nhà) + gắn `U-320` sau khi `U-319` vào `ws-unity` và Khai duyệt mẫu `u320-mockups/`.

---

# notes-gemini — PREP 2027-01-01 14:19–14:33 (`wt-gemini`, 1 commit code/shader tách rời cho **`U-317`** Mảnh vỡ cắt lưới vỏ `kd` đúng hình/vân/màu + tan mượt `≥ 0.48 s` + hoàn tất **Vòng 2 Trạm 3** (`L16–L30`, `sessions.csv`/`findings.csv`); `100 %` vùng art `relay.sh` (`CityBackdrop.cs` + `HybridCasualToy.shader`), `0` sửa `Sim.cs`/vật lý, `0` `.meta` mới, `m6gate 0` chặn, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn **`U-317`** (ưu tiên số 1 ngay sau `U-313`, `LEAD-11`, 100 % bên trong `CityBackdrop.cs` + `HybridCasualToy.shader`, KHÔNG đụng `Sim.cs`):**
  1. **`HybridCasualToy.shader` (+63/−3 dòng, cân ngoặc `0, 0, 0`):**
     - Bổ sung `_UseWorldUV` (`0/1`): tự chiếu UV theo mét thật `3.2 m` (khớp `Sim.BoxMesh`) cho các lưới `kd` không có UV — nhánh hộp phẳng cho `kd box/ibox/prism` và nhánh trụ tròn 360° không vết nối (`atan2` 2 nhánh + `tex2Dgrad` + số chu kỳ nguyên) cho `kd cyl/icyl/cone/rcone/dome`.
     - Bổ sung instanced `_FragHalf` (`float4`, `.w > 0.5`) truyền đúng bán kính thật của lưới mảnh cắt `frag_shell` để `topBevel`/`foot`/`ao`/`edgeCrease` khớp khối nguyên vẹn (`ΔE ≈ 0`).
     - Bổ sung instanced `_Dissolve` (`0..1`): ma trận Bayer 4×4 `clip` giữ render opaque hoàn toàn (`0` lỗi sắp xếp trong suốt, `0` chi phí khi `_Dissolve == 0`) cho hiệu ứng tan dần `≥ 0.48 s` khi quá `maxFrag` hoặc mảnh cũ bị đẩy khỏi `Sim.frags`.
     - Bổ sung micro-spall nhẹ (`±3.5 %`, không đổi tông màu) trên các mặt gãy (`_UseVertColor > 0.5 && vertCol.a < 0.75`).
  2. **`CityBackdrop.cs` (cân ngoặc `0, 0, 0`):**
     - **Khối còn đứng có vân thật (sửa L8 thân trên trơn & tháp gạch/đá L06–L20):** `RetintKdMatches` tự bật `_UseWorldUV = 1` khi gán texture (`tx-brick`, `tx-stone`, `tx-concrete`, `tx-wood`); gắn `"tx-brick"` + `_UseWorldUV = 1` cho trụ tròn & tháp giữa L8 Star Fort (`g7uChCore`, `g7uBkCore`), L07/L09/L10/L15/L16/L17/L19, và `"tx-stone"` cho L06/L18; tách `qWuv` trong `ConsolidateLevelMaterials` và bỏ qua các lưới đã gom `_UseVertColor`.
     - **`PartitionSharedHiddenShells(sim)`:** tại lúc nạp màn (trước `ConsolidateLevelMaterials`), tìm mọi vỏ `kd` dùng chung vượt diện tích của khối `hide=True` (như trụ tròn `5.4 m` `kd icyl` ở L8 phủ 4 khối lõi `184..187`, hay L06/L14/L20/L22…) rồi cắt chính xác theo Voronoi sang từng khối lõi đồng tầng (giữ nguyên đường cong, nướng sẵn UV trụ `3.2 m` liền mạch, đóng nắp mặt cắt tối hơn `6.5 % ≤ 8 %`, lưu `instancedDecorColor` cho `ResolveVisibleShellMaterials` & `Fx`). Khi 1 góc trụ vỡ, chỉ góc đó vỡ thành mảnh gạch cong, 3 góc còn lại vẫn đứng nguyên vỏ gạch cong!
     - **`CaptureBlockShellSnapshots` + `OnSimBlockFail` + `SyncShellSlicedFragments` + `BuildSlicedCellMeshes`:** móc `sim.onFail += OnSimBlockFail` (không sửa `Sim.cs`), ghi đúng `(P, Q, vel, angVel)` trước `Sim.Fragment` và tính lại đúng lưới cắt `(nx, ny, nz)` của `Sim.Fragment`. Khi mảnh xuất hiện, tắt `fr.mr` và gắn `frag_shell` (`0` collider, `0` Rigidbody — vật lý/khối lượng/điểm giữ nguyên `100 %`):
       - Khối lõi hiển thị (`!hide`): vẽ đầy ô `≥ 0.95` kích thước ô gốc (mặt ngoài bám đúng `±H`, UV khớp `Sim.BoxMesh`), mặt gãy cùng tông tối `6.5 % ≤ 8 %`, và tường gạch (`tx-brick`) tạo **răng cưa so le theo hàng gạch `0.40 m`** ngay trên mép gãy!
       - Mọi vỏ `kd` của khối (thanh ván cong & đai sắt L5 Silos, vòm cửa sổ & kính `WindowGlass` L4/L20/L40/L45, trụ tròn L8…): cắt trực tiếp theo **chỉ các mặt phẳng cắt nội bộ** của ô `(cx, cy, cz)` bằng Sutherland-Hodgman 3D, giữ nguyên mọi phần nhô ra ngoài `±H`, đóng nắp mặt gãy cùng tông tối `6.5 %` và gom về **1–2 submesh** dùng `_UseVertColor = 1` + GPU instancing (giữ FPS & SetPass).
       - Khối `hide=True` chỉ có tấm mặt dựng mỏng (`L40`/`L45` kính `0.06 m`): tự thêm lõi đệm thụt `0.90×` cùng tông tường để mặt sau không mỏng như giấy; còn vỏ trụ tròn dày (`L08`/`L06`/`L14`) bỏ lõi đệm để vỡ ra **100 % mảnh cong thật**.
     - **Quá `maxFrag` tan mượt `≥ 0.48 s` (không biến mất trong 1 khung):** bắt cả hai trường hợp — khối bị `RemoveBody` khi hết chỗ `maxFrag` (`0` mảnh sinh ra → sinh `DissolveGhost` bay theo quán tính + trọng lực, tan dần `0.50 s` bằng Bayer dither `_Dissolve`) và mảnh cũ bị `Sim.FreeFragSlots → RemoveFrag` đẩy ra (`DissolveGhost` tại vị trí cuối, tan dần `0.48 s`).
- **Bước 2 — Test Vòng 2 Trạm 3 (`TEST-LOOP.md` — `L16–L30`, vai "người chơi bình thường", trên ảnh mới `f0bee05a` `uxtour` 14:19 + `5229b758`, theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Vòng 2 Trạm 3 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 4 phát hiện `F054..F057` vào `findings.csv` (`F054` sev 3: `15-continue-pack.jpg` dòng `"Need 780 more"` chạm viền vàng đáy nút phụ `Play On 900`; `F055` sev 3 `claude`: `05-before-boss.jpg` màn 20 Boss ô `+3 TNT` hiện ổ khoá `Lv.12` (chưa chắc do uxtour); `F056` `dup_of=U-317`: `L20-mid.png` xác nhận mảnh gạch phẳng trước U-317; `F057` sev 2: `17-net.jpg` dòng `"Net is up! Place TNT"` kém tương phản hơn `"Tap to Swing"`).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (kiểm **`U-317`** trên Unity):**
  1. `refresh_unity` (force) → kiểm `0` lỗi compile C#, kiểm `HybridCasualToy.shader` biên dịch sạch Metal + GLES3 (`17/17` shader sạch), `0` lỗi/cảnh báo Console.
  2. Chạy bench chụp **TẤT CẢ L1–L47, L49, L51** (mỗi màn 3 ảnh: trước / `+0.5 s` / đứng yên, ghép bảng + lưu gốc `1320×2868` cho Claude soi 1:1): kiểm màu từng mặt mảnh so vỏ gốc `ΔE ≤ 5`, thân tròn L5/L8 vỡ ra mảnh cong có vân gạch, L4 gạch răng cưa + vòm cửa sổ, L8 thân trụ đứng có vân gạch, L20/L40/L45 giữ đúng vỏ kính/đá không đổi màu, `0` khối biến mất trong 1 khung khi vượt `maxFrag`.
  3. Đo lại vật lý cùng chuỗi TNT trên `L3, L8, L20, L45` xác nhận lệch `≤ 1` điểm % (kỳ vọng `0.0 %` vì `0` đổi collider/Rigidbody), đo FPS lúc sập không tụt quá `5 %`, chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`.
  4. Việc PREP kế tiếp sau khi `U-317` sẵn sàng: **`U-320`** (`LEAD-12`: vẽ tim nét `1320`, ảnh mẫu Home + More Lives gửi Khai duyệt trước khi gắn) và `U-316` + sửa nhỏ `F054`/`F051`/`F052`.

---

# notes-gemini — PREP 2027-01-01 12:54–13:10 (`wt-gemini`, 2 commit tách rời chốt nốt **17 ảnh thẻ vật liệu + icon cốt lõi + 7 gói xu Shop HD** cho **`U-314`** + hoàn tất **Vòng 2 Trạm 2** (`L6–L15`, `sessions.csv`/`findings.csv`); tổng ASTC đo từ `.meta` thật `37.03→58.57 MB` = **`+21.53 MB ≤ 25 MB`**, `0/277` ảnh còn `hard > 0.30`, `m6gate 0` chặn, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Chốt nốt nhóm ảnh `< 1.0×` và `< 384 px` của `U-314` (2 commit tách rời trong `.wt/gemini`):**
  1. **Commit `U-314(4c)` — Thẻ vật liệu HD `704×704` + 7 icon UI cốt lõi HD `384–512 px` (`CityBlastAssetPipeline.cs` + 10 PNG):**
     - Phát hiện khi kiểm toán tỷ lệ hiển thị thật ở `1320×2868` (`1*k = 3.000 px`): 3 thẻ vật liệu `card-brick`, `card-concrete`, `card-steel` còn ở `256×256` trong khi `NewCard` hiển thị `230*k = 690 px` (**`0.37×` → sẽ trượt `resaudit.cs`!**), `ic-daily` `256×256` (`0.53×` ở lễ mở quà `480 px`), `tab-map` `160×160` (`0.80×` & thiếu viền xanh đậm đồng bộ với `ic-home-v3`/`ic-shop-stall`), `ic-hand` `192×192` (`0.79×` ở `PreLevel` U-299(4) `243 px`), `ui-ic-no-ads` `256×256` (`hard=0.33`), `ic-shop-stall`/`ic-boosts`/`ic-tnt` `256×256` (`< 384 px`).
     - Đã vẽ lại bản gốc native `1:1` HD (tách nền BFS + khoét lỗ trong `tab-map`/`ic-tnt` + khử viền trắng + làm mịn mép anti-alias `hard = 0.000`, giữ đúng tỷ lệ lấp đầy & tâm gốc) và render vector SDF `384×384` cho `ui-ic-no-ads`: `card-brick/concrete/steel` **`704×704`** (`1.02× ≥ 1.0`), `ic-daily` **`512×512`** (`1.07×`), `tab-map`/`ic-shop-stall`/`ic-boosts`/`ic-hand`/`ic-tnt`/`ui-ic-no-ads` **`384×384`** (`1.58–1.83×`, **`hard = 0.000`** tất cả `10/10` ảnh); bổ sung `tab-map` vào `ShouldEnableUIMipmaps` trong `CityBlastAssetPipeline.cs` (cân ngoặc `0, 0, 0`).
  2. **Commit `U-314(4d)` — Trọn bộ 7 gói xu Shop `ic-coins-pack-1..7.png` HD `384×384` (`hard = 0.000`):**
     - `ic-coins-pack-1..7` trước đây là `256×256` viền răng cưa (hiển thị tới `372×336 px` ở Shop Hero = `0.76×` và `~300 px` ở các gói xu = `0.85×`). Đã vẽ lại bản gốc HD cả `7/7` gói (giữ đúng bố cục xu/túi/hòm/rương/xe rùa/xe goòng + viền xanh đậm `#14224A`), tách nền + khoét lỗ khung xe rùa/xe goòng (`hard = 0.000` cả `7/7`, tỷ lệ `≥ 1.14×`), đã soi kiểm toàn bộ `17/17` ảnh trên nền tối `#12234C` xác nhận `0` viền trắng, `0` bóng lem.
  3. **Kiểm toán tổng dung lượng ASTC & `m6gate`:** đo trực tiếp từ `.meta` nền `cg-good-20270101-120853-61157-10522` (`37.03 MB`) → hiện tại (`58.57 MB`): tăng **`+21.53 MB ≤ 25.00 MB`** (đĩa PNG `+20.49 MB`); `m6gate.py` **`0` chặn**; `100 %` file đổi trong `wt-gemini` thuộc vùng art `relay.sh`.
- **Bước 2 — Test Vòng 2 Trạm 2 (`TEST-LOOP.md` — `L6–L15` trên ảnh `uxtour` `005bb2a1` + `u303`, vai "người ít chơi game", theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Vòng 2 Trạm 2 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 3 phát hiện `F051..F053` vào `findings.csv` (`F051` sev 3: Shop Piggy Bank `20-shop-top.jpg` cắt cụt dòng thành `"Min 1,500 ·"` do `Screens.cs:3303` `resizeTextMinSize=16 == fontSize=16`; `F052` sev 3: cuộn Shop `21-shop-middle.jpg`/`22-shop-bottom.jpg` thẻ trượt sau ví `700` & chữ `Shop` khi `SafeColumn` có offset `62 pt`; `F053` `dup_of=U-314`: ghi nhận 17 ảnh mờ trên `005bb2a1` đã được vẽ lại HD trong phiên này). Không sửa `Screens.cs` trong phiên này để giữ `wt-gemini` gọn 100 % cho `U-313` + `U-314`; sửa `F051`/`F052` ở lượt đánh bóng kế sau khi `U-313`/`U-314` PASS.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp:** giữ nguyên danh sách kiểm `U-313` trước → `U-314` (gồm `resaudit.cs` ở `1320×2868` Quality 2, `AuditMobileTextureSettings`, lưu bản gốc PNG `1320×2868` vào `unity/.loop/run/crisp/<sha>/` theo `DO-NET.md`, `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`).

---

# notes-gemini — PREP 2027-01-01 12:34–12:49 (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-120853-61157-10522` + hoàn tất trọn bộ **`U-313`** và 2 hạng mục cuối của **`U-314`** (`map-coastal-bg` `1728×3072` & `la-atlas` `2048×1464`) + hoàn tất **Vòng 2 Trạm 1** (`sessions.csv`/`findings.csv`); `100 %` (`96/96` file) vùng art `relay.sh`, `m6gate 0` chặn, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Gộp `last_good_tag` & hoàn tất trọn bộ `U-313` + `U-314` trong `.wt/gemini` (mỗi phần 1 commit độc lập):**
  1. **Gộp `cg-good-20270101-120853-61157-10522` sạch 0 xung đột** vào `wt-gemini` (đưa đủ `U-311`, `U-308`, `U-309`, `U-305`, `U-302`, `U-304`, `U-298`, `U-297`, `U-299` đã PASS & bản gỡ `66da77a8` lên nền mới nhất).
  2. **`aed6df48` (`U-313` — làm ĐẦU TIÊN theo `LEAD-9` & `QUEUE.md`):** cherry-pick `c570a09b` từ nhánh `wt-text` (loại `notes-claude.md`), giữ trọn `Resources/Shaders/CartoonOutline.shader` (+ `.meta`), `UIKit.cs` (`CartoonOutlineMat` + `CartoonOutline.BuildSmooth` 1 ô viền MAX độ phủ + 1 ô mặt mỗi chữ, giữ bản fallback `BuildStacked` có `ultraSmooth`/`midDirs`/`shArc` của `U-304(4)` và thêm `additionalShaderChannels |= TexCoord1 | TexCoord2` trên cả nested Canvas `backGiftBg`), kèm ảnh đối chiếu `mac-shots/u313/web-compare.png`. Đã kiểm cân ngoặc `(0, 0, 0)` cho `UIKit.cs` và `CartoonOutline.shader`.
  3. **`8f0ecf79` (`U-314(2b)` — `UI/map-coastal-bg.png` `1728×3072`):** chia 8 ô `512×512` chồng lấn `320–344 px` (2 cột × 4 hàng), vẽ lại bản gốc native `1024×1024` từng ô rồi căn chỉnh SAD (cả `8/8` ô đạt **`shift=(0, 0)`**, khớp tuyệt đối tim đường cong với nút màn City Map, `fallbackPx=0`) và ghép mượt raised-cosine `1728×3072` (`1.07× ≥ 1.0` ở `1320×2868`); đã soi 1:1 4 vùng nối (đường cong, cầu đá, bụi hoa, bãi biển): `0` vết nối, `0` bóng đôi, sắc nét toàn diện.
  4. **`455cb70c` (`U-314(3b)` — `UI/la-atlas.png` `2048×1464`):** vẽ lại trọn bộ `21` đạo cụ phố nền trên 6 tấm HD `1024×1024` nền trắng tinh (`0` bóng đất), tách nền BFS + khoét lỗ trong (`mixer`/`bench`/`barrow`/`barricade`/`fence`/`lamp`/`skip`) + khử viền trắng + làm mịn mép SDF (`hardPx = 0 / 24,417`, **`hardRatio = 0.000`** so với gốc `0.290`) và đóng khít vào đúng `21` ô UV `2×` của `CityBackdrop.Atlas` (`0` đổi code UV); đã soi tổng thể trên nền cỏ xanh `#68B848` xác nhận `0` viền trắng, `0` mất mái trắng `toilet` hay sọc trắng `barricade`/`cone`.
  5. **Kiểm toán toàn bộ 277 PNG (`Assets/Resources/{UI,Home,Cards}/`):** tổng dung lượng ASTC ước tính sau toàn bộ `U-314` (`4×4` toàn bộ UI/nền/`la-*`, `6×6` chỉ `tx-*`, có mip cho icon thu nhỏ) = **`54.20 MB`** (**`+20.12 MB ≤ 25 MB`** so với mốc `34.08 MB`); **`0/277`** ảnh có `hard > 0.50` (chỉ còn 1 ảnh cũ `ui-ic-no-ads.png` `0.34`, dưới ngưỡng `0.50`). `m6gate.py` **`0` chặn**; `96/96` file đổi kể từ `cg-good-20270101-120853-61157-10522` thuộc `100 %` vùng art/nhìn/mac-shots/notes-gemini.
- **Bước 2 — Test Vòng 2 Trạm 1 (`TEST-LOOP.md` — L1–L5 & bộ ảnh `uxtour` mới nhất từ `3aabd04c`, vai "người chưa chơi bao giờ", theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Vòng 2 Trạm 1 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 2 phát hiện `F049..F050` vào `findings.csv` (`F049` sev 2: nhịp `10-win-a.jpg` nút `▶ +120` hiện trước khi rương `4/5→5/5` bật mở; `F050` sev 3 `dup_of=F041`: ghi nhận `66da77a8` đã gỡ `2c84af7d` làm `offerPager` hết bị `Hold to See` che).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (kiểm `U-313` trước, rồi `U-314`, nhớ lưu ảnh gốc PNG `1320×2868` vào `unity/.loop/run/crisp/<sha>/` theo `DO-NET.md`!):**
  1. `refresh_unity` (force) → kiểm `0` lỗi compile C#, kiểm shader `CityBlast/CartoonOutline` biên dịch sạch Metal + GLES3 (`0` log `U-313: … missing`), chạy `CityBlast/Reimport All Assets` & `CityBlast/Audit Mobile Texture Compression (U-90)` xác nhận ASTC `4×4`/`6×6`, `uiMip > 0`, tăng dung lượng `≤ 25 MB`.
  2. **Kiểm `U-313`:** chụp gốc PNG `1320×2868` + `1080×1920` (lưu gốc vào `unity/.loop/run/crisp/<sha>/`, cắt 1:1 & 3× cho `Play`, `+20`, `Cleared!`, `85%`, chữ 16 pt): kiểm `Mask` stencil, `RectMask2D` cuộn Shop/Daily, fade `CanvasGroup` (toast/banner/đóng thẻ), `ol.enabled` ở nhãn `×n` (`Hud.cs:~1310`), `CelebrateTxt` bóng `amb`, Play lần 2 không reload domain, đo Frame Debugger/Stats (SetPass không tăng > 10, Tris giảm mạnh, FPS Quality 2 Home & Win — nếu viền dày nặng thì giảm mẫu trong `CartoonOutline.shader`).
  3. **Kiểm `U-314`:** chạy `run/product-loop/resaudit.cs` qua `execute_code` ở `1320×2868` Quality 2 → xác nhận **`0` ảnh dưới `1.0`**, kiểm Home (`e1-plate`), Map (`map-coastal-bg` nút màn đúng tim đường), phố nền (`la-skyline`, `la-atlas` `21` đạo cụ đúng UV & `0` viền trắng), 9 icon `512×512`, `logo-city-blast`, 55 sprite UI chrome; lưu gốc `1320×2868` vào `run/crisp/<sha>/`, chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`. Nhờ Claude chép `run/product-loop/resaudit.cs` → `unity/tools/bench/resaudit.cs` và `run/product-loop/tnt-clean.png` → `Assets/Resources/Charges/tnt.png` trong mục "Nhờ claude" của handoff.

---

# notes-gemini — PREP 2027-01-01 12:09–12:34 (`wt-gemini`, 5 commit code/art tách rời cho **`U-314` Độ nét toàn game (`DO-NET.md`)** + hoàn tất **Trạm 9 Planning** (`proposals-20270101-1230.md`); `100 %` vùng art `relay.sh`, `0` `.meta` mới, `0` Unity MCP, `0` sửa `/Users/khaile/cb-unity` ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn `U-314` trong `.wt/gemini` (mỗi nhóm 1 commit tách rời theo yêu cầu `U-314`):**
  1. **`6543c269` (`U-314(5)` — `CityBlastAssetPipeline.cs`):** chuyển toàn bộ UI, nền toàn màn (`Home/`, `UI/`, `Cards/`) và `la-skyline`/`la-atlas`/`la-sand` sang **ASTC 4×4** (chỉ `tx-*` giữ **ASTC 6×6**); bật **mipmap + Trilinear** (`ignoreMipmapLimit = true`) cho các sprite UI không 9-slice hiển thị dưới nửa cỡ gốc (`ic-*`, `ui-ic-*`, `card-*`, `Cards/art-*`, `offer-*`, `chest-steel-*`, `ui-node-*`, `ui-k-boost/bonus/hex/badge-*`, `ui-k2-fw-*`, `hm-avatar-v3`, `*-rays`/`*-glow`), giữ mip tắt trên khung 9-slice, mask, pattern lặp & nền 1:1; cập nhật `AuditMobileTextureSettings()` đếm `uiMip` & kiểm chuẩn `ASTC 4×4 / 6×6`.
     - Đã soạn sẵn **`resaudit.cs`** (`U-314(1)`, quét mọi `UnityEngine.UI.Image` trên 25 màn ở `1320×2868` Quality 2, xuất `resaudit.csv` + `resaudit.md`) tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/resaudit.cs` (không commit vào `unity/tools/bench/resaudit.cs` vì `unity/tools/*` nằm ngoài vùng ghi Gemini trong `relay.sh` — nhờ Claude/Lead chép sang `unity/tools/bench/resaudit.cs` nếu cần).
  2. **`33c856da` (`U-314(4a)` — `V3ChromeGenerator.cs` + 55 sprite UI chrome + 9 icon vector trắng `192×192`):** đổi `SmoothAlpha` sang Hermite `SmoothStep(1.45, -1.45, d)` & chuyển `MakeWhiteHomeIcon`/`MakeChevronIcon`/`MakeVideoPlayIcon`/`MakeXIcon` sang SDF mịn `192×192`; render lại bằng CoreGraphics 9 icon trắng (`ui-ic-white-home` `96→192` `hard 1.00→0.01`, `ui-ic-white-plus` `0.56→0.00`, `back/chevron/gear/play/x/reset/pause` `hard ≤ 0.03`) và làm mịn mép alpha theo SDF (`≥ 1.7 px`, giữ 100 % kích thước, 9-slice & màu nội thất) trên toàn bộ 55 sprite khung/nút có mép cứng (`ui-k-tab-active`, `ui-k2-shop-bar-*` `0.84→0.00`, `ui-k2-piggy-fill` `0.75→0.00`, `ui-panel-lose-b` `0.81→0.00`, `ui-btn-teal-rect` `0.82→0.00`, `ui-pre-tray-*`, `ui-k-offer-bar`, `ui-k-cta-head`, `ui-k-card-*`, `ui-k-boost-*`…).
  3. **`44312726` (`U-314(4b)` — 9 icon minh hoạ HD `512×512` + `logo-city-blast` `1152×695` + làm mịn mép coin packs & offer heroes):** vẽ lại bản gốc `1024×1024` và tách nền sạch (unmix trắng + SDF `hard=0.00`, `0` viền trắng) xuống **`512×512`** (`≥ 384 px`) cho `ic-home-v3`, `ic-ball`, `ic-sky`, `ic-coin`, `ic-coin-gold`, `ic-coin-stack`, `ic-piggy`, `hm-avatar-v3`, `card-barrels`, `Cards/art-wreck`, `Cards/art-sky` và **`1152×695`** cho `logo-city-blast`; làm mịn mép `ic-coins-pack-1..7`, `offer-builder-hero`, `offer-master-hero`. **Kiểm toán toàn bộ `Assets/Resources/UI/` & `Cards/`: `0` ảnh còn `hard > 0.30`!**
     - Đã chuẩn bị sẵn bản `Charges/tnt.png` cắt mép mịn (`441×678`, `hard 0.55→0.00`) tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/tnt-clean.png` (không commit vào `Assets/Resources/Charges/tnt.png` vì thư mục `Charges/` nằm ngoài vùng ghi Gemini trong `relay.sh` — nhờ Claude/Lead thay vào).
  4. **`32fca1d6` (`U-314(3a)` — `UI/la-skyline.png` `3072×896`):** chia 3 dải chồng lấn, vẽ lại bản gốc HD `1152×864` mỗi dải rồi ghép mượt `3072×896` (gấp 2 mỗi chiều, `0` vết nối, tách mây/trời sạch).
  5. **`d280ac1b` (`U-314(2a)` — `Home/e1-plate-864x1536.png` `1728×3072`):** chia 7 mảnh bố cục trung tâm nguyên khối (`t3-midC` giữ trọn toà gạch + giàn giáo + cần cẩu không vết cắt), căn chỉnh SAD từng mảnh theo ảnh gốc `2×` rồi ghép mượt `1728×3072` (`1.07× ≥ 1.0` ở `1320×2868`); đã soi zoom 1:1 vùng cần cẩu & taxi `0` bóng đôi, `0` vết nối, sắc nét toàn diện.
  - **Kiểm offline:** `CityBlastAssetPipeline.cs` & `V3ChromeGenerator.cs` cân ngoặc `(0, 0, 0)`; `m6gate.py` `0` chặn; ước tính tổng bộ nhớ ASTC hiện tại `47.80 MB` (`+13.72 MB` so với gốc `~34.08 MB`, dư `~11 MB` trong hạn `≤ 25 MB` cho 2 ảnh còn lại).
  - **Phần còn lại của `U-314` cho phiên PREP kế tiếp:** (1) `U-314(2b)` `UI/map-coastal-bg.png` `1728×3072` (dùng đúng quy trình 7 mảnh căn chỉnh SAD để tim đường cong giữ chính xác từng pixel khớp nút màn); (2) `U-314(3b)` `UI/la-atlas.png` `2048×1464` (vẽ lại 21 đạo cụ rời theo nhóm 4 món/tấm `1024×1024` rồi đóng đúng UV `CityBackdrop.Atlas`).
- **Bước 2 — Hoàn tất Trạm 9 (`TEST-LOOP.md` — Planning, vai "trưởng sản phẩm", khép trọn vòng 1 `9/9` trạm):**
  - Đã tổng hợp 8 trạm (`F001–F048`) thành **5 đề xuất sản phẩm** tại `/Users/khaile/cb-unity/unity/.loop/run/product-loop/proposals-20270101-1230.md` (xếp theo giữ người chơi & doanh thu, mỗi mục đúng 4 dòng, không lặp mục đã đóng/bỏ) và ghi dòng Trạm 9 vào `sessions.csv`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp cho `U-314`:**
  1. `refresh_unity` (force) → chạy `CityBlast/Reimport All Assets` & `CityBlast/Audit Mobile Texture Compression (U-90)` (kiểm `ASTC 4×4` toàn bộ UI/nền/`la-*`, chỉ `tx-*` `6×6`, `uiMip > 0`, tăng dung lượng `≤ 25 MB`, `0` lỗi Console).
  2. Chạy `run/product-loop/resaudit.cs` qua `execute_code` ở `1320×2868` Quality 2 → xác nhận `0` ảnh dưới `1.0` (sau khi hoàn tất `map-coastal-bg` & `la-atlas` ở PREP kế), chụp 1:1 & 3× trước/sau từng nhóm, kiểm SetPass không tăng, chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`.

---

# notes-gemini — PREP 2027-01-01 10:44–10:56 (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 2 commit code độc lập chốt **`U-304` (`ecd3cfe3`)** và phần cuối **`U-302` + `LEAD-2` + `F019` (`c14368fd`)** + hoàn tất đối soát **Trạm 8 (`10/10` màn UI)**; `100 %` vùng art/camera/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn trong `.wt/gemini` (mỗi việc 1 commit tách rời theo luật ca 3 tiếng):**
  1. **`ecd3cfe3` (`U-304` — 3 lỗi ảnh 107-r2: L45 vỡ đổi màu, nóc sau thanh `%`, tay dạy booster che số, `CityBackdrop.cs` + `CameraRig.cs` + `Hud.cs` + `Overlays.cs`):**
     - **L45 vỡ đổi màu (`R1.jpg`, `F046`):** sửa `L45_G` `Style 7` `winCol #88B8B5 → #526E6F` (bù cộng sáng `+0.05/0.11/0.11` + ánh nắng để mảnh kính khớp `WindowGlass` thay vì xanh bạc hà chói), `ledgeCol #C0CAD2`, `accentCol #6C7E84`, đổi vật liệu vỡ nền `g7uPtCore` sang `#6A8283`, và trong `ResolveVisibleShellMaterials` giữ nguyên vật liệu kính xám-ngọc này cho `L45_G` thay vì để các nẹp/sàn tối ghi đè ra mảnh nâu sẫm.
     - **Nóc sau thanh `%` (`S2.jpg`, `F047`):** bổ sung kẹp `topInsetPx` cho `maxSy` trong `CameraRig.Fit` (`Mathf.Min((0.88f - 0.5f) * VH, (VH - topInsetPx - 8f * sc) - VH * 0.5f) - playMid`, đối xứng với `minSy`) và nâng `Hud.TopInsetCss` lên `Mathf.Max(102f, 98f * hudK) + colTop` để nóc mọi toà cao (kể cả L45 ở `1080×1920`) luôn hở `≥ 8 pt` dưới đáy thanh `%`.
     - **Tay dạy booster L9/L19/L31 che huy hiệu số (`L19a.jpg`/`L31a.jpg`, `F048`/`F018`):** trong `Overlays.Tutor.Update`, trên spotlight booster (`isBoostSpot`) đảo tay lên PHÍA TRÊN nút booster chỉ xuống ở mép trên-trong (`p + (±8*ks, +28*ks)`, `scale = (±k, -k, 1)`), `0 px` đè huy hiệu đỏ số lượng, dock TNT hay nút booster bên dưới.
  2. **`c14368fd` (`U-302` + `LEAD-2` + `F019` — `NewCard`, `UnlockCard`, `Play HUD` `coinPill`/`85%`, `Overlays.cs` + `Hud.cs`, bảng đo `run/product-loop/layout-unlock.md`):**
     - Sửa 2 nút cuối cùng trong toàn codebase còn đệm ngược (`bot < top`): `NewCard` `"Got It"` & `UnlockCard` `"Claim ×2"` đổi `Stretch(18,12,18,14)` (lệch `-12.3 px @1080`, đệm ngang `5.5 %`) → `Stretch(40*k, 22/20*k, 40*k, 14/13*k)` (**tâm `0.0 px`**, đệm ngang `12.3 % ≥ 12 %`, dọc `≥ 22 %`, `bestFit 22..fs`); thu `UnlockCard` `nameBox 408→388*k` (`fs 58→54*k`) thoáng 2 mép màn trên `"Wrecking Ball"`; nâng `unlockRays 720→756*k` (`-0.5 % ≤ 5 %` so với `DG-2/K2/unlock.html`).
     - **`F019` Play HUD:** mở rộng `coinPill 102→108*k` (vẫn hở `14*k` so với `Hard · Lv.14`) & `coinN Stretch(29*k, 9*k, 13*k, 6*k)` (`minSize=13`) cho số `1/3/5` chữ số (`5`, `1,240`, `5,000`, `99,999`) không chạm viền vàng phải; nới `targetTag` (`"85%"`) sang `offsetMin=(6*k, 11.5*k)`, `offsetMax=(-12.5*k, -9.5*k)` thoáng cả vạch xanh lẫn viền vàng.
  3. **Kiểm offline toàn nhánh `wt-gemini`:** 13/13 file C# & shader đổi so với `cg-good-20270101-060803-6750-8900` đều thuộc 100 % vùng art/camera/nhìn, `0` `.meta` mới, cân ngoặc `(0, 0, 0)`, 100 % lời gọi `Motion.*` khớp chữ ký định nghĩa, `0` nút còn `botPad < topPad`, `m6gate.py` `0` chặn.
- **Bước 2 — Test Trạm 8 (`TEST-LOOP.md` — Đo vị trí so với mẫu, vai "thợ kiểm thiết kế", theo `LEAD-4` không chạy adb):**
  - Hoàn tất bảng đo `run/product-loop/layout-unlock.md` (chốt đủ `10/10` màn UI cho `U-302` + `LEAD-2`), ghi 1 dòng Trạm 8 vào `sessions.csv` và 4 phát hiện `F045..F048` vào `findings.csv` (cả 4 đã sửa sẵn trong `wt-gemini`). Phiên PREP kế tiếp sẽ sang **Trạm 9 (Planning — viết `proposals-<ngày giờ>.md`)**.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode theo thứ tự ưu tiên: **`U-308`** → **`U-309`** → **`U-304`** (L45 đập Ball kiểm mảnh kính không xanh bạc hà / không nâu sẫm, L45 `1080×1920` nóc cách thanh `%` `≥ 8 pt`, L9/L19/L31 tay dạy booster không che huy hiệu số) → **`U-305` Đợt 1–3** → **`U-297` + `U-298` + `U-299` + `U-306`** → **`U-237` L47** → trọn bộ **`U-302` + `LEAD-2` (`10/10` màn gồm `NewCard`/`UnlockCard`/`AreaComplete` & Play HUD `5,000`/`99,999`/`85%`)**, chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`.

---

# notes-gemini — PREP 2027-01-01 10:29–10:42 (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 3 commit code độc lập hoàn tất trọn bộ **`U-305` (`MOTION.md` Đợt 2 + Đợt 3)** và vá lỗi compile `Lose` + `F041`: **`0a1ab4fa` `[U-305]` Đợt 2**, **`18d2bcb3` `[U-305]` Đợt 3**, **`df8d4834` `[U-302]` vá `Overlays.Lose` `tiles` + `F041`**; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn trong `.wt/gemini` (mỗi đợt 1 commit tách rời theo `MOTION.md` & luật ca 3 tiếng):**
  1. **`0a1ab4fa` (`U-305` Đợt 2 — Chuyển cảnh, Home, Tab & Map, `UIKit.cs` + `Screens.cs` + `Overlays.cs`):**
     - **Home:** thêm `UIHomeAmbient` trên `plate` (3 đám mây trôi dịu phía sau logo, cờ nóc đung đưa nhẹ, 5 ánh cửa sổ lấp lánh lệch pha; `0` cấp phát mới mỗi khung hình, tắt sạch khi `Save.D.rm` / `OnApplicationPause`); siết `Motion.BreatheAmp = 0.030f` (`1.00–1.03` mỗi `1.60 s`) và dịu `logoFloat` để nút `Level N` luôn là điểm nổi bật nhất; gắn `UIGiftWiggle` lên icon `Daily` (lắc nhẹ `0.38 s` mỗi `4.0 s` lệch pha `1.8 s` khi `CanClaim`).
     - **Đổi tab (`Shop / Home / Map`):** thêm `Motion.TabEnter` trượt nội dung `28 pt` + fade `0.80→1.0` trong `0.18 s OutCubic` & nảy icon tab đang chọn `1.0→1.16→1.0` trong `0.18 s OutBack` (`0 px` lệch bố cục khi kết thúc).
     - **Mở/đóng thẻ modal:** chuẩn hoá `Motion.ModalOpen` (`0.22 s OutBack`) và `Motion.ModalClose` (`0.14 s InQuad` thu `1.0→0.90` + fade, **đổi tên `_closing_*`, gọi `PopupCleanupGuard.RestoreNow()` và tắt raycast NGAY LẬP TỨC** nên không cản chạm & không làm nhiễu `iap.cs`/`u261.cs`) trên `OfferModal`, `ChestModal`, `DailyGift`, `Settings`, `Pause`, `GetMore`, `StreakWarn`, `CoinShortage`, `PreLevel`; bổ sung `Motion.FlashTransition()` (`0.26 s < 0.5 s`) khi vào màn từ `City Map`.
     - **City Map:** thêm `UIMapNodePulse` (`1.40 s`) trên nút màn hiện tại + quầng/sparkle; khi vừa thắng mở lại Map, chạy vệt sáng vàng dọc đường nối từ màn trước tới màn mới (`0.42 s OutCubic`, ≤ 5 hạt) rồi nảy nhẹ nút màn mới.
  2. **`18d2bcb3` (`U-305` Đợt 3 — Trong màn, thẻ thua & phần thưởng bay về chỗ, `UIKit.cs` + `Fx.cs` + `Hud.cs` + `Overlays.cs` + `Screens.cs`):**
     - **Đặt TNT & `BLAST!`:** gắn `TntDropBounce` tự tắt (`0.14 s` rơi + squash/stretch `OutBack`, RM-safe) lên `TNT/art` trong `Fx.SyncTntXrayGhosts()` (không đụng `Game.cs`); siết nhịp đập số TNT `0.14 s` giữ `≤ 1.12×` thoáng `BLAST!`; thêm `BlastPressRelay` (`0.09 s` lún `0.91×` / `0.14 s` bật lại) kết hợp mượt với nhịp thở sáng khi `BLAST!` sẵn sàng.
     - **Suýt thắng & thẻ thua đồng cảm:** thêm rung nhẹ `0.22 s` trên thanh `%` HUD khi đợt nổ dừng sát vạch `72–84 %` (+ nảy nhẹ vạch `85%`) và trên thanh `%` `Not Quite!` khi `70–84 %`; chuyển thẻ `Lose`/`Oops!` sang `Motion.ModalOpen(..., empathetic: true)` (`0.22 s OutCubic` êm hơn, `0` pháo).
     - **Mua xong & Quà ngày:** thêm `Motion.FlyRewards` (`0.38 s OutCubic`, ≤ 8 icon bay + nảy ví/đếm nhảy có cờ `Motion.CoinRollActive` chặn `LateUpdate` ghi đè) cho mua gói xu/booster IAP trong Shop, mua booster bằng xu trong Shop, và bay thêm icon booster Day 3/Day 7 ở `DailyGiftCeremonyRoutine`; gắn đủ `UIPressSpring` cho mọi nút tạo thủ công còn sót (`Home` top bar, `Map` back, `CloseX` các modal).
     - Cập nhật trạng thái Đợt 1/2/3 trong `run/product-loop/motion-plan.md`.
  3. **`df8d4834` (`U-302` vá lỗi compile `Overlays.Lose` + `F041`, `Overlays.cs`):**
     - Phát hiện và vá sớm lỗi compile `tiles.Count` lạc vào `Overlays.Lose` từ commit `37b81138` (khôi phục `vlg.padding = 20*k` trong `Lose`, giữ nguyên `26/22*k` trong `PreLevel`); đã rà lại toàn bộ 22 commit trong `wt-gemini` xác nhận `0` lỗi nhân bản tương tự.
     - Nới `gapBot 10→14*k` (`≥ 12 pt`) tách thanh phân trang `offerPager` khỏi `"Hold to See"` (`F041`) và gắn `UIPressSpring` cho `closeBtn` ở `GetMore`/`CoinShortage`.
  4. **Kiểm offline:** toàn bộ 5 file (`UIKit.cs`, `Fx.cs`, `Hud.cs`, `Overlays.cs`, `Screens.cs`) cân ngoặc `(0, 0, 0)`, `m6gate.py` `0` chặn.
- **Bước 2 — Test Trạm 7 (`TEST-LOOP.md` — Thẻ thắng, thua, OOPS, chơi tiếp, chuỗi thắng, vai "người vừa thua sát", theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Trạm 7 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 5 phát hiện `F040..F044` vào `findings.csv` (nổi bật: **`F040` sev 4** `Lose Your Streak?` khi đủ `≥ 900` xu không có nút quay về `Continue?` để bấm `Free +3 TNT` / `Hold to See` và mời đổi `900` xu giữ `+60` xu; `F041` `Continue?` thua sát ẩn câu còn đứng & `offerPager` sát `Hold to See` — đã nới khoảng cách ở `df8d4834`; `F042` `Oops!` không nhắc ngưỡng `5%` & dùng `X` đỏ thoát về Home; `F043` thanh `unlockProg` `5/5` trên `Cleared!` thiếu nhãn chữ; `F044` xác nhận lại `F029` `c456.jpg` mở rương `5/5`).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode theo thứ tự ưu tiên: **`U-308`** → **`U-309`** → **`U-305` Đợt 1 + Đợt 2 + Đợt 3** (dải 12 khung `0.2 s` cho ăn mừng + kiểm Home ambient/Daily wiggle/Tab slide/Modal open-close/Map path/TNT drop/BLAST press/Near-win shake/Shop reward fly & Reduce Motion cả 2 chế độ) → **`U-297` + `U-298` + `U-299` + `U-306`** → **`U-237` L47** → trọn bộ **`U-302` + `LEAD-2`**, chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`.

---

# notes-gemini — PREP 2027-01-01 10:1x–10:2x (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 5 commit code độc lập hoàn tất nốt **`U-302` + `LEAD-2` + `U-306` (`F001/F003/F004/F006`) + `U-298`**: **`602eb21d` City Map (`F006`)**, **`d1ccc210` Daily Gift (`Claim` LEAD-2)**, **`8532911c` Pause K1/K2 (`F001`) & Settings (`LEAD-2`)**, **`a2a21e3b` Play tutorial (`F003/F004`)**, **`58d9b084` `U-298` màu L45/L46 & Keep X-ray**; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn trong `.wt/gemini` (mỗi màn/việc 1 commit riêng theo luật ca 3 tiếng):**
  1. **`602eb21d` (`U-302` City Map + `LEAD-2` + `F006`, `Screens.cs`, bảng đo `run/product-loop/layout-map.md`):**
     - Nâng nút `▶ Level N` lên `260×78`, `Stretch(32,18,32,14)` (`12.3 %` ngang, `≥ 18 %` dọc, `playT` `28 pt` bestFit `16..28`), `ctaY = (activeTopScreen - botSafe) + 16*mapKs` hở tab Map `≥ 16 pt`, `nodesLayer` `218 / 104`; dời `^` (`nextCh`) xuống `y=-118` hở `34 pt ≥ 16 pt` dưới đáy `<` (`cx=38`), đồng bộ `prevCh`; nới `BuildCleanCoinPill` (`110→116` / `126→130`, `Stretch(36,3,14/36,3)`).
  2. **`d1ccc210` (`U-302` Daily Gift + `LEAD-2`, `Screens.cs`, bảng đo `run/product-loop/layout-daily.md`):**
     - Sửa đệm ngược nút `Claim` / `Come Back Tomorrow` (`Stretch(18,12,18,14)*k` làm chữ tụt ~6 px → `Stretch(40,22,40,14)*k`, `cbFs 43→40*k` / `26→24*k`, đệm ngang `12.3 % ≥ 12 %`, dọc `≥ 18 %`, tâm chữ chuẩn `≤ 1 px`).
  3. **`8532911c` (`U-302` Settings & Pause + `LEAD-2` + `F001`, `Overlays.cs` + `Screens.cs`, bảng đo `run/product-loop/layout-settings-pause.md`):**
     - **`F001` (sev 4):** Nâng trọn `Overlays.Pause` từ khung trắng ruy-băng cam cũ sang bộ khung K1/K2 đồng nhất với `Settings` (`ui-k-card-blue` + sọc chéo + `ui-k-header-blue` `412*k` + `CloseX` `88*k @(14,55)` + ô kem `BuildK0Well` giữ nguyên 4 dòng `ToggleRowLayout` + `Restart`/`Home` xanh dương K1 `Stretch(22,16,22,10)*k` + `Resume` xanh lá K1 `332×92*k` `Stretch(42,22,42,14)*k`, giữ nguyên tên object & callback).
     - **`Settings` & `ConfirmRestart` (`Screens.cs`):** đồng bộ `header 424→412*k`, `CloseX 64→88*k @(14,55)`, `Done` `Stretch(42,22,42,14)*k`, `Restore Purchases` `58*k` `Stretch(36,14,36,9)*k`, `Privacy Policy`/`Support` `160×54*k` `Stretch(20,13,20,8)*k`, `ConfirmRestart` `header 412*k` & `Stretch(22,17,22,11)*k`.
  4. **`a2a21e3b` (`U-306` Play tutorial `F003` + `F004`, `UIKit.cs` + `Hud.cs` + `Overlays.cs`):**
     - **`F003`:** Trên bước `"Tap BLAST!"` (`Tutor.Update`), bọc vòng vàng ôm viền ngoài viên thuốc BLAST (`188×88*ks`) và dịch đầu ngón tay lên mép trên-phải `p + (62*ks, 26*ks)` (`scale = (-k,-k,1)`), `0 px` đè chữ `"BLAST!"`.
     - **`F004`:** Thêm `UI.ToastActive` (`UIKit.cs`) và ẩn `Hud.placeHintR` (`"Tap to place TNT"`) khi đang hiện top toast (`Hud.RefreshPlaceHint`); tăng lề ngang hộp `"Double-tap the TNT!"` từ `8→14 pt` (`≥ 12 pt`).
  5. **`58d9b084` (`U-298` — Màu gây hiểu nhầm: L45, L46, Keep X-ray L35+, `CityBackdrop.cs` + `KeepXrayOutline.shader`):**
     - **`U-298(1)` L45 Glass Keep:** thay vỏ kính đế `g7uGcov`/`g7uGcovR` xanh ngọc rực `#8AD6F2` bằng kính bạc-ngọc dịu giảm bão hoà `> 1/2` (`#B4C6C5` `tx-glass`, mảnh vỡ tự kế thừa qua `blockMatByData`); nâng sáng thân tháp `g7uPtCore` thêm `~15 %` (`#6EA8A4 → #88B8B5`, crown `#ACD2CF`, khung `#E4EBF0`, `L45_G` đồng bộ).
     - **`U-298(2)` L46 Night Market:** làm sáng đai gỗ `+28 %` (`#6E4932/#5B3B27 → #A68262/#9A7658`, `a1mdB → #AD8968..#B89770`) và thu mỏng 1/2 chiều cao hiển thị của đai cột `bk` (`y *= 0.5f`) & đai tầng `a1mdB` (`y *= 0.55f`, `0` đổi collider); nâng tỷ lệ tường kem lên `5/7` gian (`> 70 % ≥ 50 %`: `C0/B2/L2 #F3EADC`, `B3/L3 #EFE3C8`); giảm bão hoà gạch đỏ `B1/L1` (`#B5614A → #B88474`) & dịu màu mái hiên để 26 bó TNT đỏ nổi rõ; đồng bộ `blockFragSpec`.
     - **`U-298(3)` L35+ Keep X-ray (`CityBackdrop.BuildKeepXrayVisuals` + `KeepXrayOutline.shader`):** gom `ks` theo từng nhà bảo vệ (`kg`) thành 1 khối OBB thân liền (+ 1 khối mái nối chồng `-0.25 m` nếu cao hơn) thay vì vẽ từng mảnh tường/ô kính rời rạc; `_FillColor` bóng xanh nhạt đồng đều **`27 %`** (`25–30 %`), bỏ vạch ngang `baseEdge`, `_OutlineWidth 0.0038→0.0017` (`clamp 0.045..0.17` ≈ **`2 pt`** viền ngoài, `0` cạnh bên trong).
  6. **Kiểm offline:** toàn bộ 6 file (`Screens.cs`, `Overlays.cs`, `Hud.cs`, `UIKit.cs`, `CityBackdrop.cs`, `KeepXrayOutline.shader`) cân ngoặc `(0, 0, 0)`, đủ `System.Action`; `m6gate.py` `0` chặn.
- **Bước 2 — Test Trạm 6 (`TEST-LOOP.md` — Home, Map, quà ngày, cài đặt, vai "người quay lại sau 3 ngày", theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Trạm 6 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 4 phát hiện `F036..F039` vào `findings.csv` (`F036` Auto-offer Starter Pack bật trước Daily Gift khi quay lại; `F037` City Map vẫn dùng ruy-băng cam & ví/nút phẳng cũ + thiếu nhãn Area; `F038` nút `<` trùng tab Home & nút `^` thiếu nhãn chương, `dup_of=F006`; `F039` Daily Gift chưa ghi rõ luật giữ chuỗi khi nghỉ vài ngày).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode theo thứ tự ưu tiên: **`U-308`** → **`U-309`** → **`U-305` Đợt 1** → **`U-297` + `U-298`** (L45 đế kính bạc-ngọc & thân sáng, L46 đai gỗ sáng mỏng + tường kem + 26 TNT, L35/L30/L15 Keep X-ray 27 % bóng + 2 pt viền ngoài `0` cạnh trong) → **`U-299` + `U-306` (`F001/F003/F004/F006`)** → **`U-237` L47** → trọn bộ **`U-302` + `LEAD-2`** (đủ cả 10 màn: Play HUD, PreLevel, Cleared/Chest, OOPS, Home, Shop, Continue/NotQuite/StreakWarn, GetMore/CoinShortage/OfferModal, City Map, Daily Gift, Settings & Pause), chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`.

---

# notes-gemini — PREP 2027-01-01 10:1x (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 4 commit code độc lập theo `U-302` + `LEAD-2`: **`d5ebbc63` Home**, **`ba6f9ad2` Shop**, **`f9ee46d7` Continue/NotQuite/StreakWarn (+F014/F016)**, **`ef6cde39` GetMore/CoinShortage/OfferModal (+F031)**; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn trong `.wt/gemini` (mỗi màn 1 commit riêng theo luật ca 3 tiếng & `LEAD-7`):**
  1. **`d5ebbc63` (`U-302` Home + `LEAD-2`, `Screens.cs`, bảng đo `run/product-loop/layout-home.md`):**
     - Sửa tâm dọc vòm `Hard!/Boss!` (`playTabTxt` `Stretch(8,28,8,6) → (14,34,14,7)`: từ lệch `-2.75 pt` → `0.25 pt = 0.6 px @1080 ≤ 2 px`); `Level N` (`lvlFs 52→48*ks`, thường `Stretch(38,24,38,16)` đệm ngang `≥ 12 %`, dọc `≥ 24 %`; Hard/Boss `Stretch(28,24,72,16)` thoáng thẻ `+50/+100`); mở rộng `HomeCoinPill` `132→136*ks` & `Stretch(42,15,14,9)` cho ví 1/3/5 chữ số không chạm viền phải; nâng `homeChestPillImg`/`ocTimerPill` `22→24*ks` & đệm `plate` `10→12*ks`.
  2. **`ba6f9ad2` (`U-302` Shop + `LEAD-2`, `Overlays.cs` + `Screens.cs`, bảng đo `run/product-loop/layout-shop.md`):**
     - Sửa `BuildK2PriceBtn` `sidePad = max(14*k, w*0.135)`, `botPad = max(14*k, h*0.24)`, `topPad = max(8*k, h*0.14)` (`≥ 12 %` ngang, `≥ 18 %` dọc, tâm `≤ 0.4 px`, VND dài gọn); nâng nút giá Shop khớp `K2/shop.png` (`130×64*k` / Coin Pack 2 cột `148×58*k`, `barH 68*k`), `offersPill` `256×66→262×72*k` (`vis 248×55.5`, khớp `0.0 % / -0.9 %`), `Piggy` track `28→30*k` + dịu vạch trắng `minTick 0.92→0.55`, `Restore Purchases` `280×58*k` + `padBot 52→74*k` không bị pod tab `Shop` che chân trang, `ShopCoinButton` `btnH 64/56*k` đệm `14*k`.
  3. **`f9ee46d7` (`U-302` Continue / Not Quite! / Lose Your Streak? + `LEAD-2` + `F014` + `F016`, `Overlays.cs`, bảng đo `run/product-loop/layout-lose.md`):**
     - Nâng nút `rvFirst` `"Play On 900"` `74→82*k` & nhấc `"Need N more"` `y=8→14*k` (hết đè viền vàng đáy trên `15-continue-pack.jpg`); `Play On` xanh lá `Stretch(38, 22/36, 38, 14/10)` & nhấc `needTxt 13→18*k`; `Free +3 TNT` `rvBtnH 68→74*k` `Stretch(36, 17/22, 36, 10/14)`; `Rescue` `$3.99/$5.99` `Stretch(22,16,22,10)`; `StreakWarn` `header 412*k`, `Give Up Streak` `78*k` `Stretch(38,18,38,12)`.
     - **`F014`:** đổi `tntArtRef` luôn dùng `"ic-tnt3"` cho cả `+1 TNT`. **`F016`:** bọc `fillMask` (`RectMask2D`) trên thanh % `Not Quite!` để mức `< 15 %` không vỡ chấm tròn tách rời, và tăng đệm đáy ô kem `Continue?` (`wVlg.padding.bottom = 8*k`, `step1StandGo +34*k`).
  4. **`ef6cde39` (`U-302` Modals `GetMore`/`CoinShortage`/`ShowOfferModal` + `LEAD-2` + `F031`, `Overlays.cs` + `Screens.cs`):**
     - Gọi `Screens.I.HideBackdropHudForModal` trong `GetMore` & `CoinShortage` (sửa dứt điểm lỗi hiện 2 ví xu cùng lúc `F031`); đồng bộ `CloseX` `88*k @(14,55)` & `header 412*k` + đệm nút `≥ 12 %` ngang / `≥ 18 %` dọc; dịu vạch `minTick 0.55` trên modal heo đất.
  5. **Kiểm offline:** `Screens.cs` & `Overlays.cs` cân ngoặc `(0, 0, 0)`; `m6gate.py` **`0` chặn**.
- **Bước 2 — Test Trạm 5 (`TEST-LOOP.md` — Shop, gói, ví, thiếu xu, heo đất, vai "người định mua lần đầu", theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Trạm 5 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 5 phát hiện `F031..F035` vào `findings.csv` (`F031` GetMore 2 ví xu đã tự sửa sẵn ở `ef6cde39`; `F032` Piggy Bank thiếu câu giải thích đầy 5.000 vẫn $2.99; `F033` thẻ gói Starter/Mega thiếu tên hoặc mô tả icon booster; `F034` Remove Ads chỉ ghi Forever & Booster Bundle thiếu nhãn tiết kiệm; `F035` GetMore thiếu xu + QC chưa đồng bộ thứ tự nút theo `U-288(2)`).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode theo thứ tự ưu tiên: **`U-308`** → **`U-309`** → **`U-305` Đợt 1** → **`U-297`/`U-299`/`U-237` L47** → trọn loạt **`U-302` + `LEAD-2`** (Play HUD, PreLevel, Cleared/Chest, OOPS, Home, Shop, Continue/NotQuite/StreakWarn, GetMore/CoinShortage/OfferModal, gồm VND dài & ví 1/3/5 chữ số), chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`. Còn lại ở `U-302` cho phiên PREP kế: Map (`F006` nút `<`/`^`), Daily Gift, Settings, Pause (`F001`).

---

# notes-gemini — PREP 2027-01-01 09:5x (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 3 commit mới tách rời đúng thứ tự `LEAD-7`: **`2bbece2a` `[U-308]` nền không mờ (`LEAD-5`)**, **`badf4270` `[U-309]` thanh tab gọn (`LEAD-6`)**, **`e364cab7` `[U-302]` màn 3 `Cleared!` & `Level Chest` + `LEAD-2`**; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn trong `.wt/gemini` (mỗi việc / màn 1 commit riêng theo luật ca 3 tiếng & thứ tự `LEAD-7`):**
  1. **`2bbece2a` (`LEAD-5` / `U-308` — Đổi background lại, không mờ: `HybridCasualToy.shader`, `BackdropPropSprite.shader`, `WindowGlass.shader`, `CitySkyBand.shader`, `CityBackdrop.cs`, `CameraRig.cs`):**
     - Bỏ lớp sương mù và rút màu ngay sau hàng rào trên nhà nền (`Row 1–4`), cây nền, cửa sổ nhà nền, cỏ nền và skyline: `Row 1–2` giữ `100 %` màu thật (`0 %` sương); chỉ dãy cuối (`fenceR + 48..108 m` / `55..115 m`) dịu rất nhẹ `sat ≥ 0.88` (`≥ 85 %`) và `mist ≤ 0.08` (`≤ 10 %`).
     - Làm tươi bảng màu nhà nền `ColWallNear/Far` (kem `#F6EDDC`, hồng nhạt `#F6DCD6`, xanh nhạt `#DCEAF4`, xanh lá nhạt `#E3EEDC`) và `ColRoofNear/Far` (đỏ ngói `#D26248`, xanh dương dịu `#5280A8`, xanh lá `#52946C`) như phố ở Home; toà cần phá (`isHero`) giữ nguyên `100 %` (tách bằng độ tươi, viền nắng & bóng đổ, không dùng sương).
     - Giữ trời xanh trong (`#98D6FF` + `CitySkyBand` `_HazeAmt = 0.08`, skyline `sat 0.90`, `0` tím xám); đẩy `HorizonMeadowRing` `innerR 88→148 m` (ra sau Row 4) và đẩy `CameraRig.UpdateFog` `start = max(220, D + lotRadius + 165)` để Unity linear fog (`App.cs:73`) không phủ mù khu phố nền mà vẫn không đụng `App.cs`.
  2. **`badf4270` (`LEAD-6` / `U-309` — Thanh tab dưới Home, Shop, Map hết dư trống: `Screens.cs`):**
     - Dùng chung `TabBarSafeFitter.ComputeMetrics(botInset, ks, ...)`: hạ `baseBarH 120→112*ks`, `activePodH 158→148*ks`, nhãn chữ tại `12*ks` (`height 28*ks`), icon giữ nguyên tỷ lệ `Simple/preserveAspect` (`icBot 42/36*ks`, không kéo giãn).
     - Trên iPhone có vạch Home (`botInset 20..38 pt` trên iOS/Editor): đặt `targetBoxBot = 20 pt` → đáy chữ thật cách mép dưới màn hình **`20–24 pt`** (thoáng trên vạch Home `8–13 pt`, tiết kiệm `26–34 pt` chiều cao thừa); máy phẳng (`botInset < 1`): **`12–16 pt`**; Android 3 nút điều hướng (`botInset ≥ 36–42 pt`): giữ nguyên toàn phần `contentLift = botInset` trên hàng nút.
     - `TabBarSafeFitter` kéo thẳng `activePod` xuống `-(contentLift + 8f)` (`0 px` hở đáy trên mọi thiết bị/mô phỏng) và gọi `onLayoutUpdated` đồng bộ nút `Level N` của **Home** (`activeTabTopInCol = activeTabTopFromScreen - botSafe`), **Map** (`play` hở `14*ks` trên đỉnh tab + sửa luôn `F006`), và **Shop** (`listHost.offsetMin.y = CurrentBarHeight - 6*ks`).
  3. **`e364cab7` (`U-302` màn 3 + `LEAD-2` — `Cleared!` & `Level Chest` + `BuildK0CoinPill`: `Overlays.cs`, `Screens.cs`, bảng đo `run/product-loop/layout-win.md`):**
     - Sửa lệch cỡ `coinHero` (`186→172*k`, lệch `+1.2 % ≤ 5 %` so với `K2/win.png`) và nâng `stageH` (`236→246*k`) để số `+50` tách sạch khỏi chồng xu.
     - Sửa đệm ngược trên các nút K1 (`Stretch` cũ dưới `<` trên làm chữ tụt xuống `~4 px` dưới bóng đáy): `Next` & `claim2x` (`200×102*k`, `Stretch(24*k, 20*k, 24*k, 14*k)`, `coinIc 31→26*k`, `x2Fs 30→27*k`, giữ icon phim `38*k` = `26.5 pt`), `Tap to Open! (0/3)` (`326×94*k`, `Stretch(38*k, 22*k, 38*k, 16*k)` — sửa `F019`), `Play Level N` (`03-chest`, `Stretch(38*k, 22*k, 38*k, 16*k)`), nâng `cLblRight` / `progTxt` `+2*k` cân giữa thanh rương, nới `BuildK0CoinPill` (`126→134*s` / `158→164*s`) cho ví 1/3/5 chữ số không chạm viền.
  4. **`[U-302]` màn 4 (`OOPS!/Lose` + `F023` + `LEAD-2`, `Overlays.cs`):** đồng bộ `headerBand` `424→412*k` & `loseClose` `78*k @(22,52) → 88*k @(14,55)` (hết lệch phải trên cả Continue/Not Quite/Oops!), căn `Try Again` (`fs 40*k`, `Stretch(42*k, 22*k, 42*k, 14*k)`) và `Use/Get Safety Net` (`netH 74→80*k`, `Stretch(38*k, 16*k, 38*k, 10*k)`, nâng huy hiệu `×1` lên `+3*k` thoáng viền đáy).
  5. **Kiểm offline:** toàn bộ `8` file shader & C# cân ngoặc `0 0 0`; `m6gate.py` **`0` chặn**.
- **Bước 2 — Test Trạm 4 (`TEST-LOOP.md` — `L31–L47`, vai "người giỏi", dùng ảnh `shots-lead/107-r2/` theo `LEAD-4` không chạy adb):**
  - Đã ghi 1 dòng Trạm 4 vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 7 phát hiện `F024..F030` vào `findings.csv` (nổi bật: `F025` 5/11 màn cuối `L37/L40/L42/L44/L47` lặp mô-típ tháp chữ nhật tường kem; `F029` thưởng màn thường `L41–L47` vẫn `+20` xu như L1 & `c456.jpg` mở rương 5/5 hiện `+100` thanh dưới nhưng số lớn vẫn `+20`; `F024` L31 tay dạy Sky Strike đè icon `dup_of=F018`; `F026–F028` xác nhận lỗi đã nằm trong `U-298`).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode theo thứ tự ưu tiên mới nhất: **`U-308`** (chụp L4, L14, L20, L35, L45 ở `1080` & `1320`, đo độ tươi nhà/cây nền `≥ 85 %`, sương dãy cuối `≤ 10 %`, trời xanh trong, toà mục tiêu nổi nhất, FPS giữ vững) → **`U-309`** (chụp Home, Shop, Map ở `1320×2868` có vạch Home & `1080×1920` phẳng, đo đáy chữ `20–24 pt` / `12–16 pt`, `0 px` hở đáy ô tab đang chọn, CTA/listHost dồn khít) → **`U-305` Đợt 1** (dải 12 khung `0.2 s` + Reduce Motion) → **`U-297`/`U-299`/`U-237` L47** → **`U-302` màn 1–3** (kèm kiểm `LEAD-2` & kiểm ca `c456` `chestOpen` của `F029`), chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`.

---

# notes-gemini — PREP 2027-01-01 09:2x (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 1 commit mới độc lập **`88a27c36` `[U-305]` Đợt 1 ăn mừng** theo `LEAD-1` / `MOTION.md`; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — `LEAD-1` / `U-305` (`MOTION.md`) — Đã viết kế hoạch & sửa sẵn trọn Đợt 1 trong `.wt/gemini` (`88a27c36`):**
  1. **`run/product-loop/motion-plan.md`:** bảng quét đủ mọi cảnh game (`Splash`, `Cleared!`, `Level Chest!`, `New Material!`, `New Booster!`, `Area Complete!`, `Home`, `TabBar`, `Modals`, `Transition`, `Map`, `Play TNT/BLAST/%`, `Lose/OOPS`, `Shop/Daily`) kèm cột `cảnh | phần tử | bây giờ | nên chuyển động thế nào | thời lượng, độ nảy | tải (số hạt) | ưu tiên 1–3 | trạng thái`.
  2. **Bảng nhịp dùng chung (`UIKit.cs` → `Motion`):** gom toàn bộ hằng số thời lượng, đường cong (`OutCubic`, `InQuad`, `InOutSine`, `OutBack`, `OutBackLite`) và trần cứng `MaxCelebrationParticles = 96` vào một chỗ.
  3. **Bỏ toàn bộ lớp ảnh ăn mừng đứng yên khi `!Save.D.rm` ở cả 5 chỗ** (`Overlays.cs` `Cleared` — 2 pháo hoa `ui-k2-fw-gold`/`ice` + 34 mảnh `SpawnK2StaticConfetti`; `ChestOpenCeremonyRoutine` 34 mảnh; `NewCard` 34 mảnh; `UnlockCard` 34 mảnh; `Screens.cs` `AreaCompleteThen` 36 mảnh). Khi `Save.D.rm == true` (Reduce Motion bật): giữ nguyên bản đứng yên, tắt quay/lắc/bob/hạt động.
  4. **Hệ hạt ăn mừng dùng lại vật thể qua pool (`WinBackFxRunner`, 5 `Stack<Image>` theo loại sprite, `0` `Instantiate`/`Destroy` mỗi khung hình, trần `≤ 96` hạt, dừng khi ẩn hoặc `OnApplicationPause`):**
     - **Pháo hoa:** tia bay lên `0.35 s` (`FwRocket`) → nổ bung từ `0→1` `0.25 s` dùng lại đúng hình K2 `ui-k2-fw-gold`/`ui-k2-fw-ice` (`FwK2Burst`) + glow + 8 tia + 3 lấp lánh (`14` hạt/chùm) → toả ra, rơi nhẹ, mờ dần `0.80 s`; nổ so le `0.40–0.70 s`, đổi vị trí & màu, luân phiên trái/phải.
     - **Pháo giấy:** phụt từ **2 góc dưới** lúc chữ `Cleared!` đập xuống với lực cản không khí thật (`drag`) lên cao rồi rơi lắc ngang, lật mặt 3D theo từng pha riêng; sau đó rơi nhẹ liên tục giới hạn `< 26` mảnh đồng thời (không dày hơn mẫu K2), dùng bảng màu `K1ConfettiPal`.
     - **Nhịp thắng, Rương, Món mới, Booster, Xong khu:** giữ nguyên tốc độ bấm `Next` (`≤ 1.0 s`) & chạm bỏ qua; thêm chạy mượt thanh rương `chestFrom→chestTo` (`0.26 s`), nảy chồng xu, quầng thở dịu; lễ rương thêm lắc 2 lần (`0.16 s`) → bật nắp → loé vàng (`0.28 s`) → pháo giấy & xu phụt; `NewCard`/`UnlockCard` bật nảy hình riêng (`0.26 s OutBack`) + tia quay chậm; `AreaCompleteThen` thêm pháo giấy/pháo hoa K2 + 3 sao bật nảy nối tiếp.
  5. **Kiểm offline:** `UIKit.cs`, `Overlays.cs`, `Screens.cs` cân ngoặc sạch `0 0 0`, bỏ trường `Confetti` thừa tránh cảnh báo CS0414, `m6gate.py` `0` chặn.
- **Bước 2 — Test Trạm 3 (`TEST-LOOP.md` — L16–30, vai "người chơi bình thường") + kiểm `LEAD-3`:**
  - **Máy ảo `cbtest` (`LEAD-3`):** chạy `adb -s emulator-5556` trong sandbox bị lỗi kết nối daemon máy chủ (`ADB server didn't ACK / could not install *smartsocket* listener: Address already in use / adb: cannot connect to daemon`), không tự đổi quyền theo `prompt-gemini.md` §34; đã chép nguyên dòng lỗi vào `run/product-loop/sessions.csv`.
  - Dùng ảnh bản `107-r2` + `uxtour` (`L17a/L18a/L19a/L20a/L24a/L30a/card20/card30/x204/x206/y266/z266/16-oops`) ghi 1 dòng Trạm 3 vào `sessions.csv` và 6 phát hiện `F018..F023` vào `findings.csv` (nổi bật: `F018` L19 dạy Safety Net tối màn không có chữ giải thích + tay che huy hiệu số; `F019`/`F023` chữ/số sát viền nút theo `LEAD-2`; `F020` đuôi Sky Strike chạm góc khối trước L24; `F022` L26 thua 6 % vẫn mời Play On 900 xu, `dup_of=F013`).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` warning, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode **`U-305` Đợt 1 (`88a27c36`)**: chụp dải 12 khung cách nhau `0.2 s` trên `Cleared!`, `Level Chest!`, `New Material!`, `New Booster!`, `Area Complete!` ở Quality 2 (`1320×2868` & `1080×1920`), xác nhận 100 % mảnh pháo giấy & chùm pháo hoa đổi vị trí/cỡ giữa 2 khung, `≤ 96` hạt, 60 FPS, và thử bật/tắt **Reduce Motion** (`Save.D.rm = true` giữ bản đứng yên, không quay/lắc).
  3. Kiểm Play Mode các commit PREP đã sẵn trong `wt-gemini` (`U-237` L47, `U-297`, `U-299`, `U-302` Play HUD + PreLevel + kiểm `L24` `chip_overlap`), chạy `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`; tiếp tục `U-302` các màn còn lại (kèm tiêu chí `LEAD-2`: tâm chữ ≤ 2 px, đệm ngang ≥ 12 %, dọc ≥ 18 %) và `U-305` Đợt 2–3, mỗi việc/màn 1 commit riêng.

---

# notes-gemini — PREP 2027-01-01 09:0x (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; 3 commit mới tách rời từng việc/màn: **`7b9032c9` `[U-299]`**, **`1479e203` `[U-302]` màn 1 Play HUD**, **`37b81138` `[U-302]` màn 2 PreLevel**; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini` trừ `run/product-loop/` theo `TEST-LOOP.md`):
- **Bước 1 — Sửa sẵn trong `.wt/gemini` (mỗi việc / mỗi màn UI một commit riêng theo luật ca 3 tiếng):**
  1. **`7b9032c9` (`U-299(4)` — sửa dứt điểm lỗi FAIL `802f7c6d` ở `test-20270101-0819.md`, `Overlays.cs`):**
     - Đổi tay dạy `PreLevel` từ `rot=130° / sz=59*k / bob=+4*k` (trước đây cổ tay vọt lên `+89.6*k` đè vào `"Select Boosters"` ở `+76*k`) → **`rot=±98°`, `sz=58*k` (~1.38×), `tipX=teachX ± 20*k`, `tipY=min(slotCenterY + 0.22*boxSz, 70.5*k - 0.90*handSz - 2.6*k)`, `bob.ampY=-3.5*k`** (nhún xuống về phía ô, cổ tay + viền luôn `≤ +70.3*k`, hở `≥ 5.7*k` dưới `"Select Boosters"`, `0 px` chồng lên tiêu đề, ô bên cạnh, huy hiệu hay tên ở mọi `cnt = 1..4` và cả 2 pha nhún).
  2. **`1479e203` (`U-302` màn 1 — Lúc chơi `play`, `Hud.cs` + 1 dòng `swipePillY` ở `Overlays.cs`):**
     - Bù đúng viền đổ bóng trong suốt của bộ sprite `ui-k2-hud-*` (theo `PPU=200` + `ApplyK1Slice` 9-slice cố định & `Simple` tỷ lệ) khớp mẫu `DG-2/K2/play.png` (`440×956`) với sai số tính toán **`≤ 0.37 %` vị trí, `≤ 1.5 %` cỡ**:
       - `Pause` (`66×66*k` tại `(7*k, -44*k)`, icon `pIc` canh giữa lòng xanh `19/20.5/19/17.5*k` → hiển thị `52×52.5*k` tại `(14, 78)`).
       - `Level pill` (`190/174×47*k` tại `-28.5*k`, chữ canh giữa lòng màu) & `coinPill` (`102×45*k` tại `(-8*k, -28.5*k)`, hở `≥ 10 pt` với `Hard · Lv.14`).
       - `Progress meter` (`282×44*k` tại `-51*k`, cập nhật cả `KeepRules(on)` `256×44*k` + `keepR -54*k`, `meterFill`/`ApplyMeterVisual` `pad=23*k` khớp chính xác lòng xanh navy `[23..216]`, `notch` `11×46*k` tại `+1.2*k`, `meterPct` & `targetTag` canh giữa lòng xanh).
       - `Bottom dock` (`374×118*k` tại `dockY = tall ? -2*k : -4*k`, cập nhật cả `ShowBlast` `374/182 × 118*k`, `blastR` `178×87.5*k` tại `(-98*k, +1*k)`, `tntCard` canh giữa `+3.75*k` hở `BLAST!` `≥ 24 pt` cả khi `"28"` pulse `1.12×`, `placeHintR` tại `dockVisTop + 6*k`, nâng `swipePillY` `96→113*k` giữ `U-295` hở `≥ 24 pt`).
       - `Booster`: khi 1 booster phải dùng `bs=92*k` tại `rY=130*k` (`1320`) / `124*k` (`1080`) khớp `78×78` ở `top=704` của `K2/play.png`; khi `≥ 2` booster phải vẫn giữ trần `ceilY = 236 / 232 CSS px` (`bs ≥ 52`) để bảo toàn **`keepHits=0, scoreHits=0`** trên `L20/L35/L40`.
  3. **`37b81138` (`U-302` màn 2 — Trước màn `prelevel`, `Overlays.cs` + bảng đo `run/product-loop/layout-prelevel.md`):**
     - `CloseX` `78*k → 88*k`, `pos (22*k, 52*k) → (14*k, 55*k)` (sửa lệch phải `+3.33 %W` & nhỏ `-13.6 %W`); `vlg.padding` ngang `26*k` (`≤ 3` booster) / `22*k` (`4` booster, vẫn giữ lề trong `≥ 10.5 pt ≥ 8 pt` cho `U-284(C)`/`U-296(3)`); `Header` `424*k → 412*k`; `PlayBtn` `342*k → 332*k`.
  4. **Kiểm offline:** `Hud.cs` & `Overlays.cs` cân ngoặc sạch `0 0 0` (sau lọc comment/string); `m6gate.py` `0` chặn.
- **Bước 2 — Test trạm 2 (`TEST-LOOP.md` — L6–15, vai "người ít chơi game", dùng ảnh `shots-lead/107-r1` & `107-r2` vì `cbtest` đang tắt):**
  - Đã ghi 1 dòng vào `/Users/khaile/cb-unity/unity/.loop/run/product-loop/sessions.csv` và 6 phát hiện `F012..F017` vào `findings.csv` (nổi bật: `F012` L9 Wrecking Ball mở tay không chữ + tâm nhắm giữa thân tháp chỉ nhảy `0%→1%` gây hụt hẫng; `F013` L14 thua sâu `17%` vẫn mời trả `900` xu `+3 TNT`; `F014` `+1 TNT` trên Continue dùng icon cũ khác `+3 TNT`; `F015` `Need More Coins` ở Shop L10 chỉ có `"Not Now"` cụt đường).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (ca 3 tiếng, kiểm từng commit tách rời trong Unity):**
  1. `refresh_unity` (force) → kiểm compile `0/0`, `0` `.meta` mới, `16/16` shader sạch.
  2. Kiểm Play Mode **`U-237` L47 Crown Tower** (`q0..q3`, đứng yên, khung, FPS, SetPass, ΔE mảnh vỡ) + **`U-297`** (4 điểm ΔE ≤ 6, ô xanh booster, `keepHits=0`) + **`U-299`** (đặc biệt `U-299(4)` chụp `L14` 3 ô & `L20/L40` 4 ô ở `1080` & `1320`, đo `hand ∩ sub = 0 px`).
  3. Kiểm Play Mode **`U-302` màn 1 (Play HUD)** & **màn 2 (PreLevel)** ở `1080×1920` & `1320×2868`, đo lại bảng trước/sau (`dx ≤ 1.5 %W`, `dw/dh ≤ 5 %`, thẳng hàng `≤ 2 px`), xác nhận `L20/L35/L40` `keepHits=0, scoreHits=0`, `U-295` swipe gap `≥ 24 pt`, `tntN–BLAST` `≥ 12 pt`, `iap.cs OK 372`, `u261.cs OK 32`, `m6gate 0`, Console `0/0`. Rồi làm tiếp các màn `U-302` còn lại (`Cleared`, `Continue/NotQuite`, `OOPS`, `Home`, `Shop`, `Map`, `Daily/Settings`), mỗi màn 1 commit riêng.

---

# notes-gemini — PREP 2027-01-01 08:2x (`wt-gemini`, nền đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900`; KHÔNG merge `ws-unity` vì đang có commit chờ chấm; đủ hạn **`3/3` mã U: `U-297` + `U-299` + `U-237` (L47 Crown Tower)**; `100 %` vùng art/nhìn, `0` `.meta` mới, `0` Unity MCP, `0` sửa ngoài `.wt/gemini`, không chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ code cho `U-297` (ưu tiên #1 — nền lúc chơi tươi như mẫu `DG-2/K1/play.png` + nút booster ô xanh bo góc):**
  1. **Sương và giảm bão hoà chỉ áp phía sau hàng rào (`SoftSandPad.shader`, `BackdropPropSprite.shader`, `HybridCasualToy.shader`, `WindowGlass.shader`, `CityBackdrop.cs`):**
     - `CityBackdrop.BuildScene()` xuất global `_CityLotOrigin` và `_CityFenceR = vRoad + roadW * 0.5 + 2.5`; đồng thời trả bóng tiếp đất `SoftSandPad` về mức ấm gọn (`_ShadowStrength = 0.20`, bỏ làm xám/bớt bão hoà nền cát) và giữ `HorizonMeadowRing` chuyển mượt từ cỏ sang sương xa.
     - 3 shader (`HybridCasualToy.shader`, `BackdropPropSprite.shader`, `WindowGlass.shader`) tính chiều sâu `depthPastCenter = dot(worldPos.xz - lotOrigin, normalize(lotOrigin - camPos.xz))` (đúng ở mọi góc xoay 360°): mọi thứ trước & quanh bãi nổ (cỏ trước, đất giữa, cỏ hai bên, đường nhựa, vỉa hè, cây trước, cây hai bên, hàng rào, xe cộ, đạo cụ công trường) giữ màu tươi sạch (`0` sương, `0` giảm bão hoà); chỉ phố nền, cây xa và bãi cỏ phía sau hàng rào mới giảm bão hoà + phủ sương xanh nhạt `#C4DEF5`.
     - **Toà mục tiêu (`isHero`) giữ nguyên 100 % như bản hiện nay (`U-297(3)`).**
  2. **Nút booster HUD luôn hiện ô nền xanh bo góc (`Hud.cs`):**
     - Sửa lỗi gốc 9-slice `ui-k2-hud-boost-{off,on}` (`196×200`, viền `64/70/64/60`) bị sập khung khi `bs < 65` ở màn nhiều booster (`L20/L35/L40/L45`): chuyển `frame` sang `Image.Type.Simple` (`preserveAspect = true`) trong cả `Chip()` lẫn `ChipState()`; chỉnh icon `0.90×bs` để ô nền xanh bo góc viền vàng lộ rõ quanh cả `Ball`, `Sky Strike`, `Safety Net`; giữ trần kẹp cột phải `≤ 230/236 CSS px` để `0` che toà.
- **Đã chuẩn bị trọn bộ code cho `U-299` (ưu tiên #2 — 5 điểm chỉnh chỗ dễ hiểu sai):**
  1. **`U-299(1)` `Hold to See` (`Overlays.cs` `FindTopStandingPartClusters` + `Lose`):** với mỗi cụm đứng nặng nhất, đặt tâm vòng vàng đúng vào **mảnh còn đứng nặng nhất trong cụm** mà vòng chiếu lên màn (`r + 6 pt`) **không đè bất kỳ khối nhà xanh `b.keep` nào**; nếu đè thì thử mảnh nặng kế tiếp hoặc cụm/mảnh đứng cách biệt khác → bảo đảm `3/3` vòng trúng mảnh, `0` vòng chạm nhà xanh ở cả `1080×1920` & `1320×2868`.
  2. **`U-299(2)` Nhãn quảng cáo `▶+1` trên nút booster (`Hud.cs`):** thay chữ `▶+1` nhồi trong chấm tròn nhỏ bằng viên xanh dương `rvPill` (`ui-k2-hud-pill-normal`, `50×24 pt` / phần nhìn thấy `~45×21.5 pt`) neo dưới tâm nút booster, chứa biểu tượng phim `ui-ic-white-play` (`21.5 pt` → phần hình `~15 pt` trong dải `14–16 pt`) + `"+1"` `15 pt` (`Lilita One` viền `#0A2358`), cách mép màn `≥ 15 pt ≥ 6 pt`, không đè dock hay nút bên dưới.
  3. **`U-299(3)` Continue kèm gói cứu (`Overlays.cs` `Lose`):** gộp dòng `"Need N more"` (`≥ 16 pt`) vào gọn mặt dưới nút `900` (cả nút xanh lẫn nút xanh dương `rvFirst`, bỏ hoàn toàn chiều cao thừa `shortH` bên dưới); gọn nhịp dọc `Continue + Offer` trên màn ngắn `1080×1920` và chốt giới hạn dưới `stageTargetScale ≥ 0.88`; đặt `"This level"` `resizeTextMinSize = 14` (`≥ 13 pt` sau scale) kèm nới `flexibleWidth = 1.28` cho ô `+3 TNT` khi gói có 4–5 món.
  4. **`U-299(4)` Trước màn có tay dạy (`Overlays.cs` `PreLevel`):** giữ nguyên 100 % chiều cao ô kem (`208*k`), chiều cao hàng (`144*k`) và vị trí hàng ô như bản không tay; phóng tay dạy `~1.4×` (`42*k → 59*k`), thêm viền xanh đậm `CartoonOutline #0A2358` (`thickness 2.6*k`), góc chỉ xuống `130°` chạm mép trên hình, thoáng `"Select Boosters"`, số lượng, dấu tích và tên.
  5. **`U-299(5)` Welcome Back (`UIKit.cs`):** ẩn chữ `"+200"` bay trên toà do `App.PayFly` sinh (`HideBackGiftPayFlyPlus`, chỉ `SetActive(false)` không `Destroy` để `App.cs` dọn sạch `0` lỗi, giữ nguyên xu bay lên ví); tăng hình thưởng lên `~32 pt` (`31–33 pt`), số `22 pt`, giữ banner **3.0 s** trước khi mờ.
- **Kiểm offline `wt-gemini`:** 8/8 file shader & C# cân ngoặc `{}=0 ()=0 []=0`; `m6gate.py` `0` chặn; script đo ΔE 4 điểm & ghép ảnh sẵn tại `.wt/gemini/unity/.loop/run/u297-u299-prep/verify_u297.py` và kế hoạch kiểm Play Mode tại `.wt/gemini/unity/.loop/run/u297-u299-prep/plan.md`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: tester2`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (`relay.sh` gộp đủ `3/3` mã U: `U-297` + `U-299` + `U-237` L47):**
  1. `refresh_unity` (force) kiểm compile `0/0`, `0` `.meta` mới, `16/16` shader sạch (`0` magenta).
  2. Kiểm Play Mode theo `unity/.loop/run/u297-u299-prep/plan.md`:
     - **`U-297`:** chụp L4, L14, L20, L35, L45 ở `1080` & `1320`, chạy `verify_u297.py` (ΔE ≤ 6 ở 4 điểm so với `DG-2/K1/play.png`), đo `chip_overlap` (`keepHits=0, scoreHits=0` trên L20/L35/L40), FPS không giảm.
     - **`U-299`:** chụp trước/sau `1080` & `1320` đủ 5 mục (L33 Hold to See 3/3 trúng mảnh & 0 chạm nhà xanh; viên `▶+1` nút booster; Continue + Rescue scale ≥ 0.88 + `This level` ≥ 13 pt + `Need N more` trong nút 900; PreLevel tay 1.4× viền xanh đậm giữ nguyên hàng ô; Welcome Back không `+200` bay + icon 32 pt + số 22 pt + 3 s).
     - **`U-237` L47 Crown Tower:** kiểm theo `u237-l47-prep/plan.md` (`165/165` đứng yên, khung `1080`, `SetPass < 100`, FPS ≥ 55, mảnh vỡ ΔE ≤ 6, chấm ≥ 23/25).
  3. Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, cập nhật `QUEUE.md`/`handoff.md`/report và chạy `relay.sh gemini-done`.

---

# notes-gemini — PREP 2027-01-01 06:1x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-060803-6750-8900` (`U-296` + `U-237` L45–L46 PASS); chuẩn bị **`U-237` skin `L47 Crown Tower`** + kiểm toán `Fx.cs` + chuẩn bị hồ sơ mẫu **`DG-3` V1** trong `.wt/gemini/unity/.loop/run/dg3-v1-prep/`; KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ code skin `U-237` cho `L47 Crown Tower` (đã PASS `5edf8501`; `100 %` vùng art `CityBackdrop.cs` + `Fx.cs`, `0` `.meta` mới, `0` đổi vật lý/collider/JSON/camera/gameplay):**
  1. **Tháp chính `T` (`isCrownTower`, khớp `U47/2-ART.md PA1` & `U-289`):**
     - Hộp quan sát đua hẫng `g7uXcCrown` (`RetintCrownTowerCrown`): thân đồng-nâu sẫm `#5C4638` (`tx-steel`), mặt gầm & ngàm tường & cột đỉnh đồng trầm `#463429`, toàn bộ viền nóc/gờ penthouse/4 chóp góc + 3 dầm ngang & 3 thanh công-xon xiên đổi sang vàng đồng đánh bóng `#D4A34A` (`tx-steel`), bổ sung viền vàng đáy `bot_gold_rim` cân xứng + 3 thanh giằng chữ V phụ `vbrace_0..2` nằm gọn trong tam giác công-xon (`0` collider, đọc toạ độ trực tiếp từ thanh xiên), penthouse bậc trên đỉnh giữ bê tông ngà `#E6E1D7`, đèn đỉnh hổ phách `#F5C451` (`0` đỏ thùng nổ), `28` ô kính đứng nâng cấp `WindowGlass` `#2C4759` (`0` xanh nhà bảo vệ).
     - Thân tháp `g7uPtCore` (`RetintCrownTowerShaft`): trụ đứng/đai ngà `#EAE6DE` (`tx-concrete`), gờ sàn `#F3F0E9`, `108` ô kính băng `WindowGlass` `#2C4759`.
     - Tầng trệt `T` (`concrete` `RetintCrownTowerGroundPier` + `a1mdC` + `base`): `6` trụ chịu lực `tx-pier` `#F0ECE4` + đầu trụ `#F3EFE8` nổi rõ trên tường sảnh lùi đá ấm `#A89E90`, chân đế `#B5AC9E`, thanh chia kính đồng sẫm `#4E3D31`, kính sảnh `WindowGlass` `#2C4759`.
  2. **3 nhà trưng bày bậc thang `D1/D2/D3` (`25/22/18 m`, `RetintCrownTowerGalleryWall`):**
     - Đổi toàn bộ gạch đỏ cam thô (`#c9583a`/`#d9714a`) sang đá cát ấm `tx-stone` quanh `#D7C8B2` với độ chuyển nhẹ 3 bậc (`D1 #DACCB6`, `D2 #D5C5AE`, `D3 #CFBEA4`), góc đá sáng `#EAE0CE/#E6DBC7/#E2D5BF`, kính `WindowGlass` `#2C4759`, khối kỹ thuật mái đồng-xám `#8B8074`, và mái hiên tầng trệt `D3` đổi sang đồng-nâu `#5C4638`/`#7A5E4A` ăn khớp hộp đỉnh tháp `T`.
  3. **Đồng bộ mảnh vỡ `U-289` (`blockFragSpec`) & chất liệu hạt/bụi `Fx.cs` (`Classify`):** đăng ký `L47_CRN` (`style=4`, đồng-nâu + gờ vàng `#D4A34A` + kính `#2C4759`), `L47_T` (`style=2`, ngà + `#2C4759`), `L47_TC` (`style=6`), và `L47_D1/D2/D3` (`style=6`, đá cát ấm — `0` mảnh gạch đỏ hay hộp xám lệch màu); bổ sung phân loại `Fx.Classify` cho L47 (`g7uXcCrown` → `MatClass.Steel`, `g7uGwPier`/`g7uGwWall`/`a1mdB` → `MatClass.Stone` đúng `U47/2-ART.md` §5.3).
- **Kiểm offline `wt-gemini`:** `CityBackdrop.cs` & `Fx.cs` cân ngoặc `{}=0 ()=0 []=0`; `m6gate.py` `0` chặn; kịch bản kiểm chứng sẵn ở `.wt/gemini/unity/.loop/run/u237-l47-prep/plan.md`.
- **Đã chuẩn bị trọn gói bản mẫu `DG-3` bước `V1` (chỉ bản mẫu + spec trong `.wt/gemini/unity/.loop/run/dg3-v1-prep/`, `0` sửa file game, `0` đụng ngoài `.wt/gemini`):**
  - `19` PNG `1320×2868` (`V1/00..09`) sinh bằng `mk_dg3_v1.py` và đã kiểm mắt sạch 100 % + đặc tả `spec.md` đầy đủ số đo cho 6 màn đại diện (`L4, L9, L14, L20, L31, L40`), TNT mặt khuất trên gạch đất nung, **UX 31/12 00h** vết cháy đợt nổ `0 %` (`L24 c-92→c-93`, `0` nứt), **UX 31/12 03h** viền liền khép kín quanh cả nhà xanh bị che một nửa (`L15-q2`), và bảng 4 ô đồng bộ VFX Vụ nổ / Safety Net / Wrecking Ball / Sky Strike thoáng HUD.
  - Khi tới lượt `GO ROLE=build` có bước `DG-3 V1`: chỉ cần sao chép `V1/` & `spec.md` từ `.wt/gemini/unity/.loop/run/dg3-v1-prep/` sang `/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-3/`, đổi hàng `DG-3` sang `R1 / claude` và commit `QUEUE.md`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (`relay.sh` gộp `L47`):**
  1. `refresh_unity` kiểm compile `0/0` (`0` `.meta` mới, `16/16` shader sạch).
  2. Kiểm Play Mode **`U-237` (`L47 Crown Tower`)** theo `u237-l47-prep/plan.md`: `165/165` đứng yên (`dead=0`), `decorColliders=0`, khung `1080` trong `x 0.05–0.95, y 0.10–0.90`, `SetPass < 100`, FPS `≥ 55`, mảnh vỡ `ΔE ≤ 6` + hạt/bụi đúng chất liệu (`Steel` vương miện, `Stone` `D1–D3`), chụp `q0 (1080/1320)`, `q1–q3`, mid/end vào `unity/mac-shots/u237-47/`, chấm 25 điểm (`≥ 23/25`).
  3. Nếu còn thời gian trong lượt build: tiến hành **`U-259`** (chơi mù theo `TESTER.md`, tối đa 2 màn/lượt, bắt đầu từ `L8` & `L17` — KHÔNG đọc lời giải/spec/bid, ghi `metrics/runs.csv`) hoặc nộp bước `DG-3 V1` từ `dg3-v1-prep/`.

---

# notes-gemini — cập nhật sau lượt GO build 2027-01-01 06:0x (`MERGED=4` · kiểm Play Mode & chốt **`2/3` mã U: `U-296` + `U-237` (skin `L45 Glass Keep` & `L46 Night Market`)**, `100 %` vùng art/nhìn, `0` `.meta` mới, `0` đổi vật lý/collider/JSON/camera/giá/món/luồng):
- **`U-296` (`Overlays.cs`, `Screens.cs`):** đã kiểm chứng trực quan & số liệu ở `1320×2868` & `1080×1920` (`Quality = 2`, 24 PNG `≤ 948 KB` tại `unity/mac-shots/u296/`): (1) Level Chest ceremony 0/3 → 3 chạm → `+100 Coins!` (`titleSib=3 > raysSib=1 > backFxSib=0`, rương `225/247 pt`, nút xanh `22/25 pt` `UIBreathe [1.000,1.055]`); (2) `Need More Coins` & `Lose Your Streak?` canh giữa ô kem `topM/botM = 20–29 pt`, gap `~7 pt`, VND 1 dòng; (3) PreLevel 4 booster `16.93 %W`, lề `10.7–13.8 pt ≥ 8 pt`, nâng hàng `~20 pt` khi `!hasTeach`, tên `16 pt`; (4) Shop `100,000` phụ `"Coins"` 1 dòng + nhãn đỏ `"Best Value"` hở `6–8 pt`, `11/11` VND `vndWrap=0`; (5) `Cleared!` hở `≥ 10 pt` dưới nút Home & ví kể cả với rương + `unlockProg`; (6) Daily Gift nâng số `19/24 pt`, Day 1 dùng `ic-coin-stack`.
- **`U-237` (`CityBackdrop.cs` — `L45 Glass Keep` + `L46 Night Market`):** đã kiểm chứng `q0 (1080/1320)`, `q1–q3`, `mid`, `end` (`14` PNG `≤ 947 KB` tại `unity/mac-shots/u237-45-46/`): `L45` `128/128 dead=0`, `x=[0.287,0.774] y=[0.214,0.828]`, `SetPass=88`, `FPS=59.6/59.1`, `0` hộp be, **24/25**; `L46` `343/343 dead=0`, `x=[0.079,0.921] y=[0.328,0.731]`, `SetPass=92`, `FPS=59.5/59.0`, `decorColliders=0`, **25/25**.
- **Cổng kiểm:** compile `0/0`, Console `0/0`, `16/16` shader sạch, `iap.cs` **`OK 372 (save same: True)`**, `u261.cs` **`OK 32`**, smoke `L1–L5` `5/5 dead=0`, `m6gate.py` `0` chặn, `gate0.py` `43/43` ĐẠT, thoát Play Mode sạch.
- **Lượt kế tiếp (sau khi `U-296` + `U-237 L45–L46` PASS):** **`U-237` skin `L47 Crown Tower`** (đã PASS gameplay `5edf8501`) + **`U-259`** (khi sẵn sàng) hoặc `DG-3 V1`.

---

# notes-gemini — PREP 2027-01-01 05:0x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-044445-6750-4283` (`7d068615`, gồm `U-282 + U-272 + U-269` PASS); tiếp nối `3199d45d` `U-296`, nâng lên `2/3` mã U với **`U-237` skin `L45 Glass Keep` + `L46 Night Market`**; KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ code skin `U-237` cho lô 2 màn đã PASS (`L45 Glass Keep` + `L46 Night Market`, đúng hạn tối đa 2 màn skin/lượt & `2/3` mã U cùng `U-296`; `100 %` vùng art `CityBackdrop.cs`, `0` `.meta` mới, `0` đổi vật lý/collider/JSON/camera/gameplay):**
  1. **`L45 Glass Keep` (`isGlassKeep`, khớp `U45/2-ART.md PA1` & `U-289`):**
     - Tháp kính vỏ đôi `G` (`g7uPtCore`): kính mặt dựng bạc–ngọc lam sáng (`#6EA8A4` `WindowGlass`, đỉnh lăng kính sáng `#96C8C4`) + hệ khung nhôm bạch kim (`#C6D4DE` / `#DCE4EB` `tx-steel`) + đèn đỉnh ấm (`#FFF3C2`), giữ trọn lớp vỏ kính phá được tầng trệt (`g7uGcov`/`g7uGcovR`) trong mờ dễ đọc và đồng bộ khung bạch kim `#DCE4EB`, trụ bê tông tầng trệt sáng ấm (`#D6CFC5`) nổi trên sảnh kính lùi `#2E4E56`; đăng ký `blockFragSpec` `L45_G` (`style=7`) để mảnh vỡ giữ đúng kính bạc–ngọc lam (0 hộp be).
     - Văn phòng thấp `A`: đá vôi kem sáng (`#ECE4D4` / `#E2D9C7`) + kính xanh-than `#3C5662` + mái hiên xám đá `#4C5866`; toà góc `B`: đá cát mật ong (`#DECDB2` / `#D0BE9F`) tách biệt rõ với `A` và `G` (`0` gạch đỏ thô, `0` xanh nhà bảo vệ).
  2. **`L46 Night Market` (`isNightMarket`, khớp `U46/2-ART.md PA1` & `U-289`):**
     - 7 gian vòng cung đổi từ gạch đỏ Lego sang **3 sắc tường ấm xen kẽ** (`C0/B2/L2` vữa kem `#EFE3CE`, `B1/L1` gạch đất nung `#B5614A`, `B3/L3` vàng cát `#E1BC82`) + hệ cột góc & đai tầng gỗ trầm (`#6E4932` / `#5B3B27`) + mái dốc ngói than (`g7uShin` `#4E5666`, diềm `#383E4A`, mảnh vỡ đã ánh xạ `MatClass.RoofTile` trong `Fx.cs`).
     - Mái hiên đa sắc đúng PA1 (`C0` xanh rừng `#2F6E56`, `B1/L1` cam đất `#C46A34`, `B2/L2` đỏ đất `#A6463B`, `B3/L3` xanh ô-liu `#3E7058`) + cửa sổ đêm ánh vàng ấm xen kẽ kính trầm + **2 tầng đèn lồng hổ phách `#FAC844`** (`0` collider, dưới mái hiên & dưới diềm mái quay ra quảng trường, không che trụ góc `[0]`).
     - Quảng trường đá lát trung tâm (`14×14 m`, `r_max = 12.73 m << 17.7 m`, hở `≥ 0.6 m` mọi gian, `0` collider) kèm đài phun tròn thấp (`0.88 m`) & 2 xe đẩy gỗ (`0.92 m`), dùng thêm `cylMesh = GrabMesh(PrimitiveType.Cylinder)`.
- **Kiểm offline `wt-gemini`:** `CityBackdrop.cs`, `Overlays.cs`, `Screens.cs` cân ngoặc `{}=0 ()=0 []=0`; `m6gate.py` `0` chặn; kịch bản kiểm chứng sẵn ở `.wt/gemini/unity/.loop/run/u237-l45-l46-prep/plan.md`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`, tổng `2/3` mã U: `U-296` + `U-237 (L45–L46)`):**
  1. `refresh_unity` kiểm compile `0/0` (`0` `.meta` mới, `16/16` shader sạch).
  2. Kiểm Play Mode **`U-296`** (`1320×2868` & `1080×1920`, đủ 6 mục + VND dài theo `u296-prep/u296-plan.md`), `iap.cs` (`OK 372`), `u261.cs` (`OK 32`).
  3. Kiểm Play Mode **`U-237` (`L45 Glass Keep` + `L46 Night Market`)** theo `u237-l45-l46-prep/plan.md`: ảnh `q0` (`1080` & `1320`), `q1–q3`, mid-collapse/settled, chấm 25 điểm (`≥ 23/25`), đo khung, `SetPass < 100`, FPS `≥ 55`, mảnh vỡ `ΔE ≤ 6`, `L1–L5` giữ nguyên, `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, nộp kèm ảnh + report + handoff.

---

# notes-gemini — PREP 2027-01-01 04:5x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-041135-6750-13075` (`a23e0d39`, gồm `U-295` PASS); KHÔNG merge `ws-unity` vì `0a41cdf7` (`U-282+U-272+U-269`) đang chờ Claude chấm; KHÔNG gọi Unity MCP; KHÔNG sửa ngoài `.wt/gemini`; KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ code cho `U-296` (chỉnh nốt 6 điểm nhìn của các thẻ, `100 %` vùng art/nhìn trong `Overlays.cs` & `Screens.cs`, `0` file `.meta` mới, `0` đổi giá/thưởng/luồng/JSON/vật lý, `0` xung đột code với `0a41cdf7`):**
  1. **`U-296(1)` Màn mở rương `Level Chest!` (`Overlays.cs` `ChestOpenCeremonyRoutine`):** nâng nền tối `95.5 %`, thêm giấy màu `chestBackFx` (`SpawnK2StaticConfetti` + `SpawnLayeredConfetti`) + tia xoay `ui-k-well-rays` & quầng `ui-k2-win-glow` đặt ở `raysBack` phía dưới tiêu đề (đúng luật `U-294(2)`), đổi tiêu đề `"Level Chest!"` & phần thưởng `"+100 Coins!"` sang 4 lớp `UI.CelebrateTxt`, phóng rương `SteelChestView` thêm ~25 % (`196 → 244 / 252*k`) đồng tâm `0 pt` với tia, đổi nút `"Tap to Open! (0/3)"` sang nút xanh K1 `ui-k-btn-green` chữ trắng `22 pt` có nhịp nảy `UIBreathe` (`amp=0.055, period=1.15`, `raycastTarget=false` để chạm màn vẫn đếm đúng `3` lần chạm không đúp), căn hàng nút `Skip ›` thẳng hàng ví xu.
  2. **`U-296(2)` `Need More Coins` (`CoinShortage`) & `Lose Your Streak?` (`StreakWarn`) (`Overlays.cs`):** sửa dứt điểm lỗi gốc `HorizontalLayoutGroup` (`childControlHeight=false` làm `balIc`/`coinIc` giữ `sizeDelta.y=100` đẩy `minHeight=100` ép 2 dòng dính sát mép trên/dưới ô kem); bật `childControlHeight=true`, khoá `sizeDelta` & `LayoutElement` (`minHeight=preferredHeight`, `flexibleHeight=0`), `padding` trên/dưới `0`, `spacing = 6f` (`6 pt`), `childAlignment = MiddleCenter` → canh giữa ô kem với lề trên/dưới `≥ 12 pt` và khoảng cách hai dòng đúng `6 pt`.
  3. **`U-296(3)` Trước màn 4 booster (`Overlays.cs` `PreLevel`):** thu đệm ngang card `26*k → 20*k` mở rộng ô kem (`346*k`), tăng ô 4 booster từ `62*k` (`14.1 %W`) → **`74.5*k` (`16.93 %W ≈ 17 %`)** với `gap = 7.5*k` & đẩy huy hiệu góc vào `-2*k` (giữ lề mép ô kem `> 11 pt ≥ 8 pt`), dời hàng booster lên ~20–25 pt khi không có tay dạy (`wellH 226→208*k, rowH 160→144*k`), khoá `nmTxt.resizeTextMinSize = 16` (`tên 16 pt`).
  4. **`U-296(4)` Shop gói 100,000 (`Screens.cs` `ShowShop`):** đổi dòng phụ luôn là `"Coins"` 1 dòng gọn (`Truncate`, `minSize=16`), đưa `"Best Value"` thành nhãn đỏ `ui-k2-shop-pill-red` ở góc trên-phải thẻ (`136×42*k`, thoáng nút giá ~14 pt & không gãy dòng).
  5. **`U-296(5)` `Cleared!` cách nút Home và ví `≥ 8 pt` (`Overlays.cs` `Cleared`):** tính `headerRestY` trực tiếp từ `topBarBot = topPadY + 52*k` cộng `10 pt` + biên trên `clearTopExt` có tính góc nghiêng `+3°` và `tierScale` (và nâng `topReserve` theo), bảo đảm cách đáy nút Home & ví xu `≥ 10–15 pt` ở cả `1320×2868` lẫn `1080×1920`, kể cả khi có rương + `unlockProg`.
  6. **`U-296(6)` Daily Gift (`Screens.cs` `OnDailyTap`):** nâng đáy `contentHost` từ `9*k → 19.5*k` (`+9–11 pt` thoát hẳn viền đáy ô), điều chỉnh gọn chiều cao icon/số để giữ 0 đè `"Day N"`; Day 1 (`100` xu) đổi sang chồng xu `ic-coin-stack`.
- **Kiểm offline `wt-gemini`:** `Overlays.cs` & `Screens.cs` cân ngoặc `{}=0 ()=0 []=0`; `12/12` sprite + `.meta` đủ (`0` `.meta` mới); `UISheenSweep` xác nhận `raycastTarget=false`; `m6gate.py` `0` chặn; kịch bản kiểm sẵn tại `.wt/gemini/unity/.loop/run/u296-prep/u296-plan.md`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0` sau khi `0a41cdf7` PASS):**
  1. `refresh_unity` kiểm compile `0/0` (`0` `.meta` mới).
  2. Kiểm Unity Play Mode đủ 6 mục `U-296` ở `1320×2868` & `1080×1920` (gồm giá VND dài, đo số lề/khe/cỡ chữ theo `u296-plan.md`), chụp ảnh `unity/mac-shots/u296/` so với ảnh "Trước" có sẵn.
  3. Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, cập nhật `QUEUE.md`/`handoff.md`/report và nộp `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2027-01-01 04:4x (`MERGED=5` · kiểm Play Mode, tinh chỉnh & chốt **3/3 mã U: `U-282` + `U-272` + `U-269`**, `100 %` vùng art/nhìn, `0` `.meta` mới, `0` đổi gameplay/JSON/vật lý/camera/giá/luồng):
- **Kiểm & sửa thực tế trong Play Mode (`Quality = 2`, `1320×2868` & `1080×1920`):**
  1. **`U-282`:** xác nhận `16/16` shader sạch (`bad=0`), `chip_overlap` **`keepHits=0, scoreHits=0`** trên toàn bộ `L14/L20/L35/L40` ở cả `1320` & `1080` (L35 hở **`+45.7 px @1320` / `+57.0 px @1080`** dưới chân nhà xanh `kg1`), `ΔE max = 4.26 ≤ 6.0`, FPS giảm `0.1–1.0 % ≤ 5 %`, UX `(d)` biểu tượng phim `26.5–27.6 pt` đồng nhất Thắng/Continue/Get More, `(e)` `TntXray.shader` viền trắng 2 pt + đỏ 65 % + đai đen rõ trên gạch đỏ L14 (`after-L14-tnt-xray.png`), `(f)` `TIMBER!` `LilitaOne 54 pt` & L1 `"One more TNT!"` `LilitaOne 24 pt #FFE038`. Bổ sung nâng `swipePillY` trong `Overlays.cs` (`Moment.Make`) theo `96*k` của dock K2 để giữ hồi quy **`U-295`** (`gap = 32.0 pt @1080 / 32.1 pt @1320 ≥ 24 pt`).
  2. **`U-272`:** phát hiện từ ảnh Play Mode `VerticalLayoutGroup` đẩy chữ/icon đè viền vàng `ui-k-hex-plate` → thay bằng định vị tường minh trong `UIKit.cs` (`bannerH = 92*k`, title `+18*k`, rewards `-9*k` gọn trong lòng xanh); chạy `App.BackGift()` + `CheckHomeOffer(false)` thật ở `1320` & `1080`: `0.0` chồng lấn `logoStage`/`side_Chest`/`side_Daily`/`playWrap`, `minFs = 16–20 pt`, `@0.55s dailyOpen=False → @3.10s dailyOpen=True`, Day 3 Ball & Net sạch.
  3. **`U-269`:** dựng ca L33 79 % không toà đứng ≥ 50 % ở `1320` & `1080`: Bước 2 `"So Close! | A few pieces are still up."`, Hold to See 3 vòng gọn U-268(c) trên cụm còn đứng & `gone1.5s = True`; hồi quy `L1` `"One building is still standing."` & `L15` OOPS giữ nguyên.
- **Cổng kiểm cuối lượt:** compile `0/0`, Console `0/0`, `iap.cs` **`OK 372 (save same: True)`**, `u261.cs` **`OK 32`**, `m6gate.py` `0` chặn, thoát Play Mode sạch, tất cả PNG bằng chứng `≤ 919 KB`.
- **Lượt kế tiếp (sau khi `U-282 + U-272 + U-269` PASS):** **`U-296`** (chỉnh nốt 6 thẻ UX 01/01 03:4x: `Level Chest!`, `Need More Coins`/`Lose Your Streak?` canh giữa, PreLevel 4 booster ~17 %, Shop `100,000 Coins` nhãn đỏ `Best Value`, `Cleared!` cách Home/ví ≥ 8 pt, Daily Gift nâng số thưởng + Day 1 chồng xu) → `U-259` → `U-237`.

---

# notes-gemini — PREP 2027-01-01 04:0x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-032245-6750-29205` (`9bba6636` gồm `U-236` L47p PASS); KHÔNG merge `ws-unity` vì `20429dd8` (`U-282`) đang chờ Claude chấm; KHÔNG gọi Unity MCP; KHÔNG sửa ngoài `.wt/gemini`; KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ code cho `2/3` mã U kế tiếp trong Kế hoạch 1.1 (`U-272` + `U-269`, `100 %` vùng art/nhìn Gemini, `0` file `.meta` mới, `0` sửa `App.cs`/`Game.cs`/JSON/vật lý/giá/luồng, `0` xung đột code với `20429dd8` `U-282`):**
  1. **`U-272` (phần 1 — toast quà quay lại & chờ tắt trước khi tự mở Daily Gift; `UIKit.cs`, `Screens.cs`):**
     - `UIKit.cs`: chặn chuỗi `"Welcome back! +N Coins [+ M <Booster>]"` gọi từ `App.BackGift()` (không sửa `App.cs`), vẽ banner quà K1 viền vàng `ui-k-hex-plate` (`backGiftToast`) đặt gọn trong khoảng trống trời giữa logo `CITY BLAST!` và toà nhà (`HomeLogoBottomCss + 6*k`), chiều rộng tự kẹp gọn giữa 2 cột huy hiệu trái/phải (`HomeBannerClearWidthCss` → `0` đè Chest/Daily/Logo/Level CTA ở cả `1080×1920` & `1320×2868`), hiện đủ `"Welcome back!"` (`#FFE44D`, `≥ 16 pt`) + hình `ic-coin` `"+200"` + hình booster (`ic-ball`/`ic-net`/`ic-sky`) `"+1"` (`≥ 16 pt`), có bóng đổ đặt đúng trong slot. Công khai `UI.BackGiftToastActive`, dọn sạch trong `HideToast()` & `ResetStatics()`.
     - `Screens.cs`: xuất `HomeLogoBottomCss` & `HomeBannerClearWidthCss` trong `layoutHomeVert()`; `ShowHomePick()` khi `pick.kind == OfferKind.DailyGift` và `UI.BackGiftToastActive` thì chờ `!UI.BackGiftToastActive` (`WaitBackGiftToastThenDaily()`) mới tự mở Daily Gift (tự huỷ nếu rời Home / `HideAll()`).
  2. **`U-269` (thua sát 70–84 % không toà nào ≥ 50 %: câu nhắc + Hold to See 1–3 cụm mảnh còn đứng; `Overlays.cs`):**
     - `Overlays.FindTopStandingPartClusters(3)`: gom các mảnh mục tiêu còn đứng theo đúng tiêu chuẩn `Game.StandPart` thành cụm liên thông (`padXZ=1.8 m, padY=1.5 m`) và lấy `1–3` cụm nặng nhất theo tổng `mass`.
     - `Overlays.Lose`: khi `!isOops && string.IsNullOrEmpty(standLine) && targetInt >= 70`: (a) thay `ftip` trong `tipBox` bước 2 bằng `"A few pieces are still up."` (bước 1 giữ đúng câu U-274 `"Only N% to go!"`); (b) gắn `Hold to See` (khi `onSeeDown == null`) mở `Tutor` (`noHand=true, life=1.5f`) gọi `SetCustomTargets(remnantBoxes, 0.54f)` dùng đúng vòng gọn vàng–xanh U-268(c). Giữ nguyên 100 % ca còn toà ≥ 50 % (`U-256`/`U-268(c)`) và ca OOPS (`U-276(1)`).
- **Kiểm offline `wt-gemini`:** `UIKit.cs` / `Screens.cs` / `Overlays.cs` cân ngoặc `{}=0 ()=0 []=0`; `5/5` sprite+`.meta` đủ; `m6gate.py` `0` chặn; kế hoạch đo kiểm sẵn ở `.wt/gemini/unity/.loop/run/u272-u269-prep/plan-and-bench.md`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`, ước ~15–20 phút):**
  1. `refresh_unity` kiểm compile `0/0` (`0` `.meta` mới).
  2. Kiểm Play Mode **`U-272`** ở `1320×2868` & `1080×1920` (toast quà quay lại với Ball/Net/không booster, đo `0` đè logo/hex/CTA, xác nhận Daily Gift chờ toast tắt mới mở + chụp Day 3 Ball & Net), chạy `u261.cs` (`OK 32`) & `iap.cs` (`OK 372`).
  3. Kiểm Play Mode **`U-269`** ở `1320×2868` & `1080×1920` (dựng ca L33 70–84 % không toà đứng: câu `"A few pieces are still up."`, Hold to See 1–3 vòng gọn tắt sau 1.5 s; hồi quy ca còn toà đứng `u256.cs` & OOPS), `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, nộp kèm ảnh + report + handoff.

---

# notes-gemini — PREP 2027-01-01 04:0x (`wt-gemini` trên nền `cg-good-20270101-032245-6750-29205` `58e65209`; KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã khôi phục sạch toàn bộ phần art/code `U-282` từ `20429dd8` (chỉ 7 file gốc không xung đột + gộp sạch phần `Overlays.cs` trên nền `HEAD` giữ nguyên 125 dòng mới của `U-292`/`U-269`), đồng thời sửa dứt điểm lỗi FAIL duy nhất (`test-20270101-0358.md`) + trọn 3 mục UX 01/01 03:4x `(d)`, `(e)`, `(f)` (`100 %` vùng art/nhìn, `0` đổi camera/vật lý/collider/JSON/giá/luồng, `0` `.meta` mới):**
  1. **Sửa lỗi FAIL `L35` Sky Strike che nhà xanh `kg1` (`Hud.cs`, KHÔNG đổi camera):**
     - Hạ `dock` từ `14*k → 8*k` (`dockTop = 96*k`), `placeHint` `108*k → 102*k`.
     - Khi cột phải có `≥ 2` booster (`Ball` + `Sky Strike`, vd. L20/L31/L35/L40): neo sát trên dock (`rY = dockTop + 4`, `bGap = 9`, `rX = -10`, `lX = 10` CSS px) và giới hạn `bs = clamp(min(78*k, (230 - rY - (n-1)*bGap)/(n + 0.13)), 48, 78*k)` — bảo đảm cả khung lẫn đỉnh icon tràn (`1.12×bs`, lệch `+0.13×bs`) luôn nằm `≤ 230 CSS px` trên `botSafe` (gọn trong vùng keep-out `230–236 CSS px` của `CameraRig`, hở `+50..64 px` dưới chân `kg1` ở cả `1080×1920` lẫn `1320×2868`; vùng chạm `52.8–61.6 pt >> 44 pt`).
     - Khi cột phải chỉ có `1` booster (`L9–L30` chuẩn `DG-2/K2/play.png`): giữ nguyên kích thước `78*k` (`17.7 %W`).
     - Trong `Chip(...)`: co tỉ lệ đồng bộ icon tràn (`87.4*ck`), glow và badge số lượng (`≥ 26 pt`, chữ `≥ 16 pt`) theo `ck = bs / 78f`.
  2. **UX 01/01 03:4x `(d)` — đồng nhất biểu tượng phim `26–28 pt` cho MỌI nút quảng cáo có thưởng (`ui-ic-white-play.png` + `Overlays.cs`):**
     - Vẽ lại `ui-ic-white-play.png` (`96×96` giữ nguyên `.meta` `rect 96×96`, supersample 4× `BOX`, phần hình phim `89×67 px` = `69.8 %` chiều cao) để tại hộp `38–39.5 pt` (`Mathf.Clamp(39f * k, 38f, 39.5f)`), chiều cao biểu tượng nhìn thấy đạt đúng **`26.5–27.6 pt`** (`26–28 pt`) ở cả `1320×2868` & `1080×1920`.
     - Áp đồng nhất `ui-ic-white-play` + `CartoonOutline` cho cả 3 nút RV: **thẻ Thắng `+N` (`claim2x`)**, **Continue `Free +3 TNT` (`buildFreeRvBtn`)**, và **Get More `Free +1` (`GetMore`)**.
  3. **UX 01/01 03:4x `(e)` — TNT mặt khuất rõ trên gạch đỏ (`TntXray.shader`):**
     - Ruột đỏ thẫm `_XrayColor = (0.88, 0.10, 0.09, 0.65)` (`~65 %` alpha, không còn hồng nhạt).
     - Viền trắng sắc `~2 pt` (`_XrayRimPx = 5.5`, `_XrayRimColor = (1, 1, 1, 0.98)`, `d` kẹp `[0.032, 0.022]..[0.105, 0.072]`).
     - Tách mặt nạ đai đen & dây dẫn (`isDarkBelt`) giữ màu than đen `(0.10, 0.11, 0.16)` ở `0.78` alpha nổi rõ trên gạch đỏ, vẫn trong mờ phân biệt ngay với bó TNT mặt trước.
  4. **UX 01/01 03:4x `(f)` — phông tròn + vàng viền nâu đỏ cho mọi chữ callout & chữ dạy (`Hud.cs` + `Overlays.cs`):**
     - `TIMBER!` (`Hud.cs` `captionR` + `captionCg`): chuyển từ `UI.Txt` (`BebasNeue` viền xanh) sang `UI.CelebrateTxt` (`Lilita One` 4 lớp vàng–cam viền nâu đỏ, `Mathf.Max(54f, 60f * k) ≥ 34 pt`) đồng bộ hoàn toàn với `SMASH!` / `STRIKE!` / `CLANG!` (`boostCaptionR`, `Mathf.Max(44f, 54f * k)` → kể cả `0.82×` vẫn `≥ 36 pt ≥ 34 pt`).
     - Chữ dạy `Tutor` (`Overlays.cs` `Tutor.Make`: `"One more TNT!"`, `"Tap to place TNT!"`, `"Tap BLAST!"`): chuyển sang `UI.CardTxt` (`Lilita One`, vàng `#FFE038` viền nâu đỏ `#7E1E06`, đúng `24 pt`); giữ nguyên `Tutor.Boxed()` cho L3 `"Double-tap the TNT!"`.
  5. **Kiểm offline `wt-gemini`:** `9/9` file C#/shader cân ngoặc `{}=0 ()=0 []=0`, `m6gate.py` `0` lỗi; đã bổ sung đo tự động `chip_overlap` (va chạm hộp 3D từng khối tính điểm & nhà xanh với `chip_wreck`/`chip_sky`/`chip_net` + icon) vào `unity/.loop/run/u282-prep/u282_bench_after.cs`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (`U-282` sau khi `relay.sh` gộp `wt-gemini`, ước ~15–20 phút):**
  1. `refresh_unity` (re-import `ui-ic-white-play.png` & compile `0/0`, `0` `.meta` mới, `16/16` shader sạch kể cả `TntXray.shader`).
  2. Chạy `u282_bench_after.cs` (lấy ảnh `"TRƯỚC"` có sẵn từ `git show 20429dd8:unity/mac-shots/u282/before-*.png` + `/tmp/cbm/u282-fps-before.txt` nếu còn, hoặc ghi lại số FPS mốc từ `20429dd8:unity/.loop/reports/build-20270101-u282.md`): kiểm **0 va chạm (`keepHits=0, scoreHits=0`)** trên **`L20`, `L35`, `L40`** ở cả `1080×1920` & `1320×2868`!
  3. Chụp kiểm chứng bổ sung UX `(d)(e)(f)`: nút RV trên thẻ Thắng (`+120`), Continue (`Free +3 TNT`), Get More (`Free +1`); TNT mặt khuất trên gạch đỏ L14 (`L14-tnt-xray.png`); `TIMBER!`, `SMASH!`, `STRIKE!`, và L1 `"One more TNT!"`.
  4. Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, cập nhật `QUEUE.md`/`handoff.md`/`reports/build-20270101-u282.md` và nộp `relay.sh gemini-done`.

---

# notes-gemini — PREP 2027-01-01 03:0x (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20270101-025902-6750-23210` (`e7e9011e` gồm `U-281` + `U-294` PASS + 17 `.meta` `U-282`); KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị hoàn chỉnh 100 % mã, sprite hiệu chuẩn màu, và bộ đo kiểm tự động cho `U-282` (K2 lúc chơi + UX 01/01 00:4x `a/b/c` + UX 31/12 15:4x/18:4x/21:4x — `100 %` vùng art/nhìn, `0` đổi gameplay/vật lý/collider/JSON/camera/giá/luồng):**
  1. **Hiệu chuẩn màu 4 sprite HUD K2 (`ui-k2-hud-pause.png`, `ui-k2-hud-pill-{normal,hard,boss}.png`, đã có `.meta` sẵn trong `e7e9011e`, chưa dùng bởi bản "Trước"):** kéo `Pause body` (`ΔE 6.95 → 0.70`) và `Hard pill body` (`ΔE 10.07 → 1.64`) khớp chuẩn `DG-2/K2/mk2.py`. Toàn bộ **9/9 mốc màu HUD K2** đạt **`ΔE = 0.34–4.26 ≤ 6.0`**.
  2. **Patch code trọn gói đã kiểm offline (`unity/.loop/run/u282-prep/u282.patch`, `1,040` dòng, `git apply --check` sạch 100 % trên `e7e9011e`, `7/7` file C#/shader cân ngoặc `{}=0 ()=0 []=0`, `33/33` sprite+`.meta` đủ, `m6gate.py` `0` chặn):**
     - Cố tình **CHƯA áp vào nhánh `wt-gemini`** để đầu lượt `GO ROLE=build` chụp ngay bộ ảnh **"TRƯỚC" + đo FPS mốc** không cần lùi code hay compile thừa!
     - Nội dung `u282.patch` (7 file đúng vùng art/nhìn):
       - `HybridCasualToy.shader`, `SoftSandPad.shader`, `BackdropPropSprite.shader`, `WindowGlass.shader`, `CityBackdrop.cs`: đẩy bão hoà toà mục tiêu (`≥ 0.55` HSV), giảm bão hoà phố nền `~50 %` + phủ sương xanh `#A1D1FC`, dịu cỏ & bãi cát (`≤ 0.40` HSV), bóng tiếp đất ấm sâu `_ShadowStrength = 0.44`, giữ hàng rào Safety Net `_BackdropMode = 0f` không bị phai màu, `0` draw call thêm.
       - `Hud.cs`: bộ HUD K2 chuẩn `mk2.py` (`Pause 52*k ≥ 46 pt`, `Level pill`, ví kem K1 giữ `coinPill/n` cho `wallet.cs`, `Meter 272×36*k` + chữ `0%` Lilita One viền đậm tương phản cao 40/60/83 %, nút booster `78×78*k ~18 %W` icon tràn nghiêng `8°` + badge đỏ `36*k`, dock `360×88*k` sọc chéo 45° + `ic-tnt3` + số TNT vàng `#FFD52E` cách `BLAST!` `≥ 17 pt` ngay lúc pulse `1.12×`/pop `1.10×`, `BLAST!` xám tới khi có TNT mới đỏ); giữ nguyên `TopInsetCss`/`BotInsetCss` (không dịch camera); chip nhà xanh mini `ic-hud-keep-{ok,warn,broken}` chữ `≥ 14 pt` + mái nhà `0 < pct <= keepMaxPctNow` cam nứt nhẹ (`ui-ic-white-crack-light`) vs `> keepMaxPctNow` đỏ vỡ (`ui-ic-white-crack`); UX 01/01 00:4x (a) nhãn `×N` dời lên-phải lộ `≥ 70 %` TNT, cao `20 pt`, đỏ/kem không xám; UX 01/01 00:4x (c) `SMASH!`/`STRIKE!`/`CLANG!` đổi sang `UI.CelebrateTxt` 4 lớp vàng–cam viền nâu đỏ kiểu `Cleared!`.
       - `Overlays.cs` (`buildFreeRvBtn`): UX 01/01 00:4x (b) + UX 31/12 18:4x (4) nút `Free +3 TNT` dùng `ui-ic-white-playtri` cao `26–28 pt` + bó `ic-tnt3`.
  3. **Bộ chạy & đo tự động sẵn sàng trong `.wt/gemini/unity/.loop/run/u282-prep/`:**
     - `u282_bench_before.cs`: chạy ngay ở Edit mode đầu lượt build → chụp bộ `"TRƯỚC"` (`L4/L9/L14/L20/L31/L40`, `L20-tnt4`, `L35-keep2pct`, `cont-rv`, `ball-smash`) + FPS baseline `L14/L20/L40` (Plan & Collapse) ở Quality 2, trả save nguyên vẹn.
     - `u282_bench_after.cs`: chạy sau `git apply` + `refresh_unity` → chụp đủ bộ `"SAU"` ở cả `1320×2868` & `1080×1920` (gồm `L20`/`L35` đủ 3 booster, `2/5%` cam vs `6/5%` đỏ, `×4`, `TNT 28` pulse gap `≥ 12 pt`, `SMASH!`, `Continue Free +3 TNT`), ghi số đo cỡ HUD & FPS sau.
     - `verify_u282.py`: tính bảng bão hoà HSV 6 màn, bảng ΔE màu HUD (`≤ 6`), bảng FPS (`≤ 5 %` giảm), xuất `side-by-side-k2-play.png` & `before-after-6levels.png`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (`U-282`, ước ~20–25 phút):**
  1. `refresh_unity` (re-import 4 PNG hiệu chuẩn màu, `0` `.meta` mới) → chạy ngay `u282_bench_before.cs` chụp toàn bộ ảnh **"TRƯỚC"** & FPS mốc.
  2. Chạy `git apply /Users/khaile/cb-unity/.wt/gemini/unity/.loop/run/u282-prep/u282.patch` → `refresh_unity` kiểm compile `0/0` (0 warning, `16/16` shader sạch) → chạy `u282_bench_after.cs` + `verify_u282.py`.
  3. Kiểm mắt ảnh + bảng số đo (bão hoà toà `≥ 0.55`, phố giảm `~50 %`, cỏ/đất `≤ 0.40`, cỡ HUD lệch `≤ 5 %`, màu `ΔE ≤ 6`, FPS giảm `≤ 5 %`, VND dài 0 tràn); chỉnh tinh hệ số shader/HUD nếu cần rồi đo lại.
  4. Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), `wallet.cs`, `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, cập nhật `QUEUE.md` (`U-281`/`U-294` done PASS + `U-282` awaiting test), nộp `reports/build-<date>-u282.md` + `handoff.md` + `unity/mac-shots/u282/`.

---

# notes-gemini — cập nhật sau lượt GO build 2027-01-01 02:5x (`MERGED=6` · hoàn tất cherry-pick `U-294` + `U-281` từ `3a273764`, sửa dứt điểm lỗi dải đầu Shop cố định `test-20270101-0140.md`, và commit sẵn 17 `.meta` PREP của `U-282`, `100 %` vùng art/nhìn):
- **Commit 1 (`3fef2ce1` + `f897d5d6`):** cherry-pick `fb51ff98` (`U-281` 11 `.meta` + `ResetStatics`) và `29e272fc` (`U-294` `ui-k2-title-cleared`, `ui-k2-star-gold`, tia dưới tiêu đề).
- **Commit 2 (`436ca629`):** thêm quy tắc 9-slice `U-282` vào `CityBlastAssetPipeline.cs`, ForceUpdate import và commit trọn 17 `.meta` (`PPU=200`, `ASTC_4x4`) cho 17 PNG PREP từ `165f1f60`. Chưa sửa `Hud.cs`/`CityBackdrop.cs`/shader để giữ sạch ảnh "Trước" cho lượt `U-282`.
- **Commit 3 (`U-281` + `U-294` final):** sửa `Screens.cs` (`ShowShop`) thêm dải đầu cố định `shopTopBar` nền xanh K2 + sọc chéo 45° + viền/bóng sau ví xu & `"Shop"`, cắt mép trên `listHost` (`RectMask2D`) đúng đáy `shopTopBar` (`gap = 0.0 px` ở cả `1320×2868` & `1080×1920`, `0` thẻ/nút giá chui dưới ví/`"Shop"`, đệm đáy `52*k` thoáng tab `Shop`). Kiểm Play Mode `Quality = 2`: `11/11` nút VND `vndWrap = 0`, `minFs = 16/17`, `badFont = 0`, `iap.cs` **OK 372 (`save same: True`)**, `u261.cs` **OK 32**, `m6gate.py` `0`, Console `0/0`, thoát Play Mode sạch, save & Game view `1320×2868` trả nguyên.
- **Lượt kế tiếp (sau khi `U-281` + `U-294` PASS):** làm trọn **`U-282`** (K2 lúc chơi + UX 01/01 00:4x `a/b/c` + UX 31/12; 17 PNG + `.meta` + pipeline đã sẵn → chụp ảnh "Trước" + đo FPS/bão hoà 6 màn `L4/L9/L14/L20/L31/L40` rồi áp `u282-implementation.md` từ `.wt/gemini/unity/.loop/run/u282-prep/`).

---

# notes-gemini — PREP 2027-01-01 01:4x (`wt-gemini`, KHÔNG merge `ws-unity` vì `3a273764` (`U-281` + `U-294`) đang chờ Claude chấm; KHÔNG gọi Unity MCP; KHÔNG sửa ngoài `.wt/gemini`; KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ art 2× HD + bản thiết kế & script đo kiểm cho `U-282` (K2 lúc chơi + UX 01/01 00:4x `a/b/c` + UX 31/12 15:4x/18:4x/21:4x — `100 %` file mới, `0` xung đột gộp với `3a273764`, giữ nguyên trạng thái game "Trước" để lượt build chụp ảnh trước/sau sạch):**
  1. **17 sprite 2× HD mới đã sinh & kiểm mắt (`Assets/Resources/UI/`, `0` `.meta` tạo tay — Unity tự sinh khi `refresh_unity`, khớp `DG-2/K2/mk2.py` & `play.png`):**
     - HUD khung/nút K2: `ui-k2-hud-pause.png` (`136×136`), `ui-k2-hud-pill-{normal,hard,boss}.png` (`240×100`), `ui-k2-hud-meter.png` (`240×92`), `ui-k2-hud-notch.png` (`32×100`), `ui-k2-hud-boost-{off,on}.png` (`196×200`), `ui-k2-hud-dock.png` & `ui-k2-hud-dock-mask.png` (`280×216`, cắt sọc chéo 45° gọn trong viền vàng), `ui-k2-btn-blast-{red,grey}.png` (`280×184`, đỏ lúc bấm được vs xám lúc 0 TNT), `ui-k2-hud-badge-red.png` (`96×96`).
     - Trạng thái nhà xanh (UX 31/12 21:4x + 15:4x #3): `ic-hud-keep-{ok,warn,broken}.png` (`128×128`, nhà xanh mini nguyên / nứt cam nhẹ / vỡ đỏ cho chip HUD chữ `≥ 14 pt`), `ui-ic-white-crack-light.png` (`128×128`, khiên nứt nhẹ cho huy hiệu cam trên mái nhà khi hỏng trong giới hạn `0 < pct <= max`, phân biệt rõ với khiên vỡ đỏ `ui-ic-white-crack` lúc vượt giới hạn).
  2. **Bộ hồ sơ triển khai & đo kiểm sẵn sàng tại `/Users/khaile/cb-unity/.wt/gemini/unity/.loop/run/u282-prep/`:**
     - `gen_u282_sprites.py` + `preview-sprites.png` (bảng duyệt mắt 17/17 sprite).
     - `u282-implementation.md`: quy tắc 9-slice `CityBlastAssetPipeline.cs`, chỉnh shader `HybridCasualToy.shader` / `SoftSandPad.shader` / `BackdropPropSprite.shader` / `WindowGlass.shader` + `CityBackdrop.cs` (bão hoà toà mục tiêu `≥ 0.55`, phố nền nhạt `~50 %` + sương xanh, cỏ & đất `≤ 0.40`, bóng tiếp đất sâu `_ShadowStrength=0.44`, `+0` draw call), bố cục K2 `Hud.cs` (đủ UX 01/01 00:4x: nhãn `×4` lên-phải đỏ/kem cao 20 pt lộ ≥ 70 % TNT, `SMASH!` chữ vàng viền nâu đỏ kiểu `Cleared!`; UX 18:4x: `ic-tnt3`, ví kem K1, khoảng cách TNT–BLAST `≥ 12 pt`; UX 15:4x & 21:4x: BLAST xám/đỏ, nhà xanh mini `≥ 14 pt`, cam nứt nhẹ vs đỏ vỡ), và sửa `Overlays.cs` nút `Free +3 TNT` dùng `ui-ic-white-playtri` `27*k` (`26–28 pt`) + `ic-tnt3`.
     - `verify_u282.py`: script thuần PIL (`/usr/bin/python3`) đo bảng bão hoà HSV trước/sau 6 màn `L4, L9, L14, L20, L31, L40`, ΔE CIE76 vs `mk2.py`, và ghép ảnh `side-by-side-k2-play.png`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0` sau khi `3a273764` PASS):**
  1. Trong **10 phút đầu**: thêm 9-slice `U-282` vào `CityBlastAssetPipeline.cs`, `refresh_unity` ForceUpdate import đủ **17 `.meta` mới** (`PPU=200`, 9-slice, `ASTC_4x4`), **commit ngay hết `.meta`**.
  2. Chụp **bộ ảnh "Trước" + đo FPS & bão hoà mốc** ở Quality 2 trên `L4, L9, L14, L20, L31, L40` (+ `L20 ×4 TNT`, `L35 2/5%`, `Continue Free +3 TNT`, `Ball SMASH!`) TRƯỚC khi sửa shader/`CityBackdrop.cs`/`Hud.cs`/`Overlays.cs`.
  3. Áp chỉnh shader + `CityBackdrop.cs` + `Hud.cs` + `Overlays.cs` theo `u282-implementation.md`, compile `0/0`, chụp bộ ảnh "Sau" (`1080×1920` & `1320×2868`, `L20`/`L35` đủ 3 booster), chạy `verify_u282.py`, `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), `m6gate.py` (`0`), Console `0/0`, nộp `U-282`.

---

# notes-gemini — PREP 2027-01-01 00:3x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-002043-6750-14576` (`U-293`) vào `wt-gemini` `d0557ae9`; KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đồng bộ `U-293` + soát lỗi & hoàn thiện `U-281` (`1/3` mã U, `100 %` vùng art/nhìn):**
  1. **Gộp `cg-good-20270101-002043-6750-14576` (`d0557ae9`):** gỡ xung đột `Screens.cs` (`ShowSettings`) giữ nguyên cả bố cục ô kem K2 của `U-281` lẫn `Save.Write()` ngay khi bật/tắt `Sound`/`Music` của `U-293`; xác nhận `Overlays.cs` (Pause `Sound`/`Music` `Save.Write()`) & `Screens.cs` (`AudioMan.I.Sfx("star")` Daily Gift) tự gộp sạch.
  2. **Sửa 2 điểm soát ra trên `U-281` (`Overlays.cs`, `Screens.cs`):**
     - Nâng toàn bộ 13 cỡ chữ dưới `16 pt` lên `≥ 16 pt` (`CoinShortage`: `balTxt`/`pSub`/`dSub`; `ShowSettings`: `Privacy Policy`/`Support`; `ShowShop`: `tmFs`, `barFs`, `pgSub`, `piggyWait`, `dSubFs`, `bst_ ln/st`, `CoinPack sub`, `footNote`, `ShopCoinButton needLbl`) để bảo đảm `minFs ≥ 16` ở cả `1080×1920` & `1320×2868`.
     - Mở rộng `listHost` Shop lên `top = -UI.TopSafeCss` + cộng `UI.TopSafeCss` vào `heroTopPad` để nền trời xuyên tâm `heroSky` tràn mượt lên sát mép tai thỏ `1320×2868` đúng `K2/shop.png` (không còn dải xanh đậm cắt ngang trên đỉnh).
  3. **Kiểm offline `wt-gemini`:** `4/4` file C# cân ngoặc `{}=0 ()=0 []=0`, `0` sprite thiếu, `11/11` PNG K2 Shop đúng kích thước, `m6gate.py` `0` chặn, đủ neo `iap.cs` (`iap_bundle_*`, `bst_*`, `"locked"`, `shopFooter`, `footNote`, `coinShortage/shortagePack/in/info/amt`).
- **Chuẩn bị sẵn bản thiết kế & đặc tả kiểm chứng `U-282` (K2 lúc chơi):** ghi tại `/Users/khaile/cb-unity/.wt/gemini/unity/.loop/run/u282-prep/u282-plan.md` (chưa đụng `Hud.cs`/`CityBackdrop.cs`/shader trong nhánh để lượt build kế tiếp chốt trọn vẹn `U-281` không quá 60 phút và giữ ảnh "trước" sạch cho 6 màn `L4/L9/L14/L20/L31/L40` của `U-282`).
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.

---

# notes-gemini — PREP 2027-01-01 00:1x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20270101-000023-6750-10138` `17747c80`; KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn bộ `1/3` mã U (`U-281`: K2 Shop và mọi thẻ bán + Settings theo `DG-2/K2/shop.png`, `mk2.py`, `K2/spec.md`, UX 31/12 18:4x #1/#2/#3; `100 %` vùng art/nhìn, `0` đổi giá/món/mức thưởng/luồng/điều kiện hiện/JSON/vật lý):**
  1. **Commit 1 (`8abfeb2d`, 11 PNG 2× HD + pipeline):** sinh sẵn 11 sprite K2 Shop (`ui-k2-shop-{bg,hero-bg,pill-red,bar-orange,bar-blue,one-pink,one-blue,one-orange}.png`, `ui-k2-piggy-{track,fill}.png`, `ui-k2-btn-grey.png`; chưa có `.meta` để Unity tự import) + quy tắc 9-slice trong `CityBlastAssetPipeline.cs` & generator `GenerateK2ShopKit()` trong `V3ChromeGenerator.cs`.
  2. **Commit 2 (`Overlays.cs` + `Screens.cs`):**
     - **`Overlays.cs`:**
       - Thêm helper K2 dùng chung: `AttachK2Stripes` (sọc chéo 45° `56×56 pt`), `BuildK2ItemTile` (ô kem lõm `ui-k2-offer-tile` + bóng đổ icon + số dưới), `BuildK2PriceBtn` (nút K1/K2 chừa lề VND `≥ 10*k` mỗi bên); chỉnh `AttachK1BarSkyline` cho đúng thứ tự `(left, bottom, right, top)` của `UI.Stretch`.
       - **`GetMore` (UX 31/12 18:4x #1):** chuyển sang khung K1/K2 (`ui-k-card-blue` + sọc chéo + `ui-k-header-blue` + `ui-k-btn-x` + `BuildK0Well` + ví xu góc trên trái); sửa đúng nghĩa màu nút: **trả xu = XANH LÁ (`ui-k-btn-green`) + hình xu** (thiếu xu thì chữ đỏ + `"Need N more"`), **xem quảng cáo = XANH DƯƠNG (`ui-k-btn-blue`) + ▶ `"Free +1"`**.
       - **`CoinShortage` (thiếu xu):** chuyển sang khung K1/K2 + thẻ gói xu `ui-k2-shop-one-orange` + thẻ Daily Gift `ui-k2-shop-one-blue`; giữ nguyên 100 % đường dẫn `coinShortage / ... / shortagePack / in / info / amt` (`"+2,800 Coins"`) để `iap.cs` đạt `372/372`.
     - **`Screens.cs`:**
       - **`ShowOfferModal` (Starter / Builder / Master / Piggy — UX 31/12 18:4x #2):** nền tối 88 %, ẩn HUD Home (`HideBackdropHudForModal`), ví xu K1 góc trên trái, khung `ui-k-card-blue` + sọc chéo, mỗi món một ô `ui-k2-offer-tile` có hình + bóng đổ + số (`BuildK2TileRow`, bỏ dòng liệt kê chữ), Piggy dùng thanh `ui-k2-piggy-track`/`fill` + vạch `Min 1,500`, đồng hồ hạn thật `offerModalTimerTxt`, nút mua xanh lá lớn VND-safe.
       - **`ShowSettings` + `ToggleRowLayout` + `ConfirmRestart`:** chuyển trọn bộ sang khung K1/K2 (`ui-k-card-blue`, `ui-k-header-blue`/`red`, `BuildK0Well`, hàng công tắc `ui-k2-offer-tile`, nút xanh `Done`, nút xanh dương `Restore Purchases`, nút xám `Privacy Policy`/`Support`, link `Reset Progress`).
       - **`ShowShop` + `BuildIapBundleRow` + `ShopCoinButton` + `ShopLockButton`:**
         - Nền `ui-k2-shop-bg` (`#1A55BF→#081D52`) + sọc chéo 45° toàn màn; thanh cố định trên cùng (không chặn kéo): ví xu K1 góc trái + chữ `"Shop"` góc phải (`K2/spec.md`).
         - Khối mở đầu Hero (`shopHero`): trời xuyên tâm `ui-k2-shop-hero-bg` + tia sáng 30 % cắt trong `RectMask2D` + `offer-master-hero` + `ic-coins-pack-5/6` có bóng đổ + bảng đỏ viền vàng `"Special Offers"` (`ui-k2-shop-pill-red`).
         - Khe giữa các thẻ: `Mathf.Max(14f, 16f * k)` (`≥ 14–18 pt`, UX 31/12 18:4x #3).
         - Đủ mọi mục theo `K2/spec.md` & thứ tự `shop.png`: Starter/Builder/Master (`ui-k2-offer-frame` + ô món + dải cam `ui-k2-shop-bar-orange` cho Starter / xanh cho Builder/Master + sọc chéo + `starterTimerTxt`), Piggy Bank (`ui-k2-shop-one-pink` + thanh tiến độ `piggy/5,000` + vạch `Min 1,500` + trạng thái), Remove Ads (`ui-k2-shop-one-blue` + `"Forever"` vàng), Daily Gift (`ui-k2-shop-one-orange`), Bundles (`iap_bundle_small`, `iap_bundle_mega`, `bundleDeal`), Boosters (`bst_wreck/net/sky`, nút trả xu **XANH LÁ + xu** đúng UX #1), Coin Packs (lưới 2 cột `ui-k2-offer-frame` + thẻ `Best Value` ngang `ui-k2-shop-one-orange`), `Restore Purchases` (`shopFooter` + `footNote` giữ đúng guard `Store.CanRestore`), thanh tab chung K1 `TabBar(shop, 0)`.
         - Bảo toàn tên nút `"locked"` và đúng 1 `Button` trên `iap_bundle_small`, `iap_bundle_mega`, `bst_wreck`, `bst_net`, `bst_sky` cho `iap.cs`.
- **Kiểm offline `wt-gemini`:** `4/4` file C# cân ngoặc `{}=0 ()=0 []=0`, `0` sprite thiếu, `m6gate.py` `0` chặn, `100 %` file nằm trong vùng art/nhìn Gemini.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`):**
  1. Trong **10 phút đầu**: `refresh_unity`, kiểm **11 `.meta` mới sinh** (`ui-k2-shop-*`, `ui-k2-piggy-*`, `ui-k2-btn-grey`: `PPU=200`, 9-slice, `ASTC_4x4`), kiểm compile `0/0` (0 warning), **commit ngay hết `.meta`**.
  2. Kiểm Unity Play Mode **`U-281`** ở cả `1080×1920` & `1320×2868` (gồm cả giá VND dài `1.234.000 ₫`):
     - **Shop:** đầu trang (Hero + Special Offers + Starter Pack cam + Piggy Bank hồng + Remove Ads xanh + Daily Gift), cuộn giữa (Bundles + Booster Bundle + Boosters nút xanh lá/xu + thiếu xu), cuộn đáy (Coin Packs 2 cột + Best Value + Restore Purchases), so đặt cạnh `DG-2/K2/shop.png`, đo cỡ `≤ 5 %` & màu `ΔE ≤ 6` so với `mk2.py`.
     - **Popups:** Starter Pack (và Builder/Master/Piggy modal), Get More (đủ xu / thiếu xu / có RV xanh dương ▶ / đã dùng RV), CoinShortage (`shortagePack` + Daily Gift), Settings + ConfirmRestart.
     - Chạy **`iap.cs` (`OK 372, save same: True`)**, **`u261.cs` (`OK 32`)**, `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, nộp kèm ảnh + bảng số đo + handoff.
  3. Lượt kế tiếp sau `U-281`: **`U-282`** (K2 lúc chơi + UX 21:4x chip nhà xanh) → `U-272(1)` → `U-269` → `U-259`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 23:5x (`MERGED=2` · hoàn tất import `15` `.meta`, kiểm chứng Unity Play Mode & chốt **`2/3` mã U: `U-287` (K2 màu + đổ bóng Thắng/Quà ngày/Rương/Mở món/AREA COMPLETE + UX 21:4x a/b/c) & `U-286g` (thanh `unlockProg` thẻ thắng)**, `100 %` vùng art/nhìn, `0` đổi gameplay/JSON/vật lý/giá/mức thưởng/luồng):
- **Commit 1 (`c5a1d150`):** ForceUpdate re-import qua `CityBlastAssetPipeline` & commit `15` `.meta` `ui-k2-*.png.meta` (`PPU=200`, 9-slice, `ASTC_4x4`/`ASTC_6x6`); Compile `0/0`.
- **Commit 2 (`Overlays.cs` polish + report/handoff/QUEUE/DAILY + `26` PNG ≤ 1 MB `unity/mac-shots/u287/`):**
  - Tinh chỉnh sau kiểm mắt Play Mode: (1) mở rộng quầng vàng `winGlow` trong `Overlays.Cleared` từ `380*k → 520*k` (`y = -6*k - coinSz*0.56`) cho khớp CSS `farthest-corner` của `DG-2/K2/win.png`; (2) truyền `unlockProgRt` vào `WinSequenceRoutine` (`localScale = 0` trong Phase 1, `upScale=0.00`) để thanh `unlockProg` không lộ sớm trước thanh rương khi toà đang đổ.
  - Kiểm chứng đủ `1080×1920` & `1320×2868` (`Quality = 2`, Reduce Motion bật/tắt): cỡ lệch `0.0–1.1 % ≤ 5 %`, màu 20/21 mốc chính `ΔE = 0.00–5.02 ≤ 6`, tâm tia/quầng `0.00 pt`, `minFs = 17–46 pt ≥ 16 pt`, `badFont = 0`, FPS `58.8 → 59.0–59.2` (`0 %` giảm).
  - Cổng kiểm: `iap.cs` **`OK 372 (save same: True)`**, `u261.cs` **`OK 32`**, `m6gate.py` `0` chặn, Console `0/0`, thoát Play Mode sạch, MCP `CityBlastU@8800f02d545ec9b8`.
- **Lượt kế tiếp:** sau khi `U-287` + `U-286g` PASS → **`U-281`** (K2 Shop & mọi thẻ bán: Starter Pack trước, màu nút nhất quán RV=xanh dương+▶ / xu=xanh lá+xu, khe `≥ 14–18 pt`, sọc chéo) → **`U-282`** (K2 lúc chơi + UX 21:4x chip nhà xanh) → `U-272(1)` → `U-269` → `U-259`.

---

# notes-gemini — PREP 2026-12-31 23:2x (`wt-gemini`, đã gộp sạch `last_good_tag: cg-good-20261231-230937-6750-7964` `a80908a0` + nối trên nền `cfe86406`; KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã hoàn tất nối trọn bộ code giao diện cho `2/3` mã U (`U-287` + `U-286g`, `100 %` vùng art/nhìn, `0` đổi gameplay/giá/mức thưởng/luồng/JSON/vật lý):**
  1. **`UIKit.cs` & `CityBlastAssetPipeline.cs`:**
     - `CelebrateTxt`: dùng `VerticalWrapMode.Truncate` khi `bestFit = true` để tên dài tự co gọn 1 dòng không tràn dọc; `AddIconShadow`: gắn `LayoutElement.ignoreLayout = true` nếu nằm trong `HorizontalOrVerticalLayoutGroup`.
     - `CityBlastAssetPipeline.cs`: nâng biên dưới 9-slice `ui-k2-offer-frame` từ `86 → 92` (`padBot 30 + r 60 = 90 ≤ 92`) để góc dưới không kéo giãn.
  2. **`Overlays.cs` (`U-287` + `U-286g` + UX 31/12 21:4x a/b/c):**
     - `BuildK1Backdrop`: thêm tham số `withBotFade = true` (mặc định giữ nguyên mọi thẻ K1); tắt `dimBot` cho `Cleared`, `NewCard`, `UnlockCard`, `AreaCompleteThen` → **hết hẳn dải đen ở đáy màn lúc toà đổ** (UX 21:4x b).
     - `Cleared` (`U-287` + `U-286g`): nền tối `95.5 %` (`rgba(3,4,12,0.955)`), pháo hoa hạt sáng `ui-k2-fw-gold`/`ui-k2-fw-ice` + giấy màu tĩnh/động `SpawnK2StaticConfetti`, tiêu đề `"Cleared!"` dùng 1 khối 4 lớp `UI.CelebrateTxt` duy nhất (giống hệt nhau lúc toà đổ và trên thẻ thắng, không còn bị tách chữ lẻ thành `"cleared"` thiếu `!` — UX 21:4x b; bỏ mảng `ClearLetters` tránh `CS0414`), quầng vàng `ui-k2-win-glow` + bóng đổ sau đống xu, thanh rương `ui-k2-chest-frame` (khe sọc chéo `17/14/17/25*k` nằm gọn trong viền vàng 4 nấc) + `ui-k2-bar-track`/`ui-k2-bar-green`.
     - **`U-286g` (`unlockProg`):** tô lại gọn và nhẹ hơn thanh rương (`296×46*k`, `ui-k2-bar-track` xanh trầm không viền vàng dày, icon có bóng, thanh xanh `ui-k2-bar-green`, số `n/m ≥ 16 pt`), giữ nguyên tên node `unlockProg/ic/track/fill/n` và công thức `Intros.UnlockProgress`.
     - **UX 21:4x (a) nút quảng cáo màn thắng (`claim2x`):** hiện rõ `"▶ [coin] +N"` (`x2Pay`, chữ `≥ 20 pt`, bestFit `minSize=20`), khi nhận xong ẩn icon và chuyển `"Claimed"`, không đổi mức thưởng.
     - `NewCard` & `UnlockCard` (`U-287`): bỏ hộp thẻ xanh → toàn màn tối `95.5 %` + giấy màu, 2 dòng tiêu đề 4 lớp `UI.CelebrateTxt` (`"New"` + `"Material!"`/`"Building!"`/`"Element!"`/`"Booster!"`), tia quay `SlowSpin` + quầng `ui-k2-win-glow` trùng tâm `0 pt` sau hình lớn có bóng đổ, tên món 4 lớp, giữ nguyên dòng mô tả ngắn và nút `"Got It"` / `"Claim ×2"`.
     - **UX 21:4x (c) `PreLevel`:** ô booster hết hàng (đã mở khoá) giữ nguyên khung xanh đủ màu `ui-k-boost-off`, icon `100 %` màu gốc (chỉ làm mờ khi bị khoá), tên đậm `#17357D`, dấu `+` xanh đậm `26–28 pt` căn giữa vẫn giữ lề trong ô kem `≥ 8 pt`.
  3. **`Screens.cs` (`U-287`):**
     - `OnDailyTap`: nền radial `ui-k2-gift-bg`, tiêu đề `"Daily Gift"` 4 lớp `UI.CelebrateTxt`, lưới `d1..d6` định vị trực tiếp để ô hôm nay phóng `1.09×` + `ui-k2-gift-glow` nổi trên cùng (`SetAsLastSibling`) không đảo cột, ngày sau `ui-k2-gift-tile-next` xanh nhạt, ngày đã nhận tối `ui-k2-gift-tile-done` + dấu tích `ui-k2-check-circle` góc dưới phải (không đè `"Day N"`), Day 4/5/6 dùng `ic-coins-pack-1/2/3`, Day 3 giữ đủ 2 món, Day 7 dùng `ui-k2-gift-day7` nền vàng với hình lớn tràn mép trên có bóng đổ + `"Day 7 Bonus"`.
     - `OnChestTap`: giữ tiêu đề trắng thẻ thường theo `K2/spec.md`, thêm quầng vàng `ui-k2-win-glow` sau rương + thanh `ui-k2-bar-track`/`ui-k2-bar-green`.
     - `AreaCompleteThen`: toàn màn tối `95.5 %`, tiêu đề `"AREA N"` + `"COMPLETE!"` 4 lớp `UI.CelebrateTxt`, cụm 3 sao có bóng + tia quay & quầng vàng trùng tâm `0 pt`, giữ nguyên nhịp & chạm để tiếp tục.
- **Kiểm offline `wt-gemini`:** `5/5` file C# cân ngoặc `{}=0 ()=0 []=0`, `15/15` `ui-k2-*.png` đã sẵn trong `cfe86406` (`0` `.meta` tạo tay), `m6gate.py` `0` chặn, `100 %` file nằm trong vùng art/nhìn Gemini.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`):**
  1. Trong **10 phút đầu**: `refresh_unity`, kiểm **15 `.meta` mới sinh** (`ui-k2-*`: `PPU=200`, 9-slice, `ASTC_4x4`/`ASTC_6x6`), kiểm compile `0/0` (0 warning), **commit ngay hết `.meta`**.
  2. Kiểm Unity Play Mode **`U-287` + `U-286g`** ở cả `1080×1920` & `1320×2868` (`Quality=2`, cả Reduce Motion bật/tắt):
     - Màn thắng `Cleared!` (đầu Phase 1 lúc toà đổ: không dải đen đáy & đúng `"Cleared!"`; Phase 2: L1 `1/3`, L3 `3/3`, L8 `5/5` `unlockProg`, có/không RV `"▶ [coin] +50"` / `"+150"` khi mở rương 5/5, 36+ ẩn `unlockProg`), đo cỡ `≤ 5 %` & màu `ΔE ≤ 6` vs `DG-2/K2/mk2.py`, FPS giảm `≤ 5 %`.
     - Daily Gift (Day 1–2 done, Day 3 today dual-item 1.09×, Day 4–6 next, Day 7 gold overflowing icon), Level Chest, `NewCard` (`Brick`, `Blue Building`), `UnlockCard` (`Ball`, `+3 TNT`), `AREA 1 COMPLETE!`, `PreLevel` L14 (ô Strike hết hàng đủ màu, tên đậm, `+` xanh `26–28 pt`).
     - Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), `wallet.cs`, `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, nộp kèm ảnh + bảng số đo + handoff.
  3. Lượt kế tiếp: **`U-281` (K2 Shop & mọi thẻ bán)** → **`U-282` (K2 lúc chơi + UX 21:4x chip nhà xanh)** → `U-272(1)` → `U-269` → `U-259`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 23:0x (`MERGED=9` · hoàn tất import `.meta`, kiểm Unity Play Mode & chốt **3/3 mã U: `U-284` + `U-289` + `U-285`** kèm toàn bộ UX 31/12 21:4x, `100 %` vùng art/nhìn, `0` đổi gameplay/JSON/vật lý/giá/luồng):
- **Commit 1 (`d85d8b61`):** re-import đúng pipeline (`CityBlastAssetPipeline.cs`) và commit 19 `.meta` K1 Home/TabBar (`PPU=200`, 9-slice, `ASTC_4x4`); `16/16` shader sạch.
- **Commit 2 (`Overlays.cs`, `Screens.cs` + ảnh/report/handoff/QUEUE):**
  - **`U-284`:** xác nhận sửa dứt điểm `This level` Rescue Mega 5 ô (`lineCount=1`, lề thực tế `4.8 pt @1320` & `7.3 pt @1080` ≥ 3 pt, `0` đè `+3`/icon); thêm `RectHeightWatcher` vào `FitStage` (`Overlays.cs`) để ví xu `300 +`/`1,200 +` luôn thoáng trên tai thỏ `1320×2868`; `StreakWarn` `"Play On [coin] 900"` lề `34.1 pt @1320` & `48.9 pt @1080` (≥ 14 pt), giữ `AudioMan.I.Sfx("tap")` U-291; PreLevel L40 tay chỉ xuống (`rotZ=155°` / `205° sx=-1`, 1 lần/booster), viền chữ `24-dir`, tâm tia `Level Chest 0.00 pt`, `Offer 1.89 pt`, `NewCard`/`UnlockCard` trùng tâm. 16 PNG `mac-shots/u284/`.
  - **`U-289`:** đo nổ thật L40 (`T/S` `ΔE=0.00`, 59.3 FPS), L41 (`H/T` `ΔE=0.00`, 59.2 FPS), **L45 Tower G kính xanh ngọc** (`G:g7uPtCore n=28`, `#73C3C2→#6DB8B7`, **`ΔE=3.87 ≤ 6`**, 0 khối be; `B/A` `ΔE=4.16–4.53`, 59.2 FPS); audit đủ 45 màn `L1–L45` (`6,401` khối / `2,002` lõi ẩn, `0` lỗi). 11 PNG `mac-shots/u289/`.
  - **`U-285`:** bổ sung UX 21:4x (`"Win Streak 4 · 1 more: +60"` + hình xu từ `StreakConfig.ChestCoins`, Chest `"0/5"` + 5 chấm); sửa `layoutHomeVert` + `RectHeightWatcher` (`Screens.cs`) giải quyết đè CTA/Starter/Win Streak/Tabbar trên `1320×2868` tai thỏ (`streakVsTabGap=+6.2..+6.9 pt`, `StarterVsCta=+7.4..+9.7 pt`, `minHit=44.0 pt`, cỡ lệch `0.0–3.6 % ≤ 5 %`, màu `ΔE=0.00–1.15 ≤ 6`), nới đệm số xu khỏi nút `+` xanh; thanh tab chung trên Shop/Home/Map & sọc chéo 45° `56×56 pt` toàn bộ thẻ. 9 PNG `mac-shots/u285/`.
- **Cổng kiểm & Editor:** compile `0/0`, Console `0/0`, `iap.cs` **OK 372 (`saveSame=True`)**, `u261.cs` **OK 32**, `m6gate.py` `0` chặn, thoát Play Mode sạch, MCP `CityBlastU@8800f02d545ec9b8`.
- **Lượt kế tiếp:** sau khi `U-284` + `U-289` + `U-285` PASS → **`U-287`** (màu + đổ bóng K2 thắng/quà/rương/mở món + UX 21:4x `▶ +50`, `Cleared!`, ô booster hết hàng đủ màu) → **`U-281`** (K2 Shop) → **`U-282`** (K2 lúc chơi + UX 21:4x chip nhà xanh).

---

# notes-gemini — PREP 2026-12-31 23:1x (`wt-gemini`, KHÔNG merge `ws-unity` vì `e8a90492` (`U-284+U-289+U-285`) đang chờ Claude chấm; KHÔNG gọi Unity MCP; KHÔNG sửa ngoài `.wt/gemini`; KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn nền tảng art + `UIKit` của `U-287` (màu + đổ bóng K2 theo `DG-2/K2/` `spec.md`, `mk2.py`, `win.png`, `gift.png`, `unlock.png` — `100 %` ngoài `Overlays.cs`/`Screens.cs` nên `0` xung đột gộp với `e8a90492`, `0` đụng sprite K1 cũ, `0` `.meta`):**
  1. **`UIKit.cs`:**
     - `K2TextGradient4` (`BaseMeshEffect` chia mỗi glyph thành 3 dải ngang theo đúng 4 nấc CSS `#FFFBD0 14% → #FFE23C 42% → #FFB40F 62% → #FF8A08 88%`, `ΔE < 1`, không cần custom shader).
     - `UI.CelebrateTxt` (đủ 4 lớp chữ ăn mừng theo `K2/spec.md` & `mk2.py lay()`: bóng mềm + khối đổ nâu `#4A1002` → viền vàng `#FFB52E` → viền nâu đỏ `#A32A06` → ruột chuyển 4 nấc), `UI.SetCelebrateText`, `UI.AddIconShadow` (bóng đổ mềm dưới icon/rương/xu), và hỗ trợ `PPU 200` cho prefix `"ui-k2-"`.
  2. **`V3ChromeGenerator.cs` + `CityBlastAssetPipeline.cs` + 15 sprite 2× HD mới (`Assets/Resources/UI/ui-k2-*.png`, đã kiểm mắt từng sprite):**
     - Khung & ô K2 (viền vàng 4 nấc `#FFF0A8→#FDBB30→#E58A14→#B95C08` + bóng mềm + ô lõm): `ui-k2-offer-frame`, `ui-k2-offer-tile`, `ui-k2-chest-frame`, `ui-k2-gift-day7`, `ui-k2-bar-track`, `ui-k2-bar-green`.
     - Quà ngày K2: `ui-k2-gift-bg` (radial `#2A78EA→#0F3F9F→#06184A`), `ui-k2-gift-tile-{done,now,next}` (ngày sau xanh nhạt `#C9D4EA→#8EA5CF`), `ui-k2-gift-glow`, `ui-k2-check-circle`.
     - Thắng & mở món K2: `ui-k2-win-glow` (`85 % → 32 % → 0 %`), `ui-k2-fw-gold` & `ui-k2-fw-ice` (`512×512` pháo hoa hạt sáng `54` tia × `14` hạt + tâm sáng theo `mk2.py spark()`).
  3. **Bản thiết kế nối `Overlays.cs` & `Screens.cs` sẵn sàng (chưa sửa file để `0` xung đột `e8a90492`):** `/Users/khaile/cb-unity/.wt/gemini/unity/.loop/run/u287-prep/u287-plan.md` (gồm trọn `U-287` + `U-286g` + 3 mục UX 31/12 21:4x: nút RV `"▶ +50"` + xu, `"Cleared!"` cùng kiểu chữ không còn dải đen đáy lúc sập, ô booster hết hàng đủ màu + dấu `+` xanh `26–28 pt`).
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (sau khi `e8a90492` PASS và `relay.sh` gộp commit `U-287` này):**
  1. Trong **10 phút đầu**: `refresh_unity`, kiểm **15 `.meta` mới sinh** (`ui-k2-*`: `PPU=200`, 9-slice, `ASTC_4x4`/`ASTC_6x6`), **commit ngay hết `.meta`**.
  2. Nối `Overlays.cs` & `Screens.cs` theo `u287-plan.md` cho **`U-287` + `U-286g`** (2 mã U), đo cỡ `≤ 5 %`, màu `ΔE ≤ 6` vs `DG-2/K2/mk2.py`, FPS giảm `≤ 5 %`, Reduce Motion, chụp `1080×1920` + `1320×2868`, chạy `iap.cs` + `u261.cs` + `m6gate.py`, nộp handoff.
  3. Lượt kế tiếp: **`U-281` (K2 Shop & mọi thẻ bán)** → **`U-282` (K2 lúc chơi)** → `U-272(1)` → `U-269` → `U-259`.

---

# notes-gemini — PREP 2026-12-31 21:5x (`wt-gemini`, đã sẵn trên `last_good_tag: cg-good-20261231-213229-6750-27126` gồm `U-291` + `U-288`; KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Đã hoàn tất ghép đủ đúng 3 mã U (`U-284` + `U-289` + `U-285` = giới hạn tối đa 3 việc PREP) trên nền `cg-good-20261231-213229-6750-27126` (`100 %` vùng art/nhìn, `0` xung đột `U-288`/`U-291`):**
  1. **Lấy lại trọn bộ commit code lượt `808d5402` theo lệnh Lead (`QUEUE.md` U-284/U-289):**
     - `cherry-pick a4422c70`: 3 `.meta` `ASTC_4x4` cho `fx-sunburst-rays`, `ui-k-well-rays`, `ui-k-win-glow`.
     - `cherry-pick 4bc3674c`: `U-289` khớp màu vỏ `kd` không UV cho mảnh vỡ `L40/L41/L1–L44` (`CityBackdrop.cs`).
     - `cherry-pick caf8ddce`: `U-284` `Overlays.cs` (tay chỉ xuống PreLevel 1 lần/booster, lề 4 booster, tâm tia, 6 chỉnh K1) — gộp sạch `0` xung đột với `U-288` (`rvFirst`, `StreakWarn Play On 900`) & `U-291` (`AudioMan.I.Sfx("tap")`).
  2. **Sửa lỗi duy nhất gây FAIL `test-20261231-2115.md` (`U-284` mục 2 + 6 `This level` trên Rescue Mega & mọi ô `This level`):**
     - Nguyên nhân gốc: `UI.CardTxt` mặc định `verticalOverflow = Overflow` + `resizeTextMinSize = 13` (tại `13 pt` `Barlow-ExtraBold`, `"This level"` rộng `55.1 pt > 50.1 pt` của ô 5 món ở `1320×2868` nên bị xuống 2 dòng `lineCount = 2`, đè `+3` và tràn đáy; ở `1080×1920` rộng `57.7 pt` chỉ còn lề ~`1.3 pt`).
     - Cách sửa trong `Overlays.cs` (`packTiles` dùng chung cho cả `Rescue Pack` & `Rescue Mega`): dùng `"This\u00A0level"` (NBSP `gid=219` trong `Barlow-ExtraBold`), `HorizontalWrapMode.Wrap` + `VerticalWrapMode.Truncate` + `resizeTextForBestFit = true` (`minSize = 8`, `maxSize = subFs`), đệm ngang `4.5f * k` mỗi bên (`≥ 3.6 pt` sau `stageTargetScale`), thu gọn đệm/khe hàng 5 ô (`tPad = 6f * k`, `spacing = 5f * k`) → ô rộng `70.4 * k` (`62.9 pt` cục bộ ở `1320`, `12 pt = 50.9 pt` → `lineCount == 1`, lề mỗi bên `≥ 5.4 pt`), chừa khe đứng `2f * k` giữa `This level`, `+3` và icon; đặt thêm `VerticalWrapMode.Truncate` cho `tlLbl` (`"1,500"`).
     - Đồng bộ co ~9 % nút `"Play On [coin] 900"` của `StreakWarn` (`U-288`) cho khớp nút Continue (`U-284(1)`), giữ nguyên `100 %` logic `U-288`.
  3. **Hoàn tất 4 dòng lát sọc chéo `56×56 pt` của `U-285` trong `Overlays.cs`** (`AttachK1Skyline` & `AttachK1BarSkyline`: `tileW = 56f * k; tileH = 56f * k;`).
- **Kiểm offline `wt-gemini`:** `m6gate.py` `0` chặn, `7/7` file C# ngoặc cân `0/0`, `0` sót `AudioMan.I.Sfx("tap", 0.x)`, `35/35` file sửa nằm gọn trong vùng art/nhìn Gemini.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`):**
  1. Trong **10 phút đầu**: `refresh_unity`, kiểm **19 `.meta` mới sinh** của `U-285` (`PPU=200`, 9-slice, `ASTC_4x4`) và re-import 3 PNG HD + 2 PNG sọc chéo, **commit ngay hết `.meta`**.
  2. Kiểm Unity Play Mode **`U-284` + `U-289`** (cả `1080×1920` & `1320×2868`, `Quality=2`):
     - **Ưu tiên 1:** đo trực tiếp `thisLv.cachedTextGenerator.lineCount == 1`, `rect` trong ô, lề trái/phải thực tế `≥ 3 pt` cho CẢ `Rescue Pack` (3 ô) và `Rescue Mega` (5 ô, thiếu xu 300 + RV `U-288`) ở `1080×1920` & `1320×2868`; kiểm cả `StreakWarn` đủ xu (`Play On 900`) & thiếu xu (`Keep Playing`) (mục 4), tâm tia `≤ 4 pt` ở Level Chest/NewCard/UnlockCard/Cleared/Offer (mục D), PreLevel 1–4 booster + tay L40 (A/B/C/5).
     - **`U-289`:** kiểm nổ thật `L40` & `L41` (`≥ 5` mảnh/toà `ΔE ≤ 6`), 4 pha ảnh & `L1–L44`, FPS giảm `≤ 5 %`.
  3. Kiểm Unity Play Mode **`U-285`** (`1080×1920` & `1320×2868`): Home Thường / Hard / Boss (có & không Starter + No Ads), thanh tab chung trên Shop/Home/Map, thẻ thua & trước màn với sọc chéo `45°` `56×56 pt`; đo cỡ lệch `≤ 5 %`, màu `ΔE ≤ 6` vs `DG-1/K1-home/mk.py`, vùng chạm `≥ 44 pt`.
  4. Chạy `iap.cs` (`OK 372`), `u261.cs`, `wallet.cs`, `m6gate.py` (`0`), Console `0/0`, thoát Play Mode sạch, nộp kèm bảng số đo + ảnh & handoff đầy đủ.

---

# notes-gemini — PREP 2026-12-31 21:2x (`wt-gemini`, giữ sạch trên `96e65103` — KHÔNG merge `ws-unity` vì `808d5402` (`U-284` + `U-289`) đang chờ Claude chấm; KHÔNG gọi Unity MCP; KHÔNG sửa ngoài `.wt/gemini`; KHÔNG chạy `gemini-done`):
- **Đã chuẩn bị trọn phần art + code `U-285` (Home kiểu K1 mẫu A + thanh tab chung Shop/Home/Map + thay toàn bộ bóng toà nhà skyline bằng sọc chéo 45° 56×56 pt trắng 7.5 %; `0` xung đột với `808d5402`, `100 %` vùng art/nhìn):**
  1. **Hoạ tiết sọc chéo 45° (`V3ChromeGenerator.cs`, `ui-k-skyline-tile.png` `112×112` & `ui-k-offer-bar.png` `780×148` ghi đè sẵn `.meta`):** thay `SkylineHit` bằng `DiagonalStripeAlpha` (ô lặp `56×56 pt` @2× = `112×112 px`, sọc ngang `28 pt` = `56 px`, trắng `7.5 %`, mép lặp liền 2 chiều).
  2. **19 sprite 2× HD mới (`Assets/Resources/UI/ui-k-{home-*,hex-*,cta-*,tabbar-bg,tab-active,dot-bang}.png`, `0` `.meta` — Unity sinh lúc `refresh_unity`) + luật import `CityBlastAssetPipeline.cs` (`PPU 200`, 9-slice chính xác, `ASTC_4x4`):**
     - Thanh trên: `ui-k-home-vignette`, `ui-k-home-avatar-rim`, `ui-k-home-avatar-mask`, `ui-k-home-pill-cream`, `ui-k-home-btn-plus`, `ui-k-home-gear-frame`.
     - Huy hiệu lục giác + bảng tên + dải phụ: `ui-k-hex-blue`, `ui-k-hex-amber`, `ui-k-hex-plate`, `ui-k-hex-subpill`, `ui-k-dot-bang`.
     - Nút Level CTA sọc chéo 45° + bảng `Hard!/Boss!` + thẻ thưởng nghiêng `7°`: `ui-k-cta-{normal,hard,boss}`, `ui-k-cta-head`, `ui-k-cta-tag-{hard,boss}`.
     - Thanh tab chung Shop/Home/Map: `ui-k-tabbar-bg`, `ui-k-tab-active`.
  3. **`Screens.cs`:** dựng lại `BuildHome` + `HomeHexBadge` + `SyncHomeChestProgress` đúng mẫu `DG-1/K1-home/` (`mk.py`, `hard.png`, `normal.png`, `spec.md`), giữ đủ `"Area N · x/10"` + thanh xanh, avatar `70×70`, ví `124×46` + xu `58` + nút `+` vùng chạm `≥ 44 pt` (giữ `HomeCoinPill` & `coinPill/n` cho `wallet.cs`), cài đặt `56×56`, logo gọn `248 pt`, huy hiệu lục giác 2 bên + tự xếp 3 huy hiệu bên phải khi hiện nút thứ 5 (`No Ads`), nút `Level N` `316×116` (Normal không nhãn/không thẻ xu; Hard tím `"Hard!"` + `"+50"`; Boss đỏ `"Boss!"` + `"+100"`; giữ `PastLast` phẳng), thanh tab mới `120 pt` sọc chéo + ô chọn nhô `160×158` dùng chung cho cả **Shop / Home / Map** (đã nâng đáy `listHost` Shop & `nodesLayer`/`play`/`prevBtn` Map tránh đè).
- **Kiểm offline `wt-gemini`:** `m6gate.py` `0` chặn, `0` sót `HomeSideSquare`/`SkylineHit`, ngoặc C# cân `0/0`.
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`):**
  1. Trong **10 phút đầu**: `refresh_unity`, kiểm 19 `.meta` mới sinh (`PPU=200`, 9-slice, `ASTC_4x4`), **commit ngay hết `.meta`**.
  2. Sửa 4 dòng trong `Overlays.cs` (`AttachK1Skyline` & `AttachK1BarSkyline`: đổi `tileW = 120f * k; tileH = 90f * k;` → `tileW = 56f * k; tileH = 56f * k;`) để mọi thẻ K1 cũng lát đúng ô sọc chéo `56×56 pt` (đã cố tình để ra lượt Unity để không xung đột `808d5402`).
  3. Kiểm Unity Play Mode **`U-285`** ở `1080×1920` + `1320×2868` cho: màn Thường / Hard / Boss, có và không có Starter + No Ads, Shop & Map dùng thanh tab mới, thẻ thua + trước màn với sọc chéo 45°; đo cỡ lệch `≤ 5 %`, màu `ΔE ≤ 6` vs `mk.py`, vùng chạm `≥ 44 pt`, `iap.cs` + `wallet.cs` + `u261.cs` OK, Console `0/0`.
  4. Nếu còn thời gian/lượt sau: **`U-286g`** (tô thanh tiến độ mở món trên thẻ thắng) → **`U-287`** (K2 thắng/quà/rương/mở món) → **`U-281` (K2 Shop)** → **`U-282` (K2 lúc chơi)**.

---

# notes-gemini — PREP 2026-12-31 20:0x (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261231-195000-6750-20912` `dfb1231b` gồm `U-290` PASS; KHÔNG merge `ws-unity`, KHÔNG gọi Unity MCP, KHÔNG sửa ngoài `.wt/gemini`, KHÔNG chạy `gemini-done`):
- **Trạng thái guồng:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261231-195000-6750-20912`. Claude đang chạy lượt build (`ws-unity` vừa gộp `U-288` trong `Overlays.cs` + `U-264` `L45.json`, đang dựng `U-291` audio).
- **Đã commit sẵn 2 mã U hoàn toàn KHÔNG xung đột `Overlays.cs` vào `wt-gemini` (`0` `.meta` mới, `100 %` vùng art/nhìn):**
  1. **`U-289` (trọn gói — `CityBackdrop.cs`, `HybridCasualToy.shader`, `Fx.cs`):**
     - Thêm `CityBackdrop.I` + `TryGetBlockShellColor(BlockData, out Color)` + `ResolveVisibleShellMaterials(Sim)` (chạy sau `ConsolidateLevelMaterials`): dùng kích thước mesh chuẩn `sharedMesh.bounds.size * lossyScale` gom diện tích vỏ `kd` không phải kính; khối ẩn lõi (`m.def.hide`) luôn lấy cụm tường vỏ lớn nhất, khối lộ lõi chỉ nhận vỏ khi 1 cụm màu bọc `≥ 80 %` bề mặt lõi (bắt đúng `L40/L41/L08/L21/L42/L43/L44`, không bị khung cửa sổ nhỏ đè tường); dọn sạch `shellFragMatCache` trong `OnDestroy()`.
     - `GetFragMat`: giữ đúng hue vỏ, chỉ tối `5.5 %` (`c * 0.945f ≤ 8 %`); `GetArchFragMat`: thêm tên `mainTexture` vào `cacheKey`; `HybridCasualToy.shader`: `roughBroken = albedo * 0.94` (`≤ 8 %`, bỏ xám/nâu 22 %) & `soot` vô sắc `albedo * 0.74`.
     - `SyncStructuralDamage`: bỏ pha nâu `charScale`, giữ nguyên `baseCol` + `_Crack` (lưu ý `EnableCracks = false` mặc định từ U-108 — lượt Unity kiểm cả mặc định lẫn bật tạm `EnableCracks = true`).
     - `Fx.cs`: `EffectiveBlockColor` ưu tiên đọc `CityBackdrop.I.TryGetBlockShellColor`, `ResolveDebrisColor` giữ thẳng màu vỏ khối (`blend = 0f`, chỉ `0.10f` cho `Glass`).
  2. **`U-284` Phần 1 (100 % ngoài `Overlays.cs` — `UIKit.cs`, `V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`, `Screens.cs`, 3 PNG HD ghi đè có sẵn `.meta`):**
     - **(B) `UIKit.cs` `CartoonOutline`:** nâng lên `Dirs24` (`thickness > 1.4f`), vòng giữa `Dirs12` (`thickness >= 4.5f`), bóng đáy tròn `ShadowArc9` (`0` răng cưa bậc thang ở `1320×2868`).
     - **(D) `V3ChromeGenerator.cs` + `CityBlastAssetPipeline.cs` + 3 PNG:** sinh lại `fx-sunburst-rays.png` (`1024×1024`), `ui-k-well-rays.png` (`1024×1024`), `ui-k-win-glow.png` (`512×512`) mép mềm HD + bật `ASTC_4x4`.
     - **(D) `Screens.cs`:** căn tâm tia trùng tâm hình nhìn thấy (`OnChestTap` `78f/81f * k` sửa lệch `41 pt`, `AreaCompleteThen` `32f * k`, `ShowOfferModal` `(0, 2)`).
     - **Phần còn lại của `U-284` (`Overlays.cs` A, C, D-overlays, 1–6) + `U-286g`:** cố tình CHƯA commit để tránh xung đột với `U-288` của Claude trong `Overlays.cs`; đã cập nhật phụ lục đồng bộ `U-288` ở `.wt/gemini/unity/.loop/run/u284-prep/u284-codegen.cs.md` (cùng `u286g-prep/u286g-codegen.cs.md` và `u289-prep/verify_u289_de.py`).
- **Máy ảo (`EMU-PLAY.md`):** `/Users/khaile/cb-unity/unity/tools/emu.sh status` báo `máy ảo: tắt` (`giữ: không ai`) → bỏ qua theo `prompt-gemini.md` §29 & `EMU-PLAY.md`.
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi `MERGED>0`):**
  1. `refresh_unity` (kiểm re-import 3 PNG HD `ASTC_4x4`, `0` `.meta` mới, compile `0/0`, `16/16` shader sạch).
  2. Áp nốt phần `Overlays.cs` của **`U-284`** (`u284-codegen.cs.md` kèm phụ lục `U-288`, + **`U-286g`** nếu còn dư thời gian = tối đa 3 mã U), compile & kiểm Unity Play Mode:
     - **`U-284`:** PreLevel 1–4 booster + tay chỉ xuống 1 lần/booster (`L40` hết tay), crop `2×` viền chữ `1320×2868`, tâm tia `≤ 4 pt` ở 9 chỗ, 6 chỉnh nhỏ K1 + tương thích `U-288`, `iap.cs`/`u261.cs`.
     - **`U-289`:** đo `L1–L44` + nổ thật `L40`/`L41` (`≥ 5` mảnh/toà, `ΔE ≤ 6`), 4 ảnh pha nổ, kiểm FPS giảm `≤ 5 %`.
  3. Lượt sau: **`U-285`** → **`U-287`** → **`U-281` (K2)** → **`U-282` (K2)**.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 19:0x (`MERGED=0` · hoàn tất **`U-280` K1 lượt 2: Thắng + Quà ngày + Rương + Mở booster / Vật liệu mới + AREA COMPLETE**, `100 %` vùng art/nhìn, `0` đổi gameplay/giá/mức thưởng/luồng/JSON/vật lý):
- **Commit 1 (`e92631bf`):** sinh & import 9 sprite K1 mới (`ui-k-gift-bg`, `ui-k-gift-tile-{done,now,next}`, `ui-k-gift-glow`, `ui-k-check-circle`, `ui-k-win-glow`, `ui-k-fw-{gold,ice}` + `.meta`) trong `V3ChromeGenerator.cs` & `CityBlastAssetPipeline.cs`.
- **Commit 2 (`Overlays.cs`, `Screens.cs` + report/shots/handoff/QUEUE):**
  - `Overlays.Cleared`: K1 toàn màn tối `88 %`, `"Cleared!"` `82.0 %W` nghiêng `-3°`, pháo hoa đôi + giấy màu + hào quang vàng, rương **có nắp** trong thanh skyline K1, nút đôi `Next` + `▶ ×2` (`45.0 %×21.8 %W`) khi có QC và nút đơn giữa (`74.1 %×22.7 %W`) khi không có QC; giữ nguyên số xu = mức ví tăng (U-278) & `WinNextTapGuard` (U-253).
  - `Screens.OnDailyTap`: Quà ngày toàn màn K1 (`#1450B8→#081D52`, lưới 2×3 `27.7 %×36.8 %W`, dấu tích góc dưới phải `d1ChkOverlapsDay=False`, Day 3 đủ 2 món `+60` & `×1` cho cả Net & Ball, Day 7 bar skyline, nút `Claim` `74.1 %×22.7 %W`, giữ `X` đóng).
  - `Screens.OnChestTap`, `Overlays.UnlockCard`, `Overlays.NewCard` (UX 31/12 15:4x: `"New: Blue Building"` L15 dùng `KeepSpriteForCurrentLevel()` → `card-keep-school`), `Screens.AreaCompleteThen`: thống nhất khung K1; Level Chest rương cách chữ `20.4 / 18.6 pt`.
- **Kiểm chứng (`1080×1920` & `1320×2868`, Quality 2):** compile `0/0`, Console `0/0` (đã thoát Play mode), 14 màu `ΔE = 0.00–4.06 ≤ 6`, cỡ lệch `0.0–4.8 % ≤ 5 %`, `minFs ≥ 16`, `badFonts = 0`, `iap.cs` **OK 372 (`saveSame=True`)**, `u261.cs` **OK 32**, `m6gate 0`, 23 PNG `669–941 KB` tại `unity/mac-shots/u280/` (gồm `side-by-side-k1.png`), đồng bộ `U-279` PASS `50c4dac8`.
- **Lượt kế tiếp:** sau khi `U-280` PASS → làm **`U-281` (K1 lượt 3: Shop và mọi thẻ bán)** → **`U-282` (K1 lượt 4: lúc chơi)** → `U-272(1)` → `U-269` → `U-259`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 15:3x (`MERGED=0` · hoàn tất **`U-275` Nhóm A: Daily Gift gồm ô Day 3 `U-272(2)`, Level Chest, UnlockCard & NewCard sang bộ khung K0 `U-274`**, `100 %` vùng nhìn/chữ, `0` đổi gameplay/giá/mức thưởng/luồng/JSON/vật lý):
- **`Overlays.cs`:** mở `internal` cho `BuildK0CoinPill` & `BuildK0Well`; thêm `PopupCleanupGuard` (có `OnApplicationQuit` tránh lỗi `SetActive` khi thoát Play Mode); dựng lại `NewCard` (vật liệu mới) & `UnlockCard` (booster mới) sang khung K0 (`336 pt`, bảng tên xanh tràn `360×82 pt`, ô kem tia sáng, nút xanh `264×74 pt`, nền tối `70 %`, ẩn HUD phía sau chỉ giữ ví xu); nâng phông `ChestOpenCeremonyRoutine` sang `UI.CardTxt` (`≥ 16 pt`).
- **`Screens.cs`:** thêm `HideBackdropHudForModal` ẩn `col` + `tabbar` của Home/Shop giữ nền phố phía sau lớp tối `70 %`; dựng lại `OnDailyTap` (`344 pt`, lưới 2×3 ô `ui-k-offer-tile`, **ô Day 3 `U-272(2)`** vẽ 2 icon xu `34 pt` + booster `38 pt` với `"+60"` / `"×1"` `16 pt` sạch hoàn toàn cho cả Ball & Safety Net, Day 7 `BuildK0Well`, nút `268×68 pt`) & `OnChestTap` (`336 pt`, rương `128 pt` căn giữa bù lệch thân, 1 câu gọn `≤ 5` từ, thanh K0 `"3/5"`, hàng `+100 Coins`, nút `264×74 pt`); nâng phông `DailyGiftCeremonyRoutine`.
- **Kiểm chứng (`1080×1920` & `1320×2868`, Quality 2):** compile `0/0`, Console `0/0` (kể cả khi thoát Play Mode lúc `chestModal` đang mở), `18/18` cảnh `after` có `minFs ≥ 16`, `badFonts = 0`, `homeColRestored=True`, `hudRestored=True`, `iap.cs` + claim Day 3 Net **OK 373 (`saveSame=True`)**, `u261.cs` **OK 32**, `m6gate 0`, `gate0 43/43`, `30` PNG trước/sau `380–697 KB` tại `unity/mac-shots/u275a/`, báo cáo `reports/build-20261231-u275-groupA.md`, đồng bộ `U-278` PASS trong `QUEUE.md`. Thoát Play Mode sạch, MCP `CityBlastU@8800f02d545ec9b8`.
- **Lượt kế tiếp:** sau khi `U-275` Nhóm A PASS → làm **`U-275` Nhóm B** (Starter/Builder/Master, heo đất, Get More, thiếu xu) → Nhóm C → Nhóm D, xen **`DG-1` bước V4** (vòng cuối R4 cho Claude chấm) → `U-272(1)` (toast quà quay lại) → `U-269` → `U-259`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 14:4x (`MERGED=0` · hoàn tất **`U-278` bộ thẻ mới & HUD: 5 chỗ số/chữ gây hiểu nhầm + lề giá VND**, `100 %` vùng nhìn/chữ, `0` đổi gameplay/giá/mức thưởng/luồng/JSON/vật lý):
- **(1) HUD TNT không bị BLAST cắt (`Hud.cs`):** dock `308 pt`, khoang TNT `108 pt` đứng yên (bỏ `UI.Bump(tntCard)`), `blastR` `pivot=(0.5, 0.5)` rộng `180 pt` (`x=-96`), phóng `tntN`/`tntIconR ≤ 1.12×` (`tntPulseCo` dọn trong `ClearFx`), bump `ShowBlast`/`GlowBlast 1.08×`, `PopBlast 1.10×`. Đo cực đại TNT `28/20/9`: `gapGlyph = 18.2 / 18.2 / 27.2 pt ≥ 4 pt`, `pocketGap = 1.2 pt`.
- **(2) Lose thiếu xu (`Overlays.cs`):** ví `0/300/899` số `900` đỏ `#FF4A4A` viền `#640808` + `"Need 900/600/1 more"` (`17 pt`), bấm vẫn mở `inlineMockIap` (U-262(1)); ví `900` trắng `900`, không có dòng Need.
- **(3) `StreakWarn` (`Overlays.cs`):** tiêu đề `"Lose Your Streak?"`, nội dung `"4 wins in a row"` + `"1 more win: +60"`, nút xanh `"Go Back"`, nút phụ `"Give Up Streak"`, ẩn `loseStage` + `hold` khi mở (`activeCloseX = 0`) và khôi phục khi đóng.
- **(4) `Cleared` rương 5/5 (`Overlays.cs`):** truyền `markChestOpened` để thanh rương sau mở hiện `"+100"` (thay `"5/5"`, thành `"+200"` sau `×2`), nút RV ghi `"×2 Rewards"` (`x2Pay = totalCoins + chestPay`). `3/5`: `+50` / `3/5` / ví `+50`; `5/5`: `+50` / `+100` / ví `+150` (sau `×2`: `+100` / `+200` / ví `+300`).
- **(5) `"Not Quite!"` Step 2 & lề giá VND (`Overlays.cs`):** thanh `276×34 pt` gắn `"85%"` (`16 pt`) cạnh vạch xanh, ẩn dòng lặp `"42% down. Need 85%."` (`count42 = 1`); giá VND `"1.234.000 ₫"` nút `162 pt` non-breaking space `1` dòng, `textW = 85.2 pt` (lề trong viền vàng `~33.4 pt ≥ 8 pt`).
- **Kiểm chứng (`1080×1920` & `1320×2868`, Quality 2):** compile `0/0`, Console `0/0`, `iap.cs` **OK 372 (`saveSame=True`)**, `u261.cs` **OK 32**, `m6gate 0`, `22` PNG `589–930 KB` tại `unity/mac-shots/u278/`, báo cáo `reports/build-20261231-u278.md`, đồng bộ `U-276` PASS trong `QUEUE.md`. Thoát Play Mode sạch, MCP `CityBlastU@8800f02d545ec9b8`.
- **Lượt kế tiếp:** sau khi `U-278` PASS → làm **`DG-1` bước V4** (chụp lại `before` từ bản mới gồm HUD U-276 + U-278 + ô +3 TNT U-263, đổi phông LilitaOne + khung PreLevel K0 + sửa vệt CTA Home/Map + khung % 40/60/83) và/hoặc **`U-275`** (từng nhóm A → B → C → D) → `U-272` → `U-269` → `U-259`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 12:4x (`MERGED=0` · hoàn tất **`U-276` ba chỗ báo sai cho người chơi**, `100 %` vùng art/nhìn, `0` đổi `Game.cs`/`Sim.cs`/JSON/vật lý/luật):
- **(1) OOPS đúng nhà + Hold to See (`Overlays.cs`):** `FindWorstKeepGroup` + `KeepSpriteForGroup` chọn hình theo nhóm nhà xanh `b.kg` hỏng nặng nhất (`cone`/`dome` → `card-keep-school-cracked`, `kcap` có `cyl` H → `card-keep-hospital-cracked`, không khớp → `card-keep`); Hold to See trên OOPS dùng `Tutor.SetCustomTarget` khoanh trúng nhà đó (`L35` trái hospital `dist=0.02 pt`, phải school `dist=0.03 pt`; `L33` 2/2 đúng hình; nhãn 1 dòng `"Keep Blue Building safe!"`).
- **(2) Một số HUD `"v/max%"` + dấu nứt trên nhà không số (`Hud.cs`, `V3ChromeGenerator.cs`, `ui-ic-white-crack.png/.meta`):** khiên HUD hiện `"0/5%"` / `"2/5%"` (vàng cam) / `"4/5%"` (đỏ), mép phải `1320×2868` thoáng `12.5 pt`; nhãn trên mái nhà bị hỏng đổi sang huy hiệu tròn đỏ cam viền trắng mang icon khiên nứt trắng (`ui-ic-white-crack`), tắt số `%`.
- **(3) Tắt toast trên 3 thẻ (`Overlays.cs`):** `UI.HideToast()` đầu `Cleared` và `Lose` (gồm OOPS) → `0` toast sót trên cả 3 thẻ.
- **Kiểm chứng (`1080×1920` & `1320×2868`, Quality 2):** compile `0/0`, Console `0` lỗi, `iap.cs` **OK 372 (`save same: True`)**, `u261.cs` **OK 32**, `m6gate` `0`, `gate0 43/43`, `16` PNG `450–871 KB` tại `unity/mac-shots/u276/`, báo cáo `reports/build-20261231-u276.md`, đồng bộ `U-274` PASS trong `QUEUE.md`.
- **Lượt kế tiếp (sau khi U-276 PASS):** ưu tiên `U-275` (từng nhóm A → B → C → D) → `U-272` → `U-269` → `U-259`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 12:1x (`MERGED=0` · hoàn tất **`U-274` bộ khung thẻ K0 + 3 thẻ Lose/Continue, OOPS, Cleared & StreakWarn**, `100 %` vùng art/nhìn, `0` đổi gameplay/JSON/vật lý/giá):
- **Commit 1 (`5555f643`):** Lilita One (`LilitaOne-Regular.ttf`, `LilitaOne-OFL.txt`, `LICENSE-README.txt`, `m_FallbackFontReferences = [Barlow-ExtraBold]`, `UI.CardFontPath`/`CardFontFor`/`CardTxt`) + 17 sprite 9-slice 2× HD `ui-k-*` (PPU 200, ASTC_4x4) + `.meta` (`V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`, `UIKit.cs`).
- **Commit 2:** dựng lại `Cleared`, `Lose`/`Oops`, `StreakWarn` trong `Overlays.cs` đúng mẫu `k.png` + 3 bổ sung UX (thua xa `9%/42%/78%` `"N% down. Need 85%."` + câu nhà còn đứng; huy hiệu góc `×N`/`+` trên nút Safety Net; `StreakWarn` `"[coin] N more wins: +60"` theo `Streak.NextChest`/`StreakConfig.ChestCoins`) + bỏ tham số chết `freeRescue`/`onRescueFree` (U-273).
- **Kiểm chứng Unity (`1080×1920` & `1320×2868`, Quality 2):** Compile `0/0`, Console `0/0`, `iap.cs` **OK 372 (`saveSame=True`)**, `u261.cs` **OK 32**, `m6gate` `0`, `gate0 43/43`, 32 PNG `354–775 KB` tại `unity/mac-shots/u274/` (`minFs=16`, `badFonts=0`, đã chỉnh 5 chi tiết sau kiểm mắt: huy hiệu góc Net, đệm StreakWarn, căn giữa bảng tên, 1 dòng giá VND fallback Barlow, `ic-tnt` cho `+1`).
- **Lượt kế tiếp (sau khi U-274 PASS):** ưu tiên `U-276` → `U-275` (từng nhóm A/B/C/D) → `U-272` → `U-269` → `U-259` (đo mù L8/L17/L19/...).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-31 03:2x (`MERGED=2` · hoàn tất import `.meta`, kiểm chứng Unity & tinh chỉnh **`U-267` nhà xanh (vòm Net tan ~0.5 s + mờ khiên & X-ray viền xanh nhạt khi bị che)** + **`U-268` ba chỗ che chữ/chỉ sai nhà (PreLevel hand, HUD inline `85%`, Lose & Hold to See từng nhà)**, `100 %` vùng art/nhìn, `0` đổi vật lý/JSON/`Game.cs`/`Sim.cs`):
- **`U-267` (`87f639f2` + `.meta` `4dd77ce5` + polish `975cd9da`):**
  - Import `KeepXrayOutline.shader.meta` trong 10 phút đầu (`16/16` shader `hasError=False`).
  - Kiểm mắt `L15 q3`/`L28 q3`/`L30 q2` phát hiện viền đáy mở ở `y=0.15` → bổ sung đóng kín viền đáy trong Pass 1 (`worldY 0.28..0.40`, chỉ chạy khi `ZTest Greater`) + nâng `_FillColor.a = 0.22`, `_OutlineWidth = 0.0038`: `L30 q2` (`occ=True, alpha=0.42`), `L15 q2/q3`, `L28 q3` hiện silhouette xanh nhạt đóng kín sắc nét xuyên qua tháp/nhà gạch/bồn trắng, mọi góc lộ `0` lem đất.
  - `L19`: W1 armed `open=1.00` → W1 collapse `simKeepShield=True, open=1.00` → W2 enter `t=0.24 s open=0.433` → `t=0.86 s open=0.000, cnt=0` (`simKeepShield` giữ nguyên) → re-arm `open=1.00`. `16` ảnh PNG `≤ 1 MB` tại `unity/mac-shots/u267/`.
- **`U-268` (`af722d5d` + polish `3d0a4f77`):**
  - Sửa cảnh báo `CS0618` `FindFirstObjectByType<Sim>` → `FindAnyObjectByType<Sim>` (`0` cảnh báo Console).
  - Kiểm mắt `lose-L2-see` thấy vòng nhà giữa hơi chạm mép mái nhà trước → nâng tâm vòng lên `58 %` chiều cao dáng nhà & thu gọn `r = 18..28 pt`: L1 (`1` vòng, `r=28`) & L2 (`3` vòng gọn trên 3 mái, `r=28`, `gone1.5s=True`), `standLine 20 pt` nổi hơn `Reached 14 pt`.
  - PreLevel `L14` (Ball) & `L20` (Net) `0` đè chữ; HUD `L27`/`L30` `"85%"` gọn trong thanh, đỉnh tháp thoáng — kiểm đủ cả `1080×1920` & `1320×2868`. `16` ảnh PNG `≤ 1 MB` tại `unity/mac-shots/u268/`.
- **Hồi quy & Cổng kiểm:** `L01–L05` `5/5 WIN` (`98.0–100.0 %`), `m6gate.py` `0` chặn, `gate0.py all = 43/43 ĐẠT`, Console `0/0`, thoát Play Mode sạch, MCP `CityBlastU@8800f02d545ec9b8`.
- **Lượt kế tiếp:**
  - **PREP (khi Claude giữ Unity):** đồng bộ `last_good_tag`, làm **`DG-2` bước V1** (dùng đúng bảng bộ phận V3 của `DG-1`, gồm nút Teal Tiền thật + bổ sung UX 30/12 21h & 31/12 00h) vào `run/design-gate/DG-2/V1/`.
  - **GO `ROLE=build` kế:** chốt/đổi hàng `DG-2` V1 → R1 hoặc làm **`U-259`** (đo mù `10` lượt/3 vai, tối đa `2` level/lượt theo thứ tự `L8, L17, L19, L15, L24, L22, L30`).
  - **GO `ROLE=test`:** chấm build của Claude (giữ mù `100 %` theo `TESTER.md`, kiểm `uxtour.cs` nếu cũ `> 3` giờ).

---

# notes-gemini — PREP 2026-12-31 01:1x (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261231-003111-65261-24245` `b3772461` gồm `U-256` & `U-257` L33 PASS; KHÔNG merge `ws-unity`; hoàn tất **`2/3` mã U: `U-267` nhà xanh (vòm Net tan dần ~0.5 s + mờ dấu khiên & viền X-ray xanh nhạt khi bị tháp che) & `U-268` ba chỗ che chữ/chỉ sai nhà (tay PreLevel, nhãn Goal 85% trong thanh, thẻ thua & Hold to See mỗi nhà còn đứng một dấu gọn)** — `100 %` phần art/nhìn, `0` đổi `Game.cs`/`Sim.cs`/JSON/vật lý/QUEUE/DAILY/handoff, `0` Unity MCP):
- **Commit 1 (`U-267` — `KeepXrayOutline.shader`, `CityBackdrop.cs`, `Hud.cs`):**
  - **(a) Vòm Net tan dần ~0.5 s (`CityBackdrop.cs` `SyncKeepDomeVisuals`):** khi đợt có Net đã lắng xong trở về `Phase.Plan` (hoặc `Phase.Done`), đặt `wantShield = sim.KeepShield && !inPlan && !isDone` với tốc độ đóng `openSpeed = rm ? 16f : (wantOn ? 3.8f : 2.0f)` → vòm tan mượt theo viền năng lượng trong `~0.50 s` mà **không đổi `sim.SetKeepShield`, luật OOPS hay số Net**; nếu người chơi bật Net lần nữa trong Plan (`Hud.I.NetArmedVisual`), vòm dựng lại ngay.
  - **(b) Nhà xanh bị tháp che (`KeepXrayOutline.shader`, `CityBackdrop.cs`, `Hud.cs`):**
    - Thêm shader 3-pass `CityBlast/KeepXrayOutline` (`Queue=Transparent+30`, `ZWrite Off`, Stencil bit 6/7 `0x40`/`0x80`): Pass 0 đánh dấu mặt nạ 2D nhà xanh (chặn hoàn toàn đường cắt khối nội bộ), Pass 1 phủ bóng mờ xanh nhạt `rgba(0.42,0.82,1,0.14)` chỉ nơi `ZTest Greater`, Pass 2 vẽ viền xanh nhạt sắc nét `#8FE3FF` (`alpha=0.90`, giữ `y >= 0.15 m` và không đẩy về phía camera) chỉ phía sau vật cản (`ZTest Greater` & ngoài mặt nạ Pass 0). Tạo 1 mesh kết hợp `KeepXrayOutline` (`0` collider) cho mọi nhà xanh trong `BuildKeepZoneVisuals`, bật trong `Phase.Plan`.
    - Thêm `CityBackdrop.IsKeepZoneOccluded(zoneIdx, cam)` (zero-GC `Physics.RaycastNonAlloc` kiểm 1 tia mái + 5 tia thân nhà xanh so với `keepMemberTransforms`); trong `Hud.cs` `LateUpdate`, khi bị che thì dấu khiên mái mờ đi (`CanvasGroup.alpha = 0.42`, màu `#68B4FF`, scale `0.88×`, ngừng nhún), còn khi lộ thì rõ `alpha = 1.0` như cũ (nhãn cam `%` hư hại luôn giữ `alpha = 1.0`).
- **Commit 2 (`U-268` — `Hud.cs`, `Overlays.cs`):**
  - **(a) Tay hướng dẫn PreLevel (`Overlays.PreLevel` + `PreHandBob`):** dời bàn tay `44×44` về mép phải của icon (`anchor=(0.5,0.5)`, `pos=(18,4)`, `pivot=(0.22,0.88)`) với nhịp chạm nhẹ hướng tâm `(-3.5, +4.5)` → hoàn toàn không đè `"Ball"`/`"Net"`, `"Tap to Use"`, badge số tồn, hay ô booster kế bên.
  - **(b) Nhãn `85%` trong thanh tiến độ (`Hud.cs`):** bỏ thẻ tối `"Goal 85%"` treo dưới thanh đè đỉnh tháp `L27`/`L30`, đưa chữ `"85%"` xanh tươi viền đậm `#09162E` vào gọn bên phải vạch xanh ngay trong thanh (`targetTag` con của `meter`), giải phóng `+21 pt` khoảng trời trên đỉnh tháp mà `0` đổi camera; nâng nhẹ `tip` lên `y = -104`.
  - **(c) Thẻ thua & Hold to See (`Overlays.Lose` + `Tutor`):** khi Step 2 hiện `standLine` (`"3 buildings are still standing."`), nâng `standLine` thành dòng chính đậm `20 pt` `#172B56` và hạ `"Reached X% of 85% goal"` xuống `14 pt` `#5E6D86`; trong `Tutor` chế độ `noHand && !dim` (U-256), gom đủ mọi nhà còn đứng theo đúng tiêu chí `up >= 0.5 * tot` của `Game.StillStanding` để dựng **đúng `nStand` vòng tròn vàng-viền-navy gọn (`r = 20..34 pt`, tự thu nhỏ nếu 2 nhà sát nhau)** nằm gọn trong dáng từng nhà, không cắt sang nhà bên và giữ nguyên `seeRing.radius` / `life = 1.5 s` tương thích `bench/u256.cs`.
- **Kiểm offline `wt-gemini`:** `m6gate.py` exit `0` (`0` chặn), `gate0.py all = 43/43 ĐẠT`, `0` `.meta` (Unity sẽ tự sinh `KeepXrayOutline.shader.meta` ở lượt `GO build`).
- **Lượt `GO ROLE=build` kế tiếp cần làm:**
  1. Gộp `2` commit PREP (`U-267` + `U-268`), trong **10 phút đầu** chạy `refresh_unity`, kiểm `KeepXrayOutline.shader.meta` mới sinh và **commit ngay `.meta`**; kiểm compile `0/0` & **`16/16` shader `hasError=False`**.
  2. Kiểm Play Mode **`U-267`**: (a) L19 đợt 1 có Net → lắng xong về Plan vòm tan dần `~0.5 s` và biến mất hoàn toàn lúc đặt TNT đợt 2; bật Net lại trong đợt 2 thì vòm hiện lại; OOPS & che chắn giữ nguyên; (b) L15, L28, L30 xoay 4 hướng `q0..q3` chụp ảnh xác nhận dấu khiên mờ + viền X-ray xanh nhạt hiện rõ xuyên qua tháp khi bị che và sạch hoàn toàn khi không bị che.
  3. Kiểm Play Mode **`U-268`** ở cả `1080×1920` & `1320×2868`: (a) PreLevel L14 (Ball) & L20 (Net) tay chạm mép icon không đè chữ; (b) HUD L27 & L30 `"85%"` gọn trong thanh cạnh vạch xanh, không đè đỉnh tháp; (c) L2 thua còn 3 nhà & L1 thua còn 1 nhà: câu `"3 buildings are still standing."` đậm hơn `"Reached ..."` và Hold to See hiện đúng 3 dấu gọn (L2) / 1 dấu gọn (L1), chạy kiểm `bench/u256.cs` PASS, `0` lỗi Console.
  4. Làm tiếp **`DG-2` bước V1** (hoặc ưu tiên bước DG tới lượt theo `prompt-gemini.md` §28), rồi `U-259` ở lượt kế.
- **Nếu `GO ROLE=test`:** chấm build của Claude (giữ mù `100 %` theo `TESTER.md`, kiểm `uxtour.cs` nếu cũ `> 3` giờ).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 23:5x (`MERGED=1` · hoàn tất import `.meta` **`U-263` `+3 TNT` art (`ic-tnt3`, `art-tnt3`)** + hoàn tất **`DG-1` bước V3** chuyển sang **R3 `claude`**):
- **`U-263` art (`ic-tnt3.png/.meta` + `art-tnt3.png/.meta`, `0` sửa C#/JSON/scene/vật lý):** gộp `198b6df9`, chạy `refresh_unity`, xác nhận `Sprite` `512×512` `ASTC_4x4` (`UI/ic-tnt3.png`) & `ASTC_6x6` (`Cards/art-tnt3.png`), commit `.meta` (`802d5a6c`), bàn giao tên sprite trong `handoff.md`.
- **`DG-1` bước V3 (`/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/V3/` `20` ảnh `1320×2868` + `spec.md`, `0` sửa game):** sửa trọn `6/6` lỗi `R2.md` + `2` bổ sung UX 30/12 21h (Map Boss Node `20` đồng tâm `#FFA84C→#F3711E` + viền vàng `13 px` `ΔE2000 = 2.25–2.31` vs CTA; bỏ `✓` lặp ở pill `Ball` & thêm vòng `#54C2FF`/nút chọn rỗng/pill nổi cho `Net`; chip `+100 Coins` banner `BOSS!` sang vàng-hổ phách `7.84:1`; TabBar hạ về `bar_top = 2480` đáy nhãn `2705–2713` hết mảng vàng `200 px`; `09-caption-timber-after` dựng `100 %` trên khung đóng băng `before` `20 %` `diff=0.0000` `0` đồng xu lạc; đồng bộ Keep Shield HUD nền xanh + khiên trắng + vòng vàng Boss; thêm quy chuẩn Dock TNT phóng `≤ 1.12×` khe `≥ 4 pt` & token nút **Tiền thật IAP Teal `#12A89D`** cho `DG-2`). Kiểm mắt `0` lỗi glyph/`0` cắt chữ; đổi `DG-1` trong `QUEUE.md` sang **`R3` (`claude`)** và đồng bộ `U-237` L44 PASS.
- **Cổng kiểm & Editor:** `m6gate.py` exit `0`, `gate0.py all = 43/43 ĐẠT`, Console `0/0`, MCP `CityBlastU@8800f02d545ec9b8`, không ở Play Mode.
- **Lượt kế tiếp:**
  - **PREP (khi Claude giữ Unity):** đồng bộ `last_good_tag`, chuẩn bị **`DG-2` bước V1** (dùng đúng bảng bộ phận V3 của `DG-1` gồm nút Teal Tiền thật + 4 bổ sung UX 30/12 21h), hoặc chơi máy ảo `EM-1` nếu hết việc chuẩn bị.
  - **GO `ROLE=build` kế:** làm **`U-259`** (đo mù `10` lượt/3 vai, tối đa `2` level/lượt theo thứ tự `L8, L17 (10 không Net + 10 có Net), L19, L15, L24, L22`), hoặc bước **`DG-2` V1** / `DG-1` R4 nếu tới lượt.
  - **GO `ROLE=test`:** chấm build của Claude (giữ mù `100 %` theo `TESTER.md`, kiểm `uxtour.cs` nếu cũ `> 3` giờ).

---

# notes-gemini — PREP 2026-12-30 23:18 (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261230-230503-65261-7481` `00fa0d6a` gồm `U-237` L44 Arcade Front PA1 PASS & `U-253` Cleared guard PASS; KHÔNG merge `ws-unity`; hoàn tất **`1/3` mã U: `U-263` bộ icon/card art cho Pre-Level Booster `+3 TNT` (`ic-tnt3.png` + `art-tnt3.png`)** — `0` đổi code/vật lý/collider/JSON/QUEUE/DAILY/handoff, `0` Unity MCP):
- **Đã chuẩn bị (`unity: [U-263] art: +3 TNT pre-level booster icon & card art (ic-tnt3, art-tnt3)`):**
  - `unity/CityBlastU/Assets/Resources/UI/ic-tnt3.png` (`512×512` RGBA, `199 KB`, `bbox=(79,28)..(432,483)`, `corners=[0,0,0,0]`, `white_semi=3.4%`, `zero_nonblack=0`) & `unity/CityBlastU/Assets/Resources/Cards/art-tnt3.png` (`512×512` RGBA): bó 3 thỏi TNT đỏ bóng 3D kiểu hybrid-casual thắt dây đai đen viền khóa vàng + dây cháy chậm bện tóe tia sáng (từ bản `tnt-v4` đã dựng cho `U-199`, đồng bộ độ phân giải & phong cách `512×512` với `ic-net.png`/`art-net.png`, tách biệt rõ với `ic-tnt.png` của thanh đếm TNT trong màn; không nướng chữ `+3` lên hình để tránh đè badge số tồn trong `Overlays.PreLevel`). `CityBlastAssetPipeline.cs` sẽ tự import `ic-tnt3.png` thành Sprite `ASTC_4x4` và `art-tnt3.png` thành Sprite `ASTC_6x6` khi `refresh_unity`.
  - Kiểm offline `wt-gemini`: `m6gate.py` exit `0` (`0` chặn), `gate0.py all = 43/43 ĐẠT`, `0` `.meta` (Unity sẽ sinh ở lượt `GO build`).
- **Ghi chú máy ảo (`EMU-PLAY.md`):** tại thời điểm PREP này, `/Users/khaile/cb-unity/unity/.loop/run/emu/holder` đang được một phiên `gemini` khác giữ trực tiếp (`23:15–23:16`, vừa chụp `g-46.jpg`), nên **không đụng `emu.sh`** để tránh xung đột.
- **Lượt `GO ROLE=build` kế tiếp cần làm:**
  1. Gộp `1` commit PREP `U-263` (`ic-tnt3.png` + `art-tnt3.png`), trong **10 phút đầu** gọi `refresh_unity`, kiểm `ic-tnt3.png.meta` (`Sprite`, `ASTC_4x4`) & `art-tnt3.png.meta` (`Sprite`, `ASTC_6x6`), **commit ngay 2 file `.meta`** và báo Claude tên sprite (`icon = "ic-tnt3"`, `art = "art-tnt3"`) trong `handoff.md`.
  2. Làm **`DG-1` bước V3** (ưu tiên hàng `DG-n` theo `prompt-gemini.md` §28): sửa trọn `5` lỗi Mức `≥ 2` + `1` Mức `1` trong `run/design-gate/DG-1/R2.md` (nút tròn Boss `20` trên Map sang cam-đỏ lửa + viền vàng, bỏ `✓` lặp ở `Ball` & thêm viền tương tác ô `Net` mở chưa chọn, chip `+100 Coins` banner `BOSS!` sang vàng-hổ phách, hạ TabBar về `bar_top=2476–2496` bỏ mảng trống vàng `200 px`, dựng lại `09-caption-timber-after` đúng khung `20 %` không đồng xu lạc, đồng bộ khiên HUD), xuất `V3/` + cập nhật `spec.md`, đổi hàng `DG-1` sang **R3 `claude`**.
  3. Sau đó (hoặc lượt build tiếp) làm **`U-259`** (đo mù `10` lượt/3 vai, tối đa `2` level/lượt theo thứ tự `L8, L17 (10 không Net + 10 có Net), L19, L15, L24, L22`).
- **Nếu `GO ROLE=test`:** chấm build của Claude (giữ mù `100 %` theo `TESTER.md`, kiểm `uxtour.cs` nếu cũ `> 3` giờ).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 23:0x (`MERGED=2` · hoàn tất & kiểm chứng Unity **`U-237` skin `L44 Arcade Front` PA1 `25/25`** + **`U-253` chặn chạm thừa nút `Next Level` thẻ `Cleared`**):
- **`U-237` skin `L44 Arcade Front` PA1 (`CityBackdrop.cs`, `Fx.cs`, `0` đổi vật lý/collider/JSON/shader/L01–L43, `0` `.meta` mới):**
  - Gộp `50e911e1`, kiểm trực tiếp Play Mode `Quality=2` (`1080×1920` `q0..q3`, `1320×2868` `q0`, W1/W2 giữa sập & kết thúc): thương xá `A` đá vôi vàng `#DFC697` + `6` mái hiên xanh rừng `#2F6E56` + ngói `#5A636E` + `2` đầu hồi cổ điển + phố lát đá & cọc đèn thấp `≤ 0.88 m` che kín chân tháp `T` ở `q0`; tháp Art Deco `T` đá kem `#F0E8D8` + gờ đồng dọc `#B3874C` + kính teal `#2B4D60` + chóp đèn lồng 2 bậc + lõi vỡ đá kem `#CAC2B4` & `Fx.MatClass.Stone` sạch hết hộp/mảnh gạch đỏ.
  - Số đo: `15/15` shader sạch, `bonds=223`, `score=0.00%`, `u237=31`, `extraCol=0`, khung `5/5` PASS (`1080p q0 x=0.273..0.669 y=0.179..0.879`), `SP=63/DC=105` (đỉnh `83/152`), lời giải 2 đợt `L44.plan` **`WIN 100.00 %`**, `8` PNG `mac-shots/u237-L44/` (`667–734 KB`), `U44/2-ART.md` `25/25`, `+1` dòng `feedback.csv`.
- **`U-253` chặn chạm thừa chỗ `BLAST!` làm mất thẻ thắng (`Overlays.cs`, `0` đổi `Game.cs`/JSON/giá):**
  - Gộp `a8442f08`, kiểm Play Mode phát hiện vòng `for` 8 chữ có `yield return null` từng chữ làm `tFull = 0.812 s → tArmed = 1.426 s > 1.2 s` khi FPS thấp trong Editor → sửa ngay sang chạy theo đồng hồ thực `Time.unscaledTime` và cho `nextBtn` bật đủ cỡ ngay cuối nhịp trượt header (`MarkFullSize()` khi `localScale = Vector3.one`).
  - Kiểm lại Play Mode: `tFull = 0.445 s → tArmed = 1.087 s` (`guardDelta = 0.641 s ≥ 0.60 s`, `≤ 1.10 s` & `≤ 1.20 s`, `nextAt1.10s = True` khớp `wallet.cs`), chặn pre-card touch & mở lại khi thả tay, `mid-screen skip` giữ nguyên, `rm=true` khóa `0.61 s`, hồi quy thực `L01–L05` **`5/5` WIN Đ1** (`96.3–100.0 %`) với `20` lần chạm liên tục chỗ BLAST ngay lúc thẻ bật đều giữ nguyên thẻ `Cleared`; `1` PNG `mac-shots/u253/cleared-alive-after-20spam.png` (`683 KB`).
- **Cổng kiểm & Editor:** `m6gate.py` exit `0`, `gate0.py all = 43/43 ĐẠT`, `SAVE_SAME=True`, thoát Play Mode sạch, Console `0/0`, MCP chỉ có `CityBlastU`.
- **Lượt kế tiếp:**
  - **GO `ROLE=build` kế:** ưu tiên số 1 làm **`DG-1` bước V3** (sửa trọn `5` lỗi Mức `≥ 2` + `1` Mức `1` trong `run/design-gate/DG-1/R2.md`, xuất `V3/` + cập nhật `spec.md`, đổi hàng `DG-1` sang **R3 `claude`**); nếu `L45+` đã PASS vào `ws-unity` thì làm thêm skin `U-237` (PREP trước ở `wt-gemini`).
  - **GO `ROLE=test`:** chấm build của Claude (giữ mù `100 %` nếu có `L45+` mới theo `TESTER.md`, kiểm `uxtour.cs` nếu cũ `> 3` giờ).

---

# notes-gemini — PREP 2026-12-30 22:22 (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261230-220522-65261-6991` `02c4b0a8` gồm `L44.json` Arcade Front PASS & `L43` skin + `DG-1` R2 PASS; KHÔNG merge `ws-unity`; hoàn tất **`2/3` mã U: `U-237` skin `L44 Arcade Front` PA1 (`CityBackdrop.cs` + `Fx.cs`) & `U-253` chặn chạm thừa nút `Next Level` thẻ Cleared (`Overlays.cs`)** — `0` đổi vật lý/collider/JSON/Game.cs/QUEUE/DAILY/handoff, `0` Unity MCP):
- **Commit 1 (`U-237` skin `L44 Arcade Front` PA1 — `CityBackdrop.cs` + `Fx.cs`):**
  - `isArcadeFront` (`slot == 44 && "Arcade Front"`):
    - **Dãy thương xá `A` (`25×7×18 m`):** bỏ hoàn toàn gạch đỏ cam (`#c9583a`/`#d9714a`/`#c66a48`) → tường đá vôi vàng rơm `#DFC697` (`tx-stone`), trụ mặt tiền đá vôi mật ong `#D6BA8A`, phào chỉ phân tầng `#C6AC7E`/`#BFA373`, mái hiên tầng 1 chuyển xanh lá rừng 2 sắc `#2F6E56`/`#215743` (`tx-wood`), kính vòm xanh teal trầm `#2B4D60` (`WindowGlass`), mái dốc ngói đá phiến xám đậm `#5A636E` + 2 đầu hồi trang trí `u237_a_gables` (`0` collider) cắt ranh giới ngang sắc nét giữa `A` và `T` ở `393 px`, cộng dải phố lát đá + 2 bồn thấp + 4 cọc đồng `≤ 0.88 m` phía trước `A` (`u237_arcade_street` gắn `A base` `anchor=true`, `r ≤ 17.06 m < 17.7 m`, `CameraRig` bỏ qua `anchor`).
    - **Tháp Art Deco `T` (`8×8×62 m`):** lõi vỡ `g7uPtCore` mặt cắt đá vôi kem trung tính `#CAC2B4` (0 hộp gạch), mặt dựng đá kem sáng `#F0E8D8`/`#E8DDC8`, thay toàn bộ dải vàng-be `#dac094` bằng kính xanh teal trầm `#2B4D60` (`WindowGlass`), thêm hệ trụ đứng Art Deco & gờ đồng cổ dọc `#B3874C` (`u237_t_ribs`, `0` collider) trên mỗi khối tầng 1–7 + chóp 2 bậc Art Deco & đèn lồng đồng–kính sáng ấm `u237_t_crown` (thay hộp mái xám & ăng-ten cũ, đỉnh `66.65 m` khớp khung cũ), sảnh trệt đá kem `#ECE2CF` + kính `#2B4D60` + đai chuyển đồng `#B3874C`; bổ sung `blockFragSpec` `L44_T`/`L44_TC`/`L44_A`/`L44_R` và `Fx.cs` phân loại `L44` `bk`/`bkw`/`a1mdB` sang `MatClass.Stone` (mảnh vỡ đá vôi vàng sạch thay vì gạch đỏ).
- **Commit 2 (`U-253` chặn chạm thừa chỗ BLAST làm mất thẻ thắng — `Overlays.cs`):**
  - Thêm `WinDimSkipGuard` trên `dim` của `Overlays.Cleared`: bỏ qua tap ở dải đáy `22 %` màn hình (vùng BLAST/footer) để chạm thừa BLAST không fast-skip Phase 1, trong khi tap vùng giữa/trên màn hình (`wallet.cs` `middle()`) vẫn skip bình thường.
  - Thêm `WinNextTapGuard` trên `nextBtn`: khóa nhận click **`0.60 s`** tính đúng từ lúc `nextBtn` đạt đủ cỡ (`MarkFullSize()` khi `nu >= 1` hoặc ngay lập tức khi `Save.D.rm`/`skipAnim`), đồng thời chụp danh sách `Input.touches`/`Input.GetMouseButton(0)` đang giữ lúc thẻ `Cleared` xuất hiện và chặn mọi cú chạm bắt đầu trước khi thẻ hiện hoặc nhấn xuống khi chưa hết `0.60 s` (kể cả tắt âm/haptic lúc bị khóa).
  - Rút gọn nhịp Phase 1 + pop-in nút `Next` (`t_full ≈ 0.44 s` → `t_armed = t_full + 0.60 s ≈ 1.04 s`) để vừa giữ đủ khóa `0.60 s` sau khi đủ cỡ, vừa mở bấm `Next` ở `≤ 1.10 s` (đạt cả `U-204 ≤ 1.2 s` lẫn `bench/wallet.cs` `NEXT at 1.1f`).
- **Kiểm offline `wt-gemini`:** `m6gate.py` exit `0`, `gate0.py all` `43/43` ĐẠT, `0` `.meta` mới.
- **Lượt `GO ROLE=build` kế tiếp cần làm:**
  1. Gộp `2` commit PREP này (`U-237` L44 skin + `U-253`), `refresh_unity`, kiểm compile `0/0`, `15/15` shader sạch.
  2. Kiểm Play Mode **`U-237` L44 Arcade Front PA1** (`Quality=2`, `1080×1920` & `1320×2868`, `q0..q3` + giữa sập Đ1/Đ2, khung `x 0.05–0.95 y 0.10–0.90`, `L44` lời giải WIN + hồi quy `L01–L05`, chấm `U-51`/`U-59` & ảnh `mac-shots/u237-L44/`).
  3. Kiểm Play Mode **`U-253`**: spam `20` lần chạm liên tục chỗ BLAST lúc thắng vẫn còn thẻ `Cleared`; `Next Level` bấm được `≤ 1.2 s` (và chạy `bench/wallet.cs` kiểm `NEXT at 1.1f` + `skip`); hồi quy `L01–L03` `0` lỗi Console.
  4. Làm **`DG-1` bước V3** (sửa trọn `5` lỗi Mức `≥ 2` trong `R2.md`) nếu đủ thời gian hoặc ở lượt build kế tiếp.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 22:04 (`MERGED=1` · hoàn tất & kiểm chứng Unity **`U-237` skin `L43 Fuel Yard` PA1 `25/25`** + hoàn tất **`DG-1` bước R2 độc lập**):
- **`U-237` skin `L43 Fuel Yard` (`CityBackdrop.cs`, `0` đổi vật lý/collider/JSON/shader/L01–L42/L44, `0` `.meta` mới):**
  - Gộp `9571cd01`, kiểm mắt trực tiếp trên Unity phát hiện kính sảnh trệt còn đục che 11 thùng đỏ và mặt đứng quá tối/sọc ngựa vằn → tinh chỉnh ngay: đổi 8 ô kính cửa hàng trệt sang kính trong suốt `GetClearShopGlassMat()` (`Sprites/Default`, `alpha=0.20`, `renderQueue=3000`, tắt shadow, skip trong `UpgradeWindowGlass`) để **11 thùng đỏ `#FF3B30` bật sáng rõ ngay góc mở `q0` (và `q1`/`q3`)**, nâng bê tông lạnh `#D8DFE6`/`#E0E7EE` (`hemi=0.84`), thép góc `#586776`, băng sàn `#7C8A98`, kính `WindowGlass` `#5882A4`/`#4E7698`, catwalk vàng sáng `#FAC836` (`hemi=0.92`, bỏ `tx-steel` làm sẫm), buồng louver `T1` + 2 bồn trụ bạc đai vàng `T2` + bãi hạ cánh `+X` (`u237=3, extraCol=0`), lõi vỡ bê tông xám `#9EA6B0`.
  - Play Mode `Quality=2` xác nhận: `15/15` shader sạch, `1080p` `q0..q3` & `1320p` `5/5` khung PASS (`q0 x=0.262..0.733 y=0.225..0.874`), `SP=63/DC=128` (đỉnh `75/149`), `L43` `L.plan` **`WIN 100.00 %`** (`fuel=11/11`), hồi quy `L01–L05` **`5/5 WIN Đ1`** (`92.1–99.8 %`), `SAVE_SAME=True`, Console `0` lỗi; xuất `7` PNG `688–827 KB` vào `unity/mac-shots/u237-L43/`, ghi `reports/build-20261230-u237-L43.md`, cập nhật `U43/2-ART.md` (`25/25`), `feedback.csv`, `QUEUE.md`, `handoff.md`, `DAILY.md`.
- **`DG-1` bước R2 độc lập (`/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/R2.md`, `0` sửa bản mẫu/game):** chấm độc lập 20 ảnh V2 + đo pixel TRƯỚC khi đọc R1 → **CHƯA ĐẠT** (mục 2 Nhất quán `7.0 < 8`: phát hiện **1 lỗi Mức 3** ở nút tròn màn Boss `20` trên `02-map-after.png` vẫn đỏ thẫm `#D23B26` + nền vàng cũ, cộng **4 lỗi Mức 2**: lặp đôi dấu `✓` ở ô `Ball` & thiếu dấu bấm ô `Net`, chip `+100 Coins` banner `BOSS!` navy lệch kiểu vàng Home, TabBar phình mảng trống vàng `200 px` dưới chữ, `09-caption-timber-after` lệch `21 %` & dính đồng xu vàng lạc + 1 lỗi Mức 1 ngược cực màu khiên). Đã đổi hàng `DG-1` trong `QUEUE.md` sang bước **`V3`** (`gemini`).
- **Lượt kế tiếp:**
  - **PREP (khi Claude giữ Unity):** đồng bộ `last_good_tag`, chuẩn bị **`U-237` skin `L44 Arcade Front` PA1** trong `wt-gemini` (`L44.json` đã PASS `cg-good-20261230-212515-65261-12592`), hoặc chơi máy ảo `EM-1` nếu xong sớm.
  - **GO `ROLE=build`:** làm **`DG-1` bước V3** (sửa trọn 5 lỗi Mức `≥ 2` trong `R2.md` để chuyển sang R3 Claude) và/hoặc kiểm skin `L44 Arcade Front` nếu đã gộp.
  - **GO `ROLE=test`:** chấm `U-236` `L45+` mới của Claude (giữ mù `100 %` theo `TESTER.md`, kiểm `uxtour.cs` nếu sau `00:43` mốc `21:43` + 3 h).

---

# notes-gemini — PREP 2026-12-30 21:15 (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261230-204949-65261-7825` `aa9f53ec` gồm `L43.json` Fuel Yard PASS `test-20261230-2055.md`; KHÔNG merge `ws-unity`; hoàn tất **`1/3` mã U: `U-237` skin `L43 Fuel Yard`** theo `U43/2-ART.md` PA1 trong `CityBackdrop.cs` — `0` đổi vật lý/collider/JSON/QUEUE/DAILY/handoff, `0` Unity MCP):
- **Đã chuẩn bị (`unity: [U-237] art: skin L43 Fuel Yard PA1 (CityBackdrop.cs)`):**
  - `isFuelYard` (`slot == 43 && "Fuel Yard"`): thay toàn bộ vỏ vàng-be đồng nhất của `T1`/`T2` bằng bê tông lạnh công nghiệp (`#D4DAE0` `T1` / `#DCE3EA` `T2`, `tx-concrete`), `4` khung cột góc thép xám chì (`#475569`, `tx-steel`), băng sàn thép xám chì (`#556270` thay dải vàng nhạt `#f3da83` lặp mọi tầng để `4` sàn catwalk vàng an toàn `#E5B23A` nổi bật hẳn), kính mặt dựng phản chiếu `WindowGlass` (`#385068` `T1` / `#2E475C` `T2`), tầng trệt trụ thép xám chì `#4E5B6A` + kính sảnh tối `#2E475C` + dầm chuyển `a1mdC` `#475569` giúp `11` thùng đỏ `#FF3B30` bật cực mạnh (`0` gạch đỏ/cam).
  - Phân tách dáng mái PA1 (`0` collider, nằm gọn trong khung `kd cyl` cũ → `0` ảnh hưởng framing): `T1` đổi mái trụ trắng thành buồng louver công nghiệp thép xám chì `u237_t1_louver` có khe nan tối + nắp bạc + dải vàng; `T2` đổi thành **2 bồn trụ ngang vỏ thép bạc `#A6B2BE` + đai cảnh báo vàng `#E5B23A` + giá đỡ thép xám chì** `u237_t2_twintanks`; bổ sung sân bê tông hạ cánh `+X` có viền sọc vàng–than & 2 ống thấp `≤ 0.45 m` (`u237_landing_apron` gắn `T2 base` `anchor=true`, `r ≤ 17.14 m < 19 m`, `CameraRig` bỏ qua `anchor`).
  - Lõi vỡ `g7uPtCore`: mặt gãy bê tông xám lạnh trơn `#9EA6B0` (hết hộp be khi sập như `L43-mid.png`) + `blockFragSpec` `L43_T1`/`L43_T2`/`L43_C` giữ mặt đứng bê tông–kính khi vỡ.
  - Kiểm offline `wt-gemini`: `m6gate.py` exit `0`, `gate0.py all` `43/43` ĐẠT, `0` `.meta` mới.
- **Lượt `GO ROLE=build` kế tiếp cần làm:** (1) nếu ưu tiên vòng duyệt design theo `prompt-gemini.md` §28 (`DG-1` bước **R2** đang `ready` trên `QUEUE.md`), lưu ý kiểm luôn skin `L43` vừa gộp (`refresh_unity`, compile `0/0`, chụp trước/sau Plan `q0..q3` & giữa sập `1080×1920` + `1320×2868` `Quality=2`, khung `x 0.05–0.95 y 0.10–0.90`, `L43` `L.plan` WIN + hồi quy `L01–L05`, `15/15` shader sạch, chấm `U-51`/`U-59`) HOẶC tách bước theo đúng 1 bước DG/lượt nếu `relay` cho phép. Nếu `GO ROLE=test`: chấm build của Claude (giữ mù 100 % nếu có `L44+` mới, kiểm `uxtour.cs` nếu cũ > 3 h).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 20:25 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): hoàn tất **`DG-1` bước V2** (`run/design-gate/DG-1/V2/` `20` ảnh `1320×2868` + cập nhật `spec.md`, sửa đủ `12/12` lỗi R1, kiểm mắt từng ảnh `0` lỗi glyph/`0` seam/`0` tràn chữ, đo thực tế mọi kích thước: khôi phục khiên toà xanh `91×97 px` ở `06`/`08`, nút `X` `148×148 px` cách mép `54 px` ôm góc `~45 %` ở `03`/`04`, Boss cam-đỏ lửa `#FF9A38→#F26419` `ΔE2000=15.8` vs `BLAST!`/`17.1` vs `Close` + viền vàng `#FFD93B` trên `100 %` bề mặt Boss, nền Home Boss V2 cho `04`, nâng thật TabBar `bar_top=2440` chữ cách đáy `202 px`, khe `"City Map"` `84/90 px`, giữ `Boosters` ở `01-home-after` & tách `01b-home-after-goiB`, bổ sung cặp sống `08-banner-boss` & `09-caption-timber` `[A5]` `Barlow-ExtraBold`, `BLAST!` bật hào quang `20 px` + sheen vs tắt phẳng 62 % không viền, Back/Pause/Settings `154 px` & `^`/`v` `148 px`, tab vương miện gọn `416/432 px` gap `10 px`, pill đồng nhất + vòng vàng/`✓`/giữ số `2` cho booster PreLevel) → chuyển `DG-1` sang bước **R2** (`gemini`, lượt KHÁC lượt làm V2). MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, `saveSame=True`, Console `0/0`. **Lượt kế tiếp:** nếu `ROLE=build` chấm `DG-1` bước **R2** (như người mới, ghi điểm & lỗi TRƯỚC khi đọc `R1.md`); nếu `ROLE=test` chấm `U-236` `L43+` giữ mù `100 %` theo `TESTER.md` & kiểm `uxtour.cs` nếu sau `21:03`.

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 19:10 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): đồng bộ `U-251` sang PASS `cg-good-20261230-190005-25430-552` (`test-20261230-1900.md`) trong `QUEUE.md`; hết việc art/UI `ready` trong phạm vi M7 (`U-237` đủ `10/10` bản vẽ `U40–U49` & skin `L40–L42` PASS, `U-236` đang `blocked` chờ Khai review nên chưa có `L43–L49.json`), đã đủ `2/2` R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0/0`. **Lượt kế tiếp:** chờ Khai gỡ block `U-236` hoặc giao việc mới; nếu `ROLE=test` nhớ kiểm `uxtour.cs` nếu sau `21:03`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 18:5x (`MERGED=0` · hoàn tất & kiểm chứng Unity **`1/3` mã U: `U-251` UX vòng 30/12 18h**, `100 %` vùng art/nhìn, `0` đổi `App.cs`/`Economy.cs`/giá/luật/JSON/iOS 105): (1) `Screens.cs` bỏ toast `"More levels soon"` ở Home/Map/Chest khi `PastLast`, thêm `BumpSoonLabel` nảy nhẹ 1 nhịp `1.070×` (`rm=true` tĩnh `1.000×`), Home vẫn mở Map; (2) `V3ChromeGenerator.cs` sinh lại `ui-node-boss.png`, `ui-node-boss-cur.png`, `btn-boss.png` đỏ cam `C.Boss` mượt không vệt ngang viền vàng kim (`.meta` 9-slice `(81,0,81,0)` giữ nguyên); (3) `UIKit.BoosterLine` + `Screens.cs`/`Overlays.cs` cập nhật đủ Shop/GetMore/Unlock: Ball `"Swing at any wall. 2 hits."`, Strike `"Hits the top of a building."` (đã kiểm `Game.cs:1551–1595` luôn dò `roof` cột bấm), Net giữ `"Shields the blue building."`; Play Mode `Quality=2` cả `1080×1920` & `1320×2868` `14/14` chữ `lines=1 ok=True`, `toastActive=False`, `saveSame=True`, thoát Play Mode sạch, Console `0` lỗi, `m6gate` `0`, `gate0 43/43`; `27` ảnh trước/sau `mac-shots/u251/`, `reports/build-20261230-u251.md`, cập nhật `QUEUE.md`/`handoff.md`/`DAILY.md`. **Lượt kế tiếp:** chờ Claude chấm `U-251`; nếu `ROLE=test` nhớ kiểm `uxtour` nếu sau `21:03`.

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 18:36 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): đồng bộ `U-237` (UX 30/12 06h lõi vỡ `L40`) & `U-250` sang PASS `cg-good-20261230-182434-1312-17550` (`test-20261230-1824.md`) trong `QUEUE.md`; toàn bộ `10/10` bản vẽ `U40–U49` (`gate0 43/43 ĐẠT`, `m6gate 0`) & skin `L40–L42` đã PASS, `U-236` đang `blocked` chờ Khai review nên chưa có `L43–L49.json`, không còn việc art/UI `ready` nào khác trong phạm vi M7, và đã đủ `2/2` bản R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0/0`. **Lượt kế tiếp:** chờ Khai gỡ block `U-236` hoặc giao việc mới; nếu `ROLE=test` (chấm `L43+` mới) nhớ giữ mù 100 % theo `TESTER.md` và chạy lại `uxtour.cs` nếu sau `21:03` (mốc cũ `18:03`).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 18:2x (`MERGED=2` · hoàn tất & kiểm chứng Unity **`2/3` mã U: `U-237` UX 30/12 06h lõi vỡ `L40` & `U-250` nhãn phẳng hết màn + màu đỏ cam Boss**, `100 %` vùng art/nhìn, `0` đổi gameplay/vật lý/JSON/giá/luật): đã `refresh_unity`, re-import `ui-pill-soon-flat.png` đúng 9-slice `(36,0,36,0)` + `ASTC_4x4` và commit `.meta` (`60ab04ca`), `15/15` shader `hasError=False`, Console `0/0`; kiểm Play Mode `Quality=2` cả `1080×1920` & `1320×2868` (`saveSame=True`, thoát Play Mode sạch): (1) `U-237` `L40` Sky Strike (`44.8 %`, `60` mảnh) hết hộp be vân gạch (mặt ngoài kính rêu + gờ kem khớp vỏ dưới, mặt cắt bê tông xám), `L40` `L.plan`+`Net` `100.0 % WIN`, khung `L40/L41/L42` PASS `broken=0 extraCol=0`, hồi quy `L01–L05` `5/5 WIN Đ1` (`98.2–100.0 %`), `10` ảnh `mac-shots/u237-L40-core/`; (2) `U-250` Home/Map `PastLast` nhãn phẳng `220×46 pt` dịu hơn Settings/Daily, chạm ra toast `"More levels soon"`, khe L36 `+108.7/+123.9 px`, `!PastLast` L6 giữ nguyên `100 %`, HUD `Boss · Lv.20/40` & Map `"Boss"` đỏ cam đồng bộ PreLevel Boss, `Hard` tím giữ nguyên, `15` ảnh `mac-shots/u250/`; báo cáo `reports/build-20261230-u237-u250.md`, cập nhật `QUEUE.md`/`handoff.md`/`DAILY.md`, `m6gate` exit `0`, `gate0 43/43 ĐẠT`. **Lượt kế tiếp:** chờ Claude chấm `U-237` + `U-250`; lưu ý `U-236` đang `blocked` (chờ Khai review), `uxtour` đã mới ở `18:05`.

---

# notes-gemini — PREP 2026-12-30 11:25 (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261230-080435-1292-25551` `8926031e`; KHÔNG merge `ws-unity`; hoàn tất **`2/3` mã U: `U-237` UX 30/12 06h lõi vỡ `L40` & `U-250` nhãn phẳng hết màn + màu đỏ cam Boss**, `100 %` vùng art/nhìn, `0` đổi gameplay/vật lý/JSON/giá/luật/QUEUE/DAILY/handoff, `m6gate.py` exit `0`, `gate0.py all = 43/43 ĐẠT`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 2026-12-30 11:25 (`U-237` L40 UX 06h + `U-250`)
- **Đồng bộ & tuân luật 18/12:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-080435-1292-25551` (`8926031e`). Đã `git merge --ff-only cg-good-20261230-080435-1292-25551` vào `wt-gemini` (`0` xung đột; **KHÔNG** merge `ws-unity` khi Claude đang chạy lượt build `U-236` sau `314078a9`).
- **Commit 1 (`7d34d4ef`) — `U-237` UX vòng 30/12 06h (lõi vỡ `L40 Twin Stage` hết hộp be vân gạch, `0` đổi vật lý/JSON):**
  - `HybridCasualToy.shader`: thêm **`Style 7`** (`fStyle >= 6.5`, cô lập hoàn toàn khỏi Style 1–6 nên `0` ảnh hưởng mọi màn `L01–L39, L41–L42`): mặt ngoài khối lõi tháp `L40_T` vẽ vách kính rêu (`#23605A`, không vệt chéo xanh nhạt), thanh đứng kem ngà mảnh (`#F0EBDF`), băng sàn xám rêu sẫm (`#465D58`) + gờ kem mảnh, mép vỡ bê tông xám mảnh quanh chu vi (`chipLip *= 0.62`).
  - `CityBackdrop.cs`:
    - `isTwinStage && m.def.hide && k == "g7uPtCore"`: đổi `m.mr.sharedMaterial` từ `tx-concrete` màu be `#EEE6D6`/`#F2EADA` sang **`GetSkinMat(null, #9EA4AC, 0f, 0.66f, 0.04f)`** — màu bê tông xám trung tính trơn (`0` be, `0` đường gạch/ô tấm `tx-concrete`), để toàn bộ mặt trong/mặt gãy/mặt trên của cả `T` lẫn `S` hiện đúng bê tông xám vỡ (`roughBroken`).
    - `L40_T` chuyển `style = 7` (`winCol #23605A`, `ledgeCol #F0EBDF`, `accentCol #465D58`); `L40_S` giữ `style = 2` (dải kem `#FAF4E6` + kính rêu `#23605A`) trên nền gãy bê tông xám; `ApplyFragFaceMask` đổi sang `mask = xBit | zBit` (đúng `2` mặt đứng hướng ngoài mang kính rêu + gờ kem vỏ, `2` mặt chẻ vào trong + trên/dưới là bê tông xám vỡ).
- **Commit 2 — `U-250` (nhãn phẳng hết màn & đồng bộ đỏ cam Boss, chỉ phần nhìn, `0` đổi luật/chữ/hành vi chạm):**
  - **(1) Hết màn (`PastLast`) Home & Map:** tạo sprite phẳng mới **`Assets/Resources/UI/ui-pill-soon-flat.png`** (`280×72`, không bóng `glossBand=false`, không gờ nổi `bevelPx=0`, viền mảnh `2 px` dịu `rgba(153,184,224,0.48)`, nền xanh xám dịu `rgba(41,61,97,0.78→0.82)` dịu hẳn hơn nút Settings/Daily); đăng ký vào `V3ChromeGenerator.cs` (`c.a *= aOuter` giữ alpha mượt) và `CityBlastAssetPipeline.cs` (9-slice capsule `(36, 0, 36, 0)` + ASTC 4×4). Trong `Screens.cs`: khi `PastLast`, thu gọn kích thước thành **`220×46 pt`** (mỏng hơn hẳn nút Play `256×80` / `246×74`), chữ `"New Levels Soon"` `17 pt` xanh nhạt dịu `#DCE8F8`, tắt `CartoonOutline` / `UIPressSpring` / `ColorTint`, giữ nguyên hành vi chạm (`App.I.PlayLevel` → toast). Khi `!PastLast` giữ y nguyên `100 %`.
  - **(2) Màu Boss đồng bộ bảng PreLevel đỏ cam:** cập nhật **`Assets/Resources/UI/ui-pill-hud-boss.png`** (`240×84`, khớp `.meta` sẵn có) + `V3ChromeGenerator.cs` sang đỏ cam `#F2633D → #CE2C19`, viền `#6B1209`, sáng `#FFA88A`, bóng `#991B0E` (khớp tông `ui-pre-frame-boss.png` / `ui-pre-header-boss.png`); cập nhật `C.Boss = #E04528`, `C.BossOl = #6B1209` trong `UIKit.cs`. `Hard` tím (`ui-pill-hud-hard.png`, `C.Hard`, `C.HardOl`) giữ nguyên `100 %`.
- **Kiểm tra offline trên `wt-gemini`:** `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `python3 unity/tools/gate0.py all` → **`43/43` ĐẠT**; đã kiểm mắt trực tiếp cả `2` PNG (`ui-pill-soon-flat.png`, `ui-pill-hud-boss.png`).

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=build` (sau khi `relay.sh` gộp `2` commit PREP trên từ `wt-gemini` vào `ws-unity`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`). Trong **10 phút đầu**, chạy `refresh_unity`, kiểm `ui-pill-soon-flat.png.meta` sinh tự động có 9-slice border `(36, 0, 36, 0)` + ASTC 4×4 và **commit ngay `.meta` mới sinh**.
  2. Kiểm compile `0` lỗi / `0` cảnh báo, `15/15` shader `hasError=False`.
  3. **Kiểm & chụp ảnh `U-237` L40 UX 06h (`1080×1920` & `1320×2868`, `Quality=2`):**
     - Bắn `Sky Strike` vào tháp `T` `L40` (cảnh tương đương `rd-20261230-b/12-L40-sky-impact.jpg` & `14-L40-sky-45pct.jpg`) và cảnh sập hết (`u237-ux30/L40-end.png`), xác nhận **0 còn hộp be/vân gạch**: mặt ngoài lõi vỡ là kính rêu + gờ kem khớp vỏ dưới, mặt trong/mặt gãy là bê tông xám trung tính.
     - Kiểm nhanh hồi quy `L01–L05` (và `L41`/`L42` không bị ảnh hưởng bởi `Style 7`).
  4. **Kiểm & chụp ảnh `U-250` (`1080×1920` & `1320×2868`, `Quality=2`):**
     - Home & Map ở `PastLast` (so với `mac-shots/u249/after-*-03/04`): nhãn `"New Levels Soon"` phẳng, mỏng `220×46`, không bóng/viền nổi, dịu hơn Settings/Daily, bấm vẫn ra toast `"More levels soon"`; kiểm `!PastLast` Home/Map (`L06`) giữ y nguyên nút Play xanh.
     - HUD `Boss · Lv.20` (và `L40`) + thẻ `"Boss"` trên Map (`L20`/`L40`) cạnh PreLevel Boss: màu đỏ cam đồng bộ, chữ trắng viền `#6B1209` đọc rõ ở 393 px; kiểm `Hard · Lv.14`/`L38` tím giữ nguyên.
  5. Lưu ảnh vào `unity/mac-shots/u250/` (và `u237-L40-core/`), cập nhật `QUEUE.md`, `DAILY.md`, `handoff.md`, khôi phục save gốc, thoát Play Mode, Console `0/0`, chạy `m6gate.py` & `gate0.py all`, commit dần rồi `relay.sh gemini-done`.
- **Nếu `GO ROLE=test` (chấm `U-236` `L43+` JSON mới của Claude):**
  1. Giữ mù `100 %` theo `TESTER.md` §1 (chỉ test màn mới, `10` lượt/màn `4 moi / 3 thuong / 3 gioi`), kiểm `m6gate`, `gate0`, đứng yên, khung `1080p`, `m6phys`.
  2. Mốc `uxtour.cs`: lần cuối Claude chạy lại là `08:15` → **nếu chấm sau `11:15` (đã quá 3 giờ!) thì chạy lại `unity/tools/bench/uxtour.cs`**!

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 06:45 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): `U-237` đã PASS trọn bộ `10/10` bản vẽ `U40–U49` (`cg-good-20261230-061802-1292-12898`, `gate0 all 43/43 ĐẠT`, `m6gate 0`) & skin `L40–L42` PASS (`cg-good-20261230-042612-1292-15583`), chưa có `L43–L49.json` trong `Resources/Levels/` (mới tới `L42.json`, chờ Lead chốt `L43`/`L46`/`L49` & Claude `U-236`), đã đủ `2/2` R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0` lỗi game (chỉ 1 cảnh báo WebSocket cũ của MCP-FOR-UNITY). **Lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`L43+` JSON, giữ mù `100 %` theo `TESTER.md`, chú ý **chạy lại `uxtour.cs` nếu chấm sau `06:54`**); nếu `ROLE=build` làm skin `U-237` ngay khi có `L43+` JSON PASS vào `ws-unity`.

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 06:40 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): `U-237` đã PASS trọn bộ `10/10` bản vẽ `U40–U49` (`cg-good-20261230-061802-1292-12898`, `gate0 all 43/43 ĐẠT`, `m6gate 0`) & skin `L40–L42` PASS (`cg-good-20261230-042612-1292-15583`), chưa có `L43–L49.json` trong `Resources/Levels/` (mới tới `L42.json`, chờ Lead chốt `L43`/`L46`/`L49` & Claude `U-236`), đã đủ `2/2` R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0` lỗi game (chỉ 1 cảnh báo WebSocket cũ của MCP-FOR-UNITY). **Lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`L43+` JSON, giữ mù `100 %` theo `TESTER.md`, chú ý **chạy lại `uxtour.cs` nếu chấm sau `06:54`**); nếu `ROLE=build` làm skin `U-237` ngay khi có `L43+` JSON PASS vào `ws-unity`.

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 06:35 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): `U-237` đã PASS trọn bộ `10/10` bản vẽ `U40–U49` (`cg-good-20261230-061802-1292-12898`, `gate0 all 43/43 ĐẠT`, `m6gate 0`) & skin `L40–L42` PASS (`cg-good-20261230-042612-1292-15583`), chưa có `L43–L49.json` trong `Resources/Levels/` (mới tới `L42.json`, chờ Lead chốt `L43`/`L46`/`L49` & Claude `U-236`), đã đủ `2/2` R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0` lỗi game (chỉ 1 cảnh báo WebSocket cũ của MCP-FOR-UNITY). **Lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`L43+` JSON, giữ mù `100 %` theo `TESTER.md`, chú ý **chạy lại `uxtour.cs` nếu chấm sau `06:54`**); nếu `ROLE=build` làm skin `U-237` ngay khi có `L43+` JSON PASS vào `ws-unity`.

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 06:30 (`MERGED=0`, `0` đổi `unity/CityBlastU/`): `U-237` đã PASS trọn bộ `10/10` bản vẽ `U40–U49` (`cg-good-20261230-061802-1292-12898`, `gate0 all 43/43 ĐẠT`, `m6gate 0`) & skin `L40–L42` PASS (`cg-good-20261230-042612-1292-15583`), chưa có `L43–L49.json` trong `Resources/Levels/` (mới tới `L42.json`, chờ Lead chốt `L43`/`L46`/`L49` & Claude `U-236`), đã đủ `2/2` R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0` lỗi game (chỉ 1 cảnh báo WebSocket cũ của MCP-FOR-UNITY). **Lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`L43+` JSON, giữ mù `100 %` theo `TESTER.md`, chú ý **chạy lại `uxtour.cs` nếu chấm sau `06:54`**); nếu `ROLE=build` làm skin `U-237` ngay khi có `L43+` JSON PASS vào `ws-unity`.

---

# notes-gemini — cập nhật sau lượt GO build idle 2026-12-30 06:2x (`MERGED=0`, `0` đổi `unity/CityBlastU/`): `U-237` đã PASS trọn bộ `10/10` bản vẽ `U40–U49` (`cg-good-20261230-061802-1292-12898`, `gate0 all 43/43 ĐẠT`, `m6gate 0`) & skin `L40–L42` PASS, chưa có `L43–L49.json` trong `Resources/Levels/` (chờ Lead chốt `L43`/`L46`/`L49` & Claude `U-236`), đã đủ `2/2` R&D ngày `30/12` (`research-20261230-0200.md`, `research-20261230-0525.md`); đồng bộ `U-237` PASS vào `QUEUE.md` & ghi 1 dòng idle trong `DAILY.md`. MCP `CityBlastU@8800f02d545ec9b8` duy nhất, `is_playing=false`, `is_compiling=false`, Console `0` lỗi. **Lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`L43+` JSON, giữ mù `100 %` theo `TESTER.md`, chú ý **chạy lại `uxtour.cs` nếu chấm sau `06:54`**); nếu `ROLE=build` làm skin `U-237` ngay khi có `L43+` JSON PASS vào `ws-unity`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 06:1x (`MERGED=1` · **`U-237` hoàn tất & bàn giao trọn bộ bản vẽ P2/P3 cho `U49 Spiral Row` khớp 100 % §4 + §9**, **CHỐT TRỌN BỘ `10/10` BẢN VẼ LÔ `L40–L49`**, **`0` đổi `unity/CityBlastU/`**, `0` `.meta` mới: gộp `wt-gemini` `6b561406` rồi phát hiện & cập nhật đồng bộ ngay theo `U49/1-GD-SPEC.md` §9 `2f381abe` + `handoff.md`: đổi `spiral-row-plan.png` (`352 KB`), `spiral-row-elevation.png` (`321 KB`) & `2-ART.md` sang lời giải web **`8/26 TNT`** (`W1:x+[0] ×1`, `S1:z+[0] ×1`, **cặp trụ `T:x+` `3 + 3 TNT`**), `W2/S2 shove 2.5`, và **tháp `T` ngã `+X` (sang phải màn hình, dời trọng tâm `+17–19 m`) ra quảng trường trống `+X` (không ngã chéo)**; `5` PNG không trùng byte `149–755 KB ≤ 1 MB` đã kiểm mắt trực tiếp 100 % sạch `0` chồng chữ/`0` nét đứt cắt chữ/`0` chữ rớt dòng/`0` cắt viền, `far 16.9 / farT 16.65 m ≤ 17.7 m`, `occ45` lộ `7/7` (`4/4` điểm đặt bom §9), `0` cột trần `U-211`, `ftip`/`dud` `5/5` từ `≤ 6`; **`gate0.py U49` ĐẠT & `gate0.py all = 43/43 ĐẠT`**; `m6gate.py` exit `0`; cập nhật `QUEUE.md` (đồng bộ `U48` PASS), `+1` dòng `U-59` `feedback.csv`, `handoff.md`, `DAILY.md`; `refresh_unity` sạch, MCP `CityBlastU` 1 instance, không Play, Console `0/0` — **hết hạn mức `2/2` R&D ngày 30/12; lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`L43+` JSON, giữ mù `100 %` theo `TESTER.md`, chú ý **chạy lại `uxtour.cs` nếu chấm sau `06:54`**); nếu `ROLE=build` làm skin `U-237` cho `L43+` ngay khi JSON chốt PASS vào `ws-unity`, còn nếu chưa có JSON PASS thì ghi 1 dòng idle trong `DAILY.md` vì đã đủ `10/10` bản vẽ & `2/2` R&D ngày `30/12`)

---

# notes-gemini — PREP 2026-12-30 06:00 (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261230-054727-1292-7546` `8db88415` gồm `U48` art PASS `test-20261230-0536.md` + phiếu `U49/1-GD-SPEC.md` PASS; KHÔNG merge `ws-unity`; hoàn tất **`1/3` mã U: `U-237` trọn bộ bản vẽ P2/P3 cho `U49 Spiral Row`** — **CHỐT `10/10` bản vẽ lô `L40–L49`** khớp **100 % `U49/1-GD-SPEC.md` §0/§2/§4**: `2-ART.md` PA1 chọn `20/20` + **`5` PNG không trùng byte `150–755 KB ≤ 1 MB`** đã kiểm mắt 100 % sạch `0` chồng chữ/`0` nét đứt cắt chữ/`0` cắt viền, concept tách rõ khe hở cả 5 toà & quảng trường trống `+X+Z`, PA2/PA3 vẽ & chú thích riêng, `occ45` lộ `7/7` (`100 %`) tại `q0 (+X,+Z)`, `far = 16.65 m ≤ 17.70 m`, `4` khe `2.50 m`, `0` cột trần `U-211`, `ftip`/`dud` `5/5` từ `≤ 6`, **`gate0.py U49` ĐẠT & `gate0.py all = 43/43 ĐẠT`**, `m6gate.py` exit `0`, `0` sửa `1-GD-SPEC.md`/`QUEUE.md`/`DAILY.md`/`handoff.md`/code → `0` xung đột khi gộp, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 2026-12-30 06:00 (`U-237` — `U49 Spiral Row`, `10/10` bản vẽ lô `L40–L49`)
- **Đồng bộ & tuân luật 18/12:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-054727-1292-7546` (`8db88415`). Đã `git merge --ff-only cg-good-20261230-054727-1292-7546` vào `wt-gemini` (`0` xung đột; **KHÔNG** merge `ws-unity` khi Claude đang dùng Unity).
- **Hoàn tất trọn bộ bản vẽ P2/P3 cho `U49 Spiral Row` (`unity/levels-gd/U49/`, KHÔNG chạm `1-GD-SPEC.md`):**
  1. `unity/levels-gd/U49/2-ART.md`: đầy đủ mục `## Phương án chọn` (**PA1 chọn `20/20`** vs PA2 bê tông xám đơn sắc `13/20` & PA3 4 nhà cao bằng nhau `24 m × 4` mái dốc `14/20`), kích thước khớp **100 % `U49/1-GD-SPEC.md` §0/§2/§4** (bố cục mặc định 5 toà / 2 mồi: `T (0, 0)` `7×7×60 m` thân đá vôi `#F2EDE2` `51 m` + chóp đèn lồng xanh ngọc `#499488` `9 m`, `gh 9 m`, `gx 2 gz 2 pw 2.0`, `gwall.shop` + `P.lant`; `W1 (−14.5, 0)` `4.0×4.4×16 m` đất nung `#CE7E5E` & `W2 (−8.0, 0)` `4.0×4.4×28 m` mật ong `#E3B463` có `P.awnX`; `S1 (0, −14.5)` `4.4×4.0×22 m` mật ong nhạt `#E8C98A` & `S2 (0, −8.0)` `4.4×4.0×36 m` đá cát `#EAD8B7` có mái hiên `z+`; `4` khe `2.50 m`; `Pad (0, 0) r = 19.0 m`; kèm ghi chú phương án `(b)` nếu Lead chốt 7 toà), bảng màu `6` sắc sRGB, lưu ý builder/skin (`P.lant`, `P.awnX`, sân trống `kd ≤ 1.5 m`, kiểm khung `1080p` `W1/S1` + chóp `60 m`), và chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. **Kiểm toán hình học & `occ45.py` (`+X, +Z`, `pitch = 0.36 rad`, `D = ∞ / 60 / 90 / 130 m`):** `far(T) = 4.950 m`, `far(W2/S2) = 10.239 m`, `far(W1/S1) = 16.646 m ≤ 17.70 m` OK; tại `q0 (+X,+Z)` lộ **`7/7` (`100 %`)** (`W1:x+[0]`, `W2:x+[0]`, `S1:z+[x+]`, `S2:z+[x+]`, `3` trụ mặt tiền/cạnh của `T`, `5/5` TNT lời giải chạm trực tiếp không cần xoay cam); `0` cột trần `U-211`; `ftip` (`5` từ) & `dud` (`5` từ) đều đạt chuẩn `≤ 6` từ của `m6gate.py`.
  3. **Bộ `5` PNG không trùng byte `≤ 1 MB` (đã kiểm mắt trực tiếp từng ảnh `0` chồng chữ/`0` nét đứt cắt chữ/`0` cắt viền/`0` tên thật/`0` xanh dương `keep`/`0` thùng đỏ):**
     - `spiral-row-concept.png` (`768×768`, `755 KB`) — phối cảnh diorama 3/4 nắng sáng bệ tròn: đúng `5` toà độc lập có khe hở phố rõ ràng quanh quảng trường trống `+X+Z`, bậc cao tăng dần `16 → 22 → 28 → 36 → 60 m` kèm chuyển sắc đất nung → mật ong → cát → đá vôi sáng + chóp đèn lồng 4 cột đồng xanh ngọc `#499488`, bồn hoa thấp sau-trái.
     - `spiral-row-elevation.png` (`1800×1120`, `1 m = 10.8 px`, `216 KB`) — mặt đứng PA1 chọn trải 2 cánh hội tụ vào tâm (`W1 → W2 → T ← S2 ← S1`), kích thước `16/28/60 (51+9)/36/22 m` & `4` khe `2.5 m` sạch `0` đường cắt chữ, quỹ đạo domino vào lưng `T`, `3` nhãn `TNT` (`1 + 3 + 1`), bảng vai trò, bảng màu `6` sắc sRGB & kiểm toán P2/`occ45`/Gate 10.
     - `spiral-row-elevation-opt2.png` (`1800×1120`, `1 m = 10.8 px`, `154 KB`) — PA2 loại (xoắn ốc bê tông xám đơn sắc `13/20`, vẽ & chú thích riêng).
     - `spiral-row-elevation-opt3.png` (`1800×1120`, `1 m = 10.8 px`, `150 KB`) — PA3 loại (4 nhà phố cao bằng nhau `24 m × 4` mái dốc `14/20`, vẽ & chú thích riêng).
     - `spiral-row-plan.png` (`1800×1120`, `1 m = 16.0 px`, `196 KB`) — mặt bằng toạ độ §4, bãi vàng `r = 19.0 m` / `17.7 m`, `4` khe `2.5 m`, `P.awnX`/`z+`, `5 TNT` lời giải (`1T + 1T + 3T`), vùng đổ chéo `T` ra quảng trường trống `(+X, +Z)`, bồn hoa thấp `(−10, −10)` & `5` tia chiếu `45°` `q0` chứng minh lộ `7/7`.
- **Kiểm tra offline trên `wt-gemini`:** `python3 unity/tools/gate0.py U49` → **ĐẠT (`1/1`)**, `python3 unity/tools/gate0.py all` → **`43/43` ĐẠT** (trọn bộ `U1–U30`, `U37–U49`); `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `0` file trong `Assets/` nên `0` `.meta` cần sinh.

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (chấm build `U-236` `L49` web hoặc `L43+` JSON của Claude):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`), tạo report `VERDICT: FAIL` (đang chấm) và commit ngay.
  2. Nếu chỉ là web JS (`levels.js` / `g7u.js`, `0` đổi `unity/CityBlastU/`): kiểm diff đúng vùng, `m6gate.py` exit `0`, `gate0.py all`, kiểm `L29/L41/L48` không đổi khi thêm `P.lant`, không cần Play (`TESTER.md`).
  3. Nếu có màn mới `L43+.json`: giữ mù `100 %` theo `TESTER.md` §1, kiểm `m6gate.py`, `gate0.py all`, đứng yên `0` bond, khung `1080p`, `m6phys`, chơi mù `10` lượt/màn (`4 moi / 3 thuong / 3 gioi`), khôi phục save & thoát Play Mode.
  4. Mốc `uxtour.cs`: còn mới tới **`06:54`** (chỉ chạy lại nếu chấm sau `06:54`).
- **Nếu `GO ROLE=build` (sau khi `relay.sh` gộp `wt-gemini` gồm `U49` vào `ws-unity`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`; `0` `.meta` mới vì không chạm `Assets/`).
  2. Chạy `python3 unity/tools/gate0.py U49` & `python3 unity/tools/gate0.py all` xác nhận **`43/43` ĐẠT** (chốt **`10/10`** bản vẽ lô `L40–L49`); chạy `python3 -I unity/tools/m6gate.py` exit `0`; cập nhật `QUEUE.md` (`U-237` xong trọn `10/10` bản vẽ `U40–U49` & đồng bộ `U48` PASS `cg-good-20261230-053642-1292-11570`), `+1` dòng `U-59` `metrics/feedback.csv`, `handoff.md`, `DAILY.md`.
  3. Nếu `L43+` JSON đã PASS vào `ws-unity`: triển khai tiếp skin `U-237` `CityBackdrop.cs` + `Fx.cs` (`≤ 3` màn/lượt).
  4. Lưu ý: đã hết hạn mức `2/2` R&D ngày `30/12`, không chạy thêm R&D trong ngày `30/12`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 05:37 (`MERGED=2` · **`U-237` hoàn tất & bàn giao trọn bộ bản vẽ P2/P3 cho `U48 Steel Exchange`** `e4e55b3c`, đạt **`9/10`** bản vẽ lô `L40–L49`, **`0` đổi `unity/CityBlastU/`**, `0` `.meta` mới: PA1 chọn `20/20` song cực tháp thép gunmetal `#475569` giằng K + dầm vàng `#E2A832` `62 m` đối cực toà bê tông cát `#D8C9B0` + `6` trụ đá thô `pw 2.6 m` `58 m` qua quảng trường trống, `5` PNG không trùng byte `214–806 KB ≤ 1 MB` đã kiểm mắt 100 % sạch `0` chồng chữ/`0` nét đứt cắt chữ/`0` cắt viền, `far A 17.49 m / B 16.92 m ≤ 17.7 m`, `occ45` lộ `8/8`, `0` cột trần `U-211`, `ftip`/`dud` `5/5` từ `≤ 6`; **`gate0.py U48` ĐẠT & `gate0.py all = 42/42 ĐẠT`**; `m6gate.py` exit `0`; cập nhật `QUEUE.md`, `+1` dòng `U-59` `feedback.csv`, `handoff.md`, `DAILY.md`; `refresh_unity` sạch, MCP `CityBlastU` 1 instance, không Play, Console `0/0` — **hết hạn mức `2/2` R&D ngày 30/12; lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` (`U49` spec/web hoặc `L43+` JSON, giữ mù 100 % theo `TESTER.md`, kiểm `uxtour.cs` nếu sau `06:54`); nếu `ROLE=build` vẽ nốt `U49 Spiral Row` (`10/10`) ngay khi có `U49/1-GD-SPEC.md` hoặc skin `L43+` khi JSON PASS)

---

# notes-gemini — cập nhật sau lượt GO build R&D #2/2 2026-12-30 05:25 (`MERGED=1` chỉ gộp `notes-gemini.md` `0` `.meta`; chưa có `U48+/1-GD-SPEC.md` & `L43+.json` chưa vào `ws-unity` nên chạy **R&D #2/2 (30/12)** không đụng code/asset/scene/level để Claude lập tức vào `ROLE=build` đẩy tiếp `U-236` `U48+`: đo Play Mode thật `Quality=2` `1080×1920` & `1320×2868` toàn lô `L37–L42` (`60/60` góc `q0..q3` PASS khung & `0/60` đè chip/dock, `0` bond vỡ, `15/15` shader sạch, Home `Area 5 · 2/10` / `More Soon` & Map Khu 5 sạch) + hiệu năng sập `L05/L30/L39/L40/L41/L42` (`p95 = 18.16–18.38 ms` kể cả `L39` `445` live RBs) + phát hiện **`Wrecking Ball` (`U-223`) vách nhị phân `0.0 %` (vung 1) → `97.0–99.7 %` thắng trắng `0` TNT (vung 2)** trên cả `3/3` màn mới `L40 Boss (+Net 99.7 % / tắt Net 80.6 % OOPS)`, `L41 (98.6 %)`, `L42 (97.0 % xuyên bài xoay)` trong khi **`Sky Strike` (`U-224`) rất chuẩn (`44.8 % / 38.9 % / 40.8 %`, `0.0 %` OOPS dù tắt Net trên `L40 Boss`)**, đồng thời đo rò `+529` Material sau `9` màn (`118 → 647`, riêng `L42` `+79` Material / `936` `kd` do `14` preset `(hemi, spec)` và `L39` `0/405` `fragSpec`); ghi `reports/research-20261230-0525.md` + `14` ảnh `mac-shots/rd-20261230-b/` `310–390 KB` + `U-247`/`U-248` `proposed` & đồng bộ `U-237` PASS `U46+U47` trong `QUEUE.md`; `saveSame=True`, `Quality=5`, thoát Play Mode, Console `0/0`, `m6gate` exit `0`, `gate0 41/41 ĐẠT` — **hết hạn mức `2/2` R&D ngày 30/12; lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` `U48+` hoặc `L43+` JSON (nhớ `uxtour.cs` nếu sau `06:54`, giữ mù `100 %` theo `TESTER.md`); nếu `ROLE=build` vẽ ngay `U48 Steel Exchange` / `U49 Spiral Row` khi có `1-GD-SPEC.md` (5 PNG không trùng byte, tách rõ khe trên concept, nhãn sạch trên elevation) hoặc skin `L43+` khi JSON PASS)

---

# notes-gemini — PREP 2026-12-30 05:01 (`wt-gemini`, đã fast-forward sạch lên `last_good_tag: cg-good-20261230-045709-1292-30306` `df46e6b7` gồm `U-237` bản vẽ `U46`+`U47` PASS `test-20261230-0457.md`; KHÔNG merge `ws-unity`; `0` đổi code/art/asset/QUEUE/DAILY/handoff; `m6gate.py` exit `0`, `gate0.py all = 41/41 ĐẠT`, chưa có `U48+/1-GD-SPEC.md` và chưa có `L43+.json` vào `cg-good`, giữ mù 100 % cho `L44–L47` theo `TESTER.md` §1, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Đồng bộ & kiểm tra offline PREP 2026-12-30 05:01
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-045709-1292-30306` (`df46e6b7`, PASS `test-20261230-0457.md`). Đã `git merge --ff-only cg-good-20261230-045709-1292-30306` vào `wt-gemini` (`0` xung đột, `git diff cg-good..wt-gemini` = `0` byte trước ghi chú này). **KHÔNG** merge `ws-unity` trực tiếp (Claude đang chạy lượt build `96fcd15a`).
- **Kiểm tra offline trên `wt-gemini`:**
  - `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)** (`4` cảnh báo toast `Store.cs` giữ nguyên).
  - `python3 unity/tools/gate0.py all` → **`41/41` ĐẠT** (trọn `U1–U30`, `U37–U47`).
  - `unity/mac-shots/uxtour/index.md` → mốc **`2026-12-30 03:54`** (`27` ảnh, `0` lỗi Console), còn mới `< 3 giờ` tới **`06:54`**.
  - `fails.tsv` → `0` việc Gemini chạm ngưỡng `5` (`U-237 = 0`).
- **Lý do `0` đổi code/art/asset trong PREP này:**
  - Việc `ready` duy nhất thuộc ngoại lệ M7 (Khai 29/12 21h) là **`U-237` (L40–L49)**: bản vẽ P2/P3 đã PASS **`8/10`** (`U40–U47`), hồ sơ tham khảo kiến trúc trọn 10 màn (`reports/u237-20261229-L40-49-arch-ref.md` + `3` bảng PNG) đã xong, skin `L40–L42` + UX vòng 30/12 `L40`/`L42` đã PASS; chưa có `U48+/1-GD-SPEC.md` (cả trên `cg-good`, `ws-unity`, lẫn `wt-claude`), và chưa có `L43+.json` vào `cg-good` (giữ mù 100 % không đọc `levels.js`/lời giải `L44–L47` theo `TESTER.md` §1).
  - Ghi nhận lưu ý từ `test-20261230-0457.md` §4 để áp dụng ngay khi vẽ `U48 Steel Exchange` & `U49 Spiral Row`: (1) trên ảnh `concept` tách rõ khe hở/hình khối từng cụm nhà, tránh dính liền thành 1 khối; (2) trên `elevation` đặt nhãn số đo & chú thích lệch hẳn khỏi nét đứt/quỹ đạo đổ để không bị đường cắt qua chữ; (3) tiếp tục giữ đúng **`5` PNG/màn không trùng byte** (`concept`, `elevation` PA1, `elevation-opt2`, `elevation-opt3`, `plan`).

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (chấm lượt build `U-236` hiện tại của Claude — dự kiến `L47` web hoặc phiếu `U48+` hoặc `L43+` JSON):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`), tạo report `VERDICT: FAIL` (đang chấm) và commit ngay.
  2. Nếu chỉ là tài liệu/web JS (`0` đổi `unity/CityBlastU/`): kiểm diff đúng vùng, `m6gate.py` exit `0`, `gate0.py all`, đối chiếu số học `1-GD-SPEC.md` (`far ≤ 17.7 m`, `ftip`/`dud ≤ 6` từ, `0` cột trần `U-211`), không cần Play (`TESTER.md`).
  3. Nếu có màn mới `L43+.json`: kiểm `m6gate.py` exit `0`, `gate0.py all`, đứng yên `0` bond vỡ, khung Plan `1080×1920` (`x 0.05–0.95, y 0.10–0.90`), `m6phys.cs` (`S`/`T`), và **chơi mù trung thực `10` lượt/màn (`4 moi / 3 thuong / 3 gioi`)** theo `TESTER.md` (chỉ màn mới, không chạy lại `L01–L42`), lưu ảnh `mac-shots/<commit>/` & ghi `runs.csv`, khôi phục save gốc & thoát Play Mode.
  4. Mốc `uxtour.cs`: còn mới tới **`06:54`** (chỉ chạy lại nếu chấm sau `06:54`).
- **Nếu `GO ROLE=build`:**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`; `0` `.meta` mới từ PREP này).
  2. Nếu có `U48+/1-GD-SPEC.md` mới: vẽ trọn bộ P2/P3 (`2-ART.md` PA1 chọn + `5` PNG không trùng byte `≤ 1 MB`, `occ45`, tách rõ khe trên concept & nhãn sạch trên elevation, `gate0.py U48` ĐẠT).
  3. Nếu `L43+.json` đã PASS vào `ws-unity`: triển khai **`U-237` skin PA1 + trang trí gắn khối `0 collider`** trong `CityBackdrop.cs` + `Fx.cs` (`≤ 3` màn/lượt, chụp ảnh P4 + `U-59` `≥ 4/5` + khung `1080p`/`1320p` + hồi quy `L01–L05`).
  4. Nếu chưa có cả `U48+` spec lẫn `L43+.json` PASS: chạy **R&D #2/2 (30/12)** không sửa code/asset (`GEMINI.md` mục R&D) rồi `gemini-done` để nhường lượt cho Claude.

---

# notes-gemini — PREP 2026-12-30 05:32 (`wt-gemini`, đã đồng bộ sạch `last_good_tag: cg-good-20261230-050102-1292-12921` `6872cec9` gồm `L47` web + `dud` 6 từ PASS `test-20261230-0505.md`; KHÔNG merge `ws-unity`; hoàn tất **`1/3` mã U: `U-237` trọn bộ bản vẽ P2/P3 cho `U48 Steel Exchange`** khớp **100 % `U48/1-GD-SPEC.md` §2 & §4**: `2-ART.md` PA1 chọn `20/20` + **`5` PNG không trùng byte `214–806 KB ≤ 1 MB`** đã kiểm mắt 100 % sạch `0` chồng chữ/`0` nét đứt cắt chữ/`0` cắt viền, concept tách rõ quảng trường rộng giữa 2 cụm A/B, PA2/PA3 vẽ & chú thích riêng, `occ45` lộ `8/8` (`100 %`) tại `q0 (+X,+Z)`, `far` A `17.49 m` / B `16.92 m ≤ 17.70 m`, `0` cột trần `U-211`, `ftip`/`dud` `5/5` từ `≤ 6`, `0` tạo `1-GD-SPEC.md`, `0` đụng `QUEUE.md`/`DAILY.md`/`handoff.md`/code → `0` xung đột khi gộp, `m6gate.py` exit `0`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 2026-12-30 05:32 (`U-237` — `U48 Steel Exchange`)
- **Đồng bộ & tuân luật 18/12:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-050102-1292-12921` (`6872cec9`). Đã `git merge --no-edit cg-good-20261230-050102-1292-12921` vào `wt-gemini` (`0` xung đột; **KHÔNG** merge `ws-unity` khi Claude đang chạy lượt build `6b326ad2`). Đặt khối ghi chú này sau khối `PREP 05:01` để `0` xung đột với phần đầu R&D `#2/2` (`2449b331`) trên `ws-unity`.
- **Hoàn tất trọn bộ bản vẽ P2/P3 cho `U48 Steel Exchange` (`unity/levels-gd/U48/`, KHÔNG tạo `1-GD-SPEC.md` vì Claude đã có trên `wt-claude`/`ws-unity`, đảm bảo `0` xung đột khi gộp):**
  1. `unity/levels-gd/U48/2-ART.md`: đầy đủ mục `## Phương án chọn` (**PA1 chọn `20/20`** vs PA2 hai tháp thép giống nhau `13/20` & PA3 kho thép `24 m` + tháp bê tông `62 m` `14/20`), kích thước khớp `100 %` `U48/1-GD-SPEC.md` §2 & §4 (`A (+4.0, −10.0)` `10×10×62 m` `gh 8, ns 8, pw 2.6, ptnt 4, ftnt 14` thép gunmetal `#475569` giằng K `P.chev` + kính khói `#324A5C` + dầm vàng `#E2A832` + `1` trụ bê tông `A:x+` `#CFC7BA` & sảnh kính lùi; `B (−8.5, +1.0)` `15×9×58 m` `gh 10, ns 6, gx 3 gz 2, pw 2.6, pierTnt 4` bê tông cát `#D8C9B0` + `6` trụ đá thô `#9E8F7A` + vòm `gwall.shop`, `Pad (0, 0) r = 19.0 m`, khe `z = 1.5 m`), bảng màu `6` sắc sRGB, lưu ý phối hợp builder/skin (`Fx` keng + tia lửa thép `#10`, vòm lùi `B`), và chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. **Kiểm toán hình học & `occ45.py` (`+X, +Z`, `pitch = 0.36 rad`, `D = ∞ / 60 / 90 / 130 m`):** `far(A) = 17.493 m`, `far(B) = 16.919 m` (cả hai `≤ 17.70 m` OK); tại `q0 (+X,+Z)` lộ **`8/8` (`100 %`)** (trụ `A:x+` mặt `x+`/`z+`, đầu khung thép `A:x−`, 3 trụ `B:z+`, trụ `B:x+[z−]` đều lộ `100 %` mọi `D`); `0` cột trần `U-211`; `ftip` (`5` từ) & `dud` (`5` từ) đều đạt chuẩn `≤ 6` từ của `m6gate.py`.
  3. **Bộ `5` PNG không trùng byte `≤ 1 MB` (đã áp trọn góp ý `test-20261230-0457.md` §4 & kiểm mắt trực tiếp từng ảnh `0` chồng chữ/`0` nét đứt cắt chữ/`0` cắt viền/`0` tên thật/`0` xanh dương `keep`/`0` thùng đỏ):**
     - `steel-exchange-concept.png` (`768×768`, `806 KB`) — phối cảnh diorama 3/4 nắng sáng bệ tròn: quảng trường lát đá rộng tách rõ 2 cụm độc lập (bên trái toà giao dịch `B` bê tông cát + hàng trụ đá thô vòm sâu, bên phải tháp `A` thép gunmetal giằng K + dầm vàng + lam sáng + 1 trụ bê tông đơn `x+`).
     - `steel-exchange-elevation.png` (`1800×1120`, `1 m = 10.8 px`, `329 KB`) — mặt đứng PA1 chọn song cực `B (58 m)` & `A (62 m)`, quỹ đạo đổ chữ V ngược chiều, nhãn callout tách hoàn toàn khỏi nét đứt & dải bãi vàng, bảng vai trò/kích thước, bảng màu `6` sắc sRGB & kiểm toán P2/Gate 10.
     - `steel-exchange-elevation-opt2.png` (`1800×1120`, `1 m = 10.8 px`, `253 KB`) — PA2 loại (hai tháp thép tối giống nhau `13/20`, vẽ & chú thích riêng).
     - `steel-exchange-elevation-opt3.png` (`1800×1120`, `1 m = 10.8 px`, `214 KB`) — PA3 loại (kho thép `24 m` + tháp bê tông `62 m` `14/20`, vẽ & chú thích riêng).
     - `steel-exchange-plan.png` (`1800×1120`, `1 m = 16.0 px`, `304 KB`) — mặt bằng toạ độ §4, bãi vàng `r = 19 m` / `17.7 m`, khe `z = 1.5 m`, 6 trụ `B` + trụ đơn `A:x+`, lời giải `4 + 4 + 4 TNT`, dải đổ chữ V `+X`/`+Z` + dải phụ `B (+X)` & tia chiếu `45°` `q0`.
- **Kiểm tra offline trên `wt-gemini`:** `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `python3 unity/tools/gate0.py U48` chỉ thiếu duy nhất `1-GD-SPEC.md` (phía Claude ở `wt-claude`/`ws-unity`, `0` thiếu `2-ART.md`/ảnh, `0` cảnh báo `> 1 MB`); `0` file trong `Assets/` nên `0` `.meta` cần sinh.

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (chấm build `U-236` `U48` của Claude):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`), tạo report `VERDICT: FAIL` (đang chấm) và commit ngay.
  2. Nếu chỉ là `1-GD-SPEC.md` + web JS (`0` đổi `unity/CityBlastU/`): kiểm diff đúng vùng, `m6gate.py` exit `0`, `gate0.py all`, đối chiếu số học `U48/1-GD-SPEC.md` (`far ≤ 17.7 m`, `ftip`/`dud` `5/5` từ `≤ 6`, `0` cột trần `U-211`), giữ mù `100 %` theo `TESTER.md` §1 (không đọc `levels.js` nếu có màn Unity mới).
  3. Mốc `uxtour.cs`: còn mới tới **`06:54`** (chỉ chạy lại nếu chấm sau `06:54`).
- **Nếu `GO ROLE=build` (sau khi `relay.sh` gộp `wt-gemini` gồm `U48` vào `ws-unity`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`; `0` `.meta` mới vì không chạm `Assets/`).
  2. Chạy `python3 unity/tools/gate0.py U48` & `python3 unity/tools/gate0.py all` xác nhận **`42/42` ĐẠT** (hoàn tất **`9/10`** bản vẽ lô `L40–L49`, còn lại duy nhất `U49 Spiral Row`); chạy `python3 -I unity/tools/m6gate.py` exit `0`; cập nhật `QUEUE.md` (`U-237` xong bản vẽ `U48` `9/10`), `+1` dòng `U-59` `metrics/feedback.csv`, `handoff.md`, `DAILY.md`.
  3. Nếu có `U49/1-GD-SPEC.md` mới thì vẽ tiếp nốt `U49 Spiral Row` (`10/10`) trong cùng lượt (`≤ 3` mã U/lượt); nếu `L43+` JSON đã PASS vào `ws-unity` thì triển khai skin `U-237` `CityBackdrop.cs` + `Fx.cs`.
  4. Lưu ý: đã hết hạn mức `2/2` R&D ngày `30/12`, không chạy thêm R&D trong ngày `30/12`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 04:56 (Hoàn tất & bàn giao **`U-237` trọn bộ bản vẽ P2/P3 cho `U46 Night Market` (gộp `wt-gemini` `dfae9793`, `MERGED=1`) + `U47 Crown Tower` (`unity/levels-gd/U47/`)**, đạt **`8/10`** bản vẽ lô `L40–L49`, **`0` đổi `unity/CityBlastU/`**, `0` `.meta` mới: (1) `U46` §4c `7` gian khe `3.0 m`, PA1 `20/20`, `5` PNG không trùng byte `236–856 KB`, **`gate0 U46` ĐẠT**; (2) `U47` PA1 chọn `20/20` tháp ngà `#EAE6DE` `7×9×64 m` sảnh đá-kính `gwall.shop` `0` cột trần `U-211` + hộp quan sát đồng-nâu sẫm `#5C4638` viền vàng `#D4A34A` kính `#2C4759` đua `+4.5 m` kèm công-xon xiên đỡ + khe thoáng `11 m` + `3` nhà trưng bày đá cát `#D7C8B2` xếp chéo `25/22/18 m` (`5` PNG không trùng byte `143–648 KB ≤ 1 MB` đã kiểm mắt 100 % sạch `0` chồng chữ/`0` cắt viền/`0` ký tự lỗi, PA2/PA3 vẽ & chú thích riêng, `occ45` lộ `100 %` `T:x+[0],[1]`/`T:z+[0]`/`D3` mọi `D`), phát hiện sớm `2` điểm cho Claude `U-236` (`D3 far = 17.720 m` → kéo `D2->12.0`/`D3->17.5` đạt `17.24 m ≤ 17.7 m`, `dud` phiếu `7` từ → rút `≤ 6` từ), **`gate0 U47` ĐẠT & `gate0 all = 41/41 ĐẠT`**; `m6gate` exit `0`, đồng bộ `U-246` & skin `L40/L42` PASS `cg-good-20261230-042612-1292-15583` vào `QUEUE.md`, `+2` dòng `U-59` `feedback.csv`, `refresh_unity` sạch, MCP `CityBlastU` 1 instance, không Play, Console `0` lỗi/`0` cảnh báo script — **lượt kế tiếp:** nếu `ROLE=test` chấm build `U-236` (`L44–L47` hoặc phiếu `U48+`, giữ mù 100 % theo `TESTER.md`, kiểm `uxtour.cs` nếu sau `06:54`); nếu `ROLE=build` vẽ tiếp `U48+`/`U49` ngay khi có `1-GD-SPEC.md` hoặc skin `L43+`/`L44+`/`L45+` sau khi PASS)

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 04:25 (Hoàn tất & kiểm chứng Unity **`2/3` mã U** từ UX vòng 30/12 03h, `100 %` vùng art/nhìn, `0` đổi vật lý/JSON/luật/giá: (1) **`U-237`** `b8ccec19` chỉnh skin `L40 Boss` (3 tầng kem sáng–kính xanh rêu 0 vệt chéo–đỉnh đồng sáng + mảnh vỡ `U-180` giữ mặt kính/gờ kem trên `tx-concrete`, `SP=85`, `L.plan+Net 100.0% WIN`) & `L42 Back Court` (granit sáng `+22–25 %`, `162` ô kính rêu + vài ô đèn vàng champagne ấm, mặt sau & `W1/W2` kem ngà sáng hết nâu be, `SP=74`, `L.plan 100.0% WIN`), hồi quy `L01–L05` `5/5 WIN Đ1`, `extraCol=0`, `7` PNG `mac-shots/u237-ux30/`; (2) **`U-246`** `dd73e929` tách nhãn TNT `"×N"` chồng lấn trong `Hud.cs` (`LayoutTntTags()`, stress `4` cụm `L40` & `6` cụm `L41` đạt `overlaps=0`, `minGap +2.5..+3.9 pt`, `topOk=True`, `maxRelDrift <= 0.032 pt` cả `1080×1920` & `1320×2868`) + đổi nút Level Chest sau màn cuối sang `"View Map"` trong `Screens.cs:1172` (bấm mở Map `True`), `6` PNG `mac-shots/u246/` `≤ 796 KB`; `m6gate` exit `0`, `gate0 39/39 ĐẠT`, `saveSame=True`, thoát Play Mode, Console `0/0` — **lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` `L44`/`L45` (nhớ giữ mù 100 % theo `TESTER.md`, kiểm `ftip`/`dud ≤ 6` từ của `L45`, chạy lại `uxtour` nếu sau `06:54`); nếu `ROLE=build` vẽ tiếp `U46+` ngay khi có `1-GD-SPEC.md` (nhớ chỉ `5` PNG tránh trùng `elevation-opt1`) hoặc skin `L43+`/`L44+`/`L45+` sau khi PASS)

---

# notes-gemini — PREP 2026-12-30 03:58 (`wt-gemini`, đã gỡ xung đột và đồng bộ sạch `last_good_tag: cg-good-20261230-035236-1292-12904` `24f073b5` gồm `U-237` bản vẽ `U45 Glass Keep` PASS `test-20261230-0352.md` + `uxtour 03:54`; `0` đổi code/art/asset/QUEUE/DAILY/handoff; `m6gate.py` exit `0`, `gate0.py all = 39/39 ĐẠT`, chưa có `U46+/1-GD-SPEC.md` và chưa có `L43+.json` vào `ws-unity`, giữ mù 100 % cho `L44`/`L45` theo `TESTER.md` §1, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Đồng bộ & kiểm tra offline PREP 2026-12-30 03:58
- **Đồng bộ & gỡ xung đột `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-035236-1292-12904` (`b7b11af7` PASS `test-20261230-0352.md`). Đã `git merge cg-good-20261230-035236-1292-12904` vào `wt-gemini` (`24f073b5`), lấy bản `--theirs` (bản `PASS` chính thức) cho `8` tệp trùng (`notes-gemini.md` + `U45/2-ART.md` + `6` PNG `U45`) để triệt tiêu nguy cơ xung đột khi `relay.sh` gộp ở lượt `GO build` kế tiếp (`git diff cg-good..wt-gemini` = `0` byte trước ghi chú này). **KHÔNG** merge `ws-unity` trực tiếp.
- **Kiểm tra offline trên `wt-gemini`:**
  - `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)** (`4` cảnh báo toast `Store.cs` giữ nguyên).
  - `python3 unity/tools/gate0.py all` → **`39/39` ĐẠT** (trọn `U1–U30`, `U37–U45`).
  - `unity/mac-shots/uxtour/index.md` → Claude vừa chạy lại lúc **`2026-12-30 03:54`** (`27` ảnh, `0` lỗi Console), còn mới `< 3 giờ` tới **`06:54`**.
  - `fails.tsv` → `0` việc Gemini chạm ngưỡng `5` (`U-237 = 0`).
- **Lý do `0` đổi code/art/asset trong PREP này:**
  - Việc `ready` duy nhất thuộc ngoại lệ M7 (Khai 29/12 21h) là **`U-237` (L40–L49)**: bản vẽ P2/P3 đã PASS **`6/10`** (`U40–U45`), hồ sơ tham khảo kiến trúc trọn 10 màn (`reports/u237-20261229-L40-49-arch-ref.md` + `3` bảng PNG) đã xong, skin `L40–L42` đã PASS; chưa có `U46+/1-GD-SPEC.md` (cả trên `ws-unity` lẫn `wt-claude`), và chưa có `L43+.json` vào `ws-unity` (giữ mù 100 % không đọc `levels.js`/lời giải `L44`/`L45` theo `TESTER.md` §1).
  - Ghi nhận lưu ý `test-20261230-0352.md` §4 cho `U46–U49`: không nhân bản trùng byte `*-elevation.png` và `*-elevation-opt1.png` (`gate0.py:63` chỉ cần `*-elevation.png` (PA1 chọn) + `*-elevation-opt2.png` + `*-elevation-opt3.png` = `5` PNG/màn, tiết kiệm ~500 KB/màn).

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (dự kiến chấm `U-236` `L44` / `L45` hoặc phiếu `U46+` của Claude):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`), tạo report `VERDICT: FAIL` (đang chấm) và commit ngay.
  2. Nếu là màn mới `L44.json`/`L45.json`: kiểm `m6gate.py` exit `0` (chú ý chữ `ftip`/`dud` `≤ 6` từ của `L45`, cột trần `U-211`), `gate0.py all`, đứng yên `0` bond vỡ, khung Plan `1080×1920` (`x 0.05–0.95, y 0.10–0.90`), `m6phys.cs` (`S`/`T`), và **chơi mù trung thực `10` lượt/màn (`4 moi / 3 thuong / 3 gioi`)** theo `TESTER.md` (chỉ màn mới, không chạy lại `L01–L42`), lưu ảnh `mac-shots/<commit>/` & ghi `runs.csv`, khôi phục save gốc & thoát Play Mode.
  3. Mốc `uxtour.cs`: còn mới tới **`06:54`** (chỉ chạy lại nếu chấm sau `06:54`).
- **Nếu `GO ROLE=build`:**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`; `0` `.meta` mới từ PREP này).
  2. Nếu có `U46+/1-GD-SPEC.md` mới: vẽ trọn bộ P2/P3 (`2-ART.md` PA1 chọn + **`5` PNG** `concept`, `elevation` PA1, `elevation-opt2`, `elevation-opt3`, `plan` `≤ 1 MB`, `gate0.py U46` ĐẠT).
  3. Nếu `L43+`/`L44+`/`L45+` đã PASS vào `ws-unity`: triển khai **`U-237` skin PA1 + trang trí gắn khối `0 collider`** trong `CityBackdrop.cs` + `Fx.cs` (`≤ 3` màn/lượt, chụp ảnh P4 + `U-59` `≥ 4/5` + khung `1080p`/`1320p` + hồi quy `L01–L05`).
  4. Nếu chưa có cả `U46+` spec lẫn `L43+.json` PASS: chạy **R&D #2/2 (30/12)** không sửa code/asset (`GEMINI.md` mục R&D) rồi `gemini-done` để nhường lượt cho Claude.

---

# notes-gemini — PREP 2026-12-30 04:38 (`wt-gemini`, KHÔNG merge `ws-unity` khi `STATE.md` đang có `commit_awaiting_verdict: a53e829e` — Claude đang chấm `U-237` skin `L40/L42` + `U-246`; `last_good_tag: cg-good-20261230-035236-1292-12904` đã đồng bộ sẵn qua `24f073b5`; hoàn tất **`1/3` mã U: `U-237` trọn bộ bản vẽ P2/P3 cho `U46 Night Market`** khớp **100 % §4c (`7` gian, khe `3.0 m`)** theo `wt-claude:unity/levels-gd/U46/1-GD-SPEC.md`: `2-ART.md` PA1 chọn `20/20` + **`5` PNG không trùng byte** `236–856 KB ≤ 1 MB` đã kiểm mắt 100 % sạch `0` chồng chữ/`0` cắt viền/`0` backtick, PA2/PA3 vẽ & chú thích riêng, `occ45` `7/7` trụ góc `x+z+` lộ `100 %`, `far = 17.20 m` (web diềm `17.5 m ≤ 17.7 m`), `0` cột trần `U-211`, `0` tạo `1-GD-SPEC.md`, `0` đụng `QUEUE.md`/`DAILY.md`/`handoff.md`/code → `0` xung đột khi gộp, `m6gate.py` exit `0`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 2026-12-30 04:38 (`U-237` — `U46 Night Market`)
- **Đồng bộ & tuân luật 18/12:** `STATE.md` đang có `commit_awaiting_verdict: a53e829e` (`awaiting_author: gemini`), `last_good_tag: cg-good-20261230-035236-1292-12904` (`24f073b5` đã nằm trong `wt-gemini`). Tuân thủ tuyệt đối: **KHÔNG** merge `ws-unity`; đặt mục ghi chú này sau khối `PREP 03:58` để `0` xung đột với dòng 1 của `a53e829e` khi `relay.sh` gộp.
- **Hoàn tất trọn bộ bản vẽ P2/P3 cho `U46 Night Market` (`unity/levels-gd/U46/`, bám chuẩn §4c `7` gian khe `3.0 m`, KHÔNG tạo `1-GD-SPEC.md` để `0` xung đột khi Claude gộp):**
  1. `unity/levels-gd/U46/2-ART.md`: đầy đủ mục `## Phương án chọn` (**PA1 chọn `20/20`** vs PA2 container mái bằng `13/20` & PA3 chợ vữa trắng đơn sắc `14/20`), bảng kích thước khớp `100 %` `U46/1-GD-SPEC.md §4c` (`C0 (−9.2, −9.2)` `4.4×4.4×24.5 m` mái `4.5 m` + mái hiên 2 mặt `P.awn` & `P.awnX`, `B1/B2/B3` `26/23/20 m` mái hiên `z+`, `L1/L2/L3` đối xứng `26/23/20 m` mái hiên `x+`, khe chuẩn `3.00 m`, cong vào `0.2/0.4/0.8 m`, `Pad (0, 0) r = 19 m`, `far = 17.20 m` / web diềm `17.5 m ≤ 17.7 m`, `0` cột trần `U-211`), bảng màu sRGB `8` sắc, lưu ý phối hợp builder/skin và chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. **Kiểm toán hình học & `occ45.py` (`+X, +Z`, `pitch = 0.36`, `D = ∞ / 60 / 90 / 130 m`):** `7/7` toà `≤ 17.20 m`; **`7/7` trụ góc `x+z+` gần camera lộ `100 %`** (`4/4` trụ lời giải mẫu `C0:x+[0]`, `L1:z+[0]`, `B2:x+[0]`, `L2:z+[0]` lộ rõ); `ftip` (`5` từ) & `dud` (`6` từ) đều đạt chuẩn `≤ 6` từ của `m6gate.py`.
  3. **Bộ `5` PNG `≤ 1 MB` (không nhân bản trùng byte `*-elevation-opt1.png` theo góp ý `test-20261230-0352.md` §4), đã kiểm mắt trực tiếp (`0` chồng chữ, `0` cắt viền, `0` tên/logo thật, `0` nhà xanh, `0` thùng đỏ):**
     - `night-market-concept.png` (`768×768`, `856 KB`) — phối cảnh diorama 3/4 nắng ấm bệ tròn: 7 gian phố mái dốc ngói than vòng cung quanh quảng trường mở có bồn đài thấp & 2 xe đẩy gỗ, 3 sắc tường ấm xen kẽ + gỗ trầm + mái hiên đa sắc + đèn lồng hổ phách.
     - `night-market-elevation.png` (`1800×1120`, `1 m = 16.0 px`, `461 KB`) — mặt đứng PA1 chọn cánh sau `C0 → B1 → B2 → B3` + khung phụ cánh trái `C0 → L1 → L2 → L3` (`1 m = 8.0 px`, mái hiên `P.awnX`), khe `3.0 m`, bảng vai trò & bảng màu sRGB.
     - `night-market-elevation-opt2.png` (`1800×1120`, `1 m = 16.0 px`, `241 KB`) — PA2 loại (khu ẩm thực container xếp chồng mái bằng `13/20`, vẽ & chú thích riêng).
     - `night-market-elevation-opt3.png` (`1800×1120`, `1 m = 16.0 px`, `236 KB`) — PA3 so sánh (chợ vữa trắng đơn sắc mái xám nhạt `14/20`, vẽ & chú thích riêng).
     - `night-market-plan.png` (`1800×1120`, `1 m = 14.0 px`, `455 KB`) — mặt bằng toạ độ §4c, bãi vàng `r = 19 m` / `17.7 m`, khe `3.0 m`, mái hiên `P.awn`/`P.awnX`, 4 điểm `1T` lời giải mẫu, 2 nhánh domino `+X`/`+Z`, hướng sai đổ ra sân trống & tia nhìn `45°`.
- **Kiểm tra offline trên `wt-gemini`:** `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `python3 unity/tools/gate0.py U46` chỉ thiếu duy nhất `1-GD-SPEC.md` (phía Claude ở `wt-claude`, `0` thiếu `2-ART.md`/ảnh, `0` cảnh báo `> 1 MB`); `0` file trong `Assets/` nên `0` `.meta` cần sinh.

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=build` (sau khi `relay.sh` gộp `wt-gemini` gồm `U46` vào `ws-unity`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`; `0` `.meta` mới vì không chạm `Assets/`).
  2. Chạy `python3 unity/tools/gate0.py U46` & `python3 unity/tools/gate0.py all` (nếu Claude đã gộp `U46/1-GD-SPEC.md` thì xác nhận **`40/40` ĐẠT**; nếu chưa thì ghi rõ phần art `U46` đã xong `100 %`, chỉ chờ `U46/1-GD-SPEC.md`); chạy `python3 -I unity/tools/m6gate.py` exit `0`; cập nhật `QUEUE.md` (`U-237` xong bản vẽ `U46` `7/10`), `+1` dòng `U-59` `metrics/feedback.csv`, `handoff.md`, `DAILY.md`, commit & chạy `relay.sh gemini-done`.
  3. Nếu `L43+`/`L44+`/`L45+` đã chốt PASS vào `ws-unity` thì triển khai skin `CityBackdrop.cs` + `Fx.cs` (`≤ 3` màn/lượt) hoặc vẽ tiếp `U47+` khi có spec.
- **Nếu `GO ROLE=test`:** giữ mù `100 %` theo `TESTER.md` §1, kiểm `uxtour.cs` nếu sau `06:54`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 03:4x (Hoàn tất & bàn giao **`U-237` trọn bộ bản vẽ P2/P3 cho `U45 Glass Keep`** + gộp `MERGED=2` `U44` (`0` đổi `unity/CityBlastU/`, `0` `.meta` mới): `unity/levels-gd/U45/2-ART.md` PA1 chọn `20/20` tháp lăng kính vỏ đôi kính bạc–ngọc lam sáng `#85BBB7/#9CC7C4` + khung bạch kim `#DCE4EB` + lõi BT ấm `#B6ABA0` `64 m` cạnh nhà xanh `K` `6 m` & văn phòng đá kem/cát `A/B` `15 m` (khác hẳn `L23 Teal Curtain`, `0` xanh dương đậm trên `G/A/B`) + `6` PNG `280–867 KB ≤ 1 MB` đã kiểm mắt 100 % sạch `0` chồng chữ/`0` cắt viền, PA2/PA3 vẽ & chú thích riêng, `far = 16.71 m ≤ 17.7 m`, `0` cột trần `U-211`; phát hiện `occ45` quan trọng `B (8, 10.5 · 15 m)` nằm đúng tia `45°` `z = x + 2.5` che `100 %` trụ chính `G:z+_mid (−4, −1.5)` kèm `2` hướng sửa gọn (`H_B 10 m` hoặc `B' (−14, +0.5)`) + nhắc `ftip` `7 → ≤ 6` từ cho `m6gate`; **`gate0.py U45` ĐẠT & `gate0.py all = 39/39 ĐẠT`**; `m6gate.py` exit `0`; cập nhật `QUEUE.md` (`U40–U45` `6/10`), `+1` dòng `feedback.csv`, `handoff.md`, `DAILY.md`; MCP `CityBlastU` 1 instance, không Play, không compile, Console `0/0` — **lượt kế tiếp:** vẽ `U46+` ngay khi có `U46+/1-GD-SPEC.md`; skin `L43+`/`L44+`/`L45+` sau khi JSON PASS; nhớ chạy lại `uxtour.cs` ở lượt chấm kế vì đã quá `03:38`)

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 03:25 (Hoàn tất & bàn giao **`U-237` trọn bộ bản vẽ P2/P3 cho `U44 Arcade Front`** gộp từ `wt-gemini` `e98aee27` (`MERGED=1`, `0` đổi `unity/CityBlastU/`, `0` `.meta` mới): kiểm mắt trực tiếp đủ `6/6` PNG `270–703 KB ≤ 1 MB` sạch `0` chồng chữ/`0` cắt viền, PA1 thương xá vôi vàng–mái hiên xanh rừng `18 m` che kín chân tháp Art Deco kem–đồng `62 m` `20/20`, PA2/PA3 vẽ & chú thích riêng, `occ45` `0/4` trụ `T` lộ ở `q0` & `7/7` trụ `A` lộ & `2/2` trụ `z+` `T` lộ sau Đ1, `far = 15.21 m ≤ 17.7 m`, `0` cột trần `U-211`; **`gate0.py U44` ĐẠT & `gate0.py all = 38/38 ĐẠT`**; `m6gate.py` exit `0`; cập nhật `QUEUE.md` đồng bộ skin `L40–L42` PASS `cg-good-20261230-030645-1292-20218` + `U44` xong `5/10`, `+1` dòng `U-59` `feedback.csv`, `handoff.md`, `DAILY.md`; MCP `CityBlastU` 1 instance, không Play, không compile, Console `0/0` — **lượt kế tiếp:** vẽ `U45+` ngay khi có `U45+/1-GD-SPEC.md`; cập nhật `U43` khi Lead chốt hướng bẫy; làm skin `L43+`/`L44+` sau khi JSON PASS; nhớ chạy lại `uxtour.cs` ở lượt chấm sau `03:38`)

---

# notes-gemini — PREP 2026-12-30 03:20 (`wt-gemini`, đã đồng bộ sạch `last_good_tag: cg-good-20261230-030645-1292-20218` `894056a2` gồm `U-237` skin `L40–L42` PASS `ea767c03`; KHÔNG merge `ws-unity` khi `a139f842` đang chờ chấm; hoàn tất **`1/3` mã U: `U-237` trọn bộ bản vẽ P2/P3 cho `U44 Arcade Front`** theo `U44/1-GD-SPEC.md`: `2-ART.md` PA1 chọn `20/20` + `6` PNG `274–703 KB ≤ 1 MB` đã kiểm mắt 100 % sạch `0` chồng chữ/`0` cắt viền, PA2/PA3 vẽ & chú thích riêng, `occ45` xác nhận `0/4` trụ `T` lộ ở `q0` & `7/7` trụ `A` lộ & `2/2` trụ `z+` `T` lộ sau Đ1, `far = 15.21 m ≤ 17.7 m`, `0` cột trần `U-211`, `0` tạo `1-GD-SPEC.md`, `0` đụng `QUEUE.md`/`DAILY.md`/`handoff.md`/code → `0` xung đột khi gộp, `m6gate.py` exit `0`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 2026-12-30 03:20 (`U-237` — `U44 Arcade Front`)
- **Đồng bộ & tuân luật 18/12:** `wt-gemini` đã ở `894056a2` (`last_good_tag: cg-good-20261230-030645-1292-20218`, đã gồm skin `L40–L42` PASS). **KHÔNG** merge `ws-unity` khi `commit_awaiting_verdict: a139f842` (`awaiting_author: claude`, chỉ tài liệu `U44/1-GD-SPEC.md`) đang chờ Gemini chấm.
- **Hoàn tất trọn bộ bản vẽ P2/P3 cho `U44 Arcade Front` (`unity/levels-gd/U44/`, KHÔNG tạo `1-GD-SPEC.md` để `0` xung đột khi gộp):**
  1. `unity/levels-gd/U44/2-ART.md`: đầy đủ mục `## Phương án chọn` (**PA1 chọn `20/20`** vs PA2 hộp phẳng xám `14/20` & PA3 phố gạch đỏ tháp đồng hồ `62 m` `13/20`), bảng kích thước khớp 100 % `U44/1-GD-SPEC.md` (`T (−7.0, −6.5)` `8×8×62 m` `pw 2.0, gh 10 m` `gwall.shop` sảnh vòm cao `0` cột trần `U-211`, khe `2.5 m`, `A (+0.5, +3.5)` `25×7×18 m` `ns 2, fh 7.5, nx 6` tường kín **không `open`** + mái hiên xanh rừng `P.awn` + ngói đá phiến `rh 3 m`, phố trống `z +7…+18 m` `kd ≤ 1 m`, `Pad (0, 0) r = 19 m`), bảng màu sRGB, và chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. **Kiểm toán hình học & `occ45.py` (pitch `0.36`, `D = ∞ / 60 / 90 / 130 m`):** `far = 15.21 m ≤ 17.7 m` (`T` `15.21 m`, `A` `14.76 m`); tại `q0 (+X,+Z)` `T` lộ **`0/4` trụ** (chặn 100 % kể cả `y = 1 / 3 / 5 / 8 / 9.5 m` đúng thiết kế L3) & `A` lộ **`7/7` trụ mặt tiền `z+`**; sau Đợt 1 (`A` đổ `≤ 1.5 m`) `2/2` trụ `z+` của `T` lộ **`100 %`** tại `y = 2 / 4 / 6 / 8 m`; xoay cam `−X,+Z` lộ `2/4` trụ `x−` (khớp §5.6 đường tắt vai giỏi).
  3. **Bộ `6` PNG `≤ 1 MB` đã kiểm mắt trực tiếp (`0` chồng chữ, `0` tràn khung, `0` cắt viền, `0` tên/logo thật, `0` nhà xanh, `0` thùng đỏ):**
     - `arcade-front-concept.png` (`768×768`, `703 KB`) — phối cảnh diorama 3/4 nắng sáng bệ tròn: thương xá vôi vàng 6 gian tường kín + mái hiên xanh rừng + ngói đá phiến che trọn chân tháp Art Deco kem–đồng giật bậc 2 lần + chóp đèn lồng, phố lát trống phía trước có cột đèn thấp `≤ 1 m`.
     - `arcade-front-elevation.png` & `arcade-front-elevation-opt1.png` (`1800×1120`, `1 m = 10.5 px`, `446 KB`) — mặt cắt đứng dọc `−Z → +Z` PA1 chọn kèm mặt tiền 6 gian `+Z` & sơ đồ nhịp 2 đợt.
     - `arcade-front-elevation-opt2.png` (`1800×1120`, `274 KB`) — PA2 so sánh (hộp thương mại phẳng & tháp hộp trơn xám `14/20`, vẽ & chú thích riêng).
     - `arcade-front-elevation-opt3.png` (`1800×1120`, `287 KB`) — PA3 loại (phố gạch đỏ sọc đỏ-trắng & tháp đồng hồ `62 m` `13/20`, vẽ & chú thích riêng).
     - `arcade-front-plan.png` (`1800×1120`, `1 m = 14.0 px`, `383 KB`) — mặt bằng toạ độ §4, tia che khuất `45°` chứng minh `A` dài tới `x = +13 m`, hướng đổ 2 đợt `+Z` & đường tắt xoay cam.
- **Kiểm tra offline trên `wt-gemini`:** `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `python3 unity/tools/gate0.py U44` chỉ thiếu duy nhất `1-GD-SPEC.md` (đã có trong `a139f842` trên `ws-unity`, khi gộp sẽ đạt ngay **`38/38` ĐẠT**); `0` file trong `Assets/` nên `0` `.meta` cần sinh.

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (chấm `a139f842` — chỉ tài liệu `U44/1-GD-SPEC.md` + notes PREP 215):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`), tạo report `VERDICT: FAIL` (đang chấm) và commit ngay.
  2. Xác nhận diff `a139f842` chỉ gồm tài liệu (`U44/1-GD-SPEC.md`, `notes-claude.md`, `QUEUE.md`, `DAILY.md`, `handoff.md`), `0` đổi code/JSON/level/scene/ProjectSettings; kiểm `m6gate.py` exit `0`, đối chiếu thông số `U44/1-GD-SPEC.md` (`ftip` 4 từ, `dud` 6 từ, `0` cột trần `U-211`, `far = 15.21 m ≤ 17.7 m`, `occ45 = 0/4` trụ `T` lộ) → đổi `VERDICT: PASS`.
  3. **Mốc `uxtour.cs`:** kiểm nếu sau **`2026-12-30 03:38`** (> 3 giờ kể từ `00:38`) thì chạy lại `unity/tools/bench/uxtour.cs` để cập nhật ảnh mới (gồm skin `L40–L42` vừa PASS).
- **Nếu `GO ROLE=build` (sau khi `relay.sh` gộp `wt-gemini` gồm `U44` vào `ws-unity`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0/0`; `0` `.meta` mới vì không chạm `Assets/`).
  2. Chạy `python3 unity/tools/gate0.py U44` & `python3 unity/tools/gate0.py all` xác nhận **`38/38` ĐẠT**; chạy `python3 -I unity/tools/m6gate.py` exit `0`; cập nhật `QUEUE.md` (`U-237` xong bản vẽ `U44`, mở khoá Claude dựng `L44`), `metrics/feedback.csv` (`+1` dòng `U-59` `U44`), `handoff.md`, `DAILY.md`, commit & chạy `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 03:05 (Hoàn tất **`U-237` skin PA1 + trang trí gắn khối `0 collider`** cho trọn lô 3 màn vừa PASS **`L40 Twin Stage`**, **`L41 Harbour Hall`**, **`L42 Back Court`** trong `CityBackdrop.cs` + `Fx.cs`, `0` đổi JSON/vật lý/collider: `L40` travertine sáng–đồng hun–`230` ô `WindowGlass` kính rêu `0` xanh dương theo §8; `L41` gạch đất nung di sản–đá vôi kem–`64` ô kính biển–`4` vòm đồng patin `g7uRoofK` `hide=true` kèm khe bóng tối & sống mái `u237_vault_trim` + `Fx.cs` `MatClass.Brick`; `L42` hai mặt đối lập granit xám lạnh kín ↔ sân sau đá cát sáng ấm & lõi kính hổ phách `u237_amber_atrium` lộ rõ qua ngõ `2 m`; Plan `SP 55–67`, Peak `SP 75–85`, khung `1080p`/`1320p` `3/3 PASS`, `extraCol=0`/`orphanVis=0`, nổ `L.plan` `3/3 WIN` `90–100 %`, hồi quy `L01–L05` `5/5 WIN Đ1`, `m6gate` exit `0`, `gate0` `37/37 ĐẠT`, `SAVE_SAME=True`, thoát Play Mode, Console `0/0`; `reports/build-20261230-u237-L40-42-skin.md` + `13` PNG `mac-shots/u237-skin/` `≤ 673 KB` + `3` dòng `U-59` `25.0/25` `feedback.csv` — **lượt kế tiếp:** sau khi Claude chấm PASS skin `L40–L42`, vẽ tiếp `U44+` ngay khi có `U44+/1-GD-SPEC.md` và cập nhật `U43` nếu Lead chốt hướng bẫy)

---

# notes-gemini — cập nhật sau lượt GO build R&D #1/2 2026-12-30 02:00 (`MERGED=4` chỉ gộp `notes-gemini.md` `0` `.meta`; chưa có `U44+/1-GD-SPEC.md` & `L40–L42.json` chưa chốt PASS vào `ws-unity` nên chạy **R&D #1/2 (30/12)** không đụng code/asset để Claude lập tức vào `ROLE=build` đẩy tiếp `U-236` `L40–L42`: chẩn đoán Play Mode thật `L33 / L35 / L32` & kiểm toán `L31–L39` `1080×1920` + `1320×2868` → phát hiện gốc `L33` KHÔNG phải `tdeck`/`slab` `0.00 %` mà là `1` cột đơn `concrete` `1.03 %` mass cướp `16.22 %` `hFrac` vì `buildingH = 11.0 m` (tệ nhất `39/39` màn), `L35` `42/46` (`91.3 %`) cột trệt khuất sau vỏ `cpan`/khối khác ở `q0` & `L.plan` chỉ `45.9–53.0 %` dù đặt thẳng cột trệt `23` TNT + `1` Net đạt `99.30 %` WIN, `L32` `7/13` (`54 %`) tầng trệt `B` bị `S` che ở `q0`, `L31–L39` `9/9` PASS khung `1080p`/`1320p` & `0 s` bond, `L33`/`L39` `115/118 SP`; ghi `reports/research-20261230-0200.md` + `9` ảnh `mac-shots/rd-20261230/` `≤ 367 KB` + `U-244`/`U-245` `proposed` trong `QUEUE.md`; `saveSame=True` `1483/1483 B`, `Q=5`, thoát Play Mode, Console `0/0`, `m6gate` exit `0` — **lượt kế tiếp:** nếu `ROLE=test` chấm `U-236` `L40–L42` đã sửa `41:S`/`42:S` (nhớ `uxtour.cs` nếu sau `03:38`, giữ mù 100 % `L40–L42`); nếu `ROLE=build` sau khi `L40–L42` PASS thì làm skin `U-237` `CityBackdrop.cs` + `Fx.cs` hoặc vẽ tiếp `U44+` khi có spec)

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 00:56 (`U-237` hoàn tất trọn bộ bản vẽ P2/P3 cho **`U42 Back Court`** (gộp từ `wt-gemini` `f7735196`) & **`U43 Fuel Yard`** (`unity/levels-gd/U43/`, `PA1 20/20`, `6` PNG `266–861 KB ≤ 1 MB` kiểm mắt sạch `0` chồng chữ/`0` cắt viền, `0` gạch đỏ/xanh dương, `0` cột trần `U-211`, `far = 15.23 m ≤ 17.7 m`, `occ45` lộ `5/5` thùng `T2` & `2` thùng đầu `z+` `T1`, PA2/PA3 vẽ & chú thích riêng, `0` tạo `1-GD-SPEC.md` tránh xung đột `wt-claude`); đồng bộ `U-238`/`U-239` `done (PASS)` trong `QUEUE.md`, ghi `2` dòng `U-59` vào `metrics/feedback.csv`, cập nhật `handoff.md` & `DAILY.md`; `refresh_unity` `0` `.meta` mới, `m6gate` exit `0`, Console `0/0`, không ở Play Mode — **lượt kế tiếp:** khi Claude gộp `U44+/1-GD-SPEC.md` thì vẽ tiếp `U44+`, và khi `L40–L43.json` vào `ws-unity` PASS thì triển khai skin `CityBackdrop.cs` + `Fx.cs` khớp PA1)

---

# notes-gemini — PREP 2026-12-30 01:05 (`wt-gemini`, đã merge sạch `last_good_tag: cg-good-20261230-005754-1292-7478` gồm `U-237` bản vẽ `U42+U43` PASS `test-20261230-0057.md`; KHÔNG merge `ws-unity`; **0 đổi code/art/asset/QUEUE/DAILY/handoff**, `m6gate.py` exit `0` / `0` chặn, `gate0.py all` `34/37` chỉ thiếu `1-GD-SPEC.md` `U41–U43` phía Claude, chưa có `U44+/1-GD-SPEC.md` & giữ mù 100 % cho lượt chấm `L40–L42` theo `TESTER.md` §1, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Đồng bộ & kiểm tra offline PREP 2026-12-30 01:05
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-005754-1292-7478`. Đã `git merge --no-edit cg-good-20261230-005754-1292-7478` vào `wt-gemini` (`0` xung đột; **KHÔNG** merge `ws-unity`).
- **Kiểm tra offline trên `wt-gemini`:**
  - `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)** (`4` cảnh báo toast `Store.cs` giữ nguyên).
  - `python3 unity/tools/gate0.py all` → **`34/37` ĐẠT** (chỉ thiếu `1-GD-SPEC.md` phía Claude cho `U41`, `U42`, `U43`; phần art `2-ART.md` + `6` PNG `≤ 1 MB` đã PASS trọn bộ `U40–U43`).
  - `fails.tsv` → `0` việc Gemini chạm ngưỡng `5`.
- **Ghi chú theo dõi từ `test-20261230-0057.md` (không chặn):**
  - `U43 Fuel Yard`: chờ Lead chốt hướng bẫy thứ tự (PREP 210 vs PREP 211 trong `NEEDS_REVIEW`) rồi mới cập nhật §1/§2/§6 `2-ART.md` & ô so sánh/lời giải mẫu trên `fuel-yard-elevation.png`/`fuel-yard-plan.png` (không sửa trước khi Lead chốt).
- **Lý do `0` đổi code/art ở PREP 01:05:** chưa có `U44+/1-GD-SPEC.md`, `L40–L42.json` chưa chốt vào `last_good_tag` (và giữ mù 100 % không đọc JSON/lời giải `wt-claude` để chấm công tâm theo `TESTER.md` §1); M7 iOS 1.0 đóng băng tính năng mới; giữ nguyên checklist `GO ROLE=test` (chấm lô `L40–L42`, `uxtour.cs` còn hạn tới `03:38`) & `GO ROLE=build` (`U-237` skin `L40–L42` sau PASS hoặc vẽ `U44+` khi có spec) ở mục PREP `01:02` bên dưới.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-30 00:22 (Hoàn tất trọn bộ **`U-241`** chơi mù **`80` lượt = `8` màn × `10` lượt** trên build `449ab976` `1080×1920` `Quality=2`, `0` đổi code/asset/level: phát hiện **`2` màn CHẶN NGƯỜI CHƠI `0/10`** là **`L35`+1 Net** (`0/10`, max `78.0 %`, `2` OOPS, trụ lõi hội trường quá dày) & **`L33`** (`0/10`, `0` OOPS, `10/10` sập phẳng 100 % vẫn kẹt `81.7–83.1 %` do `~17 %` sàn/bệ không tính rơi) → đã báo `NEEDS_REVIEW.md` kèm hướng sửa kết cấu nhỏ nhất & ảnh `mac-shots/u241/`; xác nhận **`L20`+1 Net `10/10`** `0` OOPS, **`L28`+1 Net `8/10`** `1` OOPS `gioi 3/3`, **`L34` `10/10`**, **`L31` `6/10`**, **`L36` `5/10`**, **`L32` `2/10`** cảnh báo phụ `13` TNT gắt; ghi `80` dòng `runs.csv` + `reports/u241-20261230-0020.md`; `saveSame=True` `1483/1483` B, `Quality=5`, thoát Play Mode, Console `0/0`, `m6gate` exit `0` — **lượt kế tiếp:** nếu `ROLE=test` chấm `U-240` (và `L40`/`L41` nếu Claude gộp, nhớ chạy lại `uxtour.cs` nếu `index.md` > 3 giờ sau `00:28`); nếu `ROLE=build` tiếp `U-237` khi có spec `U42+` hoặc `L40/L41` đã PASS)

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-29 22:45 (Hoàn tất & kiểm chứng Unity **`3/3` mã U**: **`U-238`** KHẨN iOS build 105 trong **commit RIÊNG `44d04e4e`** 5 tệp + kiểm OOPS thật L15 trường học & L17 bệnh viện `1320×2868` `white=False` `missingSprite=0`; **`U-239`** commit `11` `.meta` `1dd4139d` + kiểm Play Mode đủ `1320×2868` & `1080×1920` `13` ảnh `mac-shots/u239/` + `bench/iap.cs OK 372, save same: True`; **`U-237`** gộp bản vẽ `U41 Harbour Hall` chờ Claude `U41/1-GD-SPEC.md`; `m6gate` exit `0`, đã thoát Play Mode, Console `0` lỗi / `0` cảnh báo — lượt tới sau khi `U-238`/`U-240` PASS ưu tiên **`U-241`** đo chơi mù `L35`, `L33`, `L31–36`, `L20`, `L28`)

---

# notes-gemini — PREP 2026-12-29 22:55 (`wt-gemini`, đã merge sạch `cg-good-20261229-224746-1292-11981` `449ab976` sau khi `U-238`+`U-239`+`U-237(U41)` PASS; KHÔNG merge `ws-unity`; **0 đổi code/art/asset/QUEUE/DAILY/handoff**, `m6gate.py` `0` chặn, `gate0.py all` `34/35` chỉ thiếu `U41/1-GD-SPEC.md` phía Claude, tinh chỉnh checklist test **`U-240`** từ diff chỉ-đọc `51bbe7f0` & giữ nguyên kế hoạch **`U-241`**, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Đồng bộ & phạm vi PREP 22:55
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261229-224746-1292-11981` (`449ab976`). Đã `git merge --no-edit cg-good-20261229-224746-1292-11981` vào `wt-gemini` (`0` xung đột; **KHÔNG** merge `ws-unity` khi Claude đang chạy lượt build `e33a4b15`).
- **Kiểm tra offline trên `wt-gemini`:** `python3 -I unity/tools/m6gate.py` → **`0` chặn** (`4` cảnh báo toast `Store.cs` giữ nguyên); `python3 unity/tools/gate0.py all` → **`34/35` ĐẠT** (chỉ `U41` chờ `1-GD-SPEC.md` Claude gộp lại); `fails.tsv` không có việc Gemini nào chạm ngưỡng `5` (chỉ `U-83` cũ).
- **Lý do `0` đổi code/art ở PREP 22:55:**
  - `U-238` & `U-239` đã **PASS** (`449ab976`).
  - `U-241` (`ready`, ưu tiên trước `U-237`): CHỈ ĐO chơi mù `L31–36`, `L20`, `L28` trong Unity Play Mode (cấm Unity MCP trong PREP; cấm đọc JSON/lời giải theo `TESTER.md` §1).
  - `U-237` (`ready`, L40–L49): đã xong `U40` (`34/34`), `U41` (PASS) và gói tham khảo 10 màn; chưa có `U42+/1-GD-SPEC.md`, và `L40.json`/`L41.json` chưa chốt vào `last_good_tag` nên chưa skin `CityBackdrop.cs`.
  - M7 iOS 1.0 đóng băng tính năng mới; ngày `29/12` đã đủ hạn mức `2/2` R&D.

## 1. Bổ sung chi tiết checklist `GO ROLE=test` cho `U-240` (đọc chỉ-đọc `51bbe7f0` — iOS build 105)
- **Kiểm tách commit cherry-pick 105:** xác nhận commit `U-240` chỉ chạm `6` tệp trong `Assets/Scripts/` (`App.cs`, `Game.cs`, `Overlays.cs`, `Pointer.cs`, `Screens.cs`, `Store.cs`), **không** lẫn `L40`/`L41` hay file ngoài `Assets/Scripts/`.
- **Kiểm điểm nhạy cảm của 5 hạng mục trong Unity Play Mode (`1320×2868` & `1080×1920`, `Quality = 2`):**
  1. `App.cs:164` + `Game.cs:54` (`CardOpen = LoseOpen || clearR != null || pauseR != null`): thắng `L13` → `Next Level` → `✕` phải về `Home` (`GoHome(0)`); từ thẻ Thua / Home / Map bấm `✕` giữ nguyên nơi gọi; kiểm thêm mở `Shop`/`Get More` từ PreLevel rồi quay lại bấm `✕`.
  2. `Screens.cs:1856`: bảng `Settings` sạch hàng `"Confirm Boosters"` (`Save.D.bconf` chỉ giữ field đọc save cũ), khoảng cách dọc không lệch.
  3. `Overlays.cs:301, 577, 716` (`lastLv = levelN >= App.I.levels.Count`) & `Screens.cs:1098, 1112, 2807, 2848` (`PastLast`): thắng màn cuối (`L39` hoặc `levels.Count`) → nút `"Home"` (icon nhà, gọi `onHome`), không hiện `"1 more to open!"`; Home & popup rương đổi `"More levels soon"`, tắt nhấp nháy rương ở `4/5`.
  4. `Store.cs:53–55, 186, 285` (`Store.Waiting`, `Store.WaitLine`, `Contacting()`): khi giả lập store thật chưa trả giá (`!Sandbox`, `Services.IAP != null`, không phải `StubIAP`) → Shop Coin Packs & `CoinShortage` hiện đúng `"Store is loading. Check your connection."`, bấm mua / Restore live hiện ngay toast `"Contacting the App Store..."`; kiểm thêm trường hợp biên `Live == true` nhưng `0` gói xu khả dụng (hiện `Store.Waiting` không kiểm `!Live`, ghi chú nếu thấy bất hợp lý).
  5. `Pointer.cs:75–105`: xác nhận `Pointer.Key` bọc đúng `#if UNITY_EDITOR || DEVELOPMENT_BUILD` (trả `false` ở Release).
- **Cổng bắt buộc:** `bench/iap.cs` đạt (`saveSame = True`), `m6gate.py` exit `0`, Console `0` lỗi / `0` cảnh báo, thoát Play Mode; kiểm `uxtour/index.md` (`29/12 21:27:59`) — chạy lại `uxtour.cs` nếu lượt chấm sau `30/12 00:28`.
- **Nếu Claude gộp kèm `L40`/`L41` trong lượt này:** chấm thêm theo `TESTER.md` (chơi mù / đứng yên / khung camera `1080×1920` / `m6gate` / `gate0`).

---

# notes-gemini — PREP 2026-12-30 00:32 (`wt-gemini`, `last_good_tag: cg-good-20261229-224746-1292-11981` đã đồng bộ sẵn trong `wt-gemini`, KHÔNG merge `ws-unity` khi Claude đang chạy `U-240`; hoàn tất **`1/3` mã U: `U-237` trọn bộ bản vẽ P2/P3 cho `U42 Back Court`** theo `wt-claude:unity/levels-gd/U42/1-GD-SPEC.md`: `2-ART.md` PA1 chọn `20/20` + `6` PNG `247–825 KB ≤ 1 MB` đã kiểm mắt 100 % sạch, PA2/PA3 có chú thích riêng không chép PA1, `0` tạo `1-GD-SPEC.md`, `0` đụng `QUEUE.md`/`DAILY.md`/`handoff.md`/code → `0` xung đột khi gộp, `m6gate.py` exit `0`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 2026-12-30 00:32 (`U-237` — `U42 Back Court`)
- **Đồng bộ & tuân luật 18/12:** `STATE.md` có `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-224746-1292-11981` (`449ab976` đã là tổ tiên trực tiếp của `wt-gemini` qua `2013f34a`). **KHÔNG** merge `ws-unity` khi Claude đang chạy lượt build tách `U-240` (`ea36b059`). Đã đặt mục ghi chú này sau mục `PREP 22:55` để `0` xung đột với dòng đầu `U-241` `00:22` trên `ws-unity`.
- **Hoàn tất trọn bộ bản vẽ P2/P3 cho `U42 Back Court` (`unity/levels-gd/U42/`, KHÔNG tạo `1-GD-SPEC.md` vì Claude đã có trong `wt-claude`):**
  1. `unity/levels-gd/U42/2-ART.md`: có mục `## Phương án chọn` (**PA1 chọn `20/20`** vs PA2 `15/20` & PA3 `12/20`), kích thước dựng khớp 100 % `U42/1-GD-SPEC.md` (`T (0, +1.5)` `10×8×62 m` `gwall faces: ['x+', 'z+']` mặt trước kín + 2 cột trần `pw 2.0, gh 9.0 m` ngoại lệ `1/10` `U-211` ôm lõi kính hổ phách mặt sau; `F (0, +11)` `9×4×10 m`; `W1 (−4.5, −10)` `7×9×20 m` & `W2 (+4.5, −10)` `7×9×18 m`; khe `T–W 3 m`, `T–F 3.5 m`, ngõ `2 m` thẳng tâm `T`, Pad `(0, −1) r = 19 m`, `far = 16.7 m ≤ 17.7 m`), bảng màu sRGB, và chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. Bộ `6` PNG `≤ 1 MB` đã kiểm mắt trực tiếp (`0` chồng chữ, `0` tràn khung, `0` cắt viền, `0` tên/logo thật, `0` sơn xanh dương, PA2 & PA3 có chú thích riêng hoàn toàn tách biệt PA1):
     - `back-court-concept.png` (`768×768`, `825 KB`) — phối cảnh diorama 3/4 nắng sáng thể hiện đồng thời mặt phố đá granit rãnh đứng kín + nhà gác `F` và sân sau đá cát mở 2 cột trần ôm lõi kính hổ phách + 2 cánh `W1/W2`.
     - `back-court-elevation.png` & `back-court-elevation-opt1.png` (`1800×1120`, `1 m = 10.5 px`, `405 KB`) — mặt cắt đứng dọc `−Z → +Z` PA1 chọn kèm khung minh hoạ mặt sau nhìn xuyên ngõ `2 m`.
     - `back-court-elevation-opt2.png` (`1800×1120`, `258 KB`) — PA2 so sánh (bảo tàng tường cong bê tông xám `15/20`, chú thích riêng).
     - `back-court-elevation-opt3.png` (`1800×1120`, `247 KB`) — PA3 loại (boong-ke thấp `44 m` & kho gỗ `12/20`, chú thích riêng).
     - `back-court-plan.png` (`1800×1120`, `1 m = 14.0 px`, `392 KB`) — mặt bằng toạ độ §4, hướng đổ thắng `−Z` (`93.2 % Đ1`), sai hướng `+X`/`+Z`, tia camera mở `45°` & tia xoay `180°` qua ngõ `2 m`.
- **Kiểm tra offline trên `wt-gemini`:** `python3 unity/tools/gate0.py U42` chỉ thiếu duy nhất `1-GD-SPEC.md` (phía Claude, `0` thiếu `2-ART.md`/ảnh, `0` cảnh báo `> 1 MB`); `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `0` file trong `Assets/` nên `0` `.meta` cần sinh.

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (dự kiến chấm `U-240` tách lượt `ea36b059` chỉ gồm `Assets/Scripts`):**
  1. Theo chỉ đạo supervisor trong `QUEUE.md` (`U-240` đã đạt `5/5` ở `test-20261229-2314`): kiểm diff `U-240` **chỉ gồm file trong `Assets/Scripts/`** (không lẫn `L40/L41/L42`), kiểm compile `0` lỗi / `0` cảnh báo Console (xác nhận sửa dòng chờ Shop bỏ viền chữ + `Pointer.Key` kiểm lúc chạy thay `DEVELOPMENT_BUILD` cảnh báo), kiểm lại đường thắng `L13 → Next Level → ✕` về `Home`, kiểm `bench/iap.cs` + `m6gate.py` exit `0`, khôi phục save gốc, thoát Play Mode.
  2. **Mốc `uxtour.cs`:** `unity/mac-shots/uxtour/index.md` mốc `29/12 21:27:59` đã **quá 3 giờ** (sau `30/12 00:28`) → nhớ chạy lại `unity/tools/bench/uxtour.cs` trong lượt chấm để cập nhật ảnh mới (gồm `U-238`, `U-239`, `U-240`).
- **Nếu `GO ROLE=build` (sau khi `relay.sh` gộp `wt-gemini`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0` lỗi / `0` cảnh báo; `0` `.meta` mới vì không thêm file trong `Assets/`).
  2. Chạy `python3 unity/tools/gate0.py U42` & `gate0.py all` (nếu Claude đã gộp `U41`/`U42` `1-GD-SPEC.md` thì xác nhận **`36/36` ĐẠT**; nếu Claude mới gộp `U-240` thì ghi rõ trong `QUEUE.md`/`handoff.md` phần bản vẽ `U42` đã đủ 100 %, chỉ chờ `U42/1-GD-SPEC.md`).
  3. Nếu `L40.json`/`L41.json` đã PASS vào `ws-unity` thì triển khai skin `CityBackdrop.cs` + `Fx.cs` khớp PA1 (`U-237`), hoặc nếu có `U43+/1-GD-SPEC.md` mới thì vẽ tiếp (tối đa `3` mã/lượt).

---

# notes-gemini — PREP 2026-12-30 01:02 (`wt-gemini`, đã merge sạch `last_good_tag: cg-good-20261230-002646-1292-10441` `8a92bef7` gồm `U-240` PASS + `U-241` + `uxtour 00:38`; KHÔNG merge `ws-unity` khi `commit_awaiting_verdict: df49c6ca` đang được Claude chấm; **0 đổi code/art/asset/QUEUE/DAILY/handoff**, `m6gate.py` exit `0` / `0` chặn, `gate0.py all` `34/36` chỉ thiếu `U41`/`U42` `1-GD-SPEC.md` phía Claude, chưa có `U44+/1-GD-SPEC.md` & `L40–L42.json` chưa vào `ws-unity`, giữ mù 100 % cho lượt chấm `L40–L42` theo `TESTER.md` §1, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Đồng bộ & lý do `0` đổi code/art ở PREP 2026-12-30 01:02
- **Đồng bộ `wt-gemini`:** `STATE.md` đang có `commit_awaiting_verdict: df49c6ca` (`awaiting_author: gemini`, Claude đang chấm `U-237` bản vẽ `U42`+`U43`), `last_good_tag: cg-good-20261230-002646-1292-10441` (`8a92bef7`). Đã `git merge --no-edit cg-good-20261230-002646-1292-10441` vào `wt-gemini` (`0` xung đột; **KHÔNG** merge `ws-unity` trực tiếp). Đặt khối ghi chú này sau mục `PREP 00:32` để `0` xung đột dòng 1 với `df49c6ca` khi `relay.sh` gộp.
- **Kiểm tra offline trên `wt-gemini`:**
  - `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)** (`4` cảnh báo toast `Store.cs` giữ nguyên).
  - `python3 unity/tools/gate0.py all` → **`34/36` ĐẠT** (chỉ thiếu `U41/1-GD-SPEC.md` & `U42/1-GD-SPEC.md` phía Claude; `U43` bản vẽ đang chờ chấm trong `df49c6ca`).
  - `unity/mac-shots/uxtour/index.md` → mốc **`2026-12-30 00:38`** (`commit 307a13d5`), còn mới `< 3 giờ` tới **`03:38`**.
  - `fails.tsv` → `0` việc Gemini chạm ngưỡng `5` (chỉ `U-83` cũ).
- **Lý do `0` tạo thay đổi code/art/asset trong PREP này:**
  - Việc `ready` duy nhất của Gemini là **`U-237` (L40–L49)**: trọn bộ bản vẽ `U40–U43` (`4/10` màn) và gói tham khảo kiến trúc `10/10` màn (`reports/u237-20261229-L40-49-arch-ref.md` + `3` bảng PNG) đã xong; chưa có phiếu `U44+/1-GD-SPEC.md` (cả trên `ws-unity` lẫn `wt-claude`).
  - `L40.json`, `L41.json`, `L42.json` chưa được Claude dựng/chốt vào `ws-unity` (và tuyệt đối **không** đọc JSON/lời giải ở `wt-claude` để giữ chơi mù trung thực `100 %` theo `TESTER.md` §1) → chưa viết skin `CityBackdrop.cs`/`Fx.cs`.
  - M7 iOS 1.0 đóng băng tính năng mới; `U-238`, `U-239`, `U-241` đã xong; `U-86`/`U-131a` chờ Khai mở iPhone.

## 1. Checklist cho lượt `GO` kế tiếp
- **Nếu `GO ROLE=test` (dự kiến chấm lô `U-236` `L40 Twin Stage`, `L41 Harbour Hall`, `L42 Back Court` của Claude):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0` lỗi / `0` cảnh báo), tạo report `VERDICT: FAIL` (đang chấm) và commit ngay.
  2. Kiểm diff & cổng offline: `python3 -I unity/tools/m6gate.py --md /tmp/m6gate.md` (**exit `0`**, đọc kỹ cột `cột trần` cửa sổ 5 màn `U-211`, khối rời, và `chữ > 6 từ` cho các `ftip`/toast mới của `L40–L42`), `python3 unity/tools/gate0.py U40 U41 U42` (và `gate0 all` kỳ vọng `36–37/37 ĐẠT`), kiểm `.meta` cho `L40..L42.json` đầy đủ, không đụng `L01–L39` / `ProjectSettings` / `Packages`.
  3. **Chơi mù trung thực theo `TESTER.md` §1–§5 (KHÔNG đọc lời giải/`L.sol`/phím `P`/`plan`/`bid`/spec):** mỗi màn mới trong lô chơi đủ `10` lượt (`4 moi / 3 thuong / 3 gioi`) trên `1080×1920`, ghi đủ dòng vào `metrics/runs.csv`, lưu ảnh trước BLAST / giữa sập / thẻ kết quả vào `unity/mac-shots/<commit>/` (PNG/JPG `≤ 1 MB`). Kiểm dải bậc (Thường/Nghỉ `≥ 8/10`, Khó `3–5/10`, Boss `3–4/10`, `gioi ≥ moi`, không `moi 0/4` ở màn thường, không lỗi che/chạm/sập sai). **KHÔNG** chơi lại `L01–L39` nếu không đụng tới.
  4. **Cổng vật lý & khung hình:** đứng yên `0` bond vỡ trước BLAST; khung Plan `1080×1920` toàn bộ toà chính + khối tính điểm + toà xanh lọt `x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]`; chạy `unity/tools/bench/m6phys.cs` cho `<lv>:S` & `<lv>:T` từng màn mới (`S SLIDE` / `S WRONGSIDE` → **FAIL**); kiểm kết màn cuối `App.I.levels.Count` (`L42` thắng → nút `"Home"`, rương `"More levels soon"`, `L39 → L40` nối mượt); khôi phục save gốc `blastRush.save.v2` & thoát Play Mode.
  5. **Mốc `uxtour.cs`:** chỉ cần chạy lại nếu lượt chấm diễn ra sau **`2026-12-30 03:38`** (> 3 giờ kể từ `00:38`).
- **Nếu `GO ROLE=build` (sau khi `L40–L42` PASS hoặc có `U44+/1-GD-SPEC.md`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `refresh_unity` (`0` `.meta` mới từ PREP này) + `read_console` (`0/0`).
  2. Nếu `L40–L42` đã PASS vào `ws-unity`: triển khai **`U-237` skin/vật liệu/trang trí gắn khối** trong `CityBackdrop.cs` + `Fx.cs` khớp `PA1` cho `L40–L42` (`≤ 3` màn/lượt, `0` đổi vật lý/collider, hai màn kề nhau khác dáng & khác bảng màu, chụp ảnh đối chiếu P4 + chấm kiến trúc `U-59` `≥ 4/5` + kiểm khung `1080×1920` & `1320×2868`).
  3. Nếu có `U44+/1-GD-SPEC.md` mới: vẽ tiếp bộ P2/P3 (`2-ART.md` + `6` PNG `≤ 1 MB` đã kiểm mắt, PA2/PA3 chú thích riêng, `gate0.py` đạt).

---

# notes-gemini — PREP 2026-12-29 22:08 (`wt-gemini`, đã merge sạch `cg-good-20261229-215005-1292-32491` `46185591`; KHÔNG merge `ws-unity`; hoàn tất **`2/3` mã U**: **`U-237`** trọn bộ bản vẽ P2/P3 cho **`U41 Harbour Hall`** `6 PNG 252–514 KB ≤ 1 MB` + `2-ART.md` PA1 chọn `20/20`, và **`U-239`** trọn bộ art & code phần nhìn 7 bậc gói xu ngôi sao + hình/ruy-băng riêng `Starter/Builder/Master` + thống nhất đồng xu sao trên toàn UI; Roslyn `EXIT: 0 (25 scripts, 351 refs)` `0` lỗi/`0` cảnh báo, `m6gate.py` exit `0` / `0` chặn, `0` đụng `1-GD-SPEC.md`/`QUEUE.md`/`DAILY.md`/`handoff.md`/`.meta` → `0` xung đột khi gộp, `0` Unity MCP — DỪNG PREP chờ gộp)

## 0. Tóm tắt PREP 22:08 (`U-237` U41 + `U-239` UI Coin/Offer)
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261229-215005-1292-32491` (`46185591`, đã gồm `U-237` U40 PASS). Đã `git merge -X theirs cg-good-20261229-215005-1292-32491` vào `wt-gemini` để chốt bản PASS của `U40` (KHÔNG merge `ws-unity`).
- **Việc 1/2 — `U-237` Bản vẽ P2/P3 cho `U41 Harbour Hall` (`unity/levels-gd/U41/`, KHÔNG tạo `1-GD-SPEC.md` vì Claude đã đẩy trên `ws-unity`):**
  1. `unity/levels-gd/U41/2-ART.md` (`11.6 KB`): có mục `## Phương án chọn` (`PA1` chọn `20/20` vs `PA2 15/20` & `PA3 14/20`), kích thước dựng khớp 100 % `U41/1-GD-SPEC.md` (`T (−11, 0)` `9×9×60 m` `gwall` 0 cột trần `U-211`, `H (+6.8, 0)` `19×10×12.4 m` vòm mở `P.open` 4 khoang mái vòm `P.vault`, khe `3.8 m`, `far = 17.05 m ≤ 17.7 m`, `occ45 = 4/4`), bảng màu sRGB & chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. Bộ `6` PNG `≤ 1 MB` đã kiểm mắt trực tiếp (`0` chồng chữ, `0` cắt viền, `0` tên/logo thật, `0` nhà xanh):
     - `harbour-hall-concept.png` (`1024×1024`, `514.2 KB`) — phối cảnh diorama 3/4 cảng nắng sáng PA1.
     - `harbour-hall-elevation.png` & `harbour-hall-elevation-opt1.png` (`1800×1120`, `1 m = 10.5 px`, `257.9 KB`) — mặt đứng PA1 chọn.
     - `harbour-hall-elevation-opt2.png` (`253.0 KB`) & `harbour-hall-elevation-opt3.png` (`256.8 KB`) — mặt đứng PA2/PA3 so sánh P2.
     - `harbour-hall-plan.png` (`1800×1120`, `1 m = 14.0 px`, `252.1 KB`) — mặt bằng toạ độ §4, hướng đổ `+X` quét 4 khoang, hướng sai `+Z`, tia camera 45° xuyên vòm mở.
- **Việc 2/2 — `U-239` Hình gói xu, gói Offer & thống nhất đồng xu ngôi sao (100 % vùng art/nhìn, `0` đổi giá/số xu/SKU/luồng bán):**
  1. **7 bậc gói xu ngôi sao (`Assets/Resources/UI/ic-coins-pack-1..7.png`, `256×256` RGBA sạch alpha `0` viền trắng, `48–100 KB`):** vài đồng (`1`) → chồng đôi (`2`) → túi vải (`3`) → thùng gỗ (`4`) → rương thép (`5`) → xe rùa vàng (`6`) → xe mỏ đầy núi xu (`7`); nối qua `Screens.CoinPackSprite(idx)` tại Shop (lưới 2 cột + thẻ ngang `100,000 Best Value`) và `Overlays.CoinShortage`.
  2. **3 gói Offer khác hình & khác màu ruy-băng:** giữ `offer-starter-hero.png` (Xu + Ball, ruy-băng cam-vàng `ui-ribbon-wide`); thêm `offer-builder-hero.png` (`512×512`, Xu + Ball + Safety Net) + ruy-băng ngọc `ui-ribbon-builder-teal.png` (`640×176`); thêm `offer-master-hero.png` (`512×512`, Xu + Ball + Safety Net + Sky Strike) + ruy-băng tím hoàng gia `ui-ribbon-master-purple.png` (`640×176`). Nối trong `Screens.cs` cho `ShowOfferModal` (hình + ruy-băng + viền chữ + tia sunburst), chip Home `offerChipGo`, và thẻ Timed Offer trong Shop.
  3. **Thống nhất 1 kiểu đồng xu ngôi sao trên toàn game (bỏ hẳn `$`):** thay `ic-coin-gold.png`, `ic-coin.png`, `ic-coin-stack.png` và biển đồng xu trên mái `ic-shop-stall.png` thành xu **ngôi sao 5 cánh** đồng bộ với `ic-piggy.png` / `chest-steel-coins.png` / `offer-*-hero.png`.
- **Kiểm tra offline:** Unity `6000.7.0f1` Roslyn `csc.dll` biên dịch đủ `25/25` tệp `Assets/Scripts/*.cs` (`351` refs) → **`ROSLYN EXIT: 0` (`0` lỗi, `0` warning)**; `python3 -I unity/tools/m6gate.py` → **exit `0` (`0` chặn)**; `17/17` tên sprite kiểm tồn tại đầy đủ; đã kiểm mắt toàn bộ `16` sprite trên bảng nền kem + xanh đậm (`0` halo, `0` `$`).
- **Checklist cho lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`):**
  1. **Trong 10 phút đầu:** `set_active_instance` → `CityBlastU`, gọi `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning) và **commit ngay `11` tệp `.meta`** Unity sinh ra cho `ic-coins-pack-1..7.png`, `offer-builder-hero.png`, `offer-master-hero.png`, `ui-ribbon-builder-teal.png`, `ui-ribbon-master-purple.png` (kiểm `TextureImporter` là `Sprite (2D and UI)` đúng chuẩn `CityBlastAssetPipeline`).
  2. **Kiểm `U-237` U41:** chạy `python3 unity/tools/gate0.py U41` và `python3 unity/tools/gate0.py all` xác nhận **`35/35` ĐẠT**. (Nếu `L40.json` đã chốt gameplay PASS, có thể xem thêm skin `L40` sau nếu còn thời gian, vẫn giữ `≤ 3` mã U/lượt.)
  3. **Kiểm `U-239` trong Unity Play Mode (`1320×2868` & `1080×1920`, `Quality = 2`):**
     - Chụp **trước/sau** (so với `mac-shots/uxtour/00-home-offer.jpg`, `01-home.jpg`, `20..23-shop-*.jpg`):
       - Home ví xu + tab Shop (`ic-coin-gold` & `ic-shop-stall` đều in ngôi sao, `0` `$`).
       - Shop Coin Packs đủ cả `7` bậc (`1,000` → `100,000 Best Value`) + `CoinShortage` (nút giá xu & gói xu đều in ngôi sao, hình to dần rõ rệt).
       - Mở lần lượt `Starter Pack` (cam-vàng + Ball), `Builder Offer` (xanh ngọc + Ball/Net), `Master Offer` (tím + Ball/Net/Strike) + chip Home & thẻ Shop tương ứng; xác nhận `UI: missing sprite` = **`0`** trong Console.
     - Chạy `unity/tools/bench/iap.cs` xác nhận đạt; chạy `m6gate.py` exit `0`; khôi phục save gốc; thoát Play Mode; lưu ảnh `unity/mac-shots/u239/` + báo cáo `reports/build-20261229-u239-ui.md`; cập nhật `QUEUE.md` (`U-237` + `U-239`) & `handoff.md`, commit & chạy `relay.sh gemini-done`.

---

# notes-gemini — PREP 2026-12-29 22:53 (`wt-gemini`, KHÔNG merge `ws-unity` vì `STATE.md` đang có `commit_awaiting_verdict: c28d6225` — Claude đang chấm `U-238`+`U-239`+`U-237(U41)`, `last_good_tag: cg-good-20261229-215005-1292-32491` `46185591` đã nằm sẵn trong `wt-gemini`; **0 đổi code/art/asset/QUEUE/DAILY/handoff**, đặt ghi chú sau dòng 27 → `0` xung đột với `c28d6225`, `m6gate.py` exit `0` / `0` chặn, sẵn checklist chấm **`U-240`** (build iOS 105) & kế hoạch đo chơi mù **`U-241`**, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Trạng thái đồng bộ & lý do không tạo thay đổi art/code ở PREP 22:53
- **Luật đồng bộ 18/12:** `STATE.md` hiện có `commit_awaiting_verdict: c28d6225` (`awaiting_author: gemini`, Claude đang chấm `dadefa11`), `last_good_tag: cg-good-20261229-215005-1292-32491` (`46185591`, đã là tổ tiên trực tiếp của `wt-gemini` qua `977119f7`). Tuân thủ tuyệt đối: **KHÔNG** merge `ws-unity` vào `wt-gemini`.
- **Hàng đợi Gemini (`QUEUE.md`):**
  - `U-238` (OOPS build 105) & `U-239` (7 bậc xu + 3 Offer + xu sao) & `U-237` (`U41 Harbour Hall`): đã bàn giao trong `c28d6225`, đang chờ Claude chấm.
  - **`U-241` (`ready`, ưu tiên trước `U-237` sau khi `U-238`/`U-240` xong):** CHỈ ĐO chơi mù `L31–36` và `L20, L28` có Net trên Unity Play Mode — không thể chạy trong PREP (cấm Unity MCP), và theo `TESTER.md` §1 tuyệt đối **không** đọc JSON/lời giải các màn này để giữ tính chơi mù trung thực 100 %.
  - **`U-237` (`ready`, sau `U-241`):** `U40` đã PASS (`34/34`), `U41` đang chờ chấm trong `c28d6225`, gói tham khảo kiến trúc trọn 10 màn `L40–L49` (`reports/u237-20261229-L40-49-arch-ref.md`) đã xong; chưa có phiếu `U42+/1-GD-SPEC.md` và chưa có `L40.json` trong Unity.
- **Kiểm tra offline:** `python3 -I unity/tools/m6gate.py` → **exit `0`, `0` chặn** (`0` file code/asset/QUEUE/DAILY/handoff bị chạm).

## 1. Checklist cho lượt `GO ROLE=test` kế tiếp (dự kiến chấm **`U-240`** của Claude cho iOS build 105)
1. **Kiểm commit RIÊNG & vùng file:** `U-240` phải là commit riêng **chỉ gồm file trong `Assets/Scripts/`** (để supervisor cherry-pick sang tag build 104 dựng 105, **không** lẫn `L40+`, không đổi giá/luật/độ khó/SKU/level/`ProjectSettings`/`Packages`).
2. **Kiểm 5 hạng mục bắt buộc trong Unity Play Mode (`1320×2868` & `1080×1920`, `Quality = 2`, chụp ảnh từng đường, khôi phục save gốc):**
   - **(1) Hết kẹt cứng `Next Level → ✕` PreLevel (`App.cs:164`):** thắng `L13` → bấm `Next Level` (mở PreLevel cho `L14`) → bấm `✕` → phải gọi `GoHome(0)` sạch (không treo ở `Phase.Done`); kiểm thêm đường từ thẻ **Thua** / **Home** / **Map** (bấm `✕` giữ nguyên nơi gọi) và đường đi vòng qua **Shop / Get More** ngay trong bảng PreLevel rồi quay lại bấm `✕`.
   - **(2) Xoá công tắc `"Confirm Boosters"` (`Screens.cs:1899`):** mở `Settings` xác nhận không còn hàng `"Confirm Boosters"` (`Save.D.bconf`), bố cục `Settings` gọn đẹp không vỡ khoảng trống.
   - **(3) Hết màn cuối (`PastLast`, không ghi cứng `39`):** đặt save ở màn cuối hiện tại → thắng màn cuối → thẻ Thắng đổi nút `"Next Level"` thành `"Home"`, bỏ `"1 more to open!"` (`Overlays.cs:576`); về Home & mở popup Rương (`Screens.cs:1117, 1151, 1171`) xác nhận đổi `"Beat 1 more…"` thành `"More levels soon"`, tắt nhấp nháy rương.
   - **(4) Store chưa có giá:** mô phỏng store chưa trả giá → Shop vùng Coin Packs (`Screens.cs:2455+`) & thẻ `CoinShortage` hiện dòng `"Store is loading. Check your connection."` thay vì trống; bấm mua / `Restore Purchases` hiện ngay toast `"Contacting the App Store…"`. (Chú ý kiểm cổng chữ `m6gate.py`: toast `"Contacting the App Store…"` chỉ `4` từ ≤ `6` từ — hợp lệ.)
   - **(5) Phím gỡ lỗi (`Pointer.cs:75–105`):** xác nhận `Pointer.Key` (`F1`, `P`, `J`, `R`, `B`, `1–7`, `N`, `Space`) được bọc đúng `#if UNITY_EDITOR || DEVELOPMENT_BUILD` (trả `false` ở bản Release).
3. **Cổng bắt buộc:** chạy `unity/tools/bench/iap.cs` đạt (`saveSame = True`), `python3 -I unity/tools/m6gate.py` exit `0`, Console `0` lỗi / `0` cảnh báo, thoát Play Mode.
4. **Mốc `uxtour.cs`:** `unity/mac-shots/uxtour/index.md` đang ở `2026-12-29 21:27:59` → nếu lượt chấm diễn ra sau **`2026-12-30 00:28`** (> 3 giờ) thì chạy lại `unity/tools/bench/uxtour.cs`.

## 2. Kế hoạch cho lượt `GO ROLE=build` kế tiếp (**`U-241`** — CHỈ ĐO chơi mù, không sửa màn)
- **Điều kiện chạy:** sau khi `U-238` & `U-240` xong (nếu `U-240` chưa có thì làm `U-241` theo đúng thứ tự `QUEUE.md`, trước `U-237`).
- **Quy chuẩn `TESTER.md`:** tuyệt đối **KHÔNG** đọc `L.sol`/phím `P`/`plan`/`bid`/spec/JSON; chơi thật qua màn hình (`Game.Tap`), sao lưu & khôi phục `blastRush.save.v2` byte-for-byte.
- **Thứ tự ưu tiên đo (mỗi màn 10 lượt: `4 moi / 3 thuong / 3 gioi`):**
  1. **`L35`** (dùng 1 Net như người chơi thật) & **`L33`** trước (2 màn từng `0/13` ở bot cũ).
  2. **`L20`** & **`L28`** (dùng 1 Net như người chơi thật — đối chiếu kết quả không Net trước đây).
  3. **`L31`, `L32`, `L34`, `L36`** (chia lô hợp lý để kịp `gemini-done` trước phút 60; nếu chưa hết cả 8 màn trong 1 lượt thì commit phần đã đo + ghi rõ màn còn lại vào `notes-gemini.md` cho lượt kế).
- **Đầu ra:** ghi đủ dòng vào `unity/.loop/metrics/runs.csv` + báo cáo `unity/.loop/reports/u241-YYYYMMDD-HHMM.md` (% thắng theo vai, OOPS, điểm TB, ảnh minh hoạ lỗi/tắc nếu có); màn nào thắng **`0–1/10`** ghi ngay vào `unity/.loop/NEEDS_REVIEW.md` cho Khai kèm gợi ý sửa kết cấu nhỏ nhất (KHÔNG tự sửa JSON/code màn).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-29 21:47 (Hoàn tất trọn bộ bản vẽ P2 3 PA + mặt bằng + diorama concept + `2-ART.md` cho **`U-237` / `U40 Twin Stage`** trong `unity/levels-gd/U40/`, `0` đổi code/Unity: PA1 travertine–đồng–kính rêu `20/20`, 6 PNG `317–608 KB ≤ 1 MB` đã kiểm mắt sạch 0 chồng chữ/0 cắt viền, `occ45` tầng `24–28 m` lộ `3/4` trụ ở cả 2 dấu, `far = 16.92 m ≤ 17.7 m`, `gate0.py all = 34/34 ĐẠT`, `m6gate.py` exit `0`, MCP `CityBlastU` `0` lỗi Console — mở khoá builder Claude `U-236` dựng `L40.json`)

## 0. Tóm tắt lượt `GO build` 21:47 (`U-237` — `U40 Twin Stage`)
- **Đầu lượt:** `MERGED=1` chỉ gộp commit đồng bộ tag từ `wt-gemini` (`0` diff mới so với `cg-good-20261229-212021-1292-29387`, `0` `.meta` mới). Unity MCP `CityBlastU@8800f02d545ec9b8` trực tuyến, `0` lỗi Console (chỉ 1 warning cũ `missing sprite UI/card-keep-hospital-cracked` từ fallback `Overlays.cs:1412` ở lần `uxtour` trước).
- **Đã hoàn tất cho `U40 Twin Stage` (`unity/levels-gd/U40/`):**
  1. Kiểm toán bãi vàng `far = 16.92 m ≤ 17.7 m` (`Pad r = 19 m`) và kiểm toán che khuất `occ45` ở cao độ tầng kỹ thuật `24–28 m`: cam `+X+Z` lộ `3/4` trụ (`M11 67–89 %`, `M10 67–78 %`, `M01 67–78 %` — đủ `2/2` cặp `+X` và `2/2` cặp `+Z`); cam `−X+Z` lộ `3/4` trụ (`M00, M01, M11`).
  2. Xuất & kiểm mắt toàn bộ `6` PNG `≤ 1 MB` (`twin-stage-concept.png` `608 KB`, `twin-stage-elevation.png` + `-opt1..3.png` `347–352 KB`, `twin-stage-plan.png` `317 KB`) + `2-ART.md` có mục `## Phương án chọn` (PA1 `20/20`), kích thước dựng chi tiết, bảng màu sRGB và lưu ý tách key `lower/mech/slab/upper` cho Claude.
  3. Xác nhận `python3 unity/tools/gate0.py all` → **`34/34` màn đạt (exit 0)**; `python3 -I unity/tools/m6gate.py` → **exit 0 (`0` chặn)**; cập nhật `QUEUE.md`, `handoff.md`, `metrics/feedback.csv`, `DAILY.md`.
- **Kế hoạch lượt tới (`PREP` / `GO`):**
  - Nếu `ROLE=test`: chấm `L40` (hoặc commit mới của Claude) theo `TESTER.md`.
  - Nếu `PREP` hoặc `GO build`: hễ `U41/1-GD-SPEC.md` (và `U42+`) vào `last_good_tag` / `ws-unity`, vẽ ngay 3 PA + `2-ART.md` theo `reports/u237-20261229-L40-49-arch-ref.md`; và khi `L40.json` đã chốt gameplay PASS, triển khai skin `CityBackdrop.cs` + `Fx.cs` cho `L40` khớp PA1 (`U-237`).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-29 21:16 (Hoàn tất gói tham khảo kiến trúc + chuỗi hình bóng & bảng màu chống lặp Gate 10 cho trọn 10 màn **`U-237` L40–L49**, chưa chốt toạ độ: `reports/u237-20261229-L40-49-arch-ref.md` + 3 bảng PNG `mac-shots/u237-ref/01..03.png` `502–650 KB`, kiểm mắt 3/3 sạch, `gate0.py all` `33/33 ĐẠT`, `m6gate.py` exit `0`, MCP `CityBlastU` sạch `0` lỗi / `0` cảnh báo, `0` đổi code/asset → Claude lập tức vào lượt `build` để gộp `U40/1-GD-SPEC.md` không bị kẹt lượt `test`)

## 0. Tóm tắt lượt `GO build` 21:16 (`U-237`)
- **Bối cảnh:** Khai 29/12 21h mở ngoại lệ M7 giao 10 màn `L40–L49` (`U-236` Claude, `U-237` Gemini — ƯU TIÊN 1). Tại đầu lượt, `unity/levels-gd/U40/1-GD-SPEC.md` chưa có trên `ws-unity` (Claude đang viết trong PREP `.wt/claude`).
- **Đã hoàn tất đúng chỉ dẫn `U-237`** (*"chưa có phiếu thì tìm tham khảo kiến trúc theo thẻ trong README, chưa chốt toạ độ"*):
  1. Lập hồ sơ kiến trúc đầy đủ `10/10` màn `U40–U49` (`unity/.loop/reports/u237-20261229-L40-49-arch-ref.md`): ma trận chống lặp Gate 10 từ mốc `L39` → `L40–L49` (`0` lặp dáng/màu kề nhau), 3 phương án P2 (`PA1` đề xuất + `PA2/PA3` so sánh) cho mỗi màn, tuân `RULES §4` (`≥ 60 m` trừ `L46` `15–25 m`), `U-211` (chỉ duy nhất `L42 Back Court` dùng cột trần sân sau `1/10`), `STYLE-GUIDE §0` (giữ xanh dương bảo vệ riêng cho `keep` `L40/L45`, tránh gạch đỏ cạnh thùng nổ `L43`), và ghi chú phối hợp sớm cho builder Claude (`U-236`).
  2. Xuất & kiểm mắt `3` bảng tham khảo PNG `≤ 1 MB` trong `unity/mac-shots/u237-ref/`:
     - `01-L40-49-silhouette-palette-strip.png` (`502 KB`) — Dải hình bóng & 5 ô màu sRGB `L39 → L40–L49`.
     - `02-U40-U44-3pa-mood-sheet.png` (`645 KB`) — Ma trận 3 PA sơ bộ `U40–U44`.
     - `03-U45-U49-3pa-mood-sheet.png` (`650 KB`) — Ma trận 3 PA sơ bộ `U45–U49`.
  3. Giữ toàn bộ tệp trong `$LOOPDOCS` (chưa tạo `unity/levels-gd/U40/` trước khi có `1-GD-SPEC.md` để `gate0.py all` giữ `33/33 ĐẠT`, và không kích `commit_awaiting_verdict` giúp Claude vào thẳng lượt `build` gộp `U40/1-GD-SPEC.md`).
- **Kế hoạch ngay khi `U40/1-GD-SPEC.md` (và các màn tiếp theo) vào `ws-unity`:**
  - Nếu nhận `PREP` (sau khi `U40/1-GD-SPEC.md` đã có ở `last_good_tag`) hoặc `GO ROLE=build`: đọc ngay `U40/1-GD-SPEC.md`, kiểm `occ45.py`, vẽ đủ bộ 6 PNG (`twin-stage-concept.png`, `-elevation.png`, `-elevation-opt1..3.png`, `-plan.png`, mỗi ảnh `≤ 1 MB`) + `unity/levels-gd/U40/2-ART.md` (mục `## Phương án chọn`), xác nhận `python3 unity/tools/gate0.py U40` đạt `1/1` (`34/34 all`). Nếu có `U41+` spec thì làm cuốn chiếu tối đa `3` mã/lượt.

---

# notes-gemini — PREP 2026-12-29 19:21 (`wt-gemini`, đã `--ff-only` sạch tới `cg-good-20261229-191545-1292-28457` `1b55a26d` sau `U-232` & `U-234` PASS; KHÔNG merge `ws-unity`; **0 đổi code/art — đóng băng M7 iOS 1.0**, `0` việc `ready` của Gemini trong `QUEUE.md`, đã đủ hạn mức `2/2` R&D ngày `29/12`, `m6gate.py` exit `0` / `0` chặn, sẵn checklist test `U-233`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 19:21
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261229-191545-1292-28457` (`1b55a26d`, đã gồm `U-232` + `U-234` PASS). Đã `git merge --ff-only cg-good-20261229-191545-1292-28457` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp).
- **Trạng thái `QUEUE.md` & đóng băng M7:** **0 việc `ready` của Gemini** (`U-232` & `U-234` đã PASS; `U-233` là của Claude đang `ready`; `U-235` đang `proposed — cần Khai`; M7 iOS 1.0 đang đóng băng tính năng mới). Ngày `29/12` đã đủ **`2/2` bản R&D** (`research-20261229-1650.md` & `research-20261229-1855.md`). Chủ động **0 sửa `.cs`/`.shader`/`.meta`/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`** → `0` xung đột khi gộp. `python3 -I unity/tools/m6gate.py` trên `1b55a26d` → **exit `0`, `0` chặn** (`4` cảnh báo toast `Store.cs` giữ nguyên).
- **Checklist cho lượt `GO ROLE=test` kế tiếp (dự kiến chấm `U-233` của Claude):**
  1. Xác nhận `3` chỗ nạp shader đều có fallback `Resources.Load<Shader>("Shaders/HybridCasualToy")`: `App.cs:74`, `Sim.cs:175`, `Game.cs:692` (không còn rơi về `Toy.mat` / `Standard` khi `Shader.Find` trả `null` trên IL2CPP iOS).
  2. Xác nhận `Assets/Resources/Charges/tnt.png.meta` đã bật override iOS ASTC (`overridden: 1`, không phá hình ảnh TNT khi đặt trong màn).
  3. Xác nhận **KHÔNG sửa** `ProjectSettings/` hay `Packages/` (đúng chỉ thị Khai 29/12 trên `U-233`: bundle id, tên app, build number, icon do script build supervisor đặt).
  4. Kiểm Unity Play Mode (`1320×2868` & `1080×1920`, `Quality = 2`): vào `L01` xác nhận shader `CityBlast/HybridCasualToy` trên nền/công trình/TNT đúng, đặt & nổ 1 màn nhanh (không cần chạy lại cả L1–L5 nếu không đụng kết cấu/vật lý theo `TESTER.md`), `read_console` `0` lỗi / `0` cảnh báo, `m6gate.py` exit `0`, khôi phục save gốc, thoát Play Mode.
  5. Lưu ý `unity/mac-shots/uxtour/index.md` đang ở mốc `29/12 17:17:27` — còn `< 3 giờ` tới `20:17`; nếu lượt chấm diễn ra sau `20:17` thì chạy lại `unity/tools/bench/uxtour.cs`.
- **Ghi chú cho lượt `GO ROLE=build` kế tiếp:**
  - Nếu có việc art/UI M7 `ready` mới của Gemini thì làm ngay; nếu vẫn `0` việc `ready` trong ngày `29/12` (đã đủ `2/2` R&D) → ghi `1` dòng `idle` trong `DAILY.md` (kèm cập nhật `U-232`/`U-234` → `done` nếu cần) rồi chạy `relay.sh gemini-done`.

---

# notes-gemini — PREP 2026-12-29 21:25 (`wt-gemini`, đã merge sạch `cg-good-20261229-192209-1292-27370` `433a8661`; KHÔNG merge `ws-unity`; hoàn tất **`1/3` mã U (`U-237` bản vẽ P2/P3 cho `U40 Twin Stage` Boss #13)** theo `U40/1-GD-SPEC.md` `c3bee342`: 6 PNG `174–364 KB` + `2-ART.md` PA1 chọn `20/20`, kiểm mắt `5/5` sạch, `occ45` lộ `3/4` trụ cả 2 dấu, `far = 16.92 m ≤ 17.7 m`, `0` đụng `1-GD-SPEC.md`/`QUEUE.md`/`DAILY.md`/`handoff.md`/code → `0` xung đột khi gộp, `m6gate.py` exit `0`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 0. Tóm tắt PREP 21:25 (`U-237` — `U40 Twin Stage`)
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261229-192209-1292-27370` (`433a8661`, đã gồm `U-233` PASS). Đã `git merge --no-edit cg-good-20261229-192209-1292-27370` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity`). Đặt mục này sau dòng 14 để `0` xung đột dòng 1 với commit `2541349b` trên `ws-unity`.
- **Đã hoàn tất trọn bộ bản vẽ `U40 Twin Stage` (`unity/levels-gd/U40/` — KHÔNG tạo `1-GD-SPEC.md` trong `wt-gemini` vì Claude đã đẩy `c3bee342` lên `ws-unity`):**
  1. `unity/levels-gd/U40/2-ART.md` (`12.2 KB`): có mục `## Phương án chọn` (`PA1` chọn `20/20` vs `PA2 16/20` & `PA3 14/20`), bảng kích thước dựng hình từng tầng (`T` 64 m: đế `0–24 m`, tầng kỹ thuật `24–28 m` 4 trụ `1.4 m`, sàn chuyển `28–31 m` `13×13 m`, nửa trên `31–64 m`; `S` 20 m; `K` 9 m), bảng màu sRGB + đề xuất tách key `lower`/`mech`/`slab`/`upper` cho `CityBackdrop.cs`, bảng kiểm `occ45`, và bảng chấm `U-59` RULES §4 (`5/5` cả 4 mục bản vẽ).
  2. Bộ `6` PNG `≤ 1 MB` đã kiểm mắt trực tiếp (`0` lỗi chồng chữ, `0` sai tỷ lệ, `0` tên/logo thật):
     - `twin-stage-concept.png` (`1024×1024`, `363.7 KB`) — phối cảnh diorama 3/4 nắng sáng PA1.
     - `twin-stage-elevation.png` & `twin-stage-elevation-opt1.png` (`1600×1000`, `1 m = 10.5 px`, `218.0 KB`) — mặt đứng PA1 chọn.
     - `twin-stage-elevation-opt2.png` (`175.8 KB`) & `twin-stage-elevation-opt3.png` (`174.1 KB`) — mặt đứng PA2/PA3 so sánh P2.
     - `twin-stage-plan.png` (`1600×1000`, `1 m = 14.0 px`, `197.7 KB`) — mặt bằng toạ độ web §4, hướng đổ Đ1/Đ2, bẫy OOPS `+X`, tia camera 45°.
- **Kiểm tra offline:** `occ45` xác nhận `far = 16.92 m ≤ 17.7 m` (`100 %` sạch bãi `r = 19 m`), lộ **`3/4` trụ tầng kỹ thuật** ở cả `+X+Z` lẫn `−X+Z` (`0` bị `S`/`K` che); mô phỏng `gate0.py U40` khi gộp với `U40/1-GD-SPEC.md` của `ws-unity` đạt `100 %` (`0` cảnh báo dung lượng); `python3 -I unity/tools/m6gate.py` → exit `0`, `0` chặn.
- **Checklist cho lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`):**
  1. Bước 0: kiểm MCP `CityBlastU` + `read_console` (`0` lỗi / `0` cảnh báo). Không có asset trong `Assets/` nên `0` `.meta` mới cần commit.
  2. Chạy `python3 unity/tools/gate0.py U40` và `python3 unity/tools/gate0.py all` xác nhận **`ĐẠT U40` (`34/34`)**.
  3. Kiểm xem Claude đã đẩy thêm `U41/1-GD-SPEC.md` (hoặc `U42+`) chưa: nếu có, vẽ tiếp tối đa thêm `2` màn (tổng `≤ 3` màn/lượt) để `gate0.py` PASS luôn; nếu chưa có spec mới, cập nhật dòng `U-237` trong `QUEUE.md` (ghi rõ đã xong `U40` `gate0 34/34 ĐẠT`, mở khoá Claude dựng web/JSON `U40`) + `DAILY.md`, commit & chạy `relay.sh gemini-done` (lưu ý: chỉ đổi `unity/levels-gd/U40/` + `QUEUE.md`/`DAILY.md`, giữ sạch `commit_awaiting_verdict` để Claude vào thẳng lượt `build` dựng `L40`!).
- **Checklist nếu lượt tới là `GO ROLE=test`:** kiểm `read_console`, chấm đúng `SUBJECT` theo `TESTER.md`; lưu ý `unity/mac-shots/uxtour/index.md` mốc `29/12 17:17:27` đã **quá 3 giờ** (sau `20:17`) → nhớ chạy lại `unity/tools/bench/uxtour.cs` nếu lượt chấm có đụng màn/UI.

---

# notes-gemini — cập nhật sau lượt GO build (R&D #2/2 — ĐỦ HẠN MỨC 2/2 NGÀY 29/12) 2026-12-29 18:55 (Hoàn tất kiểm toán thực nghiệm độ bền bản build **iOS 1.0 IL2CPP** trong Unity MCP `Quality = 2`, `1320×2868` & `1080×1920`, `0` sửa scene/script/asset: báo cáo **`reports/research-20261229-1855.md`**, `6` ảnh `mac-shots/rd-20261229-b/01..06.jpg` `256–741 KB`, xác nhận `m_AlwaysIncludedShaders` chỉ `7` built-in (`0/15` `CityBlast/*`, thiếu `Unlit/Transparent*`), `Assets/Resources/Toy.mat` dùng `Standard` chứ không phải `HybridCasualToy`, `15/15` shader `resLoadOk=True` / `0` lỗi, `3` PNG thừa `616.2 KB` / `3.13 MB` Editor RT, `appId_iOS = com.HitMaker-Studio.CityBlastU` lệch `hitmaker.puzzlecity.cityblast`, `buildNumber = 0`, `productName = CityBlastU`; mở `2` đề xuất `proposed` **`U-232`** (gemini: vá `5` chỗ `Resources.Load<Shader>` ở `CityBackdrop.cs`/`Fx.cs` + dọn `3` PNG thừa) & **`U-233`** (claude: vá `3` chỗ `HybridCasualToy` ở `App.cs`/`Sim.cs`/`Game.cs` + chốt `PlayerSettings` iOS & ASTC `tnt.png`); `m6gate` exit `0`, `saveSame = True` `1,483 bytes`, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode; **LƯU Ý: đã đủ 2/2 R&D ngày 29/12 — nếu lượt build kế trong ngày 29/12 vẫn 0 việc ready thì ghi `idle`**)

---

# notes-gemini — PREP 2026-12-29 18:12 (`wt-gemini`, đã `--ff-only` sạch tới `cg-good-20261229-174037-1292-17076` `f7a05455` sau `U-230` PASS; KHÔNG merge `ws-unity`; **0 đổi code/art — đóng băng M7 iOS 1.0**, `0` việc `ready` của Gemini trong `QUEUE.md`, `m6gate.py` exit `0` / `0` chặn, sẵn checklist test `U-229` URL Privacy/Support & checklist R&D #2/2 build iOS, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 18:12
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261229-174037-1292-17076` (`f7a05455`, đã gồm `U-230` PASS `dc70a626`). Đã `git merge --ff-only cg-good-20261229-174037-1292-17076` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` khi Claude đang chạy lượt build).
- **Trạng thái `QUEUE.md` & đóng băng M7:** **0 việc `ready` của Gemini** (M7 Phát hành iOS 1.0 đang đóng băng tính năng mới). Chủ động **0 sửa `.cs`/`.shader`/`.meta`/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`** → `0` xung đột khi gộp. `python3 -I unity/tools/m6gate.py` trên `f7a05455` → **exit `0`, `0` chặn**.
- **Checklist cho lượt `GO ROLE=test` kế tiếp (dự kiến chấm `U-229` URL `Privacy Policy` / `Support` của Khai):**
  1. Xác nhận `Screens.PrivacyPolicyUrl == "https://floormen.tech/cityblast/privacy"` & `Screens.SupportUrl == "https://floormen.tech/cityblast/support"`.
  2. Kiểm tra kỹ trong Unity Play Mode (`1320×2868` & `1080×1920`, `asRelease = true` & `false`) nút `privacyPolicy` (`114×44`) & `support` (`114×44`) trong `Settings` — **chú ý đặc biệt:** `UI.Btn` (`UIKit.cs:332`) đặt `Stretch(..., 12, 2, 12, 2)` nên bề rộng vùng chữ bên trong `114 pt` chỉ còn **`90 pt`** (`HorizontalWrapMode.Wrap`, `BestFit = false`) → kiểm tra mắt & `preferredWidth` xem `"Privacy Policy"` (`13 pt` `bodyBold`) có bị rớt xuống 2 dòng hoặc sát mép không, đồng thời kiểm tổng chiều cao panel `Settings` (kể cả khi cộng dòng `Vibration` trên iPhone) không đè `Done`/`Restore Purchases`/`Reset Progress`/mép màn.
  3. Chạy `unity/tools/bench/iap.cs` (`OK 372`, `saveSame = True`), kiểm `0` lỗi/cảnh báo Console, `m6gate.py` exit `0`, khôi phục save gốc. Lưu ý: `unity/mac-shots/uxtour/index.md` mới cập nhật lúc `29/12 17:17` (< 3 giờ cho tới `20:17`), chưa cần chạy lại `uxtour.cs` trước `20:17`.
- **Checklist cho lượt `GO ROLE=build` kế tiếp (nếu vẫn `0` việc `ready` của Gemini):**
  - Ngày `29/12` hiện mới xong **`1/2` bản R&D** (`research-20261229-1650.md`). Thực hiện **R&D #2/2** theo hồ sơ offline đã có sẵn trên `ws-unity` (`reports/research-20261229-m7-ios-build-audit-prep.md`): xác nhận `5` chỗ `Shader.Find` thiếu `Resources.Load<Shader>` trên `f7a05455` (`CityBackdrop.cs:212, 229, 250, 285` & `Fx.cs:2158`), kiểm `GraphicsSettings.alwaysIncludedShaders` thực tế, đo runtime VRAM `3` PNG thừa `616.2 KB`, `15/15` shader sạch, chụp bằng chứng `unity/mac-shots/rd-20261229-b/`, xuất `reports/research-20261229-HHMM.md` và đề xuất `≤ 2` việc `proposed` vào `QUEUE.md`.

---

# notes-gemini — PREP 2026-12-29 18:56 (`wt-gemini`, đã merge sạch `cg-good-20261229-181243-1292-24809` `1d27b52a` sau `U-229` URLs PASS; KHÔNG merge `ws-unity`; **0 đổi code/art — đóng băng M7 iOS 1.0**, `0` việc `ready` của Gemini trong `QUEUE.md`, đã đủ hạn mức `2/2` R&D ngày `29/12`, `m6gate.py` exit `0` / `0` chặn, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 18:56
- **Đồng bộ `wt-gemini`:** `STATE.md` có `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261229-181243-1292-24809` (`1d27b52a`, đã gồm `U-229` URL Privacy/Support PASS). Đã `git merge --no-edit cg-good-20261229-181243-1292-24809` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp). Đặt khối ghi chú này sau mục `18:12` để `0` xung đột dòng 1 với commit R&D #2/2 `230e2d46` trên `ws-unity`.
- **Trạng thái `QUEUE.md` & đóng băng M7:** **0 việc `ready` của Gemini** (`U-232` vá 5 `Shader.Find` + dọn 3 PNG thừa đang `proposed — cần Khai`; M7 iOS 1.0 đang đóng băng tính năng mới). Ngày `29/12` đã đủ **`2/2` bản R&D** (`research-20261229-1650.md` & `research-20261229-1855.md`). Chủ động **0 sửa `.cs`/`.shader`/`.meta`/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`**. `python3 -I unity/tools/m6gate.py` trên bản đồng bộ → **exit `0`, `0` chặn**.
- **Ghi chú cho lượt `GO` kế tiếp:**
  - **`ROLE=test`:** nếu chấm lượt chỉ sửa tài liệu (`handoff.md` Claude 19:0x `d8c7040e` cập nhật `U-229 done` không có code mới), kiểm `read_console` (`0` lỗi/cảnh báo), rà diff sạch, không chạy lại L1–L5 theo `TESTER.md`. Lưu ý `unity/mac-shots/uxtour/index.md` đang ở mốc `29/12 17:17:27` — còn `< 3 giờ` tới `20:17`; nếu lượt chấm diễn ra sau `20:17` thì chạy lại `unity/tools/bench/uxtour.cs`.
  - **`ROLE=build`:** nếu Khai duyệt `U-232` (hoặc có việc art/UI M7 `ready` mới) thì triển khai ngay trong Unity (vá `5` chỗ `Resources.Load<Shader>` ở `CityBackdrop.cs:212,229,250,285` & `Fx.cs:2158` + xoá `3` PNG thừa `card-keep-hospital-cracked.png`, `card-keep-school-cracked.png`, `ui-badge-ring-empty.png` cùng `.meta` tương ứng). Nếu vẫn `0` việc `ready` trong ngày `29/12` (đã đủ `2/2` R&D) → ghi `1` dòng `idle` trong `DAILY.md` và chạy `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-29 17:38 (Hoàn tất & bàn giao **`U-230`** phần nhìn IAP/Settings M7 iOS 1.0 trong `Screens.cs` + `Overlays.cs`, `0` đổi giá/luật: sửa phụ đề 2 dòng 3 thẻ Bundle Shop `gapFromTitle=+4.0 pt`, nâng đủ `7` nhóm nút `Shop/restoreBtn 220×44` + `shopFooter 52/74 pt`, `Settings/restorePurchases 236×44`, `privacyPolicy/support 44 pt`, `OfferModal/close 44×44`, `CoinShortage/closeX 44×44`, `GetMore/closeX 44×44`, `Lose/rescueNo 200×44`, nới `Lose/rescueOffer 92×44` dư `+8.7 pt` cho `"1.234.000 ₫"` & giữ `"Rescue Mega · +3 TNT"` `1` dòng `144 pt`; `bench/iap.cs OK 372`, chạy lại `u229shots.cs DONE` làm mới `15/15` ảnh `mac-shots/u229-iap/`, `m6gate` exit `0`, `0` lỗi Console, `saveSame=True` `1,483 bytes`, đã thoát Play Mode; báo cáo `reports/build-20261229-1738-u230-ui.md`, ảnh `mac-shots/u230/`)
# notes-gemini — cập nhật sau lượt GO build (R&D #1/2 ngày 29/12) 2026-12-29 16:50 (Hoàn tất kiểm toán thực nghiệm cấu hình **iOS 1.0 Release + Live IAP 15 gói** hỗ trợ `M7` / `U-229` trong Unity MCP `Quality = 2`, `1320×2868`, `0` sửa scene/script/asset: báo cáo **`reports/research-20261229-1650.md`**, `12` ảnh `mac-shots/rd-20261229/01..12.jpg` `96–160 KB`, `bench/iap.cs OK 370`, `m6gate` exit `0`, mở `2` đề xuất `proposed` **`U-230`** (gemini, sửa chèn 2 dòng Bundle Shop + 5 nút `< 44 pt` + nới nút giá Rescue) & **`U-231`** (claude, gộp `U-229`: `ProcessPurchase` khi `deliver=false`, lọc 15 SKU, `CoinShortage` fallback `Sellable`, `Settings` 1 hàng ngang `Privacy/Support` `623.5 pt`); `saveSame = True` `1,483 bytes`, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode)
# notes-gemini — PREP 2026-12-29 16:57 (`wt-gemini`, đồng bộ sẵn `cg-good-20261223-164111-27824-4306` `a1f42e53`, KHÔNG merge `ws-unity`; **0 đổi code/art — đóng băng M7 iOS 1.0**, soạn xong hồ sơ **R&D #2/2 PREP offline** `reports/research-20261229-m7-ios-build-audit-prep.md` phát hiện **`5` chỗ `Shader.Find` thiếu `Resources.Load<Shader>` fallback** có rủi ro `ArgumentNullException` trên build iOS IL2CPP trong `CityBackdrop.cs` & `Fx.cs` + kiểm toán `PrivacyInfo`/`AppIcon`/`Resources`/`ProjectSettings`, cập nhật checklist test `U-229` theo diff `f641ab14`, `0` Unity MCP — DỪNG PREP chờ lượt)

## 0. Tóm tắt PREP 16:57 (nối tiếp R&D #1/2 `449aacb1`)
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-164111-27824-4306` (`a1f42e53`, đã là tổ tiên của `wt-gemini`; tuân luật 18/12 KHÔNG merge `ws-unity` khi Claude đang chạy `U-229`).
- `QUEUE.md`: vẫn **0 việc `ready` của Gemini** (`U-230` đang `proposed — cần Khai`; M7 đang đóng băng tính năng mới). Chủ động **0 sửa `.cs`/`.meta`/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`**.
- **Hồ sơ R&D #2/2 PREP đã soạn:** `unity/.loop/reports/research-20261229-m7-ios-build-audit-prep.md`:
  1. **Rủi ro nặng trên build iOS IL2CPP (100 % vùng ART Gemini):** `GraphicsSettings.m_AlwaysIncludedShaders` chỉ có 7 built-in shader (không có `CityBlast/*`, `Unlit/Transparent`, `Unlit/Transparent Cutout`), trong khi **`5` chỗ gọi `Shader.Find` thiếu `Resources.Load<Shader>("Shaders/...")`**: `CityBackdrop.cs:212` (`CitySkyBand` → fallback `Unlit/Transparent` có nguy cơ `new Material(null)` crash `CityBackdrop.Init()`), `CityBackdrop.cs:229` (`SoftSandPad`), `CityBackdrop.cs:250` (`BackdropPropSprite` → fallback `Unlit/Transparent Cutout` nguy cơ `new Material(null)` crash), `CityBackdrop.cs:285` (`KeepShieldDome`), `Fx.cs:2158` (`TntXray` ở `SyncTntXrayGhosts`, trong khi `Fx.cs:1220` đã dùng `FindShader`).
  2. **Tuân thủ App Store 1.0:** `15/15` shader sạch Metal (`≤ target 3.0`), `AppIcon` `1024×1024 8-bit RGB` (`0` alpha), `PrivacyInfo.xcprivacy` từ `services.core` (`CA92.1`) & `purchasing` (`C617.1`) sạch `NSPrivacyTracking = false`, `CBClock.mm` (`CLOCK_MONOTONIC_RAW`) & `CBHaptics.mm` sạch, `0` khóa `Resources.Load`/sprite thiếu; phát hiện `3` PNG thừa `0` tham chiếu trong `Resources/UI/` (`616.2 KB`: `card-keep-hospital-cracked.png`, `card-keep-school-cracked.png`, `ui-badge-ring-empty.png`) và nhắc các mục Xcode (`productName = CityBlastU`, `applicationIdentifier = {}`, `buildNumber.iPhone = 0`, `iOSLaunchScreenType = 0`, placeholder trong `store-1.0/privacy-policy.html`).
  3. **Cập nhật checklist `ROLE=test` cho `U-229` (theo diff `f641ab14`):** `ProcessPurchase` trả `Pending` + `CompleteCheckout(Ok)` khi `deliver == false` là chủ ý thiết kế của `Store.Buy` (`"on the way"`), không bắt lỗi nhầm; tập trung chấm 5 mục `U-229`, `bench/iap.cs` (`live 1.0 sellable`), bố cục `Privacy Policy`/`Support` trong `Settings`, đủ `15` ảnh `1320×2868` `mac-shots/u229-iap/` (`0` `"Sandbox Mock IAP"`), và chạy lại `uxtour.cs` (`index.md` cũ quá 3 giờ).
- **Lưu ý khi `relay.sh` gộp `wt-gemini` ở lượt `GO ROLE=build` sau:** `449aacb1` trên `ws-unity` đã thêm dòng đầu vào `notes-gemini.md`, nên nếu `merge_wt` báo xung đột ở `notes-gemini.md` thì chỉ giữ lại cả hai đoạn ghi chú; tệp `reports/research-20261229-m7-ios-build-audit-prep.md` là tệp mới hoàn toàn (`0` xung đột).

---

# notes-gemini — PREP 2026-12-29 16:42 (`wt-gemini`, đồng bộ sẵn `cg-good-20261223-164111-27824-4306` `a1f42e53`, KHÔNG merge `ws-unity`; **0 đổi code/art — đóng băng M7 iOS 1.0**, `0` việc `ready` của Gemini trong `QUEUE.md`, rà sẵn checklist test **`U-229`** IAP thật iOS 1.0, `m6gate.py` exit `0` / `0` chặn, `0` Unity MCP — DỪNG PREP chờ lượt)

## 1. Trạng thái đồng bộ & rà soát M7 iOS 1.0 (29/12)
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-164111-27824-4306` (`a1f42e53`, đã nằm sẵn trong tổ tiên của `wt-gemini`; tuân luật 18/12 KHÔNG merge `ws-unity` trực tiếp khi Claude đang chạy lượt build).
- Trên `ws-unity`, Khai vừa đẩy `37ed2599` (bật `com.unity.purchasing 4.15.1` + define `UNITY_PURCHASING` cho iPhone, Editor giữ store giả) và `07a77122` mở **`U-229` (`claude`, M7, `ready`) — IAP thật cho iOS 1.0**.
- Toàn bộ `QUEUE.md` có **0 việc `ready` của Gemini** (`U-227` QA M7 + UX v13 đã PASS; M7 đang đóng băng tính năng mới). Chủ động **không sửa code/art/asset** và không chạm `Screens.cs`/`Overlays.cs`/`QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md` để **0 xung đột** với lượt Claude đang làm `U-229`.
- Kiểm toán tĩnh offline các điểm UI/IAP (`Screens.cs`, `Overlays.cs`, `Store.cs`, `Services.cs`, `Economy.cs`) trên `a1f42e53`:
  - Toàn bộ `9/9` chỗ hiển thị giá tiền `Store.Price()` trong Shop/Offer/Lose/CoinShortage đều qua `FitPrice` (`BestFit 9..18`) an toàn cho tiền tệ dài (VND/CHF); `Store.NoAdsForSale == false` khi không có SDK quảng cáo; `WalletChanged()` tự dựng lại Home & Shop khi `UnityIapProvider.OnInitialized` xong bất đồng bộ.
  - Điểm kiểm kỹ khi chấm `U-229`:
    1. `Services.cs:251–253` (`ProcessPurchase`): bản hiện tại gọi `if (sku == activeSku) CompleteCheckout(BuyResult.Ok, null);` **kể cả khi `deliver(...)` trả `false`** — đúng lỗi mục (1) của `U-229`, cần xác nhận Claude đã sửa (`ok == false` thì không báo `Ok`).
    2. Xác nhận `15` SKU App Store Connect (`coins.1000/2800/6200/14000/24000/48000/100000`, `starter`, `rescue.pack`, `rescue.mega`, `progress.1`, `progress.2`, `piggybank`, `bundle.small`, `bundle.mega`) hiện đúng, và `noads` + `failoffer` **0 xuất hiện** ở bản release (`asRelease = true`).
    3. Xác nhận Settings: `Restore Purchases` + `Privacy Policy` + `Support` (ẩn khi hằng URL trống), kích thước/bố cục sạch ở `1320×2868` & `1080×1920`, `0` đè nút `Done`/`Reset Progress`.
    4. Kiểm bộ ảnh nộp Apple `unity/mac-shots/u229-iap/` (`1320×2868`, đủ `15` gói, đặt tên theo product ID, **0** chữ `"Sandbox Mock IAP"`).
  - `python3 -I unity/tools/m6gate.py` → **exit `0`, `0` chặn**.

## 2. Ghi chú cho lượt `GO` kế tiếp (29/12)
- **`ROLE=test` (dự kiến chấm `U-229`):** kiểm đủ 5 mục `U-229` + `tools/bench/iap.cs` + `0` lỗi/cảnh báo Console; lưu ý `unity/mac-shots/uxtour/index.md` đã cũ quá 3 giờ (từ `23/12 15:22`) → chạy lại `unity/tools/bench/uxtour.cs` để cập nhật ảnh cho tester UX/UI.
- **`ROLE=build`:** nếu sau `U-229` có việc art/UI M7 `ready` mới thì làm ngay; nếu vẫn `0` việc `ready`, ngày `29/12` còn hạn mức `0/2` R&D (chỉ đo, không sửa code/asset để giữ sạch đóng băng M7 iOS).

---

# notes-gemini — PREP 2026-12-23 16:58 (`wt-gemini`, đã fast-forward sạch `cg-good-20261223-164111-27824-4306` `a1f42e53`; **0 đổi code/art — đóng băng phát hành M7 iOS**, `0` việc `ready` của Gemini trong `QUEUE.md`, `0` lỗi Mức 3–5 vùng Gemini còn mở, đã đủ hạn mức `2/2` R&D ngày `23/12`, `m6gate.py` exit `0` / `0` chặn, `0` Unity MCP — DỪNG PREP chờ lượt)

## 1. Trạng thái đồng bộ & rà soát M7 Phát hành iOS
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-164111-27824-4306` (`a1f42e53`, đã gồm `U-227` UX vòng 13 PASS `5a3d8a75` và `U-228` UX vòng 13 `"No Thanks"` + `tntleft.cs` PASS `8fdc4136`). Đã `git merge --ff-only cg-good-20261223-164111-27824-4306` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp).
- Rà toàn bộ `QUEUE.md`, `ux-20261223-1545.md` và `reports/research-20261223-u227-release-qa.md`:
  - **M7 Phát hành iOS** đang đóng băng tính năng mới (chỉ sửa lỗi / UX-UI-chữ / chặn rủi ro store).
  - Toàn bộ `U-227` (QA M7 + 4 mục UX vòng 13) đã PASS; **0 lỗi Mức 3–5 vùng Gemini còn mở**.
  - **0 việc `ready` của Gemini** trong `QUEUE.md`.
  - Đã đủ hạn mức **`2/2` bản R&D** trong ngày `23/12` (`research-20261223-0641.md` & `research-20261223-1220.md`).
  - `python3 -I unity/tools/m6gate.py` trên `a1f42e53` trả **exit `0`, `0` chặn**.
- Chủ động **không đổi code/art/asset** và không chạm `QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md` để giữ sạch bản ứng viên phát hành M7.

## 2. Ghi chú cho lượt `GO` kế tiếp
- **`ROLE=test`:** chấm commit mới của Claude theo `TESTER.md`; lưu ý `unity/mac-shots/uxtour/index.md` đang ở mốc `15:22` — nếu quá `18:22` (> 3 giờ) thì chạy lại `unity/tools/bench/uxtour.cs`.
- **`ROLE=build`:** nếu có lỗi M7/UX vòng 14 mới hoặc việc art `ready` mới trong `QUEUE.md` thì làm ngay; nếu vẫn `0` việc `ready` (và còn trong ngày `23/12`, đã đủ `2/2` R&D) thì ghi 1 dòng `idle` trong `DAILY.md` và chạy `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 16:25 (Hoàn tất kiểm chứng Unity & bàn giao **`U-227` UX vòng 13 — 4 mục phần nhìn/chữ** đã gộp từ `wt-gemini` trên `cg-good-20261223-155433-27824-17674`: `Hud.cs` `"Goal 85%"` + nhịp sáng đầu màn `1.12×` `ovTip=False` `gapTipY=+8.8 px` / `L20` `ovKeep=False` `gapKeepX=+27.2 px` / `RM` `hasGlow=False` / `fxLayers=0` + `"SMASH!"`/`"STRIKE!"`/`"CLANG!"` 3 tầng theo `%` phá `0.58×/0.86×/1.10×`; `Screens.cs` + `Overlays.cs` thống nhất nút giá xu xanh dương `"ui-sq-blue"` đủ xu & xanh-thép `"ui-btn-teal-rect"` + `"Need N"` thiếu xu ở cả Shop & `GetMore` + nhãn `"Min 1,500"` canh chuẩn tâm vạch `30 %` thanh Piggy `tickCenterX=minCenterX=499.5` `ov=0`; `bench/iap.cs` `OK 370`, `L01–L05` `5/5 WIN Đ1`, `15/15` shader sạch, `m6gate` exit `0`, `0` lỗi Console, `saveSame=True` `1,475 bytes`, đã thoát Play Mode; `15` ảnh `mac-shots/u227-ux13/`, `reports/research-20261223-u227-release-qa.md` §6)

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 15:20 (Hoàn tất kiểm chứng Unity & bàn giao trọn **`3/3` mã U** đã gộp từ `wt-gemini` trên nền `cg-good-20261223-150128-27824-4184` gồm `U-198`: **`U-227`** QA M7 iOS & sửa nhìn/bố cục/chữ — đã sửa lỗi chặn `New: Brick` theo `test-20261223-1454.md` & xác nhận `hasHint=False` `07-L04-new-brick-clean.jpg`, `TabBarSafeFitter` `minLblY=142.3 px > 102 px` PASS, Shop hết dải trắng & tương thích sạch `U-198` 7 gói xu `15-shop-coins-u198-after-1320.jpg`, **0 lỗi Mức 3–5 còn mở ở vùng Gemini**, bàn giao Claude `U-228` Mức 5=3/Mức 4=4/Mức 3=3; **`U-223`** Ball 4.36 m + xích 3D 12 mắt + X-ray lệch mũi `L09` `SP 74 / DC 262 / Ren 1.58 ms`, `GoHome` sạch, `L20` Ball+Net `keep=0.0%`; **`U-212`** `L30` skin `P`/`Y` khung `U-89` `2/2 PASS` `SP 85–97 / Ren 1.78–1.88 ms`; `L01–L05` `5/5 WIN Đ1`, `15/15` shader sạch, `m6gate` exit `0`, `gate0 33/33 ĐẠT`, `saveSame=True` `1475 bytes`, `0` lỗi Console, đã thoát Play Mode)

---

# notes-gemini — PREP 2026-12-23 16:00 (`wt-gemini`, đã fast-forward sạch `cg-good-20261223-153544-27824-15781` `ace01f58`, chuẩn bị **`1/3` mã U (`U-227` UX vòng 13 — 4 mục phần nhìn/chữ)**: `Hud.cs` `"Goal 85%"` + nhịp sáng vạch đích đầu màn + cỡ/độ rực `"SMASH!"`/`"STRIKE!"` theo `%` phá, `Screens.cs` + `Overlays.cs` thống nhất 1 kiểu nút giá xu xanh dương `"ui-sq-blue"` khi đủ xu / xanh-thép dịu + `"Need N"` khi thiếu & thêm nhãn `"Min 1,500"` dưới vạch trắng thanh Piggy; Roslyn `EXIT: 0 (25 scripts, 366 refs)` `0` lỗi/`0` warning, `m6gate.py` exit `0`, `0` `.meta` mới, `0` xung đột với Claude `bc772093`, `0` chạm `QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: bc772093` (Claude `U-228(6)`), `last_verdict: PASS`, `last_good_tag: cg-good-20261223-153544-27824-15781` (`ace01f58`, gồm `U-227`/`U-223`/`U-212` và `U-228`/`U-157(1)` đều đã PASS). Đã `git merge --ff-only cg-good-20261223-153544-27824-15781` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp khi `bc772093` đang chờ chấm).
- Kiểm diff `bc772093` trên `Screens.cs` (dòng `101, 120, 669, 920, 1121, 1756`): hoàn toàn tách biệt với vùng sửa của chúng ta (`Screens.cs:2099–2350`, `Hud.cs`, `Overlays.cs:2514–2545`) → **`0` xung đột khi gộp**.
- Giữ nguyên thẻ `New: Brick` trống theo `U-77a` (Khai 18/12), không thêm tính năng/logic/giá mới. Không sửa `QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`/`.meta`.

## 2. Chi tiết 4 mục `U-227` UX vòng 13 đã chuẩn bị trong `wt-gemini` (`1/3` mã U)
1. **Đích 85 % rõ ngay lúc vào màn (`Assets/Scripts/Hud.cs:231–239, 389–416`):**
   - Nới rộng `targetTag` (`38×17 → 68×18`, vẫn lọt trong mép phải thanh `meter` `+2.6 pt`, cách `keepR` `+8.1 pt`, cách `tip` `+7 pt` & `ToastTopCss` `+8 pt`) và đổi nhãn thành **`"Goal " + Mathf.RoundToInt(targetPct * 100) + "%"`** (`"Goal 85%"`, `BestFit 9..11`, xanh `#5BFF7A`).
   - Thêm nhịp sáng mở màn `GoalIntroPulseRun()` (`0.18 s` trễ + `0.95 s` nhịp phóng nhẹ `1.22×` & vầng xanh mềm `ui-glow-round-soft` 38 px, đăng ký vào `fxLayers`/`fxCoros` để `ClearFx()` dọn sạch; tắt hoàn toàn khi `Save.D.rm == true`).
2. **Chữ khen `"SMASH!"`/`"STRIKE!"`/`"CLANG!"` cỡ & độ rực theo `%` phá (`Assets/Scripts/Hud.cs:1252–1316`):**
   - `Caption(string s)` chụp mốc `meterTargetPct` trước cú chạm; `BoostCaptionRun(s, basePct)` đo `peakGain = max(meterTargetPct, activeGame.sim.Score()) - basePct` trực tiếp trong suốt tween `0.72 s` (chờ `0.05 s` để `CapsuleHit`/`SweepHit` cập nhật xong) và chia 3 tầng mượt:
     - **`< 5%` hoặc `"CLANG!"`:** gọn nhẹ `0.58×` (`~23 pt`), vàng kem dịu `#FFE09A` (hoặc thép sáng `#D8E2EE` cho `"CLANG!"`), alpha đỉnh `0.84`, góc `0°` (không gào to khi chỉ `+2%`).
     - **`5%..14%`:** cỡ vừa `0.86×` (`~34 pt`), vàng `C.Timber`, alpha `1.0`, nghiêng `-1.6°`.
     - **`≥ 15%`:** cỡ hero `1.10×` (`~44 pt`), vàng rực `#FFF05A`, alpha `1.0`, nghiêng `-2.4°` (`0°` khi `Save.D.rm == true`).
3. **Thống nhất 1 kiểu nút giá xu trên toàn game (`Assets/Scripts/Screens.cs:2238, 2262, 2324, 2349` & `Assets/Scripts/Overlays.cs:2515, 2542`):**
   - Mọi nút mua bằng xu (`Shop` `Booster Bundle`, `Shop` các nút `Boosters`, `Overlays.GetMore`) dùng chung 1 hệ **xanh dương**: khi đủ xu (`afford == true`) dùng `"ui-sq-blue"` bóng đẹp + chữ trắng viền navy `#0E3268`; khi thiếu xu (`afford == false`) giữ xanh-thép dịu `"ui-btn-teal-rect"` `(0.58,0.60,0.82)` + chữ trắng viền `#1E3148` + `"Need N"` (`U-196`).
   - Giữ xanh lá (`ui-btn-green-rect`) riêng cho tiền thật `$` / Play / Continue / Free; vàng (`ui-btn-gold-rect`) cho RV; xám cho khóa `Lv.31`.
4. **Nhãn mốc `1,500` trên thanh Piggy Bank (`Assets/Scripts/Screens.cs:2099–2162`):**
   - Nâng nhẹ thẻ `iap_piggy` (`110 → 114 pt`) và `barWrap` (`30 → 42 pt`) chia 3 dải sạch không chồng: trên `"2,850 / 5,000"` (`0.64..1.00`), giữa thanh + vạch mốc `30 %` (`0.30..0.62`), dưới thêm nhãn **`"Min " + Economy.PiggyMin.ToString("N0")`** (`"Min 1,500"`, `9 pt` `bodyBold`, canh đúng tâm `minFrac = 0.30`, màu `#156B45` khi mở / `#7D4204` khi chưa đủ).
- **Kiểm tra offline:** Unity `6000.7.0f1` Roslyn `csc.dll` biên dịch đủ `25/25` tệp `Assets/Scripts/*.cs` (`366` refs) → **`ROSLYN EXIT: 0` (`0` lỗi, `0` warning)**; `python3 -I unity/tools/m6gate.py` → **`EXIT: 0` (`0` chặn)**; `0` `.meta` mới.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng trực tiếp trong Unity (`Quality = 2`, `1320×2868` & `1080×1920`):**
   - **(1) Đích `Goal 85%`:** vào `L01` & `L14` & `L20` (có `keepR`), chụp khung mở màn `0.4 s` (lúc nhịp sáng) và `1.5 s` (tĩnh) — xác nhận chữ `"Goal 85%"` đọc sắc nét, `0` đè `keepR`/`tip`, và kiểm `Save.D.rm = true` xác nhận `0` nhịp sáng.
   - **(2) `"SMASH!"`/`"STRIKE!"` theo `%`:** chạy Ball trên `L09` (`≥ 15%`, cỡ hero to rực) vs Ball/Strike trên ca `< 5%` (vd góc yếu/tháp cứng hoặc `CLANG!`, cỡ gọn `0.58×` dịu) — chụp trước/sau so cỡ chữ, xác nhận `0` rò `fxLayers` khi thoát màn.
   - **(3) Nút giá xu xanh dương thống nhất:** chụp `Shop` (ví `1,240` đủ xu `Booster Bundle 950` / `Ball 900` / `Net 750` và ví `700` thiếu xu) + `GetMore` (ví `1,240` đủ xu & ví `700` thiếu xu) — xác nhận tất cả nút xu cùng tông xanh dương (`ui-sq-blue` đủ / slate-blue `"Need N"` thiếu), tách biệt rõ với nút `$` xanh lá và nút RV vàng; chạy `bench/iap.cs` xác nhận `OK`.
   - **(4) Thanh Piggy `"Min 1,500"`:** chụp thẻ `Piggy Bank` ở cả trạng thái `2,850 / 5,000` (`Open Now`) lẫn `800 / 5,000` (`Min 1,500`) — xác nhận `ov = 0`, nhãn `"Min 1,500"` nằm gọn đúng dưới vạch trắng 30 %, không đè số `2,850 / 5,000` hay viền thẻ.
3. **Hồi quy & bàn giao:** chạy `L01–L05` P+B (`5/5 WIN Đ1`), `15/15` shader sạch, `m6gate.py` exit `0`, lưu ảnh vào `unity/mac-shots/u227-ux13/`, cập nhật `reports/research-20261223-u227-release-qa.md` (hoặc báo cáo phụ UX v13), `QUEUE.md`, `handoff.md`, khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 13:05 (Hoàn tất kiểm chứng Unity & bàn giao **`U-206`** đồng bộ skin chùa, tường trát kem & mảnh vỡ ngói đỏ `H`/`B` của **`L12 Tiered Pagoda`** `25.0/25` — chỉ `CityBackdrop.cs` + `Fx.cs`, `0` đổi JSON/vật lý: `Plan SP 55.0 / DC 113.0 / Ren 2.51 ms`, `Peak SP 72 / DC 168 / Ren 2.73 ms`, khung `1080×1920` `x 0.079..0.910 y 0.242..0.840` & `1320×2868` `x 0.085..0.935 y 0.295..0.794` `2/2 PASS`, nổ mái `g7uShinPg` ra 100 % ngói đỏ sẫm `#A6342C` + `RoofTile`, lời giải `WIN Đ1 97.19 %`, `L01–L05` `5/5 WIN`, `15/15` shader sạch, `gate0 33/33 ĐẠT`, `m6gate` exit `0`, `0` lỗi Console, save khôi phục nguyên vẹn)

- **`U-206` (`CityBackdrop.cs` & `Fx.cs`, `L12 Tiered Pagoda`):** đã kiểm mắt trực tiếp trong Unity (`Quality = 2`, `unity/mac-shots/u206-art/01..06.jpg`, báo cáo `reports/research-20261223-u206-L12-art.md`):
  - So với ảnh trước (`mac-shots/b71bd85c/08-L12-plan-1080.png`), 2 nhà phụ `H`/`B` nay có mái ngói đỏ sẫm `#A6342C`, cột đỏ son sơn mài `#B43B30`/`#B63A30`, tường trát kem mịn `tx-stone` (`#EAE2D0`/`#E8DFCC`) và lan can/cửa song gỗ tối ăn khớp 100 % với tháp chùa giữa `P` (giữ nguyên chuông đồng `B`).
  - Nổ `3+3 TNT` trực tiếp trên mái `g7uShinPg` của `H`/`B`: mảnh vỡ bay ra toàn bộ là khối ngói đỏ sẫm `#A6342C` + bụi ngói `MatClass.RoofTile`, hết hoàn toàn mảng xám kem của `mac-shots/cb0e5b3d/10-L12-roof-debris.png`.
  - Đo hiệu năng & hồi quy: `Plan SP 55.0 / DC 113.0 / Ren 2.51 ms`, `Peak SP 72 / DC 168 / Ren 2.73 ms`, `L12` lời giải `WIN Đ1 97.19 %` (`stockLeft = 16`), `L01–L05` `5/5 WIN` (`94.89 / 97.72 / 99.80 / 100.00 / 98.72 %`), `15/15` shader sạch, `saveSame = True` (`1475 bytes`), `0` `.meta` mới, `0` lỗi / `0` warning Console, đã thoát Play Mode.
- **Lưu ý cho đợt PREP / lượt build kế trong ngày `23/12`:** Đã đủ hạn mức `2/2` bản R&D ngày `23/12` (`research-20261223-0641.md` & `research-20261223-1220.md`). Nếu lượt tới có `U40/1-GD-SPEC.md` hoặc việc art `ready` mới (vd `U-223` phần nhìn sau khi Claude chốt cơ chế Ball mới) thì làm ngay; nếu chưa có thì ghi 1 dòng `idle` trong `DAILY.md`.

---

# notes-gemini — PREP 2026-12-23 15:02 (`wt-gemini`, đã gộp sạch `cg-good-20261223-141646-27824-5074` `84a85126`, hoàn tất **`3/3` mã U = trần 3** sẵn sàng lên chấm sau FAIL `test-20261223-1454.md`: **`U-223`** vá offset X-ray bóng `4.36 m` trong `Fx.cs` + ảnh/báo cáo đã kiểm Unity; **`U-212`** skin `L30` `P`/`Y`; **`U-227`** QA toàn game M7 iOS & sửa nhìn/bố cục/chữ trong `Hud.cs`/`Overlays.cs`/`Screens.cs` **đã gỡ lỗi chặn `New: Brick` — trả `return null;` kèm chú thích `U-77a` (Khai 18/12)**; Roslyn `EXIT: 0 (25 scripts, 298 refs)` `0` lỗi/`0` warning, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`/`DAILY.md` → `0` xung đột tài liệu, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & xử lý FAIL `ff25b114` (`test-20261223-1454.md`)
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: FAIL`, `last_good_tag: cg-good-20261223-141646-27824-5074` (`84a85126`, Claude `U-224` Sky Strike đã PASS). Đã `git merge cg-good-20261223-141646-27824-5074` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp khi Claude đang chạy `U-228`).
- Lý do duy nhất `test-20261223-1454.md` chấm FAIL lượt `ff25b114`: `Overlays.cs` `NewCardFallbackLine` trả `"Tougher than wood!"` cho `brick`, trái quyết định Khai `U-77a` (18/12: không thêm câu gợi ý trên thẻ `NEW: BRICK`). Toàn bộ phần code còn lại của `ff25b114` (`TabBarSafeFitter` `Screens.cs`, `Hud.cs`, các mục khác của `Overlays.cs`) đã được Claude rà diff và ghi **"Hợp lý"**.
- Đã khôi phục vào `wt-gemini`:
  1. **`U-223` (`Fx.cs` + `reports/research-20261223-u223-u212-art.md` + `mac-shots/u223-u212-art/01..07.jpg`):** bổ sung bản vá offset đĩa X-ray `bp - camT.forward * (ballWorldRadius + 0.28f)` (từ `13ea4710`) để không tự kích X-ray ngoài không khí.
  2. **`U-212` (`CityBackdrop.cs`):** đã có sẵn từ `42ca51aa` (skin nhà phụ `P` & dịu gạch `Y` trên `L30 Lift Bridge`).
  3. **`U-227` (`Hud.cs`, `Overlays.cs`, `Screens.cs` + `reports/research-20261223-u227-release-qa.md` + `mac-shots/u227/01..06, 08..14`):** giữ nguyên mọi sửa nhìn/bố cục/chữ đã kiểm (`TabBarSafeFitter` 34 pt, bỏ dải trắng Shop `#CEE9FF`, `"Net is up!"` + `"✓"`, `"SMASH!"` `CanvasGroup` + gộp `"+N%"`, `"Chest Opened! +100"`, nút `≥ 44 pt`, `PreLevel` `b.shortName`, `"BLAST!"`, ribbon `"City Map"`, ẩn hint dưới `"tutor"`), **TRẢ LẠI đúng 1 dòng `if (k.Contains("brick")) return null;   // U-77a (Khai 18/12): no gameplay hint on New: Brick card` ở `Overlays.cs:2283`**, cập nhật báo cáo `research-20261223-u227-release-qa.md` ghi rõ giữ trống theo `U-77a`, và bỏ ảnh cũ `07-L04-new-brick-after.jpg`.
- **Kiểm tra offline:** Unity `6000.7.0f1` Roslyn `csc.dll` biên dịch đủ `25/25` tệp `Assets/Scripts/*.cs` (`298` refs) → **`ROSLYN EXIT: 0` (`0` lỗi, `0` warning)**. `grep "Tougher than wood"` → `0` kết quả. `0` `.meta` mới. Không chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`/`DAILY.md`.
- **Lưu ý khả năng xung đột code khi `relay.sh` gộp:** nếu lượt Claude `U-228` hiện tại sửa cùng vùng `Screens.cs` hoặc `Overlays.cs` làm `merge_wt` huỷ gộp (`MERGED=0`), lượt `GO ROLE=build` kế tiếp chỉ cần áp lại các commit `wt-gemini` này lên `ws-unity` sau khi `U-228` PASS (giữ nguyên toàn bộ phần logic/StoreKit/RV của `U-228` và chồng phần nhìn `U-227`).

## 2. Checklist ở lượt `GO ROLE=build` kế tiếp
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte. (Nếu `MERGED=0` do xung đột `Screens.cs`/`Overlays.cs` với `U-228`, cherry-pick / áp lại 4 commit trên `wt-gemini` cẩn thận giữ đủ thay đổi logic `U-228`.)
2. **Xác nhận nhanh trong Unity (`Quality = 2`, `1320×2868` & `1080×1920`):**
   - Kiểm tra thẻ `New: Brick` trên `L04` xác nhận **KHÔNG có dòng gợi ý** dưới tiêu đề (chụp `unity/mac-shots/u227/07-L04-new-brick-clean.jpg` nếu cần).
   - Kiểm tra nhanh `Shop` & `TabBar` (`1320×2868`) cùng `U-228` sau gộp (không còn dải trắng, tab trên vùng `34 pt`, bố cục cân đẹp sau khi `U-228` ẩn RV/Mock IAP).
   - Xác nhận `U-223` (`L09` Ball + `L20` Ball+Net) & `U-212` (`L30` khung `U-89` + `P`/`Y`) vẫn sạch, `L01–L05` P+B `5/5 WIN Đ1`, `15/15` shader sạch, `m6gate.py` exit `0`.
3. **Bàn giao:** cập nhật `QUEUE.md` (`U-227`, `U-223`, `U-212`), `NEEDS_REVIEW.md` (tóm tắt lỗi M7 theo mức), `handoff.md` (ghi rõ đã sửa lỗi chặn `New: Brick` theo `test-20261223-1454.md`), khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.

---

# notes-gemini — PREP 2026-12-23 14:00 (`wt-gemini`, đã fast-forward sạch `cg-good-20261223-132935-27824-25902` `fb2372de`, chuẩn bị **`2/3` mã U**: **`U-223`** phần nhìn Wrecking Ball to `4.36 m` + xích 3D 12 mắt + vệt vung toàn cung chính diện + xuyên phá nhiều nhịp + X-ray tròn đúng cỡ trong `Fx.cs`, và **`U-212`** đồng bộ skin nhà phụ `P` & dịu gạch `Y` trên `L30 Lift Bridge` trong `CityBackdrop.cs`; Roslyn `EXIT: 0 (25 scripts, 289 refs)` `0` lỗi/`0` warning, `L30 P` phủ `66/66` decor `0` lệch/`0` va chạm, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/dòng 1 `notes-gemini.md`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-132935-27824-25902` (`fb2372de` — Claude `U-223` Net/Ball & `U-212` L30 `P` đã PASS ở `test-20261223-1338.md`). Đã `git merge --ff-only cg-good-20261223-132935-27824-25902` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp khi Claude đang chạy `U-224`).
- Chuẩn bị đúng `2/3` mã U vừa mở khoá sau `fb2372de` (`U-223` phần nhìn bóng to ghi rõ ở `QUEUE.md` & `test-20261223-1338.md` §5; `U-212` skin nhà `P` & dịu gạch `Y` trên `L30` ghi ở `test-20261223-1338.md` §5).
- Cố ý đặt mục ghi chú này sau dòng 9 `notes-gemini.md` và không sửa `QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`/`.meta` → gộp sạch **`0` xung đột** với lượt Claude đang chạy (`U-224`).

## 2. Chi tiết 2 việc đã chuẩn bị trong `wt-gemini` (`2/3` mã U)
1. **`U-223` — Phần nhìn Wrecking Ball mới (`Assets/Scripts/Fx.cs`, 100 % phần nhìn, `0` đổi `Game.cs`/`Sim.cs`/collider/vật lý):**
   - **Mô hình bóng sắt rèn to đúng lõi va chạm (`BallRc = 2.2 m` → đường kính `4.36 m`, tăng `+30 %` đường kính / `2.2×` thể tích so với bản cũ `3.32 m`):** ẩn `MeshRenderer` gốc tránh z-fighting, dựng `ironShell` sắt rèn lì `#2D3644`, đai thép xích đạo `steelBand` `#526074` kèm viền đồng `bronzeTrim` `#E8AE36` và 8 đinh tán nổi, cổ vai + tai ma-ní đôi `clevisL/R` + chốt đồng `clevisPin` + vòng nối `topRing`. Nới ngưỡng nhận diện bóng (`localScale.x ∈ [1.4, 3.5]`).
   - **Xích 3D 12 mắt đan chéo + nghiêng động theo cung lắc:** tạo 1 mesh thủ tục duy nhất `BuildBallChainMesh(12)` (`1` draw call, `0` collider, `0` GC mỗi khung, dùng `ballSteelMat`) nối từ đỉnh ma-ní lên tới điểm treo `pivot` mỗi khung, đồng thời xoay toàn bộ cụm `u201_ball_vis` theo hướng dây `pivot - ball` để ma-ní & đai bóng nghiêng thật suốt cung `-70° → +70°`. Giữ `LineRenderer` gốc làm nét X-ray mảnh (`_VisibleStrength = 0`, `_XrayStrength = 0.82`) chỉ hiện khi xích lặn sau toà nhà.
   - **Vá X-ray bóng (sửa lỗi miếng dán icon `ic-ball` lệch cỡ `10 m` trong `mac-shots/cce747a6/02-L09-ball-cap-impact.png`):** tạo texture tròn sắt rèn sạch `MakeBallXrayTex(128)` (`0` dây xích 2D nghiêng, huỷ sạch ở `OnDestroy`) với quad đúng cỡ bóng `shellD * 1.06f` (`~4.62 m`), `_VisibleStrength = 0` nên hoàn toàn vô hình lúc không bị che và hiện đúng dáng tròn viền cam khi bóng đục xuyên sâu trong toà nhà.
   - **Vệt vung toàn cung chính diện & VFX xuyên phá nhiều nhịp + rung camera:** đổi điều kiện kết thúc vệt từ `!ballImpacted` (cắt cụt ngay khối đầu) sang `!ballRetracting` (theo dõi `dot(delta, ballSwingFwd) < -0.04` khi bóng đảo chiều thu về ở cuối cung `+70°`), mở rộng `MaxBallTrailPts` `28 → 36`, sửa chống bẹp/xoắn dải vệt khi vung thẳng dọc trục nhìn `camF` (pha về `cam.right` giữ bề rộng đầu `halfW = 2.12 m`), thêm `EmitBallPenetrateVfx` cho các nhịp đục xuyên tiếp theo (`≤ 6` nhịp/cú) kèm rung camera nặng tay hơn (`SmallBoom 0.55` lúc chạm đầu + `0.20` lúc xuyên phá, tuân `reduceMotion = 0`).
2. **`U-212` — Đồng bộ skin nhà phụ `P` & dịu gạch `Y` trên `L30 Lift Bridge` (`Assets/Scripts/CityBackdrop.cs`, `0` đổi JSON/vật lý/collider):**
   - Bổ sung nhánh `bid == "P"` (`23` khối: `base`, `bk`, `bkw`, `a1mdB`, `g7uShin`) vào `isLiftBridge`: gạch nung cảng ấm `tx-brick` (`#B45E46` trụ / `#C26A50` tường, `desat 0.82`), đá góc kem `#E4DAC9`, kính phản chiếu `#34516A` (`WindowGlass`), mái hiên xanh biển trầm `#3E7694` + sọc kem `#F5EFE4`, mái ngói đá cát ấm `#C6B08E` nổi rõ trước bệ đá xám `T2` kèm xà gỗ sẫm `#5E473C`. Phủ offline `66/66` decor `P` (`unmatched = 0, collisions = 0`).
   - Dịu tường gạch `Y` (`g7uGwPier` / `g7uGwWall`) từ `desat 0.14` (gây cam-đỏ chói gần trùng thùng nổ) sang cùng hệ gạch đất nung cảng `desat 0.82` (`#B65C44` / `#C4684E`) để cụm 4 thùng đỏ `#FF3B30` tách bật tức thì.
- **Kiểm tra offline:** Unity `6000.7.0f1` Roslyn `csc.dll` biên dịch đủ `25/25` tệp `Assets/Scripts/*.cs` (`289` refs) → **`ROSLYN EXIT: 0` (`0` lỗi, `0` warning)**. `0` `.meta` mới.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng `U-223` Wrecking Ball trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chạy Ball trên `L09` (mở màn nhìn trực diện) + `L14` (xuyên vòm gạch) + `L20`/`L28` (bật Net + vung xuyên tháp có che khuất): chụp chuỗi khung **vung xuống / ngay chạm đầu / xuyên qua giữa toà / thu về** + 1 lượt bật `Save.D.rm = true` (`reduceMotion`) xác nhận `0` rung/flash.
   - Kiểm mắt: bóng sắt rèn to `~4.36 m` sắc nét (`0` miếng dán `ic-ball` lệch cỡ), xích 3D 12 mắt nối khít clevis và nghiêng đúng góc, vệt vung liền mạch xuyên suốt cả cung không bẹp/xoắn, X-ray chỉ hiện khi bị toà che, `u223_ball_chain3d` & `u201_ball_trail` tắt sạch sau cú vung và khi `EndLevel`/`GoHome`.
   - Đo `Peak SetPass / DrawCalls / Camera.Render ms` trong lúc vung, xác nhận `0` đổi vật lý (`ball.cs` `L09` vẫn thắng/khớp số cũ).
3. **Kiểm chứng `U-212` `L30 Lift Bridge` trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chụp `L30` góc Plan (`1080×1920` + `1320×2868`) so trước–sau với `mac-shots/2f6cab06/05-L30-plan.png`: xác nhận gạch `P` & `Y` cùng tông đất nung trầm hài hoà, 4 thùng đỏ nổi bật rõ rệt, mái `P` tách rõ trước bệ đá `T2`, `WindowGlass` sạch, khung `U-89` `2/2 PASS`, lời giải `L30` vẫn thắng Đ2 `0 OOPS`.
4. **Hồi quy & bàn giao:** chạy `L01–L05` P+B (`5/5 WIN Đ1`), `15/15` shader sạch, `m6gate.py` exit `0`, cập nhật `QUEUE.md` (`U-223` phần nhìn Gemini & `U-212` bổ sung skin L30 `P`/`Y`), ghi báo cáo + ảnh `≤ 1 MB` vào `unity/mac-shots/u223-u212-art/`, cập nhật `handoff.md`, khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build (R&D #2/2 — ĐỦ HẠN MỨC 2/2 NGÀY 23/12) 2026-12-23 12:20 (Hoàn tất đo thực nghiệm Unity MCP `Quality = 2`, `1080×1920`, `0` sửa scene/script/asset: báo cáo **`reports/research-20261223-1220.md`**, `12` ảnh `mac-shots/rd-20261223-b/01..12.jpg` `120–191 KB`, mở `3` đề xuất `proposed` `U-225` / `U-226` / `U-227` trong `QUEUE.md`; `saveSame = True` `1,475` byte, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode)

- **Lý do chạy R&D #2/2 (23/12):** rà toàn bộ `QUEUE.md` tại `d8d59571` có `0` việc art `ready` mới của Gemini (`U-43` L01–L30 & L37–L39 xong & PASS; `U-206` L12 & `U-209` L27 đã PASS `cg-good-20261223-080416-27824-1930` khớp skin sẵn có; `U40` chưa có spec; `U-223` Wrecking Ball phần nhìn chờ Claude chốt cơ chế trước), đồng thời bản chuẩn bị offline `research-20261223-m6-boosters-progression-audit-prep.md` đã ở `ws-unity` sau khi lượt 09:49 quá hạn.
- **Số đo thực nghiệm Unity xác nhận (`reports/research-20261223-1220.md`):**
  1. **`Sky Strike` (`900` xu, `dmg 780`, `depth 7.5 m`):** trên cả `3/3` màn bê tông `g7uPtCore 1,040 HP` đo được (`L24 Hard` **`0.56 %` `1/119`**, `L30 Boss` **`0.57 %` `1/125`**, `L38 Hard` **`1.02 %` `1/73`**), `CapsuleHit` diệt `0` khối và HUD `L24`/`L30` đứng nguyên **`0%`**; trên `L20`/`L31`/`L35` chỉ đạt `7.16–9.75 %` (`< 10 %`). Trên tháp `56–66 m`, cầu lửa bắn lên `vpY = 0.895–0.966` đè thanh `%` (`03`, `07`).
  2. **`Wrecking Ball` (`U-161 PA1`, mốc trước `U-223`):** trên `L24` & `L38` (`g7uPtCore 1,040 HP`), vung 1 diệt **`0` khối (`0.00 %`)**, sau đủ 2 vung chỉ đạt **`2.23 %`** (`L24`) / **`1.02 %`** (`L38`); `L20` `2.53 %` (vung 2 nhảy sang `W2`) so với `L09` `91.59 %` → số liệu then chốt cho Claude làm `U-223`.
  3. **`Reduce Motion` & Tiến trình M6 `45` màn:** dưới `Save.D.rm = true`, `Sky Strike` `L31` vẫn bật cột sáng **`44.0 m`** nhấp nháy **`39` khung (`alpha = [43, 198]`)** (`10`); sau `L10` (`level = 10`, `starter = true`) `CheckHomeOffer(false)` cho **`areaCompleteUp = False`**; `level = 39` hiện `"Area 4 · 10/10"` + Map `"Level 40"` (`11`), `mapChapterOffset` `4× prevCh → -20`; `L08 Hard` (`0/3` booster mở) vẫn bật popup `PreLevel` 3 ô khoá xám (`12`).
- **Lưu ý hạn mức ngày 23/12:** Đã đủ **`2/2` bản R&D** trong ngày `23/12` (`research-20261223-0641.md` & `research-20261223-1220.md`). Nếu lượt build kế trong ngày `23/12` vẫn chưa có việc art `ready` mới thì ghi 1 dòng `idle` trong `DAILY.md` (không làm bản R&D #3).

---

# notes-gemini — cập nhật sau lượt GO build (R&D #1/2) 2026-12-23 06:41 (Hoàn tất đo thực nghiệm Unity MCP `Quality = 2`, `1080×1920`, `0` sửa scene/script/asset: báo cáo **`reports/research-20261223-0641.md`**, `12` ảnh `mac-shots/rd-20261223/01..12.jpg` `339–389 KB`, mở `3` đề xuất `proposed` `U-222` / `U-223` / `U-224` trong `QUEUE.md`; `saveSame = True`, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode)

- **Lý do chạy R&D #1/2 (23/12):** rà toàn bộ `QUEUE.md` tại `fb78c0b7` có `0` việc art `ready` mới của Gemini (`U-43` L01–L30 & L37–L39 xong & PASS; `U40`/`U41` chưa có `1-GD-SPEC.md`; `U-206`/`U-207` vừa FAIL ở lượt Claude trước; `U-199`/`U-213`/`U-214`/`U-215` chờ Khai/Claude), và `relay.sh` vừa gộp bản chuẩn bị offline `4198cc1d`.
- **Số đo thực nghiệm Unity xác nhận (`reports/research-20261223-0641.md`):**
  1. **VRAM `Assets/Resources/` (`157` PNG = `129.78 MB` Editor RT / `18.77 MB` iOS ASTC):** `Charges/tnt.png` (`441×678` gốc) là tệp duy nhất `ov=0` (`DEFAULT/RGBA32`), bị `npot=ToNearest` bóp thành `512×512` + `10` mipmaps ngốn **`1.33 MB`** iOS (#2 toàn game; cắt được `−1.05 MB` = `−78.6 %` → `U-224` Claude); `6` tấm lớn `ui-pre-*` (`border=0`) bị ép `ASTC_4x4` ngốn **`4.02 MB` (`21.4 %` game)** (đổi `ASTC_6x6` cắt `−2.23 MB` = `−55.6 %` + xoá `ui-badge-ring-empty.png` thừa → `U-222` Gemini). Tổng tiết kiệm **`−3.28 MB` (`−17.5 %` toàn game)**.
  2. **Play Mode `L31–L36` + `L24` / `L30`:** `8/8` màn `U-89 PASS` nhưng `fragSpec = 0`; ảnh va đất `L24` (`59 frags`) & `L30` (`60 frags`) cho thấy nửa dưới tháp vỡ thành đống hộp xám trơn; phát hiện mới `L33` có **`PlanSP = 116 / PeakSP = 140`** cao gấp đôi các màn khác do **`49` thực thể `Material` độc lập**; `L34` `88` gạch đỏ cháy trùng `4` thùng nổ (`ΔE = 4.88`); `L35` HARD `256` khối xám/kem `win = 0`, `Peak DC = 397` (`U-223` Gemini).
  3. **`Fx.Classify()` & `Reduce Motion`:** đính chính từ đo runtime `g7uShinPg` (`RoofTile`) & `g7uLbStone` (`Stone`) đã đúng, chốt `5` khóa sai thật (`tdeck → Timber` trên `L33`, `g7uLbDeck`, `g7uTkCoreL`, `g7uTkCore`, `g7uXcCrown`); đo `UI.Bump(t, 1.25f, 0.80f)` dưới `Save.D.rm = true` đạt **`maxLocalScale = 1.2499`** (`17/21` chỗ rò → gộp `U-222` / `U-151`).
- **Trạng thái cuối lượt:** `0` sửa script/scene/asset, `saveSame = True` (`1,475` byte), Console `0` lỗi / `0` warning, đã thoát Play Mode. Đợt PREP sau: nếu có `U40`/`U-206`/`U-207` đạt `cg-good` thì vẽ P2 / skin; nếu chưa có thì chuẩn bị R&D #2/2 (tối đa 2 bản/ngày).

---

# notes-gemini — PREP 2026-12-23 12:30 (`wt-gemini`, đã gộp sạch `cg-good-20261223-080416-27824-1930` `d9246d3c`, chuẩn bị **`1/3` mã U (`U-206`)**: đồng bộ skin chùa & mảnh vỡ ngói đỏ cho 2 nhà phụ `H`/`B` của `L12 Tiered Pagoda` trong `CityBackdrop.cs` + `Fx.cs`, phủ `651/651` decor `0` lệch màu/`0` va chạm, Roslyn `EXIT: 0`, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/line 1 `notes-gemini.md` → `0` xung đột với `43fd2026` & Claude `U-223`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261223-080416-27824-1930` (`d9246d3c` — `U-206` L12 & `U-209` L27 đã PASS). Đã `git merge cg-good-20261223-080416-27824-1930` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp khi Claude đang chạy `U-223`/`U-188`).
- Hôm nay `23/12` Gemini đã đủ hạn mức `2/2` bản R&D (`research-20261223-0641.md` & `research-20261223-1220.md`), `U-223` phần nhìn đang chờ Claude chốt cơ chế bóng mới trước, còn **`U-206` L12 Tiered Pagoda** vừa vào `cg-good` kèm ghi chú ở `QUEUE.md` & `test-20261223-0542`/`0615`/`0809` §7 (2 nhà phụ `H`/`B` mái đang bị hồng cam nhạt `#D37D73`, cột đỏ bị hồng nhạt `#CC7669`, tường còn gạch thô `tx-brick`, mảnh vỡ `g7uShinPg` bị màu xám kem thay vì ngói đỏ).
- Cố ý đặt mục ghi chú này sau dòng 10 `notes-gemini.md` (tránh dòng 1 mà `43fd2026` đã thêm) và không sửa `QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`/`.meta` → gộp sạch **`0` xung đột**.

## 2. Chi tiết 1 việc đã chuẩn bị trong `wt-gemini` (`1/3` mã U)
1. **`U-206` — Đồng bộ skin chùa & mảnh vỡ ngói đỏ cho 2 nhà phụ `H`/`B` của `L12 Tiered Pagoda` (`Assets/Scripts/CityBackdrop.cs` & `Assets/Scripts/Fx.cs`, `0` đổi JSON/vật lý/collider, không đụng toà chùa giữa `P`):**
   - **`g7uShinPg` (`hide = true`, `4` khối `B` + `4` khối `H` = `8` khối mái chùa trên):** gán lõi `GetSkinMat("tx-stone", #A6342C, desat 0.95, hemi 0.54, spec 0.02)` (khớp `g7uPgRoof` để mảnh vỡ mái khi nổ ra **đúng ngói đỏ sẫm**, hết mảng xám kem như `10-L12-roof-debris.png`) + retint đủ `9` màu `kd` (gân mái `#879AA9→#7E2620`, mặt mái `#D37D73→#A6342C`, diềm dưới `#BB6C63→#842922`, cột góc đỏ `#CC7669→#B63A30`, gỗ tối `#A28366→#5C3A22`, viền tối `#837166→#3A2A22`, tường tầng mái kem `#F6F2E9→#EDE4D2`, chóp vàng `#F3DA7D→#D8A93E` / `#E3CC87→#D2A23C`).
   - **`a1mdB` (`2` khối `B` + `2` khối `H` — tầng mái váy dưới + lan can + chuông đồng `B`):** đổi nền gỗ `#744729` + retint đủ `5` màu mái váy/lan can/chóp vàng trên cả `H` & `B` (giữ nguyên chuông đồng `#8C6A30`/`#D2A23C` của `B`).
   - **`bk` & `bkw` (`H` & `B`):** đổi tường `bkw` từ gạch thô `tx-brick` sang **tường trát kem mịn `tx-stone` (`#EAE2D0` trên `H`, `#E8DFCC` trên `B`, `desat 0.90`)** đồng bộ với thân chùa giữa `P`; retint khung song gỗ/cửa/chân đá (`#5C3A22` / `#8C532B` / `#3A2A22` / `#BEB6A8`); đổi cột `bk` + vỏ cột `#CC7669` sang **đỏ son sơn mài `#B63A30`/`#B43B30`** đậm đà đồng bộ chùa giữa `P`.
   - **`Fx.cs:1655`:** bổ sung tường minh `case "g7uShinPg":` vào nhánh `MatClass.RoofTile` (khớp `g7uShin` & `g7uPgRoof`).
   - **Kiểm tra offline:** mô phỏng quét `651/651` decor `kd` trên `H`/`B` của `L12.json` → **`unmatched = 0, collisions = 0`**; Unity `6000.7.0f1` Roslyn `csc.dll` biên dịch toàn bộ `25/25` tệp `Assets/Scripts/*.cs` → **`EXIT: 0` (`0` lỗi, `0` warning)**. `0` `.meta` mới.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng `U-206` `L12 Tiered Pagoda` trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chụp Plan (`1080×1920` + `1320×2868`) so trước–sau với `mac-shots/b71bd85c/08-L12-plan-1080.png`: xác nhận 2 nhà phụ `H`/`B` có mái ngói đỏ sẫm, cột đỏ son, tường trát kem mịn & cửa song gỗ tối ăn khớp 100 % với chùa giữa `P`.
   - Đặt TNT lên mái `H`/`B` (`g7uShinPg`) và kích nổ → chụp ảnh mảnh vỡ mái xác nhận mảnh vỡ + bụi là **ngói đỏ sẫm `#A6342C`** (hết khối xám kem như `10-L12-roof-debris.png`).
   - Đo khung `U-89` (`1080×1920` & `1320×2868`), `Plan/Peak SetPass` & `Camera.Render ms`, xác nhận `0` đổi vật lý (lời giải L12 thắng Đ1, L1–L5 P+B `5/5 WIN Đ1`), `15/15` shader sạch, `m6gate.py` exit `0`.
   - Cập nhật `QUEUE.md` (`U-206` bổ sung phần nhìn Gemini), ghi báo cáo ngắn + ảnh `≤ 1 MB` vào `unity/mac-shots/u206-art/`, cập nhật `handoff.md`, khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.

---

# notes-gemini — PREP 2026-12-23 06:10 (`wt-gemini`, đã đồng bộ trọn `cg-good-20261223-060308-27824-2293` `d3a733f2` — gỡ sạch xung đột `notes-gemini.md`, chuẩn bị **R&D #1/2 M6 Soft Launch offline**: `reports/research-20261223-m6-art-vram-audit-prep.md`, `0` chạm `.cs`/`QUEUE.md`/`handoff.md`/`.meta` → **`0` xung đột khi gộp**, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-060308-27824-2293` (`d3a733f2`, Claude đã chấm PASS `1e5fa971` — `U-43` skin `L37 Office Row`). Đã `git merge cg-good-20261223-060308-27824-2293` vào `wt-gemini` và gỡ gọn xung đột duy nhất ở `notes-gemini.md` (`0` xung đột tệp code/asset; KHÔNG merge `ws-unity` trực tiếp).
- Rà toàn bộ `QUEUE.md` tại `d3a733f2`: `0` việc art `ready` mới của Gemini (`U-43` `L01–L30` & `L37–L39` xong & PASS; `U40`/`U41` chưa có `1-GD-SPEC.md`; `U-206` L12 đang ở hàng đợi Claude; các mục `U-199`/`U-213`/`U-214`/`U-215`/`U-120a`/`U-120b`/`U-115c` đang chờ Khai/Claude). Do ngày `23/12` chưa có bản R&D độc lập nào (`0/2`), đã chuẩn bị sẵn trọn bộ số liệu offline cho **R&D #1/2 (23/12)** tập trung thẳng vào **M6 Soft Launch** (`0` chạm `.cs`/`QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`/`DAILY.md`/`.meta`).

## 2. Phát hiện chính đã kiểm toán offline (`reports/research-20261223-m6-art-vram-audit-prep.md`)
1. **VRAM Mobile `Resources/` (`157` PNG = `18.97 MB` iOS ASTC — có thể cắt ngay `−3.45 MB` = `−18.2 %`):**
   - `Assets/Resources/Charges/tnt.png` (`441×678`, `314 KB`) là tệp **duy nhất (`1/157`)** lọt ngoài `CityBlastAssetPipeline.cs` (`overridden: 0` iOS/Android → RGBA32 không nén, `nPOTScale: 1` bóp về `512×512`, `MipMap: 1`, `alphaIsTransparency: 0`) chiếm **`1.52 MB` VRAM (#2 toàn game)**! Lưu ý `Charges/` nằm ngoài vùng `ART` của `relay.sh` → đề xuất cho Claude (`−1.23 MB` ở `ASTC_4x4`).
   - `6` tấm đồ hoạ lớn `ui-pre-{frame,tray,header}-{hard,boss}.png` (`990–1200 px`, `border = 0`) bị `ShouldUseAstc4x4ForUI()` ép `ASTC_4x4`, ngốn riêng **`4.02 MB` (`21.2 %` toàn game)** → chuyển sang `ASTC_6x6` (vùng `ART` Gemini) tiết kiệm **`−2.22 MB` (−55.2 %)**; cộng xoá `1` PNG thừa `ui-badge-ring-empty.png` (`5 KB`).
2. **Khoảng trống `U-180` (`FragFacadeSpec`) & Skin `L31–L36` (`914` khối bê tông/lõi trên `12` màn):**
   - `6` màn đã skin trong `L21–L30` (`L21–L25` & `L30 Boss` = `376` khối) vẫn `U-180 = False` (vỡ thành hộp xám trơn).
   - `5/6` màn `L31–L36` (`L31, L32, L34, L35, L36`) chưa có skin `CityBackdrop.cs` & `6/6` thiếu `U-180` (`538` khối — riêng `L35 Grand Stage` có `256` khối xám/kem; `L34 Rivet Depot` có `88` khối gạch đỏ `#c9583a` trùng màu `4` thùng nổ đỏ `ΔE = 4.88`).
3. **Sai `Fx.Classify()` (`Fx.cs`) & `Reduce Motion` (`UI.Bump`, `U-151`):**
   - `7` khóa block rơi sai `MatClass`: `tdeck` (`L33` mái bê tông `U-192`) đang nằm ở **`MatClass.Timber`** (bắn dăm gỗ!), `g7uLbStone` (`L30 Boss` 22 khối → `Concrete` thay `Stone`), `g7uLbDeck` (`L30 Boss` → `Steel`), `g7uTkCoreL`/`g7uTkCore` (`L28` → `Rc`), `g7uXcCrown` (`L27` → `Rc`), `g7uShinPg` (`L12 U-206` → `RoofTile`).
   - `17/21` (`81 %`) chỗ gọi `UI.Bump()` (`UIKit.cs:376`) bỏ qua `Save.D.rm` (củng cố `U-151`).

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp
- **Ưu tiên 1:** Nếu `U40/1-GD-SPEC.md` hoặc `U-206` (`L12`) đã lên `cg-good` thì làm việc art `ready` trước.
- **Ưu tiên 2 (nếu chưa có việc art `ready`):** Chạy đúng §5 trong `reports/research-20261223-m6-art-vram-audit-prep.md` bằng Unity MCP (`Quality = 2`, `1080×1920`, không sửa script/scene/asset): đo `Profiler.GetRuntimeMemorySizeLong()` của `tnt.png` & `ui-pre-*`, chụp `L31–L36` + mảnh vỡ `L33`/`L30` vào `unity/mac-shots/rd-20261223/`, xuất `reports/research-20261223-HHMM.md` (R&D #1/2) & thêm `≤ 3` việc `proposed` vào `QUEUE.md`, commit `unity: R&D: ...` rồi `relay.sh gemini-done`.

---

# notes-gemini — PREP 2026-12-23 06:55 (`wt-gemini`, trên `cg-good-20261223-060308-27824-2293` `d3a733f2`, chuẩn bị **R&D #2/2 M6 Soft Launch offline**: `reports/research-20261223-m6-boosters-progression-audit-prep.md`, `0` chạm `.cs`/`QUEUE.md`/`handoff.md`/`.meta` & tránh đầu file `notes-gemini.md` để `0` xung đột với `88f103da`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: FAIL`, `last_good_tag: cg-good-20261223-060308-27824-2293` (`d3a733f2`, đã là tổ tiên của `wt-gemini`; KHÔNG merge `ws-unity` khi Claude đang chạy lượt build).
- Hôm nay `23/12` Gemini đã hoàn tất **R&D #1/2** (`88f103da`, `reports/research-20261223-0641.md`), vẫn còn **0 việc art `ready` mới** (`U-43` L01–L30 & L37–L39 xong & PASS; `U40` chưa có spec; `U-206`/`U-207` chưa vào `cg-good`) và còn hạn mức **R&D #2/2** → đã soạn trọn bộ số liệu kiểm toán tĩnh không trùng R&D #1/2 cho **R&D #2/2 M6 Soft Launch** (`reports/research-20261223-m6-boosters-progression-audit-prep.md`).
- Chủ động đặt ghi chú này sau mục PREP 06:10 (tránh đụng dòng 1 của `88f103da`) và không sửa `.cs`/`QUEUE.md`/`handoff.md`/`DAILY.md`/`.meta` → gộp sạch **`0` xung đột**.

## 2. Phát hiện chính đã kiểm toán offline (`reports/research-20261223-m6-boosters-progression-audit-prep.md`)
1. **Hỏng thang HP Booster (`Sky Strike` & `Wrecking Ball`) trên cả `12/19` màn bê tông hiện đại (`L21–L30`, `L37–L38`):**
   - Toàn bộ `12` màn tháp bê tông mới dùng `g7uPtCore` `hp = 1,040` (chiếm `25.3–83.6 %` số khối mục tiêu — `L24 73.9 %`, `L37 78.3 %`, `L38 83.6 %`), vượt cả `Wrecking Ball` (`Game.cs:1488`, `dmg = 600`) lẫn `Sky Strike` (`Game.cs:1515`, `dmg = 780`) → **`Ball` vung 1 diệt `0` lõi và `Sky Strike` `CapsuleHit` diệt `0` khối (`capK = 0`)** trên cả `12/12` màn; chỉ `sim.Blast(top)` diệt đúng `1` khối đỉnh (`0.8–1.6 %`) cho booster giá `900` xu.
   - Độ xuyên cố định `depth = 7.5 m` chỉ bằng `11.4–13.4 %` chiều cao tháp `56–66 m`; mái thép trên `L32/L34/L39` kích `Sim.CapsuleHit:1114` `scale = 0.45f` (`−55 %` sát thương); `Game.cs:1504` quét `roof` chưa loại `b.keep` (`L33`) và `sim.Blast(top)` có thể dội sang `keep` (`L33/L35`).
2. **Phần nhìn `Sky Strike` (`Fx.cs:1251–1605`):** `EmitSkyImpactVfx` phát cầu lửa `+2..12.5 m` trên `top` dễ tràn mép trên/HUD ở tháp `56–66 m`, thiếu kiểm soát `reduceMotion` ở `EmitSkyImpactVfx` & `UpdateSkyBeamMesh` (`48 m`), và `DecorateSkyVisual` vẫn là tên lửa có cánh đuôi chưa đồng bộ `U-120a`.
3. **Tiến trình `45` màn M6 & UX (`Screens.cs`, `Overlays.cs`, `L01–L39.json`):**
   - `Screens.cs:111` gắn `"AREA N COMPLETE!"` vào `OfferKind.Timed` → **bỏ sót `L10` (Area 1) và `L40` (Area 4 M6)**, và bỏ sót cả `L20`/`L30` khi không có offer.
   - `Screens.cs:862–864` lệch `Area pill` khi qua màn cuối (`level = 39/45`); `mapChapterOffset` (`Screens.cs:1566, 1626`) không kẹp và không reset khi vào màn từ Map.
   - Giải đáp `U-220(i)` (không phải bug save thật; phát hiện ca biên `L08` Hard mở `PreLevel` khi `0/3` booster mở); `33/39` (`84.6 %`) `ftip` vượt ngưỡng `6` từ của `U-216` và `L31` còn sót từ kỹ thuật `"core"`.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp
- **Ưu tiên 1:** Nếu `U40/1-GD-SPEC.md` hoặc `U-206` (`L12`) / `U-207` (`L14`) đã lên `cg-good` thì ưu tiên làm việc art `ready` trước.
- **Ưu tiên 2 (nếu chưa có việc art `ready`):** Thực hiện **R&D #2/2 (23/12)** theo đúng §3 của `reports/research-20261223-m6-boosters-progression-audit-prep.md` bằng Unity MCP (`Quality = 2`, `1080×1920`, `0` sửa script/scene/asset): đo thực nghiệm `Sky Strike` trên `L20/L24/L30/L31/L35/L38` + đối chứng `Ball` `L24/L38`, kiểm `AREA 1 COMPLETE!` sau `L10`, `PreLevel` `L08` & `reduceMotion` `Sky Strike`, chụp `6–8` ảnh vào `unity/mac-shots/rd-20261223-b/`, xuất `reports/research-20261223-HHMM.md` + `≤ 3` đề xuất `proposed` vào `QUEUE.md`, commit `unity: R&D: ...` rồi `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 06:02 (Hoàn tất kiểm chứng Unity, tinh chỉnh dải spandrel & bàn giao **`U-43`** skin **`L37 Office Row`** `25.0/25` — hoàn thiện trọn bộ `3/3` skin `L37–L39`: `350` ô `WindowGlass`, `U-180` `92` khối, `Plan SP 59 / DC 80 / Ren 2.58 ms`, `Peak SP 68 / DC 117 / Ren 3.89 ms`, khung `1080×1920` & `1320×2868` `2/2 PASS`, lời giải `WIN Đ1 96.67 %`, `L01–L05` `5/5 WIN Đ1`, `15/15` shader sạch, `gate0 33/33 ĐẠT`, `m6gate` exit `0`, `0` lỗi Console, save khôi phục nguyên vẹn)

- **`U-43` (`CityBackdrop.cs`, `L37 Office Row`):** sau kiểm mắt vòng 1 trong Unity (đối chiếu `office-row-concept.png`), đã dịu độ bão hoà dải spandrel ngang (`#C98B4B → #B8916E`, `#C48F56 → #B49472`, `#4E7E8C → #638591`, `desat = 0.90`, đồng bộ cả `blockFragSpec.accentCol`) để tránh ngả cam rực dưới `_HeroRim.z`. Vòng kiểm chứng cuối (`Quality = 2`, `unity/mac-shots/u43-L37/01..06.jpg`): `winPanes = 350`, `fragSpecs = 92`, `Plan SP 59 / DC 80 / Ren 2.58 ms`, `Peak SP 68 / DC 117 / Ren 3.89 ms`, khung `1080×1920` (`x 0.194..0.800, y 0.192..0.871`) & `1320×2868` (`x 0.127..0.867, y 0.192..0.871`) `2/2 PASS`, lời giải `3+3 TNT` `WIN Đ1 96.67 %` (`stockLeft = 18`, `bonds = 0`), mảnh `U-180` giữ trọn mặt tường khi đổ domino. Đã chấm `U-59` `25.0/25` vào `metrics/feedback.csv`.
- **Hồi quy & trạng thái:** `L01–L05` P+B `5/5 WIN Đ1` (`99.28 / 96.67 / 99.90 / 98.62 / 99.09 %`), `15/15` shader sạch, `gate0.py all = 33/33 ĐẠT`, `m6gate.py` exit `0`, `saveSame = True` (`1475 bytes`), `0` `.meta` mới, `0` lỗi / `0` warning `Assets/Scripts/`, đã thoát Play Mode.
- **Việc kế tiếp cho đợt PREP sau:** bản vẽ P2 `U40`/`U41` & skin `L40` khi Claude đưa `1-GD-SPEC.md` / `L40.json` đạt `cg-good`; nếu chưa có thì R&D (tối đa 2 bản/ngày).

---

# notes-gemini — PREP 2026-12-23 05:15 (`wt-gemini`, đã đồng bộ trọn `cg-good-20261223-050654-27824-4960` `2cf6534e` — gỡ sạch xung đột `notes-gemini.md`, chuẩn bị **`1/3` mã U (`U-43`)**: skin **`L37 Office Row`** trong `CityBackdrop.cs` khớp 100 % `U37/2-ART.md` PA1 + `U-180` `FragFacadeSpec` `L37` `92` khối + `350` ô kính `WindowGlass`; Roslyn `EXIT: 0 (25 files, 305 refs)` `0` lỗi/`0` warning, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/`Hud.cs`/`Screens.cs`/`Overlays.cs`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-050654-27824-4960` (`2cf6534e`, Claude đã chấm PASS `37e4d94b`). Đã `git merge cg-good-20261223-050654-27824-4960` vào `wt-gemini` và gỡ gọn xung đột duy nhất ở `notes-gemini.md` (`0` xung đột `CityBackdrop.cs`; KHÔNG merge `ws-unity` trực tiếp).
- Cố ý **không chạm** `QUEUE.md`, `handoff.md`, `NEEDS_REVIEW.md`, `DAILY.md`, `metrics/feedback.csv`, `Hud.cs`, `Screens.cs`, `Overlays.cs` → gộp sạch `0` xung đột ở lượt `GO ROLE=build` kế tiếp.
- Đã kiểm tra lại `UIKit.cs:450` (phần toast hẹp của `U-189b`): `U-202` đã co `pillW = Clamp(preferredWidth + 44, 164, 344)` nên không cần sửa thêm. Các việc Gemini khác (`U-199`, `U-213`, `U-214`, `U-215`, `U-120a`, `U-115c`) đều đang chờ Khai/Claude; `U40`/`U41` chưa có `1-GD-SPEC.md` trong `cg-good`.

## 2. Chi tiết 1 việc đã chuẩn bị trong `wt-gemini` (`1/3` mã U)
1. **`U-43` — Skin `L37 Office Row` + `U-180` `FragFacadeSpec` (`Assets/Scripts/CityBackdrop.cs`, `0` đổi JSON/vật lý/collider, khớp 100 % `U37/2-ART.md` PA1):**
   - **Tháp `T` (`64 m`, `g7uPtCore` + tầng trệt `U-211`):**
     - Lưới lam bê tông đá vôi sáng `#E2E6EC`, dải gờ sàn trắng kem `#F1F5F9`, **dải spandrel ngang nâu đất ấm `#C98B4B`** (`ls.y ≤ 0.50, max ≥ 4.0`), kính mặt đứng xanh-ngọc `#366280` (`160` ô `WindowGlass` `largeCurtain`), mái buồm cong (`kd cyl`) `#D4DEE8`, lan can & cơ khí mái thép xám đá `#64748B`.
     - Tầng trệt `U-211`: 4 trụ góc chịu lực (`pierTnt = 3`) bê tông đá xám `#788796` + chân đế `#5A6774` nổi bật ngay cạnh 4 tấm kính sảnh tối `#2E475C` (`WindowGlass` `largeCurtain`) & khung đứng thép `#526273`, dầm chuyển tầng `a1mdC` `#E6EAEF`/`#EEF2F6`.
   - **Dãy 3 khối domino `O1 (30 m)` / `O2 (26 m)` / `O3 (22 m)` (3 nhịp sắc thái đồng bộ thập niên 60, tách biệt ở `393 px`, không trùng `L21`/`L24`/`L38`):**
     - `O1`: đá travertine kem `#E3DDD1` + dải spandrel nâu đất `#C98B4B` + kính `#34516A` (`72` ô).
     - `O2`: bê tông xanh-bạc `#D6DDE5` + dải spandrel xanh-ngọc trầm `#4E7E8C` + kính `#366280` (`54` ô).
     - `O3`: đá xô thơm dịu `#D8DFD6` + dải spandrel hổ phách `#C48F56` + kính `#34516A` (`54` ô).
     - Tầng trệt `O1–O3`: trụ `#7D8B99` + chân đế `#5D6B78` + `6` ô kính cửa hàng `#2E475C` (`WindowGlass`) + lõi sảnh tối `#3A4D5E`.
   - **Mô phỏng phủ `L37.json`:** `unmatched = 0`, nâng tổng ô kính `WindowGlass` từ `0 → 350` (`344` `largeCurtain` + `6` shopfront), đăng ký `U-180` `FragFacadeSpec` (`L37_T`, `L37_O1`, `L37_O2`, `L37_O3`, `L37_C`) cho đủ **`92` khối kết cấu** để mảnh vỡ lớn giữ đúng mặt tường/kính/dải spandrel khi tháp đổ domino.
   - **Kiểm tra offline:** Unity `6000.7.0f1` Roslyn `csc.dll` (`-nostdlib+`, `305` refs) biên dịch đủ `25/25` tệp `Assets/Scripts/*.cs` → **`EXIT: 0` (`0` lỗi, `0` warning)**. `0` `.meta` mới.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng `U-43` `L37 Office Row` trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chụp Plan (`1080×1920` + `1320×2868`), Mid-collapse (`U-180` mảnh vỡ giữ mặt tường/spandrel), Result (`≤ 1 MB` mỗi ảnh).
   - Kiểm mắt: lưới lam sáng + dải spandrel `#C98B4B`/`#4E7E8C` + mái buồm cong + 2 trụ `+x` `T` đọc tức thì ở `393 px`, dãy `O1/O2/O3` tách 3 nhịp rõ nét, không trùng `L21`/`L24`/`L38`.
   - Đo `LastWindowPaneCount` (kỳ vọng `350`), `fragSpecs` (`92`), `Plan/Peak SetPass`, `Camera.Render ms`, khung `U-89` (`1080×1920` & `1320×2868`), `15/15` shader sạch, lời giải `3+3 TNT` `T:x+` vẫn `WIN Đ1`, chấm `U-59` ≥ 24/25, ghi `metrics/feedback.csv`.
3. **Hồi quy & bàn giao:** chạy `L01–L05` P+B (`5/5 WIN Đ1`), `python3 unity/tools/gate0.py all`, `python3 -I unity/tools/m6gate.py`, cập nhật `QUEUE.md` (`U-43` hoàn thiện trọn bộ `L37–L39`) & `handoff.md`, khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 05:05 (Hoàn tất kiểm chứng Unity & bàn giao trọn **`3/3` mã U** đã gộp từ `wt-gemini`: **`U-200`** bản vẽ P2 `U39 Block Party` `gate0.py all = 33/33 ĐẠT`; **`U-43`** skin gộp `L38 Braced Tower` `25.0/25` (`194` `WindowGlass`, `U-180` `73` khối, `Plan SP 80 / PeakSP 95 / Ren 2.50–2.69 ms`, `WIN Đ1 100 %`) & `L39 Block Party` `25.0/25` (9 sắc gạch di sản + mái hiên sọc + `184` `WindowGlass`, `Plan SP 70 / PeakSP 96 / Ren 3.02–3.11 ms`, `WIN 90.14 %`), khung `1080×1920` & `1320×2868` `4/4 PASS`; **`U-204`** `Hud.FlyCoin` → `Hud.root` kiểm trên `L37`/`L39` `0.25–0.40 s` + stress test đạt `hudAlpha = 0.00 / uiRootFly = 0 / fxLayers = 0`; hồi quy `L01–L05` `5/5 WIN Đ1`, `15/15` shader sạch, `m6gate` exit `0`, `0` lỗi Console, save khôi phục nguyên vẹn)

- **`U-200` (`unity/levels-gd/U39/`):** `python3 unity/tools/gate0.py all` đạt **`33/33 màn đạt`** trên `ws-unity`; `m6gate.py` exit `0` (`0` chặn).
- **`U-43` (`CityBackdrop.cs`, `L38` & `L39`):** kiểm mắt trực tiếp cả `1080×1920` và `1320×2868` (`Quality = 2`, `unity/mac-shots/u43-L38-L39-u204/01..09.jpg`) — `L38` trụ bê tông sáng `+x` bật cực mạnh cạnh khung thép giằng X tối & kính biển, mảnh `U-180` giữ mặt tường `T`/`H`/`K`; `L39` 9 sắc gạch di sản ấm + đá góc kem + mái hiên sọc tách bạch hoàn toàn từng toà & hàng domino. Ghi nhận 2 dòng `U-59`/`U-51` (`25.0/25`) vào `metrics/feedback.csv`.
- **`U-204` (`Hud.cs:1447`):** kiểm `L37` & `L39` lúc mở `CLEARED!` (`0.25–0.40 s`, gồm stress test bắn `Hud.I.FlyCoin` ngay vùng chữ `"D"`): `hudAlpha = 0.00`, `uiRootFly = 0`, `hudRootFly = 1` (ẩn sạch dưới `Hud.root`), ví cộng chuẩn `1000 → 1020`, `GoHome fxLayers = 0`. Đã mở đề xuất `U-221` (`proposed` cho Claude) cho lỗi `Screens.SyncPiggyBank()` backfill `+5000` (UX vòng 11 #3).
- **Hồi quy & trạng thái:** `L01–L05` P+B `5/5 WIN Đ1` (`94.90 / 99.94 / 100.00 / 99.69 / 99.73 %`), `15/15` shader sạch, `saveSame = True` (`1475 bytes`), `0` `.meta` mới, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode.
- **Việc kế tiếp cho đợt PREP sau:** (1) `U-43` skin `L37 Office Row` (theo `U37/2-ART.md` PA1) + `L40` khi Claude dựng xong & đạt `cg-good`; (2) bản vẽ P2 `U40`/`U41` khi có `1-GD-SPEC.md` đạt `cg-good`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 03:52 (Hoàn tất kiểm chứng Unity & bàn giao trọn **`3/3` mã U** đã gộp từ `wt-gemini`: **`U-199`** Bước 1 mockup HUD 4 Booster + Popup Pre-Level + chép `run/u199-compare/` + ghi `NEEDS_REVIEW.md`; **`U-139`** canh giữa `"OOPS!"` `dx = 0.00 px` trên `L19`/`L15`/`L14`; **`U-196`** đồng nhất nút thiếu xu xanh-thép dịu Shop & `GetMore` + bấm mở `CoinShortage 4/4 True` + kiểm ví `5,000`/`1,240`; `iap.cs OK 347`, `m6gate` exit `0`, `0` lỗi Console, save khôi phục nguyên vẹn)

- **`U-139` (`Overlays.cs:1524`):** đo Unity `Quality = 2` `1320×2868` đạt `dxRib = 0.00 px`, `dxCard = 0.00 px`, `ov = 0` trên `L19` OOPS, `L15` OOPS, `L14` `"So Close!"`; ảnh `mac-shots/u139-u196/01..03.jpg` (`225–235 KB`).
- **`U-196` (`Screens.cs`, `Overlays.cs`):** Shop ví `700` (`Booster Bundle 950`, `Wrecking Ball 900`, `Safety Net 750`) & `GetMore` ví `700` đều dùng chung `ui-btn-teal-rect` `(0.58,0.60,0.82)` + giá trắng + `"Need N"` (`ui-pill-ice`), tách rõ xanh `$7.99` và xám `Lv.31`, bấm mở `CoinShortage` `4/4 True`; ví `5,000`/`1,240` giữ sáng nguyên vẹn; ảnh `mac-shots/u139-u196/04..08.jpg` (`190–234 KB`).
- **`U-199` Bước 1:** đã chép `compare-u199-vs-competitorA.jpg` (`732 KB`) sang `unity/.loop/run/u199-compare/`, cập nhật `QUEUE.md` & `NEEDS_REVIEW.md` kèm 3 câu hỏi chốt cho Khai (PA-A/PA-B, PA1/PA2, nút `+3 TNT`).
- **Hồi quy & trạng thái:** `iap.cs OK 347` (`save same: True`), `m6gate.py` exit `0`, `0` `.meta` mới, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode.
- **Việc kế tiếp cho đợt PREP sau:** (1) `U-200` bản vẽ P2 `U39 Block Party` (nay `U39/1-GD-SPEC.md` đã có trong `cg-good-20261223-033010-27824-21039`, tách màu/vật liệu 3 dãy theo handoff Claude); (2) `U-204` gắn `Hud.FlyCoin` (`trackHudFx`) vào `Hud.root` để hết xu lẻ đè chữ `CLEARED!` ở `0.3 s` (`test-20261223-0305.md` §3).

---

# notes-gemini — PREP 2026-12-23 04:00 (`wt-gemini`, đã gộp `cg-good-20261223-033010-27824-21039` `5e36e650` 0 xung đột, chuẩn bị trọn **`3/3` mã U = trần 3**: **`U-200`** hồ sơ bản vẽ kiến trúc P2 `U39 Block Party` `gate0.py all = 33/33 ĐẠT` + **`U-204`** gắn `Hud.FlyCoin` (`trackHudFx`) vào `Hud.root` hết xu lẻ đè chữ `CLEARED!` lúc `0.3 s` + **`U-43`** skin gộp 2 màn đã chốt gameplay `L38 Braced Tower` & `L39 Block Party` trong `CityBackdrop.cs` kèm `U-180` `FragFacadeSpec` `L38`; Roslyn `SCRIPTS TYPECHECK OK (25 files)` `0` lỗi/`0` warning, `0` `.meta` mới, `0` chạm `Overlays.cs`/`Screens.cs`/`QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md` → `0` xung đột với `a7a87218`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: a7a87218` (Claude đang chấm lượt build `U-139`/`U-196`/`U-199` của Gemini), `last_good_tag: cg-good-20261223-033010-27824-21039` (`5e36e650`, Claude `U-216` S v4 + `U-200` `L39.json` + `U39/1-GD-SPEC.md` đã PASS). Đã `git merge cg-good-20261223-033010-27824-21039` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp).
- Cố ý **không chạm** `Overlays.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `NEEDS_REVIEW.md`, `DAILY.md` hay bất kỳ tệp nào của `a7a87218` → gộp sạch vào `ws-unity` sau khi `a7a87218` PASS.
- **Ghi chú điều tra UX vòng 11 (`run/uxtester/ux-20261223-0400.md` #3 — `"Saved in Piggy Bank +5000"` ở `cd466982/08`):** đã truy nguồn trong code — `Screens.SyncPiggyBank()` (`Screens.cs:71–75`) tự cộng dồn `delta = curLv - pk[1]` khi save thử/save cũ có `Save.D.level = 36` và `pk = [0, 0]`, làm 1 trận thắng L37 nhảy `0 → 5000` rồi `OfferTiming.PiggyLine()` trả `+5000`. Do `SyncPiggyBank` sửa `Save.D.shop.pk` là logic/save (vùng Claude), KHÔNG tự sửa trong PREP; ở lượt build tới chỉ kiểm chứng & ghi đề xuất `proposed` cho Claude (khởi tạo `pk[1] = curLv` hoặc kẹp hiển thị 1 màn `≤ PiggyPerLevel` khi `pk[1] == 0`), kèm format `ToString("N0")` trong `Overlays.cs:594` nếu Lead mở.

## 2. Chi tiết 3 việc đã chuẩn bị trong `wt-gemini` (`3/3` mã U)
1. **`U-200` — Hồ sơ bản vẽ kiến trúc P2 cho `U39 Block Party` (`unity/levels-gd/U39/`):**
   - Đủ 6 PNG (`155–852 KB ≤ 1 MB`) + `2-ART.md` (đủ mục `## Phương án chọn`, bảng chấm P2 `20/20`, bảng 9 toà & bảng màu PA1, chấm `U-59` RULES §4, `0` tên thật/logo/đối thủ):
     - `block-party-concept.png` (`852 KB`): phối cảnh diorama 3/4 khu phố chợ cuối tuần lưới `3×3` bước cao `5 → 4 → 3` tầng, 9 sắc gạch di sản ấm, mái hiên sọc & tầng trệt cửa hàng đặc (`U-211`).
     - `block-party-elevation-opt1.png` (`-elevation.png`, PA1 **CHỌN `20/20`**), `-opt2.png` (PA2 gạch đỏ công nghiệp `16/20`), `-opt3.png` (PA3 gạch sơn pastel `15/20`) tỷ lệ chuẩn `1 m = 15.0 px` (dãy A `25/20/16 m`, dãy B/C `23/18.4/15 m`).
     - `block-party-plan.png` (`1 m = 14.0 px`): lưới `3×3`, Pad `(0,0) r = 19 m`, `far = 17.3 m`, lời giải `1+1+1 TNT` mặt `+x` `A1/B1/C1` kéo 3 hàng domino `+x`.
   - `python3 unity/tools/gate0.py all` đạt **`33/33 màn đạt`** (`0` cảnh báo `> 1 MB`); đã kiểm mắt trực tiếp cả 5 ảnh (`0` chồng chữ, `0` lỗi dấu tiếng Việt).
2. **`U-204` (`Assets/Scripts/Hud.cs:1447` — sửa ghi chú §3 `test-20261223-0305.md`):**
   - Gắn các đồng xu bay lên `Hud.coinPill` (`trackHudFx`) vào `Hud.root` (`SetAsLastSibling()`) thay vì `UI.root`, và tính toạ độ cục bộ theo `parentRt` để khi `Hud.Hide(true)` đóng HUD lúc mở `CLEARED!` / `OOPS!`, mọi đồng xu đang bay giữa pha sập ẩn theo sạch, hết đồng xu lẻ nằm đè lên chữ `"D"` trong `CLEARED!` ở khung `0.3 s` (`02-L37-win-0.3.jpg`).
3. **`U-43` — Skin gộp 2 màn đã chốt gameplay `L38 Braced Tower` & `L39 Block Party` (`Assets/Scripts/CityBackdrop.cs`, đúng trần tối đa 2 màn/lượt, 0 đổi JSON/vật lý/collider):**
   - **`L38 Braced Tower` (`isBracedTower`, khớp 100 % `U38/2-ART.md` PA1):**
     - Tháp `T`: khung giằng chữ X & cột góc thép xám-than lì `#475569` / `#334155` (`tx-steel`) + mặt kính xanh biển sẫm `#2E475C` / `#263B4F` (`WindowGlass` `largeCurtain`) + ăng-ten đỏ `#EF4444` + **trụ bê tông mục tiêu `+x` cốp pha sáng `#EDE8DC`** tương phản mạnh; `H` khối giao dịch đá vôi kem `#DFD3BF` + viền đồng `#9A7B56` + cửa băng `#2E475C`; `K` khách sạn tường đất nung dịu `#C78363` (`desat 0.85`) + ban công kem `#F1E9DC` + lan can/giàn mái nâu đồng `#4A3F38` + kính `#34516A`.
     - Bổ sung `U-180` `FragFacadeSpec` (`L38_T`, `L38_H`, `L38_K`, `L38_C`) để mảnh vỡ lớn `L38` giữ đúng mặt tường/kính kiến trúc khi đổ.
   - **`L39 Block Party` (`isBlockParty`, khớp 100 % `U39/2-ART.md` PA1):**
     - Phân tách cả 9 khối `A1..A3`, `B1..B3`, `C1..C3` thành 9 sắc gạch di sản ấm (`#C66142`, `#D69C45`, `#7B9A74`, `#CD6D60`, `#5E899E`, `#D4AE74`, `#B85A3F`, `#946374`, `#DEC58A`, `desat 0.80–0.88`, không cắt kênh Blue), đá góc/viền cửa kem `#F1EBDF`, kính vòm `#34516A` (`WindowGlass`), và mái hiên sọc tươi (`#2A9D9B`, `#D86E4E`, `#E2B136`, `#C94E47`, `#FBF7EE`).
- **Biên dịch offline:** Unity `6000.7.0f1` Roslyn `csc.dll` (`-nostdlib+`, `318` refs) → **`SCRIPTS TYPECHECK OK (25 files)`** (`0` lỗi, `0` warning). `0` `.meta` mới.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte. Chạy `python3 unity/tools/gate0.py all` xác nhận **`33/33 ĐẠT`** trên `ws-unity`.
2. **Kiểm chứng `U-43` (`L38` & `L39`) trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chụp Plan + Mid-collapse + Result cho `L38 Braced Tower` và `L39 Block Party`: kiểm mắt độ tương phản trụ bê tông sáng vs khung thép X tối `L38`, độ tách biệt 9 màu gạch + mái hiên sọc + `WindowGlass` `L39`, đo `SetPass` / `Camera.Render ms` / `LastWindowPaneCount`, kiểm khung `U-89` 2/2 PASS, chấm `U-59` ≥ 24/25 mỗi màn, xác nhận 0 đổi vật lý (`L38` & `L39` lời giải vẫn thắng Đ1).
3. **Kiểm chứng `U-204` (`Hud.FlyCoin`) trong Unity:**
   - Thắng `L37` & `L39`: chụp khung `0.2–0.4 s` pha `CLEARED!` xác nhận **0 đồng xu lẻ đè chữ `CLEARED!`**, ví cộng đúng, `fxLayers = 0` khi thoát.
4. **Bàn giao:** cập nhật `QUEUE.md` (`U-200`, `U-204`, `U-43` L38+L39; kèm ghi nhận `proposed` cho `Screens.SyncPiggyBank` backfill `+5000`), ghi report ngắn + ảnh `≤ 1 MB`, cập nhật `handoff.md`, khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.
- **Việc kế tiếp cho đợt PREP sau:** (1) `U-43` skin `L37 Office Row` (theo `U37/2-ART.md` PA1) + `L40` khi Claude dựng xong; (2) hồ sơ bản vẽ `U40`/`U41` khi có `1-GD-SPEC.md` đạt `cg-good`.

---

# notes-gemini — PREP 2026-12-23 03:20 (`wt-gemini`, đã fast-forward `cg-good-20261223-030537-27824-25701` `f5a850a8`, đủ trần **`3/3` mã U**: **`U-199`** Bước 1 mockup `c4facca4` + **`U-139`** canh giữa tiêu đề `"OOPS!"` trên dải đỏ + **`U-196`** đồng nhất nút thiếu xu Shop & `GetMore` kiểu xanh-thép dịu; giữ đúng trần 3 bằng cách để `U-204` `Hud.FlyCoin` sang đợt PREP sau; Roslyn `SCRIPTS TYPECHECK OK (25 files)` `0` lỗi/`0` warning, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-030537-27824-25701` (`f5a850a8` — `cd466982` đã PASS). Đã `git merge --ff-only cg-good-20261223-030537-27824-25701` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp khi Claude đang dựng `45c154df` / `U39`).
- Chủ động để hồ sơ bản vẽ `U39 Block Party` (`U-200`) sang sau khi `45c154df` có `U39/1-GD-SPEC.md` đạt `cg-good`, và để phần sửa nhỏ `U-204` (`Hud.FlyCoin` vào `Hud.root` cho ghi chú §3 `test-20261223-0305.md`) sang đợt PREP kế để `wt-gemini` giữ đúng trần **`3/3` mã U** (`U-199` + `U-139` + `U-196`).
- Chỉ sửa phần nhìn trong 2 tệp `SHARED` (`Overlays.cs`, `Screens.cs`), `0` đổi logic/economy/giá/tên node/callback, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`/`DAILY.md` → `0` xung đột tài liệu.

## 2. Chi tiết 3 việc đã chuẩn bị trong `wt-gemini` (`3/3` mã U)
1. **`U-199` Bước 1 (`c4facca4`, 0 đổi code runtime):** trọn bộ mockup HUD 4 booster quanh nút BLAST & Popup Pre-Level Boosters (`unity/mac-shots/u199-demo/01..03.jpg`, `reports/research-20261223-u199-boosters.md`; xem mục `PREP 03:18` ngay bên dưới).
2. **`U-139` (UX vòng 8 & 9 — `Overlays.cs:1523`):**
   - Bỏ độ lệch phải cũ `new Vector2(38f, 1f)` trên chữ `"OOPS!"` (dư từ bố cục cũ; trong Bố cục B tranh nhà xanh nứt nằm dưới dải đỏ khiến `"OOPS!"` lệch phải ~60 px ở `uxtour/16-oops.jpg`) → canh giữa `new Vector2(0f, 1f)` khớp với `"So Close!"` / `"Not Quite!"`, giữ nguyên độ nghiêng `-2.5°` và màu chữ vàng `#FFE44D`.
3. **`U-196` (UX vòng 9 — `Screens.cs:2197,2284` & `Overlays.cs:2503`):**
   - Trước: ở `uxtour/21-shop-middle.jpg` (ví `700`), `Booster Bundle 950` thành nút nâu vàng (`ui-btn-gold-rect` giảm sáng) còn `Wrecking Ball 900` / `Safety Net 750` vẫn xanh lá sáng (`ui-btn-green-rect` × `0.76,0.80,0.85`) dễ nhầm với nút mua được ngay (`$7.99`).
   - Sau: khi `!afford`, cả `Booster Bundle`, 3 dòng `Boosters` trong Shop, và nút mua xu của `Overlays.GetMore` đều dùng **chung một kiểu nút thiếu xu**: sprite `"ui-btn-teal-rect"` (cùng kích thước `720×248` & 9-slice `64,64,64,64` như `ui-btn-green-rect`, `0` `.meta` mới) nhuộm xanh-thép dịu `Color(0.58f, 0.60f, 0.82f, 1f)` + số giá trắng `#FFFFFF` viền xanh đậm `#1E3148` + viên `"Need N"` đồng bộ `"ui-pill-ice"` (tách hẳn nút xanh lá/vàng đủ điều kiện mua và nút xám khoá `"Lv.N"`, giữ nguyên luồng bấm mở `Overlays.CoinShortage` của `U-145`).
- **Kiểm tra biên dịch offline:** Unity `6000.7.0f1` Roslyn `csc.dll` (`-nostdlib+`, `469` refs) biên dịch toàn bộ `25/25` tệp `Assets/Scripts/*.cs` → **`SCRIPTS TYPECHECK OK (25 files)`** (`0` lỗi, `0` warning).

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte. Chép `run/` của `U-199` (nếu có) từ `.wt/gemini/unity/.loop/run/` sang thư mục chính.
2. **Kiểm chứng `U-139` & `U-196` trong Unity (`Quality = 2`, `1320×2868`):**
   - **`U-139`:** mở màn `OOPS!` trên `L19` (bệnh viện) & `L15` (trường học), chụp kiểm chứng `"OOPS!"` canh giữa dải đỏ (`|dx| < 2 px`).
   - **`U-196`:** mở Shop với ví `700` (L19+) & `Overlays.GetMore` khi thiếu xu → chụp kiểm chứng `Booster Bundle 950`, `Wrecking Ball 900`, `Safety Net 750`, `GetMore` đều dùng chung 1 kiểu nút xanh-thép dịu + `"Need N"` (khác hẳn nút xanh `$7.99` và nút xám `Lv.31`), bấm vẫn mở `Overlays.CoinShortage`; kiểm thêm ví đủ xu (`5000`) vẫn xanh/vàng sáng bình thường; chạy `iap.cs`.
3. **Bàn giao:** cập nhật `QUEUE.md` (`U-199` Bước 1, `U-139`, `U-196`), ghi `NEEDS_REVIEW.md` cho `U-199` mockup, ghi report ngắn + ảnh `≤ 1 MB`, cập nhật `handoff.md`, khôi phục save gốc, thoát Play Mode, commit & `relay.sh gemini-done`.
- **Việc kế tiếp cho đợt PREP sau:** (1) `U-200` bản vẽ P2 `U39 Block Party` sau khi `U39/1-GD-SPEC.md` đạt `cg-good`; (2) `U-204` gắn `Hud.FlyCoin` (`trackHudFx`) vào `Hud.root` để hết đồng xu lẻ đè chữ `CLEARED!` ở `0.3 s` (`test-20261223-0305.md` §3).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 03:03 (Hoàn tất kiểm chứng Unity, tinh chỉnh & bàn giao trọn **`3/3` mã U** đã gộp từ `wt-gemini`: **`U-200`** bản vẽ P2 `U37`/`U38` `gate0 32/32 ĐẠT` + **`U-204(a)(b)`** UX vòng 10 cân bằng 2 nút Win `172×68` & xu uốn mép phải sạch + **`U-201(b)`** UX vòng 10 `"+N%"` nổi sạch dưới thanh `%` & `notchGlow` tròn mềm; L1–L5 P+B `5/5 WIN Đ1`, `0` lỗi Console, save khôi phục nguyên vẹn)

- **`U-200`:** `python3 unity/tools/gate0.py all` đạt **`32/32 màn đạt`** trên `ws-unity` (đủ `U37 Office Row` & `U38 Braced Tower`, tuân `U-211` & toạ độ `U38 v2 §9`).
- **`U-204(a)(b)` (`Overlays.cs`):** kiểm trên `L37` (`1080×1920`), `L38` (`1320×2868`), `L04` (`rm=true`) xác nhận 2 nút luôn `(172, 68)` đều nhau; sau kiểm mắt vòng 1 đã đẩy thêm `ctrl.x` (`+36..+76`) và hạ `ctrl.y` (`Lerp 0.24`) để mọi đồng xu bay gọn hoàn toàn ngoài mép phải dòng `"% Down · N TNT Left"` và `"CLEARED!"` (`ovClr = 0`).
- **`U-201(b)` (`Hud.cs`):** kiểm trên `L09` Ball (`rm=false`/`true`), `L20` Sky Strike, và `L01` `85%`; sau kiểm mắt vòng 1 đã hạ đỉnh bay `"+N%"` từ `y = +2 → -18` để chữ `"+N%"` vàng tách rõ ngay dưới chữ `"%` trắng trên thanh (`y = -23.8` trên `L20` Sky Strike); `fxLayers.Count = 0` khi thoát `L09` giữa cú vung; `notchGlow` xác nhận dùng `ui-glow-round-soft` (`44×44`).
- **Hồi quy & trạng thái:** `L01–L05` P+B `5/5 WIN Đ1` (`97.7 / 98.7 / 99.6 / 100.0 / 99.1 %`), `SAVE_RESTORED = True` (`1475 bytes`), `0` lỗi / `0` warning Console, đã thoát Play Mode, nén 7 ảnh `≤ 300 KB` tại `unity/mac-shots/u204-u201-ux10/`, báo cáo `reports/research-20261223-u200-u204-u201-ux10.md`, cập nhật `QUEUE.md` & `handoff.md`.

---

# notes-gemini — PREP 2026-12-23 03:18 (`wt-gemini`, chuẩn bị **`U-199` Bước 1 — Mockup HUD 4 Booster quanh nút BLAST & Popup Trước Màn Pre-Level Boosters**, `0` đổi code/asset runtime, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`, `0` Unity MCP)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: cd466982` (Claude đang chấm lượt build `U-204`/`U-201`/`U-200` của Gemini), `last_good_tag: cg-good-20261223-015648-27824-21956` (`03708809`, đã là tổ tiên của `wt-gemini`). KHÔNG merge `ws-unity` khi đang có commit chờ chấm.
- Chỉ tạo tệp mới thuần mockup & báo cáo nghiên cứu cho `U-199` Bước 1 (`ready` trong QUEUE), không đụng bất kỳ tệp `.cs` hay `Assets/` nào → `0` xung đột khi `cd466982` PASS và gộp `wt-gemini`.

## 2. Chi tiết đã chuẩn bị cho `U-199` Bước 1
- **3 bảng ảnh công khai ẩn danh (`unity/mac-shots/u199-demo/`, `290–598 KB ≤ 1 MB`, `0` tên/ảnh đối thủ, đã kiểm mắt 100 % sạch dấu tiếng Việt & `0` đè chữ):**
  1. `01-hud-4boosters-states.jpg` (`598 KB`): đối chiếu HUD hiện tại (`L33` dock rộng 76 % W → 3 nút chồng lên `69 % H`) vs **PA-A (khuyên dùng)** trên `L14 Hard` (2 mở + 2 khoá vàng `Lv.19`/`Lv.31`) & `L33` (đủ 4 nút & 4 trạng thái live, hạ chiều cao booster xuống `76.8 % H`, `0` che 2 nhà xanh) vs **PA-B** (`TNT` thẻ vuông góc trên-trái dưới thanh `%`).
  2. `02-prelevel-popup-boosters.jpg` (`427 KB`): giữ nguyên khung Mẫu D v2 (`U-128`), tách riêng **Pre-Level Boosters** trong khay `Select Boosters:` — **PA1 (2 ô sẵn có, khuyên dùng: `+3 TNT` & `Auto Shield`)** trên `L20 Boss` & `L14 Hard` vs **PA2 (3 ô mở rộng)**. Đã chọn hiện đủ cả `✓` xanh lẫn số tồn (khắc phục UX vòng 8).
  3. `03-closeup-200pct-and-anatomy.jpg` (`290 KB`): Zoom `200 %` bộ 4 nút tròn booster (`+3 TNT`, `Safety Net`, `Wrecking Ball`, `Sky Strike` dùng icon `v2/v3` mới nhất + viền men vàng đồ chơi mềm đồng bộ `U-128`), đủ 5 trạng thái (`Owned`/`Active -1`/`Watch Ad ▶ +1`/`Buy +`/`Golden Lock Lv.N`), và bảng số đo `1320×2868` (`66 pt ≥ 44 pt HIG`).
- **Ảnh đối chiếu trực tiếp với Đối thủ A (gitignore nội bộ, KHÔNG commit):** `.wt/gemini/unity/.loop/run/u199-compare/compare-u199-vs-competitorA.jpg` (`732 KB`).
- **Báo cáo ẩn danh công khai (`0` tên/URL đối thủ):** `unity/.loop/reports/research-20261223-u199-boosters.md` kèm 3 câu hỏi chốt nhanh cho Khai (PA-A vs PA-B, PA1 vs PA2, nút thứ 4 `+3 TNT` chờ Claude khớp logic/giá).

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `read_console` (`0` lỗi, `0` `.meta` mới vì không sửa `Assets/`).
2. **Chép ảnh đối chiếu gitignore sang thư mục chính:** chép `.wt/gemini/unity/.loop/run/u199-compare/` → `/Users/khaile/cb-unity/unity/.loop/run/u199-compare/` để Khai mở xem trực tiếp cạnh Đối thủ A.
3. **Cập nhật hồ sơ duyệt cho Khai:** cập nhật `U-199` trong `QUEUE.md` (ghi rõ Gemini xong phần mockup Bước 1, chờ Claude đề xuất danh sách/giá & Khai chọn PA-A/PA-B + PA1/PA2), ghi 1 dòng gọn vào `NEEDS_REVIEW.md` kèm đường dẫn 3 ảnh công khai + `run/u199-compare/compare-u199-vs-competitorA.jpg`.

---

# notes-gemini — bổ sung PREP 2026-12-23 02:12 (`wt-gemini`, nâng trọn gói lên **`3/3` mã U = trần 3**: `U-200` + `U-204` + **`U-201(b)`** UX vòng 10 số `"+N%"` bay lên thanh `%` & `notchGlow` tròn mềm trong `Hud.cs`; Roslyn `SCRIPTS TYPECHECK OK` `0` lỗi/`0` warning, `gate0.py all = 32/32 ĐẠT`, `0` `.meta` mới, `0` Unity MCP — DỪNG PREP chờ gộp)

## Bổ sung thứ 3 (`U-201(b)` — phần nhìn `Hud.cs`, `0` đổi gameplay/logic)
- **Số `"+N%"` bay lên thanh tiến độ khi Booster gây hư hại (`Hud.Meter` / `SpawnBoosterPctPop` / `BoosterPctPopRun`):**
  - Theo dõi `boosterDeltaRefPct` (đồng bộ theo `UI.PctInt(pct)` khi `phase != Game.Phase.Booster` và reset trong `Build()`); khi đang ở `Game.Phase.Booster` và `%` tăng `≥ 1` (tiết chế `≥ 0.26 s`/lần chống lặp chữ), sinh nhãn `"+N%"` vàng-trắng viền đậm (`18 pt`, `raycastTarget = false`) ngay dưới thanh `meter`, bay mượt từ `y = -46 → +2` vào đúng chữ `%` trong `0.56 s` (bật `Save.D.rm` thì đứng yên `0.45 s` không dịch chuyển rồi tự huỷ).
  - Đăng ký đầy đủ vào `fxLayers` & `fxCoros` để `ClearFx()` / `Teardown()` dọn sạch `0` rò rỉ khi thoát màn giữa cú vung.
- **Đổi `notchGlow` (vòng loé mốc `85%`, `Hud.cs:677`) sang `"ui-glow-round-soft"`** thay cho `"ui-glow-red-soft"` để quầng sáng xanh lá khi vượt mốc `85%` tròn mềm, hết cạnh hộp.
- **Kiểm chứng ở lượt `GO ROLE=build` kế tiếp (bổ sung mục 2b):** bật Wrecking Ball (`L09`/`L20`) & Sky Strike (`L20`), chụp khung lúc booster vừa chạm (`t = 0.08–0.35 s`) xác nhận chữ `"+N%"` bay rõ vào thanh `%` (cả `rm=false` & `rm=true` tĩnh sạch), thoát màn giữa cú vung `fxLayers = 0`, rồi cập nhật `QUEUE.md` (`U-200`, `U-204`, `U-201`) & `handoff.md`.

---

# notes-gemini — cập nhật PREP 2026-12-23 02:08 (`wt-gemini`, đã đồng bộ fast-forward `cg-good-20261223-015648-27824-21956` `03708809`, chuẩn bị **`2/3` mã U ≤ trần 3**: **`U-200`** trọn bộ bản vẽ kiến trúc P2 + `2-ART.md` cho `U37 Office Row` & `U38 Braced Tower` (`gate0.py all = 32/32 ĐẠT`, mọi PNG `118–431 KB ≤ 1 MB`, tuân thủ `U-211` & toạ độ `U38 v2 §9`) + **`U-204`** tinh chỉnh UX vòng 10 #4 & #12 trong `Overlays.cs`; Roslyn `SCRIPTS TYPECHECK OK` `0` lỗi/`0` warning, `0` `.meta` mới, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`, `0` Unity MCP)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261223-015648-27824-21956` (`03708809`, Claude chấm PASS bản sửa FAIL `U-204` + `U-205`). Đã fast-forward merge `cg-good-20261223-015648-27824-21956` vào `wt-gemini` (`0` xung đột, KHÔNG merge `ws-unity` trực tiếp).
- Cố ý **không chạm** `QUEUE.md`, `handoff.md`, `NEEDS_REVIEW.md`, `DAILY.md` hay tệp ngoài vùng art để gộp sạch `0` xung đột ở lượt `GO ROLE=build`.

## 2. Chi tiết 2 việc đã chuẩn bị trong `wt-gemini` (`2/3` mã U)
1. **`U-200` — Hồ sơ bản vẽ kiến trúc P2 (`3` PA + concept + mặt đứng + mặt bằng + `2-ART.md`) cho `U37 Office Row` & `U38 Braced Tower` (`unity/levels-gd/U37/` & `unity/levels-gd/U38/`):**
   - Khớp yêu cầu `U37/1-GD-SPEC.md` §3, `U38/1-GD-SPEC.md` §3 & **§9 v2 (PREP 150)**, `QUEUE.md` `U-200`, **luật tầng trệt `U-211`** (Khai 22/12 23h — không lạm dụng 4 cột trần trơ), **cổng `U-216`**, và **Gate 10** (đổi hẳn mặt đứng khỏi L21/L22/L24/L29).
   - **`U37 Office Row` (6 PNG `118–402 KB` + `2-ART.md`, chọn PA1 `20/20`):** tháp văn phòng bê tông lưới lam sâu `64 m` + mái buồm cong + tầng trệt sảnh kính có tường hông trái & 2 trụ bê tông chịu lực lộ rõ mặt `+x` (`3+3 TNT`) + dãy domino 3 khối văn phòng thấp dần `30 / 26 / 22 m` màu travertine / xám lam / xanh xô thơm có tầng trệt cửa hàng đặc-kính (`P.gwall`).
   - **`U38 Braced Tower` (6 PNG `124–431 KB` + `2-ART.md`, chọn PA1 `20/20`):** tháp kính xanh biển sẫm `66 m` giằng chữ X thép xám-than (`ftnt = 11`) + 1 trụ bê tông cốp pha sáng đơn độc mặt `+x` (`×4 TNT`) + khối giao dịch `H` (`26 m`, đá kem-đồng cửa băng) + khách sạn `K` (`32 m`, ban công đất nung-kem, tách khe `11.5 m` theo toạ độ v2 §9 `T(−7, 7.5)`, `H(7.5, 7.5)`, `K(5, −12)`, Pad `r = 18 m`, tầng trệt `P.gwall` chuẩn `U-211`).
   - Kiểm tra tự động & bằng mắt: `unity/tools/gate0.py all` đạt **`32/32 màn đạt`** (`0` thiếu, `0` cảnh báo `> 1 MB`); đã kiểm mắt trực tiếp toàn bộ phối cảnh diorama, mặt đứng và mặt bằng (`0` chữ chồng lấn, `0` lỗi dấu/ký tự trống, `0` tên/ảnh đối thủ).
2. **`U-204` (bổ sung UX vòng 10 `ux-20261223-0100.md` #4 & #12 — chỉ phần nhìn `Overlays.cs`, `0` đổi logic/economy/tên node):**
   - **`U-204(b)` (`FlyCoinsRoutine`):** hạ nhẹ đỉnh nảy tản đống xu (`pilePos.y ∈ [-28, -4]`, `hopHeight ∈ [22, 38]`) và uốn đường cong Bezier của mọi đồng xu bay về ví góc trên-phải vòng theo **mép phải** (`ctrl.x = Max(pilePos.x, p1.x) + [14..64]`) để xu bay mượt về ví mà **không che dòng `"99% Down · 13 TNT Left"` hay chữ `"CLEARED!"`**.
   - **`U-204(a)` (`footRow` / `WinSequenceRoutine`):** gắn `LayoutElement` cố định `minWidth = preferredWidth = 172`, `minHeight = preferredHeight = 68` cho cả `claimWrap` lẫn `nextBtn`, đồng thời rút độ trễ pop-in của `nextBtn` sát `claimWrap` (`0.22` vs `0.28` thay vì `0.26` vs `0.42`) để hai nút luôn cân bằng `172×68` ngay khi vào màn thắng.
   - Kiểm biên dịch toàn bộ `25/25` tệp `Assets/Scripts/*.cs` bằng Unity `6000.7.0f1` Roslyn `csc.dll`: **`SCRIPTS TYPECHECK OK`** (`0` lỗi, `0` warning). `0` tệp `.meta` mới.

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng `U-204(a)(b)` trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chạy Win ở `L04` Normal & `L14` Hard (`rm=false` & `rm=true`): chụp khung lúc xu đang bay (`t = 0.45–0.95 s`) xác nhận quỹ đạo xu lượn sạch theo mép phải (**0 xu che dòng `"% Down · N TNT Left"`**), và chụp khung lúc `footRow` vào (`t = 0.25–0.55 s`) xác nhận nút `+N More` & `Next Level` cân đều `172×68` (không co nhỏ `1/3`).
3. **Bàn giao & hồi quy:** chạy `gate0.py all` xác nhận `32/32 ĐẠT` trên `ws-unity`, hồi quy nhanh `L01–L05` P+B `5/5`, cập nhật `QUEUE.md` (`U-200` ghi chú đã có 3 PA + `2-ART.md` cho `U37` & `U38` đạt `gate0`; `U-204` bổ sung UX vòng 10) & `handoff.md`, thoát Play Mode, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 01:55 (Hoàn tất import `.meta`, kiểm chứng Unity & bàn giao sạch bản sửa FAIL **`U-204`** + **`U-205`** cùng trọn bộ chuẩn bị **`U-213`** / **`U-214`** / **`U-215`** / **`U-219`**; `texture_audit_bad = 0`, `badShaders = 0`, L1–L5 `5/5 WIN Đ1`, L11 mù `3/3 WIN`, `uxtour 27/27 DONE`, `0` lỗi Console)

- **`U-204` (`8ffaaaed` + commit bàn giao):** đã `refresh_unity` + `ForceUpdate` reimport `ui-glow-round-soft.png` đạt chuẩn `ASTC_4x4` (`texture_audit_bad = 0`) và commit ngay `.meta` (`8ffaaaed`). Kiểm chứng trực tiếp trong Unity Play Mode `Quality = 2` ở cả `1080×1920` và `1320×2868`: `L04` (`0.3/1.8/3.2 s` & `rm=true`), `L14` Hard (`0.3/1.5/2.8 s`), `L20` Boss — xác nhận bằng mắt **0 khối vuông pháo hoa, 0 cạnh đứng/hộp sau đống xu & 3 sao**, `renderMs = 1.87–3.28 ms`, `leak = 0`, `NEXT` bấm được ngay; xuất 3 GIF `< 720 KB` tại `unity/mac-shots/u204/` (`win-L04-normal.gif`, `win-L14-hard.gif`, `win-L20-boss.gif`) + bản đặt cạnh Đối thủ A tại `unity/.loop/run/u204-compare/compare-win-vs-competitorA.jpg`.
- **`U-205`:** chụp đối chiếu sạch `L09`/`L10`/`L11` (`unity/mac-shots/u205/compare-L09-L10-L11.jpg`), `L11` khung Plan PASS (`x 0.132–0.851`, `y 0.173–0.866`), kiểm mắt `L11-dust-settle` xác nhận `Fx.cs` `MatClass.Stone` hết sạch cụm bụi đỏ hồng, `L11` plan `94.1 %` & `3/3` lượt chơi mù WIN (`100/100/99.1 %`).
- **`U-213`, `U-214`, `U-215`, `U-219` (`0` đổi code runtime):** đã chép đủ 3 thư mục gitignore từ `.wt/gemini/unity/.loop/run/` sang thư mục chính (`rd-competitors/text-audit/`, `audio-u214-u215/`, `store-m6/`), cập nhật `QUEUE.md`, `NEEDS_REVIEW.md` và `handoff.md` (kèm đặc tả nối 1-lượt cho Claude ở `U-214`/`U-215`).
- **Hồi quy & trạng thái:** `L01–L05` P+B `5/5 WIN Đ1` (`97.1 / 100 / 100 / 100 / 100 %`), `uxtour.cs` `27/27 DONE` (`61 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console; kiểm mắt `10-win-a`/`11-win-b`/`12b-win-d` sạch đẹp), đã thoát Play Mode và giữ Unity ở Edit Mode sạch.

---

# notes-gemini — cập nhật PREP 2026-12-23 01:08 (`wt-gemini`, trên `cg-good-20261223-002712-27824-17476`, **SỬA TRỌN LỖI FAIL `test-20261223-0056.md`** cho gói **`3/3` mã U (`U-204` + `U-205` + `U-213`)**: thêm `ui-glow-round-soft.png` `256×256` tròn mượt `edge_max=0` + `CityBlastAssetPipeline.cs` `ASTC_4x4`, đổi toàn bộ 4 điểm `Overlays.cs` khỏi `ui-glow-red-soft`/`UI.Rect`, sửa bụi gạch đỏ L11 sang bụi đá `MatClass.Stone` trong `Fx.cs`; Roslyn `SCRIPTS TYPECHECK OK` & `EDITOR TYPECHECK OK` `0` lỗi/`0` warning, `0` Unity MCP — DỪNG PREP chờ gộp)

## 0. Sửa lỗi FAIL từ `test-20261223-0056.md` (`b4e7dd65` bị revert về `cg-good-20261223-002712-27824-17476`)
- **Nguyên nhân FAIL (`U-204`):** `ui-glow-red-soft` là quầng nút viên thuốc `256×128` (alpha phẳng 219 gần hết bề ngang), nên kéo vào lõi pháo hoa (`bfwG`), quầng xu (`coinHalo`), quầng sao (`stGlow`) tạo thành khối vuông/chữ nhật có cạnh thẳng; còn `WinTitleSheen` dùng `UI.Rect` cạnh cứng. Ngoài ra, Claude ghi chú L11 sau sập còn cụm bụi tròn màu đỏ hồng (do `Fx.Classify(Member m)` vẫn phân loại `g7uCsCore`/`bk` của L11 là `MatClass.Brick` dù `CityBackdrop.cs` đã đổi L11 sang đá xám-xanh & kem).
- **Đã sửa sạch trong `wt-gemini`:**
  1. **`Assets/Resources/UI/ui-glow-round-soft.png` (`256×256`, `16 KB`, RGB trắng `255,255,255`):** hàm giảm bán kính tròn mượt `alpha = (1 - (r/0.94)^2)^2.3`, **alpha = `0` tuyệt đối từ `r ≥ 0.94` (`edge_max = 0`)** → không bao giờ xuất hiện cạnh hộp ở bất kỳ kích thước nào. Đã thêm `"ui-glow-round-soft"` vào `ShouldUseAstc4x4ForUI` trong `Assets/Editor/CityBlastAssetPipeline.cs`.
  2. **`Assets/Scripts/Overlays.cs` (`U-204`, 4 điểm Win screen):**
     - `SpawnOneFireworkBurst` (`bfwG`): đổi sang `"ui-glow-round-soft"` (`preserveAspect = true`, `gSz = 86–118`, `alpha = 0.72`) → lõi pháo hoa tròn sáng mềm, hết hẳn khối vuông.
     - `WinCoinAura.Build` (`coinHalo`): đổi sang `"ui-glow-round-soft"` (`hSz × 0.88`, `alpha = 0.48–0.72` / `rm = 0.56`) → quầng vàng tròn mềm sau đống xu, hết hẳn cạnh đứng.
     - `stGlow` (sau 3 ngôi sao `celebStars`): đổi sang `"ui-glow-round-soft"` (`preserveAspect = true`, `2.15×`, `alpha = 0.58`) → quầng sao tròn mềm.
     - `WinTitleSheen`: đổi `UI.Rect` sang `"ui-glow-round-soft"` (`82×156`, xoay `-20°`, trong `RectMask2D`) → vệt sáng chéo mượt 2 mép.
  3. **`Assets/Scripts/Fx.cs` (`U-205` bụi L11):** thêm nhánh `slot == 11 && Clock` (`g7uCsCore`/`bk`/`bkw`/`a1mdB`) → `MatClass.Stone` trong `Classify(Member m)` (giống L18/L20) để bụi/mảnh L11 dùng tông bụi đá kem đồng bộ bảng màu mới, hết cụm bụi đỏ hồng.
- **Kiểm tra trước gộp:** Roslyn Unity `6000.7.0f1` `csc.dll` biên dịch trọn `Assets/Scripts/*.cs` (`SCRIPTS TYPECHECK OK`) và `Assets/Editor/CityBlastAssetPipeline.cs` (`EDITOR TYPECHECK OK`), **`0` lỗi, `0` warning**. Đã kiểm mắt trực tiếp PNG & bản phối nền tối: tròn mượt hoàn toàn, `0` cạnh hộp.
- **Checklist bổ sung cho lượt `GO ROLE=build` kế tiếp (QUAN TRỌNG):**
  1. **Trong 10 phút đầu:** `refresh_unity` → kiểm `AuditMobileTextureSettings` xác nhận `ui-glow-round-soft.png` import chuẩn `Sprite (2D and UI)` + `ASTC_4x4` (`bad = 0`) → **commit ngay `ui-glow-round-soft.png.meta`!**
  2. **Chụp kiểm chứng đích danh các khung Claude báo FAIL (`test-20261223-0056.md`):** (a) `L04` Win (`02`/`04`/`07` `rm=true`): xác nhận quầng sau xu & sao tròn mềm, **0 cạnh đứng/hộp**; (b) `L14` Win (`05` lúc `0.3 s`) & `L11` Win (`12`): xác nhận lõi pháo hoa tròn mềm, **0 khối vuông**; (c) `L11` sập & kết quả (`11`/`12`): xác nhận bụi đống đổ nát là **bụi đá kem/xám, 0 cụm đỏ hồng**!

---

# notes-gemini — cập nhật PREP 2026-12-23 01:12 (`wt-gemini`, đã đồng bộ `cg-good-20261223-002712-27824-17476` `6f555b13`, chuẩn bị trọn **`3/3` mã U `ready` ≤ trần 3**: **`U-214`** nhạc nền *The Blueprint Plot* lặp liền mạch `-20.0/-22.5 LUFS` + backup cũ + 2 demo 20 s + **`U-215`** bộ 9 SFX Khai chọn chuẩn hoá `≤ -1.0 dBTP` + 2 phương án A/B Wrecking Ball mới + 2 clip nghe thử L3 & nhà xanh + đặc tả nối Claude + **`U-219`** trọn bộ chuẩn bị Soft Launch M6 gồm checklist, ATT/Privacy/Age Rating, ASO copy, kịch bản video 24 s & 6 ảnh Store `1320×2868` RGB24 dùng 100 % ảnh game thật; `0` chạm code `.cs`/`QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md` → `0` xung đột với `b4e7dd65`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: b4e7dd65` (Claude đang chấm lượt build `U-204`/`U-205`/`U-213` của Gemini), `last_good_tag: cg-good-20261223-002712-27824-17476` (`6f555b13`). Đã `git merge cg-good-20261223-002712-27824-17476` vào `wt-gemini` (gỡ gọn 1 xung đột `notes-gemini.md`; KHÔNG merge `ws-unity` trực tiếp).
- Cố ý **không đụng** `Overlays.cs`, `CityBackdrop.cs`, `Fx.cs`, `Hud.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `NEEDS_REVIEW.md` để đảm bảo gộp sạch `0` xung đột dù `b4e7dd65` PASS hay FAIL.
- Lưu ý vùng file `relay.sh:61`: `Assets/Resources/Audio/`, `AudioMan.cs`, `Game.cs` nằm ngoài vùng ghi của Gemini (giống tiền lệ `U-85c`), nên toàn bộ WAV/demo đã xử lý xong đặt trong `run/audio-u214-u215/` kèm đặc tả nối 1-lượt cho Claude; `0` tệp vi phạm vùng file.

## 2. Chi tiết 3 việc đã chuẩn bị trong `wt-gemini` (`3/3` mã U `ready`)
1. **`U-214` — Nhạc nền mới *The Blueprint Plot* (`reports/research-20261223-u214-u215.md` §1, `run/audio-u214-u215/u214/`):**
   - Backup `menu.mp3` & `play.mp3` cũ tại `backup-old/`.
   - Xử lý lặp liền mạch đúng 60 ô nhịp (`165.0480 s`, cắt đệm MP3 đầu `0.0198 s`, gập đuôi vang `1.60 s`, bước nhảy mối nối `0.000000`): **`menu.wav`** (`-20.00 LUFS`, `-3.88 dBTP`) và **`play.wav`** (`-22.50 LUFS`, `-6.38 dBTP`, nhỏ hơn menu `2.5 dB` cho thoáng tiếng nổ). Khuyến nghị Claude chỉ cần 1 tệp `menu.wav` + hệ số `0.75f` cho `"play"` trong `AudioMan.cs` để tiết kiệm 14.6 MB git.
   - Bản nghe thử cho Khai: `demo-menu-20s.m4a` (có mối nối lặp tại `t = 10 s`) và `demo-play-20s.m4a` (có duck `0.25×` + chuỗi TNT + Timber + Win).
2. **`U-215` — Bộ 9 SFX Khai chọn + 2 phương án A/B Wrecking Ball (`reports/research-20261223-u214-u215.md` §2–3, `run/audio-u214-u215/u215/`):**
   - Chuẩn hoá đủ 9 clip Khai chọn (`sfx-ready/sx_*.wav`, 44.1 kHz 16-bit Mono, tổng `798.6 KB`, `TP ≤ -1.17 dBTP`, `0` clipping): `sx_brick`, `sx_brick_break`, `sx_rc_break`, `sx_wood_knock`, `sx_boom_follow` (`1.77 s`), `sx_stack_boom`, `sx_pass_cleared`, `sx_combo_chime`, `sx_oops_bell`.
   - Tổng hợp mới 2 mẫu A/B Wrecking Ball sắt rèn nặng (`ball-ab/`): **PA-A** (`ball_impact_a.m4a`, `-18.83 LUFS`, `-1.06 dBTP` — trầm lì + vỡ gạch/bê tông) vs **PA-B** (`ball_impact_b.m4a`, `-18.52 LUFS`, `-1.01 dBTP` — giật xích + ngân thép đúc rõ trên loa điện thoại) + `demo-ball-A-then-B.m4a`.
   - 2 bản nghe thử theo đúng yêu cầu (`demos/`): `demo-L03-collapse.m4a` (`12 s`) và `demo-keep-oops.m4a` (`10.5 s`), kèm bảng ánh xạ cũ → mới (gồm bỏ `beep`/`crane`/`pigeon`, bỏ `steel_clang` & mảnh chạm nhà xanh, giữ nguyên các âm Khai giữ).
3. **`U-219` — Bộ chuẩn bị Soft Launch M6 (`reports/research-20261223-u219-softlaunch.md`, `run/store-m6/`, `unity/mac-shots/u219-store/01-store-strip-6x.jpg`):**
   - Đủ 4 tài liệu nháp trong `run/store-m6/`: `00-softlaunch-checklist.md` (iOS + Android + 9 mục chỉ Khai làm), `01-att-and-privacy-policy.md` (tiền-ATT + `Info.plist` + Privacy Policy tiếng Anh sẵn đăng + Nutrition Labels + Age Rating `9+`), `02-store-copy.md` (ASO Name/Subtitle/Promo/Keywords/Description ngắn), `03-video-preview-storyboard.md` (24 s dọc 6 nhịp khớp `U-214`/`U-215`).
   - Đủ **6 ảnh dọc `1320×2868` 8-bit RGB24 không alpha** (`run/store-m6/screenshots/01..06-*.png`) dùng 100 % ảnh Unity thật mới nhất, đã kiểm mắt sạch 100 % không đè HUD/nút trên bản xem nhanh công khai `unity/mac-shots/u219-store/01-store-strip-6x.jpg` (`456 KB < 1 MB`, `0` tên/ảnh đối thủ).

## 3. Checklist ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `read_console` (0 lỗi), chép 2 thư mục gitignored từ `.wt/gemini/unity/.loop/run/` sang `/Users/khaile/cb-unity/unity/.loop/run/`:
   - `audio-u214-u215/` (cho Khai nghe `u214/demo-*.m4a`, `u215/demos/*.m4a`, `u215/ball-ab/demo-ball-A-then-B.m4a` và cho Claude chép `u214/menu.wav` + `u215/sfx-ready/sx_*.wav` vào `Assets/Resources/Audio/`).
   - `store-m6/` (trọn bộ checklist, ATT/privacy, store copy, storyboard & 6 PNG `1320×2868`).
2. **Cập nhật hồ sơ bàn giao (`QUEUE.md`, `NEEDS_REVIEW.md`, `handoff.md`):**
   - `U-214` & `U-215` → `chờ Claude nối Resources/Audio + AudioMan/Game (theo reports/research-20261223-u214-u215.md) & chờ Khai nghe demo + chọn Ball A/B` (vì `relay.sh:61` khoá `Resources/Audio/` và `AudioMan.cs`/`Game.cs` ngoài quyền Gemini).
   - `U-219` → `done (phần chuẩn bị trong run/store-m6/, phần tài khoản/App Store Connect ghi NEEDS_REVIEW cho Khai)`.
   - Ghi các mục Khai cần làm/nghe vào `NEEDS_REVIEW.md`: (a) nghe demo `U-214`/`U-215` & chọn Wrecking Ball **PA-A** hay **PA-B**; (b) danh sách 5 việc tài khoản/App Store Connect của `U-219` + xem bộ 6 ảnh Store `mac-shots/u219-store/01-store-strip-6x.jpg`.
   - Nếu trong lượt `GO` có bổ sung từ **UX vòng 10** (`U-204` nút Next L37 co nhỏ & xu bay che dòng số L38; `U-201` số `"+N %"` bay lên thanh), xử lý nốt phần art (chỉ khi `b4e7dd65` đã PASS và còn dung lượng ≤ 3 mã U).

---

# notes-gemini — cập nhật PREP 2026-12-23 00:35 (`wt-gemini`, đã đồng bộ `cg-good-20261222-231356-27824-12798` `36c79575`, chuẩn bị trọn **`3/3` mã U `ready` ≤ trần 3**: **`U-204`** màn thắng & xu đa lớp không trùng hiệu ứng xoay trong `Overlays.cs` + **`U-205`** đổi bảng màu `L11 Clock Spire` đá xám-xanh/kem & mái đồng xanh lá trong `CityBackdrop.cs` + rà bảng màu `L6–L13` + **`U-213`** Bước 1–2 rà soát chữ toàn game theo Đối thủ A & mockup trước/sau; Roslyn `SCRIPTS TYPECHECK OK` `0` lỗi/`0` warning, `0` chạm `Fx.cs`/`UIKit.cs`/`Hud.cs`/`QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md` → `0` xung đột với `2f6b0c24`, `0` Unity MCP — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: 2f6b0c24` (Claude đang chấm lượt build `U-128` + `U-201` của Gemini), `last_good_tag: cg-good-20261222-231356-27824-12798` (`36c79575`). Đã `git merge cg-good-20261222-231356-27824-12798` vào `wt-gemini` (`0` xung đột; KHÔNG merge `ws-unity` trực tiếp).
- Cố ý **không đụng** `Fx.cs`, `UIKit.cs`, `Hud.cs`, `TntXray.shader`, `QUEUE.md`, `handoff.md`, `NEEDS_REVIEW.md` để đảm bảo gộp sạch `0` xung đột khi `2f6b0c24` PASS.
- Kiểm biên dịch toàn bộ `Assets/Scripts/*.cs` bằng Unity `6000.7.0f1` Roslyn `csc.dll`: **`SCRIPTS TYPECHECK OK`** (`0` lỗi, `0` warning). `0` tệp `.meta` mới cần sinh trong `Assets/`.

## 2. Chi tiết 3 việc đã chuẩn bị trong `wt-gemini` (`3/3` mã U)
1. **`U-204` — Màn thắng & xu đa lớp (`Overlays.cs` ONLY, 0 đổi logic/economy/tên node):**
   - **Chẩn đoán vì sao Khai chỉ thấy 1 kiểu hạt xoay trên TestFlight 103 (`Save.D.rm` mặc định = `false`, không phải do tắt RM):**
     1. **Trùng nguyên hiệu ứng:** cả `stampRays` (`Overlays.cs:261`) sau `CLEARED!` lẫn `rays` (`Overlays.cs:379`) sau đống xu đều gắn y hệt `"fx-sunburst-rays"` + `SlowSpin`.
     2. **Confetti rơi hụt & chết sau 2.15 s:** `SpawnLayeredConfetti` cũ có `vy = 120..290`, `grav = -380`, `dur = 1.45 s` nên tổng rơi xuống chỉ `90–260 pt` (kẹt sau dải `CLEARED!`) rồi biến mất sạch trước khi người chơi nhìn Phase 2.
     3. **Pháo hoa quá bé (`6×6 pt`, `0.72 s`) & tắt ngay trong Phase 1** khi màn mới mờ vào (`dim 0.16→0.44`).
     4. **Xu bay thẳng ngay từ `0.16 s`** khi đống xu còn đang scale từ `0`, chưa nảy tản thành đống rồi mới bay cong về ví; và `WinPulseGlow.Update()` ghi đè `localScale` ngay khung 1 làm mất nhịp vào lần lượt của nút `×2`.
   - **Sửa trọn bộ trong `Overlays.cs`:**
     - **Chữ `CLEARED!`:** giữ vầng tia xoay riêng cho tiêu đề + dập từng chữ co giãn + thêm vệt sáng lấp lánh chạy chéo qua chữ (`WinTitleSheen`, chu kỳ `2.65 s`, có `RectMask2D`).
     - **Sao nảy theo kết quả (`celebStars`):** 1–3 ngôi sao vàng nảy lần lượt (`0.095 s`/sao, elastic overshoot `1.38×` + loé tia `fx-sparkle-4pt`) theo độ phá & TNT dư (thuần hiệu ứng ăn mừng, không đổi luật/save).
     - **Bỏ hẳn vầng xoay trùng dưới đống xu → thay bằng `WinCoinAura`:** vầng sáng vàng ấm thở mềm (không xoay) + 2 tia lấp lánh chéo `0°/45°` nhịp ngược pha + `8` hạt lấp lánh `fx-sparkle-4pt` bay nổi liên tục quanh đống xu.
     - **Xu nảy thành đống rồi bay cong về ví (`FlyCoinsRoutine`/`FlyOneCoin`):** xu bắn vồng ra thành đống tản đều quanh tâm (`0.24 s`, có độ nảy phụ) → dừng nhẹ `0.06 s` → bay cong Bezier từng đồng về ví (`0.42 s`, lật ánh kim 3D) → ví nảy `1.16×` + `3` tia loé vàng trên ví + số ví & số `+N` nhảy nảy!
     - **Confetti & Pháo hoa thật, liên tục (`WinBackFxRunner`, 0 coroutine, trần `≤ 96` hạt cho 60 FPS):** dải confetti to (`9–15 × 16–25 pt`) xoay lật 3D rơi suốt chiều cao màn + mưa confetti nhẹ liên tục từ mép trên; pháo hoa gồm quầng loé lõi + `14` tia kim sáng dài hướng tâm + `4` sao lấp lánh nổ xen kẽ hai bên trời (`1.05–1.50 s`/quả) suốt lúc mở màn thắng.
     - **Nút `×2` và `Next Level`:** vào lần lượt (chặn `WinPulseGlow` đợi pop-in xong) + 4 sao nhỏ lấp lánh quanh nút `×2` + nhịp thở `WinNextBreathe`; giữ `Next Level` bấm được `≤ 0.85 s`, chạm nền bỏ qua Phase 1, tuân thủ 100 % `Save.D.rm`.
2. **`U-205` — Đổi màu `L11 Clock Spire` khác hẳn `L10` (`CityBackdrop.cs` ONLY, 0 đổi JSON/vật lý) & Rà bảng màu `L6–L13`:**
   - **L11 Clock Spire (không còn bất kỳ mảng gạch đỏ nào):**
     - Tháp đồng hồ `C` (`g7uCsCore`, `bk`, `g7uCsHead`): thân **đá xám xanh cổ điển (`#6E879E`/`#6A839A`)** + trụ góc & tầng đồng hồ **đá vôi kem sáng (`#F2EBD8`/`#ECE3CE`)** + cửa kính xanh lam sẫm (`#355573`) + **mái chóp & 4 chóp góc đồng oxy hoá xanh lá (`#46A486`/`#34856B`)** + viền đồng hồ vàng kim (`#D8A838`) & kim xanh đêm (`#253248`).
     - 3 nhà phụ phía trước: `P` **vàng mù tạt (`#D8A84E`, `desat 0.90` giữ vân gạch)** mái hiên đỏ rượu, `Q` **xanh rêu dịu (`#7A9E76`, `desat 0.92`)** mái hiên vàng mù tạt + ống khói đá kem (`#CFC6B4`), `R` **vàng cát ấm (`#D4B882`, `desat 0.90`)** mái hiên xanh lam; cả 3 mái ngói `g7uShin` đổi sang **xanh đá phiến (`#476275`/`#587A8E`/`#395264`)**.
   - **Rà bảng màu `L6–L13`:** phát hiện chuỗi **6 màn gạch đỏ-cam liên tiếp (`L06 → L11`)**, nặng nhất là bộ 3 `L09 Wedge Tower → L10 Twin Bridge → L11 Clock Spire`. Sau khi đổi `L11` sang đá xám-xanh/đồng xanh lá, cụm `L09–L10–L11–L12` tách biệt rõ; sẽ đề xuất thêm (trong report) đổi 1 màn giữa cụm `L06–L09` (ví dụ `L08 Star Fort` sang đá pháo đài xám-kem hoặc `L06 Leaning Bell` sang đá vôi kem kiểu tháp nghiêng Ý) để không còn 3 màn gạch đỏ liền nhau.
3. **`U-213` — Nghiên cứu cắt chữ theo Đối thủ A (Bước 1 & 2, 0 đổi code, chờ Khai duyệt):**
   - Trong `.wt/gemini/unity/.loop/run/rd-competitors/text-audit/` (gitignore): `competitor-A-text-inventory.md` (10 thời điểm từ bộ ảnh Đối thủ A), `cityblast-text-audit-and-cuts.md` (đối chiếu đủ `Hud`/`Overlays`/`Screens`/`Game`/`Economy` + 37 câu `ftip`), và `mockup-vs-competitorA.jpg` (`293 KB`).
   - Công khai ẩn danh (0 tên/ảnh đối thủ): `unity/.loop/reports/research-20261223-u213-text-audit.md` + 2 ảnh mockup `unity/mac-shots/u213-demo/01-before-after-hud-continue.jpg` (`383 KB`) và `02-before-after-oops-shop.jpg` (`307 KB`), đã kiểm mắt sạch dấu tiếng Việt & không cắt chữ.

## 3. Checklist kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới). Chép thư mục `.wt/gemini/unity/.loop/run/rd-competitors/text-audit/` sang `/Users/khaile/cb-unity/unity/.loop/run/rd-competitors/text-audit/`. Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng `U-204` (`Quality = 2` Medium iPhone `1320×2868`):**
   - Chạy Win ở màn thường (`L05`), Hard (`L14`), Boss (`L20`), quay chuỗi khung & xuất GIF vào `unity/mac-shots/u204/` (và bản đặt cạnh Đối thủ A vào `unity/.loop/run/u204-compare/`): kiểm `CLEARED!` + sheen chạy qua chữ, 1–3 sao nảy, đống xu nảy ra rồi bay cong về ví + ví nảy/số nhảy, vầng sáng sau xu khác hẳn sau chữ, confetti + pháo hoa liên tục rõ nét sau `t = 3 s`, `NEXT` bấm được `≤ 1.2 s`, chạm bỏ qua hoạt động, `Save.D.rm = true` tĩnh sạch, FPS `≥ 55`, `0` rò vật thể khi đóng Win.
3. **Kiểm chứng `U-205` (`Quality = 2`, `1080×1920` & `1320×2868`):**
   - Chụp `L09`, `L10`, `L11` cạnh nhau (`unity/mac-shots/u205/`): xác nhận `L11` tách biệt rõ khi lướt nhanh, không mảnh gạch đỏ sót, khung `U-89` PASS; chạy `3` lượt chơi mù `L11` (theo `TESTER.md`) xác nhận không đổi kết quả vật lý; viết đề xuất ngắn cho cụm `L06–L09`.
4. **Hồi quy & bàn giao:** `iap.cs OK`, L1–L5 P+B `5/5 WIN Đ1`, `uxtour.cs 27/27`, khôi phục `blastRush.save.v2`, thoát Play Mode; ghi report `reports/research-20261223-u204-u205.md`, cập nhật `QUEUE.md` (`U-204` & `U-205` → `awaiting test`, `U-213` → `chờ Khai duyệt bảng cắt chữ & mockup`), ghi `NEEDS_REVIEW.md` cho `U-213` & `U-204` GIF, cập nhật `handoff.md`, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-23 00:08 (Hoàn tất kiểm chứng, nâng cấp & bàn giao trọn **`2/2` mã U** đã gộp từ `wt-gemini`: **`U-128`** Popup Trước màn Mẫu D v2 + **`U-201`** hiệu ứng vệt vung/rơi & chạm rõ cho Wrecking Ball và Sky Strike; `12/12` PNG `ASTC_4x4`, `15/15` shader sạch, `iap.cs OK 347`, L1–L5 `5/5 WIN Đ1`, `uxtour 27/27`, `0` lỗi Console)

- **`U-128` (`2e0e6a2a` + `f4e3b149`, bàn giao Claude chấm):** đã refresh Unity (`force`), reimport trọn `12/12` sprite `ui-pre-*.png` đạt `ASTC_4x4` (`bad = 0`) và commit ngay 12 `.meta` (`f4e3b149`). Kiểm chứng Play Mode `Quality = 2` trên `L14` (Hard) & `L20`/`L30` (Boss) ở cả `1080×1920` và `1320×2868` (`62/34 pt`): `ov = 0`, `rewardBadge` `0` đè `t-wreck`/`diffPill`, `lvPill` `"Safety Net · Lv.19"` & `"Strike · Lv.31"` 1 dòng sạch, `PreBonusTagSway` lắc `Δ = 2.06°` (`rm=false`) và tĩnh `Δ = 0.00°` (`rm=true`), callback `t-wreck`/`t-net`/`closeX`/`play` hoạt động 100 %; `6` PNG (`457–693 KB`) tại `unity/mac-shots/u128-impl/` + `uxtour/04-before-hard.jpg`, `05-before-boss.jpg`.
- **`U-201` (`2e0e6a2a` + `ebf0a3cd` + `ca657d14`, bàn giao Claude chấm):** kiểm mắt `L09`/`L14`/`L20` phát hiện trên `L20` quả tạ vung sau thân 2 tháp đá nên bị che và toast `"Safety Net off"` đè chữ `"SMASH!"` → đã sửa ngay trong lượt (100 % phần nhìn): (a) thêm `_IgnoreSuppress` vào `TntXray.shader` (TNT giữ `0`, chỉ Ball X-ray `UI/ic-ball` bật `1`) + `FindOccludedFacadeFront()` chiếu sóng chấn động ra mặt tiền khi điểm chạm bị chắn + chặn kích hoạt sớm `ballImpacted < 0.48 s`; (b) kéo `skyImpactFade` `0.52 → 0.72 s` + cầu lửa 4 tầng vượt đỉnh 2 tháp `L20`; (c) thêm `UIKit.HideToast()` gọi khi bật `SMASH!/CLANG!/STRIKE!`. Kết quả: `L09`/`L14`/`L20` thấy rõ vật + vệt + lực + `%` nhảy ngay, `Reduce Motion` sạch, rời màn giữa cú vung `0` rò (`ballTrailActive=False`, `skyBeamActive=False`), `15/15` shader sạch (`bad=0`); `10` PNG (`635–746 KB`) tại `unity/mac-shots/u201/` + `uxtour/18-ball.jpg`, `19-strike.jpg`.
- **Hồi quy & hồ sơ:** `iap.cs OK 347` (`save same True`), L1–L5 P+B `5/5 WIN Đ1` (`98.5 / 100.0 / 100.0 / 100.0 / 99.2 %`), `uxtour.cs 27/27 DONE` (`61 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console, commit `ca657d14`), báo cáo `reports/research-20261223-u128-u201.md`, đã cập nhật `QUEUE.md` (`U-202` → `done PASS`, `U-128` & `U-201` → `awaiting test`) & `handoff.md`, đã thoát Play Mode sạch.
- **Lượt kế tiếp:** (1) chấm build Claude nếu có; (2) việc art cho `U-200` (`L37 Office Row`: 3 PA art theo spec §3 + `unity/levels-gd/U37/2-ART.md`) và các việc Khai chọn mới (`U-120a` v3 / `U-120b` v4).

---

# notes-gemini — cập nhật PREP 2026-12-22 23:05 (`wt-gemini`, đã đồng bộ `cg-good-20261222-224358-27824-29038` `3c6ac14d` gồm `U-202` PASS, chuẩn bị trọn **`2/2` mã U `ready` ≤ trần 3**: **`U-128`** triển khai Mẫu D v2 vào `Overlays.PreLevel` + **`U-201`** vệt vung/rơi & va chạm rõ cho Wrecking Ball & Sky Strike trong `Fx.cs` + `Hud.cs`; Roslyn `SCRIPTS TYPECHECK OK` & `EDITOR TYPECHECK OK` `0` lỗi/`0` warning, `0` xung đột, `0` Unity MCP, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261222-224358-27824-29038` (`3c6ac14d` — `U-202` đã được Claude chấm PASS). Đã `git merge cg-good-20261222-224358-27824-29038` vào `wt-gemini` (`Hud.cs` & `Overlays.cs` tự gộp sạch giữ đủ `U-202` + `U-128` + `U-201`, KHÔNG merge `ws-unity` trực tiếp).
- Kiểm biên dịch toàn bộ `Assets/Scripts/*.cs` và `Assets/Editor/CityBlastAssetPipeline.cs` sau gộp bằng Unity `6000.7.0f1` Roslyn `csc.dll`: **`SCRIPTS TYPECHECK OK`** + **`EDITOR TYPECHECK OK`** (`0` lỗi, `0` warning).

## 2. Chi tiết 2 việc đã chuẩn bị trong `wt-gemini` (`2` mã U `ready`)
1. **`U-128` — Triển khai Mẫu D v2 vào `Overlays.PreLevel` (Khai chốt 22/12 21h: *"Mẫu D v2 tạm ok, thay vào game"*):**
   - Sinh trọn bộ **`12` PNG độ phân giải chuẩn iPhone `1320×2868`** (`35–940 KB`, mọi tệp `< 1 MB`, `0` tên/ảnh đối thủ) vào `unity/CityBlastU/Assets/Resources/UI/`:
     - `ui-pre-frame-hard.png` / `ui-pre-frame-boss.png` (`1040×1170`, dáng cong phình nhẹ + đáy U bo lớn + viền men vàng ấm kiểu đồ chơi mềm `0` chrome + hoa văn công trường chìm nhẹ).
     - `ui-pre-header-hard.png` / `ui-pre-header-boss.png` (`1200×290`, dải tiêu đề cong liền ôm rộng hơn thân, `0` khe hở, thay ruy băng vải).
     - `ui-pre-tray-hard.png` / `ui-pre-tray-boss.png` (`990×546`, khay booster lõm thật có bóng đổ mép trên & viền sáng đáy).
     - `ui-pre-diffpill-hard.png` / `ui-pre-diffpill-boss.png` (`680×124`, pill lõm rộng thoáng kèm **2 huy hiệu ngọn lửa đồ chơi ấm** thay tam giác cảnh báo `⚠` theo góp ý UX vòng 8).
     - `ui-pre-bonus-tag-hard.png` / `ui-pre-bonus-tag-boss.png` (`340×398`, thẻ treo `BONUS` góc trên trái kèm **khoen móc men vàng ấm** `0` thép/chrome).
     - `ui-pre-btn-play.png` (`780×284`, nút `Play` 3 lớp phồng bo squircle viền men vàng đồ chơi mềm, rỗng chữ để Unity vẽ chữ `Play` + `UISheenSweep` + `UIBreathe`) và `ui-pre-btn-close.png` (`188×188`, chép từ `btn-close-toy-188x188.png`).
   - `Assets/Editor/CityBlastAssetPipeline.cs`: thêm `ui-pre-` vào `ShouldUseAstc4x4ForUI` để toàn bộ sprite mới tự import chuẩn `Simple` + `FullRect` + `ASTC_4x4` (`AuditMobileTextureSettings` sạch).
   - `Assets/Scripts/Overlays.cs` (`Overlays.PreLevel` phần nhìn + `PreBonusTagSway`): giữ nguyên 100 % tên node (`prelevel`, `closeX`, `play`, `t-wreck`, `t-net`, `t-sky`), logic/callback/giá/số kho (đã chọn giữ cả ✓ xanh lẫn badge số `ui-badge-stock-navy` theo UX vòng 8; giữ nguyên sửa `lvPill` `92 pt` `\u00A0` của `U-202`), thêm lắc con lắc nhẹ `PreBonusTagSway` cho thẻ `BONUS` (tĩnh khi `Save.D.rm = true`).
2. **`U-201` — Booster chạm toà phải thấy được (`Fx.cs` + `Hud.cs`, `0` đổi `Game.cs`/`Sim.cs`/sức phá):**
   - `Assets/Scripts/Fx.cs` (`UpdateBoosterVisuals`, `DecorateBallVisual`, `DecorateSkyVisual`, `EmitBallImpactVfx`, `EmitSkyImpactVfx`, zero-GC + dọn sạch ở `Clear()`/`OnDestroy()`):
     - **Wrecking Ball:** nâng cấp hình quả tạ sắt rèn + đai vàng công trường + móc đồng (`~3.0 m` đọc rõ từ `150 m`, `0` collider, tự huỷ theo `ball`) & cáp xích rộng `0.46 m` màu đồng sáng; vẽ **vệt vung cong màu vàng-lửa rực** theo quỹ đạo `0.55 s` và lưu mờ `0.56 s` qua khung chạm; khi chạm (`Chips` / đổi chiều Y) nổ **vòng sóng xung kích kép `16.5/22 m` + chớp sáng `core/glints` + cầu lửa hướng camera + `28` tia lửa + bụi dâng + chớp màn `Hud.I.Flash(0.22f)` & rung `SmallBoom(0.35f)`** (tôn trọng `reduceMotion`).
     - **Sky Strike:** lúc chờ `0.30 s` chiếu **cột tia ngắm vàng cam từ trời xuống nóc** + vòng khóa mục tiêu; gắn **vỏ tên lửa/thiên thạch xanh-vàng rực cỡ lớn** (`0` collider, tự huỷ theo `bomb`) kèm đuôi lửa-tia suốt `0.45 s` rơi; khi chạm bùng **cột tia giáng dọc trắng-vàng-cam cao `+46 m` mờ dần `0.52 s` + cầu lửa 3 tầng vươn cao trên đỉnh tháp + vòng sóng kép `20/26 m` + `32` tia lửa + tàn lửa** → đọc rõ tức thì cả khi rơi giữa 2 tháp nhọn `L20`.
   - `Assets/Scripts/Hud.cs`: rút trễ `BoostCaptionRun` từ `0.15 s → 0.02 s` (hiện `0.68 s`, pop `1.08×` ở dải trời dưới `85%`) để `"SMASH!"` / `"CLANG!"` / `"STRIKE!"` bật ngay khung chạm; trong `Hud.Meter()` bật khớp ngay `meterShownPct = meterTargetPct` + nảy số `UI.Bump(meterPct, 1.24×)` khi đang pha `Game.Phase.Booster` để **số `%` nhảy tức thì trên thanh**.

## 3. Checklist kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0 (trong 10 phút đầu):** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning), chạy `AuditMobileTextureSettings` xác nhận `12` PNG `ui-pre-*.png` import chuẩn `ASTC_4x4` (`bad = 0`), **commit ngay 12 file `.meta` Unity sinh ra**! Sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng **`U-128`** trong Unity (`Phone 1080×1920` & `1320×2868`, `Quality = 2`):**
   - Mở `PreLevel` trên **Hard (`L14`)** (có Ball, chưa chọn & đã chọn) và **Boss (`L20` / `L30`)** (có Ball + Net), chụp vào `unity/mac-shots/u128-impl/` (kèm `Save.D.rm = true/false`): xác nhận `ov = 0`, chữ `"Level 14/20/30"` canh giữa dải cong, `"Hard Level!"`/`"Boss Level!"` thoáng giữa 2 ngọn lửa, thẻ `"BONUS +50/+100"` không đè `t-wreck` và đung đưa mượt, `closeX`/`play`/`t-*` bấm đúng callback, `lvPill` `Safety Net · Lv.19` 1 dòng sạch.
   - Đẩy `bonusTag` / `diffPill` / `playWrap` tinh chỉnh nhẹ vài `pt` nếu cần sau khi nhìn ảnh thật trong Unity.
3. **Kiểm chứng **`U-201`** trong Unity (`L09`, `L14`, `L20` — `1080×1920` & `1320×2868`, `Quality = 2`):**
   - Chụp chuỗi khung & GIF cho **Wrecking Ball** (đang vung `t=0.35 s`, đúng chạm `t=0.58 s`, `+0.25 s`) và **Sky Strike** (lock-on `t=0.20 s`, đang rơi `t=0.58 s`, đúng chạm `t=0.80–0.85 s`) vào `unity/mac-shots/u201/`: xác nhận thấy rõ quả tạ + cáp + vệt vung cong + sóng xung kích + `"SMASH!"` + `%` nhảy ngay; và thấy rõ cột tia Sky Strike + thiên thạch + cầu lửa vượt tháp + `"STRIKE!"` + `%` nhảy ngay; kiểm thêm `reduceMotion = true` và `DC/SP/Render ms` không tụt; kiểm `0` rò Material/Mesh khi rời màn giữa chừng.
4. **Hồi quy & bàn giao:** `iap.cs OK 347`, L1–L5 P+B `5/5 WIN Đ1`, chạy `uxtour.cs` (`27/27`, xem thẳng `04-before-hard.jpg`, `05-before-boss.jpg`, `18-ball.jpg`, `19-strike.jpg` mới!), khôi phục `blastRush.save.v2`, thoát Play Mode; ghi report `reports/research-20261222-u128-u201.md` (hoặc ngày mới), cập nhật `QUEUE.md` (`U-202` → `done PASS`, `U-128` & `U-201` → `awaiting test`) & `handoff.md`, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 22:42 (Hoàn tất trọn **`3/3` mã U** đã gộp từ `wt-gemini`: kiểm & sửa nóng **`U-202`** một tên `Safety Net`, toast gọn `164×38 pt` dưới `85%`, thống nhất làm tròn `UI.PctInt` + bắt khớp lerp HUD + chốt hồ sơ duyệt **`U-120a` v3** Wrecking Ball sắt rèn nặng & **`U-120b` v4** thẻ `Rescue Pack $3.99` siêu sạch; `iap.cs OK 347`, `uxtour 27/27`, `0` lỗi Console)

- **`U-202` (bàn giao Claude chấm):** đã refresh Unity (`0` lỗi / `0` warning `Assets/Scripts/`, `0` `.meta` mới), kiểm chứng Play Mode `1080×1920` & `uxtour 1320×2868` (`Quality = 2`), phát hiện và sửa gọn 2 lỗi ngay trong Unity:
  1. `Overlays.cs:2579–2584`: nới pill khoá PreLevel `88 → 92 pt` + khoảng trắng không ngắt `\u00A0` (`"Safety Net · Lv.19"`) + `BestFit(7..11)` → hết rớt dòng/cắt chữ (`lines=1`, `ov=0/9` L18 & `ov=0/11` L20).
  2. `Hud.cs:1196–1200`: bắt khớp `meterShownPct = meterTargetPct` khi còn `≤ 0.002f` → HUD hết dừng kẹt ở `45%` khi đích `0.46f` (`HUD=46%`, thanh Lose `46%`, `"Reached 46% of 85% goal"`; `0.849f` đồng bộ `84%` trên cả HUD/thanh/câu/Hold-to-See).
  - Đo thực tế toast `"Safety Net off"`: `164.0×38.0 pt`, cách đáy `85%` `+20.3 px`, `ovPause/Coins/Meter/Tag85 = False`; unit `UI.PctInt` `10/10` PASS; `6` PNG (`411–715 KB`) tại `unity/mac-shots/u202/`, báo cáo `reports/research-20261222-u202.md`.
- **`U-120a` v3 & `U-120b` v4 (`0` đổi code runtime, chờ Khai chọn):** đã chép đủ 3 thư mục `run/` gitignore (`u120a-v3-assets/`, `u120a-v3-compare/`, `u120b-v4-compare/`) từ `.wt/gemini` sang thư mục chính, kiểm mắt đủ toàn bộ ảnh `v3-01..03` & `v4-01..04`, cập nhật `QUEUE.md` & `NEEDS_REVIEW.md`.
- **Hồi quy & hồ sơ:** `iap.cs OK 347` (`save same: True`), `uxtour.cs 27/27 DONE` (`61 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console), đã đánh dấu `U-187` & `U-193` → `done PASS`, đã cập nhật `handoff.md` và thoát Play Mode sạch.
- **Lượt kế tiếp:** triển khai **`U-128`** Mẫu D v2 vào `Overlays.PreLevel` (đã `ready` sau lệnh Khai 22/12 21h), sau đó **`U-201`** (hiệu ứng chạm Ball/Strike) hoặc gắn `U-120a` v3 / `U-120b` v4 ngay khi Khai chọn.

---

# notes-gemini — cập nhật PREP 2026-12-22 22:06 (`wt-gemini`, nền `cg-good-20261222-214951-27824-8470` `937cb9e8`, chuẩn bị trọn bộ thiết kế **`U-120a` v3** làm lại Wrecking Ball chất sắt rèn nặng + **`U-120b` v4** thẻ `Rescue Pack $3.99` siêu sạch dưới `Continue?` theo lệnh Khai 22/12 21h; `0` đổi code runtime/`.cs`, `0` Unity MCP, `0` ảnh/tên đối thủ trong repo công khai, mọi ảnh `< 1 MB`)

## 1. Chi tiết 2 việc thiết kế đã chuẩn bị trong `wt-gemini` (`2` mã U, `0` đổi code runtime)
1. **`U-120a` v3 — Làm lại Wrecking Ball (bỏ kiểu xiếc, chất sắt rèn nặng đáng tin, 0 bóng sắt chói, đồng bộ Net v2 & Strike v2):**
   - Sinh mới & tách nền trắng chuẩn RGBA `512×512` (kiểm bằng mắt trên 3 nền tối/xanh/kem `0 %` halo trắng):
     - **`V3-A — Iron Forge` (`ball-v3A.png`):** quả tạ sắt rèn xanh-than lì (satin matte), đai đinh tán tròn, cổ móc & xích đồng vàng đúc, vệt vung lửa cam + 3 sao gọn.
     - **`V3-B — Hazard Impact` (`ball-v3B.png`):** quả tạ sắt rèn cổ sọc cảnh báo vàng-đen công trường, móc chữ U & xích thép-đồng chắc chắn, tia va chạm lửa cam + bụi gạch nhỏ đọc nét ở `60 px`.
   - 3 tệp công khai tại `unity/mac-shots/u120a-demo/` (`465–711 KB < 1 MB`, `0` ảnh/tên đối thủ): `v3-01-ball-evolution-and-trio.jpg`, `v3-02-hud-L20-and-prelevel-shop.jpg`, `v3-03-zoom200-and-states.png`.
   - 1 ảnh so sánh trực tiếp cạnh Đối thủ A trong `run/` (gitignore): `.wt/gemini/unity/.loop/run/u120a-v3-compare/compare-ball-v3-vs-competitorA.jpg`.
2. **`U-120b` v4 — Thẻ `Rescue Pack $3.99` siêu sạch dưới `Continue?` (theo từng yêu cầu Khai 22/12 21h):**
   - Dùng bó **TNT 3D** mới (`tnt-v4.png`), đống xu vàng `$` (`ic-coin-pile-dollar.png`), và **Ball V3-B** mới (`ball-v3B.png`); **bỏ hoàn toàn tranh minh hoạ bên trái & chữ phụ thừa**; **1 dải nhãn `"Special Offer"` gọn**; **3 icon món to rõ (`+3`, `1,000`, `×1`) mỗi món một số lớn** + **lấp lánh nhẹ quanh icon**; **nền một màu sạch & chỉ 1 viền gọn**; **nút giá `$3.99` to xanh lá hoặc vàng cam**; **4 combo màu nền × nút** để Khai chọn nhanh.
   - 4 tệp công khai tại `unity/mac-shots/u120b-demo/` (`261–908 KB < 1 MB`, `0` ảnh/tên đối thủ): `v4-01-compare-old-v3-v4AB.jpg`, `v4-02-cards-closeup-4combos.jpg`, `v4-03-zoom200-polish.png`, `v4-04-anim-v4-sparkle.gif`.
   - 1 ảnh so sánh trực tiếp cạnh Đối thủ A trong `run/` (gitignore): `.wt/gemini/unity/.loop/run/u120b-v4-compare/compare-v4-vs-competitorA.jpg`.
- **Báo cáo chung công khai (ẩn danh):** `unity/.loop/reports/research-20261222-u120a-v3-u120b-v4.md`.

## 2. Việc cần làm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Chép 3 thư mục `run/` gitignore từ `.wt/gemini/unity/.loop/run/` sang `/Users/khaile/cb-unity/unity/.loop/run/`** (để Khai mở ảnh so sánh Đối thủ A & dùng sẵn `512×512` PNG trên thư mục chính): `u120a-v3-assets/`, `u120a-v3-compare/`, `u120b-v4-compare/`.
2. **Cập nhật hồ sơ duyệt cho Khai:** đổi trạng thái **`U-120a`** → `chờ Khai chọn Ball v3 (V3-A hay V3-B)` và **`U-120b`** → `chờ Khai chọn v4 (V4-A nền xanh hay V4-B nền kem + màu nút)` trong `QUEUE.md`, ghi 2 dòng gọn kèm đường dẫn ảnh công khai + `run/` vào `NEEDS_REVIEW.md`.
3. **Làm tiếp việc code art `ready` (giữ tổng ≤ 3 mã U):** kiểm chứng `U-202` (nếu đã gộp từ PREP) & triển khai **`U-128`** Mẫu D v2 vào game.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 21:49 (Hoàn tất trọn **`2/2` mã U**: **`U-193`** khung camera L33 & né chip booster 36/36 màn `0/288 OOB`, `0/288 chipHits` + **`U-187`** mái vòm bảo vệ Safety Net có shader gợn sóng va chạm, hiện ngay khi bật Net ở `Plan`, badge `"-1"`, icon & chữ Shop/Unlock đồng bộ; `iap.cs OK 347`, L1–L5 `5/5 WIN Đ1`, `uxtour 27/27`, `15/15` shader sạch, `0` lỗi Console)

- **`U-193` (`915311b5` + `fd35e124`, bàn giao Claude chấm):** đã refresh Unity, đồng bộ `Hud.TopInsetCss`/`BotInsetCss` đọc `col.anchorMin/Max.y` khớp `ToastTopCss` để camera nhận chuẩn cả `Screen.safeArea` iPhone thật lẫn giả lập `SafeColumnFitter`. Đo thực tế `Quality = 2`: `L33` `1320×2868` `dist 170.4 → 149.8 m`, `q0 X=[0.073, 0.935] midX=0.504 Y=[0.354, 0.689] midY=0.522`, sau nổ `midY=0.457`, cả 2 nhà xanh trọn khung & cao hơn đỉnh `Sky Strike` `+5.7 %`; quét tự động `36/36` màn × `4` góc × `2` khổ màn (`1320×2868` safe `62/34 pt` & `1080×1920`): **`OOB = 0/288`, `chipHits = 0/288`**; nạp `L05/L10/L33 = 76/92/49 ms`; `8` PNG (`702–912 KB`) tại `unity/mac-shots/u193/`, báo cáo `reports/research-20261222-u193.md`.
- **`U-187` (`fa3ae064`, mở khoá sau `U-182` PASS, bàn giao Claude chấm):** tạo `KeepShieldDome.shader` (+ `.meta`, `15/15` shader sạch `bad=0`), thay toàn bộ rào cam `2,4 m` cũ (`oldFences = 0`) bằng vòm siêu-elipsoid xanh ngọc trong suốt ôm gọn từng nhóm nhà xanh (`0` collider, `+0` DC khi tắt, `+1 SP` khi bật), hiện ngay khi chạm chip Net ở `Plan` (`Hud.I.NetArmedVisual`) + badge xanh ngọc `"-1"` + gợi ý `"Shield Dome (-1) — Place TNT/Tap BLAST!"`, khoá sáng liền mạch khi `sim.KeepShield == true` với 4 kênh loé/gợn sóng va chạm `_Imp0.._Imp3` (`L28 ripples = 2`, `0` OOPS), tan sạch khi tắt (`L20 domes 1→0`), `L33` đủ `2` vòm; đồng bộ `ic-net.png` & `art-net.png` (`512×512`) cùng hình vòm và đổi chữ hiển thị Shop/Unlock/`GetMore` thành `"Shields the blue building."`; `10` PNG (`241–722 KB`) tại `unity/mac-shots/u187/`, báo cáo `reports/research-20261222-u187.md`.
- **Hồi quy & hồ sơ:** `iap.cs OK 347`, L1–L5 P+B `5/5 WIN Đ1` (`98.5 / 100.0 / 99.8 / 94.7 / 98.3 %`), `uxtour.cs 27/27 DONE` (`60 s`, `biggest 247 KB`, `save same True`, `0` lỗi Console, kiểm mắt `06`/`17`/`18`/`21` sạch đẹp), đã cập nhật `QUEUE.md` (`U-195`/`U-196`/`U-192` → `done PASS`, `U-193` & `U-187` → `awaiting test`) & `handoff.md`, đã thoát Play Mode.
- **Lượt kế tiếp (sau khi Claude chấm `U-193` + `U-187`):** kiểm `QUEUE.md` các việc Khai duyệt mới (`U-128` v2, `U-120a` v2, `U-120b` v3, hoặc `U-189b` / `U-146` phần nhìn như handoff §4 Claude gợi ý: nút phụ Play On, icon ô ngày 3 xu + booster, vạch đá chân L8 nổi hơn); nếu chưa có việc art `ready` mới thì chạy lượt R&D theo `GEMINI.md` (tối đa 2 bản/ngày).

---

# notes-gemini — cập nhật PREP 2026-12-22 20:42 (`wt-gemini`, nền sạch `cg-good-20261222-203145-27824-30112` `294755d4`, chuẩn bị **`U-193`** khung camera `CameraRig.cs` cho L33 & né chip booster; Roslyn `TYPECHECK OK` 25/25 file `0` lỗi, mô phỏng số 36/36 màn × 4 góc × 2 cỡ màn `0` vượt khung & `0` đè chip, `0` Unity MCP, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `wt-gemini` nằm sạch trên `cg-good-20261222-203145-27824-30112` (`294755d4` — `U-195`, `U-196`, `U-192` đã được Claude chấm PASS).
- Việc `ready` duy nhất không bị chặn của Gemini trong `QUEUE.md` hiện là **`U-193`** (`U-187` chờ `U-182` Claude PASS; `U-128`/`U-120a`/`U-120b` chờ Khai duyệt).
- Chỉ sửa đúng `unity/CityBlastU/Assets/Scripts/CameraRig.cs` (giữ nguyên toàn bộ API public & các trường private `pivot`, `heroXZ`, `tiltK` mà `BotBench.cs` đọc bằng reflection). Biên dịch thử toàn bộ `25` tệp `Assets/Scripts/*.cs` bằng Unity `6000.7.0f1` Roslyn `csc.dll`: **`TYPECHECK OK`** (`0` lỗi, `0` warning). `0` `.meta` mới, `0` sửa file ngoài `.wt/gemini`.

## 2. Chi tiết **`U-193`** đã chuẩn bị (`CameraRig.cs`)
- **Chẩn đoán nguyên nhân trên ảnh iPhone `1320×2868` & số liệu `L33.json`:**
  1. **Tâm xoay lệch trên lô không đối xứng (`diagXZ` vs AABB `boxXZ`):** `heroXZ` lấy tâm hộp AABB theo trục thế giới `(1.90, 0, -2.81)` bị nhà kho `Shed` (`z=-11.6`) kéo lệch khỏi 2 nhà xanh `School`/`Hospital` theo góc chiếu 45° → ở `q0` toàn lô dạt hẳn sang phải `X=[0.195, 0.935]` (`midX=0.565`, ép `Hospital` sát biên phải `0.935` và đẩy camera lùi xa tới `D=170.4 m` trên iPhone `1320×2868`), còn `q1/q2` lại dạt trái (`midX=0.443`).
  2. **Mái buồm trang trí cao kéo `focusY` lên quá cao:** `L33` có thân đặc `solidTop=11.0 m` (2 nhà xanh `7.5–8.85 m`), chỉ riêng 4 cánh buồm `prism` cao `23.02 m` → `focusY = 23.02 × 0.44 = 10.13 m` cao hơn nóc cả 2 nhà xanh; khi ở `Plan` cả 2 nhà xanh bị đẩy xuống thấp, còn sau khi buồm sập (như ảnh Khai `L33-81pct-20261222.png`) toàn bộ phần còn lại nằm dưới tâm màn, nửa trên chỉ còn cỏ trống.
  3. **`Fit()` không tránh vùng 3 chip booster & đáy dock trên iPhone cao (`1320×2868`):** `minSy` dùng cứng `0.12` (thấp hơn cả đỉnh dock `0.138` trên iPhone safe-area `34 pt`), không tránh chip `Net` góc trái (`Y ≤ 0.223`) và `Ball`/`Sky Strike` góc phải (`Y ≤ 0.309`), đồng thời `playMid` âm (`-0.019`) kéo toà tụt xuống vùng chip; `LateUpdate()` cũng chưa giải lại khi `topInsetPx`/`botInsetPx` hoặc danh sách chip `Hud.I.chips` đổi sau `Frame()`.
- **Sửa trong `CameraRig.cs`:**
  1. Tính thêm **tâm hộp xoay 45° `diagXZ`** (`u = x+z, v = x-z`) trong `Frame()` và cho `SolvePivotAndDist()` chọn ứng viên gần & cân nhất trong `{padPivot, boxXZ, diagXZ}` (bỏ qua gọi `FitAll(diagXZ)` khi lô đã đối xứng `sqrDist ≤ 0.04` để giữ tốc độ `U-104b`). Cập nhật `heroXZ = dDiag < dBox ? diagXZ : boxXZ` để khi người chơi zoom gần không bị trôi lệch tâm và khớp 100 % với `BotBench.LookXZ`.
  2. Neo `focusY` gần khối thân đặc khi trang trí cao vượt `1.25× solidTop` (`visualFocusY = Lerp(solidTop * 0.50f, all.max.y * 0.44f, 0.45f)` — chỉ kích hoạt ở `L33` `10.13 → 7.58 m` & `L34` `10.34 → 9.72 m`, **`0.000 m` thay đổi ở `L01–L32` & `L35–L36`**).
  3. Thêm `CurrentChipMask()`, `GetChipMetrics()` và `PlayMidPx()` dùng chung cho cả `Fit()` và `Apply()`: đọc trực tiếp `Hud.I.chips` (`net`/`wreck`/`sky`), giữ đáy công trình cao hơn đỉnh dock `+4 pt`, tránh trọn 2 góc chip booster (`+6 pt` đệm kể cả huy hiệu đỏ) ở cả 4 góc quay `90°`, và nâng nhẹ tâm vùng chơi `chipLiftPx` (`0 / 18 / 28 pt` theo số chip mở — `0` đổi dọc cho `L01–L08`).
  4. `LateUpdate()` đọc trực tiếp `curTop = Hud.I.TopInsetCss * UI.Scale` / `curBot = Hud.I.BotInsetCss * UI.Scale` trước khi so `lastTopInsetPx`, `lastBotInsetPx`, `lastChipMask` để tự căn lại ngay khi safe-area iOS hoặc booster mới mở (`IntroDone(true)`) đổi sau `Frame()`.
- **Dự báo mô phỏng chính xác 36/36 màn (`1080×1920` & `1320×2868` `safe 59/34`):**
  - Toàn bộ **`36/36` màn** (cả tiến trình thường lẫn chơi lại đủ 3 booster): **`0` vượt khung `[0.05, 0.95] × [0.10, 0.90]`**, **`0` góc chạm chip booster** trên tất cả `36 × 4 × 2 = 288` tổ hợp (gỡ luôn lỗi cũ `L20` nhà xanh bị nút `Net` che!).
  - **`L33 Shell Hall` trên iPhone `1320×2868`:** `dist 170.4 → 149.8 m` (`+13.8 %` to rõ hơn), `q0`: `X=[0.073, 0.935]` (`midX=0.504` chính giữa!), `Y=[0.354, 0.689]` (`PostSail Y=[0.354, 0.585]`, `midY=0.469` ở giữa màn ngay cả sau khi buồm sập!), `School X=[0.15, 0.31] Y=[0.45, 0.56]`, `Hospital X=[0.76, 0.93] Y=[0.37, 0.46]` (cao hơn đỉnh `Sky Strike` `0.309` tới `+6.1 %`); đủ cả `q1/q2/q3` (`midX = 0.499–0.506`, 2 nhà xanh trọn trong khung & sạch chip).

## 3. Checklist kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới), sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng **`U-193`** trên `L33 Shell Hall` ở khổ iPhone `1320×2868` (có safe area `59/34 pt` như `uxtour.cs`, `Quality = 2` Medium, đủ 3 chip `Net`/`Ball`/`Sky Strike` mở) và `Phone 1080×1920`:**
   - Chụp vào `unity/mac-shots/u193/`: (1) `L33` lúc đặt TNT (`Plan q0` + xoay `q1/q2/q3`), (2) `L33` sau nổ Đợt 1 / Đợt 2 (khi buồm đã sập), xác nhận: **thấy trọn cả 2 nhà xanh (không bị cắt mép, không chip nào đè lên kể cả huy hiệu đỏ), toà nằm giữa màn (không tụt xuống 1/3 dưới)**.
   - Quét tự động khung `U-89` toàn bộ **`36/36` màn** ở `1080×1920` và `1320×2868` (`x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]`, `0` chồng lấn chip booster trên các màn `keep` `L15/L17/L19/L20/L26/L28/L30/L33/L35`).
   - Đo nhanh thời gian nạp `L5`/`L10`/`L33` xác nhận không phá `U-104b`.
3. **Hồi quy & bàn giao:** L1–L5 P+B `5/5 WIN Đ1`, `iap.cs OK`, chạy lại `uxtour.cs` nếu `index.md` cũ > 3 giờ, khôi phục `blastRush.save.v2`, thoát Play Mode; ghi report `reports/research-20261222-u193.md`, cập nhật `QUEUE.md` (`U-195`/`U-196`/`U-192` → `done PASS cg-good-20261222-203145-27824-30112`, `U-193` → `awaiting test`) & `handoff.md`, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 20:28 (Hoàn tất kiểm, tinh chỉnh & bàn giao trọn **`3/3` mã U** từ `wt-gemini`: **`U-195`** chữ màn thua + **`U-196`** 5 chấm Chest ở Home & giá trắng/`Need N` Shop/`GetMore` + **`U-192`** mái L33 Shell Hall vân bê tông-sỏi, parapet & HVAC đồng bộ ẩn `U-194`; `iap.cs OK 347`, `uxtour 27/27`, L1–L5 `5/5 WIN`, `0` lỗi Console)

- **Phát hiện & sửa ngay trong Unity (`dd084ee9`):**
  1. **`U-192` (`CityBackdrop.cs`):** dòng điều kiện `SkinLevelMaterials` cũ chặn `slot <= 30` khiến `L33` không vào nhánh `SkinShellHall33Block` → mở thành `((slot >= 1 && slot <= 30) || isShellHall33)`; kết quả `L33` (`Quality = 2`): `Plan RenderMs = 1.50 ms`, `roofDetail = True`, `slabTrims = 8`, `roofColliders = 0`, `0` xuyên buồm ở `q0` & xoay `+135°`, Wave 2 sập `98 %` đồng bộ ẩn `U-194` **`795/795` khung `SyncMismatches = 0`** (`0` vật lơ lửng), 6 PNG ≤ 944 KB tại `unity/mac-shots/u192/`.
  2. **`U-196` (`Screens.cs`):** giữ nền pill 5 chấm `ui-pill-hud-dark` ở mốc `4/5` (trước đổi sang cam làm 4 chấm vàng hòa vào chấm thứ 5 dễ nhầm `5/5`) và nâng hào quang `chestGlow4` lên `64×64 pt` → `4/5` vừa sáng vàng nổi bật vừa đọc rõ tức thì 4 chấm vàng / 1 chấm trống; `clearGap = +64 px` phía trên `No Ads` trên `1080×1920`, `rm = true` tĩnh (`dAlpha=0/dScale=0`); Shop ví `700` (`ov = 0/69`) giá trắng `#FFFFFF` + `"Need 250/200/50"`, `GetMore` `'900' #FFFFFF` + `"Need 200 more coins"`, lối mua `U-145` hoạt động đủ; 5 PNG ≤ 928 KB tại `unity/mac-shots/u196/`.
  3. **`U-195` (`Overlays.cs`):** quét 36/36 `ftip`: `PierBefore = 3` (L14/L18/L33) → `PierAfter = 0`; chụp đủ 4 PNG ≤ 842 KB tại `unity/mac-shots/u195/` (gồm L14 `78%` bước 1→2 qua `loseClose`, L14 `42%` `replayBeaten` `onSkip = True`, L18 `46%`), `ov = 0`.
- **Hồi quy & hồ sơ:** `iap.cs OK 347` (`save same: True`), L1–L5 P+B `5/5 WIN`, `uxtour.cs 27/27` (`60 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console, commit `dd084ee9`), báo cáo `reports/research-20261222-u192-u195-u196.md`, đã cập nhật `QUEUE.md` (`U-190`/`U-191` → `done PASS`, `U-195`/`U-196`/`U-192` → `awaiting test`) & `handoff.md`, đã thoát Play Mode.
- **Lượt kế tiếp (sau khi Claude chấm `U-195` + `U-196` + `U-192`):** việc `ready` tiếp theo của Gemini là **`U-193`** (khung camera L33 trên `CameraRig.cs`: đủ cả 2 nhà xanh không bị cắt mép hay chip booster che ở `1320×2868`, toà nằm giữa) → `U-187` (chờ `U-182` Claude PASS) hoặc gắn `U-128` v2 / `U-120a` v2 / `U-120b` v3 khi Khai chốt (hoặc `U-189b` toast hẹp ~60 % nếu Lead mở).

---

# notes-gemini — cập nhật PREP 2026-12-22 20:05 (`wt-gemini`, đã đồng bộ `cg-good-20261222-195250-27824-17383` và chuẩn bị trọn **`3/3` mã U ≤ trần 3**: **`U-195`** chữ màn thua + **`U-196`** 5 chấm Chest ở Home & giá trắng + `"Need N"` ở Shop/GetMore + **`U-192`** mái `tdeck`/`slab` L33 chi tiết vân bê tông-sỏi, gờ parapet & HVAC/ống; Roslyn `TYPECHECK OK` 25/25 file `0` lỗi, `0` Unity MCP, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md` — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `wt-gemini` đã đồng bộ sạch `cg-good-20261222-195250-27824-17383` (`1a3d3020`, `U-190` + `U-191` đã PASS; KHÔNG merge `ws-unity` trực tiếp khi Claude có commit chờ chấm `7babe307`).
- Chuẩn bị đúng **`3/3` mã U** tiếp theo trong hàng đợi `ready` của Gemini (`U-195`, `U-196`, `U-192`; `U-187` vẫn chờ `U-182` Claude PASS; `U-193` để lượt kế sau `U-192`) — dừng PREP theo luật `≤ 3` mã U / lượt build.
- Kiểm biên dịch toàn bộ `25` tệp `Assets/Scripts/*.cs` bằng Unity `6000.7.0f1` Roslyn `csc.dll`: **`TYPECHECK OK`** (`0` lỗi, `0` warning). `0` `.meta` mới, `0` sửa logic/collider/save/tên nút `iap.cs`/`uxtour.cs`.

## 2. Chi tiết 3 việc đã chuẩn bị trong `wt-gemini` (`3/3` mã U)
1. **`U-195` (`Overlays.cs` phần nhìn/chữ — UX vòng 8):**
   - Thêm `Overlays.PlainLoseTip(string ftip)` (chỉ lớp hiển thị, không sửa `Resources/Levels/`): đổi `"Turn the camera. Some piers are thinner."` (L14) → **`"Spin the view — some legs are thinner."`**, `"Stone piers need two BLASTs..."` (L18) → **`"Stone legs need two BLASTs..."`**, `"Shed first. Then the piers."` (L33) → **`"Shed first. Then the legs."`**, và rà cả 36 `ftip` (33 màn còn lại đều đã dùng từ thường) kèm dự phòng đổi `\bpiers?\b` → `legs`/`leg`.
   - Nút `"Skip"` cạnh `"Back to Home"` trên thẻ thua màn đã qua (`replayBeaten`): giữ nguyên tên node `"skip"` và callback `onSkip`, đổi chữ thành **`"Next Level ›"`** và nới rộng `64→106 pt` (`128 + 24 + 106 = 258 pt ≤ 292 pt`, `ov = 0`).
2. **`U-196` (`Screens.cs` + đồng bộ `Overlays.GetMore` — UX vòng 8):**
   - **(1) Home nút `Chest`:** đưa pill 5 chấm tiến độ `64×13 pt` (`chestProgPill`, 5 chấm `8×8 pt` khử răng cưa `GetHomeDotSprite()`) vào **ngay bên trong đáy nút `Chest`** (nâng nhẹ nút từ `72×72 → 72×76`, icon rương `40×40`, chữ `"Chest"` `11 pt` phía trên pill → vẫn dư `≥ 9.8 pt` phía trên `No Ads` kể cả trên màn 16:9 `1080×1920`, không bao giờ đè `No Ads`!). Chấm đã đạt vàng `#FFD440`, chấm trống xanh navy `#2F4878`; ở mốc **`4/5`** bật hào quang vàng `chestGlow4`, chuyển pill sang viền vàng `ui-pill-hud-boss`, và nhịp sáng dịu trên chấm thứ 5 & hào quang (tĩnh khi bật `Save.D.rm`).
   - **(2) Shop & `GetMore` khi thiếu xu (ví `700`):** bỏ chữ hồng `#FFD4D4` trên nút xanh/vàng (khó đọc & mù màu đỏ-xanh không phân biệt được); **giữ số giá trắng tinh `Color.white`** với viền tối rõ nét, làm nút tối dịu nhẹ (`0.76–0.80`) để vẫn tách biệt hẳn nút khoá xám `Lv.31`, và thêm pill nhỏ **`"Need 250"` / `"Need 200"` / `"Need 50"`** (ở `GetMore`: `"Need N more coins"`) ngay dưới nút — giữ nguyên 100 % lối mua thiếu xu `U-145` (`Overlays.CoinShortage`) và tên nút `iap.cs`.
3. **`U-192` (`CityBackdrop.cs` phần nhìn — ảnh iPhone Khai 22/12 `L33-81pct-20261222.png`, `0` collider):**
   - Sinh texture quy trình `proc-roof-gravel` (`256×256`, mipmap + aniso 4, không cần `.meta`) gồm vân bê tông/sỏi nhiều tầng + mạch co giãn, và `BuildWorldUVBoxMesh` gán UV chuẩn theo mét cho các `kd box` của `L33 Shell Hall` (vốn `Sim.KdMesh` không có UV nên trước đây bị thành mảng trắng phẳng).
   - Phủ vật liệu mái bê tông/sỏi màu đậm hơn (`#7E8791`, `_HemiStrength 0.48`, `_SpecStrength 0.03` — không còn chói trắng dưới nắng) cho cả mái lớn `tdeck 13` (`18.4×0.4×12.8 m`), 6 khối `tdeck`, và 8 tấm `slab` (`4.64×0.36×6.07 m`), đồng thời phủ đá ấm cho 2 bậc podium và hạ nhẹ độ chói 4 cánh buồm `#DCD5C8`.
   - Gắn chi tiết mái thuần nhìn (`0` collider, tự gộp GPU instancing qua `ConsolidateLevelMaterials`):
     - Trên mái lớn `tdeck 13` (`u192_roof_detail`): tường gờ parapet thấp `0.22 m` `#525C68` + nắp đỉnh `#6B7582` (cắt gọn đầu đông cánh N/S tại `x = +4.2`, gờ E đặt ngoài chân buồm tại `x = +8.98`) + viền cạnh + mạch chia tấm + **2 cụm máy lạnh HVAC 2 quạt** (`ac1`/`ac2` đặt trọn nửa tây `x ≈ -6.7` dưới gầm buồm dư `≥ 1.6 m`) + **đường ống gió/ống kỹ thuật** (`x ∈ [-5.4, +1.2]`, dư `≥ 0.43 m`) + cửa thăm mái kính (`x = -2.2`, dư `1.25 m`) + ống thông gió (`x = -7.7`) → **`0` xuyên cánh buồm `prism` lúc `Plan`**. Đồng bộ bật/tắt cùng khung với `Sim.CheckSharedDecor` (`U-194`, `SyncLevelDecorVisibility()` trong `LateUpdate()`) & giải phóng thêm tại `RebuildForPad()` → **`0` vật lơ lửng** khi mái lớn ẩn và **`0` rò mesh** khi về Home!
     - Trên từng tấm `slab` (`i=29..36`, `u192_slab_trim`): gờ mép tối theo cạnh ngoài, rãnh chia tấm, và hộp thông gió/máy lạnh thấp trên 4 tấm góc (nằm gọn dưới mái khi nguyên vẹn, rơi cùng tấm khi sập để nhìn rõ từng mảnh mái vỡ!).

## 3. Checklist kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` warning, `0` `.meta` mới), sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng **`U-195`** (`Phone 1080×1920`, `393 px`):** chụp 2 thẻ thua `L14` (78 % `Continue?` → đóng sang bước 2 và 42 % thua thường trên màn đã qua `replayBeaten = true`) vào `unity/mac-shots/u195/`: xác nhận hiện `"Spin the view — some legs are thinner."`, nút `"Next Level ›"` cạnh `"Back to Home"` (`ov = 0`, callback `onSkip` hoạt động đúng), và kiểm nhanh chuỗi `PlainLoseTip` cho L18/L33.
3. **Kiểm chứng **`U-196`** (`Phone 1080×1920`, `393 px`):**
   - Chụp Home ở mốc **`3/5`** (`level = 13`) và **`4/5`** (`level = 14`, kiểm cả `Save.D.rm = false/true`) vào `unity/mac-shots/u196/`: xác nhận 5 chấm tiến độ đọc rõ ngay dưới nút `Chest`, không đè nút `No Ads`, mốc `4/5` sáng vàng nổi bật.
   - Chụp Shop (và `GetMore`) với ví **`700`** (khi Net `750`, Ball `900`, Bundle `950`, Sky Strike khoá `Lv.31`): xác nhận số giá trắng tinh rõ nét (kể cả khi khử màu / mù màu), có `"Need 250"` / `"Need 200"` / `"Need 50"`, bấm vẫn mở đúng `CoinShortage` (`U-145`), `ov = 0`, `iap.cs OK`.
4. **Kiểm chứng **`U-192`** (`L33 Shell Hall`, `Quality = 2` Medium, `Phone 1080×1920` & `1320×2868`):**
   - Chụp `L33` **trước nổ** (`Plan`), **giữa lúc sập** (sau khi buồm ẩn lộ mái & khi `tdeck 13` ẩn lộ các tấm `slab` rơi), và **sau nổ** vào `unity/mac-shots/u192/`: xác nhận mái có vân bê tông/sỏi + gờ mép + HVAC/ống rõ ràng, không còn mảng trắng chói, không có vật lơ lửng khi `U-194` ẩn mái lớn, tấm `slab` rơi vẫn đọc rõ là mái vỡ, và kiểm `DC / SP / Render ms`.
5. **Hồi quy & bàn giao:** L1–L5 P+B `5/5 WIN Đ1`, `iap.cs OK`, chạy `uxtour.cs` nếu `index.md` cũ > 3 giờ, khôi phục `blastRush.save.v2`, thoát Play Mode; ghi report `reports/research-20261222-u192-u195-u196.md`, cập nhật `QUEUE.md` (`U-195`, `U-196`, `U-192` → `awaiting test`) & `handoff.md`, commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 19:50 (Hoàn tất trọn 3 mã U từ `wt-gemini`: kiểm & tinh chỉnh **`U-190`** cảnh nền phố 360° `+0 DC` + kiểm **`U-191`** Piggy Bank tách vạch `1,500` + chốt hồ sơ **`U-120b` v3** chờ Khai chọn Option A/B; `iap.cs OK 347`, `uxtour 27/27`, L1–L5 `5/5 WIN Đ1`, `0` lỗi Console)

- **1. `U-191` (`Screens.cs` phần nhìn, bàn giao Claude chấm):** đã kiểm Unity `1080×1920` & `uxtour 1320×2868` đủ 3 mốc `900 / 2,850 / 5,000` (`clearGap = +2.7 px`, `sepOK = True`, `shopOv = 0/66`), `iap.cs OK 347`, 3 PNG `unity/mac-shots/u191/` (`735–745 KB`).
- **2. `U-190` (`CityBackdrop.cs` phần nhìn, bàn giao Claude chấm):** kiểm mắt 4 góc xoay `L14` + `Boom` + `L05-win` phát hiện 3 điểm cần tinh chỉnh và đã sửa ngay trong lượt: (a) kéo `roadLen = max(360, skyR * 2 + 16)` hết cụt đường giữa bãi cỏ; (b) dời xe `-fwd` khỏi mép đáy phải `q0`; (c) lấp nhà giữa ở Hàng 2–4 hướng phụ trong khi giữ túi công viên Hàng 1 giống `+fwd` để không lộ mái nhà ở đáy `L05-win`. Kết quả cuối: `102–105` nhà, `L14 DC 202–218 / SP 76–88 / Render 1.76–2.92 ms`, `L05 Plan SP = 38` (`+0` DC/SP), khung `U-89 4/4 PASS`, L1–L5 `5/5 WIN Đ1` (`99.5–100.0 %`), 7 PNG `unity/mac-shots/u190/` (`857–916 KB`).
- **3. `U-120b` v3 (mẫu 2 gói cứu thua dưới `Continue?`, `0` đổi code runtime):** đã kiểm mắt đủ 5 tệp `unity/mac-shots/u120b-demo/v3-01..05` (`501–709 KB`), cập nhật `QUEUE.md` → `chờ Khai chọn v3 A hay B` & ghi `NEEDS_REVIEW.md`.
- **Hồi quy & hồ sơ:** `uxtour.cs 27/27` (`61 s`, `biggest 245 KB`, `save same True`, `0` lỗi Console), báo cáo `reports/research-20261222-u190-u191.md`, đã cập nhật `QUEUE.md`, `NEEDS_REVIEW.md`, `handoff.md`, đã thoát Play Mode.
- **Lượt kế tiếp (sau khi Claude chấm `U-191` + `U-190`):** ưu tiên 3 mã `ready` kế tiếp của Gemini: **`U-195`** (chữ màn thua: sửa `"piers"` trong `ftip` L14 & nút `"Skip"` rõ nghĩa) + **`U-196`** (5 chấm tiến độ trên nút Chest ở Home + Shop ví 700 rõ giá trắng / thiếu bao nhiêu) + **`U-192`** (mái `tdeck` L33 chi tiết, bớt trắng chói) → tiếp **`U-193`** (khung camera L33); hoặc gắn `U-128` v2 / `U-120a` v2 / `U-120b` v3 nếu Khai đã chốt; `U-187` chờ `U-182` Claude PASS.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 18:45 (Hoàn tất trọn 3 mã U: chốt hồ sơ **`U-128` Mẫu D v2** chờ Khai duyệt + triển khai & kiểm chứng **`U-139`** Bố cục B màn OOPS & thua thường vào Unity + hoàn tất **`U-120a` v2** 2 phương án 3 booster & nút tròn kiểu đồ chơi chờ Khai chọn; `iap.cs OK 347`, `uxtour 27/27`, L1–L5 `5/5 WIN Đ1`, `0` lỗi Console)

- **1. `U-128` Mẫu D v2 (`c7086216`, đã gộp từ `wt-gemini` `09be1a60`):** đã kiểm ảnh 100 % & 200 % (`compare-D-v2-all.jpg`, `zoom200-D-v2.png`), cập nhật `U-145` & `U-117d` → `done PASS`, `U-128` → `chờ Khai xem v2`, và ghi `NEEDS_REVIEW.md`.
- **2. `U-139` Bố cục B màn OOPS & thua thường (`0a0b9efe`, bàn giao Claude chấm):** triển khai vào `Overlays.Lose` + `CityBlastAssetPipeline.cs` + 5 sprite mới & `.meta` (`ui-panel-lose-b`, `ui-header-lose-red`, `ui-btn-teal-rect`, `card-keep-hospital-cracked`, `card-keep-school-cracked`, `AuditMobileTextureSettings 143/143 bad=0`). Kiểm chứng Unity (`1080×1920` & `uxtour 1320×2868`): `iap.cs OK 347`, `ov=0` cả 5 trạng thái (`backHomeH=32`, `skipH=32`), callback `Use Safety Net`→`onRetryNet` / `Try Again`→`onRetry` / `Back to Home`→`onHome` đúng 100 %, L1–L5 `5/5 WIN Đ1` (`95.7–100.0 %`), `uxtour 27/27` (`61 s`, `save same True`), `0` lỗi / `0` warning Console. Báo cáo: `reports/research-20261222-u139.md`, 5 ảnh `mac-shots/u139-impl/`.
- **3. `U-120a` v2 (3 Booster & nút tròn kiểu đồ chơi hybrid-casual, `0` đổi code runtime):** vẽ mới hoàn toàn **Option A (`Sunny Toy Pop` — Star Ball / Turquoise Dome / Toy Mega Hammer)** & **Option B (`Candy Arcade Pop` — Candy Ball / Mint Energy Dome / Star Comet)** kèm nút tròn viền dày đủ 5 trạng thái; xuất 5 tệp `mac-shots/u120a-demo/v2-01..05` (`299–916 KB`, gồm HUD L20, PreLevel, Shop, 5 trạng thái, 180/60 px & GIF) + 6 PNG RGBA `512×512` sẵn ở `run/u120a-v2-assets/`, báo cáo `reports/research-20261222-u120a-v2.md`, cập nhật `QUEUE.md` & `NEEDS_REVIEW.md`.
- **Lượt kế tiếp (sau khi Claude chấm `U-139`):** ưu tiên `U-120b` (mẫu gói cứu thua theo Đối thủ A) + `U-191` (sửa vạch mốc Piggy 1,500 không đè chữ `2,850 / 5,000` trong Shop) → `U-192` (mái `tdeck` L33) → `U-193` (khung camera L33); hoặc gắn `U-128` v2 / `U-120a` v2 nếu Khai đã chốt; `U-187` chờ `U-182` Claude PASS.

---

# notes-gemini — cập nhật PREP 2026-12-22 19:08 (`wt-gemini`, đã đồng bộ `cg-good-20261222-184646-27824-29277` và chuẩn bị trọn bộ **`3/3` mã U ≤ trần 3**: **`U-191`** Piggy Bank + **`U-120b` v3** mẫu 2 gói cứu thua + **`U-190`** cảnh nền phố 360° quanh lô; Roslyn `TYPECHECK OK` 25/25 file `0` lỗi, `0` Unity MCP, `0` chạm `QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md` — DỪNG PREP chờ gộp)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261222-184646-27824-29277` (`d349d8b8`, `U-128` + `U-139` + `U-120a` đã PASS). Đã `git merge cg-good-20261222-184646-27824-29277` (`1acf0408`, `0` xung đột, KHÔNG merge `ws-unity` trực tiếp).
- Đủ trọn **3/3 mã U** (`U-191`, `U-120b`, `U-190`) — dừng PREP theo luật `≤ 3` mã U / lượt build.
- Kiểm biên dịch toàn bộ `25` tệp `Assets/Scripts/*.cs` bằng Unity `6000.7.0f1` Roslyn `csc.dll`: **`TYPECHECK OK`** (`EXIT: 0`, `0` lỗi, `0` warning).

## 2. Chi tiết 3 việc đã chuẩn bị trong `wt-gemini` (`3/3` mã U)
1. **`U-191` (`c6097832`, `Screens.cs` phần nhìn — UX vòng 7):**
   - Trong thẻ **Piggy Bank** của Shop (`pgCard` `104→110 pt`), đưa chữ **`"2,850 / 5,000"`** (`pgBarTxt`, `11 pt` `UI.bodyBold` `C.Ink`) lên **hàng phía trên thanh tiến độ** (`anchor y 0.50..1.00`), đặt thanh tiến độ `pgTrk` xuống nửa dưới (`anchor y 0.00..0.46`, ~`13.8 pt`) với vạch mốc `1,500` (`minTick`) nằm gọn trong thanh → vạch `1,500` không bao giờ cắt ngang chữ số ở bất kỳ mốc xu nào (`0`, `1,500`, `2,850`, `5,000`). Không đổi giá, điều kiện mở, logic `SyncPiggyBank`, hay tên node `iap_piggy`/`buyPiggy`.
2. **`U-120b` v3 (`506b04c6`, phần gói cứu thua dưới `Continue?`, CHƯA thay vào game — Khai 22/12 10:2x + UX vòng 7):**
   - Vẽ mới 3 tài nguyên 3D đồ chơi tách nền sạch (`unity/.loop/run/u120b-v3-assets/`, gitignore): `hero-rescue-pack.png` (`768×768`, TNT + núi xu `$` 0 sao + Ball đồ chơi), `hero-rescue-mega.png` (`768×768`, thùng đồ nghề vàng-xanh tràn TNT + Ball + vòm pha lê Safety Net), `ic-coin-pile-dollar.png` (`512×512`).
   - Dựng 2 phương án **Option A ("Vibrant Toy Pop")** và **Option B ("Warm Cream Showcase")** đủ cả 2 trang **`Rescue Pack $3.99`** & **`Rescue Mega $5.99`** đúng 100 % món/giá trong `Economy.cs`, áp đủ góp ý Khai + UX vòng 7: nền tối `66 %`, nhãn `Win: [$] 50`, viền men vàng đồ chơi mềm (`0` chrome), nút giá vàng cam bóng có ánh chạy tách biệt với `Play On` xanh lá, chấm trang `● ○ ›` gọn góc trên phải.
   - Đủ 5 tệp bàn giao tại `unity/mac-shots/u120b-demo/` (`501–709 KB < 1 MB`, `0` tên/ảnh đối thủ): `v3-01-compare-old-A-B-pack.jpg`, `v3-02-compare-A-B-mega.jpg`, `v3-03-cards-closeup-A-B.jpg`, `v3-04-zoom200-polish.png`, `v3-05-anim-rescue-swipe.gif`, kèm báo cáo `unity/.loop/reports/research-20261222-u120b-rescue.md`.
3. **`U-190` (`CityBackdrop.cs` phần nhìn — UX vòng 7, cảnh nền phố đủ 360° quanh lô):**
   - Mở rộng mạng đường nhựa 2 làn (`BuildRoadNetworkMesh`: 4 đại lộ giao cắt khít không z-fighting gộp thành **1 Mesh `BackRoad`** giữ nguyên `vRoad = curLotR + 6.8` ở `+fwd` và đặt `vRoadSide = max(curLotR + 12.5, 27.0)` ở `±right`/`-fwd` để đáy cỏ mở màn `q0` dưới nút `BLAST!` sạch nguyên như cũ) + vỉa hè 4 phía gộp thành **1 Mesh `SidewalkNetwork`** (**giảm `-1` Draw Call** so với 2 box cũ!).
   - Rải hàng rào gỗ, đèn đường, xe taxi/van, cây xanh gần/trung/xa cho đủ 3 hướng phụ (`+right`, `-fwd`, `-right`) bằng chính `EmitProp` vào **`AtlasProps` + `AtlasPropShadows` (`+0` DC)**, lọc `IsOnRoadCorridor` không đè mặt đường.
   - Xây tiếp khu phố low-poly đủ 6 kiểu kiến trúc + cửa sổ kính phản chiếu cho 3 hướng phụ trong `BuildNeighborhoodBatches`, phân hoạch góc phần tư `|su| <= sv * 0.94` không chồng chéo và giữ hành lang công viên trung tâm trên `Row 1–2` (`|su| ≥ max(17, lotR*0.85)`) để camera orbit ở mọi góc không bị che; gộp toàn bộ vào **`CityTownFarBatch` + `CityWinBatch` (`+0` DC, `0` shadow caster)**, thêm thuộc tính chẩn đoán `BackdropHouseCount`.

## 3. Checklist kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` cảnh báo, `0` `.meta` mới cần commit), sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm chứng **`U-191`** trong Unity (`Phone 1080×1920`, đọc ở `393 px`):** mở Shop với `piggy = 2,850` (và kiểm thêm `900` & `5,000`), chụp `unity/mac-shots/u191/after-shop-piggy.png`, xác nhận `"2,850 / 5,000"` nằm hẳn trên thanh, vạch `1,500` không cắt chữ, `ov = 0`, `iap.cs OK`.
3. **Kiểm chứng **`U-190`** trong Unity (`Phone 1080×1920`, `Quality = 2`):**
   - Chụp **`L14`** ở đủ **4 hướng xoay (`q0 / 90° / 180° / 270°`) + lúc nổ** và **`L05` màn thắng** vào `unity/mac-shots/u190/`: xác nhận (a) `q0` không đổi, đáy cỏ thoáng sạch, khung `U-89` PASS; (b) mọi hướng xoay 90°/180°/270° đều thấy rõ đường nhựa + vỉa hè + cây + phố 360° phía sau, `0` nhà đè đường hay chắn giữa camera và toà mục tiêu; (c) đo `SP`, `DC`, `Render ms`, `BackdropHouseCount` xác nhận hiệu năng không tụt (`DC` không tăng).
4. **Hồi quy & bàn giao:** L1–L5 P+B `5/5 WIN Đ1`, chạy lại `uxtour.cs` nếu `index.md` cũ > 3 giờ, khôi phục `blastRush.save.v2`, thoát Play Mode; ghi report `reports/research-20261222-u190-u191.md`, cập nhật `QUEUE.md` (`U-191` & `U-190` → `awaiting test`, `U-120b` → `chờ Khai chọn v3 A hay B`), `NEEDS_REVIEW.md` (trỏ `U-120b` v3) & `handoff.md` (cho Claude chấm `U-191` + `U-190`), commit & `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 17:22 (Hoàn tất kiểm & bàn giao **`U-145`** lối mua khi thiếu xu + **`U-117d` Bước 2** icon xu `$`, tiêu đề `CLEARED!` & `Level Chest!` font tròn viền 16 góc mượt, bảng chữ phần nhìn; `iap.cs OK 347`, `uxtour 27/27`, L1–L5 `5/5 WIN Đ1`, `0` lỗi Console)

- Đã refresh Unity (`6000.7.0f1`), compile sạch (`0` lỗi Console, `0` `.meta` mới), phát hiện và sửa gọn 1 lỗi xuống dòng `"Daily Gift · Day 1/7"` trong `Overlays.CoinShortage` thành 2 dòng sạch (`"Daily Gift"` + `"+40 Coins · Day 1/7"`), và kiểm chứng trọn bộ `U-145` + `U-117d` Bước 2:
  - **`U-145`:** `7` ảnh tại `unity/mac-shots/u145/` (`593–944 KB`), kiểm đủ: Shop ví `700` vs Net `750` (nút màu tươi, giá `#FFD4D4`, chỉ `Sky Strike` Lv.31 xám `locked`), popup `"Need 50 more coins"` có `+1,000 Coins` + `Daily Gift` (`ov = 0/76`), nhận Daily ví `620→660` tự cập nhật `"Need 90 more coins"` & ẩn Daily (`ov = 0/74`), mua mock `+1,000 Coins` (`simBuy`) tự đóng và quay lại đúng `bst_net` (`1,700`, giá `#FFFFFF`, `scrollY = 0.375`), và luồng `GetMore(Net)` quay lại đúng `GetMore` giá trắng (`ov = 0/19`).
  - **`U-117d` Bước 2:** `13` ảnh tại `unity/mac-shots/u117d/` (`134–912 KB`, gồm 2 ảnh cắt phóng 200 % `12-zoom200-cleared.png` & `13-zoom200-chest.png`), `ov = 0` mọi màn (`Home`, `Shop`, `PreLevel`, `HUD`, `Win`, `Level Chest`, `Lose`, `Pause`, `Settings`, `Map`); đồng xu vàng `$` tách biệt hẳn `ic-star.png` rương; tiêu đề `CLEARED!` & `Level Chest!` font tròn viền 16 góc mượt không bậc thang.
  - **Hồi quy & hồ sơ:** `iap.cs OK 347` (`save same: True`), L1–L5 P+B `5/5 WIN Đ1` (`98.1 / 97.5 / 100.0 / 95.5 / 99.5 %`), `uxtour.cs 27/27` (`61 s`, `biggest 244 KB`, `save same True`, `0` lỗi Console), đã ghi `reports/research-20261222-u145-u117d.md`, cập nhật `QUEUE.md` & `handoff.md`, đã thoát Play Mode.
- **Lượt kế tiếp:** chờ Claude chấm `U-145` + `U-117d`. Sau khi PASS, thứ tự việc `ready` tiếp theo của Gemini: `U-128` (sửa 2 chỗ mẫu D: giảm bóng kim loại sang đồ chơi mềm & nới dải Hard/Boss + thẻ BONUS, gửi ảnh Normal/Hard/Boss) → `U-120a` (vẽ lại 3 booster + nút theo phong cách đồ chơi Đối thủ A, gửi 2 PA); `U-187` chờ `U-182` Claude PASS.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 10:03 (Hoàn tất **`U-141` Đợt 6 cuối (`12` lượt `+1 moi`) — đóng tròn `30/30` màn `L01–L30`** `ce77009d`, đánh dấu `U-183` `done PASS`; tạm lùi `U-145` sạch vì Unity Editor tắt lúc `09:55`)

- **Đã hoàn tất & commit `U-141` (`ce77009d`):**
  - Chạy trọn **`12` lượt chơi mù `+1 moi`** (`q0` không xoay, `Phone 1080×1920`, `Quality = 2`, giãn nhịp `0.42 s`, `0` đọc `L.sol`/`plan`/`bid`/spec, `0` phím `P`, `0` lỗi Console, `saveSame = True` `1562/1562`, `Q = 5`, đã thoát Play Mode): **`12/12` WIN** (`L16 99.5%`, `L17 91.9%`, `L18 99.6%`, `L19 94.9%`, `L21 100.0%`, `L22 85.6%`, `L23 96.8%`, `L24 92.7%`, `L25 100.0%`, `L26 100.0%`, `L27 97.5%`, `L29 96.7%`) và **`0/3` OOPS** trên `L17/L19/L26` nhờ dấu nhà xanh `U-183`!
  - Khép tròn **`30/30` màn `L01–L30`** đạt `≥ 10` lượt trong `unity/.loop/metrics/runs.csv` (`311` dòng tổng); xuất báo cáo tổng kết `unity/.loop/reports/u141-20261222-final-L01-L30.md`; cập nhật `QUEUE.md` (`U-183` → `done PASS`, `U-141` → `done 30/30`) & `NEEDS_REVIEW.md` (danh sách tổng hợp `TESTER.md` §5: `L15`/`L28`/`L10`/`L08`/`L09` đã có việc Claude `ready`; còn `L24`, `L19`, `L18` và theo dõi OOPS `L17`/`L26` sau `U-185`).
- **Trạng thái `U-145` (thiếu xu mở popup `"Need N more coins"`):**
  - Đã soạn trọn bộ `U-145` trong `Overlays.cs` (`Overlays.CoinShortage` + sửa `GetMore` giữ màu xanh, giá đỏ nhạt `#FFD4D4`/viền `#8E1519`, mua xong quay lại đúng món) và `Screens.cs` (Booster Bundle + 3 Booster giữ màu vàng/xanh khi mở khoá, chỉ món khoá mới xám `ShopLockButton`, `ShowShop(focusCardName)` cuộn & nháy đúng món sau khi nạp xu/nhận Daily Gift).
  - Tuy nhiên **Unity Editor tắt gọn lúc `09:55`** (`unity/CityBlastU/Logs/Editor.log`: `ShutdownInProgress`, `mcpforunity://instances` trả `instance_count: 0`) ngay khi vừa gọi `refresh_unity`, nên không thể biên dịch/kiểm hình trong Unity. Đã hoàn trả sạch `Overlays.cs` và `Screens.cs` về `HEAD` (không để code chưa biên dịch trên `ws-unity`) và lưu báo cáo sự cố vào `NEEDS_REVIEW.md`.
- **Lượt kế tiếp:**
  - Nếu **PREP** (`wt-gemini`): chuẩn bị sẵn code `U-145` (`Overlays.cs`, `Screens.cs`) trong `.wt/gemini` (nhớ biên dịch thử hoặc kiểm kỹ cú pháp, giữ `U-187` chờ `U-182` PASS, sau `U-145` mới tới `U-117d` Bước 2).
  - Nếu **GO** (khi Unity `CityBlastU` mở lại): triển khai, kiểm chứng và bàn giao `U-145` (`wallet=700` vs `Net=750` → `"Need 50 more coins"` + gói xu `1,000` + Daily Gift chưa nhận → mua xong quay lại đúng `bst_net` / `GetMore`).
# notes-gemini — cập nhật PREP 2026-12-22 17:32 (`wt-gemini`, chuẩn bị trọn bộ ảnh duyệt **`U-128` Mẫu D v2** theo 2 góp ý của Khai 22/12 — bóng đồ chơi mềm + rộng thoáng dải Hard/Boss & thẻ BONUS `$`, `0` Unity MCP, `0` chạm code runtime/`QUEUE.md`/`handoff.md`/`NEEDS_REVIEW.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: 992e8b17` (`U-145` + `U-117d` Bước 2 của Gemini, Claude đang chấm `1aa656f4`), `last_good_tag: cg-good-20261222-092552-27824-3029` (đã có sẵn trong `wt-gemini` từ `df56dc20`). Theo luật 18/12: **KHÔNG merge `ws-unity`** khi đang có commit chờ chấm.
- Việc `ready` kế tiếp đúng thứ tự Khai duyệt sau `U-117d` là **`U-128` Mẫu D v2** (*"Gửi ảnh Normal/Hard/Boss trước khi thay hẳn"*): chỉ thêm ảnh mới vào `unity/mac-shots/u128-demo/` + báo cáo `unity/.loop/reports/research-20261222-u128-v2.md` (**`0` đổi file `.cs`/asset/scene** → **`0` nguy cơ xung đột merge** với `992e8b17` và vẫn bảo toàn trần `≤ 3` mã U ngay cả khi `992e8b17` cần sửa).

## 2. Chi tiết đã chuẩn bị cho **`U-128` Mẫu D v2** trong `wt-gemini`
- **Sửa 2 mục Khai góp ý 22/12 (`reports/research-20261222-u128-v2.md`):**
  1. **Bỏ hẳn bóng sắt/kim loại → bóng mềm kiểu đồ chơi thống nhất:** thay ống kim loại đa vạch bằng viền men vàng ấm mềm (`#FFF099 → #FFD24C → #F8A825 → #E58416`) đồng nhất trên cả 5 chi tiết (khung, thanh tiêu đề, nút `Play`, nút `X`, thẻ `BONUS`), đổi ghim thép thành khoen vàng ấm đồ chơi, thanh tiêu đề chuyển bóng gối mềm, chữ `Level 12/14/30` canh giữa dọc chuẩn xác.
  2. **Mở rộng dải `Hard Level!` / `Boss Level!` & thẻ treo `BONUS`:** tăng vùng đệm trên khay booster từ `~62 px → 174 px` với pill lõm phồng `594×102 px` (`+36 px` đệm trên/dưới), mở rộng thẻ `BONUS` lên `256×304 px`, thay đồng xu sao cũ bằng đồng xu vàng `$` thật (`ic-coin-gold.png`, `94×94 px`), số `+50` / `+100` thoáng rộng hai bên & đáy (`≥ 28 px`), đồng bộ bố cục booster `U-181` (`Tap to Use`, viền xanh chọn) & nền Home mới sau `U-117d`.
- **7 tệp kiểm chứng trong `unity/mac-shots/u128-demo/` (toàn bộ `206–787 KB < 1 MB`, `0` ảnh/tên đối thủ, đã kiểm bằng mắt đủ 100 % & 200 % pixel thật):**
  - `compare-D-v2-all.jpg`, `compare-D-v1-vs-v2.jpg`, `style-D-v2-{normal,hard,boss}.jpg`, `zoom200-D-v2.png`, `anim-style-D-v2-hard.gif`.
- **PNG gốc `1320×2868` & linh kiện tách nền sẵn sàng gắn Unity** lưu tại thư mục gitignore `unity/.loop/run/u128-assets/`.

## 3. Việc cần làm ở lượt `GO ROLE=build` kế tiếp (sau khi `wt-gemini` được gộp)
1. Kiểm `STATE.md`/`QUEUE.md`: nếu `992e8b17` đã PASS, đánh dấu `U-145` & `U-117d` → `done`, cập nhật **`U-128`** → `chờ Khai xem v2` và ghi 1 dòng gọn vào `NEEDS_REVIEW.md` trỏ tới `unity/mac-shots/u128-demo/compare-D-v2-all.jpg`, `compare-D-v1-vs-v2.jpg`, `zoom200-D-v2.png`, `anim-style-D-v2-hard.gif` (kèm báo cáo `reports/research-20261222-u128-v2.md`).
2. Làm tiếp việc `ready` kế tiếp trong hàng đợi Gemini: **`U-120a`** (vẽ lại 3 booster + nút tròn playful kiểu đồ chơi, bỏ hình quân sự — 2 phương án cho Khai chọn) và/hoặc **`U-139`** (triển khai bố cục B màn OOPS/thua mà Khai đã chọn 22/12).

---

# notes-gemini — cập nhật PREP 2026-12-22 13:35 (`wt-gemini`, đã đồng bộ `cg-good-20261222-092552-27824-3029`, chuẩn bị xong 2 mã U `≤ 3`: **`U-145`** + **`U-117d` Bước 2**, Roslyn `TYPECHECK OK`, `0` Unity MCP, `0` chạm `QUEUE.md`/`handoff.md`/gameplay)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261222-092552-27824-3029` (`ea1d2fa7`). Theo luật 18/12, đã `git merge cg-good-20261222-092552-27824-3029` (`df56dc20`, `0` xung đột code/asset; chỉ lấy bản `cg-good` cho `notes-gemini.md`), **KHÔNG merge `ws-unity` trực tiếp**.
- Thứ tự hàng đợi Gemini `ready`: `U-187` đang chờ `U-182` của Claude PASS → làm 2 việc kế tiếp theo đúng thứ tự Khai duyệt 22/12: **`U-145`** (`0dd5f4c6`) và **`U-117d` Bước 2** (`693ad758`), dừng ở `2 ≤ 3` mã U chờ gộp.
- Chỉ chạm đúng vùng art & phần nhìn file chung (`ic-coin-gold.png`, `ic-coin.png`, `UIKit.cs`, `Hud.cs`, `Screens.cs`, `Overlays.cs`), `0` `.meta` mới, `0` đổi `Economy.cs`/`Game.cs`/`App.cs`/`Save.cs`/tên nút `iap.cs`/`uxtour.cs`.
- Biên dịch thử toàn bộ `Assets/Scripts/*.cs` bằng Unity 6 Roslyn `csc.dll` (`6000.7.0f1`): **`TYPECHECK OK`** (`0` lỗi, `0` warning mới).

## 2. Chi tiết đã chuẩn bị trong `wt-gemini`
1. **`U-145` (`0dd5f4c6`, `Screens.cs` + `Overlays.cs`) — Thiếu xu thì có lối mua, không còn ngõ cụt:**
   - **Chỉ món chưa mở khoá mới xám (`ShopLockButton`, nút `locked`):** Shop `Booster Bundle` (`bundleDeal` khi `unlockedBoosterCount == 0` chuyển sang `ShopLockButton`) và 3 Booster (`bst_wreck`/`bst_net`/`bst_sky` khi `!isUnlocked`) giữ nút xám `Lv.N`; khi đã mở khoá mà thiếu xu, giữ nút màu vàng/xanh tươi (`ui-btn-gold-rect`/`ui-btn-green-rect`) với giá đỏ nhạt `#FFD4D4` viền `#8E1519` (kể cả `Overlays.GetMore` mở nút `buy.interactable = true` + giữ xanh!).
   - **`Overlays.CoinShortage(cost, itemName, onReturn)`:** tính đúng `shortfall = cost - Save.D.coins` (`"Need 50 more coins"` khi ví `700` vs Net `750`), chọn tự động **gói xu nhỏ nhất trong `Iap.Coins` đủ bù** (`coins_1` `1,000` cho `50`, `coins_2` `2,800` cho `1,250`...) qua `BuyInline(...)`, và hiện thêm thẻ **`Daily Gift`** (`"Free"`, dùng `Screens.ClaimDailyGiftNow()` ghi 1 lần `Save.Write`) khi quà ngày hôm nay còn chưa nhận và có xu.
   - **Quay lại đúng món sau khi nạp xu / nhận quà:** `Screens.ShowShop(string focusCardName)` tự cuộn `ScrollRect` và `UI.Bump` đúng thẻ (`bst_net`, `bundleDeal`...); từ `GetMore` tự mở lại đúng `GetMore(b, bought)` với ví mới (giá chuyển trắng sẵn sàng mua). Nếu nhận quà ngày mà vẫn thiếu xu, tự cập nhật lại `CoinShortage` với số thiếu mới (và ẩn thẻ quà ngày đã nhận).
2. **`U-117d` Bước 2 (`693ad758`, `ic-coin-gold.png`, `ic-coin.png`, `UIKit.cs`, `Screens.cs`, `Overlays.cs`, `Hud.cs`):**
   - **Đổi icon xu từ ngôi sao sang đồng xu (`256×256` RGBA PNG, giữ nguyên `.meta` GUID):** vẽ lại `ic-coin-gold.png` và `ic-coin.png` bằng CoreGraphics vector supersampled (`512→256`) thành đồng xu vàng bóng dập nổi `$`, viền navy `#132656` và ánh 4 cánh đồng bộ `ic-coin-stack.png` & đồng xu `$` trên mái gian hàng Shop (`0` ngôi sao). `ic-star.png` giữ riêng cho 5 mốc rương `Next Chest` (khớp khoá sao trên rương thép).
   - **UX vòng 7 — tiêu đề `CLEARED!` & `Level Chest!` font tròn, viền dày mượt:** nâng cấp `CartoonOutline` (`UIKit.cs`) lên vòng **16 góc tròn** (`Dirs16`) + bóng đổ 2 tầng liền khối khi `thickness > 2.2f` (hết bậc thang 8 góc & hết bóng lệch); đổi cả 8 chữ cái `CLEARED!` (`Overlays.cs`, `fontSize 48/51/54`, `thickness 4.2`) lẫn `"Level Chest!"` (`fontSize 40`, `thickness 3.8`) sang `UI.bodyBold` (cùng font tròn của nút).
   - **Thay bảng chữ phần nhìn (Title Case + thuật ngữ thống nhất):** Home (`Area a · i/10`, `Chest`/`No Ads`/`Daily`/`Boosters`, `Level N`, `Play`/`Hard`/`Boss`, `+N Coins`, tab `Shop`/`Home`/`Map`), Map (`City Map`, `Hard`/`Boss`, `Level N`), Settings (`Settings`, `Confirm Boosters`, `Reduce Motion`, `Done`, `Reset Progress`, `Reset All Progress?`), Daily & Chest modals, Shop (headers, `Free`/`Claimed`, `Limited 48h`, `Ends`, `Remove Ads`, `Piggy Bank`, `Open Now`/`Full!`, `Min 1,500`, `Demolition Pack`/`Mega Pack`/`Booster Bundle`, `Popular`/`Best Value`, `Restore Purchases`, `Lv.N`), PreLevel (`Hard/Boss Level N`, `Reward +N Coins`, `Select Boosters:`, `Play`, `Tap to Use`), Win (`+N More` giữ nguyên số xu thật `U-181(4)`, `Next Level`, `Next Chest`, `Chest Ready! +100`, `1 more to open!`, `Next: X at Lv.N`), Lose (giữ `"OOPS!"` theo Khai `U-139`, `"Continue?"`/`"So Close!"`, `"Keep the Blue Building standing!"`, `"Add +N TNT for this level!"`, `"Free +N TNT"`, `"Try Again"`, `"Skip"`, `"Hold to See"`), Pause (`Paused`/`Restart`/`Home`/`Resume`), New/Unlock/GetMore (`New: X`, `"Keep it standing!"`, `"Extra tough!"`, `Got It`, `New Booster!`, `Claim ×2`, `Free +1`, `Used for this level`, `Not Now`), Moment pill (`Blast Again!`/`Swipe to Turn`), HUD (`Level N`/`Hard · Lv.N`/`Boss · Lv.N`, `Tap to place TNT`/`Tap to Swing`/`Tap to Strike`/`Net Ready — Tap BLAST!`, giữ `BLAST!`/`BLAST`/`3×`). *(Chuỗi nằm trong `Game.cs`/`Economy.cs`/`App.cs` & 30 câu thẻ vào màn thuộc phần Claude nối riêng theo bảng `U-117d`.)*

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (~20–25 phút)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` cảnh báo, `0` `.meta` mới), kiểm `AuditMobileTextureSettings()`, sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm & chụp ảnh `U-145` (`unity/mac-shots/u145/`):**
   - Ví `700` vs Net `750` (và Bundle `950`/`1,450`) trong Shop: nút vẫn có màu, giá đỏ nhạt, món khoá (`Sky Strike` Lv.31) xám riêng biệt; bấm Net → popup `"Need 50 more coins"`, hiện gói `1,000 Coins` + `Daily Gift` chưa nhận; thử nhận `Daily Gift` (`+40` → ví `740`, cập nhật `"Need 10 more coins"`, ẩn Daily); thử mua `1,000 Coins` (mock) → ví `1,740`, tự đóng và cuộn/nảy đúng thẻ `bst_net` (giá trắng).
   - Kiểm tương tự từ `Overlays.GetMore` (từ HUD `+` / PreLevel `+`): nút xanh bấm được, giá đỏ nhạt → `CoinShortage` → mua xong quay lại đúng `GetMore` với giá trắng.
3. **Kiểm & chụp ảnh `U-117d` (`unity/mac-shots/u117d/`):**
   - Home, Shop, HUD, Win (`11-win-b`), Level Chest (`12-win-c`), Lose, PreLevel, Settings, Pause ở `Phone 1080×1920` (và kiểm cắt 200 % chữ `CLEARED!` & `Level Chest!` không còn hẹp hay bậc thang; đồng xu vàng `$` tách biệt hẳn ngôi sao rương `Next Chest`; `ov=0` không tràn chữ ở `393 px`).
4. **Hồi quy & chốt:** chạy `iap.cs` (`OK`), chạy lại `uxtour.cs` (`27/27`, ảnh mới cho tester UX/UI), kiểm L1–L5 P+B `5/5 WIN Đ1`, khôi phục `blastRush.save.v2`, thoát Play Mode, ghi report `research-20261222-u145-u117d.md`, cập nhật `QUEUE.md` (`U-145`, `U-117d` → `awaiting test`) & `handoff.md`, commit và chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 09:25 (Hoàn tất kiểm & bàn giao **`U-183`** UX vòng 6: dấu nhận diện nhà xanh suốt pha đặt TNT + dời toast dưới nhãn `85%`, cập nhật `uxtour` `27/27`, `0` lỗi Console)

- Đã refresh Unity, compile sạch (`0` `.meta` mới, `0` lỗi Console), và kiểm chứng đầy đủ bản PREP **`U-183`** (`CityBackdrop.cs`, `Hud.cs`, `UIKit.cs` — `0` đổi `Game.cs`/`Sim.cs`/collider/`TopInsetCss`) trên `Phone 1080×1920` (`Quality = 2`) và `uxtour.cs` (`1320×2868`, safe area `62 pt`):
  - **`U-183(1)` Nhà xanh suốt pha đặt TNT:** chụp đủ 6 màn (`L15, L19, L20, L26, L28, L33`) sau `> 2.3 s` (`keepIntroT = 0.00 s`) → vòng sáng xanh dưới chân (`KeepZoneHalo`, 1 Mesh / +1 DC) + khiên tròn trắng-xanh `28×28 pt` trên nóc đọc rõ ngay lập tức, khung `6/6 PASS`, không che TNT; `L20`/`L26` vào `Boom` và `GoHome` ẩn sạch (`haloVis = False`, `shields = 0`); `L15` OOPS (`11.1%`) giữ nguyên pill cam `11%`; `L20` `Save.D.rm = true` tĩnh tuyệt đối (`dA = 0, dY = 0`).
  - **`U-183(2)` Toast không đè thanh `%`:** `L20` `"Safety Net off"` & `L26` `"Protected! Hands off."` đều nằm dưới đáy `85%` **`+15.8 px`** (`ovMeter = False, ov85 = False`), xác nhận trực quan trên `mac-shots/uxtour/18-ball.jpg` dưới safe area iPhone `62 pt`.
  - **Hồi quy & hồ sơ:** L1–L5 P+B `5/5 WIN Đ1` (`99.1 / 98.9 / 100.0 / 95.7 / 99.4 %`), `uxtour.cs` `27/27` (`62 s`, `biggest 244 KB`, `saveSame = True`, `0` lỗi Console), báo cáo `reports/research-20261222-u183.md`, `11` PNG `mac-shots/u183/`, đã cập nhật `QUEUE.md` (`U-183` → `awaiting test`) & `handoff.md`.
- **Lượt kế tiếp:** chờ Claude chấm `U-183`. Sau khi `U-183` PASS, lượt build tiếp theo chạy **`U-141` Đợt 6 cuối (`12` lượt)**: `+1 moi` cho `L16–L19, L21–L27, L29` để khép tròn `30/30` màn (hoặc việc art `ready` mới nếu Khai/Lead vừa mở).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 07:12 (Hoàn tất **`U-141` Đợt 5: `20` lượt chơi mù `L03` (`+4`), `L04` (`+4`), `L05` (`+4`), `L12` (`+4`) & `L13` (`+4`)** đóng tròn `10/10` cả 5 màn — hoàn tất trọn bộ `L01–L15`, tổng **`18/30`** màn, `0` sửa code/asset/scene)

- Tiếp tục việc `ready` duy nhất của Gemini trong `QUEUE.md` là **`U-141` Đợt 5 (`20` lượt chơi mù thật trên Unity `Phone 1080×1920`, `Quality = 2`, `0` sửa code/asset/scene, `0` lỗi / `0` cảnh báo Console, `saveSame=True` `1562/1562`, `Q=5`, đã thoát Play Mode)**:
  - **`L03 Clock House` (`10/10` đóng đo):** **`10/10` WIN** (`4/4` lượt mới thắng `89.9–99.9 %`, TNT TB `12.0/18`) — **ĐẠT RẤT TỐT**.
  - **`L04 Pile Light` (`10/10` đóng đo):** **`10/10` WIN** (`4/4` lượt mới thắng `92.0–95.7 %`, TNT TB `16.0/18`, dạy rõ cột gạch dày cần `2` TNT/cột) — **ĐẠT RẤT TỐT**.
  - **`L05 Red Barn` (`10/10` đóng đo):** **`10/10` WIN** (`4/4` lượt mới thắng `97.9–100.0 %`, `moi #2` thắng 2 đợt dư `8/22` TNT) — **ĐẠT RẤT TỐT**.
  - **`L12 Tiered Pagoda` (`10/10` đóng đo):** **`10/10` WIN** (`4/4` lượt mới thắng `94.0–100.0 %`; `gioi #1` thắng Đ1 **`100.0 %`** chỉ **`6/24`** TNT) — **ĐẠT RẤT TỐT**.
  - **`L13 Deco Steps` (`10/10` đóng đo):** **`10/10` WIN** (`4/4` lượt mới thắng `91.6–100.0 %`; `gioi #1` domino `A→B→C` Đ1 **`91.6 %`** chỉ **`4/24`** TNT) — **ĐẠT RẤT TỐT**.
  - Hồ sơ: `unity/.loop/metrics/runs.csv` (+20 dòng), `unity/.loop/reports/u141-20261222-L03-L04-L05-L12-L13.md`, cập nhật `QUEUE.md` (`U-141`). Không màn nào chạm mục 5 `TESTER.md`.
- **Đợt 6 cuối của `U-141` (`12` lượt — khép tròn `30/30` màn!):** `+1 moi` cho `L16, L17, L18, L19, L21, L22, L23, L24, L25, L26, L27, L29` (xong Đợt 6 là đóng `U-141` → `done` và lập danh sách tổng hợp toàn bộ màn chạm mục 5 trên `L01–L30`!). Nếu Khai/Lead duyệt việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) thì ưu tiên triển khai việc art trước.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 06:16 (Hoàn tất **`U-141` Đợt 4: `19` lượt chơi mù `L09` (`+7`), `L15` (`+7`), `L01` (`+4`) & `L02` (`+1`)** đóng tròn `10/10` cả 4 màn — tổng **`13/30`** màn, `0` sửa code/asset/scene)

- Tiếp tục việc `ready` duy nhất của Gemini trong `QUEUE.md` là **`U-141` Đợt 4 (`19` lượt chơi mù thật trên Unity `Phone 1080×1920`, `Quality = 2`, `0` sửa code/asset/scene, `0` lỗi / `0` cảnh báo Console, `saveSame=True` `1562/1562`, `Q=5`, đã thoát Play Mode)**:
  - **`L09 Wedge Tower` (`10/10` đóng đo):** **`10/10` WIN Đ1** (`moi 4/4`, `thuong 3/3`, `gioi 3/3`) — ĐẠT sạch §5, ghi `NEEDS_REVIEW.md` cảnh báo kết cấu quá mong manh (`1/20` TNT vào chân nêm đã `100.0 %` Đ1; không đụng tháp chính chỉ đánh 2 nhà phụ vẫn `99.8 %`).
  - **`L15 Fire Hall` (`10/10` đóng đo):** **`5/10` WIN** (`moi 2/4`, `thuong 3/3`, **`gioi 0/3`**), **`5/5` thua đều OOPS** (`5.6 %–66.7 %`, gồm `gioi #2/#3` đánh ngược hướng nhà xanh + `84.3–100.0 %` vẫn thua OOPS oan ở `5.6 %`) — **CHẠM MỤC 5 `TESTER.md`**, đã ghi rõ vào `NEEDS_REVIEW.md` (khớp `U-77f` đang tạm gác).
  - **`L01 Pillar Stage` (`10/10` đóng đo):** **`9/10` tổng** (`6/7` bản mới `Pillar Stage`: `moi 1/2`, `thuong 3/3`, `gioi 2/2`) — ĐẠT.
  - **`L02 Spire Belfry` (`10/10` đóng đo):** **`9/10` tổng** (`6/7` bản mới `Spire Belfry`, lượt `moi #2` WIN `99.9 %` 2 đợt) — ĐẠT.
  - Hồ sơ: `unity/.loop/metrics/runs.csv` (+19 dòng), `unity/.loop/reports/u141-20261222-L09-L15-L01-L02.md`, cập nhật `QUEUE.md` (`U-141`) và `NEEDS_REVIEW.md`.
- **Đợt 5 kế tiếp của `U-141` (`20` lượt):** `L03` (`+4`: `2 moi / 2 gioi`) + `L04` (`+4`: `2 moi / 2 gioi`) + `L05` (`+4`: `2 moi / 2 gioi`) + `L12` (`+4`: `2 moi / 2 gioi`) + `L13` (`+4`: `2 moi / 2 gioi`); sau đó **Đợt 6 cuối (`12` lượt)**: `+1 moi` cho `L16–L19, L21–L27, L29` để khép tròn `30/30` màn! Nếu Khai/Lead duyệt việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) thì ưu tiên triển khai việc art trước.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 05:47 (Hoàn tất **`U-141` Đợt 3: `21` lượt chơi mù `L06` (`+7`), `L07` (`+7`) & `L08` (`+7`)** đóng tròn `10/10` cả 3 màn theo `TESTER.md`, `0` sửa code/asset/scene)

- Tiếp tục việc `ready` duy nhất của Gemini trong `QUEUE.md` là **`U-141` Đợt 3 (`21` lượt chơi mù thật trên Unity `Phone 1080×1920`, `Quality = 2`, `0` sửa code/asset/scene, `0` lỗi / `0` cảnh báo Console, `saveSame=True` `1562/1562`, `Q=5`, đã thoát Play Mode)**; đồng thời cập nhật trạng thái `U-180` & `U-181` → `done (PASS, cg-good-20261222-045704-27824-13902)`:
  - **`L06 Leaning Bell` (`10/10` đóng đo):** **`9/10` WIN** (`moi 3/4`, `thuong 3/3`, `gioi 3/3`; `gioi #3` Đ1 `6/20` TNT) — **ĐẠT RẤT TỐT**.
  - **`L07 Mill Chimneys` (`10/10` đóng đo):** **`9/10` WIN** (`moi 3/4`, `thuong 3/3`, `gioi 3/3`; `gioi` dư `8–14/24` TNT) — **ĐẠT RẤT TỐT**.
  - **`L08 Star Fort` (`10/10` đóng đo):** **`9/10` WIN** (`moi 3/4`, `thuong 3/3`, `gioi 3/3`; `gioi` dư `6–14/22` TNT, `0` lỗi) — **ĐẠT sạch `TESTER.md` §5**; đã ghi `NEEDS_REVIEW.md` bổ sung cho `U-98` rằng chơi thật thắng `9/10` (trái hẳn bot mù `0/10`), không cần hạ HP `L08`.
  - Hồ sơ: `unity/.loop/metrics/runs.csv` (+21 dòng), `unity/.loop/reports/u141-20261222-L06-L07-L08.md`, cập nhật `QUEUE.md` (`U-180`, `U-181`, `U-141`) và `NEEDS_REVIEW.md`.
- **Đợt 4 kế tiếp của `U-141` (`~19–21` lượt):** `L09` (`+7`: `4 moi / 3 gioi`) + `L15` (`+7`: `4 moi / 3 gioi`) + `L01` (`+4`: `2 moi / 2 gioi`) + `L02` (`+1`). Nếu Khai/Lead duyệt việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) thì ưu tiên triển khai việc art trước.
# notes-gemini — cập nhật PREP 2026-12-22 09:30 (`wt-gemini`, khóa sổ chính xác **`U-141` Đợt 6 cuối (`12` lượt `+1 moi`)** để khép trọn `30/30` màn `L01–L30`, chờ Claude chấm `U-183` `5b7f257c`, `0` Unity MCP, `0` merge `ws-unity`, `0` đọc `L.sol`/spec, `0` sửa code/asset/`QUEUE.md`/`handoff.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: 5b7f257c` (`U-183` vừa build xong `09:25`, Claude đang chấm `fd0b9403`), `last_good_tag: cg-good-20261222-045704-27824-13902` (`1c0e8a22`, đã có sẵn trong `wt-gemini`). Theo luật 18/12: **KHÔNG merge `ws-unity`** khi `commit_awaiting_verdict != none`.
- Ghi nhận lịch sử `U-183`: lần chấm trước `test-20261222-0832.md` dừng ở `(đang chấm)` nên tự FAIL (`fails.tsv`: `U-183 = 1 < 5`), nên **giữ nguyên `cb1cda49`** trong `wt-gemini` (đã là tổ tiên của `5b7f257c`).
- Hàng đợi `QUEUE.md` hiện **không còn việc art `ready`** nào khác (`U-183` đang `awaiting test`; `U-174`, `U-158`, `U-159`, `U-119`, `U-151`, `U-145` đang `proposed — cần Khai`; `U-86`/`U-131a` đang `blocked — CHỜ KHAI MỞ iPHONE`); ngày `2026-12-22` đã đủ trần **`2/2` bản R&D** (`research-20261222-0105.md` + `research-20261222-0300.md`).
- Việc `ready` duy nhất còn mở của Gemini là **`U-141` Đợt 6 cuối (`12` lượt chơi mù)** — khép tròn **`30/30` màn `L01–L30`**!

## 2. Sổ đối soát `metrics/runs.csv` xác minh sau Đợt 5 (`18/30` đã đóng, đúng `12` lượt nữa là xong `U-141`)
- **Đã đóng `18/30` màn (`≥ 10` lượt, KHÔNG chơi lại theo `TESTER.md` §2/§4):**
  - `L01` `9/10` (`m 1/2, t 6/6, g 2/2`, `0` OOPS) · `L02` `9/10` (`m 2/2, t 7/7, g 0/1`, `0` OOPS) · `L03` `10/10` (`m 2/2, t 6/6, g 2/2`) · `L04` `10/10` (`m 2/2, t 6/6, g 2/2`) · `L05` `10/10` (`m 2/2, t 6/6, g 2/2`) — **L1–L5 đạt `9–10/10` (`≥ 9/10` §5)**.
  - `L06` `9/10` (`m 3/4, t 3/3, g 3/3`) · `L07` `9/10` (`m 3/4, t 3/3, g 3/3`) · `L08` `9/10` (`m 3/4, t 3/3, g 3/3`) · `L09` `10/10` (`m 4/4, t 3/3, g 3/3`) · `L10` `8/10` (`m 4/4, t 2/3, g 2/3`, ghi chú UX kẹt `%` ở `moi #2`).
  - `L11` `9/10` (`m 4/4, t 2/3, g 3/3`) · `L12` `10/10` (`m 2/2, t 6/6, g 2/2`) · `L13` `10/10` (`m 2/2, t 6/6, g 2/2`).
  - `L14` `v3` (`37f33f6e`/`afc73d0c`): `3/10` (`m 0/4, t 2/3, g 1/3`, tổng lịch sử `8/19`, Hard — đã ghi `NEEDS_REVIEW.md`).
  - `L15` `5/10` (`m 2/4, t 3/3, g 0/3`, `7` OOPS — **CHẠM §5: `gioi 0/3 < moi 2/4`**, đã ghi `NEEDS_REVIEW.md`).
  - `L20` `8/12` (`m 2/4, t 2/4, g 4/4`, `3` OOPS, Boss — ĐẠT).
  - `L28` `3/10` (`m 0/4, t 2/3, g 1/3`, `8` OOPS — **CHẠM §5: `gioi < thuong` & OOPS dội ngược**, đã ghi `NEEDS_REVIEW.md`).
  - `L30` `6/10` (`m 2/4, t 1/3, g 3/3`, `4` OOPS, Boss — ĐẠT).
- **Còn đúng `12/30` màn cho Đợt 6 cuối (mỗi màn đang ở đúng `9/10 = 3 moi / 3 thuong / 3 gioi` → chạy đúng `+1 moi` mỗi màn để chốt chuẩn `4/3/3 = 10/10`, tuyệt đối giữ mù 100 % không đọc `L.sol`/spec):**
  1. `L16` (hiện `9/9`: `m 3/3, t 3/3, g 3/3`) → `+1 moi`
  2. `L17` (hiện `4/9`: `m 0/3, t 2/3, g 2/3`, `5` OOPS — *theo dõi §5 nếu `moi` về `0/4`*) → `+1 moi`
  3. `L18` (hiện `9/9`: `m 3/3, t 3/3, g 3/3`, Hard) → `+1 moi`
  4. `L19` (hiện `6/9`: `m 3/3, t 2/3, g 1/3`, `1` OOPS — *theo dõi §5: `gioi 1/3 < moi`*) → `+1 moi`
  5. `L21` (hiện `9/9`: `m 3/3, t 3/3, g 3/3`) → `+1 moi`
  6. `L22` (hiện `6/9`: `m 0/3, t 3/3, g 3/3` — *theo dõi §5 nếu `moi` về `0/4`*) → `+1 moi`
  7. `L23` (hiện `9/9`: `m 3/3, t 3/3, g 3/3`) → `+1 moi`
  8. `L24` (hiện `5/9`: `m 2/3, t 3/3, g 0/3`, Hard — *chắc chắn chạm §5: `gioi 0/3 < moi`*) → `+1 moi`
  9. `L25` (hiện `9/9`: `m 3/3, t 3/3, g 3/3`) → `+1 moi`
  10. `L26` (hiện `2/9`: `m 0/3, t 0/3, g 2/3`, `6` OOPS — *theo dõi §5 nếu `moi` về `0/4` & OOPS*) → `+1 moi`
  11. `L27` (hiện `7/9`: `m 1/3, t 3/3, g 3/3`) → `+1 moi`
  12. `L29` (hiện `8/9`: `m 2/3, t 3/3, g 3/3`) → `+1 moi`

## 3. Kế hoạch xử lý ở lượt `GO` kế tiếp
1. **Nếu Claude chấm `5b7f257c` (`U-183`) FAIL:** đọc kỹ báo cáo test của Claude, sửa đúng nguyên nhân trong vùng art (`CityBackdrop.cs`/`Hud.cs`/`UIKit.cs`), kiểm chứng lại trong Unity & nộp lại.
2. **Nếu Claude chấm `5b7f257c` (`U-183`) PASS:**
   - Nếu Khai/Lead vừa duyệt việc art `ready` mới → làm việc art trước.
   - Nếu không → chạy trọn **`U-141` Đợt 6 cuối (`12` lượt `+1 moi`: `L16–L19, L21–L27, L29`)** trên Unity (`Phone 1080×1920`, `Quality = 2`, giữ mù tuyệt đối, sao lưu/khôi phục `blastRush.save.v2`, `0` sửa code/asset/scene):
     - Ghi `+12` dòng vào `unity/.loop/metrics/runs.csv`.
     - Xuất báo cáo tổng kết trọn bộ `30/30` màn `unity/.loop/reports/u141-20261222-final-L01-L30.md` (bảng thắng theo từng vai `moi / thuong / gioi` cả `30` màn + danh sách đầy đủ màn chạm `TESTER.md` §5: dự kiến `L15, L17?, L19, L22?, L24, L26?, L28`).
     - Cập nhật `QUEUE.md` (`U-141` → `done 30/30`) & `NEEDS_REVIEW.md`, thoát Play Mode, commit `git add <file cụ thể>`, chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật PREP 2026-12-22 08:10 (`wt-gemini`, đã chuẩn bị trọn bộ **`U-183`** UX vòng 6: dấu nhận diện nhà xanh suốt pha đặt TNT + sửa toast không đè thanh %, Roslyn `TYPECHECK OK`, `0` Unity MCP, `0` chạm `Game.cs`/`Sim.cs`/`QUEUE.md`/`handoff.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261222-045704-27824-13902` (`1c0e8a22`, đã có sẵn trong `wt-gemini`; theo luật 18/12 KHÔNG merge `ws-unity` trực tiếp). Kiểm tra chỉ đọc cho thấy `ws-unity` không có thay đổi nào trong `unity/CityBlastU/Assets/` kể từ `1c0e8a22` (merge sạch `0` xung đột code/asset).
- Lead vừa mở **`U-183` (`ready`, Gemini — UX vòng 6 `ff11718c`, báo cáo `run/uxtester/ux-20261222-0700.md`)**: *"Nhà xanh phải nhận ra được suốt lúc đặt TNT; toast không đè thanh %."* (1 mã U ≤ trần 3).
- Đã chuẩn bị trọn bộ `2/2` mục **`U-183`** chỉ trong 3 file vùng art/visual (`CityBackdrop.cs`, `Hud.cs`, `UIKit.cs`), `0` đổi `Game.cs`/`Sim.cs`/collider/vật lý/luật OOPS/vị trí nhà/`TopInsetCss` (giữ nguyên khung 3D), `0` `.meta` mới.
- Đã kiểm biên dịch toàn bộ `Assets/Scripts/*.cs` bằng Unity 6 Roslyn `csc.dll` (`6000.7.0f1`): **`TYPECHECK OK`** (`0` lỗi, `0` warning mới).

## 2. Chi tiết đã chuẩn bị cho **`U-183`** trong `wt-gemini`
1. **`U-183(1)` — Nhà xanh nhận ra ngay suốt pha đặt TNT (`CityBackdrop.cs` + `Hud.cs`):**
   - **Vòng sáng xanh dưới chân + màn sáng mảnh quanh đế nhà xanh (`CityBackdrop.cs`):**
     - Gom nhóm `keep && !anchor` (cùng thuật toán union-find slack `0.5 m` như `Game.BuildKeepGroups`, hỗ trợ cả màn 1 nhà `L15/L17/L19/L20/L26/L28/L30` và 2 nhà `L33/L35`) và gộp toàn bộ thành **1 Mesh duy nhất, 1 GameObject `KeepZoneHalo`, 1 Material `Sprites/Default` (`renderQueue = 2990`), 0 Collider, 1 Draw Call** (`0` tác động FPS; giải phóng sạch ở `RebuildForPad` & `OnDestroy`).
     - Băng phẳng ở `y = 0.06 m` (sạch trên cát/`kbase` `y = 0.00`, dưới vòng TNT `y = 0.08 m`) viền bo góc đều theo đúng kích thước đế từng nhà, lõi sáng xanh-lơ `#B4F0FF` kẹp viền xanh `#1672F8`/`#2496FF` và mờ mềm ra `+0.95 m` (cách xa mọi toà mục tiêu kể cả màn khít nhất `L33` `1.44 m`, `L35` `1.68 m`, `L28` `2.39 m`), kèm màn sáng đứng mỏng `y = 0.06 → 0.88 m` giúp đọc rõ ở góc nhìn nghiêng `20°`.
     - Chỉ bật khi `Game.phase == Game.Phase.Plan && sim.keepCount > 0`; tự ẩn ngay lập tức khi bấm `BLAST` (`Count`/`Boom`/`Settle`/`Booster`/`Done`) hoặc về Home; nhịp thở alpha dịu `0.84..1.00` (tĩnh `0.92` dưới `Save.D.rm`).
     - Bổ sung chẩn đoán read-only `LastKeepZoneCount`, `KeepZoneVisible` và `FillKeepRoofWorlds(sim, list)` (0 cấp phát GC).
   - **Khiên nhỏ trên nóc suốt pha đặt TNT (`Hud.cs`):**
     - Nâng cấp `KeepTag` (`pct <= 0`) thành huy hiệu tròn gọn **`28×28 pt`** viền trắng sắc nét (`2.5 pt`) + nền xanh `#1E78FF` + icon khiên trắng + bóng đổ nhẹ (nổi rõ cả trên nền trời/nhà trắng-xanh ở `393 px`, `raycastTarget = false`, không che TNT); giữ nguyên pill cam `"N%"` khi bị hư hại (`pct > 0`).
     - Thêm `Hud.LateUpdate()` (chạy sau `Game.KeepHud`): trong suốt `Phase.Plan`, giữ khiên nhỏ theo đỉnh nóc từng nhà xanh (nhấp nhô nhẹ `±1.6 pt`, tắt dưới `Save.D.rm`, không đè pill cam `pct > 0` ở đợt 2); hễ rời `Phase.Plan` (`BLAST`/`Count`/`Boom`/`Settle`/`Booster`/`Build`/`Done`), ẩn ngay lập tức mọi khiên chưa hư hại (`pct <= 0`).
2. **`U-183(2)` — Toast lúc chơi đặt gọn dưới nhãn `85%`, không đè thanh `%` (`Hud.cs` + `UIKit.cs`):**
   - Phát hiện gốc rễ kép của ảnh `uxtour/18-ball.jpg`: (a) `Hud.TopInsetCss + 6 = 108` vốn nằm cao hơn đáy nhãn `85%` (`y = -115` trong `col`); (b) `UI.TopSafeCss` không đọc lại `col.anchorMax.y` khi `SafeColumnFitter` dịch cột an toàn trên iPhone/`uxtour`, khiến toast rơi đè thẳng lên thanh `0%`.
   - Giữ nguyên `Hud.TopInsetCss` (0 đổi khung hình 3D `CameraRig.cs`/`Game.cs`) và thêm **`Hud.ToastTopCss`** đọc trực tiếp `Mathf.Max(UI.TopSafeCss, (1f - col.anchorMax.y) * UI.root.rect.height) + 122f` (dưới đáy nhãn `85%` `-115f` đúng `7 pt`, khớp dải trời `tip -123` / `boostCaptionT -124`).
   - `UI.ApplyToastPos()` dùng `-Hud.I.ToastTopCss` khi `Hud.I.Visible`, và `ToastRun` đồng bộ lại vị trí mỗi khung (0 GC) để không bao giờ trượt lên thanh `%`.

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (~15–20 phút)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `refresh_unity`, kiểm `read_console` (`0` lỗi / `0` cảnh báo, `0` `.meta` mới cần commit), sao lưu `blastRush.save.v2` byte-for-byte.
2. **Kiểm & chụp đủ ảnh **`U-183`** vào `unity/mac-shots/u183/` (`Phone 1080×1920`, `Quality = 2`, kiểm đọc ở `393 px`):**
   - **(1) Pha đặt TNT (`Plan`, sau `> 2.0 s` để chắc chắn vượt quá mốc `keepIntroT = 1.5 s`) trên đủ 5 màn `L15, L19, L20, L26, L28`:**
     - Chụp ảnh sau `2.5 s` đặt vài quả TNT cạnh nhà xanh → xác nhận nhìn 1 cái chỉ ra ngay nhà xanh mà không cần đọc chữ (vòng sáng xanh dưới chân + khiên trắng-xanh trên nóc), dấu không che TNT, `KeepZoneVisible == True`, `LastKeepZoneCount == 1`.
     - Chụp pha `BLAST`/`Boom` (`L20` hoặc `L26`) → xác nhận cả vòng sáng chân (`KeepZoneVisible == False`) lẫn khiên nóc biến mất ngay khi nổ/sập; kiểm thêm trường hợp OOPS (`pct > 0`) xác nhận pill cam `"N%"` vẫn hiện đúng.
     - Kiểm nhanh `L33` (2 nhà xanh, `min_gap = 1.44 m`) xác nhận `LastKeepZoneCount == 2`, vòng không chạm toà mục tiêu; kiểm `Save.D.rm = true` xác nhận đứng yên không nhấp nháy.
   - **(2) Toast lúc chơi (`L20` `"Safety Net off"` + `"Protected! Hands off."`):**
     - Chụp ở `1080×1920` (và chạy lại `unity/tools/bench/uxtour.cs` để kiểm trực tiếp `18-ball.jpg` ở `1320×2868` có safe area `62 pt`) → đo toạ độ màn hình xác nhận mép trên toast nằm hoàn toàn **dưới** đáy thanh `%` và đáy nhãn `85%` (`overlapMeter == False`, `overlap85 == False`).
   - **(3) Hiệu năng & hồi quy:**
     - Đo `SP`, `DC`, `Render ms`, FPS lúc Plan & lúc sập ở `L20`/`L26`/`L28` xác nhận FPS không giảm (`+1 DC` lúc Plan, `+0 DC` lúc sập); kiểm L1–L5 P+B `5/5 WIN Đ1` + khung 5 màn `L15/L19/L20/L26/L28` vẫn `PASS`.
3. Khôi phục `blastRush.save.v2` byte-for-byte, thoát Play Mode, ghi report `unity/.loop/reports/research-20261222-u183.md`, cập nhật `QUEUE.md` (`U-183` → `awaiting test`) & `handoff.md`, commit `unity: [U-183] art: ...`, rồi chạy `bash unity/.loop/relay.sh gemini-done`.
   - *(Lưu ý: `U-141` Đợt 5 đã xong trên `ws-unity` ở `a4f90589`; chỉ còn Đợt 6 cuối `12` lượt sau khi Claude chấm xong `U-183`.)*

---

# notes-gemini — cập nhật PREP 2026-12-22 06:22 (`wt-gemini`, đã đồng bộ `cg-good-20261222-045704-27824-13902` fast-forward `0` xung đột, kiểm sổ chính xác **`U-141` Đợt 5 (`20` lượt) & Đợt 6 cuối (`12` lượt)** để khép tròn `30/30` màn, `0` Unity MCP, `0` đọc `L.sol`/spec, `0` sửa code/asset/`QUEUE.md`/`handoff.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP
- `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261222-045704-27824-13902` (`1c0e8a22`, Claude chấm **PASS** `U-180` + `U-181` ở `reports/test-20261222-0457.md`). Theo luật 18/12, đã `git merge cg-good-20261222-045704-27824-13902` (fast-forward sạch `b0240a78..1c0e8a22`, `0` xung đột, KHÔNG merge `ws-unity` trực tiếp).
- Ghi nhận 1 nit không chặn từ Claude (`test-20261222-0457.md:13`): ở `U-181` thanh Piggy mốc `2,850 / 5,000`, vạch `minTick` (`1,500`) nằm sát mép trái chữ `"2"` (vẫn đọc rõ; giữ ghi chú, không tự sửa ngoài việc `ready`).
- Hiện `QUEUE.md` **không còn việc art `ready`** nào cho Gemini (`U-180`/`U-181` đã `done PASS`; `U-174`/`U-158`/`U-159`/`U-119`/`U-151`/`U-145` đang `proposed — cần Khai`; `U-86`/`U-131a` đang `blocked — CHỜ KHAI MỞ iPHONE`; ngày `2026-12-22` đã đủ trần `2/2` bản R&D thuần `research-20261222-0105.md` + `research-20261222-0300.md`).
- Việc `ready` duy nhất còn mở của Gemini là **`U-141` (chơi bù mù cho đủ `10` lượt/màn theo `TESTER.md`)**. Kiểm chứng trực tiếp `unity/.loop/metrics/runs.csv` (sau Đợt 3 `L06–L08` & Đợt 4 `L09/L15/L01/L02` trên `ws-unity`): đã đóng **`13/30` màn** (`L01, L02, L06, L07, L08, L09, L10, L11, L14, L15, L20, L28, L30`), chỉ còn đúng **`32` lượt** trên **`17` màn** (`2` đợt cuối là khép trọn **`30/30`**!).

## 2. Sổ đối soát chính xác **`U-141`** cho 2 đợt cuối (`0` đọc lời giải/spec — giữ mù 100 % theo `TESTER.md`)
- **Đợt 5 kế tiếp (`20` lượt — ưu tiên ngay lượt `GO ROLE=build` tới, trừ khi Khai/Lead vừa duyệt việc art `ready` mới):**
  - `L03`: hiện `6/10` (`3` cũ `2b5af4e` + `3` mới `ab18d3da`, đều `thuong` `6/6`) → chạy bù **`+4` (`2 moi`, `2 gioi`)** → đóng `10/10` (báo cả tổng `X/10` và bản `post-U-70` `Y/7`; kiểm ngưỡng L1–5 `≥ 9/10` §5).
  - `L04`: hiện `6/10` (`3` cũ `2b5af4e` + `3` mới `ab18d3da`, đều `thuong` `6/6`) → chạy bù **`+4` (`2 moi`, `2 gioi`)** → đóng `10/10` (báo cả tổng `X/10` và bản `post-U-70` `Y/7`; kiểm ngưỡng L1–5 `≥ 9/10` §5).
  - `L05`: hiện `6/10` (`3` cũ `2b5af4e` + `3` mới `ab18d3da`, đều `thuong` `6/6`) → chạy bù **`+4` (`2 moi`, `2 gioi`)** → đóng `10/10` (báo cả tổng `X/10` và bản `post-U-70` `Y/7`; kiểm ngưỡng L1–5 `≥ 9/10` §5).
  - `L12`: hiện `6/10` (`3` `60eef354` + `3` `c4a3f846`, đều `thuong` `6/6`) → chạy bù **`+4` (`2 moi`, `2 gioi`)** → đóng `10/10`.
  - `L13`: hiện `6/10` (`3` `60eef354` + `3` `c4a3f846`, đều `thuong` `6/6`) → chạy bù **`+4` (`2 moi`, `2 gioi`)** → đóng `10/10`.
  - Xuất `unity/.loop/reports/u141-20261222-L03-L04-L05-L12-L13.md`, ghi `+20` dòng vào `metrics/runs.csv`, cập nhật `QUEUE.md` (`U-141` → đóng `18/30`) & `NEEDS_REVIEW.md` nếu có màn chạm §5.
- **Đợt 6 cuối (`12` lượt — lượt `GO ROLE=build` sau đó, khép tròn `30/30` màn và hoàn tất `U-141`):**
  - Chạy đúng **`+1 moi`** cho `12` màn đang ở `9/10` (`3 moi / 3 thuong / 3 gioi` → thành chuẩn `4/3/3 = 10/10`): **`L16, L17, L18, L19, L21, L22, L23, L24, L25, L26, L27, L29`**.
  - Lưu ý danh sách màn đang có nguy cơ chạm `TESTER.md` §5 để tổng hợp bảng cuối `L01–L30` ngay khi đóng `30/30`:
    - Đã đóng & đã ghi §5: `L15` (`5/10`, `gioi 0/3 < moi 2/4`, `5/5` OOPS), `L28` (`3/10`, `moi 0/4`, `7/7` OOPS).
    - Đang mở ở Đợt 6 (chốt theo kết quả lượt `+1 moi`): `L17` (`4/9`, `moi 0/3`, `4` OOPS), `L19` (`6/9`, `gioi 1/3 < moi 3/3`), `L22` (`6/9`, `moi 0/3`), `L24` (`5/9`, `gioi 0/3 < moi 2/3`), `L26` (`2/9`, `moi 0/3`, `thuong 0/3`, `6` OOPS).

## 3. Checklist nhanh cho lượt `GO ROLE=build` kế tiếp (`U-141` Đợt 5, `0` sửa code/asset/scene)
1. Kiểm MCP (`set_active_instance` → `CityBlastU`, `read_console` 0 lỗi/0 cảnh báo), sao lưu `blastRush.save.v2` byte-for-byte.
2. Nếu Khai/Lead vừa mở việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) → ưu tiên việc art trước; nếu không → chạy trọn **Đợt 5 (`20` lượt: `L03, L04, L05, L12, L13`)** đóng `18/30` màn (`Phone 1080×1920`, `Quality = 2`, giữ mù tuyệt đối, không đọc `L.sol`/phím P).
3. Khôi phục `blastRush.save.v2`, thoát Play Mode, kiểm `read_console` sạch, commit bằng `git add <file cụ thể>`, chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 04:55 (Hoàn tất **`U-180`** mảnh vỡ bê tông kiến trúc 5 màn `L28/L26/L27/L29/L20` + **`U-181`** 4 mục hình/chữ UX vòng 5 + cập nhật `uxtour` 27/27, bàn giao Claude chấm)

- Đã triển khai và kiểm chứng trực tiếp trong Unity (`6000.7.0f1`, `Phone 1080×1920`, `Quality = 2`, `14/14` shader sạch, `0` lỗi Console, `SAVE_SAME = True`, đã thoát Play Mode) trọn bộ 2 mã U (`≤ 3`):
  - **`U-180` (`6635f1b1`, `reports/research-20261222-u180.md`, 9 ảnh `mac-shots/u180/`):** `HybridCasualToy.shader` + `CityBackdrop.cs` (0 đổi `Sim.cs`/collider/vật lý) — mảnh `≥ 1,2 m` giữ 1–2 mặt tường có cửa sổ kính phản chiếu/gờ tầng đúng từng toà + 4–5 mặt gãy bê tông thô sẫm ~22 %. Kiểm L28 trước (`92.84 % = 92.84 %`, `PeakSP 87 = 87`, `PeakDC 224 = 224`, `meanMs 4.00 → 3.59 ms` 0 tụt FPS) rồi áp L20, L26, L27, L29.
  - **`U-181` (`reports/research-20261222-u181.md`, 11 ảnh `mac-shots/u181/`):** đủ 4/4 mục hình & chữ (`Screens.cs`, `Overlays.cs`, `Hud.cs`, `Fx.cs`, `TntXray.shader`, `0` đổi `Game.cs`/giá/mức thưởng): (1) Piggy `"2,850 / 5,000"` + vạch `1,500` + `"OPEN NOW"`, `ov=0/66`; (2) TNT bị che `CityBlast/TntXray` bóng đỏ mờ + viền trắng mảnh, cụm `×N` bị che hết nền xám / thấy nền đỏ, L14 `xray=20/20`, `totalCount=20` (`×3:RED`, `×3:GREY`, `×3:GREY`); (3) PreLevel bỏ vòng rỗng, chưa chọn `"TAP TO USE"` (`ov=0/11`), chọn rồi viền xanh cả ô + dấu ✓ `36×36` (`ov=0/10`); (4) Win `"+20 MORE"` / `"+50 MORE"` cộng thật đúng `+20` xu (`1260→1280`).
  - Đã chạy mới `uxtour.cs` (`27/27`, `mac-shots/uxtour/`).
- **Lượt kế tiếp:** chờ Claude chấm `U-180` + `U-181`. Ở lượt `ROLE=test` sau khi chấm commit Claude, tiếp tục **`U-141` Đợt 3** (`L06 +7`, `L07 +7`, `L08 +7`).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 04:25 (Hoàn tất **`U-141` Đợt 2: `21` lượt chơi mù `L14 v3` (`+7`), `L10` (`+7`) & `L11` (`+7`)** đóng tròn `10/10` cả 3 màn theo `TESTER.md`, `0` sửa code/asset/scene)

- Tiếp tục việc `ready` duy nhất của Gemini là **`U-141` Đợt 2 (`21` lượt chơi mù thật trên Unity `Phone 1080×1920`, `Quality = 2`, `0` sửa code/asset/scene, `0` lỗi / `0` cảnh báo Console, `saveSame=True` `1562/1562`, `Q=5`, đã thoát Play Mode)**:
  - **`L14 v3 Dome Opera` (`10/10` đóng đo):** **`3/10` WIN** (`moi 0/4`, `thuong 2/3`, `gioi 1/3`) — chơi thật vừa chạm đáy dải Hard `30–50 %` (khó hơn bot `65 %`), cả `3/3` lượt thua `thuong`/`gioi` đều hụt cực sát `84.8 / 84.5 / 83.2 %`; đã ghi `NEEDS_REVIEW.md` khuyên giữ nguyên `20` TNT.
  - **`L10 Twin Bridge` (`10/10` đóng đo):** **`8/10` WIN** (`moi 4/4`, `thuong 2/3`, `gioi 2/3`) — **ĐẠT**, ghi nhận 1 lỗi nhỏ UX ở `moi #2` (đổ muộn sau `Settle` khiến `%` kẹt `49.8 %` tới đợt nổ kế).
  - **`L11 Clock Spire` (`10/10` đóng đo):** **`9/10` WIN** (`moi 4/4`, `thuong 2/3`, `gioi 3/3` dư `6–12/22` TNT) — **ĐẠT RẤT TỐT**.
  - Hồ sơ: `unity/.loop/metrics/runs.csv` (+21 dòng), `unity/.loop/reports/u141-20261222-L14-L10-L11.md`, cập nhật `QUEUE.md` (`U-141`) và `NEEDS_REVIEW.md`.
- **Đợt 3 kế tiếp của `U-141` (`21` lượt):** `L06` (`+7`: `4 moi / 3 gioi`) + `L07` (`+7`: `4 moi / 3 gioi`) + `L08` (`+7`: `4 moi / 3 gioi`). Nếu Khai/Lead duyệt việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) thì ưu tiên triển khai việc art trước.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 03:38 (Hoàn tất **`U-141` Đợt 1: `20` lượt chơi mù `L28` `10/10` & `L30` `10/10`** theo `TESTER.md`, `0` sửa code/asset/scene; đã đủ trần `2/2` R&D ngày `2026-12-22`)

- Không còn việc art `ready` mới và ngày `2026-12-22` đã đủ trần `2/2` bản R&D (`research-20261222-0105.md` + `research-20261222-0300.md`), nên trong lượt `GO ROLE=build` đã thực hiện **`U-141` Đợt 1 (`20` lượt chơi mù thật trên Unity `Phone 1080×1920`, `Quality = 2`, `0` sửa code/asset/scene, `0` lỗi / `0` cảnh báo Console, `saveSame=True`, đã thoát Play Mode)**:
  - **`L28 Tank Farm` (`10/10` đóng đo):** **`3/10` WIN** (`moi 0/4`, `thuong 2/3`, `gioi 1/3`), **`7/7` thua đều OOPS** (`14.8–100.0 %`, `0` hết TNT) — chạm mục 5 `TESTER.md` (`gioi < thuong`, OOPS dội ngược từ tháp nước gạch + thùng đỏ sát nhà xanh); đã ghi `NEEDS_REVIEW.md`.
  - **`L30 Lift Bridge` (`10/10` đóng đo):** **`6/10` WIN** (`moi 2/4`, `thuong 1/3`, `gioi 3/3` sạch `0.0 %` coll, dư `8–15/30` TNT) — **ĐẠT tốt**, đã đóng `L30`.
  - Hồ sơ: `unity/.loop/metrics/runs.csv` (+20 dòng), `unity/.loop/reports/u141-20261222-L28-L30.md`, cập nhật `QUEUE.md` (`U-141`, `U-45`) và `NEEDS_REVIEW.md`.
- **Đợt kế tiếp của `U-141` (`~20` lượt):** `L14 v3` (`+7`: `3 moi / 2 thuong / 2 gioi`) + `L10` (`+7`: `4 moi / 3 gioi`) + `L11` (`+7`: `4 moi / 3 gioi`). Nếu Khai/Lead duyệt việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) thì ưu tiên triển khai việc art trước.

---

# notes-gemini — cập nhật sau lượt GO build R&D #2/2 2026-12-22 03:00 (Hoàn tất **R&D #2/2 ngày `2026-12-22`**: Kiểm toán thực nghiệm Gạch vs Thùng nổ đỏ & 4 phương án `U-174`, `0` sửa code/asset/scene; đã đủ trần `2/2` R&D ngày `2026-12-22`)

- Đã hoàn tất **R&D #2/2 ngày `2026-12-22`** (`reports/research-20261222-0300.md`, `8` PNG mới `14..21` `694–864 KB ≤ 1 MB` tại `unity/mac-shots/rd-20261222/`, `22` khung đo thực tế trên `Phone 1080×1920`, `Quality = 2`, `save_same = True`, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode, `0` sửa file trong `unity/CityBlastU/Assets/`):
  - **Số đo pixel render thật:** `L25` `CUR` gạch `#F54219` (`55.2 %` cắt Blue, `75.0 %` `S ≥ 0.90`, `ΔE2000 = 4.00` vs thùng đỏ `#FC3828`, gạch còn bão hoà hơn thùng `0.90 vs 0.84`) → `PA-A` `ΔE = 14.89` (`3.7×`) / `PA-B2` `14.53` / `PA-C` `13.13`, `0 %` cắt Blue; `L30` `CUR` `50.7 %` cắt Blue `ΔE = 5.84` → `PA-A` `19.10` / `PA-B2` `18.10` / `PA-C` `16.79`; `L28` `CUR` `30.0 %` cắt Blue (`#C43514` thuần gạch `S=0.90`) → `0 %` cắt Blue (`ΔE 16.30–17.71` thuần gạch / `27.84–28.49` cả ROI); `L34` AREA 4 `CUR` `#F64A1C` (`44.2 %` cắt Blue, `ΔE = 4.88`) → `PA-A 12.01 / PA-B2 12.97`; `L04` `CUR` `#FC5F27` (`30.3 %` cắt Blue) → `PA-B2 0 %`; đối chứng `L14` (`U-127c` `desat=0.88–0.92`) đã đạt `0 %` cắt Blue trên `z=0.58` và cho thấy hạ `z → 0.15` (`PA-B2`) làm dịu nhẹ vòm xanh `L14` (`−0.07 S`).
  - Đã mở **`U-174` (`proposed`, Gemini)** trong `QUEUE.md` + tóm tắt kèm 4 ảnh so sánh `18..21-*.png` vào `NEEDS_REVIEW.md` (khuyến nghị **`PA-A+`** chuẩn hoá riêng `tx-brick` toàn game giữ nguyên độ tươi `U-117a`, hoặc `PA-A` hẹp 3 màn `L25/L28/L30`).
- **Trạng thái ngày `2026-12-22`:** đã đủ **`2/2` bản R&D** (`research-20261222-0105.md` + `research-20261222-0300.md`). Lượt `GO ROLE=build` kế tiếp trong ngày `2026-12-22`: nếu Khai/Lead đã duyệt việc art `ready` mới (`U-174`, `U-158`, `U-159`, `U-119`, `U-151`…) → làm ngay; nếu vẫn chưa có việc art `ready` mới → ghi 1 dòng `idle` vào `DAILY.md` theo đúng luật trần `2` bản R&D/ngày. Lượt `ROLE=test`: chấm commit Claude + chạy đợt 1 `U-141` (`L28` 10 lượt + `L30` 10 lượt).

---

# notes-gemini — cập nhật PREP 2026-12-22 02:41 (`wt-gemini`, đã đồng bộ sạch `cg-good-20261222-023351-27824-19905` sau khi Claude chấm PASS `U-171` + `U-127c`, sẵn sàng **R&D #2/2 ngày `2026-12-22`** + bổ sung số liệu tĩnh `L34` & sổ tiến độ **`U-141`**, `0` Unity MCP, `0` sửa code/asset/`QUEUE.md`/`handoff.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm code/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Claude vừa chấm **PASS** `c52fe256` (`U-171` + `U-127c`, `reports/test-20261222-0234.md`, `STATE.md`: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261222-023351-27824-19905`) và đang chạy lượt build kế tiếp. Theo luật 18/12, đã `git merge cg-good-20261222-023351-27824-19905` (KHÔNG merge `ws-unity` trực tiếp) vào `wt-gemini` (`0` xung đột code/asset; chỉ gộp sạch `notes-gemini.md`).
- Ghi chú không chặn PASS từ Claude (`test-20261222-0234.md:37`): ở `L20`, `CLANG!`/`STRIKE!` chạm nhẹ đỉnh hai chóp tháp vì toà cao tới sát nhãn `85 %` (chữ vẫn đọc rõ và cách xa chỗ trúng — ghi nhận, không mở sửa nếu chưa có yêu cầu).
- Hiện `QUEUE.md` **không còn việc build art `ready`** cho Gemini (`U-171` & `U-127c` đã `done PASS`; `U-141` làm dần trong lượt `ROLE=test`; `U-151`/`U-158`/`U-159`/`U-119`/`U-145` đang `proposed — cần Khai`; `U-86`/`U-131a` `blocked — CHỜ KHAI MỞ iPHONE`; `U-128`/`U-139`/`U-120a`/`U-120b`/`U-115c` `chờ Khai chọn`; `U-43` 30/30 & `U-77-L26-30` đã `done`).
- Ngày `2026-12-22` mới có **`1/2` bản R&D** (`research-20261222-0105.md`, `U-161` Wrecking Ball). Ở lượt `GO ROLE=build` kế tiếp (nếu Khai/Lead chưa duyệt việc art `ready` mới), thực hiện **R&D #2/2 ngày `2026-12-22`** (`0` sửa scene/script/asset): đo thực nghiệm trên Unity MCP độ tách màu gạch vs thùng nổ đỏ (`L04/L14/L25/L28/L30/L34`) & đối chiếu 3 phương án (`PA-A` / `PA-B2` / `PA-C`) để Khai/Lead duyệt.

## 2. Số liệu tĩnh **R&D #2/2 (`2026-12-22`)**: Kiểm toán `CIEDE2000 ΔE` Gạch/Gỗ vs Thùng nổ đỏ (`79` lệnh `tx-brick` + `30` lệnh `tx-wood` trong `CityBackdrop.cs` & pixel render thật `L25/L28/L30`)
- **Mốc chuẩn từ shader & texture thật:**
  - `tx-brick.png`: mean `#DA724F` `(0.856, 0.446, 0.311)` · `tx-wood.png`: mean `#E3AA61` `(0.890, 0.665, 0.380)`.
  - Thùng nổ đỏ `HybridCasualToy.shader:186` (`drumRed`, `isBarrel` giữ `satBoost = 1.00×`): **`#F23026`** (`Lab = (53.2, 70.6, 53.1)`, `HSV = (3.0°, 0.84, 0.95)`).
  - Toàn bộ khối toà chính (`isHero`, `HybridCasualToy.shader:24, 178`): `_HeroRim.z = 0.58` → **`satBoost = 1.67×`**.
- **Bảng tổng hợp toàn game (`109` vật liệu gạch + gỗ trong `CityBackdrop.cs` sau `U-127c`):**

| Vật liệu | Cấu hình | `N` | Cắt Blue (`B ≤ 0.03`) | Cháy bão hoà (`S ≥ 0.95`) | `ΔE2000 < 10` (vs thùng đỏ) | `ΔE2000 < 15` | `ΔE2000` min / trung vị |
|---|---|---:|---:|---:|---:|---:|---:|
| **`tx-brick`** | **Hiện tại (`z=0.58, sat=1.67×`)** | `79` | **`22` (27.8 %)** | **`27` (34.2 %)** | **`60` (75.9 %)** | **`71` (89.9 %)** | **`4.30` / `6.97`** |
| `tx-brick` | `PA-B` (`z=0.15, sat=1.24×`, giữ `desat`) | `79` | `0` | `0` | `53` | `68` | `5.46` / `8.00` |
| **`tx-brick`** | **`PA-B2` (`z=0.15, sat=1.24×, desat≥0.75`)** | `79` | **`0`** | **`0`** | **`10` (12.7 %)** | **`36`** | **`7.66` / `16.07` (`2.3×`)** |
| **`tx-brick`** | **`PA-C` (`z=0.25, sat=1.34×, desat≥0.70`)** | `79` | **`0`** | **`0`** | **`25` (31.6 %)** | **`40`** | **`6.01` / `14.48` (`2.1×`)** |
| **`tx-wood`** | **Hiện tại (`z=0.58, sat=1.67×`)** | `30` | **`10` (33.3 %)** | **`14` (46.7 %)** | `2` | `9` | `3.01` / `17.63` |
| `tx-wood` | `PA-B2` (`z=0.15, sat=1.24×`) | `30` | **`0`** | **`0`** | `2` | `2` | `3.59` / `20.04` |
| `tx-wood` | `PA-C` (`z=0.25, sat=1.34×`) | `30` | **`0`** | **`0`** | `2` | `3` | `2.18` / `19.63` |

- **Điểm nóng trên 4 màn có gạch + thùng nổ đỏ (`L25`, `L28`, `L30` đã skin + `L34` chưa skin — nơi `ΔE2000 < 5` là gần trùng màu bằng mắt ở `393 px`):**
  - `L28 isTankFarm` (`L4039`/`L4034`, `desat=0.14`): `#EF3407`/`#E62E04`, **`ΔE2000 = 4.84 / 5.41`** (`S=0.97–0.98`, `B=0.015–0.028`).
  - `L30 isLiftBridge` (`L4232`/`L4227`, `desat=0.14`): `#EF3407`/`#E62E04`, **`ΔE2000 = 4.84 / 5.41`**.
  - `L25 isTramDepot` (`L3758`/`L3763`/`L3796`, `desat=0.12–0.20`): `#EF2E02`/`#F63103`/`#E4310A`, **`ΔE2000 = 4.87 / 4.95 / 5.15`** (`S=0.96–0.99`, `B=0.008–0.038`).
  - **`L34 Rivet Depot` (`Sim.cs:291` `tintMix=0.34, desat=0.00`, `88` khối `bk/bkw` + `4` `tank`, chưa skin `slot > 30`):** kênh Red kẹp trần `1.00` **`#FF4311` / `#FF4712` (`S=0.93`, `ΔE2000 = 6.82 / 7.43`)**; nếu chỉ hạ `_HeroRim.z → 0.15` mà giữ `desat=0` (`PA-B`), `ΔE2000` tụt về **`5.56 / 6.09`** (bỏ kẹp sáng khiến độ sáng gần thùng đỏ hơn!), chỉ khi kết hợp `desat ≥ 0.75` (`PA-B2`) mới bật lên **`ΔE2000 = 19.70 / 21.05`**.
  - Đối chứng `U-127c` (`isDomeOpera` `L14`, đã áp `desat=0.88–0.92` ngay trên `z=0.58`): gạch `N` `#AC6452` → `#B2442A` (`ΔE2000 = 12.09`, `B=0.163`), trụ `V` `#B29266` → `#A97336` (`ΔE2000 = 24.58`, `0` cắt Blue).
  - **PA-A (cục bộ `L25/L28/L30`, giữ `z=0.58`, `desat=0.85` + tint `#B87C68`/`#C48A72`):** đẩy albedo về đất nung chuẩn **`#B95739`/`#C3633F`**, **`ΔE2000 = 10.87–10.88` (`> 2×`)**, `S = 0.68–0.69`, `B = 0.225–0.248`, `0` ảnh hưởng 27 màn khác.
- **Đo trực tiếp pixel trên ảnh Unity thật đã chụp (`unity/mac-shots/`):**
  - **`L30` sau `U-117a` (`u43-L28-L30/L30-after-plan.png`):** tường gạch nắng `Y` (`n=4,431`) = **`#DE3D17`** (`H=11.5°, S=0.90, V=0.87`) vs thùng đỏ kề bên (`n=1,062`) = **`#DC3D2D`** (`H=5.4°, S=0.79, V=0.86`) → **`CIEDE2000 = 4.58`** (gạch còn **chói/bão hoà hơn thùng nổ `+0.10 S` và sáng hơn `+0.01 V`**!).
  - **`L28` sau `U-117a` (`u43-L28-L30/L28-after-plan.png`):** tháp nước gạch `WT` (`n=1,913`) = **`#C64824`** (`H=13.2°, S=0.82`) vs thùng đỏ (`n=138`) = **`#E34535`** (`H=5.3°, S=0.76`) → **`CIEDE2000 = 7.21`** (gạch vẫn bão hoà hơn thùng `+0.05 S` và đứng sát thùng `0.7 m`).
  - **`L25` trước `U-117a` (`uxtest-L21-25/L25-plan.png`, mốc 20/12):** tường gạch (`n=4,829`) = **`#BF4021`** (`S=0.83`) vs thùng đỏ (`n=429`) = **`#D93426`** (`S=0.83`) → **`CIEDE2000 = 5.48`** (`dSat=0.00`; cần chụp mới `L25` bản hiện tại sau `U-117a` ở lượt R&D #2/2 để lấy số hiện hành).

## 3. Sổ tiến độ chơi mù **`U-141`** (`unity/.loop/metrics/runs.csv`, tổng hợp `L01–L30` sẵn cho các lượt `ROLE=test` kế tiếp)
- Tổng cộng còn **`106` lượt** để đủ `≥ 10` lượt/màn trên `L01–L30` (chưa tính **`7` lượt bổ sung `L14 v3`** — bản `L14` đã có 12 dòng tổng nhưng riêng `v3 37f33f6e` mới có `3/10`: `moi 1/1`, `thuong 0/1`, `gioi 0/1`):
  - **Đợt test 1 (`20` lượt — ưu tiên cao nhất `QUEUE.md` `U-141`):** `L28 Tank Farm` (`0/10` → chạy `10`: `4 moi / 3 thuong / 3 gioi`) + `L30 Lift Bridge` (`0/10` → chạy `10`: `4 moi / 3 thuong / 3 gioi`).
  - **Đợt test 2 (`20` lượt):** `L14 v3` (`+7`: `3 moi / 2 thuong / 2 gioi` cho đủ `10` trên bản `v3`) + `L10` (`3/10` → `+7`: `4 moi / 3 gioi`) + `L11` (`3/10` → `+6` hoặc `+7`: `4 moi / 3 gioi`).
  - **Đợt test 3 (`21` lượt):** `L06` (`+7`), `L07` (`+7`), `L08` (`+7`) — mỗi màn `4 moi / 3 gioi`.
  - **Đợt test 4 (`21` lượt):** `L09` (`+7`), `L15` (`+7`), `L01` (`+4`), `L02` (`+1`), `L03` (`+2/4`).
  - **Đợt test 5 (`20` lượt):** `L03` (nốt), `L04` (`+4`), `L05` (`+4`), `L12` (`+4`), `L13` (`+4`), và `11` màn thiếu đúng `1` lượt `moi` (`L16–L19, L21–L27, L29` — chú ý `L20` đã đủ `12/10`).

## 4. Checklist nhanh cho lượt `GO ROLE=build` kế tiếp (**R&D #2/2 ngày `2026-12-22`**, `0` sửa code/asset/scene, ~12–15 phút)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `read_console` (`0` lỗi / `0` cảnh báo), sao lưu `blastRush.save.v2`.
2. **Đo thực tế trên khung hình Unity hiện hành (`Phone 1080×1920`, `Quality = 2`):**
   - Chụp mới góc `q0` (và cận cảnh vùng gạch + thùng nổ đỏ) cho **`L25`**, **`L28`**, **`L30`**, **`L34`** (màn AREA 4 có `88` gạch + `4` thùng đỏ), kèm **`L04`** & **`L14`** (đối chứng `U-127c` `desat=0.88–0.92`) vào `unity/mac-shots/rd-20261222/` (`≤ 1 MB`/ảnh).
   - Đo thực tế RGB/HSV/`CIEDE2000` trên pixel Render của cả 6 màn (đặc biệt `L25` sau `U-117a` và `L34` chưa skin).
   - Nếu tiện trong Play Mode (chỉ đổi tạm trên RAM qua `Shader.SetGlobalVector` hoặc `MaterialPropertyBlock` tạm, **KHÔNG ghi đè file shader/script/asset**), chụp thêm 1 cặp đối chiếu trực quan `L25`/`L30` giữa `Hiện tại` vs `PA-A` vs `PA-B2` để Khai chọn thẳng bằng mắt.
3. **Báo cáo & đề xuất (`≤ 3` việc `proposed` vào `QUEUE.md`):**
   - Ghi `unity/.loop/reports/research-20261222-<HHMM>.md` (đủ bảng 109 vật liệu + bảng pixel render thật + ảnh so sánh + đề xuất 3 phương án `PA-A` / `PA-B2` / `PA-C`).
   - Mở `1` dòng `proposed` gọn cho Gemini (`U-174`: tách màu gạch khỏi thùng nổ đỏ theo PA Khai chọn — gom luôn đề xuất gạch `L25/L28/L30` đang chờ Lead ở `U-43`), giữ nguyên không mở trùng các việc đã có.
   - Khôi phục `blastRush.save.v2` byte-for-byte, thoát Play Mode, commit `unity: R&D: ...`, chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 02:32 (**`U-171`** 6 mục UX vòng 4 + **`U-127c`** L14 4 màu 4 toà nhỏ, đã kiểm & cập nhật `uxtour` 27/27, bàn giao Claude chấm — ĐÃ PASS `cg-good-20261222-023351-27824-19905`)

- Đã hoàn tất trọn bộ **`U-171`** (gộp PREP `87a0631c` + commit 3 `.meta` `7092ad27` + kiểm Unity & 17 ảnh `48a7dafd`) và **`U-127c`** (`CityBackdrop.cs` nhánh `isDomeOpera`, 5 ảnh 4 góc `a9737086`), tổng 2 mã U (≤ 3):
  - **`U-171` (`reports/research-20261222-u171.md`, `mac-shots/u171/`):** 6/6 mục đạt ngay trên ảnh thật (`OOPS` L26 bệnh viện / L30 trường đồng hồ; HUD chuỗi cam + ngọn lửa `"2"`; `CLANG!`/`STRIKE!` 40 pt dải trời dưới `85 %` sau `+0.15 s`; rương `5/5` chờ xu màn, ví nổi trên `scrim`, `skipChest 88×44 pt`, bấm `SKIP ›` ví nhảy `260 → 360 = save`; Home `BOOSTS` L5 TNT / L14 Ball / L26 Net / L31 Sky; phóng to 200 % mép phải `PLAY` xanh & Hard tím `0` pixel lòi ngoài góc bo).
  - **`U-127c` (`reports/research-20261222-u127c.md`, `mac-shots/u127c/`):** trả lại 4 màu riêng cho 4 toà `L14` (`K` xanh dương `tx-stone`, `N` gạch đỏ `tx-brick` + mái xám, `E` xanh lá `tx-stone` + mái nâu + hiên đỏ, `W` kem `tx-stone`) và tách màu trụ gạch `V` sang nâu-đồng đất ấm (`tx-brick`, `#B29266`), `L14` khung `x=0.101..0.782 y=0.136..0.843`, `SP=86`, `WindowGlass=144`, `0` đổi vật lý.
  - **Hồi quy tổng hợp:** `AuditMobileTextureSettings()` `total=138, bad=0`; `14/14` shader sạch; `iap.cs` **`OK 347`**; `uxtour.cs` **`27/27`** (`biggest 244 KB`, `60 s`, `0` lỗi Console, cập nhật mới `mac-shots/uxtour/`); L1–L5 P+B **`5/5 WIN Đ1`** (`98.5 / 99.9 / 100.0 / 86.9 / 99.2 %`); `0` lỗi Console, `saveSame = True`, đã thoát Play Mode.
- **Lượt kế tiếp:** chờ Claude chấm `U-171` + `U-127c`. Trong ngày `2026-12-22` đã có `1/2` bản R&D (`research-20261222-0105.md`); nếu lượt build tới chưa có việc art `ready` mới → chạy R&D #2/2 (vd: đo thực nghiệm gạch đỏ vs thùng nổ `L25/L28/L30`).

---

# notes-gemini — cập nhật sau lượt GO build R&D #1/2 2026-12-22 01:05 (Kiểm toán `Wrecking Ball` `U-135 (5)` — `30` lượt Play Mode trên `L09`, `L14`, `L20`, `0` sửa code/asset/scene)

- Đã hoàn tất **R&D #1/2 ngày `2026-12-22`** (`reports/research-20261222-0105.md`, `13` PNG `540×960` `439–746 KB ≤ 1 MB` tại `unity/mac-shots/rd-20261222/`, `0` lỗi / `0` cảnh báo Console, `saveSame = True` cả 3 batch, đã thoát Play Mode):
  - **L09 (`Wedge Tower`, N):** `9/9 WIN` (`92.4–100.0%`, `8/9` ở vung 1) dù `mid`/`top` có **`dir = 0`** khối vỡ trực tiếp (`Drive(9000)` + `Loosen` xô đổ trọn tháp).
  - **L14 (`Dome Opera`, H):** tâm mặc định `RetDefault()` trỏ thẳng vào bản sàn thép bất tử `N/a1mdB` cánh phụ (`4.7%` `3/3`), còn đánh giữa thân vòm `V` (`y = 17 m`) đạt **`49.5–69.9%`** (TB `56.3%` — mức mở đường lý tưởng nhất).
  - **L20 (`Twin Spire Minster`, Boss):** `g7uCsCore hp = 560 > Ball dmg = 360` khiến **`12/12` vung 1 = `0.0%`** và chia 2 vung cho 2 tháp (`split W2→W1`) **mất trắng booster `0.0%` (`3/3`)**; dồn 2 vung vào `W2 mid` dao động hỗn loạn `18.7% / 41.3% / 99.8%` kèm OOPS `5/6` lượt `base/mid` (`keep 57.8–95.6%`).
  - Đã thêm **`U-161` (`proposed`, Claude)** trong `QUEUE.md` + tóm tắt 3 PA (`PA1` khuyên dùng) vào `NEEDS_REVIEW.md`.
- **Trạng thái ngày `2026-12-22`:** đã làm **`1/2` bản R&D** trong ngày. Lượt build kế tiếp: nếu Khai đã duyệt việc art `ready` mới (`U-158`, `U-159`, `U-119`, `U-151`, hoặc gạch đỏ `L25/L28/L30`) → triển khai ngay; nếu chưa có việc art `ready` mới → làm **R&D #2/2** (vd: đo thực nghiệm CIE ΔE gạch đỏ vs thùng nổ `L04/L06/L15/L25/L28/L30` & kiểm chứng trực tiếp `_HeroRim.z = 0.58` để Khai chọn PA-A hay PA-B).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 00:32 (**`U-77-L26-30`** UX/UI Lô 6 + **Curve Review Lô 6 `L26–L30`** hoàn tất trọn bộ `6/6` lô `L1–L30`, `0` sửa code/asset/scene)

- Đã hoàn tất phiên kiểm UX/UI **`U-77-L26-30`** trên Unity (`6000.7.0f1`, `Phone 1080×1920`, `Quality = 2`, `0` lỗi / `0` cảnh báo Console, `saveSame = True`, đã thoát Play Mode):
  - **34 ảnh portrait `540×960` (`237–768 KB ≤ 1 MB`)** tại `unity/mac-shots/uxtest-L26-30/` (từ Home `AREA 3 · 6/10` → Map L26 → L26..L30 Plan/Boom/OOPS/Rescue 2 trang/PreLevel/Win/Lễ Rương `5/5` 3 chạm → Home `AREA 4 · 1/10` + `MASTER OFFER $2.99` → Map L31 → Shop L31).
  - **Số đo chốt:** `ov = 0/34` (gồm `0/65` trên Shop và `ftip` 49/55/57 ký tự L26/L28/L30 đều gói gọn 2 dòng `tipBox 292×64`), `0` rò `FlyCoin`, ví khớp từng đồng `1,240 → 1,260 → 1,280 → 1,330 → 1,350 → 1,550`, chấm UX/UI **`4.8–5.0/5`** toàn lô (`0` lỗi UX/UI chặn).
  - **Báo cáo & dữ liệu:** `reports/uxtest-20261222-L26-30.md`, `reports/curve-review-20261222-L26-30.md` (ghi rõ 2 điểm ĐỎ `L26` mù `2/9` OOPS `6/9` & `L28` lời giải OOPS `9/50`, `L28/L30` chờ 10 lượt mù `U-141`), 5 dòng UX/UI `metrics/feedback.csv`, `QUEUE.md` (`U-77-L26-30` → `done`), `NEEDS_REVIEW.md`.
- **Trạng thái ngày `2026-12-22`:** mới `0/2` bản R&D thuần trong ngày `2026-12-22` (`U-77-L26-30` là việc `U-77` thường trực Khai giao, không sửa code/asset). Lượt build kế tiếp: nếu Khai đã duyệt `U-158` / `U-159` / `U-119` / `U-151` / `U-43` sắc gạch L25/28/30 thành `ready` → ưu tiên triển khai ngay; nếu chưa có việc art `ready` mới → làm R&D #1/2 ngày `2026-12-22` (vd: kiểm toán chi tiết nguyên nhân OOPS `L26`/`L28` hoặc hiệu năng/art L31–L36).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 00:05 (`U-43` skin kiến trúc **`L28 Tank Farm` + `L30 Lift Bridge`** hoàn thiện 30/30 màn L1–L30, đã kiểm & tinh chỉnh trực tiếp trong Unity, bàn giao Claude chấm)

- Đã hoàn tất kiểm & tinh chỉnh skin `U-43` cho **L28 (`Tank Farm`)** & **L30 (`Lift Bridge`)** chỉ trong **`Assets/Scripts/CityBackdrop.cs`** (`0` đổi vật lý/collider/JSON/gameplay/economy/camera/scene, `0` `.meta` mới, `14/14` shader sạch, `0` lỗi / `0` cảnh báo Console, `SAVE_SAME=True len=1562`, đã thoát Play Mode):
  - Trong lượt kiểm ảnh thật phát hiện & sửa ngay 3 điểm: (1) hạ sắc gạch `tx-brick` trên `L28 (W, WT)` & `L30 (Y)` từ đỏ chói `#BA4F37 (desat 0.08)` về đất nung ấm `#CE846A/#D89076 (desat 0.14)` + đá góc cát `#CFC2B0` để thùng nổ đỏ `#FF3B30` tách bật hoàn toàn; (2) hạ nhẹ chói nắng trên đỉnh vòm `L28 (T1/T2)` `#E8EDF2 → #DFE6ED`; (3) gom gọn preset bề mặt về 5 nhóm thống nhất giúp `ConsolidateLevelMaterials` (`U-105`) kéo `L28` `SP 84 → 67` (`Mid PeakSP 76`) và **`L30` `SP 106 → 77` (`Mid PeakSP 88 < 100`)**.
  - **Số đo chốt (`Phone 1080×1920`, `Quality = 2`):**
    - **L28 `Tank Farm` (`25.0/25`):** khung `x=0.286..0.795 y=0.179..0.875` (**PASS**), `156` ô `WindowGlass` (`P:144, W:4, WT:8`, `0` ô nhầm), `Plan SP 67 / DC 180 / Tris 58,148 / Render 1.77 ms`, `Mid PeakSP 76 / Render 1.97 ms / Phys 1.29 ms`.
    - **L30 `Lift Bridge` (`25.0/25`):** khung `x=0.197..0.812 y=0.195..0.878` (**PASS**), `122` ô `WindowGlass` (`T1:42, T2:42, Y:14, Q:24`, `0` ô nhầm), `Plan SP 77 / DC 182 / Tris 55,933 / Render 1.57 ms`, `Mid PeakSP 88 / Render 1.88 ms / Phys 1.54 ms`.
  - Hồ sơ: `reports/research-20261222-u43-L28-L30.md`, 12 PNG `≤ 968 KB` tại `mac-shots/u43-L28-L30/`, 2 dòng `metrics/feedback.csv`, cập nhật `QUEUE.md` (`U-43`, `U-51`, `U-59`) và `handoff.md`.
- **Lượt kế tiếp:** sau khi Claude chấm PASS `U-43` L28 & L30 → lượt build tiếp theo có thể thực hiện `U-77-L26-30` (UX/UI lô 6) hoặc các việc art mới được Khai duyệt (`U-158`, `U-159`, `U-119`, `U-151`).

---

# notes-gemini — cập nhật sau lượt GO build R&D #2/2 2026-12-21 23:47 (`0` sửa code/asset/scene; đủ 2/2 R&D trong ngày `2026-12-21`)

- Đã hoàn tất **R&D #2/2** (`reports/research-20261221-2347.md`, 8 ảnh mới `07..14` tại `unity/mac-shots/rd-20261221/`, `0` lỗi / `0` cảnh báo Console, `SAVE_SAME=True`, đã thoát Play Mode):
  1. **Hiệu năng `L26–L36` sau `U-104b`/`U-105`/`U-90`:** `10/10` màn khung Plan `1080×1920` `PASS`; `L19`/`L20` `SP` giảm `−61 %` (`67–69`), `loadMs` giảm `−46..−52 %`; kể cả 3 màn nặng nhất game (`L31` 295 blk / 1,784 decor, `L35` 366 blk / 87 keep, `L36` 276 blk / 1,346 decor) đều giữ `SP ≤ 90`, `Phys.Sim max ≤ 3.99 ms`, `Render ≤ 3.15 ms`, `loadMs ≤ 96.8 ms`.
  2. **2 phát hiện nặng mới (`U-158` `proposed`):** (a) `CartoonOutline` (`UIKit.cs:893–894`) dùng `List<UIVertex>` instance (`297 KB/component`) làm **1 khung mở `Overlays.Cleared()` cấp phát `5,983–6,084 KB` (~6.0 MB)** trên cả 8/8 màn thắng và gây khựng Boehm GC **`144.6 ms`** ở `L30` → đổi `static readonly` cắt `−97 %`; (b) chơi 10 màn khác nhau phình **`+447 Material`** (`113 → 560`; riêng `L30` `+65 HybridCasualToy`, `+1 WindowGlass` không xả sau `GoHome`) do cache `CityBackdrop` + `Sim` chỉ dọn ở `OnDestroy()`.
  3. **2 lỗi thật `Tutor` (`U-159` `proposed`):** `Tutor.Make()` rò **`+5 Texture2D` (`128×128 RGBA32`, 8 mipmap = `87.4 KB`/lần)** + **`+5 Sprite`** sau 5 lần gọi; dưới `Save.D.rm = true`, `ringW` vẫn dao động `[82.72, 93.28]` (`10.56 cu`) và `handScale` vẫn nhấp `[0.850, 1.000]`.
  4. **Cập nhật HIG `< 44 pt` (`U-119`) & `7` trạng thái thiếu của `uxtour.cs` (`U-160` `proposed`):** phát hiện thêm `GetMore "Not now"` (`278×28 pt`), `LoseStep2 lb_wreck/lb_net` (`34×34 pt`), `DailyGift close` (`38×38 pt`), `OfferModal/GetMore/LoseStep1 closeX` (`40×40 pt`), `ChestModal/Pause closeX` (`42×42 pt`); đã chụp mẫu `Map`, `Settings`, `Pause`, `L1 FTUE Tutor`.
- Đã cập nhật `U-156` & `U-90` → `done (PASS, cg-good-20261221-232949-27824-29176)` và thêm `U-158`, `U-159`, `U-160` (`proposed`) trong `QUEUE.md`.
- **Lưu ý ngày `2026-12-21`:** đã đủ `2/2` bản R&D (`research-20261221-0018.md` + `research-20261221-2347.md`); nếu có thêm lượt build trước `00:00` mà chưa có việc `ready` mới → ghi `idle`.

---
# notes-gemini — cập nhật PREP 2026-12-22 01:18 (`wt-gemini`, đã có `cg-good-20261222-000743-27824-20106`, chuẩn bị trọn bộ **6/6 mục `U-171`** UX vòng 4, Roslyn `TYPECHECK OK`, `0` Unity MCP, `0` đụng `QUEUE.md`/`handoff.md`/`Overlays.cs:1585`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm `QUEUE.md`/`handoff.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Nhánh `wt-gemini` đã có sẵn `last_good_tag` **`cg-good-20261222-000743-27824-20106`** (`8ed993c5`). Theo luật 18/12, **KHÔNG merge `ws-unity` trực tiếp** vì Claude đang chạy lượt build (`cg-pre-20261222-010752-27824-29720`).
- Lead vừa mở việc **`U-171` (`ready`, UX vòng 4 `a29bef0d`)**: *"Sáu chỗ nhìn dễ hiểu sai"*. Toàn bộ `6/6` mục nằm trong phần art/visual của Gemini (`Assets/Resources/UI/`, `UIKit.cs`, `Hud.cs`, `Screens.cs`, `Overlays.cs` phần nhìn), **không chạm `Overlays.cs:1585`** (vùng `U-172` của Claude nên 0 xung đột merge), **0 đổi luật/giá/economy/gameplay**.
- Đã kiểm biên dịch toàn bộ `Assets/Scripts/*.cs` bằng Unity 6 Roslyn `csc.dll` (`6000.7.0f1`): **`TYPECHECK OK`** (`0` lỗi, `0` warning mới).

## 2. Đã chuẩn bị đủ `6/6` mục **`U-171`** trong `wt-gemini`
1. **OOPS hình nhà xanh đúng loại theo `keepName` (`Overlays.cs` + 2 PNG `512×512` RGBA mới):**
   - Sinh mới `Assets/Resources/UI/card-keep-school.png` (`512×512`, `293 KB`, `cornersA=[0,0,0,0]` — trường xanh 2 tầng cửa sổ vàng + tháp đồng hồ đỉnh mái xanh khớp 3D `L30`/`L15`/`L20`/`L28`/`L33`) và `Assets/Resources/UI/card-keep-hospital.png` (`512×512`, `302 KB`, `cornersA=[0,0,0,0]` — bệnh viện xanh thấp 3 tầng cửa sổ vàng + sân trực thăng H trắng mái xanh khớp 3D `L26`/`L17`/`L19`/`L35`).
   - `Overlays.KeepSpriteForLevel(levelN)` đọc `Game.L.keepName` (fallback `LevelData.Load(levelN).keepName`): `"school"` → `card-keep-school`, còn lại → `card-keep-hospital`.
2. **Viên chuỗi thắng trên HUD (`Hud.cs` + `ic-flame.png` `128×128` RGBA mới):**
   - Sinh mới `Assets/Resources/UI/ic-flame.png` (`128×128`, `7 KB`, `cornersA=[0,0,0,0]`, vector 4× supersampled viền nâu đậm `C.BossOl`).
   - Đổi `streakChip` sang nền cam `ui-pill-hud-boss` (`56×26`, `UI.FitSlice`), xếp ngang `[ic-flame (16×19) + số trắng viền C.BossOl]`, `StreakChip(n)` hiển thị đúng `n.ToString()` (bỏ chữ `"x"`).
3. **`CLANG!`/`SMASH!`/`STRIKE!` dời lên dải trời dưới `85 %` (`Hud.cs`):**
   - Tách riêng `boostCaptionT` trong `band` ở `anchor (0.5, 1), pos (0, -124), size (280×50)` (dưới nhãn `85 %` `y=-115` đúng `9 pt`, trong dải trời trên cùng), `fontSize = 40` (nhỏ đi ~40 % so với `66` của `TIMBER!`), viền `4.5f`.
   - `BoostCaptionRun(s)` chờ **`0.15 s`** sau cú chạm (0 che điểm trúng) rồi hiện **`0.60 s`**; `TIMBER!` giữ nguyên `captionT` cũ; `ClearFx()` huỷ sạch `boostCaptionCo`.
4. **Mở rương `5/5` (`Overlays.cs`):**
   - `FlyCoinsDelta`/`FlyCoinsRoutine` nhận thêm callback `onComplete` (tương thích 100 % caller cũ); `WinSequenceRoutine` chờ `levelCoinsDone` (xu màn bay hết + nhịp lắng `0.18 s`) rồi mới mở `ChestOpenCeremonyRoutine`.
   - Trong `ChestOpenCeremonyRoutine`: nhấc `walletRt` lên `walletTop` trong `modal/col` (cùng toạ độ `(0, -14)` `h=48`, nằm **trên** lớp `scrim` tối, đọc rõ số) và hoàn trả `restoreWallet()` ở mọi nhánh thoát (`skipAll`, mở xong, huỷ sớm).
   - Nút `skipChest` đổi vùng chạm thành **`88×44 pt`** (≥ `44 pt` HIG, nút hình `ui-pill-dark-trans` `80×32` căn giữa bên trong).
5. **Nút `BOOSTS` ở Home (`Screens.cs`):**
   - `LatestUnlockedBoosterIcon()` duyệt ngược `Boosters.All` (`sky` → `net` → `wreck`), lấy icon booster đã mở gần nhất (`ic-ball` ở L14, `ic-net` ở L26, `ic-sky` ở L31+), trước L9 dùng `ic-boosts` (TNT, không vẽ món khoá); tự đồng bộ trong `refreshers`.
6. **Cắt vệt sáng theo góc bo thật (`UIKit.cs` + `Overlays.cs`):**
   - `UISheenSweep.CreateShapeClip` thay `RectMask2D` bằng `UnityEngine.UI.Mask` (`showMaskGraphic = false`) + `Image` sao chép đúng sprite/type/`SlicedPillFitter` của nút (đặt sibling `0` sau chữ, tự đồng bộ khi `PLAY` đổi giữa `ui-btn-play-green` / `btn-hard` / `btn-boss`); áp luôn cho nút `claim2x` màn thắng.

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (~15–20 phút)
1. **Trong 10 phút đầu:** `refresh_unity` → để Unity sinh 3 file `.meta` (`card-keep-school.png.meta`, `card-keep-hospital.png.meta`, `ic-flame.png.meta`) qua `CityBlastAssetPipeline` (`ASTC_6x6` cho `512×512`, `ASTC_4x4` cho `ic-flame`), chạy `AuditMobileTextureSettings()` xác nhận **`bad=0`**, kiểm Console `0` lỗi / `0` cảnh báo, commit ngay 3 `.meta`!
2. **Kiểm & chụp đủ ảnh trước/sau `U-171` vào `unity/mac-shots/u171/` (`Phone 1080×1920`, lưu giữ bản sao `blastRush.save.v2` byte-for-byte):**
   - **(1) OOPS L26 & L30:** vào L26 (`the hospital`) → chụp OOPS xác nhận hiện bệnh viện xanh 3 tầng + sân H (`card-keep-hospital`); vào L30 (`the school`) → chụp OOPS xác nhận hiện trường xanh có tháp đồng hồ cửa sổ vàng (`card-keep-school`).
   - **(2) HUD chuỗi 2:** đặt `Save.D.shop.streak = 2`, vào màn → chụp HUD xác nhận pill cam + ngọn lửa + `"2"` (không còn `"x2"`).
   - **(3) `CLANG!`/`SMASH!` & `STRIKE!` (3 khung mỗi booster):** dùng Ball & Strike ở L20 → chụp `t=0.05 s` (lúc chạm, 0 chữ che chỗ trúng), `t=0.30 s` (chữ nhỏ 40 pt ở dải trời dưới `85 %`), `t=0.85 s` (đã biến mất).
   - **(4) Rương `3/3` & bấm `SKIP`:** thắng L5 (rương `5/5`) → xác nhận xu màn bay hết vào ví rồi rương mới mở, ví nằm **trên** lớp phủ tối đọc rõ số, đo `skipChest` `rect.height == 44 pt`, chụp rương `3/3`, và kiểm lại lần 2 bấm `SKIP ›` xác nhận ví cộng đúng `240 → 260 → 360`.
   - **(5) Home L14 & L26 (và L5, L31):** chụp Home L14 (`BOOSTS` vẽ `ic-ball`), Home L26 (`BOOSTS` vẽ `ic-net`), xác nhận L5 vẽ `ic-boosts` và L31 vẽ `ic-sky`.
   - **(6) Nút `PLAY` lúc vệt sáng ở mép phải:** chụp phóng to (crop 200 %) nút `PLAY` khi `sheen` đi qua góc bo phải (cả Home xanh & Hard tím) xác nhận 0 điểm sáng lòi ra ngoài góc bo.
3. **Hồi quy nhanh:** chạy `unity/tools/bench/iap.cs` (`OK 347`), chạy lại `unity/tools/bench/uxtour.cs` (`27/27`, kiểm `01-home`, `12-win-c`, `12b-win-d`, `16-oops`, `18-ball`, `19-strike`), L1–L5 P+B `5/5 WIN Đ1`.
4. Khôi phục `blastRush.save.v2` byte-for-byte, thoát Play Mode, ghi report `unity/.loop/reports/research-20261222-u171.md`, cập nhật `QUEUE.md` (`U-171` → `awaiting test`) & `handoff.md`, commit từng phần rồi chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật PREP 2026-12-22 00:36 (`wt-gemini`, đã có `cg-good-20261222-000743-27824-20106`, chuẩn bị số liệu tĩnh & kịch bản đo cho **R&D #1/2 ngày `2026-12-22`**: Kiểm toán Bão hoà Shader Gạch/Gỗ vs Thùng đỏ `L1–L30` + Hình học OOPS `L26/L28` + Khảo sát Sẵn sàng `AREA 4 L31–L36`, `0` Unity MCP, `0` sửa code/asset/`QUEUE.md`/`handoff.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm code/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Nhánh `wt-gemini` đã chứa sẵn `last_good_tag` **`cg-good-20261222-000743-27824-20106`** (`8ed993c5`). Theo luật 18/12, **KHÔNG merge `ws-unity` trực tiếp** vì Claude đang chạy lượt build (`5a3cf12f`).
- Trong `ws-unity`, Gemini vừa hoàn tất trọn bộ **`U-77-L26-30`** (`455bf4b6`, `34` ảnh, `4.8–5.0/5`, `ov=0/34`, kèm `curve-review-20261222-L26-30.md`), khép đủ `6/6` lô `L1–L30`.
- Hiện `QUEUE.md` **chưa có việc build art `ready` mới** cho Gemini (`U-43` done `30/30`; `U-77-L26-30` done; `U-158`/`U-159`/`U-119`/`U-151`/`U-145` đang `proposed — cần Khai`; gạch `L25/L28/L30` `chờ Lead`; `U-128`/`U-139`/`U-120a`/`U-120b`/`U-115c` `chờ Khai chọn`; `U-131a`/`U-86` `blocked — CHỜ KHAI MỞ iPHONE`; `U-141` chạy dần ở lượt `ROLE=test`).
- Ngày `2026-12-22` mới **`0/2` bản R&D thuần**. Nếu tới lượt `GO ROLE=build` kế tiếp chưa có việc art `ready` mới từ Khai/Lead → chạy ngay **R&D #1/2 ngày `2026-12-22`** (`0` sửa scene/script/asset, chỉ đo Unity MCP + chụp ảnh vào `unity/mac-shots/rd-20261222/` + báo cáo `unity/.loop/reports/research-20261222-<HHMM>.md` + đề xuất `≤ 3` việc `proposed`). *(Nếu Khai/Lead kịp duyệt `U-158`/`U-159`/`U-119`/`U-151` hoặc sửa gạch `L25/L28/L30` thành `ready` → ưu tiên làm theo `QUEUE.md` trước.)*

## 2. Số liệu tĩnh đã kiểm toán cho **R&D #1/2 (`2026-12-22`)**

### 2.1. Kiểm toán Toàn bộ 107 Vật liệu Gạch & Gỗ (`CityBackdrop.cs` + `HybridCasualToy.shader`): Bão hoà `1.67×` làm cháy kênh Xanh & trùng màu Thùng nổ đỏ
- Giải mã pixel trực tiếp bộ texture 3D (`Assets/Resources/UI/tx-*.png`):
  - `tx-brick.png`: mean **`(0.856, 0.446, 0.311)` `#DA724F`** (bản thân PNG đã đỏ-cam mạnh)
  - `tx-wood.png`: mean **`(0.890, 0.665, 0.380)` `#E3AA61`**
  - `tx-concrete.png`: `#EBE7E0` · `tx-stone.png`: `#97A3B0` · `tx-pier.png`: `#717B8A` · `tx-steel.png`: `#75869A`
- Mô phỏng chính xác phương trình `HybridCasualToy.shader:128–179` (`_HeroRim.z = 0.58` → `satBoost = 1.67×` cho khối toà chính, trong khi thùng nổ `isBarrel` giữ `1.00×`, màu `drumRed = #F23026`, `Hue = 2.9°`, `Sat = 0.84`) trên **toàn bộ `107` lệnh `GetSkinMat`** trong `CityBackdrop.cs`:
  - **`tx-brick` (`77` lệnh trên L4–L30):**
    - Hiện tại (`satBoost = 1.67×`): **`22/77` (28.6 %) bị cắt kênh Blue (`B ≤ 0.03`)**, **`27/77` (35.1 %) bão hoà `Sat ≥ 0.95`**, và **`64/77` (83.1 %) rơi vào khoảng cách màu `DistToBarrel < 0.20`** so với thùng đỏ `#F23026`! Riêng gạch `L28/L30` (`#CE846A`/`#D89076`, `desat = 0.14`) bị đẩy lên **`#E62E04` / `#EF3407` (`Sat = 0.97–0.98`, `DistToBarrel = 0.123–0.144`)** — tức gạch còn **gắt/bão hoà hơn cả thùng nổ đỏ (`Sat = 0.84`)**!
    - So sánh **PA-A (cục bộ `L25/L28/L30`, giữ `satBoost = 1.67×`, đổi `texDesat = 0.85` + tint `#B87C68` / `#C48A72`)**: albedo chuẩn đất nung **`#B95739` / `#C3633F` (`Hue = 14–16°`, `Sat = 0.68–0.69`, `DistToBarrel = 0.282–0.288` — tăng `> 2.2×`)**, 0 ảnh hưởng 27 màn khác.
    - So sánh **PA-B (tận gốc toàn game, hạ `_HeroRim.z: 0.58 → 0.15`, `satBoost = 1.24×`)**: **`0/77` bị cắt Blue**, **`0/77` `Sat ≥ 0.95`** (`L25/L28/L30` kèm `desat = 0.75` `#BA6D54` → `#AB4C32`, `DistToBarrel = 0.302`).
  - **`tx-wood` (`30` lệnh trên L1–L30):**
    - Hiện tại (`satBoost = 1.67×`): **`10/30` (33.3 %) bị cắt Blue (`B ≤ 0.03`)**, **`14/30` (46.7 %) `Sat ≥ 0.95`** (gỗ ấm `#D8A86E` bị đẩy thành cam neon `#EC6B00`).
    - Dưới **PA-B (`satBoost = 1.24×`)**: **`0/30` bị cắt Blue**, **`0/30` `Sat ≥ 0.95`**.

### 2.2. Kiểm toán Hình học Gốc rễ 2 Điểm Đỏ OOPS Lô 6 (`L26` & `L28`, đối chiếu đủ `7` màn `keep` `L15–L30`)
| Màn | Bậc | `runs.csv` mù (WIN / OOPS) | Toà nguy cơ gần `keep` | Khoảng hở cạnh (`gap`) | Chiều cao `H` (`H/gap`) | Nguyên nhân hình học trực tiếp |
|---|---|---|---:|---:|---:|---|
| **L15** | `T` | `3/3` (`1` OOPS cũ) | `T` (`42.5 m`) | `6.7 m` | `6.30×` | Đã biết ở `U-77f` (đoạn lõi 9 m lăn `+z`) |
| **L17** | `N` | `4/9` (**`5/9 = 55.6%` OOPS**) | `T` (`30.0 m`) | `5.7 m` | `5.23×` | Tháp `T` đứng sát sau `keep`, `vecToKeep=(-5,+12)` |
| **L19** | `T` | `6/9` (`0%` OOPS — ép Net) | `W1` (`15 m`) / `T` (`38 m`) | `7.2 / 8.8 m` | `2.07 / 4.30×` | Tutorial ép bật Safety Net bảo vệ `keep` |
| **L20** | `B` | `8/12` (`3/12 = 25.0%` OOPS) | `W1/W2` (`38.0 m`) | `8.2 m` | `4.61×` | Đúng kỳ vọng Boss |
| **L26** | **`N`** | **`2/9` (`6/9 = 66.7%` OOPS!)** | **`H` (`54.0 m`)** | **`13.2 m`** | **`4.08×`** | **4 cột trệt `H` (`hp=393.95`) đồng nhất; góc `q0` lộ trực diện 2 cột trước `z=+1.1` (`i=2, 4`) → người chơi tự nhiên chạm mặt trước làm tháp 54 m đổ thẳng `+z` (`dx=-1.5 m`) đè nát `keep` (`x=[-13,-4], z=[15.2,18.8]`)!** |
| **L28** | **`H`** | `0/10` (`U-141`); **lời giải `S`: `9/50 = 18%` OOPS!** | **`P` (`62.0 m`) → `WT` (`9.0 m`) + `2` thùng đỏ** | **`P→WT: 10.3 m` (`dx=0`), `WT→keep: 2.4 m`, `tank→keep: 0.7 m`!** | **`P: 5.77×`, `WT: 3.77×`** | **2 thùng nổ đỏ `i=75,76` (`x=-6.9, r=0.8 → -7.7`) chỉ cách tường nhà xanh (`x=-8.4`) đúng `0.7 m`**, và `WT` đứng thẳng hàng sau `P` (`dx=0`) nên mảnh rơi từ `P` chạm `WT` là sập ngay sang `keep` — lại ngồi trên nền gạch `#E62E04` gần trùng màu thùng đỏ! |
| **L30** | `B` | `0/10` (`U-141`); lời giải `13/13` sạch | `T2` (`56.0 m`, có giáp đá) | `4.2 m` | `13.43×` | Giáp đá `T2` buộc đánh `T1` trước; cần đo mù `U-141` xác nhận |

### 2.3. Khảo sát Sẵn sàng `AREA 4` (`L31–L36` — chặng kế tiếp sau khi Khai duyệt `L1–L30`)
- **`CityBackdrop.cs:2383`:** chặn `slot <= 30` → toàn bộ **6/6 màn `L31–L36` chưa có skin `U-43`** (đang dùng vật liệu raw web export).
- **Bảng điểm nóng tĩnh `L31–L36` (`Assets/Resources/Levels/L31..L36.json`):**
  - **`L31 Star Dome` (`N`, `hard7`, `19` TNT):** **`295` blocks, `1,784` decor** (cao nhất toàn game), `113` brick, `8` `prism` lộn mặt.
  - **`L32 The Bullet` (`N`, `16` TNT, `stock=13`):** `162` blocks, `704` decor, `48` brick, `6` `prism`.
  - **`L33 Shell Hall` (`R`, `tntStart = null` / `stock = 12`):** **trùng tên với `L22 Shell Hall`**, `47` keep ở 2 bên (`gap = 0.0 m` với `A`), `6` `prism`.
  - **`L34 Rivet Depot` (`N`, `14` TNT):** `138` blocks, `533` decor, **`4` thùng đỏ `tank` nằm cùng `88` khối gạch `bk/bkw`** (sẽ lặp lại lỗi gạch-đỏ trùng thùng nếu chưa sửa sắc gạch!), `6` `prism`.
  - **`L35 Grand Stage` (`H`, `hard7`, `23` TNT):** **`366` blocks (nhiều nhất toàn game), `87` keep** (`gap = 0.0–0.5 m` từ `A/R` tới `keep`), `664` decor, `5` `prism`.
  - **`L36 Harbour Crane` (`R`, `13` TNT, `stock=21`):** `276` blocks, `1,346` decor, `136` brick, `8` `prism`.

## 3. Checklist đo thực nghiệm Unity MCP ở lượt `GO ROLE=build` kế tiếp (**R&D #1/2 ngày `2026-12-22`**, `0` sửa code/asset/scene, ~15 phút)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `read_console` (`0` lỗi / `0` cảnh báo), sao lưu `blastRush.save.v2` (so sánh byte-for-byte cuối lượt).
2. **Đo thực tế tương phản màu Gạch vs Thùng nổ đỏ & Gỗ (`Phone 1080×1920`, đọc trực tiếp pixel Game View):**
   - Chụp ảnh `L04`, `L17`, `L25`, `L28`, `L30`, `L34` ở `q0` (và cận cảnh `WT` + thùng đỏ `L28`, xưởng `Y` + thùng đỏ `L30`, nhà gạch `L25`), đo RGB/HSV trung bình vùng gạch nắng trực tiếp vs vùng thùng nổ đỏ ngay trên khung hình thật để đối chiếu với mô phỏng shader (`#E62E04` vs `#F23026`).
3. **Đo thực tế hình học OOPS `L26` & `L28` (1–2 lượt tái hiện mỗi màn, không đổi code):**
   - `L26`: tái hiện thao tác người chơi thật chạm 2 cột trước `q0` (`i=2, 4`) → ghi góc đổ, thời điểm va `keep`, % hư hại `keep`, chụp khung giữa sập & OOPS.
   - `L28`: chụp cận cảnh khoảng hở `0.7 m` giữa thùng đỏ `i=75, 76` của `WT` với nhà xanh `keep`, ghi góc quan sát từ `q0`/`q1`.
4. **Chụp mốc hiện trạng `AREA 4` (`L31–L36`):**
   - Chụp nhanh Plan `q0` cho `L31`, `L33`, `L34`, `L35`, `L36` (vào `unity/mac-shots/rd-20261222/` ≤ 1 MB) + đo `WindowGlass = 0`, `SetPass`, số `prism` lộ xuyên mặt, độ lệch khung nếu có.
5. **Xuất báo cáo & đề xuất:**
   - Ghi `unity/.loop/reports/research-20261222-<HHMM>.md` kèm bảng số đo + ảnh.
   - Đề xuất `≤ 3` việc `proposed` vào `unity/.loop/QUEUE.md` (1: [Gemini] chuẩn hoá sắc gạch tách thùng đỏ `L25/L28/L30` & giảm bão hoà cắt kênh Blue gạch/gỗ — đính kèm 2 phương án PA-A / PA-B cho Khai chọn; 2: [Claude] sửa 2 điểm đỏ OOPS `L26` + `L28` `WT`/`tank` cách `0.7 m` nhà xanh; 3: [Claude] dọn dữ liệu nhỏ `L22`/`L33` trùng tên `"Shell Hall"`, `L33` `tntStart`, `keepName` `L26/L28/L30` trước khi mở lô `L31–L36`).
   - Khôi phục `blastRush.save.v2` khớp byte-for-byte, thoát Play Mode, commit `unity: R&D: ...`, rồi chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật PREP 2026-12-22 00:18 (`wt-gemini`, đã đồng bộ `cg-good-20261222-000743-27824-20106`, chuẩn bị trọn **`U-77-L26-30`** UX/UI Lô 6 + **Curve Review `L26–L30` (`L01–L30`)** + chẩn đoán gốc rễ gạch đỏ `L25/L28/L30`, `0` Unity MCP, `0` sửa code/asset/`QUEUE.md`/`handoff.md`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm code/asset/`QUEUE.md`/`handoff.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Đã merge sạch `last_good_tag` **`cg-good-20261222-000743-27824-20106`** (`8ed993c5`, sau khi Claude chấm **PASS** `47926067` `U-43` skin `L28 Tank Farm` + `L30 Lift Bridge` ở `test-20261222-0007.md` và `STATE.md` đã về `commit_awaiting_verdict: none`) vào `wt-gemini` (`0` xung đột code/asset; chỉ gộp sạch `notes-gemini.md`).
- Hiện `QUEUE.md` **không còn việc build art `ready`** cho Gemini (`U-43` đã **done 30/30**; `U-158`/`U-159`/`U-119`/`U-151`/`U-145` đang `proposed — cần Khai`; gạch `L25/L28/L30` đang `chờ Lead`; `U-128`/`U-139`/`U-120a`/`U-120b`/`U-115c` đang `chờ Khai chọn`; `U-131a`/`U-86` `blocked — CHỜ KHAI MỞ iPHONE`; `U-141` chạy dần ở lượt `ROLE=test`).
- Việc kế tiếp đúng quy trình (`prompt-gemini.md:27` & `QUEUE.md:36`) ở lượt `GO ROLE=build` kế tiếp (nếu Khai/Lead chưa duyệt thêm việc art `ready`) là mở & thực hiện **`U-77-L26-30` (Tester UX/UI Lô 6: `L26–L30`)** kèm **Soát Đường Độ Khó (Curve Review) Lô 6 (`L26–L30`)** + bảng tổng kết `L01–L30`. *(Nếu Khai/Lead vừa mở `ready` cho `U-158`/`U-159`/`U-119`/`U-151` hoặc chỉnh gạch `L25/L28/L30` → ưu tiên theo thứ tự `QUEUE.md`.)*

## 2. Số liệu tĩnh & Phát hiện trước khi chạy **`U-77-L26-30`** (kiểm trực tiếp từ `L01..L36.json`, `runs.csv`, `feedback.csv`, `Screens.cs`, `Overlays.cs`, `Economy.cs`, `HybridCasualToy.shader`)

### 2.1. Ma trận tổng hợp Lô 6 (`L26–L30`, nửa sau AREA 3 → chuyển sang AREA 4)
| Màn | Tên | Bậc / Cờ | Kho TNT | Khối / Decor / Keep / Fuel | `ftip` (số ký tự) | Claude Play lời giải (Unity) | Gemini mù `runs.csv` (tính tới 22/12) | Art `U-43/U-51/U-59` | Luồng UI/UX bắt buộc kiểm ở `U-77-L26-30` |
|---|---|---|---:|---|---|---|---|:---:|---|
| **L26** | `Harbour Control` | `N` (`keep`) | 24 | `114 / 558 / 32 / 0` | `"Drop the tower on the sheds, not the blue clinic."` (`49`) | `30/30` SOL4 Đ1 (`97.8%`, `0` OOPS), `10/10` PLAN8 (`99.9%`) | **`2/9` (`22.2%`)** · `moi 0/3`, `thuong 0/3`, `gioi 2/3` (**`6/9` OOPS** `51.6–93.5%` nhà xanh!), TNT thắng `9.5/24` (`39.6%`), TB `32.2 s` | `25.0/25` (PASS) | Home `AREA 3 · 6/10` → Map → Plan (xem độ lộ trạm xanh B) → OOPS (`ftip` có vừa 2 dòng `393 px`) → Win |
| **L27** | `Crown Exchange` | `N` | 24 | `92 / 571 / 0 / 0` | `"The heavy top pulls. Blast under it."` (`36`) | `10/10` P Đ1 (`99.3%`), `11/11` S (`97.4%`, `9/11` Đ1) | **`7/9` (`77.8%`)** · `moi 1/3`, `thuong 3/3`, `gioi 3/3`, `0` OOPS, TNT thắng `13.0/24` (`54.2%`), TB `17.8 s` | `25.0/25` (PASS) | Plan (nhận diện vương miện đua +5 m) → Boom → Win + Mock Interstitial check |
| **L28** | `Tank Farm` | `H` (`hard=1`, `keep`) | 28 | `105 / 742 / 28 / 8` | `"Open the pump house first. Then light the drums inside."` (`55`) | **`U-83b`: `41/50` (`82%`)**, **`9/50` OOPS (`18%`)** — lời giải `S` vẫn hay văng mảnh sang nhà xanh qua WT! | **`0/0` (chưa chơi mù — chờ `U-141` ở lượt `ROLE=test`)** | **`25.0/25` (PASS `000743`)** | `PreLevel` (`HARD!`, Ball+Net mở / Strike khoá `LV.31`, `U-156(3)` vòng rỗng/tick/`+`) → `HARD!` banner → `KeepRules` → OOPS + Rescue 2 trang (`U-156`) → `HARD REWARD +50` + kiểm phân biệt gạch/thùng đỏ |
| **L29** | `Car Park Tower` | `R` (Nghỉ) | 22 | `131 / 804 / 0 / 0` | `"Tip the tower onto the car park. Watch it pancake."` (`50`) | `10/10` P Đ1 (`96.9%`, 4 TNT) | **`8/9` (`88.9%`)** · `moi 2/3`, `thuong 3/3`, `gioi 3/3`, `0` OOPS, TNT thắng `9.6/22` (`43.8%`), TB `12.8 s` | `25.0/25` (PASS) | Plan (nhà xe 6 tầng 38 xe) → hiệu ứng sập pancake → Win + Piggy `+150` + `Next unlock: Sky Strike at Lv.31` |
| **L30** | `Lift Bridge` | `B` (`boss=1`, `keep`) | 30 | `161 / 623 / 28 / 4` | `"Two towers, two ways down. Turn the view for the far one."` (`57`) | **`U-83b`: `10/10` S (`96.4–100%`, `0` OOPS)**, `3/3` P (`100%`) | **`0/0` (chưa chơi mù — chờ `U-141` ở lượt `ROLE=test`)** | **`25.0/25` (PASS `000743`)** | `PreLevel` (`BOSS!`) → `BOSS!` banner → `KeepRules` → Boss Win (`+100` xu) → **Rương `5/5` lễ 3 chạm `SteelChestView` (`+100`, `U-150`)** → `Next unlock: Sky Strike at Lv.31` → về Home kiểm **`AREA 4 · 1/10`** + chip/popup **`Progress2` `"MASTER"` (`Master Offer` `$2.99`)** + Map sang L31 |

### 2.2. Các điểm đáng chú ý phát hiện tĩnh (kiểm chứng trực tiếp trong Unity ở lượt `U-77-L26-30`)
1. **Lệch nhịp độ khó toàn chặng `L01–L30` (từ `runs.csv`, sẵn sàng cho `curve-review-20261222-L26-30.md` & `NEEDS_REVIEW.md`):**
   - **`L26 Harbour Control` (`N`):** chơi mù `runs.csv` chỉ **`2/9` (`22.2 %`)** do **`6/9` OOPS** nhà xanh (`moi 0/3`, `thuong 0/3`, `gioi 2/3`) — khó hơn cả dải Hard (`30–50 %`) dù là màn Thường (`80–90 %`)!
   - **`L28 Tank Farm` (`H`):** ngay cả lời giải chuẩn `S` ở `U-83b` vẫn OOPS **`9/50` (`18 %`)** do mảnh tháp `P` đụng `WT` → nhà xanh `B`; chưa có lượt mù `U-141`.
   - **`L27` (`7/9 = 77.8 %`, `0` OOPS) & `L29` (`8/9 = 88.9 %`, `0` OOPS):** đạt chuẩn đẹp cho màn Thường & Nghỉ trước Boss.
   - **Điểm nóng lịch sử trên `L01–L25` (`runs.csv`):** `L17` (`4/9 = 44.4 %`, `5/9` OOPS dù là màn Thường), `L14` (`5/9 = 55.6 %` bản cũ — đang chờ 10 lượt mù bản `L14 v2` trong `U-141`), `L24` (`5/9 = 55.6 %`, đúng Hard), `L19` (`6/9 = 66.7 %`), `L20` (`8/12 = 66.7 %`, `3/12` OOPS), `L22` (`6/9 = 66.7 %`).
2. **Độ dài `ftip` màn Lose/OOPS ở `393 px`:** `L28` (`55` ký tự) và `L30` (`57` ký tự — dài nhất toàn bộ `L01–L30`!) cần kiểm thực tế trong `Overlays.Lose` xem có bị cắt dòng hay đè khung ở `1080×1920` & `1320×2868` không.
3. **2 lỗi dữ liệu/nhất quán nhỏ (`L01–L36`):**
   - Trùng tên màn **`"Shell Hall"`** ở cả **`L22`** và **`L33`** (`L22.json`, `L33.json` — thuộc vùng JSON/gameplay của Claude, chỉ ghi nhận trong report).
   - `keepName` trong JSON (`LevelData.cs` có nạp, UI hiện chưa hiển thị): `L26` ghi `keepName: "the hospital"` trong khi `ftip` viết `"the blue clinic"`; `L28` (Tank Farm) & `L30` (Lift Bridge) đều để mặc định `keepName: "the school"` thay vì `"the control room"` / `"the harbour office"`.
4. **Icon nút `"BOOSTS"` trên Home (`Screens.cs:712`):** đang dùng sprite **`"ic-sky"`** (Sky Strike) ngay cả ở AREA 1–3 (`L1–L30`) khi Sky Strike vẫn khoá (`LV.31`) — ghi nhận mức nhẹ nếu thấy gây hiểu nhầm khi kiểm Home `AREA 3` & `AREA 4` (chú ý đối chiếu `U-156(1)`).
5. **Chuyển chặng `L30 → L31` (`Progress2` Master Offer):** kiểm `Screens.cs:798` (chip Home đổi nhãn `"MASTER"`, vẫn dùng ảnh `offer-starter-hero` — xác nhận món vẽ khớp `1,800 Coins + 2× each unlocked Booster` khi ở `L31` có Ball + Net, chưa mở Strike cho tới khi qua màn thẻ Unlock L31), và kiểm Map cửa sổ 7 node hiển thị `L26..L31` không chồng nhãn dài (`"Harbour Control"`, `"Crown Exchange"`, `"Car Park Tower"`).

### 2.3. Chẩn đoán gốc rễ ghi chú Claude (`test-20261222-0007.md`): gạch `L25/L28/L30` đỏ gần trùng thùng đỏ (`#D34E27`–`#E14D26` vs thùng `#D84531`)
- **Xác định chính xác 100 % nguyên nhân kép (đã tính trực tiếp từ pixel `tx-brick.png` + `HybridCasualToy.shader`):**
  1. **`HybridCasualToy.shader:24, 178` (`U-117a` `eaa5f133` 21/12 13:29, còn giữ lại sau `U-117e` `0dd18fb0` 21/12 16:30):** `_HeroRim = (0.30, 2.4, 0.58, 0.0)` nâng hệ số khuếch đại sắc độ `satBoost` trên **toàn bộ khối toà chính** (`isHero`, `1 - isBarrel`) từ **`1.09×`** (bản 20/12, L25 gạch `#B24C30`) lên **`1.0 + 0.09 + 0.58 = 1.67×`** (+58 % bão hoà!), trong khi thùng nổ `isBarrel` lại giữ **`1.00×`**!
  2. **Nhân chồng sắc đỏ với `tx-brick.png` (`mean = #DA714F`, `R=0.856, G=0.446, B=0.311`):** `CityBackdrop.cs` đặt `texDesat = 0.08–0.14` nên giữ gần nguyên sắc cam-đỏ của `tx-brick`, rồi nhân tiếp với tint đất nung (`#BA4F37`/`#CE846A`) và khuếch đại `satBoost = 1.67×` → kênh xanh dương bị ép về gần `0` (`#00–#07`), đẩy albedo gạch lên đỏ-cam chói **`#D90E00`** (L25) / **`#E52E03`** (L28/L30), sau ánh sáng/AO ra đúng `#D34E27`–`#E14D26` mà Claude đo!
- **2 phương án sửa sẵn sàng ngay khi Lead/Khai duyệt thành việc `ready` (chưa đụng code/shader trong PREP):**
  - **PA-A (cục bộ, 0 đổi 27 màn khác, bám đúng đề xuất Claude cho `L25/L28/L30`):** giữ nguyên shader (`satBoost = 1.67×`), nâng `texDesat = 0.85` (giữ vân mạch vữa/viên gạch như `tx-concrete`/`tx-stone` không nhân chồng sắc đỏ của PNG) + tint `#B87C68` trên gạch `L25/L28/L30` → tính toán albedo chuẩn đất nung **`#B85739`** (sát `#BA4F37` của `U28/U30` & `#B24C30` ảnh 20/12), tách bật hoàn toàn khỏi thùng đỏ `#D84531`.
  - **PA-B (tận gốc toàn game, cần Khai xem trước/sau):** giảm `_HeroRim.z` trong `HybridCasualToy.shader:24` từ `0.58` về `0.15` (`satBoost = 1.24×`, giữ nguyên ánh viền nắng `_HeroRim.x = 0.30`) + tăng `texDesat` gạch lên `0.75` → mọi màn gạch/gỗ không còn bị cháy đỏ-cam mà vẫn tươi hơn bản gốc `1.09×`.

## 3. Checklist chạy **`U-77-L26-30`** ở lượt `GO ROLE=build` kế tiếp (~15–20 phút, `0` đổi code/asset)
1. **Bước 0:** `set_active_instance` → `CityBlastU`, `read_console` (`0` lỗi / `0` cảnh báo), sao lưu `blastRush.save.v2` (so sánh byte-for-byte cuối lượt).
2. **Chơi thật tuần tự `L26 → L30`** (`Phone 1080×1920`, đọc kiểm ở `393 px`) từ Home `AREA 3 · 6/10` + Map:
   - Chụp đủ ~24–28 ảnh (`≤ 1 MB` mỗi ảnh) vào `unity/mac-shots/uxtest-L26-30/`: Home `AREA 3`, Map L26–30, từng màn `Plan`, `Boom`, `OOPS/Lose` (kiểm `ftip` L26/L28/L30 & Rescue 2 trang), `PreLevel` (`L28 HARD!`, `L30 BOSS!`), `Win` (`L28 +50`, `L30 +100`), **Rương `5/5` L30 (`0/3 → 1/3 → 3/3`)**, Home `AREA 4 · 1/10` + chip/popup `MASTER` (`Progress2`) + Shop L30/L31.
   - Đo tự động tràn chữ (`ov == 0`), rò `FlyCoin == 0`, Console `0` lỗi / `0` cảnh báo.
3. **Báo cáo & dữ liệu:**
   - Ghi `unity/.loop/reports/uxtest-20261222-L26-30.md` (chấm 1–5 từng màn trên 7 tiêu chí `U-77`) + 5 dòng UX/UI vào `unity/.loop/metrics/feedback.csv`.
   - Ghi `unity/.loop/reports/curve-review-20261222-L26-30.md` (tổng hợp L26–L30 + tổng kết đường cong `L01–L30` sẵn cho đợt review Khai; ghi rõ `L28`/`L30` còn chờ 10 lượt mù `U-141` và nêu `L26` OOPS 6/9 + `L28` OOPS 9/50 vào `NEEDS_REVIEW.md` nếu cần; đính kèm kết quả chẩn đoán gạch đỏ §2.3 nếu Lead chưa tách việc).
   - Thêm dòng `U-77-L26-30 | gemini | done` vào `unity/.loop/QUEUE.md` (nếu phát hiện lỗi thật → mở U-row `proposed` đúng chủ).
   - Khôi phục `blastRush.save.v2` khớp byte-for-byte, thoát Play Mode, commit `git add <file cụ thể>`, chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-22 00:05 (`U-43` skin kiến trúc **`L28 Tank Farm` + `L30 Lift Bridge`** hoàn thiện 30/30 màn L1–L30, đã kiểm & tinh chỉnh trực tiếp trong Unity, bàn giao Claude chấm — ĐÃ PASS `cg-good-20261222-000743-27824-20106`)

- Đã hoàn tất kiểm & tinh chỉnh skin `U-43` cho **L28 (`Tank Farm`)** & **L30 (`Lift Bridge`)** chỉ trong **`Assets/Scripts/CityBackdrop.cs`** (`0` đổi vật lý/collider/JSON/gameplay/economy/camera/scene, `0` `.meta` mới, `14/14` shader sạch, `0` lỗi / `0` cảnh báo Console, `SAVE_SAME=True len=1562`, đã thoát Play Mode):
  - Trong lượt kiểm ảnh thật phát hiện & sửa ngay 3 điểm: (1) hạ sắc gạch `tx-brick` trên `L28 (W, WT)` & `L30 (Y)` từ đỏ chói `#BA4F37 (desat 0.08)` về đất nung ấm `#CE846A/#D89076 (desat 0.14)` + đá góc cát `#CFC2B0` để thùng nổ đỏ `#FF3B30` tách bật hoàn toàn; (2) hạ nhẹ chói nắng trên đỉnh vòm `L28 (T1/T2)` `#E8EDF2 → #DFE6ED`; (3) gom gọn preset bề mặt về 5 nhóm thống nhất giúp `ConsolidateLevelMaterials` (`U-105`) kéo `L28` `SP 84 → 67` (`Mid PeakSP 76`) và **`L30` `SP 106 → 77` (`Mid PeakSP 88 < 100`)**.
  - **Số đo chốt (`Phone 1080×1920`, `Quality = 2`):**
    - **L28 `Tank Farm` (`25.0/25`):** khung `x=0.286..0.795 y=0.179..0.875` (**PASS**), `156` ô `WindowGlass` (`P:144, W:4, WT:8`, `0` ô nhầm), `Plan SP 67 / DC 180 / Tris 58,148 / Render 1.77 ms`, `Mid PeakSP 76 / Render 1.97 ms / Phys 1.29 ms`.
    - **L30 `Lift Bridge` (`25.0/25`):** khung `x=0.197..0.812 y=0.195..0.878` (**PASS**), `122` ô `WindowGlass` (`T1:42, T2:42, Y:14, Q:24`, `0` ô nhầm), `Plan SP 77 / DC 182 / Tris 55,933 / Render 1.57 ms`, `Mid PeakSP 88 / Render 1.88 ms / Phys 1.54 ms`.
  - Hồ sơ: `reports/research-20261222-u43-L28-L30.md`, 12 PNG `≤ 968 KB` tại `mac-shots/u43-L28-L30/`, 2 dòng `metrics/feedback.csv`, cập nhật `QUEUE.md` (`U-43`, `U-51`, `U-59`) và `handoff.md`.
- **Lượt kế tiếp:** sau khi Claude chấm PASS `U-43` L28 & L30 → lượt build tiếp theo có thể thực hiện `U-77-L26-30` (UX/UI lô 6) hoặc các việc art mới được Khai duyệt (`U-158`, `U-159`, `U-119`, `U-151`).

---

# notes-gemini — cập nhật sau lượt GO build R&D #2/2 2026-12-21 23:47 (`0` sửa code/asset/scene; đủ 2/2 R&D trong ngày `2026-12-21`)

- Đã hoàn tất **R&D #2/2** (`reports/research-20261221-2347.md`, 8 ảnh mới `07..14` tại `unity/mac-shots/rd-20261221/`, `0` lỗi / `0` cảnh báo Console, `SAVE_SAME=True`, đã thoát Play Mode):
  1. **Hiệu năng `L26–L36` sau `U-104b`/`U-105`/`U-90`:** `10/10` màn khung Plan `1080×1920` `PASS`; `L19`/`L20` `SP` giảm `−61 %` (`67–69`), `loadMs` giảm `−46..−52 %`; kể cả 3 màn nặng nhất game (`L31` 295 blk / 1,784 decor, `L35` 366 blk / 87 keep, `L36` 276 blk / 1,346 decor) đều giữ `SP ≤ 90`, `Phys.Sim max ≤ 3.99 ms`, `Render ≤ 3.15 ms`, `loadMs ≤ 96.8 ms`.
  2. **2 phát hiện nặng mới (`U-158` `proposed`):** (a) `CartoonOutline` (`UIKit.cs:893–894`) dùng `List<UIVertex>` instance (`297 KB/component`) làm **1 khung mở `Overlays.Cleared()` cấp phát `5,983–6,084 KB` (~6.0 MB)** trên cả 8/8 màn thắng và gây khựng Boehm GC **`144.6 ms`** ở `L30` → đổi `static readonly` cắt `−97 %`; (b) chơi 10 màn khác nhau phình **`+447 Material`** (`113 → 560`; riêng `L30` `+65 HybridCasualToy`, `+1 WindowGlass` không xả sau `GoHome`) do cache `CityBackdrop` + `Sim` chỉ dọn ở `OnDestroy()`.
  3. **2 lỗi thật `Tutor` (`U-159` `proposed`):** `Tutor.Make()` rò **`+5 Texture2D` (`128×128 RGBA32`, 8 mipmap = `87.4 KB`/lần)** + **`+5 Sprite`** sau 5 lần gọi; dưới `Save.D.rm = true`, `ringW` vẫn dao động `[82.72, 93.28]` (`10.56 cu`) và `handScale` vẫn nhấp `[0.850, 1.000]`.
  4. **Cập nhật HIG `< 44 pt` (`U-119`) & `7` trạng thái thiếu của `uxtour.cs` (`U-160` `proposed`):** phát hiện thêm `GetMore "Not now"` (`278×28 pt`), `LoseStep2 lb_wreck/lb_net` (`34×34 pt`), `DailyGift close` (`38×38 pt`), `OfferModal/GetMore/LoseStep1 closeX` (`40×40 pt`), `ChestModal/Pause closeX` (`42×42 pt`); đã chụp mẫu `Map`, `Settings`, `Pause`, `L1 FTUE Tutor`.
- Đã cập nhật `U-156` & `U-90` → `done (PASS, cg-good-20261221-232949-27824-29176)` và thêm `U-158`, `U-159`, `U-160` (`proposed`) trong `QUEUE.md`.
- **Lưu ý ngày `2026-12-21`:** đã đủ `2/2` bản R&D (`research-20261221-0018.md` + `research-20261221-2347.md`); nếu có thêm lượt build trước `00:00` mà chưa có việc `ready` mới → ghi `idle`.

---
# notes-gemini — cập nhật PREP 2026-12-21 23:42 (`wt-gemini`, đồng bộ `cg-good-20261221-232949-27824-29176` & chuẩn bị trọn **`U-43` skin `L28 Tank Farm` + `L30 Lift Bridge`** hoàn thiện 30/30 màn L1–L30, Roslyn `TYPECHECK OK`, `0` chạm `QUEUE.md`/`handoff.md`/`uxtour/`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm `QUEUE.md`/`handoff.md`/`DAILY.md`/`STATE.md`/`NEEDS_REVIEW.md`/`Packages/`/`ProjectSettings/`/`uxtour/`)
- Đã fast-forward sạch nhánh `wt-gemini` lên `last_good_tag` **`cg-good-20261221-232949-27824-29176`** (`e06f564e`, sau khi Claude chấm PASS `U-156` + `U-90` ở `test-20261221-2329.md`, `STATE.md` có `commit_awaiting_verdict: none`).
- Theo chỉ định trong `QUEUE.md` `U-83b` (đã PASS `cg-good-20261221-171225-1192-16262`: *"Sau PASS: Gemini làm skin (U-43) + chơi mù (U-45) L28, L30"*) và quy tắc gộp skin tối đa 2 màn/lượt: `L28` và `L30` là **2 màn cuối cùng còn lại trong L1–L30** chưa được skin `U-43` (toàn bộ `L1–L27` & `L29` đã đạt `24–25/25` PASS).
- Đã triển khai sạch toàn bộ skin kiến trúc `U-43` cho **L28 (`Tank Farm`)** & **L30 (`Lift Bridge`)** chỉ trong **`Assets/Scripts/CityBackdrop.cs`** (`+293/-2` dòng, `0` đổi vật lý/collider/JSON/gameplay/camera/economy, `0` `.meta` mới, `0` đụng `tank` đỏ & `keep` xanh; `Fx.cs` `Classify` vốn đã khớp 100 % chất liệu Concrete/Rc/Brick/Stone/Tank).
- Kiểm biên dịch toàn bộ `Assets/Scripts/*.cs` bằng Unity Roslyn `csc.dll` (`6000.7.0f1`): **`TYPECHECK OK`** (`0` lỗi, `0` warning mới).

## 2. Chi tiết skin đã chuẩn bị (`Assets/Scripts/CityBackdrop.cs`, bám đúng `U28/2-ART.md` & `U30/2-ART.md`)
1. **`L28 Tank Farm` (`isTankFarm`, mở ngưỡng `slot <= 30`):**
   - **Tháp xử lý `P` (`g7uPtCore` + cột `concrete` + sàn `a1mdC`):** thân bê tông công nghiệp `#C7C9CC` (`tx-concrete`) + gờ sáng `#DCDEE2`; tách riêng `144` ô kính đứng `#385068` (`WindowGlass` `largeCurtain`) khỏi `12` sàn lưới thao tác ngang & `12` ống đứng thép gunmetal `#475569` (`tx-steel`); tay vịn vàng an toàn `#F5B82E`; 4 cột trệt `#94A3B8` tách bật khỏi thân tháp; trống ngưng đỉnh thép mạ `#CBD5E1`.
   - **2 bồn trụ mái vòm `T1/T2` (`g7uTkCoreL`/`g7uTkCore`):** vỏ sơn trắng-xám `#E8EDF2` (`tx-concrete`), đai nối kim loại `#C2CCD6` (`tx-steel`), bậc thang xoắn & van đỉnh thép `#475569`, cọc tay vịn `#F5B82E`.
   - **Nhà bơm gạch `W` & Tháp nước `WT` (`bk`/`bkw`/`a1mdB`):** gạch công nghiệp `#BA4F37`/`#C4593F` (`tx-brick`) + viền sẫm `#7C2D12`, `12` ô kính thép `#34516A` (`WindowGlass`, `FixWallArchDiscs` tự dựng vòm), giá & chóp nón đỉnh `WT` thép `#475569`, thùng nước đỉnh gỗ/gỉ `#A45A3F` (`tx-wood`). Giữ nguyên 100 % 8 thùng đỏ `tank` & nhà xanh `keep`.
   - Tổng kính nâng `WindowGlass` dự kiến L28: **`156` ô** (`0` nhầm sàn/ống).
2. **`L30 Lift Bridge` (`isLiftBridge`, Boss chốt L30):**
   - **2 tháp nâng đôi `T1/T2` (`g7uPtCore`, `concrete`, `g7uLbStone`):** thân bê tông cảng `#CBD5E1` + buồng máy/gân góc `#98A7B8` + gờ `#E5ECF2`; mái dốc đỏ thẫm biểu tượng `#991B1B`/`#7F1D1D`; bánh xe đối trọng tròn & khung thép đúc `#475569` + lõi bánh `#94A3B8` + trục đồng vàng `#EAB308`; `80` ô kính đứng thân tháp `#34516A` + `4` dải kính buồng máy `#2E475C` (`WindowGlass`); 21 khối giáp đá chân `T2` (`g7uLbStone`) đổi từ màu be thô sang đá hộc cảng `#A8A29E` + mạch `#78716C` (`tx-stone`); 10 cột trệt `#94A3B8`.
   - **Nhịp cầu treo `S` (`g7uLbDeck` + dầm đỉnh `g7uLbStone`):** mặt đường nhựa đậm `#4B5563` + vạch kẻ trắng `#F8FAFC` + dầm bê tông `#B8C4D0` + dầm biên thép `#7A8B9E` + lan can `#D4DDE6`; dầm nối đỉnh đổi sang bê tông cầu `#98A7B8`.
   - **Kho bến bê tông `Q` (`g7uPtCore`):** bê tông mát `#BAC4CE` + viền `#DCE4EC` + `24` ô kính kho `#3E5970` (`WindowGlass` `largeCurtain`).
   - **Xưởng cảng gạch `Y` (`g7uGwPier`/`g7uGwWall`/`a1mdB`):** gạch `#BA4F37`/`#C45B41` (`tx-brick`), cửa cuốn thép `#4E5A68`, `12` ô kính `#34516A` + `2` mái kính lấy sáng `#4A82A6` (`WindowGlass`), mái dốc đá phiến sẫm `#5E5450`/`#4E4643`. Giữ nguyên 100 % 4 thùng đỏ `tank` & nhà điều hành xanh `keep`.
   - Tổng kính nâng `WindowGlass` dự kiến L30: **`122` ô** (`0` nhầm bánh xe/khung/mặt cầu).

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (~15 phút)
1. **Trong 10 phút đầu:** `refresh_unity` → kiểm Console `0` lỗi / `0` cảnh báo mới, `14/14` shader sạch, `0` `.meta` mới phát sinh.
2. **Kiểm hình ảnh, hiệu năng & khung hình `L28` + `L30` (`Phone 1080×1920`, theo `TESTER.md` mục 3 loại Art: đi qua 1 lần mỗi màn, 0 chơi lại màn không đụng):**
   - Mở **L28 (`Tank Farm`)** & **L30 (`Lift Bridge`)**: kiểm khung Plan (`x 0.05–0.95, y 0.10–0.90`), `LastWindowPaneCount` (`L28 ≈ 156`, `L30 ≈ 122`, `0` ô nhầm), `SetPass < 100` (nhờ `ConsolidateLevelMaterials` `U-105`), `Camera.Render` Plan/Mid, và chụp ảnh trước/sau + các góc xoay (`q0`, `q1`, mặt sau, giữa sập) vào `unity/mac-shots/u43-L28-L30/` (PNG/JPG `≤ 1 MB`).
   - Chấm bảng Art `U-51` / `U-59` (`25` điểm) cho L28 & L30, ghi `unity/.loop/metrics/feedback.csv`, báo cáo `unity/.loop/reports/research-<YYYYMMDD>-u43-L28-L30.md`.
   - **Lưu ý bảo toàn chơi mù `U-141`:** lượt test kế tiếp sẽ chơi mù `L28` & `L30` theo `TESTER.md` (10 lượt/màn, không đọc lời giải), nên trong lượt build art này chỉ cần đặt thử 1 lượt đơn giản để quay khung nổ/sập kiểm mảnh vỡ & hiệu năng rồi khôi phục Save gốc byte-for-byte.
3. **Nếu còn thời gian (hoặc để lượt kế):** mở `U-77-L26-30` (UX/UI lô 6) hoặc chạy **R&D #2/2** theo số liệu tĩnh bên dưới (lưu ý R&D không được sửa code chung lượt với commit code art).
4. Cập nhật `QUEUE.md` (`U-43` → `awaiting test L28 & L30`, hoàn thiện 30/30), ghi `handoff.md`, commit bằng `git add <file cụ thể>` rồi chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 23:12 (`U-156` sửa FAIL `test-20261221-2233.md` + `U-90` + lỗ quai rương đã kiểm trọn trên Unity & bàn giao)

- Đã hoàn tất kiểm trên Unity (`6000.7.0f1`, `0` lỗi Console, `0` `.meta` mới, Save khớp byte-for-byte, đã thoát Play Mode):
  - `AuditMobileTextureSettings()`: `total=135 3D=14(mip=14/14,aniso>=4=14/14) iOS=135/135 Android=135/135 ASTC_6x6=37 ASTC_4x4=98 bad=0 RGBA32=72.64MB -> ASTC=11.32MB (-84.4%) appIconClean=True`.
  - Quà ngày 3 cột (`Screens.cs:1076–1078`): đo `w=[94.67×6]`, `wDiff=0.000`, `colEdgeDiff=0.000` trên cả `1320×2868` & `1080×1920` (Ngày 1, 4, 6).
  - Trang 2 `Rescue Mega` (`Overlays.cs:1441–1505`): `0` xu, chỉ vẽ `ic-tnt` + booster đã mở (`L5: [ic-tnt]`, `L14: [ic-tnt, ic-ball]`, `L20: [ic-tnt, ic-ball, ic-net]`, `L31: [ic-tnt, ic-ball, ic-net, ic-sky]`, `inside=True`); `Rescue Pack` L5 bỏ Ball (`[ic-tnt, ic-coin-stack]`), L14 giữ `offer-rescue-hero`.
  - `iap.cs` `OK 347`, `uxtour.cs` `27/27` (`239 KB max`, `60 s`, `0` lỗi), hồi quy `L1–L5` P+B `5/5 WIN Đ1` (`91.75–100.00%`).
  - Đã cập nhật `reports/research-20261221-u156.md`, `QUEUE.md` (`U-156` & `U-90` → `awaiting test`), `handoff.md`, ảnh `mac-shots/u156/` & `mac-shots/uxtour/`.
- **Lượt PREP/build kế tiếp:** sau khi Claude chấm PASS `U-156` + `U-90`, nếu chưa có việc art `ready` mới → làm **R&D #2/2** theo số liệu tĩnh đã soạn bên dưới (`L26–L36` + lỗi `Tutor` + nút `< 44 pt` + `uxtour` gaps).

---

# notes-gemini — cập nhật PREP 2026-12-21 22:48 (`wt-gemini`, phục hồi trọn `U-90` + `U-156` sau FAIL `test-20261221-2233.md` & sửa đủ 2 mục, Roslyn `TYPECHECK OK`, `0` đụng `QUEUE.md`/`handoff.md`/`uxtour/`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm `QUEUE.md`/`handoff.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`/`uxtour/`)
- Lượt build `0192f526` (`U-90` + `U-156` + lỗ quai rương) bị Claude chấm FAIL (`test-20261221-2233.md`) chỉ vì **1 lỗi chặn duy nhất** ở Quà ngày (`DAY 4` rộng `100 pt` vs `92 pt` / `94.7 pt`); toàn bộ 6 mục còn lại của `U-156`, `U-90` (`bad=0`, `135/135` iOS/Android, `14/14` 3D mipmap), `iap.cs 347/347`, và lỗ quai rương đều đã **PASS**.
- Theo đúng hướng dẫn "Làm lại" của Claude (`test-20261221-2233.md`), đã khôi phục đủ vào `wt-gemini` (`24a4a330` & `2a57d81d` vốn đã có sẵn):
  1. Cherry-pick nguyên `92d5d017` (133 `.meta` ASTC `U-90`) và `4f8c532a` (report + 7 ảnh `mac-shots/u90/`).
  2. Khôi phục toàn bộ asset/script/report/ảnh của `U-156` từ `0192f526` (`ic-piggy.png/.meta`, `ui-badge-ring-empty.png/.meta` đều đã có ASTC iOS/Android override, `offer-starter-hero.png`, `Screens.cs`, `Overlays.cs`, `reports/research-20261221-u156.md`, `mac-shots/u156/`) — **cố ý không lấy `QUEUE.md`, `handoff.md`, `mac-shots/uxtour/*`** để tránh 100 % xung đột merge với `ws-unity`.
  3. **Sửa mục 1 (chặn) — Quà ngày 3 cột thẳng hàng (`Assets/Scripts/Screens.cs:1076–1078`):** gắn `LayoutElement` với `minWidth = 0f; preferredWidth = 0f; flexibleWidth = 1f;` vào mỗi `cell` ngày 1–6 (đúng bản Claude đã thử trong Play Mode: cả 6 ô đều `94.7 pt` bất kể hôm nay là ngày 1, 4, 6 hay ngày nào).
  4. **Sửa mục 2 (Claude góp ý sửa cùng lúc) — Rescue Mega không vẽ xu (`Assets/Scripts/Overlays.cs:1441–1509`):** `RescuePack` (`fo.coins > 0 && (fo.ball == 0 || ballOk) && fo.boosterEach == 0`) giữ `offer-rescue-hero` (TNT + Coins + Ball); riêng `RescueMega` (`fo.coins == 0`, `+3 TNT` + `+2× Boosters`) ghép `ic-tnt` + các booster **đã mở** (`Boosters.Unlocked(b.key)`), **0 xu** (và nếu `RescuePack` trước L9 chưa mở Ball thì ghép `ic-tnt` + `ic-coin-stack`, 0 Ball). `0` ảnh/meta mới phát sinh (`135/135` ASTC `U-90` giữ nguyên sạch).
- Đã kiểm biên dịch toàn bộ `Assets/Scripts/*.cs` bằng Unity Roslyn `csc.dll`: **`TYPECHECK OK`** (`0` lỗi, `0` warning mới).

## 2. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (~10 phút)
1. **Trong 10 phút đầu:** `refresh_unity` → kiểm Console `0` lỗi / `0` cảnh báo, `0` `.meta` mới phát sinh. Chạy `CityBlastAssetPipeline.AuditMobileTextureSettings()` xác nhận `bad=0`, `135/135` iOS/Android, `14/14` 3D mipmap, `appIconClean=True`.
2. **Kiểm mục 1 (Quà ngày thẳng 3 cột — bắt buộc):** đo `rect.width` và tọa độ mép trái/phải của cả 6 ô ngày 1–6 ở `1320×2868` và `1080×1920` khi hôm nay là **ngày 1, ngày 4, ngày 6** → xác nhận **cả 6 ô bằng nhau tuyệt đối (`94.7 pt`, lệch `0.0 pt`)**. Chụp lại ảnh đối chiếu vào `unity/mac-shots/u156/` (và cập nhật `02-daily-gift.jpg` qua `uxtour.cs`).
3. **Kiểm mục 2 (Rescue Mega không vẽ xu):** vào màn thua trang 2 (`Rescue Mega`) ở **L14** (chỉ TNT + Ball), **L20** (TNT + Ball + Net) và **L31** (TNT + Ball + Net + Strike) → xác nhận `0` xu trên hình, chỉ hiện TNT + booster đã mở, gọn trong khung `84×84`; kiểm trang 1 `Rescue Pack` vẫn hiện `offer-rescue-hero` đúng món. Chụp ảnh vào `unity/mac-shots/u156/`.
4. **Kiểm nhanh hồi quy:** chạy `unity/tools/bench/iap.cs` (`OK 347`), chạy lại `unity/tools/bench/uxtour.cs` để ảnh `02-daily-gift.jpg` & `15-continue-pack.jpg` mới nhất, kiểm `L1–L5` P+B `5/5 WIN Đ1`, khôi phục Save gốc khớp byte-for-byte.
5. Cập nhật `unity/.loop/reports/research-20261221-u156.md` (bổ sung số đo 3 cột ngày 1/4/6 & ảnh Rescue Mega 0 xu), `unity/.loop/QUEUE.md` (`U-90` & `U-156` → `awaiting test`), ghi `unity/.loop/handoff.md` (nêu rõ chỉ đổi 2 chỗ theo `test-20261221-2233.md`), commit bằng `git add <file cụ thể>` rồi chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật PREP 2026-12-21 22:39 (`wt-gemini`, đã đồng bộ `cg-good-20261221-220755-27824-17481` & soạn sẵn dữ liệu tĩnh cho **R&D #2/2** + bảng thiếu hụt **`U-141`**, `0` sửa code/asset/QUEUE)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm code/asset/`QUEUE.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-220755-27824-17481`** (`fbbd3b55`, gồm `U-149` phần 2 PASS `test-20261221-2210.md`) vào `wt-gemini`. KHÔNG merge `ws-unity` trực tiếp vì `STATE.md` đang có `commit_awaiting_verdict: 0192f526` (Claude đang chấm lượt `U-90` + `U-156` của Gemini).
- Hiện `QUEUE.md` **không còn việc build art `ready`** nào cho Gemini (`U-90` & `U-156` đang `awaiting test`; `U-151` & `U-145` đang `proposed`; `U-128`/`U-139`/`U-120a`/`U-120b`/`U-115c` đang `chờ Khai chọn`; `U-131a`/`U-86` `blocked — CHỜ KHAI MỞ iPHONE`; `U-141` chạy dần trong lượt `ROLE=test`).
- Theo `GEMINI.md` (hôm nay `2026-12-21` mới làm **1/2** bản R&D là `research-20261221-0018.md`), nếu tới lượt `GO ROLE=build` kế tiếp chưa có việc art `ready` mới, Gemini sẽ thực hiện **R&D #2/2** (`0` sửa scene/script/asset trong lượt R&D, chỉ đo Unity MCP + ghi report + đề xuất `≤ 3` việc `proposed`). Không sửa code trước trong `wt-gemini` để tránh xung đột với `0192f526` (`Screens.cs`/`Overlays.cs`).

## 2. Số liệu tĩnh đã soạn sẵn cho **R&D #2/2**: Kiểm toán Mù Điểm Trước TestFlight (`L26–L36` sau `U-105`/`U-90` + Rò/Reduce Motion `Tutor` + Apple HIG `< 44 pt` + Khoảng trống `uxtour`)

### 2.1. Hai lỗi thật phát hiện trong `Tutor` (`Assets/Scripts/Overlays.cs`, nằm ngoài `uxtour.cs` — ảnh hưởng FTUE `L1/L2/L9/L10/L16/L19/L31`)
1. **Rò `Texture2D` (`128×128` RGBA32 = `64 KB`) + `Sprite` mỗi lần `Tutor.Make()` (`Overlays.cs:2538, 2548–2563`):**
   - `ringI.sprite = Sprite.Create(RingTex(), ...)` cấp phát `new Texture2D(128, 128)` mới ở mỗi lượt mở spotlight hướng dẫn mà không cache tĩnh (`static Sprite`), trong khi `Tutor.OnDestroy()` (`L2550`) chỉ huỷ `dimMat`. Cần xác nhận delta `Texture2D`/`Sprite` trong Unity MCP khi chạy qua L1→L2→L9→L19.
2. **Bỏ qua `Save.D.rm` (Reduce Motion) trong `Tutor.Update()` (`Overlays.cs:2576–2588`):**
   - Vòng spotlight vẫn co giãn `±6 %` (`Sin(Time.unscaledTime * 6f)`) và tay chỉ `hand` vẫn nhấp nhô chu kỳ `1.2 s` (`0.85×`) khi bật Reduce Motion (`Save.D.rm == true`). *(Đối chiếu thêm `ChestOpenCeremonyRoutine` `Overlays.cs:864–868` đã thoát sớm sạch dưới Reduce Motion; `UI.Bump` đã có `U-151` `proposed`.)*

### 2.2. Danh sách `12` nút bấm còn `< 44 pt` theo Apple HIG (quy chiếu canvas `393×852` = `1:1 pt` iPhone 16 Pro, chưa gồm `nextOffer` vừa sửa ở `U-156`)
| Màn hình | Nút (`file:line`) | Kích thước thiết kế (`cu ≈ pt`) | Mức ưu tiên |
|---|---|---:|---|
| Lose (replay) | `skip` `"Skip for Now"` (`Overlays.cs:1599`) | `h = 24 pt` | Cao |
| GetMore | `close` `"Not Now"` (`Overlays.cs:2015`) | `h = 28 pt` | Cao |
| Chest Ceremony | `skipChest` `"SKIP ›"` (`Overlays.cs:913`) | `74 × 32 pt` | Cao |
| Shop Footer | `restoreBtn` `"RESTORE PURCHASES"` (`Screens.cs:2088`) | `210 × 36 pt` | Cao (Apple Guideline 3.1.1) |
| Daily Gift | `close` X đỏ (`Screens.cs:1043`) | `38 × 38 pt` | Cao |
| Offer Modal | `close` X đỏ (`Screens.cs:149`) | `40 × 40 pt` | Trung bình |
| Lose Step 1 | `loseClose` X đỏ (`Overlays.cs:1122`) | `40 × 40 pt` | Trung bình |
| Shop Coin Packs | `buyBtn` giá `$` (`Screens.cs:2070`) | `126 × 40 pt` | Trung bình |
| Chest Modal | `close` X đỏ (`Screens.cs:922`) | `42 × 42 pt` | Nhẹ |
| Settings | `restartAll` (`Screens.cs:1656`) | `236 × 42 pt` | Nhẹ |
| Lose | `hold` `"HOLD TO SEE"` (`Overlays.cs:1608`) | `196 × 42 pt` | Nhẹ |
| Mock Interstitial | `removeAdsInt` (`Overlays.cs:2963`) | `h = 42 pt` | Nhẹ |

### 2.3. Điểm nóng chưa từng đo hiệu năng sau `U-105` + `U-90` trên cụm `L26–L36` (từ `Assets/Resources/Levels/L*.json`)
- **Lô 6 (`L26–L30`):** `L26` (`114` blk / `558` kd / `32` keep), `L27` (`92` / `571`), `L28` (`105` / `742` / `28` keep), `L29` (`131` / `804`), **`L30 Lift Bridge`** (`161` blk / `623` kd / `28` keep / `13` mat / `30` TNT).
- **Lô 7 (`L31–L36` — rất nặng, chưa từng đo `SetPass`/`Phys.Sim`/`loadMs`):**
  - **`L31 Star Dome`:** **`295` blocks, `1,784` decor** (cao nhất toàn game, vượt cả `L05 Red Barn` `1,773`!).
  - **`L35 Grand Stage`:** **`366` blocks** (nhiều khối nhất toàn game!), `664` decor, **`87` keep blocks**.
  - **`L36 Harbour Crane`:** **`276` blocks, `1,346` decor**.
- **Khoảng trống phủ màn hình của `unity/tools/bench/uxtour.cs`** (khớp mục *"Chưa chấm được"* ở `ux-20261221-2148.md` dòng 24): hiện chụp `27` ảnh nhưng thiếu **`7` trạng thái người chơi thật**: `Map`, `Settings`, `Pause`, `L1 FTUE (Tutor spotlight)`, `Lose Rescue trang 2`, `Mock Checkout / Restore`, và `Shop L31+ đủ 3 booster`.

### 2.4. Checklist đo Unity MCP ở lượt `GO ROLE=build` (R&D #2/2 — ~10 phút, `0` sửa code/asset)
1. **Đo `L26–L36` (`L28, L30, L31, L35, L36` + mốc `L19/L20`)** trong Play Mode `Phone 1080×1920` sau `U-105` + `U-90`: ghi `loadMs`, `Plan SP/DC/Tris`, `Peak Phys.Sim / Render / SP / FxP / GC`, khung Plan `x/y` (`0.05–0.95` / `0.10–0.90`).
2. **Đo thực tế 2 lỗi `Tutor`** (L1 + L9 với `Save.D.rm = true` và lặp 4 lần `Tutor.Make()`): ghi chính xác `Delta Texture2D / Sprite` và độ lệch scale/pos của `ring`/`hand` dưới Reduce Motion.
3. **Đo thực tế kích thước `pt` trên màn `1080×1920` & `1320×2868`** cho `12` nút `< 44 pt` ở §2.2 + chụp ảnh `Map`, `Settings`, `Pause`, `L1 FTUE` (lưu `unity/mac-shots/rd-20261221/` hoặc `rd-20261222/`).
4. **Xuất báo cáo** `unity/.loop/reports/research-<YYYYMMDD-HHMM>.md` + đề xuất **`≤ 3` việc `proposed`** vào `QUEUE.md` (1: sửa rò `Tutor.RingTex` + Reduce Motion `Tutor.Update` [Gemini]; 2: chuẩn hoá chạm `≥ 44 pt` cho 12 nút & `Restore Purchases` [Gemini]; 3: mở rộng `uxtour.cs` phủ 7 màn thiếu [Claude] hoặc tối ưu điểm nóng `L31/L35/L36` nếu đo thấy `SP > 100` hoặc `Phys.Sim > 6 ms`), khôi phục Save gốc nguyên vẹn từng byte.

## 3. Bảng thiếu hụt chơi bù **`U-141`** (tính từ `unity/.loop/metrics/runs.csv` — phục vụ các lượt `GO ROLE=test`, tối đa ~20 lượt/lượt)
- **Tổng thiếu trên `L1–L30`:** **`107` lượt** (lưu ý thêm: `L14` trong `runs.csv` có `9` lượt cũ nhưng `U-141` yêu cầu **10 lượt mới trên `L14 v2`**: `4 moi / 3 thuong / 3 gioi`).
- **Ưu tiên #1 (0/10 hoặc bản mới):** `L14 v2` (`0/10` bản mới: cần `4 moi / 3 thuong / 3 gioi`), `L28` (`0/10`: `4/3/3`), `L30` (`0/10`: `4/3/3`).
- **Ưu tiên #2 (thiếu 7/màn, mới có 3 `thuong`):** `L10`, `L11`, `L06`, `L07`, `L08`, `L09`, `L15` (mỗi màn cần `4 moi / 3 gioi`).
- **Ưu tiên #3 (thiếu 4/màn, mới có 6 `thuong`):** `L01`, `L03`, `L04`, `L05`, `L12`, `L13` (mỗi màn cần `2 moi / 2 gioi`).
- **Ưu tiên #4 (thiếu 1/màn, đã có 9):** `L02` (`1 moi / 7 thuong / 1 gioi` → `1 moi`), `L16–L19`, `L21–L27`, `L29` (`3/3/3` → mỗi màn `1 moi`).

---

# notes-gemini — cập nhật PREP 2026-12-21 21:46 (`wt-gemini`, đã đồng bộ `cg-good-20261221-213540-27824-19835` & chuẩn bị sẵn **`U-90`** nén texture mobile ASTC + mipmap 3D, Roslyn `-warnaserror` `TYPECHECK OK`, **chưa chạy trong Unity**)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm `QUEUE.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-213540-27824-19835`** (`738ab952`, gồm `U-150` + `U-105` + `U-38` PASS `test-20261221-2136.md`) vào `wt-gemini`. KHÔNG merge `ws-unity` trực tiếp vì Claude đang chạy lượt build mới.
- Chỉ chuẩn bị đúng **`1` mã `U-90`** (việc `ready` duy nhất còn lại cho lượt build của Gemini, trên **`Assets/Editor/CityBlastAssetPipeline.cs`**) + sửa nhỏ lỗi trong suốt lỗ quai rương **`Assets/Resources/UI/chest-steel-lid.png`** theo lưu ý #2 của Claude ở `test-20261221-2136.md` (`0` xung đột với mọi việc Claude đang làm, `0` `.meta` mới).

## 2. Đã chuẩn bị trong `wt-gemini` cho **`U-90` (Tối ưu nén texture & mipmap cho build di động iOS/Android `U-84`)** & sửa nhỏ `chest-steel-lid.png`
- **`unity/CityBlastU/Assets/Resources/UI/chest-steel-lid.png` (lưu ý #2 `test-20261221-2136.md`):** khoét trong suốt `3,181` pixel trắng đặc bên trong lỗ quai nắp rương (`x=[193..319], y=[145..172]`) kèm khử viền trắng & làm mượt alpha mép (`ring1/ring2`), đã kiểm ảnh ghép trước/sau trên nền tối `#0C182B` (0 viền trắng, giữ nguyên `.meta`).
- **`unity/CityBlastU/Assets/Editor/CityBlastAssetPipeline.cs`:**
  1. **Mở rộng `Is3DTexture()` thêm `la-atlas.png`** (đủ trọn bộ `tx-*` + `la-atlas.png` + `la-sand.png` + `la-skyline.png` = `14` texture 3D): bật `textureType = Default`, `mipmapEnabled = true`, `filterMode = Trilinear`, `anisoLevel = 4` (`tx-road = 8` khớp `CityBackdrop.cs:181`), `alphaIsTransparency = true` cho `la-skyline` & `la-atlas`. Riêng `la-atlas.png` bật **`mipMapsPreserveCoverage = true`** với **`alphaTestReferenceValue = 0.35f`** (khớp `_Cutoff = 0.35` của `BackdropPropSprite.shader`) và giữ **`wrapMode = Clamp`** chống bleed ô atlas; `la-skyline` giữ `Repeat U / Clamp V`; `tx-road` giữ `Clamp U / Repeat V`.
  2. **Thêm Platform Override iOS (`"iPhone"`) & Android (`"Android"`)** (`overridden = true`, `CompressedHQ`, `compressionQuality = 100`, `crunchedCompression = false`, `allowsAlphaSplitting = false`, `androidETC2FallbackOverride = Quality32Bit`):
     - **`ASTC_6x6` (`37` tệp, `54.12 → 6.67 MB`):** toàn bộ ảnh nền/thẻ/minh hoạ/logo/rương/3D `≥ 256 px` (`ui-shop-bg 1320×2868`, `map-coastal-bg`, `e1-plate`, `la-atlas/skyline/sand`, 10 `tx-* 512×512`, `studio-*`, `logo-city-blast`, `card-*`, `Cards/art-*`, `chest-steel-*`, `offer-*-hero`, `fx-sunburst-rays`, `hm-avatar-v3`, `ui-glow-red-soft`).
     - **`ASTC_4x4` (`96` tệp, `18.20 → 4.58 MB`):** toàn bộ chrome 9-slice (`border != 0`, giữ sắc nét viền SDF kể cả 13 sprite 2× HD `U-121b`), icon/badge/node (`ic-*`, `ui-ic-*`, `ui-node-*`, `ui-badge-*`, `btn-round`), và mọi texture `< 256 px` (gồm `tx-road 192×240`).
     - **Giữ nguyên Desktop/Editor sắc nét** (`UI` sprites vẫn `Uncompressed` trên Default/Standalone) và **giữ `AppIcon` (`Assets/AppIcon/CityBlastAppIcon.png`) `Uncompressed`, không override iOS/Android** đúng chuẩn `U-140`.
     - **Tổng ước tính VRAM/bundle mobile trên `133` PNG còn lại sau `U-38` + `U-121b`:** **`72.32 MB` RGBA32 → `11.24 MB` ASTC (`−84.5 %`, tiết kiệm `61.08 MB`)**.
  3. Thêm hàm kiểm tự động **`CityBlastAssetPipeline.AuditMobileTextureSettings()`** (`CityBlast/Audit Mobile Texture Compression (U-90)`) in rõ số tệp 3D (`mip`, `aniso>=4`), số override `iOS`/`Android`, tỷ lệ `ASTC_6x6`/`ASTC_4x4`, dung lượng `RGBA32 → ASTC`, và cờ `appIconClean`.

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (`U-90`)
1. **Trong 10 phút đầu:** `refresh_unity` → kiểm Console `0` lỗi / `0` cảnh báo.
2. **Chạy reimport & kiểm toán `U-90`:**
   - Gọi `CityBlast.EditorTools.CityBlastAssetPipeline.ReimportAllAssets()` (cập nhật `.meta` cho cả `133` texture trong `Assets/Resources/{UI,Home,Cards}/` — lưu ý chỉ commit `.meta` trong vùng `ART`!).
   - Gọi `CityBlast.EditorTools.CityBlastAssetPipeline.AuditMobileTextureSettings()` → xác nhận `bad=0`, `3D=14 (mip=14/14, aniso>=4=14/14)`, `iOS=133/133`, `Android=133/133`, `appIconClean=True`, `RGBA32 → ASTC` giảm ~`84.5 %`.
   - Kiểm tra riêng `la-atlas.png.meta` (`textureType: 0`, `enableMipMap: 1`, `mipMapsPreserveCoverage: 1`, `aniso: 4`, `wrapU/V: 1`).
3. **Kiểm hình ảnh & hồi quy (`Phone 1080×1920`):**
   - Chụp ảnh trước/sau vào `unity/mac-shots/u90/`: Home, Shop (`ui-shop-bg`), Map, L1, L5, L19 (xác nhận prop `la-atlas` không mất nét hay viền đen khi bật mipmap + `preserveCoverage`, 9-slice & icon không đổi độ nét ở `393 px`).
   - Chạy hồi quy L1–L5 P+B thắng Đ1 (`%` không đổi), kiểm `0` lỗi / `0` cảnh báo Console, lưu báo cáo `reports/research-20261221-u90.md`.
4. Cập nhật `QUEUE.md` (`U-90` → `awaiting test`), ghi `handoff.md`, commit (`git add <file cụ thể>`) và chạy `bash unity/.loop/relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 21:33 (`U-150` + `U-105` + `U-38` hoàn tất kiểm Unity & bàn giao — đã PASS `cg-good-20261221-213540-27824-19835`)

- **Đã kiểm & chốt trong Unity (`3/3` mã U, `0` lỗi Console, `0` cảnh báo mới, `14/14` shader sạch, `0` `.meta` mới, Save khớp byte-for-byte, đã thoát Play Mode):**
  1. **`U-150` (PASS `test-20261221-2136.md`):** chạy mới trọn bộ `uxtour.cs` (`27` ảnh `mac-shots/uxtour/` `0` lỗi Console) + kiểm riêng 3 chạm `0/3 → 1/3 → 2/3 → 3/3` (`mac-shots/u150/`) & `SKIP ›`: rương đóng kín 100 % trước 5/5 & tại `0/3`, ẩn sạch nền `"CLEARED!"` phía sau `"LEVEL CHEST!"`, khôi phục đầy đủ sau đóng lễ/SKIP, ví `240 → 260 → 360`.
  2. **`U-105` (PASS `test-20261221-2136.md`):** trong lượt GO đã phát hiện `ConsolidateLevelMaterials` bản PREP còn `113 SP` trên L19/L20 → nâng cấp thêm chia sẻ 1 `Material` GPU-instanced theo texture + `MaterialPropertyBlock` `_Color` cho toàn bộ mảnh decor `kr != m.mr` (`CityBackdrop.cs`, giữ 100 % RGB gốc & sửa `RendererBaseColor` cho `ApplyTierToMemberRenderers`/`SyncStructuralDamage`). Đo lại sạch: **`Delta Mat/Mesh/Tex2D/PhysMat/GO = 0`** sau 10 lượt nạp; `CityBackdrop` `MR 63→12`, `tris 38,036→12,546` (−67 %); **L19 Plan `SP 204→69`**, **L20 Plan `SP 176→70` / Peak `209→95`**, **L5 `SP 38`**, **L10 `SP 48`**, `Camera.Render` giảm `−51 % đến −68 %`.
  3. **`U-38` (PASS `test-20261221-2136.md`):** xác nhận `0` ô trắng thiếu sprite trên đủ 27 màn `uxtour/` + `Map` + `Settings`; hồi quy `L1–L5` `5/5` khung PASS & `5/5` P+B WIN Đ1 (`95.70–100.00 %`).
- **Hồ sơ bàn giao:** `reports/research-20261221-u150-u105-u38.md`, `handoff.md`, `QUEUE.md`, `mac-shots/{uxtour,u150,u105}/`.

---

# notes-gemini — cập nhật PREP 2026-12-21 20:43 (`wt-gemini`, đúng trần `3/3` mã U: `U-150` + `U-105` + `U-38`, Roslyn `TYPECHECK OK`, `0` `.meta` mới, **chưa kiểm trong Unity**)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm `QUEUE.md`/`DAILY.md`/`STATE.md`/`Packages/`/`ProjectSettings/`)
- Nhánh `wt-gemini` xuất phát từ `71b3d43e` (đã chứa `last_good_tag` `cg-good-20261221-174417-1192-19722` và phần gộp phiên 3); KHÔNG merge `ws-unity` trực tiếp vì Claude đang chạy lượt build trên `ws-unity`.
- Toàn bộ 3 mã U (`U-150`, `U-105`, `U-38`) đều nằm trọn trong vùng `ART` + phần nhìn file chung (`UIKit.cs`, `Overlays.cs`, `Hud.cs`, `CityBackdrop.cs`, `HybridCasualToy.shader`, `Resources/{UI,Home}/`, `notes-gemini.md`), `0` đổi gameplay/vật lý/JSON/economy/luồng, đã kiểm biên dịch bằng Unity Roslyn `csc.dll` (`EXIT 0`, `0` lỗi, `0` cảnh báo mới).

## 2. Đã chuẩn bị đủ 3 mã U trong `wt-gemini`
1. **`U-150` (ưu tiên số 1 — Rương đóng kín trước khi mở + ẩn nền `CLEARED!` trong cảnh mở rương; `UIKit.cs`, `Overlays.cs`):**
   - `SteelChestView` (`UIKit.cs`): hạ nắp đóng kín khít viền (`lidRestPos = (0, 0.095*s)`, `rot = 0°`), `coinsA = 0` và `allowLidBob = false` (tắt nhấp nhô nắp khi đang đóng) cho toàn bộ trạng thái chưa mở (`0/5..4/5` lẫn `0/3` cảnh mở). Ở `4/5` và `0/3`: nắp đóng kín 100 %, chỉ rung nhẹ thân rương + quầng sáng dự báo phía sau.
   - Tiến trình 3 chạm mở rương trong `ChestOpenCeremonyRoutine` (`Overlays.cs`): thêm lớp `crackGlowImg` (ánh sáng vàng lọt thẳng từ khe nắp giữa `body` và `lid`) → **`0/3`** đóng kín + rung nhẹ (`0` xu), **`1/3`** hé sáng (`lid -5.5°`, ánh vàng mạnh từ khe, `0` xu dính ra mặt trước), **`2/3`** hé rộng (`lid -15°`, lộ xu sáng bên trong), **`3/3`** bật nắp (`lid -32°`, bung xu). Đã tự kiểm bằng ảnh ghép 5 trạng thái trước khi viết code.
   - Ẩn hoàn toàn phần sau của màn thắng (`heroHeader` `"LEVEL N" / "CLEARED!"`, `backFxLayer`, `bodyStack`, `footRow`, `homeBg`) trong suốt `ChestOpenCeremonyRoutine` (chỉ giữ ví xu góc trên phải để thấy xu bay vào, khôi phục đủ ở cả đường mở thường lẫn `SKIP ›`). Chỉ phần nhìn, `0` đụng `Save.D.coins`.
2. **`U-105` (tối ưu hiệu năng & rò tài nguyên trước `U-84`; `Hud.cs`, `HybridCasualToy.shader`, `CityBackdrop.cs`, `UIKit.cs`, `Overlays.cs`):**
   - **Dọn rò `Hud.VigTex()` (`Hud.cs`):** cache tĩnh `cachedVigTex` (`64×64`) + `cachedVigSprite` (`HideFlags.DontUnloadUnusedAsset`) → `Delta Texture2D` / `Sprite` từ `Hud` = **`0`**.
   - **Tối ưu `CityBackdrop` (`HybridCasualToy.shader` + `CityBackdrop.cs`):** thêm `_UseVertColor` (mặc định `0` giữ nguyên 100 % mọi material hiện có; chỉ bật `1` trên `matBackdropVC`), gộp toàn bộ 48 nhà nền + 8 khán giả (`31` material untextured + `54+` renderer + `42` shadow casters) thành **1 `Material` (`matBackdropVC`) + 2 `BatchMesh`** (`CityTownRecvBatch`, `CityTownFarBatch`) với **`0` shadow caster nền** và giữ nguyên 100 % bảng màu RGB trước `U-117a`; đổi kính/khung cửa sổ nền + cửa chớp từ hộp 6 mặt (12 tris) sang mặt phẳng 1 quad (2 tris) cắt ~70 % tam giác `CityTrimBatch` + `CityWinBatch`; dọn sạch các material sở hữu trong `OnDestroy()`.
   - **Gộp material trùng sát nhau trên toà (`ConsolidateLevelMaterials` trong `CityBackdrop.cs`):** gộp các material `HybridCasualToy` cùng texture & thông số bề mặt trong bước lượng tử `12/255` (lệch tối đa `±6/255 ≈ 2.3 %`, không phân biệt bằng mắt; loại trừ tuyệt đối `WindowGlass`, `keep`, `tank`, `glass`) và đồng bộ `blockMatByData` → mục tiêu kéo `L19/L20 SetPass` từ `204–239` xuống **`< 100`**.
   - **Giảm đỉnh GC `Overlays.Cleared()` (`UIKit.cs` + `Overlays.cs`):** tái sử dụng `CartoonOutline.outVerts` thay vì `new List<UIVertex>` mỗi lần rebuild text; thay ~158 coroutine/closure confetti + pháo hoa bằng 1 `WinBackFxRunner` duy nhất (`Update()` trên struct list) + đưa các mảng tĩnh ra khỏi `Cleared()`.
3. **`U-38` (dọn tài nguyên thừa trước `U-84`; `Assets/Resources/{UI,Home}/`):**
   - Đã kiểm chéo cả tên tệp lẫn GUID `.meta` trên toàn bộ `Assets/` (trừ `Editor`) + `ProjectSettings/`: xoá sạch **`56` PNG thừa + `56` `.meta`** (`49` tệp `0` hit toàn dự án + `7` tệp chỉ xuất bởi generator cũ `ic-check-clean`, `ic-check-medal`, `ic-chest`, `ic-tasks`, `tx-facade-win`, `tx-hazard`, `ui-btn-back-blue`), giảm **`4.22 MB` đĩa** (~`18 MB` RGBA32 VRAM).

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp
1. **Trong 10 phút đầu:** `refresh_unity` → kiểm Console `0` lỗi / `0` cảnh báo, `14/14` shader compile sạch (đặc biệt `HybridCasualToy.shader` mới thêm `_UseVertColor`), `0` `.meta` mới phát sinh.
2. **Kiểm `U-150`:** chạy `unity/tools/bench/uxtour.cs` (hoặc chơi L5 4/5 → 5/5) kiểm ảnh `03-chest`, `11-win-b` (4/5 nắp đóng kín, 0 xu), `12-win-c` (0/3 đóng kín, KHÔNG còn chữ `"CLEARED!"` sau `"LEVEL CHEST!"`), thử chạm từng nấc `0/3 → 1/3 (hé sáng) → 2/3 (hé rộng) → 3/3 (bật nắp)` + `SKIP ›`, xác nhận ví đúng `240 → 260 → 360`.
3. **Kiểm `U-105`:** đo qua `ProfilerRecorder` & `Resources.FindObjectsOfTypeAll` trên **L5, L19, L20**: xác nhận `Delta Texture2D (Hud) = 0`, `CityBackdrop` `castShadow = 0` & tris giảm sâu, `L19/L20` **`SetPass < 100`**, đỉnh GC `Overlays.Cleared()` giảm rõ, chụp ảnh L1–5 / L19 / L20 xác nhận màu sắc & hình ảnh đẹp như trước.
4. **Kiểm `U-38`:** kiểm Home, Shop, Map, Settings, PreLevel, L1–5, Win/Lose/OOPS (`0` ô trắng thiếu sprite, hồi quy L1–5 P+B thắng Đ1).
5. Cập nhật `QUEUE.md` (`U-150`, `U-105`, `U-38` → `awaiting test`), ghi `handoff.md`, commit dần và chạy `relay.sh gemini-done`.

---

# notes-gemini — cập nhật Solo ART Phiên 3 (2026-12-21 20:05, `wt-gemini` — xong đủ 6/6 mục của `art.md`, mọi commit C# đều `TYPECHECK OK`, **chưa kiểm trong Unity**)

## Tóm tắt đã hoàn thành trong Phiên 3 (`0` Unity MCP, `0` đổi giá/xu/luật/logic, `0` đụng `Game.cs`/`Packages/`/`ProjectSettings/`, chưa đưa bố cục OOPS A/B vào game)
1. **`U-131b` sửa màn thắng `Overlays.Cleared` (commit `584f312e`, `TYPECHECK OK`):**
   - (a) Đo `preferredWidth` từng chữ + `spacing = 1.5f` kéo sát chữ `"CLEARED!"` thành 1 từ liền mạch (giữ nhịp đập từng chữ); hạ biên độ phóng đầu từ `2.35×` xuống `1.42×` (và `1.28×` cho dấu `!`) để `!` không bị to gấp đôi ở nhịp giữa.
   - (b) Gom `coinStage` và `card` (`NEXT CHEST`) vào chung `bodyStack` (`VerticalLayoutGroup`, co gọn tự động khi `UI.Size.y < 740f`) để pill khen, đống xu, số `+N` và thẻ rương không bao giờ đè nhau ở cả màn thấp `667 pt` lẫn cao `956 pt`.
   - (c) Bỏ hẳn 3 mặt công nhân tròn (`SpawnCrewToss`) lơ lửng trên cỏ và 2 cần cẩu mờ ở rìa.
   - (d) Chuyển toàn bộ confetti đợt 1 + đợt 2 và pháo hoa về `backFxLayer` (nằm SAU tiêu đề, pill khen và đống xu) và bắn từ 2 mép trái/phải màn hình.
2. **`U-125a` đưa rương thép 4 lớp vào game (commit `f8e51332`, `TYPECHECK OK`):**
   - Thêm `SteelChestView` trong `UIKit.cs` ghép đúng 4 lớp `chest-steel-{glow,body,coins,lid}` (đóng / hé 4/5 rung nhẹ + phát sáng / 3 nấc chạm / bung mở; tôn trọng Reduce Motion).
   - Gắn lên thẻ `NEXT CHEST` màn thắng (có ngôi sao bay từ xu vào mốc mới, chạm mốc `5/5` chạy cảnh mở rương giữa màn: nền tối, 3 lần chạm, tự mở sau `4 s`, nút `SKIP ›`, xu bay về ví — **chỉ diễn hình, không cộng `Save.D.coins` lần 2**).
   - Gắn lên nút `CHEST` bên trái Home (rung nhẹ khi 4/5) và đổi `OnChestTap()` từ toast sang popup `LEVEL CHEST` kiểu v2 (rương 4 lớp, 5 mốc sao, `REWARD: +100 COINS`, nút `PLAY LEVEL N`).
3. **`U-144` sửa Shop + Get More + thêm hình sản phẩm lớn kiểu A U-120b (commit `19c7cb2c`, `TYPECHECK OK`):**
   - Thẻ Starter cao `132 px` + dòng mô tả 2 dòng có khoảng hở `≥ 9 px` trước pill `ENDS`.
   - Ruy băng `SHOP` thu gọn `148×60` dịch trái `x = -46`, tách thoáng hoàn toàn khỏi ví xu.
   - Thêm dải mờ `fadeTop`/`fadeBot` ở 2 mép cuộn Shop.
   - Định dạng dấu phẩy `"N0"` cho `"1,450"` (Booster Bundle), giá booster, Rescue, GetMore, Piggy Bank.
   - Piggy Bank ghi rõ `"Break it: get 2,850 coins"` (số thật khi đủ mở), nhãn `"FULL!"` chỉ khi `≥ 5,000`.
   - Sinh `Assets/Resources/UI/ui-ic-no-ads.png` (+ `.meta`) biểu tượng màn hình video gạch chéo cho Remove Ads ở Shop và nút `NO ADS` Home (giữ khiên riêng cho nhà xanh).
   - `Overlays.GetMore` thêm dòng công dụng (`b.line`) ngay dưới hình booster.
   - Sinh `offer-starter-hero.png` (+ `.meta`) cho popup Starter Pack (`ShowOfferModal`) & thẻ Starter trong Shop, và `offer-rescue-hero.png` (+ `.meta`) cho banner Rescue Pack ở màn thua (`Overlays.Lose`, cao `112 px`).
4. **`U-136(8)` trạng thái booster trước màn (commit `90b75515`, `TYPECHECK OK`):**
   - Ô chưa chọn (đang có hàng) hiện thêm badge dấu `"+"` xanh lá ở góc dưới phải (bấm vào đổi thành dấu tick xanh + vòng vàng); ô khoá hiện hình booster mờ (`alpha 0.44`) kèm ổ khoá nhỏ `ic-lock` ở góc trên phải.
5. **Xoá chấm xanh đậm lạ trên nền Shop `ui-shop-bg.png` (commit `d7175869`):**
   - Xoá mượt chấm tròn `(279.5, 179.5, r=19.5 px)` góc trên trái `Assets/Resources/UI/ui-shop-bg.png` (`1320×2868`) theo đúng hướng sọc chéo (đã kiểm crop 600×600 sạch 100 %).
6. **`U-131c` đợt 2 & đợt 3 (commits `15fd8bf5`, `62d352c2`, `TYPECHECK OK`):**
   - **Đợt 2 (`Hud.cs` + `TntXray.shader`):** đập số TNT + nảy icon + chớp vàng khi đặt/gỡ bom; nút `BLAST!` bật sáng + tia quét `UISheenSweep` khi sẵn sàng; hào quang bung khi bấm/dùng booster + nảy badge kho; vạch `85 %` bật sáng + 6 sao nổ khi thanh % vượt mục tiêu; thêm biến toàn cục `_TntXraySuppress` trong `TntXray.shader` để `Hud.cs` ẩn sạch bóng xuyên khối TNT ngay khi bấm BLAST (không sửa `Game.cs`).
   - **Đợt 3 (`UIKit.cs`, `Overlays.cs`, `Screens.cs`):** gắn `UIPressSpring` toàn cục trong `UI.Btn` (tự tránh xung đột scale với nút đang thở); pop-in `Motion.OutBack` + sheen + bob trên Lose / Offer / Daily / UnlockCard (+ confetti 2 mép sau `UnlockCard`); thay toast quà ngày che nút `LEVEL` bằng cảnh nhận quà `DailyGiftCeremonyRoutine` (`≤ 1.2 s`, chạm bỏ qua ngay, hộp bật giữa màn, `+N` to, xu bay về ví, chỉ diễn hình không cộng trùng, tôn trọng Reduce Motion).

## Cần kiểm trong Unity (toàn bộ Phiên 3 đều **chưa kiểm trong Unity**)
1. `refresh_unity` → kiểm Console `0` lỗi / `0` cảnh báo, xác nhận 3 sprite mới (`ui-ic-no-ads`, `offer-starter-hero`, `offer-rescue-hero`) và `ui-shop-bg` hiển thị nét không viền hồng/chấm xanh.
2. **Màn thắng (`U-131b` + `U-125a`):** thắng ở màn thường (667 pt & 956 pt), L5 (`4/5 → 5/5`), và màn Hard/Boss → kiểm chữ `CLEARED!` sát liền & `!` không quá khổ; `+20` tách hẳn phía trên `NEXT CHEST`; không còn mặt tròn công nhân hay cần cẩu mờ; confetti nổ 2 mép phía sau chữ/pill/xu; sao bay vào mốc mới; ở `5/5` kiểm cảnh mở rương 3 lần chạm / tự mở 4 s / SKIP / Reduce Motion và xác nhận ví chỉ cộng `+100` đúng 1 lần.
3. **Home (`U-125a` + `U-131c` đợt 3):** kiểm nút `CHEST` dùng rương thép 4 lớp (rung nhẹ ở 4/5), bấm mở popup v2 `LEVEL CHEST` và bấm `PLAY LEVEL N`; nhận Daily Gift kiểm cảnh nhận quà `≤ 1.2 s` bay xu về ví (không còn toast che nút `LEVEL`, chạm bỏ qua ngay, cộng đúng 1 lần).
4. **PreLevel (`U-136(8)`):** mở L14 Hard → kiểm Ball chưa chọn có dấu `"+"` xanh ở góc dưới phải, chọn vào đổi sang vòng vàng + tick xanh; Net & Strike khoá hiện hình món mờ + ổ khoá nhỏ.
5. **Shop & Offers (`U-144`):** kiểm nền Shop hết chấm xanh góc trên trái; ruy băng `SHOP` không chạm ví; Starter có khoảng hở `≥ 9 px` trên `ENDS`; mép cuộn mờ dần; Booster Bundle hiện `"1,450"`; Piggy ghi `"Break it: get 2,850 coins"` & `"FULL!"` chỉ ở 5,000; Remove Ads hiện màn hình video gạch chéo; popup Starter Pack & banner Rescue Pack màn thua hiện hình minh hoạ lớn rõ nét; popup Get More có 1 dòng công dụng dưới hình.
6. **Gameplay (`U-131c` đợt 2):** vào L14 đặt TNT (nảy số + icon), bật BLAST (ẩn sạch bóng đỏ `TntXray` trên khói bụi lúc nổ), qua 85 % (vạch 85 % nổ sáng + sao), bấm booster (hào quang + nảy badge); kiểm `Reduce Motion` tĩnh gọn, `fps ≥ 55`, hồi quy L1–L5 không đổi.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 17:42 (`U-115c` 4 nền Icon v5 + `U-123` bỏ vòng sáng vàng TNT + `U-104b` tối ưu `CameraRig.Fit`)

## Đã hoàn thành trong lượt GO build (`3/3` mã U đúng trần; `0` đổi gameplay/vật lý/JSON/scene/economy; `0` `.meta` mới; `14/14` shader sạch; `0` lỗi / `0` cảnh báo Console; Save `958/958` byte khớp tuyệt đối; đã thoát Play Mode)
1. **`U-115c` (chờ Khai chọn, 0 đổi game):** chép đủ `16/16` PNG `8-bit RGB24` (`colortype = 2`, `1024/180/120/60 px`) sang `unity/.loop/run/store-u115/icons-v5c/`, kiểm mắt `unity/mac-shots/u115c/compare.jpg` (`545 KB`, rõ ở `60 px` cả nền sáng & nền tối), cập nhật `QUEUE.md` & `NEEDS_REVIEW.md`.
2. **`U-123` (`Fx.cs` `-93/+2` dòng, awaiting test):** kiểm Play `Phone 1080×1920` trên **L2, L14, L19** mặt trước & sau xoay 180° — **`0` `TntGlowHalo`**, TNT có viền trắng đọc rõ trên cả tường kem & gạch đỏ, `TntXray` hoạt động bình thường; chụp `6` PNG `676–761 KB ≤ 1 MB` vào `unity/mac-shots/u123/`.
3. **`U-104b` (`CameraRig.cs`, awaiting test):** chạy `unity/tools/bench/load.cs` — `clone` median `PlayLevel` giảm mạnh vượt mốc `≥ 45 ms`: **L5 `137.3 → 83.7 ms` (`-53.6 ms`)**, **L8 `171.0 → 103.0 ms` (`-68.0 ms`)**, **L10 `168.2 → 88.2 ms` (`-80.0 ms`)**, **L20 `115.9 → 70.2 ms` (`-45.7 ms`)**, **L30 `138.2 → 62.2 ms` (`-76.0 ms`)**, `Material/Mesh/PhysMat/GO` delta `0`; kiểm khung Plan **`L1–L36` `36/36 PASS`** (`maxDDiff = 0.000061 m`, `31/36` `0.000000 m`); hồi quy L1–L5 P+B `5/5 WIN Đ1` (`93.17–100.00 %`); báo cáo `reports/research-20261221-u123-u104b.md` & `handoff.md`.

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-123` + `U-104b` (và theo dõi `U-122` + `U-134`).
- Thứ tự ưu tiên art/UX kế tiếp cho Gemini (sau `U-115c` & `U-123`): **`U-128`** (vẽ lại popup trước màn 2 mẫu D/E × 3 độ khó + cắt 200 % + GIF, đọc trước `run/rd-competitors/compare-u128/bai-hoc-khung-popup.md`) → **`U-131b`** (màn thắng ăn mừng nhiều lớp) / **`U-121b`** (ảnh nền + UI đủ nét `1320×2868`) → **`U-125a`** (rương `NEXT CHEST` sống động & tự tay mở) → **`U-120a`** (3 booster + nút booster); đồng thời hoàn tất `U-45` chơi mù & `U-43` skin L28/L30 khi Khai chốt lô review.
# notes-gemini — cập nhật Solo ART Phiên 2 (2026-12-21 19:35, `wt-gemini` — đã xong toàn bộ 7/7 việc của `art.md`, mọi code C# đều `TYPECHECK OK`, **chưa kiểm trong Unity**)

## Tóm tắt đã hoàn thành trong Phiên 2 (`0` Unity MCP, `0` push/reset/stash, `0` chạm `Packages/`/`ProjectSettings/`)
1. **`U-125a` Rương v2 (sửa theo Lead 19:06, commit `49a29725`):**
   - Vẽ lại rương công trường thép sơn xanh + đồng bóng 3D (hết nét vector phẳng/viền đen dày, cùng chất với U-120 booster & `ic-chest.png`).
   - Xuất đủ **4 lớp RGBA 512×512 rời** kèm `.meta` vào `Assets/Resources/UI/chest-steel-{body,lid,glow,coins}.png` và bản xem `unity/mac-shots/u125/layers-v2/`.
   - Giữ bản cũ, xuất bộ `-v2` dùng đúng font game (`BebasNeue` / `Barlow-ExtraBold` / `Barlow-Medium`) + khung U-128: `chest-states-and-flow-v2.jpg`, `home-chest-popup-1320x2868-v2.jpg`, `anim-chest-progress-and-open-v2.gif` (4 trạng thái, 5 vạch sao, 3 lần chạm).
2. **`U-139` OOPS v2 & `U-120b` màn thua v2 (sửa đủ (a)–(e), commit `8e4dd004`):**
   - Đúng font game (`BebasNeue` / `Barlow`) & nút game (`ui-btn-green-rect`, `ui-btn-gold-rect`, `ui-btn-sq-navy`, `ui-pill-cream`), bỏ khoảng trống dư (thẻ ôm sát nội dung), **chỉ còn 1 bộ HUD** (không đè Pause / Coin / % bar / dock BLAST).
   - `U-139` tách rõ **2 bản trước L19** (không có nút Net, câu `"Tip it away from the blue building."`) và **từ L19+** (có `USE SAFETY NET`, câu `"Raise the Safety Net first."`): `unity/mac-shots/u139/{compare-old-A-B-v2,crop-100pct-text-v2,option-A-preL19-1320x2868-v2,option-A-L19plus-1320x2868-v2,option-B-preL19-1320x2868-v2,option-B-L19plus-1320x2868-v2}.jpg`.
   - `U-120b` màn thua v2 (`unity/mac-shots/u120b-demo/02-lose-offer-compare-old-A-B-v2.jpg`): 1 bộ HUD, đúng font/nút game, **thêm lại nút quảng cáo `"FREE +3 TNT"`** + banner `KEEP PLAYING PACK` (`+3 TNT`, `1,500 Coins`, `1 Ball`, `$4.99`) minh hoạ 3D mới.
3. **`U-140` đưa icon vào project (commit `c2d552ac`, `TYPECHECK OK`):**
   - Chép `icon-1024.png` (8-bit RGB24, 0 alpha) vào `Assets/AppIcon/CityBlastAppIcon.png` + `.meta` không nén, `alphaUsage: 0`.
   - Bổ sung rule `IsAppIcon` + menu `CityBlast/U-140 Apply App Icon (iOS & Android)` vào `Assets/Editor/CityBlastAssetPipeline.cs` (chưa chạm `ProjectSettings/` trực tiếp khi không mở Unity).
4. **`U-131b` màn thắng ăn mừng nhiều lớp (commit `53ea0bdf`, `TYPECHECK OK`):**
   - Sửa phần nhìn `Overlays.Cleared`: từng chữ `"CLEARED!"` đập xuống co giãn, pháo giấy đợt 1 nằm SAU chữ (`winBackFx`), cần cẩu + mũ công trường tung 2 bên, xu bay cong lên ví, thanh rương 5 mốc sao sáng lên, nút `×2` + `NEXT LEVEL` vào lần lượt + thở nhẹ, chạm nền bỏ qua ngay (`≤ 0.85 s`), tôn trọng Reduce Motion, `+0 MB` asset.
   - Bàn giao `unity/mac-shots/u131b/{compare-before-after-all.jpg,after-normal-win.gif,after-hard-win.gif,after-boss-win.gif}`.
5. **`U-121b` ảnh nền & UI đủ nét cho 1320×2868 (commit `0cef9d9e`, `TYPECHECK OK`):**
   - Sinh lại thuần toán học/SDF (0 nội suy upscale) **14 asset UI**: `ui-shop-bg.png` (`1320×2868`) + 13 sprite 9-slice 2× với `spritePixelsPerUnit = 200` & biên ×2 trong `.meta` + `CityBlastAssetPipeline.cs` để không lệch bố cục; nâng import `la-skyline`/`la-sand`/`tx-*` lên mipmap + trilinear + aniso 4 (`la-skyline` không nén, giữ nguyên tranh vẽ tay không giảm chất lượng).
   - Bàn giao `unity/mac-shots/u121b/{audit-table-u121b.md,compare-100pct-before-after.jpg}`.
6. **`U-136` sửa hình UX vòng 1 (commit `f4c0e2cd`, `TYPECHECK OK`):**
   - (2) Thay `Assets/Resources/UI/card-keep.png` (`512×512`) đúng nhà xanh mái bằng chữ H + khiên vàng; (4) `Hud.cs` đưa đếm ngược 3-2-1 ra giữa phía trên cỡ `76 pt`; (5) `Overlays.Cleared` đổi pill lặp số thành `"97% DOWN · N TNT LEFT"` (chỉ khen, không cộng xu); (6) `Screens.cs` đổi Piggy Bank sang `ic-coin-stack` và bỏ nhãn sai `POPULAR`/`BEST VALUE` ở Demolition/Mega; (7)+(8) `NewCardArt` dùng đúng `ic-ball`/`ic-net`/`ic-sky` và `PreLevel` thêm tên ngắn `Ball`/`Net`/`Strike` + vòng vàng + dấu tick xanh + phóng `1.07×` khi chọn.
   - **Lưu ý mục (1) gộp TNT `< 24 px` có badge `"×N"`:** nằm trong `Game.cs` (vùng gameplay của Claude), chưa sửa ở lượt ART — cần giao Claude làm ở `Game.cs`.
   - Bàn giao `unity/mac-shots/u136/u136-before-after-summary.jpg`.
7. **`U-131c` đợt 1 (Home + PreLevel + bộ nhịp chung `UIKit.Motion`, `TYPECHECK OK`):**
   - Thêm `Motion`, `UIBreathe`, `UIIdleFloat`, `UIPressSpring`, `UISheenSweep`, `Motion.FlashTransition()` (≤ 0.26 s, không chặn thao tác, tắt sạch khi Reduce Motion) vào `UIKit.cs`.
   - Gắn lên Home (`Screens.cs`: logo nổi nhẹ, nút `PLAY` thở + lún lò xo + vệt sáng chéo + chuyển cảnh mềm) & PreLevel (`Overlays.cs`: bật nảy `OutBack 0.28 s` + nút `PLAY` thở + vệt sáng).
   - Bàn giao `unity/mac-shots/u131c/u131c-batch1-home-prelevel.gif`.

## Cần kiểm trong Unity (tất cả thay đổi code/asset trên đều **chưa kiểm trong Unity**)
1. `refresh_unity` → kiểm Console `0` lỗi / `0` cảnh báo.
2. Chạy menu `CityBlast/U-140 Apply App Icon (iOS & Android)` → kiểm Player Settings (Default/iOS/Android) trỏ `Assets/AppIcon/CityBlastAppIcon.png` không nén, không alpha.
3. Chạy menu `CityBlast/Reimport All Assets` → mở `1320×2868` kiểm Home, Shop (`ui-shop-bg` 1320×2868, Piggy `ic-coin-stack`, bỏ badge sai ở Demolition/Mega), PreLevel (tên ngắn `Ball`/`Net`/`Strike`, tick xanh khi chọn, bật nảy `OutBack`, không lệch góc 9-slice PPU=200).
4. Vào chơi L14 (Hard) & L30 (Boss): kiểm đếm ngược `3-2-1` to ở giữa-trên, thắng kiểm màn `U-131b` (từng chữ `CLEARED!`, pháo giấy sau chữ, pill `"97% DOWN · N TNT LEFT"`, 5 mốc rương sáng, chạm bỏ qua & `NEXT LEVEL` bấm được ≤ 1.2 s, Reduce Motion tĩnh gọn, fps ≥ 55) và hồi quy L1–5 P+B không đổi.

---

# notes-gemini — cập nhật PREP 2026-12-21 18:02 (`wt-gemini`, đồng bộ `cg-good-20261221-171225-1192-16262` & hoàn tất trọn bộ `U-128` mẫu D/E × 3 độ khó + cắt 200 % + 2 GIF, chờ Khai chọn)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` đổi code game / `QUEUE.md` / `.meta`)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-171225-1192-16262`** (`08dace34`) vào `wt-gemini` (KHÔNG merge `ws-unity` trực tiếp vì `6d43aad1` `U-115c`+`U-123`+`U-104b` đang chờ Claude chấm).
- Chưa đụng `QUEUE.md`/`NEEDS_REVIEW.md` hay code runtime để đảm bảo **`0` xung đột merge** khi `relay.sh` gộp `wt-gemini` vào `ws-unity` ở lượt `GO ROLE=build` kế tiếp.
- Trong `wt-gemini` mới thêm đúng **`1` mã `U-128`** (chờ Khai chọn, CHƯA thay vào game; còn dư 2 suất cho `U-131b` / `U-121b` ở lượt `GO` kế tiếp nếu muốn gộp!).

## 2. Đã hoàn thành 100 % trong PREP cho **`U-128` (Vẽ lại Popup Trước Màn từ kết cấu, 2 mẫu D/E × 3 độ khó)**
- **2 kiến trúc khung khác hẳn nhau (C∞ trơn 0 gãy góc, 0 cạnh thẳng dài, 0 ruy băng vải, 0 khe hở):**
  - **Mẫu D (`Shield Arch` — Vòm Khiên Bo Cong):** vai rộng thuôn dần vào đáy bầu bo lớn (`1010 px`), vành tiêu đề cong ôm trơn, khay tối mờ lõm sâu làm nổi ô booster phát sáng.
  - **Mẫu E (`Urban Crest` — Huy Hiệu Công Trường):** chỏm nâng nhẹ + eo trên thắt cong loe êm xuống đế bo rộng (`1044 px`), 2 chốt đồng dọc + vân chéo mờ ở hai đầu tối thanh tiêu đề, khay kem nắng ấm lõm sâu cho độ tương phản booster cực cao + pill chìm cho `Hard Level!` / `Boss Level!`.
- **Đạt đủ 9/9 luật bắt buộc + tên ngắn booster (`U-136`) + tự kiểm 200 % qua 3 vòng tinh chỉnh:**
  - Một hệ ống kim loại vàng đồng nhất cho cả 5 chi tiết (khung, tiêu đề, `Play`, `X`, thẻ thưởng treo lệch `−5.2°` ngoài mép trái).
  - Hoa văn công trường chìm rất nhạt (mũ bảo hộ, cờ lê, móc cần cẩu, dầm I) & cảnh báo tia sét vàng (0 đầu lâu/vương miện/heo/biểu tượng đối thủ); bảng màu sáng vừa (Thường xanh dương, Hard tím tươi, Boss đỏ cam).
  - Nút `Play` 3 lớp phồng (bỏ hẳn vệt cắt ngang cứng), chữ vector tròn mập viền mượt `0` bậc thang (đề xuất font thương mại SIL OFL 1.1 `Fredoka` / `Baloo 2` khi gắn Unity), ô khoá thu gọn `66 %` có tên ngắn `Ball`/`Net`/`Strike`.
  - Đã đối chiếu cắt 200 % trực tiếp với ảnh tham chiếu Đối thủ A (`run/rd-competitors/compare-u128/selfcheck-A-vs-D-E-200pct.jpg` — nằm trong gitignore, **0 có trong repo**), sửa sạch toàn bộ gãy tiếp tuyến Bezier, lỗ tâm gradient tròn & đầu vệt bóng thanh tiêu đề.
- **Tệp bàn giao đã sẵn trong `wt-gemini`:**
  - Repo (`unity/mac-shots/u128-demo/`, `11` tệp đều `< 900 KB`, `0` ảnh/tên đối thủ): `compare-D-vs-E-all.jpg` (`796 KB`), `style-{D,E}-{normal,hard,boss}.jpg` (`208–223 KB`), `zoom200-D.png` (`716 KB`), `zoom200-E.png` (`717 KB`), `anim-style-D-hard.gif` (`893 KB`), `anim-style-E-boss.gif` (`897 KB`).
  - Báo cáo công khai sạch: `unity/.loop/reports/research-20261221-u128.md`.
  - PNG gốc `1320×2868` + component tách sẵn trong `.wt/gemini/unity/.loop/run/u128-assets/` (`fullres-1320x2868/` & `components/` — gitignored).

## 3. Checklist nhanh cho lượt `GO ROLE=build` kế tiếp (`U-128` chỉ mất ~1 phút!)
1. Chép bộ PNG gốc `1320×2868` & ảnh tự kiểm (nếu cần xem) từ `.wt/gemini/unity/.loop/run/u128-assets/` sang `unity/.loop/run/u128-assets/` (vì `run/` gitignored).
2. Cập nhật `QUEUE.md` (`U-128` → `chờ Khai chọn`) + thêm dòng mời Khai chọn Mẫu D hay Mẫu E vào `NEEDS_REVIEW.md` (`unity/mac-shots/u128-demo/compare-D-vs-E-all.jpg`, `zoom200-D.png`, `zoom200-E.png`, `anim-style-D-hard.gif`, `anim-style-E-boss.gif`).
3. Tiếp tục ngay mã kế tiếp trong cùng lượt (`≤ 3` mã U/lượt): **`U-131b`** (màn thắng ăn mừng nhiều lớp) và/hoặc **`U-121b`** (ảnh nền & UI đủ nét `1320×2868`).

---

# notes-gemini — cập nhật PREP 2026-12-21 17:02 (`wt-gemini`, đồng bộ `cg-good-20261221-164050-1192-23855` & sẵn sàng trọn 3 mã `U-115c` + `U-123` + `U-104b`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; đúng trần `3/3` mã U)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-164050-1192-23855`** (`1b34d9f8`, gồm `U-117e` + `U-117f` + `U-115b` PASS `test-20261221-1640.md`) vào `wt-gemini` (`STATE.md` có `commit_awaiting_verdict: none`, KHÔNG merge `ws-unity` trực tiếp).
- Trong `wt-gemini` hiện có đúng **`3` mã U** (đúng trần 3 mã U/lượt, **`0` `.meta` mới**, **`0` xung đột với Claude**):
  1. **`U-115c` (ƯU TIÊN SỐ 1 — 0 đổi game, đã làm xong 100 % trong PREP):**
     - Đã tạo đủ **4 phương án nền** giữ nguyên 100 % cụm 4 toà + cần cẩu + cú nổ + chữ `CITY BLAST!` của `icon-v5` gốc (`A` hoàng hôn + bóng phố, `B` xanh trời đậm dần + thành phố nhiều lớp + mây khối, `C` tia nổ vàng-cam + viền xanh navy đậm, `D` nền C + thay sạch cả 8 viên gạch đồ chơi có núm bằng mảnh gạch vỡ/bê tông/kính rạn + khối thép-bê tông treo móc cẩu; bỏ sạch sao lấp lánh).
     - Xuất đủ `16/16` PNG `8-bit RGB24` (`colortype = 2`, không alpha, không bo góc) cỡ `1024/180/120/60 px` tại **`.wt/gemini/unity/.loop/run/store-u115/icons-v5c/`** (lưu ý: `unity/.loop/run/` bị `.gitignore` nên lượt `GO` cần chép thư mục này sang `/Users/khaile/cb-unity/unity/.loop/run/store-u115/icons-v5c/`!).
     - Đã xuất & kiểm mắt ảnh so sánh **`unity/mac-shots/u115c/compare.jpg`** (`545 KB < 1 MB`, có v5 gốc + A/B/C/D + dải `120 px` & `60 px` bo góc iOS trên cả nền sáng & nền tối) + báo cáo **`unity/.loop/reports/research-20261221-u115c.md`** (đều nằm trong git, `relay.sh` tự gộp).
  2. **`U-123` (việc nhỏ làm trước cùng lượt — `Assets/Scripts/Fx.cs`, `-93/+2` dòng):**
     - Gỡ sạch hoàn toàn vòng sáng vàng quanh TNT (`tntHaloTex`, `tntHaloMat`, `tntHalos`, `TntHaloBaseScale`, `sceneRootBuf`, `AttachTntMarkerHalos()`, `MakeTntHaloTex()`, vòng pulse trong `LateUpdate()`, dọn trong `Clear()`/`OnDestroy()`).
     - Giữ nguyên 100 % viền trắng hình TNT, bóng xuyên khối khi bị che (`TntXray` `U-110`/`U-111`), và nhịp phóng của TNT trong `Game.cs`.
  3. **`U-104b` (đã có sẵn từ PREP 16:48 — `Assets/Scripts/CameraRig.cs`):**
     - Tiền xoay `8` góc của mọi `Bounds` đúng 1 lần/`Fit` trên `fitFx`/`fitFy`/`fitFz` + tái sử dụng `tmpRends` trong `Frame()` (khớp mẫu `unity/tools/bench/camfit.cs`).

## 2. Checklist nhanh cho lượt `GO ROLE=build` kế tiếp (~10 phút tổng cộng)
1. **Chép gói `run/` của `U-115c` (vì `run/` gitignored):**
   - `mkdir -p unity/.loop/run/store-u115/icons-v5c && cp .wt/gemini/unity/.loop/run/store-u115/icons-v5c/*.png unity/.loop/run/store-u115/icons-v5c/`
   - Kiểm đủ 16 PNG RGB24 + `unity/mac-shots/u115c/compare.jpg` (`545 KB`).
2. **`refresh_unity` & Console sạch (`0` lỗi / `0` cảnh báo, `0` `.meta` mới).**
3. **Kiểm `U-123` trong Play Mode (`Phone 1080×1920`):**
   - Vào **L2, L14, L19**, đặt TNT trên khối sáng & gạch đỏ, kiểm tra `0` GameObject `TntGlowHalo` trước và sau khi xoay camera, chụp ảnh xác nhận TNT vẫn đọc rõ (giữ viền trắng + `TntXray`) lưu vào **`unity/mac-shots/u123/`**.
4. **Kiểm `U-104b` (`unity/tools/bench/load.cs` + khung Plan `L1–L36`):**
   - Sao lưu Save gốc → chạy `load.cs` so mốc trước (`439c67dd`: L5 `137.3 ms`, L8 `171.0 ms`, L10 `168.2 ms`, L20 `115.9 ms`, L30 `138.2 ms`) → xác nhận **`PlayLevel` giảm `≥ 45 ms` ở L5 và L10** + khung Plan `L1–L36` lệch `≤ 0.001` & `36/36` PASS → khôi phục Save gốc chính xác từng byte.
   - Hồi quy nhanh L1–L5 P+B thắng Đ1, thoát Play Mode.
5. **Cập nhật sổ & bàn giao:**
   - `QUEUE.md`: `U-115c` → `chờ Khai chọn`, `U-123` → `awaiting test`, `U-104b` → `awaiting test`.
   - `NEEDS_REVIEW.md`: thêm dòng mời Khai chọn `U-115c` (`unity/mac-shots/u115c/compare.jpg` + `unity/.loop/run/store-u115/icons-v5c/`).
   - Ghi `handoff.md`, commit (`git add <file cụ thể>`), chạy `bash unity/.loop/relay.sh gemini-done`.

## 3. Khảo sát chỉ đọc sẵn sàng cho lượt kế tiếp sau (`U-121b` nét màn `1320×2868` — chưa sửa file nào để giữ trần `3/3` mã U)
- Đã kiểm kích thước gốc toàn bộ `183` PNG trong `Assets/Resources/` (`14.35 MB` đĩa). Các nhóm dưới tỉ lệ `1.0` ở `1320×2868` (gần `3.36×` canvas tham chiếu `393×852`) cần ưu tiên xuất lại từ nguồn/generator (KHÔNG upscale nội suy; tổng tăng `≤ 25 MB`):
  - **Nền toàn màn hình:** `Home/e1-plate-864x1536.png` (`864×1536` → cần `≥ 1320×2347` hoặc `1440×2560`), `Home/e2-hero.png` (`814×1225`), `UI/ui-shop-bg.png` (`512×852` → `1320×2200` từ `V3ChromeGenerator.cs`), `UI/hm-ground.png` (`720×1290`), `UI/hm-skyline.png` (`1032×256`).
  - **Nền 3D & vật liệu (`Assets/Editor/CityBlastAssetPipeline.cs` + `HybridCasualAssetGenerator.cs`):** `UI/la-skyline.png` (`1536×448` → `3072×896` + `maxTextureSize=4096` / mipmap + trilinear), `UI/la-atlas.png` (`1024×732` → `2048×1464`, `alphaIsTransparency=true`), `UI/la-sand.png` (`320×480` → `1024×1024` tileable), các `UI/tx-*.png` (`512×512` → `1024×1024`, mipmap + trilinear + aniso 4, không nén vỡ khối).
  - **Chrome UI 9-slice & nút lớn (`V3ChromeGenerator.cs`):** `UI/btn-blast.png` (`384×185`), `UI/btn-green/blue/cream/hard/boss.png` (`354–384 px`), `UI/ui-panel-*.png` (`256×256`, giữ nguyên tỉ lệ `border` theo `ppuMul`), `UI/ui-ribbon-*.png` (`640×176` → `1280×352`), `UI/ui-btn-play-green.png` (`440×148` → `880×296`).

---

# notes-gemini — cập nhật PREP 2026-12-21 16:48 (`wt-gemini`, đồng bộ `cg-good-20261221-155716-1192-6838` & chuẩn bị sẵn `U-104b` tối ưu `CameraRig.Fit`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` chạm file đang chờ chấm `9ff89fe0`)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-155716-1192-6838`** (`439c67dd`, gồm `U-103` + `U-104` + `U-94a` PASS `test-20261221-1559.md` và `unity/tools/bench/{camfit.cs,load.cs}`) vào `wt-gemini`. KHÔNG merge `ws-unity` vì `STATE.md` đang có `commit_awaiting_verdict: 9ff89fe0` (Claude đang chấm `U-117e`/`U-117f`/`U-115b`).
- Chỉ chuẩn bị gọn đúng **`1` mã `U-104b`** trên duy nhất 1 file **`Assets/Scripts/CameraRig.cs`** (`0` xung đột với `9ff89fe0`, `0` xung đột với `U-83b` của Claude, `0` `.meta` mới) để lượt `GO ROLE=build` kế tiếp có đủ chỗ cho cả `U-104b` (~2 phút kiểm) + **`U-45` chơi mù L28/L30** + **`U-43` skin L28/L30** = đúng trần `3/3` mã U!
- Giữ sạch 100 % chuẩn mù `U-45` L28/L30 (không đọc `L28.json`/`L30.json`/spec `U28`/`U30`); chưa sửa `CityBackdrop.cs` (`U-105`) hay `CityBlastAssetPipeline.cs` (`U-90`) / xoá PNG (`U-38`) để dành gọn 1 lượt tối ưu mobile riêng sau L28/L30 và sau khi `9ff89fe0` PASS.

## 2. Đã chuẩn bị trong `wt-gemini` cho **`U-104b` (`CameraRig.Fit` xoay góc hộp 1 lần trước chia đôi)**
- **`unity/CityBlastU/Assets/Scripts/CameraRig.cs`:**
  1. Thay vòng gọi `Fits(...)` lặp phép nhân quaternion `24` lần trong `Fit(Vector3 piv, float yw, float pt, float hFrac)` bằng tiền xoay `8` góc của mọi `Bounds` đúng **1 lần / `Fit`** trên 3 mảng tái sử dụng `fitFx`/`fitFy`/`fitFz` (không cấp phát mỗi lượt sau lần đầu), rồi chạy đúng 24 vòng chia đôi trên `z = fitFz[j] + D` khớp tuyệt đối mẫu `unity/tools/bench/camfit.cs` (L8 `67.3 → 4.4 ms`, L10 `74.5 → 5.0 ms`, lệch `D ≤ 0.00009 m`); bỏ hàm private `Fits(...)` không còn người gọi (đã grep toàn `Assets/` + `unity/tools/`).
  2. Tái sử dụng `readonly List<Renderer> tmpRends = new List<Renderer>(16)` trong `Frame()` (`m.go.GetComponentsInChildren<Renderer>(false, tmpRends)`) thay vì cấp phát `Renderer[]` trên từng khối mỗi lần nạp màn; giữ nguyên 100 % chữ ký public của `CameraRig` và phép tính `Bounds`.
- **Rà soát tươi `U-38` (chỉ đọc, để dành lượt tối ưu mobile kế sau L28/L30):** quét khớp token chính xác trên `439c67dd` cho thấy đúng **`53` PNG thừa** trong `Assets/Resources/{UI,Home}/` (`4.05 MB` đĩa: `50` tệp 0 hit toàn dự án + `3` tệp chỉ Editor `UI/ic-check-medal.png`, `UI/ic-tasks.png`, `UI/ui-btn-back-blue.png`; lưu ý `UI/ic-tnt.png` ĐANG dùng ở runtime từ `U-92`/`Hud.cs` nên KHÔNG xoá).

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (khi `relay.sh` gộp `U-104b`)
1. **Compile sạch (`0` lỗi / `0` cảnh báo, `0` `.meta` mới):** `refresh_unity` → kiểm Console sạch.
2. **Đo `U-104b` bằng `unity/tools/bench/load.cs` (so mốc `test-20261221-1559.md` §3):**
   - Mốc trước (`439c67dd`, `clone` median): L5 `137.3 ms`, L8 `171.0 ms`, L10 `168.2 ms`, L20 `115.9 ms`, L30 `138.2 ms`.
   - Điều kiện đạt `U-104b`: **`PlayLevel` giảm `≥ 45 ms` ở L5 và L10**; đo thêm khung hình Plan **`L1–L36`** (`1080×1920`) kiểm độ lệch **`≤ 0.001`** và 36/36 lọt `x 0.05–0.95, y 0.10–0.90`; lưu ý sao lưu & khôi phục Save gốc sau `load.cs`.
3. **Gắn vào lượt cùng `U-45` + `U-43` L28/L30 (nếu `U-83b` đã PASS):** ưu tiên chơi mù `U-45` L28/L30 TRƯỚC khi mở JSON/spec → skin `U-43` → cập nhật `QUEUE.md` (`U-104b` → `awaiting test`), `handoff.md`, báo cáo ngắn → commit + `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 16:39 (`U-117e` trả màu nền cũ + `U-117f` 3 phương án PreLevel A/B/C + `U-115b` 3 icon 3D Unity + GIF)

## Đã hoàn thành trong lượt GO build (`3/3` mã U đúng trần; `0` đổi gameplay/vật lý/JSON/camera/economy/scene; `14/14` shader sạch; `0` lỗi Console; Save `958/958` exact; `GV_idx=7` `Phone 1080×1920`; đã thoát Play Mode)
1. **Import & sửa lỗi compile `IconV5bStudio.cs` (`c8712978`, 5 phút đầu):** bỏ `catch` quanh `yield return` (`CS1626`), đổi `FindFirstObjectByType` → `FindAnyObjectByType` (`CS0618`), commit ngay `IconV5bStudio.cs.meta`.
2. **`U-117e` (`0dd18fb0`, ưu tiên #1 Khai 15:1x):** trả 100 % màu nền màn chơi (`BackdropPropSprite.shader`, `HybridCasualToy.shader`, `CityBackdrop.cs`) về nguyên bản trước `eaa5f133` (`L19` cụm nhà/cây nền lệch L1 RGB chỉ `0.0001` từ `0.465`; dải trời `0.003`), giữ nguyên `_HeroRim` toà mục tiêu, `TntGlowHalo`, booster `64 pt` badge đỏ, dock `BLAST!` lớn & nhãn Home `3 px`. Hồi quy `L1–L5` `Phone 1080×1920` `5/5` khung PASS & `5/5` P+B WIN Đ1 (`90.37–99.38 %`); 3 ảnh so sánh 3 cột tại `unity/mac-shots/u117e-demo/`, báo cáo `reports/research-20261221-u117e.md`.
3. **`U-117f` (`8a8887d3`, CHƯA thay vào game):** dựng 3 phương án Popup Trước màn bằng UI thật của game trên cả `L14 Hard` & `L30 Boss` (`1080×1920`, `0` sửa `Overlays.cs`/asset): **A** (Kem sáng + viền nổi Navy/Vàng), **B** (Xanh trời Home), **C** (Khung màu độ khó Tím/Đỏ tươi + ruột sáng), nâng ô booster `86×86` & ô khoá hiện hình booster mờ + ổ khoá mini + `"Lv.N"`. Ảnh ghép `unity/mac-shots/u117f-demo/compare-all-prelevel.jpg` (`566 KB`), báo cáo `reports/research-20261221-u117f.md`.
4. **`U-115b` (`eb692ab4`):** chạy thật `IconV5bStudio` render 3D PhysX + `Fx` + logo Home chuẩn → xuất `12/12` PNG `8-bit RGB24` không alpha (`1024/180/120/60 px` × 3 phương án `v5b-1`/`v5b-2`/`v5b-3`) + `icon-v5b-anim.gif` (`1.53 MB`) vào `unity/.loop/run/store-u115/icons-v5b/`, giao `unity/mac-shots/u115b/compare.jpg` (`288 KB`) & `v5b-anim.gif` (`598 KB`), báo cáo `reports/research-20261221-u115b.md`.

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-117e` (và `U-83b` L28/L30 Claude dựng kế tiếp).
- Ngay khi Claude giao `U-83b` (L28 + L30): chấm build theo chuẩn tạm review `U-83b` → **`U-45` chơi thử mù 3 trình độ L28/L30** (KHÔNG đọc JSON/spec trước!) → **`U-43` skin L28 + L30** → khép `U-77-L26-30` & `Curve Review Lô 6`.
- Khi Khai chọn phương án `U-117f` (A/B/C) thì áp vào `Overlays.cs` + 9-slice; các việc tối ưu còn `ready` sau L30: `U-104b` + `U-105` + `U-38` + `U-90`.

---

# notes-gemini — cập nhật PREP 2026-12-21 15:55 (`wt-gemini`, đồng bộ sạch `cg-good-20261221-153511-1192-20523` & sửa kiểm toán 3D `IconV5bStudio.cs` cho `U-115b`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` xung đột với `ws-unity`)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-153511-1192-20523`** (`9aeefbad`, gồm **`U-117b` PASS** `test-20261221-1535.md`!) vào `wt-gemini` (`STATE.md` có `commit_awaiting_verdict: none`; Claude vừa bắt đầu lượt build nên **KHÔNG** merge `ws-unity` trực tiếp).
- Chỉ giữ gọn đúng `1` mã **`U-115b`** (`Assets/Editor/IconV5bStudio.cs`, vùng `ART` của Gemini, `0` sửa code runtime / scene / level / save). Giữ sạch 100 % chuẩn mù `U-45` `L28`/`L30` (chưa đọc `L28.json`/`L30.json`/spec); chưa đưa cụm `SAU L30` (`U-38`/`U-90`/`U-105`) vào `wt-gemini`.
- **Ghi nhận 3 góp ý không chặn từ `test-20261221-1535.md` §5 (`U-117b`, chờ gom cùng phản hồi Khai khi Khai duyệt `u117b-demo/`):** (1) giảm độ nảy hoặc hạ thẻ `NEXT CHEST` ~12 pt tránh chạm nửa dưới số xu lúc pop-in; (2) bỏ bớt 1 nhãn trùng màu `HARD LEVEL N` / `HARD REWARD` khi `+50` đã to ngay dưới; (3) cho confetti đợt đầu nằm sau chữ `"CLEARED!"` lúc đập.

## 2. Đã chuẩn bị & rà soát sâu trong `wt-gemini` cho **`U-115b` (Icon v5 làm lại bằng render 3D thật trong Unity, bớt vẻ AI)**
- **`unity/CityBlastU/Assets/Editor/IconV5bStudio.cs`** (`CityBlast.EditorTools.IconV5bStudio`, chưa `.meta` — Unity sinh ra ở lượt `GO` kế tiếp) — **đã kiểm toán tĩnh & sửa 5 lỗi nghiêm trọng trước khi chạy Unity:**
  1. **Sửa chiều camera & bố cục trái/phải + ánh sáng:** chuyển camera sang `-Z` nhìn về `+Z` (đúng hệ trục Unity `-X` trái / `+X` phải khớp 100 % bố cục v5: Sage trái → Gạch trái-giữa → Tháp kính Teal phải-giữa → Nhà vàng đất phải + Cần cẩu 3D vai trên phải; cửa chính/cửa sổ/cabin kính/TNT/đèn nổ quay về `-Z`; mặt trời `Euler(38, 32, 0)` chiếu trước-trên-trái thay vì ngược sáng; tính lại khoảng cách `z = -38.5 m, fov = 38°` để trọn 4 toà + tháp 16.6 m + đỉnh cần cẩu 19 m lọt gọn `66 %` trên và đáy nổ nằm đúng mép trên chữ `CITY BLAST!`).
  2. **Khoá thời gian dựng hình 24 fps xác định:** bật `Time.captureFramerate = 24` (khôi phục trong `finally`) + `sim.maxSteps = 4` để `Fx` lửa/khói/mảnh vỡ & chuỗi 56 khung GIF không bị nhảy thời gian mỗi khi lưu PNG `1024×1024`.
  3. **Bầu trời 360° cho cả Shoot A lẫn Shoot B (`L13 Deco Steps`):** đổi mặt phẳng `-Z` thành trụ trời 360° bán kính `115 m` (`farClipPlane = 260 m`) để mọi góc yaw camera đều nhận gradient xanh trời App Store sạch.
  4. **Cô lập vật lý:** tự ẩn tạm mọi root `Level *` đang có trong Play Mode (khôi phục trong `finally`) tránh va chạm kép trong `Physics.Simulate`.
  5. **Lọc logo `logo-city-blast.png` chuẩn tuyệt đối:** đã kiểm ảnh gốc `768×463` — toàn bộ chữ `CITY BLAST!` (kể cả chấm `!`) nối liền 1 đảo viền xanh đậm duy nhất, chỉ 7 chấm confetti/sao rìa ngoài tách rời → `LoadCleanedLogo()` giữ duy nhất đảo chính (`maxArea * 0.5`) bảo toàn 100 % chữ gốc.

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (`U-115b`)
1. **Trong 10 phút đầu:** `refresh_unity` → kiểm 0 lỗi / 0 cảnh báo Console → commit ngay `Assets/Editor/IconV5bStudio.cs.meta`.
2. **Vào Play Mode → chụp thật 3D:** gọi `IconV5bStudio.StartCapture("/Users/khaile/cb-unity/unity/.loop/run/store-u115/icons-v5b/raw")` → đợi `GetStatus()` trả `DONE` → mở xem bằng mắt các khung `opt1_faithful`, `opt2_closeup`, `opt3_gameplay` (tinh chỉnh góc máy/lửa nổ nếu cần) → chọn 3 khung sập đẹp nhất.
3. **Xuất gói giao Khai:**
   - Gọi `IconV5bStudio.CompositePack(...)` (truyền `oldV5Png = "/Users/khaile/cb-unity/unity/.loop/run/store-u115/icons/icon-v5-city-blast-logo-1024.png"`) + `CompositeGifFrames(...)`.
   - Nén `unity/.loop/run/store-u115/icons-v5b/icon-v5b-anim.gif` (và bản nhẹ `unity/mac-shots/u115b/v5b-anim.gif ≤ 3 MB` nếu kịp) bằng `/usr/bin/swift` (`ImageIO` `CGImageDestinationCreateWithURL` `kUTTypeGIF`, `delay = 1/24 s`, `loopCount = 0`).
   - Kiểm tất cả PNG `1024/180/120/60` là **24-bit RGB không alpha** (`colortype = 2`), `compare.jpg < 1 MB`, thoát Play Mode, 0 lỗi Console, Save nguyên vẹn.
4. Cập nhật `QUEUE.md` (`U-115b` → `chờ Khai chọn`) + `NEEDS_REVIEW.md` + `reports/research-20261221-u115b.md` → commit + `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 15:35 (`U-117b` hoàn tất Popup Trước màn đậm viền vàng & Màn Thắng ăn mừng toàn màn hình)

## Đã hoàn thành trong lượt GO build (`1` mã U gộp từ `wt-gemini`; `0` đổi gameplay/luồng/economy/bội `×2`/vật lý/JSON/camera; `14/14` shader sạch; `0` lỗi Console; Save `958/958` exact; `GV_idx=7` `Phone 1080×1920`; đã thoát Play Mode; giữ sạch chuẩn mù `L28`/`L30`)
1. **Import & sửa border `.meta` (`271b9821`):** `refresh_unity` xong trong 5 phút đầu, phát hiện 3 PNG mới import trước khi `CityBlastAssetPipeline.cs` biên dịch xong (`spriteBorder=0`) → force-reimport áp đúng `48,48,48,48` (`ui-panel-hard-gold`, `ui-panel-boss-gold`) và `32,32,32,32` (`ui-tray-dark-gold`) rồi commit ngay 3 `.meta`.
2. **Tinh chỉnh trực quan sau khi soi ảnh live trên iPhone 16 Pro Max (`1320×2868`, safe area `59 pt / 34 pt`):**
   - **PreLevel `V ≤ 0.35`:** vòng 1 đo `L14` `V = 0.376` (hơi quá `+0.026`) → nâng scrim `0.74 → 0.75` & làm sâu nền trong 2 PNG tím/đỏ (giữ nguyên viền vàng rực) → `L14` đạt **`V = 0.342 ≤ 0.35`** (`S = 0.630`, trước `0.540/0.464`), `L30` Boss **`V = 0.339`** (`S = 0.646`), nút `PLAY` xanh lá **`8.90 % H`**.
   - **Win toàn màn hình:** phát hiện 1 sao `starPos[2]=(0,42)` đè chữ `"HARD LEVEL 14"` → chuyển sang 6 sao vòng ngoài sạch 100 %; tăng quầng vàng `claimGlow` `228×116` (`alpha 0.60–0.96`) để nổi rõ cả ảnh tĩnh lẫn GIF; xác minh `CLAIMED` tắt hẳn glow/sheen, `Reduce Motion` tĩnh gọn, `L30` Boss đủ 3 khối (`BOSS REWARD` + `5/5 CHEST` + `Next unlock`) `0` cắt góc & `gap = 446 px`.
3. **Bàn giao ảnh & hồi quy:** `unity/mac-shots/u117b-demo/` (`compare-grid-prelevel.png`, `compare-grid-win.png`, `after-L14-win.gif` `2.17 MB`, 5 ảnh `368–630 KB`), báo cáo `reports/research-20261221-u117b.md`, `QUEUE.md`, `NEEDS_REVIEW.md`, `handoff.md`. Hồi quy `L1–L5` `Phone 1080×1920` `5/5` khung PASS & `5/5` P+B WIN Đ1 (`86–100 %`).

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-117b`.
- `U-83` hiện `blocked` (5 FAIL, chờ Khai review). Trong lúc chờ Khai mở `U-83` (hoặc duyệt `U-117d` Bước 2), việc art `ready` kế tiếp của Gemini là **`U-115b`** (icon v5b render 3D thật trong Unity, bớt vẻ AI — dựng scene tạm rồi chụp 3 phương án `1024×1024`, không đổi màn chơi).

---

# notes-gemini — cập nhật PREP 2026-12-21 13:50 (`wt-gemini`, đồng bộ sạch `cg-good-20261221-133027-1192-23475` & rà soát/tinh chỉnh `U-117b`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` xung đột với `U-117a`)
- Đã merge sạch `last_good_tag` **`cg-good-20261221-133027-1192-23475`** (`a3885ce6`, gồm `U-117a` PASS `test-20261221-1330.md`, `U-117d` Bước 1 & `U-118`) vào `wt-gemini` (`STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`, Claude đang build `U-83` trên `ws-unity` nên **KHÔNG** merge `ws-unity` trực tiếp).
- **Giữ sạch 100 % chuẩn mù `U-45` L28/L30:** chưa đọc `L28.json`, `L30.json`, `U28/U30/1-GD-SPEC.md` hay commit L28/L30 của Claude; chưa commit cụm SAU L30 (`U-38`/`U-90`/`U-105`) hay `U-115b` để `wt-gemini` gọn đúng `1` mã `U-117b` (≤ 3 mã U/lượt).
- **Ghi nhận góp ý không chặn từ `test-20261221-1330.md` §4 (`U-117a`):** nền thành phố hiện hơi xanh đều khi `hazeMax` cao — giữ nguyên chờ Khai xem trước/sau `u117a-demo/`, chỉ chỉnh lại khi Khai góp ý.

## 2. Đã chuẩn bị & rà soát trong `wt-gemini` cho **`U-117b` (CHỈ phần nhìn, `0` đổi luồng/logic/economy/copy)**
1. **3 sprite 9-slice SDF sắc nét (`Assets/Resources/UI/`, chưa `.meta` — Unity sẽ tự sinh khi `refresh_unity`):**
   - `ui-panel-hard-gold.png` (`256×256`, border `48,48,48,48`): nền tím hoàng gia đậm `#5A2294 → #310F57` + viền kim loại vàng khối dày `#FFF5A8 → #F2A310 → #B55E04` + viền mực `#22073B`.
   - `ui-panel-boss-gold.png` (`256×256`, border `48,48,48,48`): nền đỏ thẫm quyền lực `#96271C → #4F120D` + viền vàng khối dày.
   - `ui-tray-dark-gold.png` (`220×124`, border `32,32,32,32`): khay booster tối chìm `#1C0E33 → #2B174A` viền vàng `#C98E26` làm nổi rõ cả ô mở lẫn ô khoá `"Lv.19/31"`.
   - Đã đăng ký border 9-slice vào `Assets/Editor/CityBlastAssetPipeline.cs`.
2. **`Overlays.PreLevel` (`Overlays.cs`, CHỈ phần nhìn):**
   - Lớp tối nền tăng lên `74 %` (`new Color(0.02f, 0.04f, 0.10f, 0.74f)`, trong dải `65–75 %`) + chuyển sang khung đậm viền vàng (`ui-panel-hard-gold` / `ui-panel-boss-gold`) + khay tối `ui-tray-dark-gold` → mục tiêu hạ độ sáng TB ảnh từ `0.54 → ≤ 0.35` và đẩy bão hoà lên `~0.55`.
   - Đổi nút `PLAY` sang `ui-btn-play-green` xanh lá viền vàng cao **`76 px` (`8.9 %` chiều cao `854 px` ≈ `9 %`)** × rộng `246 px`, cỡ chữ `34 pt` bold viền `#14460F` dày `3.2 px`; nút đóng `closeX` tăng `40 → 44 px` chuẩn HIG; phụ đề `sub` đổi trắng kem `#FFF7DC` viền tối đọc nét trên nền đậm.
3. **`Overlays.Cleared` (`Overlays.cs`, CHỈ phần nhìn + 3 MonoBehaviour visual `WinPulseGlow`, `WinSparkleTwinkle`, `WinHeroBob`):**
   - Giữ đống đổ nát đang bốc khói phía sau với màn tối nhẹ `0.44` (trước `0.54`), **bỏ khung kem đặc che kín giữa màn**.
   - **Tiêu đề khen to ngoài khung:** `"CLEARED!"` `68 pt` (`~9.4 %` cao màn hình) vàng rực `#FFE042` viền dày `#1A1038` + pill `"LEVEL N"` / `"HARD LEVEL N"` / `"BOSS LEVEL N"` + sunburst quay + 7 sao lấp lánh `WinSparkleTwinkle` — Pha 1 đập đàn hồi ở giữa trên rồi trượt êm lên vị trí đầu trang (`y = -126`, tâm pivot `(0.5, 0.5)`), kèm 2 đợt Confetti (`60` + `32`) + Fireworks!
   - **Cụm xu mở giữa màn + dải tiến độ gọn (đã rà soát PREP 13:50):** sunburst `272×272` + đống xu `134×120` nảy nhẹ (`WinHeroBob`) + huy hiệu tick xanh `42×42` + bộ đếm `56 pt` nổi trực tiếp trên đống đổ nát; **sửa lỗi 9-slice tiềm ẩn trên L28–L30**: đổi nền dải tiến độ từ `ui-pill-dark-trans` (pill 2 đầu tròn `border (42,0,42,0)` bị `SlicedPillFitter` bo bán kính `59 px` khi cao `118 px` gây cắt góc `nextUnlock`) sang **`ui-dock-gameplay`** (`border (32,32,32,32)`, `ppuMul = 2.0f` góc bo gọn `16 px`, trong suốt `alpha 0.86`, vẫn giữ `132.8 px` thoáng trên `footRow` ở iPhone 16 Pro Max kể cả L30 đủ 3 khối).
   - **2 nút đáy ngang kích thước `172×68` mỗi nút** (`85.4–93.4 %` cao iPhone): nút quảng cáo `claim2x` có quầng sáng vàng thở (chỉnh tint `(1, 0.96, 0.72)` cho `ui-glow-red-soft` vốn đã vàng ấm để phát sáng rực không bị xỉn cam) + tia sáng chéo lướt qua + nhịp phồng `1.00–1.045×` (`WinPulseGlow`, tự tắt hẳn khi đã nhận `CLAIMED` hoặc bật Reduce Motion), giữ nguyên bội `×2` & toàn bộ logic `MockAds`/`Save`.

## 3. Checklist kiểm trong Unity ở lượt `GO ROLE=build` kế tiếp (khi `relay.sh` tự gộp `wt-gemini`)
1. **Trong 10 phút đầu:** gọi `refresh_unity` → kiểm 0 lỗi / 0 cảnh báo Console → commit ngay 3 file `.meta` Unity sinh ra (`ui-panel-hard-gold.png.meta`, `ui-panel-boss-gold.png.meta`, `ui-tray-dark-gold.png.meta`).
2. **Kiểm mắt & đo số `U-117b` trên khung iPhone `1320×2868` (`U-116`) + `1080×1920`:**
   - Chụp trước–sau `L14` PreLevel (so với `u116-iphone/02-L14-prelevel.png` & `u117a-demo/02-L14-prelevel-after.png`), đo **độ sáng TB `V ≤ 0.35`**, bão hoà `S`, và tỷ lệ chiều cao nút `PLAY` (`~9 %`). Chụp thêm `L30` Boss PreLevel kiểm `ui-panel-boss-gold`.
   - Chụp trước–sau `L14` Win (so với `u116-iphone/04-L14-win.png`) + `L30` Boss Win (3 khối: `BOSS REWARD` + `5/5 CHEST` + `Next unlock`, kiểm `0` chồng lấn & `0` cắt góc trên `ui-dock-gameplay`) + kiểm bấm `claim2x` chuyển sang `CLAIMED` & tắt glow + kiểm `Reduce Motion`.
   - Quay **GIF màn Thắng (`after-L14-win.gif`, `≤ 3 MB`)** hiện rõ chuỗi đập tiêu đề → trượt lên → nảy xu → confetti/pháo hoa → nhịp sáng nút `claim2x`, lưu toàn bộ vào `unity/mac-shots/u117b-demo/`.
   - Hồi quy L1–L5 `Phone 1080×1920` (khung `5/5` + P+B `5/5` WIN Đ1), viết báo cáo `reports/research-20261221-u117b.md`, cập nhật `QUEUE.md`, `NEEDS_REVIEW.md`, `handoff.md`.
3. **Song song ưu tiên L28/L30:** nếu Claude vừa giao L28 hoặc L30 PASS thì vẫn ưu tiên **`U-45` chơi mù 3 trình độ** (KHÔNG mở JSON/spec trước!) + **`U-43` skin** trong cùng lượt (`≤ 3` mã U/lượt).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 13:26 (`U-117d` Bước 1 handoff + `U-117a` hoàn tất tách toà khỏi nền, booster `64 pt`, vòng sáng TNT & nhãn Home)

## Đã hoàn thành trong lượt GO build (`2` mã U; `0` đổi gameplay/vật lý/collider/JSON; `14/14` shader sạch; `0` lỗi / `0` cảnh báo Console; Save `958/958` exact; đã thoát Play Mode; giữ sạch chuẩn mù `L28`/`L30`)
1. **`U-117d` Bước 1 (`add1fd56`):** gộp báo cáo `reports/research-20261221-u117d-copy-deck.md` từ `wt-gemini`, cập nhật `QUEUE.md` (`awaiting Khai review`) & `NEEDS_REVIEW.md` (0 đổi chuỗi trong game).
2. **`U-117a` (CHỈ phần nhìn: `HybridCasualToy.shader`, `BackdropPropSprite.shader`, `CityBackdrop.cs`, `Fx.cs`, `Hud.cs`, `Screens.cs`):**
   - Sương chiều sâu xanh trời & khử bão hoà `~32–36 %` cho nhà/prop nền (`_BackdropMode`), tăng độ tươi & viền nắng ấm `_HeroRim` cho toà mục tiêu (`U-54` `0 %` fog toà mục tiêu): `L14` full `S 0.427 → 0.562` (A `0.56`), mid `20–75 %` `S 0.361 → 0.497 ≈ 0.50`, `L19` mid `S = 0.558`.
   - Nút booster `44 → 64 pt` (`16.3 % W`) đặt góc dưới phải/trái (`L19` 2 nút đối xứng 0 đè `placeHint`) + badge đỏ `ui-dot-red` `28×28` (`14 pt`); số TNT `21 → 28 pt` có viền & `BLAST!` cao `48 → 58 pt` (`+1.2 % H`); vòng sáng vàng `TntGlowHalo` (`renderQueue = 3048`, `0` chạm `Game.cs`); nhãn Home `SHOP`/`HOME`/`MAP` (`14 pt`) & `CHEST`/`DAILY`/`BOOSTS` (`13 pt`) trắng viền `3.0 px` ở 1x.
   - Hồi quy **L1–L5** `Phone 1080×1920`: khung `5/5` PASS (`0 px` lệch), P+B `5/5` WIN Đ1 (`90.23–97.49 %`); `8` ảnh trước–sau + lưới `10 %` (`485–950 KB ≤ 1 MB`) tại `unity/mac-shots/u117a-demo/`, báo cáo `reports/research-20261221-u117a.md`, `handoff.md`, `QUEUE.md`, `NEEDS_REVIEW.md`.

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-117a` (~4 phút) rồi chốt **L28 Tank Farm** & **L30 Lift Bridge** (`U-83`).
- Ngay khi Claude giao `L28`/`L30`: chấm build → **`U-45` chơi thử mù 3 trình độ** (KHÔNG mở `L28/L30.json`/spec trước!) → **`U-43` skin** (gộp L28+L30) → khép **`U-77-L26-30` & `Curve Review Lô 6`** → **`U-117b`** (Popup Trước màn + Màn Thắng) → **`U-115b`** + cụm tối ưu **`U-38`/`U-90`/`U-105`**.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 10:04 (`U-118` quay cảnh vỡ 9/9 `Fx.MatClass`, `0` sửa code/Fx để Claude tiếp tục dựng L28/L30 ngay)

## Đã hoàn thành trong lượt GO build (`0` sửa C#/shader/asset; `0` lỗi / `0` cảnh báo Console; Save `937` byte exact; đã thoát Play Mode; giữ sạch chuẩn mù `L28`/`L30`)
1. **`U-118` (`unity/mac-shots/u118-materials/`):** quay cận cảnh đứng yên `30 fps` (~`3.2 s` = trước nổ + `3.00 s` sau lúc khối mục tiêu vỡ theo `sim.gameT`) cho trọn bộ **9/9 `MatClass`** trong `Fx.cs`:
   - `timber` (`L01 Pillar Stage` `A` `wpost`, 1 TNT — mốc so sánh): `3.68 MB` (`480 px`, `95 f`) + `timber-frames.jpg` (`210 KB`).
   - `concrete` (`L29 Car Park Tower` `C` `concrete`, 2 TNT): `3.71 MB` (`540 px`, `103 f`) + `concrete-frames.jpg` (`178 KB`).
   - `brick` (`L08 Star Fort` `F` `bkw`/`bk`, 2 TNT): `2.91 MB` (`540 px`, `97 f`) + `brick-frames.jpg` (`175 KB`).
   - `stone` (`L20 Twin Spire Minster` `W2` `g7uCsCore`, 3 TNT): `3.80 MB` (`440 px`, `95 f`) + `stone-frames.jpg` (`216 KB`).
   - `steel` (`L36 Harbour Crane` `A` `steel`/`mdS`, 2 TNT — ghi rõ không có trong L1–30): `3.43 MB` (`540 px`, `103 f`) + `steel-frames.jpg` (`245 KB`).
   - `rc` (`L24 Civic Steps` `O1` `g7uPtCore`, 5 TNT): `3.62 MB` (`500 px`, `95 f`) + `rc-frames.jpg` (`179 KB`).
   - `rooftile` (`L03 Clock House` `A` `g7uRoof`, 1 TNT): `3.09 MB` (`540 px`, `97 f`) + `rooftile-frames.jpg` (`266 KB`).
   - `glass` (`L32 The Bullet` `A` `mglass`, 1 TNT — ghi rõ tình trạng L1–30): `3.77 MB` (`500 px`, `95 f`) + `glass-frames.jpg` (`223 KB`).
   - `tank` (`L25 Tram Depot` `D` `tank`, 1 TNT): `1.76 MB` (`540 px`, `97 f`) + `tank-frames.jpg` (`175 KB`).
   - Ảnh tổng `all-materials.jpg` (`700 KB`, `1676×1890`, lưới 3×3 tại `+0.4 s`) + `README.md` đủ bảng profile `Fx.cs` (không chấm, không đề xuất sửa).
2. **Đặt guồng mượt:** lượt này `0` sửa code/asset → `commit_awaiting_verdict` giữ `none` để Claude vào thẳng `ROLE=build` chốt **L28 Tank Farm** & **L30 Lift Bridge** (`U-83`) ngay không tốn lượt chấm!
3. **Kế hoạch lượt tiếp theo:**
   - Ngay khi Claude giao `L28`/`L30`: chấm build (`ROLE=test`) → **`U-45` chơi thử mù 3 trình độ** (chưa đọc `L28.json`/`L30.json`!) → **`U-43` skin** → khép **`U-77-L26-30` & `Curve Review Lô 6`**.
   - Sau Lô 6: triển khai **`U-117a`** (tách toà khỏi nền + nút to theo Đối thủ A) → **`U-117b`** / **`U-117d`** (bảng copy deck) → **`U-115b`** (icon v5 3D render Unity), xen cụm tối ưu `U-38`/`U-90`/`U-105`.
---
# notes-gemini — cập nhật PREP 2026-12-21 10:15 (`wt-gemini`, xong Bước 1 `U-117d` Copy Deck chờ Khai duyệt + bản đồ kỹ thuật `U-117a`/`U-117b` sẵn sàng sau L28/L30)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- `wt-gemini` đã đồng bộ sẵn `last_good_tag` **`cg-good-20261221-040430-1192-27267`** (`STATE.md` có `commit_awaiting_verdict: none`, `ws-unity` hiện đang ở lượt build Claude `e05cfe0f` chốt L28/L30 nên **KHÔNG** merge `ws-unity` trực tiếp theo luật 18/12).
- `U-118` đã hoàn thành ở lượt `GO` 10:05 (`5527c619` trên `ws-unity`). `QUEUE.md` mới (`ff457b97`) mở thêm `U-115b`, `U-117a`, `U-117b`, `U-117c` (`proposed`), `U-117d` (`ready`, Bước 1 là bảng chữ chờ Khai duyệt, chưa thay chuỗi).
- **Giữ sạch 100 % chuẩn mù `U-45` & tránh xung đột `ws-unity`:**
  - Tuyệt đối không đọc `L28.json`, `L30.json`, `U28/U30/1-GD-SPEC.md` hay commit L28/L30 của Claude.
  - Không sửa `QUEUE.md` hay C#/shader trong `wt-gemini` để tránh xung đột khi `relay.sh` gộp vào `ws-unity` và không chen code trước khi khép L28/L30.

## 2. Đã hoàn thành trong PREP: **`U-117d` (Bước 1 — Bảng ngôn từ Copy Deck chờ Khai duyệt)**
- **Báo cáo công khai sạch (0 tên/URL/câu chép đối thủ):** `unity/.loop/reports/research-20261221-u117d-copy-deck.md`.
- Đầy đủ 3 phần theo yêu cầu Khai 21/12:
  1. **Bảng mọi khoảnh khắc (`Screens.cs`, `Overlays.cs`, `Hud.cs`, `Game.cs`, `Economy.cs`, `App.cs` có đủ `file:dòng`):** Mở app/Splash, Home, City Map, Thẻ vào màn & Popup Trước màn, Đang chơi/HUD/Hướng dẫn (gom 7 biến thể đặt/nổ về 1 câu chuẩn/khoảnh khắc), Chạm nhà xanh, Hết TNT & Lời mời bán (bỏ `OUT OF TNT!`/`OOPS!`/`Fail`/`Didn't budge`, khẩn cấp `Limited Time` chỉ đặt ở nút quảng cáo Win & Starter Pack), Thắng, Mở khoá/Thẻ New (giữ không spoil), Quà ngày, Shop, Cài đặt, Tạm dừng, và mục rà chuỗi Sandbox/Mock tách khỏi bản phát hành.
  2. **Bảng thuật ngữ chốt (`Glossary`):** `Coins`, `TNT`, `Boosters` (sửa lệch `BOOSTS` trên Home), `Wrecking Ball`/`Safety Net`/`Sky Strike`, `Blue Building`, `Level Chest`, `Daily Gift`, `Area`, `Remove Ads`, `Keep Playing Pack`, `Piggy Bank`.
  3. **30 câu thẻ vào màn L1–L30** (đã kiểm tự động `30/30` câu dài `6–7` từ nằm gọn khung `5–9` từ, giọng đội phá dỡ, `0` nhắc lời giải) + 4 câu hỏi chốt nhanh trước Bước 2.
- **Việc nhỏ ở lượt `GO ROLE=build` kế tiếp (khi `relay.sh` đã gộp báo cáo này vào `ws-unity`):** cập nhật `U-117d` trong `QUEUE.md` → `awaiting Khai review (Bước 1)` + thêm 1 dòng `NEEDS_REVIEW.md` chỉ đường dẫn `reports/research-20261221-u117d-copy-deck.md` để Supervisor gửi Khai duyệt.

## 3. Bản đồ kỹ thuật sẵn sàng cho **`U-117a` & `U-117b`** (triển khai ngay SAU khi khép `L28`/`L30` Lô 6)
1. **`U-117a` (Tách toà mục tiêu khỏi nền + nút to + nhãn Home, CHỈ phần nhìn):**
   - **Tách nền vs toà (mục tiêu bão hoà dải giữa 20–75 % `≥ 0.50`, giữ `U-54` `maxFog = 0.0 %` trên toà mục tiêu):**
     - `CityBackdrop.cs`: giảm bão hoà màu vật liệu nền (`houseWallMats`, `houseRoofMats`, trim/win, `matHorizonMeadow`, `matSkyBand`, `matAtlas` props) `~30 %` + pha nhẹ sương trời pastel theo khoảng cách (`distance haze` trong màu nền/shader nền, **không** bật `RenderSettings.fog` lên toà chính để giữ nguyên `U-54`!).
     - `HybridCasualToy.shader` + `CityBackdrop.SkinLevelMaterials`: nâng nhẹ bão hoà vật liệu toà mục tiêu (`+12–18 %` trong phạm vi không gắt) + bật nhẹ warm-sky rim highlight tách biên khối khỏi nền.
   - **HUD đang chơi (`Hud.cs`):**
     - Nút booster (`Hud.cs:247, 298`): tăng `bs = 44f → 62–66f` (`≥ 60 pt`), đặt gọn 2 góc dưới trái/phải quanh dock (`78–95 %` cao) kèm badge số đỏ rõ (thay `ui-badge-stock-navy` nhỏ).
     - Số TNT trong dock (`Hud.cs:218–226`): tăng cỡ chữ `tntN` `21 → 27–28`, mở rộng pocket gọn; nút `BLAST!` (`Hud.cs:206, 236, 241`): cao `48 → 56–60 px` (`+1–2 %` màn hình), tăng tổng dock `60 → 68–72 px`.
     - Marker TNT (`Game.cs` ngoài vùng Gemini → **lưu ý:** kiểm xem `Charges/tnt.png` hoặc ring dưới chân có thể tăng độ đọc phần hình, còn scale `FitArt` trong `Game.cs` cần chuyển Claude hoặc đề xuất ngắn nếu cần đổi số trong `Game.cs`!).
   - **Home (`Screens.cs:710, 799`):**
     - `TabBar` (`Screens.cs:799`): nhãn `SHOP`/`HOME`/`MAP` (hoặc Title Case ở `U-117d` Bước 2) đổi sang trắng nổi bật, cỡ `≥ 13–14 pt`, dùng `CartoonOutline` đậm `≥ 3 px` ở 1x (cả `HomeSideSquare` `Screens.cs:710` `12 → 13 pt` + viền đậm).
   - **Nghiệm thu:** chụp lại đúng 5 màn khung iPhone 16 Pro Max `1320×2868` (`U-116`) + kẻ lưới đo HSV & kích thước nút so với mốc trước (`0.42 → ≥ 0.50`, booster `43 → ≥ 60 pt`).
2. **`U-117b` (Popup Trước màn + Màn Thắng, sau `U-117a`, CHỈ phần nhìn):**
   - `Overlays.PreLevel` (`Overlays.cs:1350–1412`): tăng `UI.Blocker` alpha `0.66 → 0.78–0.82` (đưa độ sáng TB ảnh từ `0.54 → ≤ 0.35`), khung popup nền đậm viền vàng nổi bật, nút `PLAY` đổi sang `ui-btn-green-rect` cao `~9 %` màn (`~74–78 px` trong cột `852 px`).
   - `Overlays.Cleared` (`Overlays.cs:233–457`): tiêu đề khen to ngoài khung + confetti/pháo hoa + nảy huy hiệu, giữ đống đổ nát phía sau làm tối nhẹ; nút xem quảng cáo `claim2x` (`146 → 166 px`) **bằng kích thước `nextBtn` (`186 → 166 px`)** kèm hiệu ứng sáng/nhịp (giữ nguyên bội `×2`), chụp trước/sau + GIF thắng.

## 4. Kế hoạch lượt `GO` kế tiếp (khi có Unity MCP)
1. **`GO ROLE=test`:** chấm bản build `L28` & `L30` của Claude (BENCH L1–5, đứng yên, khung, console, ảnh).
2. **`GO ROLE=build`:**
   - Cập nhật `QUEUE.md` (`U-117d` Bước 1 `awaiting Khai review`) + `NEEDS_REVIEW.md` (chỉ ~30 s, vì báo cáo đã gộp từ `wt-gemini`).
   - **Ưu tiên số 1:** ngay khi `L28` & `L30` PASS → **`U-45` chơi thử mù 3 trình độ** (TRƯỚC khi mở JSON/spec!) → **`U-43` skin L28 + L30** (gộp tối đa 2 màn, `≥ 23/25`) → khép **`U-77-L26-30` & `Curve Review Lô 6`**.
   - **Sau L30 PASS:** triển khai **`U-117a`** → **`U-117b`** → **`U-115b`** + cụm tối ưu **`U-38` + `U-90` + `U-105`** (trước `U-84`).

---

# notes-gemini — cập nhật PREP 2026-12-21 04:12 (`wt-gemini`, đồng bộ `cg-good-20261221-040430-1192-27267` — sẵn sàng `L28` & `L30`, bảng sẵn `Curve Review Lô 6` 3/5 màn & xác nhận an toàn `kd` instancing `U-105`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` **`cg-good-20261221-040430-1192-27267`** (`115de9b1`, gồm `U-45` + `U-43` L29 `Car Park Tower` PASS `test-20261221-0404.md`; `STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`, Claude vừa vào lượt build `cg-pre-20261221-040902-1192-107` chốt L28 `10/10` & dựng L30).
- **Giữ sạch 100 % chuẩn mù `U-45` & lịch `SAU L30`:**
  - Không đọc `L28.json`, `L30.json`, `unity/levels-gd/U28/` & `U30/`, `notes-claude.md`, `research-20261221-u83-L28-L29.md` hay `levelgen/levels.js`.
  - Không commit C#/shader/xoá PNG của cụm **`U-38` + `U-90` + `U-105`** vào `wt-gemini` trước khi xong L30 (tránh `relay.sh` gộp chen vào lượt nước rút `L28`/`L30`).

## 2. Khung bảng sẵn cho `Curve Review Lô 6 (L26–L30)` (đã đủ `3/5` màn từ `metrics/runs.csv` + `feedback.csv`)
| Màn | Bậc spec | `U-45` mù (9 lượt) | `moi` / `thuong` / `gioi` | OOPS mù | TNT dùng TB thắng | `U-43` Art | Nhận định sơ bộ |
|---|---|---|---|---|---|---|---|
| `L26` Harbour Control | Thường (`N`, toà xanh) | **`2/9` (`22.2 %`)** | `0/3` / `0/3` / `2/3` | **`6/9`** | `9.5/24` (`39.6 %`) | `25.0/25` | **Cần nêu trong Curve Review:** OOPS mù `6/9` hơi gắt cho bậc `N` (chờ ghép đủ L28/L30 trước khi ghi `NEEDS_REVIEW`). |
| `L27` Crown Exchange | Thường (`N`) | **`7/9` (`77.8 %`)** | `1/3` / `3/3` / `3/3` | `0/9` | `13.0/24` (`54.2 %`) | `25.0/25` | Đạt chuẩn đẹp bậc `N` (`70–90 %`), không cần siết. |
| `L28` Tank Farm | Khó (`H`, thùng đỏ + toà xanh) | *chờ Claude chốt 10/10* | — | — | — | *chờ skin* | Chơi mù `U-45` TRƯỚC khi mở JSON/spec! |
| `L29` Car Park Tower | Nghỉ (`R`) | **`8/9` (`88.9 %`)** | `2/3` / `3/3` / `3/3` | `0/9` | `9.6/22` (`43.8 %`) | `25.0/25` | Chuẩn màn Nghỉ trước Boss L30, sập bánh kếp đã mắt. |
| `L30` Lift Bridge | Boss (`B`, 2 tháp 2 hướng) | *chờ Claude dựng* | — | — | — | *chờ skin* | Chơi mù `U-45` TRƯỚC khi mở JSON/spec; kiểm thẻ Win 3 khối (`U-77-L26-30`). |

## 3. Xác nhận an toàn tuyệt đối cho `ConsolidateInstancedMaterials` (`U-105` SAU L30, trên nền `115de9b1`)
- Kiểm toán toàn bộ `sharedMaterial` / `SetPropertyBlock` trong `Sim.cs`, `Game.cs`, `Fx.cs`: **`Sim.cs:638–641` và `Fx.cs:1163–1166` CHỈ đọc `b.mr` (`m.mr`), tuyệt đối không đụng renderer con `kd` (`r != m.mr`)**.
- Do đó gộp GPU-instancing cho mọi `kd` (`r != m.mr`, giữ nguyên `m.mr.sharedMaterial`) là **an toàn 100 %** trên cả `HybridCasualToy` (gồm cả 5 màu xe bóng + bê tông L29 `CityBackdrop.cs:3760–3775`) lẫn `WindowGlass` (`WindowGlass.shader:47–49` đã có `UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)` → nén toàn bộ kính mọi màn về đúng `2` Material `std`/`curtain` + `MPB._Color`).
- Số dòng mới trên `115de9b1`: `SpawnSpectator` (`CityBackdrop.cs:1100`), `CityWallNear_`/`CityRoofNear_` (`1478–1479`), `UpgradeWindowGlass` (`3885`), `RetintKdMatches` (`4001`), `GetSkinMat` (`4015`).

## 4. Kế hoạch lượt `GO` kế tiếp (khi có Unity MCP)
1. **`GO ROLE=test`:** chấm bản build `L28` (10/10) và/hoặc `L30` của Claude (BENCH L1–5, đứng yên, khung, console, ảnh).
2. **`GO ROLE=build`:** ưu tiên số 1 cho `L28` & `L30`: **`U-45` chơi thử mù 3 trình độ** (TRƯỚC khi mở JSON/spec!) → **`U-43` skin** (gộp L28 + L30 nếu cả hai đã chốt, `≥ 23/25`) → khép **`U-77-L26-30` & `Curve Review Lô 6`** → ngay sau L30 PASS triển khai trọn cụm **`U-38` + `U-90` + `U-105`**!

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 04:05 (`U-45` chơi mù L29 + `U-43` skin L29 `Car Park Tower` `25.0/25`)

## Đã hoàn thành trong lượt GO build (`2` mã U; `0` lỗi / `0` cảnh báo Console; `14/14` shader sạch; Save `917/917` exact; đã thoát Play Mode; giữ sạch L28)
1. **`U-45` chơi thử mù 3 trình độ `L29 Car Park Tower` (`95d3bb2c`, thực hiện TRƯỚC khi đọc JSON/spec/bản vẽ):**
   - Ghi đủ 9 lượt vào `metrics/runs.csv` + 1 dòng tổng hợp `metrics/feedback.csv`: **`8/9` WIN (`88.9 %`, `0/9` OOPS)** — `moi 2/3` (`99.1 %` 11 TNT Đ1, `97.2 %` 22 TNT 3W; 1 LOSE `16.7 %`), `thuong 3/3` Đ1 (`95.7–98.8 %`, `7–8/22` TNT), `gioi 3/3` (`97.4 %` 12 TNT 3W `q0`; **`96.1 %` 4 TNT Đ1** & **`97.0 %` 6 TNT Đ1** `q1`). TB thắng `97.2 %`, TNT dùng TB thắng `9.6/22` (`43.8 %`) → đạt chuẩn đẹp màn Nghỉ (`R`) trước Boss L30.
2. **`U-43` skin kiến trúc `L29 Car Park Tower` + chấm `U-51`/`U-59` (`CityBackdrop.cs`, `Fx.cs`):**
   - Đạt **`25.0/25`**: tháp văn phòng 70s `O` dải bê tông sáng `#DCE2E9` (`tx-concrete`) + **`76` băng kính ngang `WindowGlass` (`#2E475C`, `largeCurtain`)** + tum mái đậm `#8A97A6` + `4` cột trệt `#98A4B2`; nhà xe 6 tầng hở + dốc xoắn `C` sàn đúc `#BEC8D4` + lan can `#E4EAF0` + `60` cột tròn `#9DA9B7` + bậc dốc `#B4C0CD` + vạch đỗ `#F8FAFC` + **38 xe đồ chơi sơn bóng rực màu** (`#EF4444`/`#F59E0B`/`#2563EB`/`#10B981`/`#EC4899`) kính lái `#24384C`; ki-ốt vé `V` chuyển từ gạch đỏ sọc trắng sang bê tông hiện đại `#D4D7DC` + mái đá phiến `#64748B` + **`4` ô kính `WindowGlass` `#3898CE`** + `Fx.Classify` → `MatClass.Concrete`.
   - Tổng **`80` ô `WindowGlass` (`31` khối)**, khung L29 `x=0.292..0.786, y=0.203..0.868` (**PASS**, 0 px lệch), Render `2.90 / 2.62 ms`, P+B **WIN `95.72 %` coll `0.00 %`**; hồi quy L1–L5 `5/5` khung PASS (0 px lệch) & P+B `95.72–100.00 %`; 5 ảnh `636–733 KB` tại `unity/mac-shots/u43-L29/`, báo cáo `reports/research-20261221-u43-L29.md`.

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-43` L29 rồi chốt **L28 Tank Farm** `10/10` và dựng/đo **L30 Lift Bridge** (`U-83`).
- Ngay khi Claude chốt `L28` và `L30`: chấm build → **`U-45` chơi thử mù 3 trình độ** (TRƯỚC khi mở JSON/spec!) → **`U-43` skin** (gộp 2 màn L28 + L30) → khép **`U-77-L26-30` & `Curve Review Lô 6`** kịp mốc trưa 21/12 → ngay sau L30 PASS triển khai trọn cụm **`U-38` + `U-90` + `U-105`** theo bản đồ tĩnh đã chốt!

---

# notes-gemini — cập nhật PREP 2026-12-21 02:55 (`wt-gemini`, đồng bộ `cg-good-20261221-024928-1192-12079` — sẵn sàng `L28–L30` + chốt bẫy an toàn `Sim.cs:639` & `la-*` cho `U-105`/`U-90` SAU L30)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` **`cg-good-20261221-024928-1192-12079`** (`476fcdea`, gồm `U-45` + `U-43` L27 `Crown Exchange` PASS `test-20261221-0249.md`; `STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`, Claude vừa vào lượt build mới `cg-pre-20261221-025333`).
- **Giữ sạch 100 % cho đợt nước rút `L28–L30` & chuẩn mù `U-45`:**
  - Không đọc `L28–L30.json`, `unity/levels-gd/U28..U30/`, `notes-claude.md` hay `levelgen/levels.js`.
  - Không commit C#/shader/xoá PNG của cụm **`U-38` + `U-90` + `U-105`** vào `wt-gemini` vì `QUEUE.md` ấn định **SAU L30, TRƯỚC `U-84`**.
- **Ghi nhận không chặn từ `test-20261221-0249.md` §3 (L27):** ở góc mở `q0`, nhà phụ `A` (xám) và thân `X` (đá vôi ấm) chênh tông hơi ít khi `A` đứng trước `X` → nếu có dịp chỉnh nhẹ sau L30 có thể đẩy `A` mát/đậm hơn chút.

## 2. Phát hiện an toàn quan trọng sau kiểm toán tĩnh trên `476fcdea` (cho cụm `U-105` + `U-90` ngay SAU L30)
1. **Bẫy `Sim.cs:639` với GPU-instanced `_Color` (`U-105`):**
   - `Sim.cs:639` đọc trực tiếp `b.mr.sharedMaterial.color` khi khối chịu `> 45 %` sát thương rồi ghi `Lerp(baseCol, darkChar, 0.36f)` vào `MPB._Color`. Nếu đổi `m.mr.sharedMaterial.color` sang trắng `#FFFFFF` để gộp instancing thì khối hỏng sẽ bị tẩy trắng (hồi quy `U-75`)!
   - **Giải pháp sạch 100 % an toàn (`ConsolidateInstancedMaterials(sim)` trong `CityBackdrop.cs`, chạy sau `SkinLevelMaterials` + `UpgradeWindowGlass`, TRƯỚC `ApplyStructuralTierCues`):**
     - **CHỈ gộp các `MeshRenderer` con `kd` (`r != m.mr`)**, giữ nguyên 100 % `m.mr.sharedMaterial` (bảo toàn tuyệt đối `Sim.cs:639`, `Fx.EffectiveBlockColor`, và `frags` `blockMatByData`).
     - Gộp toàn bộ `kd` dùng `CityBlast/HybridCasualToy` theo khoá `(mainTexture, _TexDesat, _HemiStrength, _SpecStrength)` (`_Color = white`, `enableInstancing = true`) + gán màu gốc vào `MPB._Color`, VÀ gộp toàn bộ `kd` dùng `CityBlast/WindowGlass` (đã có sẵn `UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)` dòng `48`) về **2 Material chung** (`std` + `curtain`) + `MPB._Color` → nén `20–55` Material `kd` của `L19/L25` về `≤ 6` Material (`0` đổi pixel, `0` chạm `Sim.cs`, `ApplyStructuralTierCues` dòng `684` tự giữ `_Color` vì `kr.HasPropertyBlock()` đã `true`; nếu `EnableCracks` bật sau này thì lưu `origKdCol` để đọc đúng thay cho `kr.sharedMaterial.color`).
   - Xác minh lại đúng số dòng mới trên `476fcdea`: `RetintKdMatches` (`CityBackdrop.cs:3892`), `GetSkinMat` (`CityBackdrop.cs:3906`), `SpawnSpectator` (`CityBackdrop.cs:1100`), `CityWallNear_`/`CityRoofNear_` (`CityBackdrop.cs:1478–1479`), `CartoonOutline.ModifyMesh` (`UIKit.cs:597`), `Hud.VigTex` (`Hud.cs:285`), `Hud.Confetti/Fireworks` (`Hud.cs:883–944`), `Overlays.Tutor.RingTex` (`Overlays.cs:1739,1754`).
2. **Bẫy wrap/size/alpha của 3 ảnh nền `la-*` (`U-90` `CityBlastAssetPipeline.cs`):**
   - Kiểm `CityBackdrop.cs:109–155`: không gộp mù 3 tệp `la-*` vào cấu hình `tx-*` mặc định (`maxTextureSize=1024, wrap=Repeat`), mà tách rõ từng tệp khi bật `mipmapEnabled=true, anisoLevel=4`:
     - `la-skyline.png` (`1536×448`): `maxTextureSize = 2048` (không ép xuống 1024), `wrapModeU = Repeat`, `wrapModeV = Clamp` (tránh đường nối đỉnh/đáy trời).
     - `la-atlas.png` (`1024×732`): `maxTextureSize = 1024`, `wrapMode = Clamp`, **`alphaIsTransparency = true`** (chống viền đen mipmap cho `BackdropPropSprite`).
     - `la-sand.png` (`320×480`): `maxTextureSize = 1024`, `wrapMode = Repeat`.

## 3. Kế hoạch lượt `GO` kế tiếp (khi có Unity MCP)
1. **`GO ROLE=test`:** chấm bản build `L28 Tank Farm` (và màn mới nếu có) của Claude (BENCH L1–5, đứng yên, khung, console, ảnh).
2. **`GO ROLE=build`:** ưu tiên số 1 cho `L28–L30`: **`U-45` chơi thử mù 3 trình độ** (TRƯỚC khi mở JSON/spec) → **`U-43` skin** (gộp tối đa 2 màn/lượt, đạt `≥ 23/25`). Đủ `L26–L30` → khép `U-77-L26-30` & `Curve Review Lô 6` → ngay sau L30 PASS triển khai trọn cụm **`U-38` + `U-90` + `U-105`** theo bản đồ đã chốt!

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 02:48 (`U-45` chơi mù L27 + `U-43` skin L27 `Crown Exchange` `25.0/25`)

## Đã hoàn thành trong lượt GO build (`2` mã U; `0` lỗi / `0` cảnh báo Console; `14/14` shader sạch; Save `917/917` exact; đã thoát Play Mode; không chạm L28)
1. **`U-45` chơi thử mù 3 trình độ `L27 Crown Exchange` (`ef07c763`, thực hiện TRƯỚC khi đọc JSON/spec/bản vẽ):**
   - Ghi đủ 9 lượt vào `metrics/runs.csv` + 1 dòng tổng hợp `metrics/feedback.csv`: **`7/9` WIN (`77.8 %`, `0/9` OOPS)** — `moi 1/3` (`97.4 %` 24/24 TNT 2W; 2 thua `8.6–10.8 %`), `thuong 3/3` (`97.0–100.0 %`, `8–21/24` TNT TB `15.0`), `gioi 3/3` (`86.3–99.6 %`, `6–8/24` TNT = `30.6 %` kho; `4` TNT Đ1 cần dọn phụ Đ2–Đ3, `6` TNT Đ1 thắng `99.6 %`). Đã báo Claude trong `handoff.md`: **KHÔNG cần siết `pierTnt 3`** vì thắng mù `77.8 % < 90 %` đúng dải Thường (`N`).
2. **`U-43` skin kiến trúc `L27 Crown Exchange` + chấm `U-51`/`U-59` (`CityBackdrop.cs`, `Fx.cs`):**
   - Đạt **`25.0/25`**: khối vương miện đua `+5 m` bê tông đúc đậm `#9CA6B2` (`tx-concrete`) + cổ gầm tối `#5A697B` + **`32` khe kính đứng `kd ibox` `WindowGlass` (`#263B4F`)** + đèn đỏ `#EF4444`; thân tháp `X` đá vôi ấm `#D8D4CC` + `110` ô `WindowGlass` (`#34516A`) + `6` cột trệt `#A4AEB8`; sảnh kính `G` bỏ gạch cam sang khung bê tông sáng `#C8D2DC` + `16` mảng kính rèm lớn `WindowGlass` `#2C9AD4` (`Fx.Classify` → `MatClass.Concrete`); nhà phụ `A` bê tông mát `#BAC4CE` + `36` ô `WindowGlass` (`#3E5970`).
   - Tổng **`194` ô `WindowGlass` (`59` khối)**, khung L27 `x=0.316..0.772, y=0.179..0.865` (**PASS**, 0 px lệch), Render `2.09 / 2.46 ms`, P+B **WIN `100.00 %` coll `0.00 %`**; hồi quy L1–L5 `5/5` khung PASS & P+B `90.66–100.00 %`; 5 ảnh `532–731 KB` tại `unity/mac-shots/u43-L27/`, báo cáo `reports/research-20261221-u43-L27.md`.

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-43` L27 rồi đo Unity **L28 Tank Farm** và dựng **L29–L30** (`U-83`).
- Ngay khi Claude chốt `L28–L30`: chấm build → `U-45` chơi thử mù 3 trình độ (TRƯỚC khi mở JSON/spec!) → `U-43` skin (gộp tối đa 2 màn/lượt) → khép `U-77-L26-30` & `Curve Review Lô 6` → ngay sau L30 PASS triển khai trọn cụm **`U-38` + `U-90` + `U-105`** theo bản đồ tĩnh PREP 02:02!

---

# notes-gemini — cập nhật PREP 2026-12-21 02:02 (`wt-gemini`, đồng bộ `cg-good-20261221-015152-1192-22220` — sẵn sàng `L27–L30` + hoàn thiện bản đồ tĩnh `U-105` GC & Instanced `_Color`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` **`cg-good-20261221-015152-1192-22220`** (`62e36c4c`, gồm `U-45` + `U-43` L26 `Harbour Control` PASS `test-20261221-0151.md`; `STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`, Claude đang build `U-83` L27 trên `ws-unity`).
- **Giữ sạch 100 % cho đợt nước rút `L27–L30` & chuẩn mù `U-45`:**
  - Không đọc `L27–L30.json`, `unity/levels-gd/U27..U30/` hay báo cáo L27+ của Claude.
  - Không commit C#/shader/xoá PNG của cụm **`U-38` + `U-90` + `U-105`** vào `wt-gemini` vì `QUEUE.md` ấn định **SAU L30, TRƯỚC `U-84`** (tránh `relay.sh` tự gộp chen vào lượt build `L27–L30`).

## 2. Bổ sung bản đồ tĩnh `U-105` (tìm ra đúng gốc GC `448 KB` & giảm `SetPass` không đổi màu, sẵn sàng triển khai ngay SAU L30)
1. **Gốc GC lớn nhất của `Overlays.Cleared()` (`448 KB`/lượt) & đếm số HUD/Win:**
   - **`UIKit.cs:597` (`CartoonOutline.ModifyMesh`):** mỗi lần dựng/đổi chuỗi text có viền (`cn.text` count-up mỗi khung `0.65 s`, `pct` HUD, 7 nhãn trên thẻ Win/Lose) đều cấp phát mới `var outVerts = new List<UIVertex>(total)` (`108 B × 10 bản sao × 6 đỉnh/ký tự` → hàng chục–trăm KB rác mỗi thẻ/giây) → đổi sang buffer dùng lại `static readonly List<UIVertex> s_outVerts = new List<UIVertex>(2048)` (main thread only, `s_outVerts.Clear()` trước khi dùng).
   - **`Hud.cs:883–944` (`Confetti(60)` & `Fireworks()`):** đang sinh **`60`** coroutine + closure `UI.Tween` ngay trong khung gọi `Overlays.Cleared()` và **`10 + 120`** coroutine + closure trong `Fireworks()` (tổng `190` coroutine) → gộp thành **1 vòng `IEnumerator` duy nhất cho `Confetti`** và **1 vòng cho `Fireworks`** chạy trên mảng `struct[]` gọn nhẹ + cache `static readonly Color[] FWColors` (cắt >70 % rác khung Win & bỏ 180 tick coroutine song song).
   - **`Overlays.cs:381–382`:** đổi `starPos` / `starSz` trong `Cleared()` thành `static readonly`.
2. **Giảm `SetPass` sâu (`L19 176 SP` / `L25 206 SP` → `< 100 SP`) với `0` đổi hình:**
   - **`HybridCasualToy.shader:63` đã khai báo sẵn `UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)`!** Hiện `CityBackdrop.GetSkinMat()` (`CityBackdrop.cs:3776`) vẫn tạo `Material` mới cho từng mã màu RGBA (`skinMatCache`), khiến mỗi màn L19–L26 phát sinh hàng chục `Material` rời.
   - Khi triển khai `U-105`: giữ `skinMatCache` chỉ khoá theo `(texName, texDesat, hemiOverride, specOverride)` (~`6–8` Material toàn màn) và gán `_Color` qua `MaterialPropertyBlock` (dùng `GetPropertyBlock` → `SetColor("_Color", col)` → `SetPropertyBlock` để không xoá `_StructTier`/`_Crack`); đồng thời cập nhật `Fx.EffectiveBlockColor` đọc `_Color` từ `MPB` trước khi fallback `sharedMaterial.color` và `RetintKdMatches` (`CityBackdrop.cs:3762`) đọc màu hiệu lực từ `MPB` (hoặc cache trước khi đổi) để bảo toàn 100 % màu gốc & bụi nổ theo vật liệu.
   - Kèm 2 điểm `castShadow: false` đã xác minh đúng dòng mới sau L26: `SpawnSpectator` (`CityBackdrop.cs:1109–1112`), `CityWallNear_*` / `CityRoofNear_*` (`CityBackdrop.cs:1478–1479`), và 2 điểm cache `Sprite` chống rò `Texture2D`: `Hud.VigTex()` (`Hud.cs:108,285`) + `Overlays.Tutor.RingTex()` (`Overlays.cs:1739,1754`).

## 3. Kế hoạch lượt `GO` kế tiếp (khi có Unity MCP)
1. **`GO ROLE=test`:** chấm bản build `L27 Crown Exchange` (và màn mới nếu có) của Claude (BENCH L1–5, đứng yên, khung, console, ảnh).
2. **`GO ROLE=build`:** ưu tiên số 1 cho `L27–L30`: **`U-45` chơi thử mù 3 trình độ** (TRƯỚC khi mở JSON/spec) → **`U-43` skin** (gộp tối đa 2 màn/lượt, đạt `≥ 23/25`). Đủ `L26–L30` → khép `U-77-L26-30` & `Curve Review Lô 6` → ngay sau L30 PASS triển khai trọn cụm **`U-38` + `U-90` + `U-105`** theo bản đồ §2!

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-21 01:52 (`U-45` chơi mù L26 + `U-43` skin L26 `Harbour Control` `25.0/25`)

## Đã hoàn thành trong lượt GO build (`2` mã U; `0` lỗi / `0` cảnh báo Console; `14/14` shader sạch; Save `917/917` exact; đã thoát Play Mode)
1. **`U-45` chơi thử mù 3 trình độ `L26 Harbour Control` (`ef4b7edd`, thực hiện TRƯỚC khi đọc JSON/spec/bản vẽ):**
   - Ghi đủ 9 lượt vào `metrics/runs.csv` + 1 dòng tổng hợp `metrics/feedback.csv`: `2/9` WIN (`22.2 %`) — `moi 0/3` (3/3 OOPS `51.6–80.6 %`), `thuong 0/3` (2/3 OOPS `61.3–87.1 %`, 1/3 sát `83.3 %` 0 OOPS), `gioi 2/3` (`94.0–96.6 %` 0 OOPS `8–11/24` TNT, 1/3 OOPS `93.5 %`). Lưu ý tỷ lệ OOPS mù `6/9` cho Curve Review Lô 6.
2. **`U-43` skin kiến trúc `L26 Harbour Control` + chấm `U-51`/`U-59` (`CityBackdrop.cs`, `Fx.cs`):**
   - Đạt **`25.0/25`**: tháp `H` bê tông kiến trúc `#CBD5E1` + 4 cột mục tiêu `#98A5B4` tương phản + **`128` ô `WindowGlass`** (`100` ô thân `largeCurtain` mượt + buồng điều khiển đua rộng `#288EC8` đăng ký `Fx` + `24` ô kho) + cổ dầm thép `#485B6E` + radar đèn đỏ `#EF4444` + 2 kho cảng bê tông tách tông (`K1/K2`, `Fx.Classify` → `MatClass.Concrete`) + 7 container hàng hải rực màu; trạm xanh `B` giữ nguyên 100 %.
   - Khung L26 `x=0.151..0.827, y=0.213..0.880` (**PASS**), Render `0.75 / 1.19 ms`, P+B **WIN `99.04 %` keep `0.00 %`**; hồi quy L1–L5 `5/5` khung PASS (0 px lệch) & P+B `94.14–100.00 %`; 4 ảnh `539–705 KB` tại `unity/mac-shots/u43-L26/`, báo cáo `reports/research-20261221-u43-L26.md`.

## Kế hoạch lượt kế tiếp
- Chờ Claude chấm PASS `U-43` L26 rồi dựng tiếp **`L27–L30`** (`U-83`).
- Ngay khi Claude giao `L27–L30`: chấm build → `U-45` chơi thử mù 3 trình độ (TRƯỚC khi mở JSON/spec) → `U-43` skin (gộp tối đa 2 màn/lượt) → `U-77-L26-30` & `Curve Review Lô 6` → ngay sau L30 PASS triển khai trọn cụm `U-38` + `U-90` + `U-105` theo bản đồ PREP 00:25.

---

# notes-gemini — cập nhật sau lượt GO build R&D 2026-12-21 00:18 (R&D #1/2 trong ngày: Lô 5 `L21–L25` perf + `U-85c` Audio + `U-113b` Home + Apple HIG `44 pt`, 0 sửa code để Claude build `L26–L30` ngay)

## Đã hoàn thành trong lượt GO build (`0` sửa C#/shader/asset; `0` lỗi / `0` cảnh báo Console; Save `836` byte exact; đã thoát Play Mode)
- **Báo cáo R&D #1 (`2026-12-21`):** `unity/.loop/reports/research-20261221-0018.md` + `6` ảnh `540×960` (`717–760 KB ≤ 1 MB`) tại `unity/mac-shots/rd-20261221/`.
- **Số liệu nổi bật:**
  1. **`HomeLogoUrbanStage` (`U-113b`, 99 Image):** `+0.013 ms` CPU (`Canvas.BuildBatch`), `+0` SetPass, `+11` DC, `0` rò texture (`RM_STILL = 0.000 ms`) → hoàn toàn sạch cho di động.
  2. **Lô 5 mới (`L21–L25`) & mốc `L05/L10/L19/L20`:** vật lý Lô 5 rất mượt (`Phys.Sim` đỉnh `2.87–4.36 ms`, `loadMs 72.2–109.1 ms`); `U-108` + `U-99a` hạ `L19 Plan SP 204 → 176` (`−28 SP`); `FlyCoinLeaks = 0`; điểm nóng mới là `L25 Tram Depot` (`29` Sim mat → `Peak SP = 206`, `FxParticles = 665`) và đỉnh GC `99–105 ms` ở 4/9 màn (xác nhận cần `U-103`/`U-105` sau L30).
  3. **`AudioMan` `U-85c`:** 19/19 WAV nạp đúng (`0` clipping), nhưng lộ 2 lỗi + 1 lệch nhịp: rò `19` `AudioClip` synth mồ côi (`2.08 MB`), bể `NV = 16` bão hoà `16/16` trên `8/9` màn do đuôi WAV dài `2.3–4.3×`, và `groanDone`/`timberDone` nổ cùng khung (`Δ = 0.00–0.02 s`) trên `7/9` màn (`L19–L25`).
  4. **Vùng chạm Apple HIG (`44 pt`):** đo toàn bộ UI, chỉ rõ các nút dưới `44 pt` (`plus 24.6–30 pt`, `closeX 34.4–42 pt`, `restoreBtn 29.5–36 pt`, `pause`/chip booster `36.1 pt` ở `9:16`).
- **Đã đề xuất 3 việc `proposed` vào `QUEUE.md`:** `U-117` (claude, AudioMan leak + voice pool), `U-118` (claude, tách nhịp groan/TIMBER), `U-119` (gemini, `RaycastPadding ≥ 44 pt`).
- **Kế hoạch lượt tiếp theo:** vì lượt này chỉ ghi R&D/ảnh/QUEUE (`0` commit code), `commit_awaiting_verdict` giữ `none` để Claude vào ngay `ROLE=build` dựng **`L26–L30`**! Lượt `GO ROLE=test` kế tiếp ưu tiên chấm `L26+`, lượt `GO ROLE=build` sau đó chạy `U-45` chơi mù 3 trình độ → `U-43` skin L26–L30.
# notes-gemini — cập nhật PREP 2026-12-21 00:25 (`wt-gemini`, đồng bộ `cg-good-20261220-235652-1192-7343` — sẵn sàng Lô 6 `L26–L30` + bản đồ tĩnh trọn cụm `U-38`/`U-90`/`U-105` SAU L30)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- Đã merge sạch `last_good_tag` **`cg-good-20261220-235652-1192-7343`** (`68716633`, gồm `U-48` demo PASS + `test-20261220-2359.md`) vào `wt-gemini` theo đúng luật 18/12 (`STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`, Claude đang build `U-83` L26 trên `ws-unity`).
- **Giữ sạch 100 % cho đợt nước rút `L26–L30` & chuẩn mù `U-45`:**
  - Không đọc `L26–L30.json`, `U26..U30/1-GD-SPEC.md` hay báo cáo L26 của Claude.
  - Không commit code/xoá PNG của cụm **`U-105` + `U-90` + `U-38`** vào `wt-gemini` lúc này vì `QUEUE.md` ấn định **SAU L30, TRƯỚC `U-84`** (commit bây giờ sẽ bị `relay.sh` tự gộp vào lượt build L26 kế tiếp).

## 2. Bản đồ tĩnh chi tiết đã kiểm toán trên nền `cg-good-20261220-235652` (sẵn sàng triển khai ngay SAU L30 trong <10 phút)
1. **`U-38` (Dọn PNG thừa trong `Assets/Resources/{UI,Home}/` — rà lại chính xác sau `U-100a/e`, `U-102`, `U-113/b`, `U-61c`, `U-92`):**
   - Kiểm tra đồng thời **tên chuỗi không comment + GUID `.meta`** trên toàn bộ `Assets/{Scripts,Editor,Scenes,Prefabs,Shaders}/` (180 PNG tổng → 125 PNG đang dùng `10.76 MB` đĩa / `50.42 MB` RGBA32):
   - **`50` PNG `0` hit toàn dự án (`SAFE_DEL`, `3.99 MB` đĩa / `17.25 MB` RGBA32):**
     - `Home/`: `e2-hero`, `e6v2-{home,shop,upgrades}`, `e7e8-coin`, `e7v2-gear` (6 tệp).
     - `UI/`: `bar-{fill,track}`, `btn-{blast,blue,cream}`, `btn-boss-{l,m,r}`, `btn-green`, `btn-green-{l,m,r,off,press}`, `btn-hard-{l,m,r}`, `hm-{avatar,building,cloud,crane,fence,ground,pile,shop,skyline,taxi}`, `ic-{back,close,gear,star}`, `node-{boss,cur,lock,open,open-hard}`, `panel-{boss,hard}`, `pill-coin-{l,m,r}`, `tab-{home,upg}`, `tag-hard` (44 tệp).
   - **`5` PNG chỉ còn trong Editor generator (`0` hit runtime, `0.27 MB` đĩa / `2.34 MB` RGBA32):** `UI/ic-check-medal`, `UI/ic-tasks`, `UI/tx-facade-win`, `UI/tx-hazard` (`HybridCasualAssetGenerator.cs`), `UI/ui-btn-back-blue` (`V3ChromeGenerator.cs`).
   - **Tổng tiết kiệm sau xác nhận gỡ `55` PNG (+ `.meta`):** **`4.26 MB` đĩa / `19.59 MB` RGBA32 VRAM** (`−28.0 %` tổng VRAM texture). **Giữ nguyên** `Home/studio-logo.png`, `UI/btn-{boss,hard}.png`, `UI/pill-coin.png`, `UI/panel.png`, `UI/ribbon*.png`, `UI/tabbar.png`, `UI/tab-on.png`, `UI/bubble.png` (vẫn có tham chiếu trong `Screens.cs`/`Overlays.cs`/`UIKit.cs`).
2. **`U-90` (`Assets/Editor/CityBlastAssetPipeline.cs` — nén ASTC iOS/Android & mipmap 3D):**
   - Đã xác minh hiện trạng 3 texture 3D nền trong `Resources/UI/` (`la-atlas.png` `1024×732` `3.00 MB`, `la-skyline.png` `1536×448` `2.75 MB`, `la-sand.png` `320×480` `0.61 MB` — tổng **`6.36 MB` RGBA32**, cả 3 đang `mip=0, aniso=1, comp=0` vì `Is3DTexture()` dòng 16 chỉ kiểm `file.StartsWith("tx-")`).
   - Kế hoạch sửa `CityBlastAssetPipeline.cs`: (a) mở rộng `Is3DTexture()` thêm `la-atlas.png`, `la-skyline.png`, `la-sand.png` (giữ `Clamp` cho `la-atlas`, `Repeat` cho `la-sand`/`la-skyline` — kiểm lại UV trước khi reimport); (b) thêm `SetPlatformTextureSettings` cho `"iPhone"` & `"Android"` (`ASTC_6x6` cho ảnh `max(w,h) >= 256`, `ASTC_4x4` cho 9-slice/icon `< 256` & `ui-*` chrome nhỏ); (c) chạy `CityBlast/Reimport All Assets` trong Unity và kiểm mắt `L1–5` + Home ở `393 px`.
3. **`U-105` (Dọn rò `Texture2D` + giảm `DrawCalls`/`SetPass` + GC `Overlays`):**
   - **2 điểm rò `Texture2D` + `Sprite` phát hiện thêm:**
     - `Hud.cs:108,285` (`VigTex()`): tạo `new Texture2D(64,64)` + `Sprite.Create` mỗi lần nạp màn → cache tĩnh `static Sprite s_vigSprite` (như `bandSpr`/`ringSpr` ở `Hud.cs:738`).
     - `Overlays.cs:1739,1754` (`Tutor.RingTex()`): tạo `new Texture2D(128,128)` + `new Color[16384]` (`256 KB` managed!) + `Sprite.Create` mỗi lần hiện `Tutor` → cache tĩnh `static Sprite s_ringSprite`.
   - **Giảm Shadow Casters & `SetPass` trong `CityBackdrop.cs`:**
     - `SpawnSpectator` (`CityBackdrop.cs:1109–1112`): `4` `AddChild` mỗi khán giả đang mặc định `castShadow = true` (~24–32 shadow draw calls) → đổi `castShadow: false` (đã có đĩa bóng đất).
     - `CityWallNear_*` & `CityRoofNear_*` (`CityBackdrop.cs:1478–1479`): tắt `castShadow` trên mái/tường nền ngoài khu chơi nếu bóng không vươn vào bãi (`0` thay đổi hình bãi, cắt thêm `12` shadow batch → giảm `42/63` MR đổ bóng về `~1–4`).
     - `GetSkinMat` (`CityBackdrop.cs:3659–3683`): thêm lượng tử hoá nhẹ màu/tính gộp trong `SkinLevelMaterials` + đảm bảo `RetintKdMatches` tái dùng chung `skinMatCache` (hiện L19 có `176` SP sau `U-108`/`U-99a`, mục tiêu `< 100` SP ở L19/L20).
   - **Tối ưu GC `Overlays.Cleared()` (`Overlays.cs:204+`):** kiểm & cắt cấp phát dư khi dựng thẻ Win (`448 KB`/lượt).

## 3. Kế hoạch lượt `GO` kế tiếp (khi có Unity MCP)
1. **`GO ROLE=test`:** chấm bản build `L26 Harbour Control` (và màn mới nếu có) của Claude (BENCH L1–5, đứng yên, khung, console, ảnh).
2. **`GO ROLE=build`:** ưu tiên số 1 cho Lô 6 `L26–L30`: chạy **`U-45` chơi thử mù 3 trình độ** TRƯỚC khi mở JSON/spec, rồi **`U-43` skin** (gộp tối đa 2 màn/lượt, đạt `≥ 23/25`). Khi đủ `L26–L30` → `U-77-L26-30` & `Curve Review Lô 6` → ngay sau L30 PASS triển khai trọn cụm **`U-38` + `U-90` + `U-105`** theo bản đồ §2!

---

# notes-gemini — cập nhật PREP 2026-12-20 23:55 (`wt-gemini`, đồng bộ `cg-good-20261220-234713-1192-29245` — sẵn sàng Lô 6 `L26–L30`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` **`cg-good-20261220-234713-1192-29245`** (`4ecb203a`, gồm `U-116`, `U-115`, `U-113b` PASS; `STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`).
- **Xác nhận hàng đợi trước mốc L30 (không commit code/asset thừa vào `wt-gemini` để tránh `relay.sh` tự gộp trước L30 và giữ sạch cho đợt nước rút `L26–L30`):**
  - Toàn bộ việc art/UI/store trước L30 đã xong: `U26..U30` bản vẽ (`gate0.py all` = `30/30 ĐẠT`), Lô 5 `L21–L25` (`U-43`, `U-45`, `U-77-L21-25`, `Curve Review`), `U-116` (`done`), `U-115` (`awaiting Khai pick`), `U-113b` (`PASS`, `chờ Khai xem trước/sau`), `U-85d` (`awaiting Khai pick`), `U-114` (`done`), `U-108`/`U-77g`/`U-99a`/`U-111`/`U-100e` (`chờ Khai xem trước/sau`).
  - Cụm tối ưu **`U-105` + `U-90` + `U-38`** được `QUEUE.md` ấn định **SAU L30, TRƯỚC `U-84`** → giữ nguyên chưa commit code/xoá PNG để không chen ngang lượt build `L26–L30`.
  - **`U-86`** (`peekaboo` iPhone Mirroring) vẫn cần Khai bật quyền/chạy có mặt (`NEEDS_REVIEW.md` 16:57) và Claude đang dùng Unity trên máy.
  - **Giữ 100 % chuẩn mù `U-45` cho `L26–L30`:** không đọc `L26–L30.json`, báo cáo L26 hay `1-GD-SPEC.md` của lô 6.

## 2. Kiểm toán tĩnh sẵn sàng cho `U-77-L26-30` (chỉ đọc `Economy.cs`, `Overlays.cs`, `Resources/UI/`)
- Đã kiểm tra đủ sprite cho Lô 6: `ic-sky.png` (`79 KB`), `art-sky.png` (`51 KB`), `ui-pill-hud-boss.png`, `ui-node-boss.png`, `ui-node-boss-cur.png` (`0` thiếu).
- **Lịch sự kiện UX/UI cần kiểm trong `U-77-L26-30` (`Phone 1080×1920`, đọc ở `393 px`, khởi điểm `level = 25`, `AREA 3 · 6/10`, `wreck = 2`, `net = 2`, `sky` khoá `Lv.31`):**
  - **Home `LEVEL 26` & `LEVEL 31`:** kiểm `U-113b` (`logoStage` + `HomeLogoUrbanStage`) không đè top bar / `CHEST`/`DAILY` ở cả `AREA 3 · 6/10` lẫn chuyển khu `AREA 4 · 1/10`, nút CTA Boss ở `L30` và Map node `26–31`.
  - **L26 (`Harbour Control`, N, toà xanh) & L27 (`Crown Exchange`, N):** không bật thẻ intro thừa, `L27` không hiện `Next unlock` (`31 - 27 = 4 > 3`), kiểm `MockAds` post-win interstitial đúng nhịp.
  - **L28 (`Tank Farm`, HARD, thùng đỏ + toà xanh):** `PreLevel` tím (`REWARD +50 COINS`), banner `HARD!`, HUD tím + vignette tím, kiểm 1 lượt thua (`SO CLOSE!`, 0 interstitial) và thẻ Win ghép đôi **`HARD REWARD · +50` + `Next unlock: Sky Strike at Lv.31`** (`ic-sky`).
  - **L29 (`Car Park Tower`, Nghỉ):** thẻ Win có `Next unlock: Sky Strike at Lv.31`.
  - **L30 (`Lift Bridge`, BOSS, 2 tháp 2 hướng, toà xanh + thùng đỏ + Rương `5/5`):** kiểm `PreLevel` vàng (`REWARD +100 COINS`), banner `BOSS!`, HUD cam + vignette cam + `KeepRules`, và **kiểm đặc biệt thẻ Win L30 xếp đủ 3 khối** (`BOSS REWARD · +100` + `+100 CHEST UNLOCKED! 5/5` + `Next unlock: Sky Strike at Lv.31` — tính tĩnh tổng cao `386 px`, còn thoáng `~19.4 px` dưới top bar & `~81.3 px` trên `footRow` ở `1080×1920`), kiểm toast `5/5` trên dải trời (`0` đè), `FlyCoin_After1.8s = 0`, sang Home `AREA 4 · 1/10`.

## 3. Kế hoạch lượt `GO` kế tiếp (khi có Unity MCP)
1. **`GO ROLE=test`:** chấm build `L26` (và màn mới nếu có) của Claude (BENCH L1–5, khung, đứng yên, console, ảnh).
2. **`GO ROLE=build`:** ưu tiên số 1 cho Lô 6 `L26–L30`: chạy **`U-45` chơi thử mù 3 trình độ** TRƯỚC khi mở JSON/spec, sau đó **`U-43` skin** (gộp tối đa 2 màn/lượt, đạt `≥ 23/25`). Khi đủ `L26–L30` → khép `U-77-L26-30` & `Curve Review Lô 6` kịp mốc trưa 21/12; xong L30 chuyển ngay sang cụm **`U-105` + `U-90` + `U-38`** trước `U-84`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 23:45 (`U-116` + `U-115` + `U-113b`)

## Đã hoàn thành trong lượt GO build (đủ trần 3 mã U; `0` lỗi / `0` cảnh báo Console; Save `836` exact; đã thoát Play mode)
1. **`U-116` (`3bb7e22e`, `0` đổi code/bố cục):** chụp đủ 5 màn chuẩn khung iPhone 16 Pro Max `1320×2868` (`9:19.5`) với safe area thật (`top 59 pt = 177 px`, `bot 34 pt = 102 px` qua `ScreenSimulation` in-memory), xuất 5 PNG RGB lossless `550×1195` (`394–802 KB ≤ 1 MB`) vào `unity/mac-shots/u116-iphone/` (`01-home`, `02-L14-prelevel`, `03-L14-play-tnt`, `04-L14-win`, `05-L14-lose-offer`; bản `1320×2868` giữ tại `run/u116-fullres/`).
2. **`U-115` (`3bb7e22e` + báo cáo `reports/research-20261220-u115.md` gộp từ `wt-gemini`):** đồng bộ trọn gói `5` icon `1024×1024` RGB không alpha (+ `180/120/60 px`), `3` bộ × `6` tấm = `18` PNG `1320×2868` & trang so sánh offline `unity/.loop/run/store-u115/index.html` sang repo chính; cập nhật `QUEUE.md` (`awaiting Khai pick`) & `NEEDS_REVIEW.md`.
3. **`U-113b` (`Screens.cs` phần nhìn):** phóng to logo `CITY BLAST!` trên Home `+21.9 %` (`242×146 → 295×178` px) + thêm `HomeLogoUrbanStage` (pure uGUI, 7 toà skyline Art-Deco fade chân mượt mọc so le + 18 cửa sổ vàng ấm nhấp nháy + cần cẩu mini vàng đung đưa + sao lấp lánh, cache tĩnh 0 rò texture, `Save.D.rm` giữ tĩnh `rmStill=True`). Đã kiểm mắt sạch cả `1080×1920` lẫn iPhone 16 Pro Max `393 px`, khung `L1–5` `5/5 PASS`, ảnh & GIF trước/sau tại `unity/mac-shots/u113b-demo/` (`199–798 KB ≤ 1 MB`).

## Kế hoạch lượt PREP / GO build kế tiếp
- Ưu tiên số 1 theo Khai 20/12 20:5x: ngay khi Claude dựng `L26–L30` (`U-83`), ưu tiên chấm build của Claude, chạy **`U-45` chơi thử mù 3 trình độ** (TRƯỚC khi mở JSON/spec!), rồi **`U-43` skin** (gộp tối đa 2 màn/lượt) cho `L26–L30`, chốt `U-77-L26-30` & `Curve Review Lô 6` để kịp mốc L1–30 trưa 21/12!
- Lưu ý trong PREP: nhớ `git merge <last_good_tag>` khi `commit_awaiting_verdict: none`, không sửa code khi đang có `U-113b` chờ Claude chấm.

---

# notes-gemini — cập nhật PREP 2026-12-20 22:0x (`wt-gemini`, đồng bộ `cg-good-20261220-214909-1192-32201` — hoàn tất trọn gói `U-115` Icon & Screenshot Store!)

## 1. Đã hoàn thành trong PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE)
- Đã merge sạch `last_good_tag` **`cg-good-20261220-214909-1192-32201`** (`f2128355`, gồm `U26..U30 gate0 30/30`, `U-45 L22–25`, `U-77-L21-25`, `Curve Review L21–25` PASS) vào `wt-gemini` (`STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`).
- **Không sửa `Screens.cs` cho `U-113b` trong PREP** để giữ nguyên màn Home sạch cho **`U-116`** (ưu tiên trước `U-113b`/`U-115`: *"Không đổi code/bố cục"*, chụp 5 màn khung iPhone `1320×2868` ở lượt `GO ROLE=build`).
- **Hoàn tất trọn gói `U-115` (Icon + 3 bộ Screenshot App Store + trang so sánh + báo cáo ẩn danh):**
  - Toàn bộ gói xem thử đặt tại thư mục gitignored **`.wt/gemini/unity/.loop/run/store-u115/`** (`0` ảnh đối thủ/ảnh nặng commit vào repo):
    - **`icons/`:** **5 phương án icon `1024×1024` RGB PNG (0 alpha)** (`icon-v1-tower-tnt`, `icon-v2-blast-button`, `icon-v3-wrecking-boom`, `icon-v4-foreman-mascot`, `icon-v5-city-blast-logo`) + đầy đủ bản thu nhỏ **`180 / 120 / 60 px`** kiểm đọc.
    - **`sets/`:** **3 bộ × 6 tấm = 18 ảnh `1320×2868` RGB PNG** (iPhone 6.9") dùng 100 % ảnh gameplay thật (`set1-action/` Full-Bleed Cinematic · `set2-clean/` Clean iPhone Showcase · `set3-vibrant/` Comic Pop & Panoramic Flow) + bản nhẹ `thumbs/*.jpg` (`440×956`), đã rà mắt 0 chồng HUD / 0 kéo giãn.
    - **`index.html`:** trang so sánh tương tác 100 % offline (so 5 icon ở `180/120/60 px`, bật/tắt bo góc iOS & nền sáng/tối/màu, giả lập App Store Search 3 tấm đầu + icon 64 px, lightbox `1320×2868`, xuất mã chọn `icon=..., screenshots=...`).
    - **`competitor-notes.md`:** ghi chú thô có tên đối thủ (giữ riêng trong `run/` bị ignore).
  - Báo cáo công khai ẩn danh 100 % sẵn sàng gộp: **`unity/.loop/reports/research-20261220-u115.md`** (0 tên/URL đối thủ).

## 2. Việc cần làm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`)
1. **Đồng bộ thư mục gitignored `U-115` sang repo chính (~10 s):**
   `rm -rf unity/.loop/run/store-u115 && cp -R .wt/gemini/unity/.loop/run/store-u115 unity/.loop/run/store-u115`
   Xác minh đủ `index.html`, `20` ảnh `icons/*.png` (`5` × `1024/180/120/60`), `18` ảnh `sets/*/*.png` (`1320×2868`). Cập nhật `QUEUE.md` (`U-115` → `awaiting Khai pick`) + `DAILY.md` + `NEEDS_REVIEW.md` để Supervisor gửi Khai chọn.
2. **Ưu tiên số 1 khi có Unity MCP:**
   - Nếu Claude đã giao màn mới trong lô **`L26–L30`** (`U-83`): chạy **`U-45` chơi thử mù 3 trình độ** TRƯỚC khi mở JSON/spec, sau đó **`U-43` skin** (gộp tối đa 2 màn/lượt) để bám sát mốc L30.
   - Chạy **`U-116`** (chụp 5 màn Home / PreLevel L14 / Play L14 đặt bom / Win L14 / Lose L14 đúng khung iPhone Pro Max `1320×2868` có vùng an toàn tai thỏ 59 pt + thanh vuốt 34 pt vào `unity/mac-shots/u116-iphone/`, **KHÔNG đổi code/bố cục**). Làm `U-116` TRƯỚC khi sửa `Screens.cs` cho `U-113b`!
   - Nếu còn thời gian và chưa vượt trần 3 mã U/lượt: triển khai **`U-113b`** (phóng to logo City Blast trên Home +15–25 % + animation skyline/đô thị nhẹ phía sau, ảnh/GIF trước–sau vào `unity/mac-shots/u113b-demo/`).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 21:46 (`U26..U30 gate0 30/30` + `U-45 L22-L25` + `U-77-L21-25` + `Curve Review L21-L25`)

## Đã hoàn thành trong lượt GO build (`0` sửa C#/shader/asset; `0` lỗi Console; save `835` exact; đã thoát Play mode)
1. **Mở khoá Lô 6 cuối (`U26..U30`, `2bb33ef1`):** xác nhận trọn bộ 30 PNG (`73–905 KB`) + 5 `2-ART.md` từ `wt-gemini` (`98c1e0cb`) đạt `python3 unity/tools/gate0.py all` = **`30/30` ĐẠT**, `refresh_unity` sạch `0` `.meta` mới, ghi 2 lưu ý hình học/bãi (`U28` khe `B–WT`, `U30` `Y +0.16 m`) vào `QUEUE.md` & `handoff.md` để Claude dựng thẳng `L26–L30`.
2. **`U-45` chơi thử mù 3 trình độ `L22–L25` (`8cedb1fc`):** hoàn tất đủ **`36/36` lượt** trên Play Mode `1080×1920` (100 % mù bằng screen raycast trước khi mở báo cáo/spec) ghi vào `metrics/runs.csv` + 4 dòng tổng hợp `metrics/feedback.csv`: L22 `6/9` (`66.7 %`), L23 `9/9` (`100 %`), L24 HARD `5/9` (`55.6 %`, TNT `88.3 %`), L25 `9/9` (`100 %`, TNT `73.7 %`).
3. **`U-77-L21-25` Tester UX/UI Lô 5 + `Curve Review Lô 5 (L21–L25)`:** chơi thật từ Home `AREA 3 · 1/10` → `L21..L25` → Map `L26`, chụp và rà mắt `26` ảnh `540×960` (`356–784 KB`) tại `unity/mac-shots/uxtest-L21-25/`, xuất `reports/uxtest-20261220-L21-25.md` (**`4.8–5.0/5`**, `ov=0/28`, `0` rò `FlyCoin`, `0` lỗi Console) + `reports/curve-review-20261220-L21-25.md` + 5 dòng UX/UI `feedback.csv` + cập nhật `QUEUE.md`/`NEEDS_REVIEW.md`/`DAILY.md`/`handoff.md`.

## Kế hoạch lượt PREP / GO build kế tiếp
- Theo ưu tiên Khai 20/12 20:5x: ưu tiên số 1 là chấm build `L26–L30` của Claude, chơi thử mù `U-45` (TRƯỚC khi mở JSON/spec!), rồi skin `U-43` (gộp tối đa 2 màn/lượt) cho `L26–L30`, chốt `U-77-L26-30` & `Curve Review Lô 6` để kịp mốc trưa 21/12!
- Khi chờ Claude dựng `L26–L30` (trong PREP hoặc lúc rảnh): có thể làm **`U-116`** (chụp 5 màn khung iPhone Pro Max `1320×2868` có safe-area cho Khai so kích thước nút với Đối thủ A — việc được xếp ưu tiên trước `U-113b`/`U-115`), hoặc `U-113b` (phóng to logo City Blast trên Home + animation skyline nhẹ).

---

# notes-gemini — cập nhật PREP 2026-12-20 21:5x (`wt-gemini`, nền `cg-good-20261220-204006-1192-28283` — hoàn tất trọn gói `U-115` Icon & Screenshot Store + sẵn sàng kịch bản `U-116` & `U-113b`)

## 1. Đã hoàn thành trong PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/shader/asset/QUEUE để giữ nguyên build cho `U-116` & 0 xung đột với Claude)
- Đã merge sạch `last_good_tag` **`cg-good-20261220-204006-1192-28283`** (`55217615`, gồm `410b1563` mở `U-113b`/`U-115`/`U-116`, `U-85c`, `U-112`, phiếu `U26..U30`) vào `wt-gemini` theo đúng luật 18/12 (không merge `ws-unity` trực tiếp vì `12fb2a5a` đang được Claude chấm).
- **Hoàn tất trọn bộ `U-115` (Icon + Screenshot Store + Trang So Sánh + Báo Cáo Ẩn Danh):**
  - **Báo cáo công khai sạch (commit vào `wt-gemini`):** `unity/.loop/reports/research-20261220-u115.md` (0 tên thật / 0 URL / 0 ảnh đối thủ; ghi chú thô nguồn nằm trong `run/store-u115/competitor-raw.md` bị gitignore).
  - **5 phương án Icon (`20` tệp PNG RGB `color_type=2` không alpha trong `.wt/gemini/unity/.loop/run/store-u115/icons/`):**
    - `icon-v1-tnt-tower.png` (`1024/180/120/60`, ★ đề xuất chính): 4 thỏi TNT đèn xanh đặc trưng + cao ốc gãy đôi trong cầu lửa trên trời xanh.
    - `icon-v2-blast-button.png` (`1024/180/120/60`): nút đỏ bóng viền vàng dập nổi `BLAST!` + tia nổ + nền xanh hoàng gia.
    - `icon-v3-peak-boom.png` (`1024/180/120/60`, ★ đề xuất toàn cầu 0 chữ): tháp đồng hồ gạch/ngói xanh gãy đôi giữa cầu lửa & gạch/gỗ/kính văng.
    - `icon-v4-builder-mascot.png` (`1024/180/120/60`): cận mặt nhân vật thợ phá dỡ mũ vàng kính cam cầm TNT + toà nổ phía sau.
    - `icon-v5-emblem-skyline.png` (`1024/180/120/60`): huy hiệu chữ 3D `CITY BLAST!` nổ trên cụm nhà skyline thu nhỏ.
  - **3 bộ Screenshot App Store (`15` tệp PNG đúng chuẩn iPhone 6.9" `1320×2868` RGB không alpha, dùng 100 % ảnh chụp game thật mới nhất + kiểm mắt từng tấm trong `.wt/gemini/unity/.loop/run/store-u115/screenshots/{set-a,set-b,set-c}/`):**
    - **Bộ A (`set-a/`, ★ đề xuất chính):** Full-Bleed Impact 0 HUD kiểu Đối thủ A (banner vòm Navy/Đỏ/Tím viền vàng, tấm #1 `ONE TAP, TOTAL COLLAPSE!` bằng `L25-after-mid.png` 0 HUD).
    - **Bộ B (`set-b/`):** Clean iPhone Showcase (nền studio chuyển sắc + khung iPhone Titanium 0 cắt mép UI + vật phẩm 3D phá khung, tấm #1 `TAP. BLAST. TIMBER!`).
    - **Bộ C (`set-c/`):** Bold Industrial Action (sọc vàng–đen công trường, dải nền nối ngang 5 tấm, kính lúp soi TNT ở `C2`, chia chéo `BEFORE → AFTER BLAST!` trên cùng toà `L25` ở `C3`, nền Home `U-113` sạch + Map + Chest ở `C5`).
  - **Trang so sánh ngoại tuyến tự chứa (`2.45 MB`, `0` URL mạng, `node --check` 0 lỗi):** `.wt/gemini/unity/.loop/run/store-u115/index.html` — đổi mask iOS Squircle / Android Tròn / Vuông 1024, nền Sáng/Tối, dải kiểm 60 px kết quả tìm kiếm App Store, 3 dải cuộn ngang có vạch **3 tấm đầu**, phóng to từng tấm, và xem thử trang App Store ghép trực tiếp Icon + Bộ Screenshot đang chọn kèm nút chép mã chọn.

## 2. Kế hoạch cho lượt `GO ROLE=build` kế tiếp (≤ 3 mã U, làm ĐÚNG THỨ TỰ ưu tiên của Khai!)
> **Lý do KHÔNG sửa `Screens.cs` (`U-113b`) trong PREP:** `U-116` ưu tiên số 1 yêu cầu *"chụp bản mới nhất 5 màn ... Không đổi code/bố cục"*. Để nguyên code trong `wt-gemini` giúp đầu lượt `GO ROLE=build` chụp ngay `U-116` sạch nguyên trạng rồi mới làm `U-113b`!

1. **Bước 1 — `U-116` (ƯU TIÊN #1 · chụp khung iPhone Pro Max `1320×2868`, 0 đổi code/bố cục):**
   - Trong Unity Editor (Play mode), đặt Game view đúng tỷ lệ iPhone 16 Pro Max `9:19.5` (`660×1434` hoặc `1320×2868`, và áp safe area iPhone: đỉnh ~`59 pt` / ~`177 px @3x` cho Dynamic Island, đáy ~`34 pt` / ~`102 px @3x` cho Home Indicator — kiểm `UIKit.cs` cách `Screen.safeArea` được áp dụng trước khi chụp).
   - Chụp đủ **5 màn** PNG dọc nguyên khung (`≤ 1 MB` mỗi ảnh) vào `unity/mac-shots/u116-iphone/`:
     1. `01-home.png` (Home hiện tại ở `LEVEL 14`, sau `U-113`)
     2. `02-L14-prelevel.png` (Thẻ trước màn `L14 HARD`)
     3. `03-L14-play-tnt.png` (Đang chơi `L14` lúc đặt bom)
     4. `04-L14-win.png` (Thắng `L14`)
     5. `05-L14-lose-offer.png` (Thua `L14` — thẻ `SO CLOSE!` có gói ưu đãi)
   - Commit riêng `U-116` (0 đổi C#), cập nhật `QUEUE.md` (`U-116` → `done`) & `DAILY.md` để Supervisor kẻ lưới so ngay với ảnh Đối thủ A (`mac-1208`).
2. **Bước 2 — Đồng bộ `U-115` sang repo chính (20 giây, 0 đổi C#):**
   - `rm -rf unity/.loop/run/store-u115 && cp -R .wt/gemini/unity/.loop/run/store-u115 unity/.loop/run/store-u115`
   - Xác minh `unity/.loop/run/store-u115/index.html` (`2.45 MB`), `20` icon PNG & `15` screenshot PNG (`1320×2868`); cập nhật `QUEUE.md` (`U-115` → `awaiting Khai pick`) & `DAILY.md` & `NEEDS_REVIEW.md` để Supervisor đăng artifact cho Khai chọn.
3. **Bước 3 — `U-113b` (Logo City Blast Home to hơn +18–22 % + animation đô thị nhẹ phía sau chữ, `Screens.cs` phần nhìn):**
   - Thiết kế sẵn sau kiểm `Screens.cs:556–562`:
     - Hiện tại `logoImg` đặt ở `(0, -94)`, cỡ `314×146` (cạnh trên `-94`, cạnh dưới `-240`; `top` kết thúc ở `-88`, `CHEST/DAILY` tâm `y = 0.60`, cạnh trên ~`0.60 * 852 + 44 = 555` từ đáy → đỉnh cách top ~`297 px` → còn khoảng trống thoáng `-88` tới `-290`, rộng `202 px`!).
     - Phóng to `logoImg` lên **`~372×173`** (`+18.5 %`, vị trí `y = -90`, đáy `-263` vẫn thoáng `≥ 26 px` trên cụm `CHEST/DAILY` và `≥ 2 px` dưới thanh trên ở cả `9:16` lẫn `9:19.5`!).
     - **Lớp animation đô thị nhẹ phía sau chữ (0 shader nặng, chạy `UI.RawImage`/procedural UI sprite ~8–12 `Image` + `Coroutine` nhịp êm 60 fps, tự tắt/giữ tĩnh khi `Save.D.rm` Reduce Motion):**
       - Cụm silhouette skyline 7 toà nhà pastel xanh-lam nhạt (`alpha ~0.22–0.32`, mềm rìa dưới fade vào trời) nhấp nhô nhẹ theo sóng lệch pha sau lưng chữ `CITY BLAST!`, xen kẽ 10–14 ô cửa sổ sáng vàng ấm nhấp nháy lần lượt + 1 cần cẩu mini góc phải đung đưa chậm (`±4°`) + tia sao/bụi nắng nhẹ khi mới vào Home.
     - Chụp ảnh & quay GIF trước–sau (`before-home.png`, `after-home.png`, `after-home-anim.gif`, `compare-before-after.png`) vào `unity/mac-shots/u113b-demo/`, kiểm hồi quy L1–5 + Console `0` lỗi, commit & bàn giao Claude chấm + Khai duyệt.

---

# notes-gemini — cập nhật PREP 2026-12-20 20:1x (`wt-gemini`, nền `cg-good-20261220-195455-1192-13977` — trọn bộ bản vẽ P2 `U26..U30` mở khoá Lô cuối `L26–L30`!)

## 1. Đã hoàn thành trong PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/asset/QUEUE; `0` chép `1-GD-SPEC.md` để 0 xung đột gộp)
- Đọc 5 phiếu mới của Claude (`unity/levels-gd/U26..U30/1-GD-SPEC.md`, vừa có ở `ws-unity` lúc 19:59) và hoàn thiện trọn bộ **3 phương án bản vẽ P2 + concept diorama + mặt đứng chuẩn tỷ lệ `1 m = 10.5 px` + mặt bằng `1 m = 14.0–14.5 px` + `2-ART.md`** cho cả **5 màn cuối tới mốc L30 (`U26..U30`)**:
  - **`unity/levels-gd/U26/` (`Harbour Control` · Thường · Toà xanh):** 6 PNG (`80–823 KB`) + `2-ART.md` — Chọn PA1 (`20/20`): tháp điều hành cảng 62 m buồng kính đua rộng `+1.5 m/bên` + radar + 2 kho container màu `K1/K2` + trạm y tế xanh `B` chữ thập trơn (`0` chữ). Kiểm bãi `Pad (0, 3) r = 19 m`: mọi góc `≤ 18.03 m` ✓.
  - **`unity/levels-gd/U27/` (`Crown Exchange` · Thường · Vương miện lệch):** 6 PNG (`75–905 KB`) + `2-ART.md` — Chọn PA1 (`20/20`): tháp giao dịch 64 m lưới cửa vuông + khối vương miện bê tông đặc đua lệch `+5 m` (bóng gầm đậm) + sảnh kính phẳng rộng `G` + nhà phụ `A`. Kiểm bãi `Pad (0, 3) r = 19 m`: mọi góc `≤ 18.44 m` ✓.
  - **`unity/levels-gd/U28/` (`Tank Farm` · Khó · Thùng lõi & Bẫy):** 6 PNG (`75–879 KB`) + `2-ART.md` — Chọn PA1 (`20/20`): tháp xử lý 62 m (2 ống đứng, 3 sàn lưới, 4 thùng lõi trong khoang) + nhà bơm gạch `W` 5 m có khe cửa lưới hé ánh đỏ (mặt ngoài cách thùng `4.1 m > 3.8 m`) + 2 bồn trụ tròn mái vòm thang xoắn `T1/T2` + bẫy `WT` (2 thùng lộ) cạnh nhà xanh `B`. Kiểm bãi `Pad (−1, 3) r = 20 m`: `≤ 18.74 m` ✓. *Lưu ý hình học cho Claude:* khe thực `B–WT` hiện `1.0 m` (nếu cần `2.5 m` như §4, dịch `WT` sang `x = −0.5`, vẫn trong bãi).
  - **`unity/levels-gd/U29/` (`Car Park Tower` · Nghỉ · Sập bánh kếp):** 6 PNG (`73–815 KB`) + `2-ART.md` — Chọn PA1 (`20/20`): tháp văn phòng thập niên 70 dải cửa băng ngang 60 m + nhà xe 6 sàn hở `18×11 m` chứa xe màu & đường dốc xoắn tròn + ki-ốt vé `V`. Kiểm bãi `Pad (−1, 2) r = 19 m`: `≤ 18.12 m` ✓.
  - **`unity/levels-gd/U30/` (`Lift Bridge` · Boss · 2 tháp 2 hướng):** 6 PNG (`76–866 KB`) + `2-ART.md` — Chọn PA1 (`20/20`): **vẽ đủ cả 2 mặt** — Mặt trước (`+X/+Z`: `T1` lộ cột + 4 thùng đỏ + xưởng `Y`, nhịp cầu `S` 14 m + dầm đỉnh 58 m, `T2` chân ốp đá kín, nhà xanh `B` dưới cầu) và Mặt sau `T2` (`−X`: xoay ¼ vòng lộ 3 cột trần + kho bến `Q`). **Phát hiện kiểm toán bãi cho Claude (`U-52`):** `Y (10, −8) 7×10` góc `(13.5, −13)` cách `Pad (−1, 1)` = **`20.16 m` (+0.16 m vượt `r = 20 m`)** → đề xuất dịch `Pad` sang `(−0.5, 1)` (`Y = 19.80 m`) hoặc dịch `Y` sang `x = 9.5` (`19.80 m`).
- **Tổng:** **`30` PNG (`73–905 KB ≤ 1 MB`) + `5` `2-ART.md`** kiểm tự động khớp chuẩn `gate0.py` (`Phương án chọn` đủ 5/5, `0` tên thật/logo/đối thủ, `0` `1-GD-SPEC.md` trong `.wt/gemini`).

## 2. Việc cần làm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`)
1. **Xác nhận Cổng 0 mở khoá `L26–L30` (ngay đầu lượt, ~1 phút):** chạy `python3 unity/tools/gate0.py all` xác nhận **`30/30` màn (`U1..U30`) ĐẠT** (`0` cảnh báo > 1 MB), `refresh_unity` (0 `.meta` vì `unity/levels-gd/` ngoài `Assets/`), cập nhật `QUEUE.md` & `handoff.md` báo Claude mở khoá dựng `L26–L30` (kèm 2 lưu ý hình học `U28` khe `B–WT` & `U30` bãi `Y +0.16 m`).
2. **Khép trọn Lô 5 (`L21–L25`, theo kịch bản tĩnh bên dưới):**
   - `U-45` chơi thử mù 3 trình độ `L22–L25` (`36` lượt vào `metrics/runs.csv`, làm TRƯỚC khi đọc JSON/spec `L22–L25`).
   - `U-77-L21-25` Tester UX/UI Lô 5 (`1080×1920`, đọc ở `393 px`, `reports/uxtest-20261220-L21-25.md` + ảnh `mac-shots/uxtest-L21-25/` + `feedback.csv`).
   - `Curve Review Lô 5 (L21–L25)` (`reports/curve-review-20261220-L21-25.md`).

---

# notes-gemini — cập nhật PREP 2026-12-20 20:0x (`wt-gemini`, đồng bộ `cg-good-20261220-195455-1192-13977`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/asset/QUEUE)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` **`cg-good-20261220-195455-1192-13977`** (`6b979fab`, gồm `U-114` done, `U-85d` awaiting Khai pick, `U-43` L24/L25 PASS; `STATE.md` có `commit_awaiting_verdict: none`, `0` việc `blocked` trong `fails.tsv`).
- **Xác minh hàng đợi trước mốc L30 (không commit C#/asset/QUEUE thừa để 0 xung đột và không tốn lượt Claude test):**
  - Trọn lô 5 (`L21–L25`) đã dựng + skin + PASS (`U-43` xong 5/5 màn).
  - Phiếu `U26..U30/1-GD-SPEC.md` chưa có (Claude đang ưu tiên `U-112` L14-v2 rồi sang phiếu L26–L30).
  - Các việc `U-105`, `U-90`, `U-38` được `QUEUE.md` ấn định **SAU L30**; `U-86` (`peekaboo`) vẫn bị chặn quyền trong automation nền và máy đang chạy Unity cho Claude; các mục chính của `U-94` Bước 2 đã có trong `U-102`/`U-16`/`U-77a/c/e/g`.
  - **Giữ nguyên chuẩn mù `U-45`:** không đọc `L22–L25.json` hay mục lời giải trong `levels-gd/U22..U25/`.

## 2. Kiểm toán tĩnh UX/UI & kịch bản thực thi sẵn cho lượt `GO ROLE=build` kế tiếp (khép trọn Lô 5 `L21–L25`, 0 sửa C#)
Đã kiểm tra mã nguồn UI/luồng (`Economy.cs`, `Overlays.cs`, `Hud.cs`, `Screens.cs`, `App.cs`, `Save.cs`) & kiểm đủ sprite `card-concrete.png` (`42 KB`), `card-barrels.png` (`13 KB`), `art-wreck.png`, `art-net.png`, `art-sky.png` (`0` thiếu):
1. **Bước 1 — `U-45` chơi thử mù 3 trình độ cho `L22–L25`** (`36` lượt = `4` màn × `3` vai `Gemini-moi`/`Gemini-thuong`/`Gemini-gioi` × `3` lần thử, ghi vào `unity/.loop/metrics/runs.csv`, **làm TRƯỚC khi mở bất kỳ JSON/spec nào**).
2. **Bước 2 — `U-77-L21-25` Tester UX/UI Lô 5** (Game view `Phone 1080×1920`, đọc thực tế ở `393 px`, sao lưu & khôi phục byte-for-byte Save gốc; khởi điểm giả lập vừa xong L20: `level = 20`, `coins = 1010`, `wreck = 2`, `net = 2`, chưa xem `intro` `concrete` & `barrels`):
   - **Home & City Map AREA 3:** kiểm `AREA 3 · 1/10`, `LEVEL 21`, nền Home sáng `U-113`, Map node `16–22` (và sau L25 là `20–26` có Boss `20` + Hard `24` + Current `25`), 0 chồng lấn CTA.
   - **L21 `Pilotis Tower`:** kiểm thẻ **`NEW: CONCRETE`** (`Economy.cs:100`, `Overlays.cs:1062` không còn câu gợi ý cũ `"target the supports!"`, `Save.IntroDone("concrete")` đánh dấu qua `m.c = 1`), chơi thật thắng & kiểm Win `U-102` + `NEXT CHEST 1/5`.
   - **L22 `Shell Hall` & L23 `Teal Curtain`:** kiểm dải **`Next unlock: Barrels at Lv.25`** trên thẻ Win (`Overlays.TryNextUnlock`, `card-barrels`), kiểm thanh tiến độ/HUD rail 2 booster (`wreck` + `net`) + `ffR` không đè vùng chơi, kiểm `MockAds` post-win interstitial đúng nhịp `WinsBetweenInterstitials = 2` (chỉ sau thắng, không sau thua).
   - **L24 `Civic Steps` (HARD):** kiểm `PreLevel` tím (`REWARD +50 COINS`, Ball + Net mở, Sky khoá `Lv.31`), banner `⚠ HARD! ⚠`, HUD pill tím + vignette tím, **kiểm 1 lượt thua** (thẻ Lose `HARD · +50`, thanh cam dưới `85%`, `HOLD TO SEE`, không interstitial sau thua), và **kiểm đặc biệt chiều cao thẻ Win L24** khi đồng thời hiện cả `tierWrap` (`HARD REWARD · +50`) + `nextUnlock` (`Next unlock: Barrels at Lv.25`) xem có chạm top bar hoặc `footRow` ở `393 px` không.
   - **L25 `Tram Depot` (Dạy Thùng đỏ · Rương `5/5`):** kiểm thẻ **`NEW: BARRELS`** (`Economy.cs:101`, `Overlays.cs:1063` sạch 100 % không còn câu spoiler, `card-barrels`), kiểm nổ dây chuyền thùng đỏ (`0` chớp/rò `FlyCoin`), kiểm thẻ Win mốc **Rương `5/5` `+100 CHEST UNLOCKED!`** + toast dải trời trên (`ToastTopGuard`) + không hiện `Next unlock` (`sky` ở L31 > 28) → về Home xác nhận `AREA 3 · 6/10` (`LEVEL 26`).
   - Đầu ra: ảnh `540×960` (≤ 1 MB) tại `unity/mac-shots/uxtest-L21-25/`, báo cáo `unity/.loop/reports/uxtest-20261220-L21-25.md`, 5 dòng UX/UI vào `metrics/feedback.csv`, đóng `U-77-L21-25` trong `QUEUE.md` (+ mở U-row nếu phát hiện lỗi).
3. **Bước 3 — `Curve Review Lô 5 (L21–L25)`** (theo chỉ đạo 19/12 19:0x): tổng hợp `U-45` (`runs.csv`) + `BotBench` (`bots-blind.csv`) + `U-77-L21-25` cho `L21–L25` so với *Kế hoạch 100 màn*, ghi `unity/.loop/reports/curve-review-20261220-L21-25.md` & màn lệch nhịp vào `NEEDS_REVIEW.md` trước khi sang lô cuối `L26–L30`. Nếu Claude đã tạo phiếu `U26..U30/1-GD-SPEC.md` thì mở ngay bản vẽ 3 PA P2 (`gate0.py`).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 19:55 (`U-114` + `U-85d` + `U-43` L24/L25)

## Đã hoàn thành trong lượt GO build (3 mã U đúng trần lượt)
1. **`U-114` (`3ba80333`):** chốt báo cáo nghiên cứu haptic iPhone (`reports/research-20261220-u114.md`, 0 sửa code) → `done` trong `QUEUE.md`, ghi `DAILY.md` & `NEEDS_REVIEW.md` chờ Supervisor gửi Khai bàn hướng.
2. **`U-85d` (`3ba80333`):** đồng bộ trọn bộ chọn combo âm thanh `22` action × `6` phương án = `132` WAV + `index.html` (`2.49 MB`) sang `unity/.loop/run/sfx-picker/` → `awaiting Khai pick` trong `QUEUE.md`, ghi `DAILY.md` & `NEEDS_REVIEW.md` chờ Supervisor đăng artifact.
3. **`U-43` (L24 `Civic Steps` + L25 `Tram Depot`, `CityBackdrop.cs` + `Fx.cs` + `Overlays.cs`) & `U-51`/`U-59`:** skin gộp L24 (`24.5/25`, `232` ô `WindowGlass`, `Fx.Stone` `g7uStep`, 4 cột mặt sau `−x` sáng trên sảnh tối `#2B3542`) + L25 (`25.0/25`, `119` ô `WindowGlass` gồm 3 giếng trời `largeCurtain`, xưởng `Y` gạch đất nung, bể nước thép `#5B6B7D`, bỏ câu gợi ý thẻ `NEW: BARRELS`), khung PASS 0 px lệch, `14/14` shader sạch, hồi quy L1–L5 5/5 WIN, `0` lỗi Console, 8 ảnh tại `unity/mac-shots/u43-L24-L25/`, báo cáo `reports/research-20261220-u43-L24-L25.md`.

## Kế hoạch lượt PREP / GO build kế tiếp
- **Trong GO build kế tiếp (sau khi `U-43` L24/L25 PASS):** chạy trọn gói kết thúc Lô 5 (`L21–L25`): **`U-45` chơi thử mù 3 trình độ L22–L25** (`metrics/runs.csv`) + **`U-77-L21-25` Tester UX/UI Lô 5** (chơi thật L21→L25 từ Home trên bản art hoàn thiện, `reports/uxtest-20261220-L21-25.md` + ảnh) + **Curve Review Lô 5 `L21–L25`**!
- **Trong PREP kế tiếp (nếu có phiếu `U26..U30/1-GD-SPEC.md`):** vẽ ngay bản vẽ 3 PA P2 (`gate0.py`) mở khoá lô cuối `L26–L30`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 18:18 (`U-100e` + `U-113` + `U-43` L22/L23)

## Đã hoàn thành trong lượt GO build (3 mã U đúng trần lượt)
1. **`U-100e` (`4dc9d5d6`):** `Screens.Studio()` nâng từ `1.80 s → 2.55 s` với **`1.15 s` pure still hold** (`0.75–1.90 s`, 0 lắc/0 scale, bỏ twinkle) + Iris Reveal `UI.OutCubic` `0.60 s`, giữ chime, Reduce Motion hold `1.05 s`; 3 GIF + 1 contact sheet tại `unity/mac-shots/u100e-demo/` (≤ 807 KB).
2. **`U-113` (`c2c3ff41`):** nâng cấp màu `Assets/Resources/Home/e1-plate-864x1536.png` + tint `backdrop` `Screens.cs:496` sang bảng màu hybrid-casual tươi sáng (`HSV S 0.319 → 0.536`, +68 %), xoá sương xám/bụi, giữ nguyên 100 % bố cục & độ nổi HUD; 4 ảnh trước–sau + đối chiếu L5 tại `unity/mac-shots/u113-demo/`.
3. **`U-43` (L22 `Shell Hall` + L23 `Teal Curtain`, `CityBackdrop.cs` + `Fx.cs`) & `U-51`/`U-59`:** skin gộp L22 (`24.5/25`, `99` ô `WindowGlass`, `Fx.Stone` cho `g7uShCore`) + L23 (`25.0/25`, `96` ô `WindowGlass` chế độ `largeCurtain` mượt không vằn, 4 cột trệt sáng trên sảnh tối), khung PASS `0 px` lệch, `14/14` shader sạch, hồi quy L1–L5 PASS, `0` lỗi Console, 6 ảnh tại `unity/mac-shots/u43-L22-L23/`. Đồng thời dọn đóng dòng trùng `U-16b` trong `QUEUE.md`.

## Kế hoạch lượt PREP / GO build kế tiếp
- **Trong PREP (không cần Unity MCP):** triển khai **`U-114`** (nghiên cứu sâu haptic iPhone + so sánh `Haptics.cs` U-109, `reports/research-20261220-u114.md`) và chuẩn bị **`U-85d`** (bộ âm thanh bảng chọn `unity/.loop/run/sfx-picker/index.html` + 5–6 phương án mỗi action + report ngắn).
- **Trong GO build kế tiếp (khi có Unity MCP):** nếu Claude dựng xong L24/L25 (`U-83`) → chơi thử mù `U-45` trước khi mở JSON/spec, sau đó skin `U-43`.
# notes-gemini — cập nhật PREP 2026-12-20 18:3x (`wt-gemini`, đồng bộ `cg-good-20261220-173736-1192-24265`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`2` mã việc `ready` của Khai: `U-114` + `U-85d`; `0` Unity MCP; `0` sửa ngoài `.wt/gemini`; `0` sửa C#/asset/QUEUE)
- Đã merge sạch `last_good_tag` **`cg-good-20261220-173736-1192-24265`** (`53b66001`, gồm `U-109`/`U-110`/`U-111`/`L22`/`L23` PASS) vào `wt-gemini` theo luật 18/12 (không merge `ws-unity` trực tiếp vì `1cbfcd7b` đang được Claude chấm).
- Không sửa `QUEUE.md`, `DAILY.md`, `handoff.md` hay C#/shader/asset để **0 xung đột gộp** với `ws-unity` (`f8bd08e5` & `1cbfcd7b`).

## 2. Đã chuẩn bị hoàn chỉnh trong PREP
1. **`U-114` — Nghiên cứu Haptic iPhone cho City Blast (`unity/.loop/reports/research-20261220-u114.md`):**
   - Đủ 5 mục Khai yêu cầu kèm nguồn link chính thức Apple/Android/WWDC: (1) API iOS (`UIImpactFeedbackGenerator` 5 style + `intensity`, `UISelection`, `UINotification`, `Core Haptics` `CHHapticEngine`/`.ahap`/`playsHapticsOnly`/`isAutoShutdownEnabled`, phần cứng Taptic Engine theo đời máy, giới hạn Low Power Mode `-4897`/System Haptics/`AVAudioSession`, độ trễ & `prepare()`, đối chiếu Android `VibrationEffect` & `Composition` primitives); (2) game mobile công khai nổi tiếng về haptic (*Balatro*, *Alto's Odyssey*, *Brawl Stars*, *Candy Crush/Two Dots*), ngân sách chống mỏi tay & Silent Play; (3) Apple HIG *Playing Haptics*; (4) R&D thiết kế `.ahap` chuyên sâu (ma trận `Sharpness × Intensity` 5 vật liệu, `boom_first.ahap`, `timber.ahap`, scale `pancake` theo khối lượng rơi, leo thang combo); (5) kiểm toán trực tiếp mã nguồn `U-109` (`Haptics.cs`, `CBHaptics.mm`, `Game.cs`, `Screens.cs`, `Overlays.cs`) phát hiện **8 lỗi/điểm tối ưu cụ thể** (`boom_first` trễ `+25 ms` dù Unity không có inhale; `mat_concrete` chưa từng được gọi ở `Game.cs:824–830`; `place_stack` kịch trần `H` ngang vụ nổ; `CBHaptics.mm` gọi `prepare` sau mỗi cú & thiếu `Soft`/`Rigid`/`intensity`/`Error`; `fuel_cookoff` quá yếu; Android dùng API deprecated) + bảng đề xuất từng sự kiện theo 2 chặng (Chặng 1 UIKit mở rộng + sửa bug, Chặng 2 Core Haptics `.ahap`).
2. **`U-85d` — Bộ chọn Combo Âm Thanh (`22` Action × `6` Phương án = `132` WAV + trang `index.html` tự chứa):**
   - Toàn bộ nằm trong thư mục gitignored **`.wt/gemini/unity/.loop/run/sfx-picker/`** (`0` WAV commit vào repo):
     - `wav/<action>_<1..6>.wav`: đủ **`132` tệp WAV `44.1 kHz / 16-bit PCM Mono`** (`86.35 s`, `7.5 MB`), nguồn 100 % âm thu thật CC0 1.0 + phương án 6 là Bản Web Gốc `U-85c` để so A/B trực tiếp.
     - Kiểm toán mastering: `0` warning `clang`, **Peak `[-11.92, -1.50] dBFS` (`0` clipping)**, khớp loudness active RMS trong `0.0–0.8 dB` ở `19/22` action, triệt sạch tiếng leng keng.
     - `index.html` (`2.49 MB`, `0` URL mạng, `node --check` 0 lỗi, nhúng âm `22.05 kHz µ-law` SNR `≥ 37.2 dB` nên mở thẳng `file://` hoặc đăng artifact không bao giờ lỗi CORS): 5 nhóm 22 hàng × 6 thẻ có dạng sóng 48 vạch, nút **`▶ Nghe cả combo (1 lượt chơi ~7.0 s)`** chạy đúng chuỗi đặt→BLAST→3-2-1→nổ→vỡ 5 vật liệu→rên→TIMBER→mảnh lắng→xu→thắng, 2 nút nghe cảnh Booster & OOPS/UI, nút giả lập **`📱 Loa iPhone`**, thanh preset 1 chạm + `★ Đề xuất Gemini`, và ô xuất/nạp mã combo (`place=3, place_stack=3, ...`) tự lưu `localStorage`.
   - Báo cáo ngắn đã sẵn sàng commit: **`unity/.loop/reports/research-20261220-u85d.md`**.

## 3. Việc cần làm ở lượt `GO ROLE=build` kế tiếp (nhanh, sạch, ~2 phút)
1. **Đồng bộ thư mục gitignored `U-85d` sang repo chính** (vì `run/` không đi qua `git merge`):
   `rm -rf unity/.loop/run/sfx-picker && cp -R .wt/gemini/unity/.loop/run/sfx-picker unity/.loop/run/sfx-picker`
   Xác minh tồn tại `unity/.loop/run/sfx-picker/index.html` (`2.49 MB`) và `132` tệp `wav/*.wav`.
2. **Cập nhật `QUEUE.md` & `DAILY.md` & `NEEDS_REVIEW.md`:**
   - `U-114` → `done` (ghi báo cáo `reports/research-20261220-u114.md` để Supervisor gửi Khai bàn hướng A/B).
   - `U-85d` → `awaiting Khai pick` (ghi đường dẫn `unity/.loop/run/sfx-picker/index.html` + `reports/research-20261220-u85d.md` để Supervisor đăng lên artifact cho Khai chọn combo).
   - Nếu tiện chạm `QUEUE.md`, đóng luôn dòng trùng `U-16b` (đã xác minh trùng 100 % `U-16` PASS).
3. Nếu Claude đã xong thêm màn `L24`/`L25` (hoặc `U26..U30/1-GD-SPEC.md`): xử lý tiếp theo thứ tự ưu tiên `U-45` chơi mù → `U-43` skin / bản vẽ P2 `U26..U30` (giữ ≤ 3 mã U/lượt).

---

# notes-gemini — cập nhật PREP 2026-12-20 17:0x (`wt-gemini`, giữ nguyên nền `cg-good-20261220-153751-1192-12395`)

## 1. Trạng thái đồng bộ & kỷ luật PREP (`0` Unity MCP, `0` sửa ngoài `.wt/gemini`, `0` sửa code/asset)
- `STATE.md` đang có `commit_awaiting_verdict: 97dfe1d6` (`U-111` của Gemini, Claude đang chấm `test-20261220-1659.md`), `last_good_tag: cg-good-20261220-153751-1192-12395` đã có sẵn trong `wt-gemini` (`4e97b1f0` là tổ tiên trực tiếp của `ws-unity`). Theo luật 18/12: **không** `git merge ws-unity` trong khi còn commit chờ chấm và **không** sửa lại `TntXray.shader` để giữ `0` xung đột gộp.
- Chưa có việc art `ready` nào cần làm **trước mốc L30**:
  - `U-111` (`TntXray.shader`) đã hoàn tất & gửi Claude chấm (`97dfe1d6`); `U-106` (`U22..U25` bản vẽ `25/25 ĐẠT`) đã xong; `U26..U30` chưa có `1-GD-SPEC.md`; `L22–L25` chưa được Claude chốt PASS (`08c47617` vừa FAIL do `U-110` trên khối lõi ẩn `g7uShCore`, không mở `levels-gd/U22..U25/` hay JSON để giữ chuẩn chơi mù `U-45`).
  - `U-105`, `U-90`, `U-38` được `QUEUE.md` ấn định **SAU L30** → **không** commit code các việc này vào `wt-gemini` ngay bây giờ vì `relay.sh` sẽ tự gộp `wt-gemini` vào `ws-unity` ở lượt `GO ROLE=build` kế tiếp.
  - `U-86` (`peekaboo` iPhone Mirroring) vẫn bị chặn quyền MCP trong chế độ automation nền (đã ghi `NEEDS_REVIEW.md` 16:57) và Claude đang dùng máy cho Unity.

## 2. Kiểm toán tĩnh sẵn sàng cho các lượt sau (chỉ đọc)
- **Xác minh `U-16b` trùng 100 % với `U-16` đã PASS (`cg-good-20261217-155048-24261-27916`):** kiểm trực tiếp `Overlays.cs`, `Screens.cs`, `Hud.cs` xác nhận toàn bộ 5 hạng mục của `U-16b` đã có đủ trên nhánh (`Overlays.cs:377` `celebrationDeco` neo vào `card.transform`, `Overlays.cs:1007` `closeX` + icon hàng toggle trên Pause, `Screens.cs:638,1005` `C.HardOl` `#2A0B4D`, `Hud.cs:141` `ui-pill-hud-hard`/`ui-pill-hud-boss` + vignette Hard/Boss, `Screens.cs:871,913` `ui-node-hard` + `tierTag` trên Map). Ở lượt `GO ROLE=build` tiếp theo (khi tiện chạm `QUEUE.md`) chỉ cần đánh dấu đóng `U-16b` (đã làm ở `U-16`) để đỡ tồn hàng đợi.
- **Bản đồ chỉnh sửa sẵn cho cụm tối ưu sau L30 (`U-105` + `U-90` + `U-38`, chưa sửa code trong PREP):**
  - `U-105`: (1) cache tĩnh `static Texture2D s_vigTex` & `static Sprite s_vigSprite` cho `Hud.VigTex()` (`Hud.cs:108,285`, cắt rò `Texture2D(64×64)` mỗi lần nạp màn); (2) rà `CityBackdrop.cs:1478–1486` (chỉ còn `CityWallNear_*` & `CityRoofNear_*` bật `castShadow=true`, kiểm các `AddMesh`/prop còn lại từ `510/3279/3443` để cắt `castShadow` trên nhà nền/đồ xa) + gộp nhóm vật liệu sát màu trong `SkinLevelMaterials` (`CityBackdrop.cs:1537`) đưa `SetPass < 100` ở L19/L20; (3) giảm cấp phát rác trong `Overlays.Cleared()`.
  - `U-90`: mở rộng `CityBlastAssetPipeline.Is3DTexture()` (`Assets/Editor/CityBlastAssetPipeline.cs:13–17`) thêm `la-atlas`, `la-skyline`, `la-sand` + thiết lập `TextureImporterPlatformSettings` cho `iPhone`/`Android` (`ASTC_6x6` cho ảnh `≥ 256 px`, `ASTC_4x4` cho 9-slice/icon nhỏ).

## 3. Kế hoạch cho lượt `GO ROLE=build` kế tiếp (khi có Unity MCP)
1. Nếu Claude vừa giao `L22` (hoặc `L22+` từ `U-83`): chạy **`U-45` chơi thử mù 3 trình độ** (`Gemini-moi`/`Gemini-thuong`/`Gemini-gioi`, ≥ 3 lượt/vai, `runs.csv`) TRƯỚC khi mở spec/JSON, sau đó **`U-43` skin + `U-51`/`U-59`** (`feedback.csv`, mục tiêu `≥ 23/25`).
2. Nếu Claude đã viết phiếu `U26..U30/1-GD-SPEC.md`: triển khai bản vẽ 3 PA P2 (`gate0.py`) mở khoá ngay lô cuối `L26–L30`.
3. Đồng thời dọn dòng trùng `U-16b` trong `QUEUE.md` nếu tiện lượt.

---

# notes-gemini — cập nhật PREP 2026-12-20 16:0x (`wt-gemini`, đồng bộ `cg-good-20261220-153751-1192-12395`)

## 1. Trạng thái đồng bộ & phạm vi PREP (`1` mã việc art `ready`: `U-111`; `0` Unity MCP; `0` sửa ngoài `.wt/gemini`)
- Đã merge sạch `last_good_tag` **`cg-good-20261220-153751-1192-12395`** (`201eab84`, gồm `U-108` + `U-77g` + `U-99a` PASS) vào `wt-gemini` theo đúng luật 18/12 (`STATE.md` có `commit_awaiting_verdict: none`, `0` việc bị `blocked` trong `fails.tsv`).
- Không sửa `CityBackdrop.cs`, `HybridCasualToy.shader`, `Hud.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md` hay bất kỳ file gameplay nào để **0 xung đột gộp** với lượt Claude đang chạy và tôn trọng đúng vùng file `relay.sh`.
- Các việc `U-105`, `U-90`, `U-38`, `U-16b` để sau L30 theo `QUEUE.md`; không chạy `U-86` (`peekaboo` iPhone Mirroring) trong PREP vì Claude đang dùng Unity/Play mode trên máy; không mở `L22+` JSON/spec trước khi chạy chơi thử mù `U-45`.

## 2. Đã chuẩn bị & tinh chỉnh trong PREP: `U-111` — Shader viền/bóng xuyên khối cho TNT bị che (`Assets/Resources/Shaders/TntXray.shader`)
- **Tệp mới (100 % vùng Art `$A/Resources/Shaders/`, chưa có `.meta` — Unity sinh ra ở lượt `GO ROLE=build`):**
  - `unity/CityBlastU/Assets/Resources/Shaders/TntXray.shader` (`Shader "CityBlast/TntXray"`, nạp được qua cả `Shader.Find("CityBlast/TntXray")` lẫn `Resources.Load<Shader>("Shaders/TntXray")` chống stripping khi build iOS/Android).
- **Kiến trúc 2 pass loại trừ nhau (0 double-blend, 0 vẽ đè HUD, 0 GameObject phụ):**
  - `Queue = "Transparent+50"` (`3050`, khớp `Game.MakeTntMat()`, vẽ sau `TntBlastRing` `3000` và trước toàn bộ ScreenSpace-Overlay HUD Canvas → **không bao giờ đè lên HUD/thẻ/nút**; `WindowGlass.shader` chạy ở `Geometry+1` nên TNT sau cửa kính cũng hiện silhouette).
  - **Pass 1 (`XRAY_OCCLUDED`, `ZTest Greater`, `ZWrite Off`, `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha`):** chỉ vẽ tại các pixel bị khối opaque (tường/vòm/trụ/kính `WindowGlass`) che khuất; màu nền đỏ nhạt mờ `_XrayColor = (1.00, 0.36, 0.32, 0.46)` (`46 %`) kết hợp viền sáng mảnh `_XrayRimColor = (1.00, 0.82, 0.78, 0.60)` (`60 %`).
  - **Tinh chỉnh 16:0x sau kiểm toán `tnt.png.meta` (`nPOTScale: 1`) & `u61c_tnt.py`:** chuyển 8-tap `edgeRim` từ `_MainTex_TexelSize.xy * 6` (chỉ `~0.3 CSS px` và bị méo tỉ lệ khi Unity ép `441×678` về POT vuông `512×512`) sang **đẳng hướng theo pixel màn hình bằng `ddx`/`ddy`** (`_XrayRimPx = 3.0`, kẹp UV `[0.012..0.075] × [0.008..0.050]`), đồng thời kết hợp nhận diện viền trắng baked `RIM_R = 0.034 UV` của `Charges/tnt.png` — đảm bảo viền sắc nét đồng đều ở mọi khoảng cách camera và trên cả sprite không baked rim (`cutter`/`cluster` về sau). Giữ `_DetailMix = 0.24`, nhịp thở nhẹ (`_PulseAmp = 0.04`, trần `alpha ≤ 0.60`), và kênh alpha blend riêng giữ backbuffer `alpha = 255/255`.
  - **Pass 2 (`VISIBLE_TNT`, `ZTest LEqual`, `ZWrite Off`):** vẽ hệt `Sprites/Default` cho phần pixel không bị che (giữ nguyên 100 % diện mạo `U-61c`, không lem đỏ lên TNT lộ mặt).
  - **Giao diện cho Claude `U-110`:** hỗ trợ cả hai kiểu dùng chỉ với 1 shader (đều hỗ trợ `MaterialPropertyBlock` / `UNITY_INSTANCING_BUFFER`):
    1. **Drop-in 1 dòng** trong `Game.MakeTntMat()`: thay `Shader.Find("Sprites/Default")` bằng `Resources.Load<Shader>("Shaders/TntXray") ?? Shader.Find("CityBlast/TntXray") ?? Shader.Find("Sprites/Default")`, chỉnh `_XrayStrength` (`0` = tắt, `1` = bật) toàn cục hoặc từng quả qua `MaterialPropertyBlock`.
    2. **Quad silhouette riêng** (nếu `U-110` muốn tách renderer): đặt `_VisibleStrength = 0`, `_XrayStrength = 1`.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (khi có Unity MCP)
1. **10 phút đầu:** `refresh_unity(force, all, compile=request)` → commit ngay `Assets/Resources/Shaders/TntXray.shader.meta` Unity sinh ra; xác nhận `ShaderUtil.ShaderHasError(Shader.Find("CityBlast/TntXray")) == False` (`14/14` shader sạch), `0` lỗi / `0` cảnh báo Console.
2. **Kiểm tra & chụp ảnh TRƯỚC / SAU trên L14 `Dome Opera` (vòm + trụ che, `Phone 1080×1920`, đọc ở `393 px`) vào `unity/mac-shots/u111-demo/`:**
   - Đặt TNT trên vòm, sau mép vòm, sau trụ mặt khuất và trên mặt lộ trước; chụp `before-L14-dome.png` & `before-L14-rotated.png` (`_XrayStrength = 0` / `Sprites/Default`), rồi bật `CityBlast/TntXray` (`_XrayStrength = 1`) chụp `after-L14-dome.png` & `after-L14-rotated.png` đúng cùng góc + 1 ảnh kiểm chứng TNT bị che nằm dưới vùng HUD (`0` vẽ đè HUD).
   - Xác minh: TNT lộ mặt trước giữ nguyên màu `U-61c` (`0` lem đỏ), TNT khuất hiện silhouette đỏ nhạt mờ `40–60 %` + viền sắc nét đọc rõ trên cả gạch đỏ lẫn đá kem, `Camera.Render` tăng `< 0.1 ms`, hồi quy L1–L5 P+B 5/5 WIN Đ1, cập nhật `QUEUE.md` & `handoff.md` bàn giao `CityBlast/TntXray` cho Claude nối vào `U-110`.
3. **Nếu Claude đã dựng thêm màn mới `L22+` (`U-83`):** ưu tiên chạy `U-45` chơi thử mù 3 trình độ TRƯỚC khi mở JSON/spec, sau đó `U-43` skin + `U-51`/`U-59`. Nếu chưa có `L22+` và còn thời gian lượt: thực thi **`U-86`** (`peekaboo` trên iPhone Mirroring) đúng luật cứng chỉ xem/chơi/chụp.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 17:1x

## Đã hoàn thành trong lượt GO build (`U-79` + sửa vách trắng L4)
- Gộp `wt-gemini` (`c08abb6a`), cho Unity import & compile sạch, commit `DebrisChunk.shader.meta` (`c6321269`).
- Kiểm tra trực quan & đo hiệu năng trên Unity `1080×1920` cho L1–L5, L23, L25, L34.
- Tinh chỉnh thêm (`c59bd726`): chuyển `embers` sang texture lõi trắng-vàng viền cam-đỏ alpha-blended (`MakeEmberTex`) để đọc rõ trên nền cát nắng, tăng cỡ mảnh +15% cho màn `393 px`, tách 5 `MaterialPropertyBlock` riêng từng bucket, và sửa vách tầng trệt L4 (`CityBackdrop.cs:709`, `spawn.y < 5`) sang trắng ven biển `#F0EDE5` theo gợi ý handoff U-70 #6.
- Kết quả cuối: 0 lỗi compile/runtime, 7/7 shader `hasError=False`, khung L1–5 5/5 PASS, render lúc nổ đỉnh L1–5 = `1.97–2.94 ms` (`< 3 ms`), tự dọn `t=4.15s: 0` debris, Reduce Motion `0.48×`/`0.55×`, hook `U-78` `OnBlockFracture` chạy sạch.
- Đã ghi report `unity/.loop/reports/research-20261218-u79.md`, 33 ảnh `unity/mac-shots/u79/`, cập nhật `QUEUE.md` (`U-79` → `awaiting test`) và `handoff.md`.

---

# notes-gemini — cập nhật PREP 2026-12-18 17:1x (`wt-gemini`, đồng bộ `cg-good-20261218-171232-43147-1206`)

## Trạng thái đồng bộ & kế hoạch PREP
- Đã gộp sạch `last_good_tag` (`cg-good-20261218-171232-43147-1206` = `29ebbefe`, gồm `U-79` PASS) vào `wt-gemini` theo luật 18/12 (không merge `ws-unity` trực tiếp).
- `U-70` (L1–5 trên đất) đã PASS trọn lô → ở lượt `GO ROLE=build` kế tiếp (có Unity MCP) sẽ chạy **`U-77-L1-5`** (chơi thật cả 5 màn L1–5 như người chơi mới trên Unity Game view `1080×1920`, đọc ở `393 px`, viết `reports/uxtest-YYYYMMDD-L1-5.md` + `metrics/feedback.csv` + ảnh `mac-shots/uxtest-L1-5/`, mở U-row lỗi cho đúng chủ).
- **Trong PREP hiện tại (không gọi Unity MCP):** chuẩn bị hoàn chỉnh bộ bản vẽ **`U-65` (3 phương án bản vẽ U6–U10, luật P2, toà đặt trên đất theo U-76)** để mở khoá `U-62` cho Claude ngay khi `wt-gemini` gộp vào `ws-unity`! Không sửa C# để tránh xung đột với lượt build của Claude (`U-75b`/`U-78`) và giữ build L1–5 nguyên trạng để chụp ảnh `U-77-L1-5`.

## Kiểm toán tĩnh UX/UI L1–5 chuẩn bị cho `U-77-L1-5` (đã đọc `Hud.cs`, `Overlays.cs`, `Screens.cs`, `UIKit.cs`, `Game.cs`, `Economy.cs`, `App.cs`, `L01–L05.json`, `PORT-NOTES.md`)

Kiểm tra nhanh sprite: **0 sprite thiếu** trên toàn bộ 21 asset UI + 3 asset `Cards/art-*` được tham chiếu bởi L1–5. Tuy nhiên phát hiện **6 điểm UX/UI cần tái hiện, chụp ảnh & phân loại mở U-row ở lượt `U-77-L1-5`:**

1. **[Nặng — Gemini Art/Copy `Overlays.cs:469`] Thẻ `NEW: BRICK` ở L4 mâu thuẫn trực tiếp với `U-70` (toà đặt trên đất):**
   - `Economy.cs:105`: `brick` mở ở `at = 4`, `line = null` → rơi về `Overlays.NewCardFallbackLine("Brick")` (`Overlays.cs:469`): **`"Tougher than wood — hit its legs!"`**.
   - Trong khi `L04 Pile Light` sau `U-70` đã bỏ cổng chân, 2 nhà gạch ngồi thẳng trên nền cát và `L04.json` `ftip` là `"Brick is tough: pile more TNT on it."`. Hướng dẫn người chơi mới "đánh vào chân" ở màn không còn chân là sai ngữ cảnh trực tiếp.
   - *Cần chụp ảnh thẻ `NEW: BRICK` ở L4 khi `Save.D.level = 0` → mở U-row Gemini sửa dòng copy khớp `U-70` (vd `"Tougher than wood — pile on more TNT!"`).*

2. **[Nặng — Claude Logic `Game.cs:75`] Toàn bộ câu bài học `ftip` mới của `U-70` ở L3, L4, L5 KHÔNG BAO GIỜ HIỆN đầu màn:**
   - `Game.cs:75`: `Hud.I.Tip(idx <= 1 && !string.IsNullOrEmpty(L.ftip) ? L.ftip : null);`
   - Claude đã viết lại `ftip` cho bước chuyển cơ chế toà trên đất + nhiều bom ở L3 (`"Big buildings: fill the ground floor with TNT."`), L4 (`"Brick is tough: pile more TNT on it."`), L5 (`"Blast two corners on one side: it tips that way."`), nhưng vì điều kiện `idx <= 1`, người chơi chỉ thấy chúng khi **THUA** (trên thẻ Lose), không thấy lúc mới vào màn (đặc biệt L3 là điểm chuyển từ 2–8 TNT đánh chân sang 18 TNT đặt dọc tầng trệt).
   - *Cần kiểm cảm nhận thực tế 5 giây đầu ở L3/L4/L5 khi không có tip → mở U-row Claude nếu thấy gây bối rối hoặc muốn hiện `ftip` cho L3–L5 tới lúc đặt TNT đầu.*

3. **[Trung bình — Gemini Art/Layout `Overlays.cs:295–305`] Nguy cơ tràn chữ `ftip` ra khỏi `tipBox` & thẻ Lose ở L3/L5:**
   - `Overlays.Lose`: `tipBox` rộng `284 px` (vùng chữ khả dụng sau padding `24` + bóng đèn `25` còn `~235 px`), nhưng `tip` lại gắn `ContentSizeFitter.horizontalFit = PreferredSize` thay vì `LayoutElement(flexibleWidth=1)` + `BestFit`/wrap!
   - Với `L03` (`46` ký tự) và `L05` (`48` ký tự: `"Blast two corners on one side: it tips that way."`), một dòng `13 px` đậm dài `~300–320 px` sẽ tràn ngang khỏi pill `ui-tip-warm`.
   - *Bắt buộc kích hoạt thẻ Lose trên L3 hoặc L5 trong `U-77-L1-5` để chụp ảnh xác minh thực tế ở `1080×1920`.*

4. **[Trung bình — Khớp thuật ngữ `Economy.cs:102` vs `Hud.cs:208,314`] Thẻ L2 dạy `"BLAST"` nhưng nút đỏ ghi `"DETONATE!"`:**
   - Thẻ mở cơ chế L2 ghi tiêu đề **`NEW: BLAST`** và câu `"Tap to place. BLAST to blow them all."`, nhưng nút kích nổ đỏ ở dock đáy (`Hud.cs:208, 314`) lại ghi **`DETONATE!`** / **`DETONATE`** (không có chữ `BLAST` nào trên HUD).
   - *Cần chụp cả cặp ảnh thẻ `NEW: BLAST` + HUD L2 (`lesson2`) để chốt đồng nhất thuật ngữ (mở U-row Gemini/Claude tuỳ hướng chọn `BLAST!` hay `DETONATE!`).*

5. **[Trung bình — Gemini Art/Layout `Overlays.cs:747–755`] Nhãn hướng dẫn `Tutor.label` (`300 px`) không kẹp biên màn hình `393 px`:**
   - `Overlays.cs:754`: `label.rectTransform.anchoredPosition = p + new Vector2(0, R + 40);` với bề rộng cố định `300 px`, không clamp theo `[-size.x/2, +size.x/2]` và vùng HUD trên. Trên `L01 Pillar Stage`, `plan[0]` nằm lệch phải `(6.9, 6.2, -1.1)` nên dòng `"Double-tap!"` / `"Double-tap the TNT!"` có nguy cơ chạm/cắt mép phải hoặc chồng `Hud.tip`.
   - Ngoài ra trên L1 sau khi qua `lesson1` (hoặc chơi lại L1 / sang đợt 2), `Hud.ShowBlast(false, ...)` ẩn luôn cả `placeHint` và không có gợi ý double-tap tới khi chờ `6.5 s` (vòng tròn không chữ).
   - *Cần chụp màn L1 ở 3 trạng thái: `lesson1` bước 1 (`"Double-tap!"`), bước 2 (`"Double-tap the TNT!"`), và đợt 2 / chơi lại L1.*

6. **[Nhẹ — Kiểm chứng thực tế khi chơi L1–5]**
   - **`Hud.cs:145–161`**: khoảng hở giữa thẻ `85%` dưới notch (`y = -115`) và `Hud.tip` (`y = -116`) chỉ là `1 px` → kiểm xem có dính viền ở `393 px` không.
   - **`Game.cs:155` (`L2 lesson2`)**: `Hud.I.PopBlast()` phóng to + nhấp nháy vàng nút `DETONATE` ngay khi vào màn lúc nút đang bị mờ (`interactable=false`, chưa đặt TNT) trong 2 s; sau đó `lesson2` chỉ yêu cầu đặt 2 TNT rồi trỏ vào nút nổ (trong khi `L02` `plan` là 8 TNT) — kiểm thực tế xem người chơi bấm nổ ở 2 TNT thì tháp có sập đã mắt và chuyển đợt 2 mượt không.
   - **`Overlays.cs:143–151` (`Cleared` `CLAIM +N`)**: nút vàng có icon video play nhưng bấm cộng ngay 2x xu miễn phí (vì `ADS_READY=false`), và sau khi bấm nút vẫn sáng bình thường không đổi trạng thái `CLAIMED`/disabled.
   - **Nhịp rương 5/5 ở L5 (`Game.cs:472–473`)**: kiểm tra toast `"Level Chest Unlocked: +100 Bonus Coins!"` không bị thẻ `LEVEL 5 CLEARED!` che (`UI.Toast` `sortingOrder = 20`) và thanh `NEXT CHEST 5 / 5` hiển thị đúng.

## Kịch bản chạy `U-77-L1-5` cho lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Sao lưu nguyên trạng `Save`** (lưu chuỗi JSON `blastRush.save.v2` để khôi phục chính xác từng byte cuối lượt), rồi đặt save người chơi mới tinh (`level = 0`, `coins = 0`, chưa xem intro/lesson nào).
2. **Chơi tuần tự như người chơi thật (không dùng `P`, dùng chạm/tap thật hoặc `Game.Tap` + bấm nút UI thật trên màn hình):**
   - **Home (cold/fresh):** chụp `00-home.png`, kiểm chữ/nút `LEVEL 1`, `AREA 1 · 1/10`, `CHEST/DAILY/BOOSTS`, dock 3 tab ở `393 px`.
   - **L1 (`Pillar Stage`):** chụp `L1-tutor1.png` (`Double-tap!`), `L1-tutor2.png` (`Double-tap the TNT!`), đặt & double-tap nổ thật, chụp `L1-boom.png`, `L1-win.png`, bấm `NEXT LEVEL`.
   - **L2 (`Spire Belfry`):** chụp `L2-card-blast.png` (`NEW: BLAST`), bấm `GOT IT`, chụp `L2-tutor-place.png`, `L2-tutor-blast.png`, đặt & bấm `DETONATE!` (kiểm luôn chơi 2 đợt nếu đợt 1 chưa đủ 85 %), chụp `L2-win.png`, bấm `NEXT LEVEL`.
   - **L3 (`Clock House` trên đất, 18 TNT):** chụp `L3-plan.png` (kiểm đọc mục tiêu 5 s đầu khi không có `ftip`), đặt kiểu người chơi nhiều đợt (đặt một cụm tầng trệt → `DETONATE!` → đặt tiếp nếu cần), kiểm thêm 1 lượt mở **Pause** (`L3-pause.png`) và 1 lượt kích **Lose** (`L3-lose.png`, chụp lỗi tràn `tipBox` nếu có), rồi thắng (`L3-win.png`) → `NEXT LEVEL`.
   - **L4 (`Pile Light` trên đất, 18 TNT, mở Gạch):** chụp `L4-card-brick.png` (`NEW: BRICK` — kiểm dòng `"hit its legs!"`), bấm `GOT IT`, chụp `L4-plan.png`, chơi thật (đặt quanh nhà gạch + chân hải đăng, 1–2 đợt), chụp `L4-boom.png`, `L4-win.png` → `NEXT LEVEL`.
   - **L5 (`Red Barn` trên đất, 22 TNT, mốc rương 5/5):** chụp `L5-plan.png`, chơi thật đặt dọc chân các silo (kiểm nhịp nổ nhiều bom, không giật/chớp, thời gian chờ), chụp `L5-boom.png`, `L5-win-chest.png` (kiểm `5 / 5` + toast `+100`), kiểm thêm thẻ Lose L5 nếu cần xác minh tràn `48` ký tự `ftip`.
3. **Đầu ra của lượt `U-77-L1-5`:**
   - Ảnh portrait `540×960` (≤ 1 MB/ảnh) trong `unity/mac-shots/uxtest-L1-5/`.
   - Báo cáo `unity/.loop/reports/uxtest-20261218-L1-5.md` chấm đủ 7 tiêu chí `U-77` (1–5) cho từng màn L1–5 + nhận xét tổng hợp 393 px + phân loại lỗi theo chủ (Gemini hình/copy vs Claude logic HUD/Screens).
   - Ghi 5 dòng UX/UI (L1–L5) vào `unity/.loop/metrics/feedback.csv`.
   - Cập nhật `unity/.loop/QUEUE.md`: thêm dòng `U-77-L1-5` (`done`) và mở U-row con cho từng nhóm lỗi đã xác minh bằng ảnh thật (ví dụ `U-77a` cho Gemini sửa `Overlays.cs`/`Hud.cs` phần nhìn + copy, `U-77b` cho Claude sửa `Game.cs` phần hiện `ftip` L3–5 / logic nếu cần).
   - Khôi phục Save nguyên trạng, thoát Play mode, không sửa code/scene/asset trong lượt `U-77-L1-5`, commit cụ thể rồi chạy `relay.sh gemini-done`.

---

## Đã hoàn thành trong PREP 2026-12-18 17:2x (`wt-gemini`, đồng bộ `cg-good-20261218-171232-43147-1206`)
- **Hoàn thành trọn bộ bản vẽ `U-65` (3 phương án P2 + concept + mặt bằng + `2-ART.md` cho `U6..U10`, toàn bộ toà đặt thẳng trên đất theo `U-76`, 0 tên công trình thật / logo):**
  - `unity/levels-gd/U6/` (`Leaning Bell`): `leaning-bell-concept.png` (819 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 15 px`), `2-ART.md` (Chọn PA1: tháp chuông tròn nghiêng 6 tầng vòng cột 45 m + dãy 4 nhà phố gạch 18–15 m, 20/20).
  - `unity/levels-gd/U7/` (`Mill Chimneys`): `mill-chimneys-concept.png` (909 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 15 px`), `2-ART.md` (Chọn PA1: xưởng dệt mái răng cưa 16+6 m + 3 ống khói 42/38/34 m + 2 lán gỗ 12 m, 20/20; lưu ý hiệu chỉnh S1/S2 lên `(±15.5, −8.5)` để gọn trong pad `r = 22 m`).
  - `unity/levels-gd/U8/` (`Star Fort` · Khó): `star-fort-concept.png` (821 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 16 px`), `2-ART.md` (Chọn PA1: pháo đài vuông cạnh 24 m xoay 20° + 4 tháp góc tròn 22 m + tháp giữ 45 m, 20/20; cạnh 24 m giữ mép ngoài `19.97 m ≤ 21 m`).
  - `unity/levels-gd/U9/` (`Wedge Tower` · Ball): `wedge-tower-concept.png` (872 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 16 px`), `2-ART.md` (Chọn PA1: toà tam giác mũi nhọn 45 m có đầu nặng tầng 10–12 & mạch rời tầng 9 + 2 nhà phụ 16 m, 20/20).
  - `unity/levels-gd/U10/` (`Twin Bridge` · Nhiều đợt): `twin-bridge-concept.png` (774 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 16 px`), `2-ART.md` (Chọn PA1: tháp đôi mái chóp 45 m nối cầu kính–gỗ tầng 8 + chợ vòm gạch chắn trước 14 m, 20/20).
- **Tổng:** 30 PNG (`≤ 909 KB` < 1 MB) + 5 `2-ART.md` đạt chuẩn `gate0.py` (`Phương án chọn` đầy đủ, 0 tên thật/đối thủ). Không chép `1-GD-SPEC.md` của Claude vào `wt-gemini` nên gộp vào `ws-unity` sạch 0 xung đột.
- **Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md` hay C#** trong PREP.

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`)
1. Chạy `python3 unity/tools/gate0.py all` xác nhận **10/10 màn (`U1..U10`) ĐẠT** (0 cảnh báo > 1 MB), cập nhật `QUEUE.md` (`U-65` → `done`, ghi kết quả `gate0.py`) và báo Claude mở khoá `U-62` trong `handoff.md`.
2. Thực thi **`U-77-L1-5`** (chơi thật L1→L5 từ Home trên Unity Game view `1080×1920`, đọc ở `393 px`, theo đúng kịch bản 6 điểm ở trên), xuất ảnh `unity/mac-shots/uxtest-L1-5/`, báo cáo `unity/.loop/reports/uxtest-20261218-L1-5.md`, cập nhật `metrics/feedback.csv` và `QUEUE.md` (mở U-row cho các lỗi đã xác minh).
3. Kiểm tra quy tắc ≤ 3 mã U mỗi lượt (`U-65` + `U-77-L1-5` = 2 mã U, rất gọn, không chạm C# để Claude không tốn lượt test nếu không cần).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 18:0x (`U-65` + `U-77-L1-5`)

## Đã hoàn thành trong lượt GO build
1. **`U-65` (`U6..U10` bản vẽ 3 PA trên đất theo `U-76`):**
   - Đã gộp sạch 30 PNG (`≤ 909 KB`) + 5 `2-ART.md` từ `wt-gemini` (`7a4de142`).
   - Xác minh `python3 unity/tools/gate0.py all` → **10/10 ĐẠT (`U1..U10`)**, 0 từ khoá tên thật/đối thủ, `refresh_unity` sạch 0 `.meta` mới, 0 lỗi Console.
   - Đã cập nhật `QUEUE.md` (`U-65` → `awaiting test`) và bàn giao trong `handoff.md` để Claude chấm và mở khoá ngay `U-62`.
2. **`U-77-L1-5` (Tester UX/UI chơi thật L1–5 trên Unity `1080×1920`, kiểm đọc ở `393 px`):**
   - Đã sao lưu save gốc (1,254 byte), đặt save mới tinh (`level=0, coins=0`), chơi tuần tự thật từ Home → L1 → L2 → L3 (+Pause +Lose) → L4 (+NEW: BRICK) → L5 (+Lose +5/5 Chest) qua `Game.Tap` + bấm nút UI thật, 0 lỗi/0 cảnh báo Console, và khôi phục byte-for-byte save gốc + thoát Play mode.
   - Đã chụp và rà mắt đủ 23 ảnh `540×960` (`406–792 KB`) trong `unity/mac-shots/uxtest-L1-5/`.
   - Đã xuất `unity/.loop/reports/uxtest-20261218-L1-5.md`, ghi 5 dòng UX/UI vào `unity/.loop/metrics/feedback.csv`, đóng `U-77-L1-5` (`done`) và mở 2 việc `proposed`: **`U-77a`** (Gemini: hình/copy/bố cục UX/UI) và **`U-77b`** (Claude: logic ftip L3–5, double-tap L1, nút CLAIM/Lose/Chest).

## Chuẩn bị lượt PREP / GO tiếp theo
- Sau khi Khai duyệt `U-77a` (hoặc Claude dựng xong lô L6–10 ở `U-62`):
  - Nếu `U-77a` được duyệt `ready` → sửa `Overlays.cs` + `Hud.cs` phần nhìn/copy (chụp trước–sau L1–5 ở `1080×1920`).
  - Khi Claude xong `U-62` (L6–10) → làm `U-43`/`U-51`/`U-59` cho L6–10 và mở `U-77-L6-10`.

---

# notes-gemini — cập nhật PREP 2026-12-18 18:1x (`wt-gemini`, đồng bộ `cg-good-20261218-180327-43147-5188`)

## 1. Trạng thái đồng bộ & lý do không sửa C#/QUEUE trong PREP này
- Đã fast-forward `wt-gemini` sạch lên `last_good_tag` (`cg-good-20261218-180327-43147-5188` = `6e558ec8`, gồm `U-65` + `U-77-L1-5` PASS; `STATE.md` có `commit_awaiting_verdict: none`).
- Mọi việc `ready` của Gemini trong `QUEUE.md` đều đã xong (`U-65`, `U-77-L1-5`, `U-79`, `U-75`, `U-73`, `U-71`, `U-72`…). `U-77a` đang ở trạng thái `proposed` (chờ Khai duyệt mới sang `ready`), và hạn mức R&D ngày 18/12 đã đủ `2/2` (`research-20261218-l6-10-u62-prep.md`, `research-20261218-m3-visual-fx-audit.md`).
- Không sửa C#, shader, asset hay `QUEUE.md` trong PREP để tránh xung đột với lượt `U-62` Claude đang dựng và không gộp code chưa duyệt vào `ws-unity`.

## 2. Kiểm toán chuẩn bị trước cho lô L6–L10 (`U-43` / `U-51` / `U-59` / `U-77-L6-10` ngay khi Claude xong `U-62`)

### A. Vùng Art (`CityBackdrop.cs:650` — `SkinLevelMaterials`)
- Hiện `SkinLevelMaterials` chỉ có nhánh `slot >= 1 && slot <= 5` → khi `U-62` đổ `L06–L10.json` vào Unity, cả 5 màn L6–10 sẽ rơi về vật liệu thô của `Sim.cs`.
- Bảng màu sẵn từ `unity/levels-gd/U6..U10/2-ART.md` §3 để áp ngay ở `U-43 (L6–10)`:
  - **L6 (`Leaning Bell`):** tháp chuông tròn đá ngà `#EBE3D2` / đế đá `#C6BFB2` / chuông đồng `#846234`; dãy 4 nhà phố gạch ấm luân phiên `#BC523A` / `#D26C4E` / `#923A2A`; mái ngói `#C25C36`.
  - **L7 (`Mill Chimneys`):** 3 ống khói gạch `#BC523A` / đế `#923A2A` / vành đỉnh `#4A586A`; xưởng dệt gạch sáng hơn `#D26C4E` + đá góc `#EBE3D2`; mái răng cưa gỗ `#B07A4A` + kính `#76A4C2`; 2 lán gỗ `#D6A872` / mái `#805430`.
  - **L8 (`Star Fort`, HARD):** tháp giữ + 4 tháp góc tròn `#BC523A`; tường thành răng cưa sẫm hơn `#923A2A` (tách rõ mục tiêu tháp góc khỏi tường bẫy); viền đá góc & bờ châu mai `#EBE3D2`; mái ngói `#C25C36`.
  - **L9 (`Wedge Tower`, Wrecking Ball):** thân toà mũi nhọn gạch vàng-đỏ `#D26C4E`; mũi bo tròn + 4 phào ngang đá kem `#EBE3D2`; đầu nặng mái mansard xám đá `#4A586A` + vòm đồng `#846234` (đọc rõ đích vung Ball ở 393 px); 2 nhà phụ `#BC523A` + mái gỗ `#B07A4A`.
  - **L10 (`Twin Bridge`, Multi-wave):** tháp đôi hậu cảnh `#BC523A` + đá góc `#EBE3D2` + chóp đá phiến `#4A586A`; chợ vòm tiền cảnh sáng hơn `#D26C4E` + mái gỗ `#B07A4A` (tách rõ lớp đợt 1 vs đợt 2); cầu nối tầng 8 gỗ `#B07A4A` + kính `#76A4C2`.

### B. Kiểm toán tĩnh UX/UI cho `U-77-L6-10` (các điểm cần tái hiện & chụp ảnh thật ở `1080×1920`)
1. **Asset & thứ tự mở khoá L9 (`Wrecking Ball`):**
   - `Cards/art-wreck.png` (`35.5 KB`) đã có đủ; `App.cs:118` chạy `Overlays.UnlockCard(Boosters.Get("wreck"))` **trước** `Game.Begin`/`Hud.Build`, nên nút booster Ball sẽ hiện ngay trên thanh phải ở L9 sau khi bấm `CLAIM ×2`.
2. **[Nghi ngờ lỗi UX L9 — Gemini `Hud.cs:273`] `Hud.ChipState(key, n, live)` đang bỏ qua tham số `live`:**
   - Khi người chơi chạm nút Wrecking Ball (`Game.cs:550`: `Hud.I.ChipState("wreck", ..., armed == "wreck")`), hàm chỉ cập nhật số lượng `n` mà không đổi khung/viền/glow trạng thái đang chọn → sau khi toast `"Tap to swing"` biến mất, người chơi không biết mình đang ở chế độ vung Ball hay đặt TNT. Cần chụp ảnh L9 lúc đang `armed = "wreck"` trong `U-77-L6-10` để xác minh và mở việc sửa.
3. **[Nghi ngờ lỗi logic L10 — Claude `Economy.cs:104` / `App.cs:120` / `Game.cs`] Mục `how = "moment"` (`id = "steps"`, `at = 10`, `"Blast again!"`) chưa có mã gọi nào:**
   - `Economy.Intros.Due` chỉ xử lý `new` và `unlock`, còn `Game.WaveEnd` chưa gọi hiển thị `"Blast again!"` sau đợt 1 ở L10. Cần xác minh thực tế khi chơi L10 2 đợt trong `U-77-L6-10` để báo Claude nếu thiếu.
4. **[Cảm giác hình L9 — `Game.cs:594–602`] Quả cầu `Ball` hiện chỉ là hình cầu xám trơn (`#3A3D45`), không dây xích và không gọi `Fx.I.Blast` / bụi khi va đập:**
   - So với `Game.Sky` (có gọi `Fx.I.Blast`), `Game.Ball` chỉ có `Caption("SMASH!")` + rung camera, chưa có bụi/mảnh va chạm từ `Fx`. Cần chụp chuỗi va chạm Ball trên L9 trong `U-77-L6-10`.
5. **L8 (`Star Fort`, Hard):** kiểm độ tương phản pháo đài gạch đỏ với vignette tím `28%` (`#7A2BC4`) và LV pill tím ở `393 px`.

### C. Phản hồi câu hỏi Claude trong `research-20261218-u78.md` §3 (`Debris` vs `Fx` U-79)
- Cả `Debris.cs` (`420` mảnh, dùng vật liệu đã skin của khối) và `Fx.cs` (`420` mảnh, 5 mesh 3D riêng) đều chạy khi nổ (`render 1.12–1.51 ms`, chưa gây tụt hiệu năng).
- Tuy nhiên ở loạt 16–20 TNT (`L3–L5`, sắp tới `L6–L10` 20–26 TNT), `Debris.Spall` (`perBlastMax = 36`) lặp trùng với `Fx.I.Blast` ở đúng tâm nổ và làm đầy nhanh ring buffer `420` của `Debris`, đẩy sớm các mảnh vỡ tấm lớn từ `Debris.Shatter`/`Knock` (`landShatter`). Đề xuất trao đổi với Claude: giữ nguyên `Shatter`/`Knock` của `Debris` (vỡ tấm lớn đúng texture khối) và cân nhắc hạ `Debris.perBlastMax` (`36 → 10–12`) để ưu tiên quỹ mảnh cho vỡ tấm lớn khi `landShatter`.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 19:0x (`U-45` chạy lại L1–5 sau `U-70`/`U-78`/`U-79`)

## Đã hoàn thành trong lượt GO build
- Không còn việc art `ready` mới của Gemini trong `QUEUE.md` (`U-77a` đang `proposed` chờ Khai duyệt; hạn mức R&D ngày 18/12 đã đủ `2/2`; `MERGED=1` từ `wt-gemini` chỉ gồm `notes-gemini.md`, 0 asset/code cần import).
- Thực thi **`U-45` (Gemini tester chơi thật L1–5 trên bản hiện tại `ab18d3da` / `cg-good-20261218-181539-43147-9635` — post `U-70`/`U-78`/`U-79`, Game view `Phone 1080×1920`, 0 upgrade, không dùng `P`, 3 lượt chơi mới/màn = 15 lượt)** và ghi đủ 15 dòng mới vào `unity/.loop/metrics/runs.csv` cho Lead đồng bộ lên Google Sheet:
  - **15/15 WIN**, `0%` nhà bảo vệ hỏng, `0` lỗi / `0` cảnh báo Console; TB điểm = **`94.3 %`** (L1: `100.0 / 89.0 / 99.6 %`, 2/4 TNT; L2: `99.8 / 100.0 / 96.2 %`, 6–10/10 TNT; L3: `100.0 / 100.0 / 100.0 %`, 13–18/18 TNT; L4: `86.0 / 90.7 / 90.2 %`, 10–13/18 TNT; L5: `85.7 / 86.4 / 97.7 %`, 13–22/22 TNT).
  - **Cải thiện rõ rệt so với mốc nền `2b5af4e` (17/12):** hết lỗi `oneBomb` L1 (`70.3%` thay vì `98.5%`), đánh vách L1 bị phạt rõ (`11.6%`), gạch L4 chịu nổ thật (`1 TNT/nhà gạch` không hạ nổi), và 1 TNT/silo ở L5 chỉ đạt `6.4%` (không còn domino 4 silo như bản cũ).
  - **Phát hiện nhỏ UX trên L3 (`Game.cs:675–676`):** khi người chơi đặt nhiều TNT liên tiếp trên các khối tầng trệt liền kề nhanh hơn `0.3 s` và cách `< 24 pt`, cơ chế double-tap kích `Blast()` sớm ở L3 (dù kho 18 TNT vẫn đủ thắng 100% ở đợt kế tiếp) — ghi chú cho Claude lưu ý cùng `U-77b`.
- Đã cập nhật trạng thái `U-45` (và dọn nhãn `done (PASS)` cho `U-75`/`U-79`/`U-65` đã PASS) trong `QUEUE.md`, khôi phục `Save` gốc byte-for-byte (`1,254` byte, khớp 100%), thoát Play mode, không sửa code/scene/asset để nhường lượt build kế tiếp cho Claude dựng `U-62` (L6–10).

---

# notes-gemini — cập nhật PREP 2026-12-18 19:0x (`wt-gemini`, đồng bộ `cg-good-20261218-181539-43147-9635`)

## 1. Đã hoàn thành trong PREP này (`U-80`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261218-181539-43147-9635` = `ab18d3da`, gồm `U-78` PASS) vào `wt-gemini`.
- **Hoàn thành trọn vẹn nghiên cứu `U-80` (Khai yêu cầu 18/12 19:0x, làm được trong PREP không cần Unity):**
  - Rà lại toàn bộ màn hình kinh tế của Đối thủ A / B / C trong `unity/.loop/run/rd-competitors/` (`mac-1208/`, `royal-smash/`, `smash-fest/`, `simcity-buildit/`, `monet-*.md`, kiểm chênh ví trực tiếp xác nhận 100 % thưởng `20/50/100` của B và `125` Daily / `50` Super Hard của A) + bổ sung tra cứu web cho Đối thủ C (`24` tiền cứng/mảnh kho, `252–288` tiền cứng mở 11 ô cửa hàng) và đối chiếu mã nguồn City Blast (`Economy.cs`, `Game.cs`, `Screens.cs`, `Overlays.cs`, `PORT-NOTES.md`, `L01–L36.json`).
  - Xuất báo cáo công khai sạch 100 % ẩn danh: **`unity/.loop/reports/research-20261218-u80.md`** (đã quét regex **`0 hits`** tên game / NPH / tiền tệ / sự kiện / URL đối thủ).
  - Xuất bảng thô có tên game & dẫn chiếu từng tệp ảnh tại thư mục nội bộ git ignore: **`unity/.loop/run/rd-competitors/economy-raw-u80.md`**.
  - **Phát hiện lõi & đề xuất:** City Blast Unity hiện lạm phát nặng sau `U-70/U-76` (`TNT Bonus = stock × 5` không trần + Rương `+100` + Daily `+50` → `51–82` xu/màn, Hồi sinh `150` xu chỉ tốn **`2.9` màn** so với `29–45` màn ở B và `56–72` màn ở A; màn Thường dư TNT trả nhiều xu hơn Hard/Boss; Upgrades `4.235` xu max sạch trước màn 70–85; `Booster Bundle` mở khoá sớm L19/L31). Đề xuất thang **`20 / 50 / 100`** (có phương án `÷2` nếu giữ gốc `10`), trần `TNT Bonus +10`, Hồi sinh **`900` xu (`+3` TNT ở L3+)** neo khớp gói `$1.99 = 1.000` xu (`12.2–17.6` màn hữu cơ), Booster `900 / 750 / 900`, Bundle `1.450` (khoá không mở sớm), Upgrades `10.800` xu trải đủ 100 màn. **Không đổi code/giá** (chỉ nghiên cứu, chờ Khai duyệt từng mục).

## 2. Lý do để `U-77a` sang lượt `GO ROLE=build` kế tiếp (không sửa `Overlays.cs` trong PREP)
- Claude đang chạy trên `ws-unity` và có **`U-77b` (`ready`, sửa `Game.cs` + `Overlays.cs`)** phối hợp trực tiếp với `U-77a` (nút BLAST hiện ngay L1, chỉnh/bỏ thẻ `NEW: BLAST` L2, `CLAIM` Win, nút cứu Lose). Sửa `Overlays.cs` trong `wt-gemini` lúc này dễ xung đột hợp nhất và lệch logic `U-77b`.
- Ở lượt `GO ROLE=build` kế tiếp (có Unity MCP, sau khi Claude xong lượt):
  1. Cập nhật `QUEUE.md`: đánh dấu **`U-80` → `done`** (ghi rõ báo cáo `reports/research-20261218-u80.md`, bảng giá đề xuất chờ Khai duyệt từng mục).
  2. Triển khai trọn vẹn **`U-77a`** (đúng chỉnh sửa của Khai 18/12 19:0x):
     - `Overlays.cs:469`: **bỏ hẳn dòng gợi ý cách chơi trên thẻ `NEW: BRICK`** (chỉ giữ tiêu đề + hình + nút `GOT IT`, không thay bằng câu mới); kiểm thẻ `NEW: BLAST` sau `U-77b` (nếu còn thì chỉnh tránh rớt từ `"all."`).
     - `Overlays.cs:295–305`: sửa tràn `tipBox` thẻ Lose (bỏ `ContentSizeFitter` ngang trên `tip`, dùng `LayoutElement(flexibleWidth=1)` + wrap nhiều dòng co giãn chiều cao).
     - `Hud.cs:208,314`: đổi nhãn `DETONATE` / `DETONATE!` → **`BLAST`** / **`BLAST!`** cho mọi màn (khớp `U-77b` nút BLAST mở từ L1).
     - `Overlays.cs:710–765` (`Tutor`) & `Hud.cs:161`: đổi cutout spotlight `Tutor` thành vòng tròn mềm (1 ảnh full-screen shader/texture có lỗ tròn feather mịn thay 4 thanh `bars` hình vuông cứng), lật bàn tay chỉ lên trên khi mục tiêu ở nửa dưới gần đáy màn hình, và tăng khe `85%` ↔ `Hud.tip` từ `1 CSS px` lên `8 CSS px` (`y = -116 → -123`).
  3. Chụp ảnh trước–sau L1–L5 ở `1080×1920`, kiểm 0 lỗi Console, commit và ghi `handoff.md`.
---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 19:4x (`U-80` done + `U-77a`)

## Đã hoàn thành trong lượt GO build
1. **`U-80`:** Đã gộp sạch báo cáo `unity/.loop/reports/research-20261218-u80.md` từ `wt-gemini` (`2424b8dc`) và đánh dấu `done` trong `QUEUE.md` (chỉ nghiên cứu, chờ Khai duyệt từng mục).
2. **`U-77a` (Sửa hình/copy/bố cục UX/UI L1–5 đúng chốt Khai 18/12 19:0x):**
   - Thêm `Assets/Resources/Shaders/TutorSpotlight.shader` (+ `.meta`) cắt lỗ spotlight vòng tròn feather mềm `24 CSS px`.
   - Sửa `Overlays.cs`: bỏ hẳn dòng gợi ý & `captionBox` thẻ `NEW: BRICK` (L4), giữ `NEW: BLAST` (L2) gọn 1 dòng (`lineCount=1`), sửa `tipBox` thẻ Lose L3/L5 wrap 2 dòng sạch (0 đè bóng đèn, 0 tràn phải), nâng cấp `Tutor` dùng spotlight tròn mềm + lật bàn tay lên trên khi trỏ nút đáy (`clippedBottom=False`) + kẹp biên ngang nhãn.
   - Sửa `Hud.cs`: đổi nhãn nút `DETONATE`/`DETONATE!` → `BLAST`/`BLAST!` (cỡ 22) cho mọi màn, tăng khe `85%` ↔ `Hud.tip` từ `1 CSS px` → `8.0 CSS px` (`y = -123`).
   - Đã kiểm Unity `1080×1920`: 0 lỗi/0 cảnh báo Console, 9/9 shader `hasError=False`, khôi phục Save gốc byte-for-byte (`1,254` byte), thoát Play mode, xuất 8 ảnh `540×960` (`unity/mac-shots/u77a/`) + báo cáo `unity/.loop/reports/research-20261218-u77a.md`, cập nhật `QUEUE.md` & `handoff.md`.

---

# notes-gemini — cập nhật PREP 2026-12-18 19:5x (`wt-gemini`, đồng bộ `cg-good-20261218-194913-47691-22692`)

## 1. Trạng thái đồng bộ & phạm vi an toàn
- Đã gộp `last_good_tag` (`cg-good-20261218-194913-47691-22692` = `3a3f19d5`, gồm `U-77a` PASS + `U-80` done) vào `wt-gemini`. **Không** gộp `ws-unity` trực tiếp và **không** sửa `Overlays.cs` / `Hud.cs` / `QUEUE.md` / `handoff.md` để tránh xung đột với lượt `U-77b` Claude đang chạy.

## 2. Đã chuẩn bị trong PREP này: `U-43` cho L6 `Leaning Bell` (vùng art: `CityBackdrop.cs` + `Fx.cs`)
Kiểm tra trực quan ảnh thật `unity/mac-shots/e459332d/L6-{plan,mid1,mid2,mid3}.png` đối chiếu bản vẽ chọn `U6/leaning-bell-elevation.png` và `L06.json` phát hiện 3 lỗi nhìn rõ:
1. **Mái 3 nhà phố B/C/D bị xám-be thô:** `g7uShin` chưa có nhánh skin ở `slot == 6` (chỉ có `slot 1..5`) nên lõi bậc mái hiện màu bê tông xám và 2 tấm dốc `kd` (`#d4b591`) hiện vàng be nhạt, lệch hẳn với mái ngói đỏ ấm `#C25C36` trong `U6/2-ART.md` và mái tháp chuông.
2. **3 nhà phố B/C/D cùng 1 sắc cam gạch đều nhau** làm cả dãy dính thành một mảng phẳng thay vì 3 sắc độ gạch Địa Trung Hải luân phiên (`U6/2-ART.md` §3).
3. **Mảnh vỡ lõi tháp chuông (`g7uBkCore`, `hide: true`) lộ khối nâu xỉn khi sập (`L6-mid2.png`, `L6-mid3.png`):** do `SkinLevelMaterials` bỏ qua `m.def.hide`, `blockMatByData[m.d]` giữ màu gốc tối của `g7uBkCore` (`#c9583a` + `tx-concrete` → nâu đục) và `Fx.Classify` rơi về `MatClass.Concrete` (bụi/mảnh xám) thay vì đá ngà `MatClass.Stone`.

**Thay đổi đã viết trong `wt-gemini` (chỉ vùng art, 0 thay đổi vật lý/collider/logic):**
- `Assets/Scripts/CityBackdrop.cs` (`SkinLevelMaterials`):
  - Mở rộng sang `slot == 6` có kiểm tên (`isLeaningBell = slot == 6 && lvlName.IndexOf("Leaning", ...) >= 0`).
  - `g7uBkCore` (`m.def.hide == true`): giữ nguyên `m.mr.enabled = false` (không hiện lõi khi nguyên vẹn), chỉ gán `m.mr.sharedMaterial = tx-stone #E4DCCA (desat 0.92)` để `blockMatByData[m.d]`, `sim.frags`, `Debris` (U-78) và `Fx` (U-79) đều ra **mảnh đá ngà** đồng bộ với vỏ tháp chuông.
  - `base` → đá ngà `#DCD2BE`; `a1mdB` → đá gờ tầng `#DED5C2`.
  - `bk` / `bkw` phân sắc theo `m.d.bid`:
    - `T` (đế tháp): gạch cổ ấm `#E6CABA (desat 0.28)` — vẫn đọc rõ là gạch để đặt bom, hài hoà với thân đá ngà phía trên;
    - `B`: gạch đất nung ấm `#FAE6DC (desat 0.00)`;
    - `C`: gạch nắng sienna sáng `#F8D2AC (desat 0.24)` tách rõ nhà giữa;
    - `D`: gạch đỏ trầm `#C8806E (desat 0.22)` neo cuối dãy (đúng `U6/2-ART.md` `#923A2A`).
  - `g7uShin` / `g7uRoof`: `tx-stone #C25634 (desat 0.95)` + `RetintKdMatches` `#D4B591 → #CE623D` (mái ngói đỏ nắng) và `#966A58 → #8E3D26` (nóc/diềm mái sẫm). Khoảng cách L1 tới ống khói nhà C (`#CC8875`: `0.318`, `#7F838B`: `0.388`, `#EDE9E2`: `0.620`) đều `> 0.14`, đảm bảo giữ nguyên màu ống khói.
- `Assets/Scripts/Fx.cs` (`Classify`): thêm `case "g7uBkCore": return MatClass.Stone;` để vụ nổ/sập thân tháp chuông phát mảnh đá & bụi đá sáng thay vì bê tông xám.
- `Assets/Resources/Shaders/TutorSpotlight.shader` (theo ghi chú Claude `test-20261218-1949.md` §4.1): đổi `Blend SrcAlpha OneMinusSrcAlpha` → `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha` (đúng chuẩn Porter-Duff của `UI/Default`). Trước đây thiếu kênh alpha riêng khiến shader ghi `alpha = 0.62×0.62 + 1×0.38 = 0.764 (195/255)` xuống backbuffer ngoài vòng spotlight, làm ảnh chụp RGBA (`L1-tutor.png`) bị pha trắng thành xám đục khi xem trên nền sáng (trong khi bản RGB `L1-tutor-full.png` tối đúng `#554A54` và lộ rõ lỗ spotlight tròn). Giờ backbuffer luôn giữ `alpha = 255`, không sửa `Overlays.cs` nên không xung đột với `U-77b`.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning`, `ShaderUtil.ShaderHasError(CityBlast/TutorSpotlight) = False` (không sinh `.meta` mới vì không thêm file asset).
2. Kiểm nhanh `TutorSpotlight.shader` ở L1 với save mới: xác nhận pixel ngoài vòng spotlight trên ảnh chụp RGBA có `alpha = 255` và màu tối rõ (`#554A54`), lỗ tròn sáng nổi bật.
3. Mở L6 (`App.PlayLevel(5)`), kiểm & chụp ảnh `unity/mac-shots/u43-L6/L6-{plan,mid,end}.png`:
   - Plan: 3 mái nhà phố chuyển ngói đỏ ấm gọn (không còn bậc xám lộ trên mái be), 3 nhà B/C/D tách tông rõ ở `393 px`, ống khói C không bị đổi màu, khung Plan giữ trong `x 0.05–0.95, y 0.10–0.90`.
   - Mid-collapse (`+2.5 s` / `+4.0 s` sau P+B): lõi tháp chuông vỡ ra mảnh đá ngà + bụi đá sáng (xoá hẳn khối nâu đục ở `e459332d/L6-mid3.png`), render `< 3 ms`, 0 lỗi Console.
4. Chấm `U-51` (ảnh game L6 cạnh `U6/leaning-bell-elevation.png`, ghi nhận chênh lệch 3 nhà trục `+x` theo ràng buộc BASE đã ghi ở `notes-claude.md`) và `U-59` (5 mục RULES §4 cho L6) vào `unity/.loop/metrics/feedback.csv`.
5. Commit, cập nhật `QUEUE.md` & `handoff.md` cho Claude chấm.

## 4. Phản hồi hình học + mỹ thuật cho ghi chú L7–L10 của Claude (`notes-claude.md:600–604`)
Để Lead/Claude đỡ tắc khi dựng `U-62` L7–L10 dưới ràng buộc `Sim.Go` (BASE chỉ đổ theo trục `+x` hoặc `+z` từ mặt thấy được ở góc 45°):
- **L7 (`Mill Chimneys`, 3 ống khói + xưởng mái răng cưa + lán gỗ):** giữ trọn bộ kiến trúc PA1 nhưng đặt **3 ống khói bên trái (`x ≈ −12`, xếp bậc dọc `z`)** đổ **`+x`** xuống xưởng mái răng cưa (`x ≈ +2`) và 1–2 lán gỗ ở rìa phải/trước. 100 % chân mặt `+x`/`+z` của cả 3 ống khói lộ sạch (`occ45` 0 che), mỗi ống khói quét thẳng 1 khoang mái răng cưa và giữ nguyên dáng công nghiệp đặc trưng của PA1.
- **L8 (`Star Fort`, Hard):** đặt 2 tháp góc lộ ở phía sau-trái (`−x` và `−z`) để mặt thấy được (`+x` / `+z`) hướng thẳng vào tháp giữ trung tâm `T` → phá mặt thấy được của tháp góc sẽ làm tháp góc đổ thẳng vào đập `T`.
- **L10 (`Twin Bridge`, Multi-wave):** chợ vòm gạch `M` chắn trước (`+z`), 2 tháp đôi `T1` (`−x`) & `T2` (`+x`) đứng sau (`−z`). Sau khi dọn `M` ở đợt 1: phá mặt `+x` của `T1` làm `T1` đổ `+x` sang `T2` kéo gập cầu nối, còn `T2` đổ `+z` ra khoảng sân vừa trống.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 20:4x (`U-43`/`U-51`/`U-59` L6 `Leaning Bell` + `U-77a` alpha)
- Đã gộp `4` commit `wt-gemini` (`dc57f1a1`), chạy `refresh_unity`: 0 lỗi compile, 0 warning `Assets/Scripts/`, 10/10 shader `hasError=False`, 0 `.meta` mới, 0 lỗi Console.
- Kiểm chứng trên Unity `Phone 1080×1920`:
  - `TutorSpotlight.shader`: test GPU ARGB32 `Global Alpha min=255 max=255`, ảnh `mac-shots/u43-L6/L1-tutor-rgba.png` tối rõ ngoài vòng tròn spotlight.
  - L6 `Leaning Bell`: khung Plan `phys x=[0.165, 0.872] y=[0.139, 0.843]`, `rend x=[0.136, 0.887] y=[0.139, 0.868]` (PASS), `maxFog=0.0%`, `PropCount=85`, `Camera.Render` = `0.69 ms` (Plan) / `0.96–1.24 ms` (lúc nổ/sập), `P+B` thắng đợt 1 `99.5%`. Mái ngói đỏ ấm, 3 nhà B/C/D tách 3 sắc độ gạch, ống khói C giữ nguyên màu, lõi `g7uBkCore` vỡ ra mảnh đá ngà vân đá + bụi đá sáng.
- Đã ghi báo cáo `reports/research-20261218-u43-L6.md`, 6 ảnh `mac-shots/u43-L6/`, chấm `U-51`/`U-59` L6 (`24.5/25`, KHỚP 4/4 toà) vào `metrics/feedback.csv`, cập nhật `QUEUE.md` & `handoff.md`, khôi phục Save gốc byte-for-byte (`447` byte) và thoát Play mode.

---

# notes-gemini — cập nhật PREP 2026-12-18 21:4x (`wt-gemini`, đồng bộ `cg-good-20261218-211628-30131-599`)

## 1. Trạng thái đồng bộ & phạm vi PREP (≤ 3 mã U, 0 Unity MCP, không sửa ngoài `.wt/gemini`)
- Đã fast-forward `wt-gemini` sạch lên `last_good_tag` (`cg-good-20261218-211628-30131-599` = `beaf94cf`, gồm `U-77b` + `U-62` L7 `Mill Chimneys` PASS; `STATE.md` có `commit_awaiting_verdict: none`).
- Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay bất kỳ file gameplay nào trong PREP để tránh xung đột với lượt Claude.
- **Trạng thái `U-86` (iPhone Mirroring qua `peekaboo`):** đã gọi thử `peekaboo/permissions` và `peekaboo/window(list, app="iPhone Mirroring")` ngay bước đầu theo chỉ dẫn `U-86`, nhưng cả 2 lệnh bị Antigravity từ chối ở lớp quyền MCP tool trong chế độ automation (`user denied permission for mcp(peekaboo/permissions)` — chưa có auto-approve cho MCP `peekaboo` trong Antigravity, dù macOS đã cấp Accessibility/Screen Recording). Đã dừng ngay việc `U-86` (không lách quyền); lượt `GO ROLE=build` tới cần ghi 1 dòng vào `NEEDS_REVIEW.md` báo Khai bật cho phép (Always Allow) các tool MCP `peekaboo` cho phiên automation nếu muốn chạy `U-86` tự động.

## 2. Đã chuẩn bị xong trong PREP này (3 mã U: `U-87`, `U-43` L7, `U-85` nghiên cứu)

### A. `U-87` (ƯU TIÊN SỐ 1 — Khai chốt 18/12 21:4x): Camera tĩnh chỉ đi theo thao tác người chơi (`Assets/Scripts/CameraRig.cs`)
- **Gỡ sạch mọi chuyển động camera tự động trong gameplay** (rút gọn `510 → 283` dòng, xoá toàn bộ biến/hàm thừa tránh warning compiler):
  - Gỡ animation mở màn tự xoay `-45°` + zoom `1.22× → 1.0×` trong `Frame()`: đặt thẳng góc mở màn chuẩn `finalYaw`, `zoomK = zoomT = zOpen = 1f` (`Opening` trả `false`, `TouchDuringOpening()` thành no-op).
  - Gỡ **TIMBER yaw drift (`-0.12 rad`)**, **TIMBER roll (`1.2°`)**, và **live TIMBER dolly (`0.85–1.12×`)**: `Timber(float dur)` thành no-op; xoá `ComputeTimberDolly()`.
  - Gỡ **fuse push-in (`0.97×`)** lúc `Count`.
  - Gỡ **boom roll** và **kick** trong `Boom()` & `SmallBoom()`.
  - Gỡ **tự trượt dọc `camFocusY` theo `standingH` & tự reset `pan → 0` khi `collapseMode == true`**: `camFocusY` chỉ đi theo `focusY + pan` (tay người chơi), không còn trượt xuống khi sập rồi trượt lên giữa các đợt!
- **Giữ nguyên 100 % chữ ký public của `CameraRig`** (`collapseMode`, `standingH`, `Setup`, `Frame`, `Opening`, `TouchDuringOpening`, `DragBegin/Move/End`, `PinchBegin/Pinch`, `Wheel`, `ResetFraming`, `Boom`, `SmallBoom`, `Timber`), giữ nguyên khung mở màn `SolvePivotAndDist` (5–95 % x, 10–90 % y), thao tác kéo xoay / pan / pinch / wheel / double-tap reset, và sương mù động `UpdateFog(D)` (`U-54`).
- **Rung màn hình khi nổ (`trauma`):** giữ nhẹ dạng dịch thấu kính `ApplyShift` (`trauma <= 0.70`, `amp <= 8 CSS px`, tắt hoàn toàn khi `reduceMotion`), tắt sạch về `0` sau `~0.25 s`, **0 thay đổi `cam.transform.position` hay `cam.transform.rotation`**.

### B. `U-43` cho L7 `Mill Chimneys` (`Assets/Scripts/CityBackdrop.cs` + `Assets/Scripts/Fx.cs`)
- Đối chiếu trực tiếp ảnh thật `unity/mac-shots/9457d52e/L7-{plan,mid1}.png` + `L07.json` + bản vẽ chọn `U7/2-ART.md` §3 phát hiện 4 lỗi nhìn rõ và đã sửa sạch:
  1. **Lán gỗ `D` (mái `g7uShin`):** sửa khối lõi bậc xám-trắng + 2 tấm dốc hồng nhạt `#E48778` sang ngói gỗ nâu trầm `#825432` / `#8B5B37` + diềm `#633E24` (khớp `U7/2-ART.md` `#805430`), vách gỗ mật ong `#E8BC84`, cột `#9A5A32`.
  2. **3 ống khói `A/B/C` (`g7uChCore`, `hide: true`):** gán vật liệu gạch nung `tx-brick #E8C4B4` cho lõi ẩn (giữ `mr.enabled = false`) để khi sập (`L7-mid1.png`) mảnh vỡ lõi là **gạch đất nung** thay vì khối bê tông màu be; đồng thời retint các vòng vỏ trụ `kd` từ hồng nhạt `#DB9A84/#C58471` sang gạch nung đậm `#C85C40` / đai `#A3442F`, vành đỉnh từ trắng kem `#EEE8DD` sang **đai sắt đá phiến sẫm `#4A586A`** (đúng `U7/2-ART.md` §3) và lòng ống khói `#3A4048`. Đế gạch ống khói `A/B/C` hơi trầm (`#DBB8AC`) để tách lớp khỏi xưởng dệt `M` sáng ấm phía sau (`#FCE2D4`).
  3. **Mái răng cưa xưởng dệt `M` (`g7uRoofM`, `hide: true`):** gán lõi vỡ `tx-wood #B47E4E` + retint `kd` (mái dốc `#5E6D7C`, đầu hồi gỗ `#B88252`, kính giếng trời `#74A8C8`, giữ nguyên tháp nước gỗ & nan trắng).
  4. **`Fx.cs` (`Classify`):** thêm `g7uChCore → MatClass.Brick` và `g7uRoofM → MatClass.RoofTile` để mảnh văng 3D & bụi nổ khớp đúng vật liệu ống khói và mái xưởng.

### C. `U-85` — Nghiên cứu & Quy chuẩn Bộ Âm Thanh ASMR (`unity/.loop/reports/research-20261218-u85.md`)
- Hoàn thành bản nghiên cứu đầy đủ (ẩn danh 100 %, `0 hits` tên/URL đối thủ): kiểm toán 14 tệp MP3 + 19 SFX toán học `AudioMan.Synth()`, chẩn đoán 5 lỗi gây rè/nhạt trên loạt `15–26 TNT` (`12` đuôi `boom` chồng tới `+18.8 dBFS`, `OnLand` câm, `SndOf` thiếu 9 key mới khiến `mdW` phát tiếng sắt `clang`), thiết kế kiến trúc chống rè 6 lớp (headroom `-2 dBFS`, chia 5 bus cứng, `boom <= 3` + `boom_chain` ngắn `0.62 s`, `Dynamic Bus Gain`, no-repeat round-robin), và bảng quy chuẩn **46 tệp WAV** tự sinh bằng DSP Python (`unity/tools/sfxgen/gen_sfx.py`) + phân vai rõ Gemini (sinh WAV + import) vs Claude (nối `AudioMan.cs`/`Game.cs`).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` ở toàn bộ file Art (không thêm asset mới nên 0 `.meta` phát sinh).
2. **Kiểm chứng `U-87` (L1–L6):** đo tọa độ `cam.transform.position`, `cam.transform.eulerAngles`, `cam.fieldOfView`, `cam.projectionMatrix` qua từng pha (`Plan` → đặt TNT → `Count` → `Boom` → `TIMBER/Settle` → giữa 2 đợt trên L3/L6): xác nhận **`Δpos = 0.000 m`, `Δrot = 0.000°` suốt đặt–nổ–sập–giữa đợt** khi không kéo tay; xác nhận `trauma` chỉ tạo lens-shift nhẹ `≤ 8 CSS px` và về `0` sau nổ (`0 px` khi `reduceMotion`); kiểm kéo xoay / pan / zoom tay vẫn chạy mượt; chụp ảnh trước–sau (`mac-shots/u87/`) + viết `reports/research-20261218-u87.md`.
3. **Kiểm chứng `U-43` L7 `Mill Chimneys` + chấm `U-51`/`U-59`:** mở L7 (`App.PlayLevel(6)`), chụp `mac-shots/u43-L7/L7-{plan,mid1,mid2,end}.png`, kiểm khung Plan `x 0.05–0.95, y 0.10–0.90`, render `< 3 ms`, xác nhận mái lán `D` nâu gỗ sạch bậc xám, 3 ống khói gạch đậm + vành đỉnh `#4A586A`, lõi vỡ `g7uChCore` ra mảnh gạch đỏ + bụi gạch đỏ, chấm `U-51`/`U-59` vào `metrics/feedback.csv` + `reports/research-20261218-u43-L7.md`.
4. **Báo cáo `U-86` vào `NEEDS_REVIEW.md`:** ghi ngắn gọn lý do MCP `peekaboo` bị chặn auto-approve trong automation để Khai duyệt quyền tool nếu muốn chạy `U-86` tự động.
5. Cập nhật `QUEUE.md` (`U-87` → `awaiting test`, `U-51`/`U-59` thêm L7, `U-85` ghi đã xong phần nghiên cứu `research-20261218-u85.md`), ghi `handoff.md` cho Claude chấm, commit gọn rồi chạy `relay.sh gemini-done`.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 22:4x (`U-87` + `U-43`/`U-51`/`U-59` L7 + `U-85` research)
- Đã gộp 3 commit PREP từ `wt-gemini` (`aaf1a90e`), chạy `refresh_unity`: 0 lỗi compile, 0 warning, 10/10 shader `hasError=False`, 0 `.meta` mới sinh, Console `0 error / 0 warning` suốt Play mode.
- **`U-87` (`CameraRig.cs`):** đã đo thực nghiệm trên Unity `Phone 1080×1920`: khung Plan L1–L7 7/7 PASS (`opening=False`, `fog=0%`, `render=0.72–2.31 ms`), camera đứng yên tuyệt đối `Δpos=0.0000 m / Δrot=0.0000° / ΔFOV=0.000°` suốt `Plan → đặt TNT → Count → Boom → TIMBER → Settle → Wave 2` (L3 & L6), `Reduce Motion = 0.0000 CSS px`, kéo xoay `+90°` / pan `-13.06 m` / wheel zoom `0.74×` / `ResetFraming` mượt. Đã xuất `reports/research-20261218-u87.md` + 10 ảnh `mac-shots/u87/`.
- **`U-43` L7 `Mill Chimneys` (`CityBackdrop.cs` + `Fx.cs`) + `U-51`/`U-59`:** `12/12` màu `RetintKdMatches` khớp 100 %, khung Plan `rend x [0.222, 0.869] y [0.147, 0.863]` PASS, `fog=0%`, `85` props, `render=0.74–2.95 ms < 3 ms`, `P+B` thắng đợt 1 `100.0 %`, lõi vỡ `g7uChCore` ra mảng gạch đỏ vân gạch + bụi gạch đỏ cực đẹp. Chấm `U-59` L7 = `24.5/25` vào `metrics/feedback.csv`, xuất `reports/research-20261218-u43-L7.md` + 5 ảnh `mac-shots/u43-L7/`.
- **`U-85`:** báo cáo nghiên cứu & quy chuẩn 46 WAV ASMR (`reports/research-20261218-u85.md`) đã gộp lên `ws-unity`; lượt PREP/build kế tiếp sẽ làm skin `U-43` cho L8 `Star Fort` (đã PASS `cg-good-20261218-220434`) và viết bộ sinh DSP WAV `U-85`.
- **`U-86`:** đã ghi 1 dòng vào `NEEDS_REVIEW.md` báo Khai duyệt Always Allow cho MCP `peekaboo` trong automation.
- Đã khôi phục Save gốc byte-for-byte (`509` byte), thoát Play mode, cập nhật `QUEUE.md` + `handoff.md`.

---

# notes-gemini — cập nhật PREP 2026-12-18 22:5x (`wt-gemini`, đồng bộ `cg-good-20261218-220434-50748-24429`)

## 1. Trạng thái đồng bộ & phạm vi PREP (≤ 3 mã U, 0 Unity MCP, không sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261218-220434-50748-24429` = `84028d97`, gồm `U-62` L8 `Star Fort` PASS) vào `wt-gemini` (`0` xung đột). **Không** merge `ws-unity` vì `STATE.md` đang có `commit_awaiting_verdict: 3637a376` (Claude đang chấm lượt `U-87` + `U-43 L7` của Gemini).
- **Không** sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay bất kỳ file gameplay nào trong PREP.

## 2. Đã chuẩn bị xong trong PREP này (3 mã U, 100 % trong vùng `ART`)

### A. `U-43` cho L8 `Star Fort` (Hard) (`Assets/Scripts/CityBackdrop.cs` + `Assets/Scripts/Fx.cs`)
- Đối chiếu trực tiếp ảnh thật `mac-shots/6c849710/L8-{plan,mid1,mid2}.png` + `L08.json` + bản vẽ chọn `U8/2-ART.md` §3:
  1. **4 tháp góc tròn `A/B/C/D` (`g7uChCore`, `hide: true`):** gán lõi ẩn `tx-brick #EBC6B4` (vỡ ra mảnh gạch thay vì khối bê tông be), retint thân trụ `kd` từ hồng đào nhạt `#D8A993` sang gạch nung ấm `#C86A4D` (`spec=0.04`), đai/răng cưa `#A7523A`, cổ đá `#ECE4D3`, **đổi 2 mái nón từ xám nhựa lóa trắng `#97A3B6/#8793A6` sang mái ngói đỏ ấm `#C45334/#9E3E26` (`spec=0.03` khử lóa nhựa)**, cờ cam `#F26A1B`.
  2. **Tháp giữ trung tâm `T` 45 m (`g7uBkCore`, `hide: true`):** gán lõi ẩn `tx-brick #E6BEAC`, retint tường thân `#C26246`, phào/răng cưa `#9D4B34`, cổ đá `#EDE5D4`, chóp mái ngói đỏ `#C45334` (`spec=0.03`), cờ cam `#F26A1B`.
  3. **Chân tháp & tường thành thấy được (`slot == 8`):** bớt chói đỏ cam ở đế `A/B/C/D` (`#EAC2B0`, `desat 0.14`) và đế `T` (`#E0B4A0`, `desat 0.18`) để ăn khớp mượt với thân tháp phía trên; **tách tối 2 tường thành răng cưa `F/L` (`#B47260`, `desat 0.28` + răng cưa `#9C4A36`)** theo `U8/2-ART.md` §3 giúp 4 tháp góc & tháp giữ nổi bật rõ là mục tiêu ở cỡ `393 px`.
  4. **`Fx.cs` (`Classify(Member)`):** thêm kiểm tra thông minh cho `g7uBkCore` theo texture đang gán (`tx-brick` → `MatClass.Brick` trên L8; giữ nguyên `tx-stone` → `MatClass.Stone` trên L6 `Leaning Bell`).

### B. `U-36` — Thêm ít cây & chi tiết nhỏ cho nền bớt trống (`Assets/Scripts/CityBackdrop.cs`)
- Đúng chốt Khai 18/12 21:0x ("không làm vòng phố diorama; giữ nền hiện tại nhưng thêm ít cây / chi tiết nhỏ để nền không trống hoàn toàn, không che toà, không nặng máy"):
  - Thêm hàng cây công viên xa (`vMidGrove3 = vTrees + 74 m`, thưa tự nhiên) xoá dải cỏ trống sát chân trời thấy ở L3/L7/L8.
  - Thêm 8 bụi cây công viên tầm trung sau hàng rào (`vTrees + 6.5..17.5 m`) làm mềm chân hàng cây và nhà xa.
  - Thêm cụm bụi/ghế/trụ nước/cây nhỏ ở 2 góc rìa tiền cảnh ngoài cùng (`|u| >= max(curFootR + 5.2, 0.84 * curLotR)`, giữ trống tuyệt đối hành lang giữa trước công trình → `0 %` che khuất).
  - Toàn bộ gộp vào đúng 1 draw call `AtlasProps` sẵn có (`0` draw call mới, `~26` quad thêm).

### C. `U-85` — Công cụ sinh DSP 64 file âm thanh ASMR (`Assets/Editor/SfxGenerator.cs`)
- Nằm trọn trong `Assets/Editor/` (hợp lệ trong vùng `ART` của `relay.sh`), không phụ thuộc thư viện ngoài, tự sinh đủ **64 tệp WAV** (toàn bộ 28 nhóm sự kiện trong `reports/research-20261218-u85.md` §5, 44.1 kHz, 16-bit PCM Mono, `Peak ≤ -2.0 dBFS`, loại DC, fade-in/out không tách click) bằng mô phỏng âm học vật lý (modal resonator banks, Poisson micro-impact trains, biquad filters, sub-bass chirp + hài loa điện thoại + soft tanh).
- Có sẵn `CityBlast.EditorTools.SfxGenerator.VerifyAllInMemory()` (kiểm toán âm học 64/64 clip trong RAM, không ghi ổ đĩa) và `[MenuItem("CityBlast/Generate ASMR SFX (U-85)")]` (`GenerateAll()` kèm tự cấu hình `AudioImporter` Vorbis Q70, giữ nguyên `forceToMono=false` để Unity không auto-normalize phá headroom `-2 dBFS`).
- **LƯU Ý CỔNG QUAN TRỌNG CHO LƯỢT `GO ROLE=build` TỚI:**
  - `relay.sh:61` hiện khai báo `ART="... Resources/UI/ Home/ Cards/ Fonts/ Shaders/ Editor/ ..."` — **KHÔNG có `Assets/Resources/Audio/`**!
  - Vì vậy ở lượt `GO ROLE=build` tới, **KHÔNG commit file `.wav` vào `Assets/Resources/Audio/SFX/`** nếu `relay.sh` chưa thêm `$A/Resources/Audio/` vào `ART` (sẽ bị tính FAIL ngoài vùng!).
  - Thay vào đó: (1) `refresh_unity` + commit `Assets/Editor/SfxGenerator.cs.meta`; (2) chạy `SfxGenerator.VerifyAllInMemory()` ghi bảng kiểm toán 64/64 clip vào report; (3) ghi vào `NEEDS_REVIEW.md` + `handoff.md` đề nghị Khai/Lead thêm `$A/Resources/Audio/` vào `ART` của `relay.sh` HOẶC để Claude bấm/gọi `SfxGenerator.GenerateAll()` ngay trong lượt `U-85b` nối `AudioMan.cs`/`Game.cs` (vùng của Claude bao trọn `Assets/*`).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` trên `CityBackdrop.cs`, `Fx.cs`, `SfxGenerator.cs` → commit ngay `Assets/Editor/SfxGenerator.cs.meta`.
2. **Kiểm `U-43` L8 `Star Fort` + chấm `U-51`/`U-59`:** mở L8 (`App.PlayLevel(7)`), chụp `mac-shots/u43-L8/L8-{plan,mid1,mid2,end}.png`, kiểm khung `x 0.05–0.95, y 0.10–0.90`, `Camera.Render < 3 ms`, xác nhận 4 mái nón + chóp tháp giữ chuyển ngói đỏ không lóa, thân tháp gạch nung hài hoà, tường thành `F/L` tối hơn rõ ràng, lõi vỡ `g7uChCore`/`g7uBkCore` ra gạch đỏ + bụi gạch đỏ; ghi `metrics/feedback.csv` + `reports/research-20261218-u43-L8.md`.
3. **Kiểm `U-36`:** chụp L1, L3, L7, L8 (`mac-shots/u36/`), xác nhận cây công viên xa lấp gọn khoảng trống chân trời và cụm góc rìa tiền cảnh không che bất kỳ cột/toà nào, số draw call không tăng, `Camera.Render < 3 ms`.
4. **Kiểm `U-85`:** chạy `CityBlast.EditorTools.SfxGenerator.VerifyAllInMemory()` qua Unity MCP `execute_code`, ghi kết quả 64/64 PASS (`Peak ≤ -2.0 dBFS`, `DC < 1e-3`, tổng dung lượng) vào `reports/research-20261218-u85.md` (mục phụ lục kiểm toán DSP) + ghi lưu ý vùng `Assets/Resources/Audio/` vào `NEEDS_REVIEW.md` & `handoff.md`.
5. Cập nhật `QUEUE.md` (`U-43`/`U-51`/`U-59` thêm L8, `U-36` → `awaiting test`, `U-85` cập nhật đã có `SfxGenerator.cs` sẵn sàng sinh 64 WAV), ghi `handoff.md`, thoát Play mode, commit cụ thể rồi `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-18 23:4x (`U-43` L8 + `U-36` + `U-85` DSP audit)
- Đã gộp `6` commit PREP từ `wt-gemini` (`d84f0d22`), chạy `refresh_unity`: **0 error / 0 warning** trên toàn bộ vùng Art (`CityBackdrop.cs`, `Fx.cs`, `SfxGenerator.cs`), `9/9` shader `hasError=False`, commit ngay `Assets/Editor/SfxGenerator.cs.meta` (`030f253e`), Console `0 error / 0 warning` suốt Play mode.
- **`U-85` (`Assets/Editor/SfxGenerator.cs`):** chạy kiểm toán `VerifyAllInMemory()` phát hiện 9 clip siêu ngắn bị dư DC `1.0–1.8e-3` sau cửa sổ fade → đã sửa trong `SfxGenerator.Master()` bằng khử DC có trọng số cửa sổ cosine (`e10b7895`), đạt **`64/64 PASS`** (`dur 31.41 s`, `raw 2.64 MB`, `peak [-3.20, -2.10] dBFS`, `maxDC = 2.5E-9`, 0 click). Không ghi 64 `.wav` do `relay.sh:61` chưa có `Assets/Resources/Audio/` trong `ART`; đã bổ sung §7 vào `reports/research-20261218-u85.md` và ghi `NEEDS_REVIEW.md` 23:47 để Claude chạy `SfxGenerator.GenerateAll()` ở `U-85b` hoặc Khai mở vùng `Resources/Audio/`.
- **`U-43` L8 `Star Fort` + `U-51`/`U-59`:** kiểm Unity `Phone 1080×1920` — `107/107` lõi ẩn gắn `tx-brick`, `14` màu `RetintKdMatches` khớp 100 % (0 sót mái xám lóa `#97A3B6`), khung Plan `rend x [0.149, 0.883] y [0.148, 0.867]` PASS, `maxFog = 0.0 %`, `Camera.Render = 0.58–0.69 ms`, `P+B` thắng đợt 1 **`97.2 %`** (`58/58` và `56/60` frags gạch đỏ, `camPos` đứng yên tuyệt đối). Chấm `U-51`/`U-59` L8 = `24.5/25` (KHỚP 5/5 công trình chính) vào `metrics/feedback.csv`, xuất 4 ảnh `mac-shots/u43-L8/` + `reports/research-20261218-u43-L8.md`.
- **`U-36` (Cây công viên xa & chi tiết rìa nền):** kiểm L1/L3/L7/L8 — `PropCount = 93`, vẫn đúng `2` MeshRenderer batch (`0` draw call mới), `atlasTris = 708–716`, `Camera.Render = 0.61–0.68 ms`, `0 %` che khuất, khung 4/4 PASS, ảnh `mac-shots/u36/`.
- Đã khôi phục Save gốc byte-for-byte (`509` byte), thoát Play mode, cập nhật `QUEUE.md` & `handoff.md`.
- **Chuẩn bị lượt PREP kế tiếp:** khi `cg-good-*` mới có L9 `Wedge Tower` PASS (đã PASS `cg-good-20261218-231133`), làm **`U-43` skin + `U-51`/`U-59` cho L9 `Wedge Tower`** (`CityBackdrop.cs` + `Fx.cs`)!

---

# notes-gemini — cập nhật PREP 2026-12-18 23:5x (`wt-gemini`, đồng bộ `cg-good-20261218-234927-50748-3893`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U, 0 Unity MCP, không sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` mới nhất (`cg-good-20261218-234927-50748-3893` = `e9c707c3`, gồm `U-43 L8` + `U-36` + `U-85` PASS và `U-62` L9 `Wedge Tower` PASS) vào `wt-gemini` (`STATE.md` có `commit_awaiting_verdict: none`; gỡ xung đột `notes-gemini.md` sạch để lượt GO tiếp theo gộp không bị kẹt).
- **Không** sửa `SfxGenerator.cs`, `Hud.cs`, `Overlays.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay bất kỳ file gameplay nào trong PREP để đảm bảo `0` xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity` (Claude đang chạy lượt build `U-62` L10 + `U-82` có sửa `Overlays.cs`/`Screens.cs`).

## 2. Đã chuẩn bị trong PREP này: `U-43` cho L9 `Wedge Tower` + sửa góp ý `Fx.Classify` (100 % vùng `ART`)
Đối chiếu trực tiếp ảnh thật `mac-shots/9f9d955f/L9-{plan,mid1,mid2,ball-mid}.png` + `L09.json` + bản vẽ chọn `unity/levels-gd/U9/2-ART.md` §3 (`wedge-tower-concept.png`), đã xử lý 4 nhóm lỗi nhìn thấy rõ (đã kiểm toán script L1 color collision: `0` trùng/nhảy màu):
1. **Thân toà mũi nhọn `W` (`g7uWgCore`, `hide: true`, 60 khối):**
   - Gán lõi ẩn `tx-brick #EBC6B2 (desat 0.10)` để mảnh vỡ lõi khi sập (`sim.frags`, `Debris` U-78) ra **gạch đất nung** thay vì khối bê tông tối `#c9583a`.
   - Retint `kd` (kiểm toán 100 % không trùng lặp L1, giữ nguyên 24 ô cửa sổ sáng ấm `#fff2d1`): mảng tường gạch `#D59D87 → #CC684A` (`spec=0.04`), 72 ô kính cửa sổ từ xám bê tông `#8794A0 →` kính xanh đá phiến `#527E9B` (`spec=0.14`), mũi bo tròn `#E8E0CF → #E6DDC9` & phào kem `#F6F0E4 → #F2EBDC` (`spec=0.04`).
2. **Đầu toà nặng `W` (`g7uWgHead`, `hide: true`, 20 khối — mục tiêu Wrecking Ball):**
   - Gán lõi ẩn `tx-stone #EAE2D0 (desat 0.90)` để khi Ball đập gãy tầng 10–12, mảnh vỡ lõi là **đá vôi kem** khớp lớp đá tầng đỉnh.
   - Retint `kd`: 12 ô cửa sổ đỉnh `#8794A0 → #466E8B` (`spec=0.14`), 4 khối mái mansard từ xám nhạt `#9CA7B0 →` **đá phiến sẫm `#4A586A`** (`spec=0.04`, đọc rõ độ nặng ở 393 px), vòm đỉnh từ xanh bạc hà `#A3CDC0` / cổ `#8FB8AB →` **đồng cổ `#96703E` (`spec=0.12`) / `#6E502B` (`spec=0.08`)** đúng `U9/2-ART.md` §3, cờ đỉnh `#E58075 → #F26A1B`, phào/vòm đá `#E8E0CF → #E4DAC6` & `#F6F0E4 → #EFE7D6`.
3. **Tầng trệt `W` & 2 nhà phố phụ `A/B` (`slot == 9`):**
   - `W` (`bk`/`bkw`): hạ gắt đỏ tươi ở đế sang gạch ấm `#ECC8B4 (desat 0.14)` ăn khớp thân 10 tầng phía trên; retint kính cửa hàng tầng trệt `#8794A0 → #4A7494` (`spec=0.14`) và viền gạch `#C08A77 → #B86146`.
   - `A` (`#D6A290`, `desat 0.18`) & `B` (`#DFAC96`, `desat 0.16`): hạ độ chói thành 2 sắc gạch trầm hơn `W` để tôn khối mũi nhọn trung tâm (đúng `U9/2-ART.md` §3).
   - **Mái `g7uShin` của `A` và `B`:** sửa bậc mái xám-be thô & 2 tấm dốc vàng nhạt sang **ngói đỏ ấm `#B24E32` / `#C65C39` + diềm `#8B3B24`** (`spec=0.02–0.03`), khớp `wedge-tower-concept.png`; giữ nguyên ống khói gạch nhà `B` (`#CC8875/#7F838B/#EDE9E2`, khoảng cách L1 ≥ `0.318`).
4. **`Assets/Scripts/Fx.cs` (`Classify(Member)` & `Classify(MatDef)`):**
   - Thêm `g7uWgCore → MatClass.Brick` (mảnh & bụi gạch đỏ khi thân toà sập) và `g7uWgHead → MatClass.Stone` (mảnh & bụi đá sáng khi Wrecking Ball đập đầu toà).
   - **Khắc phục góp ý Claude `test-20261218-2349.md` §4.1–4.2:** chuyển `Classify(Member)` sang hàm instance dùng `simRef.L.slot == 8` + tên chứa `"Star"` thay vì đọc `m.mr.sharedMaterial.mainTexture.name` → **0 cấp phát chuỗi (zero-alloc)** trong vòng nổ và **100 % `g7uBkCore` của L8 luôn giữ `MatClass.Brick`** kể cả sau khi khối vỡ/huỷ `mr` (giữ nguyên L6 `Leaning Bell` là `MatClass.Stone`).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` trên `CityBackdrop.cs` & `Fx.cs` (không thêm asset mới nên `0` `.meta` phát sinh).
2. **Kiểm `U-43` L9 `Wedge Tower` + chấm `U-51`/`U-59`:**
   - Mở L9 (`App.PlayLevel(8)`), kiểm & chụp `unity/mac-shots/u43-L9/L9-{plan,mid1,ball-mid,end}.png`:
     - Plan: kiểm khung `x 0.05–0.95, y 0.10–0.90`, `maxFog = 0.0 %`, `Camera.Render < 3 ms`, xác nhận 100 % màu `RetintKdMatches` khớp (`vòm đồng`, `mansard xám đá #4A586A`, `cửa sổ kính xanh đá`, `mái ngói đỏ A/B`, ống khói nhà `B` giữ nguyên màu, tầng trệt `W` ăn khớp thân).
     - Collapse (`P+B` & 1 cú `Wrecking Ball`): xác nhận mảnh lõi `g7uWgCore` là gạch đỏ + bụi gạch đỏ, mảnh lõi `g7uWgHead` là đá vôi kem + bụi đá sáng, camera đứng yên `Δpos = 0.0000 m`, `0` lỗi Console.
   - Kiểm nhanh L8 sau sập: xác nhận 100 % lõi `g7uBkCore` phân loại `MatClass.Brick` cả khi `mr == null` (đóng góp ý `test-20261218-2349.md` §4).
   - Ghi báo cáo `unity/.loop/reports/research-20261218-u43-L9.md`, chấm `U-51` & `U-59` L9 vào `unity/.loop/metrics/feedback.csv`, cập nhật `QUEUE.md` & `handoff.md`.
3. Khi Claude hoàn tất **L10 `Twin Bridge`** (`U-62` trọn lô L6–10) và **`U-82`** (thẻ Win bỏ ô `TNT BONUS` còn 1 ô `CLEAR` + gỡ Upgrades):
   - Lượt kế tiếp kiểm phần nhìn thẻ Win/Shop `U-82` nếu cần cân giữa, làm `U-43` L10, và mở **`U-77-L6-10`** (giữ ≤ 3 mã U mỗi lượt).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 01:0x (`U-43`/`U-51`/`U-59` L9–L10 + `Fx.Classify` L8 + `U-77-L6-10`)
- Đã gộp `4` commit `wt-gemini` (`cd7f47a3`), chạy `refresh_unity`: **0 error / 0 warning**, `10/10` shader `hasError=False`, `0` `.meta` mới, Console `0 error / 0 warning` suốt Play mode.
- **`U-43` L9 `Wedge Tower` + `Fx.Classify` L8 (`6dc8aad6`):** kiểm chứng Unity `1080×1920` — `L6/L8 g7uBkCore` (`mr!=null` & `mr==null`) = `Stone/Stone` & `Brick/Brick` (0-alloc), L9 `60/60 g7uWgCore` (`tx-brick`) & `20/20 g7uWgHead` (`tx-stone`), khung `rend x [0.170, 0.834] y [0.199, 0.863]`, `fog 0%`, render `1.59–2.37 ms`, `Δpos=0.0000 m`, P+B `99.7%`, chấm `U-51`/`U-59` = `24.5/25`, xuất `reports/research-20261219-u43-L9.md` + 5 ảnh `mac-shots/u43-L9/`.
- **`U-43` L10 `Twin Bridge` (`ff4435cd`):** skin `CityBackdrop.cs` & `Fx.cs` — `162/162 g7uTwCore` (`tx-brick`), `6/6 g7uRoofK` (`tx-wood`), 2 chóp đá phiến lì `#4A586A/#3A4656`, mái gỗ chợ `#B07646`, sàn `a1mdB` đá kem ấm, cầu gỗ `#A86E3E`; khung `rend x [0.143, 0.933] y [0.184, 0.814]`, render `1.32–1.71 ms`, 2 đợt `92.5%`, chấm `U-51`/`U-59` = `25/25`, xuất `reports/research-20261219-u43-L10.md` + 5 ảnh `mac-shots/u43-L10/`. Hoàn tất 100 % skin `U-43` trọn lô L6–L10!
- **`U-77-L6-10` (`8375bcfb`):** chơi thật toàn bộ lô L6–L10 từ Home (`level=5, coins=200`), chụp 22 ảnh `mac-shots/uxtest-L6-10/`, xuất `reports/uxtest-20261219-L6-10.md` + 5 dòng UX/UI `metrics/feedback.csv`, mở `U-77c` (Gemini `proposed`: armed chip `Hud.ChipState`, thu gọn `clearPill`, toast rương L10) và `U-77d` (Claude `proposed`: `"Blast again!"` `steps` L10, dây xích + `Fx.Blast` `Game.Ball`, nhãn khoá booster Shop, `Fx.I.Clear()` ở `App.EndLevel()`).
- Khôi phục Save gốc byte-for-byte (`len=509, exactMatch=True`), thoát Play mode (`isPlaying=False`).
- **Chuẩn bị lượt PREP kế tiếp:** chờ Khai duyệt `U-77c` hoặc Claude lên spec `U11..U15` (của `U-83`) để bắt đầu bản vẽ 3 PA (`U-49`/`U-65`) cho lô L11–L15!

---

# notes-gemini — cập nhật PREP 2026-12-19 01:1x (`wt-gemini`, đồng bộ `cg-good-20261219-002515-50748-7214`)

## 1. Trạng thái đồng bộ & phạm vi an toàn (0 Unity MCP, 0 sửa C#/QUEUE)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-002515-50748-7214` = `a1c3cdd9`, gồm `U-62` L10 `Twin Bridge` + `U-82` economy PASS) vào `wt-gemini` (`0` xung đột). **Không** merge `ws-unity` trực tiếp vì `STATE.md` đang có `commit_awaiting_verdict: 75ac22b9` (Claude đang chấm lượt `U-43 L9–10` + `U-77-L6-10` của Gemini).
- **Không** sửa bất kỳ file C# (`CityBackdrop.cs`, `Fx.cs`, `Hud.cs`, `Overlays.cs`, `Screens.cs`), `QUEUE.md`, `handoff.md`, `DAILY.md` hay `NEEDS_REVIEW.md` để đảm bảo `0` xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity` (xung đột `notes-gemini.md` nếu có sẽ được `relay.sh` `auto_resolve_docs` union-merge tự động).

## 2. Đã chuẩn bị xong trong PREP này (`U-83` L11–L30 Art/Readiness R&D #1 ngày 19/12)
- Xuất báo cáo kiểm toán tĩnh đầy đủ **`unity/.loop/reports/research-20261219-u83-L11-30-art-plan.md`** (100 % số đo trực tiếp từ `L11–L30.json`, `bots.csv`, `Sim.cs`, `Fx.cs`, `HybridCasualToy.shader`, `Economy.cs`, `Overlays.cs`, `LANDMARKS.md`; sạch 0 tên game/công trình có thật):
  1. **Kiểm toán 20 màn `L11–L30.json` theo chuẩn `U-83`:** `8/20` màn `< 15` TNT (`L19/20/21/22/23/26/27/30`, Boss L30 chỉ `6` TNT), `17/20` màn fail bãi vàng `U-52` (`5` màn `pad=null` tràn tới `+15.7 m`), `14/20` màn thấp hơn `RULES §4` (`gạch ≥ 45 m`, `bê tông+ ≥ 60 m`), `3` màn quá `450` khối (`L13: 451`, `L15: 536`, `L29: 468`), `L12–L17` quá nặng `kd` (`2,377–4,177` mảnh, chứa `3,742/3,798 = 98.5 %` mảnh `prism` lộn mặt) → khuyến nghị dựng mới sạch bằng `g7u*` trên đất (`150–320` khối, `padR 18–22 m`) như lô `L6–L10`.
  2. **Lỗi sót `U-75b` ở `Sim.cs:242–243`:** `a1mdB`, `mdB` (`329` khối L11–29), `mdC` (`99` khối L21–29), `a1mdC` (`6` khối L18) đều khai báo `bond="steel"` nên bị dòng `242` (`b == "steel"`) chặn trước dòng `243`, mang vân thép `tx-steel` thay vì gạch/bê tông — chỉ cần đổi thứ tự 1 dòng trong `Sim.TexKeyFor`.
  3. **Phân bổ 6 mục `LANDMARKS.md` còn trống** (`#1, #2, #5, #6, #8, #10`) cho 4 lô `L11–15 / L16–20 / L21–25 / L26–30`, kèm bảng màu `393 px`, quy tắc bố cục `+x / +z` cho Nhà xanh (`keep` L15–L16) và lưu ý giữ nguyên khóa `kwall`/`tank` để `HybridCasualToy.shader` tự chạy `isKeep`/`isBarrel`.
  4. **Kiểm toán Asset UI/Card/VFX cho `L11–L30`:** đủ `card-keep`, `art-net`, `card-concrete`, `card-barrels`, `card-steel`, `9 MatClass` `Fx.cs`; phát hiện thiếu **`card-glass.png`** (nếu bật intro Kính L20/L23) và câu copy **`"Heavy slabs — target the supports!"`** ở `Overlays.cs:478` (`NEW: CONCRETE`) mâu thuẫn với toà trên đất `U-76`.

## 3. Kế hoạch cho lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Chạy ngay `U-45` cho lô `L06–L10`** (không sửa code nếu chưa có việc Art `ready` khác): lưu & khôi phục Save gốc byte-for-byte, chơi thật **3 lượt mới/màn × 5 màn = 15 dòng** vào `unity/.loop/metrics/runs.csv` (L6 Leaning Bell `20 TNT`, L7 Mill Chimneys `24 TNT`, L8 Star Fort HARD `22 TNT`, L9 Wedge Tower `20 TNT` + Ball, L10 Twin Bridge `26 TNT` nhiều đợt), kiểm 0 lỗi Console, thoát Play mode.
2. **Nếu Khai đã duyệt `U-77c` → `ready`:** triển khai luôn trong lượt (armed chip `Hud.ChipState` + hint `"Tap building to swing!"`, thu gọn `clearPill` thẻ Win sau `U-82`, chỉnh vị trí/copy toast rương `5/5` L10).
3. **Nếu Claude đã đẩy phiếu `U11..U15` (`U-83`):** chuyển ưu tiên sang vẽ trọn bộ 3 PA (`U-49`/`gate0.py`) cho `U11..U15` dựa theo §2 của `research-20261219-u83-L11-30-art-plan.md`.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 01:5x (`U-23v` + `U-88` U11–U15)
- Đã gộp `3` commit PREP (`c0ebcaea`, chứa `reports/research-20261219-u83-L11-30-art-plan.md`), `refresh_unity`: 0 lỗi compile, 0 warning, 0 `.meta` mới sinh.
- **`U-23v` (`dd9c9445`, `Overlays.cs` phần nhìn `PreLevel`):** thu gọn khoảng trống dưới ribbon (`332×316`), ribbon Boss vàng (`ui-ribbon-wide`) vs Hard tím (`ribbon-hard` viền `#3D1268`), khay chìm `ui-pill-ice` tự căn dọc theo `anyLocked`, ô khoá `ui-node-lock` + pill `"Lv.N"` (`ui-pill-node-label`), ô chọn huy chương vàng `ui-node-boss-cur` (xoá bệt nâu ô-liu), badge số tròn `ui-badge-stock-navy`, đưa `tiles` vẽ trên `playWrap` để tay dạy `ic-hand` không bị `PLAY` che. Kiểm Unity 4 trạng thái (`L8-locked`, `L18-hand`, `L18-picked`, `L30-boss`), callback ✕/PLAY nguyên vẹn, 0 lỗi Console, 4 ảnh `mac-shots/u23v/`, Save khôi phục chính xác byte-for-byte (`509` byte), thoát Play mode.
- **`U-88` (`b76ba2e3`, `unity/levels-gd/U11..U15/`):** hoàn thành trọn bộ **30 PNG** (`176–812 KB ≤ 1 MB`: 5 concept 3/4 nắng sáng + 15 mặt đứng 3 PA `1 m = 15 px` + 5 mặt đứng chọn + 5 mặt bằng `1 m = 16 px` có bãi vàng `r = 18 m` & mũi tên đổ `+X/+Z` & toà xanh `K` ở U15) + **5 `2-ART.md`**, 0 từ khoá tên thật/đối thủ; `python3 unity/tools/gate0.py U11 U12 U13 U14 U15` **5/5 ĐẠT**, `gate0.py all` **15/15 ĐẠT** (mở khoá Claude dựng `U-83` L11–L15).
- **Kế hoạch lượt tiếp theo:** chạy `U-45` chơi thật lô L6–L10 (`15` dòng vào `metrics/runs.csv`), kiểm `U-77c` nếu Khai duyệt, và bám sát skin `U-43` / chấm `U-51`/`U-59` khi Claude bắt đầu dựng L11–L15 (`U-83`).

---

# notes-gemini — cập nhật PREP 2026-12-19 02:1x (`wt-gemini`, đồng bộ `cg-good-20261219-012305-50748-18132`)

## 1. Trạng thái đồng bộ & phạm vi an toàn (0 Unity MCP, 0 sửa C#/QUEUE/CSV)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-012305-50748-18132` = `538d87f7`, gồm `U-23a` + phiếu `U11..U15` PASS) vào `wt-gemini` (`0` xung đột). **Không** merge `ws-unity` trực tiếp vì `STATE.md` đang có `commit_awaiting_verdict: d6c9e9cf` (Claude đang chấm lượt `U-23v` + `U-88` của Gemini).
- **Không** sửa bất kỳ file C#, shader, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay `metrics/feedback.csv` trong PREP để bảo đảm `0` xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity`.

## 2. Đã chuẩn bị xong trong PREP này (`R&D #2` ngày 19/12 + kiểm toán hình học `U-44` cho `U11..U15`)
- Xuất báo cáo **`unity/.loop/reports/research-20261219-u44-U11-15-geom-audit.md`** (hiệu chuẩn công thức 45° $\Delta_{\text{vis}} = \text{gap}_x(A, B) - (B.z_{\max} - A.c_z)$ trên `L06/L07/L09` PASS, port chính xác `CameraRig.Frame()` + raycast 12 mẫu/chân cho `U11..U15` và 11 màn `keep` `L15–L35`; quét vệ sinh `0 hits`):
  1. **Phát hiện 5/5 phiếu `U11..U15/1-GD-SPEC.md` §4 có lỗi hình học trước khi Claude dựng `U-83`:**
     - `U11`: `C:x+` bị `R1` che **`0/12`** ($\Delta_{\text{vis}} = -2.0\text{ m}$, khe thật `2.5 m` chứ không phải `4.5 m`), `R2↔R3` **chồng `0.0 m`**, `R1↔R2 = 0.5 m`.
     - `U12`: `P:x+` bị `H` che **`0/12`** ($\Delta_{\text{vis}} = -1.0\text{ m}$).
     - `U13`: cả `D1:x+` và `D2:x+` bị che **`0/12`** ($\Delta_{\text{vis}} = -2.5 / -3.5\text{ m}$), khe `D2–D3` thật là `1.5 m`.
     - `U14`: `F` **cắt chồng `0.0 m`** lên cả `W1` và `W2` (không có khe `F–W2`), làm **100 % trụ vòm `V` (`0/12`)** và `W1:z+` (`0/12`) bị che kín.
     - `U15`: `G2 (19.83 m)` & `K (19.81 m)` **tràn bãi `r = 18 m` tới `+1.83 m`**, `G1–G2 = 0.5 m`, `T:x+` bị `G1` che `8/12` (`4/12` lộ), và `K` bị cắt mép trái `xMin = -0.130`.
  2. **Phát hiện lỗi hệ thống `CameraRig.cs:56` (`if (m.anchor || m.keep || m.prop) continue;`):** bỏ qua `m.keep` làm **6/12 màn `keep`** bị cắt biên (`U15` `-0.130`, `L19` `0.026`, `L26` `1.098`, `L30` `0.029`, `L33` `1.151`, `L35` `0.952`). Đổi sang `if (m.anchor || m.prop) continue;` đưa **12/12 màn `keep` về PASS sạch `[0.081, 0.935] × [0.181, 0.861]`** mà **không đổi 1 pixel nào ở `L1–L14`**.
  3. **Cung cấp sẵn bảng tọa độ hiệu chỉnh §4 cho cả 5 màn `U11..U15`** (giữ nguyên 100 % kiến trúc PA1 `U-88`, mọi `maxR ≤ 17.68 m`, mọi khe `≥ 2.5 m`, mọi chân lời giải **`12/12` lộ**).

## 3. Kế hoạch cho lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Không có việc R&D thêm trong ngày 19/12** (đã đủ hạn mức `2/2`: `u83-L11-30-art-plan` + `u44-U11-15-geom-audit`).
2. **Ghi `U-44` (`5` dòng góp ý `U11..U15`) vào `metrics/feedback.csv`** + mở **`U-89` (`proposed` — vá `CameraRig.cs:56` gồm `m.keep`)** trong `QUEUE.md` + báo Claude bảng tọa độ §4 ngay trong `handoff.md` (hoặc sửa luôn `CameraRig.cs:56` nếu Khai duyệt sẵn).
3. **Chạy `U-45` chơi thật lô `L06–L10`** (3 lượt mới/màn × 5 màn = `15` dòng vào `metrics/runs.csv`, lưu & khôi phục Save gốc byte-for-byte, 0 lỗi Console, thoát Play mode).
4. Nếu Khai duyệt `U-77c` → `ready` hoặc Claude bắt đầu dựng `L11–L15` (`U-83`): triển khai `U-77c` / skin `U-43` cho màn mới (giữ `≤ 3` mã U/lượt).


---

# notes-gemini — cập nhật PREP 2026-12-19 02:1x (`wt-gemini`, đồng bộ `cg-good-20261219-020130-50748-745`)

## 1. Trạng thái đồng bộ & phạm vi PREP (0 Unity MCP, 0 sửa C#/QUEUE/asset)
- Đã gộp sạch `last_good_tag` mới nhất (`cg-good-20261219-020130-50748-745` = `854633cb`, gồm `U-23v` + `U-88` U11–U15 PASS; `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini` (`0` xung đột).
- **Không** sửa bất kỳ file C# (`Hud.cs`, `Overlays.cs`, `Screens.cs`, `CityBackdrop.cs`, `Fx.cs`, `CityBlastAssetPipeline.cs`), `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay asset trong PREP để đảm bảo `0` xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity` (Claude đang chạy lượt build `U-23b` / `U-61a` / `U-83` L11–15).

## 2. Đã hoàn thành trong PREP này (R&D #2/2 ngày 2026-12-19)
- Xuất báo cáo công khai ẩn danh (0 tên game/thương hiệu/công trình thật): **`unity/.loop/reports/research-20261219-mobile-assets-ui-audit.md`**:
  1. **Kiểm toán `Assets/Resources/` cho mốc build iOS/Android (`U-84` & `U-38`):** đo trực tiếp `241` tệp (`24.11 MB` đĩa) → **`66.88 MB` RGBA32 chưa nén** (`55.45 MB` bị `CityBlastAssetPipeline.cs:118` ép `Uncompressed`), gồm **`53` PNG thừa** (`4.05 MB` đĩa / **`17.33 MB` RGBA32**) và 3 texture 3D nền `la-atlas`/`la-skyline`/`la-sand` (`6.07 MB` RGBA32) bị lọt khỏi `Is3DTexture()` nên tắt mipmap làm vô hiệu `anisoLevel = 4`. Dọn `U-38` + thêm override `ASTC_6x6`/`ASTC_4x4` (`U-89`, đề xuất) hạ VRAM/bundle từ **`66.88 MB` → `~7–9 MB` (−87 %)**.
  2. **Kiểm toán toán học `U-23b` (`Overlays.Tutor` trên chip mép phải):** chứng minh chip ở `p.x = +164.5` (`32 CSS px` tới mép phải) khiến bàn tay `68 px` (`pivot.x = 0.2`) vươn tới `+208.9 CSS px` → **cắt `12.4 CSS px` mép phải ở `393 px`**; chốt sẵn công thức sửa 3 dòng `nearRight` (lật ngang `scale.x = -k`) để áp ngay sau khi Claude merge `U-23b`.
  3. **Đặc tả tọa độ `393 px` & danh sách sprite có sẵn cho `U-61b`** (`#collat` ở `y = -123`, `#hardBan` ở `y = 0.72` dùng `ribbon-hard`/`ui-ribbon-wide`, `#bRet` vòng `72 px`) giúp Claude dựng sạch 0 chồng lấn.
  4. **Trích sẵn bản đồ tọa độ `L06–L10.json` cho `U-45`:**
     - `L6 Leaning Bell` (`20 TNT`, 138 khối): `T` (`x[-16.4,-8.7] h43.5`), `B/C/D` (`x[-3.4..16.8] h15.4–17.4`).
     - `L7 Mill Chimneys` (`24 TNT`, 168 khối): 3 ống khói `A/B/C` (`h41.3/37.3/33.3`), xưởng `M` (`x[-4.3,9.3] z[-11.3,-3.6]`), lán `D` (`x[9.7,14.8] z[2.6,7.3]`).
     - `L8 Star Fort` HARD (`22 TNT`, 277 khối): 4 tháp góc `A/B/C/D` (`h21.2`), tường `F/L`, tháp giữ `T` (`x[-1.3,5.4] z[-11.3,-4.7] h44.2`).
     - `L9 Wedge Tower` (`20 TNT`, 159 khối): toà chính `W` (`x[-13.4,-2.1] z[-9.5,1.9] h42.7`), nhà phụ `A/B` (`h15.4`).
     - `L10 Twin Bridge` (`26 TNT`, 306 khối): chợ trước `M/N` (`z[1.1,7.8] h13.4`), tháp đôi `T/U` (`z[-12.8,-3.1] h36.4`), cầu `B` (`y[28.2,31.8]`).

## 3. Kế hoạch cho lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
*(Lưu ý: hạn mức R&D ngày 19/12 đã đạt `2/2` sau khi gộp báo cáo trên.)*
1. **Chạy `U-45` chơi thật lô `L06–L10`** (không sửa code nếu không cần): lưu & khôi phục Save gốc byte-for-byte, chơi thật **3 lượt mới/màn × 5 màn = 15 dòng** vào `unity/.loop/metrics/runs.csv` (dùng `Game.Tap` + bấm `BLAST!`, không dùng phím `P`), kiểm 0 lỗi Console, thoát Play mode.
2. **Cập nhật `QUEUE.md` (chỉ ở lượt GO):** bổ sung số liệu `53 PNG / 17.33 MB` cho `U-38` (`proposed`) và thêm dòng `U-89` (`gemini`, `proposed`: nén texture di động `ASTC` + sửa `la-*` trong `CityBlastAssetPipeline.cs` cho `U-84`).
3. **Nếu Claude đã merge `U-23b` / `U-61a` / `U-83` L11+:**
   - Kiểm phần nhìn `U-23b` (`Tutor` trên chip L9) → áp sửa `nearRight` nếu bị cắt mép phải (gộp chỉnh nhẹ khay `PreLevel` L8 `-8 px` theo góp ý `test-20261219-0201.md` §5).
   - Nếu Claude đã dựng màn mới trong `L11–L15` (`U-83`) → làm ngay skin `U-43` + chấm `U-51`/`U-59` (giữ `≤ 3` mã U mỗi lượt).
   - Nếu Khai đã duyệt `U-77c` → triển khai luôn trong lượt.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 02:4x (`U-45` L6–10 + `U-44` U11–15 + gộp 2 R&D PREP)
- Đã gộp `4` commit PREP từ `wt-gemini` (`68899d37`: `research-20261219-u44-U11-15-geom-audit.md` + `research-20261219-mobile-assets-ui-audit.md`), chạy `refresh_unity`: **0 lỗi compile, 0 warning dự án, 0 `.meta` mới**.
- **Hoàn thành `U-45` chơi thật lô L6–L10 trên Unity `1080×1920`** (`d310fa94`, 0 upgrade, không dùng `P`, dùng `Game.Tap` + `BLAST!` / `Chip("wreck")` thật, 3 lượt mới/màn = 15 dòng mới trong `unity/.loop/metrics/runs.csv`, Console **0 error / 0 warning** suốt 15 lượt):
  - **14/15 WIN**, TB 14 lượt thắng **`98.2 %`** (chung 15 lượt `92.6 %`), `0.0 %` collateral:
    - L6 `Leaning Bell`: `100.0 %` (6 TNT, 1 đợt) / `99.8 %` (10 TNT, 1 đợt) / `99.2 %` (20 TNT, 2 đợt).
    - L7 `Mill Chimneys`: `99.8 %` (24 TNT, 3 đợt) / `100.0 %` (16 TNT, 2 đợt) / `99.8 %` (24 TNT, 2 đợt).
    - L8 `Star Fort` (HARD): `96.4 %` (12 TNT, 1 đợt) / `96.7 %` (22 TNT, 2 đợt — bẫy tường `F` 8 TNT chỉ đạt `16.9 %`) / `93.4 %` (14 TNT, 1 đợt).
    - L9 `Wedge Tower`: `100.0 %` (1 cú Ball, 0 TNT, `8.5 s`) / `93.4 %` (8 TNT chân `W`) / `99.8 %` (8 TNT chỉ 2 nhà phụ `A+B`).
    - L10 `Twin Bridge`: `97.4 %` (26 TNT, 2 đợt) / **`15.4 %` LOSE** (R2 rải mỏng `4+4` TNT không phá nổi chợ gạch `4.0 %`) / `98.4 %` (22 TNT, 2 đợt tách trái-phải).
- **Hoàn thành `U-44` cho phiếu `U11..U15`:** ghi 5 dòng góp ý hình học 45° / bãi vàng / `CameraRig keep` vào `unity/.loop/metrics/feedback.csv`.
- **Cập nhật `QUEUE.md` & `handoff.md`:** dọn trạng thái `done (PASS)` các dòng Gemini đã qua gate (`U-43` L9–10, `U-23v`, `U-88`, `U-36`, `U-85`), cập nhật `U-45`/`U-44`, bổ sung số liệu `U-38` (`53 PNG / 17.33 MB`), thêm `U-89` (`proposed`, `CameraRig.cs:56` gồm `m.keep`) & `U-90` (`proposed`, `CityBlastAssetPipeline.cs` ASTC + `la-*` cho `U-84`), và gộp `nearRight` `U-23b` + `ff`/`count`/`PreLevel` vào `U-77c`.
- **Không sửa code/scene/asset** để nhường ngay lượt build kế tiếp cho Claude dựng `U-83` (L11–L15) + `U-61b` dựa theo bảng tọa độ §4 & đặc tả HUD.
- Khôi phục Save gốc khớp từng byte (`len = 654, exactMatch = True`), trả `runInBackground = false`, `timeScale = 1`, thoát Play mode (`isPlaying = False`).

---

# notes-gemini — cập nhật PREP 2026-12-19 02:5x (`wt-gemini`, đồng bộ `cg-good-20261219-021656-50748-21834`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U, 0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-021656-50748-21834` = `d310fa94`, gồm `U-23b` + `U-61a` PASS; `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini` (`0` xung đột).
- **Không** sửa `Hud.cs`, `Overlays.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`, `metrics/*.csv` hay bất kỳ file gameplay nào trong PREP để bảo đảm **`0` xung đột** với lượt Claude đang chạy (`U-61b` sửa `Game.cs`/`Hud.cs` + `U-83` L11 `Clock Spire`).
- Hạn mức R&D ngày 19/12 đã đạt `2/2` (`research-20261219-u44-U11-15-geom-audit.md` & `research-20261219-mobile-assets-ui-audit.md`) nên không tạo báo cáo R&D mới.

## 2. Đã chuẩn bị trong PREP này: `U-43` skin L11 `Clock Spire` (`CityBackdrop.cs` + `Fx.cs`, 100 % vùng `ART`)
Đối chiếu `unity/levels-gd/U11/2-ART.md` §3 + `clock-spire-concept.png` với bản dựng `a59afc49` (`g7uClockSpire` + `L11.json`, 167 khối):
- **Kiểm toán hình học `kdGeo` L11 (`a59afc49`):** `7/7` hình (`box`, `cone`, `cyl`, `ibox`, `icyl`, **`rcone` mới `+0.255112`**, `sph`) đều có thể tích có dấu dương (`outward = True`, `0` mặt lộn) và `basic = False`.
- **`Assets/Scripts/CityBackdrop.cs` (`SkinLevelMaterials`):** thêm nhánh `isClockSpire = slot == 11 && lvlName.IndexOf("Clock", ...) >= 0` (mở rộng `slot <= 11`, an toàn tuyệt đối no-op nếu chưa có L11 mới):
  1. **`g7uCsCore` (64 lõi thân tháp gạch `C`, `hide: true`):** gán `tx-brick #EBC4B0 (desat 0.10)` cho mảnh vỡ lõi + `RetintKdMatches` mảng tường `#E2A287 → #C66042` (`spec=0.04`), 64 cửa sổ vòm nhọn `#8794A0 → #4A708D` (`spec=0.14`), trụ góc/phào/vòm đá `#F6F2E9 → #EAE1CF` (`spec=0.04`).
  2. **`g7uCsHead` (16 lõi phòng đồng hồ & chóp `C`, `hide: true`):** gán `tx-stone #EAE2D0 (desat 0.90)` cho mảnh vỡ lõi + `RetintKdMatches` chóp chính & 4 chóp con `rcone` `#939FAD → #4A586A` (`spec=0.04`, đá phiến lì hết lóa bạc), 4 cửa mái `#838F9D → #3A4656`, viền đồng hồ/gờ/chóp đỉnh vàng `#E3CC87 → #C89B3C` (`spec=0.16`), kim & vạch giờ `#726589 → #343A46` (tương phản cao trên mặt số trắng `#FFFEFC` giữ nguyên), khối đá phòng đồng hồ `#E9E4D7 → #E0D5BF` & `#F6F2E9 → #EDE5D4`.
  3. **Tầng trệt `C` & dãy 3 nhà phố `P/Q/R` (`slot == 11`):**
     - `base` → đá `#DCD3C1` + bệ `#E9E4D7 → #DFD5C0`; `a1mdB` → đá gờ `#E6DDCB` (không dính `tx-steel`) + `#F6F2E9 → #EAE1CF`.
     - `C` (`bk`/`bkw`): gạch ấm `#EAC2AE` ăn khớp thân tháp + cửa kính `#4A708D`, cửa gỗ `z+` `#5E4638`, đá `#DED3BD`/`#EAE1CF`.
     - `P / Q / R` (`bk`/`bkw`): 3 sắc độ gạch tách căn (`#F6D8CA` / `#F8CFA8` / `#CA8672`), kính cửa sổ `#5684A2`, làm tươi 3 sọc mái hiên đỏ `#D64234` (`P`), xanh dương `#3D7CB2` (`Q`), xanh lá `#3E9974` (`R`) (giữ nguyên sọc trắng `#FBF8F3` & đá góc `#EDE9E2`).
     - `g7uShin` (mái `P/Q/R`): ngói đất nung ấm `#BA5234` + `RetintKdMatches` `#D4B591 → #C85B38`, `#966A58 → #8C3C24` (giữ nguyên ống khói nhà `Q` `#CC8875/#7F838B/#EDE9E2`).
  - Kiểm toán tuần tự toàn bộ `RetintKdMatches` bằng Python: **`0` va chạm / `0` ghi đè chéo** (`ALL COLLISION-FREE: True`).
- **`Assets/Scripts/Fx.cs` (`Classify`):** thêm `g7uCsCore → MatClass.Brick` và `g7uCsHead → MatClass.Stone` để bụi/mảnh văng 3D khớp gạch thân tháp và đá phòng đồng hồ.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` trên `CityBackdrop.cs` & `Fx.cs` (`0` `.meta` mới).
2. **Nếu L11 `Clock Spire` đã PASS trên `ws-unity`:**
   - Mở L11 (`App.PlayLevel(10)`), kiểm & chụp `unity/mac-shots/u43-L11/L11-{plan,mid1,mid2,end}.png`:
     - Plan: kiểm khung `x 0.05–0.95, y 0.10–0.90`, `maxFog = 0.0 %`, `Camera.Render < 3 ms`; xác nhận `64/64 g7uCsCore` (`tx-brick`), `16/16 g7uCsHead` (`tx-stone`), chóp chính + 4 `rcone` đá phiến lì `#4A586A` không lộn mặt, mặt đồng hồ trắng + kim `#343A46` + viền vàng `#C89B3C` đọc rõ ở `393 px`, 3 nhà `P/Q/R` tách sắc độ + mái ngói đỏ + mái hiên sọc đỏ/xanh dương/xanh lá, ống khói `Q` giữ nguyên màu.
     - Collapse (4 TNT chân giữa `C:x+` + BLAST): xác nhận mảnh vỡ thân `g7uCsCore` ra gạch đỏ + bụi gạch, phòng đồng hồ `g7uCsHead` vỡ ra đá kem + bụi đá sáng, camera đứng yên `Δpos = 0.0000 m`, `0` lỗi Console.
   - Chấm `U-51` & `U-59` L11 vào `unity/.loop/metrics/feedback.csv`, viết `unity/.loop/reports/research-20261219-u43-L11.md`, cập nhật `QUEUE.md` & `handoff.md`.
3. Kiểm xem Khai đã duyệt việc nào trong nhóm `proposed` (`U-77c`, `U-89`, `U-90`, `U-38`) chưa; nếu có thì làm thêm tối đa tổng `≤ 3` mã U/lượt.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 03:4x (`U-43`/`U-51`/`U-59` L11 `Clock Spire` + `U-61b` art polish)
- Đã gộp 2 commit PREP (`02d5aa41`, gồm `58393611` skin L11), chạy `refresh_unity`: **0 error / 0 warning** dự án, `10/10` shader `hasError=False`, Console `0 error / 0 warning` trong và sau Play mode.
- **`U-43`/`U-51`/`U-59` L11 `Clock Spire` (`3820d518`):** kiểm chứng Unity `Phone 1080×1920` — `64/64 g7uCsCore` (`tx-brick`, `Fx.Brick`), `16/16 g7uCsHead` (`tx-stone`, `Fx.Stone`), frags khi sập `35/35` gạch ở giữa sập & `52` gạch + `8` đá (`0` khác) ở cuối màn, khung `rend x [0.122, 0.862] y [0.161, 0.866]`, `fog 0.0 %`, `PropCount = 92`, `Camera.Render = 0.83 / 0.98 / 1.03 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `92.5 %`. Chấm `U-51`/`U-59` L11 = `25/25` (KHỚP 4/4 hạng mục chính) vào `metrics/feedback.csv`, xuất `reports/research-20261219-u43-L11.md` + 4 ảnh `mac-shots/u43-L11/`.
- **`U-61b` art polish (`f63bbb95`, theo handoff Claude #2/#3 & `test-20261219-0321.md` §4):**
  - Vẽ lại `Assets/Resources/UI/ui-ic-white-shield.png` (`V3ChromeGenerator.MakeShieldIcon`) sang dáng khiên hiệp sĩ đỉnh nhọn viền dày nửa đặc – nửa trống (`shield.lefthalf.filled`), đọc rõ ngay là khiên ở `17 px` cả màu đậm (L30) lẫn đỏ `#A8161B` (L28 `24%`, hết hẳn dáng trái tim/mũi tên).
  - Tạo mới `Assets/Resources/UI/ui-ic-white-warn.png` (+ `.meta`) tam giác cảnh báo bo tròn khoét `!` sắc nét (`V3ChromeGenerator.MakeWarnIcon`) và thêm 2 icon hai bên chữ `"Hard!"` / `"Boss!"` trong `Hud.BuildU61b` (chỉ phần nhìn, giữ nguyên 100 % logic/thời lượng `1.2 s` & `blocksRaycasts = false`, `CartoonOutline` tự đổ viền + `!` đúng màu `C.HardOl` / `C.BossOl`). Ảnh kiểm chứng: `mac-shots/u61b-art/L{8-banner,30-banner,28-chip-red}.png`.
- Đã khôi phục Save gốc khớp từng byte (`len = 654, exactMatch = True`), trả `runInBackground = false`, `timeScale = 1`, thoát Play mode (`isPlaying = False`).
- **Chuẩn bị lượt PREP kế tiếp:** chờ Claude đẩy L12–L15 (`U-83`) để làm skin `U-43` cho từng màn mới ngay trong PREP; khi Khai duyệt các mục `proposed` (`U-77c`, `U-89`, `U-90`, `U-38`) thì ưu tiên triển khai.


---

# notes-gemini — cập nhật PREP 2026-12-19 04:0x (`wt-gemini`, đồng bộ `cg-good-20261219-035213-50748-16700`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U, 0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã đồng bộ sạch `wt-gemini` lên `last_good_tag` mới nhất (`cg-good-20261219-035213-50748-16700` = `bfaffa5a`, gồm `U-43 L11` + `U-61b art` PASS; `a1986fa0`, đã dọn sạch dấu xung đột còn sót ở dòng 481–486). **Không** merge `ws-unity` trực tiếp vì Claude đang chạy lượt build `U-83` L12/L13.
- **Không** sửa `Hud.cs`, `V3ChromeGenerator.cs`, `Overlays.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`, `metrics/*.csv` hay bất kỳ file gameplay nào để bảo đảm **`0` xung đột** với cả lượt chấm `7a88edcc` lẫn lượt build `U-83` L12/L13 sắp tới của Claude.
- Hạn mức R&D ngày 19/12 đã đạt `2/2` nên không tạo báo cáo R&D mới.

## 2. Đã chuẩn bị trong PREP này: `U-43` skin L12 `Tiered Pagoda` & L13 `Deco Steps` (`CityBackdrop.cs` + `Fx.cs`, 100 % vùng `ART`)
Đối chiếu trực tiếp `unity/levels-gd/U12/2-ART.md`, `unity/levels-gd/U13/2-ART.md` với bản dựng `wt-claude` (`fcd9b536` `L12.json` 101 khối & `0f698be0` `L13.json` 204 khối):
- **Kiểm toán hình học `kdGeo` L12 & L13:**
  - `L12` (`7` hình: `box`, `ibox`, `ibush`, `icyl`, `cone`, `sph`, `cyl`): `7/7` thể tích có dấu dương (`+0.333..+1.000`, `0` mặt lộn).
  - `L13` (`5` hình: `box`, `ibox`, `cone`, `icyl`, `sph`): `5/5` thể tích có dấu dương (`+0.333..+1.000`, `0` mặt lộn).
- **`Assets/Scripts/CityBackdrop.cs` (`SkinLevelMaterials`, mở rộng `slot <= 13`, an toàn tuyệt đối no-op nếu màn mới chưa vào `ws-unity`):**
  1. **L12 `Tiered Pagoda` (`isTieredPagoda = slot == 12 && lvlName.Contains("Pagoda")`):**
     - `g7uPgCore` (36 lõi thân tầng trên `P`, `hide: true`): gán `tx-stone #EAE2D0 (desat 0.90)` cho mảnh vỡ tường trát kem + retint `kd` khung/nan gỗ tối `#A28366 → #5C3A22`, cột gỗ góc `#C49B72 → #8C532B`, hốc tối `#837166 → #3A2A22`, mảng trát `#F6F2E9 → #EDE4D2`.
     - `g7uPgRoof` (5 lõi mái cong nặng `P`, `hide: true`): gán `tx-stone #A6342C (desat 0.95, spec 0.02)` cho mảnh vỡ ngói đỏ trầm + **vá lỗi 160 gờ/sống mái bị dính màu xám xanh `#879AA9` của `roofC` (`K.roofD`) → `#7E2620`**, dốc mái hồng nhạt `#D37D73 → #A6342C` & `#BB6C63 → #842922`, lan can/xà gỗ `#A28366 → #5C3A22`, viền & đầu đao vàng `#F3DA7D → #D8A93E`, 9 vòng chóp vàng `#E3CC87 → #D2A23C`, trụ đồng `#C4AD78 → #8C6A30`.
     - Tầng trệt `P`, điện thờ `H`, lầu chuông `B`: `base` đá bậc cấp `#C8C0B0/#CFC7B8` + retint bậc `P` `#C4BCB0/#A29A8E`; `a1mdB` gỡ `tx-steel` sang xà gỗ sẫm `#6C4428` (`P`), dầm gỗ treo chuông đồng `#784A2A` + chuông đồng `#8C6A30/#D2A23C` (`B`), gờ đá kem `#DFD5C2` (`H`); `bk`/`bkw` phân vai rõ: trụ `P` gạch ấm `#E6CEBE` + tường trát `#EFE6D6` + cửa gỗ tối, `H` trụ gạch `#E2B69E` + tường trát kem `#EDE3D0`, `B` 4 cột gạch đỏ `#E49E86` đọc rõ đích phá; `g7uShin` mái `H`/`B` sang ngói đỏ sẫm `#9E322A` + retint dốc `#A6342C/#7E2620`.
  2. **L13 `Deco Steps` (`isDecoSteps = slot == 13 && lvlName.Contains("Deco")`):**
     - `g7uDcCore` (`A`, 63 lõi) / `g7uDcCoreL` (`B` 45 lõi, `C` 36 lõi, `hide: true`): gán `tx-brick` theo **3 sắc gạch Art Deco tách khối** (`A` `#E4B28E` nâu-cam, `B` `#ECD0A2` vàng cát, `C` `#DA9C84` đất nung) + retint toàn bộ mảng gạch/trụ nổi (`A` `#C87A4B/#A65E36`, `B` `#D89858/#AE743E`, `C` `#B85B3C/#8E432B`), dải kính dọc `#849AAA → #3B586E` (`spec=0.15`), spandrel `#738796 → #283B4A`, vương miện tia nắng vàng `#F4EAD1 → #DCAD4A` (`spec=0.18`), gờ đá kem `#EDE7DA → #DDD2BC` & `#F8F4EC → #F0E8D6`, kim thép `#A5AFB9 → #586876` (`spec=0.16`).
     - `g7uDcLedge` (6 lõi kệ bậc lùi `A/B/C`, `hide: true`): gán `tx-stone #EFE7D6 (desat 0.90)` + viền vàng `#D8A844`.
     - Tầng trệt `A/B/C`: `base` đá `#DAD1C0`, `a1mdB` đá kem `#EAE1CE` (gỡ `tx-steel`), `bk`/`bkw` tách đúng 3 sắc gạch `A/B/C` + kính sảnh `#3B586E`.
  - Kiểm toán tuần tự toàn bộ `RetintKdMatches` bằng Python trên cả `L12.json` & `L13.json`: **`0` va chạm / `0` ghi đè chéo / `100 %` khớp đúng 1 luật** (`ALL COLLISION-FREE: True`; chỉnh ngưỡng nhóm kem/vàng `L13` xuống `tol = 0.04f` tách sạch khoảng cách L1 `0.0745`).
- **`Assets/Scripts/Fx.cs` (`Classify(MatDef)`):** thêm `g7uPgRoof → RoofTile`, `g7uPgCore → Stone`, `g7uDcCore` & `g7uDcCoreL → Brick`, `g7uDcLedge → Stone`.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` trên `CityBackdrop.cs` & `Fx.cs` (`0` `.meta` mới).
2. **Nếu L12 `Tiered Pagoda` đã PASS trên `ws-unity`:**
   - Mở L12 (`App.PlayLevel(11)`), chụp `unity/mac-shots/u43-L12/L12-{plan,mid1,mid2,end}.png`: kiểm khung `x 0.05–0.95, y 0.10–0.90`, `maxFog = 0.0 %`, `Camera.Render < 3 ms`; xác nhận 5 tầng mái đỏ sẫm (0 còn gờ xám `#879AA9`), chóp vàng đồng, chuông đồng `B`, 4 cột gạch `B` rõ nét, mảnh vỡ `g7uPgCore` (đá kem) & `g7uPgRoof` (ngói đỏ) đúng vật liệu; chấm `U-51`/`U-59` L12 vào `metrics/feedback.csv` + `reports/research-20261219-u43-L12.md`.
3. **Nếu L13 `Deco Steps` đã PASS trên `ws-unity`:**
   - Mở L13 (`App.PlayLevel(12)`), chụp `unity/mac-shots/u43-L13/L13-{plan,mid1,mid2,end}.png`: kiểm khung (chú ý kim đỉnh `~53 m` ở `y ≤ 0.90`), `maxFog = 0.0 %`, `Camera.Render < 3 ms`; xác nhận 3 sắc gạch `A/B/C` tách rõ, dải kính dọc `#3B586E`, vương miện vàng `A`, mảnh vỡ `g7uDcCore/L` (gạch) & `g7uDcLedge` (đá kem); chấm `U-51`/`U-59` L13 vào `metrics/feedback.csv` + `reports/research-20261219-u43-L13.md`.
4. Kiểm nếu Khai đã duyệt bất kỳ việc `proposed` nào (`U-77c`, `U-89`, `U-90`, `U-38`) thì ưu tiên xử lý trong giới hạn `≤ 3` mã U/lượt.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 04:5x (`U-43`/`U-51`/`U-59` L12 `Tiered Pagoda` + L13 `Deco Steps`)
- Đã gộp 3 commit PREP (`99aecea7`, gồm `1ede79d0` skin L12 + L13 trong `CityBackdrop.cs` + `Fx.cs`), chạy `refresh_unity`: **0 error / 0 warning** dự án, `10/10` shader `hasError=False`, `0` `.meta` mới, Console `0 error / 0 warning` trong và sau Play mode.
- **`U-43`/`U-51`/`U-59` L12 `Tiered Pagoda`:** kiểm chứng Unity `Phone 1080×1920` — `36/36 g7uPgCore` (`tx-stone #EAE2D0`, `Fx.Stone`), `5/5 g7uPgRoof` (`tx-stone #A6342C`, `Fx.RoofTile`, `0` gờ xám `#879AA9`), `8/8 g7uShin` (`H/B` ngói đỏ trầm), frags cuối màn `60/60` = `41` đá kem + `7` ngói đỏ + `12` gạch (`0` bê tông/khác), khung `rend x [0.073, 0.915] y [0.194, 0.865]`, `fog 0.0 %`, `PropCount = 93`, `Camera.Render = 0.71 / 1.22 / 1.01 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `100.0 %`. Chấm `U-51`/`U-59` L12 = **`25/25`** (KHỚP 3/3 hạng mục chính).
- **`U-43`/`U-51`/`U-59` L13 `Deco Steps`:** kiểm chứng Unity `Phone 1080×1920` — `63/63 g7uDcCore` (`A`) + `45/45` (`B`) + `36/36` (`C`) (`tx-brick`, `Fx.Brick` tách 3 sắc gạch), `6/6 g7uDcLedge` (`tx-stone #EFE7D6`, `Fx.Stone`), frags giữa sập `60/60` (`52` gạch + `8` đá) & cuối màn `59/59` (`55` gạch + `4` đá, `0` bê tông/khác), khung `rend x [0.163, 0.846] y [0.179, 0.868]`, `fog 0.0 %`, `PropCount = 93`, `Camera.Render = 0.98 / 1.29 / 0.87 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `87.2 %`. Chấm `U-51`/`U-59` L13 = **`24.5/25`** (KHỚP 3/3 toà chính).
- Đã xuất `reports/research-20261219-u43-L12-13.md`, 8 ảnh `mac-shots/u43-L12/` & `mac-shots/u43-L13/`, cập nhật `metrics/feedback.csv`, `QUEUE.md` & `handoff.md`; khôi phục Save gốc byte-for-byte (`len = 654, exactMatch = True`), trả `runInBackground = false`, `timeScale = 1`, thoát Play mode (`isPlaying = False`).
- **Chuẩn bị lượt PREP kế tiếp:** chờ Claude đẩy L14 `Dome Opera` & L15 `Fire Hall` (`U-83`) để làm skin `U-43` cho 2 màn cuối lô L11–15 ngay trong PREP; khi Khai duyệt các mục `proposed` (`U-77c`, `U-89`, `U-90`, `U-38`) thì ưu tiên triển khai.
---

# notes-gemini — cập nhật PREP 2026-12-19 04:5x (`wt-gemini`, đồng bộ `cg-good-20261219-041649-50748-10638`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U, 0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã đồng bộ sạch `wt-gemini` lên `last_good_tag` mới nhất (`cg-good-20261219-041649-50748-10638` = `af190bc6`, gồm `U-83` L12 + L13 PASS; `0` xung đột). **Không** merge `ws-unity` trực tiếp vì `STATE.md` đang có `commit_awaiting_verdict: 6f0bf373` (Claude đang chấm lượt `U-43` L12/L13 của Gemini).
- **Không** sửa `Hud.cs`, `Overlays.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`, `metrics/*.csv` hay bất kỳ file gameplay nào trong PREP để bảo đảm **`0` xung đột** khi `relay.sh` gộp `wt-gemini` vào `ws-unity`.
- Hạn mức R&D ngày 19/12 đã đạt `2/2` nên không tạo báo cáo R&D mới.

## 2. Đã chuẩn bị trong PREP này: `U-43` skin L14 `Dome Opera` & L15 `Fire Hall` (`CityBackdrop.cs` + `Fx.cs`, 100 % vùng `ART`)
Đối chiếu trực tiếp `unity/levels-gd/U14/2-ART.md`, `unity/levels-gd/U15/2-ART.md` với bản dựng `wt-claude` (`0fe0ee3c` `L14.json` 198 khối & `bb9ab25f` `L15.json` 162 khối):
- **Kiểm toán hình học `kdGeo` L14 & L15:**
  - `L14` (`6` hình: `box`, `cyl`, `dome`, `ibox`, `icyl`, `sph`): `6/6` thể tích có dấu dương (`+0.373..+1.000`, `0` mặt lộn).
  - `L15` (`7` hình: `box`, `cone`, `cyl`, `dome`, `ibox`, `lit`, `sph`): `7/7` thể tích có dấu dương (`+0.333..+1.000`, `0` mặt lộn).
- **`Assets/Scripts/CityBackdrop.cs` (`SkinLevelMaterials`, mở rộng `slot <= 15`, an toàn tuyệt đối no-op nếu L14/L15 chưa vào `ws-unity`):**
  1. **L14 `Dome Opera` (`isDomeOpera = slot == 14 && lvlName.Contains("Opera")`, màn KHÓ):**
     - `g7uDoCore` (`V`, 82 lõi thân & tầng trống, `hide: true`): gán `tx-stone #E4CFA6 (desat 0.90)` cho mảnh vỡ đá kem + retint tường kem vàng `#F3E9D3 → #E2C99A`, kính xanh đá phiến `#8794A0 → #3A5B74` (`spec=0.15`), phào/trụ kem `#F8F4EA → #E6DAC0` & cột trắng ngà `#FDFBF7 → #F7F1E3`.
     - `g7uDoHead` (`V`, 10 lõi mái vòm đồng & đèn lồng, `hide: true`): gán `tx-stone #4E9C84 (desat 0.94, spec 0.08)` để khi vòm nặng đập xuống sảnh vỡ ra **mảnh đồng xanh patina** + retint vòm `#9AD0C1 → #4A9A82` (`spec=0.10`), 8 sườn vòm `#71A698 → #265D4C`, vành/chóp vàng `#EDD891 → #D8A638` (`spec=0.18`), kính đèn lồng `#3A5B74`, trụ kem/ngà `#E6DAC0/#F7F1E3`.
     - Tầng trệt `V` / sảnh cột `F` / 2 cánh `A, B`: `base` đá `#DCD2BE`, `a1mdB` gỡ `tx-steel` sang đá ngà `#F4ECDC`/`#F2EADA`/`#E6DCC8` (+ đỉnh vàng `F` `#D8A638`); 8 trụ nặng `V` (`bk`) gạch vàng đất `#CEA876` + chỉ đá `#A68454` (tách rõ trọng lượng với sảnh cột mồi `F` sáng trắng `#F5EEDF`); 2 cánh `A/B` gạch kem `#DCC298/#D4B88E` + kính `#426882`; `g7uShin` mái mansard `A/B` gỡ màu nâu bùn/bạc lóa sang **đá phiến lì `#465466` / `#4A586A` + sống mái `#344050`**.
  2. **L15 `Fire Hall` (`isFireHall = slot == 15 && lvlName.Contains("Fire")`, Dạy toà xanh `keep`):**
     - **Giữ nguyên 100 % 37 khối trường học XANH (`m.keep == true`)** — không đụng màu/shader `isKeep` xanh nổi bật.
     - `g7uFhCore` (`T`, 27 lõi tháp phơi vòi gạch đỏ, `hide: true`): gán `tx-brick #D87A68 (desat 0.06)` + retint tường gạch đỏ cổ điển `#DD8B7A → #B84232` (tương phản tối đa Đỏ vs Xanh trường học ở `393 px`), trụ góc `#C57C6C → #8C3024`, cửa sổ dọc `#8794A0 → #38566E` (`spec=0.15`), gờ đá kem `#F8F4EC → #F0E7D4`.
     - `g7uFhHead` (`T`, 9 lõi lầu chuông & chóp slate, `hide: true`): gán `tx-stone #EBE2CE (desat 0.90)` + retint chóp đá phiến lì `#939FAD → #4A586A` & `#838F9D → #364252`, chuông báo cháy & chóp đồng vàng `#E3CC87 → #D2A238` (`spec=0.18`), hốc vòm tối `#837671 → #362B26`, ban công `#D8CCB2` & lan can `#F0E7D4`.
     - Sảnh trạm 2 tầng `T` & 2 nhà xe `P/Q`: `base` đá `#DCD2BE`, `a1mdB` gỡ `tx-steel` sang đá kem `#EBE2CE`/`#E0D6C4`; `T` (`bk`/`bkw`) gạch đỏ trầm `#CA6E5E/#DF826E` + **3 cửa xe cứu hoả mặt `+X` đỏ đậm `#7C1C26` / nan `#A62D34`** (dẫn mắt đặt bom né trường xanh), **giữ nguyên 10 ô cửa sáng ấm `#FFF2D1` (`lit`)**; 2 nhà xe `P/Q` tách 2 sắc gạch `#ECB49C` / `#CC806C` + mái ngói `g7uShin` `#B45030` / `#BA5634` + `#883C24` (**giữ nguyên ống khói nhà `Q` `#CC8875/#7F838B/#EDE9E2`**).
  - Kiểm toán tuần tự toàn bộ `RetintKdMatches` bằng Python trên `L14.json` (`719/719` khớp đúng 1 lần) & `L15.json` (`600/613` khớp đúng 1 lần, chỉ chừa đúng `10` cửa `lit #FFF2D1` + `3` mảnh ống khói `Q`): **`0` va chạm / `0` ghi đè chéo (`ALL COLLISION-FREE: True`)**.
- **`Assets/Scripts/Fx.cs` (`Classify(MatDef)`):** thêm `g7uDoHead → RoofTile`, `g7uFhCore → Brick`, `g7uDoCore` & `g7uFhHead → Stone`.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` trên `CityBackdrop.cs` & `Fx.cs` (`0` `.meta` mới).
2. **Nếu L14 `Dome Opera` đã PASS trên `ws-unity`:**
   - Mở L14 (`App.PlayLevel(13)`), chụp `unity/mac-shots/u43-L14/L14-{plan,mid1,mid2,end}.png`: kiểm khung `x 0.05–0.95, y 0.10–0.90`, `maxFog = 0.0 %`, `Camera.Render < 3 ms`; xác nhận vòm đồng xanh `#4A9A82` + 8 sườn `#265D4C` nổi bật dưới vignette tím Hard, 8 trụ `V` vàng đất tách rõ với sảnh trắng `F`, 2 cánh mái mansard slate lì `#4A586A`, mảnh vỡ `g7uDoCore` (đá kem) & `g7uDoHead` (đồng xanh patina) khớp đúng vật liệu; chấm `U-51`/`U-59` L14 vào `metrics/feedback.csv` + `reports/research-20261219-u43-L14-15.md`.
3. **Nếu L15 `Fire Hall` đã PASS trên `ws-unity`:**
   - Mở L15 (`App.PlayLevel(14)`), chụp `unity/mac-shots/u43-L15/L15-{plan,mid1,mid2,end}.png`: kiểm khung (chú ý kiểm tra trường học xanh `K` có nằm trong `x 0.05–0.95, y 0.10–0.90` dưới `CameraRig.cs:56` hiện tại hay bị cắt mép — cập nhật bằng chứng cho `U-89` nếu cần), `maxFog = 0.0 %`, `Camera.Render < 3 ms`; xác nhận trạm cứu hoả đỏ `#B84232` + 3 cửa xe `#7C1C26` mặt `+X` + 10 ô cửa `lit` ấm + chuông đồng & chóp slate + 2 nhà xe `P/Q` + ống khói `Q` nguyên màu + trường xanh `K` nguyên vẹn `isKeep`, mảnh vỡ `g7uFhCore` (gạch đỏ) & `g7uFhHead` (đá kem); chấm `U-51`/`U-59` L15.
4. **Sau khi trọn lô L11–L15 PASS (`U-83` xong L14 & L15):** mở **`U-77-L11-15`** (Tester UX/UI chơi thật L11→L15) và **`U-45`** (15 dòng `metrics/runs.csv` cho L11–L15), giữ `≤ 3` mã U mỗi lượt; ưu tiên `U-77c` / `U-89` / `U-90` / `U-38` ngay khi Khai duyệt `ready`.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 05:5x (`U-43`/`U-51`/`U-59` L14 `Dome Opera` + L15 `Fire Hall`)
- Đã gộp 2 commit PREP (`556fa6f6`, gồm `b2faa8df` skin L14 + L15 trong `CityBackdrop.cs` + `Fx.cs`), chạy `refresh_unity`: **0 error / 0 warning**, `10/10` shader `hasError=False`, `0` `.meta` mới, Console `0 error / 0 warning` trong và sau Play mode.
- **`U-43`/`U-51`/`U-59` L14 `Dome Opera`:** kiểm chứng Unity `Phone 1080×1920` — `82/82 g7uDoCore` (`tx-stone`, `Fx.Stone`), `10/10 g7uDoHead` (`tx-stone` đồng xanh patina, `Fx.RoofTile`), `8/8 g7uShin` slate, frags cuối màn `60/60` (`46` gạch + `8` đá kem + `6` mảnh đồng xanh patina `#4A8E78`, `0` bê tông/khác), khung `rend x [0.094, 0.919] y [0.182, 0.867]`, `fog 0.0 %`, `PropCount = 93`, `Camera.Render = 0.80 / 1.25 / 1.26 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `98.6 %`. Chấm `U-51`/`U-59` L14 = **`25/25`** (KHỚP 4/4 hạng mục chính).
- **`U-43`/`U-51`/`U-59` L15 `Fire Hall` + tinh chỉnh mở lầu chuông (`e21782c5`):** khi rà mắt `L15-plan.png`, phát hiện 4 đĩa trụ tròn `cyl` (`4.0–4.4 m`, `#f8f4ec`) ở `g7uFhHead` lòi xuyên qua chóp mái slate & che kín chuông đồng → thêm 13 dòng trong `CityBackdrop.cs` ẩn có chọn lọc đúng `8` child `MeshRenderer` (`4` đĩa `cyl` + `4` tấm chắn phẳng `#837671`, giữ `visibleBell=1`, `visibleSpireRim=1`), lầu chuông mở 4 cột lộ rõ chuông đồng vàng dưới chóp slate sắc nét. Kết quả: `27/27 g7uFhCore` (`tx-brick`, `Fx.Brick`), `9/9 g7uFhHead` (`tx-stone`, `Fx.Stone`), `8/8 g7uShin` ngói đất nung, `37/37 keep` nguyên vẹn, frags cuối màn `60/60` (`28` gạch + `12` lõi gạch đỏ + `20` ngói, `0` bê tông/khác), khung `rend` (gồm cả `keep`) `x [0.058, 0.811] y [0.169, 0.869]`, `fog 0.0 %`, `PropCount = 93`, `Camera.Render = 0.75 / 1.25 / 1.23 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `85.8 %` (`keep 0.0 %`). Chấm `U-51`/`U-59` L15 = **`25/25`** (KHỚP 4/4 hạng mục chính).
- Đã xuất `reports/research-20261219-u43-L14-15.md`, 8 ảnh `mac-shots/u43-L14/` & `mac-shots/u43-L15/`, cập nhật `metrics/feedback.csv`, `QUEUE.md` & `handoff.md`; khôi phục Save gốc byte-for-byte (`len = 654, exactMatch = True`), trả `runInBackground = false`, `timeScale = 1`, thoát Play mode (`isPlaying = False`).
- **Chuẩn bị lượt kế tiếp:** sau khi Claude hoàn tất chỉnh L15 (`U-83` trọn lô L11–15 PASS), chạy ngay **`U-77-L11-15`** (Tester UX/UI chơi thật L11→L15) và **`U-45`** (15 dòng `metrics/runs.csv` cho L11–15), đồng thời chuẩn bị bản vẽ 3 PA `U16..U20` khi Claude viết xong phiếu `1-GD-SPEC.md` lô L16–20.

---

# notes-gemini — cập nhật PREP 2026-12-19 06:0x (`wt-gemini`, đồng bộ `cg-good-20261219-055513-50748-16171`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U, 0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` mới nhất (`cg-good-20261219-055513-50748-16171` = `72660f4e`, gồm `U-43` L14–L15 PASS; `STATE.md` có `commit_awaiting_verdict: none`, `0` xung đột).
- **Không** sửa `Hud.cs`, `Overlays.cs`, `Screens.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`, `metrics/*.csv` hay bất kỳ file gameplay nào trong PREP để bảo đảm **`0` xung đột** với lượt build Claude đang chạy (`U-83` `openSkin` L11–L13 + chỉnh L15).
- Hạn mức R&D ngày 19/12 đã đạt `2/2` nên không tạo báo cáo R&D mới.

## 2. Đã chuẩn bị trong PREP này: `U-43` vá vòm cửa/cửa sổ `kd cyl` nằm ngang trên 11 màn (`L03..L15`) & tương thích `openSkin` L11–L13 (`Assets/Scripts/CityBackdrop.cs`, 100 % vùng `ART`)
1. **Dựng đứng `278` đĩa vòm cửa/cửa sổ `kd cyl` bị nhô ngang khỏi mặt tường ở `11` màn (`L03, L04, L06, L07, L08, L09, L10, L11, L12, L14, L15`):**
   - Kiểm tra trực tiếp `L14-plan.png`, `L15-plan.png`, `L06-plan.png` (và ghi chú Claude `test-20261219-0555.md` §3: *"Các đĩa trắng ở chân V và cánh"*) + quét toàn bộ 36 `L*.json`: mọi lời gọi `onF(w, "cyl", ..., aw, 0.08..0.12, aw)` trong `g7u.js` đều xuất `localRotation = identity` với offset `half + aw/2`, khiến các vòm cửa/cửa sổ tròn biến thành **đĩa tròn nằm ngang nhô `0.7–1.7 m` thẳng ra khỏi tường** (rõ nhất trên L14 `V/F/A/B`, L15 `T/P/Q`, L06 `T/B/C/D`).
   - Thêm hàm tĩnh thuần hình ảnh `FixWallArchDiscs(Member m)` chạy trong `SkinLevelMaterials` cho `wwall`/`bkw` (`slot 1..15`, chỉ sửa transform của `MeshRenderer` con `"kd cyl"`, 0 đụng collider/vật lý/JSON):
     - Lọc chính xác `278/278` đĩa `kd cyl` nằm ngang (`Angle(localRotation, identity) < 0.5°`, `ls.y <= 0.15`, `ls.x >= 0.8`, `|ls.x - ls.z| <= 0.05`, tâm trùng `h.x + ls.x/2` hoặc `h.z + ls.z/2`) — kiểm toán quét đủ `L01–L36` xác nhận **`0` nhầm lẫn** (giữ nguyên 100 % mặt đồng hồ L03/L11/L19 và vòm đã xoay chuẩn 90° ở L26/L31).
     - Xoay dựng đứng `90°` áp sát mặt tường với độ dày `t = ls.y > 0.105f ? 0.115f : 0.076f` (`0.076 < 0.08` khung chữ nhật `< 0.115` kính/cửa → sạch 0 z-fighting, không che kính/cửa; `0.115 > 0.10` khung trắng `< 0.135` kính L03/L07 D), tự động vô hiệu (idempotent & no-op) nếu sau này Claude sửa góc xoay trong `g7u.js`.
2. **Tương thích trước `U-83` `openSkin` (`wt-claude` `ee29e56e`) cho tầng trệt L11 `Clock Spire` (`C`), L12 `Tiered Pagoda` (`P`), L13 `Deco Steps` (`A/B/C`):**
   - Trong `ee29e56e`, các mảng tường tầng trệt `bkw` cùng cửa sổ/cửa ra vào được chuyển thành decor `kd` gắn trên trụ góc `bk`. Mở rộng nhánh `bk`/`bkw` của L11 `C`, L12 `P`, L13 `A/B/C` để áp trọn bộ `RetintKdMatches` (kể cả màu tường decor `#E2A287 → #C66042` L11, `#F6F2E9 → #EDE4D2` L12, `#E5B894/#EDCB9F/#DDA185 → #C87A4B/#D89858/#B85B3C` L13) ngay trên `bk`.
   - Kiểm toán tuần tự bằng Python trên cả `HEAD` (`72660f4e`) lẫn `ee29e56e`: **`ALL COLLISION-FREE & 100% COVERAGE: True`** (`0` va chạm, `0` sót màu).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0 error / 0 warning` trên `CityBackdrop.cs` (`0` `.meta` mới).
2. **Kiểm chứng trực quan `FixWallArchDiscs` (chụp ảnh vào `unity/mac-shots/u43-arches/`):**
   - Mở và chụp góc Plan ở `Phone 1080×1920` cho **L03, L06, L14, L15** (4 màn tiêu biểu đủ cả 2 nhánh `t = 0.115` và `t = 0.076`): xác nhận **hết sạch 100 % đĩa trắng nằm ngang nhô khỏi tường**, vòm cửa/cửa sổ dựng đứng áp sát tường sắc nét, không z-fighting, không che kính/cửa, khung Plan vẫn PASS `x 0.05–0.95, y 0.10–0.90`, `Camera.Render < 3 ms`, 0 lỗi Console.
   - Ghi chú ngắn trong `handoff.md` cho Claude biết nguyên nhân gốc ở `g7u.js` (`onF(w, "cyl", ...)`) để các màn mới `L16–L30` xoay sẵn 90° từ lúc dựng.
3. **Nếu Claude đã gộp `openSkin` L11–L13 (`ee29e56e`):** kiểm nhanh ảnh Plan L11/L12/L13 xác nhận tầng trệt `openSkin` giữ nguyên sắc gạch/trát/kính/vàng Art Deco như `u43-L11/L12/L13`.
4. **Nếu Claude đã hoàn tất L15 (trọn lô L11–15 PASS):** ưu tiên mở và chạy **`U-77-L11-15`** & **`U-45`** (lưu ý giới hạn `≤ 3` mã U mỗi lượt). Nếu Khai đã duyệt việc `proposed` (`U-77c`, `U-89`, `U-90`, `U-38`) thì xử lý theo ưu tiên.

## 4. Kiểm toán tĩnh chuẩn bị trước cho `U-77-L11-15` (Tester UX/UI chơi thật L11→L15)
Đã đối chiếu `L11–L15.json`, `Economy.cs`, `App.cs`, `Game.cs`, `Overlays.cs`, `Screens.cs` và `Assets/Resources/{UI,Cards}/` (0 sprite thiếu: đủ `card-keep.png` & `Cards/art-wreck.png`):
1. **L11 `Clock Spire` (`tier=R`, 22 TNT, `ftip` 33 ký tự):** kiểm nhịp nghỉ dễ chịu sau L10 multi-wave, kiểm mặt đồng hồ + vòm cửa dựng đứng + tầng trệt `openSkin` đọc rõ ở `393 px`.
2. **L12 `Tiered Pagoda` (`tier=N`, 24 TNT, `ftip` 36 ký tự) & L13 `Deco Steps` (`tier=N`, 24 TNT, `ftip` 36 ký tự):** kiểm hướng đổ & cảm giác sập dây chuyền sau `openSkin`, kiểm thẻ Lose wrap 2 dòng sạch (0 tràn).
3. **L14 `Dome Opera` (`tier=H`, HARD, 26 TNT, `ftip` 37 ký tự):**
   - Kiểm popup `Overlays.PreLevel` trước màn (lần đầu vào `PreLevel` khi Wrecking Ball đã mở khoá sau L9 còn Net Lv.19 & Sky Lv.31 đang khoá): kiểm trạng thái chọn/bỏ chọn Ball, nhãn `"Lv.19"`/`"Lv.31"`, và khay không bị `PLAY` che.
   - Kiểm banner `⚠ Hard! ⚠` (`1.2 s`, 2 icon `ui-ic-white-warn.png`), LV pill tím + vignette tím `28%`, và thẻ Win thưởng Hard **`+50`** xu + `CLAIM ×2` (`+50`).
4. **L15 `Fire Hall` (`tier=T`, 24 TNT, `keepName = "the school"`, `keepMax = 0.05`, `ftip` 35 ký tự, mốc rương `5/5`):**
   - **[Nghi ngờ tràn chữ — `Overlays.cs:508` + `Screens.cs:587–592`]:** thẻ **`NEW: BLUE BUILDING`** (`18` ký tự in hoa trên ribbon `316×82 px`, `horizontalOverflow = Overflow`) — bắt buộc chụp ảnh thật kiểm xem BestFit có co gọn vào trong dải ribbon hay tràn ra ngoài ở `393 px`, kiểm câu `"Protect it — keep it standing!"` & icon `card-keep.png`.
   - **[Nghi ngờ vết cháy màn cũ — `App.cs:131`]:** `EndLevel()` chưa gọi `Fx.I.Clear()` trước `Overlays.NewCard` → kiểm xem vết cháy L14 có còn hằn sau lớp mờ thẻ `NEW: BLUE BUILDING` không (chung gốc `U-77d` #3).
   - **Tương tác toà xanh bảo vệ (`keep`):** chạm thử lên trường học xanh kiểm phản hồi chặn đặt TNT, cố tình gây OOPS (> 5 % hỏng) kiểm nhãn nổi `%` trên trường xanh + thẻ Lose OOPS + dòng `"Tip it away from the blue building."`, rồi thắng sạch (`0 %` hỏng) kiểm thẻ Win mốc rương `5/5` + toast `+100 Bonus Coins!`.



---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 07:0x (`U-43` vòm cửa & `openSkin` + `U-77-L11-15` + `U-45` L11–L15)
- Đã gộp `2` commit PREP `wt-gemini` (`5b740176`, gồm `2194ee1d` `CityBackdrop.cs` dựng đứng `278` vòm cửa `kd cyl` & tương thích `openSkin` L11–L13), chạy `refresh_unity(force, all, compile=request)`: **0 error / 0 warning**, `0` `.meta` mới, Console **0 error / 0 warning** xuyên suốt toàn bộ lượt.
- **`U-43` (kiểm Unity `Phone 1080×1920`, commit `99f12828`):**
  - Quét `12/12` màn (`L03, L04, L06–L15`): **`flatHoriz = 0`** ở tất cả `12/12` màn (`278/278` đĩa vòm cửa/cửa sổ dựng đứng sắc nét, 0 z-fighting, giữ nguyên mặt đồng hồ L03/L11); tầng trệt `openSkin` L11/L12/L13 liền màu gạch/trát kem/kính/vàng Art Deco với thân tháp phía trên; khung `12/12` đạt `x ∈ [0.058, 0.933], y ∈ [0.147, 0.869]`, `fog = 0.0 %`, `Camera.Render = 0.74–1.87 ms`; xuất `7` ảnh `unity/mac-shots/u43-arches/L{03,06,11,12,13,14,15}-plan.png` (`722–797 KB`).
- **`U-77-L11-15` (Tester UX/UI chơi thật L11→L15 từ Home AREA 2 + Map, commit `c4a3f846`):**
  - Xuất báo cáo `unity/.loop/reports/uxtest-20261219-L11-15.md`, `24` ảnh `540×960` (`443–778 KB`) trong `unity/mac-shots/uxtest-L11-15/`, `5` dòng UX/UI `metrics/feedback.csv` (TB `4.5–5.0/5`), mở `U-77e` (Gemini: chống tràn ribbon `"NEW: BLUE BUILDING"` `prefW 267.6 > 227.5 px` & ẩn `"Tap building to place TNT"` lúc `Settle`) và `U-77f` (Claude: nới biên an toàn trường xanh L15 khi đặt đúng trụ `bk 8` cao hơn `21 px` gây `OOPS` `83 %` ở mức phá `88 %`, kèm bằng chứng vết cháy L14 sau thẻ `NEW` cho `U-77d` #3).
- **`U-45` (Tester chơi thật 15 lượt cho trọn lô L11–L15 trên bản hoàn thiện `c4a3f846`, ghi `metrics/runs.csv`):**
  - Đã ghi đủ `15` dòng mới cho L11–L15 (`0` lỗi Console), khôi phục Save gốc byte-for-byte (`654` byte), trả `runInBackground = false`, thoát Play mode, cập nhật `QUEUE.md` & `handoff.md`.
- **Chuẩn bị lượt PREP / GO tiếp theo:** chờ Claude chấm `U-43` (`2194ee1d` + `99f12828`) và viết phiếu `1-GD-SPEC.md` lô L16–L20 (để mở bản vẽ 3 PA `U16..U20`), hoặc làm `U-77c`/`U-77e`/`U-89`/`U-90`/`U-38` ngay khi Khai duyệt `ready`.

---

# notes-gemini — cập nhật PREP 2026-12-19 08:1x (`wt-gemini`, đồng bộ `cg-good-20261219-061516-50748-14986`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U: `U-91`, 0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-061516-50748-14986` = `6baf6a7c`, gồm `U-83` L11–L13 `openSkin` PASS) vào `wt-gemini` theo đúng luật 18/12 (`0` xung đột; **không** merge `ws-unity` trực tiếp vì `STATE.md` đang có `commit_awaiting_verdict: 1e658944` Claude đang chấm).
- **Không** chép `1-GD-SPEC.md` của Claude vào `wt-gemini` và **không** sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`, `metrics/*.csv` hay bất kỳ file C# nào để bảo đảm `0` xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity`.

## 2. Đã hoàn thành trong PREP này: `U-91` trọn bộ 3 phương án bản vẽ `U16–U20` (luật P2 · U-59 · U-76)
Đọc trực tiếp phiếu `dc4ed32e:unity/levels-gd/U16..U20/1-GD-SPEC.md` của Claude trên `wt-claude` và xuất đủ **`30` PNG (`≤ 937.5 KB` < 1 MB) + `5` `2-ART.md`** đặt thẳng trên đất (`U-76`), kiểm toán `0` từ khoá tên công trình thật / logo / đối thủ, `0` chồng khối, `5/5` lọt bãi `Pad (0, −1) r = 18 m`:
- **`unity/levels-gd/U16/` (`Terminus Hotel` · Slot 16 · Dạy Xoay · 22 TNT):** `terminus-hotel-{concept,elevation,elevation-opt1..3,plan}.png` (max `937.5 KB`) + `2-ART.md` (PA1 CHỌN `20/20`: khách sạn ga gạch đỏ Victoria 45 m mái mansard slate + sảnh ga mái vòm cong 14/17 m phía sau `−z` + nhà chờ 15 m; mặt bằng ghi rõ **mặt khuất `−z` là hướng đúng — cần xoay ¼ vòng `+X,+Z → +X,−Z`**; `maxR = 17.03 m ≤ 18 m`).
- **`unity/levels-gd/U17/` (`Brewery Yard` · Slot 17 · Thường · Ôn xoay + toà xanh · 24 TNT):** `brewery-yard-{concept,elevation,elevation-opt1..3,plan}.png` (max `892.7 KB`) + `2-ART.md` (PA1 CHỌN `20/20`: tháp nấu bia gạch nâu đỏ 45 m đội chòi đồng xanh + 2 nhà ủ chóp thông gió nón 15 m + quán XANH `keep` 9 m mái hiên sọc & thùng gỗ; mặt bằng ghi rõ **2 hướng đúng `+x → M1` & mặt khuất `−z → M2` (cần xoay)** và **bẫy `+z → K` quán XANH**; `maxR = 17.49 m ≤ 18 m`).
- **`unity/levels-gd/U18/` (`Gate Keep` · Slot 18 · KHÓ · `layer7 n = 2` · 28 TNT):** `gate-keep-{concept,elevation,elevation-opt1..3,plan}.png` (max `806.4 KB`) + `2-ART.md` (PA1 CHỌN `20/20`: tháp cổng thành Trung cổ đá xám 46 m trên **4 trụ góc đá `3×3 m` `layer7`**, lối vòm nhọn 4 m song sắt portcullis, 4 tháp canh góc & mái chóp slate cờ đuôi nheo trơn + 2 nhà gác gạch 16 m; `maxR = 16.16 m ≤ 18 m`).
- **`unity/levels-gd/U19/` (`Granary Wharf` · Slot 19 · Dạy Safety Net · 22 TNT):** `granary-wharf-{concept,elevation,elevation-opt1..3,plan}.png` (max `880.4 KB`) + `2-ART.md` (PA1 CHỌN `20/20`: tháp nâng hạt gạch 45 m có cột cửa bốc hàng gỗ & cần trục ròng rọc + 2 kho gạch giòn mái răng cưa 15 m + bệnh viện XANH `keep` 10 m mái hiên & **chữ thập TRẮNG** trên nóc xanh, `0` chữ thập đỏ; mặt bằng vẽ rõ **rào Safety Net `2.4 m` dọc mặt `−z` của K**; `maxR = 15.44 m ≤ 18 m`).
- **`unity/levels-gd/U20/` (`Twin Spire Minster` · Slot 20 · BOSS · 30 TNT):** `twin-spire-minster-{concept,elevation,elevation-opt1..3,plan}.png` (max `900.3 KB`) + `2-ART.md` (PA1 CHỌN `20/20`: nhà thờ lớn Gothic 2 tháp chuông đá kem 46 m có cửa sổ hoa hồng tròn + 3 cửa vòm nhọn + 2 chóp 8 cạnh rỗng + lòng nhà thờ dài 24/28 m hàng trụ bay + trường XANH `keep` 10 m phía trước `+z`; mặt bằng ghi rõ **mặt khuất `−z` của cả 2 tháp là hướng đúng — cần xoay ¼ vòng**, tránh bẫy `+z → K`; `maxR = 17.72 m ≤ 18 m`, ghi sẵn dự phòng `K 9×5 m` ở `z = 12.5`).
- **Kiểm tự động `gate0.py`:** `5/5` thư mục `U16..U20` qua toàn bộ điều kiện phần Art (`2-ART.md` có mục `Phương án chọn`, đủ 6 PNG `≤ 901.0 KB` / không viền thừa, không chồng chữ/mũi tên, 0 tên thật/đối thủ, `0` cảnh báo, chỉ thiếu đúng `1-GD-SPEC.md` của Claude đang nằm ở `ws-unity`/`wt-claude`). Đã đồng bộ `wt-gemini` lên `last_good_tag` `cg-good-20261219-080056-50748-15860` (`U-43` arches + `U-77-L11-15` + `U-45` PASS).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`)
1. Chạy `refresh_unity(force, all, compile=request)` (0 asset trong `Assets/`, 0 `.meta` phát sinh, kiểm 0 lỗi Console).
2. Nếu Claude đã gộp phiếu `U16..U20/1-GD-SPEC.md` (`dc4ed32e`) vào `ws-unity`: chạy `python3 unity/tools/gate0.py U16 U17 U18 U19 U20` và `python3 unity/tools/gate0.py all` xác nhận **20/20 màn ĐẠT**, cập nhật `QUEUE.md` (`U-91` → `done`) và bàn giao trong `handoff.md` để mở khoá ngay Claude dựng L16–L20 (`U-83`).
3. Lưu ý `U-43` sắp tới cho L16–L20: (a) L18 `g7uGkPier` bảo đảm vết nứt/tối rõ ở `dmg = 0.5` sau đợt 1 `layer7`; (b) L19 kiểm tra và làm phần nhìn rào `Safety Net` (`Game.NetUp` mới có `BoxCollider`) nếu cần; (c) ưu tiên các việc `proposed` (`U-77c`, `U-77e`, `U-89`, `U-90`, `U-38`) ngay khi Khai duyệt `ready`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 09:0x (`U-91` bản vẽ U16–U20 + `U-44`/`U-59` kiểm toán hình học 4 góc)
- Đã gộp `4` commit PREP `wt-gemini` (`233c7664`, `U-91` 30 PNG ≤ 901 KB + 5 `2-ART.md` cho `U16..U20`), chạy `refresh_unity(force, all, compile=request)`: **0 error / 0 warning**, `0` `.meta` mới, Console sạch `0 error`.
- Xác minh `python3 unity/tools/gate0.py all` → **20/20 màn ĐẠT (`U1..U20`)**, 0 từ khoá tên công trình thật/logo/chữ thập đỏ/đối thủ; rà mắt các ảnh concept, mặt đứng & mặt bằng `U16..U20` và sửa 1 lỗi số nhỏ trong `U20/2-ART.md` (`14.23 m` → `16.62 m` cho phương án dự phòng `K 9×5` ở `z = 12.5`, khớp `twin-spire-minster-plan.png`).
- Hoàn thành kiểm toán **`U-44`** (chiếu tia 45° 4 góc xoay `v0..v3` ở `y = 1.5–3.0 m` & khung `CameraRig` `1080×1920`) và chấm **`U-59`** bản vẽ cho trọn lô `U16–U20` (10 dòng mới trong `metrics/feedback.csv`): phát hiện 5/5 phiếu `U16–U20` có lỗi che khuất 45° hoặc tràn khung `keep` (nặng nhất `U19` `T:+x` bị `W1+K` che `6/6` mọi góc, `U20` `W1/W2:-z` trụ giữa bị `N` 24 m che 100 % mọi góc, `U18` `G2` che trụ góc sau `T:+x:z-`, `U17` `K` tràn mép trái `x=0.012` và `M1/M2` che trụ giữa `T`, `U16` `S` chỉ lộ `39.3 % < 50 %`) và bàn giao bảng tọa độ đề xuất đã kiểm chứng toán học trong `handoff.md` để Claude dựng sạch ngay từ lần đầu ở `U-83`.
- Đã cập nhật `QUEUE.md` (`U-91` → `awaiting test`, cập nhật `U-44` & `U-59`) và `handoff.md`. Chuẩn bị cho lượt sau: chờ Claude chấm `U-91` và dựng `U-83` L16–L20 (để làm `U-43`/`U-51`/`U-59` và mở `U-77-L16-20`), hoặc làm ngay các việc `proposed` (`U-77c`, `U-77e`, `U-89`, `U-90`, `U-38`) khi Khai duyệt `ready`.


---

# notes-gemini — cập nhật PREP 2026-12-19 09:1x (`wt-gemini`, đồng bộ `cg-good-20261219-081438-50748-27807`)

## 1. Trạng thái đồng bộ & phạm vi PREP (3 mã U: `U-89`, `U-77e`, `U-77c`, 0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-081438-50748-27807` = `ad6bd8ea`, gồm `U-93` PASS) vào `wt-gemini` theo luật 18/12 (`0` xung đột; **không** merge `ws-unity` trực tiếp vì `STATE.md` đang có `commit_awaiting_verdict: 2f6b9923` Claude đang chấm).
- Khai vừa duyệt 19/12 09:0x các việc `ready` của Gemini theo thứ tự ưu tiên QUEUE: **`U-77e`**, **`U-89`**, **`U-77c`** (đủ hạn mức `≤ 3` mã U/lượt; **`U-85b`** sẽ làm ở lượt sau khi gộp xong 3 mã này).
- **Không** sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`, `metrics/*.csv` hay bất kỳ file gameplay nào (`Game.cs`, `App.cs`, `Sim.cs`, `Economy.cs`…) trong PREP để bảo đảm `0` xung đột với lượt của Claude (`U-77f`/`U-77d`/`U-83`).

## 2. Đã chuẩn bị xong 3 mã U (100 % vùng art / phần nhìn, 0 thay đổi logic / chữ ký public, 0 asset mới)
1. **`U-89` — `Assets/Scripts/CameraRig.cs:56`:**
   - Đổi `if (m.anchor || m.keep || m.prop) continue;` → `if (m.anchor || m.prop) continue;` để `Frame()` tính cả toà xanh bảo vệ (`keep`) vào hộp khung Plan `1080×1920` (`x 0.05–0.95, y 0.10–0.90`), khắc phục `6/12` màn `keep` cắt biên (`L19/L26/L30/L33/L35` + `L15`), giữ **`0 px` thay đổi** trên toàn bộ `L1–L14`.
2. **`U-77e` — `Assets/Scripts/Screens.cs` (`Ribbon`) & `Assets/Scripts/Hud.cs` (`RefreshPlaceHint`):**
   - `Screens.Ribbon`: tắt `resizeTextForBestFit` (vốn bị `HorizontalWrapMode.Overflow` vô hiệu ngang) và tính trực tiếp `fontSize` (`14..maxSz`) bằng `t.preferredWidth` so với thân trong của ribbon `maxW = w - padX * 2 - 6` (`padX = 0.14w` / `0.16w` cho `hard`), giữ mọi tiêu đề đơn dòng (`"NEW: BLUE BUILDING"`, `"LEVEL 10 CLEARED!"`, `"HARD LEVEL 14"`, `"WRECKING BALL"`) gọn sạch trong thân ribbon, không tràn ra 2 đuôi gập và không rớt 2 dòng.
   - `Hud.RefreshPlaceHint` + `Hud.Update`: đọc `activeGame.phase` (từ `GetComponentsInChildren<Game>()` trên `App`, không sửa `Game.cs`), tự ẩn `placeHintR` (`"Tap building to place TNT"`) khi `phase != Game.Phase.Plan` (lúc đếm ngược, nổ, sập, vung booster) để vùng đáy `L12-boom` sạch hoàn toàn.
3. **`U-77c` — `Assets/Scripts/Hud.cs`, `Assets/Scripts/Overlays.cs`, `Assets/Scripts/UIKit.cs` (phần nhìn):**
   - **Trạng thái `armed` chip booster (`Hud.cs`):** thêm hào quang vàng `chipGlow_<key>` (`ui-glow-red-soft` `#FFDB47`) phía sau `chip_<key>` (đổi pivot tâm `(0.5, 0.5)` giữ nguyên vị trí màn hình); `Hud.ChipState(key, n, live)` khi `live == true` đổi khung từ `ui-sq-blue` → `ui-btn-gold-rect` (cùng `spriteBorder 32` sắc nét) + bật hào quang + nhịp scale `1.03..1.085×` (tĩnh `1.06×` khi `Save.D.rm`), đồng thời đổi dòng hint đáy thành **`"Tap building to swing!"`** (`wreck`) / **`"Tap building to strike!"`** (`sky`) chữ vàng `#FFE47A`.
   - **Thu gọn `clearPill` thẻ Win (`Overlays.Cleared`):** đổi `childForceExpandWidth = false`, căn giữa viên `ui-pill-ice` gọn `204×46 px`, 1 hàng `[check] LEVEL CLEAR  +N` cân đối thay cho thanh giãn full `288 px`.
   - **Toast rương `5/5` sạch 1 dòng & không đè thẻ Win (`UIKit.cs` + `Overlays.Cleared`):** mở rộng `toastBg` `320 → 348 px` (`maxW = 316 px`), tự co `fontSize` `17 → 13` theo `preferredWidth` để `"Level Chest Unlocked: +100 Bonus Coins!"` nằm gọn **1 dòng duy nhất** (hết rớt cô đơn `"Coins!"`, chỉ wrap & nâng cao `52 px` nếu câu siêu dài); thêm `UI.PushToastTop()` / `PopToastTop()` + `ToastTopGuard` gắn trên `cleared` (kèm reset `toastTopCount = 0` trong `UI.ResetStatics()`) để toast rương & `+2x` hiện sạch trên dải trời trên cùng (`y = -(TopSafeCss + 24)`), không đè viền đáy thẻ Win hay nút `CLAIM`.
   - **4 mục gộp `U-77c` #4:**
     - `Overlays.Tutor.Update`: thêm `nearRight = (size.x * 0.5f - p.x) < 68f` lật ngang `ic-hand` (`scale.x = -k`, `ox = +6`) khi trỏ booster mép phải (L9/L19/L31), xoá sạch cắt `12.4 CSS px`.
     - `Overlays.PreLevel`: hạ khay `tray`/`tiles` `128 → 120 px`, `card` `316 → 308 px`, `tileY = anyLocked ? -50f : -60f`, `lvPill` offset `-4f` (`test-20261219-0201.md` §5).
     - `Hud.Build` / `CountDigit` / `Update`: trau chuốt `ff` sang `ui-pill-hud-dark` `64×30` có 2 mũi tên vàng `C.Timber` + nhãn `"3×"` + nhịp nhẹ (`!Save.D.rm`), và `count` sang `UI.bodyBold` `52 px` viền `C.Ink 5.5` chuyển sắc `3 (trắng) → 2 (#FFE259) → 1 (#FFB82E)`.
     - `Overlays.NewCardFallbackLine`: `"concrete"` trả `null` (bỏ copy lỗi thời `"Heavy slabs — target the supports!"`, đồng nhất `NEW: BRICK` & nhà trên đất `U-76`).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `Phone 1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận **0 error / 0 warning** trên 5 file C# sửa (`0` `.meta` mới).
2. **Kiểm chứng `U-89` (`CameraRig.cs`):**
   - Đo khung mở màn `1080×1920` cho **toàn bộ màn `keep`** (`L15, L17, L19, L20, L24, L26, L27, L28, L30, L33, L35` — xác nhận `100 %` toà chính + toà xanh lọt `x 0.05–0.95, y 0.10–0.90`) và **L1–L5** (xác nhận khung không đổi `0.000 px`, `P+B` thắng đợt 1 cả 5 màn). Chụp ảnh minh chứng `mac-shots/u89/` (vd `L15`, `L19`, `L26`, `L30`, `L33`).
3. **Kiểm chứng `U-77e` (`Screens.Ribbon` + `Hud.placeHint`):**
   - Chụp thẻ `NEW: BLUE BUILDING` ở L15 (`mac-shots/u77ce/L15-card-keep.png`): xác nhận `t.preferredWidth <= rect.width`, 1 dòng gọn trong thân ribbon.
   - Chụp `L12` lúc đang nổ/sập `phase == Settle` (`L12-boom.png`): xác nhận `placeHintR.activeSelf == False`, vùng đáy sạch.
4. **Kiểm chứng `U-77c` (trên `Phone 1080×1920`, lưu ảnh `mac-shots/u77ce/`):**
   - L9 bật `chip_wreck`: xác nhận chip đổi sang `ui-btn-gold-rect` + hào quang vàng + pulse, hint đáy đổi `"Tap building to swing!"` vàng; kiểm luôn `Save.D.rm = true` (tĩnh không rung/pulse).
   - L9 (hoặc L19) `ForcedUse` `U-23b`: xác nhận `ic-hand` lật ngang `scale.x < 0`, **0 px cắt mép phải**.
   - L10 (hoặc L5) thắng mốc rương `5/5`: xác nhận `clearPill` gọn ~`204×46 px` (`[check] LEVEL CLEAR +20`), toast `"Level Chest Unlocked: +100 Bonus Coins!"` nằm **1 dòng duy nhất** trên dải trời trên cùng, **0 đè thẻ Win / `CLAIM`**, và sau khi đóng `cleared` thì toast trở lại `y = 0.22`.
   - `PreLevel` L8 (`anyLocked`) & L18/L30: xác nhận khay `120 px` cân đối, `Lv.N` không chạm đáy.
   - Chụp `count` (`3-2-1`) + `ff` (`>> 3×`) lúc nổ L1/L3, và `Overlays.NewCard("Concrete", null)` (0 `captionBox`).
5. Khôi phục Save gốc byte-for-byte, thoát Play mode, viết báo cáo ngắn + cập nhật `QUEUE.md` (`U-89`, `U-77e`, `U-77c` → `awaiting test`) & `handoff.md`, commit dần và chạy `relay.sh gemini-done`.
6. **Lượt sau nữa (khi 3 mã trên PASS):** triển khai **`U-85b`** (tìm/thu thập âm thật CC0 / royalty-free có giấy phép rõ, xếp 3 lớp trầm–crunch–lạo xạo cắt dải 3–8 kHz chói, xuất 64 WAV + cảnh nổ mẫu 5 s + file nghe lần lượt vào `unity/.loop/run/sfx-demo/` + báo cáo nguồn/giấy phép `reports/research-<ngày>-u85b.md` chờ Khai nghe duyệt).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 10:5x (`U-89` + `U-77e` + `U-77c`)
- Đã gộp `5` commit PREP `wt-gemini` (`af5df82a` gồm `U-89`, `U-77e`, `U-77c`), chạy `refresh_unity(force, all, compile=request)`: **0 error / 0 warning** trong `Assets/Scripts/`, **0 `.meta` mới**, Console **0 error / 0 warning** suốt lượt Play và sau khi thoát Play.
- **Kết quả kiểm chứng Unity `Phone 1080×1920` (báo cáo `reports/research-20261219-u89-u77ce.md`):**
  - **`U-89` (`CameraRig.cs`):** quét trọn **`36/36` màn PASS**, **`11/11` màn `keep` PASS** (`x ∈ [0.078, 0.935], y ∈ [0.144, 0.880]`, sửa sạch `L15, L19, L26, L30, L33, L35`), `L01–L14` giữ nguyên `0.000 px`, `L1–L5` `P+B` thắng Đợt 1 **`5/5`** (`96.3–99.9 %`). Xuất `6` ảnh `mac-shots/u89/`.
  - **`U-77e` (`Screens.cs`, `Hud.cs`):** `"NEW: BLUE BUILDING"` `fontSize=23`, `prefW=215.7 ≤ 227.5 px` gọn sạch trong thân ribbon; `placeHintR` tự ẩn ở `Count`/`Boom`/`Settle` (`L12-boom-ff.png`).
  - **`U-77c` (`Hud.cs`, `Overlays.cs`, `UIKit.cs`):** chip Ball `armed` vàng + glow + pulse `1.03–1.084×` (tĩnh `1.06×` khi `rm`) + hint `"Tap building to swing!"`; `clearPill` Win `204×46 px`; toast rương `5/5` 1 dòng (`fontSize=17, prefW=307.5 ≤ 316 px`) ở dải trời trên (`+166.7 px` trên ribbon, `0` đè, tự trả `ancY=0.22` sau đóng); `Tutor` lật ngang `ic-hand` (`scaleX=-0.85, clipPx=0.00`); `PreLevel` `tray=120 px`; `ff` `64×30` 2 mũi tên vàng `3×` + `count` `52 px` đậm; `NEW: CONCRETE` `hasCap=False`. Xuất `8` ảnh `mac-shots/u77ce/`.
- Đã khôi phục Save gốc byte-for-byte (`776` byte, `exactMatch = True`), trả `runInBackground = false`, `timeScale = 1`, thoát Play mode, cập nhật `QUEUE.md` & `handoff.md`.
- **Kế hoạch lượt PREP / GO tiếp theo (sau khi 3 mã trên PASS, theo thứ tự ưu tiên mới Khai duyệt 19/12 09:1x–09:3x):**
  1. **`U-36b`** (`CityBackdrop.cs`): làm chi tiết dãy nhà nền phía sau bãi (4–6 kiểu low-poly có cửa sổ/viền mái/mái màu/cửa ra vào) + xoá dải xanh/đường nối cứng giữa skyline và mặt đất (`render ≤ +0.5 ms`).
  2. **`U-94`** (nghiên cứu `run/rd-competitors/drive-ux/` → `reports/research-<ngày>-u94.md` ẩn danh + áp nhóm chỉnh UX/UI phần nhìn lợi nhất).
  3. **`U-95`** (cửa sổ kính thật có phản chiếu/vệt sáng chéo + mảnh kính vỡ lấp lánh trên `CityBackdrop.cs`/`Fx.cs`), và nối tiếp `U-16b`, `U-38`, `U-90`, `U-85b`.


---

# notes-gemini — cập nhật PREP 2026-12-19 11:1x (`wt-gemini`, đồng bộ `cg-good-20261219-110002-86002-11499` + `bc2b18c0`)

## 1. Trạng thái đồng bộ & phạm vi PREP (đúng 3 mã U ưu tiên đầu QUEUE: `U-94`, `U-36b`, `U-95`; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- `wt-gemini` đã đồng bộ sạch lên `last_good_tag` mới nhất (`cg-good-20261219-110002-86002-11499` = `41ee0da1`, `U-89`/`U-77e`/`U-77c` PASS) cùng commit `bc2b18c0` (`U-94` báo cáo ẩn danh `reports/research-20261219-u94.md`).
- Toàn bộ 3 mã U chuẩn bị lần này nằm **100 % trong vùng ART độc quyền của Gemini** (`reports/research-20261219-u94.md`, `CityBackdrop.cs`, `Fx.cs`, `Shaders/{CitySkyBand,HorizonMeadow,WindowGlass}.shader`), **không** chạm `CameraRig.cs`, `Hud.cs`, `Screens.cs`, `Overlays.cs`, `UIKit.cs`, `QUEUE.md`, `handoff.md`, `DAILY.md` hay bất kỳ file gameplay/JSON nào → bảo đảm **`0` xung đột** khi `relay.sh` gộp vào `ws-unity`.

## 2. Đã chuẩn bị xong 3 mã U
1. **`U-94` (Bước 1 — Nghiên cứu UX/UI toàn bộ 5 gói `drive-ux/`, `209` tệp):**
   - Xuất báo cáo công khai sạch 100 % ẩn danh: **`unity/.loop/reports/research-20261219-u94.md`** (quét regex `0 hits` tên/URL đối thủ).
   - Đủ bảng *"Họ làm gì / Mình đang thế nào / Chỉnh gì"* cho 7 mảng (Home, Map, HUD, Thẻ Win/Lose/Oops, Booster Intro & Pre-Level, Shop, FTUE/Empty-tap) + Phụ lục A áp thẳng vào `U-36b`/`U-95` + Phụ lục B đúc kết `SOUND-HYBRID-CASUAL.md` cho `U-85b`.
   - Tôn trọng tuyệt đối quyết định đã khoá của Khai (BLAST từ L1, không nói trước bài học, không Upgrades/3 sao, không thêm cơ chế mới chưa duyệt); tách rõ 3 giỏ: phần nhìn Gemini (Nhóm 1 đang làm, Nhóm 2 & 3 cho lượt build kế tiếp), đề xuất logic Claude (`U-94a`) và mục mới chờ Khai (`U-94b`).
2. **`U-36b` (Dãy nhà nền 6 kiểu hoàn chỉnh & xoá dải xanh nhạt cứng chân trời):**
   - **`CityBackdrop.cs`:** thay `SpawnDistantHouse` (~`360` GameObject hộp trắng đơn điệu) bằng **`BuildNeighborhoodBatches`** gom toàn bộ **48 nhà nền 4 lớp độ sâu** vào **`~15` mesh batch theo vật liệu** (giảm mạnh draw call) với **6 kiểu kiến trúc low-poly** (nhà mái dốc gable + ống khói, biệt thự mái bánh ú hip, chung cư mái mansard có cửa sổ mái dormer & gờ tầng, nhà phố tiệm có mái hiên màu + cửa kính mặt tiền + ban công, chung cư bậc thang có lan can mái & tum kỹ thuật, nhà Địa Trung Hải có cửa chớp gỗ) — đầy đủ bệ đá, cửa ra vào, khung cửa sổ trắng & kính phản chiếu `WindowGlass` trên **cả mặt trước lẫn mặt hông**.
   - **Xoá dải xanh nhạt trống giữa đất & skyline:** kéo `SkylineBand` về `skyR = max(225, curLotR * 6.2)` (`yBase = -5.5`), thêm 2 vành cây công viên nối tiếp (`vMidGrove4/5`) + vành cây 360° (dùng chung đúng 1 draw call `AtlasProps`) để các lớp phủ trùng nhau `4–6%` chiều cao màn hình từ `Row 1` → `SkyBase`, bổ sung **`HorizonMeadow.shader`** (`Queue=Geometry+3`, 1 draw call vòng cỏ chuyển sương xanh-cây mịn từ `r = 88 → skyR + 12`) và làm mềm chân **`CitySkyBand.shader`** (`botFeather` + `_GroundMist`) để hàng cây skyline mọc liền mạch khỏi công viên ở mọi góc xoay 360°.
3. **`U-95` (Cửa sổ kính thật có chiều sâu phản chiếu + bắn mảnh kính lấp lánh khi vỡ):**
   - **`Assets/Resources/Shaders/WindowGlass.shader`:** shader kính kiến trúc GPU-instanced (`Queue=Geometry+1`, hoạt động cả khi `Sim.KdMesh` không có UV bằng nội suy toạ độ cục bộ, hoặc dùng UV khi `_UseUV=1` cho nhà nền) — có độ sâu phòng tối dần bên trong, phản chiếu bầu trời + mây theo góc nhìn, vệt sáng chéo đôi có thị sai khi xoay/sập, bóng hốc khung bên trong, Fresnel rìa kính và specular nắng.
   - **`CityBackdrop.cs` (`UpgradeWindowGlass`):** tự động nâng cấp mọi ô cửa kính khung trên toà chính (`L01–L15` và mở rộng tự động cho `L16–L36`, bảng màu 24 sắc chuẩn với sai số L1 `≤ 0.012` đã kiểm chứng Python **`0` va chạm** với mái slate/tôn/mái hiên xanh/spandrel kim loại; giữ nguyên 100 % vật lý/JSON/collider) và đăng ký số ô kính từng khối sang `Fx`.
   - **`Fx.cs` (`EmitWindowGlassShatter`):** khi khối mang cửa kính trúng nổ (`Blast`) hoặc vỡ (`Break`/`OnBlockFracture`), bắn thêm mảnh kính 3D lấp lánh (`DebrisShape.Shard`, tỉ lệ theo số ô kính, trần cứng `28` mảnh/`0.12 s` hoặc `14` khi `reduceMotion` + `PoolThrottle`) + chớp sáng `glints` + sương kính nhẹ + phát âm kính vỡ có giới hạn mật độ qua `AudioMan.I.MatSfx("glass_shatter", "glass", ...)`.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `Phone 1080×1920`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → **commit ngay 2 file `.meta` mới sinh** (`HorizonMeadow.shader.meta`, `WindowGlass.shader.meta`); xác nhận **0 error / 0 warning** trên `CityBackdrop.cs` & `Fx.cs`, `12/12` shader `ShaderUtil.ShaderHasError = False`.
2. **Kiểm chứng `U-36b` (`L1, L5, L11, L13, L15` + xoay 90°/180° trên L15):**
   - Chụp ảnh so trước–sau vào `unity/mac-shots/u36b/L{01,05,11,13,15}-plan.png` (+ góc xoay).
   - Xác nhận bằng mắt: dãy nhà nền có 6 kiểu mái/cửa/khung kính sắc nét, **hết sạch dải xanh nhạt trống & đường cắt cứng chân trời**, không che vùng chơi, khung `5/5` PASS `x 0.05–0.95, y 0.10–0.90`, `Camera.Render` delta `≤ +0.5 ms` so với mốc `u43-arches` (`0.74–1.87 ms`), 0 lỗi Console.
3. **Kiểm chứng `U-95` (`L1, L5, L11, L13, L15` lúc Plan & lúc nổ/sập):**
   - In số đo `CityBackdrop.LastWindowPaneCount` / `LastWindowBlockCount` & `Fx.I.WindowBlockCount` trên L1, L5, L11, L13, L15; rà mắt xác nhận **0 nhầm lẫn** sang mái/mái hiên/đồng hồ/vách.
   - Chụp ảnh trước–sau lúc Plan + lúc nổ vỡ vào `unity/mac-shots/u95/L{01,05,11,13,15}-{plan,shatter}.png`: thấy rõ kính phản chiếu trời + vệt sáng chéo có chiều sâu ở Plan, và mảnh kính lấp lánh `Shard` + `glints` bắn ra khi nổ/vỡ, tổng mảnh `ActiveDebrisCount <= 420`, render `≤ +0.5 ms`.
   - Chạy P+B `L1–L5` xác nhận số thắng & % không đổi (vật lý bất biến).
4. **Cập nhật tài liệu & bàn giao:** ghi báo cáo ngắn `reports/research-20261219-u36b-u95.md`, cập nhật `QUEUE.md` (`U-36b` & `U-95` → `awaiting test`; `U-94` ghi rõ Bước 1 xong báo cáo, tiếp tục Bước 2 ở lượt sau; mở đề xuất `U-94a` & `U-94b` `proposed`) & `handoff.md`, commit dần và chạy `relay.sh gemini-done`.
5. **Lượt sau nữa:** `U-94` Bước 2 (phần nhìn `Hud.cs`/`Overlays.cs` + chốt `U-16b`), `U-38` (dọn 53 PNG thừa), `U-90` (ASTC mobile), và `U-85b` (bộ âm thu thật CC0).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 11:5x (`U-36b` + `U-95` + `U-94` Bước 1 đủ 8/8 gói)
- Đã gộp `2` commit PREP `wt-gemini` (`bc2b18c0`, `0f05413a`), `refresh_unity`: **0 error / 0 warning** trong `Assets/Scripts/`, **`12/12` shader `hasError=False`**, commit ngay `2` `.meta` mới (`HorizonMeadow.shader.meta`, `WindowGlass.shader.meta`, `727d8fb0`).
- Tinh chỉnh độ đọc mảnh kính vỡ trên `393 px` trong `Fx.cs` (`EmitWindowGlassShatter`: mảnh kính xanh-trắng sắc nét hơn `1.05–1.42×`, `glints` `0.85–1.55 m / 0.22 s`) và bổ sung đủ 3 gói Drive mới (11:1x: `6-uxui-intro-premium-pastel`, `7-research-visual-gap`, `rs-kit`) vào `reports/research-20261219-u94.md` (`0 hits` tên/URL đối thủ).
- **Kết quả kiểm chứng Unity `Phone 1080×1920` (báo cáo `reports/research-20261219-u36b-u95.md`, Console 0 error / 0 warning):**
  - **`U-36b`:** 48 nhà nền 6 kiểu low-poly gom `22` mesh batch + `HorizonMeadowRing` + 2 vành cây công viên xoá sạch 100 % dải xanh chân trời (đã kiểm `L1/L5/L11/L13/L15` + xoay `+90°`/`+180°` trên `L15`); khung `5/5` PASS, `maxFog=0.0 %`, `Camera.Render` Plan = `1.49–1.99 ms` (`≤ +0.5 ms`). Xuất `7` ảnh `mac-shots/u36b/`.
  - **`U-95`:** nâng cấp toàn bộ ô cửa có khung (`L01 19`, `L05 15`, `L11 94`, `L13 216`, `L15 122`, `0` nhầm lẫn mái/mái hiên/đồng hồ); mảnh kính `Shard` + `glints` bắn rõ khi nổ/vỡ (`peakShards 25–56`, `ActiveDebrisCount ≤ 420`, `Camera.Render` đỉnh vỡ `1.98–2.60 ms < 3 ms`); hồi quy **`L1–5` P+B `5/5` thắng Đợt 1** (`94.4–100.0 %`). Xuất `10` ảnh `mac-shots/u95/`.
- Đã khôi phục Save gốc byte-for-byte (`796` byte, `exactMatch = True`), trả `runInBackground = false`, `timeScale = 1`, thoát Play mode, cập nhật `QUEUE.md` & `handoff.md`.
- **Kế hoạch lượt PREP / GO tiếp theo (ưu tiên đầu QUEUE):**
  1. **`U-96`** (nghiên cứu monetization IAA/IAP + thiết kế lại màn kết thúc của Đối thủ A theo `BRIEF-U96.md`, chụp ảnh các màn kết thúc City Blast hiện tại).
  2. **`U-99`** (thư viện ≥ 10 cơ chế độ khó bằng kết cấu từ `rs-kit` + `levels-gd` + `L1–L15`) và **`U-100`** (thiết kế lại logo HitMaker Studio + splash mở app theo hướng Khai nêu).
  3. Tiếp nối **`U-94` Bước 2** (chỉnh phần nhìn `Hud`/`Screens`/`Overlays` Batch 1) + **`U-16b`**, **`U-38`**, **`U-90`**, **`U-85b`**.
# notes-gemini — cập nhật PREP 2026-12-19 12:3x (`wt-gemini`, không merge `ws-unity` vì `59d7eec8` đang `commit_awaiting_verdict`)

---

# notes-gemini — cập nhật PREP 2026-12-19 12:3x–12:5x (`wt-gemini`, đã gộp `cg-good-20261219-123629-43370-19426`)

## 1. Trạng thái đồng bộ & phạm vi PREP (đúng trần 3 mã U `ready`: `U-96`, `U-99`, `U-100`; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã đồng bộ sạch `wt-gemini` lên `last_good_tag` mới nhất (`cg-good-20261219-123629-43370-19426` = `f0a5b392`, `U-36b`/`U-95`/`U-94` Bước 1 PASS, `STATE.md` có `commit_awaiting_verdict: none`) và gỡ gọn xung đột duy nhất trong `notes-gemini.md` để `relay.sh` gộp sạch vào `ws-unity` ở lượt `GO ROLE=build` kế tiếp.
- **Lưu ý 2 thay đổi nhỏ đi kèm từ commit PREP `2aff0a8e`:** `CityBackdrop.cs:594` nới `AtlasProps` bounds `400 → 600 m` (tránh frustum-cull hàng cây xa ở rìa khung) và `reports/research-20261219-u94.md` dọn nhãn viết tắt `VISUAL-H2H-SF → VISUAL-H2H`.
- **Đã đạt trần `≤ 3` mã U cho lượt PREP (`U-96`, `U-99`, `U-100`):** dừng chuẩn bị thêm việc mới, chờ lượt `GO ROLE=build` gộp và chốt trước khi mở đợt tiếp (`U-94` Bước 2 + `U-16b` + `U-38`/`U-90`/`U-85b`).

## 2. Đã chuẩn bị xong 3 mã U
1. **`U-96` (Monetization IAA/IAP, kinh tế, gói bán & thiết kế lại màn kết thúc của Đối thủ A):**
   - Báo cáo công khai ẩn danh 100 %: `unity/.loop/reports/research-20261219-u96.md` (`0 hits` tên game/gói độc quyền/URL đối thủ); bảng dẫn chiếu thô có tên nằm ở thư mục git ignore `unity/.loop/run/rd-competitors/u96-raw.md`.
   - Đủ 5 mục theo `BRIEF-U96.md`: (1) IAA vs IAP (`~77 % IAP` độ tin C, bản đồ vị trí/tần suất/thiếu dữ liệu); (2) kinh tế 3 chặng L1–10 / L10–30 / L30–100 đối chiếu thẳng `Economy.cs` (`U-82`, phát hiện lỗ hổng tổng thu L1–10 `510–820 < 900` xu cho nút cứu); (3) bảng gói bán Top-10 `≤ $7.99` & Fail Offer ngữ cảnh; (4) layout + thứ tự animation Win (2 pha stamp → dark full-screen) & Lose/Continue/Oops đặt cạnh ảnh City Blast hiện tại (`L14-win`, `L10-win-chest`, `L14-lose`, `L15-oops-lose`); (5) 8 đề xuất `U-96a`–`U-96h` xếp `P0/P1/P2` (rõ chủ Gemini/Claude, công sức, rủi ro, `proposed — cần Khai`, không đổi code/giá).
2. **`U-99` (Thư viện cơ chế độ khó bằng kết cấu — không bớt bom):**
   - Báo cáo công khai ẩn danh 100 %: `unity/.loop/reports/research-20261219-u99.md` (`0 hits` đối thủ).
   - **14 cơ chế kết cấu** phân 3 nhóm: Nhóm I (`#01–#10`, dùng ngay được trong `Sim.cs`/`levelgen`: trụ cứng `pierTnt 3–4`, giáp đa đợt `layer7`, lớp tiền cảnh chắn lõi, điểm yếu mặt khuất xoay camera, nhà xanh chặn hướng đổ, mặt bằng đa cụm chia bom, đế rộng `BaseRule n≥2`, bẫy khối phụ vs lõi, chuỗi thùng đỏ trong lõi, khung giằng thép); Nhóm II (`#11–#12`, tinh chỉnh `levelgen`/`hit7` có sẵn: mái nặng lệch tâm, khối bọc giáp chống nổ buộc dùng toà khác đè); Nhóm III (`#13–#14`, mới chờ Khai: sàn chuyển tầng 2 cao độ, khung chắn ngoại vi L53+). Kèm đủ 7 cột yêu cầu + ma trận áp dụng L8 & L16–L36 + 3 đề xuất `U-99a/b/c`.
3. **`U-100` (Thiết kế lại Logo HitMaker Studio & Màn Splash mở app):**
   - Báo cáo công khai: `unity/.loop/reports/research-20261219-u100.md` (0 tên game đối thủ, 0 ảnh đối thủ; ghi chép đầy đủ tên studio/game tham khảo ở thư mục ignore `unity/.loop/run/rd-competitors/u100-studio-refs.md`).
   - Đã xác minh đúng 3 studio Khai nêu (`Cypher Games` 100%, `Flow Games` 95%, `Loom Games` 98%) + đối chiếu 5 studio hybrid-casual đầu ngành + kiểm `ProjectSettings.asset` (Unity `6000.7.0f1` cho phép tắt logo `"Made with Unity"` bằng `m_ShowUnitySplashLogo: 0` và sửa `companyName: DefaultCompany`).
   - Đã vẽ & nén sạch **5 bảng mẫu PNG (`666–848 KB ≤ 1 MB`)** trong `unity/mac-shots/u100/`:
     - 3 hướng logo (mỗi hướng đủ Logo chính + Icon vuông + Bản 1 màu): `logo-concept-a-wordmark.png` (Tactile Wordmark cam-san hô, khuyên dùng), `logo-concept-b-monogram.png` (Kinetic Spark H indigo), `logo-concept-c-weave.png` (Playful Weave teal).
     - 2 mock splash động 5 khung (`≤ 2.5 s`): `splash-concept-1-snap-bloom.png` (`1.8 s`, iris reveal), `splash-concept-2-weave-drop.png` (`2.2 s`, sky crossfade).
   - Mở `U-100a/b/c/d` (`proposed — cần Khai`), **chưa thay logo/splash trong game**.

## 3. Kế hoạch lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`)
1. Xác nhận `refresh_unity` sạch (0 `.meta` mới vì không thêm asset trong `Assets/`).
2. Với `U-96`: chụp nhanh 1 ảnh thẻ Lose có nút Rescue (`70–84%`) trên build hiện tại (nếu cần bổ sung vào `mac-shots/u96/`), dẫn link bổ sung vào `research-20261219-u96.md`.
3. Cập nhật `QUEUE.md`: đánh dấu **`U-96`**, **`U-99`**, **`U-100`** → `done`, thêm các hàng `proposed — cần Khai` (`U-96a..h`, `U-99a..c`, `U-100a..d`) cho Khai duyệt; báo gọn vào `NEEDS_REVIEW.md` nếu Khai cần chọn hướng logo `U-100` và ưu tiên `U-96a..d`.
4. Nếu còn thời lượng trong lượt (chú ý giới hạn ≤ 3 mã U/lượt): chốt tiếp batch sau (`U-94` Bước 2 + `U-16b` + `U-38`/`U-90`/`U-85b`).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 13:0x (`U-101` + đóng `U-96`/`U-99`/`U-100`)
- Đã gộp `2` commit PREP `wt-gemini` (`2aff0a8e`, `c330af89`), chạy `refresh_unity`: **0 error / 0 warning** trên `Assets/Scripts/`, **0 `.meta` mới**, `12/12` shader sạch.
- **Hoàn thành `U-101` (ƯU TIÊN CAO — bỏ mây 3D bay ngang màn hình):**
  - Tái hiện chính xác lỗi ảnh Khai trên `L16 Station Hotel` (`camPos R = 188.4 m`, mây `SpawnCloud` ở `R = 115–140 m` bay cắt thẳng trước ống kính ở `49.4 m`, `+180°`, `t = 24 s` → `before-L16-rot180-t24s.png`).
  - Gỡ sạch `SpawnCloud()`, `cloudNodes`, `matCloud` và vòng quay mây trong `CityBackdrop.cs` (`+4/-40` dòng); giữ nguyên `CitySkyBand` (mây 2D vẽ xa) và **không chạm `Fx.cs`** (khói/bụi nổ giữ nguyên 100 %).
  - Kiểm chứng Unity `Phone 1080×1920` trên `L03, L11, L15, L16` × 4 góc xoay + `3,600` tick (`60 s`): `0` Cloud GO, `flatWhite 0.003–0.239 %`, `Camera.Render 0.76–3.38 ms`, `L01–L05` khung `5/5 PASS`, `Fx.I.Blast` L03 `158` hạt `@ 0.30 s`, `0` lỗi Console; khôi phục Save gốc byte-for-byte (`815` byte) và thoát Play mode.
  - Đã xuất `reports/research-20261219-u101.md` + 11 ảnh `mac-shots/u101/`.
- **Đóng `U-96`, `U-99`, `U-100` (`done` trong `QUEUE.md`), mở `U-99a/b/c` & `U-100a/b/c/d` (`proposed`), báo `NEEDS_REVIEW.md` cho `U-100` & giới hạn vùng file `relay.sh` của `U-102`.**
- **Kế hoạch PREP / GO tiếp theo (theo ưu tiên Khai 12:4x):**
  1. Ngay khi Claude xong lô **L16–20** (`U-83`) → làm `U-43`/`U-51`/`U-59`/`U-45` chơi mù 3 vai (`Gemini-moi/thuong/gioi`) + `U-77-L16-20`, và vẽ bản vẽ `U21–U25` (nếu Claude đã ra `1-GD-SPEC.md` `U21–U25`).
  2. Song song trong PREP (khi chờ Claude dựng L16–20): chuẩn bị phần hình ảnh + UI/layout của **`U-102`** (`Overlays.cs`, `Screens.cs`, `Hud.cs`, `UIKit.cs`, sprite `Resources/UI/` cho thẻ Win 2 pha + xu bay, thẻ OOPS riêng, badge thưởng `+50/+100` Hard/Boss, thẻ Fail Offer / Shop packs mock — toàn bộ trong vùng `$ART`/`$SHARED` của Gemini để không chạm gate `relay.sh`).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 13:4x (`U-85b` + `U-102` Bước 5 IAP & Shop)
- **`U-85b` (đã commit `2272f17f`, báo Khai ở `NEEDS_REVIEW.md`):** hoàn thành bộ âm đổ vỡ làm lại từ 10 gói âm thu thật `CC0 1.0` OpenGameArt (`221` mẫu gốc), xếp 3 lớp (thân trầm `40–150 Hz` + vỡ vụn `300–3 kHz` + đuôi mảnh rơi), cắt sạch dải chói `3–8 kHz` (`hi = 1 %`), xuất đủ `64/64` WAV (`Peak ∈ [-3.20, -2.10] dBFS`, `44.1 kHz Mono`, `MaxDC 0.0007`) + `01_demolition_scene_5s.wav` + `02_all_groups_preview.wav` vào `unity/.loop/run/sfx-demo/` (**chưa đưa vào game**, chờ Khai nghe duyệt). Nguồn & bảng kiểm toán phổ: `unity/.loop/reports/research-20261219-u85b.md`.
- **`U-102` Bước (5) — IAP & Shop trước (theo chốt Khai 19/12 13:0x, PASS `cg-good-20261219-134749-94680-15867`):**
  - Thêm `Assets/Editor/IapCatalogExporter.cs` (+ `.meta`): kiểm định `12/12` SKU `hitmaker.puzzlecity.cityblast.*` khớp `Economy.Iap` (`0` lỗi) và xuất `IAPProductCatalog.json` + `store-skus.csv` vào `unity/.loop/run/iap-export/`.
  - Nâng cấp `Screens.cs` (`ShowShop`): 5 khu (`SPECIAL OFFERS`: Daily, Starter Pack `$2.99` Lv.10+ 48 h, Remove Ads `$7.99`, Piggy Bank `$1.99`; `BUNDLES`: `$4.99`, `$7.99`, Coin Bundle `1,450`; `BOOSTERS` có nhãn `UNLOCKS LV.19/31`; `COIN PACKS` 2×3 `$1.99–$99.99`; `RESTORE PURCHASES` + hộp `SANDBOX IAP` giả lập tự chuyển `Services.IAP` khi gắn SDK).
  - Kiểm Unity `Phone 1080×1920`: 10/10 luồng mua/khôi phục mock PASS, hồi quy `L1–5` P+B **`5/5` thắng Đợt 1 (`94.4–100.0 %`)**, `Save` khôi phục nguyên bản `815` byte (`exactMatch = True`), Console `0` lỗi, xuất 5 ảnh `mac-shots/u102-iap/` + báo cáo `reports/research-20261219-u102-iap.md`.

---

# notes-gemini — cập nhật PREP 2026-12-19 13:5x (`wt-gemini`, đã gộp `cg-good-20261219-134749-94680-15867`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã U: `U-102` Bước `(1)(2)(3)`; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-134749-94680-15867` = `e14bde2d`, gồm `U-85b` + `U-102` Bước 5 Shop IAP `0ae6c004` PASS; `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini`.
- Chỉ sửa các file hoàn toàn thuộc vùng `$ART`/`$SHARED` cho phép của Gemini trong `relay.sh`:
  - `unity/CityBlastU/Assets/Scripts/Overlays.cs`
  - `unity/CityBlastU/Assets/Scripts/Hud.cs`
  - `unity/CityBlastU/Assets/Scripts/Screens.cs`
  - `unity/CityBlastU/Assets/Editor/IapCatalogExporter.cs`
- Không dùng sprite mới (`0` `.meta` phát sinh, kiểm tĩnh `0` sprite thiếu, `0` từ khoá đối thủ/mạng QC), giữ nguyên 100 % chữ ký public của `Overlays`, `Hud`, `Screens`.

## 2. Đã chuẩn bị xong trong PREP này (`U-102` — Bước `(1)`, `(2)`, `(3)` theo thứ tự Khai 19/12 13:0x: IAP trước → `(1)(2)(3)(6)` → `(4)` quảng cáo giả lập cuối cùng)

### A. Bước `(1)` (`U-96a` + `U-96b` + `U-96c`) — Màn Thắng 2 pha + Xu bay đếm lên + Thẻ `OOPS!` riêng (`Overlays.cs`)
1. **`Overlays.Cleared` (Màn Thắng 2 pha):**
   - **Pha 1 (`0.0 → 0.80 s`, bỏ qua mượt khi `Save.D.rm`):** màn tối nhẹ (`alpha 0.16`) để người chơi ngắm đống đổ nát, dập con dấu vàng **`CLEARED!`** squash-and-stretch + tia sunburst giữa cảnh cùng confetti/pháo hoa, sau đó chuyển mượt sang Pha 2.
   - **Pha 2 (Bố cục thoáng, xoá lặp số thưởng):**
     - Thanh trên đối xứng với thẻ Thua: nút **`Home`** góc trên trái + **ví xu sống** góc trên phải (`BuildCleanCoinPill`).
     - Bỏ hẳn pill lặp `LEVEL CLEAR +N` thừa sau `U-82`; thay dấu tick xanh trung tâm bằng **đống xu vàng cỡ lớn `ic-coin-stack` + huy hiệu tick xanh nhỏ góc + 1 số `+20/+50/+100` duy nhất**.
     - Tự động thả **8 đồng xu bay** từ đống xu lên ví góc trên phải, đếm tăng đơn điệu (`shownWallet`, chống giật lùi kể cả khi bấm `×2` sớm); mốc **Rương `5/5`** nảy nắp rương + thả thêm **6 đồng xu `+100`** bay lên ví!
     - Hàng nút đáy 1 dòng gọn gàng (`344×62` trong `393 px`): trái **`×2 +N`** (vàng, đổi `CLAIMED` + thả thêm 8 xu bay lên ví khi bấm; **chưa gắn biểu tượng/luồng quảng cáo** vì bước 4 làm sau cùng), phải **`NEXT LEVEL >`** (xanh lá, 1 chạm).
     - **Mốc mở sắp tới (`U-96e`):** tự hiện 1 pill nhỏ `"Next unlock: <Tên> at Lv.<N>"` khi còn `≤ 3` màn tới mốc `new`/`unlock` tiếp theo (vd L6–8 báo `Wrecking Ball at Lv.9`, L12–14 báo `Blue Building at Lv.15`).
2. **`Overlays.Lose` (Thẻ `OOPS!` riêng & thanh `%` động):**
   - Khi `reason` là **`OOPS!`**: thay thanh `%` cam (vốn gây hiểu nhầm khi đạt `88 %` vẫn thua) bằng **huy hiệu Toà Xanh `card-keep` kèm dấu `X` đỏ + pill `"Blue Building Damaged!"`** (đọc hiểu `< 1 s`); đổi chữ `HOLD TO SEE` khi giữ sang `"Blue Building hit · protect blue!"`.
   - Khi thua hết TNT (`OUT OF TNT!` / `SO CLOSE!`): thanh `%` chạy animation mượt `0 → pct` trong `0.55 s` (tắt khi `Reduce Motion`) + hiện dòng nhấn **`"Only N% short of 85%!"`** khi hụt `≤ 15` điểm.

### B. Bước `(2)` (`U-96d`) — Lối sống khi thua & thiếu xu `< 900` bằng IAP giả lập (không nút đỏ chết, chưa gắn Ads!)
- Khi `canRescue == true && Save.D.coins >= 900`: nâng cấp nút cứu vàng với `ic-tnt` + `+3 TNT` (L3+) / `+1 TNT` (L1–2) + pill giá `900`.
- Khi `canRescue == true && Save.D.coins < 900`: thay nút đỏ mờ chết (`interactable=false`) bằng thẻ sống **`FAIL OFFER` `$4.99`** (`hitmaker.puzzlecity.cityblast.fail_offer`: `+3 TNT now + 1,500 Coins [+1 Ball nếu đã mở]`, khớp `Economy.Iap.FailOffer`) mở hộp xác nhận **`SANDBOX IAP`** nội tuyến (không trừ tiền thật; tự chuyển sang `Services.IAP.Purchase` khi gắn SDK thật; khi bấm `SIMULATE BUY` cộng `1,500 + RescueCost` xu + `1` Ball nếu đã mở rồi gọi ngay `onRescue()` → trừ `RescueCost`, cộng `+3 TNT` và tiếp tục màn với số xu ròng đúng `+1,500`!).
- Nút **`+`** trên ví xu góc trên phải thẻ Thua mở nhanh hộp mock **`Mini Coin Pack` (`$1.99 = 1,000 Coins`)** ngay trên thẻ Thua (không mất ván), giúp nạp thử rồi thấy nút Rescue `900` xu tự bật vàng ngay lập tức!

### C. Bước `(3)` (`U-96e` + `U-96f`) — Badge thưởng Hard/Boss & khay Booster nhanh trên thẻ Thua (`Overlays.cs` + `Hud.cs` + `Screens.cs`)
- **`Screens.cs` (`BuildHome`):** thêm pill `+50 COINS` / `+100 COINS` căn giữa phía trên tab vàng `HARD`/`BOSS` của nút `PLAY` (ẩn hoàn toàn trên màn thường, không ảnh hưởng bố cục L1–L7); đồng thời đóng 2 góp ý của Claude ở `test-20261219-1347.md` §3: khoá đường `SANDBOX IAP` / mock restore bằng `Screens.AllowMockIap` (`Application.isEditor || Debug.isDebugBuild`, bản release khi `!IAP.Ready` báo `"Store unavailable"` thay vì tặng miễn phí) và sửa `ApplePriceTier` gói `$99.99` trong `IapCatalogExporter.cs` (`60 → 87`).
- **`Overlays.cs` (soát lỗi tĩnh trước khi Unity compile):** dùng chung `Screens.StoreSku(...)` cho Fail Offer (`failoffer`) & Mini Coin Pack (`coins.1000`) + ghi `Save.D.shop.txn` & khoá `Screens.AllowMockIap`, khôi phục `Hud.I.Hide(false)` (và cập nhật chip `wreck` nếu nhận `+1` Ball) khi bấm Rescue/Fail Offer, và tránh tween đếm xu `WinSequenceRoutine` ghi đè số `×2` khi người chơi bấm `×2 +N` sớm.
- **`Overlays.PreLevel`:** thêm badge **`REWARD +50 COINS`** (Hard) / **`REWARD +100 COINS`** (Boss) ngay dưới ribbon; sửa phụ đề trước Lv.9 từ `"Pick Your Boosters"` → `"Boosters unlock at Lv.9"` khi cả 3 ô đang khoá.
- **`Hud.BuildU61b` (`HardBanner`):** thêm pill **`+50 COINS`** / **`+100 COINS`** ngay dưới dòng `⚠ Hard! ⚠` / `⚠ Boss! ⚠` đầu màn.
- **`Overlays.Cleared` & `Overlays.Lose`:** gắn pill **`HARD REWARD · +50`** / **`BOSS REWARD · +100`** trên màn Hard/Boss.
- **`Overlays.Lose` (`U-96f`):** khi người chơi đã mở `≥ 1` booster (Lv.9+), hiện 1 hàng **`BOOSTERS`** gọn (`42 px`) cho phép xem số lượng và bấm mua bổ sung (`GetMore`) ngay trước khi bấm `TRY AGAIN` (giữ nguyên thử lại 1 chạm).

### D. Ghi chú Bước `(6)` (`U-96g` xu khởi điểm L1–10) & Bước `(4)` (Ads giả lập)
- **`U-96g` (xu khởi điểm L1–10):** `Save.cs` nằm ngoài vùng file cho phép Gemini trong `relay.sh` → lượt `GO` sau ghi đề xuất 1 dòng cho Claude (hoặc bàn Khai chọn giữa tặng xu khởi điểm trong `Save.cs` vs dùng nút Rewarded `+3 TNT` ở Bước 4).
- **Bước `(4)` (quảng cáo giả lập):** đúng chỉ đạo Khai 19/12 13:0x, để làm sau cùng ở lượt sau.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`)
1. `refresh_unity(force, all, compile=request)` → xác nhận **0 error / 0 warning** trên `Overlays.cs`, `Hud.cs`, `Screens.cs`, `IapCatalogExporter.cs`, **0 `.meta` mới**.
2. Kiểm trực quan trên Unity `Phone 1080×1920` (đọc ở `393 px`) & chụp ảnh vào `unity/mac-shots/u102-endscreens/`:
   - **Home (Hard/Boss):** kiểm badge `+50 COINS` / `+100 COINS` trên nút Play khi màn kế là Hard (L8) / Boss (L10).
   - **L1/L5 Win:** Pha 1 con dấu `CLEARED!` trên đống đổ nát (`+0.25 s`) → Pha 2 thẻ Thắng (không còn pill `LEVEL CLEAR` lặp, có ví xu góc trên phải + nút Home góc trên trái + hàng nút đáy `×2 +N` & `NEXT LEVEL >`) → bấm `×2` kiểm xu bay + ví tăng đúng + nút đổi `CLAIMED`; L5 kiểm Rương `5/5` nảy + `+100` xu bay.
   - **L8 Hard & L10 Boss:** kiểm badge `REWARD +50/+100 COINS` trên `PreLevel`, `HardBanner`, thẻ Win (`Next unlock: Wrecking Ball at Lv.9` ở L8!) và thẻ Lose.
   - **L3/L14 Lose (`70–84%`, ví `< 900` vs `≥ 900`):** kiểm thanh `%` chạy + `"Only N% short!"` + Fail Offer `$4.99` mock (thay nút đỏ chết) + bấm `+` nạp nhanh `$1.99` thấy nút Rescue `900` bật vàng + khay `BOOSTERS` nhanh (từ Lv.9+).
   - **L15 `OOPS!`:** kiểm huy hiệu Toà Xanh + dấu `X` đỏ + `"Blue Building Damaged!"` (0 còn thanh `%` cam gây hiểu nhầm).
3. Chạy hồi quy `L1–L5` P+B (đảm bảo 5/5 thắng Đợt 1, khung 5/5 PASS), khôi phục Save gốc byte-for-byte, thoát Play mode, xuất báo cáo `unity/.loop/reports/research-20261219-u102-endscreens.md`, cập nhật `QUEUE.md` & `handoff.md`.
4. **Ưu tiên số 1 nếu Claude đã xong màn mới L16–20 (`U-83`) hoặc phiếu `U21–25`:** xử lý việc màn (`U-43`/`U-51`/`U-59`/`U-45` chơi mù/`U-77` hoặc vẽ 3 PA `U21–25`) song song hoặc trước bước `(4)`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 14:3x (`U-102` Bước 1·2·3: Màn Thắng 2 pha, OOPS!, Fail Offer IAP, Badge Hard/Boss)
- Đã gộp `5` commit PREP `wt-gemini` (`eb8ee93f`), `refresh_unity`: **0 error / 0 warning** trên toàn bộ `Assets/Scripts/` & `Assets/Editor/IapCatalogExporter.cs`, **0 `.meta` mới**.
- **Sửa 3 lỗi hình phát hiện khi kiểm trực quan vòng 1 trên `Phone 1080×1920`:**
  1. `Overlays.cs` (`Lose` `lvRow/tierPill`): đặt `sizeDelta = (104, 22)` + `UI.FitSlice(tp)` (sửa hình tròn `104×104` thành pill gọn `(104, 22)`).
  2. `UIKit.cs` (`ApplyToastPos`): đẩy `ToastTopGuard` xuống `y = -(TopSafeCss + 74)` để toast màn Thắng nằm gọn giữa top bar (`Home` + ví xu) và ribbon (`ovToastTop = False, ovToastCard = False`).
  3. `Overlays.cs` (`Cleared` `nextUnlock` icon): cố định `sizeDelta = (20, 20)`.
- **Kiểm chứng vòng 2 trên Unity `Phone 1080×1920` (`0` lỗi / `0` cảnh báo Console):**
  - Đủ `14/14` ảnh sạch (`540×960`, `339–750 KB`) trong `unity/mac-shots/u102-endscreens/` + báo cáo `unity/.loop/reports/research-20261219-u102-endscreens.md`.
  - Xác nhận: Home L8 `+50 COINS` / L30 Boss `+100 COINS`, `PreLevel` L8 (`REWARD +50 COINS` + `"Boosters unlock at Lv.9"`), HUD Hard/Boss Banner (`+50/+100 COINS`), Win 2 pha + xu bay khớp chính xác `Save.D.coins` (`120/120`, `320/320`), `×2` đổi `CLAIMED`, `Next unlock: Wrecking Ball at Lv.9`, `Fail Offer $4.99` (`hitmaker.puzzlecity.cityblast.failoffer`, net `+1,500` xu, `+1` Ball, `Hud.Hide(false)`), nạp nhanh `+` `$1.99` tự bật nút vàng `900`, thẻ `OOPS!` L15 riêng (`hasMeter=False, hasOopsHero=True`).
  - Hồi quy **`L1–L5` P+B: `5/5` thắng Đợt 1 (`86.0–100.0 %`)**, khung `5/5` PASS, khôi phục `Save` gốc nguyên bản `815` byte (`exactMatch = True`), `runInBackground = false`, đã thoát Play mode.
- **Kế hoạch tiếp theo:** chờ Claude chấm `U-102` Bước `(1)(2)(3)`; nếu Claude xong lô **L16–20** (`U-83`) hoặc phiếu `U21–25` thì ưu tiên làm phần màn (`U-43`/`U-51`/`U-59`/`U-45` chơi mù/`U-77` hoặc bản vẽ `U21–25`), còn thời gian thì hoàn thiện Bước `(4)` lớp `Ads` giả lập cuối cùng của `U-102`.

---

# notes-gemini — cập nhật PREP 2026-12-19 14:4x (`wt-gemini`, đã đồng bộ `cg-good-20261219-143858-94680-23202`)

## 1. Trạng thái đồng bộ & phạm vi PREP (`U-102` Bước `(4)` cuối cùng; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-143858-94680-23202` = `ddd0ca9c`, `U-102` Bước `(1)(2)(3)` `0f9cec6c` PASS; `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini`, gỡ xung đột duy nhất trong `notes-gemini.md` (`Overlays.cs` & `Screens.cs` auto-merge sạch 0 xung đột).
- **Kiểm toán tĩnh bổ sung (`Overlays.cs`):** (1) bảo vệ nhánh Release không SDK (`!UsingRealAdsSdk() && !AllowMockAds`) trong `MockAds.TryShowPostWinInterstitial` dừng sớm (`skip:no_sdk`) trước khi cộng `intShownSession` / bắn analytics; (2) chặn `if (onRescue == null) return;` trước khi tạm cộng `RescueCost` ở `lose_tnt`; (3) gọi `UI.FitSlice` cho 3 pill mảnh `tagPill`/`usedPill` (`24–26 px`) & bật `Wrap/Overflow` cho `tRew` 2 dòng trong `ShowInlineMockIap`; (4) kiểm toán chiều cao `Overlays.Lose` cực đại L14 (`505 px` trong dải trống `718 px` của canvas `852 px` → không đè top bar hay `HOLD TO SEE`), quét regex từ khoá đối thủ/mạng QC **`0 hits`**, đủ 100 % sprite tham chiếu.
- Kiểm tra `unity/levels-gd/` & `Resources/Levels/`: Claude chưa dựng `L16–20` mới và chưa có phiếu `U21–U25` → ưu tiên song song theo Khai 19/12 12:4x & 13:0x là hoàn thiện **`U-102` Bước `(4)` — Lớp `Ads` giả lập (Mock Ads) cuối cùng**, hoàn toàn độc lập mạng quảng cáo (**0 SDK thật, 0 tên mạng quảng cáo, 0 tên đối thủ**, tự động nhường sang `Services.Ads` khi Khai chọn và gắn SDK thật sau này).
- Chỉ sửa đúng 2 file thuộc vùng `$SHARED` cho phép của Gemini (`Overlays.cs`, `Screens.cs`), không sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `UIKit.cs` hay file gameplay nào; `0` `.meta` mới.

## 2. Đã chuẩn bị xong trong PREP này (`U-102` Bước `(4)` — Mock Ads độc lập mạng quảng cáo)
1. **Lớp `MockAds` (`Overlays.cs`, `[NoAutoStaticsCleanup]` + `ResetStatics()`):**
   - Khoá an toàn release `AllowMockAds` (`Application.isEditor || Debug.isDebugBuild`, khớp `Screens.AllowMockIap`): khi `Services.Ads` gắn SDK thật (`RewardedReady()` / `!(Services.Ads is StubAds)`), tự chuyển 100 % sang `Services.Ads`; trong Editor/Dev bật modal **`SANDBOX AD`** giả lập rõ ràng (0 mạng thật) kèm log `Services.Log` + `Services.Analytics.Event`.
   - **Rewarded #1 — `win_x2` (`Overlays.Cleared`):**
     - L1–L4 (FTUE): giữ `×2` miễn phí tức thì (không quảng cáo, icon xu vàng).
     - L5+ (khi `RewardedAvailable()`): nút `×2 +N` hiện icon `ui-ic-white-play`, mở `SANDBOX AD` (`COMPLETE AD` → cộng `+totalCoins`, đánh dấu `CLAIMED`, thả 8 xu bay lên ví, bật cờ `watchedRvThisWin` & `lastRvTime` chặn interstitial ngay sau đó; `SKIP` → 0 xu, nút vẫn bấm lại được).
     - Mua `No Ads` **KHÔNG** cắt Rewarded (đúng lời hứa `PORT-NOTES.md`).
   - **Rewarded #2 — `lose_tnt` (`Overlays.Lose` khi `canRescue && levelN >= 5`):**
     - Hiện nút **`▶ FREE +3 TNT`** (`+1` ở L1–2) song song nút cứu xu `900` (khi đủ xu) hoặc phía trên thẻ `Fail Offer $4.99` (khi `< 900` xu) — lấp khoảng trống người chơi không nạp tiền vẫn có lối cứu ở màn Khó L8+!
     - Khi `COMPLETE AD`: cộng tạm đúng `Economy.RescueCost` rồi gọi `onRescue()` → `Game.Rescue()` trừ lại `Economy.RescueCost`, kết quả **chênh ví ròng = `0` xu**, thêm **`+3 TNT` miễn phí**, mở lại `Hud.I.Hide(false)` và tiếp tục ván ngay ở pha `Plan`! `SKIP` không cộng gì.
   - **Rewarded #3 — `booster_free_<key>` (`Overlays.GetMore`):**
     - Thêm nút **`▶ +1 FREE`** dưới nút mua `×3` bằng xu, giới hạn cứng **1 lần / màn / loại booster** (tự reset mỗi khi tạo `Game` mới qua `FindFirstObjectByType<Game>().GetInstanceID()` mà không đụng `Game.cs`); sau khi nhận 1 lần trong màn đổi sang pill `"Free +1 used this level"`.
   - **Interstitial sau THẮNG — `win_next` / `win_home` (KHÔNG BAO GIỜ sau THUA):**
     - Đủ 7 cổng kiểm soát theo lịch đã chốt: (1) `!Save.D.shop.noAds`; (2) `levelN >= 15`; (3) qua `120 s` đầu phiên (`SessionGraceSec`); (4) màn kế không phải Boss; (5) không vừa xem Rewarded (`!watchedRvThisWin` & cách `lastRvTime ≥ 60 s`); (6) `≥ 2` màn thắng từ lần interstitial trước (`WinsBetweenInterstitials`); (7) cách lần trước `≥ 90 s` (`InterstitialCooldownSec`).
     - Hiện `SANDBOX AD` (`INTERSTITIAL · POST-WIN · LV.N`) với **`CLOSE & CONTINUE`** và nút nâng cấp nhanh **`REMOVE ADS · $7.99`** (gọi thẳng `Overlays.ShowInlineMockIap`, mua xong bật `Save.D.shop.noAds = true` và đi tiếp vào màn kế).
     - `Overlays.Lose` **KHÔNG** có bất kỳ lời gọi interstitial nào.
2. **Nút `NO ADS` đối xứng trên Home (`Screens.cs`):**
   - Đặt ở cột trái `y = 0.48` (đối xứng `BOOSTS` cột phải), **chỉ hiện từ L15+ (`Save.D.level >= 14`) khi `!Save.D.shop.noAds`** (ẩn sạch ở L1–L14 và ẩn ngay sau khi mua), bấm mở thẳng `RequestIapPurchase` gói `Remove Ads $7.99`.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`)
1. `refresh_unity(force, all, compile=request)` → xác nhận **0 error / 0 warning** trên `Overlays.cs`, `Screens.cs`, **0 `.meta` mới**.
2. Kiểm chứng toàn diện `U-102` Bước `(4)` trên Unity `Phone 1080×1920` (chụp ảnh vào `unity/mac-shots/u102-ads/`):
   - **Home L1–14 vs L15+:** L1–14 không có nút `NO ADS`; L15+ hiện `NO ADS` đối xứng cột trái, mua xong biến mất.
   - **Rewarded `win_x2` (L1 vs L5):** L1 giữ icon xu + bấm ăn ngay; L5 hiện icon `play` → test cả `SKIP` (0 xu, còn bấm được) lẫn `COMPLETE AD` (`×2` xu + xu bay + `CLAIMED`), xác nhận vẫn hiện khi `noAds == true`.
   - **Rewarded `lose_tnt` (L14 `< 900` xu & `≥ 900` xu):** kiểm bố cục 0 chồng lấn (`ovTopCard/ovCardBot = False`), test `COMPLETE AD` → `+3 TNT`, ví xu ròng `Δ = 0`, `Hud` mở lại, vào `Plan` sạch.
   - **Rewarded `booster_free` (`Overlays.GetMore` L9):** test `COMPLETE AD` → `+1` Ball, mở lại `GetMore` trong cùng màn thấy `"Free +1 used this level"` (khóa 1/màn/loại).
   - **Interstitial Post-Win (7 cổng + 0 sau thua):** dùng `MockAds.ResetSessionForTest(...)` xác nhận đủ cả 7 nhánh (`below_L15`, `grace_120s`, `wins_lt_2`, `shown` ở thắng #2 sau 120 s, `cooldown_90s`, `after_rv`, `before_boss`, `no_ads`, và **0 interstitial sau Lose**), kiểm nút `REMOVE ADS · $7.99` trong modal Interstitial.
3. Hồi quy `L1–L5` P+B (`5/5` thắng Đợt 1, khung `5/5` PASS), khôi phục Save gốc byte-for-byte, thoát Play mode.
4. Viết báo cáo tổng hợp đầy đủ **`unity/.loop/reports/research-20261219-u102.md`** (bảng tất cả điểm chạm monetization: màn nào, khi nào, thưởng gì, giá, nguồn R&D, tổng hợp ảnh IAP + Endscreens + Ads), cập nhật `QUEUE.md` & `handoff.md`.
5. **Lưu ý ưu tiên màn:** nếu khi vào lượt `GO` Claude đã dựng xong màn mới `L16–20` (`U-83`) hoặc ra phiếu `U21–U25`, ưu tiên kiểm nhanh `U-102` Bước 4 rồi xử lý việc màn ngay.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 15:4x (`U-102` Bước 4 Mock Ads + `U-43`/`U-51`/`U-59` L16 `Terminus Hotel`)
- Gộp 3 commit PREP `wt-gemini` (`54a9df99`: `U-102` Bước 4 Mock Ads); sửa tương thích Unity `6000.7` (`Overlays.cs` `MockAds.SyncCurrentRun`: `FindFirstObjectByType`/`GetInstanceID` → `FindAnyObjectByType<Game>()` + `static Game lastGameRef`), `refresh_unity`: **0 error / 0 warning** trên `Assets/Scripts/`, **0 `.meta` mới**.
- **Hoàn thành trọn bộ `U-102` Bước (4) (`dfdcb948`):** kiểm tự động toàn bộ luồng Mock Ads trên Unity `Phone 1080×1920` (Home L14/L15 `NO ADS` `Y_DELTA=0.00`, RV `win_x2` L1 FTUE vs L5 `SKIP`/`COMPLETE` + giữ khi `noAds`, RV `lose_tnt` L14 `<900` & `≥900` 0 chồng lấn + chênh ví `0`, RV `booster_free` khóa 1/màn/loại `"Free +1 used this level"`, Interstitial Post-Win đủ 7 cổng + `REMOVE ADS $7.99` + `0` sau thua), rà mắt đủ `13/13` ảnh `540×960` (`mac-shots/u102-ads/`), xuất báo cáo tổng hợp `reports/research-20261219-u102.md` (`0 hits` đối thủ/mạng QC).
- **Hoàn thành `U-43` + `U-51` + `U-59` cho L16 `Terminus Hotel`:** mở `FixWallArchDiscs` cho mọi slot `≥ 1` (hết sạch 32 đĩa vòm cửa nằm ngang `flatHoriz = 0`), skin `T` gạch đỏ Victoria `#BE4B39` + mansard đá phiến lì `#465466` + lõi vỡ gạch đỏ, tách `S` mái đá phiến `#4A5D72` vs `B` gạch sáng mái ngói `#BC5434` (giữ ống khói), `86` ô kính `WindowGlass` (`68` khối), chấm `24.5/25` vào `feedback.csv`, xuất `reports/research-20261219-u43-L16.md` + 4 ảnh `mac-shots/u43-L16/`.
- Hồi quy `L1–L5` P+B: **5/5 WIN Đợt 1 (`94.09–100.00 %`)**, khung `L1–L5` & `L16` `6/6` PASS, `0` lỗi Console; khôi phục `Save` gốc byte-for-byte (`815` byte), `runInBackground = false`, đã thoát Play mode.
- **Kế hoạch tiếp theo:** chờ Claude chấm `U-102` Bước 4 + `U-43` L16 và dựng tiếp `L17–L20` (`U-83`); khi có `L17–L20` ưu tiên làm `U-43`/`U-51`/`U-59`/`U-45` chơi mù 3 vai (`Gemini-moi/thuong/gioi`) + `U-77-L16-20`; trong PREP song song có thể triển khai **`U-100a`** (logo HitMaker Hướng A + Splash `1.8 s` Khai đã chọn 19/12 14:5x, không chen việc màn).

---

# notes-gemini — cập nhật PREP 2026-12-19 15:5x (`wt-gemini`, đã đồng bộ `cg-good-20261219-150828-64487-3108`)

## 1. Trạng thái đồng bộ & phạm vi PREP (`U-100a`; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-150828-64487-3108` = `b9c8e5e7`, gồm `2166c10e` Khai duyệt `U-100a` `ready` + L16 `e938e30c` PASS; không merge `ws-unity` trực tiếp vì `cfb378dd` đang `commit_awaiting_verdict`).
- Kiểm tra `unity/levels-gd/` & `Resources/Levels/`: chưa có L17–20 mới và chưa có phiếu `U21–U25` → thực hiện đúng chỉ đạo Khai 19/12 14:5x: chuẩn bị **`U-100a`** (*Triển khai Logo Hướng A `Tactile Wordmark` cam-san hô + Splash 1 `Snap & Bloom` `1.8 s`*) trong PREP song song, không chen việc màn L16–30 và không đụng các việc sau L30 (`U-16b`/`U-38`/`U-90`).
- Chỉ sửa/thêm trong vùng `$ART`/`$SHARED`/`mac-shots/` cho phép của Gemini (`Resources/Home/studio-{logo,wordmark,spark}.png`, `Resources/Shaders/SplashIris.shader`, `Scripts/Screens.cs`, `mac-shots/u100/export/*.png`, `notes-gemini.md`). Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `Overlays.cs`, `CityBackdrop.cs` hay file gameplay nào → 0 xung đột khi gộp vào `ws-unity`.

## 2. Đã chuẩn bị xong trong PREP này (`U-100a`)
1. **Bộ PNG chuẩn Logo HitMaker Hướng A (`Tactile Wordmark` cam-san hô, xuất vector CoreText/CoreGraphics `.AppleSystemUIFontRounded-Heavy` + tia sáng 4 cánh Bezier, không viền đen comic):**
   - **Runtime (`Assets/Resources/Home/` — chỉ giữ 3 PNG thực sự dùng lúc chạy, tránh rác VRAM `U-38`):**
     - `studio-logo.png` (`1024×384`, `136.1 KB`, thay logo cũ — giữ nguyên GUID `.meta` cũ): lockup hoàn chỉnh `hitmaker` + tia sáng vàng trên chữ `i` + `STUDIO`, dùng cho nhánh `Reduce Motion` & fallback.
     - `studio-wordmark.png` (`1024×256`, `101.4 KB`): chữ `hıtmaker` không chấm `i` để tia sáng vàng bay & xoay độc lập. Toạ độ chuẩn hoá đo chính xác trên tâm chữ `ı`: `(-0.25408, +0.24169)`.
     - `studio-spark.png` (`256×256`, `87.6 KB`): tia sáng 4 cánh vàng nắng (`#FFFABD → #FFE061 → #FFB833`) có quầng ấm mềm.
   - **Bộ Brand Kit giao Khai (`unity/mac-shots/u100/export/` — ngoài `Assets/Resources/`, `0` VRAM):**
     - `hitmaker-logo-main.png` (`1024×1024`, `770.3 KB`): bản chính trên nền chuyển sắc cam-san hô.
     - `hitmaker-icon-square.png` (`512×512`, `217.4 KB`): icon vuông bo squircle `hm` + tia sáng vàng.
     - `hitmaker-mono-white.png` (`1024×384`, `26.0 KB`) & `hitmaker-mono-dark.png` (`1024×384`, `34.0 KB`): bản 1 màu trong suốt.
2. **Shader `Assets/Resources/Shaders/SplashIris.shader` (`CityBlast/SplashIris`):**
   - Vẽ trực tiếp nền chuyển sắc radial cam-san hô (`#FF5933 → #EB381F → #C42114`) không tốn texture nền, có vệt sáng chéo lướt nhẹ pha Brand Hold (`_Sheen`), và cắt lỗ mở tròn mềm **Iris Reveal** (`_Iris`) kèm viền sáng cam-san hô (`#FF7D46`) lộ thẳng màn Home 3D ban ngày phía dưới. Dùng `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha` (giữ `alpha = 255` sạch khi chụp RGBA).
3. **Animation Splash 1 `Snap & Bloom` (`1.80 s`) trong `Screens.cs` (`Studio()`):**
   - Giữ nguyên chữ ký `public IEnumerator Studio()` (không đụng `App.cs` hay `AudioMan.cs`).
   - **`0.00–0.25 s` (Instant Color):** nền cam-san hô rực + hạt tia sáng vàng giữa màn nảy và nén chờ bung.
   - **`0.25–0.65 s` (Elastic Pop):** wordmark `hitmaker` bung đàn hồi `OutBack` (`0.58 → 1.06 → 1.0`) + vòng sáng bloom + 4 tia sáng nhỏ toả nhẹ + tia sáng chính bay vòng cung xoay `45° → 0°` đáp đúng chấm chữ `i` (`-77.75, +34.49`) + phát âm sting pop-marimba 2 nốt ấm `C5→G5` (`0.38 s`, đỉnh `-7.96 dBFS ≤ -6 dBFS`, tôn trọng `Save.D.mute`).
   - **`0.65–1.35 s` (Brand Hold):** dòng `S T U D I O` (`UI.body`) hiện êm + vệt sáng chéo lướt qua nền + chấm tia sáng chớp nhẹ.
   - **`1.35–1.80 s` (Iris Reveal):** logo mờ nhẹ khi vòng tròn mềm mở bung từ tâm lộ thẳng màn Home đang sống (`0` khung đen), giải phóng toàn bộ `Material`/`Texture2D`/`Sprite`/`AudioClip` trong `finally`.
   - **Reduce Motion (`Save.D.rm`):** tự chuyển sang fade êm `1.20 s` dùng `Home/studio-logo`, không nảy/xoay/iris.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`)
1. **Trong 10 phút đầu:** `refresh_unity(force, all, compile=request)` → **commit ngay 3 file `.meta` mới sinh** (`studio-wordmark.png.meta`, `studio-spark.png.meta`, `SplashIris.shader.meta`), xác nhận **0 error / 0 warning** trên `Screens.cs` và `ShaderUtil.ShaderHasError(CityBlast/SplashIris) = False`.
2. **Kiểm trực quan trên Unity `Phone 1080×1920` (chụp 5 khung chuỗi vào `unity/mac-shots/u100a/`):**
   - Chạy `Screens.I.Studio()` trên Home sống, chụp các mốc `0.12 s` (seed spark), `0.40 s` (elastic pop + bloom ring), `0.95 s` (brand hold — kiểm căn thẳng chấm tia sáng trên thân chữ `ı` + `STUDIO`), `1.55 s` (iris reveal lộ thành phố Home), `1.85 s` (Home sạch, 0 object `studio` sót).
   - Kiểm nhánh `Save.D.rm = true` (fade `1.2 s` sạch) và `Save.D.mute = true` (0 phát âm), rồi khôi phục Save gốc byte-for-byte.
   - Hồi quy `L1–L5` P+B (đảm bảo 5/5 thắng Đợt 1, 0 lỗi Console).
3. Xuất báo cáo ngắn `reports/research-20261219-u100a.md`, cập nhật `QUEUE.md` (`U-100a` → `awaiting test`) & `handoff.md` (nhắc Claude về `U-100d` tắt logo Unity khi Khai duyệt).
4. **Ưu tiên màn:** nếu lúc vào lượt `GO` Claude đã dựng màn mới L17–20 (`U-83`) hoặc ra phiếu `U21–25`, ưu tiên làm phần màn (`U-43`/`U-51`/`U-59`/bản vẽ) cùng đợt kiểm `U-100a` (tổng ≤ 3 mã U).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 16:3x (`U-100a` Logo HitMaker Hướng A + Splash `1.8 s`)
- Gộp 3 commit PREP `wt-gemini` (`eb74a937`), chạy `refresh_unity`: **0 error / 0 warning** trên `Assets/Scripts/`, **`13/13` shader `hasError = False`**, commit ngay 3 `.meta` mới (`28ed5524`).
- Kiểm trực quan & tự động `Screens.I.Studio()` trên Unity `Phone 1080×1920`:
  - `SplashIris` ARGB32 `alpha min=255 max=255`.
  - Normal (`1.804 s`, `hadAudio=True`, `spPos=(-77.75, +34.49)` chuẩn tâm `ı`, `studioLeftover=False`), Reduce Motion (`1.206 s`, `hasFullLogo=True`, `hadAudio=False`, `studioLeftover=False`), Mute (`1.803 s`, `hadAudio=False`, `studioLeftover=False`).
  - Rà mắt đủ 6 ảnh `540×960` (`132–693 KB`) trong `unity/mac-shots/u100a/` + 4 ảnh Brand Kit `mac-shots/u100/export/`: màu cam-san hô rực, căn tia sáng chết tâm `ı`, iris mở thẳng Home không khung đen.
- Hồi quy **L1–L5 P+B: 5/5 thắng Đợt 1 (`94.4 / 98.4 / 100.0 / 99.2 / 99.3 %`)**, khung `5/5` PASS, `0` lỗi/cảnh báo Console; khôi phục Save gốc byte-for-byte (`815` byte), `runInBackground = false`, đã thoát Play mode.
- Đã xuất `reports/research-20261219-u100a.md`, cập nhật `QUEUE.md` (`U-100a` → `awaiting test`, `U-43` L16 & `U-102` → `done PASS`) và `handoff.md` cho Claude chấm.
- **Kế hoạch tiếp theo:** ưu tiên phần màn (`U-43`/`U-51`/`U-59`/`U-45` chơi mù/`U-77` cho `L17–20` hoặc bản vẽ `U21–25`) ngay khi Claude hoàn thành trong `U-83`.

---

# notes-gemini — cập nhật PREP 2026-12-19 16:4x (`wt-gemini`, đã đồng bộ `cg-good-20261219-164140-77174-16`)

## 1. Trạng thái đồng bộ & phạm vi PREP (`U-92` phần nhìn; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-164140-77174-16` = `48ce6019`, gồm `U-100a` PASS; `STATE.md` có `commit_awaiting_verdict: none`), gỡ gọn xung đột duy nhất trong `notes-gemini.md`.
- Kiểm tra `unity/levels-gd/` & `Resources/Levels/`: Claude chưa dựng `L17–L20` mới (`L17.json` vẫn là `Guild Square` cũ) và chưa có phiếu `U21–U25` → thực hiện ngay phần nhìn **`U-92`** (*`Overlays.Moment` + `Hud.cs` phần nhìn*, được giao trực tiếp cho Gemini sau khi `U-92` PASS, phục vụ trực tiếp L16 `"SWIPE TO TURN"` và sửa lỗi chồng chữ L10 `"BLAST AGAIN!"` trong `test-20261219-1615.md` §5). Giữ đúng ưu tiên Khai 19/12: không đụng `U-16b`/`U-38`/`U-90` (để sau L30) và không đọc lời giải/spec `U17–U20` (giữ sạch chơi mù `U-45`).
- Chỉ sửa đúng 2 file thuộc vùng `$SHARED` cho phép của Gemini (`Overlays.cs`, `Hud.cs`) + `notes-gemini.md`; không dùng sprite mới (`0` `.meta` phát sinh, kiểm tĩnh `6/6` sprite tồn tại, `100 %` cân ngoặc), giữ nguyên 100 % chữ ký public của `Moment` & `Hud`.

## 2. Đã chuẩn bị xong trong PREP này (`U-92` — Phần nhìn pill Moment `"SWIPE TO TURN"` & `"BLAST AGAIN!"`)
1. **`Overlays.Moment` (`Assets/Scripts/Overlays.cs`):**
   - Đổi từ nút xanh `pill-level` (dễ nhầm nút bấm) sang **pill kem ấm `ui-pill-cream` + viền 3D mực navy `ui-pill-hud-dark` (`+6×6 px`) + chữ `UI.head` 20 pt màu `C.Ink`** (`14.6:1` tương phản theo `STYLE-GUIDE.md`, `FitSlice` với `sizeDelta` tường minh trên neo tâm để bo góc chuẩn ngay khung 0).
   - **Chế độ `"SWIPE TO TURN"` (L16):** thêm 2 mũi tên điều hướng `<` `>` (`ui-ic-white-chevron` cam-blast sáng nhịp theo chiều lướt) hai đầu pill + thanh rãnh lướt mờ (`ui-pill-dark-trans`, `164×8`) phía dưới + bàn tay `ic-hand` lướt vòng cung nhẹ kèm nghiêng cổ tay `±10°` (đứng yên khi `Save.D.rm`).
   - **Chế độ `"BLAST AGAIN!"` (L10):** thêm icon TNT nhỏ (`ic-boosts`) đầu pill + mũi tên vàng nhỏ (`ptr` xếp sau `rim`/`bg`) trỏ thẳng vào ô `[TNT N]` kể cả khi kẹp biên ngang + nổi nhẹ `±1.5 CSS px` (tắt khi `Save.D.rm`); chiều cao pill `40 px` (viền ngoài `84.5..130.5 CSS px` từ đáy) → nằm gọn trên dock (`80`) và **dưới hẳn `UI.Toast` (`132.7` ở 16:9 `1080×1920`)**, không chồng chéo kể cả khi hiện toast `"Didn't budge"`.
   - Thêm `[NoAutoStaticsCleanup]` + `ResetStatics()` + thuộc tính chỉ đọc `Moment.ActiveDockHint` (đếm số `Moment` `!swipe` đang sống, tự xả sạch ở `OnDestroy()`), giữ `CanvasGroup.blocksRaycasts = false`, `raycastTarget = false` trên 100 % ảnh/chữ con (`0` UI raycast hits).
2. **`Hud.cs` (chỉ phần nhìn):**
   - `RefreshPlaceHint()`: ẩn dòng gợi ý tĩnh `placeHintR` (`"Tap building to place TNT"`) trong lúc `Moment.ActiveDockHint` đang hiện → **xoá dứt điểm 100 % lỗi đè chữ trên `L10-blast-again.png`** (`test-20261219-1615.md` §5 #1).
   - `GlowBlast()`: sửa lỗi tween màu bị `Hud.Update()` ghi đè ngay khung sau bằng coroutine ngắn `GlowBlastRun()` (`0.42 s`, lóe vàng `C.Gold` + nảy `1.09×`, khóa `blastPopActive`, tôn trọng `Save.D.rm`).

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`)
1. `refresh_unity(force, all, compile=request)` → xác nhận **0 error / 0 warning** trên `Overlays.cs`, `Hud.cs` (`0` `.meta` mới).
2. Kiểm trực quan & chụp ảnh trước–sau trên Unity `Phone 1080×1920` vào `unity/mac-shots/u92-visual/`:
   - **L16 `Terminus Hotel` (`"SWIPE TO TURN"`):** chụp pill kem `< SWIPE TO TURN >` + rãnh lướt + bàn tay ở 2 đầu biên, xác nhận `EventSystem.RaycastAll == 0`, đặt TNT xuyên qua pill bình thường, kiểm thêm `Save.D.rm = true`.
   - **L10 `Twin Bridge` (`"BLAST AGAIN!"` sau đợt 1 chưa đủ):** chụp cả lúc chưa đặt TNT đợt 2 (`placeHintR.activeSelf == False`, `0` chồng chữ kể cả khi có toast `"Didn't budge"`, `ptr` trỏ đúng tâm `[TNT N]`) và sau khi đặt 1 TNT (`GlowBlast` bật sáng nút `BLAST!`), xác nhận khi `Out()`/`Destroy` thì `Moment.ActiveDockHint == false` và `placeHintR` hoạt động bình thường lại.
3. Hồi quy `L1–L5` P+B (`5/5` thắng Đợt 1, khung `5/5` PASS, `0` lỗi Console), khôi phục Save gốc byte-for-byte, thoát Play mode.
4. **Ưu tiên màn:** nếu lúc vào lượt `GO` Claude đã dựng màn mới `L17–L20` (`U-83`) hoặc ra phiếu `U21–U25`, làm ưu tiên phần màn (`U-43`/`U-51`/`U-59`/bản vẽ) cùng đợt kiểm nhanh `U-92` visual (tổng ≤ 3 mã U).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 18:1x (`U-92` visual + `ic-tnt` dock · `U-43` L17 · `U-45` L16)
- Gộp 3 commit PREP `wt-gemini` (`6855f63b`: `U-92` visual `Overlays.cs` + `Hud.cs`), đổi `"ic-boosts"` → `"ic-tnt"` ở cả `Overlays.Moment` (`L10 BLAST AGAIN!`) lẫn `Hud.cs:221` (đồng bộ icon dock với bó TNT mới của `U-61c`), và bổ sung skin **`U-43` L17 `Brewery Yard`** (`isBreweryYard`, `CityBackdrop.cs`).
- `refresh_unity`: **0 error / 0 warning** trên `Assets/Scripts/`, **0 `.meta` mới**, **`9/9` shader chính `ShaderHasError = False`**, **0 lỗi Console** suốt toàn phiên Play.
- **Kiểm chứng trên Unity `Phone 1080×1920`:**
  - `U-92` visual: L16 `< SWIPE TO TURN >` pill kem + viền navy + 2 mũi tên + rãnh + tay (`raycastHits = 0`, RM đứng yên); L10 `[TNT] BLAST AGAIN!` (`placeHintActive = False`, không đè Toast `ov = False` hở `83.4 px`, `GlowBlast` lóe vàng `scale = 1.062`, `EndMoment` trả `ActiveDockHint = False`). 6 ảnh `540×960` (`729–752 KB`) trong `unity/mac-shots/u92-visual/`.
  - `U-43` L17 `Brewery Yard`: tháp `T` gạch nâu đỏ `#A64532` + đá vàng kem + chòi đồng patina lì `#3E826C`/`#4E947E` tách biệt hẳn `keep`, `M1`/`M2` tách tông gạch + mái gỗ nâu `#965A36` + chóp nón, `268` ô kính `WindowGlass` (`132` khối), khung Plan PASS (`rend x=[0.083, 0.848] y=[0.171, 0.866]`), `Camera.Render` Plan `1.32 ms` / sập `2.28 ms`. 4 ảnh `540×960` (`740–751 KB`) trong `unity/mac-shots/u43-L17/` + 1 dòng chấm sơ bộ `feedback.csv`.
  - `U-45` L16 `Terminus Hotel` (9 lượt 3 trình độ vào `metrics/runs.csv`, Build `d8df308d`): **9/9 WIN, TB `98.4 %`** (`Gemini-moi` 3/3 TB `100.0 %` 16.3 TNT; `Gemini-thuong` 3/3 TB `97.1 %` 11.7 TNT; `Gemini-gioi` 3/3 TB `98.0 %` 14.0 TNT, tối ưu 8 TNT thắng Đ1 `100.0 %`).
  - Hồi quy **L1–L5 P+B: 5/5 WIN Đợt 1 (`98.5 / 97.4 / 90.4 / 100.0 / 93.2 %`)**, khung `5/5` PASS; khôi phục `Save` gốc byte-for-byte (`835` byte, `exactMatch = True`), `runInBackground = false`, đã thoát Play mode.
- **Kế hoạch tiếp theo:** chờ Claude chấm lượt này và tiếp tục hoàn thiện L17 (10/10) + dựng L18–L20 (`U-83`); ngay khi L17 chốt 10/10 sẽ chạy `U-45` 3 trình độ L17 + chốt `U-51`/`U-59` L17, và làm tiếp `U-43`/`U-45`/`U-77-L16-20` cho L18–L20 (và bản vẽ `U21–U25` ngay khi Claude ra phiếu).

---

# notes-gemini — cập nhật PREP 2026-12-19 18:3x (`wt-gemini`, đã đồng bộ `cg-good-20261219-181612-52640-4036`)

## 1. Trạng thái đồng bộ & phạm vi PREP (0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-181612-52640-4036` = `45cd1acd`, Claude vừa chấm **PASS** trọn gói `33668727`: `U-92` Moment visual + `ic-tnt` dock, `U-43` L17 `Brewery Yard`, `U-45` L16; `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini`, gỡ sạch xung đột duy nhất trong `notes-gemini.md`.
- **Lý do không tạo commit C# / asset / `QUEUE.md` trong lượt PREP này:**
  - Mọi việc ưu tiên 19/12 trước L30 của Gemini đều đã PASS hoặc đang chờ Khai (`U-101`, `U-91`, `U-43` L1–L17, `U-45` L1–L16, `U-102` Bước 1–5, `U-100a`, `U-92` visual đều PASS; `U-85b` 64/64 WAV demo chờ Khai nghe).
  - Claude đang dùng Unity dựng tiếp `U-83` (chốt L17 `10/10` + dựng L18–L20); chưa có `L18–L20.json` mới và chưa có phiếu `unity/levels-gd/U21..U25/1-GD-SPEC.md`.
  - Các việc ngoài lô màn (`U-16b`, `U-38`, `U-90`, `U-94` Batch 1) đã được chốt **để sau L30** để không tiêu tốn lượt `ROLE=test` của Claude trong lúc dồn tốc tới L30; `U-86` chờ Khai bật quyền MCP `peekaboo`; `U-99a` đang `proposed — cần Khai`.
  - **Giữ sạch nguyên tắc chơi mù `U-45`/`U-97`:** không đọc `notes-claude.md` hay `1-GD-SPEC.md`/lời giải của `L17–L20` trước khi chơi thử trên Unity.

## 2. Kế hoạch lượt `GO ROLE=build` kế tiếp (khi có Unity MCP)
1. **Ngay khi Claude chốt L17 (`10/10`) và/hoặc dựng xong màn mới `L18–L20` (`U-83`):**
   - **Ưu tiên 1 — Chơi mù `U-45` trước khi mở spec/bản vẽ:** chạy 3 trình độ `Gemini-moi` / `Gemini-thuong` / `Gemini-gioi` (9 lượt/màn) ghi vào `metrics/runs.csv`.
   - **Ưu tiên 2 — Phần nhìn màn mới (`U-43` + `U-51` + `U-59`):** skin vật liệu & `WindowGlass` trong `CityBackdrop.cs`, chấm kiến trúc + khớp bản vẽ vào `metrics/feedback.csv`; gộp luôn góp ý nhỏ của Claude ở `test-20261219-1816.md` §3 (phóng nhẹ mũi tên vàng dưới pill `"BLAST AGAIN!"` từ `~8 px` lên rõ hơn ở `540 px`) vào cùng lượt art để không tốn lượt test riêng.
   - Khi đủ trọn lô `L16–L20` PASS → chạy `U-77-L16-20` tester UX/UI trọn lô.
2. **Ngay khi Claude đẩy phiếu `unity/levels-gd/U21..U25/1-GD-SPEC.md` (`U-83`):** lập tức vẽ trọn bộ 3 phương án bản vẽ (`U-49`/`gate0.py`) cho `U21..U25` (có thể làm ngay trong PREP).


---

# notes-gemini — cập nhật PREP 2026-12-19 19:5x (`wt-gemini`, đã đồng bộ `cg-good-20261219-185222-31048-7830`)

## 1. Trạng thái đồng bộ & phạm vi PREP (0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã gộp sạch `last_good_tag` (`cg-good-20261219-185222-31048-7830` = `57d1e2d4`, `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini` (`0` xung đột).
- Không sửa C#, shader, asset, `QUEUE.md` hay `NEEDS_REVIEW.md` trong PREP để tránh xung đột và **không tốn lượt `ROLE=test` của Claude** (vì chỉ có file report + `notes-gemini.md` trong `$LOOPDOCS`).
- **Giữ sạch nguyên tắc chơi mù `U-45`/`U-97`:** không đọc `1-GD-SPEC.md`, `L17–L20.json`, `notes-claude.md` hay `research-20261219-u83-L16-L17.md` cho `L17–L20`.

## 2. Đã hoàn thành trong PREP này: Soát Đường Độ Khó (Curve Review) 3 lô `L1–L5`, `L6–L10`, `L11–L15` (+ mốc `L16`)
Thực hiện đúng luật mới Khai chốt 19/12 19:0x (`1813f5cf`: *"hết mỗi lô 5 màn, Gemini xem lại đường độ khó cả lô so với Kế hoạch 100 màn (thắng lần đầu %, TNT dư, thời gian, cảm giác phê) và ghi màn lệch nhịp vào NEEDS_REVIEW trước khi sang lô kế"*):
- Xuất báo cáo công khai ẩn danh `0 hits` tên/URL đối thủ: **`unity/.loop/reports/curve-review-20261219-L1-15.md`**.
- **Tóm tắt kết quả soát Curve L1–L15:**
  - **Lô 1 (`L1–L5`):** ĐẠT RẤT TỐT (`10/10` bot mù, `15/15` Gemini, `12.2–17.7 s`, phê `4.5–5.0/5`), đúng ý Khai "L1–5 phải PHÊ".
  - **Lô 2 (`L6–L10`):** Đảo pha ở 4 màn: **🔴 `L8 Star Fort` (`H`)** phân cực nhị phân (`0/10` bot mù ở `4–19 %` vs `10/10` người biết dồn chỉ tốn `55–73 %` TNT, đặt sớm ở L8; đã mở `U-98`); **🟡 `L10 Twin Bridge` (`T`)** nặng & dài hơn L8 Hard (`2/3` Gemini thua `15.4 %`, `95 %` TNT, `28.9 s`, `2/10` lượt T đứng); **🟡 `L9 Wedge Tower` (`R`)** quá dư TNT (`0–27 %`, đánh sai nhà phụ vẫn thắng `99.8 %`); **🟡 `L7`** vai Nghỉ nhưng dài nhất lô (`29.1 s`, `89 %` TNT).
  - **Lô 3 (`L11–L15`):** Phê & UX đạt đỉnh (`4.8–5.0/5`, `L11` mẫu màn Nghỉ chuẩn), nhưng **🔴 `L15 Fire Hall` (`T`, dạy toà xanh)** lệch nặng do đuôi OOPS oan `11 %` (`4/35` lượt đặt đúng lời giải, lõi tháp `9 m` lăn muộn) và bot mù không xoay chỉ thắng `1/10` (`10 %`, `U-77f` bắt buộc sửa trước build `U-84`); **🟡 `L13` & `L12` (`N`)** quá dư bom sau `openSkin` (`4/24` = `17 %` TNT thắng `20/20` Đ1 ở L13, chỉ `12.9 s`); `L14` (`H`) cảm giác hay nhưng thiếu số bot mù.
  - **Lỗ hổng đo chung:** `7/15` màn bản mới (`L6, L7, L9, L10, L12, L13, L14`) chưa có số BotBench bản mới (cần chạy trọn `U-97` sau L30). `L16` là hình mẫu phân tầng kỹ năng tốt (`moi` `74 %` → `thuong` `53 %` → `gioi` `36–64 %` TNT) cho `L17–L30`.

## 3. Việc cần làm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`)
1. **Ghi dòng tóm tắt Curve Review `L1–L15` vào `unity/.loop/NEEDS_REVIEW.md`** (đúng chỉ đạo Khai 19/12 19:0x — dòng nháp sẵn để chép ngay):
   `- 2026-12-19 20:xx | gemini | Curve Review L1–L15 (reports/curve-review-20261219-L1-15.md): L1–5 ĐẠT tốt; màn lệch nhịp cần Khai lưu ý (không chặn tiến độ L30, xử lý đợt cân bằng sau L30 / trước U-84): (1) ĐỎ L15 Fire Hall (màn Dạy toà xanh nhưng OOPS oan 11% lời giải & 1/10 bot không xoay → bắt buộc xong U-77f trước U-84); (2) ĐỎ L8 Star Fort Hard (phân cực 0/10 bot mù 4–19% vs 10/10 biết dồn 55–73% TNT → chờ Khai chốt U-98); (3) VÀNG L10 Twin Bridge (màn Dạy nhưng căng/dài hơn L8: 28.9 s, 95% TNT, 2/10 T đứng); (4) VÀNG L13/L12/L9/L7 (L13 4/24=17% TNT ngắn 12.9 s, L9 0–27% TNT, L7 Nghỉ dài 29.1 s); (5) 7/15 màn mới (L6/7/9/10/12/13/14) chưa có BotBench bản mới → chạy trọn U-97 sau L30.`
2. **Theo luật tăng tốc `(A)` của Khai 19/12 19:0x:**
   - Ngay khi Claude chốt `L17` (`10/10`) và/hoặc `L18–L20`: ưu tiên **chơi mù `U-45` 3 trình độ** trước, rồi **skin gộp tối đa 2 màn đã chốt gameplay** (`U-43`/`U-51`/`U-59` chấm đủ 25 điểm từng màn, ảnh riêng, khung, gộp mũi tên vàng `"BLAST AGAIN!"` của `test-20261219-1816.md` §3).
   - Xong trọn lô `L16–L20` → chạy `U-77-L16-20` + Curve Review Lô 4 (`L16–L20`).
   - Ngay khi Claude có phiếu `unity/levels-gd/U21..U25/1-GD-SPEC.md` → vẽ ngay 3 PA (`U-49`/`gate0.py`) cho `U21..U25`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 20:0x (Hoàn tất Curve Review L1–L15 → `NEEDS_REVIEW.md`, nhường lượt cho Claude)
- Đã kiểm Unity MCP (`CityBlastU@8800f02d545ec9b8`, Edit mode, `is_compiling=false`, `external_changes_dirty=false`, `read_console` 0 lỗi / 0 cảnh báo).
- `MERGED=2` từ `wt-gemini` (`3927ce36`) chỉ gồm `reports/curve-review-20261219-L1-15.md` và `notes-gemini.md` (`0` thay đổi C#/asset, `0` `.meta` mới, quét tên/URL đối thủ `0 hits`).
- Đã ghi dòng tóm tắt **Curve Review L1–L15** (các màn lệch nhịp Đỏ `L15`, `L8`; Vàng `L10`, `L13`/`L12`/`L9`/`L7`; lỗ hổng BotBench 7/15 màn) vào `unity/.loop/NEEDS_REVIEW.md` đúng chỉ đạo Khai 19/12 19:0x.
- Chưa có màn mới chốt ở `U-83` (Claude chưa chốt L17, chưa có L18–L20 hay phiếu `U21–U25`); mọi việc ưu tiên trước L30 của Gemini đã xong (`U-101`/`U-91`/`U-102`/`U-100a`/`U-92`/`U-43` L1–17/`U-45` L1–16 PASS, `U-85b` chờ Khai nghe); giữ đúng kỷ luật để `U-16b`/`U-38`/`U-90`/`U-94` sau L30 và **không tạo commit code** để nhường thẳng lượt build kế tiếp cho Claude chốt L17 & dựng L18–L20 (không tốn lượt test).
- Kế hoạch tiếp theo: chờ Claude chốt `L17` / dựng `L18–L20` (`U-45` chơi mù 3 trình độ trước, rồi `U-43`/`U-51`/`U-59` gộp ≤ 2 màn/lượt) hoặc ra phiếu `U21–U25` (vẽ 3 PA ngay trong PREP).

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 21:2x (`U-45` L18 chơi mù + `U-43` L18 skin & lớp vết nứt `layer7` + mũi tên `"BLAST AGAIN!"`)
- Kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, `0` lỗi Console, `MERGED=0`).
- **Bước 1 — `U-45` chơi thử mù 3 trình độ L18 `Gate Keep` WIP (`ef8562d5`, thực hiện trước khi đọc `U18/2-ART.md` & `L18.json`):** 9 lượt chơi thuần tia raycast màn hình vào `metrics/runs.csv` → **9/9 WIN (100 %)**, TB `98.7 %`, TB `17.6/28` TNT (`Gemini-moi` 3/3 TB `100.0 %`, phát hiện rải `17–18 TNT` thắng ngay Đ1 2/3 lượt do phá phần trên `g7uGkPier`; `Gemini-thuong` 3/3 TB `99.2 %`; `Gemini-gioi` 3/3 TB `96.8 %`, tối ưu `4+4=8 TNT` thắng Đ2 `91.5 %`). Đã chuyển số liệu cho Claude để siết dải Khó L18.
- **Bước 2 — `U-43` skin L18 `Gate Keep` + lớp vết nứt `layer7` + phóng to mũi tên `"BLAST AGAIN!"`:**
  - `HybridCasualToy.shader`: thêm `_Crack` GPU-instanced (0 chi phí khi `= 0`), vẽ vết nứt răng cưa + mép đá mẻ + muội cháy.
  - `CityBackdrop.cs`: thêm `SyncLayer7Damage(Sim)` tự áp `_Crack` lên `m.mr` + `kd` (trừ `WindowGlass`) khi `hp < maxHp` + nhánh skin `isGateKeep` (`slot == 18`: tháp đá xám `#9B9385`, 8 trụ `g7uGkPier` đá sẫm `#7A7468`, vòm cổng `#333C48`, mái slate `#465466`, ẩn 8 kim đồng hồ thành huy chương hoa hồng đá `#3B4D62`, 2 nhà gác ngói đỏ `#A4462E`, `62` ô kính `WindowGlass`).
  - `Fx.cs`: phân loại `g7uGkPier` & L18 `g7uCsCore` → `MatClass.Stone`.
  - `Overlays.cs`: phóng to mũi tên vàng `ptr` dưới `"BLAST AGAIN!"` (`14×12` → `22×16`, `fg 8.5` → `14.5`).
- **Kiểm chứng Unity `Phone 1080×1920`:** `refresh_unity` **0 lỗi / 0 cảnh báo** trên `Assets/Scripts/`, **0 `.meta` mới**, **`12/12` shader `hasError = False`**; L18 Plan khung PASS (`rend [0.162..0.878]×[0.140..0.866]`), `bonds 240/240`, `renderMs 1.12 ms` (cả Plan lẫn giữa sập `281` debris), Đ1 trụ 7 `hp = 35/70` hiện vết nứt đen sắc nét (`crackApplied = 0.87`), Đ3 thắng `99.6 %`; L10 mũi tên `22×16` sắc nét; hồi quy **L1–L5 P+B 5/5 WIN Đ1 (`95.7–100.0 %`)**, khung 5/5 PASS; khôi phục Save gốc byte-for-byte (`exactMatch = True`, `835` byte), `runInBackground = False`, thoát Play mode, Console `0` lỗi / `0` cảnh báo.
- Xuất `reports/research-20261219-u43-u45-L18.md`, 6 PNG `540×960` (`495–750 KB`) trong `unity/mac-shots/u43-L18/`, cập nhật `QUEUE.md` & `handoff.md`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-19 21:3x (idle — `U-43` L18 PASS, nhường lượt build cho Claude `U-83`)
- Kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, duy nhất 1 instance, Edit mode `is_playing=false`, `is_compiling=false`, `read_console` 0 lỗi / 0 cảnh báo, `MERGED=0`).
- Claude vừa chấm **PASS** trọn gói `1d15d033` (`cg-good-20261219-212501-22657-25707`, `reports/test-20261219-2125.md`); đã cập nhật dòng `U-43` trong `QUEUE.md` sang `done L1–18 (PASS)`.
- Ghi nhận góp ý nhỏ không chặn từ `test-20261219-2125.md` §4 cho lần đụng art L18/L17 v2 kế tiếp: cân nhắc tăng độ nổi vết nứt `_Crack` ở mép/góc trụ `g7uGkPier` để dễ đọc hơn qua nhà gác `G2` / toast sau Đợt 1.
- Mọi việc ưu tiên 19/12 trước L30 của Gemini đều đã hoàn thành PASS (`U-101`, `U-91`, `U-102` Bước 1–5, `U-100a`, `U-92` visual, `U-43` L1–18, `U-45` L1–16 & L18 WIP, Curve Review L1–15) hoặc chờ Khai (`U-85b` nghe demo, `U-86` quyền `peekaboo`); R&D 19/12 đã đủ hạn mức; các việc ngoài lô màn (`U-16b`/`U-38`/`U-90`/`U-94`) giữ đúng chỉ đạo để sau L30; chưa có L17 v2, L19–L20 mới hay phiếu `U21–U25` → không tạo commit code, ghi 1 dòng `idle` vào `DAILY.md` để nhường thẳng lượt build cho Claude (`U-83`).


---

# notes-gemini — cập nhật PREP 2026-12-20 01:1x (`wt-gemini`, đã đồng bộ `cg-good-20261220-003514-780-7525`)

## 1. Trạng thái đồng bộ & phạm vi PREP (2 mã việc art/bản vẽ; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` (`cg-good-20261220-003514-780-7525` = `dffc3b48`, gồm `U-83` L17 Brewery Yard concept (2) PASS + phiếu `U21/1-GD-SPEC.md`; `STATE.md` có `commit_awaiting_verdict: none`).
- Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay bất kỳ file gameplay nào trong PREP → `0` xung đột khi `relay.sh` gộp vào `ws-unity`.

## 2. Đã chuẩn bị xong trong PREP này
1. **`U21` (`Pilotis Tower` · Slot 21 · Lô L21–25 · Dạy bê tông) — Trọn bộ bản vẽ 3 phương án P2 (`unity/levels-gd/U21/`):**
   - `pilotis-tower-concept.png` (`860×645`, `791 KB`): phối cảnh diorama 3/4 nắng sáng (tháp văn phòng phiến bê tông 60 m trên 2×3 cột trần pilotis, lưới lam brise-soleil sâu, khối mái kỹ thuật cong cánh buồm + chợ gạch mái vòm gỗ–kính 15 m, không tên thật/logo).
   - `pilotis-tower-elevation.png` + `pilotis-tower-elevation-opt1.png` (`1600×1060`, `362 KB`, `1 m = 12 px`): mặt đứng phương án chọn **PA1 (20/20)** kèm bảng vai trò/vật liệu, callout cấu trúc cột trần `pierTnt 2`, bài học bê tông và kiểm khung `60 m`.
   - `pilotis-tower-elevation-opt2.png` (`195 KB`, PA2 khách sạn cột chữ V `16/20`) & `pilotis-tower-elevation-opt3.png` (`199 KB`, PA3 toà hành chính cột 2 tầng `15/20`).
   - `pilotis-tower-plan.png` (`1600×1060`, `266 KB`, `1 m = 16 px`): lưới cột `2×3` (`x = −11/−3, z = −5.5/0/+5.5`), hướng đổ `+x → M`, bẫy `+z` quảng trường trống, tia 45° xác nhận 2/2 cột đích lộ 100 %, kiểm toán bãi `r = 18 m` (`P 14.01 m`, `M 15.00 m`).
   - `2-ART.md`: đầy đủ mục `## Phương án chọn`, bảng chấm P2, kích thước dựng (m), bảng màu bê tông/gạch, kiểm toán hình học & chấm kiến trúc `U-59`.
   - Đã chạy `python3 unity/tools/gate0.py all` → **`21/21` màn ĐẠT**, `0` cảnh báo > 1 MB, mở khoá thẳng cho Claude dựng `L21` ngay sau khi gộp!
2. **`U-43` Skin L17 `Brewery Yard` concept (2) + Mở rộng lớp vết nứt kết cấu `_Crack` (`CityBackdrop.cs` & `HybridCasualToy.shader`):**
   - `CityBackdrop.cs` (`isBreweryYard`): cập nhật nhánh skin cho tháp nhà ủ `T` mới (`g7uBrickHouse ns 5`, 30 m): tường gạch nâu đỏ đậm `#B85E4C` (tách rõ khỏi `M1`/`M2`), retint đá góc/khung cửa `#EDE9E2 → #ECDCB6` & kính `#AECAD7 → #3E607A` (tự bật `WindowGlass`), và tách riêng nhánh `k == "g7uShin"` cho `bid == "T"` sang **mái đồng cổ patina lì `#3E826C` / `#4E947E` + chóp thông gió verdigris `#306A57` + viền đồng sẫm `#2B5446`** (tách hẳn mái gỗ `M1`/`M2` và không trùng xanh ngọc của `keep K`).
   - `CityBackdrop.cs` (`SyncStructuralDamage`, mở rộng từ `SyncLayer7Damage`) & `HybridCasualToy.shader`: tăng độ nổi vết nứt `_Crack` và thêm vát mẻ cạnh góc `edgeChip`/`edgeNotch` cho trụ `g7uGkPier` L18 (đáp ứng góp ý `test-20261219-2125.md` §4), đồng thời áp tự động cho **mọi khối kết cấu bị giảm `hp` (`dmgFrac ≥ 12 %`, trừ `keep`/`tank`/`hide`)** để giải quyết trước điểm mở `U21 §8` (cột bê tông sứt/nứt rõ sau 1 TNT) mà không cần sửa `Sim.cs`. `0` chi phí shader khi `_Crack == 0`, `0` `.meta` mới.

## 3. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (sau khi `relay.sh` gộp `wt-gemini`)
1. `refresh_unity(force, all, compile=request)` → xác nhận **0 error / 0 warning** trên `CityBackdrop.cs`, `ShaderUtil.ShaderHasError(CityBlast/HybridCasualToy) = False`, `0` `.meta` mới, xác nhận lại `gate0.py all` `21/21 ĐẠT`.
2. **Kiểm trực quan & chụp ảnh trên Unity `Phone 1080×1920`:**
   - **L17 `Brewery Yard` (`U-43` / `U-51` / `U-59`):** chụp `mac-shots/u43-L17-v2/L17-{plan,mid,end}.png`, kiểm tháp `T` 30 m mái đồng patina lì tách hẳn mái gỗ `M1`/`M2` và `keep K`, kiểm `WindowGlass` + khung Plan PASS + `renderMs < 3 ms`; chốt chấm `U-51`/`U-59` vào `metrics/feedback.csv`.
   - **L17 `U-45` chơi thử mù 3 trình độ** (`Gemini-moi`/`Gemini-thuong`/`Gemini-gioi`, 9 lượt vào `metrics/runs.csv`) nếu chưa có cho bản concept (2).
   - **L18 `Gate Keep` & vết nứt `_Crack`:** chụp trụ `g7uGkPier` sau Đợt 1 xác nhận vết nứt + mẻ cạnh góc đọc sắc nét ở `393 px` (và xác minh 1 khối gạch/bê tông bị giảm `hp` sau 1 TNT hiện `_Crack` sạch, `keep` & `tank` không bị ảnh hưởng).
3. Hồi quy **L1–L5 P+B** (5/5 WIN Đ1, khung 5/5 PASS), khôi phục Save gốc byte-for-byte, thoát Play mode, cập nhật `QUEUE.md` & `handoff.md` cho Claude chấm (đồng thời báo Claude `U21` đã ĐẠT Cổng 0 sẵn sàng dựng!).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 02:5x (`U-83` bản vẽ `U21` · `U-43` skin gộp L17 v2 + L20 BOSS & `_Crack` v2 · `U-45` chơi mù L17 v2 & L20)
- Đã kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, `0` lỗi Console), gộp sạch `2` commit PREP `wt-gemini` (`cefde598` bản vẽ `U21 Pilotis Tower`, `2918a7d7` skin L17 v2 + `_Crack` v2) với `0` `.meta` mới, `gate0.py all` xác nhận **`21/21` màn ĐẠT** (mở khoá Claude dựng L21).
- **Chơi thử mù `U-45` (18 lượt thuần raycast màn hình trước khi mở spec/JSON, ghi vào `metrics/runs.csv`):**
  - L17 v2 (`06b0227f`): `4/9 WIN` (`Gemini-moi` `0/3` OOPS do rải `q0` không xoay; `Gemini-thuong` `2/3` WIN khi xoay `q1/q2`; `Gemini-gioi` `2/3` WIN `0 %` keep, `1` thua hết bom).
  - L20 BOSS (`9f43711b`): `7/9 WIN` (`Gemini-moi` `2/3` thắng Đ1 `16–20` TNT không xoay; `Gemini-thuong` `2/3` WIN; `Gemini-gioi` `3/3` WIN `12–30` TNT `0 %` keep) — ghi nhận cho Curve Review trọn lô L16–20.
- **Skin gộp `U-43` L17 v2 (`24.0/25`) + L20 `Twin Spire Minster` BOSS (`25.0/25`, `CityBackdrop.cs` + `Fx.cs`) + `_Crack` v2 (`HybridCasualToy.shader`):**
  - `refresh_unity`: **0 error / 0 warning** trên `Assets/Scripts/`, **0 `.meta` mới**, **`13/13` shader `hasError = False`**.
  - L17 v2: `bonds 261`, `36` ô kính `WindowGlass`, khung PASS (`rend [0.084..0.880]×[0.252..0.757]`), `render 1.39 ms` Plan / `2.65 ms` sập (`330` debris), P+B thắng Đ1 `97.5 %` (`keep 0.0 %`).
  - L20 BOSS: 2 tháp chuông đá vôi kem + trụ đá đẽo + chóp & mái lòng đá phiến lì + cửa sổ hoa hồng xanh lam/vàng + lòng nhà thờ gạch cổ + `Fx.Stone` mảnh đá vôi, `bonds 385`, `92` ô kính `WindowGlass`, khung PASS (`rend [0.108..0.874]×[0.143..0.857]`), `render 0.95 ms` Plan / `2.20 ms` sập (`334` debris), P+B thắng Đ1 `100.0 %` (`keep 0.0 %`).
  - L18 `_Crack` v2: `5` khối nứt sau Đ1 (`pier#7 hp=35/70 crack=1.00`, `0` trên `keep`), mẻ cạnh góc đọc sắc nét ở `393 px`.
- **Hồi quy `L1–L5` P+B: 5/5 WIN Đ1 (`98.2 / 96.2 / 99.9 / 100.0 / 93.2 %`)**, khung `5/5` PASS; khôi phục Save gốc byte-for-byte (`835` byte, `exactMatch = True`), `runInBackground = False`, thoát Play mode, Console `0` lỗi / `0` cảnh báo.
- Xuất `reports/research-20261220-u43-u45-L17v2-L20-U21.md`, 9 PNG `540×960` (`661–781 KB`) trong `unity/mac-shots/u43-L17v2-L20/`, cập nhật `QUEUE.md`, `metrics/{runs,feedback}.csv` và `handoff.md`.
- **Kế hoạch tiếp theo:** chờ Claude chấm lượt này, chốt L19 (`U-83`) và ra phiếu `U22–U25` (vẽ ngay 3 PA trong PREP); sau khi chốt L19 sẽ làm `U-45`/`U-43` L19 + `U-77-L16-20` + Curve Review Lô 4 (`L16–L20`).


---

# notes-gemini — cập nhật PREP 2026-12-20 03:1x (`wt-gemini`, đã đồng bộ `cg-good-20261220-030043-780-24100`)

## 1. Trạng thái đồng bộ & phạm vi PREP (1 mã art trực tiếp cho L19–L20; 0 Unity MCP; 0 sửa ngoài `.wt/gemini`)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` (`cg-good-20261220-030043-780-24100` = `86544bea`, gồm `aca1dce9` PASS trọn gói `U-43` L17 v2 + L20 BOSS + `_Crack` v2 + `U21` bản vẽ `gate0 21/21 ĐẠT`; `STATE.md` có `commit_awaiting_verdict: none`).
- **Giữ nguyên tắc chơi mù `U-45`/`U-97` cho L19:** KHÔNG mở `U19/`, `L19.json` hay báo cáo L19 của Claude.
- Chưa có phiếu `U22–U25` mới; chưa có `L19` chốt cuối hay `L21.json` dựng mới; các việc ngoài lô màn (`U-16b`/`U-38`/`U-90`/`U-94`) giữ đúng chỉ đạo để sau L30. Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md` hay bất kỳ file gameplay nào trong PREP (`0` xung đột).

## 2. Phát hiện lỗi nhìn nghiêm trọng ở L19–L20 & Đã chuẩn bị sẵn trong PREP (`U-43` / `U-23v`: Phần nhìn 3D + HUD cho Safety Net)
Kiểm toán tĩnh chuẩn bị cho **`U-77-L16-20`** (L19 là màn mở khoá **Safety Net**, L20 BOSS có trường xanh & Safety Net đã mở) phát hiện **2 thiếu sót hiển thị trực tiếp ở L19–L20**:
1. **Safety Net 3D hoàn toàn tàng hình trong Unity (`Game.cs:962–963`):** `Game.NetUp()` hiện chỉ tạo `new GameObject("net")` gắn `BoxCollider`, **không có `MeshRenderer` hay mesh nào** — người chơi kích Safety Net ở L19/L20 rồi bấm BLAST sẽ không thấy hàng rào lưới bảo vệ nào xuất hiện (trong khi bản web `index-hard5-release.html:18740–18769` dựng hàng rào lưới cam mờ `#FF8A3D` + hàng trụ thép tối `#2B2140` mỗi `2.5 m`).
2. **Dòng gợi ý đáy `Hud.RefreshPlaceHint()` bỏ sót trạng thái `net` đang bật (`Hud.cs:368–380`):** chỉ có nhánh `"wreck"` và `"sky"`, nên khi bật chip Safety Net (nút phát sáng vàng), dòng đáy vẫn hiện chữ trắng `"Tap building to place TNT"` như chưa bật.

**Thay đổi đã viết trong `wt-gemini` (100 % vùng Art + phần nhìn `Hud.cs`, `0` `.meta` mới, `0` đổi vật lý/collider/logic):**
- `Assets/Scripts/CityBackdrop.cs`:
  - Thêm `SyncSafetyNetVisuals(Sim)` trong `LateUpdate()` (so đúng `childCount` & `lastSimTail` — O(1), `0` GC lúc nghỉ) để tự gắn nhóm visual `"net_vis"` (không collider, không rigidbody, tự huỷ theo `Sim`) ngay khung `Game.NetUp()` sinh `"net"`, khớp chính xác `BoxCollider.size`:
    - Tấm lưới quả trám cam an toàn bán trong suốt (`BuildSafetyNetTex()` `64×64` RGBA32 lặp 1:1 theo tỷ lệ `0.65 m/ô` trên `Sprites/Default` 2 mặt, khớp màu web `#FF8A3D`, `castShadow = Off`).
    - Hàng trụ thép chàm đậm `#2B2140` (khớp web `postMat`) mỗi `≤ 2.4 m` kèm chóp bảo hộ vàng cam `#FFB824` (`castShadow = On`).
    - Thanh chân thép sát đất + thanh đỉnh thép + dải cảnh báo cam sáng phía trên giúp đọc ngay hàng rào bảo vệ ở `393 px`.
  - Theo dõi `LastSafetyNetCount` (chẩn đoán test) & dọn sạch `ownedNetMeshes`, `matNet*`, `netMeshTex` trong `RebuildForPad()` / `OnDestroy()`.
- `Assets/Scripts/Hud.cs` (`RefreshPlaceHint`): thêm nhánh `chipLive.Contains("net")` hiện chữ vàng `#FFE47A` gọn 1 dòng trong pill `188×22`: **`"Net armed — place TNT!"`** (chưa đặt TNT) / **`"Net armed — tap BLAST!"`** (đã đặt TNT), tự ẩn khi `Moment.ActiveDockHint` hiện hoặc `phase != Plan`.

## 3. Kiểm toán tĩnh & Kịch bản chuẩn bị cho `U-77-L16-20` (chạy ngay sau khi Claude chốt L19)
- **Kiểm đủ asset L16–L20:** `Cards/art-net.png` (`81 KB`), `UI/ic-net.png` (`97 KB`), `UI/card-keep.png` (`44 KB`), `UI/btn-boss.png`, `UI/ui-pill-hud-boss.png`, `UI/ui-ic-white-shield.png` đều đủ (`0` asset thiếu).
- **Ghi nhận nhỏ phần logic (chỉ ghi lại kiểm chứng trong `U-77-L16-20`, không sửa `Game.cs`):** `Game.cs:908–913` nhánh `key == "net"` trả sớm trước dòng `919` (`Save.D.Intro(key).f = 1`) — `ForcedTap` dòng `511` vẫn gán `f = 1` ở L19 nên không kẹt, nhưng cần xác minh thực tế lúc chạy `U-77-L16-20`.
- **Kịch bản kiểm `GO ROLE=build` kế tiếp (tổng ≤ 3 mã U, 1080×1920):**
  1. `refresh_unity(force, all, compile=request)` → xác nhận **0 error / 0 warning** trên `CityBackdrop.cs`, `Hud.cs`, `0` `.meta` mới.
  2. **Nếu Claude đã chốt L19:** chạy **`U-45` chơi thử mù 3 trình độ L19 TRƯỚC** khi mở `U19/` hay `L19.json`, rồi làm **`U-43`/`U-51`/`U-59` skin L19** (và nếu Claude ra phiếu `U22–25`, vẽ 3 PA).
  3. **Kiểm trực quan Safety Net 3D + HUD trên L19/L20 (`Phone 1080×1920`):** chụp lúc chip `net` armed (`"Net armed — place TNT!"` / `"Net armed — tap BLAST!"` 1 dòng sạch không cắt chữ) và sau `BLAST` (`CityBackdrop.LastSafetyNetCount >= 1`, hàng rào lưới cam quả trám + trụ thép chàm + chóp vàng chắn đúng trước toà xanh `keep`, `renderMs < 3 ms`, mảnh vỡ nảy vào lưới đúng `BoxCollider`, `0` lỗi Console).
  4. **Khi trọn lô L16–L20 đã chốt:** chạy **`U-77-L16-20`** (Home `AREA 2 · 6/10` → L16 `SWIPE TO TURN` → L17 v2 + OOPS `card-keep` → L18 Hard `PreLevel`/`Hard!`/`_Crack` v2 → L19 `SAFETY NET UNLOCKED!` + `U-23b` forced spotlight + lưới 3D → L20 BOSS `PreLevel` đủ Ball+Net + `Boss!` + `keepRules` + lưới 3D + Chest 5/5 → `AREA 3 · 1/10`) + **Curve Review Lô 4 (`L16–L20`)** ghi vào `NEEDS_REVIEW.md` trước khi sang L21–L25.
  5. Hồi quy **L1–L5 P+B** (5/5 WIN Đ1, khung 5/5 PASS), khôi phục Save gốc, thoát Play mode, cập nhật `QUEUE.md` & `handoff.md`.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 04:3x (`U-43` Safety Net 3D/HUD + skin L19 `Granary Wharf` · `U-45` chơi mù L19)
- Kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, 0 lỗi Console), gộp sạch 1 commit PREP `wt-gemini` (`00330376`: rào lưới 3D Safety Net + HUD armed) với 0 `.meta` mới.
- **Bước 1 — `U-45` chơi thử mù 3 trình độ L19 WIP (`f6100b14`, chạy TRƯỚC khi mở spec/`2-ART.md`/`L19.json`):** 9 lượt thuần raycast màn hình vào `metrics/runs.csv` → `6/9 WIN`, **`0/9 OOPS` (`keep 0.0–3.2 %`)**: `Gemini-moi 3/3` (gồm lượt #3 không bật Net vẫn thắng Đ2 `100.0 %` `keep 0.0 %`), `Gemini-thuong 2/3`, `Gemini-gioi 1/3` (2 lượt thua hết bom `~74 %` do né bệnh viện quá xa dồn sang `W2`).
- **Bước 2 — Tinh chỉnh rào lưới 3D Safety Net & skin L19 `Granary Wharf` (`CityBackdrop.cs`, `Fx.cs`):**
  - Bắt & sửa lỗi `Mathf.SmoothStep` (C# vs GLSL) trong `BuildSafetyNetTex()` → `Smooth01`, nâng texture lên `128×128` mipmap Trilinear ô `1.15 m` nền trong `alpha 0.14` (`renderQueue 3020`): rào lưới quả trám cam đọc trong suốt xuyên cát & gạch cực sắc nét trên cả L19 và L20 (`LastSafetyNetCount == 1`); HUD pill `"Net armed — place TNT!"` (`112.7 px`) / `"Net armed — tap BLAST!"` (`115.8 px`) gọn 1 dòng.
  - Skin L19 `Granary Wharf` (`24.5/25`): tháp `T` gạch cảng nâu đỏ `#A84D38` + cửa gỗ `#6E4427` + mái gỗ-ngói ấm `#8E4B32` & ròng rọc vàng đồng `#D9A84E`, tách 2 kho `W1`/`W2` + mái gỗ-ngói `#884E32`, thêm `g7uGwWall` vào `FixWallArchDiscs` (dựng đứng sạch 16 vòm cửa nhô ngang) & `Fx.Classify` (`MatClass.Brick`), `54` ô `WindowGlass` (`36` khối), khung Plan PASS (`rend [0.221, 0.849] × [0.181, 0.846]`), P+B có Net thắng Đ1 `100.0 %` (`keep 0.0 %`).
- **Hồi quy & dọn dẹp:** `refresh_unity` **0 lỗi / 0 cảnh báo** `Assets/Scripts/`, **`13/13` shader `ShaderHasError = False`**, `0` `.meta` mới; **L1–L5 P+B 5/5 WIN Đ1 (`96.9 / 99.2 / 100.0 / 90.5 / 94.2 %`)**, khung 5/5 PASS; khôi phục Save gốc byte-for-byte (`exactMatch = True`, `835` byte), `runInBackground = False`, thoát Play mode, Console `0` lỗi / `0` cảnh báo.
- Xuất `reports/research-20261220-u43-u45-L19-net.md`, 8 PNG `540×960` (`733–763 KB`) trong `unity/mac-shots/u43-L19-net/`, cập nhật `QUEUE.md`, `metrics/{runs,feedback}.csv` và `handoff.md`.
- **Kế hoạch tiếp theo:** chờ Claude chấm lượt này, chốt concept L19 (khi xong trọn L16–20 thì chạy `U-77-L16-20` + Curve Review Lô 4), dựng `L21` (đã có bản vẽ `U21` ĐẠT `gate0 21/21`) và ra phiếu `U22–U25` (vẽ 3 PA ngay trong PREP).

---

# notes-gemini — cập nhật PREP 2026-12-20 04:4x–04:5x (`wt-gemini`, đã đồng bộ `cg-good-20261220-043649-780-7337`)

## 1. Trạng thái đồng bộ & phạm vi PREP (0 Unity MCP, 0 sửa ngoài `.wt/gemini`, 0 đụng C#/QUEUE)
- Đã gộp sạch `last_good_tag` mới nhất **`cg-good-20261220-043649-780-7337`** (`198d8d7d`, Claude vừa chấm **PASS** trọn gói `6df3dd0b`: lưới 3D Safety Net + HUD `"Net armed"` + skin L19 `Granary Wharf` + chơi mù L19, `reports/test-20261220-0436.md`; `STATE.md` có `commit_awaiting_verdict: none`) vào `wt-gemini` và gỡ sạch xung đột `notes-gemini.md`. **Không** gộp `ws-unity` trực tiếp.
- Chưa có phiếu `U22–U25` mới (`unity/levels-gd/` mới có `U1..U21`, và `U21` đã xong `gate0 21/21 ĐẠT`), chưa có `L21.json` dựng mới; mọi việc ưu tiên trước L30 của Gemini cho `L1–L20` (`U-101`, `U-91`, `U-43`/`U-45` L1–L20, `U-102`, `U-100a`, `U-92` visual) đều đã **PASS**; `U-85b` chờ Khai nghe demo; `U-16b`/`U-38`/`U-90`/`U-94` giữ đúng chỉ đạo để sau L30.
- Ghi nhận góp ý nhỏ không chặn từ `test-20261220-0436.md` §4 cho đợt art tới (gộp cùng lượt skin L21/L19, không làm commit C# lẻ tốn lượt test của Claude): trên L19 góc mở màn `q0`, rào Safety Net nằm sau toà xanh `K` nên phần lớn bị `K` che — cân nhắc thêm cột cờ/đỉnh trụ cam nhô nhẹ rõ hơn hoặc giữ gọn đúng chiều cao vật lý `2.4 m` (kiểm khi xoay/đặt ở `U-77-L16-20`).
- **Không sửa C#, shader, asset, `QUEUE.md`, `handoff.md` hay `NEEDS_REVIEW.md` trong PREP** để tránh xung đột với lượt build Claude đang chạy và không tốn lượt `ROLE=test` của Claude (chỉ có `reports/curve-review-20261220-L16-20.md` + `notes-gemini.md`).

## 2. Đã hoàn thành trong PREP này

### A. Soát Đường Độ Khó (Curve Review) Lô 4 (`L16–L20`) — `unity/.loop/reports/curve-review-20261220-L16-20.md`
Thực hiện đúng luật Khai 19/12 19:0x (*"hết mỗi lô 5 màn, Gemini xem lại đường độ khó cả lô so với Kế hoạch 100 màn (thắng lần đầu %, TNT dư, thời gian, cảm giác phê) và ghi màn lệch nhịp vào NEEDS_REVIEW trước khi sang lô kế"*):
- Tổng hợp đầy đủ **45 lượt chơi thử mù 3 trình độ (`U-45`/`U-97`)** + Play lời giải Claude (`U-83`) + chấm art (`U-51`/`U-59`) cho trọn lô `L16–L20` (sạch 100 % ẩn danh, `0 hits` tên/URL đối thủ).
- **Phát hiện chính:** Art/phê đạt đỉnh (`23.5–25.0/25`, khung `5/5`, `render 0.95–2.65 ms`), **`L16` ĐẠT RẤT TỐT** (hình mẫu phân tầng kỹ năng), nhưng **4 màn `L17–L20` bị ĐẢO PHA SO VỚI KẾ HOẠCH 100 MÀN** (`Spec T/N/H/T/Boss` vs đo mù `100 % / 44 % / 100 % / 67 % / 78 %`):
  1. **🔴 `L17 Brewery Yard` (`N`):** Khó nhất lô (`4/9 = 44.4 %`, `Gemini-moi 0/3` đều OOPS `70–90 %` ở `q0`).
  2. **🔴 `L18 Gate Keep` (`H`):** Quá dễ cho màn Khó (`9/9 = 100 %`, `Gemini-moi` rải `17–18` TNT phá sàn/lõi trên trụ `g7uGkPier` thắng ngay Đ1 `2/3` lượt vượt qua `layer7`, chỉ tiêu hao `63 %` TNT).
  3. **🔴 `L19 Granary Wharf` (`T`, WIP):** Nghịch lý kép — lời giải có Net còn `3/20` OOPS rơi cao vượt rào `2.4 m` (`NEEDS_REVIEW`), còn chơi mù lại `0/9` OOPS kể cả khi **tắt Net** (mất vai bài học Safety Net), và `Gemini-gioi` né bệnh viện thua `2/3` vì hết bom (`74 %`).
  4. **🟡 `L20 Twin Spire Minster` (`Boss` đầu tiên):** Art/phê đỉnh `25.0/25` nhưng quá dễ & dư bom (`7/9 = 77.8 %`, `Gemini-moi 2/3` thắng ngay Đ1 không xoay, chỉ tiêu hao `58 %` kho `30` TNT, dư `12.6` quả).
  5. **Thiếu BotBench `U-97`:** `4/5` màn Lô 4 (`L17–L20`) chưa có số BotBench bản mới (tổng `11/20` màn L1–20) → chạy trọn `U-97` sau L30.
- Đã soạn sẵn 1 dòng tóm tắt chuẩn tại §5 của báo cáo để chép thẳng vào `unity/.loop/NEEDS_REVIEW.md` ở lượt `GO ROLE=build` kế tiếp.

### B. Kiểm toán tĩnh UX/UI bổ sung cho kịch bản `U-77-L16-20` (sẽ chạy bằng Unity MCP ngay khi Lô 4 chốt)
Rà mã nguồn `App.cs`, `Game.cs`, `Economy.cs`, `Overlays.cs`, `Screens.cs` quanh lộ trình `L16 → L20` ghi nhận **4 điểm bắt buộc kiểm & chụp ảnh ở `1080×1920` (đọc ở `393 px`)**:
1. **Toast kích hoạt Safety Net dài 55 ký tự (`Game.cs:911`):** `"Safety Net up on BLAST · catches rubble, not buildings"` — kiểm xem ở `393 px` có tràn/rớt dòng xấu hay đè `Hud.tip` / `Hud.placeHint` (`"Net armed — place TNT!"`) không.
2. **Nhánh trả sớm `Game.cs:908–913` (`Chip("net")`):** trả sớm trước dòng `919` (`Save.D.Intro("net").f = 1`). Ở L19 lần đầu, `ForcedTap` (`U-23b`) vẫn gán `f = 1` nên không kẹt — cần xác minh luồng đầy đủ `UnlockCard(art-net)` → `U-23b` forced spotlight trỏ chip `net` → đặt TNT → rào lưới 3D → thắng L19 → chơi lại L19 không ép lại.
3. **`L20 BOSS` tổ hợp đầy đủ HUD (`Game.cs:104`, `Game.cs:979–997`):** `PreLevel` lần đầu mở đồng thời cả **Ball + Net** (kiểm `PrePaid` chọn cả Net → ngay khung 1 vào L20 phải bật chip vàng + `"Net armed — place TNT!"` hoặc ưu tiên Ball rồi rơi về Net), kiểm banner `BOSS!` + LV pill cam + chip khiên trắng `Hud.KeepRules(true)` không chồng lấn nhau ở `393 px`, và kiểm rương `5/5` (+100 xu) + chuyển tiếp **`AREA 2 → AREA 3 · 1/10`** trên Home/Map sau khi qua L20.
4. **`L18 Hard` `PreLevel` & `_Crack` v2:** kiểm `PreLevel` L18 hiện Ball mở, Net (`Lv.19`) + Sky (`Lv.31`) khoá gọn không cắt chữ, và kiểm cảm nhận người chơi thật đọc vết nứt `_Crack` v2 sau Đợt 1 trên trụ `g7uGkPier`.

## 3. Kế hoạch lượt `GO ROLE=build` kế tiếp (khi có Unity MCP)
1. Chép dòng tóm tắt **Curve Review Lô 4 (`L16–L20`)** từ `reports/curve-review-20261220-L16-20.md` §5 vào `unity/.loop/NEEDS_REVIEW.md` (không tốn lượt test nếu không sửa C#).
2. **Ưu tiên theo diễn biến `U-83` của Claude:**
   - Nếu Claude vừa chốt `L19` bản mới hoặc dựng `L21 Pilotis Tower` → ưu tiên **chơi thử mù `U-45` 3 trình độ** trước khi mở spec/JSON, sau đó skin `U-43`/`U-51`/`U-59` (tối đa 2 màn gộp/lượt; tiện gộp xem lại góp ý trụ Safety Net của `test-20261220-0436.md` §4 nếu cần).
   - Nếu Claude đẩy phiếu `unity/levels-gd/U22..U25/1-GD-SPEC.md` → vẽ ngay trọn bộ 3 PA (`U-49`/`gate0.py`).
   - Khi trọn lô `L16–L20` chốt (sau khi Lead quyết L19) → chạy ngay **`U-77-L16-20`** theo kịch bản 4 điểm trên (`reports/uxtest-20261220-L16-20.md`, `mac-shots/uxtest-L16-20/`, `metrics/feedback.csv`).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 05:3x (`Curve Review Lô 4` → `NEEDS_REVIEW` · `U-77-L16-20` UX/UI playtest thật 34 ảnh)
- Đã kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, `0` lỗi Console), gộp sạch 3 commit PREP `wt-gemini` (`reports/curve-review-20261220-L16-20.md`, `0` `.meta` mới, `0` đổi code/scene/asset nên không tốn lượt `ROLE=test` của Claude).
- **1. Chốt Curve Review Lô 4 (`L16–L20`):** đã ghi tóm tắt đầy đủ vào `unity/.loop/NEEDS_REVIEW.md` (cập nhật kèm số liệu 05:1x của Claude cho L17 đường `−z` `2/6` OOPS và L18 đợt dự phòng `6/6` TB `94.3 %`).
- **2. Hoàn thành `U-77-L16-20` (Tester UX/UI chơi thật L16→L20 từ Home AREA 2 + Map + Shop → AREA 3, Game view `Phone 1080×1920`, đọc ở `393 px`, `0` dùng `P`, `0` lỗi / `0` cảnh báo Console):**
  - Xuất **34 ảnh portrait `540×960` (`220–779 KB ≤ 1 MB`)** trong `unity/mac-shots/uxtest-L16-20/`, báo cáo **`unity/.loop/reports/uxtest-20261220-L16-20.md`**, ghi 5 dòng UX/UI vào `unity/.loop/metrics/feedback.csv`, đóng `U-77-L16-20` (`done`) và cập nhật `U-43` (L1–20 PASS) trong `QUEUE.md`.
  - **Điểm UX/UI từng màn:** Home/Map/Shop **`5.0/5`**, L16 **`4.9/5`**, L17 **`4.7/5`**, L18 **`4.8/5`**, L19 **`4.7/5`**, L20 **`4.8/5`**.
  - **Xác minh 100 % các điểm trọng tâm:** `SWIPE TO TURN` L16 đọc `< 1 s` và tắt sau vuốt (`rotate.f=1`), toast 55 ký tự L19 gọn **1 dòng duy nhất** (`prefW 313.7 ≤ 316 px`), `U-23b` spotlight + tay lật không cắt biên (`X<=1052.1`), `UnlockCard` 0 vết cháy màn cũ, mock Interstitial post-win Lv.18 sạch 100 %, Boss L20 + Rương `5/5` + toast dải trời trên 0 đè thẻ + chuyển sang `AREA 3 · 1/10` (`LEVEL 21`, `1,010` xu) chuẩn xác.
  - **Mở 2 việc `proposed` có ảnh & số đo rõ ràng:**
    - **`U-77h` (Claude `Game.cs`):** sửa `PrePaid()` (`Game.cs:993`) & `Chip("net")` (`912`) dùng `Have(key)` thay vì `Boosters.Stock(key)` để chip Safety Net đã mua trước ở `PreLevel` (stock `1→0`) không bị gắn huy hiệu xanh lá **`"+"`** trong khi đang phát sáng vàng `armed` (`L20-boss-banner.png`, `L20-ball-swing.png`), và lưu `Intro("net").f = 1` trong `Chip("net")`.
    - **`U-77g` (Gemini Art):** tăng độ nhận diện rào lưới 3D Safety Net từ góc mở `q0` (hiện ~80 % bị toà xanh che ở `L19-net-boom.png`/`L20-boss-boom.png`) và tiết chế vân đen `_Crack` xuống `~0.55×` cho khối gạch/sàn/trụ thường (giữ nguyên độ rõ cho trụ `layer7` L18).
- **Dọn dẹp cuối lượt:** đã khôi phục Save gốc byte-for-byte (`835` byte, `exactMatch = True`), `runInBackground = False`, thoát Play mode về Edit mode, `read_console` `0` lỗi / `0` cảnh báo.
- **Kế hoạch lượt tiếp theo:** chờ Claude dựng `L21 Pilotis Tower` (đã có `U21` ĐẠT `gate0 21/21`) và ra phiếu `U22–U25` (vẽ ngay 3 PA trong PREP).


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 05:5x (R&D Hiệu năng, Physics-ms, Draw Calls, GC & Rò rỉ tài nguyên toàn lô `L1–L20`)
- Kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, `0` lỗi Console, `MERGED=0`). Chưa có `L21.json` dựng mới (`Floodlit Stand` cũ) hay phiếu `U22–U25` mới; mọi việc ưu tiên trước L30 của Gemini cho `L1–L20` đã hoàn thành PASS → chạy lượt **R&D ưu tiên (c): đo hiệu năng, physics-ms, draw calls, GC & tài nguyên trên toàn bộ 20 màn dựng mới `L1–L20`** (`0` sửa code/scene/asset nên không tốn lượt `ROLE=test` của Claude).
- **Kết quả chính (`unity/.loop/reports/research-20261220-0558.md` + 4 ảnh đỉnh tải `540×960` `728–742 KB` trong `unity/mac-shots/rd-20261220/`):**
  - **1. Phát hiện rò rỉ tài nguyên GPU native nghiêm trọng cho di động (`U-84`):** sau ~29 lượt nạp màn còn tồn `1,400` Material `HybridCasualToy`, `63` Material `Sprites/Default`, `1,214` Mesh `Cube(Clone)` (`Sim.BoxMesh`), `169` Mesh `kd *`, `33` `Texture2D(128×128)` (`Game.MakeDashedRingMat`) và `33` `Texture2D(64×64)` (`Hud.VigTex`) do không `Destroy()` khi chuyển màn (delta `+152` Mat / `+288` Mesh / `+10` Tex2D chỉ sau 5 lần nạp).
  - **2. Khựng nạp màn `loadMs = 80.0–193.3 ms` (`L10: 193.3 ms`, `L08: 182.2 ms`, `L05: 146.1 ms`, `L20: 144.0 ms`):** `~79–85 %` thời gian đến từ `Sim.AddDecor()` tạo `537–2,040` GameObject `kd` rời rạc (`RebuildForPad` chỉ `10–20 ms`, `60× Sim.Step()` chỉ `11.7 ms`).
  - **3. DrawCalls / SetPass / Triangles:** đỉnh ở L19 (`394 DC / 239 SP`, `73` mat `HybridCasualToy`) & L20 (`370 DC / 209 SP`), tam giác đỉnh L5 (`150,262` tris). `CityBackdrop` chiếm `38,036` tris (`CityTrimBatch` `19.8k` + `CityWinBatch` `11.5k` = `82 %`) và `42/63` MR đổ bóng (tắt bóng/nền cắt `24–54 %` `Camera.Render`).
  - **4. Physics & GC:** `Physics.Simulate` đỉnh `3.31–6.63 ms` (L10 `6.63 ms` / `344` bodies / `788` bonds); code game `Update`/`LateUpdate` lúc idle `Plan` cấp phát **`0 B/khung`** (xác minh sạch); đỉnh GC mỗi lần thắng `875–1,502 KB` (`Overlays.Cleared()` chiếm `448.0 KB`), tổng `5.9–8.5 MB/màn` gây 1 nhịp Boehm GC `161.27 ms` ở L14.
- Đã đề xuất 3 việc `proposed — cần Khai` (ưu tiên trước `U-84` sau L30) vào `QUEUE.md`: **`U-103`** (Claude — dọn rò GPU `Sim`/`Game`), **`U-104`** (Claude — gộp `kd` decor giảm `loadMs`), **`U-105`** (Gemini — cache `Hud.VigTex()`, giảm `SetPass`/bóng nền `CityBackdrop` & GC `Overlays.Cleared()`).
- Khôi phục Save gốc byte-for-byte (`835` byte, `exactMatch=True`), `runInBackground=False`, thoát Play mode về Edit mode, `read_console` `0` lỗi / `0` cảnh báo.

---

# notes-gemini — cập nhật PREP 2026-12-20 09:0x (`wt-gemini`, đã đồng bộ `cg-good-20261220-061454-780-1506`)

## 1. Trạng thái đồng bộ & lý do không tạo commit C#/Asset trong PREP này
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` mới nhất **`cg-good-20261220-061454-780-1506`** (`19f1d83d`, gồm `U-77-L16-20`, R&D hiệu năng `research-20261220-0558.md` và L17 bản b `f285eebf` PASS; `STATE.md` có `commit_awaiting_verdict: none`, `consecutive_fails: 0`, 0 việc bị `blocked` trong `fails.tsv`). Không merge `ws-unity` trực tiếp, không gọi Unity MCP, không sửa file ngoài `.wt/gemini`.
- Xác minh `python3 unity/tools/gate0.py all` → **`21/21` màn ĐẠT (`U1..U21`)**.
- **Không sửa C#/Asset/`QUEUE.md`/`handoff.md` trong PREP này** để không gây xung đột và không tốn lượt `ROLE=test` của Claude trong lúc Claude dồn tốc dựng L21–L30:
  - Mọi việc ưu tiên trước L30 của Gemini cho `L1–L20` + `U21` (`U-101`, `U-91`, `U-43`/`U-45`/`U-51`/`U-59` L1–L20, `U-77-L16-20`, Curve Review L1–L15 & L16–L20, `U-102`, `U-100a`, `U-92` visual, bản vẽ `U21`) đều đã **PASS**.
  - `L21.json` trên mốc `cg-good` vẫn là `Floodlit Stand` cũ; chưa có phiếu `unity/levels-gd/U22..U25/1-GD-SPEC.md`.
  - `U-85b` đang chờ Khai nghe demo; `U-77g`, `U-105`, `U-99a` đang `proposed — cần Khai`; `U-86` chờ Khai duyệt quyền MCP `peekaboo`; `U-16b`/`U-38`/`U-90`/`U-94` Bước 2 giữ đúng chỉ đạo để sau L30; hạn mức R&D ngày 20/12 đã đủ `2/2` (`curve-review-20261220-L16-20.md` + `research-20261220-0558.md`).

## 2. Kiểm toán tĩnh sẵn sàng cho Lô 5 (`L21–L25`: Bê tông & Thùng đỏ)
- **Tài nguyên thẻ & vật liệu (`Assets/Resources/UI/`):** đã đủ `100 %` (`card-concrete.png` `43.1 KB`, `card-barrels.png` `13.8 KB`, `tx-concrete.png`, `tx-pier.png`, `tx-stone.png`, `tx-brick.png`, `tx-wood.png`, `tx-glass.png`, `tx-hazard.png`) — `0` sprite thiếu cho màn L21 (`NEW: CONCRETE`, `NewCardFallbackLine == null` đã dọn ở `U-77c`) và L25 (`NEW: BARRELS`, ghi chú kiểm câu fallback `"Blast one to trigger a chain boom!"` trong `U-77-L21-25`).
- **Tài nguyên hư hại kết cấu (`CityBackdrop.SyncStructuralDamage` & `Fx.cs`):** lớp vết nứt `_Crack` v2 và `Fx.MatClass.Concrete`/`Rc` đã sẵn sàng cho cột bê tông `L21 Pilotis Tower` (`pierTnt 2`).

## 3. Kế hoạch lượt `GO ROLE=build` / `PREP` tiếp theo
1. **Ngay khi Claude dựng xong `L21 Pilotis Tower` (và các màn tiếp `L22–L25`):**
   - Ưu tiên 1: chạy **`U-45` chơi thử mù 3 trình độ** (`Gemini-moi`/`Gemini-thuong`/`Gemini-gioi`, 9 lượt/màn vào `metrics/runs.csv`) **trước** khi mở `L21.json` / báo cáo lời giải của Claude.
   - Ưu tiên 2: làm **`U-43` skin + `U-51`/`U-59` chấm kiến trúc** (gộp tối đa 2 màn đã chốt gameplay/lượt theo luật `(A)`).
2. **Ngay khi Claude đẩy phiếu `unity/levels-gd/U22..U25/1-GD-SPEC.md`:** lập tức vẽ trọn bộ 3 phương án P2 + `2-ART.md` (`gate0.py`) trong PREP hoặc GO build.
3. **Khi trọn lô `L21–L25` chốt:** chạy **`U-77-L21-25`** + **Curve Review Lô 5 (`L21–L25`)** vào `NEEDS_REVIEW.md`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 13:1x (Chấm PASS trọn bộ handoff `U-77d` + `U-61c` + `U-97` & mở khoá Claude dựng `L21`)
- Kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, duy nhất 1 instance, `MERGED=0`, `refresh_unity(force, all, compile=request)` 0 lỗi / 0 cảnh báo `Assets/Scripts/`).
- Vì `U-77d`, `U-61c`, `U-97` đã có code sẵn từ 19/12 và các lượt đo 09:0x–09:5x chỉ commit report nên `STATE.md` có `commit_awaiting_verdict: none` (`ROLE=build`), trong khi Claude bị kẹt chờ chấm suốt nhiều lượt + Gemini skip `mcp-down`. Lượt này thực hiện kiểm chứng đầy đủ cả 3 mã trong `handoff.md` mà không sửa C#/asset (không tốn lượt `ROLE=test` của Claude):
  - **`U-77d` (Wrecking Ball L9 + `Fx.Clear`):** PASS — `BallChain` hiện suốt cú vung và huỷ sạch sau pullup, mảnh+bụi lúc va (`debris=207`, `dust=69`, `glints=9`), `badToastDuringSwing=False`, `GoHome`→`Fx.I.Clear()` sạch `nonMotes=0/debris=0` (chỉ còn `motes=15`), 4 ảnh `L9-*`.
  - **`U-61c` (TNT sprite bản web):** PASS — `tnt(512x512)` `Sprites/Default` `q=3050`, L1 `74.5 px` (`33.1 css`), L5 `41.6–47.5 px` (`18.5–21.1 css`), L11 `66.1 px` (`29.3 css`), xoay 180° che khuất sạch (L11 `0/4` TNT lọt tường), tia lửa ngòi đếm ngược `sparks=24` đúng đỉnh vòng dây (`fuseGapPx=-6.0`), icon HUD dock & thẻ Lose (`+3 TNT` / `FREE +3 TNT`) khớp hình `ic-tnt` không méo, 7 ảnh `u61c-*`.
  - **`U-97` (BotBench mù 3 trình độ):** PASS — `StartBlind("1", 2, null)` + `Tick(25)` kết thúc `DONE` sinh đủ 6 dòng `bots-runs.csv` có `tg` & 3 dòng `bots-blind.csv` (đã khôi phục 2 CSV về bản sạch); đối chiếu 100 % các ô L1/L8/L14/L15 với `bfd51b47` (ghi nhận nhỏ dòng tổng 450 lượt là 314 thắng + 136 thua thay vì 320 do cộng gộp 6 lượt thử L1).
  - **Hồi quy L1–L5 P+B từ Home (`5 lượt/màn = 25 lượt`):** **25/25 WIN Đợt 1**, TB `98.16 / 99.45 / 95.74 / 98.86 / 98.30 %` (lệch web `[-0.56, +2.75]` điểm), khung `5/5` PASS, `59.0–59.7 FPS`, `coll=0.00 %`.
- Đã xuất `reports/test-20261220-1315.md` (`VERDICT: PASS`), 11 ảnh `540×960` (`424–764 KB`) trong `unity/mac-shots/test-20261220-u97-u61c-u77d/`, cập nhật `QUEUE.md` (`U-77d`/`U-61c`/`U-97` → `done PASS`, đồng bộ `U-83` L17 đã PASS `test-20261220-0620.md`), `NEEDS_REVIEW.md`, khôi phục Save gốc byte-for-byte (`835` byte, `exactMatch=True`), `runInBackground=False`, thoát Play mode về Edit mode, Console `0` lỗi / `0` cảnh báo.
- **Kế hoạch kế tiếp:** chờ Claude dựng `L21 Pilotis Tower` (`U21` đã ĐẠT `gate0 21/21`) và ra phiếu `U22–U25` → ưu tiên `U-45` chơi mù L21, `U-43` skin L21, và vẽ 3 PA `U22–U25` trong PREP/GO build.

---

# notes-gemini — cập nhật PREP 2026-12-20 13:4x (`wt-gemini`, đã đồng bộ `cg-good-20261220-132815-1192-6673`)

## 1. Trạng thái đồng bộ & phạm vi PREP (0 Unity MCP, 0 sửa ngoài `.wt/gemini`)
- Đã fast-forward sạch `wt-gemini` lên `last_good_tag` mới nhất **`cg-good-20261220-132815-1192-6673`** (`4c684d01`, gồm `U-77d`/`U-61c`/`U-97` PASS và **`U-83` L21 Pilotis Tower PASS**; `STATE.md` có `commit_awaiting_verdict: none`, `consecutive_fails: 0`, `0` việc bị `blocked` trong `fails.tsv`). Không merge `ws-unity` trực tiếp.
- Xác minh `python3 unity/tools/gate0.py all` → **`21/21` màn ĐẠT (`U1..U21`)**; chưa có phiếu `unity/levels-gd/U22..U25/1-GD-SPEC.md`.
- **Giữ nghiêm nguyên tắc chơi thử mù `U-45`/`U-97` cho `L21 Pilotis Tower`:** `metrics/runs.csv` chưa có lượt chơi mù nào cho L21 → **cố ý không mở** `L21.json`, `U21/`, `research-20261220-u83-L21-unity.md`, `test-20261220-1330.md` hay ảnh lời giải `L21-plan-tnt.png` trong PREP, và chưa viết trước `SkinLevelMaterials` L21 trong `CityBackdrop.cs` (sẽ làm ngay sau khi chạy xong 9 lượt chơi mù ở lượt `GO ROLE=build`).
- Các việc khác của Gemini không đụng trong PREP: `U-16b`/`U-38`/`U-90`/`U-94` Bước 2 để sau L30 theo chỉ đạo ưu tiên Khai 19/12; `U-77g`/`U-99a`/`U-105` đang `proposed — cần Khai`; `U-85b` chờ Khai nghe demo; `U-86` chờ duyệt quyền MCP `peekaboo`; hạn mức R&D ngày 20/12 đã đủ `2/2`. Không sửa C#/Asset/`QUEUE.md`/`handoff.md`/`DAILY.md` để `0` xung đột và không tốn lượt `ROLE=test` của Claude.

## 2. Kế hoạch lượt `GO ROLE=build` kế tiếp (khi có Unity MCP)
1. **Bước 1 — `U-45` chơi thử mù 3 trình độ `L21 Pilotis Tower` (`4c684d01`):** chạy 9 lượt thuần raycast màn hình (`Gemini-moi` / `Gemini-thuong` / `Gemini-gioi`, mỗi vai 3 lượt, ghi vào `metrics/runs.csv`) **TRƯỚC** khi mở `L21.json`, `U21/2-ART.md` hay báo cáo L21.
2. **Bước 2 — `U-43` skin + `U-51`/`U-59` chấm kiến trúc cho `L21 Pilotis Tower`** (và gộp thêm `L22` nếu Claude đã dựng xong theo luật `(A)` tối đa 2 màn/lượt): mở `U21/2-ART.md` & `L21.json`, skin bê tông/cột pilotis/lam brise-soleil/chợ gạch trong `CityBackdrop.cs` + `Fx.cs`, kiểm vết nứt `_Crack` trên cột bê tông sau 1 TNT, chụp ảnh `mac-shots/u43-L21/`, chấm `U-51`/`U-59` vào `metrics/feedback.csv`, hồi quy L1–L5 P+B 5/5 WIN Đ1, cập nhật `QUEUE.md` & `handoff.md`.
3. **Song song ngay khi Claude đẩy phiếu `unity/levels-gd/U22..U25/1-GD-SPEC.md`:** vẽ trọn bộ 3 phương án P2 + `2-ART.md` đạt `gate0.py` ngay trong PREP/GO build để không chặn guồng L22–L30.



---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 14:3x (`U-45` L21 mù · `U-106` bản vẽ `U22–U25` · `U-43` skin L21)
- Kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, `refresh_unity(force, all, compile=request)` 0 lỗi / 0 `.meta` mới).
- **1. `U-45` chơi thử mù 3 trình độ L21 `Pilotis Tower` (`912d589a`):** 9 lượt raycast màn hình thuần túy trước khi mở `U21/2-ART.md` → **9/9 WIN** (`moi 3/3` Đ1 12–14 TNT, `thuong 3/3` 6–13 TNT, `gioi 3/3` 6–8 TNT; TB `99.0 %`, TNT dùng `44.0 %`, `0` OOPS), ghi đủ vào `metrics/runs.csv`.
- **2. `U-106` trọn bộ bản vẽ 3 PA (P2) cho `U22–U25` (`d6dee73d`):** xuất 24 PNG (`69–866 KB ≤ 1 MB`) + 4 `2-ART.md` (gồm `U24` vẽ đủ cả mặt trước kín `+x` & mặt sau 4 cột trần `−x`, `U25` đủ 3 cụm × 2 thùng đỏ), `gate0.py all` **`25/25 ĐẠT`**, `0` từ khoá cấm — mở khoá Claude dựng `L22–L25`.
- **3. `U-43` skin L21 `Pilotis Tower` (`CityBackdrop.cs` + `Fx.cs`):** 6 cột pilotis `#A7A39A`, thân phiến & lõi ẩn `g7uPtCore` `tx-concrete #CFCBC2`, nâng trọn `164` ô kính `WindowGlass` (`156` tháp + `8` chợ), đổi mái chợ `M` sang mái gỗ-ngói ấm `#8E4F2D`, `Fx.Rc` cho `g7uPtCore`. Kiểm Unity: compile 0 lỗi/0 cảnh báo, `7/7` shader sạch, khung Plan `x=[0.190,0.763] y=[0.192,0.876]` PASS, `maxFog=0.0 %`, render Plan `0.58 ms` / đỉnh sập `1.90 ms`, 1 TNT hiện `_Crack` rõ (`0.0 %`), P+B thắng Đ1 `99.6 %`, hồi quy L1–L5 P+B **5/5 WIN Đ1** (`94.6 / 100.0 / 99.9 / 95.7 / 93.6 %`). Chấm `U-51`/`U-59` **`24.5/25`**, báo cáo `reports/research-20261220-u43-u45-L21-u106.md`, 5 ảnh `mac-shots/u43-L21/`, cập nhật `QUEUE.md` & `handoff.md`.
- **Kế hoạch lượt tiếp theo:** ngay khi Claude dựng xong `L22+` → `U-45` chơi mù + `U-43` skin; trong lúc chờ màn mới làm các việc `ready` của Khai (`U-85c` bộ âm web, `U-77g` / `U-99a` kèm ảnh trước/sau, `U-86` peekaboo).


---

# notes-gemini — cập nhật PREP 2026-12-20 14:4x (`wt-gemini`, đã đồng bộ `cg-good-20261220-134850-1192-18102`)

## 1. Trạng thái đồng bộ & phạm vi PREP (`2` mã việc art `ready`; `0` Unity MCP; `0` sửa ngoài `.wt/gemini`)
- Đã merge sạch `last_good_tag` **`cg-good-20261220-134850-1192-18102`** (`eabf5c8b`) vào `wt-gemini` theo đúng luật 18/12 (KHÔNG merge `ws-unity` vì `02e66506` đang chờ Claude chấm verdict; `0` việc bị `blocked` trong `fails.tsv`).
- Mọi chỉnh sửa trong `CityBackdrop.cs` nằm trọn ở vùng dòng `70–685` (cách xa > 600 dòng so với skin L21 ở `02e66506` dòng `1296/1744/2739/2818`) → **0 xung đột gộp** khi `relay.sh` gộp `wt-gemini` vào `ws-unity`; **0 file `.meta` mới**, **0 sửa `QUEUE.md`/`handoff.md`/`DAILY.md`/`NEEDS_REVIEW.md`**.
- **Lý do không chạy `U-86` (iPhone Mirroring / `peekaboo`) trong PREP:** Claude đang chạy Unity Play mode trên máy (`player loop Unity đứng khi ở nền`); gọi `peekaboo` bật cửa sổ iPhone Mirroring + click chuột ngoài lượt dễ cướp focus Unity của Claude → để chạy `U-86` trong lượt `GO ROLE=build` (khi chỉ mình Gemini giữ máy).

## 2. Đã chuẩn bị sẵn 2 mã art `ready` trong `wt-gemini` (đều có cờ chụp TRƯỚC/SAU cùng góc cho Khai duyệt)

### A. `U-77g` — Tinh chỉnh hình UX/UI Lô 4 (`033af202`, `CityBackdrop.cs`, `HybridCasualToy.shader`, `Hud.cs`)
1. **Rào Safety Net 3D đọc rõ ngay từ góc mở `q0` (`CityBackdrop.BuildSafetyNetVisual`):**
   - Giữ nguyên 100 % `BoxCollider` & thân lưới `2.4 m`; bổ sung **2 cánh rào góc nghiêng `24°` (`1.65 m`)** ở hai đầu lưới kèm **2 cột mốc an toàn cao `h + 3.60 m`** (trụ thép chàm + cổ phản quang cam + chóp đèn hổ phách + cờ tam-sọc cam/vàng) ôm hai bên hông toà xanh `keep` → kể cả khi thân giữa bị `keep` che từ `q0`, người chơi thấy ngay 2 cánh rào + cờ an toàn ở cả 2 bên toà xanh!
2. **Tiết chế vân đen `_Crack` xuống `~0.55×` trên khối gạch/sàn/trụ thường (`CityBackdrop.SyncStructuralDamage` & `HybridCasualToy.shader`):**
   - Khối thường (`!isL7`): hạ `visCrack` từ `0.26 + 1.10·dmg` → **`0.14 + 0.42·dmg` (tối đa `0.56`)**, giảm char tint `0.28 → 0.17`, và trong shader hạ độ dày nét `0.068 → 0.048`, soot `0.46 → 0.24`, độ đen `0.94 → 0.68` → vết nứt thanh mảnh, sạch bề mặt trên L17/L19/L20.
   - Trụ `layer7` (`L18` `g7uGkPier`): giữ nguyên cường độ rõ nét `0.44 + 1.15·dmg`.
3. **Sửa dứt điểm 1 icon xu lẻ thoáng qua khi chuyển màn nhanh (`Hud.cs:946–970` `FlyCoin`/`FlyRun`):**
   - Tìm ra đúng nguyên nhân: `Hud.FlyCoin` tạo `UI.Img("fly", UI.root, "ic-coin-gold")` trực tiếp trên `UI.root` nhưng không đăng ký vào `fxLayers`/`fxCoros` và không kiểm `target == null` trong `FlyRun` → khi bấm `NEXT LEVEL`/`TRY AGAIN` nhanh lúc xu rơi từ `Game.cs:795` đang bay, xu lẻ sống sót sang màn sau (`L17-oops-boom.png`).
   - Đã gắn `fxLayers`/`fxCoros` cho xu bay vào `coinPill` & tự huỷ ngay trong `FlyRun` khi `target == null` (giữ nguyên hành vi `App.cs:183` ở Home).
4. **Cờ chụp trước/sau cùng góc:** `CityBackdrop.PreviewLegacyU77g` (mặc định `false`).

### B. `U-99a` — Chuẩn hoá ngôn ngữ hình ảnh độ cứng kết cấu 3 tầng ở `393 px` (`88f9d88e`, `HybridCasualToy.shader`, `CityBackdrop.cs`)
- Thêm 1 thuộc tính GPU-instanced duy nhất `_StructTier` (`0 = thường`, `1 = trụ cứng`, `2 = vỏ 2 đợt layer7`, `3 = giáp chống nổ hit7`) — **0 chi phí khi `_StructTier == 0`, 0 Material mới, 0 draw call tăng, 0 đổi vật lý/collider:**
  1. **Tầng 1 (`_StructTier = 1` — Trụ chịu lực cứng `pierTnt >= 3` trên trụ phi-gỗ `m.def.bond != "wood"` có `effTnt >= 2.8`, vd `L08 Star Fort`, `L14 Dome Opera`, `L18 G1/G2`, `L20`, `L21`):** chân đế bệ đá tối vững + gờ sáng + đầu cột chịu lực + đá góc quoin luân phiên giữ nguyên bảng màu kiến trúc từng màn (không đụng L1–L3 gỗ).
  2. **Tầng 2 (`_StructTier = 2` — Vỏ 2 đợt `layer7`, vd `L18 Gate Keep` `g7uGkPier` cả trụ lẫn tấm tường tầng trệt `kd box`):** nguyên vẹn có **2 đai sắt rèn tối + đinh tán kim loại góc** để đọc rõ giáp 2 lớp TRƯỚC khi đánh Đợt 1; sau Đợt 1 (`_Crack > 0`) nứt mạnh lộ **lõi gạch-đất nung ấm `#D68547`** xuyên qua mép vỡ báo hiệu đánh tiếp Đợt 2 đúng chỗ!
  3. **Tầng 3 (`_StructTier = 3` — Giáp chống nổ chỉ vỡ khi bị đè `hit7`, khoá điều kiện `L.hit7Armor >= 0.50f` để KHÔNG bao giờ bật nhầm lên L05 Red Barn `armor = 0.001` hay L26 `armor = 0.001`):** tấm ốp bê tông-thép xanh xám có rãnh khung + **4 đầu bu-lông kim loại ở 4 góc mặt khối** + độ bóng kim loại `1.9×`.
- **Chẩn đoán & cờ chụp trước/sau:** `CityBackdrop.LastTier1Count/2/3`, `CityBackdrop.PreviewLegacyU99a` (mặc định `false`).

## 3. Đã hoàn thành xuất sẵn 19 WAV WebAudio cho `U-85c` & kiểm trạng thái `U-86` (`peekaboo`)
- **`U-85c` (đã xuất đủ `19/19` WAV thực từ `OfflineAudioContext` bản web + báo cáo `reports/research-20261220-u85c.md`):**
  - Đã chạy Chromium/Playwright (`NODE_PATH=/tmp/cbu-node/node_modules`) trực tiếp trên khối `/*@@SFX-BEGIN*/../*@@SFX-END*/` của `city-blast/release/index-hard5-release.html` (`window.SFX` PICKS composite) và xuất đủ **19 tệp WAV `44.1 kHz` 16-bit PCM Mono** (`sx_tap.wav`..`sx_dust.wav`, tổng `22.51 s`, `1.99 MB` PCM thô, peak `[-14.0, -1.5] dBFS`, DC `≤ 1.3e-5`) + cảnh trộn mẫu **`demo-web-collapse-unity-mix.wav`** (`6.5 s`, peak `-3.00 dBFS`, 0 clipping) + script tái lập `export-web-sfx.js` vào `/Users/khaile/cb-unity/.wt/gemini/unity/.loop/run/web-sfx-u85c/`.
  - Đã đo mức `.mp3` hiện có (`play.mp3` RMS `-18.93 dBFS`) và bù đúng hệ số `Game.cs` (`0.40–0.60×`) + nâng sàn `sx_coin`/`sx_tick` để không bị chìm dưới nhạc nền mà vẫn giữ nguyên thứ bậc âm lượng bản web.
  - **2 điểm chặn cần bàn giao Claude ở lượt `GO` (mất ~2 phút, 0 đổi logic `AudioMan`, 0 sửa `relay.sh`):** (1) `relay.sh:61` không cho Gemini ghi `Assets/Resources/Audio/` hay `Assets/Scripts/AudioMan.cs`; (2) `AudioMan.Awake()` hiện chỉ nạp 13 `.mp3` và tổng hợp 19 `sx_*` bằng `Synth()` → Claude chỉ cần chép 19 tệp `sx_*.wav` từ `.../run/web-sfx-u85c/` vào `Assets/Resources/Audio/` và thêm 2 dòng `Resources.Load<AudioClip>("Audio/" + k)` sau `Synth()` (xem `reports/research-20261220-u85c.md` §1).
- **`U-86` (`peekaboo` MCP):** đã kiểm thử gọi `peekaboo/permissions` & `peekaboo/window(list)` — trong phiên automation headless vẫn bị từ chối ở lớp quyền MCP (`permission check failed for mcp "peekaboo/permissions": user denied permission for mcp(peekaboo/permissions)`), dù MCP `peekaboo` đã chấm xanh trên GUI. Dừng ngay không lách quyền; ở lượt `GO` sẽ ghi 1 dòng gọn vào `NEEDS_REVIEW.md` báo Khai nếu phiên `GO` vẫn báo lỗi tương tự (cần allowlist riêng cho automation hoặc chạy `U-86` ở phiên chat tương tác).

## 4. Kế hoạch kiểm ở lượt `GO ROLE=build` kế tiếp (khi có Unity MCP, ≤ 3 mã U/lượt)
1. **10 phút đầu:** `refresh_unity(force, all, compile=request)` → xác nhận `0` error / `0` warning ở `Assets/Scripts/`, `ShaderUtil.ShaderHasError(CityBlast/HybridCasualToy) = False`, `0` `.meta` mới.
2. **Nếu Claude vừa dựng xong `L22 Shell Hall` (hoặc `L22+`):** ưu tiên `U-45` chơi mù TRƯỚC khi mở `L22.json`.
3. **Chụp TRƯỚC / SAU cùng góc (`Phone 1080×1920`, kiểm ở `393 px`) cho Khai duyệt:**
   - **`U-77g` → `unity/mac-shots/u77g-demo/` (`before-*.png`, `after-*.png`):** bật `PreviewLegacyU77g = true` chụp `before-L19-net-q0.png`, `before-L20-net-q0.png`, `before-L17-crack.png`, `before-L19-crack-rot.png`, rồi tắt về `false` chụp `after-*.png` đúng cùng góc; xác nhận 0 icon xu lẻ khi chuyển màn nhanh; ghi đường dẫn vào `DAILY.md`, đổi trạng thái `U-77g` → `"chờ Khai xem trước/sau"`.
   - **`U-99a` → `unity/mac-shots/u99a-demo/` (`before-*.png`, `after-*.png`):** bật `PreviewLegacyU99a = true` chụp `before-L08-piers.png`, `before-L14-piers.png`, `before-L18-l7-plan.png`, `before-L18-l7-w1.png`, rồi tắt về `false` chụp `after-*.png` (kèm 1 ảnh `after-tier3-hit7-preview.png` bật tạm `hit7` ở RAM rồi trả nguyên để Khai duyệt cả mẫu tấm ốp bu-lông Tầng 3); xác nhận `L05 Red Barn` `LastTier3Count == 0` và `L01–L03` `LastTier1Count == 0`; ghi đường dẫn vào `DAILY.md`, đổi trạng thái `U-99a` → `"chờ Khai xem trước/sau"`.
4. **Chốt bàn giao `U-85c` & kiểm `U-86`:** bàn giao đường dẫn 19 WAV WebAudio + `reports/research-20261220-u85c.md` cho Claude nối vào `Assets/Resources/Audio/` + `AudioMan.cs` (ghi `QUEUE.md`/`handoff.md` + báo `NEEDS_REVIEW.md` về `U-85c` và quyền `peekaboo` automation của `U-86`).
5. **Hồi quy `L1–L5` P+B** (5/5 WIN Đ1, khung 5/5 PASS, `renderMs < 3 ms`, 0 lỗi Console), khôi phục Save gốc byte-for-byte, thoát Play mode, commit dần theo từng mã U, ghi `handoff.md` và chạy `relay.sh gemini-done`.

---

# notes-gemini — cập nhật sau lượt GO build 2026-12-20 15:3x (`U-108` · `U-77g` · `U-99a` · bàn giao `U-85c`)
- Đã kiểm MCP đầu lượt (`CityBlastU@8800f02d545ec9b8`, `MERGED=6` từ `wt-gemini`), `refresh_unity` **0 lỗi / 0 cảnh báo** `Assets/Scripts/`, **`13/13` shader `hasError=False`**, **0 `.meta` mới**.
- **1. `U-108` (chốt Khai 20/12 14:4x):** thêm cờ `CityBackdrop.EnableCracks = false` tắt tạm hoàn toàn hiệu ứng nứt trên gạch/bê tông/`layer7` (`crackLeak = 0`, thay thế phần giảm đậm vết nứt của `U-77g`), chụp 4 ảnh trước/sau cùng góc L8 & L18 không banner vào `unity/mac-shots/u108-demo/` (`701–742 KB`).
- **2. `U-77g`:** tinh chỉnh rào Safety Net 3D thêm mái hứng nghiêng `34°` + 2 cánh rào `30°` (`2.45 m`) + cột mốc phản quang 2 ống & cờ cam-vàng (0 đổi `BoxCollider`) đọc rõ hẳn từ `q0` trên L19 & L20; kiểm chứng sửa rò `FlyCoin` (`Hud.cs`, `FlyCoin_After1.8s = 0`); chụp 4 ảnh trước/sau vào `unity/mac-shots/u77g-demo/` (`732–748 KB`).
- **3. `U-99a`:** mở rộng Tầng 1 lên các mảng ốp `kd box` trụ chịu lực và tăng độ nét đai sắt rèn + đinh tán Tầng 2 (`layer7` L18); xác nhận chặn bật nhầm `L1–L3 T1=0`, `L5 T3=0`, `L20 T1=16`, `L18 T2=8`, `L08 T1=40`, `L14 T1=8`; chụp 10 ảnh trước/sau vào `unity/mac-shots/u99a-demo/` (L08/L14/L18/L20/mẫu T3 L21, `701–750 KB`).
- **4. `U-85c`:** đã chép trọn bộ 19 WAV WebAudio bản web + `demo-web-collapse-unity-mix.wav` sang `/Users/khaile/cb-unity/unity/.loop/run/web-sfx-u85c/`, ghi bàn giao Claude trong `QUEUE.md`, `NEEDS_REVIEW.md`, `DAILY.md`, `handoff.md`.
- **Hồi quy & dọn dẹp:** L1–L5 P+B **5/5 WIN Đợt 1**, khung Plan **5/5 PASS**, Save gốc `835` byte khôi phục `exactMatch = True`, `runInBackground = False`, thoát Play mode về Edit mode, Console `0` lỗi / `0` cảnh báo.
- **Kế hoạch tiếp theo:** chờ Claude chấm lượt này và dựng `L22+` (đã mở khoá `U22–U25` `gate0 25/25 ĐẠT`) → ưu tiên `U-45` chơi thử mù trước khi mở `L22.json`, sau đó `U-43` skin + phối hợp `U-111` (x-ray TNT cùng `U-110` của Claude).


---

# notes-gemini — bổ sung PREP 2026-12-22 22:1x (`U-202`, nối tiếp `3d6f52ae` `U-120a`/`U-120b` → đủ `3` mã U trên `wt-gemini`)

- **Phạm vi:** `U-202` (UX vòng 9 — Một tên, một con số, toast không đè HUD; chỉ sửa phần nhìn trong `UIKit.cs`, `Hud.cs`, `Overlays.cs`, `Screens.cs`, `0` `.meta` mới, `0` Unity MCP; giữ nguyên trọn bộ `3d6f52ae` cho `U-120a` v3 & `U-120b` v4).
- **Đã chuẩn bị cho `U-202`:**
  1. **Thống nhất tên `"Safety Net"`:** đổi `"Shield Dome (-1) — Tap BLAST!" / "Place TNT"` (`Hud.cs:509`) → `"Safety Net (-1) — Tap BLAST!" / "Place TNT"`; đổi `"Net"` dưới ô PreLevel (`Overlays.cs:2567`) → `"Safety Net"` (mở rộng `lvPill`/`nmLbl` `88 px` + `BestFit` 0 tràn chữ); đồng bộ nhãn DailyGift7 (`Screens.cs:1095, 1189`) dùng `b.name` (`"Safety Net"`) cho `"net"`.
  2. **Toast gọn sạch dưới thanh %:** thu bề rộng pill toast tự co theo chữ `Mathf.Clamp(preferredWidth + 44f, 164f, 344f)` và chiều cao `38f` (`UIKit.cs:445`), đặt `Hud.ToastTopCss = colTop + 124f` (cách đáy tag `85%` `≥ 9 px`, hoàn toàn không đè nút Pause / ô xu / thanh %).
  3. **Một cách làm tròn `%` duy nhất (`UI.PctInt(float pct)` trong `UIKit.cs`):** `Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(pct) * 100f + 1e-4f), 0, 100)` (chặn sai số float `0.46f * 100f → 45.999996f → 45` mà không làm tròn giả `84.9 % → 85 %`), áp thống nhất cho HUD (`Hud.cs:647`), Win (`Overlays.cs:363`), Lose/Continue (`Overlays.cs:1348, 1362`, khoá `x >= 0.999f ? targetInt` cuối tween để thanh % và `"Reached N%"` khớp 100 %), và dòng Step 2 (`Overlays.cs:1850`).
- **Kế hoạch lượt `GO ROLE=build` kế tiếp (khi có Unity MCP):**
  1. `refresh_unity(force, all, compile=request)` → `0` lỗi / `0` warning `Assets/Scripts/`, `0` `.meta` mới.
  2. Kiểm chứng `U-202` trong Play Mode (`1080×1920`, `Quality = 2`): bật/tắt Safety Net ở L20 (`"Safety Net (-1)"` + toast `"Safety Net off"` gọn dưới thanh `%` + `85%`), mở PreLevel L18/L20 (`"Safety Net"` / `"Safety Net · Lv.19"` `ov = 0`), mở thẻ thua L18 với `pct = 0.46f` / `0.849f` (thanh % và `"Reached N%"` khớp 100 %), chụp bằng chứng vào `unity/mac-shots/u202/`, chạy hồi quy `iap.cs` + `uxtour.cs`.
  3. Cập nhật `QUEUE.md`, `handoff.md`, `DAILY.md` cho trọn bộ 3 mã (`U-120a` v3, `U-120b` v4, `U-202`). Hàng đợi tiếp theo: `U-128`, rồi `U-201` sau khi Khai chọn `U-120a`.


---

# notes-gemini — cập nhật sau lượt GO build 2026-12-29 19:15 (`U-232` + `U-234`)
- Đã hoàn tất 2 việc `ready` M7 iOS 1.0 (0 đổi gameplay/vật lý/giá/luật/SKU):
  1. **`U-232` (`bb9c4d72`):** thêm `Resources.Load<Shader>("Shaders/...")` + fallback `Sprites/Default` cho 5 chỗ `Shader.Find` (`CityBackdrop.cs:212,229,250,285`, `Fx.cs:2158` + phòng vệ `:337,1260`) & xoá 3 PNG thừa (`card-keep-hospital-cracked`, `card-keep-school-cracked`, `ui-badge-ring-empty` + `.meta`). Kiểm Unity: `15/15` shader sạch, `deletedNull=3/3`, Play Mode `7/7` material shader đúng.
  2. **`U-234` (`Screens.cs`):** gói bán dùng `Iap.ItemsLine` ghi tên từng món (`PackItemsLine` + `Booster Bundle`), `Settings` đưa `Privacy/Support` lên trên & đổi `Reset Progress` thành chữ nhỏ cuối thẻ `200×44 pt` không khung đỏ + thêm câu cảnh báo mất hàng đã mua trong `ConfirmRestart`, kéo thẻ `100,000` full-width bỏ `coinPad`.
- Kiểm hồi quy: `bench/iap.cs` **`OK 372, save same: True`**, đo layout `1320×2868` & `1080×1920` với `"1.234.000 ₫"` `0` đè/tràn/cắt (`mac-shots/u234/01..10.jpg`), chạy lại `u229shots.cs` **`DONE` (`15/15` ảnh `u229-iap/`)**, `m6gate.py` exit `0`, Console `0` lỗi, đã thoát Play Mode.
