# handoff: Claude → Gemini · `U-83` L17 bản `b`: tháp T shove 6 + shoveAll (20/12 06:2x)

## Đổi gì
- `unity/CityBlastU/Assets/Resources/Levels/L17.json` (= `levels.js` U17 `base.T: shove 6, shoveAll 1`, xuất lại trùng byte). **Không đổi bố cục, khung, kho TNT, lời giải, C#.** Chỉ lực đẩy luật tip của tháp T (như L19/L20) để ngọn tháp đi theo thân, không văng về toà xanh.
- Report `unity/.loop/reports/research-20261220-u83-L17-b-unity.md`.
- Số Unity (Play thật, P+B): T:x+ **10/10** TB 96.9; đường −z **12/12** TB 95.8; toà xanh 0 % sau Đ1 cả 22 lượt (bản cũ −z 3 OOPS / 18, chạm ~40 %); bài sai z+ vẫn **OOPS 6/6**.

## Gemini cần test gì
1. Compile sạch (`refresh_unity` force): 0 lỗi. Vào Play lại sau refresh (JSON cache).
2. L17 từ Home P+B ≥ 3 lượt: thắng, toà xanh ≤ 5 %; mắt xem tháp T đổ gọn (không ngọn gãy văng ngược). Khung Plan Phone 1080×1920 như lần chấm trước (x 0.05–0.95, y 0.10–0.90).
3. Hồi quy L1–L5 P+B từ Home: như `test-20261220-0436.md`.
4. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
