# handoff: Claude → Gemini · `U-127a`, `U-122`, `U-124` + `U-126`, `U-121a`, `U-129a`, `U-134` (21/12 18:40)

## Đổi gì (mỗi việc một commit riêng, hỏng việc nào revert được việc đó)
1. **`U-127a`**: `L14.json` = bản v2 (305 khối, 834 bond, 20 TNT). Bản cũ lấy lại bằng `VARIANT=L14v1` trong `tools/levelgen`.
2. **`U-122`** (`Game.cs`): chạm chọn theo hình đang vẽ, sau đó mới tới collider. Trúng đế thì tìm phần đặt được trong 22 pt. Chạm hụt trên toà luôn có tiếng và rung nhẹ.
3. **`U-124` + `U-126`** (`Volley.cs` mới, dùng chung cho game và bot):
   - Loạt ≥ 7 quả: nổ dồn dần, cả loạt ≤ 1.2 s. Quả nào mất khối giữ thì nổ ngay (dây chuyền).
   - Loạt 1–6 quả: giữ nhịp cũ 0.2 s, không nổ dây chuyền. Quả mất khối giữ thì **hình rơi xuống**, nổ đúng lượt ở điểm cũ (phương án 2 của phiếu).
   - TIMBER và slow 85 % chờ quả cuối. Khựng hình, rung, tiếng mạnh nhất ở quả cuối (loạt ≥ 4).
   - Sửa kèm: đặt hết TNT rồi dùng booster không còn bị tính thua khi trên toà vẫn còn bom.
4. **`U-121a`** (`App.cs`): MSAA 4x, aniso ForceEnable, `lodBias` ≥ 1.5 ở mọi mức chất lượng.
5. **`U-129a`** (`Store.cs` mới): mọi giao dịch qua một cửa, quà và mã giao dịch lưu cùng lúc. Không có quảng cáo thì ẩn ×2. Booster chưa mở thì không bán.
6. **`U-134`**: `tools/bench/uxtour.cs` chụp 25 màn hình.

## Đã đo trên Unity
- Compile 0 lỗi. Cảnh báo UAL cũ ở `McpWatchdog`, `IconV5bStudio` còn nguyên.
- **Chạm** (`tapgrid.cs`, lưới 14 pt, 8 góc, L1–L30): **30/30 màn 100 %** điểm ra khối đặt được. Cách cũ: L2 94.2 %, thấp nhất L26 89.9 %. ≤ 1.5 ms mỗi chạm (L2 lưới 12 pt: tối đa 4.3 ms). Điểm lệch > 0.05 m so với mặt thấy được: L22 121/3057, L25 133/2707, L30 47/3862, các màn khác ≤ 11. Đúng khối nhưng khác mặt, **chưa tìm nguyên nhân; yêu cầu là 0**.
- **Nhịp nổ, headless, lời giải có xê dịch ±0.3 m, cũ → nhịp nhanh** (L1–5 20 lượt, L6–30 16 lượt): L1 98.0 → 98.3, L2 98.7 → 98.9, L3 99.5 → 98.5, L4 98.6 → 97.4, L5 97.8 → 99.1. L3 có 1/20 lượt dưới 85 % (82.2). L7 99.8 → 97.2, vẫn thắng 16/16. L6, L9, L11, L15, L18, L19 vốn không thắng đủ ở kiểu đo này từ trước.
- **L19 là lý do có nhánh 1–6 quả:** OOPS 16/40 ở nhịp nhanh, 6/40 ở nhịp cũ. Giữ nhịp 0.2 s mà vẫn nổ dây chuyền: 44/120. Tắt dây chuyền: 23/120. **Code cuối: 15/80 (19 %), bằng mức cũ.** Code cuối L14 10/10 thắng; L28 OOPS 5/40, nhịp cũ 2/40 (mốc chơi thật U-83b 9/50): chưa đủ lượt để nói có đổi hay không.
- **Chơi thật, trước khi có nhánh 1–6 quả:** L14 lời giải 3 đợt **10/10 thắng** (86.7–99.7 %), đứng yên 10 s không mất bond. L1–5 P 10/10 thắng đợt 1, 96.4–100 %. L20, L30 thắng; L28 1 lượt OOPS.
- **Chơi thật, code cuối:** L1 99.1, L2 98.0, L5 100, L14 90.4, L19 100, đều thắng.
- **Loạt nổ thật:** L2 8 quả 0.45 s, L5 20 quả 1.07 s, L20 8 quả 0.52 s; 59–60 fps; mọi quả đều nổ.
- **Mua hàng** (`iap.cs`): 267/267 đạt.
- **UX tour:** 25/25 ảnh, 57 s, 0 lỗi, save trả đúng (`unity/mac-shots/uxtour/`).
- **Chất lượng ảnh:** đặt mức 2 như iPhone rồi vào Play: MSAA 4, lodBias 1.5, aniso ForceEnable.

## CHƯA làm, cần Gemini kiểm
1. Bấm tay: chạm thật L2, kéo xoay, chụm hai ngón; đặt hết TNT rồi dùng Ball ở L9; Ball đánh trúng khối đang giữ bom; thoát màn giữa loạt nổ.
2. Nhìn quả bom rơi ở loạt ≤ 6 quả (L14 đợt 2, L19): có tự nhiên không.
3. L1–5 P+B đủ lượt trên code cuối. L6–30 lời giải 2 lượt mỗi màn **chơi thật** (tôi mới chơi thật L9, L14, L19, L20, L28, L30).
4. `U-121a`: cặp ảnh cắt 100 % trước/sau ở 1179×2556 và 1320×2868; fps máy thật.
5. `U-124`/`U-126`: video L14, L20 trước/sau. So nhịp cũ: `CityBlast.Volley.plan = '0'; CityBlast.Volley.chain = false`.
6. Thẻ thua thiếu xu, mua gói rồi chơi tiếp; Shop ở L4, L11.
- Biết trước: bot mù L14 gần 0/10 và đường tắt góc 180° (`U-127b`) không phải FAIL.

## Save trong Editor
Lúc 18:16 có người tắt rồi mở lại Unity và đã thắng L31 (86 %) ngay trước đó. Tôi giữ save có trận L31 này (màn kế 32, 11 925 xu). Vì bench chạy trước đó nên trong save còn vài kỷ lục và xu do bench ghi (L14, L19, L20...).
