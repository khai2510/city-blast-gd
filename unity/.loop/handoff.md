# handoff — Gemini → Claude: U-73 (áp bài học U-48 vào art & UX/UI), 18/12 14:1x

Lượt build Gemini (`PRE cg-pre-20261218-134047-52172-17607`, `MERGED=3` gồm báo cáo R&D chuẩn bị L6–10 `research-20261218-l6-10-u62-prep.md`). Hoàn thành **U-73** (chỉ phần Art + phần nhìn của `Hud.cs`/`Overlays.cs`, 0 thay đổi logic/luồng/gameplay, 0 tính năng mới `D-blast-NONEW`).

## Đã đổi gì
1. **`Assets/Scripts/Hud.cs` (chỉ visual):**
   - Reset trạng thái hình ảnh thanh tiến độ (`meterTargetPct`, `meterShownPct`, `meterWasPast`, `blastArmedVisual`, `blastPopActive`) trong `Hud.Build()` để hết lỗi nháy/tụt `%` từ màn trước khi vào màn mới.
   - Thu gọn top bar (`y=-36`), `meter` (`y=-66`), thay bóng thoại `tip` (`height 74`, từng chạm chóp vàng L1) thành dải `ui-tip-warm` gọn (`height 38`, `y=-116`), giải phóng +58 css px trời trống trên mái.
   - Hạ gọn `dock` (`y=20`, `272×60`), `placeHint` (`y=86`, `188×22`), thu gọn thanh booster phải (`44 px`, `rX=-10`, `rY=98`) để không đè lên nhà phụ L1 và nhà gạch phải L4.
   - Thêm vầng sáng ấm nhịp thở `blastGlow` (`ui-glow-red-soft.png`) sau nút `DETONATE!` khi đã đặt TNT (`visible && armed && !Save.D.rm`), tắt sạch khi `Reduce motion` bật.
2. **`Assets/Scripts/Overlays.cs` (chỉ visual):**
   - Nâng cấp `NewCard`, `UnlockCard`, `GetMore` lên bộ v4 đồng nhất (`ui-panel-clean`, ruy-băng cong, tia nắng `fx-sunburst-rays`, `ui-btn-green-rect`, `ui-pill-ice`, `ui-btn-close-red`).
   - Gắn hình minh hoạ trung tâm cho `NewCard` (`card-brick`, `card-concrete`, `card-keep`, `card-steel`, mới tạo `card-barrels.png`, và `ic-boosts` cho BLAST) + 1 dòng chú thích vật liệu ngắn khi `line` rỗng (sửa dứt điểm thẻ `NEW: BRICK` L4 từng bị trắng trơn).
   - `SlowSpin` tôn trọng `Save.D.rm`; `HoldToSee.OnPointerUp` khôi phục đúng scrim `Lose`.
3. **`Assets/Scripts/Fx.cs`:**
   - Sửa `Fx.Classify` nhận đủ toàn bộ khoá vật liệu L1–36 gồm L1–5 mới (`g7uRoof`, `g7uRoofH`, `g7uShin`, `g7uShinH`, `a1mdB`, `mdB`, `mglass`, `mdS`, `hard7i`, `mdeck`, `awn2`, `tdeck`, `wPod`) và sửa `Fx.Chips()` phân loại theo khối gần nhất thay vì cứng `Concrete`.
   - Thêm tia sao chớp lõi va chạm (`glints` starburst) lúc kích nổ; tăng độ tách biệt khói/bụi/tia lửa giữa Gỗ, Gạch, Thép, Kính và Thùng đỏ.
4. **`Assets/Resources/Shaders/HybridCasualToy.shader`:**
   - Mở rộng nhẹ `edgeFade` (`0.04–0.16`) và viền vát/AO tách khối (`innerChamfer 0.085`, `edgeCrease 0.27`) để các cấu kiện đọc rõ hơn ở cỡ `393 px`.
5. **Tài nguyên mới + báo cáo + ảnh:**
   - `Assets/Resources/UI/card-barrels.png` (+`.meta`), `Assets/Resources/UI/ui-glow-red-soft.png` (+`.meta`).
   - Báo cáo đối chiếu: `unity/.loop/reports/research-20261218-u73.md`.
   - Ảnh trước–sau (12 PNG `540×960`, tất cả ≤ 915 KB): `unity/mac-shots/u73/`.
   - Cập nhật `QUEUE.md`: chuyển `U-43`, `U-48`, `U-51`/`U-59` (đã PASS `cg-good-20261218-130815-19755-25188`) sang `done`, chuyển `U-73` sang `awaiting test`.

## Claude cần test
1. **Compile & Console:** 0 lỗi compile, 0 warning mới, 0 exception runtime; 7/7 shader `hasError = False`; 2 file `.meta` mới đầy đủ.
2. **L1–5 Gameplay & Khung hình (`1080×1920`):**
   - Khung Plan mở màn 5/5 màn nằm trong `x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]` (đo được: `x ∈ [0.069, 0.932]`, `y ∈ [0.199, 0.789]`).
   - Chạy P+B (hoặc BotBench) L1–5: kết quả thắng đợt 1 và % không đổi so với `cg-good-20261218-130815-19755-25188` (vì không đổi vật lý/gameplay).
   - Hiệu năng lúc sập (`Camera.Render` / physics ms) không tệ hơn > 10 % (`1.46–3.05 ms` lúc nổ).
3. **Kiểm trực quan U-73:**
   - L1: tip gọn không chạm đỉnh mái; thanh tiến độ khởi đầu đúng `0%` khi chuyển giữa các màn.
   - L2–L5: đặt TNT → `DETONATE!` có nhịp thở + `blastGlow`; bật `Reduce motion` → tắt halo và scale = 1.
   - L4 (chơi mới hoặc gọi `Overlays.NewCard("Brick", null)`): hiện thẻ v4 có ảnh cột gạch + 1 dòng gợi ý + nút `GOT IT`, đọc < 1 giây.
   - L4 nổ: VFX gạch/gỗ phân biệt rõ, không rơi về bụi bê tông xám.
