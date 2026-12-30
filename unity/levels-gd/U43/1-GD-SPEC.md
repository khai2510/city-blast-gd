# Màn 43 · Fuel Yard · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + thùng đỏ** (khu 5). Bậc: **Thường (N)** — sau L42 Thường (Back Court, L1 ngắm hướng), trước L44 Thường (Arcade Front, L3 phá trước mở sau). Slot: 43.
Bài học (thẻ README): **L5 thứ tự nổ** — "chọn toà nào ngã trước để không chặn nhau" (LESSONS-6-10 §2) · catalog U-99 **#09 chuỗi thùng đỏ trong lõi**. Không thẻ mới, không cơ chế mới (thùng đỏ đã dạy ở L25, dùng lại ở L28/L30), không toà xanh.
Khác L44 (L3): ở L43 chân cả hai toà đều với tới ngay từ đầu; cái chặn là **đường đổ**, không phải lối vào chân.
Tầng trệt **có tường** cho cả hai toà (U-211: L42 đã dùng suất cột trần duy nhất của cửa sổ L40–49). Tường mặt trước là kính cửa hàng (`gwall.shop`) để thấy thùng đỏ bên trong.
Dải Thường (RULES §2): chơi mù 10 lượt 3 vai ≥ 8/10 thắng (QUEUE U-236). Từ L3 nhiều đợt là bình thường: sai thứ tự mất một đợt, không mất màn.

**Trạng thái (30/12 PREP 210):** chỉ phiếu. Chưa `2-ART.md` (Gemini U-237, gợi ý `reports/u237-20261229-L40-49-arch-ref.md` §3.4 PA1), chưa dựng web, chưa JSON, chưa Unity. Dựng web chỉ sau khi lô L40–L42 qua chấm (PREP 209).

**Trạng thái (30/12 PREP 211): đã dựng web (`levels.js` U43), CHƯA JSON. Bẫy thứ tự KHÔNG có trên web → NEEDS_REVIEW, chờ Lead chọn hướng.**
- Thùng: mỗi thùng gây 130–200 hp lên trụ cách 1.9 m (1 TNT ≈ 210). Chỉ thùng thì không gãy trụ `pierTnt 2.7` (1 TNT vào một hàng: 1/4 trụ x+ gãy, 1.2 %). Lời giải mẫu đổi theo L28: **1 TNT cạnh mỗi trụ x+ (4 TNT)**, thùng làm nốt; T2 `pierTnt 2.7 → 2` (2 thùng/trụ, không phải 3; hàng T2 còn 4 thùng vì 9 × 8 m không đủ chỗ cho 5 mà giữ khe với trụ).
- Đo: đứng yên 0 bond; lời giải 1 đợt **100 %**; T2 rồi T1 (2 đợt) 17.6 → 97.3 %.
- **Sai thứ tự (T1 trước): 90.8 % thắng đợt 1**: T1 đè nát T2 (T2 xuống 78 %), không tựa vào nó. Hai vòng đòn bẩy §5.1, không biến thể nào xuống dưới 88 %: T2 `shove 1.5 / 0.5`, khe 1.5 m, T2 cao 38 / 44 m, rộng 10 × 8, 9 × 10, lõi `chp 16`, kết hợp (88.6–94.5 %).
- Theo §5.1, nếu không đạt thì giữ màn là Thường "chuỗi thùng". Hướng cho Lead: (a) giữ như vậy (màn nghỉ có thùng, thứ tự nào cũng thắng; thứ tự đúng cho cú đổ sạch hơn: 100 so với 90.8); (b) đổi bài học L43 sang thẻ khác trong README; (c) bẫy kiểu khác: T1 đổ trước thì đè lên toà xanh hoặc vùi hàng thùng T2 (cần thiết kế lại).

**Trạng thái (30/12 PREP 212):** `2-ART.md` có (Gemini U-237, **PA1** tháp năng lượng BT sáng–thép chì + tháp bồn, thùng `#FF3B30`, bãi vạch vàng, 20/20). Bảng màu web L43 đã khớp PA1 (`#D4DAE0` / `#556270` / `#E5B23A`). `gate0` ĐẠT. Vẫn NEEDS_REVIEW (bẫy thứ tự), chưa JSON.

**Trạng thái (30/12 build 11:3x): Lead chọn (a) — màn Thường "chuỗi thùng", bỏ bẫy thứ tự. L43.json đã vào Unity.** ftip "Blast right beside the red drums." (6 từ), dud "Not yet. Light the drum row!" (6 từ). T1 `shove 6 → 8` (Unity `43:S` WRONGSIDE 1/3 ở 6 → 6/6 OK(tipped) ở 8; web check 43 exit 0 không đổi, lời giải 100 %). Unity: đứng yên 0 bond, lời giải 4 TNT 13/13 WIN (TB ≥ 99.9 %, f11), khung Plan 1080×1920 x 0.262–0.733 y 0.225–0.874. Một hàng thùng nổ một mình (7 thùng T1) không đổ T1 (2 %): đúng theo §5.1, cần TNT cạnh trụ. Mục §1 ftip/dud và §7 bài 3 (sai thứ tự) không còn áp dụng.

