# Màn 17 · Guild Square · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch. Bậc: **Thường (N)**, đỉnh đoạn 13–17 ngay trước màn Khó 18 (D ≈ 20). Slot: 17 (dữ liệu gốc và tên cũ "Bathhouse").
Hình chốt: tờ chặng `CH12-20` màn 17 phương án **B** (Khai đồng ý 08/12) + ART-BRIEF Level Art (`art/layout-17.png`) → `guild-square-fig.png`.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **L7 · Lái tránh toà xanh** (biến tấu của 15): nhà phường hội dãy phải phải đổ ra ngoài / về sau, không đổ vào bệnh viện xanh ở góc trước phải. |
| Cảm giác | Quảng trường lát đá, nhà phường hội hẹp nhiều màu trầm hai bên, tháp toà thị chính màu đá kem ở đầu quảng trường. |
| Ấn tượng | Tháp kem đổ dọc quảng trường, các nhà màu đổ ra ngoài như quân bài, bệnh viện xanh đứng nguyên ở góc. |
| Lần thử đầu thất bại vì | Nổ mặt trước nhà dãy phải: nhà đổ về trước đè bệnh viện xanh → thua. |
| Bom | 22 TNT (RULES §3 > 20). |
| Dải thắng lần đầu | 80–90 % (D ≈ 20, đỉnh đoạn). |
| Mới | không. |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Phong cách | Quảng trường phường hội Flemish/Bắc Âu (cảm hứng chung, không chép, không tượng, không vàng kim). |
| 3 chi tiết | 1. mỗi nhà một màu trầm (đỏ gạch, vàng đất, xanh rêu, nâu đỏ, đất nung) · 2. đầu hồi bậc thang có gờ kem quay về camera · 3. tháp kem: mặt đồng hồ trơn 4 phía, chóp đá phiến + 4 chóp góc. |
| Toà | A tháp 13 tầng ≥ 45 m · B/C nhà sau 5 tầng 19,4 m · D/E dãy trong 5 tầng · F/G dãy ngoài 4 tầng 15,8 m · bệnh viện xanh 1 tầng góc trước phải. |
| Khác màn kề | 16: nhà ga polychrome chữ L + vòm kính, L1. 17: quảng trường kín nhiều màu, L7. 18: Watch Keep đá (Khó). |

## 3. Bố cục (đối xứng trừ toà xanh, không yaw riêng)
| Toà | Bộ dựng | x | z | Màu |
|---|---|---|---|---|
| A tháp | `wsbGothTower` tint kem, hx 4, ns 13 | 0 | −14 | đá kem |
| B / C | `wsbWharf` 7 × 6 m, ns 5 | ∓8,2 | −13 | đỏ gạch / vàng đất |
| D / E | `wsbWharf` 6 × 7 m, ns 5 | ∓15 | −4 | xanh rêu / nâu đỏ |
| F / G | `wsbWharf` 6 × 7 m, ns 4 | ∓19 | 6 | đất nung / đỏ gạch |
| bệnh viện xanh | `keep6` 1 tầng | 9 | 13 | xanh (bảo vệ) |
Bãi r 26 (tâm z −2). 408 khối.

## 4. Vòng chỉnh
| Vòng | Đổi gì | Cổng 3 (khối / game) | Cổng 4 | Bot thường | TNT dùng |
|---|---|---|---|---|---|
| 1 | theo brief, tháp 13 tầng | 68 / 61 ✗ | 73 ✓ | **9/10** | 64 % ✗ |
| 2 | khe 2 m tháp–B/C + thêm nhà H trước trái | 61 / 58 ✗ | 77 ✓ | 7/10 ✗ | 84 % ✗ |
| 3 | chỉ khe 2 m | 68 / 62 ✗ | 70 ✓ | 5/10 ✗ | 75 % |
Chốt **vòng 1** (đạt cổng 6, 4; trượt 3, 7). Cổng 3 là cú đổ ngang của tháp quét B + D (bài đòn bẩy).

## 5. Bảng cổng (RULES §9) — vòng 1 · PARK (cổng 3, 7)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình | có | spec + `guild-square-fig.png` | ĐẠT |
| A | kiến trúc | exit 0 | A ≥ 45 m (13 tầng); B–G 15,8–19,4 ≥ 15; 408 khối; bãi; yaw 0; bố cục khác 16 (20 %), 18 (33 %); bài học khác 16, 18 | ĐẠT |
| 1 | đứng yên | 0 % | 0 % | ĐẠT |
| 3 | 3 quả | < 50 % | 68 % khối / 61 % game | **TRƯỢT** |
| 4 | nửa bom | < 85 % | 73 % khối / 64 % game | ĐẠT |
| 6 | bot thường | 80–90 % | 9/10 | ĐẠT |
| 7 | TNT dùng | 70–80 % | 64 % | **TRƯỢT** |
| 8 | tester AI ≥ 3 | 75–100 %, phê ≥ 4 | 2/3 thắng (87, 90 %), 1 thua 58 % (dồn bom tháp); phê 4,0 | TRƯỢT (2/3 dưới dải 75 %), phê ĐẠT |
| 11 | phê | | sập lớn 58–94 %; A → B 100 % | ĐẠT |
