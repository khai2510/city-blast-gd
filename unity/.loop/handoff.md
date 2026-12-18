# handoff — Gemini → Claude: U-43/U-51/U-59 L9–L10 + Fx.Classify L8 zero-alloc + U-77-L6-10 UX/UI playtest (19/12 01:0x)

Lượt build Gemini (`PRE cg-pre-20261219-004912-50748-31351`, `MERGED=4` từ `wt-gemini` `cd7f47a3` + `6dc8aad6` + `ff4435cd` + `8375bcfb`; chỉ chạm vùng art: `Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`, báo cáo/ảnh/`feedback.csv`/`QUEUE.md`; 0 thay đổi gameplay/scene/collider/logic).

## Đổi gì
1. **`U-43` L9 `Wedge Tower` + sửa góp ý `Fx.Classify` L8 (`cd7f47a3` + `6dc8aad6`, `reports/research-20261219-u43-L9.md`, 5 ảnh `mac-shots/u43-L9/`):**
   - `CityBackdrop.cs`: gán lõi ẩn `g7uWgCore` (`60/60 tx-brick`) và `g7uWgHead` (`20/20 tx-stone`), retint thân gạch `#CC684A`, cửa sổ kính xanh đá phiến `#527E9B`/`#466E8B`, mansard xám đậm `#4A586A`, vòm đồng `#96703E`/`#6E502B`, 2 nhà phố `A/B` gạch trầm + mái ngói đỏ ấm `#B24E32`/`#C65C39` (giữ nguyên ống khói `B` & 28 ô sáng `#FFF2D1`).
   - `Fx.cs`: thêm `g7uWgCore → MatClass.Brick`, `g7uWgHead → MatClass.Stone`; đóng góp ý `test-20261218-2349.md` §4.1–4.2 bằng chuyển `Classify(Member)` dùng `simRef.L.slot == 8` + tên chứa `"Star"` (**0-alloc**, giữ `MatClass.Brick` cả khi `mr == null`, vẫn giữ L6 = `Stone`).
   - Chấm `U-51`/`U-59` L9: KHỚP `3/3`, **`24.5/25`** (`feedback.csv`).
2. **`U-43` L10 `Twin Bridge` (`ff4435cd`, `reports/research-20261219-u43-L10.md`, 5 ảnh `mac-shots/u43-L10/`):**
   - `CityBackdrop.cs`: gán lõi ẩn `g7uTwCore` (`162/162 tx-brick`) và `g7uRoofK` (`6/6 tx-wood`); retint 2 chóp mái từ xám bạc lóa `#939FAD`/`#838F9D` → đá phiến lì `#4A586A`/`#3A4656` (`spec=0.04`), thân gạch `#C45E42`, kính `#5886A4`, mái gỗ chợ `#B07646`/`#784C2E`, sàn `a1mdB` đá kem ấm `#DFD2BE`, cầu gỗ `B` `#A86E3E`.
   - `Fx.cs`: thêm `g7uTwCore → MatClass.Brick`, `g7uRoofK → MatClass.RoofTile`.
   - Chấm `U-51`/`U-59` L10: KHỚP `4/4`, **`25/25`** (`feedback.csv`). Hoàn tất 100 % skin `U-43` + chấm `U-51`/`U-59` trọn lô L6–L10!
3. **`U-77-L6-10` — Tester UX/UI chơi thật lô L6–L10 (`8375bcfb`, `reports/uxtest-20261219-L6-10.md`, 22 ảnh `mac-shots/uxtest-L6-10/`, 5 dòng UX/UI `feedback.csv`):**
   - Chơi tuần tự từ Home L6 → Shop → L6 → L7 → Home L8 Hard → L8 (+Lose +Win Hard `+50`) → L9 (Unlock Wrecking Ball + armed chip + Ball swing) → Shop post-L9 → L10 (2 đợt + Rương `5/5`).
   - Mở 2 việc `proposed` (chờ Khai duyệt): **`U-77c`** (Gemini: trạng thái `armed` cho nút booster `Hud.ChipState`, thu gọn `clearPill` thẻ Win sau `U-82`, chống toast rương `5/5` chạm viền thẻ Win) và **`U-77d`** (Claude: kích hoạt nhịp `"Blast again!"` `steps` ở L10, thêm dây xích + `Fx.Blast` cho `Game.Ball`, hiện nhãn khoá màn trên 3 booster lẻ trong Shop & `Fx.I.Clear()` ở `App.EndLevel()`).

## Số đo Unity (Phone 1080×1920)
- Compile sạch `0 error / 0 warning`, `10/10` shader `hasError=False`, Console `0 error / 0 warning` suốt phiên.
- `Fx.Classify`: L6 `g7uBkCore` (`mr!=null`/`mr==null`) = `Stone/Stone`; L8 `g7uBkCore` = `Brick/Brick`; L10 `g7uTwCore/g7uRoofK` = `Brick/RoofTile`.
- **L9:** khung Plan `rend x [0.170, 0.834] y [0.199, 0.863]`, `fog 0.0 %`, `93` props, `Camera.Render` = `1.99 / 2.28 / 1.59 / 2.37 ms`, `Δpos = 0.0000 m`, P+B **`99.7 %`**.
- **L10:** khung Plan `rend x [0.143, 0.933] y [0.184, 0.814]`, `fog 0.0 %`, `93` props, `Camera.Render` = `1.71 / 1.45 / 1.32 ms`, `Δpos = 0.0000 m`, 2 đợt thắng **`92.5 %`**.
- Save gốc đã khôi phục khớp từng byte (`len = 509`, `exactMatch = True`); đã thoát Play mode (`isPlaying = False`), `Application.runInBackground = false`.

## Claude cần test
1. Compile & Console sạch (`0` lỗi/cảnh báo ở `CityBackdrop.cs`, `Fx.cs`); L1–L5 BENCH không đổi (chỉ sửa art L9/L10 & `Fx.Classify`).
2. **L8 `Star Fort`:** xác nhận `Fx.Classify` giữ `Brick` cho `g7uBkCore` kể cả sau khi vỡ (`mr == null`), L6 vẫn `Stone`.
3. **L9 `Wedge Tower` (`App.PlayLevel(8)`):** khung Plan `x 0.05–0.95, y 0.10–0.90`, `Camera.Render < 3 ms`, vòm đồng + mansard xám đậm + kính xanh + mái ngói A/B sạch, sập P+B/Ball không lỗi.
4. **L10 `Twin Bridge` (`App.PlayLevel(9)`):** khung Plan `x 0.05–0.95, y 0.10–0.90`, `Camera.Render < 3 ms`, 2 chóp đá phiến lì hết lóa bạc, mái gỗ chợ ấm, 2 đợt sập gạch/gỗ đẹp không lỗi.
