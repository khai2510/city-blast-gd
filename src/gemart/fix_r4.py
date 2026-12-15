#!/usr/bin/env python3
"""Art WS 08/12 r4: card frame by difficulty (python3 -I src/gemart/fix_r4.py [dir, default assets-p1]).
The P1 panel (navy-blue rim, cream face) with its blue rim moved to the Hard purple (hue 272) or the Boss orange (hue 30),
same tokens as fix_r2.py (UI-STANDARDS §4). The cream face keeps its colour. Writes panel-hard / panel-boss
(used by main/ui1204-patch.js through __P1:name__, not listed in assets.json)."""
import colorsys, os, sys
from PIL import Image
D = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), 'assets-p1')
for tag, hue, sk, vk in (('hard', 272, 0.95, 1.12), ('boss', 26, 1.1, 1.9)):
    im = Image.open(os.path.join(D, 'panel.webp')).convert('RGBA'); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, al = px[x, y]; h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            if s > 0.15 and 190 <= h * 360 <= 265:
                k = vk if v > 0.42 else 1 + (vk - 1) * 0.35  # keep the dark outline dark
                nr, ng, nb = colorsys.hsv_to_rgb(hue / 360, min(s * sk, 1), min(v * k, 1)); px[x, y] = (round(nr * 255), round(ng * 255), round(nb * 255), al)
    im.save(os.path.join(D, 'panel-%s.webp' % tag), quality=92)
print('ok fix_r4: panel-hard, panel-boss ->', D)
