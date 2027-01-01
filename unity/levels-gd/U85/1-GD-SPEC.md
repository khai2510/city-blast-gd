# Màn 85 · Weaver Blocks · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 85, ngay sau màn Khó L84 (theo nhịp khó mới ngày 01/01, không còn bậc Nghỉ). Bài: không. Slot 85. Kiểu nhà mới `g7uWeavers85`, `g7uDyeYard85` (file `lv/K85-weavers.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT: quá dễ cho bậc Thường, 18/18 = 100 % (dải 70–90 %).** Toà và mọi cổng khác không lỗi; lượt này Lead chỉ giao đo lại nên chưa đổi độ chắc, đề xuất có số đo ở mục 5 (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Khu thợ dệt: sáu cụm, mỗi cụm một nhà gạch cao dựa vào một xưởng gỗ thấp. Cụm sau xoay vuông góc với cụm trước như sợi đan rổ, vải nhuộm phơi trên sào |
| Thử đầu tiên | Một quả ở chân mỗi cụm. Đúng ngay: nhà cao ngã, kéo theo xưởng thấp chung tường |
| Khoảnh khắc đã mắt | Nhà cao giữa dãy sau ngã ngang, húc luôn hai cụm bên cạnh; vải, ống khói, mái kính rơi cùng lúc |
| Vì sao có thể chưa xong lượt đầu | Dồn nhiều quả vào một, hai cụm nên còn cụm chưa ai đụng |
| `ftip` (thua) | **One foot holds two houses.** (5 từ) |
| `dud` | "Every pair stands on thin brick!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Lưới 3 × 2 cụm, tâm x = −10.9 / 0 / 10.9, z = ∓5.9. Mỗi cụm 9.2 × 4.4 m gồm nhà gạch 4.6 × 4.4 m và xưởng gỗ 4.6 × 4.4 m chung tường; hướng dài đổi x, z, x, z, x, z.
| Cụm | x, z | Trục dài | Nhà gạch cao | Xưởng gỗ cao |
|---|---|---|---|---|
| A1 · A2 · A3 (dãy sau) | −10.9 · 0 · 10.9, z −5.9 | x · z · x | 23.2 · 24 · 22.3 m | 15.5 m |
| B1 · B2 · B3 (dãy trước) | −10.9 · 0 · 10.9, z 5.9 | z · x · z | 22.3 · 21.1 · 21.1 m | 15.5 m |
Góc xa nhất 17.5 m (bãi bán kính 19 m). Ba giá phơi vải, ba thùng nhuộm ở lối giữa là trang trí.
Khác màn bên: L84 là bốn toà mỗi toà một mặt yếu; L86 là tháp đầu phố chợ. Khác các màn phố nhà dân khác: L51, L91 hai dãy thẳng; L61 lưới 2 × 5; L81 vòng quanh quảng trường.

## 3. Vật liệu và bảng màu
Gạch ba màu `#A94B38`, `#C07A45`, `#8C4238`; gỗ ván đứng `#B5824E` nẹp `#7A5232`; đá `#E2D6C0`; mái đá phiến `#77716A`; mái kính lấy sáng `#A7CBD2`; vải `#C8483C`, `#E0A63A`, `#3E8C7E`, `#EFE3CC`, `#8A4E7C`; kính sáng `#FFDD8E`.
Chịu lực: trụ gạch tầng trệt dùng chung cho cả cụm, `weak-tip`, `pierTnt 1`, `shove 2`: mất một trụ là cả cụm ngã về phía đó. Tầng trên mỗi tầng một khối (`g7uDoHead`) để ngã nguyên nhà rồi vỡ vụn.

## 4. Lời giải mẫu
6 TNT, một đợt: một quả ở trụ giữa mặt dài của từng cụm (A1 +z, A2 +x, A3 +z, B1 +x, B2 +z, B3 +x).

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 133 | 243 | 32 | 0 gãy, trôi 0.003 m | 92.1 % (6 TNT, một đợt) | 6/6 | 6/6 | 6/6 |
Cộng 18/18 = 100 % (`blind 6`, đo lại 01/01; dải Thường 70–90 %). TNT dùng trung bình: moi 12.8, thuong 23.8, gioi 24.8. Lời giải mẫu thắng ngay trong một đợt với 6 trong 32 quả. Gãy lúc vào màn: 0.
**Đề xuất (đã đo, chưa áp dụng):** chưa có mức nào vào dải. `pierTnt` 2.0 (trụ 1.3 m) và 2.3 (1.4 m) đều cho 17/18; 2.5 (1.45 m) cho 12/18, vai thường chỉ 1/6; 2.6 (1.5 m) cho 7/18. Dải nằm đâu đó giữa 2.3 và 2.5, quá dốc nên dễ lệch khi sang Unity. Nên đổi kết cấu, ví dụ cho hai cụm một mặt tường đá dày, thay vì chỉ chỉnh độ chắc chung.

## 6. Tự phá
- 15 quả dồn một chỗ ở B3: 9.5 %. Một quả tốt nhất (A2 mặt +x): 29.9 %. Không có lối thắng rẻ một điểm. (Đo ở bản 30 TNT, cùng bố cục.)
- Bắn mỗi cụm một, hai quả thì thắng với 11–14 TNT: quá nhẹ cho bậc Thường.
- Mọi cụm chạm được ở góc mở hoặc sau một lần xoay; không có toà xanh nên mảnh văng không gây thua.

## 7. Rủi ro khi sang Unity
- Nhà cao và xưởng thấp chung trụ giữa: nếu nổ chồng ×4 làm đứt mối nối tầng trệt thì hai nửa có thể đổ riêng. Vẫn thắng được, chỉ kiểm nhìn.
- Xưởng gỗ cũng là khối `g7uDoHead` nhẹ: kiểm mảnh gỗ không văng quá xa ra ngoài bãi.
- Chỉnh kết cấu cho vào dải (mục 5) rồi mới đo trên Unity; không đổi số TNT.

## 8. Gợi ý art
1. Khu thợ dệt buổi sáng: gạch đỏ nâu, gỗ mật ong, vải nhuộm nhiều màu phơi trên sào là điểm nhấn.
2. Xưởng thấp có mái răng cưa bằng kính, ván gỗ đứng; nhà cao mái đá phiến, ống khói gạch chóp đá.
3. Lối đi lát đá sáng, thùng nhuộm tròn màu đậm; ngoài bãi giữ trống, không cây cao che nhà.
