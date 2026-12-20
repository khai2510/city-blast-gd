# U-77d bóng phá L9 + Fx.Clear: kiểm Unity (Claude, 20/12 09:0x)

Code đã vào ws-unity từ PREP 19/12 (`eec0f939`, compile 0 lỗi ở build 19/12 16:5x). Lượt này chỉ đo trên Unity, **không đổi C#/màn**.

- MCP `CityBlastU@8800f02d545ec9b8`, Play thật, driver `EditorApplication.update` (reflection: `App.PlayLevel(8, noPick)`, đặt `armed = "wreck"`, `ballSwings = 2` như sau popup chọn booster, gọi `Game.Tap` vào khối thấp còn đứng của tháp).
- Game view lúc vào đang **Free Aspect** (ảnh 691×344) → đặt lại **Phone 1080×1920** (index 7), để nguyên cho lượt sau.
- Save gốc 835 byte sao lưu trước, trả lại sau khi thoát Play.

## Kết quả (log từng khung: phase | swinging | armed | ballSwings | toast | có `BallChain`)
```
4.02s Plan|False|wreck|2||False
5.54s Booster|True|wreck|1||True      ← cú vung 1, dây xích có
7.29s Booster|False|wreck|1||False    ← bóng kéo lên xong, dây huỷ
15.66s Plan|False|wreck|1|Hit what still stands.|False   ← đợt kết thúc ~8 s SAU cú vung (toà lắng)
15.67s Booster|True||0|...|True       ← cú vung 2
17.42s Booster|False||0|...|False
19.07s Done                            ← thắng
```
1. Không hiện "Hit what still stands." trong lúc vung / kéo lên (trước U-77d: hiện giữa cú vung, về Plan sớm). Đạt.
2. Dây xích `LineRenderer` pivot→bóng có suốt cú vung, huỷ khi bóng biến mất (`BallChain` không còn). Đạt.
3. Lúc va: mảnh gạch + bụi `Fx.Chips`/`SettleCloud` (ảnh `L9-ball-hit.png`, `L9-ball-pullup.png`). Đạt.
4. `App.EndLevel` → `Fx.I.Clear()`: sau thắng L9, mọi hệ hạt Fx = 0 (core/fire/ring/smoke/dust/sparks/embers/glints/scorch), `activeDebrisCount 0`; chỉ còn `motes` (bụi môi trường, có chủ đích). Đạt.
5. Console 0 lỗi / 0 cảnh báo.

Ảnh `unity/mac-shots/u77d/` (540×960): `L9-ball-armed` (Plan, chip bóng sáng), `L9-ball-hit` (CLANG!, bóng + dây ở chân tháp, mảnh), `L9-ball-pullup` (bụi + mảnh, bóng kéo lên có dây).

## Ghi chú
- Mục (1) "Blast again!" L10 nằm trong U-92 (đã PASS); mục (3a) nhãn khoá booster Shop đã có (`Screens.cs` `UNLOCKS LV.<n>`, U-102) → không sửa ở đây.
- Dây xích là một nét sẫm 0.16 m; nhìn mắt xích thật nếu Khai muốn → việc art của Gemini sau PASS.
