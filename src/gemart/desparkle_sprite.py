# Remove the Gemini 4-point sparkle mark left on cut-out sprites (QA Lead 06/12: hm-avatar, bottom-right, over the sleeve).
#   python3 gemart/desparkle_sprite.py <file.webp> x0 y0 x1 y1     (box around the mark, sprite pixels)
# In the box: faint stray pixels in the transparent area (not touching the solid art) -> alpha 0;
# pixels brighter than their blurred neighbourhood on the art -> filled from the surrounding art (iterative diffusion).
import sys
import numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage
f, x0, y0, x1, y1 = sys.argv[1], *map(int, sys.argv[2:6])
im = np.array(Image.open(f).convert('RGBA')).astype(float)
a = im[..., 3]; box = np.zeros(a.shape, bool); box[y0:y1, x0:x1] = True
solid = ndimage.binary_dilation(a > 230, iterations=2)
stray = box & (a > 0) & ~solid
im[stray, 3] = 0
L = im[..., :3].mean(2); bl = ndimage.gaussian_filter(L, 3)
hot = box & (a > 230) & (L - bl > 8)
hot = ndimage.binary_dilation(hot, iterations=1) & box & (a > 200)
for _ in range(60):   # diffuse the neighbours' colour into the hot pixels
    for c in range(3):
        ch = im[..., c]; avg = ndimage.uniform_filter(np.where(hot, 0, ch), 3) / np.maximum(ndimage.uniform_filter((~hot).astype(float), 3), 1e-3)
        ch[hot] = avg[hot]
    hot_next = hot & False
Image.fromarray(np.clip(im, 0, 255).round().astype(np.uint8), 'RGBA').save(f, quality=92)
print('ok', f, 'stray', int(stray.sum()), 'hot', int(hot.sum()))
