# Màn 93 · Court of Bricks · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L3 dọn trước, mở sau**. Web: **ĐẠT** (01/01 chiều, vết nứt giữ giữa các đợt như Unity). Chưa chạy Unity.

**Vị trí trong game: 93** (nhịp khó 01/01 trưa: 93 là Thường). Siết lại 01/01 chiều: trụ đá toà án từ hai lên **ba quả trúng** mới gãy, thêm hai bom (26 lên 28), không đổi hình.

## 1. Người chơi thấy gì
- **Cảm giác:** một toà án gạch đỏ có tháp đồng hồ 62 m, bốn toà nhỏ đứng kín bốn góc như lính gác.
- **Ấn tượng:** tháp đồng hồ nghiêng dần, hai mặt số còn nguyên trên đầu, rồi nằm dài qua giữa hai toà góc.
- **Thử đầu tiên:** rải bom quanh chân. Các toà góc đổ hết, được khoảng 20 %, toà án chỉ nứt chân trụ đá.
- **Vì sao thua:** trụ đá của toà án cần ba quả trúng, và phải hỏng hai trụ cạnh nhau; bom rải đều thì hết trước khi đủ hai trụ.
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
- Luật đế C: `stiff-tip`, `reach 1.9`, `shove 1`, `hold 2.5`, `pierTnt 2.8` (ba quả trúng mới gãy một trụ). D–G: `weak-tip`, `pierTnt 1`. `u70.bond 1.3`.
- Màu: gạch B5563C và 93402C, viền đá E6DCC6, mái đồng xanh 5E9A86, quả cầu vàng E0AE46.

## 4. Lời giải
- Đợt 1 (4 TNT): mỗi toà góc một quả → 21.1 %.
- Đợt 2 (6 TNT): `C:z+` trụ 2 và 3, mỗi trụ 3 quả → 97.4 %. Tổng 10/28 TNT (36 %).
- Đi thẳng vào toà án trước (6 TNT) cũng đổ được nhưng dừng ở 71–82 %, còn một tới ba toà góc đứng.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 262 / 614 (1348 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.024 m |
| TNT | 28 |
| Lời giải đợt 1 / đợt 2 | 21.1 % (4 TNT) / 97.4 % (thêm 6 TNT) |
| Sai cách (rải bom lên tường toà án) | 63.7 % (18 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 5/6, TB 93.2 %, dùng 21.8 TNT; ván thua 82 % |
| Chơi mù `thuong` | 3/6, TB 68.8 %, dùng 26.3 TNT; ván thua 20, 23, 83 % |
| Chơi mù `gioi` | 5/6, TB 84.2 %, dùng 25.0 TNT; ván thua 20 % |

Cả ba vai 13/18 (72 %). Ván thua sát nút (70–84 %): 2/5.
Tự phá: một quả ở toà góc đổ đúng toà đó (5.2 %); 28 quả dồn một trụ toà án: 72 %, chưa thắng. Mối nối gãy lúc vào màn: 0/614.
Lối rẻ: lời giải dồn vào một đợt (10 TNT) được 95.9 %; 8 TNT (trụ toà án chỉ hai quả) được 21.3 %; 7 TNT (hai trụ mặt `x+` và một toà góc) được 79.5–81.7 %.
Quét 82 chỗ (8 quả một trụ, hoặc 3 + 3 quả hai trụ cạnh nhau): cao nhất 81.9 %, không chỗ nào thắng. Lượt quét này chạy trên bản `pierTnt 2.4`, trước khi lên 2.8; bản chốt cứng hơn nên không quét lại toàn bộ.
Vì sao không để 2.4: ở 2.4 hai quả đã gãy trụ nếu đặt trúng, 8 TNT thắng ngay đợt 1 (96 %).

## 6. Rủi ro khi sang Unity
- Mỗi trụ toà án cần ba quả trúng (`pierTnt 2.8`). Nếu Unity khó hơn web: hạ về 2.4 (web 15/18 = 83 %, nhưng có lối 8 TNT một đợt); 1.8 thì web thắng 12/12, quá dễ.
- Sảnh mở ở gian giữa phải giữ trống: có tường ở đó thì toà án bắn mặt bên không đổ (đo trên web, tháp đứng trên 3 trụ).
- Tháp đặt trên 4 cột trong; liên kết chân tháp gãy sớm thì tháp rơi thẳng xuống, vẫn đạt điểm nhưng mất cú ngả.

## 7. Gợi ý vẽ cho Gemini
1. Gạch đỏ ấm, viền đá ngà ở mọi cửa vòm và gờ tầng; hai mặt đồng hồ trắng to, đọc được giờ từ xa.
2. Trụ đá tầng trệt màu sáng, to và trơn hơn phần gạch để người chơi thấy chỗ cứng.
3. Mái đồng xanh ngả màu theo thời gian; chóp vàng bắt sáng khi tháp nghiêng.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 67, commit màn `d598780b`. Khung 1320×2868 x 0.179–0.817, y 0.207–0.848.
- Đợt 1 của lời giải `Yw4` LOSE 21.2 % (như web). **`Yw9` (4 toà góc + 5 quả vào C, 9/28) WIN 99.6 %** (web 21.9): C 144/145. Trên Unity toà án đổ với 3 + 2 quả (web cần 3 + 3).
- Không chạy tiếp vì đã trượt. Gợi ý: trụ 2 và 3 của C cần đúng 3 + 3 trên Unity (pierTnt cao hơn hoặc trụ dày hơn nhìn thấy được), đo `L93:Yw9` < 85 %.
