from draw import *
from l26 import hall, clock, canopy
# revision (lane C 09/12: pick C dominoed, hall fall tipped the tower, 3 TNT cleared it, used 37 %).
# Keep the hero pair (clock tower forward on the axis + vaulted hall behind) but 20 m apart (hall height 17.5 m cannot reach),
# and add independent platform sheds / station offices either side, each >= 15 m, legs visible.
def shed(p, x0, x1, h=15, legs=5):
    p.piers(x0+0.4, x1-0.4, 0, h-4, legs, C['concD'], 0.6)
    p.rect(x0-0.3, h-4, x1+0.3, h-3.2, C['concL']); p.vault(x0-0.3, x1+0.3, h-3.2, 3.2, C['glassL'])
def office(p, x0, x1, h=18, legs=3):
    p.piers(x0+0.4, x1-0.4, 0, 4, legs, C['concD'], 0.7)
    y = p.block(x0, x1, 4, int((h-4)/3.5), 3.5, C['conc'], wcols=3, ww=1.4, wh=1.6, band=C['concL']); p.flat(x0, x1, y, C['concD'], 0.3, 0.6)
def hero(p): hall(p, -18, 18)
def tower(p): canopy(p, -7, 7); clock(p, 0, 3.2, 0, 15)
def optA(p):
    hero(p)
    for s in (-1, 1): shed(p, *sorted((s*8, s*16)), 15, 5)
    for s in (-1, 1): shed(p, *sorted((s*18, s*26)), 15, 5)
    tower(p)
def optB(p):
    hero(p)
    for s in (-1, 1): office(p, *sorted((s*7, s*13)), 18, 3)
    for s in (-1, 1): office(p, *sorted((s*16, s*23)), 15, 3)
    tower(p)
def optC(p):
    hero(p)
    for s in (-1, 1):
        for k, (a, b) in enumerate(((8, 13), (15, 20), (22, 27))): shed(p, *sorted((s*a, s*b)), 15 + (2 - k)*1.5, 3)
    tower(p)
A = ('A · Hai hàng mái ga', optA,
     [(-18, -22, 18, -12, C['concL'], 'sảnh vòm 17,5 m'), (-16, -6, -8, 0, C['glassL'], 'mái ga'), (8, -6, 16, 0, C['glassL'], 'mái ga'),
      (-26, 0, -18, 6, C['glassL'], 'mái ga'), (18, 0, 26, 6, C['glassL'], 'mái ga'), (-3.2, 8, 3.2, 14, C['conc'], 'tháp')],
     'Tháp 62 m trước trục (z 8–14), sảnh vòm lùi ra sau (z −22…−12): cách 20 m > cao vòm 17,5 m, vòm đổ không với tới tháp. 4 mái ga 15 m trên 5 chân, so le 2 hàng (không chồng x). Chân trước ≈ 4×5 + 2 = 22.')
B = ('B · Văn phòng ga hai bên', optB,
     [(-18, -22, 18, -12, C['concL'], 'sảnh vòm'), (-13, -4, -7, 2, C['conc'], 'vp'), (7, -4, 13, 2, C['conc'], 'vp'),
      (-23, 2, -16, 8, C['conc'], 'vp'), (16, 2, 23, 8, C['conc'], 'vp'), (-3.2, 8, 3.2, 14, C['conc'], 'tháp')],
     'Như A nhưng 4 khối văn phòng ga 15–18 m trên 3 cột. Rõ toà hơn, nhưng ít chân hơn (≈ 4×3 + 2 = 14) và văn phòng che bớt hai nửa vòm.')
Cc = ('C · Ba bậc mái ga mỗi bên', optC,
     [(-18, -22, 18, -12, C['concL'], 'sảnh vòm'), (-13, -8, -8, -3, C['glassL'], ''), (-20, -2, -15, 3, C['glassL'], ''), (-27, 4, -22, 9, C['glassL'], ''),
      (8, -8, 13, -3, C['glassL'], ''), (15, -2, 20, 3, C['glassL'], ''), (22, 4, 27, 9, C['glassL'], ''), (-3.2, 8, 3.2, 14, C['conc'], 'tháp')],
     '6 mái ga hẹp 15–18 m bậc chéo ra trước mỗi bên (V mở về camera). Nhiều toà nhất (8), chân ≈ 6×3 + 2 = 20; nhưng góc ngoài (27; 9) sát mép bãi r 30.')
crit = [('A', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 5), ('khác kề', 5)]),
        ('B', [('bài học', 4), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 4)]),
        ('C', [('bài học', 5), ('vật liệu', 5), ('đồ sộ', 4), ('cảm giác', 4), ('khác kề', 3)])]
sheet(26, 'Rail Terminus (vòng 2) · nhà ga vỏ vòm 1950s', 'Sửa: bản C đổ dây chuyền (3 TNT sạch màn). Giữ cặp tháp + vòm, tách xa 20 m, thêm mái ga / văn phòng độc lập, ~20 chân trước.', [A, B, Cc], 'A', crit, 'opt-26b.svg')
