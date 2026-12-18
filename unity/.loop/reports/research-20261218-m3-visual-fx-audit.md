# R&D (PREP Bước 1 — kiểm toán tĩnh 36 màn & mã nguồn) — Lệch vật liệu, bãi cát, `prism`/`glare` & phân loại FX trên `L01–L36`

- **Ngày soạn PREP:** 2026-12-18 (trên nhánh `wt-gemini` đã đồng bộ `cg-good-20261218-115536-89649-8503`, không gọi Unity MCP, không sửa code/scene/asset).
- **Trạng thái:** **Bước 1 (PREP — số liệu tĩnh từ 36 file `L01–L36.json`, mã nguồn `Sim.cs` / `Fx.cs` / `LevelData.cs` / `CityBackdrop.cs` / `SoftSandPad.shader`, và đối chiếu ảnh có sẵn `mac-shots/{u33b,u61}/`)**. Ở lượt `GO ROLE=build` kế tiếp (khi có Unity MCP và không còn việc Art `ready`), sẽ bổ sung Bước 2 (đo live trong Unity Editor + chụp ảnh sau `U-43` cho `L11/L18/L23/L25/L30/L34`, đo `Camera.Render` trên màn nặng nhất `L13/L15/L30`) và ghi ≤ 3 đề xuất `proposed` vào `QUEUE.md`.
- **Phạm vi dữ liệu quét:** `36` màn (`L01–L36.json`), tổng **`9,087` khối** (`46` khóa vật liệu) và **`48,875` mảnh trang trí `kd`** (`11` hình).

---

## 1. Câu hỏi nghiên cứu

Sau khi M0 đã hoàn thiện phần nhìn cho L1–5 (`U-33b`, `U-34`, `U-61`, `U-43`), còn những lỗi hệ thống nào về **vật liệu 3D, hình trang trí `kd`, bãi cát/nền quanh lô và phân loại hiệu ứng nổ (`Fx.Classify`)** đang ảnh hưởng trên diện rộng tới **36 màn** (đặc biệt chặng M3 `L11–L36` và các màn `U-62` L6–10 sắp dựng)?

---

## 2. Kết quả đo tĩnh & đối chiếu ảnh

### 2.1. `Sim.TexKeyFor` (`Sim.cs:227–242`) gán nhầm texture cho **2,395 / 9,087 khối (26.4 %)**

| Nhóm khóa | Số khối | Số màn ảnh hưởng | `bond` trong JSON | `Sim.TexKeyFor` hiện tại | Đúng ra phải là | Bằng chứng ảnh có sẵn |
|---|---:|---:|---|---|---|---|
| `bkw`, `g7bk`, `g7bkw` | **1,797** (`1,765` + `16` + `16`) | **22 màn** (`L04, L11–L17, L19–L20, L22–L27, L29–L32, L34, L36`) | `concrete` / `core` | `tx-target-win` / `tx-concrete` (lưới cửa sổ văn phòng màu be!) | **`tx-brick`** | `u61/L11-plan.png`, `u61/L23-plan.png`, `u33b/L34-plan.png`: góc `bk` gạch đỏ đậm nhưng mảng tường gạch `bkw` liền kề lại hiện cửa sổ bê tông xám-be |
| `mdB`, `a1mdB`, `mdC`, `a1mdC` | **538** (`381` + `4` + `135` + `18`) | **24 màn** (`L04, L11–L36`) | `steel` (dùng để tăng độ cứng sàn) | **`tx-steel`** (vì `b == "steel"` ở dòng 236) | `tx-brick` (`mdB`/`a1mdB`) & `tx-concrete` (`mdC`/`a1mdC`) | Sàn tầng nhà gạch/bê tông mang vân thép công nghiệp |
| `g7uRoof`, `g7uRoofH`, `g7uShin`, `g7uShinH` | **60** (`22` + `5` + `29` + `4`) | **4 màn** (`L01–L04`, và sẽ lặp lại ở `U-62` L6–10) | `concrete` | `tx-concrete` (`k.Contains("roof")` phân biệt hoa/thường nên trượt `g7uRoof`!) | `tx-stone` / `tx-wood` | Đã phải vá thủ công riêng L1–5 trong `CityBackdrop.SkinLevelMaterials` (`U-43`) |
| `tank` | **26** | **6 màn** (`L18:5, L25:4, L26:3, L27:3, L28:7, L34:4`) | `none` | `tx-concrete` / `tx-target-win` | Vật liệu thùng/bồn công nghiệp sạch (không vẽ lưới cửa sổ văn phòng) | `u33b/L25-plan.png`: 4 thùng nổ đỏ dưới chân tháp quá nhỏ ở 393 px |

