# Màn 85 · Weaver Blocks · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 85, ngay sau màn Khó L84 (theo nhịp khó mới ngày 01/01, không còn bậc Nghỉ). Bài: không. Slot 85. Kiểu nhà mới `g7uWeavers85`, `g7uDyeYard85` (file `lv/K85-weavers.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT: cổng nửa số bom của `gate.js` hỏng 1 trong 40 cách (16 quả rải ngẫu nhiên, 90.9 %).** Dải thắng thì đạt (15/18 = 83 %). Đã đổi kết cấu một lần và đo một lần theo lệnh của Lead, không thử thêm (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Khu thợ dệt: sáu cụm, mỗi cụm một nhà cao dựa vào một xưởng gỗ thấp. Cụm sau xoay vuông góc với cụm trước như sợi đan rổ, vải nhuộm phơi trên sào. Hai cụm giữa (A2, B2) đứng trên tầng trệt đá khối sáng màu, bốn cụm kia trên gạch |
| Thử đầu tiên | Một quả ở chân mỗi cụm: chỉ nứt. Hai quả cùng một trụ thì cụm chân gạch ngã |
| Khoảnh khắc "à" | Hai quả hạ được nhà gạch nhưng cụm chân đá vẫn đứng: đá cần ba quả |
| Khoảnh khắc đã mắt | Bốn cụm gạch ở bốn góc ngã trước, hai cụm đá ở giữa còn trơ rồi ngã nốt; vải, ống khói, mái kính rơi cùng lúc |
| Vì sao có thể chưa xong lượt đầu | Chia đều hai quả một cụm nên hai cụm chân đá còn đứng |
| `ftip` (thua) | **Stone feet need three bombs.** (5 từ) |
| `dud` | "Brick takes two, stone takes three!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Lưới 3 × 2 cụm, tâm x = −10.9 / 0 / 10.9, z = ∓5.9. Mỗi cụm 9.2 × 4.4 m gồm nhà cao 4.6 × 4.4 m và xưởng gỗ 4.6 × 4.4 m chung tường; hướng dài đổi x, z, x, z, x, z.
| Cụm | x, z | Trục dài | Chân | Nhà cao | Xưởng gỗ cao |
|---|---|---|---|---|---|
| A1 · A2 · A3 (dãy sau) | −10.9 · 0 · 10.9, z −5.9 | x · z · x | gạch · **đá** · gạch | 23.2 · 24 · 22.3 m | 15.5 m |
| B1 · B2 · B3 (dãy trước) | −10.9 · 0 · 10.9, z 5.9 | z · x · z | gạch · **đá** · gạch | 22.3 · 21.1 · 21.1 m | 15.5 m |

Góc xa nhất 17.5 m (bãi bán kính 19 m). Ba giá phơi vải, ba thùng nhuộm ở lối giữa là trang trí.
Khác màn bên: L84 là bốn toà mỗi toà một mặt yếu; L86 là tháp đầu phố chợ. Khác các màn phố nhà dân khác: L51, L91 hai dãy thẳng; L61 lưới 2 × 5; L81 vòng quanh quảng trường.

## 3. Vật liệu và bảng màu
Gạch ba màu `#A94B38`, `#C07A45`, `#8C4238`; gỗ ván đứng `#B5824E` nẹp `#7A5232`; đá `#E2D6C0`, đá khối tầng trệt xen `#CDBE9F` có mạch tối; mái đá phiến `#77716A`; mái kính lấy sáng `#A7CBD2`; vải `#C8483C`, `#E0A63A`, `#3E8C7E`, `#EFE3CC`, `#8A4E7C`; kính sáng `#FFDD8E`.
Chịu lực: sáu trụ tầng trệt dùng chung cho cả cụm, `weak-tip`, `shove 2`: mất một trụ là cả cụm ngã về phía đó.
- A1, A3, B1, B3: trụ gạch 1.3 m, chịu 1.4 quả (`pierTnt` 2.0): hai quả một trụ.
- A2, B2: trụ đá khối 1.45 m (vật liệu bê tông), chịu 2.2 quả (`pierTnt` 2.6): ba quả một trụ. Nhìn ra ngay nhờ tầng trệt màu sáng, mạch đá to, trụ dày hơn.
Tầng trên mỗi tầng một khối (`g7uDoHead`) để ngã nguyên nhà rồi vỡ vụn.

