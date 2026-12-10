# L10 Fire Lookout — xem lại của làn B (Lead 10/12: chuyển từ làn A), chỉ với ?wip=1

Mục tiêu Lead (bậc N): tester thắng lần đầu 2/3, TNT dùng khi thắng 70–80 %, spread 70–95 %, phê ≥ 3,7. Chỉ chỉnh xung quanh và số TNT, ≤ 2 vòng. Bản đang chơi = dữ liệu làn A (`wslv-lane-a.js`, giữ nguyên).
| Bản | Đổi gì | Spread | Bot thường | TNT dùng (TB) | Đợt 1 bot thường |
|---|---|---|---|---|---|
| làn A (đang chơi) | 11 TNT | 98 % | 10/10 | ~76 % | 7–8 quả → 95–99 % |
| V1 | TNT 10 + 2 kho quặng `pierTnt 2` | 99 % ✗ | 10/10 | ~79 % | 7 quả → 97–99 % (pierTnt không ăn) |
| V2 | TNT 10 + dãy chợ thứ ba H ở trước trái (ngoài vệt đổ của tháp) | 96 % ✗ (sát) | 10/10 | ~98 % ✗ | 7 quả → 32–66 %, đợt 2 thắng |
Không bản nào đạt cả 4 mục tiêu: các toà gỗ đổ khi mỗi chân ăn 1 quả, tháp canh đổ quét gần cả cảnh. V2 bắt người chơi nổ 2 đợt (lần đầu không còn thắng một phát) nhưng dùng gần hết bom.
