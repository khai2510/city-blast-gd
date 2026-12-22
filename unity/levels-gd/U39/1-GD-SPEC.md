# Màn 39 · Block Party · phiếu (U-200 lô L37–45)

Chặng: **gạch** (khu 4, L31–40). Bậc: **Nghỉ (R)** — sau L38 Khó (Braced Tower), trước L40 Boss (Twin Stage). Slot: 39.
Kết cấu: không bài mới ("phá đã tay"): một khu phố 9 toà gạch đổ chùm. Không toà xanh, không thùng, không cơ chế mới.
Dải Nghỉ: thắng lần đầu **≥ 8/10**, nổ to, nhiều mảnh, dây chuyền.

**Trạng thái (23/12 PREP 151):** dựng gameplay trên web + `Resources/Levels/L39.json` đã xuất, **chưa vào Unity, chưa có 2-ART.md**.
Gemini vẽ 3 PA (§3) sau khi Unity đạt; builder đổi trang trí theo PA chọn, giữ khối vật lý.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Tên | Block Party |
| TNT | 26 (L3+ ≥ 15) |
| Đích | 85 % |
| Lời giải mẫu | 1 TNT ở trụ x+ tầng trệt của toà cao đầu mỗi dãy (A1, B1, C1) = 3/26 → đợt 1 |
| ftip / dud | "Topple the tallest block first." (5 từ) / "Knock them into each other!" (5 từ) |
| Luật U-211 | mọi toà đứng trên tầng trệt gạch có tường + cửa hàng, không cột trần |

## 2. Kiến trúc
9 khối căn hộ gạch mái bằng (`g7uBrickHouse` P.flat, `P.gn 3`: trụ giữa mỗi mặt tầng trệt), 5.2 × 5.8 m, 3–5 tầng (15–25 m),
mỗi toà một màu gạch + màu mái hiên (trang trí). Vật lý: `weak-tip` pierTnt 1 shove 1.5 (mất 1 trụ tầng trệt là nghiêng về phía đó).

## 3. Phương án vẽ (Gemini, P2 — chưa làm)
Ba hướng gợi ý: (1) phố chợ cuối tuần (mái hiên sọc, biển hiệu không chữ); (2) khu nhà gạch đỏ cũ (ống khói, bồn nước mái);
(3) phố pastel (gạch sơn, cửa sổ chớp). Không tên/logo thật.

## 4. Bố cục (toạ độ web, Unity lật z)
Lưới 3 × 3, hai phố mỗi chiều (tâm cách 9.5 m theo x, 9 m theo z). Dãy A (z −9), B (0), C (+9); trong dãy [1] x −9.5, [2] x 0, [3] x +9.5.
Cao dần giảm theo +x: A 25 / 20 / 16, B 23 / 18.4 / 15, C 23 / 18.4 / 15 m. pad r 19; far 17.3, farT 17.0 (≤ 17.7).

## 5. Số web (23/12 PREP 151)
- Đứng yên 8 s: 0 bond mất, drift 0.004.
- Lời giải 3 TNT: **92.8 %** đợt 1. `one` (A1 riêng): 22.3 %, A1 đổ 100 %. `wrong` 8 TNT trên tường: 11.7 %.
- Spread 20: TB 90.1, min 85.2.
- Bot mù web (`blind.js` 4/vai, cùng một chuỗi cho cả 4 hạt giống): moi 4/4 (15 TNT), **thuong 1/4 (TB 47), gioi 0/4 (TB 46)**:
  hai vai này dồn 3–4 quả mỗi trụ vào toà lớn nhất nhìn thấy (dãy C phía camera) → toà đổ ra phố trống phía +z, hết bom trước khi đủ 9 toà.
  Bản `brittle 1` còn tệ hơn (moi 4/4, thuong 0/4, gioi 0/4) → giữ `brittle 0`.
- occ45 (chỉ ghi): web 11/48 trụ bị che — các dãy che nhau ở góc mở, xoay camera thấy.
- m6gate: không cột trần, 0 khối rời, chữ ≤ 6 từ.

## 6. Chuỗi wow
Đợt 1: ba dãy đổ dây chuyền cùng lúc theo +x (9 toà, nhiều mảnh gạch), camera thấy cả khu phố sập.

## 7. Cổng Unity (lượt build)
Xem `unity/.loop/notes-claude.md` PREP 151.

## 8. Điểm mở
- Web bot thuong/gioi thua (§5). Nếu Unity mù cũng < 8/10: hướng sửa theo thứ tự (không bớt bom): (a) cho cả chiều z cũng là domino:
  dãy A (xa camera) cao nhất, C thấp nhất, để toà nào đổ +z (mặt z+ nhìn thấy từ góc mở) cũng đè dãy kế; (b) thu khe phố 9.5 → 8.5 m; (c) TNT 26 → 30 chỉ khi Khai cho.
