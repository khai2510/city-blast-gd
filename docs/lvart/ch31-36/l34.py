from draw import *
# 34 Rivet Depot · N · "Drop it on the barrels. They do the rest." Hero >= 60 m; red drums (unlocked 25).
def drums(p, x0, n, y=0):
    for k in range(n): x = x0 + k*1.3; p.rect(x, y, x+1.1, y+1.5, C['red']); p.rect(x, y+1.0, x+1.1, y+1.2, C['lit'], st='none')
def shed(p, x0, x1, h=16):
    y = p.block(x0, x1, 0, int(h/4), 4, C['brickD'] if False else C['concD'], wcols=max(2, int((x1-x0)/4)), ww=1.6, wh=1.2, win=C['glass']); p.gable(x0, x1, y, 3, C['slate'])
def tower(p, cx, w=3.4, h=62):
    p.piers(cx-w+0.6, cx+w-0.6, 0, 6, 3, C['concD'], 1.0)
    y = p.block(cx-w, cx+w, 6, int((h-12)/3.6), 3.6, C['conc'], wcols=2, ww=1.0, wh=1.8, band=C['concL'])
    p.rect(cx-w-1, y, cx+w+1, y+3, C['concD']); p.rect(cx-0.4, y+3, cx+0.4, y+6, C['ink'])
def optA(p): shed(p, -26, -12, 16); shed(p, 12, 26, 16); tower(p, -2); drums(p, 4, 6)
def optB(p): tower(p, 0); shed(p, -24, -8, 18); shed(p, 8, 24, 18); drums(p, -6, 3); drums(p, 2.5, 3)
def optC(p): tower(p, -16); shed(p, 0, 24, 15); drums(p, -9, 5)
A = ('A · Tháp lệch, bãi thùng giữa', optA,
     [(-26, -6, -12, 6, C['concD'], 'xưởng'), (12, -6, 26, 6, C['concD'], 'xưởng'), (-5.4, -3.4, 1.4, 3.4, C['conc'], 'tháp'), (4, -1, 12, 3, C['red'], 'thùng')],
     'Tháp xưởng bảo dưỡng 62 m lệch trái trục, bãi 6 thùng đỏ ngay bên phải chân tháp, giữa 2 xưởng 16 m. Đẩy tháp đổ sang phải → rơi lên bãi thùng → thùng nổ hạ xưởng phải. Chân tháp + thùng đều lộ.')
B = ('B · Tháp giữa, thùng hai bên', optB,
     [(-24, -6, -8, 6, C['concD'], 'xưởng'), (8, -6, 24, 6, C['concD'], 'xưởng'), (-3.4, -3.4, 3.4, 3.4, C['conc'], 'tháp'), (-6, 4, -2, 6, C['red'], ''), (2.5, 4, 6.5, 6, C['red'], '')],
     'Đối xứng: 2 cụm thùng hai bên chân tháp. Đẹp nhưng không có "hướng đúng": đổ bên nào cũng trúng thùng.')
Cc = ('C · Tháp góc, một xưởng dài', optC,
     [(-19.4, -3.4, -12.6, 3.4, C['conc'], 'tháp'), (-9, -1, -2, 2, C['red'], 'thùng'), (0, -8, 24, 8, C['concD'], 'xưởng dài')],
     'Tháp ở góc trái, một xưởng dài bên phải, thùng ở giữa. Rõ hướng, nhưng bố cục lệch hẳn một bên, khung trống bên trái.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 5), ('khác kề', 4)]),
        ('B', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 4), ('khác kề', 4)]),
        ('C', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 3), ('khác kề', 4)])]
sheet(34, 'Rivet Depot · xưởng bảo dưỡng tàu điện 1960s', 'Bài học: thả vào thùng, chúng làm nốt. Bê tông, tháp ≥ 60 m, thùng đỏ (mở ở 25).', [A, B, Cc], 'A', crit, 'opt-34.svg')
