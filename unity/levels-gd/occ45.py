#!/usr/bin/env python3
# U-46 — kiểm che khuất chân bài học ở góc mở màn 45° (pitch 0.36 rad như CameraRig.PITCH) cho spec L1–5 mới (unity/levels-gd/U1..U5).
# Chạy: python3 unity/levels-gd/occ45.py  → in "lộ n/n" cho cả hai dấu camera (web +X+Z, Unity cũ −X+Z); exit 0 khi sạch hết.
# Mẫu: mỗi chân 3 điểm ngang × 3 độ cao (0.6/1.0/1.6 m), camera phối cảnh D = 60/90/130 m + trực giao; chân "lộ" khi ở mọi D
# ≥ 2/3 điểm ở 1.0 m lộ và ≥ 60 % mẫu lộ. Chân đánh dấu 'other' chỉ tính toà khác che (góc nhà đặc tự che mặt sau).
# Mô hình là hộp/trụ thô (chân 0.8 m, thân, mái); builder U-42 dựng xong thì chạy lại trên khối thật nếu đổi kích thước.
import math, sys

PITCH = 0.36
def box(cx, cz, w, d, y0, y1, tag, yaw=0.0):
    return dict(k='box', cx=cx, cz=cz, hw=w/2, hd=d/2, y0=y0, y1=y1, tag=tag, yaw=yaw)
def cyl(cx, cz, r, y0, y1, tag):
    return dict(k='cyl', cx=cx, cz=cz, r=r, y0=y0, y1=y1, tag=tag)

def hit(s, P, E):
    # đoạn P->E có cắt khối s không (t trong (1e-4, 1))
    dx, dy, dz = E[0]-P[0], E[1]-P[1], E[2]-P[2]
    if s['k'] == 'box':
        c, sn = math.cos(-s['yaw']), math.sin(-s['yaw'])
        px, pz = P[0]-s['cx'], P[2]-s['cz']
        lx, lz = px*c - pz*sn, px*sn + pz*c
        ddx, ddz = dx*c - dz*sn, dx*sn + dz*c
        t0, t1 = 1e-4, 1.0
        for o, d, lo, hi in ((lx, ddx, -s['hw'], s['hw']), (P[1], dy, s['y0'], s['y1']), (lz, ddz, -s['hd'], s['hd'])):
            if abs(d) < 1e-12:
                if o < lo or o > hi: return False
            else:
                a, b = (lo-o)/d, (hi-o)/d
                if a > b: a, b = b, a
                t0, t1 = max(t0, a), min(t1, b)
                if t0 > t1: return False
        return True
    else:
        px, pz = P[0]-s['cx'], P[2]-s['cz']
        a = dx*dx + dz*dz; b = 2*(px*dx + pz*dz); c = px*px + pz*pz - s['r']**2
        disc = b*b - 4*a*c
        if a < 1e-12 or disc < 0: return False
        sq = math.sqrt(disc)
        ta, tb = (-b-sq)/(2*a), (-b+sq)/(2*a)
        ta, tb = max(ta, 1e-4), min(tb, 1.0)
        if ta > tb: return False
        # y trong khoảng ở đoạn [ta,tb]
        ya, yb = P[1]+dy*ta, P[1]+dy*tb
        return not (max(ya, yb) < s['y0'] or min(ya, yb) > s['y1'])

def eye(sx, D, piv):
    if D is None: return None
    h = (sx/math.sqrt(2), 1/math.sqrt(2))
    return (piv[0] + h[0]*D*math.cos(PITCH), piv[1] + D*math.sin(PITCH), piv[2] + h[1]*D*math.cos(PITCH))

def visible(P, solids, self_tag, sx, D, piv, other=False):
    if D is None:   # trực giao: đi xa theo hướng ngược nhìn
        L = 400.0
        E = (P[0] + sx/math.sqrt(2)*L*math.cos(PITCH), P[1] + L*math.sin(PITCH), P[2] + 1/math.sqrt(2)*L*math.cos(PITCH))
    else:
        E = eye(sx, D, piv)
    for s in solids:
        if s['tag'] == self_tag: continue
        if other and s['tag'].split(':')[0] == self_tag.split(':')[0]: continue
        if hit(s, P, E): return s['tag']
    return None

