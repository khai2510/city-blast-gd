> **REDO (D-blast-BLDG-TNT20, RULES.md v1):** this chapter plan has < 20 TNT and non-building props (water towers, cisterns, hoppers); redo from stage A before any build.

# Chặng 51–60 "Rơi trước" (10 màn mới, 07/12)

Khai 07/12: "10 màn thêm vào… theo kế hoạch đã đưa ra từ đầu… vị trí, launching cái gì, mục tiêu gì thì mày tự thêm vào".
Lịch mở khoá v2 (bảng "Booster và chướng ngại"): sau màn 50 mỗi chặng 10 màn mở một chướng ngại, theo thứ tự rơi trước → đá → thùng bẫy.
Vì vậy chặng mới là màn 51–60, dạy **Rơi trước**. Sáu màn đang ở 51–56 (High Cistern, Canal Row, Sky Saucer, Deco Needle,
Grain Elevator, Sister Spires) lùi xuống 61–66. Tổng game: 66 màn.

**Cơ chế (đã có trong engine, `L.drop7`):** khối nặng trên cao (két nước, buồng chuông, vòm) không ăn TNT khi còn đứng ở chỗ cũ.
Rơi xuống từ 1,5 m trở lên thì nứt bình thường. Một lần BLAST không vừa làm rơi vừa làm nứt nó, nên phải nổ hai đợt:
đợt 1 phá chân cho khối nặng rơi, đợt 2 phá khối nặng nằm dưới đất. Cơ chế này đang dùng ở Five Eaves (màn khó 48), chưa có thẻ dạy.
Cần thêm: thẻ "Drop it first" ở màn 51 (chữ + icon; icon nhờ scope Art).

## A1. Nhịp chặng

| # | Nhịp | Bậc | Cảm giác chính | Kỹ năng mới |
|---|---|---|---|---|
| 51 | Dạy | Thường | "Ủa, nổ vào két không ăn?" rồi "à, phải cho nó rơi" | Rơi trước: phá chân trước, phá khối nặng sau |
| 52 | Luyện | Thường | hai tháp cùng đổ, hai két rơi một lúc | Rơi trước + hướng đổ (2 chân cạnh nhau) |
| 53 | Luyện | Thường | căng tay: két rơi sát toà xanh | Rơi trước + toà xanh: chọn hướng rơi |
| 54 | Biến thể | Thường | ngạc nhiên: khối nặng nằm giữa thân, không ở đỉnh | phá phần trên trước để khối giữa rơi |
| 55 | Nghỉ | Nghỉ | phá đã tay: 10 ống khói gạch đổ rạp | không có |
| 56 | Luyện | Thường | thép không gãy: phải nhắm bệ bê tông bên dưới | Rơi trước + thép |
| 57 | Luyện | Thường | thùng đỏ đặt đúng chân: tiết kiệm một đợt | Rơi trước + thùng đỏ |
| 58 | Khó | Khó | ít bom dư, mỗi quả phải đúng | gộp: rơi trước + bê tông cốt thép + toà xanh |
| 59 | Nghỉ | Nghỉ | phá đã tay: 9 tháp đèn cảng đổ dây chuyền theo hàng chéo | không có |
| 60 | Boss | Siêu khó | tháp truyền hình 85 m, hai khối nặng xếp tầng | rơi hai tầng: khối trên rơi đè khối dưới |

Luật nhịp 4.2: không hai Khó liền nhau (58, 60 cách nhau bởi 59 nghỉ); sau Khó/Boss là nghỉ (59; sau 60 là màn 61).
Hai màn liền nhau không cùng bài học chính: 51 dạy → 52 thêm hướng → 53 thêm toà xanh → 54 vị trí khối → 56 thép → 57 thùng đỏ.

## A2. Thẻ từng màn

### 51 · Water Tower Hill (Dạy)
- **Cảm giác:** một tháp nước bê tông cao, két tròn khổng lồ trên đỉnh; người chơi đặt TNT vào két, nổ, két trơ trơ.
- **Ấn tượng:** két 300 tấn rơi thẳng xuống, nứt toác, nước bắn (hạt có sẵn).
- **Bài học:** khối nặng trên cao phải rơi trước rồi mới phá được.
- **Lần thử đầu thất bại:** nổ vào két thì két không sứt; nhìn thấy ngay là két nằm nguyên, chân còn nguyên.
- **Công trình:** tháp nước bê tông kiểu châu Âu thập niên 1930 (thân 8 cột, vòng giằng, két hình trụ có mái nón). Hai trạm bơm gạch hai bên.
- **Bố cục:** tháp giữa trục camera, hai trạm bơm đối xứng hai bên cách 14 m; bãi tròn r 20.
- **Cơ chế:** `drop7` (key `hard7v` cho két), thẻ mới "Drop it first".
- **Bom và cách thắng:** đúng: đợt 1 = 4 quả (2 chân cạnh nhau + 2 trạm bơm), đợt 2 = 3 quả vào két nằm đất → 7. Sai (bom vào két): mất 3–4 quả không ăn. TNT 10.
- **Cần kiểm tra:** két rơi có tự nứt khi chạm đất không (nếu tự nứt thì bài học "đợt 2" mất); % tính theo khối lượng: két chiếm bao nhiêu %.
- **Tester kiểm thêm:** chỉ nổ két → < 30%; phá chân rồi phá két → thắng.

