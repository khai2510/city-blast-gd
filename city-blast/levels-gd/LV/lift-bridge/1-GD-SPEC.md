# Màn 30 · Lift Bridge · phiếu (RULES.md v1, lane C, D-blast-LVPROC3)

Chặng: bê tông (21–30). Bậc: **Super Hard / Boss**. Slot: 30. Toà chính giữ nguyên (CH21-30-ARCH-DRAFT: "30 giữ nguyên toà").
Phạm vi (Lead 09/12, phương án c): chỉ sửa tầm nhìn, đo lại, park. TNT > 20 cho màn giữ toà chính H/SH: chờ Khai ("Cần Khai", dòng luật TNT>20).

## 0. Trước (09/12, ws-lv-c)
Bot thường 1/10, thua 50–54 % (9/10 là "HIT A BLUE BUILDING"); expert 0/10 (39 %); TNT 6; yaw riêng 0.65.
Nguyên nhân: hai toà xanh phía trước đứng ngay trước chân hai tháp → chạm vào chân là bom rơi lên toà xanh; F/C nằm sau hai tháp (không thấy chân, §6).

## 1. Thẻ màn (giữ bài học)
| Mục | Nội dung |
|---|---|
| Bài học | Mặt trong: hai tháp đổ vào nhau ("Inner sides: they fall together.") |
| Lần thử đầu thất bại vì | nổ mặt trước/ngoài → tháp đổ ra trước/ra ngoài đè toà xanh |
| Bom | 6 (giữ; §3 chờ Khai). Lời giải: 2 mặt trong mỗi tháp + F + C → 95,1 % |

## 4. Đổi
| Phần | Trước | Sau |
|---|---|---|
| camera | yaw 0.65 | 0 (CAM-ONE) |
| 2 toà xanh trước | z 8,9 | z 14 (không che chân tháp; tháp đổ về trước vẫn chạm → bẫy giữ nguyên) |
| F văn phòng, C kho gạch | sau tháp (x ±8, z −18) | ra ngoài tháp (x ±17, z −19), 2 nhịp |

## 5. Bảng cổng (RULES §9) — PARKED 09/12 (lv.js check, bot 10 casual + 3 expert, gate.js 30/30)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| A | lv.js check | exit 0 | exit 1 (8 mục) | trượt |
| 1 | đứng yên | 0 % | 0 % | đạt |
| 3 | 3 quả tốt nhất | < 50 % | 55 % | trượt |
| 4 | nửa số bom (3) | < 85 % | 49 % | đạt |
| 6 | bot thường lần đầu | 25–35 % | **5/10** (trước 1/10) | trượt (cao hơn dải 15 điểm) |
| 7 | TNT dùng khi thắng | ~90 % | 100 % | đạt |
| §2 | thua sát | không < 50 % | 85–86 % | đạt |
| §3 | TNT > 20 | | 6 | trượt (chờ Khai) |
| 11 | sập lớn · dây chuyền | ≥ 50 % · có | 51–52 % · B → A 14 % | đạt · trượt |
| 8, 10 | tester · kiến trúc | | chưa | — |
