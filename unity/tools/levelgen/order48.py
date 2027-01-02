#!/usr/bin/env python3
"""U-301: search LevelData.Order from position 48 on (PREP 02/01/2027, after the REJECT of L66 / L99).

Every level file in Resources/Levels that is not on positions 1-47 gets a position from 48 on. The Lead's placements stay
(FIXED: Hard, Super Hard, the rest levels on tail 9); the other positions are searched (simulated annealing, fixed seed:
same files, same answer) so that no two look-alike levels are neighbours and the levels already in LevelData.Order move
as little as possible. A FIXED level without a file (REJECTed, reverted) frees its position; a FIXED position past the
last level is dropped.

  python3 unity/tools/levelgen/order48.py [tree]     # tree = worktree root (default: the tree holding this file)

Prints the cost (hard breaks listed, 0 wanted), a table, then the C# lines of the Order block from position 48 on (they
replace the lines from "// 48" down to the closing brace). Rules (Lead 02/01/2027 14:15-17:45, san-sang.md, plus ftip):
  - FIXED below (Hard 54 57 64 67 74 77 84 87 97, Super Hard 50 60 70 80 90 100, rest 48 59 69 79 89; Lead 18:10 L77
    Crate Tower at 77, 18:20 Chapel Watch = file L98, Hard, at 87 and 98 left to a Thường level, 18:45 Abbey Green = file
    L101 at 84 (Four Keys out), L80 Iron Parliament at 80, The Cascade = file L50 at 50, Grand Terminal L90 at 90; build
    21:2x-21:4x: the Editor took out L60 The Citadel, L77 Crate Tower, Chapel Watch, The Cascade and The Grand Shore, so
    their slots hold what is there; Long Mill = file L102, Hard, at 87; 60 / 77 keep the file numbers of the levels the
    workshop is fixing). A file that is not there frees its position (above). A Hard level (hard, not boss)
    only on tails 4 / 7, a Super Hard (boss) only on round tens: one whose FIXED position is not there yet (L97 Bridge
    House, L100 Crown Court while the game has fewer levels) takes the nearest free slot of its kind (Lead: no two Hard
    next to each other). A Thường level may stand on a Hard / Super Hard slot that has no level yet.
  - YARD (5-6 even blocks round a square) never next to each other and 3+ apart; LESSON (one lesson "brick 2, stone 3")
    5+ apart; EVEN (the even-block kind) never next to each other; NOT_NEXT pairs; rest levels (tier R) 4+ apart.
  - The same ftip never next to each other (3+ apart wanted); ftips of one kind (GROUPS: one pier / leg, stone + three
    bombs, two supports side by side, one at a time, rows, blue) not next to each other when it can be helped.
"""
import json, os, random, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.normpath(os.path.join(HERE, '..', '..', '..'))
LV = os.path.join(ROOT, 'unity', 'CityBlastU', 'Assets', 'Resources', 'Levels')
CS = os.path.join(ROOT, 'unity', 'CityBlastU', 'Assets', 'Scripts', 'LevelData.cs')
FIRST = 48
FIXED = {48: 49, 50: 50, 54: 94, 57: 48, 59: 69, 60: 60, 64: 57, 67: 87, 69: 78, 70: 70, 74: 74, 77: 77, 79: 89, 80: 80,
         84: 101, 87: 102, 89: 91, 90: 90, 97: 97, 100: 100}
YARD = {58, 62, 63, 64, 67, 83, 86, 92, 93, 99}
LESSON = {92, 93, 99}
EVEN = {72, 82, 83, 86, 88}
NOT_NEXT = [(58, 84), (82, 84), (88, 84), (82, 87), (52, 54), (52, 66), (54, 66), (68, 54), (68, 66), (60, 83), (74, 79),
            (60, 70), (66, 62), (66, 64), (66, 67)]
GROUPS = [
    ('pier', lambda t: re.search(r'\bone (\w+ )?(pier|leg)\b', t) is not None),
    ('stone3', lambda t: 'stone' in t and 'three' in t),
    ('pair', lambda t: 'side by side' in t or 'two neighbour' in t or 'both front' in t),
    ('once', lambda t: 'at a time' in t),
    ('row', lambda t: re.search(r'\brows?\b', t) is not None),
    ('blue', lambda t: 'blue' in t),
]


def files():
    out = {}
    for f in os.listdir(LV):
        m = re.match(r'^L(\d+)\.json$', f)
        if m:
            with open(os.path.join(LV, f)) as fh:
                out[int(m.group(1))] = json.load(fh)
    return out


def order_listed():
    src = open(CS).read()
    i = src.index('static readonly int[] Order =')
    body = src[src.index('{', i) + 1:src.index('};', i)]
    body = re.sub(r'//[^\n]*', '', body)
    return [int(x) for x in re.findall(r'\d+', body)]


