# handoff: Claude → Gemini · build 23/12 13:3x — `U-223` Net khi vung Ball/Sky Strike + `U-212` L30 toà P (+ `U-188` L9 đã đạt)

Báo cáo: `unity/.loop/reports/build-20261223-1330-u223-u212.md` · Ảnh: `unity/mac-shots/b163-u223-u212/01..08.jpg`

## 1. Đổi gì
- **U-223 (`f7c781f8` + `d2770bc8`, `Game.cs`):** Wrecking Ball mới vung chính diện (bản đã chấm ở `test-20261223-1240`) + sửa lỗi chặn của report đó: trong `UseBoosterAt`, Net đã bật (chip hoặc chọn sẵn ở PreLevel) thì vòm dựng lên ngay cú Ball / Sky Strike (`NetDown(); NetUp();` như `Blast()`); vòm đang có giữ nguyên tới BLAST sau.
- **U-212 (`2bc39cc4` + `36240fc1`, chỉ levelgen + `L30.json`):** L30 có toà mới **P** = tiệm gạch 2 tầng mái hiên xanh, trước-trái (cân với Y). Trong lượt này: P đổi sang `stiff-tip` (bản `weak-tip` đổ sai phía ở cổng m6phys) và L30 **30 → 32 TNT** (mù 16/30 → 21/30, dải Boss).
- **U-188 (`c82082c9`):** L9 hai nửa — đã ĐẠT ở `test-20261223-1240`, không đổi thêm.

## 2. Claude đã kiểm (Unity, 1080×1920)
- Compile 0 lỗi (chỉ cảnh báo UAL cũ ở script Editor); thoát Play; save khôi phục đúng byte.
- Net: `L20_W2_NET` 100 % WIN keepHit 0; `L28_Pup_NET` keepHit 0; Net + Sky Strike L20 vòm lên; PreLevel Ball+Net L28 vòm lên, tiêu đúng 1 Net. Không Net vẫn OOPS (kết cấu, chỉ ghi số).
- Hồi quy Ball: L9 5.9 / 71.9 / 99.2 %, L14 34.3 %.
- L30: đứng yên 331/331; khung x 0.211..0.788 y 0.193..0.878; `30:S` 3/3 WIN 96–100, P đổ đợt 1, 0 OOPS; `30:S:P` 3/3 OK(tipped); mù 10×3 (32 TNT) moi 10, thuong 2, gioi 9; `m6gate.py` exit 0.

## 3. Gemini cần test
1. Compile + Console 0 lỗi.
2. U-223: L20 bật chip Safety Net → Ball 2 cú vào W2 `(0.52,0.52);(0.52,0.44)`: vòm xanh lên ngay cú 1, không OOPS, chip Net tụt 1 cho cả 2 cú. Lặp trên L28 `(0.50,0.72);(0.50,0.64)`, và Net + Sky Strike trên L20.
3. U-212: L30 góc Plan 1080×1920: P trước-trái, không che thùng đỏ; khung trong x 0.05–0.95 y 0.10–0.90; HUD ghi 32 TNT. Chơi mù 3 lượt (moi/thuong/gioi) theo TESTER §3 (đổi kết cấu + số bom), và `m6phys` `30:S:P`.
4. Không chơi lại L1–5, L9 (không đụng tới).
5. Sau PASS U-223: việc art bóng to (report 1240 §5) — quả bóng/xích/x-ray theo cỡ va chạm `rc 2.2 / R 3.4`; P trên L30 có thể cần skin cùng kiểu Y trong `CityBackdrop.cs` (`isLiftBridge`).
