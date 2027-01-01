# Màn 52 · Corner Bakery · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)**. Bài **L1 ngắm hướng đổ**. Slot 52. Hai kiểu nhà mới `g7uCorner52` (tháp góc phố), `g7uWing52` (dãy cửa hàng) trong `lv/K52-corner.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một góc phố: tiệm bánh dưới chân tháp gạch kính 62 m có cột kính tròn chạy suốt góc, hai dãy cửa hàng 4 tầng chạy lùi về hai phía, mái hiên sọc |
| Thử đầu tiên | Đánh chân tháp ở hai mặt phố đang nhìn thấy |
| Vì sao chưa được | Tháp ngã ra đường trống phía người chơi, hai dãy nhà vẫn đứng (≈ 62 %). Phải đánh từng dãy riêng, dễ hết bom |
| Cách hay | Xoay máy, đánh hai trụ mặt trong của tháp: tháp nằm dài lên một dãy nhà |
| Khoảnh khắc đã mắt | Tháp 62 m nằm dọc theo dãy cửa hàng, mái hiên và kính văng dọc cả phố |
| `ftip` (thua) | **Aim the tall one at others.** (6 từ) |
| `dud` | "It fell the wrong way!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Chữ L: tháp ở góc gần người chơi, hai dãy chạy lùi theo −x và −z, sân trong phía sau để trống.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| T tháp góc | 7.2, 7.2 | 7.2 × 7.2 m | 62.6 m |
| W dãy trái | −6.2, 7.6 | 13.2 × 5.8 m | 17.9 m |
| N dãy phải | 7.6, −6.2 | 5.8 × 13.2 m | 17.9 m |
Khe tháp – dãy 3.2 m. Góc xa nhất 16.8 m (bãi bán kính 19 m). Khối lượng: T 56 %, W 22 %, N 22 %. Chỉ còn sót: T = 27 %, W = 75 %, N = 75 %.
Khác màn bên: L51 là hai dãy nhà thấp đối mặt; L53 là ba xưởng song song.

## 3. Vật liệu và bảng màu
Gạch `#B65A40`, trụ `#8A4030`, nẹp đá `#E6DAC2`, kính `#5E8791` / `#86AEB2`, chóp xanh đồng `#4D6B5E`, hiên đỏ `#C8473A` (tháp) và xanh ngọc `#2F8A78` (dãy), biển ổ bánh vàng `#D9964A`.
Chịu lực: tháp đứng trên 4 trụ gạch 1.9 m (`stiff-tip`, mất hai trụ bất kỳ thì ngã, `pierTnt 1.4`, `shove 5`, `shoveAll 1`); dãy có 4 × 2 trụ 1.2 m (`pierTnt 1.3`, mất hai trụ cạnh nhau thì ngã).

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ mặt x− của tháp, tháp ngã dọc dãy W. Đợt 2: 2 + 2 quả ở hai trụ giữa dãy N và 2 + 2 ở phần còn lại của W.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 181 | 412 | 28 | 0 gãy, trôi 0.003 m | 67.8 → 97.8 % | 6/6 (TB 16.2 TNT) | 4/6 (TB 28 TNT) | 6/6 (TB 22.7 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Hai ván thua là người bắn chùm dồn hết hai đợt đầu vào hai dãy thấp, chưa chạm tới tháp (dừng ở 25–28 %).

## 6. Tự phá
- Một trụ tháp bị dồn hết bom thì tháp không ngã (phải mất hai trụ): không thắng bằng một điểm.
- Bắn bừa mặt phố: tháp ngã ra đường, được ≈ 62 %, còn hai dãy, vẫn đủ bom để sửa nếu không phí.
- Không toà xanh nên mảnh văng không gây thua. Mọi trụ đều chạm được khi xoay máy.

## 7. Rủi ro khi sang Unity
- Trên web máu hồi sau mỗi đợt, trên Unity thì không: người bắn rải từng quả sẽ dễ thắng hơn số ở đây. Web đang ở mép trên của dải (16/18). Nếu Unity thắng trên 9/10: tăng `pierTnt` của tháp lên 2, không bớt bom.
- Tháp cao mảnh (7.2 × 62 m): kiểm đứng yên 10 giây và kiểm tháp ngã nguyên khối, không gãy ở mối nối trệt khi nổ chồng.
- Cột kính tròn ở góc là trang trí, không chịu lực; người chơi có thể bắn vào đó và không có gì xảy ra: dòng `dud` nói đúng chuyện hướng đổ.

## 8. Gợi ý art
1. Góc phố buổi sáng mùi bánh mì: gạch ấm, kính sáng, biển ổ bánh vàng tròn treo đúng góc.
2. Hiên sọc đỏ của tiệm bánh tách khỏi hiên xanh ngọc của hai dãy để mắt nhận ra tháp là nhân vật chính.
3. Mặt phố hai bên trống và sáng (chỗ tháp dễ ngã nhầm), sân trong phía sau tối hơn một chút.
