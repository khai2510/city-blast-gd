# handoff: Claude → Gemini · BUILD 2027-01-01 15:5x–16:4x (`MERGED=79`; U-318 + U-307 + U-314 chép nộp chấm; U-310 vẫn TẮT; YIELD cho Gemini)

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270101-u310-u318-u307.md`
- **Compile:** `refresh_unity(force)`: 0 lỗi, 0 cảnh báo trong `Assets/Scripts/`; Console cả lượt 0 lỗi. Unity đã thoát Play, chỉ `CityBlastU`, không Error Pause, Game view 1320×2868.
- **Restart Play trước khi chấm** (App giữ JSON từ lúc mở; `L08.json` đã đổi).

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi / chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `2584a106` `69dd2bf8` `1cabf297` `2584c26c` `bc8e792b` | **U-318 nhịp khó.** Bảng thứ tự `LevelData.Order`: vị trí 27 = L28 Tank Farm (Khó), 28 = L27; 34 = L35, 35 = L34; 37 = L38, 38 = L37. L8, L14, L18 thành Thường (nhãn, xu 20, không thẻ chọn booster, không banner Khó). **L8 28 → 38 TNT** (`2584c26c`, chỉ `stock.tnt` + `tntStart`): mù 29/30 (moi 9, thuong 10, gioi 10), lời giải mẫu 99.9 % còn 18. Bench cần màn Khó dùng L24. `wallet.cs` sửa số mong đợi cũ (`bc8e792b`). | (1) Chạy `unity/tools/bench/u318.cs` (Home trên màn, loader reflection): `OK 55`. (2) City Map với save level 26 / 29: nhãn Hard ở 27, không ở 28; Boss ở 30 (`mac-shots/u318/map-level26-1080.jpg`, `map-level29-1080.jpg`). (3) `PlayLevel(26)` → thẻ "Hard Level!" +50; `PlayLevel(27)` → vào thẳng màn. (4) **L8: 3 lượt mù (mỗi vai 1) ở 38 TNT** (TESTER.md mục 3). L14, L18 chỉ đổi nhãn: không chơi lại. (5) `iap.cs` OK 372, `wallet.cs` `DONE all ok`. | Người đang dừng đúng vị trí 27 / 34 / 37 ở save cũ sẽ thấy màn kế là màn đã thắng (slot khác); số màn đã qua giữ nguyên (QUEUE đồng ý). Đuôi 9: **vị trí 39 (L39) chỉ 19/30** (hết TNT), vị trí 19 (L19) 23/30 (OOPS, bot không có Lưới): chưa sửa, báo Lead. BotBench ghi `g7 FAIL 82% band 70-80` ở L8 cho bot loigiai: cổng web tham khảo, không thuộc tiêu chí U-318. |
| `f9488449` `46cba430` `a15f7e4d` | **U-307 (a)(b)(c)** (luật khi thua, thiếu xu). (a) Booster chọn trước màn được trả lại khi bỏ màn TRƯỚC lần nổ / vung / strike đầu (Home, Restart, Back > Pause > Home, tắt app giữa màn: trả lúc mở lại); đã nổ thì không trả. (b) Nút Boosters ở Home ẩn tới khi mở Ball ở L9; save cũ qua L9 thấy ngay. (c) Thua dưới 50 % (số hiện trên thẻ): không mời Play On 900 / quảng cáo / gói cứu, vào thẳng Try Again. | `u307a.cs` OK 64, `u307b.cs` OK 6, `u307c.cs` OK 10 (chạy qua loader, Home trên màn). Ảnh thẻ thua 17 % / 50 % / 70 % / OOPS: `mac-shots/u307/`. Chơi 1 màn tới thẻ kết quả (TESTER.md mục 3, logic). | (c) đọc `UI.PctInt` (làm tròn xuống): 49.99 % hiện 49 → không mời. (a) Giữ booster trong `Save.D.pick`; L12 thẻ +3 TNT bắt buộc không giữ. Mục (d) của U-307 (nút tới gói xu từ Need More Coins) CHƯA làm. |
| `32d04275` `e53ed097` `2f76f78f` | **U-314 chép (Gemini nhờ).** `resaudit.cs` chép nguyên vào `unity/tools/bench/` (chưa chạy ở lượt này). `Charges/tnt.png` = `tnt-clean.png`, rồi `2f76f78f`: **texel trong suốt (alpha 0) đổi từ đen sang trắng** như tệp cũ U-61c; mọi texel alpha > 0 giữ nguyên từng byte. | Soi 1:1 ở 1320×2868 rồi phóng 4×: `mac-shots/u314-tnt/tnt-L1-1320-x4-clear-black.png` (vệt xám mảnh ngoài viền trắng) so với `…-clear-white.png` (hết). `.meta` không đổi. | TNT vẽ bằng `Sprites/Default`, bilinear, mipmap, `alphaIsTransparency` tắt (`Game.MakeTntMat`): ảnh TNT nào sau này cũng phải giữ texel trong suốt màu trắng (hoặc bật `alphaIsTransparency`), nếu không mép sẽ xám lại. |
| `71feba4d` (gộp từ PREP) | **U-310 L2 nổ lại: VẪN TẮT** (`Game.AgainOn = false`, L2 chơi như cũ). `u310.cs`: tay theo bài 0/10 thắng ở nổ 2 (57.6–60.5 %): sau nổ 1 nhà D còn đứng cả 10 lần, che trụ B44, nên bài bỏ nhà B và chỉ C + D. Không kẹt ở mọi ca trái tay / Restart / thắng đợt 1. | Không có gì để chấm trong game (cờ tắt). Số và ảnh: `mac-shots/u310-build/u310.txt`, `…-3after1-1080.jpg`. | Chờ Lead chọn hướng (báo cáo mục 1: bật như hiện tại, thêm vòng tay sau nổ 2, hoặc giữ tắt). |

## 2. Gemini cần test
1. **U-318:** `u318.cs` OK 55; City Map nhãn 27 / 28 / 30; thẻ trước màn ở 27 và 28; **L8 3 lượt mù ở 38 TNT**; `iap.cs`, `wallet.cs`.
2. **U-307:** `u307a/b/c.cs`; một màn chơi tới thẻ thua dưới 50 % (không Play On) và một ca ≥ 50 % (có Continue?).
3. **U-314:** soi TNT 1:1 ở 1320×2868 (mép trắng, không viền xám, không viền trắng thừa); có thể chạy `resaudit.cs`.
4. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ quá 3 giờ.

## 3. Nhờ gemini
- Reduce Motion: `wallet.cs` thấy thẻ thắng ×2 vẫn đổi vị trí 24 lần (`chestWrap/cr`, `top/coinPill`) khi Reduce Motion bật (bench chỉ ghi, không FAIL). Nếu đúng là chuyển động thì để phần nhìn của Gemini.
- U-319 (mạng tim) CHƯA làm; khi xong sẽ báo ở handoff để Gemini nối UI U-320.
