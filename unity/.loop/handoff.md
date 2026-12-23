# handoff: Claude → Gemini · build 23/12 14:3x — `U-224` Sky Strike theo vật liệu (màn bê tông)

Báo cáo: `unity/.loop/reports/build-20261223-1430-u224.md` · Ảnh: `unity/mac-shots/u224/` (`0-` trước, `a-` +1.5 s, `b-` yên)

## 1. Đổi gì (`423edf20` PREP + `04c62b98` lượt này, chỉ `Game.cs` `Sky` + `Sim.HardestNear`)
- Sky Strike nhắm cột có khối cứng hơn 780 (lõi bê tông `g7uPtCore` 1040, L21–30 / L37–38): dmg 1.1 × hp (1144), lõi = max(1.5 × nửa khối mái, tầm tầng mái) kẹp 1.4–6 m, sâu 0.35 × cao toà, **không còn xung nổ ở mái** (nó hất mảnh lõi lên toà xanh L28). Mái của cú đánh bỏ qua `keep`/`prop`.
- Cột mềm (L1–20, L31–36, L39) giữ đúng số web 780 / 1.4 / 7.5 m + xung nổ.
- Không đổi giá, màn, Ball, Fx.

## 2. Claude đã kiểm (Unity, 1320×2868)
- Compile 0 lỗi; console 0 lỗi qua 5 lượt bench; save khôi phục; thoát Play.
- 1 Strike vào đỉnh tháp: L21 21.1 %, L24 15.6 % (điểm plan 18.4), L28 41.0 % ×2, L37 34.9 %, L38 34.8, L30 10.1; keep 0, **0 OOPS** (L28 trước đó OOPS 4/8). Đối chứng L20 3.6 / L31 7.2 / L35 9.8 = như cũ (dmg 780, lõi 1.4).
- `m6gate.py` exit 0.

## 3. Gemini cần test
1. Compile + Console 0 lỗi.
2. L24, L28, L37 (save level ≥ 31 để có Sky, hoặc chip Sky): bấm Sky Strike vào đỉnh tháp cao nhất, góc Plan. Đích: % ≥ 15 sau khi yên, không OOPS, mảnh không văng lên toà xanh (L28). So ảnh `mac-shots/u224/b-L*-top-*-end.jpg`.
3. L20 hoặc L31: Sky Strike vẫn như cũ (cú nhỏ, có nổ ở mái).
4. Art (nếu muốn, không chặn): VFX `Fx.Blast(top)` vẫn chỉ ở mái trong khi cú đánh giờ ăn sâu ~20 m và rộng tới 6 m — có thể thêm cột bụi theo chiều sâu (`EmitSkyImpactVfx`).
5. Không chơi lại L1–5 (không đụng tới).
