#!/usr/bin/env python3
"""U-58: tab "Bot độ khó" cho Sheet Khai, từ unity/.loop/metrics/bots.csv (BotBench, U-57).

Chạy (không cần Unity):
  python3 unity/tools/botsheet.py            # ghi metrics/sheet-bot-dokho.csv + reports/bot-curve.svg, in tóm tắt
  python3 unity/tools/botsheet.py --check    # chỉ in, không ghi file
  python3 unity/tools/botsheet.py --sheets-json <sheetId>
        # in thân batchUpdate (Sheets API) vẽ biểu đồ đường cong cho tab đã dán CSV (sheetId = id số của tab)

Mỗi màn lấy dòng CUỐI trong bots.csv (lần chạy mới nhất). Dải theo city-blast/graph/lv.js BAND / tierOf
(giống BotBench.cs): N/R → thắng 80–90 (N/R được +10, tức tới 100), TNT 70–80; H → 30–50, 85–100; SH → 25–35, 85–100.
Cờ "Lệch dải": thắng lần đầu ngoài dải (hoặc < 10 lượt casual), TNT dùng ngoài dải, không có lượt thắng.
"""
import csv, json, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
MET = os.path.join(ROOT, 'unity', '.loop', 'metrics')
SRC = os.path.join(MET, 'bots.csv')
OUT_CSV = os.path.join(MET, 'sheet-bot-dokho.csv')
OUT_SVG = os.path.join(ROOT, 'unity', '.loop', 'reports', 'bot-curve.svg')

BAND = {'N': ((80, 90), (70, 80), 10), 'H': ((30, 50), (85, 100), 0), 'SH': ((25, 35), (85, 100), 0)}

HEAD = ['Màn', 'Tên', 'Build', 'Ngày đo', 'Bậc spec', 'Bậc đo', 'Thắng lần đầu %', 'Dải thắng thấp', 'Dải thắng cao',
        'TNT dùng %', 'Dải TNT thấp', 'Dải TNT cao', 'Lệch dải', 'Lượt casual', 'Expert', 'Cổng 1', 'Bãi']


def num(s):
    try:
        return int(float(s))
    except (TypeError, ValueError):
        return None


def casual_runs(r):
    # Cong6 dạng "PASS 10/10=100% band 80-90"
    m = re.search(r'(\d+)/(\d+)=', r.get('Cong6') or '')
    return int(m.group(2)) if m else len((r.get('PctTungLuot') or '').split())


def rows():
    last = {}
    with open(SRC, newline='', encoding='utf-8') as f:
        for r in csv.DictReader(f):
            lv = num(r.get('Level'))
            if lv is not None:
                last[lv] = r  # dòng sau ghi đè: lần chạy mới nhất
    out = []
    for lv in sorted(last):
        r = last[lv]
        spec = (r.get('BacSpec') or 'N').strip()
        band = 'N' if spec in ('N', 'R', '') else spec
        (wlo, whi), (ulo, uhi), slack = BAND.get(band, BAND['N'])
        win, used, n = num(r.get('ThangLanDau')), num(r.get('TNTDung')), casual_runs(r)
        flags = []
        if win is None or win < 0:
            flags.append('chưa đo')
        else:
            if n < 10:
                flags.append('ít lượt (%d)' % n)
            if win < wlo:
                flags.append('khó hơn dải (thắng %d < %d)' % (win, wlo))
            elif win > whi + slack:
                flags.append('dễ hơn dải (thắng %d > %d)' % (win, whi + slack))
        if used is None or used < 0:
            flags.append('không thắng lượt nào')
        elif used < ulo:
            flags.append('thừa bom (TNT %d < %d)' % (used, ulo))
        elif used > uhi:
            flags.append('thiếu bom (TNT %d > %d)' % (used, uhi))
        exp = (r.get('Expert') or '').split(' ')[0]
        out.append([lv, r.get('Ten', ''), r.get('Build', ''), r.get('Ngay', ''), spec, r.get('BacDo', ''),
                    '' if win is None or win < 0 else win, wlo, whi + slack,
                    '' if used is None or used < 0 else used, ulo, uhi,
                    '; '.join(flags) if flags else 'trong dải', n, exp,
                    (r.get('Cong1') or '').split(' ')[0], (r.get('Bai') or '').split(' ')[0]])
    return out


