# Màn 14 · Crescent Row · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch. Bậc: **Thường (N)**. Slot: 14 (dữ liệu gốc và tên cũ "Old Tock Row").
Phiếu: lane B viết → Lead duyệt (LVPROC3). Hình chốt: tờ chặng `CH12-20/CH12-20-sheet.jpg` màn 14 phương án **B** (Khai đồng ý 08/12) + ART-BRIEF Level Art (`art/layout-14.png`) → `crescent-row-fig.png`.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **L1 · Ngắm hướng đổ** (+ dây chuyền): phá hai chân một bên tháp, tháp đổ ngang vào dãy nhà liền vách, dãy đổ theo. |
| Cảm giác | Vòng cung nhà phố Georgian gạch vàng quanh bãi cỏ bầu dục, giữa là toà tháp đồng hồ có portico 4 cột. |
| Ấn tượng | Tháp 45 m đổ ngang, các nhà liền vách ngã nối nhau dọc vòng cung. |
| Lần thử đầu thất bại vì | Nổ chân trước tháp: tháp đổ xuống bãi cỏ (không trúng nhà nào), còn phải phá từng nhà. |
| Bom | 22 TNT (RULES §3 > 20). Mục tiêu TNT dùng khi thắng 70–80 %. |
| Dải thắng lần đầu | 80–90 % (Thường, D ≈ 15: sau 13, trước 15 Nghỉ). |
| Mới trong màn này | không (gạch; bãi cỏ, lối sỏi = mặt đất trang trí). |

## 2. Kiến trúc (RULES §4)
| Mục | Nội dung |
|---|---|
| Phong cách + thời kỳ | Dãy nhà vòng cung Georgian cuối thế kỷ 18 – đầu 19 (cảm hứng chung, không chép, không tên thật). |
| Dáng nhìn từ xa | Vòng cung giật cấp đối xứng, cao nhất ở giữa (tháp đồng hồ mái vòm). |
| 3 chi tiết đặc trưng | 1. portico 4 cột trắng + trán tường tam giác · 2. tầng đồng hồ 4 mặt trơn + vòm đá phiến + đèn lồng trắng · 3. mái mansard đá phiến có cửa mái, ống khói đỏ, ban công sắt tầng 2. |
| Toà chính | A tháp 12 tầng, 9 × 9 m, ≥ 45 m. |
| Toà phụ | B/C 6 tầng ≈ 23 m · D/E 6 tầng ≈ 23 m · F/G nhà đầu vòng cung 5 tầng ≈ 19 m (cửa vòm lớn mặt bên). |
| Vật liệu | gạch (trụ `bk`, tường `bkw`, sàn `mdB`), mái nhẹ `g7roofL`; đá kem, đá phiến, sắt đen = trang trí. |
| Khác màn kề | 13: Gothic gạch đỏ, trục + kênh, L2. 14: Georgian gạch vàng, vòng cung, L1 + dây chuyền. 15: chữ U + toà xanh. |

## 3. Bố cục (đối xứng, không yaw riêng)
| Toà | Bộ dựng | x | z |
|---|---|---|---|
| A tháp | `wsbCrescentTower` hx 4,5, ns 12 | 0 | −14 |
| B / C | `wsbTerrace` 6 × 7 m | ∓7,5 | −11,5 |
| D / E | `wsbTerrace` 7,5 × 7 m (sẫm) | ∓14,25 | −6,5 |
| F / G | `wsbTerrace` 3,2 × 7 m, đầu vòng cung | ∓19,6 | 0,5 |
Nhà liền vách theo x (khe 0–0,5 m): không che chân nhau, khối xa trục gần camera hơn.

## 4. Vòng chỉnh (LVPROC3: tối đa 4)
| Vòng | Đổi gì | Cổng 3 (khối / game) | Cổng 4 | Bot thường | TNT dùng |
|---|---|---|---|---|---|
| dựng 0 | nhà liền vách theo brief | 92 / 73 ✗ | 100 / 95 ✗ | 10/10 | 41 % ✗ |
| 1 | khe 1 m giữa các nhà, pierTnt 3 | 13 / 8 ✓ | 80 / 64 ✓ | 10/10 | 56 % ✗ |
| 2 | khe 2 m (nhà ∓9,5 / ∓18,25 / ∓25,6), bãi r 30 | 3 / 2 ✓ | 35 / 21 ✓ | 10/10 | 56 % ✗ |
| 3 | + chân nhà 3 trụ mặt dài | — | — | 10/10 | 50 % ✗ |
| 4 | nhà sụp tại chỗ (`crush`) thay vì đổ nghiêng | — | — | 10/10 | 57 % ✗ |
Chốt: **vòng 2** (cổng 3/4 đạt, TNT dùng không đổi qua các vòng). Nguyên nhân: mỗi nhà đổ khi 2 chân một mặt ăn ~1 TNT (ghi chú engine RULES §3); 7 toà × 2 chân ≈ 14 chân, và tháp đổ quét thêm 1–2 nhà → lời giải ~10–12 TNT trên 22. Muốn TNT dùng 70–80 % cần ~20 chân thật: toà rộng hơn có 3 chân mỗi mặt cách ≥ 4 m, hoặc thêm toà (đổi nội dung = về B1, cần Lead).

