# City Blast! — AG Assets (`src/gemart/assets-ag/`)

Tạo ngày: 16/12/2026 (giờ VN) · Nhánh: `ws-ag` · Tác vụ: **AG-1**  
Phong cách: **D-blast-ART-TOY / Playful v6** (`docs/art/ART-HANDOVER.md`, `docs/art-consistency-audit-1215.md`).

## 1. Danh sách 5 hình v6 còn thiếu (AG-1)

| Mã | File | Dùng ở đâu | Kích thước | Dung lượng | Nền / Tiling | Ghi chú tích hợp |
|---|---|---|---|---|---|---|
| `T-LOT` | `src/gemart/assets-ag/T-LOT.webp` | Bãi đặt công trình trong màn (thay bãi cát bụi) | 512 × 512 px | 19.2 KB | Full-bleed, lặp 2×2 liền mạch (không viền, không đạo cụ/xu) | Nối vào texture bãi trong `patch.js` / `fx1203e` (không qua keyer hồng cánh sen) |
| `T-GRASS` | `src/gemart/assets-ag/T-GRASS.webp` | Mặt cỏ xung quanh bãi trong màn | 512 × 512 px | 34.2 KB | Full-bleed, lặp 2×2 liền mạch (cỏ xanh tươi `#5CD65C`–`#3DBB4A`, hoa chấm nhỏ đều) | Nối thay `tx-grass` trong `fx1203e` / `gemart-engine` |
| `T-BRICK` | `src/gemart/assets-ag/T-BRICK.webp` | Toà nhà gạch trong màn | 512 × 512 px | 30.0 KB | Full-bleed, lặp 2×2 liền mạch (gạch cam-đỏ đồ chơi `#F2643A`, vữa kem sạch) | Nối thay `tx-brick` trong `fx1203e` / `gemart-engine` |
| `T-SKY` | `src/gemart/assets-ag/T-SKY.webp` | Nền trời trong màn và Home (16:9) | 1024 × 576 px | 11.9 KB | Full-bleed, chuyển sắc `#4DB8FF` → `#C9F3FF`, 4 đám mây trắng bo tròn phía trên, không công trình/vật thể | Nối thay dải nền `sky` |
| `S-BUNDLE-L` | `src/gemart/assets-ag/S-BUNDLE-L.webp` | Shop — gói Mega Bundle (thay container gỉ 14/12) | 360 × 264 px | 23.6 KB | RGBA trong suốt, 2× kích thước hiển thị, không viền ngoài, không chữ | Sẵn sàng thay `src/gemart/assets-m14/S-BUNDLE-L.webp` khi Lead/Art gộp |

**Tổng dung lượng 5 file:** ~118.9 KB (WebP quality 88–90, method 6).

## 2. Kiểm tra kỹ thuật trước khi nộp

- **Không vi phạm D-blast-ART-TOY / repo public:** không bụi/bẩn/gỉ/trầy xước, không viền navy/đen, không chữ/logo/watermark, không hình đối thủ.
- **Kiểm tra lặp 2×2 (`T-LOT`, `T-GRASS`, `T-BRICK`):** ghép thử lưới 2×2 kiểm bằng mắt, không lộ đường nối dọc/ngang, không có vật thể lớn gây lặp nhịp lộ.
- **Tách nền `S-BUNDLE-L` an toàn cho màu hồng (`#FF8FC8`):** không dùng lệnh trừ magenta toàn ảnh của `prep_v4.py` (dòng `pull` trên toàn khung sẽ làm xỉn màu container hồng bubblegum). Dùng thuật toán flood-fill từ 4 biên theo ngưỡng nền hồng cánh sen `#FF00FF` + khử viền/unmix chỉ trên dải biên 3 px ngoài cùng; đã kiểm trên 3 nền (trắng, xanh đậm `#1E2A4A`, caro) — sạch viền, không thủng màu hồng, không còn bóng đổ magenta ở gầm.

## 3. Prompt đã dùng (khớp nguyên văn từ `docs/art/ART-HANDOVER.md` §4 & sheet `TASKS`)

### `T-LOT` (`T-LOT_v6b`, 1:1)
> Seamless tileable top-down game texture ONLY: clean light paving tiles in warm cream and pale butter-yellow with soft mint-green grout lines, slightly rounded tile edges, bright even lighting, gentle tone variation between tiles. TEXTURE ONLY: absolutely NO coins, NO objects, NO props, NO gems, NO sweets, NO stains, NO dirt, NO sand, NO shadows from objects. Fill the whole canvas edge to edge, no border, no text, no watermark.

### `T-GRASS` (`T-GRASS_v6b`, 1:1)
> Seamless tileable top-down game texture ONLY: bright cheerful short lawn, fresh saturated green (#5CD65C to #3DBB4A), soft stylised grass tufts with lighter tips, a very few tiny white and yellow flower dots spread evenly, bright even lighting, no large features so it tiles without visible repeats. TEXTURE ONLY: absolutely NO coins, NO objects, NO props, NO dirt patches, NO paths. Fill the whole canvas edge to edge, no border, no text, no watermark.

### `T-BRICK` (`T-BRICK_v6b`, 1:1)
> Seamless tileable front-on game texture ONLY: clean toy-like running-bond bricks in bright warm red-orange (#F2643A) with gentle tone variation (some slightly more orange, some slightly more red), slightly rounded soft edges, clean light cream mortar lines, bright even lighting. TEXTURE ONLY: absolutely NO coins, NO emblems, NO studs, NO objects, NO cracks, NO soot, NO stains. Fill the whole canvas edge to edge, no border, no text, no watermark.

### `T-SKY` (`T-SKY_v6b`, 16:9)
> A plain bright cartoon sky backdrop ONLY: smooth vertical gradient from clear sky blue (#4DB8FF) at the top to very light aqua (#C9F3FF) at the bottom, with three or four soft puffy rounded white clouds in the upper half. BACKDROP ONLY: absolutely NO ground, NO platforms, NO buildings, NO toys, NO coins, NO stars, NO objects of any kind. Fill the whole canvas edge to edge, no border, no text, no watermark.

### `S-BUNDLE-L` (`S-BUNDLE-L_v6`, 1:1)
> Bright playful toy-like 3D game render, premium vinyl-toy and candy feel, chunky rounded shapes with soft bevels, clean satin-gloss brand-new surfaces, bright even studio lighting, one soft highlight, one soft contact shadow, no dark areas, NO outer outline, NO dirt, dust, rust, scratches or weathering. A rounded toy shipping container in bubblegum pink (#FF8FC8) with white trim and rounded corners, both doors open, overflowing with cartoon red TNT sticks tied with yellow bands, glossy navy wrecking balls with gold chains, rolled bright green nets and shiny gold star coins. No outline. Centered single object with 10% padding on a plain solid #FF00FF magenta background, keep the bottom-right 15% of the canvas empty background, no text, no letters, no logo, no watermark.
