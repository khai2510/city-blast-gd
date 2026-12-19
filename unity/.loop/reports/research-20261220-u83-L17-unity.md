# U-83 L17 Brewery Yard (concept (2), tháp 30 m) trên Unity: build 19/12 23:3x – 20/12 00:4x (MERGED=5, PREP 36)

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi / 0 cảnh báo**. Lượt này 0 đổi C#. Đổi duy nhất: `levels.js` L17 (toà xanh K, bãi) + `L17.json` xuất lại.

## 1. Driver
Như `research-20261219-u83-L17-L20-unity.md` §1 (P+B, `App.PlayLevel(16, true, true)` → `Game.Place` theo `L.plan` → `Game.Blast`), Unity ở trước, Play thật, Phone 1080×1920.
Đ1 = `plan[0..3]` (4 TNT T:x+ [1]), Đ2 = `plan[4..11]` (8 TNT quanh M2, bỏ khối chủ đã chết). **Không có đợt 3**: "quá plan" = driver hết lời giải, chưa phải thua (còn 12–20 TNT, màn cho nhiều đợt).
Save gốc 835 byte chép `/tmp/cb-save-bak-2330.json`, đã khôi phục khớp 100 %.

## 2. Số đo (20 lượt mỗi bản)
| Bản | Thắng | OOPS | Quá plan | TB lượt thắng | K | Đ1 |
|---|---|---|---|---|---|---|
| PREP 36: T 30 m, K (−8, 9), r 18 | 16/20 | **2** (Đ1, K 7.5 % / 67.5 %) | 2 (71.5 / 72.2 %) | 97.0 | 0–2.5 % (thắng) | 67 % TB; 6/20 thắng ngay Đ1 |
| T ns 4 (25 m), K (−8, 9) | 6/10 (dừng ở 10) | 0 | 4/10 (59–66 % sau Đ2) | 93.9 | 0–2.5 % | **~46 %** (tháp nhẹ không phá M1) |
| ↳ thêm đợt dự phòng 4 TNT vào chân thứ cao nhất | 5/7 | 0 | 2 lượt kẹt 72 % (mẩu y 9.8 m không vỡ với 2 TNT/đợt) | | | |
| **Chốt: T 30 m, K (−9, 10), r 19** | **16/20** | **0** | 4 (63.9–71.0 %, còn 12–20 TNT) | **94.1** (87.0–99.5) | **0.0 % ở 20/20** | 63–69 %; 9/20 thắng ngay Đ1 |

- T ns 4 bỏ: Đ1 yếu (46 % so với 67 %), mẩu M1 còn đứng → kém phê, không thắng thêm.
- Web (bản chốt): `check.js` 0 fail (pad far 19.1 → cần r 19), plan 61.9 → 86.9; `spread.js` 20: **TB 93.0, min 86, 20/20 ≥ 85**. Bản cũ: TB 92.4 min 85.2.
- Khung Plan mở màn (bản chốt, Phone 1080×1920): mọi khối x **0.086–0.866**, y **0.252–0.720**; toà xanh x 0.086–0.326 y 0.289–0.489. Đạt. Ảnh `mac-shots/u83-L17/L17-k910-plan.png`.

## 3. Còn lại
- 4/20 lượt quá plan ở 64–71 %: sau Đ2 mọi khối chủ M2 trong plan đã chết (2 lượt "nohost") hoặc Đ2 chỉ đặt được 4 TNT; phần còn đứng có lẽ là M1 hoặc mẩu T. Người chơi còn 12–20 TNT và đợt 3, nên không coi là thua; cần tester thật (Gemini `U-45`) xác nhận đặt tiếp là xong.
- **Chưa đo**: bài sai 4 TNT T:z+ (OOPS?) và đường −z (xoay) trên Unity. Dời K 1.4 m có thể làm bài sai bớt OOPS (web `check` "wrong" 12 TNT 27.7 %, không OOPS).
- Skin T (mái đồng xanh) vẫn ăn nhánh skin chung: ảnh cho thấy mái nâu → việc art Gemini (notes PREP 36).
