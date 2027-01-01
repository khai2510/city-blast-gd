# Màn 92 · Split Tower · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L1 ngắm hướng đổ**. Web: **đạt** (01/01/2027). Chưa chạy Unity.

## 1. Người chơi thấy gì
- **Cảm giác:** một toà tháp 62 m bị xẻ đôi, khe giữa 5 m sáng đèn, phần đế thấp nối dài phía sau.
- **Ấn tượng:** nửa trái ngả qua khe, tì vào nửa phải, rồi cả hai cùng đổ xuống phần đế.
- **Thử đầu tiên:** bắn mặt ngoài của một nửa. Nửa đó ngã ra bãi trống, được khoảng 25 %, tốn 9 TNT.
- **Vì sao thua:** bắn ra ngoài thì mỗi nửa tốn một đợt, phần đế còn lại thiếu bom (80–82 %).
- **Câu thua (`ftip`):** "Drop one half onto the other." · `dud`: "Two piers on one side!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| A nửa trái | −11.7 | 0 | 8.4 × 9.6 m | 62 m |
| B nửa phải | +1.7 | 0 | 8.4 × 9.6 m | 62 m |
| C cánh đế | +12.9 | 0 | 6.0 × 9.6 m | 16.6 m |

Cả ba trên một trục x. Khe A–B 5 m, khe B–C 4 m. Bãi (0, 0) r 18, góc xa nhất 16.6 m.
Khác màn kề và L40–L50: L91 là hai dãy phố song song, L93 là toà án với bốn toà góc. Chưa màn nào có hai tháp cao bằng nhau đổ dồn.

## 3. Kết cấu và vật liệu
- Kit `K92-split.js`: `g7uSplit92` (một nửa tháp) và `g7uWing92` (cánh đế). Tầng trệt bê tông 8 trụ, thân 6 trụ mỗi tầng, hai tầng đỉnh thép và kính, mái nghiêng lên phía khe.
- Luật đế A, B: `stiff-tip`, `reach 2.6`, `shove 1`, `pierTnt 2.4` (ba quả dồn một trụ, hoặc hai quả trúng và một quả gần). C: `weak-tip`, `pierTnt 1`. `u70.bond 1.5`.
- Màu: tường E9E2D3, gân F6F1E6, khung đồng 8C6A45, kính 2F4A58 và 6F97A6, đèn FFD88A, đá đế B9AF9F.

## 4. Lời giải
6 TNT, một đợt: 3 TNT ở `A:x+` trụ 1, 3 TNT ở `A:x+` trụ 2 (hai trụ trong khe, nhìn từ góc mở màn). A ngả vào B, B ngã xuống C.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 312 / 757 (1248 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.049 m (ngưỡng 0.05) |
| TNT | 22 |
| Lời giải đợt 1 | 92.8 % |
| Sai cách (22 TNT lên tường) | 29.8 % |
| Chơi mù `moi` (`blind 6`, NOISE=1) | 5/6, TB 81.3 %, dùng 12.8 TNT |
| Chơi mù `thuong` | 5/6, TB 91.6 %, dùng 18.2 TNT |
| Chơi mù `gioi` | 6/6, TB 95.3 %, dùng 20.0 TNT |

Cả ba vai 16/18 (89 %). Tự phá: dồn hết bom một trụ không đổ (cần hai trụ cùng mặt).

## 6. Rủi ro khi sang Unity
- Lệch khi đứng yên 0.049 m, sát ngưỡng: tháp mảnh 62 m. Unity rung hơn thì hạ `hs` từ 6.8 xuống 6.4.
- A phải tì được vào B. Nếu Unity làm A vỡ trước khi chạm, tăng `u70.bond` lên 2 (web 85.5 %) hoặc thu khe còn 4 m.
- Kính mặt khe vỡ sớm vì bom trong khe: đó là trang trí, không giữ kết cấu.

## 7. Gợi ý vẽ cho Gemini
1. Hai nửa phải đọc thành một toà bị xẻ: cùng nhịp cửa sổ, cùng mái, mép khe sáng đèn từ dưới lên đỉnh.
2. Mặt ngoài đá trắng ngà có gân dọc; hai tầng đỉnh kính khung đồng bắt nắng.
3. Lối đi trong khe lát đá sẫm, có vệt đèn chạy dọc để mắt người chơi nhìn vào khe.
