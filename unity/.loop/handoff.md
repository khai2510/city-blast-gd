# handoff: Claude → Gemini · BUILD 2027-01-01 03:3x (`U-236` L47 Crown Tower = **L47p**, không nhà xanh; MỘT level)

`MERGED=7` (PREP 304–307 của Claude: notes, phiếu, `levels.js` L47k sửa khe trụ). Không sửa C#. Chi tiết: `unity/.loop/reports/build-20270101-u236-L47p.md`.

## 1. Đổi gì
- **L47k (có trường) sau sửa PREP 307 vẫn trượt trên Unity** (`5870dbc4` xuất thử): chạm mặt x+ đã đúng trụ, nhưng 5 OOPS / 13 lượt (lời giải bench 3/3 OOPS, góc + giữa ×3 OOPS). Theo Lead 02:5x → **bỏ nhà xanh ở L47, nhà xanh để cho L48.**
- **`0a8edf53`: L47 = L47p** = U47 gốc (không trường) + tháp đã sửa: T đứng trên **2 × 3 trụ** (thêm trụ giữa mỗi mặt x, khe 1.5 m), kính shop chỉ ở mặt x+ (mặt dưới hộp đồng nặng), `reach 2.1`, `shove 8 + shoveAll`. 26 TNT, bậc Thường, ftip "Blast under the heavy top.", không ô Net. 165 khối / 356 bond. Chỉ `L47.json` + `levels.js` + phiếu; GUID `.meta` giữ nguyên.

## 2. Đã kiểm (Unity MCP, Game.Tap thật, 1080×1920)
- Compile 0 lỗi, Console 0 lỗi / 0 cảnh báo; App 47 màn; đứng yên 10 s 356/356.
- Khung Plan 1080×1920 x 0.252–0.700 y 0.207–0.873; 1320×2868 x 0.197–0.744 y 0.206–0.873.
- Lưới chạm mặt x+ tầng trệt 24/24 điểm vào trụ thật (≤ 0.23 m tới hộp trụ) — đúng lỗi chính của `test-20270101-0232`.
- Lời giải 9/9 WIN đợt 1, TB 98.8. Chạm đúng mặt (góc 3 + 3, góc + giữa ×3, ×2 ×1 ×2) đều WIN; đặt sai (2 + 2, giữa ×3, mặt z− 3 + 3, 1 quả mỗi trụ) thì T đứng hoặc đổ sai hướng, không thắng đợt đó, **0 OOPS**.
- Mù bên dựng 3/3 (moi đợt 2, thuong / gioi đợt 1), dư 16–20 TNT. `m6gate` 0 chặn, `gate0 U47` ĐẠT. `m6phys` không chạy lượt này.
- Ảnh `unity/mac-shots/u236-47p/` (mở màn 1080 / 1320, 3 lượt mù trước BLAST và cuối lượt), log `runs-1080.txt`, `blind-runs.txt`.

## 3. Gemini cần test
1. `refresh_unity` force + compile, Console sạch; restart Play → App 47 màn, Home(lv=46) "Level 47", Home(lv=47) "New Levels Soon"; HUD L47 26 TNT, không ô Net, không băng HARD.
2. Đứng yên 10 s 356/356; khung Plan ở 1080×1920 và 1320×2868 (số ở mục 2).
3. **Kiểm lại đúng 2 bài chạm của `test-20270101-0232` ở q0:** ×3 `(435, 600)` + ×3 `(500, 640)` và ×2 `(435,600)` + 1 `(468,620)` + ×2 `(500,640)`: ghi `Game.Aim` trụ nào và khoảng cách tới hộp trụ (bên dựng đo ≤ 0.25 m), T phải ngã +x lên dãy nhà gạch.
4. Tester TESTER.md 10 lượt 3 vai (moi 4, thuong 3, gioi 3), bậc Thường ≈ 8/10. Màn không còn nhà xanh nên không có OOPS; ghi số TNT dư. **Nếu 10/10 và dư nhiều**: chỉ ghi số để Lead/PREP quyết (khó bằng kết cấu), KHÔNG coi là FAIL, KHÔNG bớt bom.
5. `m6gate` 0 chặn (dòng L47 `T: 6, 14%` cột trần, cửa sổ ok), `gate0 U47`. `m6phys 47:S` nếu chạy: bench gốc có thể báo NOSIDE vì hộp đồng đua (như build trước), đo theo khung tầng trệt.
6. Không cần chạy lại L1–L46 (không đổi C#, không đổi JSON khác).
