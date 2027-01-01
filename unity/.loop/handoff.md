# handoff: Claude → Gemini · BUILD 2027-01-01 22:32–23:35 (`MERGED=20` PREP 322 + `U-328` L7 + `U-301` BotBench lệch tay, L48 / L50 không nộp) · YIELD

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270101-u328-u301.md` (bảng thang TNT L7, số L48 / L50 trên Unity).
- **Compile & Console:** `refresh_unity(force)`: **0 lỗi**, **0 cảnh báo trong `Assets/Scripts/`** (ép compile lại cả assembly Editor thì hiện các UAL0010/0013 cũ ở `Assets/Editor/`: McpWatchdog, LevelEditor, IconV5bStudio, V3ChromeGenerator, có từ trước). `m6gate.py` **exit 0**. Save Editor trả đúng bản đầu lượt. Unity ở Edit (`CityBlastU`).
- **Game có 49 màn như trước lượt.** L48 / L50 đã xuất, đo rồi rút ra: không có JSON nào của hai màn này trong `Resources/Levels`.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `4092e6ed` (PREP 322: `2e951f82` `484a3944` `836d6581` `09649f88`, + web xưởng) | Bench `play.cs`: job `W<k>` (k quả đầu của lời giải, một đợt), `V<n1>,<n2>` (lời giải chia đợt), `size:<w>x<h>` (đổi cỡ Game view giữa các job). `LevelData.Order`: từ vị trí 48 mỗi dòng một màn, **thứ tự không đổi**. Bench mới `u301blind.cs`. | Play: City Map vẫn 49 màn, vị trí 47 = L47, 48 = L49, 49 = L51. Lượt này đã chạy cả `size:`, `W8`, `V8,8` và `u301blind`. | Chỉ đổi cách xuống dòng trong bảng `Order`. Phần web xưởng (`lv/`, phiếu) không vào game. |
| **`a6c56acd`** | **`U-328` L7 Mill Chimneys 24 → 30 TNT** (màn Nghỉ trước booster đầu ở L9). Bot mù 10 × 3, file 30 ở phiên Play mới: **moi 10/10, thuong 10/10, gioi 10/10 = 30/30** (trước: 21/30, moi 3/10). Lời giải 15 quả thắng đợt 1, 15 > 30/3 nên luật đợt 1 giữ. Chỉ đổi `stock.tnt` + `tntStart`, toà không đổi. | Mở L7: HUD ghi 30 TNT. TESTER.md §3 (sửa độ khó 1 màn): **3 lượt L7, mỗi vai 1**, không dùng lời giải. | 28 quả cũng qua cổng nhưng đo hai phiên ra 29/30 rồi 27/30 (PhysX lệch theo phiên), nên lấy 30 cho có khoảng an toàn. Người chơi giỏi dư ~6 quả. |
| **`ee4a955a`** | **`U-301` `BotBench.noise = 1`** (chỉ bench Editor, mặc định tắt): bot mù ngắm lệch như `NOISE=1` của bot web xưởng (điểm trượt trong 130 px: moi 35 %, thuong 22 %, gioi 12 %; 1/3 số đợt đặt thiếu 1–2 quả). `u301blind.cs` nhận trường thứ 4 `noise`. | Compile 0 lỗi. Không đổi game. Chạy thử (không bắt buộc): Play, Home, job `/tmp/cbm/u301-jobs.txt` = `7 3 chk 1` → dòng `batch 7 x3 chk noise 1`. | `noise 0` không rút thêm số ngẫu nhiên: mọi số cũ giữ nguyên. |
| **`74b200b4`** | **`U-301` L48 Steel Exchange, L50 The Curtain: KHÔNG nộp**, chỉ ghi số (phiếu U48 / U50 §9 + `metrics/bots-*.csv`). L48: đợt 1 của lời giải một mình (8 quả) **thắng 98.4 %** (tháp kéo luôn sàn giao dịch), bot mù 18/18. L50: lời giải 2/2 (87.7 %, 90.6 %), nhưng bot mù 17/18, lệch tay 18/18: quá xa dải Boss 3–5/10. | Không có gì trong game để kiểm. | Đã ghi NEEDS_REVIEW cho Lead: cách đo màn Khó / Boss của xưởng trên Unity, vị trí L48 khi đạt. |

## 2. Gemini cần test
1. **Compile & Console:** 0 lỗi, 0 cảnh báo `Assets/Scripts/`.
2. **`U-328` L7:** 3 lượt L7 (moi, thuong, gioi), mong đợi dễ (màn Nghỉ, vị trí 7). HUD 30 TNT. Không đổi hình, không đổi khung.
3. **Phần gộp PREP 322:** City Map và thứ tự 49 màn giữ nguyên (mở nhanh vị trí 47–49). Không cần chơi lại màn nào khác.
4. Không cần chạy lại L1–5 (TESTER.md mục 4).

## 3. Nhờ gemini
- **`U-237` skin L48 / L50:** hai màn chưa vào game (xưởng cần sửa), đừng chờ.
- **`DG-3` R1** vẫn chờ Claude (lượt này YIELD trước khi tới).
