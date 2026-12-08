> **ARCHIVED 08/12/2026 — history only, NOT a rule source.** Rules: `city-blast/levels-gd/RULES.md` (D-blast-RULES1). Process: skill `blast-level-standard`.

# Vì sao lần thứ 2 vẫn không đạt (08/12)

Khai 08/12: "kiến trúc không mới lạ, không mang tính architecture cao, không cao đủ, sắp xếp không có gì mới lạ, trùng sắp xếp level 12 13" và "đây là lần thứ 2 rồi mà không đạt… luôn luôn miss kiểm tra kiến trúc cấu trúc và độ cao, mặc dù đã nói trong file working".

## Đo lại bằng máy (lv.js check, bản ws-level 08/12)

| Màn | Toà chính | Chuẩn chặng gạch | Bố cục | Spec + Figma |
|---|---|---|---|---|
| 11 Hop Kiln | — | — | trùng kiểu màn 12 | — |
| 12 Shot Tower | 33 m | ≥ 45 m | **trùng kiểu màn 11 và 13** (100 % toà cùng chỗ so với toà chính) | thiếu |
| 13 Market House | 16 m | ≥ 45 m | trùng kiểu màn 12 | thiếu |

## Nguyên nhân gốc

1. **Coi yêu cầu "20+ TNT" là việc chỉnh số, không phải làm lại màn.** Vì vậy bỏ nguyên giai đoạn A (chặng) và B1–B2d (spec, tìm công trình, Figma) — đúng lỗi lần 1 (màn 6–7 dựng trước spec). Quy trình có, nhưng không có luật nói "đổi nội dung màn = làm lại từ B1".
2. **Cổng chiều cao và kiến trúc không có máy đo, chỉ có chữ.** Các cổng có công cụ (thắng lần đầu, TNT dùng, 3 quả, nửa bom) đều được chạy và đạt. Cổng 9b (chiều cao), 10 (hình ảnh), luật chống lặp bố cục chỉ là "soát bằng mắt", nên khi vội thì bị bỏ qua mà không ai biết. Cái gì không đo thì không được làm.
3. **Đọc bảng chiều cao theo mép dưới.** Bảng ghi dải (gạch 30–50 m) nên toà 33 m "trong dải" được coi là đạt, trong khi mong muốn là đồ sộ (mốc màn 32: 82 m). Toà phụ chỉ cần "≥ 10 m" nên có toà 4 m vẫn lọt.
4. **Tối ưu tốc độ hơn chất lượng.** Làm thử 1 màn rồi muốn áp cho 31 màn bằng script đặt toà; tự đánh giá ảnh là "đã ra một góc phố" mà không đặt cạnh màn trước, màn sau và màn 32.

## Sửa (đã áp dụng, commit cùng file này)

- **Công cụ chặn:** `node city-blast/graph/lv.js check <build> <slot>` đo trên bản build thật:
  - chiều cao toà chính và từng toà phụ;
  - bố cục có trùng kiểu màn trước / sau không (vị trí các toà so với toà chính);
  - số khối;
  - bãi vàng;
  - có spec và Figma chưa.
  Trượt là exit 1 và ghi "dựng lại, chưa được báo". Công cụ cũng ghép ảnh màn trước · màn này · màn sau · màn 32 vào `LV/<slug>/check-compare.png`.
- **Skill (blast-level-standard):**
  - đổi nội dung màn = làm lại từ B1, từng màn, không sửa hàng loạt bằng script;
  - B4 chạy `lv.js check` trước tiên;
  - B6 gửi kèm ảnh so sánh;
  - bảng chiều cao đổi sang **mức tối thiểu ở giữa dải**: gỗ ≥ 30 m, gạch ≥ 45 m, bê tông ≥ 60 m; mọi toà phụ ≥ 12–15 m.
- **Chặng gạch 12–20** đi lại từ giai đoạn A: tờ phương án `CH12-20/CH12-20-sheet.jpg` (Khai đồng ý 08/12), rồi từng màn B1 → B6 với `lv.js check` đạt trước khi báo.
