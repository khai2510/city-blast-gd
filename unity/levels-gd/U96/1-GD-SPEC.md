# Màn 96 · Hanging Gardens · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L4 phá trên, gỡ dưới**. Web: **chưa đạt, đang dở**. Chưa chạy Unity.

**CHƯA ĐẠT, ĐANG DỞ (tạm dừng 01/01 12:50).** Đo lại 01/01 theo cách mới (KEEPHP=1, vết nứt giữ giữa các đợt), `blind 4` chính thức, 12 lượt: **12/12 = 100 %, dễ hơn dải Thường (70–90 %)**; `thuong` thắng ngay đợt 1 với 10–11 TNT. Số trong phiếu là của bản đang nằm trong tệp.
Thử trên máy mô phỏng Node (không phải số chính thức): siết trụ, giữ bệ ba tầng → 9/11 = 82 % nhưng `gioi` 1/3 thua `moi` 4/4 (bệ lớn còn sót 10–15 m); bệ hai tầng, `pierTnt` cột vườn 1.8, P 3.3, Q 2.4 → 12/12, `gioi` 4/4 ở 85–88 %. Bước kế tiếp: bệ hai tầng, mỗi tầng cao 5.6 m (`NP96=2 HS96=5.6 KT96=1.8 KP96=3.3 KQ96=2.4 PP96=stiff`), check rồi `blind 4`. Các câu về `moi` ở mục 1 và 6 viết theo cách đo cũ, sẽ sửa khi chốt.

## 1. Người chơi thấy gì
- **Cảm giác:** hai toà văn phòng trắng quấn ban công cây xanh, đứng trên một tầng vườn hở cột mảnh, dưới cùng là bệ đá đặc.
- **Ấn tượng:** tầng vườn khuỵu, cả chồng ban công trượt nghiêng từng lớp như bộ bài rồi đổ ập lên bệ.
- **Thử đầu tiên:** đặt bom vào chân bệ. Bệ chỉ nứt (dồn cả 28 quả vào một trụ bệ được 1.1 %).
- **Vì sao thua:** trụ bệ dày; phần nặng ở trên chưa rơi. Ai chỉ phá tầng vườn thì dừng ở 74–84 %, bệ lớn còn đứng.
- **Câu thua (`ftip`):** "Drop the heavy top first." · `dud`: "The garden columns are thinner!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| P bệ lớn | −4.4 | +3.4 | 10.4 × 8.4 m, 3 tầng | 15.6 m |
| T vườn treo trên P | −4.4 | +3.4 | 9.2 × 7.2 m, ban công đua 1.5 m, 8 tầng | tới 61.8 m |
| Q bệ nhỏ | +7.6 | −6.2 | 8.0 × 7.2 m, 1 tầng | 5.2 m |
| S vườn treo trên Q | +7.6 | −6.2 | 6.8 × 6.0 m, ban công đua 1.3 m, 5 tầng | tới 36.4 m |

Hai toà trên đường chéo ngang khung, không toà nào che toà nào. Bãi (0, 0) r 18, góc xa nhất 16.2 m.
Khác màn kề và L40–L50: L95 hai dãy vuông góc quanh sân, L97 ba toà xếp hàng dọc. L47 cũng nặng đầu nhưng là một tháp và ba nhà thấp; ở đây phần nặng nằm trên tầng vườn hở, đặt bom ở độ cao 17 m.

## 3. Kết cấu và vật liệu
- Kit `K96-gardens.js`: `g7uPlinth96` (bệ đá, trụ bê tông dày, tường đặc) và `g7uGardens96` (tầng vườn hở cột mảnh, các tầng văn phòng có bồn cây bê tông nặng).
- P và T là hai `bid`, chung `bg` 9601; Q và S chung `bg` 9602: luật đế của T và S tác động ngay ở tầng vườn.
- Luật đế T, S: `crush`, `pierTnt 1.3` (một quả trúng gãy một cột). P: `stiff-tip`, `reach 2.2`, `shove 1.5`, `pierTnt 1.8`. Q: như P, `pierTnt 1.3`. Sàn bệ `dkp 2.8`. `u70.bond 1`.
- Khối lượng: P 28.7 %, T 42 %, Q 6.8 %, S 22.5 %.
- Màu: bê tông trắng ngà, mép ban công gỗ sồi, cây xanh tươi, bệ đá be, kính xám than.

## 4. Lời giải
- Đợt 1 (4 TNT): `T:z+` tầng 3 cột 0 và 1, `S:z+` tầng 1 cột 0 và 1, mỗi cột một quả → 67.2 %.
- Đợt 2 (8 TNT): `P:z+` trụ 0 và 1, `Q:z+` trụ 0 và 1, mỗi trụ hai quả → 92.6 %.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 258 / 629 (1109 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.019 m |
| TNT | 28 |
| Lời giải đợt 1 / đợt 2 | 67.2 % / 92.6 % |
| Sai cách (rải bom lên tường bệ) | 5.1 % (12 TNT, hết chỗ đặt) |
| Chơi mù `moi` (`blind 4`, NOISE=1, KEEPHP=1) | 4/4, TB 92.3 %, dùng 13.5 TNT |
| Chơi mù `thuong` | 4/4, TB 91.6 %, dùng 10.5 TNT (thắng ngay đợt 1) |
| Chơi mù `gioi` | 4/4, TB 86.9 %, dùng 23.3 TNT |

Cả ba vai 12/12 (100 %).
Tự phá, dồn cả 28 quả vào một chỗ: cột vườn T 54 %, cột vườn S 70.5 %, trụ bệ P 1.1 %, trụ bệ Q 17.3 %. Không chỗ nào thắng.

## 6. Rủi ro khi sang Unity
- Bài học cần đặt bom trên tầng vườn (cao 17 m). Kiểm trên điện thoại: bấm trúng cột vườn được không, có bị ban công phía trên che không.
- Phần trên rơi đè bệ tính theo sức chịu của sàn bệ (`dkp 2.8`). Unity rơi yếu hơn thì bệ P còn đứng: hạ `dkp` xuống 2.4.
- Ván `gioi` thắng sát (85–91 %). Unity khó hơn vài điểm là `gioi` thua: hạ `pierTnt` của P xuống 1.6.
- Liên kết giữa đầu bệ và cột vườn đứt sớm thì T trượt ngang thay vì rơi thẳng; vẫn đẹp, chỉ cần kiểm không văng quá mép bãi.

## 7. Gợi ý vẽ cho Gemini
1. Ban công bê tông trắng dày, mép gỗ, cây tràn qua mép thành từng cụm tròn; cây phải nhìn nặng.
2. Tầng vườn: cột tròn mảnh, sáng, khoảng hở có bụi cây; đây là chỗ mắt phải nhìn vào đầu tiên.
3. Bệ đá be khối lớn, mạch đá ngang to, cửa kính tối; nhìn là biết chắc hơn phần trên.
