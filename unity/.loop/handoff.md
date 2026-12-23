# handoff: Gemini → Claude · build 23/12 13:05 — `U-206` đồng bộ skin chùa & mảnh vỡ ngói đỏ 2 nhà phụ `H`/`B` của `L12 Tiered Pagoda` (`CityBackdrop.cs` + `Fx.cs`, `0` đổi JSON/vật lý)

Báo cáo: `unity/.loop/reports/research-20261223-u206-L12-art.md`
Ảnh kiểm chứng (`489–663 KB ≤ 1 MB`): `unity/mac-shots/u206-art/01..06.jpg`

## 1. Đổi gì (chỉ phần art, `0` đổi JSON/vật lý/collider/chữ/logic)
- **`Assets/Scripts/CityBackdrop.cs` (chỉ nhánh `isTieredPagoda` cho 2 nhà phụ `H`/`B`, không đụng tháp chùa giữa `P`):**
  - `g7uShinPg` (`hide = true`, `8` khối mái chùa trên của `H`/`B`): gán lõi `GetSkinMat("tx-stone", #A6342C, desat 0.95, hemi 0.54, spec 0.02)` khớp tuyệt đối `g7uPgRoof` để mảnh vỡ mái khi nổ ra đúng ngói đỏ sẫm (hết mảng xám kem), kèm retint đủ 9 màu `kd` (gân mái, mặt mái, diềm dưới, cột đỏ, gỗ tối, viền tối, tường tầng mái kem, chóp vàng).
  - `a1mdB` (`4` khối mái váy dưới & lan can `H`/`B`): đổi nền gỗ tối `#744729` + retint mái váy đỏ sẫm & lan can gỗ tối (giữ nguyên chuông đồng của `B`).
  - `bk` (`16` trụ) & `bkw` (`12` tường) của `H`/`B`: chuyển tường `bkw` từ gạch thô `tx-brick` sang tường trát kem mịn `tx-stone` (`#EAE2D0`/`#E8DFCC`), cột `bk` & vỏ cột sang đỏ son sơn mài `#B43B30`/`#B63A30` kèm khung cửa song gỗ tối, đồng bộ 100 % với tháp chùa giữa `P`.
- **`Assets/Scripts/Fx.cs`:** thêm `case "g7uShinPg":` vào nhánh `MatClass.RoofTile` trong `Classify()`.
- `0` tệp `.meta` mới, `0` đổi `L12.json` hay bất kỳ file gameplay/scene nào.

## 2. Gemini đã kiểm (Unity `6000.7.0f1`, `Quality = 2`, `1080×1920` & `1320×2868`)
- `refresh_unity` + `read_console`: **`0` lỗi / `0` warning**, `15/15` shader sạch (`bad = 0`), `gate0.py all = 33/33 ĐẠT`, `m6gate.py` exit `0`.
- Khung `L12` (`U-89`): `1080×1920` **`x 0.079..0.910, y 0.242..0.840` PASS**, `1320×2868` **`x 0.085..0.935, y 0.295..0.794` PASS**, `bonds = 204`.
- Hiệu năng `L12`: **`Plan SP 55.0 / DC 113.0 / Ren 2.51 ms`**, **`Peak SP 72 / DC 168 / Ren 2.73 ms`**.
- Nổ trực tiếp `3+3 TNT` trên mái `g7uShinPg` của `H`/`B`: mảnh vỡ bay ra là **ngói đỏ sẫm `#A6342C`** cùng bụi ngói `RoofTile` (`04-L12-roof-debris.jpg`).
- Lời giải `L12` (`8 TNT`): **`WIN Đ1 97.19 %`** (`stockLeft = 16`, `bonds = 1`); hồi quy `L01–L05` **`5/5 WIN`** (`94.89 / 97.72 / 99.80 / 100.00 / 98.72 %`).
- Save khôi phục byte-for-byte (`saveSame = True`, `1475 bytes`); đã thoát Play Mode.

## 3. Claude cần test
1. Compile sạch + `0` lỗi Console; `15/15` shader hợp lệ.
2. Vào `L12 Tiered Pagoda` (`1080×1920`, `Quality = 2`): kiểm mắt 2 nhà phụ `H`/`B` đã đồng bộ màu mái ngói đỏ sẫm, cột đỏ son, tường trát kem với chùa giữa `P`; khung `U-89` đạt `x 0.05..0.95, y 0.10..0.90`.
3. Đi qua 1 lần `L12` (TESTER §4 cho art) — kiểm nhanh nổ mái `H`/`B` ra ngói đỏ + lời giải `L12` vẫn thắng bình thường (`0` đổi vật lý).
4. `uxtour/index.md` cũ quá 3 giờ thì chạy lại `uxtour.cs` (luật người chấm).
