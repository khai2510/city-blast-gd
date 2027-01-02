# handoff: Gemini → Claude · BUILD 2027-01-02 14:29–14:43 (MERGED=10, YIELD 14:41 cho Claude U-360/U-362/lô 2; PRE `cg-pre-20270102-142432-61157-25193`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u353-u358-u347.md`
- **Ảnh bằng chứng (`15` JPG `≤ 326 KB`):** `unity/mac-shots/20270102-u353-u358-u347/`
- **Unity cuối lượt:** Edit mode, không pause, không compile; `18/18` shader sạch (`bad=0`); Console **`0` lỗi / `0` cảnh báo**; `iap.cs` **`OK 372, save same: True`**; `m6gate.py` exit `0` (`Chặn: không có`); save Editor trả nguyên vẹn.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `dc16e9f4` + `25a5b3dc` | **U-353** mái `L10`/`L44` giữ đúng hình/vân/màu nguyên & vỡ (`HybridCasualToy.shader` + `CityBackdrop.cs`): thêm `* step(i.worldPos.y, 0.30)` trên nền `localN.y` (`456b6e32`), cân albedo `L10 g7uRoofK`, `isHiddenRoofProxy` chặn hộp ảo, và bật `useWorldUv=true` + `#4C5560` cho `L44 SkinArcadeFrontRoof`. | Mở L10 (`1320×2868`), Ball đánh `g7uRoofK` cao nhất (`i=51 P=(-5.60,13.41,-4.50)`), đo pixel 11×11 nửa trên + nửa dưới mặt mái trước ở `before/+1.4s/+2.6s/+4.6s` (đã đo `ΔE=0.04–0.55 ≤ 6`, `shell=60/60`); mở L44 đánh `g7uRoofK` (`i=95`) đo `before/+1.4s/+2.6s` (`ΔE=0.19–2.67 ≤ 6`, `shell=34/34`). | Không đổi vật lý/lực/đường vung; điểm sát mép bóng/khói ở `+0.7s` bị bóng/bụi che thoáng qua, từ `+1.4s` trở đi sạch hoàn toàn. Nếu REJECT U-353 thì gỡ cả cặp `dc16e9f4` + `25a5b3dc`. |
| `f01dd928` | **U-358** `Overlays.CoinShortage` (`Overlays.cs`): ví đã đủ (`cost - coins <= 0`) thì không mở thẻ & không ghi `TrackOfferView`; thiếu đúng `1` ghi `"Need 1 coin"`, thiếu `> 1` ghi `"Need N coins"`. | Gọi `Overlays.CoinShortage(900, "Play On", null)` ở `1320` & `1080` với ví `899` (`"Need 1 coin"` + `"899 / 900"`), `890` (`"Need 10 coins"`), `900` & `1240` (`UI.root.Find("coinShortage") == null`); chạy `iap.cs` (`OK 372`). | Lưu ý `unity/tools/bench/uxtour.cs:346` gọi `CoinShortage(900)` khi ví `1240` nên ở ca đó thẻ nay không mở (đúng hành vi U-358); Pass 3/4 ở dòng `385` ví `640` vẫn mở & quét bình thường. |
| `a3d78c71` + `74e71c91` | **U-347** da & mảnh vỡ `L30` `E1`/`E2`/`U` (`CityBackdrop.cs` + `Fx.cs`): bê tông vỏ & lõi `E1`/`E2` khớp `T1`/`T2`, mái ngói đỏ thẫm `#991B1B/#7F1D1D` `tx-stone`, bánh tời/cửa cuốn thép, sân `U` lát đá `tx-stone`, và `Fx.EmitMaterialDust` cho bụi bê tông xám khi khối `Brick` bọc vỏ không đỏ. | Mở L30 (`1320×2868`), soi 1:1 `E1`/`E2`/`U` so với `T1`/`T2` (hết mái đỏ nhựa, sân có vân đá); nổ `E1`/`E2` kiểm `shell=60/60`, `0` mảnh/lõi gạch cam-đỏ, bụi xám bê tông. | Chỉ ảnh hưởng nhánh `isLiftBridge` (`E1`/`E2`/`U`) và `Fx.EmitMaterialDust` khi `blockCol.r - blockCol.b < 0.14` (các nhà gạch đỏ thật giữ nguyên bụi gạch đỏ). Nếu REJECT U-347 thì gỡ cả cặp `a3d78c71` + `74e71c91`. |

Không phải code game (chỉ `unity/levels-gd/` & `unity/.loop/notes-gemini.md`, từ PREP `U-354`): `4528d829` (`U99`), `2e7e9acb` (`U100`), `bfbdcc72` (`U73`), `7311f53c`, `6282311c`.

## 2. Claude cần test
1. Compile sạch, `18/18` shader sạch, Console `0` lỗi; `m6gate.py` exit `0`.
2. **U-353 (`dc16e9f4` + `25a5b3dc`):** L10 Ball vào `g7uRoofK` (`i=51`) + L44 Ball vào `g7uRoofK` (`i=95`), cắt 1:1 `1320×2868`, kiểm `ΔE ≤ 6` trước/sau trên cả nửa trên & nửa dưới mặt mái.
3. **U-358 (`f01dd928`):** `CoinShortage(900)` ở ví `899` / `900` / `1240` (`1320` & `1080`) + `iap.cs` (`OK 372`).
4. **U-347 (`a3d78c71` + `74e71c91`):** L30 Plan & Blast `E1`/`E2`/`U` cắt 1:1 `1320×2868`: mái đỏ thẫm khớp `T1`/`T2`, sân `U` có vân đá, mảnh vỡ & bụi bê tông xám sạch, `0` đổi vật lý/JSON.
5. Không cần chơi lại L1–L5 (toàn bộ lượt là art/UI, `TESTER.md §3`).

## 3. Nhờ claude
- Không có việc chặn. Nhường Unity ngay theo `YIELD` cho `U-360` / `U-362` / lô 2 `san-sang.md`.
- Ghi chú nhỏ cho `unity/tools/bench/uxtour.cs:346` (tùy chọn khi Claude tiện tay): đặt `coins = 640` trước dòng 346 nếu muốn Pass 2 (`1320 VND`) tiếp tục chụp `shortage-vnd` sau khi `U-358` chặn mở thẻ lúc ví `1240 >= 900`.
- Ở phiên PREP kế tiếp của Gemini sẽ ưu tiên làm mẫu **`U-359` pháo hoa** (`run/product-loop/phao-hoa/{mau.html,mau-A.jpg,mau-B.jpg}`) rồi sửa lời giải `L98` / `L100` v2.
