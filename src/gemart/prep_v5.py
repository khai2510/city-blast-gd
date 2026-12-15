#!/usr/bin/env python3
"""City Blast! v5 theme set (ws-art, 09/12/2026): the off-theme assets from src/gemart/THEME.md, redrawn by Gemini on
08/12 (Save as <ID>_v5.png). Overwrites only these sprites in assets-p1; approved art is not touched.

    python3 -I src/gemart/prep_v5.py <dir with <ID>.png v5 raws> [assets dir, default src/gemart/assets-p1]

Keying and the sparkle clean-up are prep_v4.py's (key / save, loaded without running that script). Sizes match the P1
sprites they replace. The Hard ribbon is made again from the new ribbon (same recolour as fix_p1.py: warm -> purple 272)."""
import ast, colorsys, json, os, sys
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = sys.argv[1]
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'assets-p1')
ns = {'__file__': os.path.join(HERE, 'prep_v4.py')}
tree = ast.parse(open(os.path.join(HERE, 'prep_v4.py')).read())
keep = [n for n in tree.body if isinstance(n, (ast.Import, ast.ImportFrom, ast.FunctionDef))]
pre = ast.parse("HERE=%r\nSRC=%r\nOUT=%r\n" % (HERE, SRC, OUT)).body
t2 = ast.parse(open(os.path.join(HERE, 'prep1203e.py')).read())
ns['ns'] = {}
exec(compile(ast.Module([n for n in t2.body if isinstance(n, (ast.Import, ast.ImportFrom, ast.FunctionDef))], []), 'prep1203e', 'exec'), ns['ns'])
exec(compile(ast.Module(pre + keep, []), 'prep_v4', 'exec'), ns)
ns['META'] = json.load(open(os.path.join(OUT, 'assets.json')))
key, save = ns['key'], ns['save']
PICK = {'btn-blue': ('U04', 'w', 384), 'ribbon': ('U12', 'w', 384), 'tog-on': ('U07', 'w', 128), 'tog-off': ('U08', 'w', 128),
        'ic-coin': ('I02', 'fit', 128), 'ic-star': ('I14', 'fit', 128), 'ic-tnt': ('I01', 'fit', 192), 'bubble': ('U17', 'w', 320),
        'ic-ball': ('I-BALL', 'fit', 192), 'tab-upg': ('I-UPG', 'fit', 160)}
def strip_outline(im):
    """Khai 09/12 "T ko thích viền navy": drop the dark navy ring that touches the outside (flood from the transparent
    edge through navy pixels only), then feather the new edge by 1 px. Navy lines inside the object stay."""
    from scipy import ndimage
    a = np.asarray(im).astype(np.float32) / 255.0; al = a[..., 3]
    mx = a[..., :3].max(-1); mn = a[..., :3].min(-1); b = a[..., 2]
    navy = (al > 0.02) & (mx < 0.5) & (b >= a[..., 0]) & (b >= a[..., 1] - 0.02) & ((mx - mn) > 0.08)
    out = al < 0.5
    grow = ndimage.binary_dilation(out, iterations=1) & navy
    ring = ndimage.binary_propagation(grow, mask=navy)
    al = np.where(ring, 0.0, al)
    soft = ndimage.uniform_filter(al, 3)
    al = np.minimum(al, np.maximum(soft, (al > 0.99) & (ndimage.minimum_filter(al, 3) > 0.99)))
    a[..., 3] = al
    return Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8), 'RGBA')


for name, (i, mode, s) in PICK.items():
    im = strip_outline(key(i))
    bb = im.getbbox(); im = im.crop(bb) if bb else im
    if mode == 'fit':
        k = s / max(im.size); im = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
        sq = Image.new('RGBA', (s, s), (0, 0, 0, 0)); sq.paste(im, ((s - im.width) // 2, (s - im.height) // 2)); im = sq
    else:
        im = im.resize((s, max(1, round(im.height * s / im.width))), Image.LANCZOS)
    save(name, im, i, 'v5 raw keyed (THEME 08/12)')
rb = Image.open(os.path.join(OUT, 'ribbon.webp')).convert('RGBA'); px = rb.load()
for y in range(rb.height):
    for x in range(rb.width):
        r, g, b, al = px[x, y]; h, sat, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
        if sat > 0.25 and (h * 360 < 55 or h * 360 > 330):
            nr, ng, nb = colorsys.hsv_to_rgb(272 / 360, min(sat * 0.85, 1), v); px[x, y] = (round(nr * 255), round(ng * 255), round(nb * 255), al)
rb.save(os.path.join(OUT, 'ribbon-hard.webp'), quality=90)
print('ribbon-hard   remade from the v5 ribbon')
json.dump(ns['META'], open(os.path.join(OUT, 'assets.json'), 'w'), indent=1, sort_keys=True)
