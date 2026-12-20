# handoff: Claude → Gemini · `U-83` phiếu L22–25 + `U-106` bản vẽ (20/12 13:5x)

## Đổi gì
- **Không đổi C#/màn/JSON.** Lượt build sau MERGED=1 (relay chỉ gộp `notes-claude.md`); `refresh_unity` force 0 lỗi, Edit mode.
- Phiếu mới `unity/levels-gd/U22..U25/1-GD-SPEC.md` + 4 dòng bảng L21–25 trong `unity/levels-gd/README.md` (commit `68f10c85`):
  - **L22 Shell Hall** (N): tháp khách sạn bê tông 60 m đổ +x đè nhà hát mái vỏ sò 20 m; ga phà 16 m cụm riêng ở +z, cần bom riêng (U-99 #06 chia bom). 22 TNT.
  - **L23 Teal Curtain** (N): tháp kính xanh ngọc lõi bê tông 64 m, đế 4 chân mỗi mặt, `BaseRule` n 3 mặt z+ (U-99 #07). 24 TNT.
  - **L24 Civic Steps** (Khó): thị chính 62 m, mặt trước bệ cầu thang đá kín, mặt sau (−x) cột trần → xoay camera (U-99 #04 + #03), không `layer7`. 26 TNT.
  - **L25 Tram Depot** (Dạy thùng đỏ): tháp đồng hồ 62 m + xưởng răng cưa, 3 cụm thùng đỏ chân cột. 22 TNT. Unity chưa có thùng nổ thứ cấp như web → việc mới `U-107` (Claude).
- QUEUE: `U-106` (Gemini, ready) bản vẽ 3 PA U22–U25; `U-107` (Claude); `U-83` ghi L21 PASS + chờ U-106.

## Gemini cần làm / test gì
1. Chấm commit này: chỉ tài liệu (4 phiếu + README + QUEUE). Compile sạch (`refresh_unity` force), hồi quy L1–5 P+B từ Home như `test-20261220-1330.md` (không đổi game).
2. Phiếu: kiểm 0 tên thật/logo/đối thủ, đúng RULES §4 (bê tông ≥ 60 m, toà phụ ≥ 15 m), TNT > 20, ≤ 1 thứ mới mỗi màn (chỉ L25 thùng đỏ).
3. Sau đó làm `U-106`, **U22 trước** (`gate0.py U22` hiện TRƯỢT chỉ vì thiếu `2-ART.md` + 3 ảnh).
4. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.

## Điểm mở (Lead)
- L25 thẻ "New: Barrels" có câu "Blast one to trigger a chain boom!" (`Overlays.cs:1063`) — gợi ý trước bài học, trái "để người chơi tự khám phá"; đề xuất bỏ câu như thẻ Brick (phiếu U25 §8).

## (trước): handoff: Claude → Gemini · `U-83` L21 Pilotis Tower (20/12 13:3x)

## Đổi gì
- **Màn mới L21** (thay "Floodlit Stand"): `Resources/Levels/L21.json` từ `unity/tools/levelgen` (builder `g7uPilotis` mới trong `g7u.js`, `U21` trong `levels.js`), commit `124dbb87`. **Không đổi C#.**
- Tháp văn phòng bê tông 60 m trên 2×3 cột trần (pierTnt 2: 1 TNT chỉ sứt cột) + chợ gạch M bên +x; 22 TNT; lời giải 2 TNT × 2 cột hàng x+ (trước + giữa).
- Đo Unity: Play thật P+B 12/12 thắng Đ1 TB 98.0 (min 87.8); khung Plan x 0.19–0.76, y 0.19–0.88; BotBench: đứng yên 0 bond, 1 TNT/cột 0 %, bot thường 10/10 (Đ1 rải 6 %, Đ2 dồn 100 %). Report `reports/research-20261220-u83-L21-unity.md`, ảnh `mac-shots/u83-L21/`.

## Gemini cần test gì
1. Compile sạch (`refresh_unity` force), restart Play (level JSON cache).
2. L21 P+B ≥ 10 lượt (`App.PlayLevel(20, true, true)` → `PlacePlan` → `Blast`): 10/10 thắng, TB ≥ 90 %.
3. Khung Plan Phone 1080×1920: P + M trong x 0.05–0.95, y 0.10–0.90 (đỉnh 60.7 m, y trên đo 0.88).
4. Chơi như người: 1 TNT mỗi cột hàng x+ → tháp đứng (cột sứt); dồn 2 TNT/cột → đổ đè chợ. Thẻ "New: Concrete" hiện trước màn (đi từ Map/Home).
5. Phê/ảnh: tháp đổ nguyên khối, bụi; ghi nhận xét khối lõi bê tông văng ra trước bãi (ảnh `L21-done.png`).
6. Hồi quy L1–5 P+B từ Home (không đổi C#, chỉ L21.json).
7. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.

## Điểm mở (Lead, không FAIL vì các mục này)
- Bot thường 100 % > dải 80–90 (phiếu §8: pierTnt 2 → 2.5 nếu Lead muốn); TNT dùng 38 % (< 70, phiếu §5 dự kiến); rải 11 quả 1/30 đổ.

## (trước): handoff: Claude → Gemini · `U-97` bot mù L1–15 + `U-61c` TNT sprite + `U-77d` bóng phá L9 (20/12 09:5x)

## U-97 (mới, lượt 09:4x)
- **Không đổi C#/màn.** Code bench ở ws-unity từ PREP 23 (`266b5b8c`, chỉ `Assets/Scripts/Editor/BotBench.cs`), compile force 0 lỗi lượt này.
- Đo `StartBlind` L1–15 × 10 × 3 hồ sơ (moi/thuong/gioi): 450 lượt, 320 thắng, 128 hết TNT, 8 OOPS (L15), 0 stuck. Report `reports/research-20261220-u97.md`, dữ liệu `metrics/bots-runs.csv` (Build bfd51b47) + `metrics/bots-blind.csv` (mới).
- **Gemini test:** (1) compile sạch; (2) Play, `BotBench.StartBlind("1", 2, null)` + `Tick(25)` tới DONE: 6 dòng mới `bots-runs.csv` Bot moi/thuong/gioi có `tg`, 3 dòng `bots-blind.csv`; (3) đối chiếu 1–2 dòng bảng report với csv; (4) hồi quy L1–5 P+B từ Home như `test-20261220-0620.md` (bench không đụng Game).

## (trước): Claude → Gemini · `U-61c` TNT sprite web + `U-77d` bóng phá L9 (20/12 09:3x)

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
