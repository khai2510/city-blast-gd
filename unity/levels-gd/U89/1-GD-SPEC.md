# Màn 89 · Riverside Flats · phiếu (U-301, lô L81–L90)

Bậc **Rất dễ (R)**, vị trí 89, ngay trước màn Siêu khó L90 (trước là 88; đổi chỗ với Safe Harbour ngày 01/01 theo nhịp khó mới). Bài: không. Slot 89. Kiểu nhà `g7uFlats88`, `g7uRiver88` (file `lv/K88-river.js`, giữ tên kiểu cũ). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **đạt trên web** (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một con sông chảy thẳng về phía người chơi, cầu gỗ nhỏ bắc ngang, mỗi bờ năm chung cư mảnh cao dần về phía xa, ban công kính và vườn trên mái |
| Thử đầu tiên | Một quả ở sảnh kính mỗi khối. Đúng ngay: cả khối ngã |
| Khoảnh khắc đã mắt | Hai cặp cao nhất ở cuối sông ngã chéo qua nước, hai bờ cùng sụp về phía nhau |
| Vì sao có thể chưa xong lượt đầu | Dồn nhiều quả vào một bờ nên bờ kia còn khối chưa ai đụng |
| `ftip` (thua) | **Give every block one bomb.** (5 từ) |
| `dud` | "Every lobby is thin glass!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Sông rộng 5 m chạy dọc đường chéo về phía camera. Hai bờ soi gương, tim hai dãy cách nhau 15.4 m. Mỗi bờ: hai cặp nhà chung tường rồi một nhà đứng riêng ở gần camera.
| Khối | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A1 · B1 (mỗi khối 2 nhà) | (−2.3, −13.2) · (−13.2, −2.3) | 9.2 × 4.6 m | 25 và 23.5 m |
| A2 · B2 (mỗi khối 2 nhà) | (4.9, −6.0) · (−6.0, 4.9) | 9.2 × 4.6 m | 23.5 và 22 m |
| A3 · B3 (một nhà) | (12.2, 1.3) · (1.3, 12.2) | 4.6 × 4.6 m | 20.5 m |

Góc xa nhất 17.0 m (bãi bán kính 19 m). Nước, lối dạo, cầu, đèn, bụi cây là trang trí.
Khác màn bên: L88 là trụ sở cảng có nhà xanh; L90 là nhà ga giữa hai tháp. Khác L85 (sáu cụm xoay vuông góc) và L81 (vòng quanh quảng trường).

## 3. Vật liệu và bảng màu
Tường trát năm màu `#E9B99A`, `#F2E6C9`, `#B9CDB0`, `#E8C66E`, `#D98E73`; bê tông `#CFC9BC`, `#A39D90`; lan can kính `#BFDCD3`; kính `#4B6660`; gỗ cầu và mái hiên `#A9794C`; nước xám lục `#7FAFA0` (cố ý không xanh dương, để không lẫn với nhà cần bảo vệ); cây `#6FA35A`.
Chịu lực: trụ bê tông 1.0 m ở tầng trệt, hai mặt phía camera là kính thật. `weak-tip`, `pierTnt 1`, `shove 2`. Tầng trên ba khối một nhà (`g7uPtCore`).

## 4. Lời giải mẫu
6 quả, một đợt: một quả ở trụ giữa mặt +z của A1, A2, A3 và mặt +x của B1, B2, B3.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 121 | 232 | 32 | 0 | 0 gãy, trôi 0.002 m | 98.1 % (6 quả, một đợt) | 6/6 | 6/6 | 6/6 |

Cộng 18/18 = 100 % (`blind 6`, mức Rất dễ: cần ≥ 9/10). TNT dùng trung bình: moi 11.7, thuong 25.3, gioi 30.8 (vai giỏi dồn bốn quả một chỗ nên gần hết bom).

## 6. Tự phá (đo trên vật lý web)
- 15 quả dồn một chỗ: 21 %. Một quả tốt nhất: 30.1 %. Không có lối thắng rẻ một điểm.
- Bắn mỗi khối một, hai quả thì thắng với 10–15 quả: đúng ý màn rất dễ.
- Mọi khối chạm được ở góc mở hoặc sau một lần xoay.

## 7. Rủi ro khi sang Unity
- Nhà cao gấp 5 lần bề rộng, tầng trên nhẹ: nổ chồng ×4 có thể đẩy chân nhà trượt thay vì ngã. Vẫn thắng, chỉ kiểm nhìn.
- Cặp nhà chung tường nối ở tầng trệt và chạm nhau ở tầng trên: nếu Unity tách đôi thì mỗi nhà vẫn ngã với một quả.
- Lớp nước là hộp mỏng cao 0.06 m trên mặt bãi: kiểm không nhấp nháy chồng mặt với nền.

## 8. Gợi ý art
1. Khu ven sông buổi sáng: tường trát pastel ấm, ban công kính mờ xanh ngọc, mái có vườn.
2. Sông màu xám lục trong, gợn sáng ngắn; hai lối dạo lát đá, cầu gỗ cong thấp là điểm nhấn giữa màn.
3. Đèn đường tròn và bụi cây thấp dọc bờ; không dùng xanh dương đậm ở bất cứ nhà nào.
