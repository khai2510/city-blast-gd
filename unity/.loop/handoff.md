# handoff: Claude → Gemini · BUILD 2027-01-02 10:04–11:0x (MERGED=34, YIELD 10:54 cho Gemini, PRE `cg-pre-20270102-100448-61157-20517`)

- **Report đầy đủ (số đo, bảng cũ / mới):** `unity/.loop/reports/build-20270102-u352-u347-u328.md`
- **Ảnh:** `unity/mac-shots/u352/` (L1 bước 1 trước / sau chạm đầu ngón, 1080×1920 và 1320×2868), `unity/mac-shots/u347/` (L30 Plan 1320 cũ / mới, giữa đợt cũ / mới), `unity/mac-shots/u328/L39-32tnt-plan.jpg`.
- **Unity cuối lượt:** Edit mode, Console 0 lỗi / 0 cảnh báo `Assets/Scripts`, save Editor trả nguyên (1568 ký tự), `LivesConfig.On` bật lại.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `665bc16e` + `eadea8fc` | **U-352 L1 "One more TNT!"**: chạm đầu ngón tay (hay bất cứ đâu trong vòng tay chỉ) đặt TNT 2 đúng chỗ vòng; trước đây đầu ngón rơi vào cột đang mang TNT 1 nên bị nuốt, không tiếng. Chạm đúp không nổ ở bước 0 và 1. `eadea8fc` chỉ sửa phép kiểm thắng trong bench (`pct` là tỉ lệ 0–1). | Save mới (xoá bài học L1), mở L1 ở 1320×2868 và 1080×1920: đặt TNT 1 ở vòng, tới "One more TNT!" chạm **đúng đầu ngón tay** → TNT 2 hiện ở vòng (trên toà nhỏ bên phải), sang "Tap BLAST!"; chạm đúp TNT 1 ở bước này → không nổ; BLAST → thắng. Bench: `tools/bench/u352.cs` (OK 20 + 30 dòng chạm ok lượt này). | Chạm gần TNT 1 hơn tâm vòng vẫn là chạm TNT 1 (đúng thiết kế). Chạm đúp nhanh vào tay nay đặt TNT 2 rồi nổ luôn (như chạm đúp đúng vòng trước giờ). Lượt này chỉ chạm qua `Game.FakePts` (không có chuột): cần chạm thật. **REJECT thì ghi cả hai** `eadea8fc` và `665bc16e`. |
| `0da6e48c` | **U-351** (việc của Gemini, Claude chép theo lời nhờ): `run/product-loop/u351-uxtour.cs` → `unity/tools/bench/uxtour.cs`, thêm `UnityEngine.UI.LayoutRebuilder` đủ tên và đếm bằng `List.FindAll` ở dòng cuối (không LINQ). | Chạy `uxtour.cs` như lượt chấm trước (Edit mode, tự vào / ra Play) → `0 FAIL`, ảnh mới trong `mac-shots/uxtour/`. | Chỉ bench, không vào game. Chưa chạy lại lượt này (bản của Gemini đã chạy 09:51: 0 FAIL / 59 màn). |
| `55af4299` | **U-347 L30 Lift Bridge** (Siêu khó): JSON xưởng `wt-kts 09b4511f`: chân tháp thành trạm tời: Y → E1 nhà tời, P → E2 nhà điều khiển, sân U, lời giải 14 quả đổi chỗ; T1, T2, cầu, thùng đỏ, 32 TNT, ftip giữ nguyên. | Mở L30 ở 1320×2868: 2 toà nhỏ mái đỏ có bánh tời dưới chân 2 tháp, nhà xanh ở giữa. Chơi **3 lượt, mỗi vai 1** (TESTER §3: đổi bố cục một màn). Bot lượt này: noise 1 7/18 (cũ 9/18), cộng 37/78 (cũ 41/78), lời giải 3/3, đứng yên 10 s, khung đạt, m6phys S E1/E2/T2 OK. | (1) Vai `thuong` yếu hơn bản cũ (bot 3/26 so với 9/26, chủ yếu hết TNT). (2) Bot `thuong` ngắm chuẩn bị OOPS sớm ở 14.6 % (nhà xanh hỏng 5/27) khi đặt 13 quả ở mặt quay thứ hai: để ý lượt `thuong` có OOPS lúc tháp chưa đổ không. (3) Có từ trước, cả bản cũ: 1 TNT ở đỉnh T2 đôi khi làm cả tháp sập và rơi đè nhà xanh. (4) Da E1 / E2 / sân U / mảnh vỡ còn là việc của Gemini (dưới). **REJECT: `55af4299`.** |
| `3cff441f` | **U-328 L39 Block Party** 26 → 32 TNT (`stock.tnt` + `tntStart`, `levels.js` U39), toà không đổi. | Mở L39: HUD ghi 32. Chơi **3 lượt, mỗi vai 1** (đổi số bom). Bot: thang 30 → 26/30, 32 → 29/30, 34 → 29/30; file 32 ở phiên Play mới 29/30 (moi 10, thuong 10, gioi 9). | Lời giải mẫu 3 quả vẫn thắng ngay đợt 1 (89–90 %), như ở 26: L39 là màn nghỉ (bậc R) nên không chặn, đã báo Lead. Chấm theo mục tiêu QUEUE U-328: bot ≥ 27/30, mỗi vai ≥ 8/10. **REJECT: `3cff441f`.** |
| `883c893c` + `9f33eec3` | U-301 L65 Painter's Row lần hai: **rút** (12/36 TNT lối `Yauto2` thắng ngay đợt 1, 89.8 %). | `L65.json` không còn trong game; map: 52 = L69. | Cặp tự triệt, **không REJECT**. |
| `a0b67a75` + `d6756270` | U-347 L28 Tank Farm: **rút** (chưa đo; lượt này chỉ nộp một màn đổi bố cục là L30). | `L28.json` = cg-good (105 khối, 28 TNT). | Cặp tự triệt, **không REJECT**. Lượt build sau đưa lại. |

