# L10 Fire Lookout — xem lại của làn B (Lead 10/12: chuyển từ làn A), chỉ với ?wip=1

Mục tiêu Lead (bậc N): tester thắng lần đầu 2/3, TNT dùng khi thắng 70–80 %, spread 70–95 %, phê ≥ 3,7. Chỉ chỉnh xung quanh và số TNT, ≤ 2 vòng. Bản đang chơi = dữ liệu làn A (`wslv-lane-a.js`, giữ nguyên).
| Bản | Đổi gì | Spread | Bot thường | TNT dùng (TB) | Đợt 1 bot thường |
|---|---|---|---|---|---|
| làn A (đang chơi) | 11 TNT | 98 % | 10/10 | ~76 % | 7–8 quả → 95–99 % |
| V1 | TNT 10 + 2 kho quặng `pierTnt 2` | 99 % ✗ | 10/10 | ~79 % | 7 quả → 97–99 % (pierTnt không ăn) |
| V2 | TNT 10 + dãy chợ thứ ba H ở trước trái (ngoài vệt đổ của tháp) | 96 % ✗ (sát) | 10/10 | ~98 % ✗ | 7 quả → 32–66 %, đợt 2 thắng |
Không bản nào đạt cả 4 mục tiêu: các toà gỗ đổ khi mỗi chân ăn 1 quả, tháp canh đổ quét gần cả cảnh. V2 bắt người chơi nổ 2 đợt (lần đầu không còn thắng một phát) nhưng dùng gần hết bom.

## Tester AI trên V2 (10/12, play.js đã sửa)
| Người | Kiểu | Kết quả lần đầu | % | TNT | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | rải đều | thua | 52 | 10/10 | 2 | 2 | 6 quả giữa thân: mái bay, không toà nào đổ (18 %) |
| t2 | "1 quả chân mọi toà" + tháp | thắng | 99 | 10/10 | 2 | 4 | đợt 1 66 %, giữ 2 quả cho đợt 2 |
| t3 | nghĩ hướng đổ tháp | thua | 73 | 10/10 | 2 | 3 | tháp ngồi sụp tại chỗ, không đổ nghiêng; vài lần chạm chân tháp không đặt được bom |
TỔNG (V2): người 3 · thắng lần đầu 1/3 · phê 3/5

Kết luận: hết 2 vòng, không bản nào đạt cả 4 mục tiêu (V1 vẫn quá dễ; V2 dùng ~98 % bom, người 1/3). **Giữ bản làn A đang chơi.** Đề xuất nếu Lead muốn tiếp: V2 với TNT 11 (cùng bố cục) để kéo TNT dùng về ~85–90 % và người ~2/3 — cần Lead cho thêm 1 vòng.
