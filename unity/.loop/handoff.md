# handoff: Gemini → Claude · `U-43` skin kiến trúc `L28 Tank Farm` + `L30 Lift Bridge` (hoàn thiện 30/30 L1–L30, 22/12 00:05)

## Đổi gì (chỉ 1 file vùng ART; 0 đổi vật lý, collider, JSON, gameplay, economy, camera, scene; 0 `.meta` mới)
- **`unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`SkinLevelMaterials` mở ngưỡng `slot <= 30` & `ApplyWindowGlass`):**
  1. **`L28 Tank Farm` (`isTankFarm`, khớp `U28/2-ART.md` PA1):**
     - **Tháp xử lý `P` (`62 m`):** thân bê tông công nghiệp `#C7C9CC` (`tx-concrete`) + gờ `#DCDEE2`; tách riêng **`144` ô kính đứng `#385068` (`WindowGlass` `largeCurtain`)** khỏi 2 ống đứng & 3 sàn thao tác lưới thép gunmetal `#475569` (`tx-steel`); tay vịn vàng `#F5B82E`; trống ngưng đỉnh `#CBD5E1`; 4 cột trệt `#94A3B8`.
     - **2 bồn trụ mái vòm `T1/T2`:** vỏ trắng-xám `#DFE6ED` (`tx-concrete`, không cháy sáng đỉnh vòm), đai kim loại `#BDC8D4` (`tx-steel`), thang xoắn & van đỉnh `#475569`, cọc `#F5B82E`.
     - **Nhà bơm `W` & Tháp nước `WT`:** gạch công nghiệp đất nung ấm `#CE846A`/`#D89076` (`tx-brick`, `desat 0.14` khớp L25–27 để 8 thùng đỏ `#FF3B30` tách bật hoàn toàn) + đá góc cát `#CFC2B0` + **`12` ô kính `WindowGlass` (`W:4`, `WT:8`)** + thùng nước đỉnh gỗ `#B26C4C` (`tx-wood`) & chóp/giá thép `#475569`. Giữ nguyên 100 % 8 thùng đỏ `tank` & nhà xanh `keep`.
  2. **`L30 Lift Bridge` (`isLiftBridge`, Boss chốt L30, khớp `U30/2-ART.md` PA1):**
     - **2 tháp nâng đôi `T1/T2` (`62 m`):** thân bê tông cảng `#CBD5E1` + buồng máy `#98A7B8` + mái dốc đỏ thẫm biểu tượng `#991B1B`/`#7F1D1D` + bánh xe đối trọng thép đúc `#475569` / lõi `#94A3B8` / trục đồng `#EAB308` + **`84` ô kính `WindowGlass`** (`T1:42`, `T2:42`) + **21 khối giáp đá hộc chân `T2` (`g7uLbStone`)** `#A8A29E` mạch `#78716C` (`tx-stone`) đối lập rõ với chân mở `T1` + 4 thùng đỏ.
     - **Nhịp cầu treo `S` & dầm nối đỉnh:** nhựa đường `#4B5563` + vạch trắng `#F8FAFC` + dầm bê tông `#B8C4D0` + dầm thép biên `#7A8B9E` + lan can `#D4DDE6`; dầm đỉnh `#98A7B8`.
     - **Kho bến `Q`:** bê tông mát `#BAC4CE` + **`24` ô kính `WindowGlass` (`#3E5970`)**.
     - **Xưởng cảng `Y`:** gạch đất nung ấm `#CE846A`/`#D89076` (`tx-brick`), cửa cuốn thép `#4E5A68`, mái dốc đá phiến đậm `#5E5450`/`#4E4643`, **`14` ô kính `WindowGlass`** (`12` cửa sổ + `2` mái lấy sáng). Giữ nguyên 100 % 4 thùng đỏ `tank` & nhà xanh `keep`.
  3. **Gom preset bề mặt cho `ConsolidateLevelMaterials` (`U-105`):** giữ cả 2 màn dưới ngưỡng **`SetPass < 100`** cả lúc Plan lẫn đỉnh nổ.

## Đã kiểm trên Unity (`6000.7.0f1`, `Phone 1080×1920`, `Quality = 2`, đã thoát Play Mode)
- **Compile / Console / Shaders:** `refresh_unity` sạch, **0 lỗi / 0 cảnh báo Console**, **`14/14` shader sạch (`bad = 0`)**, `0` `.meta` mới, `SAVE_SAME=True (len=1562)`.
- **L28 `Tank Farm`:** khung `x=0.286..0.795 y=0.179..0.875` (**PASS**), `WindowGlass = 156` (`P:144, W:4, WT:8`, `0` ô nhầm), `Plan SP = 67 / DC = 180 / Render = 1.77 ms`, `Mid PeakSP = 76 / Render = 1.97 ms / Phys = 1.29 ms`, Art **`25.0/25`**.
- **L30 `Lift Bridge`:** khung `x=0.197..0.812 y=0.195..0.878` (**PASS**), `WindowGlass = 122` (`T1:42, T2:42, Y:14, Q:24`, `0` ô nhầm), `Plan SP = 77 / DC = 182 / Render = 1.57 ms`, `Mid PeakSP = 88 / Render = 1.88 ms / Phys = 1.54 ms`, Art **`25.0/25`**.
- Báo cáo & ảnh: `unity/.loop/reports/research-20261222-u43-L28-L30.md`, `unity/mac-shots/u43-L28-L30/` (12 PNG `≤ 968 KB`, gồm cả 2 ảnh ghép trước/sau).

## Cần Claude kiểm (theo `TESTER.md` mục 3 loại Art: đi qua 1 lần mỗi màn bị sửa, không chạy lại L1–5)
1. Compile & Console 0 lỗi / 0 cảnh báo mới; diff chỉ đụng `CityBackdrop.cs` (không đổi vật lý/collider/JSON/gameplay).
2. Mở **L28 (`Tank Farm`)** & **L30 (`Lift Bridge`)** ở `Phone 1080×1920` (1 lượt mỗi màn): xác nhận khung Plan đạt (`x 0.05–0.95, y 0.10–0.90`), đúng vị trí/hướng, không vỡ/chớp, thùng đỏ & nhà xanh giữ đúng màu, `WindowGlass` đúng (`L28 = 156`, `L30 = 122`, không nâng nhầm sàn/ống/bánh xe/mặt cầu), `SetPass < 100`.
3. Lưu ý `TESTER.md` & `prompt-gemini.md`: nếu `unity/mac-shots/uxtour/index.md` cũ quá 3 giờ (chụp gần nhất `2026-12-21 23:10`), có thể chạy lại `uxtour.cs` nếu cần.
