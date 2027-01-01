# Màn 71 · Tailor Street · phiếu (U-301, lô L71–L80)

Bậc **Nghỉ (R)**, ngay sau Boss L70. Bài: không. Slot 71. Kiểu nhà mới `g7uTailor71` (file `lv/K71-tailor.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một con phố thợ may: mười nhà gạch ba tầng hẹp và cao, mái đồng, mái dốc có đầu hồi bậc, mái chóp cụt; tầng trệt là cửa hàng mái che sọc, biển hình nút áo, cuộn chỉ, cây kéo |
| Thử đầu tiên | Đặt mỗi nhà một quả ở chân. Nhà trúng trụ góc ngã sang nhà bên |
| Khoảnh khắc đã mắt | Cả dãy bốn nhà ngã dọc phố, nhà sau đè nhà trước; hai nhà cuối phố ngã vào nhau |
| Vì sao có thể chưa xong lượt đầu | Mười nhà, một lượt thường chỉ đủ 5–7 nhà; còn một nhà đứng là điểm dừng dưới 60 % (phần chiều cao) |
| `ftip` (thua) | **Start at the back corners.** (5 từ) |
| `dud` | "Make them fall into each other!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Chữ U kéo dài theo trục z, miệng mở về +z. Lòng phố rộng 9.4 m, khe giữa hai nhà cùng dãy 2.5 m, đủ gần để nhà ngã chạm nhà bên.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| L1, R1 | ∓6.8, −6.2 | 4.2 × 3.7 m | 20.8 m (mái chóp đồng) |
| L2, R2 | ∓6.8, 0 | 4.2 × 3.7 m | 19.2–19.4 m |
| L3, R3 | ∓6.8, +6.2 | 4.2 × 3.7 m | 18.9–19.1 m |
| L4, R4 | ∓6.8, +12.4 | 4.2 × 3.7 m | 18.2 m |
| B1, B2 | ∓3.3, −12.4 | 3.7 × 4.2 m | 19.4 m |
Góc xa nhất 17.1 m (bãi bán kính 19 m). Khác màn bên: L70 là tháp giữa sân, L72 là sảnh vòm cao trên khối bát giác.

## 3. Vật liệu và bảng màu
Tường gạch `#C9583A` / `#D9714A`, bốn nhà phủ vữa màu (`#F0D9A8`, `#E7B7A0`, `#BFD3B4`), nẹp đá kem. Mái đồng `#3E7B73`, mái tím than `#5E5A58`, mái nâu `#6B4A3E`, ngói xám. Mặt tiền cửa hàng xanh rêu `#2F5D57`, mận `#7A2F3E`, ô liu `#4A5D3A`, tím `#5A3A6B`; mái che sọc vàng, cam, ngọc, hồng đậm.
Chịu lực: trụ gạch 2 × 2 để nguyên máu gốc (1 TNT đủ vỡ trụ sát bên), luật nền `weak-tip`, `shove 1.5`.

## 4. Lời giải mẫu
7 TNT, một đợt, mỗi nhà một quả vào trụ góc phía trước: R1, R2, R3, L1, L2, L3 (mặt z+, trụ bên phải) và B1 (mặt x+, trụ gần phố). Hai dãy ngã dọc phố, nhà sau đè nhà trước, R4 và L4 đổ theo; B1 kéo B2.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 297 | 597 | 32 | 0 gãy, trôi 0.002 m | 97.6 % (7 TNT, một đợt) | 6/6 (TB 14.3 TNT) | 6/6 (TB 32.0 TNT) | 6/6 (TB 31.0 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **18/18** (dải Nghỉ 90–100 %). Không ai thắng trong lượt nổ đầu: vai mới 2–3 lượt, hai vai kia 3–4 lượt. Vai mới tốn ít TNT nhất vì rải đều mỗi nhà một quả, đúng ý màn Nghỉ.

## 6. Tự phá
- Một quả vào nhà cao nhất: 11 %. Dồn cả lượt 12–13 TNT vào hai, ba nhà: 20–34 %. Không có lối thắng rẻ một điểm.
- Không có phần sót ngoài tầm: nhà nào cũng thấy chân ở góc mở hoặc sau một lần xoay. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Các nhà cao gần bằng nhau: còn một nhà đứng thì điểm kẹt dưới 60 %. Nếu Unity làm trụ gạch khó vỡ hơn, vai dồn bom sẽ thiếu TNT; khi đó tăng lên 34 TNT trước khi sửa kết cấu.
- Mái đầu hồi là vài tấm gạch xếp bậc, ngói vẽ nghiêng phủ ngoài: kiểm không lộ bậc ở góc nhìn thấp.
- Nhà hẹp (3.7 m) và cao 19 m nên dễ ngã; kiểm đứng yên 10 giây trên PhysX.

## 8. Gợi ý art
1. Phố thợ may ban ngày, nắng ấm: gạch đỏ xen vữa màu kem, hồng đất, xanh lá nhạt; viền đá sáng quanh cửa sổ.
2. Mỗi nhà một mặt tiền sơn màu đậm, mái che sọc, biển hình dụng cụ may (không chữ); dây cờ vải nhỏ treo ngang phố chỉ là hình vẽ nền.
3. Ba kiểu mái xen kẽ (chóp đồng, đầu hồi bậc, chóp cụt) để bóng nhà lên xuống, không thành một hàng hộp.
