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
# #15 (QA r1/r2) Hard picker ribbon: the P1 ribbon with its warm (orange) pixels moved to purple hue 272; the navy outline stays navy
import colorsys
rb = Image.open(os.path.join(D, 'ribbon.webp')).convert('RGBA'); px = rb.load()
for y in range(rb.height):
    for x in range(rb.width):
        r, g, b, al = px[x, y]; h, sat, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
        if sat > 0.25 and (h * 360 < 55 or h * 360 > 330):
            nr, ng, nb = colorsys.hsv_to_rgb(272 / 360, min(sat * 0.85, 1), v); px[x, y] = (round(nr * 255), round(ng * 255), round(nb * 255), al)
rb.save(os.path.join(D, 'ribbon-hard.webp'), quality=90)   # used by main/ui1204-patch.js, not listed in assets.json
# seams (QA r1-r4 #8 #9 #27): the 3-slice border-image leaves a 1 px antialias gap; cut caps + a middle column so CSS can lay them as
# 3 background layers that overlap by a few px (used by main/ui1204-patch.js, not listed in assets.json)
for n in ['btn-green', 'pill-coin']:
    im = Image.open(os.path.join(D, n + '.webp')).convert('RGBA'); c = round(im.height / 2)
    im.crop((0, 0, c, im.height)).save(os.path.join(D, n + '-l.webp'), quality=92)
    im.crop((im.width - c, 0, im.width, im.height)).save(os.path.join(D, n + '-r.webp'), quality=92)
    # middle: a 64 px blend from the column next to the left cap to the column next to the right cap, so both joins match in tone
    A = np.array(im).astype(float); L, R = A[:, c:c + 1], A[:, im.width - c - 1:im.width - c]; t = np.linspace(0, 1, 64)[None, :, None]
    Image.fromarray(np.clip(L * (1 - t) + R * t, 0, 255).round().astype(np.uint8), 'RGBA').save(os.path.join(D, n + '-m.webp'), quality=92)
# Map passed Hard node (QA 07/12 r2): node-open with its blue moved to purple (a filter on the whole node also tinted its rubble / flags)
nd = Image.open(os.path.join(D, 'node-open.webp')).convert('RGBA'); px = nd.load()
for y in range(nd.height):
    for x in range(nd.width):
        r, g, b, al = px[x, y]; h, sat, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
        if sat > 0.25 and 185 <= h * 360 <= 250:
            nr, ng, nb = colorsys.hsv_to_rgb(((h * 360 - 210) + 278) / 360 % 1, min(sat * 0.95, 1), v); px[x, y] = (round(nr * 255), round(ng * 255), round(nb * 255), al)
nd.save(os.path.join(D, 'node-open-hard.webp'), quality=92)   # used by main/ui1204-patch.js
json.dump(meta, open(os.path.join(D, 'assets.json'), 'w'), indent=1, sort_keys=True)
print('ok fix_p1: panel sparkle, tog-off grey ->', D)
