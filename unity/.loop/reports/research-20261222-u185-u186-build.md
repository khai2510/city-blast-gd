# U-185 + U-186: lượt build 22/12 ~17:30 (gộp wt-claude PREP 135, sửa 2 lỗi trong FAIL `test-20261222-1644.md`)

Người làm: Claude (lượt build). Unity 6000.7.0f1, `CityBlastU`, Game view 1080×1920. Save sao lưu trước và trả lại đúng từng byte (842 byte) sau khi kiểm.

## 1. Đổi gì so với bản PREP vừa gộp (`3ca1fa34`, `8c8bdea5`)
1. **Compile:** `Object.GetInstanceID()` là lỗi CS0619 ở 6000.7, nên `Sim.byRb` đổi sang khoá bằng chính `Rigidbody`.
2. **U-185, nổ trực tiếp** (lỗi chặn ở FAIL 16:44): `Boom`/`Strike` bỏ qua khối `keep` khi tính damage, nên trước đây một quả TNT đặt sát nhà xanh đẩy sập cả nhà mà vẫn 0 % OOPS. Giờ `Sim.Push` đánh dấu nhà xanh là "đã trúng" khi xung nổ chạm vào khối của nó với hệ số suy giảm `f > Sim.keepBlastF = 0.05`.
3. **U-185, mảnh vỡ:** `Fragment()` cắt mỗi khối thành tối đa 4 mảnh, nên mảnh ở L15 có cạnh 1.5–3.6 m. Ngưỡng cạnh 1.2 m đứng một mình thì không có mảnh nào là "nhỏ". Thêm điều kiện: một mảnh vỡ chỉ được tính là khối lớn khi nặng ≥ `Sim.keepFragMass = 1200 kg`. Ở L15, mảnh vỡ nặng 200–1 533 kg (trung vị 480), khối nguyên ≥ 3 770 kg, mảnh lõi tháp 1 606 kg, nên mảnh lõi vẫn được tính (không đè lên câu hỏi trong NEEDS_REVIEW 13:4x).
4. **U-186, `PlanLive`** (lỗi phụ ở FAIL 16:44: L10 đứng 89 % ở Plan suốt 8 s mà không thắng): giờ chạy suốt pha Plan, không tắt sớm khi toà còn nghiêng chậm. Thắng khi % ≥ đích được giữ 1 s, hoặc khi thế giới yên (yên 0.5 s, hoặc sau 3 s mà còn dưới 3 khối nhanh, hoặc trần 10 s như `WaveDone`). Bản cũ không có trần 10 s: thử ở L10 thì 80 mảnh rơi ra khỏi bãi giữ kết quả lại hơn 34 s ở 100 %.
5. `Sim.keepHitLog` (chẩn đoán, tối đa 200 dòng): ghi khối nào đánh dấu nhà xanh nào, với cạnh, khối lượng và vận tốc.

## 2. Kiểm trong Game thật (Play, `/tmp/cbm` probe qua `execute_code`)
| Ca | Kết quả |
|---|---|
| L15: 6 × `sim.Blast` sát tường trường (ca tái hiện của Gemini) | `keepHit` bật ngay (`by blast d 0.60 f 0.71`); 30/36 khối dời → **coll 83.3 %** (trước đây 0 %). Ảnh `mac-shots/u185-u186/u185-direct-blast-L15.jpg` |
| L15: 10 TNT ở chân tháp, phía xa trường | Thắng 97.2 %, coll 2.8 % (một bức tường `bkw` 5.45 m bay 9 m/s đập vào trường: khối lớn thật) |
| L15: TNT hướng về trường | OOPS 88.9 % (lõi tháp 8.98 m, 10 460 kg) |
| L15: về Plan rồi đẩy tháp về phía trường (đổ muộn) | **OOPS ngay trong Plan**, sau 0.5 s, coll 8.3 %, không phải đợi đợt sau. Ảnh `u186-L15-latefall-oops.jpg` |
| L10: về Plan ở 1.2 % rồi xô đổ tháp (đổ muộn) | % vượt đích lúc 1.4 s → **Win ngay ở Plan** lúc 3.3 s (giờ thật), vẫn đợt 2. Ảnh `u186-L10-planwin.jpg` |
| L28: TNT hướng về nhà xanh | OOPS 100 % (lõi `g7uPtCore` 85 t) |
| Nhịp hết đợt (BLAST → về Plan/Done) | L1 6.5 s (lần trước 7.2 s, ra Done), L10 11.5 s, L14 10.9 s: giống trước khi sửa (`WaveDone` không đổi) |
| Console | 0 lỗi suốt lượt |

## 3. Bot mù 10 × 3 vai (BotBench `StartBlind`, `metrics/bots-*.csv`)
| Màn | off (cờ tắt) | on (cạnh 1.2 m) | on3 (+ mảnh ≥ 1 200 kg) |
|---|---|---|---|
| L15 | OOPS 13/30 | 13/30 | 13/30 (on3b: 14/30) |
| L19 | 1 · 5 (off2) | 7 · 4 (on2) | 1 |
| L28 | 11 | 10 | 17 |
| L30 | 4 | 5 | 5 |

- **Bench không tất định giữa các đợt chạy**: cùng một build, L19 `gioi` ra 10/10 rồi 1/10 rồi lại 10/10. Về logic, U-185 chỉ có thể bớt lần đánh dấu chứ không thể thêm, nên số L28 on3 = 17 là nhiễu, không phải hồi quy. Số bot không đủ để đo tác động của U-185.
- `keepHitLog` của mọi lượt OOPS bot ở L15/L19/L28/L30 đều là khối nặng thật: lõi tháp (1.6–85 t, 3–22 m/s), mảnh lõi 2.5–4.4 t, tường W1 2 t. **Không có lượt OOPS nào của bot do mảnh nhẹ.** Các OOPS này đúng luật; muốn bớt thì phải sửa kết cấu (U-184 L28; L15 xem NEEDS_REVIEW 13:4x).
- Ca `gioi #3` của Gemini (thua vì 2 khối kính/chóp mái 172–207 kg bị hất ra, 2/36 = 5.6 %) giờ chỉ còn tính khi một khối nguyên ≥ 1.2 m, một mảnh ≥ 1 200 kg hoặc một cú nổ trực tiếp đã chạm vào trường.