def svg(data):
    W, H, L, R, T, B = 900, 360, 50, 20, 30, 50
    n = max(len(data), 1)
    xs = lambda i: L + (W - L - R) * (i + 0.5) / n
    ys = lambda v: T + (H - T - B) * (1 - v / 100.0)
    p = ['<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" font-family="sans-serif" font-size="11">' % (W, H),
         '<rect width="100%" height="100%" fill="#fff"/>',
         '<text x="%d" y="18" font-size="13" fill="#222">Bot độ khó Unity: thắng lần đầu (casual) theo màn, vùng xám = dải chuẩn theo bậc spec</text>' % L]
    for v in (0, 25, 50, 75, 100):
        p.append('<line x1="%d" x2="%d" y1="%.1f" y2="%.1f" stroke="#e6e6e6"/>' % (L, W - R, ys(v), ys(v)))
        p.append('<text x="%d" y="%.1f" text-anchor="end" fill="#666">%d%%</text>' % (L - 6, ys(v) + 4, v))
    bw = (W - L - R) / float(n)
    for i, d in enumerate(data):
        x0 = xs(i) - bw / 2
        p.append('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f" fill="#d9d9d9" opacity="0.7"/>' % (x0, ys(d[8]), bw, ys(d[7]) - ys(d[8])))
        p.append('<text x="%.1f" y="%d" text-anchor="middle" fill="#666">%d</text>' % (xs(i), H - B + 16, d[0]))
    pts = [(xs(i), ys(d[6])) for i, d in enumerate(data) if d[6] != '']
    if pts:
        p.append('<polyline fill="none" stroke="#2a6fdb" stroke-width="2" points="%s"/>' % ' '.join('%.1f,%.1f' % q for q in pts))
    for i, d in enumerate(data):
        if d[6] == '':
            continue
        bad = d[12] != 'trong dải'
        p.append('<circle cx="%.1f" cy="%.1f" r="4" fill="%s"><title>L%d %s: %s</title></circle>' % (
            xs(i), ys(d[6]), '#d93a2b' if bad else '#2a6fdb', d[0], d[1].replace('&', '&amp;'), d[12]))
    p.append('<text x="%d" y="%d" fill="#666">Màn (chấm đỏ = lệch dải thắng hoặc TNT)</text>' % (L, H - 12))
    p.append('</svg>')
    return '\n'.join(p)


def sheets_json(sheet_id, nrows):
    # Biểu đồ đường: cột G (thắng), H (dải thấp), I (dải cao) theo cột A (màn); dữ liệu dòng 2..nrows+1.
    def src(col):
        return {'sourceRange': {'sources': [{'sheetId': sheet_id, 'startRowIndex': 0, 'endRowIndex': nrows + 1,
                                             'startColumnIndex': col, 'endColumnIndex': col + 1}]}}
    series = [{'series': src(6), 'targetAxis': 'LEFT_AXIS', 'type': 'LINE'},
              {'series': src(7), 'targetAxis': 'LEFT_AXIS', 'type': 'LINE', 'lineStyle': {'type': 'MEDIUM_DASHED'}},
              {'series': src(8), 'targetAxis': 'LEFT_AXIS', 'type': 'LINE', 'lineStyle': {'type': 'MEDIUM_DASHED'}},
              {'series': src(9), 'targetAxis': 'LEFT_AXIS', 'type': 'COLUMN'}]
    return {'requests': [{'addChart': {'chart': {
        'spec': {'title': 'Đường cong độ khó L1–%d (thắng lần đầu, dải chuẩn, TNT dùng)' % nrows,
                 'basicChart': {'chartType': 'COMBO', 'legendPosition': 'BOTTOM_LEGEND', 'headerCount': 1,
                                'axis': [{'position': 'BOTTOM_AXIS', 'title': 'Màn'}, {'position': 'LEFT_AXIS', 'title': '%'}],
                                'domains': [{'domain': src(0)}], 'series': series}},
        'position': {'overlayPosition': {'anchorCell': {'sheetId': sheet_id, 'rowIndex': 1, 'columnIndex': len(HEAD) + 1}}}}}},
        # tô đỏ ô "Lệch dải" khác "trong dải"
        {'addConditionalFormatRule': {'index': 0, 'rule': {
            'ranges': [{'sheetId': sheet_id, 'startRowIndex': 1, 'endRowIndex': nrows + 1, 'startColumnIndex': 12, 'endColumnIndex': 13}],
            'booleanRule': {'condition': {'type': 'TEXT_NOT_CONTAINS', 'values': [{'userEnteredValue': 'trong dải'}]},
                            'format': {'backgroundColor': {'red': 0.98, 'green': 0.8, 'blue': 0.78}}}}}}]}


def main(argv):
    data = rows()
    if '--sheets-json' in argv:
        i = argv.index('--sheets-json')
        sid = int(argv[i + 1]) if i + 1 < len(argv) else 0
        print(json.dumps(sheets_json(sid, len(data)), ensure_ascii=False, indent=1))
        return 0
    off = [d for d in data if d[12] != 'trong dải']
    for d in data:
        print('L%-3d %-18s %-3s→%-5s thắng %-4s dải %d–%d  TNT %-4s dải %d–%d  %s' % (
            d[0], d[1][:18], d[4], d[5], d[6], d[7], d[8], d[9], d[10], d[11], d[12]))
    print('%d màn, %d lệch dải' % (len(data), len(off)))
    if '--check' not in argv:
        with open(OUT_CSV, 'w', newline='', encoding='utf-8') as f:
            w = csv.writer(f)
            w.writerow(HEAD)
            w.writerows(data)
        with open(OUT_SVG, 'w', encoding='utf-8') as f:
            f.write(svg(data))
        print('ghi', os.path.relpath(OUT_CSV, ROOT), '+', os.path.relpath(OUT_SVG, ROOT))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
