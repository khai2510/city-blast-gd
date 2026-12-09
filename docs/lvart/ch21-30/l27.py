from draw import *
def slab(p, x0, x1, n, stair=None):
    p.piers(x0+0.6, x1-0.6, 0, 6, max(2, int((x1-x0)/4)), C['concD'], 0.9)
    y = p.block(x0, x1, 6, n, 3.3, C['conc'], wcols=int((x1-x0)/2.2), ww=1.2, wh=1.4, win=C['glass'])
    for k in range(n): p.rect(x0-0.2, 6+k*3.3, x1+0.2, 6+k*3.3+0.45, C['concL'], st='none')
    p.flat(x0, x1, y)
    if stair is not None: p.rect(stair-1.2, 0, stair+1.2, y+2.5, C['concD']); p.rect(stair-0.25, 2, stair+0.25, y+1.5, C['glassL'], st='none')
    return y
def drums(p, xs):
    for x in xs: p.rect(x-0.45, 0, x+0.45, 1.2, '#C0392B'); p.rect(x-0.5, 0.75, x+0.5, 0.9, C['ink'], st='none')
def tower(p, x0, x1, n): y = p.block(x0, x1, 0, n, 3.3, C['conc'], wcols=3, band=C['concL']); p.flat(x0, x1, y)
def zig(p):
    y = 0
    for k, (a, b) in enumerate([(-22, 22), (-18, 18), (-14, 14), (-10, 10), (-6, 6)]): y = p.block(a, b, y, 4, 3.0, C['conc'], wcols=int((b-a)/3), band=C['concL'])
A = ('A · Ba phiến so le', lambda p: (slab(p, -24, -10, 17, -17), slab(p, -9, 5, 12, -2), slab(p, 6, 20, 7, 13), drums(p, [22, 23.5])),
     [(-24, -12, -10, -6, C['conc'], 'S1 17t'), (-9, -5, 5, 1, C['conc'], 'S2 12t'), (6, 2, 20, 8, C['conc'], 'S3 7t'), (21, 8, 25, 11, '#C0392B', 'thùng')],
     'Ba phiến nhà ở trên cột (pilotis) so le chéo, thấp dần 62 → 45 → 29 m về phía thùng đỏ; tháp thang có khe kính. Dây chuyền S1 → S2 → S3 → thùng đọc ra từ bố cục.')
B = ('B · Phiến dài + 2 tháp điểm', lambda p: (tower(p, -22, -14, 19), slab(p, -12, 12, 12, 0), tower(p, 14, 22, 19), drums(p, [0])),
     [(-22, -4, -14, 4, C['conc'], 'T'), (-12, -3, 12, 3, C['conc'], 'phiến'), (14, -4, 22, 4, C['conc'], 'T')],
     'Phiến dài giữa + 2 tháp điểm 19 tầng (≈ 63 m) hai bên. Đối xứng, giống bố cục 21 (2 tháp hai bên).')
Cc = ('C · Nhà bậc thang', lambda p: (zig(p), drums(p, [-23, 23])),
     [(-22, -8, 22, 8, C['conc'], 'bậc thang')],
     'Nhà ở bậc thang 5 bậc (≈ 60 m). Lạ, nhưng một khối liền: không có dây chuyền giữa các toà.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)]),
        ('B', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 4), ('khác kề', 2)]),
        ('C', [('bài học', 2), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)])]
if __name__ == "__main__": sheet(27, 'Tock Yard → khu nhà ở bê tông 1960s', 'Bài học (Level): cho dãy nhà phiến đổ dây chuyền tới chỗ thùng nổ. Toà cao nhất ≥ 60 m.', [A, B, Cc], 'A', crit, 'opt-27.svg')
