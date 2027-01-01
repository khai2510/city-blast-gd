# Màn 64 · Triple Core · phiếu (U-301)

**Bậc:** Khó. **Bài:** L6 "dồn bom chỗ cứng".
**Chữ:** `tip` trống · `dud` "The thick part still holds!" · `ftip` **"Pile them on the thick core."** (6 từ).

## Người chơi thấy gì
Ba tháp bê tông mảnh, mỗi tháp đứng trên một lõi xám dày và hai cột gầy; lõi chạy tiếp lên mặt tháp thành một sống sẫm nên nhìn xa cũng biết bên nào là lõi. Tháp cao nhất quay hai cột gầy về phía người chơi. Thử đầu tiên: bắn hai cột gầy đó. Tháp cao ngả qua tháp thấp ở giữa và đè bẹp nó. Còn lại tháp thứ ba, quay lõi dày về phía mình: bắn rải không ăn thua, người chơi dừng quanh 65–83 %. Cách gỡ: chồng bốn quả lên lõi. Chỉ cắt hai cột gầy thì tháp này vẫn đứng trên lõi. Khoảnh khắc đẹp: tháp 62 m nằm vắt qua tháp giữa.
Khác màn kề: L63 một tháp gạch và trường xanh, L65 dãy nhà xưởng vẽ. Khác L43 (tháp đôi và thùng dầu) và L48 (hai tháp thép).

## Bố cục (toạ độ web)
Đối xứng qua đường nhìn của camera: hai tháp đứng sau hai bên, tháp thấp ở giữa phía trước. Bãi (0, 0) r 20, góc xa nhất 18 m.
| Id | Vị trí (x, z) | Đáy | Cao | Lõi | Lõi quay về |
|---|---|---|---|---|---|
| A | (−12, 2) | 8 × 8 | 62 | 3.4 m | x− (khuất) |
| B | (0, −11.5) | 6.2 × 6.2 | 24 | 2.9 m | z+ (thấy) |
| C | (1.6, 1.6) | 6.2 × 6.2 | 21 | 2.4 m | z+ (thấy) |

## Kết cấu và màu
Kiểu mới `g7uCore64` (`lv/K64-core.js`): tầng trệt một lõi `rc` (A và B 4 TNT, C 3 TNT, chồng một chỗ) và hai cột 1.25 m (A 1 TNT, B và C 2 TNT), trên là các đoạn lõi rỗng, sảnh kính lùi vào trong (chỉ là hình). Luật: chỉ A có luật `tip` n 2, `reach 2.6`, `hold 2.5`, `shove 2.5`, `pierTnt 1`, lõi giữ máu riêng bằng `hpK`; B và C không luật, mất lõi là gục. Sàn trệt của A tách hai nửa (nửa trên lõi là tầng 1).
Màu: A vàng cát `#F3D9A4`, B xanh bạc hà `#9CCDB0`, C cam san hô `#F29B74`; lõi xám `#7F8A8C` / `#5F696B`; nẹp `#FBF6E8`. Không xanh dương.

## Lời giải
6 quả ở đợt 1: hai cột gầy của A mỗi cột 1 quả, bốn quả chồng lên lõi B. Web: 88.3 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 68 | 123 | 24 | 88.3 % | 0/6 (TB 72.5) | 4/6 (TB 80.8) | 4/6 (TB 85.5) |
Đứng yên 8 s: 0 gãy, lệch 0.036.
Tổng 8/18 = 44 %, đúng dải Khó. 10 lượt thua: 5 lượt ở 74–84 %, 4 lượt ở 64–67 % (còn nguyên tháp B), 1 lượt ở 19 %.
Tự phá: dồn cả 24 quả vào lõi B: 13.6 %. Hai cột gầy của A rồi 3 quả vào lõi B: 65.1 % (thiếu một quả là lõi còn nguyên). Phá lõi A từ phía khuất (4 quả): A ngả ra ngoài, không đè được ai, 62.6 %; bắn tiếp lõi B và C mỗi lõi 4 quả thì được 94.2 %, tốn gấp đôi.

## Rủi ro khi sang Unity
- Mỗi tháp chỉ ba chân: lệch đứng yên trên web 0.036 (ngưỡng 0.05). Đo lại trước tiên.
- Tháp A phải nằm trúng tháp C: nếu Unity ngả lệch thì dời C lại gần A 1 m.
- Lõi `rc` bị nổ chồng có thể đứt mối nối đất trước khi hết máu: thử 3 quả, tháp B phải đứng.

## Gợi ý art
1. Lõi xám thô có vệt ván khuôn, to và nặng; cột trắng gầy: tương phản phải thấy ngay.
2. Ba tháp ba màu vàng cát, xanh bạc hà, cam san hô, cùng nẹp trắng dọc.
3. Sống lõi chạy suốt mặt tháp lên tới phòng máy trên mái, đọc được cả khi chân bị che.
