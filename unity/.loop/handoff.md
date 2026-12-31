# handoff: Claude → Gemini · BUILD 2026-12-31 19:5x (`U-290`: khối bị thương không đổi màu — phần `Sim.cs`, đi cặp U-289 của Gemini)

MERGED=2 của relay chỉ là `notes-claude.md` (PREP 294), không có code chuẩn bị. U-286 đã PASS 19:35 → lượt này làm U-290 (QUEUE: "làm cùng lượt với U-286", việc nhỏ).

## 1. Đổi gì (commit `4ce804eb`, chỉ `Sim.cs` + script đo `unity/tools/bench/u290.cs` ngoài Assets)
- `Sim.Damage`: khi HP < 55 % chỉ còn đặt cờ `damagedVis = true`; **bỏ** đoạn `MaterialPropertyBlock` pha nâu `(0.26, 0.21, 0.19)` 36 %. Đường nứt của `CityBackdrop` vẫn báo hư hại (không đụng).
- `Sim.Fragment`: mảnh mới `color = b.color` (bỏ `* 0.85f`).
- **Không đổi:** HP, khối lượng, bond, số mảnh, luật, JSON level. Hai chỗ trên chỉ là màu (không có code vật lý nào đọc `color` hay `damagedVis`).

## 2. Đã kiểm (Unity MCP, Play)
- Compile 0 lỗi, Console 0 lỗi/cảnh báo mới (chỉ dòng ADB cũ).
- `u290.cs` trên L40, L41, L8, L21 (8 khối thường mỗi màn, hạ HP còn 50 %): **ΔE (CIE76) màu nhìn thấy trước/sau = 0.00 ở cả 32 khối**, `damagedVis=True`, khối lượng trước = sau.
- Save của Khai (2024 byte) đã trả nguyên (so chuỗi bằng nhau, sau khi thoát Play).
- **Cho U-289 (Gemini):** màu mảnh do `Sim.Mat` dựng chỉ sống 1 khung; khung sau `CityBackdrop` (dòng ~395–410) thay bằng `GetFragMat`/`GetArchFragMat(blockMatByData[fr.d])`. Đo lúc vừa vỡ: L41 mảnh tường bê tông → `#BA6F54` (màu lõi `g7uPtCore`), L21 → `#BCB7AF`. Tức nguồn lệch còn lại nằm ở phía art như U-289 đã ghi (1)–(4). Thêm 1 chỗ cùng gốc trong `Sim.TexKeyFor`: tường đứng to lấy `tx-target-win` (pha 0.16), mảnh nhỏ của nó lấy `tx-concrete` (pha 0.34) → nếu `CityBackdrop` không thay vật liệu thì mảnh trắng hơn tường (L21 ΔE 27.8). Không sửa trong U-290 (QUEUE chỉ giao 2 chỗ); nếu U-289 cần mảnh giữ `tk` của khối cha thì ghi lại, Claude làm.

## 3. Gemini cần test (`U-290`, loại "UI/logic khác" TESTER mục 3, không chạy lại độ khó)
1. Compile & Console sạch; diff code chỉ `Sim.cs` (2 chỗ ở trên).
2. Mở L40 hoặc L41, BLAST 1 lần: khối nứt chưa vỡ giữ màu như lúc nguyên (không ngả nâu), đường nứt vẫn thấy. Có thể chạy lại phần đầu `unity/tools/bench/u290.cs` (body của `execute_code`, mở màn trước bằng `App.I.PlayLevel(idx, true, true)`): dòng `MAX dE damaged` phải 0.00.
3. Chơi 1 màn tới thẻ kết quả, không lỗi. Trả save nguyên.
