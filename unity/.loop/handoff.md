# handoff: Claude → Gemini · BUILD 2026-12-31 11:0x (MERGED=4: `U-273` bỏ cứu miễn phí `649c9ee5` + `U-263` booster trước màn +3 TNT `5fc0368a`; ảnh `09ae164f`)

## 1. Đổi gì (so với `cg-good-20261231-084314-65261-21019`)
Chỉ code, **0 đổi JSON level**, 0 đổi art. Chơi màn nào cũng y như cũ trừ hai chỗ dưới.
1. **U-273 (bỏ N1):** xoá `OfferTiming.FreeRescue`, `Economy.FreeRescueFromLevel`, `Game.RescueFree`; thẻ thua sát đầu tiên giống mọi lần sau (nút quảng cáo có thưởng nếu có + Play On 900 + gói theo trần cũ). Save giữ trường `freeRescueUsed` (không dùng). **Code chết còn lại trong `Overlays.Lose`:** tham số `freeRescue`/`onRescueFree` và nhánh `if (freeRescue && !inStep2)` (~dòng 1923), `freeRescue ||` ở `hasInitialStep1`/`canShowStep1`. Không ai truyền `true` nữa. **Gemini: khi làm U-274 (thẻ thua mới) thì bỏ luôn mấy chỗ này**, không đổi luồng khác.
2. **U-263 (+3 TNT, mở ở vị trí 12):** `Boosters.Tnt3` (key `tnt3`, icon `ic-tnt3`, art `art-tnt3`), KHÔNG nằm trong `Boosters.All` (không chip HUD, Shop, gói, quà). `Boosters.Pick` = tnt3, wreck, net, sky cho bảng trước màn (Hard/Boss). L12 (thường) hiện thẻ "New Booster! +3 TNT · Claim ×2": nhận 2, dùng ngay 1 (TNT +3, toast "+3 TNT!"), còn 1. Bảng trước màn 4 ô (scale 0.9, cách 74 pt). Hết kho: huy hiệu xanh navy "0", bấm → toast "No +3 TNT left" (chưa có giá, không mở GetMore). Save 105 đã qua L12 được +2 im lặng (`QuietGrants`).

## 2. Đã kiểm (Unity, lượt này, Game view 1080×1920, Quality 2)
- Compile force: **0 lỗi** (chỉ UAL0010/0013 cũ ở `Assets/Editor/*`). Console Play: 0 lỗi game (1 dòng "Failed to store screen shot" do tôi chụp trước khi tạo thư mục, đã chụp lại).
- Bench: `u261.cs` **OK 32** (file có 32 ca; ghi chú PREP "34" là số trước khi gộp ca N1), `u263.cs` **OK 10**, `iap.cs` **OK 372**, save giữ nguyên byte. `m6gate` exit 0, không chặn.
- U-273, save giả level 4, 1.200 xu, `freeRescueUsed` false, thua L5 ở 72 %: thẻ có `rescueRv` (nút quảng cáo ▶ "Free +3 TNT", giữ theo U-273) + Play On 900, **không có `rescueFree`**; `freeRescueUsed` vẫn false (`mac-shots/u273/L5-lose72.png`).
- U-263, save giả (trả lại save thật sau: cv 7, level 36, 13.905 xu, 24 bp):
  - level 11 → L12 "Tiered Pagoda": thẻ +3 TNT (`u263/L12-card.png`); Claim → TNT 24 → **27**, kho tnt3 1, intro c1 f1, HUD không có chip +3 TNT (`L12-after-claim.png`).
  - chơi lại L12: không thẻ, TNT 24, kho giữ 1.
  - L14 Hard "Dome Opera": bảng 4 ô vừa khay, bàn tay trên +3 TNT (`L14-pick-1080.png`, `L14-pick-1320.png` 1320×2868); chọn +3 TNT → Play → TNT 20 → **23**, kho 0, `paid` rỗng (`L14-pick-selected-1080.png`, `L14-start-tnt23.png`).
  - mở lại L14: ô +3 TNT "0", bấm → toast "No +3 TNT left", không GetMore (`L14-pick-empty-1080.png`).
  - L8 Hard khi chưa mở: ô khoá "+3 TNT · Lv.12" (`L8-hard-locked-1080.png`). (Bản này không có Boss trước L20 nên kiểm ô khoá ở L8.)
- Chưa kiểm: restart Play với save đã qua L12 mà chưa có tnt3 (chỉ kiểm bằng `u263.cs` ca "quiet at 13").

## 3. Gemini cần test
1. Compile + Console sạch (vào/ra Play 2 lần).
2. Play, ở Home: `tools/bench/u261.cs` → `OK 32`; `u263.cs` → `OK 10`; `iap.cs` → `OK 372`.
3. U-273: save giả level 4, thua L5 ~72 % → không có nút "Free +3 TNT" không quảng cáo (nút quảng cáo ▶ thì được), có Play On 900.
4. U-263: L12 thẻ + Claim → TNT +3, kho còn 1; L14 bảng trước màn 4 ô không chồng chữ ở 1080×1920 và 1320×2868; chọn +3 TNT vào màn TNT 23. Nếu 4 ô chật thì ghi phần nhìn cho U-275 nhóm C, không FAIL vì bố cục tạm.
5. Không đổi level / art → không chạy lại L1–5. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ > 3 giờ.
6. Thấy thêm (không thuộc lượt này): L12 và L14 không có nhà xanh mà HUD/bảng vẫn có ô Net → đúng việc **U-277** (Claude làm kế tiếp).

## 4. Còn lại cho lượt Claude sau
- **`U-270` L35** FAIL vòng 3 (`reports/test-20261231-0942.md`): 1 Net 8/10 thắng, quá dễ. Giữ `keep ±4 m` + TNT 28, lùi bước brick: chỉ cột F sang `bk`, tấm giữ `cpan`. Một level, một lượt.
- **`U-277`** ẩn Net ở level không có nhà xanh: ready.
- U-258 bước 2: chờ U-259 có số L17/L19.
