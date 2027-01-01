# Màn 87 · Vault House · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Mọi mục bên dưới mô tả bản trước, chưa sửa theo file mới. Bản đó đo lại với vết nứt giữ giữa các đợt (như Unity), `blind 4`: moi 4/4, thuong 3/4, gioi 1/4 = 67 %, quá dễ so với dải Khó 30–50 % và vai giỏi thua người mới.
File `lv/L87.js` đã đổi (lần chỉnh 1 trong 3), **chưa đo**: 29 TNT; kho bạc còn 18 m; mặt thép nay là +x và +z (bền gấp 4), mặt trần là −x sau tháp và −z phía sau; khối đá vuông hơn (10 × 8 m) để khỏi kẹt nửa đứng nửa vỡ; trụ dày hơn (W 1.7, C 1.8, S 1.8 m); `pierTnt` W 2, S và C 2.8; lời giải 9 + 3 TNT.
Bước kế: thử khối đá ngã đủ bốn hướng, rồi `lv.sh 87 blind 6` (cần 30–50 %, vai giỏi không thua người mới, lượt thua phần lớn ở 70–84 %), `check`, `export`, sửa các mục dưới.


**CHƯA ĐẠT: lượt thua dừng thấp hơn mốc sát nút.** Tỉ lệ thắng 7/18 = 39 % nằm trong dải Khó, đứng yên và lời giải mẫu đều qua, nhưng chỉ 1 trong 11 lượt thua dừng ở 70–84 %, năm lượt ở 66–70 %. Đã hết 4 vòng chỉnh nên giữ bản này.
Cách sửa gợi ý: hạ kho bạc từ 21 m xuống khoảng 18 m. Khi chỉ còn kho bạc thì điểm tính theo công thức lên khoảng 72 % (chưa đo).

