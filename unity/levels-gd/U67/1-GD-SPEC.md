# Màn 67 · Steel Veil · phiếu (U-301)

**Bậc:** Khó. **Bài:** L1 "nhắm hướng đổ" + L6 "dồn bom chỗ cứng".
**Chữ:** `tip` trống · `dud` "Where should the tower land?" · `ftip` **"Aim the tower at the steel."** (6 từ).

## Người chơi thấy gì
Một cao ốc kính xanh ngọc khoác lưới thép trắng, lõi bê tông dày lộ ra ở góc khuất. Mặt phía nhà kính vàng đứng trên ba cột mảnh, mặt phía khối thép đứng trên hai trụ đá dày. Nhà kính vàng nhẹ; khối văn phòng thấp sẫm màu đứng trên sáu cột thép chữ I. Thử đầu tiên: bắn mấy cột mảnh của cao ốc. Cao ốc ngả về phía mất cột, đè trúng nhà kính; khối thép còn nguyên, người chơi dừng ở 63–79 %. Nhận ra: cao ốc ngả được về hai phía, nên chịu tốn bom ở trụ đá để ném nó vào khối thép; nhà kính thì sáu quả là xong. Ai vẫn muốn phá khối thép bằng bom phải chồng mười quả lên hai cột liền nhau. Khoảnh khắc đẹp: lưới thép trắng vặn mình rồi cả cao ốc nằm đè lên khối thép.
Khác màn kề: L66 khách sạn giật bậc, L68 kho lưu trữ. Khác L48 (hai tháp thép phải dồn bom): ở đây thép là cái đích để ném cao ốc vào.

## Bố cục (toạ độ web)
Bãi (0, 0) r 20, góc xa nhất 16.9 m.
| Id | Nhà | Vị trí (x, z) | Đáy | Cao | Tầng trệt |
|---|---|---|---|---|---|
| T | cao ốc kính | (−4.5, −4.5) | 10 × 10 | 62 | 7.5 |
| B | khối thép | (−4, 9) | 8.4 × 6.4 | 24 | 6.5 |
| P | nhà kính vàng | (10, −5) | 6 × 8.4 | 18 | 6 |
Từ camera mở màn: B bên trái phía trước, P bên phải phía trước, cao ốc ở giữa phía sau; thấy đủ cột cần bắn.

## Kết cấu và màu
Kiểu mới `g7uVeil67` (`lv/K67-veil.js`), dùng cho cả ba nhà.
- T: 3 cột mảnh 1.15 m ở mặt x+ (2 TNT một cột), 2 trụ đá 1.7 m ở mặt z+ (3 TNT một trụ), lõi 3.8 m ở góc sau (6 TNT). Luật `stiff-tip`, `reach 1.3`, `shove 4`, `pierTnt 1.7`: mất hai cột liền nhau thì ngả về phía đó.
- Thân T là 12 khối liền 10 × 4.5 × 10 m, mối nối loại `core`, mỗi khối chịu 12 TNT: bắn vào thân chỉ nứt, muốn đổ phải bắn chân.
- B: 6 cột thép 0.95 m (5 TNT một cột), luật `stiff-tip`, `reach 1.5`, `pierTnt 5`, `shove 2`, `force 1`: mất hai cột liền nhau mới đổ.
- P: 6 cột 1.25 m (3 TNT một cột), luật `stiff-tip`, `reach 1.3`, `pierTnt 3.4`.
- Sàn trệt của T tách bốn tấm: tấm ở góc xa lõi là tầng 0, ba tấm kia tầng 1, để không còn mẩu sàn đứng bên lõi sau khi tháp đổ.
Kính và lưới thép chỉ là hình, không có tấm kính rời nên không hút nổ.
Màu: kính xanh ngọc `#6FA8A4` / `#4B7F7E`, lưới `#F2F4F0`, lõi `#B8AE9C`; khối thép `#3F4A54` / `#8C9BA3`; nhà kính vàng `#E2B66F`. Không xanh dương.

## Lời giải
11 quả ở đợt 1 (46 % số TNT): trụ đá giữa mặt z+ của cao ốc 3 quả, cột góc mảnh cạnh nó 2 quả, hai cột phía ngoài của nhà kính vàng 3 + 3 quả. Web: 93 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 55 | 89 | 24 | 93 % | 1/6 (TB 63.8) | 1/6 (TB 72.9) | 6/6 (TB 93.3) |
Đo với `KEEPHP=1`. Tổng 8/18 = 44 %, không ai thắng ở đợt 1. 9 trong 10 lượt thua nằm trong 64–79 %; một lượt `moi` rải 24 quả lẻ khắp nơi nên chỉ được 1 %. TNT trung bình khi chơi 99 %.
Đứng yên 8 s: 0 gãy, lệch 0.033 (ngưỡng 0.05).
Tự phá: 24 quả vào một cột mảnh: 0.3 %. Trụ đá giữa 12 hoặc 24 quả: 78–79 % (cao ốc nằm lên khối thép, nhà kính còn). Lõi 24 quả: 64 %. Một cột thép 12 quả: 0.6 %. Thân cao ốc 24 quả: 72 %. Riêng nhà kính 6 quả: 6.9 %. Cột mảnh trước rồi khối thép 5 + 5 (14 quả): 66.5 → 88.3 %. Trụ đá đợt 1, nhà kính đợt 2 (11 quả): 78.2 → 92.3 %. Quét 31 cách bắn quanh chân cao ốc (8 hoặc 24 quả một điểm, 4 + 4 quả hai cột): đúng một điểm thắng, là mép sàn giữa hai trụ đá (8 quả 89 %, lấy cả hai trụ một lượt); chấp nhận vì vẫn đúng bài.

## Rủi ro khi sang Unity
- Luật chân của B cần `force 1` vì chân là thép: kiểm bản xuất có nhóm chân của B.
- Lõi và hai trụ đá có `hpK`: máu trong JSON phải cao hơn cột mảnh đúng tỉ lệ (lõi 4.3 lần, trụ đá 2.2 lần).
- Thân tháp dùng loại khối mới `g7uRcCore` (giống `g7uPtCore`, mối nối `core`): kiểm bảng vật liệu trong JSON có khối này. Cả khối 340 tấn đứng trên cột: đo đứng yên trước tiên.
- Cao ốc phải nằm trúng khối thép khi bắn trụ z+: nếu Unity ngả lệch thì dời B lại gần 1 m.

## Gợi ý art
1. Lưới thép trắng chéo ngoài lớp kính xanh ngọc là nét chính, sáng ở mép khi nắng.
2. Khối thép thấp sẫm màu, cột chữ I to có bản mã: nhìn là thấy khó phá.
3. Nhà kính vàng nhẹ, cột trắng gọn: nhìn là thấy dễ hơn khối thép.
