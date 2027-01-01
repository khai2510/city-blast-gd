# Màn 69 · Harbour Lodgings · phiếu (U-301)

**Bậc:** Rất dễ (màn nghỉ ngay trước Siêu khó L70). **Bài:** không dạy gì mới. Cảm giác: "đẩy một nhà dọc bến, cả dãy ngã theo".
**Chữ:** `tip` trống · `dud` "Push one along the quay!" · `ftip` **"Push them along the quay."** (5 từ).
Màn này trước ở vị trí 68; 01/01 13:55 đổi chỗ với Archive Block theo nhịp khó mới (đuôi 9 rất dễ). Tòa nhà giữ nguyên, nên kiểu nhà vẫn tên `g7uLodge68`.

## Người chơi thấy gì
Mười hai nhà trọ gầy mái nhọn đứng vòng cung quanh một vũng thuyền nhỏ, cung mở về phía camera nên thấy đủ 12 mặt tiền một lượt. Thử đầu tiên: bấm vào cột mặt tiền, nhà đổ ra vũng, mỗi quả một nhà. Sau đó thấy các nhà chỉ cách nhau nửa mét: bắn cột phía đầu dãy thì nhà ngã dọc bến và kéo nhà kế. Khoảnh khắc đẹp: hai cánh cung cùng gục dần về giữa.
Khác màn kề: L68 kho lưu trữ một tháp khối lớn, L70 tháp vương miện giữa sân. Khác L46 (7 nhà chợ đêm trên cung thoải) và L61 (khối nhà khít): đây là móng ngựa 12 nhà cao gầy quanh mặt nước.

## Bố cục (toạ độ web)
Cung tròn bán kính 14.2 m, tâm (0, 0), mở về góc (+x, +z). Bước nhà 3.8 m, nhà 3.3 × 3.3 m. Bãi (0, 0) r 19, góc xa nhất 16.5 m.
| Cánh | Vị trí (x, z) từ trong ra đầu dãy | Mặt tiền |
|---|---|---|
| N (bến sau, N1–N6) | (−8, −11.7) · (−4.2, −13.6) · (−0.4, −14.2) · (3.4, −13.8) · (7.2, −12.2) · (11, −9) | z+ |
| W (bến trái, W1–W6) | đối xứng qua đường chéo x = z | x+ |
Cao 20–22 m. Nhà nào cũng thấp nên không theo luật "toà cao nhất ≥ 60 m" (màn nghỉ được miễn).

## Kết cấu và màu
Kiểu mới `g7uLodge68` (`lv/K68-lodge.js`): tầng trệt 4 cột + 2 tường hông + sàn, hai tầng cao (mỗi tầng vẽ thành hai lầu) 4 cột + 2 tường + sàn, mái 2 phiến nhẹ. 7 nhà gỗ, 5 nhà gạch. Hai tường hông dày kín nên không phải "nhà trên bốn cột trần". Cả nhà là một hộp đứng rời trên tấm kê.
Luật chân: `weak-tip`, `pierTnt 1`, `shove 6`.
Màu: đỏ gỉ `#B5483A`, vàng nghệ `#E8A93C`, kem `#F3E3C2`, xanh lá xám `#7E9B6A`, cam đất `#D9774B`, mận `#8C4A54`; viền `#FBF6E8`; ngói `#4F5A60` / `#7A4436`; nước xanh ngọc `#63B8A6`. Không xanh dương.

## Lời giải
6 quả ở đợt 1, mỗi quả một cột phía đầu dãy, đẩy dọc bến. Web: 98.4 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Dồn vào 1 cột | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|---|
| 324 | 504 | 34 | 98.4 % | 31.3 % | 6/6 (TB 99.6) | 6/6 (TB 99.3) | 6/6 (TB 95.3) |
Đo với `KEEPHP=1`. Tổng 18/18, không ai thắng ở đợt 1 (cao nhất 53 %), nên vẫn có ít nhất hai nhịp nổ. TNT dùng khi thắng: `moi` 11, `thuong` 27, `gioi` 29 trên 34. Đứng yên 8 s: 0 gãy, lệch 0.004.
Tự phá: bắn bừa vẫn thắng, đúng ý màn rất dễ. Dồn một chỗ không thắng. Không nhà xanh nên không OOPS.

## Rủi ro khi sang Unity
- Nhà gầy cao 21 m trên tấm kê nhỏ: kiểm đứng yên trước tiên.
- Chuỗi dọc bến cần `shatter 3` của gỗ và gạch trong bảng `defs`; mất số này thì mỗi quả chỉ hạ một nhà.
- Vũng nước là trang trí trên một tấm nền neo đất, không va chạm với mảnh vỡ như nền thường: kiểm mảnh không lún.

## Gợi ý art
1. Bến cảng chiều: nhà gỗ sơn no màu, đòn kéo hàng và dây thừng trên đầu hồi, đèn cửa sổ vàng.
2. Mặt nước xanh ngọc ở giữa là điểm nghỉ mắt, 2–3 thuyền gỗ nhỏ, bờ kè đá sáng.
3. Mái xen kẽ ngói xám và nâu, đầu hồi bậc thang ở bốn nhà để khác nhau.
