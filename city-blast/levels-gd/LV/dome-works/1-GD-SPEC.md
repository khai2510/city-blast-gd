# Màn 28 · Dome Works · phiếu (RULES.md v1, lane C, D-blast-LVPROC3)

Chặng: bê tông (21–30). Bậc: **Hard**. Slot: 28. Toà chính giữ nguyên (CH21-30-ARCH-DRAFT: "28 Dome Works (Hard) giữ nguyên toà").
Phiếu: lane C viết → Lead duyệt (LVPROC3) → dựng. Gửi Lead 09/12.

## 0. Vì sao làm lại (đo 09/12, bản ws-lv-c = next 767808a)
| Số | Trước |
|---|---|
| Bot thường lần đầu (10) | 0/10, thua ở 12–84 % |
| Bot expert (10) | 0/10, 27 % (gợi ý bot nhắm mặt trong = bẫy) |
| TNT | 8 (RULES §3 cần > 20) |
| Camera | yaw 0.35 riêng (CAM-ONE: không yaw riêng) |
| Vì sao thua lần đầu | toà xanh (trường) đứng ngay trước chân giữa của hall: chạm vào chân hall thì bom rơi lên trường → "HIT A BLUE BUILDING". Lời giải mặt sau (`A:z-`) không phải nguyên nhân: nổ mặt trước cũng thắng (85,9 %, trường 0/26). |

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Thùng cạnh toà xanh là bẫy: dùng thùng ở mặt ngoài, đừng nổ thùng cạnh trường (L7 lái tránh toà xanh) |
| Cảm giác | quảng trường hành chính đối xứng: hall mái vòm giữa, hai tháp văn phòng hai bên, trường nhỏ đứng trên trục phía trước |
| Ấn tượng | hall 25 m sụp, hai tháp 25 m đổ ra hai bên trong cùng một lượt nổ |
| Lần thử đầu thất bại vì | ném bom vào cả thùng cạnh trường, hoặc trải bom mỏng nên tháp cứng không đổ (thiếu bom) |
| Bom | 22 TNT (> 20, RULES §3). Lời giải lưu: 16 (hall 6, B/C 1 + thùng, mỗi tháp 4) |
| Dải thắng lần đầu | Hard 30–50 %, TNT dùng ~90 %, thua sát 70–84 % |
| Mới trong màn | không (thùng đỏ mở ở 25, toà xanh ở 15) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Toà chính | Hall mái vòm (F14) giữ nguyên toà, chỉ đổi xung quanh |
| Toà phụ | B, C: khối văn phòng 4 tầng (giữ). **D, E mới**: tháp văn phòng bê tông 6 tầng 24,8 m, cùng bộ dựng `mass` + trang trí `p2 office` như B/C, đế `stiff` (2 chân kề) `pierTnt 3` |
| Bố cục | đối xứng trục giữa: D · C · A · B · E; trường trên trục ở trước (z 18) để không che chân hall (§6) |
| Chiều cao | Hard: miễn (§11 mặc định) |
| Khác màn kề | 27 Tock Yard (nhà ở phiến, dây chuyền), 29 Car Park (lưới nghỉ): bố cục trục đối xứng + quảng trường khác cả hai |

## 4. Bố cục và tọa độ
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A hall | mass (F14) | 0 | −12,5 | 24,8 m | bê tông |
| B, C văn phòng | mass | ±12 | 1 | 16,8 m | bê tông |
| D, E tháp | mass (mới) | ±21 | −13 | 24,8 m | bê tông |
| trường (xanh) | keep6 | 0 | 18 | 2 tầng | — |
| thùng mặt ngoài B/C | tanks | ±14,8 | −0,8…2,8 | | |
| thùng bẫy cạnh trường | tanks | ±5,6 | 16,4 / 19,6 | | |

## 5. Bảng cổng (RULES §9) — r4, PARKED 09/12 (lv.js check trên ws-lv-c, bot 10 casual + 3 expert, gate.js 30/30)
Bố cục r4: hall A giữ nguyên; B/C văn phòng (thùng ngoài 2 bên B, 1 bên C; B đế stiff); tháp D/E x ±19; văn phòng F/G x ±26, z 4; trường z 18, thùng bẫy ±5,6 cạnh trường; yaw 0; TNT 21. Lời giải lưu 17 TNT → 85,2 %.
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có, duyệt | phiếu Lead duyệt 09/12; không có khung Figma (toà chính giữ nguyên, không có phương án Level Art) | trượt (thiếu figma) |
| A | lv.js check | exit 0 | exit 1 (5 mục, xem dưới) | trượt |
| 1 | đứng yên | 0 % | 0 % | đạt |
| 2 | 1 TNT | không đổ toà cần nhiều quả | chưa đo riêng | — |
| 3 | 3 quả tốt nhất | < 50 % | 19 % | đạt |
| 4 | nửa số bom (10) | < 85 % | 27 % | đạt |
| 5 | sai bài học (nổ thùng cạnh trường) | < 80 % | 1 thùng/1 quả cạnh trường = thua "HIT A BLUE BUILDING" | đạt |
| 6 | bot thường lần đầu (10) | 30–50 % | 9/10 = 90 % | **trượt** |
| 7 | TNT dùng khi thắng | ~90 % | TB 99 % (95–100) | đạt |
| 8 | tester AI | ≥ 3 người | chưa chạy | — |
| 9 | perf / physprof | ≤ 450 khối | 355 khối; chỉ đổi dữ liệu "Dome Works" (khoá theo tên), màn khác không đổi | đạt |
| 10 | điểm kiến trúc | ≥ 4 | chưa chấm (người chấm độc lập) | — |
| 11 | phê | sập lớn ≥ 50 %, có dây chuyền | sập lớn 48–54 %; dây chuyền 3 % | trượt |
| §2 | thua sát | không thua < 50 % | thua duy nhất 50 % | đạt (sát mép) |

Vòng chỉnh (4/4, dừng theo LVPROC3):
| Vòng | Đổi | Bot thường | TNT dùng | Thua ở |
|---|---|---|---|---|
| 0 | gốc (TNT 8, yaw 0.35) | 0/10 | — | 12–84 % (trường che chân hall) |
| 1 | + tháp D/E, yaw 0, TNT 22 | 0/10 | — | 41–46 % (đụng trường) |
| 2 | trường lên z 18, thùng bẫy cạnh trường, tháp ±21 | 5/10 | 59 % | 48 % (bot kẹt 1 chân tháp) |
| 3 | quảng trường 7 toà (thêm F/G), TNT 21 | 10/10 | 86–90 % | — |
| 4 | thùng ngoài 2/1, B stiff | 9/10 | 99 % | 50 % |

Vì sao dừng: điểm % có "cục" lớn: hall ≈ 48 % điểm, mỗi tháp 6–7 %. Thua = hall còn đứng ≈ 50 %, nên thua sát 70–84 % không đạt được nếu không đổi toà chính. Bot thường gần như tất định trên màn 21 TNT (10 lượt cho 1–2 kết quả), một thay đổi nhỏ (1 thùng) lật 1/10 ↔ 10/10. Cần: tester AI người thật để đo lần đầu; hoặc Lead/Khai cho phép hall đổ 2 nhịp (đổi kết cấu toà chính).
