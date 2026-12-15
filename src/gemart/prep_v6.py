"""City Blast! v6 playful set (ws-art, 15/12/2026). Khai: the RSMON / shop art felt dusty and construction-like, so these
were redrawn by Gemini in the v6 toy / candy style (sheet rows *_v6). Keys the magenta background with the prep_v4
keyer, crops to the object and writes src/gemart/assets-m14/<name>.webp at 2x the size the skin shows it.
    python3 -I src/gemart/prep_v6.py <dir with NAME.png files>"""
import ast, os, sys
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = sys.argv[1]
OUT = os.path.join(HERE, 'assets-m14')
ns = {'__file__': os.path.join(HERE, 'prep_v4.py')}
tree = ast.parse(open(os.path.join(HERE, 'prep_v4.py')).read())
keep = [n for n in tree.body if isinstance(n, (ast.Import, ast.ImportFrom, ast.FunctionDef))]
pre = ast.parse("HERE=%r\nSRC=%r\nOUT=%r\n" % (HERE, SRC, OUT)).body
t2 = ast.parse(open(os.path.join(HERE, 'prep1203e.py')).read())
ns['ns'] = {}
exec(compile(ast.Module([n for n in t2.body if isinstance(n, (ast.Import, ast.ImportFrom, ast.FunctionDef))], []), 'prep1203e', 'exec'), ns['ns'])
exec(compile(ast.Module(pre + keep, []), 'prep_v4', 'exec'), ns)
key = ns['key']
# name -> longest side in px (about 2x what the skin draws)
SIZE = {'M-CHEST': 256, 'M-CRATE': 256, 'M-RESCUE': 256, 'M-RALLY': 256, 'M-COINPILE': 440,
        'S-COIN1': 300, 'S-COIN2': 300, 'S-COIN3': 300, 'S-COIN4': 320, 'S-COIN5': 340, 'S-NOADS': 256, 'S-STARTER': 440}
for n, side in SIZE.items():
    if not os.path.exists(os.path.join(SRC, n + '.png')): print('skip ' + n); continue
    im = key(n)
    if not isinstance(im, Image.Image): im = Image.fromarray((np.clip(im, 0, 1) * 255).astype(np.uint8), 'RGBA')
    bb = im.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox(); im = im.crop(bb)
    s = side / max(im.size); im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    im.save(os.path.join(OUT, n + '.webp'), 'WEBP', quality=90, method=6)
    print('ok   %-11s %dx%d' % (n, im.width, im.height))
