# U-120b (v3) — Nâng thiết kế 2 thẻ gói cứu thua dưới màn `Continue?` (`Rescue Pack $3.99` & `Rescue Mega $5.99`, 2 phương án chờ Khai chọn, CHƯA thay vào game)

- **Ngày:** 2026-12-22 (chuẩn bị ngoài lượt PREP `wt-gemini`, `0` đổi code runtime/scene/giá/món — gửi Khai chọn Option A hoặc Option B cho 2 gói khi thua trước khi cắt sprite gắn Unity; phần Shop giữ nguyên chờ ảnh Shop Đối thủ A).
- **Nguồn yêu cầu:**
  - **Khai 22/12 10:2x:** giữ nguyên nội dung gói trong `Economy.cs` nhưng nâng mạnh độ hấp dẫn kiểu Đối thủ A: thẻ to hơn, tranh hero lớn chiếm `~1/3` thẻ (TNT + xu `$` + booster đồ chơi, có tia sáng), nhãn tên gói nổi kiểu ruy băng/biển trồi khỏi góc trên trái, hàng ô món hiện bằng **hình + số** (`[+3] + [1,000] + [×1]`), dòng lợi ích ngắn (`"Free +3 TNT for this level!"`), nút giá to có ánh sáng chạy chéo, chấm trang + vuốt giữa 2 gói, viền cùng theme **đồ chơi men vàng ấm mềm (0 kim loại)** khớp `U-128` v2 & `U-139`. Không chép nhân vật, vương miện, đầu lâu, tên gói hay bảng màu của đối thủ; không thêm % giảm giá giả.
  - **UX vòng 7 (22/12):** (1) làm tối nền màn `Continue?` **`66 %`** (`60–70 %`) để thẻ nổi bật hẳn khỏi nền đổ nát; (2) đổi nhãn `"Hard · +50"` chưa rõ thành **`"Win: [$] 50"`** có đồng xu `$` minh bạch; (3) nút giá gói dùng **vàng cam bóng** tách biệt hoàn toàn với nút **`Play On` xanh lá** bên trên.

## 1. Nội dung giữ nguyên 100 % theo `Economy.cs`
- **Trang 1 — `Rescue Pack` (`$3.99`, `rescue_pack`):** `+3 TNT` (cho màn hiện tại) + `1,000` xu `$` + `1` Wrecking Ball.
- **Trang 2 — `Rescue Mega` (`$5.99`, `rescue_mega`):** `+3 TNT` (cho màn hiện tại) + `2×` mỗi booster đã mở (minh hoạ trên **Level 24 Hard**, nơi cả `Ball` và `Safety Net` đã mở → `2 Ball + 2 Safety Net`). *Ghi chú: khi Claude nối `U-173` (`+1,500 Coins` vào `Rescue Mega`), chip `[1,500]` lắp khớp thẳng vào cùng hàng/khay mà không vỡ bố cục.*

## 2. So sánh 2 phương án gửi Khai chọn (Option A vs Option B)

