# Màn 84 · Four Keys · phiếu (U-301, lô L81–L90)

Bậc **Khó (H)**, vị trí 84. Bài **L1 ngắm hướng đổ**. Slot 84. Kiểu nhà mới `g7uKey84`, `g7uKeyCourt84` (file `lv/K84-keys.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT luật lối thắng rẻ, sát vạch: một cách đặt 10 quả (đúng 1/3 của 30) thắng 88.8 % trong một đợt.** Hai điều kiện kia đạt: dải 8/18 = 44 %, nửa số bom một đợt cao nhất 8.3 %. Đã hết lượt chỉnh cuối (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Bốn toà bê tông quây một sân trống: hai toà cao 62 và 46 m, hai toà thấp 20 và 11 m. Mỗi toà bọc thép tán đinh ba mặt ở tầng trệt, chỉ một mặt mở: cột bê tông trần to, và một dải màu chạy từ sảnh lên tận nóc. Bốn dải màu quay về bốn hướng khác nhau |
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
| C (dải lục) | (11.0, −7.6) | 6.2 × 6.2 m | 11.1 m | −x | – | 10 % |
| D (dải tím) | (−9.2, 6.4) | 6.6 × 6.6 m | 20 m | −z | – | 15 % |

Góc trước bên phải là sân trống lát đá. Góc xa nhất 17.7 m.
Mặt mở của A thấy ngay ở góc mở, của B thấy qua khe cạnh C; của C và D quay vào trong, phải xoay.
Khác màn bên: L83 là hai cánh song song quanh sân giấu tháp thang; L85 là sáu cụm nhà dệt.

## 3. Vật liệu và bảng màu
Bê tông `#DCD5C6`, `#EFEAE0`; thép tán đinh `#48525A`, `#2F373D`, đinh `#7D8992`; kính `#4D6468`; bốn dải: vàng `#E8B23A`, cam `#E0644A`, lục `#6AA564`, tím `#9A6DB0`.
Chịu lực: tám trụ bê tông mỗi toà, `stiff-tip`: hai trụ kề nhau mất thì toà ngã về phía đó.
| Toà | Trụ | Khe hở thật giữa hai trụ | Trụ trần chịu | Trụ bọc thép chịu |
|---|---|---|---|---|
| A | 2.15 m | 0.57 m | 3.2 quả (`pierTnt` 3.6) | 3.9 quả (b.hpK 1.22) |
| B | 2.05 m | 0.42 m, không còn kính | 3.2 quả | 3.9 quả |
| C | 1.7 m | 0.55 m | 2.6 quả (`pierTnt` 3.0) | 6.2 quả (b.hpK 2.4) |
| D | 1.8 m | 0.60 m | 2.6 quả | 6.2 quả |

Một chồng 3 quả ở giữa khe chia cho mỗi trụ khoảng 2.8 quả, nên trụ A và B phải chịu hơn mức đó; 3 + 3 quả ở hai trụ kề nhau thì mỗi trụ nhận khoảng 3.8–4 quả và gãy.
**Đính chính:** phiếu trước ghi hai cột mở cách nhau 1.7–2.0 m. Số đó đo nhầm (là bề rộng trụ). Khe thật chỉ 0.65–0.8 m, nên đề xuất "trụ chịu 2.6–2.8 quả" không đủ: 3 quả ở giữa vẫn hạ được cả A lẫn B.

## 4. Lời giải mẫu (24 trong 30 quả, ba đợt)
Đợt 1 (6 quả): A mặt +z, 3 + 3 quả ở hai cột mở kề nhau: A ngã đè D: 37.9 %.
Đợt 2 (12 quả): D mặt −z 3 + 3 quả, C mặt −x 3 + 3 quả: 47.3 %.
Đợt 3 (6 quả): B mặt +x, 3 + 3 quả: B ngã ngang qua chỗ C: 98.3 %.
Bắn B trước rồi mới tới C, D thì chỉ 85.9 % (vừa đủ thắng): gạch vụn của B đỡ nửa toà C đứng lại.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 119 | 250 | 30 | 0 | 0 gãy, trôi 0.002 m | 37.9 → 47.3 → 98.3 % (24 quả) | 0/6 | 3/6 | 5/6 |

Cộng 8/18 = 44 % (`blind 6`, dải Khó 30–50 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 30, thuong 30, gioi 29.5. Mười lượt thua: tám lượt ở 70.6–84.6 % (còn C hoặc D), hai lượt ở 20.1 và 45.6 %.
Đo lại với sáu hạt giống mới (7–12) cho đúng mức này: moi 2/6, thuong 2/6, gioi 4/6, cũng 8/18. Gộp 16/36 = 44 %.
Lượt chỉnh cuối đã đo 16 mức (độ chắc, độ dày trụ, cột giữa mảnh hơn, mặt mở chỉ còn hai cột, toà lục dài hơn, chiều cao C). Chiều cao C quyết định dải: với cùng bộ trụ này, C 10 m cho 11/18, 10.6 m cho 11/18, **11.1 m cho 8/18 (bản này)**, 11.6 m cho 4/18. Một mét của C đổi gần nửa số lượt thắng, vì A, B, D đổ hết mà C còn đứng thì điểm nằm ngay 84–86 %.

## 6. Tự phá (đo trên vật lý web)
- **Lối rẻ nhất khi cố ý tìm: 10 quả một đợt, 88.8 %** (đúng 1/3 số bom). A 4 quả ở tấm kính bên phải của mặt +z, rồi B 3 + 3 quả ở cột giữa và cột trước của mặt +x. Cùng chỗ đó mà đặt B trước A thì chỉ 81 %.
- Đã bắn 176 cách từ 10 quả trở xuống: 16 cách hạ A bằng một chồng và B bằng hai chồng (1 cách thắng, 15 cách còn lại cao nhất 84 %), và 160 trong 508 cách ghép mỗi toà một chồng (0 cách thắng, cao nhất 84.5 %).
- Chỉ 8 quả đã lên 84.7 % (A 4 quả ở kính, B 4 quả nhét vào khe cạnh cột giữa), nên lối này chỉ cách vạch thắng 0.3 điểm. Trên Unity có thể thành thắng.
- Nửa số bom (15 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 8.3 %, 0 cách thắng. 15 quả tốt nhất của lời giải dồn một đợt (A 6, B 6, D 3): 81.6 %.
- Bot 36 lượt không lượt nào thắng ở đợt 1.
- Bản trước còn rẻ hơn số đã báo: đo lại thấy 6 quả một đợt (A 3, B 3 ở giữa khe) thắng 87 % ở một trong bốn cách đặt, không phải 9 quả.
- **Ý tưởng chữa (đã đo một nửa):** hai toà cao chiếm 76 % khối lượng nên đổ cả hai là đã 80–84 %. Kéo toà lục dài thành 10 × 6.2 m thì 8 quả hạ A và B chỉ còn 74–80 %, xa vạch hơn, nhưng dải tụt còn 2–3/18. Muốn dùng thì phải nới trụ của C và D cho hai quả là gãy, rồi đo lại từ đầu.

## 7. Rủi ro khi sang Unity
- Dải rất nhạy: nhiều lượt dừng ở 83–86 %. Unity chỉ lệch một, hai phần trăm là tỉ lệ thắng đổi hẳn, nên phải đo `blind` trên Unity trước khi chốt bậc.
- Khe 0.42 m ở chân B đủ rộng để nhét bom vào giữa hai trụ. Nếu trên Unity ngón tay không đặt được vào khe thì B khó hơn web.
- Bốn quả chồng thành một vụ có thể làm đứt mối nối tầng trệt dù trụ thép còn: kiểm một chồng 4 quả ở mặt thép của A không làm A tự đổ.
- A ngã đè D để lại chân D cao khoảng 6 m: nếu Unity còn nhiều hơn thì hạ D xuống 18 m.
- Độ bền trụ thép đã nhân sẵn vào `hp` của từng trụ trong bản xuất và Unity đọc thẳng `hp`, không cần trường riêng.

## 8. Gợi ý art
1. Bốn toà cùng kiểu, chỉ khác màu dải dọc và hướng dải: dải phải đậm, liền từ sảnh lên nóc, nhìn xa vẫn rõ.
2. Mặt bọc thép tối, tấm tán đinh và nẹp chéo dày; mặt mở là cột bê tông trần sáng màu, to hơn hẳn, sảnh sáng đèn phía trong.
3. Sân lát đá sáng có vạch kẻ cùng màu dải chỉ về toà sẽ bị đè; vài bồn cây thấp.