Bậc **Khó (H)**. Bài **L3 dọn trước mở sau + L6 dồn bom chỗ cứng**. Slot 87. Kiểu nhà mới `g7uVault87`, `g7uGuard87`, `g7uForecourt87` (file `lv/K87-vault.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một kho bạc thấp, vuông, mặt tiền thép với cửa kho tròn, nép sau hai toà chắn: tháp ngân hàng 60 m bên trái và khối đá vàng 26 m phía trước |
| Thử đầu tiên | Bắn thẳng cửa kho tròn. Mặt thép nuốt ba quả mà không nứt |
| Khoảnh khắc "à" | Hai toà chắn đổ rồi mới thấy hai sườn kho bạc là cột bê tông trần và kính, lộ cả lõi thép bên trong |
| Khoảnh khắc đã mắt | Kho bạc nặng nề sụm xuống sau một chồng bom đúng cột trần |
| `ftip` (thua) | **Clear a side, hit bare concrete.** (6 từ) |
| `dud` | "Steel needs a full stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| W tháp ngân hàng | (−7.1, −4) | 8 × 8 m | 60 m | 42 % |
| S khối đá phía trước | (4.3, 5.9) | 13 × 6.2 m | 26 m | 28 % |
| C kho bạc | (4.3, −4) | 10 × 9.2 m | 21 m, trống thép trên mái | 30 % |
Khe W–C 2.4 m, khe S–C 2.2 m. Góc xa nhất 14.1 m. Sân trước cửa kho lát đá, cọc chắn đồng; ba bồn cỏ ở góc trái (trang trí).
Mặt thép: +x (có cửa tròn, thấy ngay ở góc mở) và −z. Mặt trần: −x (sau tháp) và +z (sau khối đá).
Khác màn bên: L86 là tháp đầu phố chợ; L88 là hai dãy chung cư. Khác L54 (hai tháp, một hầm thấp phía trước) và L90 (sảnh giữa hai tháp đối xứng): ở đây kho thấp bị che hai mặt vuông góc, hai mặt kia là thép.

## 3. Vật liệu và bảng màu
Tháp bê tông sáng `#CDC6B8`, nẹp `#E6E0D2`; kho bạc bê tông xám `#AEB0AA`; khối đá vàng `#C9AD82`, nẹp `#E9DCC0`; thép `#59646C`, `#373F46`, `#8B979F`; đồng `#C99A3C`; kính `#49605E`; sân `#C9BEA8`.
Chịu lực: W tám trụ bê tông 1.5 m (`stiff-tip`, hai trụ kề nhau, `pierTnt` 1.7); S tám trụ đá (`weak-tip`, một trụ, `pierTnt` 1.7); C mười trụ 1.7 m (`weak-tip`, một trụ, `pierTnt` 2.8), trụ bọc thép nhân 2 (b.hpK), thấy rõ bằng tấm thép và năm đai dày.

## 4. Lời giải mẫu
Đợt 1 (9 TNT): S mặt +z, 3 quả ở một trụ giữa: khối đá ngã ra trước. W mặt −x, 3 + 3 quả ở hai trụ kề nhau: tháp sụp gần như tại chỗ, không chạm kho. Còn đúng kho bạc, 66.4 %.
Đợt 2 (4 TNT): C mặt +z (vừa lộ ra), 4 quả chồng ở một cột trần: kho bạc sụm. Lên 98 %.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 95 | 201 | 28 | 0 gãy, trôi 0.002 m | 66.4 % → 98 % (9 + 4 TNT, hai đợt) | 0/6 | 5/6 | 2/6 |
Cộng 7/18 = 39 % (`blind 6`, dải Khó 30–50 %). TNT dùng trung bình: moi 28, thuong 23, gioi 28. Mười một lượt thua: một lượt ở 70.5 %, năm lượt ở 66–70 % (còn đúng kho bạc), ba lượt ở 52–54 %, hai lượt ở 18 % và 35 %.

## 6. Tự phá
- 20 quả dồn một trụ thép mặt cửa kho: 18 %, chỉ kho bạc đổ. Không có lối thắng rẻ một điểm.
- Mặt thép: 5 quả chồng mới hạ được kho; 3 quả không suy suyển (đo ở bản kho mềm hơn một chút). Mặt trần +z: 2 quả không đổ, 3 quả đổ (22 %).
- Tháp ngân hàng mềm: 1 + 1 quả ở hai trụ kề nhau là sụp, 48 %. Người thuộc màn có thể thắng bằng khoảng 7 quả (2 tháp, 2 khối đá, 3 kho bạc; suy từ các phép thử riêng, chưa chạy gộp).
- Nổ cả 13 quả của lời giải trong một đợt: chưa đo.
- Đánh khối đá ở đầu hẹp −x, 2 + 2 quả chỉ vỡ 23 % khối và không ngã. Hai lượt của vai giỏi cũng dừng ở đúng mức vỡ này sau 12 quả, rồi thua ở 53 %.

## 7. Rủi ro khi sang Unity
- Độ bền trụ thép đã nhân sẵn vào `hp` của từng trụ trong bản xuất (1182 so với 591 ở trụ trần) và Unity đọc thẳng `hp`, không cần trường riêng.
- Web hồi đầy độ bền mọi trụ còn đứng trước mỗi lần nổ, Unity thì giữ nguyên vết thương (đọc từ mã hai bên, chưa chạy thử): bom lẻ rải qua nhiều đợt sẽ cộng dồn trên Unity, nên màn có thể dễ hơn số đo web. Đo lại tỉ lệ thắng trên Unity trước khi chốt bậc.
- Khối đá phía trước cách kho 2.2 m: nổ chân khối đá có thể làm nứt luôn cột trần của kho trên Unity; nếu vậy nới khe lên 3 m.
- Tháp ngã lên kho bạc chỉ làm vỡ phần trên, tầng trệt kho còn 9 m: kiểm điểm sau cú này, nếu trên 85 % thì tăng khối lượng tầng trệt.
- Lõi thép thấy qua kính là một khối nhẹ đứng rời trong tầng trệt: kiểm nó không đỡ sàn khi cột đã mất.

## 8. Gợi ý art
1. Kho bạc là nhân vật chính: khối vuông thấp, nặng, thép tán đinh, cửa kho tròn có bánh lái đồng, trống thép trên mái.
2. Tháp ngân hàng bê tông sáng khe cửa dọc, đai đồng mỗi đoạn; khối đá vàng mộc, cửa sổ có chấn song, tường răng cưa.
3. Hai sườn khuất của kho phải khác hẳn mặt tiền: cột trần sáng màu, kính trong, nhìn thấy lõi thép.
