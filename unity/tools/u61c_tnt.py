#!/usr/bin/env python3
"""U-61c: the web's TNT picture (FD_IMG["tnt"], index.html) -> Unity PNGs. Pure python + macOS `sips` (webp -> png).

  Assets/Resources/Charges/tnt.png  the 3D charge billboard: the web sprite with main/look.js's white rim baked in
                                    (quad RIM_S = 1.14 x the picture, alpha dilated by RIM_R = 0.034 uv over 12 taps,
                                    smoothstep(0.2, 0.6); colour = mix(white, texel, smoothstep(0, 0.6, a)), a = max(a, rim)).
                                    Fully clear pixels are white so bilinear / mip edges fade to the white rim, not black.
  Assets/Resources/UI/ic-tnt.png    the HUD / card icon: the same picture (no rim, like the web chip --ul-ic-tnt),
                                    area-downscaled to fit 256 x 256 (4 px pad), centred.

usage: python3 unity/tools/u61c_tnt.py [index.html] [unity project dir]
"""
import base64, json, os, struct, subprocess, sys, tempfile, zlib

RIM_S, RIM_R, ICON = 1.14, 0.034, 256


def png_read(path):
    data = open(path, "rb").read()
    assert data[:8] == b"\x89PNG\r\n\x1a\n"
    pos, idat, w = 8, b"", 0
    while pos < len(data):
        ln, = struct.unpack(">I", data[pos:pos + 4]); typ = data[pos + 4:pos + 8]; body = data[pos + 8:pos + 8 + ln]; pos += 12 + ln
        if typ == b"IHDR":
            w, h, bd, ct, _, _, il = struct.unpack(">IIBBBBB", body)
            assert bd == 8 and ct in (2, 6) and il == 0, (bd, ct, il)
        elif typ == b"IDAT":
            idat += body
    bpp = 4 if ct == 6 else 3
    raw = zlib.decompress(idat); stride = w * bpp
    out = bytearray(h * stride); prev = bytearray(stride); i = 0
    for y in range(h):
        f = raw[i]; i += 1
        line = bytearray(raw[i:i + stride]); i += stride
        for x in range(stride):
            a = line[x - bpp] if x >= bpp else 0
            b = prev[x]; c = prev[x - bpp] if x >= bpp else 0
            if f == 1: line[x] = (line[x] + a) & 255
            elif f == 2: line[x] = (line[x] + b) & 255
            elif f == 3: line[x] = (line[x] + ((a + b) >> 1)) & 255
            elif f == 4:
                p = a + b - c; pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
                line[x] = (line[x] + (a if pa <= pb and pa <= pc else b if pb <= pc else c)) & 255
        out[y * stride:(y + 1) * stride] = line; prev = line
    px = []
    for k in range(w * h):
        o = k * bpp
        px.append((out[o] / 255.0, out[o + 1] / 255.0, out[o + 2] / 255.0, out[o + 3] / 255.0 if bpp == 4 else 1.0))
    return w, h, px


def png_write(path, w, h, px):
    raw = bytearray()
    for y in range(h):
        raw.append(0)
        for x in range(w):
            r, g, b, a = px[y * w + x]
            raw += bytes(max(0, min(255, int(round(v * 255)))) for v in (r, g, b, a))
    chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    open(path, "wb").write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0))
                           + chunk(b"IDAT", zlib.compress(bytes(raw), 9)) + chunk(b"IEND", b""))


def smooth(e0, e1, x):
    t = max(0.0, min(1.0, (x - e0) / (e1 - e0))); return t * t * (3 - 2 * t)


def sample(w, h, px, u, v):
    """bilinear, uv origin bottom-left like GL; outside [0,1] = clear (lkT)"""
    if u < 0 or v < 0 or u > 1 or v > 1: return (0.0, 0.0, 0.0, 0.0)
    fx = min(max(u * w - 0.5, 0.0), w - 1.0); fy = min(max((1 - v) * h - 0.5, 0.0), h - 1.0)
    x0, y0 = int(fx), int(fy); x1, y1 = min(x0 + 1, w - 1), min(y0 + 1, h - 1); tx, ty = fx - x0, fy - y0
    acc = [0.0, 0.0, 0.0, 0.0]
    for (xx, yy, k) in ((x0, y0, (1 - tx) * (1 - ty)), (x1, y0, tx * (1 - ty)), (x0, y1, (1 - tx) * ty), (x1, y1, tx * ty)):
        r, g, b, a = px[yy * w + xx]
        acc[0] += r * a * k; acc[1] += g * a * k; acc[2] += b * a * k; acc[3] += a * k
    a = acc[3]
    return (acc[0] / a, acc[1] / a, acc[2] / a, a) if a > 1e-6 else (1.0, 1.0, 1.0, 0.0)


