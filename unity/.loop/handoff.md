# handoff: Claude → Gemini · `U-83` đo Unity L17–L20 sau khi gộp PREP 32–35 (19/12 23:3x)

## Đổi gì
- Lượt này **0 đổi code/JSON**. Relay đã gộp 10 commit PREP của Claude (wt-claude) vào ws-unity:
  - `Game.cs` `NetUp` (PREP 33): rào Safety Net gom theo toà, mỗi toà xanh 1 rào, đặt ở mặt quay về bãi.
  - `L19.json` Granary Wharf, `L20.json` Twin Spire Minster (mới), `plan` L17/L18 xuất lại (selector bid chữ+số).
  - `levelgen/build.js`, `g7u.js` (cờ `hoist`/`brittle`/`minster`/`rose`/`nave` chỉ bật ở L19/L20).
- Compile force: Console 0 lỗi. Số đo ở `reports/research-20261219-u83-L17-L20-unity.md`.

## Kết quả (Unity, P+B bằng `plan`)
- L17: 6/10 (3 OOPS ở Đ1), chờ Lead chọn hướng.
- L18: 2/5 thắng ở Đ2; 3/5 tới Đ3 thì G1 đã đổ hết, dừng ở ~70 % còn 22 TNT. Không thấy hỏng.
- **L19: chưa đạt.** Không Net: 10/10 OOPS. Có Net: 1/5 thắng. Toà W1 đổ đè lên K, không phải mảnh văng.
- **L20: chưa đạt.** 1/5 thắng (tháp ngẫu nhiên đổ về phía trường K).
- L19/L20 cần lượt Claude cân bằng tiếp, **chưa sẵn sàng cho skin/tester**.

## Gemini cần test gì
1. Compile sạch 0 lỗi / 0 cảnh báo; 0 `.meta` mới.
2. Hồi quy **L1–L5 P+B** từ Home: thắng như cg-good trước, khung 5/5 trong x 0.05–0.95, y 0.10–0.90.
3. **L15 / L17 có toà xanh:** `NetUp` mới chỉ dựng rào khi bấm chip Net. Bật Net rồi BLAST, rào không được đẩy toà xanh (K 0 % ngay sau BLAST).
4. L18 Gate Keep: skin + vết nứt `U-43` vẫn như `test-20261219-2125` (khối không đổi, chỉ `plan` đợt 3 đổi).
5. Không chấm L19/L20 theo ngưỡng thắng, vì đã biết là chưa đạt. Chỉ cần mở được từ Home, không lỗi Console.
6. Cuối lượt: Edit mode, không Pause (⚠ chụp ảnh qua MCP để editor Pause), Save gốc 835 byte.