**Trạng thái (30/12 PREP 267, Khai gỡ chặn 20h):** khôi phục bản `3c78ff70` (T1 `shove 8 shoveAll 1`) + **T2 `shoveAll: 1`** (trước chỉ 1 sàn T2 nhận lực đẩy, nay cả 17). Web check 43 exit 0 (fails 0, lời giải 100 %, đứng yên 0). Chờ Unity: `m6phys 43:S:T1` và `43:S:T2` ≥ 6/6 OK(tipped), rồi chơi 3 lượt (TESTER §3). Kính tầng trệt đục che thùng đỏ → U-237.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Drop the short tower first.** (5 từ, chỉ hiện khi thua) |
| dud | "Not yet. Clear its landing!" (4 từ) |
| Cảm giác | "Bãi nhiên liệu sạch, lạnh, sáng: tháp năng lượng 62 m và tháp bồn 36 m đứng sát nhau thành một hàng, cả hai nhìn ra bãi trống sơn vạch vàng. Sau kính tầng trệt thấy dãy thùng đỏ xếp sát nhau." |
| Ấn tượng (wow) | thùng đỏ nổ chạy dọc từng quả (0.11 s mỗi quả) dưới tháp bồn, nó gập ra bãi; ngay sau đó chuỗi thứ hai chạy dưới tháp 62 m và tháp lớn nằm dài qua đống đổ ra tận cuối bãi |
| Lần thử đầu thất bại vì | đánh tháp cao trước (mục tiêu to, dễ thấy): tháp 62 m ngả +x, tựa vào vai tháp bồn và đứng chống chéo, cả hai còn cao → ≈ 45–60 %. Nhìn là hiểu: "cái thấp chắn đường đổ". Đợt 2 kích thùng tháp bồn → cả hai đổ ra bãi, vẫn thắng |
| Bom | **26 TNT**. Lời giải mẫu 2 (1 TNT ở chuỗi thùng T2 rồi 1 TNT ở chuỗi thùng T1, đúng thứ tự, 1 hoặc 2 đợt). Không dùng thùng: 3 TNT/cột (pierTnt 2.7) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T1 tháp năng lượng | thân bê tông sáng lạnh, khung thép xám chì lộ ở 4 góc, ban công kỹ thuật viền vàng mỗi 3 tầng; tầng trệt là **sảnh điều khiển kính** (mặt x+ và z+), sau kính thấy **"cột sống" thùng đỏ** chạy dọc mặt x+ | 10 (x) × 10 (z) m, 59 m thân + mái kỹ thuật ≈ 62 m | `g7uPilotis` 2 × 2 trụ góc `pw 2.0`, `gh 8`, `gwall { shop: ['x+', 'z+'] }`, `ind: 1` (ống đứng, sàn lưới như L28), `stiff-tip pierTnt 2.7`, `shove 6 + shoveAll` (như L28/L41), `ns 7` |
| T2 tháp bồn | khối bê tông thấp vuông vức đội **2 bồn trụ** trên mái (trang trí), dải cửa sổ ngang; tầng trệt mặt x+ / z+ kính, thấy hàng thùng đỏ thứ hai | 9 (x) × 8 (z) m, 33 m thân + bồn ≈ 36 m | `g7uPilotis` 2 × 2 trụ `pw 1.8`, `gh 6`, `gwall { shop: ['x+', 'z+'] }`, `stiff-tip pierTnt 2.7`, `shove 3` |
Thùng đỏ (prop `tank` như L25/L28, `dd 1.6`, `dh 2.4`, toạ độ trong khung của toà):
- T1 (7 thùng, một hàng dọc mặt x+ bên trong kính): 3 ôm góc trong mỗi trụ x+ như L28 `[4.0, ±2.1] [2.1, ±4.0] [2.25, ±2.25]` + 1 nối giữa `[4.0, 0]` (khe mép–mép 0.5 m → nổ dây chuyền chắc; tầm nổ thùng 3.0 m).
- T2 (5 thùng): `[3.5, ±1.9] [1.9, ±3.0]` + `[3.5, 0]` (đo lại theo `pw 1.8`, giữ khe ≤ 1 m).
- Một TNT ở bất kỳ thùng nào trên hàng → cả hàng nổ (chạy từ quả gần TNT ra hai đầu) → gãy cả hai trụ x+ → toà ngả +x.
Không tên thật, không chữ, không logo. Màu (`P.pal`, chỉ trang trí, theo u237 §2): bê tông `#D4DAE0`, khung thép `#556270`, viền ban công / vạch bãi `#E5B23A`, thùng `#FF3B30`. **0 gạch đỏ / cam** quanh thùng.

## 3. Phương án vẽ (Gemini, P2 — **đã chọn PA1** 20/20, `2-ART.md`; gợi ý gốc u237 §3.4)
Mọi PA: thùng đỏ đọc được ở 393 px qua kính tầng trệt **ở góc mở**, cả hai hàng; T1 phải đọc là "to và nặng", T2 là "thấp, chắc, đứng ngay trên đường đổ của T1". Bãi trống +x phải đọc là chỗ hạ cánh: nền bê tông sơn ô vàng, vài ống nằm thấp (trang trí `kd`, không khối vật lý), không vật gì cao quá 1 m.

