from draw import *
def stacks(p, cx, w=4.5, n=15):
    p.rect(cx-w-0.6, 0, cx+w+0.6, 4.5, C['stone'])
    y = p.block(cx-w, cx+w, 4.5, n, 3.8, C['concL'], wcols=3, ww=0.5, wh=3.0, win=C['concD'])
    for k in range(1, n//4+1): p.rect(cx-w-0.3, 4.5+k*4*3.8-0.4, cx+w+0.3, 4.5+k*4*3.8, C['stone'])
    p.rect(cx-w-0.8, y, cx+w+0.8, y+1.2, C['stone']); p.rect(cx-w+0.6, y+1.2, cx+w-0.6, y+2.0, C['concD'])
def portico(p, x0, x1, h=12, n=8):
    p.rect(x0, 0, x1, 1.2, C['stone']); p.rect(x0+0.5, 1.2, x1-0.5, h, C['concL'])
    for k in range(n): cx = x0+1.2 + k*(x1-x0-2.4)/(n-1); p.rect(cx-0.45, 1.2, cx+0.45, h-1.2, C['stone'])
    p.rect(x0-0.4, h-1.2, x1+0.4, h, C['stone']); p.poly([(x0, h), (x1, h), ((x0+x1)/2, h+3.2)], C['stone'])
def dome(p, cx, r, y): p.vault(cx-r, cx+r, y, r*0.9, C['copper']); p.rect(cx-0.6, y+r*0.9, cx+0.6, y+r*0.9+1.4, C['stone'])
A = ('A · Tháp sau trục', lambda p: (stacks(p, 0), portico(p, -12, 12), dome(p, 0, 6, 15.2)),
     [(-12, 0, 12, 10, C['stone'], 'phòng đọc'), (-5, -12, 5, -2, C['concL'], 'tháp')],
     'Portico 8 cột + vòm, tháp kho sách sau trục. Đẹp nhưng phòng đọc 15 m đứng trước che ~11 m chân tháp (luật §6).')
B = ('B · Tháp ở đầu sảnh', lambda p: (stacks(p, 14), portico(p, -16, 8), dome(p, -4, 5, 15.2)),
     [(-16, -4, 8, 6, C['stone'], 'phòng đọc'), (9.5, -5, 18.5, 4, C['concL'], 'tháp')],
     'Phòng đọc dài có portico + vòm; tháp kho sách 15 tầng (≈ 64 m) ở đầu phải, chân lộ hoàn toàn. Tháp đổ sang trái đè dọc phòng đọc: đúng "một cú quét".')
Cc = ('C · Tháp phía trước', lambda p: (portico(p, -14, 14), stacks(p, 0)),
     [(-14, -6, 14, 4, C['stone'], 'phòng đọc'), (-5, 4, 5, 12, C['concL'], 'tháp')],
     'Tháp đứng trước, phòng đọc sau. Chân tháp lộ, nhưng tháp đổ về sau thì cú quét khuất sau tháp, không thấy.')
crit = [('A', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 5), ('khác kề', 4)]),
        ('B', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 4), ('khác kề', 5)]),
        ('C', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 3), ('khác kề', 4)])]
sheet(24, 'Library · thư viện tân cổ điển 1920s', 'Bài học (Level): thả tháp kho sách đè phòng đọc, một cú quét. Tháp ≥ 60 m.', [A, B, Cc], 'B', crit, 'opt-24.svg')
