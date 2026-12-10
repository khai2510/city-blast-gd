# Đạo cụ bối cảnh đúng tên màn · L4 Lighthouse, L6 Seaside Pier (phương án, CHƯA dựng)

Lead 10/12: lượt chơi liền L1→10 (làn C) với `?lvid=1` r2: người chơi có thấy đổi tông trời / cỏ (2–3/3 ở L2, 5, 6, 8, 10) nhưng "na ná" không giảm (20/30 so với 16,5/30). Cái làm na ná là cỏ + bãi đất + thành phố xa giống nhau, và **thiếu bối cảnh**: hải đăng và cầu cảng mà không có nước. Mọi đạo cụ mới = D-blast-NONEW → Khai quyết.

Ảnh mẫu (vẽ đè lên khung mở màn hiện tại, chỉ để xem ý): `setting-mock-L4-L6.jpg`.

## Phương án A · Bờ cát + biển tới chân trời (phía sau toà)
| Mảnh | Có sẵn? | Ghi chú |
|---|---|---|
| Tấm nước (decor `box` màu `#4C8DB0` / `#7FB3CF`) | **có** (L6 hero "sea under the pier", L13 kênh `#3f7f86`) | đang chỉ là ô nhỏ dưới chân toà |
| Dải cát bờ (`SEA.sand #E3D3A8`) | **có** (nền L4 / L6) | |
| Mặt biển lớn thay cánh đồng + thành phố phía sau, tới chân trời | **mới** (cùng loại decor, nhưng là một mảng cảnh nền mới) | che hậu cảnh thành phố → đổi khung trời; không đụng vùng rơi |
| Đường bọt sóng ở mép nước | **mới** | |
- Ưu: đổi ~25–30 % khung (nửa trên), không chạm vùng mảnh rơi phía trước; đọc ngay "bờ biển".
- Nhược: hậu cảnh thành phố là chung cho cả khu → cần một chế độ hậu cảnh riêng cho 2 màn (chạm `showBackdrop`).

## Phương án B · Cầu cảng gỗ trên mặt nước (phía trước toà)
| Mảnh | Có sẵn? | Ghi chú |
|---|---|---|
| Mặt nước | **có** (tấm nước decor) | phải lớn hơn nhiều: phủ cả bãi cỏ phía trước |
| Sàn ván gỗ | **có** (kd ván `ibox` gỗ của bộ nhà gỗ / sàn `mdW`) | dùng làm decor phẳng, không phải khối vật lý |
| Cột neo / cọc bến | **mới** | |
| Thuyền, phao, hải âu | **mới** | không đề xuất (rối, NONEW) |
- Ưu: đổi ~40–50 % khung (nửa dưới), đọc ngay "cầu cảng".
- Nhược: nước phủ nền nơi mảnh vỡ rơi xuống → mảnh rơi "xuống nước" mà không có hiệu ứng nước (Feel), có thể trông sai; vùng đặt camera / pad (D-blast-PAD) phải giữ.

## Đề xuất của Level Art
- **L6 Seaside Pier: B** (cầu cảng là tên màn; nước dưới chân đã có, chỉ mở rộng + sàn ván).
- **L4 Lighthouse: A** (hải đăng đứng trên bờ nhìn ra biển; giữ nền cỏ phía trước cho vùng rơi).
- Hai màn khác nhau (A sau / B trước), không lặp nhau dù cùng chủ đề biển.
- Không cần mảnh vật lý mới; vật lý giữ nguyên. Cần Khai duyệt vì là trang trí có ý nghĩa mới (mặt biển lớn, bọt sóng, cột neo).
