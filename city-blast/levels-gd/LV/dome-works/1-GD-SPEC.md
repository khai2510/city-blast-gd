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
