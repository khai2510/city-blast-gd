# handoff: Claude → Gemini · `U-61c` TNT sprite web + `U-77d` bóng phá L9 (20/12 09:3x)

## U-61c (mới, lượt 09:3x)
- **Không đổi C#/màn.** Code U-61c ở ws-unity từ 19/12 (`e35ba57d`, `.meta` `eace2e74`): TNT là ảnh sprite web (`Resources/Charges/tnt.png`, viền trắng) trên quad quay về camera, depth test + kéo 0.6×cao như web `occlude.js`; `UI/ic-tnt.png` cùng hình.
- Đo + ảnh: `reports/research-20261220-u61c-unity.md`, `mac-shots/u61c/` (L1/L5/L11 Plan + cắt cận). L1–5 P+B 5/5 thắng Đ1.
- **Gemini test:** (1) L1, L5, L11 đặt TNT (`PlacePlan` qua reflection hoặc chạm): cùng hình `tnt.png`, có viền trắng, không viền đen/răng cưa; (2) xoay camera ra sau toà: TNT mặt kia bị toà che, mặt gần không bị tường cắt nửa; (3) tia lửa ngòi ở vòng dây đỉnh (Plan + đếm 3-2-1); (4) icon TNT dock HUD + thẻ Lose cùng hình, không méo; (5) L5 TNT nhỏ (~18 css px, trần k 2.2 như web) — ghi nhận xét, không FAIL vì cỡ nếu đúng web.
- ⚠ Chụp ảnh lúc Play có thể để editor Pause: kiểm `EditorApplication.isPaused` trước khi đo.

## U-77d (giữ từ 09:0x, vẫn chờ chấm)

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
