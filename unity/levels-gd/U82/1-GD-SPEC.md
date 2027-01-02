# Màn 82 · Terrace Ministry · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 82. Bài **L3 dọn trước mở sau** (mở vành rồi mới hạ tháp). Slot 82. Kiểu nhà mới `g7uMinistry82`, `g7uGlassHall82` (file `lv/K82-terrace.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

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
| C tháp giữa | (−3.4, −3.4) | 9 × 9 m; từ tầng trống lên 8.2 × 8.2 m | 60 m, tầng trống ở 28–34.5 m | 35 % |
| A bậc phải | (8.8, −4.55) | 7.6 × 11.3 m | 26 m | 21 % |
| B bậc trước | (−4.55, 8.8) | 11.3 × 7.6 m | 26 m | 21 % |
| W bậc trái | (−10.55, −3.25) | 4.1 × 13.5 m | 19 m | 12 % |
| N bậc sau | (−2.2, −10.55) | 11.4 × 4.1 m | 19 m | 10 % |
| G sảnh kính | (8.3, 8.3) | 6 × 6 m | 13 m | 2 % |
Đối xứng qua đường chéo về phía camera. Khe C–A và C–B 3.9 m; W và N sát tháp 0.6 m. Góc xa nhất 16.2 m. Chân C khuất ở cả bốn góc nhìn (đã dò tia): A, B dài quá mép tháp 2.3 m và sảnh kính cao 13 m bịt hai khe chéo.
Khác màn bên: L81 là mười nhà quanh sân; L83 là bốn khối quanh sân trong. Khác L56, L66 (giật bậc một phía) ở vành kín và tầng trống giữa thân tháp.

## 3. Vật liệu và bảng màu
Đá vôi `#E6DCC8`, `#F3ECDD`, chân `#A99B80`; khung đồng thau nâu `#7A6144`; kính lục xám `#4C6663`; vườn mái `#6E9F57`; chóp đồng `#7FA892`; cửa sáng `#FFE0A0`.
Chịu lực: C tám trụ bê tông 1.8 m ở tầng trệt (`stiff-tip`, hai trụ kề nhau mất thì ngã, `pierTnt` 2.4: ba quả một trụ); bốn cột tầng trống 1.3 m, mỗi cột hai quả; A, B trụ 1.75 m (`weak-tip`, một trụ, `pierTnt` 2.6: ba quả); W, N trụ 1.6 m, `pierTnt` 2.4 (ba quả), tầng trệt là kính nên mất một trụ là cả cánh đổ ra ngoài; G một trụ một quả. Tầng trệt cả năm khối cao bằng nhau (6.5–7 m).

## 4. Lời giải mẫu (22 trong 30 quả, ba đợt)
Đợt 1 (13 quả): tầng trống của C, mặt +x, 2 + 2 quả ở hai cột: nửa trên tháp rơi xuống vườn mái. B mặt +z 3 quả, W mặt −x 3 quả, N mặt −z 3 quả, mỗi cánh một trụ: 54.7 %.
Đợt 2 (6 quả): chân C (vừa lộ ra), mặt +z, 3 + 3 quả ở hai trụ kề nhau: 68.2 %.
Đợt 3 (3 quả): A mặt +x, 3 quả ở một trụ: 89.7 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 165 | 358 | 30 | 0 | 0 gãy, trôi 0.004 m | 54.7 → 68.2 → 89.7 % (22 quả) | 5/6 | 5/6 | 4/6 |

