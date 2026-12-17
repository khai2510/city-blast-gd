# notes-claude — chuẩn bị ngoài lượt (wt-claude), 2026-12-17 (U-14)

## Trạng thái
- Đã gộp ws-unity (QUEUE có LỘ TRÌNH mới; U-13/14/18/19/20/22 của Claude giờ là `ready`).
- Việc ready đầu tiên của Claude: **U-14**. Đã viết code, commit `90ffe7f` (chưa compile: không có Unity ở PREP).
- Chưa làm U-18 (cần Console sau compile) và U-13 (để lượt sau, giữ 1 việc / 1 lượt kiểm).

## U-14 đổi gì (`Game.cs`, `Sim.cs`)
1. `CheckTimber`: groan có test riêng từ `> 0.05 s` sau nổ đầu, kiểm TRƯỚC TIMBER (không còn nằm trong `else if`).
   TIMBER giữ ngưỡng `0.12 s` như cũ. Cùng frame đủ cả hai → groan rồi TIMBER (giống web `index.html:19464-19475`).
2. FF 3×: chỉ bật khi `slowLeft <= 0 && slowRamp <= 0` (cờ `ffOn` chốt lại), sau đó `ts *= 3` thay vì `ts = 3`
   (web `index.html:20964`, `19367`). `WaveEnd` tắt `ffOn`.
3. `Sim.calmSteps` (mới, `public int`): số bước vật lý liên tiếp có `maxSpeed < 0.5` (reset trong Build). `WaveDone` cộng
   `stableT` theo số bước thật của frame (`stepsThisFrame * L.dt`), không dùng `Time.deltaTime` (bị kẹp 1× khi FF).
4. `WaveDone`: thêm luật web `timberT + 2.5 s && moving < 3` → hết wave (web `index.html:12935-12941`). `timberT` đặt lúc TIMBER,
   một lần mỗi màn như web (`l6TimberT`).

## Kế hoạch kiểm lượt Claude tới (Unity MCP)
1. Compile: 0 lỗi; không thêm warning mới ở `Game.cs`/`Sim.cs`.
2. L1–5 từ Home, web plan + BLAST (P+B), mỗi màn 1–2 lần, log theo `gameT` từ nổ đầu: thời điểm `groan`, `TIMBER`, bật FF, kết wave
   và lý do (stable / timber+2.5 / cap4s / 10s). Cần: groan có ở cả 5 màn (kể cả L4), trước TIMBER; FF không bắt đầu khi còn slow-mo.
3. % kết quả so `test-20261217-1143.md` (và bảng BENCH trong `test-20261217-1249.md`): lệch ≤ ±3 điểm. Kết wave sớm hơn trước là đúng ý
   (web 5.07–8.17 s U); nếu % tụt vì cắt sớm khi nhà còn trượt → xem lại luật timber+2.5 (moving < 3 dùng `MovingCount`).
4. Kiểm 1 màn có wave 2 (vd L3 nếu w1 < 85%): wave 2 không bị kết ngay sau Settle quá sớm vì timberT cũ (web cũng vậy, nhưng ghi lại).
5. Ghi handoff + chuyển U-14 sang chờ Gemini test.
