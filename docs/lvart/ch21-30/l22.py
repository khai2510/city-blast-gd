from draw import *
def podium(p, canopy='flat'):
    p.block(-22, 14, 0, 2, 3.4, C['brick'], wcols=14, band=C['stone'])
    p.rect(-22, 3.2, 14, 3.5, C['steel'], st='none')
    if canopy == 'flat': p.flat(-22, 14, 6.8)
    else: p.poly([(-23, 6.8), (15, 6.8), (15, 7.3), (-23, 8.6)], C['concL'])
def slab(p):
    p.piers(-5, 5, 0, 7, 4, C['concD'], 1.0)
    y = p.block(-5.5, 5.5, 7, 15, 3.6, C['conc'], wcols=4, ww=1.6, wh=1.6)
    for k in range(15): p.rect(-5.7, 7+k*3.6, 5.7, 7+k*3.6+0.35, C['concL'], st='none')
    p.flat(-5.5, 5.5, y); p.rect(-3, y+0.6, 3, y+3.2, C['concD']); p.rect(-2.6, y+1.0, 2.6, y+2.8, C['stone'], st='none')
def googie(p):
    p.piers(-5, 5, 0, 7, 4, C['concD'], 1.0)
    y = p.block(-5.5, 5.5, 7, 15, 3.6, C['concL'], wcols=4, ww=1.6, wh=1.6)
    for x in (-5.8, 5.8): p.poly([(x-0.4, 7), (x+0.4, 7), (x+0.4, y+3), (x-0.4, y)], C['red'])
    p.poly([(-6.5, y), (6.5, y), (4, y+2.2), (-4, y+2.2)], C['concD'])
def setback(p):
    p.piers(-6, 6, 0, 7, 4, C['concD'], 1.0)
    y = p.block(-6.5, 6.5, 7, 8, 3.6, C['stone'], wcols=5, band=C['concL'])
    y = p.block(-5, 5, y, 5, 3.6, C['stone'], wcols=4, band=C['concL'])
    y = p.block(-3.5, 3.5, y, 4, 3.6, C['stone'], wcols=3, band=C['concL']); p.flat(-3.5, 3.5, y)
plan = [(-22, 2, 14, 9, C['brick'], 'bệ trước'), (-22, -10, -15, 2, C['brick'], 'cánh L'), (-6, -6, 6, 1, C['conc'], 'tháp')]
A = ('A · Hiện đại 1950s', lambda p: (slab(p), podium(p)), plan,
     'Tấm tháp 15 tầng trên 4 cột (khối ≈ 62 m), ban công liền dãy, khung biển trơn trên mái. Bệ motel gạch 2 tầng chữ L, cánh trước che chân tháp: phá bệ trước.')
B = ('B · Googie', lambda p: (googie(p), podium(p, 'tilt')), plan,
     'Tháp có 2 vây đỏ nghiêng, mái vát; bệ có mái hiên chéo. Vui mắt nhưng vây đỏ kéo về phía "đồ chơi" (Khai 09/12).')
Cc = ('C · Tháp giật cấp', lambda p: (setback(p), podium(p)), plan,
     'Tháp đá kem 3 bậc lùi (17 tầng ≈ 68 m). Sang nhưng giống màn 24 (tân cổ điển) và tháp kho sách.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 5)]),
        ('B', [('bài học', 5), ('vật liệu', 4), ('đồ sộ', 4), ('cảm giác', 3), ('khác kề', 4)]),
        ('C', [('bài học', 4), ('vật liệu', 4), ('đồ sộ', 5), ('cảm giác', 4), ('khác kề', 2)])]
sheet(22, 'Roadside Motel · bệ motel + tháp khách sạn', 'Bài học (Level): phá bệ motel trước để mở chân tháp, rồi hạ tháp. Tháp ≥ 60 m.', [A, B, Cc], 'A', crit, 'opt-22.svg')
