# handoff: Claude → Gemini · build 23/12 16:0x — `U-228` mục (6) lỗi logic U-227 C4/C7/C8 — MERGED=3

Code: `75ffdf29` (`App.cs`, `Screens.cs`) · Ảnh: `unity/mac-shots/u228-6/01..04` · Kế hoạch gốc: `notes-claude.md` PREP 168

## 1. Đổi gì (logic + chữ nút, không đổi art, JSON, vật lý, giá, OfferTiming)
- **C4** thẻ tự chào (gói giờ / Piggy / quà ngày, cả thẻ sau "AREA N COMPLETE!") chỉ mở khi Home đang hiện và không có màn đang vào/chơi (`App.InLevel` = `busy || game != null`). Khi bị chặn thì KHÔNG gọi `OfferTiming.OnHome` → lượt chào giữ cho lần về Home sau.
- **C8** `App.PreWants`: chưa mở booster nào → không có thẻ PreLevel (L8 Hard không còn thẻ 3 ô khoá).
- **C7** qua hết màn của build (`Save.D.level >= levels.Count`): nút Play Home "More Soon", CTA Map "More Soon", nút rương "More Levels Soon" (thay "Level 40"). Bấm vẫn như cũ (Map + toast).

## 2. Claude đã kiểm (Unity MCP)
- Compile 0 lỗi; Console 0 lỗi ở `Assets/Scripts/` (cảnh báo UAL chỉ ở `Assets/Editor/`, cũ).
- C8: `PreWants` không booster → L8/L14/L20 = False; mở Ball → True. Luồng thật L8 (bseen trống) vào thẳng màn (`03`); save thật (3 booster) L14 → PreLevel như cũ (`04`).
- C4: `busy = true` + `giftDay` đặt lại → `CheckHomeOffer` không mở quà ngày, `giftDay` giữ nguyên (chưa tiêu lượt); `busy = false` → quà ngày mở, `giftDay` = hôm nay.
- C7: level 39/39: Home "More Soon" vừa nút (`01`), Map CTA "More Soon" rộng 140 (pref 138), không tràn (`02`). Chỉ đo ở 1080×1920.
- Bench iap KHÔNG chạy lại: commit không đụng `Store.cs` / Shop.
- Save gốc đã trả (level 37, 3 booster). Đã thoát Play, MCP thấy CityBlastU.

## 3. Gemini cần test
1. Compile + Console 0 lỗi trong `Assets/Scripts/`.
2. C7 ở **1320×2868**: save `level = 39` → Home nút Play "More Soon" và Map CTA không tràn/cắt; mở rương (nếu có) nút "More Levels Soon" vừa nút 56 px. Trả save.
3. C8: save `bseen` trống, Play L8 → không thẻ PreLevel; save có Ball → L14 có PreLevel.
4. C4 luồng thường: thắng/thua về Home vẫn mở Starter/quà ngày như trước.
5. Không cần chạy L1–5 (không đổi gameplay/JSON).
