#!/usr/bin/env python3
"""U-216 · Cổng kiểm M6 (phần chạy không cần Unity): luật màn + luật chữ. Phần vật lý: unity/tools/bench/m6phys.cs (Unity MCP).

    python3 unity/tools/m6gate.py                 # mọi Resources/Levels/L*.json + chữ trong Scripts/*.cs
    python3 unity/tools/m6gate.py 37 38 39        # vài màn (chữ vẫn quét hết)
    python3 unity/tools/m6gate.py --md out.md     # ghi bảng markdown ra file (để dán vào báo cáo test)
    python3 unity/tools/m6gate.py --gate-from 37  # màn từ số này bị chặn (exit 1); màn nhỏ hơn chỉ ghi hiện trạng (mặc định 37: Khai khoá L1–36)

Đo từng màn (JSON xuất từ web, khung Unity, khối hộp xoay theo q):
  1. CỘT TRẦN (U-211): một toà "đứng trên cột trần" khi tầng chạm đất của nó có ≤ 8 khối đỡ và < 30 % chu vi mặt bằng toà
     được đóng bằng tường ở tầng trệt (tấm mỏng ≤ 0.8 m, dài ≥ 1 m, khối hoặc decor box/ibox, từ < 1 m tới > 60 % cao tầng trệt).
     Cột "độ phủ" là phần chu vi có tường. Luật: từ L7, trong mọi cửa sổ 5 màn liên tiếp, nhiều nhất 1 màn có toà chính như vậy.
     Chặn ở màn ≥ gate-from: toà chính trên cột trần mà cửa sổ 5 màn chứa nó đã có màn khác cũng vậy (tính cả màn cũ L7–36).
  2. LƠ LỬNG: khối không neo, đáy cao > 0.3 m, không có khối nào (kể cả nền) đỡ dưới đáy (mặt trên trong ±0.25 m của đáy và chồng
     mặt bằng > 0.05 m²). Không có bond nào → "rời" (chặn ở mọi màn ≥ gate-from: sẽ rơi khi vào màn). Có bond → "treo" (ghi số:
     mái đua, ban công là thiết kế; nhiều thì xem ảnh).
  3. CÂN ĐỐI: toà chính = toà nặng nhất (không tính nhà xanh / đạo cụ). lệch = khoảng cách mặt bằng từ tâm toà chính tới trọng tâm
     các toà khác (theo khối lượng) / bán kính cảnh. > 0.7 → cảnh báo (mọi toà phụ dồn một phía). Chỉ ghi, không chặn.
Chữ (U-213 khi xong sẽ thay chuẩn): mọi UI.Toast(...) trong Assets/Scripts và hint/ftip của từng màn. Đếm từ (biến = 1 từ).
  > 6 từ → cảnh báo (không chặn; tester đọc và FAIL nếu chữ mới thêm trong lượt vượt 6 từ).
Exit 1 khi có vi phạm chặn; in lý do.
"""
import glob
import json
import math
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
LV = os.path.normpath(os.path.join(HERE, '..', 'CityBlastU', 'Assets', 'Resources', 'Levels'))
SCRIPTS = os.path.normpath(os.path.join(HERE, '..', 'CityBlastU', 'Assets', 'Scripts'))
MAX_WORDS = 6
BARE_MAX, BARE_COVER = 8, 0.30   # ground storey: at most 8 support blocks and < 30 % of its outline walled (blocks + decor panels)
LEAN_WARN = 0.7


def rot(q, v):
    x, y, z, w = q
    vx, vy, vz = v
    # v' = v + 2w(q×v) + 2q×(q×v)
    cx, cy, cz = y * vz - z * vy, z * vx - x * vz, x * vy - y * vx
    cx2, cy2, cz2 = y * cz - z * cy, z * cx - x * cz, x * cy - y * cx
    return (vx + 2 * (w * cx + cx2), vy + 2 * (w * cy + cy2), vz + 2 * (w * cz + cz2))


def aabb(b):
    p, h, q = b['p'], b['h'], b.get('q') or [0, 0, 0, 1]
    e = [0.0, 0.0, 0.0]
    for ax in ((h[0], 0, 0), (0, h[1], 0), (0, 0, h[2])):
        r = rot(q, ax)
        for i in range(3):
            e[i] += abs(r[i])
    return [p[i] - e[i] for i in range(3)], [p[i] + e[i] for i in range(3)]


def overlap_xz(a, b):
    dx = min(a[1][0], b[1][0]) - max(a[0][0], b[0][0])
    dz = min(a[1][2], b[1][2]) - max(a[0][2], b[0][2])
    return dx * dz if dx > 0 and dz > 0 else 0.0