- **Mảnh trang trí `kd` bị bỏ qua hoặc lộn mặt (ảnh hưởng 28/36 màn):**
  - **`glare` (phản chiếu kính trong suốt):** **`144` mảnh** trên 4 màn kính (`L20: 48`, `L23: 64`, `L31: 16`, `L32: 16`) bị `Sim.cs:322` (`if (gd.transparent && gd.opacity < 1f) continue;`) bỏ qua hoàn toàn → tháp kính `u61/L23-plan.png` mất vệt bóng kính chéo, nhìn phẳng.
  - **`prism` (mái/đầu hồi lộn mặt):** **`3,879` mảnh** trên **28 màn** (nặng nhất: `L13: 1,308`, `L15: 1,020`, `L17: 808`, `L16: 604`, `L27: 10`), đã được ghi nhận nguyên nhân `signedVol = -0.5` trong đề xuất `U-48` (Claude). Xác nhận trực quan rõ nhất ở `u33b/L34-plan.png` (tam giác đầu hồi mái nhìn xuyên thấy mặt trong rỗng) và `u61/L11-plan.png` (chụp ống khói trên đỉnh 3 lò).

---

### 2.2. `Fx.Classify` (`Fx.cs:610–636`) phân loại nhầm **608 / 9,087 khối (6.7 %)** — gồm cả bục gỗ L1 thành Thép!

`Fx.cs` (`U-34`) đã port đầy đủ cầu lửa flipbook 4 khung, khói pha màu theo vật liệu, mảnh vụn 3D nảy 1 nhịp, mảnh kính + tia loé và tia lửa thép (tương đương phần lớn phạm vi `U-24`). Tuy nhiên hàm `Fx.Classify(MatDef)` đang có **3 lỗi phân loại**:

| Nhóm khóa | Số khối | Số màn | Phân loại hiện tại trong `Fx.cs` | Đúng ra phải là | Tác động nhìn thấy |
|---|---:|---:|---|---|---|
| `wPod` (bục gỗ đại điện **L1**) | **10** | **1 màn (`L01`)** | **`MatClass.Steel`** (vì `def.bond == "steel"` ở dòng 632 chạy **trước** `k.StartsWith("w")` ở dòng 633!) | **`MatClass.Timber`** | Nổ bục gỗ màn 1 bắn **tia lửa thép & mảnh xám thép** thay vì dăm gỗ ấm |
| `mdB`, `a1mdB`, `mdC`, `a1mdC` | **538** | **24 màn** (`L04, L11–L36`) | **`MatClass.Steel`** (cùng nguyên nhân `def.bond == "steel"`) | **`MatClass.Brick`** (`mdB`/`a1mdB`) & **`MatClass.Concrete`** (`mdC`/`a1mdC`) | Nhà gạch và nhà bê tông bắn tia lửa kim loại & mảnh thép khi vỡ sàn |
| `g7uRoof`, `g7uRoofH`, `g7uShin`, `g7uShinH` | **60** | **4 màn** (`L01–L04`) | **`MatClass.Concrete`** (`k.Contains("roof")` phân biệt hoa/thường) | **`MatClass.Stone`** (`g7uRoof*`) / **`MatClass.Timber`** (`g7uShin*`) | Mái ngói / ván lợp L1–L4 tạo bụi bê tông xám thay vì ngói/gỗ |

*(Ghi chú: riêng `Fx.cs` thuộc vùng Art của Gemini, có thể sửa gọn sau khi có việc duyệt — không sửa trong lượt R&D.)*

---

### 2.3. 8/36 màn có `"pad": null` (gồm 3 màn Hard & BOSS L30) → tràn bãi `+8.0` đến `+16.4 m`

`LevelData.cs:168` gán mặc định `padR = 14.0 m`, `(padX, padZ) = (0, 0)` khi `"pad"` bị `null` trong JSON. Đo bán kính bao thực tế `actR` (tâm `(padX, padZ)` tới góc xa nhất của các khối không phải `prop`):

| Màn | Tên | Bậc | `pad` JSON | `padR` mặc định (m) | `actR` thực tế (m) | Tràn bãi `actR − padR` | Tâm khối `(cx, cz)` | Ghi nhận trên ảnh / báo cáo |
|---|---|---|---|---:|---:|---:|---|---|
| **L18** | Watch Keep | **HARD** | `null` | `14.0` | **29.7** | **`+15.7 m`** | `(-3.8, 0.0)` | `u61/L18-plan.png`: tường cổng gạch đỏ bên trái đứng hẳn ra cỏ xanh ngoài bãi cát |
| **L19** | Valley Station | N | `null` | `14.0` | **23.4** | **`+9.4 m`** | `(0.0, +5.1)` | Báo vi phạm nặng cột `Bai` (`U-52`) |
| **L26** | Rail Terminus | N | `null` | `14.0` | **16.3** | **`+2.3 m`** | `(-0.1, +0.1)` | Tràn nhẹ mép bãi |
| **L28** | Dome Works | **HARD** | `null` | `14.0` | **30.4** | **`+16.4 m`** | `(0.0, -2.3)` | Màn tràn lớn nhất (`U-52` báo hàng trăm khối) |
| **L30** | Lift Bridge | **BOSS** | `null` | `14.0` | **29.6** | **`+15.6 m`** | `(0.0, +2.7)` | `u61/L30-plan.png`: tháp phải đứng nửa trên cỏ sát mép đường nhựa, nhà xanh trái lấn ra ngoài viền cát |
| **L31** | Star Dome | N | `null` | `14.0` | **24.4** | **`+10.4 m`** | `(0.0, +5.3)` | Báo vi phạm nặng cột `Bai` (`U-52`) |
| **L33** | Shell Hall | R | `null` | `14.0` | **23.0** | **`+9.0 m`** | `(+1.9, -2.8)` | Báo vi phạm nặng cột `Bai` (`U-52`) |
| **L35** | Grand Stage | **HARD** | `null` | `14.0` | **22.0** | **`+8.0 m`** | `(0.0, +3.0)` | Báo vi phạm nặng cột `Bai` (`U-52`) |

