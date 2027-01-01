# Màn 84 · Four Keys · phiếu (U-301, lô L81–L90)

Bậc **Khó (H)**, vị trí 84. Bài **L1 ngắm hướng đổ**. Slot 84. Kiểu nhà mới `g7uKey84`, `g7uKeyCourt84` (file `lv/K84-keys.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT: 9 trong 30 quả thắng được trong một đợt (86.7 %), và cổng nửa số bom của `gate.js` hỏng 1 trong 40 cách (91.5 %).** Dải thắng thì đạt (7/18 = 39 %); đã dùng hết bốn lần chỉnh (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Bốn toà bê tông quây một sân trống: hai toà cao 62 và 46 m, hai toà thấp 20 và 11.6 m. Mỗi toà bọc thép tán đinh ba mặt ở tầng trệt, chỉ một mặt mở: sảnh kính, cột trần, và một dải màu chạy từ sảnh lên tận nóc. Bốn dải màu quay về bốn hướng khác nhau |
| Thử đầu tiên | Bắn mặt gần mình nhất. Trúng mặt thép thì hai quả không suy suyển |
| Khoảnh khắc "à" | Dải màu chỉ mặt yếu, và mặt yếu nào cũng quay về phía toà mà nó đè được |
| Khoảnh khắc đã mắt | Toà vàng 62 m ngã đè toà tím, toà cam 46 m ngã ngang qua toà lục |
| `ftip` (thua) | **Drop each tower on its neighbor.** (6 từ) |
| `dud` | "The open side shows the way!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao | Mặt mở | Ngã vào | Khối lượng |
|---|---|---|---|---|---|---|
| A (dải vàng) | (−9.2, −8.1) | 7.6 × 7.6 m | 62 m | +z | D | 45 % |
| B (dải cam) | (1.4, −7.6) | 7.0 × 7.0 m | 46 m | +x | C | 31 % |
| C (dải lục) | (11.0, −7.6) | 6.2 × 6.2 m | 11.6 m | −x | – | 10 % |
| D (dải tím) | (−9.2, 6.4) | 6.6 × 6.6 m | 20 m | −z | – | 14 % |

Góc trước bên phải là sân trống lát đá. Góc xa nhất 17.7 m.
Mặt mở của A thấy ngay ở góc mở, của B thấy qua khe cạnh C; của C và D quay vào trong, phải xoay.
Khác màn bên: L83 là hai cánh song song quanh sân giấu tháp thang; L85 là sáu cụm nhà dệt.

## 3. Vật liệu và bảng màu
Bê tông `#DCD5C6`, `#EFEAE0`; thép tán đinh `#48525A`, `#2F373D`, đinh `#7D8992`; kính `#4D6468`; bốn dải: vàng `#E8B23A`, cam `#E0644A`, lục `#6AA564`, tím `#9A6DB0`.
Chịu lực: tám trụ bê tông mỗi toà, `stiff-tip`: hai trụ kề nhau mất thì toà ngã về phía đó. Trụ A 2.0 m, B 1.9 m (`pierTnt` 2.5), C 1.6 m, D 1.7 m (`pierTnt` 2.8): cột trần ở mặt mở cần ba quả; trụ bọc thép nhân 1.5 ở A, B và 2.6 ở C, D (b.hpK), nhìn thấy bằng tấm thép và nẹp dày.

## 4. Lời giải mẫu (24 trong 30 quả, ba đợt)
Đợt 1 (6 quả): A mặt +z, 3 + 3 quả ở hai cột mở kề nhau: A ngã đè D: 39.4 %.
Đợt 2 (6 quả): B mặt +x, 3 + 3 quả: B ngã ngang qua C: 80.8 %, còn đúng hai chân thấp.
Đợt 3 (12 quả): D mặt −z 3 + 3 quả, C mặt −x 3 + 3 quả: 99.2 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 121 | 256 | 30 | 0 | 0 gãy, trôi 0.002 m | 39.4 → 80.8 → 99.2 % (24 quả) | 3/6 | 1/6 | 3/6 |

Cộng 7/18 = 39 % (`blind 6`, dải Khó 30–50 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 28.7, thuong 29, gioi 30. Mười một lượt thua: mười lượt ở 70–84.5 % (còn một chân toà thấp), một lượt ở 45 %.
Bốn lần chỉnh, chỉ đổi chiều cao C và độ dày trụ: C 13 m cho 4/18; **C 11.6 m cho 7/18 (bản này)**; C 11 m cho 5/18; C 10 m với trụ A, B chắc hơn cho 11/18; C 10 m với mọi trụ chắc hơn cho 2/18.

## 6. Tự phá (đo trên vật lý web)
- **Lối rẻ nhất khi cố ý tìm: 9 quả một đợt, 86.7 %.** Ba chồng 3 quả dán ở tấm kính giữa hai cột mở: A mặt −x, B mặt +x, D mặt −z. Chồng ở giữa với tới cả hai cột, nên 3 quả là đủ hạ một toà (A 7 trong 34 mặt, B 5 trong 30, D 2 trong 37; C không mặt nào tới 6 quả). Chỉ A và B (6 quả) đã 83.3 %.
- Nửa số bom (15 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 91.5 %, 1 cách thắng; bom của lời giải dồn một đợt 15 quả 80.6 %; rải theo chồng 3 quả, 30 cách: 1 cách thắng.
- Không quét thêm từng cột hay thân tháp, vì lối ba chồng ở trên đã rẻ hơn.
- Bot 18 lượt không lượt nào thắng ở đợt 1: lỗi này người chơi giỏi mới gặp.
- **Đề xuất lần sau (chưa đo):** cột mặt mở nay chịu 2.1 quả, hai cột cách nhau 1.7–2.0 m. Cho cột chịu 2.6–2.8 quả và dày thêm 0.1–0.2 m: 3 quả áp sát một cột vẫn phá được cột đó, còn 3 quả dán ở giữa (tới mỗi cột khoảng 2.2–2.3 quả) thì không. Giữ nguyên số TNT và lời giải.

## 7. Rủi ro khi sang Unity
- Độ bền trụ thép đã nhân sẵn vào `hp` của từng trụ trong bản xuất và Unity đọc thẳng `hp`, không cần trường riêng.
- Bốn quả chồng thành một vụ có thể làm đứt mối nối tầng trệt dù trụ thép còn: kiểm một chồng 4 quả ở mặt thép của A không làm A tự đổ.
- A ngã đè D để lại chân D cao 7 m: nếu Unity còn nhiều hơn thì hạ D xuống 18 m.
- Lượt thua dồn sát vạch (70–84 %): chênh vài phần trăm ở Unity là đổi tỉ lệ thắng nhiều, nên đo lại `blind` trên Unity trước khi chốt bậc.

## 8. Gợi ý art
1. Bốn toà cùng kiểu, chỉ khác màu dải dọc và hướng dải: dải phải đậm, liền từ sảnh lên nóc, nhìn xa vẫn rõ.
2. Mặt bọc thép tối, tấm tán đinh và nẹp chéo dày; mặt mở sáng đèn, kính trong, cột bê tông trần.
3. Sân lát đá sáng có vạch kẻ cùng màu dải chỉ về toà sẽ bị đè; vài bồn cây thấp.
