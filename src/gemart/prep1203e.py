#!/usr/bin/env python3
"""City Blast! FIX-1203e asset prep (Agents-Game 03/12/2026, Khai: "test build with the new Gemini art").

    python3 -I src/gemart/prep1203e.py <gemini-b1 dir> <gemini-b2 dir> [out dir, default src/gemart/assets-1203e]

Sources: Drive folder 1SJx4l6eqHlkWqbUr9NiDi5HdSjEg0TQG (<ID>.png = v1 / batch 1, <ID>_v2.png = v2 / batch 2), review status in the
Sheet 1LPu7kW3TzpdAdGxteKXN3GWb_Tp-j-VW_AIG4lnC-yM tab TASKS. Each dir holds <ID>.png raws and cut/<ID>.png (magenta keyed).
Per ID the newest version that passed review: the b2 cut if there is one, else the b1 cut; IDs whose newest version is still
"to fix" use the best existing version (FIX below). Raws without a cut are keyed here (prep.py's tolerant magenta key).
  * every cut: alpha < 0.04 cleared, magenta spill (min(R, B) > G) pulled down, auto-cropped, resized to what the game draws
  * full frames (T*, H01, H02): the Gemini sparkle in the bottom-right corner is cloned out (best-matching ring elsewhere)
  * textures: slow light flattened, wrap seams cross-faded (prep.py's seamless), 512 px; ground tiles 2:3 (the lot / lawn shaders)
Writes <out>/<name>.webp + assets.json ({name: {w, h, bytes, id, src}})."""
import json, os, sys
import numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage

B1, B2 = sys.argv[1], sys.argv[2]
OUT = sys.argv[3] if len(sys.argv) > 3 else os.path.join(os.path.dirname(os.path.abspath(__file__)), 'assets-1203e')
os.makedirs(OUT, exist_ok=True)
META = {}
# "to fix" IDs: which version is used (v1 = b1, v2 = b2), cut here or from the ready cut
FIX = {'U15': ('b2', 'raw'), 'I01': ('b1', 'raw'), 'I07': ('b2', 'raw'), 'I11': ('b1', 'cut'), 'I14': ('b1', 'cut'),
       'H02': ('b1', 'raw'), 'H05': ('b1', 'raw'), 'H07': ('b1', 'cut'), 'H09': ('b1', 'raw')}


def f32(im):
    return np.asarray(im).astype(np.float32) / 255.0


