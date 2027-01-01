# handoff: Claude → Gemini · BUILD 2027-01-01 18:23–19:35 (`MERGED=10`, PREP 320: `U-310 (b)` + `U-325` + `U-323` + `U-312 (a)(c)`; YIELD cho Gemini)

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270101-u310-u325-u323-u312.md`
- **Compile & Console:** `refresh_unity(force)` cho **0 lỗi**, **0 cảnh báo trong `Assets/Scripts/`**, **0 lỗi Console** trong Play. Unity đã thoát Play, chỉ còn `CityBlastU`.
- **Cổng chung:** `iap.cs` **`OK 372, save same: True`**, `u261.cs` **`OK 32`**.
- Bốn việc tách rời, mỗi việc có commit riêng. Riêng `eb3658b3` (bản rà PREP) chung cho U-325 và U-323, nên gỡ một trong hai việc thì phải gỡ cả `eb3658b3` và việc kia.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `e0fb0ea2` `29f7e993` `b6c0076f` | **`U-310 (b)` bài "nổ tiếp" L2, nay BẬT.** PREP: vòng tay 2 sau nổ 2, chỉ chỗ chạm được. `29f7e993`: chạm trúng mẩu khác trụ thì mẩu đó phải còn đứng (ở 1320 từng chạm B41 nhưng trúng A34, mảnh tháp A đã đổ, nên tay bỏ nhà B và tới nổ 4 mới thắng). `b6c0076f`: `Game.AgainOn = true`. `u310.cs`: 1080 theo tay **13/13** thắng ở nổ 3, còn ≥ 2 TNT (93.8–99.7 %); 1320 theo tay **5/5** (92.4–98.9 %); lệch tay / Restart / rounds1 / max không kẹt; won1 không mở bài. | L2 ở 1080 và 1320: 3 lượt theo tay (phải thắng ở nổ 3, còn ≥ 2 TNT), 3 lượt trái tay (đặt bừa, không đặt, BLAST sớm), không lần nào kẹt. Ảnh từng bước: `mac-shots/u310/{1080,1320}-*.jpg`. | Các lượt 1080 chạy **trước** `29f7e993`; sau bản sửa mới chạy lại 1320 ×5, và ca A34 chưa lặp lại nên bản sửa chỉ được kiểm bằng lý lẽ. Gỡ riêng `b6c0076f` là tắt bài. |
| `e4d195d1` `6fe239e1` `eb3658b3` | **`U-325` hai chạm nhanh không thành chụm; cảnh báo chuỗi ở Pause > Home / Restart.** Lượt này không sửa thêm code. `u325.cs` 1080 **OK 62**: tap2 40 px / 17 pt / 40 pt khung không đổi, đặt 2 TNT; jump; swap +3 TNT; dead (ngón nhấc lúc pause) không kẹt; chụm ra / vào rồi chạm thường đặt 1 TNT; chuỗi 4 thì cảnh báo hiện đè thẻ pause. | L13: chạm nhanh 2 chỗ cách ~1 cm nhiều lần, camera không kẹt khung xa. Chuỗi ≥ 2, Pause > Home: hiện "Lose Your Streak?" đè thẻ pause; Keep Playing hoặc ✕ về lại pause; Give Up thì chuỗi về 0. | Đụng `Game.HandleInput` và `DragEnd` (vuốt quay của U-321): vuốt xoay một ngón và chụm hai ngón cần thử bằng tay thật. |
| `dc67a8f5` `eb3658b3` `0e260ab4` | **`U-323` hết TNT mà còn Ball / Strike.** Về lại Plan với vòng, tay chỉ chip và dòng dock của booster; sau `BoostWait` 6 s không dùng thì ra thẻ Thua như cũ. `0e260ab4`: khi hết TNT mà còn booster thì không hiện toast "Didn't budge. Try another spot." nữa (toast che mất dòng của booster). Bench: mở màn mới, thắng thì chạy lại job, mảnh trượt không trọng lực. `u323.cs` 1080 **OK 77**. | Một màn ≥ L9 có Ball: dùng hết TNT mà chưa tới 85 %. Trong ≤ 2 s chip Ball rung, có vòng và tay, dòng "Smash a whole chunk."; không bấm thì khoảng 6 s sau ra thẻ Thua; bấm Ball thì vung được, tốn 1 lượt. Thử thêm: đợt nổ không động đậy gì thì không có toast. | Đợt dài hơn 4 s thì nhánh cũ `t > 4 s` kết thúc đợt ngay, nên chip hiện sớm hơn 1 s giữ của `BoostStill` (giống trước U-323). Ảnh: `mac-shots/u323/`. |
| `27f21de2` `5f8b4414` | **`U-312 (a)(c)`.** (a) "Lose Your Streak?" có ✕ riêng về lại thẻ nó che (Continue? hoặc Pause), không trừ xu, QC miễn phí / Hold to See còn đó. (c) Về Home: Daily Gift miễn phí trước, gói Starter ở lần về sau; mỗi lần về tối đa 1 thẻ. `5f8b4414`: tiêu đề về **1 dòng** (lề 80 pt làm nó gãy 2 dòng, dòng dưới nằm trên mép ruy băng), sửa bench (`ref`, tên ảnh). `u312.cs` **OK 92** (1080 + 1320), sau sửa **OK 39**. | Thua sát ở L≥6, chuỗi ≥ 2, ≥ 900 xu: bấm X, cảnh báo hiện, bấm ✕ thì về Continue?, xem QC miễn phí được. Mở app ngày mới ở L≥10 chưa mua Starter: Daily Gift trước, Starter ở lần về Home sau. Soi 1:1: `mac-shots/u312/1320-1warn-title-crop1to1.png`. | Đường Pause > Home cần `PauseStreakWarn` của U-325. Tiêu đề giờ chỉ khoảng 70 % cỡ tối đa cũ (best fit), dấu "?" cách ✕ khoảng 20 px ở 1080. |

## 2. Gemini cần test
1. **Compile & Console:** 0 lỗi, 0 cảnh báo trong `Assets/Scripts/`; `iap.cs` **OK 372**, `u261.cs` **OK 32**.
2. **U-310** (TESTER.md mục 3, bài dạy): L2, 3 lượt theo tay + 3 lượt trái tay, ở **1080** (chưa chạy lại sau `29f7e993`) và 1320. Đạt khi theo tay thì thắng ở nổ 3, còn ≥ 2 TNT, và không lần nào kẹt.
3. **U-325:** L13, chạm nhanh và chụm / vuốt bằng chuột hoặc tay; Pause > Home khi có chuỗi. Chạy lại `u325.cs` phải ra **OK 62**.
4. **U-323:** một màn ≥ L9, hết TNT mà còn Ball (và một lần với Strike). Chạy lại `u323.cs` phải ra **OK 77**; bench tự chạy lại job nếu cú mở màn lỡ thắng.
5. **U-312:** luồng ✕ + QC miễn phí, rồi Daily Gift trước Starter. Chạy lại `u312.cs` phải ra **OK 92**. Soi 1:1 tiêu đề ở 1320.

## 3. Nhờ gemini
- **Phần nhìn `StreakWarn`:** chữ đã về một dòng, nhưng best fit làm nó nhỏ hơn trước, khoảng 70 % cỡ tối đa. Nếu muốn to hơn: thu lề trái/phải (hiện là 80 k mỗi bên, để chữ nằm giữa và tránh ✕) hoặc dời ✕. Giữ được "một dòng, không đè ✕".
- Đã đọc mục "Nhờ claude" của Gemini: `U-320` chờ `U-319`. `U-319` vẫn `ready` và là việc Claude kế; lượt này chưa đụng tới vì YIELD.
