# Màn 94 · Steel Lattice · phiếu (U-301)

Bậc: **Khó (H)**. Bài: **L6 dồn bom vào chỗ cứng**. Web: **ĐẠT** (01/01 chiều, vết nứt giữ giữa các đợt như Unity). Chưa chạy Unity.

**Vị trí trong game: 94** (nhịp khó 01/01 trưa: đuôi 4 là Khó). Siết lại 01/01 chiều bằng kết cấu, không bớt bom: trụ hai khối bên dày từ 1.2 lên 1.7 m (bốn quả mới gãy), tường cửa cuốn tầng trệt lùi vào 0.3 m để trụ thép nhô hẳn ra, góc nào cũng thấy và bấm được.

## 1. Người chơi thấy gì
- **Cảm giác:** một tháp thép giằng chéo cao 63 m, chân xoè rộng đóng kín cửa cuốn, hai khối thép thấp đứng hai bên.
- **Ấn tượng:** tháp nghiêng nguyên khung, các thanh chéo vàng quay cả một góc trời rồi gập xuống bãi.
- **Thử đầu tiên:** mỗi trụ một quả. Không trụ nào gãy, tháp đứng nguyên, được 2–10 %.
- **Vì sao thua:** trụ tháp cần ba quả trúng, trụ hai khối bên dày hơn nên cần bốn. Rải từng quả thì tới đợt ba tháp mới đổ, còn lại không đủ bom cho hai khối bên: dừng ở 65–77 %.
- **Câu thua (`ftip`):** "Stack bombs on two neighbour piers." · `dud`: "Stack them on one pier!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp chính | 0 | 0 | chân 11.6 × 11.6 m, thân 8.8 × 8.8 m | 63 m |
| P khối trái | −9.4 | +9.4 | 5.4 × 5.4 m | 17.4 m |
| Q khối phải | +9.4 | −9.4 | 5.4 × 5.4 m | 17.4 m |

Ba toà trên đường chéo ngang khung hình, góc mở màn thấy chân cả ba. Bãi (0, 0) r 18, góc xa nhất 17.1 m.
Khác màn kề và L40–L50: màn 93 (Court of Bricks) một tháp giữa bốn góc, màn 95 (Old Town) ba khu phố quanh quảng trường; L38 cũng là tháp giằng nhưng chỉ một toà, không có khối bên.

## 3. Kết cấu và vật liệu
- Kit `K94-lattice.js`, kiểu `g7uLattice94`: cột góc và cột giữa bằng thép, thanh chéo gắn trên cột góc, tầng trệt thót dần lên thân.
- T: 11 tầng, mỗi mặt 3 trụ ở tầng trệt, trụ góc 1.5 m. P, Q: 3 tầng, 4 trụ góc 1.7 m.
- Tường cửa cuốn tầng trệt lùi 0.3 m sau mặt trụ (`ws 0.3`): trước đó tường che tâm các trụ góc ở góc nhìn chéo, người bắn giỏi chỉ thấy một trụ.
- Luật đế T: `stiff-tip`, `reach 2.6`, `shove 1.5`, `hold 2.5`, `pierTnt 3`, `force`. P, Q: `weak` (một trụ gãy là đổ), `pierTnt 3.7`, `shove 2.5`, `force`. `u70.bond 1`.
- Khối lượng: T 66 %, P và Q mỗi toà 17 %. Đổ tháp thôi thì chưa đủ 85 %, thêm một khối bên vẫn chưa đủ.
- Màu: thép sơn vàng F2B134, kính xám than, cửa cuốn xám sáng, đế xám đậm.

## 4. Lời giải
- Đợt 1 (8 TNT): `T:z+` trụ 1 và 2, mỗi trụ 4 quả → 61.1 %.
- Đợt 2 (8 TNT): `P:z+` trụ 1 bốn quả, `Q:x+` trụ 0 bốn quả → 88.7 %.
- Còn 10 TNT cho lần đặt lệch.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 226 / 524 (734 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.025 m |
| TNT | 26 |
| Lời giải đợt 1 / đợt 2 | 61.1 % (8 TNT) / 88.7 % (thêm 8 TNT) |
| Sai cách (rải bom lên tường) | 1.7 % (6 TNT, hết chỗ đặt) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 0/6, TB 68.4 %, dùng 26.0 TNT; ván thua 66, 66, 67, 69, 71, 72 % |
| Chơi mù `thuong` | 3/6, TB 80.2 %, dùng 26.0 TNT; ván thua 65, 70, 77 % |
| Chơi mù `gioi` | 4/6, TB 87.3 %, dùng 22.2 TNT; ván thua 71, 75 % |

Cả ba vai 7/18 (39 %). Ván thua sát nút (70–84 %): 6/11.
Ván thua còn lại dừng ở 65–69 %: không ván nào thua mà tháp còn đứng. Vai `moi` 0/6: lúc nào cũng đổ được tháp ở đợt ba rồi hết bom.
Tự phá: dồn cả 26 quả vào một trụ tháp được 1.5 %. Mối nối gãy lúc vào màn: 0/524.
Lối thắng rẻ: quét 68 chỗ đặt 8 quả (một chỗ 8, hoặc hai chỗ 4 + 4), không chỗ nào thắng; cao nhất 62.5 %, tháp đổ mà hai khối bên còn nguyên.

## 6. Rủi ro khi sang Unity
- Vai `moi` chưa thắng lượt nào trên web (0/6, cao nhất 72 %). Nếu Unity cũng vậy: hạ `pierTnt` của P, Q về 2.8 (ba quả), bản web 2.4 cho `moi` 5/6 nên đừng hạ thấp hơn.
- Lời giải đợt 2 hơn mức qua 3.7 điểm. Nếu Unity hụt: kiểm trước xem P, Q có đổ hẳn sau khi mất một trụ không.
- Tường tầng trệt giờ chỉ chạm mặt bên của trụ, không phẳng với mặt ngoài: kiểm trên Unity xem tường có đứng yên và chạm trụ có ra đúng trụ không.
- Luật đế ép vào trụ thép (`force`): kiểm xem bản nhập giữ cờ này, không thì trụ thép dùng HP gốc và khó hơn nhiều.
- Thanh chéo là hình gắn trên cột, không phải khối; nhìn cận lúc tháp đổ xem có thanh nào lơ lửng không.

## 7. Gợi ý vẽ cho Gemini
1. Thép sơn vàng có vệt sáng dọc cạnh, mối nối là bản thép tròn có bu lông to, đọc được từ xa.
2. Kính sau khung màu than, vài ô sáng đèn vàng nhạt; cửa cuốn tầng trệt sáng hơn để thấy trụ.
3. Chân tháp dày và sẫm nhất màn: người chơi nhìn là biết chỗ cứng cần dồn bom.
