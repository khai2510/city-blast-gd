# Màn 64 · Triple Core · phiếu (U-301)

**Bậc:** Khó. **Bài:** L6 "dồn bom chỗ cứng".
**Chữ:** `tip` trống · `dud` "The thick part still holds!" · `ftip` **"Pile them on the thick core."** (6 từ).

## Người chơi thấy gì
Ba tháp bê tông, mỗi tháp có một lõi xám dày lộ ra giữa các cột gầy. Tháp cao nhất có lõi ở giữa, hàng cột gầy quay về phía người chơi. Thử đầu tiên: bắn hàng cột gầy đó. Tháp cao ngả qua tháp thấp ở giữa và đè nát một nửa. Còn lại tháp thứ ba: bắn hết cột trước mặt nó vẫn đứng, vì lõi nằm ở mặt sau. Người chơi dừng quanh 65–80 %. Cách gỡ: xoay máy ra sau, chồng bom lên lõi. Khoảnh khắc đẹp: tháp 62 m nằm vắt qua tháp giữa.
Khác màn kề: L63 một tháp gạch và trường xanh, L65 dãy nhà xưởng vẽ. Khác L43 (tháp đôi và thùng dầu) và L48 (hai tháp thép).

## Bố cục (toạ độ web)
Đối xứng qua đường nhìn của camera: hai tháp đứng sau hai bên, tháp thấp ở giữa phía trước. Bãi (0, 0) r 20, góc xa nhất 18 m.
| Id | Vị trí (x, z) | Đáy | Cao | Lõi | Chỗ đặt lõi | Cột gầy |
|---|---|---|---|---|---|---|
| A | (−12, 2) | 8 × 8 | 62 | 3.4 m, 7 TNT | giữa nhà | hai hàng 4 cột, trước và sau |
| B | (0, −11.5) | 6.2 × 6.2 | 21 | 3.3 m, 6 TNT | mặt sau (z−), phải xoay máy | một hàng 3 cột ở mặt trước |
| C | (1.6, 1.6) | 6.2 × 6.2 | 18 | 2.5 m, 3 TNT | mặt trước (z+), thấy ngay | một hàng 3 cột ở mặt sau |

## Kết cấu và màu
Kiểu mới `g7uCore64` (`lv/K64-core.js`): tầng trệt một lõi `rc` dày và một hoặc hai hàng cột bê tông (A: 1.5 m, 3 TNT một cột, hai cột cạnh nhau chỉ cần 2 + 2 vì nổ lan; B và C: 1.35 m, 3 TNT), trên là các đoạn lõi rỗng, sảnh kính lùi vào trong (chỉ là hình). Luật: chỉ A có luật `tip` n 2, `reach 1.3` (hai cột liền nhau), `hold 2.5`, `shove 2.5`, `pierTnt 2.8`, lõi giữ máu riêng bằng `hpK`; B và C không luật, mất lõi là gục, mất hết cột vẫn đứng. Sàn trệt của A tách hai nửa (nửa sau là tầng 1) để tháp đổ rồi không còn mẩu sàn đứng trên lõi.
Màu: A vàng cát `#F3D9A4`, B xanh bạc hà `#9CCDB0`, C cam san hô `#F29B74`; lõi xám `#7F8A8C` / `#5F696B`; nẹp `#FBF6E8`. Không xanh dương.

## Lời giải
10 quả ở đợt 1 (42 % số TNT): hai cột giữa hàng trước của A mỗi cột 2 quả, 6 quả chồng lên lõi B từ phía sau. Web: 92.5 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 76 | 140 | 24 | 92.5 % | 2/6 (TB 81.7) | 4/6 (TB 89.1) | 3/6 (TB 86.2) |
Đo với `KEEPHP=1` (vết nứt giữ giữa các đợt như Unity). Tổng 9/18 = 50 %, không ai thắng ở đợt 1. Cả 9 lượt thua nằm trong 74–81 %. TNT trung bình khi chơi 94 %.
Đứng yên 8 s: 0 gãy, lệch 0.002.
Tự phá: 1 quả mỗi cột giữa của A: 0 %. 12 quả dồn một cột A: A đổ, 73.3 %. 12 quả vào lõi A: 69.2 %, 24 quả: 74.5 %. Riêng A (4 quả): 71 %. Lõi B 5 quả: 0 %, 6 quả: B đổ, 10.4 %. 12 quả rải ba cột trước của B: 1.6 %. Lõi C 3 quả: 6.1 %. A đợt 1 rồi B đợt 2 (10 quả): 90.2 %. Quét thêm 80 cách bắn 8 quả quanh chân và thân nhà A: 2 cách thắng (90 % và 86 %), đều là 4 + 4 quả vào hai phía đối nhau của A (mặt x+ và mặt x− khuất), tức phải xoay máy; chấp nhận cho màn Khó.

## Rủi ro khi sang Unity
- Tháp B và C đứng trên lõi lệch tâm và một hàng cột: lệch đứng yên trên web 0.002 (ngưỡng 0.05). Đo lại trước tiên.
- Tháp A phải nằm trúng tháp C: nếu Unity ngả lệch thì dời C lại gần A 1 m.
- Lõi `rc` bị nổ chồng có thể đứt mối nối đất trước khi hết máu: thử 5 quả, tháp B phải đứng.

## Gợi ý art
1. Lõi xám thô có vệt ván khuôn, to và nặng; cột trắng gầy: tương phản phải thấy ngay.
2. Ba tháp ba màu vàng cát, xanh bạc hà, cam san hô, cùng nẹp trắng dọc.
3. Phòng máy trên mái cùng màu xám với lõi, đặt đúng trên lõi: nhìn mái đoán được lõi ở đâu, kể cả khi chân bị che.
