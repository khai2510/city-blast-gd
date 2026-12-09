#!/usr/bin/env python3
"""City Blast! v4 picks (ws-art, 07/12/2026): Khai's choices on the art picker page, the matte "real material" Gemini set
(Save as <ID>_v4.png). Overwrites only the picked sprites in assets-p1 (the game reads assets-p1 through FX3E_ASSETS).

    python3 -I src/gemart/prep_v4.py <dir with <ID>.png v4 raws> [assets dir, default src/gemart/assets-p1]

Same magenta key as prep1203e.py (key_rgba); the Gemini sparkle is removed as an island in the bottom-right corner only
(speed lines and other small parts of the object stay). Also writes the two non-Gemini picks:
  ic-close  = the game's original white X glyph (Khai: "bản gốc"), drawn as a sprite for the round button
  ic-net    = the 26/11 net (src/gemart/assets/ic-net.webp, Khai: "bản thử 26/11")"""
import ast, json, os, shutil, sys
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = sys.argv[1]
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'assets-p1')
tree = ast.parse(open(os.path.join(HERE, 'prep1203e.py')).read())
ns = {}
exec(compile(ast.Module([n for n in tree.body if isinstance(n, (ast.Import, ast.ImportFrom, ast.FunctionDef))], []), 'prep1203e', 'exec'), ns)
META = json.load(open(os.path.join(OUT, 'assets.json')))
# name: (ID, size mode, size) -- sizes match the P1 sprite each one replaces; new names get their own
PICK = {'ic-sky': ('I05', 'fit', 192), 'ic-gear': ('I07', 'fit', 128), 'ic-back': ('I08', 'fit', 128), 'ic-hand': ('I13', 'fit', 192),
        'tab-on': ('U16', 'w', 256), 'btn-blast': ('U18', 'w', 384),
        'card-brick': ('C-BRICK', 'fit', 256), 'card-concrete': ('C-CONC', 'fit', 256), 'card-steel': ('C-STEEL', 'fit', 256)}
CARD_PAD = 0.06   # card art: the object fills 88% of the 256 square, like the cards' own renders


def key(i):
    a = np.asarray(Image.open(os.path.join(SRC, i + '.png')).convert('RGB')).astype(np.float32) / 255.0
    r = ns['key_rgba'](a)
    h, w = r.shape[:2]
    al = r[..., 3]; al[al < 0.04] = 0
    F = r[..., :3]; ex = np.maximum(np.minimum(F[..., 0], F[..., 2]) - F[..., 1], 0.0)
    pull = np.clip(0.6 + 0.4 * (1.0 - al), 0, 1) * ex; F[..., 0] -= pull; F[..., 2] -= pull
    lab, n = ndimage.label(al > 0.15)
    for k in range(1, n + 1):   # sparkle: a small island wholly inside the bottom-right corner
        ys, xs = np.where(lab == k)
        if xs.min() > 0.80 * w and ys.min() > 0.76 * h and len(xs) < 0.004 * w * h:
            al[ndimage.binary_dilation(lab == k, iterations=4)] = 0
    r[..., 3] = al; r[..., :3] = np.clip(F, 0, 1)
    return Image.fromarray((np.clip(ns['crop'](r, 4), 0, 1) * 255 + .5).astype(np.uint8), 'RGBA')


def save(name, im, i, frm):
    f = os.path.join(OUT, name + '.webp')
    a = np.asarray(im).copy(); a[a[..., 3] == 0, :3] = 0; im = Image.fromarray(a, 'RGBA')
    im.save(f, 'WEBP', quality=86, method=6, alpha_quality=90)
    META[name] = {'w': im.width, 'h': im.height, 'bytes': os.path.getsize(f), 'id': i, 'src': frm}
    print('%-13s %-7s %4dx%-4d %6.1f KB  %s' % (name, i, im.width, im.height, META[name]['bytes'] / 1024, frm))


for name, (i, mode, s) in PICK.items():
    im = key(i)
    if mode == 'fit':
        inner = round(s * (1 - 2 * CARD_PAD)) if name.startswith('card-') else s
        k = inner / max(im.size); im = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
        sq = Image.new('RGBA', (s, s), (0, 0, 0, 0)); sq.paste(im, ((s - im.width) // 2, (s - im.height) // 2)); im = sq
    else:
        im = im.resize((s, max(1, round(im.height * s / im.width))), Image.LANCZOS)
    save(name, im, i, 'v4 raw keyed (pick 07/12)')
# ic-close: the game's original glyph (32-unit svg: M9 9L23 23M23 9L9 23, stroke 3, round caps, white), as a 128 sprite
S, k = 128, 128 / 18.0   # the 14-unit cross plus its stroke fills the sprite
im = Image.new('RGBA', (S * 4, S * 4), (0, 0, 0, 0)); d = ImageDraw.Draw(im); K = k * 4
p = lambda x, y: ((x - 7) * K, (y - 7) * K)
for (a, b) in (((9, 9), (23, 23)), ((23, 9), (9, 23))):
    d.line([p(*a), p(*b)], fill=(255, 255, 255, 255), width=round(3 * K))
    for c in (a, b):
        x, y = p(*c); rr = 1.5 * K; d.ellipse([x - rr, y - rr, x + rr, y + rr], fill=(255, 255, 255, 255))
save('ic-close', im.resize((S, S), Image.LANCZOS), 'I09', 'original game glyph (pick 07/12)')
shutil.copyfile(os.path.join(HERE, 'assets', 'ic-net.webp'), os.path.join(OUT, 'ic-net.webp'))
im = Image.open(os.path.join(OUT, 'ic-net.webp'))
META['ic-net'] = {'w': im.width, 'h': im.height, 'bytes': os.path.getsize(os.path.join(OUT, 'ic-net.webp')), 'id': 'I04', 'src': '26/11 set (pick 07/12)'}
print('ic-net        26/11 set copied')
json.dump(META, open(os.path.join(OUT, 'assets.json'), 'w'), indent=1, sort_keys=True)
