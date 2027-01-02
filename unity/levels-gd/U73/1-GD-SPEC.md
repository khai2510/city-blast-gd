# Màn 73 · Fuse Alley · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)**. Bài **L5**: thứ tự nổ. Slot 73. Kiểu nhà mới trong `lv/K73-mills.js`: `g7uMill73` (nhà máy dệt gạch), `g7uFuse73` (dây thùng đỏ). Không cơ chế mới, không toà xanh. Thùng đỏ là thùng nhiên liệu đã có trong game.
**Vị trí trong game: 73** (nhịp khó 01/01 trưa: 73 là Thường, không đổi chỗ).
Trạng thái: **ĐẠT trên web** (01/01 chiều, vết nứt giữ nguyên giữa các đợt như Unity). Vai thường 3/6, hai vai kia 6/6. Chiều 01/01 chỉ đổi lời giải mẫu cho dư điểm (92.3 %), nhà giữ nguyên nên số chơi mù giữ nguyên. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Sáu nhà máy gạch cao 29–39 m đứng hai bên một ngõ hẹp chạy thẳng về phía người chơi, trong ngõ là một dây thùng đỏ nối liền từ đầu tới cuối |
| Thử đầu tiên | Một quả cạnh cái thùng đầu dây: cả dây nổ lan dọc ngõ trong khoảng hai giây |
| Vì sao chưa được | Dây cháy chỉ làm vỡ trụ góc trong của sáu nhà. Nhà nào cũng còn ba trụ nên vẫn đứng |
| Khoảnh khắc đã mắt | Lượt sau: hai quả vào trụ còn lại cạnh ngõ, nhà máy bảy tầng ngã ngang qua ngõ, đè nhà đối diện, nhà đó lại xô nhà kế |
| Vì sao có thể chưa xong | Bắn nhà trước khi đốt dây thì mỗi nhà tốn gấp đôi bom; cho hai dãy đối diện ngã cùng lúc thì hai nhà tựa vào nhau giữa ngõ, không xuống |
| `ftip` (thua) | **Light the drums first.** (4 từ) |
| `dud` | "The drums have not burned yet." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai dãy A (trái) và B (phải) so le, ngõ chạy theo đường chéo từ góc xa (−x −z) tới góc gần (+x +z), cao dần ra xa.
| Toà | x, z | Cao |
|---|---|---|
| A1 / B1 (sau cùng) | −11.2, −4.0 / −4.0, −11.2 | 39.4 m, 7 tầng |
| A2 / B2 | −4.0, 3.2 / 3.2, −4.0 | 34.0 m, 6 tầng |
| A3 / B3 (gần nhất) | 3.2, 10.4 / 10.4, 3.2 | 28.6 m, 5 tầng |
Mặt bằng mỗi nhà 6 × 6 m, ngõ rộng khoảng 1.7 m (theo đường chéo). Dây cháy: 15 thùng đỏ trên đường x = z, từ −8.6 tới 11.3; mỗi cặp nhà có cụm ba thùng sát góc trong. Góc xa nhất 15.8 m.
Khác màn bên: L72 là một tháp vòm với hai toà phụ, L74 là tháp trong vỏ gạch. Khác L43 (thùng đỏ nằm trong lõi toà): ở đây thùng nằm lộ trong ngõ và nối giữa các nhà.

## 3. Vật liệu và bảng màu
Gạch đỏ nung `#A84E34`, ba nhà quét vữa vàng nhạt `#E8CFA0`, gờ đá `#EADFC6`, khung sắt xanh rêu `#2E4A40`, kính ngọc; thùng đỏ tươi là điểm nóng duy nhất.
Chịu lực: bốn trụ góc 1.3 m, `pierTnt 1.25` (một quả đặt sát mặt trụ làm vỡ, đặt lệch thì không), luật `stiff-tip` cần mất hai trụ cạnh nhau, `reach 1.2`, `shove 2`. Tường tầng trệt thấp hơn sàn 1.1 m (khe kính) nên không đỡ nhà.

