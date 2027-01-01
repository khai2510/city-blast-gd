# Màn 92 · Split Tower · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L1 ngắm hướng đổ**. Web: **đạt** trên máy chấm chính thức (01/01 tối): 15/18 = 83 %, không ván nào thắng đợt 1; còn một cách đặt 8 quả lọt, xem mục 5. Chưa chạy Unity.

**Vị trí trong game: 92** (nhịp khó 01/01 trưa: 92 là Thường). Làm lại 01/01 tối, thêm bốn bom (22 lên 26):
- Cánh đế C rời khỏi hàng, đứng phía trước hai tháp. Trước đây tháp B ngã trúng C nên 6 quả thắng ngay đợt 1.
- Trụ hai tháp từ hai lên **ba quả trúng** mới gãy; trụ cánh đế cũng ba quả.
- Hai tháp lùi ra sau 2.4 m, cách cánh đế **9.1 m**. Trước đó mảnh tháp văng trúng cánh đế làm nó sập theo, nên 8 quả (31 %) thắng ngay đợt 1 ở 4/103 cách đặt đã thử; nay còn 1/103.
- Sàn tầng trệt chia lại (hai tấm dọc thay cho bốn ô). Bản cũ có **12 mối nối của tháp B gãy ngay lúc vào màn** mà `check` không báo; nay 0.

## 1. Người chơi thấy gì
- **Cảm giác:** một toà tháp 62 m bị xẻ đôi, khe giữa 5 m sáng đèn, phần đế thấp nằm phía trước.
- **Ấn tượng:** nửa trái ngả qua khe, tì vào nửa phải, rồi cả hai cùng đổ ra ngoài bãi.
- **Thử đầu tiên:** bắn cánh đế vì gần nhất, hoặc bắn mặt ngoài của một nửa: nửa đó ngã ra bãi trống, được khoảng 27–30 %.
- **Vì sao thua:** mỗi nửa tốn một đợt nếu bắn ra ngoài, hết bom khi nửa kia còn đứng (30–34 %); đẩy được cả hai mà thiếu bom cho cánh đế thì dừng ở 75–84 %.
- **Câu thua (`ftip`):** "Drop one half onto the other." · `dud`: "Two piers on one side!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| A nửa trái | −6.7 | −7.0 | 8.4 × 9.6 m | 62 m |
| B nửa phải | +6.7 | −7.0 | 8.4 × 9.6 m | 62 m |
| C cánh đế | −5 | +9.9 | 9.6 × 6.0 m | 16.6 m |

Khe A–B 5 m. Cánh đế cách hai tháp 9.1 m, ở góc mở màn nằm bên trái phía trước: khe vẫn hở, chân trước của nửa trái vẫn thấy. Bãi (0, 0) r 18, góc xa nhất 16.2 m.
Khác màn kề và L40–L50: màn 91 (Festival Blocks) hai dãy vuông góc quanh sân, màn 93 (Court of Bricks) toà án với bốn toà góc. Chưa màn nào có hai tháp cao bằng nhau đổ dồn.

## 3. Kết cấu và vật liệu
- Kit `K92-split.js`: `g7uSplit92` (một nửa tháp) và `g7uWing92` (cánh đế). Tầng trệt bê tông 8 trụ, thân 6 trụ mỗi tầng, hai tầng đỉnh thép và kính, mái nghiêng lên phía khe.
- Luật đế A, B: `stiff-tip`, `reach 2.6`, `shove 1`, `hold 2.5`, `pierTnt 2.8` (ba quả trúng một trụ). C: `weak`, `pierTnt 2.7` (ba quả một trụ là sập). `u70.bond 1.5`.
- Sàn tầng trệt chia `[1, 2]`: trụ giữa mặt `z` không đỡ tầng trên nên không lún, chia bốn ô thì sàn bị vặn và mối nối gãy. Chia dọc thì sàn nằm phẳng.
- Màu: tường E9E2D3, gân F6F1E6, khung đồng 8C6A45, kính 2F4A58 và 6F97A6, đèn FFD88A, đá đế B9AF9F.

