# Màn 22 · Shell Hall · phiếu (U-83 lô L21–25, làm lại L22 cho bản Unity)

Chặng: **bê tông** (mở ở 21) + gạch. Bậc: **Thường (N)**. Slot: 22.
Thay `L22.json` "Roadside Motel" (web cũ, N, 10 TNT, cao 20.2 m; dưới mức TNT > 20 và cao ≥ 60 m của RULES §3–4).
Không thẻ mới, không cơ chế mới (D-blast-NONEW). Kết cấu: catalog U-99 **#06 nhiều cụm — chia quỹ bom** (gợi ý L22) + cột bê tông dồn bom đã dạy ở L21.
Dải N (RULES §2): bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 %. Luật L3+: 10/10 thắng trong số đợt cho phép, TB ≥ 90 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Two jobs. Keep TNT for the ferry hall.** |
| Cảm giác | "Tháp khách sạn bê tông 60 m bên nhà hát mái vỏ sò ở bến cảng; đánh tháp đè nát vỏ sò, nhưng nhà ga phà bên kia vẫn đứng — phải còn bom cho nó." |
| Khoảnh khắc "phê" | tháp ngã đè 3 vỏ sò trắng vỡ tung từng lớp; đợt 2 nhà ga phà khuỵu gối đổ gọn xuống bến |
| Lần thử đầu thất bại vì | dồn hết bom vào tháp (đặt 4–5 quả/cột) → tháp + nhà hát sập nhưng còn nhà ga phà ≈ 20 % → dừng ở 78–82 %, thấy rõ cụm còn lại và đếm bom còn thiếu |
| Bom | **22 TNT**. Lời giải mẫu 14–16 (64–73 %); người chơi mới 18–20 |
| Mới | không |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | khu bến cảng hiện đại: nhà hát mái vỏ sò bê tông trắng (LANDMARKS #6, lõi bê tông) + tháp khách sạn phiến bê tông + nhà ga phà mái gấp. Không tên thật, không chép đúng dáng công trình nổi tiếng nào |
| Dáng từ xa | 3 cụm rõ: tháp xám sáng 60 m thẳng đứng · cụm vỏ sò trắng thấp xoè như cánh buồm · khối ga phà dài mái gấp răng cưa, cách bằng bến lát đá |
| 3 chi tiết | 1. 3 vỏ sò trắng chồng lệch trên bệ đá (decor gắn khối lõi) · 2. ban công ngang liền dải trên tháp khách sạn, biển mái trống · 3. mái gấp răng cưa + cửa kính dài ở ga phà |
| Chiều cao | tháp T **60 m** (RULES §4 bê tông ≥ 60; tầng trệt 6 m + 17 tầng × 3.1 m + mái 1.3 m); nhà hát S 20 m (đỉnh vỏ); ga phà F 16 m |
| Vật liệu | T thân bê tông, tầng trệt tường mở trên cột góc bê tông (`stiff-tip` pierTnt 2); S lõi bê tông `weak-tip`, vỏ là decor; F bê tông cột + gạch tường `stiff-tip` pierTnt 2 |

## 3. Phương án vẽ (Gemini, P2)
a. khách sạn phiến + nhà hát vỏ sò + ga phà mái gấp (đề xuất) · b. tháp văn phòng ban công tròn + phòng hoà nhạc mái sóng + kho cảng mái răng cưa · c. tháp căn hộ lưới + bảo tàng mái vỏ + nhà chờ tàu.
Mọi PA: 3 cụm tách bằng khoảng lát rõ, vỏ sò đọc được ở 393 px, mái/màu mỗi cụm khác nhau (U-99 #06 phần Gemini).

## 4. Bố cục
Cụm 1: T đổ **+x → S**. Cụm 2: F ở trước-trái (+z), **ngoài** vùng đổ của T (T đổ +x không chạm F; F đổ không chạm T).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp khách sạn | −7 | −3 | 9 (x) × 13 (z) m, đổ theo trục mỏng x | 60 m |
| S nhà hát vỏ sò | 8 | −5 | 11 × 12 m | 20 m |
| F ga phà | −4 | 12 | 16 (x) × 7 (z) m, dài theo x | 16 m |
Pad (0, 2), r 19; khe T – S 4.5 m, khe T – F (mép z) ≥ 5.5 m. Khối lượng ước T 52 · S 26 · F 22 % → bỏ sót F = ≤ 78 % (thua sát, đúng bài).
Che khuất (camera +X+Z): F nằm phía +z trước T nên có thể che chân T mặt z+; mặt dùng cho bài là **x+** của T (lộ, giữa T và S) — occ45 với toạ độ thật trước khi xuất; F lệch về −x đủ để tia 45° tới 2 cột x+ của T không qua F.

## 5. Kết cấu (bài học)
- T: hàng cột x+ 3 cột (z −8.5 / −3 / 2.5), cột bê tông pierTnt 2: cần 2 cột kề × 2 TNT = **4 TNT** (như L21). Rải 1 quả/cột → đứng.
- S: không đánh riêng nếu T đè trúng; còn sót vỏ góc −z → 2 TNT đợt 2.
- F: mặt dài 4 cột chân mặt z+ (lộ); đổ +z ra bến cần **3 cột kề × 2 TNT = 6** (BaseRule n 3, gap ≥ 5 m). Rải 1/cột → sứt, đứng.
- Đường thật: 4 (T) + 2 (S sót) + 6 (F) = 12; người chơi thường tốn thêm 1 đợt thử → 14–16 / 22. Bài sai "dồn tất vào T" (≥ 14 TNT lên T) để lại F không đủ bom → thua 78–82 %.

## 6. Chuỗi wow (lời giải mẫu, 2 đợt)
Đợt 1: 2+2 TNT cột x+ T (z −3 / 2.5) → T đổ +x nát S. Đợt 2: 6 TNT 3 cột z+ F (+ 2 vỏ S sót nếu còn) → F đổ ra bến. ≥ 90 %.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | 1 TNT mỗi cột x+ T và z+ F (7 TNT, một đợt) | T và F không đổ (< 30 %) |
| 3 | lời giải mẫu ≥ 10 lượt P+B (nhiều đợt) | 10/10 thắng, TB ≥ 90 % |
| 4 | "dồn hết vào T" (16 TNT T, 6 còn lại rải F 1/cột) | thua 75–84 % (thua sát, không < 50 %) |
| 5 | bot thường ≥ 10 | 80–90 % thắng lần đầu |
| 6 | TNT dùng khi thắng | 64–80 % (báo số) |
| 7 | khung Plan Phone 1080×1920 | T 60 m + S + F trong x 0.05–0.95, y 0.10–0.90 |
| 8 | bãi / occ45 / perf | như U21; ≤ 450 khối |
| 9 | phê | T đổ nguyên khối đè S 10/10, vỏ sò vỡ thành mảnh trắng, bụi xám |

## 8. Điểm mở
- Vỏ sò là decor gắn khối lõi: nếu decor không rơi theo khối (U-104 gộp mesh `kd`) thì vỏ phải là khối thật (đếm vào ≤ 450).
- F dài 16 m có thể tràn khung x bên trái ở góc mở màn: đo trước khi xuất; tràn → F 14 m, dời z 11.
- Bot thường > 90 %: F n 3 → 4. < 80 %: F gap 5 → 4.5 m (dễ nhắm hơn) trước khi đổi pierTnt.
