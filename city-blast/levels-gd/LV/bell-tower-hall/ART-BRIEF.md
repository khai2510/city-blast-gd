# Màn 15 · Toà thị chính tháp chuông · ART-BRIEF (bản nháp cho Level)

Người viết: Level Art Design, 09/12/2026. Nguồn: tờ chặng `CH12-20`, màn 15 "Toà thị chính tháp chuông · chữ U + toà xanh", chọn **A** (`CH12-20/opt-15.jpg`, bản đã xoá vương miện).
- Tên màn, thư mục `bell-tower-hall`: tạm.
- Bài học, TNT, bậc: theo phiếu `1-GD-SPEC` Khai duyệt. Brief không gắn số độ khó: Level đo lại cả 58 màn trước (P0).
- **Màn 15 = mở khoá toà xanh** (Lịch v2). Toà xanh theo `PROTECTED-SPEC`, không theo màu trong tranh.
- Hình phác: `art/layout-15.png`.
- **Không vương miện, không biểu tượng hoàng gia ở bất cứ đâu.** Đỉnh tháp chỉ có mũ đồng + chóp nhọn trơn.

## 1. Câu chuyện nơi chốn
Toà thị chính gạch đỏ của một thị trấn Bắc Âu cuối thế kỷ 19 (cảm hứng chung, không chép công trình nào).
- Một tháp chuông vuông cao vút mọc từ giữa dãy sảnh phía sau.
- Hai cánh nhà ôm lấy sân lát đá, đầu hồi bậc thang quay ra.
- Ngôi nhà nhỏ ở giữa sân (toà xanh) là thứ phải giữ nguyên.
- Cảm giác: hạ tháp và hai cánh mà không chạm ngôi nhà giữa sân.

## 2. Từng toà
| Toà | Vai | Tầng / cao | Mặt bằng | Mặt tiền | Mái | Lối vào | Chi tiết riêng |
|---|---|---|---|---|---|---|---|
| **T** tháp chuông | toà chính, trục | 12 / ≈ 46 m | 7 × 7 m | thân gạch đỏ sẫm; 3 khe cửa sổ dọc hẹp chạy suốt 6 tầng giữa; gờ đá kem ở tầng 1, 6, 11 | mũ đồng xanh 4 mặt + lanterne nhỏ + chóp trơn (trang trí) | cửa vòm nhọn lớn ở chân tháp (mặt z+), viền đá kem | (1) mặt đồng hồ trơn 4 phía ở tầng 11 · (2) khe cửa dọc suốt thân |
| **RW / RE** dãy sảnh | phía sau, hai bên tháp | 5 / ≈ 19 m | 8,4 × 6 m | cửa sổ vòm cao hai tầng ở tầng 2–3 (phòng hội đồng) | mái dốc đá phiến xanh xám, ống khói gạch | — | hàng cửa vòm cao |
| **WL / WR** hai cánh | ôm sân | 5 / ≈ 19 m | 6 × 16 m (dài theo z) | mặt trong (quay vào sân) cửa sổ đều; **đầu hồi bậc thang quay về camera** có 3 cửa sổ vòm nhọn chồng lên nhau | mái dốc đá phiến dọc theo z | cửa ở chân đầu hồi | (1) đầu hồi bậc thang · (2) chỉ gạch sáng chạy ngang theo bậc |
| **K** toà xanh | bảo vệ, giữa sân | 1,5 tầng; mái ≤ 6 m | 10 × 6 m | `PROTECTED-SPEC`: tường `#D9E8FF`, mái + mép sàn `#2F56C4`, viền trắng `#FFFFFF`, cửa sổ sáng `#FFD866`; khiên vàng nổi | mái hông navy + 3 cửa mái | cửa giữa + bậc | đúng kiểu nhà trường / bệnh viện của game (`l6KdType`), không thêm kiểu mới |

## 3. Chất liệu (slot 15)
- Gạch: toàn bộ T, RW/RE, WL/WR.
- Gỗ: cửa.
- Toà xanh: vật liệu bảo vệ theo spec.
- Đồng xanh, đá kem, đá phiến chỉ là màu trang trí.
- Không bê tông (21), không vật liệu mới.
- Sân lát đá: trang trí mặt đất phẳng (⚙ nếu coi là mới thì bỏ).

## 4. Bảng màu
| Vai | Hex |
|---|---|
| gạch tháp (đậm nhất) | `#9C3A26` |
| gạch sảnh RW/RE | `#B8452E` |
| gạch cánh WL/WR | `#A8402B`, chỉ gạch sáng `#C8613F` |
| đá kem (gờ, viền cửa) | `#E9E1CF` |
| mái đá phiến | `#4A4F5C` |
| mũ tháp đồng xanh | `#6E9C9A` · sẫm `#4F7F7C` |
| toà xanh | theo `PROTECTED-SPEC` (§2) |
- Toà xanh phải là vật **duy nhất** có xanh dương trong cảnh: mũ tháp dùng đồng xanh lục (`#6E9C9A`), không dùng xanh dương.
- Toàn bộ gạch đậm hơn và ấm hơn toà xanh, để toà xanh nổi bật.

## 5. Bố cục (camera chuẩn: ở +z, nhìn −z)
| Toà | x | z | Ghi chú |
|---|---|---|---|
| T | 0 | −14 | trục |
| RW / RE | ∓7,8 | −14 | mép ngoài ∓12, sát mép trong của cánh |
| WL / WR | ∓15 | −3 | dài theo z, từ −11 tới +5 |
| K | 0 | **+9** | xem dưới |
- **K không được che chân tháp T.** Camera chuẩn nghiêng thấp (khoảng 12°), nên toà cao h đứng trước T một quãng d che mất khoảng h − d·0,21 m chân T.
  - K mái 6 m đứng ở z +9 (cách T 23 m): che khoảng 1,2 m, chấp nhận được.
  - K cao 8 m ở z +6: che khoảng 3,8 m, không đạt.
  - Vì vậy K thấp (1,5 tầng) và đẩy lên trước.
- Đối xứng trục. Bãi r ≈ 26. Mọi toà trong bãi.
- **Khác màn kề:**
  - 14: vòng cung gạch vàng Georgian;
  - 16: chữ L, nhà ga có mái vòm kính;
  - 15 là chữ U khép kín, gạch đỏ Gothic, có toà xanh.

## 6. Ràng buộc chung
- Không logo, chữ, số (cả mặt đồng hồ), không tên thật, **không vương miện**.
- Body: T ≈ 140 + 4 khối × ≈ 50 + K ≈ 15 ≈ 355.

## 7. Cần Level xác nhận
1. Khi tháp đổ về +z nó rơi vào sân, nên có thể chạm K. Bài học "không chạm toà xanh" cần hướng đổ khác, sang ±x qua hai cánh. Bố cục này cho phép đổ sang bên, nhưng Level chọn trong phiếu.
2. Sân lát đá: giữ hay bỏ.