def wall_cover(ms, box, lo, ground):
    """Share of the building's footprint perimeter (AABB) closed by walls in its ground storey: thin (≤ 0.8 m), long (≥ 1 m) vertical
    panels, blocks or box/ibox decor, from < 1 m above the ground to > 60 % of the ground-storey height; union length per wall line."""
    gh = max(box[m['i']][1][1] for m in ground)
    x0 = min(box[m['i']][0][0] for m in ms); x1 = max(box[m['i']][1][0] for m in ms)
    z0 = min(box[m['i']][0][2] for m in ms); z1 = max(box[m['i']][1][2] for m in ms)
    per = max(1e-6, 2 * ((x1 - x0) + (z1 - z0)))
    lines = {}
    def add(c, e):
        if c[1] - e[1] < lo + 1.0 and c[1] + e[1] > lo + (gh - lo) * 0.6:
            if e[0] * 2 <= 0.8 and e[2] * 2 >= 1.0:
                lines.setdefault(('z', round(c[0], 1)), []).append((c[2] - e[2], c[2] + e[2]))
            elif e[2] * 2 <= 0.8 and e[0] * 2 >= 1.0:
                lines.setdefault(('x', round(c[2], 1)), []).append((c[0] - e[0], c[0] + e[0]))
    for b in ms:
        a = box[b['i']]
        add([(a[1][i] + a[0][i]) / 2 for i in range(3)], [(a[1][i] - a[0][i]) / 2 for i in range(3)])
        q = b.get('q') or [0, 0, 0, 1]
        for k in b.get('kd', []):
            if k[0] not in ('box', 'ibox') or len(k) < 12:
                continue
            lp, lq, sc = k[2:5], k[5:9], k[9:12]
            r0 = rot(q, lp); c = [b['p'][i] + r0[i] for i in range(3)]; e = [0.0, 0.0, 0.0]
            for ax in ((sc[0] / 2, 0, 0), (0, sc[1] / 2, 0), (0, 0, sc[2] / 2)):
                r = rot(q, rot(lq, ax))
                for i in range(3):
                    e[i] += abs(r[i])
            add(c, e)
    tot = 0.0
    for iv in lines.values():
        iv.sort(); cs, ce = iv[0]
        for a, b2 in iv[1:]:
            if a > ce:
                tot += ce - cs; cs, ce = a, b2
            else:
                ce = max(ce, b2)
        tot += ce - cs
    return min(1.0, tot / per)


def level(path):
    d = json.load(open(path))
    blocks = d['blocks']
    box = {b['i']: aabb(b) for b in blocks}
    linked = set()
    for l in d.get('links', []):
        linked.add(l['a']); linked.add(l['b'])
    struct = [b for b in blocks if not b['anchor'] and not b.get('prop')]
    by = {}
    for b in struct:
        by.setdefault(b.get('bid') or '?', []).append(b)
    # 1. bare columns
    bare = {}
    for bid, ms in by.items():
        lo = min(box[m['i']][0][1] for m in ms)
        if lo > 1.0:   # not on the ground (on a bridge, a deck of another building)
            continue
        ground = [m for m in ms if box[m['i']][0][1] < lo + 0.3]
        cov = wall_cover(ms, box, lo, ground)
        if len(ground) <= BARE_MAX and cov < BARE_COVER:
            bare[bid] = (len(ground), cov)
    # 3. balance (before 1's "main" use)
    mass = {bid: sum(m['mass'] for m in ms if not m.get('keep')) for bid, ms in by.items()}
    main = max(mass, key=lambda k: mass[k]) if mass else None
    def ctr(ms):
        w = sum(m['mass'] for m in ms) or 1.0
        return (sum(m['p'][0] * m['mass'] for m in ms) / w, sum(m['p'][2] * m['mass'] for m in ms) / w)
    lean = None
    if main is not None and len(by) > 1:
        mc = ctr(by[main])
        others = [m for bid, ms in by.items() if bid != main for m in ms]
        oc = ctr(others)
        R = max(max(math.hypot(box[m['i']][s][0] - mc[0], box[m['i']][s][2] - mc[1]) for s in (0, 1)) for m in struct) or 1.0
        lean = math.hypot(oc[0] - mc[0], oc[1] - mc[1]) / R
    # 2. floating
    loose, hung = [], []
    for b in struct:
        lo, hi = box[b['i']]
        if lo[1] <= 0.3:
            continue
        held = False
        for o in blocks:
            if o['i'] == b['i']:
                continue
            olo, ohi = box[o['i']]
            if olo[1] - 0.05 < lo[1] and ohi[1] > lo[1] - 0.25 and overlap_xz(box[b['i']], box[o['i']]) > 0.05:
                held = True; break
        if not held:
            (hung if b['i'] in linked else loose).append('%s#%d@%.1f' % (b.get('bid') or '?', b['i'], lo[1]))
    return {
        'slot': d.get('slot'), 'name': d.get('name'), 'main': main, 'nb': len(by), 'bare': bare,
        'mainBare': main in bare, 'loose': loose, 'hung': hung, 'lean': lean,
        'texts': [(k, d.get(k)) for k in ('hint', 'ftip') if d.get(k)],
    }


def words(s):
    return len([t for t in s.split() if re.search(r'\w', t)])


