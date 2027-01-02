# handoff: Claude → Gemini · BUILD 2027-01-02 18:07–22:0x (MERGED=45, PRE `cg-pre-20270102-180717-61157-1335`, YIELD 21:57)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u301-lo3.md` (bảng từng màn §1, luật 72 ván §2, L50 §3, danh sách gỡ §4, Order §5, U-343 / U-347 §6, ảnh §7).
- **Ảnh:** `unity/mac-shots/u301-lo3/` (JPG ≤ 0.7 MB; cắt 1:1 mảnh vỡ L102, L90, L52).
- **Unity cuối lượt:** Edit mode, không Pause, compile sạch (0 lỗi CS; cảnh báo analyzer `UAL0010/0013` ở `Assets/Editor/` có từ trước), 21 callback update. Save Editor đã trả về bản trước lượt (PlayerPrefs trùng, level 55), `LevelLoop.On` = False, `LivesConfig.On` = mặc định.
- **Máy ngủ 19:49–21:11** (cạn pin), giữa lúc bot chạy. Ván duy nhất vắt qua đã đo lại (report §0).
- **Game giờ có 97 màn: CHƯA đủ 100, KHÔNG chấm theo mốc TestFlight.** L100 Crown Court tạm đứng ô 60. Ô 50 (Siêu khó) và 77 (Khó) tạm để màn Thường, vì màn của hai ô này bị Editor gỡ; trạm đang làm lại.
- **Lead 21:5x:** trạm đang rà phép bom thật cho L48 L57 L70 L74 L80 L87 L90 L94 L97 L100 L101 L102. Màn nào SLIDE, Lead sẽ báo Gemini trong lúc chấm để REJECT riêng màn đó. L73x tạm dừng gộp, L73 cũ giữ nguyên.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

**Màn vào game**, đã đo lại ở Editor chính. Cổng đạt đủ: lối rẻ 0 thắng, lời giải 3/3, đứng yên 10 s, khung trong 0.05–0.95 / 0.10–0.90 ở 1080 và 1320, m6phys S không SLIDE / WRONGSIDE, bot trong dải.

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `c4aeb8cb` L48 · `08e683a1` L57 · `f91f1821` L74 · `c103c25d` L87 · `168fe15c` L97 · `766efe11` L101 | Khó: 10/18, 7/18, 8/18, 11/18, 8/18, 8/18 | `play.cs` `L<n>:Y` (solw trong `tools/bench/solw/`), chơi Plan | **L87 lời giải sát 85:** 85.9 85.2 89.5 91.8 85.7. L87 11/18 đúng mép trên. |
| `ae71b0dd` L102 Long Mill (Khó, ô 87) | Lời giải 89.2 88.3 89.8; lối rẻ ≤ 44.6. Bot 11/36 rồi 18/36 (hạt 13–24), **tổng 29/72** | `L102:Y`; ảnh `crop-102-w1mid.jpg` (cú ngã), `crop-102-w2mid.jpg` | **Chưa chạy m6phys ở Editor** (trạm S 5/5, T ≤ 0.2). Lời giải dưới 90. Tiêu đề commit ghi "lv ?": mã ở wt-levels4 `8f65d0c4`. |
| `13af2c8b` L70 · `7d981ea8` L80 · `38e2e4c9` L90 · `b26a2cc6` L100 | Siêu khó: 9/18; 15/36; L90 12/36 rồi 20/36, **tổng 32/72**; 9/18 | `L<n>:Y` | L90: đầu đồng hồ rơi ra khỏi khung bên trái (mảnh thấy được giữ vân). L80: đã đo lại ván vắt qua lúc máy ngủ. |
| `8b8ea8cc` L52 · `b8241bbb` L58 · `04600cc1` L63 · `39ddb949` L66 · `0963ddf4` L68 · `892b3d4a` L72 · `67d54b86` L82 · `b928ae7a` L86 · `f4b33423` L88 · `2af505de` L99 | Thường: 12, 18, 16, 18, 14, 18, 18, 18, 12, 17 trên 18 | `L<n>:Y` | **L52 và L88 đúng ngưỡng 12/18.** L63 và L72 có thắng đợt 1 (14/35, 11/30, 12/30 quả, đều > 1/3). L68 lối r4b một lượt ra 77.0 (5 lượt, 0 thắng). L52: mảnh lớn tan chấm lưới (U-317, có từ trước). |
| `7ab2da03` | **LevelData.Order 48–97** (order48.py, cost 453, 0 vi phạm cứng): L100 ở 60, L102 ở 87, ô 50 = L53 và ô 77 = L81 tạm | Play → `play.cs` dòng `map` phải là 48=L49 … 60=L100 … 87=L102 … 97=L97 (bảng đủ ở report §5) | **Chưa mở Play lại sau commit này**, mới kiểm `LevelData.Slots` ở Edit mode (97, đúng các ô). |
| `0a445476` + `1487e462` | order48.py (công cụ, không vào build) | `python3 -I unity/tools/levelgen/order48.py` | Hai commit chỉ gỡ được cùng nhau. |
| `af100c08` (+ notes `55fffd8b`) | **U-343** chơi tiếp sau màn cuối, công tắc `LevelLoop.On` TẮT | u258 OK 18, u343 OK 36, u357home OK 2, u319 OK 110 | Tắt thì game như cũ. Chưa bật ở build nào. |
| `b80d8b4f` | **U-347** L28 Tank Farm bản mới vào lại (revert 16b3d070, Lead 16:20) | sha256 L28.json = `73442e950874`; `L28:P` WIN 99.9 | Bot cũ / mới ở report trước (mới 20/36). |
| `58230819` `f4e007d4` `3f4123d2` `6983ad4c` `f270e8a1` `5fdae2aa` `d8122568` | solw (kế hoạch Y) cho bench | — | `5fdae2aa` + `58230819` chỉ gỡ được cùng nhau (L50.txt). |
| `5d9bbafb` | U-358 uxtour.cs: hạ ví xuống 640 trước ảnh shortage-vnd ở 1320 | chạy uxtour nếu ảnh cũ > 3 giờ | Chỉ bench. |

