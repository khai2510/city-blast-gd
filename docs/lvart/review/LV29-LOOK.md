# L29 Car Park: lượt soát nhìn chính thức (Level Art, 09/12 20:10)
Bản: next 5b93f73 (lane C 74ef29f = phương án A của Level Art: 9 toà hai hàng so le, màn nghỉ 15–26 m). Camera chuẩn 393×852.

| Mục | Kết quả |
|---|---|
| Điểm yếu thấy | CÓ: chân 5 toà hàng sau lộ qua 4 khe 7 m giữa hàng trước |
| Trước chỉnh | lane C dựng cả 9 toà cùng một mẫu khối có cửa sổ + mặt tiền cửa hàng: "bãi xe" đọc như văn phòng (Lead) |
| Vật lý giữ nguyên | lvart bật / tắt: spawn f00539cba609, rest 28ab2aaf8c83; 58/58 màn bật = tắt |
| **Kết quả** | **ĐẠT** sau chỉnh nhìn |

## Chỉnh nhìn (lvart, thay công thức "Car Park" cũ, `lv29-before-after.png` trái tắt / phải bật)
| Toà | Kiểu (PICK-29) | Chỉnh |
|---|---|---|
| F, I (trước, ngoài) | bãi xe sàn hở | bỏ cửa sổ + mặt tiền cửa hàng; mỗi sàn một dải lan can bê tông + khoảng hở sẫm phía sau + 3 cột mảnh |
| A, E (sau, ngoài) | văn phòng sọc ngang | bỏ cửa sổ lẻ; mỗi tầng một dải kính sẫm liền mặt trước + 2 bên, chỉ đá trên dải |
| B, D (sau) | chung cư ban công | mỗi tầng một tấm ban công kem + lan can |
| C (sau, giữa) | kho gạch mái dốc | mái đá phiến dốc, đầu hồi quay về camera; gờ đá dưới mái |
| G, H (trước, giữa) | văn phòng | giữ như dựng |
Mỗi dải / khoảng hở / ban công là một mảnh theo tầng, gắn vào sàn tầng đó, nên đổ theo tầng.

## Cổng 10 (người chấm độc lập, mỗi vòng một agent mới) · 20:20
| Vòng | Đọc | Chi tiết | Tỷ lệ | Không đồ chơi | Khớp hình | Kết quả |
|---|---|---|---|---|---|---|
| lvart r1 (3ea3898) | 4 | 3 | 4 | 4 | 3 | TRƯỢT |
| lvart r2 (cuối) | 3 | 3 | 4 | 4 | 4 | TRƯỢT |

r2 (chỉ nhìn): kho C thành bê tông xám (bỏ lưới cửa sổ, 2 ô nhỏ mỗi tầng, giữ mái đá phiến); văn phòng G, H trước có dải kính ngang như A, E; ban công B, D sâu 1,7 m + lan can kem đọc được ở 393 px.
Giới hạn không do trang trí: (1) cụm chỉ ~25 % chiều cao, hàng trước che nửa dưới hàng sau → camera (fx1237); (2) kho cao 24 m khó đọc là kho (thẻ ghi 24 m; muốn đọc là kho thì thấp + rộng ~12 m → đổi phiếu, Level); (3) mặt tiền cửa hàng giống nhau ở 7 toà là của builder chung.
Hết 2 vòng chỉnh → dừng. Vật lý: 58/58 bật = tắt.
