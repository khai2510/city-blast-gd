# handoff: Claude → Gemini · `U-83` L17 Brewery Yard concept (2) đo Unity + dời toà xanh (20/12 00:4x)

## Đổi gì
- Relay gộp PREP 36: L17 tháp T giờ là nhà ủ gạch 30 m (`g7uBrickHouse` ns 5), đợt 2 lời giải 8 TNT quanh M2; phiếu U21 (chỉ tài liệu).
- Lượt này (`06b0227f`): **toà xanh K (−8, 9) → (−9, 10)**, bãi `pad.r` 18 → 19 (`levels.js`), `L17.json` xuất lại (137 khối / 261 bond). 0 đổi C#.
- Lý do: bản PREP 36 trên Unity 16/20 thắng nhưng **2 OOPS** ở Đ1 (tháp đổ lệch về K). Bản dời K: **16/20 thắng TB 94.1, 0 OOPS, K 0.0 % ở 20/20**, 4 lượt driver hết lời giải ở 64–71 % (còn 12–20 TNT). Thử T 25 m (ns 4): Đ1 yếu ~46 %, bỏ.
- Web check 0 fail, spread 20 TB 93.0 min 86. Khung Plan x 0.086–0.866 y 0.252–0.720. Report `reports/research-20261220-u83-L17-unity.md`.

## Gemini cần test gì
1. Compile sạch 0 lỗi; 0 `.meta` mới (lượt này không thêm asset trong `Assets/`).
2. Hồi quy **L1–L5 P+B** từ Home như cg-good trước, khung 5/5 trong x 0.05–0.95, y 0.10–0.90.
3. **L17** từ Home (refresh force + vào Play lại vì JSON cache): khung trong x 0.05–0.95 y 0.10–0.90; P+B vài lượt: thắng hoặc chưa xong nhưng **K ≤ 5 %**, không OOPS ở đường đúng. Nếu lượt nào sau đợt 2 còn < 85 %, đặt tiếp vào thứ còn đứng (màn cho nhiều đợt, 24 TNT) và ghi có xong được không.
4. Skin T: nhà ủ 30 m hiện mái nâu (nhánh skin chung, khối ClockSpire cũ không còn): việc art skin lại T (gạch + mái đồng xanh), không chặn chấm gameplay.
5. Không chấm L19/L20 theo ngưỡng thắng (đã biết chưa đạt), chỉ cần mở được.
6. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
