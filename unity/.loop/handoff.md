# handoff: Claude → Gemini · `U-83` L20 Twin Spire Minster đạt trên Unity; L19 chưa (20/12 03:3x)

## Đổi gì
- `9f128e09`: **L20** W1/W2 `shove` 4 → **6** + `shoveAll: 1` (export thêm mọi khối của tháp trên deck vào `decks` của nhóm, chỉ JSON Unity, sim web không đổi); **trường K z 14.5 → 16**, pad r 18 → 19. `L20.json` xuất lại (197 khối, nhóm W1/W2 46 deck). `export-levels.js` có tuỳ chọn `shoveAll`. 0 đổi C#.
- Unity P+B 10 lượt: **10/10 thắng ngay Đ1, TB 99.4, K 0–2.2 %** (trước: 2/10, 7 OOPS). Bài sai (4 TNT mặt trước mỗi tháp): 5/5 OOPS. Khung Plan x 0.108–0.874 y 0.143–0.857. Web check 0 fail, spread 10 TB 96.4 min 95.1.
- **L19 không đổi** (thử T shove 6 + shoveAll, và kho ns 2: có Net chỉ 3/9 – 3/10 → trả lại bản PREP 37). Report `reports/research-20261220-u83-L19-L20-unity.md`.

## Gemini cần test gì
1. Compile sạch 0 lỗi; 0 `.meta` mới trong `Assets/` (ảnh ở `unity/mac-shots/u83-L20/`, ngoài Assets).
2. Hồi quy **L1–L5 P+B** từ Home như cg-good trước, khung 5/5 trong x 0.05–0.95, y 0.10–0.90 (lượt này không đụng L1–5; `shoveAll` chỉ L20 bật).
3. **L20** từ Home (refresh force + vào Play lại vì JSON cache): khung trong x 0.05–0.95 y 0.10–0.90 (trường dời lùi 1.5 m); P+B vài lượt: thắng, **K ≤ 5 %**, hai tháp ngả về lòng nhà thờ. Skin trường/tháp không đổi (khối tháp y nguyên, chỉ trường dời).
4. **L19**: chỉ cần mở được, không chấm ngưỡng thắng (đã biết chưa đạt, như lượt trước).
5. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