## 4. Bố cục (toạ độ web, Unity lật z)
Một hàng theo +x: T1 → T2 → bãi trống. Cả hai đổ **+x**.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T1 | −9.0 | −1.0 | 10 × 10 (x −14 … −4, z −6 … 4) | 59 (+ mái) |
| T2 | 2.5 | −2.0 | 9 × 8 (x −2 … 7, z −6 … 2) | 33 (+ bồn) |
| bãi (trang trí) | 7 … 19 | −7 … 5 | trống | ≤ 1 |
Pad (0, 0) r 19. Khe T1–T2 **2 m** (ngắn để T1 đổ trước thì tựa vào T2 ở góc nhỏ, không kịp lấy đà). T2 phủ 8/10 m chiều z của T1 (z −6 … 2) để T1 không trượt qua mép.
Góc mở +X+Z: hàng thùng T2 (mặt x+) lộ hết; trụ x+ z+ của T1 (−4.5, 3.5) lộ qua mép z+ của T2, trụ x+ z− của T1 khuất sau T2 — **theo thiết kế**: hàng thùng nối từ góc thấy được sang góc khuất, một TNT ở đầu thấy được là đủ. Góc xa T1 (−14, −6) cách tâm pad 15.2 m (≤ 17.7).
Khối lượng ước (chưa đo): T1 ≈ 65 %, T2 ≈ 35 %.

## 5. Cần kiểm tra (web trước, Unity sau)
1. **Bẫy thứ tự có thật không:** T1 đi trước → T1 tựa vào T2 và đứng chống (mục tiêu < 75 % đợt 1, 3/3 lượt). Rủi ro chính: T1 đẩy đổ luôn T2 (domino) → sai thứ tự vẫn thắng đợt 1, bài học mất. Đòn bẩy theo thứ tự: khe 2 → 1.5 m; T2 rộng `hx 4.5 → 5`; T2 `shove 3 → 1.5`; T2 cao 33 → 38 m. Không đạt sau 2 vòng: giữ màn là Thường "chuỗi thùng" (đúng thứ tự cho cú đổ sạch hơn), ghi NEEDS_REVIEW cho Lead.
2. **Đúng thứ tự:** T2 đổ hết ra bãi (không bật ngược −x vào chân T1) trước khi T1 tới; T1 nằm dài qua đống T2. Mục tiêu ≥ 90 % (1 đợt nếu đặt T2 trước T1 trong cùng đợt, hoặc 2 đợt).
3. Chuỗi thùng: 1 TNT ở thùng đầu z+ của mỗi hàng → `fuelBooms` = 7 (T1) / 5 (T2), cả hai trụ x+ gãy. 1 TNT đặt cạnh trụ x+ không thùng (đứng ngoài kính) → trụ không gãy.
4. Đứng yên 10 s: 0 bond vỡ; thùng không đè trụ khi đứng (khe ≥ 0.1 m với trụ / tường kính trang trí).
5. `occ45.py`: ghi số trụ T1 lộ (dự kiến 1/2 trụ x+, theo thiết kế); `m6gate`: 2 toà tầng trệt có tường (không cột trần), toà chính ≥ 60 m.
6. Trụ tầng trệt mảnh ≈ 0.25 (`pw/gh`: T1 2.0 / 8, T2 1.8 / 6 = 0.30) — bài học U-236 PREP 209 (`m6phys S` với shoveAll cần trụ mảnh). Đo `m6phys 43:S` ≥ 3 lượt.

## 6. Chuỗi wow (lời giải mẫu)
Đặt 1 TNT ở thùng đầu z+ của T2, rồi 1 TNT ở thùng đầu z+ của T1 (cùng đợt: T2 nổ trước 0.2 s) → hàng thùng T2 nổ chạy dọc, T2 gập ra bãi → hàng thùng T1 nổ chạy dọc, tháp 62 m ngả +x, nằm qua đống T2 ra cuối bãi. Nếu cùng đợt chưa đủ thời gian cho T2 dọn đường (đo ở mục 5.2): lời giải là 2 đợt, T2 rồi T1.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 10 s | 0 bond gãy |
| 2 | lời giải mẫu 10 lượt P+B | ≥ 9/10 thắng, TB ≥ 90 % |
| 3 | sai thứ tự (T1 trước, 3 lượt) | < 80 % đợt 1; đợt 2 vẫn thắng được |
| 4 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Thường ≥ 8/10 thắng |
| 5 | khung Plan Phone 1080×1920 | T1 62 m + T2 + mép pad x+ trong x 0.05–0.95, y 0.10–0.90 |
| 6 | `m6gate` / perf | exit 0; ≤ 450 khối; `m6phys 43:S` OK(tipped) 3/3 |
| 7 | màn cuối build | hết L42 → L43, hết L43 → "More levels soon" |
Lệch dải: sửa kết cấu (khe, cao/rộng T2, `pierTnt`) trước, không bớt bom (luật 19/12). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.
