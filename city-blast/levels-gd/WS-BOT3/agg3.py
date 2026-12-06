import json, glob, statistics as st, collections, sys
rows = [json.loads(l) for f in glob.glob(sys.argv[1] + '/t3-w*.jsonl') for l in open(f)]
per = collections.defaultdict(dict)
for r in rows: per[r['lv']][r['prof']] = r
out = {}
for lv, P in sorted(per.items()):
    o = {'name': next(iter(P.values()))['name']}
    allA = []
    for prof in ['casual', 'medium', 'expert']:
        r = P.get(prof)
        if not r: continue
        a = [x for x in r['atts'] if 'pct' in x]
        allA += a
        w = [i for i, x in enumerate(a) if x['win']]
        o[prof] = {'att': (w[0] + 1) if w else None, 'n': len(a), 'win': bool(w),
                   'pcts': [x['pct'] for x in a], 'used': [x['used'] for x in a], 'B': a[0]['B'] if a else None,
                   'why': [x.get('res', '') for x in a]}
    o['B'] = next((v['B'] for k, v in o.items() if isinstance(v, dict) and v.get('B')), None)
    wins = [x for x in allA if x['win']]
    used = [x['used'] for x in wins]
    o['tntMode'] = collections.Counter(used).most_common(1)[0][0] if used else None
    o['tntMed'] = st.median(used) if used else None
    o['tntMax'] = max(used) if used else None
    p = [x['pct'] for x in allA]
    o['tries'] = len(allA); o['wins'] = len(wins)
    o['bins'] = {'<50': sum(1 for x in allA if x['pct'] < 50 and not x['win']),
                 '50-69': sum(1 for x in allA if 50 <= x['pct'] < 70 and not x['win']),
                 'nearLoss70-84': sum(1 for x in allA if 70 <= x['pct'] < 85 and not x['win']),
                 'lostBlue85+': sum(1 for x in allA if x['pct'] >= 85 and not x['win']),
                 'nearWin85-90': sum(1 for x in wins if x['pct'] <= 90),
                 'win91+': sum(1 for x in wins if x['pct'] > 90)}
    o['pctMed'] = st.median(p) if p else None
    out[lv] = o
json.dump(out, open(sys.argv[1] + '/ws/bots3.json', 'w'), indent=1)
for lv, o in out.items():
    s = ' '.join(f"{k[0]}:{(str(o[k]['att']) if o[k]['win'] else 'X')}" for k in ['casual', 'medium', 'expert'] if k in o)
    print(lv, o['name'][:16].ljust(16), o['B'], s, 'tnt', o['tntMode'], o['tntMax'], o['bins'])
