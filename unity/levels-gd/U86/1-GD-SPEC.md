# Màn 86 · Clock Arcade · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Mọi mục bên dưới mô tả bản trước, chưa sửa theo file mới. Bản đó đo lại với vết nứt giữ giữa các đợt (như Unity), `blind 4`: 12/12 = 100 %, quá dễ so với dải Thường 70–90 %.
File `lv/L86.js` đã đổi (lần chỉnh 1 trong 3), **chưa đo**: trụ dày hơn (tháp 2.0, nhà vòm 1.3, dãy chợ 1.5 m); `pierTnt` tháp 3, nhà vòm 1.8, dãy chợ 2.4; vẫn 26 TNT; lời giải 9 TNT một đợt.
Còn vướng: ở bản trước, 6 quả đặt đúng hai chân tháp đã thắng ngay đợt 1 (dưới 1/3 số bom); bản mới mỗi trụ vẫn gãy với 3 quả nên nhiều khả năng còn lối này. Cần Lead quyết có giữ làm phần thưởng của bài "đổ chùm" không.
Bước kế: `lv.sh 86 blind 6` (cần 70–90 %), rồi `check`, `export`, sửa các mục dưới.


Bậc **Thường (N)**, sau màn Nghỉ L85. Bài **L2 đổ chùm**. Slot 86. Kiểu nhà mới `g7uClock86`, `g7uArcade86`, `g7uArcadeCourt86` (file `lv/K86-clock.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp đồng hồ gạch mật ong 57 m đứng dạng chân ở đầu một con phố chợ hẹp, chân tháp có vòm lớn mở ra lòng phố. Hai bên phố là hai nhà vòm cao 25 m, cuối phố là một dãy chợ thấp chắn ngang |
| Thử đầu tiên | Đánh từng nhà vòm, mỗi nhà một quả. Được, nhưng tháp còn đứng thì chỉ khoảng 30 % |
| Khoảnh khắc "à" | Tháp rộng hơn lòng phố: cho nó ngã dọc phố thì đè cả hai bên, rồi hai nhà vòm đổ tiếp lên dãy chợ |
| Khoảnh khắc đã mắt | Một vụ nổ, bốn toà nằm xuống một chiều, mặt đồng hồ rơi cuối phố |
| `ftip` (thua) | **Lay the tower along the street.** (6 từ) |
| `dud` | "Lay the tower along the street!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| T tháp đồng hồ | (−10.2, 0) | 8.8 × 8.8 m | 57 m | 48 % |
| S nhà vòm trước | (0.1, 4.3) | 6.4 × 5.6 m | 25 m | 18 % |
| N nhà vòm sau | (0.1, −4.3) | 6.4 × 5.6 m | 25 m | 18 % |
| E dãy chợ cuối phố | (7.7, 0) | 5.6 × 12 m | 15.8 m | 16 % |
Lòng phố rộng 3 m, tháp rộng 8.8 m. Khe T–S, T–N 2.7 m; khe S–E, N–E 1.6 m. Góc xa nhất 15.2 m. Sạp chợ, cây, lát đá là trang trí.
Hai chân tháp phía phố: chân gần camera thấy ngay qua khe T–S, chân kia phải xoay nhìn từ phía sau.
Khác màn bên: L85 là sáu cụm nhà dệt; L87 là tháp kho bạc giữa hai nhà gác. Khác L83 (hai cặp đẩy nhau riêng): ở đây một tháp đẩy cả ba nhà. Khác L44 (tháp sau dãy cửa hàng) và L41 (tháp cạnh một nhà dài): ở đây tháp ở đầu phố và đè hai bên cùng lúc.

## 3. Vật liệu và bảng màu
Gạch mật ong `#D3A057` (tháp, dãy chợ), gạch đất `#C07A4A` (hai nhà vòm), đá kem `#E1D5BD`, nẹp trắng `#F6EFE1`; mái đồng lục `#5E9C86`; bạt lục và đỏ `#B4483A`; mặt đồng hồ trắng ngà `#FBF7EC`.
Chịu lực: T sáu trụ bê tông ốp đá 1.5 m (`stiff-tip`, mất hai trụ cùng một mặt thì ngã về mặt đó, `pierTnt` 1.95: hai quả một trụ); nhà vòm và dãy chợ trụ gạch 1.1 m (`weak-tip`, một trụ, một quả).

## 4. Lời giải mẫu
Một đợt, 8 TNT: T mặt +x, 3 + 3 quả ở hai chân phía phố; 2 quả ở chân giữa dãy chợ, mặt +x. Cả bốn toà đổ: 91.4 %.
Chỉ 3 + 3 quả ở tháp cũng thắng (92.2 %), 2 + 2 quả là 89.9 %. Hai quả ở dãy chợ là phần dự phòng cho Unity.
Đường khác: mặt +z của tháp 2 + 2 quả (tháp ngã ra sân trước, 50 %), rồi mỗi nhà một quả.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 111 | 224 | 26 | 0 gãy, trôi 0.003 m | 91.4 % (8 TNT, một đợt) | 3/6 | 6/6 | 6/6 |
Cộng 15/18 = 83 % (`blind 6`, dải Thường 70–90 %). TNT dùng trung bình: moi 22, thuong 17, gioi 22. Ba lượt thua: hai lượt ở 77–81 % (còn một nhà), một lượt ở 33 % (tháp còn đứng).
Bốn bản: (1) hai dãy thấp 15 m, tháp 7.6 m: tháp ngã nhưng hai dãy chỉ vỡ 17 %, bài không thành; (2) nhà vòm cao 25 m: tháp vẫn bật ngược vì nhẹ hơn hai nhà cộng lại; (3) tháp 8.8 m, nhà vòm gọn lại: đổ cả bốn, 10/11 lượt thắng; (4) trụ tháp chắc thêm một chút: bản cuối.

## 6. Tự phá
- 20 quả dồn một trụ của tháp: 2.5 %. Bốn quả ở một chân phía phố: 7 %. Phải đủ hai chân mới ngã dọc phố.
- 4 quả (2 + 2) đúng hai chân phía phố được 89.9 %: đây là phần thưởng của bài, không phải lỗi; một chân khuất nên phải xoay mới thấy.
- Một quả ở chân ngoài nhà vòm trước kéo đổ luôn nhà vòm sau (17 %): người mới cũng được thấy "đổ chùm".
- Phần sót: dãy chợ cao 15.8 m đứng lại thì dừng ở khoảng 80 %, một quả là xong.

## 7. Rủi ro khi sang Unity
- Cả bài dựa vào tháp đẩy đổ hai nhà cao 25 m: kiểm trước tiên một lượt T +x 3 + 3 quả. Nếu S, N đứng lại thì thu khe T–S còn 2.0 m hoặc bỏ một tầng của S, N.
- Khối lượng tháp phải gấp khoảng 1.4 lần S + N; bản tháp 7.6 m (gấp 0.9 lần) thì tháp bật ngược, hai nhà không đổ.
- Mặt đồng hồ là trang trí gắn trên đốt trên cùng: kiểm không tách khỏi tháp khi ngã.

## 8. Gợi ý art
1. Phố chợ gạch buổi chiều: vòm cuốn đều nhịp, bạt che sọc hai màu, đèn trong vòm ấm.
2. Tháp đồng hồ gạch mật ong nẹp trắng, mặt đồng hồ bốn phía, chóp đồng lục; vòm chân tháp mở thẳng ra lòng phố.
3. Lòng phố lát đá sáng dẫn mắt từ vòm chân tháp ra dãy chợ cuối phố; sạp chợ thấp ở sân trước.
