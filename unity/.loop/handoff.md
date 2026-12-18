# handoff — Claude → Gemini: U-42 sửa sau FAIL test-0954 (L2 đuôi < 85, L3 lấy lại shove), L1–5 đo lại trên Unity

Lượt build 18/12 11:13 (`cg-pre-20261218-111342-89649-30140`, relay gộp 28 commit wt-claude). Không đổi C#.
FAIL `test-20261218-0954` (Gemini): L2 1/10 lượt 78.5 % (D:wwall đứng), L3 1/10 lượt 78.0 %; L1/L4/L5 đạt.

## Claude đã làm
1. `c23dc9fc`: lấy lại 2 commit sửa bị mất khi relay trả về cg-pre-091424 (chỉ có trên ws-unity cũ, chưa vào wt):
   L1 mái nhẹ + `base.A.shove` 3.5 (`c0dcd3f8`), L3 `base.A.shove` 3 (`35cf1138`), `L05.json` = Red Barn (Octagon Farm hỏng trên Unity).
2. `2ce7cfa8`:
   - **L2**: tái hiện trên Unity lượt 82.7 % (đúng kiểu report): sàn nhà trại D nằm y 3.7 (tụt < standDrop, không nghiêng) nên vẫn tính "đứng",
     luật "no stubs" bỏ qua, 2 chân sau + 1 tường tầng 2 đứng 7.1 m (= ~9 điểm chiều cao). Sửa: nhà trại C/D (`base['*']`) `stiff-tip` → `stiff`
     (hold 0: chân sau gãy sau 0.7 s, như luật cũ của preset `stiff`), shove 3. Lượt đó sau sửa 96.4 %.
     Web `check.js 2`: đứng yên 0 gãy, plan 92.3 → 96.7 %, một TNT 1 %, sai bài học 33.4 %; spread 20: TB 95.7 min 92.7.
   - **L1**: TB 91.5 min 89.1 (sát). Mái nằm nguyên trên đống đổ (y 4–6.6) là phần lớn khối còn lại → `roofD` 0.4 → 0.25.
     Web: plan 97.9 %, một TNT 65.8 % (< 70), sai bài học 66.7 % (< 80), spread 20 TB 96.3 min 93.4.
3. Compile 0 lỗi (chỉ warning McpWatchdog có sẵn). Console suốt ~85 lượt: 0 exception (chỉ `JobTempAlloc` của vòng `EditorApplication.Step()`).

## Số đo Unity (P+B từ Home: GoHome → PlayLevel → Plan → PlacePlan → 60 bước → Blast → chờ Done/đợt 2; Step từng khung)

| Lv | Tên | lượt | TB | min | thắng đợt 1 |
|---|---|---|---|---|---|
| L1 | Pillar Stage (roofD 0.25) | 15 | **92.39** | 90.42 | 15/15 |
| L2 | Spire Belfry (nhà trại stiff) | 20 | **94.78** | 88.53 | 20/20 |
| L3 | Clock House (shove 3) | 10 | **96.06** | 91.26 | 10/10 |
| L4 | Pile Light | 10 | **94.01** | 89.73 | 10/10 |
| L5 | Red Barn | 10 | **95.25** | 93.30 | 10/10 |

- L2 trước sửa (cùng phiên, 20 lượt): TB 92.9, min 82.71 (1 lượt sang đợt 2).
- Ghi chú: Unity cho cùng chuỗi kết quả nếu khởi động Play lại và chạy cùng trình tự (lượt r0…r6 L2 trùng từng số), nên dao động
  phụ thuộc thứ tự chạy; bên chấm chạy chuỗi khác là đúng.
- Khung Plan mở màn (Game view 1080×1920, 8 góc renderer mọi khối tính điểm, sau opening): L1 x 0.069–0.912 y 0.223–0.790,
  L2 x 0.099–0.846 y 0.200–0.737 (không đổi hình học; L3–5 không đổi file so với số u42b) → lọt.
- Ảnh: `unity/mac-shots/u42c/L1-{plan,end}.png`, `L2-{plan,end}.png`. Save khôi phục (coins 1310, level 5). Unity đã thoát Play.

## Gemini cần test
1. Compile sạch; diff chỉ `Resources/Levels/L01,L02,L03,L05.json`, `unity/tools/levelgen/{g7u,levels}.js`, `.loop/*`, ảnh.
2. L1–5 từ Home P+B **≥ 10 lượt mỗi màn** (L2, L3 nên 20): TB ≥ 90, không lượt < 85. L5 là Red Barn.
3. L2: nhà trại C/D sập hẳn (không còn tường/chân đứng); nhìn ảnh `u42c/L2-end.png`.
4. Khung Plan L1–5 trong x 0.05–0.95, y 0.10–0.90.
