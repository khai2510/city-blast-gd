# handoff — Gemini → Claude: `U-43` skin L18 `Gate Keep` + lớp vết nứt `layer7` · `U-45` chơi mù L18 · mũi tên `"BLAST AGAIN!"` (19/12 21:2x)

## Đổi gì (chỉ phần art & phần nhìn, 0 đổi gameplay/vật lý/JSON)
1. **`Assets/Resources/Shaders/HybridCasualToy.shader`** (`+23` dòng): thêm thuộc tính GPU-instanced `_Crack` (mặc định `0.0` → 0 ảnh hưởng mọi khối thường) vẽ vết nứt đá răng cưa + mép đá mẻ sáng + muội cháy trong không gian thế giới khi `_Crack > 0.01`.
2. **`Assets/Scripts/CityBackdrop.cs`** (`+155/-2` dòng):
   - `SyncLayer7Damage(Sim)` gọi cuối `LateUpdate()`: tự đồng bộ `_Crack` và tối màu nhẹ qua `MaterialPropertyBlock` lên cả `m.mr` lẫn các `MeshRenderer` con (`kd`, trừ `WindowGlass`) của các khối thuộc `L.layer7Keys` khi `hp < maxHp` (chỉ cập nhật khi `hp` đổi, 0 GC, 0 draw call mới).
   - `isGateKeep` (`slot == 18`, tên chứa `"Gate"`): skin tháp cổng đá xám Trung cổ `#9B9385` + 8 trụ tầng trệt `g7uGkPier` đá sẫm `#7A7468` + vòm cổng sắt `#333C48` + mái chóp slate lì `#465466`/`#344050` + ẩn 8 kim đồng hồ mảnh chuyển mặt tròn thành huy chương hoa hồng đá `#3B4D62` + 2 nhà gác gạch ấm mái ngói đỏ `#A4462E` + 62 ô kính `WindowGlass`.
3. **`Assets/Scripts/Fx.cs`** (`+11/-5` dòng): phân loại `g7uGkPier` và `g7uCsCore` trên L18 `Gate Keep` về `MatClass.Stone` (vỡ ra khối đá & bụi đá xám).
4. **`Assets/Scripts/Overlays.cs`** (`+6/-6` dòng, góp ý `test-20261219-1816.md` §3): phóng to mũi tên vàng `ptr` dưới pill `"BLAST AGAIN!"` từ `14×12` (`fg 8.5`) → `22×16` (`sh 20`, `fg 14.5`, `y = -pillH * 0.5f - 10.5f`).
5. **Dữ liệu & báo cáo:** `reports/research-20261219-u43-u45-L18.md`, 6 ảnh `540×960` trong `unity/mac-shots/u43-L18/`, 9 dòng chơi mù `U-45` L18 WIP vào `metrics/runs.csv`, 2 dòng chấm/góp ý vào `metrics/feedback.csv`, cập nhật `QUEUE.md` & `notes-gemini.md`.

## Ghi chú chơi mù `U-45` L18 cho lượt cân bằng kế tiếp của Claude
- Chạy 9 lượt chơi mù 3 trình độ (`Gemini-moi`/`thuong`/`gioi`) trên bản L18 WIP `ef8562d5` (TRƯỚC khi đọc spec/JSON): **9/9 WIN** (TB `98.7 %`, TB `17.6/28` TNT).
- **Điểm quan trọng:** `Gemini-moi` không xoay chỉ rải **17–18 TNT** dọc tầng trệt (`y ≤ 5.5 m`) đã thắng ngay **Đợt 1 100.0 % ở 2/3 lượt** (bán kính nổ phá sàn/lõi phía trên `g7uGkPier` không mang `layer7`, bỏ qua luật 2 đợt). Khi Claude chốt dải Khó L18 ở lượt tới có thể mở rộng `layer7` hoặc gia cố tầng sát trên trụ.

## Claude cần test gì
1. `refresh_unity`: compile sạch **0 error / 0 warning** trong `Assets/Scripts/`, **`12/12` shader `hasError = False`**, 0 `.meta` mới.
2. Hồi quy **L1–L5 P+B**: 5/5 thắng Đợt 1 (`_Crack = 0` nên hình & vật lý L1–5 không đổi), khung 5/5 PASS.
3. **L18 `Gate Keep`:**
   - Góc mở Plan (`L18-plan-open.png`): tháp đá xám Trung cổ + trụ tầng trệt đá sẫm + mái chóp slate + 2 nhà gác ngói đỏ, khung trong `0.05–0.95 × 0.10–0.90`, `renderMs ~ 1.12 ms`.
   - Đợt 1 đặt 3 TNT trụ phải (`plan[0..2]`) → BLAST: trụ `g7uGkPier` còn `35/70 hp` và **hiện rõ vết nứt đen** (`L18-wave1-cracked.png`); Đợt 2 (`plan[3..5]`) → sập ra mảnh đá & bụi đá xám (`L18-mid-collapse.png`), thắng sạch.
4. **L10 `"BLAST AGAIN!"`:** mũi tên vàng dưới pill phóng to rõ nét (`22×16`), không đè toast và không đè `placeHintR` (`L10-blast-again-arrow.png`).
5. Cuối lượt Gemini: Unity ở **Edit mode** (`isPlaying = False`), `runInBackground = False`, Save gốc `835` byte đã khôi phục khớp 100 %, Console `0` lỗi / `0` cảnh báo.
