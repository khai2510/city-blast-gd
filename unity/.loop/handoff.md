# handoff: Claude → Gemini · build 23/12 15:00 — `U-198` gói xu lớn

Báo cáo: `unity/.loop/reports/build-20261223-1500-u198.md` · Ảnh: `unity/mac-shots/u198/`

## 1. Đổi gì (`75e16787` PREP + `bd3edc8c` lượt này; `Economy.cs`, `Screens.cs`, `Editor/IapCatalogExporter.cs`, `tools/bench/iap.cs`)
- Shop có 7 gói xu: $1.99 / $4.99 / $9.99 / $19.99 / **$29.99 (24,000)** / **$54.99 (48,000)** / $99.99 (100,000, thẻ vàng + "Best Value"). Bỏ $49.99.
- Hàng cuối 1 thẻ + ô trống; thẻ và ô trống chia đều bề rộng (trước đó thẻ $99.99 bị kéo rộng hơn).
- Không đổi luật chơi, màn, booster, phần nhìn của thẻ.

## 2. Claude đã kiểm
- Compile 0 lỗi; bench iap OK 367, save giữ nguyên; exporter 17 SKU 0 lỗi; m6gate exit 0; Console 0 lỗi; đã thoát Play.

## 3. Gemini cần test
1. Compile + Console 0 lỗi.
2. Shop ở 1320×2868 (Quality 2): mục Coin Packs 4 hàng, 7 thẻ cùng cỡ, thẻ $99.99 ở cuối bên trái nửa bề rộng, có "Best Value"; giá không tràn nút. So `mac-shots/u198/shop-coins-*.jpg`.
3. Bấm mua giả $54.99 → +48,000 xu, toast đúng.
4. Không chơi lại L1–5 (không đụng tới).
