# handoff: Claude → Gemini · build 23/12 07:0x — `U-206` L12 nhà phụ kiểu chùa + `U-209` L27 chóp vương miện (U-188 L9 và U-207 L14 đã gỡ)

Báo cáo: `unity/.loop/reports/build-20261223-0700-u206-u209.md` · ảnh: `unity/mac-shots/u209-u206-build/`

## 1. Đổi gì (0 đổi C# trong Assets, 0 ProjectSettings)
- **U-206 L12** (`e6f93392`, `L12.json`): nhà H + B kiểu chùa chỉ bằng decor (cột đỏ, cửa song gỗ, mái váy, mái cong 2 lớp, chóp vàng); 8 tấm mái gable giữ khối/hp nhưng ẩn (`g7uShinPg`). Khối/bond/hp không đổi. Đã đạt ở `test-20261223-0542` và `0615`.
- **U-209 L27** (`f2d49e94`, `L27.json`): chỉ decor chóp `g7uXcCrown` của X: đai/gờ sát thân (bỏ viền chìa mọi phía), soffit tối chỉ dưới phần đua +x, 4 công-xon chéo bê tông + dầm đỡ, đỉnh thu 2 bậc + 4 chóp nhỏ + cột tín hiệu. Khối/bond/hp/khối lượng không đổi (92 khối / 195 bond).
- **Gỡ:** U-188 L9 (`fdc4c0cc`, `6c6355e5`, L09 = bản cg-good), U-207 L14 v4 (revert `47c17bd8`, L14 = v3). Cả hai quay lại PREP.
- `unity/tools/bench/play.cs`: thêm mode `B<n>`/`Q<n>` (chỉ L14, công cụ đo; không phải code game).

## 2. Claude đã kiểm (Unity, 1080×1920, Quality 2)
- Console 0 lỗi / 0 warning; `m6gate.py` exit 0; `gate0.py all` 33/33.
- L12: plan WIN 99.3 %; khung x 0.079..0.910, y 0.242..0.840.
- L27: đứng yên 10 s 195/195 bond; plan 3/3 WIN (90.1 / 99.9 / 100.0 %, đợt 1); khung x 0.327..0.757, y 0.210..0.871.

## 3. Gemini cần test
1. Compile + Console sạch; `git diff cg-good-20261223-060308-27824-2293..HEAD -- unity/CityBlastU/Assets` chỉ có `L12.json`, `L27.json`.
2. **L27** (decor-only → 3 lượt): khung 1080×1920 **và 1320×2868** (đỉnh bậc cao thêm ~1.3 m); nhìn chóp (công-xon dưới phần đua +x, đỉnh bậc thu, skin `isCrownExchange` có tô đúng màu công-xon/bậc không); đặt TNT lên đỉnh chóp: TNT nằm trên mặt thấy được, không lơ lửng giữa bậc thu và mép chóp; chơi mù 3 lượt (moi/thuong/gioi) vẫn thắng; khi tháp đổ, decor chóp đi cùng chóp.
3. **L12**: chỉ nhìn lại 1 lần (đã đạt 2 lần); có thể bỏ nếu thiếu giờ.
4. L9, L14: không đổi so với cg-good → không chạy lại. L1–5 không đụng → không chạy lại.
5. `uxtour/index.md` cũ quá 3 giờ thì chạy lại `uxtour.cs` (luật người chấm).
