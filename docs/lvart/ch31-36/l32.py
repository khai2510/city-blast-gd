from draw import *
# 32 The Bullet · N · "Glass holds nothing. Two legs side by side." Hero >= 60 m; glass is decor only.
def bullet(p, cx, w, h, legs, legh=8, col=C['glassL']):
    for lx in legs: p.rect(cx+lx-1.2, 0, cx+lx+1.2, legh, C['concD'])
    y = legh; n = int((h - legh - 8)/3.6)
    p.rect(cx-w, y, cx+w, y + n*3.6, col)
    for i in range(n): p.line(cx-w, y+i*3.6, cx+w, y+i*3.6, C['steel'], 1)
    top = y + n*3.6; p.poly([(cx-w, top), (cx+w, top), (cx+w*0.6, top+5), (cx, top+8), (cx-w*0.6, top+5)], col)
    p.rect(cx-1.4, legh, cx+1.4, top, C['conc'], st='#555', sw=0.5)   # the concrete core seen through the glass
def office(p, x0, x1, h):
    p.piers(x0+0.4, x1-0.4, 0, 4, 3, C['concD'], 0.7); y = p.block(x0, x1, 4, int((h-4)/3.5), 3.5, C['conc'], wcols=3, ww=1.4, wh=1.6, band=C['concL']); p.flat(x0, x1, y, C['concD'], 0.3, 0.6)
def optA(p):
    for s in (-1, 1): office(p, *sorted((s*21, s*27)), 16)
    for s in (-1, 1): office(p, *sorted((s*11, s*17)), 20)
    bullet(p, 0, 7, 64, [-2.0, 2.0])
def optB(p): bullet(p, -9, 5.5, 62, [-1.6, 1.6]); bullet(p, 9, 5.5, 50, [-1.6, 1.6], col=C['glass'])
def optC(p): bullet(p, 0, 9, 62, [-6, 6], 12)
A = ('A · Viên đạn kính trên 2 chân', optA,
     [(-7, -7, 7, 7, C['glassL'], 'tháp kính'), (-17, -10, -11, -4, C['conc'], 'vp'), (11, -10, 17, -4, C['conc'], 'vp'), (-27, 2, -21, 8, C['conc'], 'vp'), (21, 2, 27, 8, C['conc'], 'vp')],
     'Tháp vỏ kính 64 m đầu nhọn; lõi bê tông trên 2 chân sát nhau (cách 4 m) dưới vỏ kính treo: kính không đỡ gì. 4 văn phòng 16–20 m trên 3 cột hai bên, so le 2 hàng. Chân ≈ 2 + 4×3 = 14 + lõi → TNT > 20 do Level chỉnh.')
B = ('B · Cặp đạn', optB,
     [(-14.5, -5.5, -3.5, 5.5, C['glassL'], '62 m'), (3.5, -5.5, 14.5, 5.5, C['glass'], '50 m')],
     'Hai tháp kính, mỗi tháp 2 chân. Đẹp, nhưng 4 chân chia đôi bài học và tháp phải 50 m (< 60) là toà phụ.')
Cc = ('C · Chân rộng', optC,
     [(-9, -9, 9, 9, C['glassL'], 'tháp kính'), (-7, -1, -5, 1, C['concD'], ''), (5, -1, 7, 1, C['concD'], '')],
     '2 chân cách xa 12 m: không còn là "hai chân cạnh nhau"; đổ chậm, dễ nghiêng sai hướng.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 5), ('khác kề', 4)]),
        ('B', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)]),
        ('C', [('bài học', 2), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 3), ('khác kề', 4)])]
sheet(32, 'The Bullet · tháp văn phòng vỏ kính 1970s', 'Bài học: kính không chịu lực, hai chân cạnh nhau. Kính chỉ là trang trí; lõi bê tông ≥ 60 m.', [A, B, Cc], 'A', crit, 'opt-32.svg')
