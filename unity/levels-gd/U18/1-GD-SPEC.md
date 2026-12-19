# Màn 18 · Gate Keep · phiếu (U-83 lô L16–20, làm lại L18 cho bản Unity)

Chặng: gạch + đá. Bậc: **Khó (H)** (tab "Kế hoạch 100 màn": Khó ở x8 → L18). Slot: 18.
Thay `L18.json` "Watch Keep" (web cũ, H, 24 TNT, luật `hard7` + `layer7` (n 2, key `hrc`) + `hit7`, không plan web; Unity sweep thắng 92.8 % sau 8 đợt / 32 TNT).
Giữ **luật `layer7`** (đã port U-19: `LevelData` đọc `rules.layer7` → `layer7Keys`, `layer7N`; `Sim.Damage` chặn mỗi đợt ở `hp / n`) — không thêm cơ chế mới; bỏ `hit7` / `hard7` (một nguồn khó cho rõ).
Dải H (RULES §2): bot thường thắng lần đầu **30–50 %, nhắm 45–50** (U-71 insight 1), thua sát 75–84 %; TNT dùng khi thắng 85–100 %. Màn Khó không thẻ intro.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Stone piers need two BLASTs. Hit the same side again.** |
| Cảm giác | "Cổng thành đá cao 46 m có lối vòm xuyên qua, hai nhà gác hai bên. Trụ đá rất dày: một lần nổ chỉ làm nứt. Nổ lại đúng chỗ đó, trụ mới gãy và cổng thành đổ ập lên nhà gác." |
| Khoảnh khắc "phê" | đợt 2: hai trụ nứt cùng gãy, cả khối cổng 46 m nghiêng chậm rồi đè nát nhà gác, bụi đá phủ quảng trường |
| Lần thử đầu thất bại vì | đợt 1 dồn đủ bom vào 2 trụ, cổng không đổ (trụ chỉ nứt, hp còn một nửa — có vết nứt rõ) → người chơi rải đợt 2 sang trụ khác/nhà gác → hết bom, thua sát 75–84 % |
| Bom | **28 TNT** (L17 24 → 28: Khó, không bóp). Lời giải mẫu ≈ 24–26 |
| Mới | không thẻ (Khó) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | cổng thành thời Trung cổ trên cầu đá (tháp cổng vuông, lối vòm lớn, lỗ châu mai, mái chóp cao) với 2 nhà gác thấp (LANDMARKS #9 pháo đài đã dùng ở L8 là tường bao; đây là **tháp cổng** — dáng khác). Không tên thật |
| Dáng từ xa | tháp cổng đá xám ấm, lối vòm nhọn lớn xuyên qua theo trục z, hàng lỗ châu mai + tháp canh con ở 4 góc đỉnh, mái chóp slate cao; hai nhà gác gạch mái ngói hai bên |
| 3 chi tiết | 1. lối vòm lớn có song sắt (portcullis, decor) · 2. 4 tháp canh con nhô ở góc đỉnh + lỗ châu mai · 3. mái chóp slate cao có cờ đuôi nheo (không huy hiệu thật) |
| Chiều cao | tháp cổng T **46 m** (thân 34 + mái chóp 12); nhà gác G1, G2 16 m |
| Vật liệu | 4 trụ góc T đá dày (key riêng trong `rules.layer7`, n 2, pierTnt 3 mỗi đợt), thân gạch/đá lõi ẩn, lối vòm = khoảng trống giữa 2 cặp trụ; G1/G2 gạch `weak-tip` pierTnt 3 |

## 3. Phương án vẽ (Gemini, P2)
a. tháp cổng thành + 2 nhà gác (đề xuất) · b. tháp cổng cầu đá trên sông + 2 nhà thu thuế · c. khải hoàn môn đá có tháp chuông + 2 doanh trại.
Mọi PA: 4 trụ góc to, nhìn ra là "chỗ chịu lực"; lối vòm ở giữa (không có gì để đánh ở giữa).

## 4. Bố cục
Lối vòm chạy theo z (cổng nhìn về camera). Đổ **+x → G2** (thấy ngay) hoặc **−x → G1** (cần xoay). Đổ ±z: quảng trường / sau cổng trống.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp cổng | 0 | −2 | 10 × 8 m (chênh 2 m: trụ x+ sau không nằm sau trụ x+ trước ở 45°, U-46) | 46 m |
| G1 nhà gác trái | −11.5 | −2 | 7 × 10 m | 16 m |
| G2 nhà gác phải | 11.5 | −2 | 7 × 10 m | 16 m |
Pad (0, −1), r 18; góc xa nhất G1/G2 (±15, −7) ≈ 16.5 m. Khe T – G 3 m. Khối lượng ≈ T 55 · G1 22 · G2 23 %.
Trụ góc T: 3 × 3 m ở 4 góc; lối vòm rộng 4 m (x −2 … 2). occ45: 2 trụ mặt x+ lộ 100 % ở góc mở màn.

## 5. Kết cấu (cái khó)
- **`layer7` n 2 trên 4 trụ góc T**: mỗi đợt trụ chỉ mất tối đa ½ hp (`Sim.Damage` nhánh layer7). 3 TNT/trụ/đợt đủ lấy ½. Cần **2 trụ cùng phía × 2 đợt** = 12 TNT mới đổ.
  Unity **không hồi hp lúc BLAST** (khác web v10, notes U-19): hư hại đợt 1 giữ sang đợt 2 → đúng ý bài học. Nếu sau này port hồi hp thì phải giữ ngoại lệ cho key layer7 (như web RC_KEEP).
- Vết nứt nhìn thấy sau đợt 1 (decor nứt theo mức hỏng m14 chưa port — notes U-32): **cần** có dấu hiệu trụ đã nứt, nếu không bài học không đọc được → `Fx`/tint hỏng (Gemini) — xem §8.
- T `stiff-tip` n 1 shove 2.5; G1/G2 `weak-tip` pierTnt 3; T đè G thì G sập trọn.
- Đường thua sát: đổ T sang G2 (12 TNT, ~78 %), rồi thiếu bom cho G1 nếu đợt 2 bị rải → 75–84 %.

## 6. Chuỗi wow (lời giải mẫu, 3 đợt)
Đợt 1: 3 TNT trụ x+ trước + 3 TNT trụ x+ sau (6) → trụ nứt, T đứng (~5 %). Đợt 2: lặp 6 TNT cùng 2 trụ → T đổ +x đè G2 (~78 %).
Đợt 3: 3 TNT góc G1 (hoặc xoay, 3 TNT mặt x− G1) → ≥ 85 %. Tổng 15 / 28; người chơi thường mất 1 đợt rải → 24–27.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (T nặng trên 4 trụ + lối vòm: kiểm võng xà vòm) |
| 2 | `layer7` | log: trụ x+ sau đợt 1 với 3–6 TNT còn đúng ½ hp (±1); đợt 2 → chết |
| 3 | bot thường (U-57, ≥ 10) | **30–50 %** thắng lần đầu (nhắm 45–50), thua sát 75–84 % |
| 4 | TNT dùng khi thắng | 85–100 % |
| 5 | lời giải mẫu ≥ 10 lượt | ≥ 9/10 thắng, TB ≥ 88 % |
| 6 | rải 28 TNT (mỗi trụ 3 + nhà gác) 1 đợt | < 60 % (trụ chỉ nứt) |
| 7 | khung / bãi / occ45 / perf | như U11 |
| 8 | phê | T đổ nguyên khối đè G2 ở 10/10 lượt lời giải, mái chóp vỡ khi chạm đất |

## 8. Điểm mở
- **Dấu hiệu "trụ đã nứt"** sau đợt 1 (ẩn = người chơi tưởng bom vô dụng): Unity có tint hỏng theo hp không? Nếu không → việc art Gemini (tint/nứt theo `hp / hp0` cho khối key layer7), ghi khi dựng; không chặn phiếu.
- Bot thường > 50 %: pierTnt 3 → 4 mỗi đợt. < 30 %: `layer7N` 2 giữ, giảm hp trụ (pierTnt 3 → 2.5) trước khi thêm bom.
- Giữ id key trụ trong `rules.layer7.keys` (exporter đã xuất `rules.layer7`, U-19) — builder `g7u.js` phải đặt key riêng (vd `g7uGkPier`).
</content>
</invoke>
