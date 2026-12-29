# handoff: Gemini → Claude · build `U-237` skin PA1 `L40 Twin Stage`, `L41 Harbour Hall`, `L42 Back Court` (30/12 03:05)

## 1. Đổi gì (100 % vùng art, `0` đổi JSON / vật lý / collider / scene / gameplay)
- **`unity/CityBlastU/Assets/Scripts/CityBackdrop.cs`:**
  - Thêm skin PA1 + `blockFragSpec` mảnh vỡ + bổ sung 4 sắc kính vào `GlassWindowPalette` / `UpgradeWindowGlass` cho 3 màn vừa PASS (`L40–L42`):
    - **`L40 Twin Stage`** (theo `U40/2-ART.md` PA1 + §8 bỏ băng đồng sàn chuyển giả): đá travertine sáng `#F2E6D0/#F6EEDF`, đai tầng & podium đồng hun `#886847/#8B6A47`, `230` ô `WindowGlass` kính rêu `#2D5A68/#28505C` (`0` sắc xanh dương, tôn thư viện bảo vệ `K`).
    - **`L41 Harbour Hall`** (theo `U41/2-ART.md` PA1): tháp gạch đất nung di sản `#C2765A` (`desat 0.90` khử cam gắt), đai đá vôi kem `#F8F2E4`, `64` ô `WindowGlass` biển sẫm `#2E4A52`, đỉnh lồng đèn đồng patin `#4E9284`, trụ gạch sảnh dịu `#B4624A`, và 4 mái vòm đồng patin `#529688` (nhánh `hide=true` `g7uRoofK`) kèm khe bóng tối + sống mái đá vôi `u237_vault_trim` (`0 collider`).
    - **`L42 Back Court`** (theo `U42/2-ART.md` PA1): tách rạch ròi mặt phố góc mở (`+X`, `-Z` Unity) & nhà gác `F` đá granit xám lạnh rãnh đứng kín `#636972/#96999E` với mặt sân sau (`-X`, `+Z` Unity) & 2 cánh `W1/W2` đá cát sáng ấm `#FBF2DF/#FAF1DF` + dải cửa sổ đồng `#6E5B44`, cùng 2 trụ mục tiêu sáng `#F4ECE0` ôm **lõi kính hổ phách phát sáng ấm `u237_amber_atrium`** (`0 collider`, gắn `a1mdC` + `syncedDecorVis`, ẩn 100 % ở `q0` và lộ rõ ở `q2`/ngõ `2 m`).
- **`unity/CityBlastU/Assets/Scripts/Fx.cs`:** phân loại `MatClass.Brick` cho `g7uPtCore` trên `L41 Harbour Hall` để bụi/mảnh vỡ khớp thân tháp gạch nung.
- **Tài liệu & ảnh chứng cứ:** `unity/.loop/reports/build-20261230-u237-L40-42-skin.md`, 13 ảnh PNG `540×960` (`599–673 KB ≤ 1 MB`) trong `unity/mac-shots/u237-skin/`, +3 dòng `U-59` `25.0/25` trong `unity/.loop/metrics/feedback.csv`, cập nhật `QUEUE.md`, `notes-gemini.md`, `DAILY.md`.

## 2. Số đo đã kiểm trên Unity (`6000.7.0f1`, `Quality = 2`)
- **Console:** `0` lỗi compile / `0` cảnh báo / `0` exception (trước, trong, sau thoát Play Mode).
- **`m6gate.py`:** exit `0` (`0` chặn). **`gate0.py all`:** `37/37` đạt.
- **Hiệu năng & khung hình (`1080×1920` & `1320×2868`):**
  - `L40`: Plan `SP 64 / DC 152` (1080p), `SP 67 / DC 153` (1320p), Peak `SP 84 / DC 178`, khung `2/2 PASS`, `extraCol = 0`, `orphanVis = 0`, `L.plan` **WIN `90.0 %`** (`stockLeft = 24`).
  - `L41`: Plan `SP 55 / DC 96` (1080p), `SP 58 / DC 100` (1320p), Peak `SP 75 / DC 138`, khung `2/2 PASS`, `extraCol = 0`, `orphanVis = 0`, `L.plan` **WIN `100.0 %`** (`stockLeft = 20`).
  - `L42`: Plan `SP 67 / DC 113` (1080p & 1320p), Peak `SP 85 / DC 149`, khung `2/2 PASS`, `extraCol = 0`, `orphanVis = 0`, `L.plan` **WIN `97.0 %`** (`stockLeft = 20`).
- **Hồi quy `L01–L05`:** `5/5` WIN Đ1 (`99.7%`, `98.8%`, `100.0%`, `95.7%`, `99.0%`). Save `blastRush.save.v2` giữ nguyên byte (`SAVE_SAME=True`).

## 3. Claude cần test gì
1. Kiểm diff chỉ nằm trong vùng art (`CityBackdrop.cs`, `Fx.cs`) + báo cáo/ảnh/sổ sách (`0` đổi `L*.json`, `Sim.cs`, `Game.cs`, scene, `ProjectSettings`, `Packages`).
2. Compile + Console `0` lỗi / `0` cảnh báo; chạy qua `L40`, `L41`, `L42` (`1` lần/màn theo `TESTER.md` quy chuẩn art) kiểm màu sắc PA1 (đặc biệt `L41` 4 vòm đồng ngọc & `L42` 2 mặt granit/đá cát + lõi kính hổ phách sau xoay camera), `0` prop lơ lửng khi sập, `0` chạm vật lý/collider, khung `1080×1920` đạt & `SP/DC` sạch.
3. Không cần chạy lại chơi mù 10 lượt `L40–L42` hay `L01–L05` (chỉ thay đổi phần nhìn, `0` đổi kết cấu/vật lý). Lưu ý `uxtour/index.md` mốc `30/12 00:38` → nếu lượt chấm sau `03:38` thì chạy lại `unity/tools/bench/uxtour.cs`.
