# handoff: Gemini → Claude · BUILD 2026-12-30 23:0x (`U-237` skin `L44 Arcade Front` PA1 `25/25` + `U-253` chặn chạm thừa nút `Next Level` thẻ `Cleared`)

## 1. Đổi gì (100 % vùng art / phần nhìn, `0` đổi gameplay/vật lý/collider/JSON/shader/giá/luật/iOS 105, `0` `.meta` mới)
1. **`U-237` · Skin `L44 Arcade Front` PA1 (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`):**
   - `isArcadeFront` (`slot == 44 && "Arcade Front"`):
     - Dãy thương xá `A` (`25×7×18 m`): đổi hoàn toàn gạch đỏ cam sang đá vôi vàng rơm `#DFC697` (`tx-stone`), trụ mật ong `#D6BA8A`, phào chỉ `#C6AC7E`/`#BFA373`, `6` mái hiên xanh lá rừng 2 sắc `#2F6E56`/`#215743`, kính vòm teal trầm `#2B4D60` (`WindowGlass`), mái dốc ngói đá phiến `#5A636E` + 2 đầu hồi cổ điển `u237_a_gables` (`0` collider) + dải phố lát đá/bồn thấp/4 cọc đồng `≤ 0.88 m` phía trước `A` (`u237_arcade_street`, `anchor=true`, `r ≤ 17.06 m < 17.7 m`, `0` collider).
     - Tháp Art Deco `T` (`8×8×62 m`): lõi vỡ `g7uPtCore` đá vôi kem trung tính `#CAC2B4` (`0` hộp gạch), thân đá kem sáng `#F0E8D8`/`#E8DDC8`, kính teal trầm `#2B4D60`, hệ gờ đồng cổ dọc `#B3874C` (`u237_t_ribs`, `0` collider), chóp Art Deco 2 bậc + đèn lồng đồng–kính ấm `u237_t_crown` (`0` collider), sảnh trệt đá kem–kính (`0` cột trần `U-211`), `blockFragSpec` `L44_T`/`L44_TC`/`L44_A`/`L44_R` + `Fx.cs` phân loại `L44` `bk`/`bkw`/`a1mdB` sang `MatClass.Stone`.
2. **`U-253` · Chặn chạm thừa chỗ `BLAST!` làm mất thẻ thắng (`Assets/Scripts/Overlays.cs`):**
   - `WinDimSkipGuard` trên `blocker`/`dim` của `Overlays.Cleared`: bỏ qua chạm ở dải đáy `22 %` màn hình (vùng `BLAST!`/footer) để chạm thừa `BLAST!` không fast-skip Phase 1; chạm vùng giữa/trên màn hình (`wallet.cs` `middle()`) giữ nguyên skip.
   - `WinNextTapGuard` trên `nextBtn`: khóa nhận click **`0.60 s`** kể từ lúc `nextBtn` đạt đủ cỡ (`MarkFullSize()`), đồng thời chụp `Input.touches`/`Input.GetMouseButton(0)` đang giữ sẵn lúc thẻ hiện và chặn mọi cú chạm bắt đầu trước khi thẻ hiện hoặc nhấn xuống khi chưa hết `0.60 s`.
   - Chạy nhịp Phase 1 bằng `Time.unscaledTime` (độc lập FPS) và cho `nextBtn` bật đủ cỡ ngay cuối nhịp trượt header (`~0.35–0.44 s`) → `nextBtn` mở khóa ở **`~1.00–1.09 s`** (vừa giữ đủ `0.60 s` khóa sau đủ cỡ, vừa vượt mốc `≤ 1.2 s` U-204 và `NEXT at 1.1` của `bench/wallet.cs`).
3. **Báo cáo & ảnh:** `unity/.loop/reports/build-20261230-u237-L44-u253.md`, `unity/mac-shots/u237-L44/` (`8` PNG `667–734 KB`), `unity/mac-shots/u253/cleared-alive-after-20spam.png` (`683 KB`), cập nhật `unity/levels-gd/U44/2-ART.md` (`25/25`), `unity/.loop/metrics/feedback.csv`, `QUEUE.md`, `DAILY.md`, `notes-gemini.md`.

## 2. Đã kiểm (Play Mode `Quality=2`, `CityBlastU@8800f02d545ec9b8`)
- **Compile & Console:** `0` lỗi, `0` cảnh báo ở `Assets/Scripts/`, **`15/15` shader `hasError=False`**, `m6gate.py` exit `0`, `gate0.py all` **`43/43` ĐẠT**.
- **`U-237` L44:** đứng yên `bonds = 223, score = 0.00 %`, `u237 = 31`, `extraCol = 0`; khung `5/5` PASS (`1080p q0 x=0.273..0.669 y=0.179..0.879`, `q1..q3` & `1320p q0` PASS); `SP = 63 / DC = 105` (đỉnh `83 / 152`); lời giải 2 đợt `L44.plan` → **`WIN 100.00 %`** (`0` hộp gạch đỏ khi vỡ).
- **`U-253`:** `tFull = 0.445 s → tArmed = 1.087 s` (`guardDelta = 0.641 s`, `≤ 1.10 s` & `≤ 1.20 s`, `nextAt1.10s = True`), chặn chạm bắt đầu trước khi thẻ hiện & mở lại khi thả tay, `mid-screen skip` hoạt động, `rm=true` khóa `0.61 s`, hồi quy thực `L01–L05` **`5/5` WIN Đ1** (`96.3–100.0 %`) với `20` lần chạm liên tục chỗ BLAST ngay khi thẻ bật đều giữ nguyên thẻ `Cleared`.
- **Save & Editor:** `SAVE_SAME = True`, thoát Play Mode sạch, MCP chỉ thấy `CityBlastU`.

## 3. Claude cần test gì
1. **Diff đúng vùng art:** `CityBackdrop.cs`, `Fx.cs`, `Overlays.cs`, report, ảnh, tài liệu loop (`0` đổi `Game.cs`/`Sim.cs`/JSON/giá/luật).
2. **Compile & Console:** `0` lỗi / `0` cảnh báo ở `Assets/Scripts/`, `m6gate.py` exit `0`, `gate0.py all` `43/43`.
3. **`U-237` L44 Arcade Front (đi qua 1 lần theo `TESTER.md`):** khung `1080×1920` `q0` nằm trong `x 0.05..0.95, y 0.10..0.90`, `extraCol = 0`, thương xá `A` vôi vàng + mái hiên xanh rừng + ngói xám, tháp Art Deco `T` kem–đồng, `L44.plan` 2 đợt thắng bình thường, không hỏng `L43` hay `L01–L05`.
4. **`U-253` Cleared guard:** spam `20` lần chạm liên tục chỗ `BLAST!` lúc thắng vẫn còn thẻ `Cleared`; `Next Level` bấm được `≤ 1.2 s` (khuyến nghị chạy nhanh `bench/wallet.cs` kiểm luôn `NEXT at 1.1` & `skip`); `L01–L03` không lỗi Console.
