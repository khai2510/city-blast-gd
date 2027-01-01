# Màn 88 · Riverside Flats · phiếu (U-301, lô L81–L90)

Bậc **Nghỉ (R)**, ngay sau màn Khó L87. Bài: không. Slot 88. Kiểu nhà mới `g7uFlats88`, `g7uRiver88` (file `lv/K88-river.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một con sông chảy thẳng về phía người chơi, cầu gỗ nhỏ bắc ngang, mỗi bờ năm chung cư mảnh cao dần về phía xa, ban công kính và vườn trên mái |
| Thử đầu tiên | Một quả ở sảnh kính mỗi khối. Đúng ngay: cả khối ngã |
| Khoảnh khắc đã mắt | Hai cặp cao nhất ở cuối sông ngã chéo qua nước, hai bờ cùng sụp về phía nhau |
| Vì sao có thể chưa xong lượt đầu | Dồn nhiều quả vào một bờ nên bờ kia còn khối chưa ai đụng |
| `ftip` (thua) | **Give every block one bomb.** (5 từ) |
| `dud` | "Every lobby is thin glass!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Sông rộng 5 m chạy dọc đường chéo về phía camera. Hai bờ soi gương, tim hai dãy cách nhau 15.4 m. Mỗi bờ: hai cặp nhà chung tường rồi một nhà đứng riêng ở gần camera.
| Khối | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A1 · B1 (mỗi khối 2 nhà) | (−2.3, −13.2) · (−13.2, −2.3) | 9.2 × 4.6 m | 25 và 23.5 m |
| A2 · B2 (mỗi khối 2 nhà) | (4.9, −6.0) · (−6.0, 4.9) | 9.2 × 4.6 m | 23.5 và 22 m |
| A3 · B3 (một nhà) | (12.2, 1.3) · (1.3, 12.2) | 4.6 × 4.6 m | 20.5 m |
Góc xa nhất 17.0 m (bãi bán kính 19 m). Nước, lối dạo, cầu, đèn, bụi cây là trang trí.
Khác màn bên: L87 là tháp kho bạc giữa hai nhà gác; L89 là trụ sở cảng. Khác các màn nghỉ khác: L85 là sáu cụm xoay vuông góc, L81 là vòng quanh quảng trường.

## 3. Vật liệu và bảng màu
Tường trát năm màu `#E9B99A`, `#F2E6C9`, `#B9CDB0`, `#E8C66E`, `#D98E73`; bê tông `#CFC9BC`, `#A39D90`; lan can kính `#BFDCD3`; kính `#4B6660`; gỗ cầu và mái hiên `#A9794C`; nước xám lục `#7FAFA0` (cố ý không xanh dương, để không lẫn với nhà cần bảo vệ); cây `#6FA35A`.
Chịu lực: trụ bê tông 1.0 m ở tầng trệt, hai mặt phía camera là kính thật. `weak-tip`, `pierTnt 1`, `shove 2`. Tầng trên ba khối một nhà (`g7uPtCore`).

## 4. Lời giải mẫu
6 TNT, một đợt: một quả ở trụ giữa mặt +z của A1, A2, A3 và mặt +x của B1, B2, B3.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 121 | 232 | 32 | 0 gãy, trôi 0.002 m | 98.1 % (6 TNT, một đợt) | 6/6 | 6/6 | 6/6 |
Cộng 18/18 = 100 % (`blind 6`, dải Nghỉ 90–100 %). TNT dùng trung bình: moi 12, thuong 23, gioi 31 (vai giỏi dồn 4 quả một chỗ nên gần hết bom). Lần đầu 30 TNT: 6/9, vai giỏi 0/3 vì hai nhà chung tường chỉ chạm hờ nên đổ riêng từng nhà; khép khe giữa hai nhà và lên 32 TNT thì 9/9.

## 6. Tự phá
- 15 quả dồn một chỗ: 21 %. Một quả tốt nhất: 30.1 %. Không có lối thắng rẻ một điểm.
- Bắn mỗi khối một, hai quả thì thắng với 12–15 TNT: đúng ý màn Nghỉ.
- Mọi khối chạm được ở góc mở hoặc sau một lần xoay; không có toà xanh.

## 7. Rủi ro khi sang Unity
- Nhà cao gấp 5 lần bề rộng, tầng trên nhẹ: nổ chồng ×4 có thể đẩy chân nhà trượt thay vì ngã. Vẫn thắng, chỉ kiểm nhìn.
- Cặp nhà chung tường nối ở tầng trệt và chạm nhau ở tầng trên: nếu Unity tách đôi thì mỗi nhà vẫn ngã với một quả.
- Lớp nước là hộp mỏng cao 0.06 m trên mặt bãi: kiểm không nhấp nháy chồng mặt với nền.

## 8. Gợi ý art
1. Khu ven sông buổi sáng: tường trát pastel ấm, ban công kính mờ xanh ngọc, mái có vườn.
2. Sông màu xám lục trong, gợn sáng ngắn; hai lối dạo lát đá, cầu gỗ cong thấp là điểm nhấn giữa màn.
3. Đèn đường tròn và bụi cây thấp dọc bờ; không dùng xanh dương đậm ở bất cứ nhà nào.
