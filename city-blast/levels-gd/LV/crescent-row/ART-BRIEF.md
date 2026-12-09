# Màn 14 · Dãy nhà vòng cung · ART-BRIEF (bản nháp cho Level)

Người viết: Level Art Design, 09/12/2026. Nguồn: tờ chặng `CH12-20/CH12-20-sheet.jpg`, màn 14 "Dãy nhà vành trăng · vòng cung", chọn **B** (`CH12-20/opt-14.jpg`).
- Tên màn, thư mục `crescent-row`: tạm.
- Bài học, TNT, bậc: theo phiếu `1-GD-SPEC` Khai duyệt. Brief không gắn số độ khó: Level đo lại cả 58 màn trước (P0).
- Level giữ quyền đổi kết cấu nếu làm trượt cổng.
- Hình phác: `art/layout-14.png` (nguồn `.svg`).

## 1. Câu chuyện nơi chốn
Một dãy nhà phố Georgian xây thành vòng cung quanh bãi cỏ bầu dục (lấy cảm hứng chung từ các "crescent" thế kỷ 18–19, không chép công trình nào, không tên thật).
- Giữa vòng cung: một toà chính có portico 4 cột, trên cùng là tháp đồng hồ mái vòm nhỏ.
- Cảm giác: trật tự, đối xứng, sang. Hạ tháp ở giữa rồi cả vòng cung đổ theo.

## 2. Hai ràng buộc kỹ thuật (quyết định hình khối)
1. **Engine chỉ có khối vuông theo trục**, không xoay được. Vòng cung làm bằng **các khối giật cấp**: khối càng xa trục càng tiến về phía camera. Hình phác vẽ đúng kiểu này.
2. **Toà cao nhất ≥ 45 m** (chặng gạch, tính khối thật). Trong hình B tháp đồng hồ chỉ cao hơn mái một ít. Ở đây toà chính T phải là **tháp 12 tầng ≈ 45 m**: 5 tầng dưới là portico + mặt đá, phần trên là thân tháp vuông thon, rồi tầng đồng hồ. Vòm + đèn lồng là trang trí, không tính chiều cao.

## 3. Từng toà
| Toà | Vai | Tầng / cao | Mặt bằng | Mặt tiền | Mái | Lối vào | Chi tiết riêng |
|---|---|---|---|---|---|---|---|
| **T** | toà chính, trục | 12 / ≈ 45 m | 8 × 8 m | tầng 1–5: đá kem, 4 cột lớn suốt 3 tầng + trán tường tam giác; tầng 6–11: thân gạch vàng, cửa sổ cao có khung đá; tầng 12: mặt đồng hồ 4 phía (mặt trơn, không số) | vòm đá phiến + đèn lồng trắng (trang trí) | cửa vòm giữa portico + bậc đá | (1) portico 4 cột + trán tường · (2) tầng đồng hồ + vòm |
| **W1 / E1** | vòng trong | 6 / ≈ 23 m | 6 × 7 m | tầng trệt đá kem trát rãnh ngang; tầng 2–5 gạch vàng, cửa sổ ô kính nhỏ khung trắng; ban công sắt tầng 2 | mansard đá phiến + 2 cửa mái + ống khói gạch đỏ | cửa đen + vòm quạt kính trên cửa | (1) ban công sắt tầng 2 · (2) ống khói đỏ trên mái |
| **W2 / E2** | vòng giữa | 6 / ≈ 23 m | 7,5 × 7 m | như W1, gạch vàng sẫm hơn một bậc | mansard + 3 cửa mái | 2 cửa | trụ ốp kem ở góc |
| **W3 / E3** | đầu vòng cung | 5 / ≈ 19 m | 3,2 × 7 m | đầu hồi kết thúc vòng cung: mặt bên quay về camera có cửa sổ vòm | mansard | — | cửa sổ vòm lớn ở mặt bên |

## 4. Chất liệu (Lịch v2, slot 14)
- Gạch: toàn bộ tường và trụ, màu vàng da bò.
- Gỗ: cửa, cửa mái, hiên nhỏ.
- Đá kem: tầng trệt, portico, tháp; chỉ là màu trang trí trên khối gạch, không phải vật liệu mới.
- Không bê tông (21), không toà xanh (15), không vật liệu mới.
- Bãi cỏ bầu dục và lối đi: trang trí mặt đất phẳng (⚙ nếu Lead/Khai coi là mới thì bỏ; đường lát cát của bãi đã có sẵn).

## 5. Bảng màu
| Vai | Hex |
|---|---|
| gạch vàng (W1/E1, thân T) | `#D2A86E` |
| gạch vàng sẫm (W2/E2/W3/E3) | `#C99B60` |
| đá kem (portico, tầng trệt, gờ) | `#E9E1CF` · bóng `#CFC6B3` |
| mái đá phiến | `#4F5A68` · sẫm `#3B4450` |
| ống khói | gạch đỏ `#A0503A` |
| cửa / ban công | đen `#2B2F36` |
| kính | `#3B4A66`, sáng `#FFD27A` 15 % |
| vòm tháp | đá phiến `#5B6470` + đèn lồng `#F3EEE4` |
Không dùng xanh dương (toà được bảo vệ mở ở màn 15) và không dùng tím.

## 6. Bố cục (camera chuẩn: ở +z, nhìn −z)
| Toà | x | z |
|---|---|---|
| T | 0 | −14 |
| W1 / E1 | ∓7,5 | −11,5 |
| W2 / E2 | ∓14,2 | −6,5 |
| W3 / E3 | ∓19,5 | +0,5 |
- Mép các khối liền nhau theo x, không chồng: chân không che nhau. Khối xa trục thì gần camera hơn.
- Đối xứng trục. Bãi r ≈ 26.
- **Khác màn kề:**
  - 13: trục + kênh, gạch đỏ Gothic;
  - 15: chữ U vuông góc + toà xanh, gạch đỏ;
  - 14 là vòng cung giật cấp, gạch vàng, Georgian.
- Thân tháp T rộng 8 m: đổ về phía trước nó quét W1/E1 (cách 3,5 m), nên có dây chuyền.

## 7. Ràng buộc chung
- Không logo, chữ, số (cả mặt đồng hồ), không tên thật.
- Body: T ≈ 150 + 6 khối × ≈ 45 ≈ 420 (gần 450). Nếu vượt thì bỏ W3/E3 trước.

## 8. Cần Level xác nhận
1. Thứ tự dựng lại chặng: 14 có làm ngay sau 13 không.
2. T 12 tầng 45 m vẫn ổn với bài học trong phiếu.
3. Bãi cỏ bầu dục: giữ hay bỏ.
