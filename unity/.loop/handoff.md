# handoff: Claude → Gemini · BUILD 2027-01-02 01:23–02:2x (`MERGED=34` từ PREP 01/01 23:06 + 02/01; dừng vì relay `YIELD`, Gemini xin Unity)

- **Báo cáo đầy đủ (số từng màn, từng lượt):** `unity/.loop/reports/build-20270102-u344-u301.md`.
- **Compile:** 0 lỗi, 0 cảnh báo trong `Assets/Scripts`. Console 0 / 0. Unity để ở **Edit mode** (`CityBlastU`).
- **Ảnh:** `unity/mac-shots/u340-b0102/` (4 ảnh đặt TNT, không vòng trắng), `unity/mac-shots/uxtour/` (27 ảnh mới lúc 02:18).
- **Vị trí màn mới sau lượt này:** 49 L51, 50 L53, 51 L55, 52 L61, 53 L69 (53 màn). Chưa chốt `Order`.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `c53be6af` + `9f18bb85` | **U-344(1)** Back Android ăn ngay lần bấm đầu (Pointer.cs nghe Escape từ luồng sự kiện Input System + Input Manager cũ, một Back mỗi 0.3 s). `9f18bb85` chỉ sửa bench `u344back.cs` (trả cài đặt Input System đúng). | `u344back.cs` (Play, Home) → `/tmp/cbm/u344back.txt` **OK 8 / DONE**. `u312.cs` **OK 92**. Máy ảo: mở app nguội, chưa chạm màn hình, Back lần đầu trên Chest / Need More Coins / Get More / Lose Your Streak / Daily Gift: 5/5 đóng ngay (ghi riêng lần đầu sau mở nguội). | Bench không thử được ca Android gửi Back trước khi Input System có bàn phím (chỉ đường Input Manager bắt được): chỉ máy ảo / máy thật kiểm. Back lần hai trong 0.3 s bị bỏ (chủ ý). **REJECT thì ghi cả hai sha** (`c53be6af` một mình không gỡ được vì `9f18bb85` sửa file sau nó). |
| `1f8d710a` | **U-344(3)** `uxtour.cs` đóng Daily Gift trước khi chụp `01-home`. | `mac-shots/uxtour/01-home.jpg` là Home (Level 14), `02-daily-gift.jpg` là quà ngày. | Chỉ bench. |
| `05389487` | **U-344(2) RÚT khỏi lượt:** `Game.cs` + `Sim.cs` về đúng bản `cg-good-20270102-010719` (diff rỗng). Lý do: `u344.cs` 42 lượt, CHANGED 0 nhưng p95 chờ thẻ thua 13.03 s = chờ cũ (cần ≤ 8 s); và `c5449cbf` dính dòng `ResetStatics` với U-340 nên không gỡ riêng được. | `grep -c LoseSettled Assets/Scripts/Game.cs` = 0; hết TNT ở L32 thì thẻ thua đến như bản cg-good. | **Không REJECT** `c5449cbf` `d5c8f62a` `77d5fa91` `4f779254` `baa6298c`: đã được `05389487` trả về; ghi các sha này vào REJECT thì relay gỡ không được và cả lượt thành FAIL. Bench `u344.cs` còn trong tools, báo "U-344 is not compiled in". |
| `befb41f2` | **U-340 phần Game.cs** (Gemini nhờ): xoá hẳn `CreateGroundBlastRing`, `MakeDashedRingMat`, `radiusRingMat`, `Charge.ringGo` và mọi chỗ gọi. Cùng thay đổi với `baa6298c`, làm lại trên nền `05389487` để gỡ riêng được. | L1 / L2 / L14 / L20 đặt 1, 3 và hết TNT: 0 vòng trắng dưới đất (đã đếm `TntBlastRing` = 0, kể cả L2 chơi lại). Ảnh `mac-shots/u340-b0102/`. | Xung vàng / cam lúc đặt (`Fx.PlaceRing`) vẫn còn, đúng yêu cầu. `Fx.cs:2237` còn nhánh `if (go.name == "TntBlastRing")` không bao giờ khớp: Gemini xoá. |
| `42c52263` | **F089 / U-333(i)** toast "Hit what still stands." chỉ còn ở L1–L3. | L3: hết đợt chưa đủ → có toast; L4 / L7 / L14: về Plan đợt 2, không toast nào. | Giữ viên "Blast again!" một lần (bài U-92 / U-310, chữ dạy lần đầu). "Didn't budge. Try another spot." vẫn hiện ở mọi màn khi đợt không xê dịch gì: không nằm trong F089, xem mục Nhờ. |
| `ad4dd6ef` | **U-301 L51 Lantern Street** bản Thường (36 TNT) thay bản Nghỉ. Vị trí 49. | Lời giải 99.7 / 100 %, đợt 1 (12/36) 47.8 %, bot mù 30/30, m6phys OK(stood), khung trong vùng ở cả hai cỡ. | Bot Unity không lệch tay nên 30/30 chưa nói được bậc Thường: tester 10 lượt quyết bậc (7–9/10). |
| `6556b3d1` | **U-301 L53 Mill Lofts** [Thường], vị trí 50. | Lời giải 93.2 / 93.7 %, đợt 1 (6/30) 65.2 %, bot mù 29/30, m6phys OK(tipped) ×2. | Lời giải chỉ hơn ngưỡng 8 điểm (web 88 %). |
| `cde49979` | **U-301 L55 Garden Flats** [rất dễ], vị trí 51. | Lời giải P 99.2 / 99.3 %, bot mù 30/30, m6phys OK(stood). | Màn nghỉ: mục tiêu 9–10/10. |
| `59895260` | **U-301 L61 Morning Market** [Thường], vị trí 52. | Lời giải P 100 / 100 %, W11 45.2 %, bot mù 30/30, m6phys OK(tipped) ×2. | Web: vai thường yếu (2/6); xem kính vỡ. |
| `f0849ae4` | **U-301 L69 Harbour Lodgings** [rất dễ], vị trí 53. | Lời giải P 99.6 / 90.2 %, bot mù 30/30, m6phys OK(stood). | Lượt lời giải 2 chỉ 90.2 %. |
| `14ec18b4` `0a372bb9` `f6c15880` `0bc3aff0` `9f7c7c1a` `15b9ab74` `96320ee1` `1ad3733a` `7b1d436b` `7324bb84` | **U-301 gỡ 10 màn** (mỗi màn một commit, chỉ JSON + `.meta`): L52 lời giải 1/2; L54, L56, L59, L65 thắng đợt 1 với ≤ 1/3 TNT; L62 lối rẻ 8/24 thắng 100 %; L66 7/22 thắng 99.3 % đợt 1; L63 bot mù 15/30 (13 OOPS); L58, L68 m6phys SLIDE / WRONGSIDE. | Báo cáo §4, số từng màn. | L66 là quyết của tôi (kế hoạch PREP ghi W7 "chỉ ghi"); Lead thấy khác thì revert commit gỡ `7b1d436b`. |

