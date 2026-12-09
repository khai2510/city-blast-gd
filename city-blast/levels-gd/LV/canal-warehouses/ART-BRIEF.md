# Màn 13 · Phố kho gạch ven kênh · ART-BRIEF (bản nháp cho Level)

Người viết: Level Art Design, 08/12/2026. Nguồn: tờ chặng `CH12-20/CH12-20-sheet.jpg` (màn 13 "Phố kho gạch ven kênh · hai dãy đối mặt", chọn **B**, `CH12-20/opt-13.jpg`).
Tên màn và thư mục là tạm (`canal-warehouses`). Level/Lead đặt tên thật trong phiếu.
Bài học, số TNT, bậc: do phiếu của Lead quyết (RULES §10). Brief này chỉ lo hình khối, chi tiết, màu và bố cục. Level giữ quyền đổi kết cấu nếu nó làm trượt cổng.
Hình phác: `art/layout-13.jpg` (mặt bằng + nhìn từ camera chuẩn), nguồn `art/layout-13.svg`.

## 1. Câu chuyện nơi chốn
Khu kho cảng gạch đỏ cuối thế kỷ 19 ở một thành phố cảng Bắc Âu (lấy cảm hứng, không sao chép, không tên thật). Hai dãy kho cao 5–7 tầng đứng sát mép một con kênh thẳng. Mặt tường hướng ra kênh có các ô nâng hàng bằng gỗ treo chênh vênh. Cuối kênh là tháp kho góc 12 tầng, đỉnh chóp đồng xanh, như cổng của cả khu. Cảm giác: con kênh dẫn mắt thẳng tới tháp; phá hai dãy kho rồi hạ tháp ở cuối trục.

## 2. Khác màn kề (RULES §6 "Repeat")
| | Màn 12 Lakeside Tower | **Màn 13** | Màn 14 (vành trăng, phương án B) |
|---|---|---|---|
| Kiến trúc | Chicago gạch, mái bằng, khối hộp đứng | Gothic gạch Bắc Âu: đầu hồi bậc thang, chóp đồng xanh, cửa vòm nhọn | cổ điển vàng kem, cột, mái đá phiến |
| Bố cục | đường chéo, tháp giữa | **trục đối xứng + kênh**, hai dãy đối mặt, tháp ở đầu trục | vòng cung |
| Bóng dáng | một cột cao trơn | bậc thang thấp → cao về phía tháp, nhiều chóp nhọn | ngang, thấp, một tháp đồng hồ nhỏ |

## 3. Từng toà
Chiều cao tính tới đỉnh khối vật lý (cách `lv.js check` đo), không tính chóp trang trí. Chặng gạch: cao nhất ≥ 45 m, toà khác ≥ 15 m. Tầng trệt 4,4 m, tầng trên 3,6 m.

