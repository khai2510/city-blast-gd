# Màn 6 (H6): "Sun Steps", dỡ từ trên xuống (bước 1, GD)

Khai giao ngày 13/12: "làm cho t một hard level, theo đúng định hướng hôm bữa đến h m làm". Màn này làm theo skill `city-blast-hard-level`, `LEVEL-PROCESS.md` và `HERO-PROCESS.md`.

**Vì sao chọn kim tự tháp bậc.** Đã đối chiếu với khoảng 90 công trình đang có trong game và loại các hướng trùng:
- tháp quật đổ sảnh: trùng H2 "Watch Keep";
- tháp đôi: trùng "Sister Spires";
- đài thiên văn: trùng E05 "Star Dome";
- tháp nước: trùng E09 "High Cistern".

Khai chọn kim tự tháp bậc trong 3 hướng mới.

**Bài học (một câu): Dỡ từ trên xuống.**

Chưa màn nào trong game dạy bài này. Các màn khác dạy:
- chân;
- hướng đổ;
- thùng đỏ;
- vật liệu;
- vỏ và lõi;
- domino;
- giữ toà xanh;
- làm rơi trước.

**Cảm hứng:** kim tự tháp bậc có đền thờ trên đỉnh. Chỉ lấy dáng: không địa danh, không biểu tượng thật, tỷ lệ là của mình.

## Luật mới `load7` (engine.js, khối L06)

- **Tải:** một bậc không ăn TNT chừng nào còn một bậc cao hơn đang đứng.
  - "Đứng" nghĩa là còn ít nhất một cột đỡ chưa vỡ và chưa tụt quá 1.5 m.
  - Trạng thái này được chốt đúng lúc bấm BLAST, giống `drop7`. Vì vậy một lần nổ không bao giờ hạ được hai bậc.
- **Vòng cột:** mỗi bậc là một vòng cột quanh chu vi. Hai cột kề nhau trên vòng gãy thì cả bậc sụp thẳng xuống, các cột còn lại gãy lần lượt cách nhau 0.07 giây. Khi đó bậc bên dưới được "giải phóng".
- **Bom vào bậc đang bị đè:** chỉ có bụi. Không có chữ hay mũi tên. Câu báo khi thua: "Take it apart from the top."

## Hình khối

| Phần | Kích thước | Kết cấu | Vai |
|---|---|---|---|
| Bậc 0 (đáy) | 20 × 20 m, cao 4.2 m | 16 cột rc quanh chu vi, vách đá cát có diềm đỏ, sàn chia 2 × 2 | **phòng kho báu**: vàng, bình (trang trí) và 4 thùng đỏ. Bậc trên sụp đè thì thùng nổ: màn kết |
| Bậc 1 | 16 × 16 m, cao 4.0 m | 12 cột rc, diềm ngọc | |
| Bậc 2 | 12 × 12 m, cao 3.8 m | 8 cột rc, diềm đỏ | |
| Bậc 3 | 8.4 × 8.4 m, cao 3.6 m | 8 cột rc, diềm ngọc | |
| Đền thờ trên đỉnh | 4.8 m vuông | 4 cột đỏ rc; mái đá chạm nặng `hard7v` (drop7: phải rơi mới vỡ) | bắt đầu từ đây |

- Cầu thang lớn chạy giữa mặt trước của mọi bậc.
- Lối đi lát đá ở quảng trường phía trước.
- Toàn màn khoảng 105 khối, cao khoảng 19 m kể cả mái đền.

## Khoảnh khắc nhận ra (không chữ, không mũi tên)

1. Bom ở chân kim tự tháp: chỉ có bụi.
2. Bom ở đền trên đỉnh: đền sụp. Bậc ngay dưới giờ mới ăn bom.
3. Mỗi bậc chỉ cần hai cột kề nhau là sụp. Đặt bom rải rác thì không sụp.

## Wow

- Năm lần nổ, mỗi lần một bậc sụp thẳng xuống bậc dưới.
- Lần cuối, cả khối đè lên phòng kho báu, các thùng đỏ nổ dây chuyền và tung đống đổ.

## Vì sao không thắng một lượt

Trạng thái "đang bị đè" được chốt lúc bấm BLAST. Một lần nổ chỉ hạ được bậc cao nhất đang đứng. Đặt hết bom một lần thì chỉ đền thờ đổ, các bậc dưới đều không ăn.

## Tester (`pyrT`, bài riêng)

| Bài | Ngưỡng |
|---|---|
| oneBomb / oneWave / allFoot / footOnly | < 70 / 80 / 80 / 80 % |
| **Đúng (`top`):** mỗi lần nổ 2 TNT vào hai cột kề nhau của bậc cao nhất, rồi dọn | thắng, dư ≥ 1 TNT, ≥ 3 đợt |
| **Sai (`foot`):** đánh từ bậc thấp nhất | thua |
| Bậc | Super Hard |

## Toà phụ (thêm sau vòng tester đầu)

Hai bức tường sân bóng cổ, đối xứng hai bên phía sau (x ±15, z −13), 2 tầng, cột rc, vòng đá chạm ở mặt trong. Vai: phần dễ của màn, đổ theo luật `tip` (hai cột kề nhau thì đổ về phía đó). Ngân sách tăng từ 16 lên 28 TNT vì hai tường chiếm khoảng 30% khối lượng màn.
