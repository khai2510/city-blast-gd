# U-83 L17 đường −z: nguồn chạm toà xanh trên Unity, build 20/12 05:4x (MERGED=2, PREP 42)

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi** (1 cảnh báo `MCP-FOR-UNITY WebSocket` lúc nối lại). MERGED=2 chỉ là notes PREP 42 (0 đổi game). Lượt này **0 đổi game**: chỉ đo.
L19: Lead chưa chọn hướng (NEEDS_REVIEW 03:5x) → không đụng (theo kế hoạch PREP 42).

## 1. Driver
Play thật, Unity ở trước, `App.PlayLevel(16, true, true)` → chờ `Plan` 3 s → `Game.Place` (reflection) → `Game.Blast`.
- Đ1: 4 TNT chân T i 1 (JSON (−7.55, −6.05)) mặt z−, y 1.61 (đổ tháp về phía M2, xa toà xanh K z 8.3–11.7).
- Đ2+: dự phòng 4 TNT vào khối thấp nhất của toà (M1/M2/T) còn đứng cao nhất, mặt z−. Yếu hơn người chơi (dồn 1 khối, +1–3 %/đợt).
- Nguồn chạm K: mỗi khung, khối K (không anchor) vừa chết hoặc dời > 0.9 m → ghi khối không-K còn sống gần nhất (khoảng cách collider), spawn y, vận tốc.
- Save gốc 835 byte chép `/tmp/cb-save-bak-0545.json`, đã khôi phục (835 byte).

## 2. Kết quả (12 lượt, bản chốt `06b0227f`)
| # | Kết quả | Đợt | % cuối | K % | Ghi chú |
|---|---|---|---|---|---|
| 0 | **OOPS** | 1 | 60.7 | **85.0** | 4 khối K (y 9–12) trúng lúc t 5.1 s sau BLAST; mảnh T tầng cao (spawn y 22.3) rơi tới |
| 1 | WIN | 5 | 97.9 | 0 | |
| 2 | WIN | 2 | 89.4 | 0 | |
| 3 | WIN | 4 | 100 | 2.5 | Đ1 chạm 1 khối K (y 1.3) t 4.1 s, mảnh T spawn y 17.3 |
| 4 | WIN | 4 | 90.3 | 0 | |
| 5 | WIN | 6 | 91.8 | 5.0 | Đ1 2.5 % (bkw T spawn y 22.3, v 12.6); Đ5 thêm 1 khối (mảnh M2) |
| 6 | LOSE (hết TNT) | 6 | 66.1 | 0 | driver dự phòng yếu |
| 7 | WIN | 5 | 98.4 | 0 | |
| 8 | WIN | 3 | 94.5 | 2.5 | Đ1 deck T `a1mdB` spawn y 24.8 |
| 9 | WIN | 5 | 100 | 0 | |
| 10 | LOSE (hết TNT) | 6 | 67.4 | 0 | driver dự phòng yếu |
| 11 | WIN | 5 | 98.6 | 2.5 | Đ2 chạm (bkw T đã nằm, v 0) |

- **9/12 thắng** TB 95.6 % (89.4–100), **1/12 OOPS** (85 %, Đ1), 2 thua hết TNT do driver (K 0, không phải lỗi màn).
- Đ1 đường −z: 51.5–60.8 % (lượt trước 63.5–64.2 %).
- **K bị chạm ngay Đ1 ở 5/12 lượt** (2.5–5 %, 1 lượt 85 %). Nguồn luôn là **khối tầng cao của tháp T** (spawn y 17–25 m: `bk`, `bkw`, deck `a1mdB`), tới K sau 4–5 s, tức là ngọn tháp gãy rời rồi văng/lăn về +z khi thân đổ −z. Không khối M1/M2 nào chạm K ở Đ1.
- Khoảng cách collider lúc phát hiện 4–10 m: khối chạm đã vỡ (chết) trước khung ghi, nên khối gần nhất còn sống là mảnh cùng ngọn tháp. Đọc là "ngọn T", không phải số đo chính xác từng khối.
- Gộp với lượt 05:1x (6 lượt: 3 thắng, 2 OOPS, 1 chưa xong): **đường −z 18 lượt: 12 thắng, 3 OOPS (17 %)**.

## 3. Kết luận / đề xuất cho Lead
- Đường −z vẫn là lời giải phụ có rủi ro: OOPS ~1/6, và chạm nhẹ K ở ~40 % lượt. Nguồn là ngọn tháp T 30 m gãy giữa chừng, không phải toà M.
- Khớp với Curve Review Gemini (`curve-review-20261220-L16-20.md` §3.2): L17 (bậc N) đang gắt. Nếu Lead muốn L17 dịu: (1) dời K (−9, 10) → (−10, 12) để ngọn gãy không tới (cần đo lại khung Plan y dưới); hoặc (2) `shove` T 2.5 → 4–6 + `shoveAll` như L19/L20 để ngọn đi theo thân. Chưa sửa vì L17 đã PASS chấm và đổi concept cần Lead.
- Lượt build kế: chờ Lead chọn L19 (NEEDS_REVIEW 03:5x) và L17 (dịu hay giữ).
