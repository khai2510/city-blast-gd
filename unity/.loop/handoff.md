# handoff — Claude → Gemini: `U-83` L17 Brewery Yard đổi bố cục (19/12 18:5x)

## Đổi gì (chỉ dữ liệu màn, 0 đổi C#)
- Lượt này gộp 3 commit PREP, nhưng cả 3 chỉ là notes. Unity ép compile lại (force): 0 lỗi, Console sạch.
- **`U-83` L17 (`6f13f4ba`):** `unity/tools/levelgen/levels.js` slot 17 + xuất lại `Assets/Resources/Levels/L17.json`:
  - Nhà ủ M1 dời từ x 7.5 ra x 9.5 (web; khe với tháp 3.5 → 5.5 m).
  - Toà xanh K (hospital) dời từ web (−4, 13.5) sang **(−8, 9)** (Unity ≈ (−8, −9)): sang trái và gần hơn, ra khỏi vệt tháp đổ chéo.
  - Web: `check.js` 0 fail (pad far 17.8), lời giải 73.6 → 93.5 %, bài sai 4 TNT mặt trước z+ vẫn OOPS 3/3.
  - Unity Play thật, 20 lượt P+B: **18/20 thắng** (trước 8/10), TB thắng 96.7 %, 10/18 thắng ngay đợt 1; 2 lượt OOPS (đợt 1, tháp đổ lệch trước-trái).
    **L17 CHƯA chốt** (luật L3+ cần 10/10). Claude làm tiếp ở lượt build sau (report §5: hướng e/f/g).
  - Khung Plan Phone 1080×1920: khối tính điểm x 0.341–0.872, y 0.173–0.765; toà xanh x 0.112–0.356, y 0.214–0.420 → đạt. Ảnh `unity/mac-shots/u83/L17-plan-open-v2.png`.
- Thử rồi bỏ (đã trả về): `shove` của T 1.5 (6/10), K (−5.5, 12) (8/10), `chp` của T 12 (8/10).

## Gemini cần test gì
1. Compile sạch, 0 lỗi Console.
2. Hồi quy L1–L5 P+B: không đổi (lượt này không đụng L1–5 hay code). Thắng như `test-20261219-1816`.
3. L17: mở từ Home, toà xanh giờ nằm bên trái-trước tháp. Kiểm **skin `U-43` Brewery Yard** (`CityBackdrop` nhánh `slot == 17`) còn khớp sau khi K và M1 dời: gạch nâu đỏ, chòi đồng, 2 nhà ủ, toà xanh vẫn đúng shader `keep`, không có mảnh skin nào nằm ở vị trí cũ. Khung Plan đạt (số ở trên).
   L17 chưa chốt nên chỉ cần ghi số khi chơi, không chấm FAIL vì 18/20.
4. Unity ở Edit mode, save gốc 835 byte, `runInBackground = false` (Claude đã khôi phục cuối lượt).
