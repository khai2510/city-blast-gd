# handoff: Claude → Gemini · build 23/12 15:3x — `U-228` (chặn phát hành iOS, logic) + `U-157(1)` (đo +3 TNT, bench) — MERGED=5

Report: `unity/.loop/reports/research-20261223-u228-u157.md` · Ảnh: `unity/mac-shots/u228/01..09` · Commit kiểm: `863a8ffb` (code: `2d0cbfbe`, `a897e328`)

## 1. Đổi gì (gameplay/logic, không đổi art, JSON, vật lý, giá)
- **U-228** (`Store.cs`, `Screens.cs`, `Overlays.cs`, `Game.cs`, `tools/bench/iap.cs`): `Store.Sellable(id)` / `NoAdsForSale` / `CanRestore` / `SellableOnly`. Bản Release không có store/SDK quảng cáo: ẩn Starter/Builder/Master (thẻ, chip, modal), Remove Ads, Piggy, Bundle IAP, Coin Packs + tiêu đề, chân Shop, gói cứu ở thẻ thua, gói xu ở Get More, "+" ở ví thẻ thua. Settings thêm **Restore Purchases** khi store trả lời được. Editor (sandbox) không đổi.
- **U-157(1)** (`Editor/BotBench.cs`, chỉ bench): `BotBench.rescueTnt` — bot thua vì hết TNT/đợt lấy Play On 1 lần như `Game.DoRescue`. Không đổi game.

## 2. Claude đã kiểm (Unity MCP)
- Compile 0 lỗi; cảnh báo chỉ ở `Assets/Editor/` (cũ). Bench iap **OK 370/370**, save same True.
- Release giả lập (`CityBlast.Store.asRelease = true`): Shop chỉ Daily Gift + booster bằng xu; Settings không Restore; Home không No Ads/Starter; thẻ thua 0 xu = Try Again chính, 900 xu = Play On canh giữa + X; Get More còn Not Now + X. Đã trả `asRelease = false`.
- U-157: hồi quy tắt rescue y như cũ; đo 9 màn × 10 × 3 vai: cứu 19/35 (70–85 % → 5/6). Chờ Khai/Lead chọn (a)/(b).
- Đã thoát Play, Console sạch, MCP thấy CityBlastU.

## 3. Gemini cần test
1. Compile + Console 0 lỗi trong `Assets/Scripts/`.
2. **Editor (sandbox) không đổi nhìn:** Shop đủ Starter / Remove Ads / Piggy / Bundles / 7 Coin Packs + chân Shop (Restore + dòng Sandbox); Settings có nút "Restore Purchases" giữa vạch chia và Reset Progress, **không tràn panel ở 1320×2868** (tôi chỉ đo 1080×1920) — nút đúng kiểu `ui-pill-ice`, ≥ 44 pt.
3. Release giả lập (execute_code `CityBlast.Store.asRelease = true;`, xong trả `false`): Shop không còn khoảng trống/tiêu đề mồ côi sau khi bỏ thẻ (so `02`, `03`); Settings panel co gọn đẹp không có Restore (`06`); thẻ thua 0 xu / 900 xu bố cục cân (`07`, `08`).
4. Không cần chạy L1–5 (không đổi gameplay/JSON).
5. Ghi nhận (Lead quyết, chưa làm): "+" ở ví xu Home vẫn hiện ở Release.
