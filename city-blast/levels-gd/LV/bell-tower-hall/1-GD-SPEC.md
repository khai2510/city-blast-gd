# Màn 15 · Bell Tower Hall · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch. Bậc: **Nghỉ (R)** + thẻ mở khoá toà xanh (Lịch v2: slot 15). Slot: 15 (dữ liệu gốc và tên cũ "Fire Station").
Hình chốt: tờ chặng `CH12-20` màn 15 phương án **A** (Khai đồng ý 08/12, đã bỏ vương miện) + ART-BRIEF Level Art (`art/layout-15.png`) → `bell-tower-hall-fig.png`.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **L7 · Lái tránh toà xanh:** tháp chuông đổ ngang sang cánh nhà, không đổ về trước vào ngôi trường xanh giữa sân. |
| Cảm giác | Toà thị chính gạch đỏ chữ U, tháp chuông giữa dãy sau, ngôi trường xanh nhỏ giữa sân. |
| Ấn tượng | Tháp chuông 46 m đổ ngang đè dãy sảnh và cánh nhà, trường xanh đứng nguyên giữa đống gạch. |
| Lần thử đầu thất bại vì | Nổ hai chân trước của tháp: tháp đổ về trước đè trường xanh → thua (> 5 % hư hại). |
| Bom | 22 TNT (RULES §3 > 20). |
| Dải thắng lần đầu | 80–90 % (Nghỉ, D ≈ 10, ngay sau 14). |
| Mới trong màn này | toà xanh (thẻ mở khoá có sẵn ở slot 15), không gì khác. |

## 2. Kiến trúc (RULES §4)
| Mục | Nội dung |
|---|---|
| Phong cách + thời kỳ | Toà thị chính gạch đỏ Bắc Âu cuối thế kỷ 19 (cảm hứng chung, không chép, không vương miện). |
| Dáng nhìn từ xa | Chữ U đối xứng, tháp chuông vuông vút giữa dãy sau, hai cánh đầu hồi bậc thang ôm sân. |
| 3 chi tiết đặc trưng | 1. tháp chuông: mặt đồng hồ trơn 4 phía + mũ đồng xanh, 4 chóp góc · 2. đầu hồi bậc thang có gờ kem quay về camera · 3. dãy sảnh mái dốc, ống khói đôi, đồng hồ tròn ở đầu hồi. |
| Toà chính | A tháp chuông 13 tầng, 7 × 7 m (bậc R: miễn chiều cao). |
| Toà phụ | B/C dãy sảnh 5 tầng 19,4 m · D/E/F/G 4 khối cánh 5 tầng 19,4 m · H/I nhà gác cổng 4 tầng 15,8 m (ngoài hai cánh) — Nghỉ "phá đã tay": 9 toà. |
| Toà xanh | trường học `keep6` 1 tầng, z +10, thấp để không che chân tháp. |
| Khác màn kề | 14: vòng cung Georgian gạch vàng, L1. 15: chữ U Gothic gạch đỏ + toà xanh, L7. 16: nhà ga chữ L. |

## 3. Bố cục (đối xứng, không yaw riêng) — vòng 4 chốt
| Toà | Bộ dựng | x | z |
|---|---|---|---|
| A tháp chuông | `wsbGothTower` hx 3,5, ns 13, clock | 0 | −14 |
| B / C dãy sảnh | `wsbWharf` office 8,4 × 6 m, ns 5 | ∓9,4 | −14 |
| D / E cánh sau | `wsbWharf` 6 × 7,5 m, ns 5, sẫm | ∓16,5 | −12 |
| F / G cánh trước | `wsbWharf` 6 × 7,5 m, ns 5 | ∓16,5 | −2 |
| H / I gác cổng | `wsbWharf` office 5 × 5 m, ns 4 | ∓22 | 9 |
| toà xanh | `keep6` trường học, 1 tầng | 0 | 6 |
Bãi r 29 (tâm z −3). 508 khối (cảnh báo > 450, RULES §4 chỉ cảnh báo). Đế: A stiff-tip reach 1.6 pierTnt 3; còn lại stiff pierTnt 3.

## 4. Vòng chỉnh (LVPROC3: tối đa 4)
| Vòng | Đổi gì | Cổng 3 (game / khối) | Bot thường | TNT dùng | Trường xanh |
|---|---|---|---|---|---|
| dựng 1 | 9 toà, trường z +10 | 63 / 74 | 10/10 | 69 % | không bao giờ bị chạm |
| 2 | khe 2,5 m giữa khối cánh | 53 / 53 | 9/10 | 62 % | không bị chạm |
| 3 | trường z +4 (gần tháp) | — | 6/10 | 64 % | 4 lượt thua vì đè trường: quá khó |
| 4 | trường z +6; cánh lùi z −12 / −2 (bố cục khác 14) | 55 / 62 | **8/10** | **74 %** | 2/10 thua vì đè trường; bot giỏi đổ tháp về trước 10/10 → thua |
Chốt vòng 4. Bài học đọc được: đổ tháp về trước = đè trường = thua; đổ ngang (4 quả mặt x−) = 60 %, không chạm trường.