### 52 · Twin Hoppers (Luyện)
- **Cảm giác:** hai tháp phễu than thép–bê tông cạnh nhau, phễu nặng trên cao.
- **Ấn tượng:** hai phễu rơi chéo vào nhau giữa bãi.
- **Bài học:** cho khối nặng rơi đúng hướng bằng 2 chân cạnh nhau.
- **Lần thử đầu thất bại:** phá chân lung tung, phễu rơi ra ngoài bãi hoặc đứng nghiêng.
- **Công trình:** tháp phễu nạp than cạnh đường ray (bê tông, phễu vát).
- **Bố cục:** hai tháp đối xứng qua trục, cách 12 m, hướng đổ vào giữa.
- **Cơ chế:** `drop7`, `stiff-tip`.
- **Bom và cách thắng:** đúng: 2+2 chân, rồi 2+2 vào phễu → 8; sai: 11+. TNT 11.
- **Cần kiểm tra:** hai phễu va nhau có tự nứt không.
- **Tester kiểm thêm:** phá chân ngoài (đổ ra ngoài) → thua.

### 53 · Clock Square (Luyện)
- **Cảm giác:** tháp đồng hồ gạch, buồng chuông nặng; trường học xanh đứng ngay hướng đổ dễ.
- **Ấn tượng:** buồng chuông rơi trúng giữa quảng trường, cách toà xanh một gang.
- **Bài học:** chọn hướng rơi tránh toà xanh.
- **Lần thử đầu thất bại:** phá chân phía trước, buồng chuông rơi đè toà xanh → thua ngay.
- **Công trình:** tháp đồng hồ toà thị chính kiểu Flemish (gạch, mái chóp, mặt đồng hồ 4 phía).
- **Bố cục:** tháp giữa, toà xanh phía trước–phải, chợ gỗ phía sau–trái (chỗ đáp đúng).
- **Cơ chế:** `drop7` + toà xanh (đã dạy 15).
- **Bom và cách thắng:** đúng 8, TNT 11.
- **Cần kiểm tra:** mảnh văng tới toà xanh (có Net thì đỡ).
- **Tester kiểm thêm:** đổ về phía toà xanh → thua.

### 54 · Vault Bank (Biến thể)
- **Cảm giác:** ngân hàng nhiều tầng, két sắt nằm ở tầng giữa, không ở đỉnh.
- **Ấn tượng:** các tầng trên sụp xuống, két giữa rơi xuyên sàn.
- **Bài học:** khối nặng ở giữa thân: phá các tầng dưới két để nó rơi.
- **Lần thử đầu thất bại:** bom vào két tầng giữa không ăn; bom vào chân thì két rơi chưa đủ 1,5 m.
- **Công trình:** ngân hàng tân cổ điển (cột đá, trán tường), két tầng 3.
- **Bố cục:** toà ngân hàng giữa, hai toà văn phòng gạch hai bên lùi sau.
- **Cơ chế:** `drop7`.
- **Bom và cách thắng:** đúng 9, TNT 12.
- **Cần kiểm tra:** két ở tầng 3 rơi đủ cao không.
- **Tester kiểm thêm:** chỉ phá tầng trệt → két hạ < 1,5 m → không nứt.

### 55 · Chimney Row (Nghỉ, phá đã tay)
- **Cảm giác:** 10 ống khói nhà máy gạch 15–25 m xếp 2 hàng, đổ rạp.
- **Ấn tượng:** cả hàng ống khói đổ dây chuyền.
- **Bài học:** không có.
- **Lần thử đầu thất bại:** hiếm.
- **Công trình:** ống khói gạch xưởng gốm (đai sắt, miệng loe).
- **Bố cục:** 2 hàng × 5, khe nhỏ hơn chiều cao để dây chuyền.
- **Cơ chế:** không mới.
- **Bom và cách thắng:** đúng 8, TNT 11.
- **Cần kiểm tra:** ≤ 450 khối cả màn (10 toà × ~40).
- **Tester kiểm thêm:** —

### 56 · Steel Tank Yard (Luyện)
- **Cảm giác:** tháp nước thép trên 4 chân thép, bệ bê tông; TNT không phá thép.
- **Ấn tượng:** cả két thép đổ ụp khi bệ vỡ.
- **Bài học:** thép không gãy: phá bệ bê tông dưới chân thép để khối nặng rơi.
- **Lần thử đầu thất bại:** bom vào chân thép không ăn.
- **Công trình:** tháp nước thép kiểu Mỹ ("tin man", két cầu) + 2 kho.
- **Bố cục:** 2 tháp thép chéo nhau qua trục, kho ở hai góc.
- **Cơ chế:** `drop7` + thép (đã dạy 36).
- **Bom và cách thắng:** đúng 9, TNT 12.
- **Cần kiểm tra:** chân thép rơi có kéo két đủ 1,5 m.
- **Tester kiểm thêm:** chỉ bom chân thép → thua.