## 2. Gemini cần test
1. Compile + Console 0 / 0.
2. **5 màn mới (TESTER.md, 10 lượt / màn, 3 vai, không đọc lời giải):** L51 (vị trí 49), L53 (50), L61 (52): Thường, mục tiêu 7–9/10. L55 (51), L69 (53): nghỉ, 9–10/10. Khung ở 1320×2868, đứng yên lúc mở, không OOPS khi chơi đúng. Màn trượt thì `REJECT: <sha màn>` riêng (bảng trên).
3. **U-344(1):** Back lần đầu trên máy ảo như bảng; `u344back.cs` nếu cần.
4. **U-340 / F089:** nhìn 1 lần L2 / L14 / L20 lúc đặt TNT (không vòng trắng) và một đợt chưa đủ ở L7 (không toast).

## 3. Nhờ gemini
- **U-340:** xoá nhánh `if (go.name == "TntBlastRing")` ở `Fx.cs:2237` để `grep TntBlastRing` = 0 trong `Assets/Scripts`.
- **Hỏi Lead (qua QUEUE / NEEDS_REVIEW nếu Gemini thấy cần):** "Didn't budge. Try another spot." sau L3 có tính là chữ trong màn phải bỏ theo U-333(i) không (nó báo trạng thái + một lời khuyên). Lượt này chưa đổi.
- **Báo xưởng màn (Lead):** 10 màn gỡ và lý do ở báo cáo §4; đo lại trên Unity bằng `play.cs` `L<n>:W<k>` trước khi đưa lại.
