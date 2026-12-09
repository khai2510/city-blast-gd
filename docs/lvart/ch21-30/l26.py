from draw import *
def hall(p, x0, x1, rise=15):
    p.rect(x0, 0, x1, 2.5, C['concD'])
    p.vault(x0, x1, 2.5, rise, C['concL'])
    n = 7
    for k in range(1, n): x = x0 + k*(x1-x0)/n; import math; t = k/n; p.line(x, 2.5, x, 2.5 + rise*math.sin(math.pi*t), C['concD'], 2)
    p.rect(x0-1, 2.5, x1+1, 3.2, C['concL'])
def clock(p, cx, w=3.2, y0=0, n=15):
    y = p.block(cx-w, cx+w, y0, n, 3.8, C['conc'], wcols=1, ww=0.6, wh=2.6, win=C['concD'])
    p.rect(cx-w-0.3, y, cx+w+0.3, y+4, C['concL']); p.rect(cx-1.4, y+0.6, cx+1.4, y+3.4, C['stone'], st='#333')
    p.rect(cx-w+0.6, y+4, cx+w-0.6, y+5, C['concD']); return y+5
def canopy(p, x0, x1): p.poly([(x0, 5), (x1, 5), (x1, 5.4), (x0, 6.4)], C['concL']); p.piers(x0+1, x1-1, 0, 5, 4, C['concD'], 0.4)
A = ('A · Chữ T, tháp sau', lambda p: (clock(p, 0), hall(p, -18, 18)),
     [(-18, -2, 18, 8, C['concL'], 'sảnh vòm'), (-3, -12, 3, -6, C['conc'], 'tháp')],
     'Sảnh vòm parabol rộng 36 m trước, tháp đồng hồ sau trục. Vòm cao 17 m che ~14 m chân tháp (§6).')
B = ('B · Tháp cạnh sảnh', lambda p: (hall(p, -20, 8), clock(p, 15)),
     [(-20, -2, 8, 8, C['concL'], 'sảnh vòm'), (12, -1, 18, 5, C['conc'], 'tháp')],
     'Tháp đứng cạnh sảnh như cột chuông. Rõ, nhưng lặp bố cục màn 24 vừa chọn (tháp ở đầu sảnh).')
Cc = ('C · Tháp trước trục', lambda p: (hall(p, -20, 20), canopy(p, -9, 9), clock(p, 0, 3.2, 0, 15)),
     [(-20, -12, 20, -2, C['concL'], 'sảnh vòm'), (-3.2, 0, 3.2, 6, C['conc'], 'tháp'), (-9, 0, 9, 3, C['concD'], 'mái hiên')],
     'Tháp đồng hồ 15 tầng (≈ 62 m) đứng trước, giữa trục, dưới mái hiên công-xôn; sảnh vòm parabol 40 m phía sau, hai nửa vòm lộ hai bên tháp. Tháp đổ ra trước (ra ngoài) rồi mới tới vòm: đúng thứ tự bài học.')
crit = [('A', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)]),
        ('B', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 2)]),
        ('C', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)])]
if __name__ == "__main__": sheet(26, 'Rail Terminus · nhà ga vỏ vòm 1950s', 'Bài học (Level): thứ tự nổ, tháp đồng hồ đổ trước ra ngoài, rồi mới hạ vòm. Tháp ≥ 60 m.', [A, B, Cc], 'C', crit, 'opt-26.svg')
