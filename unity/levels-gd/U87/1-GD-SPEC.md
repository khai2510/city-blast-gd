# Màn 87 · Vault House · phiếu (U-301, lô L81–L90)

Bậc **Khó (H)**, vị trí 87. Bài **L3 dọn trước mở sau + L6 dồn bom chỗ cứng**. Slot 87. Kiểu nhà mới `g7uVault87`, `g7uGuard87`, `g7uForecourt87` (file `lv/K87-vault.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01, lượt chỉnh cuối, đo với vết nứt giữ giữa các đợt như Unity): 8/18 = 44 %, nửa số bom một đợt cao nhất 66 %, lối rẻ nhất tìm được 10 trong 29 quả (34.5 %, sát vạch 1/3). Người mới 0/6. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một kho bạc thấp, vuông, bọc thép ba mặt với cửa kho tròn, nép sau hai toà chắn: tháp ngân hàng 60 m bên trái và khối đá vàng 26 m phía trước, lưng khối đá tựa hai chân thép |
| Thử đầu tiên | Bắn thẳng cửa kho tròn. Mặt thép nuốt ba quả mà không nứt |
| Khoảnh khắc "à" | Tháp ngân hàng đổ rồi mới thấy sườn kho bạc phía sau nó là cột bê tông trần và kính, lộ cả lõi thép bên trong |
| Khoảnh khắc đã mắt | Kho bạc nặng nề nghiêng rồi sụm xuống sau hai chồng bom đúng hai cột trần |
| `ftip` (thua) | **Clear a side, hit bare concrete.** (6 từ) |
| `dud` | "Steel needs a full stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| W tháp ngân hàng | (−7.1, −4) | 8 × 8 m | 60 m | 42 % |
| S khối đá phía trước | (4.3, 6.9) | 10 × 8 m | 26 m | 30 % |
| C kho bạc | (4.3, −4) | 10 × 9.2 m | 18 m | 28 % |

Khe W–C 2.4 m, khe S–C 2.3 m. Hai chân thép của khối đá đứng ngoài hai góc sau của nó (1.3 × 1.7 m, cao bằng tầng trệt). Góc xa nhất 14.3 m. Sân trước cửa kho lát đá, cọc chắn đồng; ba bồn cỏ ở góc trái (trang trí).
Mặt thép của kho: +x (có cửa tròn, thấy ngay ở góc mở), +z (sau khối đá) và −z. Mặt trần duy nhất: −x, sau tháp.
Khác màn bên: L86 là phố chợ có tháp đồng hồ; L88 là cảng có nhà xanh. Khác L54 (hai tháp, một hầm thấp phía trước) và L90 (sảnh giữa hai tháp đối xứng): ở đây kho thấp bị che hai mặt vuông góc và chỉ có một mặt yếu.

## 3. Vật liệu và bảng màu
Tháp bê tông sáng `#CDC6B8`, nẹp `#E6E0D2`; kho bạc bê tông xám `#AEB0AA`; khối đá vàng `#C9AD82`, nẹp `#E9DCC0`; thép `#59646C`, `#373F46`, `#8B979F`; đồng `#C99A3C`; kính `#49605E`; sân `#C9BEA8`.
Chịu lực:
- W: bốn trụ góc 1.95 m và bốn trụ giữa 1.4 m bằng bê tông, mỗi trụ chịu 2.7 quả (`pierTnt` 3.1): ba quả áp sát một trụ. `stiff-tip`: mất hai trụ kề nhau thì tháp ngã.
- S: trụ đá 1.95 m, mỗi trụ chịu 2.7 quả (`pierTnt` 3.1). `weak-tip`: mất một trụ phía trước là ngã về phía đó. Hàng trụ sau bọc thép (b.hpK 3) và thêm hai chân thép ngoài hai góc sau, nên khối đá chỉ ngã ra trước hoặc sang bên, không đè lên kho.
- C: trụ 1.7 m, `stiff-tip`; trụ trần chịu 1.8 quả (`pierTnt` 2.2: hai quả), trụ bọc thép nhân 4, thấy rõ bằng tấm thép và đai dày; trụ góc phía mặt trần cũng để trần.

## 4. Lời giải mẫu (13 trong 29 quả, hai đợt)
Đợt 1 (9 quả): S mặt +z, 3 quả ở trụ giữa: khối đá đổ. W mặt −x, 3 + 3 quả ở hai trụ kề nhau: tháp sụp, không chạm kho. Còn đúng kho bạc: 71.4 %.
Đợt 2 (4 quả): C mặt −x (vừa lộ ra), 2 + 2 quả ở hai cột trần kề nhau: 99.3 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 95 | 201 | 29 | 0 | 0 gãy, trôi 0.002 m | 71.4 → 99.3 % (13 quả) | 0/6 | 2/6 | 6/6 |

Cộng 8/18 = 44 % (`blind 6`, dải Khó 30–50 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 29, thuong 27, gioi 26.5. Lượt thua phần lớn dừng ở 71–76 % (còn đúng kho bạc), vài lượt ở 22–55 % (tháp chưa đổ). Độ chênh giữa các vai lớn: vai giỏi thắng hết, người mới không thắng lượt nào.
Lượt chỉnh cuối đo bốn mức (cùng bố cục, chỉ khác độ chắc và chỗ bọc thép): (a) bọc thép hàng trụ sau của khối đá, chưa có chân thép: 9/18 nhưng còn lối 9 quả một đợt 87–89.6 %; (b) khối đá đổi sang `stiff-tip`: 5/18; (c) thêm hai chân thép và kho chắc hơn: 2/18; **(d) thêm hai chân thép, kho giữ nguyên: 8/18 (bản này)**. Chọn bản tốt nhất trong bốn, mỗi vai chỉ sáu lượt, nên số thật có thể lệch vài lượt.

## 6. Tự phá (đo trên vật lý web)
- **Lối rẻ nhất khi cố ý tìm: 10 quả một đợt, 99–100 %** (34.5 % số bom, hai cách đã bắn đều thắng). W 4 quả ở tấm kính giữa hai trụ (mặt −x hoặc −z), S mặt +z 3 quả, C mặt −x 3 quả ở kính. Kho phải trúng qua khe 2.4 m sau tháp, chỉ 2 trong 31 mặt nhìn thấy được của kho là hạ được bằng 3 quả.
- Từ 9 quả trở xuống: ghép mọi chồng hạ được một toà (90 trong 137 cách đã bắn), 0 cách thắng, cao nhất 72.2 %. Không có lối bỏ qua kho bạc.
- Tháp cần ít nhất 4 quả một chỗ (6 trong 26 mặt); 3 quả không mặt nào đủ. Khối đá cần 3–4 quả (13 trong 24 mặt), không mặt nào làm hỏng kho.
- Nửa số bom (14 quả) trong một đợt, `gate.js` 40 cách rải ngẫu nhiên: cao nhất 66 %, 0 cách thắng.
- Bot 18 lượt không lượt nào thắng ở đợt 1.
- Bản trước thua ở hai chỗ này (6 quả 86.4 %, cổng 87.5 %): khối đá ngã ngược đè lên kho. Hai chân thép chặn đúng hướng đó.

## 7. Rủi ro khi sang Unity
- Khối đá không được ngã vào kho. Thử ba quả ở mặt bên của khối đá, sát góc trước: nếu nó vẫn ngã về −z và làm nứt kho thì nới khe S–C lên 3 m.
- Nổ chân khối đá (cách kho 2.3 m) có thể làm nứt luôn trụ kho: kiểm độ bền trụ kho sau đợt 1, cách chữa như trên.
- Tháp phải sụp mà không đè kho: nếu tháp chạm kho ở đợt 1 thì dời tháp ra −x thêm 0.6 m.
- Người mới 0/6 trên web: đo lại trên Unity. Đừng hạ trụ tháp xuống dưới 2.7 quả để chữa, vì khi đó 3 quả ở kính có thể đủ hạ tháp và lối 9 quả mở lại.
- Độ bền trụ thép đã nhân sẵn vào `hp` của từng trụ trong bản xuất và Unity đọc thẳng `hp`, không cần trường riêng.
- Lõi thép thấy qua kính là một khối nhẹ đứng rời trong tầng trệt: kiểm nó không đỡ sàn khi cột đã mất.

## 8. Gợi ý art
1. Kho bạc là nhân vật chính: khối vuông thấp, nặng, thép tán đinh ba mặt, cửa kho tròn có bánh lái đồng.
2. Tháp ngân hàng bê tông sáng khe cửa dọc, đai đồng mỗi đoạn; khối đá vàng mộc, cửa sổ có chấn song, tường răng cưa, hai chân thép chống lưng phải đọc ra là đồ chống đỡ.
3. Mặt trần của kho (phía sau tháp) phải khác hẳn ba mặt kia: cột trần sáng màu, kính trong, nhìn thấy lõi thép.
