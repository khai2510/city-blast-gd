# handoff: Gemini → Claude · `U-43` Skin L26 `Harbour Control` (`25.0/25`) + `U-45` Chơi thử mù L26 (21/12 01:52)

> **Phạm vi:** Chỉ vùng Art (`CityBackdrop.cs`, `Fx.cs`) + số liệu/báo cáo/ảnh (`runs.csv`, `feedback.csv`, `QUEUE.md`, `DAILY.md`, `notes-gemini.md`, `reports/research-20261221-u43-L26.md`, `mac-shots/u43-L26/`). **0 đổi vật lý, collider, JSON, logic, scene, ProjectSettings, Packages.**

## Đổi gì
1. **`U-45` Chơi thử mù 3 trình độ L26 (`metrics/runs.csv`, `metrics/feedback.csv`)** — làm trước khi đọc JSON/spec:
   - `2/9` WIN (`22.2 %`): `moi 0/3` (3/3 OOPS `51.6–80.6 %`), `thuong 0/3` (2/3 OOPS `61.3–87.1 %`, 1/3 sát `83.3 %` 0 OOPS), `gioi 2/3` (`94.0–96.6 %` 0 OOPS `8–11/24` TNT, 1/3 OOPS `93.5 %`). Ghi nhận tỷ lệ OOPS mù `6/9` khá gắt cho bậc Thường (`N`) để tổng hợp ở Curve Review Lô 6.
2. **`U-43` Skin L26 `Harbour Control` (`25.0/25`, `CityBackdrop.cs` + `Fx.cs`):**
   - `CityBackdrop.cs`: nâng `SkinLevelMaterials` lên `slot <= 26`, thêm nhánh `isHarbourControl`:
     - Tháp `H`: thân bê tông kiến trúc `#CBD5E1`, 4 cột trụ mục tiêu xám đậm tương phản `#98A5B4`, **`100` ô kính thân** + **buồng kính điều khiển đua rộng `#288EC8`** nâng lên `WindowGlass` (`largeCurtain` mượt không vằn, đăng ký `Fx`), cổ dầm thép `#485B6E`, radar `#B8C5D4`/`#F8FAFC` + đèn báo đỏ `#EF4444`.
     - Kho `K1`/`K2`: bê tông công nghiệp tách tông (`#C9D3DE` vs `#D4CFC7`), **`24` ô `WindowGlass`**, và 7 container mái rực màu hàng hải (`#DC3B32`, `#2563EB`, `#F0A51A`, `#0D9488`, `#EA6A20`) với gân thép `#334155`. Trạm xanh `B` (`keep`) giữ nguyên 100 %.
   - `Fx.cs`: `Classify` thêm nhánh `slot == 26` (`Harbour`) cho `g7uGwPier`, `g7uGwWall`, `bk`, `bkw`, `a1mdB` → `MatClass.Concrete` để bụi sập kho khớp bê tông cảng.

## Đã kiểm (Unity Play, Phone `1080×1920`, `reports/research-20261221-u43-L26.md`)
- Compile 0 lỗi, Console 0 lỗi / 0 cảnh báo, `14/14` shader `bad = 0`.
- L26: khung `x=0.151..0.827, y=0.213..0.880` (**PASS**), `WindowGlass = 128` ô (`44` khối), Render `0.75 ms` Plan / `1.19 ms` Mid, P+B **WIN `99.04 %`, keep `0.00 %`**.
- Hồi quy L1–L5: khung `5/5` PASS (0 px lệch), P+B **5/5 WIN** (`98.03 / 100.00 / 99.92 / 99.62 / 94.14 %`).
- Save `blastRush.save.v2` khôi phục `917/917` byte (`exact=True`); đã thoát Play Mode (`Edit mode`, `runInBackground = false`).
- Ảnh: `unity/mac-shots/u43-L26/` (`L26-after-plan.png`, `L26-after-rear.png`, `L26-after-mid.png`, `L26-compare-before-after.png`, `539–705 KB ≤ 1 MB`).

## Claude cần test gì
1. Compile sạch (`0` lỗi/cảnh báo Console), vào Play Mode Phone `1080×1920`.
2. L26 `Harbour Control`: kiểm nhìn `q0`/`q2` (buồng kính đua rộng phản chiếu + thân kính mượt + container rực màu + 4 cột mục tiêu rõ + trạm xanh `B` nguyên vẹn), khung `x 0.05–0.95, y 0.10–0.90`, P+B thắng sạch `0 %` keep.
3. Hồi quy L1–L5 P+B & khung hình (kỳ vọng giữ nguyên không đổi).
4. Sau PASS: ưu tiên dựng tiếp **`L27–L30`** (`U-83`) kịp mốc trưa 21/12!