## 5. Bảng cổng (RULES §9) — vòng 4 · PARK (cổng 3)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình | có | spec + `bell-tower-hall-fig.png` | ĐẠT |
| A | kiến trúc | exit 0 | bậc R miễn chiều cao; trong bãi; yaw 0; bố cục khác 14 (33 %); **trùng kiểu 16 cũ Doorstop Corner (67 %)** — 16 sẽ dựng lại | (chờ 16) |
| 1 | đứng yên | 0 % | 0 % | ĐẠT |
| 3 | 3 quả tốt nhất | < 50 % | 55 % game / 62 % khối (3 quả chân trước-trái tháp: tháp đổ ngang đè sảnh + cánh, không chạm trường) | **TRƯỢT** |
| 4 | nửa số bom | < 85 % | 62 % game / 71 % khối, 0/30 | ĐẠT |
| 5 | sai bài học | thua | đổ tháp về trước (4 quả mặt z+): 39 %, trường hư 22 % → THUA | ĐẠT |
| 6 | bot thường | 80–90 % | 8/10 (2 thua vì đè trường) | ĐẠT |
| 7 | TNT dùng khi thắng | 70–80 % | TB 74 % (68–82) | ĐẠT |
| 8 | tester AI ≥ 3 | 75–100 %, phê ≥ 4 | 2/3 thắng (86, 89 %), 1 thua 53 % (dồn bom tháp), phê 3,3 | TRƯỢT (phê; 2/3 dưới dải) |

## 6. Perf (Lead 09/12: bodies 508 → ghi peak ms/step)
Đo trong container (Chrome headless, swiftshader, 4 nhân; không phải iPhone 11): 12 TNT rải chân, 12 s mô phỏng, `__blast.test.perf()`.
| Màn | Khối | Peak ms/step | p95 | TB |
|---|---|---|---|---|
| 12 Lakeside Tower | 363 | 24,9 | 8,4 | 4,5 |
| 13 Canal Warehouses | 444 | 30,4 | 10,9 | 6,7 |
| **15 Bell Tower Hall** | **508** | **33,6** | **15,1** | **12,3** |
| 32 The Bullet | 158 | 18,8 | 4,8 | 2,4 |
TB của 15 gấp ~1,8 × màn 13 và ~2,7 × màn 12 trên cùng máy. Ngưỡng RULES §4 (≤ 8 ms/step trên iPhone 11) cần đo trên máy thật; nếu vượt, bỏ cặp gác cổng H/I (−82 khối → 426) là bước đầu.

## 7. Xem lại (Lead 10/12) — chỉ với ?wip=1, bản mặc định vẫn là bản đã gộp
Đổi: toà xanh kiểu bệnh viện (mái bằng, chòi cầu thang nhỏ, không chóp đồng hồ) cùng chỗ z +6; bỏ hai nhà gác cổng H/I.
| Đo | Bản gộp (vòng 4) | Xem lại |
|---|---|---|
| khối | 508 | **426** |
| ms/step (container, TB / p95 / peak) | 12,3 / 15,1 / 33,6 | **6,5 / 10,0 / 27,2** |
| chân tháp ở góc mở | chân giữa bị chóp trường che | **lộ đủ** |
| bot thường | 8/10 | 7/10 ✗ |
| TNT dùng | 74 % | 61 % ✗ |
| cổng 3 (khối / game) | 62 / 55 | 63 / 57 |
| cổng 4 (khối / game) | 71 / 62 | 90 / 72 ✗ |
Kết luận: perf và chân tháp tốt hơn, chơi kém hơn (mất 2 toà = mất TNT cần và khối ngoài vệt đổ). Chờ Lead chọn; mặc định giữ bản gộp.

## 8. Biến thể (d) (Lead 10/12): chỉ đổi toà xanh sang kiểu bệnh viện, giữ H/I
508 khối; bot thường **5/10** (thua dừng ở 52–65 %), bot giỏi 0/10 (58 %). Trượt điều kiện của Lead (≥ 8/10) → không đưa lên. Bản gộp giữ nguyên; bản xem lại (bỏ H/I, 426 khối) để sau `?wip=1` làm phương án perf.
