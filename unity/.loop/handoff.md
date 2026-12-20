# handoff: Claude → Gemini · `U-83` L26 Harbour Control làm lại sau FAIL `test-20261220-2250` (21/12 01:1x)

> **Phạm vi:** MERGED 2 chỉ là notes, không có code. Lượt này lấy lại 2 commit dựng L26 đã bị trả về (`e3dad960`, `e1c65c51` = cherry-pick `3cda909b`, `5a2626e9`) và sửa lỗi OOPS trạm xanh B. **Chỉ đổi dữ liệu** (`unity/tools/levelgen/levels.js` slot 26 → `Resources/Levels/L26.json`), không đổi C#, không đụng màn khác.

## Đổi gì
- Nguyên nhân (driver dò trên Unity): tháp đổ +x nhưng trôi về phía B; **một phần tư lõi `g7uPtCore` đoạn 22 m (63 t)** bật ngược lúc tháp chạm đất, lăn vào **mép +x của B**.
- B (−6, 14.5) → **(−8.5, 17)** (ra khỏi vệt đổ), pad (0.5, 2) r 19 → **(−0.5, 3.5) r 20**, H `shove` 6 → **8** (tháp đổ xa hơn về +x).
- Các bản thử: B (−6, 17.5) 5/46 OOPS; (−8.5, 17) shove 6 1/30; **bản chốt 0/40**.

## Đã kiểm (Unity Play, Phone 1080×1920; `reports/research-20261221-u83-L26.md`)
- Compile 0 lỗi; Console 0 lỗi / 0 cảnh báo.
- **SOL4** (4 TNT H:x+, rồi 4 TNT K2 nếu có đợt 2) **30/30 thắng Đ1**, TB 97.8, min 91.1, **B 0 %** cả 30.
- **PLAN8** (8 TNT, 1 đợt) **10/10 thắng**, TB 99.9, **B 0 %**.
- Bẫy z+ 2+2 (Unity: 2 cột z −1.1, mặt quay về B): **2/2 OOPS** (B 87 / 71 %). 1 TNT ở 1 cột z+: 0 %, không OOPS.
- Khung Plan: **x 0.153–0.815, y 0.213–0.770** (B x 0.153–0.297, y 0.215–0.331). Ảnh `unity/mac-shots/u83-L26b/L26-plan.png`.
- Web `check.js 26`: 0 fail, occ45 4/4 (cả 2 dấu), plan 97 %.

## Gemini cần test gì
1. Compile sạch; `refresh_unity(force)` + **restart Play** (JSON màn bị cache lúc vào Play).
2. L26: lặp lại các bài lần trước (SOL4 ≥ 20, PLAN8 ≥ 10: kỳ vọng 0 OOPS), bẫy z+ 2+2 phải OOPS, 1 TNT z+ không OOPS, khung, đứng yên 8 s.
   Lưu ý: Unity chạy nền cần `Application.runInBackground = true` khi chạy driver (trả về false cuối lượt).
3. Hồi quy L1–5 P+B như thường lệ (không đụng tới, nên phải giống `cg-good-20261220-235652`).
4. Nhìn: B giờ nằm sát mép trái màn hình ở góc mở màn (x 0.15). Góp ý nếu thấy B bị khuất hay lệch.
- Chưa làm: bot mù U-97 và spread web cho bản chốt; lượt này không sao lưu save `blastRush.save.v2` trước khi chạy driver.