## 5. Bảng cổng (RULES §9) — vòng 2 chốt, `lv.js check` build ws-lv-b · PARK (gate 7)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có | spec + `crescent-row-fig.png` (CH12-20 B + layout Level Art) | ĐẠT |
| A | kiến trúc | exit 0 | A 45,8 m ≥ 45; B–E 22,8, F/G 19,2 ≥ 15; 421 khối; bãi r 30; yaw 0; bố cục khác 13 (0 %), 15 (50 %); bài học khác 13 | ĐẠT |
| 1 | đứng yên | 0 % | 0 % | ĐẠT |
| 3 | 3 quả tốt nhất | < 50 % | 3 % khối (2 % game) | ĐẠT |
| 4 | nửa số bom | < 85 % | 35 % khối (21 % game), 0/30 | ĐẠT |
| 5 | sai bài học | < 80 % | nổ chân trước tháp: tháp đổ xuống bãi cỏ, 1 toà (≈ 15–20 %) | ĐẠT |
| 6 | bot thường | 80–90 % (+10) | 10/10 | ĐẠT |
| 7 | TNT dùng khi thắng | 70–80 % | TB 57 % (41–77) | **TRƯỢT** |
| 8 | tester AI | | không chạy (màn đã quá dễ theo bot; chờ làm lại) | — |
| 11 | phê | sập lớn, dây chuyền | sập lớn 65–96 %; A → B 100 % | ĐẠT |

## 6. Làm lại B1 (Lead duyệt 09/12): mặt tiền 3 chân ≥ 4 m
Vòng R1: tháp 3 chân/mặt; B–E nhà 9 × 9 m, 3 chân mỗi mặt (∓11 / ∓22); F/G đầu vòng ∓30. Kết quả (`lv.js check`): TNT dùng 57 → **67 %** (vẫn < 70), bot 10/10, cổng 3 2 % ✓, nhưng **cổng 4 94 % ✗** (tháp đổ quét 2 nhà + 8 quả = gần hết), F/G ra ngoài bãi r 33, 461 khối.
Mỗi đòn bẩy kéo ngược cái khác trong khuôn vòng cung (nhà to hơn → ít toà hơn trong bãi → tháp quét phần lớn hơn). Giữ **bản vòng 2 đã gộp (next ed59bea)**; ghi lại cho Lead: muốn đạt cổng 7 cần màn to hơn (≥ 9 toà hoặc bãi lớn hơn), quyết ở cấp chặng.

## 7. Phương án L14 để sau (Lead 10/12)
Bãi lớn hơn / thêm toà có sẵn (bố cục, không phải yếu tố mới) để đạt TNT dùng 70–80 %: Lead có thể duyệt; làm sau L16 và lần xem lại L15.

## 8. Phương án bãi rộng (Lead duyệt 10/12, ≤ 2 vòng, sau ?wip=1)
| Vòng | Đổi gì | Khối | Bot thường | TNT dùng | Cổng 3 | Cổng 4 | ms/step TB (container) |
|---|---|---|---|---|---|---|---|
| bản gộp | vòng 2 | 421 | 10/10 | 57 % ✗ | 3 % | 35 % | — |
| W1 | + cặp nhà phố H/I hai bên bãi cỏ (∓20, z +12), bãi r 32 | 513 ⚠ | 10/10 | **78 %** ✓ | 3 % | 22 % | 8,3 |
| W2 | W1, mỗi nhà bớt 1 tầng (B–E 5 tầng 19,0 m; F–I 4 tầng 15,6 m) | **441** ✓ | 10/10 | **74 %** ✓ | 3 % | 20 % | **7,1** |
W2: mọi cổng tự động đạt (kiến trúc, 1, 3, 4, 6, 7, 11); chờ tester AI.
Tester AI W2: **1/3** thắng lần đầu (47 %, 95 %, 81 %), phê 3,0 — người chơi thường đặt bom cao hơn bot nên thua; kiểu "1 quả chân mọi toà" thắng dễ. Hết 2 vòng: W2 để sau `?wip=1`, chờ Lead chọn (bản gộp: TNT dùng 57 %, người chưa đo; W2: mọi cổng tự động đạt, người 1/3). Ảnh: `docs/levels/14-crescent-row-wide-before-after.png`.
