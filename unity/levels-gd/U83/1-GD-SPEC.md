# Màn 83 · Long Gallery · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 83. Bài **L5 thứ tự nổ**. Slot 83. Kiểu nhà mới `g7uGallery83` (file `lv/K83-gallery.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** theo các cổng của dự án (01/01, đo với vết nứt giữ giữa các đợt như Unity). **Còn hở:** cố ý tìm thì 14 trong 30 quả thắng được trong một đợt (mục 6). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Phòng tranh bốn khối quây một sân nhỏ, chia hai cánh song song. Mỗi cánh một khối cao bên trái và một khối thấp bên phải; cờ triển lãm treo dọc thân. Giữa sân có một tháp thang, không góc nhìn nào thấy chân nó |
| Thử đầu tiên | Bắn khối thấp ở gần vì trụ mỏng, rồi cắt riêng từng khối cao: hết bom khi mới đổ ba khối |
| Khoảnh khắc "à" | Cho khối cao ngã trước, khối thấp cùng cánh bị đè sập. Bốn khối đổ rồi mới thấy tháp thang còn đứng trong sân: phải chừa bom cho nó |
| Khoảnh khắc đã mắt | Khối 60 m ngã ngang qua khối 42 m, bụi tan thì tháp thang lộ ra một mình giữa sân |
| `ftip` (thua) | **Save TNT for the court.** (5 từ) |
| `dud` | "In each wing, the tall one goes first!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai cánh song song trục x, cách nhau 4.8 m; trong mỗi cánh hai khối cách nhau 4.8 m. Tháp thang đứng đúng giao hai lối đi.
| Khối | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| A (cao, cánh sau) | (−5.8, −6.2) | 6.8 × 7.6 m | 60 m | 32 % |
| B (thấp, cánh sau) | (5.8, −6.2) | 6.8 × 7.6 m | 42 m | 20 % |
| C (cao, cánh trước) | (−5.8, 6.2) | 6.8 × 7.6 m | 50 m | 28 % |
| D (thấp, cánh trước) | (5.8, 6.2) | 6.8 × 7.6 m | 32 m | 16 % |
| Q (tháp thang) | (0, 0) | 3.8 × 3.8 m | 24 m | 4 % |

Góc xa nhất 14.3 m. Chân Q khuất ở cả bốn góc nhìn (đã dò tia): muốn đặt bom vào Q thì phải có ít nhất một khối đã đổ. Mặt +x của C lộ ở góc mở, mặt +x của A lộ sau khi xoay một nấc.
Khác màn bên: L82 là một tháp giữa vành bậc thang; L84 là bốn toà mỗi toà một mặt yếu, không có gì giấu trong sân.

## 3. Vật liệu và bảng màu
Khung bê tông kem, tường gạch bốn màu `#B5583C`, `#C98A4B`, `#8E4B43`, `#C47A52`; tháp thang đá kem `#D9CBB0`; cờ vàng `#D9A336`, lục `#2F7F86`, đỏ `#A63A3A`; mái răng cưa kính và đá phiến.
Chịu lực: A, C tám trụ ở tầng trệt (`stiff-tip`, hai trụ kề nhau mất thì ngã, `pierTnt` 4.2 và 4.1). Riêng mặt quay về khối thấp cùng cánh là mặt mảnh: trụ 1.7 m và sảnh kính, ba quả một trụ; ba mặt kia trụ 2.2 m, bốn quả một trụ. B, D trụ 1.5 m (`weak-tip`, `pierTnt` 1.6, hai quả); Q bốn trụ 1.2 m (`weak-tip`, `pierTnt` 2.7, ba quả).

## 4. Lời giải mẫu (19 trong 30 quả, hai đợt)
Đợt 1 (12 quả): A mặt +x, 3 + 3 quả ở trụ giữa và trụ sau: A ngã lên B. C mặt +x, 3 + 3 quả ở trụ trước và trụ giữa: C ngã lên D: 73.2 %. Còn Q đứng giữa sân và chân D.
Đợt 2 (7 quả): Q mặt +x, 3 quả ở một trụ; D mặt +z, 2 + 2 quả: 88.3 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 128 | 266 | 30 | 0 | 0 gãy, trôi 0.002 m | 73.2 → 88.3 % (19 quả) | 5/6 | 3/6 | 5/6 |

