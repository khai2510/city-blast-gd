# Màn 82 · Terrace Ministry · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Đã dùng 1 trong 3 lần chỉnh: dựng lại bố cục, **chưa đo lần nào trên vật lý** (lượt đầu bị dừng giữa chừng).
Bước kế: thử tháp ngã khi mở từng phía và thử 15 quả trong một đợt (phải dưới 85 %); rồi `lv.sh 82 check`, `blind 6` (cần 70–90 %, vai giỏi không thua người mới) và `export`.

Bậc **Thường (N)**, sau màn Nghỉ L81. Bài **L4 mở chân rồi hạ tháp**. Slot 82. Kiểu nhà mới `g7uMinistry82`, `g7uGlassHall82` (file `lv/K82-terrace.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01, bố cục lần hai). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Toà bộ đá vôi: tháp giữa 60 m mọc lên từ một vành bậc thang có vườn trên mái, sảnh kính ở góc trước. Giữa thân tháp có một tầng trống: bốn cột tròn đỡ cả nửa trên. Chân tháp nằm sau vành, không góc nào thấy |
| Thử đầu tiên | Tìm chân tháp mà không thấy, nên bắn vào vành, hoặc bắn bốn cột ở tầng trống |
| Khoảnh khắc "à" | Đổ một bậc là lộ chân tháp: mở vành trước, hạ tháp ở đợt sau |
| Khoảnh khắc đã mắt | Nửa trên của tháp rơi xuống vườn mái, rồi thân dưới ngã ra đúng khoảng vừa mở |
| `ftip` (thua) | **Steps first, then the tower.** (5 từ) |
| `dud` | "Open the ring of steps first!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| C tháp giữa | (−3.4, −3.4) | 9 × 9 m; từ tầng trống lên 8.2 × 8.2 m | 60 m, tầng trống ở 28–34.5 m | 38 % |
| A bậc phải | (8.8, −4.55) | 7.6 × 11.3 m | 26 m | 20 % |
| B bậc trước | (−4.55, 8.8) | 11.3 × 7.6 m | 26 m | 20 % |
| W bậc trái | (−10.55, −3.25) | 4.1 × 13.5 m | 19 m | 11 % |
| N bậc sau | (−2.2, −10.55) | 11.4 × 4.1 m | 19 m | 9 % |
| G sảnh kính | (8.3, 8.3) | 6 × 6 m | 13 m | 2 % |
Đối xứng qua đường chéo về phía camera. Khe C–A và C–B 3.9 m; W và N sát tháp 0.6 m. Góc xa nhất 16.2 m. Chân C khuất ở cả bốn góc nhìn (đã dò tia): A, B dài quá mép tháp 2.3 m và sảnh kính cao 13 m bịt hai khe chéo.
Khác màn bên: L81 là mười nhà quanh sân; L83 là bốn khối quanh sân trong. Khác L56, L66 (giật bậc một phía) ở vành kín và tầng trống giữa thân tháp.

## 3. Vật liệu và bảng màu
Đá vôi `#E6DCC8`, `#F3ECDD`, chân `#A99B80`; khung đồng thau nâu `#7A6144`; kính lục xám `#4C6663`; vườn mái `#6E9F57`; chóp đồng `#7FA892`; cửa sáng `#FFE0A0`.
Chịu lực: C tám trụ bê tông 1.8 m ở tầng trệt (`stiff-tip`, hai trụ kề nhau mất thì ngã, `pierTnt` 2.4); bốn cột tầng trống 1.3 m, mỗi cột hai quả; A, B trụ 1.6 m (`weak-tip`, `pierTnt` 2.2); W, N trụ 1.5 m và G khung kính (`weak-tip`, `pierTnt` W, N 2.2; G 1). Tầng trệt cả năm khối cao bằng nhau (6.5–7 m).

## 4. Lời giải mẫu
Chưa chạy thử. Dự định:
Đợt 1 (10 TNT): hai cột tầng trống mặt +x của C, 2 + 2 quả; 2 quả ở chân B mặt +z, 2 quả ở chân W mặt −x, 2 quả ở chân N mặt −z.
Đợt 2 (6 TNT): C mặt +z (vừa lộ ra), 3 + 3 quả ở hai trụ kề nhau.
Đợt 3 (2 TNT): chân A mặt +x.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| chưa đo | chưa đo | 30 | chưa đo | chưa đo | chưa đo | chưa đo | chưa đo |
Chưa chạy `blind 6` cho bố cục này.
Nửa số bom trong một đợt: chưa đo (phải dưới 85 %). Ý đồ: không thắng được trong một đợt, vì chân tháp chưa lộ.
Bản trước (tháp đứng lộ giữa hai bậc, 28 TNT) đo lại với vết nứt giữ nguyên: 11/12, và theo mô hình tính nhanh thì 3 quả trong một đợt đã có thể thắng; vì vậy dựng lại bố cục.

## 6. Tự phá
Chưa đo.

## 7. Rủi ro khi sang Unity
- Hai quả chồng ở một cột tầng trống thành một vụ lớn: nửa trên có thể rơi thẳng xuống nóc dưới rồi đứng lại. Nếu vậy giảm `log.tnt` hoặc thu cột còn 1.1 m.
- W và N sát tháp 0.6 m: kiểm tháp ngã có bị chúng đỡ lại không; nếu kẹt, kéo chúng ra xa 0.5 m.
- Kiểm chân tháp khuất ở cả bốn góc trên khung máy thật (góc nghiêng camera 0.36).

## 8. Gợi ý art
1. Toà bộ bằng đá vôi sáng, nẹp đứng đều, khung cửa đồng nâu; vườn xanh trên vành bậc là màu nhấn.
2. Tầng trống giữa tháp phải tối và thoáng, bốn cột tròn sáng màu để nhìn ra ngay chỗ yếu.
3. Sảnh kính trước, mái kính nhọn, bên trong sáng ấm; chóp đồng lục trên đỉnh tháp.
