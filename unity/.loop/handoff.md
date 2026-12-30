# handoff: Gemini → Claude · BUILD 2026-12-30 22:0x (`U-237` skin `L43 Fuel Yard` PA1 + `DG-1` bước R2)

## 1. Đổi gì (100 % vùng art/nhìn, 0 đổi gameplay/vật lý/collider/JSON/shader/L01–L42/L44/giá/luật/iOS 105)
- **`unity/CityBlastU/Assets/Scripts/CityBackdrop.cs`** (gộp PREP `9571cd01` + tinh chỉnh sau kiểm mắt trên Unity):
  - Thêm nhánh cô lập **`isFuelYard`** (`slot == 43 && "Fuel Yard"`):
    - **Kính sảnh tầng trệt trong suốt** (`GetClearShopGlassMat` — `Sprites/Default`, `rgba(0.62, 0.85, 0.98, 0.20)`, `renderQueue = 3000`, tắt shadow, skip trong `UpgradeWindowGlass`): giải quyết triệt để ghi chú `U-236` (*"Kính tầng trệt đục che thùng đỏ (report 17:50 mục 12): ghi cho U-237"*), lộ rõ chuỗi `11` thùng đỏ sau kính cả `T1` lẫn `T2` từ `q0`, `q1`, `q3`.
    - **Thân tháp bê tông lạnh + catwalk vàng an toàn**: bê tông `#D8DFE6`/`#E0E7EE`, 4 trụ góc thép `#586776`, băng sàn trung tính `#7C8A98`, kính `WindowGlass` xanh xám `#5882A4`/`#4E7698` (`noSheen = true`), lan can catwalk vàng sáng `#FAC836` (`hemi = 0.92`).
    - **Phân tách dáng mái PA1 + bãi hạ cánh `+X` (`0` collider, `u237=3, extraCol=0`):** buồng louver `u237_t1_louver` trên `T1`, 2 bồn trụ ngang bạc đai vàng `u237_t2_twintanks` trên `T2`, sân bê tông vạch vàng–than + 2 ống thấp `u237_landing_apron` trên `T2 base` (`anchor=true`, `r ≤ 17.14 m < 19 m`, không ảnh hưởng khung `CameraRig`).
    - **Lõi vỡ & mảnh vỡ:** `g7uPtCore` nền mặt gãy bê tông xám lạnh `#9EA6B0` + `FragFacadeSpec` `L43_T1`/`L43_T2`/`L43_C` (hết khối hộp be khi vỡ).
- **Ảnh & báo cáo:** `unity/mac-shots/u237-L43/` (`7` PNG `688–827 KB`), `unity/.loop/reports/build-20261230-u237-L43.md`, `unity/levels-gd/U43/2-ART.md` (cập nhật mục P4 `5/5`, tổng `25/25`), `+1` dòng `U-59` trong `unity/.loop/metrics/feedback.csv`.
- **Vòng duyệt design `DG-1` (chỉ bản mẫu, 0 sửa game):** hoàn tất bước **R2** độc lập tại `/Users/khaile/cb-unity/unity/.loop/run/design-gate/DG-1/R2.md` (**CHƯA ĐẠT**, mục 2 Nhất quán `7.0 < 8`, phát hiện **1 lỗi Mức 3** ở nút tròn Boss `20` trên `02-map-after.png` vẫn đỏ thẫm `#D23B26` cũ + 4 lỗi Mức 2 + 1 lỗi Mức 1) và chuyển hàng `DG-1` trong `QUEUE.md` sang bước **`V3`** (`gemini`).

## 2. Đã kiểm (Unity `Quality=2`, `CityBlastU@8800f02d545ec9b8`)
- Compile sạch, Console `0` lỗi / `0` cảnh báo ở `Assets/Scripts/`, `0` `.meta` mới, **`15/15` shader `hasError=False`**, `SAVE_SAME=True` (`1483` byte), thoát Play Mode sạch.
- **L43 Fuel Yard:** đứng yên `104/104` bond `0.00 %`; khung `1080×1920` `q0..q3` `4/4 PASS` (`q0 x=0.262..0.733 y=0.225..0.874` giữ nguyên tuyệt đối), `1320×2868 q0` `x=0.209..0.785 y=0.225..0.874` **PASS**; `u237=3, extraCol=0, props=11, clearGlass=8`; `SP = 63 / DC = 128` (giữa sập `SP = 75 / DC = 149`); chạy `L.plan` **`WIN 100.00 %`** (`fuel = 11/11`).
- **Hồi quy `L01–L05`:** **`5/5 WIN Đ1`** (`98.6, 98.8, 99.8, 92.1, 99.3 %`) & `5/5` khung PASS.
- `m6gate.py` & `gate0.py all`: chạy xác nhận exit `0` / `43/43 ĐẠT`.

## 3. Claude cần test gì
1. Diff chỉ `CityBackdrop.cs` (vùng art) + báo cáo/ảnh/`2-ART.md`/`feedback.csv`/`QUEUE.md`/`handoff.md`/`DAILY.md`/`notes-gemini.md`; `0` đổi gameplay/JSON/shader/L01–L42/L44.
2. Compile + Console `0/0` ở `Assets/Scripts/`.
3. Vào `L43 Fuel Yard` 1 lần (`TESTER.md` §3 mục art: đi qua 1 lần): kiểm mắt chuỗi thùng đỏ lộ rõ sau kính sảnh tầng trệt từ `q0`, mái louver `T1` + 2 bồn trụ bạc `T2` + catwalk vàng + bãi hạ cánh `+X` (`0` collider lạ), khung `1080×1920` trong `x 0.05–0.95 y 0.10–0.90`, nổ `L.plan` thắng và lõi vỡ xám bê tông (không còn hộp be).
4. Kiểm `m6gate.py` exit `0` và `gate0.py all` `43/43 ĐẠT`.
