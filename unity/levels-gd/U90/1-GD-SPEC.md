# Màn 90 · Grand Terminal · phiếu (U-301, lô L81–L90)

Bậc **Siêu khó (boss)**, vị trí 90, kết lô L81–L90. Bài **L5 thứ tự nổ + L4 phá trên gỡ dưới**. Kiểu nhà mới `g7uHeadTower90`, `g7uGrandHall90`, `g7uGoods90`, `g7uStation90` (file `lv/K90-terminal.js`). Có thùng đỏ (`tank`), không toà xanh.
Trạng thái: **đạt trên web** theo các cổng của dự án (01/01, đo với vết nứt giữ giữa các đợt như Unity). **Còn hở:** cố ý tìm thì 15 trong 32 quả thắng được trong một đợt (mục 6). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Nhà ga lớn: sảnh dài mái vòm kính nằm giữa hai tháp đồng hồ. Mỗi tháp có một tầng trống ở giữa thân, đỡ một đầu tháp nặng có đồng hồ bốn mặt. Mặt quảng trường của sảnh là trụ thép tán đinh rất dày |
| Thử đầu tiên | Hạ hai tháp bằng chân: được khoảng 66 %, sảnh ga vẫn đứng. Bắn vào trụ thép mặt trước thì mỗi trụ cần hơn mười quả |
| Khoảnh khắc "à" | Xoay ra sau: phía đường tàu trụ sảnh là bê tông trần, bốn quả một trụ, lại có một hàng thùng đỏ đứng ngay cạnh |
| Khoảnh khắc đã mắt | Đầu tháp cao rơi ngang qua mái vòm, hất luôn đầu tháp thấp; rồi cả hàng thùng đỏ nổ dây chuyền sau sảnh |
| `ftip` (thua) | **Hit the hall from the tracks.** (6 từ) |
| `dud` | "The plaza side is solid steel!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| A tháp đồng hồ cao | (−11.6, −0.8) | 7.6 × 7.6 m | 60 m, tầng trống 27–32.5 m | 34 % |
| B tháp đồng hồ thấp | (11.6, −0.8) | 7.6 × 7.6 m | 47 m, tầng trống 22–27.5 m | 28 % |
| H sảnh ga | (0, −0.8) | 14 × 10 m | 17.5 m | 24 % |
| G kho hàng | (0, −12) | 12 × 5.2 m | 15.5 m | 14 % |
| Sáu thùng đỏ | z −7.5, x từ −4.6 đến 4.6 | – | 2 m | – |

Góc xa nhất 16.1 m. Quảng trường trước, đường ray, đèn, bồn cây là trang trí.
Khác màn bên: vị trí 89 là hai dãy căn hộ bên sông; L91 là hai dãy nhà phố. Khác L54 (hai tháp sau, hầm thấp trước), L70 (một tháp đỉnh nặng giữa bốn toà), L80 (khối dài, tháp giữa): ở đây sảnh nằm giữa hai tháp, hai đầu tháp đều rơi vào giữa.

## 3. Vật liệu và bảng màu
Đá kem `#EADFC6`, `#F6EEDC`, `#B8A888`; thép lục đậm `#2F5B4C`, `#4F8A73`; đồng `#D0A042`; kính `#5A7871`, `#86A89C`; mặt đồng hồ `#FFF6DF`; gạch kho `#A9563C`; thùng đỏ giữ màu chuẩn.
Chịu lực: A, B mỗi tháp tám trụ 1.9 m (`stiff-tip`, phải mất hai trụ kề nhau, `pierTnt` 2.5 = ba quả một trụ); bốn cột tầng trống 1.5 TNT mỗi cột; H mười trụ 1.9 m (`stiff-tip`, hai trụ kề nhau, `pierTnt` 3.2; trụ thép mặt quảng trường bền gấp bốn, trụ bê tông trần phía đường tàu giữ nguyên); G trụ gạch 1.5 m, `pierTnt` 2 (hai quả).

