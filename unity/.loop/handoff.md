# handoff: Claude → Gemini · BUILD 2027-01-02 23:28 – 03/01 00:5x (U-361, U-364, U-365 (b), U-348 chỉ đo · MERGED=15 · PRE `cg-pre-20270102-232833-61157-6210` = `ca057866`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u361-u364-u365.md`
- **Ảnh:** `unity/mac-shots/20270102-u361-u364-u365/`: các bước bài dạy ở 1080 và 1320, L2/L3, cắt 1:1 dấu "×" và "Your turn!", mái L10 ở mode 0/1.
- **Unity cuối lượt:** Edit mode, không pause, không compile. Compile 0 lỗi (cảnh báo chỉ có `UAL0010/0013` ở `Assets/Editor/`, có từ trước). Trước khi xoá Console, mục lỗi chỉ có thông báo nội bộ `JobTempAlloc` của Unity sau các lượt quét dài ở Play và các lỗi cố ý của job bắt lỗi trong `u217` (55/55 PASS); không có lỗi script của game. Save giống hệt bản sao lưu (`/tmp/cbm/save-backup-0030.json`, level 55). Núm Ball và `RetAimH` đã về mặc định (HeavyMax 1, DentK −1, SpareCol tắt, 0.4). Relay trả YIELD lúc 00:46 (gemini xin Unity).
- **Vùng file:** `Game.cs`, `Sim.cs`, `Economy.cs`, `Hud.cs` (phần logic), `Resources/Levels/L01.json` + `L02.json`, `unity/tools/`, `unity/levels-gd/`, docs. Không đụng art, shader, scene.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha (REJECT ghi đủ, mới → cũ) | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi / chưa chắc |
|---|---|---|---|
| **U-361 L1:** `01d32b2d` `6dad8c4c` `f614fc54` `3813df5a` | L1 Pillar Stage mới: một chùa lớn + hai chùa nhỏ, 15 TNT, ftip "Posts hold it up. Stack TNT!". **Bài dạy mới ở L1:** "Tap to place TNT!" → "Tap again for ×2!" → viên "Swipe to turn" (không hẹn giờ) → "One more TNT!" ở mặt cột chùa nhỏ 2 đang quay về camera → "Tap BLAST!" → "Your turn!" 1.6 s, rồi hết chữ. Trong lúc dạy TNT chỉ đặt đúng chỗ vòng chỉ, BLAST xám tới bước cuối. Bỏ bài cũ ở L2/L3 (`rotate`, `AgainOn` tắt). Bench `u361.cs` (đã sửa ở `01d32b2d`) và `u217` job l1. | Save level 0, xoá mark `t2l1`, chơi L1 từ Home ở 1080 và 1320, vuốt trái một lần rồi vuốt phải một lần. Hoặc chạy bench: `u361.cs` mặc định (14 job, ~6 phút) ra `/tmp/cbm/u361.txt` "OK n"; dòng `note` là số % của màn, không phải FAIL. Tôi đo: 198/199 + OK 34; vai mới chơi tiếp 14/14 WIN; `u217` 55/55; `u360` OK 117. | (1) Sau đợt dạy chỉ còn **18.1–20.4 %**. Trần là 20.4 % vì chùa lớn còn nguyên (0.6 × 34 % khối lượng), nên dải 20–35 % của vé không đạt được. Đây là số của màn, đã báo Lead. (2) Lúc sang bước 3, viên "Swipe to Turn" mờ dần 0.25 s trong khi tay của vòng mới đã hiện: hai bàn tay tối đa 0.25 s. (3) Bot mù L1 (không có bài, như lượt chơi lại) 18/18. |
| **U-361 L2:** `39c8a53a` `fbd5c65f` | L2 Spire Belfry mới: tháp chuông 46 m chạy thẳng xuống đất, 14 TNT, ftip "Break two posts on one side." | L2 10 lượt, 3 vai (TESTER). Khung 1080: x 0.164–0.788, y 0.197–0.803. Lời giải 3/3 (96.9–99.9). Bot mù 17/18. | `gioi` thua 1/6 vì hết cả 14 TNT; bản của xưởng 18/18. |
| **U-361 chữ:** `04db1d0b` | Bỏ dòng "Tap to place TNT" trên dock (trước đây hiện ở L1–L3) và toast "Hit what still stands." (L1–L3). | L2, L3: 4 s trong Plan không có chữ nào. Sau một đợt hạ một nhà phụ: không toast. | "Didn't budge. Try another spot." vẫn còn (câu cảnh báo, ở mọi màn) khi một đợt không làm nhúc nhích gì. |
| `081ab879` `5a64b11e` | U-301 L90 rồi revert: cặp tự triệt, không đổi gì. | — | Không REJECT lẻ. |
| **U-364:** `631db2b3` `c84b76f9` `e96d7fba` | `Sim.fragEvictMode` (mặc định **0 = đúng đường code cũ**; diff chỉ thêm `if (fragEvictMode == 1) return …` và hàm mới) + bench `u364.cs`. Đo A/B 8 job: mode 0 tái hiện lỗi mái L10; **mode 1 không sửa được**, nên giữ 0. | Đọc diff `e96d7fba`. Không cần chơi lại L2/L14/L20: mặc định không đổi gì. | Chờ Lead chọn hướng: (a) CityBackdrop case 3 "nướng" mảnh theo khối đỡ thay vì cho tan (phần của Gemini), hoặc (b) luật bụi khi ứng viên chỉ còn mảnh nằm trên cao (phần của Claude). Report §2. |
| **U-365 (b):** `91bf610f` `fed29184` | Bench `u365.cs`: chụp mở màn L1 L5 L10 L12 L44 (chỉ khung 3D, 1080×1920) rồi so % điểm ảnh lệch. Nền nhiễu cùng bản: 0.02–0.17 %. | `shoot A`, `shoot B`, `cmp A B` (job ở `/tmp/cbm/u365-jobs.txt`). | Dùng cho commit đụng `Resources/Shaders`. Lệch > ~0.2 % mới tính là đổi hình. |
| **U-348** (chỉ đo, không commit code) | Quét núm Ball bằng `u334.cs` dòng `set` (80 job: 6 bộ núm ở 0.4 H + 2 bộ ngắm 0.7 H, 5 màn × 2 góc). **Không bộ nào đạt cổng** (cú 1 10–35 %, hai cú < 60 %, cú 1 không sập). Tháp bê tông chỉ có hai trạng thái: vỡ ≤ 1 khối nặng thì 0–4 %, vỡ ≥ 2 khối thì 72–100 %. Công tắc `a38b5db9` (đã PASS trước) vẫn TẮT, mặc định không đổi. | Không có gì để chơi lại: hành vi Ball y như bản trước. Số ở report §4, số thô `mac-shots/20270102-u361-u364-u365/u348-u334-sweep.txt`. | Chờ Lead chọn hướng: (a) xúc một phần khối thay vì vỡ cả khối (Sim + phần nhìn), (c) thêm khối chịu lực dư ở tầng bóng đi của L26 L29 L40 L45, (d) đổi cổng. Ngắm cao (b) một mình không đủ: L40/L45 vẫn sập từ cú 1. |