def check(name, solids, legs, piv=(0, 6, 0), quiet=False):
    """legs: [(tag, x, z, width)] chân bài học. Mẫu 3 điểm ngang thân chân x 3 độ cao (0.6/1.0/1.6 m).
    Chân 'lộ' nếu ≥ 2/3 điểm ở 1.0 m lộ VÀ trung bình ≥ 60 % mẫu lộ, ở mọi D."""
    worst = {}
    out = []
    for sx in (+1, -1):
        bad = []
        for lg in legs:
            tag, x, z, w = lg[:4]; oth = len(lg) > 4
            # trục ngang màn hình ⟂ hướng nhìn
            px, pz = 1/math.sqrt(2), -sx/math.sqrt(2)
            fr = []; mid_ok = 9; blockers = set()
            for D in (None, 60.0, 90.0, 130.0):
                ok = n = 0; mid = 0
                for off in (-w*0.35, 0, w*0.35):
                    for y in (0.6, 1.0, 1.6):
                        P = (x + px*off, y, z + pz*off)
                        b = visible(P, solids, tag, sx, D, piv, oth); n += 1
                        if b is None:
                            ok += 1; mid += (y == 1.0)
                        else: blockers.add(b)
                fr.append(ok/n); mid_ok = min(mid_ok, mid)
            f = min(fr)
            good = mid_ok >= 2 and f >= 0.6
            if not good: bad.append((tag, round(f, 2), mid_ok, sorted(blockers)))
        out.append((sx, len(legs) - len(bad), len(legs), bad))
    if not quiet:
        for sx, v, n, bad in out:
            print(f"{name} cam {'web +X+Z' if sx > 0 else 'unity -X+Z'}: lộ {v}/{n}" + (f"  che: {bad}" if bad else ""))
    return out

# ======================= Bố cục U-46 (toạ độ spec = web, +z phía camera) =======================
LW = 0.8
def legs_rect(tag, cx, cz, xs, zs, h, S, L, lesson=True, w=LW):
    for i, ox in enumerate(xs):
        for j, oz in enumerate(zs):
            t = f"{tag}:leg{i}{j}"
            S.append(box(cx+ox, cz+oz, w, w, 0, h, t))
            if lesson: L.append((t, cx+ox, cz+oz, w))

def legs_turned(tag, x, z, ang, lg, h, S, L):
    """4 chân quay mặt vào tâm kho; ang: góc phương vị từ tâm kho (0 = +z). Ghi 2 chân phía trong vào L."""
    a = math.radians(ang); ux, uz = math.sin(a), math.cos(a); vx, vz = math.cos(a), -math.sin(a)
    for i, du in enumerate((-lg[0]/2, lg[0]/2)):
        for j, dv in enumerate((-lg[1]/2, lg[1]/2)):
            px, pz = x+du*ux+dv*vx, z+du*uz+dv*vz; t = f"{tag}:leg{'in' if i == 0 else 'out'}{j}"
            S.append(box(px, pz, LW, LW, 0, h, t, yaw=-a))
            if i == 0: L.append((t, px, pz, LW))

def U1():   # điện A trên lưới cột 4 × 2 (4.6 × 6.2 m), cổng B sau-phải
    S, L = [], []; ax, az, bx, bz = 0, 2, 8, -8.5
    legs_rect('A', ax, az, (-6.9, -2.3, 2.3, 6.9), (-3.1, 3.1), 12, S, L)
    S += [box(ax, az, 15, 8, 12, 13, 'A:floor'), box(ax, az, 12, 7, 13, 23, 'A:hall'), box(ax, az, 15, 10, 23, 31, 'A:roof')]
    legs_rect('B', bx, bz, (-3.9, -1.3, 1.3, 3.9), (-2.5, 2.5), 5, S, L, lesson=False)
    S += [box(bx, bz, 8, 5, 5, 9, 'B:body'), box(bx, bz, 9, 6, 9, 13, 'B:roof')]
    return S, L

def U2():   # tháp A (0, 10) chân 6 × 8 m (x × z), nhà nông C/D ở z = 3.5 (cột góc mặt trước lộ)
    S, L = [], []
    legs_rect('A', 0, 10, (-3, 3), (-4, 4), 8, S, L)
    S += [box(0, 10, 5, 5, 8, 22, 'A:body'), box(0, 10, 2, 2, 22, 34, 'A:spire')]
    S += [box(0, -6, 9, 18, 0, 10, 'B:body'), box(0, -6, 6, 18, 10, 16, 'B:roof')]
    for t, x in (('C', -11.5), ('D', 11.5)):
        S += [box(x, 3.5, 7, 9, 0, 8, t+':body'), box(x, 3.5, 5, 9, 8, 13, t+':roof')]
        for ex in (-3.5, 3.5): L.append((f'{t}:colfront{ex:+}', x+ex, 8, LW, 'other'))
    return S, L

