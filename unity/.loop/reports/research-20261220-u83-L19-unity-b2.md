# U-83 L19 Granary Wharf trên Unity: build 20/12 03:1x–03:5x (MERGED=4, PREP 38/39), lượt thứ 2

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi** (1 cảnh báo `MCP-FOR-UNITY WebSocket` lúc nối lại; 1 dòng `[Worker0] Import Error Code:(4)` lúc refresh JSON, không lặp lại). 0 đổi C#.

## 1. Driver
P+B Play thật, Phone 1080×1920 (camera 1080×1920), Unity ở trước: `App.PlayLevel(18, true, true)` → chờ `Plan` 2 s → `Game.PlacePlan()` (4 TNT T:x+ [1]) → `netOn = true` → `Game.Blast()` → chờ `Done` / sang đợt 2.
Chẩn đoán OOPS: khối K đầu tiên bị hỏng (chết / dời > 0.9 m), thời điểm, và khối không-K gần nhất tính theo **khoảng cách collider** (`ClosestPoint`), không phải tâm.
Save gốc 835 byte chép `/tmp/cb-save-bak-0315.json`, đã khôi phục khớp 100 %.

## 2. Kết quả (tất cả có Net, Đ1)
| Bản | Lượt | Thắng | OOPS (K) | Nguồn đập K |
|---|---|---|---|---|
| PREP 38 (kho ns 2, K z 8.5, T shove 4) | 10 | **2/10** | 7 (6.5–67.7 %) + 1 sang Đ2 (73.8 %) | (driver chưa đo) K sụt dy ≈ −2 |
| `s6all` (T shove 6 + `shoveAll`, K z 8.5) | 16 | **10/16** | 6 (12.9–80.6 %) | tường tầng 2 mặt z+ của kho W1 (khối 70) đổ ngang lối ~5.8 m vào K; mảnh T |
| **`s6allk10` (như trên + K z 10, lối ~7.3 m)** — chốt | 20 | **17/20** | 3 (19.4, 32.3, 64.5 %) | khối deck T (33, 39) và mảnh gạch rơi vào K **tầng 2–3 (y 4–7)**, trên rào Net 2.4 m |

- `s6allk10` thắng: TB 99.5 %, K 0 % ×14, 3.2 % ×3.
- Khung Plan mở màn (bounds renderer, mọi khối không neo): x **0.224–0.836**, y **0.181–0.782**; K x 0.224–0.475 y 0.181–0.360. Đạt. Ảnh `mac-shots/u83-L19/L19-s6allk10-plan.png`.
- Web (bản xuất lại từ `levels.js`, trùng từng byte với `/tmp/cbwt/exp-p39/s6allk10/L19.json`): plan 98 %.

## 3. Kết luận
- Đã commit `s6allk10` (`f6100b14`): tốt hơn hẳn bản đang ở ws-unity (2/10) nhưng **chưa đạt 10/10**. Hai lượt build không đạt → **NEEDS_REVIEW concept L19** (theo kế hoạch PREP 38/39).
- Gốc vấn đề: tháp T 40 m đổ dọc dãy kho, các khối deck của T và gạch kho giòn văng ngang (z+) 10–13 m và rơi **cao** vào K. Net chỉ chặn thấp (2.4 m), nên bài "Net cứu trường" không đúng trên PhysX. Web tất định không tái hiện.
- Hướng đề xuất cho Lead (chọn 1): (a) đổi bài Net: K thấp 1–2 tầng (keep6 floors 3 → 2) để mảnh cao bay qua đầu; (b) T thấp hơn (hs 33 → ~25) để đầu tháp không vượt quá kho; (c) K ra z 11.5–12 (cần đo lại khung, y dưới đang 0.181 nên còn chỗ); (d) bỏ `brittle` kho. Mỗi bản ≥ 10 lượt có Net.
