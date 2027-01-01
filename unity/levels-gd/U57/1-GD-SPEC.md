# Màn 57 · Iron Exchange · phiếu (U-301, lô L51–L60)

Bậc **Khó (H)**. Bài **L3 dọn trước, mở sau**. Slot 57. Hai kiểu nhà mới `g7uIron57` (khối văn phòng), `g7uTrade57` (nhà giao dịch cột sắt và nhà góc) trong `lv/K57-iron.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một khối văn phòng gạch 62 m đứng chắn ngay phía trước, hai nhà góc nhỏ hai bên. Nhà giao dịch phía sau gần như bị che hết: chỉ thấy khi xoay máy hoặc khi khối văn phòng đổ |
| Thử đầu tiên | Đánh khối văn phòng. Nó đổ, lộ ra nhà giao dịch trên bốn cột sắt tán đinh |
| Vì sao chưa được | Cột sắt dày 2 m: bom rải không ăn, còn nó đứng thì dừng ở ≈ 70 % |
| Cách hay | Cho khối văn phòng ngã lên một nhà góc để tiết kiệm bom, rồi dồn 3–4 quả vào từng cột sắt |
| Khoảnh khắc đã mắt | Khối văn phòng nằm xuống như mở màn, mái kính phía sau hiện ra, cú dồn cuối làm mái kính rơi vào trong |
| `ftip` (thua) | **Clear the front, then stack.** (5 từ) |
| `dud` | "Iron needs a bigger stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Đối xứng gương qua đường chéo nhìn: văn phòng ở trước, nhà giao dịch ở sau, hai nhà góc hai bên.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| T khối văn phòng (chắn trước) | 6.6, 6.6 | 8 × 8 m | 62 m |
| H nhà giao dịch cột sắt | −4.6, −4.6 | 10.4 × 10.4 m | 15.4 m (mái kính tới 18 m) |
| L, R nhà góc | (−7.4, 8.6), (8.6, −7.4) | 5.6 × 5.6 m | 15.2 m |
Khối văn phòng ngã về −x thì nằm lên L, ngã về −z thì nằm lên R. Góc xa nhất 16 m (bãi bán kính 19 m). Khối lượng: T 53 %, H 32 %, L 8 %, R 8 %. Chỉ còn sót: T = 28 %, H = 71 %, L = 86 %, R = 86 %.
Khác màn bên: vị trí 56 là nhà hát trên trục; vị trí 58 là văn phòng với kho thùng đỏ.

## 3. Vật liệu và bảng màu
Gạch `#B5654A` / `#8E4A37` / `#C98263`, sắt `#4B5359` / `#6C767C` / `#343A3F`, đinh tán `#8A949A`, đá `#D8CBB4`, kính `#5C7F88` / `#93B6BA`, đèn `#FFC56E`.
Chịu lực: văn phòng 8 trụ gạch 1.8 m, mỗi mặt ba trụ (`stiff-tip`, `pierTnt 3.2`: 3 quả một trụ, mất hai trụ cạnh nhau thì ngã, `shove 5`, `shoveAll 1`); nhà giao dịch 4 cột sắt 2 m (`stiff`, `reach 1.25`, `force 1`, `pierTnt 3.2`: 3 quả một cột, mất hai cột cạnh nhau thì sập hẳn); nhà góc 4 trụ 1.45 m (`weak`, `pierTnt 2.2`: 2 quả đúng một trụ là sập). Không cộng độ bền ẩn.

## 4. Lời giải mẫu
Đợt 1: 3 + 3 quả ở hai trụ mặt x− của văn phòng (ngã lên L), 2 quả ở R. Đợt 2: 4 + 4 quả ở hai cột sắt mặt x+ của nhà giao dịch.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 130 | 279 | 32 | 0 gãy, trôi 0.002 m | 68.4 → 92.8 % | 3/6 (TB 32 TNT) | 1/6 (TB 32 TNT) | 5/6 (TB 25.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **9/18 = 50 %** (dải Khó 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 7/9.
Điểm cuối từng ván: moi 82, 99, 98, 98, 76, 79 · thuong 73, 96, 74, 14, 15, 78 · gioi 98, 96, 98, 86, 84, 99.
Bản sáng 01/01 (văn phòng 4 trụ 1.5 m, cột sắt 1.8 m, nhà góc trụ 1.2 m) đo lúc web còn hồi độ bền giữa các đợt: 9/18. Đo lại `KEEPHP=1` bản đó thắng 11/12, nên đã siết kết cấu ba lần, giữ nguyên 32 quả: (1) văn phòng 8 trụ mỏng, cột sắt 4 quả nhưng mất một cột là sập: 16/18; (2) văn phòng 3 quả một trụ, sắt 4 quả một cột và phải mất hai cột: 3/18, quá khó; (3) bản này: 9/18, mép trên của dải.

## 6. Tự phá
- Một quả đúng trụ văn phòng: 0.2 % (trụ nứt, chưa vỡ). Rải hết bom lên tường: 0.7 %. Văn phòng và nhà giao dịch đều phải mất hai trụ cạnh nhau mới đổ, nên dồn hết bom vào một điểm không thắng được.
- Bắn rải: đổ văn phòng và hai nhà góc, dừng ở khoảng 70–77 %.
- Không toà xanh. Bốn mặt nhà giao dịch đều chạm được khi xoay máy, kể cả lúc văn phòng chưa đổ.

## 7. Rủi ro khi sang Unity
- Khoá `steel` ở tầng trệt: cần nhóm trụ có `force` để luật mất trụ áp cho thép. Kiểm file nhập có giữ cờ này.
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu thắng quá 5/10: cột sắt lên 2.2 m, `pierTnt 4.1` (4 quả một cột), giữ nguyên số bom. Nhà giao dịch dùng `hold 0` (sập hẳn): kiểm nó không lún thẳng xuống rồi đứng yên trên nền.
- Văn phòng ngã vào nhà giao dịch (hướng chéo) có thể làm sập mái kính: đây là lối khéo, giữ lại.

## 8. Gợi ý art
1. Nhà giao dịch thế kỷ 19: cột sắt tán đinh, tường gạch lấp giữa, mái kính răng cưa, đồng hồ mặt trắng.
2. Khối văn phòng phía trước gạch ấm, cửa vòm cao, chân mảnh: rõ là lớp phải dọn trước.
3. Sắt sẫm lạnh, gạch đỏ ấm: hai màu tách nhau để mắt biết chỗ nào cứng.
