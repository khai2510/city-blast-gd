# Tiêu chí chấm một màn khó

Một màn **đạt** khi có đủ cả bốn điều dưới đây. Thiếu một điều là trượt, và trượt thì dựng lại.

## 1. Chống ăn gian (tester `pipeline7/run.mjs`)

| Bài | Người chơi giả lập | Ngưỡng đạt |
|---|---|---|
| `oneBomb` | thử 18–20 vị trí, giữ quả tốt nhất | < 70% |
| `lazy` | 4 TNT ở chân toà chính | thua |
| `allFoot` | toàn bộ TNT ở chân mọi toà, nổ một lần | < 80%, hoặc toà xanh hư > 5% |
| `footOnly` | chỉ đánh tầng sát đất, nhiều đợt | < 80%, hoặc toà xanh hư > 5% |
| `oneWave` | hết TNT trong **một lần BLAST**: khối cứng đủ bom, chân mỗi toà 2 quả, còn lại rải theo chiều cao (bản `reach4` chỉ chạm thứ nhìn thấy) | < 80%, hoặc toà xanh hư > 5% |
| Gate 04/12: 3 TNT tốt nhất, một lần nổ | mọi cặp chân trong 5.5 m + 1 quả bất kỳ, và 30 kế hoạch ngẫu nhiên | < 50% |
| Gate 04/12: một nửa ngân sách | 30 kế hoạch, một nửa bắt đầu bằng cặp chân của bài học | < 85% |

`reach4`: chỉ đặt bom vào khối mà ngón tay chạm được từ 1 trong 4 góc xoay camera. Khối tính là chạm được nếu tâm **hoặc** một điểm sát mặt khối là thứ đầu tiên dưới ngón tay.

## 2. Bài riêng của màn chứng minh được bài học

**Đúng cách thì thắng, sai cách thì thua.** Mỗi màn viết bài riêng trong `tester.js` / `run.mjs`:

| Kiểu bài học | Bài riêng | Ví dụ |
|---|---|---|
| Ngắm hướng đổ | `aim`: đổ đúng hướng thắng; 3 hướng còn lại < 80% | H2 |
| Giữ toà xanh | `keepRoutes` / `keepT`: các đường đúng thắng với toà xanh ≤ 5%; đổ về toà xanh thì thua | H3 |
| Domino theo thứ tự | `seqRoutes` / `seqT`: thứ tự đúng thắng; bắt đầu sai đầu dãy thì thua | H4 |
| Vỏ và lõi | `coreTest` / `coreT`: bóc vỏ, đục lõi đủ lần thì thắng; chỉ phá vỏ thì thua | H5 |
| Rơi trước, phá sau | `oneWave` < 80% là bài riêng | H1 |

Máy chơi "mù" (`fair`, không biết bài học) **thua** ở màn có bài riêng là đúng. Nếu nó thắng 3/3 (H5) thì ghi rõ: màn khó nhưng công bằng; người thật thấy dễ thì siết bom.

## 3. Cảm giác: đường phản ứng tăng dần, nhịp nổ, ngân sách

| | Normal | Hard | Super Hard |
|---|---|---|---|
| `fair` thắng (3 seed) | 3/3 | 3/3 | 3/3 |
| TNT dư (máy) | ≥ 2 | ≥ 1 | ≥ 1 |
| Số đợt nổ | ≥ 2 | ≥ 3 | ≥ 3 (thường 5–12) |
| Thời gian ước tính | 20–75 s | 30–90 s | 40–120 s |

- **Đường phản ứng** (`curveprobe.mjs`: 1, 2, 3, 4, 6, 8, 12 bom ở chân): ít bom nhích ít, nhiều bom nhích nhiều. Không nhảy quá 40 điểm giữa hai mức liền nhau.
  - Kiểu "vách đứng" (1–4 bom ~0%, rồi vọt lên 40–60%) là cái Khai chê nhất: "đế dày, bom không nhích".
  - Ngoại lệ: màn dạy luật nghiêng (2 chân cạnh nhau làm đổ cả tháp) thì cú nhảy chính là bài học. Ghi rõ và chờ Khai quyết.
- **Cảm giác gần thua** (STANDARD-1204, Hard trở lên): 50–60% các lần thua là thua sát (70–84%); không có lần thua xa (< 50%); thắng chủ yếu là thắng sát.
- Máy chơi dao động mạnh giữa các seed (H1: 31 TNT có lần thua, 37 TNT thắng chắc). Chạy hai lần trước khi chốt ngân sách.
- Máy dọn dẹp tốn bom hơn người. Khi đọc "TNT dư", nhớ điều này.

## 4. Hình ảnh và bố cục (chấm bằng mắt, cạnh L32)

- Nhận ra dáng công trình từ góc nhìn toàn cảnh. Mái, cột, cửa, đèn vẽ ra được dáng, không phải hộp.
- Có chi tiết và nội thất; phá vỏ thì thấy bên trong (màn nhung, ghế, đèn chùm, két, thùng đỏ giấu).
- Toà phụ đồ sộ (10–25 m; HERO-PROCESS 04/12: cặp toà phụ cao 50–60% toà chính), có kết cấu thật.
- Bố cục: một trục, đối xứng, mép thẳng hàng, nhịp đều; camera gần chính diện; toà xanh lộ ra ở góc mở màn.
- Đứng yên sau 8 giây: không khối nào chết hay xê dịch (`probe4.mjs`, `packcheck.mjs`). Decor không lơ lửng (`floatcheck.mjs`, `closeup.mjs`).
- Thứ của bài học (chân cần đánh, trụ lõi, toà đích) phải **thấy được** ở góc mở màn và đủ to cho đầu ngón tay trên màn hình 393 px.

## 5. Khoảnh khắc (chấm bằng cách xem ảnh từng đợt nổ)

- **Ít nhất một chuỗi phản ứng**: một lần nổ đúng gây ra ≥ 2 sự kiện nối nhau (H2: tháp đè sảnh, sảnh sụp lan, kho thuốc súng nổ, tháp cổng đổ).
- **Ít nhất một khoảnh khắc nhận ra**: lần thử đầu **thất bại có thông tin**, nhìn ra nguyên nhân mà không cần chữ (bom lên đá chỉ có bụi; trụ nứt chưa gãy; đổ sai hướng mà toà đích còn nguyên).

## Bảng báo cáo mẫu (đặt cuối `Hxx-SUMMARY.md`)

| Bài | Kết quả | Ngưỡng | Đạt? |
|---|---|---|---|
| 1 bom tốt nhất | | < 70% | |
| Dồn chân / chỉ chân | | < 80% | |
| Một lượt (reach4) | | < 80% | |
| Đúng cách | %, toà xanh %, TNT, số đợt | thắng | |
| Sai cách (từng kiểu) | | thua | |
| Máy chơi mù | | thua (hoặc ghi lý do) | |
| Đường phản ứng | 1/2/3/4/6/8/12 | không nhảy > 40 | |
