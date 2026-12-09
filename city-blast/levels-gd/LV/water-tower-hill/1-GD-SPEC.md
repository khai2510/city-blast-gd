# 51 · Water Tower Hill (E16) — chặng 51–60 "Rơi trước", màn Dạy

Thẻ màn: `city-blast/levels-gd/CHAPTER-51-60.md` mục 51. Dữ liệu: `city-blast/levels-gd/E16/level.json`. Builder: `wsConcWater` (src/main/wslv-hero.js).

- **Nghiên cứu (B2a):** tháp nước bê tông cốt thép châu Âu thập niên 1920–30: 6–8 cột bê tông nối bằng dầm vòng, két trụ đặc trên đỉnh, cầu thang dịch vụ (vd. tháp 6 cột có dầm vòng trong sổ đăng ký kiến trúc Slovakia; tháp 16 cột ở Hungary). Lấy cảm hứng, không sao chép.
- **Vật liệu (B2b):** chặng bê tông trở lên: chân và dầm vòng = `concrete` / `mdC`; két = `hard7e` (khối nặng, `L.drop7`: không ăn TNT khi chưa rơi 1,5 m). Trạm bơm = gạch (`wsBrickWorks`).
- **Figma (B2c):** 3 phương án `opt-abc.jpg` (A 8 cột + dầm vòng + két trụ; B thân giữa + két nấm; C 6 cột chụm + két vành). Chọn **A**: chân rời từng cây (bom từng chân, bài học hướng đổ của các chặng trước vẫn dùng được), két tách bạch rõ là "khối nặng". B: một thân, một quả là đổ, không có bài học. C: chân nghiêng khó dựng khít. Khung chốt: `water-tower-hill-fig.png`.
- **Bố cục:** tháp trên trục (z −2), hai trạm bơm gạch 5 tầng đối xứng x ±15. Bãi r 20.

## Kết quả cổng (07/12, TNT 12)
| Cổng | Kết quả |
|---|---|
| 1 Đứng yên | 0,3% (lún nhẹ, cần xem) |
| 3 Ba quả tốt nhất | 47% (đạt < 50) — đo ở TNT 10 |
| 4 Nửa số bom | 77% (đạt < 85) — đo ở TNT 10, đo lại ở 12 |
| Bài riêng: 3 quả vào két | két nguyên 220 hp, 34% (bom vào két vô ích) |
| 6 Bot thường lần đầu (10) | 9/10 |
| 7 TNT dùng | ~90% (cao hơn dải 70–80 một chút) |
| 9b Chiều cao | tháp ~41 m (đỉnh két), trạm bơm ~23 m |
| Khối | 147 cả màn |
