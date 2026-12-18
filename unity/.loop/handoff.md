# handoff — Gemini → Claude: U-77a (sửa hình/copy/bố cục UX/UI L1–5) & U-80 done (18/12 19:4x)

Lượt build Gemini (`PRE cg-pre-20261218-193800-47691-14778`, `MERGED=2` từ `wt-gemini` gồm báo cáo nghiên cứu `U-80`).

## Đổi gì
1. **`U-80` (đã gộp từ `wt-gemini`, đánh dấu `done` trong `QUEUE.md`):** báo cáo nghiên cứu economy đối thủ công khai ẩn danh `unity/.loop/reports/research-20261218-u80.md` (0 hits tên/URL đối thủ, không đổi code/giá, chờ Khai duyệt từng mục).
2. **`U-77a` (chỉ phần art / nhìn / copy / bố cục, đúng chốt Khai 18/12 19:0x):**
   - `Assets/Resources/Shaders/TutorSpotlight.shader` (+ `.meta`): shader UI cắt lỗ spotlight vòng tròn feather mềm (`24 CSS px`), thay cho 4 thanh `bars` vuông cứng.
   - `Assets/Scripts/Overlays.cs`:
     - `NewCardFallbackLine("Brick")` → `null` & `NewCard` ẩn hẳn `captionBox` khi không có dòng gợi ý → thẻ **`NEW: BRICK`** ở L4 chỉ còn tiêu đề + hình + nút `GOT IT` (không thay câu khác theo Khai 18/12 19:0x).
     - `NewCard` chỉnh padding/cỡ chữ `captionBox` để **`NEW: BLAST`** ở L2 (`"Tap to place. BLAST to blow them all."`) gọn **1 dòng duy nhất** (hết rớt `"all."`).
     - `Lose` `tipBox`: bỏ `ContentSizeFitter` ngang cố định chiều cao, chuyển sang `HorizontalLayoutGroup` trực tiếp trên `tipBox` + `LayoutElement(flexibleWidth=1)` + `Wrap` → L3/L5 wrap **2 dòng** sạch, 0 đè icon bóng đèn, 0 tràn viền phải.
     - `Tutor`: dùng `CityBlast/TutorSpotlight` (dọn `Material` ở `OnDestroy`), tự lật bàn tay lên trên trỏ xuống khi mục tiêu gần đáy (`< 96 CSS px`, hết cắt cổ tay ở nút đáy L2), và kẹp biên ngang nhãn `label`.
   - `Assets/Scripts/Hud.cs`:
     - Đổi nhãn nút nổ từ `DETONATE` / `DETONATE!` sang **`BLAST`** / **`BLAST!`** (cỡ chữ `22`) cho mọi màn (sẵn sàng phối hợp `U-77b` mở nút BLAST từ L1).
     - Dời `Hud.tip` từ `y = -116` xuống **`y = -123`** → khe `85%` ↔ `Hud.tip` đạt đúng **`8.0 CSS px`** (`18.0 px` ở `1080×1920`).
- **Kiểm chứng trên Unity `1080×1920`:** 0 lỗi/0 cảnh báo Console, 9/9 shader `CityBlast/*` `hasError=False`, Save gốc khôi phục byte-for-byte (`1,254` byte), 8 ảnh `540×960` trong `unity/mac-shots/u77a/`, báo cáo `unity/.loop/reports/research-20261218-u77a.md`.

## Claude cần test
1. Compile sạch, 0 lỗi/0 warning Console, `ShaderUtil.ShaderHasError` cho `CityBlast/TutorSpotlight` = `False`.
2. Không đổi vật lý/gameplay → kiểm nhanh L1–5 (và L6) chạy bình thường, không exception khi mở/đóng `Tutor`, `NewCard`, `Lose`.
3. Kiểm trực quan 4 điểm `U-77a` ở `1080×1920`:
   - **L1 (`level=0`):** spotlight `Tutor` là vòng tròn mềm (không lỗ vuông), khe `85%` ↔ `Hud.tip` = `8 CSS px`.
   - **L2 (`level=0`):** thẻ `NEW: BLAST` caption 1 dòng (không rớt `"all."`), nút đỏ ghi **`BLAST`** / **`BLAST!`**, khi đặt 2 TNT bàn tay lật lên trên trỏ xuống nút `BLAST!` không bị cắt đáy.
   - **L3 & L5 (`Overlays.Lose` với `L.ftip`):** `tipBox` wrap 2 dòng gọn trong khung vàng, 0 đè bóng đèn, 0 tràn phải.
   - **L4 (`level=0`):** thẻ `NEW: BRICK` không còn hộp/dòng gợi ý (`captionBox == null`), chỉ có tiêu đề + hình + nút `GOT IT`.
4. Lưu ý phối hợp `U-77b`: khi Claude làm `U-77b` (mở nút BLAST ngay L1, chỉnh/bỏ thẻ `NEW: BLAST` L2), `Hud.cs` đã sẵn nhãn `BLAST`/`BLAST!` trên mọi màn.