def rim(w, h, px):
    import math
    W, H = int(round(w * RIM_S)), int(round(h * RIM_S))
    taps = [(math.cos(i / 12.0 * 2 * math.pi) * RIM_R, math.sin(i / 12.0 * 2 * math.pi) * RIM_R) for i in range(12)]
    alpha = lambda u, v: sample(w, h, px, u, v)[3]
    out = []
    for y in range(H):
        vv = 1 - (y + 0.5) / H
        for x in range(W):
            uu = (x + 0.5) / W
            lu, lv = (uu - 0.5) * RIM_S + 0.5, (vv - 0.5) * RIM_S + 0.5
            r, g, b, a = sample(w, h, px, lu, lv)
            la = 0.0
            for (du, dv) in taps:
                la = max(la, alpha(lu + du, lv + dv))
                if la >= 0.6: break
            o = smooth(0.2, 0.6, la); m = smooth(0.0, 0.6, a)
            A = max(a, o)
            out.append((1 + (r - 1) * m, 1 + (g - 1) * m, 1 + (b - 1) * m, A) if A > 0 else (1.0, 1.0, 1.0, 0.0))
    return W, H, out


def icon(w, h, px):
    s = (ICON - 8) / float(max(w, h)); dw, dh = w * s, h * s; ox, oy = (ICON - dw) / 2, (ICON - dh) / 2
    out = []
    for y in range(ICON):
        for x in range(ICON):
            # area average of the source footprint of this pixel (premultiplied)
            sx0, sx1 = (x - ox) / s, (x + 1 - ox) / s; sy0, sy1 = (y - oy) / s, (y + 1 - oy) / s
            acc = [0.0, 0.0, 0.0, 0.0]; tot = (sx1 - sx0) * (sy1 - sy0)
            for yy in range(max(0, int(sy0)), min(h, int(sy1) + 1)):
                cy = min(sy1, yy + 1) - max(sy0, yy)
                if cy <= 0: continue
                for xx in range(max(0, int(sx0)), min(w, int(sx1) + 1)):
                    cx = min(sx1, xx + 1) - max(sx0, xx)
                    if cx <= 0: continue
                    r, g, b, a = px[yy * w + xx]; k = cx * cy * a
                    acc[0] += r * k; acc[1] += g * k; acc[2] += b * k; acc[3] += cx * cy * a
            a = acc[3] / tot
            out.append((acc[0] / acc[3], acc[1] / acc[3], acc[2] / acc[3], a) if acc[3] > 1e-6 else (0.0, 0.0, 0.0, 0.0))
    return ICON, ICON, out


def main():
    root = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    html = sys.argv[1] if len(sys.argv) > 1 else os.path.join(root, "index.html")
    proj = sys.argv[2] if len(sys.argv) > 2 else os.path.join(root, "unity", "CityBlastU")
    s = open(html, encoding="utf-8").read()
    i = s.index("var FD_IMG = ") + len("var FD_IMG = "); j = s.index("\n", i)
    d = json.loads(s[i:j].rstrip().rstrip(";"))["tnt"]
    tmp = tempfile.mkdtemp(prefix="u61c-")
    wp, pp = os.path.join(tmp, "tnt.webp"), os.path.join(tmp, "tnt.png")
    open(wp, "wb").write(base64.b64decode(d["src"].split(",", 1)[1]))
    subprocess.check_call(["sips", "-s", "format", "png", wp, "--out", pp], stdout=subprocess.DEVNULL)
    w, h, px = png_read(pp)
    assert (w, h) == (d["w"], d["h"]), (w, h, d["w"], d["h"])
    chg = os.path.join(proj, "Assets", "Resources", "Charges"); os.makedirs(chg, exist_ok=True)
    W, H, out = rim(w, h, px); png_write(os.path.join(chg, "tnt.png"), W, H, out); print("tnt.png", W, H)
    W, H, out = icon(w, h, px); png_write(os.path.join(proj, "Assets", "Resources", "UI", "ic-tnt.png"), W, H, out); print("ic-tnt.png", W, H)


if __name__ == "__main__":
    main()
