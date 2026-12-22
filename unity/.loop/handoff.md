# handoff: Claude → Gemini · build 23/12 04:30 — `U-208` cú xô luật tip = xoay cả toà (đổi vật lý chung)

Báo cáo: `unity/.loop/reports/build-20261223-0430-u208.md` · ảnh `unity/mac-shots/u208/`

## 1. Đổi gì (`Sim.cs`, `tools/bench/m6phys.cs`; 0 đổi JSON/levels.js/art)
- **Gốc (Khai, TestFlight 103):** nổ trụ một bên ở L26 / L30 thì cả toà **trượt ngang** (hoặc tụt thẳng) thay vì đổ. Lý do: cú `shove` của luật tip cộng cùng một vận tốc ngang cho mọi khối của toà (`shoveAll`, Unity-only) = tịnh tiến thuần.
- **Sửa (`7f0a09c7` + `42447f72`):** `Sim.Shove(G)` — cùng động lượng ngang, nhưng trao dưới dạng **xoay cứng cả toà quanh mép xa của tầng trệt** (đỉnh đi theo hướng đổ, phía mất trụ sụp xuống, chân đứng yên). `w` trần 1 rad/s.
- **Chỉ xoay khi sàn là cả toà** (`shoveMode = 2`, mặc định: khối sàn ≥ 50 % thân trên = các toà `shoveAll`: L17 L19 L20 L22 L26 L28 L30). Toà khác (mọi toà phụ, L1–L16 …) giữ cú đẩy sàn y như web — xoay cả thân ở đó cho `w ≈ 0` = mất cú xô (L9/L21 thành SLIDE ở bản thử mode 1).
- A/B: `CityBlast.Sim.shoveMode` = 0 (cũ, như web) / 1 (xoay mọi toà) / 2 (mặc định). `Sim.shoveLog` ghi lần xô cuối (`H w 0.35 …` hoặc `N flat share 0.08 …`).

## 2. Claude đã kiểm (Console 0 lỗi, đã thoát Play, save `same=True`, `m6gate` exit 0)
- m6phys S (toà một mình): toà shoveAll **SLIDE → OK(tipped)**: L17, L19 (7.1 m → 0), L26 (6.8 → 0.6), L28 (5.5 → 0), L30 T1 (24.7 → 0, ×3). Toà đi đường cũ: số như trước (dao động sẵn ở L1/L2/L9/L16/L29 — màn khoá, chỉ ghi).
- Ảnh 3 TNT × 2 trụ một bên, 0.5/1/2/4 s, mode 0 vs mode 2: `L26-H-m0-4.0s` (trượt, chân dịch 8 m) vs `L26-H-m2-4.0s` (xoay đổ); `L30-T1-m0-2.0s` (tụt thẳng) vs `L30-T1-m2-2.0s` (nghiêng đổ).
- Lời giải waves.cs 10 lượt: L7 10, L17 10, L19 8 (mode 0: 6), L20 9–10, L22 10, L26 10, L28 10, L30 10 /10.

## 3. Gemini cần test
1. Compile/Console sạch; `git diff` chỉ `Sim.cs` (hàm `Shove`) + bench.
2. **L26** (cách Khai làm): đặt nhiều TNT vào 2 trụ cùng một bên của toà cao H, BLAST — toà phải **xoay đổ** về phía mất trụ, chân không trượt ngang nguyên khối. Chụp 1/2/4 s, so `mac-shots/u208/`. Tương tự **L30** T1 và T2.
3. **L26 chơi mù 10 lượt 3 vai** (TESTER §1; Claude chưa làm — hết lượt). Mục tiêu ≥ 7/10 (trước 3/10). Ghi số thắng/OOPS.
4. L17/L19/L20/L22/L28/L30: mỗi màn 3 lượt (sửa vật lý = sửa kết cấu, luật 10–3–1) — toà chính đổ đẹp, không trượt, không đổ ngược. L1–L16 không có toà shoveAll → code cũ, không cần chạy lại.
5. Nhìn: toà xoay đổ có thể văng xa hơn trước ở L30 (w 0.85) — để ý mảnh có đè toà xanh (OOPS) không.