Cộng 13/18 = 72 % (`blind 6`, dải Thường 70–90 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 22.8, thuong 28.8, gioi 29.5. Cả năm lượt thua dừng ở 76–80 % vì tháp thang còn đứng trong sân, đúng ý bài.
Bản đầu 17/18 (hơi dễ). Bốn lần chỉnh: (1) trụ A, C dày hơn: 12/18 nhưng vai giỏi chỉ 1/6; (2) thêm mặt mảnh: 13/18 nhưng lời giải mẫu không tới vạch; **(3) mặt mảnh chỉnh lại: 13/18 (bản này)**; (4) mọi trụ dày hơn nữa: 9/18.

## 6. Tự phá (đo trên vật lý web)
- Quét lối thắng rẻ: dồn 8 quả vào từng khối của A, B, C và 4 + 4 quả vào hai trụ gần nhau, cao tới 60 m, tổng 169 lần thử, **không lần nào thắng**; cao nhất 45 % (4 + 4 quả ở hai trụ của C).
- Nửa số bom (15 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 45.5 %; bom của lời giải dồn một đợt 15 quả 76.1 %; rải theo chồng 3 quả, 30 cách: cao nhất 47.6 %.
- **Lối rẻ nhất khi cố ý tìm: 14 quả một đợt, 93.6 %.** B mặt −z 3 quả, D mặt −z 3 quả, A mặt −x 4 quả, C mặt −x 4 quả: mỗi khối một chồng ở đúng trụ thì khối cao ngã đè luôn tháp thang. Chỗ đúng trên A chỉ có 5 trong 22 mặt, trên C 6 trong 22 mặt. Bot 18 lượt không lượt nào thắng ở đợt 1.
- **Đề xuất nếu muốn chặn (chưa đo):** chân D chịu bốn quả thay vì ba, B cũng vậy: lối rẻ nhất lên 16 quả, quá nửa số bom.
- 3 quả ở lưng B làm B ngã đè A: 36 %. Là lối mở màn khéo nhất, không đủ thắng.

## 7. Rủi ro khi sang Unity
- C ngã ra sau tựa vào A: trên Unity có thể tựa lâu hơn; A đổ thì hết chỗ tựa. Nếu thấy kẹt, nới lối giữa hai cánh lên 5.5 m. Không bớt TNT.
- Mảnh của khối cao rơi vào sân có thể làm gãy trụ Q sớm: thắng trong một đợt thì nâng `pierTnt` của Q lên 3.
- Kiểm chân Q khuất ở cả bốn góc trên khung máy thật (góc nghiêng camera 0.36).

## 8. Gợi ý art
1. Phòng tranh hiện đại: khung bê tông kem, ô gạch ấm, cửa kính cao ở tầng trệt sáng đèn.
2. Cờ triển lãm dài vàng, lục, đỏ là màu nhấn; mái răng cưa bằng kính lấy sáng.
3. Sân trong lát đá sáng, tháp thang màu kem nhạt hơn bốn khối để khi lộ ra là thấy ngay.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 60, commit màn `e3c7b555`. Khung 1320×2868 x 0.181–0.811, y 0.214–0.868.
- **Luật đợt 1 trượt:** `Yw10` (10/30 = 1/3) **WIN 91.6 % và 94.3 %** (web 36.5): A 31/31, B 23–24/29, C 27/27, D 18–20/25, Q 3–7/11. Trên Unity A ngã lên B và C ngã lên D hạ gần hết với 10 quả (web cần 12 quả mới 73.2 %).
- `Yone` (15/30, > 1/3, chỉ ghi) WIN 95.5 %. Không chạy tiếp vì đã trượt.
- Gợi ý: B và D phải đỡ được A, C ngã vào (trên Unity cú đè mạnh hơn web); đo `L83:Yw10` trên Unity < 85 % với khoảng ≥ 5 điểm.
