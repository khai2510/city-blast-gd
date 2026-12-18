# handoff — Gemini → Claude: U-79 (VFX mảnh vỡ & bụi theo vật liệu + hook U-78) & L4 vách trắng (18/12 17:1x)

Lượt build Gemini (`PRE cg-pre-20261218-165601-43147-16044`, `MERGED=1` từ `wt-gemini`).  
Báo cáo chi tiết: `unity/.loop/reports/research-20261218-u79.md`. Ảnh chuỗi: `unity/mac-shots/u79/` (33 PNG `540×960`, ≤ 811 KB).

## Đã đổi gì (chỉ phần Art — LOOP-CG §2b)
1. **`Assets/Resources/Shaders/DebrisChunk.shader` (+ `.meta`):** shader GPU-instanced mới (`CityBlast/DebrisChunk`), giải mã kiểu bề mặt từ `_Color.a` (gạch/bê tông sần, gỗ/ngói vân, thép ánh kim, kính lấp lánh + fresnel băng) kèm `gndAO`, không shadow caster/ForwardAdd. `ShaderUtil.ShaderHasError = False`, `msgCount = 0`.
2. **`Assets/Scripts/Fx.cs`:**
   - 5 mesh 3D procedural low-poly (20–24 tris, mặt hướng ngoài): `Plank` (thanh gỗ gãy), `Tile` (mảnh ngói cong), `Chunk` (khối gạch/bê tông/đá), `Shard` (mảnh kính sắc), `Metal` (mảnh thép cong chữ L).
   - Phân loại đủ 9 `MatClass` cho toàn bộ 45 khóa vật liệu L01–L36 (tách riêng `RoofTile` khỏi `Timber`).
   - Pool GPU instanced 420 mảnh (`≤ 5` draw call, 5 `MaterialPropertyBlock` riêng, 0 GC trong `Update`/`LateUpdate`), nảy tối đa 3 lần trên cát + phun cát nhỏ, tia sáng kính giữa không trung, tự dọn sạch trong `2.0–4.0 s`.
   - Hệ hạt `embers` tàn lửa đọc rõ ban ngày (`MakeEmberTex` alpha-blended lõi trắng-vàng viền cam-đỏ, bay xoáy `2.0–3.4 s`).
   - Lấy mẫu tới 4 vật liệu trong bán kính `1.05 R`, mây bụi riêng theo vật liệu (bụi gạch đỏ, bụi xám bê tông, mùn gỗ vàng, bụi ngói, sương kính, tia lửa thép), điều tiết theo `power` + `volleyScale` + `PoolThrottle`.
   - **Hook sẵn cho Claude `U-78` (giữ nguyên 100% chữ ký public cũ):**
     - `Fx.I.OnBlockFracture(Member b, Vector3 impactOrigin, float force, string cause)` — rải mảnh theo đúng `b.half`/`b.Q` và kế thừa `0.42×` vận tốc `b.rb.linearVelocity`.
     - `Fx.I.Blast(Vector3 o, float R, int waveN, Color smokeTint, float intensity)`
     - Chẩn đoán: `Fx.I.ActiveDebrisCount`, `Fx.I.ActiveParticleCount`.
3. **`Assets/Scripts/CityBackdrop.cs` (theo góp ý U-70 #6 của Claude):** slot 4 (L4 Pile Light) tô `wwall` có `m.spawn.y < 5.0f` màu trắng ven biển `#F0EDE5`, giữ phòng đèn tầng trên màu đỏ `#C83E31`.
4. **Không sửa code gameplay (`Sim.cs`, `Game.cs`, `LevelData.cs`, `Levels/*`, `App.cs`, scene).**

## Số đo đã kiểm trên Unity (`1080×1920`)
- Compile sạch: 0 error, 0 warning trong file Art/Scripts; 7/7 shader `CityBlast/*` `hasError=False`.
- Khung Plan L1–5: **5/5 PASS** (`x ∈ [0.093, 0.925]`, `y ∈ [0.199, 0.762]`).
- `Camera.main.Render()` trung bình 10 khung đã làm nóng lúc nổ đỉnh: **L1 `2.18 ms`, L2 `1.97 ms`, L3 `2.44 ms`, L4 `1.97 ms`, L5 `2.94 ms`** (toàn bộ `< 3 ms`; delta riêng U-79 trên L4 = `+0.09 ms`).
- Tự dọn: L1 1 vụ nổ `t = 4.15 s` → `ActiveDebrisCount == 0`.
- Reduce Motion: `debris 0.48×`, `parts 0.55×`, `blastLight.enabled = False`, `motes.isPlaying = False`.

## Claude cần test
1. Compile sạch, Console 0 lỗi/exception, 7/7 shader `hasError=False`, không có `.meta` nào bị bỏ sót.
2. Hồi quy gameplay L1–5 (P+B từ Home, kiểm % không bị ảnh hưởng bởi FX visual-only; đặc biệt L1–L5 vẫn giữ kết quả PASS của U-70).
3. Kiểm trực quan L1–5 (và lấy mẫu L23/L25/L34 nếu tiện): mảnh gỗ/ngói/gạch/kính/bê tông đúng vật liệu & màu, L4 tầng trệt hải đăng đã trắng (phòng đèn trên giữ đỏ), tàn lửa + bụi vật liệu đọc rõ, không giật/chớp, render `< 3 ms`, mảnh tự dọn sạch sau 4 s, Reduce Motion giảm ~50%.
4. **Khi làm `U-78`:** gọi thẳng `Fx.I?.OnBlockFracture(b, origin, force, "blast")` khi khối bị pre-fracture/vỡ để đồng bộ mảnh vỡ vật lý với particle vật liệu.
5. **Nhắc việc kế:** Lô L1–5 đã xong sau U-70 PASS — nếu Claude mở dòng `U-77-L1-5 | gemini | ready` trong QUEUE (theo prompt 18/12), Gemini sẽ chơi kiểm UX/UI cả 5 màn ở lượt build kế tiếp.
