# L1–5 mới cho bản Unity (U-40 → U-41 → U-42)

Khai 17/12 16:20: làm lại L1–5 thành màn dễ, toà nhà chỉn chu, cảm hứng công trình nổi tiếng (không sao chép), giữ bài học từng màn
và lịch ra mắt vật liệu, chỉ chỉnh độ khó theo hướng dễ (T/N). Quy trình: spec (U-40, các file này) → Figma mặt đứng (U-41) → builder → Unity (U-42).

**Vì sao ở `unity/levels-gd/` chứ không ở `city-blast/levels-gd/`:** guồng `relay.sh` cấm mọi agent commit vào `city-blast/` (FORBID).
Lead chép sang `city-blast/levels-gd/U1..U5/` khi duyệt (hoặc Khai đổi luật vùng file).

| Slot | Mã | Tên | Bài học (giữ nguyên câu báo thua) | Cảm hứng | Toà | Bố cục | Vật liệu | TNT (mẫu) | Bậc |
|---|---|---|---|---|---|---|---|---|---|
| 1 | U1 | Pillar Stage | A post holds a building up. Hit the posts. | điện gỗ trên lưới cột ở sườn núi (Đông Á) | điện 30 m + cổng lầu 13 m | điện trước, cổng sau-phải (U-46) | gỗ | 4 (2) | T, chạm đúp |
| 2 | U2 | Spire Belfry | Break two tower legs on the same side. | tháp chuông kim gỗ trên cổng 4 chân, nhà thờ gỗ súc (Đông Âu) | tháp 34 m + nhà thờ 16 m + 2 nhà nông 13 m | trục chữ T | gỗ | 10 (8) | T, thẻ BLAST |
| 3 | U3 | Clock House | Blast the clock tower's legs, not its walls. | hội trường ván trắng mái đỏ có tháp đồng hồ (thế kỷ 19, xứ lạnh) | tháp 30 m trên cổng 4 chân + hội trường 15 m + 2 cánh 13 m | chữ U đối xứng | gỗ | 10 (8) | T |
| 4 | U4 | Pile Light | Two nearby legs topple the lighthouse. | hải đăng khung gỗ lục giác 6 chân, nhà gác đèn gạch | hải đăng 31 m + 2 nhà gạch 15 m | một hàng dọc kè | gỗ + **gạch (mới)** | 10 (7) | N |
| 5 | U5 | Octagon Farm | Each silo needs two legs on one side. | nhà kho bát giác nông trại thế kỷ 19 + silo gỗ ván đai | 4 silo 30/24 m + nhà kho 18 m | vành cung trước kho (U-46) | gỗ + gạch | 11 (8) | N, rương 5/5 |

