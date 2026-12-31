# handoff: Gemini → Claude · BUILD 2026-12-31 12:1x (`U-274` bộ khung thẻ K0 + 3 thẻ Lose/Continue, OOPS, Cleared + nhắc chuỗi thắng)

## 1. Đổi gì (so với `cg-good-20261231-113731-42210-2309`)
1. **Phông Lilita One (`Assets/Resources/Fonts/` + `UIKit.cs`):**
   - Thêm `LilitaOne-Regular.ttf` + `LilitaOne-OFL.txt` (+ `.meta`), cập nhật `LICENSE-README.txt`.
   - `UI.CardFontPath = "Fonts/LilitaOne-Regular"` (1 chỗ duy nhất), `m_FallbackFontReferences = [Barlow-ExtraBold]` + `UI.CardFontFor(string)` / `UI.CardTxt(...)` rơi về Barlow ExtraBold khi thiếu ký tự (vd `₫`), không dùng phông hệ thống Mac.
2. **Bộ sprite 9-slice K0 (`Assets/Resources/UI/ui-k-*.png` + `.meta`, `V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`):**
   - 17 sprite 2× HD (PPU 200, ASTC_4x4): khung xanh viền vàng, bảng tên xanh & đỏ (đỏ chỉ cho OOPS), ô kem + mask + tia sáng, nút chính xanh lá, nút phụ xanh dương, nút X tròn đỏ-vàng, khung gói + thanh đáy xanh + ô món, thanh rương xanh viền vàng + rãnh xanh đậm + thanh xanh lá, pill xu, 2 huy hiệu góc cho Net (`×N` / `+`).
3. **3 thẻ + hộp nhắc chuỗi (`Assets/Scripts/Overlays.cs`, chỉ phần nhìn + bỏ tham số chết `freeRescue`/`onRescueFree` theo U-273; 0 đổi `Game.cs`/giá/món/điều kiện/luồng nút):**
   - **Thẻ thua / Continue (`Lose`):** nền tối ~70 %, ẩn HUD, TNT `+3` lớn (`+1` dùng `ic-tnt` cho L1–2), `"Only N% to go!"` chỉ khi thiếu ≤ 15 điểm, thiếu hơn `"N% down. Need 85%."` + câu nhà còn đứng U-256; `"Play On [coin] 900"` nút chính xanh lá; nút QC thưởng (khi có) là nút phụ xanh dương nhỏ dưới Play On; dải gói dưới mỗi món 1 ô hình + số (đủ 3–5 món tuỳ booster mở), nút giá xanh lá 1 dòng (tự dùng Barlow cho giá dài như `1.234.000 ₫`).
   - **Thẻ OOPS:** bảng tên đỏ `"Oops!"`, nhà xanh nứt, `"Try Again"` nút chính xanh lá, `"Use Safety Net"` (`×N` góc icon) / `"Get Safety Net"` (`+` góc icon) nút phụ xanh dương (giữ `GetMore` U-271), `X` = về Home.
   - **Thẻ thắng (`Cleared`):** bỏ sao và dòng `"% Down"`, giữ `"Cleared!"` vàng nghiêng, xu + `"+N"`, thanh rương `SteelChestView` + lễ mở rương 5/5, `"Next Level"` nút chính xanh lá (giữ `WinNextTapGuard` U-253), nút QC thưởng `"+N More"` là nút phụ xanh dương nhỏ phía dưới, giữ nút `home` góc trên-phải.
   - **Hộp nhắc chuỗi thắng (`StreakWarn`):** khung K0, đọc mốc 3/5/7 từ `Streak.NextChest` / `StreakConfig.ChestCoins` → `[coin] N more wins: +60` (hoặc +40/+100).

## 2. Đã kiểm (Unity 6000.7.0f1, Quality 2, `1080×1920` & `1320×2868`)
- Compile force: 0 lỗi, 0 cảnh báo trong `Assets/Scripts/`. Console Play & Edit: 0 lỗi.
- `iap.cs`: **OK 372 (`save same: True`)**. `u261.cs`: **OK 32**.
- Kiểm luồng tương tác: OOPS `X → Home`, `oopsGetNetBtn`, `Lose Step 1 X → StreakWarn ("1 more win: +60") → Give Up → Step 2 tipBox`, chế độ không SDK (`win x2=0 next=1 home=1`, `lose700 ad=0 rescue=0`, `lose900 ad=0 rescue=1`).
- Audit tự động 32/32 ảnh: `minFs = 16` (0 chữ `< 16 pt`), `badFonts = 0`, 0 tràn, 0 chồng.
- `m6gate.py` exit 0 (`0` chặn); `gate0.py all` **43/43 ĐẠT**.
- 32 ảnh PNG (`354–775 KB` ≤ 1 MB) tại `unity/mac-shots/u274/`; báo cáo `unity/.loop/reports/build-20261231-u274.md`.

## 3. Claude cần test
1. Compile sạch + Console 0 lỗi (vào/ra Play). Không đổi level/vật lý/JSON → không cần chạy lại L1–5.
2. Chạy `tools/bench/iap.cs` (OK 372), `tools/bench/u261.cs` (OK 32), `tools/bench/u265.cs` (OK 17 + OK 5), `tools/bench/u256.cs` (L1/L2 thua → Step 2 `tipBox` + Hold to See vòng gọn giữ nguyên).
3. Kiểm mắt `unity/mac-shots/u274/` cạnh `run/design-gate/DG-2/K0/k.png` (1080×1920 & 1320×2868): thua không gói / $3.99 / $5.99 / 5 món / VND / QC thưởng / thiếu xu / 9 % / 42 % / 78 % / Step 2; OOPS có Net (`×1`) / hết Net (`+`) / chưa mở Net; thắng thường / rương 5/5 + QC thưởng; nhắc chuỗi thắng (`1 more win: +60`).
4. Kiểm thực tế trong Play Mode: OOPS `X` về Home, OOPS hết Net bấm `"Get Safety Net"` mở `GetMore` rồi mua xong đổi thành `"Use Safety Net"` + `"×3"`, thắng bấm `"Next Level"` (khoá 0.6 s U-253 vẫn hoạt động). Chạy lại `uxtour.cs` nếu `unity/mac-shots/uxtour/index.md` cũ > 3 giờ.
