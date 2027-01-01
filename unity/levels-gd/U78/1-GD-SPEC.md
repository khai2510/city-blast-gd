# Màn 78 · Copper Quarter · phiếu (U-301, lô L71–L80)

Bậc **Nghỉ (R)**, màn rất dễ ngay trước Siêu khó. Bài: không. Slot file 78. Kiểu nhà mới `g7uCopper78` (file `lv/K78-copper.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 79** (nhịp khó 01/01 trưa: đuôi 9 phải rất dễ, bot mù ≥ 9/10; màn này 18/18, nên đổi chỗ với Press Tower). Tên file vẫn theo số 78, nhà giữ nguyên.
Trạng thái: **ĐẠT dải trên web** (01/01, 18/18 lượt, đo kiểu mới: vết nứt giữ nguyên giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Khu thợ đồng: mười một nhà nhỏ liền tường thành năm khối, nhà nào cũng đội một mái đồng khác nhau: vòm, chóp nhọn, mái trụ cong, mái ba bậc; đồng mới cam sáng xen đồng cũ xanh ngọc |
| Thử đầu tiên | Một quả ở chân mỗi khối nhà |
| Khoảnh khắc đã mắt | Một quả ở góc: cả khối hai, ba nhà cùng nghiêng, mái đồng trượt theo, đè lên khối bên |
| Vì sao có thể chưa xong lượt đầu | Hàng giữa đứng lệch nửa bước, bị hàng trước che một phần: phải xoay mới thấy chân |
| `ftip` (thua) | **Knock them along the row.** (5 từ) |
| `dud` | "Knock them along the row!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Lưới lệch ba hàng 4 – 3 – 4 nhà, hàng sau cao nhất, thấp dần về phía người nhìn nên thấy đủ mười một mái.
| Khối | Số nhà | x, z | Mặt bằng | Cao |
|---|---|---|---|---|
| A (sau, trái) | 2 | −6.3, −8.6 | 7.9 × 3.9 m | 16.9 / 17.3 m |
| B (sau, phải) | 2 | 6.3, −8.6 | 7.9 × 3.9 m | 16.9 / 17.3 m |
| M (giữa) | 3 | 0, 0 | 11.8 × 3.9 m | 15.9 / 16.3 / 15.9 m |
| D (trước, trái) | 2 | −6.3, 8.6 | 7.9 × 3.9 m | 15.5 m |
| E (trước, phải) | 2 | 6.3, 8.6 | 7.9 × 3.9 m | 15.5 m |
Chiều cao chưa tính mái đồng (mái là hình vẽ trên khối mái nhẹ). Khe trong hàng 4.7 m, khe giữa hai hàng 4.7 m. Góc xa nhất 14.7 m.
Khác màn bên (theo vị trí trong game): 78 là toà báo cao với hai xưởng (Press Tower), 80 là mặt bằng chữ E có tháp giữa (Iron Parliament). Khác L39 (lưới 3 × 3 đều), L71 (chữ U quanh phố), L75 (ba cụm): ở đây các khối so le, mái và vật liệu đổi từng nhà.
Vì sao liền tường: bản đầu để mười một nhà rời. Hai nhà cách nhau 2.6 m cùng mất trụ thì ngã tựa vào nhau rồi kẹt, vai `thuong` thua 6/6 lượt; giãn ra 3.8 m thì `thuong` và `gioi` vẫn thua 9/12.

## 3. Vật liệu và bảng màu
Tám nhà gạch `#C9583A`, ba nhà bê tông (nhà bên trái của khối B, M, E); vữa kem `#F2E2BE`, xám ngọc `#DCE3DF`, hồng đất `#E7C6A6`, xanh lá nhạt `#CFDCC3`. Mái: đồng mới `#C9763F`, đồng cũ xanh ngọc `#63A88F`, đồng nâu `#8A5232`; chóp vàng `#F0C050`.
Chịu lực: mỗi nhà trụ 2 × 2, 0.9 m, `pierTnt 1.3` (một quả đặt sát làm vỡ); luật nền `weak-tip` cho cả khối, `shove 1.5`. Các nhà trong một khối dính nhau ở tường chung (khe 2 cm), nên mất một trụ là cả khối nghiêng.

## 4. Lời giải mẫu
5 TNT, một đợt: mỗi khối một quả ở mặt trước (z+). Khối A, B, D, E: trụ thứ hai từ trái; khối M: trụ thứ ba từ trái. Cả năm khối ngã ra trước, hàng sau đè hàng trước: 96.5 %.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 313 | 707 | 32 | 0 gãy, trôi 0.002 m | 96.5 % (5 quả, một đợt) | 6/6 (TB 12.2 TNT) | 6/6 (TB 24.8 TNT) | 6/6 (TB 26.5 TNT) |
Chơi mù có độ lệch tay, vết nứt giữ giữa các đợt, 18 lượt: **18/18 = 100 %** (dải Nghỉ 90–100 %).

## 6. Tự phá
- Một quả vào khối A: cả khối ngã, 14.9 %, bốn khối kia đứng nguyên. Không có lối thắng bằng một quả.
- Sáu quả rải lên tường trên của một khối: 10.6 %.
- Khối giữa bị che một phần ở góc mở, xoay một lần là thấy. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Khối nhà phải ngã nguyên khối; PhysX có thể làm nhà vỡ vụn sớm hơn. Còn 32 TNT cho năm khối nên vẫn đủ bắn từng khối vài lần.
- Nhà trong một khối dính nhau nhờ khe 2 cm (bộ nối tự sinh khi khe dưới 3 cm). Nếu bản Unity không có các mối này thì mỗi quả chỉ hạ một nhà và màn khó lên: kiểm số mối nối là 707.
- Mái đồng là hình vẽ lớn trên một khối nhẹ: kiểm mái không lơ lửng khi khối mái vỡ.

## 8. Gợi ý art
1. Khu phố thợ đồng: mái đồng là nhân vật chính, đồng mới cam ánh kim xen đồng cũ xanh ngọc loang, gân mái nổi rõ.
2. Tường gạch ấm và vữa nhạt để mái nổi bật; cửa gỗ có mái hắt đồng, tay nắm đồng, vòm cửa sáng đèn.
3. Nền lát gạch con sâu, rãnh đồng nhỏ dẫn nước; không biển chữ.
