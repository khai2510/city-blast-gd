# Màn 83 · Long Gallery · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**. Bài **L5 thứ tự nổ**. Slot 83. Kiểu nhà mới `g7uGallery83` (file `lv/K83-gallery.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một phòng tranh dài bốn khối, trải ngang màn hình từ trái sang phải, chia hai cánh so le. Mỗi cánh một khối cao bên trái và một khối thấp bên phải; cờ triển lãm treo dọc thân |
| Thử đầu tiên | Bắn hai khối thấp vì trụ mỏng, một quả là đổ. Còn lại hai khối cao, mỗi khối phải cắt riêng |
| Khoảnh khắc "à" | Cho khối cao ngã trước, khối thấp cùng cánh bị đè sập, không tốn quả nào |
| Khoảnh khắc đã mắt | Khối 60 m ngã ngang qua khối 42 m rồi trải dài gần hết bãi |
| `ftip` (thua) | **Tall one first, onto its neighbour.** (6 từ) |
| `dud` | "In each wing, the tall one goes first!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai cánh song song trục x, lệch nhau 11 m theo z, nên cánh này ngã không chạm cánh kia: phải đổ hai lần.
| Khối | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| A (cao, cánh trái) | (−11.5, 5.5) | 6.8 × 7.6 m | 60 m | 33 % |
| B (thấp, cánh trái) | (−2.3, 5.5) | 6.8 × 7.6 m | 42 m | 22 % |
| C (cao, cánh phải) | (2.3, −5.5) | 6.8 × 7.6 m | 50 m | 28 % |
| D (thấp, cánh phải) | (11.5, −5.5) | 6.8 × 7.6 m | 32 m | 17 % |
Khe trong mỗi cánh 2.4 m. Góc xa nhất 17.6 m. Cả bốn khối đều lộ chân ở góc mở.
Khác màn bên: L82 là toà giật bậc đối xứng; L84 là bốn toà quây sân, mỗi toà một mặt yếu.

## 3. Vật liệu và bảng màu
Khung bê tông kem, tường gạch bốn màu `#B5583C`, `#C98A4B`, `#8E4B43`, `#C47A52`; cờ vàng `#D9A336`, lục `#2F7F86`, đỏ `#A63A3A`; mái răng cưa kính và đá phiến.
Chịu lực: A, C tám trụ 1.5 m ở tầng trệt (`stiff-tip`, hai trụ kề nhau mất thì ngã, `pierTnt` 2.1); B, D trụ 1.2 m (`weak-tip`, một trụ, một quả).

## 4. Lời giải mẫu
Đợt 1 (6 TNT): A mặt +x, 3 quả ở trụ góc trước và 3 quả ở trụ giữa: A ngã lên B.
Đợt 2 (6 TNT): C mặt +x, như trên: C ngã lên D.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 120 | 256 | 26 | 0 gãy, trôi 0.003 m | 39.2 % → 97.5 % (6 + 6 TNT, hai đợt) | 5/6 | 5/6 | 6/6 |
Cộng 16/18 = 89 % (`blind 6`, dải Thường 70–90 %). TNT dùng trung bình: moi 16, thuong 21, gioi 23. Hai lượt thua dừng ở 40 % và 48 %: còn một khối cao.
Các bản trước: bốn khối một hàng thẳng thì 4 quả ở khối đầu kéo đổ cả hàng (93.9 %), hoặc khối đầu tựa vào khối kế rồi đứng lại (5.9 %). Tách thành hai cánh so le thì mỗi cánh ngã riêng, số đo ổn định.

## 6. Tự phá
- 20 quả dồn một trụ của A: 24 %. Ba quả tốt nhất trong một đợt (B, D, A mỗi khối một quả): 23 %. Không có lối thắng rẻ một điểm.
- Đánh ngược thứ tự (hai khối thấp trước, 2 quả): 23 %, rồi vẫn phải cắt riêng hai khối cao.
- 12 quả đặt đúng cả hai khối cao trong một đợt thì thắng ngay: người đã hiểu màn có thể xong trong một đợt.
- (Các số ở mục này đo ở bản `pierTnt` 1.75, cùng bố cục, trước bản cuối.)

## 7. Rủi ro khi sang Unity
- Khe 2.4 m trong một cánh: nếu Unity khối cao chỉ tựa vào khối thấp rồi đứng lại thì nới khe lên 3 m để có đà, hoặc hạ khối thấp 4 m. Không bớt TNT.
- Hai quả chồng ở hai trụ kề nhau có thể thành một vụ lớn làm đứt cả hàng trụ mặt đó: vẫn ngã đúng hướng.
- Tấm gạch giữa hai trụ (`bkw`) kéo nhau theo: kiểm khối thấp không tự đổ khi bắn khối cao bên cạnh.

## 8. Gợi ý art
1. Phòng tranh hiện đại: khung bê tông kem, ô gạch ấm, cửa kính cao ở tầng trệt sáng đèn.
2. Cờ triển lãm dài vàng, lục, đỏ là màu nhấn; mái răng cưa bằng kính lấy sáng.
3. Sân lát đá sáng nối hai cánh, vài khối tượng thấp ngoài đường ngã; không cây cao.