## 4. Lời giải mẫu (14 trong 32 quả, hai đợt)
Đợt 1 (8 quả): bốn cụm gạch, mỗi cụm 2 quả ở trụ giữa mặt dài (A1 +z, A3 +z, B1 +x, B3 +x): 33.2 %.
Đợt 2 (6 quả): hai cụm đá, mỗi cụm 3 quả ở trụ giữa mặt dài (A2 +x, B2 +z): 92.3 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 133 | 243 | 32 | 0 | 0 gãy, trôi 0.002 m | 33.2 → 92.3 % (14 quả) | 6/6 | 3/6 | 6/6 |

Cộng 15/18 = 83 % (`blind 6`, dải Thường 70–90 %). TNT dùng trung bình: moi 26.2, thuong 32, gioi 25.7. Ba lượt thua đều của vai thường: hai lượt còn cụm chân đá đứng (33.1 và 47.9 %), một lượt 84.0 %.
Trước khi đổi kết cấu, chỉnh độ chắc chung của cả sáu cụm không ra dải: chịu 1.4 quả cho 17/18, 1.7 quả cho 17/18, 1.9 quả cho 12/18 (vai thường 1/6), 2.0 quả cho 7/18, bản gốc chịu dưới một quả cho 18/18.

## 6. Tự phá
- **Nửa số bom (16 quả) trong một đợt, `gate.js` 40 cách rải ngẫu nhiên: 1 cách thắng, 90.9 %;** cách cao thứ hai 44.5 %, trung bình 18.4 %. Cách thắng rải đúng hai tới ba quả vào mỗi cụm.
- **Lối rẻ nhất khi cố ý tìm: 12 quả một đợt, 87.5 %** (37.5 % số bom, trên 1/3). A1 mặt +x 2 quả, B1 mặt −z 2 quả, B3 mặt −z 2 quả, B2 mặt −x 3 quả, A2 mặt +x 3 quả; A2 ngã trúng A3 nên không cần bắn A3.
- 14 quả của lời giải dồn một đợt: 94.3 % (44 % số bom). Ai đã biết "gạch hai, đá ba" và đặt đủ sáu chỗ thì 25 trong 40 cách đặt thắng ngay đợt 1.
- Mọi cụm chạm được ở góc mở hoặc sau một lần xoay; không có toà xanh nên mảnh văng không gây thua.
- **Ý tưởng thay (chưa đo):** cho thêm một cụm gạch ở góc (A1 hoặc B3) đứng trên chân đá, thành ba đá ba gạch. Khi đó cần ít nhất 15 quả mới đủ cả sáu cụm, rải ngẫu nhiên 16 quả khó trúng hơn nhiều. Đoán dải còn khoảng 12–14/18, nên phải đo lại trước khi nhận.

## 7. Rủi ro khi sang Unity
- Chân đá và chân gạch chỉ khác nhau một quả: kiểm trên Unity hai quả không hạ được cụm đá và ba quả thì hạ được.
- Nhà cao và xưởng thấp chung trụ giữa: nếu nổ chồng 4 quả làm đứt mối nối tầng trệt thì hai nửa có thể đổ riêng. Vẫn thắng được, chỉ kiểm nhìn.
- Xưởng gỗ cũng là khối `g7uDoHead` nhẹ: kiểm mảnh gỗ không văng quá xa ra ngoài bãi.

## 8. Gợi ý art
1. Khu thợ dệt buổi sáng: gạch đỏ nâu, gỗ mật ong, vải nhuộm nhiều màu phơi trên sào là điểm nhấn.
2. Hai cụm chân đá phải khác hẳn ở tầng trệt: đá khối sáng, mạch sâu, trụ dày; từ tầng hai trở lên giống các nhà kia.
3. Xưởng thấp có mái răng cưa bằng kính, ván gỗ đứng; lối đi lát đá sáng, thùng nhuộm tròn màu đậm; ngoài bãi giữ trống, không cây cao che nhà.