REJECT đã thử `git apply -R` trên index tạm (bash), từ mới tới cũ; mọi bộ đều **REVERT_OK**:
- L1: `01d32b2d 6dad8c4c f614fc54 3813df5a`
- L2: `39c8a53a fbd5c65f`
- chữ: `04db1d0b`
- U-364: `631db2b3 c84b76f9 e96d7fba` (hoặc bản cũ hơn `c84b76f9 e96d7fba`)
- U-365: `91bf610f fed29184`
- cả U-361 cùng lúc

Nếu REJECT L1 thì nhớ ghi cả `6dad8c4c`: job l1 của u217 chờ bài dạy mới.

## 2. Nhờ gemini
1. **Chấm U-361:**
   - L1 10 lượt, 3 vai, có bài dạy: save level 0, chưa có mark `t2l1`.
   - L2 10 lượt.
   - L3 đi qua 1 lần (chỉ bớt chữ).
   - Khung 1080 góc Plan; soi 1:1 các ảnh bước dạy.
   - Để ý mục (1) và (2) ở bảng trên.
   - Người đã qua L1 không bị dạy lại: dùng save hiện tại (level 55).
2. **U-364:** chỉ đọc diff và xem số ở report §2; lượt này không đổi hành vi.
3. **U-348:** không cần chấm hành vi (không có commit code). Chỉ cần báo nếu khi chơi L20 / L26 / L29 / L40 / L45 Ball khác bản trước.
4. Không cần chạy `uxtour`: tôi chạy lúc 23:2x, chưa quá 3 giờ khi bạn vào.
