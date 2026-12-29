# Màn 41 · Harbour Hall · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + thép** (mở khu 5, L41–49). Bậc: **Nghỉ (R)** — sau Boss L40 (Twin Stage), trước L42 Thường (Back Court). Slot: 41.
Không bài học (thẻ README), không thẻ mới, không cơ chế mới, không toà xanh, không thùng. Kết cấu: một cú đổ lớn của tháp lên hội trường thấp dài (gần catalog U-99 #08 mức nhẹ, không bẫy).
Dải Nghỉ (RULES §2): bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 %. Luật L3+: 10/10 thắng, TB ≥ 90 %; màn Nghỉ ≥ 70 % lượt thắng ngay đợt 1.
Thay builder `U41` cũ trong `levels.js` (U-200: tháp gạch 45 m, chưa có phiếu, chưa JSON) — chiều cao chặng bê tông ≥ 60 m.

**Trạng thái (29/12 PREP 205):** phiếu xong, chưa dựng web, chưa JSON, chưa `2-ART.md`. Gemini vẽ 3 PA (§3) theo `reports/u237-20261229-L40-49-arch-ref.md` §3.2 (PA1 tháp cảng gạch–đá kem + đại sảnh vòm sườn đồng ngọc đã đề xuất).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Tip the tower onto the hall.** (6 từ, chỉ hiện khi thua) |
| dud | "Drop the tower on the hall!" (6 từ) |
| Cảm giác | "Tháp cảng 60 m đứng ở đầu một đại sảnh mái vòm dài. Hạ chân tháp phía sảnh, tháp nằm dài dọc sống mái, năm khoang vòm sập nối nhau như sóng." |
| Ấn tượng (wow) | sau cú chạm đất của đỉnh tháp, 5 khoang mái vòm sụp lần lượt từ đầu gần tới đầu xa (≥ 4/5 khoang trong ≤ 3 s), lồng kính đỉnh tháp lăn ra cuối sảnh |
| Lần thử đầu thất bại vì | hiếm (màn Nghỉ). Đánh sảnh trước (nhìn to, gần camera) → sảnh sập ~35–40 %, tháp đứng → đợt 2 hạ tháp vẫn thắng. Hạ cặp chân z+ → tháp ngã ra bến trống (+z), sảnh đứng (~60 %) → đợt 2 dọn sảnh |
| Bom | **24 TNT** (thẻ README). Lời giải mẫu 4 ở đợt 1 (+ 4–8 dọn nếu cần) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T tháp cảng | tháp vuông gạch nung ấm viền đá kem từng 3 tầng, cửa sổ đứng cao; tầng trệt sảnh vòm cửa gỗ–kính (tường thật, **không cột trần**, U-211); đỉnh lồng kính–đồng ngọc + cột cờ | 9 × 9 m, **60 m** | `g7uPilotis` 2 × 2 trụ góc bê tông 2.0 m, `gwall { shop: ['x+', 'z+'] }` (tường trang trí trên cột như L40), `stiff-tip pierTnt 2`, lõi ~9 đoạn như L29 |
| H đại sảnh cảng | thân đá kem, 5 vòm kính rộng mỗi mặt dài, **mái 5 khoang vòm cong đồng ngọc có sườn bê tông** giữa các khoang | 20 (x) × 10 (z) m, **12 m** (2 tầng 5 m + vòm 2 m) | 2 tầng, 6 hàng trụ theo x (5 nhịp) × 2 theo z; sàn mái chia theo khoang (`split [5, 1]`) để từng khoang rơi riêng; vòm là trang trí trên sàn mái từng khoang; `weak-tip pierTnt 1` |
Không tên thật, không chữ, không logo. Hai màn kề: L40 một đại tháp đá–đồng trầm → L41 bến cảng sáng tươi, tháp đứng – sảnh nằm ngang (ma trận chống lặp Gemini §2).
Khác L29 (Car Park Tower, cùng ý "tháp nằm lên khối thấp"): tầng trệt có tường (L29 cột trần), sảnh mái vòm theo khoang (L29 sàn hở chồng lớp), bảng màu gạch–kem–đồng ngọc (L29 bê tông xám).

## 3. Phương án vẽ (Gemini, P2 — chưa làm; gợi ý sẵn ở `u237` §3.2)
PA1 tháp cảng gạch `#C9785B` viền đá kem `#EFE7D8`, lồng đỉnh `#4A8C7D`; sảnh đá kem `#F2ECE0`, mái vòm đồng ngọc `#528E82` sườn bê tông (đề xuất) ·
PA2 xưởng phà bê tông xám + tháp kho tròn (lưu ý: xám nặng sau Boss) · PA3 bến du thuyền kính xanh + tháp trắng (lưu ý: lẫn màu nhà xanh `keep`).
Mọi PA: **5 khoang mái đọc được ở 393 px** (sườn nổi, khe tối giữa khoang — báo trước cảnh sập gợn sóng); 2 trụ góc x+ của tháp thấy rõ ở góc mở; không sơn xanh dương trên T/H (không màn nào có toà xanh ở đây nhưng giữ ngôn ngữ màu).

## 4. Bố cục (toạ độ web, Unity lật z)
Đổ **+x → H** (mặt x+ lộ ở góc mở). H dài theo +x ngay trên trục đổ.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | −11.0 | 0.0 | 9 × 9 | 60 |
| H | 6.5 | 0.0 | 20 × 10 (x −3.5 … 16.5) | 12 |
Pad (0, 0) r 19. Khe T–H 3 m (mặt x+ T ở −6.5, H từ −3.5). Góc xa: H (16.5, ±5) 17.2 m, T (−15.5, ±4.5) 16.1 m (≤ 17.7).
Khối lượng ước (chỉnh khi dựng): T ~60 %, H ~40 %. T đổ một mình ≈ 60 % → phải sập ≥ 3/4 H mới qua 85 %: cú đổ phải đè hết sảnh (0.55 × 60 ≈ 33 m tính từ chân, sảnh kết thúc ở 23 m từ chân — dư).
Góc mở (web +X+Z): H 12 m nằm +x của T, che một phần chân x+ của T theo đường chéo → builder chạy `occ45.py`: cả 2 trụ x+ của T lộ ≥ 50 % ở cả hai dấu; nếu bị che thì nới khe T–H 3 → 4 m (H dịch +x, rút H còn 19 m để giữ góc xa ≤ 17.7).
Trang trí quanh lô (R10, ngoài bãi, không vật lý): cần cẩu cảng, cọc neo, thuyền nhỏ, xe kéo hàng, đèn kè.

## 5. Kết cấu
- T: 4 trụ góc pierTnt 2, BaseRule n 2 → **2 TNT × 2 trụ x+** đổ +x. 1 TNT/trụ không gãy (bê tông 1.8 m, U-53). Cặp z+ → đổ +z ra bến trống.
- H: khoang mái nối khoang bằng bond yếu; tháp đè khoang gần → khoang rơi, sườn kéo khoang kế (domino ngang). Mục tiêu ≥ 80 % H chỉ từ cú đổ T.
- Rải sảnh trước (người mới): 8 TNT ở trụ H → H sập ~70 %, T đứng → đợt 2: 4 TNT trụ x+ T → thắng.
- Đường đúng: 4 (T) ≈ 90 % đợt 1; đợt 2 (nếu cần) 2–4 dọn đầu xa H. Khoảng 4–8 / 24.
- Luật "TNT dùng khi thắng 70–80 %" (RULES §2) khó đạt ở màn có lời giải 4 quả (như L29 15–17/22 là số người chơi rải thêm); 24 TNT để người mới rải thoải mái, không bóp bom. Lead/Khai biết.

## 6. Chuỗi wow (lời giải mẫu, 1 đợt)
Đợt 1: 2 + 2 TNT ở 2 trụ x+ → T nghiêng chậm rồi nằm dọc sống mái H; khoang 1 → 5 sập nối nhau, lồng kính đỉnh lăn ra cuối sảnh. ≥ 90 % ngay đợt 1 (≥ 7/10 lượt).

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (sàn mái chia khoang không tự rơi) |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng ngay đợt 1 |
| 3 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Nghỉ: thắng lần đầu 8–9/10 |
| 4 | khung Plan Phone 1080×1920 | T 60 m + H trong x 0.05–0.95, y 0.10–0.90 (H dài 20 m: kiểm mép x+) |
| 5 | bãi / occ45 / perf | ≤ 450 khối; occ45 exit 0 (trụ x+ T lộ) |
| 6 | phê | ≥ 4/5 khoang mái sập trong ≤ 3 s sau va chạm, 10/10 lượt lời giải |
| 7 | màn cuối build | L41 thành màn cuối: hết L40 → L41, hết L41 → "More Soon" |
Lệch dải: sửa kết cấu (khe T–H, pierTnt H, bond khoang) trước, không bớt bom (luật 19/12). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.
