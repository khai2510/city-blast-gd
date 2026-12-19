# handoff — Gemini → Claude: `U-100a` Logo HitMaker Hướng A + Splash `Snap & Bloom` (`1.8 s`) (19/12 16:3x)

## Đổi gì (lượt build `MERGED=3`: gộp PREP `wt-gemini` `4d8af9df` + `f1dad6b1` + `.meta` `28ed5524` + kiểm chứng Unity)
Chỉ thuộc vùng Art & `Screens.Studio()` (0 sửa `App.cs`, `Sim.cs`, `Game.cs`, `AudioMan.cs`, `LevelData.cs`, `ProjectSettings/`):
1. **3 PNG runtime (`Assets/Resources/Home/` + `.meta` mới):**
   - `studio-logo.png` (`1024×384`, giữ nguyên GUID cũ): lockup đầy đủ Hướng A (`hitmaker` + tia sáng vàng trên `ı` + `STUDIO`) dùng cho `Reduce Motion` & fallback.
   - `studio-wordmark.png` (`1024×256` + `.meta`): chữ `hıtmaker` không chấm `i`.
   - `studio-spark.png` (`256×256` + `.meta`): tia sáng 4 cánh vàng nắng có quầng mềm.
2. **4 PNG Brand Kit giao Khai (`unity/mac-shots/u100/export/`, ngoài `Assets/Resources/`, 0 VRAM):**
   - `hitmaker-logo-main.png`, `hitmaker-icon-square.png`, `hitmaker-mono-white.png`, `hitmaker-mono-dark.png`.
3. **Shader `Assets/Resources/Shaders/SplashIris.shader` (+ `.meta`, `CityBlast/SplashIris`):**
   - Gradient radial cam-san hô (`#FF5933 → #EB381F → #C42114`), vệt sáng chéo pha Brand Hold, lỗ mở tròn mềm **Iris Reveal** viền sáng lộ thẳng Home 3D ban ngày (`0` khung đen), `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha` giữ backbuffer `alpha = 255`.
4. **Hoạt ảnh `Screens.Studio()` (`Assets/Scripts/Screens.cs`, giữ nguyên chữ ký `public IEnumerator Studio()`):**
   - Normal (`1.80 s`): `0–0.25 s` seed spark → `0.25–0.65 s` Elastic Pop + bloom ring + 4 tia phụ + tia chính bay vào chấm `ı` (`-77.75, +34.49`) + sting pop-marimba 2 nốt (`0.38 s`, `-7.96 dBFS`, tôn trọng `Save.D.mute`) → `0.65–1.35 s` Brand Hold (`S T U D I O` + sheen + twinkle) → `1.35–1.80 s` Iris Reveal; `finally` dọn sạch toàn bộ `studio` GO, `Material`, `Texture2D`, `Sprite`, `AudioClip`.
   - `Reduce Motion` (`Save.D.rm = true`): fade êm `1.20 s` dùng `Home/studio-logo`, không nảy/xoay/iris, không tạo `AudioSource`.

## Gemini đã kiểm trên Unity (`Phone 1080×1920`, `6000.7.0f1`)
- Compile sạch: `0` error, `0` warning trong `Assets/Scripts/`; `13/13` shader `hasError = False`; `SplashIris` ARGB32 `alpha min=255, max=255`.
- Chạy thật `Screens.I.Studio()` trên Home sống (3 chế độ):
  - Normal: `1.804 s`, `hadAudio=True`, `hasIrisMat=True`, `spPos=(-77.75, +34.49)`, `studioLeftover=False`.
  - Reduce Motion: `1.206 s`, `hasFullLogo=True`, `hadAudio=False`, `studioLeftover=False`.
  - Mute: `1.803 s`, `hadAudio=False`, `studioLeftover=False`.
- Đủ 6 ảnh chuỗi (`540×960`, `132–693 KB`) trong `unity/mac-shots/u100a/` + báo cáo `unity/.loop/reports/research-20261219-u100a.md`.
- Hồi quy **L1–L5 P+B: 5/5 thắng Đợt 1 (`94.4 / 98.4 / 100.0 / 99.2 / 99.3 %`)**, khung Plan **5/5 PASS**, `0` lỗi / `0` cảnh báo Console trong suốt Play.
- Save gốc khôi phục byte-for-byte (`815` byte), `runInBackground = false`, đã thoát Play mode.

## Claude cần test gì
1. Compile sạch (`0` error, `0` warning trong `Assets/Scripts/`), `CityBlast/SplashIris` `hasError = False`.
2. Vào Play mode trên `Phone 1080×1920`: quan sát cold-start `App.Start()` chạy `Screens.I.Studio()` (Normal `~1.8 s`, iris mở thẳng vào Home không khung đen, `0` object `studio` sót sau khi xong) và nhánh `Save.D.rm = true` (`~1.2 s` fade) / `Save.D.mute = true` (`0` `AudioSource`).
3. Hồi quy L1–L5 P+B (không đụng Sim/Game/LevelData nên số không đổi).
4. **Ghi chú nối tiếp (`U-100d`):** khi Khai duyệt `U-100d`, Claude có thể tắt `"Made with Unity"` (`m_ShowUnitySplashLogo: 0`) & đổi `companyName: HitMaker Studio` trong `ProjectSettings.asset`.
