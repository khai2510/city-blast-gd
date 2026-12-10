# L34 Rivet Depot r2 (34c, WIP) — tester AI (09/12, build ws-lv-c with WIP on, play.js, 3 agents, one first try each)

| Người | Kiểu | Kết quả lần đầu | % | TNT dùng | Đợt | Phê | Ghi chú |
|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 96 | 13/21 | 2 | 4 | đợt 1: tháp + 2 xưởng cùng đổ (73 %); đợt 2: 5 quả cho 2 toà sau |
| t2 | nóng vội | thắng | 89 | 14/21 | 2 | 4 | tháp đổ đè 2 xưởng (76 %); toà xám phía sau khó thấy sau tháp lúc đầu; dọn sót "hơi chán" |
| t3 | tiết kiệm | thắng | 88 | 10/21 | 4 | 3 | quả đầu ở chân tháp chỉ làm tháp lún chậm; **thùng đỏ không nổ**; toà sau mất 2 đợt; 15 % cuối "cày" |

Chung: thắng lần đầu 3/3; TNT dùng 48–67 % (TB 59 %, bot 72 %); phê 3,7. Bài thùng ("Drop it on the barrels") không thấy rõ: không ai nhắc thùng nổ có tác dụng. Hàng sau (P/Q) bị tháp che một phần lúc đầu.

TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

## r3 (LV34C-LOOK: tháp x −4,5, bãi 10 thùng sát chân phải, P x −10, Q x 9) — 09/12, 3 agents, một lần đầu mỗi người
| Người | Kiểu | Kết quả | % | TNT dùng | Đợt | Phê | Dùng thùng | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 97 | 13/21 | 2 | 4 | có | tháp đổ đè khối gạch bên cạnh (73 %) |
| t2 | nóng vội | thắng | 87 | 12/21 | 2 | 4 | có | 1 quả cạnh cụm thùng; không chắc thùng góp bao nhiêu |
| t3 | tiết kiệm | thắng | 89 | 9/21 | 4 | 3 | có | **thùng nổ nhưng không phá gì (0 %)**; tháp chỉ sụp thẳng khi 2 quả ở chân, không đè sang bên |
Chung: thắng 3/3; TNT dùng 62 / 57 / 43 % (TB 54 %); phê 3,7; **3/3 thấy và dùng thùng** (r2: 0/3). Nhưng thùng không đủ sức phá chân tháp (bê tông, chân 1,2 m) → bài "thả tháp lên thùng" vẫn chưa chạy đúng: cần thùng sát hẳn mặt chân (≤ 0,5 m) hoặc chân phải tháp yếu hơn (đế stiff-tip với pierTnt 1 ở mặt x+).
TỔNG r3: người 3 · thắng lần đầu 3/3 · phê 3.7/5

## r4 (Lead phương án 1 + reach 2.6: thùng sát mặt chân phải, E x 14, Q x 3) — 09/12, 3 agents
| Người | Kiểu | Kết quả | % | TNT dùng | Đợt | Phê | Dùng thùng | Thùng có tác dụng? | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|
| t1 | thường | thắng | 93 | 13/21 | 2 | 4 | có | không rõ | tháp đổ đè khối gạch TRÁI (74 %) |
| t2 | nóng vội | thắng | 91 | 14/21 | 3 | 4 | có | không rõ | tháp đổ đè khối TRÁI (71 %); tháp mảnh sau + khối xám mất 2 đợt |
| t3 | tiết kiệm | thắng | 90 | 8/21 | 3 | 4 | có | không rõ | **3 quả → tháp đổ PHẢI đè xưởng phải (65 %)**; khối xám sau mất 2 đợt |
Chung: thắng 3/3; TNT dùng 62 / 67 / 38 % (TB 56 %); phê 4,0 (r3: 3,7); 3/3 dùng thùng nhưng không ai thấy rõ thùng nổ riêng (khói lẫn với TNT của mình). 1/3 đổ đúng hướng thùng → xưởng phải.
TỔNG r4: người 3 · thắng lần đầu 3/3 · phê 4/5
