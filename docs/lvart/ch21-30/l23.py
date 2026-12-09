from draw import *
def wings(p):
    for x0, x1 in ((-24, -15), (15, 24)): y = p.block(x0, x1, 0, 4, 3.4, C['brick'], wcols=3, band=C['stone']); p.flat(x0, x1, y, C['stone'])
def intl(p):
    p.block(-8, 8, 0, 2, 4.2, C['concD'], wcols=5, win=C['glass'])
    y = p.block(-6, 6, 8.4, 14, 3.6, C['glassL'], wcols=5, ww=1.8, wh=2.6, win=C['glass'])
    for k in range(6): x = -6 + k*2.4; p.rect(x-0.25, 8.4, x+0.25, y, C['concL'], st='none')
    p.rect(-6.3, y, 6.3, y+3.4, C['concD']); p.flat(-6.3, 6.3, y+3.4)
def core(p):
    p.block(-9, 9, 0, 2, 4.2, C['concD'], wcols=5)
    y0 = 8.4; y = y0 + 14*3.6
    p.rect(-7, 0, -3, y+2, C['conc']);
    for k in range(14):
        p.rect(-7.6, y0+k*3.6+3.2, -2.4, y0+k*3.6+3.6, C['concD'], st='none')
    for k in range(14):
        yy = y0 + k*3.6; p.rect(-3, yy, 8, yy+0.45, C['concL']); p.rect(-3, yy+0.45, 8, yy+3.6, C['glassL'], st='#7FA3B5')
    p.rect(-3, y, 8, y+0.6, C['concL']); p.rect(-7, y+2, -3, y+2.6, C['concD'])
def egg(p):
    p.block(-8, 8, 0, 2, 4.2, C['concD'], wcols=5)
    y = p.block(-7, 7, 8.4, 14, 3.6, C['conc'], wcols=6, ww=1.4, wh=2.0, win=C['ink'], band=C['concD'])
    p.flat(-7, 7, y, C['concD'], 0.6, 1.2)
plan = [(-24, -4, -15, 4, C['brick'], 'W'), (15, -4, 24, 4, C['brick'], 'E'), (-8, -6, 8, 6, C['glassL'], 'tháp')]
A = ('A · Hộp kính trụ nổi', lambda p: (wings(p), intl(p)), plan, 'Hộp kính 14 tầng trên bệ 2 tầng, trụ bê tông nổi mỗi 2,4 m, tầng máy đặc trên đỉnh (≈ 62 m). Rõ khung/kính nhưng cùng dáng "tấm tháp" với màn 22.')
B = ('B · Lõi bê tông + sàn kính vươn', lambda p: (wings(p), core(p)), plan, 'Lõi bê tông đặc một bên (x −7…−3) chạy suốt 62 m; các sàn kính vươn ra phải. Bài học đọc ngay: lõi là thứ chịu lực, kính thì không. Bóng dáng lệch, khác 22.')
Cc = ('C · Lưới ô bê tông', lambda p: (wings(p), egg(p)), plan, 'Mặt lưới ô bê tông dày, kính lùi sâu. Đồ sộ, nhưng kính gần như không thấy: mất bài "kính không chịu lực".')
crit = [('A', [('bài học', 4), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 2)]),
        ('B', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)]),
        ('C', [('bài học', 2), ('vật liệu', 4), ('đồ sộ', 5), ('cảm giác', 3), ('khác kề', 4)])]
sheet(23, 'Glass Point · tháp văn phòng 1960s', 'Bài học (Level): kính không chịu lực, phá khung bê tông, không phí bom vào kính. Tháp ≥ 60 m.', [A, B, Cc], 'B', crit, 'opt-23.svg')