| Toà | Loại | Tầng / cao | Mặt bằng | Mặt tiền | Mái | Lối vào | Chi tiết riêng |
|---|---|---|---|---|---|---|---|
| **T** tháp kho góc (toà chính) | tháp kho Gothic gạch | 12 / ≈ 48 m (+ chóp đồng ≈ 10 m trang trí) | 9 × 9 m | cửa sổ vòm nhọn đôi; gờ đá kem mỗi 4 tầng (3 khúc thân); 4 trụ góc gạch đậm chạy suốt | gờ đá kem + chóp tháp đồng xanh 8 mặt, 4 chóp nhỏ ở góc | cửa vòm nhọn lớn trên trục kênh (mặt z+), viền đá kem | (1) chóp đồng xanh + 4 chóp góc · (2) cửa sổ hoa hồng tròn ở tầng 10 mặt z+ (vòng kem + kính tối) |
| **W2 / E2** kho giữa | kho hàng gạch | 7 / ≈ 26 m | 7 × 11 m (dài theo kênh) | 3 trục cửa sổ vòm nhọn; gờ kem mỗi 3 tầng | **đầu hồi bậc thang** quay về camera (mặt z+), mái đá phiến dốc dọc kênh | cửa kho vòm thấp ở tầng trệt, mặt z+ | (1) ô nâng hàng gỗ treo trên mặt tường hướng kênh, có dầm tời nhô ra · (2) chóp đồng nhỏ ở góc hồi ngoài |
| **W1 / E1** kho đầu kênh | kho hàng gạch thấp | 5 / ≈ 19 m | 7 × 9 m | như W2 nhưng 2 trục cửa; tầng trệt có cửa cuốn gỗ | đầu hồi bậc thang về camera | cửa kho gỗ đôi mặt z+ | (1) ô nâng hàng gỗ quay ra kênh · (2) dãy cột neo gỗ (bollard) trên mép kè (decor đế) |
| **W3 / E3** ⚙ tuỳ chọn: cặp toà thứ 3, đứng ngoài hai dãy, phía sau-ngoài (x ∓24, z −10), không giáp kênh | nhà văn phòng kho | 6 / ≈ 22 m | 6 × 8 m | cửa sổ chữ nhật đầu vòm, ít trang trí hơn (cho hai dãy nổi) | mái đá phiến bốn mái (hip) | cửa giữa mặt z+ | (1) ống khói gạch đôi · (2) đồng hồ tròn trơn (không số, không chữ) ở đầu hồi. Chỉ thêm nếu Level cần thêm khối để TNT dùng khi thắng vào dải §2 |

Hai dãy đối xứng gương, nhưng mỗi cặp khác nhau một chút để không thành bản sao: W là gạch đỏ, E là gạch đỏ sẫm hơn; chóp góc của W ở góc ngoài trước, của E ở góc ngoài sau.

Gợi ý dựng (Level quyết):
- T có thể dùng lại khung `wsSkyscraper` (12 tầng, 9 × 9 m) và thay phần trang trí bằng chóp + cửa vòm nhọn. Khung chịu lực giữ nguyên.
- W/E dùng `wsBlock` gạch, trang trí riêng: đầu hồi bậc thang, ô nâng hàng.
- Đầu hồi bậc thang có thể làm bằng 5–6 `box` giật cấp trên một khối mái. Nếu muốn nó đổ được thì nó là khối mái vật lý, không thì là trang trí.

## 4. Chất liệu (Lịch v2, RULES §5)
- Slot 13: **gỗ + gạch**. Không bê tông (mở ở 21), không toà xanh (mở ở 15), không vật liệu mới.
- Gạch: mọi tường, trụ, đầu hồi.
- Gỗ: ô nâng hàng, cửa kho, cột neo bờ kè. Ô nâng hàng có thể là khối gỗ nhỏ nếu Level muốn nó văng ra khi nổ; mặc định là trang trí.
- Đá kem, đồng xanh, đá phiến: chỉ là màu trang trí trên khối gạch/mái, không phải vật liệu vật lý mới.
- Kênh nước: chỉ là mặt đất trang trí phẳng trên đế, dùng đúng kiểu mặt biển đã có ở màn 6 (`wsPierPavilion`: `kd(base, "box", water…)`). Không phá được, không vật lý, không tính điểm. **Cầu sắt: tuỳ chọn, chờ Khai** (Lead hỏi trên Planner 08/12, vì là vật thể mới theo NONEW). Level dựng bản **không cầu** trước.

## 5. Bảng màu
| Vai | Hex | Ghi chú |
|---|---|---|
| gạch W (chính) | `#B8452E` | đỏ ấm, độ bão hoà cao: đây là mục tiêu (STYLE-GUIDE §3, luật 2) |
| gạch E / trụ góc | `#9C3A26` · đậm `#7E2E1F` | |
| gạch sáng (xen tầng) | `#C8613F` | |
| đá kem (gờ, viền vòm, hoa hồng) | `#F3E6CC` | cornice Old Quarter |
| mái đá phiến | `#4A4F5C` · đậm `#3A3E48` | |
| đồng xanh (chóp) | `#6E9C9A` · đậm `#4F7F7C` | patina trong STYLE-GUIDE, **không dùng xanh dương** vì xanh dương trong 3D = toà được bảo vệ |
| gỗ ô nâng hàng / cửa | `#8A5A3C` · đậm `#5A3A24` | |
| kính | `#2E3A4A` (tối) · sáng `#FFD27A` ở 15 % ô | |
| nước kênh | `#3F7F86` · ánh `#5E9EA3` | xanh lục-lam, cố tình **không** dùng xanh nước biển `#4C8DB0` của màn 6, để không lẫn với màu "bảo vệ" |
| kè đá / lối đi | `#CDBFA6` | |

