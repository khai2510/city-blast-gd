# Màn 75 · Student Yards · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)** từ 01/01 trưa (trước đó Nghỉ), ngay sau màn Khó L74. Bài **L2**: đổ chùm. Slot file 75. Kiểu nhà mới `g7uDorm75` (file `lv/K75-dorms.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 75** (nhịp khó 01/01 trưa: 75 là Thường). Nhà và bố cục giữ nguyên, không bớt bom; chỉ dày trụ tầng trệt từ 0.9 m gạch trơn lên 1.25 m ốp đá, một quả làm nứt, hai quả mới vỡ.
Trạng thái: **ĐẠT trên web** (01/01 chiều, vết nứt giữ nguyên giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Khu ký túc xá: chín nhà gạch kính, ban công nhiều màu, vườn và tấm pin trên mái, chia ba cụm quanh ba sân chữ L, cụm sau cao nhất |
| Thử đầu tiên | Mỗi nhà một quả ở chân: trụ đá nứt, nhà vẫn đứng |
| Vì sao chưa được | Bốn trụ góc dày 1.25 m ốp đá, cần hai quả vào đúng một trụ |
| Khoảnh khắc đã mắt | Nhà góc sân ngã vào nhà giữa, nhà giữa với tới cụm bên kia: cả ba sân đổ nối nhau |
| Vì sao có thể chưa xong lượt đầu | Chín nhà cao gần bằng nhau, lượt đầu thường mới hạ 3–5 nhà; còn một nhà đứng thì điểm kẹt dưới 60 % |
| `ftip` (thua) | **Two bombs on one pier.** (5 từ) |
| `dud` | "One bomb only cracks a pier!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Ba cụm ba nhà, mỗi cụm một sân chữ L: cụm A ở sau, B bên phải, C bên trái; phía trước để trống nên nhìn suốt vào sân giữa.
| Toà | x, z | Cao |
|---|---|---|
| A1, A2, A3 (sau) | (−11.4, −5), (−5, −11.4), (−5, −5) | 25.4–25.9 m (5 tầng) |
| B1, B2, B3 (phải) | (5.4, −6.4), (11.8, −6.4), (11.8, 0) | 20.7–21.9 m (4 tầng) |
| C1, C2, C3 (trái) | (−6.4, 5.4), (−6.4, 11.8), (0, 11.8) | 20.7–21.9 m (4 tầng) |
Mặt bằng mỗi nhà 3.9 × 3.9 m, khe trong cụm 2.5 m, khe giữa hai cụm 6.5 m (nhà cụm A cao 25 m với tới). Góc xa nhất 16.4 m.
Khác màn bên: L74 là tháp trong vỏ gạch và hai nhà gác, L76 là văn phòng cao nghiêng.

## 3. Vật liệu và bảng màu
Gạch `#C9583A`, tường phủ vữa kem `#F1DFB6` và hồng đất `#E9C3AB`, khung trắng kem `#FBF7EC`. Ban công và cửa: cam `#E2803A`, ngọc `#2F8F83`, vàng `#E5B53B`, hồng đậm `#C9566B`. Kính chỉ từ tầng 1 trở lên (tầng trệt toàn gạch để kính không kéo trụ).
Chịu lực: bốn trụ góc 1.25 m, chân và đầu ốp đá kem, thân chia lớp đá; `pierTnt 2` (một quả chỉ làm nứt, hai quả vỡ), luật nền `weak-tip` (mất một trụ góc là nhà ngã về phía đó), `shove 1.5`.

## 4. Lời giải mẫu (18 TNT, hai lượt)
1. Cụm sau và cụm trái, mỗi nhà 2 quả vào một trụ góc: A1 (x+), A2 (z+), A3 (z+), C1 (z+), C2 (x+).
2. Cụm phải và nhà cuối cụm trái, mỗi nhà 2 quả: B1 (x+), B2 (z+), B3 (z+), C3 (x+).

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 369 | 789 | 32 | 0 gãy, trôi 0.007 m | 42.1 → 97.7 % (10 + 8 = 18 TNT) | 6/6 (TB 25.5 TNT) | 4/6 (TB 30.7 TNT) | 6/6 (TB 29.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Hai lượt thua đều của vai thường (57.6 % và 81.6 %): dồn 3–4 quả một chỗ nên hết TNT khi còn đúng một nhà (B2, C1). Không ai thắng ngay đợt đầu.

## 6. Tự phá
- Một quả vào nhà A1: 0.3 %, trụ chỉ nứt. Dồn 11–13 TNT vào một cụm: 20–41 %. Không có lối thắng rẻ một điểm.
- Mọi nhà đều thấy chân ở góc mở hoặc sau một lần xoay. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Khe giữa cụm A và B, C là 6.5 m: nếu nhà vỡ vụn thay vì ngã nguyên thì mất phần nối cụm; vẫn đủ TNT để bắn từng nhà (32 quả cho 9 nhà).
- Kính tầng trên vỡ nhiều: kiểm số mảnh và khung hình trên máy.
- Nếu Unity chặt hơn web (hai quả một trụ mà nhà vẫn đứng), hạ `pierTnt` xuống 1.5 trước khi tăng TNT.

## 8. Gợi ý art
1. Khu ở sinh viên buổi sáng: gạch đỏ, khung cửa kem, mỗi nhà một màu ban công để phân biệt.
2. Mái có vườn cây bụi, tấm pin mặt trời, sân bóng nhỏ; sân chữ L lát cỏ, ghế gỗ, xe đạp vẽ phẳng trên nền.
3. Kính màu ngọc nhạt có vệt sáng, ban đêm vài ô sáng vàng; không chữ, không biểu tượng trường thật.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 56, commit màn `e5a32d6c`. Đứng yên 10 s: 789 / 789, điểm 0.01. Khung 1080×1920 x 0.066–0.934, y 0.286–0.758; 1320×2868 x 0.065–0.935, y 0.329–0.721 (đạt).
- Luật đợt 1: `Yw10` LOSE 46.1 % (đạt). `m6phys 56:S` A3 OK(stood); `56:T` lowKeep 36.1, điểm 6.2.
- **Lời giải `V10,8` 1/2:** WIN 99.9 %, rồi **LOSE 55.0 %**: lượt 2 **A2 (2 quả mặt z+) chỉ 10/46 khối** ở đợt 1 (đợt 1 34.4 % thay vì 45.5 %) và vẫn đứng sau đợt 2.
- Gợi ý: trụ góc A2 với 2 quả đang sát ngưỡng trên Unity; cho A2 ngã chắc với đúng 2 quả (như A1, A3), đo lại lời giải 2/2.
