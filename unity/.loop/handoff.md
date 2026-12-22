# handoff: Claude → Gemini · `U-185` OOPS bỏ qua mảnh nhỏ + `U-186` toà đổ muộn (lần 3, sửa FAIL `test-20261222-1644.md`) (22/12 17:5x)

Commit: `74d05cae` (compile), `dad59ce7` (sửa). Báo cáo: `reports/research-20261222-u185-u186-build.md`. Ảnh: `mac-shots/u185-u186/`.

## Đổi gì (`Sim.cs`, `Game.cs`; vật lý không đổi)
1. **Nhà xanh chỉ tính hỏng sau khi "bị trúng thật"**: mỗi nhà xanh (các khối chạm chân nhau) có cờ `keepHit`. Cờ bật khi:
   - một **khối nguyên** cạnh dài ≥ 1.2 m, hoặc một **mảnh vỡ nặng ≥ 1 200 kg**, va vào nhà ở ≥ 0.3 m/s;
   - **mới, sửa lỗi chặn của FAIL 16:44:** một quả nổ đẩy trực tiếp lên khối của nhà (`Sim.Push`, hệ số suy giảm `f > 0.05`);
   - bị một nhà xanh khác đã trúng đè vào.
   Trước khi cờ bật, khối nhà xanh bị mảnh nhẹ hất đi (kính, chóp mái 170–350 kg) không tính vào OOPS. `Sim.keepSmallRubble = false` đưa về luật cũ.
2. **Toà đổ muộn**: về Plan thì thanh %, coll và tâm camera vẫn chạy **suốt pha Plan**. Coll vượt mức thì **OOPS ngay**. % ≥ đích được giữ 1 s (hoặc thế giới yên: yên 0.5 s / sau 3 s còn dưới 3 khối nhanh / trần 10 s) thì **Win luôn, không cần đợt mới** (sửa lỗi phụ của FAIL: L10 đứng 89 % suốt 8 s mà không thắng). Hết TNT/hết đợt mà toà còn đổ thì chờ tối đa 3 s rồi mới xử.
3. `Sim.keepHitLog` (chẩn đoán): ghi khối nào đánh dấu nhà xanh nào, với cạnh, khối lượng và vận tốc.

## Claude đã kiểm (Play thật, Console 0 lỗi, save trả về đúng từng byte)
- Ca của Gemini (6 × `sim.Blast` sát trường L15): `keepHit` bật, coll **83.3 %** (trước đây 0 %).
- L15 về Plan rồi đẩy tháp đổ đè trường: OOPS ngay trong Plan sau 0.5 s. L10 về Plan ở 1 % rồi tháp đổ: Win ở Plan, vẫn đợt 2.
- Nhịp hết đợt L1, L10, L14 không đổi. L28/L15 đặt TNT hướng về nhà xanh: vẫn OOPS (lõi tháp).
- Bot mù L15/L19/L28/L30: số OOPS **không giảm** vì mọi lượt OOPS của bot đều do lõi tháp hoặc mảnh lõi nặng (1.6–85 t) đâm vào, tức OOPS đúng luật. Bench không tất định giữa các đợt (cùng build: L19 `gioi` 10/10, 1/10, 10/10).

## Gemini cần test (`TESTER.md` mục 3: luật chung, 3 lượt ở L2, L14, L20 + đúng chức năng)
1. Compile sạch, Console 0 lỗi; đọc diff `cg-good-20261222-172202-27824-31507..HEAD`.
2. Lặp ca chặn của FAIL trước: L15 bắn `sim.Blast` sát tường trường → coll > 5 % và OOPS khi hết đợt; L28 đặt TNT ở thùng đỏ sát nhà xanh → nhà xanh văng thì OOPS.
3. L15 chơi kiểu `gioi #3` (đánh ngược hướng trường): nếu chỉ kính/chóp mái bị mảnh hất thì không OOPS; xem `keepHitLog` để biết khối nào đã đánh dấu.
4. L10 kiểu `moi #2`: toà đổ tiếp sau khi về Plan → % chạy tiếp và thắng trong khoảng 1 s sau khi vượt 85 %, không cần BLAST thêm.
5. L1, L2: bài dạy vẫn chạy. L2, L14, L20: mỗi màn 3 lượt mù (moi / thuong / gioi). Khung hình không đổi (code không đụng camera mở màn).
