#!/usr/bin/env python3
"""U-50 · Cổng 0 (luật P3, unity/levels-gd/README.md): chưa đủ hồ sơ thì không dựng màn.

    python3 unity/tools/gate0.py U1          # một màn
    python3 unity/tools/gate0.py U1 U3 U5    # nhiều màn
    python3 unity/tools/gate0.py all         # mọi thư mục U<n> trong unity/levels-gd/

Màn U<n> đạt khi thư mục unity/levels-gd/U<n>/ có:
  1. 1-GD-SPEC.md (phiếu thiết kế, U-40);
  2. 2-ART.md có mục "Phương án chọn" (U-49, luật P2) và mục đó không trống;
  3. ảnh bản vẽ (U-41): *-concept.png, *-elevation.png, *-plan.png (mỗi loại ít nhất 1; .png/.jpg/.webp đều nhận).
Ảnh > 1 MB chỉ cảnh báo (QUEUE U-41: ≤ 1 MB mỗi ảnh). In thiếu gì; exit 1 nếu có màn thiếu.
"""
import os
import re
import sys

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'levels-gd'))
IMG = ('.png', '.jpg', '.jpeg', '.webp')
KINDS = ('concept', 'elevation', 'plan')
MAX_BYTES = 1024 * 1024


def chosen_section(text):
    """Nội dung mục có tiêu đề chứa "Phương án chọn" (tới tiêu đề cùng cấp hoặc cao hơn kế tiếp); None nếu không có."""
    lines = text.splitlines()
    for i, ln in enumerate(lines):
        m = re.match(r'^(#{1,6})\s+.*Phương án chọn', ln, re.IGNORECASE)
        if not m:
            continue
        level = len(m.group(1))
        body = []
        for nxt in lines[i + 1:]:
            h = re.match(r'^(#{1,6})\s', nxt)
            if h and len(h.group(1)) <= level:
                break
            body.append(nxt)
        return '\n'.join(body).strip()
    # không có tiêu đề: chấp nhận dòng "**Phương án chọn:** …" có nội dung
    m = re.search(r'Phương án chọn\**\s*[:：]\s*\**\s*(\S.*)', text, re.IGNORECASE)
    return m.group(1).strip() if m else None


def check(code):
    d = os.path.join(ROOT, code)
    miss, warn = [], []
    if not os.path.isdir(d):
        return ['không có thư mục ' + os.path.relpath(d)], warn
    if not os.path.isfile(os.path.join(d, '1-GD-SPEC.md')):
        miss.append('1-GD-SPEC.md')
    art = os.path.join(d, '2-ART.md')
    if not os.path.isfile(art):
        miss.append('2-ART.md')
    else:
        with open(art, encoding='utf-8') as f:
            sec = chosen_section(f.read())
        if sec is None:
            miss.append('2-ART.md: mục "Phương án chọn"')
        elif not sec:
            miss.append('2-ART.md: mục "Phương án chọn" trống')
    files = os.listdir(d)
    for k in KINDS:
        imgs = [f for f in files if f.lower().endswith(IMG) and re.search(r'(^|[-_])' + k + r'([-_.]|$)', f.lower())]
        if not imgs:
            miss.append('ảnh *-' + k + '.png')
        for f in imgs:
            n = os.path.getsize(os.path.join(d, f))
            if n > MAX_BYTES:
                warn.append(f + ' %.1f MB > 1 MB' % (n / 1048576.0))
    return miss, warn


def main(argv):
    if not argv:
        print(__doc__.strip())
        return 2
    codes = argv
    if argv == ['all']:
        codes = sorted((c for c in os.listdir(ROOT) if re.match(r'^U\d+$', c) and os.path.isdir(os.path.join(ROOT, c))),
                       key=lambda c: int(c[1:]))
    bad = 0
    for c in codes:
        c = c.upper()
        miss, warn = check(c)
        if miss:
            bad += 1
            print('TRƯỢT %s · thiếu: %s' % (c, '; '.join(miss)))
        else:
            print('ĐẠT   %s' % c)
        for w in warn:
            print('      cảnh báo %s: %s' % (c, w))
    print('cổng 0: %d/%d màn đạt' % (len(codes) - bad, len(codes)))
    return 1 if bad else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
