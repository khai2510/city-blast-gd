# Màn 57 · Iron Exchange · phiếu (U-301, lô L51–L60)

Bậc **Khó (H)**. Bài **L3 dọn trước, mở sau**. Slot 57. Hai kiểu nhà mới `g7uIron57` (khối văn phòng), `g7uTrade57` (nhà giao dịch cột sắt và nhà góc) trong `lv/K57-iron.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một khối văn phòng gạch 62 m đứng chắn ngay phía trước, hai nhà góc nhỏ hai bên. Nhà giao dịch phía sau gần như bị che hết: chỉ thấy khi xoay máy hoặc khi khối văn phòng đổ |
| Thử đầu tiên | Đánh khối văn phòng. Nó đổ, lộ ra nhà giao dịch trên bốn cột sắt tán đinh |
| Vì sao chưa được | Cột sắt dày 1.8 m: bom rải không ăn, còn nó đứng thì dừng ở ≈ 71 % |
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
Khối văn phòng ngã về −x thì nằm lên L, ngã về −z thì nằm lên R. Góc xa nhất 16 m (bãi bán kính 19 m). Khối lượng: T 52 %, H 32 %, L 8 %, R 8 %. Chỉ còn sót: T = 29 %, H = 71 %, L = 85 %, R = 85 %.
Khác màn bên: L56 là nhà hát trên trục; L58 là các dãy nhà chéo.

## 3. Vật liệu và bảng màu
Gạch `#B5654A` / `#8E4A37` / `#C98263`, sắt `#4B5359` / `#6C767C` / `#343A3F`, đinh tán `#8A949A`, đá `#D8CBB4`, kính `#5C7F88` / `#93B6BA`, đèn `#FFC56E`.
Chịu lực: văn phòng 4 trụ gạch 1.5 m (`stiff-tip`, `pierTnt 1.3`, `shove 5`, `shoveAll 1`); nhà giao dịch 4 cột sắt 1.8 m (`stiff`, `reach 1.25`, `force 1`, `pierTnt 3`, mất hai cột cạnh nhau thì sập hẳn); nhà góc `weak`, `pierTnt 1.3`.

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ mặt x− của văn phòng (ngã lên L), 2 quả ở R. Đợt 2: 4 + 4 quả ở hai cột sắt mặt x+ của nhà giao dịch.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 122 | 259 | 32 | 0 gãy, trôi 0.004 m | 69.8 → 93.5 % | 0/6 (TB 32 TNT) | 3/6 (TB 31 TNT) | 6/6 (TB 28 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **9/18 = 50 %** (dải Khó 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 8/9.
Điểm cuối từng ván: moi 83, 72, 82, 80, 78, 80 · thuong 99, 75, 98, 27, 74, 92 · gioi 100, 92, 100, 98, 90, 99.

## 6. Tự phá
- Một quả đúng trụ văn phòng: 1.6 %. Rải hết bom lên tường: 0.8 %. Văn phòng và nhà giao dịch đều phải mất hai trụ cạnh nhau mới đổ, nên dồn hết bom vào một điểm không thắng được.
- Bắn rải: đổ văn phòng và hai nhà góc, dừng ở ≈ 71 %.
- Không toà xanh. Bốn mặt nhà giao dịch đều chạm được khi xoay máy, kể cả lúc văn phòng chưa đổ.

## 7. Rủi ro khi sang Unity
- Khoá `steel` ở tầng trệt: cần nhóm trụ có `force` để luật mất trụ áp cho thép. Kiểm file nhập có giữ cờ này.
- Trên Unity máu không hồi giữa các đợt: bom rải nhiều đợt có thể phá được cột sắt. Nếu người rải thắng quá nhiều: tăng `pierTnt` lên 3.8.
- Văn phòng ngã vào nhà giao dịch (hướng chéo) có thể làm sập mái kính: đây là lối khéo, giữ lại.

## 8. Gợi ý art
1. Nhà giao dịch thế kỷ 19: cột sắt tán đinh, tường gạch lấp giữa, mái kính răng cưa, đồng hồ mặt trắng.
2. Khối văn phòng phía trước gạch ấm, cửa vòm cao, chân mảnh: rõ là lớp phải dọn trước.
3. Sắt sẫm lạnh, gạch đỏ ấm: hai màu tách nhau để mắt biết chỗ nào cứng.
