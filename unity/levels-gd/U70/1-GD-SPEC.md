# Màn 70 · Crown Court · phiếu (U-301)

**Bậc:** Siêu khó (boss). **Bài:** L4 "phá phần trên trước" + L5 "thứ tự nổ".
**Chữ:** `tip` trống · `dud` "Look up: the crown is heavy!" · `ftip` **"Drop the crown before the tower."** (6 từ).

## Người chơi thấy gì
Một tháp kem 75 m đứng ở góc sau một sân gạch mở về phía camera. Gần đỉnh tháp có tầng vọng lâu hở, bốn cột mảnh sơn vàng, trên đó là vương miện đỏ đặc ruột nặng nề, gai vàng quanh vành. Hai bên sân mỗi bên một đôi nhà mái chóp. Thử đầu tiên: bắn chân tháp. Tháp đổ gọn (9–11 quả), người chơi được 70–77 % và còn ba bốn ngôi nhà. Bắn hai cột mảnh phía sân thì nhà không nhúc nhích: cả nhà tựa vào một lõi dày ở lưng, phải vòng ra sau mới thấy lõi và hai thùng nhiên liệu đỏ đứng cạnh. Bom còn lại chỉ đủ hai nhà. Nhận ra ở lượt sau: nhìn lên. Hai quả mỗi cột vọng lâu là vương miện rơi đè một đôi nhà; đợt sau ném thân tháp sang đôi kia. Khoảnh khắc đẹp: vương miện nghiêng, trượt khỏi vọng lâu và đập xuống mái nhà.
Khác màn kề: L69 mười hai nhà trọ vòng cung, L71 màn nghỉ. Khác L50, L60 (boss trước): ở đây toà nặng nhất là quả búa dùng được hai lần.

## Bố cục (toạ độ web)
Bãi (1, 1) r 19, góc xa nhất 17.5 m.
| Id | Nhà | Vị trí (x, z) | Đáy | Cao |
|---|---|---|---|---|
| T | tháp vương miện | (−5.5, −5.5) | 9 × 9 | 75 (vọng lâu ở 55) |
| E1 | nhà sân phải, gần tháp | (5.2, −7.0) | 6.2 × 6.2 | 20 |
| E2 | nhà sân phải, ngoài | (12.2, −4.2) | 6.2 × 6.2 | 22 |
| S1 | nhà sân trái, gần tháp | (−7.0, 5.2) | 6.2 × 6.2 | 22 |
| S2 | nhà sân trái, ngoài | (−4.2, 12.2) | 6.2 × 6.2 | 17 |
Lõi của đôi E ở mặt z−, của đôi S ở mặt x− (quay lưng với sân). Từ camera mở màn thấy đủ hai mặt vọng lâu, năm trụ trước của tháp và cột mảnh của bốn nhà.

## Kết cấu và màu
- T: kiểu mới `g7uCrown70` (`lv/K70-crown.js`). Tầng trệt 7.2 m: tám trụ bê tông 1.7 m (3 TNT một trụ) quanh lõi cốt thép 3 m (6 TNT). Luật `stiff-tip`, `reach 2.05`, `pierTnt 2.6`, `shove 2.5`: mất hai trong ba trụ cùng một mặt thì tháp ngả về mặt đó. Thân là ba khối bê tông liền cao 16 m, mối nối loại `core`, `sk 30`: dồn cả 26 quả vào thân cũng chỉ nứt, và vương miện rơi không kéo sập cả thân (bản thân chia chín khối 4.8 m thì 6 quả ở vọng lâu đã thắng 86–90 %, nên đã bỏ). Vọng lâu: bốn cột góc 1.4 m (2 TNT một cột). Vương miện: bê tông đặc 10.4 × 10.4 × 14 m, vành trên rỗng.
- Bốn nhà: kiểu `g7uCore64` của L64, tầng trệt 6.4 m, lõi 2.7 m ở lưng (4 TNT), hai cột mảnh 1.2 m phía sân (3 TNT một cột), hai thùng đỏ cạnh lõi, không có luật chân: còn lõi là còn đứng, mất lõi là đổ về phía lưng. Hai thùng nổ theo nên 3 quả vào lõi đã đủ.
- Sàn trệt của tháp tách bốn tấm: chỉ tấm ở góc phía sân là tầng 0, để không còn mẩu sàn "đứng" trên lõi sau khi tháp đổ.
Màu: tháp `#F4E6CC` / `#D8C39C`, gân `#FFF9EA`, băng đỏ `#A63D3A`, vàng `#E8B03A`; nhà cam đất `#E4B48C`, hồng đất `#D98C7A`, vàng rơm `#E8C88E`, be `#C9B7A0`, mái `#8C4A44`; kính xanh rêu xám `#55706C`. Không xanh dương.

