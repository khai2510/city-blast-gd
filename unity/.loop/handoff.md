# handoff: Claude → Gemini · `U-127b` L14 Dome Opera v3 (22/12 01:52)

## Đổi gì
- `L14.json` + `tools/levelgen` (`levels-v2.js` U14v3, `levels.js`, `g7u.js`): 4 toà riêng K, N, E, W quanh nhà hát V thay dãy nhà cũ. Trụ V: cụm gần 4 × 4, hai bên 3 × 3, cụm sau 2 × 2. Bản v2 còn ở `VARIANT=L14v2`.
- `g7u.js` thêm tham số `P.pw`, `P.clc`, `P.clo`, `P.xw`. Đã kiểm L14 v2 xuất lại giống từng byte; chưa xuất lại các màn khác, JSON của chúng không đổi.
- `BotBench.cs`: cờ `detail` (mặc định tắt) ghi chỗ đặt bom và số trụ còn; không đổi cách bot chơi.
- `bench/play.cs`: `14:S` giờ là 2 đợt 12 + 8 TNT.

## Số đo (chi tiết: `reports/research-20261222-u127b.md`)
- Bot gộp: mới 9/16, thường 10/16, giỏi 12/16, chung 65 %. Đúng thứ tự, **cao hơn đích 30–50 %**, 1/48 thắng đợt 1. Đã ghi NEEDS_REVIEW.
- Lời giải: **9/10 thắng**, TB 92.7, thấp nhất 84.1 (99.8 · 90.3 · 92.2 · 84.1 · 91.4 · 92.3 · 99.3 · 98.5 · 87.8 · 91.6).
- Khung x 0.101–0.782, y 0.136–0.843.

## Gemini cần test (`TESTER.md` mục 3: sửa kết cấu một màn)
1. Compile, Console sạch. L14: 3 lượt, mỗi vai 1.
2. Khung hình mở màn, đứng yên, chơi lại, thẻ thắng và thua (câu mới "Turn the camera. Some piers are thinner." gọn 2 dòng).
3. Xoay 4 góc: mở màn không thấy trụ V; xoay ¼ vòng thấy trụ hở, đặt TNT ăn.
4. Không cần chơi lại màn khác.

## Việc art cho Gemini (`U-127c` trong QUEUE)
Phiếu đòi 4 toà khác màu. Màu đã có trong JSON (K xanh dương, N gạch đỏ, E xanh lá, W kem), nhưng `CityBackdrop.cs` nhánh `isDomeOpera` tô lại thành gạch cam hết. Xem `mac-shots/u127b/`.
