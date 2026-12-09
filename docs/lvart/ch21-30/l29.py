from draw import *
T = ['park', 'office', 'flat', 'ware', 'office', 'flat']
def bld(p, x0, x1, h, kind, k):
    n = max(4, int(h/3.4))
    if kind == 'park':
        for i in range(n): yb = i*3.0; p.rect(x0, yb, x1, yb+0.9, C['concL']); p.rect(x0, yb+0.9, x1, yb+3.0, C['ink'], st='none')
        p.piers(x0+0.4, x1-0.4, 0, n*3.0, 3, C['concD'], 0.5); y = n*3.0
    elif kind == 'office': y = p.block(x0, x1, 0, n, 3.4, C['conc'], wcols=3, ww=1.6, wh=1.8, band=C['concL']); p.rect(x0+1, y, x1-1, y+1.5, C['concD'])
    elif kind == 'flat':
        y = p.block(x0, x1, 0, n, 3.0, C['stone'], wcols=3)
        for i in range(1, n): p.rect(x0-0.4, i*3.0, x1+0.4, i*3.0+0.3, C['concD'], st='none')
    else: y = p.block(x0, x1, 0, n, 3.6, C['concD'], wcols=2, ww=0.6, wh=0.8); p.gable(x0, x1, y, 1.6, C['slate'])
    p.flat(x0, x1, y, C['concD'], 0.2, 0.4)
def rows(p, back, front, wb=3.5, wf=3.5):
    for k, (cx, h) in enumerate(back): bld(p, cx-wb, cx+wb, h, T[(k+1) % 4], k)
    for k, (cx, h) in enumerate(front): bld(p, cx-wf, cx+wf, h, T[k % 4], k+10)
A = ('A · Hai hàng so le', lambda p: rows(p, [(-24, 22), (-12, 25), (0, 24), (12, 25), (24, 22)], [(-18, 16), (-6, 18), (6, 18), (18, 16)], 3.5, 2.5),
     [(-27.5, -8, 27.5, -2, C['conc'], '5 toà sau 22–25 m'), (-20.5, 2, 20.5, 8, C['concL'], '4 toà trước 15–18 m')],
     '9 toà (bãi xe, văn phòng, chung cư, kho). Hàng trước 4 toà hẹp 5 m, 15–18 m; hàng sau 5 toà 7 m, 22–25 m, đặt đúng vào khe 7 m. Không toà nào chồng x, nên chân hàng sau lộ hết. Mỗi toà một kiểu, đối xứng.')
B = ('B · Lưới 3 × 3', lambda p: (rows(p, [(-12, 25), (0, 25), (12, 25)], []), rows(p, [(-12, 20), (0, 20), (12, 20)], []), rows(p, [], [(-12, 15), (0, 15), (12, 15)])),
     [(-16, -10, 16, -4, C['conc'], 'hàng 3'), (-16, -3, 16, 3, C['conc'], 'hàng 2'), (-16, 4, 16, 10, C['concL'], 'hàng 1')],
     '9 toà lưới vuông. Gọn, nhưng 3 hàng thẳng hàng: hàng trước che hết chân 2 hàng sau ở góc thấp.')
Cc = ('C · Vòng quanh quảng trường', lambda p: rows(p, [(-20, 22), (-10, 25), (0, 25), (10, 25), (20, 22)], [(-24, 16), (24, 16)]),
     [(-24, -10, 24, -4, C['conc'], 'vòng sau'), (-27, -3, -21, 8, C['concL'], ''), (21, -3, 27, 8, C['concL'], '')],
     '7 toà vòng chữ U quanh quảng trường trống. Thoáng, nhưng ít toà (dưới 9) cho màn "phá đã tay".')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)]),
        ('B', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)]),
        ('C', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)])]
sheet(29, 'Car Park → màn nghỉ "phá đã tay"', 'Màn nghỉ (Level): lưới 9–12 toà bê tông 15–25 m, không bài mới. Mỗi toà một kiểu.', [A, B, Cc], 'A', crit, 'opt-29.svg')
