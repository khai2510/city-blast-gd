# Màn 99 · The Overture · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L2 đổ chùm**. Web: **đạt** (01/01/2027, đo có giữ vết nứt giữa các đợt). Chưa chạy Unity.

**Vị trí trong game: 98** (tệp vẫn là L99). Nhịp khó 01/01 trưa: vị trí 99 phải rất dễ, màn này 83 % nên đổi chỗ trong nhóm; toà nhà giữ nguyên.

## 1. Người chơi thấy gì
- **Cảm giác:** bốn toà tháp hình ống đàn phong cầm, thấp dần từ trái qua phải như một nốt nhạc ngân dài.
- **Ấn tượng:** toà cao nhất ngả dọc hàng, tì vào toà bên cạnh, rồi cả hàng nằm xuống như một dãy phím đàn.
- **Thử đầu tiên:** bắn mặt trước của toà cao nhất vì nó lộ nhất. Nó ngã ra bãi trống, được 27 %, ba toà kia còn nguyên.
- **Vì sao thua:** ngã sai hướng thì mỗi toà còn lại tốn một lượt bom riêng, hết bom khi toà cao hoặc toà nhỏ còn đứng.
- **Câu thua (`ftip`):** "Drop the tallest along the row." · `dud`: "Two corner piers, side by side!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| D cao nhất | −13.4 | +3.2 | 6.0 × 6.0 m | 61.3 m |
| C | −3.8 | +3.2 | 6.0 × 6.0 m | 49.3 m |
| B | +5.8 | +3.2 | 6.0 × 6.0 m | 31.3 m |
| A nhỏ nhất | +9.4 | −9.4 | 6.0 × 6.0 m | 19.3 m |

D, C, B một hàng dọc trục x, tim cách tim 9.6 m (khe 3.6 m). A đứng lệch góc, ngoài đường đổ của hàng. Bãi (0, 0) r 18, góc xa nhất 17.5 m.
Khác màn kề và L40–L50: màn 97 (Triple Gate) ba tấm phẳng xếp hàng dọc, lớp trước che lớp sau; ở đây bốn ống tròn đứng ngang, lộ hết chân. Màn 99 (Confetti Row) là hai dãy phố thấp. Chưa màn nào có hàng tháp thấp dần với toà cuối bẻ góc.

## 3. Kết cấu và vật liệu
- Kit `K99-pipes.js`, kiểu `g7uPipe99`: bốn cột thép góc, kính và sàn thép; ba ống tròn mỗi mặt mỗi tầng; vương miện ống đàn bậc thang nghiêng lên phía trái.
- Tầng trệt: 4 trụ góc ốp đá, sảnh đóng kín bốn mặt. Trụ của D là thép, ốp đá dày gấp rưỡi ba toà kia (nhìn thấy ngay); A, B, C trụ bê tông.
- Luật đế D: `stiff-tip`, `reach 1.2`, `shove 2`, `hold 5.5`, `pierTnt 2.7` (ba quả một trụ), `force`. A, B, C: `stiff-tip`, `reach 1.2`, `shove 1.5`, `hold 2.5`, `pierTnt 1.6` (hai quả một trụ), `force`. `u70.bond 1`.
- Khối lượng: A 11 %, B 18.4 %, C 29.3 %, D 41.3 %.
- Màu: A vàng kem F1D08F, B vàng cam EBA552, C cam đỏ DC7450, D đỏ đô B24A45; ống ngà FBEFD8 xen kẽ, chân đá xám 6E6560.

