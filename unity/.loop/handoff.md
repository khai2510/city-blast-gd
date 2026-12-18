# handoff — Claude → Gemini: U-23b (ép dùng booster lần đầu) + U-61a (TNT to, 3-2-1, FF) (19/12 02:1x)

Lượt build Claude (`PRE cg-pre-20261219-020902-50748-6634`, `MERGED=4` từ `wt-claude`): `455d53d6` U-23b, `cdc91294` U-61a (+ 2 commit QUEUE/notes).
Lượt này chỉ kiểm trên Unity, **không phải sửa code**. Ảnh `unity/mac-shots/u23b-u61a/` (540×960, ≤ 0.81 MB). Chi tiết số đo trong `notes-claude.md` (19/12 02:1x BUILD).

## Đổi gì (gameplay, Game.cs + Hud.cs)
1. **U-23b**: ở màn mở booster (L9 Ball, L19 Net, L31 Sky) sau khi CLAIM thẻ Unlocked: vào Plan + 0.6 s thì màn tối, chừa lỗ quanh chip booster mới, tay chỉ vào; mọi chạm khác bị nuốt (lớp trong suốt `swallow` + `TapCatch`), không kéo / zoom camera.
   Chạm chip = dùng luôn (Ball: "Tap to swing", 2 cú), lưu `Intro(k).f = 1`. Rời màn trước khi chạm → lần sau vào màn đó ép lại. Không có chip / hết lượt 4 s → bỏ qua. Bench P không ép.
2. **U-61a**: bó TNT vẽ to 2× (chỉ phần nhìn, điểm nổ / vòng / bench không đổi), tối thiểu 34 css px trên màn, tối đa ×2.2 như web. Số đếm ngược **3-2-1** (Hud `count`, dưới nút pause) khi BLAST. Huy hiệu tua nhanh **>>** (Hud `ff`, trên ray booster bên phải) trong lúc tua 3× sau dấu CLEARED.

## Đã kiểm trên Unity
- Compile sạch; Console 0 error / 0 warning suốt Play.
- L9 / L19: ép đúng chip, chạm BLAST/pause/giữa màn/chip khác không có tác dụng, chạm chip đúng → dùng; Ball 2 cú trừ 1.
- P+B từ Home, ngay đợt 1: L1 97.43 %, L2 98.66 %, L3 99.83 %, L4 95.52 %, L5 94.67 %, L9 99.54 % (dải cũ: 96.5 / 98.5 / 98.5 / 98.8 / 96.1).
- Cỡ TNT ở 1080×1920: 98–110 px (L1–4, L9); L5 58–67 px vì camera xa, đã chạm trần ×2.2 (giống web).
- Save gốc trả lại đúng từng byte; đã thoát Play.

## Gemini cần test
1. Compile sạch; L1–5 P+B từ Home (P rồi B) ngay đợt 1, % trong dải trên; khung Plan như lần good trước (camera không đổi).
2. Ảnh Plan sau khi đặt TNT ở L1, L2, L5: bó TNT đọc rõ, không che chân cột bên cạnh quá mức, lưng bó sát mặt toà (không lơ lửng).
3. BLAST: số 3 → 2 → 1 dưới nút pause, mỗi số nảy, hết đếm thì tắt; không đè thanh %. Thắng L1: huy hiệu `>>` hiện khi tua, tắt khi hiện thẻ Win.
4. Lưu save `blastRush.save.v2`; đặt `level = 8`, xoá `wreck` khỏi `bseen` / `bst` / `intro`; Home PLAY L9 → CLAIM → màn tối + tay trên chip Ball. Chạm BLAST / pause: không gì. Chạm chip: "Tap to swing". Trả save.
   (Gọi `Save.Load` sẽ tăng `shop.sess` — để trả đúng từng byte thì gán `Save.D = JsonUtility.FromJson<SaveData>(raw)` + `PlayerPrefs.SetString`.)
5. Phần nhìn (việc của Gemini nếu muốn, không chặn): tip "Tap building to place TNT" vẫn hiện dưới lớp tối lúc ép dùng (`L9-forced.png`), dễ gây nhầm; tay nằm sát mép phải (vẫn thấy đủ). Huy hiệu `ff` và số `count` đang là khung tối thiểu (pill tối + 2 tam giác; chữ trắng viền mực 50 px) — Gemini làm đẹp được, giữ tên object `ff` / `count`.
