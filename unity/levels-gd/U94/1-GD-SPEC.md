# Màn 94 · Steel Lattice · phiếu (U-301)

Bậc: **Khó (H)**. Bài: **L6 dồn bom vào chỗ cứng**. Web: **chưa đạt, đang dở**. Chưa chạy Unity.

**CHƯA ĐẠT, ĐANG DỞ (tạm dừng 01/01 12:50).** Đo lại 01/01 theo cách mới (KEEPHP=1, vết nứt giữ giữa các đợt), `blind 4` chính thức, 12 lượt: **9/12 = 75 %, dễ hơn dải Khó (30–50 %)**, và `gioi` 3/4 thua `moi` 4/4. Số trong phiếu là của bản đang nằm trong tệp.
Thử trên máy mô phỏng Node (không phải số chính thức) với P, Q phải gãy hai trụ cạnh nhau (`PB94=stiff`): `pierTnt` P, Q 2.4 → 3/11 = 27 %; 2.0 → 6/11 = 55 % (lời giải 63.7 → 87.7 %, 20 TNT); phần lớn ván thua ở 71–82 %. Bước kế tiếp: `PB94=stiff KP94=2.2`, check rồi `blind 4`. Các câu về `moi` ở mục 1 và 6 viết theo cách đo cũ, sẽ sửa khi chốt.

## 1. Người chơi thấy gì
- **Cảm giác:** một tháp thép giằng chéo cao 63 m, chân xoè rộng đóng kín cửa cuốn, hai khối thép thấp đứng hai bên.
- **Ấn tượng:** tháp nghiêng nguyên khung, các thanh chéo vàng quay cả một góc trời rồi gập xuống bãi.
- **Thử đầu tiên:** mỗi trụ một quả. Không trụ nào gãy, tháp đứng nguyên, được 2–10 %.
- **Vì sao thua:** trụ thép cần ba quả trúng; rải đều thì hết bom mà chưa trụ nào gãy. Đổ được tháp rồi mà quên hai khối bên thì dừng ở 72–77 %.
- **Câu thua (`ftip`):** "Stack bombs on two neighbour piers." · `dud`: "Stack them on one pier!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp chính | 0 | 0 | chân 11.6 × 11.6 m, thân 8.8 × 8.8 m | 63 m |
| P khối trái | −9.4 | +9.4 | 5.4 × 5.4 m | 17.4 m |
| Q khối phải | +9.4 | −9.4 | 5.4 × 5.4 m | 17.4 m |

Ba toà trên đường chéo ngang khung hình, góc mở màn thấy chân cả ba. Bãi (0, 0) r 18, góc xa nhất 17.1 m.
Khác màn kề và L40–L50: L93 một tháp giữa bốn góc, L95 hai dãy vuông góc; L38 cũng là tháp giằng nhưng chỉ một toà, không có khối bên.

## 3. Kết cấu và vật liệu
- Kit `K94-lattice.js`, kiểu `g7uLattice94`: cột góc và cột giữa bằng thép, thanh chéo gắn trên cột góc, tầng trệt thót dần lên thân.
- T: 11 tầng, mỗi mặt 4 trụ ở tầng trệt. P, Q: 3 tầng, 4 trụ góc.
- Luật đế T: `stiff-tip`, `reach 2.6`, `shove 1.5`, `hold 2.5`, `pierTnt 3`, `force`. P, Q: `weak` (một trụ gãy là đổ), `pierTnt 2.4`, `shove 2.5`, `force`. `u70.bond 1`.
- Khối lượng: T 72.5 %, P và Q mỗi toà 13.8 %. Đổ tháp thôi thì chưa đủ 85 %.
- Màu: thép sơn vàng F2B134, kính xám than, cửa cuốn xám sáng, đế xám đậm.

## 4. Lời giải
- Đợt 1 (8 TNT): `T:z+` trụ 1 và 2, mỗi trụ 4 quả → 63.7 %.
- Đợt 2 (6 TNT): `P:z+` trụ 1 ba quả, `Q:x+` trụ 0 ba quả → 86.6 %.
- Còn 12 TNT cho lần đặt lệch.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 226 / 524 (734 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.025 m |
| TNT | 26 |
| Lời giải đợt 1 / đợt 2 | 63.7 % / 86.6 % |
| Sai cách (rải bom lên tường) | 1.4 % (6 TNT, hết chỗ đặt) |
| Chơi mù `moi` (`blind 4`, NOISE=1, KEEPHP=1) | 4/4, TB 89.4 %, dùng 22.3 TNT |
| Chơi mù `thuong` | 2/4, TB 84.9 %, dùng 26.0 TNT; hai ván thua 72, 82 % |
| Chơi mù `gioi` | 3/4, TB 89.5 %, dùng 25.0 TNT; ván thua 77 % |

Cả ba vai 9/12 (75 %). Ván thua sát nút (70–84 %): 3/3.
Tự phá: dồn hết 26 quả vào một trụ của T được 1.7–10.1 %; vào một trụ của P hoặc Q được 8 %.

## 6. Rủi ro khi sang Unity
- `moi` không có lối nào: đặt từng quả thì tháp không hề nứt. Nếu Unity cũng vậy và tester kêu "không hiểu vì sao", hạ `pierTnt` của T xuống 2.4.
- Lời giải đợt 2 chỉ hơn mức qua 1.6 điểm. Nếu Unity hụt, thêm một quả vào mỗi trụ bên hoặc hạ P, Q còn 2 tầng.
- Luật đế ép vào trụ thép (`force`): kiểm xem bản nhập giữ cờ này, không thì trụ thép dùng HP gốc và khó hơn nhiều.
- Thanh chéo là hình gắn trên cột, không phải khối; nhìn cận lúc tháp đổ xem có thanh nào lơ lửng không.

## 7. Gợi ý vẽ cho Gemini
1. Thép sơn vàng có vệt sáng dọc cạnh, mối nối là bản thép tròn có bu lông to, đọc được từ xa.
2. Kính sau khung màu than, vài ô sáng đèn vàng nhạt; cửa cuốn tầng trệt sáng hơn để thấy trụ.
3. Chân tháp dày và sẫm nhất màn: người chơi nhìn là biết chỗ cứng cần dồn bom.
