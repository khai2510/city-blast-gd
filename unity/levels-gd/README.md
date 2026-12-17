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

Chung cho cả 5 màn:
- Pad tâm (0, 0), mọi góc toà ≤ 17.7 m; khe giữa toà ≥ 2.5 m; ≤ 450 khối / màn; toà cao nhất ≥ 30 m (chặng gỗ), toà khác ≥ 12 m (gạch ≥ 15 m).
- Chân / cột cách nhau ≥ 5.5 m ở chỗ bài học cần "mỗi quả một chân" (tầm 1 TNT 3.8 m: < 5 m thì gãy theo cặp). U1 cố ý 4.6 m theo hàng (L1: 1 quả gãy 2 cột), 6.2 m giữa hai hàng.
- Camera một luật (CAM-ONE), mở màn kết thúc ở xoay 45°; xoay camera chỉ mở ở slot 16 → **mọi chân bài học phải thấy từ góc mở màn**.
  Không toà nào đặt trên đường nhìn 45° qua chân toà khác (lỗi L3/L5 cũ). **U-46:** bố cục 5 màn đã chỉnh để chân bài học lộ 100 % ở **cả hai dấu**
  góc 45° (web +X+Z và Unity cũ −X+Z; U-12a đưa Unity về góc web). Kiểm: `python3 unity/levels-gd/occ45.py` (chiếu tia, pitch 0.36 rad, D 60/90/130 m
  + trực giao; exit 0 = sạch). Bài học thêm: **chân vuông (a × a) ở góc 45° luôn có 1 chân nằm thẳng sau chân chéo đối diện** → tháp/silo 4 chân
  dùng chân chữ nhật (chênh ≥ 1 m giữa hai cạnh) hoặc quay. Builder U-42 chạy lại occ45 với toạ độ thật trước khi xuất.
- Không gợi ý (RULES §7); không thùng đỏ, toà xanh, `hit7`, `drop7` (chưa tới slot). Vật lý Unity theo U-31 (toà chắc, vỡ thành khối).
- Builder mới `g7u*` trong `city-blast/pipeline7/engine.js` (U-42), có trang trí gắn khối; xuất sang Unity bằng exporter của U-32.

## Cần Lead / Khai quyết trước U-41
1. ~~Gạch ở slot 4~~ **Khai chốt 17/12 18:50: gạch mở ở 4** → thẻ "New: Brick" dời 11 → 4 (`Economy.cs`, U-47). U4/U5 giữ gạch.
2. **TNT** là số đoán đầu; tester đặt số thật ở U-42 (RULES §2: N dùng 70–80 % khi thắng).
3. Nơi lưu spec (trên).
