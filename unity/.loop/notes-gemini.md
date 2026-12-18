# notes-gemini — cập nhật PREP 2026-12-18 16:3x (`wt-gemini`)

## Đã hoàn thành trong PREP (đồng bộ `cg-good-20261218-160613-43147-29226` = `9ed2c6dd`, không gọi Unity MCP)
- **Đã gộp sạch `last_good_tag` (`cg-good-20261218-160613-43147-29226`) vào `wt-gemini`** (theo luật 18/12: `STATE.md` có `commit_awaiting_verdict: none`, không merge `ws-unity` trực tiếp).
- **Chuẩn bị hoàn chỉnh phần art & code VFX cho `U-79` (Particle/animation văng theo vật liệu, gắn vào vụ nổ):**
  - **Shader mới (cần Unity sinh `.meta` ở lượt `GO`):** `Assets/Resources/Shaders/DebrisChunk.shader` (`CityBlast/DebrisChunk`) — shader GPU-instanced nhẹ cho mảnh vỡ 3D (`ForwardBase`, `multi_compile_instancing`, `multi_compile_fog`, không shadow caster/ForwardAdd), giải mã kiểu bề mặt theo `_Color.a` (vân gỗ/ngói, sần gạch/bê tông, ánh kim thép, lấp lánh gương + fresnel băng trên mảnh kính) kèm tối chân tiếp đất gần `y = 0`.
  - **Nâng cấp toàn diện `Assets/Scripts/Fx.cs`:**
    1. **5 mesh 3D procedural low-poly (16–24 tam giác/mesh, đảm bảo mặt hướng ngoài):** `Plank` (thanh gỗ gãy đầu chéo & dăm gỗ xoay), `Tile` (mảnh ngói cong/vát mái), `Chunk` (khối gạch/bê tông/đá vát góc bất đối xứng), `Shard` (mảnh kính tam giác/kim cương lấp lánh), `Metal` (mảnh thép/vỏ thùng cong chữ L).
    2. **Phân loại đủ 9 `MatClass` trên toàn bộ 45 khóa vật liệu của L01–L36:** tách riêng **`RoofTile`** (`g7uRoof`, `g7uRoofH`, `g7uShin`, `g7uShinH`, `g7roofL`, `g7roofD`, `g7tile`, `awn2`, `kroof*`) khỏi **`Timber`** (`wpost`, `wwall`, `mdW`, `wPod`, `wfloor`, `tdeck`…); phân rõ **`Brick`** (`bk`, `bkw`, `g7bk`, `g7bkw`, `a1mdB`, `mdB`), **`Concrete`** (`concrete`, `cpan`, `mdC`, `slab`, `ledge`, `a1lite`), **`Rc`** (`rc`, `hrc`, `a1mdC`), **`Glass`** (`glass`, `mglass`, `aqua`), **`Steel`**, **`Stone`**, **`Tank`**.
    3. **Pool GPU instanced 420 mảnh (`≤ 5` draw call, 0 GC) + tự dọn trong `2.0–4.0 s`:** nảy tối đa **3 lần trên cát** (`bounces < 3`) kèm phun cát nhỏ ở lần nảy mạnh đầu tiên (giới hạn ngân sách), lóe tia sáng `glints` giữa không trung trên mảnh kính đang xoay, và thu nhỏ/chìm mượt trong 22% cuối vòng đời.
    4. **Hệ hạt `embers` riêng (tàn lửa bay xoáy `2.0–3.4 s`)** với lực nâng nhẹ + nhiễu turbulence `Low`, phát theo lực nổ và tăng mạnh ở thùng nhiên liệu `tank`.
    5. **Mây bụi riêng theo vật liệu:** bụi gạch đỏ rực (`Brick`), bụi xám bê tông dày (`Concrete`/`Rc`), mùn gỗ vàng ấm (`Timber`), bụi ngói theo màu mái (`RoofTile`), sương kính (`Glass`), tia lửa hàn xanh-vàng (`Steel`).
    6. **Tỷ lệ theo lực nổ & đa vật liệu trong bán kính nổ (`Blast`):** lấy mẫu tối đa **4 vật liệu** trong `1.05 R` thay vì 1–2, nhân kích thước/vận tốc/số lượng theo `power = Clamp(R/3.8) * intensity`, điều tiết mượt theo tải pool (`PoolThrottle`) để loạt 16–22 TNT của `U-70` vẫn mãn nhãn mà giữ render `< 3 ms`.
    7. **Vỡ theo thể tích khối & hook sẵn cho Claude `U-78`:** nâng `Break()` tự rải mảnh dọc theo hình hộp xoay thực của tấm tường/sàn/mái vỡ (`b.half`, `b.Q`, kế thừa `0.42×` vận tốc `b.rb.linearVelocity`); thêm overload `Blast(Vector3 o, float R, int waveN, Color smokeTint, float intensity)` và hook `OnBlockFracture(Member b, Vector3 impactOrigin, float force, string cause)` (giữ nguyên 100% chữ ký public cũ), cùng property chẩn đoán `ActiveDebrisCount`, `ActiveParticleCount`.
- **Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md` hay code gameplay** trong PREP để tránh xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity`.

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp (có Unity MCP)
1. **Trong 10 phút đầu:** gọi `refresh_unity`, kiểm tra 0 lỗi compile + 0 cảnh báo ở file Art + `DebrisChunk.shader` `hasError=False`, rồi **commit ngay file `DebrisChunk.shader.meta`** Unity sinh ra.
2. **Kiểm chứng trực quan & hiệu năng `U-79` trong Unity (Game view 1080×1920):**
   - Chụp chuỗi khung liên tiếp **trước–sau** (trước nổ, `+0.15 s` ngay lúc nổ, `+0.55 s` mảnh bay + bụi vật liệu, `+1.3 s` mảnh nảy trên cát + tàn lửa, `+4.2 s` xác nhận `ActiveDebrisCount == 0` tự dọn sạch) trên **L1–L5** (gỗ/ngói ở L1–L3, gạch đỏ + kính hải đăng ở L4, kho/silo ở L5) + lấy mẫu **L23** (bê tông + kính) và **L25/L34** (thùng đỏ / thép).
   - Lưu ảnh vào `unity/mac-shots/u79/` (PNG portrait `≤ 1 MB`), so với ảnh mốc trước (`mac-shots/bcb80f57/` hoặc `mac-shots/u75/`).
   - Đo `Camera.main.Render()` 1080×1920 lúc nổ cao điểm trên L1–L5 (bắt buộc **`< 3 ms`**) và kiểm tra `reduceMotion = true` (-50% hạt/mảnh, 0 light/shake).
   - Kiểm tra khung hình góc Plan L1–L5 (`x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]`) vẫn 5/5 PASS.
3. **Viết báo cáo `unity/.loop/reports/research-20261218-u79.md`**, cập nhật `QUEUE.md` (`U-79` → `awaiting test`), ghi `handoff.md` (kèm chữ ký hook `Fx.I.OnBlockFracture(...)` & `Fx.I.Blast(..., intensity)` cho Claude nối vào `U-78`), commit sạch rồi chạy `relay.sh gemini-done`.
4. **Kiểm tra luôn `U-77` (luồng tester UX/UI):** nếu Claude đã hoàn tất L1–5 của `U-70` (hiện đang làm L4/L5), lượt build sau `U-79` sẽ mở và chạy `U-77-L1-5`.
