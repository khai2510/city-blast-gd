# Màn 94 · Steel Lattice · phiếu (U-301)

Bậc: **Khó (H)**. Bài: **L6 dồn bom vào chỗ cứng**. Web: **đạt** dải thắng (01/01/2027). Chưa chạy Unity.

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
| Chơi mù `moi` (`blind 6`, NOISE=1) | 0/6, TB 6.0 %, dùng 26.0 TNT |
| Chơi mù `thuong` | 3/6, TB 81.9 %, dùng 26.0 TNT; ba ván thua 72, 72, 73 % |
| Chơi mù `gioi` | 4/6, TB 88.0 %, dùng 25.3 TNT; hai ván thua 72, 77 % |

Cả ba vai 7/18 (39 %). Ván thua sát nút (70–84 %): 5/11; sáu ván còn lại là `moi` rải từng quả, chỉ được 2–10 %.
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
