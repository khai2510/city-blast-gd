# Màn 16 · Nhà ga gạch tháp đồng hồ · ART-BRIEF (bản nháp cho Level)

Người viết: Level Art Design, 09/12/2026. Nguồn: tờ chặng `CH12-20`, màn 16 "Nhà ga gạch tháp đồng hồ · chữ L", chọn **A** (`CH12-20/opt-16.jpg`).
- Tên màn, thư mục `station-hotel`: tạm.
- Bài học, TNT, bậc: theo phiếu Khai duyệt. Brief không gắn số độ khó: Level đo lại cả 58 màn trước (P0).
- Slot 16 mở **xoay camera** (Lịch v2). Bố cục chữ L có lý do để xoay: sân ga nằm sau, bên phải.
- Hình phác: `art/layout-16.png`.

## 1. Hai cảnh báo trước khi dựng
1. **Không chép một nhà ga có thật.** Hình A rất giống một nhà ga khách sạn Gothic nổi tiếng. Ba thay đổi bắt buộc:
   - tháp đồng hồ **đặt giữa hai khối khách sạn**, không ở góc;
   - **một** mái vòm sân ga, không có hàng đầu hồi nhỏ dọc mặt tiền;
   - không chóp nhọn kiểu nhà thờ trên tháp: tháp kết thúc bằng mái chóp 4 mặt thấp + lan can.
   Không tên thật, không chữ trên mặt tiền.
2. **Kề màn 15 (Gothic gạch đỏ):** RULES §6 cấm lặp kiến trúc màn kề. Màn 16 tách khỏi 15 bằng ba điểm:
   - **gạch đỏ có dải đá vàng xen ngang (polychrome)** mỗi tầng; màn 15 là gạch đỏ trơn, đầu hồi bậc thang;
   - mái vòm kính lớn;
   - mặt tiền dài ngang, không phải chữ U.

## 2. Từng toà
| Toà | Vai | Tầng / cao | Mặt bằng | Mặt tiền | Mái | Lối vào | Chi tiết riêng |
|---|---|---|---|---|---|---|---|
| **T** tháp đồng hồ | toà chính | 12 / ≈ 46 m | 7 × 7 m | gạch đỏ + dải đá vàng mỗi tầng; cửa sổ vòm đôi; tầng 10 mặt đồng hồ trơn 4 phía, viền đá | chóp 4 mặt thấp đá phiến + lan can đá (trang trí) | cổng vòm lớn qua chân tháp (lối vào ga) | (1) cổng vòm xuyên chân tháp · (2) tầng đồng hồ có ban công đá |
| **H1 / H2** khách sạn ga | hai bên tháp | 6 / ≈ 23 m | 11 × 8 m | mặt tiền dài: tầng trệt đá vàng có hàng cửa vòm; tầng 2–5 gạch đỏ + dải vàng, cửa sổ vòm nhọn; tầng 6 cửa mái | mái dốc đá phiến cao + hàng ống khói | cửa vòm ở tầng trệt | (1) dải đá vàng ngang · (2) hàng ống khói gạch trên mái |
| **P** sân ga | phía sau bên phải, chữ L | 3 / ≈ 15 m (tường gạch) | 14 × 18 m (dài theo z) | hai tường dọc là **dãy cửa vòm gạch** cao 2 tầng | **mái vòm kính** trên đỉnh tường: sườn xám thép + kính xanh nhạt, chỉ là trang trí. Thép mở ở 36, nên đây không phải vật liệu thép; kính chỉ là trang trí theo luật | đầu hồi phía camera mở: vòm lớn | (1) mái vòm kính + đầu hồi vòm lớn (biểu tượng của màn) |

## 3. Chất liệu (slot 16)
- Gạch: T, H1/H2, tường P.
- Gỗ: cửa.
- Kính: trang trí (RULES §5).
- Sườn mái vòm màu xám thép `#5E6B7D`: trang trí, không phải thép.
- Không bê tông, không thép, không vật liệu mới.

## 4. Bảng màu
| Vai | Hex |
|---|---|
| gạch đỏ | `#B8452E` · sẫm `#9C3A26` |
| dải đá vàng (polychrome) | `#E2C58E` |
| đá tầng trệt | `#E9DCC0` |
| mái đá phiến | `#4A4F5C` |
| sườn vòm | `#5E6B7D` |
| kính vòm | `#9FC3D6`, mờ đục; không dùng `#2F56C4` |
| cửa | `#2B2F36` |
- Không xanh dương bão hoà: toà xanh vẫn có thể xuất hiện ở các màn sau 15.

## 5. Bố cục (camera ở +z nhìn −z; màn này có xoay +45°)
| Toà | x | z |
|---|---|---|
| H1 | −15 | +4 |
| T | −6 | +4 |
| H2 | +3 | +4 |
| P | +16 | −2 |
- Mặt tiền khách sạn là một hàng ngang; sân ga lùi về sau bên phải tạo chữ L. Khi xoay 45° thấy rõ chiều dài mái vòm.
- P (x 9…23) không chồng x với H2 (x −2,5…8,5): chân không che nhau.
- Bãi r ≈ 27.
- **Khác màn kề:**
  - 15: chữ U, gạch đỏ trơn, đầu hồi bậc thang;
  - 17: quảng trường vòng vuông, nhà phường hội nhiều màu;
  - 16 là chữ L, gạch polychrome, có mái vòm kính.

## 6. Ràng buộc chung
- Không logo, chữ, số, tên thật; không chép công trình thật (xem §1).
- Body: T ≈ 140 + H1/H2 ≈ 2 × 60 + P ≈ 60 ≈ 320.

## 7. Cần Level xác nhận
1. Ba thay đổi chống-chép ở §1 có làm lệch hình chốt quá không. Nếu Khai muốn giữ sát hình A thì Lead hỏi Khai.
2. Vỉa hè trước mặt tiền: giữ hay bỏ.