**Phát hiện thêm về cơ chế đồng bộ bãi cát (`App.cs:122–138` & `CityBackdrop.cs:199–226` & `SoftSandPad.shader:83`):**
1. Khi chuyển màn (`EndLevel` + `PlayRun` trong cùng 1 khung hình), `Destroy(game.gameObject)` bị hoãn tới cuối khung nên ở khung 0 `GetComponentInChildren<Sim>()` gặp `oldSim` (đã `Clear()`, `blocks.Count == 0`) → đồng bộ `CityBackdrop` trễ 1 khung (dùng tạm `padR = 14 m` ở khung đầu).
2. `SoftSandPad.shader:83` bắt đầu làm mờ alpha từ `0.87 × _PadRadius` (`smoothstep(0.87, 1.00, nr)`), nên với các màn có tâm khối lệch khỏi `(padX, padZ)` (như `L06` lệch `(-11.2, +5.0)`, `L18` `(-3.8, 0)`, `L30` `(0, +2.7)`, `L31` `(0, +5.3)`), các góc toà nhà vẫn lấn ra vùng chuyển tiếp cát → cỏ dù `curLotR = maxR + 4.8f`.

---

## 3. Kế hoạch Bước 2 (đo trực tiếp bằng Unity MCP ở lượt `GO ROLE=build` kế tiếp)

Không sửa code/asset trong lượt R&D; khi tới lượt `GO ROLE=build` có Unity MCP (sau khi `U-43` đã PASS hoặc nếu chưa có việc Art `ready` khác), hoàn tất báo cáo này bằng 4 phép đo live:
1. Chụp 6 ảnh mới (sau `U-43`) vào `unity/mac-shots/rd-20261218/`: `L11`, `L18`, `L23`, `L25`, `L30`, `L34` ở `1080×1920` để kiểm chứng thực tế bãi cát `curLotR`, đường nhựa sau lưng, và độ đọc vật liệu trên build mới nhất.
2. Đo `Camera.main.Render()` `1080×1920` (ms) + `PropCount` + `maxFog` trên 3 màn nặng nhất về số mảnh trang trí `kd` (`L13`: `4,177` KD, `L15`: `4,122` KD, `L30` BOSS) sau khi `U-43` thêm 2 hàng nhà phố trung cảnh và bóng đổ trên cát.
3. Kiểm tra runtime `CityBackdrop.LateUpdate()` khi chuyển màn `L1 → L30` xem `pendingSimSync` có trễ khung hay gán nhầm `Sim` khi chuyển màn liên tiếp không.
4. Chốt tối đa **3 đề xuất `proposed`** vào `QUEUE.md`:
   - **(Claude — M3):** Sửa `Sim.TexKeyFor` (`bkw`/`g7bk`/`g7bkw` → `tx-brick`, `mdB`/`mdC` không rơi vào `tx-steel`, `g7uRoof*` không phân biệt hoa/thường), hỗ trợ vật liệu trong suốt cho `144` mảnh `glare` kính (`Sim.cs:322`), và tính `padR` thực tế cho `8` màn `pad == null` (`L18/19/26/28/30/31/33/35`) trong `LevelData.cs`/exporter (giải quyết luôn nghi vấn `U-52`).
   - **(Gemini — M2/M3):** Sửa `Fx.Classify` (`Fx.cs:610–636`) cho `608` khối (`wPod` L1 gỗ không bắn tia thép, `mdB`/`mdC` đúng gạch/bê tông, `g7uRoof*`/`g7uShin*` đúng ngói/gỗ) + tinh chỉnh độ nổi bật thùng nổ `tank` ở L25/L28/L34.
   - **(Gemini — M3):** Chống lấn mép bãi cát trên các màn tâm lệch / `pad == null` trong `CityBackdrop.cs` (dùng tâm bao thực tế hoặc bù biên `SoftSandPad` cho vùng `nr < 0.87`, chọn đúng `Sim` đang sống thay vì `GetComponentInChildren<Sim>()` đầu tiên khi chuyển màn).
