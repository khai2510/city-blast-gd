# Màn 16 · Terminus Hotel · phiếu (U-83 lô L16–20, làm lại L16 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Dạy — Xoay camera** (intro `rotate` at 16 `moment` "Swipe to turn"; tab "Kế hoạch 100 màn": L16 xoay camera). Slot: 16.
Thay `L16.json` "Station Hotel" (web cũ, bậc N, 12 TNT, ftip "Turn the view. Tip it over the back.", keep "the hospital").
Luật: toà trên đất, chắc, nhiều bom; phê; ftip chỉ hiện khi thua. Dải Dạy: bot thường 80–90 %, TNT dùng 70–80 %.
Từ L16 mặt x− / z− chạm được sau khi vuốt ¼ vòng (`CameraRig.DragEnd`, `|dx| > 40 px`) → **màn đầu tiên mà hướng đổ đúng nằm ở mặt khuất**.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Turn the view. Tip the hotel back onto the station.** |
| Cảm giác | "Khách sạn ga gạch đỏ cao 45 m đứng trước nhà ga. Phía trước chỉ là quảng trường trống. Vuốt để xoay, nhìn ra sau: hạ khách sạn ngửa ra sau đè sập sảnh ga và mái che sân ga." |
| Khoảnh khắc "phê" | xoay xong thấy cả dãy nhà ga nằm sau lưng khách sạn; khách sạn ngửa ra sau, mái mansard đập xuống mái vòm ga, cả hai cùng sập |
| Lần thử đầu thất bại vì | bom mặt z+ / x+ (mặt thấy ngay) → khách sạn đổ ra quảng trường trống, nhà ga đứng nguyên → ~45–55 % sau đợt 1. Thấy rõ: "phía sau còn nguyên". Còn bom để làm lại đợt 2 (kho dư) |
| Bom | **22 TNT** (L15 24 → 22). Lời giải mẫu ≈ 8–10 (xoay + 4 TNT + dọn) |
| Mới | thẻ khoảnh khắc "Swipe to turn" — **chưa hiện trong Unity** (§8) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | khách sạn nhà ga gạch đỏ thời Victoria: tháp góc, mái mansard dốc có cửa sổ mái, đồng hồ nhỏ; sau lưng là sảnh ga mái vòm kính-sắt (toà cao tầng có kiến trúc rõ). Không tên thật |
| Dáng từ xa | khối khách sạn gạch đỏ viền đá kem 9 tầng, mái mansard slate có chóp nhọn ở góc; sau nó sảnh ga dài mái cong và mái che sân ga thấp |
| 3 chi tiết | 1. mái mansard slate + cửa sổ mái + chóp góc · 2. cửa sổ vòm viền kem từng tầng, đồng hồ trên mặt tiền z+ · 3. mái vòm ga cong (decor trên khung gạch) có cửa hồi nửa tròn |
| Chiều cao | khách sạn T **45 m** (thân 38 + mansard 7); sảnh ga S 14 m (mái vòm tới 17); nhà chờ B 15 m |
| Vật liệu | T gạch lõi ẩn, tầng trệt mở (như L11–L13 PREP (11)), mansard nhóm riêng nặng; S gạch + khung, mái vòm decor (không kính vật lý — kính ra mắt sau); B `g7uBrickHouse` |

## 3. Phương án vẽ (Gemini, P2)
a. khách sạn ga + sảnh ga mái vòm phía sau + nhà chờ (đề xuất) · b. toà bưu điện trung tâm + nhà phân loại thư phía sau · c. khách sạn bến tàu + kho hải quan phía sau.
Mọi PA: **đích nằm sau lưng toà chính (−z) và bên trái (−x)**, phía trước (z+) và phải (x+) trống (quảng trường).

