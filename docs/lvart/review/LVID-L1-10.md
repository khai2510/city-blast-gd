# Bản sắc hình ảnh L1–10 · `?lvid=1` (Lead 10/12, lane C: 23/30 thấy "na ná nhau")

Chỉ dùng cần gạt có sẵn: `applyTheme` (dải trời, sương, đèn bán cầu / đèn chính / đèn phụ = giờ trong ngày), màu nền đồng (`grass`) và màu bãi cát của lô (`lot`, nhân lên texture cát). Không vật mới, không đổi hình, vật lý giữ nguyên.

| Màn | Giờ / thời tiết | Nền lô | Ý (dressing sẵn có làm chữ ký) |
|---|---|---|---|
| L1 Twin Mills | trưa | cát vàng (giữ) | cối xay |
| L2 Pit Head | âm u | xỉ than xám | giàn mỏ, thùng quặng |
| L3 Market Hall | sáng sớm | đá lát ấm | tháp đồng hồ + chợ |
| L4 Lighthouse | biển trong, nắng gắt | cát cồn nhạt | ngọn hải đăng sọc |
| L5 Red Barn | chiều vàng | rơm | nhà kho đỏ + silo |
| L6 Seaside Pier | sương biển | cát ướt xám | cầu cảng + nước |
| L7 Grain Elevators | trưa | đất đồng cỏ vàng | hai cánh đỏ / xám (r2) |
| L8 Coaling Tower | âm u | đá dăm đường ray | tháp than + tháp nước |
| L9 Water Tower | sáng sớm | cỏ khô nhạt | bồn nước |
| L10 Fire Lookout | chiều vàng | lá thông nâu | tháp canh lửa |

Hai màn liền nhau không trùng giờ. Bảng `lvid-L1-10-contact-sheet.jpg`: hàng trên = hiện tại, hàng dưới = `?lvid=1`.

Nhận xét:
- Mạnh nhất: nền lô (L2, L8 xỉ tối; L5, L10 rơm / lá thông) + ánh chiều vàng (L5, L10) + âm u (L2, L6, L8).
- Yếu: trời gần như không đổi vì ảnh hậu cảnh thành phố che dải trời; L1 / L3 / L4 / L7 / L9 chỉ khác nhẹ.
- Muốn mạnh hơn nữa (cần Lead / Khai): dùng hậu cảnh của khu B / C (đã có) cho một số màn. Hiện `themeOf` gom 10 màn một khu (Owner duyệt), đổi là quyết định thiết kế.

## r2 (Lead 10/12: chỉ màu lô đọc được ở cỡ điện thoại)
- Thêm tông cánh đồng cỏ theo màn: cỏ gần lấy màu từ texture (shader thay `diffuseColor`), nên thêm một hệ số nhân sau đó (chỉ hiển thị). L2 xám-xanh tro, L3 xanh tươi, L4 xanh muối biển, L5 cỏ khô vàng, L6 xanh xám sương, L7 vàng đất, L8 xanh sẫm, L9 xanh non, L10 xanh thông tối; L1 giữ.
- `lvid-r2-L1-10-contact-sheet.jpg`: phần dưới khung (cỏ + lô) giờ khác rõ giữa các màn kề (rõ nhất 2 / 5 / 7 / 8 / 10).
- Hình dạng / mép lô: cần gạt có sẵn là `padK` (độ rộng bãi, D-blast-PAD); đổi là đổi khung camera / vùng rơi → không đụng.

## Mẫu hậu cảnh khu B / C cho Khai (`?lvidbd=1/2`, chỉ để xem)
- `lvid-zone-backdrop-mock-L2-L5-L8.jpg`: hàng 1 khu A (hiện tại), hàng 2 khu B, hàng 3 khu C. Hậu cảnh B / C gần như giống A (cùng thành phố xa, chỉ khác sắc trời / sương) → ít tác dụng chống "na ná". Đề xuất: không đổi cách gom khu; đòn bẩy thật là nền lô + cỏ + giờ trong ngày (r2).