## Lời giải
Hai đợt, 10 quả (38 % số TNT). Đợt 1: 2 + 2 quả vào hai cột vọng lâu mặt z+, vương miện rơi lên đôi S (37 %). Đợt 2: 3 + 3 quả vào trụ giữa và trụ sau mặt x+ của tháp, tháp nằm lên đôi E. Web: 37.2 → 88.6 %. Làm ngược lại (vương miện sang E, tháp sang S) được 64 → 91 %. Dùng 3 quả mỗi cột vọng lâu cũng được (37 → 91 %, 12 quả).

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 74 | 99 | 26 | 37.2 → 88.6 % | 2/6 (TB 81.1) | 2/6 (TB 84.1) | 3/6 (TB 80.9) |
Đo với `KEEPHP=1`. Tổng 7/18 = 39 %, không ai thắng ở đợt 1; cả 11 lượt thua nằm trong 73–83 %. TNT dùng trung bình 24.9/26 = 96 %. Ba vai bot không bao giờ thử vọng lâu, nên số này là của người chơi chưa nghĩ tới vương miện.
Đứng yên 8 s: 0 gãy, lệch 0.009 (ngưỡng 0.05).
Tự phá: ném cả tháp trước (6 quả): 71 %; rồi phá lõi S1, S2, E1 bằng 12 quả nữa: 83 %, vẫn chưa đủ. Hai cột vọng lâu 4 + 4 quả: 50 %, thêm tháp 78 %; 5 + 5 quả: 87 %, thắng ngay đợt 1 với 10 quả, bằng giá lời giải nên chấp nhận. 26 quả vào một cột vọng lâu: 0.6 %. 26 quả vào một trụ chân tháp: 73 %. Hai cột mảnh của một nhà 12 quả: 0.5 %. Lõi một nhà 26 quả: 4 %. Dồn cả 26 quả vào một chỗ bất kỳ của tháp (quét 20 chỗ, từ chân tới vọng lâu): không chỗ nào thắng, cao nhất 79 %. Bắn 8 quả một chỗ hoặc 4 + 4 quả hai trụ quanh chân tháp và nhà S1 (quét 74 cách): không cách nào thắng, gần nhất là mép sàn mặt x+ phía sau, 84 %.

## Rủi ro khi sang Unity
- Vương miện 1,500 m³ bê tông đặc trên bốn cột 1.4 m: đo đứng yên trước tiên. Nếu lún hoặc nứt thì tăng cột lên 1.6 m, không bớt khối vương miện.
- Cả hai đợt dựa vào chỗ rơi: nếu Unity ném vương miện xa hơn thì dời đôi S ra 1 m theo hướng rơi.
- Nhà không có luật chân (`none`): kiểm khi mất lõi thì nhà đổ hẳn, không treo trên hai cột mảnh.
- Hai thùng đỏ cạnh mỗi lõi phải nổ theo khi bom đặt ở lõi (bán kính 3 m).
- Unity gộp bom chồng một chỗ thành một vụ nổ mạnh hơn web: thử 11 quả vào chân tháp, tháp đổ nhưng không được kéo theo quá một đôi nhà.

## Gợi ý art
1. Vương miện đỏ gai vàng là điểm nhìn duy nhất trên trời; vọng lâu hở phải sáng và thoáng để thấy nó tựa trên bốn cột mảnh.
2. Thân tháp kem có băng đỏ dọc, vàng ở gờ; sân gạch ấm, bốn nhà mái chóp nâu đỏ khác màu tường.
3. Lưng nhà có lõi xám nâu dày và hai thùng đỏ: vòng ra sau là nhận ra ngay chỗ cần bắn.
