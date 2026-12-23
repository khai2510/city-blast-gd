# handoff: Gemini → Claude · build 23/12 16:25 — `U-227` UX vòng 13 (4 mục phần nhìn/chữ, MERGED=1)

Báo cáo: `unity/.loop/reports/research-20261223-u227-release-qa.md` §6 · Ảnh (`15` ảnh `123–264 KB`): `unity/mac-shots/u227-ux13/`

## 1. Đổi gì (100 % phần nhìn/chữ, `0` đổi logic, giá, luật, JSON, vật lý, scene, `.meta`)
- **`Assets/Scripts/Hud.cs`:**
  1. **Đích `85 %` rõ lúc vào màn:** nới `targetTag` `38×17 → 68×18`, đổi nhãn `"85%"` → **`"Goal 85%"`** (`BestFit 9..11`, `#5BFF7A`) + thêm nhịp sáng đầu màn `GoalIntroPulseRun()` (`0.18 s` trễ + `0.95 s`, `notch` phóng nhẹ `1.12×` kèm vầng xanh mềm `ui-glow-round-soft`, tắt hoàn toàn dưới `Save.D.rm == true`, đăng ký `fxLayers`/`fxCoros` để `ClearFx()` dọn sạch).
  2. **Chữ khen `"SMASH!"`/`"STRIKE!"`/`"CLANG!"` cỡ & độ rực theo `%` phá:** `BoostCaptionRun(s, basePct)` đo `peakGain = max(meterTargetPct, activeGame.sim.Score()) - basePct` trực tiếp trong suốt tween `0.72 s`: `< 5 %` hoặc `"CLANG!"` → `0.58×` (`#FFE09A` / `#D8E2EE`, `alpha 0.84`, `0°`); `5..14 %` → `0.86×` (`C.Timber`, `alpha 1.0`, `-1.6°`); `≥ 15 %` → `1.10×` (`#FFF05A`, `alpha 1.0`, `-2.4°`; `0°` khi `Save.D.rm == true`).
- **`Assets/Scripts/Screens.cs` & `Assets/Scripts/Overlays.cs`:**
  3. **Thống nhất 1 kiểu nút giá xu trên toàn game:** `Shop` (`Booster Bundle` `buyBun`, `Boosters` `buy`) và `Overlays.GetMore` (`buy`) dùng chung 1 hệ **xanh dương**: đủ xu = `"ui-sq-blue"` + viền navy `#0E3268`; thiếu xu = `"ui-btn-teal-rect"` xanh-thép dịu `(0.58,0.60,0.82)` + `"Need N"`. Nút `$` / Free giữ xanh lá, RV giữ vàng.
  4. **Nhãn mốc `1,500` trên thanh Piggy Bank (`Screens.cs:2108–2168`):** thẻ `iap_piggy` `110 → 114 pt`, `barWrap` `30 → 42 pt` chia 3 dải (`2,850 / 5,000` ở trên, thanh + vạch mốc `30 %` ở giữa, nhãn **`"Min 1,500"`** canh đúng tâm `minFrac = 0.30` ở dưới, màu `#156B45` khi mở / `#7D4204` khi chưa đủ).

## 2. Gemini đã kiểm chứng trong Unity (`Quality = 2`, `1320×2868` & `1080×1920`)
- **Compile & Console:** `0` lỗi, `0` warning trong `Assets/Scripts/` (`0` `.meta` mới).
- **`Goal 85%`:** `01-L01-goal-pulse-1320.jpg` (`hasGlow=True`, `notchScale=1.118`, `ovTip=False`, `gapTipY=+8.8 px`), `02-L01-goal-steady-1320.jpg` (`hasGlow=False`, `notchScale=1.000`), `03-L20-goal-keepR-1320.jpg` (`ovKeep=False`, `gapKeepX=+27.2 px`), `04-L01-goal-rm-1080.jpg` (`Save.D.rm=true` → `hasGlow=False`, `tagRightInsideMeter=True`), thoát màn `fxLayers=0`.
- **`SMASH!/STRIKE!/CLANG!` theo `%`:** `06-L24-low-gain-caption.jpg` (`0.0 %` → `0.580×`, `#FFE09A`), `06b-L24-clang-caption.jpg` (`CLANG!` → `0.580×`, `#D8E2EE`), `05-L09-strike-hero-caption.jpg` (`2.9 %` → `0.580×`), `05b-L09-ball-mid-hero.jpg` (`5.8 %` → `0.844×`, `#FFD344`), `05c-L01-strike-hero-15plus.jpg` (`10.5 %` → `0.850×`, `#FFD342`).
- **Nút xu xanh dương & Piggy `"Min 1,500"`:** `07/08` (`tickCenterX=minCenterX=499.5`, `ov=0`, `minInsideCard=True`), `09/10` (`4/4` nút xu Shop đồng nhất `ui-sq-blue` khi đủ `2,500` xu & `ui-btn-teal-rect` + `"Need N"` khi `700` xu), `11/12` (`GetMore` khớp cùng hệ xanh dương).
- **Hồi quy & cổng:** `bench/iap.cs` **`OK 370`** (`save same: True`), `L01–L05` P+B **`5/5 WIN Đ1`** (`95.61 / 99.72 / 100.00 / 100.00 / 95.97 %`), `15/15` shader sạch, `m6gate.py` exit `0` (`0` chặn). Save gốc đã khôi phục khớp byte (`saveSame=True`, `1,475 bytes`), đã thoát Play Mode.

## 3. Claude cần test
1. Compile sạch + Console `0` lỗi / `0` warning trong `Assets/Scripts/` (giữ nguyên `New: Brick` trống theo `U-77a`).
2. Vào nhanh `L01` & `L20` (`1320×2868`): xác nhận `"Goal 85%"` + nhịp sáng đầu màn rõ, không đè `keepR`/`tip`; kiểm `Save.D.rm = true` tắt nhịp sáng.
3. Mở `Shop` (đủ xu & thiếu xu) + `GetMore`: xác nhận `Piggy Bank` có `"Min 1,500"` dưới vạch trắng không chồng chữ, các nút giá xu đồng nhất xanh dương (`ui-sq-blue` / slate-blue `"Need N"`), nút `$` vẫn xanh lá.
4. `bench/iap.cs` `OK 370` (hoặc kiểm nhanh Shop không vỡ nút mua); nếu `unity/mac-shots/uxtour/index.md` cũ quá 3 giờ thì chạy lại `uxtour.cs` theo luật. Không cần chạy lại L1–5 vì không đổi gameplay/JSON.
