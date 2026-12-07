# Regression snapshot diff (Art WS process 05/12): base/<dev>-rel-<name>.png vs after/<dev>-rel2-<name>.png
# prints every screen with changed pixels, the changed % and the bounding boxes of changed blobs (CSS px), and writes diff/<name>.png
import sys, glob, os
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
B, A, D = sys.argv[1], sys.argv[2], sys.argv[3]; os.makedirs(D, exist_ok=True)
rows = []
for fb in sorted(glob.glob(B + '/*-rel-*.png')):
    n = os.path.basename(fb).replace('-rel-', '-rel2-'); fa = os.path.join(A, n)
    if not os.path.exists(fa): rows.append((os.path.basename(fb), 'MISSING after', [])); continue
    a = np.array(Image.open(fb).convert('RGB')).astype(int); b = np.array(Image.open(fa).convert('RGB')).astype(int)
    if a.shape != b.shape: rows.append((n, 'SIZE', [])); continue
    m = np.abs(a - b).sum(2) > 40
    m = ndimage.binary_opening(m, iterations=1)
    lab, k = ndimage.label(ndimage.binary_dilation(m, iterations=6))
    boxes = [s for s in ndimage.find_objects(lab) if (s[0].stop - s[0].start) * (s[1].stop - s[1].start) > 200]
    pct = 100 * m.mean()
    if boxes:
        im = Image.open(fa).convert('RGB'); d = ImageDraw.Draw(im)
        for s in boxes: d.rectangle([s[1].start, s[0].start, s[1].stop, s[0].stop], outline=(255, 0, 255), width=4)
        im.save(os.path.join(D, n))
    rows.append((n, '%.2f%%' % pct, [(s[1].start // 2, s[0].start // 2, (s[1].stop - s[1].start) // 2, (s[0].stop - s[0].start) // 2) for s in boxes][:6]))
for r in rows: print(r[0].ljust(34), r[1].rjust(8), r[2] if r[2] else '')