### 57 · Brewery Tanks (Luyện)
- **Cảm giác:** nhà máy bia, 3 bồn ủ nặng trên khung; thùng đỏ đặt sẵn ở 2 chân đúng.
- **Ấn tượng:** thùng đỏ nổ dây chuyền, 3 bồn rơi một lượt.
- **Bài học:** nhìn ra thùng đỏ đặt đúng chân thì tiết kiệm bom.
- **Lần thử đầu thất bại:** bỏ qua thùng, hết bom trước khi phá xong bồn.
- **Công trình:** xưởng bia gạch + bồn đồng.
- **Bố cục:** khung bồn một hàng ngang trục, xưởng phía sau.
- **Cơ chế:** `drop7` + thùng đỏ (đã dạy 25).
- **Bom và cách thắng:** đúng 8, TNT 11.
- **Cần kiểm tra:** thùng đỏ không tự làm rơi bồn khi chưa có bom.
- **Tester kiểm thêm:** không dùng thùng → thua sát.

### 58 · Observatory (Khó)
- **Cảm giác:** đài thiên văn bê tông cốt thép, vòm thép nặng; nhà chiếu sao xanh bên cạnh; ít bom dư.
- **Ấn tượng:** vòm khổng lồ lăn xuống bãi.
- **Bài học:** gộp: rơi trước + trụ bê tông cốt thép (nứt 3 nấc) + toà xanh.
- **Lần thử đầu thất bại:** thiếu bom vì dồn sai trụ.
- **Công trình:** đài thiên văn kiểu đầu thế kỷ 20 (thân trụ tròn, vòm bán cầu).
- **Bố cục:** đài giữa, toà xanh sau–trái, hai toà phụ trước–phải là chỗ đáp.
- **Cơ chế:** `drop7`, RC (đã có).
- **Bom và cách thắng:** đúng ~13, TNT 14.
- **Cần kiểm tra:** dải thắng 30–50%.
- **Tester kiểm thêm:** thua sát nút chiếm 50–60% số lần thua.

### 59 · Harbour Lights (Nghỉ, phá đã tay)
- **Cảm giác:** 9 tháp đèn cảng 15–25 m trên đường chéo, đổ dây chuyền.
- **Ấn tượng:** hàng đèn đổ domino theo đường chéo.
- **Bài học:** không có.
- **Lần thử đầu thất bại:** hiếm.
- **Công trình:** tháp đèn cảng thép–gạch.
- **Bố cục:** đường chéo (khác 55: hai hàng thẳng).
- **Cơ chế:** không mới.
- **Bom và cách thắng:** đúng 8, TNT 11.
- **Cần kiểm tra:** ≤ 450 khối.
- **Tester kiểm thêm:** —

### 60 · Sky Needle (Boss)
- **Cảm giác:** tháp truyền hình 85 m, hai khối nặng: buồng quan sát và đĩa ăng-ten.
- **Ấn tượng:** đĩa trên rơi đè buồng dưới, cả hai cùng rơi.
- **Bài học:** rơi hai tầng.
- **Lần thử đầu thất bại:** làm rơi một khối, khối kia còn treo.
- **Công trình:** tháp truyền hình bê tông (lấy cảm hứng tháp thập niên 60, không sao chép).
- **Bố cục:** tháp giữa trục, 4 toà thấp bốn góc.
- **Cơ chế:** `drop7`, RC.
- **Bom và cách thắng:** đúng ~15, TNT 16.
- **Cần kiểm tra:** dải 25–35%; không lặp Sky Saucer (giờ ở 63): tháp mảnh, đĩa nhỏ, không đĩa to.
- **Tester kiểm thêm:** thua sát nút.

## A3. Sơ đồ nhìn từ trên
`city-blast/levels-gd/CHAPTER-51-60-plan.png`

## A4. Luật chống lặp
- Hai màn liền nhau không cùng hình bố cục: 51 (giữa + 2 bên) · 52 (đôi đối xứng) · 53 (giữa + lệch) · 54 (giữa + 2 lùi sau) · 55 (2 hàng) · 56 (chéo) · 57 (hàng ngang) · 58 (giữa + lệch sau) · 59 (đường chéo dài) · 60 (giữa + 4 góc). Đạt.
- Mỗi toà có vai trò (chỗ đáp, chướng ngại, toà xanh); bỏ đi thì bài học đổi. Đạt trên giấy, kiểm bằng cổng khi dựng.
- Hai màn nghỉ khác nhau: 55 ống khói 2 hàng, 59 tháp đèn đường chéo.
