# Màn 54 · Twin Banks · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)** từ 01/01 trưa (trước đó Khó). Bài **L6 dồn bom chỗ cứng**. Slot file 54. Hai kiểu nhà mới `g7uBank54` (tháp ngân hàng), `g7uVault54` (hầm bạc) trong `lv/K54-bank.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 48** (nhịp khó 01/01 trưa: 48 là Thường, 54 là Khó, nên đổi chỗ với Steel Exchange; không dựng lại toà, chỉ dày trụ tháp). Tên file vẫn theo số 54.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai tháp ngân hàng đá vôi 62 m giống hệt nhau ở hai bên, ở giữa phía trước là khối hầm bạc granit 22 m, mỗi mặt một cửa két đồng tròn rất to |
| Thử đầu tiên | Rải bom dưới chân hai tháp. Hai tháp đổ, được khoảng 70–75 %, hầm bạc vẫn đứng |
| Vì sao chưa được | Trụ hầm bạc là đá granit dày 2.3 m đai đồng: một quả chỉ làm sứt |
| Cách hay | Cho hai tháp ngã chụm lên hầm bạc, rồi dồn 3 quả vào một trụ hầm, hai trụ cạnh nhau |
| Khoảnh khắc đã mắt | Hai tháp 62 m ngã từ hai phía, bắt chéo nhau đè lên hầm bạc; cú dồn cuối làm hầm sụp cả khối |
| `ftip` (thua) | **Thick piers need stacked bombs.** (5 từ) |
| `dud` | "Thick stone needs a stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Đối xứng gương qua đường chéo nhìn.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A tháp trái | −9.4, 6.6 | 7.4 × 7.4 m | 62 m |
| B tháp phải | 6.6, −9.4 | 7.4 × 7.4 m | 62 m |
| V hầm bạc | 6.9, 6.9 | 9 × 9 m | 21.8 m |
Khe tháp – hầm 8.1 m: tháp ngã vào trong là nằm vắt qua hầm. Góc xa nhất 17.8 m (bãi bán kính 19 m). Khối lượng: A 37 %, B 37 %, V 25 %. Chỉ còn sót: A = 38 %, B = 38 %, V = 71 %.
Khác màn bên: vị trí 47 là một tháp nặng đỉnh quét dãy nhà trưng bày; vị trí 49 là bốn nhà xoáy quanh một tháp. Đây là màn hai tháp đôi duy nhất trong đoạn 41–60.

## 3. Vật liệu và bảng màu
Đá vôi `#DDD2BA` / `#EDE5D2` / `#B5A88E`, granit `#8C877F` / `#6B6761`, đồng `#6B5136` / `#9C7A4C`, vàng `#DDA63F`, kính tối `#3E5159`, tầng trên hầm đá đặc cùng màu granit.
Chịu lực: tháp đứng trên 4 trụ đá 1.75 m, mất hai trụ thì ngã (`stiff-tip`, `pierTnt 2.2`: 2 quả một trụ, `shove 5`, `shoveAll 1`); hầm bạc 4 trụ granit 2.3 m đai đồng (`stiff`, `reach 1.25`, `pierTnt 3`): mỗi trụ cần 3 quả, mất hai trụ cạnh nhau thì sập hẳn. Ba tầng trên của hầm là đá đặc, cửa sổ hẹp (máu khối ×4 để tháp đè lên chỉ làm sứt; đó không phải chỗ cần bắn).

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ mặt x+ của A và 2 + 2 ở hai trụ mặt z+ của B, hai tháp ngã lên hầm. Đợt 2: 4 + 4 quả ở hai trụ mặt x+ của hầm bạc. Hết 16 trên 30 quả; đợt 1 một mình mới được ≈ 75 %.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 111 | 234 | 30 | 0 gãy, trôi 0.003 m | 74.5 → 95.4 % | 6/6 (TB 22.3 TNT) | 3/6 (TB 30 TNT) | 6/6 (TB 26.3 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **15/18 = 83 %** (dải Thường 70–90 %). Ván thua kết thúc trong khoảng 70–84 %: 2/3.
Điểm cuối từng ván: moi 99, 99, 93, 88, 98, 98 · thuong 98, 75, 73, 29, 92, 89 · gioi 97, 96, 92, 96, 98, 98.
Bản sáng 01/01 là bậc Khó (trụ tháp 1.5 m, 1 quả một trụ, 29 quả): 7/18 lúc web còn hồi độ bền giữa các đợt; đo lại `KEEPHP=1` bản đó thắng 11/12. Bịt kín hai mặt phố của hầm để giữ bậc Khó thì hầm lại đổ theo cú ngã của tháp (6/6 lượt thắng). Nhịp mới cần màn Thường nên lấy lại hầm cũ, dày trụ tháp lên 1.75 m, 30 quả.

## 6. Tự phá
- Một quả đúng trụ tháp: 0.4 %. Rải hết bom lên tường hầm: 0.4 %. Dồn hết bom vào một điểm: nhiều nhất hạ được một toà, không đủ 85 % (suy từ luật hai trụ và bán kính nổ, không có lệnh đo riêng).
- Bắn rải từng quả (moi) vẫn thắng, mất 3–6 đợt và trung bình 22 quả: vết nứt giữ lại nên rải lâu cũng tới. Dồn đúng thì nhanh hơn: lời giải hết 16 quả.
- Ván thua là của người bắn chùm: hai đợt đầu dồn vào một tháp và hầm, còn 6 quả thì không kịp hạ tháp còn lại.
- Không toà xanh. Hầm ở góc gần, bốn mặt đều chạm được khi xoay máy, kể cả sau khi tháp nằm xuống.

## 7. Rủi ro khi sang Unity
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu thắng trên 9/10: trụ hầm lên 2.5 m, `pierTnt 4.1` (4 quả một trụ), không bớt bom.
- Tháp ngã lên hầm trên Unity nặng hơn: nếu hầm sập ngay vì bị đè thì đợt 1 có thể thắng luôn với 8 quả, lúc đó lùi hai tháp ra xa hầm 1–2 m.
- Cửa két là trang trí gắn vào tường trệt: kiểm chúng bật ra cùng tường khi nổ.

## 8. Gợi ý art
1. Hai ngân hàng cổ điển bằng đá vôi, viền vàng; sạch, sáng, trông giàu có nhưng chân mảnh.
2. Hầm bạc lùn và tối màu so với hai tháp, granit thô đai đồng, cửa két tròn sáng bóng: thứ nặng nhất trong màn.
3. Quảng trường trước hầm trống, lát đá; mắt đi từ hai tháp xuống đúng cửa két.