## 4. Lời giải
- Đợt 1 (6 TNT): `A:x+` trụ 1 và 2, mỗi trụ 3 quả (hai trụ trong khe, thấy từ góc mở màn) → 76 %. A ngả vào B, B ngã ra ngoài.
- Đợt 2 (3 TNT): `C:z+` trụ 2, ba quả → 93.9 %. Tổng 9/26 TNT (35 %).

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 308 / 755 (1140 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.028 m |
| TNT | 26 |
| Lời giải đợt 1 / đợt 2 | 76 % / 93.9 % |
| Sai cách (bom lên tường) | 13.4 % (26 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 6/6, TB 96.9 %, dùng 24.0 TNT |
| Chơi mù `thuong` | 3/6, TB 71.6 %, dùng 26.0 TNT; ván thua 30, 34, 83 % |
| Chơi mù `gioi` | 6/6, TB 90.2 %, dùng 22.5 TNT |

Cả ba vai 15/18 (83 %). Ván thua sát nút (70–84 %): 1/3.
Tự phá: dồn cả 26 quả vào một trụ thì A được 0.5 %, B 1.7 %, C 6.6 % (chỉ cánh đế sập). Mối nối gãy lúc vào màn: 0/755.
Quét lối thắng rẻ: 89 chỗ đặt 8 quả (31 % số bom) quanh hai tháp, không chỗ nào thắng đợt 1, cao nhất 79.7 %. Trong 14 cách đặt thử riêng có một cách vẫn lọt: 4 + 4 quả vào trụ 1 và 2 mặt trong của B được 88.8 %, vì mảnh tháp văng trúng cánh đế; cũng cặp trụ đó, điểm đặt hơi khác, máy quét chỉ được dưới 80 %. Kết quả ở đây tuỳ mảnh văng, nên phải thử lại trên Unity. Bắn gộp lời giải một đợt tốn 9 quả (35 %), được 92.2 %.

## 6. Rủi ro khi sang Unity
- A phải tì được vào B. Nếu Unity làm A vỡ trước khi chạm, tăng `u70.bond` lên 2 hoặc thu khe còn 4 m.
- Mỗi trụ cần ba quả trúng. Nếu Unity khó hơn web: hạ `pierTnt` của hai tháp xuống 2.4 (hai quả) trước; hai trong ba ván `thuong` thua trên web dừng ở 30–34 % khi mới đổ một nửa. Khi đó lời giải còn 7/26 quả (27 %), phải xem lại luật một phần ba.
- Mảnh tháp có thể văng trúng cánh đế và làm nó sập sớm: khi đó đợt 1 thắng luôn. Trên web cánh đế còn nguyên sau đợt 1 của lời giải. Nếu Unity văng xa hơn thì dời cánh đế ra trước thêm 1 m.
- Kính mặt khe vỡ sớm vì bom trong khe: đó là trang trí, không giữ kết cấu.

## 7. Gợi ý vẽ cho Gemini
1. Hai nửa phải đọc thành một toà bị xẻ: cùng nhịp cửa sổ, cùng mái, mép khe sáng đèn từ dưới lên đỉnh.
2. Mặt ngoài đá trắng ngà có gân dọc; hai tầng đỉnh kính khung đồng bắt nắng.
3. Cánh đế cùng đá, cùng khung đồng với hai tháp để đọc là một quần thể; mái vườn xanh là mảng mát duy nhất.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 66, commit màn `1c932e81`. Khung 1320×2868 x 0.192–0.847, y 0.243–0.870.
- **Lối rẻ thắng đợt 1 (8/26):** `cheapB12` WIN 85.2 %, `cheapB01` WIN 97.2 %, `cheapB02` WIN 97.5 %, `cheapA44` WIN 97.4 % (web 88.8 / 66.1 / 76.0 / 76.9).
- **Chính đợt 1 của lời giải thắng:** `Yw6` (6/26) **WIN 96.6 %**, `Yw8` WIN 93.9 %: A 131/131, B 131/131, C 40–43/43. Trên Unity A ngả vào B kéo cả B và gần hết C.
- Không chạy tiếp vì đã trượt. Gợi ý: C phải đứng được khi A + B đổ (phiếu §6: dời cánh đế ra trước thêm 1 m), và lối B mặt trong không được thắng với 8 quả trên Unity.
