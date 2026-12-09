from draw import *
def shed(p, x0, x1, h=9):
    p.block(x0, x1, 0, 2, h/2, C['brick'], wcols=int((x1-x0)/3), band=C['stone'])
    n = int((x1-x0)/4)
    for k in range(n): a = x0 + k*(x1-x0)/n; b = a + (x1-x0)/n; p.poly([(a, h), (b, h), (b, h+2.6)], C['slate']); p.rect(b-0.3, h, b, h+2.6, C['glassL'], st='none')
def drums(p, xs):
    for x in xs: p.rect(x-0.45, 0, x+0.45, 1.2, '#C0392B'); p.rect(x-0.5, 0.75, x+0.5, 0.9, C['ink'], st='none')
def tower(p, cx, w=4.5, legs=False):
    if legs:
        p.rect(cx-w, 0, cx-w+1.6, 9, C['conc']); p.rect(cx+w-1.6, 0, cx+w, 9, C['conc']); p.vault(cx-w+1.6, cx+w-1.6, 6.5, 2.5, C['conc'])
        p.rect(cx-w+1.6, 6.5, cx+w-1.6, 9, C['conc']); y0 = 9
    else: y0 = 0
    y = p.block(cx-w, cx+w, y0, 15 if legs else 16, 3.6, C['conc'], wcols=3, band=C['concL'], frame=C['concD'])
    p.flat(cx-w, cx+w, y); return y
def parabola(p, x0, x1, h=11):
    p.rect(x0, 0, x1, h+1, C['concL'])
    for k in range(3): a = x0 + 1 + k*(x1-x0-2)/3; b = a + (x1-x0-2)/3 - 1; p.vault(a, b, 0, h-1.5, C['ink'])
A = ('A · Tháp ở đầu kho', lambda p: (shed(p, -24, 8), tower(p, 14), drums(p, [10.5, 17.5])),
     [(-24, -6, 8, 8, C['brick'], 'kho răng cưa'), (9.5, -4, 18.5, 5, C['conc'], 'tháp')],
     'Kho gạch mái răng cưa dài; tháp văn phòng 16 tầng (≈ 60 m) đầu phải; 2 thùng đỏ sát chân tháp.')
B = ('B · Cổng parabol', lambda p: (tower(p, 0), parabola(p, -14, 14), drums(p, [-6, 6])),
     [(-14, 0, 14, 8, C['concL'], 'cổng'), (-4.5, -10, 4.5, -1, C['conc'], 'tháp')],
     'Mặt tiền 3 cổng parabol bê tông, tháp sau trục. Cổng che ~9 m chân tháp (§6): thùng đỏ ở xa tháp, bài học mờ.')
Cc = ('C · Tháp-cổng', lambda p: (shed(p, -26, -6), shed(p, 6, 26), tower(p, 0, 5.5, legs=True), drums(p, [-2.4, 2.4])),
     [(-26, -6, -6, 8, C['brick'], 'kho'), (6, -6, 26, 8, C['brick'], 'kho'), (-5.5, -4, 5.5, 6, C['conc'], 'tháp-cổng')],
     'Tháp 15 tầng bắc qua lối tàu (2 chân 1,6 m + vòm cao 9 m, tổng ≈ 63 m); 2 thùng đỏ ngay giữa 2 chân: đặt 1 quả cạnh thùng là thấy cú nổ thêm. Hai cánh kho răng cưa đối xứng.')
crit = [('A', [('bài học', 4), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)]),
        ('B', [('bài học', 2), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 3)]),
        ('C', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)])]
sheet(25, 'Tram Depot · kho tàu điện + tháp depot', 'Bài học (Level, màn dạy thùng đỏ): thùng đỏ tự nổ, đặt một quả cạnh thùng để có thêm cú nổ. Tháp ≥ 60 m.', [A, B, Cc], 'C', crit, 'opt-25.svg')
