# Màn 25 · Tram Depot · phiếu (RULES.md v1, lane C, D-blast-LVPROC3)

Chặng: bê tông (21–30). Bậc: **Dạy (thẻ thùng đỏ)**, dải Thường. Slot: 25.
Kiến trúc: Level Art phương án C (`docs/lvart/ch21-30/PICK-25.md`, ws-lvart e7c9c81), tờ chặng CH21-30 đã duyệt (Lead, LVPROC3).

## 0. Trước (đo 09/12, ws-lv-c)
Bot thường 10/10 lần đầu, TNT dùng 76 %, TNT 11 (§3 cần > 20), toà cao nhất ~20 m (chặng bê tông cần ≥ 60 m).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Thùng đỏ tự nổ: một quả cạnh thùng là có thêm cú nổ miễn phí (mã: thùng) |
| Cảm giác | xưởng tàu điện: tháp văn phòng bê tông bắc qua lối tàu, hai kho gạch mái răng cưa hai bên |
| Ấn tượng | 1 quả cạnh hàng thùng dưới cổng → 4 thùng nổ dây chuyền → tháp 63 m đổ thẳng về phía trước dọc lối tàu |
| Lần thử đầu thất bại vì | (màn dạy: hiếm thua) rải bom lên tháp thay vì dùng thùng → thiếu bom cho hai kho |
| Bom | 21 TNT. Lời giải lưu 15 (1 cạnh thùng + 7 chân trước mỗi kho) → 97 % |
| Dải | thắng lần đầu 80–90 %, TNT dùng 70–80 % |
| Mới | thùng đỏ (mở ở 25 theo lịch, thẻ có sẵn) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Phong cách | kho tàu điện 1920s: tháp văn phòng depot bê tông + kho gạch mái răng cưa |
| Dáng từ xa | dãy mái răng cưa ngang + một tháp đứng giữa, có cổng ở chân |
| 3 chi tiết | cổng tàu 9 m với vòm dưới dầm chuyển + đường ray; khung góc sẫm, gờ sáng mỗi tầng, cửa sổ băng; mái răng cưa kính hướng bắc + cửa vòm lớn tầng trệt kho |
| Toà chính | T tháp-cổng: 2 chân bê tông 1,6 m (x ∓4,7), cổng 9 m + 15 tầng × 3,6 m → **63,6 m** (bộ dựng mới `wsGateTower`, lane C) |
| Toà phụ | W, E kho gạch 4 tầng **18,8 m**, 25 × 16 m, 7 × 2 chân (bộ dựng mới `wsSawShed`) |
| Thùng | 4 thùng một hàng ngang trước cổng (x −3,3 … 3,3, z 4,7), chạm hai chân trước |
| Khác màn kề | 24 Library (cổ điển đối xứng, lane B) · 26 Rail Terminus (vòm parabol + tháp đồng hồ): khác dáng, khác bài |
| Đổi so với phương án | thùng từ "2 thùng giữa 2 chân" thành hàng 4 thùng trước cổng: bản đầu tháp đổ ngang đè cả 2 kho (2 TNT = 96 %); đổ về trước thì kho phải tự phá |

## 4. Bố cục và tọa độ (không yaw riêng)
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| T | wsGateTower hx 5,5 hz 4,5 gh 9 ns 15 | 0 | 1 | 63,6 m | bê tông |
| W | wsSawShed hx 12,5 hz 8 ns 4 nx 7 | −18,6 | 1 | 18,8 m | gạch |
| E | wsSawShed (như W) | 18,6 | 1 | 18,8 m | gạch |
Bãi r 33. Đế: T stiff-tip (2 chân kề), còn lại weak.
