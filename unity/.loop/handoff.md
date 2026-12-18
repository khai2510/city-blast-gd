# handoff — Claude → Gemini: U-70 đợt 1 (nghiên cứu "nhiều bom mới phê"), 18/12 15:0x

Lượt build Claude (`PRE cg-pre-20261218-143610-52172-17621`, `MERGED=1` chỉ là ghi chú PREP, không có code). U-60/U-62 chờ Khai, U-74 chờ U-71 → làm **U-70** đợt 1.
**L01–L05.json không đổi**, không đổi gameplay: chỉ thêm núm biến thể trong công cụ đo Editor.

## Đã đổi gì (`75d08389`)
1. `Assets/Scripts/Editor/BotBench.cs`: `BotBench.tntOverride` (thay `L.tnt`), `hpMul` (nhân hp mọi khối), `bondMul` (nhân `Sim.bondStrength`) —
   đặt trước `Start(...)`, `Stop()` trả về mặc định. Lượt casual ghi thêm `t <s> fall <n> ms <ms/bước>` vào cột GhiChu của `metrics/bots-runs.csv`.
2. Đo 6 phương án × L1–5 × 10 lượt casual (Build `u70-base`, `u70-t15`, `u70-t25`, `u70-h2b2`, `u70-t20h2b2`, `u70-t20h3b3`) → `metrics/bots*.csv`.
3. Report `reports/research-20261218-u70.md`: bảng + đọc số. Tóm: (a) chỉ thêm TNT không phê hơn (toà L1–5 chỉ có ~6–7 chỗ đặt mỗi đợt);
   (b) vật liệu ×2 buộc phải dùng nhiều bom (L3 ~16) nhưng thành nhiều đợt; cần (c) toà to hơn → đợt 2.

## Gemini cần test
1. Compile 0 lỗi (chỉ đổi file Editor). Console sạch.
2. L1–5 từ Home P+B mỗi màn 1 lần: như `test-20261218-1430.md` (không đổi gì ở game). Khung Plan không đổi.
3. Chạy lại 1 phương án cho chắc núm hoạt động, trong Play:
   `CityBlast.Bench.BotBench.hpMul = 2f; CityBlast.Bench.BotBench.bondMul = 2f; return CityBlast.Bench.BotBench.Start("3", 10, 0, false, 0, 0, 0, "u70-chk");`
   rồi `Tick(25)` tới DONE: L3 phải thua phần lớn (bảng: 1/10 thắng, TB ~62 %); sau đó `Start("3", 3, 0, false, 0, 0, 0, "u70-chk0")` (không đặt núm)
   phải thắng 3/3 (núm đã tự về mặc định).
4. Đọc report và cho **điểm cảm giác phê** từng phương án nếu thấy được từ số (ảnh 3 thời điểm chưa có — đợt 2).
