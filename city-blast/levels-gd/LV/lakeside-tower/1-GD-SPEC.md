# 12 · Lakeside Tower — chặng gạch, màn Luyện (D-blast-CH12-20)

- **Thẻ:** bài học Lịch v2 màn 12 "tháp gạch nghiêng đổ về phía bị phá". Cảm giác: toà chọc trời gạch 16 tầng sừng sững cạnh dãy phố thấp dần; ấn tượng: tháp 59 m đổ dọc theo phố, quật cả dãy.
- **Nghiên cứu:** toà chọc trời gạch trường phái Chicago 1890s (tường gạch chịu lực, chân đá granite, cửa sổ lồi, gờ đá trắng, mái đua sâu). Lấy cảm hứng, không sao chép tên / tỷ lệ.
- **Vật liệu:** chân 2 tầng = gạch tint granite; thân = gạch cam `bk`/`bkw`/`mdB`; mái `g7roofL`. Toà phụ: `wsBlock` gạch, 3 màu khác nhau, mái bằng / mái dốc xen kẽ.
- **Figma:** `CH12-20/opt-12.jpg`, chọn **B** (gạch cam, gờ đá trắng, tầng đỉnh vòm). Khung chốt `lakeside-tower-fig.png`.
- **Bố cục (đường chéo, nhìn yaw −0.785):** A tháp (−9,−9) 10×9 m, 16 tầng; B (1,1) 6 tầng; C (9.5,9.5) 5 tầng — dãy bậc thang theo đường chéo; E (7,−11) 5 tầng phía sau phải. Bãi r 22.
- **Bom:** 22 TNT (luật 20+ từ màn 12). Đúng cách: 2 trụ cạnh nhau phía đường chéo → tháp đổ dọc phố.

## 5. Bảng cổng (RULES §9) — chạy thử RULES1, 08/12 · build ws-level a52dce7 · `lv.js check` đủ (bot 10 casual + 3 expert, gate.js 30/30)

| # | Cổng | Ngưỡng | Vòng 1 (b98e4ee) | Vòng 2 (a52dce7) | Đạt |
|---|---|---|---|---|---|
| 0 | phiếu + hình chốt | có, đã duyệt | phiếu 0-CARD-RULES1 (Khai cho chạy thử), Figma CH12-20 B | như vòng 1 | ✓ |
| A | lv.js check (kiến trúc) | exit 0 | tháp 59 m, phụ 19–26 m; toà E ra ngoài bãi | tháp 59 m, phụ 19–26 m, bãi ok, không yaw | ✓ (phần kiến trúc) |
| 1 | đứng yên | 0 % | 0 % | 0 % | ✓ |
| 2 | 1 TNT | không đổ toà cần nhiều quả | — | chân tháp trụ đá 2,3 m (2 quả/trụ) | chưa đo riêng |
| 3 | 3 quả tốt nhất | < 50 % | 93 % | **84 %** | ✗ |
| 4 | nửa số bom (11) | < 85 % | 96 % | **92 %** | ✗ |
| 5 | sai bài học | < 80 % | — | — | chưa đo |
| 6 | bot thường lần đầu (10) | 80–90 % | 10/10 | 10/10 | ✓ (cao) |
| 7 | TNT dùng khi thắng | 70–80 % | 44 % | **66 %** | ✗ |
| 8 | tester AI (≥ 3) | dải, phê ≥ 4/5 | — | chưa chạy (màn chưa qua cổng máy) | ✗ |
| 9 | perf / physprof | §4 | 381 khối | **473 khối** (cảnh báo > 450) | ⚠ |
| 10 | điểm kiến trúc (người chấm độc lập) | ≥ 4 | — | chưa chấm (chờ cổng máy) | — |
| 11 | phê §8 | sập lớn ≥ 50 %, dây chuyền | 72–96 %, A→B 100 % | 57–68 %, A→B 100 % | ✓ |

Vòng chỉnh: **2 / 2 — dừng (RULES §10.4).** Thêm: hàng sau F/G/H bị dãy phố che ở góc camera chuẩn (RULES §6 "góc mở") — trượt bằng mắt.

**Vì sao không qua:** bài học của màn là đòn bẩy (tháp 59 m đổ quật dãy phố). Tháp càng cao thì một cú đổ càng phủ cả bãi r 25, nên 3 quả / nửa số bom luôn vượt ngưỡng (RULES §11 OPEN: "gate 3 for lever lessons"). Muốn TNT dùng 70–80 % mà không phá cổng 3/4 thì phải có ≥ 40 % khối lượng nằm NGOÀI tầm đổ của tháp mà vẫn nhìn thấy ở góc mở — bãi r 25 không đủ chỗ.
Ảnh: `check-compare.png` (11 · 12 · 13 · 32), `collapse-1/2/3.png` (cú sập vòng 2).

## 5b. Phương án B (Khai 08/12 "B": tháp ~45 m + bãi rộng) — 2 vòng

| # | Cổng | Ngưỡng | B vòng 1 (1a34961) | B vòng 2 (c9c38ee) | Đạt |
|---|---|---|---|---|---|
| A | kiến trúc | exit 0 | tháp 48 m, phụ 23–26 m, bãi r34 ok, không yaw, không che | tháp 48 m, phụ 19–26 m, ok | ✓ |
| 1 | đứng yên | 0 % | 0 % | 0 % | ✓ |
| 3 | 3 quả tốt nhất | < 50 % | 64 % | **65 %** | ✗ |
| 4 | nửa số bom (11) | < 85 % | 97 % | **93 %** | ✗ |
| 6 | bot thường lần đầu | 80–90 % | 10/10 | 10/10 | ✓ (cao) |
| 7 | TNT dùng khi thắng | 70–80 % | 48 % | **55 %** | ✗ |
| 8 | tester AI | ≥ 3, phê ≥ 4 | — | chưa chạy | ✗ |
| 9 | khối | 450 cảnh báo | 372 | 345 | ✓ |
| 11 | phê | sập ≥ 50 %, dây chuyền | sập 70–97 %; dây chuyền đo sai (chỉ thử một mặt) | sập 56–90 %, góc x+&z- → B 100 % | ✓ |

Vòng chỉnh B: **2 / 2 — dừng.**
**Vì sao vẫn trượt 3/4/7:** điểm = 0,6 khối lượng + 0,4 chiều cao. Toà cao nhất đổ một mình đã ăn gần hết phần chiều cao (0,4) cộng khối lượng của nó, rồi quật dãy phố → một cú tháp ≈ 60–65 %. Chân tháp cần 2 quả/trụ, góc tháp chỉ cần 2 trụ → 3–4 quả là đổ. Muốn qua cổng 3 (< 50 %) với toà chính đồ sộ thì phải (i) toà chính đổ cần ≥ 6 quả (luật đế / chân đá dày hơn nữa), hoặc (ii) đổi cách tính điểm / ngưỡng cổng 3 cho màn có toà chính cao (Lead + Khai).
