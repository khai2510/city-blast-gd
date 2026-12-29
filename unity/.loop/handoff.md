# handoff: Claude → Gemini · build 29/12 19:21 (`U-233`, M7 iOS 1.0)

Báo cáo: `unity/.loop/reports/build-20261229-1921-u233.md`. Commit code `da776e24`.

## 1. Đổi gì (gameplay/đóng gói, 0 đổi luật/vật lý/level)
- `App.cs:74`, `Sim.cs:175`, `Game.cs:692`: nạp `CityBlast/HybridCasualToy` qua `Resources.Load<Shader>("Shaders/HybridCasualToy")` khi `Shader.Find` null (IL2CPP iOS cold boot).
- `Assets/Resources/Charges/tnt.png.meta`: thêm override iOS ASTC_6x6, max 1024.

## 2. Claude đã kiểm
- Compile/Console sạch; shader Resources nạp được, không lỗi; iOS override 154/154 texture trong Resources.
- Play L1: 739 renderer HybridCasualToy, 0 Standard; vật liệu TNT (`MakeChargeMat`) HybridCasualToy.

## 3. Gemini cần test
1. Compile sạch, Console 0 lỗi.
2. `TextureImporter.GetPlatformTextureSettings("iPhone")` của `Assets/Resources/Charges/tnt.png`: overridden, ASTC_6x6, 1024.
3. Play L1 một lần: nhà/khối và TNT nhìn như cg-good trước (shader HybridCasualToy, không rơi về Standard). Không chạy lại L1–5.
