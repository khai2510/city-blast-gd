# Màn 75 · Student Yards · phiếu (U-301, lô L71–L80)

Bậc **Nghỉ (R)**, ngay sau màn Khó L74. Bài: không. Slot 75. Kiểu nhà mới `g7uDorm75` (file `lv/K75-dorms.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Khu ký túc xá: chín nhà gạch kính, ban công nhiều màu, vườn và tấm pin trên mái, chia ba cụm quanh ba sân chữ L, cụm sau cao nhất |
| Thử đầu tiên | Mỗi nhà một quả ở chân |
| Khoảnh khắc đã mắt | Nhà góc sân ngã vào nhà giữa, nhà giữa với tới cụm bên kia: cả ba sân đổ nối nhau |
| Vì sao có thể chưa xong lượt đầu | Chín nhà cao gần bằng nhau, lượt đầu thường mới hạ 3–5 nhà; còn một nhà đứng thì điểm kẹt dưới 60 % |
| `ftip` (thua) | **One charge per hall, then look.** (6 từ) |
| `dud` | "Drop one hall on the next!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Ba cụm ba nhà, mỗi cụm một sân chữ L: cụm A ở sau, B bên phải, C bên trái; phía trước để trống nên nhìn suốt vào sân giữa.
| Toà | x, z | Cao |
|---|---|---|
| A1, A2, A3 (sau) | (−11.4, −5), (−5, −11.4), (−5, −5) | 25.4–25.9 m (5 tầng) |
| B1, B2, B3 (phải) | (5.4, −6.4), (11.8, −6.4), (11.8, 0) | 20.7–21.9 m (4 tầng) |
| C1, C2, C3 (trái) | (−6.4, 5.4), (−6.4, 11.8), (0, 11.8) | 20.7–21.9 m (4 tầng) |
Mặt bằng mỗi nhà 3.9 × 3.9 m, khe trong cụm 2.5 m, khe giữa hai cụm 6.5 m (nhà cụm A cao 25 m với tới). Góc xa nhất 16.4 m.
Khác màn bên: L74 là tháp trong vỏ gạch và hai nhà gác, L76 là văn phòng cao nghiêng.

## 3. Vật liệu và bảng màu
Gạch `#C9583A`, tường phủ vữa kem `#F1DFB6` và hồng đất `#E9C3AB`, khung trắng kem `#FBF7EC`. Ban công và cửa: cam `#E2803A`, ngọc `#2F8F83`, vàng `#E5B53B`, hồng đậm `#C9566B`. Kính chỉ từ tầng 1 trở lên (tầng trệt toàn gạch để kính không kéo trụ).
Chịu lực: trụ gạch 2 × 2, 0.9 m, máu gốc; luật nền `weak-tip`, `shove 1.5`.

## 4. Lời giải mẫu
7 TNT, một đợt, mỗi nhà một quả ở trụ góc: A1 (x+), A2 (z+), A3 (z+), B1 (x+), B2 (z+), C1 (z+), C2 (x+). B3 và C3 đổ theo nhà trước nó.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 369 | 789 | 32 | 0 gãy, trôi 0.012 m | 96.7 % (7 TNT, một đợt) | 6/6 (TB 14.5 TNT) | 6/6 (TB 28.0 TNT) | 6/6 (TB 28.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **18/18 = 100 %** (dải Nghỉ 90–100 %).

## 6. Tự phá
- Một quả vào nhà A1: 1.7 % (tường trệt ba mặt còn giữ). Dồn 11–13 TNT vào một cụm: 25–29 %. Không có lối thắng rẻ một điểm.
- Mọi nhà đều thấy chân ở góc mở hoặc sau một lần xoay. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Khe giữa cụm A và B, C là 6.5 m: nếu nhà vỡ vụn thay vì ngã nguyên thì mất phần nối cụm; vẫn đủ TNT để bắn từng nhà (32 quả cho 9 nhà).
- Kính tầng trên vỡ nhiều: kiểm số mảnh và khung hình trên máy.
- Một quả một nhà chưa chắc đủ hạ nhà đứng riêng; nếu Unity chặt hơn web, bỏ một mặt tường trệt (mặt cửa) trước khi tăng TNT.

## 8. Gợi ý art
1. Khu ở sinh viên buổi sáng: gạch đỏ, khung cửa kem, mỗi nhà một màu ban công để phân biệt.
2. Mái có vườn cây bụi, tấm pin mặt trời, sân bóng nhỏ; sân chữ L lát cỏ, ghế gỗ, xe đạp vẽ phẳng trên nền.
3. Kính màu ngọc nhạt có vệt sáng, ban đêm vài ô sáng vàng; không chữ, không biểu tượng trường thật.
