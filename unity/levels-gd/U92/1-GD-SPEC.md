# Màn 92 · Split Tower · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L1 ngắm hướng đổ**. Web: **đạt dải Thường** trên máy chấm chính thức (01/01 tối): 14/18 = 78 %, nhưng **CHƯA ĐẠT luật lối thắng rẻ**: bốn chỗ đặt 8 quả (31 %) thắng ngay đợt 1, xem mục 5. Chưa chạy Unity.

**Vị trí trong game: 92** (nhịp khó 01/01 trưa: 92 là Thường). Làm lại 01/01 tối, thêm bốn bom (22 lên 26):
- Cánh đế C rời khỏi hàng, đứng phía trước hai tháp. Trước đây tháp B ngã trúng C nên 6 quả thắng ngay đợt 1.
- Trụ hai tháp từ hai lên **ba quả trúng** mới gãy; trụ cánh đế cũng ba quả.
- Sàn tầng trệt chia lại (hai tấm dọc thay cho bốn ô). Bản cũ có **12 mối nối của tháp B gãy ngay lúc vào màn** mà `check` không báo; nay 0.

## 1. Người chơi thấy gì
- **Cảm giác:** một toà tháp 62 m bị xẻ đôi, khe giữa 5 m sáng đèn, phần đế thấp nằm phía trước.
- **Ấn tượng:** nửa trái ngả qua khe, tì vào nửa phải, rồi cả hai cùng đổ ra ngoài bãi.
- **Thử đầu tiên:** bắn cánh đế vì gần nhất, hoặc bắn mặt ngoài của một nửa: nửa đó ngã ra bãi trống, được khoảng 27–30 %.
- **Vì sao thua:** mỗi nửa tốn một đợt nếu bắn ra ngoài; đẩy được cả hai mà thiếu bom cho cánh đế thì dừng ở 75–84 %.
- **Câu thua (`ftip`):** "Drop one half onto the other." · `dud`: "Two piers on one side!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| A nửa trái | −6.7 | −4.6 | 8.4 × 9.6 m | 62 m |
| B nửa phải | +6.7 | −4.6 | 8.4 × 9.6 m | 62 m |
| C cánh đế | −5 | +9.9 | 9.6 × 6.0 m | 16.6 m |

Khe A–B 5 m. Cánh đế cách hai tháp 6.7 m, ở góc mở màn nằm bên trái phía trước: khe vẫn hở, chân trước của nửa trái vẫn thấy. Bãi (0, 0) r 18, góc xa nhất 16.2 m.
Khác màn kề và L40–L50: màn 91 (Festival Blocks) hai dãy vuông góc quanh sân, màn 93 (Court of Bricks) toà án với bốn toà góc. Chưa màn nào có hai tháp cao bằng nhau đổ dồn.

## 3. Kết cấu và vật liệu
- Kit `K92-split.js`: `g7uSplit92` (một nửa tháp) và `g7uWing92` (cánh đế). Tầng trệt bê tông 8 trụ, thân 6 trụ mỗi tầng, hai tầng đỉnh thép và kính, mái nghiêng lên phía khe.
- Luật đế A, B: `stiff-tip`, `reach 2.6`, `shove 1`, `hold 2.5`, `pierTnt 2.8` (ba quả trúng một trụ). C: `weak`, `pierTnt 2.7` (ba quả một trụ là sập). `u70.bond 1.5`.
- Sàn tầng trệt chia `[1, 2]`: trụ giữa mặt `z` không đỡ tầng trên nên không lún, chia bốn ô thì sàn bị vặn và mối nối gãy. Chia dọc thì sàn nằm phẳng.
- Màu: tường E9E2D3, gân F6F1E6, khung đồng 8C6A45, kính 2F4A58 và 6F97A6, đèn FFD88A, đá đế B9AF9F.

## 4. Lời giải
- Đợt 1 (6 TNT): `A:x+` trụ 1 và 2, mỗi trụ 3 quả (hai trụ trong khe, thấy từ góc mở màn) → 74.9 %. A ngả vào B, B ngã ra ngoài.
- Đợt 2 (3 TNT): `C:z+` trụ 2, ba quả → 93 %. Tổng 9/26 TNT (35 %).

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 308 / 755 (1140 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.028 m |
| TNT | 26 |
| Lời giải đợt 1 / đợt 2 | 74.9 % / 93 % |
| Sai cách (bom lên tường) | 13.4 % (26 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 5/6, TB 91.6 %, dùng 20.0 TNT; thắng ngay đợt 1: 1; ván thua 82 % |
| Chơi mù `thuong` | 3/6, TB 88.5 %, dùng 26.0 TNT; ván thua 82, 82, 84 % |
| Chơi mù `gioi` | 6/6, TB 90.3 %, dùng 20.7 TNT |

Cả ba vai 14/18 (78 %). Ván thua sát nút (70–84 %): 4/4.
Tự phá: dồn cả 26 quả vào một trụ thì A được 0.5 %, B 1.7 %, C 6.4 % (chỉ cánh đế sập). Mối nối gãy lúc vào màn: 0/755.

**Lối thắng rẻ còn lại:** quét 89 chỗ đặt 8 quả quanh hai tháp, bốn chỗ thắng ngay đợt 1 (91.7–92.4 %): 4 + 4 vào cặp trụ trong khe của A (trụ 1 và 2) hoặc của B, hoặc 8 quả vào ô tường giữa cặp trụ đó của A. Đó cũng là cặp trụ của lời giải; thêm hai quả thì mảnh tháp rơi làm cánh đế sập theo (C mất 65–95 %). Luật màn Thường muốn đợt 1 không thắng được với 1/3 số bom (8.7 quả) trở xuống. Một ván `moi` chính thức cũng thắng đợt 1 với 8 quả rải rác (97 %). Lời giải bắn gộp một đợt tốn 9 quả (35 %), được 93.1 %.
Chưa dùng lượt chỉnh thêm cho màn này: cách sửa hợp lý nhất là làm cánh đế khó sập vì mảnh rơi (phải mất hai trụ), nhưng cả bốn ván thua hiện giờ đều dừng ở 82–84 % khi cánh đế còn đứng, nên dự kiến dải sẽ tụt dưới 70 %. Lead quyết.

## 6. Rủi ro khi sang Unity
- A phải tì được vào B. Nếu Unity làm A vỡ trước khi chạm, tăng `u70.bond` lên 2 hoặc thu khe còn 4 m.
- Mỗi trụ cần ba quả trúng. Nếu Unity khó hơn web: hạ `pierTnt` của C về 1.8 (hai quả) trước; ba ván `thuong` thua trên web đều dừng ở 82–84 % khi hai tháp đã nằm mà cánh đế còn đứng. Nhưng khi đó lời giải còn 8/26 quả (31 %), phải xem lại luật một phần ba.
- Mảnh tháp có thể văng trúng cánh đế và làm nó sập sớm: khi đó đợt 1 thắng luôn. Trên web cánh đế còn nguyên sau đợt 1 của lời giải.
- Kính mặt khe vỡ sớm vì bom trong khe: đó là trang trí, không giữ kết cấu.

## 7. Gợi ý vẽ cho Gemini
1. Hai nửa phải đọc thành một toà bị xẻ: cùng nhịp cửa sổ, cùng mái, mép khe sáng đèn từ dưới lên đỉnh.
2. Mặt ngoài đá trắng ngà có gân dọc; hai tầng đỉnh kính khung đồng bắt nắng.
3. Cánh đế cùng đá, cùng khung đồng với hai tháp để đọc là một quần thể; mái vườn xanh là mảng mát duy nhất.
