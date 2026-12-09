# Điểm yếu có NHÌN thấy ở 393 px không? · 7 màn "tường quá khó" (P1 của Level)

Level Art Design, 09/12/2026.
- **Chỉ ghi chú; game không đổi.** Level quyết định dựng gì.
- Build: ws-lvart (next 09/12), khung mở màn 393 × 852, `?dev=1`, camera chuẩn.
- Vòng hồng = khối lời giải lưu sẵn (`L.sol`) nhắm tới. Toạ độ chiếu bằng camera thật lúc chụp; vòng đặt ở tâm khối.
- Ảnh: `lvNN-weakpoint.png` trong thư mục này.

## Tóm tắt
| Màn | Câu bài học (`ftip`) | Thấy điểm yếu? | Lý do |
|---|---|---|---|
| 7 Grain Elevators (R) | Break two legs on one side | **Một nửa** | chân hàng silo trước thấy rõ; chân hàng sau (G…L) bị thân silo hàng trước che hoàn toàn |
| 28 Dome Works (H) | Outer sides only. Mind the barrels | **Không** | lời giải nhắm mặt **sau** (`A:z-`) của toà chính, nhìn từ trước không thấy; B:x+ / C:x- thấy được nhưng là mặt bên trong bóng |
| 30 Lift Bridge (SH) | Inner sides: they fall together | **Có, mờ** | trụ chân ở mặt trước hai tháp thấy được, nhưng cùng màu be với tường, không nổi |
| 33 Shell Hall (R) | Shed first. Then the piers | **Có (đúng ý)** | trụ của hall nằm sau nhà kho gỗ, đúng bài học "kho trước"; sau khi kho đổ thì thấy |
| 49 Long Legs (N) | Hit the legs | **Có** | chân cột dưới toà nhìn rõ trên nền cát. Màn chưa có lời giải lưu nên không khoanh |
| 50 Big Bow (SH) | Both fall outward: the whole outer row | **Một nửa** | hàng trụ ngoài trụ phải thấy (mặt bên, tối); trụ trái bị **toà xanh** đứng trước che một phần chân |
| 52 Twin Hoppers (N) | Drop each bin onto the house in front | **Không** | chân giàn của hai bin nằm sau hai nhà gạch phía trước; ở góc mở màn chỉ thấy mặt nhà |

## Sửa chỉ về nhìn (không đổi khối), theo từng màn
| Màn | Sửa 1 | Sửa 2 | Sửa bằng nhìn có đủ không |
|---|---|---|---|
| 7 | Chân giàn (wpost) hàng trước sơn **dải sọc vàng-đen** ở 1 m dưới (`#FFB400` / `#2B2140`, sọc đã có trong STYLE-GUIDE §5 cho "target"), để đọc là chỗ nổ | Mũ silo đang 5 màu (đỏ/vàng/xanh/xám/nâu) kéo mắt lên trên: về 2 tông trầm để mắt xuống chân | Không đủ cho hàng sau: cần Level (camera nghiêng hơn, hoặc so le hàng sau ra ngoài khe hàng trước) |
| 28 | Mặt sau không thấy: gợi ý xoay camera (đã mở từ 16). Mặt sau có thể có dải sọc vàng-đen nhìn thấy khi xoay | Trụ ngoài của B, C: màu đậm hơn tường (`#8E9196` → `#5E6B7D`) để tách khỏi khối | Không đủ: bài học cần mặt sau, nên Level quyết đổi hướng lời giải hoặc dạy xoay |
| 30 | Trụ chân mặt trong của hai tháp: màu bê tông đậm `#7D7468` khác tường be `#D9C8A8` | Bóng tiếp đất dưới khoảng hở giữa hai tháp (blob tối) để thấy chân đứng trên gì | **Đủ** |
| 33 | Không cần | — | Đã đúng |
| 49 | Chân cột: đổi từ xám nhạt sang xám đậm `#5E6B7D` để nổi trên cát | Bỏ thảm cỏ xanh dưới toà (nền xanh làm chân lẫn) | **Đủ** |
| 50 | Hàng trụ ngoài: dải sọc vàng-đen ở chân | Toà xanh trái: không đổi được bằng nhìn (che thật) | Không đủ cho trụ trái: cần Level dời toà xanh ra trước/ra ngoài ≥ 3 m |
| 52 | Không có gì để làm bằng nhìn: nhà che chân | — | Không đủ: cần Level hạ nhà phía trước (≤ 2 tầng) hoặc đặt lệch ra khỏi khung chân giàn |

## Đề xuất thứ tự cho Level
1. **52, 28:** điểm yếu không thấy. Đây có thể chính là lý do "quá khó". Sửa bố cục / hướng lời giải trước.
2. **7, 50:** thấy một nửa. Sửa bố cục nhỏ cho phần bị che, cộng dải sọc ở chân.
3. **30, 49:** chỉ cần sửa nhìn. Mình làm ngay trong `lvart` nếu Lead/Level đồng ý (một commit mỗi màn, PNG trước/sau, vật lý giống hệt).
