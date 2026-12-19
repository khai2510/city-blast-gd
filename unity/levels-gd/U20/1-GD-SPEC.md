# Màn 20 · Twin Spire Minster · phiếu (U-83 lô L16–20, làm lại L20 cho bản Unity)

Chặng: gạch + đá. Bậc: **Boss** (tab "Kế hoạch 100 màn": Boss ở x0 từ L20 — Boss đầu tiên; banner BOSS, vignette cam, `WinCoins` 100, offer booster trước màn U-23a). Slot: 20.
Thay `L20.json` "Needle Court" (web cũ, bậc R, kính "Glass breaks. It holds nothing up."). Kính để ở L21+ cùng bê tông (theo web), không ra mắt ở Boss.
Luật: toà trên đất, chắc, nhiều bom; độ khó ở kết cấu + gộp các bài đã học (xoay L16, toà xanh L15, trụ đá L18), **không bóp bom** (U-71: Boss vẫn 28–30 TNT).
Dải Boss: bot thường thắng lần đầu **25–35 %**, thua sát 75–84 %; TNT dùng khi thắng 85–100 %. Không thẻ intro.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Drop both spires back onto the nave. Turn the view.** |
| Cảm giác | "Nhà thờ lớn Gothic hai tháp chuông cao 46 m nhìn ra quảng trường, ngôi trường xanh ngay trước cửa. Đổ về phía trước là đè trường. Xoay ra sau, hạ từng tháp ngửa đè sập lòng nhà thờ dài." |
| Khoảnh khắc "phê" | tháp thứ nhất ngã ngửa đập gãy mái lòng nhà thờ; tháp thứ hai theo sau, cả khối 60 m sập thành một dải bụi đá |
| Lần thử đầu thất bại vì | bom mặt z+ của tháp (mặt tiền đẹp nhất, ngay trước camera) → tháp đổ về trước đè trường → "OOPS!"; hoặc chỉ hạ 1 tháp + lòng nhà thờ → thiếu bom cho tháp thứ hai, thua sát 75–84 % |
| Bom | **30 TNT** (L19 22 → 30: Boss). Lời giải mẫu ≈ 26–28 (87–93 %) |
| Mới | không thẻ (Boss) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | nhà thờ lớn Gothic mặt tiền hai tháp (dáng đặc trưng dễ nhận của nhiều thành phố châu Âu; không lấy một công trình cụ thể, không tên thật) |
| Dáng từ xa | hai tháp vuông đá kem có trụ đỡ góc bậc thang, cửa sổ hoa hồng tròn giữa hai tháp, chóp nhọn rỗng có móc trang trí; lòng nhà thờ dài mái slate dốc, trụ bay (flying buttress) hai bên |
| 3 chi tiết | 1. cửa sổ hoa hồng tròn + 3 cửa vòm nhọn mặt tiền (decor giữa hai tháp) · 2. chóp nhọn 8 cạnh có móc (crocket) + tháp con góc · 3. hàng trụ bay hai bên lòng nhà thờ |
| Chiều cao | tháp W1, W2 **46 m** (thân 32 + tầng chuông 6 + chóp 8); lòng N 24 m (mái tới 28); trường K (keep) 10 m |
| Vật liệu | 4 trụ góc mỗi tháp đá (pierTnt 4; **không** `layer7` — xem §5), thân gạch lõi ẩn, tầng chuông nhóm riêng nặng; lòng N gạch, hàng trụ hai bên `stiff-tip`; mái gỗ + slate decor; K keep (`keep.name` "the school") |

## 3. Phương án vẽ (Gemini, P2)
a. nhà thờ lớn hai tháp + lòng dài + trường xanh trước quảng trường (đề xuất) · b. toà thị chính hai tháp đồng hồ + hội trường dài + thư viện xanh ·
c. tu viện hai tháp chuông + nhà dài + nhà khách xanh. PA a phải nhận ra ngay "nhà thờ lớn Gothic" (cửa sổ hoa hồng + 2 chóp).

