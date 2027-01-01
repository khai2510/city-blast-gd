# Màn 83 · Long Gallery · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Đã dùng 2 trong 3 lần chỉnh. Lần 1: bố cục mới chạy đúng ý trên vật lý web nhưng 17/18 lượt thắng, quá dễ. Lần 2: siết trụ và làm trụ dày hơn, **chưa đo**.
Bước kế: `lv.sh 83 blind 6` (cần 70–90 %, vai giỏi không thua người mới), rồi `check` (nửa số bom một đợt phải dưới 85 %) và `export`.

Bậc **Thường (N)**. Bài **L5 thứ tự nổ**. Slot 83. Kiểu nhà mới `g7uGallery83` (file `lv/K83-gallery.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01, bố cục lần hai). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Phòng tranh bốn khối quây một sân nhỏ, chia hai cánh song song. Mỗi cánh một khối cao bên trái và một khối thấp bên phải; cờ triển lãm treo dọc thân. Giữa sân có một tháp thang, không góc nhìn nào thấy chân nó |
| Thử đầu tiên | Bắn khối thấp ở gần vì trụ mỏng, rồi cắt riêng từng khối cao: hết bom khi mới đổ ba khối |
| Khoảnh khắc "à" | Cho khối cao ngã trước, khối thấp cùng cánh bị đè sập. Bốn khối đổ rồi mới thấy tháp thang còn đứng trong sân: phải chừa bom cho nó |
| Khoảnh khắc đã mắt | Khối 60 m ngã ngang qua khối 42 m, bụi tan thì tháp thang lộ ra một mình giữa sân |
| `ftip` (thua) | **Save TNT for the court.** (5 từ) |
| `dud` | "In each wing, the tall one goes first!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai cánh song song trục x, cách nhau 4.8 m; trong mỗi cánh hai khối cách nhau 4.8 m. Tháp thang đứng đúng giao hai lối đi.
| Khối | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| A (cao, cánh sau) | (−5.8, −6.2) | 6.8 × 7.6 m | 60 m | 31 % |
| B (thấp, cánh sau) | (5.8, −6.2) | 6.8 × 7.6 m | 42 m | 21 % |
| C (cao, cánh trước) | (−5.8, 6.2) | 6.8 × 7.6 m | 50 m | 27 % |
| D (thấp, cánh trước) | (5.8, 6.2) | 6.8 × 7.6 m | 32 m | 16 % |
| Q (tháp thang) | (0, 0) | 3.8 × 3.8 m | 24 m | 4 % |
Góc xa nhất 14.3 m. Chân Q khuất ở cả bốn góc nhìn (đã dò tia): muốn đặt bom vào Q thì phải có ít nhất một khối đã đổ. Mặt +x của C lộ ở góc mở, mặt +x của A lộ sau khi xoay một nấc.
Khác màn bên: L82 là một tháp giữa vành bậc thang; L84 là bốn toà mỗi toà một mặt yếu, không có gì giấu trong sân.

## 3. Vật liệu và bảng màu
Khung bê tông kem, tường gạch bốn màu `#B5583C`, `#C98A4B`, `#8E4B43`, `#C47A52`; tháp thang đá kem `#D9CBB0`; cờ vàng `#D9A336`, lục `#2F7F86`, đỏ `#A63A3A`; mái răng cưa kính và đá phiến.
Chịu lực: A, C tám trụ 2.0 m ở tầng trệt (`stiff-tip`, hai trụ kề nhau mất thì ngã, `pierTnt` 3.2 và 3.1, mỗi trụ 3 quả); B, D trụ 1.5 m (`weak-tip`, `pierTnt` 1.6, 2 quả); Q bốn trụ 1.2 m (`weak-tip`, `pierTnt` 2.7, 3 quả). Trụ dày hơn bản đầu (1.5 và 1.2 m) để nhìn là biết chắc.

## 4. Lời giải mẫu
Đợt 1 (12 TNT): A mặt +x, 3 + 3 quả ở trụ giữa và trụ sau: A ngã lên B. C mặt +x, 3 + 3 quả ở trụ trước và trụ giữa: C ngã lên D. Còn Q đứng giữa sân.
Đợt 2 (3 TNT): Q mặt +z, 3 quả ở một trụ.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 132 | 278 | 30 | 0 gãy, trôi 0.003 m | 80.9 % → 99.2 % (12 + 3 TNT, hai đợt) | 6/6 | 5/6 | 6/6 |
**Các số trong bảng đo ở bản trụ yếu hơn** (`pierTnt` A, C 3; B, D 1; Q 2.4): cộng 17/18 = 94 %, quá dễ so với dải Thường 70–90 %. Bản trên đĩa đã siết trụ, chưa đo lại.
Nửa số bom trong một đợt: 80.7 % với 15 quả đặt tốt nhất vào chỗ nhìn thấy được, đo ở bản trụ yếu hơn (phải dưới 85 %). Không có cách nào thắng trong một đợt, vì Q chưa lộ.
Bản trước (hai cánh so le, 26 TNT) đo lại với vết nứt giữ nguyên: 11/12, và theo mô hình tính nhanh thì 4 quả trong một đợt đã có thể thắng; vì vậy dựng lại bố cục.

## 6. Tự phá (đo trên vật lý web, ở bản trụ yếu hơn)
- A ngã lên B: 35.4 %. C ngã lên D: 23.7 %. Cả hai trong một đợt: 80.9 %, dừng dưới vạch vì Q còn đứng.
- A ngã về phía sân (+z): kéo theo 70 % khối C, 40.4 %. C ngã ra sau (−z): tựa vào A rồi đứng, chỉ 3.6 % (chưa thử đổ A sau đó).
- Đánh ngược thứ tự (hai khối thấp trước, 2 quả mỗi khối): khoảng 23 % (cộng từ hai phép thử riêng), rồi vẫn phải cắt riêng hai khối cao.
- Một quả ở một trụ: 0.2 %.

## 7. Rủi ro khi sang Unity
- C ngã ra sau tựa vào A: trên Unity có thể tựa lâu hơn. Nếu thấy kẹt, nới lối giữa hai cánh lên 5.5 m. Không bớt TNT.
- Mảnh của khối cao rơi vào sân có thể làm gãy trụ Q sớm: thắng trong một đợt thì nâng `pierTnt` của Q lên 3.
- Kiểm chân Q khuất ở cả bốn góc trên khung máy thật (góc nghiêng camera 0.36).

## 8. Gợi ý art
1. Phòng tranh hiện đại: khung bê tông kem, ô gạch ấm, cửa kính cao ở tầng trệt sáng đèn.
2. Cờ triển lãm dài vàng, lục, đỏ là màu nhấn; mái răng cưa bằng kính lấy sáng.
3. Sân trong lát đá sáng, tháp thang màu kem nhạt hơn bốn khối để khi lộ ra là thấy ngay.
