# Màn 13 · Canal Warehouses · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch. Bậc: **Thường (N)**. Slot: 13 (dữ liệu gốc "Pier Pavilion", tên cũ Market House).
Phiếu: lane B viết → Lead duyệt (LVPROC3). Hình chốt: tờ chặng `CH12-20/CH12-20-sheet.jpg` màn 13 phương án **B** (Khai đồng ý 08/12) + ART-BRIEF Level Art (`art/layout-13.jpg`) → `canal-warehouses-fig.png`.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **L2 · Quét:** thả tháp cao xuống dọc kênh, nó đè hai dãy kho giữa. |
| Cảm giác | Đứng ở cửa kênh, nhìn dọc mặt nước tới tháp kho chóp đồng ở cuối trục; hai dãy kho gạch đầu hồi bậc thang đứng hai bên. |
| Ấn tượng | Tháp 48 m đổ dọc kênh, quét đổ cả hai kho 6 tầng một lúc. |
| Lần thử đầu thất bại vì | Rải bom đều mọi kho: mỗi kho tốn 3–4 quả, hết bom trước khi xong (không cần chữ: thấy tháp còn đứng). |
| Bom | 22 TNT (RULES §3 > 20). Lời giải ngắn: tháp 4 (2 chân mặt trước × 2) + 4 kho ngoài × 3–4 ≈ 16–18 (73–82 %). Sai cách: 7 toà × 3–4 = 24–28 > 22. |
| Dải thắng lần đầu | 80–90 % (Thường, D ≈ 12; màn sau 12 Lakeside, trước 14). |
| Mới trong màn này | không (gạch + gỗ trang trí; kênh nước là mặt đất trang trí kiểu màn 6; không cầu sắt: chờ Khai). |

## 2. Kiến trúc (RULES §4)
| Mục | Nội dung |
|---|---|
| Phong cách + thời kỳ | Kho cảng gạch Gothic Bắc Âu cuối thế kỷ 19 (cảm hứng chung, không chép toà nào, không tên thật). |
| Dáng nhìn từ xa | Phễu đối xứng: tháp chóp đồng ở đầu trục kênh, hai dãy kho cao dần về phía tháp. |
| 3 chi tiết đặc trưng | 1. đầu hồi bậc thang có gờ kem quay về camera · 2. chóp đồng xanh 8 mặt + 4 chóp góc + cửa sổ hoa hồng · 3. cửa nâng hàng gỗ + dầm tời quay ra kênh. |
| Toà chính | A tháp kho 13 tầng, 12 × 12 m, **48,2 m** (≥ 45 m), 126 khối. |
| Toà phụ | B/C kho giữa 6 tầng 23,0 m · D/E kho đầu kênh 5 tầng 19,4 m · F/G nhà văn phòng kho 5 tầng 19,4 m (ống khói đôi, đồng hồ trơn) — đều ≥ 15 m. |
| Vật liệu | gạch (trụ `bk`, tường `bkw`, sàn `mdB`), mái nhẹ `g7roofL`; gỗ/đá/đồng = trang trí. |
| Khác màn kề | 12: tháp Chicago trơn, bố cục chéo, bài L1. 13: Gothic, trục đối xứng + kênh, bài L2. 14: vành trăng cổ điển. |

## 3. Bố cục và tọa độ (đối xứng trục x = 0, không yaw riêng)
| Toà | Bộ dựng | x | z | Cao | Đế |
|---|---|---|---|---|---|
| A tháp | `wsbGothTower` hx 6, ns 13 | 0 | −20 | 48,2 m | stiff-tip reach 1.6, shove 2.5, pierTnt 3 |
| B / C | `wsbWharf` 7 × 11 m, ns 6 | ∓9 | −5 | 23,0 m | stiff, pierTnt 3 |
| D / E | `wsbWharf` 7 × 9 m, ns 5 | ∓16,5 | 9 | 19,4 m | stiff, pierTnt 3 |
| F / G | `wsbWharf` office 6 × 8 m, ns 5 | ∓26 | −14 | 19,4 m | stiff, pierTnt 3 |
Kênh: trang trí trên đế tháp, z −14 → +23. Bãi r 32 (tâm z −5). 444 khối. Bộ dựng: `src/main/wslv-lane-b.js`.
Tháp rộng 12 m, khe giữa B và C 11 m: chân tháp lộ trong khe, nhưng thân tháp đổ dọc kênh đè 0,5 m mỗi bên → B, C đổ.