def U3():   # hội trường 16 m, chân tháp 5.5 × 7 m (z −2 … 5), cánh 5 × 7 m ở (±13, 2)
    S, L = [], []
    S += [box(0, -7.5, 16, 9, 0, 10, 'A:body'), box(0, -7.5, 16, 7, 10, 15, 'A:roof')]
    legs_rect('T', 0, 1.5, (-2.75, 2.75), (-3.5, 3.5), 6, S, L)
    S += [box(0, 1.5, 5.5, 5.5, 6, 25, 'T:body'), box(0, 1.5, 4, 4, 25, 30, 'T:spire')]
    for t, x in (('B', -13), ('C', 13)):
        S += [box(x, 2, 5, 7, 0, 9, t+':body'), box(x, 2, 5, 5, 9, 13, t+':roof')]
        for ex in (-2.5, 2.5): L.append((f'{t}:colfront{ex:+}', x+ex, 5.5, LW, 'other'))
    return S, L

def U4():   # hải đăng tiến z = +1.5, nhà gạch lùi z = −2
    S, L = [], []; ax, az = 0, 1.5
    for k in range(6):
        th = math.radians(30 + 60*k); t = f"A:leg{k}"
        for seg in range(4):
            y0, y1 = seg*4.25, (seg+1)*4.25; r = 5.5 - 2.5*((y0+y1)/2)/17
            S.append(box(ax + r*math.cos(th), az + r*math.sin(th), LW, LW, y0, y1, t))
        L.append((t, ax + 5.4*math.cos(th), az + 5.4*math.sin(th), LW))
    S += [cyl(ax, az, 3.2, 17, 21, 'A:room'), cyl(ax, az, 1.8, 21, 31, 'A:lantern')]
    for t, x in (('B', -13), ('C', 13)):
        S += [box(x, -2, 7, 8, 0, 10, t+':body'), box(x, -2, 7, 6, 10, 15, t+':roof')]
        for ex in (-3.5, 3.5): L.append((f'{t}:front{ex:+}', x+ex, 2, LW, 'other'))
    S.append(box(15, -4, 1.5, 1.5, 0, 19, 'C:chimney'))
    return S, L

U5_SILOS = (('W', -60, 14, 30, 2.5, (5.5, 5.5)), ('F', -20, 15, 24, 2.25, (5.5, 6.5)),
            ('G', 20, 15, 24, 2.25, (5.5, 6.5)), ('E', 60, 14, 30, 2.5, (5.5, 5.5)))
def U5(bz=-9, silos=U5_SILOS):   # kho A lùi sau (0, −9), 4 silo trên cung trước, mỗi silo quay mặt vào kho
    S, L = [], []
    S += [cyl(0, bz, 6, 0, 10, 'A:body'), cyl(0, bz, 4.5, 10, 16, 'A:roof'), cyl(0, bz, 1.2, 16, 18, 'A:cupola')]
    for t, ang, R, h, r, lg in silos:
        a = math.radians(ang); x, z = R*math.sin(a), bz + R*math.cos(a)
        legs_turned(t, x, z, ang, lg, 6, S, L)
        S.append(cyl(x, z, r, 6, h, t+':body'))
    return S, L

def far(S):
    m = 0
    for s in S:
        if s['k'] == 'box':
            c, sn = math.cos(s['yaw']), math.sin(s['yaw'])
            for ex in (-1, 1):
                for ez in (-1, 1):
                    m = max(m, math.hypot(s['cx'] + ex*s['hw']*c - ez*s['hd']*sn, s['cz'] + ex*s['hw']*sn + ez*s['hd']*c))
        else:
            m = max(m, math.hypot(s['cx'], s['cz']) + s['r'])
    return round(m, 2)

if __name__ == '__main__':
    ok = True
    for name, f in (('U1', U1), ('U2', U2), ('U3', U3), ('U4', U4), ('U5', U5)):
        S, L = f(); fa = far(S)
        print(f"{name}: góc xa nhất {fa} m" + ('' if fa <= 17.7 else '  > 17.7 !'))
        for sx, v, n, bad in check(name, S, L):
            ok = ok and v == n and fa <= 17.7
    sys.exit(0 if ok else 1)
