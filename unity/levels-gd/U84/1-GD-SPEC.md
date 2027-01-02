# Màn 84 · Four Keys · phiếu (U-301, lô L81–L90)

Bậc **Khó (H)**, vị trí 84. Bài **L1 ngắm hướng đổ**. Slot 84. Kiểu nhà mới `g7uKey84`, `g7uKeyCourt84` (file `lv/K84-keys.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT, hụt sát vạch ở cổng `check`:** 15 quả (nửa số bom) tốt nhất dồn một đợt được **85.1 %**, luật là dưới 85 %. Các số khác đạt (02/01): chơi mù 6/18 = 33 % (dải 30–50 %, nửa dưới), vai giỏi 3/6, vai thường 3/6, vai mới 0/6; lối 10 quả cũ không còn (cao nhất 83.1 %). Toà lục C dài ra (6.2 × 10 m), đổi lại trụ C chỉ cần hai quả. Không bớt bom. Hết ba lần chỉnh nên dừng. Chưa thử trên Unity.
**Bước kế tiếp, chưa đo:** C cao thêm 0.2–0.3 m (11.1 → 11.4 m) để 15 quả xuống dưới vạch.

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
| A (dải vàng) | (−9.2, −8.1) | 7.6 × 7.6 m | 62 m | +z | D | 44 % |
| B (dải cam) | (1.4, −7.6) | 7.0 × 7.0 m | 46 m | +x | C | 30 % |
| C (dải lục) | (11.0, −5.5) | 6.2 × 10 m | 11.1 m | −x | – | 12 % |
| D (dải tím) | (−9.2, 6.4) | 6.6 × 6.6 m | 20 m | −z | – | 14 % |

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
| C | 1.7 m | 0.55 m | hai quả (`pierTnt` 2.1, `reach` 2.0) | (b.hpK 2.4) |
| D | 1.8 m | 0.60 m | 2.6 quả | 6.2 quả |

Một chồng 3 quả ở giữa khe chia cho mỗi trụ khoảng 2.8 quả, nên trụ A và B phải chịu hơn mức đó; 3 + 3 quả ở hai trụ kề nhau thì mỗi trụ nhận khoảng 3.8–4 quả và gãy.
**Đính chính:** phiếu trước ghi hai cột mở cách nhau 1.7–2.0 m. Số đó đo nhầm (là bề rộng trụ). Khe thật chỉ 0.65–0.8 m, nên đề xuất "trụ chịu 2.6–2.8 quả" không đủ: 3 quả ở giữa vẫn hạ được cả A lẫn B.

## 4. Lời giải mẫu (24 trong 30 quả, ba đợt)
Đợt 1 (6 quả): A mặt +z, 3 + 3 quả ở hai cột mở kề nhau: A ngã đè D: 39 %.
Đợt 2 (12 quả): D mặt −z 3 + 3 quả, C mặt −x 3 + 3 quả: 47.4 %.
Đợt 3 (6 quả): B mặt +x, 3 + 3 quả: B ngã ngang qua chỗ C: 97.5 %.
Bắn B trước rồi mới tới C, D thì chỉ 85.9 % (vừa đủ thắng): gạch vụn của B đỡ nửa toà C đứng lại.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 119 | 250 | 30 | 0 | 0 gãy, trôi 0.002 m | 39 → 47.4 → 97.5 % (24 quả) | 0/6 | 3/6 | 3/6 |

Cộng 6/18 = 33 % (`blind 6`, dải Khó 30–50 %; vai mới biết xoay như BotBench), không ai thắng ở đợt 1. TNT dùng trung bình: moi 30, thuong 30, gioi 29. Mười hai lượt thua: bốn lượt ở 73–84.3 % (còn C đứng), tám lượt ở 5–44 % (còn A hoặc B đứng, sáu lượt của vai mới).
Ba mức đo 02/01 với C dài: trụ C 2.1 và `reach` 1.25 cho 5/18; 2.6 và 2.0 cho 2/18; **2.1 và 2.0 cho 6/18 (bản này)**.
Với C ngắn cũ, chiều cao C quyết định dải (10 m 11/18, 11.1 m 8/18, 11.6 m 4/18), vì A, B, D đổ hết mà C còn đứng thì điểm nằm ngay 84–86 %.

## 6. Tự phá (đo trên vật lý web)
- **Lối 10 quả một đợt (đúng 1/3 số bom): không còn.** Lối cũ (A 4 quả ở kính, B 3 + 3 quả) nay được 79.3–83.1 %; dò thêm 134 cách: cao nhất 70.8 %. Lối 8 quả cũ còn 39.5 %.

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
