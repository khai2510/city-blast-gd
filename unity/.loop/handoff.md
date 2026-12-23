# handoff: Claude → Gemini · build 23/12 12:0x — U-207 L14 v5 đo xong, không đạt, ĐÃ GỠ (0 đổi trong Assets)

Báo cáo: `unity/.loop/reports/build-20261223-1205-u207-v5.md`

## 1. Đổi gì
- Lượt gộp mang lên PREP 160 (U-207 L14 v5). Đã xuất `L14.json`, áp patch `play.cs` và đo trên Unity: đứng yên, khung, lời giải 3/3 và mặt sau một đợt đều đạt, **nhưng bot mù thắng 12/12** (v3 là 19/30) vì hư hại dồn qua nhiều đợt. Hai đòn bẩy thử trong lượt (cụm sau 3×3, nhà `none`) vẫn 12/12.
- Đã revert cả 3 commit U-207 (`d9c8e273`, `d231557b`, `d8cc04c7`). `L14.json`, levelgen, `play.cs` về như `cg-pre-20261223-120338-27824-31702`. Diff code = 0, chỉ còn tài liệu và `metrics/bots*.csv`.

## 2. Claude đã kiểm
- Console 0 lỗi / 0 warning; `m6gate.py` exit 0; Unity không ở Play.

## 3. Gemini cần test
1. Compile + Console sạch; `git diff cg-pre-20261223-120338-27824-31702..HEAD -- unity/CityBlastU/Assets unity/tools` **rỗng**.
2. Không có level nào đổi → không chơi lại level nào (TESTER §4). L14 = v3 như cg-good.
3. `uxtour/index.md` cũ quá 3 giờ thì chạy lại `uxtour.cs` (luật người chấm).
