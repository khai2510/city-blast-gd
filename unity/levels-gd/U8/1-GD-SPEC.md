# Màn 8 · Star Fort · phiếu (U-62 / U-76, làm lại L8 cho bản Unity)

Chặng: gỗ + gạch. Bậc: **Khó (H)** — màn Khó đầu tiên. Slot: 8. Thay `L08.json` "Coaling Tower" (bot 0/10, plan 8 > kho 7, toà 20 m, nhà phụ 3–4 m).
Luật: toà trên đất, chắc, nhiều bom (U-76) — **độ khó nằm ở kết cấu, không bóp bom** (U-71 insight 2). Dải H (RULES §2): bot thường thắng lần đầu
**30–50 %, nhắm đầu trên 45–50 %** (insight 1), thua sát 75–84 %; TNT dùng khi thắng 85–100 %. Không cần thắng đợt 1.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Brick is tough: stack TNT on one corner tower.** (LESSONS-6-10 L6 "dồn bom vào chỗ cứng") |
| Cảm giác | "Một pháo đài gạch: tường dày, bốn tháp canh góc, tháp giữ cao ở giữa. Rải bom đều thì chỉ sứt tường. Dồn bom vào một tháp góc, tháp gãy đổ vào sân, kéo tháp giữ sập theo." |
| Khoảnh khắc "phê" | tháp góc gãy đổ vào trong, đập chân tháp giữ 45 m; tháp giữ nghiêng rồi đổ dọc sân, đè sập tường đối diện |
| Lần thử đầu thất bại vì | rải 1–2 quả mỗi đoạn tường: tường gạch dày (hp cao) sứt mà đứng → 55–70 %; còn bom thì dồn đợt 2, thường thua sát 75–84 % |
| Bom | **22 TNT** (không tụt so với L7 24). Lời giải mẫu ≈ 19–20 (85–90 %) |
| Mới | không thẻ intro (Khó dùng thứ đã có: gạch cứng, sức phá cộng dồn) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | pháo đài / thành cổ có tường dày, tháp canh góc, tháp giữ ở giữa (LANDMARKS #9). Không tên thật |
| Dáng từ xa | hình vuông thấp tường răng cưa, 4 tháp tròn góc, một tháp vuông cao vượt lên giữa có mái chóp và cờ |
| 3 chi tiết | 1. tường răng cưa (lỗ châu mai) · 2. tháp góc tròn mái nón · 3. tháp giữ có cổng vòm + mái chóp |
| Chiều cao | tháp giữ T **45 m**; tháp góc C1–C4 22 m; tường 12 m (tường không tính chiều cao toà; toà khác ≥ 15 m là tháp góc) |
| Vật liệu | gạch toàn bộ phần chịu lực (`bk` hp nâng `u70`), sàn/mái gỗ, mái nón ngói |

## 3. Phương án vẽ (Gemini, P2)
a. pháo đài vuông 4 tháp góc + tháp giữ (đề xuất, landmark #9) · b. thành hình sao 5 cánh, tháp giữ giữa (đẹp, nhưng 5 cánh khó lộ hết chân ở 45°) ·
c. lâu đài trên đồi kiểu Trung Âu, 2 tháp + cổng (ít toà hơn, dễ khung).

## 4. Bố cục
Hình vuông xoay **20°** quanh tâm (không 0°, không 45°: tránh tháp góc sau nằm thẳng sau tháp góc trước trên tia nhìn — bài học "chân vuông" U-46).
| Toà | Vị trí | Mặt bằng | Cao |
|---|---|---|---|
| T tháp giữ | tâm (0, −2) | 8 × 10 m (chữ nhật, chênh 2 m) | 45 m |
| C1–C4 tháp góc | 4 góc hình vuông cạnh 26 m | tròn Ø 6 m | 22 m |
| W1–W4 tường | nối các tháp góc | dày 2 m | 12 m |
Pad tâm (0, −2), r 21. Góc xa nhất ≈ 18.4 + 3 = 21.4 m → nếu tràn bãi, cạnh 24 m. Thân ≈ T 120 + 4 × 30 + 4 × 25 ≈ 340.
Tường trước (phía camera) thấp hơn 2 m để chân T lộ ở góc mở màn; occ45 phải lộ chân T ≥ 3/4 và chân 2 tháp góc trước 100 %.

## 5. Kết cấu (cái khó)
- Gạch Unity: tầm giết 2.5 m, sức phá cộng dồn. Tháp góc Ø 6 m cần **4 TNT cùng một tháp** mới gãy; 2 quả chỉ sứt.
- Tháp góc gãy đổ vào trong (tường ngoài đỡ phía ngoài) → đập T. T một mình cần 6–8 TNT chân; bị tháp góc đè cần thêm 2–3 (thắng sát).
- Tường: hp cao, mỗi đoạn cần 3–4 TNT, mỗi đoạn ≈ 6 % điểm → rải bom vào tường là đường thua.
- Không `hit7`/`drop7`/keep. Độ khó chỉ từ gạch cứng + cần dồn.

## 6. Chuỗi wow (lời giải mẫu, 2 đợt)
Đợt 1: 4 TNT tháp góc C trước-trái + 4 TNT C trước-phải + 4 TNT chân T phía trước (12) → 2 tháp góc đổ vào sân, T nghiêng đổ về sau, đè tường sau (~70 %).
Đợt 2: 7–8 TNT vào 2 tháp góc sau còn đứng / tường → ≥ 85 %. Tổng 19–20 / 22.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 gãy |
| 2 | bot thường (U-57, ≥ 10) | **30–50 %** thắng lần đầu (nhắm 45–50), thua sát 75–84 % |
| 3 | TNT dùng khi thắng | 85–100 % |
| 4 | rải đều 22 TNT (2–3 quả mỗi toà/đoạn) | < 85 % |
| 5 | lời giải mẫu ≥ 10 lượt | ≥ 9/10 thắng, TB ≥ 88 % (đầu ra cho người chơi giỏi) |
| 6 | khung / occ45 / perf | như U6 |
| 7 | phê | ≥ 1 tháp góc đổ vào sân + T đổ ở 10/10 lượt lời giải |
