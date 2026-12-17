#!/usr/bin/env python3
"""U-22: static table of the 36 Unity levels (Resources/Levels/L*.json), the baseline for the sweep report.

Prints a markdown table: slot, name, tier, target, keepMax, TNT (stock/start), waves, blocks, keep blocks,
links, rules, plan TNT count, web plan result (export time). No Unity needed.
Usage: python3 -I unity/tools/u22-levels.py [levels_dir] > /tmp/u22-levels.md
"""
import glob
import json
import os
import sys

here = os.path.dirname(os.path.abspath(__file__))
lvdir = sys.argv[1] if len(sys.argv) > 1 else os.path.join(here, '..', 'CityBlastU', 'Assets', 'Resources', 'Levels')


def web_res(d):
    w = d.get('web') or {}
    fin = w.get('final')
    res = w.get('result')
    if fin is None:
        return '-'
    s = '%.1f%%' % fin
    if isinstance(res, dict):
        s += ' WIN' if res.get('ok') else ' lose'
        if res.get('waves') is not None:
            s += ' w%s' % res.get('waves')
    else:
        s += ' (w1, TNT left)'
    return s


print('| Lv | Tên | tier | target | keepMax | TNT stock/start | waves | blocks | keep | links | rules | plan TNT | web plan |')
print('|---|---|---|---|---|---|---|---|---|---|---|---|---|')
for f in sorted(glob.glob(os.path.join(lvdir, 'L*.json'))):
    with open(f) as fh:
        d = json.load(fh)
    blocks = d.get('blocks') or []
    keep = sum(1 for b in blocks if b.get('keep'))
    rules = d.get('rules') or {}
    rk = ','.join(k for k, v in rules.items() if v) or '-'
    stock = (d.get('stock') or {}).get('tnt', '-')
    print('| %s | %s | %s | %s | %s | %s/%s | %s | %d | %d | %d | %s | %d | %s |' % (
        d.get('slot'), d.get('name'), d.get('tier') or '-', d.get('target'), d.get('keepMax'),
        stock, d.get('tntStart', '-'), d.get('waves'), len(blocks), keep, len(d.get('links') or []),
        rk, len(d.get('plan') or []), web_res(d)))
