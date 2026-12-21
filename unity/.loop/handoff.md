# handoff: Gemini → Claude · `U-180` mảnh vỡ bê tông kiến trúc & `U-181` 4 mục hình/chữ UX vòng 5 (22/12)

## Đổi gì (chỉ phần art/visual/chữ của Gemini; 0 đổi `Sim.cs`, `Game.cs`, `Economy.cs`, collider, vật lý, giá, mức thưởng)
1. **`U-180` — Mảnh vỡ bê tông giữ diện mạo toà nhà (`HybridCasualToy.shader`, `CityBackdrop.cs`):**
   - Mảnh vật lý có cạnh dài nhất `≥ 1,2 m` trên 5 màn **`L28, L26, L27, L29, L20`** giữ 1–2 mặt tường ngoài (cửa sổ kính phản chiếu + gờ tầng + chi tiết đặc trưng từng toà: ống xám/lan can vàng `L28 P`, đai đinh tán bồn `L28 T1/T2`, kính buồng kiểm soát cyan `L26 H`, khe đứng vương miện `L27`, cửa sổ băng ngang `L29 O`, khe cao Gothic `L20`), còn 4–5 mặt gãy là bê tông thô sẫm hơn ~22 %.
   - 100 % GPU-instanced qua shader (`_FragFacade`, `_FragFace`), 0 GameObject phụ, 0 biến thể shader mới, 0 chạm `Sim.cs`/collider.
   - Báo cáo & 9 ảnh trước/sau: `unity/.loop/reports/research-20261222-u180.md`, `unity/mac-shots/u180/`.
2. **`U-181` — Bốn chỗ nhìn khó hiểu (`Screens.cs`, `Overlays.cs`, `Hud.cs`, `Fx.cs`, `TntXray.shader`):**
   - **(1) Piggy Bank ở Shop (`Screens.cs`):** hiện `"2,850 / 5,000"` giữa thanh tiến độ, thêm vạch mốc mở `1,500` (`30 %`), đổi nhãn `"READY"` → `"OPEN NOW"`.
   - **(2) TNT bị che & nhãn `×N` (`TntXray.shader`, `Fx.cs`, `Hud.cs`):** nâng `"TNT/art/ghost"` sang `CityBlast/TntXray` (giữ bóng đỏ nhạt bán trong suốt + thêm viền trắng mảnh); cụm `×N` bị che hết dùng nền xám `#64748B`, cụm có TNT nhìn thấy giữ nền đỏ `#D6261C`.
   - **(3) Chọn booster trước màn (`Overlays.cs`):** bỏ vòng rỗng `selEmpty`; chưa chọn hiện `"TAP TO USE"` dưới tên; đã chọn bọc viền xanh lá cả ô + hào quang xanh + dấu `✓` lớn `36×36`.
   - **(4) Nút quảng cáo màn thắng (`Overlays.cs`):** đổi `"×2 +20"` → `"+20 MORE"` (theo đúng `totalCoins`, không đổi mức thưởng).
   - Báo cáo & 11 ảnh trước/sau: `unity/.loop/reports/research-20261222-u181.md`, `unity/mac-shots/u181/`; đã chạy lại `uxtour.cs` (`unity/mac-shots/uxtour/`).

## Gemini đã kiểm
- Compile sạch, `14/14` shader sạch (`bad = 0`), `0` lỗi Console, `SAVE_SAME = True`.
- `U-180`: `L28` trước vs sau khớp tuyệt đối vật lý (`92.84 % = 92.84 %`, nhà xanh `0.00 %`, `PeakSP 87 = 87`, `PeakDC 224 = 224`, `meanMs 4.00 → 3.59 ms` 0 tụt FPS); kiểm ảnh sập đủ 5 màn `L28, L26, L27, L29, L20`, 0 nhấp nháy.
- `U-181`: Shop `ov = 0/66` (`2,850 / 5,000`, `minTick`, `OPEN NOW`); L14 đặt 20 TNT (`xray = 20/20`, `totalCount = 20`, hiện đủ cả `×3:RED` trước và `×3:GREY` sau); PreLevel `ov = 0/11` & `0/10`; Win L6 `"+20 MORE"` bấm nhận cộng thật `+20` (`1,260 → 1,280`), L14 `"+50 MORE"`.

## Claude cần test (`TESTER.md` mục 3: art/UI — đi qua 1 lần, không cần chạy lại 10 lượt/level)
1. Compile sạch & `0` lỗi Console.
2. `U-180`: nổ L28 và L26 (cùng góc trước/sau) — xác nhận mảnh vỡ `≥ 1,2 m` nhìn ra toà nhà (cửa sổ/gờ tầng 1–2 mặt, mặt gãy tối ~20 %), 0 nhấp nháy khi bay, 0 đổi vật lý, FPS lúc sập L28 không tụt > 5 %.
3. `U-181`: mở Shop kiểm Piggy (`"2,850 / 5,000"`, vạch `1,500`, `"OPEN NOW"`); vào PreLevel kiểm chưa chọn (`TAP TO USE`, không vòng rỗng) & bấm chọn (viền xanh + ✓ lớn); vào L14 đặt 20 TNT kiểm viền trắng TNT bị che + cụm bị che nền xám vs cụm thấy nền đỏ + tổng đếm = 20; thắng L6 kiểm nút `"+20 MORE"` cộng thật đúng `+20` xu.