### L6–10 (U-62 / U-76, phiếu 18/12 PREP; luật Khai 14:4x: trên đất, chắc, nhiều bom; chưa có bản vẽ → Gemini U-65 vẽ 3 PA)
| Slot | Mã | Tên | Bài học (ftip) | Cảm hứng | Toà | Vật liệu | TNT kho (mẫu) | Bậc |
|---|---|---|---|---|---|---|---|---|
| 6 | U6 | Leaning Bell | Drop the tall tower onto the row. | tháp chuông tròn nghiêng nhiều vòng cột (LANDMARKS #3) + dãy phố gạch | tháp 45 m + 4 nhà 15–18 m | gạch + gỗ | 20 (14–15) | N |
| 7 | U7 | Mill Chimneys | Tall chimneys fall far: aim them at the sheds. | xưởng dệt gạch mái răng cưa + 3 ống khói | ống khói 42/38/34 m + xưởng 16 m + 2 lán 12 m | gạch + gỗ | 24 (15) | Nghỉ |
| 8 | U8 | Star Fort | Brick is tough: stack TNT on one corner tower. | pháo đài tường dày, 4 tháp góc, tháp giữ (LANDMARKS #9) | tháp giữ 45 m + 4 tháp góc 22 m + tường 12 m | gạch | 22 (19–20) | **Khó** |
| 9 | U9 | Wedge Tower | Swing the Ball at the heavy top. | toà "bàn là" tam giác mũi nhọn (LANDMARKS #4) | toà 45 m + 2 nhà 16 m | gạch + gỗ | 20 + Ball (13–14 + Ball) | Nghỉ, dạy Wrecking Ball |
| 10 | U10 | Twin Bridge | Clear the front, then blast again. | tháp đôi nối cầu (LANDMARKS #7) sau dãy chợ vòm | 2 tháp 45 m + cầu + chợ 14 m | gạch + gỗ + kính | 26 (8 + 11) | Dạy nhiều đợt |
Đường TNT kho 22 (L5) → 20 / 24 / 22 / 20 / 26: không tụt gắt (U-71 insight 2); độ khó L8 từ gạch cứng cần dồn, không bóp bom.
Mọi toà trên đất; không bài học chân (U-76). Gạch có vai rõ ở cả 5 màn (insight 3). Không thùng đỏ / toà xanh / `hit7` / `drop7`.
Chiều cao: chặng gạch ≥ 45 m cho toà chính (RULES §4); khung Plan 1080×1920 là cổng FAIL → đo trên Unity trước khi gửi chấm, tràn thì hạ chiều cao trước, không đổi bố cục.

### L37–45 (U-200, nhịp đề xuất 22/12 PREP 147 — Lead/Khai xem; luật: trên đất, nhiều bom, khó bằng kết cấu, không HP ẩn, không nói trước bài học)
Khu 4 tiếp L31–36 (N N R N H R) → Boss L40; khu 5 mở L41. Sau Khó/Boss là Nghỉ; không hai Khó liền nhau; hai màn kề không cùng bài (RULES 4.1c).
| Slot | Mã | Tên (tạm) | Bậc | Bài học / catalog U-99 | Ý chính | TNT kho | Trạng thái |
|---|---|---|---|---|---|---|---|
| 37 | U37 | Office Row | N | L2 quét · #08 nhẹ + #01 | tháp 64 m đổ dọc dãy 3 toà văn phòng thấp dần (domino); cột bê tông cần 3 quả | 24 | **dựng web + JSON (PREP 147)**; tầng trệt có tường (U-211, PREP 151); chờ art |
| 38 | U38 | Braced Tower | H | L6 dồn bom · #10 khung giằng thép + #01 | tháp kính 66 m: x− đứng trên 1 khối thép giằng X (8 TNT), x+ trên **1 trụ bê tông** (4 TNT = 1 chồng ×4, U-203) → đổ úp lên H; K riêng phía z− | 26 | **dựng web + JSON (PREP 148)**, chờ Unity + art |
| 39 | U39 | Block Party | R | không (phá đã tay) | 9 toà gạch 15–25 m lưới 3 × 3, mỗi dãy thấp dần theo +x (domino) | 26 | **dựng web + JSON (PREP 151)**, chờ Unity + art |
| 40 | U40 | Twin Stage | B | L4 phá trên · #13 sàn chuyển tầng (U-99c) + #05 nhà xanh | toà 2 chặng: đánh sàn chuyển giữa thân, phần trên rơi đè phần dưới; nhà xanh chắn hướng đổ dễ | 32 | phiếu (cần U-99c thử trước) |
| 41 | U41 | Harbour Hall | R | không | sau Boss: một cú đổ lớn lên hội trường thấp | 24 | phiếu |
| 42 | U42 | Back Court | N | L1 ngắm hướng · #04 mặt khuất + #03 | mặt cứng hướng camera, cột trần mặt sau, xoay camera | 26 | phiếu |
| 43 | U43 | Fuel Yard | N | L5 thứ tự · #09 thùng đỏ lõi | thùng đỏ trong lõi; nổ đúng thứ tự thì toà đổ ra bãi trống | 26 | phiếu |
| 44 | U44 | Glass Keep | H | L7 lái tránh · #05 + #02 `layer7` | nhà xanh ngay hướng đổ thuận; vỏ 2 lớp | 28 | phiếu |
| 45 | U45 | Night Market | R | không (phá đã tay) | 9–12 toà thấp–vừa, chuỗi dây chuyền | 26 | phiếu |
Mỗi màn: phiếu `U<n>/1-GD-SPEC.md` → Gemini 3 PA (`2-ART.md`) → builder `levels.js` → `check.js`/`spread.js` → `export-levels.js` → Unity (khung, chơi mù 10–3–1).
Một màn một lúc (RULES §10). Tên tạm, không tên thật.

### L40–49 (U-236, Khai 29/12 "Tạo tiếp 10 level"; thay các dòng 40–45 của bảng trên)
Bậc theo Sheet "Kế hoạch 100 màn" (nguồn duy nhất): 40 Boss · 41 Nghỉ · 42–44 Thường · 45 Khó · 46 Nghỉ · 47 Thường · 48 Khó · 49 Nghỉ (bảng U-200 cũ để 44 Khó / 45 Nghỉ: Glass Keep dời sang 45, Night Market sang 46). Bê tông + thép, toà chính ≥ 60 m trừ màn "phá đã tay" (15–25 m). Không cơ chế mới.
| Slot | Mã | Tên (tạm) | Bậc | Bài học · catalog U-99 | Ý chính | Khoảnh khắc wow | TNT kho |
|---|---|---|---|---|---|---|---|
| 40 | U40 | Twin Stage | **Boss** | L4 phá trên · #13 sàn chuyển tầng (U-99c) + #05 | toà 2 chặng: đánh sàn chuyển giữa thân, phần trên rơi đè phần dưới; nhà xanh chắn hướng đổ dễ. Dự phòng nếu #13 không ổn: #01 + #05 + #06 | nửa trên rơi thẳng, đè nát nửa dưới | 32 |
| 41 | U41 | Harbour Hall | Nghỉ | không | một tháp 60 m đổ dọc lên hội trường thấp dài | mái hội trường sập nối nhau theo chiều tháp ngã | 24 |
| 42 | U42 | Back Court | Thường | L1 ngắm hướng · #04 + #03 | mặt cứng hướng camera, mặt yếu ở sân sau (màn duy nhất được dùng cột trần), xoay camera | tháp ngã về phía sân sau, lộ lõi | 26 |
| 43 | U43 | Fuel Yard | Thường | L5 thứ tự · #09 | thùng đỏ trong lõi; nổ đúng thứ tự thì toà đổ ra bãi trống | chuỗi thùng chạy dọc lõi rồi toà gập | 26 |
| 44 | U44 | Arcade Front | Thường | L3 phá trước, mở sau · #03 | dãy cửa hàng vòm thấp che chân tháp 62 m; đợt 1 dọn dãy trước, đợt 2 vào chân tháp | dãy trước sập, lộ sảnh tháp, đợt sau tháp ngã lên đống đổ | 28 |
| 45 | U45 | Glass Keep | **Khó** | L7 lái tránh · #05 + #02 | nhà xanh ngay hướng đổ thuận; vỏ 2 lớp. `layer7` từng lỗi ở L18: đo trước, không ổn thì thay bằng #07 | vỏ kính vỡ trước, tháp ngã sát bên nhà xanh | 30 |
| 46 | U46 | Night Market | Nghỉ | không (phá đã tay) | 9–12 toà 15–25 m, vòng cung quanh quảng trường (khác lưới 3 × 3 của L39) | dây chuyền chạy theo vòng cung | 26 |
| 47 | U47 | Crown Tower | Thường | L2 quét · #11 đỉnh nặng lệch | tháp 64 m có khối đỉnh đua lệch, ngã theo phía nặng, quét 3 toà 18–25 m xếp chéo | khối đỉnh rời ra, lăn qua dãy | 26 |
| 48 | U48 | Steel Exchange | **Khó** | L6 dồn bom · #10 + #01 + #06 | hai cụm tách rời: tháp khung giằng thép (dồn bom một phía) + toà bê tông trụ dày; phải chia bom đúng, bỏ một cụm thì không đủ 85 % | hai tháp ngã ngược hướng nhau | 32 |
| 49 | U49 | Spiral Row | Nghỉ | không | 8–9 toà xếp xoắn ốc, thấp ở ngoài, tháp 60 m ở tâm; đẩy toà ngoài cùng là cả chuỗi chạy vào tâm | domino xoắn vào giữa, tháp tâm ngã cuối | 26 |
Số TNT là mức khởi đầu; lệch dải thì sửa kết cấu trước, không bớt bom. L50 (Boss) để lô sau.

Chung cho cả 5 màn (L1–5):
- Pad tâm (0, 0), mọi góc toà ≤ 17.7 m; khe giữa toà ≥ 2.5 m; ≤ 450 khối / màn; toà cao nhất ≥ 30 m (chặng gỗ), toà khác ≥ 12 m (gạch ≥ 15 m).
- Chân / cột cách nhau ≥ 5.5 m ở chỗ bài học cần "mỗi quả một chân" (tầm 1 TNT 3.8 m: < 5 m thì gãy theo cặp). U1 cố ý 4.6 m theo hàng (L1: 1 quả gãy 2 cột), 6.2 m giữa hai hàng.
- **Số Unity (U-53, RuleBench 17/12, `unity/.loop/reports/research-20261217-u53.md`):** tầm giết 1 TNT tính từ mặt khối: gỗ 3.3 m · gạch 2.5 m (1/3 chân gạch sống sót quả của chính nó) · bê tông 1.8 m. Mỗi quả một chân: tâm–tâm ≥ 5.5 m (≤ 7 % gãy kèm). Gãy theo cặp: chỉ chắc khi mặt cột kia ≤ 3 m từ TNT (gỗ); 4.6 m tâm–tâm với TNT ở mặt ngoài: 0/5 gãy cặp → U1 cần cột gần hơn (≤ 3.8 m) hoặc bài học đặt TNT giữa hai cột.
- Camera một luật (CAM-ONE), mở màn kết thúc ở xoay 45°; xoay camera chỉ mở ở slot 16 → **mọi chân bài học phải thấy từ góc mở màn**.
  Không toà nào đặt trên đường nhìn 45° qua chân toà khác (lỗi L3/L5 cũ). **U-46:** bố cục 5 màn đã chỉnh để chân bài học lộ 100 % ở **cả hai dấu**
  góc 45° (web +X+Z và Unity cũ −X+Z; U-12a đưa Unity về góc web). Kiểm: `python3 unity/levels-gd/occ45.py` (chiếu tia, pitch 0.36 rad, D 60/90/130 m
  + trực giao; exit 0 = sạch). Bài học thêm: **chân vuông (a × a) ở góc 45° luôn có 1 chân nằm thẳng sau chân chéo đối diện** → tháp/silo 4 chân
  dùng chân chữ nhật (chênh ≥ 1 m giữa hai cạnh) hoặc quay. Builder U-42 chạy lại occ45 với toạ độ thật trước khi xuất.
- Không gợi ý (RULES §7); không thùng đỏ, toà xanh, `hit7`, `drop7` (chưa tới slot). Vật lý Unity theo U-31 (toà chắc, vỡ thành khối).
- Builder mới `g7u*` trong `city-blast/pipeline7/engine.js` (U-42), có trang trí gắn khối; xuất sang Unity bằng exporter của U-32.

### L11–15 (U-83 lô 2, phiếu 19/12 PREP; cùng luật L6–10; chờ Gemini vẽ 3 PA mỗi toà như U-65)
| Slot | Mã | Tên | Bài học (ftip) | Cảm hứng | Toà | Vật liệu | TNT kho (mẫu) | Bậc |
|---|---|---|---|---|---|---|---|---|
| 11 | U11 | Clock Spire | Tip the clock tower onto the row. | tháp đồng hồ Gothic (LANDMARKS #1) + dãy phố | tháp 46 m + 3 nhà 15–16 m | gạch + gỗ | 22 (≈ 8) | Nghỉ (ngắn, ≥ 70 % đợt 1) |
| 12 | U12 | Tiered Pagoda | Heavy roofs fall far: pick the side. | tháp chùa 5 tầng mái cong (LANDMARKS #5) | tháp 45 m + điện 15 m + lầu chuông 16 m | gạch + gỗ | 24 (13–17) | N |
| 13 | U13 | Deco Steps | Knock the tallest into the next one. | toà Art Deco bậc thang (LANDMARKS #2) | 3 toà 50 / 38 / 28 m domino | gạch + gỗ | 24 (16–18) | N |
| 14 | U14 | Dome Opera | Stack TNT under one side of the dome. | nhà hát vòm Pháp thuộc (LANDMARKS #10) | khối vòm 46 m + sảnh cột 18 m + 2 cánh 16 m | gạch + gỗ | 26 (20–22) | **Khó** |
| 15 | U15 | Fire Hall | Tip it away from the blue building. | trạm cứu hoả gạch + tháp phơi vòi (cao tầng) | tháp 45 m + 2 nhà xe 13 m + trường xanh (keep) 10 m | gạch + gỗ + **toà xanh (mới)** | 24 (≈ 17) | Dạy toà xanh |
Đường TNT 26 (L10) → 22 / 24 / 24 / 26 / 24. Bậc theo tab "Kế hoạch 100 màn" (U-66 cột City Blast: L14 Khó, L15 toà xanh, L16 xoay camera).
Ràng buộc bố cục từ L6–10: đổ chỉ theo trục trội (`Sim.Go`), chỉ mặt x+ / z+ lộ ở góc mở màn → hướng đổ bài học là +x hoặc +z; Unity gạch đổ ngắn hơn web → đích trong ≤ 0.55–0.8 × H.
Landmark #6 (vỏ sò, lõi bê tông) và #8 (kính lõi bê tông) để sau L21 (bê tông). Không thùng đỏ / `hit7` / `drop7`.

### L16–20 (U-83 lô 3, phiếu 19/12 PREP; cùng luật; chờ Gemini vẽ 3 PA mỗi toà — `U-91`)
| Slot | Mã | Tên | Bài học (ftip) | Cảm hứng | Toà | Vật liệu | TNT kho (mẫu) | Bậc |
|---|---|---|---|---|---|---|---|---|
| 16 | U16 | Terminus Hotel | Turn the view. Tip the hotel back onto the station. | khách sạn nhà ga gạch đỏ mái mansard + sảnh ga mái vòm | khách sạn 45 m + sảnh ga 14 m + nhà chờ 15 m | gạch + gỗ | 22 (≈ 7–10) | Dạy xoay camera |
| 17 | U17 | Brewery Yard | Two ways down. Pick the one away from the blue. | xưởng bia gạch có tháp nấu mái đồng | tháp nhà ủ 30 m (Lead 19/12 20:4x, trước 45 m) + 2 nhà ủ 15 m + quán xanh (keep) 9 m | gạch + gỗ | 24 (≈ 9–11) | Thường |
| 18 | U18 | Gate Keep | Stone piers need two BLASTs. Hit the same side again. | tháp cổng thành đá có lối vòm | tháp cổng 46 m + 2 nhà gác 16 m | gạch + đá, `layer7` n 2 | 28 (24–26) | **Khó** |
| 19 | U19 | Granary Wharf | Rubble flies. Raise the Safety Net before you BLAST. | kho thóc bến cảng có tháp nâng hạt | tháp 45 m + 2 kho 15 m + bệnh viện xanh (keep) 10 m | gạch + gỗ | 22 (≈ 4–7 + Net) | Dạy Safety Net |
| 20 | U20 | Twin Spire Minster | Drop both spires back onto the nave. Turn the view. | nhà thờ lớn Gothic hai tháp | 2 tháp 46 m + lòng nhà thờ 24 m + trường xanh (keep) 10 m | gạch + đá | 30 (26–28) | **Boss** (đầu tiên) |
Đường TNT 24 (L15) → 22 / 24 / 28 / 22 / 30 (Khó/Boss không bóp bom, U-71 insight 2). LANDMARKS 1–10 đã dùng hết ở L6–L14 → nhánh "toà cao tầng có kiến trúc rõ" (RULES §4).
Từ L16 hướng đổ đúng được phép nằm ở mặt khuất (x− / z−): người chơi vuốt ¼ vòng (`CameraRig.DragEnd`; Unity không khoá vuốt theo màn). Hai việc cần trước khi đo lô này:
`U-92` thẻ khoảnh khắc "Swipe to turn" (intro `moment` chưa hiện trong Unity, cùng gốc `U-77d` (1)); `U-93` BotBench thử ở 4 góc ¼ vòng (bot hiện chỉ chạm từ góc mở màn).
Kính: L20 web cũ là màn kính — để L21+ cùng bê tông. Không thùng đỏ (L25) / `hit7` / `drop7`.

### L21–25 (U-83 lô 4, phiếu PREP 19/12; cùng luật; chờ Gemini vẽ 3 PA mỗi toà)
| Slot | Mã | Tên | Bài học (ftip) | Cảm hứng | Toà | Vật liệu | TNT kho (mẫu) | Bậc |
|---|---|---|---|---|---|---|---|---|
| 21 | U21 | Pilotis Tower | Concrete is tough. Stack TNT on each column. | toà văn phòng bê tông trên cột trần, lưới lam | tháp 60 m + chợ gạch 15 m | bê tông + gạch | 22 (4–6) | Dạy (bê tông), nghỉ sau Boss |
| 22 | U22 | Shell Hall | Two jobs. Keep TNT for the ferry hall. | bến cảng: nhà hát mái vỏ sò lõi bê tông (LANDMARKS #6) + tháp khách sạn + ga phà (U-99 #06 chia bom 2 cụm) | tháp 60 m + nhà hát 20 m + ga phà 16 m | bê tông + gạch | 22 (14–16) | N |
| 23 | U23 | Teal Curtain | Break the legs on one side, all together. | tháp kính xanh ngọc lõi bê tông (LANDMARKS #8) trên đế 4 chân mỗi mặt (U-99 #07, n 3) | tháp 64 m + 2 đế thương mại 15 m | bê tông + kính decor | 24 (16–18) | N |
| 24 | U24 | Civic Steps | The strong side faces you. Go round the back. | thị chính tháp hộp trên bệ cầu thang đá; mặt sau cột trần (U-99 #04 + #03) | tháp 62 m + 2 văn phòng sau 18 / 16 m + bệ đá 10 m | bê tông + đá | 26 (23–24) | **Khó** |
| 25 | U25 | Tram Depot | Red drums blow big. Put one TNT by them. | xưởng tàu điện mái răng cưa + tháp đồng hồ bể nước, thùng đỏ chân cột (U-99 #09 mức dạy) | tháp 62 m + xưởng 16 m + nhà ray 15 m | bê tông + gạch + **thùng đỏ (mới)** | 22 (8–10) | Dạy thùng đỏ |
Phiếu L22–25 viết 20/12 13:5x (build Claude). Đường TNT 22 (L21) → 22 / 24 / 26 / 22. Không `layer7` ở L24 (lỗi L18). L25: Unity chưa có thùng nổ thứ cấp như web — port trước khi đo (U25 phiếu §0).

### L26–30 (U-83 lô 5, phiếu PREP 20/12; cùng luật; chờ Gemini vẽ 3 PA mỗi toà — `U-113`)
| Slot | Mã | Tên | Bài học (ftip) | Cảm hứng | Toà | Vật liệu | TNT kho (mẫu) | Bậc |
|---|---|---|---|---|---|---|---|---|
| 26 | U26 | Harbour Control | Drop the tower on the sheds, not the blue clinic. | tháp điều hành cảng buồng kính đỉnh + kho container (U-99 #05 + #01) | tháp 62 m + 2 kho 14 / 12 m + trạm xanh (keep) 9 m | bê tông + kính decor + toà xanh | 24 (17–19) | N |
| 27 | U27 | Crown Exchange | The heavy top pulls. Blast under it. | toà giao dịch có khối vương miện đua lệch + sảnh kính rộng (U-99 #11 + #08) | tháp 64 m + sảnh kính 12 m + nhà phụ 16 m | bê tông + kính decor | 24 (17–19) | N |
| 28 | U28 | Tank Farm | Open the pump house first. Then light the drums inside. | khu bồn nhiên liệu: tháp xử lý, khoang thùng sau nhà bơm, 2 bồn tròn, tháp nước bẫy cạnh nhà xanh (U-99 #09 + #03 + #05) | tháp 62 m + 2 bồn 16 / 14 m + nhà bơm 5 m + nhà xanh 8 m | bê tông + gạch + thùng đỏ + toà xanh | 28 (24–26) | **Khó** |
| 29 | U29 | Car Park Tower | Tip the tower onto the car park. Watch it pancake. | tháp văn phòng dải cửa ngang + nhà xe 6 sàn hở dốc xoắn | tháp 60 m + nhà xe 18 m + ki-ốt 6 m | bê tông | 22 (15–17) | Nghỉ (≥ 70 % đợt 1) |
| 30 | U30 | Lift Bridge | Two towers, two ways down. Turn the view for the far one. | cầu nâng cảng hai tháp + nhịp cầu treo, nhà điều hành xanh dưới cầu (U-99 #06 + #05 + #09 + #04) | 2 tháp 62 m + nhịp cầu 14 m + xưởng 16 m + kho bến 15 m + nhà xanh 8 m | bê tông + đá + thùng đỏ + toà xanh | 30 (26–28) | **Boss** |
Phiếu L26–30 viết PREP 20/12 (98+). Đường TNT 22 (L25) → 24 / 24 / 28 / 22 / 30 (Khó/Boss không bóp bom). Không `layer7` (lỗi L18), không `hit7` (chưa có mốc Khai duyệt), không thẻ mới.
Hai điều đọc từ code khi viết phiếu: (1) **nổ không gây sát thương cho toà xanh** (`Sim.Boom` bỏ `keep`, `Sim.cs:820`): toà xanh chỉ hỏng do va chạm → bẫy OOPS phải là một khối đổ đè (L28 tháp nước WT), không phải thùng nổ cạnh toà xanh; (2) sát thương nổ không bị tường chặn, chỉ khoảng cách (TNT r 3.8 m, thùng r 3.0 m, U-107): "tường chắn" chỉ che chạm, muốn TNT trên tường không kích thùng thì mặt tường cách thùng > 3.8 m.

## Kế hoạch 100 màn (Khai duyệt dùng 17/12 21:00)
Nguồn duy nhất cho thứ ra mắt, bậc và dải độ khó từng màn: Sheet Khai, tab **"Kế hoạch 100 màn"** (RULES v2 + gạch ở 4; Khó ở x4/x5/x8, Boss ở x0 từ 20, Siêu khó 55/75/85/95; màn đầu tiên có thứ mới là "Dạy"). Ô cột "Cần Khai chốt" còn mở thì giữ mặc định trong bảng.

**Khai chốt 17/12 (sau 21:00):**
- Nhiều đợt nổ ra mắt ở **màn 10** (bậc Dạy); màn 33 thành Thường.
- Thứ tự làm: **L1–10 trước**, xong rồi lần lượt các màn còn lại **không** ra mắt cơ chế mới, theo đúng luật hiện tại.
- 6 cơ chế mới (đá/thùng bẫy 53, thứ tự đợt 62, ray 67, tường chắn 72, tấm đúc 77, bồn 82): **Khai xem sau**. Chưa làm, chưa thêm vào game (NONEW).
- **83–100 làm sau cùng**, bàn lại khi tới.

**Khai chốt 18/12 (sửa 11:5x): L1–5 phải PHÊ, không phải fair.** Ngưỡng thắng game giữ 85 %. Đặt đúng lời giải thì toà đổ TB ≥ 90 % trên ≥ 10 lượt Unity (không lấy số web), ≥ 9/10 lượt thắng ngay đợt 1; 1 lượt lẻ cần đợt 2 không phải FAIL. Ưu tiên cảm giác: sập to, dây chuyền nhanh, nổ đã mắt; dễ, không đòi lời giải chính xác. **Sửa 18/12 15:0x (Khai): từ L3 không cần thắng ngay đợt 1** — người chơi đặt một ít, bấm BLAST, rồi đặt tiếp; nhiều đợt là bình thường. Từ L3 chỉ cần 10/10 lượt thắng trong số đợt màn cho phép, TB ≥ 90 %; đo kiểu chơi nhiều đợt (đặt – BLAST – đặt tiếp), không ép đặt hết bom trong 1 đợt. L1–L2 (dạy) vẫn nên thắng ở đợt 1.

**Khai chốt 18/12 14:4x: từ L3 trở đi toà đặt thẳng trên đất, vật liệu chắc hơn, nhiều bom hơn (≥ 15 quả).** L1–L2 giữ toà trên chân để dạy bài học chân. Bài học chân/cột về sau chỉ dùng khi màn đó ra mắt cơ chế cần nó (U-70, U-76).

## Ba điều Khai yêu cầu bảo đảm (17/12 20:55)
1. **Độ khó theo luật web, đo được bằng số, phân loại được.** Dùng đúng RULES §2 (bảng dải) và §9 (cổng) của bản web, đo bằng bot chạy trên vật lý Unity (U-57), không đoán:
   | Bậc | Thắng lần đầu (bot thường, 10 lượt) | TNT dùng khi thắng |
   |---|---|---|
   | Dễ / Thường / Dạy / Nghỉ | 80–90 % | 70–80 % |
   | Khó | 30–50 % | 85–100 % |
   | Siêu khó / Boss | 25–35 % | 85–100 % |
   Mỗi màn có nhãn bậc theo spec **và** nhãn đo được từ bot; lệch dải là trượt, chỉnh lại (Sheet tab "Bot độ khó", U-58). Gemini chơi thử (U-45) là số bổ sung, không thay bot.
2. **Toà nằm trong khu (bãi vàng): cổng cứng.** Toà và mọi vật có vật lý / tính điểm nằm trong bãi, đo trên màn đã nạp (U-52). Vi phạm thì builder U-42 không xuất màn và bot U-57 báo trượt. Chỉ đồ trang trí không vật lý (R10) được ở ngoài.
3. **Toà đẹp, kiến trúc nổi tiếng hoặc cao tầng.** Toà chính mỗi màn là dáng "nhìn là nhận ra" của một công trình nổi tiếng (danh sách `city-blast/levels-gd/LANDMARKS.md`) hoặc toà cao tầng có kiến trúc rõ (tầng, mặt tiền, mái, lối vào, 3 chi tiết đặc trưng).
   - Chỉ lấy cảm hứng: không tên thật, không logo, không chữ, không chép đúng tỷ lệ (repo public, D-blast-LEGALSKIP).
   - Chiều cao theo chặng (RULES §4): gỗ ≥ 30 m, gạch ≥ 45 m, bê tông trở lên ≥ 60 m; đồ sộ bằng chiều cao.
   - Trong 3 phương án bản vẽ (P2, U-49) phải có ít nhất 1 phương án là công trình nổi tiếng dễ nhận ra.
   - Chấm kiến trúc độc lập (Gemini, không phải người dựng), 5 mục RULES §4, mỗi mục ≥ 4/5: đọc được ở cỡ điện thoại · chi tiết đặc trưng · tỷ lệ · không phải đồ chơi · ảnh game khớp bản vẽ (U-59).

## Luật bổ sung (Khai chốt 17/12 20:40, trang chọn luật)
Áp ngay cho mọi màn mới và L1–5 làm lại. Mã điểm theo trang chọn luật.
- **P2 · 3 phương án bản vẽ.** Mỗi toà có 3 phương án mặt đứng; chấm 1–5 theo: cấu trúc bài học, vật liệu đúng chặng, đồ sộ theo chiều cao, hợp cảm giác của thẻ. Chọn điểm cao nhất, ghi lý do trong `2-ART.md` mục "Phương án chọn" (U-49).
- **P3 · Cổng 0.** Chưa có spec + `2-ART.md` có "Phương án chọn" + ảnh concept, mặt đứng, mặt bằng thì không dựng. Kiểm: `python3 unity/tools/gate0.py U<n>` (U-50), exit 0 mới dựng.
- **P4 · Ảnh game khớp bản vẽ.** Gemini chấm từng toà khớp / không khớp với phương án chọn; không khớp là dựng lại toà đó (U-51).
- **B1 · Bãi vàng trên bản dựng thật.** Mọi toà và mọi vật tính điểm / có vật lý nằm trong bãi, đo trên màn đã nạp trong Unity, không chỉ trên spec (U-52). Đồ trang trí quanh lô (R10) không có vật lý, không tính điểm, được nằm ngoài bãi.
- **B4 · Luật engine đo lại trên Unity.** Các số ở mục "Chung" (tầm TNT 3.8 m, chân cách ≥ 5 m…) là số web; sau U-31 thay bằng số đo trên Unity (U-53). Tới lúc đó giữ số web.
- **B5 · Camera.** Một luật mọi màn, góc 45° như bản web (U-12a), không góc riêng từng màn. Không che chân: `occ45.py` exit 0 ở góc mở màn với toạ độ thật.
- **B6 · Sương mù.** Sương phủ toà chính ở góc mở màn ≤ 5 % (U-12 sửa, U-54 đo L1–36).
- **R9 · Hỗ trợ chạm** (đổi D-blast-TAPEXACT). Chạm trượt, hoặc trúng phần rộng < 24 pt trên màn hình → chọn phần đặt được gần nhất trong bán kính 22 pt (U-55). Bot đặt chính xác như cũ.
- **R10 · Đồ trang trí quanh lô** (đổi D-blast-PROPS "ít"). ≥ 25 đồ dễ nhận quanh lô ở góc mở màn (xe, rào, đèn, cây, người xem sau rào…), ngoài bãi, không vật lý, không che chân bài học, trong ngân sách hiệu năng (U-56).

Để sau (không làm lúc này): P1 giai đoạn A cả chặng · P5 một đòn bẩy / tối đa 4 vòng · P6 gói báo cáo so màn 32 · P7 Khai chơi rồi gõ "duyệt".
Không áp: P8 vòng học LEARNINGS từ mỗi lần Khai từ chối.

## Cần Lead / Khai quyết trước U-41
1. ~~Gạch ở slot 4~~ **Khai chốt 17/12 18:50: gạch mở ở 4** → thẻ "New: Brick" dời 11 → 4 (`Economy.cs`, U-47). U4/U5 giữ gạch.
2. **TNT** là số đoán đầu; tester đặt số thật ở U-42 (RULES §2: N dùng 70–80 % khi thắng).
3. Nơi lưu spec (trên).