def split_top(arg, sep):
    out, depth, cur, q = [], 0, '', False
    i = 0
    while i < len(arg):
        c = arg[i]
        if q:
            cur += c
            if c == '\\':
                cur += arg[i + 1]; i += 1
            elif c == '"':
                q = False
        elif c == '"':
            q = True; cur += c
        elif c in '([{':
            depth += 1; cur += c
        elif c in ')]}':
            depth -= 1; cur += c
        elif c == sep and depth == 0:
            out.append(cur); cur = ''
        else:
            cur += c
        i += 1
    out.append(cur)
    return out


def render(arg):
    """Toast argument → readable text: string literals kept, other expressions → 'N' (ternaries: the longest literal)."""
    parts = []
    for p in split_top(arg, '+'):
        p = p.strip()
        m = re.fullmatch(r'"((?:[^"\\]|\\.)*)"', p)
        if m:
            parts.append(m.group(1)); continue
        lits = re.findall(r'"((?:[^"\\]|\\.)*)"', p)
        parts.append(max(lits, key=len) if lits else 'N')
    return ''.join(parts)


def toasts():
    res = []
    for f in sorted(glob.glob(os.path.join(SCRIPTS, '*.cs'))):
        src = open(f, encoding='utf-8').read()
        for m in re.finditer(r'UI\.Toast\(', src):
            i, depth, q = m.end(), 1, False
            while i < len(src) and depth:
                c = src[i]
                if q:
                    if c == '\\': i += 1
                    elif c == '"': q = False
                elif c == '"': q = True
                elif c == '(': depth += 1
                elif c == ')': depth -= 1
                i += 1
            arg = src[m.end():i - 1]
            line = src.count('\n', 0, m.start()) + 1
            txt = render(arg)
            res.append(('%s:%d' % (os.path.basename(f), line), txt, words(txt)))
    return res


def main(argv):
    md_out, gate_from, want = None, 37, []
    it = iter(argv)
    for a in it:
        if a == '--md': md_out = next(it)
        elif a == '--gate-from': gate_from = int(next(it))
        else: want.append(int(a))
    files = sorted(glob.glob(os.path.join(LV, 'L*.json')), key=lambda p: int(re.sub(r'\D', '', os.path.basename(p)) or 0))
    rows = [level(f) for f in files]
    rows = [r for r in rows if r['slot'] is not None]
    bare_lv = {r['slot'] for r in rows if r['mainBare']}
    fails, out = [], []
    out.append('## U-216 cổng M6 — màn (gate từ L%d; nhỏ hơn: hiện trạng, không chặn)\n' % gate_from)
    out.append('| L | tên | toà | chính | cột trần (toà: số chân, độ phủ tường) | cửa sổ 5 màn | rời | treo | lệch | chữ > %d từ |' % MAX_WORDS)
    out.append('|---|---|---|---|---|---|---|---|---|---|')
    for r in rows:
        s = r['slot']
        if want and s not in want:
            continue
        win = ''
        if r['mainBare'] and s >= 7:
            # every 5-level window from L7 that holds s: more than one main-on-bare-columns level breaks U-211
            bad = []
            for a in range(max(7, s - 4), s + 1):
                w = [x for x in range(a, a + 5) if x in bare_lv]
                if len(w) > 1: bad = w; break
            win = 'VI PHẠM ' + ','.join('L%d' % x for x in bad) if bad else 'ok'
            if bad and s >= gate_from:
                fails.append('L%d: toà chính %s trên cột trần, cửa sổ 5 màn có %s (U-211)' % (s, r['main'], ','.join('L%d' % x for x in bad)))
        if r['loose'] and s >= gate_from:
            fails.append('L%d: khối rời không đỡ %s' % (s, ' '.join(r['loose'][:6])))
        long_t = ['%s "%s" (%d)' % (k, t, words(t)) for k, t in r['texts'] if words(t) > MAX_WORDS]
        bare = ', '.join('%s%s: %d, %.0f%%' % ('**' if b == r['main'] else '', b, n, a * 100) + ('**' if b == r['main'] else '')
                         for b, (n, a) in sorted(r['bare'].items()))
        out.append('| %d | %s | %d | %s | %s | %s | %s | %d | %s | %s |' % (
            s, r['name'], r['nb'], r['main'], bare or '—', win or '—', ' '.join(r['loose'][:4]) or '0', len(r['hung']),
            ('%.2f' % r['lean'] + (' ⚠' if r['lean'] > LEAN_WARN else '')) if r['lean'] is not None else '—', '; '.join(long_t) or '—'))
    ts = toasts()
    longs = [t for t in ts if t[2] > MAX_WORDS]
    out.append('\n## Chữ toast (UI.Toast): %d chỗ, %d chỗ > %d từ (cảnh báo, chuẩn U-213 thay khi xong)\n' % (len(ts), len(longs), MAX_WORDS))
    out.append('| chỗ | chữ (biến = N) | từ |')
    out.append('|---|---|---|')
    for loc, txt, n in longs:
        out.append('| %s | %s | %d |' % (loc, txt.replace('|', '/'), n))
    out.append('\n## Chặn\n')
    out.extend(['- ' + f for f in fails] or ['- không có'])
    text = '\n'.join(out) + '\n'
    if md_out:
        open(md_out, 'w', encoding='utf-8').write(text)
    print(text)
    return 1 if fails else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