## 4. Bố cục
Ràng buộc: hướng đúng là **−z** (mặt sau tháp, cần xoay), mặt z+ (thấy ngay) đổ vào trường → OOPS.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| W1 tháp trái | −5 | 4 | 7 × 8 m | 46 m |
| W2 tháp phải | 5 | 4 | 7 × 8 m | 46 m |
| N lòng nhà thờ (dài theo z) | 0 | −8 | 12 × 14 m | 24 m |
| K trường xanh (keep, dài theo x) | 0 | 13 | 10 × 6 m | 10 m |
Pad (0, −1), r 18; góc xa nhất K (±5, 16) ≈ 17.7 m (sát biên: nếu bãi trượt → K 9 × 5 ở z 12.5), N (±6, −15) ≈ 15.2 m.
Khe hai tháp 3 m (x −1.5 … 1.5; mặt tiền + cửa hoa hồng là decor bắc qua khe, không vật lý). Khe tháp – N (z 0 / z −1) 1 m: N gần như dính chân tháp (tháp ngửa chắc chắn đè N). Khe tháp – K 2 m.
Khối lượng ≈ W1 25 % · W2 25 % · N 50 %. W1 ngã +x đè W2 (domino) có thể → ghi số (cách khác, không phải lời giải chính).

## 5. Kết cấu (cái khó)
- Mỗi tháp: tầng trệt mở 3×3 trụ, 4 trụ góc đá pierTnt 4 + trụ giữa, `stiff-tip` n 1: 4 TNT trụ giữa mặt nào → đổ mặt đó. Tầng chuông nặng nhóm riêng.
- **Hai tháp, hai lần**: tháp đổ −z chỉ đè nửa N phía nó; N cao 24 m, hàng trụ `stiff-tip` → nếu cả 2 tháp đổ −z thì N sập trọn; chỉ 1 tháp → N còn ~50 % → cần dọn.
- K: keep 5 %. TNT lời giải (mặt z− tháp) cách K ≥ 12 m; mặt z+ cách K 2 m → mảnh văng của chính quả nổ có thể làm K hỏng nhẹ: Net (mở L19) dùng được, đây là thứ người chơi giỏi nghĩ tới.
- Không `layer7` (đã là Khó L18; Boss gộp xoay + keep + 2 tháp, không thêm nguồn khó thứ tư). Không `hit7` / `drop7`.

## 6. Chuỗi wow (lời giải mẫu, 2–3 đợt)
Xoay về +X−Z. Đợt 1: 4 TNT trụ giữa mặt z− W2 + 4 TNT trụ giữa mặt z− W1 → hai tháp ngửa đè N (~85–92 %).
Đợt 2: 3–4 TNT dọn hàng trụ N còn đứng / đống cao. Tổng ≈ 12–16 / 30 cho người biết; người chơi thường mất 1 đợt sai (z+ hoặc 1 tháp) → 22–28.
Bot thường (không xoay, U-57 hiện tại) gần như chỉ có mặt z+/x+ → OOPS hoặc thiếu → dưới dải; xem §8.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy; K 0 % |
| 2 | bot thường (U-57, ≥ 10, **có xoay**) | **25–35 %** thắng lần đầu, thua sát 75–84 % |
| 3 | TNT dùng khi thắng | 85–100 % |
| 4 | bài sai 4 TNT mặt z+ 1 tháp ≥ 5 lượt | 5/5 "OOPS!" |
| 5 | lời giải mẫu ≥ 10 lượt | ≥ 9/10 thắng, TB ≥ 88 %, K ≤ 2 % |
| 6 | chỉ 1 tháp −z + dọn N bằng TNT còn lại | thua sát 75–84 % ở ≥ 3/5 lượt (Boss "suýt qua") |
| 7 | khung Plan / bãi / occ45 (trụ z− lộ sau khi xoay) / perf (≈ 300 thân) | như U11; K trong khung |
| 8 | phê | 2 tháp ngã đè N ở 10/10 lượt lời giải, tầng chuông vỡ khi chạm đất |

## 8. Điểm mở
- **Bot chưa xoay**: `BotBench` chép camera góc mở màn một lần (U-57) → bot không chạm được mặt x− / z−. L16/L17/L20 cần bot thử ở 4 góc ¼ vòng (chép camera sau khi đặt `baseYaw` ±π/2, π). Việc gameplay nhỏ trong `Assets/Scripts/Editor/BotBench.cs` (công cụ Editor, không vào game) → ghi QUEUE `U-93`.
- Cổng 2 trên bot có xoay mà > 35 %: trụ góc pierTnt 4 → 5. < 25 %: khe tháp – N 1 → 0.5 m hoặc N `weak-tip`.
- Nhãn Boss (`L.boss`) đọc từ JSON: exporter phải ghi `boss: true`, `tier: "B"`; kiểm banner BOSS + thưởng 100 xu.
</content>
</invoke>
