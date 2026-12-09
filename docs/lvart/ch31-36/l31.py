from draw import *
import math
# 31 Star Dome · N · "Open the shell first. The core still counts." Concrete stage; hero >= 60 m.
def dome(p, x0, x1, y0, rise, col=C['concL'], ribs=8):
    p.vault(x0, x1, y0, rise, col)
    for k in range(1, ribs): t = k/ribs; x = x0 + t*(x1-x0); p.line(x, y0, x, y0 + rise*math.sin(math.pi*t), C['concD'], 1.5)
def core(p, cx, w, h, y0=0, top=C['ink']):
    y = p.block(cx-w, cx+w, y0, int((h-y0-6)/3.6), 3.6, C['conc'], wcols=2, ww=0.8, wh=2.2, win=C['concD'])
    p.rect(cx-w-1.2, y, cx+w+1.2, y+4, C['glassL']); p.rect(cx-w-1.6, y+4, cx+w+1.6, y+4.6, C['concD']); p.rect(cx-0.3, y+4.6, cx+0.3, y+9, C['ink']); return y
def annex(p, x0, x1, h=16):
    p.piers(x0+0.4, x1-0.4, 0, 4, 3, C['concD'], 0.7); y = p.block(x0, x1, 4, int((h-4)/3.5), 3.5, C['concL'], wcols=2, ww=1.4, wh=1.6); p.flat(x0, x1, y, C['concD'], 0.3, 0.6)
def optA(p):   # planetarium: low ribbed dome ring on legs around a 62 m observation core
    annex(p, -28.5, -23, 16); annex(p, 23, 28.5, 16); core(p, 0, 2.6, 56); p.piers(-20, 20, 0, 4, 9, C['concD'], 0.7); p.rect(-21, 4, 21, 5, C['concL']); dome(p, -21, 21, 5, 13)
def optB(p):   # science hall: a half-shell (front) open to a core tower behind
    core(p, 0, 3.0, 56); p.piers(-16, 16, 0, 5, 7, C['concD'], 0.8); p.rect(-17, 5, 17, 6, C['concL']); dome(p, -17, 17, 6, 16, C['stone'], 6)
def optC(p):   # stadium bowl ring around a hotel core
    core(p, 0, 4.0, 58); p.piers(-24, 24, 0, 6, 11, C['concD'], 0.6); p.rect(-24, 6, 24, 14, C['concL']); p.seats(-23, 23, 8, 3, 2.0, C['concD'])
A = ('A · Cung thiên văn', optA,
     [(-21, -10, 21, 10, C['concL'], 'vòm vỏ trên 9 chân'), (-2.6, -2.6, 2.6, 2.6, C['conc'], 'lõi 62 m'), (-28.5, 6, -23, 12, C['concL'], ''), (23, 6, 28.5, 12, C['concL'], '')],
     'Vòm vỏ bê tông có sườn, rộng 42 m, cao 18 m, đứng trên 9 chân, bao quanh lõi tháp quan sát 62 m. Chân vòm lộ; chân lõi nằm trong vòm → phải mở vỏ trước (bài học). Lõi nhô cao hơn vòm 44 m nên vẫn thấy. 2 nhà phụ 16 m (phòng chiếu, quán) ở hai góc trước. Chân ≈ 9 + 2 lõi + 2×3 = 17 → Level chỉnh TNT > 20.')
B = ('B · Nửa vỏ trước lõi', optB,
     [(-17, 2, 17, 10, C['stone'], 'nửa vỏ'), (-3, -8, 3, -2, C['conc'], 'lõi')],
     'Nửa vỏ vòm mở ra sau, đứng trước lõi tháp. Dễ đọc hơn, nhưng lõi không bị bọc hẳn: bài "mở vỏ" yếu.')
Cc = ('C · Sân vận động quanh lõi', optC,
     [(-24, -12, 24, 12, C['concL'], 'vòng khán đài'), (-4, -4, 4, 4, C['conc'], 'lõi khách sạn')],
     'Vòng khán đài bao quanh lõi khách sạn. Mạnh, nhưng trùng khán đài màn 21.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 5), ('khác kề', 5)]),
        ('B', [('bài học', 3), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)]),
        ('C', [('bài học', 4), ('vật liệu', 5), ('đồ sộ', 5), ('cảm giác', 4), ('khác kề', 2)])]
sheet(31, 'Star Dome · cung thiên văn 1960s', 'Bài học: mở vỏ trước, lõi vẫn tính. Bê tông, tháp chính ≥ 60 m.', [A, B, Cc], 'A', crit, 'opt-31.svg')