## 4. Bố cục
Camera mở màn ở +X+Z (thấy mặt x+, z+). Đích ở −z (S, chính) và −x (B, phụ) → phải xoay.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T khách sạn | 5 | 6 | 8 × 9 m | 45 m |
| S sảnh ga (dài theo x) | −2 | −8 | 20 × 8 m | 14 m |
| B nhà chờ | −9 | 5 | 8 × 10 m | 15 m |
Pad (0, −1), r 18; góc xa nhất B (−13, 10) ≈ 17.0, S (−12, −12) ≈ 16.3, T (9, 10.5) ≈ 15.2 m.
Khe T – S (z 1.5 / −4) 5.5 m, T – B (x 1 / −5) 6 m. Khối lượng ≈ T 45 % · S 35 % · B 20 %.
Khách sạn che một phần S ở góc mở màn (chủ ý: "có gì đó sau lưng"); S phải lộ ≥ 50 % chiều ngang ở góc mở màn (occ45 trên khối thật) để người chơi biết có đích.
Sau xoay ¼ vòng sang +X−Z: mặt z− của T lộ 100 % (occ45 ở yaw mới — builder tính thêm).

## 5. Kết cấu
- T `stiff-tip` n 1 pierTnt 4 (như L11): 4 TNT trụ giữa mặt nào → đổ mặt đó. Mansard nhóm riêng nặng: rơi xa, đập S.
- S: hàng trụ gạch `stiff-tip`, bị T đè thì sập trọn; tự đứng thì 3–4 TNT trụ trước.
- B: `weak-tip` pierTnt 3, 3 TNT 1 góc. T đổ −x (xoay sang −X+Z) đè B — cách khác, chỉ ~65 %.
- Không keep (toà xanh vừa dạy ở L15; L16 chỉ dạy một thứ). Không `hit7` / `drop7` / `layer7`.

## 6. Chuỗi wow (lời giải mẫu)
Vuốt ¼ vòng (thấy mặt z−). Đợt 1: 4 TNT trụ giữa mặt z− T → ngửa đè S (~80 %). Đợt 2: 3 TNT góc B → ≥ 90 %. Tổng ≈ 7 / 22.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải mẫu (xoay + chạm, đặt – BLAST – đặt tiếp) ≥ 10 lượt | 10/10 thắng, TB ≥ 90 % |
| 3 | bài sai: 4 TNT mặt z+ T (không xoay) | T đổ ra quảng trường, S + B đứng: < 60 % sau đợt 1 |
| 4 | bot thường (U-57 **có xoay**, `U-93`) | 80–90 % thắng lần đầu |
| 5 | thẻ "Swipe to turn" | hiện 1 lần lần đầu vào L16 (cần port, §8) |
| 6 | khung / bãi / occ45 (mặt z− T sau xoay, S ≥ 50 % ở góc mở) / perf | như U11 |
| 7 | phê | T ngửa đè S ở 10/10 lượt lời giải, mansard vỡ trên mái ga |

## 8. Điểm mở
- **"Swipe to turn" chưa có trong Unity**: `Intros.Due` (`Economy.cs:104`) chỉ lấy `how == "new" / "unlock"` → các intro `moment` (`steps` L10, `rotate` L16) không bao giờ hiện. Cùng gốc với `U-77d` (1) "Blast again!". Port theo web (thẻ/khoảnh khắc + tay chỉ vuốt) → QUEUE `U-92` (claude, logic) + phần nhìn Gemini. Không có thẻ thì bài học L16 vẫn chơi được (ftip khi thua nói "Turn the view") nhưng tệ hơn nhiều.
- Xoay camera có bị khoá trước L16 không? Đọc `CameraRig.DragMove/DragEnd`: **không khoá** — mọi màn đều vuốt được. Không đổi (web cũng mở sẵn; thẻ chỉ là dạy).
- Nếu người chơi đổ T ra quảng trường rồi vẫn thắng nhờ dư bom (dọn S + B bằng 10 TNT): chấp nhận (Dạy, phê), ghi số.
</content>
</invoke>
