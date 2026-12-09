from draw import *
from l27 import slab, drums
# revision (lane C 09/12: pick A dominoed, 3 TNT on S1 dropped all three, best-3 90 %). Keep the 3 stilt slabs as the hero, narrower and
# packed on the left half; the right half gets independent buildings out of the slabs' forward (+z) fall path; legs visible.
def bld(p, x0, x1, h, kind):
    if kind == 'shop':
        p.piers(x0+0.4, x1-0.4, 0, 4, 3, C['concD'], 0.7); y = p.block(x0, x1, 4, int((h-4)/3.3), 3.3, C['stone'], wcols=2, ww=1.2, wh=1.5)
    elif kind == 'flat':
        p.piers(x0+0.4, x1-0.4, 0, 4, 3, C['concD'], 0.7); y = p.block(x0, x1, 4, int((h-4)/3.0), 3.0, C['conc'], wcols=3, ww=1.0, wh=1.3)
        for i in range(1, int((h-4)/3.0)): p.rect(x0-0.3, 4+i*3.0, x1+0.3, 4+i*3.0+0.3, C['concL'], st='none')
    else:
        p.piers(x0+0.4, x1-0.4, 0, 5, 3, C['concD'], 0.8); y = p.block(x0, x1, 5, int((h-5)/3.6), 3.6, C['concL'], wcols=3, ww=1.6, wh=1.8, band=C['concD'])
    p.flat(x0, x1, y, C['concD'], 0.3, 0.5)
def hero(p, dx=0):
    slab(p, -27+dx, -15+dx, 17, -21+dx); slab(p, -18+dx, -6+dx, 12, -12+dx); slab(p, -9+dx, 3+dx, 7, -3+dx); drums(p, [-1+dx, 0.5+dx, 2+dx])
def optA(p):
    hero(p)
    for (a, b, h, k) in [(4, 9, 15, 'shop'), (9.5, 14.5, 17, 'flat'), (15, 20, 20, 'office'), (20.5, 25.5, 18, 'flat'), (26, 29.5, 16, 'shop')]: bld(p, a, b, h, k)
def optB(p):
    hero(p)
    for (a, b, h, k) in [(8, 16, 20, 'office'), (20, 28, 18, 'flat'), (6, 13, 15, 'shop'), (17, 24, 16, 'flat')]: bld(p, a, b, h, k)
def optC(p):
    hero(p, -1)
    for (a, b, h, k) in [(6, 10, 15, 'shop'), (11, 15, 16, 'shop'), (16, 20, 15, 'shop'), (21, 25, 16, 'shop'), (8, 12, 18, 'flat'), (14, 18, 20, 'flat'), (20, 24, 18, 'flat'), (25, 28.5, 15, 'shop')]: bld(p, a, b, h, k)
planH = [(-27, -16, -15, -10, C['conc'], 'S1'), (-18, -7, -6, -1, C['conc'], 'S2'), (-9, 2, 3, 7, C['conc'], 'S3'), (-1.5, 9, 2.5, 11, '#C0392B', '')]
A = ('A · Phiến trái, 5 toà chéo bên phải', optA,
     planH + [(4, 8, 9, 13, C['stone'], ''), (9.5, 2, 14.5, 7, C['conc'], ''), (15, -4, 20, 1, C['concL'], ''), (20.5, -10, 25.5, -5, C['conc'], ''), (26, -6, 29.5, -1, C['stone'], '')],
     'Giữ 3 phiến 62/46/29 m, hẹp lại 12 m, dồn sang trái (x −27…3); thùng trước S3. Nửa phải (x 4…29,5) 5 toà 15–20 m rộng 5 m (cửa hàng, nhà ở, văn phòng) trên 3 cột, xếp một hàng chéo lùi dần ra sau: không chồng x nên chân toà nào cũng lộ; ngoài đường đổ về trước của phiến. Chân ≈ 4 (phiến) + 5×3 = 19 + thùng.')
B = ('B · 4 toà lớn bên phải', optB,
     planH + [(8, -14, 16, -8, C['concL'], ''), (20, -8, 28, -2, C['concL'], ''), (6, 0, 13, 6, C['stone'], ''), (17, 6, 24, 12, C['stone'], '')],
     'Như A nhưng 4 toà rộng 7–8 m, 2 hàng so le: hàng trước chồng x với hàng sau → che chân (§6); chân ≈ 4 + 12 = 16.')
Cc = ('C · 8 toà nhỏ quanh sân', optC,
     planH + [(6, -14, 10, -10, C['stone'], ''), (11, -10, 15, -6, C['stone'], ''), (16, -6, 20, -2, C['stone'], ''), (21, -2, 25, 2, C['stone'], ''), (8, 4, 12, 8, C['conc'], ''), (14, 8, 18, 12, C['conc'], ''), (20, 10, 24, 14, C['conc'], ''), (25, 4, 28.5, 8, C['stone'], '')],
     '8 toà hẹp 4 m quanh sân nhỏ bên phải. Nhiều chân (≈ 27) nhưng toà hẹp 4 m trông như cột, khó đọc là nhà; chen chúc, hàng trước che hàng sau.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)]),
        ('B', [('bài học', 4), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 5)]),
        ('C', [('bài học', 4), ('vật liệu', 5), ('đồ sộ', 3), ('cảm giác', 3), ('khác kề', 5)])]
sheet(27, 'Tock Yard (vòng 2) · khu nhà ở bê tông 1960s', 'Sửa: bản A đổ dây chuyền (3 TNT vào S1 hạ cả 3, best-3 90 %). Giữ 3 phiến, thêm 6–8 toà độc lập ngoài tầm đổ, ~20 chân.', [A, B, Cc], 'A', crit, 'opt-27b.svg')
