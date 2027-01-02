# Màn 85 · Weaver Blocks · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 85, ngay sau màn Khó L84 (theo nhịp khó mới ngày 01/01, không còn bậc Nghỉ). Bài: không. Slot 85. Kiểu nhà mới `g7uWeavers85`, `g7uDyeYard85` (file `lv/K85-weavers.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web (02/01).** Chơi mù 13/18 = 72 % (dải 70–90 %), nửa số bom rải ngẫu nhiên không còn cách nào thắng. Đổi kết cấu: cụm góc sau A1 cũng đứng trên chân đá, thành **ba đá, ba gạch**. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Khu thợ dệt: sáu cụm, mỗi cụm một nhà cao dựa vào một xưởng gỗ thấp. Cụm sau xoay vuông góc với cụm trước như sợi đan rổ, vải nhuộm phơi trên sào. Ba cụm (A1 góc sau, A2 và B2 ở giữa) đứng trên tầng trệt đá khối sáng màu, ba cụm kia trên gạch |
| Thử đầu tiên | Một quả ở chân mỗi cụm: chỉ nứt. Hai quả cùng một trụ thì cụm chân gạch ngã |
| Khoảnh khắc "à" | Hai quả hạ được nhà gạch nhưng cụm chân đá vẫn đứng: đá cần ba quả |
| Khoảnh khắc đã mắt | Ba cụm gạch ngã trước, ba cụm đá còn trơ rồi ngã nốt; vải, ống khói, mái kính rơi cùng lúc |
| Vì sao có thể chưa xong lượt đầu | Chia đều hai quả một cụm nên ba cụm chân đá còn đứng |
| `ftip` (thua) | **Stone feet need three bombs.** (5 từ) |
| `dud` | "Brick takes two, stone takes three!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Lưới 3 × 2 cụm, tâm x = −10.9 / 0 / 10.9, z = ∓5.9. Mỗi cụm 9.2 × 4.4 m gồm nhà cao 4.6 × 4.4 m và xưởng gỗ 4.6 × 4.4 m chung tường; hướng dài đổi x, z, x, z, x, z.
| Cụm | x, z | Trục dài | Chân | Nhà cao | Xưởng gỗ cao |
|---|---|---|---|---|---|
| A1 · A2 · A3 (dãy sau) | −10.9 · 0 · 10.9, z −5.9 | x · z · x | **đá** · **đá** · gạch | 23.2 · 24 · 22.3 m | 15.5 m |
| B1 · B2 · B3 (dãy trước) | −10.9 · 0 · 10.9, z 5.9 | z · x · z | gạch · **đá** · gạch | 22.3 · 21.1 · 21.1 m | 15.5 m |

Góc xa nhất 17.5 m (bãi bán kính 19 m). Ba giá phơi vải, ba thùng nhuộm ở lối giữa là trang trí.
Khác màn bên: L84 là bốn toà mỗi toà một mặt yếu; L86 là tháp đầu phố chợ. Khác các màn phố nhà dân khác: L51, L91 hai dãy thẳng; L61 lưới 2 × 5; L81 vòng quanh quảng trường.

## 3. Vật liệu và bảng màu
Gạch ba màu `#A94B38`, `#C07A45`, `#8C4238`; gỗ ván đứng `#B5824E` nẹp `#7A5232`; đá `#E2D6C0`, đá khối tầng trệt xen `#CDBE9F` có mạch tối; mái đá phiến `#77716A`; mái kính lấy sáng `#A7CBD2`; vải `#C8483C`, `#E0A63A`, `#3E8C7E`, `#EFE3CC`, `#8A4E7C`; kính sáng `#FFDD8E`.
Chịu lực: sáu trụ tầng trệt dùng chung cho cả cụm, `weak-tip`, `shove 2`: mất một trụ là cả cụm ngã về phía đó.
- A3, B1, B3: trụ gạch 1.3 m, `pierTnt` 1.8: hai quả một trụ.
- A1, A2, B2: trụ đá khối 1.45 m (vật liệu bê tông), `pierTnt` 2.6: ba quả một trụ. Nhìn ra ngay nhờ tầng trệt màu sáng, mạch đá to, trụ dày hơn.
Tầng trên mỗi tầng một khối (`g7uDoHead`) để ngã nguyên nhà rồi vỡ vụn.

## 4. Lời giải mẫu (15 trong 32 quả, hai đợt)
Đợt 1 (6 quả): ba cụm gạch, mỗi cụm 2 quả ở trụ giữa mặt dài (A3 +z, B1 +x, B3 +x): 24.5 %.
Đợt 2 (9 quả): ba cụm đá, mỗi cụm 3 quả ở trụ giữa mặt dài (A1 +z, A2 +x, B2 +z): 94.6 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 133 | 243 | 32 | 0 | 0 gãy, trôi 0.002 m | 24.5 → 94.6 % (15 quả) | 5/6 | 2/6 | 6/6 |

Cộng 13/18 = 72 % (`blind 6`, vai mới biết xoay như BotBench). TNT dùng trung bình: moi 28.8, thuong 30.7, gioi 26.3. Năm ván thua: 82.9, 81.1, 55.7, 49.1, 46.6 %, đều vì còn một cụm đứng. Vai thường hụt nhiều nhất (2/6) vì chồng bom lên một cụm.
Hai mức đã đo ở bố cục ba đá: gạch `pierTnt` 2.0 cho 11/18, **1.8 cho 13/18 (bản này)**. Bố cục hai đá cũ: chỉnh độ chắc chung của cả sáu cụm không ra dải: chịu 1.4 quả cho 17/18, 1.7 quả cho 17/18, 1.9 quả cho 12/18 (vai thường 1/6), 2.0 quả cho 7/18, bản gốc chịu dưới một quả cho 18/18.

## 6. Tự phá
- **Nửa số bom (16 quả) trong một đợt:** 40 cách rải ngẫu nhiên, 0 cách thắng, cao nhất 39.4 %.
- **Lối rẻ:** dò 115 cách đặt 10 quả (31 %): cao nhất 43.1 %, 0 cách thắng.
- Mọi cụm chạm được ở góc mở hoặc sau một lần xoay; không có toà xanh nên mảnh văng không gây thua.

## 7. Rủi ro khi sang Unity
- Chân đá và chân gạch chỉ khác nhau một quả: kiểm trên Unity hai quả không hạ được cụm đá và ba quả thì hạ được.
- Nhà cao và xưởng thấp chung trụ giữa: nếu nổ chồng 4 quả làm đứt mối nối tầng trệt thì hai nửa có thể đổ riêng. Vẫn thắng được, chỉ kiểm nhìn.
- Xưởng gỗ cũng là khối `g7uDoHead` nhẹ: kiểm mảnh gỗ không văng quá xa ra ngoài bãi.

## 8. Gợi ý art
1. Khu thợ dệt buổi sáng: gạch đỏ nâu, gỗ mật ong, vải nhuộm nhiều màu phơi trên sào là điểm nhấn.
2. Ba cụm chân đá phải khác hẳn ở tầng trệt: đá khối sáng, mạch sâu, trụ dày; từ tầng hai trở lên giống các nhà kia.
3. Xưởng thấp có mái răng cưa bằng kính, ván gỗ đứng; lối đi lát đá sáng, thùng nhuộm tròn màu đậm; ngoài bãi giữ trống, không cây cao che nhà.