def main():
    lv = files()
    listed = order_listed()
    head = listed[:FIRST - 1]
    assert sorted(head) == list(range(1, FIRST)), 'positions 1-47 are not L1-L47'
    assert all(s in lv for s in head), 'a level of 1-47 has no file'
    rest = sorted(s for s in lv if s not in head)
    POS = list(range(FIRST, FIRST + len(rest)))
    last = POS[-1]
    fixed = {p: s for p, s in FIXED.items() if s in lv and p <= last}
    dropped = sorted(set(FIXED.items()) - set(fixed.items()))
    want_at = {s: p for p, s in dropped if s in lv}
    free_pos = [p for p in POS if p not in fixed]
    fv = set(fixed.values())
    cur = {}
    for i, s in enumerate(listed):
        if i >= FIRST - 1 and s in lv and s not in cur:
            cur[s] = i + 1    # the position LevelData.Order gives it (the Lead's intent), holes kept
    free = [s for s in sorted(rest, key=lambda s: (cur.get(s, 999), s)) if s not in fv]
    assert len(free) == len(free_pos), (len(free), len(free_pos))
    tip = {s: (lv[s].get('ftip') or '').strip().lower() for s in rest}
    grp = {s: {g for g, f in GROUPS if f(tip[s])} for s in rest}
    rest_lv = {s for s in rest if lv[s].get('tier') == 'R'}
    nn = {frozenset(x) for x in NOT_NEXT}

    def layout(seq):
        pos = dict(fixed)
        for p, s in zip(free_pos, seq):
            pos[p] = s
        return [pos[p] for p in POS]

    def cost(seq, detail=False):
        at = layout(seq)
        c = 0
        why = []
        n = len(at)
        for i in range(n - 1):
            a, b = at[i], at[i + 1]
            if a in YARD and b in YARD:
                c += 1000; why.append('yard L%d-L%d' % (a, b))
            if a in EVEN and b in EVEN:
                c += 1000; why.append('even L%d-L%d' % (a, b))
            if frozenset((a, b)) in nn:
                c += 1000; why.append('pair L%d-L%d' % (a, b))
            if tip[a] and tip[a] == tip[b]:
                c += 1000; why.append('ftip L%d-L%d' % (a, b))
            c += 40 * len(grp[a] & grp[b])
        for i in range(n - 2):
            a, b = at[i], at[i + 2]
            if tip[a] and tip[a] == tip[b]:
                c += 150
            c += 10 * len(grp[a] & grp[b])
        for i in range(n - 3):
            if tip[at[i]] and tip[at[i]] == tip[at[i + 3]]:
                c += 40
        for group, gap, w in ((YARD, 3, 60), (LESSON, 5, 80)):
            ps = [POS[i] for i, s in enumerate(at) if s in group]
            for x, y in zip(ps, ps[1:]):
                if y - x < gap:
                    c += w * (gap - (y - x))
        ps = [POS[i] for i, s in enumerate(at) if s in rest_lv]
        for x, y in zip(ps, ps[1:]):
            if y - x < 4:
                c += 200
        for i, s in enumerate(at):
            p = POS[i]
            if lv[s].get('boss'):
                if p % 10 != 0:
                    c += 1000; why.append('boss L%d at %d' % (s, p))
            elif lv[s].get('hard') and p % 10 not in (4, 7):
                c += 1000; why.append('hard L%d at %d' % (s, p))
            if s in want_at:
                c += 2 * abs(p - want_at[s])    # a FIXED level not placeable yet stays as near its position as it can
        moved = [s for s in at if s in cur and s not in fv]
        for i, s in enumerate(at):
            if s in cur and s not in fv:
                c += 2 * abs(POS[i] - cur[s])
        inv = 0
        for i in range(len(moved)):
            for j in range(i + 1, len(moved)):
                if cur[moved[i]] > cur[moved[j]]:
                    inv += 1
        c += 3 * inv
        return (c, why) if detail else c

    rnd = random.Random(11)
    best = None
    for restart in range(12):
        seq = free[:]
        if restart:
            rnd.shuffle(seq)
        cc = cost(seq)
        T = 40.0
        for it in range(25000):
            i, j = rnd.randrange(len(seq)), rnd.randrange(len(seq))
            if i == j:
                continue
            seq[i], seq[j] = seq[j], seq[i]
            nc = cost(seq)
            if nc <= cc or rnd.random() < 2.718281828 ** ((cc - nc) / T):
                cc = nc
            else:
                seq[i], seq[j] = seq[j], seq[i]
            T = max(0.3, T * 0.9996)
        if best is None or cc < best[0]:
            best = (cc, seq[:])
    c, why = cost(best[1], True)
    at = layout(best[1])
    print('levels %d, positions %d-%d, cost %d, hard breaks: %s' % (len(lv), FIRST, last, c, ', '.join(why) or 'none'))
    if dropped:
        print('FIXED dropped (no file / past the end): ' + ', '.join('%d L%d' % d for d in dropped))

    def tags(s):
        t = []
        if lv[s].get('boss'):
            t.append('Siêu khó')
        elif lv[s].get('hard'):
            t.append('Khó')
        if lv[s].get('tier') == 'R':
            t.append('rest')
        if s in YARD:
            t.append('yard')
        return t

    for p, s in zip(POS, at):
        slot = 'SK' if p % 10 == 0 else 'K' if p % 10 in (4, 7) else 'rest' if p % 10 == 9 else ''
        print('%3d %-4s L%-3d %-18s %-22s %-16s %s' % (p, slot, s, lv[s].get('name', ''), ','.join(tags(s) + sorted(grp[s])),
              ('was %d' % cur[s]) if s in cur else 'new', lv[s].get('ftip', '')))
    print()
    for p, s in zip(POS, at):
        t = tags(s)
        print('            %d,%s// %d L%d %s%s' % (s, ' ' * (7 - len(str(s))), p, s, lv[s].get('name', ''),
              (' (%s)' % ', '.join(t)) if t else ''))


if __name__ == '__main__':
    main()
