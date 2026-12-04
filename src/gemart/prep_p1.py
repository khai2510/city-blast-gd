#!/usr/bin/env python3
"""City Blast! art p1 prep (ws-art, 04/12/2026: the bright "playful toy" Gemini set, Save as <ID>_p1.png).

    python3 -I src/gemart/prep_p1.py <dir with <ID>_p1.png> [out dir, default src/gemart/assets-p1]

Reuses prep1203e.py unchanged: makes a work dir with <ID>.png raws and cut/<ID>.png (prep1203e's magenta key + clean),
then runs prep1203e.py on it (B1 = B2 = the work dir), so every size, crop, seam and sparkle rule is the same as the
03/12 test and the game reads the result through FX3E_ASSETS=<out> (main/fx1203e-patch.js)."""
import ast, os, subprocess, sys, tempfile
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = sys.argv[1]
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'assets-p1')
# load only the helper functions of prep1203e (its top level runs the whole prep)
tree = ast.parse(open(os.path.join(HERE, 'prep1203e.py')).read())
ns = {}
exec(compile(ast.Module([n for n in tree.body if isinstance(n, (ast.Import, ast.ImportFrom, ast.FunctionDef))], []), 'prep1203e', 'exec'), ns)
W = tempfile.mkdtemp(prefix='p1-'); os.makedirs(os.path.join(W, 'cut'))
for f in sorted(os.listdir(SRC)):
    if not f.endswith('_p1.png'): continue
    i = f[:-7]
    im = Image.open(os.path.join(SRC, f)).convert('RGB'); im.save(os.path.join(W, i + '.png'))
    if i[0] in 'UILHF' and i not in ('H01', 'H02', 'L01'):
        Image.fromarray((np.clip(ns['key_rgba'](np.asarray(im).astype(np.float32) / 255.0), 0, 1) * 255 + .5).astype(np.uint8), 'RGBA').save(os.path.join(W, 'cut', i + '.png'))
os.makedirs(OUT, exist_ok=True)
sys.exit(subprocess.call([sys.executable, '-I', os.path.join(HERE, 'prep1203e.py'), W, W, OUT]))