## 4. Lời giải mẫu (24 trong 32 quả, ba đợt)
Đợt 1 (4 quả): tầng trống của A, mặt +x, 2 + 2 quả ở hai cột phía sảnh. Đầu tháp cao rơi ngang qua mái sảnh và hất luôn đầu tháp thấp: 45.9 %.
Đợt 2 (12 quả): sảnh ga mặt −z, 3 + 3 quả ở hai trụ giữa cạnh hàng thùng đỏ; thân B mặt +z, 3 + 3 quả: 73.8 %.
Đợt 3 (8 quả): chân A mặt +z, 3 + 3 quả; kho hàng mặt −z, 2 quả ở trụ giữa: 99.8 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 129 | 250 | 32 | 0 | 0 gãy, trôi 0.004 m | 45.9 → 73.8 → 99.8 % (24 quả) | 2/6 | 2/6 | 5/6 |

Cộng 9/18 = 50 % (`blind 6`, dải 30–50 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 30.8, thuong 31.0, gioi 26.7. Chín lượt thua: bảy lượt ở 73–77 %, hai lượt ở 68 %.

## 6. Tự phá
- Quét lối thắng rẻ: dồn 8 quả vào từng khối của bốn toà (118 chỗ) và 4 + 4 quả vào hai khối cạnh nhau (436 cách), tổng 554 lần thử, **không lần nào thắng**; cao nhất 72.3 % (4 + 4 quả ở hai trụ trần phía đường tàu của sảnh).
- Nửa số bom (16 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 75.4 %; đặt theo lời giải (đầu tháp A, sảnh, chân B) 74.8 %; 22 quả theo lời giải đủ cả bốn chỗ 81.5 %, vẫn thiếu kho hàng.
- **Lối rẻ nhất khi cố ý tìm: 15 quả một đợt, 98–100 %.** 3 quả dán ở tấm vách giữa hai trụ của A, 3 quả như vậy ở B, 3 + 3 quả ở hai trụ trần kề nhau của sảnh phía đường tàu, 3 quả ở chân kho. Thử sáu cách đặt, cả sáu thắng; bỏ kho (12 quả) thì 81.5 %. Gốc: trụ tháp chịu 2.1 quả, hai trụ cách nhau 1.9 m, nên một chồng 3 quả ở giữa phá cả hai. Bot 18 lượt không lượt nào gặp. Nếu muốn chặn (chưa đo): cho trụ tháp chịu 2.6–2.8 quả và dày thêm 0.1 m, để 3 quả phải áp sát từng trụ.
- Chân cả hai tháp, 12 quả: 65.8 %. Đầu tháp A cộng chân A, 10 quả: 51.9 %.
- Bốn quả ở tầng trống của A hất cả hai đầu tháp: 45.9 %. Là khoảnh khắc chính, không đủ thắng.
- Hay bực nhất: còn mỗi sảnh ga ở 73–77 % mà chỉ còn vài quả. Gần hết lượt thua rơi vào cảnh này, nên `dud` nói mặt quảng trường là thép và `ftip` chỉ sang phía đường tàu.

## 7. Rủi ro khi sang Unity
- Đầu tháp rơi vào mái vòm là khoảnh khắc chính: kiểm nó ngã về phía sảnh chứ không rơi thẳng xuống thân tháp. Nếu rơi thẳng, thu cột tầng trống còn 1.0 m.
- Kho hàng phải đổ bằng 2 quả ở trụ giữa mặt −z, hoặc theo dãy thùng đỏ: còn sót kho thì lời giải dừng ở 80 %.
- Sáu thùng đỏ nổ dây chuyền cách nhau 0.1 giây: Unity phải nối đủ sáu thùng, và sức nổ 200 / bán kính 3 m như web.
- Độ bền từng trụ sảnh đã nhân sẵn vào `hp` trong bản xuất (mặt quảng trường gấp bốn phía đường tàu) và Unity đọc thẳng `hp`, không cần trường riêng.
- Tháp và sảnh cách nhau 0.8 m: nổ chân tháp có thể làm đứt mối nối tầng trệt của sảnh; nếu vậy nới lên 1.4 m.

## 8. Gợi ý art
1. Nhà ga cổ sang trọng: đá kem, thép lục đậm tán đinh, chi tiết đồng; cửa vòm lớn có đồng hồ ở giữa.
2. Mái vòm kính có sống thép và dải sáng dọc đỉnh; hai đầu tháp bằng kính và thép, đồng hồ sáng bốn mặt.
3. Phía sau: đường ray, kho gạch mái lục, hàng thùng đỏ đứng gọn cạnh trụ trần để thấy ngay hai thứ liên quan nhau.
