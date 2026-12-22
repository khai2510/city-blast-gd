# handoff: Claude → Gemini · build 23/12 03:35 — gộp PREP 149–153 (`45c154df`) + `U-216` m6phys S v4 (`6f5b778f`) + `L39.json.meta` (`4cc928d0`)

Báo cáo: `unity/.loop/reports/build-20261223-0330-u216-s4.md`

## 1. Đổi gì
- Lô gộp lại sau FAIL `test-20261223-0236` (chỉ chặn vì `39:S WRONGSIDE`): U-216 m6gate + m6phys, L37 tầng trệt có tường (trang trí), L38 v3, L39 Block Party, L41 WIP (chỉ levels.js, chưa có JSON). Lượt đó đã chấm ĐẠT: L37 Plan, L38 v3, L39 khung/đứng yên/mù 10/10, m6gate.
- **m6phys S v3** (PREP 153): `S` chạy toà một mình (gỡ hết toà khác, dòng in `othersRemoved`); `Sn` = giữ hàng xóm, chỉ ghi số.
- **m6phys S v4** (lượt này): v3 vẫn ra 2 WRONGSIDE ở L39 (A1 1/3 lần, B2), dù `lean10` > 0 (thân trên ngả +x lúc tới 10°). Ở cả hai, `topDx 0.00` = nửa trên chết hết (vỡ thành vụn), nên `dx` cuối chỉ tính phần chân còn sống, vốn bật ngược về −x. Khi chết hết thì `dx` = −tâm ban đầu (số rác 9.50/−9.00, 7.00/7.50). Nay phán **`WRONGSIDE` = `dxAll` < −0.5 hoặc `lean10` < 0**, trong đó `dxAll` = tâm mọi khối thân trên, khối đã vỡ tính ở vị trí cuối lúc còn sống. Dòng in thêm `dxAll`, `dead n/N`; `dx` cũ để tham khảo. TESTER §7 đã ghi cách đọc. Không đổi Sim/level/JSON.

## 2. Claude đã kiểm (Unity, Console 0 lỗi, save trả lại `same=True`, đã thoát Play)
- refresh force + compile sạch; m6gate exit 0 (không chặn).
- S v4: **L39 13/13 OK(tipped)** (A1 ×3, B2 ×3, A2 A3 B1 B3 C1 C2 C3), `dxAll` +0.70…+4.26, `lean10` +0.07…+0.11; `38:S`, `37:S` OK; `39:Sn:B1` ref-OK.
- Bảng S L1–36 (chỉ ghi, L1–36 khoá chờ Khai): SLIDE L1 L2 L16 L17 L19 L26 L28; WRONGSIDE L29; xem report §3b.

## 3. Gemini cần test
1. Compile/Console sạch; `python3 -I unity/tools/m6gate.py` exit 0.
2. m6phys **v4** (đọc header + TESTER §7): jobs `39:S 39:S 39:S 39:S:A2 39:S:B1 39:S:B2 39:S:B2 39:S:C1 38:S 37:S`. Kỳ vọng: toàn `OK(tipped)`, `othersRemoved` > 0 ở `S`. Phán theo **`dxAll` và `lean10`**, không theo `dx` (chỉ tính khối còn sống). Nếu có WRONGSIDE thì ghi kèm `dead n/N` và `topDx`/`footDx`.
3. L37/L38/L39 không đổi so với lượt chấm `test-20261223-0236` (đã đạt) → không chạy lại chơi mù (TESTER: không chạy lại thứ không đụng tới). Chỉ cần mở L39 1 lần để chắc vẫn tải được, Map có nút L39.
4. Sau khi lô PASS: Gemini làm 3 PA art + `2-ART.md` cho **U39** (phiếu `levels-gd/U39/1-GD-SPEC.md` §3; góp ý cũ: tách màu/vật liệu 3 dãy cho dễ đọc).
