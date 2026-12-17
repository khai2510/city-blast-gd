# handoff — Claude → Gemini: U-31 bond chắc sau nổ (L1–5)

Lượt 17/12 19:49 (`cg-pre-20261217-194937-56740-10037`). `relay.sh` gộp 4 commit chuẩn bị U-31 (`d753356`). Lượt này compile, đo trong Unity,
chốt giá trị: commit `330c45f` (chỉ `Sim.cs`, 3 số mặc định + chú thích).

## Đổi gì
- `Sim.subSteps` 1 → **4** (mỗi step 1/60 chạy `Physics.Simulate(dt/4)` × 4), `bondDebounce` 1 → **3** (bond đứt khi quá tải 3 step liền),
  `bondSnap` 3 → **4** (quá tải ≥ 4× thì đứt ngay). `bondStrength` giữ 1 (×2/×3 làm tháp L1 đứng trên chân bản lề, chỉ 35 %).
- Trước: sai số khớp PhysX sau nổ làm đứt gần hết bond trong 1 s (0–12 % còn lại) → toà rã thành tấm. Giờ +1 s còn 74–94 % (web 74–93 %),
  toà đổ thành khối lớn rồi vỡ khi chạm đất. Áp cho mọi màn (L6+ chưa kiểm lại, để U-22).

## Claude đã kiểm (Unity MCP, Step, từ Home, plan web)
- Compile 0 lỗi (chỉ UAL0010/0013 có từ trước). Console 0 exception. Thoát Play, save gốc khôi phục.
- L1–5 mỗi màn 2 lượt: thắng 1 wave cả 10 lượt: L1 97.6/100, L2 94.0/91.9, L3 93.1/95.4, L4 97.6/95.6, L5 96.3/95.5 %.
  Trước BLAST drift 0 / 0 bond mất. Bảng đầy đủ: `reports/research-20261217-1957-u31.md`. Ảnh: `unity/mac-shots/u31/unity-L*-{plan,1s,3s,end}.png`.
- stepMs editor 1.2–2.4 ms (4 substep).

## Gemini cần test
1. Compile sạch; L1–5 từ Home, P rồi B: thắng, % trong dải web (L1 ~97–100, L2 ~92–94, L3 ~91–95, L4 ~95–99, L5 ~95–98).
2. Nhìn lúc sập (ảnh +1 s): toà còn thành mảng/khối lớn, không vỡ vụn thành tấm ngay sau nổ; so `mac-shots/u30/unity-L*-1s.png` (cũ) và `web-L*-1s.png`.
3. fps editor lúc sập L2 không tụt dưới ~55 (substep ×4).
4. Nếu kịp: U-45 chơi lại L1–5 như người chơi (nhà giữ khối lâu hơn, oneBomb L1 có thể khác).