Cộng 14/18 = 78 % (`blind 6`, dải Thường 70–90 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 27.8, thuong 29, gioi 29.5. Ở mẫu này vai giỏi kém người mới một lượt, nên chạy thêm 12 lượt mỗi vai: cộng lại vai giỏi 15/18, người mới 15/18, bằng nhau.
Ba lần chỉnh: bản đầu 11/18 vì hai cánh W, N mất chân vẫn treo trên vách tầng trệt, vai giỏi 1/6; (1) trụ cánh mảnh hơn: vai giỏi 0/6; (2) tăng lực đẩy: vai giỏi 0/6; **(3) tầng trệt hai cánh là kính, mất chân là đổ hẳn: bản này**.

## 6. Tự phá (đo trên vật lý web)
- Quét lối thắng rẻ: dồn 8 quả vào từng khối của tháp C và cánh A, 4 + 4 quả vào hai trụ gần nhau, kể cả chân C đang bị vành che, tổng 117 lần thử, **không lần nào thắng**; cao nhất 57 % (4 + 4 quả thẳng vào hai chân C).
- Nửa số bom (15 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 58.6 %; bom của lời giải dồn một đợt 16 quả 67 %, 18 quả 67.9 %.
- Cố ý tìm: mỗi cánh một chồng 3 quả đúng chỗ (12–15 quả), trộn 40 cách: không cách nào thắng, cao nhất 38.5 %, vì chân tháp C không lộ ra khi vành còn đứng. Gộp thêm nửa trên tháp rơi (2 + 2 quả ở tầng trống), 13–19 quả một đợt: 64–67 %. Chưa tìm thấy lối thắng một đợt nào.

## 7. Rủi ro khi sang Unity
- Hai quả chồng ở một cột tầng trống thành một vụ lớn: nửa trên có thể rơi thẳng xuống nóc dưới rồi đứng lại. Nếu vậy giảm `log.tnt` hoặc thu cột còn 1.1 m.
- W và N sát tháp 0.6 m: kiểm tháp ngã có bị chúng đỡ lại không; nếu kẹt, kéo chúng ra xa 0.5 m.
- Kiểm chân tháp khuất ở cả bốn góc trên khung máy thật (góc nghiêng camera 0.36).

## 8. Gợi ý art
1. Toà bộ bằng đá vôi sáng, nẹp đứng đều, khung cửa đồng nâu; vườn xanh trên vành bậc là màu nhấn.
2. Tầng trống giữa tháp phải tối và thoáng, bốn cột tròn sáng màu để nhìn ra ngay chỗ yếu.
3. Sảnh kính trước, mái kính nhọn, bên trong sáng ấm; chóp đồng lục trên đỉnh tháp.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs` / `u301blind.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 59, commit màn `9f823b9a`. Đứng yên 10 s: 358 / 358. Khung 1080×1920 x 0.239–0.761, y 0.204–0.857; 1320×2868 x 0.181–0.819, y 0.207–0.859 (đạt).
- Lời giải `Y` 2/2 (89.7 %, 94.9 %); `Yw10` LOSE 66.0 %; `Yone` (18/30, chỉ ghi) WIN 93.4 %. `m6phys 59:S` C OK(tipped). Bot mù noise 0: 29/30, không lượt nào thắng đợt 1; noise 1: 18/18.
- **Trượt luật đợt 1 bằng lối rẻ:** `m6phys 59:T` (1 quả ở lõi đỉnh tháp C, khối 37, cao 53.6 m) sập **50.8 %**. Thêm 9 quả vào chân các toà quanh (10/30 = 1/3, đặt ở mặt nhìn thấy): **đỉnh C ×1 + chân A (48) ×3 + B (74) ×3 + W (102) ×3: 82.6 / 89.4 / 90.4 % (2/3 WIN)**; đỉnh C + A, B, N (128): **WIN 87.1 %**; đỉnh C + W, A, N: 75.0 %; không có quả ở đỉnh C (A, B, W ×3 + N ×1): 32.6 %. Lối rẻ là quả ở đỉnh tháp: phần trên C đổ làm mất cả phần chiều cao của điểm.
- Gợi ý: một quả trên cao không được hạ nửa điểm; lõi đỉnh C chắc hơn (hp 1040 / khối nặng 81 t đang gãy với 1 quả) hoặc đỉnh thấp hơn, đo lại `m6phys T` < 30 % và lối "đỉnh + 3 toà" < 85 % trên Unity.