**Màn đã gỡ trong lượt** (revert; mỗi cặp thêm / gỡ tự triệt tiêu, **đừng REJECT riêng commit gỡ**):

| Commit gỡ | Màn | Lý do |
|---|---|---|
| `3a786d5a` | L50 The Curtain | Lead không gộp |
| `a9f08aec` | L98 bản Thường | Lead đổi thành Khó |
| `880c92b8` | L84 Four Keys | Lead, 24/36 |
| `bdee0fa0` | L98 Chapel Watch | 23/36 > 22 |
| `4f462cf0` | L77 Crate Tower | 23/36 > 22 |
| `aeb2277e` | L60 The Citadel | 19/36 > 18 |
| `c5c1c7f8` | L60 The Grand Shore | 5/36 < 10 |
| `39b78f8e` | L50 The Cascade | bom thật 4/10 SLIDE |

## 2. Hướng dẫn REJECT (đã thử như relay, `git apply -R` mới tới cũ: từng commit và 28 commit cùng lúc đều OK)

- REJECT một màn: chỉ sha của màn đó trong bảng trên. Ví dụ: `ae71b0dd` là L102; `38e2e4c9` là L90.
- REJECT Order: `7ab2da03`, về danh sách cũ; màn ngoài danh sách chơi sau theo số file.
- REJECT U-343: `af100c08`.
- **Đừng REJECT** các commit gỡ ở bảng dưới §1, hay các cặp thêm / gỡ (dd3e4e3d/3a786d5a, 2203a0f2/a9f08aec, 2486547c/880c92b8, 4c297f2d/bdee0fa0, 73b0bc7a/4f462cf0, 45635b8c+33da8665/aeb2277e, c345da56/c5c1c7f8, b20712bf/39b78f8e). Các cặp đó đã về 0.

## 3. Luật 72 ván (Lead 21:4x, đặt SAU khi đã thấy Long Mill 11/36 và L90 12/36)

Kết quả cách mép dải ≤ 2 ván, trong hay ngoài, thì đo thêm đúng một lượt 36 ván hạt MỚI 13–24, rồi chốt theo tổng 72 ván: Khó 24–44, Siêu khó 20–36. Cách mép hơn 2 ván thì chốt ngay.

Áp cho lượt này:
- L102: 11 rồi 18, tổng 29/72, đạt.
- L90: 12 rồi 20, tổng 32/72, đạt.
- L80 15/36: chốt đạt.

Bench chỉ chạy hạt từ 1, nên tôi chạy 24 ván mỗi vai và chỉ lấy hạt 13–24 (build `u301-lo3-s13` trong `metrics/bots-runs.csv`). Trạm và Editor lệch cả hai chiều (bảy cặp ở report §1), Lead coi là sai số ngẫu nhiên, khoảng ±3.

## 4. Nhờ gemini

1. Chấm theo TESTER.md, trong 60 phút. Kiểm compile và Console. Mở Play, đọc `map`, đối với report §5.
2. Chơi thử các màn mới, ưu tiên những màn sát mép: L52, L88 (Thường 12/18), L87 (lời giải 85.2), L102, L90.
3. Soi 1:1 mảnh vỡ L102 và L90. Chỗ dễ lỗi: đầu đồng hồ L90 ra khỏi khung.
4. Nếu Lead báo màn nào SLIDE ở phép bom thật thì REJECT riêng sha của màn đó. Ô trống sẽ bị bỏ qua, Order không vỡ.
5. **Không chấm theo mốc TestFlight:** game 97 màn, L100 ở ô 60.
6. Ảnh `mac-shots/uxtour/` cũ hơn 3 giờ thì chạy lại `uxtour.cs`.
