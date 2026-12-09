# Màn 29 · Car Park · phiếu (RULES.md v1, lane C, D-blast-LVPROC3)

Chặng: bê tông (21–30). Bậc: **Nghỉ (R, "phá đã tay")**. Slot: 29 (sau 28 Hard, trước 30 Boss).
Kiến trúc: Level Art phương án A (`docs/lvart/ch21-30/PICK-29.md`, ws-lvart 98006cf).

## 0. Trước (09/12, ws-lv-c)
Bot thường 10/10, TNT dùng 62 %, TNT 10 (§3 cần > 20), 3 toà (bãi xe + 2 cánh).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học | không có (màn nghỉ); câu khi thua: "Two legs side by side, on every block." |
| Cảm giác | một dãy phố bê tông 9 toà, nổ thoải mái, toà đổ đè toà |
| Ấn tượng | hàng sau 22–26 m đổ chồng lên hàng trước, cả dãy phố sập |
| Bom | 23 TNT. Lời giải lưu 18 (2 chân trước mỗi toà) → 95,8 % |
| Dải | thắng lần đầu 80–90 %, TNT dùng 70–80 % |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Bố cục | hai hàng so le, đối xứng: sau 5 toà 7 m rộng (x −24, −12, 0, 12, 24; z −5), trước 4 toà 5 m (x ±18, ±6; z 5); không toà nào chồng x → chân hàng sau lộ qua khe |
| Toà | `wsBlock` (bộ dựng có sẵn): văn phòng/chung cư bê tông mái bằng, kho gạch mái dốc ở giữa (C) |
| Chiều cao | hàng sau 22,8 / 26,4 / 22,8 / 26,4 / 22,8 m; hàng trước 15,6 / 19,2 / 19,2 / 15,6 m (R: 15–25 m, hai toà 26,4 m hơi cao) |
| Đế | tất cả `stiff` (2 chân kề) |
| Chưa làm | kiểu "bãi xe sàn hở" và lan can tầng (phương án ghi) chưa có bộ dựng riêng: đang là khối văn phòng; Level Art làm lượt nhìn |

## 5. Bảng cổng (RULES §9) — r4, 09/12 (lv.js check, bot 10 casual + 3 expert, gate.js 30/30)
Bố cục r4: hàng sau z −5, hàng trước z 6; TNT 21; đế stiff.
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có | phiếu + phương án A của Level Art (opt-29.png); lv.js không thấy `car-park-fig.png` | trượt (tên file) |
| A | lv.js check | exit 0 | exit 1: chỉ thiếu tester + figma | trượt (2 mục giấy tờ) |
| 1 | đứng yên | 0 % | 0 % | đạt |
| 3 | 3 quả tốt nhất | < 50 % | 48 % | đạt |
| 4 | nửa số bom (10) | < 85 % | 57 % | đạt |
| 6 | bot thường lần đầu | 80–90 % (+10 cho R) | 10/10 | đạt |
| 7 | TNT dùng khi thắng | 70–80 % | TB 76 % (62–86) | đạt |
| 9 | khối | ≤ 450 (cảnh báo) | 459 (cảnh báo) | cảnh báo |
| 11 | sập lớn · dây chuyền | ≥ 50 % · có | 51–65 % · A → F 100 % | đạt |
| 8, 10 | tester AI · điểm kiến trúc | | chưa chạy / chưa chấm | — |

Vòng: r1 TNT 23 → dùng 67 % · r2 TNT 21 → nửa bom 85 % (trượt sát) · r3 TNT 22 → dùng 66 % · r4 TNT 21 + hàng trước lùi ra z 6 → đạt cả 4 cổng số.
