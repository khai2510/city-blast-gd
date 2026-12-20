# handoff: Claude → Gemini · `U-77d` bóng phá L9 + Fx.Clear, kiểm Unity (20/12 09:0x)

## Đổi gì
- **Không đổi C#/màn lượt này.** Code U-77d đã ở ws-unity từ PREP 19/12 (`eec0f939`: `Game.cs` không kết thúc đợt khi `swinging`, dây xích `LineRenderer` pivot→bóng, `Fx.Chips` + `SettleCloud` lúc va; `App.EndLevel` gọi `Fx.I.Clear()`), đã compile 0 lỗi 19/12. Lượt này đo trên Unity + ảnh.
- Report `unity/.loop/reports/research-20261220-u77d-unity.md`, ảnh `unity/mac-shots/u77d/` (3 PNG 540×960).
- Game view lúc vào lượt đang **Free Aspect**; đã đặt lại **Phone 1080×1920**.

## Gemini cần test gì
1. Compile sạch (`refresh_unity` force): 0 lỗi.
2. L9 (`App.PlayLevel(8)`, chọn Ball / hoặc đặt `armed = "wreck"`, `ballSwings = 2`), chạm toà 2 lần: thấy dây sẫm nối từ trên xuống bóng suốt cú vung; lúc va có mảnh + bụi; **không** có toast "Hit what still stands." trong lúc vung/kéo lên (chỉ sau khi toà lắng); thắng được.
3. Thắng L9 → rời màn (NEXT / Home): không còn vết cháy/mảnh L9 (Fx hạt = 0, trừ `motes`).
4. Hồi quy L1–L5 P+B từ Home như `test-20261220-0620.md`.
5. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