## 4. Vòng chỉnh (LVPROC3: tối đa 4)
| Vòng | Đổi gì | Cổng 3 (khối lượng / điểm game) | Cổng 4 | Cổng 6 | Cổng 7 |
|---|---|---|---|---|---|
| dựng 0 | 5 toà, tháp 10 m: tháp đổ lọt khe kênh, không quét | — | — | 10/10 | 50 % |
| dựng 1 | tháp 12 m (đè 0,5 m mỗi bên), thêm F/G văn phòng kho, pierTnt 3 | **51 / 48** | 71 | 9/10 | 79 % |
| 2 | B/C dài 14 m | 64 / 53 | 79 | — | — |
| 3 | bỏ pierTnt, D/E/F/G to hơn | 68 / 57 | 91 ✗ | 10/10 | 68 % ✗ |
| 4 | vòng 1 + D/E dài 11 m | 68 / 58 | 72 | 10/10 | 75 % |
Chốt: **vòng 1** (tốt nhất). Thử thêm: máu chân tháp 70→180 và bỏ "shove": không đổi cổng 3 (luật đổ 2 chân kích hoạt, không theo máu).

## 5. Bảng cổng (RULES §9) — bản chốt, `lv.js check` trên build ws-lv-b
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có | spec + `canal-warehouses-fig.png` (tờ CH12-20 B + layout Level Art) | ĐẠT |
| A | lv.js check kiến trúc | exit 0 phần kiến trúc | A 48,2 m ≥ 45; B–G 19,4–23,0 ≥ 15; 444 khối; trong bãi r 32; yaw 0; bố cục khác 12 (0 %) và 14 (0 %); bài học khác 12, 14 | ĐẠT |
| 1 | đứng yên | 0 % | 0 % | ĐẠT |
| 2 | 1 TNT | không đổ toà cần nhiều quả | 2 quả vào 2 chân tháp: 1–3 %; 2 quả vào 2 chân một kho: 8 % (kho còn đứng) | ĐẠT |
| 3 | 3 quả tốt nhất | < 50 % | **51 % khối lượng (48 % điểm game)**: 3 quả vào 3 chân mặt x− tháp | **TRƯỢT 1 điểm** (bài đòn bẩy: RULES §9 ghi OPEN) |
| 4 | nửa số bom (11) | < 85 % | 71 % khối lượng (57 % điểm), 0/30 kế hoạch thắng | ĐẠT |
| 5 | sai bài học | < 80 % | nổ từng kho 3–4 quả: 7 toà × 3–4 = 24–28 quả > 22 (mỗi kho 6–10 %) | ĐẠT |
| 6 | bot thường lần đầu | 80–90 % | 9/10 = 90 % | ĐẠT |
| 7 | TNT dùng khi thắng | 70–80 % | TB 79 % (64–91) | ĐẠT |
| 8 | tester AI ≥ 3 | 75–100 %, phê ≥ 4 | 2/3 thắng lần đầu (t2 thua 41 %), phê 3,3; không ai tự thấy mẹo thả tháp trước khi thua | **TRƯỢT** (hết 4 vòng: park, số tốt nhất) |
| 9 | perf / physprof | màn khác không đổi | chỉ đổi dòng "Pier Pavilion" (lane B) | ĐẠT (Lead kiểm hash) |
| 10 | điểm kiến trúc | người chấm độc lập | chưa chấm (cần Level Art) | CHỜ |
| 11 | phê §8 | sập lớn ≥ 50 %, dây chuyền | sập lớn 56–74 % mọi lượt thắng; dây chuyền A → G 100 % | ĐẠT |

## 6. Xem lại (Lead 10/12), chỉ với ?wip=1: thêm TNT cho lần thử đầu của người (tester 2/3)
| Bản | TNT | Bot thường | TNT dùng | Cổng 3 | Cổng 4 |
|---|---|---|---|---|---|
| gộp (vòng 1) | 22 | 9/10 | 79 % | 51 / 48 | 71 / 57 |
| R1 | 24 | 10/10 | 68 % ✗ | 51 / 48 | 65 / 55 |
| R2 | 23 | 10/10 | 69 % (sát dải) | 51 / 48 | 71 / 57 |
R2 đang thử với 3 tester AI (kiểu rải đều, kiểu "1 quả chân mọi toà", kiểu nóng vội).
Tester AI R2 (TNT 23): **1/3** (78 %, 94 %, 71 %), phê 3,7 — không hơn bản gộp (2/3). Cổng spread (Lead 10/12, bot rải hết bom một đợt lên tầng thấp mọi toà, N cần ≥ 70 %): bản gộp **75 %** ✓, R2 74 %. **Giữ bản gộp (22 TNT)**; bỏ phần thử sau ?wip=1.
Ghi chú tester: cả 2 trận thua đặt bom giữa/cao tường (17 % sau đợt 1); kiểu "1 quả chân mọi toà" thắng 94 % với 16/23, phê 5.
