#!/usr/bin/env python3
"""Art WS 04/12 QA fixes on the P1 set, run after prep_p1.py (python3 -I src/gemart/fix_p1.py [dir, default assets-p1]).
  #11 panel: the Gemini sparkle left in the bottom-right corner of the frame -> replaced by the mirrored bottom-left corner
  #12 tog-off: the pink / red track read as an error -> neutral warm grey (the knob stays white)
Rewrites the files in place and updates assets.json sizes."""
import json, os, sys
import numpy as np
from PIL import Image, ImageOps
D = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), 'assets-p1')
meta = json.load(open(os.path.join(D, 'assets.json')))
def save(n, im, note):
    f = os.path.join(D, n + '.webp'); im.save(f, 'WEBP', quality=84, method=6, alpha_quality=88)
    meta[n]['bytes'] = os.path.getsize(f); meta[n]['src'] = meta[n]['src'].split(' +')[0] + ' + ' + note
im = Image.open(os.path.join(D, 'panel.webp')).convert('RGBA'); w, h = im.size; s = int(w * 0.3)
corner = ImageOps.mirror(im.crop((0, h - s, s, h)))
yy, xx = np.mgrid[0:s, 0:s]; m = np.clip(np.minimum(xx, yy) / (s * 0.35), 0, 1)   # feathered toward the panel's inside edges
im.paste(corner, (w - s, h - s), Image.fromarray((m * 255).astype(np.uint8), 'L')); save('panel', im, 'fix_p1 sparkle')
im = Image.open(os.path.join(D, 'tog-off.webp')).convert('RGBA'); a = np.asarray(im).astype(np.float32)
g = (a[..., 0] * .3 + a[..., 1] * .59 + a[..., 2] * .11)[..., None]
grey = np.concatenate([g * 1.02, g * 1.0, g * 0.96], axis=2)
a[..., :3] = np.clip(grey * 0.9 + a[..., :3] * 0.1, 0, 255)
save('tog-off', Image.fromarray(a.astype(np.uint8), 'RGBA'), 'fix_p1 grey')
json.dump(meta, open(os.path.join(D, 'assets.json'), 'w'), indent=1, sort_keys=True)
print('ok fix_p1: panel sparkle, tog-off grey ->', D)
