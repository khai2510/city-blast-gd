#!/usr/bin/env python3
"""Art WS QA 08/12 r2: Home PLAY on Hard / Boss levels (python3 -I src/gemart/fix_r2.py [dir, default assets-p1]).
The P1 3-piece green PLAY (btn-green-l/m/r from fix_p1.py) with its green pixels moved to the Hard purple (hue 272, UI-STANDARDS §4)
or the Boss orange (hue 30, a bit more saturated and lighter: the Boss token #FFB640 -> #FB8C18); the gold rim and the navy outline keep their colour. Writes btn-hard-* and btn-boss-* (used by
main/ui1204-patch.js through __P1:name__, not listed in assets.json)."""
import colorsys, os, sys
from PIL import Image
D = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), 'assets-p1')
for tag, hue, sk, vk in (('hard', 272, 0.9, 1.0), ('boss', 30, 1.25, 1.12)):
    for part in 'lmr':
        im = Image.open(os.path.join(D, 'btn-green-%s.webp' % part)).convert('RGBA'); px = im.load()
        for y in range(im.height):
            for x in range(im.width):
                r, g, b, al = px[x, y]; h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
                if s > 0.2 and 70 <= h * 360 <= 170:
                    nr, ng, nb = colorsys.hsv_to_rgb(hue / 360, min(s * sk, 1), min(v * vk, 1)); px[x, y] = (round(nr * 255), round(ng * 255), round(nb * 255), al)
        im.save(os.path.join(D, 'btn-%s-%s.webp' % (tag, part)), quality=92)
print('ok fix_r2: btn-hard-*, btn-boss-* ->', D)
