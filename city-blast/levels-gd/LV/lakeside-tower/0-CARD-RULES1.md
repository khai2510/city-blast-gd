# Màn 12 · Lakeside Tower · phiếu chạy thử RULES.md v1 (Lead, 08/12)

Chạy thử quy trình mới (RULES §10) trên màn 12. Giữ ý tưởng đã chọn (CH12-20 phương án B), làm lại phần chưa đạt.
Trạng thái phiếu: **chờ Khai duyệt** trước khi dựng lại.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Tháp gạch nghiêng đổ về phía bị phá — chọn hướng để tháp quật dãy phố. (Lịch v2 màn 12) |
| Cảm giác | "Đặt đúng hai trụ, nhìn tháp 16 tầng đổ dọc con phố." |
| Ấn tượng / "phê" | tháp ≥ 45 m đổ dọc phố, quật dãy nhà bậc thang theo dây chuyền |
| Lần thử đầu thất bại vì | phá trụ phía ngoài → tháp đổ ra khoảng trống, dãy phố còn đứng |
| Bom | > 20 TNT (BLDG-TNT20); TNT dùng khi thắng phải trong dải bậc (hiện bot thắng với ~9/22 → **không đạt**) |
| Dải thắng lần đầu | Màn Luyện = Thường: 80–90 %; TNT dùng khi thắng 70–80 % |
| Mới trong màn này | không (gạch mở ở 11) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Phong cách | tháp gạch chịu lực trường phái Chicago 1890s (chân đá granite, cửa sổ lồi, gờ đá trắng, mái đua sâu, tầng đỉnh vòm) |
| Dáng từ xa | khối đứng cao, 3 phần rõ: chân – thân – đỉnh vòm |
| 3 chi tiết đặc trưng | cửa sổ lồi chạy dọc thân · gờ đá trắng mỗi 4 tầng · mái đua + tầng đỉnh vòm |
| Toà chính | ≥ 45 m (hiện 59 m, giữ) |
| Toà phụ | dãy phố gạch bậc thang, mỗi toà ≥ 15 m, mỗi toà một kiểu mặt tiền (không lặp khối) |
| Khác màn kề | màn 11 (Market House) và 13 phải khác bố cục đường chéo và khác kiến trúc tháp |

## 3. Việc phải sửa (từ commit 978c065)
1. **Độ khó:** tháp 59 m đổ là sập cả bãi, bot thường thắng với ~9/22 TNT. Cần dãy phố đủ nhiều/cao/xa để thắng thật sự cần 70–80 % số TNT (≥ 16 quả nếu cho 22), tháp chỉ là cú mở màn. Không đổi dáng tháp (HERO-PROC); chỉnh toà phụ, vị trí, số TNT.
2. **Camera:** bỏ yaw riêng −0.785 (CAM-ONE: một quy tắc cho mọi màn); bố cục phải đọc được ở góc chuẩn.
3. **Phê:** cú thắng phải có dây chuyền tháp → dãy phố (RULES §8).

## 4. Cổng phải đạt
Toàn bộ RULES §9, ghi số vào `1-GD-SPEC.md` §5 theo mẫu `_TEMPLATE`. Tối đa 2 vòng chỉnh. Cổng 10 (điểm kiến trúc) do người chấm khác chấm, không phải agent dựng.