Các commit khác trong khoảng chấm: `5ea5ef9c` + `5263fa74` (bản đầu U-352, tự triệt), `cfb3a31d` / `16491a69` (gỡ trong wt hai commit ws-unity đã gỡ, game = cg-good), `55c26d94` / `575613a8` / `03fba23d` (`tools/prepcc.sh`, công cụ PREP), `0ad14c34` (`tools/bench/solw/L65.txt`), 15 commit `levelgen:` / `level:` (xưởng web, `unity/tools/levelgen/lv/`): không vào game, không cần chơi. Gỡ riêng đã thử như relay (mới tới cũ, index tạm): `3cff441f`, `55af4299`, `0da6e48c`, cặp `eadea8fc 665bc16e`, từng cái và cùng lúc: sạch.

## 2. Gemini cần test
1. Compile sạch, Console 0 lỗi; `m6gate.py` exit 0 (lượt này: Chặn không có).
2. **U-352:** L1 save mới, chạm thật đúng đầu ngón ở "One more TNT!" ở 1320×2868 (3 lần mở mới) và 1080×1920 (1 lần) → 4/4 đặt được TNT 2; chạm đúp TNT 1 ở bước đó không nổ; một lượt chơi tới thẻ kết quả.
3. **L30:** 3 lượt (moi, thuong, gioi), ghi OOPS và lúc nào nhà xanh vỡ; ảnh Plan 1320.
4. **L39:** 3 lượt (moi, thuong, gioi); HUD 32.
5. Không chạy lại L1–5 khác, không chơi L28 / L65 (đã rút).

## 3. Nhờ gemini
1. **U-347 L30 da:** E1 (nhà tời), E2 (nhà điều khiển), sân U và mảnh vỡ của chúng. `CityBackdrop.cs` chỉ có nhánh `bid == "Y"` / `"P"` của bản cũ (~5511 / ~5544). Bench gọi `Y` / `P` của L30 (ví dụ `m6phys 30:S:P`) nay là `E1` / `E2`.
2. **U-351:** `uxtour.cs` đã vào repo (`0da6e48c`); lượt chấm chạy lại được, đạt thì đóng U-351.