## 4. Lời giải mẫu (13 TNT, ba lượt)
1. Một quả ở chân A3 cạnh đầu dây: 15 thùng cháy lan, sáu nhà mất trụ góc trong, chưa nhà nào ngã (3.1 %).
2. Cả dãy A ngã trước: A1, A2, A3 mặt x+, mỗi nhà 2 quả. Ba nhà ngã ngang qua ngõ, đè sang dãy B: 39.8 %.
3. Cả dãy B: B1, B2, B3 mặt z+, mỗi nhà 2 quả: 92.3 %.
Cho A1 và B1 ngã cùng một lượt thì hai nhà gặp nhau giữa ngõ và kẹt (thử: 5 % và 20 %). Đó là bài "thứ tự nổ".

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 351 | 726 | 28 | 0 gãy, trôi 0.017 m | 3.1 → 39.8 → 92.3 % (1 + 6 + 6) | 6/6 (TB 13.5 TNT) | 3/6 (TB 27.3 TNT) | 6/6 (TB 26.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **15/18 = 83 %** (dải Thường 70–90 %).

## 6. Tự phá
- Một quả đốt cả dây: 3.1 %, không nhà nào ngã. Dây không tự thắng hộ người chơi.
- Tám quả rải lên tường trên của A3: 6.1 %.
- Ba lượt thua của vai thường hết bom ở 44–61 %: mỗi đợt dồn 3–4 quả một chỗ nên chỉ hạ được hai nhà một đợt.
- Không có mảnh nào đứng ngoài tầm với: sáu nhà đều thấy chân từ ít nhất hai góc xoay. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- 15 thùng nổ nối đuôi: kiểm khung hình và số hiệu ứng nổ cùng lúc trên máy yếu (mỗi thùng cách nhau 0.11 giây).
- Thùng đặt sát nhau 0.98 m theo cả hai trục; đặt gần hơn là thùng tự nổ lúc đứng yên. Giữ nguyên toạ độ.
- Lời giải mẫu dư 7 điểm trên vạch. Bản tiết kiệm nhất (9 quả, bỏ bớt A3, B2, B3) chỉ vừa chạm 85.1 %, đừng dùng bản đó làm bài kiểm trên Unity.
- PhysX: trụ góc trong vỡ vì thùng, ba trụ còn lại chịu cả nhà. Nếu nhà tự đổ sau dây cháy: tăng trụ 1.3 lên 1.5 m.

## 8. Gợi ý art
1. Ngõ nhà máy cũ: gạch đỏ sậm, cửa sổ vòm khung sắt xanh rêu, mái kính; tường hai bên ngõ ám khói nhẹ.
2. Dây thùng đỏ phải là thứ sáng nhất màn: đỏ tươi, đai trắng, biểu tượng ngọn lửa, không chữ.
3. Nền ngõ lát đá có rãnh giữa dẫn mắt dọc theo dây thùng; hai bên là sân đất màu cát.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 55, commit màn `f51b3fd1`. Khung 1320×2868 x 0.224–0.776, y 0.216–0.814.
- **Luật đợt 1 trượt:** `Yw7` (ngòi 1 + dãy A 6 = 7/28) **WIN 90.9 % và 92.5 %** (web 80.8); `Yw9` (9/28) **WIN 91.7 %** (web 46.2). 15/15 thùng nổ; A1–A3 đổ hết, **dãy B cũng đổ gần hết trong cùng đợt** (B1 60–63/64, B2 47–52/55, B3 41–44/46): trên Unity dãy A ngã qua ngõ kéo luôn dãy B, nên bài "thứ tự nổ" bị bỏ qua.
- Không chạy tiếp (lời giải `Y~`, bot mù, m6phys) vì đã trượt.
- Gợi ý: dãy B phải đứng được khi dãy A ngã vào (ngõ rộng hơn hoặc B chắc hơn ở mặt quay về ngõ), đo `L73:Yw7` trên Unity < 85 % với khoảng ≥ 5 điểm.
