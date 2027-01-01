# Màn 93 · Court of Bricks · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L3 dọn trước, mở sau**. Web: **chưa đạt, đang dở**. Chưa chạy Unity.

**CHƯA ĐẠT, ĐANG DỞ (tạm dừng 01/01 12:50).** Đo lại 01/01 theo cách mới (KEEPHP=1, vết nứt giữ giữa các đợt), `blind 4` chính thức, 12 lượt: **12/12 = 100 %, dễ hơn dải Thường (70–90 %)**. Số trong phiếu là của bản đang nằm trong tệp.
Thử trên máy mô phỏng Node (không phải số chính thức): `pierTnt` toà án 2.4 → 8/11 = 73 %, 2.8 → 7/11 = 64 %; 2.2 kèm toà góc 1.8 → 12/12. Bản 2.4 đã qua `check` chính thức (21.1 → 96.4 %, đợt 2 mỗi trụ ba quả), `blind 4` bị dừng giữa chừng. Bước kế tiếp: `K93=2.4 lv.sh 93 blind 4`; trong dải thì đặt 2.4 làm mặc định. Các câu về `moi` ở mục 1 và 6 viết theo cách đo cũ, sẽ sửa khi chốt.

## 1. Người chơi thấy gì
- **Cảm giác:** một toà án gạch đỏ có tháp đồng hồ 62 m, bốn toà nhỏ đứng kín bốn góc như lính gác.
- **Ấn tượng:** tháp đồng hồ nghiêng dần, hai mặt số còn nguyên trên đầu, rồi nằm dài qua giữa hai toà góc.
- **Thử đầu tiên:** rải bom quanh chân. Các toà góc đổ hết, được khoảng 20 %, toà án chỉ nứt tường.
- **Vì sao thua:** trụ đá của toà án cần hai quả trúng; rải từng quả thì hết bom khi toà án còn đứng.
- **Câu thua (`ftip`):** "Clear the corners, then the court." · `dud`: "Two stone piers, side by side!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| C toà án và tháp | 0 | 0 | 14.4 × 11.2 m, tháp 5.6 × 5.6 m | thân 18.6 m, tháp 62 m |
| D, E hai toà góc trước | ±8.2 | +9.6 | 5.2 × 5.2 m | 17 m |
| F, G hai toà góc sau | ±8.2 | −9.6 | 5.2 × 5.2 m | 17 m |

Khe D–C 1.4 m. Bãi (0, 0) r 18, góc xa nhất 16.3 m.
Khác màn kề và L40–L50: L42 là sân sau của một khối chữ U; ở đây một tháp giữa, bốn góc đối xứng hai trục. L92 một hàng ngang, L94 ba tháp thép trên đường chéo.

## 3. Kết cấu và vật liệu
- Kit `K93-court.js`: `g7uCourt93` (toà án) và `g7uChamber93` (toà góc).
- C: tầng trệt 10 trụ đá (bê tông) và 4 cột trong đỡ tháp, nhìn thấy qua sảnh mở ở gian giữa mặt trước và sau; hai tầng gạch; tháp gạch 6 tầng. Toà góc: 3 tầng gạch.
- Luật đế C: `stiff-tip`, `reach 1.9`, `shove 1`, `hold 2.5`, `pierTnt 1.8` (hai quả trúng mới gãy một trụ). D–G: `weak-tip`, `pierTnt 1`. `u70.bond 1.3`.
- Màu: gạch B5563C và 93402C, viền đá E6DCC6, mái đồng xanh 5E9A86, quả cầu vàng E0AE46.

## 4. Lời giải
- Đợt 1 (4 TNT): mỗi toà góc một quả → 21.1 %.
- Đợt 2 (4 TNT): `C:z+` trụ 2 và 3, mỗi trụ 2 quả → 97.4 %.
- Đi thẳng vào toà án trước cũng đổ được nhưng dừng ở khoảng 72–83 %, hai toà sau còn đứng.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 262 / 614 (1348 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.024 m |
| TNT | 26 |
| Lời giải đợt 1 / đợt 2 | 21.1 % / 97.4 % |
| Sai cách (rải bom lên tường toà án) | 63.7 % (18 TNT) |
| Chơi mù `moi` (`blind 4`, NOISE=1, KEEPHP=1) | 4/4, TB 97.1 %, dùng 18.3 TNT |
| Chơi mù `thuong` | 4/4, TB 95.9 %, dùng 18.8 TNT |
| Chơi mù `gioi` | 4/4, TB 98.2 %, dùng 21.5 TNT |

Cả ba vai 12/12 (100 %). Tự phá: dồn hết bom một trụ không đổ. Một quả ở toà góc đổ đúng toà đó (5.2 %).

## 6. Rủi ro khi sang Unity
- Người mới rải từng quả thua nhiều (1/6). Nếu Unity khó hơn web: hạ `pierTnt` của C xuống 1.7 (web `moi` 5/6).
- Sảnh mở ở gian giữa phải giữ trống: có tường ở đó thì toà án bắn mặt bên không đổ (đo trên web, tháp đứng trên 3 trụ).
- Tháp đặt trên 4 cột trong; liên kết chân tháp gãy sớm thì tháp rơi thẳng xuống, vẫn đạt điểm nhưng mất cú ngả.

## 7. Gợi ý vẽ cho Gemini
1. Gạch đỏ ấm, viền đá ngà ở mọi cửa vòm và gờ tầng; hai mặt đồng hồ trắng to, đọc được giờ từ xa.
2. Trụ đá tầng trệt màu sáng, to và trơn hơn phần gạch để người chơi thấy chỗ cứng.
3. Mái đồng xanh ngả màu theo thời gian; chóp vàng bắt sáng khi tháp nghiêng.
