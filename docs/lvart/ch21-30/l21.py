from draw import *
def stand(p, roof='cant'):
    p.rect(-11, 0, 11, 1.2, C['concD'])
    for r in range(7):
        y = 1.2 + r*1.3; p.rect(-11, y, 11, y+0.6, C['red'], st='none'); p.rect(-11, y+0.6, 11, y+1.3, C['concL'], st='none')
    p.rect(-11, 0, -10.4, 12, C['concD']); p.rect(10.4, 0, 11, 12, C['concD'])
    if roof == 'cant': p.poly([(-12, 12), (12, 12), (12, 12.6), (-12, 13.6)], C['concL']); p.rect(-12, 13.0, 12, 13.6, C['ink'], st='none')
    elif roof == 'fold':
        pts = [(-12, 12)] + [(-12 + k*3, 13.6 if k % 2 else 12.4) for k in range(1, 9)] + [(12, 12)]; p.poly(pts, C['concL'])
    else:
        for k in range(5): x = -10 + k*5; p.poly([(x-0.4, 0), (x+0.4, 0), (x+0.4, 13.5), (x-2.2, 13.5)], C['concD'])
        p.rect(-12, 12.6, 12, 13.6, C['concL'])
def deco_tower(p, cx):
    p.piers(cx-2.4, cx+2.4, 0, 6, 2, C['concD'], 1.1)
    y = p.block(cx-2.6, cx+2.6, 6, 13, 3.8, C['conc'], wcols=1, ww=0.5, wh=2.6, win=C['concD'])
    for g in (-1.3, 0, 1.3): p.rect(cx+g-0.12, 6, cx+g+0.12, y, C['concD'], st='none')
    for k in range(1, 5): p.rect(cx-2.9, 6+k*3*3.8-0.4, cx+2.9, 6+k*3*3.8, C['concL'])
    y = p.stepped(cx-2.6, cx+2.6, y, 3, 1.2, 0.5, C['concL']); p.lamps(cx-3.2, cx+3.2, y)
def pylon(p, cx):
    y = 0; w = 2.8
    for k in range(8):
        p.rect(cx-w, y, cx+w, y+7.6, C['conc']); p.rect(cx-w, y+7.2, cx+w, y+7.6, C['concD'], st='none'); y += 7.6; w -= 0.2
    p.lamps(cx-3.4, cx+3.4, y)
def core_tower(p, cx):
    y = p.block(cx-3.2, cx+3.2, 0, 16, 3.8, C['concD'], wcols=1, ww=0.4, wh=2.8, win=C['ink'])
    p.rect(cx-4.2, y, cx+4.2, y+1.2, C['conc']); p.lamps(cx-4, cx+4, y+1.2)
A = ('A · Deco 1930s', lambda p: (stand(p, 'cant'), deco_tower(p, -16), deco_tower(p, 16)),
     [(-13, -6, 13, 6, C['red'], 'khán đài'), (-19, -3, -13, 3, C['conc'], 'T'), (13, -3, 19, 3, C['conc'], 'T')],
     'Tháp vuông bê tông 62 m trên 4 chân hở (điểm yếu thấy rõ), rãnh đứng, đỉnh giật cấp + khung đèn. Khán đài mái công-xôn mỏng.')
B = ('B · Hiện đại 1950s', lambda p: (stand(p, 'fold'), pylon(p, -16), pylon(p, 16)),
     [(-13, -6, 13, 6, C['red'], 'khán đài'), (-19, -3, -13, 3, C['conc'], 'T'), (13, -3, 19, 3, C['conc'], 'T')],
     'Tháp thon dần 8 đốt 61 m, mái khán đài gấp nếp. Thanh lịch nhưng chân đặc, điểm yếu khó đọc; tháp mảnh nên kém đồ sộ.')
Cc = ('C · Thô mộc 1960s', lambda p: (stand(p, 'beam'), core_tower(p, -16), core_tower(p, 16)),
     [(-13, -6, 13, 6, C['red'], 'khán đài'), (-20, -3, -12, 3, C['concD'], 'T'), (12, -3, 20, 3, C['concD'], 'T')],
     'Tháp lõi thang dày 62 m, khe cửa đứng, dầm khán đài lộ. Đồ sộ nhưng tối và nặng, gần kiểu màn 27 (khu nhà ở bê tông).')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)]),
        ('B', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 3), ('cảm giác', 4), ('khác kề', 4)]),
        ('C', [('bài học', 4), ('vật liệu', 4), ('đồ sộ', 5), ('cảm giác', 3), ('khác kề', 3)])]
sheet(21, 'Floodlit Stand · khán đài + 2 tháp đèn', 'Bài học (Level): hai tháp đèn đổ theo chân bị phá, ngắm cả hai vào trong khán đài. Thẻ bê tông. Tháp ≥ 60 m.',
      [A, B, Cc], 'A', crit, 'opt-21.svg')
