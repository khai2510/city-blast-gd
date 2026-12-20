# Màn 26 · Harbour Control · phiếu (U-83 lô L26–30, làm lại L26 cho bản Unity)

Chặng: **bê tông** + kính decor + **toà xanh**. Bậc: **Thường (N)** (màn đầu lô, sau Dạy thùng L25). Slot: 26.
Thay `L26.json` "Rail Terminus" (web cũ, N, 8 TNT < 15, cao 15.9 m, pad null, bãi FAIL +2.0 m).
Không thẻ mới, không cơ chế mới. Kết cấu: catalog U-99 **#05 toà xanh chặn hướng đổ thuận tay** + **#01 cột bê tông dồn bom** (như L21).
Dải N (RULES §2): bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 %. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.
Bài học từ curve-review L16–20 (§3.2 L17): màn N có toà xanh **không phạt OOPS ngay cú đặt đầu tiên ở góc mở màn**: mặt đánh thuận tay nhất ở `q0` không được là mặt đổ đè toà xanh.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Drop the tower on the sheds, not the blue clinic.** |
| Cảm giác | "Tháp điều hành cảng bê tông 62 m, buồng kính trên đỉnh. Một bên là dãy kho container, bên kia là trạm y tế xanh. Chọn đúng mặt cột, tháp nằm dài trên kho." |
| Khoảnh khắc "phê" | buồng kính đỉnh tháp vỡ tung khi đập xuống mái kho, container văng |
| Lần thử đầu thất bại vì | dồn bom ở mặt z+ (mặt có trạm xanh phía sau) vì cột z+ gần camera hơn → tháp đổ +z, sượt trạm xanh → OOPS; phải nhìn thấy trạm xanh **trước** khi đặt (trạm lộ rõ ở `q0`) |
| Bom | **24 TNT**. Lời giải mẫu 17–19 (~75 %) |
| Mới | không (toà xanh dạy L15, bê tông L21) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | tháp điều hành cảng biển hiện đại: thân bê tông vuông thon dần, buồng điều khiển kính nghiêng ra ngoài trên đỉnh, ăng-ten radar. Không tên thật |
| Dáng từ xa | thân bê tông xám sáng 54 m + buồng kính xanh lam rộng hơn thân 1.5 m mỗi phía (8 m) + cột radar mảnh; bên +x dãy kho container mái vòm thấp nhiều màu; bên +z trạm y tế xanh nhỏ có chữ thập trơn (không chữ) |
| 3 chi tiết | 1. buồng kính đua ra (đọc là "mái nặng") · 2. ăng-ten radar quay (decor tĩnh) · 3. kho container xếp chồng 2 tầng màu đỏ/xanh/vàng |
| Chiều cao | tháp H **62 m** (54 thân + 8 buồng); kho K1 14 m, K2 12 m; trạm xanh B 9 m |
| Vật liệu | H bê tông, 4 cột góc pierTnt 2 (như L21), tầng trệt mở (`openSkin`); buồng kính decor trên sàn bê tông; K1, K2 bê tông nhẹ + mái gỗ `weak-tip`; B `keep` |

## 3. Phương án vẽ (Gemini, P2)
a. tháp điều hành cảng + kho container (đề xuất) · b. tháp hoa tiêu bến phà + nhà kho hàng rời · c. tháp quan sát sân bay nhỏ + 2 hangar mái vòm.
Mọi PA: buồng kính đỉnh rộng hơn thân (dáng "nặng đầu" đọc ở 393 px); trạm xanh lọt trọn khung, đứng trơ trọi một phía để người chơi đọc được "đừng đổ về phía này".

## 4. Bố cục
Đổ **+x → K1 + K2** (mặt x+ lộ ở góc mở màn +X+Z). Đổ +z: đè trạm xanh B → OOPS.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| H tháp điều hành | −7 | −2 | 9 (x) × 8 (z) m, cột góc 2 × 2 m | 62 m |
| K1 kho container | 7 | −4 | 12 × 9 m | 14 m |
| K2 kho container | 8 | 7 | 10 × 8 m | 12 m |
| B trạm y tế xanh (keep) | −6 | 15 | 8 × 6 m | 9 m |
Pad (0, 3), r 19. Khối lượng ước H 52 · K1 28 · K2 20 %: bỏ sót K2 → ~80 % (thua sát).
Khe H – B (mép) 10 m: cột z+ gãy đơn lẻ thì tháp **chỉ nghiêng** không tới B (curve-review L17: không OOPS tức thì vì 1–2 quả); 2 cột z+ cùng lúc mới đổ +z tới B.
B nằm **sau** H theo trục +z, không trên đường nhìn 45° tới cột x+ của H (occ45 phải sạch cả 4 cột H).

## 5. Kết cấu (bài học)
- H: 4 cột bê tông pierTnt 2, BaseRule n 2 (2 cột cùng cạnh) → **4 TNT x+** đổ +x. Buồng kính đỉnh làm trọng tâm cao: đổ dứt khoát, xa (0.6–0.75 × H ≈ 37–46 m: đủ phủ K1, gần K2 — đo Unity, gạch/bê tông Unity đổ ngắn hơn web).
- K1: H đè ≥ 80 %. K2: H đè một nửa; cần **2 cột × 2 TNT = 4** đợt 2 (hoặc 1–2 đợt 1 nếu người chơi thấy trước).
- Kho container: decor container trên mái K là khối nhẹ có vật lý (tính điểm) → văng khi H đập (phê), không chặn đường đổ.
- Đường đúng: 4 (H) + 4 (K2) + 4–6 dọn mảnh/sót → 12–16 + thử 2–3 → 17–19 / 24 (~75 %).
- Dồn sai z+: OOPS chỉ khi **≥ 2 cột z+** gãy cùng lúc (đo `w2` B): tránh lỗi L17.

## 6. Chuỗi wow (lời giải mẫu, 2 đợt)
Đợt 1: 2 TNT × 2 cột x+ của H → H ngả +x, buồng kính vỡ trên K1, K2 sụp một nửa. Đợt 2: 2 cột còn đứng của K2 (4) + dọn sót. ≥ 90 %, B 0 %.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, B hỏng 0 % (≤ 2 %) |
| 3 | bài sai: 2 TNT × 2 cột z+ ≥ 5 lượt | ≥ 4/5 OOPS (B > 5 %) |
| 4 | 1 TNT ở 1 cột z+ (cú đặt thử) ≥ 5 | 0 OOPS (B ≤ 5 %) — luật curve-review |
| 5 | bot thường ≥ 10 (BotBench mù 3 hồ sơ U-97) | 80–90 % thắng lần đầu |
| 6 | TNT dùng khi thắng | 70–80 % |
| 7 | khung Plan Phone 1080×1920 | H 62 m + K1 + K2 + B trong x 0.05–0.95, y 0.10–0.90 |
| 8 | bãi / occ45 / perf | ≤ 450 khối |
| 9 | phê | H đổ nguyên khối 10/10, buồng kính vỡ, container văng |

## 8. Điểm mở
- Nếu Unity đổ ngắn (H không tới K2): dời K2 về x 6, z 5 (giữ khe ≥ 2.5 m với K1) trước khi đổi cột.
- Bot thường < 80 % vì OOPS: dời B xa thêm (z 16–17) nếu khung cho phép; không bớt bom.
- Dáng "nặng đầu" của buồng kính có thể làm Unity đổ chéo +x+z → sượt B: đo hướng đổ 10 lượt, nếu > 1 lượt lệch thì giảm khối lượng buồng (decor không vật lý).