## 4. Lời giải
- Đợt 1 (6 TNT): `D:x+` trụ 0 và 1 (mặt nhìn về phía hàng), mỗi trụ ba quả → 71.8 %: D, C, B nằm hết, A còn nguyên.
- Đợt 2 (6 TNT): `A:z+` trụ 0 và 1, mỗi trụ ba quả → 86.7 %.
- Đợt 1 không thắng được một mình: A đứng ngoài đường đổ.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 242 / 524 (896 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.035 m |
| TNT | 28 |
| Lời giải đợt 1 / đợt 2 | 71.8 % / 86.7 % |
| Sai cách (rải bom lên tường cả bốn toà) | 2.9 % (8 TNT, hết chỗ đặt) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 4/6, TB 76.6 %, dùng 25.0 TNT; hai ván thua 36, 37 %: toà cao nhất còn đứng |
| Chơi mù `thuong` | 5/6, TB 91.6 %, dùng 23.8 TNT; ván thua 78 % |
| Chơi mù `gioi` | 6/6, TB 89.8 %, dùng 22.7 TNT |

Cả ba vai 15/18 (83 %). Một ván `thuong` thắng ngay đợt 1 với 12 TNT (43 % số bom).
Tự phá, dồn cả 28 quả vào một trụ: D 1.4–2.1 %, C 0.7 %, B 0.7 %, A 0.7 %. Cần hai trụ cạnh nhau. Mối nối gãy lúc vào màn: 0/524.
Quét lối thắng rẻ (01/01 tối): 67 chỗ đặt 8–9 quả (dồn một chỗ 9 quả hoặc 4 + 4, 29–32 % số bom), không chỗ nào thắng đợt 1, cao nhất 73.3 %.

## 6. Rủi ro khi sang Unity
- Lời giải đợt 2 chỉ hơn mức qua 1.7 điểm. Nếu Unity hụt: thêm một quả vào mỗi trụ của A trước, rồi mới tính tới hạ `pierTnt`.
- D phải ngả nguyên khối tới khi chạm C. Trụ xa của D giữ làm bản lề 5.5 giây rồi mới gãy; nếu bản nhập không giữ cờ `force` và `hold`, hai trụ thép sẽ còn đứng và mất 3 điểm.
- Mặt `x+` của D nằm sau C khoảng một nửa ở góc mở màn; kiểm trên điện thoại xem bấm trúng hai trụ đó có dễ không.

## 7. Gợi ý vẽ cho Gemini
1. Ống đàn tròn, bóng, sọc ngà xen màu toà; miệng ống tối, xếp bậc thang để đường chóp chạy liền từ toà thấp lên toà cao.
2. Bốn toà cùng một kiểu, màu đậm dần theo chiều cao: kem, cam, cam đỏ, đỏ đô; nắng chiều hắt từ bên phải.
3. Chân đá xám dày, riêng toà cao nhất có chân to gấp rưỡi và mạch đá ngang; sảnh kính sáng đèn vàng, mái hiên vải cùng màu toà.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs` / `u301blind.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 69, commit màn `acb623ba`. Đứng yên 10 s: 524 / 524, điểm 0.02. Khung 1080×1920 x 0.227–0.771, y 0.227–0.856; 1320×2868 x 0.196–0.803, y 0.255–0.828 (đạt).
- Lời giải `Y` 2/2 (93.7 %, 93.7 %); `Yw6` LOSE 75.3 %, `Yw9` LOSE 71.6 % (3 quả dồn MỘT chân A). `m6phys 69:S` D OK(tipped); `69:T` điểm 0.1. Bot mù noise 0: 30/30, không lượt nào thắng đợt 1; noise 1: 18/18.
- **Trượt luật đợt 1 bằng lối rẻ 9/28 (≤ 1/3), đặt ở mặt nhìn thấy:** chân D (khối 153, 154) 3 + 2 và hai chân A (khối 2, 4) 2 + 2: **WIN 93.4 %**; D 3 + 3, A 2 + 1: **WIN 93.0 %**. D 2 + 2 không đổ (7.0 %). D đổ kéo B, C; A (29 khối, hp trụ 295) đổ với 2 quả chia hai chân.
- Gợi ý: A phải cần đủ 3 + 3 như lời giải (trụ A chắc hơn, nhìn thấy được), hoặc D cần nhiều hơn 3 + 2; đo lại lối "D 3 + 2, A 2 + 2" < 85 % trên Unity.