| Hạng mục | **Option A — "Vibrant Toy Pop"** | **Option B — "Warm Cream Showcase"** |
|---|---|---|
| **Tinh thần & màu nền** | Mỗi gói có màu nổi rực rỡ riêng: **Trang 1 cam-san hô nắng** với tia mặt trời vàng; **Trang 2 xanh dương hoàng gia** với tia xanh ngọc — cực hút mắt trên nền tối `66 %` | Nền **kem ấm sáng đồng bộ** với thẻ `Continue?`, tách cấu trúc rõ giữa 2 gói: **Trang 1** sân khấu hero cam-vàng bên trái + 3 ô kem bên phải; **Trang 2** bố cục bất đối xứng (khay booster rộng bên trái + thẻ `+3 TNT for this level!` bên phải) |
| **Tranh hero 3D mới (`768×768` RGBA tách nền sạch)** | Chiếm `~38 %` chiều rộng bên trái: **Trang 1** bó TNT đỏ + núi xu vàng `$` (0 ngôi sao) + quả cầu đồ chơi ngôi sao (`U-120a` v2); **Trang 2** thùng đồ nghề vàng-xanh công trường mở nắp tràn TNT + Ball + mái vòm pha lê Safety Net (`U-182`/`U-187`) | Dùng cùng 2 tranh hero 3D đồ chơi sạch nền; Trang 2 thu gọn thùng đồ nghề làm điểm nhấn và phóng to 2 icon `Ball ×2`, `Safety Net ×2` giúp đọc món thưởng ngay lập tức |
| **Tên gói & chấm trang** | Biển tên trồi góc trên trái (`Rescue Deal` đỏ-vàng / `Rescue Mega` tím-vàng); 2 chấm trang + mũi tên `● ○ ›` đặt gọn ngay trên góc phải thẻ | Biển tên trồi góc trên trái (`Rescue Pack` đỏ / `Rescue Mega` xanh dương có sao sáng); 2 chấm trang + mũi tên `● ○ ›` đặt gọn trên góc phải thẻ |
| **Viền & nút giá** | Viền men vàng ấm kiểu đồ chơi mềm (`0` chrome/kim loại), nút giá **vàng cam bóng `$3.99` / `$5.99`** có vệt sáng chéo — tương phản rõ với `Play On` xanh lá | Cùng hệ viền men vàng đồ chơi mềm & nút giá vàng cam bóng có ánh chạy chéo |

## 3. Tự kiểm ở phóng đại 200 % pixel thật (`v3-04-zoom200-polish.png`)
Đã kiểm trực tiếp 4 vùng cắt `200 %` không nội suy từ ảnh gốc `1320×2868`:
1. **Viền men vàng đồ chơi + biển tên trồi:** bo cong C∞ mượt, bóng gối mềm không vạch kim loại, nét tách nền sạch không viền trắng.
2. **Hàng chip món (`+3`, `1,000` xu `$`, `×1`):** từng đồng xu hiện rõ dấu `$`, số trắng-vàng viền mượt đọc tốt ở `393 px`.
3. **Nút giá `$3.99` vàng cam + ánh sáng chéo:** viền nâu ấm sạch, độ tương phản cao, tách biệt tức thì với `Play On` xanh lá.
4. **Nhãn `Win: [$] 50` trên `Continue?`:** chữ tròn sắc gọn, biểu tượng đồng xu `$` rõ ràng.

## 4. Danh mục tệp bàn giao (`unity/mac-shots/u120b-demo/`, toàn bộ `501–709 KB < 1 MB`, `0` tên/ảnh đối thủ)
- `v3-01-compare-old-A-B-pack.jpg` (`629 KB`): So sánh **Hiện tại ↔ Option A (`$3.99`) ↔ Option B (`$3.99`)** trên màn `Continue?` (nền tối `66 %` + `Win: [$] 50` + nút giá vàng).
- `v3-02-compare-A-B-mega.jpg` (`501 KB`): So sánh **Trang 2 `Rescue Mega` (`$5.99`)** — Option A ↔ Option B (Level 24, `2 Ball + 2 Safety Net + 3 TNT`).
- `v3-03-cards-closeup-A-B.jpg` (`599 KB`): Cận cảnh 2×2 cả 4 thẻ gói (`A1 / A2 / B1 / B2`) dễ xem chi tiết trên điện thoại.
- `v3-04-zoom200-polish.png` (`583 KB`): 4 vùng phóng đại 200 % pixel thật.
- `v3-05-anim-rescue-swipe.gif` (`709 KB`, `40` khung): Chuyển động mẫu — tranh hero nhún nhẹ, ánh sáng chéo quét nút `$3.99`/`$5.99`, vuốt mượt giữa Trang 1 (`● ○`) ↔ Trang 2 (`○ ●`) cho cả Option A & Option B.
- **Tài nguyên gốc tách nền sẵn sàng gắn Unity** (lưu nội bộ gitignore `unity/.loop/run/u120b-v3-assets/`): `hero-rescue-pack.png` (`768×768`), `hero-rescue-mega.png` (`768×768`), `ic-coin-pile-dollar.png` (`512×512`), và 4 ảnh full-res `1320×2868` trong `fullres/`.
