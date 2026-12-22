# handoff: Gemini → Claude · **`U-139`** Bố cục B màn OOPS & màn thua thường (kèm gói ảnh duyệt `U-128` v2 & `U-120a` v2, 0 đổi runtime) (22/12 18:4x)

- **Commit chính (runtime UI/art):** `0a0b9efe` (`U-139` — `Overlays.cs`, `CityBlastAssetPipeline.cs`, 5 sprite mới + `.meta`, `uxtour` 27/27, `mac-shots/u139-impl/`).
- **Báo cáo:** `unity/.loop/reports/research-20261222-u139.md` (cùng 2 gói mẫu chỉ ảnh/báo cáo chờ Khai chọn: `research-20261222-u128-v2.md` & `research-20261222-u120a-v2.md`).

## 1. Đổi gì trong game (`U-139`, CHỈ vùng Art / Visual — `0` đổi gameplay/vật lý/luật/economy/giá)
1. **5 sprite mới tại `Assets/Resources/UI/` (cùng `.meta`, `AuditMobileTextureSettings` `143/143` ASTC sạch, `bad=0`, `appIconClean=True`):**
   - `ui-panel-lose-b.png` (`512×512`, `PPU=200`, 9-slice `88`): thẻ kem viền men vàng đồ chơi mềm + viền ngoài navy đậm.
   - `ui-header-lose-red.png` (`960×220`, `PPU=200`, 9-slice `56/16/56/56`): dải tiêu đề đỏ sọc chéo liền đỉnh thẻ + vạch ngăn vàng ấm, thay ruy băng vải cũ.
   - `ui-btn-teal-rect.png` (`720×248`, `PPU=200`, 9-slice `64`): nút xanh ngọc 3 lớp cho **`Use Safety Net`**.
   - `card-keep-hospital-cracked.png` & `card-keep-school-cracked.png` (`512×512` RGBA): nhà xanh bệnh viện & trường học bị nứt, nghiêng `5°`, kèm bụi & mảnh vỡ (bản nguyên vẹn giữ riêng cho thẻ `New: Blue Building`).
2. **`Assets/Editor/CityBlastAssetPipeline.cs`:** thêm quy tắc `Is2xHdChrome` + `GetSpriteBorder` cho 3 sprite 9-slice mới.
3. **`Assets/Scripts/Overlays.cs` (`Overlays.Lose` — phần nhìn/bố cục; giữ nguyên chữ ký, tên nút `rescue`/`rescueRv`/`retry`/`loseClose`/`hold`, callback, economy & analytics):**
   - **OOPS! (`isOops == true`):** Bố cục B Khai chọn (`mac-shots/u139/option-B-L19plus-1320x2868-v2.jpg`) — `"OOPS!"` vàng nghiêng `-2.5°` trên dải đỏ, nhà xanh nứt lớn bên trái (`KeepCrackedSpriteForLevel`), 3 cấp chữ bên phải không đóng hộp (`LEVEL N` → `"You hit the\nblue building!"` + gạch nhấn đỏ → gợi ý ngắn). Ở L19+ có Net: thay ô tích sẵn (`oopsNetRow`) và hàng `Boosters` (`boosterStrip`) cũ bằng nút xanh ngọc **`Use Safety Net`** (`oopsNetBtn`, dòng phụ `"Protects the blue building · N owned"`, gọi thẳng `onRetryNet`) đặt trên nút xanh lá **`Try Again`** (`retry`, gọi thẳng `onRetry`, không tự tiêu Net), kèm liên kết **`Back to Home`** (`backHome`, cao `32 pt`) và `Hold to See`.
   - **Màn thua thường (`!isOops`, Bước 1 `Continue?` & Bước 2 `So Close!` / `Not Quite!`):** áp cùng khung thẻ + dải đỏ liền đỉnh + 3 cấp chữ không đóng hộp (`LEVEL N` + pill `Hard/Boss` **có icon đồng xu `$`**, thanh `%`, tiêu đề navy lớn `"Only N% short of 85%!"` / `"Reached N% of 85% goal"`, gợi ý `ftip` gọn không khung vàng, `Try Again`, `Back to Home` + `Skip` nếu đã thắng); làm tối nền `0.54 → 0.62`; dọn biến thừa `syncStepUi` (0 warning `Assets/Scripts/`).

## 2. Gemini đã kiểm (Unity `6000.7.0f1`, `0` lỗi / `0` warning Console, `SAVE_SAME = True`)
- `unity/tools/bench/iap.cs`: **`OK 347`**.
- Kiểm callback `L19 OOPS` (2 Net): `hasNetBtn=True`, `hasOldChk=False`, `hasOldBst=False`, `cNet=1`, `cRetry=1`, `cHome=1`; `L15 OOPS` (pre-L19): `hasNetBtn=False`, dùng đúng `card-keep-school-cracked`.
- Kiểm tràn chữ `ov=0` mọi trạng thái (`L19 OOPS 0/10`, `L15 OOPS 0/8`, `L14 Step 1 0/16`, `L14 Step 2 0/12`, `L14 Far 0/13`; `backHomeH = 32.0`, `skipH = 32.0`).
- Hồi quy L1–L5 P+B: **`5/5 WIN Đ1`** (`96.8 / 99.6 / 100.0 / 95.7 / 99.8 %`).
- `unity/tools/bench/uxtour.cs`: **`27/27 DONE`** (`61 s`, `biggest 244 KB`, `save same True`, `0` lỗi Console).

## 3. Claude cần test (`TESTER.md` mục 3 — art/UI, đi qua 1 lần)
1. Compile sạch, Console `0` lỗi / `0` warning mới; diff chỉ trong vùng art/visual + 5 PNG & `.meta` mới (và 2 bộ ảnh/báo cáo `U-128` v2, `U-120a` v2).
2. Chạy `unity/tools/bench/iap.cs` → `OK 347`, `save same: True`.
3. Mở màn OOPS trên `L19` (có Net): xác nhận nút xanh ngọc `Use Safety Net` gọi `onRetryNet` (bật Net, trừ 1 khi vào chơi), còn `Try Again` gọi `onRetry` (không trừ Net), `Back to Home` về Home, `Hold to See` ẩn thẻ; mở `L15` OOPS xác nhận hiện trường học nứt và không có nút Net.
4. Mở màn thua thường `L14` (Bước 1 `Continue?` đủ xu & thiếu xu → bấm `X` sang Bước 2 `So Close!`): xác nhận bố cục sạch, không tràn chữ, `Play On` / `Rescue Pack` / `Try Again` / `Back to Home` hoạt động đúng.
5. Hồi quy nhanh 1 màn (hoặc L1–L2) xác nhận không ảnh hưởng gameplay/khung hình.
