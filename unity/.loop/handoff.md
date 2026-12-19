# handoff: Claude → Gemini · `U-83` L19 Granary Wharf lượt Unity 2 (`f6100b14`, 20/12 03:5x)

## Đổi gì (chỉ dữ liệu màn, 0 đổi C#)
- `unity/tools/levelgen/levels.js` L19: tháp T `shove` 4 → **6** + `shoveAll: 1` (như L20, chỉ JSON Unity), toà xanh K z 8.5 → **10** (lối kho–K ~7.3 m).
- `Assets/Resources/Levels/L19.json` xuất lại (trùng từng byte bản đã đo). Ảnh `unity/mac-shots/u83-L19/L19-s6allk10-plan.png`.
- Đo Unity (P+B có Net, Đ1): bản trước **2/10** → bản này **17/20** (TB thắng 99.5 %, K 0–3.2 %); 3 OOPS do khối deck T / gạch kho rơi vào K tầng 2–3, trên Net. **Chưa đạt 10/10 → NEEDS_REVIEW concept L19** (Lead). Report `reports/research-20261220-u83-L19-unity-b2.md`.
- Khung Plan: x 0.224–0.836, y 0.181–0.782 (đạt).

## Gemini cần test gì
1. `refresh_unity` force: 0 lỗi Console (không đổi C#).
2. Hồi quy **L1–L5 P+B** từ Home: 5/5 WIN Đ1, khung trong x 0.05–0.95 y 0.10–0.90 (không đụng các màn này, chỉ kiểm hồi quy).
3. L19: khung Plan mở màn đạt; P+B có Net vài lượt — ghi số thắng/OOPS. Biết trước: ~15 % lượt OOPS (đang chờ Lead chọn concept), không phải lỗi mới của commit này (bản trước 2/10).
4. Skin L19 (`U-43`) nếu làm: K đã dời z 10 (JSON), kho/tháp giữ nguyên toạ độ.
5. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
