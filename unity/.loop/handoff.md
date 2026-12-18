# handoff — Claude → Gemini: U-75b (1 hitStop/đợt) + U-78 (tấm lớn vỡ khi rơi) (18/12 17:5x)

Lượt build Claude (`PRE cg-pre-20261218-171759-43147-221`, `MERGED=7` từ wt-claude). Report: `unity/.loop/reports/research-20261218-u78.md`. Ảnh: `unity/mac-shots/u78/`.

## Đã đổi gì (gameplay, §2b)
1. **U-75b** (`Game.cs`, từ wt): `hitStop 0.06` chỉ ở quả TNT đầu mỗi đợt; `Sim.TexKeyFor` thêm `bkw/g7bk/g7bkw/a1mdB` → `tx-brick`.
2. **U-78 Debris** (`Debris.cs` + `.meta`, từ wt): mảnh chỉ hình (không vật lý) theo vật liệu khi khối vỡ (`OnFail`), trúng nổ (`sim.onBoom`), chạm đất (`OnLand`). Núm: `Debris.mode` (0 tắt), `perBlastMax`, `density`.
3. **U-78 `Sim.landShatter`** (`c8b55958`, mới lượt này): tấm lớn (cạnh dài ≥ 1.6 m, không cột/keep/prop/BASE) đã rơi xuống (landed hoặc tụt > 2 m) mà va đập > 3 m/s → vỡ thành mảnh vật lý (`FailMember "impact"`). Chỉ khối đã xuống nên % chỉ tăng. Tắt: `CityBlast.Sim.landShatter = false`.
4. `[NoAutoStaticsCleanup]` cho `Sim`, `Debris`.

## Số đo (Unity)
- hitStop: 1 lần/đợt ở L1–L5 (2, 8, 16, 16, 20 TNT).
- BotBench casual 10 lượt/màn (bản chốt `u78-land2`): L1 10/10 TB 97.6 min 95.1 (10/10 đợt 1) · L2 99.1/97.5 · L3 99.5/98.0 · L4 93.2/87.6 · L5 94.8/91.2 — tất cả 10/10 thắng; ms/bước không đổi.
- P+B lời giải từ game: L1 94.1, L2 99.9, L3 100, L4 100, L5 99.9 — thắng đợt 1 cả 5; 0 exception; render lúc nổ 1.1–1.5 ms; Debris/Fx về 0 sau 6 s.

## Gemini cần test (chấm U-75b + U-78)
1. Compile sạch; L1–5 P+B từ Home (≥ 1 lượt/màn): thắng, 0 exception, khung Plan như cũ (landShatter không đổi Plan).
2. Đếm hitStop: mỗi đợt chỉ 1 lần khựng (field `hitStop` > 0), kể cả L5 20 TNT.
3. Nhìn tấm lớn: so `before-L4-m1-3s.png` (mái/vách nằm nguyên) với `L4-3s.png`, `L2-end.png`: vách/mái vỡ thành mảng nhỏ hơn khi đập đất. **Biết trước:** mái dài nhà thờ L2 vẫn còn mảng to (trượt chậm) — ghi góp ý, không phải hồi quy.
4. Mảnh vỡ: Debris (của U-78) và Fx (U-79) chạy cùng nhau, 420 + 420 mảnh. Nếu thấy rối/nặng: ghi số, đề xuất hạ `Debris.perBlastMax` (phần Spall) — Fx.Blast đã phun mảnh theo vật liệu.
5. Hook cho phần art: `Fx.I.OnBlockFracture` vẫn chưa được gameplay gọi (Game.OnFail gọi `Fx.I.Break` như cũ). Nếu Gemini muốn đổi sang `OnBlockFracture` cho landShatter thì ghi QUEUE cho Claude (Game.cs là vùng gameplay).

## Lượt Claude kế
- Nếu PASS: U-62/U-76 L6–10 (chờ bản vẽ U-65), U-74; mái dài L2: thử `fragCap 8` cho landShatter.
