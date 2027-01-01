# Màn 87 · Vault House · phiếu (U-301, lô L81–L90)

Bậc **Khó (H)**, vị trí 87. Bài **L3 dọn trước mở sau + L6 dồn bom chỗ cứng**. Slot 87. Kiểu nhà mới `g7uVault87`, `g7uGuard87`, `g7uForecourt87` (file `lv/K87-vault.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT: 6 trong 29 quả thắng được trong một đợt (86.4 %), cổng nửa số bom của `gate.js` hỏng 1 trong 40 cách (87.5 %), và người mới 0/6.** Tổng thì trong dải (6/18 = 33 %); đã dùng hết bốn lần chỉnh (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một kho bạc thấp, vuông, bọc thép ba mặt với cửa kho tròn, nép sau hai toà chắn: tháp ngân hàng 60 m bên trái và khối đá vàng 26 m phía trước |
| Thử đầu tiên | Bắn thẳng cửa kho tròn. Mặt thép nuốt ba quả mà không nứt |
| Khoảnh khắc "à" | Tháp ngân hàng đổ rồi mới thấy sườn kho bạc phía sau nó là cột bê tông trần và kính, lộ cả lõi thép bên trong |
| Khoảnh khắc đã mắt | Kho bạc nặng nề nghiêng rồi sụm xuống sau hai chồng bom đúng hai cột trần |
| `ftip` (thua) | **Clear a side, hit bare concrete.** (6 từ) |
| `dud` | "Steel needs a full stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| W tháp ngân hàng | (−7.1, −4) | 8 × 8 m | 60 m | 43 % |
| S khối đá phía trước | (4.3, 6.9) | 10 × 8 m | 26 m | 28 % |
| C kho bạc | (4.3, −4) | 10 × 9.2 m | 18 m | 29 % |

Khe W–C 2.4 m, khe S–C 2.3 m. Góc xa nhất 14.3 m. Sân trước cửa kho lát đá, cọc chắn đồng; ba bồn cỏ ở góc trái (trang trí).
Mặt thép: +x (có cửa tròn, thấy ngay ở góc mở), +z (sau khối đá) và −z. Mặt trần duy nhất: −x, sau tháp.
Khác màn bên: L86 là phố chợ có tháp đồng hồ; L88 là cảng có nhà xanh. Khác L54 (hai tháp, một hầm thấp phía trước) và L90 (sảnh giữa hai tháp đối xứng): ở đây kho thấp bị che hai mặt vuông góc và chỉ có một mặt yếu.

## 3. Vật liệu và bảng màu
Tháp bê tông sáng `#CDC6B8`, nẹp `#E6E0D2`; kho bạc bê tông xám `#AEB0AA`; khối đá vàng `#C9AD82`, nẹp `#E9DCC0`; thép `#59646C`, `#373F46`, `#8B979F`; đồng `#C99A3C`; kính `#49605E`; sân `#C9BEA8`.
Chịu lực: W tám trụ bê tông 1.8 m (`stiff-tip`, hai trụ kề nhau, `pierTnt` 2.6: ba quả một trụ); S trụ đá 1.8 m (`weak-tip`, một trụ, `pierTnt` 2.8: ba quả); C trụ 1.7 m (`stiff-tip`, hai trụ kề nhau, `pierTnt` 2.2: hai quả một trụ trần), trụ bọc thép nhân 4 (b.hpK), thấy rõ bằng tấm thép và đai dày; trụ góc phía mặt trần cũng để trần.

## 4. Lời giải mẫu (13 trong 29 quả, hai đợt)
Đợt 1 (9 quả): S mặt +z, 3 quả ở trụ giữa: khối đá đổ. W mặt −x, 3 + 3 quả ở hai trụ kề nhau: tháp sụp gần như tại chỗ, không chạm kho. Còn đúng kho bạc: 69.8 %.
Đợt 2 (4 quả): C mặt −x (vừa lộ ra), 2 + 2 quả ở hai cột trần kề nhau: 99 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 91 | 193 | 29 | 0 | 0 gãy, trôi 0.002 m | 69.8 → 99 % (13 quả) | 0/6 | 5/6 | 1/6 |

Cộng 6/18 = 33 % (`blind 6`, dải Khó 30–50 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 29, thuong 26, gioi 29. Mười hai lượt thua: mười lượt ở 70.8–74 % (còn đúng kho bạc), hai lượt ở 21–22 % (tháp chưa đổ). Vai giỏi thua vì cứ xếp bốn quả vào mặt thép đang quay về mình.
Bốn lần chỉnh: (1) 7/18, vai giỏi 3, người mới 0; (2) 2/18; **(3) 6/18 (bản này)**; (4) kéo tháp và khối đá sát kho để giấu hẳn mặt trần: 3/18, quá khó, nên quay lại bản (3).

## 6. Tự phá (đo trên vật lý web)
- **Lối rẻ nhất khi cố ý tìm: 6 quả một đợt, 86.4 %.** W mặt −z, 3 quả dán ở tấm kính giữa hai trụ; S mặt +x, 3 quả ở tấm vách: tháp và khối đá cùng đổ, kéo kho còn 62 % đổ. Chỗ trên W là 6 trong 26 mặt, trên S là 16 trong 20 mặt.
- Nửa số bom (14 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 87.5 %, 1 cách thắng; rải theo chồng 3 quả, 30 cách: 5 cách thắng. S 3 + W 6 quả cộng 5 quả ở kính hoặc phần trên của kho: 6 trong 46 mặt nhìn thấy được thắng (98–100 %).
- Không quét thêm từng cột hay thân tháp, vì lối hai chồng ở trên đã rẻ hơn.
- Bot 18 lượt không lượt nào thắng ở đợt 1.
- **Đề xuất lần sau (chưa đo):** trụ tháp nay chịu 2.2 quả, hai trụ cách nhau 1.44 m. Cho trụ chịu 2.6–2.8 quả và nới khoảng hở lên 2 m: 3 quả áp sát một trụ vẫn phá được trụ đó, còn 3 quả dán ở giữa thì không. Kho cũng nên nặng thêm để tháp cộng khối đá không tới 85 %. Lần chỉnh (4) chỉ giấu mặt trần của kho nên không bịt được lối này.

## 7. Rủi ro khi sang Unity
- Độ bền trụ thép đã nhân sẵn vào `hp` của từng trụ trong bản xuất và Unity đọc thẳng `hp`, không cần trường riêng.
- Khối đá phía trước cách kho 2.3 m: nổ chân khối đá có thể làm nứt luôn trụ kho trên Unity; nếu vậy nới khe lên 3 m.
- Tháp phải sụp mà không đè kho: lùi tháp gần kho hơn 1.4 m thì nó ngã trúng kho và được 66 % ngay bằng 6 quả. Kiểm đợt 1 trên Unity, nếu tháp chạm kho thì dời tháp ra −x thêm 0.6 m.
- Lõi thép thấy qua kính là một khối nhẹ đứng rời trong tầng trệt: kiểm nó không đỡ sàn khi cột đã mất.

## 8. Gợi ý art
1. Kho bạc là nhân vật chính: khối vuông thấp, nặng, thép tán đinh ba mặt, cửa kho tròn có bánh lái đồng.
2. Tháp ngân hàng bê tông sáng khe cửa dọc, đai đồng mỗi đoạn; khối đá vàng mộc, cửa sổ có chấn song, tường răng cưa.
3. Mặt trần của kho (phía sau tháp) phải khác hẳn ba mặt kia: cột trần sáng màu, kính trong, nhìn thấy lõi thép.
