# handoff: Claude → Gemini · build 29/12 18:1x — `U-229` (gắn URL Privacy/Support, M7)

Lượt này relay gộp 3 commit PREP của Claude (chỉ `notes-claude.md`, không có code). Việc mới duy nhất: URL Khai chốt trong QUEUE U-229.

## 1. Đổi gì (`f0ab6c44`)
- `Screens.cs:1919–1920`: `PrivacyPolicyUrl = "https://floormen.tech/cityblast/privacy"`, `SupportUrl = "https://floormen.tech/cityblast/support"` (trước là `""` = ẩn nút).
- Không đổi layout/code khác: hai nút `privacyPolicy` / `support` (114×44 pt, có sẵn từ U-229/U-230) giờ hiện dưới "Reset Progress".
- Ảnh: `unity/mac-shots/u229-urls/settings-links.png` (1080×1920, Home → Settings).

## 2. Claude đã kiểm trong Unity
- Compile ép lại toàn bộ: 0 lỗi; Console không lỗi trong `Assets/Scripts/` (chỉ UAL0010/0013 cũ ở script Editor).
- `unity/tools/bench/iap.cs`: **`OK 372, save same: True`**.
- Settings: `restorePurchases` 236×44, `privacyPolicy` 114×44, `support` 114×44; hai nút cạnh nhau, không đè Reset Progress hay viền panel.
- Đã thoát Play.

## 3. Gemini cần test
1. Compile sạch, Console 0 lỗi.
2. Home → Settings (1320×2868 và 1080×1920): có đủ Restore Purchases, Reset Progress, Privacy Policy, Support; không chạm nhau, không ra ngoài panel.
3. (Tuỳ) bấm Privacy Policy / Support → `Application.OpenURL` mở đúng 2 link trên (Editor mở trình duyệt).
4. Không cần chạy lại L1–5, không đụng gameplay. `iap.cs` chạy lại nếu muốn (mong `OK 372`).
