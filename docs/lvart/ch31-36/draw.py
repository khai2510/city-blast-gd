#!/usr/bin/env python3
"""Option sheets for the CH21-30 levels: front elevations at true scale (1 m = K px) seen from the standard camera (+z),
three options side by side, a plan strip under each, a scoring table. Pure SVG, no assets.  python3 draw.py <slot>"""
import sys, json, html
K = 6.0          # px per metre
PW, PH = 330, 560  # panel size
GY = 470         # ground line in a panel
C = dict(conc='#CFCAC0', concD='#A9A398', concL='#E3DED4', brick='#B8452E', brickD='#8E3324', glass='#3B4A66', glassL='#7FA3B5',
         slate='#4A4F5C', stone='#E3DCCB', red='#9A3A2C', ink='#2B2F36', steel='#5E6B7D', sand='#E9B877', green='#7FB069', copper='#6E9C9A', lit='#FFD27A')
def esc(s): return html.escape(str(s))
class P:
    def __init__(s, ox): s.ox = ox; s.o = []
    def X(s, x): return s.ox + PW/2 + x*K
    def Y(s, y): return GY - y*K
    def rect(s, x0, y0, x1, y1, f, st='#333', sw=1, extra=''):
        s.o.append(f'<rect x="{s.X(x0):.1f}" y="{s.Y(y1):.1f}" width="{(x1-x0)*K:.1f}" height="{(y1-y0)*K:.1f}" fill="{f}" stroke="{st}" stroke-width="{sw}" {extra}/>')
    def poly(s, pts, f, st='#333', sw=1):
        s.o.append('<polygon points="' + ' '.join(f'{s.X(x):.1f},{s.Y(y):.1f}' for x, y in pts) + f'" fill="{f}" stroke="{st}" stroke-width="{sw}"/>')
    def line(s, x0, y0, x1, y1, c='#333', w=1):
        s.o.append(f'<line x1="{s.X(x0):.1f}" y1="{s.Y(y0):.1f}" x2="{s.X(x1):.1f}" y2="{s.Y(y1):.1f}" stroke="{c}" stroke-width="{w}"/>')
    def text(s, x, y, t, size=11, anchor='middle', c='#222', bold=False):
        s.o.append(f'<text x="{s.X(x):.1f}" y="{s.Y(y):.1f}" font-size="{size}" text-anchor="{anchor}" fill="{c}"{" font-weight=\"bold\"" if bold else ""}>{esc(t)}</text>')
    # ---- components ----
    def block(s, x0, x1, y0, n, h, wall, win=C['glass'], wcols=None, band=None, frame=None, ww=0.9, wh=1.4):
        """n storeys of height h from y0; windows grid; optional stone band every storey; returns top y"""
        y1 = y0 + n*h; s.rect(x0, y0, x1, y1, wall)
        cols = wcols or max(1, int((x1-x0)/2.4))
        for i in range(n):
            yb = y0 + i*h
            if band: s.rect(x0-0.15, yb+h-0.25, x1+0.15, yb+h, band, sw=0.5)
            for j in range(cols):
                cx = x0 + (j+0.5)*(x1-x0)/cols
                s.rect(cx-ww/2, yb+h*0.32, cx+ww/2, yb+h*0.32+wh, win, st='none')
        if frame:
            for x in (x0, x1): s.rect(x-0.35, y0, x+0.35, y1, frame, sw=0.5)
        return y1
    def piers(s, x0, x1, y0, h, n, col, w=0.8):
        for j in range(n):
            cx = x0 + j*(x1-x0)/max(1, n-1); s.rect(cx-w/2, y0, cx+w/2, y0+h, col)
    def flat(s, x0, x1, y, col=C['concD'], over=0.4, t=0.6): s.rect(x0-over, y, x1+over, y+t, col)
    def gable(s, x0, x1, y, rise, col=C['slate']): s.poly([(x0-0.4, y), (x1+0.4, y), ((x0+x1)/2, y+rise)], col)
    def stepped(s, x0, x1, y, steps, sh, inset, col):
        for k in range(steps):
            a, b = x0 + k*inset, x1 - k*inset; s.rect(a, y + k*sh, b, y + (k+1)*sh, col)
        return y + steps*sh
    def vault(s, x0, x1, y, rise, col):
        import math
        pts = [(x0 + (x1-x0)*t/20, y + rise*math.sin(math.pi*t/20)) for t in range(21)]
        s.poly(pts, col)
    def cantilever(s, x0, x1, y, depth_px_note=None, col=C['concL']):
        s.poly([(x0-1, y), (x1+1, y), (x1+1, y+0.5), (x0-1, y+1.6)], col)
    def seats(s, x0, x1, y0, rows, rh, col=C['red']):
        for r in range(rows):
            yy = y0 + r*rh; s.rect(x0 + r*0.0, yy, x1, yy + rh*0.45, col, st='none'); s.rect(x0, yy+rh*0.45, x1, yy+rh, C['concL'], st='none')
    def lamps(s, x0, x1, y):
        s.rect(x0, y, x1, y+2.2, C['ink']);
        for j in range(4): s.rect(x0+0.3+j*(x1-x0-0.6)/4, y+0.3, x0+0.3+j*(x1-x0-0.6)/4+ (x1-x0-0.6)/4-0.3, y+1.9, C['lit'], st='none')
    def svg(s): return '\n'.join(s.o)