def to_img(a):
    return Image.fromarray((np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGBA' if a.shape[2] == 4 else 'RGB')


def key_rgba(a):
    """prep.py's magenta key: key colour from the border, alpha from min(R, B) - G, un-mix, de-spill."""
    border = np.concatenate([a[:8].reshape(-1, 3), a[-8:].reshape(-1, 3), a[:, :8].reshape(-1, 3), a[:, -8:].reshape(-1, 3)])
    bm = np.minimum(border[:, 0], border[:, 2]) - border[:, 1]
    K = np.median(border[bm > 0.5], axis=0) if (bm > 0.5).sum() > 50 else np.array([1.0, 0.0, 1.0], np.float32)
    mk = min(K[0], K[2]) - K[1]
    m = np.minimum(a[..., 0], a[..., 2]) - a[..., 1]
    alpha = 1.0 - np.clip((m - 0.06 * mk) / (0.84 * mk), 0.0, 1.0)
    alpha = np.where(alpha < 0.03, 0.0, np.where(alpha > 0.97, 1.0, alpha))
    ae = np.maximum(alpha, 1e-3)[..., None]
    F = np.clip((a - (1.0 - ae) * K[None, None, :]) / ae, 0, 1)
    return np.dstack([F, alpha])


def clean(r, sparkle=True):
    """alpha floor, de-spill, drop islands (sparkle and specks) that are not part of the object."""
    r = r.copy()
    al = r[..., 3]
    al[al < 0.04] = 0
    F = r[..., :3]
    ex = np.maximum(np.minimum(F[..., 0], F[..., 2]) - F[..., 1], 0.0)
    pull = np.clip(0.6 + 0.4 * (1.0 - al), 0, 1) * ex
    F[..., 0] -= pull; F[..., 2] -= pull
    lab, n = ndimage.label(al > 0.15)
    if n > 1:
        sizes = ndimage.sum(np.ones_like(al), lab, range(1, n + 1))
        big = sizes.max()
        for i, s in enumerate(sizes):
            if s < 0.02 * big:
                al[ndimage.binary_dilation(lab == i + 1, iterations=3)] = 0
    r[..., 3] = al
    r[..., :3] = np.clip(F, 0, 1)
    return r


def crop(r, pad=4):
    al = r[..., 3] > 0.12
    ys, xs = np.where(al.sum(axis=1) > 2)[0], np.where(al.sum(axis=0) > 2)[0]
    y0, y1 = max(0, ys.min() - pad), min(r.shape[0], ys.max() + 1 + pad)
    x0, x1 = max(0, xs.min() - pad), min(r.shape[1], xs.max() + 1 + pad)
    return r[y0:y1, x0:x1]


def src_of(i):
    """(array, from) for an ID: b2 cut > b1 cut, or the FIX choice."""
    if i in FIX:
        b, kind = FIX[i]
        d = B2 if b == 'b2' else B1
        if kind == 'cut':
            return f32(Image.open(os.path.join(d, 'cut', i + '.png')).convert('RGBA')), b + ' cut (to fix: v' + b[1] + ')'
        return key_rgba(f32(Image.open(os.path.join(d, i + '.png')).convert('RGB'))), b + ' raw keyed (to fix: v' + b[1] + ')'
    for b, d in (('b2', B2), ('b1', B1)):
        f = os.path.join(d, 'cut', i + '.png')
        if os.path.exists(f):
            return f32(Image.open(f).convert('RGBA')), b + ' cut'
    raise SystemExit('no cut for ' + i)


def raw_of(i, b):
    return f32(Image.open(os.path.join(B2 if b == 'b2' else B1, i + '.png')).convert('RGB'))


def save(name, im, i, frm, w=None, h=None, q=84, fit=None):
    if fit:   # fit inside a square of fit px, centred
        s = fit / max(im.width, im.height)
        im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
        sq = Image.new('RGBA', (fit, fit), (0, 0, 0, 0)); sq.paste(im, ((fit - im.width) // 2, (fit - im.height) // 2)); im = sq
    elif w and h:
        im = im.resize((w, h), Image.LANCZOS)
    elif w:
        im = im.resize((w, max(1, round(im.height * w / im.width))), Image.LANCZOS)
    elif h:
        im = im.resize((max(1, round(im.width * h / im.height)), h), Image.LANCZOS)
    if im.mode == 'RGBA':   # premultiplied-safe: fully clear pixels carry no colour
        a = np.asarray(im).copy(); a[a[..., 3] == 0, :3] = 0; im = Image.fromarray(a, 'RGBA')
    f = os.path.join(OUT, name + '.webp')
    im.save(f, 'WEBP', quality=q, method=6, alpha_quality=88)
    META[name] = {'w': im.width, 'h': im.height, 'bytes': os.path.getsize(f), 'id': i, 'src': frm}
    print('%-12s %-4s %4dx%-4d %6.1f KB  %s' % (name, i, im.width, im.height, META[name]['bytes'] / 1024, frm))


def cut(i, pad=4):
    a, frm = src_of(i)
    return to_img(crop(clean(a), pad)), frm


def desparkle(a):
    """clone out the Gemini sparkle (bottom-right, ~120 px in from both edges on a ~1k image): copy the patch whose ring
    (the area around the sparkle) best matches, feathered in."""
    h, w, _ = a.shape
    k = min(h, w) / 1024.0
    cx, cy, R, ring = int(w - 122 * max(k, 0.75)), int(h - 122 * max(k, 0.75)), 34, 58
    y0, y1, x0, x1 = cy - ring, cy + ring, cx - ring, cx + ring
    tgt = a[y0:y1, x0:x1]
    yy, xx = np.mgrid[y0:y1, x0:x1]
    d = np.sqrt((yy - cy) ** 2 + (xx - cx) ** 2)
    rm = (d > R + 6)[..., None]
    best, bo = 1e9, None
    for oy in range(-min(y0, 380), 1, 6):
        for ox in range(-min(x0, 420), 1, 6):
            if abs(ox) < 2 * ring and abs(oy) < 2 * ring:
                continue
            c = a[y0 + oy:y1 + oy, x0 + ox:x1 + ox]
            e = (((c - tgt) ** 2) * rm).sum()
            if e < best:
                best, bo = e, (oy, ox)
    oy, ox = bo
    src = a[y0 + oy:y1 + oy, x0 + ox:x1 + ox]
    m = np.clip((R + 14 - d) / 14.0, 0, 1)[..., None]
    a = a.copy(); a[y0:y1, x0:x1] = tgt * (1 - m) + src * m
    return a


def seamless(a, band=0.05, flat=True):
    if flat:
        im = to_img(a)
        lo = f32(im.resize((8, 8), Image.BILINEAR).resize((a.shape[1], a.shape[0]), Image.BICUBIC))
        mean = a.reshape(-1, 3).mean(axis=0)
        a = np.clip(a * (mean[None, None, :] / np.maximum(lo, 0.05)) * 0.6 + a * 0.4, 0, 1)
    h, w, _ = a.shape
    a = a.copy()
    bw = max(2, int(w * band))
    for i in range(bw):
        t = 0.5 * (1.0 - i / bw)
        L, R = a[:, i].copy(), a[:, w - 1 - i].copy()
        a[:, i] = (1 - t) * L + t * R; a[:, w - 1 - i] = (1 - t) * R + t * L
    bh = max(2, int(h * band))
    for i in range(bh):
        t = 0.5 * (1.0 - i / bh)
        T, B = a[i].copy(), a[h - 1 - i].copy()
        a[i] = (1 - t) * T + t * B; a[h - 1 - i] = (1 - t) * B + t * T
    return a


# ---- 1. UI kit (9-slice pills: cropped to the alpha box, the caps are half the height)
for i, n, w in [('U01', 'btn-green', 384), ('U02', 'btn-green-press', 384), ('U03', 'btn-green-off', 384), ('U04', 'btn-blue', 384),
                ('U05', 'btn-cream', 384), ('U07', 'tog-on', 128), ('U08', 'tog-off', 128), ('U09', 'bar-track', 384), ('U10', 'bar-fill', 384),
                ('U11', 'panel', 384), ('U12', 'ribbon', 384), ('U13', 'pill-coin', 320), ('U14', 'pill-level', 320), ('U15', 'tabbar', 768),
                ('U16', 'tab-on', 256), ('U17', 'bubble', 320)]:
    im, frm = cut(i, 2)
    save(n, im, i, frm, w=w)
im, frm = cut('U06', 2); save('btn-round', im, 'U06', frm, fit=160)
# ---- 2. icons
for i, n, s in [('I01', 'ic-tnt', 192), ('I02', 'ic-coin', 128), ('I03', 'ic-ball', 192), ('I04', 'ic-net', 192), ('I05', 'ic-sky', 192),
                ('I06', 'ic-lock', 128), ('I07', 'ic-gear', 128), ('I08', 'ic-back', 128), ('I09', 'ic-close', 128), ('I10', 'tab-home', 160),
                ('I11', 'tab-map', 160), ('I12', 'tab-upg', 160), ('I13', 'ic-hand', 192), ('I14', 'ic-star', 128)]:
    im, frm = cut(i, 3)
    save(n, im, i, frm, fit=s)
# ---- 3. textures (T01-T07 on the member families, T09 / T10 on the lot / lawn; 2:3 like the game's own tiles)
for i, n, b, flat, size in [('T01', 'tx-glass', 'b1', False, (512, 512)), ('T02', 'tx-brick', 'b1', True, (512, 512)), ('T03', 'tx-concrete', 'b1', True, (512, 512)),
                            ('T04', 'tx-pier', 'b1', True, (512, 512)), ('T05', 'tx-steel', 'b1', True, (512, 512)), ('T06', 'tx-stone', 'b1', True, (512, 512)),
                            ('T07', 'tx-wood', 'b1', True, (512, 512)), ('T09', 'tx-dirt', 'b1', True, (320, 480)), ('T10', 'tx-grass', 'b1', True, (320, 480))]:
    a = desparkle(raw_of(i, b))
    if i == 'T09':   # the dirt blobs read as a pattern at lot scale: half the contrast
        a = a * 0.5 + a.reshape(-1, 3).mean(axis=0)[None, None, :] * 0.5
    save(n, to_img(seamless(a, 0.04, flat)).convert('RGB'), i, b + ' raw, sparkle cloned out', w=size[0], h=size[1], q=78)
# ---- 4. Home pieces
a = desparkle(raw_of('H01', 'b2')); save('hm-ground', to_img(a).convert('RGB'), 'H01', 'b2 raw, sparkle cloned out', w=720, q=74)
a = desparkle(raw_of('H02', 'b1')); save('hm-skyline', to_img(a).convert('RGB'), 'H02', 'b1 raw (to fix: v1), sparkle cloned out', w=1032, q=74)
for i, n, w in [('H03', 'hm-crane', 400), ('H04', 'hm-building', 320), ('H05', 'hm-fence', 480), ('H06', 'hm-pile', 200), ('H07', 'hm-shop', 260),
                ('H08', 'hm-cloud', 280), ('L14', 'hm-taxi', 220)]:
    im, frm = cut(i, 3)
    save(n, im, i, frm, w=w)
im, frm = cut('H09', 2); save('hm-avatar', im, 'H09', frm, fit=176)
# ---- 5. map nodes / tag
for i, n, s in [('L02', 'node-open', 160), ('L03', 'node-cur', 160), ('L04', 'node-lock', 160), ('L05', 'node-boss', 192)]:
    im, frm = cut(i, 3); save(n, im, i, frm, fit=s)
im, frm = cut('L06', 2); save('tag-hard', im, 'L06', frm, w=256)

with open(os.path.join(OUT, 'assets.json'), 'w') as f:
    json.dump(META, f, indent=1, sort_keys=True)
print('total %.1f KB in %d files -> %s' % (sum(v['bytes'] for v in META.values()) / 1024, len(META), OUT))