## 6. Bố cục và camera (RULES §6, CAM-ONE)
Camera chuẩn đo trên build: ở +z, nhìn về −z, nghiêng thấp (~12–21°), không yaw riêng. Toạ độ dưới đây là gợi ý, Level chỉnh theo cổng.

| Toà | x | z | Ghi chú |
|---|---|---|---|
| T | 0 | −20 | đầu trục, sau cùng, cao nhất |
| W2 / E2 | ∓8 | −5 | mép trong cách trục 4,5 m = đúng mép tháp, nên chân tháp lộ nguyên giữa hai kho |
| W1 / E1 | ∓15,5 | +9 | mép trong (±12) ngoài mép ngoài W2/E2 (±11,5): chân W2/E2 không bị che |
| W3 / E3 ⚙ | ∓24 | −10 | ngoài mép W1/E1 (±19): không che, không bị che |
| kênh | x ∈ [−2,6; 2,6] → [−4; 4] | −15 → mép bãi | rộng dần về phía camera; kè đá hai bên |

- **Không toà nào che chân toà khác:** mỗi hàng sâu hơn thì gần trục hơn, kiểu hình phễu mở về camera, và cao dần về phía tháp. Xem nửa dưới `art/layout-13.jpg`.
- **Toà chính nổi bật:** cao gấp gần đôi toà giữa, đứng trên trục, có chóp và cửa vòm đá kem.
- Bãi r ≈ 30 m (≈ 33 m nếu có W3/E3). Mọi toà trong bãi.
- Đối xứng trục, hàng thẳng (RULES §6 "Order").

## 7. Ràng buộc chung
- Không logo, không chữ, không số (cả mặt đồng hồ), không tên thật. Cảm hứng từ khu kho gạch Bắc Âu nói chung, không chép một công trình cụ thể nào.
- Không dùng hình ảnh, màu, vương miện hay tên của game khác.
- Body: T ≈ 150, mỗi kho ≈ 45–60 → 5 toà ≈ 360–390; thêm W3/E3 dễ vượt 450 (cảnh báo §4). Level cân lại.
- Perf: chóp, đầu hồi, ô nâng hàng là `kd` gộp (instanced) như các bộ dựng hiện có.

## 8. Cần thống nhất với Level trước khi dựng
1. Màn kế tiếp Level nhận đúng là 13 (phố kho ven kênh, chọn B)?
2. Bài học màn 13 trong phiếu Lead là gì? Brief chưa gắn hướng đổ. Nếu bài học cần tháp T đổ dọc kênh: tháp rộng 9 m, mép đúng mép trong W2/E2, nên khi đổ về +z nó quệt cả hai kho giữa, tức có dây chuyền (§8). Muốn đập mạnh hơn thì kéo W2/E2 vào 0,5–1 m, nhưng chân tháp sẽ bị che một phần.
3. Cầu sắt: tuỳ chọn, chờ Khai (Lead 08/12); dựng bản không cầu trước. Nước kênh: giữ, chỉ là mặt đất trang trí có sẵn (như màn 6).
4. W3/E3 = cặp toà thứ 3 (một bên trái W3, một bên phải E3), đứng ngoài hai dãy kho, phía sau. Chỉ thêm khi cổng 7 (TNT dùng khi thắng 70–80 %) cần thêm khối; 5 toà chính (T, W1, W2, E1, E2) là đủ cho bố cục.
5. Thứ tự: brief này chờ màn 12 qua cổng; bài học đưa vào phiếu 1-GD-SPEC cho Khai duyệt trước khi dựng.