def sheet(slot, title, subtitle, options, pick, criteria, out):
    W = PW*3 + 40; H = PH + 330
    o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" font-family="sans-serif"><rect width="100%" height="100%" fill="#fff"/>',
         f'<text x="16" y="28" font-size="20" font-weight="bold">Màn {slot} · {esc(title)} · 3 phương án (mặt đứng nhìn từ camera, 1 m = {K:g} px)</text>',
         f'<text x="16" y="48" font-size="13" fill="#555">{esc(subtitle)}</text>']
    for i, (name, fn, plan, note) in enumerate(options):
        ox = 10 + i*(PW+10); p = P(ox)
        o.append(f'<rect x="{ox}" y="60" width="{PW}" height="{PH}" fill="{"#FFF8E6" if name[0]==pick else "#F7F7F5"}" stroke="{"#C9963A" if name[0]==pick else "#ddd"}" stroke-width="{3 if name[0]==pick else 1}"/>')
        for m in (20, 40, 60):  # height guides
            o.append(f'<line x1="{ox}" y1="{GY-m*K}" x2="{ox+PW}" y2="{GY-m*K}" stroke="#ccc" stroke-dasharray="3 4"/><text x="{ox+4}" y="{GY-m*K-3}" font-size="9" fill="#999">{m} m</text>')
        o.append(f'<rect x="{ox}" y="{GY}" width="{PW}" height="{PH+60-GY}" fill="{C["sand"]}"/>')
        fn(p); o.append(p.svg())
        o.append(f'<text x="{ox+PW/2}" y="80" font-size="15" text-anchor="middle" font-weight="bold">{esc(name)}{"  ★ chọn" if name[0]==pick else ""}</text>')
        # plan strip
        py = 60 + PH + 10; o.append(f'<rect x="{ox}" y="{py}" width="{PW}" height="110" fill="{C["sand"]}" stroke="#ddd"/><text x="{ox+4}" y="{py+12}" font-size="10" fill="#555">mặt bằng (camera ở dưới)</text>')
        for (x0, z0, x1, z1, col, lab) in plan:
            sx = 2.2
            o.append(f'<rect x="{ox+PW/2+x0*sx:.1f}" y="{py+60+z0*sx:.1f}" width="{(x1-x0)*sx:.1f}" height="{(z1-z0)*sx:.1f}" fill="{col}" stroke="#333"/><text x="{ox+PW/2+(x0+x1)/2*sx:.1f}" y="{py+60+(z0+z1)/2*sx+4:.1f}" font-size="9" text-anchor="middle">{esc(lab)}</text>')
        o.append(f'<foreignObject x="{ox}" y="{py+115}" width="{PW}" height="60"><div xmlns="http://www.w3.org/1999/xhtml" style="font-size:11px;font-family:sans-serif;color:#333">{esc(note)}</div></foreignObject>')
    # scoring table
    ty = 60 + PH + 190; hdr = ['Phương án'] + [c for c, _ in criteria[0][1]] + ['Tổng']
    o.append(f'<text x="16" y="{ty}" font-size="13" font-weight="bold">Chấm (1–5): bài học · vật liệu · đồ sộ theo chiều cao · cảm giác · khác màn kề</text>')
    for r, (name, sc) in enumerate(criteria):
        cells = [name] + [str(v) for _, v in sc] + [str(sum(v for _, v in sc))]
        o.append(f'<text x="16" y="{ty+20+r*18}" font-size="12" font-family="monospace">' + esc(' | '.join(c.ljust(4) for c in cells)) + '</text>')
    o.append('</svg>'); open(out, 'w').write('\n'.join(o))
