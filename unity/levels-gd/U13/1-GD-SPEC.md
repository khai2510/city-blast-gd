# Màn 13 · Deco Steps · phiếu (U-83 lô L11–15, làm lại L13 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Thường (N)** — màn cuối trước Khó L14, cho người chơi một pha domino đã mắt. Slot: 13.
Thay `L13.json` "Canal Warehouses" (bản web cũ, 451 khối, không thắng 1 đợt với plan web, cột mảnh khó chạm — U-55).
Luật: toà trên đất, chắc, nhiều bom; phê không phải fair; không nói trước bài học. Dải N: 80–90 % thắng lần đầu, TNT dùng 70–78 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Knock the tallest into the next one.** (domino: toà cao ngã đè toà thấp hơn, toà đó ngã tiếp — LESSONS-6-10 L2 mở rộng thành chuỗi) |
| Cảm giác | "Ba toà gạch kiểu Art Deco bậc thang, cao dần từ phải sang trái. Hạ toà cao nhất về phía toà kế, nó ngã đè làm toà kế ngã tiếp: cả dãy đổ như quân domino." |
| Khoảnh khắc "phê" | chuỗi 3 toà ngã nối nhau trong ~3 s, mỗi cú đè làm bậc thang toà sau gãy từng tầng lùi |
| Lần thử đầu thất bại vì | đặt bom toà thấp nhất trước (nó ngã ra xa, mất "quân domino") hoặc chia đều 3 toà (mỗi toà sứt, không toà nào ngã) |
| Bom | **24 TNT**. Lời giải mẫu ≈ 16–18 (≈ 70 %) |
| Mới | không thẻ intro |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | toà chọc trời Art Deco kiểu New York (LANDMARKS #2): thân bậc thang, các tầng lùi, chóp kim loại. Bản gạch đầu thế kỷ 20, không tên thật |
| Dáng từ xa | ba khối bậc thang cao 50 / 38 / 28 m đứng thành hàng, toà cao nhất có chóp hình vương miện tia nắng, dải dọc trang trí chạy suốt mặt tiền |
| 3 chi tiết | 1. tầng lùi bậc thang (mỗi bậc có gờ đá kem) · 2. dải cửa sổ dọc liền nhiều tầng giữa các trụ gạch nổi · 3. chóp vương miện tia nắng + kim ở toà cao nhất (decor) |
| Chiều cao | D1 **50 m** (3 bậc: 0–30 / 30–42 / 42–50 + kim), D2 38 m, D3 28 m (gạch ≥ 45 m cho toà chính: D1) |
| Vật liệu | thân gạch nâu-vàng (lõi `g7uBkCore` ẩn), gờ/bậc đá kem = khối bậc cứng (`Shelf` của LANDMARKS: kệ cứng ở tầng lùi, nhóm bond riêng mỗi bậc), sàn gỗ |

## 3. Phương án vẽ (Gemini, P2)
a. ba toà Deco bậc thang cao dần thành hàng (đề xuất, landmark #2) · b. một toà Deco 50 m + hai toà văn phòng gạch thấp kiểu Chicago (cửa sổ lồi) ·
c. khách sạn Deco bậc thang mặt cong + hai toà nhỏ có biển chữ trống (không chữ thật).

## 4. Bố cục
Ràng buộc: đổ theo trục trội, chỉ mặt x+ / z+ lộ → domino chạy **+x**, từ cao nhất bên trái sang thấp nhất bên phải.
Khoảng cách tâm–tâm ≤ 0.55 × chiều cao toà đứng trước (Unity đổ ngắn hơn web, L7) để mỗi cú ngã chắc chắn đập vào nửa trên toà kế.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| D1 | −10 | −3 | 10 × 11 m (chênh 1 m) | 50 m |
| D2 | 2 | −3 | 9 × 10 m | 38 m |
| D3 | 12 | −2.5 | 8 × 9 m | 28 m |
| S sạp báo / lối vào tàu điện (đồ nhỏ tính điểm) | 4 | 8 | 4 × 3 m | 5 m (không tính "toà khác ≥ 12 m": đồ phụ, đích phụ cho đống D1 nếu đổ +z) |
Pad (0, −1), r 18; góc xa nhất D1 (−15, −8.5) ≈ 17.2 m. Khe D1–D2 2.5 m, D2–D3 3.5 m (≥ 2.5 m). Thân ≈ 140 + 100 + 70 + 6 ≈ 316.
occ45: chân giữa mặt x+ và z+ của cả 3 toà lộ 100 % (toà sau nằm bên phải toà trước, không đứng trước).

## 5. Kết cấu
- Mỗi toà: lõi 3 × 3 cột mỗi đoạn, bậc tầng lùi là kệ cứng nhóm bond riêng (gãy theo bậc khi bị đè: phê).
- D1 cần 4–5 TNT chân giữa x+ (gạch Unity). D2 bị D1 đè (50 m, nặng) → đổ +x 70–80 % lượt; còn đứng thì 3 TNT chân x+ đợt 2. D3 bị D2 đè → đổ; còn đứng 2–3 TNT.
- Đặt bom D3 trước / cùng đợt: D3 đổ trước khi D2 tới → D2 không có gì cản, vẫn đổ +x (không thua, nhưng mất pha domino). Bom nổ theo thứ tự đặt cách 0.2 s (LESSONS L5): chỉ ghi, không phải bài học màn này.
- Không keep / `hit7` / `drop7`.

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 5 TNT chân giữa mặt x+ của D1 → D1 → D2 → D3 domino (~75–90 %). Đợt 2: dọn toà còn đứng / đống bậc cao (3–6 TNT) → ≥ 90 %. Tổng ≈ 8–11; bot thường ≈ 16–18 / 24.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải mẫu nhiều đợt ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %; domino D1→D2 ở ≥ 7/10 lượt đợt 1 |
| 3 | chia đều 3 toà (2 TNT mỗi toà) | < 60 % sau đợt 1 |
| 4 | bot thường (U-57) | 80–90 % thắng lần đầu, TNT dùng 70–78 % |
| 5 | khung (D1 50 m + kim: cao nhất trong lô) | trong khung; tràn trên → D1 50 → 46, D2 38 → 35 trước, không đổi bố cục |
| 6 | bãi / occ45 / perf | như U11 |
| 7 | phê | ≥ 2 toà ngã nối nhau trong ≤ 4 s ở 10/10 lượt lời giải |

## 8. Điểm mở
- Nếu Unity D2 không ngã khi bị đè (gạch chắc): giảm hp lõi D2/D3 (đích, không phải toà bài học) trước; không thu khe dưới 2.5 m (luật khe tối thiểu) khi Lead chưa đồng ý.
