# Màn 37–58 · sửa phần nhìn theo tester AI (Lead 10/12)

Chỉ đổi phần nhìn (lvart), không đổi vật lý. Kiểm: mã vật lý (spawn/rest) cả 58 màn khi bật lvart, trước và sau khi sửa: **0 khác / 58**.
Ảnh trước (trái) / sau (phải): `lv58-`, `lv55-`, `lv54-`, `lv40-before-after.jpg`.

| Màn | Tester nói | Đã đổi | Kết quả nhìn |
|---|---|---|---|
| 58 Sister Spires | "trông như tháp đôi có thật" (repo công khai) | bỏ đỉnh kính giật cấp, 4 cột góc và kim giữa; mỗi tháp có gờ mái tối + khung thép mở bao hộp máy; tháp sau cao hơn, kim ngắn lệch góc; các dải ngang mỗi 3 tầng chuyển màu tối | hết dáng tháp đôi có thật: đọc ra 3 tháp kính văn phòng mái bằng |
| 55 Sky Saucer | thùng đỏ ở chân giàn trông như đạo cụ, không ai thấy | tấm sọc vàng dưới thùng (thứ nổi nhất ở chân) thành nền nhựa đường tối sọc vàng; 2 vòng trắng trên mỗi thùng | thùng đỏ nổi hơn trên nền tối, nhưng **vẫn quá nhỏ** ở 393 px (thùng 0,9 m nằm giữa các trụ). Phần nhìn đến đây là hết; muốn đọc được thì Level cần đưa thùng ra trước trụ hoặc thêm thùng |
| 54 Canal Row | "cột tối không thấy / không có dấu" | chỉ bớt: bỏ mặt tiền cửa hàng ở tầng trệt (kính, ô sáng, mái che sọc, viền đá quanh cột); không tô màu nhấn lên cột (luật L44) | tầng trệt đọc ra hàng cột tối giữa các mảng tường màu của từng nhà |
| 40 Ice Rink | mái "như giấy / như đã vỡ sẵn"; thùng không thấy | tấm mái trắng thành kẽm xám (2 tông giữ nếp gấp); 2 vòng trắng trên thùng | mái đọc ra mái kim loại; thùng đọc ra thùng phuy |
| 51–53 | bồn / thùng rơi nguyên khối như đồ chơi | **không đổi**: rơi nguyên khối là chuyện vật lý, trang trí không làm nó vỡ được | đề xuất: chuyển Feel (vỡ bồn khi chạm đất) |
