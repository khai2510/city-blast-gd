# U-83 L17 bài sai / đường −z và L18 đợt dự phòng trên Unity: build 20/12 04:47–05:15 (MERGED=4, PREP 41)

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi** (1 cảnh báo `MCP-FOR-UNITY WebSocket` lúc nối lại). Lượt này **0 đổi game** (không C#, không JSON): chỉ đo.

## 1. Driver
Play thật, Unity ở trước, `App.PlayLevel(idx, true, true)` → chờ `Plan` 2.5 s → `Game.Place` (reflection) → `Game.Blast` → chờ `Done` / đợt kế. Không có toà xanh trúng thì `coll` = 0.
Đợt dự phòng (khi `plan` hết hoặc khối chủ đã chết): 4 TNT vào khối **thấp nhất** của toà (bid) còn đứng **cao nhất**, mặt quay ra xa toà xanh (L17) / xa tâm toà (L18).
Save gốc 835 byte chép `/tmp/cb-save-bak-0505.json`, đã khôi phục (835 byte).

## 2. L17 Brewery Yard (bản chốt `06b0227f`, K (−9, 10) web)
| Bài | Đợt 1 | Lượt | Kết quả | Ghi chú |
|---|---|---|---|---|
| **Sai z+**: 4 TNT chân T (−7.55, 2.05) mặt z+ (về K) | 4 TNT | 6 | **6/6 OOPS ngay Đ1** | pct 53.1–54.0 %, K **60–77.5 %**: tháp đổ thẳng vào toà xanh |
| **Đường −z** (xoay): 4 TNT chân T (−7.55, −6.05) mặt z− (về M2) | 4 TNT | 6 | **3 thắng** (93.2 / 98.8 / 99.3 %, K 0–2.5), **2 OOPS**, 1 chưa xong | Đ1 63.5–64.2 % (≈ bài đúng x+ 63–69 %) |

- Đường −z OOPS (#7, #9): **K đã 5.0 % sau Đ1** (vừa chạm ngưỡng `keepMax` 5 %, nên vẫn sang đợt 2), rồi Đ2 (8 TNT M2 theo `plan`) đẩy lên 72.5 % / 7.5 %. Tức là ở đường −z có lượt đã chạm K ngay Đ1 (chưa đo được khối nào: driver lượt này không ghi nguồn).
- Lượt chưa xong (#11) và các lượt thắng ở đợt 5: T đổ −z đè chết M2 nên `plan[4..]` không còn chủ; driver dự phòng dồn 4 TNT/đợt vào **cùng một khối** `bk` y 2.3 của M1 (+2 %/đợt) → yếu hơn người chơi thật. Không phải lỗi màn.
- Kết luận: bài sai z+ bị phạt rõ (OOPS 100 %, web `check` "wrong" không OOPS → Unity gắt hơn web). Đường −z là lời giải phụ hợp lệ nhưng **2/6 OOPS** → rủi ro toà xanh, cần Lead xem có chấp nhận (màn Khó, người chơi có thể xoay đúng hướng −z).

## 3. L18 Gate Keep (layer7 `g7uGkPier` n 2)
`plan`: Đ1 `0..2`, Đ2 `3..5` (chân T i 7, cần 2 BLAST), Đ3 `6..8` (G1), Đ4+ dự phòng.

| Lượt | Kết quả | Đợt | Chuỗi % |
|---|---|---|---|
| 6 | **6/6 WIN**, K 0 | 2–5 | Đ1 0.6 % (layer7 ăn đợt đầu, đúng ý) → Đ2 64–69 % hoặc thắng ngay (91.5–92.1 %, 3 lượt) → Đ3 thắng (98.8–99.5 %) |

- TB thắng **94.3 %** (91.5–99.5). 1 lượt cần đợt dự phòng 2 lần (G2 còn đứng cao 19.5 m) rồi thắng 92.0 % ở Đ5.
- Báo cáo trước (`research-20261219-u83-L17-L20-unity.md`): 2/5 thắng, 3/5 "chưa xong" vì Đ3 hết khối chủ. Có đợt dự phòng thì **6/6** → xác nhận màn xong được với số TNT có (28), không cần sửa `plan`/màn.

## 4. Việc kế
- L17 đường −z: đo nguồn chạm K (khoảng cách collider như L19 b2) ≥ 10 lượt; nếu do mẩu tháp lăn về K thì cân nhắc K (−9, 10) → (−10, 11) hoặc chấp nhận (Lead).
- L19: vẫn chờ Lead chọn concept (NEEDS_REVIEW 03:5x).
