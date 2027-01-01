# Màn 54 · Twin Banks · phiếu (U-301, lô L51–L60)

Bậc **Khó (H)**. Bài **L6 dồn bom chỗ cứng**. Slot 54. Hai kiểu nhà mới `g7uBank54` (tháp ngân hàng), `g7uVault54` (hầm bạc) trong `lv/K54-bank.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai tháp ngân hàng đá vôi 62 m giống hệt nhau ở hai bên, ở giữa phía trước là khối hầm bạc granit 22 m, mỗi mặt một cửa két đồng tròn rất to |
| Thử đầu tiên | Rải bom dưới chân hai tháp. Hai tháp đổ, được 70–77 %, hầm bạc vẫn đứng |
| Vì sao chưa được | Trụ hầm bạc là đá granit dày 2.3 m đai đồng: bom rải chỉ làm sứt |
| Cách hay | Cho hai tháp ngã chụm lên hầm bạc, rồi dồn 3–4 quả vào một trụ hầm, hai trụ cạnh nhau |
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
Khe tháp – hầm 8.1 m: tháp ngã vào trong là nằm vắt qua hầm. Góc xa nhất 17.8 m (bãi bán kính 19 m). Khối lượng: A 37 %, B 37 %, V 26 %. Chỉ còn sót: A = 38 %, B = 38 %, V = 70 %.
Khác màn bên: L53 là ba xưởng song song; L55 là vòng nhà thấp quanh sân.

## 3. Vật liệu và bảng màu
Đá vôi `#DDD2BA` / `#EDE5D2` / `#B5A88E`, granit `#8C877F` / `#6B6761`, đồng `#6B5136` / `#9C7A4C`, vàng `#DDA63F`, kính tối `#3E5159`, tầng trên hầm đá đặc cùng màu granit.
Chịu lực: tháp đứng trên 4 trụ đá 1.5 m, mất hai trụ thì ngã (`stiff-tip`, `pierTnt 1.3`, `shove 5`, `shoveAll 1`); hầm bạc 4 trụ granit 2.3 m đai đồng (`stiff`, `reach 1.25`, `pierTnt 3`): mỗi trụ cần 3–4 quả chồng, mất hai trụ cạnh nhau thì sập hẳn. Ba tầng trên của hầm là đá đặc, cửa sổ hẹp (máu khối ×4 để tháp đè lên chỉ làm sứt; đó không phải chỗ cần bắn).

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ mặt x+ của A và 2 + 2 ở hai trụ mặt z+ của B, hai tháp ngã lên hầm. Đợt 2: 4 + 4 quả ở hai trụ mặt x+ của hầm bạc.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 111 | 234 | 29 | 0 gãy, trôi 0.003 m | 77.1 → 96.2 % | 0/6 (TB 29 TNT) | 4/6 (TB 27.3 TNT) | 3/6 (TB 27 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **7/18 = 39 %** (dải Khó 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 11/11.
Điểm cuối từng ván: moi 73, 70, 72, 73, 76, 72 · thuong 93, 73, 91, 97, 72, 94 · gioi 71, 73, 97, 73, 98, 98.

## 6. Tự phá
- Một quả đúng trụ tháp: 1 %. Rải hết bom lên tường hầm: 0.5 %. Dồn hết bom vào một điểm: nhiều nhất hạ được một toà, không đủ 85 % (suy từ luật hai trụ và bán kính nổ, không có lệnh đo riêng).
- Bắn rải từng quả (moi): đổ được hai tháp rồi dừng ở 70–76 %. Người chơi thấy rõ thứ còn lại là hầm bạc và chữ thua nói cách.
- Số quả là nút chỉnh cuối: 30 quả cho 11/18, 29 quả cho 7/18 (còn 5 quả cuối, bot `gioi` chia thành 2 + 3 nên thiếu). Tỉ lệ nhạy với một quả: sang Unity đo lại số này trước khi chỉnh kết cấu.
- Không toà xanh. Hầm ở góc gần, bốn mặt đều chạm được khi xoay máy, kể cả sau khi tháp nằm xuống.

## 7. Rủi ro khi sang Unity
- Trên Unity máu không hồi giữa các đợt: bom rải nhiều đợt vào hầm có thể cộng dồn và phá được trụ. Nếu người rải thắng quá nhiều: tăng `pierTnt` hầm lên 3.8.
- Tháp ngã lên hầm trên Unity nặng hơn: nếu hầm sập ngay vì bị đè thì màn thành Thường, lúc đó lùi hai tháp ra xa hầm 1–2 m.
- Cửa két là trang trí gắn vào tường trệt: kiểm chúng bật ra cùng tường khi nổ.

## 8. Gợi ý art
1. Hai ngân hàng cổ điển bằng đá vôi, viền vàng; sạch, sáng, trông giàu có nhưng chân mảnh.
2. Hầm bạc lùn và tối màu so với hai tháp, granit thô đai đồng, cửa két tròn sáng bóng: thứ nặng nhất trong màn.
3. Quảng trường trước hầm trống, lát đá; mắt đi từ hai tháp xuống đúng cửa két.
