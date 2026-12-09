# Polish kiến trúc màn đã chốt 1–5 (Khai 08/12) · Level Art Design

Yêu cầu của Khai: polish lại design các màn đã chốt. Cấu trúc toà nhà (khối) không đổi; chỉ đổi bề ngoài của chính toà nhà: màu, bỏ chi tiết thừa, thêm chi tiết kể câu chuyện kiến trúc. Không đụng đồ vật xung quanh.
Màn đã chốt: 1–5 trên main (commit `81961e3`, "Level 1-5 for main (Khai 05/12)"): Twin Mills, Pit Head, Market Hall, Lighthouse, Red Barn.

## Cách làm (không đổi vật lý)
- Bước build mới `lvart` (`src/main/lvart.js` + `lvart-patch.js`), chạy cuối cùng. `?lvart=0` tắt để so trước/sau.
- Sau khi `buildScene` dựng xong một màn có tên trong danh sách, lớp này chỉ làm 3 việc:
  - đổi màu hiển thị của khối (`b.tint`, chỉ để vẽ);
  - đổi màu, bỏ hoặc thêm mảnh trang trí `L6_KD` (`l6KdAdd`) gắn trên khối có sẵn;
  - không thêm, bớt, dời khối nào; không đổi key, hp, liên kết, luật.
- **Kiểm tra:** dấu cấu trúc lúc dựng (id, key, hp, vị trí, kích thước của mọi khối) và vị trí sau 4 s đứng yên của **cả 58 màn**, trước và sau: **0/58 khác** (`fingerprint-58.json`).

## Vòng 2 (Khai 09/12: vòng 1 "tô theo hướng rất trẻ con, không mang tính kiến trúc")
- Bỏ màu kẹo của vòng 1 (trắng ngà, vàng bơ, hồng cam). Nguyên tắc mới: **màu đúng vật liệu, bảng màu tiết chế; tương phản đến từ chi tiết sơn của công trình thật**, không từ màu tươi.
- **Màn 1:** cối xay kiểu smock mill quét hắc ín (thân ván đen nâu hai tông sát nhau), gờ tầng + mũ + khung cánh sơn trắng, vải cánh màu vải bố, cửa xanh rêu, giàn chân gỗ mộc.
- **Màn 3:** khung gỗ sồi gần đen; tường chèn vôi màu trầm theo cặp (vôi trắng · vôi vàng đất · vôi hồng đất); mái hiên sạp màu đỏ sẫm. Mái ngói dãy nhà chưa đổi được: màu mái không lấy từ tint, cần tìm nguồn.
- Màn 2/4/5: giữ cabin (gỗ súc màu thật, mái sẫm, ống khói đá). Toà chính chưa đổi, chờ Khai duyệt hướng vòng 2.
- Kiểm cấu trúc lại: 0/58 khác.

## Vòng 1 (đã thay) (ảnh `lvN-before-after.jpg`: trái trước, phải sau)
| Màn | Vấn đề | Sửa |
|---|---|---|
| 1 Twin Mills | Thân cối xay màu be trùng màu bãi cát nên toà chìm vào nền; ván hai tông be sọc ngang trông như hộp xếp | Thân ván quét vôi trắng ngà, hai tông sát nhau; trụ và đai tầng màu gỗ hắc ín đậm; khung cánh quạt đỏ sẫm; cối B cửa xanh lá để cặp song sinh khác nhau một chút |
| 2 Pit Head | Tháp giếng và hai kho quặng đã kể đủ chuyện; hai nhà gỗ phía trước có mái cùng màu tường, sọc gỗ sáng/tối gắt, trông như cái thùng | Gỗ súc hai tông ấm gần nhau; mái ván lợp nâu sẫm; thêm ống khói đá (nhà người gác mỏ có lò sưởi) |
| 3 Market Hall | 6 dãy nhà khung gỗ giống hệt nhau | Màu tường chèn theo cặp đối xứng từ trước ra sau: vàng bơ · hồng cam · kem; khung gỗ đậm hơn một bậc để nhà khung gỗ đọc được ở cỡ điện thoại |
| 4 Lighthouse | Nhà gỗ phía trước như màn 2 | Như màn 2 |
| 5 Red Barn | Nhà gỗ phía trước như màn 2 | Như màn 2 |

## Chưa làm, cần Khai chọn
- **Đồ công trường trên bãi** (gạch block, pallet gạch, đống cát, cọc giao thông ở màn 1 và 4): đây là sprite chung của mọi màn trong game gốc (`?lap`, tấm Figma props đã duyệt), không thuộc toà nhà nên lần này không đụng. Nếu Khai muốn bỏ thì là việc của Art.
- **Cánh quạt màn 1:** vải đã gần trắng, trông be là do bị bóng đổ. Muốn sáng hơn thì phải đổi ánh sáng, cũng là việc của Art.
- **Bước sau, nếu Khai đồng ý hướng này:** thêm chi tiết riêng cho toà chính:
  - mái cối xay có viền và đầu chóp;
  - tháp đồng hồ màn 3 có gờ và mái hiên tầng chuông;
  - nhà kho màn 5 có máng và ròng rọc cửa cỏ khô.
