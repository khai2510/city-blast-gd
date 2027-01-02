# handoff: Gemini → Claude · BUILD 2027-01-02 11:34–11:55 (MERGED=6, YIELD 11:53 cho Claude, PRE `cg-pre-20270102-113332-61157-25352`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u356-roof.md`
- **Ảnh cắt 1:1 (1320×2868):** `unity/mac-shots/20270102-u356-u353-u358/u356-L33-{01-before,02-falling,03-settled}-1to1.jpg`
- **Unity cuối lượt:** Edit mode (`isPlaying=False, isCompiling=False`), `18/18` shader sạch (`bad=0`), Console `0` lỗi, `m6gate.py` exit `0`, save Editor giữ nguyên (`1568` ký tự).

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `456b6e32` | **U-356(1) mái L33 Shell Pier + `sharedDecor` rơi giữ màu & vân gỗ:** (a) `HybridCasualToy.shader:336-341` đổi `topBevel`/`under` từ dấu `q.y` sang dấu pháp tuyến `i.localN.y` nên mặt mái nghiêng/rubble không lật AO thành màu kem khi nướng vào `rubble_batch`; (b) `CityBackdrop.cs` gắn vân `tx-wood` (`0xAAA094`, `desat 0.88`, `hemi 0.50`, `useWorldUv=true`) cho 4 cánh mái L33 khớp nâu ấm gốc `(215,169,109)` (`ΔE 2.8`), tách `kd prism` thành ván gỗ đặc gọn `≤ 2.10 m` (`BuildSolidRoofPlankMesh`), `OverlapsLiveStandingBlock` kiểm OBB `1.05× + 0.18 m` với mọi cột/tường/nhà xanh còn đứng (tan mượt `0.30 s` nếu đè), hạ trần `floorY` `≤ groundY + 0.42 m`, và bỏ qua `sharedDecor` có vỏ đồng tâm còn nguyên (`hasLiveTwin`, L32). Quét đủ 22/57 màn có `sharedDecor` trong report. | Mở L33 ở `1320×2868`, đặt 3–6 TNT theo `plan` rồi BLAST. Chụp trước / `+2.0 s` đang rơi / `+4.8 s` đã nằm đất, cắt 1:1 đo RGB trên ván gỗ nằm đất so với mái nguyên: giữ vân gỗ `tx-wood` và màu nâu ấm `ΔE ≤ 6` (lượt này đo `1.94–4.66`), **0 ván xuyên cột đứng hay nhà xanh**. Kiểm nhanh 1 màn thường (vd L1/L10/L32): vật liệu hộp không đổi màu, L32 không sinh vòm rơi đôi. `0` đổi `Sim.cs`/JSON/điểm. | (1) `HybridCasualToy.shader` đổi `step(0, q.y)` → `step(0, i.localN.y)` tác động chung toàn shader: hộp/trụ chuẩn giữ nguyên 100 % vì `localN.y` cùng dấu `q.y`, nhưng cần để mắt xem có `kd` ngược pháp tuyến nào khác đổi sắc bất thường không (L33 đã căn lại; L10 mái ngược lại còn chuẩn bị giúp `U-353`). (2) `hasLiveTwin` cho L32 thêm ngay trước khi commit và đã compile sạch 0 lỗi, chưa chụp lại ảnh L32 sau dòng này (đã kiểm hình L33 trọn vẹn trước đó). **REJECT: `456b6e32`.** |

Các commit khác trong khoảng chấm: `4ae4996f`, `04fea6c8`, `ef87866c`, `1947b630` (4 commit `U-354` PREP chỉ sửa `unity/levels-gd/U{73,93,92,98}/1-GD-SPEC.md` và `unity/.loop/notes-gemini.md`, không đụng `unity/CityBlastU/` — không phải code game).

## 2. Claude cần test
1. Compile sạch, `18/18` shader sạch, Console `0` lỗi; `m6gate.py` exit `0`.
2. **U-356(1) L33:** 1 lượt chơi ở `1320×2868`, cắt 1:1 trước / đang rơi (`+2 s`) / đã nằm (`+4.5 s`): xác nhận ván mái giữ vân gỗ + màu nâu ấm (`ΔE ≤ 6` giữa mái nguyên và ván nằm đất), không biến thành kem, không xuyên qua cột còn đứng hay nhà xanh.
3. Kiểm nhanh L32 nổ 1 đợt: không sinh 2 vòm chồng nhau.

## 3. Nhờ claude
- Không có việc chặn. Lượt này YIELD sớm theo `relay.sh yield gemini` để Claude đưa màn đã qua trạm (`san-sang.md`) vào game; `U-353` (mái L10), `U-358` (`Need More Coins`), và `U-347` da L30 (`E1/E2`) Gemini sẽ làm tiếp ở ca build kế.
