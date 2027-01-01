# Màn 79 · Press Tower · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)**. Bài **L2**: đổ chùm. Slot file 79. Kiểu nhà mới trong `lv/K79-press.js`: `g7uPress79` (toà báo), `g7uRotary79` (xưởng in mái răng cưa), `g7uBoiler79` (nhà nồi hơi), `g7uStack79` (ống khói). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 78** (nhịp khó 01/01 trưa: 78 là Thường, 79 phải rất dễ, nên đổi chỗ với Copper Quarter). Tên file vẫn theo số 79, nhà giữ nguyên.
Trạng thái: **ĐẠT dải trên web** (01/01, 16/18 lượt, đo kiểu mới: vết nứt giữ nguyên giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Toà báo 61 m tường gạch trong khung thép, trên nóc là một cuộn giấy khổng lồ; hai xưởng in mái răng cưa nằm nối nhau bên cạnh, cửa xuất báo mở ở tầng trệt; nhà nồi hơi và ống khói gạch cao đứng riêng phía trước |
| Thử đầu tiên | Bắn hai xưởng in thấp trước, mỗi xưởng tốn một lượt bom |
| Vì sao chưa hay | Hai xưởng nằm ngay trên đường ngã của toà báo: bắn lẻ từng nhà thì hết bom trước khi xong |
| Khoảnh khắc đã mắt | Cắt hai chân bên phải: toà báo ngã dài theo x+, đè xưởng gần, xưởng gần xô đổ xưởng xa |
| Vì sao có thể chưa xong | Nhà nồi hơi và ống khói nằm ngoài đường ngã, phải xử riêng một lượt |
| `ftip` (thua) | **Drop the tower on both halls.** (6 từ) |
| `dud` | "Line the tower up with the halls." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| T, toà báo | −12.2, −3 | 7.2 × 7.2 m | 60.8 m (chưa kể cuộn giấy) |
| H1, xưởng in gần | 0.6, −5.5 | 5.8 × 10.0 m | 15.2 m |
| H2, xưởng in xa | 7.0, −5.5 | 5.8 × 10.0 m | 15.2 m |
| V, nhà nồi hơi | −6.2, 11.2 | 5.8 × 5.8 m | 16.8 m |
| S, ống khói | −1.4, 11.8 | 2.4 × 2.4 m | 36 m |
Góc xa nhất 17.1 m. Khác màn bên (theo vị trí trong game): 77 là hai tháp canh và nhà xanh (Chapel Watch), 79 là các khối nhà thấp so le (Copper Quarter). Khác L37 (tháp cạnh ba tấm song song), L41 (tháp đè một nhà dài): ở đây hai xưởng nằm ngang đường ngã, xô nhau, và có việc thứ hai tách riêng.
Ống khói che một chân sau của toà báo ở góc mở; hai chân cần bắn (phía x+) quay về người chơi.

## 3. Vật liệu và bảng màu
Gạch đỏ `#B65A3A`, đá kem `#E8DCC2`, thép xanh xám `#47525A`, vàng máy in `#E2A32F`, kính ngọc; cuộn giấy trắng ngà `#FBF6E8` là điểm nhận ra từ xa.
Chịu lực: bốn chân gạch 2.3 m `pierTnt 3.2` (bốn quả một chân), `stiff-tip` cần mất hai chân cạnh nhau, `reach 1.5`, `hold 6` (tháp ngã nguyên thân), `shove 4`; xưởng in trụ gạch 1.2 m, nhà nồi hơi trụ 1.0 m, `weak-tip`, `pierTnt 1.8` (hai quả một trụ, nên bắn lẻ từng nhà là tốn); ống khói là khối liền.
Xưởng in phải mở cả bốn mặt tầng trệt (cửa xuất báo, chỉ có trụ): để tường ở tầng trệt thì tháp đập vào nóc chỉ làm hỏng 21–22 % mỗi xưởng, xưởng không đổ.

## 4. Lời giải mẫu (12 TNT, hai lượt)
1. T mặt x+: 4 quả chân trước, 4 quả chân sau. Toà báo ngã về x+, hai xưởng đổ theo: 59.5 %.
2. S mặt x+: 2 quả; V mặt x+: 2 quả: 94.4 %.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 131 | 263 | 26 | 0 gãy, trôi 0.003 m | 59.5 → 94.4 % (8 + 4) | 6/6 (TB 20.3 TNT) | 5/6 (TB 24.3 TNT) | 5/6 (TB 25.0 TNT) |
Chơi mù có độ lệch tay, vết nứt giữ giữa các đợt, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %).

## 6. Tự phá
- Một quả vào một chân toà báo: 0 %. Tám quả đúng hai chân: toà báo và hai xưởng xuống (59.5 %), chưa thắng.
- Hai lượt thua: một lượt toà báo ngã lệch, hai xưởng còn đứng (72.5 %); một lượt dọn hết bốn toà thấp trước rồi hết bom khi toà báo còn nguyên (29 %). Đúng bài L2.
- Không có phần sót ngoài tầm với: năm toà đều thấy chân từ ít nhất hai góc xoay. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Chân gạch chịu một khối lõi rất nặng: kiểm đứng yên 10 giây; nếu chân gạch vụn, đổi chân sang bê tông, giữ `pierTnt`.
- Toà báo phải nằm đúng hướng hai xưởng: trên PhysX tháp hay gãy giữa thân. Nếu xưởng xa không đổ, kéo hai xưởng lại gần 1 m.
- Vị trí hai xưởng nhạy: lùi x thêm khoảng 2 m (H1 ở 2.6) thì có lượt xưởng xa còn đứng. Không dời khi chỉnh khung hình.
- Cuộn giấy là hình vẽ bám khối mái: kiểm nó rơi cùng khối mái, không lơ lửng.

## 8. Gợi ý art
1. Toà báo cũ: gạch đỏ trong khung thép giằng chéo lộ ra ngoài, cửa sổ sáng đèn ca đêm, cuộn giấy trắng khổng lồ nằm trên giá thép trên nóc, tờ giấy thả xuống mặt trước chỉ có vạch, không chữ.
2. Xưởng in mái răng cưa kính và thép, cửa lớn thấy bóng máy in màu vàng.
3. Nhà nồi hơi gạch sẫm, ống khói gạch có đai đá; nền sân có đường ray nhỏ nối các xưởng.
