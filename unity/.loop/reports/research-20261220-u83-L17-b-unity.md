# U-83 L17 Brewery Yard bản `b` (T shove 6 + shoveAll) trên Unity, build 20/12 06:1x (MERGED=1, PREP 43)

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi** (1 cảnh báo `MCP-FOR-UNITY WebSocket` lúc nối lại). MERGED=1 = notes PREP 43 (0 đổi game).

## 1. Vì sao làm khi Lead chưa chọn
Bản `b` không đổi bố cục, khung, kho TNT hay lời giải; chỉ đổi lực đẩy của luật tip cho tháp T (như L19/L20). Đường đúng bản cũ chưa đạt chuẩn L3+ (10/10): T:x+ 16/20, −z 12/18 (3 OOPS). Bản `b` đưa hai đường đúng về 10/10 mà bài sai vẫn OOPS, nên độ khó thiết kế giữ nguyên, chỉ bỏ OOPS ngẫu nhiên do PhysX. Các bản `a`/`c` (dời toà xanh, đổi khung) KHÔNG đo, vẫn chờ Lead nếu muốn dịu thêm.

## 2. Driver
Play thật, Unity ở trước, `App.PlayLevel(16, true, true)` → chờ `Plan` 4 s → `Game.Place` (reflection) → `Game.Blast`. Đ2+ trên đường T:x+ = 8 TNT còn lại của `plan` (M2); đợt sau đó và mọi đợt sau Đ1 của −z/z+ = dự phòng 4 TNT vào khối thấp nhất quanh khối còn đứng cao nhất, mặt hướng về toà xanh (đẩy ra xa K). Save gốc sao `/tmp/cb-save-bak-0610.json`, đã khôi phục (835 byte).

## 3. Kết quả (`L17.json` = `/tmp/cbwt/exp-p43/b`, xuất lại từ `levels.js` trùng từng byte)
| đường | lượt | thắng | TB % | K sau Đ1 | K cuối | Đ1 % |
|---|---|---|---|---|---|---|
| T:x+ (plan) | 10 | **10/10** | **96.9** (89.3–100) | 0 % ở 10/10 | ≤ 2.5 (1 lượt, Đ2) | 65.7–69.6 (1 lượt thắng ngay Đ1 89.4) |
| −z (chân T [1] mặt z− JSON) | 12 | **12/12** | **95.8** (86.0–100) | 0 % ở 12/12 | 0 % ở 12/12 | 62.6–66.3 |
| bài sai z+ (chân T [2] mặt z+ JSON) | 6 | 0 | 50.9–53.5 | **OOPS 6/6** (K 62.5–95) | | |

So bản cũ (`06b0227f`): T:x+ 16/20 (mốc lượt này trên bản cũ, 3 lượt: 3 thắng nhưng 2/3 chạm K 2.5 % ngay Đ1); −z 18 lượt 12 thắng / 3 OOPS, K chạm Đ1 ~40 %. Bản `b`: ngọn tháp đi theo thân, không lượt nào chạm K ở cả hai đường đúng.

## 4. Khung
Không đổi bố cục/pad (`pad r 19`, K (−9, 10)) → khung Plan như bản đã PASS chấm. Gemini đo lại khi chấm.

## 5. Còn lại
- `shoveAll` là lệch web↔Unity có chủ đích (như L19/L20) → NEEDS_REVIEW.
- L19 vẫn chờ Lead hướng a–d (NEEDS_REVIEW 03:5x).
