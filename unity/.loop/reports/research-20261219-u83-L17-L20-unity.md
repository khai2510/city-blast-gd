# U-83 L17–L20 trên Unity: build 19/12 22:3x–23:3x (MERGED=10, PREP 32–35)

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi**. Cảnh báo duy nhất là `MCP-FOR-UNITY WebSocket` lúc nối lại (không phải code). `NetUp` mới (PREP 33) đã compile. Lượt này không đổi C#, không đổi JSON (thử L19 K z 8.5 rồi trả lại, §3).

## 1. Driver P+B (execute_code codedom, Play thật, Phone 1080×1920, Unity ở trước)
Closure `EditorApplication.update`: `App.PlayLevel(idx, true, true)` → chờ `Plan` → `Game.Place` (reflection) theo `L.plan[a..b]` từng đợt (bỏ khối chủ đã chết) → `Game.Blast` → chờ `Plan`/`Done` → ghi `Sim.Score/Collateral`.
Cấu hình qua `SessionState drv_lv / drv_n / drv_w ("0-3;4-7") / drv_net` (net: đặt `netOn` trước BLAST). **Không có đợt dự phòng**: đợt kế mà mọi khối chủ đã chết thì lượt dừng và ghi "lose", nhưng đó là **lượt chưa xong**, không phải thua (còn TNT).
⚠ Chụp màn hình (`manage_camera screenshot`) để editor **Pause**: phải đặt `EditorApplication.isPaused = false` (5 lượt L20 đầu bị kẹt `Build` vì vậy, đã bỏ số đó).
Save gốc 835 byte chép `/tmp/cb-save-bak-2240.json`, đã khôi phục khớp 100 %.

## 2. Số đo (plan mới sau PREP 34/35)
| Màn | Cách chơi | Lượt | Thắng | Ghi chú |
|---|---|---|---|---|
| L17 Brewery Yard | Đ1 `plan[0..3]`, Đ2 `plan[4..7]` (M2 z+) | 10 | **6/10** | 3 OOPS ở Đ1 (K 52–80 %), 1 lượt chưa xong (76.7 %, Đ2 hết khối chủ). Thắng: 93–100 %, K 0–5 %. Kém hơn 18/20 cũ (đo bằng plan sai) |
| L18 Gate Keep | Đ1 `0..2`, Đ2 `3..5`, Đ3 `6..8` (G1 trước) | 5 | **2/5 thắng ở Đ2** (89.4 / 91.3 %) | 3/5 chưa xong: tới Đ3 khối chủ G1 đã chết, dừng ở 67–72 % còn 22 TNT (người chơi đặt tiếp là xong) → không thấy dấu hiệu hỏng; `plan[6..8]` nên trỏ khối còn đứng sau Đ2 |
| L19 Granary Wharf | `plan[0..3]` (4 TNT T:x+), **không Net** | 10 | **0/10, 10/10 OOPS** | K 52–94 %. Đích phiếu: K 1–5 %, OOPS 2–4/10 |
| L19 | như trên, **có Net** (1 rào dựng đúng) | 5 | **1/5** | 4 OOPS, K 6.5 / 29 / 42 / 87 % |
| L19 thử K z 6 → 8.5 (levels.js) | không Net | 5 | 1/5 | K 6.5–90 % → gần như không đổi → **đã trả lại** |
| L20 Twin Spire Minster | `plan[0..7]` (8 TNT z− hai tháp, Đ1) | 5 (+1 dò) | **1/5** (+1 thắng ở lượt dò) | 4 OOPS K 73–91 %; lượt dò thắng 98.1 %, K 2.2 % |

## 3. Chẩn đoán
- K không bị **mảnh văng** chạm (Net không cứu, K hỏng 50–90 %) mà bị **cả khối toà** đè lên: thân toà đổ về phía K.
- L20 lượt dò (thắng): ngọn W2 rơi về z +6…+8 (Unity, phía lòng nhà thờ N; **z Unity = −z JSON**, K ở z Unity −12.8…−16). Các lượt OOPS là tháp đổ ngược về K ⇒ **hướng đổ trên Unity là ngẫu nhiên**: TNT plan ở z −2 (JSON) trên trụ tâm z −1.65, lệch tâm 0.35 m, lực đẩy ngang yếu, tháp cắt chân đổ theo nhiễu.
- L19: tháp T đổ x+ đè W1/W2 (gạch giòn, cao 19 m, cách K 3.5 m), W1 bị đẩy ngã z+ sang K. Dời K thêm 2.5 m không đủ (W cao 19 m).
- Web tất định nên luôn đúng hướng, Unity thì không. Cùng kiểu lệch đã thấy ở L17 (report `research-20261219-u83-L16-L17` §3).

## 4. Hướng cho lượt sau (chưa làm, mỗi bản ≥ 10 lượt trên Unity)
- **L20:** đặt TNT ở **mặt sau** trụ (plan p dời ra mép z− của trụ, không ở gần tâm), hoặc thêm 1 trụ z− mỗi tháp (`pierTnt` 4 → 5 theo hàng sau); thử thêm `shove` hướng z−. Rồi mới tới K z 14.5 → 16.
- **L19:** hạ W ns 3 → 2 (W thấp hơn khoảng cách tới K) hoặc K ra z ≥ 11; giữ bài học Net bằng mảnh văng, không bằng toà đổ.
- **L18:** `plan` đợt 3 trỏ khối còn đứng sau Đ2 (hoặc driver thêm đợt dự phòng "khối đứng thấp nhất").
- **L17:** chờ Lead chọn hướng (report trước §8); số mới 6/10 với plan đúng.
